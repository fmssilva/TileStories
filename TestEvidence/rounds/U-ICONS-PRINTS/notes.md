# U-ICONS-PRINTS notes

## Sheets
- `icons_page.jpg`: the «Icons» page, 4 looks side by side at 1× (81 functions: normal, bold, pair, loop; disc states). Source: `raw/icons_<look>_phone.png` (2×).
- `clients.jpg`: today's client pages, 4 looks (rows) × Media item page (md-09), Media item picture (md-23), card nav bar (dc-15), main bar (dc-11), Guide panel in the card (dc-03), Guide floating (udc8). Captured as they are, by the existing print walks `MediaItemPageSceneTests.Prints_Screens_Phone`, `DcScreensPrintsTests.Prints_Screens_Phone`, `GuidePanelPlacesTests.Prints_ThreePlaces_APoorPlace_PhoneAndTablet`.
- `stroke_options.jpg`: Premium light + dark, A 2 (today) · B 1.5 · C 1.25 · D 1; rows 1-2 = the kit's real button m (icon 18 pt in a 48 pt disc), row 3 = the asked 24 pt icon in 44 pt; then the card bar; right: the card bar at 1×. Options are a test-only USS (`--icon-stroke`), no token changed.

## Measured (log of `Prints_PremiumStrokeOptions`)
- The kit's m button today: icon 18 pt in a 48 pt disc (not 24 in 44). The stroke is in the 24-unit drawing grid, so the drawn line = stroke × size/24.
- Drawn line at 18 pt: A 1.5 pt · B 1.13 pt · C 0.94 pt · D 0.75 pt. At 24 pt: A 2 · B 1.5 · C 1.25 · D 1.
- Card bar today: `--ts-navbar-stroke` 1.8 (bar icons ~22 pt); options B-D set the bar to the same value as the buttons.
- Bold (`--ts-icon-stroke-bold` 2.6) unchanged: the chosen Stories disc keeps it.

## Recommendation
- **B, 1.5** for Premium `--ts-icon-stroke` (and the bar's normal line, P10 / U-ICONS-2): reads minimal and premium, still clear at 1× on the glass and dark discs; chosen-vs-normal gap grows (2.6 vs 1.5), so «chosen» reads better.
- C (1.25) only if he wants it lighter still: at the real 18 pt size it is under 1 pt and greys out on Premium dark at 1× (see the bar crop). D (1) too faint (Info, Image, Settings lose detail).
- Playful stays 2 (bold only on chosen), as decided.

## Local or wrong-function icons seen on the client pages (for U-ICONS-2 / U-CL-CARD-2)
| Page | Shows | Asked by | Registry function says | Owner round |
|---|---|---|---|---|
| Card nav bar | Stories = open book `book` | drawing name (`CardIconKeys`, nav items) | `story` → `storyBook` | U-CL-CARD-2 |
| Card nav bar | Games = star `star` | drawing name | `games` → `knight` | U-CL-CARD-2 |
| Card nav bar, Guide disc | `spark` | drawing name | `guide` → `guideStar` | U-CL-CARD-2 |
| Main bar | Explore = list (hamburger) `list` | drawing name (AppShell) | `explore` → `binoculars` | U-ICONS-2 |
| Main bar | Guide `spark` / You `user` | drawing names | `guide` / `you` (user = same drawing) | U-ICONS-2 |
| Media item page | «See all» `grid`, «Back» `back` (empty state), «Turn with phone» `turnPhone` | drawing names (`MediaItemPage.cs:490-491,560`) | `gallery`, `back`, `turn_phone` | U-ICONS-2 |
| Media item panel | `info`, part opens `turn3d`, animation play `animate` | drawing names (`MediaItemPanel.cs:170,229,405`) | `info`/`about`, (no function for turn3d), `play` (it plays the animation: wrong function) | U-ICONS-2 |
| Media animation overlay | `again`, `pause`, style `sparkle` | drawing names (`AnimationOverlay.cs:38,99,110`) | `reset`?/no function, `play` pair, no function for style | U-ICONS-2 |
| Media 3D piece | drag hint `turn3d` | drawing name (`ModelPiece.cs:88`) | no function (needs one, e.g. `turn`) | U-ICONS-2 |
| Card fun fact | hint `turn` | drawing name (`FunFactBlockView.cs:117`) | no function | U-CL-CARD-2 |
| Guide panel / floating | search, mic, chevron down, play badge | kit parts | matches registry | — |
| Top bar (all) | close, map, back | kit top bar | matches registry | — |
| Card and item top bar | «Where» = `map` / `onWall` / `toScreen` | drawing names (`PoiCardSheetView.cs:95`; not in the §15 baseline, the guard misses property sets on `Flow.Where.Icon`) | `map`, `on_the_wall`, `to_screen` (same drawings) | U-CL-CARD-2 |
- Source of the list: `tools/kit_lint.baseline` §15 lines for these files + the prints + a grep.
