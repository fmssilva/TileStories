# 6.13 · The Design System kit for M2.0

The pure parts of M2.0 "Design system" (`_6.0` §4 row M2.0, §2 registries, §5; `_7.0_Domain_Briefings/M2_design_system.md` §5-§6;
`_6.12_Plan_Audit/E_config_design_system.md` §3-§4): the action registry and the item list, the theme as data with its resolve, its
design cells and its one generated sheet, the shared enter and exit presets, and the literal guard's rules. Each is ported from the
Lab where it is decided, else from the plan, with records and EditMode tests, ready for the M2.0 builder to place under
`Assets/Framework/` and compile. Nothing here has touched the Unity project.

- **What it holds:**
  - the app's one action registry: register, find, resolve an unknown key with its reason, offers, label, pin, stays, run, the Editor's choices and the guard's problems (`ActionRegistry`, `ActionDef`, `ActionContext`);
  - the item list every host holds (`ItemRef`, `ItemListSpec`) and its rule: the author's order, unknown and unoffered items dropped (the unknown named), icon and words, the label, the pin, a cap that warns and returns what it hides (`ItemListRule`);
  - the theme as data (`ThemeTable`, `TokenDef`, `KnobOptionDef`, `KnobDef`, `CellValue`) and its resolve for a look (`ThemeTableRule`: the Lab → Unity parity reference);
  - a design cell for style × mode with each style's own (`ThemeCellRule`: the fourteen knobs, On tap's Recipe, any component option);
  - the one generated sheet: its root classes, their order and their declarations, and the classes a root carries (`GeneratedSheetSpec`);
  - the nine presets (Rise, Pop, Fade, Grow, Reveal, Drop, Slide, Side and the exit Fade) on the motion tokens, gated by M2's `MotionRule` and a look's form (`EnterExitPresetRule`);
  - the literal guard's patterns, files and ratchet (`LiteralGuardSpec`, in the tests).

  In all: 6 rule types + the guard's spec, 4 record files (27 types; 3 result types sit beside their rules), and **60 NUnit tests in 7 fixtures (97 runs: 55 tests + 42 cases)**, on the Lab's own data: its 11 actions and three On tap lists (`LabActionsFixture`), its whole theme (`LabThemeFixture`, 355 tokens, 44 options: 41 of 15 knobs and the 3 of the sun state) and what the Lab itself resolves and writes from it (`LabThemeExpected`: 6 looks, the 61-rule sheet).
- **What it is not:** the generator's writing, the ThemeAsset's new kinds, ThemeController, the UI Toolkit views, UiMotion, `ItemListField`, the gallery, the entry screens, the assets (§3).
- **Reused, never duplicated:** M2's (`_6.8`) `ScopeCell`, `ScopeField`, `ProfileValues` (every cell read), `MotionRule` (every motion decision), `TextStepRule` (the steps and the 13 pt floor), `EffectForm` (a look's floor). The compile check builds against M2's `Runtime/`.
- **The map:** `PORT_MAP.md`.
- **Compiled and run:** §6.

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Records/ItemRef.cs` | `Services/Runtime/Records/` (beside `ScopeCell`) | `TileStories.Services` (L1): Data holds it (question 1) |
| `Runtime/Records/ActionRecords.cs`, `Runtime/Rules/Actions/*.cs` | `Services/Runtime/Ui/Actions/` (new) | `TileStories.Services.Ui` (L2) |
| `Runtime/Records/ThemeTable.cs`, `Runtime/Rules/Theme/*.cs` | `Services/Runtime/Ui/Theme/` (beside `ThemeAsset`), `Rules/` subfolder | `TileStories.Services.Ui` (L2) |
| `Runtime/Records/EnterExitPreset.cs`, `Runtime/Rules/Motion/EnterExitPresetRule.cs` | `Services/Runtime/Ui/Motion/` (new; `UiMotion` beside it) | `TileStories.Services.Ui` (L2) |
| `Tests/EditMode/*.cs` (6 fixtures + `LabActionsFixture`, `LabThemeFixture`, `LabThemeExpected`) | `Services/Tests/EditMode/` | `TileStories.Editor.Tests` |
| `Tests/EditMode/Guards/*.cs` | `TestKit/EditMode/Guards/` (beside `AssemblyLevelTests`) | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity, the Lab exporter, the mutations | — |

- Namespaces: the rules and records `TileStories.Services` (Services.Ui's root namespace); the tests and the guard spec `TileStories.Editor.Tests`.
- Let Unity make every `.meta`. A grep of `Assets/` on 2026-12-01 found none of the kit's type names in use.
- **The asmdefs:** nothing new. `TileStories.Services.Ui` already references `TileStories.Services`; the rules use only `System`, `System.Linq`, `System.Globalization`, `System.Text.RegularExpressions`. Wall (L4), which reads the item list for On tap, already references `TileStories.Services.Ui`. `TileStories.Data` keeps its one reference (Services) because `ItemRef` is in Services.
- **Order:** M2's Services kit first (`ScopeCell`, `ProfileValues`, `MotionRule`, `TextStepRule`, `EffectForm`), then this kit. The M3 kit (`_6.9`) compiles on this one (On tap's lists).
- **Placed (M2.0):** every file at its path above; 105 of 105 EditMode runs green in Unity (the kit's 97 + `ServicesMotionRuleTests`). The asset side: `ThemeAsset` holds the table (`ThemeAssetTable.ToTable`, `ThemeTableImport` from `LabThemeFixture`), `ThemeParityTests` holds it to `LabThemeExpected`, `UiKitGuardTests` runs `LiteralGuardSpec`.

## 2 · Using it in M2.0

- **Actions:** one `ActionRegistry` built at boot; each domain's Host calls `Register(new ActionDef(...))` for its actions (Card: card; Guide: tour, guide, ask; Album: save; Wall: the media slot through `OnTapRule.MediaSlot`; the media domain: then_now, gallery, model_screen, pano; Routes: take). A duplicate key stops the boot with both names.
  - `ActionRegistryTests` (`_6.0` §1): the boot's registry has `Problems()` empty, and every item of every shipped list resolves (`ItemListRule.Problems` empty on LivingRoom's and the Panorama's data).
  - 1.3.1 `app.screens.actions.the-app-s-actions` (view): `All` with name, icon, words, the lists it fits (`Scopes`) and Used in.
- **Every host's list** (action bar, ✦ menu, On tap, guidance buttons, What next?, keepsakes, clip, card top bar, onboarding, Settings, Explore, search tools): its owner declares an `ItemListSpec` (name, scope, cap) in code, and draws `ItemListRule.Resolve(items, registry, spec, ctx).Shown`. `Hidden` and `Problems` go to DevLog on a device and to the row's ⚠ in the Editor.
- **The Editor's item-list row** (`kind: itemList`, `ItemListField`): the Action dropdown is `registry.Choices(spec.Scope)`; "+ Add" is `ItemListRule.NewItem`; the ⚠ lines are `ItemListRule.Problems`; Icon, Words (Aa), On/Off, move and remove edit the `ItemRef` (one Undo step each).
- **The theme:** the ThemeAsset gains the kinds and options the table has (question 2). `ThemeUssGenerator` writes `GeneratedSheetSpec.Rules(asset.ToTable(), fontLibrary.Has)` in order; `ThemeController` sets `GeneratedSheetSpec.RootClasses(table, mode, picks, MotionRule.LevelOf(profile.Motion), profile.Text, D.app.motion.reduced == "cut")` on every app root; nothing is rebuilt on a change.
- **The picks:** `ThemeCellRule.KnobsAt(ThemeCellRule.KnobsOf(table), appCells, wallCells)` is M2's `ProfileRule.Resolve` knobsAt. A component option or a screen's design field declares a `KnobDef` and reads `ThemeCellRule.Resolve`. The Editor's ⚠ on a knob row is `ThemeCellRule.Problems`. 1.2.1's rows (`app.design-system.looks.accent` ... `motion-level`) write the cells through M2's `ProfileValues.Set`.
- **The parity test** (M2 step 0 #1): `ThemeTableRule.Resolve(asset.ToTable(), mode, picks, text)` equals `LabThemeExpected.Looks` for the 6 looks; `GeneratedSheetSpec.Rules(asset.ToTable())` equals `LabThemeExpected.Sheet` (as `GeneratedSheetSpecTests` does on the fixture). Until the asset holds the 98 proposed tokens, the test lists what is missing.
- **Motion:** `UiMotion.Enter(el, preset, index)` reads `EnterExitPresetRule.Plan(preset, profile.Motion, reduced, resolver, index, look's floor)`: Still adds nothing; otherwise `StartClass`, then `EndClass` on the next frame; a stagger sets `style.transitionDelay` from `DelayS` (a token's value, not a literal). Exit is the same with `exit_fade`, the element removed on `TransitionEndEvent` (or at once for Cut and Still). The surfaces: `EnterExitPresetRule.Surfaces` (toast, dialog, panel, bubble, notice). 1.2.5 `app.design-system.motion.enter-and-exit-presets` lists `Presets` read only.
- **The guard** (`UiKitGuardTests`, M2 step 0 #8): walk `Assets/Framework/**` and `Assets/Apps/**`, keep `LiteralGuardSpec.Scanned`, `Check` each file, and compare its count with the allowlist through `Verdict` (Fail names each hit; Lower asks for the allowlist to come down). The allowlist starts at today's legacy (SearchUI 9, ZoomControl 6, TourCaption 1 colours; ~166 px lines in 8 view USS; ~148 `Color(...)` calls), counted by the first run.

## 3 · What Unity still needs (the builder's)

- **The generator** (`Services/Editor/Theme/ThemeUssGenerator.cs`): write the spec's rules in order (selectors, `Uss` values, `InUss` only), keep its notes and font urls; `ThemeUssStaleTests` stays the gate.
- **The ThemeAsset:** the kinds tints (numbers), shadows (a sprite key + tint: no geometry), gradients (a colour pair); every knob's options (15 knobs, 41 options) and the sun state's three (item 17); a style option's `own` and type (Fredoka); the Reduced option's cut set; `ToTable()`.
- **ThemeController:** the root classes; `ts-reduce-cut`.
- **UI Toolkit controls:** the 23 component views + one USS per family, tokens only (`.ts-` classes); the 7 card parts gain the Playful and knob rules; Playful's 34 frames as 9-slice sprites; shadows as tinted 9-slice children; glass = the dense tint.
  - Status: built (M2.0c) -- segmented, slider, tile, stamp, sheet, top bar, dialog, bubble (TsRoughFrame in Playful), badge, progress bar / segments / ring, media frame, chip row with its edge fade, `TsMaskedImage` (UI Shader Graph, the four motifs); the card parts' Playful rules (block frame, page foot, Next up, nav bar; Locate pin, Open Row and the opener stay on tokens). Not yet: chat-message forms, slider eras / bands / ticks (WallTime's), the stamp's dashed slot (a sprite), Bleed.
- **UiMotion** (Enter, Exit) over the plans; **MotionService** (M2) for the resolved motion.
- **`ItemListField`** (PoiEditor, ReorderableList) for `kind: itemList`: §2.
- **The gallery** `DevTools/ComponentGallery`: 4 roots (Premium/Playful × light/dark) on one panel, every component in its states.
- **The entry screens** (Start, Hello › Choose, consent, Settings) from kit views only.
- **The tests:** `ActionRegistryTests`, `UiKitGuardTests`, the parity test, each preset ending at opacity 1 within its duration at each level (PlayMode).

## 4 · Registries and drawers

- **Owned:** `ActionRegistry` (Services.Ui). Joined: none (M2's `ScopeDeclarations` gains each `KnobDef`'s field).
- **Drawers** (PoiEditor shell + Services' `Editor/`):
  - `ap:look` 1.2.1 (`app.design-system.looks.*`): one design-cell row per knob, `ThemeCellRule`;
  - `ap:tok` 1.2.2 (DEV): one family accordion per `TokenKind` × cell, read from the table; Awaiting and Approved marks from `TokenState`;
  - `ap:motion` 1.2.5: the presets (read only) and Under Reduce Motion;
  - `ap:acts` 1.3.1: the registry's view;
  - the row kind `itemList` (`ItemListField`): every item list, On tap's three first (`app.screens.on-tap.buttons`, `.media`, `.found`, M3).

## 5 · Decided while porting (the builder's, to confirm)

1. **A taken action key is an error at boot**, naming both actions (the Lab replaced silently). An empty key too.
2. **A label wins:** an action's `Label(ctx)` (state: "Continue: step 5 of 13") over the item's words, over the action's own. An item copies the action's words when added, so the author's words would otherwise always hide the state.
3. **The cap never hides silently:** `Resolve` shows the first `Max`, returns the rest as `Hidden` with an `OverCap` problem naming them; the Editor warns on the list as written. Off items are left out and never counted.
4. **An unoffered item is not a problem** (a place without a 360 view); an unknown or misplaced one is, naming the list, the item's place and the key.
5. **A pinned action** goes to the head when offered; several pinned keep their order.
6. **A cell naming no option** shows the style's own, and `ThemeCellRule.Problems` names it (the Lab laid nothing for it).
7. **The wall's slot wins whole:** a wall that declares a knob reads only its own cells; an empty one shows the style's own, never the app's (the Lab's `wallThemeAt`).
8. **The cut rule is always written** under `.ts-motion-reduced.ts-reduce-cut`; the root carries `ts-reduce-cut` when Under Reduce Motion is Cuts (the Lab rewrote its sheet; Unity's sheet is built in the Editor, the author's pick is runtime data).
9. **The sheet writes** colours, lengths, numbers, durations, easings (as USS keywords) and tints; never a Lab-only token, a shadow or the gradient (sprites and C#).
10. **An exit preset moves nothing:** only the exit Fade is decided.
11. **The guard reads** every `.uss` and `.cs` under a `/Runtime/Ui/` or `/Screen/` folder, never `Generated/`, tests, `Editor/`, `TestKit/` or `DevTools/`; a hex counts only after a colon (a selector's `#name` is no colour); `transparent` is a named colour (`--ts-clear` exists).
12. **The Editor's lines** are English and name the list and the item ("On tap › Buttons, button 2: ...").
13. **The presets' values are final** (round L1b, `services/motion.js` MOTION_PRESETS, approved on its first flow): Rise `--ts-space-3` / slow / `--ts-ease`; Pop from 0.92 / 0.28 s (`--ts-duration-pop`) / `--ts-ease-emphasis`, a row staggered by `--ts-stagger` (0.04 s, at most 6 items); Fade `--ts-duration` / `--ts-ease`; Grow from 0.6 at the anchor / slow / emphasis; Reveal (picture rises through its frame) `--ts-duration-reveal` 0.48 s / `--ts-ease-emphasis-out`; Drop from `--ts-space-6` above / `--ts-duration-slower` / `--ts-ease-land`; Slide from the top edge by `--ts-space-3` / base / `--ts-ease`; Side from `--ts-space-6`, tilted by `--ts-tilt`, every other one from the right / slow / emphasis-out; exit Fade 0.17 s (`--ts-duration-exit`) / `--ts-ease-exit` (ease-in-cubic). Premium never overshoots (emphasis, wobble and land are ease-out-circ); Calm: ease-out-cubic, no overshoot; Reduced: a 0.2 s linear fade; Still: none. The kit key of the exit stays `exit_fade` (the Lab's is `exit`).
14. **An action has a role** (story, guide, save, media, play or none: the Lab's `ACTION_ROLES`): `ActionDef.Role`, the key's in `ActionRoles` when it declares none; the button colour family `--ts-role-<role>`.
15. **Five new knobs** (depth, voice, motif, buttons, wobble; 14 slots in all, `ThemeTable.KnobOrder` = the Lab's `THEME_KNOBS`). Each style's own: Premium Layered, Editorial, Arch, Accent, Neat; Playful Flat, Quiet, Soft, Soft, Sketchy. M2's `ScopeDeclarations.KnobSlots` lists the same 14 (the M2 kit synced 2026-12-01), tested for equality.
16. **The M2.0 Unity adds** the Lab's looks need: the `TsMaskedImage` shader (arch, Reveal), the `RoughFrame` spike (wobble), Fraunces static cuts, `LeanToCameraRule` + the contact shadow (depth), the haptics plugin.
17. **The sun is a state, not a knob** (round L1c, the Lab's `THEME_STATES`): `ThemeTable.StateOrder` = `sun`, laid after the knobs; no cell, no scope slot, no `ThemeCellRule` knob. Its options: Normal (lays nothing, so no rule), Bright (Premium: glass near solid, denser chips on a picture, a stronger label shadow), and Bright for Playful (`KnobOptionDef.Style`: the sheet writes `.ts-sun-bright.ts-style-playful`, over the shared one). The root carries `ts-sun-normal` or `ts-sun-bright` (`RootClasses(..., sun)`), which `ThemeController` sets from `BrightLightRule` (M2.0 Unity). `ThemeTableRule.Resolve` ignores states, as the Lab's `themeResolve` does. The new L1c tokens (`--ts-tap-picture`, `--ts-size-panel-title`, `--ts-icon-button-main`, `--ts-tilt-picture`, `--ts-tilt-badge`, `--ts-focus-width`, `--ts-focus-gap`) are plain table data and need no code. `--ts-tilt` is now the words-card tilt (Playful 0.8): the Side preset still reads it (the Lab's `tsSide` does), so its tilt fell from 2.1 to 0.8 degrees; see the report's open point.

## 6 · Compiled and run

Checked outside Unity the same way as the M2 and M3 kits (no .NET SDK on this PC): `_compile_check/build_and_run.sh <scratch>` runs Unity 6's bundled Roslyn on M2's `Runtime/` (once, cached) and this kit's `Runtime/` + `Tests/` + a reflection runner that also runs `[TestCase]`s; C# 9, .NET 6's assemblies, Unity's own `nunit.framework.dll`.

- **0 errors, 0 warnings** (`-warn:4`); **97 of 97 runs pass** (60 tests: 55 + 5 with 42 cases).
- **Mutations:** `python _compile_check/mutate.py <kit> <scratch> [ids...]` copies the kit to a scratch folder and applies **100 mutations** one at a time (A the registry, I the item list, C the cells, R the resolve, G the sheet, E the presets, L the guard; about 20 minutes, one compile at a time). **Each turns at least one test red, and every one of the 86 runs of the first pass was red under at least one (the six added with L1b, E15-E20, and the presets group E1-E20 re-run on 2026-12-01: all red; the four added with L1c, G13-G16, the sun state, and G2: all red).** Among them the Lab's: the card metrics not laid (test10g, R1), an empty design cell showing nothing (call 37 b, C3), the cap truncating silently, an unknown item dropped silently. Seven were silent on the first run and were fixed: R7 was dropped (laying the style last changes nothing today: no later knob writes a style's token), G4 and E2 no longer break the compile, and E5, L8, L9, L17 and L19 gained the test case that catches them.
- **The Lab fixtures** are written by `node _compile_check/export_lab_theme.js <lab src> <kit>` from the Lab's own `core/theme.js` (its `themeResolve` and `applyTokens`, run in a Node sandbox). Run it again when the Lab's theme changes; the tests then show what moved.

**Only Unity can check:** `ItemRef` lists through JsonUtility (`on` true for a missing key); the regexes and LINQ in Unity's .NET Standard 2.1 profile; the Test Runner finding the `[TestCase]`s; USS accepting `var()` inside a custom property and the generated selectors' specificity (4 classes over 3); `TransitionEndEvent` timing on a device.

## 7 · Open questions, each with a recommendation

1. **Where `ItemRef` lives.** Services.Ui's rule reads it and Data's documents (OnTapSettings, the action bar's) hold it. The options are:
   - (a) `ItemRef` in Services (L1) beside `ScopeCell`, the registry and the rule in Services.Ui (L2): Data keeps its one reference;
   - (b) everything in Services.Ui, and `TileStories.Data` gains a reference to `TileStories.Services.Ui` (allowed: L3 → L2).

   **Recommended: (a).** It is M2's pattern for a value the rules read and Data holds, and Data never sees UI code.
2. **The theme's source of truth.** The options are:
   - (a) the ThemeAsset stays the source, gains the missing kinds and options, and `ToTable()` feeds the generator, the parity test and the cells;
   - (b) a plain `theme.json` in `app/` replaces the asset.

   **Recommended: (a).** Its Inspector, `ThemeUssStaleTests`, `ThemeResolver` and `ThemeContrastTests` keep working; the table is a view of it.
3. **The cut set.** (a) always written under `ts-reduce-cut` (decision 8); (b) the sheet regenerated when the author changes Under Reduce Motion. **Recommended: (a).** A runtime pick cannot regenerate an Editor-built sheet.
4. **The presets' values:** decided in round L1b, see §5 item 13. Closed.
5. **The list kinds** (`ActionScope`): place, app, guide, keepsake, card (E §3). **Recommended:** keep these five; an action with none fits every list; a new kind is a code change with its first list.
6. **The guard's allowlist.** (a) a C# table in `UiKitGuardTests`; (b) a JSON file. **Recommended: (a).** One place, and each lowering shows in the diff beside the test.

## Kit 2 (the same day): On tap on this kit

The M3 Wall kit's On tap (`_6.9`) now holds its three lists as `ItemRef`s and resolves them through `ItemListRule`; its Line is a `KnobDef` read by `ThemeCellRule`. See `_6.9_M3_Wall_Kit/README.md` §7.
