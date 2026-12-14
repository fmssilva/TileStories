# U-ST1 · Choices and settings rows, the engine (Services) · M · engine (one round)
Brief for one worker round (**Sonnet**). Written 14 Dec by the Settings lead; simplified 14 Dec for simple v1 (SE-47..49). It covers what every later U-ST block reads. Everything here is plain C# with EditMode tests: no view, no USS, no print.

Read it whole first. Then read:
- `_ledger.md` (this folder): what exists, the cross-domain list.
- `decisions/settings-explore-you.md`: SE-10, 16, 19, 21, 23, 31, 34, 36, 45, 46, 47, 48; the ontology `proj_guides/domains/settings/settings_ontology.md`.
- `decisions/media.md`: MD-651..654.
- `decisions/detail-card.md`: DC-344, DC-361.
- The study's data and code trees: `design_review/st1_settings.html`, `#st1c` «No Editor · no código · nos dados», `#st1b` (same title) and ST1 «Na estrutura do código / Nos dados». The newest one wins where they differ.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `unity-test-run`, `round-close` (`editor-rows` only if a row is touched: none planned).

**ctx:** `python tools/ctx.py Services --focus Runtime/Profile Runtime/Saves Runtime/Rules/Saves Runtime/Ui/Screens Runtime/Records` · `python tools/ctx.py AppShell --focus Runtime/Data Runtime/AppSaveSlices.cs Runtime/AppStudy.cs`.

**Order and gates:** after U-AT2 (one Unity owner). Nothing visible changes, so there is no print gate.

## Goal
1. **The visitor's choices registry (MD-651; owner: the Services prefs slice).**
   - A domain declares a choice with `ChoiceDecl {key, owner, values[], default, words}`. The key is `visitor.view.*` for view choices and `visitor.wall.*` for the wall's switches.
   - `VisitorChoices` reads with `Value(key) = visitor's ?? app default ?? decl default` and writes with `Set(key, value, source)`, raising one `Changed(key)` per change.
   - It stores in the existing `prefs` slice (`ServicesRegistrations.cs:15-20`); the slice's keys grow with each declaration.
   - Never PlayerPrefs. No static mutable state: one instance on the app host, like `AppProfile.Service`.
   - Declared here:
     - **Services:** the existing `visitor.sounds` and `visitor.vibration`, moved onto the registry with no change of key or value.
     - **Wall, on its behalf:** `visitor.wall.labels`, `.pointers`, `.life` (bool, true); `.minimap` (auto · always · off, auto); `.photo` (bool, false; AR-21). The Wall's readers are not part of this block.
     - **Média:** `visitor.view.captions` and `.speed` are **declared by U-ST6**, not here. This block only proves the registry with a test declaration.
   - `ResetViews()` clears only `visitor.view.*` («Back to how the app starts», MD-653). `VisitorReset.NewVisitor` already clears the prefs slice: check that it still does.
2. **Settings rows (SE-23, SE-36).**
   - Areas stay in the **existing `SectionRegistry` host "settings"** (extend it, never a second area registry).
   - New `SettingRowRegistry`: `RowDecl {key, area, words, kind (switch · segmented · chips · link · choice · action), reads (profile field | choice key | action id), keywords[], node}` (no preview field in v1: SE-42 dropped).
   - A domain registers its rows. The view never knows the domains.
   - **No rows** for the three drops (SE-34): Exploring together, Tips stay, Azu's place.
3. **Pure rules (Services/Runtime/Rules/Settings):**
   - `SettingsSearchRule.Match(query, rows, words)`. A row matches on a title prefix or a keyword, case- and accent-free (AOSP; SE-31). The result is grouped by area in the author's order, with the count.
   - `SavedForEveryRule.ShouldSay(key, seen)`. It is true on the first global save of a key, and once only (SE-26); the «seen» set lives in the prefs slice under `visitor.once.saved_for_every`.
   - `SettingsOpenRule.OpenArea(sourceScreen, areas)`. It returns the area of the screen you came from, else none (SE-30; no memory).
4. **Profile:**
   - `include[]` on `VisitorProfile` (DC-344). The values are the place's real sections per DC-361: stories · media · games · questions; empty = all. It goes behind the dev's OK (see question 2).
   - `mode` gets the value `auto` = the phone's (SE-45). Check `ProfileRule` resolves it from `IDeviceAppearance`.
5. **Data** (`AppShellSettings.SettingsScreenSettings`, `AppShellSettings.cs:68-81`):
   - `areas` = guide · look · sound · wall · visit · help (SE-30). `downloads` folds into visit (SE-18) and `ambience` becomes a sub-row (SE-19).
   - `page_sheets {wall, guide}` (SE-36).
   - `areas[].family` (SE-41).
   - **No `most_used[]`.** «Most used» = the onboarding's questions (SE-49), so U-ST5 reads `D.app.onboarding`'s list (the `ask*` switches), not a new list.
   - **Rows = the `[SIM]` lines** of `proj_guides/domains/settings/settings_ontology.md` (SE-48). Declare no row for an `[X]` line.
   - Migrate today's asset values. `AppShellRegistryTests` checks the list.

## What exists (from `_ledger.md`; never rebuild)
| Piece | State |
|---|---|
| `ProfileService`, `VisitorProfile`, `ProfileRule`, `AppProfile` | existe: Services/Runtime/Profile, Records |
| prefs slice (`visitor.sounds/vibration`), `SaveSliceRegistry`, `SliceFileStore`, `VisitorReset` | existe: Services/Runtime/Saves, Rules/Saves |
| `SectionRegistry` / `SectionRule` (host "settings": Downloads registered) | existe: Services/Runtime/Ui/Screens/ScreenRegistries.cs:157 |
| choices registry, row registry, search / saved-for-every / open rules | nada encontrado (searched `ViewChoice\|ChoiceRegistry\|PrefsService\|visitor.view\|SettingsArea`) |

## Files (new unless said)
- `Services/Runtime/Choices/ChoiceDecl.cs`, `VisitorChoices.cs`
- `Services/Runtime/Settings/SettingRowRegistry.cs`
- `Services/Runtime/Rules/Settings/SettingsSearchRule.cs`, `SavedForEveryRule.cs`, `SettingsOpenRule.cs`
- changed: `ServicesRegistrations.cs` (prefs keys from the registry), `VisitorProfile.cs` (+`include`), `ProfileService.cs` (`include` as a list field), `AppShellSettings.cs`, the app asset
- Tests: `Services/Tests/EditMode/VisitorChoicesTests.cs`, `SettingRowRegistryTests.cs`, `SettingsSearchRuleTests.cs`, `SavedForEveryRuleTests.cs`; changed: `ServicesSaveSliceTests`, `AppShellRegistryTests`, `ProfileServiceTests`

## Index change (the Architect applies at the go)
- 1.3.3 `app.screens.settings-and-you.areas`: the new list.
- Remove `app.screens.settings-and-you.your-visit-exploring-together` (SE-34).
- Remove `.the-settings-panel` + `.button` (SE-24).

## Steps
1. Registry + prefs migration (same keys, same values) → tests.
2. Row registry + three rules → tests.
3. Profile `include`, `mode` auto → tests.
4. Data + asset migration → `AppShellRegistryTests`.

## Tests (EditMode feature tier; no PlayMode)
- New: as listed.
  - Search: «text» finds Text size + Captions (by keyword), «capt» finds Captions (prefix), «dinosaurs» finds none.
  - Saved-for-every: true once, then false; cleared by NewVisitor.
  - Open rule: wall → «wall»; an unknown screen → none.
- Kept: `RulePurityTests`, `MutableStaticScan`, `CompositionRootGuardTests`, `LiteralGuardSpec`.
- **Planted break, seen red once:** `SettingsSearchRule` ignores keywords → «text» finds only Text size → `SettingsSearchRuleTests` red; revert.

## Stop condition
Stop when the filters are green and the slice test shows the prefs keys are unchanged for an old save (`visitor.sounds` still read). Also stop and report if `include[]` is still waiting on the dev at the go: build all the rest and leave `include` out, named.

## Report
`round-close` + the final prefs-slice key list + the row registry's public API (for U-ST3..6).

## Open questions (recommendation taken; go on)
1. The MD-651 registry is «U-MD (escolhas)» in `media.md`, but no Média block plans it. Rec.: build it here (its owner by MD-651 is the Services prefs slice); Média declares its keys in U-ST6.
2. DC-344 `include[]` waits for the dev's OK. Rec.: build it (the panel and Settings both need it); if refused, the row only reads DC-361's sections and saves nothing.
3. `visitor.wall.*` has no Unity readers (Lab only). Rec.: declare them now; each reader is the Wall/AR domain's.
