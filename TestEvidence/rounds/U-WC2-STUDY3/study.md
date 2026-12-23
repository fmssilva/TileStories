# U-WC2-STUDY3 · the world container's whole state flow (§20c, 23 Dec)
Study only: no Unity, no code, nothing committed. Base: HEAD e324a24 (Lab built from a clean copy at `C:/wc2c`).
Read: `_world-container.md` §11–§20c · `U-WC2-REPLAN/plan.md` · prints U-WC2-2 (states, offscreen, aids), U-WC2-3 (question), U-WC2-4 (flight) · code (read only) `Wall/Runtime/Rules/World/*`, `Panel/World/{WorldPiece,PlaceWorldGroup,WorldLayer,OffWallFlow}.cs`, `Rules/Session/{WallViewRule,ArSessionRule,LookAwayRule,StandingRule}.cs`, `Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs`, `AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs`, `Find/Runtime/Screen/Minimap/MinimapView.cs` · Lab `world/ar-states.js` (round L3f/L3g: Finding · Found · Pointed away + mini-map · Lost · Relocalising · flat wall), `world/edge-guide.js` · decisions MD-85/121/124/196/207/210/216/234/250/644/658, SE-12, settings key `wall.minimap`.
Mockups: `proj_guides/_4.2_TileStories_Lab/design_review/wc2c_world.html` (prints in `design_review/wc2c/`, 43 frames, Premium light phone portrait).

## 0. What the code does today (facts the recommendations rest on)
- **Snap and stay, no permanent aids.** `WorldPiece.Tick`: once `IsSnapped`, `_centre = spotCentre` every frame — the piece is locked to the wall and leaves the screen with it; nothing follows it. Before the snap, `Step == Guide` rests the piece at a side, 100 % inside the band, scaled by `SnapAidRule.RestScale` (`--ts-cmp-placing-rest-share`).
- **A snapped piece cannot be dragged out.** `Carry()` returns at once when `IsSnapped`; `Owns()` is false when snapped → the decided «drag it out and snap again» needs code.
- **Celebration is the same every time.** `Snap()` → `_view.Celebrate(r, Aids.Celebrate)`; `Snaps` is counted but never read.
- **Direction is 4-way.** `EdgeGuideRule.Exit` finds the exact crossing point, but returns one of 4 `EdgeSide`s; `SnapAidRule.Rest` slides the piece along that side to the crossing (clamped), so a diagonal spot ends near a corner, roughly right. But: (1) the chevron turns only in 4 steps (`EdgeIndicatorView` `Rotate toSide` −90/0/180/90; `EdgeGuideRule.ChevronDeg(side)`); (2) the tag sits at the piece's mid-edge (`edgePt` = the piece's centre x or y), not at the bearing; (3) the ray starts at `_home` (the dock origin / last finger point), not the band's centre, so the side can flip for a spot up-right of the screen; (4) behind the camera `WorldPiece` pushes the point below the band, while `EdgeGuideRule.Always` mirrors it through the middle — two rules for one case; (5) one side glows, never a corner.
- **The spot is not the `w:` box yet.** `PlaceWorldGroup.Spot` = the item's own size (`WorldItem.WidthM`, default 0.4 m) centred on the place marker's symbol, axis-aligned to the wall. No `match[]` field exists.
- **Loss.** `ArSessionRule` already separates start (`Localising`, `HadWall` false) from mid-visit (`Lost`/`Relocalising`, `HadWall` true). `WallViewRule` asks only on `Lost`/`Relocalising` for `AskAfterS` = 2 s (`off_wall.ask_after_s`); `PlaceGroupRule.Of(Lost)` keeps everything (§20 «nothing fades») and the pieces Float. `OffWallFlow` asks once per place; nothing changes on screen before the question.
- **Away.** `LookAwayRule` has InView · Edging · Away · Lowered (1.5 s tilt) · Lost; `EdgeGuideRule.StageOf` gives Rest when Lowered. No minimap over the wall in Unity; the Lab shows one on «Pointed away» (`ar-states.js`), and `wall.minimap` (auto · always · off) exists in `settings/keys.md` with no reader. `MinimapView` exists only in Find.
- **Start.** `ScanFrameView` (AppShell, four breathing corners → lock 700 ms) exists for Finding; the Lab's start notice offers «Use the wall photo» · «Keep AR on».
- **Bar.** `WorldPiece.PlaceBar` shows the `TsCommandRows` World bar on every laid piece, always.
- **Float crowding.** `FloatSpot` tries `WorldFlyRule.RestScales` (shrink steps) then `FloatSlot` = wherever it covers least; no overlap rule, no «oldest returns» except the budget (≤ 3 Float, `WorldBudgetRule`).
- **Distance** reads the camera's real FOV (`StandingRule.Hfov(vfov, aspect)`) at run time — any phone/tablet, portrait or landscape (§20c decided; nothing to do).

## (a) State × situation table
Columns: what the visitor sees · pieces · markers (+ names, lines, regions, Wall Life) · hint/question · when. «Page» = a card, About, Media item page (dock on screen) or a panel on the wall (On tap, card on the wall). «Active piece» = the laid piece the dock describes.

| # | Situation | Sees | Pieces | Markers | Hint / question | Timing |
|---|---|---|---|---|---|---|
| 1 | **Start: locating** (home, `Localising`, never had the wall) | camera + scan corners breathing in the middle (`ScanFrameView`) | none | hidden | none for 3 s, then «Looking for the tiles» + [Use the wall photo] [Keep AR on] (Lab L3f) | words at 3 s; never the loss question |
| 2 | Start: a page opened before the wall (Explore, a link, the Guide) | the page on screen; the active piece in the screen stage | waits on screen; `media.place` Wall remembered | hidden | pill «Finding the wall… it goes there next» | when found: flies to its spot (Switch 300 ms), normal aids |
| 3 | Start: found (first lock) | corners open out and fade (700 ms) | — | fade in (300 ms) | — | once |
| 4 | **On the wall**, no page | wall + markers | — | shown | — | — |
| 5 | On the wall, page on screen (dock) | wall + dock + laid pieces | Snap: locked on its spot; Float: in its slot | shown; inert while a piece is held | — | — |
| 6 | On the wall, page on the wall (On tap / card) | panel by its marker, line | panel in the container (D8) | chosen + others give way | — | — |
| 7 | **Placing** (piece leaves the dock) | dashed gold outline on the spot, trail | flies to the spot (on screen) or rests at the nearest edge (off) | inert | phone tag + glow when the spot is off | fly 300/400/450 ms |
| 8 | **Held** (finger on a piece) | piece lifted, outline, soft 3D ribbon to the spot | follows the finger | inert (`Hold`) | — | — |
| 9 | **Snapped, 1st time** | flash + corners + seal «In place» + sparks; cue + haptic | locked on the spot | — | bar opens | bar 4 s, then folds to a chevron |
| 10 | **Snapped again** (dragged out and back) | corners flash only; light haptic | locked | — | bar opens | 4 s |
| 11 | **Phone turned, Follow** (aids permanent, visit default) | the piece stays on the wall while ≥ 50 % of it is in the band | below 50 %: detaches, slides to the nearest edge point, 100 % visible, rest size, shadow | stay on the wall | phone tag on the piece's edge at the true bearing + edge glow, slow pulse | detach after 0.3 s under 50 %; back when ≥ 60 % of the spot is in the band → flies + soft re-snap |
| 12 | Phone turned, Stay (games, Compose) | the piece leaves the screen with the wall | stays on the wall | — | none for snapped pieces | — |
| 13 | **Aiming away** (tracking good, the whole wall out of the band) | the active piece at the edge with its tag; after 1 s a minimap top-right under the head (wall, places, the camera's view, the active place lit) | as 11 | off screen | minimap; «Turn round» under it when the view is > 90° off | minimap at 1 s; off as soon as any wall is in the band |
| 14 | Aiming away, no page (home) | Lab «Point your phone at the tiles» + minimap | — | off screen | notice + minimap | at once (Lab) |
| 15 | **Arms down** (`Lowered`, tilt ≥ 1.5 s) | the page stays readable | frozen where they are; no detach, no flight | as they were | nothing guides (no tag, no glow, no minimap) | at 1.5 s; looking up again resumes 11/13 |
| 16 | **Wall really lost, 0–1 s** (`Lost`/`Relocalising` mid-visit) | nothing changes (Immersal recovers in ~2 s, MD-210) | — | — | — | 1 s |
| 17 | Lost ≥ 1 s, page on screen | the wall's content fades (300 ms); the page stays | **active piece frozen on the glass** at its last screen rect (no corners, deeper shadow); other laid pieces fade | fade (markers, names, lines, regions, Wall Life) | — | 1 s (`off_wall.fade_after_s`) |
| 18 | Lost ≥ 1 s, page on the wall | the panel frozen on the glass, its line fades | panel frozen | fade | — | 1 s |
| 19 | Lost ≥ 2 s, a page or piece in this place | as 17/18 | as 17/18 | faded | question «We lost the wall.» [See it on screen] [Continue on the wall] (waits for Azu's sentence) | 2 s (`ask_after_s`), once per place per visit |
| 20 | Lost, no page (home) | camera | — | fade at 1 s | Lab «Point your phone at the tiles» (`TrackingHint.PointAtTheWall`) | — |
| 21 | Answer **Continue on the wall** | scan corners breathe (ghost look) where the wall was | frozen pieces stay | faded | pill «Point at the wall to find it again» | until found |
| 22 | Answer **See it on screen** | the page in its Screen place (`PagePlaceRule.Toggle`) | laid pieces return to the dock | faded | — | never jumps back by itself |
| 23 | **Relocalised** (found again) | content fades in (300 ms) | frozen pieces fly back to their spots (Switch 300 ms), **no celebration** | fade in | question closes if open | `SettleS` 0.3 s |
| 24 | App in background → back | as 21 if it had the wall (Relocalising), as 1 if not | — | — | question only if a page/piece is on the wall | — |
| 25 | Float pieces (no spot) | near the place, in free room | ladder: free slot → shrink → cascade overlap → oldest returns | — | — | ≤ 3 (budget) |
| 26 | **Returning** (‹, scroll back, leave the page) | the piece flies back to the dock | — | inert until it lands | — | 300 ms |
| 27 | Wall animating | overlay on the snapped piece | stays snapped under it | hidden | — | — |

## (b) Recommendations (the 7 points + the decided items)

**1 · Permanent aids vs snap and stay → one option, `Follow` by default.** A `Hold` mode in `PlacingAids`: **Follow** (visit, Explore, Media, About) = the active piece stays on its spot while ≥ 50 % of it is inside the band; under 50 % for 0.3 s it detaches, slides to the nearest edge point, **100 % visible** at rest size (`--ts-cmp-placing-rest-share`), with the phone tag + glow; when ≥ 60 % of the spot is back in the band it flies back and re-snaps (soft). 10 points of hysteresis stop the flicker. **Stay** (games «Put it in place», Compose: several pieces laid) = snap and stay, the piece leaves with the wall. Only the active piece follows; other snapped pieces stay. Lowered freezes it (no detach while the arms are down). Why 100 % and not a 90 % peek: the piece is content the visitor reads, the bar must fit, and the tag + glow already say «it belongs out there»; the peek is the alternative (print c6). Prints c1–c6.

**2 · Exact direction at any angle → yes, today it is 4-way.** `EdgeGuideRule.Bearing` (the angle from the band's centre to the spot's projection; behind the camera = `Always`' mirror, one rule for both); the ray from the band's centre, never `_home`; in a corner zone (the crossing within 15 % of a side's end) the piece rests in the corner; `EdgeIndicatorView` gets an `Angle` option (the chevron turns to the true bearing; the tag sits on the piece's edge where the bearing leaves it); at a corner both sides glow, each at 60 %. Same for the person tag (`StandingFlow`). Prints d1–d4.

**3 · Scale and rotate → not in the visit; later, a game option.** The visit fits by itself (the 3 points give size and turn; the overlap snap at 10 % needs no precision). A pinch on a snapped picture does nothing (Float pieces and 3D keep pinch = size, MD-216). Games may set `PlacingAids.Fit = Visitor`: the piece arrives at a wrong size/turn; **two-finger pinch = size, two-finger twist = turn in the wall's plane (z only)**; x/y turn never for a flat picture on a flat wall (a 3D model already turns by a one-finger drag). No «expand» icon on every piece (clutter; Azu teaches the gesture once). The overlap rule already punishes wrong size/turn. Build with the Games round, not now. Prints j1–j2.

**4 · Aiming away and real loss.**
- Aiming away: the chevron/tag does the work while part of the wall is on screen; when the **whole wall** is out of the band for 1 s (tracking good, not Lowered) a **minimap** top-right under the head: the wall, its places, the camera's view box, the active place lit; «Turn round» under it past 90°. `wall.minimap` (exists): auto = this rule, always, off. Unity: `MinimapView` moves from Find to the kit (Services) as the existing part with a `View` option (MD-658 already asked for one «Mini-map» element); Find keeps using it. Home has the Lab's notice + minimap. Prints f1–f4.
- Real loss — **his proposal, adopted (reopens §20 «nothing fades»)**: 0–1 s nothing (Immersal hiccups); at 1 s the wall's content fades (markers, names, lines, regions, Wall Life, other laid pieces: they would no longer sit right); the **page the visitor reads stays**: the dock as is, and the active piece or the panel on the wall freezes on the glass at its last screen rect; at 2 s the question (as today). Found again: content fades back, frozen pieces fly back, no celebration. Alternative analysed: nothing fades (today) — keeps misplaced content on a wall the phone no longer knows. Prints g1–g6, h1–h3.

**5 · Start vs mid-visit loss → two flows on the state `ArSessionRule` already has.** Start (`Localising`, never had the wall): scan corners, words at 3 s with [Use the wall photo] [Keep AR on] (Lab), never the question, nothing fades (nothing is there yet); a page opened early shows its piece on screen and flies it to the wall at the first lock. Mid-visit (`HadWall`): table rows 16–24. Back from the background: `Relocalising` → mid-visit if it had the wall. Prints a1–a5.

**6 · The full state flow** = table (a) and the page's 10 strips. Code owner of each: `ArSessionRule` (start/loss), `LookAwayRule` (away/lowered), `WallViewRule` + `OffWallFlow` (fade/freeze/question), `PlaceGroupRule` (what each child does), `SnapAidRule` + `WorldPiece` (place/hold/follow), `EdgeGuideRule` (direction).

**7 · 3 points vs «drop it in the Editor» → drop it, the 3 points come out of it.** Zero clicks: the `w:` box (fix today's spot = marker centre + item size to the real `w:` box). One drag: **«Place it»** in the Scene view (0.5 Handles) — the picture at 50 % over the wall photo, move / scale / turn handles, one drag = one Undo; the program writes the 3 pairs from the picture's corners (TL, TR, BL ↔ their wall points) into `match[3]`. Precision when the picture's framing differs from the wall (a painting cropped differently): **«Match 3 points»** stays as the fine mode, same data, the 4th pair shows the error in cm. 3D the same with the model's base box. Auto feature matching: no (cost, fails on blue-and-white tiles).

**Decided items, how:**
- **Re-snap softer:** `SnapAidRule.Party(snapsOfThisPiece, cause)` → Full (1st snap: flash + corners + seal + sparks + cue + haptic) · Soft (later snaps: corners flash + light haptic tick, no seal/sparks/cue) · None (back after relocalising or Follow's return). Drag out: a press that moves past the touch slop on a snapped piece lifts it (`Carry`/`Owns` allow it); a tap opens the bar. Prints b2, e1–e3.
- **Bar ~4 s then a soft chevron:** opens on snap/landing or a tap on the piece/chevron; stays `--ts-duration-bar-hold` (4 s), restarted by any touch on it; folds (300 ms) to a small glass tab with a down chevron at the piece's base (`TsCommandRows` World option `Folded`); one bar open at a time; screen reader on = stays open; Reduce motion = no fade. Prints b3–b5.
- **Float crowding, one generic rule in band points (any device, portrait/landscape):** (1) a free slot at rest size → (2) shrink in `RestScales` steps down to a floor (short side ≥ 2 touch targets) → (3) cascade: the newest over the older, each older keeps ≥ 40 % visible, its bar folded → (4) none fits: the oldest returns to the dock. Compared: overlap first (hides pieces while there is still room), oldest returns first (pieces vanish while read; unsteady), shrink only (unreadable, print i5). Prints i1–i5.

## (c) The 6 dimensions per recommendation
| Rec. | Design (kit parts/tokens only) | Code (container skeleton) | Editor row | Data | Settings | Navigation |
|---|---|---|---|---|---|---|
| 1 Follow/Stay | existing rest look + `EdgeIndicatorView` tag + glow; token `--ts-cmp-placing-rest-share` (exists) | `PlacingAids.Hold {Follow, Stay}` + `SnapAidRule.Keep(share, wasHeld)` (50/60 %); `WorldPiece` detaches/reattaches the active piece; Lowered freezes | 1.2.8 › Placing hints: «After it snaps: Follows the visitor · Stays on the wall», «Lets go under» 50 % | `app/world.json › placing {hold, keep_share}` (wall override same shape); games `aids.hold` later | `wall.hints`, `wall.pointers` (exist) | none (state inside the page) |
| 2 Direction | `EdgeIndicatorView` option `Angle`; corner glow = 2 existing glows | `EdgeGuideRule.Bearing`, `Exit` from the band's centre, corner zone; one behind rule; `WorldPiece`/`StandingFlow` use it | none (behaviour) | none | `wall.pointers` | none |
| 3 Scale/rotate | none now (Azu bubble teaches, later) | later `PlacingAids.Fit {Auto, Visitor}`, pinch + twist in `WorldPiece.Carry` | Games node later | `games/<id>.json › aids.fit` later | none | none |
| 4a Minimap | `MinimapView` moved into the kit with option `View` (camera box) | `WallViewRule` gains Away-whole-wall ≥ 1 s; the layer shows the kit minimap | 1.2.8 › Off the wall: «Minimap after» 1 s | `off_wall.minimap_after_s` | `wall.minimap` (exists, first reader) | none |
| 4b Real loss | `TsNotice` question (exists), `ScanFrameView` ghost for Continue | `PlaceGroupRule.Of(Lost)` → Identity/Others/Laid Fade, Active Frozen, Page Frozen; `OffWallFlow` freezes/settles; `EffectDirector` waits in Lost | 1.2.8 › Off the wall: «Fades after» 1 s (+ the existing «Asks after» 2 s) | `off_wall.fade_after_s` | `motion.reduce` | Continue/See it on screen as today (`PagePlaceRule.Toggle`) |
| 5 Start | `ScanFrameView`, Lab start notice, `TsNotice` pill | `ArSessionRule` (exists); item skeleton opens on screen until `HadWall`, then `group.Lay` | 1.3.4 Main AR screen (exists) | none | `media.place` (read) | the page stays one path line |
| 7 Place it | Scene handles (0.5) | `WorldMatchRule` (3 pairs ↔ transform, both ways) | 5.1 › In the world: «Place it» (default) · «Match 3 points» (fine) · error cm | `MediaWorld.match[3]`, `MediaModel.match[3]` | none | none |
| Re-snap | `CelebrateEffect` Full; `TsShowFrame` corners for Soft | `SnapAidRule.Party`; `WorldPiece.Carry` lifts snapped pieces | 1.2.8 › Placing hints: «Celebrate again: Soft» (read only) | none | `sound.cues`, `sound.vibration` | none |
| Bar fold | `TsCommandRows` World option `Folded` (tab + chevron); token `--ts-duration-bar-hold` | `WorldPiece.PlaceBar` timer; one open at a time | none (token on the App tab) | none | screen reader (system) | none |
| Float crowding | rest look; folded bar | `WorldFlyRule.FloatLadder` (slot → shrink → cascade ≥ 40 % → oldest returns) | 1.2.8 › At once (read only) | none | none | the returned piece's dock |

## (d) Follow-up rounds (small, in this order; each ends on the demo stage with prints)
1. **U-WC2-8a · re-snap and bar (S):** drag a snapped piece out, `SnapAidRule.Party` Full/Soft/None, bar 4 s → `Folded` chevron.
2. **U-WC2-8b · direction at any angle (S):** `EdgeGuideRule.Bearing` + corner zone + one behind rule; `EdgeIndicatorView` `Angle`; diagonal tests.
3. **U-WC2-8c · Follow / Stay (M):** `PlacingAids.Hold`, `keep_share` 50/60 %, Lowered freezes, 1.2.8 row, `placing.hold` data.
4. **U-WC2-8d · real loss v2 + start (M):** fade at 1 s, freeze the active piece/panel, fly back without celebration, Continue → scan corners; early page waits on screen and flies at the first lock; `EffectDirector` waits in Lost (closes the 8b follow-up).
5. **U-WC2-8e · minimap (M):** `MinimapView` into the kit + `View`; Find re-pointed; Away-whole-wall ≥ 1 s; `wall.minimap` read.
6. **U-WC2-8f · Float crowding (S):** the 4-step ladder in band points; tests in phone portrait, phone landscape, tablet.
7. **U-WC2-6 (Editor) gains** «Place it» (Scene handles → `match[3]`) before «Match 3 points», and the spot = the real `w:` box. Scale/rotate waits for the Games round. Then U-WC2-7 (skin).

## Open questions (recommendation taken until answered)
1. Follow for the visit, Stay for games/Compose, detach under 50 % / back at 60 % → **rec. yes**.
2. Rested piece 100 % visible vs a 90 % peek past the edge → **rec. 100 %**.
3. Real loss: fade the wall's content at 1 s but freeze the page/piece being read on the glass → **rec. yes** (his proposal; reopens §20).
4. Minimap only when the whole wall is off the screen (the chevrons cover the rest) → **rec. yes**, `wall.minimap` auto.
5. Float crowding: shrink → cascade → oldest returns → **rec. this order**.
6. Editor: «Place it» by dragging in the Scene as the default, «Match 3 points» for precision, same data → **rec. yes**.

## Not verified
- Immersal's real behaviour on a lost wall (how long `Lost`/`Relocalising` last, false losses) — the 8b device spike is still open; the 1 s / 2 s values are Editor rows to tune there.
- Prints are Lab mockups with injected pieces; the camera turn uses the Lab's pan (a wall photo), not a real pose.
