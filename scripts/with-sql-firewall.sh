#!/usr/bin/env bash
# Runs a command that needs the SQL server, with this machine let through the server's firewall
# only while it runs. GitHub's runners come from addresses that change with every job, many of
# them outside Azure, so no standing rule would cover them.
#
#   scripts/with-sql-firewall.sh <name> <command> [arguments...]
#
# <name> is this repository's own, such as github-nornis: rules are named after it, and one that
# a cancelled run left behind is removed by the next. Needs an `az login` that may manage the
# server's firewall rules. The same file is in Nornis, Athenor and Miseva.
set -euo pipefail

name=$1
shift
server=(--resource-group rg-chronicis-dev --server sql-chronicis-dev)
rule="$name-${GITHUB_RUN_ID:-local}-${GITHUB_RUN_ATTEMPT:-1}"
output=$(mktemp)

close_rules() {
  local failed=0 found
  found=$(az sql server firewall-rule list "${server[@]}" --query "[?starts_with(name, '$name-')].name" -o tsv) || return 1
  while IFS= read -r old; do
    [ -z "$old" ] || az sql server firewall-rule delete "${server[@]}" --name "$old" -o none < /dev/null || failed=1
  done <<< "$found"
  return "$failed"
}

finish() {
  local result=$?
  rm -f "$output"
  if ! close_rules; then
    echo "::error::A firewall rule named $name-* may still be on sql-chronicis-dev. Remove it, or let the next deploy do so."
    [ "$result" -ne 0 ] || result=1
  fi
  exit "$result"
}
trap finish EXIT
trap 'exit 130' INT TERM

close_rules
address=$(curl -fsS --retry 3 --max-time 20 https://api.ipify.org)
[[ $address =~ ^[0-9]{1,3}(\.[0-9]{1,3}){3}$ ]] || { echo "::error::Not an IPv4 address: $address"; exit 1; }
az sql server firewall-rule create "${server[@]}" --name "$rule" --start-ip-address "$address" --end-ip-address "$address" -o none
echo "Let through the firewall: $address"

# A new rule can take five minutes to apply. Only a refusal by the firewall is tried again.
deadline=$((SECONDS + ${FIREWALL_WAIT:-360}))
while :; do
  result=0
  "$@" 2>&1 | tee "$output" || result=$?
  [ "$result" -ne 0 ] || break
  if ! grep -q 'is not allowed to access the server' "$output" || [ "$SECONDS" -ge "$deadline" ]; then
    exit "$result"
  fi
  echo "The firewall doesn't let this machine through yet; trying again."
  sleep "${FIREWALL_RETRY:-15}"
done
