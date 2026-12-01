# 6.13 · The Design System kit's port map

Lab paths: under `proj_guides/_4.2_TileStories_Lab/lab_src/src/`. C# paths: under this kit (`Runtime/`, `Tests/EditMode/`).

## Counts

| | Ported | Not ported | Total |
|---|---|---|---|
| `core/theme.js` functions and tables | 13 | 15 (DOM, contrast, additions list) | 28 |
| `screen/router.js` action registry | 3 (`ACTION`, `actionDef`, `doAction`) | the screen and overlay registry (AppShell, M2 #7) | |
| `world/on-tap.js` item lists | 2 (`tapItems`, `TAP_ROW_MAX`'s rule) | On tap itself: M3 kit (`_6.9`) | |
| `editor/world-rows.js` `wrTapList` | 3 (the add, the over-cap warning, the unknown warning) | the drawing and the clicks: `ItemListField` | |
| `services/motion.js` | 0 new (M2 kit's `MotionRule`, reused) | | |
| Lab keyframes (enter and exit) | 7 as 4 presets (`tapRise`, `onbin`, `gdin`, `fdlPop`, `tapPop`, `tapFade`, `ts-fade-out`'s fade) | the other ~24 local ones: L1 round | ~31 |
| Lab checks | test10g's per-cell check (6 looks, 355 names), applyTokens' sheet (61 rules), test15j [row] and [enter] kernels | test10g's ThemeAsset / `Theme.default.uss` comparison: Unity's own `ThemeUssStaleTests` | |

Rule types: 7 (`ActionRegistry`, `ItemListRule`, `ThemeCellRule`, `ThemeTableRule`, `GeneratedSheetSpec`, `EnterExitPresetRule`, and `LiteralGuardSpec` in the tests). Records: 4 files, 25 types (+ `ResolvedTheme`, `SheetRule`, `SheetDeclaration` beside their rules).

## 1 · `screen/router.js` → `Runtime/Rules/Actions/ActionRegistry.cs`, `Runtime/Records/ActionRecords.cs`

| Lab | C# |
|---|---|
| `ACTION` (the one table) | `ActionRegistry` (one instance, registration order) |
| `actionDef(key, spec)` | `Register(ActionDef)`: a taken or empty key throws (the Lab replaced silently) |
| spec `{name, icon, word, offers(p), stays, run}` | `ActionDef` (+ plan §2: `Label(ctx)`, `Pin`, `Scopes`) |
| `offers(p)` reading a place's card | `Offers(ActionContext)`: the place's id, card and host facts |
| `doAction(key, ...)` (throws on unknown) | `Run(key, ctx)`: false when unknown or not offered |
| the Editor's action dropdown (`Object.keys(ACTION)`) | `Choices(scope)` |
| — (plan §1 `ActionRegistryTests`) | `Problems()`: no name, icon, words or run |

## 2 · `world/on-tap.js` `tapItems`, `editor/world-rows.js` `wrTapList` → `Runtime/Rules/Actions/ItemListRule.cs`

| Lab | C# |
|---|---|
| `{action, icon, word}` | `ItemRef` (+ `on`, plan §2) |
| `tapItems(list, p)`: registered, offered, icon and word fallback | `Resolve(items, registry, spec, ctx)`; the label wins (decision 4) |
| `.slice(0, TAP_ROW_MAX)` | `Shown` (the first `Max`) + `Hidden` + an `OverCap` problem |
| `wrTapList`'s "⚠ n buttons: the phone shows the first 5" | `Problems(items, registry, spec)` |
| `wrTapList`'s "⚠ x is not an action of the app" | an `Unknown` problem, naming the list, the item's place and the key |
| `wrTapList`'s "+ Add a button" | `NewItem` |
| `TAP_ROW_MAX` and the list names | `ItemListSpec` (declared in the owner's code) |
| `wrTapList`'s move, remove, foldout, Undo | **not ported**: `ItemListField` (ReorderableList, one Undo step per edit) |

## 3 · `core/theme.js` → `Runtime/Records/ThemeTable.cs`, `Runtime/Rules/Theme/*.cs`

| Lab | C# |
|---|---|
| `D.theme` `{key, defaultMode, shared, card, modes, knobs, type}` | `ThemeTable`, `TokenSet`, `TokenDef`, `ThemeModeSet`, `KnobOptionDef`, `ThemeTypeDef` |
| a token's flags `proposed`, `awaiting`, a developer string, `lab` | `TokenState` (Unity, Approved, Awaiting, DeveloperApproved) and `LabOnly` |
| `THEME_KINDS` | `TokenKind` (the enum's order is the lay order) |
| `THEME_KNOBS` | `ThemeTable.KnobOrder` |
| `themeOptions`, `themeOption`, `themeModeSet` | `Options`, `Option`, `ModeOrNull` |
| `themeResolve(mode, picks)` | `ThemeTableRule.Resolve(table, mode, picks, text)` |
| `themeRef`, `themeRgba`, `themeStepped`, `THEME_TEXT_FLOOR` | `RefOf`, `Rgba`, `Stepped` (over M2's `TextStepRule.Size`) |
| `applyTokens`, `themeRule`, `themeFontRule`, `themeTextRules`, `themeSizes` | `GeneratedSheetSpec.Rules` |
| `themeCss`, `THEME_EASE` | `GeneratedSheetSpec.Css` (the Lab's form), `Uss` (keywords), `EaseCurves` |
| `themeClasses`, `THEME_CLASS` | `GeneratedSheetSpec.RootClasses` |
| `services/motion.js`'s `theme.rules` cut rule | rule 4: `.ts-motion-reduced.ts-reduce-cut`, always written (decision 3) |
| `themeStyleOwn`, the style option's `own` | `KnobOptionDef.Own`; `ThemeCellRule.KnobsOf` |
| `wallThemeAt` + `pv` for a knob (`core/scope.js`) | `ThemeCellRule.Resolve` (over M2's `ProfileValues`), `KnobsAt` (M2's `ProfileRule.Resolve` knobsAt) |
| `scopeFull(path, themeStyleOwn)` | `ThemeCellRule.Full` |
| `scopeDeclare("D.app.onTap.recipe", "design", own)`, `scopeDeclare("D.app.onTap.compose.<part>", "design", "recipe")` (round L2b; `D.app.onTap.line` retired into the Line part) | `KnobDef`s: M3's `OnTapComposeRule.RecipeDef`, `ComposeDef(part)` (`_6.9` PORT_MAP §12) |
| `themeVar`, `themeMs`, `tapMoved`, `themeMark`, `themeSwap`, `THEME_VARS` | **not ported**: the DOM; Unity's `ThemeController` and `ThemeResolver` |
| `themeLin`, `themeGamma`, `themeLum`, `themeOver`, `themeContrast` | **not ported**: Unity's `ThemeContrastTests` already composes in linear light |
| `themeAdditions` | **not ported**: the approval sheet is the L1 round's; `TokenState` holds what it lists |
| `THEME_FONTS` | **not ported**: Unity's `FontKeyLibrary` (`GeneratedSheetSpec.Rules`' `fontKnown`) |
| `THEME_PICKS`, `wallTheme`, `themePicks`, `themeMode` | **not ported**: M2's `ProfileRule` |

## 4 · Motion → `Runtime/Records/EnterExitPreset.cs`, `Runtime/Rules/Motion/EnterExitPresetRule.cs`

| Lab | C# |
|---|---|
| `tapRise` (space-3), `onbin` (space-4) | `Rise`: `--ts-space-3`, `--ts-duration-slow`, `--ts-ease` |
| `gdin` (0.94), `fdlPop` (0.92), `tapPop` (0.6, the buttons, staggered by `--ts-duration-fast`) | `Pop`: from 0.92, `--ts-duration`, `--ts-ease-emphasis`, stagger `--ts-duration-fast` |
| `tapFade` | `Fade` (Play: `--ts-duration`, `--ts-ease`) and every preset's Reduced form (`--ts-duration-fade`, linear) |
| `ts-fade-out` (a hold, then a fade) | `exit_fade`: `--ts-duration-fast`, `--ts-ease-in-out` (the hold is the toast's timer) |
| `motionOf("entrance")` (`services/motion.js`) | M2's `MotionRule.Of`, reused |
| a look's `fx-still` / `fx-reduced` (`core/effects.js` effectGate) | the `floor` argument (M2's `EffectForm`) |
| `.tapc--enter` + `animation-delay: calc(var(--ts-duration-fast) * var(--i))` | `Plan(...).DelayS`, `StartClass`, `EndClass` |

## 5 · The literal guard → `Tests/EditMode/Guards/LiteralGuardSpec.cs`

No Lab source. It comes from `_6.0` §1 (`UiKitGuardTests`), M2 step 0 #8 (the ratchet's counts) and E §1 (the leaks). The Lab's own check is `check_structure.js`'s literal counts, kept as it is.

## 6 · The Lab's checks

| Lab check | Kit test |
|---|---|
| test10g: every token per cell (the Lab against Unity's sheet) | `ThemeTableRuleTests.EveryLook_EveryNameAndValue_AsTheLabResolvesIt` (6 looks × 355 names, from the Lab's own `themeResolve`); the Unity side is `ThemeUssStaleTests` + the parity test the builder adds |
| applyTokens' text (no Node check) | `GeneratedSheetSpecTests.TheSheet_TheLabsRules_InItsOrder_WithItsDeclarations` (55 rules) |
| test15j [row]: Story · Guide · Save · Media; a 6th warns, 5 shown; a new action picked from the registry plays | `ItemListRuleTests.*` (here) and M3's `WallOnTapRuleTests` |
| test15j [enter]: the float rises, the buttons pop one after another; Calm; Reduce Motion a fade | `EnterExitPresetRuleTests.*` |
| test15j [world]: the Line's cell per style | `ThemeCellRuleTests.OnTapsLine_*` |
| test10r (M2 kit) | reused through `MotionRule` |

## 7 · What the kit replaces or adapts in Unity (read only, 2026-12-01)

| Today in `Assets/Framework/` | With M2.0 |
|---|---|
| `Services/Runtime/Ui/Theme/ThemeAsset.cs` (colours, lengths, numbers, durations, easings, font styles; 4 accent options) | **extends**: the kinds tints, shadows (sprite key + tint), gradients (a colour pair); every knob's options; a style option's `own` and type; the Reduced option's cut set. `ToTable()` gives the kit's `ThemeTable` (question 2) |
| `Services/Editor/Theme/ThemeUssGenerator.cs` (one rule per mode) | **extends**: writes `GeneratedSheetSpec.Rules` in order (its notes, colour forms and font urls stay its own) |
| `Services/Runtime/Ui/Theme/ThemeController.cs` (`ts-mode-<m>`) | **extends**: sets `GeneratedSheetSpec.RootClasses` from M2's `ProfileRule` |
| `Services/Runtime/Ui/Theme/ThemeResolver.cs` | **stays** (C# reads tokens); `ThemeTableRule` is the reference it is tested against |
| `Card/Runtime/Sheet/Screen/CardTokens.uss` | **stays** for the card's metrics; `ThemeTable.Card` mirrors them for the parity check |
| no action registry | **new**: `Services/Runtime/Ui/Actions/` |

A grep of `Assets/` on 2026-12-01 found none of the kit's type names in use.
