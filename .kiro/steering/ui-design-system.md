# UI Design System

> **Amendment (2026-12-26, Nornis 3.44, "this app has siblings"):** Dave asked for one bar shared
> by every munkyc.dev app, leading back to munkyc.dev. `MunkycBar` is the last thing on every
> public page and on every page of the member app, below that page's own footer; the ink canvas
> and a workspace (Capture, Prep's Design) have no footer and no bar. It is the one element that
> ignores the theme: its dark ground, contour lines, colours and two typefaces are the same in
> every app and in light and dark, so they are literals in `app.css` and not tokens. Nothing else
> may borrow them. Its words are fixed too: the fonts hold only the letters they use. With it,
> a page shorter than the window now ends at the window's foot.

> **Amendment (2026-11-12, Nornis 3.40, "the sources list opens on the sessions"):** Dave asked
> for the Sources list to be filterable by type and to open on session notes. It has a Type row
> above the Status row, the Codex's pattern (several chips or All). With no `?type=` it shows the
> sessions, every type `SourceTypeDisplay.IsSession` counts (typed, handwritten, imported and
> transcribed), so a backlog import is not hidden; `?type=all` shows everything. A way back to
> the list from a source that is not a session (`Links.SourcesShowing`: Capture after saving,
> the source page's crumb) asks for every type, so the source just left is on the list. A
> list that opens filtered says so with its lit chips, never with a hidden default.

> **Amendment (2026-11-12, Nornis 3.36, "the text on a sheet"):** Dave asked for a source's
> text to sit on white. A source's own text (its notes or transcription, and the text extracted
> from its files) now reads on the sheet it is edited on: the read-only `NotesEditor` keeps the
> editor's surface (`--mud-palette-surface`, white on the paper side, the raised ink on the dark
> side) and padding, with a divider-coloured edge in place of the input line and no toolbar.
> This is the one deliberate exception to "sections are typographic, no box in a box" below:
> the section around it stays typographic, the sheet is the record itself. The editor's surface
> is the token on both sides; nothing hard-codes `#FFFFFF` for it any more.

> **Amendment (2026-11-12, Nornis 3.32, "one word for each thing"):** a walk of the whole app
> at 3.31 found seventy places where a reader had to stop and work something out, most of them
> the same few causes. Dave asked for all of them fixed. What is now the rule, on top of the
> notes below:
>
> - **Reader-facing words.** The code's vocabulary (`domain-model.md`) is unchanged; these are
>   the words on screen. An Artifact is an **entry** ("the Codex" is the collection). A Source's
>   `OccurredAt` is its **session date** for anything played at the table and its **date**
>   otherwise (`SourceTypeDisplay.DateLabel`). The campaign in play is the **current campaign**.
>   The AI's summary of a campaign is the **campaign recap**. Convergence is **Ready to reveal**.
>   Sending a Prep adventure through extraction is **Add to the record**. A source is **Draft**,
>   **Waiting**, **Reading**, **In the record** or **Failed** (`SourceStatusDisplay.Label`),
>   and a button that starts the reading says so ("Save and read", "Read now").
> - **Labels, not stored values.** A pick list, chip or caption never prints an enum name or a
>   payload key. Each kind of value has one `…Display.Label`; `SelectShowsALabelTests` reads the
>   components and fails on a select that prints its own value.
> - **One date format.** `DateDisplay` is the only place a date is formatted: "8 Oct 2025",
>   read in UTC, because a session date is stored as midnight UTC of the day that was picked and
>   the reader's zone must not move it. Date pickers show the same format.
> - **Numbers a person can use.** Money is dollars and cents (`DisplayText.Money`). Extraction
>   confidence is mentioned only when it is low (`DisplayText.LowConfidence`), and never on the
>   public site.
> - **The sidebar lists places, not views.** A second way of looking at the same things is a
>   toggle on the page (Storylines: Cards, Timeline, Journey), not a second entry. People at the
>   table are one place (Party: players, characters, accounts, invites). The sidebar must fit a
>   1440 by 900 window without scrolling; it has fifteen entries. A page's heading is its sidebar
>   label (Capture, which opens on "Tell Nornis what happened", is the one that keeps its own).
> - **Sentence case** for every label, chip, button and tab, MudBlazor's tabs included.
> - **A toggle of icons carries words** (or a visible label beside it), and a filter row says
>   what it filters.
> - **Actions on a thing sit at its head.** An entry's rarely used actions (Enrich, Merge, Remove)
>   are a menu beside its name, not cards under its content.
> - **Ask before what cannot be put back.** Removing art and dismissing a finding confirm in
>   place. A bulk action under a filter names its count and asks first.
> - **A tab is a step.** Choosing a tab pushes browser history, so Back returns to the tab
>   before.
> - **Review's Edit is a form** (`ProposalEditForm`); the proposal's JSON is behind "Advanced".
>
> Where this note and the sections below disagree (the Navigation list still names Canon and
> Costs as sidebar entries), `NavGroups.cs` is the authority on what is in the sidebar.

> **Amendment (2026-11-08, Nornis 3.22, "the welcome page is a call to action"):** Dave asked
> for a /welcome that is more visually compelling and says "sign in and try this out". The page
> now opens on the demo world's key art (a static copy in `wwwroot/images/welcome/`, the same
> picture as `key-art.jpg` in the demo template), set beside the headline under feature 42's rule:
> the picture fades into the page, the words sit on paper. It fills the first screen on a desktop
> window and is a strip above the words on a phone; the public site still scrolls as a page. Its
> one primary action goes to `/start/demo`, which signs the visitor in and opens their demo world
> with the tour. The short centred stonemark rule now sits at the foot of the welcome page's
> closing band rather than its hero, which is no longer centred; the Features hero keeps its own.

> **Amendment (2026-11-08, Nornis 3.18 and 3.19, "the window stays still"):** Dave asked that
> the window be the same height everywhere and the editing boxes be what scroll. On a desktop
> window (at least 960px wide and 560px tall) the member app is an app shell: the sidebar and the
> top bar stay put and the pane beneath the top bar (`.nornis-pane`, which holds the page and the
> footer) is what scrolls. The pane is a size container, so anything that must fit what can be
> seen sizes to `100cqh` rather than `100vh`; a sticky rail sticks inside the pane. An editable
> notes editor never grows taller than the pane, scrolling its text under a toolbar that stays.
> A page being edited (Capture, a source or character sheet in edit mode; `EntityPage
> Workspace`) is a workspace too: its columns scroll on their own and a `nornis-fill` chain gives
> the editor the height its fields and buttons leave, so they stay on screen.
> A page that is a workspace (`.nornis-workspace`, Prep today) fills the pane on a window at least
> 1200px by 600px: nothing on it scrolls but its columns, and the footer steps aside. A phone, or
> a window too short for a fixed frame, scrolls as a page, as before. The public site is
> unchanged.

> **Amendment (2026-11-07, feature 42, "the world is the hero"):** after a UX review found every
> page the same white card on the same paper, so that one world looked like any other, Dave chose
> to let the world's own imagery and a meaningful use of colour into the interface. What changes,
> on top of the Nornis 2.0 note below (which otherwise stands):
>
> - **Key art.** Each world may have one landscape image, uploaded or generated on the creator's
>   key. Home and the public world page open on it, faded into the page so text always sits on
>   paper. With no key art the hero falls back to the world map the reader can already see, then
>   to type alone. Imagery is the world's content, not chrome texture: the "Do not use" list under
>   Logo Direction still holds, and nothing in the interface is drawn to look like parchment or
>   stone.
> - **Type colours.** Each artifact type has one muted colour (table in
>   `docs/features/42-world-as-hero/design.md`, constants in `NornisTheme`). It appears on the
>   type's icon tile and small kind label only, never on running text, links or buttons.
>   Terracotta remains the one accent and still means action; semantic colours (success, warning,
>   error) still mean state.
> - **Pictures where the world has them.** Adventures show as book covers in Prep; the Map takes
>   the full content width.
> - **Status chips only when not resting** (3.14): Active entries, Processed sources and Party
>   visible items carry no chip; the exceptions are what a reader scans for.
> - **Buttons and tabs are sentence case** (3.14), set once in the theme's button typography.
>   Uppercase with tracking is kept for the small eyebrow labels.
> - **The sidebar brand is one row** (3.14): logo and wordmark, no tagline, so every nav group
>   fits on a laptop screen. The world switcher carries the identity.
>
> The "Aim for" bullet *Clean cards with slightly stronger contrast than the body* is joined by:
> *one picture per page at most, and only the world's own*.

> **Amendment (2026-09-11): the Codex route is `/codex`.** The note below that the rename was
> "presentation only" and the route "still `/artifacts`" no longer holds: the Web pages moved to
> `/codex` and `/codex/{key}` (and `/w/{slug}/codex` on the public site). `/artifacts` remains as a
> redirect stub for old links. The API paths and the domain term `Artifact` are unchanged.

> **Amendment (2026-08-01):** the "Suggested starting palette" under Visual Tokens below
> is exactly that — a starting point, and the shipped app has moved past it. The authority
> is `src/Nornis.Web/Components/NornisTheme.cs`, which calls itself the single source of
> truth for Nornis colours and is what MudBlazor renders from. Every value differs by a
> few points (body `#F5F1E9` not `#F8F5EF`, navy `#0E2E4A` not `#0F1F2D`, slate `#5E6B7A`
> not `#6D7A80`), and the status colours the palette leaves as prose are concrete there:
> success `#4E9A6B`, warning `#C08A2E`, error `#B5533F`. Typography is likewise real
> rather than suggested — Cormorant Garamond for display and brand, Inter for body, with
> a 12px corner radius. Read the theme file when building anything; the palette below
> records the intent it grew from. The engineering dashboard in `ci/pages/` is the one
> place those values are duplicated by hand, because it deploys to GitHub Pages and can
> never import from the app.

> **Amendment (2026-09-09):** the "Artifacts" entry under Navigation is labelled **Codex** in
> the shipped UI (e7bcf02, 2026-07-16 — "Adopt Codex for the artifact collection across the
> app"). The rename is presentation only: the route is still `/artifacts`, the domain term is
> still Artifact, and nothing in `domain-model.md` changes. The navigation list as a whole is a
> recommendation the sidebar has since outgrown (Timeline, Locations, Library, Convergence and
> Admin sit beside it); the sidebar in `src/Nornis.Web/Components/Layout/` is the authority on
> what is there today.

> **Amendment (2026-09-10):** the sidebar is now four groups rather than a flat list, as data
> in `src/Nornis.Web/Navigation/NavGroups.cs` (feature 24, phase A): **Play** — Home, Capture,
> Review, What you learned; **World** — Codex, Storylines, Timeline, Map, Library, Sources;
> **Table** — Campaigns, Party, Members; **GM** (GMs only) — Reveal, World memory, Settings. A
> search box under the world switcher and `Ctrl+K` open a quick switcher that jumps to any
> campaign, character, entry, session or document by name; the top bar carries a breadcrumb in
> the world's own structure instead of a search field. The "Recommended primary navigation"
> under Navigation below is the 2026-06 sketch; `NavGroups.cs` is what is there.

> **Amendment (2026-09-10): the stonemark's two ornaments are reusable.** `Stonemark.razor`
> draws the rule-with-diamond from under the logo's N and the branched rune from above it, in
> secondary ink at reduced opacity — never the accent, which the Nornis 2.0 note below reserves
> for the action and the active nav icon. Where they sit, and nowhere else without a reason:
> the rule between every entity page's header and its reading (`EntityPage`), under the title
> of each prose public page, and short and centred at the foot of the two landing heroes; the
> rune on the three large empty states (no world, no sources, nothing to review). This is the
> "subtle cues used sparingly" bullet under Product Vibe made concrete; it is not permission
> to ornament every card.

> **Amendment (2026-09-10, Nornis 2.0):** the surface is paper (feature 24, phase C). Three of
> the "Aim for" bullets under Product Vibe no longer hold — *Deep blue sidebar/navigation*,
> *Restrained aged-gold accents*, and *Clean cards with slightly stronger contrast* — and the
> palette under Visual Tokens is superseded twice over. What ships, and what `NornisTheme.cs`
> pins with tests:
>
> | Token | 1.x | 2.0 |
> | --- | --- | --- |
> | Page | `#F5F1E9` | `#FAF8F3` |
> | Sidebar | `#0E2E4A` block | `#F0ECE3` tint behind a `1px #E3DED3` hairline |
> | Ink | `#16293B` | `#1C1F24` |
> | Secondary | `#5E6B7A` | `#6B7079` |
> | Lines | `#E7E0D3` | `#E3DED3` |
> | Accent | gold `#C4A15A` on badges, active nav, eyebrows, links | terracotta `#8B4A3C` on the primary action and the active nav icon, nowhere else |
> | Display and reading serif | Cormorant Garamond | Newsreader |
> | Chrome sans | Inter | IBM Plex Sans |
> | Radius | 12px, cards 16px | 6px chrome, 10px cards |
>
> Gold survives on the stonemark and the public hero, where it is the brand's colour rather
> than the interface's. Links are ink with an underline. Inside the page template
> (`EntityPage`) sections are typographic — a rule between them, not a box in a box;
> `nornis-card` keeps its box for proposals, snapshots and the Home cards. The record's own
> text (`nornis-reading`, also every markdown surface) reads in Newsreader at 16px on a 680px
> measure; everything else is Plex. The vibe words — *calm, durable, archival, modern premium
> software* — still hold, which is the test the change had to pass.

## Product Vibe

Nornis should feel like a calm, modern world Loremaster with a durable, archival identity.

Not:

- Generic admin dashboard
- Dense enterprise CRUD app
- Heavy fantasy parchment UI
- Folder-based wiki with a chatbot stapled on
- LARP-styled rune-and-stone interface
- Medieval game UI

Aim for:

- Light theme first
- Warm off-white body background
- Clean cards with slightly stronger contrast than the body
- Deep blue sidebar/navigation
- Deep blue-grey text
- Restrained aged-gold accents
- Subtle strata/topographic/geologic cues used sparingly
- Strong rune/stone-inspired logo as the primary mythic anchor
- Clean typography
- Low-friction review workflows

The product should feel like modern premium software with a mythic archival identity: durable, calm, intelligent, and trustworthy.

## Brand Metaphor

Preferred metaphor:

```text
Many sources feed one enduring epic.
```

The rune/tree mark represents many sources feeding a single trunk. In product terms, notes, journals, transcripts, handouts, images, maps, links, and ideas feed the durable world record.

The UI should no longer lean on the thread/weaving/rope motif as its primary metaphor.

Use supporting language such as:

- Every source leaves a mark.
- Your world, remembered.
- Built from every source.
- Shaped into story.
- What is remembered, endures.

Use strata/geologic cues sparingly:

- Subtle layered line patterns in backgrounds or empty states.
- Source pages may refer to source material as layers beneath the world record.
- Canon pages may lightly evoke bedrock, durability, and accepted truth.

Avoid turning the app into geology software with swords. The metaphor should support the UI, not become homework.

## Logo Direction

The preferred logo direction is the stonemark / rune-like N:

- A strong N-shaped glyph.
- A small branching rune/tree mark that symbolizes many sources feeding one trunk.
- Deep blue field or text.
- Ivory/stone glyph treatment where appropriate.
- Minimal aged-gold accent.

Use the stone/rune identity as a brand anchor, not as permission to texture every surface.

Do not use:

- Literal stone textures across the whole UI.
- Parchment panels.
- Heavy fantasy ornamentation.
- Medieval borders.
- Ropes, woven threads, spinning wheels, looms, axes, ravens, helmets, or Celtic knots.

## UI Framework

Use MudBlazor plus custom CSS/design tokens.

Do not rely on default MudBlazor styling alone. Defaults are acceptable for scaffolding but final UI should have a distinct Nornis feel.

## Navigation

Recommended primary navigation:

```text
Ask
Capture
Artifacts
Storylines
Canon
Sources
Costs
Settings
```

### Ask

The AI Loremaster interface.

### Capture

Create sources: session notes, journal entries, GM notes, uploads, web links, handwritten notes.

### Artifacts

Browse structured world knowledge.

### Storylines

Narrative arcs, mysteries, quests, investigations, rivalries, prophecies, and unresolved developments. This is a filtered artifact view where `Artifact.Type == Storyline`.

### Canon

Truth-state view over accepted facts and relationships.

### Sources

Raw input ledger. Formerly "Evidence" in earlier thinking.

### Costs

Token and dollar usage.

### Settings

World and user configuration.

## Core Screens

### World Home

Should answer:

- What world am I in?
- What should I review?
- What changed recently?
- What can I ask?
- What sources need processing?

Primary CTA:

```text
Tell Nornis what happened
```

Supporting copy:

```text
Add notes, journals, transcripts, images, maps, or links. Nornis will shape them into your world record.
```

### Capture Source

A simple input experience.

Fields:

- Source type
- Title
- OccurredAt
- Body / upload / URL
- Visibility

On submit:

- Store source
- Enqueue extraction
- Show processing status

Processing copy should avoid weaving language.

Good:

```text
Reading source...
Shaping the record...
Source processed
Review proposed updates
```

Avoid:

```text
Weaving source...
Threads found
```

### Review Queue

Review proposals should be easy to accept one-by-one.

Each proposal card should show:

- Change type
- Target artifact/fact/relationship
- Proposed value
- Rationale
- Confidence
- Source citation
- Accept / Edit / Reject

Include batch actions only when safe.

### Artifacts

Cards or list view of artifacts.

Artifact card:

- Name
- Type
- Summary
- Status
- Confidence
- Recently updated date
- Connected artifacts

Artifact detail:

- Summary
- Facts
- Relationships
- Storylines
- Source references
- Change history

### Storylines

Storyline card:

- Name
- Status
- Last advanced
- Summary
- Connected artifacts
- Open questions
- Player-visible vs GM-only indicators

Suggested page copy:

```text
The stories in motion.
```

### Canon

Canon should show accepted truth state.

Sections:

- Recent canon changes
- Disputed facts
- Hidden GM facts
- Rumors
- Confirmed world state

Suggested page copy:

```text
What is remembered, endures.
```

Use bedrock/strata language only where it clarifies the concept. Do not overuse it in labels.

### Sources

Source ledger.

Source card:

- Title
- Type
- OccurredAt
- CreatedAt
- CreatedBy
- Processing status
- Number of proposals generated

Suggested page copy:

```text
The layers beneath your epic.
```

### Costs

Cost dashboard.

Display:

- Today
- This week
- This month
- By world
- By user
- By operation type
- By model
- Token totals
- Estimated dollar totals

## Visual Tokens

Suggested starting palette:

```text
Body background: #F8F5EF
Card background: #FFFDF8
Primary text: #172A36
Sidebar/nav: #0F1F2D
Aged gold accent: #C4A15A
Slate secondary: #6D7A80
Success: muted green
Warning: muted amber
Danger: restrained coral/red
```

Cards should have enough contrast to stand apart from the body background. Use subtle border, shadow, or tonal difference; avoid heavy texture.

## Accessibility

- Use semantic HTML.
- Ensure keyboard navigation for proposal review.
- Ensure color is not the only indicator for confidence, truth state, or visibility.
- Keep contrast high enough in light theme.

## Tone

The product should be warm, confident, and slightly magical, but not twee.

Avoid excessive fantasy jargon in operational areas.

Good:

```text
Review proposed updates
Source processed
Ask the Loremaster
Every source leaves a mark
```

Too much:

```text
The Oracle has divined sixteen fragments of destiny from thine parchment
```

We are building a useful app, not a dinner theater incident.
