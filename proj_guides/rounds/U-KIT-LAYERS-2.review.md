# U-KIT-LAYERS-2 review (fresh reviewer, 30 Dec) — verdict: cannot close

Prints: `TestEvidence/rounds/U-KIT-LAYERS-2/walk/`; base = `TestEvidence/rounds/U-KIT-LAYERS/walk/`. PL/PD/YL/YD = Premium/Playful light/dark.

## Acceptance rows
| Row | Result |
|---|---|
| Hello YD: EN/PT track + dots on a face | fails (R3) |
| demo_media PD picture-link pill not black | unproven: print cut halfway, pill not in it |
| Recorder | fails (R4) |
| demo_sheet GrabZone head, Stops rows, chevrons | unproven: print cut before the rows |
| YD nav disc never touches labels | holds |
| Card gallery = app, dock_head pair | test only (EachPart_ResolvesTheSameStyle); no print |
| demo_choose = the app's page | fails (R6) |
| Chosen in a well = option 3 | holds |
| Sunk-bar buttons flush | fails YL/YD (R4) |
| Chrome over content = c | unproven: no prints over content and over camera |
| Carried walk items | fail (R9) |

## Findings (all blockers unless marked)
- **R1** `demo_states` "In place: On tap's row", 4 looks: row gone; face and Guide/About/Media/Save keys clipped below the picture, half gold ring at the bottom edge; text bare on tiles. Row built by hand = second version of the OnTapView path (`ComponentGalleryPages.cs:798-812`).
- **R2** `demo_media` card strip = 12 slivers with chips cut; wow row = empty gap headed by raw key `MD_KIND_ · 0` (`ComponentGalleryPages.cs:619-669`). Base: 3 tiles + wide tile with corner disc.
- **R3** Hello: step dots and "PT" unreadable (demo_hello YD/YL; app_entry_hello YL/YD "3 of 4"); capsule has outline, no face.
- **R4** `demo_recorder`: faded half-cut avatar inside the face (Tap, Paused, Playing); PD ghost chips top left; YL/YD Hold: sunk bar outline runs through the mic button.
- **R5** `demo_demosub1` lost its page ground (black, all looks): "system"/"Tour" invisible in PL/YL; glass buttons flat grey.
- **R6** `demo_choose` ≠ app page: demo "Make the visit yours" with every question, no preview; app "Make it yours" with preview (look, mode, text size). `ComponentGalleryPages.cs:1098` calls `MakeChoose("")`.
- **R7** `demo_talk` PL/PD: guide bubbles have no face; PD lone dark tail triangle under "Tap a tile".
- **R8** Missing proof: long pages cut (`demo_media`, `demo_sheet`); no md-03 before/after sheet; no chrome-over-content sheet (over content + over camera); no PlayMode final selection XML.
- **R9** Carried: `demo_pagebars` pinned bar cuts rows with a hard edge; `demo_demotopbarspage` scrolled row peeks under the title; `app_entry_hello` PD inactive dots dark on dark; `demo_demov12ontap` no crown and no Media key unlike `app_world_ontap`.
- **R10 (later, also in base)** Premium media frames: solid black corners outside the arch (`app_media_item`, `demo_demov12media1`, `demo_media`) vs rounded picture in `proj_guides/domains/media/arquivo/screens/md-12-item-photo.jpg` → same as Architect's defect (1); fix in this round at its owner.

Architect's own walk defects (sent earlier): A1 Premium media item black wedges (= R10); A2 Premium card hero eyebrow near-invisible; A3 Premium hero title wraps to two huge lines (FitWords).
