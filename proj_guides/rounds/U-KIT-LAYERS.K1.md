# U-KIT-LAYERS · K1 findings (W1, code only, not compiled)
Slice: theme tokens (`valores.md`) + L1 surfaces + L2 lines/type + kit utilities + `U-ONE-SURFACE.plan.md` kit rows. Paths are under `TileStories/Assets/Framework/Services/Runtime/Ui/Components/`.
Checked against acceptance 1-5 and the checklist 6-47. Lint after the edits: kit_lint 0 new; token_lint 1 red that is not K1's (stale baseline: `--ts-chiprow-fade` gone, W4 runs `token_lint --baseline`).

## Changes (11)
1. `Surfaces/TsMaterial.cs:31` `TsSurface.Glass(el, kind == "frame")` → `TsSurface.Glass(el, true)`: every material wears the one glass (plan row 1; checklist 24 partial owner). Screens: card on the wall, fun-fact block, wall panel demo, gallery Pages.
2. `Surfaces/Materials.uss:3` `.ts-mat-balloon` background `--ts-mat-balloon` → `--ts-clear` (the volume draws the glass) (row 1, item 26).
3. `Surfaces/Materials.uss:34` Playful `.ts-mat-balloon > .ts-frame` `--hand-face: --ts-mat-balloon` → `--ts-clear`, same as the frame kind (row 2). Deviation from the plan (glass tint + alpha): the volume already draws the glass, a glass hand face would be double glass (item 6).
4. `Balloon/Balloon.uss:10` full balloon body `--hand-face: --ts-mat-balloon` → `--ts-surf-glass-tint` + `--hand-face-alpha: --ts-surf-glass-a` (row 3; no volume there, the hand frame is the face). Lip kept as the raised effect. Screens: On-tap balloon, V12 page.
5. `Buttons/Buttons.uss:204` balloon icon button disc, same as 4 (row 4). Screens: On-tap balloon buttons.
6. `Lists/Lists.uss:33` `.ts-row--chosen` bg `--ts-surface-2` → `--ts-clear`, accent bar kept (row 5). `Lists/Lists.uss:69` `.ts-row--chosen-plain.ts-row--chosen` bg `--ts-surface` → `--ts-clear` (the rule is now redundant, kept). Screens: ChooseView, MainScreenHost lists, poll block, search results, media gallery/item.
7. `Lists/Lists.uss:62-63` Playful pressed/focus/chosen row frame `--hand-face: --ts-surface-2` → glass tint + glass alpha (row 6).
8. `Talk/Talk.uss:60` bubble tail `color: --ts-surface` → `--ts-surf-glass-tint`; `Talk/TsBubble.cs:141-143` DrawTail fills with `SurfaceRule.TryFace(theme, the bubble's look face or the glass tint)` = the bubble's own face at the glass alpha (row 7).
9. `Talk/Talk.uss:71` Playful `.ts-bubble--solid > .ts-bubble__rough` `--hand-face: --ts-surface` → `--ts-clear` (the bubble wears `TsSurface.Wear(this,"card")`, its volume draws the glass; a glass hand face would double it). Screens: DialogueBlockView, CardAskOfferView, GuidePanelView, gallery Marks.
10. `Page/Page.uss:238` `.ts-illustration--camera-off` bg `--ts-sheet-open` → `--ts-clear` (TsIllustration already calls `TsSurface.Glass(this, true)`; the USS painted an opaque face over the rule) (row 8). Screens: CameraPageView, ExploreView, AR status.
11. `Media/Media.uss:16` `.ts-media-letterbox--soft` bg `--ts-surface-2` → `--ts-clear` (row 12, item 26). Screen: audio piece (Media `AudioPiece.cs:36`).
12. `Surfaces/TsVeil.cs:24` + `Surfaces/Surfaces.uss:219`: the glass veil painted `--ts-veil-glass` (a SECOND glass: PL `rgba(251,248,242,.72)` vs the one glass `rgb(244,240,232)` at .74) → `TsSurface.Glass(this, form == "glass")` (the volume draws `SurfaceRule.OneGlass`, Linear-corrected) and USS bg `--ts-clear`; scrim form unchanged. This is THE card block frame (`Card/.../BlockFrame.cs:31`), TsScrollPage veil, PathListView veil, TsVoiceRecorder, TsDemoHand, MediaGalleryPage: every "detail card" block panel was on the second glass (items 3, 6).
13. `Surfaces/TsTextPanel.cs:19` `new TsChevron(TsChevron.Down, TsChevron.Primary)` → `new TsChevron(TsChevron.Down)` (default passed as an argument; same look).

## Not fixed: needs another owner, a shared file or a decision (with the screens)
- **Proof gap (W4, shared test):** `AppShell/Tests/PlayMode/GlassSeenSceneTests.cs:288` `NotSurfaceBlocks` exempts `ts-veil` and `ts-illustration`: the second glass of item 12 and the camera-off face of change 10 were never measured. Remove both from the list.
- **Item 21 seen-alpha bypass (K1 owner, needs Unity prints):** `Surfaces/TsSurface.cs:200-205` `GlassGround` paints the glass as a raw `style.backgroundColor` (no `VolumeRule.Seen`), so in Linear the page ground, path capsule, chip disc, eyebrow show at a different alpha than the volume glass. Same for every `--hand-face-alpha` face (`TsRoughFrame.cs:111`): changes 4, 5, 7 and Buttons.uss:59-60, Lists.uss:47-48. Fix proposal: GlassGround → a volume (`TsSurface.Glass`), and TsRoughFrame applies `VolumeRule.Seen` against its under colour. Not done blind: GlassGround inserts no child today, a volume changes child order for its callers.
- **Item 25 style twin:** `--hand-face-alpha: var(--ts-surf-glass-a)` repeated in Buttons.uss:59-60, 204; Lists.uss:47-48, 62-63; Balloon.uss:10. Plan §0 (C) (TsRoughFrame takes the glass alpha itself) needs a compile; left for W3/W4.
- **Playful bubble tail:** with change 9 the Playful tail (drawn by the hand frame's TailAt) has an outline but no face, because `TsVolume.Follow` warps to the hand shape but does not draw its tail. Fix in `TsVolume` (draw `TsRoughFrame.BodyRect` + tail). Needs prints.
- **Item 13 look by code branch:** `Surfaces/TsHalo.cs:73-75` rim colour `Dark ? --ts-ink : --ts-shine`. Needs a per-look token (`--ts-halo-rim`) in the theme asset (Unity regen).
- **Redundant reads:** `Surfaces/TsHalo.cs:72` reads `GlassRule.Opacity` (the old second glass `--ts-glass-opacity`) only to know it exists; `--ts-veil-glass` is now read by nobody (keep the token, list for cleanup; it is in `ThemeTableImport.UnityAhead`).
- **valores.md:** rows `--ts-surf-raised-n2-shadow` / `-n3-shadow` say "sombra n2/n3" but `SurfaceRule.RaisedShadow` reads only n1 (SurfaceRule.cs:201-202); valores is generated from `kit_types.html`, so the note goes there (Architect). `--ts-surf-glass-blur` 0 px in 4 looks (item 23) is his decision D 21 Dec: kept.
- **Look options still public on L1 parts (rule 4: kept, not deleted):** `TsPanel.Kind/Size/Tilted/Cta/Pick`, `TsSurface.Wear(kind,size,hand)`, `TsPanelBar.Surface` (situational modes set by TsItemPage/TsTopBar/PageView: kit-internal), `TsVeil.Form`. Callers passing `new TsPanel("nested")` (panel in panel = raised effect by role, item 6 candidate): `Page/TsPointList.cs:70`, `Page/TsItemPanel.cs:84` (K3/K4), `Dev/ComponentGallery/ComponentGalleryV12Page.cs:142,247`, `ComponentGalleryPages.cs:181` (K5).
- **Plan row 11 and §2** (glass-solid, photo plate, tape, hills, reading light, illustration tiles, knot): developer decisions, untouched.
- **Plan row 9/10 `TsPlaceFloat.GroundToken`** reads `--ts-surf-glass-panel` for contrast: Balloon/PlaceFloat is not K1's file; owner K3/K4.
- **Literals left (shape geometry, not theme looks):** `Surfaces/TsGlint.cs:14` StrokeWidth 3 (glyph units of the glint drawing), `Type/TsText.cs:204` DotInk 0.54 (dot glyph size ratio), GlintRule stops, HandShapeRule radial stops, 3D helper ratios (valores l. 261 documents them).

## Checked, no hit in K1 files
Items 9, 11, 12, 16, 17, 18, 20, 35-47 in L1/L2/utility C# and USS: no domain USS, no raw control, no local icon, no data/asset look, inline styles only from tokens inside their owner (TsWash, TsDivider, TsLight, TsParts pill fit). Motion owners gate on reduce motion except `Type/TsSpinner.cs`, `Type/TsTiles.cs` (they start from `TsLoader.Begin`, which carries the gate).

## W3 (K1, code only, not compiled)
### One glass: nested in glass = effect only (the opaque detail card)
1. `Surfaces/TsVolume.cs` `OnGlass` + `static InsideGlass(surface)`: a glass face whose ancestor wears a shown glass volume, the glass ground (`ts-glass-ground`), a glass `TsVeil` or a hand frame that paints a face draws NO face, only its effect (raised shadow, relief, sheen; sunk shading; lines); `Composite` = the parent's ground. Covers `TsPanel("nested")`, a panel in the card block frame (TsVeil), panels on a page screen (TsScreen glass ground), rows/buttons on panels. Callers unchanged. **W4 prints first**: a flat glass part with no lines on a glass (default `TsPanel()` in a panel) now shows no face at all.
2. `Surfaces/TsRoughFrame.cs` `GlassOnGlass`: a Playful hand face in the glass tint inside a glass draws no face (the same `InsideGlass` test): a list in a panel (`Lists.uss:42-51`), the Playful glass buttons/rows on a panel. `PaintsFace` added (read by InsideGlass).
### W2 wrong changes fixed
3. `Talk/TsBubble.cs:136-138,61` tail = `TsVolume.SeenFace` (the colour the body volume painted after `VolumeRule.Seen`), repainted on `TsVolume.FacePainted`; no second alpha rule. Inside a glass the body has no face, so no tail face.
4. `Lists/TsListRow.cs:47-58` `Chosen` wears the kit sunk effect (`TsSurface.Wear(this, SurfaceDepth.Sunk)`, effect only on a glass by 1), `Bare` when unchosen; accent bar kept, no face. `Lists/Lists.uss:62` Playful pressed/focus/chosen frame `--hand-face` → `--ts-clear` (no double glass).
5. `Surfaces/TsMaterial.cs:21` `Wear(el, "")` clears the glass and the tape.
### Type roles own the weight (new names, for K2-K4/C1-C4)
6. `Type/TsText.cs` `StrongRoles = { "chip-label", "small-label", "caption-label", "key-label", "title-label" }` (+ `BaseRole`, class `ts-type--strong`, `Type.uss:45-46`): the base role's class and rules + bold by the role ("label" stays the bold body). No `Weight` argument needed.
7. Switched (Weight="bold" gone): FullBalloonView.cs:18,20,21,23 · TsButton.cs:79 · TsChip.cs:132 · TsSegmented.cs:123 · TsSlider.cs:90 · TsField.cs:28 · TsListPoint.cs:16 · TsOpenRow.cs:37 (removed, role already label) · TsPageLink.cs:29 · TsPictureLink.cs:15 · TsBadge.cs:16,83 · TsNotice.cs:25,113 · TsStatusRow.cs:19 · TsMini.cs:15,24 · SubRowView.cs:129,153,361 (LabelWeight = default) · TsItemBar.cs:55 · TsPointMarker.cs:16 · TsBubble.cs:21 · TsPeriodHead.cs:19 (heading already bold) · TsTimeline.cs:466,431 · EdgeIndicatorView.cs:223 · Path/PathLineView.cs:173,183. Left: TsIconButton `_labelWeight` default/`LabelWeight` API (kept, now unused by kit callers), `Caps`/`Align`/`Quiet` arguments (eyebrow caps are already the role's `--ts-eyebrow-caps`: callers drop `Caps = true`; caption is already quiet: drop `Quiet` on caption).
### Number → token (tokens added to `Theme.default.asset`, shared; USS needs W4 regen)
8. `--ts-cmp-celebrate-panel-width` 72% → Components.uss:37 · `--ts-status-dot-mark-share` 55% → Messages.uss:87 · `--ts-cmp-mini-pop-media-width` 56% → Mini.uss:61 · `--ts-cmp-media-tile-big-grow` 1.3 → Media.uss:104 · `--ts-line-glint-pen-width` 3 → TsGlint.cs:14 · `--ts-line-wall-dot-ink` 0.54 → TsText.cs:217 · `--ts-cmp-guide-thread-min` 85px, `--ts-cmp-guide-top-gap` 8px → for C4 (`GuidePanelView.cs:64` consts → `KitTheme.Number(...)`, not read yet). Existing token: `PlaceFloat.uss:13` and `Surfaces.uss:304` `1px` → `var(--ts-line-width)`.
9. `--ts-ink-inverse` (colour, role → `--ts-surface`, same value today): `TsTones.InverseInk` for `Ink/Bar(Inverse)`; `NavBarLookRule.DiscInk`. The face token can now change without changing inks. W4: `Card/Tests/PlayMode/CardStoryGalleryTests.cs:176` expects `--ts-surface` for ToneInverse → `--ts-ink-inverse`.
### Still open (W4 / developer)
- Theme regen (Unity) for the 9 new tokens; `ThemeUssStaleTests` red until then. theme_values: 0 differences.
- `Surfaces.uss:294` Playful `--ts-surf-panel` redefined in a kit sheet → a Playful value in the asset `styles` (Unity); `--ts-topbar-over-media` one value per style (needs his decision ID); Balloon name ink by mode branch (`Balloon.uss:27-28`) → a per-look on-balloon ink token (asset modes); TsHalo `if (Dark)` rim → per-look token. These need mode/style cells: left for the W4 Unity owner.
- kit_lint stops at §27: «the kit has no list or const TsField.Materials» (K2 removed it; LOOK_KEYS in tools/kit_lint.py must follow, W4). token_lint: 5 baseline lines only (`--ts-chiprow-fade`, `--ts-masked-*`; W4 `--baseline`).

## W3b (K1, for C1 items 7-8; code only, theme regen in W4)
1. **Default fade.** `Surfaces/Surfaces.uss:266` `.ts-fade` now carries `--fade-stops: "--ts-surf-fade-cut"`. The new stops token is in both mode lists of `Theme.default.asset`, linear `0 0 → 1 1`, replacing the 48 px PNG ramp of AT-53 until he decides with prints. `new TsFade()` with no arguments now draws the cut. TsBackdrop's figure/words veils keep their own stops (more specific USS). C1: `ComposedBlockView:62` stays as it is.
2. **Bold display roles.** `TsText.StrongRoles` gained `display-label` and `display-xl-label` (base role class + bold; `DisplayFitRule` still fits them through `BaseRole`). C1: DressWords hero title → `"display-xl-label"`. The narrow hero size stays the role's token (`--ts-size-hero-narrow` test at W4).
3. **Motion tokens for `ElementMotionRule`** (C1 wires them through `KitTheme.Number`, the consts become properties; the names stay):
   - RevealDuration .36 → existing `--ts-duration-slow` (same value, no new token).
   - Stagger .06 → `--ts-duration-element-stagger`.
   - ZoomPeriod 28 → `--ts-duration-element-zoom`.
   - EnterLine .92 → `--ts-cmp-element-enter-line`.
   - RevealRise 16 px → `--ts-cmp-element-rise`.
   - SlideDistance 24 px → `--ts-cmp-element-slide`.
   - MaxStaggerSteps 5 → `--ts-cmp-element-stagger-steps`.
   - ParallaxFactor .1 → `--ts-cmp-element-parallax`.
   - ZoomMax 1.06 → `--ts-cmp-element-zoom-max`.
   - PanShare .5 → `--ts-cmp-element-pan-share`.
   - StrongFactor 2 → `--ts-cmp-element-strong`.
   - PanPeriod: already HeroMotionRule's.
4. **HeroWordsRule tokens:**
   - ToneStops → `--ts-cmp-hero-tone-stops`; ScrimStops → `--ts-cmp-hero-scrim-stops` (fade stops in both modes; read with `theme.TryStops`, x = at, y = alpha).
   - ToneWidth 1.3 / ToneHeight .75 / ToneAcross .2 → `--ts-cmp-hero-tone-width` / `-height` / `-across`.
5. Checks: theme_values 0 differences; token_lint gives no prefix errors (the new names show as «never read» until C1 reads them; its 5 problems are the old baseline lines). The theme USS must be regenerated in W4 (Unity).
