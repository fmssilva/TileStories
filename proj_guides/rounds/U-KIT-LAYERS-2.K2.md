# U-KIT-LAYERS-2 · K2 (kit L4-L5) · findings
Folders: `Ui/Components/{Balloon,Edge,Helpers,Lists,Media,Messages (L4 parts),Mini,Nav,Page,Show,Talk,Timeline (L4)}`, `Ui/Screens`, `Ui/Path`, `Ui/Packs`, `Ui/Effects`, `Ui/Motion/UiMotion.cs` (clock consts). Not mine: Theme, Surfaces (incl. TsSheet, TsPanelBar), Type, Buttons, Icons, Chips/Controls/Fields = K1; Dev/ComponentGallery = K3. Code only, no Unity, no prints. `compile.py TileStories.Services.Ui`: 0 errors. kit_lint: 3 problems, none in K2 files (Guide/WallTime domain classes).

## Status (newest on top)
- 03:40 · wave 3 done: doors below, my §28 lines cleared except 5 waiting on K0 tokens / his decision · compile Services.Ui 0 errors
- 02:55 · done: audit lines + §1 defects that live in my folders, K1 roles taken, OnPart, client doors (§ New roles) · next: report
- 02:20 · fixes in TsNotice, TsTopBar, TsDots, TsScrollPage, TsPointList, SubRowView, uss grounds, PathLineView, EdgeIndicator, clocks, TsNavBar, TsPictureLink, recorder veil
- 01:50 · started

## Changed (file · audit line / defect · what)
- `Messages/TsNotice.cs` · kit :173 · `AddAction(words, clicked, string act = TsButton.QuietAct)`: the act, mapped by `TsButton.KindOf`; callers passing "main" keep it; a system plate's acts stay neutral.
- `Effects/Celebrate/CelebrateEffect.cs` · :115 · `Weight = "role"` dropped (the default).
- `Packs/DownloadsView.cs` · :77 · act quiet (done) / secondary instead of kind text/tonal (tonal → the secondary act's glass).
- `Path/PathListView.cs` · :66 · Cancel = secondary act (was tonal); :112 clock → `UiMotion.FrameMs`.
- `Page/TsTopBar.cs` · :611/:674 · `Slot(icon, Action clicked = null)`: no size argument, the disc is Minor (the old default "s"); empty `SetDiscs` removed (no caller). New `WearSearchOverWorld(row)`.
- `Messages/TsDots.cs` + `Page/TsScrollPage.cs:50` · the pill (raised n1 glass) is the kit default; inside a glass the one-glass rule paints effect only; the count bold = role `caption-label` (no Weight); `OnScrim` = no face (AudioPiece unchanged). Fixes §1 «Hello dots read on a face» on the dots' side.
- `Page/TsScrollPage.cs:38`, `Nav/TsFilterPanel.cs:27` → K1 role `overline`; `Mini/TsMini.cs:134` → `gold-eyebrow`; `Nav/SubRowView.cs:153` → `key-caps`.
- `Page/TsPointList.cs:70` · `TsPanel("nested")` → `TsPanel()`.
- `Buttons/TsIconButton.cs` (Architect's call, K1 file) · new kit-only `internal bool OnPart` (the light disc step, set by the host part); `Light` is now read-only. `Page/TsChevron.cs:26`, `Nav/SubRowView.cs:328` use `OnPart`; SubRowView:253 `Form = FormChecked` → `Toggle = true`; the no-op `kind.Face = ""` removed.
- `Media/Media.uss:39,78,84,93,238,270`, `Page/Page.uss:107` · rule 26 · picture/frame/thumb/compare/itembar grounds `--ts-surface(-2)` → `--ts-clear`.
- `Edge/EdgeIndicatorView.cs:37` · `ContrastMin = UIAccessibility.MinRatioLargeTextOrUIComponent`.
- `Path/PathLineView.cs:207` · `MinTarget => KitTheme.Number("--ts-touch-target")` (48, the one token).
- `Motion/UiMotion.cs` · `FrameMs = 16, PaintMs = 33`, the kit's two clocks (K1's TsClock builds on them); used by TsNavBar:435, HelperBeacon:27, TsOpenRow:77, TsPlaceFloat:226, PathListView:112. Allowance in `TestKit/EditMode/Guards/KitUseAllowances.cs` (KeptNumbers, UiMotion.cs) so G-T stays green.
- §1 YD nav bar · `Nav/TsNavBar.cs` · the risen chosen disc and the lead (Hi) disc now clear the highest word under their seen width: their own and every neighbour's (`WordTop(index, left, disc, box)`), so a hidden chosen word or a crowded row can't put a neighbour's label under the disc.
- §1 demo_media PD · `Media/TsPictureLink.cs` · at rest it wears the open row's plate (`ComponentPicks.OpenRowPlate`, raised, its lines) instead of the flat one glass that read as a black pill.
- §1 Recorder · `Talk/TsVoiceRecorder.cs` · its veil carries `TsSurface.ChromeClass` (K0's chrome-over-content role c): the recorder over the guide panel's content takes the +0.25 glass step, so the blurred chips/avatar/status under it no longer read as ghosts. To check on the print: if still seen, the veil inside the panel's glass paints effect only (TsVolume.OnGlass, K1/K0) and needs to be counted as chrome over content there too.

## New roles / doors for the client slices (exact lines they replace)
- `TsTopBar.WearSearchOverWorld(row)` → `Find/Runtime/Screen/Search/SearchUIHost.cs:146-147` (both AddToClassList lines). `MainScreenHost.cs:466` (`_foot` OverWorld): no kit foot part yet → stays; proposal: a TsScreen dock/foot slot.
- `TsBubble.Thread` (role: a line of a conversation, the guide bubble's face) replaces `TsBubble.Flat` (removed) → `Guide/Runtime/Ask/Screen/GuidePanelView.cs:274` `bubble.Flat = true` → `bubble.Thread = true` (C2 must swap, else compile red).
- `TsEmptyState.Soon` (default true; false = no «soon» pill) → `Find/Runtime/Screen/Results/ResultsListView.cs:39-44`: `new TsEmptyState(title, line) { Soon = false }` + its `Actions`.
- `TsStage.Piece(root, TsStage.Video | Audio | AudioEffect, centre)` gives the ground → `VideoPiece.cs:28` and `AudioPiece.cs:36` drop `TsMediaFrame.Letterbox/LetterboxSoft`. `TsStage.Frame(frame)` makes a TsMediaFrame flush → `PicturePiece.cs:34` drops `Flush = true`.
- `TsCommandRows.Key(e, main)`, `TimeRow(row, on)`, `Grow(e)`, `TimeWords(e)` → `MediaItemPage.cs:502,515,522`, `TimeRows.cs:75,77`, `AnimationOverlay.cs:98,101,105`.
- `TsItemPanel.FirstLine(name)`, `Heading(name, role)`, `Chapter(name)`, `Feature(name)`, `TranscriptLine(name, words)`, `Light(line, on)`, `Card(name, picture, eyebrow, line, action)` → `MediaItemPanel.cs:65-72,97,265,283,290` and its own `Card` (:342-350, drops ThumbShare-free thumb code).
- `TsNotice` stack: the kit already has `.ts-message--wide { align-self: stretch }` → `AppShell/Runtime/Notices/Notices.uss:13` just goes.
- `TsNavBar.Halo`: inert (no USS reads `ts-navbar--halo`) → `Card/Runtime/Navigation/Screen/NavBarView.cs:21` drops it; then delete the member (GlobalsGalleryTests:278 also).
- `TsNotice.Look`: kept for the Options sheet; `ComponentGalleryPages.cs:191-198` (K3) must move the loop there; TsNoticeTests:80.

## For K3 (compile red until done, my signature changes)
- `ComponentGalleryLevel4.cs:68-69`, `ComponentGalleryPages.cs:855/863`: `TsTopBar.Slot(x, "m")` → `Slot(x)`.
- `ComponentGalleryLevels.cs:119,213-214`: `TsIconButton { Light = true }` no longer settable (OnPart is kit-only) → drop.

## Not done (reason, owner)
- ~~SetLook~~ → done in wave 3 (ShowTitle + PathOnPicture).
- ~~Celebrate "cta"~~ → done in wave 3 (TsButton.CtaAct).
- `DemoHandRule.cs:9` 30×39 / tip, `ShowFrameRule.Settle 0.6`, `TsHelperFigure.cs:77 Playful ? ink : shine`: need theme tokens (K0: `--ts-demo-hand-w/h`, a motion token, a per-style `--ts-helper-figure-face`).
- `ItemSeeThroughRule.IdleS`, `ItemFullRule.DefaultControlsS`: behaviour timings with decisions (MD-321, KitUseAllowances) → kept.
- ~~TsPlaceFloat Dark~~ → wave 3: from the ink's luminance. `TsPlaceFloat` raw Image: U-KIT-SKELETONS.
- ~~TsFloatPlayer raw Image~~ → done in wave 3 (TsMediaFrame.Video).
- `SubRowView.WellLook/PeriodLook`: already inert (Shown* fixed sunk/raised); delete after K3 drops its rows.
- `Media.uss:101` `--ts-media-stage` kept: MD-679 (3D on the beige stage, MediaEntriesSceneTests:267). `.ts-media-stage--solid`: developer. `.ts-illustration__tile` `--ts-surface`: a drawn tile of the picture, not a ground → kept, Architect to confirm.
- TsMediaTile dot by its Size (C3 Media 5): would change the card's small tiles' dot → developer with prints.
- C2 asks needing new kit parts (size M/L, plan go): TsNavBar rail form (AppShell 2), TsShowFrame scan states + timers (AppShell 13), entry skeleton (AppShell 5, 7-12), caption place above the live dock room (Guide 1), guide panel head part (Guide 4). Minimap dots: left for the Search plan.
- §1 demo_sheet GrabZone head / Stops rows inset: TsSheet is in Surfaces (K1) and the demo in K3; the print walk stops before the Stops section → not diagnosed here.
- §1 Hello EN/PT track: a TsSegmented (K1) in AppShell's entry head (C2).

## Wave 3 doors (exact client lines they replace)
- `TsTopBar.ShowTitle(bool)` + `TsTopBar.PathOnPicture` (place: the path rides as the capsule over a picture); `SetLook` removed → `Card/Runtime/Sheet/Screen/CardFlowHeader.cs:61` `Bar.SetLook(!half, half)` → `Bar.ShowTitle(!half); Bar.PathOnPicture = half;` · `Card/Runtime/Sheet/Screen/TakeoverView.cs:99` → `Bar.ShowTitle(shown)` · `AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:49` → `Strip.ShowTitle(false)`. Compile red in C1/C2 until swapped.
- `TsTopBar.HostOn(host)` → `CardFlowHeader.cs:44` `sheet.AddToClassList(TsTopBar.HostClass)` (`Host` was taken by the bar's host property).
- `TsMediaFrame.Video(part, Texture frame, Texture2D poster = null)` (frame, else poster, else hidden) → `Media/Runtime/Page/Pieces/VideoPiece.cs:53-56` (Show + display) and `FloatingVideo.cs:77` `Frame.image = …` → `TsMediaFrame.Video(Frame, _video.HasFrame ? _video.Texture : null, poster)`. `TsFloatPlayer.Frame` is now a `VisualElement` (no raw Image) → `FloatingVideo.cs:19` type `VisualElement`.
- `TsStage.Foot(dots)`: TsDots in a stage foot take the on-picture form themselves (on attach) → `AudioPiece.cs:115` drops `OnScrim = true`.
- `TsScreen.WorldFoot(name)` (a foot over the world, kit-marked `OverWorldClass`) → `AppShell/Runtime/Main/MainScreenHost.cs:464-466`: `_foot = TsScreen.WorldFoot("main-foot"); _foot.AddToClassList(FootClass);`.
- `TsListRow.Read` → `Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs:205` `row.Button.WordsPart.Weight = …` → `row.Button.Read = read;` (its `ReadClass` line 203 can go too: `TsListRow.ReadClass`).
- `TsBubble.ThreadHolder(name)` → `Card/Runtime/Blocks/Stories/DialogueBlockView.cs:50-51` (`Thread = TsBubble.ThreadHolder()`).
- `TsWorldCard` (new L4, `Ui/Components/Page/TsWorldCard.cs`: frame material, design size 390×560, hero 280, `Page` with `.ts-world-card__page` in Page.uss) → `Card/Runtime/OnWall/World/CardOnWallView.cs:14,16,78-87` (DesignSize, HeroPx, the frame + page build; the card adds its own page classes on `Page`). Numbers allowed in KitUseAllowances (to a token when K0 adds `--ts-cmp-world-card-*`). kit.md needs a regen (K0).
- **CTA act**: `TsButton.CtaAct` ("cta" → the decided CTA face, glass lit gold) beside main/secondary/quiet; no main-act look changed. → `Card/Runtime/Blocks/About/ActionsBlockView.cs:62` sticky_cta: `{ Act = TsButton.CtaAct, Icon = icon, Full = true }` (C1 had made it main, which lost the gold). Kit: `CelebrateEffect.cs:165` Next uses CtaAct. (TsButton.cs is K1's file: additive.)
- **Panel over content**: `TsPanel.Floating` (role: a panel floating over the page's content; carries `TsSurface.ChromeClass`) → `Guide/Runtime/Ask/Screen/GuidePanelView.cs:69` constructor `Floating = true` (Card and Floating places; Mini over the world: no), and the camera page's card (`CameraPageView`, C2) on its panel. (TsPanel.cs is K1's file: additive.)
- Kit-internal: `TsTap.Line(target, tapped)` (a line of words' shade press; PathLineView:66), `TsMediaFrame.InlineThumb` (TsBubble:55), TsPlaceFloat ramp mode from the look's ink luminance (no ThemeController branch), `.ts-illustration__tile` = the glass tint, `__disc` ground clear.

## §28 lines left in K2 files (need K0 tokens or his decision)
- `Helpers/HelperBody.cs:100` OutlineFor(playful) → token `--ts-cmp-helper-outline` per style (Premium 0) then `Number(OutlineToken)`.
- `Helpers/TsHelperArrow.cs:64,68,82` edge `playful ? line-ink : gold`, fill `playful ? 1 : glass-a`, face `playful ? gold : lerp(gold, shine)` → per-style tokens `--ts-cmp-arrow-edge` (colour), `--ts-cmp-arrow-fill` (number), `--ts-cmp-arrow-face-shine` 0 in Playful.
- `Helpers/TsHelperFigure.cs:77` `Playful ? ink : shine` → per-style `--ts-cmp-standing-rim` (colour).
- `Rules/Effects/CelebrateRule.cs:58,62` particle counts by style (U-KIT-HELPERS-3 budget) → per-style tokens `--ts-cmp-celebrate-rim-count`, `--ts-cmp-celebrate-medal-count`, or K0 allowance (decided budget).
- `Media/Media.uss:100` `.ts-media-tile--stage` `--ts-media-stage`: decided MD-679 (beige stage, MediaEntriesSceneTests:267) → K0 AUDIT_WAITING line with MD-679.
