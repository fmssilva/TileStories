# U-ST3 · Home ⚙ = Wall settings, and the one-time «saved for every» line · S · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Settings lead. The AR screen's ⚙ stops opening the empty Settings page and opens the Wall settings panel (U-ST2's part), anchored to the gear. «⚙ All settings» opens the Settings overlay; until U-ST4 it is the empty page and says so. It also builds the one-time line (SE-26) as a reusable host call, which U-ST6 uses.

Read it whole first. Then read:
- `_ledger.md`, `U-ST1_go.md` and `U-ST2_go.md` (as built);
- `decisions/settings-explore-you.md`: SE-12, SE-26, SE-27, SE-28, SE-29, SE-37;
- `decisions/ar-screen.md`: AR-05 (⚙ = settings, ⚌ = filters), AR-21.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime/Main Runtime/AppShellActions.cs Runtime/Data Runtime/Words` · `python tools/ctx.py Services --focus Runtime/Choices Runtime/Ui/Components/Settings Runtime/Ui/Components/Messages`.

**Order and gates:** after U-ST2. One Unity owner.

## Look reference
- `screens.json`: **st-01** (the panel on the AR screen), **st-02** (motion), **st-13** (the one-time line: its look; U-ST6 triggers it from the item).
- The wall behind stays live and visible below the panel. The «Reconstruction» label and the arch stay in view (st-01).
- The rows:
  - Names on the wall · Arrows to places off the screen · Life on the tiles (switches);
  - Wall mini-map (Auto · Always · Off).
  - **No** «The wall's photo» row in the panel (SE-12, AR-21: it lives in Settings › Wall settings).
- ST1's st1_01 had the same four rows as a bottom sheet. Only the form changed (SE-28); the rows stand.

## Goal
1. `MainScreenSettings.top` «settings» → `AppShellActions.Settings` opens `TsSettingsPanel` anchored to that gear (not the overlay), titled `settings_a_wall` («Wall settings»; the words file is checked or fixed).
2. Rows = the Wall area's rows from U-ST1's row registry (keys `visitor.wall.labels/pointers/life/minimap`), drawn with `TsSwitch` / `TsSegmented`. They write through `VisitorChoices`.
3. Readers:
   - If the AR/Wall views already read a matching setting, wire them.
   - If not, the switch saves and the walk says «saved; reader → Wall domain».
   - Never build a Wall reader here.
4. «⚙ All settings» → the «settings» overlay with `SettingsOpenRule.OpenArea("wall")` passed as its open area (U-ST4 reads it). The panel closes first.
5. **The one-time line:** `SavedForEveryHost.Say(key, words)` shows `TsNotice` (toast, solid ground, bottom above the bar) only when `SavedForEveryRule.ShouldSay` is true, then marks the key seen.
   - Here it is only tested.
   - U-ST6 calls it from the item.
   - The Wall panel's own switches never trigger it: a setting is not a remembered choice.

## What exists
| Piece | State |
|---|---|
| The ⚙ item and `AppShellActions.Settings` (toggles the overlay) | existe: AppShell/Runtime/Data/AppShellSettings.cs:111, AppShellActions.cs:31,67 |
| «settings» overlay (empty page) | existe: AppShellRegistrations.cs:68, AppScreensHost.cs:277 |
| `TsNotice` toast | existe: Services/Runtime/Ui/Components/Messages/TsNotice.cs:14 |
| `TsSettingsButton/Panel`, `VisitorChoices`, `SavedForEveryRule` | U-ST2 / U-ST1 |
| Unity readers of names/arrows/life/minimap | nada encontrado here (Lab `P.prefs.*` only): name each in the walk |

## Steps
1. The gear opens the panel (print st-01, motion st-02).
2. Rows bound to the choices; the toggles survive a relaunch.
3. «All settings» → the overlay with the open area.
4. `SavedForEveryHost` + test.

## Tests
- PlayMode, changed: `MainScreenSceneTests` (gear → panel anchored, not the overlay; «All settings» → overlay with area «wall»).
- PlayMode, new: `WallSettingsPanelSceneTests` (Names off → `visitor.wall.labels` false, saved; relaunch → still off).
- EditMode, new: `SavedForEveryHostTests` (says once; New visitor → says again).
- Kept: `AppScreensSceneTests`, `CompositionRootGuardTests`.
- **Planted break, seen red once:** the gear still toggles the overlay → `MainScreenSceneTests` red; revert.

## Stop condition
Stop when the st-01 sheet's diff list is filled, the motion frames match st-02, a toggled switch survives a relaunch, and the filters are green.

## Report
`round-close` + sheet + diff list + the list «setting → reader exists? / reader → Wall domain».

## Open questions (recommendation taken; go on)
1. A Wall switch with no reader yet: show it, or hide it until the reader exists? Rec.: show it (it saves, and the reader comes with the Wall round). An Editor switch per row (1.3.3) can hide it for a pilot.
