# 6.8 · The M2 Services kit's port map

Every Lab function of the sources this kit covers and every Lab Node check on them, with its C# home or the reason it stays out.
Lab paths are under `proj_guides/_4.2_TileStories_Lab/lab_src/`. C# paths are under this kit (`Runtime/`, `Tests/EditMode/`).
Part 1 (§1-§9): profile, scope, words, motion, consent. Part 2 (§10-§14, 2026-11-30): media records and effects.
The M2 parts the kit still leaves out (the screens, the offline rules) are listed in §8 with their reasons.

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
| NUnit tests in the kit | **98** in 16 fixtures (71 in part 1, 27 in part 2) | | |

Rule types: 22. Part 1: 12 (`ProfileValues`, `ScopeDeclarations` with `ScopeField`, `WordCellRule`, `LanguageRule`, `LanguagePacks`, `FormatRule`,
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
| `Services/Runtime/Words/CardStrings`, `CardStringTable` (the interface words) | Unity's Localization package (_6.0 §3), with its fallback chain **off** (call 37 b); the content words stay inline as cells |
| `Services/Runtime/Metrics/ICardEvents`, `LogCardEvents` | stay: the metrics port passes every event through `ConsentRule.MaySend` and `MetricsEventRule.Clean` (a block's thumbs, stars or poll become `ev: "answer"`) |
| `Services/Runtime/Ui/Shared/UIAccessibility` (contrast, tap targets) | stays; the text size is `TextStepRule` |

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use.

## 8 · M2 parts left out of this kit, and why

- **Media records** and **effects**: ported in part 2 (§10-§14), once the Architect decided `MediaRecord` in Services (README question 4).
  What of them still waits is in §13.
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
| `EFFECT_KINDS` | `EffectKinds.All` → `EffectKind` (name, title, home node with its EditorIndex id, surface, motion kind, duration knob, strength knobs). The knob lists stay with each kind's Editor rows |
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
