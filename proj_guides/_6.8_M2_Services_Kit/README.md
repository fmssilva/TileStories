# 6.8 · The Services kit for M2

The Lab's pure profile, scope, words, motion and consent rules (part 1), and its media records and effects (part 2), ported to C#, with
their records and their EditMode tests, ready for the M2 builder to place in `Assets/Framework/Services/` (and two Data folders) and
compile. Nothing here has touched the Unity project.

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

  In all: 22 rule types, 4 Services records, 4 Data files and **98 NUnit tests in 16 fixtures** (71 in part 1, 27 in part 2). The tests port 97 of the Lab's 122 Node checks on part 1's sources and 17 of 22 on part 2's, and the pure kernels of 12 browser checks.
- **What it is not:**
  - the runners: the ProfileService, LanguageService, MotionService, the metrics port, the EffectDirector (state and events), the theme's tokens;
  - the views: the scope bar, Settings, Who's exploring, the consent panel, the screens, the media players and the Reconstruction label;
  - the Editor rows and drawers (part 2's rows are cited in PORT_MAP §12);
  - the effects' looks as data (M3's wall-life.json), Authoring and Make media, and the offline rules (PORT_MAP §8 and §13 say why each waits).
- **The map from the Lab:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, and what it replaces in the Unity project (§7, §13).
- **Compiled and run:** all 98 tests pass outside Unity. Every mutation turns at least one test red, and every one of the 98 tests turns red under at least one of them (§5).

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

**Placed by M2.0:** `Rules/Scope/` (ScopeDimension, ScopeField, ProfileValues), `Rules/Motion/MotionRule.cs`, `Rules/Profile/TextStepRule.cs`, `Rules/Effects/EffectKinds.cs`, `ServicesMotionRuleTests` (ScopeCell and ConsentRule were already in). `ServicesProfileValuesTests` and `ServicesScopeDeclarationTests` come with `ProfileRule` in M2: their `LabScopeFixture` needs it.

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
- **Words:** `WordCellRule.For(cells, lang, audience, key)` for content words. The Editor's word box writes through `WordCellRule.Set`. Interface words move to Localization with its fallback chain off (PORT_MAP §7).
- **What shows:** `ShownRule.IsShown(tags, scopeOptions)` for blocks, rows, places and guidance; `StepShown` for a guide step. The Editor's tag widget writes through `ShownRule.Set`.
- **Motion:** `ResolvedProfile.Motion`. A view asks `MotionRule.Of(kind, motion, reducedTransition)` and never decides "reduced" itself.
- **Text size:** `ResolvedProfile.Options.Step`. The theme precomputes each `--ts-size-*` token with `TextStepRule.Size` per step.
- **Consent:** `ConsentRule.Due(settings.metrics, answer)` shows the consent after Start.
  - The metrics port sends only when `MaySend(Metrics, ...)` is true, through `MetricsEventRule.Clean` and `Pairs`.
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
`python _compile_check/mutate.py <kit folder> <scratch folder> [ids...]` (140 mutations, about 30 minutes, one compile at a time;
the ids, such as `ML1 EG3`, run only those).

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
