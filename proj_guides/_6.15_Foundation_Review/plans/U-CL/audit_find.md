# U-CL audit: FIND (Find/Runtime + DevTools runtime UI)

Read-only audit, 15 Dec. Scope: `TileStories/Assets/Framework/Find/Runtime/**` and the runtime (non-Editor, non-Tests) code under `TileStories/Assets/Framework/DevTools/**`. Paths below are relative to `TileStories/Assets/Framework/`. Local line numbers are the file's own lines.

Kit read first: `Services/Runtime/Ui/Components/*` (TsField, TsIconButton, TsSegmented, TsListRow, TsChip, TsChipRow, TsPanel, TsPanelBar, TsEmptyState, TsProgress `--thin`, TsText roles, TsBadge) and `Theme/Generated/Theme.default.uss` (`--ts-glass-sheet` :654, `--ts-minimap-dot-edge` :638, `--ts-segment-height` :1163, `--ts-chip-radius` :1150, `--ts-radius-l` :104).

Ship status: `DevTools/TileStories.DevTools.asmdef` has `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`. Nothing in DevTools is in a release build. Everything in DevTools below is "dev build only". Find/Runtime ships in every build.

## A. Pages and skeletons

### A1. Search UI (ships). One UIDocument, built in `Find/Runtime/Screen/Search/SearchUIHost.cs` BuildOnce (:147..:188), sheet `SearchUI.uss`, theme applied `ThemeController.Apply` (SearchUIHost.cs:185).

```
search-ui (own VisualElement .search-ui, SearchUIHost.cs:151; SearchUI.uss:5)
  -> should be: kit page frame / screen layer (layout only, OK as a plain layer; the 7 alias variables at SearchUI.uss:7-13 are the problem, see FIND-1)
|- minimap  (MinimapView, own .search-panel .minimap; MinimapView.cs:29-31; SearchUI.uss:56,137)
|    -> should be: TsPanel kind "glass" (or "solid") with TsPanelBar-less body. TsPanel exists (Surfaces/TsPanel.cs:13).
|   `- minimap-map (own .minimap-map, border + radius; SearchUI.uss:146-151) -> should be: a TsPanel "nested" or well surface (TsPanel.Nested :33)
|       `- hit zone + dot (own .minimap-hit/.minimap-dot; MinimapView.cs:117-134; SearchUI.uss:153-168) -> data marks, not a kit control; "missing in kit" for a map dot (TsDots is page dots, not this). Colour is the POI's category (acceptable data), size/radius/scale/opacity are C# literals (FIND-12).
|- search-bottom (own .search-bottom; SearchUIHost.cs:155; SearchUI.uss:179-186)  [layout slot, left/right 12px literal]
|   `- (empty: the results list moved to the top column)
`- search-top (own .search-top; SearchUIHost.cs:151-153; SearchUI.uss:24-29)
     -> should be: the kit's top bar / page head (PageTopBar Page/PageTopBar.cs, TsPanelBar Surfaces/TsPanelBar.cs:16). It is a local head copy.
   |- search-row (own .search-row; SearchUIHost.cs:166; SearchUI.uss:31-37)
   |   |- search-bar = TsField("search") Context chrome, Material glass  (SearchOverlayView.cs:36)  OK kit
   |   |   |- mic = Field.AddTool("mic") -> TsIconButton  (SearchOverlayView.cs:51)  OK kit
   |   |   `- filters = Field.AddTool("sliders") -> TsIconButton  (SearchOverlayView.cs:53)  OK kit
   |   `- search-trailing (own layout row, host's top buttons; SearchUIHost.cs:170; SearchUI.uss:46-54)  layout only
   |- listen-bar (own VisualElement .listen-bar; SearchOverlayView.cs:57-61; SearchUI.uss:212-217)
   |     -> should be: TsProgress thin (Messages/TsProgress.cs:57, Messages.uss:216) or TsSegmentBar. Local copy (FIND-8).
   |- search-suggestions (own .search-panel .search-suggestions; SearchOverlayView.cs:63-67; SearchUI.uss:56-69)
   |     -> should be: TsPanel "glass" holding a TsChipRow of TsChip kind "suggestion" (TsChip.Kinds = filter, suggestion; Chips/TsChip.cs:16)
   |   `- one Unity `Button` per term, class .suggestion  (SearchOverlayView.cs:120-125; SearchUI.uss:71-81)
   |         -> should be: TsChip kind "suggestion" (kit has it) in a TsChipRow. Local button styled as a row/chip (FIND-5).
   |- view-modes = TsSegmented(["List","Map","Highlight"], 0, "auto")  (ViewModeControl.cs:30)  OK kit; then overridden by .view-modes (background) and `.view-modes > .ts-seg__item { min-height }` (SearchUI.uss:84-91) -> FIND-6
   |- filter-tray (own .search-panel .filter-tray; FilterTrayView.cs:32-34; SearchUI.uss:56,95)
   |     -> should be: TsPanel "glass" (+ TsPanelBar if it gets a head) with TsChipRow(wrap)
   |   |- filter-groups = Unity `ScrollView`  (FilterTrayView.cs:37) -> kit has TsChipRow(wrap) and scrolling in TsSheet; ScrollView is plain, OK as a scroller
   |   |   `- facet-group (own VisualElement .facet-group; FilterTrayView.cs:60-61; SearchUI.uss:103-106)
   |   |       |- facet-title = Unity `Label` .facet-title (FilterTrayView.cs:62-63; SearchUI.uss:108-113)
   |   |       |     -> should be: TsText role "label" or "eyebrow" (Type/TsText.cs:19). Local font 13px bold. (FIND-3)
   |   |       `- facet-chips (own flex-wrap row .facet-chips; FilterTrayView.cs:66-67; SearchUI.uss:115-119)
   |   |             -> should be: TsChipRow(wrap:true) (Chips/TsChipRow.cs:27)
   |   |           `- facet-chip = Unity `Toggle` .facet-chip  (FilterTrayView.cs:72-73; SearchUI.uss:121-133)
   |   |                 -> should be: TsChip kind "filter", On = selected (TsChip.On :67). Local chip (FIND-4).
   |   `- filter-clear-all = Unity `Button` class "search-button"  (FilterTrayView.cs:41-42)
   |         -> should be: TsButton kind "text" or "outline", size s. Class `search-button` has NO rule anywhere (grep of all .uss): a raw, unstyled UnityEngine Button. (FIND-7)
   `- results-panel (own .search-panel .results-panel; ResultsListView.cs:34-35; SearchUI.uss:56,188-192)
         -> should be: TsPanel "glass"
       |- results-list = Unity `ListView`, DynamicHeight virtualization  (ResultsListView.cs:37-44)  list host, OK
       |   `- result row = TsListRow(words, line)  (ResultsListView.cs:94); Words/Line/Chosen set (:105-107)  OK kit
       `- results-empty (own .results-empty; ResultsListView.cs:49; SearchUI.uss:198-202)
             -> should be: TsEmptyState(title, line) (Page/TsEmptyState.cs:16) with its Actions slot for the relax button
           |- results-empty-message = Label .results-empty-message (ResultsListView.cs:51; SearchUI.uss:204-210) -> TsEmptyState.Line / TsText "body" (FIND-9)
           `- results-relax = Unity `Button` class "search-button" (ResultsListView.cs:53-54) -> TsButton (FIND-7)
```

Share of nodes on the kit: see section E.

### A2. Dev settings (dev build only). Mounted by `DevTools/Device/FrameTimeReadout.cs` on a UIDocument at sortingOrder 10000 (:56-62 local).

```
dev document root (FrameTimeReadout.cs:62-64 local; pickingMode Ignore)
|- dev-frame-time = Unity `Label` with 14 inline style.* (FrameTimeReadout.cs:66-77)
|     -> should be: for a dev-only line a TsBadge/TsText "caption" on TsPanel "ink" would be the kit form; or the dev look is declared "not kit, never shipped" (see section D, decision needed)
`- dev-settings = DevSettingsPanel : VisualElement (DevSettingsPanel.cs:30,113)
    own absolute box, opaque colour literal, radius 14 (DevSettingsPanel.cs:122-128)  -> should be: TsSheet / TsPanel "solid"
  |- dev-settings-scroll = ScrollView, paddings 14/16 literals (:129-131)
  |- head row = Row(); title = Text(17, bold, white); Close = Button 44 (:133-142)  -> TsPanelBar + TsIconButton/TsButton
  |- Section("Study"...)  Text(14,bold,white) + 1 px top line colour literal (:566-576)  -> TsListRow header / TsText "eyebrow"
  |- rows of Text + Button pairs: consent, adaptive, net stand-in, notice, packs, logs  (:176-315)  -> TsListRow with TsSwitch / TsSegmented / TsChip(filter)
  |- every "Action" = Unity `Button`, height 44, flex literals (DevSettingsPanel.cs:597-603; DevPanelParts.cs:34-41) -> TsButton
  |- picked state = Mark(): 3 px Good-green border + bold (DevSettingsPanel.cs:606-614; DevPanelParts.cs:58-65) -> TsChip.On / TsSegmented / TsSwitch
  |- packs-plate: adds class DownloadsView.Block + "-plate" and ThemeController.Apply (DevSettingsPanel.cs:231-234) -> this is the one place the dev panel uses a shipping kit/domain view (DownloadsView)
  |- device-ruler = VisualElement, white fill, size from dpi (:271-275)  measuring tool, not a look
  |- sections: WallSessionSection (:475-489), TrackingSpikeSection, FrameRunSection, ContrastCaptureSection, MediaSpikeSection, SecretKeySection, StudySurveySection; each builds with DevPanelParts.Text/Row/Action, or its own private copy (MediaSpikeSection.cs:313-338)
  `- SecretKeySection: Unity `TextField` (masked) + Buttons + status (SecretKeySection.cs:24-40) -> TsField kind "text" + TsButton
overlays: FrameRun plate / Tracking drift layer + crosshair / MediaSpike full-screen overlay / ContrastCapture hides the dev panel
  (DevPanelParts.Plate :68-77; TrackingSpikeSection.cs:264-302; MediaSpikeSection.cs:244-271)  -> measuring overlays, plain VisualElements
```

### A3. LiveCostSpike (dev build only, a scene, "deletable, never built", header :16-18)
`DevTools/Spikes/LiveCostSpike.cs:24`. Own VisualElement tree over a backdrop (:155), kit `TsPanel("glass") { Cta = true }` (:166), then local avatar/chips/field built from literals (:223-262). A profiling spike, not a page.

## B. Findings table

Ids FIND-1..FIND-31. Size: S small, M medium, L large.

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| FIND-1 | token | Find/Runtime/Screen/Search/SearchUI.uss:7-13 | Seven private alias variables (`--surface`, `--surface-raised`, `--text-primary`, `--text-secondary`, `--accent`, `--accent-soft`, `--outline`) re-map the theme under local names; the rest of the sheet reads the aliases (:63,64,77,78,79,111,127,131,149,160,206,216). A second token vocabulary. `--accent-soft` is declared and never read. | read `var(--ts-glass-sheet)`, `var(--ts-ink)`, `var(--ts-ink-2)`, `var(--ts-accent)`, `var(--ts-line)` directly; delete the alias block | S |
| FIND-2 | token | SearchUI.uss:74,76,80,105,109,124,125,126,132,143,144,148,150,161,181,182,185,189,205,209,215 | Literals: `margin: 2px 0`, `font-size 15px/13px/14px`, `border-radius 8px/22px/2px`, `margin-bottom 8px`, `margin 0 6px 6px 0`, `padding 0 10px`, `padding 6px`, `border-width 1px`, left/right `12px`, `max-height 45%`, `height 260px`, `margin-bottom 10px`, `max-height 420px` (:96). `top 150px; right 12px; width/height 172px` on the minimap (:139-142). | `--ts-space-*`, `--ts-radius-*`, `--ts-chip-radius`, TsText role sizes, a panel-height token | M |
| FIND-3 | element | SearchUI.uss:108-113,130-133,71-81,204-210; FilterTrayView.cs:62-63; ResultsListView.cs:51 | Text styled locally: `.facet-title` (13px bold, own ink), `.facet-chip Label` (14px), `.suggestion` (15px), `.results-empty-message` (15px, text-align). No TsText kind. | TsText roles `label`/`eyebrow` (facet title), `chip` (chip text), `body`/`caption` (empty message) | M |
| FIND-4 | component | FilterTrayView.cs:72-73; SearchUI.uss:121-133 | Facet chip is a Unity `Toggle` with class `.facet-chip` (own radius 22px, padding, margin, background, label font). A local chip while `TsChip` kind "filter" with `On` exists (TsChip.cs:16,67). Chip row is an own flex-wrap box (FilterTrayView.cs:66-67; SearchUI.uss:115-119) where `TsChipRow(wrap)` exists (TsChipRow.cs:27). | TsChip "filter" + TsChipRow(true) | M |
| FIND-5 | component | SearchOverlayView.cs:120-125; SearchUI.uss:71-81 | Suggestion is a Unity `Button` class `.suggestion` styled to look like a row/chip (48px touch height, own border colour, bg, radius 8px, 15px text). Kit has TsChip kind "suggestion". | TsChip "suggestion" in a TsChipRow | S |
| FIND-6 | component | SearchUI.uss:84-91 | A domain selector touches the kit: `.view-modes { background-color }` repaints TsSegmented and `.view-modes > .ts-seg__item { min-height }` overrides a kit part. | TsSegmented sized/surfaced by its own props (`"auto"` third arg already exists, ViewModeControl.cs:30); add a surface/min-height option to the kit | S |
| FIND-7 | component | FilterTrayView.cs:41-42; ResultsListView.cs:53-54; (no rule in any .uss) | Two Unity `Button`s with class `search-button`; no USS defines `search-button`, so they render as the engine default button (not a themed look at all). | TsButton (kind "text"/"outline", size "s") | S |
| FIND-8 | dup | SearchOverlayView.cs:57-61; SearchUI.uss:212-217 | Listen bar is a hand-made coloured bar (`border-radius 2px`, `--accent`, height `--ts-segment-height`). The kit has the thin progress line (`.ts-progress--thin`, Messages.uss:216-224) and TsSegmentBar. Second progress line. | TsProgress("bar") with Thin = true (indeterminate/listening state: missing in kit if it has no indeterminate) | S |
| FIND-9 | component | ResultsListView.cs:49-54; SearchUI.uss:198-210 | Empty state is a local box + Label + Button. `TsEmptyState(title, line)` with an `Actions` slot exists (TsEmptyState.cs:16,40). | TsEmptyState | S |
| FIND-10 | surface | SearchUI.uss:56-65; FilterTrayView.cs:33; MinimapView.cs:30; ResultsListView.cs:35; SearchOverlayView.cs:65 | `.search-panel` is the local surface for four panels (suggestions, filter tray, minimap, results): own radius (4 corner rules), `--surface` bg, padding. Kit `TsPanel` kinds glass/solid/ink/raised/stage exist (TsPanel.cs:16). 4 copies of one local plate. | TsPanel "glass" | M |
| FIND-11 | bar | SearchUI.uss:24-54; SearchUIHost.cs:151-173 | The search top (`search-top` > `search-row` > field + `search-trailing`) is a hand-placed head: absolute, own insets (`--ts-space-3`), own `max-width: var(--ts-fmt-bar-max)`. It is a third head shape next to PageTopBar and TsPanelBar. Safe-area handled per-UI (`SafeAreaHelper.ApplyAsOffsets`, SearchUIHost.cs:186) and `SetRightInset` writes `_top.style.right` (SearchUIHost.cs:241-244). | the kit top bar / PageTopBar with a search slot, or TsPanelBar "top" holding TsField; if neither takes a field: missing in kit -> add to kit first | L |
| FIND-12 | C# | MinimapView.cs:119-123,127-130,134,143,164-165; :18-19 | Look written in C#: hit `left/top %`, `width/height = tapPx`, `translate` (layout, computed per POI: may stay); dot `width/height`, 4 radii = `dotPx*0.5` (size, from wall settings: layout-ish); dot `backgroundColor` = POI category colour (data); icon `backgroundImage` = POI sprite (data); `scale` 1.5 and `opacity` 0.35 for selected/faded (look constants `SelectedScale`, `FadedOpacity`, :18-19). Only the 1.5 / 0.35 constants are token-class values. | theme tokens for selected scale / dim alpha; the rest may stay (computed from settings or POI data) | S |
| FIND-13 | C# | SearchUIHost.cs:114,255-258,239-244; ResultsListView.cs:100-104; FilterTrayView.cs:46,51; MinimapView.cs:41; SearchOverlayView.cs:59,66,63-67 | `style.display =` on show/hide, and `_top.style.right` inset: layout/visibility only, may stay. No colour/size/border/opacity written here. | (stays) | - |
| FIND-14 | dup | SearchUIHost.cs:151-176 + SearchUI.uss | The search stack is a second "screen head + dock" built outside the kit's frames (`search-top` at top, `search-bottom` at bottom with `bottom: var(--ts-navbar-height); margin-bottom: var(--ts-space-6)`, SearchUI.uss:179-186). It positions itself against the nav bar by a token, not by the kit's dock rules (`DockHeightRule`, `DockHeadRule` in Surfaces/). | kit page frame + dock slots | M |
| FIND-15 | skeleton | SearchUIHost.cs:155,176; SearchUI.uss:179-186 | `search-bottom` is empty (comment "the results list moved to the top column", SearchUI.uss:178). Dead container and dead rule. | delete | S |
| FIND-16 | token | SearchUI.uss:12 | `--accent-soft` assigned, never read (dead). Covered by FIND-1. | | S |
| FIND-17 | element | FilterTrayView.cs:41,62,72,73 `text = "Clear filters"`, `tooltip = "Clear every filter"`, titles "Category","Badge","Status","Level" (FilterTrayView.cs:116-122); ViewModeControl.cs:30 "List","Map","Highlight"; SearchOverlayView.cs:121 `$"Search for {t}"`; ResultsListView.cs: none; VoiceActivityIndicatorView.cs:55-57 "Mic","..." | Visitor-facing English strings inline, not `AppWords` (the field placeholder and tools use `AppWords.Get`, SearchOverlayView.cs:36,51,53). Not a look defect; listed because the same views are reviewed again. | AppWords keys | S |
| FIND-18 | dev: element | DevTools/Device/DevPanelParts.cs:11-12,17-19 | `Dim`, `Good` colour literals; `Text()` sets `fontSize`, `color`, `whiteSpace` inline. Dev-only (comment :8 "no theme tokens: never shipped"). | TsText roles (if the dev look is brought to the kit) | M |
| FIND-19 | dev: component | DevPanelParts.cs:34-41; DevSettingsPanel.cs:597-603; MediaSpikeSection.cs:331-338 | `Action()` = Unity `Button` + inline flex/height 44. Three copies of the same helper. | TsButton | M |
| FIND-20 | dev: dup | DevSettingsPanel.cs:559-566 (Text), :580-586 (Row), :597-603 (Action), :606-614 (Mark) vs DevPanelParts.cs:14-21,23-31,34-41,58-65; MediaSpikeSection.cs:24,313-338 | The panel keeps private copies of Text/Row/Action/Mark that DevPanelParts already provides; MediaSpikeSection keeps a third copy plus a third `Dim` colour (:24). | one helper (or the kit) | S |
| FIND-21 | dev: component | DevSettingsPanel.cs:606-614; DevPanelParts.cs:58-65 | The picked option is a 3 px green border + bold text on a Unity Button (`Mark`): a local selected state. | TsChip.On / TsSegmented / TsSwitch | M |
| FIND-22 | dev: surface | DevSettingsPanel.cs:122-128,574-576; FrameTimeReadout.cs:67-75; DevPanelParts.cs:68-77 | Own surfaces: opaque `Color(0.08,0.09,0.12)` panel, radius 14, 1 px line `Color(1,1,1,0.16)`, readout plate `Color(0,0,0,0.55)` radius 8, overlay plate `Color(0,0,0,0.86)` radius 10; paddings 3/6/8/10/14/16 literals. | TsPanel "ink" / TsSheet | M |
| FIND-23 | dev: bar | DevSettingsPanel.cs:133-142 | Panel head = Row + bold Label + Button; a local head. | TsPanelBar | S |
| FIND-24 | dev: component | DevTools/Device/SecretKeySection.cs:24-25,29-30 | Unity `TextField` (masked) and plain `TextField(label)` with margin literals. | TsField kind "text" | S |
| FIND-25 | dev: C# | DevTools/Device/FrameTimeReadout.cs:67-77 local (:153-163 as listed) | 14 `style.*` assignments (position, right/top 8, paddings 8/3, font 12, white, black 0.55, radii 8) for the frame-time label; `Label.style.top = 8 + topInset`, `Settings.style.top = 44 + topInset` (:110-111 local) are layout. | (see FIND-22) | S |
| FIND-26 | dev: C# | DevTools/Device/TrackingSpikeSection.cs:264-302; MediaSpikeSection.cs:244-303; FrameRunSection.cs:188-203; ContrastCaptureSection.cs:98,120,254-263; DevPanelParts.cs:68-77 | Measuring overlays (drift layer, crosshair bars white/black 0.8, black media overlay, plates, hide/show of scene text for contrast). These are instruments that must not use the app's look (contrast and media measurement need known colours). Legitimate literals. | (stays; label "instrument, not UI") | - |
| FIND-27 | dev: C# | DevSettingsPanel.cs:271-275 | `device-ruler`: width from dpi, height/margin from `RulerCm`, white fill. Measurement, not look. | (stays) | - |
| FIND-28 | dev: C# | DevTools/Spikes/LiveCostSpike.cs:60-61,155,223-262,285,397,401-404 | Colours (`Gold`, `Ink`, avatar, chip, veil, glow) and sizes as literals; local `Chip()` (:256) and `Text()` (:252) look-alikes of TsChip/TsText. Spike header says "deletable, never built" (:16). Only `TsPanel("glass")` is the kit (:166). | delete the spike when done, or leave out of the sweep | S |
| FIND-29 | dev: component | DevSettingsPanel.cs:231-234 | `packs-plate` uses `DownloadsView.Block + "-plate"` plus `ThemeController.Apply` on the plate: the dev panel borrows another domain's private plate class. It is the only dev element on a shipping view. | TsPanel "solid" around DownloadsView | S |
| FIND-30 | skeleton | DevTools/Device/DevSettingsPanel.cs (622 lines), MediaSpikeSection.cs (363), TrackingSpikeSection.cs (308) | One 622-line class builds the whole settings page in a single constructor (:113-352) with C# `style.*`; no USS file, no UXML, no kit page. A page tree in code. | kit sheet + TsListRow sections | L |
| FIND-31 | bar | DevTools/Device/DevSettingsPanel.cs:566-576 | Section headers are a bold 14 px Label with a 1 px top border; local copy of a section head (`TsListRow` header / TsText "eyebrow"). | TsText "eyebrow" + TsPanel divider | S |

## C. Duplicates

1. **Head bar.** Kit PageTopBar (Page/PageTopBar.cs), kit TsPanelBar (Surfaces/TsPanelBar.cs), Find's `search-top/search-row` (SearchUI.uss:24-54), dev panel head row (DevSettingsPanel.cs:133-142). Four versions.
2. **Panel plate.** Kit TsPanel (Surfaces/TsPanel.cs) and Find `.search-panel` (SearchUI.uss:56-65), used for four panels; dev `DevSettingsPanel` own box (:122-128); DevPanelParts.Plate (:68-77); FrameTimeReadout label (:67-75). Seven versions.
3. **Chip.** Kit TsChip "filter"/"suggestion" and Find `.facet-chip` Toggle (FilterTrayView.cs:72) and `.suggestion` Button (SearchOverlayView.cs:120) and LiveCostSpike.Chip (LiveCostSpike.cs:256).
4. **Chip row.** Kit TsChipRow and Find `.facet-chips` (SearchUI.uss:115-119).
5. **Progress line.** Kit `.ts-progress--thin` / TsSegmentBar and Find `.listen-bar` (SearchUI.uss:212-217).
6. **Empty state.** Kit TsEmptyState and Find `.results-empty` (+ message + relax button).
7. **Caption / label text.** Kit TsText roles and Find `.facet-title`, `.suggestion`, `.facet-chip Label`, `.results-empty-message` (SearchUI.uss:76,109,132,205); dev `Text()` x3 (DevPanelParts.cs:14; DevSettingsPanel.cs:559; MediaSpikeSection.cs:313) and LiveCostSpike.Text (:252).
8. **Token vocabulary.** Theme `--ts-*` and Find's 7 local aliases (SearchUI.uss:7-13).
9. **Button.** Kit TsButton and Unity `Button` in Find (FilterTrayView.cs:41; ResultsListView.cs:53; SearchOverlayView.cs:120) and in the dev panel (DevPanelParts.cs:36 and 2 copies).
10. **Dev helpers.** DevPanelParts vs DevSettingsPanel private helpers vs MediaSpikeSection private helpers (FIND-20).
11. **Selected state.** Kit TsChip.On / `--chosen` and dev `Mark()` (two copies: DevPanelParts.cs:58; DevSettingsPanel.cs:606).

## D. Missing kit parts (for Find's scope)

- A **top bar / head with a search field slot** (FIND-11): kit PageTopBar and TsPanelBar are not documented to hold a TsField; if they cannot, add one to the kit first.
- An **indeterminate / "listening" thin line** (FIND-8): TsProgress has value and segments, not an indeterminate state. Check before use; otherwise add.
- A **map dot / marker mark** for the minimap (FIND-12): TsPointMarker (Page/TsPointMarker.cs) exists; I did not read it as a candidate, so this is not decided. Dot colour is POI data and may stay local.
- A **surface/min-height option on TsSegmented** (FIND-6) so a domain need not override `.ts-seg__item`.
- A **dev look decision** (needed from the developer, not a kit gap): the DevTools code says "own look, no theme tokens: never shipped" (DevPanelParts.cs:8). All of it is dev-build only. Either exempt DevTools from the kit rule in writing, or bring the panel to TsButton/TsPanel/TsText. Measuring overlays (FIND-26, FIND-27) must stay literal either way.

## E. Counts

- Files read in full: 21 (Find UI: 9 `.cs` + 1 `.uss`; DevTools UI: 11). Files grep-checked only (no UI Toolkit use, confirmed by grep for `UIElements|VisualElement|.style.`): 22 Find non-UI `.cs`, 11 DevTools non-UI `.cs`. See F.
- Findings by level (FIND-13, 26, 27 are "stays", counted as notes, not defects):
  - token 3 (FIND-1, 2, 16)
  - element 2 (FIND-3, 17) + dev element 1 (FIND-18)
  - component 5 (FIND-4, 5, 6, 7, 9) + dev component 4 (FIND-19, 21, 24, 29)
  - bar 1 (FIND-11) + dev bar 2 (FIND-23, 31)
  - surface 1 (FIND-10) + dev surface 1 (FIND-22)
  - skeleton 1 (FIND-15) + dev skeleton 1 (FIND-30)
  - dup 3 (FIND-8, 14, 20)
  - C# 1 defect (FIND-12), 1 note (FIND-13) + dev C# 2 defect (FIND-25, 28), 3 notes (FIND-26, 27 and the spike colours)
- Node share on the kit, Find (ships): 18 non-layout nodes; on the kit as built: TsField, 2 TsIconButtons, TsSegmented (with override), TsListRow = 5 of 18 (28%). Not on the kit: 4 panels, search-top head, listen bar, suggestion buttons, facet chip, facet title, chips row, clear button, empty box + message + relax button, minimap dots (data). If TsSegmented is counted as overridden (FIND-6): 4 of 18 clean (22%).
- Node share on the kit, DevTools (dev build only): about 1 of about 40 nodes (TsPanel in LiveCostSpike.cs:166; DownloadsView in DevSettingsPanel.cs:233). Under 3%.
- Ship status per DevTools file: dev build only (asmdef constraint `UNITY_EDITOR || DEVELOPMENT_BUILD`). The visible runtime parts are FrameTimeReadout (frame-time label + dev settings panel, started by DeviceDevBoot on a device, `DeviceDevBoot.cs:14-17`), all `*Section.cs` (inside the dev panel), `DevPanelParts.cs` (helper), `LiveCostSpike.cs` (spike scene, never built).

## F. Files read

Fully read (UI, in Find, ships): 
- Find/Runtime/Screen/Search/SearchUI.uss
- Find/Runtime/Screen/Search/SearchUIHost.cs
- Find/Runtime/Screen/Search/SearchOverlayView.cs
- Find/Runtime/Screen/Search/ViewModeControl.cs
- Find/Runtime/Screen/Search/VoiceActivityIndicatorView.cs
- Find/Runtime/Screen/Search/VoiceSearchController.cs (no UI; read)
- Find/Runtime/Screen/Filter/FilterTrayView.cs
- Find/Runtime/Screen/Minimap/MinimapView.cs
- Find/Runtime/Screen/Results/ResultsListView.cs
- Find/Runtime/FindActions.cs, Find/Runtime/FindRegistrations.cs (no UI; read)

Fully read (DevTools, dev build only): DevTools/DevHooks.cs, AssemblyInfo.cs, Device/DeviceDevBoot.cs, Device/DevPanelParts.cs, Device/FrameTimeReadout.cs, Device/FrameTimeWindow.cs, Device/DevTicker.cs, Device/SecretKeySection.cs, Device/StudySurveySection.cs, Device/WallSessionSection.cs, and DevTools.asmdef.

Read by their `style.* / new <control> / Ts*` lines and headers only (not every line): Device/DevSettingsPanel.cs (read :20-30, :113-360, :540-622, grep for the rest), Device/ContrastCaptureSection.cs, Device/FrameRunSection.cs, Device/MediaSpikeSection.cs, Device/TrackingSpikeSection.cs, Spikes/LiveCostSpike.cs (header :1-25, :155-262 and grep for all style/Color lines). Lines of these files that hold no UI (rule calls, logs, coroutines) were not read. This is a gap against the "every line" rule; the verdicts above rest on the greps plus the ranges read.

Checked by grep only for `UIElements|VisualElement|.style.` with zero hits (no UI in them; not read line by line): Find/Runtime/AssemblyInfo.cs, Data/SearchOptions.cs, Data/SelectFilterSearchSettings.cs, Data/SynonymGroup.cs, Index/POISearchIndex.cs, Index/SearchKeywordSources.cs, Query/FindHost.cs, Query/RecentSearchesManager.cs, Query/ResultSetCoordinator.cs, Query/SuggestedSearchesManager.cs, Rules/FilterFacetEvaluator.cs, Rules/MinimapLayout.cs, Rules/SearchPanelsRule.cs, Rules/SearchTextDistance.cs, Rules/SearchTokenizer.cs, Rules/ViewModeParser.cs, Screen/Search/DebugTranscriber.cs, Screen/Search/TranscriberFactory.cs; DevTools/DevPreviewCameraDolly.cs, DevPreviewGridLayout.cs, ManualArWall.cs, ManualAudioOutput.cs, Device/ContrastCaptureRule.cs, FrameRunRule.cs, MediaSpikeRig.cs, MediaSpikeRule.cs, SpikeStatsRule.cs, TrackingSpikeLog.cs, TrackingSpikeRule.cs.

Kit files read for reference (headers, public API, USS selectors only): Components/Chips/TsChip.cs, TsChipRow.cs; Lists/TsListRow.cs; Fields/TsField.cs; Surfaces/TsPanel.cs, TsPanelBar.cs; Page/TsEmptyState.cs; Messages/TsProgress.cs; Buttons/TsButton.cs; Type/TsText.cs; Controls/TsSegmented.cs; Theme/Generated/Theme.default.uss (tokens by grep).

No `.uxml` exists in either scope. The one sheet is `SearchUI.uss`. The U-CH audit was not used as proof.
