02:02 · all audit lines in CG/** + Card/Dev done (Options moves, owners, glass source), DevTools 0 errors, kit_lint 0 in my folders · next: findings + report
01:46 · Pages/Level4/MediaControls/Options done, DevTools compiles · next: V12, V11, Icons, Marks, Levels, Sheet, Templates, Situations, Gestures, USS, Card harness
01:35 · K3 started: reading audit lines in CG/** + Card/Dev · next: ComponentGalleryPages fixes

# U-KIT-LAYERS-2 · K3 (App tab demo pages + Card/Dev) · findings
Folders: `Services/Dev/ComponentGallery/**`, `Card/Dev/**`. Input: every `CG/` line of `U-KIT-LAYERS.audit-kit.md`, `Card/Dev` line of `U-KIT-LAYERS.audit-clients.md`, round §2 demo = app items, review_card_media §4. Code only, no Unity.

## Done (audit line → fix)
- Rule 8 (missing host): `ComponentGalleryPages.Page(backdrop)` puts the wall (TsGlassSource) behind every list page's scroll; Kit, Controls, Lists, Talk, Fields, Recorder, Downloads, Media, Nav, States, Avatar, Read, PageBars, PageMarks, Overlays + Effects, TapLooks, MediaControls, Icons, CardMarks use it. `.cg-col` has no ground any more.
- Rule 2 kinds: every `TsButton/TsIconButton(…, "kind")` on a demo page → `Act` (Main/Secondary/Quiet) or `Cta = true`; notice actions by act (`AddAction(words, clicked, act)`).
- Rule 2/4 option rows moved to `Options/ComponentGalleryOptions.cs`: `Notices()` (TsNotice.Looks), `SubRows()` (WellLook/PeriodLook), `Marks(scrim)` (U-CL K5 options), `StrongBars(family)`, `ButtonCatalogue(...)` (DemoSub1), `ChevronLine` / `SizedDisc` (Disc states page), `TopMaxPick/TopHoldPick` + `TopBandPicks` (Level4 `DemoMax/DemoHold` now alias them, tests unchanged).
- Dropped look args: TsPanel("nested") ×3, TsSegmented.Selected pick, TsField.Context ×8, TsTopBar.Slot size ×3, Thumb("round",false), TsDots shape/Pill (V12 cards), Thin halo/progress (kit sets them, K1), TsListPoint Size/Ink, TsText Weight (→ K1 roles `chip-label`, `small-label`, `key-label`; `label` is bold), Tone="system", Light (now host-set, K1).
- Rule 7 demo = app: card head via `CardFlowHeader` (PageBars capsule at Half; Level4 `top-card` at Full, name kept); On tap's row via kit `TsPlaceFloat`; guide panel poses its own `Recorder` (no second recorder, `cg-rec-panel` padding gone); caption via `TourCaption`; read-along via `MediaItemPanel`; Best of / strip / wow via the card's `MediaPreviewView` bound to `CardGalleryDefinitions.BestOfCase()`; Fields' camera search via Find's `SearchOverlayView`; Downloads plate on `TsPanel`.
- Rule 12: animate disc = `TsIconButton.Animate`; demo hand = `TsDemoHand`; demo picture = `TsMediaFrame`; Levels period key built as SubRowView.AddPeriodKey builds it; section hairline = `TsDivider`; effect stages/pieces = `TsPanel` (`ComponentGalleryEffects.Stage/Piece`), gallery USS keeps placement only.
- Rule 10/14: inline sizes gone (picture link, frames → `.cg-thumb-cell`, flush holder → `.cg-flush`, tiles in a `TsMediaGrid` cell row, time bar, V11 plate, filter-head widths, side sheet → `.cg-sheet-side` drawer token, `BlockCm`/`DockCm` → TsSheet default).
- Rule 15/41: `TsScroll.Place` (Level4, Harness), `TsScroll.Drag` (Gestures), Gestures tick → `TsClock.Tick`.
- Card/Dev: frame = the screen (`StretchToParentSize`, no centring by hand); `CardGalleryHarness.AsTheApp` shows the app's head (map/⌄ via `Flow.Show`, bar hidden at Half as PoiCardHost), the guide panel over the hero (Half/Full) and one Azu (`AvatarSlots.Hold` → bar Guide = ✦).
- Guards synced: `GlobalSkinGuardTests.GalleryPaints` and `DemoPageStyleGuardTests.UssToday` lose `.cg-col`, `.cg-section`, `.cg-fx-*` (paints removed; lists only shrink).

## Not done / for others
- `CG/ComponentGallery.uss:3,89` pill token as a stage size: needs a `--ts-demo-stage-s` token (K0). Swap the alias when it lands.
- `dock_head` pair: the demo `sheet-media` is not the app's dock (Media gallery strip + nav bar in `MediaGalleryMount.Dock`); building the app's dock needs a Media session in the gallery. Recommendation: DemoEqualsApp pairs dock_head with a Media-domain demo (C3/close).
- DemoEqualsApp (AppShell/Tests, C2): set `_cards.AsTheApp = true;` before `_cards.ShowPoi(...)` in CardSide; add a `best_of` part: demo `Page.Media` → `r.Q("cg-best-of-best_of")`, app → the painting card's `MediaPreviewView.Root`.
- demo_choose: already `AppLaunchHost.MakeChoose` (W4c); check at the walk.
- Tests that borrowed `.cg-col`'s ground (now none): `IconColourPixelTests`, `IconsPageSceneTests`, `GestureFormsTests` build their own `cg-col` column; pixel references may need a ground of their own or a re-shoot.
- Left: V12 `SubDomain1b` panel-kind/halo catalogue (not in the audit), Sheet demo `Every(2400)` (wait for `--ts-duration-demo-hold`), Level-1 board's raw point sizes (decided print's boxes).
