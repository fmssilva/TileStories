# M3 · A parede: marcadores, On tap, vida da parede (the round briefs)

- Source: `_6.0` §4.2 row M3 (in full), §2 (Wall's registries and ports: keep-out, the told place, pointer target, marker weights, `solemn.now`; typed events upward), §3 (versions: a family's own number; word cells; no storage mechanics in authored data), §8 (budgets); `P_pilot_priorities.md` (the pilot's M3 slice); kit `_6.9_M3_Wall_Kit` README §1-§8 + PORT_MAP §9-§12.0 (last export `52186c8` from Lab `dddf3d6`); the Lab at `fcf5441` (L3c) + L3e's uncommitted On tap landscape: `lab_src/src/world/{on-tap,on-tap-compose,markers,pointing,world,guide-button,wall-life,look-away}.js`, `on-tap-compose.css`, `editor/world-rows.js` (`tapComposeRows`), `editor/app-main.js`, `screen/main.js`; prints `_6.14_Design_Research/R3_ontap/prints/lab3/` (22) + `R3_ontap/L3c_ok.html` (what the developer approved); `_4.2_TileStories_Lab/design_review/l3e/` (`tap_land_a`, `tap_xl_a`, `tap_port_a`, `tap_tab_a`).
- Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` (= `TileStories/Assets/Apps/`), `TileStories/`, `lab_src/` (= `proj_guides/_4.2_TileStories_Lab/lab_src/`) or `kit/` (= `proj_guides/_6.9_M3_Wall_Kit/`).
- Read on 2026-12-03 at `89b35a9` (branch `unity/m2-services`). Code is cited by symbol. *(unverified)* = not read in code or not provable without a run.
- The Lab's look is the approved look. Unity matches the prints; it never invents one. A screen with no Lab print is not built: it goes back to the Architect as a Lab item.

## The split: a kit pass + eleven Unity parts, one CORE each (+ the after-the-pilot outline)

Why: the row holds four owners (the wall's data and markers, the AR session, On tap, Wall Life) + Wall's ports + zones and the readiness report; one part is ≤ 5 build steps and ~350 k tokens. A part's rows are drawn only when its block id is in `builtBlocks` (`EditorRowRegistry`), so each part is its own block id (`M3a` … `M3k`); every row tagged `M3` today (120, counted with inheritance) is retagged to its part in that part's step 0.

| # | Name (PT) | What the developer sees at its end | Steps | Model | Size |
|---|---|---|---|---|---|
| **M3·0** | O kit ao dia: On tap como o Lab o deixou | Nothing in Unity; the kit's composer, bunch, ramp, depth and spot rules equal the Lab after L3e; 0 errors outside Unity | 1-5 | Opus + high | ~300 k |
| **M3a** | Mudanças puras: o kit no sítio, a parede repartida, um só conjunto de pontos | Nothing changes on screen; a live edit of a place in Play reaches the running wall (add, move, remove) and the card reads the same point | 0-5 | Opus + high | ~380 k |
| **M3b** | Os donos dos dados: design e línguas, símbolos fora de Resources, nomes em células | The wall reads as before in EN and PT; names, summaries and category / badge / status names are words; no `Resources` symbol path | 0-5 | Opus + high | ~400 k |
| **M3c** | A sessão AR e a parede sem AR | Lose the wall: the hint; find it again: markers back without a respawn; a phone without AR opens the flat wall | 0-5 | Opus + high | ~380 k |
| **M3d** | On tap 1: o toque, o plano e a placa | A tap on a place opens its float beside it (Plaque), with its line and the marker's selected state; Story opens the card; 2.7 Recipe + Compose in the Editor | 0-5 | Opus + high | ~450 k |
| **M3e** | On tap 2: Fan-out (Premium) | Premium's default: the picture to the edges, words on the ramp, the row on the same surface, lifted 10 cm, 4 formats | 0-5 | Opus + high | ~420 k |
| **M3f** | On tap 3: o cacho de balões (Playful) | Playful's default: the held bunch, strings to one point, Media blooms, Bob, landscape column | 0-5 | Opus + high | ~400 k |
| **M3g** | On tap 4: as outras receitas e todas as combinações | Every recipe and option draws or is greyed with its reason; the exhaustive test | 0-5 | Opus + high | ~420 k |
| **M3h** | Vida da parede e o diretor de efeitos | The wall's looks play (birds, glows, the mascot peek…), capped by the phone's tier and the frame guard | 0-5 | Opus + high | ~420 k |
| **M3i** | Os marcadores na parede real | Thresholds in pt; a missing level and overlap named; labels never under their minimum; the Specific Marker rows per part | 0-5 | Opus + high | ~400 k |
| **M3j** | As portas da parede e o que os marcadores dizem | Keep-out, the told place, pointer target, weights, solemn; condition badge, Through time, topic rank, numbers | 0-5 | Opus + high | ~380 k |
| **M3k** | Zonas, regiões e o relatório de prontidão | Zones and sections as records; regions by Wall's mesh; 9.2 the readiness report | 0-5 | Sonnet + high | ~350 k |
| M3L | Depois do piloto *(outline, end of file)* | U faces, tiled copy, strip, standing spots, edge pointers, under the river, caption anchors, quiet hours, theme override, `geo.json` | — | — | — |

- **Order (serves Thu 7 Jan: On tap, Wall Life, AR states):** 0 → a → d → e → f → c → h, then b → i → j → g → k. M3b moves after h because the float reads names through M3a's accessor (`PlaceText`), so the cell change is inside one class.
- **Pace:** the plan gives M3 21-23 Dec + 4-5 Jan (5 days) for a block now 11 parts at ~1 day each. At that pace 7 Jan shows 0, a, d, e, f and maybe c; h lands 8-11 Jan. Say so on 7 Jan's list (decision 2 below).
- **Before M3a:** M2a3 parts 3-4, M2a4 (Services' `DeviceTierRule`, `app/policy.json`), M2a5 (the effect rules `EffectGateRule` / `EffectResolver` / `EffectBudgetRule` / `EffectLookFacts`, `WallPlane`, Addressables media, `wall.json` → 3), M2a6 (`AppUnpromptedHost`, `Register(UnpromptedRegistry)`) committed. None of these types exist in Unity today (grep 2026-12-03); the kit compiles on them.

## Versions this block bumps (read `WallRegistrations.VersionOf` at the part's start; take the next number)

After M3b (99547b6): wall 3, place 3, markers 4, card 2, card-library 2, terms 2, words 2, guide 1, app.design 1 (its own record family). Rows below marked *(built)* are history; later parts take the next number.

| Family | Step | Expected | What moves |
|---|---|---|---|
| `wall` | M3b part 1 *(built)* | 2 → **3** | `card_settings.langs` → the wall's own `langs`; on-wall cue `tour_step` → `step`; `standM` → `stand_m` |
| `markers` | M3b part 2 *(built)* | 2 → **3** | `CategoryStyleEntry.label`, `BadgeCategoryEntry.label`, `OutlineLevelEntry.label` → cells |
| `markers` | M3b part 3 *(built)* | 3 → **4** | the two `*_resources_path` keys dropped (symbols by Addressables address `<wall id>/symbols/icons`, `/fonts`) |
| `markers` | M3i step 1 | 4 → **5** | `density_radius_px`, `overlap_threshold_px`, `max_displacement_px`, `leader_line_min_distance_px`, `double_tap_move_tolerance_px` → `_pt` on the reference height |
| `place` | M3b part 2 *(built)* | 2 → **3** | `POIData.name`, `.summary` → cells |
| `app.ontap` (new) | M3d step 2 | **1** | `app/on-tap.json` (`OnTapSettings`) |
| `wall-life` (new) | M3h step 1 | **1** | `wall-life.json` (`WallLifeDocument`) |
| `zones` (new) | M3k step 1 | **1** | `zones/<id>.json` (`ZoneData`) |
| `app.policy` | M3h step 3 | unchanged | `PolicySettings.effects` (`EffectPolicy`) added with its initializer: an absent key reads the defaults, the canonical writer writes nothing |

Each bump: a step in `WallDataMigrator` for that family, a fixture pair in `PoiEditor/Tests/EditMode/Data/Migrations/`, LivingRoom's `Data/` re-saved through the POI Editor's load and Save **in the same step**, `WallDataBakeTests` green. Panorama has no `Data/` in Unity (`Apps/Panorama/` is empty): its migrations wait for its import (M14a).

## Replaces (the whole block; none survives beside the new one)

- Per-wall statics in `Wall/Runtime/Rules/`: `CategoryPalette` (`Configure`, `ClearOverrides`, `_colorOverrides`, `_iconOverrides`, `_declaredCategories`), `BadgeCategoryPalette` (`Configure`, `_definitions`), `MarkerHierarchyResolver` (`Configure`, `ResetToDefaults`, four dictionaries), `StatusRamp` (`Configure`, `ResetToDefaults`): **migrated** to one instance record `WallMarkerStyle` owned by `WallSession` and handed to readers (M3a). `MarkerVisualSettings.ApplyPalettes` becomes its builder. `MarkerOverlapResolver._warnedOnce` stays (a dev log guard).
- `WallSession.ApplyMarkerSettings`'s rebinding of `POIAnchor.Initialise(copy's POIData)`: **replaced** by writing the pushed values into the wall's own `POIData` by id (M3a). `SearchSceneFixture.MustReload`'s copy branch becomes an assertion.
- `WallConfigData.cs` (898 lines, every record of the wall in one file): **split** one file per record group, same namespace and types (M3a).
- `WallConfigData.app_design` (50 code uses): **deleted**; hosts read `app/design.json` by family (M3b).
- `CardSettings.langs` (file key `card_settings.langs`): **migrated** to `WallConfigData.langs` (file key `langs`, wall → 4) (M3b).
- `markers.json`'s `marker_icon_library_resources_path`, `label_font_library_resources_path` and `WallSession.RefreshVisualSettings`'s two `Resources.Load` calls; `Apps/LivingRoom/MarkerAssets/Resources/MarkerSymbols/*`: **moved** to `Apps/LivingRoom/Content/Symbols/`, loaded by Addressables address (M3b). The Immersal map `Apps/LivingRoom/146267-LivingRoom2.bytes` → `Apps/LivingRoom/Content/Tracking/` (the scene's `XRMap.mapFile` keeps its GUID).
- `[VisitorText]` plain strings `POIData.name`, `POIData.summary`, `CategoryStyleEntry.label`, `BadgeCategoryEntry.label`, `OutlineLevelEntry.label`: **migrated** to `List<ScopeCell>`; their five lines leave `WordCellsGuardTests.NotYetCells` (M3b).
- `ImmersalWallTracker.failureThreshold` (10 failures = lost): **retired**; the tracker reports successes, `ArSessionRule` decides (M3c; kit README question 4 a).
- `Card/Runtime/Rules/Sheet/CardTapRule.IsTap` + `MaxMoveScreenRatio`, `MaxTapSeconds`: **moved down** to `Wall/Runtime/Rules/TapRule` (5 callers); `CardTapRule.ShouldDismiss` stays (M3d).
- `PoiCardHost`'s `SelectionEventBus.OnMarkerSelected += Show` (a marker tap opens the card at once): **replaced**: a tap opens On tap; the card opens from the `card` action (Story, the tag) (M3d; kit README question 6 a).
- `LodSettings.density_radius_px`, `DisplacementSettings.overlap_threshold_px` / `max_displacement_px` / `leader_line_min_distance_px`, `ZoomSettings.double_tap_move_tolerance_px` (raw screen px): **migrated** to pt on a reference height (M3i).
- `POIEditorToolWindow.SpecificMarker.cs` (926 lines, `DrawSpecificMarkerOptions` and nine `DrawPoi*` methods): **split** into per-part drawers on the `EditorPartContext` (M3i).
- **Stay:** `SelectionEventBus` (the one selection), `SelectionHighlightController`, `ZoomOnSelectController`, `MinimapView`, `ResultsListView`, `TapOutsideDismissal`; `IWallTracker`, `IArWall`, `WallArSurface`; `MarkerView` and its parts (they gain the selected state and read `WallMarkerStyle`); `LODController`'s algorithm; `EffectKinds` (Services' table; M3 adds "idle").

## Decisions (taken; do not reopen)

- **A tap opens the place's On tap float; the card opens from Story or the tag.** LivingRoom's card PlayMode tests that open by a marker tap then tap Story: changed on purpose, each named in the report.
- **One tap rule:** `TapRule.IsTap` in Wall with Unity's measured values (2 % of the screen height, 0.35 s).
- **On tap's data:** `OnTapSettings` (kit `Runtime/Data/WallLifeDocument.cs`) in `Wall/Runtime/Data/OnTapSettings.cs`, file `app/on-tap.json`, family `app.ontap` registered by Wall (`WallDocumentScope.App`). A place's pick `POIData.tap` (a recipe key, "" = its level's), a level's `HierarchyLevelEntry.tap`, a place's `POIData.tap_marker` ("" = the wall's).
- **The style's default recipe:** Premium Fan-out, Playful Balloon bunch (`TAP_STYLE_RECIPE`; L3b changed Premium from Plaque). An unknown recipe cell shows the style's own and is named by `ThemeCellRule.Problems`.
- **The float is never bound to the wall's plane:** each piece is its own World Space UI Toolkit panel (a `UIDocument` with a world-space `PanelSettings`) at its z; the line is a `LineRenderer` (halo + core + an x-ray `ZTest Greater` pass); a balloon is a 9-sliced sprite. No CSS-only effect: the ramp is a 1 × 64 texture on `TsMaskedImage`, the rim a hairline USS border, the soft shadow a 9-slice from `Services/Runtime/Ui/Frames/`.
- **The ramp is baked at import:** `OnTapScrimRule` over the picture's pixels (the darkest or lightest quarter by Mode, the least alpha for 4.8:1 on the worst sample) writes `scrim_tint`, `scrim_paper`, `scrim_alpha` on the media record; no pixel read at run time.
- **The exit:** the piece recedes toward the marker (30 % of the offset), scale 0.7, fades in the exit duration (`motionMs("exit")`, 170 ms); at once for a button's own action, Reduce Motion or a docked card. A fixed behaviour, not a part.
- **Needs read the safe area's width in pt** (kit question 15 a), re-resolved on a turn. **The solver solves in the flat frame's px** (question 12 a).
- **Effects adapt at run time; no per-device setting.** Services' `DeviceTierRule` (M2a4) + the kit's `EffectGuardRule`; the thermal port through Adaptive Performance + the Samsung provider (installed in M3h; its size in the report).
- **The flat wall without AR** shows the wall's one photo (the tiled copy is after the pilot), markers and On tap on it, panned and zoomed by touch; the row `noAR` = Flat (default) · Explore.
- **AR states with no Lab print** show only the existing system hint (`main_hint`, `main_hint_line`, the Lab's `mn-hint`) for Lost, Relocalising and Limited ("Move slowly" is its `main_hint_line`); every state change is logged. The other prints come from a Lab item (Architect, below).
- **Every new part is its own host** (`WallArSessionHost`, `OnTapHost`, `EffectDirector`, `WallPortsHost`); `WallSession` gains no public `Apply*` (a guard pins today's ten).
- **Names through one accessor:** `Wall/Runtime/Rules/PlaceText.Name(poi)` / `.Summary(poi)` (M3a: the plain string; M3b: the cell at the visitor's language and audience).
- **Wall never references WallTime:** a use's When reaches the director as `LifeUse.WhenFits`, filled through a `Func<IReadOnlyList<TimeTag>, bool>` seam WallTime registers at boot.
- Tracker: one section per part, above the last.

## Shared by every part (read once; each part's "Read first" starts here)

1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`; `editor-rows` for any part with rows.
2. This file's head (to here) and your part.
3. Kit `README.md` §1-§3 and the section your part names; `PORT_MAP.md` §9.
4. `Wall/Runtime/Session/WallSession.cs` (`SpawnPOIs`, `HandleWallLocalised`, `ApplyMarkerSettings`, `RefreshVisualSettings`, `SpawnedMarkers`, `Config`); `Wall/Runtime/WallData/WallRegistrations.cs`; `AppShell/Runtime/StaticState.cs`.

GATE (every part): Unity. Branch `unity/m2-services` (Unity open: never switch branches). Heavy lock `%TEMP%/ts_heavy.lock` (mkdir; `owner.txt` = lane | tier | what | time; removed after; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session, index write and the kit's scripts; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Flow per step: implement → compile → visual walk (`visual-check` §1) → automatic tests; never touch a script after the last compile before a run. Index writes under the lock, the file re-read first; `render_index.py` then `--check` 0. Commit nothing. No plan gate: this brief is the approved plan.

LOOK (every part with pixels): the four looks (Premium · Playful × Light · Dark) × the four formats (phone portrait 390 × 844 pt, phone landscape 844 × 390, tablet portrait 800 × 1280, tablet landscape 1280 × 800); the wall seen at 0° and turned (30°, 60°); the float's entrance and exit as frames (0, 1/3, 2/3, end). Prints beside the Lab's of the same name. The walk table (action or row | variant | format | print | verdict | fixed or open) in the report; no test of a step before its walk is good.

Traps for every part:
- **Play Mode does not migrate.** `AuthoringWallDataSource.LoadFolder` assembles `Data/` as it is; only the POI Editor's load migrates. A bumped family is green only with LivingRoom re-saved in the same step.
- **The canonical writer drops a field equal to its initializer, recursively.** A new field with an initializer adds no byte to LivingRoom.
- **Never `StaticState.ResetAll` under a running wall.** A new static holder joins `StaticState`'s entries or `StaticStateGuardTests` goes red; read `AppProfile.Service`, `DeviceStateStore.Current` at each call (`IsolatedVisitorState` swaps them).
- **Levels:** Services (L1) < Data (L3) < Wall (L4) < Card (L8). Wall reads no Card, no WallTime, no Guide; upward reads are Wall's ports.
- **The binding guard** (`EditorRowRegistry`): `field` or `[EditorRow]`, never both; `options` or `source`, never both; a bound row's help never says "Lab".
- **`EditorNotice` popups freeze an MCP run:** `EditorAutomation.Begin("mcp")`. **Drawers are delegates,** never `MethodInfo.Invoke`. **CodeDom is C# 6.**
- **The Lab worker may be live** on `lab_src/` and `__curr_plan_tracker.md`. Read the Lab; write only `lab_src/EDITOR_INDEX.md` through `render_index.py`.
- **Tests that call `SpawnPOIs` by reflection** (`DisplacementDemoFixture`, `LivePlayModeConfigTests`, `LiveSyncFieldMatrixTests`, `LodZoomLiveSyncTests`): a second call leaves the old GameObjects (no destroy). After M3a they call the public reconcile.
- `ctx.py Wall` / `Services`: use `--focus` and `--find`; copy the ctx alert into each report (re-read the number).

---

## `And now: Unity block M3·0 -- Kit · O kit ao dia: On tap como o Lab o deixou` (outside Unity)

GATE: no Unity. Starts when L3e's On tap landscape is **committed** (on 2026-12-03 `on-tap-compose.js`, `on-tap.js`, `on-tap-compose.css` are uncommitted, step 3 of L3e "in progress"). The scripts take the committed Lab (`git show HEAD:`), never the working tree. Lock: the kit's scripts.

Goal: the kit's On tap equals the Lab after L3b, L3c, L3e, so M3d-M3g place it unchanged.

What changed in the Lab since the kit's export (the builder confirms each against the committed file):
- **Order and parts:** `TAP_PART_ORDER` = body, layers, **tint**, picture, place, look, line, route, marker, sub, **lift**, facing, entrance, idle (14; the kit's `OnTapComposeRule.Order` has 12, Layers first). 63 options (kit 51): body + `sheet`, `cardonly`; picture + `piece`; tint `look`, `story`, `guide`, `save`, `media`, `play`; lift `flat`, `lifted`, `layered`.
- **Needs moved off Body:** Body never yields; Layers fan / constellation need `TAP_PLATES` (body ∈ plaque, bubble, card); a body's `uses` (none: place, look, marker, sub; sheet, cardonly: none) makes the rest `unused`. New need kinds `{any:[…]}` and `{env:"roles", eq:true}` (`TapEnv` gains `Roles`: the look tells Story's and Guide's role colours apart).
- **No fallback chain:** `tapComposeResolve` keeps a pick that works; else the recipe's value if it works, else the first option that works; warning `"<Option> (<why>): using <Got>"`; a part the body does not draw or with no working option is `unused`. Helpers `tapOptionWhy` (width ignored) and `tapCascade` (only a Body or Recipe pick moves other cells, the changes named).
- **Recipes 12** (+ minimal, sheet, cardonly); every recipe's marker `show`; balloon picture `piece`; fan = card, fan, bleed, string line, inline sub, **layered** lift, renamed "Fan-out (Floating panels)"; ring renamed "Panel + ring (Radial)"; `TAP_STYLE_RECIPE` premium **fan**.
- **`TAP_DECL` grows:** `lift_cm` 10, `lift_max_cm` 12, `layer_k` {pic 0.35, words 0.65, btns 1}, `scrim` {min 0.2, max 0.9, step 0.05, target 4.8}, `ramp` {light paper, dark deep, paper_lum 0.82, deep_lum 0.022, start 0.42, foot 0.12, steps 8, min_clear_pt 40}, `bunch` {gap_pt 6, sizes, tie_pt, tie_h 9, hand_pt 98, step_deg 40, spread_deg 60, len_pt [78, 96], pic_at [0.93, 0.04], kinds {r_pt 104, from_deg −45, to_deg 76}, L3e `land_k` 0.6, `land_r_k` 1.3, `land_from_deg` −85, `land_to_deg` 10, `big_from_deg` −105, `big_to_deg` 15}, L3e `land_pt` 330.
- **Pieces with no kit rule:** the bunch (`tcpBunchItems`, `tcpBunchFit`, `tcpTiesDraw`, `tcpTieAt`, `tcpJoint`), the ramp (`tcpRampTone`, `tcpScrimFit`), the depth (`tapDepth`), the picture crop (`tapPictureCrop`), the kept spot (`tapSpotKeep`, `tapClampFlat`), the row fit (`tcpFit`: tight, then wrap; padding; give up clear picture to 40 pt), the exit (`tapExit`, `tapClose`).

Read first:
1. Kit README §7, §8; PORT_MAP §12, §12.0; `Runtime/Rules/OnTap/OnTapComposeRule.cs`, `Runtime/Records/OnTapComposeRecords.cs`, `Tests/EditMode/WallOnTapComposeRuleTests.cs`, `_compile_check/export_lab_compose.js` (128 lines), `build_and_run.sh`, `mutate.py`'s K section.
2. Lab `lab_src/src/world/on-tap-compose.js` (`TAP_DECL` to `tapEnv`, then the functions named above), `on-tap.js` (`tapSpotKeep`, `tapClampFlat`, `tapExit`, `tapPictureCrop`, `TAP_SCALE`, `TAP_ROW_MAX`), `on-tap-compose.css` (`.tcp--ly-fan`, `.tcp-bunch*`, `tcpOut`).
3. `R3_ontap/L3c_ok.html` (sections 1-4, 8, 10).

Traps:
- **`export_lab_compose.js`'s `needStr` throws on `{any}`** (`x.in.join`) and writes `roles>=undefined` for an `eq` need; its digest loop covers only Plaque and Balloon with `{width}`; `unused` is not exported *(read, not run)*.
- **`LabComposeExpected.Decl` exports numbers only:** the object keys (`layer_k`, `scrim`, `ramp`, `bunch`) need their own export.
- **`tcpRampTone` reads `themeLum`** (DOM-free on samples): stub it in the sandbox; the alpha search lives in `tcpScrimFit` (DOM): port it as a pure function over (samples, ink colours) and fixture it from planted samples.
- **The device tier moved to `_6.8`** (Services' kit; M2a4 places it): touch nothing of it here.
- **The kit's index ids are stale:** README §3 and §8 say `app.screens.on-tap` (1.3 / 1.3.5); the index has `global.on-tap` (2.7), rows `global.on-tap.recipe`, `.compose.<part>`, `.hinge-and-line-widths`, `.line-at-most`, `.buttons`, `.media`, `.found`.

Build:
1. **The export, made whole.** `needStr` for `any` (`any(a|b)`) and `eq` (`roles=true`); export `uses`, `unused`, the object keys of `TAP_DECL`, the 12 recipes; the digest over every Body × Layers × Picture × Place × Line × Sub × Lift on the 12 recipes at 390, 844 pt and roles true / false (count printed); `tapOptionWhy` and `tapCascade` scenes (≥ 12 each). Acceptance: the script runs on the committed Lab; `LabComposeExpected.cs` regenerated; its header names the Lab commit and the file's sha1.
2. **`OnTapComposeRule` to the Lab.** `Order` 14; `Parts` 14 (`TapPartDef.Uses` on Body defs; `TapNeed.Any`, `TapNeed.EnvEq`; `Fallback` deleted); `Resolve` as the Lab (`TapPlan.Unused`; the warning text); `OptionWhy(part, key, plan, env)`; `Cascade(recipe, over, env)` → (`over`, `changes`); `StyleRecipe` premium `fan`; `OnTapDecl` all keys. Acceptance: `WallOnTapComposeRuleTests` match the new digest; new tests: no pick ever changes Body (every pickable combination); a Body pick's cascade names each moved part; an unknown cell is named.
3. **The new pure rules** (`Runtime/Rules/OnTap/`): `OnTapBunchRule` (`Slots(n, decl, land, big)`: angles, sizes, centres from the hand point, the picture balloon's spot, the landscape column; `Bloom(hub, kinds, side, decl, land, bigText)`; `TieAt(points, d)`); `OnTapScrimRule` (`Tone(samples, mode, decl)`, `Alpha(samples, inks, decl)`, `Stops(y0, alpha, decl)` → 64 alphas); `OnTapDepthRule` (`Of(plan, wallPxPerCm, fits)`: z per piece by `layer_k`, ×0.6 up to 4 refits, the joint's z, lean off while layered or hinged); `OnTapPictureRule.Crop(placeBox, frame, unitsPerPx)`; `OnTapSpotRule.Keep(offset, pose)`, `Clamp(box, band)`; `OnTapRowRule.Fit(rowW, bodyW)` → normal / tight / wrap; `OnTapExitRule` (offset 0.3, scale 0.7, skip cases). Acceptance: each with Lab-exported scenes (bunch: 1-5 buttons × portrait / landscape / XL; bloom 4 kinds; ramp: 3 planted sample sets × 2 modes; depth: flat / lifted / layered × fits).
4. **Run and mutate.** `build_and_run.sh` (0 errors, 0 warnings; every test green); `mutate.py` gains one mutation per new rule branch; each turns ≥ 1 test red, each new test red under ≥ 1. Acceptance: counts in README.
5. **Docs.** README §8.2 "L3b-L3e" (what changed, counts, decisions); §1 table gains the new files; PORT_MAP §12.0 closed into §12, the new Lab → C# rows; index ids corrected (`global.on-tap`); open questions closed or listed with a recommendation.

TEST PLAN: outside Unity only (`build_and_run.sh`, `mutate.py`). Stop when: 1-5 done, all green. **Stop order:** 1 → 2 → 3 → 4 → 5; past ~300 k hand off 3's unfinished rules (M3e's first step then ports them inside Unity from the Lab).
Out: Unity, the views, the device tier. Device-only: none. Paid calls: none. Git: none.
WORKER MODEL: Opus + high (a resolver contract every later part reads). SUBAGENTS: none.
Report: the round-close template; the digest's count and hash; each new rule's scenes; mutation counts; the Lab commit read.

---

## `And now: Unity block M3a -- Wall · Mudanças puras: o kit no sítio, a parede repartida, um só conjunto de pontos`

GATE state: M3·0 done; M2a3-M2a6 committed, their CORE green. **Owed first, under the lock:** one Game-view capture + one POI Editor capture, opened; "before" prints of LivingRoom's wall (phone portrait, Premium Light) and of Places › a POI › Specific Marker.

Goal: the kit sits in Wall and compiles; the wall's records are one file per group; the marker look is an instance, not statics; the running wall holds one set of points, and a place added, moved or removed in Play reaches it.

Replaces (this part): the per-wall statics (→ `WallMarkerStyle`); `ApplyMarkerSettings`' rebinding; `WallConfigData.cs`'s one file; `SpawnPOIs`' once-only guard (`_didSpawn`) as the only way markers appear (→ `ReconcilePlaces`).

First open:
- **Tablet, dev build:** nothing changed.
- **Play Mode + POI Editor:** add a place → its marker appears; drag it → it moves; delete it → it goes; edit a summary → the card shows it at once. Undo reverses each.

Read first:
1. Shared list.
2. Kit README §1-§2, PORT_MAP §9; kit `Runtime/` tree (Data 4 files, Records 8, Rules 8 folders), `Tests/EditMode/` (15 fixtures + 4 helpers).
3. `Wall/Runtime/Markers/MarkerVisualSettings.cs` (`ApplyPalettes`); `Wall/Runtime/Rules/{CategoryPalette,BadgeCategoryPalette,MarkerHierarchyResolver,StatusRamp}.cs`; `WallSession.ReplaceHierarchyLevels`.
4. `PoiEditor/Editor/LivePlayModeConfig/LivePlayModeConfigDispatcher.cs` (`Push`), `LivePlayModeMarkerApplier`, `LivePlayModePoiLevelApplier`, `LivePlayModeOrientationApplier`; `Find/Runtime/Query/FindHost.cs` (`Rebuild`, `ApplySearchSettings`, `SearchPois`); `Card/Runtime/Sheet/CardHost.cs` (`ApplyCardSettings`: writes both point lists; its comment "the same objects in a normal wall" stops being false after step 4); `TestKit/PlayMode/SearchSceneFixture.cs` (`MustReload`).
5. `PoiEditor/Editor/RigLifecycle/POIEditorToolWindow.RigLifecycle.cs` (`PopulateRig`, `GetOrCreateRig`, `GetRigChildCountStatic`).
6. `TestKit/EditMode/RulePurityTests.cs`, `DataInertTests.cs`.

Editor rows: none (index step 0 only).

Index edit (step 0, under the lock): add block ids `M3a`…`M3k` to `render_index.py`; retag nothing yet beyond `builtBlocks` += `M3a` at the close.

Build:
0. **GATE.** Captures, before prints. Acceptance: opened; `--check` 0.
1. **The kit placed** (namespaces only). Kit `Runtime/Data/*` → `Wall/Runtime/Data/` (Data assembly; `WallLifeDocument.cs`'s `OnTapSettings` into its own `OnTapSettings.cs`, `EffectPolicy` + `EffectGuardPolicy` into `EffectPolicy.cs`); `Runtime/Records/*` → `Wall/Runtime/Records/`; `Runtime/Rules/<Feature>/` → `Wall/Runtime/Rules/<Feature>/`; tests → `Wall/Tests/EditMode/`. Services rows: `EffectKinds.All` gains the "idle" kind and `MotionRule.Kinds` the "idle" motion (PORT_MAP §12's exact rows). `RulePurityTests` lists `WallUnits`, `WallLifeDirector`, `OnTapDecl` and the records. Acceptance: compiles; the kit's fixtures green in Unity (count = the kit's); `RulePurityTests`, `DataInertTests` green; the grep that no placed name existed before.
2. **`WallConfigData` one file per record group** (types and namespace unchanged, no data change): `WallConfigData.cs` (the root), `MarkerLookData.cs` (category / badge / outline / hierarchy entries), `PlaceData.cs` (`POIData`, `PositionData`, `POISearchKeywordField`), `WallRuntimeSettings.cs` (effect defaults, LOD, zoom, displacement, orientation), `SearchSettingsData.cs`, `DevSwitchesData.cs`. Acceptance: compiles; LivingRoom open + Save byte-identical; `JsonUtility` round-trip test unchanged *(classes are plain `[Serializable]`, no GUID risk: verify no `MonoBehaviour` in the file)*.
3. **`WallMarkerStyle`** (`Wall/Runtime/Markers/WallMarkerStyle.cs`): the four tables as one instance built by `MarkerVisualSettings.ApplyPalettes(config)` → `WallMarkerStyle.From(config)`; `WallSession.MarkerStyle`; every reader of the four statics takes the instance (`MarkerView`, `MarkerVisualResolver`, `LODController`, Find's chips, the card's status *(readers listed by grep in the report)*); the statics and their `StaticState` entries deleted. Acceptance: `CategoryPaletteTests`, `MarkerHierarchyResolverTests`, `StatusRampTests`, `MarkerVisualSettingsTests` rewritten on the instance, green; two walls built in one test hold different palettes; `StaticStateGuardTests` green.
4. **One set of points, places pushed live.**
   - `WallSession.ApplyMarkerSettings`: pushed POI values are copied into the wall's own `POIData` by id (`JsonUtility.FromJsonOverwrite`), never `anchor.Initialise(copy)`.
   - `WallSession.ReconcilePlaces(IReadOnlyList<POIData>)` (public, the one way after the first spawn): adds a marker for a new id, removes (destroys) a gone id's, moves a moved one, keeps the rest; `SpawnPOIs` calls it. A new `LivePlayModePlacesApplier` (its families `place`; fingerprint = ids + positions) calls it.
   - Undo of add / delete in the POI Editor reconciles the rig (`PopulateRig`) and the running wall.
   - `SearchSceneFixture.MustReload`'s copy branch → `Assert` (no copies after any push).
   - Acceptance (PlayMode, a test-owned wall): after a marker-look push, every `POIAnchor.Data` is in `Session.Config.pois` (by reference); a summary push reaches the card with no reload; add / move / delete in Play reach the wall and Undo reverses them (2 tests: add, delete); no orphan GameObject (count before / after).
5. **Hosts, not `Apply*`; the tap path's flakes.** A guard: `WallSession`'s public `Apply*` methods are exactly today's ten. `PlaceText.Name/Summary` added; every visitor read of `POIData.name` / `.summary` goes through it (12 + 13 sites by grep). The two unknown-cause tap flakes (`SearchSceneTests.ARealMarkerTap_Selects_DimsTheOthers_OpensTheCard_AndASecondTapClears`, `SearchSceneFixture.IsEmptyAround`'s mis-tap; `_2.2.4`, `_2.1`, `_2.6`): 20 repeats each alone; cause named or "not reproduced in 20" (no `[Retry]`). Acceptance: the guard red once on a planted `ApplyX`; the repeat table in the report.

LOOK: the wall before / after at phone portrait and tablet landscape, Premium Light and Playful Dark: identical. The live add / move / delete as three frames each.

TEST PLAN:
- Feature per step: 1 the kit's fixtures, `RulePurityTests`, `DataInertTests`; 2 `WallDataFilesTests`, `WallDataBakeTests`, `WallDataFileMapTests`; 3 the four palette fixtures, `MarkerConfigDrivesMarkerTests`, `MarkerGalleryTests`, `StaticStateGuardTests`, `StaticStateResetTests`; 4 the live-places fixture (new), `LivePlayModeConfigTests`, `LiveSyncFieldMatrixTests`, `LodZoomLiveSyncTests`, `SearchSceneTests`, `PoiCardSceneTests`; 5 the guard, the repeats.
- End: **one CORE** (`Core` PlayMode, then full EditMode). Gates: zero failures; new tests seen red once; `persistentDataPath` untouched; times per run.

Stop when: 0-5 built, CORE green. **Stop order:** 0 → 1 → 4 → 3 → 2 → 5 (4 is the product finding). Step 3 finished or reverted.
Out: data shape changes (M3b), the tap (M3d). Device-only: none. Git: none.
WORKER MODEL: Opus + high (a static-to-instance refactor across Wall, Find, Card). SUBAGENTS: one read-only, Sonnet + medium: the readers of the four statics and of `POIData.name` / `.summary` as a table file → symbol.
Report: round-close + walk table; the readers table; the repeat table; exact paths; a one-line commit message.

---

## `And now: Unity block M3b -- Wall · Os donos dos dados: design e línguas, símbolos fora de Resources, nomes em células`

GATE state: M3h's CORE green (order above). **Owed first:** captures; "before" prints of a LivingRoom card header (EN, PT), the filter chips, Places › a POI › Identity.

Goal: the wall model holds only the wall's; its languages are its own key; symbol libraries and the map live under `Content/`; every visitor name is word cells.

Replaces (this part): `WallConfigData.app_design`; `CardSettings.langs`; the two `*_resources_path` keys and their `Resources.Load`; the five plain `[VisitorText]` strings (Replaces list above).

First open:
- **Tablet:** the wall, chips, card and On tap read as before in EN and PT; a place with no PT name shows nothing in PT and the Editor warns.
- **Project:** `Apps/LivingRoom/Content/Symbols/` and `Content/Tracking/` exist; `Apps/LivingRoom/MarkerAssets/Resources/` is gone.
- **POI Editor:** Identity › Name and summary edits the bar's language (and audience for the summary).

Read first:
1. Shared list; M2a3's brief part 3 (the cell migration idiom: a new type so the compiler lists every site).
2. `Wall/Runtime/WallData/WallDataFileMap.cs` (the `wall` and `markers` nodes), `WallDataFiles.cs` (`Header`), `PoiEditor/Editor/Documents/Migrations/WallDataMigrator.cs`, `WallDataStore.cs`, `Data/Migrations/` pairs.
3. `AppShell/Runtime/AppDesignHost.cs`, `Services/Editor/Design/DesignRows.cs`, the 50 `app_design` uses (grep).
4. `WallSession.RefreshVisualSettings`; `Services/Runtime/Ui/Shared/{SpriteKeyLibrary,FontKeyLibrary}.cs`; M2a5's Addressables media source *(its class name: read M2a5's code)*.
5. `TestKit/EditMode/Guards/WordCellsGuardTests.cs` (`NotYetCells`); `Services/Runtime/Rules/Words/WordCellRule.cs`; `Wall/Runtime/Rules/WallLanguageRule.cs`.

Editor rows: `places.a-poi.identity.name-and-summary` (Words: name Language, summary Language × Audience), `places.the-wall.identity-and-theme.languages` (ref), `places.the-wall.identity-and-theme.name-and-config`; retag → `M3b`.

Traps:
- **GUID-safe moves only:** `AssetDatabase.MoveAsset` (keeps `.meta`); never a file-system move. The scene's `Immersal.XR.XRMap.mapFile` references the `.bytes` by GUID.
- **`NoNewResourcesFolderTests`** allow-lists by folder: removing a folder is fine; never add one.
- **`POIData.name` is also the Editor's label** (names, not ids): the Editor reads the Editor's language cell (`en`) through `PlaceText.EditorName`.
- **`immersal_map_id` is read by nothing at run time** (only data): leave it; faces' `map` is after the pilot.
- **A fresh `List<ScopeCell>` writes nothing;** a place with an empty name after migration is a validator warning naming its id, never a block.

**Carried from M3a part 4 (taken, option a):** in Play, `HandleSelectedMarkerEdit` never syncs a stand-in's rotation into the place's facing (stand-ins in Play face the camera; with `wall_fixed` the rotation was written as authored, without a history step). One line plus a test, seen red once.

Build:
0. GATE + index retag. Acceptance: `--check` 0; the binding tests green.
1. **`app_design` leaves the wall model.** Every reader takes `app/design.json`'s record by family (`ctx.Record(family)` in the Editor, the host's record at run time); the field and its file-map line deleted. Acceptance: `grep app_design` = 0 outside migrations; `AppDesignHost` tests, `DesignRows` tests green; LivingRoom byte-identical.
2. **The wall's languages, its own key** (wall → 4). `WallConfigData.langs` (`WallLanguages`); file key `langs`; step (wall, 3): `card_settings.langs` → `langs`; on-wall `cue: "tour_step"` → `"step"`; `standM` → `stand_m`. Readers: every `WallLanguageRule.*(x.card_settings.langs)` → `(x.langs)`. Acceptance: the pair `wall_v3` / `wall_v4` byte for byte (with a planted `tour_step` and `standM`); LivingRoom's `wall.json` differs by the key's place and the version only.
3. **Symbols and the map under `Content/`.** Move `Apps/LivingRoom/MarkerAssets/Resources/MarkerSymbols/*` → `Apps/LivingRoom/Content/Symbols/`, the map → `Content/Tracking/`; an Addressables entry per library (address `<wall id>/symbols/icons`, `/fonts`); `WallSession.RefreshVisualSettings` loads by address (async, the markers wait for it). Acceptance: `MarkerIconLibraryRuntimeTests` green; the scene's map GUID unchanged; no `Resources.Load` of a symbol (grep).
4. **Names in cells** (markers → 3, place → 4). The five fields → `List<ScopeCell>` with `[Scoped]` (name and labels: Language; summary: Words); steps: a plain string → one cell per wall language holding it (the wall's languages from the context; the author fills the rest), the two path keys dropped; `PlaceText` reads `WordCellRule.For` at `AppProfile.Service.Language`; the five lines leave `NotYetCells`. Acceptance: two pairs byte for byte; every LivingRoom name reads its former text in its language; `WordCellsGuardTests` green with five fewer allowed.
5. **The Editor's Identity rows on cells.** 3.3.1 Name and summary draws `EditorRowDrawers.Cell` (Words); the Specific Marker's summary rows (`DrawPoiSummaryRows`) call it; the category, badge and status name rows likewise. Acceptance: a pick in PT under the bar writes the `pt` cell only; Undo one step; the empty-cell count in the bar grows by the planted empty cell.

LOOK: the card header, chips, the float's title, Identity rows in EN / PT, dark skin 880 + 620 pt: no label changed, no gap.

TEST PLAN: per step: 1 `AppDesignHostTests`, `DesignRowsTests` *(names: grep)*; 2 the wall pair, `WallDataMigratorTests`, `WallDataBakeTests`, `WallLanguageRuleTests`; 3 `MarkerIconLibraryRuntimeTests`, `LivingRoomSceneWiringTests`, `NoNewResourcesFolderTests`; 4 the two pairs, `WordCellsGuardTests`, `PoiCardSceneTests`, `SearchSceneTests`; 5 `DetailCardEditorTabTests` (identity cases), `ScopeBarTests`. End: one CORE.

Stop when: 0-5, CORE green. **Stop order:** 0 → 2 → 4 → 1 → 3 → 5. Steps 2 and 4 finished or reverted.
Out: thresholds (M3i). Device-only: symbols load on the tablet from the Addressables build. Git: none.
WORKER MODEL: Opus + high (three family bumps, a ~25-site reader swap). SUBAGENTS: one read-only (the `app_design` readers), Sonnet + medium.

---

## `And now: Unity block M3c -- Wall · A sessão AR e a parede sem AR`

GATE state: M3f's CORE green. **Owed first:** captures; a dev build on the tablet is not needed (Editor's mock tracker).

Goal: the AR session is a state machine; the wall survives a loss without a respawn; the visitor sees one hint when the wall is out of view; every change is logged; a phone without AR gets the flat wall.

Replaces (this part): `ImmersalWallTracker.failureThreshold` and `_consecutiveFailures` as Lost; `WallSession`'s "first lock only" view of tracking.

First open:
- **Editor Play (mock tracker):** the dev panel's "lose / find" buttons *(new, DevTools)*: Lost → after 1 s the markers fade, the hint shows; Found → Relocalising → Tracking, markers back, no respawn (same GameObjects).
- **Tablet:** turn away 3 s → hint; back → markers. Lock the tablet 10 s → resume into Relocalising.
- **A phone without AR (dev switch `noAR`):** the flat wall with markers; On tap works on it.

Read first:
1. Shared list; kit README §3 (The AR session), §4 decision 4, questions 4, 8; PORT_MAP §4.
2. Kit `Rules/Session/ArSessionRule.cs`, `LookAwayRule.cs`, `Records/SessionRecords.cs`, `Tests/EditMode/WallSessionRuleTests.cs`.
3. `Wall/Runtime/Tracking/{ImmersalWallTracker,IWallTracker,IArWall,WallArSurface,MockLocalizationProvider}.cs`; `AppShell/Runtime/Onboarding/AppLaunchHost.cs` (`StartArWhenAllowed`, `StartAr`, `ArSession`); `Card/Runtime/ArPlacement/ArPlacementService` (reads `LocalisationChanged`).
4. Services: `Rules/Unprompted/UnpromptedRule.cs` (`IsSystem`, `Dock`), M2a6's `AppUnpromptedHost` and `Register(UnpromptedRegistry)`; `Study/StudySampler.cs`; `WallRegistrations`' `MetricEventDecl("place", …)` (the pattern).
5. Lab: `screen/main.js` (`D.app.main.hints.tracking`, the `mn-hint` message), `world/look-away.js`, `screen/explore.js` (`cameraOn`, `LAB.noAR`), `editor/app-main.js` (the `noAR` row), `services/study.js` (`studyArState`), `services/study-plan.js` (`ar` / `state`).

Editor rows: `app.screens.main-ar-screen.hint-when-the-wall-is-out-of-view` (switch `D.app.main.hints.tracking`), `app.screens.main-ar-screen.a-phone-without-ar` (choice flat · explore; field `app.screens:main.noAR`); retag → `M3c`.

Traps:
- **Nothing listens to `ARSession.stateChanged` today;** the session lives in the scene, found by `AppLaunchHost.ArSession`. The host subscribes after `StartAr`, never before the camera is allowed.
- **`WallSession` subscribes only to `OnWallLocalised`:** keep the first lock = Localising → Tracking; `ContentShown` hides / shows, never destroys.
- **The mock tracker has no device tracking state:** `MockLocalizationProvider` feeds `ArSessionInput` with a test-settable state.
- **`OnApplicationPause` + focus:** the background always resumes into Relocalising (kit decision 4); 120 s gone = one walk-off event.
- **No print for the states beyond the hint** (decision): do not design new screens.

Build:
0. GATE + index retag.
1. **`WallArSessionHost`** (`Wall/Runtime/Session/`): keeps an `ArSessionStatus`, calls `ArSessionRule.Step` each frame (unscaled time, focus, `ARSession.state` → the kit's input, the tracker's successes). Its answer drives `WallSession` (`ContentShown`), `IArWall.IsLocalised` (= `WallSteady`) and `LookAwayRule` for readers. The tracker's failure count retired. Acceptance (EditMode on the rule + PlayMode on the mock): Lost after the device loses tracking, content hidden after 1 s, Relocalising until the next lock, markers the same instances.
2. **Events and the hint.** Metric events `ar state` (what = the state) and `ar localise` (what = seconds from start to first lock) registered by Wall; the hint as a system notice registered in the unprompted registry (Notice class, its priority from the Lab's dock order), shown on Lost / Relocalising / Limited when the row is on. Acceptance: one event per change; the hint docks under offline and above offers; off when the row is off.
3. **The flat wall without AR.** When AR is unsupported (`ARSession.state` None / Unsupported) or the dev switch says so: `noAR` flat → the wall's photo on a quad in front of an orthographic camera, markers on it, pan and zoom by touch (the existing `DevCameraInput` path *(read it)*); `explore` → the router's Explore. Acceptance: PlayMode: flat shows markers and a tap opens On tap; explore opens Explore.
4. **Resume and look-away as ports.** `ArSessionStep.ResumedAfterS` raised as a typed event (WallTime's pause home listens in M4); `WalkedOff` once; `LookAwayRule` read by Guide / Routes through `IArWall`. Acceptance: the events fire once each in a planted sequence.
5. **The dev panel's lose / find** (DevTools, dev builds only) for the Thursday. Acceptance: present in a dev build, absent in release (`DevFeatureBuildGuard`).

LOOK: the hint over the wall, 4 looks × 4 formats (Lab print: the L2 main screen's hint; `design_review/` *(file name: grep "mn-hint" prints)*); the flat wall at phone portrait + tablet landscape; the fade as frames.

TEST PLAN: per step: 1 `WallSessionRuleTests`, the host's PlayMode fixture (new), `CameraFlowSceneTests`; 2 `AppStudyTests`, `ServicesUnpromptedTests`, the hint scene test (new); 3 the flat wall scene test (new); 4 the event fixture; 5 `DevFeatureBuildGuardTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 4 → 5.
Device-only (Thu 7 Jan): Lost vs Limited on the real Immersal wall; 1 s fade; relocalising after a 10 s lock; time to localise logged.
Out: the other AR state screens (the Lab item); the tiled copy (M3L). Git: none.
WORKER MODEL: Opus + high (a state machine across AR Foundation, Immersal and the app's focus). SUBAGENTS: none.

---

## `And now: Unity block M3d -- Wall · On tap 1: o toque, o plano e a placa`

GATE state: M3a's CORE green. **Owed first:** captures; "before" prints: a marker tap on LivingRoom (the card opens at once), 4 looks, phone portrait.

Goal: a tap on a place opens its On tap float beside it, built from the composer's plan, with its line and the marker's selected state; Story opens the card; an empty tap closes the float; 2.7's Recipe + Compose edit it with impossible options greyed and named.

Replaces (this part): `CardTapRule.IsTap` (→ `TapRule`); `PoiCardHost`'s `OnMarkerSelected += Show` (→ the `card` action).

First open:
- **Editor Play / tablet:** tap the lamp → a Plaque float beside it (words, arched picture, a pill row Story · Guide · Save · Media), a straight line from the marker's ring, the marker in its selected state; Story → the card; tap empty wall → the float recedes (170 ms). The recipe is Plaque for this part on both styles *(Fan-out and the bunch arrive in M3e / M3f; until then the style's default shows Plaque, named in the Editor's ⚠)*.
- **POI Editor › Global › 2.7 On tap:** Recipe (12 names); Compose foldout, one row per part ("From the recipe: …" first), greyed options with " · why", a dot and "Back to the recipe" on an override; a Body or Recipe pick says which parts moved; passive Hinge · line widths; Line at most; Buttons / Its sub-buttons / From the search as item lists.

Read first:
1. Shared list; kit README §3 (On tap), §7, §8 (+ M3·0's §8.2); PORT_MAP §5, §12.
2. Kit `Rules/OnTap/{OnTapRule,OnTapComposeRule,OnTapSpotRule,OnTapRouteRule,OnTapFacingRule}.cs`, `Records/OnTapRecords.cs`, `OnTapComposeRecords.cs`; `Data/OnTapSettings.cs` (placed in M3a).
3. Unity: `Wall/Runtime/Markers/World/MarkerSelectable.cs` (`OnPointerClick`), `Wall/Runtime/Selection/SelectionEventBus.cs`, `Card/Runtime/Sheet/Screen/PoiCardHost.cs` (`Show`, the subscription), `Card/Runtime/Rules/Sheet/CardTapRule.cs`, `Card/Runtime/Sheet/TapOutsideDismissal.cs`; `Services/Runtime/Ui/Actions/{ActionRegistry,ActionRecords,ItemListRule}.cs`, `AppShell/Runtime/AppActions.Build`, `CardActions.Register`; `Services/Runtime/Ui/Motion/{UiMotion,EnterExitPresetRule}.cs`; `Services/Runtime/Ui/Shared/PanelSettings.asset` (screen-space today).
4. Editor: `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (`Choice`, `Cell`, `List`, `Passive`), `POIEditorToolWindow.FieldRows.cs` (`DrawPopupField`: no disabled items), `POIEditorToolWindow.ItemListField.cs` (`DrawItemListField`); `Services/Runtime/Ui/Theme/Rules/ThemeCellRule.cs`, `ThemeTable.cs` (`KnobDef`).
5. Lab: `world/on-tap.js` (`tapOpen`, `tapClose`, `tapPaint`, `tapButtons`, `tapSpotSolve` call), `world/on-tap-compose.js` (`tcpFloatHtml`, `tcpBody`, `tcpWords`, `tcpPic`, `tcpRow`, `tcpLineSvg`, `tcpFit`), `world/world.js` (`drawWallPoint`'s `markerSelectedLook`, `worldHit`), `editor/world-rows.js` (`tapComposeRows`); prints `R3_ontap/prints/lab3/00_before_l3b.png`, `other_look_c1.png`, `editor_27_d1.png`.

Editor rows (retag → `M3d`): `global.on-tap.recipe`, `global.on-tap.its-categories`, `global.on-tap.compose` + its 14 `compose.<part>` rows, `global.on-tap.hinge-and-line-widths`, `global.on-tap.line-at-most`, `global.on-tap.buttons`, `global.on-tap.media`, `global.on-tap.found`, `global.on-tap.saved-label`, `global.on-tap.close-label`, `global.on-tap.coming-soon-on-the-wall`; `places.a-poi.marker-look.on-tap-layout`, `places.a-poi.marker-look.on-tap-marker`. **Index addition:** `global.hierarchy-levels.each-level.on-tap` (a `*` item row of the level list: "On tap", a recipe pick, "" = the wall's), block `M3d`.

Traps:
- **World Space UI Toolkit in Unity 6.3** *(unverified: reflect `PanelSettings.renderMode` / `PanelRenderMode.WorldSpace` and the world-space input path with `unity_reflect` before step 3; if absent, the fallback is one render texture per piece on a quad, named in the report)*.
- **The marker's tap is a `GraphicRaycaster` on the marker prefab's world-space Canvas** (no physics): the float's panels must not swallow a marker under them unless they are hit; the wall's empty tap is "no marker, no float hit".
- **`DrawPopupField` cannot grey an option:** the Compose drawer uses its own `GenericMenu` (`AddDisabledItem` with " · why"); a test drives it through `EditorRowDrawers.PickForTest`.
- **A Body or Recipe pick and its cascade are one Undo step** (`DrawConfigMutationScope` *(the window's mutation scope: read it)*).
- **`OnTapSettings` lives in `app/on-tap.json`, not the wall's `card_settings`;** a fresh record writes nothing: LivingRoom gets the file only when an author changes a value.
- **The card PlayMode tests that tap a marker** (`PoiCardSceneTests.ARealMarkerTap_OpensTheCard_ForThatPoi`, `SearchSceneTests.ARealMarkerTap_…`, `StudySceneTests`, `SearchDemoTests` via `TapScreen`): change on purpose to tap, then Story; list each.
- **The search's docked card** (`Found`) and a coming-soon place (no buttons, the tag opens its Coming soon card): keep both paths.

Build:
0. GATE + index retag + the level row; `--check` 0.
1. **One tap, through On tap.** `Wall/Runtime/Rules/TapRule.cs` (`IsTap`, the two constants; `CardTapRule.IsTap` deleted, its 5 callers moved). `OnTapHost` (`Wall/Runtime/OnTap/`): on a tap, `OnTapRule.Hit(candidates)` → `Outcome(hit, answered, tourPlaying, lookOpen)`; Open selects through `SelectionEventBus` and opens the float; Close on an empty tap. `PoiCardHost` stops listening to `OnMarkerSelected`; the `card` action (registered by Card) opens it. The media slot registered at boot (`OnTapRule.MediaSlot`). Acceptance (PlayMode): a real tap selects and opens the float, not the card; Story opens the card for that place; an empty tap closes; a second tap on the same place closes.
2. **The data.** Family `app.ontap` (`app/on-tap.json`, `OnTapSettings`, v1, Wall, App scope); `POIData.tap`, `POIData.tap_marker`, `HierarchyLevelEntry.tap` (each "" by default: no byte added); `OnTapComposeRule.PlanFor(settings, style, mode, recipe of place → level → app, tap_marker, new TapEnv(safe width pt, roles))`; a live applier for `app.ontap`. Acceptance: LivingRoom byte-identical; a planted file round-trips; the plan changes on a live push.
3. **The float, Plaque.** `OnTapView`: one World Space panel per piece (here one: the Plaque body), drawn from the plan with the design system's tokens (`--ts-*` of `Theme.default.uss`), the picture through `TsMaskedImage` with `OnTapPictureRule.Crop`, the row `Buttons(place, settings, registry)` (≤ 5; the media slot's chooser); placed by `OnTapSpotRule.Solve` (null = the docked card) in the flat frame; `FloatPlacementOf(plan[Facing])`. Acceptance: the float stands beside the place, clear of other markers and the bars, at phone portrait and tablet landscape; buttons ≥ 44 pt; words ≥ 4.5:1 on the body.
4. **The line, the marker, the motion.** `OnTapLine` (`LineRenderer` halo + core; `OnTapRouteRule.Points` for straight · around; the x-ray pass behind a model); `MarkerView`'s selected state (`MarkerOf(plan, open, docked, hasModelOrRegion)`: the category fill and the line's two-tone ring); entrance `EntranceOf(plan[Entrance], form)` on `EnterExitPresetRule` (Grow here), exit `OnTapExitRule`. Acceptance: frames match `lab3` Plaque's in/out; Reduce Motion: a fade; Calm: the line still.
5. **2.7 in the Editor: the Preset + Compose family.** `EditorRowDrawers.Recipe(ctx, row, cells)` and `.Compose(ctx, row, part, …)` (generic: the next users are 1.2.1 Looks, the Marker set): Recipe a design cell (`RecipeDef`); each part's row lists "From the recipe: X" + the options, impossible ones greyed with `OptionWhy`, an override's dot (`OverridesOf`) and Back to the recipe; a Body / Recipe pick runs `Cascade` in the same Undo and shows its note; the ⚠ lines = `PlanFor(...).Warnings` (on this phone's width); a part the body does not use is a read-only "Not used (…)" line. The item lists through `DrawItemListField`; the three word rows through M2a3's word row *(if M2a3 part 4's word box is absent, they draw Planned)*. Acceptance: one test per row family (pick, grey, back, cascade, warning); a Body pick never moves Body; `EditorRowBindingTests`, `EditorPartRegistryTests` green; `builtBlocks` += `M3d`, `indexParts` += `tap:looks`.

LOOK: Plaque 4 looks × 4 formats, 0° / 30° / 60°; entrance + exit frames; the marker's selected state; 2.7 dark skin 880 + 620 pt beside `editor_27_d1.png`.

TEST PLAN: per step: 1 the tap fixture (new), `PoiCardSceneTests`, `SearchSceneTests`, `StudySceneTests`, `CardTapRuleTests` → `TapRuleTests`; 2 `WallDocumentFamilyTests`, `LivePushFamiliesTests`, the plan fixture; 3 the float scene test (band, 44 pt, contrast); 4 the line / marker scene test, `MarkerViewRuntimeTests`; 5 the compose drawer fixture, `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 4 → 5; past ~450 k hand off 5 (M3e's step 0).
Device-only (7 Jan): the float's legibility at 1-3 m; taps on small markers.
Out: Fan-out, the bunch, other recipes (M3e-M3g); Lift (M3e). Git: none.
WORKER MODEL: Opus + high (the shared pattern every On tap part and two later recipe nodes copy). SUBAGENTS: one read-only (every card test that taps a marker), Sonnet + medium.

---

## `And now: Unity block M3e -- Wall · On tap 2: Fan-out (Premium)`

GATE state: M3d's CORE green. **Owed first:** captures; Plaque prints (M3d's) as the baseline.

Replaces (this part): nothing in Unity (M3d's Plaque stays a recipe).

Goal: Premium's default looks like `L3c_ok.html` §1: one piece, the picture to its edges, the words on a ramp taken from the picture, the row (one pill + three glass discs) on the same surface, lifted 10 cm in layered planes, at every format.

First open:
- **Tablet, Premium Light:** tap → the Fan-out card, paper ramp, dark words; Dark: the picture's deep tone, light words. The row's plane sits in front of the picture's; a hairline rim, a soft shadow; turning the tablet the planes part slightly (layered lift).
- **Phone landscape:** picture left, words right, the ramp across *(only if L3e committed the landscape form; else the float docks, as the Lab before L3e)*.

Read first:
1. Shared list; M3·0's README §8.2 (`OnTapScrimRule`, `OnTapDepthRule`, `OnTapRowRule`).
2. Lab: `on-tap-compose.js` (`tcpFloatHtml` fan branch, `tcpBody` bleed, `tcpFit`, `tcpScrimFit`, `tcpRampTone`, `tapDepth`), `on-tap-compose.css` (`.tcp--ly-fan`, `.tcp-plate--on`, `.tap-bleed`, `--tcp-ramp`, the glass disc); `L3c_ok.html` §1, §4, §7, §8.
3. Prints: `lab3/fan_d1.png`, `fan_formats_light_d1.png`, `fan_formats_dark_d1.png`, `fan_frames_in_d1.png`, `fan_frames_out_d1.png`, `fan_pressed_c1.png`, `fan_states_d1.png`, `fan_turn_c1.png`, `cmp_ramp_light.png`, `cmp_buttons.png`, `cmp_arch.png`; `design_review/l3e/tap_land_a`, `tap_tab_a`.
4. Unity: `Services/Runtime/Ui/Components/Media/TsMaskedImage.cs` (+ its shader graph), `TsMediaFrame.cs`; M2a5's media record and import path *(class names: read M2a5's code)*; `Services/Runtime/Ui/Frames/` (9-slices).

Editor rows (retag → `M3e`): `global.on-tap.compose.layers`, `.picture`, `.lift`, `.tint`. **Index additions** (the Lab's L3c passive rows): `global.on-tap.picture-ramp` "Picture ramp" (passive, reads `OnTapDecl.Ramp` / `.Scrim`), `global.on-tap.lift-depths` "Lift" (passive, `lift_cm`, `lift_max_cm`, `layer_k`), both part `tap:looks`, block `M3e`.

Traps:
- **No USS gradients:** the ramp is a 1 × 64 `Texture2D` (alpha per row from `OnTapScrimRule.Stops`), tinted by `scrim_tint`, under the words, through `TsMaskedImage`'s mask; landscape rotates it.
- **No backdrop blur:** the glass discs are a translucent fill + rim + the shared shadow 9-slice (`cmp_buttons.png` is the reference); never a blur.
- **The scrim is computed at import, per picture:** a media record without scrim fields (an old import) gets the deep / paper defaults and a validator warning; re-import LivingRoom's pictures in this step.
- **Text XL:** the row goes tight (the pill drops its icon), then wraps; the words give up clear picture down to 40 pt; never overflow the band.
- **Layered lift:** each piece is its own panel at its z (`OnTapDepthRule`); the line ends at the words' z; refit ×0.6 up to 4 times when the float leaves the band.

Build:
0. GATE + index retag and the two passive rows.
1. **The ramp at import.** `OnTapScrimRule` over the picture's pixels at import (a ≤ 600 px read, the 20 × 10 grid over the area under the words for the default crop, the inks = the theme's three word colours per look); fields on the media record; the ramp texture generated per (tone, alpha) and cached. Acceptance: LivingRoom's pictures carry the fields; the worst sample ≥ 4.5:1 for the three inks in both modes (a test reads the texture and the pixels).
2. **Fan-out, one piece.** Card body + bleed picture (rounded frame, no arch), words on the ramp, the row on the same surface (`.tcp-plate--on`: one pill Story + three glass discs), `OnTapRowRule` tight / wrap, padding = the row's height; rim hairline + soft shadow. Acceptance: matches `fan_d1.png` / `fan_states_d1.png` at phone portrait (side by side in the report); 44 pt targets; contrast.
3. **Lift.** Flat · lifted (one z, the lean, the contact shadow) · layered (pieces by `layer_k`); the line to the joint's z (`camProject`-equivalent: the line rises from the marker to the piece). Acceptance: frames at 0°, 30°, 60° match `fan_turn_c1.png`; no piece leaves the band.
4. **Layers and Body colour.** Layers fan (the plates apart when the picture is not bleed) and constellation (≥ 600 pt); Tint by roles (`--ts-role-<r>` tokens) when the look tells roles apart, else greyed with its reason. Acceptance: each option draws or is greyed (a parity test over the plan).
5. **The four formats + Media inline.** Phone landscape form (picture left, words right; `land_pt` 330) *(if committed)*; tablet panel width (L3e: `--ts-ontap-panel` 348 px on the tablet *(verify in the committed theme)*); Media opens inline inside the card (kinds in place of the row). Acceptance: 4 looks × 4 formats prints beside `fan_formats_*` and `tap_land_a` / `tap_tab_a`.

LOOK: the full matrix (4 × 4 × 0° / 30° / 60°), entrance (Fly) and exit frames, pressed and Media open; the ramp light vs dark side by side with `cmp_ramp_light.png`.
TEST PLAN: per step: 1 the scrim import fixture; 2-5 the Fan-out scene fixture (band, 44 pt, contrast on the real pixels, piece count, z order); `ThemeFrameSceneTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 5 → 4.
Device-only (7 Jan): legibility and jitter of plates 10 cm off the wall at 1-3 m (spike 7: else a smaller lift or one plane); contrast on the lit and the shaded wall (spike 4).
Out: the bunch (M3f), other recipes (M3g). Git: none.
WORKER MODEL: Opus + high (the look the developer judges first; pixel-exact work against prints). SUBAGENTS: none.

---

## `And now: Unity block M3f -- Wall · On tap 3: o cacho de balões (Playful)`

GATE state: M3e's CORE green. **Owed first:** captures.

Replaces (this part): nothing.

Goal: Playful's default looks like `L3c_ok.html` §2-§3: the bunch held under the main balloon, strings meeting at one point, the main balloon biggest and on top, labels on the balloons' feet, the picture balloon behind the shoulder; Media blooms its kinds on free wall; Bob idles; landscape a column beside.

First open:
- **Tablet, Playful:** tap → the main balloon with the place's words, a string to the marker, the small balloons held under it; Media → four kinds bloom on an even arc with short strings, Media shows ✕ and a ring, the others at half opacity, the main balloon does not move; it bobs ≤ 4 pt (Calm half, Reduce Motion still, paused while a finger is down and 1 s after).

Read first:
1. Shared list; M3·0's `OnTapBunchRule`; kit `OnTapIdleRule`, `EffectGuardRule`.
2. Lab: `tcpBunchItems`, `tcpBunchFit`, `tcpTiesDraw`, `tcpTieAt`, `tcpJoint`, `tcpPieceHtml`, `tcpIdle`, `tcpIdleApply`, `tcpHeld`, `on-tap.js` `tapSpotKeep`; CSS `.tcp-bunch*`, `.tcp--b-balloon`.
3. Prints: `lab3/balloon_d1.png`, `balloon_formats_light_d1.png`, `balloon_formats_dark_d1.png`, `balloon_frames_in_d1.png`, `balloon_frames_out_d1.png`, `balloon_pressed_c1.png`, `balloon_states_d1.png`, `balloon_turn_c1.png`; `design_review/l3e/tap_land_a`, `tap_xl_a`.
4. Services: M2a5's `EffectGateRule.Gate`, `EffectResolver.Resolve`; `MotionRule` (the "idle" kind from M3a).

Editor rows (retag → `M3f`): `global.on-tap.compose.place` (strings), `.sub` (floatup), `.idle`, `.entrance` (inflate). **Index addition:** `global.on-tap.bunch` "Bunch" (passive, `OnTapDecl.Bunch`), block `M3f`.

Traps:
- **The balloon's outline is a 9-sliced sprite** (the Lab builds an SVG path after layout); the words sit inside its safe rect; the tie is at its foot.
- **Draw order:** small balloons before the main one (the main on top); the picture balloon behind the shoulder.
- **The bunch's box grows to every item** so the spot solver sees the whole bunch.
- **No physics:** the motion is the idle look (`OnTapIdleRule`) and the entrance (Inflate); the hit area stays at rest, grown by `MaxMovePt`.
- **Idle needs a loop slot:** while it loops, `LifeContext.LoopsTaken = 1` (the director arrives in M3h: until then a constant 1, wired in M3h).
- **Text ≥ L with Media open crowds the edge:** the `big_*` angles (L3e); at large text on portrait the kinds take the small balloons' spots.

Build:
0. GATE + index retag + the Bunch row.
1. **The balloon body + the bunch.** The main balloon (9-slice, words, Balloon bunch recipe), the small balloons from `OnTapBunchRule.Slots` (seeded sizes, labels on the foot), the picture balloon (`picture: piece`). Acceptance: matches `balloon_d1.png`; ≥ 44 pt per balloon; contrast on each face.
2. **Strings.** The main string (`line: string`, a Bézier from the ring to the tie, `tcpJoint`), each tie from a small balloon's foot to the hand point on the main string (`TieAt`), width 0.8 × the line's, with halo. Acceptance: every tie ends on the main string (a geometry test); `ontap_string`'s checks (one main string, every tie on it, seeded sizes).
3. **Media bloom.** `OnTapBunchRule.Bloom`: kinds on the free side, an even arc from 76° to −45°, radius 104 pt; hub ✕ + ring; others 0.5; `OnTapSpotRule.Keep` holds the body. Acceptance: matches `balloon_states_d1.png` (Media open); the body's position unchanged on open / close.
4. **Idle and entrance.** Bob through `OnTapIdleRule.Of(LookOf("bob"), gated form, half diagonal)`; `Held`; Inflate entrance; exit receding. Acceptance: max displacement ≤ 4 pt over 10 s of frames; Calm half; Reduce Motion 0; held while down + 1 s.
5. **Landscape and text XL.** The column beside the balloon (`land_k` 0.6), the picture balloon on the other shoulder; `big_*` angles at text ≥ L. Acceptance: prints beside `tap_land_a`, `tap_xl_a`; nothing outside the band.

LOOK: 4 × 4 × 0° / 30° / 60°; in / out frames; pressed; Media open in 4 Button looks (`ontap_selected`).
TEST PLAN: per step: the bunch scene fixture (geometry, 44 pt, contrast), the idle fixture, `MotionRuleTests` *(name: grep)*. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 4 → 5.
Device-only (7 Jan): Bob's comfort; the strings' thickness at 2 m.
Out: other recipes (M3g); the director (M3h: the idle's slot a constant until then). Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none.

---

## `And now: Unity block M3g -- Wall · On tap 4: as outras receitas e todas as combinações`

GATE state: M3j's CORE green (order above). **Owed first:** captures.

Replaces (this part): nothing.

Goal: every recipe and every option of the composer draws in Unity or is greyed with its reason; one test walks every pickable combination.

First open: **POI Editor › 2.7:** pick any of the 12 recipes or any part option → the float changes in the running app; nothing pickable draws the same as another.

Read first:
1. Shared list; kit `OnTapArcRule`, `OnTapFacingRule`, `OnTapRouteRule` (spring coil, elbows), `OnTapComposeRule.ArcLook`.
2. Lab: `tcpArc`, `tcpSub`, `tcpCoil`, `tcpRoute`, `tapDepth`'s hinge; CSS per body (`.tcp--b-bubble`, `-card`, `-lectern`, `-signpost`, `-note`), per entrance (`pop`, `swing`, `slap`, `fly`); `world/ontap-scenes.js` (`ontap_recipes`, `ontap_matrix`, `ontap_visible`, `ontap_turnsweep`, `ontap_lines`, `ontap_picture`).
3. Prints: `R3_ontap/prints/` (the L2b recipe prints *(folder names: list it)*), `lab3/other_look_c1.png`.

Editor rows (retag → `M3g`): the remaining compose rows (`body`, `look`, `line`, `route`, `marker`, `facing`).

Traps:
- **Sheet and Card only open the card** (no float); Minimal is a card with chips.
- **Constellation needs ≥ 600 pt** (yields on a phone, named).
- **Ring turn** opens the media kinds on the arc; its box and the model's are both solver obstacles.
- **Facing the wall hinges past 30°** on the near edge; the lectern leans 9°; no lean while hinged.
- **The exhaustive test runs the plan, not pixels:** pixels are sampled (one PlayMode scene per recipe × look at phone portrait + tablet landscape).

Build:
0. GATE + index retag.
1. **Bodies and pictures.** Bubble, card, lectern, signpost, note, sheet, cardonly, none (`none`: place, look, marker, sub only); pictures round, strip, piece (plate, 2°). Acceptance: each recipe's print beside the Lab's.
2. **Buttons place, look, sub.** Beside, arc (`OnTapArcRule.Layout`), in body; looks pill, roles, minis, chips; sub inline, arcfan, ringturn, floatup. Acceptance: every pickable pair draws differently (`ontap_visible` parity).
3. **Lines, routes, facing.** Spring (coil), rod, post, pencil, none; around / direct; hinge (`OnTapFacingRule`), facing the phone. Acceptance: `ontap_lines` and `ontap_turnsweep` parity (same body, < 24 pt per step over yaw −60..60, pitch −40..40).
4. **Entrances and idle.** Pop, swing, slap, fly; Sway. Acceptance: frames per entrance; Sway's chord cap (every point ≤ 4 pt).
5. **Every combination.** EditMode: every pickable combination resolves, Body never changes, every warning names an option; PlayMode sampled: every recipe × 4 looks inside the band, buttons ≥ 44 pt, no overlapping words, 4.5:1. Acceptance: counts in the report; a planted need removed turns the test red.

LOOK: every recipe × 4 looks at phone portrait + tablet landscape; the turn sweep as a contact sheet.
TEST PLAN: the recipe scene fixture, the exhaustive EditMode fixture, `WallOnTapComposeRuleTests`, `WallOnTapGeometryTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 5 → 1 → 2 → 3 → 4.
Out: zones (M3k). Device-only: the turn sweep on the tablet's real yaw. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: none.

---

## `And now: Unity block M3h -- Wall · Vida da parede e o diretor de efeitos`

GATE state: M3c's CORE green. **Owed first:** captures; "before" print of the wall at rest.

Goal: the wall's looks play on it (birds, glows, repaints, a hinged door, walkers, the mascot peek), each through its template; one director caps them by the policy, the phone's tier and the frame guard; no look flashes more than 3 times a second.

Replaces (this part): nothing (Wall Life is new); `StudySampler`'s empty thermal state → the port.

First open:
- **Tablet:** the wall's looks play; open a float → one loop slot goes to its idle; heavy load (dev switch) → the loops drop to Calm, back after 10 s.
- **POI Editor:** 3.1.5 On the wall › Its Media here (the wall's uses), Budget, Everything on this wall (a read-only view); 3.3.5 a place's uses; 5.2 Looks by kind › Wall Life; 1.5 Performance › frame guard rows.

Read first:
1. Shared list; kit README §3 (Wall Life), §4 decisions 5-8, §8 (the guard), §8.1; PORT_MAP §7, §11, §12.1; kit `Rules/WallLife/*`, `Data/WallLifeDocument.cs`, `Records/WallLifeRecords.cs`, `Tests/EditMode/WallLifeDirectorTests.cs`, `WallLifeLookRuleTests`, `WallEffectGuardTests`.
2. Services (M2a4, M2a5): `Rules/Device/DeviceTierRule.cs`, `Records/DeviceTierRecords.cs`, `Rules/Effects/{EffectGateRule,EffectResolver,EffectBudgetRule,EffectLookFacts,EffectKinds}.cs`; `Study/StudySampler.cs`; `app/policy.json`'s `PolicySettings`.
3. Lab: `world/wall-life.js` (`lifeUses`, `lifeStates`, `lifeTrigger`, `lifeInView`, `lifeAvoid`, the parts `lifeRepaint`, `lifeFlat`, `lifeHinged`, `lifeAgent`, `lifeParticles`, `lifeGlow`, `lifeGuest`), `core/effects.js` (`EFFECT_KINDS["wall life"]`, the `wl_*` looks, `frameGuardStep`), `editor/looks.js`.

Editor rows (retag → `M3h`): `places.the-wall.on-the-wall.its-media-here`, `.budget`, `.everything-on-this-wall`; `places.a-poi.on-the-wall.each-use`, `.its-cue-time-and-date`, `.points-at-the-content`, `.plays-make-media-for-this-use`; `library.media-looks.looks-by-kind` (Wall Life kind), `library.media-looks.wall-life-parts` (passive); `app.policy.performance.frame-guard.budget`, `.over`, `.back`.

Traps:
- **No L3 print of the templates as records** (the Lab still draws fixed parts): the templates are the Lab's seven parts (`repaint`, `flat`, `hinged`, `agent`, `particles`, `glow`, `guest`) exactly as `wall-life.js` draws them; nothing new.
- **LivingRoom has no Wall Life data:** a test wall with one use per template (the Lab's `wl_*` looks) is the fixture; LivingRoom gets a `wall-life.json` only if the developer adds uses.
- **Particles cross their span** (the use's box, else its section), never the whole wall (kit decision 5).
- **The frame time is `FrameTimingManager`'s CPU / GPU work time** (`enableFrameTimingStats` on; M2a4's trap), never `Time.unscaledDeltaTime`.
- **Adaptive Performance:** only `com.unity.modules.adaptiveperformance` is in the manifest; the package + Samsung provider are added here (size in the report); elsewhere the port is null (= None).
- **Flash cap:** a look whose luminance changes > 3 times / s at any form is refused by the build check and named in the Editor.

Build:
0. GATE + index retag.
1. **The data and the templates.** Family `wall-life` (`wall-life.json`, `WallLifeDocument`, v1, Wall scope); a place's uses on its place file (`on_wall`, additive: no bump); `LifeTemplateRegistry` (`Wall/Runtime/WallLife/`): one template per part, each a MonoBehaviour that plays a `LifeUseState` (`Env`, `Run`, `T`, `Still`) on the wall plane (sprites in `Apps/<Wall>/Content/WallLife/`); the Lab's `wl_*` looks seeded in the app library. Acceptance: each template plays its look on the test wall (frames); `DataInertTests` green.
2. **`EffectDirector`** (`Wall/Runtime/WallLife/EffectDirector.cs`): each frame builds one `LifeUse` per use (`WallLifeLookRule.LifeUseOf` with M2's gate), sets `InView`, `WhenFits` (the WallTime seam), `TimeWait`, calls `WallLifeDirector.Step`; a tour step's cue calls `Fire`; the told place's box is avoided (port from M3j: until then none). Acceptance: `WallLifeDirectorTests` green in Unity; PlayMode: at most `loops` play in view.
3. **The device and the guard.** `DeviceTierRule.Start` (hint from `SystemInfo.systemMemorySize`), `AfterWarmup` (3 s), `Step` each frame after `EffectGuardRule.Step`; `LoopsCap`, `ShowcaseStill`, `Floor` into every gate; `IThermalState` over Adaptive Performance (null elsewhere); `PolicySettings.effects` (`EffectPolicy`, additive); the On tap idle's `LoopsTaken`. Acceptance: a planted frame series drops a form after 2 s over 33 ms and restores after 10 s; Low tier caps loops at 1; `frame perf` logged per minute with the thermal state.
4. **The flash cap.** `WallLifeLookRule` / a new `FlashRule` counts luminance flips per second for a look's forms; the build's check and the Editor's warning. Acceptance: a planted 4 Hz flicker look is refused, named; every Lab look passes.
5. **The rows.** 3.1.5 / 3.3.5 lists (the list accordion, `EditorRowDrawers.List`), each use's look pick, cue, points; Budget; Everything on this wall (read-only lines with Go to); 5.2 Wall Life looks (knob cells by `WallLifeLookRule.Knobs`); 1.5 frame guard rows bound. Acceptance: one test per list action; a use's look pick updates the running wall (live push).

LOOK: each template's frames (in view, still under Reduce Motion, Calm); the wall with 3 loops at phone portrait and tablet landscape, 4 looks; the Editor rows dark skin 880 + 620 pt.
TEST PLAN: per step: the kit's Wall Life fixtures, the template scene fixture, the director PlayMode fixture, `ServicesDeviceTierRuleTests`, the flash fixture, the rows fixture, `LivePushFamiliesTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 4 → 5.
Device-only (7 Jan): frame time + memory with Wall Life on the tablet (§8 budgets); the warm-up's tier; thermal over 20 minutes.
Out: scenes and moments (M4-M7); the told place's avoid box until M3j. Git: none.
WORKER MODEL: Opus + high (a frame-loop host over three pure rules and a package). SUBAGENTS: none.

---

## `And now: Unity block M3i -- Wall · Os marcadores na parede real`

GATE state: M3b's CORE green. **Owed first:** captures; the 3 Dec marker walk's results (decision 4).

Goal: the legacy markers behave on the printed wall at the tablet's density: thresholds in pt, LOD bands from the walk, a missing level and size-aware overlap named, the Verified lock, labels never under their minimum; the Specific Marker rows drawn per part.

Replaces (this part): the px thresholds (markers → 4); `SpecificMarker.cs`'s one partial (→ per-part drawers).

First open:
- **Tablet at 1, 2, 3, 5 m:** the same marker density as the walk's prints; labels never smaller than the minimum (they hide instead); a place in a level that no longer exists shows the default level and the Editor names it.
- **POI Editor › a POI:** Position and facing, The Verified lock, Marker look rows, each its own drawer.

Read first:
1. Shared list; `_2.4_Marker_LOD.md`, `_2.5_Marker_Displacement.md` (the thresholds' meaning); the walk's notes *(location unknown: decision 4)*.
2. `Wall/Runtime/Markers/LODController.cs` (`EvaluateDensity`, `SelectAndHide`), `Wall/Runtime/Rules/{ClusterGrouping,MarkerOverlapResolver,MarkerHierarchyResolver}.cs`, `Markers/World/MarkerLeaderLine.cs`, `Tracking/ARZoomGestureInput.cs`; `MarkerLayout` (proportions).
3. `PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs` (`DrawSpecificMarkerOptions`, `DrawPoiMarkerStyleFields`, `DrawPoiCustomSymbolRow`, `DrawPoiBadgeStyleFields`, `DrawPoiOutlineFields`, `DrawPoiSearchKeywordsField`, `DrawPoiSummaryRows`), `MarkerSceneEdit.cs`, `PositionTabs.cs`; `PoiEditor/Editor/Shell/EditorPartAttribute.cs`, `EditorPartContext.cs`.

Editor rows (retag → `M3i`): `global.orientation-lod-zoom-displacement.{orientation,lod,zoom,displacement}`, `global.hierarchy-levels.unity-s-hierarchy-levels-section`, `global.labels-and-tags.the-marker-label-looks`, `global.markers.symbols`, `places.a-poi.position-and-shape.position-and-facing`, `.the-verified-lock`, `places.a-poi.marker-look.badge-category-and-custom-symbol`, `.layers-point-look-region-look-per-shape`.

Traps:
- **pt on a reference height:** pt = px / (`Screen.dpi` / 160) in the app; the Editor's Game view at the pinned frame (`unity-playmode-fixture`); a test never depends on the window's size.
- **The migration converts at the developer's tablet's dpi** *(its dpi: read from the device session notes, else 160 dp base = identity)*.
- **`LODControllerEvaluateTests` has two known flakes** (DeterministicAcrossRuns, settle): rerun alone before blaming the change.
- **Specific Marker's split is a move:** no row changes behaviour; one drawer per index row, the window's partial deleted at the end.

Build:
0. GATE + index retag.
1. **Thresholds in pt** (markers → 4): the five fields renamed `_pt`, values converted; readers multiply by the panel's px per pt once per frame. Acceptance: a pair; the four-format test (new): the same marker count hides at phone and tablet for the same wall size in pt.
2. **LOD bands and labels.** Bands re-tuned from the walk (values in the report); wall labels' minimum size + the text-size step (a label under its minimum hides). Acceptance: the band table; a label never drawn under the minimum at any band.
3. **A missing level; size-aware overlap; Verified.** One rule (`MarkerHierarchyResolver.MissingLevel`: the default level, a validator warning naming place and level); overlap by the markers' screen sizes (`MarkerOverlapResolver`); Verified lock on plane walls (a verified place's position not draggable). Acceptance: one test each, named messages.
4. **Specific Marker per part.** Each `DrawPoi*` becomes an `[EditorRow]` drawer on `EditorPartContext` for its index row; the partial deleted. Acceptance: `DetailCardEditorTabTests` / the places tab tests unchanged; the binding guard green.
5. **The Thursday's list.** The values to check (bands at 1-5 m, labels in landscape, taps on small markers, `_2.6.2`'s nine boxes) as a checklist in `device-session`. Acceptance: the list in the report.

LOOK: the wall at 4 formats with the same markers; LOD at the four distances (Editor's camera); labels at text S and XL; the Editor rows dark skin.
TEST PLAN: the thresholds pair, the four-format fixture, `LODControllerTests`, `LodRealPipelineTests`, `DisplacementSettingsRealMarkerTests`, `ClusterGroupingTests`, `MarkerHierarchyResolverTests`, the places tab tests, `EditorRowBindingTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 3 → 2 → 4 → 5.
Device-only: every value of step 2 on the printed wall.
Out: ports (M3j). Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: one read-only (every reader of the five px fields), Sonnet + medium.

---

## `And now: Unity block M3j -- Wall · As portas da parede e o que os marcadores dizem`

GATE state: M3i's CORE green. **Owed first:** captures.

Replaces (this part): nothing (the ports are new; the Lab's globals `WORLD.told`, `pointers.target`, `world.placeRank` are their source).

Goal: higher domains read the wall through Wall's ports (keep-out boxes, the told place, the pointer target, marker weights, `solemn.now`); the markers say a place's condition, its state through time, its interest rank and its number.

First open:
- **Tablet:** open the time control or the search → labels under it yield; a tour step (dev) → the rest of the wall dims and Wall Life keeps off the told place; a place marked solemn → the unprompted manager holds offers while it is told.
- **POI Editor:** 2.4 Condition (a list), Through time, Markers by the visit's interest; 2.3 Numbers on the places, Playing; 3.3.1 Solemn point.

Read first:
1. Shared list; `_6.0` §2 (Wall's row of registries and ports, :108), :114-115.
2. Lab: `world/pointing.js` (`ptrToldBoxes`, `pointers.target`), `world/world.js` (`world.told`, `world.placeRank`, `world.placeMarker`, `world.placeSelected`, `world.placeTime`, `world.labelChrome`), `world/wall-life.js` (`lifeAvoid`), `world/place-numbers.js`, `guidance/*` (`D.poi.solemn`) *(paths: grep)*.
3. Unity: `Services/Runtime/Rules/Unprompted/UnpromptedRule.PaceNow` (its `solemn`, `solemnEnd`); `Services/Runtime/Ui/Screens/FootControlSlot.cs` (the pattern of an upward slot).

Editor rows (retag → `M3j`): `global.markers.condition`, `.through-time`, `.markers-by-the-visit-s-interest`, `.marker-looks`, `.the-wall-s-default-picks`, `.the-wall-s-default-label-and-tag-picks`; `global.labels-and-tags.numbers-on-the-places`, `.playing`; `global.categories.each-category`, `.each-category-s-keywords`; `places.a-poi.identity.solemn-point`.

Traps:
- **Ports are registries Wall owns, filled from above:** `KeepOutRegistry.Add(owner, Func<Rect>)`, `ToldPlace.Set(id, box)`, `PointerTargetPort.Set(id)`, `MarkerWeightRegistry.Add(owner, Func<string, float>)`, `Solemn.Now` (a point + a date) with a typed `Changed` event; each a `StaticState` entry.
- **The condition, Through time and the rank read data M4 / M10 own later:** M3 builds the port and the drawing; the default weight is 1.
- **Labels yield to keep-out boxes** (fold, then hide), never overlap.

Build:
0. GATE + index retag.
1. **The five ports** (`Wall/Runtime/Ports/`), each with its guard entry and a test registering a stand-in owner.
2. **Their first readers:** the labels and the On tap solver read keep-out; Wall Life and the markers read the told place (dim the rest, avoid its box); the markers' size reads the weights (`placeRank`); `UnpromptedRule.PaceNow` reads `Solemn.Now`.
3. **Condition badge + Through time.** The condition list (2.4) drawn as the badge; a place's state through time as the marker's look (the Lab's `world.placeTime`). Acceptance: prints beside the Lab's.
4. **Topic rank + numbers.** The visit's interests → weights (`D.wall.topicRank`); numbers on the places (`D.wall.labelNumbers`). Acceptance: the rank orders sizes; numbers follow the place order.
5. **The rows** (the list accordion for Condition and categories; the solemn row). Acceptance: one test per list action; live push.

LOOK: 4 looks × phone portrait + tablet landscape: a told place, yielded labels, badges, numbers.
TEST PLAN: the ports fixture, the readers' scene tests, `StaticStateGuardTests`, `ServicesUnpromptedTests`, the rows fixture. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 2 → 3 → 4 → 5.
Out: edge pointers (M3L); the data of condition and rank by date (M4, M10). Git: none.
WORKER MODEL: Opus + high (ports every later domain joins). SUBAGENTS: none.

---

## `And now: Unity block M3k -- Wall · Zonas, regiões e o relatório de prontidão`

GATE state: M3g's CORE green. **Owed first:** captures.

Replaces (this part): nothing (zones and regions are new in Unity).

Goal: zones and sections are records the Editor edits and the build checks; a place's regions are drawn by Wall's own mesh with `_4.1.8`'s values; 9.2 lists what stands between the wall and its visitors.

First open:
- **POI Editor › Places › a zone:** Cut into N sections, a section's edges and sound, a find; **9 Publish › 9.2 Content:** lines (state, count, Go to) for every place, zone and look with a problem.
- **Tablet:** a region-shaped place draws its outline and fill on the wall.

Read first:
1. Shared list; kit README §3 (sections, zones), §5 questions 2-3; kit `Rules/Sections/*`, `Rules/Geometry/WallShapeRule.cs`, `Data/{ZoneData,WallShape,WallPlaneData}.cs`, `Tests/EditMode/{WallSectionRuleTests,WallZoneRuleTests,PanoramaFixture}.cs`.
2. `_4.1.8_Markers_And_Regions_Design.md` (region values); Lab `world/world.js` (`drawWallRegion`, `drawWallFill`), `world/zone-plan.js`, `editor/*` zone rows *(grep)*.
3. `_6.0` :465 (tab 9 stores nothing: lines from each home row's `check`).

Editor rows (retag → `M3k`): `places.a-zone.cut-into-n-sections`, `.a-section`, `.a-section.its-sound`, `.a-find`, `.other-shapes`; `places.a-poi.position-and-shape.region-shapes-and-knots`; `publish.content.lines`, `publish.content.the-readiness-report`; `places.the-wall.tracking.the-wall-s-scale`.

Traps:
- **Panorama's data is not in Unity:** the zones are proven on the kit's `PanoramaFixture` (its three print zones, gaps allowed); LivingRoom has none (a room, no plane).
- **One `WallShape` for zones and regions** (`{x, y}` knots; kit question 2 a).
- **9.2 stores nothing:** every line is a home row's check + a count + a link.

Build:
0. GATE + index retag.
1. **Zones as records:** family `zones` (`zones/<id>.json`, `ZoneData`, v1); `WallSectionRule.Sections`, `SectionOf` derived, never stored. Acceptance: kit fixtures green in Unity; a planted zone folder round-trips.
2. **The zone rows:** Cut (`Recut`, one Undo), a section's edges (both, kit question 3 a), its sound, a find; `WallZoneRule.Problems` in the Editor and the build. Acceptance: one test per row; named problems.
3. **Regions by Wall's mesh:** a place's `List<WallShape>` drawn as a mesh (outline + fill) with `_4.1.8`'s values; its tap inside (`WallShapeRule`). Acceptance: prints beside the Lab's; a tap inside opens On tap.
4. **The wall's scale row:** `WallPlaneData` (`plane`), `WallUnits.ShownMetres` null until verified. Acceptance: the row writes the plane; a distance shows only when verified.
5. **9.2 Content and the readiness report:** lines from every M3 home row's check (places without a level, empty names per language, looks refused, zones with problems, media without scrim); each links home. Acceptance: a planted problem per kind appears once with its link.

LOOK: the zone rows and 9.2 dark skin 880 + 620 pt; regions at 4 looks × 2 formats.
TEST PLAN: the kit's section / zone / shape fixtures, the zone rows fixture, the region scene test, the 9.2 fixture, `EditorRowBindingTests`. End: one CORE.
Stop when: 0-5, CORE green. **Stop order:** 0 → 1 → 5 → 2 → 3 → 4.
Out: faces, the tiled copy (M3L); 9.3-9.7 (M2c). Device-only: none. Git: none.
WORKER MODEL: Sonnet + high (records and rows on kit rules already tested). SUBAGENTS: none.

---

## M3L · Depois do piloto (outline; its brief after M3k's report)

`P_pilot_priorities.md` :64 moves these after the January tests: the U's faces and corners (`WallFaceRule`, the 22 m fixture, needs the museum's measurements); the tiled wall copy (`WallCopyRule`, Addressables per section; the flat wall then uses it); the strip; safe standing spots (3.1.3's five rows; `stand_m`); edge pointers (`pointing.js`, ≤ 2, the pointer target already built in M3j; 1.3.4 `pointing`); under the river (Fun); caption anchors; quiet hours (3.1.1 `quieter-overrides`); the wall's theme override; `geo.json` v1 (lat, lon, north); the Marker set recipe (Preset + Compose's third user); 1.3.4 `where-am-i-the-wall-strip`; 5.2's two `later` rows; Panorama's import (M14a).

---

## Architect, before launch

1. **L3e committed** (its On tap landscape and tablet panel width) before M3·0; M3·0 reads only committed files.
2. **A small Lab item (proposed "L3f · A parede: estados e vida"):** the AR states × 2 styles as prints (each classed notice or content), the flat wall's print, Wall Life's seven parts as template records with their rows. Until it lands, M3c builds only the existing hint and M3h the Lab's parts as drawn (decisions 3 and 6). Target: before M3c's launch.
3. **M2a3 parts 3-4, M2a4, M2a5, M2a6 committed and green** (the types M3 compiles on). Re-read `VersionOf` and fix the version table above in each part's launch line.
4. **The 3 Dec marker walk's results**: where they are (no file found by grep on 2026-12-03); M3i's step 2 needs them.
5. **Index:** add `M3a`…`M3k` to `render_index.py` (M3a step 0); the four index additions (level On tap, Picture ramp, Lift, Bunch) as written in M3d-M3f.
6. **Kit README / PORT_MAP:** the index ids (`global.on-tap`, not `app.screens.on-tap`) corrected in M3·0.
7. **Thu 7 Jan's list** (device session, the evening-before build): parts done by then; spikes 4 (contrast lit / shaded) and 7 (floating plates); AR states on the real wall; Wall Life's frame time if M3h is in.
8. **Adaptive Performance + Samsung provider:** approve the package add (M3h) in the plan's packages line.

## Decisions that are really the developer's (plain words; the recommendation is taken)

1. **Tapping a place opens its little floating panel first, not the card.** The panel shows the place's name, a picture and up to five buttons (Story, Guide, Save, Media…); Story opens the full card. This is what the Lab decided; the alternative (the card at once on some walls) keeps two behaviours. **Taken: the panel first, everywhere.**
2. **What 7 Jan shows.** M3 is now eleven Unity parts for five planned days. **Taken:** build in the order that puts On tap (Plaque, Fan-out, the bunch) on the tablet by 7 Jan, then the AR states and the wall's life; the data clean-ups, marker tuning, ports, other recipes and zones follow in the week after. The tests at the end of January still get all of it.
3. **When the camera loses the wall.** The Lab only designed one message ("point at the wall" with a line under it). **Taken:** that one message for every "lost" state now; a short Lab round prints the others before the parts that need them; nothing invented in Unity.
4. **Marker spacing on your tablet.** The spacing rules are in screen pixels today, so a tablet and a phone behave differently. **Taken:** convert them to points from your tablet's density, keep today's look, and tune them on the printed wall on 7 Jan (or from the 3 Dec walk's notes if you have them: please say where they are).
5. **A phone that cannot run AR.** **Taken:** it opens the wall's photo with the markers on it (pan and zoom by finger); the tiled high-resolution copy comes after the tests.
6. **The wall's living looks (birds, lanterns, the mascot peeking).** **Taken:** Unity builds the Lab's seven kinds exactly as the Lab draws them; LivingRoom gets uses only if you add them in the Editor (it has none today).
7. **Effects follow the tablet's health.** **Taken:** install Unity's Adaptive Performance with the Samsung provider so the app calms its effects when the tablet heats; its size goes in the report.
8. **The museum wall (Panorama).** Its data is not in Unity yet. **Taken:** zones are built and tested on its fixture now; its import stays with the second wall (M14a).

## Plan or kit vs code (cite; fix in the docs)

- `_6.0` §3's M3 bump "`wall.json` 2 → 3" is stale: M2a5 takes wall to 3, so M3's is 3 → 4 (and markers / place likewise, table above).
- `_6.0` M3 row names "`SpecificMarker` into per-part drawers": no such runtime class; it is the Editor partial `POIEditorToolWindow.SpecificMarker.cs`.
- `_6.0` M3 row default "Premium Plaque": L3b made Premium's default Fan-out (`TAP_STYLE_RECIPE`).
- Kit README §3/§8 index ids `app.screens.on-tap` (1.3 / 1.3.5) → `global.on-tap` (2.7); kit decision 7's file for `OnTapSettings` (`app/`) → `app/on-tap.json`, family `app.ontap`.
- Kit `OnTapComposeRule` (12 parts, 9 recipes, fallback chains) vs the Lab (14, 12, no chain): M3·0.
- The kit's `export_lab_compose.js` would throw on the current Lab (`needStr` on `{any}`) *(read, not run)*.
- `_6.0`'s "the Immersal map → `Content/Tracking/`" assumes a Resources load: the map is a scene reference (`XRMap.mapFile`); `immersal_map_id` is read by nothing.
