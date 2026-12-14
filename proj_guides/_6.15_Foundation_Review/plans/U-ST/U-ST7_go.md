# U-ST7 · You (Tu): the V3 page, chips that open their area · S · skin (one round)
Brief for one worker round (**Sonnet**). Written 14 Dec by the Settings lead. The «you» screen gets its view (today an empty element). The page stays as V3 (SE-20). Each chip opens Settings on its area.

Read it whole first. Then read:
- `_ledger.md`, `U-ST4_go.md` (as built: `SettingsOpenRule`, the overlay's open area);
- `decisions/settings-explore-you.md`: SE-05, SE-08, SE-20;
- the study, ST1 §4.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime Runtime/Words` · `python tools/ctx.py Services --focus Runtime/Profile Runtime/Ui/Components`.

**Order and gates:** after U-ST4. One Unity owner.

## Look reference
- `screens.json` **st-15** (`st1_00d_today_you.jpg`, «Visto · V3»):
  - the head with the chips (Expert · Normal · Premium);
  - the numbers;
  - My list;
  - the Settings row.
- **Landscape:** the panel in a left column, the list and Settings beside it (SE-05). No print: lines SE-05, named.
- The empty-list sentence «Ainda não há lugares para ver aqui.» (SE-05).

## Goal
1. `YouView` (`AppShell/Runtime/You/Screen/YouView.cs`) mounted on «you» (`AppShellRegistrations.cs:53`; `AppScreensHost.cs:277`'s empty element goes). Words from `you_*`.
2. Chips read `ProfileService.Resolved`:
   - audience → «Expert»/«Fun»;
   - length → «Normal» (SE-25);
   - theme → «Premium»/«Playful» (SE-08: style and audience separate).
3. Chip taps open the «settings» overlay on an area: Expert/Normal → guide, Premium → look. «Change» → the page with no area open.
4. Numbers and My list: read the existing sources (places seen, saved list). Where a source does not exist in Unity, show the row with its empty state and name it.

## What exists
| Piece | State |
|---|---|
| «you» screen registration (offline form), `you_*` words | existe: AppShell/Runtime/AppShellRegistrations.cs:53, AppShell.words.json |
| `ProfileService.Resolved` | existe |
| `YouView` | nada encontrado |
| My list / stats sources | check at STEP 1; name each «existe: <owner>» or «nada encontrado» |

## Steps
1. View + chips + the open area (st-15).
2. Numbers, My list (or empty states, named).
3. Walk; tests.

## Tests
- PlayMode, new: `YouSceneTests` (the chips show the profile; Expert → Settings with Guide open; Premium → Look open).
- Kept: `AppScreensSceneTests`.
- **Planted break, seen red once:** Premium opens Guide → `YouSceneTests` red; revert.

## Stop condition
Stop when the st-15 sheet's diff list is filled, landscape is named «no print», and the filters are green.

## Report
`round-close` + sheet + diff list + the sources table.

## Open questions (recommendation taken; go on)
1. A source missing for the numbers. Rec.: show the row with «—» and name the owner who should feed it; never a placeholder number.
