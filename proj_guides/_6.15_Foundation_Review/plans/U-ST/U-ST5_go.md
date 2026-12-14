# U-ST5 · «Most used» = the onboarding in compact; Look and reading in the onboarding's design · S · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead. **Rewritten 14 Dec for SE-49** (simple v1, SE-47).

The developer asked for this:
- The top of the Settings page is the onboarding's questions in a compact form: Style · Light/Dark · How long · How I talk · Language. «All settings» follows.
- «Look and reading» uses the same design.

What is no longer here (kept in the study for after v1):
- the 4 preview cards (SE-40);
- the «Setting preview» App-tab part (SE-42);
- the wall live preview and the heard sample;
- choose the guide (SE-43). Its 7.1 row is U-GU7b's.

Read it whole first. Then read:
- `_ledger.md`, `U-ST4_go.md` (as built);
- `proj_guides/domains/settings/settings_ontology.md` («Most used» and §1–2);
- `decisions/settings-explore-you.md`: SE-45, SE-47, SE-48, SE-49;
- `decisions/entry.md`: EN-01 and the lines that fix the onboarding's questions and look.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime/Onboarding Runtime/Settings Runtime/Words` · `python tools/ctx.py Services --focus Runtime/Profile Runtime/Ui/Components`.

**Order and gates:** after U-ST4. One Unity owner. No cross-domain file.

## Look reference (the mockup is the skin, never the Lab)
- **The onboarding's design** (EN-01, L3g, the approved prints): `proj_guides/_4.2_TileStories_Lab/design_review/l3g/look.jpg` (Style: the two picture cards Premium · Playful; Light/Dark) and `l3g/visit.jpg` (Who's exploring: Expert · Fun cards with their line; the EN · PT pill top right; How long).
  - The Unity `ChooseView` as built is the same design: reuse its pieces, never redraw them.
- **Compact:** the same controls, smaller.
  - One row per question: a caps label + the control.
  - The Style and How I talk cards become a two-card row at half height (picture or icon + word, no line).
  - Light/Dark and How long are segmented.
  - Language is the EN · PT segmented, only with 2+ languages.
  - Then the caption «ALL SETTINGS» and U-ST4's area cards.
- **The page's top** in `screens.json` st-03 (`st1c_03_page_A.jpg`): use only its frame (head, search, the «ALL SETTINGS» band). Its four preview cards are **replaced** by the compact onboarding; the diff list says «replaced: SE-49».
- **Look and reading open** (st-05): Style = the onboarding's two cards (full size, as in `l3g/look.jpg`); Light · Dark · Auto (SE-45); Text size = the onboarding's text-size control; Language.
  - No preview sentence, no swatches (SE-42 dropped).
- No print of the compact form exists. Build it from these lines, mark «no print: SE-49», and ask the dev on the sheet (question 1).

## Goal
1. **«Most used» band** at the top of `SettingsView`:
   - the onboarding's questions, in the onboarding's order;
   - only those the onboarding asks on this wall (`D.app.onboarding` `ask*`: a question the wall does not ask is not shown);
   - Text size and Interests stay out of the band (the band is the five of SE-49).
   - Each control writes `ProfileService.Set(field, value, SettingsSource)`.
2. **Reuse:**
   - The controls come from `ChooseView`'s sections (`AppShell/Runtime/Onboarding/Screen/ChooseView.cs`), with a **compact** size option added to them. That adds a size, never a copy.
   - Both clients (onboarding, Settings) read the same words (`onb_*`, `style_*`, `aud_*`, `length_*`).
3. **Look and reading** (U-ST4's area) draws the onboarding's full-size Style cards, not a segmented.
4. Light or dark = Light · Dark · Auto (SE-45).
   - The page repaints at once on change.
   - Auto = the phone's (`IDeviceAppearance`).

## What exists
| Piece | State |
|---|---|
| `ChooseView` (the onboarding's questions: style, mode, text, audience, lang, length, interests) | existe: AppShell/Runtime/Onboarding/Screen/ChooseView.cs:50 (tests `ChooseViewTests`) |
| `ProfileService.Set` + `SettingsSource` | existe: Services/Runtime/Profile/ProfileService.cs |
| Onboarding words | existe: AppShell.words.json |
| a compact size for the onboarding's controls | nada encontrado: added here |

## Index change (the Architect applies at the go)
- 1.3.3 + «Most used» (read only): «the onboarding's questions in compact (1.3.2 decides which)».

## Steps
1. Compact option on `ChooseView`'s sections (onboarding prints identical).
2. The band at the top of the page (st-03 frame).
3. Look and reading with the onboarding's cards (st-05).
4. Walk; tests.

## Tests
- PlayMode, new: `SettingsMostUsedSceneTests`:
  - the band shows the 5 questions the LivingRoom onboarding asks, in its order;
  - tapping Playful sets `theme` and repaints;
  - a wall that does not ask Language → no Language row.
- Kept: `ChooseViewTests` (EditMode, onboarding unchanged), `SettingsPageSceneTests` (PlayMode, U-ST4).
- **Planted break, seen red once:** the band ignores the onboarding's `ask*` switches → `SettingsMostUsedSceneTests` red on the no-Language wall; revert.

## Stop condition
Stop when the onboarding prints are identical before and after, the st-03 / st-05 sheets have filled diff lists («replaced: SE-49», «no print: SE-49» named), and the filters are green.

## Report
`round-close` + sheets + diff lists + the onboarding before/after pair.

## Open questions (recommendation taken; go on)
1. No print of the compact form. Rec.: build it from the lines, put the sheet in the report, and ask the dev to approve it before U-ST7.
2. Text size: in the band, or only in Look and reading? Rec.: only in Look and reading (SE-49 names five; the phone's own size is the default).
