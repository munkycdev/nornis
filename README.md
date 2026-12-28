<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/transparent-logo.png">
    <img src="docs/images/mini-logo.png" alt="Nornis" height="72">
  </picture>
</p>

<h1 align="center">Nornis</h1>

<p align="center"><em>It's your epic. Every source leaves a mark.</em></p>

Nornis is a world memory engine for tabletop roleplaying games.

You feed it the raw material of your game — session notes, handwritten pages, uploads,
images, maps — and it reads that material and *proposes* structured knowledge: characters,
locations, factions, items, events, storylines, and the facts and relationships that connect
them. Nothing enters the record without a human accepting it.

What accumulates is a searchable, cited record of your world that you can ask questions of in
plain language, browse as a codex or a graph, walk along a timeline, trace across a map, and
selectively share with your players.

**Nornis is not a wiki.** Sources are raw material; artifacts are memory. The product is the
transformation between them.

---

## The loop

```text
Capture a source
      ↓
Async AI extraction
      ↓
Review proposals  ──→  Accept / Edit / Reject
      ↓
Artifacts, facts, and relationships update
      ↓
Ask the Loremaster
```

### What that looks like

You paste a session note:

> We questioned Captain Voss in Black Harbor. He denied knowing about the missing caravan,
> but Tavrin found the Silver Key in his quarters.

Nornis proposes — and waits for you to decide on each one:

- Create or update `Captain Voss`, and connect him to `Black Harbor`
- Add the claim *"Captain Voss denied knowing about the missing caravan"*
- Create or update `Silver Key`, with the fact *"found in Voss's quarters"*
- Open the storyline `Missing Caravan`, linking Voss, Black Harbor, and the Silver Key

Accept, edit, or reject each proposal. What you accept becomes canon, and every accepted
claim keeps a link back to the sentence in the source that produced it.

---

## What it does

| Area | What it gives you |
|---|---|
| **Capture** | Session notes, GM prep, handwritten pages (transcribed), an in-app ink canvas, images (vision-read), PDFs and documents, maps (place names and pins read off the image), and links. |
| **Review** | Every AI suggestion lands in a queue with its confidence, its source, and its rationale. Accept, edit the values first, or reject — individually or in dependency-safe bulk. |
| **Codex** | Browse everything the world knows as cards, a collapsible tree, or a live force-directed graph. Every entry shows its facts, truth states, relationships, open questions, and source excerpts. |
| **Ask the Loremaster** | Ask your world questions in plain language. Answers are grounded strictly in your accepted record plus your indexed library, every claim cited, with a confidence rating — and it says so when it doesn't know. |
| **Storylines & locations** | Storylines as cards, laid out over the real session calendar (Timeline), or as the party's trail across a map walked session by session (Journey); and the reverse view — pick a place, get every session that visited it. |
| **Home** | The world's key art (uploaded, or painted on the creator's OpenAI key and refined) across the top, or the map the party has seen. Below it, a world digest written twice — the full record for GMs, a party version drawn only from what the party can see — active storylines, recent changes and what waits in review. |
| **Check-in** | Every three sessions, a few GM questions about what the record is tracking — a storyline gone quiet, an entry seen once, a kind of fact it keeps recording. Each answer tidies the record at once and can leave a standing instruction that every later extraction reads. The Check-in page keeps the longer list and the instructions. |
| **Secrets & reveals** | Everything carries a scope — Private, GM only, or Party visible. When the fiction discloses a secret, the GM ticks exactly what the party now learns; Nornis checks the reveal leaves no dangling references. One-way. A convergence gauge ranks what the party is ready to learn next, and players get a "what you learned" view of everything disclosed since they last looked. |
| **Campaigns & characters** | Campaigns are runs of play with their own page — cast, places, and record assembled from what their sessions cite. A character is somewhere to go: what the record knows about them, grouped for reading about a person, beside a free-form sheet Nornis stores but never interprets and dated snapshots of the paper one. |
| **Prep** | A GM-only place to write the next adventure: an outline of chapters and scenes, drafted and revised by a Loremaster that knows the whole record, Hidden truth included, with a GM-only conversation beside the editor whose answers you can put into a section (and which, on the creator's own key, can search the web for one message at a time and list the pages it drew on), and the world's most reveal-ready secrets offered on the overview as threads to build toward. A Design tab holds one working draft of the whole adventure: the Loremaster writes its changes straight into the draft, each answer one step of Undo, and Split cuts it into sections at your headings without changing a word. A table brief and up to five source books shape every draft, and the Loremaster cites published books by page. Each adventure carries book details (game system, edition, levels, year) that print on the booklet's cover and reach Bibliotaph exactly, and a cover painted from a brief on the GM's own OpenAI key (quick drafts on GPT-Image-2.6 Flare, a chosen draft refined on Sunburst) or uploaded, set in one of four layouts (Scroll banner sets the title in a drawn gilded frame); page 2 carries the credits and an AI-use statement that locks once the Loremaster wrote words or made art, plus a rights line when web research went into it. Stat and item blocks are written in a plain text grammar any system can use. Print it as a two-column PDF booklet, in the body typeface and size the GM picks, with read-aloud boxes, props, GM notes, stat blocks and item cards, with the adventure's chosen maps and handouts printed at the back and its props on a separate sheet to cut out, filed GM-only to the Library in one click, or export it into the world as a GM-only source that comes back through Review. Drafting has its own monthly budget. |
| **Library** | Sourcebooks come from the GM's [Bibliotaph](https://bibliotaph.online) collection for the world: Connect under Your account, and the world's books appear on the Library page, GM-only until shared. The Loremaster quotes them by printed page, players read shared books in Bibliotaph's reader without a download, and the GM files pages as excerpts from Nornis or from Bibliotaph's Send to Nornis. Maps and handouts are uploaded to Nornis as before. Category chips, a title search and sort narrow the list, and the GM can say a map or handout belongs to one adventure, which keeps it off the main shelf and lists it under that adventure and on its Prep page. Until the cutover, uploaded PDFs are still indexed by Nornis too. |
| **Continuity health** | A read on how coherent the record is — contradictions, dangling threads, stale storylines, timeline conflicts, summary drift, and duplicates — each finding with a severity, a jump to the artifact, and most drafting into a reviewable fix. |
| **Onboarding** | A demo world of five already-extracted sessions plus a sixth left as raw notes, and a two-chapter checklist that detects its own completion from actual state. Dismissable permanently. |
| **Sharing** | Invite players by link with a role, from Party, where players, their characters and their accounts sit together. Optionally give the world a public address for a read-only, party-visible-only view, with a public Ask the Loremaster behind a monthly cap the GM sets. |
| **Your own AI keys** | Each user can save an OpenAI, Anthropic (Claude) or Google Gemini key, or an OpenAI-compatible endpoint, checked on save and stored encrypted. A world's AI runs on its creator's keys, on the model they pick per task: the ones Nornis has tested and priced first, then anything else the key can reach, costed as an estimate. A rejected or empty key fails visibly, and failed sources are read again once a working key is saved. |
| **Cost visibility** | Every AI call is metered by operation, model, and user, against a per-world daily budget, with Prep drafting and its conversation on a monthly budget of its own, and with who paid: the creator's key or Nornis. |

Roles are **GM**, **Player**, and **Observer** — and they see genuinely different worlds. A
player and a GM asking the Loremaster the same question get different answers, because
retrieval respects visibility.

A fuller tour lives on the in-app **Features** page at `/features`. Per-feature design docs
are in [`docs/features/`](docs/features), numbered in build order.

---

## Architecture

Three independently deployable services over a shared Clean Architecture core:

```text
nornis-web      Blazor Web App (MudBlazor) — the UI
nornis-api      ASP.NET Core — the HTTP API
nornis-worker   Background processor — drains the extraction queue
```

| Project | Role |
|---|---|
| `src/Nornis.Domain` | Entities, enums, repository interfaces. No EF Core, no Azure, no UI. |
| `src/Nornis.Application` | Use cases, services, authorization, AI orchestration. Depends on interfaces only. |
| `src/Nornis.Infrastructure` | EF Core repositories, migrations, blob storage, Service Bus, the AI providers (Azure OpenAI, and OpenAI, Anthropic and Gemini on users' keys). |
| `src/Nornis.Api` | Controllers, request/response contracts, auth filters. |
| `src/Nornis.Web` | Blazor pages and components, API client. |
| `src/Nornis.Worker` | Queue-driven extraction, indexing, and transcription jobs. |

**Stack:** .NET 11 · Blazor · ASP.NET Core · Azure SQL (EF Core, repository pattern) ·
Azure Blob Storage · Azure Service Bus · Azure OpenAI · Microsoft.Extensions.AI with the
OpenAI, Anthropic and Google GenAI SDKs · Auth0 (Discord) · Azure Container Apps · GitHub Actions.

Every project has a matching test project under [`tests/`](tests); NUnit throughout.

---

## Running locally

**Prerequisites:** [.NET 11 SDK](https://dotnet.microsoft.com/download) (see
[`global.json`](global.json)), Docker Desktop, PowerShell 7+.

The local stack runs SQL Server and the Azure Service Bus emulator in Docker, applies
migrations, and launches all three apps with connection strings pointed at the containers —
so a local run can never touch cloud SQL or compete with the cloud worker for queue messages.

```powershell
# Everything: containers, migrations, API + Worker + Web
./scripts/start-local.ps1

# Just SQL + Service Bus + migrations
./scripts/start-local.ps1 -InfraOnly

# Tear down
docker compose -f compose.local.yaml down
```

- Web: <http://localhost:5100>
- API: <http://localhost:5000> (dev-auth bypass active — no Auth0 round trip)

The only calls that leave your machine are to Azure OpenAI, so the AI does real work. The API
and Worker have separate user-secret stores and separate deployments — extraction runs in the
Worker, everything conversational runs in the API:

```powershell
# Worker — extraction (deployment: nornis-extract)
dotnet user-secrets --project src/Nornis.Worker set "Extraction:AiEndpoint" "https://<resource>.openai.azure.com/"
dotnet user-secrets --project src/Nornis.Worker set "Extraction:AiApiKey"  "<your-key>"

# API — Ask the Loremaster, continuity health, retrospectives, library
# retrieval, Prep drafting and its conversation (deployment: nornis-ask)
dotnet user-secrets --project src/Nornis.Api set "Loremaster:AiEndpoint" "https://<resource>.openai.azure.com/"
dotnet user-secrets --project src/Nornis.Api set "Loremaster:AiKey"      "<your-key>"
```

Neither is required to boot. Without them the app runs fine — capture, browse, review, share —
and the AI paths fail with an explicit "not configured" message rather than a crash.

Bibliotaph (Nornis 3.2) is off until it is configured, and Nornis runs the same without it:

```powershell
# API — the "Nornis → Bibliotaph" Auth0 application (refresh-token rotation off)
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:BaseUrl"      "https://bibliotaph.online"
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:Auth0Domain"  "auth.munkyc.dev"
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:ClientId"     "<client id>"
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:ClientSecret" "<client secret>"
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:WebOrigin"    "http://localhost:5100"
# The key ring for stored grants: a blob your Azure sign-in can write. Required once configured.
dotnet user-secrets --project src/Nornis.Api set "Bibliotaph:KeyBlobUri"   "https://<account>.blob.core.windows.net/<container>/bibliotaph-keys.xml"
```

> The `AiModel` values in `appsettings.json` are Azure OpenAI **deployment** names, not model
> names, and the `ModelPricing` key must match, or cost tracking silently records $0.
> Prep drafting uses the Loremaster's deployment unless `Prep:Deployment` names another on the
> same resource, and that name is its pricing key too.

### Build and test

```powershell
dotnet build Nornis.sln
dotnet test --solution Nornis.sln

# One project
dotnet test --project tests/Nornis.Application.Tests/

# One fixture
dotnet test --project tests/Nornis.Application.Tests/ --filter "FullyQualifiedName~LibraryServiceTests"
```

Warnings are errors ([`Directory.Build.props`](Directory.Build.props)), so a clean build is
the bar.

### Coverage and risk

Coverage is signal here, never a gate — see
[`.kiro/steering/testing-strategy.md`](.kiro/steering/testing-strategy.md).

```powershell
./scripts/coverage.ps1              # collect, merge, open the HTML report
./scripts/coverage.ps1 -Projects Domain,Application
./scripts/crap-report.ps1           # rank methods by complexity against coverage
```

Every push to `main` publishes both to <https://status.nornis.munkyc.dev> — per-assembly trend and
the CRAP hotspot table, which is the test-writing backlog ordered by risk rather than by
whatever a percentage is shouting about. The full annotated report stays a build artifact on
the workflow run.

---

## Deployment

Pushing to `main` deploys. [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml)
builds the three images in parallel with the test run, rolls the Azure Container Apps
forward, then **polls `/health` until the new revision serves** and fails loudly if it never
does — gated on tests passing, so images for a failing commit are tagged but never deployed.
Pull requests run [`ci.yml`](.github/workflows/ci.yml) instead: restore, build, test,
vulnerable-package scan, format.

**EF migrations are applied by the pipeline**, after the tests and image builds pass and before
the rollout. They **must stay additive**, so the old revision keeps serving through it. A
migration that fails is rolled back and stops the deploy with the old revision still serving.
Pull requests apply every migration to a throwaway SQL Server with the deploy's own rights.

The deploy signs in to the database as GitHub's Azure identity, which needs its database user
once, created by the SQL server's Entra admin:

```powershell
dotnet run scripts/sql-identity-users.cs -- --deployer <name>=<appId>
./scripts/allow-sql-firewall.ps1 -ClientId <appId>
```

The second command lets it open the SQL server's firewall to its own machine while the migrations
run ([`with-sql-firewall.sh`](scripts/with-sql-firewall.sh)): GitHub's machines come from
addresses the firewall otherwise refuses.

To apply or list migrations from your own machine, see
[`docs/runbooks/migration-missed.md`](docs/runbooks/migration-missed.md). Since 2026-09-08 the
deployed apps reach SQL, Blob Storage and Service Bus as their managed identities; see
`.kiro/steering/azure-hosting.md`.

Infrastructure is provisioned by [`scripts/provision-azure.ps1`](scripts/provision-azure.ps1).

---

## Operations

| Surface | Answers |
|---|---|
| `GET /health` (API) | *Is this deploy broken?* Pending migrations only; names whatever is failing. Backs the Container Apps readiness probe, the deploy poll, and the `ping-nornis-api-health` availability test. |
| `GET /status` (API) | *Are the dependencies healthy?* SQL, blob storage and upload signing, Service Bus, worker heartbeat, and AI per provider (Nornis's Azure OpenAI, and OpenAI, Anthropic, Gemini and OpenAI-compatible keys, each from its own recent calls). Anonymous; names and verdicts only. |
| <https://status.nornis.munkyc.dev> | Both dashboard faces. Hosted on GitHub Pages, deliberately outside Azure, so it still loads when the system it reports on does not. |

[`docs/runbooks/`](docs/runbooks/README.md) has one doc per nameable failure mode, and every
Azure alert links to its own from its description. `./scripts/dlq.ps1` peeks, resubmits and
purges dead-lettered messages; `./scripts/ai-pause.ps1` stops every paid AI call without a
redeploy. The apps hold no credentials for SQL, Blob Storage or Service Bus — each reaches
them as its managed identity, and so do these scripts, as your `az login`.

---

## Repository layout

```text
src/            Application source (see the table above)
tests/          One test project per source project
ci/pages/       The static engineering dashboard published to status.nornis.munkyc.dev
docs/features/  Per-feature design docs, numbered in build order (index in its README)
docs/runbooks/  One doc per nameable failure mode, linked from every Azure alert
docs/           Images
scripts/        Local stack, provisioning, note import, coverage, CRAP, dead-letter queue
.kiro/steering/ Product vision, architecture, and standards that guide the build
```

Two documents are worth reading before changing anything:
[`.kiro/steering/product-vision.md`](.kiro/steering/product-vision.md) for what Nornis is
trying to be, and [`.kiro/steering/coding-standards.md`](.kiro/steering/coding-standards.md)
for how it's built.

---

## Conventions

- Domain vocabulary is deliberate: **Storyline** (never "Thread"), **Source** (never
  "Evidence"), **Artifact**, **Fact**, **Relationship**, **Canon**, **Reveal**.
- Repository pattern over EF Core — application services never touch `DbContext`.
- Authorization is enforced server-side, in application services.
- AI proposes; a human decides. Nothing mutates canon on its own.

---

## License

[MIT](LICENSE)
