# U-MD6a plan · Média · item page engine (worker, STEP 1)
Plan only: no code, no Unity run yet. Brief: `U-MD6a_go.md`. Read: Refresh, `__AI_worker.md`, brief whole, `U-MD6.md` (+ Update 12 Dec / (5)), `_ledger.md`, `media.md` whole (1-569; MD-531..543 = MD20, read, not touched), `U-MD16a_go.md`, `U-MD8a_go.md`, `md2_media.html` MD18/MD19 sections + prints (md18_rec_m3d, md18_nf1, md19_stack, md19_history), skills editor-rows · visual-check · unity-playmode-fixture · unity-test-run · round-close, the three ctx outputs.

**ctx alert (verbatim, Media):** «Media over its 70000-char cap at full detail; 11 compression step(s)».

## Base inventory (what the round starts from)
- `MediaService` (242 lines): `_stack` of `Level(Kind, Set, Item)`; `Open/Filter/Go/Back/Close`; `Play/Release/Evaluate` with `PlaybackRule.Pause`; static `FilesOf` (+ `ResetStaticState`). No trail, no link, no per-level state, no reader of `gallery.single_opens`.
- `IMediaPlayer {Playing, IsVideo, Changed, Pause()}`; one implementer: `MediaServiceTests.FakePlayer`. C# LangVersion 9.0 → default interface members compile.
- `PlaybackRule`: `Player(Was, Now, IsVideo)`, `Pause`, `Winner`, `Decide`. No voice.
- Kit: `MediaItemSettings {leaving, stage_3d, invitations, point_label}` (point_label data only, MD-433). No `full_controls_s`. `MediaKitRule.PickNumber` is int-only.
- `ZoomPanRule` + `struct ZoomPan` in `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (ns `TileStories.Card`).
- Show: `ShowTargetRegistry.Nearest` → `ShowNearest {Found, Missing, Why, Whole, Deepest}`; registry instance = `AppShowTargets.Current` (AppShell, L15, above Media).
- Events: feature `link` {open, missing} declared in `MediaRegistrations`; no emitter.

## ID checklist (applied / later block / [!])
- [x] Dev 12 dez (noite) · applied as decided: MD-514 → D (= MD-539) in `Crumb` data; MD-515 list data only (look = MD20/MD-540).
- [later U-MD6b] MD-42 · frame shape: engine part applied in `ItemFrameRule` (wide fills width); zoom-to-full look = skin.
- [x] MD-72 · `FullViewRule` + `item.full_controls_s` (1-3 s, default 2) + row; reduce motion = cut. Avatar fade = skin/U-MD15.
- [x] MD-101 (live part) · link to a page already open returns to it (trail loop-erase); `poi:` link closes the stack. Crumb part superseded (MD-136 → MD-514/539).
- [x] MD-114 · stack max 4 unchanged (`MediaDepthRule` untouched); a link replaces the top, never pushes; ✕ → origin.
- [later U-MD6b] MD-118 · `InviteBlocksRule` applied (engine); About blocks' look + `about[] {kind:"invite"}` rendering = skin. Note: kit has ONE `invitations` switch, MD-118 says «cada On» → see Q4.
- [x] MD-131 · single_opens read in `Open` (MD-525); default stays Off.
- [x] MD-226 · same page two places: the engine is place-free (rules take no place) → serves both; `PagePlace` untouched.
- [later U-MD10/U-MD6b] MD-229 · world item page = skin/world piece.
- [x] MD-230 / MD-254 · one list per kind (`KindCommandsRule` + `CommonSlotsRule`), Compose on all but 360. `WorldCommandsRule` reading them = U-MD10.
- [x] MD-233 · `SeeThroughRule` (50 % first, again = 100 %, ✓/piece tap/4 s idle → Button selected); state in `MediaItemState.SeeThrough`. `TsOrnament` slider = skin.
- [later U-MD6b] MD-243 · results table flows (Full in world, On the wall ✓) = skin/U-MD10.
- [later U-MD6b] MD-247 / 272 / 281 · item bar + head words; engine needs nothing new (list = `State.List`).
- [x] MD-286 · `FullViewRule` Shown at 0 s, Hidden after `controlsS`; layout = skin.
- [later U-MD6b/U-MD7] MD-303 · `MediaRecordsMove` run.
- [x] MD-321 · `ItemFrameRule` tall → stage height + `sides` blur fill; never black.
- [later U-MD7/U-MD15] MD-389 · Mini with media (look).
- [x] MD-409 · `Follow` uses `Nearest`; missing → `MediaMissing.Nearest`.
- [x] MD-433 · hold ends: `item.point_label` enters `Fields`/`Resolve` + row (MD-485/526).
- [x] MD-475 / 476 · ids only: kind row + 4 fixed slots, "" = empty place. Two floors/line/plate look = skin.
- [elsewhere] MD-478 · labels mode = App tab 1.2 Buttons (design).
- [x] MD-484 · `PointTapRule`: selected, Peek → Half, second tap closes to the stop before, entry tap = centre. Raised card + 300 ms scroll = skin.
- [x] MD-485 · `point_label` values entry (default) · controls · point · panel; row in 1.2.12 and 3.1.8.
- [later U-MD6b] MD-486 · crumb only when by link: data = `Crumb()` null unless current `ByLink`; look skin.
- [x] MD-488 / 490 / 509 (engine) · `MediaMissing {Target, Nearest, From}` on the item level; same in world (state is place-free); Guide no note = nothing coded. Coming soon element/V1 = skin (MD-489 [later U-MD6b]).
- [U-MD15] MD-491 / 499 / 500 / 501 / 503 / 505 / 507 / 508 / 510 · Guide places.
- [x] MD-506 · voice in `PlaybackRule` + `IMediaPlayer.IsVoice/Resume`; resume only what the voice paused; Animate/muted never count. Pill «Paused · Azu is talking» = skin.
- [elsewhere/U-MD6b] MD-511 · General rules (read only) text.
- [x] MD-513 (Media part) · voice slot ready; registration = U-MD15.
- [x] MD-514 → D / MD-539 · `Crumb() → {Root, Skipped, Previous}`; current never in it; Skipped = 0 when only start + previous; Previous == Root → Previous null (MD-539 «só o início»).
- [x] MD-515 / MD-540 (data) · `List()` newest first, `Here` flag on current, `Start` flag («Where you started»), `From` («from point 2», «The link came from»). Look = MD20/U-MD6b.
- [x] MD-516 · loop erase + the line's own state returns (point, panel stop, scroll, time; see [!] Q3).
- [!] MD-517 · applied except «cartão de outro POI» as a line: brief/MD-101/523 say a `poi:` link closes the stack (Close empties the trail) → brief wins; `card` kind kept in the enum for U-MD12. → Q2.
- [x] MD-518 · names never stored (skin reads by path).
- [x] MD-520..530 · this round's lines; each lands as listed in the brief («How the lines land»). MD-524 slots/commands, MD-525 single_opens, MD-526 point tap, MD-527 voice, MD-528 state, MD-529 four rules, MD-530 move (pinch/frame merges [later U-MD6b]).
- [x] MD-521 · name `MediaTrailRule` (verified: `MediaPathRule` = Services asset paths).
- [x] Dev 12 Dec binding · see what exists (audit below), dates n/a, dark-skin Editor prints, framework fields with defaults.
- [x] Architect 12 Dec · list look from MD20: engine only.
- [x] Architect answers (launch): On the wall only with `world.verb`; Animate on picture/3D only with ≥ 1 animation over it.

## Duplication audit per step
1. **Move ZoomPanRule** · existe: `Card/Runtime/Rules/Blocks/ZoomPanRule.cs` (+ `struct ZoomPan`). Users to get `using TileStories.Media;`: `HotspotImageBlockView`, `CardShowMark`, `ZoomPanSurface`, `ZoomImageBlockView`; tests `Card/Tests/EditMode/MediaRulesTests.cs` (case `ZoomPanRule_FitsWholeAtOne_…` moves), PlayMode `CardGalleryTests.Media.cs`, `PoiCardTapZoomTests.cs` (namespace import only, cases unchanged). `PinchRule.cs` = comment only. Card (L8) → Media (L7) is downward: allowed. Move with `git mv` (keeps .meta GUID).
2. **Rules** · nada encontrado for the 8 class names (`grep -rn "class (KindCommandsRule|CommonSlotsRule|MediaTrailRule|PointTapRule|SeeThroughRule|FullViewRule|ItemFrameRule|InviteBlocksRule|MediaItemState|MediaMissing)" Framework`). Related, reused not copied:
   - existe: `MediaKindsRule.KindOf`, `ModelTourRule.HasTour`, `MediaPointRule.All`, `SheetStopRule.Stop` (Peek/Half/Full names), `ZoomPanRule.FitSize` (ItemFrameRule contains with it).
   - existe (similar): `AppShell/Runtime/Rules/Router/RouterRule.cs` `RouterState.History` does the same loop-erase (IndexOf → RemoveRange) for app screens. Media cannot reference AppShell (L15); a shared pure history rule in Services would be a cross-domain cleanup → proposal only (Q6), not done.
   - existe (overlap): `Card/Runtime/Rules/Elements/ElementMediaRule.FrameAspect` (clamp 0.8..2, `WidestAspect` 2). `ItemFrameRule` uses the same 2:1 limit; merging (ElementMediaRule delegates to Media, as EquirectRule MD-458) = U-MD6b frame merge (MD-530). Not touched now.
   - existe (not a trail): `PageCrumbFitRule` (widths only, stays the crumb's fitter per MD-539), `TakeoverView`.
3. **Voice** · nada encontrado: a voice player kind (`grep -rn "IsVoice" Framework`). existe: `GuideVoicePlayer` Pause/Resume (future implementer, U-MD15); `CardAudioService.Resume`, `VideoPanel` (U-MD7 implementers). Default members `IsVoice => false` + `Resume()` → no Card/Guide file changes now.
4. **Service** · existe: `MediaService` stack, `MediaDepthRule`, `ShowTarget.Absolute`, `ShowTargetRegistry.Nearest`, `AppMetrics.Log`, `AppShowTargets.Current`. Registry seam: nada encontrado in Media; precedent `GuideActions.Targets = () => Current` → same pattern (Q1).
5. **Kit** · existe: `MediaItemSettings.point_label`, `MediaKitRule.Fields/Pick/PickNumber`, `MediaKitRows.Choice`, `Inherit.Number`, index rows at EditorIndex.json ~3839/3861 and ~10118/10140. nada encontrado: `full_controls_s`, float pick in `MediaKitRule` (`grep -n "float" MediaKitRule.cs`) → add `PickFloat` (−1 = inherit) beside `PickNumber`.

## Good details harvested from the history (engine-side)
- Kind row counts: «Parts · 4» = `parts.Count`, «Tour · 4» = stop count (md18_rec_m3d) → `KindCommandsRule` returns `(id, count)`.
- «Drag to turn» on 3D = hint on the media, not a command → not in the list.
- Trail line `From` = the source point/page path → «from point 2, the Torreão», «The link came from The royal procession · 2» (md19_history, md18_nf1).
- List: newest first, «You're here», start marked «Where you started» (MD-540).
- Return restores point, scroll, time (MD-516) → state carries scroll + time too (Q3).
- Trail empties on ✕ or leaving the place; never saved (MD-543).

## Design (what each piece does)
- **KindCommandsRule.Of(record)** → ordered `Command {Id, Count}`: picture [see_through]; then_now [slide_fade, see_through]; video [back_10, play, forward_10, captions if transcript]; audio [back_10, play, forward_10, words if transcript]; model [parts (Count = parts) if parts, tour (Count = stops) if `ModelTourRule.HasTour`]; panorama [turn_with_phone]; animation [play, style if styles]. Reads HasTour itself (one owner) instead of a `hasTour` parameter.
- **CommonSlotsRule.Of(record, animationsOver)** → 4 `Slot {Id, Count}` fixed order: animate (animation kind, or picture/model with N > 0; Count N) · compose (all but panorama) · on_the_wall (`world.verb` set) · full (`step_in` on panorama); missing = "". then_now/video/audio: no animate. `AnimationsOver(records, record)` counts animations whose `base.m` = the record id.
- **MediaTrailRule**: `Line {Path, Kind (gallery·item·dock_page·card), State (MediaItemState; null for gallery), ByLink, From}`; `Trail {Lines}` per service (never static). Ops: `Start`, `Visit(trail, line)` (same path → drop the lines after it, return its stored state; else append; > 20 → drop index 1), `Step` (‹), `Replace` (current line moves to another item without a new line: carousel `Go`), `Return(path)` (list tap), `Clear`, `Crumb`, `List`. Paths: gallery `<subject>/s:media` (wall = `wall`), item `<subject>/m:<key>`.
- **MediaService**:
  - `Level` gains `MediaItemState State`, `bool ByLink`; `MediaState.Missing`.
  - `Open`: stack empty → trail starts at this page; gallery with 1 record (after filter) and single_opens on → item level only. Opening an item from a gallery visits an item line.
  - `Go`: replaces the current item line (carousel is one page).
  - `Follow(path, here)`: as brief; `poi:<id>` alone → `Close()`; whole → replace top level (point from `d:`/`p:` into `State.Point`), line ByLink with `From = here`; missing → item level with `MediaMissing`. Logs `link open|missing`.
  - `Back()`: top level not the trail's current line (compose) → pop as today; ≥ 2 lines → `Step` (previous line = the level below → pop; else replace top with it + its state); else today's Back.
  - `Close()` clears the trail; `ClearTrail()` for leaving the place (caller U-MD6b/U-MD12).
  - Voice: `Player.IsVoice`; remembered set; resume on voice end.
- **PlaybackRule**: voice start pauses all media (visitor first: a media start by the visitor while the voice talks pauses the voice and clears the remembered set, DC-199); `ResumeAfterVoice` = only remembered, still paused, not touched since.
- **PointTapRule**, **SeeThroughRule**, **FullViewRule**, **ItemFrameRule**, **InviteBlocksRule**: as brief (stops = `SheetStopRule.Stop`, nullable for «before»).
- **MediaItemState** {Point, PanelStop (Stop?), StopBeforePoint, SeeThrough {Mode, Value, Selected}, FullShownAt, + PanelScroll, At (time s)} (Q3).

## Files
**Change:** `Media/Runtime/Service/MediaService.cs`, `IMediaPlayer.cs`, `MediaState.cs`; `Media/Runtime/Rules/PlaybackRule.cs`, `MediaKitRule.cs`; `Media/Runtime/Data/MediaKitData.cs`; `Media/Editor/MediaKitRows.cs`; `PoiEditor/EditorIndex.json` (+ `render_index.py` output); Card users of ZoomPanRule (`HotspotImageBlockView`, `CardShowMark`, `ZoomPanSurface`, `ZoomImageBlockView`: `using` only); `Card/Tests/EditMode/MediaRulesTests.cs` (case leaves); `Card/Tests/PlayMode/CardGalleryTests.Media.cs`, `PoiCardTapZoomTests.cs` (`using` only if they name the type); **extra (Q1):** `AppShell/Runtime/AppMediaHost.cs` (`MediaService.Targets = …`), `AppShell/Runtime/StaticState.cs` (reset entry); **extra:** `PoiEditor/Tests/EditMode/Data/defaults_pinned.json` (new field pinned, precedent MD-418).
**Move:** `Card/Runtime/Rules/Blocks/ZoomPanRule.cs(.meta)` → `Media/Runtime/Rules/ZoomPanRule.cs` (ns `TileStories.Media`).
**Create:** `Media/Runtime/Rules/{KindCommandsRule,CommonSlotsRule,MediaTrailRule,PointTapRule,SeeThroughRule,FullViewRule,ItemFrameRule,InviteBlocksRule}.cs`; `Media/Tests/EditMode/{KindCommandsRuleTests,CommonSlotsRuleTests,MediaTrailRuleTests,PointTapRuleTests,SeeThroughRuleTests,FullViewRuleTests,ItemFrameRuleTests,InviteBlocksRuleTests,ZoomPanRuleTests}.cs`.
**Not touched:** media.md (ticks only if Architect asks), developer's dirty files, LivingRoom data.

## Tests (namespaces checked on disk)
- New EditMode (ns `TileStories.Editor.Tests`): the nine fixtures above, with the brief's data examples + empty cases.
- Changed EditMode: `PlaybackRuleTests` (+ voice: pause, resume, visitor-paused stays, Animate ignored), `MediaServiceTests` (+ Follow whole/missing/poi, trail Back, Close clears, ClearTrail, single_opens on/off + filtered, per-level state returns, voice resume; old cases unchanged), `MediaKitRuleTests` (+ two fields, empty → entry/2), `MediaKitRowsTests` (+ two rows, real click via `PressForTest`), `MediaRulesTests` (ZoomPan case leaves), `DefaultsPinnedTests` (golden regenerated, one-field diff shown).
- Unchanged EditMode: `CarouselRuleTests`, `GalleryFilterRuleTests`, `MediaDepthRuleTests`, `MediaShowTargetsTests`, `ShowNearestTests`, `SheetStopRuleTests`, `AppStudyTests`.
- PlayMode (ns `TileStories.Tests`, unchanged): `CardGalleryTests`, `PoiCardTapZoomTests`, `MediaServiceSceneTests`.
- Guards: `RulePurityTests`, `AssemblyLevelTests`, `DomainShapeTests`, `EditorRowBindingTests`, `StaticStateGuardTests`, `LiveSyncFieldMatrixTests` (kit fields are outside its WallConfig matrix: reason noted if it asks).
- Planted break: `Visit` appends a returning page → `Trail_ReturnErasesLoop` red once; restore.
- Runs: heavy lock + owner.txt, ≥ 1.5 GB, Preflight, MCP run_tests by class filter, Editor-log `[TestRun] ended`, copy TestResults.xml each run. Order: step 1 (Card EditMode + 2 PlayMode), steps 2-4 (Media EditMode), step 5 (kit + guards), step 6 whole filter (EditMode then PlayMode, never parallel). No CORE/FULL.

## Visual walk (dark skin, default width + 620 pt)
1. 1.2.12 › Item page: «Point label» (Entry in the panel, greyed framework) + «Full screen commands» (2 s greyed).
2. Point label → Panel only: diff = only `item.point_label "panel"`; Own · Reset; one Undo removes it.
3. 3.1.8 This wall changes: same rows greyed «inherits · the App tab».
4. 620 pt: no clipped labels, (i) column aligned.
Then LivingRoom `Data/` git-clean after an Editor load + save.

## Five plan-gate answers
1. **Replaced / beside:** Back/Close gain the trail; ZoomPanRule changes home; nothing else replaced. Beside: RouterRule.History (same loop-erase, AppShell) and ElementMediaRule.FrameAspect (same 2:1) — kept, flagged.
2. **Ambiguities:** MD-517 card line vs poi-closes (Q2); state with scroll/time (Q3); invitations one switch (Q4); single_opens on filter (Q5); compose exists for invites (Q4).
3. **Fresh-state view:** new visitor, LivingRoom: no records, no item keys → nothing changes on screen; trail empty; kit resolves entry/2.
4. **Untestable acceptance here:** the look of crumb/list/Coming soon, voice pill, real voice player (U-MD15), real Resume on video/audio (U-MD7). Tested with fakes only.
5. **Missing:** a registry seam in Media (Q1); a float pick in MediaKitRule; defaults golden regeneration (not in the brief's list).

## Questions (recommendation first; I go on with it)
- **Q1 · Registry access for Follow.** Rec: static seam `MediaService.Targets` (`Func<ShowTargetRegistry>`) set in `AppMediaHost.Compose`, reset in `StaticState.cs` (precedent `GuideActions.Targets`). Two AppShell files beyond the brief's list. Alt: pass the registry into `Follow` (callers in U-MD6b/U-MD12 would carry it).
- **Q2 · MD-517 «cartão de outro POI» as a trail line vs MD-101/523 `poi:` closes.** Rec: brief's way (close + trail empties); `card` kind stays in the enum for U-MD12.
- **Q3 · MD-516 «ponto, scroll, tempo».** Rec: `MediaItemState` also holds `PanelScroll` and `At` (time), beyond MD-528's list; needs one new ID line (MD-531+ is MD20's: Architect numbers it).
- **Q4 · Invitations.** Kit has one `invitations` switch (MD-118 «cada On», packet listed three). Rec: keep one switch now; per-invite toggles = hidden ids parameter already in the rule. «Make it yours» needs `composeExists` (Album not built → false today) while `CommonSlotsRule` still shows the Compose slot (MD-524). Rec: keep both as decided.
- **Q5 · single_opens after a filter.** Index help says «gallery or its filter holds one item». Rec: `Open` as brief + `Filter` narrowing to 1 record pushes that item over the gallery (‹ returns to the gallery). Alt: Open only.
- **Q6 · RouterRule.History duplicate.** Rec: note only; a shared pure `HistoryRule` in Services later, with the developer's OK (cross-domain).

## Estimate
Opus, ~6-8 h of work, ~5 runs (all class-filtered).

## Update at STEP 2 (Architect)
- Q1-Q6 answered: Targets seam yes · poi: closes · state keeps PanelScroll + At (U-MD6a-Q3, number at commit) · one invitations switch · single_opens only when the gallery opens (index help fixed) · RouterRule.History note only.
- The path history is APP-WIDE (developer): no `MediaTrailRule`, no trail in Media. `Follow` raises `Followed(from, to, missing)` for the future AppShell history; Back/Close as today. Planted break moved to `CommonSlotsRule`.
