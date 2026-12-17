# App tab · kit index (the built state, U-CL SWEEP, 17 Dec)
The one list of the App tab's final kit parts. **Every page uses these, never a copy**: a missing element is added here first (CLAUDE.md rule 8), a look defect is fixed at its part, token or kind. The target-kit plan stays U-CL master §1; this index is what is built.

- **Glass:** every surface wears the decided V8 glass (AT-240, accepted in Unity AT-241) through `TsSurface.Wear` -> `TsVolume` (kind from USS `--vol`, `--ts-<kind>-volume`/`-drop` per look) -> one `TsGlint` (`--ts-glint-*`). Reference: `design_examples` V8 print + `at1/u_cl/v8_unity_*.jpg`; demo page **DemoV8**.
- **Prints:** each demo page in the 4 looks (Premium light, Premium dark, Playful light, Playful dark), from `V8SweepGalleryPrintsTests.Prints_KitPages_ForTheIndex` -> `TestEvidence/U-CL/sweep/kit/`, strips by `plans/U-CL-SWEEP/kit_index.py prints` -> `_4.2_TileStories_Lab/design_review/at1/u_cl/kit/<Page>.jpg`.
- **Columns:** part · file (under `TileStories/Assets/Framework/Services/Runtime/`) · what (its header) · the App-tab gallery pages that build it (first 4; "inside" = drawn by another part) · decision IDs that name it (newest 8, `design_review/decisions/*.md`).
- **No demo page** (flagged): shown only on real pages, a gallery page is owed: FullBalloonView, EdgeIndicatorView, TsAnimatedIcon, TsOpenRow, TsMini, TsDemoArc, TsShowFrame.
- Regenerate the rows with `python plans/U-CL-SWEEP/kit_index.py` (in `_6.15_Foundation_Review`) and check them by hand.

## Balloon

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| FullBalloonView | `Ui/Components/Balloon/FullBalloonView.cs` | The App tab's Full balloon: a balloon, its line and the tape tied round it, laid out in its parent's px | inside On tap, Playful (OnTapView) · **no demo page** | OT-107, OT-116 |

## Buttons

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsAvatarButton | `Ui/Components/Buttons/TsAvatarButton.cs` | The Avatar button: the guide's face in a disc, its ring, its badge and the CTA gold light, in three sizes | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [PageBars](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/PageBars.jpg), [States](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/States.jpg) | AT-163, AT-200, DC-64, DC-108, DC-119, DC-250, DC-268 |
| TsButton | `Ui/Components/Buttons/TsButton.cs` | The Button: main, tonal, glass, outline (hairline or bold), text, soft, positive or CTA | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [Globals](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Globals.jpg) | AT-44, AT-46, AT-85, AT-109, AT-168, AT-169, MD-541 |
| TsButtonStack | `Ui/Components/Buttons/TsButtonStack.cs` | A button pair or stack: equal widths side by side, stacked when words overflow | [TplForm](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/TplForm.jpg) | AT-158 |
| TsIconButton | `Ui/Components/Buttons/TsIconButton.cs` | The Icon button: a glass, solid or main disc in a 48 pt target; the on-the-wall glyph lights it (CTA) by default (AT-124) | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [Controls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Controls.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg) | DC-364, MD-155, MD-169, MD-187, MD-251, MD-607, MD-628, OT-125 |
| TsPressable | `Ui/Components/Buttons/TsPressable.cs` | The kit's one tap base: the still states, the press, the lit and strong states | [Globals](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Globals.jpg) · inside every button, disc, chip and row (their tap base) | AT-168, AT-191 |
| TsStatusDot | `Ui/Components/Buttons/TsStatusDot.cs` | The kit's one round mark: a status on a disc's corner, the wall's gold dot, a family's dot, a notice's dot | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoSubRow](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg), [DemoTimeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoTimeline.jpg) | AT-165, AT-168, AT-174, AT-217 |

## Chips

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsChip | `Ui/Components/Chips/TsChip.cs` | The Chip: a filter or a suggestion, with an icon, dot or value | [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [Globals](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Globals.jpg), [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg) | AT-46, AT-58, AT-165, AT-168, AT-169, AT-191, DC-331, OT-125 |
| TsChipRow | `Ui/Components/Chips/TsChipRow.cs` | The Chip row: one scrolling line fading at its far edge, or wrapped | [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg) | DC-331, MD-170 |

## Controls

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsSegmented | `Ui/Components/Controls/TsSegmented.cs` | The Segmented control: two to five exclusive segments, the chosen one marked | [Controls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Controls.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [DemoTimeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoTimeline.jpg) | AT-46, AT-58, AT-132, AT-169, MD-264, MD-381, MD-608, MD-630 |
| TsSlider | `Ui/Components/Controls/TsSlider.cs` | The Slider: Unity's Slider on the theme's tokens, its words and value above, marks below | [Controls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Controls.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [Sheet](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Sheet.jpg) | AT-132 |
| TsSwitch | `Ui/Components/Controls/TsSwitch.cs` | The Switch: Unity's Toggle drawn as a track and a knob | [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [TplForm](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/TplForm.jpg) | AT-132 |

## Edge

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| EdgeIndicatorView | `Ui/Components/Edge/EdgeIndicatorView.cs` | The screen's edge a line leaves by (EdgeIndicatorView; the Wall's EdgeGuideRule) | inside the wall panel, the chosen-place guide · **no demo page** | DC-178, DC-272, MD-180 |

## Fields

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsField | `Ui/Components/Fields/TsField.cs` | The Text field, search box and Field button: the kit's box, tools, clear X, message | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoSubRow](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg) | AT-100, AT-114, MD-168, MD-184, MD-381, MD-608, NB-59 |

## Icons

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsAnimatedIcon | `Ui/Components/Icons/TsAnimatedIcon.cs` | An animated UI icon: its frames played once on show, resting on the still glyph | inside the media gallery look (GalleryMediaLook) · **no demo page** | MD-137, MD-381, MD-608 |
| TsIcon | `Ui/Components/Icons/TsIcon.cs` | One UI line icon, drawn with Painter2D at the look's icon stroke (times the look's --ts-icon-stroke-scale: Playful dark 0.8, AT-122) | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [MediaControls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/MediaControls.jpg), [Overlays](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Overlays.jpg) | AT-121, AT-122, AT-143, AT-177, AT-179, AT-180, AT-185, AT-200 |

## Lists

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsDivider | `Ui/Components/Lists/TsDivider.cs` | The Divider: the kit's one line between things, across or down | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) · inside TsList, TsField, TsMini (the line between) | AT-168 |
| TsList | `Ui/Components/Lists/TsList.cs` | A list: rows with dividers between them (full or none), on the card's frame in Playful | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | AT-116, MD-541 |
| TsListRow | `Ui/Components/Lists/TsListRow.cs` | A list row: a leading icon, words, a line and a trailing part | [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [Overlays](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Overlays.jpg) | AT-168, AT-172, MD-154, MD-381, MD-541, MD-589, MD-608, NB-92 |
| TsOpenRow | `Ui/Components/Lists/TsOpenRow.cs` | The Open Row: a preview's last line that opens a page | inside the card composed block (ComposedBlockView) · **no demo page** | AT-48, AT-168 |
| TsStamp | `Ui/Components/Lists/TsStamp.cs` | The Stamp: one place of the visitor's collection, collected or still an empty slot | [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg) | AT-181 |
| TsTile | `Ui/Components/Lists/TsTile.cs` | The Tile: a compact card (thumb, name, line), tapped as one | [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg) | AT-116, AT-172 |

## Media

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsCompare | `Ui/Components/Media/TsCompare.cs` | The compare frame: then over now, cut at a handle or faded | [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-171 |
| TsMaskedImage | `Ui/Components/Media/TsMaskedImage.cs` | A picture clipped to the look's content motif by the TsMaskedImage UI Shader Graph | [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | - |
| TsMediaFrame | `Ui/Components/Media/TsMediaFrame.cs` | The Media frame: every block picture's frame, its tag, its one control and its caption | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg) | AT-56, AT-172, DC-224, MD-311, MD-530, MD-570, MD-673 |
| TsMediaGrid | `Ui/Components/Media/TsMediaGrid.cs` | The media grid (U-CL C7): rows of TsMediaTile, a tall or big tile's column of two beside it, holes that keep a short row's widths | [Timeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Timeline.jpg) · inside the media gallery page (MediaGalleryPage) | AT-220 |
| TsMediaTile | `Ui/Components/Media/TsMediaTile.cs` | The media tile: one picture tile for every media grid, card and strip | [DemoTimeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoTimeline.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg), [Timeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Timeline.jpg) | AT-170, AT-220 |
| TsPictureLink | `Ui/Components/Media/TsPictureLink.cs` | The Picture link: a link to a media item inside words, its picture in front | [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | MD-205, MD-381, MD-582, MD-608 |

## Messages

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsBadge | `Ui/Components/Messages/TsBadge.cs` | The Badge: a state in small words, a count dot, a picture's tag, or a caption on its ink plate | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg), [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg) | AT-147, AT-166, AT-169, AT-200 |
| TsCountdownPill | `Ui/Components/Messages/TsCountdownPill.cs` | The Countdown pill: an emptying ring, "Closes in N" and Keep open (MD-241) | [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg), [MediaControls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/MediaControls.jpg) | AT-166, MD-241, MD-381, MD-608 |
| TsDots | `Ui/Components/Messages/TsDots.cs` | Progress as dots (the Lab's components/messages.js "progress", form dots), the kit's one dots part (U-CL K5): Steps = one short bar per step, the curr | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg) | AT-164 |
| TsNotice | `Ui/Components/Messages/TsNotice.cs` | A system notice or toast: the app speaking about itself | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg), [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg) | AT-161, AT-165, MD-408 |
| TsProgress | `Ui/Components/Messages/TsProgress.cs` | Progress as a bar, segments, a ring or a media time bar, with its count in words or its two clocks | [Lists](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Lists.jpg), [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg) | AT-163, AT-183 |
| TsRecon | `Ui/Components/Messages/TsRecon.cs` | The Reconstruction label: a tag with an icon, its word and an optional AI mark, on a picture | [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-166 |

## Mini

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsMini | `Ui/Components/Mini/TsMini.cs` | The Mini: the card's small sheet at the screen's foot, the guide's controls with it | inside the card (CardOwners; card gallery harness) · **no demo page** | AT-47, AT-60, AT-172, DC-278, MD-287, MD-532, MD-589 |
| TsTransport | `Ui/Components/Mini/TsTransport.cs` | The transport: one owner of the play, pause, seek and stop keys | [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-173 |

## Nav

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| SubRowView | `Ui/Components/Nav/SubRowView.cs` | The Sub-row: the second row a client's open button shows (OT-44/49), its kinds (AddKind) at the compact size (OT-57/64) | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [DemoSubRow](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | MD-381, MD-608, OT-54, OT-104, OT-105, OT-113, OT-117, OT-123 |
| TsNavBar | `Ui/Components/Nav/TsNavBar.cs` | The Navigation bar: one painted bar of items, neutral until one is chosen (a raised disc, a pill or an underline), with at most one item lit apart (Hi | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg) | NB-18, NB-19, NB-20, NB-55, NB-56, NB-58, NB-59, NB-101 |
| TsPointer | `Ui/Components/Nav/TsPointer.cs` | The Pointer: a place's tag at the screen's edge (chip, dot or arrow), tinted by its kind | [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg), [Nav](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Nav.jpg) | AT-166, AT-200 |

## Page

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsChevron | `Ui/Components/Page/TsChevron.cs` | The Chevron: Primary opens a panel or page, Secondary a row, Alert points the way | [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg), [DemoSettings](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg), [PageMarks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/PageMarks.jpg), [TplList](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/TplList.jpg) | AT-45, AT-75, AT-86, AT-128, AT-168, AT-200, AT-225, MD-608 |
| TsCommandRows | `Ui/Components/Page/TsCommandRows.cs` | The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's, a rule, row 2 the ones every item has | [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg) | AT-226 |
| TsEmptyState | `Ui/Components/Page/TsEmptyState.cs` | States > Empty: a target not there yet; its pill, title, line and ways on | [PageMarks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/PageMarks.jpg) | - |
| TsIllustration | `Ui/Components/Page/TsIllustration.cs` | The kit's pictures: the empty state's azulejo grid, an audio's effect disc and rings, the camera-off disc | [Camera](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Camera.jpg) · inside TsEmptyState, the camera page, the card audio | AT-175, AT-184 |
| TsItemBar | `Ui/Components/Page/TsItemBar.cs` | The Item bar: the Guide, the list's thumbs, the open one ringed, "n of N" | [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg), [PageBars](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/PageBars.jpg) | MD-247, MD-398, MD-570 |
| TsPointMarker | `Ui/Components/Page/TsPointMarker.cs` | The Point marker: a numbered disc, a link badge, a ring when chosen | [DemoItem](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg), [PageMarks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/PageMarks.jpg) | AT-84, MD-616, MD-619 |
| TsScreen | `Ui/Components/Page/TsScreen.cs` | The page frame: one full screen of one form, its ground, backdrop and safe area | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoSubRow](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg) | AT-155, AT-160, AT-202 |
| TsScroll | `Ui/Components/Page/TsScroll.cs` | The page scroller: vertical (or a sideways strip), no bars, its content at least the page's height; it fades what it cuts | [Start](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Start.jpg) · inside every page body (TsScreen), the media gallery | AT-155, AT-157 |
| TsTopBar | `Ui/Components/Page/TsTopBar.cs` | The Top bar (AT-65/136/204/214): one 48 pt row -- the lead (close or a client's part), the title over the path or a subtitle, up to 3 trail parts, the | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) | AT-136, AT-140, AT-143, AT-144, AT-145, AT-214, MD-170, MD-482 |

## Show

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsDemoArc | `Ui/Components/Show/TsDemoArc.cs` | The demo ring's dashed arc: the turn path drawn over a 3D tile | inside the media tile motion (MediaTileMotion) · **no demo page** | AT-170 |
| TsDemoHand | `Ui/Components/Show/TsDemoHand.cs` | The App tab's «Demo hand» (1.2.4, DC-218): one layer over the whole screen that paints the guide's hand (the guidance finger, 30 x 39, white with a da | [Marks](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg) | AT-182, DC-218, DC-270, MD-123, MD-125, MD-156, MD-177, MD-240 |
| TsDemoRing | `Ui/Components/Show/TsDemoRing.cs` | The Demo hand's drag form (MD-156): a 40 pt glass ring; path DemoHandRule.Drag, looks Show.uss | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-125, MD-685 |
| TsShowFrame | `Ui/Components/Show/TsShowFrame.cs` | The App tab's «Show frame» (1.2.4; DC-173, DC-174, DC-196, DC-210): four L camera corners round what is shown, 3 pt in the CTA gold (--ts-wall-mark) o | inside the card show mark, the chosen-place guide (real pages only) · **no demo page** | MD-126, MD-160, MD-180, MD-206, MD-406, MD-537, MD-667, MD-671 |

## Surfaces

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsBackdrop | `Ui/Components/Surfaces/TsBackdrop.cs` | The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills | [TplFull](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/TplFull.jpg) | AT-155, AT-156 |
| TsDialog | `Ui/Components/Surfaces/TsDialog.cs` | The Dialog: a question over a scrim, its words and one or two buttons | [Overlays](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Overlays.jpg) | SE-03 |
| TsFade | `Ui/Components/Surfaces/TsFade.cs` | The fade part: a drawn one-colour gradient over its parent, stops from a token | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoSubRow](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg), [DemoTimeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoTimeline.jpg) | AT-156, AT-194 |
| TsGlint | `Ui/Components/Surfaces/TsGlint.cs` | The glass glints child (AT-236/238): GlintRule's lines, streaks, stars and shine strokes for its host's volume kind, in front of Playful's hand line a | [DemoV8](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV8.jpg) · inside every TsVolume (the V8 glints, --ts-glint-*) | - |
| TsGrabber | `Ui/Components/Surfaces/TsGrabber.cs` | The Grabber: the short bar a sheet or a panel is pulled and tapped by | [Sheet](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Sheet.jpg) · inside TsSheet, TsMini, the media item panel | AT-153 |
| TsHalo | `Ui/Components/Surfaces/TsHalo.cs` | The CTA light round a lit part's shape, painted only outside it (even-odd bands): Premium ring + halo, Playful rim + two glows + sparks (AT-25/43, the | [Globals](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Globals.jpg) · inside every lit (CTA) part: TsButton, TsIconButton, TsAvatarButton, TsPanel | AT-221, AT-223, AT-229, DC-111, DC-259, OT-112, WP-102, WP-104 |
| TsHills | `Ui/Components/Surfaces/TsHills.cs` | Two hand-drawn hills (accent behind, ground in front), shown where --ts-hills is above 0 | [Start](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Start.jpg) · inside the Playful backdrop (Start, Hello) | - |
| TsMaterial | `Ui/Components/Surfaces/TsMaterial.cs` | Dresses a non-panel element in one of the theme's wear materials (balloon, frame: the paper card pinned with tape) | [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-151 |
| TsPanel | `Ui/Components/Surfaces/TsPanel.cs` | The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) | AT-108, AT-123, AT-150, AT-154, AT-232, MD-151, MD-688, MD-696 |
| TsPanelBar | `Ui/Components/Surfaces/TsPanelBar.cs` | The Panel bar (1.2.4, MD-482): a page's top or bottom bar surface under the row a client hands it (the Top bar, a search field, a base bar): Gradient  | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) | AT-52, AT-68, AT-70, AT-144, AT-168, MD-608 |
| TsRoughFrame | `Ui/Components/Surfaces/TsRoughFrame.cs` | Playful's hand-drawn part: HandShapeRule's drawing of the --hand* spec its USS sets (the Lab's frames.js contract), painted past its box | [DemoV8](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV8.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) · inside every Playful surface and button (the hand line) | AT-112, AT-130, AT-132, AT-137, AT-195, AT-210, AT-229, ST-35 |
| TsSheet | `Ui/Components/Surfaces/TsSheet.cs` | The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg), [Overlays](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Overlays.jpg), [Sheet](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Sheet.jpg) | MD-264, MD-266, MD-267, MD-311, MD-398, MD-570, MD-599, ST-88 |
| TsSurface | `Ui/Components/Surfaces/TsSurface.cs` | TsSurface: the App tab's one surface kind set (glass, solid, ink, raised, stage, plate, card), worn by panels and cards; Size is the radius; Wear adds | [DemoV8](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV8.jpg), [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoWorld](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoWorld.jpg) · inside every panel, sheet, card and chip (Wear: the kind, its TsVolume) | AT-150, AT-224 |
| TsVeil | `Ui/Components/Surfaces/TsVeil.cs` | The Veil: the mode's glass over what lies under a piece, filling its parent | [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [Media](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Media.jpg) | AT-103, AT-152 |
| TsVolume | `Ui/Components/Surfaces/TsVolume.cs` | Premium's volume child: VolumeRule's layers of the theme's --ts-<kind>-volume and --ts-<kind>-drop shadows, painted past its parent's box; on attach i | [DemoV8](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV8.jpg), [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg), [DemoWorld](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoWorld.jpg) · inside every worn surface and button (the V8 volume; one TsGlint) | AT-135, AT-194, AT-230, AT-232, AT-233, AT-234, MD-148, MD-185 |

## Light

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsLight | `Ui/Components/Surfaces/Light/TsLight.cs` | The App tab's moving light (DC-160; born as the card's light, _3.3 P4.4c2, R11, R8 S4): the ONE owner of the UI Shader Graph materials that paint it - | [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) · inside the Guide panel Live state (LiveStateRule) and the card light | AT-154, AT-195, AT-200, AT-228, AT-231, DC-160 |

## Talk

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsBubble | `Ui/Components/Talk/TsBubble.cs` | The Bubble: the guide's signed tip, a tail on any side, its actions | [Talk](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Talk.jpg) | AT-154, AT-172, AT-181, DC-135, DC-220 |
| TsChoice | `Ui/Components/Talk/TsChoice.cs` | The Choice: a list or grid of options, the picked one marked | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | - |
| TsVoiceRecorder | `Ui/Components/Talk/TsVoiceRecorder.cs` | The Voice recorder: the veil over its panel, the tap plate, the hold pill, its gestures | [Recorder](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Recorder.jpg) | - |
| TsVoiceWave | `Ui/Components/Talk/TsVoiceWave.cs` | The voice wave: rounded bars, a voice's pattern while it speaks or a take's levels | [Recorder](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Recorder.jpg) · inside TsVoiceRecorder, the card audio (AudioPiece), the guide strip | AT-187 |

## Timeline

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsPeriodHead | `Ui/Components/Timeline/TsPeriodHead.cs` | The period section header (AT-209, M19, U-CL C7): a period's date key, its name and count over its tiles, a tap picks it | [Timeline](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Timeline.jpg) · inside TsTimeline (gallery by periods) | AT-220, AT-226 |
| TsTimeline | `Ui/Components/Timeline/TsTimeline.cs` | The Timeline (MD-06, 21, 600; AT-209): one element, three looks: Media's lanes (md-11), the gallery grid by periods (U-CL C7), the Stories block's dat | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [DemoCommands](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoCommands.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) | AT-162, AT-166, AT-174, AT-220, MD-600, MD-693 |

## Type

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsMark | `Ui/Components/Type/TsMark.cs` | The screen's one marked line over its style's Highlight (Playful: a brush stroke) | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | - |
| TsReadAlong | `Ui/Components/Type/TsReadAlong.cs` | The App tab's read-along (1.2.4 Read-along; DC-175, DC-176, LY2-07): lights the words being said in any text, the one look for captions, panels, bubbl | [HelloRead](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/HelloRead.jpg), [Read](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Read.jpg) | DC-176, DC-234, DC-263, MD-193 |
| TsSkeleton | `Ui/Components/Type/TsSkeleton.cs` | The skeleton loader: rows of a picture and two lines, breathing | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | - |
| TsSpinner | `Ui/Components/Type/TsSpinner.cs` | The spinner loader: a round track whose accent quarter turns | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | - |
| TsText | `Ui/Components/Type/TsText.cs` | A line of words in one type role, on its size token | [Avatar](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Avatar.jpg), [Controls](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Controls.jpg), [DemoGallery](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGallery.jpg), [DemoGuide](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoGuide.jpg) | AT-81, AT-118, AT-146, AT-161 |
| TsTiles | `Ui/Components/Type/TsTiles.cs` | The tiles loader: five azulejo tiles moving in turn (Premium breathes, Playful hops) | [Kit](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Kit.jpg) | - |

## Comet

| part | file | what | demo page (V8 print, 4 looks) | decision IDs |
|---|---|---|---|---|
| TsComet | `Ui/Effects/Comet/TsComet.cs` | The App tab effect «Comet» as a trail: a sharp gold head and a tail that fades along a path's last points | [Effects](../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Effects.jpg) · inside the guide world (AzuWorldView); the Effects page draws CometRule | AT-130, AT-195, DC-217 |
