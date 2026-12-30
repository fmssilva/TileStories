# App tab · kit catalogue (generated: python tools/kit_catalog.py; edit by hand only «Labels by opt-in»)

Read this before building any UI. A page = a skeleton (L5) + the largest kit parts that fit + data; never rebuild a part's insides,
never copy a part, element or skeleton into a domain page (kit_lint section 9 turns a new domain UI class red). A missing part is
added to the kit first, then this file is regenerated. Levels: L5 skeleton, L4 component, L3 element, L2 line/type, L1 surface, - helper;
the level comes from the guard lists (KitUseGuardSpec) or a «Level N» header; * = read from its folder only.
Files are under `TileStories/Assets/Framework/Services/Runtime/`. Demo pages: `Services/Dev/ComponentGallery/ComponentGallery<page>.cs`.
Glass: two levels (kit_lint section 7). The one glass (--ts-surf-glass-a) for every floating part; the Sheet glass (--ts-glass-sheet,
App tab Looks > Sheet glass) for paper surfaces only: the `TsSheet` paper / `TsSurface` sheet and the solid `TsNavBar` over content.

## Labels by opt-in

Buttons carry no label by default. A page shows a label only for an essential case listed here (the page opts in by name).

<!-- hand-kept: labels -->
| label | page | why it is essential |
|---|---|---|
| the kind discs' words («Gallery», «Then & now», «3D», «360°») | `SubRowView` (Media filters head and sub-row) | four kinds whose icons alone do not say which is which (MD-607, the mockup's head) |
| «Again» | `AnimationOverlay` (Media animation, at its end) | the one action left when a played animation ends; MD-559/589 name it |
| the author's action words on card blocks («Watch», «Tell it on the wall», «Read the story ›», «Tap to reveal», Actions block words) | the card's block views, `ActionsBlockView` circles (U-CL-CARD-3) | the mockups dc-13 / dc-14 show them worded; answers and poll options are content (TsChoice), not labels |
| the tabs' words (Explore · Guide · You; About · Stories · Media …) | `TsNavBar` (the app's and the card's nav bar) | a tab bar, not a button row: the sections' names (NB-02) |
| «See it on screen» · «Continue on the wall» | `ArStatusPanelView` (the lost wall's question, U-WC2-3) | a question whose two answers must be read, each with its icon (§20b decided words) |
| «Well done!» · «Route complete!» · «Next» (AppWords `celebrate_goal`, `celebrate_route`, `celebrate_next`) | `CelebrateEffect` goal forms: Stars panel, Medal, Confetti (`Helpers.Celebrate(Goal/Route)`, the client's Screen UI row) | a goal's panel says what was reached and its one gold CTA goes on; the client may pass its own words (`HelperTarget.NextWords`) (U-KIT-HELPERS-3, Go 4) |
| the Full capsule keys' words («Full», «See through», «Share» … each key's own) | `TsCommandRows` form One (the item page's Full view, `TsItemPage`; never the world bar) | md-23: in Full the commands are one capsule whose keys are read, not guessed; all dropped together when they do not fit (U-MD11, Q8) |
| the key words «Guide» · «About» · «Media» · «Save» (each key's own word) | `TsPlaceFloat` (On tap's place float, its row or its tied keys) | the decided ot5 prints read each key under its disc / on its tape; a place's few actions are named, not guessed (OT-01..134, U-CL-WALL Q1) |
<!-- /hand-kept -->

## L5 page skeletons (5)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| PageView | - | `Ui/Screens/PageView.cs` | A page over its host: head, page area, path list. | - | ItemPage, Level4, Sheet, Templates |
| PathPage | - | `Ui/Screens/PathPage.cs` | One page on the app's path: every page skeleton composes one (U-KIT-PAGE). | - | - |
| TsItemPage | .ts-item-page | `Ui/Components/Page/TsItemPage.cs` | The item page skeleton (U-KIT-ITEM, level 5): one item over a PageView. | - | ItemPage, DemoWorldStage |
| TsScreen | .ts-screen | `Ui/Components/Page/TsScreen.cs` | The page frame: one full screen of one form. | ScreenForm; DockAboveFoot | Level4, Templates, V12Page |
| TsScrollPage | .ts-scroll-page | `Ui/Components/Page/TsScrollPage.cs` | The scroll page: a page body that scrolls inside its host. | - | Level4, Pages, Situations, Timeline |

## L4 components (61)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| DownloadsView* | .ts-downloads | `Ui/Packs/DownloadsView.cs` | Settings' Downloads area: the visit pack's size, state and button. | - | Pages |
| EdgeIndicatorView | .ts-edge-indicator | `Ui/Components/Edge/EdgeIndicatorView.cs` | The screen's edge a line leaves by, drawn for Helpers. | Icon; Angle; RunLength; EdgeLight | Helpers, TapLooks, V12Page |
| FullBalloonView | .ts-full-balloon | `Ui/Components/Balloon/FullBalloonView.cs` | The App tab's Full balloon: a balloon, its line and the tape tied round it, laid out in its parent's px. | - | V12Page |
| PathLineView* | .ts-path | `Ui/Path/PathLineView.cs` | The app's path line under a page title, from the router's crumb. | - | - |
| PathListView* | .ts-path-list | `Ui/Path/PathListView.cs` | «Path history»: the path's pages in a glass panel. | - | - |
| ScrollPaper* | - | `Ui/Components/Nav/ScrollPaper.cs` | The Sub-row's Scroll layout's paper: a parchment sheet between two wooden rollers, drawn for any height. | - | - |
| SubRowArc* | - | `Ui/Components/Nav/SubRowArc.cs` | The Sub-row's one top line (SubRowEdgeRule): straight between the corners, in the level-2 light line's fade, clear at both ends (AT-126, AT-277; KIT-U4A: the arcs ... | - | - |
| SubRowView | .ts-subrow | `Ui/Components/Nav/SubRowView.cs` | The Sub-row: the second row a client's open button shows. | Layout; Head; WellLook; PeriodLook; LayoutValues: row, scroll; WellLooks: raised, sunk, glow; PeriodLooks: raised, glow_underline, outline; KeyLayouts: header, tabs | Level4, Levels, MediaControls, Pages, V12Page |
| TsAnimatedIcon | - | `Ui/Components/Icons/TsAnimatedIcon.cs` | An animated UI icon: its function's frames in a smooth endless loop. | Glyph | Icons |
| TsAxis* | .ts-axis | `Ui/Components/Lists/TsAxis.cs` | The Axis: a line with marks placed along it by share. | - | Marks |
| TsBadge* | .ts-badge | `Ui/Components/Messages/TsBadge.cs` | The Badge: a tag, a photo caption, or a count disc. | Words; Form; Tight; Icon; Forms: tag, soon, caption, wall, strong, count; PillShapes: round, tag | Levels, Marks, Pages |
| TsBeside* | .ts-beside | `Ui/Components/Lists/TsBeside.cs` | The Beside: a mark (ring, number, sample, bar) beside its body. | Centred; Level; Rail | Marks |
| TsBubble | .ts-bubble | `Ui/Components/Talk/TsBubble.cs` | The Bubble: the guide's signed tip, a tail down, its actions. | Words; Who; Tail; Plain; Unsigned; Mine; Note; Thread; Tails: none, down | Marks, Pages |
| TsChevron* | .ts-chevron | `Ui/Components/Page/TsChevron.cs` | The Chevron: Primary opens a panel or page, Secondary a row. | Form; Direction | Levels, Pages, Templates, V12Page |
| TsChoice | .ts-choice | `Ui/Components/Talk/TsChoice.cs` | The Choice: a list or grid of options, the picked one marked. | Layout; Layouts: list, grid | Marks, Pages, V12Page |
| TsComet* | .ts-comet | `Ui/Effects/Comet/TsComet.cs` | The App tab effect «Comet»: a gold trail along a path. | Ribbon | - |
| TsCommandRows | .ts-commands | `Ui/Components/Page/TsCommandRows.cs` | The Command rows: an item's two floors of commands (AT-208, MD-475/476). | Form; Fill; Folded | Level4, Pages, V12Page, DemoWorldStage |
| TsCompare* | .ts-compare | `Ui/Components/Media/TsCompare.cs` | The compare frame: then over now, cut at a handle or faded. | Framed | Pages |
| TsDemoArc | .ts-demo-arc | `Ui/Components/Show/TsDemoArc.cs` | The demo ring's dashed arc: the turn path drawn over a 3D tile. | - | V12Page |
| TsDemoHand* | - | `Ui/Components/Show/TsDemoHand.cs` | The App tab's «Demo hand» (1.2.7, DC-218): one layer over the whole screen that paints the guide's hand (the guidance finger, 30 x 39, | - | Marks, V12Page |
| TsDemoRing* | .ts-demo-ring | `Ui/Components/Show/TsDemoRing.cs` | The Demo hand's drag form (MD-156): a 40 pt glass ring; path DemoHandRule.Drag, looks Show.uss. | - | - |
| TsDots* | .ts-dots | `Ui/Components/Messages/TsDots.cs` | Progress as dots, the kit's one dots part (U-CL K5). | Count; At; Shape; Upto; Pill; OnScrim; Shapes: steps, round | Marks, Pages, V12Page |
| TsEmptyState* | .ts-empty | `Ui/Components/Page/TsEmptyState.cs` | States > Empty: a target not there yet, with its own picture. | Art; Soon | Pages |
| TsFilterPanel | .ts-filters | `Ui/Components/Nav/TsFilterPanel.cs` | The Filters panel (KIT-U4A, D2): an eyebrow, then one inner box. | - | Levels, Sheet |
| TsFloatPlayer* | .ts-float-player | `Ui/Components/Mini/TsFloatPlayer.cs` | The Float player: a playing video left small at the top right. | - | - |
| TsGrid* | .ts-grid | `Ui/Components/Lists/TsGrid.cs` | The Grid: equal-width cells in rows that wrap (one to six columns). | Columns; Lined; Centred; Spaced; ColumnCounts: 1, 2, 3, 4, 5, 6 | Marks |
| TsIllustration* | .ts-illustration | `Ui/Components/Page/TsIllustration.cs` | The kit's pictures: empty-state grid, audio disc, camera-off disc. | Kinds: azulejo, effect, camera-off | - |
| TsItemBar* | .ts-itembar | `Ui/Components/Page/TsItemBar.cs` | The Item bar: a bar panel holding the Guide, the list's thumbs (media thumbs, a badge mark), the open one ringed, "n of N". | - | ItemPage, Pages, V12Page |
| TsItemPanel* | .ts-item-panel | `Ui/Components/Page/TsItemPanel.cs` | The item panel: an item page's description under the divider (U-KIT-ITEM). | - | ItemPage |
| TsList* | .ts-list | `Ui/Components/Lists/TsList.cs` | A list: rows with dividers between them, framed in Playful. | Marker | Marks, Pages |
| TsListPoint* | .ts-list-point | `Ui/Components/Lists/TsListPoint.cs` | The List point: one reading-list line, its bullet or number, then words. | - | Marks |
| TsListRow* | .ts-row | `Ui/Components/Lists/TsListRow.cs` | A list row: icon, words, line, value and a trailing part. | Chosen; ChosenPlain; ShowPressed; ShowFocus; Words; Bare; WallDot; Read; Line; Icon; IconWell; Value; Expanded; About; Progress | Level4, Marks, Pages, Sheet, Situations |
| TsMaskedImage* | .ts-masked | `Ui/Components/Media/TsMaskedImage.cs` | A picture clipped to the look's content motif by the TsMaskedImage UI Shader Graph. | Picture; Motif; Reveal; Motifs: soft, arch, scallop, cartouche | Pages |
| TsMediaFrame* | .ts-media | `Ui/Components/Media/TsMediaFrame.cs` | The Media frame: every block picture's frame. | Plain; Fit; Missing; Picture; Flush; Bleed; Fits: cover, contain, stretch; ThumbRadii: m, s, round | Helpers, Pages, V12Page |
| TsMediaGrid* | .ts-media-grid | `Ui/Components/Media/TsMediaGrid.cs` | The media grid (U-CL C7): rows of media tiles, columns and holes. | Dense; Fill; Height; BigSpan | Pages |
| TsMediaTile* | .ts-media-tile | `Ui/Components/Media/TsMediaTile.cs` | The media tile: one picture tile for every grid and strip. | Shape; Size; Stage; Flush; Corner; Mark; Shapes: square, big, wide, tall; Sizes: m, s | Pages, TapLooks, Timeline |
| TsMini | .ts-mini | `Ui/Components/Mini/TsMini.cs` | The Mini: the card's small sheet at the screen's foot. | - | Levels |
| TsMiniPlan* | .ts-mini-plan | `Ui/Components/Media/TsMiniPlan.cs` | A mini-plan: a 360's compass tile or a wall seen from above. | Forms: Compass, Wall | Helpers |
| TsNavBar | .ts-navbar | `Ui/Components/Nav/TsNavBar.cs` | The Navigation bar: one painted bar of items, one chosen. | - | Icons, Level4, Pages, Templates, V11Page |
| TsNotice | .ts-message | `Ui/Components/Messages/TsNotice.cs` | A system notice or toast: the app speaking about itself. | Words; Kind; Status; Sub; Eyebrow; Icon; Compact; Wide; Stack; Column; Below; Look; Kinds: system, toast; Statuses: info, warn, ok; Looks: disc, edge, tile | Level4, Marks, Pages, V12Page |
| TsOpenRow | .ts-open-row | `Ui/Components/Lists/TsOpenRow.cs` | The Open Row: a preview's last line that opens a page. | - | V12Page |
| TsPageLink* | .ts-page-link | `Ui/Components/Lists/TsPageLink.cs` | The Page link: a neighbour page's card, label over name. | End | Marks |
| TsPager* | .ts-pager | `Ui/Components/Lists/TsPager.cs` | The Pager: side-by-side pages in a clipped row, tallest page sets height. | - | Marks |
| TsPeriodHead* | .ts-period | `Ui/Components/Timeline/TsPeriodHead.cs` | The period section header: date key, name, count, line to the end. | Words | - |
| TsPictureLink* | .ts-plink | `Ui/Components/Media/TsPictureLink.cs` | The Picture link: a link to a media item, picture first. | Stacked; Picture; Tag; Words | Pages, TapLooks |
| TsPlaceFloat | .ts-place-float | `Ui/Components/Balloon/TsPlaceFloat.cs` | The place float: what a place opens on the wall (On tap). | - | - |
| TsPlayList* | .ts-play-list | `Ui/Components/Lists/TsPlayList.cs` | The Play list: an in-page list of things that play (U-KIT-ITEM, MD-139/153/559). | - | ItemPage |
| TsPointLayer* | .ts-pointlayer | `Ui/Components/Page/TsPointLayer.cs` | The Point layer: numbered points over a picture, model or 360. | - | Pages |
| TsPointList* | .ts-point-list | `Ui/Components/Page/TsPointList.cs` | The Point list: an item's numbered points in its panel (U-KIT-ITEM). | - | ItemPage |
| TsPointMarker* | .ts-pointmarker | `Ui/Components/Page/TsPointMarker.cs` | The Point marker: a numbered disc in its number's category colour. | Number; Chosen; Path | Pages, TapLooks |
| TsScroll* | .ts-scroll | `Ui/Components/Page/TsScroll.cs` | The page scroller: no bars; glides, pages, reveals, drags. | FillPage; Centre | Celebrations, Gestures, Harness, Helpers, Level4 |
| TsShowFrame | .ts-show-frame | `Ui/Components/Show/TsShowFrame.cs` | The App tab's «Show frame»: camera corners round what is shown. | Look; Looks: show, scan, target | Helpers, V12Page |
| TsStage* | .ts-stage | `Ui/Components/Media/TsStage.cs` | The Stage: what stands in an item's frame, its slots (U-KIT-ITEM). | - | DemoWorldStage |
| TsStatusRow* | .ts-statusrow | `Ui/Components/Messages/TsStatusRow.cs` | The status row: a state told on its own glass row. | - | V12Page |
| TsTimeline | .ts-timeline | `Ui/Components/Timeline/TsTimeline.cs` | The Timeline: Media's lanes, period grid, or dated story events. | Look; Direction | TapLooks, Timeline |
| TsTopBar | .ts-topbar | `Ui/Components/Page/TsTopBar.cs` | The Top bar (AT-65/136/204/214): every page head's one skeleton, one surface. | - | Level4, Pages, Templates, V12Page |
| TsTransfer | .ts-transfer | `Ui/Components/Messages/TsTransfer.cs` | The Transfer: a download's plate with its state and one action. | - | Level4, V12Page |
| TsTransport | .ts-transport | `Ui/Components/Mini/TsTransport.cs` | The transport: one owner of the play, pause, seek and stop keys. | - | Level4, Pages, V12Page |
| TsVoiceRecorder* | .ts-vrec | `Ui/Components/Talk/TsVoiceRecorder.cs` | The Voice recorder: veil, tap plate, hold pill and gestures. | - | Pages |
| TsVoiceWave* | .ts-wave | `Ui/Components/Talk/TsVoiceWave.cs` | The voice wave: rounded bars following a voice or a take. | - | - |
| TsWorldCard* | .ts-world-card | `Ui/Components/Page/TsWorldCard.cs` | The world card: a card page laid on the wall (the world container's card), its frame material and its design size. | - | - |

## L3 elements (19)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| TsAvatarButton* | .ts-avbtn | `Ui/Components/Buttons/TsAvatarButton.cs` | The Avatar button: the guide's face, ring, badge and gold light. | Initials; Minor | Levels, Marks, Pages, V11Page, V12Page |
| TsButton | .ts-btn | `Ui/Components/Buttons/TsButton.cs` | The Button: main, tonal, glass, outline, text, soft, positive or CTA. | Words; Kind; Minor; Act; Icon; Full; Hug; Kinds: main, tonal, glass, outline, outline-bold, text, positive, cta; Sizes: s, m | Icons, Levels, Marks, Pages, Situations |
| TsButtonStack* | .ts-button-stack | `Ui/Components/Buttons/TsButtonStack.cs` | A button pair or stack: equal widths side by side, stacked when words overflow. | - | Templates, V12Page |
| TsChip | .ts-chip | `Ui/Components/Chips/TsChip.cs` | The Chip: a filter or a suggestion, with icon, dot or value. | Words; Kind; On; IconDisc; Icon; IconAtEnd; Value; Kinds: filter, suggestion | Level4, Levels, Marks, Pages, Sheet |
| TsChipRow* | .ts-chiprow | `Ui/Components/Chips/TsChipRow.cs` | The Chip row: one scrolling line (the kit's TsScroll) whose chips fade by alpha at its edges (TsScroll.MaskFade, FadeEdgeRule; MD-170: on glass content fades, no ... | Wrap; FadeOff | Level4, Pages, Sheet, Situations, V11Page |
| TsField | .ts-field | `Ui/Components/Fields/TsField.cs` | The Text field, search box and Field button of the kit. | Lead; Rest; Size; Chosen; Open; Kind; Context; State; Value; Placeholder; PlaceholderShort; Lines; Lift; Error; Kinds: text, search, button; Sizes: regular, compact; Contexts: content, chrome; States: focus, error, ... | Levels, MediaControls, Pages, V12Page |
| TsIcon* | - | `Ui/Components/Icons/TsIcon.cs` | One UI line icon, drawn with Painter2D at the look's icon stroke. | Function; Bold; Filled | Icons, Level4, Marks, MediaControls, Pages |
| TsIconButton | .ts-ibtn | `Ui/Components/Buttons/TsIconButton.cs` | The Icon button: the kit's disc in a 48 pt target. | Icon; Kind; Size; Act; Context; OverMedia; Label; Named; Kinds: glass, solid, main, plain; Sizes: s, m, l; Contexts: chrome, field, head; Faces: balloon | Gestures, Icons, ItemPage, Level4, Levels |
| TsIcons* | - | `Ui/Components/Icons/TsIcons.cs` | The kit's icons by function: drawing, family, state pair, frames, mood. | - | Gestures, Icons, ItemPage, Level4, Levels |
| TsPeriodKey | .ts-period-key | `Ui/Components/Timeline/TsPeriodKey.cs` | The period key: the one raised date key, worn by the sub-row's period keys and the period head's key (AT-261). | - | Levels |
| TsPressable* | - | `Ui/Components/Buttons/TsPressable.cs` | The kit's tap base: still, pressed, lit and strong states. | Tones: danger, system | Levels |
| TsProgress | .ts-progress | `Ui/Components/Messages/TsProgress.cs` | Progress as a bar, segments or a media time bar. | Thin; Listening; Marks; Shapes: bar, segments, time | Levels, Marks, Pages |
| TsRingMark | .ts-ring-mark | `Ui/Components/Messages/TsRingMark.cs` | The Ring mark (Level 3): a solid, dashed or dotted status ring. | Line; Size; Tone; Sizes: m, s; Tones: 0, 1, 2, 3, 4 | Marks |
| TsSegmented | .ts-seg | `Ui/Components/Controls/TsSegmented.cs` | The Segmented control: two to five exclusive segments, the chosen one marked. | Selected; Size; Selections: thumb, fill, auto; Sizes: regular, compact | Levels, MediaControls, Pages, TapLooks, Templates |
| TsSlider | .ts-slider | `Ui/Components/Controls/TsSlider.cs` | The Slider: Unity's Slider on the theme's tokens, with marks. | Words; Value; ValueHidden | Pages, V12Page |
| TsStars | .ts-stars | `Ui/Components/Helpers/TsStars.cs` | The Stars (Level 3): 0-3 stars, the middle one larger. | Count | Celebrations |
| TsStatusDot | .ts-status-dot | `Ui/Components/Buttons/TsStatusDot.cs` | The kit's one round mark: a status dot on a corner. | Cta; Kind; Icon; Tone; Size; On; Moment; Marked; Corner; Status; Kinds: status, wall, family, notice, stop, event, record, disc, sample, point; Statuses: ok, look, limited, gone, error, off, chosen; Sizes: m, s; ... | Levels, Marks, Pages, V12Page |
| TsSwitch | .ts-switch | `Ui/Components/Controls/TsSwitch.cs` | The Switch: Unity's Toggle drawn as a track and a knob. | - | Pages, Templates, V12Page |
| TsTap* | - | `Ui/Components/Buttons/TsTap.cs` | The kit's one tap answer: press look, cue, then the action. | - | TapLooks |

## L2 lines and type (11)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| TsDivider | .ts-divider | `Ui/Components/Lists/TsDivider.cs` | The Divider: the kit's one separator, five levels from plain to artistic. | Form; Down; Fine; Strong; FormNames: Base line, Light line, Line with symbol, Tile line, Important line | Levels, Pages, Separators, V12Page |
| TsGlint | .ts-glint | `Ui/Components/Surfaces/TsGlint.cs` | The glass glints child (AT-236/238): GlintRule's lights, before the hand line. | - | - |
| TsHalo | .ts-halo | `Ui/Components/Surfaces/TsHalo.cs` | The CTA light round a lit part's shape, painted only outside it. | Shape; Radius; Sparks; Edged | V12Page |
| TsLoader* | - | `Ui/Components/Type/TsLoader.cs` | A loader's beat: the one copy the spinner and tiles share. | - | - |
| TsMark* | .ts-mark | `Ui/Components/Type/TsMark.cs` | The screen's one marked line over its style's Highlight (Playful: a brush stroke). | - | Pages |
| TsReadAlong* | - | `Ui/Components/Type/TsReadAlong.cs` | The read-along: lights the words being said in any text. | - | Pages, V11Page |
| TsReadingLight | .ts-reading-light | `Ui/Components/Surfaces/Light/TsReadingLight.cs` | The Reading light (Level 2): a light on the read part's rim. | - | Marks, Study |
| TsRoughFrame | .ts-rough-frame | `Ui/Components/Surfaces/TsRoughFrame.cs` | Playful's hand-drawn part, painted past its box. | Seed; TailAt; Tail; TailSide; Sides: bottom, top, left, right | - |
| TsSpinner* | .ts-spinner | `Ui/Components/Type/TsSpinner.cs` | The spinner loader: a round track whose accent quarter turns. | - | Pages |
| TsText* | .ts-type | `Ui/Components/Type/TsText.cs` | A line of words in one type role, on its size token. | Caps; Gold; Quiet; Lead; Paragraph; Below; Words; Role; Size; Weight; UnityBox; Italic; Ellipsis; Align; On; LeadRule; WallDot; Roles: display-xl, display, hero, title, heading, body, open, label, lead, lede, quote, ... | Celebrations, Effects, Gestures, Helpers, Icons |
| TsTiles* | .ts-tiles | `Ui/Components/Type/TsTiles.cs` | The tiles loader: five azulejo tiles moving in turn (Premium breathes, Playful hops). | - | Pages |

## L1 surfaces (16)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| TsBackdrop* | .ts-backdrop | `Ui/Components/Surfaces/TsBackdrop.cs` | The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills. | - | Pages, Templates, V12Page |
| TsFade* | .ts-fade | `Ui/Components/Surfaces/TsFade.cs` | The fade part: a drawn one-colour gradient over its parent, stops from a token; its colour at --fade-colour-alpha (the page's one glass). | - | - |
| TsGlassSource | .ts-glass-source | `Ui/Components/Surfaces/Glass/TsGlassSource.cs` | The world behind the glass: a picture, its blurred copies. | - | Helpers, Levels, Situations, V11Page, V12Page |
| TsGrabber* | .ts-grabber | `Ui/Components/Surfaces/TsGrabber.cs` | The Grabber: the short bar a sheet is pulled and tapped by. | - | TapLooks |
| TsHills* | .ts-hills | `Ui/Components/Surfaces/TsHills.cs` | Two hand-drawn hills (accent behind, ground in front), shown where --ts-hills is above 0. | - | - |
| TsLight* | - | `Ui/Components/Surfaces/Light/TsLight.cs` | The App tab's moving light: the one owner of the light shader. | - | Marks, Study, V11Page |
| TsLiveGround | .ts-live-ground | `Ui/Components/Surfaces/Light/TsLiveGround.cs` | The Live ground's layer (AT-247, V11): LiveGroundRule's soft blobs drawn as baked pictures, each blob's radial stops from the theme, under its frost: the one glass ... | - | - |
| TsMaterial* | - | `Ui/Components/Surfaces/TsMaterial.cs` | Dresses a non-panel element in one of the theme's wear materials (balloon, frame: the paper card pinned with tape). | Kinds: balloon, frame | Pages |
| TsPanel* | .ts-panel | `Ui/Components/Surfaces/TsPanel.cs` | The Panel: a container wearing the one glass (its default kind, U-KIT-ONE-LOOK 29 Dec: every panel = the item text panel's glass); lit, headed or tilted. | Kind; Size; Floating; OverWorld; Tilted; Cta; Sizes: s, m, l | Effects, Gestures, Helpers, Marks, MediaControls |
| TsPanelBar* | .ts-panelbar | `Ui/Components/Surfaces/TsPanelBar.cs` | The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface. | Surface; Side | Pages |
| TsSheet* | .ts-sheet | `Ui/Components/Surfaces/TsSheet.cs` | The kit sheet: a dock form and a Peek/Half/Full stops form. | Title; Line; Stacked; GrabberOff; Fit; Side; HeadOff; Stops: peek, half, full | Harness, Marks, Pages, Sheet, Situations |
| TsSurface | .ts-surface | `Ui/Components/Surfaces/TsSurface.cs` | TsSurface: the App tab's surfaces. | Kinds: glass, solid, ink, well, stage, card, nested, bar, sheet, stack; Sizes: s, m, l; LevelSizes: s, m, l, round; Hues: about, stories, media, play, visit, guides, community, animate; Inks: about, stories, media, ... | Level4, Levels, Pages, Separators, V11Page |
| TsTextPanel* | .ts-textpanel | `Ui/Components/Surfaces/TsTextPanel.cs` | The text panel (V12d item page, AT-255): a glass panel with its grab handle on its top edge, the eyebrow, the title and the body, | - | V12Page |
| TsVeil* | .ts-veil | `Ui/Components/Surfaces/TsVeil.cs` | The Veil: the mode's glass over what lies under a piece. | Form; Forms: glass, scrim, cover | - |
| TsVolume | .ts-volume | `Ui/Components/Surfaces/TsVolume.cs` | The volume child: VolumeRule's layers for a surface. | - | Helpers |
| TsWash | .ts-wash | `Ui/Components/Surfaces/TsWash.cs` | The Wash (Level 1): a part's ground tinted in its family's colour, deepest at its top, with a start drawn there. | - | Marks |

## Kit utilities (no level) (9)

| part | block | file | what | options | demo pages |
|---|---|---|---|---|---|
| HelperBar | .ts-helper-bar | `Ui/Components/Helpers/HelperMarks.cs` | The show highlight's other screen forms: bar, ring, guide's zoom. | - | - |
| HelperBeacon | .ts-helper-beacon | `Ui/Components/Helpers/HelperBeacon.cs` | The beacon (H5): a place to go to; asked of Helpers.Show. | - | - |
| TsClock | - | `Ui/Motion/TsClock.cs` | The kit's clock parts (U-KIT-LAYERS-2): a part that ticks, steps through a demo or tweens a value asks one of these, never its own schedule period. | - | Gestures |
| TsHelperArrow | - | `Ui/Components/Helpers/TsHelperArrow.cs` | The pointer arrow (H3): an extruded 3D arrow facing the camera. | - | - |
| TsHelperFigure | - | `Ui/Components/Helpers/TsHelperFigure.cs` | The visitor figure (H4-D) and its green chevrons lying on the floor. | - | - |
| TsMoveArrows | - | `Ui/Components/Helpers/TsMoveArrows.cs` | The move arrows (H6): three pairs of 3D arrows round a piece. | - | - |
| TsParts | - | `Ui/Components/TsParts.cs` | The kit's shared parts: modifier classes, frame child, focus ring. | ContractNames: --hand, --vol, --wave-rest, --icon-stroke, --fade-, --masked-motif, --stamp-tilt, --type-caps, --chevron-, --itembar-, --timeline-, --demo-arc-, --panelbar-, --navbar-hi-grow, --loader-beat | Levels, TapLooks |
| TsRing | - | `Ui/Components/TsRing.cs` | The focus ring, painted outside its part by the look's gap and width. | - | - |
| TsTones | - | `Ui/Components/TsTones.cs` | The Tones: a reading part's tone as the kit's ink tokens. | - | Marks |

## World container

What goes on the wall or in the world is one call into the world container: a place's group (`WorldLayer.Place(id)`:
`Open` a panel beside it, `Enter` a state), the inert wall (`Hold`), the pieces at once (`Admit`); the kit's skeletons reach it
through `IWorldStage` (`WorldStage.Current`). Never a world-space panel, a projection or a position of a page's own
(kit_lint section 14, WorldOwnerGuardTests). A piece is laid by `group.Lay(item, PlacingAids, origin)` (its flight, aids,
snap and bar: `WorldPiece`, fill `piece.Commands`), pictures a dock's text scrolls past by `group.Print(slots, dockTop, aids)`;
Back (`ReturnLaid`) and a page left (`PathPage.Shut` → `Return(owner)`) fly them back to their dock. Where the visitor stands comes
with every laid piece (`WorldLayer.Standing`: the person chevron and the pill); a gallery laid together passes one `WorldItem.Entry`.

| entry | file | what | calls |
|---|---|---|---|
| IWorldStage | `Ui/Screens/IWorldStage.cs` | The world container's door for the kit's skeletons (IWorldStage, WorldStage, WorldGround, IWorldSight). | Use, ResetStaticState |
| WorldLayer | `Wall/Runtime/Panel/World/WorldLayer.cs` | The wall's world layer: band, rows, places, inert count, pieces at once. | SeenAt, SeenQuad, SeenBox, LeaveTheWall, PieceOf, Place, StateOf, Enter, Sees, Takes, Lay, Print, SeeThrough, InertOf, Hold, Dispose, Keep, Admit, ReturnLaid, Undo, Return, PieceClear, LaidRects, FreeArea, Of, Use, Add, Rows, Covers, Band, ScreenRoot, WorldRoot, ScreenObstacles, OnScreenPx |
| WorldLayers | `Wall/Runtime/Panel/World/WorldLayers.cs` | The one door for depth and draw order in the world. | Seat, Tag, Root, Place |
| WorldStackRule | `Wall/Runtime/Rules/World/WorldStackRule.cs` | The world's one draw order: distance from the wall, then bands. | Depth, Mark, Piece, Body, Shadow, Rank, Bodies, Order, Numbered, Range, LayerOf, Row, Inside, Covered, BarEdge, Edge, Tuck |
| PlaceWorldGroup | `Wall/Runtime/Panel/World/PlaceWorldGroup.cs` | One place in the world: state, one panel, laid pieces. | FrameOf, Spot, AzuSpot, AzuPiece, Enter, Apply, Open, ClosePanel, Print, StopPrint, ReturnAll, Lay, Fit |
| PlaceGroupRule | `Wall/Runtime/Rules/World/PlaceGroupRule.cs` | A place's state decides what each of its children shows. | Of, Row, AzuOf, AzuRank, HoldsAPanel, Name |
| WorldBudgetRule | `Wall/Runtime/Rules/World/WorldBudgetRule.cs` | How many pieces the wall holds at once, by verb (MD-196). | Cap, Over |
| WorldPiece | `Wall/Runtime/Panel/World/WorldPiece.cs` | A laid piece: dock to spot and back; the visitor handles it. | Of, CornersOf, ResetStaticState, Holds, Back, Return, Freeze, Fade, Find, CelebrateTarget, OpenBar, FoldBar, SetPose, ShowTheControls, HideControls, ResetPose, Close, ToggleGizmo, OpenGizmo, CloseGizmo, Corners, OnWall, Seat |
| WorldFlyRule | `Wall/Runtime/Rules/World/WorldFlyRule.cs` | A piece's flight between the screen and the wall (MD-329). | Token, Seconds, Frame, Away |
| WorldPrintRule | `Wall/Runtime/Rules/World/WorldPrintRule.cs` | The printer: a picture leaves the dock and returns (MD-195/325). | Act |
| StandingFlow | `Wall/Runtime/Panel/World/StandingFlow.cs` | Where the visitor stands for the piece in hand, applied each frame. | SideFor, WayFor, ArrivedFor, Forget, Figure, PillAt, Beside, Spots |
| StandingRule | `Wall/Runtime/Rules/Session/StandingRule.cs` | Visitor position: a piece's best spot and the hint to reach it. | Hfov, Distance, Best, Step, Side, Word |

## Gestures

Every drag, pinch and carry is one form of the gesture part (`Services/Runtime/Gestures`, door `Gesture`): `Gesture.Swipe` (claims
past the slop, hands the rest to the scroll), `Gesture.Press` (the finger at once: a sheet, a size key), `Gesture.Pinch` (one finger
drags or pans, two pinch, taps, Ctrl + wheel), `Gesture.Carry` (hold to lift, a drag before the hold scrolls), `Gesture.Watch`
(a finger down and lifted, never claimed: a pressed look); a gallery's spread
is `TwoFingerPinch`, a button's hold `LongPress.On`. The client keeps what the gesture does; it never captures a pointer or
tracks fingers itself (kit_lint section 25). Thresholds: `GestureRule`. Demo page Gestures (App tab 1.2.7).

| entry | file | what | calls |
|---|---|---|---|
| Gesture | `Services/Runtime/Gestures/Gesture.cs` | The kit's one gesture door: swipe, press, pinch-pan, hold-carry, watch. | Swipe, Press, Handed, Pinch, Carry, Watch |
| SwipeGrab | `Services/Runtime/Gestures/SwipeGrab.cs` | A swipeable part claims a finger once it moved, never at touch-down. | - |
| PressDrag | `Services/Runtime/Gestures/PressDrag.cs` | A drag that starts at touch-down: the finger is the part's. | Down, Take, Move, Up, Cancel |
| PinchPan | `Services/Runtime/Gestures/PinchPan.cs` | Fingers on a frame: drag or pan, pinch, taps, Ctrl + wheel. | Clear |
| HoldCarry | `Services/Runtime/Gestures/HoldCarry.cs` | Hold a thing to lift and carry it; dragging first scrolls. | Down, Move, Tick, End, Let |
| TwoFingerPinch | `Services/Runtime/Gestures/TwoFingerPinch.cs` | Two fingers on an element as one pinch: began, spread scale, ended. | Begin, Spread, End |
| LongPress | `Services/Runtime/Gestures/LongPress.cs` | A long press on a button: held Seconds, `held` runs. | On, DueOnLaterFrame |
| GestureRule | `Services/Runtime/Gestures/GestureRule.cs` | The gesture part's thresholds and steps, pure: one table. | WheelFactor, PinchFactor, Span, Mid, PastSlop, Hold |

## Icons by function (104)

A page asks for a function, never a drawing: `new TsIconButton(TsIcons.Map)`, `Icon = TsIcons.Close` (kit_lint sections 15-16).
Chosen or on draws the same drawing bold (`TsIcon.Bold`, `--ts-icon-stroke-bold`); a pair shows its second drawing when on
(`TsIcon.On`, a `checked` button); an animated function loops (`TsAnimatedIcon`). A missing function enters `TsIcons.cs` first;
a wall never changes a function's icon. A category's line symbol is a content symbol (`TsIcons.Symbols`). All on the demo page Icons.
Pairs: an action pair shows the NEXT action (playing → pause, on the wall → to the screen); a state pair shows the CURRENT state
(checked = the state is on: muted → mute); a toggle keeps its drawing and goes bold.

| function | `TsIcons.` | drawing | family | meaning | more |
|---|---|---|---|---|---|
| model_3d | Model3d | model3d | media | 3D model | - |
| view_360 | View360 | view360 | media | 360 view | - |
| before_after | BeforeAfter | beforeAfter | media | Before and after | - |
| media | Media | image | media | Media | - |
| gallery | Gallery | gallery | media | Gallery | - |
| animate | Animate | animate | media | Animate | animated |
| compose | Compose | compose | media | Compose | animated |
| on_the_wall | OnTheWall | onWall | ar | On the wall | pair action → toScreen, animated |
| to_screen | ToScreen | toScreen | ar | To the screen | - |
| full_screen | FullScreen | expand | media | Full screen | pair action → collapse |
| fit | Fit | fit | media | Fit | - |
| points | Points | points | media | Points | - |
| guided_tour | GuidedTour | tour | guides | Guided tour | - |
| see_through | SeeThrough | eye | media | See through | - |
| turn_phone | TurnPhone | turnPhone | ar | Turn the phone | - |
| play | Play | play | media | Play | pair action → pause |
| cc | Cc | cc | media | Captions | pair toggle |
| video | Video | video | media | Video | - |
| about | About | info | about | About | - |
| story | Story | storyBookStars | stories | Story | - |
| guide | Guide | guideStar | cta | Guide | - |
| listen | Listen | headphones | guides | Listen | - |
| games | Games | knight | play | Games | - |
| visit | Visit | pin | visit | Visit | - |
| community | Community | people | community | Community | - |
| sources | Sources | sources | meta | Sources | - |
| search | Search | search | nav | Search | - |
| send | Send | send | cta | Send | - |
| filter | Filter | filters | nav | Filter | - |
| order | Order | sort | stories | Order | - |
| map | Map | map | visit | Map | - |
| explore | Explore | binoculars | nav | Explore | - |
| history | History | history | nav | History | - |
| back | Back | back | nav | Back | - |
| close | Close | close | nav | Close | - |
| minimise | Minimise | down | nav | Minimise | - |
| save | Save | heart | community | Save | - |
| share | Share | share | community | Share | - |
| download | Download | download | app | Download | - |
| cloud | Cloud | cloud | app | Cloud content | - |
| ar | Ar | arLetters | ar | AR | - |
| you | You | user | app | You | - |
| settings | Settings | gear | app | Settings | - |
| language | Language | language | app | Language | - |
| text_size | TextSize | textSize | app | Text size | - |
| mode | Mode | moon | app | Light or dark | pair action → sun |
| sound | Sound | sound | media | Sound | pair state → mute |
| offline | Offline | offline | mood | Offline | mood offline |
| warning | Warning | warning | mood | Warning | mood warn |
| error | Error | error | mood | Error | mood error |
| info | Info | info | nav | Information | - |
| ar_searching | ArSearching | arSearching | ar | AR searching | animated |
| ar_point | ArPoint | arWall | ar | AR point at the wall | - |
| ar_found | ArFound | arFound | ar | AR wall found | - |
| ar_limited | ArLimited | arLimited | ar | AR limited | mood warn |
| ar_relocalising | ArRelocalising | arRelocal | ar | AR finding the wall again | - |
| ar_lost | ArLost | arLost | ar | AR lost | mood error |
| scale | Scale | scale | ar | Scale | - |
| move | Move | move | ar | Move | - |
| reset | Reset | again | ar | Reset | - |
| undo | Undo | undo | nav | Undo | - |
| check | Check | check | nav | Done | - |
| up | Up | up | nav | Up | - |
| down | Down | down | nav | Down | - |
| forward | Forward | chev | nav | Forward | - |
| more | More | more | nav | More | - |
| add | Add | add | nav | Add | - |
| mic | Mic | mic | app | Speak | - |
| trash | Trash | trash | app | Delete | - |
| lock | Lock | lock | app | Locked | - |
| spark | Spark | spark | cta | The guide's spark | - |
| sparkles | Sparkles | sparkles | cta | Something new | - |
| pause | Pause | pause | media | Pause | - |
| stop | Stop | stop | media | Stop | - |
| prev | Prev | prev | media | Previous | - |
| next | Next | next | media | Next | - |
| back10 | Back10 | back10 | media | Back 10 seconds | - |
| fwd10 | Fwd10 | fwd10 | media | Forward 10 seconds | - |
| compare | Compare | compare | media | Compare | - |
| arrow | Arrow | arrow | nav | This way | - |
| camera_off | CameraOff | cameraOff | app | Camera off | - |
| camera | Camera | camera | app | Camera | - |
| turn_model | TurnModel | turn3d | media | Turn the model | - |
| style | Style | sparkle | media | Style | - |
| flip | Flip | turn | nav | Turn over | - |
| thumb_up | ThumbUp | thumbUp | community | I like it | - |
| thumb_down | ThumbDown | thumbDown | community | I don't like it | - |
| rating | Rating | star | community | Rating | - |
| quote | Quote | quote | stories | Quote | - |
| read | Read | lines | about | Read | - |
| time | Time | clock | visit | Opening hours | - |
| accessibility | Accessibility | access | visit | Getting in | - |
| tickets | Tickets | ticket | visit | Tickets | - |
| light | Light | sun | visit | Best light | - |
| jump_to | JumpTo | jumpTo | nav | Go to | - |
| grid | Grid | grid | nav | Grid | - |
| timeline | Timeline | timeline | stories | Timeline | - |
| chat | Chat | chat | community | Conversation | - |
| chart | Chart | chart | about | Figures | - |
| film | Film | film | media | Film | - |
| magic | Magic | wand | app | Magic touch | - |
| phone | Phone | phone | ar | Your phone | - |
| royal | Royal | crown | stories | Kings and queens | - |
| motion | Motion | motion | app | Motion | - |

## USS blocks no class owns

| sheet | blocks |
|---|---|
| `Ui/Components/Balloon/PlaceFloat.uss` | .ts-glass-vol |
| `Ui/Components/Components.uss` | .ts-celebrate |
| `Ui/Components/Fields/Fields.uss` | .ts-field-group |
| `Ui/Components/Lists/Lists.uss` | .ts-open-row-plate |
| `Ui/Components/Media/Media.uss` | .ts-media-letterbox, .ts-thumb |
| `Ui/Components/Messages/Messages.uss` | .ts-pill |
| `Ui/Components/Surfaces/Materials.uss` | .ts-mat-balloon, .ts-mat-frame, .ts-mat-tape, .ts-touch-tape |
| `Ui/Components/Surfaces/Surfaces.uss` | .ts-chrome, .ts-glass-face, .ts-glass-vol, .ts-hill, .ts-inked, .ts-mat-frame, .ts-over-content, .ts-surf, .ts-surf-top |
| `Ui/Components/Talk/Talk.uss` | .ts-bubble-thread |
| `Ui/Components/Type/Type.uss` | .ts-read-along |
| `Ui/Packs/Packs.uss` | .ts-downloads-plate |
| `Ui/Path/Path.uss` | .ts-surf |
