# Migration missed

## Symptom

The deploy run fails at **migrate**, and nothing was rolled out. Or `/health`
returns **503** and names it, immediately after a deploy.

```bash
curl -s -w " [%{http_code}]\n" https://api.nornis.munkyc.dev/health
# {"status":"Unhealthy","failing":["pending-migrations"]} [503]
```

`nornis-availability` fires within about fifteen minutes: `ping-nornis-api-health` requests
this endpoint and expects 200, and a pending migration answers 503. The deploy run catches it
first if the rollout is what caused it; the alert is what catches it if anything else did.

This is the failure the pending-migrations check exists to catch. Without it, a deploy
whose migration step was skipped comes up looking fine and then 500s on the first request
that touches a missing table — usually found by a user, not by us.

## Why it happens

The `migrate` job in `deploy.yml` applies migrations before each rollout, so this takes
something unusual:

- **A migration failed.** The job is red and names the SQL error. That migration was rolled
  back, any before it stay applied, and the old revision is still serving.
- **The deploy identity lost its database user.** The job cannot sign in. Create it again:
  `dotnet run scripts/sql-identity-users.cs -- --deployer <name>=<appId>`.
- **The firewall refused GitHub's machine** ("is not allowed to access the server").
  `scripts/with-sql-firewall.sh` lets it in, and needs the right that
  `./scripts/allow-sql-firewall.ps1 -ClientId <appId>` gives. A new rule can take five minutes.
- **An image was rolled out by hand** from a commit whose migrations never ran.

## Diagnose

`/health` names the failing check but not the migrations — it is anonymous, so it names no
schema. Ask the database instead:

```bash
dotnet ef migrations list \
  --project src/Nornis.Infrastructure --startup-project src/Nornis.Api
```

The design-time factory reads the API's user secrets. With the connection string in its
password-less form (`Authentication=Active Directory Default`) your `az login` is the
credential, so be logged in as the server's Entra admin, and set
`AZURE_TOKEN_CREDENTIALS=AzureCliCredential` if Visual Studio's account gets in first (the
symptom is "Pending status not shown"). Anything marked `(Pending)` is the answer.

If nothing is pending, this is not your problem: `/health` is only ever Unhealthy for
pending migrations, so a 503 with a clean migration list means the check itself could not
reach the database. Go to [database-pressure.md](database-pressure.md).

## Remedy

Fix the cause and re-run the failed jobs, or push the fix. To apply the migrations from your
own machine instead:

```bash
dotnet ef database update \
  --project src/Nornis.Infrastructure --startup-project src/Nornis.Api
```

The old revision keeps serving throughout — migrations are additive by policy, so the running
code tolerates the new schema.

The window between deploy and migration is genuinely an outage for anything touching the
new schema, and the readiness probe is what contains it: the new revision never goes ready,
so traffic stays on the old one.

## Verify

```bash
curl -s -w " [%{http_code}]\n" https://api.nornis.munkyc.dev/health
# {"status":"Healthy","failing":[]} [200]
```

Then re-run the failed deploy job — the rollout is not finished until its verify step
passes.

## Prevention

The pull request's `migrations` check applies every migration to an empty database with the
deploy's own rights. It cannot see production's data, so read a migration that rewrites rows
with that in mind, and keep every migration additive.
