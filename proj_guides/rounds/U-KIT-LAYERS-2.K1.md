# U-KIT-LAYERS-2 · K1 (kit L1-L3) · findings
Folders: `Ui/Theme`, `Ui/Components/{Surfaces, Type, Buttons, Icons, Chips, Controls, Fields}`, the L3 parts in `Messages` (TsProgress, TsRingMark) and `Timeline` (TsPeriodKey), `Ui/Shared`. Not mine: K2's folders, Dev/ComponentGallery (K3), generated theme + valores + kit_lint + kit.md (K0). Surfaces/SurfaceRule.cs + TsSurface.cs: K0 is editing them (chrome over content c), K1 left them alone.

## Status (newest on top)
- 02:08 · wave 3 done: Card's kit roles (below); TsField:272 + TsGrabber:36 on roles (28a); K0's renamed tokens checked wired in TsHalo/ReadAlongBandRule/AvatarBadgeRule; compile Services.Ui 0 errors; kit_lint 0 on K1 files · next: report
- 01:50 · wave 2 done: TsClock (Tick / Steps / Tween), chip words ellipsis by default, token requests for C1/C2/C3 · compile Services.Ui 0 errors · next: report
- 01:45 · done: TsText marked roles, TsIconButton field context from host, TsField tools by act, one kit clock in my parts, TsWash.TileStrip; compile Services.Ui 0 errors · next: report
- 01:35 · started · reading audit lines in my folders

## For the other slices: kit roles now available (use them, drop the argument)
- **TsText marked roles** (`TsText.MarkedRoles`): `"overline"` = eyebrow + caps + accent lead rule (replaces `"eyebrow" { Caps = true, LeadRule = true }`: TsScrollPage:38, TsFilterPanel:27, Card MediaPreviewView:43); `"gold-eyebrow"` = eyebrow + caps + gold (replaces `{ Gold = true, Caps = true }`: TsMini:134, Guide GuidePanelView:53); `"key-caps"` = bold key in capitals (replaces `"key-label" { Caps = true }`: SubRowView:153).
- **TsText Weight per instance** (demo pages, K3): `"label"` is already bold (drop `Weight = "bold"`); bold chip/key/small/caption/title = `"chip-label"`, `"key-label"`, `"small-label"`, `"caption-label"`, `"title-label"`; `Weight = "role"` is the default (drop it).
- **TsIconButton in a field**: a tool inside a TsField takes `Context = "field"` from its host on attach; nobody sets it. A quiet tool = `Act = TsIconButton.QuietAct` (not the kind `"plain"`).
- **TsButton / TsIconButton**: callers pass `Act` (main / secondary / quiet), never a kind; `KindOf(act)` is the one map (unchanged).
- **TsSegmented.Selected**: the kit default is already `"auto"` (per look); a page that sets "fill"/"thumb" just drops it (K3 :266).
- **TsWash.TileStrip(name, painter)**: the tile strip holder + row on the wash's classes (replaces Card PoiCardSheetView:205-209 building it from `TilesClass`/`TilesRowClass`; C1).
- **Clock**: `UiMotion.FrameMs` / `PaintMs` (K2 added them); TsReadAlong → FrameMs, TsLight + TsAvatarButton → PaintMs. Note: kit_lint G-T counts the two literals in UiMotion.cs (2, allowed 0): K0 allowance or K2.

## Wave 2: roles for the client slices (exact lines each replaces)
- **`TsClock`** (new, `Ui/Motion/TsClock.cs`, kit clock parts on UiMotion's two clocks):
  - `TsClock.Steps(el, last, show)` → a `Stepper` (`Start()`, `Stop()`, `At`): steps 0..last one a beat, holds the last, loops; when the ambient loop does not play, only the last step. Replaces AppShell `CameraPageView.cs:16` (`Beat`, `Hold`) and `:124-143` (`StartDemo`/`Step`, `Every(Beat)`): `_demo = TsClock.Steps(this, 4, SetBeat); _demo.Start();`.
  - `TsClock.Tick(el, tick, paint = false)` → the per-frame follow tick. Replaces Guide `AzuOnCardView.cs:31` (`FrameMs = 16`) + `:82` (`schedule.Execute(Follow).Every(FrameMs)`) → `_tick = TsClock.Tick(this, Follow);`; and `MascotJumpView.cs` own `FrameMs` + `:34` → `TsClock.Tick(Host, Step)`.
  - `TsClock.Tween(el, seconds, apply(u), done, clock)` → a 0..1 tween each frame, lands at once at 0 s. For `MascotJumpView` jump/fade (`MascotPresence.JumpS` / `FadeS` drive the seconds; `Pose(u)` is the apply). The shape numbers (lift 60, scale .75/.3, fade .2, carried 1.08) are token asks below.
- **TsChip words**: the kit's `.ts-chip__words` now shrink with an ellipsis when the chip is narrower than its words (`Chips.uss:19`; chips are `flex-shrink: 0` by default, so only a chip given a max width shows it). Replaces Guide `GuidePanel.uss:20`; `GuidePanel.uss:19` `max-width: 100%` stays as the panel's layout. For the developer: the ellipsis cuts a word, against «text that does not fit drops whole parts»; it was already on screen (Guide), now it lives at the kit.
- C1's K1 ask (MediaPreview overline): done, role `"overline"` (wave 1).

## Wave 3: Card's roles (C1 asks; exact Card lines each replaces, paths under `Card/Runtime/`)
- **`TsText.Ink = <token>`** (Type/TsText.cs; same contract as `TsIcon.Ink`, `TsListPoint.Ink`, `TsDivider.Ink`: the content's colour token, read under the part's theme, again on a mode switch; null = the role's ink). Replaces `NavTint.Ink` at CalloutElement:81, LineElement:66, ListElement:91-92, ProseElement:63-65, PullQuoteElement:78, NavContentsBlockView:79, CardPagerView:64, SectionOpenerView:67-68, and the inline `style.color` resets CalloutElement:87, LineElement:54,65, ListElement:28-29, ProseElement:71-72, PullQuoteElement:84, BlockStackView:345 (set `Ink = null`). List point / divider family ink: already `TsListPoint.Ink` (ListElement:30,85) / `TsDivider.Ink` (PullQuoteElement:76, OpenSectionView:103: use `Ink`, not `Colour`). For K0: an `Ink` given a block family's token from data is content, not a look argument.
- **`TsBadge.Fill = <token>`** (Messages/TsBadge.cs, additive): face in the token, words + icon in `<token>-ink` (= `SectionSheetRule.InkOf`), again on a mode switch; no glass under a fill. Replaces `NavTint.Fill(Pill, ..)` + the pill's Icon/Name ink at SectionOpenerView:28-36,64-68 (the pill becomes a TsBadge; meta stays a TsText with `Ink`). The line: `new TsDivider { Ink = colorToken }` replaces `NavTint.Fill(Line, ..)` SectionOpenerView:37-38,65.
- **`TsBadge.Verified`** (bool role: strong badge vs tag). Replaces SourcesBlockView:50 `Confidence.Form = verified ? "strong" : "tag"` → `Confidence.Verified = verified`.
- **`TsTap.Block(target, action)`** (Buttons/TsTap.cs): a tap on a whole block/picture/panel, no press face, cue kept. Replaces `TsTap.Hook(.., look: TsTap.Looks.None)` at FunFactBlockView:115-116, QuickFactsBlockView:86, MediaPreviewView:48, ComposedBlockView:71, ItemTap:24, CardTextView:69. (Kit's own TsGrabber:36 already moved.)
- **`TsPanel.Tone = <tone>`** (Surfaces/TsPanel.cs): none = the one glass, `neutral` = well, `inverse` = ink plate, `accent`/family = solid (the same map as `CalloutElement.KindOf`). Replaces CalloutElement:44-45 (`KindOf`) and :70 `Panel.Kind = KindOf(tone)` → `Panel.Tone = tone`.
- **`TsPanel.Postcard = true`** (Surfaces/TsPanel.cs): the frame material (paper edge + tape, TsMaterial) + the tilt, decided U-CL-CARD-3; false = the plain panel. Restores what C1 wave 1 dropped at FunFactBlockView:62-64 (`Kind = solid`, `Tilted`, `TsMaterial.Wear(.., "frame")`) → `fact.Box.Postcard = !flips;` (no Tilted, no Kind). Note: the postcard's face is now the one glass under the paper edge (TsMaterial wears the one glass since U-KIT-LAYERS K1), not the old solid → print fun_fact postcard, 4 looks.
- **`TsSheet.OnPaper(part)`** (Surfaces/TsSheet.cs; `Paper` was taken by the sheet's bool): marks a page part to wear the sheet's paper (worn by `WearPapers`). Replaces PoiCardSheetView:199-200 `AddToClassList(TsSheet.PaperClass)` on PageSlot and Stack.Scroll.
- **On-picture halo on TsText**: already the kit's (`TsText.On = "picture"`, Type.uss on-picture rule; HeaderBlockView.DressWords uses it). HeroWordsOnPicture.cs:130-145 `Mirror`/`LayHalo`/`HaloFaceOf` is dead: `Fit` calls `LayHalo(false)` only (comment at :73). C1 deletes the twin (keep `HaloLabels` empty or drop it with PoiCardHeroSceneTests, quarantined).
- **Paragraph roles** (TsText.MarkedRoles): `"fact"` = lead + regular; `"quote-serif"` = title + italic + regular; `"quote-minimal"` = body + italic; plain `"body"`, `"lede"`, `"quote"` as they are. Same classes as today, so no look change. Replaces the class strings: FunFactBlockView:103-104 (`--lead`, `--weight-regular`) → fact; PullQuoteBlockView:28 → quote-serif, :29 → quote-minimal; CalloutElement:29 → body; ProseElement:24 → body/lede; PullQuoteElement:28 → quote. CardTextView then takes a role (`label.Role = role` at CardTextView:211-215) instead of `params string[] kitClasses`.

## Token requests (K0 reads this; K1/clients swap the line once it lands; pure rules must read it in EditMode = KitTheme)
| token | value | replaces |
|---|---|---|
| ~~`--ts-halo-rim`~~ done by K0 as `--ts-line-halo-rim-ink` | | `TsHalo.cs:75` (wired) |
| ~~`--ts-readalong-head`~~ done by K0 as `--ts-cmp-readalong-head` | | `ReadAlongBandRule.cs` (wired) |
| ~~`--ts-avatar-badge-out-contrast`~~ done by K0 as `--ts-cmp-avatar-badge-contrast` | | `AvatarBadgeRule.cs:53` (wired) |
| `--ts-duration-demo-beat` · `--ts-duration-demo-hold` | 0.6 s · 2.4 s | `TsClock.cs` `BeatMs` / `HoldMs` (kit_lint G-T 2 until then) |
| `--ts-bar-width-share` | 94 % | AppShell `Main.uss:13`, Wall `ArStatus.uss:4` `width: 94%` |
| `--ts-azu-box-width` · `--ts-azu-box-height` | 76 · 88 pt | Guide `AzuPlacement.cs:54-62` box |
| `--ts-azu-gap-1..4` (or named by side: card, edge, bar, float) | 6 · 4 · 12 · 4 pt | Guide `AzuPlacement.cs:54-62` gaps |
| `--ts-guide-pill-from` | 24 pt | Guide `GuideShowDirector.cs:47 PillFrom` |
| `--ts-azu-carried-scale` | 1.08 | Guide `AzuOnCardView.cs:29 CarriedScale` |
| `--ts-mascot-jump-s` · `-lift` · `-mid-scale` · `-end-scale` · `-fade-s` | 0.576 s · 60 pt · 0.75 · 0.3 · 0.2 s | Guide `MascotPresence.cs:24`, `MascotJumpView.cs:133,140-141` |
| `--ts-motion-ease-share` | 0.25 | Media `ModelPiece.cs:20-21,277-283`, `PanoramaPiece.cs:198-204` (C3 Media 9) |
| `--ts-ontap-min-scale` · `-bunch-min-scale` · `-part-max` | 0.92 · 0.78 · 12 px | Wall `OnTapView.cs:17-18`, `OnTapHost.cs:18` (C3 Wall 9) |
| `--ts-place-room` · `-marker-ring` · `-disc-share` | 1.15 · 1.18 · 0.66 | Wall `PlaceWorldGroup.cs:43` (C3 Wall 10) |
| `--ts-hero-words-contrast` · `-worked-contrast` · `-ring` · `-halo-reach` | 4.5 · 4.75 · 4 · 0.375 | Card `HeroWordsOnPicture.cs:14-21` |
| Card `ElementTokens.uss:8-40` (19 `--ts-el-*`, `--ts-preview-*`, `--ts-page-card-gap`) | as written there; -16px = -`--ts-space-4`, 48px = `--ts-touch-target` | move into the theme (C1 then deletes the sheet) |

## Client K1 asks not done (owner elsewhere)
- C3 Wall 1 (`WallPanel.uss` → kit sheet): its twin lives in `Balloon/PlaceFloat.uss` (K2) and `TileStoriesTheme.tss` (shared, K0).
- C3 Wall 8 (OnTap scrim): C3 keeps it as a contrast rule; K1 agrees, no token.
- C3 Wall 12-13 (own line / shadow materials → TsLight): a new TsLight line material needs Unity prints; not code-only. Next round.

## Changed (K1)
- wave 3: `Ui/Components/Type/TsText.cs` (Ink, paragraph roles), `Ui/Components/Messages/TsBadge.cs` (Fill, Verified), `Ui/Components/Buttons/TsTap.cs` (Block), `Ui/Components/Surfaces/TsPanel.cs` (Tone, Postcard), `Ui/Components/Surfaces/TsSheet.cs` (OnPaper), `Ui/Components/Surfaces/TsGrabber.cs:36` (TsTap.Block), `Ui/Components/Fields/TsField.cs:272` (`_ask.Act`).
- `Ui/Motion/TsClock.cs` (new; Unity writes its .meta at the close), `Ui/Components/Chips/Chips.uss:19` (wave 2).
- `Ui/Components/Type/TsText.cs`: MarkedRoles + Mark table; BaseRole/StrongOf; the role sets/clears caps, gold, lead rule; the eyebrow plate keys on the base role.
- `Ui/Components/Buttons/TsIconButton.cs`: `TakeHostContext()` on attach (field host → field context); unused `LabelWeight` option removed (the label is always bold, as before).
- `Ui/Components/Fields/TsField.cs`: :58 and :248 no longer set `Context = "field"`; :247 `bare ? "plain" : null` → `Act = bare ? QuietAct : SecondaryAct`.
- `Ui/Components/Type/TsReadAlong.cs`, `Ui/Components/Surfaces/Light/TsLight.cs`, `Ui/Components/Buttons/TsAvatarButton.cs`: own tick consts → UiMotion clock.
- `Ui/Components/Surfaces/TsWash.cs`: `TileStrip`.

## Not changed (reason)
- `TsIconButton.Light` (TsChevron:26, SubRowView:328, demo Levels) and `Form = FormChecked`: Light is a disc state of the ladder (disabled, light, normal...), set by kit L4 parts on their own discs; no role name decided. Recommendation: a part that hosts a disc on its own face says so by role (e.g. `OnPart`), kit-internal only; left for the developer/Architect, no client sets it.
- `TsHalo.Thin` (V12 demo :526) and `TsProgress.Thin` (demo Marks :21): set by the kit itself (TsLight look, Listening); only the demo pages pass them → K3 drops them.
- `TsStatusDot` sizes in the demo (Levels :15,257): the event dot is sized by `--ts-dot-event` in Messages.uss (K2's file) → K3 drops the hand sizes.
- `TsPanel("nested")`: the kit already draws a panel in a panel; callers drop the argument (K2 TsPointList, K3 demos). The constructor argument stays (Options sheet).
