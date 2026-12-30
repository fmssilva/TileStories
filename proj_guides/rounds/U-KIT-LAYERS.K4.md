# U-KIT-LAYERS · K4 findings (W1; L4 2nd half + Icons, Gestures, World container)
29 Dec, code only: no Unity, no compile, no commit. Checked against acceptance 1-5 and checklist 6-47. Format: fixed / open (needs …, screens) / redundant.

## K4 (main): Messages/TsNotice, TsStatusRow, TsTransfer; Mini/TsMini, TsTransport; Lists/TsListRow, TsListPoint, TsOpenRow, TsPageLink, TsPager, TsPlayList (+ their rules in Lists.uss, Messages.uss, Mini.uss)
Paths under TileStories/Assets/Framework/Services/Runtime/Ui/Components/. Code only, not compiled.

### Fixed (look unchanged, no API removed)
- fixed: Mini/TsMini.cs:12 `new(TsIcons.Close, "glass", "s")` → `new(TsIcons.Close) { Minor = true }` (glass = default kind, size by role) [acc 2]
- fixed: Mini/TsMini.cs:18 `new(TsIcons.Visit, "glass", "s")` → `new(TsIcons.Visit) { Minor = true }` [acc 2]
- fixed: Messages/TsTransfer.cs:19 `new TsButton("", "glass", "s")` → `new TsButton("", "glass") { Minor = true }` (size by role; face already from the kit row ComponentPicks.TransferAction) [acc 2]
- fixed: Messages/TsTransfer.cs:16 title `Weight = "role"` dropped (= TsText default; no USS rule reads `--weight-role`) [acc 2]

### Open
- open: Messages/TsNotice.cs:53 close `new TsIconButton(Close, "plain")` kind ≠ default glass [acc 2] — needs a TsIconButton role "close on a plate" (K2) — screens: every system notice / toast (AppShell notices, gallery Level4/Marks/Pages/V12Page)
- open: Messages/TsNotice.cs:25 words `Weight = "bold"` on the chip role; :117 `Compact` swaps the type role to caption [acc 2, items 16, 32] — needs a bold notice type role (K1 type) — screens: same
- open: Messages/TsNotice.cs:15-17,148-158 public `Look` (disc/edge/tile), `Compact`, `Wide`, `Stack`, `Column`, `Below` + `AddAction(..., kind)` are look options callers can pass [acc 2, item 20] — keep for the option sheet (KitOptions.Notice = the default); list callers in W2 and move each to the default — screens: same
- open: Messages/TsNotice.cs:188 SystemActs sets the acts' `Kind` glass/tonal/text + `Tone` and adds `<u>` markup by code branch [items 13, 19] — needs a button role "notice act" (K2) owning face and underline — screens: system notices with actions
- open: Messages/TsStatusRow.cs:19 eyebrow `Weight = "bold"` on the key role [acc 2, item 16] — needs a bold key type role — screens: V12Page status row, its app users (grep TsStatusRow)
- open: Messages/TsTransfer.cs:19 action kind "glass" ≠ TsButton default main (the face comes from OwnPick, the kind still picks the `.ts-btn--glass` USS block) [acc 2] — needs a button role, or OwnPick alone deciding the kind (K2) — screens: Settings Downloads (DownloadsView), gallery Level4/V12Page
- open: Messages/TsTransfer.cs:37 title `heading` role + hand class `ts-el--display` (display font on a heading) [items 16, 32] — same in DownloadsView.cs:33 and TsTopBar.cs:86 — needs a type role with the display font at heading size (K1) — screens: same + every top bar title
- open: Mini/TsMini.cs:57 pop plate `TsSurface.Wear(_pop, "card", "s")` look kind + size strings [acc 2, item 6] — needs a ComponentPicks row (e.g. MiniPop) like MiniBody — screens: card Mini (POI card foot), gallery Levels
- open: Mini/TsMini.cs:36,60 `TsMediaFrame.Thumb(_pic, "s")` / `(_popPic, "s", false)` radius + ground args [acc 2] — needs Thumb roles (see K4.A) — screens: card Mini
- open: Mini/TsMini.cs:15,24 title / pop title `Weight = "bold"`; :134 eyebrow `Gold`, `Caps` [acc 2, item 16] — needs bold/eyebrow type roles — screens: card Mini, Guide mini
- open: Mini/TsMini.cs:15-16 title/sub `Ellipsis = true` [item 34] — needs the drop-whole rule (or a decided exception in kit.md) — screens: card Mini
- open: Mini/TsTransport.cs:180 `new TsIconButton(key, IsMain ? "main" : null)` passes the kind beside the `Lead` role [acc 2] — needs `Lead` to imply the main face in TsIconButton (K2), then no kind — screens: every player (media, audio, guide, gallery MediaControls/Level4)
- open: Lists/TsListRow.cs:35 `TsTap.Hook(..., look: TsTap.Looks.Shade)` tap look enum [acc 2, item 19] — needs a decision: rows press = kit default press, or Shade becomes the row's kit default inside TsTap by role — screens: every list (Find results, choose page, settings, gallery)
- open: Lists/TsListRow.cs:91 icon well `TsSurface.Wear(_well, "well", "s", false)` kind + size strings [acc 2] — needs a pick row or the sunk effect by role (plan row 5) — screens: rows with IconWell (settings, gallery Level4/Marks)
- open: Lists/TsListRow.cs:170 progress `new TsProgress("bar", 0f) { Thin = true }` [acc 2] — Thin is a look option; needs a progress role "row progress" (K2) — screens: play list rows (item page), downloads
- open: Lists/Lists.uss:56-66 Playful row pressed/focus/chosen frame writes `--hand-face` + `--hand-face-alpha` itself [item 25] — needs U-ONE-SURFACE §0 (C): TsRoughFrame takes the glass alpha itself (K1) — screens: every list in Playful
- open: Lists/TsListRow.cs:48 `ChosenPlain` + Lists.uss:68 `.ts-row--chosen-plain.ts-row--chosen` now paint the same as `Chosen` (clear) [acc 4] — redundant, see below
- open: Lists/TsListPoint.cs:12 number `Weight = "bold"` [acc 2, item 16] — needs a bold body/number role — screens: reading lists (gallery Marks; card text lists)
- open: Lists/TsListPoint.cs:31 public `Ink` (a colour token name passed by the caller) [acc 2, items 13, 20] — needs the bullet's ink by role/family from the list (kit default) — screens: same
- open: Lists/TsOpenRow.cs:37 `row.Words.Weight = "bold"` on the plate form [acc 2, item 16] — needs a bold label role — screens: V12Page preview plate, card previews using OnPlate
- open: Lists/TsOpenRow.cs:30 preview second line `Ellipsis = true` + ink-3 fade [item 34] — decided "two lines then fade"? needs kit.md confirmation — screens: same
- open: Lists/Lists.uss:91 `.ts-page-link` draws its own outline plate (border `--ts-line`, radius-m, clear face) instead of a kit surface; :100-102 Playful face = PNG `btn2-up.png` / `btn2-up-d.png` [items 6, 12, 17, 25, 26] — needs TsPageLink to wear the one glass (TsSurface.Glass / TsPanel) and Playful's hand frame; decide with prints — screens: neighbour page links (gallery Marks; story/page footers using TsPageLink)
- open: Lists/TsPageLink.cs:23 name `Weight = "bold"`, :21 label `Quiet` [acc 2, item 16] — needs type roles — screens: same
- open: Lists/TsPager.cs:236-237 Previous `"tonal"` / Next `"main"` button kinds [acc 2] — needs button roles "back/forward act" (K2) — screens: pager users (gallery Marks, onboarding/story pagers)
- open: Lists/TsPlayList.cs:358,388 play key = own TsIconButton whose `Kind` flips main/glass by state (local state), while TsTransport.Key owns the play/pause key [items 1, 12, 19] — needs `TsTransport.Key(Play/Pause)` (size changes to Lead → prints) — screens: item page play list (TsItemPage, MediaItemPanel), gallery ItemPage
- checked clean: Messages.uss / Mini.uss rules of ts-message, ts-statusrow, ts-transfer, ts-mini, ts-transport: all var(--ts-*), faces through TsSurface/ComponentPicks; TsOpenRow motion gated by UiMotion.Plays + OpenRowMotionRule; no literal visitor words, no hand scroll/gesture/world.

### Redundant (nothing deleted)
- redundant: TsListRow.ChosenPlain + `.ts-row--chosen-plain` (same paint as Chosen)
- redundant: TsNotice.Look/Looks for clients (option sheet only)
- redundant: TsTransfer `ts-el--display` hand class (after a display-heading role)

## 21-47 pass over the whole slice (all four parts)
- open: Nav/TsNavBar.cs:284 `item.Icon.style.opacity = 0/1` hides the icon under the disc by alpha [items 10, 21] — needs display/visibility or a kit state class — screens: main screen bar, POI card bar
- open: Media/TsMiniPlan.cs:328 cone painted with raw `fillColor` alpha `_cone.a * _coneAlpha` without VolumeRule.Seen [item 21] — check it in Linear prints (GlassSeenSceneTests) — screens: 360 compass, wall plan
- open: Ellipsis instead of drop-whole [item 34]: Media/TsMediaTile.cs:149, Timeline/TsPeriodHead.cs:22, Timeline/TsTimeline.cs:155, Page/TsTopBar.cs:84 (top bar title: comment says decided one line), plus TsMini/TsOpenRow above — needs kit.md to list the decided ellipsis cases, the rest drop whole
- checked: no literal visitor words (35), no local light/sheen material (37), scroll offsets only inside TsScroll (41, the owner), no world depth (43), no asset/data look (44-45), no print path (46) in the slice; 22/23/47 are theme-side (K1).

## K4.A (fork): Media/TsMaskedImage, TsMediaFrame, TsMediaGrid, TsMediaTile, TsMiniPlan, TsPictureLink, TsStage; Page/TsPointLayer, TsPointList, TsPointMarker, TsScroll; Timeline/TsPeriodHead
Paths under TileStories/Assets/Framework/Services/Runtime/Ui/Components/. Code only, not compiled.

## Fixed (look unchanged)
- fixed: Media/TsMediaTile.cs:48 `new TsBadge("", "tag")` (Tag) → `new TsBadge("")`, the badge's default form [item 2]
- fixed: Media/TsMediaTile.cs:51 `new TsBadge("", "tag")` (Chip) → `new TsBadge("")` [item 2]
- fixed: Media/Media.uss:169 `.ts-media-tile__corner` `border-radius: 50%` → `var(--ts-radius-round)` (the same 50% in both themes) [item 3]
- fixed: Media/TsMiniPlan.cs:58 inline `style.width = style.height = WallSize` → new USS rule `.ts-mini-plan--wall { width/height: var(--ts-cmp-mini-plan-wall-size) }` (Media.uss:16). `WallSize` kept: MinimapView, WallPlanFlow and WallPlanSceneTests read it [item 10]

## Open
- open: Media/Media.uss:61-75 `.ts-plink` plate `background-color: var(--ts-surface)` (opaque) + border `--ts-ink-3`; :81 `.ts-plink--stacked` `--ts-surface-2` (opaque). This is a FACE (the link's plate), not in U-ONE-SURFACE.plan.md → it is one of the opaque panels the developer sees [items 3, 6] — needs kind G: `TsSurface.Glass(this, true)` in TsPictureLink + bg `var(--ts-clear)` (a decided one-glass row, but it changes the look: W3/K1 to apply) — screens: item page point links (MediaItemPanel via TsPointList), card related block (RelatedBlockView), WorldStatesDemo, gallery Pages/TapLooks
- open: Media/Media.uss:76/82 `.ts-plink__picture` grounds `--ts-surface-2`/`--ts-surface` [item 3] — kind M (picture ground, plan row 12), keep unless K1 decides otherwise — screens: same as above
- open: Media/TsPictureLink.cs:187 derives from raw `Button` (TsTap hooked on top) instead of `TsPressable` [items 11, 19] — needs the base swap (API: `clicked` is used by TsPointList.cs:177 and RelatedBlockView) — screens: as above
- open: Media/TsPictureLink.cs:192 `_tag` TsText `Weight = "bold"` [items 2, 16] — needs a type role that is bold (no such role for "small") — screens: as above
- open: Media/TsPictureLink.cs:191,224 own picture box (raw VisualElement + backgroundImage) where `TsMediaFrame.Thumb` exists [item 12] — needs Thumb to accept the plink's stretched height — screens: as above
- open: Media/TsMediaFrame.cs:149-150 `_picture.RadiusToken = "--ts-radius-m"`, `_picture.Motif = "soft"` look args into TsMaskedImage (its default is radius-l and the look's motif); :237 Bleed swaps the radius token [item 2] — needs TsMaskedImage to read its radius from a USS custom property set per context (`.ts-media__picture { --masked-radius }`), and a decision whether a media frame follows the look's motif (today always "soft") — screens: card images (CardImage), PicturePiece, gallery Helpers/Pages/V12Page
- open: Media/TsMaskedImage.cs:72 public `RadiusToken` (a look string set by callers: TsMediaFrame) [item 2] — redundant once the radius is a USS property
- open: Media/TsMediaFrame.cs:271-279 `Thumb(picture, radius = "m"|"s"|"round", ground)` look-arg API [item 2] — needs thumb roles (row thumb, avatar) instead of radius names — screens: TsListRow, TsBubble, TsMini, MediaItemPanel, TsPointList, gallery V12Page
- open: Media/TsMediaTile.cs:77-84 + Media.uss:163-179 `__corner` hand-built accent disc (raw VisualElement, bg `--ts-accent`, icon size `--ts-space-5` = a spacing token used as an icon size) [items 12, 14] — needs the kit's round mark (TsStatusDot disc kind or TsIconButton main) to host an animated icon — screens: media tiles with a corner (MediaTileView, gallery Pages/Timeline)
- open: Media/TsMediaTile.cs:154 `new TsIconButton(TsIcons.Play, "main")` (wide row's play; default kind is glass) [item 2] — needs a role on TsIconButton (K2) — screens: wide media tiles (MediaTileView, gallery Timeline)
- open: Media/Media.uss:103 `.ts-media-tile--big { flex-grow: 1.3 }` raw layout ratio [item 14] — needs a token — screens: media grids (MediaGallery, Best of)
- open: Media/TsMiniPlan.cs:59 the wall tile `TsPanel { Pick = ComponentPicks.Search }` wears the Search component's pick, not the panel's one glass [items 2, 6] — needs its own pick row or the TsPanel default (decision) — screens: wall plan on the wall (WallPlanFlow), Find minimap (MinimapView)
- open: Media/TsMiniPlan.cs:36 fallbacks `_ring = 1f, _dotSize = 4f` duplicate token values (overwritten by `--ts-media-plan-ring/-dot-size` on style resolve) [item 3] — needs 0 fallbacks (cosmetic; changes nothing on screen once resolved) — screens: 360 compass (PanoramaPiece), wall plan
- open: Page/TsPointMarker.cs:206 derives from raw `Button` [items 11, 19] — needs TsPressable base — screens: CameraPageView, EntryPreview, MediaItemPanel, gallery Pages/TapLooks
- open: Page/TsPointMarker.cs:211 disc TsText `Weight = "bold"`, `Align = "center"` [items 2, 16] — needs a type role "number on a disc" — screens: same
- open: Page/TsPointMarker.cs:212-213 TsHalo `Soft = true`, `SoftBlurFamily = SurfaceRule.CategoryGlow` config args on the L2 halo [item 2] — needs a halo role ("chosen point") in TsHalo (K1) — screens: same
- open: Page/TsPointMarker.cs:281 path button `new TsButton("", "glass")` (default main) [item 2] — needs a button role (K2) — screens: path markers (MediaItemPanel, gallery Pages)
- open: Page/TsPointList.cs:154 chosen entry = an extra `new TsPanel("nested")` layer behind the row (panel in panel, kind arg) [items 2, 6, 19] — needs the chosen row = list glass + the sunk effect (plan row 5, TsListRow chosen) — screens: item page points panel (MediaItemPanel)
- open: Page/TsPointList.cs:147-168 entry rows rebuilt from raw VisualElements (marker, thumb, words, chevron) where `TsListRow` (icon/words/line/trailing/Expanded) exists [item 12] — needs TsListRow to take a TsPointMarker lead and a thumb — screens: same
- open: Page/TsPointList.cs:141 `TsTap.Hook(entry, …, look: TsTap.Looks.None)` look enum passed [item 2] — follows from the TsListRow swap — screens: same
- open: Page/TsPointList.cs:186 `TsMediaFrame.Thumb(thumb, "round")` [item 2] — see Thumb roles above
- open: Page/TsScroll.cs:18 `GlideEase = "ease-out-cubic"` a curve literal in the scroll instead of the motion token/MotionRule (durations already come from MotionRule.ScrollTo) [item 15] — needs MotionRule to give the scroll's ease — screens: every scroll glide (TsScroll.GlideTo users)
- open: Page/TsScroll.cs:43 `MaskFade(items, Mask)` callers pass the fade form (Cut/Edges) [item 2] — needs one default fade per scroll role — screens: MediaGalleryPage, PathListView
- open: Timeline/TsPeriodHead.cs:309 date TsText `Weight = "bold"` [items 2, 16] — needs a bold key type role — screens: media timeline period heads (TsTimeline)
- open: Timeline/Timeline.uss:263-266 `.ts-period--cta > .ts-period__key` sets the L3 TsPeriodKey's border and face (`--ts-period-lit-face` = `--ts-sheet-open`, opaque) from the L4 head [items 9, 19] — needs the lit state in TsPeriodKey itself (K2) — screens: media timeline

## Checked, nothing to fix
- TsMediaGrid, TsStage, TsPointLayer: layout only (tokens), positions computed by their rules; no look literal, no args.
- Media.uss `.ts-media-tile` `--ts-surface-2`, `.ts-media--plain` `--ts-surface-2`, `--stage` `--ts-media-stage`: media grounds (plan row 12, K1's). `.ts-media-letterbox--soft` (plan row 12, G) and `.ts-media-stage--solid` (row 11, developer) are K1's rows.
- TsMediaTile Play `Lead = true`, Full `Minor = true`: roles. TsMediaTile.PlacePlay `style.top`: computed placement.

## Redundant (nothing deleted)
- redundant: `TsMaskedImage.RadiusToken` (after a USS radius property)
- redundant: `TsMediaFrame.ThumbRadii` / the `radius` parameter of `TsMediaFrame.Thumb` (after thumb roles)
- redundant: `TsMediaFrame.Bleed`'s radius swap (after the USS property)

## K4.B — TsNavBar, TsTopBar, TsTimeline (+ their USS blocks in Nav.uss, Page.uss, Timeline.uss)
- fixed: Ui/Components/Nav/TsNavBar.cs:135,140,562 `KitDisc(part, "glass", …)` / `new TsIconButton("", kind, …)` → `KitDisc(part, …)`, TsIconButton with its default kind (glass = default; same look) [item 2]
- fixed: Ui/Components/Nav/TsNavBar.cs:361 inline `Label.style.unityFontStyleAndWeight = Bold/Null` → `Label.Weight = "bold" : "role"` (TsText weight class `.ts-type--weight-bold`, same resolved bold) [items 10, 16]
- fixed: Ui/Components/Page/TsTopBar.cs:68 `Slot(TsIcons.Close, "s", …)` → `Slot(TsIcons.Close, clicked: …)` (s = Slot's default) [item 2]
- fixed: Ui/Components/Page/TsTopBar.cs:676 `new TsChevron(direction, TsChevron.Primary, …)` → `new TsChevron(direction, clicked: …)` (Primary = default) [item 2]
- fixed: Ui/Components/Timeline/TsTimeline.cs:66,471 `new TsDivider(TsDivider.Track, true)` → `new TsDivider { Down = true }` (Track = default form; down is direction, not look) [item 2]
- open: Ui/Components/Page/TsTopBar.cs:663 `SetDiscs(string size)` [item 7, 2] — demo pages (ComponentGalleryLevel4:68, Pages:833/839, Sheet:169, Templates:21/97, V12Page:413) and the kit's TsItemPage:118 all call `SetDiscs("m")`, while every client top bar keeps Slot's "s": demo ≠ app. Needs the developer to pick ONE default disc size for the bar (prints s vs m); then Slot takes it and SetDiscs/Slot(size) become redundant — screens: every page head (12 client TsTopBar hosts), item page, gallery Level4/Pages/Sheet/Templates/V12
- open: Ui/Components/Page/TsTopBar.cs:650 `SetLook(bool title, bool capsule)` — capsule = the path's look passed by clients (CardFlowHeader:61 `SetLook(!half, half)`, TakeoverView:98, EntryPageView:49) [item 2/20] — needs a kit rule (e.g. the bar decides capsule from its own form/host) — screens: card flow head, takeover, onboarding entry
- open: Ui/Components/Page/TsTopBar.cs:626 Pinned form wears `TsSurface.Wear(this, "sheet", "l", false)` — a look kind + size string in the kit, and a second glass level (sheet glass) on a bar [items 2, 3, 6] — needs a pick (ComponentPicks row) or the one glass by decision — screens: TsScrollPage pinned head (every scroll page), gallery Pages:335
- open: Ui/Components/Page/TsTopBar.cs:416 `new TsDivider(TsDivider.Light) { Fine = true }` — form + Fine look args for line A [item 2] — needs a divider role ("bar line") or a pick — screens: every head with Filters (Find/Media/Stories lists)
- open: Ui/Components/Page/TsTopBar.cs:216 `MaxOpacity` setter (an opacity passed in) — only the demo sets it (ComponentGalleryLevel4:280) [items 2, 7] — option-sheet only; redundant for clients
- open: Ui/Components/Page/Page.uss:82 `.ts-topbar__filters-row .ts-chiprow__scroll .unity-scroll-view__content-container { padding … }` and Page.uss:209 `.ts-topbar__held.ts-pageview__row { … background-color: var(--ts-clear) }` — the bar restyles another kit part's insides [items 6, 9] — needs the padding as TsChipRow's own default / the page-view row with no face of its own — screens: heads with Filters; heads holding a page-view row
- open: (TsItemPage, not this slice) TsItemPage.cs:117/284/540/570 pass `TsTopBar.Surface = TsPanelBar.Auto/Floating` — look strings into the bar [item 2] — owner K3/K5
- open: Ui/Components/Nav/TsNavBar.cs:121-122 Body worn twice: `TsSurface.Wear(Body, Raised, Normal, N1, "l")` then `ComponentPicks.Wear(Body, NavBarBody)` (the pick re-wears on attach) — the first call is look args kept only because it creates the hand frame read at :123 [items 2, 6] — needs ComponentPicks.Wear to build the frame at once (K1 utility), then the first line goes — screens: main screen bar, POI card bar
- open: Ui/Components/Nav/TsNavBar.cs:128 Pill wears `TsSurface.Wear(Pill, Flat, Wash, Auto, "m", LineMark.Off)` — look args in the kit for the pill indicator (only the option page shows it) [item 2] — needs a pick row (e.g. NavBarPill) — screens: gallery Options only
- open: Ui/Components/Nav/TsNavBar.cs:131-133,365 `DiscBlur` + `TsHalo Blur` always `display: None` — a dead extra layer kept for its public names [item 6] — remove after tests stop reading `Blur`/`DiscBlur` — screens: none visible
- open: Ui/Components/Nav/TsNavBar.cs:293-311 each item = TsPressable + own face + TsIcon + TsText, i.e. an icon-with-label button rebuilt beside TsIconButton (Label option) [item 12] — needs a check that TsIconButton's label form can carry the nav item (tab role, guide face); developer/K2 — screens: main screen bar, POI card bar
- open: Ui/Components/Nav/TsNavBar.cs:41-70 public `Look` (Fill/Indicator/Shape/Labels/Depth…) and ItemLook token fields (IconToken/ChosenToken/ChosenWordsToken/DiscInkToken) — look arguments; only the option page (ComponentGalleryOptions:28-45) and tests pass them; clients use `Show(items)` [items 2, 20] — keep for the option sheet; list as redundant for clients
- open: Ui/Components/Timeline/TsTimeline.cs:70 raw `ScrollView` for the horizontal events track where `TsScroll` exists [item 11] — needs TsScroll to host a horizontal track (it is placed through TsScroll.PlaceAcross already) — screens: story timeline block (TimelineBlockView), gallery Timeline
- open: Ui/Components/Timeline/TsTimeline.cs:153-174,215-219 the lane card rebuilt from raw VisualElements + `TsSurface.Wear(card, "card", "s")` (now: SubRowDay pick, "s") [items 2, 12] — needs a kit card part/pick for a lane (e.g. TsPanel or a ComponentPicks.TimelineLane row) — screens: Media timeline (MediaTimelineView), QuickFacts block, gallery Timeline
- open: Ui/Components/Timeline/TsTimeline.cs:91 `new TsBadge("", "strong") { Tight = true }` — badge form + Tight look args [item 2] — needs a badge role for the now tag — screens: Media timeline, gallery Timeline
- open: Ui/Components/Timeline/TsTimeline.cs:177 `TsTap.Hook(…, look: TsTap.Looks.Shade)` — tap look arg (default Style) [items 2, 19] — needs a decision: lane card press = the kit default press — screens: Media timeline
- open: Ui/Components/Timeline/TsTimeline.cs:471 event date `Weight = "bold"` over the caption role [items 2, 16] — needs a type role for a timeline date (or the role's own weight) — screens: story timeline block, gallery Timeline
- checked clean: Nav.uss navbar rules, Page.uss topbar rules (besides :82/:209), Timeline.uss timeline rules — all values are var(--ts-*) (0, 50%, 100% are shapes); motion: navbar slide gated by UiMotion.Plays, duration token --ts-duration-navbar-slide; timeline glide through TsScroll.GlideTo; style.* sizes in C# all read from tokens (no literal px).
- redundant: TsNavBar.KitDisc kind param (removed, private); TsTopBar.Slot `size` param; TsTopBar.SetDiscs; TsTopBar.MaxOpacity setter; TsTopBar.Fade setter + FadeOn/FadeOff (no non-test caller); TsNavBar.DiscBlur, TsNavBar.Blur; TsNavBar.PaintedFill/PaintedLine/PaintedShadow (constant None/false); TsNavBar.HiOver (read by tests only: K9bKitValueTests, TsFieldNavBarTests)

## K4 fork C (TsPlaceFloat, TsShowFrame, TsVoiceRecorder, TsVoiceWave, Icons, Gestures, World container)

## Fixed (look unchanged, no API removed)
- fixed: Ui/Components/Balloon/TsPlaceFloat.cs:394 `Kinds.style.position = Position.Absolute` (inline layer) → USS `.ts-place-float--bunch > .ts-place-float__scroll { position: absolute; }` (Balloon/PlaceFloat.uss:35) [item 10/18]
- fixed: Ui/Components/Show/TsShowFrame.cs:20 `new TsIconButton(TsIcons.Close, "glass", "s")` → `new TsIconButton(TsIcons.Close) { Minor = true }` (default kind, size by role) [acc 2]
- fixed: Ui/Components/Talk/TsVoiceRecorder.cs:208 `_glow.style.position = Position.Absolute` dropped: `.ts-halo` already absolute in Surfaces.uss:234 [item 10]
- fixed: Wall/Runtime/Panel/World/WorldPiece.cs:1118-1120 fallbacks `Px(DashToken, 8f)`, `Px(GapToken2, 4f)`, `Px(LineRule.DividerWidth, 2f)` (token values written a second time) → `Px(token)` falling back to `KitTheme.Number(token)` [acc 3]

## Open (would change the look, or needs a kit part / token / decision)
- open: Ui/Components/Balloon/TsPlaceFloat.cs:55,457,546 panel form without a picture bakes an OPAQUE plate (`Fill(..., ground)` with `ThemeColour.Opaque(--ts-surf-glass-panel)`) [acc 3, item 6] — needs: no picture → the plate wears the one glass (`TsSurface.Glass(_face, true)`, no baked image) and the ramp samples `SurfaceRule.TryGlass(GlassTint)` (U-ONE-SURFACE plan row 9) — screens: On-tap panel (Wall/OnTap/World/OnTapView), V12 gallery page
- open: Ui/Components/Balloon/TsPlaceFloat.cs:89 ctor `bool bunch` + `PlaceFloatBunch layout` are look/form arguments; demo (ComponentGalleryV12Page.cs:299 `Balloon(look)`) and app (OnTapView.cs:32 `balloon`, `BunchOf(OnTapDecl.Bunch)`) each compute them via OnTapComposeRule [acc 2, item 7/13] — needs: TsPlaceFloat reads its form from the look's recipe itself (kit default), clients pass only words/keys/kinds — screens: On-tap (all looks), V12 page
- open: Ui/Components/Balloon/TsPlaceFloat.cs:115 `new Image` raw control + baked ramp texture as the picture face, :365-368 portrait = raw VisualElement + Image + hand circle frame + own round crop (`Round`) [item 11/12] — needs: the kit picture parts (TsMediaFrame / TsMediaTile round corner) to carry the readable ramp and the round crop — screens: On-tap panel and bunch
- open: Ui/Components/Balloon/TsPlaceFloat.cs:358,369,385 `LineWidth = LinePx` (--ts-balloon-string) overrides FullBalloonView's own line width (LineRule.OutlineWidth; FullBalloonView.cs:175 also holds a literal 3.6f, K3) [acc 2/3] — needs: one balloon-line token as FullBalloonView's default — screens: On-tap bunch, V12 page
- open: Ui/Components/Balloon/TsPlaceFloat.cs:217-226 own unroll animation (inline transitionDuration/scale, `ExecuteLater(16)`) beside `UiEffects.Enter` used for the panel form [item 15] — needs: an "unroll" role in UiEffects/EffectRoles — screens: On-tap bunch (Kinds scroll open)
- open: Ui/Components/Balloon/TsPlaceFloat.cs:56,597-609 knot face `--ts-mat-balloon` (U-ONE-SURFACE §2: developer decides; recommendation: follow the balloon glass tint) [acc 3] — screens: On-tap bunch
- open: Ui/Components/Balloon/TsPlaceFloat.cs:15/300 `PlaceFloatWords.EyebrowIcon` is a Sprite drawn by TsIcon (OnTapView.cs:137 `m.CategoryIcon`) [item 17] — needs: category symbol by function (`TsIcons.Symbols`) — screens: On-tap eyebrow
- open: Balloon/PlaceFloat.uss:13 `margin-top: 1px` raw number on the title [item 14] — needs: a token (K1) or drop — screens: On-tap
- open: Balloon/PlaceFloat.uss:33 `.ts-place-float--bunch .ts-full-balloon__balloon.ts-ibtn { padding … }` re-pads the TsIconButton inside FullBalloonView [item 6/9] — needs: the key-balloon padding as FullBalloonView/TsIconButton default — screens: On-tap bunch
- open: Ui/Components/Show/TsShowFrame.cs:38-40 inline disc width/height/radii on the close TsIconButton's disc (`ShowFrameRule.CloseDrawn`) + Show.uss:22-38 re-size/re-pad the icon button and its icon [item 6/10/14] — needs: a TsIconButton role for "close on a frame" (Minor alone is a different disc size) — screens: helpers' highlight/target (Helpers.cs:232-235), point layer chosen frame (TsPointLayer), scan frame (ScanFrameView), PlacingAidsView, V12 page
- open: Ui/Components/Show/TsShowFrame.cs:73 `Tint` (Color? look argument) — only test option MediaB1Options.cs:70/133 sets it [acc 2, item 20] — needs: delete after the test drops it (listed redundant)
- open: Ui/Components/Talk/TsVoiceRecorder.cs:66-68 plate, pill, lock = raw VisualElements + `TsSurface.Wear(e, "stack", "l")` (look kind + size strings) [acc 1/2, item 12] — needs: TsPanel (one glass default) / a kit pill part, decided with prints — screens: Guide panel recorder (GuidePanelView.cs:136), gallery Pages recorder (ComponentGalleryPages.cs:975)
- open: Ui/Components/Talk/TsVoiceRecorder.cs:47-52,302 `Tool(icon, "glass"|"main", …)` passes a TsIconButton kind (glass = default; main for send) [acc 2] — needs: a TsIconButton role for "send" (primary) so Tool takes no kind — screens: same as above
- open: Ui/Components/Talk/TsVoiceRecorder.cs:21-22 `Align = "center"` on TsText, Talk.uss:93-94/107/124-125 `color: var(--ts-ink)` on TsText title/hint/time/pill words [item 16] — needs: confirm TsText role ink = --ts-ink, then drop the colours (K2) — screens: recorder
- open: Ui/Components/Talk/TsVoiceRecorder.cs:233-236 `_center.Glyph.Filled`, `_play.Glyph.Filled = true` reach into the button's icon state [item 19] — needs: TsIconButton fills playback icons for every kind (today only kind main) — screens: recorder
- open: Ui/Components/Talk/TsVoiceRecorder.cs:213-222 BlurUnder sets `style.filter` on its SIBLINGS (outside the part) [item 18] — needs: TsVeil's glass form to own the blur under — screens: Guide panel recorder
- open: Ui/Components/Talk/TsVoiceRecorder.cs:14-16 WavePitchTargets 0.2, TickMs 80, CancelTargets 2, LockTargets 1.5 (layout/gesture numbers in code) [item 14] — needs: GestureRule rows / tokens — screens: recorder
- open: Ui/Components/Talk/TsVoiceWave.cs:9 public `AccentClass` look variant, applied by a client (Media/Runtime/Page/Pieces/AudioPiece.cs:97) [acc 2, item 20] — needs: the wave's colour by role (or default) — screens: Media audio piece
- open: Ui/Components/Talk/TsVoiceWave.cs:88-92 `Pulse(ring, level, grow)` sets `style.scale` with a caller's grow (AudioPiece.cs:53 `0.06f * (i + 1)`), no UiMotion gate [item 15] — needs: Pulse through UiMotion (Reduce Motion) and grow from a token — screens: Media audio piece
- open: Ui/Components/Talk/TsVoiceWave.cs:14 FrameMs 60 own tick timing [item 15] — needs: a motion token (low)
- open: Ui/Components/Icons/UiIcons.cs:47-48,133,148,179-186 drawings carry their own `stroke-width` (1.7 …) beside `--ts-icon-stroke` [acc 3] — needs: Lab icon source decision (generated file) — screens: back10/fwd10 transport, story book, AR searching frames
- open: Services/Runtime/Gestures/LongPress.cs:11-12, SwipeGrabRule.cs:9, SwipePageRule.cs:10-12 thresholds outside GestureRule (kit.md says "Thresholds: GestureRule", one table); not a look [acc 3] — needs: move into GestureRule (logic owner, no look change)
- open: Wall/Runtime/Panel/World/PlaceWorldGroup.cs:43 `Room 1.15, MarkerRing 1.18, DiscShare 0.66` size the chosen show frame in code [acc 3, item 14] — needs: --ts-cmp-show-frame-* tokens (K1) — screens: wall chosen marker frame
- open: Wall/Runtime/Panel/World/WorldPiece.cs:1109 `DashToken = "--ts-space-2"`, `GapToken2 = "--ts-space-1"` (spacing tokens used as a dash look) while TsShowFrame uses `--ts-line-frame-dash/-gap` [acc 3] — needs: point to the line dash tokens (values may differ → prints) — screens: laid piece cut line
- open: Wall/Runtime/Panel/World/StandingFlow.cs:130 FigureM/FigureShare/FigureFoot sizes in code [item 14, low] — needs: tokens or a StandingRule table

## Checked, nothing found
- Icons/TsIcons.cs, Icons/IconColourRule.cs (tokens only), Icons/IconPathRule.cs (geometry constants only).
- Gestures/*.cs: no look, no drawing.
- Ui/Screens/IWorldStage.cs, WorldLayer.cs, WorldLayers.cs, WorldStackRule.cs, PlaceGroupRule.cs, WorldBudgetRule.cs, WorldFlyRule.cs, WorldPrintRule.cs, StandingRule.cs: no colour, inline look or own face.
- TsShowFrame Look (show/scan/target) chosen by function (Helpers kind, PlaceWorldGroup state, scan page): kept as function, not a look argument.

## Redundant names (nothing deleted)
- redundant: TsShowFrame.Tint (test-only)
- redundant: TsShowFrame.ScanToken / RunToken (same token twice, "--ts-on-scrim")
- redundant: TsVoiceWave.AccentClass / `.ts-wave--accent` once the wave colour is a role
- redundant: TsPlaceFloat.GroundToken (--ts-surf-glass-panel) after the no-picture plate wears the one glass

## W3 (29 Dec, after W2-kit audit): fixes and what is left

### W3 main (Buttons API, Messages, Mini, Lists)
- fixed: Buttons/TsIconButton.cs (after `Lead`) NEW role `Act` + `MainAct/SecondaryAct/QuietAct`, `KindOf(act)` (main → main disc, secondary → glass = default, quiet → plain); same names as K3's `TsButton.Act`. Nothing removed (`Kind` kept for the option sheet).
- fixed: Messages/TsNotice.cs:53 close `"plain"` kind → `Act = TsIconButton.QuietAct` (same look)
- left: Messages/TsNotice.cs:188 SystemActs kinds kept: decided (U-CL KIT-U4B AT-268: two acts the neutral glass face, Column the tonal), guarded by TsNoticeTests:60
- fixed: Messages/TsTransfer.cs:19 `new TsButton("", "glass")` → `new TsButton("") { Act = TsButton.SecondaryAct, Minor = true }` (face still from the kit row TransferAction) — screens: Settings Downloads, gallery Level4/V12Page
- fixed: Mini/TsMini.cs:57 pop `TsSurface.Wear(_pop, "card", "s")` → `TsSurface.Wear(_pop)` (the one glass, default size m) — screens: card Mini
- fixed: Mini/TsMini.cs:36,60 `Thumb(_pic, "s")`, `Thumb(_popPic, "s", false)` → `Thumb(_pic)`, `Thumb(_popPic)` (default radius m + media ground) — screens: card Mini
- fixed: Mini/TsTransport.cs:180 kind `"main"`/null → `Act = MainAct/SecondaryAct` (same look) — every player
- fixed: Lists/TsListRow.cs:35 `TsTap.Hook(..., look: Shade)` → kit default press (Style) — every list row (the USS `:active` press shade stays)
- fixed: Lists/TsListRow.cs:170 progress `Thin = true` dropped (default bar) — play list rows
- fixed: Lists/TsPlayList.cs:358 own `TsIconButton(Play)` → `TsTransport.Key(TsIcons.Play, …, "play-key")` (the transport owns the play key; it is now the Lead size → prints); :388 `key.Kind = main/glass` → `key.Act = MainAct/SecondaryAct` (md-08 decided: the playing row is marked by its key; MediaItemTimeSceneTests:256 still reads Kind "main") — item page play list
- fixed: Lists/TsPager.cs:236-237 `"tonal"`/`"main"` → `Act = SecondaryAct/MainAct` — pagers (gallery Marks, story/onboarding)
- fixed: Lists/TsPageLink.cs:22 + Lists.uss:91,100-102 own outline plate (border --ts-line, radius-m) and Playful PNG faces (`btn2-up.png`, `btn2-up-d.png`) → `TsSurface.Wear(this)` (the one glass + Playful hand frame) — card page foot (PageFootView), gallery Marks. Redundant now: `Ui/Frames/btn2-up*.png` if nothing else reads them (W4 grep).
- left (K1): Weight/Quiet/Caps/Ellipsis items of TsNotice, TsStatusRow, TsMini, TsListPoint, TsOpenRow, TsPageLink, TsTransfer `ts-el--display`; Lists.uss:56-66 Playful row hand face (W2: K1 → clear + sunk); TsListRow Chosen sunk effect (W2: K1/K4 — needs K1's «effect only on a parent glass» from the nested fix; then `Chosen` wears it); TsListRow:91 well `Wear("well","s",false)` (the sunk role; follows the same K1 fix); Mini.uss:61 56% (K1 token).
- left (clients/K5): TsNotice Look/Compact/Wide/Stack/Column/Below callers, TsListPoint `Ink` callers.
- W4 test notes: TsNoticeTests unaffected; MediaItemTimeSceneTests:256 OK (play-key Kind main when playing); TopBar disc size tests (SetDiscs now no-op), TsTimeline tests reading the raw ScrollView, PoiCardNavBarSceneTests:162.

### K4 W3 · fork A (Media, Page points, TsScroll, TsPeriodHead)
Paths under TileStories/Assets/Framework/Services/Runtime/Ui/Components/. Code only, not compiled.

### Fixed
- fixed: Media/TsPictureLink.cs:10,23-27,39 base raw `Button` + own `TsTap.Hook(this, null)` + `RemoveFromClassList(ussClassName)` → `TsPressable(Block, clicked)` + `Presses(this)` (same Style press; `Answer`, `clicked`, Block, names kept; `Answer` now inherited) [items 11, 19] — screens: item-page point links, card related block, gallery Pages/TapLooks
- fixed: Media/TsPictureLink.cs:26 + Media.uss:64-76,84 plink plate opaque `--ts-surface` (stacked `--ts-surface-2`) + own `--ts-ink-3` outline → `TsSurface.Glass(this, true)` (the one glass by its volume), USS face `var(--ts-clear)`, own border removed; picture grounds kept (media) [items 3, 6, 26] — screens: same
- fixed: Page/TsPointMarker.cs:11,26-30,40 base raw `Button` + own `TsTap.Hook(this, null, _disc)` → `TsPressable(Block, clicked)` + `Presses(_disc)` (`Answer` inherited; ComponentGalleryTapLooks reads it) [items 11, 19] — screens: CameraPageView, EntryPreview, MediaItemPanel, gallery Pages/TapLooks
- fixed: Page/TsPointMarker.cs:86 path button `new TsButton("", "glass")` → `new TsButton("") { Act = TsButton.SecondaryAct }` (kit maps secondary → tonal: look follows the default) [acc 2] — screens: path markers (MediaItemPanel, gallery Pages)
- fixed: Media/TsMediaTile.cs:154 `new TsIconButton(TsIcons.Play, "main")` → `{ Act = TsIconButton.MainAct }` [acc 2] — screens: wide media tiles (MediaTileView, gallery Timeline)
- fixed: Media/TsMediaFrame.cs:32-33 `_picture.RadiusToken = "--ts-radius-m"`, `_picture.Motif = "soft"` removed → TsMaskedImage defaults (radius-l, the look's motif) [acc 2] — screens: every media frame (card images, PicturePiece, gallery Helpers/Pages/V12Page)
- fixed: Media/TsMediaFrame.cs:114-120 `Bleed` radius swap removed; Bleed keeps its class only (name kept) [acc 2] — screens: bleeding media frames
- fixed: Page/TsPointList.cs:57 `TsTap.Hook(..., look: TsTap.Looks.None)` → default press [acc 2, item 19] — screens: item page points panel (MediaItemPanel, gallery ItemPage)
- fixed: Page/TsPointList.cs:102 `TsMediaFrame.Thumb(thumb, "round")` → `TsMediaFrame.Thumb(thumb)` (kit default radius) [acc 2] — screens: same
- fixed: Media/TsMiniPlan.cs:58 wall tile `TsPanel { Pick = ComponentPicks.Search }` → `new TsPanel()` (the panel's one glass) [acc 2, item 6] — screens: wall plan (WallPlanFlow), Find minimap (MinimapView)
- fixed: Media/Media.uss:4-7,13,51 + TsMaskedImage.cs:16-19 + Dev/ComponentGallery/ComponentGallery.uss:41 `--ts-masked-rise/-scrim/-scrim-start/-dim` (theme prefix in a kit sheet) → part properties `--masked-rise/-scrim/-scrim-start/-dim`, every reader renamed [item 36] — screens: card images, PicturePiece, hero, gallery Pages motif

### Left
- left (K1, W4): TsParts.ContractNames lists `--masked-motif` only; the new `--masked-rise/-scrim/-scrim-start/-dim` need `--masked-` as a contract prefix there (K1 utility) if a guard checks contract names.
- left (K5): ComponentGallery.uss:41 `.cg-motif-look { --masked-scrim }` — the demo sets a kit part's look from a demo sheet [item 9]; renamed only so it keeps working; the demo should show the kit's `ts-masked--scrim` form instead.
- left: Page/TsPointList.cs:63-96 hand-built entry rows kept: TsListRow has no picture crop box (`point.Box` sets backgroundSize/position on the thumb), no heading-role words, and no body text + picture link under the row; using it needs new args → a kit row form «point entry» (K4 next round). The `TsPanel("nested")` highlight (:70) stays (K1/K3 make nested an effect).
- left: Media/TsMediaTile.cs:77-84 + Media.uss:163-179 hand-built corner disc — needs a kit round mark that hosts an animated icon (TsStatusDot disc / TsIconButton main) [item 12].
- left (K1): Weight/Align/Quiet → type roles: TsPictureLink.cs:15, TsPointMarker.cs:16, TsPeriodHead date, TsMediaFrame.cs:85 `Quiet`.
- left (K1): numbers → tokens: Media.uss `.ts-media-tile--big { flex-grow: 1.3 }`, TsMiniPlan.cs:36 fallbacks; TsScroll.cs:18 `GlideEase` curve (motion token).
- left (K1): TsPointMarker.cs:17-18 TsHalo `Soft`, `SoftBlurFamily` args (halo role).
- left (K2): Timeline.uss `.ts-period--cta > .ts-period__key` lit face set from the head → TsPeriodKey's own lit state.
- left (clients): TsScroll.MaskFade form passed by MediaGalleryPage, PathListView.
- left (K1): Media/TsMiniPlan.cs:328 cone alpha raw (item 21).

### K4 W3 · B (TsTopBar, TsTimeline, TsNavBar)
- fixed: Page/TsTopBar.cs:416 `new TsDivider(TsDivider.Light) { Fine = true }` → `new TsDivider { name }` (kit default line) — screens: every head with Filters (Find/Media/Stories lists)
- fixed: Page/TsTopBar.cs:626 Pinned form `TsSurface.Wear(this, "sheet", "l", false)` → `TsSurface.Wear(this)` (the one glass; sheet glass is paper only; Playful now gets the glass hand frame) — screens: every TsScrollPage pinned head, gallery Pages
- fixed: Page/TsTopBar.cs:663 `SetDiscs(size)` keeps its signature, no longer applies the size (demo = app: Slot's default wins) — callers to drop: ComponentGalleryLevel4:68, Pages:833/839, Sheet:169, Templates:21/97, V12Page:413 (K5), TsItemPage:118 (K3) — screens: demo pages + item page heads (discs m → s)
- fixed: Timeline/TsTimeline.cs:70 raw `ScrollView(Horizontal)` + hidden scrollers → `new TsScroll(ScrollViewMode.Horizontal) { name = "track" }` (public `Track` stays typed ScrollView; TsScroll : ScrollView) — screens: story timeline block, Media timeline, gallery Timeline
- fixed: Timeline/TsTimeline.cs:91 `new TsBadge("", "strong") { Tight = true }` → `new TsBadge("")` (default form) — screens: Media timeline now tag, gallery Timeline
- fixed: Timeline/TsTimeline.cs:172 `TsTap.Hook(..., look: TsTap.Looks.Shade)` → kit default press — screens: Media timeline lanes
- fixed: Timeline/TsTimeline.cs:213 lane card `TsSurface.Wear(card, "card", "s")` → `TsSurface.Wear(card)` (one glass) — screens: Media timeline, QuickFacts, gallery Timeline
- left: Timeline/TsTimeline.cs:212 the now lane keeps its state face `ComponentPicks.SubRowDay` (kit row) with size "s"; the other lanes are now default "m" radius → K1/K2: one card radius for both (state face by pick, size by default)
- left: Nav/TsNavBar.cs:284 `item.Icon.style.opacity` 0/1 (item 21): PoiCardNavBarSceneTests.cs:162 reads resolvedStyle.opacity; change with the test in W4 (visibility instead)
- left: TsNavBar Look option fields (option sheet), DiscBlur/Blur dead layer (redundant), Body worn twice (K1 utility), nav item rebuilt beside TsIconButton (developer/K2); no button kind is passed in TsNavBar (KitDisc uses the default)
- left: TsTopBar.SetLook capsule (clients C1/C2/C4), MaxOpacity (demo only), Page.uss:82/:209 restyles of TsChipRow/page-view row (K2/K5), TsItemPage Surface strings (K3), Weight/number items (K1)

### K4 W3 fork C (TsPlaceFloat, TsShowFrame, TsVoiceRecorder, TsVoiceWave, Gestures, World container)
- fixed: Balloon/TsPlaceFloat.cs:119,373,387 `TsTap.Hook(..., look: TsTap.Looks.None)` ×3 → `TsTap.Hook(...)` (kit default press) [acc 2, item 19] — screens: On-tap panel + bunch, V12Page
- fixed: Balloon/TsPlaceFloat.cs:454-480 no-picture plate: baked opaque `Fill(ThemeColour.Opaque(--ts-surf-glass-panel))` image → `TsSurface.Glass(_face, true)` + no image (the one glass on its volume); the contrast ramp now samples `SurfaceRule.TryGlass(GlassTint)` (fallback GroundToken). Picture path unchanged (`Glass(_face, false)` + baked picture) [acc 3, items 6, 26; plan row 9] — screens: On-tap panel without a picture, V12Page. Check in prints: PlaceFloat.uss:8 sets the plate volume `--vol: "picture"` in glass-vol looks; the words lose the baked shade ramp on glass (they read on the glass by kit ink); `RampAlpha/RampMet` still computed
- fixed: Talk/TsVoiceRecorder.cs:65-67 plate, pill, lock `TsSurface.Wear(e, "stack", "l")` → `TsSurface.Wear(e)` (the one glass; radius l → the kit default m) [acc 2] — screens: Guide panel recorder (GuidePanelView), gallery Pages recorder
- fixed: Talk/TsVoiceRecorder.cs:48-53,299 private `Tool(icon, kind, …)` "glass"/"main" → `Tool(icon, act, …)` with `TsIconButton.SecondaryAct` / `MainAct` (`Act` role; same kinds) [acc 2] — screens: same
- fixed: Talk/TsVoiceWave.cs:82-86 `Pulse` scaled with no gate → `UiMotion.Plays(ring, MotionRule.FollowVoice)` else scale 1 (Reduce Motion holds the ring still) [item 15] — screens: Media audio piece (AudioPiece)
- fixed: Gestures/LongPress.cs:11-12, SwipeGrabRule.cs:9, SwipePageRule.cs:10-12 thresholds → values written once in GestureRule (`LongPressSeconds/LongPressSlop/SwipeSlop/PageMinTravelShare/PageMinSideways/PageEdgeResistance`); old names kept, pointing there [acc 3] — no screen change
- left (K2): Talk/TsVoiceRecorder.cs:269-270 `_center.Glyph.Filled`, `_play.Glyph.Filled` reach-in: TsIconButton fills playback only for kind main; these are secondary
- left (K2): Show/TsShowFrame.cs:38-40 + Show.uss:22-38 inline close-disc width/height/radii and re-pad — needs a TsIconButton role "close on a frame"
- left (test only): Show/TsShowFrame.cs:73 `Tint` (MediaB1Options only) — redundant
- left (K1): TsVoiceWave Pulse grow 0.06f (AudioPiece.cs:53, client C3) → token; TsVoiceRecorder WavePitchTargets/TickMs/Cancel/LockTargets; PlaceWorldGroup.cs:43 1.15/1.18/0.66; StandingFlow.cs:130 figures; PlaceFloat.uss:13 1px; TsPlaceFloat.cs:320 + `Quiet` role; TsVoiceRecorder `Align`/ink colours → type roles
- left (kit part missing): TsPlaceFloat raw `Image` face + portrait round crop (no kit picture part carries the baked ramp); own unroll animation (needs an «unroll» EffectRole); eyebrow Sprite icon (needs category symbol by function, client OnTapView); `bool bunch`/layout ctor args (form from the look's recipe; demo and app compute it the same way via OnTapComposeRule)
- left (C3): TsVoiceWave.AccentClass set by AudioPiece.cs:97 (client)
- left: TsVoiceRecorder.BlurUnder filters siblings (needs TsVeil glass form to own the blur under); WorldPiece dash on spacing tokens vs line dash tokens (prints)
