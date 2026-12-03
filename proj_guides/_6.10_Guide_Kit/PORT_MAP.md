# 6.10 · The Guide kit's port map

Every Lab function and check this kit covers, with its C# home or the reason it stays out, and what each kit type replaces or adapts in
the Unity project. Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/` (and `voicebench/` beside it). C# paths are under
this kit (`Runtime/`, `Tests/EditMode/`). The guide's sources are large and mostly views; the kit ports their pure decisions only.

## Counts

| | Ported | Not ported | Total |
|---|---|---|---|
| `src/world/suggest-plan.js`, the pace part | 4 (`OFFER_PACE`, `offerPace`, `paceAfter`, `offerFirst`) + `askOutcome` | the ranker, the gates, the memory (Routes' suggestions: `SuggestionRanker`, `SessionTasteProfile`) | |
| `src/world/tour-asks.js` | `askMay`, `asksDue`, `askFree`, the fold time | the asks' views and Settings rows, their `may` / `set` closures (each domain's) | |
| `src/world/route-ambient.js` + `route-plan.js` `routeWake` | `ambRule`, `ambFree`, the once-a-place, `routeWake` (the dwell) | `ambLookedAt` / `routeBandPick` (the camera's central band: the host), the toast | |
| `src/guide/ask.js` | `answerOpen`, `searchAnswer`, the offline note path | `corpus` (the host builds the library from the card), `goTo`, the form | |
| `src/guidance/scheduler.js` | `gdGate`, `gdTourGate` | `gdPick`'s limits, scores, stage, learning, `gdWhyNot`, `gdTourPlan` (the guidance block) | |
| `src/services/voice.js` | `fnvKey`, `voiceKey`, `recFile`, `lineSecs`, `guideVoiceFor`, `voiceSpeedFor`, `voiceIdLabel`, `sentenceStart`, `voiceNext`'s hand-on, `VOICE_RECIPES`' names | `say`, the sources, the controls, the device voices (`voicesFor`: the platform's), `voiceSetName` (the manifest's label) | |
| `src/guide/readalong.js` + `voice.js` `recPlay` | `markWord`'s pace, `wordMs`, `hlTick`'s estimate, target and glide, the recorded tick, the seek | the painter (`guide/highlight.js`), the device watchdog | |
| `src/world/tour-stage.js` | all 4 (`tourStageResolve`, `stageQuieter`, `balloonSizeFor`, `balloonSizeUp`) | | 4 |
| `src/guide/tour.js` + `audiences.js` + `wall-moments.js` + `step-onwall.js` + `controls.js` | `stepFits`, `tourMinutes` / `atMins`, `tourLength`, `stepText`, `stepMomentOf`, `sowStepK`, the step time (runStep.before, stopTour.before), `sowLead`, `prevTap.answer` | the runner (`startTour`, `runStep`, `next`), the music bed, the Editor's step rows, `stepMomentMigrate` (Editor migration) | |
| `src/guide/autotour.js` | `atWords`, `atSentences`, `atEnd`, `atCapText`, `atIntroStart`, `atIntroWords`, `atSeed`, the intro picker, the lead-in join, `atLowerFirst` + `AT_LOWER` | `tourFromCard`'s builder: the fact keys (never a fact twice), each kind's words, the teaser's cover, the deep parts, the recap; the AI lines (§8) | |
| `src/world/ask-plan.js` | all 4 (`ASK_RULES`, `askMinutes`, `askPlaces`, `askFill`) | | 4 |
| `src/agent/agent.js` | `agProvider` (as the engine), the cap, the timeout, `agErr`'s codes, `agNote`, `agContext`, `agPrompt`, `antSample`'s body, `agClean`, the live text's strip, `AG_AUD_WORDS` | the providers' fetches, the Gemini adapter, the price table, the console | |
| `src/agent/tools.js` | `AGTOOLS`' names and policies, `agTools`' gates, `only`, the policy outcome, `agListPlaces` | the runners (`agGo`, `camLight`, `askListAdd`, `askTimeTool`, `askTodayTool`), `agSearch`, the schemas' ids (the host) | |
| `src/guide/game-ask.js` | `GA_STOP`, `GA_ASKS`, `gaWords`, `gaStem`, `gaToks`, `gaAbout`, `gaWrongOf`, `gaCanH2`, `gaSteps`, `gaBand`, `gaGuarded`, `gaRule`, `gaKeys`, `gaSpoils`, `gaSentences`, the guard | `gaWhere` (the block finder over the card), `gaNumWords` / `gaNum` (number words), the pause, the clock, the chip, `gaBackLine` (an intro set: `IntroPicker`) | |
| `src/world/find-plan.js` | `foldText`, `findWords` (as `TextFoldRule`) | the finder (Find's kit) | |
| `voicebench/out/voicesets.js` | its structure: `{id, provider, voices, label, files {key: {src, text, lang, recipe, words, mouth}}}` → `VoiceSetManifest` per language; 4 real lines as fixtures | the MP3s, the mouth curves' decoding, `pack.py` | |
| Lab **Node** checks on these sources | **41**: test10l ×21 (all; "the published Lab" read as a build without a live voice), test12o [stage] ×2, test12q's rule checks ×2 ([word], the fall), test13u [ask] ×3, test13w [pace] ×7, test13z [pace] ×5, test14b [notnow] ×1 | **8**: test12o [leash] ×2, [spring] ×3 (the balloon's leash: §8), [look] ×2 (M3 ported them), test13u's notch check (Routes) | **49** |
| Lab **browser** checks with a pure kernel | **9** kernels: test9t (the intro picker: stable, never twice, the name twice, the cap), test9w (`gaAbout`, the ladder), test9e / 9f / 9ja / 9l's gate checks (`gdGate`), test13b / 13d (`ambFree`, `gdGate`), test15d (`answerOpen` holds the offers), test9c (the order of sources), test10n / test9x (`fnvKey`) | the real clicks, the voices playing, the looks → Phase B scene flows | |
| New rules with no Lab source | the engine's dev-build / key / consent / offline gates (_6.0 §9), the request's split (stable system, turn text), the token floor, the refusal as a failure | | |
| NUnit tests in the kit | **60** in 7 fixtures (+ `LabGuideFixture`) | | |

Rule types: 16 static rules (`OfferPaceRule`, `VoiceLineKey`, `ReadAlongRule`, `TextFoldRule` in Services; `GuideVoiceResolver`,
`TourStageRule`, `TourPlanRule`, `TourIntroRule`, `OfferMomentRule`, `GuidanceGateRule`, `AskIntentRule`, `AskEngineRule`,
`AskRequestRule`, `AskAnswerRule`, `AskToolRule`, `GameAskRule` in Guide) and one per-tour picker (`IntroPicker`). Records: 6 files, 43
types (5 Services, 38 Guide). Data: 3 files, 12 serialisable classes (`GuideDocument`, `GuideVoiceSettings`, `LiveVoiceSettings`,
`TourSettings`, `OfferSettings`, `AskSettings`, `GameAskSettings`, `IntroSet`, `GuideScript`, `GuideStep`, `VoiceSetManifest`,
`VoiceLineEntry`).

Reused, never duplicated: M2's `ScopeCell` (every word, the device voices, the policies, the moment's words), `WordCellRule` (a step's
words), `ShownRule.StepShown` and `ShownTags` (Quick · Normal · Deep and Fun · Expert), `MotionRule` (the read-along's glide),
`ConsentRule`'s `ConsentAnswer` (Ask's consent); M1's `TimeRule.StepTimeOf`, `TimeMover` and `TimeRule` itself (Go to a time); M3's
`LookAwayRule.Waits` / `StageNeedsWall` (a wall step waits); Unity's own `Services.AudioSpeedRule` (the speeds) and
`Services.SecretNames.AskApiKey` (read by the host, never by a rule). M3's `OnTapRule` (its Tour button starts the tour through the host)
and the Wall Life director (a step's On the wall calls `WallLifeDirector.Fire` at `TourPlanRule.MomentOf`; the tour sets
`LifeContext.Told` / `Spotlight`) are the host's seams; no kit type copies them.

## 1 · The one pace → `OfferPaceRule` (Services; since 2026-12-02 in `_6.8_M2_Services_Kit/Runtime/Rules/Unprompted/UnpromptedRule.cs`, this kit's copy retired)

| Lab | C# |
|---|---|
| `OFFER_PACE {gap_min, first_min, solemn_min, asks_max, notnow_max, ignored, fold_s, order, show_max, show_gap_min}` | the rule's constants and `Order` |
| `offerPace(st, now, kind)` → `{ok, why, at}` | `May(OfferPaceState, now, OfferKind)` → `PaceAnswer` (times in visit seconds, not ms) |
| `paceAfter(st, kind, outcome, now)` | `After` (a new state; the old one untouched) |
| `offerFirst(kinds)` | `First` (a kind outside the order is not due; the Lab sorted it first) |
| `st.busy` | `OfferPaceState.Busy`, fed by `OfferMomentRule.Busy` (an answer open, a sentence, a tip, an offer, a scene) |
| How often's words (`SG_OFTEN`) | `GapMin(often)`: rarely 8, sometimes 4, anything else Off |

## 2 · The guide's moments → `Rules/Pacing/OfferMomentRule.cs`, `GuidanceGateRule.cs`

| Lab | C# |
|---|---|
| `answerOpen()` (ask.js, item 219) | `AnswerOpen(askAnswerOpen, askAboutTheViewOpen)` |
| `askFree()` (tour-asks.js) | `AskFree(MomentFacts)` |
| `ambFree()`, `ambRule()` (route-ambient.js) | `AmbientFree`, `AmbientSeconds` |
| `routeWake(w, id, now, s)` (route-plan.js) | `Step(Dwell, id, now, seconds)`: Routes' stop wake reads it (README question 3) |
| `ambTick`'s once a place a visit, `ambLookedAt`'s card / soon filter | `AmbientCandidate` |
| `askMay`, `asksDue` | `AskMay`, `Due` over `InTourAsk` declarations and `AskMemory` |
| `askOutcome(ask, pick)` (suggest-plan.js) | `Answer(InTourAsk, pick)` → `AskAnswer` |
| `OFFER_PACE.fold_s * 1000 + rtSecs(line) * 1000` | `FoldAfterS(lineSecs)` |
| `gdGate(ctx, now)`, `gdTourGate(it, ctx)` (scheduler.js) | `GuidanceGateRule.Gate`, `TourGate` over `GuidanceFacts` |

## 3 · The voice-line keys and the read-along → `Rules/Voice/` (Services) and `GuideVoiceResolver.cs` (Guide)

| Lab | C# |
|---|---|
| `fnvKey(s)` | `VoiceLineKey.Fnv1a` (UTF-8 bytes, `0x811c9dc5`, `0x01000193`, 8 hex digits: all 3,819 keys of azure-ryan-duarte match) |
| `voiceKey(lang, text, recipe)` | `VoiceLineKey.Key` |
| `set.url + f.src` / `VOICEPACK[set.id + "/" + f.src]` | `AddressOf(set, lang, key)`: the Addressables address `<set>/<lang>/<key>` |
| `recFile(text, set, recipe)` | `Find(lines, lang, text, recipe)` → `VoiceLineFound {Entry, Plain}` |
| `lineSecs(text, speed, lang)`, `LINE_WPM`, `LINE_GAP_S`, `lineRefSet` | `LineSecs(text, speed, referenceEntry)`, `LinesSecs`; the reference set is the host's pick |
| voicesets.js's set `{files {key: {words [[s, e]]}}}` | `VoiceSetManifest {lines [{key, text, recipe, words [s, e, ...]}]}` per language (flattened: README question 8) |
| `markWord`'s `cpm`, `wordMs`, `hlTick`'s estimate, target, glide | `ReadAlongRule.Pace`, `RecordedWordMs` / `TimedWordMs` / `DeviceWordMs`, `EstimateWord`, `FollowTheTime`, `Target`, `Head`, `Glides` |
| `recPlay`'s tick (every word passed, 20 ms lead) and its seek | `WordAt`, `Passed`, `SeekTime` |
| `motionOf("follow the voice")` | M2's `MotionRule.Of("follow the voice", ...)` (reused in `Glides`) |
| `guideVoiceFor(ctx)` | `GuideVoiceResolver.For(VoiceRequest)` → `VoicePlan` |
| `env.published` | `VoiceEnv.LiveAllowed` (false in a release build: README question 6) |
| `env.keys {azure, eleven}` | `VoiceEnv.LiveKeys` (which providers have a key on this device; never the key) |
| `speedOptions`, `speedNext`, `AUDIO_SPEEDS` | Unity's existing `Services.AudioSpeedRule.OptionsOf` / `Next` (reused) |
| `voiceSpeedFor` | `GuideVoiceResolver.SpeedOf` |
| `voiceIdLabel` | `GuideVoiceResolver.IdLabel` |
| `voiceNext(src, why)` (a source failing hands the line on) | `GuideVoiceResolver.NextAfter(plan, failed, whys)`: a missing clip is the recorded source failing |
| `VOICE_RECIPES` keys | `SecretRecipe`, `CameoManRecipe`, `CameoWomanRecipe` (their render settings stay in voicebench) |

## 4 · The tour → `Rules/Tour/`

| Lab | C# |
|---|---|
| `tourStageResolve`, `stageQuieter`, `balloonSizeFor`, `balloonSizeUp`, `STAGE_LADDER`, `BALLOON_SIZES` | `TourStageRule.Resolve`, `Quieter`, `SizeFor`, `SizeUp`, `Ladder`, `BalloonSizes`; a kind's declaration as `StageDecl` |
| `lookAwayWaits`, `stageNeedsWall` | M3's `LookAwayRule.Waits`, `StageNeedsWall` (reused) |
| `stepFits` = `stepShown(st, tagItem(st.ref), scopeNow())` + `stepFits.ok` | `TourPlanRule.Told(steps, itemOf, options, fits)` over M2's `ShownRule.StepShown` |
| `stepText(st)` | `Says(step, lang, audience, blockWords)` over M2's `WordCellRule.For` |
| `atMins(secs)`, `tourLength(m)` | `Minutes`, `IsShort` |
| `stepMomentOf(at, words, ver)` | `MomentOf(at, words cells, version)` → `StepMoment` |
| `sowStepK(steps, j)` | `StepK` |
| `stepTimeOf` | M1's `TimeRule.StepTimeOf` (reused) |
| runStep.before's time, stopTour.before's home | `TimeOnStep(time, step, blockTimes, k, movedByStep)` → `TourTimeMove`, `HomeOnStop` |
| `sowLead`, `sowDateSaid`'s forms | `LeadOf(stopIndex, prevIndex, audience, stopDate, stepWords)` → `TimeLead` (word keys `at_time_*`) |
| `sentenceStart(k)`, `prevTap.answer` | `SentenceStart`, `Previous` → `PreviousTap` |
| `AT_INTRO_SETS` (order = salt) | `TourIntroRule.Sets` |
| `atWords`, `atIntroWords`, `atSentences`, `atEnd`, `atCapText` | `Words`, `IntroWords`, `Sentences`, `End`, `CapText` |
| `atIntroStart`, `atIntroSalt`, `atSeed` | `Start`, `Salt`, `Seed` |
| `tourFromCard`'s `intro(set, free)` | `IntroPicker.Pick(set, free)` (one per tour and language) |
| `atIntroLines(set, lang)` | the host's `Func<string, IReadOnlyList<IntroLine>>` (`MaxWords` over every language) |
| `atNoName` / `nameIn` | `{point}` replaced by the name or "this place" (the PT contractions are left out: §8) |
| the lead-in join (`/[:,]$/`, a heading's colon) | `TourIntroRule.Join(link, body, lang)` |
| `atLowerFirst`, `AT_LOWER` | `LowerFirst(t, lang)`, `LowerWords` |

## 5 · Ask → `Rules/Ask/`, `Rules/Words/TextFoldRule.cs`

| Lab | C# |
|---|---|
| `ASK_RULES {listMax, offline, minMin, maxMin}`, `ASK_NUMS` | `AskIntentRule` constants and its number words |
| `askMinutes`, `askPlaces`, `askFill` | `Minutes`, `Places`, `Fill` |
| `foldText`, `findWords` (find-plan.js), `gaNorm` (game-ask.js) | `TextFoldRule.Fold`, `Words`, `Padded` (one fold) |
| `agProvider` + `D.guide.ask` + `sampleFn` | `AskEngineRule.Choose(AskSettings, AskDeviceFacts)` → Model or Offline with why (no_build, no_key, no_consent, offline, cap) |
| `agentSample`'s cap, timeout, `agErr` (`rate_limited`, `http_N`), the cancel | `FailureOf(status, timedOut, cancelled, stopReason)`, `Code`, `FallsBack`; a refusal added |
| `agNote(code)` | `NoteKey` (`ag_note_cap`, `ag_note_offline`) |
| `antSample`'s `tool_choice: {type: "none"}` at `n >= steps` | `ToolsAllowed(settings, step)`, `AskRequest.ToolChoiceNone` |
| `agContext(where)` | `AskContext` + `AskRequestRule.ContextJson` (fixed order, escaped) |
| `agPrompt(q, where, ctx)` + `agPrompt.text`'s game rule | `System(...)` (stable for a place) + `UserText(...)` (the turn's) + `Shape(...)` → `AskRequest` |
| `D.agent.maxOut` as `max_tokens` | `MaxTokens = max(max_out, 1024)` (README question 4), `Effort = "low"` |
| `agPhoto` (Photo of the view) | `AskRequest.AttachPhoto` (on the wall and the switch on only) |
| `agClean(t, turn)`, the streaming strip | `AskAnswerRule.Clean` → `AskCleaned {Text, Cites, Source}`, `Live` |
| `searchAnswer(q)`, its synonyms | `AskAnswerRule.Search(q, library, synonyms)` |
| `AGTOOLS`, `D.agent.pol` | `AskToolRule.All`, `Defaults`, `ReadOnly`, `WallOnly`, `PolicyOf` |
| `agTools`' `add` gates | `Offered`, `Manifest` |
| `only(list, set)` | `CheckIds` |
| `add`'s execute (Auto runs, Suggest / Confirm a chip, an error back to the model) | `Decide` → `ToolCallDecision` |
| `agListPlaces` | `ListPlaces` (each once, at most 5: the schema's maxItems) |
| `gaWords`, `gaStem`, `gaToks`, `gaAbout`, `GA_STOP`, `GA_ASKS`, `GA_RATIO` | `GameAskRule.Words`, `Stem`, `Tokens`, `About` → `GameAbout` |
| `gaSteps`, `gaCanH2`, `gaWrongOf`, `gaBand`, the ladder's index | `Steps`, `CanTakeOneOut`, `WrongOf`, `Band` → `YearBand`, `Next` |
| `gaGuarded`, `gaRule`, `gaKeys`, `gaSpoils`, `gaSentences`, answer.text's guard | `Guarded`, `ModelRule`, `SpoilKeys`, `Spoils`, `Sentences`, `Guard` |

## 6 · Data

| Lab | C# (`TileStories.Data`) |
|---|---|
| `D.guide.voice {set, live {provider, ids, model}, device {en, pt}, noRec, speed, speeds, answers.spoken}` | `GuideVoiceSettings` (+ `LiveVoiceSettings`); the cells are `ScopeCell` lists |
| `D.guide.at*` (atCap, atLong, atTeaserCap, atStoryMax, atHook, atIntroCap, atRule), the balloon table | `TourSettings` |
| `D.guide.atIntro` | `GuideDocument.intro_sets` (`IntroSet {set, keys}`) |
| `D.wall.offers.often`, `D.wall.routeRules.ambient {on, s}`, `D.guide.askCaptions` | `OfferSettings` |
| `D.agent {model, maxOut, steps, timeout, cap, photo, ctx, general, links, actions, pol}`, `D.guide.ask` | `AskSettings` (never a key) |
| `D.guide.ga*` | `GameAskSettings` |
| `D.tour.tours[point].src`, `D.tour.guideSteps[]` | `GuideScript {source, steps}`, `GuideStep` (`text`, `more`, `tags`, `kind`, `request_*`, `recipe`, `where`, `on_wall*`, `on_wall_time`) |
| voicebench's set manifest | `VoiceSetManifest`, `VoiceLineEntry` |

`_6.3_M1_Data_Kit/schemas/guide.schema.json` is a draft that disagrees with the Lab: `voice.live` and `voice.device` are booleans,
`voice.speeds` a list of numbers, `voice.answers` a string. README question 9.

## 7 · The Lab checks

| Lab check | C# |
|---|---|
| test10l [order] ×3 | `GuideVoiceResolverTests.Order_*` (mutation V1: test10l's MUTATE "answers as lines") |
| test10l [live] ×5 | `Live_DerivesFromTheSet_*`, `Live_AChosenProviderWins_*` (V4: "the live voice not the set's") |
| test10l [keys] ×3 | `Keys_*` ("the published Lab" read as `LiveAllowed` false) |
| test10l [device] ×1 | `Device_*` |
| test10l [visitor] ×5 | `Visitor_*` (V10: "the phone's voice not for answers") |
| test10l [speed] ×4 | `Speed_*` (V11: "the visitor's speed ignored"; Unity's `AudioSpeedRule.Next` for the chip) |
| test10l [label] ×2 | `Label_*` |
| test12o [stage] ×2 | `GuideTourTests.Stage_*` (S4: test12o's MUTATE "the fallback ignored") |
| test12q [word] and the fall (rules part) | `Moment_*` (T8: test12q's MUTATE "one word for every version"), `Stage_TheStepsWhere_*`'s flip card |
| test12o [leash], [spring] | **not ported**: the balloon's leash and spring (`BalloonLeashRule`), the world tour's view block (§8) |
| test12o [look] | M3's `WallSessionRuleTests.LookAway_*` |
| test13u [ask] ×3 (minutes, no time, askPlaces) | `GuideAskTests.Minutes_*`, `Places_*` |
| test13u [ask] the nearest notch | **not ported**: Routes' `routeNotchFor` |
| test13w [pace] ×7 | `GuidePacingTests.AnAmbientOfferAt3_*`, `AtMostThreeAsks_*`, `NothingDuringASolemnScene_*`, `TwoIgnoredDoubleTheGap_*`, `TheInTourAsks_*` |
| test13z [pace] ×5 | `AShow_*` (P5: test13z's MUTATE "the pace always lets a show speak") |
| test14b [notnow] | `AShow_*`'s last assertion |
| test9t's intro checks (kernels) | `GuideIntroTests.Picker_*` |
| test9w's detection and ladder (kernels) | `GuideGameAskTests.About_*`, `TheLadder_*` |
| test9e / 9f / 9ja / 9l / 13b / 13d's gate checks (kernels) | `GuidePacingTests.TheTipsFixedGates_*`, `AFreeMoment_*` |
| test15d's answer-open checks (kernels) | `TheAnswerOpen_*` (M2: "an offer over an answer") |
| test9c, test10n / test9x | `Order_*`, `TheKey_*` |

## 8 · Left out of this kit, and why (the 20 %)

- **The tour from the card's builder** (`tourFromCard`, `GuideTourBuilder.FromCard`): the fact keys (never a fact twice, numbers and
  names as keys), each block kind's words (`AT_RULES`' 27 kinds), the teaser's hook and cover list, Tell me more's deep parts and their
  pass, the recap, the AI lines. A large text builder of its own; the kit ports the parts every tour reads (the warm intro lines, the
  join, sentences, caps, minutes). It is the next guide kit's first item.
- **The guidance scheduler's limits and scores** (`gdPick`: the pace and ratio by Audience × Depth, caps, gaps, freshness, the stage of
  the visit, learning, Why not now?) and the catalog: the kit ports the fixed gates only.
- **Tell me more, the saved place, the tour's end, the ✦ menu** (`tell-more.js`, `saved-place.js`, `tour-end.js`): their state and
  views; What next? is the Album's.
- **The balloon's leash and spring**, the tour's movement, the demo hand, the tour's scroll, the highlight's look, the panels' look: views
  (Phase A / B).
- **The mascot**: the director, gestures, the insisting ladder (`mascot/attention.js`), idle, props, models.
- **Ask's runners**: the transport (HTTP, streaming, the tool loop's messages), the secure store's host, the tools' runners (`set_time`'s
  parse is `time-games.js`' `AskTimeParse`, WallTime / Play), `show_how`'s words (guidance's App items).
- **The voice's coverage** (`voice-coverage.js`: the line registry, Coverage, the offered sets) and the music bed's rules: the Editor's
  readiness report and the voice host.
- **Game-ask's block finder** (`gaWhere`), the number words in the guard (`gaNumWords`), the pause and its clock.
- **The Portuguese contractions of a place's name** in an intro line (`nameIn`, `at.this`: "de este" → "deste"): Localization's job once
  the words move there.

## 9 · What the kit replaces or adapts in the Unity project (read only, 2026-12-01)

A grep of `Assets/Framework` for guide, tour, voice, Ask, mascot, offer, guidance and caption types found no Guide domain and none of the
kit's type names. What exists:

| Today in `Assets/Framework/` | With this kit |
|---|---|
| `Services/Runtime/Audio/AudioSpeedRule.cs` (Narration, Wide, Off; `Next`) | **reused** by `GuideVoiceResolver` (the voice's speeds and the chip); the Lab's `AUDIO_SPEEDS` copy is not ported |
| `Services/Runtime/Secrets/SecretStore.cs` (`SecretNames.AskApiKey`, `ISecretStore`, the Android keystore) | **stays**; the Ask host reads `Has` into `AskDeviceFacts.HasKey` and gives the key to the transport only; no rule names it |
| `Services/Runtime/Rules/Consent/ConsentRule.cs` (M2's, already in Unity) | **reused**: `ConsentAnswer` gates the model (README question 1 proposes `SendKind.AskQuestion` beside Metrics) |
| `Services/Runtime/Audio/IAudioOutput.cs`, `Card/Runtime/Audio/CardAudioService.cs` | **pattern**: `GuideVoiceService` (the host) plays clips through `IAudioOutput` as `CardAudioService` does; `AudioInterruptionRule` for the app's pause |
| `Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs` (the card's Audio Guide block) | **stays**: its own file; the tour skips the block ("the guide already speaks", `AT_RULES.audio_guide`) |
| `Services/Runtime/Audio/VttRule.cs` | **stays** (a video's captions); the guide's captions come from the line's words and `ReadAlongRule` |
| `Services/Runtime/Speech/VoiceStateMachine.cs`, `ITranscriber.cs` (the search's voice input) | **reused by the host** for Ask's spoken question; no kit type |
| `Find/Runtime/Data/SelectFilterSearchSettings.VoiceSettings` | **name kept apart**: the guide's is `GuideVoiceSettings` (VOICE_MAP §2) |
| `PoiEditor/Editor/Kit/POIEditorToolWindow.DomainTest.cs` `TestGuideState` | unrelated (the Editor's Test sub-foldout); the Guide tab's Test rows are `guide.test.*` |
| the M1 skeleton's "one voiced tour step" (being built now by the Unity builder) | **adapts**: its clip key must be `VoiceLineKey.Key` (the same FNV-1a); if M1 wrote its own hash, it moves to this rule (README question 2) |
| a Guide domain | **new**: `Framework/Guide/` (L9 `TileStories.Guide`), born with this kit |

## 10 · Findings and deliberate differences

- **Times in visit seconds.** The Lab's pace and gates count ms; the kit counts seconds (the visit clock), so 4 minutes is 240.
- **"The published Lab"** has no live voice; Unity has no published Lab: a build without a live voice (`LiveAllowed`) is the release
  build. The words say "this device" and "this build" where the Lab said "this page".
- **The palace's written tour is about 2 minutes**, not the Lab's fixed 3 (`tourMinutes`' default for a written tour): the kit computes
  every tour's minutes from its words (README question 11).
- **`offerFirst`** in the Lab sorts a kind outside its order first (`indexOf` −1); the kit leaves such a kind out.
- **The intro line's lower case** follows the language's list of common words (`AT_LOWER`), as the Lab; a name keeps its capital.
- **Ask's prompt is split** into a stable system text (the place's library and the rules) and the turn's user text (the language, the
  audience, the context, a game's rule, the question), so the system can be cached and the visitor's words never sit among the rules.
- **The request's tokens**: the Lab sent `max_tokens` 400; the kit asks at least 1024 with effort low (README question 4).
- **A refusal** (`stop_reason` "refusal") is a failure like a timeout: the note and the offline answer.
- **One fold**: Ask's time parser, the game detection and (later) the finder share `TextFoldRule`.
- **Seen failing once:** 207 mutations in `_compile_check/mutate.py` (P, K, R, V, S, T, I, M, G, A, E, Q, N, O, X), the Lab tests'
  `MUTATE` twins among them (V1, V4, V10, V11, S4, T8, P5); README §6 has the result.
