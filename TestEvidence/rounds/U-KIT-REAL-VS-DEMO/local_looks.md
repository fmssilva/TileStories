# U-KIT-REAL-VS-DEMO · local looks in clients (file:line)

Generated from `python tools/kit_lint.py` (baselined lines, not «print by hand», not tests/DevTools) + a grep for kit look options set by a client. Read-only; nothing fixed. U-KIT-ONE-LOOK input.

## A. Look options a client sets on a kit part (the client overrides the default)

| file:line | code |
|---|---|
| Framework/Media/Runtime/Page/TimeRows.cs:87 | `pill.Form = ButtonStateRule.FormChecked;` |
| Framework/Card/Runtime/Elements/CalloutElement.cs:71 | `Bar.Ink = BarInkOf(tone, _context.FamilyToken);` |
| Framework/Card/Runtime/Elements/PullQuoteElement.cs:76 | `Bar.Ink = BarInkOf(_context.StyleOf(BuiltInElements.ToneStyle, _row), _context.FamilyToken);` |
| Framework/Card/Runtime/Sheet/Screen/OpenSectionView.cs:95 | `Divider.Form = shown ? divider : TsDivider.Track;` |
| Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:315 | `if (Flow != null) Flow.Bar.OverMedia = onPicture;` |
| Framework/Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs:82 | `Button.Kind = placed ? "tonal" : "main";` |
| Framework/AppShell/Runtime/Main/ArPopHost.cs:195 | `Button.Strong = _open && !_leaving;` |

7 lines.

## B. Real-app parts drawn without the kit part (kit_lint baseline), by domain

### AppShell (51)

| file:line | what | kind |
|---|---|---|
| Framework/AppShell/Runtime/Explore/Screen/Explore.uss:3 | `.xp` | domain USS block |
| Framework/AppShell/Runtime/Explore/Screen/ExploreView.cs:10 | `class ExploreView` | domain UI class |
| Framework/AppShell/Runtime/Main/Main.uss:2 | `.main-chrome` | domain USS block |
| Framework/AppShell/Runtime/Notices/Notices.uss:4 | `.app-notices` | domain USS block |
| Framework/AppShell/Runtime/Notices/SystemNoticeDock.cs:14 | `class SystemNoticeDock` | domain UI class |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:4 | `.cam` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:5 | `.cam-view` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:52 | `.entry-page` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:120 | `.scan-frame` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:20 | `background-color: var(--ts-accent)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:122 | `background-color: var(--ts-scrim)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:34 | `background-color: var(--ts-sheet-open)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:7 | `border-color: var(--ts-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:80 | `border-color: var(--ts-line)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:84 | `border-color: var(--ts-line-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:20 | `border-color: var(--ts-sheet-open)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss:7 | `color: var(--ts-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:1 | `.chs` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:52 | `.chs-pv` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:7 | `.entry-page` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:66 | `background-color: var(--ts-accent)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:73 | `background-color: var(--ts-sheet-open)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:57 | `background-color: var(--ts-surface-2)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:58 | `border-color: var(--ts-line)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:80 | `border-color: var(--ts-line-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:66 | `border-color: var(--ts-sheet-open)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:40 | `color: var(--ts-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss:20 | `color: var(--ts-ink-2)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:116 | `-unity-background-image-tint-color: var(--ts-accent-text)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:133 | `-unity-background-image-tint-color: var(--ts-ink-2)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:132 | `-unity-background-image-tint-color: var(--ts-on-positive)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:142 | `.consent` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:62 | `.entry-page` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:7 | `.st` | domain USS block |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:161 | `background-color: var(--ts-accent)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:127 | `background-color: var(--ts-positive)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:72 | `background-color: var(--ts-sheet-open)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:114 | `background-color: var(--ts-tonal)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:114 | `background-color: var(--ts-tonal)` | one glass |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:105 | `color: var(--ts-accent-text)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:25 | `color: var(--ts-ink)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:23 | `color: var(--ts-ink-2)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:127 | `color: var(--ts-on-positive)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/Entry.uss:125 | `color: var(--ts-positive)` | client look |
| Framework/AppShell/Runtime/Onboarding/Screen/EntryPageView.cs:14 | `class EntryPageView` | domain UI class |
| Framework/AppShell/Runtime/Onboarding/Screen/EntryPreview.cs:12 | `class EntryPreview` | domain UI class |
| Framework/AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs:? | `TsShowFrame _frame=new( x1` | helper by hand |
| Framework/AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs:11 | `class ScanFrameView` | domain UI class |
| Framework/AppShell/Runtime/Onboarding/Screen/StartView.cs:16 | `class StartView` | domain UI class |
| Framework/AppShell/Runtime/Router/AppScreens.uss:4 | `.app-screens` | domain USS block |
| Framework/AppShell/Runtime/Router/AppScreens.uss:5 | `background-color: var(--ts-bg)` | client look |

### Apps/LivingRoom (7)

| file:line | what | kind |
|---|---|---|
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:7 | `.card-size` | domain USS block |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:38 | `background-color: var(--ts-ink-3)` | client look |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:32 | `background-color: var(--ts-surface-2)` | client look |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:33 | `border-color: var(--ts-accent)` | client look |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:39 | `border-color: var(--ts-ink-2)` | client look |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:58 | `color: var(--ts-ink)` | client look |
| Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss:39 | `color: var(--ts-ink-2)` | client look |

### Card (88)

| file:line | what | kind |
|---|---|---|
| Framework/Card/Runtime/Blocks/Media/Media.uss:87 | `-unity-text-outline-color: var(--ts-text-halo)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:98 | `.card-action` | domain USS block |
| Framework/Card/Runtime/Blocks/Media/Media.uss:184 | `.card-header` | domain USS block |
| Framework/Card/Runtime/Blocks/Media/Media.uss:9 | `.card-hero` | domain USS block |
| Framework/Card/Runtime/Blocks/Media/Media.uss:227 | `.card-icon` | domain USS block |
| Framework/Card/Runtime/Blocks/Media/Media.uss:277 | `background-color: var(--ts-accent)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:235 | `background-color: var(--ts-bar)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:216 | `background-color: var(--ts-hero-glow)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:309 | `background-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:31 | `background-color: var(--ts-surface-2)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:328 | `border-color: var(--ts-accent)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:214 | `border-color: var(--ts-on-scrim)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:262 | `color: var(--ts-ink)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:257 | `color: var(--ts-ink-2)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:281 | `color: var(--ts-on-accent)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:135 | `color: var(--ts-on-scrim)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:121 | `color: var(--ts-on-scrim-2)` | client look |
| Framework/Card/Runtime/Blocks/Media/Media.uss:85 | `color: var(--ts-text-halo)` | client look |
| Framework/Card/Runtime/Blocks/Visit/Visit.uss:40 | `.card-related` | domain USS block |
| Framework/Card/Runtime/Blocks/Visit/Visit.uss:7 | `.card-today` | domain USS block |
| Framework/Card/Runtime/Elements/Components.uss:345 | `-unity-background-image-tint-color: var(--ts-sheet-open)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:364 | `-unity-background-image-tint-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:332 | `.card-block-slot` | domain USS block |
| Framework/Card/Runtime/Elements/Components.uss:230 | `.card-image` | domain USS block |
| Framework/Card/Runtime/Elements/Components.uss:98 | `.card-text` | domain USS block |
| Framework/Card/Runtime/Elements/Components.uss:51 | `background-color: var(--ts-ink)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:377 | `background-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:40 | `color: var(--ts-accent-text)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:26 | `color: var(--ts-ink)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:146 | `color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Elements/Components.uss:62 | `color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Navigation/Screen/CardMenuOverlay.cs:57 | `new Clickable( x1` | raw control |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:7 | `.card-menu` | domain USS block |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:71 | `.card-pager` | domain USS block |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:37 | `.nav-contents` | domain USS block |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:129 | `.poi-card-nav` | domain USS block |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:21 | `background-color: var(--ts-scrim)` | client look |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:74 | `background-color: var(--ts-surface-2)` | client look |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:75 | `border-color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:109 | `color: var(--ts-ink)` | client look |
| Framework/Card/Runtime/Navigation/Screen/Navigation.uss:56 | `color: var(--ts-ink-2)` | client look |
| Framework/Card/Runtime/Rules/Blocks/ActionsRule.cs:58 | `new Button( x1` | raw control |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:86 | `.card-block-heading` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:86 | `.card-block-slot` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:90 | `.card-compact` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:186 | `.card-full-view` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:71 | `.card-icon` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:7 | `.card-text` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:191 | `.poi-card-mini` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:43 | `background-color: var(--ts-surface-2)` | client look |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:96 | `border-color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:46 | `border-left-color: var(--ts-accent)` | client look |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:27 | `color: var(--ts-accent-text)` | client look |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:9 | `color: var(--ts-ink)` | client look |
| Framework/Card/Runtime/Sheet/Screen/CardParts.uss:156 | `color: var(--ts-ink-2)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:212 | `-unity-background-image-tint-color: var(--ts-elevation-1)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:221 | `-unity-background-image-tint-color: var(--ts-elevation-2)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:315 | `-unity-background-image-tint-color: var(--ts-glass-shadow)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:127 | `.card-block` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:163 | `.card-block-bleed` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:168 | `.card-block-frame` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:155 | `.card-block-heading` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:133 | `.card-block-slot` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:626 | `.card-hero` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:38 | `.card-menu` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:465 | `.card-open-section` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:240 | `.card-section` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:328 | `.card-section-opener` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:629 | `.card-show` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:553 | `.card-text` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:11 | `.poi-card` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:604 | `.poi-card-flow` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:25 | `.poi-card-guide` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:61 | `.poi-card-mini` | domain USS block |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:416 | `background-color: var(--ts-bar)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:588 | `background-color: var(--ts-bg)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:144 | `background-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:629 | `background-color: var(--ts-wall-mark)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:186 | `border-bottom-color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:586 | `border-color: var(--ts-accent)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:254 | `border-color: var(--ts-glass-edge)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:199 | `border-color: var(--ts-hair)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:146 | `border-color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:185 | `border-left-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:187 | `border-right-color: var(--ts-line)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:255 | `border-top-color: var(--ts-glass-hi)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:184 | `border-top-color: var(--ts-surface)` | client look |
| Framework/Card/Runtime/Sheet/Screen/PoiCard.uss:589 | `color: var(--ts-ink)` | client look |

### Find (39)

| file:line | what | kind |
|---|---|---|
| Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs:31 | `TsSurface.Wear(` | client look |
| Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs:38 | `new Button( x1` | raw control |
| Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs:34 | `new ScrollView( x1` | raw control |
| Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs:68 | `new Toggle( x1` | raw control |
| Framework/Find/Runtime/Screen/Minimap/MinimapView.cs:30 | `TsSurface.Wear(` | client look |
| Framework/Find/Runtime/Screen/Results/ResultsListView.cs:33 | `TsSurface.Wear(` | client look |
| Framework/Find/Runtime/Screen/Results/ResultsListView.cs:52 | `new Button( x1` | raw control |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:110 | `.facet-chip` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:110 | `.facet-chips` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:98 | `.facet-group` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:103 | `.facet-title` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:94 | `.filter-groups` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:90 | `.filter-tray` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:207 | `.listen-bar` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:132 | `.minimap` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:154 | `.minimap-dot` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:148 | `.minimap-hit` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:165 | `.minimap-icon` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:141 | `.minimap-map` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:193 | `.results-empty` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:199 | `.results-empty-message` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:189 | `.results-list` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:183 | `.results-panel` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:39 | `.search-bar` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:174 | `.search-bottom` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:57 | `.search-panel` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:31 | `.search-row` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:63 | `.search-suggestions` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:24 | `.search-top` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:46 | `.search-trailing` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:5 | `.search-ui` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:67 | `.suggestion` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:80 | `.view-modes` | domain USS block |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:74 | `background-color: var(--surface-raised)` | client look |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:155 | `background-color: var(--text-primary)` | client look |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:75 | `border-color: var(--outline)` | client look |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:157 | `border-color: var(--ts-minimap-dot-edge)` | client look |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:60 | `color: var(--text-primary)` | client look |
| Framework/Find/Runtime/Screen/Search/SearchUI.uss:106 | `color: var(--text-secondary)` | client look |

### Guide (18)

| file:line | what | kind |
|---|---|---|
| Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss:48 | `.ask-offer` | domain USS block |
| Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss:3 | `.guide-panel` | domain USS block |
| Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss:48 | `color: var(--ts-gold-ink)` | client look |
| Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss:49 | `color: var(--ts-ink)` | client look |
| Framework/Guide/Runtime/Ask/Screen/GuidePanelView.cs:40 | `class GuidePanelView` | domain UI class |
| Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs:32 | `"--ts-glass-shadow"` | client look |
| Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs:25 | `class AzuOnCardView` | domain UI class |
| Framework/Guide/Runtime/Mascot/Screen/GuideCapsule.cs:12 | `class GuideCapsule` | domain UI class |
| Framework/Guide/Runtime/Mascot/Screen/Mascot.uss:3 | `.mascot-figure` | domain USS block |
| Framework/Guide/Runtime/Mascot/Screen/MascotFigureView.cs:13 | `class MascotFigureView` | domain UI class |
| Framework/Guide/Runtime/Tour/Screen/GuideCardStrip.cs:11 | `class GuideCardStrip` | domain UI class |
| Framework/Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs:14 | `class GuideOptionsSheet` | domain UI class |
| Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss:13 | `.guide-capsule` | domain USS block |
| Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss:20 | `.guide-options` | domain USS block |
| Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss:3 | `.guide-strip` | domain USS block |
| Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss:14 | `color: var(--ts-accent-text)` | client look |
| Framework/Guide/Runtime/Tour/Screen/GuideStrip.uss:5 | `color: var(--ts-ink)` | client look |
| Framework/Guide/Runtime/Tour/Screen/TourCaption.cs:10 | `class TourCaption` | domain UI class |

### Media (2)

| file:line | what | kind |
|---|---|---|
| Framework/Media/Runtime/Page/MediaGallery.uss:64 | `.md-filters` | domain USS block |
| Framework/Media/Runtime/Page/MediaGallery.uss:9 | `.md-gallery` | domain USS block |

### Services (4)

| file:line | what | kind |
|---|---|---|
| Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:25 | `background-color: var(--ts-mat-paper-tape)` | one glass |
| Framework/Services/Runtime/Ui/Components/Surfaces/Materials.uss:47 | `background-color: var(--ts-mat-paper-tape)` | one glass |
| Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:? | `scrollOffset= x2` | hand scroll |
| Framework/Services/Runtime/Ui/Components/Type/Type.uss:127 | `--hand-face: var(--ts-el-role-guide)` | one glass |

### Wall (18)

| file:line | what | kind |
|---|---|---|
| Framework/Wall/Runtime/Markers/World/MarkerCircleSpriteFactory.cs:76 | `new Color(` | client look |
| Framework/Wall/Runtime/Markers/World/MarkerClusterView.cs:39 | `new Color(` | client look |
| Framework/Wall/Runtime/Markers/World/MarkerHaloEffect.cs:19 | `new Color(` | client look |
| Framework/Wall/Runtime/Markers/World/MarkerRippleEffect.cs:23 | `new Color(` | client look |
| Framework/Wall/Runtime/Panel/World/WallPanel.uss:8 | `--ts-surf-glass-panel` | client look |
| Framework/Wall/Runtime/Panel/World/WallPanel.uss:8 | `background-color: var(--ts-surf-glass-panel)` | client look |
| Framework/Wall/Runtime/Panel/World/WallPanel.uss:8 | `background-color: var(--ts-surf-glass-panel)` | one glass |
| Framework/Wall/Runtime/Panel/World/WallPanel.uss:9 | `color: var(--ts-ink)` | client look |
| Framework/Wall/Runtime/Rules/BadgeCategoryPalette.cs:35 | `new Color(` | client look |
| Framework/Wall/Runtime/Rules/CategoryPalette.cs:28 | `new Color(` | client look |
| Framework/Wall/Runtime/Rules/MarkerVisualResolver.cs:122 | `new Color(` | client look |
| Framework/Wall/Runtime/Rules/StatusRamp.cs:32 | `new Color(` | client look |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:10 | `.ar-panel` | domain USS block |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:2 | `.ar-pop` | domain USS block |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:26 | `background-color: var(--ts-dot-ring)` | client look |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:28 | `color: var(--ts-glass-over-ink)` | client look |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:29 | `color: var(--ts-glass-over-on)` | client look |
| Framework/Wall/Runtime/Session/Screen/ArStatus.uss:33 | `color: var(--ts-ink-2)` | client look |

### WallTime (14)

| file:line | what | kind |
|---|---|---|
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:39 | `--ts-surf-glass-panel` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:76 | `background-color: var(--ts-accent)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:132 | `background-color: var(--ts-bg)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:86 | `background-color: var(--ts-ink-3)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:67 | `background-color: var(--ts-line)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:23 | `background-color: var(--ts-sheet-open)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:39 | `background-color: var(--ts-surf-glass-panel)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:39 | `background-color: var(--ts-surf-glass-panel)` | one glass |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:131 | `border-color: var(--ts-accent)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:21 | `border-color: var(--ts-glass-edge)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:147 | `border-color: var(--ts-line)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:24 | `color: var(--ts-ink)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControl.uss:102 | `color: var(--ts-ink-2)` | client look |
| Framework/WallTime/Runtime/Control/Screen/TimeControlView.cs:76 | `new Button( x2` | raw control |


## C. Where the real app differs from the demo (found on the sheets; file:line)

| part | file:line | what the client does |
|---|---|---|
| TsNavBar (card) | Card/Runtime/Navigation/Screen/NavBarView.cs:127-138 | the card builds its own `TsNavBar.Look` (Position, Shape, Fill, Indicator, Labels, Bold, ChosenFilled) from card data |
| TsNavBar (card) | Card/Runtime/Rules/Navigation/NavBarRule.cs:176 | indicator default «pill» in the card's data (the demo shows «raised», NB-101) |
| TsNavBar (card) | Card/Runtime/Navigation/Screen/NavBarView.cs:120-122 | icon/chosen/disc-ink tokens picked by the card |
| TsTopBar | Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:315 | `Flow.Bar.OverMedia = onPicture` (dark band over the picture in the 4 looks) |
| TsPlaceFloat (On tap) | Wall/Runtime/OnTap/World/OnTapHost.cs:131, 160-164 | body = the theme's style recipe (Premium card, Playful balloon); the demo forces the balloon |
| main bar Explore icon | AppShell/Runtime/AppShellActions.cs:25 vs Services/Dev/ComponentGallery/ComponentGalleryPages.cs:399, ComponentGalleryLevel4.cs:39 | app: `TsIcons.Explore` by function (binoculars); demo: drawing named «list» |
| AR status panel | AppShell/Runtime/Main/ArPopHost.cs:195 (+ its panel view) | hand-made panel; `Button.Strong` set by the client |
| Explore page | AppShell/Runtime/Explore/Screen/ExploreView.cs:10 | domain UI class, title only (no kit list) |
| Guide panel head | Guide (kit_use_audit G1-G8) | hand-made head over a glass panel |
| search results panel | Find (kit_use_audit F1-F5) | own bars, list and panel |
