# Design pass: Media pages vs their mockups (21 Dec)

Prints: `TileStories/TestEvidence/U-CL-PROP-MEDIA/final/` (PL .70, PD .88, PlL .60, PlD .88). Mockups: `proj_guides/domains/media/screens/`. Sheet of the pages that changed: `design_pass_sheet.jpg`.

Fixed = fixed at its App-tab owner (kit), or in the print set-up when only the print was wrong.

| page | detail vs mockup | where | state |
|---|---|---|---|
| all item pages (§6–§13) | row 1 of the commands (this item's controls) is a sunk well; for one control (photo: the eye) the floor was bare, so the sunk bar «disappeared» | `TsCommandRows` (Grouped rule) | **fixed**: the sunk well is the rule for 1+ controls; one control sits in a well sized to it (`ts-commands__floor--lone`) |
| §13 points | after a point tap the panel went blank (the whole points block faded to 0) | `TsScroll.Fade` (a tall child was judged by its top edge) | **fixed**: each child fades by its most visible point; point card shows as in the mockup |
| §6, §7 | video caption over the picture was white on the light photo plate (1.1:1) | `TsBadge` caption | **fixed**: page ink on the photo plate |
| all item pages, Playful | the item bar painted no face (only its line): «1 of 4» white on the wall (1.9:1) | `Surfaces.uss` Playful bar | **fixed**: the bar wears the one glass |
| §16 lay on the wall | «In place» chip sat on the command discs | print set-up (celebration played on the whole plate) + chip centring (`Components.uss`) | **fixed**: plays on the stage; chip centred at its foot |
| §21 Guide | the Guide's mini was pushed below the screen | print set-up | **fixed**: the mini floats at the foot, as in the mockup |
| §6, §7, §11, §13 | the panel's bold heading (e.g. «The royal procession crosses the square», «From the square to the castle») is missing; only the type/date line and body show. §8 audio and §10 360 have it | `MediaItemPage` (heading shown for 360 only); content line per kind | **open, question**: show the caption headline (photo/then-now) and the chapter title (video) as the panel heading? Recommend yes: it is the mockups' hierarchy (eyebrow › title › body) |
| item pages | labels under the command discs («Compose», «On the wall», «Full») | developer decision (buttons default without labels) | kept |
| §1, §2, §3 PL/PlL | the chosen segment («Grid») reads weakly in the light looks: a slightly lighter pill vs the mockup's white raised pill | `TsSegmented` chosen pick (level 3) | **open**: propose the chosen segment as raised n2 + relief in light looks (an option sheet on the App tab demo page) |
| §1 gallery | mockup has an «Animate» tab and the audio row at the foot | data / nav set | kept (data) |
| §23 soon | mockup keeps the item bar («3 of 12») under the empty state; final has none | `MediaItemPage.DrawSoon` (list empty in the fixture) | **open**: check with a list of 12 |
| §25 entries | the card in light looks is near-opaque cream (old `--ts-glass-sheet`) | Card domain (`poi-card__stack`) | listed for the Card round |
| §18 Animate | page not built | backlog | not built |
