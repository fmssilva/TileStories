## `And now: Unity block M2a5 -- Services · Média: registos e a saída de Resources` (four parts, one builder round each)
GATE (every part): Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Part 1 (the spike) runs as soon as a builder slot is free and **before the DeviceBuild of Wed 9 Dec** (for Thu 10 Dec; else Wed 16 Dec for 17 Dec): it touches only DevTools, two temporary Addressables groups and one test, so it may run before M2a4. Parts 2-4 start after M2a3 part 3 (`place` 1 → 2, the block's asset cells) and M2a4 part 2, in order, each after the last one's commit; part 3 also needs the spike's device result. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4: take and release in one guarded block; `owner.txt` = lane | tier | what | time; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session, index write, DeviceBuild and asset move; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Flow per step: implement → compile → visual walk (skill `visual-check` §1) → automatic tests; never touch a script after the last compile before a run. Index writes: under the lock, the file re-read first. Commit nothing. No plan gate: this brief is the approved plan; every question below is decided.
Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` (= `TileStories/Assets/Apps/`), `tools/` or `TileStories/`. Read on 2026-12-03 at 82a5abc. Code is cited by file + symbol; a line marked *(unverified)* was not read in code. **M2a3 part 3 had not run when this was written:** every shape it changes (the block's `asset_by_language` → `List<ScopeCell>`, `place` at version 2) is cited from its brief (`M2a3_brief.md` part 3 step 1); re-read them on disk first.

Goal: every picture, sound, caption, video and model a wall shows is one media record in `Data/media/<home>.json` (the app's in `Data/app/media.json`); its file sits in `Content/Media/<home>/` and loads by the record's id through Addressables. LivingRoom's 38 card media files (Start's picture among them) and the 3D model fixture move out of `Resources` with the same bytes and their `.meta`; `wall.json` loses its two storage paths; a block's media field holds the record's id. In the POI Editor a media field is a `MediaRow` (thumbnail, name, Edit in 5.1 ›), and Library › 5.1 All media is the records' accordion.

| Part | Name (PT) | Steps | Model | Size |
|---|---|---|---|---|
| **1** | O ensaio do vídeo no tablet | 0-3 | Sonnet + high | ~200 k |
| **2** | Os registos de média e as suas famílias | 0-4 | Opus + high | ~380 k |
| **3** | A mudança: os ficheiros saem de Resources | 0-5 | Opus + high | ~420 k |
| **4** | A média no Editor: MediaRow, 5.1, créditos, vídeos de uma vez | 0-5 | Opus + high | ~380 k |

Replaces (the whole block; none survives beside the new one):
- `card_settings.media_resources_path` and `card_settings.default_media_library_resources_path` (`Card/Runtime/Data/CardConfigData.cs` `CardSettings`; file keys in `Wall/Runtime/WallData/WallDataFileMap.cs`, the `wall` node's `WallDataKey("media_resources_path", …)` and `("default_media_library_resources_path", …)`; LivingRoom `Apps/LivingRoom/Data/wall.json` holds only the first, `"LivingRoom/CardMedia"`): **deleted**, `wall` 2 → 3 (part 3). Readers: `Card/Runtime/Sheet/Screen/PoiCardHost.cs` (`Show`: `new ResourcesMediaSource(settings.media_resources_path)`, `CardMediaLibraryLookup.WallFrom(…)`), `Card/Runtime/Blocks/CardContextBuilder.cs` `NeedsMediaSource`, `AppShell/Runtime/Onboarding/AppLaunchHost.cs` (Start's picture root), `AppShell/Editor/Onboarding/StartRows.cs` `MediaRootField`, the Editor's `DetailCard.cs` ("Media Folder" row), `CardDefaultMedia.cs` ("Default Media Library" row), `ConfigData/POIEditorToolWindow.ConfigHistory.cs`, and every `DrawAssetRow` / `DrawItemSubField` / `MediaAssetFor` call that passes the two paths (`BlockFieldDrawer.cs`, `BlockFieldDrawer.Assets.cs`, `Places/ElementRowEditor.cs`, `Places/ComposedBlock.cs`); 31 test uses.
- `PoiCardHost`'s `ResourcesMediaSource`: **merged** into one picking source (`PickingMediaSource : IMediaSource`, asking `MediaSourceRule.Pick` per value) over `AddressablesMediaSource` + the framework's stock (part 3).
- `Services/Runtime/Media/IMediaSource.cs`, `ResourcesMediaSource.cs`, `ScopedMediaSource.cs`, `CardMediaLibrary` / `CardMediaLibraryLookup` (the framework's `default:<key>` stock): **stay** (kit PORT_MAP §13). The wall's own stock override (`WallFrom`) goes with its path (no wall sets it).
- `Apps/LivingRoom/Resources/LivingRoom/CardMedia/` (40 files: 38 media + `README.txt` + `SOURCES.md`): the 38 media files **move** to `Content/Media/<home>/` with their `.meta` (same GUIDs); `SOURCES.md`'s rows **become** the records' `source`, `licence`, `credit`; `README.txt` and `SOURCES.md` are deleted once the records hold them. The folder `Apps/LivingRoom/Resources` is then empty and deleted, and its line in `TestKit/EditMode/Guards/NoNewResourcesFolderTests.cs` `AppsAllowed` goes (shrink-only) (part 3).
- `Apps/LivingRoom/Tests/Fixtures/Editor/Resources/LivingRoom/CardMedia/models/146267-LivingRoom2-tex.glb` (named by `places/lamp`, an Editor-only Resources fixture): **moves** to `Content/Media/places/lamp/` with a record (part 3). `Apps/LivingRoom/MarkerAssets/Resources` **stays** (M3).
- A block's typed path (`BlockFieldValue.asset`, `.asset_by_language` cells; `BlockItemFieldValue` the same; values like `images/castle_hero.jpg`): **migrated** to the record's id (`castle_hero`), `place` 2 → 3; `app/screens.json`'s `start.picture` (`images/lisbon_1755`) → `lisbon_1755`, `app.screens` 1 → 2 (part 3).
- `Services/Runtime/Media/MediaPathRule.cs` (`Check`: a path's extension against the field's `MediaKind`): **stays** for legacy and `default:` values; a value without an extension is an id, checked against its record's kind by the Editor's validator (part 3).
- The Editor's asset object field (`BlockFieldDrawer.Assets.cs` `DrawAssetRow`): **replaced** by `MediaRow` (part 4).
- **Stay:** `MediaKind` (a field's file type: no clash with the record's string kind); the voice packs (their own groups and manifest, `Guide/Editor/VoicePackImporter.cs`); Unity's `EffectKinds.cs` (never the kit's copy).

Decisions (taken; do not reopen):
- **Homes by the owner rule** (`_6.0` §3 rule 1): a file one place uses → `places/<id>`; several places → `wall` (LivingRoom has no zones folder); Start's picture → `app`; a file no data names (`castle_now.jpg`, `night_hero.png`, `placeholder_hero.png`, used by tests and galleries) → `wall`. The planner's count (2026-12-03, `scratchpad/m2a5_uses.py`): 36 values named, 23 by one document, 13 by several; re-run it on disk after M2a3 part 3.
- **Two families:** `media` (Wall scope, a record folder `media/`, one `MediaDocument` per home file, nested homes allowed: `media/places/lamp.json`) and `app.media` (App scope, one file `app/media.json`, home `app`). Their files are `Content/Media/<home>/<file>`.
- **The record-folder family is generic** (`WallDocumentKind.RecordItems`): media use it now; the per-domain rewording files (`Data/words/<domain>.json`, M2a3's Architect note) do not move this block (one rewording file per wall works: a word is found by key over every domain).
- **Ids:** `MediaMoveRule.IdOf(path)` (`castle_hero`; a caption `.vtt` adds `_captions`); a clash is fixed by hand and listed (the planner found none). A per-language file keeps its id (`guide_castle_en`, `guide_castle_pt`): the block's language cells name each.
- **Groups:** generated from the records by one Editor builder, one group per wall and tier (`media-livingroom-essential`, `media-livingroom-full`; Showcase: none on LivingRoom), all local (installed); address = the media id; LZ4 like the voice groups (`voice-azure-ryan-duarte-en_BundledAssetGroupSchema.asset` `m_Compression: 1`), except what the spike puts in an uncompressed group. The group assets are committed like the voice groups' (the settings asset lists them by GUID); a regenerate over the same records changes no byte.
- **Tiers on LivingRoom:** each place's hero and the video's poster → `essential`; every other file → `full` (the Lab's split: Essential = the cards' first pictures; Full = every picture, sound and model). All installed in January (M2a4 decision P1).
- **Review and credits:** a record whose `SOURCES.md` row names an author and a licence → `review: approved`, its `source` (by, from, url), `licence`, `credit` (`en` and `pt` cells, the same text); the project's own fixtures (`README.txt`'s list) → `approved`, credit "TileStories (test fixture)". A credit missing in one language is a warning, never a block (the developer's 2026-12-01 answer).
- **`alt` joins the record** (`List<ScopeCell> alt`, `[Scoped(ScopeDimension.Lang)]`): the kit's `MediaRecord` lacks it, the Lab edits it (`library.js` `data-mlalt`) and pictures need it for TalkBack. Listed for the kit to mirror.
- **`depicts` stays a text** ("1755", "1660-1680": a year or a span), as the kit's record and WallTime's `DepictsRule` read it; the index row's `range` (1000-2100, unit year) is dropped (Architect).
- **Loading:** `AddressablesMediaSource.Load<T>` is synchronous (`IMediaSource` is): `Addressables.LoadAssetAsync<T>(id).WaitForCompletion()` on local groups, `Release` on the last release (the count as `ResourcesMediaSource`). EditMode (tests, the POI Editor's previews) loads by the record's `Content/Media` path through `AssetDatabase` (an Editor loader the Editor boot installs: `AppShell/Editor/AppStateEditorBoot.cs`); Play Mode in the Editor and players load through Addressables.
- **Effects this block:** the kit's pure effect rules are placed (`EffectGateRule`, `EffectResolver`, `EffectBudgetRule`, `EffectLookFacts` + tests); nothing plays them before M3's EffectDirector. "Every code-made sound is a cue" is already true (the only `PlayOneShot` is `Services/Runtime/Ui/Cues/UiCueService.cs`; `AudioClip.Create` only in `Card/Dev/CardGalleryMedia.cs`): a guard keeps it.
- **"Videos at once"** (`_6.0` M2a row, index gap): a row in 1.5 `pol:fx` (`app.policy:videos_at_once`, 1-3, default 1); the card's video player plays only while fewer are playing, else shows its poster.
- Tracker: one section per part, above the last.

Traps for every part:
- **The lock is long-held at night.** Do pixel-free work meanwhile; retry; never a capture, a run, an index write, a build or an asset move without it.
- **Play Mode does not migrate.** `AuthoringWallDataSource.LoadFolder` (`Wall/Runtime/WallData/WallDataSource.cs`) assembles `Data/` as it is; only the POI Editor's load migrates (`PoiEditor/Editor/Documents/WallDataStore.cs` `LoadAuthoring`). A bumped family is green only with LivingRoom re-saved **in the same step**.
- **The canonical writer drops a field equal to its initializer, recursively** (`WallDataStore`'s writer): a record's defaults write nothing; a record equal to a fresh one is not written.
- **Services (L1) cannot read Data (L3).** `MediaDocument` compiles into `TileStories.Data` (namespace `TileStories.Services`, as the kit); `MediaRecord` is a Services record (`Services/Runtime/Records/`). The host gathers the library; the rules take plain lists.
- **Never move an asset by the file system:** `AssetDatabase.MoveAsset` keeps the GUID and the `.meta`; scenes and ScriptableObjects that hold a GUID keep working.
- **Read `DeviceStateStore.Current` and the app's statics at each call;** `IsolatedVisitorState` swaps them. A new static holder joins `AppShell/Runtime/StaticState.cs` `Entries`.
- **The binding guard** (`PoiEditor/Editor/Shell/EditorRowRegistry.cs`): `field` or `[EditorRow]`, never both; a typed `default` is a fresh record's value; a bound row's help never contains the word "Lab".
- **`EditorNotice` popups freeze an MCP run:** `EditorAutomation.Begin("mcp")`. **Drawers are delegates.** **CodeDom is C# 6.**
- **The Lab worker may be live** on `lab_src/` and `__curr_plan_tracker.md`: read only; `lab_src/EDITOR_INDEX.md` only through `render_index.py`.
- `ctx.py Services` is over its cap: `--focus Runtime/Media`, `--find`.

ctx alert to copy into each report (re-read the number):
> CTX ALERT: Services over its 70000-char cap at full detail; 18 compression step(s), 3 listing(s) cut (listed in section 9).

---

## `M2a5 part 1 -- O ensaio do vídeo no tablet`
GATE state: the tree compiles at the last commit; no opening test run. **Owed, your first act under the lock:** one Game-view capture, opened.

Why: a video inside a compressed Addressables bundle may not play on Android (the plan's plan B: that group uncompressed). Part 3's groups wait for the answer.

What the DeviceBuild's scene must show (the LivingRoom scene of the development build; no extra scene in the build):
- the dev panel gains a **Media spike** section (developer English): "Video · LZ4 group", "Video · uncompressed group", "Picture + sound · LZ4 group", "Stop";
- a video button plays `lisbon_square_castle_55s` (5.7 MB, 55 s, with sound) full screen over the wall through the card's own video path (`Card/Runtime/Video/CardVideoService.cs` + `CardVideoPlayer`: a `VideoClip` loaded by address, then played), with a read-out under it: the load time (ms), the time to the first frame (ms), frames dropped (`VideoPlayer.frameDropped` count), "sound: yes / no", the video's size and the group's compression;
- the picture + sound button shows `lisbon_square_castle_poster` and plays `guide_castle_en` from the LZ4 group, with their load times;
- every result also goes to the log as one `TileStories` line (`MediaSpike: <group> <kind> load=… first=… dropped=… sound=…`), read with `adb logcat -s TileStories` *(the tag lands in M2a4 part 1; before it, the line carries the prefix `[TileStories]` and is read with `adb logcat -s Unity`)*.

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `device-session` (all), `unity-test-run`, `visual-check`.
2. Addressables as M1 used them: `Guide/Editor/VoicePackImporter.cs` (how a group and its entries are made by script), `Guide/Runtime/Voice/VoicePackLoader.cs` (load by address, locations first, release).
3. The card's video: `Card/Runtime/Video/CardVideoService.cs`, `Card/Runtime/Blocks/Media/VideoBlockView.cs` (the `Load<VideoClip>` call), `Card/Runtime/Sheet/Screen/CardOwners.cs`.
4. The dev panel: `DevTools/Device/DevSettingsPanel.cs` (a section and its buttons).
5. The build: `AppShell/Editor/Build/DeviceBuild.cs` (the voice packs made before the build; the size report); `TileStories/Assets/AddressableAssetsData/AddressableAssetSettings.asset` (`m_BuildAddressablesWithPlayerBuild: 1`).

Traps I saw (part 1):
- **The two spike groups are temporary:** named `spike-video-lz4` and `spike-video-raw`, made by one Editor menu (Tools › TileStories › Media spike groups), holding *references* to today's files in `Apps/LivingRoom/Resources/…` (an Addressables entry may point at a Resources file: Unity then warns that it is duplicated; accept it for the spike, say so). Part 3 deletes both groups and the menu.
- **`m_BundleMode` and `m_Compression`** live on each group's `BundledAssetGroupSchema` (`Compression` LZ4 = 1, Uncompressed = 0): set by script, never by hand.
- **The build is one per Thursday** (skill `device-session` §1): this part builds nothing itself; it hands the Architect a ready scene and a checklist for the evening build. If the Architect asks this part to build, the lock and ≥ 1.5 GB first.
- **`DevFeatureBuildGuard`** must not see a new dev switch on: the section is a panel section (dev builds only), not a data switch.
- **The Editor plays a `VideoClip` from Addressables in Play Mode** through the AssetDatabase play mode: the Editor proof says nothing about Android. Report the Editor's numbers apart.

Build (in order):
0. **GATE.** The capture opened.
1. **The spike's groups** (Editor menu, script only). Acceptance: the two groups exist with one entry each (the video), plus the poster and the castle narration in `spike-video-lz4`; `Addressables` content builds in the Editor (`BuildPlayerContent` once, under the lock) with no error.
2. **The dev panel's section** (`DevTools/Device/MediaSpikeSection.cs`, added by `DevSettingsPanel`). Acceptance (PlayMode): each button one real test against a fake loader (the read-out fills; Stop releases every handle: `Addressables` handle count back to 0).
3. **The checklist for the evening build.** In the report, ready to paste for the Architect: `adb install -r <apk>`, the five taps in order, what to read (`adb logcat -s TileStories > <scratch file>`), and the pass line: **pass** = the LZ4 video's first frame under 2 s, sound yes, under 5 dropped frames in 55 s; **plan B** = LZ4 fails and the uncompressed one passes → part 3 puts every video in an uncompressed group; **both fail** = the video plays through a file path (`VideoPlayer.url` over the bundle's extracted copy): a finding for the Architect, part 3 waits.

LOOK: the read-out at phone portrait and tablet landscape over the wall: readable, nothing clipped (no walk table beyond these two prints).

TEST PLAN: feature only: the section's PlayMode fixture, `DevFeatureBuildGuardTests`, `NoNewResourcesFolderTests` (unchanged). No CORE (DevTools only; the Architect may ask one if the build script moved). Gates: zero failures; new tests seen red once.

Stop when: 0-3 done. Out: everything else of M2a5. Paid calls: none. Git: none.
WORKER MODEL: Sonnet + high. It follows the voice packs' Addressables pattern and the dev panel's section pattern; the device decides, not the code. SUBAGENTS: none.
Report: the round-close template; the Editor's numbers; the checklist; exact paths; a one-line commit message.

---

## `M2a5 part 2 -- Os registos de média e as suas famílias`
GATE state: M2a3 part 3 and M2a4 part 2 committed and green; part 1's device result known (pass or plan B), or the Architect's go without it (part 2 does not depend on it). **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of Library › 5.1 and 5.5 (dark skin, 880 + 620 pt); the Lab's 5.1 printed (`lab_src/src/media/library.js` `mediaAllFoldout`, the Lab's Editor at node 5.1).

First open:
- **Project:** `Apps/LivingRoom/Data/media/wall.json`, `media/places/lamp.json`, `media/places/painting.json`, `media/places/lamp_military.json`, `media/places/lamp_residential.json` *(the list follows the uses re-counted on disk)* and `Data/app/media.json`: one record per file (39 in all: the 38 media files of `CardMedia/` and the model; `README.txt` and `SOURCES.md` are not media), each with its source, licence and credit from `SOURCES.md`. The files have not moved yet; nothing a visitor sees changes.
- **POI Editor:** nothing new is drawn (5.1's rows: part 4); the validator lists no media problem on LivingRoom (warnings for a missing PT credit are expected and named).

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`.
2. Kit `proj_guides/_6.8_M2_Services_Kit/`: `Runtime/Records/MediaRecord.cs`, `Runtime/Data/MediaDocument.cs`, `Runtime/Rules/Media/` (all seven files); `Tests/EditMode/ServicesMedia{Label,Credit,Ready,Ladder}Tests.cs`, `LabMediaFixture.cs`, `ServicesPackMediaSourceTests.cs` (its two media tests). README §3 ("Media"), §4 questions 4, 8, 9, 10, 12, §6; PORT_MAP §10, §13, §14, §19.
3. Families: `Wall/Runtime/WallData/WallDocumentFamily.cs` (whole, 154 lines: `WallDocumentKind`, `Owns`, `ConfigItems`), `WallRegistrations.cs`, `WallDataFiles.cs` (the header), `WallDataSource.cs`; `PoiEditor/Editor/Documents/WallDataStore.cs` (`LoadAuthoring`, the writer), `WallDocumentSet.cs`, `WallDocumentAccess.cs`; `AppShell/Runtime/AppShellRegistrations.cs`, `AppDocumentFamilies.cs`; `PoiEditor/Tests/EditMode/WallDocumentFamilyTests.cs` *(unverified folder)*.
4. Today's media: `Services/Runtime/Media/ResourcesMediaSource.cs`, `MediaPathRule.cs`, `CardMediaLibraryLookup.cs`; `Apps/LivingRoom/Resources/LivingRoom/CardMedia/SOURCES.md` (whole) and `README.txt`.
5. The planner's uses script (a reboot may clear it): `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\m2a5_uses.py` (run from the repo root).

Traps I saw (part 2):
- **The kit's `MediaSourceRule.cs` also holds `MediaMoveRule`:** both come now (the move test is part 3's, its pure part is tested here).
- **`MediaRecord.review` defaults to Draft and `tier` to Full** (a record read without the key never ships by accident): write both keys for every LivingRoom record; the canonical writer keeps a value that differs from the initializer only.
- **`List<float>` (`fits.box`, `focus`), nested `make.inputs` and a `long size` through JsonUtility** are unproven (kit README §6 "Only Unity can check"): a round-trip test on one full record.
- **`size` is the file's bytes** (`new FileInfo(path).Length`), filled by the records' writer, never typed by hand.
- **A folder family's key is a path under `Data/`** (`media/places/lamp.json`): `WallDocumentFamily.Owns` for a folder takes any `.json` under the folder (nested included: check `StartsWith(Path + "/")` holds for `media/places/lamp.json`); the home is the key without `media/` and `.json`.
- **`MediaReadyRule.Problems` takes the wall's plane** (`WallPlane?`): pass null until M3's plane is a record *(unverified: whether `WallPlane` exists in Unity under that name; if not, the kit's type comes with the rule)*.
- **`MediaVocabulary` kinds are strings** (`image`, `audio`, `video`, `model`, `captions` …): a `.vtt` is kind `captions` *(unverified: the vocabulary's exact key for captions; read `MediaVocabulary.Kinds`)*.

Index edits: none this part.

Build (in order):
0. **GATE.** Captures opened; the uses script re-run on disk, its table in the report.
1. **Place the kit's media part** (namespaces only).
   - `Runtime/Records/MediaRecord.cs` → `Services/Runtime/Records/` (+ `alt`, Decisions); `Runtime/Data/MediaDocument.cs` → `Services/Runtime/Data/`; `Runtime/Rules/Media/{MediaCreditRule,MediaLabelRule,MediaLadderRule,MediaLibraryRule,MediaReadyRule,MediaSourceRule,MediaVocabulary}.cs` → `Services/Runtime/Rules/Media/`.
   - Tests: `ServicesMediaLabelTests`, `ServicesMediaCreditTests`, `ServicesMediaReadyTests`, `ServicesMediaLadderTests`, `LabMediaFixture`, and the two media tests of `ServicesPackMediaSourceTests` as `ServicesMediaSourceTests.cs` → `Services/Tests/EditMode/`.
   - Acceptance: compiles; the tests green in Unity (list the count); `RulePurityTests` (it should list `MediaVocabulary` by name), `DataInertTests` green; the grep that no placed type name existed before (`MediaRecord`, `MediaDocument`, `MediaProvenance`, `MediaEvidence`, `MediaMake`, `MediaFits`, `MediaLabel`, `MediaRung`, `MediaProblem`, `MediaSourcePick`, `MediaMoveRule` …), listed; `MediaKind` untouched.
2. **The record-folder family.** Finished or reverted, never half.
   - `WallDocumentKind.RecordItems` + `WallDocumentFamily<T>.RecordFolder(id, folder, version, owner, scope)`: one record of type `T` per `.json` under the folder (nested); the store reads, writes, validates, bakes and live-pushes each file; a file's identity = its key.
   - `MediaRegistrations` *(or `ServicesRegistrations` through AppShell, the `Profiles` precedent: Services cannot name `WallDocumentFamily`)*: AppShell registers for Services `Media = RecordFolder<MediaDocument>("media", "media", 1, "Services", Wall)` and `AppMedia = new WallDocumentFamily<MediaDocument>("app.media", "app/media.json", 1, "Services", App)`.
   - The library: `AppShell/Runtime/AppMediaHost.cs` gathers every record of both families once per load (and on a live push) into `AppMedia.Library` (`IReadOnlyList<MediaRecord>`, StaticState), each with its home.
   - Acceptance (EditMode, temp walls): a folder with `wall.json` and `places/lamp.json` loads both; Save writes each back byte for byte; a file outside any family is still a finding; a fresh wall writes no media file; `WallDocumentFamilyTests`, `WallDataStoreTests`, `WallDataBakeTests`, `LivePushFamiliesTests`, `CompositionRootGuardTests` green (a planted family handed in, red once).
3. **LivingRoom's records, written once by script** (a throwaway Editor script, no shipped code; its output is data):
   - for each file of `CardMedia/` (+ the model fixture): id (`MediaMoveRule.Ids`, clashes listed), kind, name (from `SOURCES.md`'s "What it is", else the id in words), `file` (the name under its future `Content/Media/<home>/`), `size`, `source`, `licence`, `credit` (en + pt), `review`, `tier`, `depicts` (only where `SOURCES.md` gives a year: the c. 1662 painting "1662", …), `still` (the video → `lisbon_square_castle_poster`), caption cells empty;
   - written through the store into the homes (Decisions), LivingRoom re-saved.
   - Acceptance: every file has exactly one record; every record's `file` names a file that exists after part 3's move map (checked against the map, not the disk yet); `MediaReadyRule.Problems(…, MediaStage.Authoring)` on LivingRoom lists only credit-language warnings, each named; a second write changes no byte.
4. **The credits' data.**
   - `AppMedia.Credits(lang)` = `MediaCreditRule.Credits(library)` resolved in the visitor's language (M2b5's About reads it; no view now).
   - Acceptance: LivingRoom's credits list = `SOURCES.md`'s authors and licences, one line per distinct credit, in EN and PT.

LOOK: none visible this part (data only); the validator's line on LivingRoom printed (dark skin).

TEST PLAN:
- Feature, per step: 1 the kit fixtures, `RulePurityTests`, `DataInertTests`; 2 the folder family fixture, `WallDocumentFamilyTests`, `WallDataStoreTests`, `WallDataBakeTests`, `WallDataValidatorTests`, `LivePushFamiliesTests`, `CompositionRootGuardTests`, `StaticStateGuardTests`; 3 the records fixture (one full record round trip; LivingRoom's records against the move map); 4 the credits fixture.
- End: **one CORE**. Shared ground: the family registry and the store (a new kind), the bake.
- Gates: zero failures; new tests seen red once; LivingRoom's file list with sizes in the report; times per run.

Stop when: 0-4 built, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4. Step 2 is finished or reverted, never half.
Docs: `DOMAIN_TEMPLATE.md` (a domain's media = records in `media/<home>.json`, read through `AppMedia.Library`); file headers; `tools/notes.tsv` for `Services/Runtime/Rules/Media`; `ctx.py --check`. Proposed lines: `_6.0` §3 (the two media families; the record-folder kind), kit (`alt`, the folder family).
Out: the move, the source, the migrations (part 3); every Editor row (part 4). Paid calls: none. Git: none.
WORKER MODEL: Opus + high. A new family kind in the store every domain uses, and the library's one gathering. SUBAGENTS: Unity single owner; at most one read-only (the store's per-family code paths a new kind must join: load, write, validate, bake, push), Sonnet + medium.
Report: round-close + the uses table, the records table (id, home, kind, tier, review, credit), each guard's planted case, exact paths, a one-line commit message.

---

## `M2a5 part 3 -- A mudança: os ficheiros saem de Resources`
GATE state: part 2 committed and green; the spike's device result in the report of part 1's session (pass or plan B). **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" captures of the lamp and painting cards (hero, gallery, before / after, the video, the narration with its captions) in EN and PT, and of Start; the DeviceBuild size report of the last build (`TileStories/Builds/Android/*.size.txt`).

First open:
- **Tablet, dev build:** every card, picture, sound, caption and video looks and plays as before; Start's picture is the same. The build is no larger.
- **Project:** `Apps/LivingRoom/Content/Media/{app,wall,places/<id>}/` hold the files; `Apps/LivingRoom/Resources/` is gone; `wall.json` has no `media_resources_path`; each place's media fields hold ids (`"castle_hero"`); `app/screens.json`'s picture is `lisbon_1755`.
- **POI Editor:** Detail Card has no Media Folder and no Default Media Library rows; a block's media field shows the record's id and its preview (the real `MediaRow` is part 4).

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`.
2. Part 2's idiom: `AppShell/Runtime/AppMediaHost.cs`, the folder family, the records.
3. The kit's `Runtime/Rules/Media/MediaSourceRule.cs` (whole: `Pick`, `MediaMoveRule.Compare`).
4. The loaders: `Services/Runtime/Media/IMediaSource.cs`, `ResourcesMediaSource.cs` (the count and release), `ScopedMediaSource.cs`; `Guide/Runtime/Voice/VoicePackLoader.cs` (Addressables); `Card/Dev/CardGalleryMedia.cs` (a test source).
5. Readers: `Card/Runtime/Sheet/Screen/PoiCardHost.cs` (`Show`, the media source's lines), `Card/Runtime/Blocks/CardContextBuilder.cs`, `Card/Runtime/Blocks/BlockFieldReader.cs` (`ValidAsset`, `AssetFor`), `AppShell/Runtime/Onboarding/AppLaunchHost.cs` (Start's picture).
6. Migrations: `PoiEditor/Editor/Documents/Migrations/WallDataMigrator.cs` (steps per family and version, M2a3 part 1), `PoiEditor/Tests/EditMode/WallDataMigratorTests.cs` + `Data/Migrations/`.
7. Guards and build: `TestKit/EditMode/Guards/NoNewResourcesFolderTests.cs`; `AppShell/Editor/Build/DeviceBuild.cs` (where the voice groups are made before the build), `BuildSizeReport` *(unverified file)*.

Traps I saw (part 3):
- **`BlockFieldReader.ValidAsset` checks a path's extension** (`MediaPathRule.Check`): an id has none and would read as invalid. A value without an extension is an id (valid here; its kind is checked by the Editor's validator against the record); legacy paths and `default:` keys keep today's check.
- **13 test files name the root `"LivingRoom/CardMedia"`** (`MediaSourceTests`, `AudioMediaTests`, `CardAudioServiceTests`, `MediaRulesTests`, `VideoMediaTests`, `CardMediaLibraryTests`, `DetailCardEditorTabTests`, `CardPreviewStageTests`, `PoiCardSceneTests`, `StartEditorTests`, `DeviceBuildTests`, `LivingRoomDeviceBuildTests` …). A test of `ResourcesMediaSource` itself keeps a test-owned asset in an **Editor** Resources folder (never shipped); every other test reads LivingRoom's media by id through the picking source. Swap by script, then compile.
- **Captions (`.vtt`) load as `TextAsset` today** through Resources *(unverified: the importer that makes a `.vtt` a TextAsset)*: the move keeps the importer; the Addressables entry's type is the same.
- **The voice groups are made before every build** (`DeviceBuild`): the media groups' builder runs there too, before the player build, and from its menu; idempotent.
- **`AppScreensSettings` is a record family (`app.screens`):** its 1 → 2 step needs `WallDataMigrator` to take steps for record families too *(unverified: M2a3 part 1 wrote "steps registered per (family, from version)"; check a record family reaches `Migrate`)*.
- **The spike's two groups and its menu go** in this part.
- **`CardMediaLibraryLookup.WallFrom`** leaves with its path; `ResourcesMediaSource.WallDefaults` is then always null (keep the property: tests set it).

Index edits: none this part (the Editor's two path rows are hand rows of Detail Card, deleted in code).

Build (in order):
0. **GATE + freeze the before.** A fixture `Services/Tests/EditMode/Data/Media/livingroom_media_before.json`: for every LivingRoom place, block, field, item and language, the stored value and the SHA-256 of the bytes today's source loads (and Start's picture). Written once, under the lock, before anything moves.
1. **The sources.**
   - `Services/Runtime/Media/AddressablesMediaSource.cs` (`IMediaSource`, Decisions' loading), `PickingMediaSource.cs` (`IMediaSource`: per value `MediaSourceRule.Pick(value, AppMedia.Library, inCatalog, root)` → Addressables, the stock (`CardMediaLibraryLookup` with the framework's library), or Missing; Resources only while a legacy value is met, with one dev warning per value).
   - `inCatalog`: the Addressables locator asked once per load (`Addressables.ResourceLocators`); in EditMode the Editor loader's records.
   - `PoiCardHost`, `AppLaunchHost`, the Editor's previews (`MediaAssetFor`) take the picking source.
   - Acceptance (EditMode + PlayMode): a record's id loads through Addressables in Play Mode and through the Editor loader in EditMode; a `default:` key loads the stock; an unknown id is Missing ("media unavailable", no exception); load / release counts return to 0 after a card closes.
2. **The move.** Finished or reverted, never half.
   - Each file `AssetDatabase.MoveAsset` → `Apps/LivingRoom/Content/Media/<home>/<file>`; the model fixture likewise; `README.txt` and `SOURCES.md` deleted (their content is in the records); `Apps/LivingRoom/Resources/` deleted; `NoNewResourcesFolderTests`' LivingRoom line deleted.
   - The groups: `Services/Editor/Media/MediaGroupBuilder.cs` (menu Tools › TileStories › Media groups, and `DeviceBuild` before the player build): from the records, one group per wall × tier, address = id, LZ4; videos in `media-livingroom-video` uncompressed if the spike said plan B; a regenerate changes no byte.
   - Acceptance: every file in exactly one group; no file left in a shipping Resources folder of LivingRoom; GUIDs unchanged (a scene and `CardMediaLibrary` assets still resolve).
3. **The migrations.** Finished or reverted, never half.
   - `wall` 2 → 3: the two keys dropped (`WallDataFileMap`'s two `WallDataKey`s and the two `CardSettings` fields deleted).
   - `place` 2 → 3: every block and item media value (`asset`, each `asset_by_language` cell) mapped by the move's id table; a `default:` key stays; a value with no record stays and is reported. Also `card` and `card-library` when their blocks hold media (LivingRoom: none; the step is registered for both).
   - `app.screens` 1 → 2: `start.picture` path → id.
   - Fixture pairs: `wall_v2` / `wall_v3`, `place_v2` / `place_v3` (a block with a shared file, a per-language narration and a `default:` key), `screens_v1` / `screens_v2`.
   - LivingRoom opened and Saved through the POI Editor (the migration), then again (no byte moves); the bake green.
   - The Editor: the Media Folder and Default Media Library rows deleted (`DetailCard.cs`, `CardDefaultMedia.cs`), `StartRows.MediaRootField` gone; `DrawAssetRow` writes a record's id when the author picks a file of `Content/Media` that has a record, else says "No record: add it in 5.1" (part 4 replaces the row).
   - Acceptance: the pairs byte for byte; LivingRoom's `wall.json` differs only by the key and `"version": 3`; no `media_resources_path` or `default_media_library_resources_path` left in code or data (grep in the report).
4. **The move test.**
   - `Services/Tests/EditMode/MediaMoveTests.cs`: walk step 0's fixture (before) and the migrated LivingRoom through the picking source (after); `MediaMoveRule.Compare` → no Lost, Changed or IdClash; `MissingBefore` listed.
   - PlayMode: the lamp and painting cards in EN and PT (hero, gallery, before / after, video, narration + captions) and Start show and play.
   - Acceptance: zero problems; the PlayMode flows green.
5. **The build's size.** No build for this check unless one is due: the Addressables content build in the Editor (under the lock) lists the groups' sizes; the next due DeviceBuild's size report is compared with the last one (report "pending" until then).

LOOK:
- Game view, phone portrait + tablet landscape: lamp and painting cards (hero, gallery, before / after, video poster and play, narration with captions), EN and PT, before / after side by side; Start in the four looks.
- Prints, dark skin, 880 + 620 pt: Detail Card › Card Container before / after (the two rows gone, nothing shifted); a block's media field (id + preview).
- Good means: not one pixel of any card changed; no "media unavailable" anywhere; no gap where the rows were.

TEST PLAN:
- Feature, per step:
  - 0: the freeze's reader test;
  - 1: the sources fixture, `MediaSourceTests`, `CardMediaLibraryTests`, `CardPreviewStageTests`;
  - 2: `NoNewResourcesFolderTests`, the group builder fixture, `LivingRoomSceneWiringTests`, `VoicePackImporterTests`;
  - 3: the three pairs, `WallDataMigratorTests`, `WallDataStoreTests`, `WallDataFilesTests`, `WallDataBakeTests`, `WallDataValidatorTests`, `DetailCardEditorTabTests`, `StartEditorTests`, `LiveSyncFieldMatrixTests`;
  - 4: the move test; `PoiCardSceneTests`, `PoiCardVideoSceneTests`, `PoiCardAudioSceneTests`, `PoiCardHeroSceneTests`, `PoiCardModel3DSceneTests`, `LivingRoomCardSceneTests`, `AppScreensSceneTests`, `AudioMediaTests`, `VideoMediaTests`, `CardAudioServiceTests`, `MediaRulesTests`;
  - 5: `DeviceBuildTests`, `LivingRoomDeviceBuildTests`.
- End: **one CORE**. Shared ground: every card's media, Start, the wall's file map, three families' versions, the build.
- Gates: zero failures; new tests seen red once; the move test's table; LivingRoom's file list with sizes before / after; `persistentDataPath` untouched; times per run.

Stop when: 0-5 built, the move test clean, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5. Steps 2 and 3 are each finished or reverted, never half: if the budget runs out inside them, revert to part 2's tree, keep step 0's fixture, say so.
Docs: `_6.0` §3's "move out of Resources" bullet → done (proposed line); `DOMAIN_TEMPLATE.md` (a media field holds a record's id; never a path); file headers; `tools/notes.tsv` for `Services/Editor/Media`; `ctx.py --check`.
Out: `MediaRow`, 5.1's rows, the review queue's view, "videos at once", the effects' rules (part 4); M3's marker assets; remote groups (PUB). Paid calls: none. Git: none.
WORKER MODEL: Opus + high. A binary move with three migrations and a new loader in one finished-or-reverted step, on every card. SUBAGENTS: Unity single owner; at most one read-only (the table of every reader of the two paths and every test naming the Resources root, file + symbol → new call), Sonnet + medium.
Report: round-close + the walk table; the move test's table; the pairs' before / after; the group list with sizes; the grep proofs; exact paths; a one-line commit message.

---

## `M2a5 part 4 -- A média no Editor: MediaRow, 5.1, créditos, vídeos de uma vez`
GATE state: part 3 committed and green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of a block's media field (part 3's interim row), Library › 5.1, 1.5 › What plays at once; the Lab's 5.1 and a record's foldout printed.

First open:
- **POI Editor › Places › a POI › Card › a block's picture:** a `MediaRow`: the thumbnail, the record's name, its review word, "Edit in 5.1 ›"; Choose… opens a list of the wall's records of that kind (names, thumbnails, a search); an id with no record shows "castle_hero (missing)".
- **Library › 5.1 All media:** "39 records, 39 of 39 approved" (the Ready line), then the records grouped by kind ("Pictures · 25", "Captions · 7", "Sounds · 5", "Videos · 1", "Models · 1"), each a collapsed foldout "Castle hero · Approved · used in 2"; open: kind and file (read only), name, alt (Aa), caption (Aa), credit (Aa), source, licence, review, pack tier, depicts, its role, still, Used in N places (each opens the place). The review queue: the records not approved, each with Approve.
- **1.5 › What plays at once:** Videos at once (1).
- **Tablet:** a second video started while one plays shows its poster.

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. The row model: `PoiEditor/Editor/Shell/EditorRowDispatch.cs` (whole), `EditorIndex.cs` (`Row`, the kinds: `KindMedia` exists), `EditorRowRegistry.cs`; `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (`List`, `Value`, `Reference`); `PoiEditor/Editor/Documents/WallDocumentAccess.cs` (`Field`, `IsItemField`, `SplitItemField`); M2a2's audiences list (`PoiEditor/Editor/…/ProfilesEditor*` *(unverified name; find the `[EditorRow]` or the `*` rows of 1.1)*); M2a3 part 4's `WordsRow` (the Aa box).
3. The Lab: `lab_src/src/media/library.js` (`mediaAllFoldout`, `mediaRecRows`, the word boxes), `src/core/media.js` `mediaUsedBy`.
4. Kit: README §3 ("Media"), PORT_MAP §10 (the Editor's rows it names), §12 (the rows these rules serve).
5. The card's video: `Card/Runtime/Video/CardVideoService.cs`, `Card/Runtime/Blocks/Media/VideoBlockView.cs`.
6. Kit effects: `Runtime/Rules/Effects/{EffectGateRule,EffectResolver,EffectBudgetRule,EffectLookFacts}.cs`; `Tests/EditMode/ServicesEffect{Gate,Resolver,Budget}Tests.cs`, `LabEffectFixture.cs`.

Traps I saw (part 4):
- **5.1's list spans many files** (one per home): the generic list drawer edits one `List` of one document. The item rows' `field` is `media:records.*.<path>`; the `[EditorRow]` of the list walks every document of the family and binds each item to its own document (`WallDocumentAccess` gains a field resolved per document key: design it once, generic for any record-folder family; Undo per document).
- **`KindMedia` exists in the index model** (`EditorIndex.KindMedia = "media"`) but no drawer: `MediaRow` is its drawer, by kind (any row of kind `media` bound by a `field`).
- **Grouping by kind and search are the Lab's** (`mediaAllFoldout` groups by kind); "Group by home · chips · search" is a later row (M14): group by kind only.
- **The kit's effects' tests use `LabEffectFixture`; `EffectKinds` is Unity's** (newer: "2.7", `global.on-tap`): the tests that read a kind Unity's file lacks or names differently are a finding, never a reason to copy the kit's `EffectKinds.cs`.
- **Approve is the review state's only writer** (the index note): a button, one Undo; Draft → Approved; the label is derived on approval (`MediaLabelRule`), nothing stored.
- **Names, not ids:** every line says the record's name ("Castle hero"), a missing one "castle_hero (missing)".

Index edits (yours, under the lock, the file re-read first). The Architect's (below, part 4) first: check them.
1. Bind 5.1: `library.all-media.each-record` (kind list) → `field: media:records`; `its-role` → `media:records.*.role` (its `options` stay); `depicts` → `media:records.*.depicts` (no `range`); `review-queue` → an `[EditorRow]`; `used-in-n-places` → an `[EditorRow]`. Add the item rows the Lab's record shows that have no row (each `block: M2a5`, `cell: none` unless a word box): `name`, `alt` (kind words), `caption` (kind words), `credit` (kind words), `source.by`, `source.url`, `licence`, `tier` (options essential · full · showcase · none), `still` (kind media). List them as written.
2. 1.5 `pol:fx`: add `app.policy.what-plays-at-once.videos` ("Videos at once", `field: app.policy:videos_at_once`, range 1-3 step 1, default 1, help "How many videos play at the same time; another one shows its poster until one ends.", block `M2a5`).
3. `builtBlocks` += `M2a5`; `indexParts` += `ml:all`, `mk:queue`, and 5.5's `ml:packs` (the meter). `render_index.py`, `--check` 0.

Build (in order):
0. **GATE + index edits 1-2.** Acceptance: captures opened; `--check` 0; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green.
1. **`MediaRow`** (`PoiEditor/Editor/Kit/MediaRow.cs`): the drawer of kind `media`; thumbnail (`AssetPreview` of the record's file), name, review word, "Edit in 5.1 ›" (opens the record's foldout), Choose… (an `EditorPopup` list of the wall's records of the field's kind: thumbnail, name; a search box; one Undo); "x (missing)" for an unknown id. Replaces `DrawAssetRow`'s object field everywhere it is called (`BlockFieldDrawer.cs`, `BlockFieldDrawer.Assets.cs`, `ElementRowEditor.cs`, `ComposedBlock.cs`) and Start's picture row (`StartRows`).
   - Acceptance (real window): each button one real test; a pick writes one id with one Undo; a missing id draws its line; the preview is the record's file.
2. **5.1 from rows.** The Ready line (`MediaReadyRule.Problems(…, Authoring)`: "39 records, 39 of 39 approved" or the problems); the accordion by kind; each record's rows from the index (`*` fields, word boxes for alt / caption / credit through M2a3's `WordsRow`); Used in N places (`[EditorRow]`: a walk of every place's media values, each a link to its place); the review queue (`[EditorRow]`: the records not approved, each with Approve).
   - Acceptance (real window): each row's name and (i) = the index's; each edit one Undo in its own document, saved, reloaded, pushed live (a caption changes in the open card); Approve flips one record; Used in N = a hand count on LivingRoom.
3. **5.5's meter.** `[EditorRow("library.packs.the-packs")]`: each tier's size (`MediaLibraryRule.Packs`) as a bar and "<MB> · <n> records"; the budgets' warning from `PackRule.Over` (M2a4's rule) under it.
   - Acceptance: the sizes = the sum of the records' `size` per tier; a budget under the Full pack's size shows the warning, never a block.
4. **Videos at once.** `PolicySettings.videos_at_once` (int, 1); the card's video player asks a counter in Services (`AppMedia.VideoSlots`, StaticState) before it plays; over the count it shows its poster with a play button that waits.
   - Acceptance (PlayMode): with 1, a second video shows its poster while the first plays and plays when it ends or is closed; with 2, both play.
5. **Effects' rules and the cue guard.**
   - Place `Rules/Effects/{EffectGateRule,EffectResolver,EffectBudgetRule,EffectLookFacts}.cs` → `Services/Runtime/Rules/Effects/` and their three test fixtures + `LabEffectFixture` (namespaces only; never the kit's `EffectKinds.cs`).
   - `TestKit/EditMode/Guards/CodeMadeSoundGuardTests.cs`: no `PlayOneShot(` or `AudioClip.Create(` in shipping runtime code but `UiCueService.cs` (allow-list: `Card/Dev/CardGalleryMedia.cs`, Dev); a planted file handed in, red once; > 0 scanned.
   - Acceptance: the effect fixtures green (a test that reads a kind Unity lacks: listed as a finding); the guard green.

LOOK:
- The Lab's 5.1 and a record's foldout are the approved look: printed first, matched.
- Unity prints, dark skin, 880 + 620 pt: a block's `MediaRow` (an image, a narration, a video, a missing id); Choose…'s list; 5.1 collapsed, a kind open, a record open, the queue with one draft; 5.5's meter; 1.5's Videos at once.
- Good means: thumbnails square and aligned; names, never ids or paths; the review word readable without colour alone; long names cut with an ellipsis; nothing wraps mid-word at 620 pt; "(missing)" visibly a problem.

TEST PLAN:
- Feature, per step: 0 the index fixtures; 1 the `MediaRow` fixture (real window), `DetailCardEditorTabTests`, `StartEditorTests`, `NoRawModalTests`; 2 the 5.1 fixture (real window), `EditorRowDrawersTests`, `EditorRowBindingTests`, the Lab's `python build.py`; 3 the meter fixture; 4 the videos fixture (PlayMode), `PoiCardVideoSceneTests`; 5 the effect fixtures, the cue guard, `RulePurityTests`.
- End: **one CORE**. Shared ground: every media field's drawer, the row model (a new kind drawer, a folder family's per-document fields), the card's video.
- Gates: as part 3.

Stop when: 0-5 built, CORE green. **Budget stop order:** 0 → 1 → 2 → 4 → 3 → 5. Past ~420 k tokens hand off 5 (M3's first step).
Docs: skill `editor-rows` (proposed: the media row, a folder family's list); `DOMAIN_TEMPLATE.md` (a media field is a `media` row); file headers; `ctx.py --check`. Proposed lines: `_5.2` §5 (`MediaRow` = M2a5); kit PORT_MAP §12 (the rows built).
Out: grouping by home, chips, search across homes, bulk review (M14); the credits page's view (M2b5's About); Make media, Authoring (after the pilot); the effects' players (M3). Paid calls: none. Git: none.
WORKER MODEL: Opus + high. A new shared drawer (`MediaRow`, every media field) and a list over many documents, which later folder families copy. SUBAGENTS: Unity single owner; none needed.
Report: round-close + the walk table; the added index rows as written; each guard's planted case; exact paths; a one-line commit message. System notes: yes (the block's fourth round).

---

## Not testable here (say "pending", never done)
- A video from an Addressables group on the tablet: part 1's device check (Thu 10 Dec, else 17 Dec).
- `WaitForCompletion` loads on the tablet (every card's media through Addressables), and the build's size: the next due DeviceBuild after part 3.
- 5.1 and `MediaRow` matching the Lab's look: judged on prints.

## Decisions that are really the developer's (plain words; the recommendation is taken)
- **Where each picture lives.** Each file goes to the folder of what uses it: one place → that place's folder; several places → the wall's; Start's picture → the app's. **Taken** (the plan's owner rule); a file used by no place yet goes to the wall's.
- **What counts as approved on LivingRoom.** Every gathered file with an author and a licence in `SOURCES.md` is approved; the project's own test files too. Missing Portuguese credits are warnings until publishing. **Taken.**
- **Which files the app has from the start (Essential) and which belong to the visit pack (Full).** Each card's main picture and the video's poster are Essential; galleries, sounds, the video and the 3D model are Full. In January all of it is inside the app either way. **Taken;** the split only shapes the pack meter and February's download.
- **Pictures get a description for screen readers (alt text)** edited beside the caption, in each language. **Taken** (the Lab has it; the kit missed it).
- **"What it depicts" stays words** ("1755", "1660-1680"), not a single year number. **Taken:** spans are common on historical pictures.
- **One video at a time** by default (a second shows its poster). **Taken:** the plan's default; the tablet decodes one smoothly.

## Architect, before launch
**Index**
1. Part 1-3: none.
2. Part 4: retag node 5.1's parts `ml:all`, `mk:queue` and their rows → `M2a5` (but `group-by-home-chips-search`, `bulk-review-and-licence` stay `M14`); `library.packs.the-packs` → kind `passive` (the meter), `M2a5` (M2a4's brief retags it first); `library.all-media.depicts` drops its `range` (a text: a year or a span); the "videos at once" row is the builder's edit 2 (index gap 5 of `M2a_brief.md`).
3. `_6.0` §3 rule 6 says Addressables groups are never committed; the voice groups are (the settings asset lists groups by GUID). The media groups follow the voice's practice: edit the rule ("generated, committed, regenerated idempotently").

**Kit gaps**
4. `MediaRecord` lacks `alt` (mirror after part 2).
5. The record-folder family (`WallDocumentKind.RecordItems`): note it in kit README §6 and `_6.0` §3 ("Document families").
6. `ServicesPackMediaSourceTests` split (M2a4 item 6) so part 2 places one media fixture.

**Lab items it depends on:** none blocking. The Lab's next round: `mediaRecRows`' alt box is already there; no change.

**Order and the device:** part 1 before the Wed 9 Dec build (or 16 Dec); parts 2-4 after M2a3 part 3 and M2a4. If M2a6 must reach the 17 Dec device check, run M2a6 before parts 2-4 (media is not on that Thursday's list).
