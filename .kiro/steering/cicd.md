# CI/CD

> **Amendment (2026-12-28): the gates as they run.** `ci.yml` (pull requests) restores,
> builds with warnings as errors, fails on any vulnerable package (`dotnet list package
> --vulnerable --include-transitive`, grepped, because it exits 0 on findings), runs the whole
> suite with coverage reported but never gated, and checks `dotnet format`. `deploy.yml` (push
> to `main`) runs the same tests and format check beside the image builds (GHCR), rolls the
> three container apps forward with OIDC, then **verifies the rollout**: it waits for the latest
> API and Web revisions to be the ones ready and serving, not just for the job to go green, and
> warms the new revision. A coverage job then publishes the dashboard to GitHub Pages
> (`status.nornis.app`). Dependabot (`.github/dependabot.yml`) opens weekly NuGet and Actions
> PRs, grouping minor and patch bumps, with `OpenAI` held below 2.15 until
> Microsoft.Extensions.AI.OpenAI moves. Code scanning is GitHub's CodeQL default setup,
> configured in the repository's settings rather than as a workflow. Migrations are still applied
> by hand before the commit that needs them is merged.

> **Amendment (July 2026):** Three departures from the text below, all settled.
> Infrastructure is provisioned by **`scripts/provision-azure.ps1`** (az CLI), not
> Terraform — deferred until a second environment exists (see `azure-hosting.md`);
> the Terraform Requirements section is dormant until then. Deployment targets
> **Azure Container Apps**, not AKS: `deploy.yml` builds and pushes images to ACR,
> then runs `az containerapp update` on `ca-nornis-{api,web,worker}` — no manifests,
> no Helm, and "Kubernetes probes" reads as Container Apps probes. The workflow set
> is `ci.yml` (PRs: build, test, format) plus `deploy.yml` (main: test-gated
> rollout), not the five-file layout suggested below; there is one environment
> (prod), deployed automatically from main.

> **Amendment (2026-09-07):** "pushes images to ACR" above now reads GitHub Container
> Registry. The build job logs into `ghcr.io` with `GITHUB_TOKEN` and needs no Azure
> credential at all; only the rollout job authenticates to Azure. See `azure-hosting.md`
> for why.

> **Amendment (2026-12-27):** Migrations are applied by `deploy.yml`, in a `migrate` job between
> the tests and the rollout, instead of by hand before pushing. Dave's decision: these are
> personal apps, so a slower deploy is fine. `ci.yml` proves on every PR that the deploy's
> database rights are enough for them. They must still be additive.

## Tooling

Use GitHub Actions for CI/CD.

Use Terraform for Azure infrastructure.

Use containerized deployments to AKS.

## Pipeline Goals

Every pull request should run:

- Restore
- Build
- Unit tests
- Formatting check
- Static analysis where practical

Every main branch merge should:

- Build containers
- Push images to Azure Container Registry
- Run Terraform plan/apply for appropriate environment when configured
- Deploy application manifests or Helm chart to AKS

## Suggested Workflows

```text
ci.yml
infra-plan.yml
infra-apply.yml
deploy-dev.yml
deploy-prod.yml
```

## Build Requirements

- Treat warnings seriously.
- Keep builds deterministic.
- Do not allow tests to depend on local machine state.
- Do not print secrets.
- Publish test results where useful.

## Container Requirements

- Build minimal runtime images.
- Use non-root containers where practical.
- Include version metadata labels.
- Tag images with Git SHA.

Suggested image tags:

```text
<git-sha>
main-latest
v<semver>
```

## Terraform Requirements

Terraform should run with remote state.

Plan should be visible before apply.

Production apply should require manual approval.

Do not store Terraform secrets in repository.

## Deployment Requirements

Deployments should be repeatable.

Migrations should be explicit and safe.

The app should expose a health endpoint that can be used by Kubernetes probes.

Allowed anonymous endpoint:

```text
GET /health
```

## Environments

At minimum:

```text
dev
prod
```

Development deployments may be automatic from main.

Production deployments should require approval.

## Quality Gates

Initial quality gates:

- Build passes.
- Unit tests pass.
- Formatting passes.
- No known high-severity dependency or code scanning issues where configured.

Do not optimize for fake coverage. Tests should protect logic, not flatter a dashboard like a desperate courtier.
