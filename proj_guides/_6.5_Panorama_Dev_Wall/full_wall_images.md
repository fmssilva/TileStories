# Panorama full-wall images: the fake-AR backdrop

Built 2026-12-07 in a planning chat. This note says what was made, where it is and how to use it.
It is a hand-off, not a plan: the Architect decides the block that uses it.

## 1 · What it is
- **The source.** The whole Grande Panorama de Lisboa at the source's maximum resolution: lisboaemazulejo.fcsh.unl.pt, Zoomify level 8, 51,500 × 2,603 px. Level 9 does not exist (404).
- **The rectification.** It uses the same rule as the `_6.5` kit, with the panel 114 cm tall in every column and x at the local scale. It is cut into Unity-sized textures in **the `_6.5` panel frame**:
  - x to the right, y down, in cm;
  - the origin at the panel's top-left;
  - 22 px/cm.
- **What it is for.** Editor "fake AR": `MockLocalizationProvider` plus this image at the wall's pose, instead of a camera and an Immersal lock.

## 2 · Where the files are
| Path (under `TileStories/`) | Git | What |
|---|---|---|
| `Assets/Apps/LivingRoom/Content/PanoramaWall/Tiles/panorama_panel_NN_x<a>-<b>cm.png` | **untracked**, LFS by `.gitattributes` (`*.png`) | 7 textures, 8,192 × 2,508 px (the 7th 3,460), 265 MB in total. Together 52,612 × 2,508 px = 2,391.5 × 114 cm |
| `Assets/Apps/LivingRoom/Content/PanoramaWall/panorama_overview_16384.png` | untracked, LFS | The same wall in one texture, 16,384 × 781 px (6.85 px/cm) |
| `Assets/Apps/LivingRoom/Content/PanoramaWall/panorama_manifest.json` | untracked | Frame, px size, each tile's `px` and `x_cm` range |
| `Assets/Apps/LivingRoom/Content/PanoramaWall/panorama_site_hotspots_panelframe.json` | untracked | The site's 150 monuments: `bbox_cm`, `center_cm`, `polygon_cm` in the panel frame. Reference only: the app's places are the kit's |
| `SourceMedia/Panorama/wall_full/` | ignored (`/SourceMedia/`) | The masters: `raw/panorama_raw_51500x2603.png` (the site's image, lossless, 240 MB), the same tiles, overview and JSON, `preview_1-8.jpg`, `README.md`, `tools/rectify_full.py` |

- **Not committed.** The `Assets/` copies have no `.meta` yet, so Unity creates them on its next import. Committing is the developer's call: about 293 MB of LFS, well inside GitHub Free's 10 GiB.
- **The copies are exact.** The `Assets/` copies have the same MD5 as the `SourceMedia/` masters.

## 3 · Checks done (re-derived; repeat any of them from the masters)
- **The raw image is complete.** The 2,222 level-8 tiles are all there. The 3 chunk seams are continuous: the difference across each seam equals the difference inside the image. The device copy and the cloud copy have the same pixel MD5.
- **The scale is even.** Azulejos measure 14.0 to 14.6 cm (median 14.32) in all 23 one-metre windows, in x and in y.
- **It matches `_6.5`.** The three printed zones are found in the full image with score 0.997 to 0.998 and scale 1.000. With a +1.32 cm shift (29 px of black padding at x = 0) they start on the kit's 1707.7 / 212.2 / 1003.0. The 19 complete kit places land within 0.5 cm in x and 0.0 cm in y (`places.csv` panel_x0/x1, cy).
- **The width.** The frame's width is 2,391.5 cm, against the kit's 2,393.4 estimate (`WallPlaneData` comment). That is 1.9 cm at the far end.

## 4 · How to use it (suggested; the Architect decides)
**The mapping.** 1 Unity unit = 1 m. A point at panel `(x, y)` cm is at wall-local `(x/100, -y/100, 0)`, with the wall root at the panel's top-left. That is the same mapping a real lock gives, so places, regions and zones need no change.

1. **The backdrop (Editor or dev only).**
   - Make a `PanoramaWall` object under the wall root, at the mock's pose. Today the LivingRoom scene sets `wallOffset (0, 0, 2)`.
   - Add one Quad per manifest tile: `localScale = (w_px/2200, 1.14, 1)`, `localPosition = ((x_cm[0] + w_px/44)/100, -0.57, 0)`.
   - Use an unlit material. Or use one quad of 23.915 × 1.14 m with the overview texture.
2. **Import settings.**
   - Max Size 8192 (the default 2048 would throw away three quarters of the detail).
   - Compression None or High Quality, Wrap Clamp, sRGB.
   - Mipmaps on, for the far views.
3. **The dev wall is one face.** A print in the living room is one `WallFace` (`x0_cm`, `w_cm`, `h_cm` = the zone).
   - Show only that stretch, `[x0_cm, x0_cm + w_cm]`, at the face's pose: clip the covering tiles, or set a UV rect on the overview.
   - Zone 1 (1707.7 to 2067.7) spans tiles 05 and 06. Zone 2 (212.2 to 492.2) spans tiles 01 and 02. Zone 3 (1003.0 to 1323.0) spans tiles 03 and 04.
   - Which zone hangs in the living room is the developer's choice; ask.
4. **Immersal is not involved.** The mock replaces only the pose. On the phone, the one link needed is the poster's top-left corner in the Immersal map's frame: a per-map offset, `WallFace.map`.

## 5 · Constraints
- **Keep it out of device builds.** These textures are an Editor and dev backdrop. Referenced from a built scene, `Resources` or Addressables, 7 × 8K textures would break the base size target (`_6.0` M15: ≤ 150 MB) and the phone's texture memory. Load them only in the Editor, or behind a dev-only path.
- **`Content/` convention.** Binaries are loaded by media id through Addressables, never by path (`_6.0`). A dev-only backdrop may need an explicit exception from the Architect.
- **Import cost.** The first import of 8 large PNGs is heavy. Run it when Unity is idle, one heavy process at a time (CLAUDE.md rule 6).

## 6 · Open
- **The absolute scale.** The frame gives square azulejos 14.32 cm wide, so 2,391.5 cm. The published size is 114 × 2,247 cm, which fits about 13.4 cm azulejos. The kit already lists this.
  - The fix: measure one real azulejo, set `plane.measured_m` with `scale_verified`, or scale by `real / 14.32`.
  - The fake AR is unaffected.
- **Tile lacunae.** The black holes at the far left (0 to about 250 cm) are missing azulejos in the real panel. They are not processing errors.
