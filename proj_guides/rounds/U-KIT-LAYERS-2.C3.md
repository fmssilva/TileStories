# U-KIT-LAYERS-2 · slice C3 (Media + Wall + WallTime + Apps) — code only, no Unity, not committed
Input: `U-KIT-LAYERS.audit-clients.md` Media 1-10, Wall 1-15, WallTime 1-3, Apps 1, domain demo `Wall/Dev`; `U-KIT-LAYERS.audit-kit.md` has no line in these folders. Round §1-§3 items: none live in these folders (all kit / demo pages).
Status (newest on top):
- 03:50 · wave 3: FloatingVideo + VideoPiece on `TsMediaFrame.Video`, AudioPiece dots drop OnScrim; compile.py Media, Wall, WallTime 0 errors (one at a time) · next: report
- 03:20 · wave 2: swapped to K2/K1 roles (below); compile.py Media, Wall, WallTime 0 errors each (Tests.Runtime: blocked by another slice's concurrent compile.py temp csproj, not C# errors) · next: report
- 02:45 · fixes done, `compile.py Media Wall WallTime Tests.Runtime Editor.Tests LivingRoom` 0 errors (DevTools red only from K3's ComponentGalleryLevel4.cs:68-69, in progress); kit_lint: my only new reds = 3 × time-control class (see K0 below) · next: none, report
- 02:25 · Media 1,4-7, Wall 11,14, WallTime 2, Wall/Dev demos done · next compile, findings
- 02:00 · started

## Changes (file:line · before → kit part used)
1. `Media/Runtime/Page/TimeRows.cs:61,85-89` (audit Media 1) · pill kind `"outline"` (speed) / `"glass"` by code, on = kind swap to `"outline"` → `Act = TsButton.SecondaryAct`, on = the kit's checked state (`Toggle` + `Strong`), no kind string. md-03 «on = outlined pill» is overridden by THE look rule (29 Dez, newer): the kit's checked look shows it. Test `Media/Tests/EditMode/TimeRowsTests.cs:58` now asserts the act, not `"outline"`.
2. `Media/Runtime/Page/MediaItemPanel.cs:347` (Media 4) · `TsMediaFrame.Thumb(thumb, "m", false)` → `TsMediaFrame.Thumb(thumb)` (radius m is the default; the ground sits under a scale-and-crop picture, unseen).
3. `Media/Runtime/Page/MediaGalleryPage.cs:563,575` (Media 5) · `WallDot.Size = "s" / "m"` by density → removed; the tile's dot is the kit default (m). If dense grids want the small dot, TsMediaGrid.Dense owns it (K2).
4. `Media/Runtime/Page/MediaTileView.cs:35` (Media 6) · `MediaTileView(string size = "m")` → `MediaTileView()`; the old `(string size)` overload kept `[Obsolete]` and ignores the size (name used by C1 `Card/Runtime/Blocks/Media/MediaPreviewView.cs:191 new MediaTileView("s")`, audit Card 15): delete the overload once C1 drops the "s".
5. `Media/Runtime/Page/Pieces/VideoPiece.cs:17,34,52-57` (Media 7) · raw `Image` frame → a stage layer `VisualElement` (cover) painted through `TsMediaFrame.Show` (RenderTexture via `Background.FromRenderTexture`, set only when the texture changes). Public `Frame` is now `VisualElement` (no reader of `.image` found).
6. `Wall/Runtime/Panel/World/WorldLayer.cs:18` (Wall 11) · `const double Gap = 8` → `static double Gap => KitTheme.Number(WorldPiece.GapToken)` (`--ts-space-2`, the same token WorldPiece already reads). `KeyStepPt 8` kept: a cache-key rounding step, not a look.
7. `Wall/Runtime/Selection/SelectionHighlightController.cs:17` (Wall 14) · `DefaultFade 0.15f` → `--ts-duration-fade` (0.2 s, the kit's fade). Timing +0.05 s on a result-set change.
8. `WallTime/Runtime/Control/Screen/TimeControl.uss`, `TimeControlView.cs:77-91,171` (WallTime 2) · domain classes in the kit prefix `ts-time*` → `time-control*` (element names `ts-time-*` kept: tests find them by name). `TimeControlView.cs:227` dead class `ts-time__chip--quiet` (no rule) dropped; As painted at home = the kit's off state (`SetEnabled(false)`, already there). Test `WallTime/Tests/PlayMode/TimeControlSceneTests.cs:97` asserts `!enabledSelf`.
9. `Wall/Dev/WallPanelDemo.cs:17,36-40,46-62,84-89` (demo, audit «Domain demo folders») · raw `ScrollView` → `TsScroll`; raw `Image` hero → `TsMediaFrame`; paddings/gaps 20/16/8/4 → `--ts-space-5/4/2/1` (20 → 24: no 20 token). Literal «No place with a card» kept (Dev words, not visitor).
10. `Wall/Dev/WorldStatesDemo.cs:606-609` (demo) · dock 3 % / 2 % / 0.02 → `WorldLayer.Gap` (`--ts-space-2`).

## Wave 2 (30 Dec 03h) — kit roles from `.K1.md` / `.K2.md` swapped in
11. `Media/Runtime/Page/MediaItemPage.cs:502,515,522` · `TsCommandRows.TimeRowClass/KeyClass` by hand → `TsCommandRows.TimeRow(KindRow)`, `TsCommandRows.Key(key)` (Media 2).
12. `Media/Runtime/Page/TimeRows.cs:75-77` · `KeyClass` + `MainKeyClass` → `TsCommandRows.Key(button, key.Main)` (Media 2).
13. `Media/Runtime/Page/Pieces/AnimationOverlay.cs:98,101,105` · Key/Grow/Time classes → `TsCommandRows.Key`, `.Grow`, `.TimeWords` (Media 2).
14. `Media/Runtime/Page/MediaItemPanel.cs:65-72,96,263,281-288,319` · TsItemPanel inner classes → `TsItemPanel.FirstLine/Heading/Feature/Chapter/Heading(…, "heading")/TranscriptLine/Light`; own `Text(name, role, cls)` helper → `Placed(TsText)` (display none + add); invite `Card` → `TsItemPanel.Card(name, picture, eyebrow, line, action)` (own thumb + words code gone) (Media 3, 4).
15. `Media/Runtime/Page/Pieces/VideoPiece.cs:28`, `AudioPiece.cs:35-36` · `TsMediaFrame.Letterbox / LetterboxSoft` → `TsStage.Piece(root, TsStage.Video | Audio | AudioEffect)` (Media 8).
16. `Media/Runtime/Page/Pieces/PicturePiece.cs:34` · `Flush = true` → dropped, `TsStage.Frame` makes it flush.
17. `Media/Runtime/Page/Pieces/ModelPiece.cs:277`, `PanoramaPiece.cs:198` · `schedule.Execute(Step).Every(16)` → `TsClock.Tick(Root, Step)` (Media 9, the clock; `EaseShare` waits on K0 token `--ts-motion-ease-share`).
18. `Media/Runtime/Page/MediaTileMotion.cs:13,90` · own `TickMs = 33` → `TsClock.Tick(tile.Root, …, paint: true)` (delta from `Time.unscaledTime`).
- `TsTopBar.SetLook`: no caller in C3 folders.
- Still waiting (no kit door yet): `TsFloatPlayer` video face — K2 only proposed `TsMediaFrame.Video(Texture)`; `TsFloatPlayer.cs:25` is still a raw `Image` and `FloatingVideo.cs:77` writes `Frame.image`. When the door lands: `VideoPiece.Show` (my wave-1 `TsMediaFrame.Show` + `Background.FromRenderTexture` lines) and `FloatingVideo.cs:77` both call it.
- New kit_lint §28 hits in C3 files (K0's rules), not fixable here: `AudioPiece.cs:115` `new TsDots(count, 0, "round") { OnScrim = true }` dots on the carousel picture → K2 door: `TsStage.Foot(dots)` puts the dots' on-picture form (removing the picks would leave the dots unreadable on the picture); `ModelPiece.cs:67` `StageSolid` → developer (open print decision); `OnTapView.cs:104` + `OnTapScrimRule.cs:24` mode branch → K1 agreed it is a contrast rule (K1 wave 2): K0 allowance needed.

## Wave 3 (K2 «Wave 3 doors»)
19. `Media/Runtime/Page/Pieces/FloatingVideo.cs:19,77` · `Image Frame` + `Frame.image = …` → `VisualElement Frame` (TsFloatPlayer's) + `TsMediaFrame.Video(Frame, _video.HasFrame ? _video.Texture : null, poster)` (poster kept in `_poster`: shown until the first frame).
20. `Media/Runtime/Page/Pieces/VideoPiece.cs:49-56` · my wave-1 Show/Background/display lines → `TsMediaFrame.Video(Frame, frame)` (the poster is its own layer here).
21. `Media/Runtime/Page/Pieces/AudioPiece.cs:115` · `OnScrim = true` dropped (TsStage.Foot gives the on-picture form). The `"round"` shape argument stays: no door yet (K2: dots in a stage foot could take round too).
- Kept: `ModelPiece.cs:67` StageSolid (his open decision, K0 AUDIT_WAITING); OnTap scrim mode branch (K0 allowance, contrast rule).

## For K0 (shared files)
- kit_lint §9 now flags `.time-control`, `.time-control-entry`, `.time-control-root` (layout only: where the kit chip and panel sit) as new domain UI classes. Needs the round line «New UI class allowed: time-control, time-control-entry, time-control-root (layout only, until K5's floating control dock)», same as C2's `guide-cap/guide-root`. Or revert to `ts-time*` (then checklist 36 stays broken).
- `Services/Tests/EditMode/ThemeTokenGuardTests.cs:223` counts `WallPanel.uss` (2, A12): unchanged, see Wall 1 below.

## Not fixed: needs a kit door / token / decision (owner · what exactly)
- (done wave 2, 11-13) Media 2 · `MediaItemPage.cs:502,515,522`, `TimeRows.cs:75,77`, `AnimationOverlay.cs:98-105` put `TsCommandRows.KeyClass/MainKeyClass/TimeRowClass/GrowClass/TimeClass` by hand · K2: a door `TsCommandRows.AddKey(VisualElement key, bool main = false)` + `TimeRow(bool on)` (and `Grow`/`Time` slots), then C3 swaps.
- (done wave 2, 14) Media 3 · `MediaItemPanel.cs:65-72,97,265,283,290` TsItemPanel inner classes (First, Heading, Feature, Chapter, Line, Lit) · K2: doors `TsItemPanel.FirstLine()/Heading()/Feature()/Chapter()/TranscriptLine(text)/Light(line,on)`.
- (done wave 2, 14) Media 4 (rest) · invite card: `TsItemPanel.Card` should take the picture and build its own thumb + eyebrow/body words (K2); C3 then passes content only.
- (done wave 2, 15) Media 8 · `VideoPiece.cs:28`, `AudioPiece.cs:36` pick `TsMediaFrame.Letterbox / LetterboxSoft` · K2: the stage owns its ground by piece kind (e.g. `TsStage.Piece(root, TsStage.Video)`); `LetterboxSoft` for an audio effect picture is a look pick with no decision found.
- Media 9 · `ModelPiece.cs:20-21,277-283`, `PanoramaPiece.cs:198-204` own 16 ms ease (`EaseShare 0.25`) · K1 token `--ts-motion-ease-share` (or a kit glide for a value); gated by `UiMotion.Plays` already. `DegreesPerUnit 0.3` is a gesture ratio, not a look.
- Media 10 + doubtful · `ModelPiece.cs:67` `StageSolid` from `item.stage_3d` = an App-tab row (MD-614, W3-1), not wall data; `ts-media-stage--solid` is his open print decision (round file). Kept.
- (done wave 2, 16) `PicturePiece.cs:34` `TsMediaFrame { Flush = true }` inside `TsStage.Frame` · K2: the stage frame implies flush (no caller flag).
- Wall 1 · `Wall/Runtime/Panel/World/WallPanel.uss:2-4` local `--ts-wall-panel-line/-halo` on `.ts-wall-panel` (same pair as kit `PlaceFloat.uss:3-6`) · K1/K0: move the `.ts-wall-panel` rule into the kit sheet and drop `WallPanel.uss` from `TileStoriesTheme.tss` (shared). `WallPanelView.cs:26-27,290` reads it through `customStyle`, which needs a rule on the element.
- Wall 2-6 (marker colours, HSV shades, halo/ripple pulses, uGUI world markers, per-wall marker colours in data) · Markers v6 (U-MARK-SIZE etc.; D13/D14 per-wall look data → developer).
- Wall 7 · `WallLifeLooks.cs:29` colour «243,230,200» · Wall life (U-LIFE-KIT) token.
- Wall 8 · `OnTapScrimRule.KindOf(mode)` dark → deep / light → paper: kinds come from `OnTapDecl.Ramp` (the decl), the branch picks the contrast ground for the words, a contrast rule, not a colour; kept. Per-look token only if K1 wants one.
- Wall 9 · `OnTapView.cs:17-18` MinScale .92 / BunchMinScale .78 (WP-42 touch floor), `OnTapHost.cs:18` PartMaxPx 12 · K1 tokens.
- Wall 10 · `PlaceWorldGroup.cs:43` Room 1.15 / MarkerRing 1.18 / DiscShare .66 (show-frame size round a marker) · K1 tokens.
- Wall 12-13 · `WorldLineView.cs:73,112` own `Sprites/Default` line material; `PictureQuadContent.cs:286,355-380` own shadow material + ramp .55 · TsLight (K1).
- Wall 15 / AppShell 4 · `ArStatus.uss:4` `width: 94%` · K1 one bar-width token (also `Main.uss:13`, C2).
- Wall doubtful · `OnTapComposeRule.cs:70-133` compose presets/recipes naming looks in the wall's runtime · Architect: allowed only as the App tab On tap option sheet choosing one default.
- WallTime 1 · `TimeControl.uss:14,21` bottom 132/120 px dodging the bottom bar · K5 live dock room (no kit measure exists; `PathListView.BottomRoom` is the path list's own).
- WallTime 3 · own UIDocument root + floating TsPanel · K5 floating control dock (missing L5 part).
- Apps 1 · `Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs:79` shapes = default `new TsPanel` inside the card block: with K's «flat glass inside a glass shows no face» the shapes may print invisible · K3/K5 round shape part (U-KIT-SKELETONS); print it first at close.
- Earlier C3 opens still standing: ArStatusPanelView head → TsPanel.Head (eyebrow + lead badge), TsNotice `Compact`; PanoramaPiece compass tile (TsMiniPlan); AudioPiece pulse .21/.06; PlacePresenceRule ghost .3 / faded .45; TimeLoupeRule sizes; WallPanelView reset ratios; ModelPiece part colours not repainted on a look change.

## For the Unity close (tests / prints)
- Prints: media item time row (speed + CC pills: secondary act; CC on = kit checked look, was outlined), dense gallery wall dot (now m), invite card thumb, video frame on the stage (a VisualElement now), time control (As painted at home off), Wall/Dev demo card (TsMediaFrame hero, 24 px side pad), WorldStates demo dock (8 px edges), size comparison shapes.
- Tests touched: `TimeRowsTests` (EditMode), `TimeControlSceneTests.Sweep…:97` (PlayMode). Run with `MediaItemTimeSceneTests`, `MediaGallerySceneTests`, `WallPanelSceneTests`, `WorldStackSceneTests`, `WorldArrangeSceneTests` (WorldLayer.Gap now from the token), `LivingRoomBlocksTests`.
- C1 must drop `new MediaTileView("s")` (`MediaPreviewView.cs:191`), then delete the obsolete overload.

## Files changed (under TileStories/Assets/Framework)
Media/Runtime/Page/TimeRows.cs · Media/Runtime/Page/MediaItemPanel.cs · Media/Runtime/Page/MediaGalleryPage.cs · Media/Runtime/Page/MediaTileView.cs · Media/Runtime/Page/Pieces/VideoPiece.cs · Media/Tests/EditMode/TimeRowsTests.cs · Wall/Runtime/Panel/World/WorldLayer.cs · Wall/Runtime/Selection/SelectionHighlightController.cs · Wall/Dev/WallPanelDemo.cs · Wall/Dev/WorldStatesDemo.cs · WallTime/Runtime/Control/Screen/TimeControl.uss · WallTime/Runtime/Control/Screen/TimeControlView.cs · WallTime/Tests/PlayMode/TimeControlSceneTests.cs
