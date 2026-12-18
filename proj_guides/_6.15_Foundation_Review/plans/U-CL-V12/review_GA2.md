# G-A review 2 · U-CL V12 · V12d demo pages vs mockup, after the last fix cycle (fresh reviewer)

Inputs viewed: all 46 sheets `at1/u_cl/v12_unity_<frame>_<look>.jpg` (dated 18 Dec 08:08), the 4 edge sheets `v12_edges_<look>.jpg`, `edge_measures_after.txt`, `review_GA1.md`, plan NIGHT-18DEC §2 G-A, app-tab.md AT-241.
I did not trust the builder's «ok» lines. Accepted IDs only: AT-241 (disc 44, chevron 36, nested 88, panel r20), Q-GA1, Q-V12-1, -2, -3, -5, AT-257/AT-258(3) (edges < 3:1 only where the mock is equally low).
Coordinates are sheet pixels (2x). Crops and contrast samples were made from the sheet JPEGs, with the sheets themselves left untouched.

## 1. Verdict

**G-A FAILS. 0 of 46 cells pass. No frame passes in any look, so none passes in all 4.**
Of the 69 D-items (D54 was never used in GA1): **15 fixed, 13 partly fixed, 41 still open, 0 not-a-defect** (D5 is partly a non-defect: see below). The last cycle added **17 new defects** (N1..N17), 4 of them blockers (N1, N8, N10, N16).

| frame | pl | pd | yl | yd |
|---|---|---|---|---|
| alerts | FAIL (5) | FAIL (6) | FAIL (10) | FAIL (5) |
| item | FAIL (5) | FAIL (5) | FAIL (7) | FAIL (7) |
| subrow | FAIL (5) | FAIL (4) | FAIL (5) | FAIL (6) |
| media1 | FAIL (9) | FAIL (10) | FAIL (12) | FAIL (12) |
| media2 | FAIL (8) | FAIL (9) | FAIL (13) | FAIL (13) |
| controls | FAIL (8) | FAIL (6) | FAIL (10) | FAIL (8) |
| cards | FAIL (5) | FAIL (5) | FAIL (7) | FAIL (8) |
| cardbar | FAIL (3) | FAIL (2) | FAIL (3) | FAIL (2) |
| downloads | FAIL (2) | FAIL (2) | FAIL (5) | FAIL (4) |
| homebar | FAIL (3) | FAIL (2) | FAIL (6) | FAIL (3) |
| parts | FAIL (2) | FAIL (2) | FAIL (2) | FAIL (2) |
| ontap | n/a | n/a | FAIL (10) | FAIL (8) |
| edges (G-A item 4) | FAIL | FAIL | FAIL | FAIL |

(n) = the open items in that cell: OPEN + PARTLY D-items + N-items. The list per cell is in §4.
The frames closest to passing are cardbar pd/yd (2), downloads pl/pd (2), homebar pd (2) and parts (2, but those are blockers).

## 2. D1..D70: status after the cycle

| ID | status | evidence (sheet: what I see) |
|---|---|---|
| D1 | FIXED | media1/2 ×4: Grid/Timeline is a horizontal 2-key pill, about the mock's 315 px wide; there are no stacked letters. |
| D2 | FIXED | cards yl/yd: EN/PT is a horizontal pill with ✓EN chosen. |
| D3 | FIXED | cards pd/yd: «Dark» is chosen. |
| D4 | OPEN | controls ×4: the LOOK segmented centre is at y≈343 against the mock's 350 (≈3.5 pt high). |
| D5 | PARTLY | subrow yl/yd: the panel and the 4 kind discs now wear the hand line. **The well:** at 2x zoom on the mock, the When well has only a thin soft rim (light grey in yl, faint light in yd) and **no hand line**, so the builder is right and that part of D5 is not a defect. Still open: in yl the chevron disc has no navy hand ring (it is a plain shadowed disc), and the panel's top-left glint arc is missing in both yl and yd. |
| D6 | OPEN | subrow and media1/2 ×4: Then & now is still ‹\|›, 3D a molecule, 360° a compass, Animations a TV frame. |
| D7 | OPEN | subrow ×4: kind centres are 95/253/405/525 px against 94/240/386/506 (Then & now +6.5 pt, 3D and 360° +9.5 pt). Labels are larger and ≈1.5 pt lower. |
| D8 | OPEN | subrow pl/pd: the accent line is still the panel's top edge across the full width (y≈125). yl/yd: there is no ruled line at all. In no look does the chevron sit on a line. |
| D9 | OPEN | subrow ×4: the dots are still spread to the well's ends (1128 dot x≈118 against 215 px, ≈48 pt). Labels are larger and lower. The track is thicker and beige, with no lead-in before the first dot. |
| D10 | FIXED | subrow yl: the well face is now translucent light grey with a darker top inner edge, and reads sunk. |
| D11 | OPEN | subrow yd: the track is still olive/brown (the mock's is thin lavender-grey). The same olive is in the media1/2 yd period and day tracks (N3). |
| D12 | PARTLY | subrow pl: the chosen Gallery disc now has a full navy ring. The other kind faces are still beige/tan, not white glass. |
| D13 | OPEN | media1/2 ×4: «All · 12» still has no chosen ring and no ^, and is narrower. |
| D14 | OPEN | media1/2 ×4: there is still no nested sub-panel and no accent ruled head, and no underline bar under All. Disc centres are ≈12 pt high (y 433 against 458). The fifth label is clipped as «Then & no» / «Then & nov». The added check badge is gone. |
| D15 | FIXED | media1/2 ×4: the era keys are raised, solid and inside the well, within the panel. (In yd they gained glint arcs: N3.) |
| D16 | OPEN | media1 ×4: 1755 is still a filled accent disc with no caret. The mock has a hollow gold ring and «v». (media2 matches the mock, which is filled there.) |
| D17 | FIXED | media2 ×4: the day sub-row has a track, dots and a chosen 10:00, and the chevron sits under 1755 (x≈352 against 350). Dot positions are wrong: N4. |
| D18 | OPEN | media2 yl/yd: «1 NOVEMBER 1755 · 4» is still upper case. The mock uses sentence case. |
| D19 | OPEN | media1/2 ×4: Story order still has no ⇅ glyph, and the pill is ≈10 pt wider. |
| D20 | OPEN | media1: the nested panel ends at y≈820 against 800 (≈10 pt taller). media2: 1060 against 1030 (≈15 pt). |
| D21 | OPEN | media1/2 yl/yd: the picture still has a heavy hand frame (navy in yl, white in yd). |
| D22 | FIXED | media1/2 pl/pd: the bar top dips round the Media disc (the cradle exists; it is shallower, counted in D55). |
| D23 | FIXED | media1/2 ×4: the second head disc shows «v». |
| D24 | FIXED | item pl/pd: the title wraps before the chevron disc and nothing runs under it. |
| D25 | PARTLY | item pl/pd: the full «The royal procession» fits. item yl/yd: it is **still cut** as «The royal processi…». |
| D26 | OPEN | item ×4: the body is still 3 lines ending in the orphan «the chapel.». In yl/yd the title break is «The royal procession / crosses the square» against the mock's «…crosses / the square», and the title is larger. |
| D27 | OPEN | item ×4: the item bar is ≈20 pt lower and runs into the frame's bottom edge (N16). Thumbs are smaller, the count is regular not bold, and the orange play badge on Azu is still there. |
| D28 | FIXED | item pd/yd: the chosen Map slot has a crisp ring and no amber halo. |
| D29 | OPEN | item yl: navy hand lines are heavy, and glint arcs are missing on the close, map and chevron discs, on the panel and on the picture corner (only Play has one). item yd: the picture and text-panel corner arcs are missing. |
| D30 | FIXED | item yl: the rule under the well samples (212,210,205), neutral grey. It is not pink any more. |
| D31 | OPEN | item ×4: the grab handle is darker and thicker (slate/purple in yl/yd). |
| D32 | OPEN | alerts ×4: the status light line is a solid bar, with no white core and no pool. |
| D33 | OPEN | alerts pd/yl: the action row is ≈5–6 pt high. pd still reads «network.» with a full stop. |
| D34 | OPEN | alerts yl: the AR disc now has **no status dot at all**. The mock has a solid orange dot. |
| D35 | OPEN | alerts ×4: Azu standing on the wall is missing. |
| D36 | PARTLY | homebar/alerts/ontap ×4: the main bar width now matches (80–700 px). You is still ≈13 pt inward (582 against 609), and the Guide disc is ≈9 pt left of the mock (390 against 408). Through time is ≈11 pt wider and 2x ≈17 pt wider. |
| D37 | FIXED | alerts pd/yd, homebar pd/yd, ontap yd: no amber halo on the Guide disc. |
| D38 | OPEN | alerts/homebar/ontap yl/yd: the glint arcs on the Through time and 2x chips are still missing (and also on the yl search bar, gear and AR discs). |
| D39 | OPEN | homebar/alerts/ontap ×4: Explore/You still read medium and lighter grey; the mock's are bold ink. |
| D40 | PARTLY | homebar/alerts yl: the main bar top hand line now shows and measures 4.1:1 (gate met), but it stays visibly thinner and weaker than the mock (9.2:1). |
| D41 | PARTLY | homebar/alerts/ontap yl: the Guide disc now has a thin dark ring, but not the mock's thick navy hand ring. |
| D42 | FIXED | controls ×4: AR status is a disc with a green badge, an eyebrow, a title and a close disc. (Its text sits ≈5 pt low: N17.) |
| D43 | FIXED | controls ×4: no stray hairline under the AR status panel. |
| D44 | OPEN | controls ×4: Reduce motion is ≈5 pt high and Sound ≈6 pt low, with an extra rule between them. The nested panel ends at 920 against 893 (≈13 pt taller), with an extra rule under Language. The slider floor still tapers at the right. |
| D45 | OPEN | controls ×4: Save and Map still touch (gap ≈0 against ≈10 pt). |
| D46 | OPEN | controls pl/yl, **and yd**: the row glyphs and «46%» are in accent (sky in yd); the mock uses ink/white and «46 %». |
| D47 | OPEN | controls ×4: the Sound off-track is still nearly invisible. |
| D48 | OPEN | controls yl/yd: the Language chevron disc has no hand ring. In yl, the head close/back discs, the panel and AR status have no glint arcs. |
| D49 | OPEN | cards ×4: still 4 filled dots in a large pill with «1 of 4» regular. |
| D50 | FIXED | cards ×4: the Playful choice card shows the wand. |
| D51 | OPEN | cards ×4: «On my own» still wraps, leaving the orphan «anytime.». |
| D52 | OPEN | cards ×4: subtitles are one step larger and titles ≈4 pt higher. |
| D53 | OPEN | cards yl/yd: the chosen Premium and Guide me cards still wear a double outline. Unchosen cards wear a heavy hand line (yl navy) where the mock has a light rim. |
| D54 | — | Not used in review_GA1. |
| D55 | PARTLY | cardbar, media1/2 ×4: the bar now has its rounded right end inside the frame. Still: items spread ≈25 pt wider (Visit 681 against 630 px); labels are ≈10 pt higher, larger, and all bold (the mock's unchosen labels are regular); the bar is shorter and the cradle shallower; in pd the light rim line along the bar top is missing. |
| D56 | PARTLY | cardbar/media bars ×4: the Guide item is now Azu's face in a ringed disc (fixed). cards ×4: «Guide me» still shows a ✦ spark disc instead of Azu's face (GA1 U1; the builder now lists it as open too). |
| D57 | PARTLY | downloads pl/pd: the title size now matches. yl/yd: the title is still heavy bold against the mock's semibold. |
| D58 | PARTLY | downloads pl/pd: wraps like the mock. yl/yd: the body is still larger, wrapping «works / without a network.». |
| D59 | OPEN | downloads ×4: the track is thin and stops ≈18 pt short, with a hairline running on past it. It sits on the divider, and the body is ≈8 pt below against ≈20 pt in the mock. |
| D60 | OPEN | downloads ×4: the title→subtitle gap is ≈5 pt larger (subtitle y 363 against 357, with the title higher). |
| D61 | OPEN | downloads yl: heavy navy hand lines, and both cards' glint arcs are missing. |
| D62 | OPEN | parts ×4: only part 1 is built; 2–7 are absent. |
| D63 | OPEN | parts ×4: the balloon is still a small disc on a stick with a ribbon, not the orange category balloon with a string and a tilted tag. |
| D64 | OPEN | ontap yl/yd: the big place balloon is not built (only a small crown disc with a ribbon). |
| D65 | PARTLY | ontap yl/yd: the tags no longer cross each other. But they are ribbons, not the mock's tilted paper tags. **Their tails are cut by the frame's right edge** (x≈1495: clipping). The balloons sit ≈50 pt right of the mock's. |
| D66 | OPEN | ontap yl/yd: strings are still thick straight sticks, and labels are still coloured per category. |
| D67 | OPEN | ontap yl/yd: Azu on the wall is missing. |
| D68 | PARTLY | Fixed: pd main bar T (3.3), pd Guide disc B (5.2), yl main bar T (4.1). Still under 3:1 where the mock is higher: pl main bar T 2.4 (3.9), pl Guide disc L/R 1.8 (2.3), pl item panel R 2.1 (4.2), pl text panel L 2.5 (3.7) / R 1.5 (4.5), pl search bar L 2.6 (3.0), pl/yl slider knob R 1.6 (2.8), pd item panel B 2.8 (6.6). Newly failing (parts measured for the first time or changed): pl head bar L 2.7 (3.2), pl settings panel R 2.8 (3.0), notice B pl 2.5 (3.6) / pd 1.6 (2.1), L 2.9 (3.3) / yl 2.6 (3.6), pl card bar B 2.4 (5.2), item bar T 2.5 and B 1.0–2.6 in all 4 looks (mock 4.7–6.0). |
| D69 | OPEN | Not ruled on: slider knob (all), nested panel (pl/pd/yl), seg chosen (pl/pd), Premium head bar and settings panel. These are under 3:1 in both mock and Unity, and no decision covers them. |
| D70 | PARTLY | The edge sheet now covers 22 parts (adding notice, sub-row panel/kind/well, Guide me card, downloads card, card bar and item bar). Still unmeasured: filter panel keys, era keys, day sub-row, «All · 12», the steps pill, AR status, balloons and chips other than Through time. In yl/yd the «Guide me card» row measures the **Playful choice card** in the Unity column (wrong crop: N15). |

## 3. New defects from the last cycle (N1..N17)

- **N1** · media1, media2 · yl, yd · The kinds row and period well sit inside a visible lighter, square-cornered rectangle (a scroll or clip viewport), which **clips the well's right-bottom corner** and the fifth kind label. The mock has no such box. · **blocker** (clipping) · media filter panel kit item (viewport face/overflow).
- **N2** · media1, media2 · pd · The nested filter panel and the day sub-row face are near-black; the mock's are slate grey (clearly over |d| 6/255). · visible · Premium dark nested-surface token in the filter panel.
- **N3** · media1, media2 · yd · Every era key (MEDIEVAL…MODERN) wears a top-left glint arc that the mock keys do not have. The period and day tracks are olive (the mock's are lavender-grey). · visible · period key kind (no glint) + Playful dark track token (same owner as D11).
- **N4** · media2 · all 4 looks · Day sub-row dots are compressed: 9:40 sits ≈30 pt right of the mock and 2 Nov ≈30 pt left. Labels are larger and ≈6 pt lower. · visible · day sub-row kit item.
- **N5** · media2 · yl, yd · The day sub-row panel lacks its Playful hand line and glint arc (yl). In yd its face is dark navy against the mock's lighter periwinkle, and there is no white hand line. The inner chevron disc has no hand ring (yl, yd). · visible · day sub-row / Playful outline.
- **N6** · cardbar, media1, media2 · pd · The chosen raised disc (About / Media) wears a coloured glow halo; the mock has none. (This is the same family as the fixed D37/D28, at a new owner.) · visible · card-bar lit-disc glow token.
- **N7** · cardbar, media1, media2 · yl, yd · The Guide item's yellow hand-drawn spark marks are missing on the card bar. They are present in the mock and in Unity's main bar. In yl the About disc's glint arc is missing. · minor · NavBarView Guide item (Playful).
- **N8** · cardbar, media1/2 · pl, yl; homebar yl · The «Guide» bar label is light gold: **1.8:1 in yl** (mock 15:1) and **3.6:1 in pl** (mock 7.2:1), which is under the gate's 7:1 for bar labels (and under 4.5:1). homebar yl «Guide» measures 6.6:1 (mock 10:1). · **blocker** (text contrast, G-A item 5) · bar label colour token for the Guide item.
- **N9** · cards · yl, yd · «Shall I guide you?» is set in the serif face; the mock uses the Playful rounded sans, as the other eyebrows do. · visible · eyebrow type token in the cards demo / TsChoice group header.
- **N10** · cards · all 4 looks · The «On my own» card nearly meets «Let's go» (pl/pd gap ≈3 pt against ≈15 pt). In yl/yd they **touch and overlap** by their hand lines. This follows from D51's wrap. · **blocker** in yl/yd (overlap) · choice card text width + page spacing.
- **N11** · cards · yd · The «On my own» disc has a clipped white arc across its top (a mis-placed or clipped glint). · minor · disc glint (TsGlint).
- **N12** · ontap · yl, yd · The action-balloon glyphs are wrong: About is a compass (mock ⓘ), Media a tag/ticket (mock a picture), Save a speech bubble (mock a heart), and Guide is a different star. The balloons are round; the mock's are teardrop/shield. · visible · action-balloon kit item + glyph map.
- **N13** · controls · yl · The nested Text size/Language panel wears a heavy navy hand line; the mock's nested panel has a light grey rim. · visible · TsSurface nested in Playful light.
- **N14** · media1 · all 4 looks · The period dots under the era keys are compressed: 1128 sits ≈24 pt right and Today ≈26 pt left of the mock. Labels are not under their keys as in the mock. · visible · period well layout.
- **N15** · edge sheets yl, yd · The «Guide me card» row crops the Playful choice card in the Unity column, so that measure is not of the named part. · visible (proof gap) · `v12_edges.py` crop.
- **N16** · item · all 4 looks · The item bar reaches the frame's bottom edge (edge sheet B 1.0:1 in every look, mock 2.2–6.0). It reads cut off, not floating as in the mock. · **blocker** (element at/outside its parent) · item bar kit item (same owner as D27).
- **N17** · controls · all 4 looks · The AR status eyebrow and title sit ≈5 pt lower than the mock (1155 against 1145). · minor · TsStatusRow spacing.

## 4. Open items per cell

- alerts pl: D32 D35 D36 D39 D68 · pd: D32 D33 D35 D36 D39 D68 · yl: D32 D33 D34 D35 D36 D38 D39 D40 D41 D68 · yd: D32 D35 D36 D38 D39
- item pl/pd: D26 D27 D31 D68 N16 · yl/yd: D25 D26 D27 D29 D31 D68 N16
- subrow pl: D6 D7 D8 D9 D12 · pd: D6 D7 D8 D9 · yl: D5 D6 D7 D8 D9 · yd: D5 D6 D7 D8 D9 D11
- media1 pl: D6 D13 D14 D16 D19 D20 D55 N8 N14 · pd: D6 D13 D14 D16 D19 D20 D55 N2 N6 N14 · yl: D6 D13 D14 D16 D19 D20 D21 D55 N1 N7 N8 N14 · yd: D6 D13 D14 D16 D19 D20 D21 D55 N1 N3 N7 N14
- media2 pl: D6 D13 D14 D19 D20 D55 N4 N8 · pd: D6 D13 D14 D19 D20 D55 N2 N4 N6 · yl: D6 D13 D14 D18 D19 D20 D21 D55 N1 N4 N5 N7 N8 · yd: D6 D13 D14 D18 D19 D20 D21 D55 N1 N3 N4 N5 N7
- controls pl: D4 D44 D45 D46 D47 D68 D69 N17 · pd: D4 D44 D45 D47 D69 N17 · yl: D4 D44 D45 D46 D47 D48 D68 D69 N13 N17 · yd: D4 D44 D45 D46 D47 D48 D69 N17
- cards pl/pd: D49 D51 D52 D56 N10 · yl: D49 D51 D52 D53 D56 N9 N10 · yd: D49 D51 D52 D53 D56 N9 N10 N11
- cardbar pl: D55 D68 N8 · pd: D55 N6 · yl: D55 N7 N8 · yd: D55 N7
- downloads pl/pd: D59 D60 · yl: D57 D58 D59 D60 D61 · yd: D57 D58 D59 D60
- homebar pl: D36 D39 D68 · pd: D36 D39 · yl: D36 D38 D39 D40 D41 N8 · yd: D36 D38 D39
- parts ×4: D62 D63
- ontap yl: D36 D38 D39 D40 D41 D64 D65 D66 D67 N12 · yd: D36 D38 D39 D64 D65 D66 D67 N12

Note: in GA1, D39 was counted for homebar only. The same bar with the same lighter labels is on the alerts and ontap sheets, so it is counted there too.

## 5. The 10 most serious open items (for the morning)

1. **D62/D63/D64**: the world parts are not built. 6 of 7 parts are missing, the balloon has the wrong shape and colour, and the big place balloon is absent (parts ×4, ontap yl/yd).
2. **N1**: a clip box in the Playful filter panel cuts the period well's corner and the last kind (media1/2 yl/yd).
3. **N8**: the card-bar «Guide» label is at 1.8:1 (yl) and 3.6:1 (pl), against the 7:1 gate.
4. **N10**: «On my own» overlaps «Let's go» in yl/yd (with D51's orphan wrap).
5. **D65**: the action-balloon ribbons are cut by the frame edge and are not the mock's paper tags. With D66 (sticks) and N12 (wrong glyphs) the on-tap scene is far from the mock.
6. **D27 + N16**: the item bar is ≈20 pt low and reaches the frame bottom (edge 1.0:1), with small thumbs, a regular count and a play badge.
7. **D14 + D13 + D16 + D19**: the filter panel has no nested kinds sub-panel or ruled head, «Then & no» is clipped, and «All · 12» has no ring or ^. 1755 has no hollow ring or caret, and Story order has no ⇅.
8. **The Playful outline/glint family**: D5 (chevron ring, corner arc), D29, D38, D48, D53, D61, N5 and N13. Hand lines are too heavy where the mock is light and missing where the mock has them, and the glint arcs are missing. One owner (Playful outline/glint tokens), as GA1 already said.
9. **D68**: edges below 3:1 where the mock is higher: the item bar in all looks, the notice bottom in pl/pd/yl, the pl main bar top, the pl text panel R 1.5 and the pl card bar bottom. D69 still needs a ruling.
10. **D25/D26**: the item head title is still cut («The royal processi…») in yl/yd, and the body ends with the orphan «the chapel.» in all looks. Plus **D32/D35**: the notice light line is solid, and Azu is missing from the wall in alerts and ontap.

## 6. Unsure
- **U1 (GA1)**: still unresolved. The cards «Guide me» spark in place of Azu's face is counted open (D56 partly), because Q-V12-5 covers the picture, not its replacement by a glyph.
- **D40**: the gate's 3:1 is met (4.1:1), but the look is visibly weaker than the mock. I left it PARTLY; the Architect may close it on the number alone.
- **D36**: the mock's own Guide disc sits 9 pt right of the bar centre. If that is a mock artefact, the Guide disc offset drops out of D36, but You (13 pt) and the chips stay open.
