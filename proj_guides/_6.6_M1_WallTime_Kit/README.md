# 6.6 · The WallTime kit for M1

The Lab's pure time rules ported to C#, with their data records and their EditMode tests, ready for the M1 builder to place in
`Assets/Framework/WallTime/` and compile. Nothing here has touched the Unity project.

- **What it holds:** the records `time.json` is made of, 15 pure rule types, the one clock `TimeState`, and 59 NUnit tests in 17 fixtures. The tests port 43 Lab Node checks and the pure kernels of 7 browser checks.
- **What it is not:** M1's views and runners, the time control (`TimeControlView`), the card's chip, the host MonoBehaviour that owns `TimeState`, and the Editor rows. Those are M1's own work and read these rules.
- **The map from the Lab:** `PORT_MAP.md` lists every Lab function and check, where it went or why it stayed out, and the counts.
- **Compiled and run:** all 59 tests pass outside Unity, and 25 mutations each turn a test red (§5).

## 1 · Where each file goes

| Kit path | `Assets/Framework/...` | Assembly |
|---|---|---|
| `Runtime/Data/WallTimeDefinition.cs`, `TimeAxisDefinition.cs`, `TimeStop.cs`, `TimeHighlight.cs`, `TimeTag.cs` | `WallTime/Runtime/Data/` + a new `WallTime.Runtime.Data.asmref` | `TileStories.Data` (L3), the one Data assembly fed by every domain's `Data/` (_6.0 §2) |
| `Runtime/Data/Shared/LangCell.cs` | `Wall/Runtime/Data/` (the common records). Skip it if the M1 data split already added a `LangCell` | `TileStories.Data` |
| `Runtime/Rules/<Feature>/*.cs` (Common, Dates, Axes, Zoom, Sweep, Places, When, Depicts, Proposals, Validation, Day, Solar, Offers, Loupe, WhatChanged, Gallery, DayShow) | `WallTime/Runtime/Rules/<Feature>/`, the same subfolders | `TileStories.WallTime` (L5) |
| `Runtime/State/TimeState.cs` | `WallTime/Runtime/State/` (M1's runner folder for TimeState; its host and views go beside it) | `TileStories.WallTime` |
| `Tests/EditMode/*.cs` (17 fixtures + `LabWallTimeFixture.cs`) | `WallTime/Tests/EditMode/` + a new `WallTime.Tests.EditMode.asmref` → `TileStories.Editor.Tests` (GUID `770493e023a8cf8459fb48f904a9be76`, as `Card/Tests/EditMode/Card.Tests.EditMode.asmref` does) | `TileStories.Editor.Tests` |
| `_compile_check/` | **not copied**: the throwaway check outside Unity | — |
| `PORT_MAP.md`, `README.md` | stay in `proj_guides/_6.6_M1_WallTime_Kit/` | — |

Let Unity make every `.meta`. Namespaces:
- runtime: `TileStories.WallTime`;
- `LangCell`: `TileStories`, beside `LocalizedEntry`;
- tests: `TileStories.Editor.Tests`, the EditMode assembly's own.

A grep of `Assets/` on 2026-11-30 found none of the kit's type names already in use.

## 2 · The asmdef the M1 builder creates

`Assets/Framework/WallTime/Runtime/TileStories.WallTime.asmdef`, level **L5** in the level table (`_6.0_Unity_Plan_Inputs/verdict_structure.md` §6: `WallTime/Runtime -> Wall, Data, Services(.Ui) + URP`):

```json
{
    "name": "TileStories.WallTime",
    "rootNamespace": "TileStories.WallTime",
    "references": [
        "TileStories.Data"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- **The kit needs only `TileStories.Data`.** Add the others when the code that needs them lands, never before (20-code-quality: no speculative code):
  - `TileStories.Services.Ui`: M1's time control view;
  - `TileStories.Wall`: the adapter from `POIData` to `PlaceTimeFacts`, once POIData has `built_years`, `lost_year` and `today` (_4.11 §2.1);
  - `TileStories.Services`: the offer pace, the profile's audience and visit length;
  - URP: `DayLookVolume`, in the time block.
- **`noEngineReferences` stays false**, because the same assembly will hold the views. The Rules compiled against plain .NET with no Unity reference at all (§5). If decision 3 of _6.0 splits `TileStories.WallTime.Rules` with `noEngineReferences: true`, `Runtime/Rules/` moves into it unchanged.
- **Who references it:**
  - `TileStories.Editor.Tests`: add `"TileStories.WallTime"` to its `references`;
  - `TileStories.Editor`: the time rows;
  - then `Geo`, `Card` (the chip), `Guide`, `Stories` and the domains above them, by the level table.
- **If M0c has not made `TileStories.Data` yet:**
  - point `WallTime.Runtime.Data.asmref` at the current runtime assembly `TileStories` (`Framework/Wall/Runtime/TileStories.asmdef`, GUID `9684a9acb0ad15443a3df046d245f1cb`);
  - have the WallTime asmdef reference `"TileStories"` in place of `"TileStories.Data"`.

  The step M0c → M1 then only re-points the asmref.

## 3 · Using it in M1

- **The data:** `time.json` is the document family `WallTimeRegistrations.Time` (id `time`, record `WallTimeDefinition`, version 1, owner WallTime, scope Wall), registered in `AppDocumentFamilies.Build()`. Nothing else names the file.
  - Running wall: `WallTimeHost` reads it with `session.Documents.Read(WallTimeRegistrations.Time, ...)` (the authored file in the Editor, the baked copy on a device).
  - POI Editor: the record is one document of the window's set (undo, Save, the validator, the bake); `WallTimeEditorPart` draws it; `WallTimeDocumentRules` hands `TimeValidator`'s problems to the wall data validator as warnings.
- **The rules:** `var time = new TimeRule(definition, nowYear)` once per loaded wall.
  - A wall without `time.json` passes `new WallTimeDefinition()`.
  - `nowYear` is the visit's year, from the visit clock, so tests own it.
- **The clock:** `var state = new TimeState(time, () => DateTime.UtcNow)`, owned by the rig's thin host.
  - Every surface reads `state.ValueOf("years")` or `TimeTagRule.Fits(time, when, state)`.
  - Only `SetTime`, `SetZoom` and `Home` write it, each naming its `TimeMover`.
  - `Changed` is the one event.
  - On an Undo or reload of `time.json`, call `state.UseRule(new TimeRule(newDefinition, nowYear))`. Positions are stop ids, so the wall does not move (`WallTimeStateTests.AcceptAndUndo_NeverMoveTheWall`).
- **The card's chip:**
  - `TimeRule.Year` and `StopOfDate` for the chip;
  - `PlaceTimeRule.At` and `LifeLine` for the place;
  - `TimeTagRule.Fits` for When-tagged blocks.
- **The validator:** `TimeValidator.Problems(time, wallLanguages, beforeAfterLabels, mediaDepicts)` joins `WallDataValidator`'s rules (`_6.3 undo_and_io.md` V8).
  - It returns one ASCII line per problem.
  - The scene's act checks are Stories' (PORT_MAP §1).

## 4 · Open questions, each with a recommendation

1. **What the time file holds.** `time.schema.json` is a draft (its own `x-status` says M1 regenerates it from `WallTimeDefinition`). It lacks fields the Lab decided and the rules read:
   - the axis's `cyclic`, `real_hour` and `hours`;
   - the stop's `pic`, `look`, `moment`, `bell` and `from`;
   - the highlight's `id`, `fun` and `scene`;
   - `hidden`, `rules` and the dates the wall marks.

   Its zoom (`{stops: [ids], hours: [n]}`) cannot hold the zoom stops' words, stills and life. The options are:
   - (a) regenerate the schema from these records;
   - (b) keep the draft and drop those features.

   **Recommended: (a).** Keep the draft's own choices where they hold everything (`span` as `[from, to]`, the loupe). PORT_MAP §5 has the field table.
2. **A When on content.** `common.schema.json` types `EffectUse.when` as one string (`stop:<axis>/<stop> or a date`). The Lab's When is a list of tags, and the lanterns need two at once (until 1755, at dusk or night). **Recommended:** `when: [TimeTag]`. `TimeTag` lives in Data, so a lower domain's record can hold it.
3. **The dates the wall marks.** The Lab hard-codes 1 November (the earthquake's anniversary, offered to Expert) in `TIME_OFFERS`. In Unity that would make Framework name a wall. The options are:
   - (a) data on the wall's time, `date_offers`, as the kit has it, with an Editor row under 3.1.4 › The day;
   - (b) a constant in each app's own scripts.

   **Recommended: (a).**
4. **How the rules find the two axes.** The Lab looks them up by id (`"years"`, `"day"`), and the kit keeps that (`TimeRule.YearsAxisId`, `DayAxisId`), so a wall whose author names them otherwise loses its time features. The options are:
   - (a) keep the ids and add a validator line that requires them;
   - (b) find them by kind (the first axis of kind years; the one of kind day, which the validator already makes unique).

   **Recommended: (b)** in the time block (M4-M7), where the Editor's axis rows are built. M1 keeps the Lab's ids.
5. **A Lab quirk in the cyclic day.** `timeAt` on a cyclic axis clamps the raw position, not the wrapped one, so 4.25 on the day reads as night instead of a quarter past dawn. Nothing reaches it today, because TimeState stores wrapped positions. **Recommended:** clamp the wrapped value, in the Lab and here together, with one test (`TimeRule.At` in `Rules/Axes/TimeRule.cs`, marked in a comment).
6. **Who owns the journeys and the play rules.** _4.11 §2.2 lists `JourneyRule`, `DayShowRule` and `GalleryOrderRule` under Time. Its §1 puts the journeys in Stories, and §2.6 puts `YearScoreRule` and `AskTimeParse` in Play. **Recommended:**
   - `JourneyRule` → Stories: it plays the scene's acts through `ActsRule`;
   - `YearScoreRule`, `AskTimeParse` and Which came first? → Games, and the era facet → Find; each reads `ParseDate` and `TimeRule` from here;
   - `DayShowRule` and `GalleryOrderRule` stay in WallTime: pure on the Day axis and on Depicts, with neutral inputs (`DayShowShare`, `DepictsSource`), as the kit has them.
7. **Lab words and ids written into the rules.** Three are kept as the Lab has them:
   - `SolarRule.DayStopOfPhase` maps the sun to the stop ids `dawn`, `morning`, `dusk` and `night`;
   - `TimeOfferRule.RealHourStops` is `dusk` and `night`;
   - the Today label check reads the `en` and `pt` cells against "today/now" and "hoje/agora".

   **Recommended:**
   - give each Day stop its sun phase as data, in the time block;
   - take the Today words from the word table when Localization lands (M2).

**Notes for the builder, not decisions:**
- **`LangCell`'s home:** one shared record, created once (§1). Until `ProfileValues` (M2) reads cells, the rules read them through `CellText` (internal).
- **The day's and dates' sounds** (`day_sounds`, `date_sounds` in the draft schema) are the sound walk's. They get their own fields when that block lands. `JsonUtility` ignores unknown keys, and `time.json` is a new file, so nothing is lost.
- **The one behaviour change:** `TimeState` gives no position to an axis with no stops, where the Lab throws (PORT_MAP §6).

## 5 · What was checked, and what only Unity can check

**Checked here, outside Unity.** No .NET SDK is installed on this PC (`dotnet` is not on the PATH, and nothing was installed). The throwaway check `_compile_check/build_and_run.sh` uses parts Unity 6 already ships:
- its bundled .NET 6 runtime (`Editor/Data/NetCoreRuntime/dotnet.exe`) runs its bundled Roslyn (`Editor/Data/DotNetSdkRoslyn/csc.dll`) on `Runtime/` + `Tests/` + a 40-line reflection runner;
- the compile is C# 9, against the plain .NET 6 assemblies (no UnityEngine);
- the NUnit is Unity's own `nunit.framework.dll` (`Library/PackageCache/com.unity.ext.nunit@d8c07649098d`, read only);
- output went to the session's scratch folder, never into the kit or the project.

Results:
- the build has 0 errors and 0 warnings (`-warn:4`);
- **59 of 59 tests pass**;
- each new test was seen failing: 25 mutations, the Lab tests' `MUTATE` twins (the blend snapping, Fun seeing every stop, "c. 1500" one year, the sweep reversed, the floor off, the sun's hour angle reversed, and others), plus the arrow, the sections and the pause. Each turned at least one test red.

Run the check again with `bash _compile_check/build_and_run.sh <scratch folder>` (Git Bash).

**Only Unity can check these:**
- **JsonUtility on the records:**
  - a `time.json` written and read back;
  - `List<LangCell>` and `double h` surviving a save;
  - field initializers kept for missing keys (`home_min` 30, `one_control` true).

  Recommended: a round-trip EditMode test and the `DefaultsPinnedTests` golden of `_6.3 undo_and_io.md`, when M1 writes the LivingRoom's `time.json`.
- **Unity's API profile.** The compile used .NET 6's libraries; Unity compiles against its .NET Standard 2.1 / Framework profile. Everything used is in both (LINQ, `Regex` with `RegexOptions.ECMAScript`, `ValueTuple`, `Enum.IsDefined`), but only Unity's compile proves it. On the device, IL2CPP runs `Regex` managed: unproven until the device check.
- **The Test Runner** finding the fixtures through the asmref, and the test names it shows.
- **The guards:** `RulePurityTests`, `DataInertTests` and `AssemblyLevelTests` do not exist yet (_6.0 §1, guard work). By reading:
  - every `*Rule` and `TimeValidator` is plain C# with no engine type;
  - the Data records name only `System` and `LangCell`.
- **The asmdef and asmref wiring** and the level table, against whatever M0b and M0c leave in place.
