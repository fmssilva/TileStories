# U-KIT-CLEAN · row 8 · the contrast lows of U-CL-PROP-MEDIA

What this is: the 4 reading lows named in row 8 (from `TestEvidence/rounds/U-CL-PROP-MEDIA/contrast.md`), judged by eye on crops of the Unity prints, then re-measured.
Sheet: `contrast_lows_sheet.jpg` (crops of `TileStories/TestEvidence/U-CL-PROP-MEDIA/final`, x2; magenta = the word measured, blue = the scroll's foot and its 28 px fade strip).

| Low | Was | What the crop shows | Verdict | Fix |
|---|---|---|---|---|
| s13 link words (PL 3.65, PD 4.06) | 3.65–4.47 | the word box lies under the scroll's foot, behind the item bar: not on screen | artefact (clipped text) | tool |
| s12 third caption (PD 2.64) | 2.64 | under the scroll's foot, behind the item bar; the rows in view read 6.7–11.6 | artefact (clipped text) | tool |
| s20 points title «IN THIS PICTURE · 2» (PL 2.18, PlL 1.13) | 1.13–2.24 | on screen, inside the scroll's 28 px fade strip: TsScroll fades what it cuts; the same eyebrow reads 9.0 in s13 near the top | by design of the fade (TsScroll), not a colour | tool; question below |
| s16 «Yes!» stamp (PlD 1.85) | 1.85 | the stamp is tilted (`--ts-tilt-celebrate`); the tool read its unrotated box, whose corners hold the photo; on its own plate it reads 8.4 PlD, 6.3 PlL | artefact (tilted box) | tool |

No kit colour changes: every word that is on screen and out of the fade reads above its floor.

## The tool change (`tools/surface_contrast.py`)
- `cut_by_scroll`: a text in a TsScroll's foot fade strip (`FADE_STRIP` = 28, `--ts-fade-strip`) or under its foot is not measured; a text inside an element below the foot (the item bar's count, a badge) still is.
- A `ts-celebrate__stamp` word is read at its centre (its box minus 1/5 each side, 1/4 top and bottom).
- Planted proof (`tools/tests/test_fastcheck.py` `SurfaceContrastCutTests`): a pale word in view stays red; a pale word in a bar under the scroll stays red; only the word the scroll cuts drops out.

## Re-measured (all Media prints of U-CL-PROP-MEDIA final, per-word metric)
- The 4 named lows: gone. Everything that dropped out is a text the scroll cuts (s06, s07 «Make it yours», s09, s10, s12, s13, s16, s17, s20) or the stamp.
- Text lows left: s02 filters `hit > TsText` PL 4.18/4.19 (floor 5): not in row 8; for the Media round.

## Question
- s20: the eyebrow «IN THIS PICTURE · 2» sits in the 28 px fade at the scroll's foot when the panel opens at its first height, so the visitor sees a faded heading. Recommendation: keep the fade (it says "more below"), and have Media's panel open so a heading never lands in the strip (Media round, not a kit colour).
