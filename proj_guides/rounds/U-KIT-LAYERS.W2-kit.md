# U-KIT-LAYERS · W2 audit · kit K1-K4 (fresh auditor, read only, 29 Dec 21:10)
Scope: K1 (theme, L1, L2, utilities), K2 (L3), K3 (L4 first half), K4 (L4 second half + Icons, Gestures, World container), working tree as it is now. Paths under `TileStories/Assets/Framework/Services/Runtime/Ui/Components/` unless written in full.
Format: file:line · checklist item · what · W3 fix (W3 criteria) · screens.

## (b) W1 changes: verdict
### Wrong or incomplete (6)
- Talk/TsBubble.cs:134-136 (K1 change 8) · 21 · the tail is painted with `p.fillColor` = the glass tint at the RAW `--ts-surf-glass-a`, but the body beside it is drawn by TsVolume through `VolumeRule.Seen` (TsVolume.cs:341-346). In Linear the tail shows at a different alpha than the body: a seam where the tail meets the bubble · K1: the tail's fill goes through `VolumeRule.Seen(face, ground)` the same way TsVolume does (one helper for both, no second alpha rule), or TsVolume draws the tail · DialogueBlockView, CardAskOfferView, GuidePanelView, gallery Marks/Pages.
- Lists/Lists.uss:33,69 (K1 change 6) · 19, 24 · plan row 5 says «no own face + the **sunk** effect, accent bar kept». Only the face was removed: the chosen row now differs from the other rows by the 3 px accent bar alone (it lost its state face, and nothing adds the sunk effect) · K1/K4: `TsListRow.Chosen` wears the sunk effect by role inside the kit (TsSurface sunk / a `ComponentPicks.RowChosen` row), no client arg · ChooseView, MainScreenHost lists, poll block, ResultsListView, media gallery/item.
- Lists/Lists.uss:56-63 (K1 change 7) · 6 · Playful pressed/focus/chosen row frame now paints a GLASS hand face (`--ts-surf-glass-tint` at `--ts-surf-glass-a`) on a row that already sits on its list's glass = double glass in Playful. K1's own reasoning for change 3 and 9 («a glass hand face would be double glass») applies here · K1: `--hand-face: var(--ts-clear)` + the sunk effect of row 5 · same as above, Playful looks.
- Chips/TsChipRow.cs:14-46 + Chips.uss:42,53 (K2 change 1) · 1, 6, 26 · the fade is rebuilt (own `FadePainter` on a raw element that borrows `ts-fade`'s properties) instead of using the L1 part, and it still PAINTS a colour strip: `--ts-page-ground` at the glass alpha. On `.ts-screen--page` the page ground is the glass tint (Page.uss:213), so over a panel it is a second glass strip; decision MD-170 says on glass the content fades by alpha, never a painted piece · K2: the row scrolls in `TsScroll` (see raw ScrollView below) and fades with `TsScroll.MaskFade` (content alpha, FadeEdgeRule), the painted fade goes; `--ts-chiprow-fade` removal itself is fine (only the token_lint baseline names it, W4) · Find/search chips, filters, Media chips, gallery Level4/Pages/Sheet/Situations/V11.
- Page/TsItemPanel.cs:84 (K3 change 1) · acc 2, 6 · `new TsPanel()` → `new TsPanel("nested")` ADDS a kind argument and a raised effect (shadow) that no decision names (visible change without prints), and the card still wears a second glass over the panel's glass (item 6 not fixed). Also `nested` = Raised in TsSurface.cs:161 but «sunk» in kit_lint ROLE_KEYS (K3 noted) · K1/K3: no argument; TsPanel decides its nested role from its parent (`SurfaceRule.StepOn(parentDepth, …)` already exists) and a panel on a panel wears the effect only, no second face; until then the kit default (`new TsPanel()`) stays · Media item page, invite cards (MediaItemPanel.cs:353).
- Surfaces/TsVeil.cs:24 (K1 change 12) · 21 · right by the rule, but two callers now get the one glass in a way that breaks it: `Show/TsDemoHand.cs:153` `Veil.style.opacity = opacity * _veilShare` multiplies the one glass (the volume) by a style opacity, so the veil never shows the token alpha; `Card/Runtime/Navigation/Screen/CardMenuOverlay.cs:57` names it `Scrim` but builds the default glass form · K3: the demo-hand veil fades in by kit motion on the scrim form (or the glass at full token alpha), no style.opacity on a face; C1 checks the card menu wants the scrim · gallery Marks demo hand, helpers; POI card menu. W4 prints: dark looks move from `--ts-veil-glass` .82 to the one glass .69 (Glass dark) / .75 (Playful dark).

### Small (1)
- Surfaces/TsMaterial.cs:21 (K1 change 1) · 24 · `Wear(el, "")` returns before `TsSurface.Glass(el, false)`: a material taken off keeps its glass and frame · K1: clear the glass on the empty kind · card on the wall, fun-fact block.

### Right (checked, no break, no name other code uses deleted)
K1 2, 3, 4, 5, 9, 10, 11, 13 · K2 2 (switch hand face) · K3 2, 3 (`CardStrings`/`AppWords` live in Services/Runtime/Words: same assembly) · K4 TsMini/TsTransfer/TsShowFrame `Minor` (= Size "s", TsIconButton.cs:81, TsButton.cs:62), TsTransfer weight, TsMediaTile badge (default form "tag", TsBadge.cs:23), `.ts-media-tile__corner` radius, TsMiniPlan `.ts-mini-plan--wall` (token in theme l. 631), TsNavBar KitDisc/label weight (`.ts-type--weight-bold` Type.uss:45), TsTopBar Slot/Chevron, TsTimeline divider (`Down` TsDivider.cs:94), TsPlaceFloat `__scroll` absolute (class set at :393, direct child), TsVoiceRecorder glow (`.ts-halo` absolute Surfaces.uss:234), WorldPiece `Px(token)`.
- Note: K4.A line numbers for `Page/TsPointList.cs` (141, 147-168, 154, 186) do not match the file (111 lines): the tap hook is :57, the nested highlight :70. W3 must re-locate them.

## (a) Misses not in the K1-K4 findings (24)
### K1
- TsTones.cs:11,13 · 22 · `Ink(Inverse)` and `Bar(Inverse)` return `--ts-surface` (a face token used as an ink: the item-22 example; plan row 14 only says «not a face») · K1: one inverse ink token in the theme, TsTones reads it · inverse-tone texts/bars (notices, badges on accent).
- Surfaces/Surfaces.uss:294 · 13, 36 · Playful `.ts-style-balloons .ts-over-content { --ts-surf-panel: var(--ts-surf-glass-tint) }` redefines a theme token in a style branch inside a kit sheet · K1: the Playful value lives in the theme asset (regen), the rule goes · Playful content over the scene.
- Surfaces/Surfaces.uss:304 · 14, 3 · `.ts-surface-edge--picture { border-width: 1px }` raw number · K1: `var(--ts-line-width)` (or the glass edge width token) · On-tap panel picture edge.
- Surfaces/TsGrabber.cs:36 · acc 2, 19 · `TsTap.Hook(..., look: TsTap.Looks.None)` tap look enum · K1: the grabber's press = the kit default (or None becomes TsGrabber's own default inside TsTap by role) · every sheet grabber.
- Theme.default.uss:3113/3318 and 3623/3906 (`--ts-topbar-over-media`) · 23 · one value in light and dark of each style (the item-23 example); not in K1's list · K1: confirm «over media is always dark» is decided (decision ID) or give it per-mode values · top bar over a picture (card hero, media item).
- Components.uss:37 · 14 · `.ts-celebrate__panel { width: 72% }` raw share (no owner names it; kit-level sheet) · K1: token · celebration panel.

### K2
- Buttons/TsButton.cs:72 · TsChip.cs:132 · Fields/TsField.cs:29 · Controls/TsSlider.cs:90 · Buttons/TsIconButton.cs:25 (`_labelWeight = "bold"`) · 16, 32 · weight set by code on top of a type role (the same class K3/K4 list for their parts; K2 called them «own states», but only the chosen/checked swaps are states) · K1 type roles own the weight, then these lines go (W3 «weight by argument → type roles») · every button, chip value, field message, slider pin, labelled icon button.
- Messages/Messages.uss:134 · 26 · `.ts-status-dot--stop` disc painted `--ts-surface` (opaque) · K2: the disc wears the one glass (`TsSurface.Glass`) / the sunk pick, bg clear · sub-row stop dots, wall rows.
- Messages/Messages.uss:87 · 14 · `.ts-status-dot--disc > .ts-status-dot__mark { 55% }` icon share literal (K2 listed the avatar 58% only) · K1 token, K2 reads it · status discs.
- Messages/TsProgress.cs:276 · 34 · step caption `Ellipsis = true` · K2: drop-whole rule (or list the case as decided in kit.md) · steps progress (Guide/Games).
- Chips/TsChipRow.cs:18 · 11 · raw `ScrollView(Horizontal)` where `TsScroll` (horizontal mode, TsScroll.cs:28) exists · K2: `new TsScroll(ScrollViewMode.Horizontal)`; keep the `Scroll` property name (API) · every chip row.
- Buttons/TsAvatarButton.cs:10 · 11 · derives from raw `Button` + own `TsTap.Hook` (:67) instead of `TsPressable` · K2: TsPressable base, `Answer` kept · avatar buttons (Guide, nav).

### K3
- Nav/SubRowView.cs:62 · 11 · raw `ScrollView(Horizontal)` for the slide · K3: `TsScroll` horizontal; `Slide` name kept · sub-rows (Media/Find filters, On-tap kinds).
- Balloon/Balloon.uss:27-28 · 13, 22 · `.ts-mode-light/.ts-mode-dark .ts-full-balloon__name` ink chosen by a mode branch, dark = `--ts-bg` (a ground token as ink) · K1 per-look ink token (on-balloon ink), K3 one rule · On-tap balloon names, V12 page.
- Mini/TsFloatPlayer.cs:29 · acc 2, 19 · `look: TsTap.Looks.None` · K3: kit default press · media float player.
- Page/TsEmptyState.cs:24,27 · acc 2, 16 · `Align = "start"` on title/line · K3: the role's default alignment · every empty state.
- Nav/TsFilterPanel.cs:27 · 16 · `Caps = true` on the eyebrow role · K1: the eyebrow role owns its caps · filter panels.
- Show/TsDemoHand.cs:49 · 16 · `Label.Text.Align = "center"` · K3: role default · demo hand pill.
- Edge/EdgeIndicatorView.cs:276,373,379 · 21 · glow, chevron run and streak faded by `style.opacity` (K3 listed :394 only) · K3: check in Linear prints with :394; glow through VolumeRule.Seen if it is a face · Helpers edge pill.

### K4
- Nav/NavBarLookRule.cs:46 · 22 · `DiscInk` returns `--ts-surface` as an ink · K1 ink token (same as TsTones) · main screen bar, POI card bar.
- Balloon/TsPlaceFloat.cs:119,373,387 · acc 2, 19 · three `look: TsTap.Looks.None` hooks (face, portrait frame, body) · K4: kit default press · On-tap panel and bunch.
- Balloon/TsPlaceFloat.cs:320 · Media/TsMediaFrame.cs:85 · 16 · `Quiet = true` on the body/caption role · K1 role (quiet ink by role) · On-tap subtitle; media «unavailable» line.
- Media/Media.uss:13,51 · 36 · `--ts-masked-scrim`, `--ts-masked-dim` defined in a kit sheet with the theme prefix · K4: part properties without `--ts-` (`--masked-dim`) or theme tokens · card images, PicturePiece, hero.
- Mini/Mini.uss:61 · 14 · `.ts-mini--pop-media .ts-mini__pop { width: 56% }` raw share · K1 token · card Mini.

## Counts
W1 changes checked: 35 (K1 13, K2 2, K3 3, K4 17 incl. forks) · wrong/incomplete 6 · small 1 · right 28 · K4.A stale line numbers 1 file.
New misses: 24 lines (K1 6, K2 6 incl. 1 line of 5 weight sets, K3 7, K4 5).
Checked, no new hit: raw colours in C# (only TsMiniPlan cone, listed), inline layout numbers (none), local icons (only TsPageLink PNG, listed), local motion (tickers listed by K2), World container and Gestures (K4 lists complete), literal visitor words (none beyond DownloadsView, listed).
