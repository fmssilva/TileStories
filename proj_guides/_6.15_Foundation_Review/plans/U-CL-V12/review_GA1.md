# G-A review 1 · U-CL V12 · V12d demo pages vs mockup (fresh reviewer)

Inputs viewed: all 46 sheets `at1/u_cl/v12_unity_<frame>_<look>.jpg`, the 4 edge sheets `v12_edges_<look>.jpg`, `edge_measures_after.txt`, plan §2 G-A + §3, app-tab.md AT-241, AT-250..AT-259.
Builder «ok» verdicts were not trusted. Accepted IDs only: AT-241 sizes, Q-GA1, Q-V12-1, -2, -3, -5, AT-258(3)/AT-257 world-glass + Playful light ask-bar/chip parity. Every other cited ID (Q-V12-4, -6..-14, U4) is counted as an open defect.
Coordinates are sheet pixels (2x, as displayed on the sheet; Unity column starts at x≈755–790).

## 1. Verdict

**G-A FAILS. 0 of 46 cells pass.** I found 70 numbered defects: 16 blockers. Every frame has at least one blocker or an open (uncited or not-accepted) item in every look.

| frame | pl | pd | yl | yd |
|---|---|---|---|---|
| alerts | FAIL (4) | FAIL (6) | FAIL (7) | FAIL (5) |
| item | FAIL (6) | FAIL (7) | FAIL (6) | FAIL (6) |
| subrow | FAIL (5) | FAIL (4) | FAIL (6) | FAIL (6) |
| media1 | FAIL (10) | FAIL (10) | FAIL (11) | FAIL (11) |
| media2 | FAIL (11) | FAIL (11) | FAIL (13) | FAIL (13) |
| controls | FAIL (8) | FAIL (7) | FAIL (9) | FAIL (8) |
| cards | FAIL (4) | FAIL (5) | FAIL (6) | FAIL (7) |
| cardbar | FAIL (2) | FAIL (3) | FAIL (2) | FAIL (2) |
| downloads | FAIL (4) | FAIL (4) | FAIL (5) | FAIL (4) |
| homebar | FAIL (2) | FAIL (3) | FAIL (5) | FAIL (3) |
| parts | FAIL (2) | FAIL (2) | FAIL (2) | FAIL (2) |
| ontap | n/a | n/a | FAIL (6) | FAIL (7) |
| edges (G-A item 4) | FAIL | FAIL | FAIL | FAIL |

(n) = the number of D-items that apply to that cell. Many D-items repeat across cells.

Your two observations:
- (a) **Confirmed** for item pl and pd. The title «The royal procession crosses» runs under the chevron disc (Unity x≈1250–1295, y≈1035–1075). It does not happen in yl/yd, where the Playful title wraps earlier. → D24.
- (b) **Confirmed, and wider than reported.** In subrow yd, the hand line is missing round the panel, the 4 kind discs, the chevron disc and the period well. The same happens in **subrow yl**. The corner glint arc at the panel's top left is also missing in both. → D5.

## 2. Defects by owner

Severity: **blocker** = a broken layout, a missing or wrong component, or overlap/clipping. **visible** = a careful designer sees it at once. **minor** = seen when comparing closely.

### Kit · TsSegmented (segmented / choice keys)
- **D1** · media1, media2 · all 4 looks · Grid/Timeline segmented · The mock is a 2-key pill of 170×38 pt. In Unity the control collapses to a column about 30 pt wide. «G r i d» and «T i m e l i n e» stack letter by letter, and the stack runs up over the «MEDIA» heading: there is a stray «T» at y≈255 above the heading, and «e l i» crosses the chosen All disc. · **blocker** · TsSegmented sizing inside a row (it shrinks to its minimum), plus the DemoV12Media1/2 row.
- **D2** · cards yl, yd · EN/PT switch · The mock is a horizontal 2-key pill with ✓EN chosen. Unity draws a vertical 2-row box (✓EN over PT, about 92×95 pt) that hangs over the «Welcome…» line and the title area. · **blocker** · TsSegmented, Playful compact/2-key variant.
- **D3** · cards pd, yd · Light/Dark · Unity has «Light» chosen in a dark look; the mock has «Dark». · visible · DemoV12Cards state.
- **D4** · controls · all 4 looks · LOOK segmented · It sits 4 pt above the mock (Q-V12-14, open). · minor · TsSegmented/TsSurface spacing.

### Kit · SubRowView (sub-timeline row, period well, kinds)
- **D5** · subrow yl, yd · panel, 4 kind discs, chevron disc, period well · The mock has the Playful hand line, closed, on every part, plus the top-left corner glint arc. Unity has no hand line and no arc on any of these parts; it reads as Premium with Playful colours (breaks AT-251/AT-257). · **blocker** · SubRowView: Playful outline/hand-line class not applied to its surfaces (PlayfulOutline guard did not catch it).
- **D6** · subrow, media1, media2 · all 4 looks · kind glyphs · The mock uses a split-panel glyph (Then & now), a cube (3D), an orbit (360°) and a film strip (Animations). Unity uses ‹|› (Then & now), a molecule/network (3D), a compass (360°) and a TV frame (Animations) (Q-V12-6, open). · visible · UiIcons / the kind→glyph map.
- **D7** · subrow · all 4 looks · kinds row · The kinds sit 2–15 pt right of the mock (centres 50/136/215/276 pt against 47/120/193/253 pt). Labels are about 1 type step larger and 3 pt lower (Q-V12-6, open). · visible · SubRowView kinds spacing + label type token.
- **D8** · subrow · all 4 looks · ruled head · The mock line is 1.5 pt accent, inset 10 pt, and runs into the chevron disc, which sits on it. In pl/pd, Unity's line is the panel's top edge across the full width. In yl/yd there is no line at all. · visible · SubRowView head.
- **D9** · subrow · all 4 looks · period well · Unity's dots spread to the well's ends (x≈45/191/340 pt, against the mock's 108/194/333 pt). Labels are about 2 pt larger and 4 pt lower, and the well is about 6 pt taller (Q-V12-6, open). · visible · SubRowView period well.
- **D10** · subrow yl · period well face · The mock's face is translucent grey-blue and reads sunk. Unity's is opaque cream and reads raised or flat (breaks hierarchy item 1 and depth item 2). · visible · Playful light sunk-well token (`--ts-period-*` / the well face).
- **D11** · subrow yd · period track · The mock track is a light lavender-grey line. Unity's is olive/brown. · visible · Playful dark track token.
- **D12** · subrow pl · kind discs · The mock faces are white glass and the chosen Gallery disc has a full navy ring. Unity's faces are beige/tan, and the chosen disc has navy only on its lower lip (it reads as a shadow, not a ring). · visible · disc chosen ring (kit disc / VolumeRule) + Premium light disc face token.

### Kit · Media filter panel (TsCommandRows / period keys / day sub-row)
- **D13** · media1, media2 · all 4 looks · «All · 12» pill · The mock has a navy (pl/yl) or ivory/sky chosen ring and a ^ glyph. Unity has a plain pill with no ring and no ^, and it is about 15 pt narrower. · visible · filter pill kit item.
- **D14** · media1, media2 · all 4 looks · kinds row · In the mock the row sits inside a nested sub-panel with an accent ruled head, and «All» has an underline bar. In Unity the row has no sub-panel and no ruled head. A check badge has been added on All (not in the mock), the underline bar is missing, the row sits about 15 pt higher, and the last label is clipped mid-word («Then & nov» / «Then & no»). · visible (clipping) · kinds row kit item.
- **D15** · media1, media2 · all 4 looks · era keys MEDIEVAL…MODERN · The mock keys are raised, solid and inside the well (AT-252(2): «more solid, more relief»). Unity's are thin outlined boxes with type about 2 pt larger. The row runs past the nested panel's left and right edges (yl/yd: from x≈768, while the panel starts at x≈790). · **blocker** · period key kind (`--ts-period-key-face/-edge`) + row width.
- **D16** · media1 · all 4 looks · chosen 1755 · The mock key is a hollow gold ring (pl/yl/pd) or sky (yd), with a «v» caret. Unity's is a filled accent disc with no caret. · visible · period key chosen state.
- **D17** · media2 · all 4 looks · day sub-row (1 November 1755 · 4) · Unity has no track, no dots and no chosen 10:00 key: only the four labels. The chevron disc sits at the right end (x≈1285), not under 1755 (mock x≈357), which breaks AT-251 «chevron exactly under the chosen key». · **blocker** · day sub-row kit item.
- **D18** · media2 yl, yd · day heading · The mock uses sentence case in ink («1 November 1755 · 4»). Unity uses UPPER CASE in accent. · minor · Playful eyebrow type token.
- **D19** · media1, media2 · all 4 looks · Story order row · The ⇅ glyph is missing. The pill is about 15 pt wider, and «12 shown» is about 1 step larger. · visible · command row kit item.
- **D20** · media1, media2 · all 4 looks · panel height · The filter panel is about 15 pt (media1) to 18 pt (media2) taller, so the picture starts lower. · visible · panel padding/gaps.
- **D21** · media1, media2 yl, yd · picture · Unity puts a heavy hand frame round the picture (navy on yl, white on yd). The mock picture has no hand line. · visible · TsMediaFrame Playful.

### Kit · NavBarView (card bar / main bar) and chips
- **D22** · media1, media2 · pl, pd · card bar · The bar is flat, with no −1 cradle under the Media disc (the mock's bar top dips round it; AT-250/251/252 decided this shape). · **blocker** · NavBarView / NavBarShapeRule in Premium.
- **D55** · cardbar, media1, media2 · all 4 looks · card bar · The bar runs off the right edge of the frame: there is no right rounded end and «Visit» touches the edge. Items spread over about 380 pt against the mock's 355 pt. Labels are about 2 pt larger. The cradle is shallower. In pd, the mock's light rim line along the bar top is missing. · **blocker** · NavBarView width/insets.
- **D56** · cardbar, media1, media2 · all 4 looks · Guide item · The mock has a 44 pt disc with a gold ring holding Azu. Unity has a bare ✦ glyph with no disc. Q-V12-5 accepts only the face picture, not a missing disc. · visible · NavBarView Guide item.
- **D36** · alerts, homebar, ontap · all 4 looks · main bar and chips · The main bar is about 30 pt narrower, and Explore/You are pulled inward (homebar Explore x≈218 against 188, You 562 against 609). «Through time» is about 14 pt wider. «2x» is about 17 pt wider, with wide glyph spacing. · visible · main bar + chip kit sizes.
- **D37** · alerts pd, yd · homebar pd, yd · ontap yd · Guide disc · Unity adds a 10–12 pt amber glow halo. The mock has a crisp gold (pd) or white hand (yd) ring with no glow. · visible · Guide disc glow token.
- **D38** · alerts, homebar, ontap · yl, yd · Through time + 2x chips · The top-left glint arc is missing (the mock has it on both chips). · minor · Playful chip glint (TsGlint).
- **D39** · homebar · all 4 looks (clearest in pl) · bar labels · The mock labels are bold, in black or ivory. Unity's read medium and lighter. · minor · bar label type token.
- **D40** · homebar yl (also alerts yl, ontap yl) · main bar top edge · 2.9:1 against the mock's 9.2:1 (U4, open). · visible · Playful light bar rim/hand line.
- **D41** · homebar, alerts, ontap · yl · Guide disc · The mock disc has a thick navy hand ring. Unity's is a white disc with only a faint ring. · visible · Playful light Guide disc.

### Kit · item page parts (TsPanelBar Floating, TsMediaFrame, text panel, item bar)
- **D24** · item pl, pd · text panel · The title runs under the chevron disc («crosses» at x≈1250–1295). The title has no right inset for the disc. · **blocker** · text-panel kit item (reserve the chevron inset) + type step (D26).
- **D25** · item · all 4 looks · head title · 20 against 19 pt (Q-V12-4, open), so it cuts with an ellipsis: «The royal processi…» against the mock's full «The royal procession». · visible · heading type token.
- **D26** · item · all 4 looks · text panel · The title is 24 against 22 pt, and in pl/pd its line break moves. The body is larger: 3 lines ending in the orphan «the chapel.» against the mock's 2 lines. · visible · title/body type tokens.
- **D27** · item · all 4 looks · item bar · 90 against 76 pt tall, and about 17 pt lower. Thumbnails are about 64 against 88 pt (2x px 76 vs 90). The count is 16 regular against 14 bold (Q-V12-13, open). An orange play badge on Azu is not in the mock. · visible · item bar kit item.
- **D28** · item pd, yd · chosen Map slot · Unity adds a strong amber/orange glow halo. The mock has a thin gold ring (pd) or a white hand ring (yd), with no glow. · visible · lit-slot glow token.
- **D29** · item yl (picture arc also yd) · hand lines and glints · Unity's hand lines are about twice the mock's weight, in dark navy, on all discs and panels. The top-left glint arcs are missing on every disc except Play, and on the picture's top-left corner. · visible · Playful light hand-line width token + TsGlint.
- **D30** · item yl · rule under the well · It is pink/red; the mock's is grey. · minor · rule token.
- **D31** · item · all 4 looks · grab handle · It is darker and thicker (slate/purple in yl/yd). · minor · handle token.

### Kit · TsNotice (alerts)
- **D32** · alerts · all 4 looks · status light line · Unity draws a solid status bar. The mock line is a gradient with a white core and a 26 pt pool under it (Q-V12-11, open). · visible · `--ts-notice-*` light line.
- **D33** · alerts pd, yl · action row · It sits about 5 pt higher than the mock. In pd, a full stop has been added to «network.». · minor · TsNotice spacing + demo text.

### Kit · Settings controls
- **D42** · controls · all 4 looks · AR status · The mock is a disc with a green status badge, an «AR STATUS» eyebrow, the title and a close disc. Unity has a list row (glyph, title, «AR status» sub-line, an empty disc) (Q-V12-7, open). · **blocker** · AR status kit item.
- **D43** · controls · all 4 looks · A stray full-width hairline under the AR status panel (y≈1270). · visible · demo page / separator.
- **D44** · controls · all 4 looks · Rows are 3–8 pt off. The nested panel's foot is about 15 pt taller, with an extra rule under Language. The slider floor tapers at its right end (Q-V12-14, open). · visible · TsSurface nested + slider kind.
- **D45** · controls · all 4 looks · Save and Map touch (gap 0 against about 10 pt in the mock). · visible · button row gap.
- **D46** · controls pl, yl · Row glyphs and «46%» are in accent blue, and the glyphs are larger. The mock uses ink black and «46 %». · visible · row glyph colour/size token + value text.
- **D47** · controls · all 4 looks · Sound switch (off) · The track well is nearly invisible. The mock shows a grey sunk track with an edge. · visible · switch off-track token.
- **D48** · controls yl, yd · The Language chevron disc has no hand ring. In yl, the head close and back discs have no glint arcs. · visible · Playful disc outline/glint.

### Kit · onboarding cards
- **D49** · cards · all 4 looks · steps pill · Unity shows 4 filled dots (wrong state) in a 138×49 pill with a regular count. The mock has 1 filled and 3 hollow dots in a 110×32 chip, with «1 of 4» bold (Q-V12-12, open). · visible · TsDots/steps kit item.
- **D50** · cards · all 4 looks · Playful choice card glyph · The mock uses a magic wand. Unity uses a film/screen glyph. · visible · glyph.
- **D51** · cards · all 4 looks · «On my own» · The body wraps to 2 lines with the orphan «anytime.». The mock fits 1 line. · visible · body type token / card text width.
- **D52** · cards · all 4 looks · Choice card subtitles are about 1 step larger, and titles about 4 pt higher. · minor · type tokens.
- **D53** · cards yl, yd · Hand lines are heavier. The chosen choice card and Guide me card wear a double ring (accent ring plus an offset hand line); the mock has one ring. · visible · chosen-card ring with Playful outline.

### Kit · Downloads card
- **D57** · downloads · all 4 looks · head title · One step larger (Q-V12-4, open). In yl/yd the weight is heavy bold against the mock's semibold. · visible · heading token (Playful weight).
- **D58** · downloads · all 4 looks · body · Larger in yl/yd, so it wraps «works / without a network.» against the mock's «without a / network.». In pl/pd the tracking is wider. · visible · body type token.
- **D59** · downloads · all 4 looks · progress bar · The track is thinner and ends about 18 pt short of the right inset, with a hairline running on past it. The bar sits on the divider, with the body about 8 pt below it against about 20 pt in the mock. · visible · progress kind.
- **D60** · downloads · all 4 looks · The title→subtitle gap is about 4 pt larger. · minor · spacing.
- **D61** · downloads yl · Card hand lines are heavy navy, and the top-left glint arcs on both cards are missing. · visible · Playful light outline/glint.

### Kit · world parts and balloons
- **D62** · parts · all 4 looks · Only part 1 is built. The edge indicator (2), animated icons (3), open row (4), demo arc (5), show frame (6) and Mini (7) are missing (Q-V12-9, open). · **blocker** · kit items + DemoV12Parts.
- **D63** · parts · all 4 looks · balloon (1) · The mock is a large orange category balloon with a crown, a string and a tilted «About» tag. Unity draws a small white/navy/sky disc on a stick with a ribbon banner. It has the wrong shape, it is not in the category colour (§3 item 6), and it has no string. · **blocker** · balloon kit item.
- **D64** · ontap yl, yd · The big balloon (words inside, thumbnail, pin and string) is not built (Q-V12-8, open). · **blocker** · FullBalloonView.
- **D65** · ontap yl, yd · action balloons · The ribbon labels cross under and over the balloons and are clipped: «Guid», «Abou», «Media» half hidden. The mock has separate tilted paper tags to the right of each balloon. · **blocker** (overlap/clipping) · action-balloon kit item.
- **D66** · ontap yl, yd · Strings are thick straight sticks; the mock's are thin curves. The label colour is per category, not by mode. AT-250(2): light labels in the light look, dark labels in the dark look. · visible · balloon string + label tokens.

### Demo pages (content/state only)
- **D23** · media1, media2 · all 4 looks · head · The second disc shows «<». The mock shows «v» (collapse). · minor · DemoV12Media1/2.
- **D34** · alerts yl · The scan disc's status dot is green; the mock's is orange (the «lost the wall» state). · visible · DemoV12Alerts.
- **D35 / D67** · alerts, ontap · all looks · The Azu mascot standing on the wall is missing. · visible · DemoV12Alerts/OnTap (or the mascot kit item).

### Edges (G-A item 4, measured in edge_measures_after.txt)
- **D68** · Unity falls below 3:1 on sides where the mock is at or above 3:1. These are regressions, not mockup parity:
  - pl: main bar T 2.3 (mock 3.9), R 2.0 (11.5) · item panel R 2.1 (4.2) · item text panel L 2.5 (3.7), R 1.5 (4.5) · search bar L 2.6 (3.0) · gear B 2.0 (1.7: parity, but still under 3)
  - pd: main bar T 2.4 (4.1) · main bar Guide disc B 2.9 (4.7) · item panel B 2.8 (6.6)
  - yl: main bar T 2.9 (9.2) · slider knob R 1.6 (2.8)
  - also pl slider knob R 1.6 (2.8) and pl Guide disc L/R 1.8 (2.3)
  - visible · owners: main bar rim, item panel rim, text panel rim, slider knob kind.
- **D69** · Parts that are not world glass and sit below 3:1 in both mock and Unity: slider knob (all looks), nested panel (pl, pd, yl), seg chosen (pl, pd), Premium head bar and settings panel. The accepted list covers only world-glass edges and Playful light ask-bar/chip edges, so these stay open until the Architect/developer rules on them (see U3). · visible.
- **D70** · The edge sheet measures 13 parts only. There are no measures for the notice, sub-row (panel, kinds, well), filter panel keys, onboarding cards other than the choice card, downloads card, card bar or item bar. Gate item 4 («every part … four sides») is unproven for these. · visible (proof gap) · edge sheet maker `v12_edges.py`.

### Cross-cutting note for the builder
In Playful light, many items (D29, D48, D53, D61, D21) show the same symptom: the hand line is about twice the mock's weight and darker. At the same time, the top-left glint arcs are missing on discs and chips (D29, D38, D48, D61). In subrow, the hand line is missing outright (D5). This points to one owner, the Playful outline/glint tokens and their application in the V12 kit items. Fix it once there, not per page.

## 3. Unsure (U)
- **U1** · cards, cardbar, media nav · Guide item/«Guide me» face · The builder cites Q-V12-5 («Azu face is a demo picture»), but Unity shows a ✦ spark disc (cards) or a bare ✦ (bars), not a picture. I counted the missing disc (D56) as a defect and left the face itself to the Architect: does Q-V12-5 cover replacing the picture with the spark?
- **U2** · alerts · the Find overlay's mic disc is accepted (Q-V12-2). It makes the search field about 50 pt shorter than the mock's; I assumed that is part of the acceptance.
- **U3** · D69 · Premium head bar, settings panel and nested panel sit below 3:1 in the mock itself. Are these «world glass» under AT-258(3)? If yes, only D68 remains for edges.
- **U4** · media1 kinds row · the mock also cuts a sixth item («P…») at the panel edge. I judged Unity's mid-word clip of «Then & now» as a defect because the mock shows the fifth label whole.
- **U5** · controls · the «Through time» annotation box («← «Through time» (A13) · ↑ AR head badge (A2)») exists only in the mock. I treated it as a mock annotation, not a part.
- **U6** · Builder diff lines citing «morning list U5, 6, 9 -- ok» (homebar) use IDs that are not on the accepted list. I judged the picture directly (D39) rather than the citation.
