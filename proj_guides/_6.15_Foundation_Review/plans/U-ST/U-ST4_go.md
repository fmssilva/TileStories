# U-ST4 · The Settings page: one page, the six areas, their rows, search and mic · L · skin (one round; split at step 4 if the context runs short)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead. The «settings» overlay gets its view.

The page:
- one scroll over the dimmed wall;
- six area cards, each recognisable by its family-colour icon tile;
- one area open at a time (Open Row › expand), opening on the area you came from;
- every row of the six areas, from the row registry;
- live search with Find's mic and a no-result state.

The «Most used» cards and the previews are U-ST5's: here their slot is left empty. Page shape A is **pending dev (c)**. If the dev picks B (hub), steps 1–2 change to a tile grid that opens a page per area, and everything below the area header stays.

Read it whole first. Then read:
- `_ledger.md`, `U-ST1_go.md`..`U-ST3_go.md` (as built);
- the study `design_review/st1_settings.html`, all three rounds;
- `decisions/settings-explore-you.md`: SE-03, 04, 15→30, 16, 17, 18, 19, 24, 25, 30, 31, 33, 34, 39, 41, 44;
- `decisions/media.md` MD-653; `decisions/detail-card.md` DC-343, DC-361; SU-01 (session foot).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime Runtime/Words` · `python tools/ctx.py Services --focus Runtime/Settings Runtime/Choices Runtime/Ui/Components Runtime/Ui/Packs Runtime/Ui/Screens` · `python tools/ctx.py Find --focus Runtime/Screen/Search` (read only) · `python tools/ctx.py Guide --focus Runtime/Mascot Runtime/Data` (read only, plus the one new file below).

**Order and gates:** after U-ST3. One Unity owner. **Cross-domain:** one new file in Guide (step 3) with the Guide lead's OK; Find is read only; `NavTint` moves from Card to the App tab (ED-15: a 2nd client), with card prints identical.

## Look reference (sheets: `screens.json` st-03, 04, 05, 06, 07, 08, 09, 10, 11, 12)
- **st-03** top of the page.
  - The page's top is 44 pt under the screen top, with the wall dimmed behind.
  - «Settings» in the title face + ✕; search box + mic.
  - Then «ALL SETTINGS» and six cards: icon tile 40 pt in its family colour mixed 16 % on the panel; title 16 bold; status line 13 in ink-2; ⌄.
  - The «MOST USED» band is U-ST5's: leave its slot, named.
- **st-04** Wall open:
  - the header takes the wall photo (gradient light to clear, right), ⌃ in a panel disc;
  - group titles in caps in the area's colour;
  - rows in a sub-card one step in, thin lines only between rows;
  - the open card has a 1.5 pt ring in its colour.
  - The live wall preview is U-ST5's (slot, named).
  - **No «Later» group** (SE-44).
- **st-05, st-06**: the rows. The previews and the mascot cards are U-ST5's.
  - st-06: the newest print drops rows that are still decided. Build the full list from st1b_06 + st1_04b:
    - How deep · What you like (chips) · How I talk · What I include (DC-361 chips + «Then and now is part of Media.») · Voice · Tips;
    - **More** (Speed · Music · Games on the tour · Quiz · Suggestions · Mascot).
- **st-07, st-08**: no ST1c print. ST1's rows in the ST1c skin («no print in this skin: lines SE-17/18/19»).
  - Help and about is last, with no colour (meta).
  - New visitor asks in place (SE-03).
  - The foot shows the session code + version (SU-01).
- **st-09, st-10, st-11**: search typing / voice / none (ST1c skin for 10 and 11).
- **st-12**: an area opens (motion).
- Looks: none printed beyond Premium light. The other three looks come from the tokens only and are named «no print».

## Goal
1. `SettingsView` (`AppShell/Runtime/Settings/Screen/SettingsView.cs`) mounted on the «settings» overlay (`AppScreensHost.cs:277`'s empty element goes).
   - The ⚌/⚙ meaning holds (AR-05).
   - The page opens with `SettingsOpenRule.OpenArea(source)` open and scrolled to; the rest closed.
   - One open at a time: the host closes the others.
2. **Area cards** = `TsOpenRow` Expand with a family tint.
   - Move `NavTint` (Card) up to the App tab as `FamilyTint` (Services/Runtime/Ui/Theme). Card takes it as a client; card prints are identical.
   - Mapping (SE-41): guide → guides · look → stories · sound → media · wall → ar · visit → visit · help → meta (meta = no colour).
3. **Rows from the registry**, each domain registering its own (SE-23):
   - Services: look (Style, Text size, Language, Light or dark), sound (Sounds + Sound of the place, Vibration, Captions → `visitor.view.captions` once U-ST6 declares it, else named, Reduce motion), visit (Downloads = mount `DownloadsView`; Maps app; How you like to view = the read-only list of the `visitor.view.*` choices + «Back to how the app starts» = `VisitorChoices.ResetViews`), help (Welcome, Show me tips and questions again, Privacy, About, New visitor in place, foot).
   - Wall: the rows U-ST3 drew, + «The wall's photo, not the camera».
   - **Guide** (cross-domain): `Guide/Runtime/Settings/GuideSettingsRows.cs` registers the guide area's rows. They read and write `ProfileService` (length, interests, audience, `include` if U-ST1 built it) and the guide's own (voice, tips, speed, music, games, quiz, suggestions, mascot on/off).
     - What I include = DC-361's sections (the union of all in Settings).
     - The guide panel's own ⚙ sheet (DC-343) is **not** here (Guide domain block).
4. **Search (SE-31):** the box filters live with `SettingsSearchRule`.
   - Matching rows show under their area's header (icon tile + name), the matched part underlined, and the count line.
   - The **mic** = Find's `VoiceSearchController` behind a small adapter (read only; no Find change). «Listening… say a setting» with the wave; the words appear in the box as heard.
   - No result: `states` empty («No setting matches «…»», hint words, «Ask the guide» → the guide's ask with the query), then the areas closed.
5. Words: reuse `settings_*`; new keys are only the ones the prints show and the file lacks (listed in the report). «Normal» everywhere (SE-25).

## What exists
| Piece | State |
|---|---|
| «settings» overlay, `SectionRegistry`/`SectionRule` host "settings", `settings_*` words | existe (see `_ledger.md`) |
| `DownloadsView` | existe: Services/Runtime/Ui/Packs/DownloadsView.cs:14 (not mounted) |
| `VoiceSearchController` + `SearchOverlayView` mic | existe: Find/Runtime/Screen/Search |
| `NavTint` | existe: Card/Runtime/Navigation/Screen/NavItems.cs:162 (moves up) |
| `VisitorReset.NewVisitor` / `AppStudy.NewVisitor` | existe |
| `TsOpenRow`, row registry, rules, choices | U-ST1/U-ST2 |
| `SettingsView`, guide settings rows, `FamilyTint` | nada encontrado |

## Index change (the Architect applies at the go)
- 1.3.3: «Settings shows» describes one page with areas; «Areas» = the six in order with On; + «Search» (keywords per row, read from each domain's row).
- 1.2.1 or 1.2.4: «Family tint» (the move).
- Remove the stale 1.3.3 rows (SE-24) if U-ST1 did not.

## Steps
1. View + area cards + open rule (st-03, st-12).
2. `FamilyTint` move + card before/after.
3. Rows: Services areas, Wall, Guide (the cross-domain file) (st-04..08).
4. Search + mic + none (st-09..11). **Split point:** if the context runs short, stop after step 3 with a green build and report; step 4 becomes U-ST4b.
5. Walk; tests.

## Tests
- PlayMode, new: `SettingsPageSceneTests`:
  - opens on «wall» from the gear (Wall open, the rest closed);
  - opening Look closes Wall;
  - a switch writes its key;
  - New visitor asks in place, then resets;
  - Back to how the app starts clears only `visitor.view.*`.
- PlayMode, new: `SettingsSearchSceneTests`: «text» → 2 rows under Look and Sound; «dinosaurs» → none state + Ask the guide; the mic adapter fed a fake transcript filters the same.
- EditMode, kept: `AppShellRegistryTests`, `CompositionRootGuardTests`, `UiKitGuardTests`, `NoMascotLiteralsTests`, `ThemeTokenGuardTests`.
- **Planted break, seen red once:** the page opens with every area open → `SettingsPageSceneTests` red; revert.

## Stop condition
Stop when every sheet in the list has a filled diff list (rows marked «U-ST5» for the previews, «no print» named), the card before/after prints are identical, and the filters are green.

## Report
`round-close` + sheets + diff lists + the row list per area with its owner + the new word keys.

## Open questions (recommendation taken; go on)
1. Guide rows written by U-ST4 in a Guide file vs a Guide block. Rec.: U-ST4 writes the one registration file, with the Guide lead's OK at the go; logic stays in `ProfileService` and the guide's own settings.
2. «Ask the guide» from no-result: open the guide panel with the query (rec.) or nothing until the Guide wires it? Rec.: open the panel's ask with the query if `GuidePanelView` exposes it; else hide the button, named.
3. Area order on the page: the author's order in 1.3.3 (rec.) vs a fixed order.
