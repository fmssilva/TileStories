# U-KIT-HELPERS-5 · plan (stage: plan, size M, read-only so far)

Base 9b4726acd, HEAD 144b804c8 (the round file commit). `ctx.py --round U-KIT-HELPERS-5 --verify`: fresh. `compile.py`: 0 errors in 25 projects (it warns: 17 stale csproj entries, Unity rewrites them). Unity MCP answers.
Read: context.md (L0, rules, L1 Wall/PoiEditor/TestKit, kit card); `_world-container.md` §20d/§20e/§20f/§20g; `_app-tab.md` Helpers rows (l.39, 64-65, 84-85); U-KIT-HELPERS study.md §H2/Q9 + study2.md H1/H13; the U-HELPERS-SHOW sheet (index.html, c1, b1, b2a, b2b, editor.jpg); mockup prints captures2/h1_dark.png, h13_light.png; code below.
Owners missing from the pack: none. Note: the working tree has other rounds' edits that are not committed (Card/…, PoiEditor/Tests/…). They are not mine, and I won't touch them.

## 0. What the prints really show (measured from the code, before any change)
- **a) Toward glow.** The glow is centred on the run by construction: `GlowCentre = ChevronAt`, and the run is laid out around `ChevronAt` (`RunAt`). Both are in the same element coordinates. The ellipse is 2×180 pt tall (`--ts-edge-glow-along`) and 2×64 pt deep (`--ts-cmp-edge-glow-toward`), the §20e size. On the print, the top half lies over the cream tiles, where gold at α .35 in 7 flat bands hardly shows. The bottom half lies over the mock's black, where it reads as a brown banded blob. So it *looks* centred below the run. The three real causes: (1) the print framing (f), (2) 7 flat `Painter2D` bands (banding), (3) the run itself is faint. Toward lights each chevron at `max(lit, --ts-cmp-helper-still .42)` × the stage alpha (`EdgeGuideRule.PlateAlpha`: Edge = .5). Step 1 checks this in numbers before any fix.
- **b) Wall frame.** `WallHighlightView` draws with the screen frame's stroke (3 pt) / under (1 pt) / glow width (7 pt), changed to metres by `PtPerM`. On the wall the 3 pt line has to be read against a busy blue-and-cream tile pattern, so it gets lost. The mockup (h13) shows a thicker metal corner.
- **c) Rays.** `CelebrateEffect.DrawRays`: 8 hard-edged wedges filled at one flat α (`--ts-cmp-celebrate-rays` .16), reach 0.8 × the panel. Over black, flat gold at .16 reads as brown.
- **e) 1.2.5 help line.** `DrawNodeFold` (PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs:315) puts every node's `Sub` on one clipped line (`NodeSubStyle`, `TextClipping.Clip`). This is the shell's fault, not 1.2.5's.
- **f) Framing.** `Close()` = `WorldStatesDemo.Look(widthM: 0.7)`, centred on the place. Face print_v2_a is 1.14 m tall. In portrait 390×844 a 0.7 m width shows about 1.5 m of height, so the wall cannot fill the screen, and the place sits low on the face.

## 1. Steps (each: exists / none found)
1. **Measure first** (exists: `Wall/Tests/PlayMode/HelpersWorldSceneTests.cs`). New case `Toward_GlowOnTheRun_AtTheCameraEdge` on Panorama. It checks: the glow centre is within 1 pt of the run's middle; the run's middle is within `keep` of the free-area edge (`WorldLayer.FreeArea`); each lit chevron's alpha × stage alpha is at least a floor; the gold-over-wall contrast is at least `EdgeIndicatorView.ContrastMin` (3) at the run, sampled from a print. If the run fails the floor, the owner is the stage alpha's floor for Toward (`EdgeGuideRule.PlateAlpha`, Wall/Runtime/Rules/World) or `--ts-cmp-helper-still`. I fix it at whichever the numbers name, and the report says which.
2. **Soft fill, one helper** (exists: `TsGlint.Blob`, a vertex-alpha ring mesh; `Services/Runtime/Ui/Components/Surfaces/TsGlint.cs:290`). I lift it into one shared kit helper next to it, `SoftFill` (Surfaces/, internal static: `Ellipse(mgc, centre, rx, ry, angle, colour, stops, Rect? hole)` and `Wedge(mgc, apex, dirA, dirB, reach, colour, from, to)`). TsGlint uses it, so nothing is duplicated. It is not a new kit part or kind, so kit.md doesn't change unless kit_catalog lists it. The `hole` clips against the 4 convex strips outside the rect, which keeps the Turn piece cut-out that `Inside()` does today.
3. **a) Glow** (exists: `EdgeIndicatorView.Ellipse`, `RimLight`). The Ellipse becomes one `SoftFill.Ellipse`: same centre (the run's middle, §20e), same size tokens, α from `PeakNow` at the centre to 0 at the rim on a smooth falloff. No bands, so the `Bands` const goes. Rim: the same falloff along the area's rim (stroke pieces with vertex alpha in place of 7 widths). Pulse with the run is unchanged (`Helpers.Move` glow). It stays under the screen UI: the glow layer stays in the WorldScreen root, and step 1 also checks the dock/bars draw over it. The peak value is left alone (choice Q1 stays his).
4. **b) Wall frame** (exists: `WallHighlightView`, `ShowFrameRule`). New wall-only tokens: `--ts-cmp-show-frame-wall-stroke` (rec. 5 pt), `-wall-under` (1.5 pt), `-wall-glow-width` (14 pt). They go into valores.md, then the theme asset and generated USS through the usual path, then theme_values. WallHighlightView reads them, and the screen `TsShowFrame` stays as it is. Editor 1.2.5 › Wall highlight's read-only line follows the tokens (PoiEditor/Editor, its help words).
5. **c) Rays** (exists: `CelebrateEffect.DrawRays`). Each ray becomes `SoftFill.Wedge`: it starts at the panel's rim, not the centre, with α `--ts-cmp-celebrate-rays` there and 0 at the tip. The geometry and the turn stay. That gives soft light shafts, not wedges.
6. **e) Help line** (exists: `DrawNodeFold` + `NodeSubStyle`). `NodeSubStyle` gets `wordWrap` and no clip. The fold line's height becomes max(title, `CalcHeight(sub, width)`), on the index model's own line, for every node (owner = shell). A probe gives the test the rect.
7. **f) Framing, test only** (exists: `HelpersShowPrintsSceneTests.Close`, `WorldStatesDemo.Look`). A fixture-local `Fill()`: width = the face height × the free area's aspect (≤ 0.7 m), centred on the face's vertical middle at the place's x. Toward, the frame and the goal all print with the wall under the whole camera area. Raw goes to `TestEvidence/rounds/U-KIT-HELPERS-5/raw`. No runtime or demo change: the wide-wall bar layout stays U-WC2-7.
8. **d)** No code. One line in the report for the Find/minimap client round.
9. **Reprint**: run HelpersShowPrintsSceneTests (Explicit) + HelpersPrintsSceneTests.Prints_BothWalls_FourLooks + the Editor grab. Then `tools/sheet.py`, the U-HELPERS-SHOW layout, into this folder: index.html + sheet.jpg. Fault blocks become "fixed" lines and the 5 open choices stay as they were. I review it beside h1/h13, fix, then write «ready for review» and wait for the reviewer. After that, one final run of the named fixtures.

## 2. Per part: dimensions
| Part | design (kit, token) | code | Editor | data | settings |
|---|---|---|---|---|---|
| Toward glow + run | EdgeIndicatorView, SoftFill; `--ts-edge-glow-along`, `--ts-cmp-edge-glow-toward/-peak`, `-rim-*`, `--ts-cmp-helper-still` | Services/Runtime/Ui/Components/Edge, Surfaces; maybe Wall/Runtime/Rules/World/EdgeGuideRule | 1.2.5 › Helpers (no change) | app/helpers.json (no change) | `motion.reduce`, `wall.pointers` (no change) |
| Wall frame | WallHighlightView; new `--ts-cmp-show-frame-wall-*` ×3 | Services/Runtime/Ui/Components/Helpers | 1.2.5 › Wall highlight read-only line | none | `motion.reduce` |
| Goal rays | CelebrateEffect, SoftFill; `--ts-cmp-celebrate-rays` | Services/Runtime/Ui/Effects/Celebrate | 1.2.7 (no change) | none | `motion.reduce` |
| Help line | Editor shell | PoiEditor/Editor/Shell | every node's sub line | EditorIndex.json (no change) | none |
| Framing | none | Wall/Tests/PlayMode (fixture) | none | none | none |

## 3. Acceptance (the round's rows, with proofs sharpened)
| # | Dimension | Acceptance | Proof | Expected |
|---|---|---|---|---|
| 1 | design | reprinted sheet: run visible with the camera edge lit under it, smooth (no bands, no blob below), wall frame readable on tiles, rays soft on the surround, wall fills the camera area; 4 looks | img: TestEvidence/rounds/U-KIT-HELPERS-5/sheet.jpg | looked at, a b c f gone |
| 2 | code | glow centred on the run, the run at the camera-area edge, one smooth mesh, under the screen UI; run alpha ≥ floor | test: HelpersWorldSceneTests | green |
| 3 | code | wall frame stroke/under/glow from the 3 wall tokens; rays fade to 0 at the tip; guards green | test: HelpersOwnerTests | green |
| 4 | editor | 1.2.5 sub line wraps inside the window (rect.xMax ≤ window, height > one line at 600 px) | test: ComponentsEditorNodeTests | green |
| 5 | data | n/a | n/a | — |
| 6 | settings | Reduced still on run, figure and frame | test: ShowFrameSceneTests | green |
| 7 | navigation | n/a | n/a | — |
Also: round_check (kit_lint, token_lint, theme_values, kit_catalog --check) green; TsGlint's tests (they exist) are still green after the lift.

## 4. Questions (my recommendation is in bold; I follow it unless told otherwise)
1. **Paths.** Row 4's proof `PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs` is outside Paths (only PoiEditor/Editor/* is in). → **Add that one file to Paths.**
2. **Edge light default.** Study 1 Q9 rec. (accepted) = H2 **A Rim**. `AppHelpersSettings.edge_light` and the 1.2.5 default are **Ellipse**, and the sheet judged the Ellipse. → **Leave the default as it is (a data choice, out of this round) and add a Rim column to the reprint's Toward row so he can pick.** Or flip the default here if you confirm that Rim is the decision in force.
3. **Wall stroke values.** These are new look values. → **5 / 1.5 / 14 pt, plus a 3 · 5 · 7 pt row on the reprint (in memory, like the other choice rows).**
4. **SoftFill**: a shared drawing helper lifted from TsGlint (no new part or kind). → **OK inside M**. If you count it as a shared kit part (L), I'll split it out.
