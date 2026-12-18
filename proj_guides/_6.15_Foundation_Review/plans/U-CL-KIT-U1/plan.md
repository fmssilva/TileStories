# U-CL-KIT-U1 · plan sheet · App tab level 1 (surfaces)
Size L · Stage plan · Base cedcadf (HEAD 5a88c72) · Unity MCP answers, console 0 errors (18 Dec).
Look reference: `domains/app-tab/_app-tab.md` §1 + «Regras»; values `domains/app-tab/valores.md`; developer's U1 line in `design_review/kit_types.html` §9.4.

## 0. The decided prints (opened)
| What | Print |
|---|---|
| Level 1, one look | ![](../../../domains/app-tab/screens/superficies.jpg) |
| Level 1, 4 looks | ![](../../../domains/app-tab/screens/superficies-looks.jpg) |
| The 3 walls (normal · sun · interior) | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_ambientes.jpg) |
| Parts map (my reading of the print, S1-S8) | ![](parts_map.jpg) |
| Unity today (V12 item page, 4 looks, 18 Dec print) | ![](today_unity_v12item.jpg) |

Biggest gap: Unity's faces are near-opaque (n1 `.895` / `.985`), with no blur and no sunk relief; the mockup is real glass (n1 66 %, 22 px blur, saturation 1.5/1.3), a sunk well with inner shadow, edge and lips, and n3 rising inside it. Playful today draws a solid ground + hand frame; AT-275 gives it the same glass (its hand line is U2).

## 1. Search (exists / none found)
- `ctx --find "surface depth"`: none found. `"backdrop blur"`, `"glass face"`: only `TsSurface.cs`, `SurfaceCensus.cs`, node 1.2.10 › Surfaces, `--ts-button-glass`. grep `blur` in the kit: only `filter` uses (`TsVoiceRecorder`, halos); **no backdrop blur exists in Unity today** (`TsNavBar` glass = an alpha face).
- exists: `Components/Surfaces/TsSurface.cs` (kinds glass…stack, size, hand, volume child) → extend.
- exists: `TsVolume.cs` + `VolumeRule.cs` (parses Lab CSS shadow lists into inset/outer/graded layers) → reuse for relief, n1-n3 shadows, sunk inner shadow/edge/ring/lips, the top gradient.
- exists: `Light/TsLight.cs` + `SectionGlass.shadergraph` (UI Shader Graph on `style.unityMaterial`, per-element rect pushed from C#) → the pattern for the glass material.
- exists: `Theme.default.asset` → `ThemeUssGenerator` → `Generated/Theme.default.uss` (style glass/balloons × mode light/dark); `ThemeTableImport` (Lab theme.json); `role:` makes a token an alias of another.
- exists: `Editor/Design/GlassRows.cs` (1.2.1 glass alpha rows, write asset + regenerate USS, design cell Theme × Mode) → the row pattern for 1.2.2; its 7 rows move to 1.2.2.
- exists: `Dev/ComponentGallery/*` (4 looks, prints + layout JSON per element) → the demo screen is a new page here.
- exists: `ThemeTokenGuardTests.cs`, `TestKit/EditMode/Guards/KitUseGuard*.cs` → extend. `DevTools/Spikes/LiveCostSpike.cs` → the frame-cost recipe.
- none found: `design.json` (named as owner in the pack; no such file in the repo); `SurfaceRule`, `ThemeValuesMatch`, `SurfaceEditorNode` (new).
- EditorIndex: 1.2.2 is in `retiredNumbers` (old Tokens node); no test enforces it.

## 2. Parts: today vs mockup, call, owners (the 4 dimensions)
Design = kit part + token · Code = folder · Editor = node row · Data = theme key (style × mode).
| ID | Part (print) | Unity today | Call · reason | Design | Code | Editor 1.2.2 row | Data |
|---|---|---|---|---|---|---|---|
| S1 | raised n1 (panel, bar) | `--ts-glass-panel`=`--ts-glass-bar`, .895/.985, no blur | **mockup**: the glass is the wow (AT-263) | `TsSurface` raised·n1 + glass material | `Surfaces/` + `Surfaces/Glass/` | n1 face · blur · saturation | `--ts-surf-raised-n1-face`, `-blur`, `-saturate` |
| S2 | raised light (disc) | `--ts-chevron-light-face/-alpha` | **merge**: Unity part, mockup values | raised·light | `Surfaces/` | light face | `--ts-surf-raised-light-face` |
| S3 | raised n2 | `--ts-glass-nested` .96 | **mockup** values; no blur (sits on n1, as the print) | raised·n2 | `Surfaces/` | n2 face | `-raised-n2-face` |
| S4 | sunk | `--ts-well-face` .085, flat, no relief | **mockup**: Unity has none of the inner shadow/edge/ring/lips | sunk (TsVolume inset layers) | `Surfaces/` | sunk face · inner shadow · edge · lips | `--ts-surf-sunk-*` (8) |
| S5 | raised n3 (in sunk) | `--ts-period-key-face` | **mockup** | raised·n3, step from parent | `Surfaces/` (`SurfaceRule`) | n3 face | `-raised-n3-face` |
| S6 | tone inverse | `--ts-panel`/`--ts-solid-*` plate | **merge**: Unity's plate, mockup colours | tone inverse | `Surfaces/` | inverse | `--ts-surf-tone-inverse` |
| S7 | tone CTA frost | V11 Live frost over `TsLight` lights | **merge**: keep Unity's lights (TsLight), mockup frost | tone cta | `Surfaces/`, `Surfaces/Light/` | CTA frost | `--ts-surf-tone-cta-frost` |
| S8 | flat | none (`card` = opaque `--ts-surface`) | **mockup** | flat | `Surfaces/` | flat face | `--ts-surf-flat-face` |
| R1 | relief + shadows | `--ts-glass-volume`, `--vol` kinds | **merge**: Unity's VolumeRule engine, mockup lists | TsVolume by depth·step | `Surfaces/` | relief · n1/n2/n3 shadow | `-raised-relief`, `-raised-n1..n3-shadow` |
| R2 | top gradient (white 0→70 %) | none | **mockup** | TsVolume graded layer | `Surfaces/` | gradient | `--ts-surf-gradient` |
| R3 | top-bar blur 14 px | none | **mockup**, token only (bar = U4) | glass material, 2nd level | `Surfaces/Glass/` | top blur | `--ts-surf-top-blur` |
Every row of `valores.md` §1 level 1 (22 tokens) maps to one ID above; `today_vs_mock.md` (acceptance 9) is this table with a Unity crop per row.

## 3. Decisions needing the go (2-3 options each, recommendation first)
**D1 · How the glass blurs** (UI Toolkit has no backdrop-filter)
- **A (recommended) · one blurred world texture.** `TsGlassSource` owns ONE blurred copy of what is behind the UI, at ¼ resolution, by a dual-Kawase chain (2 down + 2 up blits, saturation in the last), set as a global texture; source = a picture (demo, Panorama, card hero: blurred only when it changes) or the AR camera frame (per frame, URP renderer pass). n1 faces wear a `SurfaceGlass` UI Shader Graph material (TsLight's pattern: rect pushed from C#) that samples it, tints with the face token, adds the gradient. Cost is fixed (≈4 passes) however many panels. Blurs the world only; n1 sits on the wall by the rule, so that is what the print shows.
- B · UI Toolkit `filter: blur()` on a per-surface copy of the backdrop. No shader, but ≥ 2 full-res passes per n1 surface (demo: ~6 surfaces = 12+ passes) and no AR camera feed without the same copy anyway.
- C · no real blur: alpha face only. Free, but fails AT-263 («mais glass morphism») and the print.
- This round builds A's picture source (the demo needs it) and measures the camera chain on a 1920×1080 texture in the Editor for `blur_cost.md`; hooking the AR camera frame is one renderer pass, proposed for the device round (question Q2).

**D2 · TsSurface API**
- **A (recommended)** `TsSurface.Wear(el, Depth, Tone = Normal, Step = Auto)`; `SurfaceRule.Of(depth, tone, step) → token names` (pure, 3 × 3 × 4 = 36 cases); Auto step = parent's step + 1 (sunk parent → n3). Classes `ts-surf--raised|flat|sunk`, `--n1|n2|n3|light`, `--tone-cta|inverse`. Old `Wear(el, kind)` stays for clients, each old kind mapped to a depth·step (glass/bar → raised n1, nested/stack → raised n2, well → sunk, solid/ink → inverse) until U6.
- B · keep string kinds, add new kind names (`raised-n1`…): fewer edits, but the 36 combinations become 36 kinds and nesting is not a rule.

**D3 · Old tokens while clients still use them**
- **A (recommended)** the theme keeps each old name as an alias (`role:` → its new token, as `valores.md` «Nome antigo → nome novo»); the kit (Components/) stops using them, held by ThemeTokenGuard's retired list (kit scope); clients follow through the alias, so their look changes only through the tokens (Restrictions). Deleted in U6.
- B · rewrite every client sheet now: violates «Out: client pages».

**D4 · Editor 1.2.2**: un-retire 1.2.2 (remove it from `retiredNumbers`; K8's final numbering also puts Surfaces at 1.2.2). Node «Surfaces»: one row per token group of §2 (design cell Theme × Mode, GlassRows' write-asset + regenerate pattern) + «Open the demo screen» (ComponentGallery page `DemoLevel1`, wall picker normal · sun · interior). GlassRows' 7 rows move here from 1.2.1.

## 4. Build steps (each: exists/new · proof)
1. **Theme data**: `tools/valores_import` reader of `valores.md` level-1 table (C# Editor, also used by `ThemeValuesMatchTests`) writes the 22 `--ts-surf-*` tokens per style × mode into the asset; old names → `role:` aliases; regenerate USS. New. · ThemeValuesMatchTests (#8).
2. **SurfaceRule + TsSurface** (D2 A), `Surfaces.uss` rules on the new classes; TsVolume reads depth·step lists. Extend. · SurfaceRuleTests (#4).
3. **Glass** (D1 A): `Surfaces/Glass/TsGlassSource.cs`, `GlassBlur` shader (Kawase), `SurfaceGlass.shadergraph`. New. · blur_cost.md (#6).
4. **Demo screen** `ComponentGalleryLevels.cs` page DemoLevel1 = the print's layout (S1-S8), level 1 only (no lines, `hand:false`), wall = normal · sun (brightness 1.22, sat .9, contrast .92) · interior (brightness .42, sat .8), as the print. New. · normal/sun/dark.jpg (#1, #2) via `tools/sheet.py`; first sheet within 45 min of step 2.
5. **Kit migration**: every Components/ sheet and part that paints a face reads `--ts-surf-*`; old kit literals out. · KitUseGuard (#10) + ThemeTokenGuard retired list (#5).
6. **Editor 1.2.2** (D4). · SurfaceEditorNodeTests, one real click per row (#7).
7. **Contrast** on Unity pixels: `tools/surface_contrast.py` reads the gallery's layout JSON + print, region luminance per pair (12 sheets → justified as a tool). · contrast.md (#3).
8. **today_vs_mock.md** (#9). Then `round_check`, fresh reviewer.

## 5. ID checklist (each decision → where in this plan)
| ID | Line | Plan |
|---|---|---|
| AT-263 | config D: blur 22, sat 1.5/1.3, n1 66/72/84, n2 82-88, n3 86-92, light 12-42 | S1-S5, D1 A, step 1, 3 |
| AT-264 | text ≥ 4.5:1 on 3 walls | step 4 walls; text is level 3: checked in U3, faces measured here (#3) |
| AT-265 | relief + shadow belong to depth | R1, D2 A (TsVolume by depth·step) |
| AT-272 | 5 levels; only 1-2 carry values; one demo screen per level | demo page DemoLevel1, 1.2.2 opens it; no values outside the theme (#10) |
| AT-275 | Playful = same glass and relief | step 1 (same values both styles but inverse), demo shows Playful glass, hand line off (U2) |
| Dev 18 Dec | merge / mockup / Unity per part, the wow, rename types, global tokens, one group per round | §2 Call column; D2/D3; KitUseGuard |
| Dev 18 Dec | Editor: every component reads the selected surfaces | D2 (one Wear, token names from SurfaceRule), D4 |

## 6. Questions (recommendation taken if no answer)
- Q1 `design.json` (pack owner) does not exist: the theme asset is the data home. Rec.: drop it from the pack.
- Q2 AR camera frame as glass source: build here or in the device round? Rec.: measure the chain here, hook the camera in the device round (needs a device to prove).
- Q3 Paths miss `TestKit/EditMode/Guards/` (KitUseGuard, #10). Rec.: add it.
- Q4 S8 «flat» read as the bottom bar of the print; confirm.
