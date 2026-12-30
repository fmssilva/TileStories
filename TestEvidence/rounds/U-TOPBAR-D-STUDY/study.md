# U-TOPBAR-D-STUDY · a curva da barra de topo (opacidade máxima + ponto)

Page: `topbar_d.html` (open it locally; fonts come from `TileStories/Assets/.../Theme/Fonts`). Prints: `rec.jpg` (the recommended version, 4 looks × camera/page × with/without filters), `ar.jpg` and `page.jpg` (the grids). Capture: `node capture.js` (one Edge).
How it was made: a standalone HTML with the real token values (`--ts-top-fade` on the camera, `--ts-sheet-open` on the page, ink, accent, line A, Fraunces/Fredoka/Atkinson), bar geometry as in TOPBAR-C (content foot + 20 px tail), the curve = flat at max down to the point, then smoothstep to 0 at the foot (the same smooth curve as today's `TopBarRule.Smooth`). The Lab was not used: the reference is the Unity print `U-KIT-TOPBAR-C/topbar.jpg`.

## Recommendation
- **Light 93 %, dark 96 %; point 60 %** for all 4 looks (Playful = Premium of the same mode).
- Why 60 %: this is the lowest point that keeps the path line (the small text) inside the flat part. At 50 % the foot of the path is already at ~80 % opacity, and the light page text shows through it. At 70 % the bar looks like a stripe, and the chips and content just under it stay veiled longer.
- Why 93 % light: on the camera it looks almost the same as 90 %. On a scrolling page, at 90 % a faint copy of the dark text shows in the gaps of the title and path. At 93 % it is barely visible. At 96 % the bar reads as a solid cream stripe over the camera. The gap between 90 and 93 is small, so 90 % is also acceptable.
- Why 96 % dark: light text on a dark bar shows through more than dark text on a light one. 96 % clears it, and over the camera the fade to 0 still lets the buttons float.
- With filters: the same 60 % covers the title, path and line A. The chips sit in the fade and are glass, so they read on their own. No extra rule is needed.

## Combos flagged as reading through (the `lê-se` badge, seen at 3×)
- Point 30 %, every max and every look: the path sits mid-fade. Tile grout crosses it on the camera, and the page text reads under it.
- "Today" (no flat part, 90 %): the same, and the page text also shows around the title, in all 4 looks.
- Point 50 % at 90 %, light, on the page: a faint copy shows at the path.
- At 60 % and 70 % nothing reads through the text. Only the empty part of the bar left of the title shows a very faint copy (≈4-7 %), which works as a scroll cue.

## Code shape (simplest)
- `TopBarRule.Bar(ink, max, hold, height)`: alpha = max down to `hold·h`, then `max·(1−smoothstep)` to 0 at the foot. Remove `Linear/Smooth/Hold`, `Curves`, `Default` and `Share(t, curve)`, and the knee tokens if nothing else reads them.
- `TsTopBar.MaxOpacity` and `TsTopBar.HoldPoint` (NaN = theme). `TsPanelBar.Paint()` reads them from the bar it carries, otherwise from the tokens `--ts-topbar-max` (per look) and `--ts-topbar-hold` (one value).
- Editor: 2 rows on the top bar node of the App tab (1.2.6; check the number against the current `EDITOR_INDEX.md`). The curve choice is removed. Data: theme default, then `app/design.json › theme`.
- Scrolling content: nothing new. The ink is already `--ts-sheet-open`, the page background, so at scroll 0 the bar is invisible. `Fade auto` already switches the fade off on an opaque page that never scrolls. Keep the page's top padding equal to the bar's content foot, not the fade foot (the 20 px tail), as today.

## Questions (with recommendation)
1. Light max: 90 or 93? **Rec. 93** (fainter copy on scrolling pages; 90 is acceptable if he prefers lighter over the camera).
2. Point: 60 % (the 50 % guess lets the path show through)? **Rec. 60 %**.
3. One point for every look and for with/without filters? **Rec. yes** (one value; filters work at 60 %).
4. Should the point later follow the text's foot automatically (auto = foot of the title/path block) instead of a fraction? **Rec. not now.** A fraction is the 2-value shape he asked for, and 60 % already lands on the path's foot in the TOPBAR-C geometry. Revisit only if a bar with a taller title (2 lines) shows the path in the fade.
