# 6.6 · The WallTime kit's port map

Every Lab function of the time sources and every Lab Node check on them, with its C# home or the reason it stays out.
Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/`. C# paths are under this kit (`Runtime/`, `Tests/EditMode/`).

## Counts

| | Ported | Not ported | Total |
|---|---|---|---|
| `src/world/time-plan.js` functions | 59 | 7 (the scene's acts: Stories; the effects resolver: Services) | 66 |
| `src/world/time-play-plan.js` functions | 13 | 11 (Games, Find, Stories) | 24 |
| `src/world/time-day.js` functions | 4 (pure parts) | 22 (views, the Lab clock, offers on screen, Editor rows, drawing) | 26 |
| `src/world/time-journey.js` functions | 0 | 13 (Stories, views, Editor rows) | 13 |
| Lab data blocks (`D.wall.time`, `.loupe`, the rule tables) | `WallTimeDefinition` + 10 records; 7 rule tables | the acts, the journeys, A day in 1700's moment (Stories data) | |
| Lab **Node** checks on time (test13i, 14b, 14f, 14h, 14n, 14p, 14t) | **43** (6 of them partly: the other clauses belong to other domains) | **31** (Stories 24, Games 3, SharedPlay 2, Find 1, a duplicate 1) | **74** |
| Lab **browser** checks with a pure kernel | **7** kernels (test14z ×3, test15a ×2, test15b ×2) | the rest are UI flows → Phase B scene flows (L4) | |
| NUnit tests in the kit | **59** in 17 fixtures | | |

Rule types: 15 (`TimeRule` in three partial files, `ParseDate`, `PlaceTimeRule`, `TimeTagRule`, `DepictsRule`, `TimeProposalRule`,
`TimeValidator`, `DayLookRule`, `DayDialRule`, `SolarRule`, `TimeOfferRule`, `TimeLoupeRule`, `WhatChangedRule`, `GalleryOrderRule`,
`DayShowRule`), plus the state `TimeState`. Data records: 11 (`WallTimeDefinition`, `WallTimeRules`, `TimeLoupeSettings`,
`TimeDateOffer`, `TimeAxisDefinition`, `VenueHours`, `TimeStop`, `TimeHighlight`, `TimeZoom`, `TimeZoomStop`, `TimeTag`) and the
shared `LangCell`.

## 1 · `src/world/time-plan.js`

| Lab | C# |
|---|---|
| `TIME_RULES` (approx, near, recent, today_from, glide_s, imp_max, sweep) | `Rules/Common/TimeFixedRules.cs` `TimeFixedRules` |
| `TIME_RULES.by` | `TimeMover` (enum, starts at 1: `default` is no mover) |
| `TIME_RULES.lost_default` | not ported: an Editor help string (the Editor row's help) |
| `TIME_NOW_Y` | `TimeRule.NowYear` (injected; tests pin 2026) |
| `D.wall.time` (axes, stops, highlights, zoom, hidden, rules) | `Runtime/Data/*.cs` (see §5 for the field map) |
| `timeRules` | `TimeRule.Rules` |
| `timePauseHome` | `TimeRule.PauseHome(TimeSpan, WallTimeRules)` |
| `parseDate` | `ParseDate.Read(text, nowYear)`; `TimeRule.Date(text)` |
| `axisOf` | `TimeRule.Axis` |
| `stopOf` | `TimeRule.Stop` |
| `stopIndex` | `TimeRule.StopIndex` (static on an axis; instance on an axis id) |
| `stopYear` | `TimeRule.StopYear` |
| `timeAt` | `TimeRule.At` → `AxisBlend` |
| `timeWrap` | `TimeRule.Wrap` |
| `dayForward` | `TimeRule.DayForward` |
| `timeStop` | `TimeRule.StopAt` |
| `timeYear` | `TimeRule.Year` |
| `axisStops` | `TimeRule.Visible` |
| `axisHome` | `TimeRule.Home` |
| `timeEventYear` | `TimeRule.EventYear` |
| `timePos` | `TimeRule.Position` → `StoredPosition` |
| `timeVOfPos` | `TimeRule.VOfPosition` |
| `timeState` (G.time, its lazy axes) | `Runtime/State/TimeState.cs` `TimeState` (ctor, `ValueOf`, `PositionOf`, `UseRule`) |
| `setTime` | `TimeState.SetTime` |
| `timeHome` | `TimeState.Home` |
| `setZoom` | `TimeState.SetZoom` |
| `axisHighlights` | `TimeRule.Highlights` |
| `hlOf` | `TimeRule.Highlight` |
| `timeVOf` | `TimeRule.VOf` |
| `hlSpanV` | `TimeRule.HighlightSpanOn` (+ `SpanFrom`, `SpanTo`) |
| `zoomAt` | `TimeRule.ZoomAt` → `ZoomBlend` |
| `zoomStop` | `TimeRule.ZoomStop` |
| `timeSweep` | `TimeRule.Sweep` → `TimeSweep` |
| `sweepAt` | `TimeRule.SweepAt` |
| `timeAway` | `TimeState.Away` |
| `placeLost` | `PlaceTimeRule.Lost` |
| `placeAt` | `PlaceTimeRule.At` |
| `whenFits` | `TimeTagRule.Fits` (a list; one tag) |
| `whenFitsHome` | `TimeTagRule.FitsHome` (+ `Home`) |
| `whenWords` | `TimeTagRule.Words` |
| `whenFromWords` | `TimeRule.WhenFromWords` |
| `timeLitIndex` | `TimeRule.LitIndex` |
| `depictsOf` | `DepictsRule.Of` |
| `timeProposals` | `TimeProposalRule.Proposals` |
| `timeAccept` | `TimeProposalRule.Accept` |
| `ACT_RULES`, the scene's `acts` block, `ACT_FORMS`, `actOf`, `actsPlan`, `actAt`, `actK`, `actStops` | **not ported: Stories** (`WallSceneActs`, `ActsRule`, _4.11 §2.5; _4.11 §1 and _6.0 §1 put the acts in Stories). `actsPlan` shifts the scene's own plan (`world/wall-moments.js scenePlan`), which is not a time source; WallTime (L5) cannot see Stories (L10) |
| `timeProblems` | `TimeValidator.Problems`, **without its acts section** (acts on the Years axis, in its order, their forms, stills, tick words, times, records, Quick's 40 s): Stories' validator, which reads `TimeRule` |
| `timeLabelProblems` | `TimeValidator.LabelProblems` |
| `zoomHour` | `TimeRule.ZoomHour` |
| `clockHands` | `TimeRule.HandsAt` → `ClockHands` |
| `zoomNow` | `TimeState.Now` → `ZoomNow` |
| `dayLookCtx` | not ported: the effects resolver's context (Services: motion, Reduce Motion) |
| `DAY_RULES` | `DayLookRule` constants |
| `dayLookOf` | not ported: the effects library's resolver (Services `EffectDefinition`); `DayLookRule.Blend` returns the look ids for it |
| `dayBlend` | `DayLookRule.Blend` → `DayBlend` (look ids, not resolved looks) |
| `dayPixel` | `DayLookRule.Pixel` (the look's knobs as `DayLookGrade`) |
| `dayGlidePlan` | `DayLookRule.GlidePlan` |
| `SUN_RULES` | `SolarRule.DayDegrees`, `NightDegrees`; Lisbon's coordinates are the wall's data (geo.json site), the tests' `LabWallTimeFixture.SiteLatitude/Longitude` |
| `sunPhase` | `SolarRule.SunPhase` |
| `sunsetMin` | `SolarRule.SunsetMinute` |
| `hhmm` | `SolarRule.Hhmm` |
| `venueOpen` | `SolarRule.VenueOpen` |
| `dayStopOfPhase` | `SolarRule.DayStopOfPhase` |
| `TIME_OFFERS.real` | `TimeOfferRule.RealHourStops` |
| `TIME_OFFERS.dates` | `WallTimeDefinition.date_offers` (data: the date is this wall's history) |
| `realHourOffer` | `TimeOfferRule.RealHourOffer` |
| `dateOfferOf` | `TimeOfferRule.DateOfferOf` |
| `timeStopOfDate` | `TimeRule.StopOfDate` |
| `placeLifeLine` | `PlaceTimeRule.LifeLine` → `LifeLine` |
| `stepTimeKey` | `TimeRule.StepTimeKey` |
| `stepTimeOf` | `TimeRule.StepTimeOf` |

## 2 · `src/world/time-play-plan.js`

| Lab | C# |
|---|---|
| `D.wall.time.loupe` | `TimeLoupeSettings` (data) |
| `TLOUPE_RULES` | `TimeLoupeRule` constants |
| `loupePatched` | not ported: it reads the scene's acts (Stories); `TimeLoupeRule.Stops` takes the patched stops from its caller |
| `loupeStops` | `TimeLoupeRule.Stops` |
| `loupeStopPick` | `TimeLoupeRule.StopPick` |
| `loupeNext` | `TimeLoupeRule.Next` |
| `loupeCircle` | `TimeLoupeRule.Circle` |
| `whatChanged` | `WhatChangedRule.Changes` (patches as `TimePatch`) |
| `loupeOver` | `TimeLoupeRule.Over` |
| `loupeArrow` | `TimeLoupeRule.Arrow` |
| `changesOfSection` | `TimeLoupeRule.ChangesOfSection` |
| `loupeHold` | `TimeLoupeRule.Hold` |
| `YEAR_RULES`, `yearScore`, `yearChoices` | not ported: **Games** (`YearScoreRule`, _4.11 §2.6); it reads `ParseDate`, `TimeRule.StopOfDate`, both here |
| `ASK_TIME_WORDS`, `parseAskTime` | not ported: **Games / Guide** (`AskTimeParse`, _4.11 §2.6); it reads `TimeRule.VOf`, `StopAt` |
| `placeEras` | not ported: **Find** (the era facet joins `FacetFilterRule`, the file's own header; Find is L7 with "+ WallTime for eras") |
| `galleryByDate` | `GalleryOrderRule.ByDate` |
| `galleryYears` | `GalleryOrderRule.Years` |
| the journeys block (`through_time`, `palace_lives`, `morning_1755`) | not ported: Stories data (`WallMomentDefinition`, experiences) |
| `journeyStops`, `journeyPlan`, `journeyProblems`, `storyOfJourney`, `journeyOfZoom` | not ported: **Stories** (`JourneyRule`; _4.11 §1 puts journeys in Stories; `journeyPlan`'s acts branch needs `ActsRule`). README open question 6 |
| A day in 1700's moment (`day1700`) | not ported: Stories data; its `day` shares reach `DayShowRule.Knots` as `DayShowShare` |
| `DAY_SHOW_RULES` | `DayShowRule.DefaultKnots`, `QuickKnots` |
| `dayKnots` | `DayShowRule.Knots` |
| `dayShowV` | `DayShowRule.PositionAt` |
| `PAIR_RULES`, `pairRounds` | not ported: **Games** (`SortPlan.PairMode`, _4.11 §2.6) |

## 3 · `src/world/time-day.js` and `src/world/time-journey.js`

| Lab | C# |
|---|---|
| `tdAngle` | `DayDialRule.AngleOf` |
| `tdVOfPoint` (its pure part) | `DayDialRule.AngleOfPoint`, `DayDialRule.PositionOfAngle` (the DOM measuring stays in the view) |
| `tdLisbonOffset` | `SolarRule.SummerTimeHours` (the European rule; add the site's standard offset) |
| `tdLisbonMin` | `SolarRule.LocalMinuteOfDay` |
| `TD`, `TD_RULES`, `tdXY`, `tdWord`, `tdLever`, `tdDialHtml`, `TD_YAWN` | not ported: the dial's view (`TimeDayDial`, UI Toolkit) and its state; `TD_RULES.pause_s` is the offer pace (Services) |
| `tdGlide`, `tdGlideStop` | not ported: the glide runner (`TimeState.Glide` of _4.11 §2.2: a runner over `DayLookRule.GlidePlan`, M1's control) |
| `tdTouched` | not ported: the guide's first-turn line (the control's view) |
| `tdPatchCanvas`, `tdGrade`, `tdParts`, `TD_REF`, `tdFrame` | not ported: the canvas drawing (Unity: `DayLookVolume`, the wall copy's shader follows `DayLookRule.Pixel`) |
| `TD_CLOCK`, `tdNow`, `tdHourWords`, `tdPhaseNow` | not ported: the Lab clock and the preview bar (Lab only) |
| `tdOfferDue`, `tdOfferTick`, `tdOfferSub`, `tdOfferShow`, `tdOfferHide` | not ported: the offers on screen (a view over `TimeOfferRule`, `SolarRule`) |
| `TD_HOURS`, `tdAxisRows`, `tdStopRows`, `tdShowLook` | not ported: the Editor rows (3.1.4, PoiEditor parts) |
| `time-journey.js`: `JN`, `jnCtx`, `jnPlan`, `jnWay`, `jnStart`, `jnStopWords`, `jnLine`, `jnPlanLine`, `jnDayShow`, `jnBellNow`, `JN_WAKE`, `jnNextStop`, `jnAddStop`, `jnRemoveStop`, `jnRows` | not ported: Stories (journeys, A day in 1700's runner) and its Editor rows |

## 4 · The Lab's checks

### Node checks ported (43)

| Lab check | NUnit test |
|---|---|
| test14f [at] the Years axis in time order, home | `WallTimeRuleTests.YearsAxis_StopsInTimeOrder_HomeIsAsPainted` |
| test14f [at] timeAt | `WallTimeRuleTests.At_StopAlone_HalfWayBlend_ClampedAtTheLastStop` |
| test14f [at] timeYear, timeStop | `WallTimeRuleTests.Year_BetweenTwoStopsYears_AndStopAtIsTheNearest` |
| test14f [visible] Fun | `WallTimeRuleTests.Visible_Fun_SeesOnlyImportanceOne` |
| test14f [visible] Expert, Quick | `WallTimeRuleTests.Visible_Expert_SeesEveryStop_QuickUpToImportanceTwo` |
| test14f [parse] c. 1500, 1580s, 1755, a span | `WallTimeParseDateTests.About_ReadsTheFixedApproxYearsEitherSide`, `.Decade_SingleYear_AndSpan_ReadTheirYears` |
| test14f [parse] today, Hoje, no year | `WallTimeParseDateTests.Today_IsNowInEveryLanguage_AndNoYearIsNull` |
| test14f [place] before Built, standing | `WallTimePlaceTimeRuleTests.BeforeItsFirstBuiltYear_ItWaits_ThenItStands` |
| test14f [place] struck, gone, Lost proposed | `WallTimePlaceTimeRuleTests.GoneToday_StruckAtTheEventYear_GoneAfter_LostYearProposed` |
| test14f [place] its own Lost year wins | `WallTimePlaceTimeRuleTests.ItsOwnLostYear_WinsOverTheProposedOne` |
| test14f [proposals] the list **(red in the Lab today: stale, see §6)** | `WallTimeProposalRuleTests.Proposals_FromBuiltYearsAndPictures_NeverNearAStop` |
| test14f [proposals] hidden **(red in the Lab today: same cause)** | `WallTimeProposalRuleTests.HiddenProposal_StaysOut` |
| test14f [proposals] Accept in time order | `WallTimeProposalRuleTests.Accept_PutsTheStopInTimeOrder_AndItIsNoLongerProposed` |
| test14f [problems] the real wall clean (partly: its scenes' acts are Stories') | `WallTimeValidatorTests.TheLabWall_IsClean` |
| test14f [problems] out of order (partly: "an act that is no stop", "acts out of order" are Stories') | `WallTimeValidatorTests.StopOutOfTimeOrder_IsAProblem` |
| test14f [depicts] name, caption, own | `WallTimeDepictsRuleTests.ProposedFromNameOrCaption_ElseTheRecordsOwn` |
| test14f [depicts] the label check | `WallTimeValidatorTests.TodayLabel_OnAPictureOf1757_IsAProblem_TodaysPhotoIsNone` |
| test14f [clock] no by refused | `WallTimeStateTests.MoveWithoutAMover_IsRefused` |
| test14f [clock] home, move, once, silent, home | `WallTimeStateTests.StartsAtHome_MovesOnce_SameValueIsSilent_HomeTakesItBack` |
| test14f [when] until 1755 | `WallTimeTagRuleTests.UntilATag_FitsUpToItsYear` |
| test14f [when] a stops tag, no tag | `WallTimeTagRuleTests.StopsTag_FitsOnlyAtItsStops_NoTagAlwaysFits` |
| test14h [sweep] (one check, four tests by clause) | `WallTimeSweepTests.Back_...`, `.Calm_IsSlower_AndArrivesAnEraAtATime`, `.ReduceMotion_Steps`, `.NoYearBetween_OneGlide_ReduceMotionACut` |
| test14h [zoom] (its Fun-ticks clause repeats test14f [visible]: owned there) | `WallTimeZoomTests.QuakeHighlight_SitsOnTheQuakeStop_EachZoomStopAStill`, `.SetZoom_RefusesNoMover_AndBlendsBetweenTwoStops`, `.ZoomOfOneStop_IsAProblem` |
| test14n [zoom] hours and hands | `WallTimeZoomTests.ZoomHours_BlendBetweenStops_AndTheClocksHands` |
| test14n [zoom] a zoom tag | `WallTimeTagRuleTests.ZoomTag_FitsOnlyWhileItsZoomIsOpenAtItsStop` |
| test14n [day] the looks' blend | `WallTimeDayLookRuleTests.Blend_HalfWayFromDuskToNight_BothAtHalf_MorningAsPainted` |
| test14n [day] Night's floor | `WallTimeDayLookRuleTests.NightFloor_NeverBelowTheDarkestBlue_DawnAndDuskNeverDarker` |
| test14n [day] the glide | `WallTimeDayLookRuleTests.Glide_UnderThreeChangesASecond_CalmSlower_ReduceMotionACut` |
| test14n [sun] | `WallTimeSolarRuleTests.SunPhase_AtLisbon_DawnDayDuskNight_AndEachPhaseItsDayStop` |
| test14n [offers] (two tests by clause) | `WallTimeOfferRuleTests.RealHour_OffersDuskOrNight_OnceAndNeverTheStopTheWallIsAt`, `.TheMarkedDate_OffersItsStopToItsAudience_OnlyThatDay` |
| test14n [card] an event's stop | `WallTimeRuleTests.StopOfDate_MatchesTheStopsSpanOrNearest_ElseNone` |
| test14n [card] the life line | `WallTimePlaceTimeRuleTests.LifeLine_Built_Fall_Today` |
| test14n [step] | `WallTimeRuleTests.StepTimeOf_ItsOwnStop_ElseItsBlocks_ElseNothing` |
| test14n [when] (partly: `effectAlone`, the wall's budget, is Wall Life's) | `WallTimeTagRuleTests.ListOfTags_FitsWhenEveryOneFits` |
| test14p [day] the cyclic day | `WallTimeRuleTests.CyclicDay_BlendsNightIntoDawn_TapsGoForward_PositionsWrap` |
| test14t [loupe] the rim | `WallTimeLoupeRuleTests.Rim_OffersHomeAndPatchedStops_NeverTheWallsOwn` |
| test14t [loupe] the pick, the chip | `WallTimeLoupeRuleTests.OpensOnTheAuthorsStop_ElseTheLatest_TheChipGoesRound` |
| test14t [loupe] the circle | `WallTimeLoupeRuleTests.Circle_AShareOfTheWidth_KeptInsideTheScreen` |
| test14t [changed] to today | `WallTimeWhatChangedRuleTests.ToToday_ThePatchFirst_ThenPlacesGone_ThreeAtMost` |
| test14t [changed] what stayed | `WallTimeWhatChangedRuleTests.Stayed_ThreePlacesStandingAtBoth_NoPatch` |
| test14t [changed] the find and its hold | `WallTimeLoupeRuleTests.FindInTheGlass_AndItsHold` |
| test14t [day] (partly: its stills' hours read the moment's data, Stories') | `WallTimeDayShowRuleTests.TheRulesDay_DawnMorningDuskNight_QuickEndsAtDusk_CalmHolds` |
| test14t [session] 3rd check (partly: the Gallery; its pairs are Games') | `WallTimeGalleryOrderRuleTests.ByDate_DatedFirstInTheirOrder_ThenTheUndated_WithItsYearBand` |

### Browser checks: their pure kernels ported (7)

The rest of each check (real clicks, the page, the look) stays a Phase B scene flow; only the rule's numbers move here.

| Lab check | NUnit test |
|---|---|
| test14z [ids] Accept then Undo never move the wall | `WallTimeStateTests.AcceptAndUndo_NeverMoveTheWall` |
| test14z [rules] home after a pause | `WallTimeStateTests.PauseHome_AfterTheWallsMinutes_NeverWhenZero` |
| test14z [looks] 2nd check: Dusk warm; a second Day axis | `WallTimeDayLookRuleTests.Dusk_ReadsWarm`, `WallTimeValidatorTests.SecondDayAxis_IsAProblem` |
| test15a [zoom] 3rd check: a zoom-hour tag beside its years | `WallTimeTagRuleTests.ZoomHourTag_BesideItsYears_FitsOnlyAtThatHour` |
| test15a [lit] 1st check: the sunset, the venue's hours | `WallTimeSolarRuleTests.Sunset_WithinFourMinutesOfTheAlmanac_AndTheVenuesHours` |
| test15b [day] 1st check: the show's own day as data | `WallTimeDayShowRuleTests.TheShowsOwnDay_GivesTheRulesDay` |
| test15b [loupe] 1st-3rd checks: the edge arrow; Expert's list per section | `WallTimeLoupeRuleTests.EdgeArrow_PointsAtTheNearestChange_GoesWhenTheGlassIsOnOne`, `.SectionList_TheSectionUnderTheGlass_ItsChangesLeftToRight` |

### Node checks dropped (31)

| Lab check | Why |
|---|---|
| test14b, all 21 ([acts] ×4, [quick], [stills] ×2, [slider] ×2, [finale], [notnow], [end] ×3, [shots] ×5, [spot] ×2) | Stories: the acts, the show, the film, the good spot (`ActsRule`, `WallMomentRule`, `ShowShotRule`, `GoodSpotRule`). [slider]'s second check uses `timeAt` on the acts' stops: its rule is owned here by test14f [at] |
| test14n [zoom] 3rd check (J3: the morning as a journey) | Stories (`storyOf`, `storyPlan`) |
| test14t [year] ×2 | Games (`YearScoreRule`) |
| test14t [ask] | Games / Guide (`AskTimeParse`) |
| test14t [era] | Find (`placeEras`, `facetFilter`) |
| test14t [journey] ×2 | Stories (`JourneyRule`, `ActsRule`) |
| test14t [session] 1st and 2nd checks | SharedPlay (`phone/session-plan.js`) |
| test13i [sort] the date's era | a duplicate of test14f [parse] (same four clauses): one owner, `WallTimeParseDateTests` |

Files that only load `time-plan.js` as a dependency and check other domains (no time check): test13z (moments; its `whenFits` call
is inside `effectAlone`), test14j, test14l, test14r; test14h's other 11 checks are Geo's.

## 5 · The data: Lab → C# → time.schema.json

| Lab (`D.wall.time`) | C# field | time.schema.json (draft) |
|---|---|---|
| (header) | `format`, `version` | `format`, `version` |
| `axes[]` | `axes` (`TimeAxisDefinition`) | `axes` |
| axis `id`, `kind`, `name`, `home`, `scale`, `stops`, `highlights` | same names | same |
| axis `cyclic` | `cyclic` | **missing** |
| axis `realHour` | `real_hour` | **missing** |
| axis `hours {open, close}` | `hours` (`VenueHours`) | **missing** |
| stop `id`, `date`, `name`, `fun`, `imp`, `scene` | same | same |
| stop `pic`, `look`, `moment`, `bell`; `from` (timeAccept) | same names | **missing** |
| highlight `span {from, to}` | `span` `[from, to]` (the schema's shape) | `span` (2 strings) |
| highlight `id`, `fun`, `scene` | same | **missing** |
| highlight `zoom {from, to, unit, stops[{id, at, day, name, fun, still, act, h, life, pic}]}` | `zoom` (`TimeZoom`, `TimeZoomStop`; `h` + `has_h`) | `zoom {stops: [string], hours: [number]}`: **too thin** for the Lab's zoom stops |
| `hidden` | `hidden` | **missing** (though _4.11 §3 lists it) |
| `rules {home_min, oneControl}` | `rules` (`home_min`, `one_control`) | **missing** |
| `loupe {on, stop, look, calm}` | `loupe` (`TimeLoupeSettings`) | `loupe` (same) |
| `TIME_OFFERS.dates` (code) | `date_offers` (`TimeDateOffer`) | **missing** |
| (the day's looks) | none: they are the effects' looks (`look` ids) | `day_looks` (to fold, _4.11 §9 q9) |
| `D.wall.daySounds`, `D.wall.dateSounds` (sound-walk.js) | none in M1 (their rules are the sound walk's) | `day_sounds`, `date_sounds` |
| (the markers' time) | none | `time_markers` |
| When tags (on uses, blocks) | `TimeTag`, held as `List<TimeTag>` | common.schema.json `EffectUse.when` is **one string**: too thin for a list of tags |

## 6 · Findings and deliberate differences

- **test14f is red in the Lab today (2 of 21).** [proposals] and its "hidden" twin expect `p1300, p1590, p1662`; the rule now also proposes `p1650` from `tinoco_1650` (Tinoco's plan, depicts 1650, added in The map, part 3). The rule is right and the expectation is stale. The NUnit port expects the current four. Worth a one-line fix in the Lab.
- **Text is ASCII.** The validator's lines and `TimeTagRule.Words` use `" > "` and `" - "` where the Lab used a single angle quote and a middle dot, and plain quotes for curly ones (20-code-quality: Editor text and code are ASCII).
- **Numbers keep the Lab's habits.** `TimeMath.RoundHalfUp` is JavaScript's `Math.round` (C#'s `Math.Round` rounds half to even). Sorts use LINQ `OrderBy` (stable, as V8's sort is). Regexes run with `RegexOptions.ECMAScript`, so `\b`, `\s` and `\d` keep JavaScript's meaning.
- **Today's year is injected** (`TimeRule(definition, nowYear)`), not read from the machine's clock as `TIME_NOW_Y` is.
- **`TimeState` skips an axis with no stops.** The Lab throws on one (`timePos` reads `stops[0].id`); Unity would crash the rig on an axis the author has just added. This is the one behaviour change.
- **Lab quirk kept:** `TimeRule.At` on a cyclic axis clamps the raw position after the wrap check, so a stored 4.25 on the day reads as night, not dawn. TimeState always stores wrapped positions, so nothing reaches it today (README open question 5).
- **Seen failing once:** 25 mutations (the Lab tests' `MUTATE` twins plus the arrow, the sections and the pause) each turned at least one NUnit test red, in the throwaway build (README §5).
