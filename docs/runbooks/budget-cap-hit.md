# Budget cap hit

## Symptom

No alert fires. This one arrives as a user saying extraction stopped working, or as
sources refusing to process while the worker is plainly alive and the queue is draining.

`/status` will be entirely green: nothing is broken. The system is declining to spend
money, which is what it was told to do.

## How the cap works

`AiBudgetGuard` checks, before each AI call, how much that **world** has spent, and refuses
with a 429 once a ceiling is reached. There are three pools, and each refusal names its own:

| Pool | Covers | Ceiling | Resets | Refusal code |
| --- | --- | --- | --- | --- |
| Daily | Extraction, Ask, transcription, image and map reading, audits, digests, recaps, check-ins — everything not in Prep (`AiSpendPools` is the list) | The world's `DailyAiBudgetUsd`, else `AiBudget__DailyWorldBudgetUsd` ($2 in `appsettings.json`) | Midnight UTC | `ai_budget_exceeded` |
| Prep | Prep drafting, its conversation, cover briefs, covers, key art and refines | The world's `PrepMonthlyBudgetUsd`, else `AiBudget__PrepMonthlyBudgetUsd` ($10) | The 1st of the month, UTC | `prep_budget_exceeded` |
| Public Ask | Anonymous questions on the public page (these count in the daily pool too) | The world's `PublicAskMonthlyBudgetUsd` — no default; no positive cap means public Ask is off | The 1st of the month, UTC | `public_ask_budget_exceeded` |

The daily setting is read by both `ca-nornis-api` and `ca-nornis-worker`, and both must
agree — the API guards Loremaster, Prep and audit calls, the worker guards extraction.

The guard runs **whoever pays**. A world on its creator's own key (feature 39) is still held
to its caps, and its spend is Nornis's estimate from the model catalog's prices, not the
provider's bill. A refusal *because of the key* (no key for the task, a key the provider
rejected, an account out of credit) is not this runbook: it names the key, writes no usage,
and is fixed by the key holder under Your account → AI.

**A cap of `0` blocks; only an absent cap means unlimited.** Until Nornis 3.10 (2026-11-03)
the daily guard read any non-positive budget as "no budget", so setting the environment
variable to zero removed the brake; it now reads zero as a ceiling of zero, the same as the
Prep cap. A world whose own value is empty inherits the default. The app's settings take a
world's cap down to $0.01, which is the way to stop one world spending.

## Diagnose

```bash
# What is configured, on both hosts
for app in ca-nornis-api ca-nornis-worker; do
  echo "$app: $(az containerapp show -n $app -g rg-nornis \
    --query "properties.template.containers[0].env[?name=='AiBudget__DailyWorldBudgetUsd'].value | [0]" -o tsv)"
done
```

What has actually been spent is in the Costs page in the app (per world, per day), which
reads the same usage ledger the guard does. That is the authoritative number — it is
written by `AiUsageRecorder` on every call, successful or not.

If spend looks far below the cap and calls are still refused, the guard is not your
problem. Check [ai-call-failures.md](ai-call-failures.md) instead.

## Remedy

Raise the cap on **both** hosts — raising it on one leaves the other still refusing:

```bash
for app in ca-nornis-api ca-nornis-worker; do
  az containerapp update -n $app -g rg-nornis \
    --set-env-vars "AiBudget__DailyWorldBudgetUsd=10.0" -o none
done
```

`--set-env-vars` merges; it does not replace the other variables. Verify that anyway
before walking away — the apps' variables still reference the Azure OpenAI keys and the Auth0
secret, and a replaced list loses them.

For a single world rather than the whole system, the GM raises it in the app under World
settings → AI and costs (daily and Prep budgets) or Public page (the public Ask cap), and
the default stays alone. A Prep or public refusal is always one world's setting; neither has
a host-wide knob worth turning.

**Put it back afterwards.** A raised cap is the failure mode that costs real money. The
bulk-import runbook in `scripts/README.md` says the same thing for the same reason: a
~2 MB vault import runs to roughly $5–6.

## Verify

```bash
for app in ca-nornis-api ca-nornis-worker; do
  az containerapp show -n $app -g rg-nornis \
    --query "properties.template.containers[0].env[?name=='AiBudget__DailyWorldBudgetUsd'].value | [0]" -o tsv
done
```

Then re-run the extraction that was refused and confirm it completes. The cap resets at
UTC midnight regardless — if the work can wait, waiting costs nothing and risks nothing.
