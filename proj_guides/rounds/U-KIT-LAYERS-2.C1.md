# U-KIT-LAYERS-2 · slice C1 (Card)
Status (newest on top):
- 04:10 · wave 2 done: every K1/K2 wave-3 door swapped; NavTint deleted; compile Card, Tests.Runtime, Editor.Tests 0 errors; kit_lint Card: 8 lines left (below) · next: close
- 03:10 · wave 1 done: compile Card + Tests.Runtime + Editor.Tests 0 errors; findings + roles asked below · next: wave 2 swaps when the roles land
- 02:30 · done: K1 roles taken: 4 TsPanel("nested") → TsPanel() (kit nests by context), 23 page strip → TsWash.TileStrip · next: K2 APIs (family ink, TsTap role, halo, sheet door), final compile when Services compiles (now red in K2 TsCommandRows)
- 02:10 · done: 19 card-on-wall enter = the look's enter_panel role (FromTheStyle), Status current step = caption-label role (no Weight), MediaPreview overline = K1 role «overline» · next: wait K0/K1/K2 APIs (Services tree mid-edit: compile red in EdgeIndicatorView, not Card)
- 01:55 · done: 14 PlaceInAr Act, 15 MediaTileView no size, 24 PieceBarGap token, 11-12 FunFact no solid/frame, 26-27 CompactRowView on TsListRow + TsIconButton (own pressables + USS faces gone); Card compiles 0 errors · next: kit APIs from K1-K5 for 1,2,10,13,16,20-23
- 01:35 · started: reading audit-clients Card 1-32 + Card code · next: fix the C1-owned lines

Paths under `TileStories/Assets/Framework/Card/Runtime/`. Numbers = `U-KIT-LAYERS.audit-clients.md` § Card.

## Changed (wave 1)
- 11-12 `Blocks/About/FunFactBlockView.cs`: no `Kind = flips ? "nested" : "solid"`, no `TsMaterial.Wear(.., "frame")`; the box is `new TsPanel()` (the kit nests by context); postcard keeps `Tilted` (decided U-CL-CARD-3, `--ts-el-postcard-tilt`). Look change: the postcard loses its paper + tape → print fun_fact postcard, 4 looks.
- 14 `Blocks/Ar/PlaceInArBlockView.cs:82`: `Act = placed ? SecondaryAct : MainAct` (no kind swap).
- 15 `Blocks/Media/MediaPreviewView.cs:191`: `new MediaTileView()` (no size key; compatible with C3 dropping the parameter).
- 24 `Sheet/Screen/PoiCardSheetView.cs:369`: `PieceBarGap` = `KitTheme.Number("--ts-space-2")` (static property; AppShell FormatsSceneTests:167 reads it unchanged).
- 26-27 `Sheet/Screen/CompactRowView.cs` + `CardParts.uss`: the row is the kit `TsListRow` (icon by function with the family ink via `TsIcon.Ink`, words, line = format/minutes, `TsChevron` Secondary as Trailing, teaser = `WordsPart.Ellipsis`) and the full-view button is a kit `TsIconButton(TsIcons.FullScreen)` beside it. Own TsPressables, own glyph, NavTint and the 8 face/hover/type USS rules are gone; USS keeps place only. Public API kept (Root, Toggle, Words, Meta, Icon, Chevron, FullView, Toggled, FullViewRequested) for ExpandableBlocksTests, CardGalleryChecks, PoiCardExpandableSceneTests. Look change: full-view = the kit's glass disc; words = the row's `label` role → print a compact row closed/open, 4 looks.
- 28 + K1 note: `TsPanel("nested")` → `TsPanel()`: FunFactBlockView:102, CollectBlockView:48, KnowledgeCheckBlockView:77, PersonBlockView:35 (the kit nests a panel in a glass itself).
- 19 `OnWall/World/CardOnWallView.cs:17,51`: `Enter = EffectRoleRule.FromTheStyle` (the look's `enter_panel` role); `EnterPremium/EnterPlayful` and the IsPlayful branch are gone. Motion change in Premium: rise → grow (the kit's enter_panel).
- 20 `Navigation/Screen/NavBarView.cs:21`: `Halo = true` dropped (K2: inert). K2 may now delete `TsNavBar.Halo`.
- 23 `Sheet/Screen/PoiCardSheetView.cs:205-209`: `TsWash.TileStrip("poi-card-page-strip", _pageStrip)` (K1 door).
- 31 (literals only) `Blocks/About/HeaderBlockView.cs:335` `Every(UiMotion.PaintMs)`, `Elements/ElementMotion.cs:46` `Every(UiMotion.FrameMs)`; both loops are already gated by `UiMotion.Plays` (Reduce Motion). The loops themselves stay until a kit motion part exists.
- (lint category «TsText Weight per instance») `Blocks/About/StatusBlockView.cs:89`: current step = role `caption-label`, else `caption` (no Weight). `Blocks/Media/MediaPreviewView.cs:43`: `"eyebrow" { LeadRule = true }` → K1 role `"overline"` (note: overline forces capitals in every look).

- (K0 rule 28a, Architect call «main = CTA») `Blocks/About/ActionsBlockView.cs:63`: sticky CTA `new TsButton(words, "cta", ..)` → no kind (main act). Look change: the sticky CTA loses the lit (gold lights) face unless the kit's main carries it → print actions_sticky_cta, 4 looks.
- (K0 rule 28a) `Sheet/Screen/CardTextView.cs:212`: `TsText.FlushClass` / `ParagraphClass` → `UnityBox = false; Paragraph = true` (the TsText members).

## Roles C1 needs from the kit (wave 2; each names the Card lines it replaces)
- **Family ink on TsText** (K1, Type) — e.g. `TsText.Ink = "<family token>"` like `TsIcon.Ink`, resolved under the part's theme and kept on a mode change. Replaces `NavTint.Ink` (1) at CalloutElement:81, LineElement:66, ListElement:91, ProseElement:63-65, PullQuoteElement:78, NavContentsBlockView:79, CardPagerView:64, and the inline resets (2) CalloutElement:87, LineElement:54,65, ListElement:28-29, ProseElement:71-72, PullQuoteElement:84, BlockStackView:345. Then `NavTint` keeps only `Icon` (already TsIcon.Ink) or goes.
- **Family fill on a badge/chip/line** (K1, Chips / TsDivider) — replaces `NavTint.Fill` at ListElement:92, SectionOpenerView:28-36,64-65 (the filled family pill and line).
- **TsTap block role** (K1, Buttons) — a tap on a whole block/picture with no press face, by role (e.g. `TsTap.Block(target, action)`), replaces `look: TsTap.Looks.None` (13) at FunFactBlockView:115-116, QuickFactsBlockView:86, MediaPreviewView:48, ComposedBlockView:71, ItemTap:24, CardTextView:69.
- **Callout tone role on TsPanel** (K1, Surfaces) — replaces CalloutElement:44-45,70 `Panel.Kind = well / ink / solid` by tone (10).
- **TsBadge «verified» role** (K1, Chips) — replaces SourcesBlockView:50 `Confidence.Form = verified ? "strong" : "tag"` (16).
- **Read state on TsListRow** (K2, Lists) — unread bold / read regular; replaces NavContentsBlockView:205 `WordsPart.Weight = read ? "regular" : "bold"`.
- **Chrome role carried by the kit bars** (K0/K2, c) — TsNavBar and TsSheet carry `TsSurface.ChromeClass`/`OverContentClass` themselves; then NavBarView:22 and PoiCardSheetView:166 drop `AddToClassList(TsSurface.OverContentClass)` (21). Today the class still feeds Surfaces.uss:302 (Playful panel tint), so C1 keeps it until the bars carry it.
- **TsSheet paper door** (K1, Surfaces/TsSheet) — e.g. `TsSheet.Paper(el)`; replaces PoiCardSheetView:199-200 `AddToClassList(TsSheet.PaperClass)` on PageSlot and the stack scroll (22).
- **TsTopBar.ShowTitle** (K2, Architect call) — then CardFlowHeader:61 `Bar.SetLook(!half, half)` and TakeoverView:99 swap (wave 2).
- **Block frame = kit panel** (K1/K2) — BlockFrame.cs:31 inserts a TsVeil behind each block (25); needs the kit's block frame part (a TsPanel that owns emphasis), then BlockFrame uses it.
- **World card frame** (K2/C3, world container) — CardOnWallView:83-84 `TsMaterial.Wear(_frame, "frame")` and the size numbers 390 x 560 / 280 (17-18): the container's card page part + tokens.
- **TsText roles for the card's paragraph kinds** (K1, Type) — CardTextView takes kit class strings (`ts-type--lead` + `--weight-regular`, `--title` + `--italic` + `--weight-regular`, `--body` + `--italic`, `--quote`, `--lede`) from FunFactBlockView:103-104, PullQuoteBlockView:28-29, CalloutElement:29, ProseElement:24, PullQuoteElement:28; needs one role per kind (or the Architect folds serif/minimal into the kit «quote»), then CardTextView takes a role.
- **TsBubble thread holder door** (K2, Talk) — replaces DialogueBlockView:51 `AddToClassList(TsBubble.ThreadClass)`.
- **TsTopBar host door** (K2, Page) — replaces CardFlowHeader:44 `sheet.AddToClassList(TsTopBar.HostClass)`.
- **Family ink on TsListPoint / TsDivider by role** (K2 Lists / K1) — K0 28a flags ListElement:30,85,86 (`TsListPoint.Ink`, `.Size`), PullQuoteElement:76 and OpenSectionView:103 (`TsDivider.Colour` = family token); same «family ink» role as above.
- **Theme tokens** (K0) — ElementTokens.uss:8-40 (19 `--ts-el-*`, preview, page-card-gap, raw px) (3-5), Components.uss leading per element (6) and drop-cap sizes (7), HeroWordsOnPicture.cs:14-21 numbers (29). C1 then deletes the local definitions.
- **TsText on-picture halo** (K1, Type) — HeroWordsOnPicture.cs:130-145 halo twin label (30).

## Not changed (reason)
- 8-9 `.ts-el*` / `.ts-composed*` / `.ts-page-foot` names in Components.uss (78 selectors) and `.ts-strip--settling`: Architect call (move into the kit or rename `card-*`); a rename touches tests and the Editor previews, so not in a code-only slice without the call.
- 32 CardMenuOverlay scrim clear: open developer decision.
- Doubtful: ElementStyle.cs:28-44 / BuiltInElements.cs:38-53 (authored per-row tone/size/align/width/frame, ref `_3.3 R14.2`), BlockFrame.cs:38-41 emphases: Architect (decision id or kit default).
- `Card/Dev/CardGalleryHarness.cs:77-81`: Card/Dev is K3's folder in this round (Card/Dev harness incl. Best of).

## Wave 2 (K1/K2 wave-3 doors swapped; paths under `Card/Runtime/`)
- **Family ink** `TsText.Ink` / `TsIcon.Ink` / `TsDivider.Ink`: CalloutElement (Title), LineElement, ListElement (TsListPoint.Ink already; NavTint inks dropped), ProseElement (paragraphs + DropCap; DropCap is now a TsText), PullQuoteElement (Mark = TsIcon.Ink, Bar.Ink), DividerElement, OpenSectionView, NavContentsBlockView, CardPagerView (glyph Ink). Inline `style.color` resets gone (BlockStackView:345 too). **`NavTint.cs` (+ .meta) deleted**: no reader is left; SectionSheets.Tint is gone.
- **SectionOpenerView**: the pill is `TsBadge { Fill = family }` (icon by function, name = badge words with `card-section-opener__name` for the display face, meta = TsText.Ink in `<token>-ink`), the line is `TsDivider { Ink = family }`; PoiCard.uss drops the pill padding and icon margin (place only). Public API: Pill is now a TsBadge, Icon a TsIcon, Line a TsDivider (SectionSheetSceneTests reads Pill/Name/Meta: compiles).
- **TsTap.Block**: FunFact ×2, QuickFacts, MediaPreview, ComposedBlockView, ItemTap, CardTextView.
- **TsPanel.Tone**: CalloutElement (`KindOf` removed; the panel starts at the kit default). **TsPanel.Postcard**: FunFact `Box.Postcard = !flips` (paper + tape + tilt back).
- **TsBadge.Verified**: SourcesBlockView. **TsSheet.OnPaper**: PoiCardSheetView (PageSlot, Stack.Scroll).
- **Paragraph roles**: CardTextView takes `(paragraphClass, role)`; FunFact `fact`, PullQuoteBlock `quote-serif` / `quote-minimal`, Callout and StoryChapters `body`, Prose `body`/`lede`, PullQuoteElement `quote`.
- **HeroWordsOnPicture**: the dead twin-label halo deleted (LayHalo, Mirror, HaloFaceOf, HaloLayer, the halo font props); Media.uss halo-layer rules gone. `HaloLabels` is now always empty; `HaloClass` and `HaloReach` are kept because Services tests read them (ThemeTypeTests:60-85 still asserts `haloCopies > 0`, which has been false since W3's `LayHalo(false)` → that test's owner drops the precondition). Card tests: the [Ignore]d two-layer-halo test + its RingCover helper deleted, the HaloLayer translate assert removed (PoiCardHeroSceneTests).
- **TsTopBar**: CardFlowHeader `ShowTitle(!half); PathOnPicture = half`, `TsTopBar.HostOn(sheet)`; TakeoverView `ShowTitle(shown)` + `PathOnPicture = false`.
- **CTA**: ActionsBlockView sticky `Act = TsButton.CtaAct` (the decided gold is back).
- **TsListRow.Read**: NavContentsBlockView (`ReadClass` = `TsListRow.ReadClass`, `IsRead` = `Button.Read`).
- **TsBubble.ThreadHolder()**: DialogueBlockView. **TsWorldCard**: CardOnWallView (frame, size and hero from the kit; `DesignSize`/`HeroPx` alias the kit's).
- TestKit allowances lowered for the Card rows that are now 0 (KitUseAllowances G-L/G-C: HeroWords, CardTextView, Callout, Line, List, Prose, PullQuote, NavTint, BlockStackView; UiKitGuardTests: HeroWords removed, CardOnWallView 2→1).

## Left after wave 2 (kit_lint, Card)
- `bar/divider Ink/Paper =` ×6 (CalloutElement:66, DividerElement:20,23, PullQuoteElement:74, OpenSectionView:103, SectionOpenerView:55): the family token from data is content (K1: «an Ink given a block family's token is content») → **K0**: exempt `TsDivider.Ink` from that old rule.
- `TsSurface.OverContentClass` NavBarView:22, PoiCardSheetView:166: TsNavBar now carries ChromeClass itself, but Surfaces.uss:302 (Playful panel tint) still keys on `.ts-over-content`, and TsSheet carries no chrome role → **K0/K1**: key that rule on `.ts-chrome` and give TsSheet the role; then C1 drops both lines.
- `TsListPoint.Size` ListElement:78 and every `ElementStyle` option (tone/size/align/width/frame) + BlockFrame emphases: the Architect's call says kit default unless a decision id. **No decision id found** (only `_3.3 R14.2`, a plan line; `_detail-card.md`, arquivo decisions searched). They are authored Editor rows with saved data. Dropping them from the look while the rows stay leaves rows that do nothing (editor-rows rule), so the whole option set (BuiltInElements fields, Editor rows, data keys, tests) has to go together. That is a data + Editor change, not a code-only swap → not done; recommendation: one S round «element look options out», or a developer decision that keeps them.
- Card element layer (78 `.ts-el*` selectors) → U-KIT-SKELETONS (Architect call). Drop-cap sizes in Components.uss (7) and ElementTokens.uss / HeroWords numbers → K0 tokens (listed in K1's token table).

## Print items for the close (4 looks)
fun_fact postcard (glass under the paper now), section opener (TsBadge fill, words now `small-label`), compact row closed/open, sticky CTA, callout tones, drop-cap paragraph and RichText drop_cap (DropCap is a TsText: check its size outside the element), nav contents read/unread, card on the wall (TsWorldCard; Premium entrance rise → grow), card menu scrim (32).
