# U-CL-KIT-U1 · cost of the glass blur (AT-263)

Measured 18-19 Dec in the Editor (Intel Iris Xe, Direct3D 11) with `execute_code`. This is the chain `TsGlassSource.Render` runs, at a 1080 x 2337 phone screen (ppp 2.77), with the shipped theme: `--ts-surf-blur` 22 px and `--ts-surf-top-blur` 14 px. Timing is CPU-synced: a 1 px readback after each blur, 20 runs after 3 warm-up runs. It includes 0.33 ms of sync per readback.

## Passes and time
| | before this round | after |
|---|---|---|
| blur passes per refresh | 0 (the old kinds paint a flat translucent face, no blur) | 14 = 1 copy (place + grade) + 22 px: 5 halvings + 2 Gaussian (33 x 73 texels, sigma 1.9) + 14 px: 4 halvings + 2 Gaussian (67 x 146, sigma 2.4) |
| face passes per refresh | 0 | 1 per distinct n1 face colour, at the blurred size (2 in the demo: the n1 face shared by the panel, search bar, discs and nav bar, plus the CTA wall with no face; the top band uses the blurred wall directly) |
| ground readback | 0 | 1 readback of the 33 x 73 blurred wall (TsVolume's gamma compensation) |
| time per refresh, 1080p | 0 | **2.50 ms** for the whole chain; the full-resolution copy alone is 1.01 ms |
| passes per frame at rest (demo open, wall still) | 0 | **0**: the blur runs only when the wall, its placement, the layout or the theme change (GeometryChanged / CustomStyleResolved). A frame only draws the textured face meshes. |

## What a phone with a 60 fps camera can afford
- Budget: 16.7 ms per frame. AR camera + tracking + world rendering on a mid phone take about 8-10 ms (estimate), which leaves about 6 ms for UI.
- When the wall behind the glass is the **live camera**, the chain runs every frame. Mobile GPUs have about 3-5x less bandwidth than this Iris Xe. Estimate: **4-8 ms per frame at 1080p**. That is too much next to AR.
- Affordable: copy the camera at **half resolution** (540 x 1169). The copy and the first halving are about 70 % of the cost, so the chain drops to about 1-2 ms. The 22 px blur is unchanged, because the halvings already end at 33 x 73. Also refresh the blur **every second frame** (glass hides 30 Hz). Then the estimate is **about 0.5-1 ms per frame**, inside the budget.
- Not verified: no phone was measured (the device round does it).

## Row note: the camera hook (device round)
| Hook | Where | What it does | State |
|---|---|---|---|
| camera → TsGlassSource | AR session's camera texture (ARCameraBackground / its RenderTexture) | `TsGlassSource.Show(cameraTexture, place, grade)` once, then `Render()` each camera frame (or every second frame), copy at half resolution | **waits for the device round** (Architect, Q2); today the source is the demo wall picture |
