# U-KIT-ONE-LOOK · app-tab (kit) + all clients · the app looks exactly like the kit demo; clients cannot choose a look
Size: L
Stage: plan
Base: cf443e4e4
Paths: TileStories/Assets/Framework/*; TileStories/Assets/Apps/LivingRoom/*; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/test_kit_lint.py; tools/token_lint.baseline; tools/owners.json
Model: Opus, high

Goal: a kit part looks the same in the App tab demo and in every real page, by construction. Today it doesn't, because kit parts expose **look options** that client domains set, or default, on their own:
- `Card/Runtime/Rules/Navigation/NavBarRule.cs:176` — the card has its own `CardNavBarSettings.indicator` with default `pill` (changed in R8 `1fcac25d5`), while the kit demo uses `raised` (the decided cradle, AT-250/NB-06/NB-101).
- `PoiCardSheetView.cs:315` sets `Bar.OverMedia`, which paints a dark token in all 4 looks that the developer never decided.
- The demo pages build their own instances with their own options, so a green demo proves nothing about the app.

Do:
1. **Inventory:** every public look option, variant or flag on kit parts (`Ts*`) — indicator, over-media, size, tone, surface, emphasis… — and every client call site outside `Services/Runtime/Ui` and `Services/LookKit` that sets one. Each is classified:
   - **role/data** (what it is: title text, section list, «this bar sits over a picture»), which stays a client input;
   - **look** (how it looks), which leaves the client.
2. **Clients create kit parts with no look arguments** (developer, 29 Dez: «clientes importam o componente simples, sem args, usando os valores default»). The App tab demo page decides the default; a client passes only content (text, items, actions). Every non-default a client needs today is listed with prints (default vs client) for the developer to decide; until then it falls back to the default.
3. **One look owner:** a look value lives only in the kit, either as a theme token or as an App tab Editor default (one value for the whole app). A client passes role and data only.
   - The card bar uses the decided cradle, the same as the demo. The pill stays only as a kit option in the App tab option sheet.
   - `CardNavBarSettings.indicator` and similar client look settings are deleted, with a data migration if they are stored.
4. **Demo = app:** each App tab demo row builds its part through the same factory or skeleton a client uses, with the app defaults. Options are shown only on the option sheets, never in the «as the app» row.
5. **Guards:**
   - `kit_lint`: a new rule (§27) makes it red when a file outside the kit sets a look member (the list comes from the inventory), **demo pages included (`/Dev/` is read, unlike §8)**: constructor/initializer settings, look enums (e.g. `Bar.OverMedia`), settings fields (e.g. `CardNavBarSettings.indicator`). The baseline only shrinks and holds only his decided exceptions (e.g. `TsPointLayer` no-frame).
   - A PlayMode test compares the resolved style of each part in its demo row and in its real page: card bar, main bar, top bar (page, over picture, over text), dock head, path list, search, On tap, card paper. The key fields are size, colour, opacity, radius, indicator shape and the gradient stops. They must be equal.
6. **Guide button rule (developer, 29 Dez):** exactly one picture of the guide mascot on screen.
   - If the mascot is on screen (panel, walking Azu), the Guide button shows the AI symbol ✦.
   - If it is not, the button shows the mascot's face.
   - Applies to both bars. Check it against today's DC-192/353 and prove it with prints.

Out: glass strength (U-KIT-GLASS-SEEN), top bar over-picture colour value (U-KIT-TOPBAR-E: the **value**; this round only moves the choice into the kit), text weight (U-KIT-TYPE-WEIGHT).
Look: `proj_guides/domains/navbar/validation/validation.md` §0-§3 and img 01, 04, 05; `proj_guides/domains/app-tab/validation/validation.md` (N, TB rows) and img n2, tb1; `TestEvidence/review_29dez/audit_real_vs_kit.md`.

## Defaults decided 29 Dec (U-KIT-REAL-VS-DEMO, page BwtcqRDwPs7iCQ6LDJM7ks)
The kit default per part; demo AND app use it with no look arguments:
| Part | Default |
|---|---|
| Main bar | APP (Explore = binoculars); the demo copies it |
| Search bar | APP field (mic + filters inside); exists ONLY on the wall/home screen, never in a place page. Remove the demo situation that shows search together with the top bar |
| Search results | later (Search domain) |
| Card bar | DEMO: raised disc + sinking bar (NB-101); the pill goes |
| Top bar | DEMO; open: over an image (rec. follow the look) |
| Dock | DEMO (tb3 paper); the Guide panel at home uses the kit dock |
| Notices | fix to the inverse tone (b4) in the kit |
| On tap | APP recipe (Premium card with photo, Playful balloon), pending his OK |
| Card paper | from the GLASS-SEEN paper sheet |
| Item page | APP item bar + DEMO text panel, pending his OK |
| Gallery | DEMO |
| Explore page | DEMO (List skeleton) |
| AR panel | kit TsPanel + TsListRow |

## Pack
- Decisions in force: AT-250 (cradle: the chosen disc rises, the bar sinks −1), NB-06 (both bars), NB-18 (the lit ✦ does not deform), NB-101, DC-192/353 (one Azu face), the guide button rule above.
- Mockups: navbar `screens/barra-cartao*.jpg`, `barra-principal-looks.jpg`; the App tab demo rows of TsNavBar and TsTopBar (they are the reference: «mete a app igual à demo»).
- Real app first: before/after prints of the real LivingRoom screens beside each demo row, 4 looks, 1x via `ScreenPrint`.
- Restrictions: fix at the kit owner; clients pass data and role only; a file touched is cleaned whole; confirm each fix with its own tests; commit list includes deletions.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | each part: demo row and real page side by side, identical, 4 looks; card bar = cradle | img: TestEvidence/rounds/U-KIT-ONE-LOOK/demo_vs_app.jpg | identical | open: missing TestEvidence/rounds/U-KIT-ONE-LOOK/demo_vs_app.jpg |
| 2 | code | no client sets a look member | script: kit_lint | pass | open: proof must start with img: / test: / run: / file: / n/a: |
| 3 | code | demo vs real resolved style equal for every listed part | test: DemoEqualsAppSceneTests | pass | open: no results newer than the code in TestEvidence/rounds/U-KIT-ONE-LOOK |
| 4 | navigation | card bar cradle on section choice; guide button follows the one-mascot rule | test: PoiCardNavBarSceneTests | pass | open: no results newer than the code in TestEvidence/rounds/U-KIT-ONE-LOOK |
| 5 | editor | the moved look choices are App tab rows with ▶ demo; the card's look rows are gone | test: EditorIndexTests | pass | open: no results newer than the code in TestEvidence/rounds/U-KIT-ONE-LOOK |
| 6 | data | stored client look settings migrated or dropped | test: CardDataMigrationTests | pass | open: no results newer than the code in TestEvidence/rounds/U-KIT-ONE-LOOK |
| 7 | settings | n/a: no visitor choice changes | n/a | — | open: proof must start with img: / test: / run: / file: / n/a: |

- **Defaults page (29 Dez):** https://claude.ai/artifact/BwtcqRDwPs7iCQ6LDJM7ks — proposed default per component; build list in `U-KIT-ONE-LOOK.kit_changes.md`. Waits for his OK on the red list.

## Developer decisions 29 Dec, afternoon (override the proposals on the defaults page)
- **ONE surface, no overrides (his comments on every strip):** every bar, panel, dock, card paper, item text panel, notice, search and AR panel uses THE one glass (`--ts-surf-glass-tint` / `--ts-surf-glass-a` per look, ONE GLASS 21 Dec, the value fixed by U-KIT-GLASS-SEEN). No part, look or page sets its own opacity, tint or «solid»: the Premium-dark main bar without transparency is a defect. Drop my proposals «card paper near-opaque», «bar paper», «dark looks charcoal/indigo», «dock near-opaque paper». `--ts-surf-glass-solid` stays only in the uses `_app-tab.md` already lists (photo plates).
- **Top bar = one surface:** the bar is the one glass as a gradient across the WHOLE bar (full width of its parent, up to its top edge, fading at the bottom as TOPBAR-D); buttons, path and filters sit ON it. The buttons get no surface of their own different from the bar's (today the discs over an image show another surface: defect).
- **The other proposals on the red list are OK** (top bar over image follows the look; On tap recipe; item page = demo text panel + app item bar; Explore list; AR panel kit parts; notices inverse TONE within the one glass; celebration; the 3 defects; gallery and the rest stay).
- **The paused U-KIT-GLASS-SEEN working-tree changes** (TsVolume, TsGlassSource, VolumeRule.Seen, ScreenPrint, the glass Editor row) are taken into this round and committed with it; its open item (search light looks 0.76 vs 0.70) is fixed here.
- **Proof the developer wants:** prints of the App tab demo pages with every part created WITH NO LOOK ARGUMENTS, 4 looks, one strip per part, plus the demo = app test.

## Developer feedback 29 Dec, 15:00 (parts sheets)
- The proof is ONE final print per real variant of each part (e.g. nav bar: main, card), 4 looks, the part alone, default state. No repeated rows from many demo pages.
- Many demo pages repeat the same part: each variant gets ONE canonical demo. The duplicates are listed in this round and removed in the follow-up round U-KIT-DEMO-DEDUP (S).

## Developer comments 29 Dec, 15:50 (final defaults page) — in force
- **The ONE glass value = what TsTextPanel (item text panel) shows today**, per look; in the two DARK looks +0.02 opacity. This answers the open per-look glass question.
- **Every surface uses it:** panels (goal panel, Guide panel…), chips, chip rows, buttons, item bar, dock, bars. No opaque buttons or panels anywhere (he found chips and several panels opaque, the dark goal panel more opaque than the rest).
- **Sunk bar (sub-row):** the one glass + the sunk shading and glow for depth (never 100 % transparent where there is no shading); over a panel it reads nearly opaque by stacking, not by its own value.
- **Glint line on buttons/chips:** today a straight white line on top; it must follow the button's curve as a real glint (all 4 looks).
- **Proof:** a test measures the SEEN opacity of every surface part on the demo prints and fails if any part differs from the token (extend GlassSeenSceneTests to all surface parts).

## Developer, 29 Dec 16:xx — the rule in plain words (overrides any plan line)
- Use the biggest kit component AS IT IS. Never pass a configuration argument, in clients, demo pages, or inside the kit (a kit part built from smaller kit parts uses them with no arguments).
- Each look value exists ONCE in the code base, in its token. The glass opacity appears in exactly one place; no part, page or kit file repeats it or passes it.
- Acceptance: `kit_lint` red if a surface token's value (tint/alpha per look) is written as a literal anywhere outside the theme token file, or if any call passes a surface/opacity/colour argument to a kit part. Baseline 0. Print the grep count of the glass alpha literals in the report: must be 1 per look.
