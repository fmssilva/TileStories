# U-MD7a plan · O tempo do item, motor (worker, STEP 1)
Brief `U-MD7a_go.md` (binding) over `U-MD7.md` + «Update 13 Dec»; ledger read. Base HEAD 00070d0 (U-AP1a landed; `MediaService.Address/Line/Return`, `MediaPathLink` kept as is).

## GATE
- MCP: instance answers (`telemetry_status` ok). Tree compiles: console `error CS` = 0.
- ctx run: Card (focus Audio/Video/Rules/Sheet), Media (Rules/Service/Editor), Services (Audio). Alerts: Card over cap (18 steps, 2 listings cut), Media over cap (13 steps), Services SEVERE (18 steps, 4 listings cut). No cap raised.
- Read: Refresh, worker packet, brief, U-MD7.md, ledger, media.md (MD-10..560 grepped on playback/chapter/audio picture/Animate lines, superseded included: MD-63, 74, 92, 116, 119, 477, 287), md2_media.html doc final c + R3·2, R6·3, R7·3, R11·2, R12·1 + prints `m14_it_video_w`, `m15_it_video_s`, `m10_a_play`, `m6_au_carousel`.
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows, round-close.

## Base (what exists, verified on disk)
- Card owners: `Card/Runtime/Video/{CardVideoService 220, ICardVideo 70, IVideoOutput 31, UnityVideoOutput 122, CardSoundCoordinator 46}`, `Card/Runtime/Audio/{CardAudioService 392, ICardAudio 64, ClipLengthReader 56}`, `Audio/Screen/{CardAudioPlayer 87, CardAudioCoordinator 56, CardMiniFace 161}`, `Video/Screen/CardVideoPlayer 26`.
- Rules: `Card/Runtime/Rules/Video/ChapterRule`, `Rules/Blocks/TimeCodeRule`, `Rules/Audio/{MiniPlayerRule, AudioSwitchRule}`.
- Loops (the merge): `CardSoundCoordinator` (built by `CardOwners.JoinTheTwoPlayers` :127, `CardGalleryHarness` :139, `CardVideoRulesTests` SetUp :40) and `MediaService.Play/Release/Evaluate` (:360-410: `_players`, `_was`, `_pausedByVoice`, `PlaybackChanged`). Both run `Media/Runtime/Rules/PlaybackRule`.
- Data/rows: `MediaRecord.chapters/audio_picture/picture/length`, `MediaAnimation.loops`, `MediaAudioPictures` consts (MediaKinds.cs:35), kit `animate.scroll_to_list` + `MediaKitRule` :46/:78; row «Plays the first at once» (`MediaKitRows` :100, index :3942 group `app.design-system.media-kit.animate` named **«Animate»**, 3.1.8 twin :10258).
- Helpers reused: `AudioTimeRule.Format` (Services, «0:21», «1:02:03») for the label; `ChapterRule` for chapter order/cut; `VoiceRecorderRule.Clock` exists too (Services.Ui) — not used (AudioTimeRule is the players' one).
- Asmdefs: Card (L8) → Media ✓; DevTools (holds `Card/Dev` + `DevTools/Device` by asmref) → Media ✓ already; Editor, Editor.Tests, Tests.Runtime → Media ✓. **No asmdef change needed** (brief asked for two: they exist).

## Decisions checklist
- [x] applied · MD-27, MD-311 (one loop `MediaPlayback`, owners in Media) · MD-506, MD-527 (voice body moved verbatim; `MediaServiceTests` voice cases kept) · MD-555, MD-556 (with the ClipLengthReader exception below), MD-557, MD-558, MD-559, MD-560.
- [x] applied (rule part only) · MD-73, MD-83, MD-97, MD-231, MD-343 (`SegmentBarRule`) · MD-64, MD-102, MD-324 (`AudioPictureRule`; MD-324 only `EffectMoves`) · MD-116, MD-139, MD-140, MD-153 (`AnimationViewRule`) · MD-35/274 (`MiniPlayerRule` moved, unchanged).
- [x] later block U-MD7b · MD-10, MD-11, MD-23, MD-119, MD-138, MD-154, MD-288, MD-303, MD-347, MD-355 (pieces, rows, Mini face, audio_guide run, «0:55» from length).
- [x] N/A superseded parts · MD-10 «PiP → Mini», MD-23 as default (→ MD-73, 274); MD-116 chips (→ 139); MD-119 global loop (→ 140); MD-74 Auto (→ 102).
- [!] MD-556 «ClipLengthReader → Media/Runtime/Playback»: it needs `BlockFieldReader`, `BlockFieldDefinition`, `BlockKindDefinition`, `ReadingTimeRule` (all Card runtime, not movable). Stop condition applies: **stays in Card**, noted (it is a card block reader, not a player).
- [!] MD-560 says «1.2.12 › Animation view»: the group on disk is «Animate» (U-MD1b). The row goes into the existing group; no rename (Q3).

## Details carried from the rounds (per piece)
- Segment bar (R7 `m7_h_video`, R11 `m14_it_video_w`, R12 `m15_it_video_s`, MD-477): played segments filled, the current one filled to `now` (blue), knob at `now`; names under on screen are numbered («1 The river», «2 The square»); the label over the left end «0:21 / 0:55»; segments grow on hover/drag (motion = skin). → `Segment` carries `Index`, `Name`, `Fill` (0..1); knob x = `XAt(t)`.
- Audio picture (R3·2 `m6_au_carousel`, MD-92): carousel shows dots = picture index; «Video» = a silent video under the narration. → `PictureIndexAt` beside `PictureAt`.
- Animate (R6·3, R7·3 `m10_a_play`): the first chosen and playing, Animate in Selected, page stays on the item; rows say «loops» / «plays once» (from `Loops`); a one-shot ends on «Again». → `Opened` carries `AnimateSelected`.

## Duplication audit (one home)
- Loop: two today → one `MediaPlayback` (merge step 2; `CardSoundCoordinator` deleted). One home confirmed after: `Media/Runtime/Playback/MediaPlayback.cs`.
- Time label: `AudioTimeRule.Format` (existing, reused); no new formatter.
- Chapter reading: `ChapterRule` (moved) is the one; `SegmentBarRule` sits over its `Chapter` list, never re-sorts.
- `SegmentBarRule`, `AudioPictureRule`, `AnimationViewRule`, `MediaPlayback`: nada encontrado (`git grep -n "class SegmentBarRule\|class AudioPictureRule\|class AnimationViewRule\|class MediaPlayback\b"` under Framework: none; `ctx.py Media --focus Runtime/Rules` lists none).
- Name clashes checked: `Segment` exists nested in `ShowTarget` and `ProgressMapNavView`; `Card`∩`Media` type names = only nested ones (Event, Place, Result, State, Step). New types nested in their rules (`SegmentBarRule.Segment`, `AudioPictureRule.Picture`, `AnimationViewRule.Opened`).

## Steps
### 1 · The move only (no behaviour change)
- WHAT: `git mv` (.cs + .meta, GUIDs kept), namespace `TileStories.Card` → `TileStories.Media`, names kept (Q6 answered):
  | from | to |
  |---|---|
  | Card/Runtime/Video/CardVideoService.cs, ICardVideo.cs, IVideoOutput.cs, UnityVideoOutput.cs | Media/Runtime/Playback/ |
  | Card/Runtime/Audio/CardAudioService.cs, ICardAudio.cs | Media/Runtime/Playback/ |
  | Card/Runtime/Audio/Screen/CardAudioPlayer.cs (GUID cc45534f…: `git grep` = only its .meta; no scene/prefab holds it, added by `CardOwners.ComponentOn`) | Media/Runtime/Playback/ |
  | Card/Runtime/Rules/Video/ChapterRule.cs, Rules/Blocks/TimeCodeRule.cs, Rules/Audio/MiniPlayerRule.cs, AudioSwitchRule.cs | Media/Runtime/Rules/ |
  | Card/Runtime/Audio/ClipLengthReader.cs | **stays** (see [!]) |
  - Empty folders removed with their .meta: `Card/Runtime/Rules/Audio/`, `Card/Runtime/Rules/Video/`. `Card/Runtime/Video/` keeps `Screen/` (CardVideoPlayer stays, Q2) and CardSoundCoordinator until step 2.
  - New folder `Media/Runtime/Playback/` (+ .meta); `tools/notes.tsv`: moved paths + the folder line (ctx descriptions).
- `AudioSwitchRule.Decide(bool queue, bool playing)`; `CardAudioService(..., Func<bool> queue)`. The string → bool mapping has ONE home in Card: `CardOptions.QueuesAudio(string mode) => mode == AudioQueue` (CardConfigData.cs, Data). Callers: `CardOwners.ForWall`, `CardGalleryHarness` (`() => CardOptions.QueuesAudio(AudioMode)`), the five fixtures' SetUp readers (Q1).
- `using TileStories.Media;` added where a moved type is named in code (~40 files: Card runtime/views/tests, `Card/Dev`, `DevTools/Device/MediaSpike*`, `PoiEditor/Editor/DetailCard` ×2, `Services/Tests/{EditMode/AudioRulesTests, PlayMode/MediaSpikeSceneTests}`); comment-only mentions (Services/Runtime/Audio ×3, CardConfigData) untouched. **`CardMiniFace.cs` names `ICardAudio`/`CardAudioState` in code: it needs the one using line** (Q4).
- Accept: compiles; Card audio/video EditMode + the PlayMode guard list green with unchanged assertions.
### 2 · The merge
- `Media/Runtime/Playback/MediaPlayback.cs` (plain C#, `IDisposable`): `Play(IMediaPlayer)`, `Release`, `Playing`, `event Changed`; body = today's `MediaService.Evaluate` moved verbatim (voice pause/resume MD-506/527). One addition: an early return when no player's `Playing` moved (`Was == Now` for all) — same decisions, no per-tick allocation (the audio raises Changed every frame).
- `MediaService`: `public MediaPlayback Playback { get; } = new()`; `Play/Release/Playing` delegate; `PlaybackChanged` add/remove → `Playback.Changed`; `OnDestroy` → `Playback.Dispose()`. Callers unchanged (AppMediaHost, tests).
- Owners as players on themselves (no clash: `Changed`, `Pause`, `Resume` already match): `CardAudioService : ICardAudio, IMediaPlayer` (`Playing => State == Playing`, `IsVideo => false`); `CardVideoService : ICardVideo, IMediaPlayer` (`Playing => State == Playing && !PlayingLoop`, `IsVideo => true`) — exactly the coordinator's two readings.
- `CardOwners`: takes a `MediaPlayback` (ForWall: `wall != null ? MediaService.Of(wall).Playback : new MediaPlayback()`); `UseAudio/UseVideo` → `Release(old)` + `Play(new)`; `JoinTheTwoPlayers` + `_sound` gone. `CardGalleryHarness`: its own `new MediaPlayback()`, plays both. `CardVideoRulesTests` SetUp/TearDown: `_playback = new MediaPlayback(); Play(_audio); Play(_video)` / `Dispose()` (Q1).
- Delete `Card/Runtime/Video/CardSoundCoordinator.cs` + .meta; comments naming it (CardAudioService :44, CardVideoService :13, PlaybackRule :8, CardVideoRulesTests :12, notes.tsv :199) reworded → `git grep CardSoundCoordinator -- TileStories tools` = none.
- `PlaybackRule.Decide` + `Step` (the two-player form) lose their last caller (Q5).
- Tests new `MediaPlaybackTests` (Media/Tests/EditMode): two players → the one that starts pauses the other (video wins a tie); voice pauses + resumes only what it paused; Release mid-play stops listening (no pause after); a harness `MediaPlayback` without any `MediaService`; the card owners' real services over Manual outputs in one loop; no UnityEngine.Object field (reflection: `RulePurityTests` scans only Rules/ and *Rule names, so purity is pinned here).
- **Planted break:** `MediaPlayback` skips the `PlaybackRule.Pause` loop → `MediaPlaybackTests.TwoPlayers_…` + `CardVideoRulesTests` sound case red, seen once; restored; green.
### 3 · The three rules (`Media/Runtime/Rules/`, pure)
- `SegmentBarRule` (MD-557): `Layout(IReadOnlyList<ChapterRule.Chapter> chapters, float duration, float width, float gap = 3f, float now = 0f)` → `Segment {X, Width, Current, Index (1-based), Name, Fill}`; no chapters = one unnamed whole-width segment; duration 0 = none; chapters at/after the duration cut; first chapter after 0 → a leading unnamed segment (Q7); `NamesFit(segments, measure)` all-or-none on «n name»; `Hit(segments, x, duration)` → (chapter, time) (a gap goes to the nearer segment; x clamped); `XAt(segments, t, duration)` (the knob); `Label(now, duration, touchedName, touchedAgo)` → «0:21 / 0:55» via `AudioTimeRule.Format`, or the name while `touchedAgo < 1 s`.
  - Takes `ChapterRule.Chapter`, not `MediaChapter` (brief shape): words (`List<ScopeCell>`) are resolved by the caller, ChapterRule stays the one chapter reading; a seconds overload `ChapterRule.From(IReadOnlyList<(float At, string Label)>, length)` added for records (existing cases untouched).
- `AudioPictureRule` (MD-558): `Of(MediaRecord)` → Effect · Image · Carousel · Video ("" / unknown = Effect; Image/Carousel with no picture = Effect; Video with no `picture[0]` = Effect); `PictureAt(record, t)` + `PictureIndexAt(record, t, chapters)` (picture = chapter index clamped to the last picture; no chapters = time split evenly; Q7); `EffectMoves(reduceMotion)`.
- `AnimationViewRule` (MD-559): `OnAnimate(animations, playsFirst, scrollsToList)` → `Opened {Playing, KindRowAnimation, ScrollToList, AnimateSelected}` (author order; none = nothing opens); `Loops(recordLoops, lookRepeats?)` ("on"/"off" win; "" = look; look null = true); `ShowsAgain(loops, ended)`.
- Tests: `SegmentBarRuleTests` (300 pt example → 112.2 · 101.6 · 80.2, second Current; empty, zero duration, cut, leading gap, Hit in a gap, Label 0.9 s / 1.0 s, NamesFit all-or-none), `AudioPictureRuleTests` (`PictureAt(bells, 80)` = bells-2.jpg; empty cases), `AnimationViewRuleTests` (`Loops("", null)` = true, `Loops("off", true)` = false; plays_first off; scroll off; Again).
### 4 · The two rows (MD-560)
- `MediaKitRows`: `[EditorRow(AppPrefix + "animate-scrolls-to-list")]` + `[EditorRow(WallChanges + "animate-scrolls-to-list")]` → `Choice(..., "animate.scroll_to_list", ...)`, the pattern of PlaysFirst (existe: `MediaKitRows.Choice`).
- `EditorIndex.json`: `app.design-system.media-kit.animate-scrolls-to-list` «Scrolls to the list» under «Plays the first at once» (data `D.app.media.animate.scroll_to_list`, On/Off, help «Animate scrolls the panel to the list of animations. Empty: On.», mark MD-153/MD-560) + `places.the-wall.the-wall-s-media.changes-animate-scrolls-to-list` «Animate > Scrolls to the list»; `python proj_guides/_6.1_Editor_Index/render_index.py`.
- Live: `LivePlayModeMediaApplier` pushes the whole app/media.json + media-kit.json (existe) → `LiveSyncFieldMatrixTests` checked; a row or a reason added only if it lists kit fields.
- Tests: `MediaKitRowsTests.ScrollsToTheList_OnUntilSet_WritesOnlyItsField_OneUndo_TheWallInherits_ResetInherits` (real window, PoiEditorWindowHost) + `[Explicit] PrintWalk_AnimateRows_DarkSkin_DefaultAnd620` (as the item-page print walk).
### 5 · The whole filter; XML copied after each run.

## Visual walk (Editor only; dark skin; default width + 620 pt; `GrabPixels`; `TestEvidence/U-MD7a/`)
1. 1.2.12 › Animate: «Scrolls to the list» under «Plays the first at once», On greyed as the framework's. [yes/no]
2. Off writes only `animate.scroll_to_list "off"` (file diff); «Own · Reset»; one Undo removes it. [yes/no]
3. 3.1.8 This wall changes: «Animate > Scrolls to the list», inherits · the App tab. [yes/no]
4. 620 pt: no clipped label; (i) column aligned. [yes/no]
- Engine-only otherwise: card audio/video look must not change (step 1-2 guard = the PlayMode fixtures, unchanged).

## Tests (feature tier only; no CORE/FULL; heavy lock, ≥ 1.5 GB, Preflight, log watcher, XML copied)
- EditMode run A (after step 1): `CardVideoRulesTests, CardAudioServiceTests, AudioMediaTests, VideoMediaTests, AudioRulesTests, PlaybackRuleTests, MediaServiceTests, BlockKindRoundTripTests, ExpandableBlocksTests, BlockBindContextTests, AssemblyLevelTests, DomainShapeTests, StaticStateGuardTests`.
- PlayMode guard (after step 1, again after step 2; parts ≤ 15 min, alone): `PoiCardAudioSceneTests, PoiCardVideoSceneTests, PoiCardRealAudioTests, PoiCardRealVideoTests, CardAudioGalleryTests, CardVideoGalleryTests, MediaServiceSceneTests` + Mini users (`MiniProbe`: same three audio fixtures) (+ `MediaSpikeSceneTests`, Q8).
- EditMode run B (steps 2-4): run A + `MediaPlaybackTests, SegmentBarRuleTests, AudioPictureRuleTests, AnimationViewRuleTests, MediaKitRowsTests, MediaKitRuleTests, RulePurityTests, EditorRowBindingTests, LiveSyncFieldMatrixTests`.
- Planted break: step 2, one run of `MediaPlaybackTests` + `CardVideoRulesTests`.
- Known reds not mine (confirm unchanged only if they ride a named run): NavBar `StickyActionShown`, `TheDefaultBar_Floats`; Card nav `ALiveEdit`, `ASwitchToAnotherPoint`, `AFamilyOfOne`.

## Five answers
- Replaces/sits beside: `CardSoundCoordinator` deleted (merged into `MediaPlayback`); `MediaService` loop moved (delegates); 10 files migrated; ClipLengthReader, CardVideoPlayer, CardAudioCoordinator, CardMiniFace stay in Card.
- Ambiguous: ClipLengthReader (cannot move); «Animation view» vs «Animate» group; «unchanged cases» vs the bool reader (SetUp lines change); `Segment` over `MediaChapter` vs `ChapterRule.Chapter`.
- Developer sees first: nothing changes on screen; in the Editor 1.2.12 › Animate gains «Scrolls to the list» (On, framework).
- Not testable here: the rules' looks (U-MD7b); the shared loop between a card audio and a Media item player on the real wall until U-MD7b registers item players (tested in EditMode only).
- Missing: chapter → carousel picture mapping and the leading segment were undecided (Q7, proposed MD-561/562); a «repeats» on the look (U-MD9).

## Questions (recommendation taken unless the Architect says otherwise)
1. **Fixture plumbing lines.** The bool reader and the deleted coordinator change SetUp lines (5 fixtures' `CardAudioService` reader, `CardVideoRulesTests` SetUp/TearDown) and `AudioRulesTests`' `Decide` arguments (null/"nonsense" become `CardOptions.QueuesAudio(null/"nonsense")`). Every assertion and expected value stays. Rec: accept as «using-level» changes; report the diff.
2. **CardVideoPlayer** (26 lines, the video twin of CardAudioPlayer) is not in MD-556's list. Rec: follow MD-556 (stays in Card) now; symmetry move is a later cleanup if wanted.
3. **Group name.** Rec: the new row joins the existing «Animate» group; no rename (U-MD9 may rename to «Animation view»).
4. **CardMiniFace.cs** must gain `using TileStories.Media;` (it names `ICardAudio`, `CardAudioState`). Its git status «M» is line endings only (`git diff --stat` empty). Rec: add that one line at step 1 if its content diff is still empty, keeping its line endings, committed by path; if it has content changes by then → stop and report.
5. **`PlaybackRule.Decide` + `Step`** lose their last production caller. Rec: keep them this round (brief: PlaybackRuleTests unchanged), comment reworded; drop in the next code-health cleanup.
6. **Proposed new lines** (media.md, next free MD-561): MD-561 «a segment bar whose first chapter starts after 0 opens with an unnamed segment (no chapter, `IndexAt` −1)»; MD-562 «carousel picture = the chapter's index clamped to the last picture; no chapters = the length split evenly; Video with no picture = Effect»; MD-563 «ClipLengthReader stays in Card (card block reader)»; MD-564 «string → bool of `audio_when_another_starts` = `CardOptions.QueuesAudio`». Rec: I append them on GO (the lead may renumber).
7. (= the mapping lines MD-561/562 in 6; cited as Q7 above.)
8. **`MediaSpikeSceneTests`** (Services PlayMode) gains the using: rec. add it to the PlayMode guard (one fixture, device-free rig).

## Done
- XML green (unchanged assertions) · new fixtures green · planted break red once · 4 walk yes · `git grep CardSoundCoordinator -- TileStories tools` = none · LivingRoom `Data/` clean · commit by path + `git update-ref refs/heads/master HEAD`.
