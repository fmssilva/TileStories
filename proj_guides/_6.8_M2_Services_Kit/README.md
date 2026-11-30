# 6.8 · The Services kit for M2

The Lab's pure profile, scope, words, motion and consent rules ported to C#, with their records and their EditMode tests, ready for the
M2 builder to place in `Assets/Framework/Services/` (and two Data folders) and compile. Nothing here has touched the Unity project.

- **What it holds:**
  - the scope bar's cells (`ProfileValues`: which cell a value is, what an empty cell shows, how a write fills);
  - the profile (`ProfileRule`: the visitor's options, the mode, the knobs, the text step) and what shows (`ShownRule`: importance against Depth, the audiences tag);
  - the words (`WordCellRule`), the language (`LanguageRule`), the grammar packs and number and list forms;
  - Reduce Motion and Calm (`MotionRule`);
  - consent gating for metrics and crash reports (`ConsentRule`) and the one event schema (`MetricsEventRule`).

  In all: 12 rule types, 3 Services records, 3 Data files and **71 NUnit tests in 8 fixtures**. The tests port 97 of the Lab's 122 Node checks on these sources and the pure kernels of 9 browser checks.
- **What it is not:**
  - the runners: the ProfileService, LanguageService, MotionService and the metrics port (state and events), the theme's tokens;
  - the views: the scope bar, Settings, Who's exploring, the consent panel, the screens;
  - the Editor rows and drawers;
  - media records, effects and the offline rules (PORT_MAP §8 says why each waits).
- **The map from the Lab:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, and what it replaces in the Unity project (§7).
- **Compiled and run:** all 71 tests pass outside Unity. 81 mutations each turn at least one test red, and every one of the 71 tests turns red under at least one of them (§5).

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Rules/<Feature>/*.cs` (Scope, Words, Profile, Motion, Consent) | `Services/Runtime/Rules/<Feature>/`, the same subfolders | `TileStories.Services` (L1) |
| `Runtime/Records/ScopeCell.cs`, `ShownTags.cs`, `VisitorProfile.cs` | `Services/Runtime/Records/` | `TileStories.Services` (L1): see "the one structural rule" below |
| `Runtime/Data/ProfilesDefinition.cs`, `WallLanguages.cs` | `Services/Runtime/Data/` + a new `Services.Runtime.Data.asmref` | `TileStories.Data` (L3) |
| `Runtime/Data/FeedbackSettings.cs` | `Feedback/Runtime/Data/` + a new `Feedback.Runtime.Data.asmref` (the Feedback domain is born with its Data folder only) | `TileStories.Data` (L3) |
| `Tests/EditMode/*.cs` (8 fixtures + `LabScopeFixture.cs`) | `Services/Tests/EditMode/` (its asmref already points at `TileStories.Editor.Tests`) | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity | — |
| `PORT_MAP.md`, `README.md` | stay in `proj_guides/_6.8_M2_Services_Kit/` | — |

Let Unity make every `.meta`. Namespaces:
- the rules, the Services records and the Services Data records: `TileStories.Services`;
- `FeedbackSettings`: `TileStories.Feedback`;
- the tests: `TileStories.Editor.Tests`.

A grep of `Assets/` on 2026-11-30 found none of the kit's type names in use.

**The one structural rule.** Services is L1 and Data is L3, so a Services rule cannot read a Data record. The kit keeps that arrow:
- **Services records:** a value type the scope's rules read and the Data documents hold. `ScopeCell` is in every family's cells, `ShownTags` is on blocks, steps and places, and `VisitorProfile` is saved on the device. These live in Services. Data names Services, which the level table and `DataInertTests` allow.
- **Data records:** the authored documents no rule reads (`app/profiles.json`, wall.json's languages, `app/feedback.json`). The host turns them into the rules' plain inputs (`ScopeDimensions`, `ProfileContext`, `LanguageOption`s, the `metrics` flag), as `CardLanguageRule.Shown` already takes plain inputs today. The adapters are about 20 lines and belong to the host (§3).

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
- **0 errors, 0 warnings** (`-warn:4`);
- **71 of 71 tests pass**;
- **81 mutations**, each turning at least one test red, and **every test red under at least one** (`_compile_check/mutate.py` copies the kit to a scratch folder and applies them one at a time; nothing touches the kit). They include the Lab tests' `MUTATE` twins:
  - an empty cell falling back to another option's value, and the fill copying over values (test11k);
  - Expert locking Deep, Fun opening Playful, a style's own option over the cell, and Forget keeping the audience (test10i);
  - another region always used, the fallback standing in for an empty word, and English's pack for a language with none (test10o);
  - the phone ignored, Calm stopping the transitions, Cuts ignored, and an unknown kind played (test10r);
  - Deep-only items shown on Normal, and the reader ignoring the audiences tag (test11s);
  - the metrics ignoring the consent, and the schema keeping every field (test15f).

Run the check again with `bash _compile_check/build_and_run.sh <scratch folder>` (Git Bash). Run the mutations with
`python _compile_check/mutate.py <kit folder> <scratch folder>` (about 15 minutes, one compile at a time).

**Only Unity can check these:**
- **JsonUtility on the records:**
  - `List<ScopeCell>` and `ShownTags` inside a Data record surviving a save;
  - an absent `aud` read as an empty list (the rule treats it as everyone);
  - field initializers kept for missing keys (`opens_in` "phone", `metrics` true, `extra_imp` 2).
- **Unity's API profile:** the compile used .NET 6's libraries; everything used (LINQ, `CultureInfo`, `HashSet`, local functions) is also in Unity's .NET Standard 2.1 profile, but only Unity's compile proves it.
  - `CultureInfo.GetCultureInfo("pt-PT")` under IL2CPP on Android is unproven until the device check. If the culture data is stripped, `FormatRule.Number` falls back to the invariant form.
- **The Test Runner** finding the fixtures through the existing asmref, and the test names it shows.
- **The guards:** `RulePurityTests` and `DataInertTests` do not exist yet. By reading:
  - every `*Rule`, `ProfileValues` and `ScopeDeclarations` is plain C# with no engine type;
  - the Data records name only `System` and Services types.

## Decided by the Architect (2026-11-30, the developer away; to confirm)
The kit's six questions, each taken as recommended:
1. **`ScopeCell` (Services) is the one cell type.** It replaces the WallTime kit's `LangCell`, and the JSON is identical. M1 adds `ScopeCell` from this kit instead of `LangCell`.
2. **A field declares what it varies by with a `[Scoped(kind)]` attribute** in Services on each Data field. The Editor reads it once into `ScopeDeclarations`.
3. **One consent covers metrics and crash reports.** A development build on the developer's device always reports. The consent wording names crash reports.
4. **`MediaRecord` and its rules go in Services,** held by `media/<home>.json` in Data. This is the next kit.
5. **The phone's font scale maps to the nearest text step.** It is checked at Thursday's device session.
6. **`WallLanguages` goes under a new key `langs` in wall.json version 3,** with an Editor migration. After that, `CardLanguageRule` retires (M2).
