# 6.8 · The M2 Services kit's port map

Every Lab function of the sources this kit covers and every Lab Node check on them, with its C# home or the reason it stays out.
Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/`. C# paths are under this kit (`Runtime/`, `Tests/EditMode/`).
The M2 parts this kit leaves out (media records, effects, the screens, the offline rules) are listed in §8 with their reasons.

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
| NUnit tests in the kit | **71** in 8 fixtures | | |

Rule types: 12 (`ProfileValues`, `ScopeDeclarations` with `ScopeField`, `WordCellRule`, `LanguageRule`, `LanguagePacks`, `FormatRule`,
`ProfileRule`, `TextStepRule`, `ShownRule`, `MotionRule`, `ConsentRule`, `MetricsEventRule`; `ScopeDimensions` and `ScopeOptions` are
their inputs). Services records: 3 (`ScopeCell`, `ShownTags`, `VisitorProfile`). Data records: 3 files, 8 classes (`ProfilesDefinition`,
`AudienceDefinition`, `DepthDefinition`, `DepthPrepared`, `WallLanguages`, `WallLanguage`, `FeedbackSettings`, `FeedbackExperiment`).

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
| `fbEvent` | `MetricsEventRule.Clean` → `MetricsEvent`; `Pairs` (what a sender writes) |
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
| test11k [declare] the shipped declarations | partly: `Declare_TheNineKnobSlots` (the Lab's paths: §1) |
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
| `Services/Runtime/Words/CardStrings`, `CardStringTable` (the interface words) | Unity's Localization package (_6.0 §3), with its fallback chain **off** (call 37 b); the content words stay inline as cells |
| `Services/Runtime/Metrics/ICardEvents`, `LogCardEvents` | stay: the metrics port passes every event through `ConsentRule.MaySend` and `MetricsEventRule.Clean` (a block's thumbs, stars or poll become `ev: "answer"`) |
| `Services/Runtime/Ui/Shared/UIAccessibility` (contrast, tap targets) | stays; the text size is `TextStepRule` |

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use.

## 8 · M2 parts left out of this kit, and why

- **Media records** (`src/core/media.js`: `mediaLabel`, `mediaProblems`, `mediaCredits`, `mediaPacks`, `mediaRung`, `mediaAi`, `mediaProtoOnly`; test12s [ai], [label], [checks], [ladder], [proto], [credits]). They are pure and portable, but where they go needs the developer first: the plan puts media records in Services, and Services (L1) cannot see Data (L3). README question 4 has the options. The next kit.
- **Effects** (`core/effects.js`, the resolver, `effectGate`; `tools/effects_check.js`). They need `MotionRule` (here) and the effects' looks (Wall Life's data). The next kit, with the media.
- **The screens** (`screen/router.js`, the screen stack). Views and runners, with no pure rule beyond the router's own state.
- **The offline rules.** The Lab decided none as a pure rule. 1.5's "pack tier budgets and the Wi-Fi rule" and 5.5's "what is offered before the visit" are `later` in the index; the card's offline look is the card's (3.x states). They are left to M2's own design pass.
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
