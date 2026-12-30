# Known composition findings by domain (for the next rounds)

From `composition.md` (Media prints: 396 known) and `composition_apptab.md` (App tab demo pages: 8 known): 102 rows (page × element), 404 counting each look. 0 new. The proposal for each owner is the job for that domain's round. Also known: Media 3D orbit (`.md-model`) and 360 look-around (`.md-pano`) taps → TsMediaFrame gestures.

## Card domain (46 rows, 180 with looks)

| what and proposal | rows | pages |
|---|---|---|
| Unity Buttons in story/quiz navs; proposal: TsButton, in the Card round | 20 | s01_gallery s02_filters s04_dock s05_dock_low s25_entries |
| the card's handle and header drag/tap; proposal: TsSheet's grabber and head | 12 | s01_gallery s02_filters s04_dock s05_dock_low s22_mini s25_entries |
| the card blocks' own taps (card-tap); proposal: TsListRow / TsPressable per block, in the Card round | 12 | s25_entries |
| the card's picture tracks (a ScrollView of its own); proposal: TsScroll strip, in the Card round | 2 | s25_entries |

## AppShell (18 rows, 72 with looks)

| what and proposal | rows | pages |
|---|---|---|
| the app root's own tap (close what floats); not a control | 18 | s01_gallery s02_filters s04_dock s05_dock_low s06_item s07_video s08_audio s11_then_now s12_animation s13_points s15_full s16_lay s17_lost s20_link s21_guide s22_mini s23_soon s25_entries |

## Media (34 rows, 136 with looks)

| what and proposal | rows | pages |
|---|---|---|
| the point rows are hand-built; proposal: TsListRow (thumb, title, line, expand) | 11 | s06_item s13_points s16_lay s17_lost s20_link s21_guide |
| the picture's point taps; proposal: TsMediaFrame + TsPointMarker own them | 8 | s06_item s12_animation s13_points s15_full s16_lay s17_lost s20_link s21_guide |
| the stage's tap (chrome on/off) is the page's; proposal: TsMediaFrame owns a Tapped event | 12 | s06_item s07_video s08_audio s11_then_now s12_animation s13_points s15_full s16_lay s17_lost s20_link s21_guide s23_soon |
| transcript lines seek on tap; proposal: a kit read-along list (TsReadAlong lines) | 2 | s08_audio |
| the open point's card closes on tap; proposal: TsListRow's open state | 1 | s13_points |

## Guide domain (4 rows, 16 with looks)

| what and proposal | rows | pages |
|---|---|---|
| the head words open the panel; its round | 4 | DemoV11Card DemoV11Chat s21_guide s25_entries |
