# 6.9 · The Wall kit for M3

The pure rules of M3 "The wall" (_6.0 §4: faces, sections, the tiled wall copy, the AR session's states, On tap, Wall Life, the 22 m
fixture), ported from the Lab where it decided them and written from the plan where it did not, with their records and their EditMode
tests, ready for the M3 builder to place in `Assets/Framework/Wall/` and compile. Nothing here has touched the Unity project.

- **What it holds:**
  - the wall's geometry: a shape's outline, length, offset, slice, window, box, corner smoothing and a tap inside it (`WallShapeRule`);
  - the wall unit to cm and metres, the photo's length and the verified walking length (`WallUnits`);
  - the faces, the U: a developed x to its face, to its face's cm, to metres in its chain's frame; the corners (`WallFaceRule`);
  - the sections and zones: the C5 count, the cut, a section's name, the section a point lies in (gaps allowed), a recut, the finds, the checks the Panorama's data needs (`WallSectionRule`, `WallZoneRule`);
  - the tiled wall copy: a section's tiles under the texture cap, a point's tile and uv, the tiles a box reads, the On-tap crop (`WallCopyRule`);
  - the AR session as a state machine: localising, tracking, limited, lost, relocalising, background and the resume, with the Lab's timers (`ArSessionRule`), and look-away and return (`LookAwayRule`);
  - On tap: the place under the finger, what a tap does, the look's pick, its three item lists over the app's one action registry (the row, the media slot and its chooser, the search's row), the placement and the line's entrance (`OnTapRule`), where the float stands: the free-spot solver (`OnTapSpotRule`, §7), and what it is made of: the composer's 14 parts, 63 options and 12 recipes, Body first, no fallback chain, the greyed options and the cascade (`OnTapComposeRule`), the line's route (`OnTapRouteRule`), the arc (`OnTapArcRule`), the hinge (`OnTapFacingRule`), the idle (`OnTapIdleRule`), the balloon bunch (`OnTapBunchRule`), the bleed's ramp baked at import (`OnTapScrimRule`), the lift and its layers (`OnTapDepthRule`), the picture's crop (`OnTapPictureRule`), the row's fit (`OnTapRowRule`), the exit (`OnTapExitRule`) and the kept spot's clamp (`OnTapSpotRule.Clamp`) (§8, §8.2);
  - Wall Life: the looks as data read into M2's effect rules, the kind's knobs declared once, M2 decision 11's Calm migration, when and how long a use plays, and the director (When, counts, the policy's slots, the spotlight, a step's moment, Calm's still) (`WallLifeLookRule`, `WallLifeTriggerRule`, `WallLifeDirector`), the frame guard the director applies to every loop (`EffectGuardRule`, §8) and how the director reads the phone's tier (Services' `DeviceTierRule`, moved to the M2 Services kit on 2026-12-02, §8.1).

  In all (M3·0, 2026-12-03): 25 rule types, 76 Wall record types (8 files), 16 Data records (4 files) and **112 NUnit tests in 17 fixtures** (the device tier's 4 moved to the M2 Services kit, 2026-12-02). They port 9 of the 22 Lab Node checks on these sources (the other 13 are the Album's and the Games' rules) and the pure kernels of 18 browser checks, and run on the Panorama's real numbers (`PanoramaFixture`), the Lab's wall (`LabWallFixture`) and the Lab's own On-tap answers (`LabSpotExpected`, `LabComposeExpected`: generated from the committed Lab, be2ae5b).
- **What it is not:**
  - the runners and views: the session host over ARSession and the tracker, the director's host and the templates (prefabs), OnTapView, the regions' and markers' drawing, the strip;
  - the Editor rows and drawers (cited in §3 by their EditorIndex ids);
  - the 22 m fixture's generator (it waits for the museum's measurements of the U; the rules take them as data), a moment's parts playing together (Stories, M4-M7), the album's sets, the hunt and the sound walk (their domains), and the smaller M3 rows (places' numbers, topic rank, caption anchors, the condition scale, under the river): PORT_MAP §10.
- **The map:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, the rules with no Lab source, and what each kit type replaces or adapts in Unity (§9).
- **Reused, never duplicated:** M2's `ScopeCell`, `MotionRule`, `EffectGateRule`, `EffectKinds`, `EffectLookFacts` / `EffectUseFacts`, `EffectBudgetRule` and `WallPlane`; the WallTime kit's `TimeTag` and `TimeTagRule`. The compile check builds against both kits' sources. (K3, 2026-12-02: the M2 kit's `EffectKinds.cs` is now a mirror of Unity's own, M2.0's, never copied; this kit's dependency compile line sits at Windows' 32,767-character limit: give `build_and_run.sh` a response file, as `_6.8`'s, before any kit it reads gains a file.) The M2.0 Design System kit's (`_6.13`) `ItemRef`, `ItemListSpec`, `ItemListRule`, `ActionRegistry` / `ActionDef` / `ActionContext`, `KnobDef` and `ThemeCellRule` (On tap's lists, its Recipe and Compose cells), and its tests' `LabActionsFixture` (the Lab's 11 actions).
- **Compiled and run:** see §6.

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Data/WallPlaneData.cs`, `WallShape.cs`, `ZoneData.cs`, `WallLifeDocument.cs` | `Wall/Runtime/Data/` (the folder of `TileStories.Data.asmdef`, beside `WallConfigData.cs`) | `TileStories.Data` (L3) |
| `Runtime/Records/*.cs` (8 files) | `Wall/Runtime/Records/` (new) | `TileStories.Wall` (L4) |
| `Runtime/Rules/<Feature>/*.cs` (Geometry, Units, Faces, Sections, Copy, Session, OnTap, WallLife) | `Wall/Runtime/Rules/<Feature>/`, the same subfolders, beside today's flat `Rules/` files | `TileStories.Wall` (L4) |
| `Tests/EditMode/*.cs` (17 fixtures + `LabWallFixture.cs`, `PanoramaFixture.cs`, `LabSpotExpected.cs`, `LabComposeExpected.cs`) | `Wall/Tests/EditMode/` (its `Wall.Tests.EditMode.asmref` already points at `TileStories.Editor.Tests`) | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity | — |
| `PORT_MAP.md`, `README.md` | stay in `proj_guides/_6.9_M3_Wall_Kit/` | — |

M3·0 (2026-12-03) added `Rules/OnTap/OnTapBunchRule.cs`, `OnTapScrimRule.cs`, `OnTapDepthRule.cs`, `OnTapPictureRule.cs`, `OnTapRowRule.cs`, `OnTapExitRule.cs`, `Records/OnTapPieceRecords.cs` and `Tests/EditMode/WallOnTapBunchRuleTests.cs`, `WallOnTapScrimRuleTests.cs`, `WallOnTapPieceRulesTests.cs` (same homes as their folders).

Let Unity make every `.meta`. Namespaces:
- the Data records: `TileStories.Data` (as `WallConfigData` and `POIData`);
- the records and rules: `TileStories.Wall`;
- the tests: `TileStories.Editor.Tests`.

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use. Two names were chosen to stay apart: `WallPlaneData`
(M2's `Services.WallPlane` is the media rules' plain input; `WallUnits.MediaPlane` builds it) and `WallTap` (Card has a nested
`TapOutsideDismissal.TapOutcome`).

**The order:** the M1 data split and the WallTime kit come first (wall.json's records, `TimeTag` in the Data assembly), then the M2
Services kit (`ScopeCell`, the effect rules). This kit compiles on both.

## 2 · The asmdefs

- **`TileStories.Wall`** (`Wall/Runtime/TileStories.Wall.asmdef`, L4) needs **nothing new**. It already references `TileStories.Data` and `TileStories.Services`; the rules use only those and `System`, `System.Linq`, `System.Globalization`.
- **`TileStories.Data`** (L3) already references `TileStories.Services` (for `ScopeCell`). `EffectUse.when` holds WallTime's `TimeTag`, which the WallTime kit places in the Data assembly (`WallTime.Runtime.Data.asmref`, M1): nothing to add.
- **`TileStories.Editor.Tests`** already references `TileStories.Wall`, `TileStories.Data` and `TileStories.Services`. The director's When test also reads `TileStories.WallTime`, which M1 adds to it.
- **Wall never references WallTime** (L5 is above L4). A use's When reaches the director as a plain bool, `LifeUse.WhenFits` (and its words), which the host fills through a seam Wall owns: a `Func<IReadOnlyList<TimeTag>, bool>` that the WallTime host registers at boot with `TimeTagRule.Fits(time, tags, state)`. M2's `EffectUseFacts.WhenFitsHome` is filled the same way with `TimeTagRule.FitsHome`.
- **`noEngineReferences`:** the rules and records compiled with no Unity reference at all (§6). If decision 3 of _6.0 splits a `TileStories.Wall.Rules` assembly, `Runtime/Rules/` and `Runtime/Records/` move into it unchanged. `RulePurityTests` should list `WallUnits`, `WallLifeDirector`, `OnTapDecl` and the records by name (they are not named `*Rule`).

## 3 · Using it in M3

- **The wall's units:** `var units = new WallUnits(wall.plane)` once per load. Every cm on the wall is `units.ToUnits(cm)`; a shape's outline is `WallShapeRule.Outline(shape, units.UnitsPerCm)`. A distance shown to the visitor is `units.ShownMetres(x0, x1)` (null until 3.1.2's scale is verified: `places.the-wall.tracking.the-wall-s-scale`).
- **The faces** (`places.the-wall.tracking`, 3.1.2): `var frames = WallFaceRule.Frames(wall.faces)` once per load; a place's world position is `WallFaceRule.Position(faces, frames, units.ToCm(x), units.ToCm(y))` in its face chain's frame (the chain's root is placed by its tracking map, `face.map`). `CornerNear` tells the markers' layout and the strip camera when a point is at a corner. The build check runs `WallFaceRule.Problems(faces, units)`.
- **Sections and zones** (`places.a-zone`, 3.2: rows `cut-into-n-sections`, `a-section`, `a-find`): `WallSectionRule.Sections(zones)` once per load; a place's section is `SectionOf(x, sections)` (derived, never stored: files.md §7). The list's Cut is `Recut(n, units, places, zones, nameFrom, fallback)`, one Undo step; the passive "for the real wall" count is `ForLength(units.LengthM, 2.8)`. A section's standing spot is a pick of 3.1.3's safe spots (`places.the-wall.standing`). The Editor and the build run `WallZoneRule.Problems(zones, places, units, wall.place_order)`.
- **The wall copy:** the bake cuts each section with `WallCopyRule.Tiles(section, units, pxPerCm, cap)` (Addressables key `<section>/<index>`); the night floor, a TimePatch, a map drape and the puzzle read `Over(tiles, x0, x1)` and `Uv`; the phone's tier sets the cap and `Density`. The On-tap picture is `CropOf(placeBox, units)`.
- **The AR session:** a session host keeps an `ArSessionStatus` and calls `ArSessionRule.Step(status, input)` each frame with the unscaled time, the app's focus, AR Foundation's tracking state and the tracker's success. Its answer drives:
  - the markers and Wall Life (`ContentShown`);
  - the tour and the placement (`WallSteady`: `IArWall.IsLocalised`, and `LookAwayRule`'s `Tracking`);
  - the route and the tour's walk-off (`WalkedOff`, once);
  - WallTime's home after a pause (`TimeRule.PauseHome(TimeSpan.FromSeconds(ResumedAfterS))`);
  - the main AR screen's hint (`Hint`; row `app.screens.main-ar-screen.hint-when-the-wall-is-out-of-view`).

  The tour's look runs `LookAwayRule.Step` with App policy's Comfort (`app.policy.comfort`: the grace 1 s, the tilt 45 degrees).
- **On tap** (`global.on-tap`, 2.7 (was `app.screens.on-tap`, 1.3): rows `global.on-tap.recipe`, `.compose` and its 14 part rows (`.compose.body` … `.compose.idle`, with `.compose.tint` and `.compose.lift`), `.hinge-and-line-widths` (passive), `.line-at-most`, `.buttons`, `.media`, `.found` (itemList), `.coming-soon-on-the-wall`, `.close-label`, `.saved-label`, `.its-categories`; a place's `places.a-poi.marker-look.on-tap-marker`):
  - at boot Wall registers the media slot, `registry.Register(OnTapRule.MediaSlot(() => app.onTap, registry, run))`; the other actions are their domains';
  - on a tap (the one tap rule, question 5) the host lists the places shown now as `TapCandidate`s and calls `OnTapRule.Hit`, then `Outcome(hit, answered, tourPlaying, lookOpen)`; Open selects the place through `SelectionEventBus`;
  - the view draws the look `LookId(place's, level's, app default)` with `Buttons(place, app.onTap, registry)` (one row, at most 5; `Hidden` and `Problems` to DevLog), the media slot's chooser from `TapButton.Media`, and the search's docked card with `Found(...)`; each `OnTapPlace` carries the facts the actions' offers read (its card's media, walkable);
  - the float's parts: `OnTapComposeRule.PlanFor(app.onTap, style, mode, place's tap_marker, new TapEnv(safe-area width in pt, roles told apart), place's tap, level's tap)` (§8, §8.2); its Editor ⚠ lines are the plan's `Warnings`, its greyed entries `OptionWhy`;
  - the float: `FloatPlacementOf(plan[Facing], lifted)`; its spot `OnTapSpotRule.Solve(marker, size × Scale(zoom), look's place, look's gap, --ts-space-2, ReachPx(line_cm, px per cm), obstacles, SpotBand.Of(...), previous side, camera projection)`, null = the docked card; Facing the phone: `Facing(...)`;
  - the line: `OnTapRouteRule.Points(...)` for `plan[Line]`, `plan[Route]` and `LineEntrance(plan[Line], the look's gate form)`; the float arrives by `EntranceOf(plan[Entrance], form)` on the Design System kit's presets (`EnterExitPresetRule`), its buttons pop with their stagger;
  - the Editor's ⚠ on the three lists: `OnTapRule.Problems(app.onTap, registry)`; the rows are `ItemListField`s.

- **Wall Life** (`places.the-wall.on-the-wall`, 3.1.5: `its-media-here`, `budget`, `everything-on-this-wall`; `places.a-poi.on-the-wall`, 3.3.5: `each-use`, `its-cue-time-and-date`, `points-at-the-content`; `library.media-looks.looks-by-kind`, 5.2; `app.policy.what-plays-at-once`, 1.5):
  - at load, the looks are `WallLifeLookRule.Facts(look)` (M2's `EffectLookFacts`); the build runs `WallLifeLookRule.Problems(looks)` beside M2's `EffectBudgetRule.Problems(looks, uses, wall.budget)`; the Editor's migration is `DropUnreachableCalm`;
  - each frame the host builds one `LifeUse` per use with `WallLifeLookRule.LifeUseOf(use, look, EffectGateRule.Gate(look, profile.Motion, reduced), place, placeStart, pathCm, spanCm)`, sets `InView`, `WhenFits` and `TimeWait`, and calls `WallLifeDirector.Step(state, uses, ctx, random)`; a tour step's On the wall calls `Fire`. The policy's `loops` and its `tour` "dim" fill `LifeContext`;
  - every template plays its `LifeUseState` (`Env`, `Run`, `T`, `Still`); no player reads a look's values itself (M2's `EffectResolver.Resolve` gives them).
- **The 22 m fixture:** once the museum's measurements are in, the Panorama's `faces[]` become one chain (`joins`, `turn_deg`); `WallFaceRuleTests.TheU_*` is the shape it takes, and every rule here reads it unchanged.

## 4 · Decided while porting (the builder's, to confirm)

1. **One developed x.** Every position stays on the wall's developed x (cm × `cm_per_unit`), y down from the top. A face maps its stretch to its own plane: cm on the face from its top-left corner, metres in its chain's frame with Unity's axes and yaw (+90 turns +x to -z, so the U's inside corners are +90 and every face's front looks into the U).
2. **A gap is nothing.** A developed x no face shows (the dev wall's unprinted panel) is on no face; one no section covers is in no section. A face and a band hold their right end when a gap follows.
3. **The data's floats.** Positions are floats (JsonUtility); an edge holds what lies within 0.001 of it, so a print's 1707.7f + 360 still holds 2067.7.
4. **The AR session's states and timers.** Lost is the device's loss of tracking; its content fades after 1 s (_4.3 F1); the device tracking again is Relocalising (shown, not steady: a wall step waits) until the next lock; the background always resumes into Relocalising; lost, relocalising and the background count as gone, and 120 s gone is one walk-off (_4.5.1 §4.3), the long background's included even when the step back finds the wall. Limited shows and stays steady, with the hint Move slowly.
5. **Particles cross their span**, the use's box, else its section, not the whole wall: the Lab's birds would take 80 s across the 23.9 m panel.
6. **The Wall Life knobs** are declared once (key, word, type, range, the templates that read them). `speed_cm_s` starts at 0.5 and `size_cm` at 1 (the Lab's ranges excluded its own ships, carriage, walkers and lanterns); `flicker` and `flicker_hz` are declared; the ranges the Lab lacked are PROPOSED (PORT_MAP §11).
7. **A knob list is a `ScopeCell` list** (M2 decision 7: "as the cells do"); a form's changes too.
8. **A moment's parts together** (`LIFE.show`) are the Stories domain's moments; the director here plays a fired moment in the showcase slot, one at a time, as the Lab did before round P10.8.
9. **What a coming-soon place offers on tap:** no buttons, and its tag opens its card's Coming soon state (the Lab).
10. **Editor messages name things:** every `Problems` line is English and names the face, zone, place or look ("Torre de Belém: lies in no section", "Ships at the quay: its Calm values never play (Calm stills every loop): its Calm form is still").

## 5 · Open questions, each with a recommendation

1. **The faces' record.** The Panorama kit nests each face's frame (`frame.panel_x0_cm`) and marks `on_the_u` unknown. The options are:
   - (a) the kit's flat `WallFace {id, name, x0_cm, w_cm, h_cm, section, joins, turn_deg, map}`, the nested frame kept as the kit's documentation, and `joins` / `turn_deg` written once the museum measures the U;
   - (b) keep the nested frame in wall.json.

   **Recommended: (a).** One flat record per face reads through JsonUtility, and the U is two fields.
2. **One shape for zones and regions.** zone.schema.json writes a zone's knots as pairs (`[[x, y]]`), which JsonUtility cannot read; place regions use `{x, y}` objects. The options are:
   - (a) one `WallShape` for both, the Panorama's three zone files rewritten (`{x, y}`) and zone.schema.json regenerated from `ZoneData`;
   - (b) a second zone shape with a custom reader.

   **Recommended: (a).**
3. **A section's band.** The Lab and the index row (`places.a-zone.a-section`: "Its right edge") store only the right edge. The Panorama's print zones leave gaps. The options are:
   - (a) a section's band is its own rect (both edges); a cut lays bands edge to edge; the row edits "Its edges", and moving a shared edge moves both sections in one Undo step;
   - (b) the right edge only, and the dev wall's gaps become sections of their own.

   **Recommended: (a).** It reads the Panorama's files as they are and keeps the Lab's cut.
4. **When is the wall lost.** Today `ImmersalWallTracker` calls it lost after 10 failed localisations in a row. The Lab says a visitor turning to read the real label is not lost. The options are:
   - (a) the device's tracking decides Lost; the tracker's failures only keep Relocalising waiting; the failure count retires;
   - (b) keep the 10 failures as Lost.

   **Recommended: (a).** AR Foundation keeps the wall's pose while the camera looks away; spike 1 confirms it at the museum.
5. **One tap rule.** The Lab's wall tap is "a move under 10 px"; the card's is `CardTapRule.IsTap` (2 % of the screen height, 0.35 s), in Card (L8), which Wall (L4) cannot read. The options are:
   - (a) move `IsTap` and its two constants down to `Wall/Runtime/Rules/` as `TapRule`, the card calling it;
   - (b) a second tap rule in Wall.

   **Recommended: (a)**, with Unity's measured values (one pattern for every tap).
6. **What a tap on a place opens.** Today a marker tap opens the card at once (`PoiCardHost` on `OnMarkerSelected`). The Lab decided the place's On-tap look first, the card from Story or the tag. The options are:
   - (a) a tap selects the place and shows its On-tap look; the card opens from `TagAction` "card" (the LivingRoom's card PlayMode tests then open through Story, changed on purpose);
   - (b) keep the direct card on walls whose On-tap look is none.

   **Recommended: (a).** It is the decided flow, and (b) would keep two.
7. **Where App policy's records live.** `EffectPolicy` (1.5) and `OnTapSettings` (1.3) are the App tab's (`app/` files), read by Wall's rules. **Recommended:** the records in `Wall/Runtime/Data` (the Data assembly), the files in `app/`, as the lowest owner that reads them.
8. **Where look-away lives.** The Lab's `LookAwayRule` is the tour's (Guide), but the AR session feeds it and the route reads its Lost. **Recommended:** `Wall/Runtime/Rules/Session/`, beside `ArSessionRule`; Guide and Routes read it.
9. **The panel's height.** Measured about 113.6 cm (8 tiles of about 14.2 cm); the prints, the rectification and wall.json use 114. **Recommended:** keep `plane.h` 114 until the museum's measurements (M3's 22 m fixture), then update the plane and the faces together.
10. **The Panorama's Paço data.** Its `on_wall` writes the ships' cue as `tour_step`, its layers' When as `"years:..1755"` and `points` as a flag where the schema has a list. **Recommended:** at M1's import, `tour_step` → `step` (M2 decision 10's ten cues), the When → `[{axis: "years", to: "1755"}]` (a TimeTag list), and `points` a bool in the regenerated EffectUse schema.
11. **The values to check on a device.** The tiled copy's 2 px bleed and per-section tiles, a phone tier's cap, the session's Limited (shown and steady) and the Lost fade's 1 s. **Recommended:** keep them as written and measure them at Thursday's device session (the performance spike and the printed sections).

## 6 · What was checked, and what only Unity can check

**Checked here, outside Unity**, the same way as the WallTime and Services kits (no .NET SDK on this PC):
- `_compile_check/build_and_run.sh`: Unity 6's bundled .NET 6 runtime runs its bundled Roslyn `csc.dll`, first on the M2 and WallTime kits' `Runtime/` (one library, cached in the scratch folder), then on this kit's `Runtime/` + `Tests/` + the 40-line reflection runner;
- C# 9, against the plain .NET 6 assemblies (no UnityEngine), and Unity's own `nunit.framework.dll` from the project's `Library/PackageCache` (read only);
- output in the session's scratch folder, never in a kit or the project.

Results:
- **0 errors, 0 warnings** (`-warn:4`);
- **101 of 101 tests passed** (2026-12-01, after §8's composer and device tier); 97 remain after the device tier's 4 moved to the M2 Services kit (2026-12-02);
- **112 of 112 tests passed** (2026-12-03, M3·0, §8.2: On tap after the Lab's L3b-L3e);
- **156 mutations** (on 2026-11-30, before §7; §7 has the On tap update's) (G geometry, U units, F faces, S sections, Z zones, C the copy, A the session, L look-away, T On tap, W the looks, R the triggers, D the director), **each turning at least one test red, and every one of the 67 tests red under at least one** (`_compile_check/mutate.py` copies the kit to a scratch folder and applies them one at a time; nothing touches the kit). Three mutations were silent on the first run and were fixed: G5 and G13 (a test now checks every arc stays inside its corners; G13 now breaks the even-odd toggle, since a reversed comparison is the same test on a convex shape) and Z6 (it no longer compiles to a scope error). A13 was added so the tracker-failure test turns red. Among them the Lab tests' `MUTATE` twins:
  - the names ignore the cards first (test13e, S2);
  - the grace ignored (test12o, L1);
  - corner smoothing in units (test11w [regress], G12);
  - the director ignores the policy, and Calm shows the repeating rows (test11w [life], D1, D14);
  - a step's moment never fires (test12q, D8);
  - the spotlight pauses nothing outside (test12r, D11);
  - the empty wall closes nothing (test11w [tap], T8), and the break at any medium (test12b [ontap], T13);
  - M2 decision 11's unreachable Calm values left unnamed (W5).

Run the check again with `bash _compile_check/build_and_run.sh <scratch folder>` (Git Bash). Run the mutations with
`python _compile_check/mutate.py <kit folder> <scratch folder> [ids...]` (156 mutations, about 35 minutes, one compile at a time; the
ids, such as `D1 S2`, run only those; `--check` only checks that each applies once).

**Only Unity can check these:**
- **JsonUtility on the records:** `List<WallKnot>` and the nested `WallShape` inside `ZoneData` and POIData; `List<TimeTag>` inside `EffectUse`; `List<ScopeCell>` as a look's knobs; `List<float>` as a use's box; the initialisers kept for missing keys (`cm_per_unit` 1, `kind` "section", `loops` 3, the On-tap order).
- **Unity's API profile:** the compile used .NET 6's libraries; everything used (LINQ, tuples, local functions, `Math.Floor`) is in Unity's .NET Standard 2.1 profile, but only Unity's compile proves it.
- **The Test Runner** finding the fixtures through the existing asmref, and the names it shows.
- **The device:** the session's states against AR Foundation's real tracking states and Immersal's relocalisation after a pause; the tiles' seams under bilinear filtering and mipmaps; the U's frames against the museum's measured corners.
- **The guards:** `RulePurityTests` and `DataInertTests` do not exist yet. By reading: every rule and record is plain C# with no engine type; the Data records name only `System`, Services (`ScopeCell`) and the Data assembly's `TimeTag`.

## Decided by the Architect (2026-12-01, the developer away; to confirm)
Questions 1-11 are taken as recommended:
- **Faces:** a flat `WallFace` record with `joins` and `turn_deg`, written once the museum measures the U.
- **Shapes:** one `WallShape` with `{x, y}` knots. `zone.schema` is regenerated to match.
- **Sections:** each section is its own rect with both edges, and the Editor row edits both edges.
- **Lost tracking:** the device's tracking decides when the wall is lost, and `ImmersalWallTracker`'s count of 10 is retired.
- **Taps:** `CardTapRule.IsTap` moves down into Wall. A tap opens the On-tap look first, then the card from Story or the tag. The LivingRoom card tests change on purpose, and the change is named in M3's report.
- **Where the code goes:** `EffectPolicy` and `OnTapSettings` go in `Wall/Runtime/Data` (their files in `app/`). `LookAwayRule` goes in `Wall/Rules/Session`.
- **The panel's height stays 114 cm** until the museum measures it.
- **The Paço import:** the Panorama's import changes `tour_step` to `step`, writes When as a TimeTag list, and makes `points` a bool.
- **Device values:** the bleed, the tier caps, Limited and the 1 s fade are checked on the tablet. They are added to the Thursday checklist.
- The builder's own decisions 1-9 are accepted.

## 7 · On tap on the action registry (2026-12-01, the Lab's round M2)

The Lab changed On tap (`src/world/on-tap.js`, the developer's review of 2026-12-01); the kit follows it and builds on the M2.0 Design
System kit (`_6.13`).

- **What changed:**
  - `OnTapSettings` (Data): three `ItemRef` lists, `buttons` (Story · Guide · Save · Media), `media` (Then & now · Gallery · 3D · 360) and `found` (Story · Save · Take me there), `line_cm` (60); its `placement` and `line` became the composer's Facing and Line parts in round L2b (§8). The four "auto"/"off" media switches and `order` are gone: an item's On/Off and the list's order replace them.
  - `OnTapRule`: no hard-coded Story, Tour, Ask or Save, no field per medium. `Buttons`, `Media` and `Found` resolve the lists through `ItemListRule` over the registry; the media slot is the one key On tap owns (`MediaSlotKey`, registered by `MediaSlot`). `RowMax` is 5 (one row, never wrapping: `BreakAt` retired). New: `Problems`, `FloatPlacementOf`, `LineEntrance` (`LineDef` / `LineOf` retired in §8).
  - `OnTapPlace`: `Facts` (the strings the actions' offers read) replace `HasThenNow`, `HasGallery`, `HasModel`, `HasPano`. `TapButton`: `Stays`, `Slot` and the chooser's `Media` replace its `Media` flag. New `OnTapRow`.
  - `OnTapSpotRule` (new): the free-spot solver, 8 sides, 12 px slides, the most free wall within reach less a quarter of the line, +40 for the side shown before; clear of the place's box, the other markers and models and the UI bands; no spot = docked. Its records: `SpotPoint`, `ScreenPoint`, `SpotBox`, `SpotBand`, `TapSpot`, `TapTagPlace`.
- **Checked against the Lab itself:** `_compile_check/export_lab_spot.js` runs the Lab's own `tapSpotSolve` (with `tapNear`, `TAP_SIDES`, `lbHit`) on 18 scenes and writes `Tests/EditMode/LabSpotExpected.cs`; `WallOnTapSpotRuleTests` matches each side, box, line and score (or docked).
- **Decided while porting (the builder's, to confirm):**
  1. **The media slot is On tap's own action**, offered when the place offers a medium of the Media list; one medium shows its own button, several show Media with the chooser. An author's "media" item inside the Media list is never one of its own media.
  2. **The search's row has the row's cap** (5, a warning past it); the Lab did not cap it.
  3. **`OnTapSettings` never shipped** (it was this kit's only): no migration. `the-base-button-order-the-auto-rule` is replaced by the three itemList rows in the index.
  4. **The Line reads the app's cells only** (no wall override, as the Lab).
  5. **A tie keeps the first side** in the solver's order (right, left, above, below, the corners).
  6. **The solver's numbers are code constants** (`SlideStep` 12, `DistanceStep` 6, `FreeCap` 60, `LineWeight` 0.25, `StickyBonus` 40), fixed rules with no Editor row; Line at most (`line_cm`) is the author's.
- **Open questions, each with a recommendation:**
  12. **The solver's frame in Unity.** The Lab solves in the flat frame's px (the wall seen from the front at this pan and zoom). The options are:
      - (a) the same frame: the wall plane in px at the phone's current px per cm, the Lab's px constants kept; the projection callback is `Camera.WorldToScreenPoint` of the plane point; the UI bands enter as their screen rects projected back on the plane;
      - (b) wall cm, every constant converted.

      **Recommended: (a).** The tests and the Lab's tuning hold as they are; only the host converts.
  13. **One Pop for the buttons.** The Lab's buttons pop from 0.6; the Design System kit's shared Pop starts at 0.92 (its question 4). **Recommended:** the shared Pop, printed in the L1 round.
  14. **The Editor's ⚠ for an unknown action in a shipped list.** **Recommended:** the validator's warning (names the list and the item), never a build block, as every item-list problem.
- **Counts:** 81 NUnit tests in 11 fixtures (On tap: 12 in `WallOnTapRuleTests`, 7 in `WallOnTapSpotRuleTests`; the other 62 unchanged). Mutations: `_compile_check/mutate.py` now holds **181** (T On tap 26, P the spot 16, the other 139 unchanged). The 42 T and P mutations ran on the new code: **each turns at least one test red, and every new On tap test is red under at least one** (P1 is test15j's MUTATE world, T11 its MUTATE row). P6 (the free wall's 60 px cap) was dropped as equivalent: the place's own box always bounds the free wall far below it; P15 gained the scene `only_a_corner_free`. The other 139 were not re-run: the code they mutate is unchanged since §6's run.

## 8 · On tap's composer (2026-12-01, the Lab's round L2b)

*Brought to the Lab after L3b-L3e in §8.2 (2026-12-03): where §8 and §8.2 differ (14 parts, 12 recipes, no fallback, `TapEnv`'s roles, the index ids), §8.2 holds.*

The Lab made On tap a composer (`src/world/on-tap-compose.js`; R3 On tap; the developer: "the R3 defaults, every good option composable").
The float a tap opens is built from 12 parts, each picked from its own registry, and a Recipe sets every part in one pick. This is the
contract M3 implements. PORT_MAP §12 maps every Lab name.

- **What it holds:**
  - `OnTapComposeRule` (`Rules/OnTap/`): the 12 registries (51 options, each with its Unity path, cost, needs and fallback), the 9 recipes, `Resolve`, `PlanFor` over the cells, `MarkerOf`, `EntranceOf`, `ArcLook`. Its constants: `OnTapDecl` (`TAP_DECL`: the hinge, line widths, ring, joint, idle caps).
  - `OnTapRouteRule`: the line from the ring to the joint (straight, an S-curve, two elbows round a model, the spring's coil, the x-ray runs).
  - `OnTapArcRule`: the buttons on an arc round the marker (radius 104, span `min(0.95π, 0.72·(n−1))`), its box and the model's box as the solver's obstacles.
  - `OnTapFacingRule`: the hinge past 30 degrees on the near edge, the lectern's lean.
  - `OnTapIdleRule`: Bob and Sway as effect looks of kind "idle", capped so every point moves at most 4 pt; Calm half, Reduced still; held while a finger is down and 1 s after.
  - `EffectGuardRule` (`Rules/WallLife/`): the frame guard (over 33 ms for 2 s: one step; 10 s under: back), round-robin over Wall Life, the marker effects and the idle.
  - Records `OnTapComposeRecords.cs` (`TapNeed`, `TapPartDef`, `TapPart`, `TapRecipe`, `TapComposeRegistry`, `TapEnv`, `TapComposeWarning`, `TapPlan`, `TapIdle`, `TapFacing`, `TapArc`, `EffectGuardState`).
  - Data: `OnTapSettings.recipe` (cells) and `compose` (`TapComposeCells {part, cells}`); `EffectPolicy.guard` (`EffectGuardPolicy`).
  - `LifeContext.LoopsTaken`: the director leaves a slot to an open float's idle.
- **Changed:** `OnTapSettings.placement` and `line`, `OnTapRule.LineDef`, `LineOf` and `TapLine` are retired. `FloatPlacementOf` reads the plan's Facing. `LineEntrance` reads the plan's Line: a Spring or a Pencil is shown at once, not drawn. `TapLineEntrance.Settle` is gone.
- **Where it goes:** as §1 (`Records/`, `Rules/OnTap/`, `Rules/WallLife/`, `Data/`, `Tests/EditMode/`); `_compile_check/export_lab_compose.js` stays here.
- **Using it in M3:**
  - **Each tap:** `var plan = OnTapComposeRule.PlanFor(app.onTap, style, mode, poi.tap_marker, new TapEnv(Screen.width / scale in pt))`. OnTapView builds the float from `plan[Body]`, `plan[Picture]`, `plan[Place]`, `plan[Look]`, `plan[Layers]` and `plan[Sub]`. Each Def's `UnityPath` names its piece.
  - **The marker:** `MarkerOf(plan, open, docked, hasModelOrRegion)` is what the marker shows while the float is open.
  - **The line:** OnTapLine takes `OnTapRouteRule.Points(marker, joint, plan[Line], plan[Route], modelBox, scale, RingRadius(plan[Marker], scale))`, with the widths `WidthPt` and `HaloWidthPt`. The x-ray is its `ZTest Greater` pass.
  - **Arc round the marker:** `OnTapArcRule.Layout(marker, Items(row, ringTurnOpen).Count, band.Y1)`. The solver takes `OnTapArcRule.Obstacles(obstacles, arc, modelBox)`.
  - **Facing the wall:** each frame `OnTapFacingRule.Of(yaw, plan[Facing], plan[Body])` gives the hinge about the pivot edge. `Lean` zeroes LeanToCameraRule's lean while hinged.
  - **The idle:** `OnTapIdleRule.Of(OnTapIdleRule.LookOf(plan[Idle], library), EffectGateRule.Gate(look facts, motion, reduced, EffectGuardRule.FormFor("idle", guard.Steps)).Form, half diagonal)`. While it `Loops`, the director's `LifeContext.LoopsTaken = 1`. Its hit area stays at rest, grown by `MaxMovePt`. `Held` pauses it.
  - **The frame guard:** EffectDirector calls `EffectGuardRule.Step(state, frameMs, Time.unscaledDeltaTime, app.effectPolicy.guard)` each frame. Every loop's gate takes `FormFor(kind, state.Steps)` as its floor. A change of `Steps` redraws.
  - **Services' two rows (the builder's, in `Assets/Framework/Services`):** add the effect kind "idle" and the motion kind "idle", with the exact rows in PORT_MAP §12. Until then `EffectGateRule.Gate` throws on an idle look, by design.
  - **POIData** gains `tap_marker` (string, "" = the wall's; `places.a-poi.marker-look.on-tap-marker`).
  - **The Editor:**
    - 2.7's Recipe row (`global.on-tap.recipe`) is a design cell (`RecipeDef`), and each Compose row is one (`ComposeDef(part)`: "recipe" or an option). An overridden row shows its dot: its key in `OverridesOf`.
    - The ⚠ lines are `PlanFor(...).Warnings`. An unknown cell is named by `ThemeCellRule.Problems`.
    - The passive row `global.on-tap.hinge-and-line-widths` reads `OnTapDecl`. 1.2.5's Frame guard edits `EffectPolicy.guard`.
- **Checked against the Lab itself:** `_compile_check/export_lab_compose.js` runs the Lab's whole `on-tap-compose.js` and its frame guard in a Node sandbox. It writes `Tests/EditMode/LabComposeExpected.cs`:
  - the registries and recipes as data;
  - an FNV-1a digest of all 10 752 resolutions of test15n [compose] (every Body × Buttons place × Line × Sub-buttons × Layers on the Plaque and the Balloon bunch at 390 and 844 pt) and the 18 warnings hit;
  - the named warnings;
  - 12 line scenes, 7 arcs and the guard's steps and floors.

  `WallOnTapComposeRuleTests`, `WallOnTapGeometryTests` and `WallEffectGuardTests` match them.
- **Decided while porting (the builder's, to confirm):**
  1. **The elbow ends at the joint.** When the joint lies within one elbow of the clearance column, the kit runs straight to the joint. The Lab's second elbow there ends 16 pt past it (PORT_MAP §12; Lab fix recommended).
  2. **Sway's cap is the exact chord** (`2·asin(4/(2·half))`). Every point moves at most 4 pt exactly; the Lab's cap can overshoot by up to 0.0003 pt.
  3. **The idle looks are the app library's data** (`OnTapIdleRule.Looks` is their seed). The rule reads the knobs and the Calm change, so the Editor's 1.3 Idle motions edits them like any look.
  4. **An unknown Compose cell is named by the resolver** (`OverridesOf` passes it on), as the Lab does.
  5. **The entrance under Calm plays.** Only the line stays still (the Lab's CSS).
- **Open questions, each with a recommendation:**
  15. **The screen width the needs read.** The Lab reads the phone frame's width in pt (390 portrait, 844 landscape). The options are:
      - (a) the safe area's width in points (`Screen.safeArea.width / (Screen.dpi / 160)` or UI Toolkit's panel width), re-resolved when the phone turns;
      - (b) the raw pixel width.

      **Recommended: (a).** Constellation's 600 pt is a layout width.
  16. **The x-ray dashes.** **Recommended:** Unity's depth pass, as the Def says. `Xray` stays for a flat preview only (PORT_MAP §12).
- **Counts (with §8.1):**
  - **101 NUnit tests in 15 fixtures, all passing** (2026-12-01; 0 errors, 0 warnings):
    - new: 7 in `WallOnTapComposeRuleTests`, 6 in `WallOnTapGeometryTests`, 4 in `WallEffectGuardTests` and 4 in `WallDeviceTierRuleTests` (§8.1; moved to the M2 Services kit on 2026-12-02 as `ServicesDeviceTierRuleTests`);
    - `WallOnTapRuleTests` has 11 (`TheLine_*` retired, the entrance test rewritten), and `WallLifeDirectorTests.LoopCap_*` gained the idle's slot.
  - **Mutations:** `_compile_check/mutate.py` held **244**, now **231** after the device tier's V1-V13 moved to the M2 Services kit as DT1-DT14 (2026-12-02) (K the composer 17, O the route 11, Q the arc 6, H the hinge 4, I the idle 5, E the guard 6, D25 the idle's slot, V the device tier 13; T21-T24 rewritten). The 67 new and rewritten ones ran on the new code (2026-12-01): **each turns at least one test red, and every new or rewritten test is red under at least one** (K1 is test15n's MUTATE: Line None loses its need). Two would have been silent, so a scene was added for each: O1 (an elbow at scale 1.25) and Q2 (Ring turn with 6 kinds). I4 gained a 6 pt look, and V6 a policy of 2 loops on Mid. The other 177 were not re-run: the code they mutate is unchanged.

### 8.1 · Effects adapt to the phone (the developer's decision, 2026-12-01)

**Moved (2026-12-02):** the device tier is Services' (_6.0 §2: one scale for media, packs and effects). `DeviceTierRule`, its records (`DeviceTier`, `ThermalWarning`, `IThermalState`, `DeviceHint`, `DeviceTierState`) and `DeviceTierPolicy` / `DeviceTierDef` now live in the M2 Services kit (`_6.8_M2_Services_Kit/Runtime/Rules/Device/`, `Runtime/Records/DeviceTierRecords.cs`, `ServicesDeviceTierRuleTests`, mutations DT1-DT14; its README part 5). `EffectPolicy.tiers` here keeps its field, typed by Services. The rule no longer runs the frame guard: the EffectDirector runs `EffectGuardRule.Step` first, then `DeviceTierRule.Step(state, frameMs, dt, thermal, guard.Steps, tiers)`, and every gate's floor is `DeviceTierRule.Floor(state, EffectGuardRule.FormFor(kind, guard.Steps), thermal, tiers)`; `LoopsCap` and `ShowcaseStill` are unchanged. The decisions below stand (question 17 too).


Effects adapt to the phone at run time; there is no per-device developer setting. `DeviceTierRule` (`Rules/WallLife/`, beside
`EffectGuardRule`; records `DeviceTierRecords.cs`; data `EffectPolicy.tiers` → `DeviceTierPolicy`, `DeviceTierDef`) has no Lab source
(PORT_MAP §12.1).

- **At launch:** `DeviceTierRule.Start(new DeviceHint(SystemInfo.systemMemorySize, gpu class), app.effectPolicy.tiers)` gives the hint's tier.
- **After the warm-up:** `warmup_s` (3 s) of frame times (`FrameTimingManager`'s CPU and GPU work time, not the vsync interval) go to `AfterWarmup(hint, frameMs, policy)`. The median picks the tier, and the measure wins over the hint.
- **Each frame:** EffectDirector calls `state = DeviceTierRule.Step(state, frameMs, Time.unscaledDeltaTime, DeviceTierRule.Warning(thermalPort), app.effectPolicy.tiers, app.effectPolicy.guard)`. This replaces calling `EffectGuardRule.Step` itself. Then:
  - `LifeContext.Loops = LoopsCap(state, app.effectPolicy.loops, tiers)`;
  - a showcase use's `Still |= ShowcaseStill(use.Showcase, state.Tier, tiers)`;
  - every gate's floor is `Floor(kind, state, thermal, tiers)`.
- **The thermal port:** `IThermalState`, an Adaptive Performance provider on Samsung, null elsewhere.
- **The defaults** are a record, edited in 1.2.5 beside the Frame guard; the Thursday device sessions tune them. They are: the warm-up 3 s and 30 frames; Low over 25 ms, High under 12 ms; the hint 3072 / 6144 MB or a "low" GPU class; the headroom under 20 ms for 30 s; the tiers Low 1 loop / no showcase / Calm, Mid 3 / yes / Full, High 5 / yes / Full.
- **Decided while porting (the builder's, to confirm):**
  1. **The tier's loops cap the policy's own.** `LoopsCap` is `min(policy loops, tier loops)`, and High's headroom adds 1 per 30 s up to the tier's 5. So High starts at the policy's 3, not at 5: the gain is earned.
  2. **What drops the gain.** Over budget (any guard step) or a thermal warning drops the gain to 0 and restarts the count. A frame at 20 ms or more restarts the count only.
  3. **"No showcase" on Low** shows a showcase use still (its end at once, through the director's existing Still), never hidden.
  4. **Imminent counts as a warning**, as well as Throttling.
  5. **The thermal drop follows the guard's ladder:** Full → Calm → Still.
- **Open question, with a recommendation:**
  17. **The GPU class.** SystemInfo has no class. **Recommended:** the host maps `SystemInfo.graphicsDeviceName` through a small table in the Editor-tunable record later, "" (unknown) until then. The measure decides anyway.

### 8.2 · On tap after the Lab's L3b-L3e (M3·0, 2026-12-03)

The kit's On tap now equals the committed Lab at `be2ae5b` (rounds L3b, L3c, L3d, L3e), so M3d-M3g place it unchanged. Since the last export (`52186c8`, Lab `dddf3d6`), K2-K4 only moved the device tier to `_6.8` and put the build on response files; this pass is the rest. PORT_MAP §12 maps every Lab name (§12.0 closed into it).

- **The composer (`OnTapComposeRule`, `Records/OnTapComposeRecords.cs`):**
  - `Order` 14, Body first: body, layers, tint, picture, place, look, line, route, marker, sub, lift, facing, entrance, idle. New parts `Tint` (Body colour, 6 options) and `Lift` (3). Body gains Sheet with tiles and Card only; Picture gains Picture piece. **63 options.**
  - Needs sit on the dependent option. Body has none: it never yields. `TapPartDef.Body(…, uses, unused)`: None draws place, look, marker, sub; Sheet and Card only draw nothing (`Unused`: the Editor's words). New needs `TapNeed.AnyOf`, `TapNeed.EnvEq("roles", true, …)`; `TapNeed.Yields` (the width).
  - **No fallback chain** (`TapPartDef.Fallback` deleted). `Resolve`: a pick that works is kept; else the recipe's if it works, else the first that works, named `"<Option> (<why>): using <Got>"`. A part the body does not draw, or with no working option, is in `TapPlan.Unused`.
  - `OptionWhy(part, key, plan, env)`: the greyed entry's reason (the width ignored). `Cascade(recipe, over, env)` → `TapCascade {Over, Changes}`: only a Body or Recipe pick moves other cells.
  - **12 recipes** (+ Minimal, Sheet with tiles, Card only), each with its `Focus`. Every marker `show`; Balloon's picture `piece`; Fan-out = card, fan, bleed, string, inline, layered ("Fan-out (Floating panels)"); "Panel + ring (Radial)". `StyleRecipe`: **Premium `fan`**, Playful `balloon`.
  - `TapEnv(widthPt, roles)`: `roles` = the look tells Story's and Guide's colours apart (null: unknown, passes). `RecipeOf` / `PlanFor` take the place's and the level's recipe (place over level over the app's cell).
  - `OnTapDecl`: `LiftCm` 10, `LiftMaxCm` 12, `LandPt` 330 (`Landscape(bandH)`), `LayerK`, `Scrim`, `Ramp`, `Bunch` (records `TapLayerK`, `TapScrimDecl`, `TapRampDecl`, `TapBunchDecl` in `Records/OnTapPieceRecords.cs`).
- **New pure rules (`Rules/OnTap/`; records in `Records/OnTapPieceRecords.cs`):**
  - `OnTapBunchRule.Layout(coreW, coreH, balloon, land, bigText, buttons, picture, kinds)` → `TapBunchLayout` (the bunch's box, the core, every item's corner, the hub, the buttons that give way); `Tie`, `TieDistance`, `TieAt`.
  - `OnTapScrimRule`: `KindOf(mode)`, `Tone(samples, kind)`, `Alpha(samples, tint, inks)` → `TapScrim {Alpha, Ground, WorstRatio, Met}`, `Stops(y0, extent, alpha)`, `Texture(stops, extent, 64)`, `Contrast`.
  - `OnTapDepthRule.Of(lift, facing, yaw, leanK, leanMaxDeg, pxPerCm, fits)` → `TapDepth` (z per piece, the joint's z, the lean, the refits).
  - `OnTapPictureRule.Crop(placeBox, frameW, frameH, planeW, planeH)` → `TapCrop` (TsMaskedImage's uv rect).
  - `OnTapSpotRule.Clamp(box, band, flat, seen, project, unproject)` → `TapClamp`; `KeptOffset`, `TakeSolved` (`KeepNearPx` 8), `SlideAt` (ease-out cubic), `TurnRoomPt` 12.
  - `OnTapRowRule.Fit(rowW, tightW, clientW)` → `TapRowFit` (normal, tight, wrap); `ClearPicturePt` (never under `min_clear_pt` 40); `FitScale` 0.92.
  - `OnTapExitRule`: `Share` 0.3, `Scale` 0.7, `AtOnce(action, reduce, hasFloat, ms)`, `Toward(markerOffset)`.
- **Checked against the Lab itself** (`node _compile_check/export_lab_compose.js <git archive HEAD's lab_src/src> <kit> be2ae5b`; header: on-tap-compose.js sha1 `e7cedae0cb63`):
  - the digest: **2 903 040 resolutions** (every Body × Layers × Picture × Place × Line × Sub × Lift on the 12 recipes, at 390 and 844 pt, the roles told apart or not), FNV-1a **2473368849**, 37 warning texts, the unused parts counted;
  - 24 named scenes; the greyed options on 7 plans × 63; **253 cascades** (every Body on every recipe, both roles, + 13 picked);
  - **27 bunches** (1-5 buttons × portrait, landscape, XL; panels; the picture balloon; 6 blooms) on a fake page through the Lab's own `tcpBunchFit`; 8 tie points;
  - **7 ramps** on planted pixels (dark, light, checker × the two Modes, + Fan-out landscape) through `tcpScrimFit`: its samples, the tone, the alpha, the worst ground, the stops;
  - 14 depths (`tapDepth`), 9 crops, 13 clamps (front, turned, behind the phone), 8 rows (`tcpFit`), 4 exits and `tcpOut`'s 0.3 / 0.7.
- **What the Unity builder writes (M3d-M3g):**
  - OnTapView: each Def's `UnityPath`; a part in `Unused` is not drawn.
  - The Editor (2.7): Compose popups grey an option with `OptionWhy` (`GenericMenu.AddDisabledItem` + its reason). A Body or Recipe pick runs `Cascade` in one Undo group and names `Changes` in the drawer's note.
  - Data (M3d step 2): `POIData.tap` and `HierarchyLevelEntry.tap` (recipe keys, "" = the level's / the app's), read by `PlanFor`.
  - The importer: `OnTapScrimRule` per picture → `scrim_tint`, `scrim_paper`, `scrim_alpha` on the media record, and the 1 × 64 ramp from `Texture`. `Met` false: an importer warning.
  - A World Space UIDocument per piece at `TapDepth`'s z. The bunch view measures its items into `TapBunchItem`s and places them from `TapBunchLayout`.
  - MarkerView's selected state; ButtonView / IconButtonView / ChipView `:checked` (M2 kit).
- **Decided while porting (the builder's, to confirm):**
  1. **An unknown roles flag passes** (`TapEnv.Roles` null), as the Lab's absent value.
  2. **`Alpha` reports `Met`.** The Lab keeps Max silently; the importer names it.
  3. **The clamp takes the pose as delegates** (`seen`, `project`, `unproject`). From the front it is the Lab's `lbClamp`.
  4. **The depth takes the hinge** (`OnTapFacingRule.Of`) and the theme's lean. The host measures `fits(z)`.
  5. **The view measures the bunch's items** (the Lab reads offsets): `TapBunchItem` carries the item's box and its ball.
  6. **The 64 texels** are linear between the stops at each texel's centre (the Lab's CSS gradient).
- **Open questions, each with a recommendation:**
  18. **The exit's 170 ms.** The Lab reads `motionMs("exit")`. **Recommended:** Services' `MotionRule` "exit" kind (add it if absent: the builder's, beside "idle").
  19. **A lift that never fits.** After 4 refits the Lab keeps the last z (about 13 % of the lift) even off the band (Lab finding 1). **Recommended:** keep the Lab for the pilot; `TapDepth.Refits == 4` lets the host lie it flat if a print shows it.
- **Lab findings (none blocks):**
  1. `tapDepth` stops after 4 refits even when the float still leaves the band; the kit's `OnTapFacingRule` header says it then lies flat. Recommended Lab fix: z 0 when the 4th refit still fails.
  2. `tcpScrimFit` keeps Max when no alpha reaches 4.8:1 and says nothing. Recommended: name it in the Editor's readiness (the kit's `Met`).
  3. `tcpJoint` and `tcpFit`'s balloon hard-code the tie's 9 px; `TAP_DECL.bunch.tie_h` holds it. Recommended: read `tie_h`.
  4. `tapPictureCrop`'s two floors (`w * TAP_PIC_UNITS_PX`, `h * TAP_PIC_UNITS_PX`) are one: matching the frame's shape makes either imply the other. Harmless; the kit keeps both for the 1:1 port.
- **Counts:** **112 NUnit tests in 17 fixtures, all passing** (2026-12-03; 0 errors, 0 warnings; about 38 s, the digest about 15 s): compose 10 (the 7 old replaced), `WallOnTapBunchRuleTests` 3, `WallOnTapScrimRuleTests` 3, `WallOnTapPieceRulesTests` 6. **Mutations: 298** (K rewritten, 17 → 29; new B the bunch 16, J the ramp 12, M the depth 8, N the crop 4, V the kept spot 7, X the row and the exit 8). The 84 new and rewritten ones ran on the new code (2026-12-03, five batches of 5-6 min under the heavy lock, `--fixtures` the On-tap fixtures): **each turns at least one test red, and every new or rewritten test is red under at least one** (K1 is test15n's MUTATE: Line None loses its need; K29 puts the L2b balloon need back on Body and turns 7 red). One was silent at first: N2 dropped only the width's floor of 0.4 units a frame px, an equivalent mutation (either floor implies the other: cw ≥ bh · k ≥ frameW · 0.4 · 1.36); N2 now drops the floor itself (`UnitsPerPx` 0), and the crop scene `place 40 x 40, frame 600 x 400` was added. The other 214 were not re-run: the code they mutate is unchanged.
- **Runner:** `KIT_FIXTURES=A,B` runs only those fixtures; `mutate.py --fixtures=A,B` passes it, so a batch stays under 10 min.


## 9 · The AR session after the Lab's L3f-L3h (M3c, 2026-12-03)

*The kit is placed in Unity (commit 3b4c9eb) and Unity's copy is the live one: the kit follows the committed Lab `85466ee` and lists, per file, what M3c's builder adds there (PORT_MAP §13).*

- **What it holds:**
  - `ArStateRule`: the visitor's AR notices over `ArSessionRule`. The twelve notices as data with their trigger and exit (`Defs`); `Now` (the Lab's `arNow` order); `Report` (the device's state and the lock that plays Wall found); `Content` (shown, ghosted, hidden); `Hint` (words after their delay, a quiet mark, or none); `DeviceOf` (the session's state and ARSession's reason to the notices' device); `StartsAt`, `Start`, `FindingDone`; `FitZoom` (the flat wall's zoom).
  - `WallWelcomeRule`: what holds the wall's welcome back (`Waiting` names the first blocker), the wake's length.
  - Records `Records/ArStateRecords.cs` (the enums, `ArStateDef`, `ArStateMemory`, `ArStateInput`, `ArHint`, `ArStateRules`, `WelcomeFacts`).
- **The twelve notices:** Finding the wall, Wall found, Pointed away, Too dark, Moving fast, Too far, Too close, Lost the wall, Finding it again, A phone without AR, The camera off and No camera yet (L3g: Continue without camera, or refused; the flat wall, a quiet mark, Turn on the camera). PORT_MAP §13 maps every Lab function.
- **The session starts only at Allow:** `ArStateRule.StartsAt` is true for the camera's Allow and for a return from Settings with the camera allowed, and never on a phone without AR; Continue without camera, a refusal, and the panel again start nothing. The test reads the Lab's own call sites of `arStartSession` (two) so a new one is seen. Finding lasts until the tracker's lock on a device; `FindingDone` (1.8 s) is the Lab's stand-in for it, for the Editor and the dev wall.
- **Using it in M3c (WallArSessionHost):**
  - each frame: `ArSessionRule.Step` as in §3; `var dev = ArStateRule.DeviceOf(step.Next.State, reasonOf(ARSession.notTrackingReason), cameraUnavailable, planeFar)`; `memory = ArStateRule.Report(memory, dev, Time.unscaledTime)`; `notice = ArStateRule.Now(new ArStateInput { CameraScreen, CamAllowed, NoAr = ARSession.state is Unsupported, Close = StandingSpotRule's A step back, WallAway = LookAwayRule Away }, memory, Time.unscaledTime)`;
  - the notice drives: the hint (`Hint(notice, Time.unscaledTime - memory.SinceS, App's hints switch, first pages open)` into the record `main.hint`, ArStateHintView), the scan frame (`Def(notice).Visual`: ScanFrameView), the markers (`Content`), the flat wall (`IsFlat`: FlatWallView, `FitZoom` and `FlatZoomMax` as the zoom's range) and the unprompted manager (`HoldsUnprompted`);
  - at the camera's Allow (and back from Settings with it allowed): `memory = ArStateRule.Start(memory, trigger, camAllowed, noAr, now)`;
  - `ContentShown` and `WallSteady` of `ArSessionStep` still drive the tour and the placement; the markers read `Content`, which hides them for Too far too.
- **The wall's welcome:** the host calls `WallWelcomeRule.Ready(facts)` every 250 ms (the Lab) after the launch; once ready it begins, and when the doors would show it reads the visitor's Entry through the Services kit (`AppFlowRule.TakeEntry`, `WelcomeDoor`; never copied here). The door order is Routes'.
- **Decided while porting (the builder's, to confirm):**
  1. **A Limited state with no reason the notices tell apart is Moving fast** (its line, "a little slower", is the kit's MoveSlowly); **Too far needs both** too few features and the wall's plane past its reach.
  2. **The background reads Finding it again** (it is not seen; the step out of it is Relocalising).
  3. **The host reports each frame:** the same device state again does not restart the time in it.
  4. **The camera off outranks a phone without AR**, as the Lab.
- **Lab findings (none blocks):** PORT_MAP §13 lists five (a launch with the camera allowed skips Finding and Wall found in the Lab only; a return from Too far plays no Wall found; No camera yet before A phone without AR; the markers' two answers).
- **Compile check fixed (WallTime's data types):** the WallTime kit's records are `namespace TileStories.WallTime` in its own kit, but `TileStories.Data` in Unity. `WallLifeDocument.cs`, `LabWallFixture.cs` and `WallLifeDirectorTests.cs` now name them the Unity way, and `build_and_run.sh` stages the WallTime kit's five `Runtime/Data/*.cs` files in `TileStories.Data` (and its other files `using TileStories.Data`) before it compiles the dependencies, so the same slip fails here (stamp `dep.ns2`; delete `DepKits.dll` to rebuild).
- **Checked against the Lab itself:** `_compile_check/export_lab_ar.js <git archive HEAD's lab_src/src> <kit> 85466ee` writes `Tests/EditMode/LabArExpected.cs` from the Lab's own `ar-states.js` (whole, in a Node sandbox) and `wlReady`: the 12 rows and rules; `arNow` over 512 input sets; `arContent` at 4 times for each; `arHintHtml` over 384 cases (state × 8 times × hints × pages); `arStartSession` (its timer, the lock, none without AR) and its call sites; `arFitZoom` on 30 screens and walls; `wlReady` over 13 312 fact sets (a digest).
- **Unity files M3c changes** (the live copy; nothing here touched them):
  - add `Wall/Runtime/Records/ArStateRecords.cs` ← `Records/ArStateRecords.cs`;
  - add `Wall/Runtime/Rules/Session/ArStateRule.cs` and `WallWelcomeRule.cs` ← `Rules/Session/`;
  - add `Wall/Tests/EditMode/WallArStateRuleTests.cs` and `LabArExpected.cs` ← `Tests/EditMode/` (the tests read `TileStories.AppShell`'s `AppFlowRule`: the test assembly already sees it);
  - `Wall/Runtime/Rules/Session/ArSessionRule.cs`, `Records/SessionRecords.cs` and `LookAwayRule.cs`: **unchanged**;
  - already in Unity's copy, kit in step: `Runtime/Data/WallLifeDocument.cs` (no WallTime using), `Tests/EditMode/LabWallFixture.cs` (`TileStories.Data.TimeTag`), `Tests/EditMode/WallLifeDirectorTests.cs` (`using TileStories.Data`);
  - the builder writes: WallArSessionHost over ARSession, ArStateHintView, ScanFrameView, FlatWallView, WallWelcomeView (UI Toolkit and Timeline).
- **Counts:** NOT YET RUN: the compile and test run waited for the heavy lock (held by Unity M2bE3) and was cancelled at the budget. Expected 112 + 12 new tests in `WallArStateRuleTests`; the 35 new mutations (AS1-AS27, WW1-WW8) apply once (`mutate.py --check`: 333 mutations, 0 not applying once) but have not been run.

## 10 · The world container (WC-W0, 2026-12-06)

*Step W0 of plan `_6.15_Foundation_Review/plans/WC_world_container_plano.md` (approved by the developer, 2026-12-06): the records and pure rules of the "Wall panel" and the world's one set of tokens, ported from the Lab's V7f2 (`world/world.js`, `world/wall-panel.js`), with NUnit tests outside Unity. Nothing here has touched the Unity project, and W1 (placing it) waits for the builder.*

- **What it holds:**
  - records (`Records/WorldRecords.cs`): `WorldClassEntry` (turn mode and cap, cm, min and max in px or %, hide, line cm), the class table's defaults `WorldClasses` (panel, Azu + balloon, marker, label, line, patch: the Lab's `D.wall.world`), `WallPanelState` (side, the visitor's drag and pinch, `Moved`, `Home`), `WorldOccupant` (class + box + ladder step), the solver's `WorldSpotLook` and `WorldSpot`;
  - `WorldSpotRule`: the one free-side solver (from `OnTapSpotRule.Solve`, with the inset, one side only, the nearest fit to a kept box, and a candidate's own obstacles for Azu's feet);
  - `ScreenBandRule` (Services): the one free band: margin, notch insets, top rows, the bar or the landscape rail, the open controls low on the screen; plus "under a control" for points, boxes and a panel's middle;
  - `WorldSizeRule` (`Frac`, `Px`: cm to px by distance and field of view with the class's min and max; `DesignScale` over the 390 px design width);
  - `WallPanelTurnRule` (`yaw_capped` and the other modes), `PriorityLadder` (panel > Azu > markers > labels; lines and patches never move; the marker tie), `ScreenScale` (cm, m, px; reach; line width; distance).
- **What it is not:** `WallPanelView`, `WorldLineView`, the pinch and drag (`PinchRule`), `WorldLayer` (the per-frame pass), `ScreenNeighbours`, the `world.json` document and its migration: W2, W4, W5, W6, W8 (PORT_MAP §14 lists the Lab functions left to them). `wpPlace`'s composition (solve, fall back to the band's side, keep the line's stub in view, add the visitor's move and size) is W2's: it calls these rules.
- **Where it goes (PORT_MAP §14):** `Rules/World/*.cs` to `Wall/Runtime/Rules/World/`; `Records/WorldRecords.cs` to `Wall/Runtime/Records/`; **`ScreenBandRule.cs` to `Services/Runtime/Ui/Shared/`** (beside `SafeAreaHelper`; namespace `TileStories.Services`, so it carries its own `ScreenRect`, `ScreenInsets`, `ScreenBand`); tests to `Wall/Tests/EditMode/` (`WallWorldSpotRuleTests`, `WallScreenBandRuleTests`, `WallWorldSizeTurnRuleTests`, `WallWorldLadderScaleTests`, `LabWorldExpected`). No new asmdef. `RulePurityTests` should list `Rules/World/`.
- **Lab parity:** `_compile_check/export_lab_world.js <lab src> <kit>` runs the Lab's own functions in a Node sandbox and writes `Tests/EditMode/LabWorldExpected.cs` (from the committed working tree of 2026-12-06: the class table, 144 sizes, 86 turns, 18 screens, 38 spots, 36 scale cases, the 7 x 7 ladder). Re-run it when `world.js` or `wall-panel.js` change.
- **Decided while porting (the builder's, to confirm):**
  1. **`OnTapSpotRule` stays untouched until W1**: `WorldSpotRule` is a copy that W1 replaces it with (its `Clamp`, `KeptOffset`, `TakeSolved`, `SlideAt`, `Facing`, `Scale` move with it; `Scale` and `SpotBand.Of` are deleted). Two solvers exist in the kit for one round: the kit tests keep both honest.
  2. **`ScreenBand` replaces `SpotBand`** with the foot and the open controls, and `ScreenBandRule.Of` takes the rectangles (the host measures: UI Toolkit `worldBound`). The Lab's `.ts-sysdock--top` (the status dock) is a top row; Unity's notch is `insets`.
  3. **`SpotPlace` and `WorldSpot`** are new names for `TapTagPlace` and `TapSpot` (W1 removes the old ones).
  4. **The marker tie:** `WhoYields` is `lower_priority_only` (the plan's new default); `symmetric` stays `DisplacementTieBreakStrategy`'s until W5, so the kit does not invent it.
  5. **The size rule takes the camera's field of view** (`FovDeg` 64, the Lab's; the AR camera's own in Unity), and the panel's distance comes from `ScreenScale.DistanceM` in the Lab only: in AR it is the real distance.
- **Open questions, with recommendations:**
  1. **Does the 20 % floor hold on the tablet?** The size is a share of the screen's width, so a 834 px tablet panel is 167 px at the floor and 500 px at the ceiling, drawn at 390 px design width (scale 0.43 to 1.28). Recommended: keep (plan decision 8), measure at the 7 Dec session.
  2. **`ScreenBand` margins on the tablet:** the Lab's margin is `--ts-space-4` (16) on every format. Recommended: keep until a tablet print shows it tight.
- **Counts (WC-W0):** 6 rule types (`WorldSpotRule`, `ScreenBandRule`, `WorldSizeRule`, `WallPanelTurnRule`, `PriorityLadder`, `ScreenScale`), 11 record types in 1 file (+ 3 in `ScreenBandRule.cs`), 4 test fixtures with `LabWorldExpected`: 34 new tests (the kit: 159, all green outside Unity, 2026-12-06), 28 new mutations (WD1-WD28), each seen red (the run: 1 to 9 tests red each).
