# 6.9 · The M3 Wall kit's port map

Every Lab function of the sources this kit covers and every Lab check on them, with its C# home or the reason it stays out, and what
each kit type replaces or adapts in the Unity project. Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/`. C# paths are
under this kit (`Runtime/`, `Tests/EditMode/`). Four of the kit's rules have no Lab source (the faces, the tiled copy, the AR
session, the zones' checks): §6 says where each decision comes from.

## Counts

| | Ported | Not ported | Total |
|---|---|---|---|
| `src/world/geometry.js` functions | 12 | 1 (`wallPath`: a canvas Path2D) | 13 |
| `src/world/zone-plan.js` functions | 8 | 8 (the album's sets and stamps: Album; the hunt: Games; the sound walk: Stories) | 16 |
| `src/world/zones.js` functions | 4 (`zonePlaces` as `WallPlaceFacts`, `zoneNameFrom`, `zonesCutWall`, `zoneMetres`) | 6 (three one-line readers, the Editor's current zone and sub-line, the sound walk's sound) | 10 |
| `src/world/look-away.js` functions | 4 (all) | 0 | 4 |
| `src/world/on-tap.js` functions + `world.js`'s tap | 11 + 3 (round M2: `worldHit`, the click, `placeLookId` for On tap) + 5 (M3·0, L3b-L3c: `tapPictureCrop`, `tapClampFlat`, `tapDepth`'s lift, `tapExit`'s at-once, `tapSpotKeep`'s kept offset, near spot and slide) | the rest (views, measured layout, open and close state, the obstacles' and band's measuring, the detail card: Find's; the file has 47 functions at `be2ae5b`) | 47 + 3 |
| `src/world/on-tap-compose.js` functions + its 2 page hooks (rounds L2b, L3b-L3e, §12) | 29 (`tapRecipe`, `tapDef`, `tapNeedOk`, `tapNeedFail`, `tapUses`, `tapComposeResolve`, `tapOptionWhy`, `tapCascade`, `tapOver`, `tapRecipeOf`, `tapPlanFor`, `tapEnv`, `tcpRamp`, `tcpBunchK`, `tcpBunchFit`, `tcpTiesDraw`'s tie points, `tcpTieAt`, `tcpJoint`'s tie, `tcpRampTone`, `tcpScrimFit`'s alpha and stops, `tcpFit`'s row and clear picture, `tcpCrosses`, `tcpRoute`, `tcpBez`, `tcpCoil`, `tcpLinePts`, `tcpArc`'s geometry, `tcpIdle`, `tcpHeld`) + `world.placeMarker`, `effects.loopsTaken` | 18 (the drawing: `tcpClass`, `tcpBtn`, `tcpWords`, `tcpPic`, `tcpSub`, `tcpBunchItems`, `tcpPieceHtml`, `tcpRow`, `tcpBody`, `tcpFloatHtml`, `tcpIn`, `tcpPicturesFit`, `tcpScrimPixels`, `tcpPathD`, `tcpLineSvg`, `tcpIdleApply`; `tapModelBox`, `tapHasRegion`: the host's) | 47 |
| `src/core/effects.js` frame guard (round L2b) | 3 (`frameGuardStep`, `effectGuardForm`, `EFFECT_GUARD_ORDER`) + the 2 idle looks + `D.app.effectPolicy.guard` | 1 (`effectGuardTick`: the host's frame loop) | 4 |
| New rules with no Lab source (2026-12-01) | the device tier (`DeviceTierRule`, §12.1): **moved to the M2 Services kit on 2026-12-02** | | |
| `src/world/wall-life.js` functions | 8 (`lifeStates` without a moment's parts) + `lifeUses` partly | 16 (the drawing: 11 template functions and 3 avoid boxes; the anchor's shape and in-view test: the host's) | 25 |
| `src/core/effects.js` data (M2 ported its rules) | the 17 Wall Life looks (fixture), `EFFECT_KINDS["wall life"].knobs` + `EFFECT_LABELS` + `LOOKS_RANGE` as `WallLifeLookRule.Knobs`, `D.app.effectPolicy` as `EffectPolicy`, `D.wall.onWall` and a place's `world.onWall` as `EffectUse` | the other kinds' looks (2.4's marker looks, the card's: their blocks) | |
| Lab data | `D.wall.plane` (`WallPlaneData`), `D.wall.zones` (`ZoneData`), a shape (`WallShape`), `D.app.onTap` (`OnTapSettings`: buttons, media, found, line_cm, recipe, compose), `TAP_PARTS`, `TAP_RECIPES`, `TAP_STYLE_RECIPE`, `TAP_DECL`, `TAP_TAGS`, `TAP_ACTS`, `TAP_ROW_MAX`, `TAP_SIDES`, `TAP_SCALE`, `LOOK_STATES`, `LOWER_HOLD_S`, `ZONE_CUT.names_max`, `LIFE_FIRE_TTL` | `ZONE_FINDS_LAB`, `ZONE_STORIES_LAB`, `ZONE_SOUNDS_LAB`, `ZONE_NAMES_LAB` (the Lab wall's content; its finds are the tests' fixture), `LONG_WALL` (Lab only) | |
| Lab **Node** checks (test13e ×20, test12o [look] ×2) | **9** (test13e's [cut] ×5, two of its find-grouping clauses; test12o [look] ×2) | **13** (test13e's sets and stamps ×7: Album; its hunt ×5 and setup: Games) | **22** |
| Lab **browser** checks with a pure kernel | **18** kernels (test11w [tap] ×4, [life] ×3, [regress] ×1; test12q [onwall]; test12r [spot]; test12b [ontap] ×2; test15n [compose], [recipes], [fallback], [idle], [turn], [guard]) + the L3b-L3e pieces exported directly from the Lab's own functions (bunch, ramp, depth, crop, clamp, row, exit) | the real clicks, the drawing, the labels → Phase B scene flows | |
| New rules with no Lab source | the faces, the tiled copy, the AR session, the zones' checks, the Calm migration (M2 decision 11) | | |
| NUnit tests in the kit | **112** in 17 fixtures (M3·0, 2026-12-03; the device tier's 4 moved to the M2 Services kit) (+ `LabWallFixture`, `PanoramaFixture`, `LabSpotExpected`, `LabComposeExpected`; the Design System kit's `LabActionsFixture`) | | |

Rule types: 25 (`WallShapeRule`, `WallUnits`, `WallFaceRule`, `WallSectionRule`, `WallZoneRule`, `WallCopyRule`, `ArSessionRule`,
`LookAwayRule`, `OnTapRule`, `OnTapSpotRule`, `OnTapComposeRule`, `OnTapRouteRule`, `OnTapArcRule`, `OnTapFacingRule`, `OnTapIdleRule`,
`WallLifeLookRule`, `WallLifeTriggerRule`, `WallLifeDirector`, `EffectGuardRule`; M3·0: `OnTapBunchRule`, `OnTapScrimRule`, `OnTapDepthRule`, `OnTapPictureRule`, `OnTapRowRule`, `OnTapExitRule`; `DeviceTierRule` moved to the M2 Services kit) and the `OnTapDecl` table. Wall records (`Runtime/Records`,
8 files, 76 types by a grep on 2026-12-03: the rules' inputs, outputs and memories) plus `WallTile` beside its rule. Data records: 4 files, 16 serialisable classes
(`WallPlaneData`, `WallFace`, `WallKnot`, `WallShape`, `ZoneData`, `WallLifeDocument`, `EffectDefinition`, `LookForm`, `EffectUse`,
`EffectPlacement`, `EffectPolicy`, `EffectGuardPolicy`, `OnTapSettings`, `TapComposeCells`; `DeviceTierPolicy` and `DeviceTierDef` moved to the M2 Services kit as Services records) and 2 constant tables (`ZoneKinds`, `LookForms`).

Reused, never duplicated: M2's `ScopeCell` (every name, story and knob list), `MotionRule` and `EffectGateRule` (the still and the
reachable Calm), `EffectKinds` (cues, the kind's motion), `EffectLookFacts` / `EffectUseFacts` / `EffectBudgetRule` (the budget),
M2's `WallPlane` (`WallUnits.MediaPlane`); the WallTime kit's `TimeTag` (a use's When) and `TimeTagRule` (the host's When, in the tests).

## 1 · `src/world/geometry.js` → `Rules/Geometry/WallShapeRule.cs`

| Lab | C# |
|---|---|
| a shape `{type, knots, default_corner}` | `WallShape` (Data) with `WallKnot`; types polygon, path, points, plus **point** (a named part's `at`) and **rect** (a zone's two corners) |
| `wallCorner` | `Corner` |
| `wallShape` | `Outline` → `WallOutline` (points, closed, seg, mids); `KnotPoints` for a rect's four corners and a point's spot |
| `wallLen`, `wallArea`, `wallOffset`, `wallSlice`, `wallWindow`, `wallPointAt`, `wallBox` | `Length`, `Area`, `Offset`, `Slice`, `Window`, `PointAt` (→ `WallPointAt`), `Box` (→ `WallBox`) |
| `wallSimplify`, `wallRound` | `Simplify`, `Round` |
| `wallInside` | `Inside` |
| `wallPath` | **not ported**: a canvas Path2D. Unity draws a shape as a SplineContainer or a line renderer |
| the Lab's `pxcm` argument (units a cm) | `unitsPerCm` (`WallUnits.UnitsPerCm`) |

## 2 · The units: `rtWall`, `rtScaleOk`, `routeMetres`, `zoneMetres`, `ssUnitsPerM` → `Rules/Units/WallUnits.cs`

| Lab | C# |
|---|---|
| `D.wall.plane {w, h, pxcm}` | `WallPlaneData {w, h, cm_per_unit}` (cm_per_unit = 1 / pxcm; `WallUnits.FromLab`), plus `scale_verified` and `measured_m` (the Lab's `D.wall.scaleOk` and Real length) |
| the inline `x * pl.pxcm` reads | `ToCm`, `ToUnits`, `UnitsPerCm`, `WidthCm`, `HeightCm` |
| `rtWall().lengthM`, `.verified` | `LengthM` (the measured length once verified, else the photo's), `PhotoLengthM`, `Verified` |
| `zoneMetres`, `routeMetres` | `Metres(x0, x1)`, `MetresAt(x)` |
| `ssUnitsPerM` | `UnitsPerM` |
| the route pointer's "no distance until verified" | `ShownMetres` (null until verified) |
| M2's `WallPlane` (the media rules' plain input) | `MediaPlane` (built here, not duplicated) |

## 3 · `src/world/zone-plan.js` and `src/world/zones.js` → `Rules/Sections/`

| Lab | C# |
|---|---|
| `ZONE_CUT.names_max` | `WallSectionRule.NamesMax` (`edge_min` is read by no rule: not ported) |
| `sectionsForLength` | `WallSectionRule.ForLength` (JavaScript's half-up rounding) |
| `zonesCut` | `WallSectionRule.Cut(n, fromX, toX, places)` → `CutBand` (edges and spots to 0.1 unit) |
| `zoneSectionName` | `WallSectionRule.Name(own, fromPlaces, fallback)` (cells) |
| `zoneNameFrom` (zones.js) | `WallSectionRule.NameFrom` (each language joined by " · "; a place with no name there reads as its id) |
| `zoneSections` | `WallSectionRule.Sections` → `WallSection`: **the band is the zone's own shape** (§9) |
| `zoneSectionOf` | `WallSectionRule.SectionOf` (a gap is no section; a band holds its right end when a gap follows) |
| `zonesCutWall` (zones.js) | `WallSectionRule.Recut` (the sections replaced; story and standing spot kept by id; the finds kept after them) |
| `zonePlaces` (zones.js) | `WallPlaceFacts` (the host fills it from POIData) |
| `zoneMid`, `zoneFinds`, `zoneFindOf` | `WallZoneRule.Mid`, `Finds` (→ `WallFind`), `FindOf` |
| `zoneById`, `wallSections`, `wallFinds` | **moot**: one-line readers of `D.wall.zones` (the host's list) |
| `zoneMetres` | `WallUnits.Metres` (§2) |
| `zoneCur`, `zoneSub` | **not ported**: the Editor's current zone and its sub-line (3.2's rows) |
| `zoneSetsOf`, `zoneSetState`, `stampOf` | **not ported**: the album's sets and stamps (Album domain, M9+), which read `Sections`, `SectionOf` and `Finds` |
| `huntFinds`, `huntSettled`, `huntRung` | **not ported**: the hunt (Games domain, M9+) |
| `walkWeights`, `walkGain`, `zoneSoundOf` | **not ported**: the sound walk (Stories domain, M4-M7), which reads `Sections` |
| the Panorama's `tools/validate.py` checks | `WallZoneRule.Problems` (a place in no section, the places' order complete and once each) plus: ids, kinds, a section with no band, a find with no tag or box, a zone outside the wall, overlapping sections |
| a tap on a detail (the rest view's photo, the hunt's tap) | `WallZoneRule.ZoneAt` (the smallest zone of the kind holding the point) |
| place_order (wall.json) | `WallSectionRule.WestToEast` (a default order; the Panorama's is exactly it) |

## 4 · `src/world/look-away.js` → `Rules/Session/LookAwayRule.cs`

| Lab | C# |
|---|---|
| `LOOK_STATES`, `LOWER_HOLD_S` | `LookState`, `LookAwayRule.LowerHoldS` |
| `lookAwayStep(prev, inp, cfg)` | `LookAwayRule.Step(LookAwayStatus, LookAwayInput, LookAwayConfig)` (cfg = App policy's Comfort, `app.policy.comfort`) |
| `stageNeedsWall`, `lookAwayWaits`, `lookAwayTied` | `StageNeedsWall`, `Waits`, `Tied` |
| `inp.tracking` | `ArSessionStep.WallSteady` (§6: relocalising counts as lost, as _4.3 F1 says) |

## 5 · `src/world/on-tap.js` and `src/world/world.js`'s tap → `Rules/OnTap/OnTapRule.cs`, `OnTapSpotRule.cs` (round M2, 2026-12-01)

| Lab | C# |
|---|---|
| `TAP_TAGS`, `TAP_ACTS` | `OnTapRule.Tags` (→ `TapTag`), `Acts` (→ `TapActs`), `TagOf`, `ActsOf` |
| `D.app.onTap.buttons`, `.media`, `.found` (`{action, icon, word}` over `actionDef`) | `OnTapSettings.buttons`, `media`, `found` (Services' `ItemRef`, `_6.13`) |
| `D.app.onTap.line_cm` | `OnTapSettings.line_cm` (the float's Facing and Line are the composer's parts: §12) |
| `TAP_ROW_MAX` | `RowMax` (5), `ButtonsSpec`, `MediaSpec`, `FoundSpec` (`ItemListSpec`) |
| `tapItems` | `_6.13`'s `ItemListRule.Resolve` (no copy here) |
| `tapMedia` | `Media(place, settings, registry)` |
| `tapButtons` (the media slot: one medium's button, else Media and its chooser; `.slice(0, TAP_ROW_MAX)`) | `Buttons(...)` → `OnTapRow` (`Buttons`, `Hidden`, `Problems`), `TapButton.Slot` / `.Media` |
| `tapDockHtml`'s `tapItems(D.app.onTap.found, p)` | `Found(...)` |
| `actionDef("media", {offers: tapMedia(p).length > 0, stays})` | `MediaSlot(settings, registry, run)` |
| an action's `offers(p)` reading the place's card | `OnTapPlace.Facts` → `Context()` (`ActionContext`) |
| `wrTapList`'s warnings (`editor/world-rows.js`) | `Problems(settings, registry)` |
| `tapPaint`'s `onWall = !lift && plan.facing !== "phone"` | `FloatPlacementOf(plan's Facing, lifted)` → `TapFloatPlacement` |
| `on-tap-compose.css`'s line entrance (drawn, but a Spring or Pencil shown; `fx-calm` still, `fx-reduced` fade, `fx-still`) | `LineEntrance(plan's Line, form)` → `TapLineEntrance` |
| `TAP_SIDES`, `tapSpotSolve` | `OnTapSpotRule.Sides`, `Solve` → `TapSpot` |
| `tapNear`, `lbHit` (`labels.js`), the solver's `free` | `Near`, `Hit`, `Free` |
| `tapBand` (its numbers) | `SpotBand.Of(screen, touch target, space-4, nav bar height)` |
| `tapReachPx`, `ui.tap.spot.cm` | `ReachPx(lineCm, pxPerCm)`, `LengthCm` |
| `TAP_SCALE` | `Scale(zoom)` |
| `tapPaint`'s Facing the phone (the middle where it is seen, kept in the band, the line to its nearest edge) | `Facing(spot, seenMiddle, band, marker)` |
| `tapLookOf` → `placeLookId(p, "on tap")` (world.js) | `LookId(own, level, appDefault)`; the look's values are M2's `EffectResolver` |
| `tapPicture` | `WallCopyRule.CropOf` (§6: the copy is what the crop reads) |
| `tapDocked` | `PlacementOf(fromSearch, inView)` → `TapPlacement` |
| `tapAct`'s soon / card routing, the tag's `data-tapact` | `TagAction`; a button's run is the registry's (`ActionRegistry.Run`), `Stays` keeps On tap open |
| `worldHit` (world.js) | `Hit(candidates, sx, sy, wx, wy, touchTarget)` (the host passes only places shown now: scope and time) |
| the click handler (world.js): `world.tap` first, no tap during a tour, open or close | `Outcome` → `WallTap` |
| `placePresence` (world.js) | `TapPresence` on each `TapCandidate` (the host's: the place's own, else its level's layers) |
| the 10 px tap (BLOCKS_MAP's rule) | **not ported**: one tap rule for the wall and the card (README question 5) |
| `tapObstacles`, `tapFlatBox`, `tapFlatOfRect` | **not ported**: the host measures them (the place's box, the markers, `modelWallBoxes`, the UI's rects projected on the plane) and passes `SpotBox`es |
| `tapLineSvg`, `tapTailHtml`, `tapRowHtml`, `tapBtn`, `tapMediaHtml`, `tapLift`, `tapDockLift`, `tapDockHtml`, `tapPaint` | **not ported**: the view (OnTapView: a World Space panel, the line a LineRenderer, the docked card) |
| `tapOpen`, `tapClose` | **not ported**: the view's state and events (`SelectionEventBus` stays the one selection, §7) |
| `tapDetailOpen`, `tapDetailClose`, `tapDetailHtml`, `tapDetailPaint`, `tapDetailShow` | **not ported**: a detail's summary card from the search (Find domain) |
| retired with the Lab's change: `TAP_BUTTONS`, `TAP_MEDIA`, `D.app.onTap.order` and the media switches, the row's break | `Base`, `MediaButtons`, `BreakAt`, `OnTapSettings.order` and the four switches removed |
| retired with round L2b: `D.app.onTap.placement`, `D.app.onTap.line` (now the composer's Facing and Line parts) | `OnTapSettings.placement`, `line`, `OnTapRule.LineDef`, `LineOf`, `TapLine` removed (never shipped: no migration) |

## 6 · Rules with no Lab source

| Rule | What it decides | Where the decision comes from |
|---|---|---|
| `WallFaceRule` (`Rules/Faces`) | the face a developed x lies on (a gap is none), a point's face cm, every face's frame (a free-standing face starts a chain; a joined one continues the face it joins, turned `turn_deg`, + toward the viewer, Unity's yaw), a point in metres in its chain's frame, the corners and a corner near a point, the faces' checks | _6.0 decision 6 and plan.md 2.3's U trap ("one wall with a developed x and faces[]"); the Panorama kit's `faces[]` (each print its own frame, `panel_x0_cm`; `on_the_u` unknown) |
| `WallCopyRule` (`Rules/Copy`) | a section's tiles (the fewest equal stretches whose pixels with a 2 px bleed fit the cap; edges rounded once, so the pixels add up), the density under a phone tier's cap, a point's tile and uv, the tiles a box reads, the On-tap crop | plan.md 2.3's texture trap (16 384 px, "tiled per section"); the Panorama kit's zone images (22 px/cm, 7920 × 2508); the Lab's `tapPicture` for the crop |
| `ArSessionRule` (`Rules/Session`) | Localising, Tracking, Limited, Lost, Relocalising, Background and the resume; content shown, wall steady, the walk-off at 120 s gone, the resume's gap, the tracking hint | _6.0 section 8 and redteam.md's lifecycle row (the states); _4.3 F1 (Lost: the content fades after 1 s; relocalising waits); _4.5.1 section 4.3 (a walk-off: lost or in the background 2 min; looking away is no interruption); the existing `ImmersalWallTracker` and `IWallTracker` (§7) |
| `WallZoneRule.Problems` | the checks the Panorama's data needs | `_6.5_Panorama_Dev_Wall/tools/validate.py` |
| `WallLifeLookRule.Problems`, `CalmReachable`, `DropUnreachableCalm` | a loop's Calm values never play: the build names them, the Editor's migration writes Calm "still" | M2 decision 11 ("M3's data drops the unreachable Calm values") through M2's `EffectGateRule` |

## 7 · `src/world/wall-life.js` → `Rules/WallLife/`

| Lab | C# |
|---|---|
| `lifeUses` | partly: `WallLifeLookRule.LifeUseOf` builds what the director reads of one use (its trigger, showcase, the gate's still, its run, its knobs); gathering the wall's and the places' uses is the host's |
| `lifeTrigger`, `lifeShowcase`, `lifeRunLen` | `WallLifeTriggerRule.Trigger` (→ `LifeTrigger`), `Showcase`, `RunS` (cm and seconds; particles cross their **span**, §9) |
| `LIFE` (run, showUntil, fire), `lifeReset` | `LifeDirectorState` (`Runs` → `LifeRun`, `Fires` → `LifeFire`, `ShowUntil`), `Reset` |
| `LIFE_FIRE_TTL`, `lifeFire` | `WallLifeDirector.FireTtlS`, `Fire` |
| `lifeRand` | the injected `Func<double>` (tests own the draw) |
| `lifeStates` | `WallLifeDirector.Step(state, uses, ctx, random)` → `LifeUseState` per use: the suspend, the When, the place's time, a step's moment, the spotlight, the loop slots and their cap, reveal, focus, stand, still, the due runs, a guest on a card |
| `lifeStates`' `LIFE.show` (a moment's parts together, round P10.8) | **not ported**: the Stories domain's moments (M4-M7) own the moment's runner |
| `lifeNow` | the `LifeUseState` list itself; `Playing` is test11w's count |
| `lifeShape`, `lifeInView` | **not ported**: the host (the anchor's shape and whether it is on the screen: `LifeUse.InView`) |
| `lifeAvoid`, `lifeOfferBoxes`, `lifeAvoidK` | **not ported**: the avoid boxes are drawing (the agent's Spline Animate fades its sprite inside one) |
| `lifeDraw`, `LIFE_LOOKS`, `lifeGlow`, `LIFE_ART`, `lifeRepaint`, `lifeFlat`, `lifeHinged`, `lifeAgent`, `lifeParticles`, `lifeShip`, `lifeCarriage`, `lifeWalkers`, `lifeGuest` | **not ported**: the templates are prefabs (PSD Importer + 2D Animation, ProBuilder slab, Spline Animate, Particle System, UI Toolkit guest) |
| `D.effects.looks` (kind "wall life"), `EFFECT_KINDS["wall life"].knobs`, `EFFECT_LABELS`, `LOOKS_RANGE` (src/editor/looks.js) | `EffectDefinition` records (wall-life.json); `WallLifeLookRule.Knobs` (→ `LookKnob`: key, word, type, range, the templates that read it), `Parts`, `KnobOf` |
| a look and a use as the effect rules read them | `WallLifeLookRule.Facts`, `FormOf`, `UseFacts` → M2's `EffectLookFacts`, `EffectFormDecl`, `EffectUseFacts` |
| `D.app.effectPolicy` | `EffectPolicy` (Data, 1.5); its `loops` is `LifeContext.Loops`, its `tour` "dim" is `LifeContext.Spotlight` |

## 8 · The Lab's checks

| Lab check | NUnit |
|---|---|
| test13e [cut] C5's arithmetic | `WallSectionRuleTests.ForLength_*` (+ the Panorama's 9) |
| test13e [cut] the Lab wall in 4; each named, cards first; the right end in the last band; 8 bands, never under 1 | `Cut_TheLabWallIn4_*`, `Sections_InWallOrder_*` |
| test13e [sets] eight finds from ten zones; [hunt] a find accepts any matching zone | `WallZoneRuleTests.Finds_*` |
| test13e [sets] ×4, [stamp] ×3 | **not ported**: Album (M9+) |
| test13e [hunt] ×5 (Quick's first 6, the forms, the pattern, Find it's hold, the ladder) and [setup] | **not ported**: Games (M9+) |
| test13e MUTATE cut (the names ignore the cards first) | mutation S2 |
| test12o [look] ×2 | `WallSessionRuleTests.LookAway_TheFiveStates_*`, `LookAway_TheReturnOnlyInTheDeadZone_*` |
| test12o MUTATE look (the grace ignored) | mutation L1 |
| test12o [leash], [spring], [stage] | **not ported**: the tour's balloon and stage (Guide, M4-M7) |
| test11w [regress] corner smoothing rounds an outline | `WallShapeRuleTests.Round_*` (mutation G12) |
| test11w [regress] the wall to the phone and back | **not ported**: the Lab's camera projection (Unity's camera) |
| test11w [tap] a click on a point opens its look; a click on the empty wall closes it; a Story click is the card's; the Arched gate's level look (kernels) | `WallOnTapRuleTests.Hit_*`, `Outcome_*`, `AComingSoonPlace_*`, `TheLook_*` |
| test11w [tap] a drag opens nothing | the one tap rule (README question 5) |
| test11w [life] App policy at 3 and at 1, then a use waits; Calm and Reduced still every loop; Reduced shows the night facade at once (kernels) | `WallLifeDirectorTests.Policy_*`, `Still_*` (mutations D1, D14) |
| test12r [spot] the loops outside the told place pause (kernel) | `WallLifeDirectorTests.Spotlight_*` |
| test12q [onwall] the ship at the quay at the word, through the director (kernel) | `WallLifeDirectorTests.AStepsMoment_*` (mutation D8: test12q's MUTATE "a step's moment never fires") |
| test12b [ontap] 8 buttons wrap (kernels) | **superseded** by test15j [row] (one row of at most 5; round M2) |
| test15j [row]: Story · Guide · Save · Media in one line, Media's chooser, a medium from it, one medium's own button; a new action from the registry plays; a 6th button warns, the phone shows 5 (kernels) | `WallOnTapRuleTests.TheRow_*`, `TheMediaSlot_*`, `ANewActionFromTheRegistry_*`, `ASixthButton_*` (T11: its MUTATE row, the media flattened into the row) |
| test15j [world]: beside its place, its line from the marker, clear of its place, markers, model, search and bar, within Line at most; 20 cm: docked; Placement Facing the phone; Line None (kernels) | `WallOnTapSpotRuleTests.*` (on the Lab's own `tapSpotSolve` answers; P1: its MUTATE world, the solver blind to obstacles), `WallOnTapRuleTests.TheFloat_*`; the Line and Facing are composer parts (test15n, below) |
| test15j [enter]: the float rises, the buttons pop one after another, the line draws; Calm: the line still; Reduce Motion: a fade (kernels) | `WallOnTapRuleTests.TheLinesEntrance_*`; the presets: `_6.13`'s `EnterExitPresetRuleTests` |
| test15j [reach] (measured, printed) | the host's: the share of places with a free spot, from `OnTapSpotRule.Solve` on the Panorama at the device session |
| test11w [draw], [labels]; test12q's scenes; test13q, test13r (the long wall) | the drawing, the Editor's words, the scenes (M4-M7) and the Lab-only long wall: Phase B scene flows or not at all |
| M2 test11v [build] (`EffectBudgetRule`) on M3's data | `WallLifeLookRuleTests.TheWallsAndThePalacesUses_WithinTheBudget25_*` |
| test15n [compose]: every pickable Body × Layers × Picture × Buttons place × Line × Sub-buttons × Lift, every recipe, both roles (the resolver's part; the drawing's measures are Phase B's) | `WallOnTapComposeRuleTests.EveryPickableCombination_*` (2 903 040 plans at 390 and 844 pt: the body kept, no need broken on a used part, every change named once, the Lab's own answers by digest), `NoPick_EverChangesTheBody_*` |
| test15n [looks] `ontap_recipes`, `ontap_matrix` | the drawing (Phase B prints); every option's resolution: `EveryPickableCombination_*`, `TheRegistriesAndRecipes_*` |
| test15n [fallback]: the named warnings; 2.7's picks Arc + Hide → Show (the recipe's), Back to the recipe (kernels) | `TheNamedWarnings_*`, `TheCells_*`, `NoOptionWorks_*` (K1: its MUTATE, Line None loses its need) |
| test15n [recipes]: the 12 round-trip; one Recipe pick sets every part | `TheTwelveRecipes_*`, `TheCells_*` |
| test15n [idle]: rest centres hit at 8 phases, at most 4 pt, held while pressed and 1 s after, Calm half, Reduced still, one loop slot (kernels) | `WallEffectGuardTests.TheIdle_*`, `WallLifeDirectorTests.LoopCap_*` (the slot); the hit at rest is the view's (`TapIdle.MaxMovePt` grows it) |
| test15n [turn]: at 45 deg the plaque hinges 15 deg on its near edge, seen at 30 | `WallOnTapGeometryTests.TheHinge_*` (H1) |
| test15n [guard]: 2 s over 33 ms one step, 10 s under back; lowest first; 3 steps: the idle's Calm | `WallEffectGuardTests.TheGuard_*`, `TheGuardsFloors_*`, `TheIdle_UnderTheGuardsThirdStep_*` |

## 9 · What the kit replaces or adapts in the Unity project (read only, 2026-11-30)

A grep of `Assets/` (Wall, Find, Card and the rest) found none of the kit's type names in use; `TapOutsideDismissal.TapOutcome`
(Card, nested) made the kit name its tap answer `WallTap`. `WallPlaneData` is named apart from M2's `Services.WallPlane`.

| Today in `Assets/Framework/` | With M3 |
|---|---|
| `Wall/Runtime/Data/WallConfigData.cs`: no plane, faces or zones; `immersal_map_id` one per wall | **adds** `WallPlaneData`, `WallFace` (wall.json's `plane`, `faces`) and `ZoneData` (zones/) through the M1 data split's records; each face's `map` replaces the one `immersal_map_id` (one map per print, _6.5 section 6) |
| `Wall/Runtime/Data/WallConfigData.cs` `POIData.position` (`PositionData {x, y, z}`: a 3D point in the wall root) | **adapts**: on a wall with a plane, x and y are wall units and z is 0; `POIPositionResolver.TryResolvePosition` asks `WallFaceRule.Position` when the wall has faces, and keeps today's 3D read for the LivingRoom (a room, no plane). A place's regions become `List<WallShape>` on POIData (place.schema.json regions) |
| `Wall/Runtime/Rules/WallAxisRule.cs` (the wall's axis fitted through the POIs' 3D positions; "along the wall" for the locator, neighbours and next along the wall) | **adapts**: on a wall with a plane "along" is the developed x itself (`WallPlaceFacts.X`, the U included), so `WallAxisRule.Places` keeps the LivingRoom and a plane wall orders by x (`WallSectionRule.WestToEast`) |
| `Wall/Runtime/Tracking/ImmersalWallTracker.cs` (`failureThreshold` 10 failed localisations → `OnTrackingLost`) | **replaced in part**: the tracker reports each success (`ArSessionInput.Localised`); the session host passes the device's tracking (AR Foundation) and the app's focus; `ArSessionRule` decides Lost, Relocalising and Background; the failure count retires (README question 4) |
| `Wall/Runtime/Tracking/IWallTracker.cs`, `IArWall.cs` (`IsLocalised`, `LocalisationChanged`) | **stay** as the tracker's and the placement's ports; `IArWall.IsLocalised` reads `ArSessionStep.WallSteady`, `WallSession` shows the markers on `ContentShown` |
| `Wall/Runtime/Session/WallSession.cs` `HandleWallLocalised` (spawns on the first lock) | **stays**; the first lock is `Localising → Tracking`; a later loss no longer needs a respawn |
| `Wall/Runtime/Markers/World/MarkerSelectable.cs` → `SelectionEventBus.Select` → `Card/Runtime/Sheet/Screen/PoiCardHost.Show` (a marker tap opens the card at once) | **adapts**: a tap goes through `OnTapRule.Hit` (points and now regions) and `Outcome`; Open selects the place (`SelectionEventBus` stays the one selection) and shows its On-tap look; the card opens from the tag's or Story's `card` action (README question 6) |
| `Card/Runtime/Rules/Sheet/CardTapRule.cs` (`IsTap`: 2 % of the screen height, 0.35 s) | **moves down** to Wall as the one tap rule the wall and the card read (README question 5); `ShouldDismiss` stays the card's |
| `Wall/Runtime/Selection/SelectionHighlightController`, `ZoomOnSelectController`; `Find/Runtime/Screen/Minimap/MinimapView`, `Results/ResultsListView` | **stay**: they listen to `SelectionEventBus` |
| `Card/Runtime/Sheet/TapOutsideDismissal.cs` | **stays** (the card's double tap); the wall's empty tap closes On tap first (`WallTap.Close`) |
| Wall Life | **new**: nothing in `Assets/` (no EffectDirector, no wall looks); the marker effects (`EffectDefaults`, `Marker*Effect`) are M2's marker effect looks, not Wall Life |
| the wall copy | **new**: nothing in `Assets/` tiles a wall picture today |

## 10 · M3 parts left out of this kit, and why

- **The views and runners:** the session host (a MonoBehaviour over ARSession, the tracker and `OnApplicationPause`), the director's host (it gathers the uses, fills each `LifeUse`, keeps the state and plays the templates), OnTapView, the markers' and regions' drawing, the strip. They read these rules.
- **The Editor rows** (no drawers, cited in README §3): 3.1.2's scale and faces, 3.2's zones and the cut, 3.1.5 and 3.3.5's uses, 5.2's looks, 1.3's On tap, 1.5's policy and comfort.
- **A moment's parts playing together** (`LIFE.show`) and the scenes' plans (test12q [rules]): the Stories domain's moments and Timeline acts (M4-M7).
- **The 22 m fixture's generator** (plan.md App. B): it needs the museum's measurements of the U (faces, corner distances); the kit's rules take them as data, and its tests run on the Panorama's real three prints and a 24 m U of the right shape.
- **The marker layout at a corner** (a marker spanning two faces): `CornerNear` says when; how the marker bends or picks a face is the markers' view, measured at the slice.
- **Places' numbers, topic rank, caption anchors, the condition scale, under the river** (plan.md's M3 list): small rules of their own Editor rows (2.3, 2.6, 3.1.5), left for M3's builder; none is in `PROTOTYPE_STRUCTURE.md` as a pure module.
- **The Lab's long wall** (`world/long-wall.js`): Lab only by its own header (the real wall is long already).

## 11 · Findings and deliberate differences

- **A section's band is its own shape.** The Lab stores a section's right edge only (its left is the band before's). The Panorama's three print zones leave gaps (212.2-492.2, 1003-1323, 1707.7-2067.7 of 2393.4 cm), so the kit reads both edges from the zone's rect; a band holds its right edge when a gap follows. A cut still lays bands edge to edge (README question 3).
- **The zone schema's knots are pairs** (`[[x, y], ...]`), which JsonUtility cannot read; place regions use `{x, y}` objects. The kit uses one `WallShape` for both (README question 2).
- **The Panorama is 9 sections by C5**, not 8: 23.9 m at 2.8 m is 8.55, half up.
- **Particles crossed the whole wall** in the Lab (`(pl.w + 60) / speed`): on the 1.7 m Lab wall about 6 s, on the 23.9 m panel about 80 s. The kit crosses the use's box, else its section (README decision 5).
- **The Library's ranges excluded the Lab's own looks:** `speed_cm_s` started at 5 (the ships 1, the carriage 2, the walkers 2.5 cm/s) and `size_cm` at 2 (the lanterns 1.6). The kit starts them at 0.5 and 1. The lanterns' `flicker` and `flicker_hz` were in no kind's knob list: declared. The ranges the Lab lacked (`period_s`, `flow_cm`, `palette_lock`, `cross_s`, `vol`, `flicker`, `flicker_hz`) are PROPOSED.
- **Six Lab looks carry unreachable Calm values** (the ships, the two flows, the lanterns, the carriage, the walkers): M2 decision 11's migration writes their Calm as still; the map layer, the 3D rise and the repaints keep theirs (a transition plays at Calm).
- **The Panorama kit's Paco** writes its ships' cue as `tour_step` and its layers' When as `"years:..1755"`; the Lab's (and M2 decision 10's) cue is `step` and a When is a TimeTag list (README question 10).
- **The panel's height:** 113.6 cm measured (8 tiles of about 14.2 cm), 114 cm in the prints, the rectification and wall.json. The fixture keeps 114 for the plane (README question 9).
- **Floats against doubles:** the data's positions are floats (JsonUtility); a face's and a section's edges hold what lies within 0.001 of them (`Slack`), so 1707.7f + 360 still holds 2067.7.
- **Rounding:** every half-up rounding is JavaScript's (`Math.Floor(x + 0.5)`), not .NET's banker's rounding.
- **Seen failing once:** 244 mutations (README §8: the composer's 50, the device tier's 13 and T21-T24 run on the new code); before that 181 mutations in `_compile_check/mutate.py` since the On tap update (README §7: T and P re-run on the new code); first 156 (G, U, F, S, Z, C, A, L, T, W, R, D), the Lab tests' `MUTATE` twins among them; README §5 has the result.

## 12 · `src/world/on-tap-compose.js` and `core/effects.js`'s frame guard → `Rules/OnTap/`, `Rules/WallLife/EffectGuardRule.cs` (round L2b, 2026-12-01; brought to L3b-L3e by M3·0, 2026-12-03, from the committed Lab `be2ae5b`)

| Lab | C# |
|---|---|
| `TAP_PART_ORDER` (14, Body first) | `OnTapComposeRule.Order` (and the part keys `Body` … `Idle`, with `Tint` and `Lift`); `AllUses` (`TAP_ALL_USES`) |
| `TAP_PARTS` (14 registries, 63 Defs `{key, name, unity, cost, needs, uses, unused}`), `TAP_PLATES`, `TAP_NOT_BALLOON`, `TAP_HAS_BODY` | `OnTapComposeRule.Parts` → `TapPart` (`Key`, `Name`, `Help`, `Options`) → `TapPartDef` (`Key`, `Name`, `UnityPath`, `Cost`, `Needs`, `Uses`, `Unused`; `TapPartDef.Body(…)`) → `TapNeed` (`PartIn`, `PartNot`, `AnyOf`, `EnvMin`, `EnvEq`; `Why`, `Yields`) |
| `TAP_RECIPES` (12, each with its `focus`), `TAP_STYLE_RECIPE` (premium `fan`) | `OnTapComposeRule.Recipes` → `TapRecipe` (`Focus`), `StyleRecipe`; both in `Registry` (`TapComposeRegistry`: a test may pass its own) |
| `tapRecipe`, `tapDef` | `Recipe(key)`, `Def(part, key)` |
| `tapNeedOk`, `tapNeedFail` (noEnv), `tapUses` | `NeedOk`, `NeedFail(def, plan, env, noEnv)` (`TapEnv.Get`: an unknown number is NaN, it fails; `TapEnv.Flag`: an unknown flag is null, it passes), `Uses(plan, part)` |
| `tapComposeResolve(recipe, over, env)` (no fallback chain; `unused`) | `Resolve(recipe, over, env, registry)` → `TapPlan` (`Recipe`, `Parts`, `Warnings` → `TapComposeWarning`, `Unused`) |
| `tapOptionWhy(part, key, plan, env)` | `OptionWhy(part, key, plan, env)` → the Editor's greyed popup entries (`GenericMenu.AddDisabledItem` with the reason) |
| `tapCascade(recipe, over, env)` → `{over, changes}` | `Cascade(recipe, over, env)` → `TapCascade` (`Over`, `Changes` → `TapCascadeChange`): only a Body or Recipe pick, one Undo group, the changes in the drawer's note |
| `tapRecipeOf(p, ctx)` (the place's, its level's, the app's) | `RecipeOf(settings, style, mode, placeTap, levelTap)` (`POIData.tap`, `HierarchyLevelEntry.tap`: the builder's fields, M3d) |
| `scopeDeclare("D.app.onTap.recipe", "design", …)`, `D.app.onTap.compose.<part>` | `OnTapSettings.recipe`, `compose` (→ `TapComposeCells {part, cells}`); `RecipeDef`, `ComposeDef(part)` (`KnobDef`s read by `ThemeCellRule`) |
| `tapOver(p, ctx)` (`p.world.tapMarker` wins) | `OverridesOf(settings, style, mode, placeTapMarker)` (an unknown cell is passed on, so the resolver names it) |
| `tapPlanFor(p, ctx)`, `tapEnv()` (`{width, roles}`) | `PlanFor(settings, style, mode, placeTapMarker, new TapEnv(safe-area width in pt, roles told apart), placeTap, levelTap)` |
| `on("world.placeMarker")` | `MarkerOf(plan, open, docked, hasModelOrRegion)` |
| `TAP_DECL` (with `lift_cm`, `lift_max_cm`, `layer_k`, `scrim`, `ramp`, `bunch`, `land_pt`) | `OnTapDecl` (+ `LayerK`, `Scrim`, `Ramp`, `Bunch` → `TapLayerK`, `TapScrimDecl`, `TapRampDecl`, `TapBunchDecl`; `Landscape(bandH)`) (2.7's passive row `global.on-tap.hinge-and-line-widths` reads it) |
| `tcpCrosses`, `tcpRoute`, `tcpBez`, `tcpCoil` | `OnTapRouteRule.Crosses`, `Route`, `Bezier`, `Coil` |
| `tcpLineSvg`'s points (the ring's start, the coil), its widths, ring and x-ray runs; `tcpLinePts` | `Points(a, e, kind, route, model, s, RingRadius(marker, s))`, `WidthPt`, `HaloWidthPt`, `Start`, `Xray`; the SVG itself is OnTapLine's (LineRenderer) |
| `tcpArc`'s geometry (radius `--ts-ontap-arc` 104, the disc 56, its label 24, the side pad 8; the items; the look on the arc) | `OnTapArcRule.Layout(marker, n, band foot, s)` → `TapArc`, `Items(row, ringTurnOpen)`, `OnTapComposeRule.ArcLook` |
| `tapPaint`'s `tapSpotSolve(…, [arc.box])` | `OnTapArcRule.Obstacles(obstacles, arc, modelBox)` → `OnTapSpotRule.Solve` (the arc's box AND the model box: decided) |
| `tapDepth`'s hinge, pivot, the lectern's 9 deg, no lean while hinged | `OnTapFacingRule.Of(yaw, facing, body)` → `TapFacing`, `Lean`; the band refit (`fits()`) is the host's |
| `on-tap-compose.css`'s entrance (Reduced a fade, `fx-still` none, after `--ts-duration-draw` but Fly) | `EntranceOf(entrance, form)`, `EntranceAfterLine`; the tweens are OnTapView's (UiMotion presets, the keyframes' values in the CSS) |
| `tcpIdle` | `OnTapIdleRule.Of(look, gated form, half diagonal)` → `TapIdle` (`MaxMovePt`: the hit area's pad at rest) |
| `tcpHeld`, `TAP_DECL.idle_hold_s` | `Held(fingerDown, secondsSinceUp)` |
| `on("effects.loopsTaken")` | `TapIdle.Loops` → `LifeContext.LoopsTaken` (`WallLifeDirector`'s loop cap) |
| `core/effects.js` `idle_bob`, `idle_sway` | `OnTapIdleRule.Looks` (the app library's seed: `EffectDefinition`s of kind "idle"), `LookOf` |
| `EFFECT_KINDS.idle`, `services/motion.js` `"idle"` | **the builder's, in Services** (`Assets/Framework/Services`): `EffectKinds.All` gains `new EffectKind("idle", "Idle motions", "1.3", "app.screens", EffectSurface.Wall, "idle", null, "amp_pt", "tilt_deg")`; `MotionRule.Kinds` gains `new MotionKind("idle", "a small loop on what the visitor opened (On tap's Bob and Sway): Calm halves it, Reduced keeps it still", "play", "play", "still")` |
| `frameGuardStep`, `effectGuardForm`, `EFFECT_GUARD_ORDER` | `EffectGuardRule.Step` (→ `EffectGuardState`), `FormFor`, `Order`, `MaxSteps` |
| `D.app.effectPolicy.guard` | `EffectPolicy.guard` (→ `EffectGuardPolicy`: `budget_ms` 33, `over_s` 2, `back_s` 10; 1.2.5 `app.design-system.motion.frame-guard`) |
| `effectGate`'s `ctx.guard` floor | M2's `EffectGateRule.Gate(look, motion, reduced, floor: EffectGuardRule.FormFor(kind, steps))` (no copy) |
| `effectGuardTick` | **not ported**: EffectDirector's frame loop (`Time.unscaledDeltaTime`, the frame time measured on the device; the Lab fakes it with `ds_frameguard`) |
| `on("effects.guard")` | **not ported**: the host redraws what loops when `Steps` changes |
| `tcpBunchFit`, `tcpBunchK` (rounds L3b, L3c, L3e: the held bunch, the landscape column, the bloom, large text) | `OnTapBunchRule.Layout(coreW, coreH, balloon, land, bigText, buttons, picture, kinds)` → `TapBunchLayout`; the items measured by the view (`TapBunchItem`) |
| `tcpTiesDraw`'s tie points, `tcpTieAt`, `tcpJoint`'s balloon tie | `OnTapBunchRule.TieDistance`, `TieAt`, `Tie`; the ties' drawing is OnTapLine's (a LineRenderer each) |
| `tcpRamp`, `tcpRampTone`, `tcpScrimFit`'s alpha search and its stops | `OnTapScrimRule.KindOf`, `Tone`, `Alpha` (→ `TapScrim`, `Met`), `Stops` (→ `TapRampStop`), `Texture` (1 × 64); baked at import; `tcpScrimPixels` is the importer's mip read |
| `on-tap.js` `tapDepth`'s lift, layers, refits and lean | `OnTapDepthRule.Of(lift, facing, yaw, leanK, leanMaxDeg, pxPerCm, fits)` → `TapDepth`; the shadow quad and the 3D are OnTapView's |
| `on-tap.js` `tapPictureCrop`, `TAP_PIC_UNITS_PX` | `OnTapPictureRule.Crop(placeBox, frameW, frameH, planeW, planeH)` → `TapCrop` (TsMaskedImage's uv rect) |
| `on-tap.js` `tapClampFlat`, `tapSpotKeep`'s kept offset, `TAP_NEAR_MAX`, `TAP_TURN_ROOM`, the slide | `OnTapSpotRule.Clamp(box, band, flat, seen, project, unproject)` → `TapClamp`; `KeptOffset`, `TakeSolved`, `KeepNearPx`, `TurnRoomPt`, `SlideAt` |
| `tcpFit`'s row (tight, then wrap), the words' pad, the clear picture; `TAP_SCALE.fit` | `OnTapRowRule.Fit` → `TapRowFit`, `ClearPicturePt`, `FitScale` |
| `on-tap.js` `tapClose`, `tapExit`; `on-tap-compose.css` `tcpOut` | `OnTapExitRule.Share`, `Scale`, `AtOnce`, `Toward`; the tween is OnTapView's (`motionMs("exit")`) |
| `tcpClass`, `tcpBtn`, `tcpWords`, `tcpPic`, `tcpSub`, `tcpBunchItems`, `tcpPieceHtml`, `tcpRow`, `tcpBody`, `tcpFloatHtml`, `tcpIn`, `tcpPicturesFit`, `tcpPathD`, `tcpLineSvg` (its SVG), `tcpIdleApply`, the pointer listeners | **not ported**: OnTapView (World Space UI Toolkit), OnTapLine (LineRenderer: halo, core, the x-ray pass), the balloon sprite |
| `tapModelBox`, `tapHasRegion` | **not ported**: the host (the model's wall box, the place's presence) |

### 12.0 · Lab rounds L3b-L3e: closed into §12 (M3·0, 2026-12-03)

Every row of the L3b list is ported above (README §8.2) but two, which are the views' and stay the builder's:

| Lab | Unity (the builder's) |
|---|---|
| `markerSelectedLook` (world/world.js), `world.placeSelected` | MarkerView's selected state (fill the category colour, the line's two-tone ring) |
| the kit's `open` state (button, iconButton, chip) | ButtonView / IconButtonView / ChipView `:checked` class (the M2 kit) |

### 12.1 · Effects adapt to the phone (the developer's decision, 2026-12-01; no Lab source) → moved to `_6.8_M2_Services_Kit/Runtime/Rules/Device/DeviceTierRule.cs`

**Moved (2026-12-02):** the device tier is Services' (_6.0 §2: one scale for media, packs and effects). `DeviceTierRule`, its records (`DeviceTier`, `ThermalWarning`, `IThermalState`, `DeviceHint`, `DeviceTierState`) and `DeviceTierPolicy` / `DeviceTierDef` now live in the M2 Services kit (`_6.8_M2_Services_Kit/Runtime/Rules/Device/`, `Runtime/Records/DeviceTierRecords.cs`, `ServicesDeviceTierRuleTests`, mutations DT1-DT14; its README part 5). `EffectPolicy.tiers` here keeps its field, typed by Services. The rule no longer runs the frame guard: the EffectDirector runs `EffectGuardRule.Step` first, then `DeviceTierRule.Step(state, frameMs, dt, thermal, guard.Steps, tiers)`, and every gate's floor is `DeviceTierRule.Floor(state, EffectGuardRule.FormFor(kind, guard.Steps), thermal, tiers)`; `LoopsCap` and `ShowcaseStill` are unchanged. The decisions below stand (question 17 too).


The Lab has no device tiers (its frame time is faked by `ds_frameguard`); the rule is written from the decision. Never a per-device developer setting.

| Decision | C# |
|---|---|
| the start tier from a 3 s warm-up's median frame time; SystemInfo (RAM, GPU class) a hint; the measure wins | `DeviceTierRule.Start(hint, policy)` (the hint's tier while it warms up), `AfterWarmup(hint, frameMs, policy)`, `FromWarmup` (median over `low_ms` 25: Low; under `high_ms` 12: High; else Mid; fewer than `min_samples` 30: the hint), `FromHint` (under 3072 MB or a "low" GPU class: Low; from 6144 MB: High) → `DeviceTier`, `DeviceHint` |
| per tier: loops in view (Low 1, Mid 3, High 5), showcase (Low no), starting form (Low Calm, Mid and High Full) | `DeviceTierPolicy.tiers` (→ `DeviceTierDef {tier, loops, showcase, form}`); `LoopsCap(state, policy loops, policy)` → `LifeContext.Loops`; `ShowcaseStill(showcase, tier, policy)` → ORed into `LifeUse.Still`; `Floor(kind, state, thermal, policy)` → the gate's floor |
| live: the guard drops a form over budget (33 ms for 2 s), restores after 10 s under | `Step(state, frameMs, dt, thermal, policy, guard)` runs `EffectGuardRule.Step` (§12); `Floor` takes its `FormFor` |
| High with headroom (under 20 ms for 30 s): the loop cap +1 up to the tier max | `Step`'s `HeadroomS` and `LoopBonus` (a frame at 20 ms or more restarts the count; over budget or a thermal warning drops the gain) |
| thermal: a port, Adaptive Performance on Samsung, null elsewhere; a throttling warning drops one form until it clears | `IThermalState` (→ `ThermalWarning`: None, Imminent, Throttling), `Warning(port)` (null: None); `Floor` drops one form more (Full → Calm → Still) while it warns |
| the thresholds are defaults in a record, Editor-tunable; device sessions tune the defaults | `EffectPolicy.tiers` (→ `DeviceTierPolicy`: `warmup_s`, `min_samples`, `low_ms`, `high_ms`, `hint_low_ram_mb`, `hint_high_ram_mb`, `headroom_ms`, `headroom_s`, `tiers`); 1.2.5 beside the Frame guard |
| the frame time, the warm-up's clock, SystemInfo, the GPU class lookup, Adaptive Performance's provider | **not ported**: the host (EffectDirector: `FrameTimingManager`'s CPU and GPU frame time, not the vsync interval; `SystemInfo.systemMemorySize`; a GPU class table; an `IThermalState` over `IAdaptivePerformance.ThermalStatus.ThermalMetrics.WarningLevel`) |

**Deliberate differences, and Lab behaviour not ported 1:1:**
- **The elbow past the joint.** The Lab's `tcpRoute` drops the final point when the joint lies within one elbow of the clearance column, so its second elbow ends 16 pt past the joint. The kit runs straight down the column to the joint instead (mutation O12; the test keeps the Lab's other points). Recommended Lab fix: the same.
- **The x-ray is a depth pass in Unity.** The Lab draws the dashes from the points inside the model box, so a straight Direct line (two points) shows none. `OnTapRouteRule.Xray` keeps the Lab's runs (for a flat preview); Unity's `ZTest Greater` pass draws every part behind the model, as the Def's Unity path says.
- **Sway's cap is the exact chord.** The Lab caps the turn at `asin(4 / half)`; a corner then moves `2 · half · sin(tilt / 2)`, up to 0.0003 pt more than 4. The kit caps at `2 · asin(4 / (2 · half))`, so every point moves at most 4 pt exactly.
- **An unknown Recipe cell.** The Lab's resolver takes its first recipe (Plaque) silently. The kit's resolver does the same, but the cell is read through `ThemeCellRule` first: an unknown cell shows the style's own (Playful: Balloon bunch) and `ThemeCellRule.Problems(RecipeDef, …)` names it in the Editor.
- **An unknown Compose cell** would be turned into "recipe" silently by `ThemeCellRule`; `OverridesOf` passes its value on, so the resolver names it as the Lab does.
- **The registries hold 63 options** (14 parts: 10 + 3 + 6 + 6 + 4 + 4 + 7 + 2 + 3 + 4 + 3 + 2 + 6 + 3).
- **No option works:** the part keeps the wanted value and is unused, as the Lab (`NoOptionWorks_*`); the fallback chain is gone.
- **`TapScrim.Met`.** The Lab keeps Max silently when no alpha reaches 4.8:1; the kit reports it so the importer names it.
- **The bunch's measures are the view's.** The Lab reads its items' offsets from the page; the kit takes them as `TapBunchItem`s (the export plants the same boxes on a fake page).


## 13 · `src/world/ar-states.js`, `world/wall-welcome.js`'s wait and `guidance/service.js`'s camera actions → `Rules/Session/ArStateRule.cs`, `WallWelcomeRule.cs` (M3c, 2026-12-03, from the committed Lab `85466ee`; rounds L3f, L3g, L3h)

The Lab's AR layer sits over §6's `ArSessionRule` (the six states of the wall's session). `ArStateRule` is the visitor's view of it: one notice, its words, its scan frame, what the markers do. Unity's `ArSessionRule` and `SessionRecords.cs` are unchanged; every file below is new.

| Lab | C# |
|---|---|
| `AR_RULES` (`find_words_s` 3, `lost_fade_s` 1, `again_words_s` 4, `lock_ms` 700, `flat_min` 0.45, `start_ms` 1800) | `ArStateRules` (`FindWordsS`, `LostFadeS`, `AgainWordsS`, `LockMs`, `FlatMin`, `StartMs`) |
| `AR_STATES` (12 rows: finding, found, away, dark, fast, far, close, nowall, reloc, flat, camoff, nocam) | `ArStateRule.Defs` → `ArStateDef` (`Notice`, `Words`, `After`, `Visual`, `Markers`, `Icon`, `Title`, `Line`, `Action`, `Tone`, `Unity`, plus the kit's `Trigger` and `Exit`); `Def`, `Label`, `DelayS` |
| `AR_DEVS`, `LAB.ar {dev, t0, lockAt}` | `ArDevice`, `ArStateMemory {Dev, SinceS, LockAtS}` |
| `arSet(dev)` (a lock after Finding, Lost or Relocalising plays Wall found) | `Report(prev, dev, nowS)` (the same state again changes nothing: the host reports each frame) |
| the device's reason (`ARSession.notTrackingReason`) → the Lab's menu states | `DeviceOf(session state, LimitedReason, cameraUnavailable, planeFar)` (decided: Limited with no reason is Moving fast; Too far needs few features and the plane past its reach; the background reads Relocalising) |
| `arNow()` | `Now(ArStateInput, memory, nowS, rules)` → `ArNotice` (the Lab's order: no camera on this screen, no permission, camera off, no AR, the device, the lock's 700 ms, a step back, pointed away) |
| `arFlat()` | `IsFlat(notice)` |
| `arContent()` | `Content(notice, forS)` → `ArContent` (Hidden: finding, far, lost past 1 s; Ghost: relocalising) |
| `arHintHtml()`, `arHinting()`, `on("unprompted.busy")` | `Hint(notice, forS, hintsOn, pagesOpen)` → `ArHint` (words or a mark: `Kind`, `Icon`, `Title`, `Line`, `Action`, `Tone`, `Wide`), `Hinting`, `HoldsUnprompted` |
| `arStartSession()`; its two call sites in `gdCamAnswer` (Allow) and `gdCamBack` (back from Settings with the camera allowed) | `StartsAt(ArStartTrigger, camAllowed, noAr)`, `Start(...)` (Finding), `FindingDone(memory, nowS)` (the Lab's 1.8 s stand-in for the device's lock: Editor and dev wall only) |
| `gdCamLater` (Continue without camera), `gdCamOffGo` (refused, Continue with the photo), `gdCamAgain` (Turn on the camera: the panel again), `gdCamAsk`, `gdCamRetry` | start nothing (`ArStartTrigger.ContinueWithout`, `RefusedContinue`, `PanelAgain`): the notice is No camera yet (the flat wall, a mark, Turn on the camera) until Allow |
| `arFitZoom`, `cam.zoomRange` (the flat wall's whole-wall zoom, floor 45 % of the screen's height, up to 3.2) | `FitZoom(screenW, screenH, wallW, wallH)`, `FlatZoomMax` |
| `wlReady()` | `WallWelcomeRule.Waiting(WelcomeFacts)` (the first blocker in the Lab's order, or null), `Ready`; Finding, Found and Finding it again keep the welcome waiting, the flat wall does not |
| `WL_WAKE`, `wlWakeS()` | `WallWelcomeRule.WakeS` 4, `WakeSweep` 0.6, `WakeReducedS` 1.6, `Wake(motionPlays)` |
| `wlEntry()`, `wlDoorsShow`'s guided / own answer | **the Services kit's, referenced and not copied**: `AppFlowRule.TakeEntry(visitor)`, then `AppFlowRule.WelcomeDoor(entry, hasRoute)` (guided with a route: tour door; own: look-around line; else the usual doors) |
| `welcomeDoors` (route-plan.js: continue or tour, again, play, watch, look) | **Routes' (M7b)**, not this kit |
| `wlBegin`, the wake's drawing (`world.drawUnder` / `drawOver`), `wlToast`, `wlDoorLabel`, the launch's `due` | **not ported**: the welcome's view and Timeline (WallWelcomeView) |
| `arFrameHtml`, `arFrameBox`, `arFeed`, `arPaint`, the AR menu (`ptool.html`), `ar_states` scene | **not ported**: ScanFrameView, FlatWallView, ArStateHintView (the views) and the Lab's stand-in for the device |

**Lab checks:** the `ar_states` console scene (the Preview strip's AR button through every state), test15q [flow] and test9l [camera] (the camera's panel, Allow then finding and the lock, Continue without camera and its mark) are scene flows; their pure kernels are all of the table above, checked against the Lab's own functions by `LabArExpected` (`_compile_check/export_lab_ar.js`).

**Lab findings (none blocks):**
1. A visit with the camera already allowed starts at `tracking` (`LAB.ar.dev`'s default), never Finding then Wall found: only an Allow or a return from Settings runs `arStartSession`. On a device the session always begins in Localising, so Unity plays Finding and Wall found at every launch, and the welcome waits for them. Recommended: keep (the device decides); the Lab could start in `finding` when the camera is allowed at launch to show it.
2. `arSet` locks (Wall found) only from finding, nowall and reloc. A return from Too far (the markers were hidden: the wall was not localised) lights the markers again with no Wall found. Recommended: Too far to tracking is a lock too (one more state in `Report`'s lock set; the kit follows the Lab until the Lab changes).
3. `arNow` puts No camera yet before Flat: on a phone without AR whose camera permission is not given, the mark is "Turn on the camera", which can only show the panel (the session never starts on that phone). Recommended: Flat before No camera yet when the phone has no AR.
4. `arContent` hides the markers for Too far, while `ArSessionStep.ContentShown` (Limited) shows them: the kit's `Content` is the markers' answer and `ContentShown` stays the session's own; a test names the one place they differ.
5. `AR_STATES.markers` says Too far "hidden" and Pointed away "off the screen": the Lab's text only; `arContent` is what the page does.

## 14 · `src/world/world.js` (the world's classes, size, turn, band, ladder) and `world/wall-panel.js` → `Rules/World/` (WC-W0, 2026-12-06; Lab round V7f2)

The world container: one place for the nine rules that Unity repeats (plan `_6.15_Foundation_Review/plans/WC_world_container_plano.md`; its 12 decisions approved 2026-12-06). Unity paths: `Wall/Runtime/Rules/World/` (every rule below but `ScreenBandRule`), `Wall/Runtime/Records/WorldRecords.cs`, `Services/Runtime/Ui/Shared/ScreenBandRule.cs` (beside `SafeAreaHelper`; its records `ScreenRect`, `ScreenInsets`, `ScreenBand` live in the same file: Services cannot see Wall's `SpotBox`).

| Lab | C# |
|---|---|
| `D.wall.world` (`panel`, `azu`, `marker`, `label`, `line`, `patch`: turn, size, hide, `line_cm`) | `WorldClasses.All` (→ `WorldClassEntry`, `WorldTurnMode`, `WorldHide`, `WorldUnit`, `WorldLimit`); the wall's `world.json` (W4) overrides the defaults |
| `WORLD_CLASSES` (name, who declares it) | `WorldClassEntry.Name`, `.Who` |
| `wpSpotSolve`, `WP_SIDES`, `wpNear`, `lbHit`, the solver's `free` | `WorldSpotRule.Solve` (→ `WorldSpot`, `WorldSpotLook`, `SpotPlace`), `Sides`, `Near`, `Hit`, `Free` (the same solver as `OnTapSpotRule.Solve`, plus `Inset`, `Only`, `Near` and a candidate's own obstacles; W1 deletes `OnTapSpotRule`) |
| `wpSpotSolve`'s `o.place`, `o.gap`, `o.inset`, `o.only`, `o.near`, the `extra` callback (Azu's feet) | `WorldSpotLook.Place`, `.Gap`, `.Inset`, `.Only`, `.Near`; the `own` callback |
| `worldBand`, `worldControls`, `WORLD_CONTROLS` | `ScreenBandRule.Of(screenW, screenH, margin, gap, topRows, bar, controls, insets)` → `ScreenBand`; the host measures the rectangles |
| the notch (Lab: the status dock is a top row) | `ScreenBandRule.Of`'s `insets` (Unity's `SafeAreaHelper`) on top of the margin |
| `worldUnderControl`, `worldBoxUnder`, `wpUnder` | `ScreenBandRule.UnderControl`, `BoxUnder`, `MiddleUnder` |
| `tapBand`'s numbers (retired in the Lab) | `ScreenBandRule` replaces `SpotBand.Of` (W1) |
| `worldSizeFrac`, `worldSizePx`, `WORLD_FOV_DEG`, a marker's level cm under the class's limits | `WorldSizeRule.Frac`, `Px`, `PxForCm`, `FovDeg`, `MinMarkerPx` |
| `WP_DESIGN_W`, `wpScale` | `WorldSizeRule.DesignWidth` (390), `DesignScale` |
| `worldTurn`, `on-tap-compose.js`'s `plan.facing` | `WallPanelTurnRule.Turn`, `FacesPhone`; `Seen` (the wpPlace `yaw - turn`) |
| `WORLD_LADDER`, `worldGivesWay`, `worldGivesWayTo` | `PriorityLadder.Steps`, `StepOf`, `GivesWay`, `GivesWayTo` |
| `levelRank`'s tie (`displacement_tiebreak: lower_priority_only`) | `PriorityLadder.WhoYields` (`symmetric` stays `DisplacementTieBreakStrategy`'s until W5) |
| `wpReachPx`, `wpLineWidth`, `worldDistance` | `ScreenScale.ReachPx`, `LineWidthPx`, `DistanceM`, `PxPerCm`; `CmToM`, `MToCm`, `CmToPx`, `PxToCm` (the one conversion) |
| `wpMoved`, `wpHome`, `WP_ZOOM`, `ui.cw`'s `side`, `dx`, `dy`, `zoom` | `WallPanelState` (`Moved`, `Home`, `ClampZoom`, `ZoomMin`, `ZoomMax`) |
| the ladder's boxes (`world.placeMarker`, `world.labelChrome`) | `WorldOccupant` (class + box + `Step`); the pass that uses it is W5's |
| `wpPlace` (solve, fall back to the band's side, the stub in view, the visitor's move and size) | **not ported**: `WallPanelView`'s (W2); it calls `WorldSpotRule` and `ScreenBandRule` |
| `wpGestures` (pinch, drag, double tap) | **not ported**: `PinchRule` (W8) over EnhancedTouch |
| `wpObstacles`, `wpFlatBox`, `wpFlatOfRect` | **not ported**: the host measures them (as `tapObstacles`) |
| `wpOpenBox`, `wpAnchorId`, `wpOpenLine`, `wpSegHits` | **not ported**: the view's (W2) and the marker pass's (W5) |
| `ScreenNeighbours`, `WorldLineView` | **not in W0**: W5 and W6 (plan) |

**Checks.** The Lab's own functions, run in a Node sandbox on fixed scenes (`_compile_check/export_lab_world.js <lab src> <kit>` writes `Tests/EditMode/LabWorldExpected.cs`: the class table, 144 sizes, 86 turns, 18 screens' bands, 38 free-side scenes whose bands are those screens', 36 scale cases, 49 ladder pairs):

| Plan test | C# |
|---|---|
| free side: the moved cases, obstacles, band | `WallWorldSpotRuleTests.*` (the cases of `WallOnTapSpotRuleTests` that call `Solve`: the scenes, docked, sticky, tag place, projection; plus obstacles, band, own obstacles, `Near`, `Only`, inset) |
| band: notch, bar, half sheet, Mini; phone and tablet; portrait and landscape | `WallScreenBandRuleTests.*` |
| size table V9 (0.8 m 60 %, 1 m 48 %, 1.5 m 32 %, 2.4 m 20 %) and the 44 px minimum | `WallWorldSizeTurnRuleTests.ThePanel_V9sTable_*`, `TheMarker_NeverUnder44px_*` |
| the cap: yaw 0, 20, 30, 45, -60 give 0, 20, 30, 30, -30 | `WallWorldSizeTurnRuleTests.ThePanelsCap_*` |
| the ladder | `WallWorldLadderScaleTests.TheLadder_*`, `AmongMarkers_*` |
| one planted break per family, seen red once | `mutate.py` WD1-WD28 (spot, band, size, turn, ladder, scale, state) |
| `ScreenNeighbours`, migration v4 to v5 and `world.json`, `RulePurityTests` over `Rules/World/` | **builder's** (W5, W4, W1) |
