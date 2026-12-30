# U-TOPBAR-D-STUDY2 · a curva da barra de topo, 2.ª volta (escuro 92/94/96, ponto automático)

Page: `topbar_d2.html`, opened locally (fonts come from `TileStories/Assets/.../Theme/Fonts`). Prints:
- `rec.jpg`: the recommended version. 4 looks × 4 bar versions × camera 1, camera 2 and the scrolling page.
- `ar.jpg`: the camera. Auto point vs fixed 60 %, 3 crops, per look.
- `page.jpg`: the scrolling page. Auto vs 60 %, 3 scroll offsets, per look.
- `dark.jpg`: dark max 92 / 94 / 96 %, with 3 crops and 2 offsets.

Capture: `node capture.js` (one Edge). The camera crops come from `python make_ar.py` → `assets/ar1-3.jpg`:
1. The Lisbon panorama wall, dense rooftops, phone slightly tilted.
2. A close-up of the harbour tiles, indoor exposure, dark grout.
3. A room corner: dark plaster at the left, the tile wall receding at the right.

All 3 have lens vignette and sensor noise, with busy or dark detail right under the title, path and buttons. Tokens and geometry are the same as study 1 (TOPBAR-C geometry, 20 px tail, smoothstep). The point is measured by the page from the bar's own layout: `offsetTop + offsetHeight/2` of the lowest element, as the code would.

## Recommendation
- **Light 93 %, dark 94 %, point = automatic** for all 4 looks (Playful = Premium of the same mode). A fixed fraction stays only as an override (empty = auto).
- Where auto lands: title only 23 px (35 %); title + path, with or without the buttons, 37 px (53 %); with filters 78 px (66 %).
- At the foot of the letters the bar has lost only about 10 % (path, filters) to about 18 % (title only), so the bar's own text always reads cleanly. The buttons and chips sit in the fade and float.
- Auto vs 60 %: for title + path (37 vs 42 px) and with filters (78 vs 71 px) the prints are almost the same. With filters, auto even covers a little more.
  - The real difference is **title only**: at 60 % the band is solid down to the foot of the ✕, heavy over the camera. With auto the camera comes back right under the title.
  - Auto also follows a large title, a search row or filters by itself, with no fraction to tune.
- Dark 94 vs 92 / 96: on the camera the three are almost the same.
  - On the page at 92 % a copy of the light page text can be read in the gaps of the path and to the right of the title (flagged `lê-se`).
  - 94 % is faint, nearly the same as 96 %. 96 % is the opaque black band he did not like.

## Where text reads through (seen at 3×, plainly)
- **Camera (all 3 crops, 4 looks, A and B):** nothing reads through the title or the path. In light, the tiles show a little through the empty flat part only.
- **Scrolling page (4 looks, the same in A and B):** a faint copy of the page text shows in the empty parts of the bar: to the right of the title, between line A and the chips, and between the words of the path when a line crosses it.
  - It comes from the max opacity (6-7 % ink), not from the point.
  - It never crosses the bar's own letters enough to make them hard to read. It also works as a scroll cue.
- **Dark 92 % on the page:** that copy becomes readable (badge `lê-se`, Premium and Playful dark, both offsets, with buttons and with filters).

## Six dimensions
- **Design:** one curve: flat at max down to the middle of the lowest line, then smooth to 0 at the foot (+ the 20 px tail). The values are above.
- **Code (simplest shape):**
  - `TopBarRule.Bar(ink, max, holdPx, height)`. Remove `Linear/Smooth/Hold`, `Curves`, `Default`, `Share(t, curve)`, `TsVolume.TopCurve` and `TsTopBar.Curve`, plus the curve sheet in `ComponentGalleryLevel4`.
  - Measure the auto point in `TsTopBar.FitBand()`. It already runs on every GeometryChanged of the bar, the large title, the search row and the filters box, so no new callback is needed.
    - The lowest element is `FiltersRow` if `FiltersShown`, else `Path` if shown, else `Title` (or `_large` / `SearchRow` when they are the foot).
    - `holdPx = lowest.worldBound.center.y − origin.y`, with the same origin FitBand already uses for the band.
    - FitBand hands `holdPx` and `h` to the top `TsVolume`.
  - `TsTopBar.MaxOpacity` (NaN = theme) and `TsTopBar.HoldPoint` (NaN = auto, a fraction = override).
  - `TsPanelBar.Paint()` uses the same `Bar`. With no bar carried, auto = the middle of the row it carries.
- **Editor:** 2 rows in **1.2.2 · Level 1 · Surfaces**, the home of the top gradient according to the 1.2.4 row "Top bar → surfaces":
  - **Top bar max opacity**: a Theme · Mode cell, 93 · 94 · 93 · 94 %.
  - **Top bar hold point**: Auto · Fixed %, default Auto, one value.
  - The curve choice is removed. 1.2.6 › Panel bar (read only) gets half a sentence.
- **Data / theme defaults:**
  - Tokens `--ts-topbar-max` (per look) and `--ts-topbar-hold` (`auto` or %), generated from `valores.md`. The `--ts-surf-top-fade` line is rewritten, and the `--ts-topbar-fade-knee(-alpha)` tokens are removed if nothing else reads them.
  - App override: `Apps/<App>/Data/app/design.json › theme`. Nothing on the wall or in the visitor data.
- **Settings:** none. **Navigation:** none.

## Questions (with recommendation)
1. Dark 94 %? **Rec. yes.** 92 % lets the light page text read in the path's gaps. 96 % is the band he found too opaque.
2. Auto point as the default, with a fixed % only as an override? **Rec. yes.** It matches 60 % where 60 % was right, and fixes title only.
3. A title on 2 lines with no path: is the lowest element the whole title (point between the 2 lines) or its last line? **Rec. the whole element**: it is the same rule, one measure, and the second line's top half stays flat. Revisit only if a print shows the second line fading.
4. Light 93 % keeps a faint, readable-at-3× copy of page text in the empty parts of the bar. Keep it as the scroll cue? **Rec. keep 93 %.** It is the value he approved, and 96 % turns into a cream band over the camera (study 1).
