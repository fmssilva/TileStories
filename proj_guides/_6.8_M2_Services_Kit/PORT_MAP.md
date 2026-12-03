# 6.8 · The M2 Services kit's port map

Every Lab function of the sources this kit covers and every Lab Node check on them, with its C# home or the reason it stays out.
Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/`. C# paths are under this kit (`Runtime/`, `Tests/EditMode/`).
Part 1 (§1-§9): profile, scope, words, motion, consent. Part 2 (§10-§14, 2026-11-30): media records and effects. Parts 3 and 5
(§15-§21, 2026-12-02): the words importer; save slices, the study's instruments, the outbox, the visit clock, the device tier, the
network, offline forms, packs, the media source. K3 (§22): round L2e. K4 (§23, 2026-12-03): part 4, the app shell (the four formats, the
router, the screens' registries, the launch and the first pages, the foot control slot).
The M2 parts the kit still leaves out (the views, the offline rules' runners) are listed in §8 and §23 with their reasons.

## Counts

| | Ported | Not ported | Total |
|---|---|---|---|
| `src/core/scope.js` functions | 33 (one of them, `scopeExpandAll`, for one field) | 15 (the Lab's migrations, the path walk, the page's options now, the card's classes) | 48 |
| `src/core/profile.js` functions | 6 | 8 (the page's state, the browser's environment, the guide's liveliness, the Editor's bar) | 14 |
| `src/services/language.js` functions | 9 (`fmtList` partly) | 10 (the language now, names, readiness, the AI's language, the page's `lang` attribute) | 19 |
| `src/services/motion.js` functions | 4 | 7 (the motion now, durations and cut sets: the theme's tokens) | 11 |
| `src/feedback/feedback-plan.js` functions | 2 (`fbEvent`, `fbAnonId`) | 7 (the Feedback domain's block) | 9 |
| `src/feedback/feedback.js` + `feedback-opinion.js` | the consent's gate and the opinion's id (`fbConsentDue`, `fbLog`'s gate, `fbStart`'s id, `fbStudyEnd`'s id) | views, the outbox, the experiments, the Editor part (Feedback) | |
| Lab data blocks | `TEXT_STEPS`, `DEPTH_LEVELS`, `MOTION_LEVELS`, `MOTION_KINDS`, `LANGPICK` (codes and locales), `SCOPE_DIMS`, `SCOPE_KINDS`, `SCOPE_KNOB_SLOTS`, `FB_EVENT_FIELDS`, `FB_EVENT_KINDS` as rule tables; `D.app.audiences` / `times` / `depth` / defaults, `D.wall.langs`, `D.app.feedback` as Data records | `SCOPE_FIELDS`' Lab paths (§1), `IMP_M3`, `SCOPE_RENAMED`, `AUDN`, `MOTION_EASE_OF`'s CSS curves | |
| Lab **Node** checks (test10i, test10o, test10r, test11k) | **97** (a few partly: the other clauses belong to the theme or the Editor) | **25** (theme tokens 6, the Lab's migrations and path walk 9, the language now 4, static scans of `src/` 2, typed C# makes them moot 4) | **122** |
| Lab **browser** checks with a pure kernel | **9** kernels (test11n ×3, test11s ×2, test13p, test10p, test15f ×2) | the rest are Editor and phone flows → Phase B scene flows | |
| **Part 2:** `src/core/media.js` functions | 14 (`mRec`'s defaults as `MediaRecord`'s) | 22 (the file readers, the use walk, the pickers, the prices and the quote, Make media, the palette) | 36 |
| **Part 2:** `src/core/effects.js` functions | 8 (`effectKnobs` and `effectMerge` partly: a flat map) | 14 (the library's readers, the Editor's words and uses, the page's context, the Lab's look builders) | 22 |
| **Part 2:** Lab data blocks | `MEDIA_KINDS`, `MEDIA_ROLES`, `MEDIA_HOW`, `MEDIA_RIGHTS`, `MEDIA_TWIN_KINDS`, `MEDIA_REVIEW`, `MEDIA_TIERS`, `MEDIA_SURE`, `MEDIA_FIELDS`, `EFFECT_FORMS`, `EFFECT_CUES`, `EFFECT_COSTS`, `EFFECT_INTENSITY`, `EFFECT_KINDS` (without the knob lists) as tables; `D.media`'s record as `MediaRecord`, `media/<home>.json` as `MediaDocument` | `MEDIA_PROVIDERS`, `MEDIA_PRICES`, `MEDIA_MAKE`, `MEDIA_SOURCES`, `MEDIA_PROTOTYPE`, `EFFECT_LABELS`, `EFFECT_VALUES`, the looks (`D.effects.looks`, `D.blocks.motions` / `effects`), `D.effects.picks`, `D.app.effectPolicy`, `D.wall.onWall`, `D.wall.budget` (M3's and 1.5's data) | |
| **Part 2:** Lab **Node** checks (test12s ×13, test11v [build] ×3, test12b [ready] / [still] ×5, test13z's ambient cost ×1) | **17** (several partly: §12) | **5** (the quote, the providers' rights, Make media, the published files, the static scan of `src/`) | **22** |
| **Part 2:** Lab **browser** checks with a pure kernel | **3** kernels (test11v [resolve] ×3) | the real clicks (test11v's Phone motion, [library]), test12b's label pass, test12t's hosts → Phase B scene flows | |
| **Parts 3 + 5:** `tools/words_csv.js` + `src/core/words.js` (the words' shape) | the CSV reader, the check, `TAud`'s cells (§15) | the build's out-of-date gate, `TXT`'s key fallback, the views | |
| **Parts 3 + 5:** `src/services/slices.js` | 5 (`SAVE_SLICES`, `SESSION_STATE`, `sliceOf`, `forgetVisitor`, `forgetPart`) + check_structure.js's unsliced | 3 (`sliceDropStore`, `LAB_STORES`, the views) | 8 |
| **Parts 3 + 5:** `src/services/network.js` | 6 (`netNow` as the state, `netLive`, `netWifi`, `netSlowMs`, `netForm`, `netFollow` + its taps and timers) | 6 (`netPaint`, `netSay`, `emit0`, `askOfflineNote`, `netDemo`, the Editor part) | 12 |
| **Parts 3 + 5:** `src/services/offline.js` | 4 (all) | 0 | 4 |
| **Parts 3 + 5:** `src/services/packs.js` | 8 (`packMayLoad`, `packLoad`, `packRemove`, the `net.changed` joiner, `packOver`, `packState`, `packOfferDue`, `P.packs`) | 7 (`packSize`: part 2's meter; `packOfferShow`, `packOfferPaint`, `packPaint`, `packRowHtml`, the Downloads section, the Editor parts) | 15 |
| **Parts 3 + 5:** feedback's outbox and session (`fbSend`, the `net.back` joiner, `fbStart`'s session) | 3 | 2 (`fbOutboxJson`, `fbSheetCsv`: the Lab's views) | 5 |
| **Parts 3 + 5:** `visitClock` (route-plan.js), `GD_VISIT_GAP` (guidance) | 2 | `routeOverNotice` (Routes, M10) | 3 |
| **Parts 3 + 5:** Lab checks | `words_csv.js --check`; test15p [slices], [forget], [tips] kernels; check_structure.js unsliced; test13c [clock] ×3; test15i [offline], [slow], [packs] kernels | the real clicks (Phase B) | |
| **K4:** `core/theme.js` formats, `screen/device.js`, `screen/router.js`, `screen/start.js`, `screen/choose.js`, `screen/explore.js`'s sections, `phone/settings.js`' areas, guidance/service.js's first pages, the foot controls | 13 rule types (§23), every function of the router, the format rule, the pages' run | the views, the Lab's frame, `viewAs`, `gdPagesPreview`, `tcBack` (§23) | |
| **K4:** Lab answers compared | 22 sizes, 4 devices, 4 formats, 17 screens, 7 overlays, 17 sections, 23 actions; Choose 1296, Settings 24, Explore 64, the chrome 448; 11 router and 22 first-pages scripts, every step | | |
| NUnit tests in the kit | **160** in 28 fixtures (71 in part 1, 27 in part 2, 30 in parts 3 + 5, 18 in K3, 14 in K4) | | |

Rule types: 37. Parts 3 + 5: 15 (§15-§19: `WordCsvRule`, `WordOwnerMap`, `WordImportRule`, `WordFileJson`, `SaveSliceRegistry`,
`SessionIdRule`, `MetricEventList`, `SessionLineRule`, `OutboxRule`, `VisitClockRule`, `DeviceTierRule`, `NetworkRule`,
`OfflineFormRegistry`, `PackRule`, `MediaSourceRule` with `MediaMoveRule`; their tables `SaveSlices`, `SaveFileRule`, `EventListV1`,
`OfflineRule`); Services record files + 3 (`WordFile`, `DeviceTierRecords`, `DeviceStateRecords`), Data + 1 file (`ServicesPolicy`).
Part 1: 12 (`ProfileValues`, `ScopeDeclarations` with `ScopeField`, `WordCellRule`, `LanguageRule`, `LanguagePacks`, `FormatRule`,
`ProfileRule`, `TextStepRule`, `ShownRule`, `MotionRule`, `ConsentRule`, `MetricsEventRule`; `ScopeDimensions` and `ScopeOptions` are
their inputs). Part 2: 10 (`MediaVocabulary`, `MediaLibraryRule`, `MediaLabelRule`, `MediaCreditRule`, `MediaReadyRule`, `MediaLadderRule`,
`EffectKinds`, `EffectGateRule`, `EffectResolver`, `EffectBudgetRule`; `MediaRungContext`, `WallPlane`, `EffectLookFacts`, `EffectFormDecl`
and `EffectUseFacts` are their inputs). Services records: 4 (`ScopeCell`, `ShownTags`, `VisitorProfile`, `MediaRecord` with its parts
`MediaProvenance`, `MediaEvidence`, `MediaMake`, `MediaFits`). Data records: 4 files, 9 classes (`ProfilesDefinition`,
`AudienceDefinition`, `DepthDefinition`, `DepthPrepared`, `WallLanguages`, `WallLanguage`, `FeedbackSettings`, `FeedbackExperiment`,
`MediaDocument`).

## 1 · `src/core/scope.js`

| Lab | C# |
|---|---|
| `SCOPE_DIMS` | `ScopeDimension` (enum, the fixed order) and `ScopeDimensions.Order` |
| `SCOPE_KINDS`, `SCOPE_WORD_KINDS` | `ScopeKind`; `ScopeField.DimensionsOf`, `ScopeField.IsWord` |
| `SCOPE_KNOB_SLOTS` | `ScopeDeclarations.KnobSlots` |
| `SCOPE_FIELDS` (the Lab's paths: `D.app.theme.*`, `D.card.secCfg.*`, `D.guide.azuModel`, the words' families) | **not ported as paths**: Unity's paths are those of M2's documents, decided with the data. M2 declares each field once (README question 2). The kinds, the knob slots and the matching are ported |
| `scopeDeclare` | `ScopeDeclarations.Declare` |
| `scopeOptions` | `ScopeDimensions.Options` (the host builds it from each dimension's owner) |
| `scopeMatch` | `ScopeDeclarations.Matches` |
| `scopeDims` | `ScopeDeclarations.DimensionsOf` |
| `scopeField` | `ScopeDeclarations.Find` (a full path wins over a template; remembered per path) |
| `scopeIsDesign`, `scopeIsWord` | `ScopeField.IsDesign`, `ScopeField.IsWord` |
| `scopeOwn` | `ScopeField.Own` (`OwnByStyle`, `OwnValue`). The Lab's `SCOPE_SHIPPED` (a plain value remembered as the style's own when expanded) is not kept: M2 declares every design field's own value |
| `scopeKey` | `ProfileValues.Key` |
| `scopeKeyOpts`, `scopeKeyCtx` | `ProfileValues.OptionsOfKey` |
| `scopeNow` | not ported: the phone's options now are the ProfileService's (`ProfileRule.Options(...).ToScope(lang)`) |
| `scopeEmpty` | inline (`string.IsNullOrEmpty`; an absent cell is empty too) |
| `scopeTable` | not ported: its plain-value guard is the C# type (a declared field is `List<ScopeCell>`) |
| `scopeCell` | `ProfileValues.Cell` |
| `pv` | `ProfileValues.Get` (declared fields only; an undeclared field is read directly) |
| `DEPTH_LEVELS`, `scopeImp`, `depthLevelOf`, `depthTh` | `ShownRule.DepthLevels`, `Importance`, `DepthLevelOf`, `Threshold` |
| `scopeTagsOff`, `scopeShown`, `scopeShownSome` | `ShownRule.Off` (`ShownOff` flags), `IsShown`, `ShownForSome`. The place's own branch (`depthPlaceOk`, its hierarchy rank) is the wall's (M3) |
| `stepImp`, `stepShown` | `ShownRule.StepImportance`, `StepShown` |
| `scopeTagSet` | `ShownRule.Set` (`ShownTag`) |
| `IMP_M3`, `scopeImpM3`, `impClassOf`, `impM3Items`, `impM3Apply`, `impM3Place`, `scopeMoreImp` | **not ported**: M3 "wow first" ranks the Lab's old untagged items once (a migration), and `impClassOf` reads the card's block kinds (Card, L8). Unity's walls start with tags. `scopeMoreImp`'s class default goes with the card |
| `scopeTagsMigrate`, `scopeStepWordsMigrate`, `scopeWordExpand`, `scopeOtherKeys`, `scopeRekey`, `SCOPE_RENAMED` | **not ported**: the Lab's own migrations of older configs (three audiences, hidden stores, Talkativeness). No Unity data holds those shapes; the M1 data split migrates Unity's own config |
| `scopeCombos` | `ScopeDimensions.Combos` |
| `scopeCells` | `ProfileValues.AllCells` → `ScopeCellView` |
| `scopeSet` | `ProfileValues.Set` (fill is an argument: the Editor passes its "Filling an empty field") |
| `scopeWordLangSet` | not ported: the Editor word box's write by a path with a language (its `data-path`); Unity's word box calls `WordCellRule.Set` |
| `scopeWordCell`, `scopeWordIsCells`, `scopeWordSet`, `scopeWordFill` | `WordCellRule.Cell`, `IsCells`, `Set`, `Fill` |
| `scopeExpandPaths` | not ported: the path walk over `D` |
| `scopeEmptyAll` | `ProfileValues.EmptyAll` (the caller lists the fields: `ScopeFieldValue`) |
| `scopeFull` | `ProfileValues.Full` |
| `scopeExpandAll` | `ProfileValues.Expand` for one field (the value into every cell). The walk over every declared path is the M2 migration's, Editor only |

## 2 · `src/core/profile.js`

| Lab | C# |
|---|---|
| `P.profile` | `Runtime/Records/VisitorProfile.cs` |
| `PROFILE_AUDIENCES`, `PROFILE_LENGTHS` | `ProfileContext.Audiences`, `Lengths` (from `ProfilesDefinition`, never a list in code) |
| `PROFILE_MODES`, `PROFILE_TEXTS`, `PROFILE_MOTIONS` | the values `VisitorProfile` documents; `TextStepRule.Steps`, `MotionPick` |
| `TEXT_STEPS` | `TextStepRule.Steps`, `Step`, `TextOf` |
| `D.app.audiences`, `D.app.times`, `D.app.depth`, `D.app.defaultAudience`, `D.app.defaultLength` | `Runtime/Data/ProfilesDefinition.cs` |
| `AUDN` | not ported: the Editor's English names |
| `profileDefaults` | `ProfileRule.Defaults` |
| `profileOne` | `ProfileRule.One` |
| `profileAudience` | inside `ProfileRule.Options` |
| `profileOptions` | `ProfileRule.Options` → `ProfileOptions` (the age band from data: `ProfileContext.AgeBands`) |
| `profileResolve` | `ProfileRule.Resolve` → `ResolvedProfile` (`knobsAt` is the theme's cells) |
| (the mode inside `profileOptions`) | `ProfileRule.Mode` |
| `profileEnv` | not ported: the browser's `matchMedia`; the host fills `ProfileContext.PhoneMode` and `PhoneReduce` from the device |
| `profileNow`, `audienceNow`, `audienceDef`, `lengthNow` | not ported: the ProfileService's state (resolve once per change) |
| `guideLife` | not ported: the Guide's (it reads `AudienceDefinition.mascot_life`) |
| `setProfile` | not ported: the ProfileService's one write and its `ProfileChanged` event |
| `profileDims` | not ported: the Editor's scope bar (options plus the language) |
| `profileForget` | its rule: `ProfileRule.Defaults`; the act is the ProfileService's |

## 3 · `src/services/language.js`

| Lab | C# |
|---|---|
| `LANGPICK` | `LanguageRule.Catalog` (codes and locales; the names are the Editor's Add list) |
| `D.wall.langs` | `Runtime/Data/WallLanguages.cs` |
| `langLocales`, `langLocaleOf` | `LanguageRule.LocalesOf`, `LocaleOf` |
| `langResolve` | `LanguageRule.Resolve` → `LanguagePick` (`why` as `LanguageWhy`) |
| `langEnv`, `langNow`, `langLocale` | not ported: the LanguageService's state (`Resolve` gives the locale) |
| `langName`, `langNameEn` | not ported: names are the wall's records and the Editor's |
| `langsOffered` | not ported: 8.1 Ready for visitors (the Editor; it reads the voices) |
| `aiLanguage` | not ported: the Guide's agent (it reads its pack) |
| `withLang` | not ported: the LanguageService's "for a moment" (state) |
| `wordFor` | `WordCellRule.For` (a list per cell stays out: §8) |
| `fmtNum` | `FormatRule.Number` (`CultureInfo`) |
| `fmtList` | `FormatRule.List`, **partly**: Unity has no `Intl.ListFormat`, so the caller passes the language's own "and" from the word table |
| `langPacks`, `langPack`, `langPackMissing` | `LanguagePacks` (`Add`, `Get`, `Missing`); `list.serial` is `LanguagePacks.WithServiceParts` |
| `langMark` | not ported: the page's `lang` and `dir` attributes (the screen reader's language: the view) |

## 4 · `src/services/motion.js`

| Lab | C# |
|---|---|
| `D.app.motion` (`reduced`: fade / cut) | `ReducedTransition` (the field lives in `app/components.json`'s motion: M2's data split) |
| `MOTION_LEVELS` | `MotionLevel` |
| `MOTION_KINDS` | `MotionRule.Kinds` (15 kinds, the same names) |
| `reduceMotionFor` | `MotionRule.For` → `MotionResolved` (`why` as `MotionReason`) |
| `motionLevelOf` | `MotionRule.LevelOf` |
| `motionOfFor` | `MotionRule.Of` → `MotionForm` (an unknown kind throws) |
| `motionEase`, `MOTION_EASE_OF` | `MotionRule.EaseName` (Unity's EasingMode names; the CSS curves are the Lab's) |
| `motionNow`, `reduceMotion`, `motionCalm`, `motionOf`, `scrollBehavior` | not ported: the MotionService (`Of(kind, resolved, reduced)` once resolved; a scroll is smooth when `scroll to` plays) |
| `motionMs`, `motionCutSet` | not ported: the theme's duration tokens (Services.Ui, `ThemeResolver`) |

## 5 · Feedback: the consent and the event

| Lab | C# |
|---|---|
| `fbConsentDue` | `ConsentRule.Due` |
| `fbLog`'s gate (`P.fb.consent === "yes" && fbMetricsOn()`) | `ConsentRule.MaySend(SendKind.Metrics, ...)` |
| (crash reports: none in the Lab) | `ConsentRule.MaySend(SendKind.CrashReport, ...)`, PROPOSED (README question 3) |
| (a correction or the opinion needs no consent) | `MaySend(ContentMessage / Opinion)` true |
| `fbStudyEnd`'s id (`P.fb.id` or "answers only") | `ConsentRule.OpinionId` |
| `fbAnonId` (and `FB_RULES.id_len`) | `ConsentRule.NewAnonymousId`, `IdAlphabet`, `IdLength` |
| `FB_EVENT_FIELDS`, `FB_EVENT_KINDS`, `FB_RULES.schema` | `MetricsEventRule.Fields`, `Kinds`, `Schema` |
| `fbEvent` | `MetricsEventRule.CleanDeclared` → `MetricsEvent` (K3: `Clean` retired with L2e's `FB_EVENT_KINDS`, §22.1); `Pairs` (what a sender writes) |
| `fbBase` | `MetricsVisit` (the host fills it from the profile and the consent's state) |
| `D.app.feedback` | `Runtime/Data/FeedbackSettings.cs` (namespace `TileStories.Feedback`) |
| `fbMessageText`, `fbHash`, `fbPick`, `susScore`, `ueqsScore`, `fbSheetRow`, `fbCsv`, `FB_SUS`, `FB_UEQS` | **not ported**: the Feedback domain's block (FeedbackMessageRule, ExperimentRule, QuestionnaireScoreRule, StudySheetRow) |
| `fbConsentShow`, `fbConsentDraw`, `fbConsent`, `fbStart`, `fbApply`, `fbVariantOf`, `fbSend`, the outbox, the Editor part | **not ported**: the ConsentView, the FeedbackOutbox, the experiments (Feedback) |

## 6 · The Lab's checks

| Lab check | NUnit |
|---|---|
| test10i [expert] ×3 | `ServicesProfileRuleTests.Expert_*` |
| test10i [expert] a new audience keeps the Depth | `ServicesProfileRuleTests.Independent_*` (its `setProfile` and `profileChanged` are the ProfileService's) |
| test10i [band] ×2 | `Band_FromTheAudience_AnUnknownAudienceIsTheDefault` |
| test10i [look] ×3 | `Look_EveryAudienceOpensOnTheWallsStyle_TheVisitorsOwnWins` |
| test10i [mode] | `Mode_VisitorThenWallThenTheme_PhoneAndFollowAreThePhones` |
| test10i [order] the knobs, Playful's cells, Sharp | `Order_TheKnobsAreTheCellOfStyleAndMode_WhateverTheAudience` |
| test10i [order] the text step after the style; Phone as M | `TextStep_SizesAfterTheStyle_*` (the 16 and 17 px bodies are the theme's tokens), `TextStep_PhonePreviewsAsM_*` |
| test10i [order] Reduce Motion | `Order_ReduceMotion_TheVisitorsThePhonesOrTheWalls` |
| test10i [order] the colours; the phone's classes | **not ported**: the theme's tokens and the root's classes (Services.Ui, `ThemeResolver`; Phase A) |
| test10i [forget] | `Forget_EveryFieldBackToANewVisitors`; "nothing in D changed" is moot (`Defaults` writes nothing) |
| test10o [resolve] ×14 | `ServicesLanguageRuleTests` (all 14) |
| test10o [word] ×5 (asked, blank, none, blank everywhere, no entry) | `ServicesWordsTests.Word_*` |
| test10o [word] the language now; a string is itself; a list per language | **not ported**: the LanguageService's state; moot in typed C#; list words (§8) |
| test10o [format] ×8 | `Format_ANumberInTheLanguagesForm`, `Format_AList_*` (French: the caller's word) |
| test10o [packs] ×4 | `Packs_*` |
| test10o [packs] withLang ×3 | **not ported**: the LanguageService's state |
| test10r [rule] ×4 | `ServicesMotionRuleTests.Rule_*` |
| test10r [kinds] ×8 | `Kinds_*` |
| test10r [asked] ×2 | **not ported**: scans of the Lab's `src/`. Unity's twin is a guard over its own code when the MotionService lands |
| test10r [tokens] the Reduced option, the cut set, the fade token | **not ported**: the theme's tokens |
| test10r [tokens] profileResolve carries the motion; motionEase | `ServicesProfileRuleTests.Order_ReduceMotion_*` (Calm with the phone asking), `ServicesMotionRuleTests.Ease_*` |
| test11k [declare] ×4 (kind, own dims, star, undeclared) | `ServicesScopeDeclarationTests.Declare_*` |
| test11k [declare] the shipped declarations | partly: `Declare_TheFourteenKnobSlots` (the Lab's paths: §1) |
| test11k [declare] an unknown kind | **moot**: `ScopeKind` is an enum |
| test11k [key] ×5 | `Key_*` |
| test11k [read] ×6 | `ServicesProfileValuesTests.Read_*` |
| test11k [read] an undeclared path; a plain value is an error | **moot**: no path walk; a declared field is typed as cells |
| test11k [write] ×11 | `Write_*` and `Declare_FullPathWinsOverTemplate_AndANewDeclarationIsSeenAtOnce` |
| test11k [write] an undeclared path; a plain value; the default fill is the Editor's | **moot** ×2; the Editor's setting (the rule takes `fill`) |
| test11k [cells] ×6 | `Cells_*`, `EmptyAll_*` |
| test11k [expand] a plain value into every cell; scopeFull | `Expand_APlainValueIntoEveryCell_AndFullPerCell` |
| test11k [expand] ×5 (a field in cells left alone, a wall field not set, an undeclared slot, the star walk, the count) | **not ported**: the migration's walk over every document (Editor only, M2's data work) |
| test11n [fill], [warn], [indep] (kernels) | `Write_ForEveryone_*`, `Write_OnlyThisOption_*`, `Write_AClear*`; `Read_AnEmptyDesignCell_*`, `EmptyAll_*`; `Independent_*` |
| test11s [tags], [edit]; test13p (kernels) | `ServicesShownRuleTests` (all 7) |
| test10p [phone] (kernel) | `Resolve_AnotherRegion_*`, `Resolve_OpensInTheFallback_*` |
| test15f [consent], [plan]'s event (kernels) | `ServicesConsentTests` (all 7) |
| test10j, test10s, test11l, test11m, test11n's clicks, test11s's phone, test15f's flows | Editor and phone flows: Phase B scene flows and the Editor's walk |

## 7 · What the kit replaces in the Unity project (read only, 2026-11-30)

| Today in `Assets/Framework/` | With M2 |
|---|---|
| `Services/Runtime/Words/CardLanguageRule.cs` (`Shown`: the visitor's choice, the developer's preview, else the wall's FIRST language) | `LanguageRule.Resolve`: the wall's own fallback field, the phone's language, Opens in, Another region. The developer's preview language becomes the `phone` argument (as the Lab's preview bar stands in for the phone). `Choices` / `Fallback` stay until wall.json's `languages` becomes `WallLanguages` |
| `Card/Runtime/Blocks/BlockFieldReader.Pick` (the shown language, else the wall's first, else any language the field has) | `WordCellRule.For`: **no other language stands in** (call 37 b, an empty word shows nothing). A decided behaviour change, applied when the card's words become cells |
| `Services/Runtime/Ui/Theme/ThemeModeRule.Shown` | `ProfileRule.Mode` (adds the visitor's Phone and the wall's follow) |
| `Card/Runtime/Data/CardConfigData.cs` `CardContainerSettings.reduce_motion` (the wall's switch: a video loop shows its poster) | the theme's motion knob, `MotionLevel.Calm` for that wall (a design cell) |
| `BlockBindContext.ReduceMotion` (set from `reduce_motion` in `CardContextBuilder`) | from `MotionRule`: until the block views ask `Of(kind)`, `LevelOf(resolved) != Follow` |
| `LocalizedEntry` (`lang`, `value`) and the WallTime kit's `LangCell` | `ScopeCell` (`key`, `value`): README question 1 |
| `Services/Runtime/Words/CardStrings`, `CardStringTable` (the interface words) | each domain's own word file (`<Domain>.words.json`, _6.0 §3; part 3's importer, §15), no fallback across languages (call 37 b); the content words stay inline as cells |
| `Services/Runtime/Metrics/ICardEvents`, `LogCardEvents` | stay: the metrics port passes every event through `ConsentRule.MaySend` and `MetricsEventRule.CleanDeclared` (a block's thumbs, stars or poll become `ev: "answer"`) |
| `Services/Runtime/Ui/Shared/UIAccessibility` (contrast, tap targets) | stays; the text size is `TextStepRule` |

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use.

## 8 · M2 parts left out of this kit, and why

- **Media records** and **effects**: ported in part 2 (§10-§14), once the Architect decided `MediaRecord` in Services (README question 4).
  What of them still waits is in §13.
- **The screens** (`screen/router.js`, the screen stack). Views and runners, with no pure rule beyond the router's own state.
- **The offline rules:** ported in part 5 (§18) from the Lab's L2c `services/network.js`, `offline.js` and `packs.js`. The card's offline look stays the card's (3.x states).
- **List words** (a block's items: a list per cell, `litems`). `ScopeCell.value` is one string; the list form waits for the card's items to become cells.
- **The Lab's migrations** (§1) and the path walk: Editor-only work for the data split, not rules.
- **What the visitor sees for a Depth beyond the tags** (a place's level, `depthPlaceOk`): the wall's, M3.

## 9 · Findings and deliberate differences

- **An empty audience list means everyone.** JsonUtility reads an absent `aud` as an empty list, so `ShownRule` treats `[]` as no tag. The Lab treats `[]` as no audience; its writes never store one.
- **The age band is data** (`AudienceDefinition.age_band`), where the Lab writes Fun = 7-11 in `profileOptions`.
- **The audiences and Depths are data** (`ProfileContext`), where the Lab's `profileOptions` reads its fixed `PROFILE_AUDIENCES` and `PROFILE_LENGTHS` while `scopeOptions` reads `D.app`.
- **No shipped-value memory.** The Lab remembers a plain value as the style's own when it expands a field with no own value declared (`SCOPE_SHIPPED`). In Unity every design field declares its own value.
- **Cells kept in order.** `ProfileValues.Set` keeps the cells in the combinations' order (stable keys for the canonical file). The Lab's table keeps insertion order.
- **A clear keeps its cell** with `""`. The canonical writer drops it (the schema's "an empty cell is absent"); reads treat both alike.
- **Numbers.** `FormatRule.Number` groups thousands with the culture's separator. JavaScript's `Intl` for pt-PT does not group a four-digit number (`1234,5`) where .NET writes `1 234,5`. Nothing in the Lab formats a number that large.
- **ASCII.** The rules' text uses plain ASCII (the kinds' descriptions, the dot in a look: "playful . dark").
- **Seen failing once:** 81 mutations, the Lab tests' `MUTATE` twins among them, each named in `_compile_check/mutate.py`; every one of the 71 tests turned red under at least one (README §5).

# Part 2 · Media records and effects

## 10 · `src/core/media.js`

| Lab | C# |
|---|---|
| `D.media[]`'s record, `mRec`'s defaults | `Runtime/Records/MediaRecord.cs` (`MediaRecord`, `MediaProvenance` = `source`, `MediaEvidence`, `MediaMake`, `MediaFits`). Field names are media.schema.json's (`input_rights`). Differences: a record with no review state is a **Draft** (the Lab's default is approved); `home` is the document's, not the record's; `labDraft` is not kept (§13) |
| the file `media/<home>.json` | `Runtime/Data/MediaDocument.cs` (format "media", version, home, records) |
| `MEDIA_KINDS`, `MEDIA_ROLES`, `MEDIA_HOW`, `MEDIA_RIGHTS`, `MEDIA_TWIN_KINDS`, `MEDIA_REVIEW`, `MEDIA_TIERS`, `MEDIA_SURE`, `MEDIA_FIELDS` | `MediaVocabulary.Kinds`, `Roles` (+ "oldmap", used by a Lab record and missing from the list), `How`, `Rights`, `TwinKinds`, `Review`, `Tiers`, `Sure`, `UseFields`; `WordOf` |
| `mediaId`, `mediaRec` | `MediaLibraryRule.IdOf`, `Find` (a bare id names its record too: media.schema.json's `still` holds one) |
| `mediaPacks` | `MediaLibraryRule.Packs` → `MediaPack` |
| `mediaAi` | `MediaLabelRule.Ai` → `MediaAi` (on a phone only `Used`: the bake keeps `make.how` alone) |
| `mediaAnimates`, `mediaIsRecon`, `mediaLabel` | `MediaLabelRule.Animates`, `IsReconstruction`, `Of` → `MediaLabel`; `Id` gives the Lab's ids |
| `mediaCredit` | `MediaCreditRule.Credit` (through `WordCellRule.For`: no other language stands in, call 37 b) |
| `mediaWordBlank` | `MediaCreditRule.Blank` |
| `mediaCredits` | `MediaCreditRule.Credits` → `MediaCreditLine` (one credit when every language reads the same, the cells' order aside) |
| `mediaProtoOnly` | `MediaReadyRule.ProtoOnly` (one step through `make.inputs`, as the Lab: README question 12) |
| `mediaProblems` | `MediaReadyRule.Problems` → `MediaProblem` (`MediaProblemKind`; the stage `""` / `"shipped"` as `MediaStage.Authoring` / `Shipped`; the plane as `WallPlane?`) |
| `MEDIA_PROTOTYPE`, `mediaRung` | `MediaLadderRule.Rung` → `MediaRung` (`MediaRungKind`; ctx as `MediaRungContext`). The Lab's prototype branch (a `labDraft` record plays in the prototype) is not ported: README question 8 |
| `mediaSrc`, `mediaUrl`, `mediaFileUrl`, `mediaByFile` | not ported: the loader (`IMediaSource`, Addressables) loads a record's `file`; the phone's label pass is a view |
| `mediaRecFiles` | not ported: the bake and the build's packer list the files |
| `mediaProv` | not ported: a music track's provenance is the music manifest's (the voice and music block) |
| `mediaRefs`, `mediaUsedBy`, `mediaOpts`, `mediaPicRefs` | not ported: the Editor's walk of the uses ("Used in N places") and its pickers |
| `mediaFocus` | not ported: the view's crop (the record keeps `focus`, 0-1) |
| `MEDIA_PROVIDERS`, `MEDIA_PRICES`, `mediaPriceRow`, `mediaProvider`, `mediaDays`, `mediaGenAllowed`, `mediaUsd`, `mediaQuote` | not ported: Authoring (5.7 `library.authoring`, after the pilot): MediaQuoteRule later |
| `mediaPaletteOf` | not ported: the asset maker's palette lock (Editor tooling) |
| `MEDIA_SOURCES`, `MEDIA_MAKE`, `mediaMakeKind`, `mediaSourcesOf`, `mediaSourceStart`, `mediaMakeForTemplate` | not ported: + Make media (3.3.4 `places.a-poi.media.make-media`, M4-M7) |

## 11 · `src/core/effects.js`

| Lab | C# |
|---|---|
| `EFFECT_FORMS` | `EffectForm` (Full, Calm, Reduced, Still: the gate only moves right) |
| `EFFECT_CUES`, `EFFECT_COSTS`, `EFFECT_INTENSITY` | `EffectKinds.Cues`, `CostPoints`, `Intensity` (PROPOSED values, as the Lab's) |
| `EFFECT_KINDS` | (K3: the kit's `EffectKinds.cs` is a mirror of Unity's newer one, never copied) `EffectKinds.All` → `EffectKind` (name, title, home node with its EditorIndex id, surface, motion kind, duration knob, strength knobs). The knob lists stay with each kind's Editor rows |
| a look (`EffectDefinition`) | `EffectLookFacts` with `EffectFormDecl` (Missing, Same, Still, Changes): what the rules read; the host fills it from M3's look record. Knobs: a flat map, a nested knob by its dotted path |
| a use (`EffectUse`, "Media here") | `EffectUseFacts` (look, intensity, cue, placement, `WhenFitsHome` from WallTime's `whenFitsHome`) |
| `effectGate` | `EffectGateRule.Gate` → `EffectGate` (`Form`, `How` as `MotionForm`, from `MotionRule.Of`: no second motion table); `DeclOf` |
| `effectResolve` | `EffectResolver.Resolve` → `ResolvedEffect` (`Knobs`, `Ease` through `MotionRule.EaseName`, `Number`); the fade's ms is an argument (the theme's token) |
| `effectKnobs`, `effectMerge` | partly: the host's flat map and the form's overlay by key |
| `effectLook` | `EffectResolver.Find` |
| `effectProblems` | `EffectBudgetRule.Problems` (+ a look of no known kind is a problem: the Lab would throw) |
| `effectCost`, `effectAlone` | `EffectBudgetRule.Cost`, `Alone` |
| `effectBlocks`, `effectLib`, `effectLooks`, `effectNamesOf` | not ported: the library's readers (the host gathers the looks from each home) |
| `effectKindOf` | moot: a look's kind is a field |
| `effectLabel`, `effectValueWord`, `EFFECT_LABELS`, `EFFECT_VALUES` | not ported: the Editor's knob words (5.2) |
| `effectCtxNow` | not ported: the MotionService's state (`ResolvedProfile.Motion`, `ReducedTransition`, the fade token) |
| `effectWallUses` | not ported: the host gathers the wall's and the places' uses |
| `effectWhen` | not ported: a use's When is WallTime's (`TimeTag`) |
| `effectUsesOf` | not ported: the Editor's "Used by N" |
| `effectRegion`, `effectPoint`, `effectTap`, `EFFECT_REGION_*`, `EFFECT_POINT_BASE`, `D.effects`, `D.app.effectPolicy`, `D.wall.onWall`, `D.wall.budget` | not ported: the Lab's looks and uses are data (M3's wall-life.json, 2.4's marker looks, 1.5's policy). Some are the tests' fixture (`LabEffectFixture`) |

## 12 · Part 2's Lab checks

| Lab check | NUnit |
|---|---|
| test12s [ai] | `ServicesMediaLabelTests.Ai_*` ("no record keeps an ai field": moot, the record has none) |
| test12s [label] ×2 | `Label_AnimatedReconstructionMadeWithAiOrNone_*`; `Label_TheLabsRecordsKeepTheirLabels_*` (on `LabMediaFixture`'s 20 records, not all of `D.media`) |
| test12s [checks] | `ServicesMediaReadyTests.Checks_*` |
| test12s [quote], [rights], [make] | **not ported**: Authoring and Make media (§10) |
| test12s [ladder] | `ServicesMediaLadderTests.Ladder_FileTwinStillOrNothing_*` |
| test12s [heroes] ×2 | partly: the labels (`Label_TheLabsRecords*`), the rungs (`Ladder_TheHeroes_*`), the cracks ready (`Still_*`). The scene's parts and the budget 25 are M3's data |
| test12s [proto] | `Proto_*` |
| test12s [credits] ×2 | the first: `ServicesMediaCreditTests.Credits_*` (both); the files the publish stages: **not ported** (the bake) |
| test12b [ready] ×3, [still] (Node, tools/media_check.js on copies) | kernels: `Proto_*` (the tree's shipped build refuses the prototype's records), `Ready_TheLabsShippedRecords_*` (taken out, only the Drafts remain), `Ready_NotApprovedInAPack_*` (the stand-in model In review), `Still_*` |
| test12b [records] (a static scan of `src/`) | **not ported**: Unity's twin is a guard that no block names a file path once blocks name records |
| test11v [build] ×3 | `ServicesEffectBudgetTests.Build_*` (the three) |
| test11v [resolve] ×3 (kernels) | `ServicesEffectGateTests.Gate_OnlyLowers_*` (660 cases), `ServicesEffectResolverTests.Resolve_ACardUse_*`, `Resolve_TheIntensity*`, `Resolve_AnEdge*` |
| test11v [resolve]'s Phone motion click, [library], [less], [p] | Editor and phone flows: Phase B scene flows and the Editor's walk |
| test13z [budget]'s ambient cost | partly: `Cost_*` (a moment's use, a map layer on its button and a Time use out of its When count alone); the moments' own costs are M4-M7's |

The Editor rows these rules serve (EditorIndex.json; no drawer built here):
- `library.all-media` (5.1): `.each-record` (the record, its derived AI record and label, review, tier, still, code twin, input rights), `.its-role` (`MediaVocabulary.Roles`), `.depicts` (the record's `depicts`; WallTime's DepictsRule), `.review-queue` (`MediaReadyRule`, the label derived on approval);
- `library.labels-credits-and-partners` (5.6, later): `.the-label-rules` (`MediaLabelRule`, fixed today), `.the-credits-page-s-contents` (`MediaCreditRule.Credits`);
- `library.media-looks` (5.2): `.looks-by-kind` (`EffectKinds`; each look's Calm, Reduced, still, cost and cue: `EffectBudgetRule`);
- `app.policy` (1.5): `.what-plays-at-once` (the visitor gate, read only: `EffectGateRule`);
- `places.the-wall.on-the-wall` (3.1.5): `.budget` (`EffectBudgetRule.Cost` and its meter), and `places.a-poi.on-the-wall` (3.3.5);
- `places.a-poi.media` (3.3.4): a view of the place's records (`MediaLibraryRule`).

## 13 · What part 2 replaces in the Unity project (read only, 2026-11-30), and what still waits

| Today in `Assets/Framework/` | With M2 |
|---|---|
| `Services/Runtime/Media/MediaPathRule.cs` (`MediaKind`: a field's file type, Image / Audio / Captions / Video / Model / Panorama; the path check) | stays for the asset fields until the blocks name records; then a block's media field holds a record reference and the extension check moves to the Editor's validator on a record's `file`. **No clash:** the record's kind is a string (`MediaVocabulary.Kinds`), and `MediaKind` keeps its meaning (a file type) |
| `Services/Runtime/Media/CardMediaLibrary`, `CardMediaLibraryLookup` (the "default:<key>" stock) | the wall's media records (`MediaDocument` per home, read through `MediaLibraryRule.Find`); the M1 data kit retires `media_resources_path` by media homes and moves the default stock to 3.1.1 › Media |
| `Services/Runtime/Media/IMediaSource`, `ResourcesMediaSource`, `ScopedMediaSource` | stay: they load a record's `file` (Addressables behind the same interface) |
| `Card/Runtime/Elements/MediaFrame`, `MediaCaption` | stay (views); their caption and credit come from `MediaCreditRule.Credit` and the caption's cells, the Reconstruction label from `MediaLabelRule.Of` |
| `Wall/Runtime/Data/WallConfigData.cs` `EffectDefaults.effects_enabled` ("a reduce motion accessibility option") | the visitor gate: `EffectGateRule` over the profile's motion (a wall may only be quieter: its motion knob, 1.5) |
| `Wall/Runtime/Data/MarkerEffectFlags`, `MarkerEffectNames`, `Wall/Runtime/Markers/World/Marker*Effect` | the marker effect looks (kind "marker effect": Pulse, Halo, Ripple, Beacon) as looks the gate and the resolver read; the MonoBehaviours stay as their players |
| `PoiEditor/Editor/MarkerConfig/EffectUsageSummary` | the Editor's "Used by N" (`effectUsesOf`, not ported) |

A grep of `Assets/` on 2026-11-30 found none of part 2's type names in use (`MediaRecord`, `MediaDocument`, `MediaProvenance`,
`MediaLabel`, `MediaRung`, `MediaProblem`, `EffectForm`, `EffectGate`, `EffectResolver`, `EffectKind`, `EffectLookFacts`, ...).
`MediaSource` was avoided on purpose (`IMediaSource` is the loader).

**Still waiting, with the reason:**
- the record's `files` (per target), `format` (codec, frames, loop, gain), `lods`, the fits' cover patch and origin: their readers are the players, the bake and the Editor;
- the Lab's prototype Drafts (`labDraft`): README question 8;
- the looks' own records and the knob declarations per kind (M3's wall-life.json, the card library, 2.4's marker looks), `D.app.effectPolicy` (1.5: the EffectDirector's state), each kind's default look pick (5.2, later);
- Authoring: the prices, the quote, the providers' rights, Make media (after the pilot);
- the Editor: "Used in N places", the pickers, the knob words, the review queue's view;
- the moments' and scenes' own costs (M4-M7, M3).

## 14 · Part 2's findings and deliberate differences

- **The schema drafts disagree with the Lab** (`_6.3_M1_Data_Kit/schemas/media.schema.json`, `common.schema.json` EffectUse): the media kinds lack `map`; `review` lacks "review" (In review); `tier` lacks "none"; `depicts` is missing although 5.1 has a Depicts row; `format` is typed as a string where the Lab's is an object; EffectUse's `intensity` is a number where the Lab's is a word, and its `cue` has 3 values where the Lab has 10 ("tour_step" where the Lab says "step"). The kit follows the Lab: README question 10.
- **Calm stills every Wall Life loop**, so the Lab's own Calm forms of the flow looks, the carriage, the ships, the walkers and the lanterns (`flow_cm` 0.18, `speed_cm_s` 1.5, `flicker` 0) are never reached: their kind's motion is "ambient loop", off at Calm. The kit keeps the rule (`Resolve_TheIntensity*` names it): README question 11.
- **A story's panel made from the wall's photo** (the Lab's `s11_s2_panel`, `s11_s3_panel`) is prototype-only, yet its credit omits the photo's author (test12s [credits] expects the photo's credit on every prototype-only record).
- **A record with no review state is a Draft** (the Lab's `mRec` makes it approved): a record read without the key never ships by accident.
- **A bare id is a reference** (`MediaLibraryRule.IdOf`), as the schema's `still` stores one; the Lab's `mediaId` reads only `media:<id>`.
- **Hero and Before / After are uses, Panel is a role.** A record's role is what it does on the wall; where it is used (a card's hero, a Before and After block's Before or After) is the use's field (`MediaVocabulary.UseFields`). WallTime's DepictsRule already checks an After labelled Today against what it depicts.
- **One motion table.** The gate reads `MotionRule.Of` (part 1); nothing in part 2 decides what "reduced" means.
- **Rounding.** A scaled strength rounds half up to two places (`Math.Floor(x * 100 + 0.5) / 100`), as JavaScript's `Math.round`, not .NET's banker's rounding.
- **Seen failing once:** part 2's 59 mutations are listed in `_compile_check/mutate.py` (ML, LB, CR, RD, LD, EG, ER, EB, EK), the Lab tests' `MUTATE` twins among them; each turned at least one test red, and every one of the 27 new tests turned red under at least one (README §5).

- **Lab profile ids (L2, kept in the Lab):** the Lab's `classic` = Unity `normal`, the Lab's `length` = Unity `depth`; `ProfileValues` maps them once on import (`lab_src/STATE_MAP.md`).

# Parts 3 and 5 · The words importer and the device state (K2, 2026-12-02)

Ported from the **committed** Lab (HEAD 80130bf; `git archive` into a scratch folder). The working tree's uncommitted round L2e
(consent and assent, the unprompted manager, packs' pause and storage, the study slice) is not ported: §21 names each hand-off.

## 15 · Part 3: `tools/words_csv.js`, `ui_words.csv`, `src/core/words.js`

| Lab | C# |
|---|---|
| `ui_words.csv` (Key, Id, Shared Comments = `<owner> · <where>`, English(en), Portuguese(pt); `<key>.expert` rows) | `WordCsvRule.Parse` → `WordCsv` (`Langs` from the headers, `WordRow`: key, owner, where, texts); RFC 4180 |
| `words_csv.js --check` (a duplicate key, not lower snake case, no English, audience words with no row) | `WordCsvRule.Problems` (an Expert row may be empty: `ws_show_beat`'s "Expert has none") |
| `words_csv.js --check`'s "out of date" | **not ported**: the Lab's own build gate |
| `TXAUD` + `TAud` (core/words.js: a word with Expert's own text is Language x Audience cells, Fun's = the row's) | `WordImportRule`'s cells: `"<lang>"`, or `"<lang>\|<audience>"` for every audience when the word has an audience row; read back through part 1's `WordCellRule.For` |
| `D.words.tx`, `TXT`, `TXH` | the run-time reader: Services' word service over each domain's `WordFile` (M2a), `WordCellRule.For`. `TXT`'s key fallback for an empty text is **not** ported (§20) |
| `REALSTR` / `LABSTR` 7th field (`part`: "Close button") | **not in the CSV**: the entry's `where` lacks it (§20) |
| (none: the decided model, _6.0 §3) | `WordFile` / `WordEntry` (Services record: format, version, domain, words {key, owner, where, cells, lab}); `WordOwnerMap` (exact, then the longest prefix); `WordImportRule.Plan` → `WordImportPlan` (files, changed domains, `WordImportReport`); `WordFileJson.Write` (canonical JSON) |
| the owner → domain table | `Editor/Words/WordOwners.Lab()` (data the builder keeps; README question 13) |
| the importer's IO | `Editor/Words/WordImportShell` (thin: read, plan, write the changed files, the report) + `WordImportReportText` |
| What it replaces in Unity | `Services/Runtime/Words/CardStrings`, `CardStringTable` and LivingRoom's `LivingRoomCardStrings.asset` (the interface words): each domain's `<Domain>.words.json` (M2a moves the card's strings into `Card.words.json` and its rewordings into `Data/words/card.json`). Part 1's PORT_MAP §7 line "Unity's Localization package" is superseded by _6.0 §3's own word files |

## 16 · Part 5: save slices (`src/services/slices.js`, `check_structure.js`)

| Lab | C# |
|---|---|
| `SAVE_SLICES` (id, owner, keys, session, stores, forget, parts) | `SaveSliceDecl` (+ `Version`, `Block`); `SaveSlices.V1` (the twelve, `LabDeviceStateFixture` checks it is the Lab's own) |
| `SESSION_STATE` (`P.suggest`) | `SaveSlices.SessionOnly` |
| `sliceOf` | `SaveSliceRegistry.Of` |
| `forgetVisitor` | `SaveSliceRegistry.Forget` → `ForgetPlan` (clear, keep, the visit's memory, the session file closed, a new session id, consent asked again); the act is the host's |
| `forgetPart` | `HasPart` (the clear itself is the owner's, guidance's `tips`: M5c) |
| `check_structure.js` unsliced | `OwnerOf` (the most specific declaration wins), `Undeclared` (Unity's guard over saved keys) |
| `sliceDropStore`, `LAB_STORES`, the views (New visitor's confirm, the Editor's rows) | **not ported**: browser storage; the Lab's tools; views (AppShell's Settings, M2b) |
| (_6.0 §3: format + version, a migration per bump) | `SaveFileRule.FileName`, `Action` → `SaveFileAction` (Fresh, Current, Migrate, Reset with why) |
| What it replaces in Unity | `Card`'s `CardLocalState` (registered as the `card` slice); any `PlayerPrefs` outside Services |

## 17 · Part 5: the study's instruments (`src/feedback/feedback.js`, `feedback-plan.js`; _6.0 §4.6, §9)

| Lab | C# |
|---|---|
| `fbStart`'s session (`"s-" + Date.now().toString(36)`) | `SessionIdRule.New` (six of a look-alike-free alphabet, `K7M-3PQ`: the plan's "short, readable"), `IsValid`, `Normalize`, `AppStamp` ("0.99 (212)") |
| `FB_EVENT_KINDS` + the `fbLog` calls | (K3: retired by L2e, §22.1) kept as part 1's `MetricsEventRule.Clean`; part 5 adds `MetricEventList` (a registry) + `EventListV1.M2a` and `MetricsEventRule.CleanDeclared` (a declared feature + ev only) |
| `FB_EVENT_FIELDS` | `MetricsEventRule.Fields` + `n` (a card's close carries the blocks reached, _6.0 §4.6) |
| (§9 Privacy) | `MetricsEventRule.ProfileFields`, `ForRemote` (the profile dropped outside study mode); `MetricsEvent.Copy` |
| `fbSend` / the outbox (state, oldest first on `net.back`) | `OutboxRule.Enqueue`, `Back`, `Waiting`, `Persisted`; `OutboxEntry` (Services record) |
| (the local sink: _6.0 §4.6) | `SessionLineRule.MayWrite` (Yes only), `FileName`, `Line` (the schema, one line), `Read`, `Events` (a broken last line skipped) |
| `fbOutboxJson`, `fbSheetCsv`, the live log | **not ported**: the Lab's view of its outbox; the study sheet is Feedback's (M13) |

## 18 · Part 5: the network, offline forms, packs (`src/services/network.js`, `offline.js`, `packs.js`)

| Lab | C# |
|---|---|
| `LAB.phone.net`, `netNow` | `NetState`; `NetworkRule.FromReachability` (Unity's `internetReachability` + a request past its timeout) |
| `netLive`, `netWifi`, `netSlowMs` | `NetworkRule.Live`, `OnWifi`, `SlowMs` |
| `netFollow` | `NetworkRule.Follow` → `NetStep` (`NetFollow` memory, `NetNotice`: the banner, the mark, Back online; the card's own offline state; the outbox sent; the fold and clear timers) |
| the banner's OK, the mark's tap, the timers | `NetworkRule.Tap`, `Timeout`; `TitleKey` (the notice's words) |
| `netPaint`, `netSay`, `askOfflineNote`, `NET_SCREENS`, the Editor part | **not ported**: views (the system notices' dock: the unprompted manager, §21), Ask's line (Guide, M5a), the Editor |
| `OFFLINE_FORMS`, `offlineFormDef`, `offlineForm`, `offlineFormsOn` | `OfflineFormRegistry.Define`, `Of`, `On`; `OfflineForm` |
| `netForm` | `OfflineRule.Form` |
| the 8 `offlineFormDef` records (ask, links, pack, send, tour, voice, wall, you) | `LabDeviceStateFixture.OfflineForms` (each domain's Host registers its own at boot) |
| `D.app.packs`, `D.app.offline` | `Runtime/Data/ServicesPolicy.cs`: `PacksPolicy`, `OfflinePolicy` (TileStories.Data; app/policy.json) |
| `P.packs` | `PacksSlice` (Services record; the `packs` slice, kept by Forget) |
| `packMayLoad` | `PackRule.MayLoad` (+ `ShowcasePlays`: Showcase streams by the same rule) |
| `packLoad`, the stand-in's timeout, `packRemove`, the `net.changed` joiner | `PackRule.Ask`, `Finished`, `Remove`, `NetChanged` → `PackState` |
| `packOver`, `packState`, `packOfferDue` | `PackRule.Over` → `PackOver`, `StateWord`, `OfferDue`; `Parse`, `Name` |
| `packSize` (`mediaPacks`) | part 2's `MediaLibraryRule.Packs` |
| `packOfferShow`, `packOfferPaint`, `packRowHtml`, the Downloads section, Sound of the place, the Editor parts | **not ported**: views (PackOfferView, DownloadsView: M2a/M2b), the offer's pacing (the unprompted manager, §21) |

## 19 · Part 5: the visit clock, the device tier, the media source

| Lab / plan | C# |
|---|---|
| `visitClock` (world/route-plan.js) | `VisitClockRule.Start`, `ElapsedS`, `PastPlanS` |
| `GD_VISIT_GAP`, `gdLeave`'s test (guidance/service.js) | `VisitClockRule.GapMs`, `AwayEndsVisit` |
| `routeOverNotice` | **not ported**: Routes' (M10; its once-a-place memory); its clock kernel is `PastPlanS` |
| the device tier (the developer's decision, 2026-12-01; no Lab source) | `DeviceTierRule` + `DeviceTierRecords.cs`, moved from `_6.9` (its §12.1 and README §8.1 point here). Changed in the move: `Step` takes the guard's steps and `Floor` the guard's floor (Services never names Wall's `EffectGuardRule`); `DeviceTierPolicy` / `DeviceTierDef` became Services records held by Wall's `EffectPolicy.tiers` |
| the media move out of `Resources` (_6.0 §3) | `MediaSourceRule.Pick` → `MediaSourcePick` (Addressables by the media id, Resources for a legacy path, the default stock), `ResourcesPath`; `MediaMoveRule.Compare` (the move test's pure part) → `MediaMoveProblem`, `IdOf`, `Ids` |
| What it replaces in Unity | `ResourcesMediaSource` stays as the legacy source; an `AddressablesMediaSource` joins it behind `IMediaSource`, and a picking source asks `MediaSourceRule.Pick` per value; `CardMediaLibraryLookup` serves `DefaultLibrary` until 3.1.1's stock is records |

## 20 · Parts 3 and 5: the Lab checks, findings and deliberate differences

| Lab check | NUnit |
|---|---|
| `words_csv.js --check` | `ServicesWordImportTests.Csv_TheLabsCheck_*` |
| the Lab's own `D.words.tx` for the CSV's keys | `Split_EachWordInItsOwnersDomain_TheCellsAreTheLabsOwn` (`LabWordsFixture`); all 1754 keys in `WORDS_SPLIT_REPORT.md` |
| test15p [slices] | `ServicesSaveSliceTests.TheTable_IsTheLabsOwn_*` (`LabDeviceStateFixture`) |
| test15p [forget], [visitor], [editor] (kernels) | `Forget_ClearsEverySliceButPacks_*`; its `MUTATE` (Forget skips routes) is mutation SS9 |
| test15p [tips] (kernel) | `Forget_*`'s `HasPart` |
| check_structure.js unsliced | `EveryKey_DeclaredByOneSlice_*` |
| test13c [clock] ×3 | `ServicesNetworkTests.VisitClock_*`; its `MUTATE` (the clock left to the first route) is VC1 |
| test15i [offline] (kernels: the banner, OK, the mark, a metric waits, Back online sends) | `Notice_*`, `Outbox_*`; its `MUTATE` (the network always live) is NW1 |
| test15i [slow] (kernel: the slow wait) | `Network_*`'s `SlowMs`; its `MUTATE` is NW6 |
| test15i [packs] (kernels: the Wi-Fi rule, the offer once, the budget warning) | `ServicesPackMediaSourceTests.Packs_*`; its `MUTATE` (the Wi-Fi rule ignored) is PK1 |
| test15f [plan]'s event | part 1's `ServicesConsentTests` (unchanged) |
| the views of these checks (real clicks), test15i [consent] | Phase B scene flows; the consent waits for L2e (§21) |

**Findings and deliberate differences:**
- **The voice's offline form contradicts _6.0 §9.** `services/voice.js` registers "The phone's voice" offline and slow (and network.js's header says a live voice gives way to the phone's voice); §9 says never the device's voice: "offline or the service failing → the words shown, silent". The fixture keeps the Lab's words; Unity's record should say "The words shown, silent" (README question 14).
- **The Lab's `TXT` shows the key for an empty text** (`L(o)||k`), where call 37 b decided an empty word shows nothing. `ws_show_beat`'s Expert row is empty on purpose ("Expert has none"). The importer writes no cell and `WordCellRule.For` shows nothing; the key shows only for a word the table lacks.
- **The CSV drops the rows' `part`** (the 7th field: "Close button", "Chip"), and `words_csv.js`'s header still says Localization imports the CSV (superseded by _6.0 §3).
- **105 of the CSV's 154 owners have no node in EditorIndex.json** (`bd:`, `el:`, `s5…`, `gd:i:…`), and 12 parts have two or more owners there. The owner → domain table is therefore data (`WordOwners`, README question 13).
- **Two visits in the Lab:** the welcome's visit clock (route-plan.js) and guidance's visit with its 30-minute gap. `VisitClockRule` holds both.
- **A key nested in another slice's key:** prefs' `P.gdVisitor.prefs` inside guidance's `P.gdVisitor`. `OwnerOf` gives the most specific; Unity's separate files keep them apart (guidance's Show me tips again keeps the Tips settings, as the Lab).
- **The session id follows the plan** (readable), not the committed Lab's time-based `s-…`; the event names of the new pairs follow L2e's draft (§21).
- **Seen failing once:** parts 3 and 5's 85 mutations in `_compile_check/mutate.py` (DT, WI, WC, WO, WJ, SS, SI, EL, PV, SL, OB, VC, NW, OF, PK, MS, MM), the Lab tests' `MUTATE` twins among them (SS9, VC1, NW1, NW6, PK1, WC3, WI7): README part 5 has the result.

## 21 · Waiting for the Lab: the hand-off

`git log --oneline -8 -- proj_guides/_4.2_TileStories_Lab/lab_src/src` on 2026-12-02 (end of K2): the newest commit is still 80130bf, so
L2e's work was uncommitted then; **K3 ported items 1-3 from 62beb22 (§22); item 4 is fixed in the Lab.** Port each piece from the committed files when L2e lands (`_compile_check/export_lab_services.js`
re-exports the fixtures; a re-run of `split_words.sh` refreshes the words):
1. **`UnpromptedRule` + `UnpromptedRegistry`** (the one manager for everything unprompted, _6.0 §2 and §9): L2e's `services/unprompted-plan.js` and `unprompted.js` (the class order safety > notice > answer > ask > offer > remark > tip; the paces offer, tips, state, own, once; `unpromptedMay`, `unpromptedNext`, `unpromptedRank`), the offer pace moved out of `world/suggest-plan.js`, guidance's gates (`guidance/service.js`, `present.js`) and the system notices' priorities (`components/messages.js` `sysNotice`; every module's `unpromptedDef` record, network's and packs' among them). Then `PackRule.OfferDue` and the network notice go through it.
2. **The consent and assent rule:** the guardian's consent + the child's assent (`feedback/feedback.js`, the consent's `who`: adult, or guardian + assent; the path without consent). Then `ConsentRule` gains `who`, `SessionLineRule.MayWrite` gains the child's path, and the `app consent` event's `what` carries it.
3. **L2e's other uncommitted changes to re-sync:** packs' pause and resume (`got`, the share downloaded) and Not enough space (`storage`, the phone's free space) → `PackState` + `PacksSlice.got`; the `study` slice (the session files, **kept** by New visitor, erased by id with M13) and `forgetVisitor` ending the session first (`studyEnd("new visitor")`) → `SaveSlices.V1` + `ForgetPlan`; `study-plan.js` (`APP_VERSION`, `STUDY_EVENTS` with `profile change`, `unprompted shown/taken/notnow/ignored`, the condition and the lock) → `EventListV1` (its names were aligned to the draft) and the session start's `what`; `device-state.js` (battery saver: the device tier one step down and every effect's Calm; a call pausing the audio) → `PowerSaveRule`, `AudioInterruptionRule` in Services beside `DeviceTierRule`.
4. **A slip in L2e's working tree to tell its worker:** `services/network.js` `netSay` now shows the notice `net.say` but its timer still clears `net-say`, so the line would never clear.

# K3 · Round L2e: the study, the consent, the unprompted manager, the phone's states (2026-12-02)

Ported from the **committed** Lab (62beb22; `git archive` into a scratch folder). §21's hand-off: items 1-3 done here, item 4 (net.say)
fixed in the Lab. README §8 has the decisions, findings and what the builders still write.

## 22 · K3's map

### 22.1 · The study (`services/study-plan.js`, `study.js`, `feedback/feedback-plan.js` `fbEvent`, `feedback.js` `fbBase` / `fbLog` / `fbStart`)

| Lab | C# |
|---|---|
| `STUDY_EVENTS` (feature, evs, fields, block) | `EventListV1.Reference` (+ the owner, + `place tap`: D3); `V1` (M2a + M2b); `Differences` (the parity guard); `LabStudyFixture.Events` |
| `studyEventOk` | `MetricEventList.IsDeclared` |
| `FB_EVENT_FIELDS` (+ n, adapt, cond, build) | `MetricsEventRule.Fields`, `Pairs`; `MetricsVisit.Adapt`, `Cond`, `Build`; `MetricsEvent` the same |
| `fbEvent` (a declared pair only; `FB_EVENT_KINDS` retired) | `CleanDeclared`; part 1's `Clean` + `Kinds` **removed** |
| `fbLog`'s remote copy (drops aud look len lang adapt cond) | `ForRemote`, `ProfileFields` |
| `APP_VERSION`, `studyVersion` | `MetricsVisit.App` (version) + `Build`; `SessionIdRule.AppStamp` (Help and about) |
| `STUDY_RULES`, `studySessionId`, `studyIdOk`, `studyLine` | `SessionIdRule.New`, `IsValid`; `SessionLineRule.Line` (compared on the Lab's randoms and 11 lines) |
| `fbStart`'s order (consent, then `studyStartLog`) | `StudyEventRule.AtYes`, `ConsentWhat`, `StartWhat` |
| `profileChanged` handler | `StudyEventRule.ProfileChangeWhat` (5 Lab answers) |
| `studyBlocksReached`, `studyFrameFlush`, `find.painted`'s rest | `BlocksReached`, `FrameP95` (3 Lab answers), `SearchTextDue`, `SearchRestMs` |
| `on("unprompted")` | `StudyEventRule.UnpromptedEv` |
| `studyEnd` | `MayEnd`, `EndMs`, `EndNewVisitor`; its pagehide call **not ported** (decided: a kill or quit continues the session) |
| `studyFile`, `studyWrite`, `studyEvents`, `studyExport` | the host's `SessionFileSink` over `SessionLineRule` (M2a1); the export: Android's share sheet |
| `studyAdapt`, `studyHeld`, `LAB.study` (Mark, Lock, condition), the Preview strip | **not ported**: M2a2 (the switch's effect), M2b (Mark, Lock, condition), the dev panel |
| the AR state, the tour, the time's emitters | **not ported**: M3, M5a, M4 (declared in the reference) |

### 22.2 · Slices (`services/slices.js`)

| Lab | C# |
|---|---|
| the `study` slice (keys none, store `tilestories.session.`, keep, why) | `SaveSlices.Study` in `V1`, `SaveSliceDecl.Why` |
| `forgetVisitor`'s `studyEnd("new visitor")` first | `ForgetPlan.EndSessionFirst`, `EndWhy` (the order compared: `LabStudyFixture.ForgetOrder`) |
| the consent slice's `who` | `ConsentWho`, `ConsentRule.WhoWord`, `ParseWho` |
| (_6.0 §5: owners register) | `SaveSlices.V1` = the frozen reference; `SaveSlices.Differences` |

### 22.3 · The consent (`feedback/feedback.js`, round L2e)

| Lab | C# |
|---|---|
| `D.app.feedback.ages` | `FeedbackSettings.ages` (`FeedbackAges`: study 18, metrics 13) |
| `fbConsentAge` | `ConsentFlowRule.AloneAge` |
| `fbConsentShow` (step adult, the manager's shown) | `ConsentFlowRule.First`; the host tells `UnpromptedRule.After("consent", Shown)` |
| `fbConsent` (child, guardian, assent, yes, no) | `ConsentFlowRule.Tap` → `ConsentTapResult` (7 tap sequences compared) |
| `fbConsentLines`, `fbConsentChildHtml`'s words | `ConsentFlowRule.Lines`, `Words` (keys) |
| `fbLog`'s gate on the child's path | `SessionLineRule.MayWrite(answer, who)` |
| the panels, the privacy sheet | **not ported**: ConsentView (M2a6) |

### 22.4 · The unprompted manager (`services/unprompted-plan.js`, `unprompted.js`, `components/messages.js` `sysNotice`)

| Lab | C# |
|---|---|
| `UNPROMPTED_CLASSES`, `UNPROMPTED_PACES` | `UnpromptedClass`, `UnpromptedPace` |
| `UNPROMPTED_PACE.offer`, `offerPace`, `paceAfter`, `offerFirst` (moved from `world/suggest-plan.js`) | `OfferPaceRule` (the end of `Rules/Unprompted/UnpromptedRule.cs`: the Guide kit's, unchanged; its `GuidePacingTests` port test13w / 13z / 14b's pace checks) |
| `unpromptedDef`, `UNPROMPTED`, `unpromptedList` | `UnpromptedRegistry.Register`, `Of`, `InOrder`; `UnpromptedDecl` (36 records: `LabUnpromptedFixture`) |
| `unpromptedSystem`, `unpromptedRank`, `unpromptedMay`, `unpromptedNext` | `UnpromptedRule.IsSystem`, `Rank`, `May` (1260 Lab answers), `Next` |
| `unpromptedDockOrder`, `sysNotice`'s insert | `DockOrder`, `Dock` |
| `unpromptedState` (the visit; How often, t0, Solemn from their owners) | `ForVisit`, `PaceNow` |
| `unpromptedAfter`, `unpromptedNotice` | `After`, `Notice` (11 calls compared) |
| `unpromptedShowing`, `unpromptedSlot`, `unpromptedBusy`, `unpromptedFree`, `unpromptedHolds` | `Showing`, `Slot`, `Busy`, `Free`, `Holds` |
| `visitor.forgotten` | `Forgotten` |
| `edPart("pol:unprompted")` | `ClassName`, `PaceName`, `Row` (the passive row's lines; the drawer is M2a6's) |
| `unpromptedBurst`, the dock's DOM, each owner's own client | **not ported**: the Lab's button; SystemNoticeDock; each owner registers its record in Unity |

### 22.5 · Packs and the phone's states (`services/packs.js`, `device-state.js`, `voice.js`)

| Lab | C# |
|---|---|
| `P.packs.got`, paused, storage | `PacksSlice.got`, `PackState.Paused`, `Storage` |
| `packLoad` (the space, the share) | `PackRule.Ask(s, mayLoad, got, freeBytes, fullBytes)`, `NeedBytes` (72 Lab cases) |
| the `net.changed` joiner | `NetChanged(...)` (72 Lab cases) |
| `packStep` (the stand-in's ten steps) | `Progress` (Addressables' progress); the stand-in **not ported** |
| `packState`, `packRowHtml`'s button | `StateWord`, `Percent`, `ButtonWord` |
| `devSaver`, the power.saver line | `PowerSaveRule.Tier`, `Turned`, `ShowMs` |
| `devCall`, `devStatePaint`'s audio.call, its tap | `AudioInterruptionRule.Starts`, `Ends`, `NoticeShows`, `Tap` |
| the voice's `offlineFormDef` | `LabDeviceStateFixture.OfflineForms` (L2e's words: README question 14 closed) |

### 22.6 · Lab checks → NUnit

| Lab check | NUnit |
|---|---|
| test15q [unprompted] the registry | `ServicesUnpromptedTests.Registry_*` |
| test15q [unprompted] the rules (pure), the burst, the dock | `TheRules_test15q_*`, `May_*`, `Next_*` |
| test15q [unprompted] one pacer | `Registry_*` (the pace's constants are `OfferPaceRule`'s) |
| test15q [unprompted] on the phone, net.say | kernels: `TheManagersState_*`, `TheSlot_*`; the views: M2a6's PlayMode |
| test15q [instruments] without consent, the child's path | `ServicesConsentTests.ChildsPath_*`, `ServicesStudyTests.Sink_*` |
| test15q [instruments] the start (consent, then the profile, Adaptive Off) | `Events_*` (`AtYes`), `Lines_*` |
| test15q [instruments] one of each M2a kind, a card's close | `Lines_*`, `Events_*`; the read-back flow: M2a1's PlayMode |
| test15q [instruments] the remote copy | `Privacy_*` |
| test15q MUTATE (the manager ignores the notices; no line written) | UN1; SL1 / EL1 |
| test15p [forget] with the study slice | `ServicesSaveSliceTests.Forget_*` (SS10, SS11) |
| test13w / 13z / 14b [pace] | the Guide kit's `GuidePacingTests` (the moved rule) |

### 22.7 · Seen failing once
K3's 76 new mutations (EL5-14, PV4, SE1-9, SS10-14, SL5, WH1, CF1-7, G6, G6b, G6c, G7, UN1-26, PK7-12, DS1-6) and the retargeted PV1, PK2,
PK3 are in `_compile_check/mutate.py` (+ WH1: who written swapped); C7 left with `Clean`. Run on 2026-12-02: every one red (UN25 after a
sharper assertion); README §8.2.

# K4 · Part 4: the app shell (2026-12-03)

Ported from the **committed** Lab (62beb22, re-exported on 4b2562d: L2f). README §9 has the decisions, findings and what the builder still
writes. Lab paths under `src/`.

## 23 · K4's map

### 23.1 · The four formats (`core/theme.js` round L2e + L2f, `screen/device.js`, `screen/formats.css`)

| Lab | C# |
|---|---|
| `D.theme.formatRule` (`tabletMinShort` 600) | `FormatRuleSettings` |
| `D.theme.formats` (format, name, land, wide, tokens.lengths; L2f's numbers `--ts-fmt-type`) | `ScreenFormat`, `FormatToken`; `ScreenFormats.Defaults()` (the ThemeAsset's reset) |
| `formatOf(w, h)` | `ScreenFormatRule.IdOf`, `Of` (22 Lab sizes) |
| `formatNow` | the host: `ScreenFormatRule.Now(Screen.width, Screen.height, Screen.dpi, SafeAreaHelper's insets, formats)` (+ `ToDp`) |
| `formatClasses` | `Classes`, `AllClasses` |
| `themeRule(root + ".ts-fmt-" + f.format, f.tokens)` (the format's tokens on its class) | the generated sheet (`GeneratedSheetSpec`, Unity), reading `Token`; `TypeScale` / `TypeSize` for L2f's `calc(size * type)` (USS has no `calc`) |
| `DEVICES` (w, h, kind, safe) | the tests' devices (`LabAppShellFixture.Devices`); Unity: `Screen` + `SafeAreaHelper` (exists) |
| `deviceTo`, `deviceFrame`, the device buttons | **not ported**: the Lab's frame and preview bar (Unity: the Device Simulator) |
| `formats.css` (the shell's layout per format) | **not ported**: each view's USS keyed on the classes (M2b); `SideSheet` and `WallShareWithCard` check M2b's 55 % gate |
| the 1.2 rows of the format tokens | the Editor's theme rows (Unity's ThemeAsset table), `Problems` |

### 23.2 · The router (`screen/router.js`)

| Lab | C# |
|---|---|
| `ui.view`, `ui.stop`, `ui.history`, `ui.overlays` | `RouterState` |
| `screenDef`, `SCREEN` | `ScreenDef`, `ScreenRegistry` (17 screens, their `over`) |
| `overlayDef`, `OVERLAY` | `OverlayDef`, `OverlayRegistry` (7; `HidesChrome` from `mainOn`) |
| `goScreen(id, {stop, reset})` | `RouterRule.Go` |
| `sheetTo(stop)` | `RouterRule.SheetTo` (the camera as `wallPictureOn`) |
| `overlayOn`, `setOverlay`, `openOverlay`, `closeOverlay`, `closeOverlays` | `IsOpen`, `SetOverlay`, `CloseAll` |
| `topOverlay` | `Top` |
| `back()` | `Back` |
| `screenChanged` | `RouterChange` (its line compared) |
| `viewAs` | **not ported**: a drawing trick (a page drawn in another screen's frame) |
| `doAction`, `ACTION`, `actionDef` | Unity's `ActionRegistry` (Services.Ui, exists); the Lab's 23 app-scope actions in `LabAppShellFixture.Actions` |
| `actionDef("card")`'s stop | `RouterRule.CardStop` |
| `cameraOn` (explore.js; L3g: `camWithout`), the home after Start / the camera | `AppFlowRule.CameraOn` (hardware, and not "camera not on" with Without the camera = Explore), `CameraNotOn`, `RouterRule.Home` |
| `arNow`'s "nocam" (ar-states.js, L3g) | `AppFlowRule.ArOn` (camera on and allowed); the AR state itself is `_6.9`'s `ArSessionRule` (see §23.8) |
| `settingsHost` (settings.js) | `RouterRule.SettingsHost` |
| `mainOn` (main.js) | `RouterRule.ChromeShows` (1568 Lab cases: the camera in 7 states since L3g) |
| `mainBarItems`, `MAIN_BAR_MAX`, `mainBar`'s two, `mainBarHasGuide` | `ItemListRule.Resolve` (Unity's) with `ActionBarRule` (`Max`, `Shows`, `GuideInBar`); F13, F14 |
| — | `IScreenRouter` (_6.0 §2's router port) |

### 23.3 · The sections (`screen/router.js` `sectionDef`, `sectionsOf`, `sectionsHtml`)

| Lab | C# |
|---|---|
| `sectionDef(host, key, spec)` (name, line, on, at, fixed, offers, rows, draw) | `SectionDef` (name, line, `Switch`, `Node`, `Fixed`, `Offers`, `Owner`); `rows` and `draw` are the owner's Editor part and view |
| `SECTION` | `SectionRegistry` (17 Lab sections) |
| `sectionsOf(host, list, ctx)` | `SectionRule.Shown` (fixed kept: F12), `Problems` |
| `sectionsHtml` | **not ported**: the host view draws each shown section's view |
| the items `{section, on}` | `SectionItem` (Services record) |
| Choose: `sectionDef("onboarding", style / length / interests / mode / text / lang)`, audiences.js's `aud`; each one's `page` (look | visit) | `OnboardingQuestions.Register` (owner AppShell; `SectionDef.Page`), `PageOf`, `Options` |
| `chooseQs`, `chooseRun`, `chsPageOf`, `chsOnPage` (L3g: layout "two") | `ChooseRule.Questions`, `Run`, `OnPage` (3240 Lab cases: 3 layouts) |
| `chooseDone` | `ChooseRule.Asked`, inside `AppFlowRule.Next` |
| `chooseQuickItems`, `actionDef("mode" / "language" / "text_size")` | `ItemListRule` over the onboarding's `quickIcons` (`ItemRef`s: mode, text_size; L3g dropped the language: its chip is on every entry page), the actions AppShell's / Services'. The view leaves out a quick icon whose question is on the page (`CHS_QUICK_Q`) |
| settings.js's 6 areas, packs.js's Downloads | registered by AppShell (visit, look fixed, wall, sound fixed, guide: Guide fills it, help) and Services (downloads) |
| `XP_ORDER`, `D.app.explore.sections` (per audience) | `ExploreSections.Defaults`, `For`; `SectionCell` per audience |
| explore.js's mine / place / tour, story-shelf.js's stories, wall-hunt.js's games, wall-show.js's moments | owners: Routes (mine), AppShell (place: Find's rows), Guide or Routes (tour), Stories (stories, moments), Games (games); `LabShell.Owners` maps the Lab's modules |
| `D.app.start`, `D.app.onboarding`, `D.app.settings`, `D.app.explore`, `D.app.main.buttons` / `noAR` | `StartScreenSettings`, `OnboardingSettings`, `SettingsScreenSettings`, `ExploreScreenSettings`, `MainScreenSettings` (Data) |

### 23.4 · The launch and the first pages (`guidance/service.js` round 8, `screen/start.js`, `feedback.js`'s gate)

| Lab | C# |
|---|---|
| `gdLaunch(kind)` | `AppFlowRule.Launch(later, phone)` (the Lab's "earlier" stand-in not ported: F10) |
| `gdVisitStart` (visits, Remember across visits) | `Launch`'s `VisitorMemory` (the rest of the guide's memory is Guide's, `_6.10`) |
| `startShow`, `startOn`, `startMaybe`, `startGo`, the hold's timer, `startReady`, `D.app.start.hold` (1.2 s; no button since L3g) | `Launch`, `Hold` + `Ready` (both done: `StartGo`), `StartTimer` / `StartHeld` / `StartReady`, `StartScreenSettings` |
| `on("start.done")` → `fbConsentDue` → `fbConsentShow` | `StartGo`'s `ConsentDue` → `ConsentShowing`; `ConsentAnswered` (the steps: K3's `ConsentFlowRule`) |
| `gdPagesStart`'s `wait` under the consent, `on("fb.consent")` | `FirstPagesRun.Wait`, released by `ConsentAnswered` |
| `gdPagesRun` | `PagesRun` |
| `gdPageNow`, `gdPageName` | `PageNow`; the name is the view's |
| `gdPagesStart` | `PagesStart` |
| `gdPagesNext(how)`, `gdPagesSkip` (L3g: on Choose's pages, to the first non-Choose page) | `Next`, `Skip` |
| `gdPagesEntry(way)` (Azu's welcome: guided / own), `wlEntry`, `wlDoorsShow`'s answer | `Entry`, `PagesMemory.Entry` / `EntryUsed`, `TakeEntry`, `WelcomeDoor` |
| Choose's pick (its click handler: `asked`, `setProfile`) | `Pick` |
| `gdCamAsk`, `gdCamAnswer` (+ `arStartSession`), `gdCamSettings`, `gdCamSwitch`, `gdCamBack`, `gdCamRetry` | `CamAsk`, `CamAnswer` (event `ar.start`), `CamSettings`, `CamSwitch`, `CamBack`, `CamRetry` |
| `gdCamLater`, `gdCamAgain`, `gdCamOffGo` (replaces `gdCamExplore`) | `CamLater` (`AppFlowState.CamLater`), `CamAgain`, `CamOffGo` |
| `gdPagesEnd`, `gdPagesDone` | `PagesEnd`, the memory (`PagesMemory`), the default audience at the end |
| `gdPagesHow` | the `how` event (the walk is Guide's, M5b) |
| `onbAgain` | `Again` |
| `gdPagesPreview` | **not ported**: the Editor's demo (M2b's dev panel) |
| `G.gd.camPerm` | `CameraPermission` (Unity: the phone's; F17) |
| `on("audience.asked")` (Who's exploring's own screen) | `Pick` then `Next` (the host) |

### 23.5 · The foot control slot (`world/time-control.js`, `map-layers.js`, `time-loupe.js`, `wall-hosts.js` `WH_CONTROLS`)

| Lab | C# |
|---|---|
| `WH_CONTROLS` (time, city, loupe) | `FootControlRegistry` (owners WallTime, Geo, Find) |
| `D.wall.time.rules.oneControl` (a fixed rule, a read-only row) | `FootControlSlot.Open` (always one; no flag) |
| `tcShow` closes the city bar; `mlOpen` closes the time control; `tlOpen` closes the time control | `Open` returns what left; **the loupe too** (F11: the Lab keeps the loupe beside the city bar, the time control beside the loupe) |
| the controls closing on `screenChanged` off the wall's home (`ui.tc.scene` kept) | `ScreenChanged(onWallHome)`, `HeldByScene`, `OnWallHome` |
| `ui.tcBack` (the time control back after a card) | **not ported**: WallTime's (M4) |
| `whControlsUnder` (labels yield to the open control) | Wall's `KeepOutRegistry` (M3) |

### 23.6 · Lab checks → NUnit

| Lab check | NUnit |
|---|---|
| test15o `shell_bar` (Explore · ✦ · You; six on, five shown; Explore opens Explore) | `AppShellRegistryTests.ActionBar_*` (the press: M2b's PlayMode) |
| test15o `shell_lists` (Choose's How long first, Settings' Sound first, Explore's Fun order) | `Choose_*`, `Settings_*`, `Explore_*` |
| test9l (guidance/scenes.js gd8_first, gd8_skip, gd8_camera, gd8_later: the run in order, Skip, the camera refused holds then allowed goes on, a later launch, Remember Off) | `AppShellFlowTests.FirstPages_*` (22 scripts) |
| test15q [instruments] the consent after Start | `FirstPages_*` (`start.done consent`) |
| the router's own writes check (check_structure.js: `ui.view` written only by the router) | by construction: `RouterState` is written only by `RouterRule` |
| the four formats' prints (L2e, L2f) | Phase B prints per format (M2b) |

### 23.7 · Seen failing once
K4's mutations SF1-13, SG1-10, FS1-6, RT1-14, AF1-24 in `_compile_check/mutate.py`: README §9.2 has the result. L3g's: AF25-49, CH1-7, SG11, RT15, DS1-5, CF7-11, PR1-4 (README §10.2).

### 23.8 · Round L3g, the entry rethought (2026-12-03)

| Lab | C# |
|---|---|
| `fbConsentKeys`, `FB_YES`, `FB_NEVER`, `fbListsHtml`, `fbConsentChildHtml` | `ConsentFlowRule.Page` (`ConsentPage`: lead lines, `Collect` and `Never` as `ConsentList` heading + keys, promise, AI line), `Lines` (flat); `Words` unchanged |
| `--ts-positive`, `--ts-on-positive` (core/theme.js, 4 looks) | `PositiveRole.Of(style, mode)`, `Contrast` (4.5:1 checked) |
| `compHtml("button", {kind:"positive"})` | not ported: the view (`ButtonView` kind `positive` over the two roles) |
| words (core/words.js): `start_go`, `gd_pg_how`, `gd_pg_retry`, `gd_pg_explore`, `fb_consent_l1/l2/l3/l4` removed; `gd_pg_explore` → `gd_pg_off_go`, `fb_consent_l3` → `fb_consent_ai`; new `gd_pg_ask/guided/guided_l/own/own_l/cam_later`, `onb_look_t/_l`, `onb_mode`, `onb_text`, `onb_lang/_l`, `onb_sample_l`, `fb_consent_h_yes/h_no/y1-3/n1-3/promise`, `ar_nocam`, `ar_nocam_on` | `LabAppShellFixture.EntryWordKeys` (the table's keys): `ServicesConsentTests.EntryWords_*`; `LabWordsFixture` re-exported |
| `AR_STATES` "nocam", `arStartSession`, `AR_RULES.start_ms` | `_6.9`'s `ArSessionRule`: the kit here gives `AppFlowRule.ArOn` and the `ar.start` event; the NoCam state (flat wall + mark) and the 1.8 s "finding" are `_6.9`'s (not touched here) |
| `wlReady`'s wait for the AR start, `wlEntry`, `wlDoorsShow` | `TakeEntry`, `WelcomeDoor`; the wait is the Wall kit's welcome (no C# of it exists yet) |
| `D.app.main.noCam` | `MainScreenSettings.noCam` ("flat" | "explore") |

**Unity files M2b's entry rework touches** (Unity already holds the kit's part 4): `AppShell/Runtime/Rules/Onboarding/AppFlowRule.cs`, `Rules/Router/RouterRule.cs` (a comment only), `AppShell/Runtime/Data/AppShellSettings.cs`, `Services/Runtime/Ui/Screens/ScreenRegistries.cs` (`SectionDef.Page`), `Services/Runtime/Rules/Consent/ConsentRule.cs` (`ConsentPage`, `PositiveRole`), and their tests (`AppShell/Tests/EditMode/AppShellFlowTests.cs`, `AppShellRegistryTests.cs`, `AppShellRouterTests.cs`, `LabShell.cs`, `LabAppShellFixture.cs`, `ServicesConsentTests.cs`, `LabWordsFixture.cs`); views: `Onboarding/Screen/StartView.cs`, `ChooseView.cs` (two pages, live preview), `HelloView.cs` (Azu's welcome: Guide me / On my own), `CameraPageView.cs` (the panel: Turn on / Continue without camera), `ConsentView.cs` (two lists, Yes green, same size), `EntryPageView.cs` (the language chip), `AppLaunch.cs`, `AppLaunchHost.cs` (Hold + Ready, the wait under the consent, `ar.start`), `AppConsent.cs`, `Router/AppRouter.cs`, `AppScreens.cs`; the theme's two roles in `Services/Runtime/Ui/Theme/ThemeAsset.cs` and the button's `positive` kind in Services.Ui's ButtonView.
