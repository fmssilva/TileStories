# 6.8 · The Services kit for M2

The Lab's pure profile, scope, words, motion and consent rules (part 1), its media records and effects (part 2), the words importer
(part 3), the device state (part 5), round L2e's study, consent, unprompted manager and phone states (K3, §8) and part 4, the app shell
(K4, §9: the four formats, the router, the screens' registries, the launch and the first pages), ported to C#, with their records and
their EditMode tests, ready for the M2 builders to place in `Assets/Framework/Services/` (Services.Ui's `Ui/` included),
`Assets/Framework/AppShell/` (and three Data folders, one Editor folder) and compile. Nothing here has touched the Unity project.

- **What it holds (part 1):**
  - the scope bar's cells (`ProfileValues`: which cell a value is, what an empty cell shows, how a write fills);
  - the profile (`ProfileRule`: the visitor's options, the mode, the knobs, the text step) and what shows (`ShownRule`: importance against Depth, the audiences tag);
  - the words (`WordCellRule`), the language (`LanguageRule`), the grammar packs and number and list forms;
  - Reduce Motion and Calm (`MotionRule`);
  - consent gating for metrics and crash reports (`ConsentRule`) and the one event schema (`MetricsEventRule`).
- **What it holds (part 2, §6):**
  - the media record (`MediaRecord`: kind, file, role, source, licence, credit, input rights, caption, evidence, how it was made, how it fits the wall, still, code twin, review, pack tier, focus, what it depicts) and its file `media/<home>.json` (`MediaDocument`);
  - the vocabularies (`MediaVocabulary`: kinds, roles such as Panel, how, rights, review, tiers; where a record is used, such as a hero or a Before and After);
  - the disclosure label and the AI record (`MediaLabelRule`), the credits (`MediaCreditRule`), media validation (`MediaReadyRule`), what plays (`MediaLadderRule`: the file, its code twin, its still) and the reference reader and pack meter (`MediaLibraryRule`);
  - the effects' pure decisions: which form plays under Calm and Reduce Motion (`EffectGateRule`, over `MotionRule`), a played effect's values, timing and easing name (`EffectResolver`), the build check and the wall's budget (`EffectBudgetRule`), the kinds, cues, costs and intensities (`EffectKinds`).
- **What it holds (parts 3 and 5, §7):** the words importer (the Lab's `ui_words.csv` split by owner into one word file per domain,
  re-runnable, never overwriting a changed cell; its first real split: `WORDS_SPLIT_REPORT.md`), save slices and the one Forget, the
  readable session id, the event list v1 with §9's privacy, the local sink's line, the outbox, the visit clock, the device tier (moved
  from `_6.9`), the network and its notice, the offline forms, packs and the Wi-Fi rule, the media source beside `Resources` and the
  move test's pure part.

- **What it holds (K3, §8, round L2e):** the event list as the Lab's (the frozen reference; each owner registers its own) and what each
  event carries (`StudyEventRule`), the `study` slice and New visitor ending the session first, the consent's child path and the ages
  (`ConsentFlowRule`), the one manager of everything unprompted (`UnpromptedRule`, `UnpromptedRegistry`, over the one offer pace
  `OfferPaceRule` moved here), packs' pause and Not enough space, battery saver and a call (`PowerSaveRule`, `AudioInterruptionRule`).

- **What it holds (K4, §9, part 4):** the four formats (`ScreenFormatRule`), the router (`RouterRule`), the launch and the first pages
  (`AppFlowRule`: Start, the consent's place, Hello, Choose, the camera and its refusal, Skip, a relaunch), the screens' registries
  (`ScreenRegistry`, `OverlayRegistry`, `SectionRegistry` + `SectionRule`, Choose's questions, Explore's orders), the foot control slot
  (`FootControlSlot`) and the action bar's own rules over Services.Ui's `ItemListRule`.

  In all: 56 rule types, 8 Services record files, 6 Data files, 2 Editor files, 5 part-4 files and **164 NUnit tests in 28 fixtures**
  (71 in part 1, 27 in part 2, 30 in parts 3 + 5, 18 in K3, 14 in K4, 4 in K5, §10). The tests port 97 of the Lab's 122 Node checks on part 1's sources and 17 of 22 on part 2's, and the pure kernels of 12 browser checks (K3: test15q's [unprompted] and [instruments] kernels).
- **What it is not:**
  - the runners: the ProfileService, LanguageService, MotionService, the metrics port, the EffectDirector (state and events), the theme's tokens;
  - the views: the scope bar, Settings, Who's exploring, the consent panel, the screens, the media players and the Reconstruction label;
  - the Editor rows and drawers (part 2's rows are cited in PORT_MAP §12);
  - the effects' looks as data (M3's wall-life.json), Authoring and Make media (PORT_MAP §8 and §13 say why each waits);
  - the views of part 4 (the screens, the UIDocument hosts, the USS per format: §9.4) and of K3's rules (ConsentView, the dock, the dev
    panel's study tools: §8.4).
- **The map from the Lab:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, and what it replaces in the Unity project (§7, §13).
- **Compiled and run:** all 164 tests pass outside Unity (2026-12-03, K5). Every mutation turns at least one test red (§5, §8.2, §9.2, §10.2).

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Rules/<Feature>/*.cs` (Scope, Words, Profile, Motion, Consent; part 2: Media, Effects) | `Services/Runtime/Rules/<Feature>/`, the same subfolders | `TileStories.Services` (L1) |
| `Runtime/Records/ScopeCell.cs`, `ShownTags.cs`, `VisitorProfile.cs`, `MediaRecord.cs` | `Services/Runtime/Records/` | `TileStories.Services` (L1): see "the one structural rule" below |
| `Runtime/Data/ProfilesDefinition.cs`, `WallLanguages.cs`, `MediaDocument.cs` | `Services/Runtime/Data/` + a new `Services.Runtime.Data.asmref` | `TileStories.Data` (L3) |
| `Runtime/Data/FeedbackSettings.cs` | `Feedback/Runtime/Data/` + a new `Feedback.Runtime.Data.asmref` (the Feedback domain is born with its Data folder only) | `TileStories.Data` (L3) |
| `Tests/EditMode/*.cs` (16 fixtures + `LabScopeFixture.cs`, `LabMediaFixture.cs`, `LabEffectFixture.cs`) | `Services/Tests/EditMode/` (its asmref already points at `TileStories.Editor.Tests`) | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity | — |
| `PORT_MAP.md`, `README.md` | stay in `proj_guides/_6.8_M2_Services_Kit/` | — |

Let Unity make every `.meta`. Namespaces:

**Placed by M2.0:** `Rules/Scope/` (ScopeDimension, ScopeField, ProfileValues), `Rules/Motion/MotionRule.cs`, `Rules/Profile/TextStepRule.cs`, `Rules/Effects/EffectKinds.cs`, `ServicesMotionRuleTests` (ScopeCell and ConsentRule were already in). **The kit's `Rules/Effects/EffectKinds.cs` is now a MIRROR of Unity's (K3, gap 10): never copy it**; the compile check fails when it differs from Unity's. `ServicesProfileValuesTests` and `ServicesScopeDeclarationTests` come with `ProfileRule` in M2: their `LabScopeFixture` needs it.

- the rules, the Services records and the Services Data records: `TileStories.Services`;
- `FeedbackSettings`: `TileStories.Feedback`;
- the tests: `TileStories.Editor.Tests`.

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use (part 2's too: PORT_MAP §13). The existing
`TileStories.Services.MediaKind` (a field's file type) is left alone: a record's kind is a string of `MediaVocabulary.Kinds`.

**The one structural rule.** Services is L1 and Data is L3, so a Services rule cannot read a Data record. The kit keeps that arrow:
- **Services records:** a value type the scope's rules read and the Data documents hold. `ScopeCell` is in every family's cells, `ShownTags` is on blocks, steps and places, `VisitorProfile` is saved on the device, and `MediaRecord` is read by the media rules and the voice and music runners. These live in Services. Data names Services, which the level table and `DataInertTests` allow.
- **Data records:** the authored documents no rule reads (`app/profiles.json`, wall.json's languages, `app/feedback.json`, `media/<home>.json`). The host turns them into the rules' plain inputs (`ScopeDimensions`, `ProfileContext`, `LanguageOption`s, the `metrics` flag), as `CardLanguageRule.Shown` already takes plain inputs today. The adapters are about 20 lines and belong to the host (§3).

## 2 · The asmdefs

- **`TileStories.Services`** (`Services/Runtime/TileStories.Services.asmdef`) needs **nothing new**. The rules use only `System`, `System.Linq` and `System.Globalization`. `noEngineReferences` could even be true for `Rules/` and `Records/` if decision 3 of _6.0 splits a `TileStories.Services.Rules` assembly.
- **`TileStories.Data`** must reference `TileStories.Services`. This is already in the level table (L3 → Services). If M0c has not made `TileStories.Data` yet:
  - point the two new Data asmrefs at the current runtime assembly `TileStories` (`Framework/Wall/Runtime/TileStories.asmdef`, GUID `9684a9acb0ad15443a3df046d245f1cb`);
  - it already references `TileStories.Services`.
- **`TileStories.Editor.Tests`** already references `TileStories.Services` and `TileStories`. Nothing to add.
- **Who references the rules next:** `TileStories.Editor` (the scope bar, the word box, 1.1, 1.7, 8.1) and every runtime domain above Services. All of them already reference `TileStories.Services`.

## 3 · Using it in M2

- **The dimensions** (the plan's ScopeDimensions): `new ScopeDimensions(theme styles, theme modes, wall language codes, profiles.audiences ids, profiles.depths ids)`.
  - Built once per load and again after an Editor change to an owner.
  - An audience added in 1.1 gives every Audience field a new, empty cell.
- **The profile:** a `ProfileContext` from `ProfilesDefinition` (audiences, depths, defaults, age bands), the theme (styles, modes, its default mode), the wall's theme picks and the device (light or dark, Reduce Motion).
  - `ProfileRule.Resolve(visitorProfile, context, knobsAt)` once per change. `knobsAt(style, mode)` reads each theme knob's cell with `ProfileValues.Get`.
  - A new visitor, and Forget, is `ProfileRule.Defaults(context, opensIn, fallback)`.
- **The language:** `LanguageRule.Resolve(profile.lang, wall languages as LanguageOption, fallback, opens_in, near, the device's locale)`.
  - The scope options are `options.ToScope(pick.Lang)`.
- **Every read of a declared field:** `ProfileValues.Get(cells, field, scopeOptions)`. **Every Editor write:** `ProfileValues.Set(cells, field, dims, barOptions, value, fill)`.
  - `fill` is 0.2 "Filling an empty field" (For everyone = true).
  - The scope bar's "! n empty" is `ProfileValues.EmptyAll`.
  - The ⚠ on a row is `ProfileValues.Cell(...) == ""`.
- **Words:** `WordCellRule.For(cells, lang, audience, key)` for content words. The Editor's word box writes through `WordCellRule.Set`. Interface words live in each domain's own word file, written by the words importer (part 3, §7; not the Localization package: _6.0 §3), read through the same rule.
- **What shows:** `ShownRule.IsShown(tags, scopeOptions)` for blocks, rows, places and guidance; `StepShown` for a guide step. The Editor's tag widget writes through `ShownRule.Set`.
- **Motion:** `ResolvedProfile.Motion`. A view asks `MotionRule.Of(kind, motion, reducedTransition)` and never decides "reduced" itself.
- **Text size:** `ResolvedProfile.Options.Step`. The theme precomputes each `--ts-size-*` token with `TextStepRule.Size` per step.
- **Consent:** `ConsentRule.Due(settings.metrics, answer)` shows the consent after Start.
  - The metrics port sends only when `MaySend(Metrics, ...)` is true, through `MetricsEventRule.CleanDeclared` and `Pairs` (K3: `Clean` retired).
  - The crash reporter starts only when `MaySend(CrashReport, ...)` is true.
  - At Yes, `NewAnonymousId(random)`.
- **Media (part 2):** the host reads every `media/<home>.json` once per load and keeps one list of records: the library (a still or an input may live in another home).
  - Every reference: `MediaLibraryRule.Find(library, reference)` (`media:<id>` or a bare id).
  - The Media frame, the gallery, the viewer and How we know: `MediaCreditRule.Credit(record, lang)`, the caption through `WordCellRule.For(record.caption, lang, "", "")`, the label through `MediaLabelRule.Of(record)`.
  - Every use that names a file: `MediaLadderRule.Rung(record, ctx)`, with `ctx.Reduce` / `ctx.Calm` from `MotionRule.LevelOf(profile.Motion)`, the phone's tier, the load state and the one-decoder rule. The Editor's review preview sets `Preview`.
  - 5.1's Ready for visitors line: `MediaReadyRule.Problems(records, library, plane, MediaStage.Authoring)`. The build for visitors fails on any problem at `MediaStage.Shipped`.
  - The credits page (Settings › Help and about › About): `MediaCreditRule.Credits(library)`. The pack meter: `MediaLibraryRule.Packs`.
  - What a picture depicts: the WallTime kit's `DepictsSource(r.id, r.kind, r.name, caption en, credit en, r.depicts)`.
- **Effects (part 2):** the host turns each look record into `EffectLookFacts` and each use into `EffectUseFacts` (its `WhenFitsHome` from WallTime's `whenFitsHome`).
  - A played effect: `EffectResolver.Resolve(looks, use, profile.Motion, reducedTransition, fadeMs)`. Its `Form` keys the player's quieter look, its `Knobs` are the values, its `Ease` is the EasingMode name. No player reads a look's values itself.
  - The form alone (a marker, a card's motion): `EffectGateRule.Gate(look, motion, reduced, floor)`.
  - The build check and 3.1.5's budget meter: `EffectBudgetRule.Problems(looks, wallUses, budget)` and `Cost`.

## 4 · Open questions, each with a recommendation

1. **One cell type.** The WallTime kit adds `LangCell {key, value}` to Data for M1. This kit adds `ScopeCell {key, value}` to Services, because the scope's rules must read cells and Services cannot see Data. On disk the two are the same JSON. The options are:
   - (a) `ScopeCell` is the one cell type, and `LangCell` is replaced by it when M2 lands, with no change on disk (JsonUtility reads by field name);
   - (b) keep both.

   **Recommended: (a).** If M1 has not placed `LangCell` yet, use `ScopeCell` there from the start (in Services).
2. **How a field declares its kind.** The Lab declares by path (`SCOPE_FIELDS`); the plan says "an attribute on the config field, by kind". The kit ports the path registry (`ScopeDeclarations`), because the Editor's rows find fields by their data path. The options are:
   - (a) a `[Scoped(ScopeKind.Design)]` attribute in Services on each Data field, read once by the Editor into `ScopeDeclarations`;
   - (b) one static table of paths in Services.

   **Recommended: (a).** The declaration sits on the field it describes, and no Services file names a Data path.
3. **Crash reports and consent.** The Lab has no crash reporting; M1 adds crash reports to a signed dev build. The kit proposes:
   - crash reports follow the visitor's metrics Yes;
   - a development build on the developer's own device always reports;
   - the build's switch can turn them off.

   The options are:
   - (a) as proposed, one consent for metrics and crashes;
   - (b) crash reports without consent (legitimate interest, no personal data);
   - (c) a second question.

   **Recommended: (a)** for the pilot. The study runs under ethics approval, and one Yes is simplest to explain. The consent's words then mention crash reports (1.7 › The consent's words).
4. **Where media records live** (the next kit). The plan's tree puts "media records" in Services, the voice and music rules in Services read them, and Services cannot see Data. The options are:
   - (a) `MediaRecord` and its rules in Services, as a Services record like `ScopeCell`, and `media/<home>.json`'s document in Data holding a list of them;
   - (b) records in Data and rules in Wall (L4), with voice and music reading media through Wall.

   **Recommended: (a).** It keeps the rule beside its record and matches the plan's tree.
5. **The phone's own text size.** The Lab previews "Phone" as M (step 1). On a device, Phone should follow the system's font scale. **Recommended:** the host maps the device's scale to the nearest step (S 0.9, M 1, L 1.2, XL 1.36) before calling the rule. `TextStepRule.TextOf("phone")` stays M as the fallback. Spike it on Thursday's device session with Android's font scale at 1.3.
6. **wall.json's languages.** Today `languages` is a list of codes, and the Lab decided a locale per language, a fallback, Opens in and Another region. **Recommended:** `WallLanguages` replaces it under a new key `langs` in wall.json version 3, migrated in the Editor: each code becomes `{code, locale: ""}`, the first is the fallback, Opens in is Phone and Another region is Use. `CardLanguageRule` is then retired.

Part 2's questions:

7. **How a look stores its knobs** (M3's wall-life.json, the card library, 2.4's marker looks). The resolver reads knobs as a flat map, a nested knob by its dotted path. The options are:
   - (a) a look stores its knobs as a list of `{key, value}` pairs, as the cells do, and each kind declares its knobs once (type, range, word) for one generic Editor row;
   - (b) a typed class per kind (as `EffectDefaults.PulseDefaults` today), with an adapter to the flat map.

   **Recommended: (a).** One drawer serves every kind from the declarations (no per-kind drawer), JsonUtility reads it, and a new kind adds no class.
8. **The prototype's Drafts in Unity.** The Lab plays a Draft the developer picked for the wow (`labDraft`) on the wall; a shipped build never plays a Draft. The kit's ladder plays a Draft only in the Editor's preview. The options are:
   - (a) a record flag `lab_draft` and a `MediaRungContext.PlaysDrafts` that only a development build sets;
   - (b) no Drafts on a phone: a take is approved before it plays.

   **Recommended: (a)** while the media are drafts (no finals before Unity): device checks need the wow takes, and a release build still refuses them (`MediaReadyRule`, Approval).
9. **A credit missing in one language.** `MediaCreditRule.Credit` shows nothing in a language with no credit (call 37 b), but a CC BY credit is the licence's condition. The options are:
   - (a) `MediaReadyRule` adds a problem for a record whose credit has text in one of the wall's languages and not in another (the wall's languages as an argument);
   - (b) credits alone fall back to the wall's fallback language.

   **Recommended: (a).** It keeps one word rule and stops the gap at the build.
10. **The schema drafts disagree with the Lab** (`_6.3_M1_Data_Kit/schemas/media.schema.json` and `common.schema.json` EffectUse; PORT_MAP §14): no `map` kind, no "In review" state, no tier "none", no `depicts`, `format` as a string, EffectUse's `intensity` a number and its `cue` 3 values ("tour_step") where the Lab has 10 ("step"). **Recommended:** M2 regenerates both from the kit's records and the Lab's values, as media.schema.json's own x-status says it will.
11. **Calm and the Wall Life loops.** Calm stills every loop the visitor did not start, so the Lab's own Calm values of the flow looks, the carriage, the ships, the walkers and the lanterns never play (their kind is "ambient loop"). The options are:
   - (a) keep the rule, and drop those Calm values from M3's data (a loop's Calm form is "still");
   - (b) give those looks a gentler kind that keeps playing at Calm in their Calm form.

   **Recommended: (a).** It is the decided meaning of Calm (MotionRule), and the stills already read well ("the river as it is").
12. **Prototype-only, one step deep.** `ProtoOnly` follows a record's inputs one step, as the Lab. A record made from a record made from the photo is missed. **Recommended:** follow the inputs to the end (each record once), when the Ready rule lands in Unity.

**Notes for the builder, not decisions:**
- **The card's text fallback changes** when its words become cells. `BlockFieldReader.Pick` falls back to the wall's first language; `WordCellRule.For` shows nothing (call 37 b), as the Lab decided. Card tests that expect the fallback then change on purpose (PORT_MAP §7).
- **`BlockBindContext.ReduceMotion`** is set from `MotionRule` (`LevelOf(...) != Follow`) until each block asks `Of(kind)`.
- **Cell order:** `ProfileValues.Set` keeps cells in the combinations' order. The canonical writer still drops empty cells.

## 5 · What was checked, and what only Unity can check

**Checked here, outside Unity**, the same way as the WallTime kit (no .NET SDK on this PC):
- `_compile_check/build_and_run.sh`: Unity 6's bundled .NET 6 runtime runs its bundled Roslyn `csc.dll` on `Runtime/` + `Tests/` + a 40-line reflection runner;
- C# 9, against the plain .NET 6 assemblies (no UnityEngine), and Unity's own `nunit.framework.dll` from the project's `Library/PackageCache` (read only);
- output in the session's scratch folder, never in the kit or the project.

Results:
- **0 errors, 0 warnings** (`-warn:4`), part 1 and part 2 compiled together;
- **98 of 98 tests pass**;
- **part 2: 59 new mutations** (ML, LB, CR, RD, LD, EG, ER, EB, EK), each turning at least one test red, and **every one of the 27 new tests red under at least one**. Among them the Lab tests' `MUTATE` twins: the label ignoring frame 0, the rights check dropped, the ladder playing a Draft for visitors, the shipped stage forgetting the prototype's records (test12s); the check ignoring the review state and the still (test12b); the gate ignoring the level and the floor, the check no longer asking for Calm (test11v). Part 1's code is unchanged since its run;
- **part 1: 81 mutations**, each turning at least one test red, and **every test red under at least one** (`_compile_check/mutate.py` copies the kit to a scratch folder and applies them one at a time; nothing touches the kit). They include the Lab tests' `MUTATE` twins:
  - an empty cell falling back to another option's value, and the fill copying over values (test11k);
  - Expert locking Deep, Fun opening Playful, a style's own option over the cell, and Forget keeping the audience (test10i);
  - another region always used, the fallback standing in for an empty word, and English's pack for a language with none (test10o);
  - the phone ignored, Calm stopping the transitions, Cuts ignored, and an unknown kind played (test10r);
  - Deep-only items shown on Normal, and the reader ignoring the audiences tag (test11s);
  - the metrics ignoring the consent, and the schema keeping every field (test15f).

Run the check again with `bash _compile_check/build_and_run.sh <scratch folder>` (Git Bash). Run the mutations with
`PATH="/usr/bin:$PATH" python _compile_check/mutate.py <kit folder> <scratch folder> [ids...]` (367 since K4, about
two hours: run them in batches, one compile at a time; the ids, such as `ML1 EG3`, run only those; Git's bash must come first on PATH, and the compile
passes its arguments through a response file so a long scratch path stays under Windows' command-line limit). The heavy lock first.

**Only Unity can check these:**
- **JsonUtility on the records:**
  - `List<ScopeCell>` and `ShownTags` inside a Data record surviving a save;
  - an absent `aud` read as an empty list (the rule treats it as everyone);
  - field initializers kept for missing keys (`opens_in` "phone", `metrics` true, `extra_imp` 2).
- **Unity's API profile:** the compile used .NET 6's libraries; everything used (LINQ, `CultureInfo`, `HashSet`, local functions) is also in Unity's .NET Standard 2.1 profile, but only Unity's compile proves it.
  - `CultureInfo.GetCultureInfo("pt-PT")` under IL2CPP on Android is unproven until the device check. If the culture data is stripped, `FormatRule.Number` falls back to the invariant form.
- **The Test Runner** finding the fixtures through the existing asmref, and the test names it shows.
- **The guards:** `RulePurityTests` and `DataInertTests` do not exist yet. By reading:
  - every `*Rule`, `ProfileValues`, `ScopeDeclarations`, `MediaVocabulary`, `EffectKinds` and `EffectResolver` (the Lab's Unity name, kept) is plain C# with no engine type: `RulePurityTests` should list the last three by name;
  - the Data records name only `System` and Services types.

## 6 · Part 2: media records and effects (2026-11-30)

Built on the Architect's decision 4 below: `MediaRecord` and its rules in `TileStories.Services`, held by `media/<home>.json` in
`TileStories.Data`; the cells are `ScopeCell`; the effects reuse `MotionRule` and add no second motion table.

**Decided while porting (the builder's, to confirm):**
- **A record's kind is a string** (`MediaVocabulary.Kinds`), as the JSON stores it; the existing `MediaKind` enum (a field's file type) keeps its meaning. The record's source is `MediaProvenance`, not `MediaSource`, beside the loader `IMediaSource`.
- **A record with no review state is a Draft** (the Lab's default is approved): a record read without the key never ships by accident.
- **A reference may be a bare id** (`MediaLibraryRule.IdOf`), as the schema's `still` stores one; another typed reference (`look:`, `scene:`) names no record.
- **Hero and Before / After are uses, Panel is a role.** A record's role is what it does on the wall (`MediaVocabulary.Roles`, "panel" among them, "oldmap" added); where it is used is the use's field (`MediaVocabulary.UseFields`: img, before, after, ...).
- **`depicts` is on the record** (the schema lacks it; 5.1 has a Depicts row). WallTime's `DepictsRule` reads it through its `DepictsSource`; nothing is duplicated here.
- **The record leaves out** `files`, `format`, `lods` and the fits' cover and origin: their readers are the players, the bake and the Editor (PORT_MAP §13).
- **The effects read plain inputs** (`EffectLookFacts`, `EffectUseFacts`), not M3's look records, which M3 designs (question 7). A look of an unknown kind is an error, as an unknown motion kind is.
- **Two credits are one** when every language reads the same, the cells' order aside.
- **The stage is an enum** (`MediaStage.Authoring`, `Shipped`): the Editor and a development build warn, a build for visitors refuses.
- **The Editor lines are English and name the record** ("Azulejo arch (a stand-in): In review, not approved"), as every Editor message names things, not ids.

**Only Unity can check, beside §5's list:** `List<float>` (`fits.box`, `focus`) and the nested `MediaMake.inputs` through JsonUtility; a `long` `size` read from a JSON integer; the nested records' initializers kept for missing objects (`fits`, `make`, `evidence` never null).

## 7 · Parts 3 and 5: the words importer and the device state (K2, 2026-12-02)

Ported from the **committed** Lab (HEAD 80130bf, taken with `git archive` into a scratch folder). Round L2e was editing the Lab's
consent, the unprompted manager, packs and slices in the working tree at the time: none of that is ported (§7.6, the hand-off).

### 7.1 · What it holds
- **Part 3, the words importer** (`Rules/Words/`, `Records/WordFile.cs`, `Editor/Words/`):
  - `WordCsvRule`: reads the Lab's `ui_words.csv` (RFC 4180; languages from the headers; owner and where from Shared Comments) and ports `words_csv.js --check`;
  - `WordImportRule.Plan`: the CSV + the owners map + the audiences + the existing word files → every domain's `WordFile`, the domains to write, and the report. Stable keys; adds in the CSV's order; a key whose owner moved goes to its new domain with the author's cells; a cell the author changed is never overwritten (each entry keeps `lab`, the cells the last run wrote; a Lab change to an author's cell is a reported conflict); orphans reported, never deleted; a row no domain owns reported, never written; an empty text writes no cell;
  - `WordFileJson.Write`: the canonical file (a re-run that changes nothing writes the same bytes);
  - `WordOwners.Lab()`: the owner → domain table (data; question 13); `WordImportShell`: the thin file shell + `WordImportReportText`.
- **Part 5, the device state:**
  - save slices: `SaveSliceRegistry` (register, owner of a key, undeclared keys, `Forget` → `ForgetPlan`, named partial clears), `SaveSlices.V1` (_6.0 §3's table, the Lab's own), `SaveFileRule` (the file, its version: Fresh, Current, Migrate, Reset);
  - the study's instruments: `SessionIdRule` (`K7M-3PQ`; the version stamp "0.99 (212)"), `MetricEventList` + `EventListV1` (M2a's row of _6.0 §4.6), `MetricsEventRule.CleanDeclared`, `ForRemote` (§9 Privacy) and the `n` field, `SessionLineRule` (the local sink's line, its reader, consent declined = no file);
  - `OutboxRule` (live sends at once, offline waits, back online sends oldest first, only the waiting persist), `VisitClockRule` (the welcome starts it; 30 minutes away ends a visit);
  - `DeviceTierRule` + the thermal port, **moved from `_6.9`** (Services owns it; `_6.9` keeps a pointer);
  - `NetworkRule` (live, Wi-Fi, the slow wait, Unity's reachability, the notice's banner → mark → Back online), `OfflineFormRegistry` + `OfflineRule`, `PackRule` (the Wi-Fi rule, the download's states, the offer, the budgets), `PacksPolicy` / `OfflinePolicy` (Data), `PacksSlice`, `OutboxEntry`;
  - the media source beside `Resources`: `MediaSourceRule.Pick` (Addressables by the media id, Resources for a legacy path, the default stock) and the move test's pure part `MediaMoveRule` (`Compare`: every field the same bytes before and after; `IdOf` / `Ids`: the legacy files' ids).

### 7.2 · Counts and checks
- **128 NUnit tests in 22 fixtures, all passing** at K2's end (K3: 146 in 24, §8.2) outside Unity (2026-12-02; 0 errors, 0 warnings; 17-26 s for the compile and the run). New: **30 tests in 6 fixtures** (`ServicesWordImportTests` 9, `ServicesSaveSliceTests` 4, `ServicesStudyTests` 4, `ServicesNetworkTests` 5, `ServicesPackMediaSourceTests` 4, `ServicesDeviceTierRuleTests` 4); part 1's `ServicesConsentTests` unchanged and green with the schema's `n`.
- **Rule types: 37** (part 1: 12, part 2: 10, parts 3 + 5: 15: `WordCsvRule`, `WordOwnerMap`, `WordImportRule`, `WordFileJson`, `SaveSliceRegistry` with `SaveSlices` and `SaveFileRule`, `SessionIdRule`, `MetricEventList` with `EventListV1`, `SessionLineRule`, `OutboxRule`, `VisitClockRule`, `DeviceTierRule`, `NetworkRule`, `OfflineFormRegistry` with `OfflineRule`, `PackRule`, `MediaSourceRule` with `MediaMoveRule`). Services record files: 7 (+ `WordFile.cs`, `DeviceTierRecords.cs`, `DeviceStateRecords.cs`). Data: 5 files (+ `ServicesPolicy.cs`). Editor: 2 files.
- **Lab fixtures** (`_compile_check/export_lab_services.js` on the committed Lab): `LabWordsFixture` (12 CSV words as `words_csv.js` writes them and the Lab's own `D.words.tx` cells), `LabDeviceStateFixture` (`SAVE_SLICES`, `SESSION_STATE`, the 8 `offlineFormDef` records).
- **The first real split** (`_compile_check/split_words.sh`, `WORDS_SPLIT_REPORT.md`): 2065 rows, **1754 words in 15 domain files**, 4128 cells, 311 audience words, 0 unowned, 0 CSV problems; **7016 reads compared with the Lab's own `D.words.tx`: 0 differ**.
- **Mutations:** **85 new mutations** (DT 14, WI 11, WC 4, WO 2, WJ 1, SS 9, SI 3, EL 4, PV 3, SL 4, OB 3, VC 3, NW 9, OF 2, PK 6, MS 3, MM 4; `_compile_check/mutate.py` now holds 225), run on 2026-12-02 (23 min): 81 turned a test red at once; 4 were silent (WI8 an empty text written as a cell, WC2 the owner cut at the first space, WO2 the first prefix, SS2 the least specific key) and were met by a sharper assertion or a sharper mutation (WC2 now: where keeps the separator); re-run, **all 85 turn at least one test red, and every one of the 30 new tests is red under at least one**. The Lab tests' `MUTATE` twins among them: SS9 (test15p: Forget skips routes), VC1 (test13c: the clock left to the first route), NW1 and NW6 (test15i: the network always live, the slow wait skipped), PK1 (test15i: the Wi-Fi rule ignored), WC3 (`words_csv.js`: a duplicate key). Part 1's C6-C9 re-run on the refactored `MetricsEventRule`: still red.
- **`_6.9` after the move:** 97 of 97 pass (its device tier's 4 tests and V1-V13 moved here as `ServicesDeviceTierRuleTests` and DT1-DT14).

### 7.3 · Where each new file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Rules/{Words,Saves,Study,Outbox,Visit,Device,Network,Packs}/*.cs`, `Runtime/Rules/Media/MediaSourceRule.cs`, `Runtime/Rules/Consent/MetricsEventRule.cs` (updated) | `Services/Runtime/Rules/`, the same subfolders | `TileStories.Services` (L1) |
| `Runtime/Records/WordFile.cs`, `DeviceTierRecords.cs`, `DeviceStateRecords.cs` | `Services/Runtime/Records/` | `TileStories.Services` |
| `Runtime/Data/ServicesPolicy.cs` | `Services/Runtime/Data/` (its asmref from part 1) | `TileStories.Data` (L3) |
| `Editor/Words/WordOwners.cs`, `WordImportShell.cs` | `Services/Editor/Words/` (its asmref exists: `Services/Editor/Services.Editor.asmref` → `TileStories.Editor`) | `TileStories.Editor` |
| `Tests/EditMode/` (6 new fixtures + `LabWordsFixture.cs`, `LabDeviceStateFixture.cs`) | `Services/Tests/EditMode/` | `TileStories.Editor.Tests` |
| the word files the importer writes | `<Domain>/Runtime/Words/<Domain>.words.json` (15 domains today) | data, read by Services' word service |
| `WORDS_SPLIT_REPORT.md`, `_compile_check/` (`split_words.sh`, `SplitRunner.cs`, `export_lab_services.js`) | stay in the kit | — |

A grep of `Assets/` on 2026-12-02 found none of the new type names in use (`DeviceTier*` lived only in `_6.9`).

### 7.4 · Using it in M2a (what the builder still writes)
- **Instruments first:**
  - `SessionFileSink` (Services): at the consent's Yes and at every Forget, `SessionIdRule.New`; each event through `MetricsEventRule.CleanDeclared(visit, eventList, ...)`, then `SessionLineRule.Line` appended to `FileName(session)` in `persistentDataPath`, only while `MayWrite`; a remote sender (with PUB) gets `ForRemote(e)`;
  - the metrics port's list: each owner's own at boot, checked against `EventListV1.Reference` (K3, §8.4); the session start's `what` is the profile (`StudyEventRule.StartWhat`), the switch each event's `adapt`; the frame event's `what` is `DeviceTierRule.Warning(port)` as a word;
  - Help and about and the dev panel show `SessionIdRule.AppStamp(Application.version, build)` and the session id; Export sessions shares the files (Android's share sheet).
- **Saves:** `SaveSliceRegistry` composed by AppShell from each domain's Registrations (`SaveSlices.V1`'s Services rows + Card's `card` registered over `CardLocalState`); the store reads and writes one file per slice with `SaveFileRule`; New visitor / Forget runs `Forget()`'s plan (and resets the visit's memory, closes the session file, starts a new id); a guard runs `Undeclared` over every key a domain saves.
- **Words:** the menu item over `WordImportShell.Run` (JsonUtility as `readFile`), run at each block's start; Services' word service reads each domain's file (chain wall → app → framework, same language) through `WordCellRule.For`; the card's `CardStrings` / `CardStringTable` retire into `Card.words.json` (§7.5's migration list).
- **Network and packs:** `NetworkService` (reachability each second or on a change; a request past its timeout marks it slow) feeding `NetworkRule.Follow`; the notice view on the system notices' dock (through the unprompted manager once ported); the `OfflineFormRegistry` filled by each Host; the outbox store (`OutboxRule`, `Persisted` saved); Downloads and the offer views over `PackRule` and `PacksSlice` (the download on the installed groups until PUB).
- **Media:** an `AddressablesMediaSource` beside `ResourcesMediaSource` and a picking source that asks `MediaSourceRule.Pick` per value; the move test walks every media field of every LivingRoom place before and after, hashes the loaded bytes and asserts `MediaMoveRule.Compare` has no Lost, Changed or IdClash; the video spike first (_6.0 §3).
- **Effects:** the EffectDirector (M3) calls `EffectGuardRule.Step` then `DeviceTierRule.Step(..., guard.Steps, tiers)`; floors from `DeviceTierRule.Floor(state, EffectGuardRule.FormFor(kind, guard.Steps), thermal, tiers)`.

### 7.5 · Decided while porting (the builder's, to confirm) and questions with recommendations
**Decided while porting:**
- **The session id is the plan's, not the committed Lab's:** six of `ABCDEFGHJKMNPQRSTUVWXYZ23456789`, `K7M-3PQ` (L2e's draft has the same shape).
- **The event list's new pairs** (session start/end, place tap, card close, search use, frame perf, study mark) take L2e's draft names (K3: L2e's committed names, the six kinds and `Clean` retired, §8.1).
- **A card's close carries `n`** (the blocks reached): one optional field after `ms`, inside schema v1 (frozen before 17 Dec).
- **Interface words with an audience's own text** are cells for every audience (`en|expert`, `en|fun`, ...), as the Lab's `TAud`: a new audience gets empty cells, never Fun's text.
- **An empty CSV text writes no cell**; the report counts it per language (the missing-translations list's input).
- **A save file from a newer app, or with a missing migration step, resets** (logged); the file is rewritten at the next save.
- **The importer's memory is in the word file** (`lab` cells beside `cells`): one file per domain, no side file.

**Questions:**

13. **Who owns a word.** 105 of the CSV's 154 owners have no node in EditorIndex.json, and 12 parts have several owners there. The options are:
    - (a) the kit's `WordOwners.Lab()` table (exact ids, then prefixes), kept by the builder;
    - (b) `words_csv.js` writes a Domain column from the Lab's own module of each part (the Lab is the source of truth);
    - (c) the index gives every part id one owner (L2d's schema).

    **Recommended: (b)** in the next Lab round, with (a) until then: the first split already places all 1754 words (DevTools holds the Preview strip's 69).
14. **The voice offline.** ~~The Lab's voice form says "The phone's voice"~~ **Closed by L2e:** "The words shown, silent (a recorded clip still plays)" offline, "The words at once, the voice when it comes" slow (`ServicesDeviceStateTests.TheVoice_*`).
15. **The 35 Unity words the CSV lacks.** Unity's `CardStrings.asset` holds 30 words the Lab retired (`family_*`, `format_*`, `kind_*`, `nav_more`, the language names, `visitor_settings`, `settings_appearance`) and 5 it never had (`time_open`, `time_home`, `time_done`, `time_chip`, `time_chip_back`, M1's). LivingRoom's `LivingRoomCardStrings.asset` holds 5 wall words (`living_room_object_*`, `living_room_kind_size_comparison`). **Recommended:** M2a's migration writes Unity's 179 into `Card.words.json` first and runs the importer over them: the 30 retired show as orphans for the builder to delete with their uses; the 5 `time_*` go to `WallTime.words.json` by hand (and to the Lab's CSV in its next round); LivingRoom's 5 become `Apps/LivingRoom/Data/words/card.json`.
16. **The Lab's `TXT` shows a word's key when its text is empty** (`L(o)||k`), against call 37 b. **Recommended:** the Lab shows "" for a known key with an empty cell (the key only for a missing key), as `WordCellRule.For`.

### 7.6 · Waiting for the Lab: the hand-off (done by K3, §8)
`git log --oneline -8 -- proj_guides/_4.2_TileStories_Lab/lab_src/src` on 2026-12-02 (end of K2): the newest commit is still 80130bf, so
L2e's work was uncommitted; **K3 ported items 1-3 from 62beb22 (§8); item 4 (net.say) is fixed in the Lab.** Port each piece from the committed files when L2e lands (`_compile_check/export_lab_services.js`
re-exports the fixtures; a re-run of `split_words.sh` refreshes the words):
1. **`UnpromptedRule` + `UnpromptedRegistry`** (the one manager for everything unprompted, _6.0 §2 and §9): L2e's `services/unprompted-plan.js` and `unprompted.js` (the class order safety > notice > answer > ask > offer > remark > tip; the paces offer, tips, state, own, once; `unpromptedMay`, `unpromptedNext`, `unpromptedRank`), the offer pace moved out of `world/suggest-plan.js`, guidance's gates (`guidance/service.js`, `present.js`) and the system notices' priorities (`components/messages.js` `sysNotice`; every module's `unpromptedDef` record, network's and packs' among them). Then `PackRule.OfferDue` and the network notice go through it.
2. **The consent and assent rule:** the guardian's consent + the child's assent (`feedback/feedback.js`, the consent's `who`: adult, or guardian + assent; the path without consent). Then `ConsentRule` gains `who`, `SessionLineRule.MayWrite` gains the child's path, and the `app consent` event's `what` carries it.
3. **L2e's other uncommitted changes to re-sync:** packs' pause and resume (`got`, the share downloaded) and Not enough space (`storage`, the phone's free space) → `PackState` + `PacksSlice.got`; the `study` slice (the session files, **kept** by New visitor, erased by id with M13) and `forgetVisitor` ending the session first (`studyEnd("new visitor")`) → `SaveSlices.V1` + `ForgetPlan`; `study-plan.js` (`APP_VERSION`, `STUDY_EVENTS` with `profile change`, `unprompted shown/taken/notnow/ignored`, the condition and the lock) → `EventListV1` (its names were aligned to the draft) and the session start's `what`; `device-state.js` (battery saver: the device tier one step down and every effect's Calm; a call pausing the audio) → `PowerSaveRule`, `AudioInterruptionRule` in Services beside `DeviceTierRule`.
4. **A slip in L2e's working tree to tell its worker:** `services/network.js` `netSay` now shows the notice `net.say` but its timer still clears `net-say`, so the line would never clear.

### 7.7 · Only Unity can check (beside §5)
- JsonUtility reading `WordFile` back from `WordFileJson.Write`'s file (the nested `cells` and `lab` lists), `PacksSlice`, `OutboxEntry`, the policies' initializers;
- `persistentDataPath` appends surviving an app kill (one line lost at most); the share sheet's export;
- `Application.internetReachability` on the tablet in airplane mode and on a weak Wi-Fi (17 Dec);
- Addressables' catalog lookup by the media id, and the video spike;
- System.Text.Json is used only by `_compile_check/SplitRunner.cs` (never copied).

## 8 · K3: round L2e's study, consent, unprompted manager and phone states (2026-12-02)

Ported from the **committed** Lab (62beb22, `git archive` into a scratch folder). Every rule is compared with the Lab's own answers,
exported by `_compile_check/export_lab_services.js` (new: `LabStudyFixture`, `LabUnpromptedFixture`, `LabPacksFixture`; re-exported:
`LabDeviceStateFixture` (13 slices, the voice's new forms), `LabWordsFixture` (1790 keys)).

### 8.1 · What changed, by item
1. **The event list and the session, as the Lab's** (`Rules/Study/MetricEventList.cs`, `Rules/Consent/MetricsEventRule.cs`):
   - `EventListV1.Reference` = the Lab's `STUDY_EVENTS` (20 features: the Lab's 19 + `place tap`, D3), each with its block and the
     **owner that registers it**; `V1` = the 17 Dec freeze (M2a + M2b's mark: session, app, profile, place, card, search, frame, study,
     unprompted). **Frozen reference only:** boot composes from each owner's `Register(list)`; `EventListV1.Differences(composed,
     reference, builtBlocks)` is the parity guard (a gap, another owner, other events, a feature of a built block nobody registered).
   - The line is the Lab's `FB_EVENT_FIELDS`: `v id session t ev feature what ms n aud look len lang adapt cond variant study app build`.
     **`app` = the version only, `build` its own number, `adapt` ("on" | "off") and `cond` own fields of every event** (the coordinator's
     decision, 2026-12-02); a remote copy outside study mode drops `aud look len lang adapt cond`. Compared line by line with the Lab's
     `studyLine(fbEvent(...))` (11 events, byte for byte).
   - `MetricsEventRule.Clean` and its six `Kinds` are **retired** (L2e dropped `FB_EVENT_KINDS`): `CleanDeclared` is the one cleaner.
   - `StudyEventRule`: what each event carries. At the Yes, **`app consent` first** (what = "yes · adult" | "yes · guardian + assent"),
     **then `session start`** (what = "audience/depth/style/language"); `profile change` (what = "field=value (where from)", none for a
     change the study or an experiment makes); `card close` n = `BlocksReached`; `frame perf` ms = `FrameP95`; `search use` text once it
     rests (`SearchTextDue`), filter **one per chip toggle** (decided); `unprompted <outcome>` (`UnpromptedEv`); `session end` only by
     New visitor (`MayEnd`, `EndMs`): **a kill or quit continues the session** (decided; the Lab's pagehide line is not ported).
   - Slices: the **`study` slice (Keep)** after packs (the session files; erased by id with M13); **`SaveSlices.V1` is the frozen
     reference** (owners register; `SaveSlices.Differences` is the parity guard: ids, owners, Forget; the keys are each owner's own);
     `ForgetPlan.EndSessionFirst` + `EndWhy` = "new visitor": New visitor ends the session before it clears (the Lab's order, compared).
   - `ConsentWho` (None, Adult, GuardianAssent; stored "adult" | "guardian + assent" | "").
2. **Kit gaps:** 6 `ProfilesDefinition.default_length` = `"normal"`, and with it `ShownRule.DepthLevels` (a "normal" Depth was unknown
   there: it told everything) and the one Lab mapping `ProfileValues.FromLab("classic") = "normal"`; 7 `FeedbackSettings.ages` (study 18,
   metrics 13); 10 the kit's `EffectKinds.cs` is a **mirror of Unity's** (newer: "2.7", `global.on-tap`) under a NEVER COPY header, and
   `build_and_run.sh` fails if it differs (the other kits compile this kit's `Runtime/`, so it stays); 11 §7.3's asmref line fixed.
3. **The one manager of everything unprompted** (`Rules/Unprompted/UnpromptedRule.cs`: its records, `UnpromptedRegistry`,
   `UnpromptedRule`): the class order safety > notice > answer > ask > offer > remark > tip; system notices never wait (the dock by class
   and priority, a mark holds nothing); one slot for the rest (notices, the visitor's answer, one at a time, busy, once a visit, then the
   offer pace); `After` (the outcomes, the pace told, the study's event), `Notice`, `Showing` (drawn, or 8 s without a view), `Slot`,
   `Free`, `Holds` (guidance's gate line), `Busy`, `PaceNow` (a Solemn end of 0 is none, as the Lab's falsy 0), `ForVisit`, `Forgotten`,
   and the Editor's row. **The pace moved from `suggest-plan.js`:** the end of `UnpromptedRule.cs` holds the Guide kit's
   `OfferPaceRule.cs` + `OfferPaceRecords.cs`, unchanged (Services-owned; the Guide kit's copy retires: the Architect points its README §1 here).
   Compared with the Lab: its 36 records, `unpromptedMay` for each over 7 slots x 5 pace states (1260 answers), `unpromptedNext`, the
   dock, the burst, `unpromptedAfter` / `unpromptedNotice` through 11 calls; test15q's pure kernels by name.
4. **Consent with a child's path** (`ConsentFlowRule` in `Rules/Consent/ConsentRule.cs`): `AloneAge(studyOn, ages)` (study's, else the
   metrics', none 18); `Tap(step, tap)`: adult Yes; A child → the guardian's consent → the child's assent = a yes "guardian + assent";
   a no at any step is a no (nothing written, no session); the steps' lines and words (keys). Compared with the Lab's `fbConsent` on 7
   tap sequences. `SessionLineRule.MayWrite(answer, who)` (from M2a6): a yes with no who writes nothing; `MayWrite(answer)` stays for
   M2a1's dev panel.
5. **Packs and the phone's states:** `PackState.Paused` (the network cut it: it goes on from `PacksSlice.got`, never from 0) and `Storage`
   (not enough space for what is left; Try again), `Ask(s, mayLoad, got, freeBytes, fullBytes)`, `NetChanged` (pauses; asks again with
   the space checked), `Progress`, `Percent`, `NeedBytes`, `ButtonWord`: compared with the Lab's `packLoad` and its `net.changed` joiner
   over 72 cases. `PowerSaveRule` (Low while saving, said once, 6 s) and `AudioInterruptionRule` (a call pauses a playing tour, ducks the
   music, pauses the Mini player; after it one tap goes on, nothing by itself) in `Rules/Device/DeviceTierRule.cs`. The voice's offline
   and slow forms are §9's (the fixture).

### 8.2 · Counts and checks
- **146 tests in 24 fixtures, all passing** (17-26 s). New: `ServicesUnpromptedTests` 7, `ServicesDeviceStateTests` 3; grown:
  `ServicesStudyTests` 4 → 7, `ServicesSaveSliceTests` 4 → 5, `ServicesConsentTests` 7 → 10, `ServicesPackMediaSourceTests` 4 → 5.
- **Rule types 42** (+ `StudyEventRule`, `UnpromptedRegistry`, `UnpromptedRule`, `OfferPaceRule` (moved), `ConsentFlowRule`,
  `PowerSaveRule`, `AudioInterruptionRule`; `EffectKinds` is Unity's). **No new file:** the other kits (_6.9, _6.10) pass this kit's
  `Runtime/` on one command line at Windows' limit (one more file broke them), so K3's types live in their family's file.
- **Mutations** (`mutate.py` now holds 300: C7 retired with `Clean`; PV1, PK2, PK3 retargeted; 76 new: EL5-14, PV4, SE1-9, SS10-14,
  SL5, WH1, CF1-7, G6, G6b, G6c, G7, UN1-26, PK7-12, DS1-6), run 2026-12-02 under the heavy lock (81, 21 min) then UN25 and WH1 alone:
  **all 76 new, the 3 retargeted and EK1-3 (now on the EffectKinds mirror) turn at least one test red**. UN25 was silent at first and
  met a sharper assertion (a client in the slot: not free). Every new test is red under at least one, but `TheVoice_*` (a data check
  of the Lab's fixture: no rule to mutate). Parts 1-5's other mutations were not re-run: their target code is unchanged; their
  tests changed only by added assertions and the depth id "normal".

### 8.3 · Where the new pieces go
| Kit path | `Assets/Framework/...` | Block |
|---|---|---|
| `Rules/Study/MetricEventList.cs` (+ `StudyEventRule`), `Rules/Consent/MetricsEventRule.cs`, `Rules/Saves/SaveSliceRegistry.cs`, `Rules/Study/SessionLineRule.cs` | `Services/Runtime/Rules/` (same folders) | M2a1 (updated: re-copy) |
| `Rules/Unprompted/UnpromptedRule.cs` (its records, the registry, the rule, and at its end the one offer pace: `OfferPaceRule`, `OfferPaceState`, `OfferKind`, `OfferOutcome`, `PaceAnswer`) | `Services/Runtime/Rules/Unprompted/` (the builder may split it into files there; Unity has no command-line limit) | M2a6 |
| `Rules/Consent/ConsentRule.cs` (+ `ConsentWho`, `ConsentFlowRule`), `Runtime/Data/FeedbackSettings.cs` (+ `ages`) | as §1 | M2a6 (`ConsentWho` with M2a1's `consent.who`) |
| `Rules/Packs/PackRule.cs`, `Records/DeviceStateRecords.cs` (`PacksSlice.got`) | as §7.3 | M2a4 |
| `Rules/Device/DeviceTierRule.cs` (+ `PowerSaveRule`, `AudioInterruptionRule`) | `Services/Runtime/Rules/Device/` | M2a4 (tier) / M2a6 (saver, call) |
| `Rules/Profile/ShownRule.cs`, `Rules/Scope/ProfileValues.cs`, `Runtime/Data/ProfilesDefinition.cs` (gap 6) | as §1 | M2a2 |
| `Tests/EditMode/` (+ 2 fixtures, 3 Lab fixtures) | `Services/Tests/EditMode/` | with their rules |

### 8.4 · What the builders still write
- **M2a1 (changed by K3: re-copy the five study files and their three test files):** `StudySession` writes `app consent` then
  `session start` with `StudyEventRule.StartWhat(aud, depth, style, lang)` (the old `EventListV1.StartWhat(adapt)` is gone: the switch is
  each event's `adapt` = `StudyEventRule.Adapt(on)`); `MetricsVisit.App` = `Application.version`, `.Build` = the build number,
  `.Adapt`, `.Cond` ("" until M2b); the composed lists checked by `EventListV1.Differences(AppMetricEvents.Build(), null, built)` and
  `SaveSlices.Differences(AppSaveSlices.Build(), null, built)` (both empty); `VisitorReset.NewVisitor` follows `ForgetPlan` (end, then
  clear; `packs` and `study` kept); no `session end` at quit; the dev panel's Yes stores `who` = "adult".
- **M2a6:** `AppUnprompted.Build` from each owner's `Register(UnpromptedRegistry)` (the 36 records' owners: `LabUnpromptedFixture`);
  the slot host (AppShell) keeping one `UnpromptedState`, asking `May` / `Next` with `Slot(...)` and `PaceNow(...)`, telling `After` and
  `Notice`, logging `unprompted <ev>`; the dock (SystemNoticeDock) ordered by `Dock`; `GuidanceScheduler` asks `May("guidance.tip")`
  first (finding F2); ConsentView over `ConsentFlowRule` (its words: 1.7's rows); `PackRule.OfferDue` then `May("pack.offer")`; the
  PowerManager plugin and the audio focus hooks feeding `PowerSaveRule` / `AudioInterruptionRule`; the dev panel's simulated states.
- **M2a4:** the download over Addressables' progress (`Progress`, `PacksSlice.got`), the free space (Android's `StatFs`), Try again.

### 8.5 · Findings in the Lab (recommendation each)
- **F1 Battery saver: three answers.** The code sets the tier to "low" (a string where `LAB.deviceTier` is 0-2 elsewhere); its header
  says "one step down, every effect's Calm form"; the index row says "the loops in view step down as under the frame guard". The kit
  ports the code (Low). **Recommended:** one tier step down plus the Calm floor (header and index agree on a step), in the Lab's next round.
- **F2 Guidance's tips ignore the manager.** `guidance.tip` is registered and its status line reads `unpromptedHolds`, but the
  scheduler never asks `unpromptedMayNow`: a tip can show over a system notice. **Recommended:** the scheduler asks first (Unity: M2a6).
- **F3 The pack offer's answers are not told:** Download / Not now never call `unpromptedAfter("pack.offer", "taken" | "notnow")`, so the
  study has no `unprompted taken` for it. **Recommended:** tell both.
- **F4 The Lab writes `session end` at pagehide** ("the app left"), against the decision (only New visitor). **Recommended:** drop it.
- **F5 The privacy sheet's On re-consents as "adult"** (`fbConsent("yes")`), even after a child's yes. **Recommended:** On re-runs the
  child's steps when the last yes was "guardian + assent".
- **F6 Two fields for once:** `pace: "once"` and `once: true` (power.saver has the first without the second). **Recommended:** one field
  (pace once means once a visit).
- **F7 A call's line only for the tour:** a Mini player paused by a call gets no "Tap to go on", and a second call during the pause loses
  the line. **Recommended:** the line when anything was paused; the tap resumes what the call paused.
- **F8 The brief vs the Lab on the Yes order:** the Lab writes `app consent` before `session start` (test15q); the M2a1 brief said the
  reverse. The kit follows the Lab.

### 8.6 · Not ported (and why)
- The views and the Lab's tools: the consent panel's drawing, the dock's DOM, `unpromptedBurst` (the console's button), the Preview
  strip's researcher tools (Mark, Lock, the condition's cycle, Adaptive Off's held profile `studyHeld`: M2a2 / M2b), `studyExport` (Unity's
  share sheet), the 10-step download stand-in, the Editor's demos.
- The later blocks' emitters: `tour` (M5a), `time change`'s 800 ms rest (M4), `ar state` (M3): declared in the reference, theirs to port.
- `WORDS_SPLIT_REPORT.md` is not refreshed (L2e added 36 words: 1754 → 1790; re-run `split_words.sh` at M2a3's start).

## 9 · K4: part 4, the app shell (2026-12-03)

Name: **K4 · kit de Serviços M2 — parte 4, AppShell: router, registos de ecrãs, os quatro formatos.** Ported from the **committed** Lab
(first 62beb22, then re-exported on 4b2562d once round L2f landed: the same answers; L2f's `--ts-fmt-type` added). Every rule is compared
with the Lab's own answers, exported by `_compile_check/export_lab_appshell.js` into `LabAppShellFixture` (the Lab's code run in a vm:
`formatOf`, `formatClasses`, `DEVICES`, every `screenDef` / `overlayDef` / `sectionDef` / `actionDef`, `sectionsOf`, `router.js`, `mainOn`,
`gdLaunch` … `gdPagesDone`, `startShow` / `startGo`, `chooseQs` / `chooseRun` / `chooseDone`, the consent's gate).

### 9.1 · What it holds, by item
1. **The four formats** (`Runtime/Ui/Format/ScreenFormatRule.cs`, Services.Ui): `ScreenFormatRule.IdOf` / `Of` (a shortest side ≥ 600 dp
   is a tablet; wider than tall is landscape; a square is portrait), `Classes` (`ts-fmt-<id>`, `ts-fmt-land`, `ts-fmt-wide`, the Lab's
   order), `AllClasses` (what the host removes first), `Token`, `ToDp` (**the rule is in dp**: a 1080 × 2400 px phone is a tablet in pixels),
   `Now` (pixels, dpi and `SafeAreaHelper`'s insets → the format, its classes, the screen and the insets in dp), `FormatLength` (`560px`,
   `33.333%`), `SideSheet`, `WallShareWithCard` (_6.0 M2b's 55 % gate in both landscapes: 57 % phone, 63 % tablet), `TypeScale` /
   `TypeSize` (L2f's `--ts-fmt-type`: USS has no `calc()`, so the sheet writes each format's size), `Problems`; the records `ScreenFormat`,
   `FormatToken`, `FormatRuleSettings`, `SafeInsets`; `ScreenFormats.Defaults()` (the Lab's four, the ThemeAsset's reset).
2. **The router and the launch:**
   - `RouterRule` (`Runtime/AppShell/Router/RouterRule.cs`): `RouterState` (view, the sheet's stop, history, overlays), `Go` (a screen in
     the history is returned to; reset; the stop in the same change), `SheetTo` (without the camera, closing the card goes back where it
     came from, Explore when nowhere), `SetOverlay` / `CloseAll` (stack in the order opened, one key once, closed from the top), `Top`,
     `Back` (top overlay → the open sheet → the screen before → null), `RouterChange` (the Lab's `screenChanged` line), `CardStop` (Full
     without the camera), `Home`, `SettingsHost`, `ChromeShows` (the Lab's `mainOn`); `ActionBarRule` (≥ 2 buttons, cap 5, the ✦ slot).
   - `AppFlowRule` (**changed by L3g: Start has no button, Choose is two pages, Azu's welcome and the camera's panel: §10**; `Runtime/AppShell/Onboarding/AppFlowRule.cs`): the launch (first run vs returning: the memory's pages and Remember
     across visits; Start's button or its hold; the phone's camera permission), Start's hand-over (the home, a new history; **the
     consent's page first** when due; then the pages), `PagesRun` (Hello, Choose's entries, the camera while not allowed, its request
     alone when its page is Off), `Next` / `Skip` / `Pick` (Choose answering Who's exploring; Skip's default; the camera still asked),
     the camera's steps (`CamAsk`, `CamAnswer`, `CamSettings`, `CamSwitch`, `CamBack`, `CamRetry`, `CamExplore`: refused → Explore without
     the camera), `Again` (See the welcome again), `PagesEnd` / the memory (visit, Show me how it works, Skip). **Nothing of the screen
     resumes at a relaunch** (Start → the home; the router's state is never saved).
3. **The registries** (`Runtime/Ui/Screens/`, Services.Ui; `Runtime/Records/SectionItem.cs`, Services):
   - `ScreenRegistry`, `OverlayRegistry` (+ `HidesChrome`: Ask, Settings, Contents), one `KeyedRegistry<T>` idiom (order kept, a doubled
     or empty key an error naming both), `IScreenRouter` (the router port lower domains call);
   - `SectionRegistry` (hosts `onboarding`, `settings`, `explore`) + `SectionDef` (name, line, own switch, fixed reason, node, offers,
     owner) + `SectionRule.Shown` (the Lab's `sectionsOf`) and `Problems`; `SectionItem` (a Services record beside `ItemRef`);
   - `OnboardingQuestions` (Choose's four: Pick a look, How long, Interests, Who's exploring; each one's Where to ask; its options from
     `ScopeDimensions` and the wall's interests), `ChooseRule` (`Questions`, `Run`: one page or one a page), `ExploreSections` (the
     audiences' orders: Fun's games before the tours);
   - the foot control slot: `FootControlRegistry` (time: WallTime, city: Geo, loupe: Find) + `FootControlSlot` (one on screen, the newest
     wins; off the wall's home it leaves unless a scene holds it);
   - the action bar's and the quick icons' lists are Services.Ui's existing `ItemListRule` over `ActionRegistry` (the Lab's bar compared
     through it: `ActionBarRule` adds only its own rules).
4. **Data** (`Runtime/Data/AppShellSettings.cs`): `StartScreenSettings`, `OnboardingSettings`, `SettingsScreenSettings`, `SectionCell`,
   `ExploreScreenSettings`, `MainScreenSettings` (the Lab's `D.app.start`, `onboarding`, `settings`, `explore`, `main.buttons`).

### 9.2 · Counts and checks
- **160 tests in 28 fixtures, all passing** (17-26 s; 0 errors, 0 warnings). New: `AppShellFormatTests` 4, `AppShellRegistryTests` 6,
  `AppShellRouterTests` 2, `AppShellFlowTests` 2 (+ `LabShell`, the Lab's shell registered the Unity way, and `LabAppShellFixture`).
- **Compared with the Lab:** 22 sizes (formats + classes), the 4 devices' safe insets, the 4 formats' tokens, 17 screens, 7 overlays,
  17 sections, 23 actions; Choose over **1296** where-to-ask cases (questions, run one a page, run one page), Settings 24, Explore 64,
  the chrome 448; **11 router scripts** and **22 first-pages scripts**, every step's whole state byte for byte.
- **Rule types: 55** (+ 13: `ScreenFormatRule`, `ScreenRegistry`, `OverlayRegistry`, `SectionRegistry`, `SectionRule`,
  `FootControlRegistry`, `FootControlSlot`, `RouterRule`, `ActionBarRule`, `OnboardingQuestions`, `ChooseRule`, `ExploreSections`,
  `AppFlowRule`). Files: 5 Runtime (+ 1 Services record, + 1 Data).
- **Mutations:** **67 new** (SF1-13 the formats, SG1-10 the registries and sections, FS1-6 the foot slot, RT1-14 the router and the
  bar, AF1-24 the launch and the first pages; `mutate.py` now holds 367), run 2026-12-03 under the heavy lock in three batches of 8-9
  minutes: **all 67 turn at least one test red, and every one of the 14 new tests is red under at least one**. SG6 first broke the
  compile (rewritten as a no-op), AF22 (a returning visitor asked again) was silent and met a sharper assertion (`Relaunch_*`: the
  answer kept), then red on its own run. The Lab twins among them: SG5 (the Lab's sectionsOf dropping a fixed area), RT4 (closing the
  card without the camera staying on the wall), AF1 (a first run never asking the camera), AF11 (Skip forgetting the camera: test9l
  gd8_skip), AF13 (refused going to the wall: gd8_camera's "never the wall without it"). Parts 1-5 and K3 untouched (not re-run).
- **Chores:** `_6.9` and `_6.10` compile through a response file (`csc_rsp`); `_6.10` also compiles `_6.13`'s `Runtime/` (the Wall kit's
  On tap needs the actions), lost its `OfferPaceRule.cs` / `OfferPaceRecords.cs` (README §1 points here) and its pace mutations now
  change this kit's copy; its one red test (`length: "classic"`, K3's depth id) reads `"normal"`. `_6.9` 97 / 97, `_6.10` 60 / 60.

### 9.3 · Where each new file goes
| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Ui/Format/ScreenFormatRule.cs` | `Services/Runtime/Ui/Theme/Rules/` (beside `ThemeCellRule`; the formats join `ThemeAsset`) | `TileStories.Services.Ui` (L2) |
| `Runtime/Ui/Screens/ScreenRegistries.cs`, `FootControlSlot.cs` | `Services/Runtime/Ui/Screens/` (new, beside `Actions/`) | `TileStories.Services.Ui` |
| `Runtime/Records/SectionItem.cs` | `Services/Runtime/Records/` (beside `ItemRef.cs`) | `TileStories.Services` (L1) |
| `Runtime/AppShell/Router/RouterRule.cs` | `AppShell/Runtime/Router/` | `TileStories.AppShell` (L15) |
| `Runtime/AppShell/Onboarding/AppFlowRule.cs` | `AppShell/Runtime/Onboarding/` | `TileStories.AppShell` |
| `Runtime/Data/AppShellSettings.cs` | `AppShell/Runtime/Data/` + a new `AppShell.Runtime.Data.asmref` | `TileStories.Data` (L3) |
| `Tests/EditMode/AppShell*Tests.cs`, `LabShell.cs`, `LabAppShellFixture.cs` | `AppShell/Tests/EditMode/` (its asmref exists) | `TileStories.Editor.Tests` |

- **Why not all under `AppShell/Runtime/`:** _6.0 §2 puts the Screen / Overlay / Section registries, the router port and the foot control
  slot in Services.Ui (L2): Card (L8), Geo (L6), WallTime (L5) and Find (L7) register into them and cannot see AppShell (L15). The
  router's state machine and the launch are AppShell's.
- **Asmdefs:** nothing new. Services.Ui uses `System`, `Linq`, `Globalization`; AppShell already references Services.Ui and Data; Data
  holds `SectionItem` / `ItemRef` lists through its `TileStories.Services` reference.
- **Namespaces:** Services.Ui's files `TileStories.Services` (the assembly's root, as `ActionRegistry`), AppShell's `TileStories.AppShell`,
  the Data records `TileStories.Data`.
- **What exists today** (grep of `Assets/Framework/AppShell` and `Services/Runtime/Ui`, 2026-12-03): `AppBoot` (haptics, `AppActions.Boot`,
  the store, the study, the profile host), `AppActions` (the one `ActionRegistry`: Card's actions), `AppShellRegistrations` (app/profiles.json),
  `AppDocumentFamilies`, `AppSaveSlices`, `AppStudy`, `AppMetricEvents`, `AppProfileHost`, `AppDesignHost`, `StaticState`; Services.Ui's
  `ActionRegistry`, `ItemListRule`, `SafeAreaHelper`, `ThemeController` (the root's `ts-theme-* ts-mode-* ts-text-*` classes: it gains
  the format's), the components. **None of the kit's new type names exists** (no router, no screen / overlay / section registry, no foot
  slot, no format rule): the kit replaces nothing, it adds; `UI/Screen/Onboarding/` (an empty scaffold) gives way to the views below.

### 9.4 · What the M2b builder still writes
- **Boot:** `AppScreens.Build()` beside `AppActions` (each domain's `Register(ScreenRegistry, OverlayRegistry, SectionRegistry,
  FootControlRegistry)`: the owners in `LabShell.Owners` and PORT_MAP §23.3), reset by `StaticState`; a guard that each registry's
  `Problems()` is empty.
- **The router host:** one `AppRouter : IScreenRouter` keeping a `RouterState`, calling `RouterRule`, raising each `RouterChange` (the
  metrics' screen events; `FootControlSlot.ScreenChanged`); a UIDocument per screen and a panel stack for the overlays; Android's back →
  `Back`.
- **The launch host:** `AppFlowRule.Launch(state, config, later, phone: <the OS permission>)` at the first scene; Start's hold on a timer
  (`StartTimer`, `Hold`); the consent page (`ConsentView` over K3's `ConsentFlowRule`, then `ConsentAnswered`); the pages' views (Hello,
  Choose: one UXML per question or one ScrollView; the camera: `Permission.RequestUserPermission(Permission.Camera)` →
  `CamAnswer`; refused → `CamSettings` opens the app's settings intent, `CamBack` on resume); `PagesMemory` saved in GuidanceMemory.
- **The formats:** on the root's `GeometryChangedEvent`, `ScreenFormatRule.Now(Screen.width, Screen.height, Screen.dpi,
  SafeAreaHelper.ComputePadding(...), theme.formats)`; `ThemeController` swaps `AllClasses` for `Classes`; the generated sheet writes
  each format's tokens and `TypeSize`s (USS has no media query and no `calc()`); one USS per view keyed on the format classes.
- **The views:** Start, the first pages, Choose, Explore, You, Settings (its areas over `SectionRule.Shown`), the main screen's chrome
  (`ChromeShows`; the bar over `ItemListRule` + `ActionBarRule`; the foot slot's host), each view's own USS per format.

### 9.5 · Findings in the Lab (recommendation each)
- **F9 The brief vs the Lab on the consent's place:** the Lab shows the consent right after Start, over Hello (`start.done` →
  `fbConsentShow` before the pages; L2f: its own calm page), not after Hello. The kit follows the Lab: Start → consent → Hello → Choose
  → the camera → the wall.
- **F10 A relaunch after a kill mid-pages:** the Lab marks the pages seen "at an earlier launch" (a stand-in for a visitor the Lab opened
  mid-visit), so they never run again. **Recommended:** run them until done (the memory is written only at the end). The kit does.
- **F11 The loupe outside "one control on screen":** the loupe closes the time control but not Today's city bar, and neither the time
  control nor the city bar closes the loupe. **Recommended:** one control for all three, the newest wins (the kit's slot).
- **F12 A fixed section can be dropped:** `sectionsOf` drops an Off item even for Look and reading or Sound and motion (accessibility);
  only the Editor stops it. **Recommended:** the phone keeps a fixed section (Off or missing) and the Editor warns (the kit does).
- **F13 The action bar ignores an action's offers** (`mainBarItems`), unlike the quick icons: the language button would show on a
  one-language wall. **Recommended:** `ItemListRule`'s (offers respected), as Unity already does.
- **F14 The ✦'s slot class on a one-button bar:** `mainBarHasGuide` checks only "menu" while the bar draws under two buttons.
  **Recommended:** the ✦ stands in the bar only when it shows (`ActionBarRule.GuideInBar`).
- **F15 Undecided: the camera refused, then a later launch:** Explore is home and nothing offers the camera again (Android may ask again
  unless "don't ask again"). **Recommended:** a "Turn on the camera" row at Explore's head (re-asks, else opens the app's settings), in L3c.
- **F16 Start Off sends a later launch to the wall even with the camera refused** (`goScreen("main")`, the history kept).
  **Recommended:** the home and a new history, as Start's hand-over (the kit does; the Lab's scripts agree on every case they cover).
- **F17 The Lab writes `CameraPermission` "ask" at every first run** (a new install). Unity reads the phone's (`Launch(..., phone)`).

### 9.6 · Not ported (and why)
- The views and their painting (`startHtml`, `chooseHtml`, `exploreScreen`, `settingsPanel`, `mainChrome`, `gdPagePaint`), the Lab's
  frame (`deviceFrame`, the preview bar's device and camera buttons), `viewAs` (a drawing trick), `doAction` (Unity's `ActionRegistry.Run`).
- `gdPagesPreview` (the Editor's demo of one page: the Editor's, M2b's dev panel), the Lab's "earlier" pages stand-in (F10), the
  guidance's walk after Show me how it works (`gdPagesHow`: Guide, M5b; the flow raises `how`).
- The actions' own `run` (each owner's, already the `ActionRegistry` idiom); the time control's return after a card (`tcBack`: WallTime, M4).

### 9.7 · Waiting for re-sync
- L2f landed (4b2562d) while K4 ran: re-exported, the same answers. Its layout changes (`formats.css`, `start.css`, `feedback.css`, the
  consent as a page) are views: the builder reads them in the Lab. `WORDS_SPLIT_REPORT.md` waits for M2a3 (§8.6).
- L3c (planned: the next Lab round) may decide F15; re-run `export_lab_appshell.js` on its commit.

## 10 · K5: round L3g, the entry rethought (2026-12-03)

Name: **K5 · kit de Serviços M2 — o novo arranque (L3g): Start sem botão, Choose em duas páginas, a boas-vindas do Azu, a câmara em painel, o consentimento em duas listas.** Ported from the **committed** Lab (HEAD `b1fd38e`, whose `src/` is `baa97f6`, taken with `git archive` into a scratch folder). `_compile_check/export_lab_appshell.js` re-exports `LabAppShellFixture` from the Lab's own code run in a vm (now also `arNow`, `wlEntry`, `wlDoorsShow`, `fbConsentDraw`'s keys, the theme's four `--ts-positive` pairs, the words' keys).

### 10.1 · What changed, by item (the L3g worker's list checked against the Lab code; the code wins)
1. **No Start button** (`AppFlowRule.Launch`, `Hold`, new `Ready`, `StartGo`): Start holds `StartScreenSettings.hold` (default **1.2**) and until the launch is ready; `Hold` and `Ready` each try the hand-over, which runs when both are done and Start still shows (`StartGo`: the home, the consent's page when due, the pages). `AppFlowState` gains `StartHeld`, `StartReady`; a later launch and a first run hand over the same way.
2. **The pages start under the consent** (`FirstPagesRun.Wait`): `PagesStart` sets it while `ConsentShowing` (never in an Editor preview); `ConsentAnswered` releases it.
3. **Order and Choose** (`AppFlowConfig.Pages` default `pg_choose, pg_hello, pg_camera, pg_wall`; `ChooseRule.Run`): layout **"two"** (the default) gives `pg_choose:@look` and `pg_choose:@visit` (one page left is the plain `pg_choose`); `OnboardingQuestions` gains **Mode, Text, Lang** (look: Pick a look, Light or dark, Text size; visit: Who's exploring, Language (offered with two or more languages: `OnboardingFacts.Languages`), How long, Interests), each with its page (`SectionDef.Page`, `PageOf`, `ChooseRule.OnPage`); `askAudience` default **"start"**; the quick icons lose the language.
4. **Skip** (`AppFlowRule.Skip`): on a Choose page it keeps the defaults (an unanswered Who's exploring is the default audience) and jumps to the first page that is not Choose's, never past Azu's welcome; only when nothing but Choose's pages remain, or off a Choose page, the old rule stays (the camera's own request, else the end).
5. **`Entry`** (`AppFlowRule.Entry(guided | own)`, `FirstPagesRun.Entry`, `PagesMemory.Entry` / `EntryUsed`): `TakeEntry` reads it once for this visit; `WelcomeDoor(entry, hasRoute)` is the wall's welcome (guided with a route: the tour door; own: the look-around door; else the usual doors). Show me how it works is gone from Hello; the `how` step stays in the rule because the Lab's Editor can still author a Next-and-How button (its own script).
6. **The camera:** new `CamLater` (`AppFlowState.CamLater`), `CamOffGo` (the photo, or Explore by `MainScreenSettings.noCam`; replaces `CamExplore`), `CamAgain` (the wall's mark and Explore's row); `CamRetry` stays (off the panel, the Lab still answers it). `CameraOn` = hardware and not (camera not on and noCam = Explore) (`CameraNotOn` = refused or Continue without camera); new `ArOn` = `CameraOn` and allowed; `CamAnswer(allowed)` adds the host event `ar.start` (the session starts at Allow). **`ArSessionRule` and the wall's welcome are the Wall kit's (`_6.9`): not touched here** (§10.4).
7. **`RouterRule.Home`** is unchanged in code (it takes `CameraOn`): the flat wall while the camera is not on, Explore only with noCam = Explore (its comment says so); tested through the chrome (7 camera states) and the flow scripts.
8. **The consent** (`ConsentFlowRule.Page`: `ConsentPage` with the lead lines, `Collect` and `Never` as `ConsentList`, the promise, the AI line; `Lines` flat): the adult and the guardian steps show both lists, the assent none; **`PositiveRole.Of(style, mode)`** (the four looks' `--ts-positive` and `--ts-on-positive`, 4.5:1 checked). ButtonView kind `positive` and the same-size Yes and No are the view's (PORT_MAP §23.8).
9. **Words:** `LabAppShellFixture.EntryWordKeys` holds the Lab's entry keys; the consent's keys exist and the retired ones (`start_go`, `gd_pg_how`, `gd_pg_retry`, `gd_pg_explore`, `fb_consent_l1-l4`) are gone (`ServicesConsentTests.EntryWords_*`). `LabWordsFixture` (the importer's 12-row sample) is **not** re-exported: the Lab's sample rows moved on and its exporter fails on the saver's tier (see 10.4).

### 10.2 · Counts and checks
- **164 tests in 28 fixtures, all passing outside Unity** (160 before; 12-13 s for the compile and the run; 0 errors, 0 warnings). New: `AppShellFlowTests.WallWelcome_*`, `ServicesConsentTests.ConsentPage_*`, `EntryWords_*`, `PositiveRole_*`; grown: the flow test 22 → 38 Lab scripts, Choose 1296 → **3240** Lab cases (3 layouts each), the chrome 448 → **1568** (the camera in 7 states), the sections' pages.
- **Rule types 56** (+ `PositiveRole`; records `ConsentPage`, `ConsentList`).
- **Mutations:** AF25-49 (new), AF1-24 retargeted where the code moved, CH1-7 (the two pages), SG11, RT15, DD1-5 (the defaults), CF7-11 (the consent page), PO1-4 (the positive role), SF14-16 (L3e's type scale): run 2026-12-03 under the heavy lock in three batches of 5-6 minutes (73 mutations): **all 73 turn at least one test red**. AF12 (Skip's audience on the old path) was silent until a preview script was added (an Editor demo's Skip sets it, nothing else does); the flow test is red under 53 of them, Choose's 3240 cases under 11, the chrome under 4, the consent page under 5, the positive role under 4. `mutate.py` now holds 415. Not mutation-tested: `EntryWords_*` (a data check of the Lab's words table: no rule behind it).
- **Kit gaps closed on the way** (the kit was behind Unity and the Lab): the EffectKinds mirror and `MotionRule` follow Unity's `idle` (20 effect kinds, 16 motion kinds: `ServicesEffectGateTests`, `ServicesMotionRuleTests`); `ScreenFormats.Defaults` follows the Lab's L3e (`--ts-fmt-title`, `--ts-fmt-body`, tablet type 1.17, the landscape toast width, the tablet's On tap panel; `ScreenFormatRule.TitleScale`, `BodyScale`).

### 10.3 · Findings in the Lab (recommendation each)
- **F18 Allowed in the phone's Settings never starts the session:** `gdCamBack` goes on but does not call `arStartSession` (only `gdCamAnswer` does). The kit mirrors it (`CamBack` raises no `ar.start`). **Recommended:** the Lab calls it there too; Unity: start the session whenever the permission turns Allowed.
- **F19 Continue without camera with Without the camera = Explore:** the pages end on the wall view with the camera not on (no chrome), because `gdCamLater` does not go to Explore as `gdCamOffGo` does. **Recommended:** `CamLater` ends on `Home(CameraOn)`.
- **F20 The camera's panel again overwrites the pages' memory:** `gdPagesDone` writes a new `pages` record, so the welcome's answer and Skip are lost if the panel ends before the wall's welcome took it. Harmless once taken. **Recommended:** keep the earlier answer.
- **F21 "Continue without camera" is forgotten at a relaunch** (it is session state; the phone's permission stays Ask): with noCam = Explore a later launch opens the wall with the nocam mark, not Explore. **Recommended:** save `CamLater` in the visitor's memory, or treat Ask after the pages as not on.

### 10.4 · Not done, and why
- `LabWordsFixture` and the other `export_lab_services.js` fixtures: not re-exported (the brief names `LabAppShellFixture`); that exporter now fails at the saver's tier (`device-state.js` no longer has `LAB.deviceTier="..."`: a Lab change after L2e) and its sample rows changed. The words importer's own re-sync belongs to its round.
- `ArSessionRule` (NoCam: the flat wall and its mark, `AR_RULES.start_ms` 1.8 s of "finding"), the wall's welcome wait (`wlReady`): `_6.9`, outside this kit.

## Decided by the Architect (2026-11-30, the developer away; to confirm)
The kit's six questions, each taken as recommended:
1. **`ScopeCell` (Services) is the one cell type.** It replaces the WallTime kit's `LangCell`, and the JSON is identical. M1 adds `ScopeCell` from this kit instead of `LangCell`.
2. **A field declares what it varies by with a `[Scoped(kind)]` attribute** in Services on each Data field. The Editor reads it once into `ScopeDeclarations`.
3. **One consent covers metrics and crash reports.** A development build on the developer's device always reports. The consent wording names crash reports.
4. **`MediaRecord` and its rules go in Services,** held by `media/<home>.json` in Data. This is the next kit.
5. **The phone's font scale maps to the nearest text step.** It is checked at Thursday's device session.
6. **`WallLanguages` goes under a new key `langs` in wall.json version 3,** with an Editor migration. After that, `CardLanguageRule` retires (M2).

## Decided by the Architect, part 2 (2026-11-30, to confirm)
Questions 7-12 are taken as recommended:
- **7.** A look's knobs are stored as a `{key, value}` list. Each kind declares its knobs once, and one generic Editor row serves every kind.
- **8.** Lab drafts carry a `lab_draft` flag. They play only when the `PlaysDrafts` switch is on, and only a development build sets it. A release build refuses them.
- **9.** A credit missing in one of the wall's languages is a Ready problem.
- **10.** The M1 data kit's media and effect schemas are regenerated from this kit's records: the `map` kind, In review, the tier "none", `depicts`, intensity as a word, and the 10 cues. M1's builder does it with the data split.
- **11.** Calm stills every Wall Life loop. M3's data drops the unreachable Calm values.
- **12.** In Unity, the prototype-only check follows a record's inputs all the way back.

The builder's own decisions are accepted:
- a record with no review state is a Draft;
- Hero and Before/After are uses, not roles;
- the role `oldmap` is added.

## The developer's answer on credits and licences (2026-12-01)
- A missing credit or licence never blocks a build, a test or play. This applies to every media problem that concerns rights, including the missing-language credit of decision 9, and to Lab drafts in development builds.
- These problems show as warnings in the Editor and the validator, each naming the record.
- One **Before publishing** review lists them all. The developer goes through it before the store release.
- `MediaReadyRule`'s rights problems carry the severity `warning`. Only a store release reads them as blocking, and only through that review.
