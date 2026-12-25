# U-WC2-6b · plan (stage: plan, size M, read-only so far)

Base 999e32412, HEAD f4fd1c4c0. `ctx.py --round U-WC2-6b --verify`: fresh (56 KB, over budget by 30 KB, nothing cut). `compile.py`: 0 errors in 25 projects (17 stale csproj entries, Unity rewrites them). Unity not used (plan stage).
Read: context.md in full (L0, rules, L1 Wall/Media/AppShell/PoiEditor/TestKit, kit card, app-tab rules incl. 4b layers); `_world-container.md` §14-§19c, §20-§20i; `_media.md` §14-§16; Media decisions MD-233, MD-321, MD-529 (archive lines, named by the pack). Code: Media `SeeThroughRule`, `SeeThroughRuler`, `KindCommandsRule`, `MediaItemPage` (See through, Fit, Tick), `PicturePiece`, `MediaState`; kit `TsItemPage`, `ItemFullRule`, `Page.uss` (full rules), `TsMediaFrame` (Fill), `TsGlassSource`, `IWorldStage`; Wall `WorldLayer` (Hold/Inert), `PlaceWorldGroup` (Lay, Spot, Fit), `WorldItem`, `PictureQuadContent`, `WorldMediaRule`, `WorldMatchRule`, `WorldStackRule` (Surface step `SeeThrough` already reserved), `FlatWallView`, `SnapAidRule.Visit`, `WorldStatesDemo`; `WorldOwnerGuardTests`; `WallRegistrations` (`wall.photo`), `AppLaunchHost.UseWallPhoto/OwnPhoto`, `AppMediaHost`.
Prints opened: `design_review/wc2/s6b_live_pl.jpg` (Full, live: the wall behind, «markers: no tap»), `s6a_blur_pl.jpg` (Full, flat: the picture blurred to fill), `media/screens/md-23-full-see-through.jpg` (today's See through on the screen page). **No See through cell exists in the §20 sheets** (wc2/wc2b/wc2c/wc2d searched for transl/see through) → Q6.
Owners missing from the pack: none. Not in the pack but needed: `TsMediaFrame` (kit), `FlatWallView`, `WorldStackRule` (both in Paths).

## 0. What exists today (`ctx --find` "see through translucent", "full background ground"; grep SeeThrough/Through/blur/IsFull)
- **See through = Media's own, on the screen page only**: `KindCommandsRule` gives `see_through` to pictures only (then & now and animation have none: U-MD-B1 Q3); `SeeThroughRuler` (Media/Page/Pieces) = eye key + `TsSlider` + ✓ in the kind row; `SeeThroughRule` (Media/Rules) = 50 % → ✓/piece tap/4 s → Selected, again = 100 %; `PicturePiece.SeeThrough(a)` fades the picture's frame over whatever is behind the page. No world, no `match[3]`, no wall photo. State in `MediaItemState.SeeThrough`.
- **Full background**: nobody owns it. Full is the skeleton's (`TsItemPage`, `Page.uss`: block clear, stage clear); the piece Covers the page (U-KIT-ITEM «to the edge»), so today nothing is seen behind it. No `Hold()` during Full: marks stay live. The blurred own picture (MD-321) exists only as `TsMediaFrame.Fill` inside the piece (not a real blur: a background image); `TsGlassSource` is the kit's one real blur (`BlurredFor(token)`).
- **World**: `PlaceWorldGroup.Lay(WorldItem, PlacingAids)` snaps on the `match[3]` fit (`WorldItem.Fit`, U-WC2-6); `WorldStackRule` reserves `Surface/SeeThrough` (−32, unused); `WorldLayer.Hold()` = inert marks; `IWorldStage` (Services) has no See through nor ground; no real client lays an item yet (U-MD10).

## 1. Options for the flat wall branch (the only real choice; live is the same in both)
| | Flat wall See through | + | − |
|---|---|---|---|
| **A (rec.)** | The same call as live: the piece is laid translucent at its `match[3]` spot over the flat wall photo; the flat view glides its camera to frame the spot in the free area, and back on leave | one owner, one geometry, one code path; «the wall photo cut by the same 3 points behind the frame» is literally what shows; cut error = the snap's error | the flat view moves (restored on leave) |
| B | The page keeps the picture in its stage; behind it the wall photo warped by the inverse fit (UV quad from `match[3]`) | the page does not move | a new kit element (a warped image mesh) for one client; two drawings of See through (kit + world); against «one owner» |
| C | B, but the warp drawn by Wall into a RenderTexture handed to the stage | no new kit element | a camera/RT per open item, cost on the tablet; still 2 paths |

## 2. Steps (A; kit/skeleton first, then the world, then Media thins)
1. **Kit rule** (exists: Media `SeeThroughRule`): move it to `Services/Runtime/Ui/Components/Page/ItemSeeThroughRule.cs` (pure, same steps; the first value = token `--ts-cmp-see-through`, not a const). `ItemPageState.SeeThrough` (session) replaces `MediaItemState.SeeThrough`. Tests move: `ItemSeeThroughRuleTests` (Services/Tests).
2. **Token** (exists: number tokens like `--ts-cmp-helper-toward-low`): `--ts-cmp-see-through` 0.5 (placeholder, value in U-WC2-7) in valores.md + theme asset + generated USS; theme_values/token_lint.
3. **World door** (exists: `IWorldStage`): + `WorldGround Ground { get; }` (`Camera` live · `Photo` flat wall shown) · + `bool Sees(string itemId)` · + `IWorldSight SeeThrough(string itemId, Rect from)` (handle: `Amount` set, `Dispose` = back as it was). No Media type in Services: the item goes by id.
4. **Skeleton** (exists: `TsItemPage` Full, `FullKey`, `BackInside`): `ItemId` + `Picture` (data the client hands). See through key + ruler built by the skeleton (TsIconButton `see_through` + TsSlider + ✓, `TsCommandRows.RulerClass`; no new part: one client) in the kind row's first slot when `WorldStage.Current?.Sees(ItemId)`. On: the page goes bare like Full (head ‹ + the ruler capsule; the block hidden), asks `SeeThrough(...)`, the ruler drives `Amount`. **Full ground**: on Full enter `Hold()` (marks inert) and the ground by `Ground`: Camera = clear (today's CSS), Photo or no stage = a `TsGlassSource` behind the stage fed `Picture`, its blurred copy full-bleed (small option on TsGlassSource `ShowBlurred(token)`: 2 clients, Full + MD-321 fill). Leave = dispose (marks live, ground gone). `BackInside` = leave See through, then Full, then the page.
5. **World owner** (exists: `PictureQuadContent`, `group.Lay`, `WorldStackRule` Surface/SeeThrough): `PictureQuadContent.SeeThrough(amount)` option: no frame, shadow nor ghost, alpha = amount, seated `WorldLayerId.Surface` rank `SeeThrough`. `WorldLayer` implements the door: `Items` resolver (id → `WorldItem`, set once by the composition root from MediaService), `Lay(item, PlacingAids.SeeThrough())` = new preset in `SnapAidRule` (Stay, no Handle, no party, guide on, Follow off), Hold while on; flat: `FlatWallView.Frame(rect)`/`Restore()` (glide; Reduce motion = cut). Pure `SeeThroughRule` (Wall/Rules/World): `Offers(record)` = kind picture (then & now included) or animation, **and** a spot (`WorldMediaRule.Spot`) · `Corners(fit, aspect)` · `ErrorCm(match)` = the 4th pair's.
6. **Composition root** (exists: `AppMediaHost`, `WorldLayer` wiring): `layer.Items = id => WorldItem.Of(record, picture)` (`WorldItem.Of` new in Wall/Panel/World: kind, world, fit, picture: then & now = its then picture, animation = its first frame/poster).
7. **Media migration** (thin client): `MediaItemPage` hands `Item.ItemId`, `Item.Picture`; drops `SeeThrough` property, `Through()`, the ruler tick and the piece-tap hook.
8. **Demo**: `WorldStatesDemo.SeeThrough(session, flat)` + `Full(ground)`; ItemPage demo page shows the Full ground with a contain fit (Photo and Camera). ▶ from 1.2.8.
9. **Editor 1.2.8**: «See through» (read only text: who offers it, live/flat, translucency token; ▶ live + flat) · «Full background» (read only: Live = camera, marks inert · Flat wall = the picture blurred). `Wall/Editor/SeeThroughRows.cs`, EditorIndex.json + EDITOR_INDEX.md.
10. **Guards**: `WorldOwnerGuardTests` += a client calling `.SeeThrough(` on world content or seating `WorldLayerId.Surface` outside the owners; kit_lint §22 += `item-page--full` selectors / ground writes outside the kit; planted lines red in both. 4b table row «Superfície» names `PictureQuadContent` for See through (doc_check).
11. **Prints + tests**: sheet `seethrough.jpg` (live + flat See through, Full ground live + flat, 4 looks) within 45 min of step 4; `SeeThroughSceneTests` (AppShell PlayMode, real page on the Panorama), `SeeThroughRuleTests` (Wall EditMode), `ItemSeeThroughRuleTests`, `WorldOwnerGuardTests`.

## 3. Merged or deleted from Media
| Media today | Goes to | |
|---|---|---|
| `Rules/SeeThroughRule.cs` + `Tests/EditMode/SeeThroughRuleTests.cs` | kit `ItemSeeThroughRule` + `ItemSeeThroughRuleTests` | moved (first value from the token) |
| `Page/Pieces/SeeThroughRuler.cs` | `TsItemPage` (key + ruler) | merged, file deleted |
| `KindCommandsRule` `see_through` command | the skeleton offers the key (via `Sees`) | removed; `KindCommandsRuleTests` follow |
| `MediaItemState.SeeThrough` (MediaState.cs) | `ItemPageState.SeeThrough` | moved |
| `PicturePiece.SeeThrough(amount)`, `MediaItemPage.Through/SeeThrough/tick/tap hook` | — | deleted (screen-page fade ends) |
| Full background set by a page | none existed; the skeleton owns it | guard keeps it at 0 |
| `MediaItemPageSceneTests.SeeThrough_…` | `SeeThroughSceneTests` | replaced |
| `ModelPiece.SeeThrough` ("see_through" 3D stage kind) | stays | not this feature |

## 4. Per part: dimensions («do esqueleto» / «feito aqui» / n/a)
| Part | design | code | Editor | data | settings | navigation |
|---|---|---|---|---|---|---|
| See through key + ruler | feito aqui: TsIconButton, TsSlider, TsCommandRows ruler; `--ts-cmp-see-through` | Services/Runtime/Ui/Components/Page | 1.2.8 › See through | n/a (session `ItemPageState`) | `motion.reduce` (no fade) | do esqueleto: a state, not on the path; ‹ leaves it first |
| See through piece | feito aqui: PictureQuadContent option, token alpha; layer Surface/SeeThrough | Wall/Runtime/Panel/World + Rules/World | 1.2.8 › See through ▶ | n/a: reads `match[3]` | `wall.photo` → flat branch (via the flat wall shown) | dispose = world as it was, marks live |
| Full ground | feito aqui: TsGlassSource (blur token), clear over camera | TsItemPage + TsGlassSource option | 1.2.8 › Full background (ro) | n/a | `wall.photo` | do esqueleto (Full) |
| Media client | kit parts only | Media/Runtime/Page | n/a | n/a | n/a | n/a |

## 5. Acceptance (the round's rows, proofs sharpened)
| # | Dimension | Acceptance | Proof | Expected |
|---|---|---|---|---|
| 1 | design | See through live + flat, Full ground live + flat, 4 looks | img: TestEvidence/rounds/U-WC2-6b/seethrough.jpg | looked at vs s6b/s6a, md-23 |
| 2 | code | one owner (PictureQuadContent SeeThrough + `match[3]`); Full asks `IWorldStage`; Media keeps none | test: SeeThroughSceneTests | green; cut error ≤ 4th pair |
| 3 | code | planted client See through / Full ground → red | test: WorldOwnerGuardTests | green, planted red |
| 4 | code | only picture, then & now, animation with a spot | test: SeeThroughRuleTests | green |
| 5 | editor | 1.2.8 rows + index in step | run: python tools/kit_lint.py | green |
| 6 | data | n/a: `match[3]` only | n/a: no data change | — |
| 7 | settings | flat wall shown → flat branch; Reduce motion → no fade | test: SeeThroughSceneTests | green |
| 8 | navigation | ‹ leaves See through, then Full; marks live again | test: SeeThroughSceneTests | green |

## 6. Questions (recommendation taken until answered)
1. Flat branch A / B / C (§1). **Rec. A.**
2. MD-233's ruler vs R10's token: keep the ruler, the token is its first value (MD-233 not revoked). **Rec. keep.**
3. Then & now now offers See through (R10, newer) against U-MD-B1 Q3 («no eye»): newer taken; it shows the «then» picture. Animation: its first frame. **Rec. yes.**
4. «When the picture shrinks»: Full Covers today (U-KIT-ITEM), so the ground shows only where a piece does not cover; Full behaviour is Out. The skeleton sets the ground always; the demo shows it with a contain fit. **Rec. so; a Full pinch-out is another round.**
5. Offered only with a spot (`w:`); an Encaixar kind without one has no key. **Rec. yes.**
6. No See through cell in the §20 sheets: look = the snapped piece + md-23, skin in U-WC2-7 (not a new page or part). **Rec. go on.**
7. `wall.photo` has no `AppSettings` reader (`AppLaunchHost.OwnPhoto` static): the flat branch follows the flat wall shown; AppLaunchHost untouched (782 lines, would be cleaned whole). **Rec. a settings round makes it the reader.**
