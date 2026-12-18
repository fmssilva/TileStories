# U-CL KIT-AUDIT · Architect checklist (plan gate)
Verdict: **accepted, GO** with the additions K1–K5. Images opened: `v12_final_bars`, `v12_final_cards`, `v12_final_item`, `v12_final_media` (plus all 61 kit prints viewed earlier today for the kit doc).

## Checked against AT-261
| AT-261 asks | Plan | OK |
|---|---|---|
| style tokens = final mockups (transparency, volume, glow, relief, shadow, edges, hand lines, glints) | B parity table, 2 211 rows, 11 real families ≠ → C1; `parity_after.tsv` must be 0 «≠» | ✓ |
| one component per role; big ones built from base ones | A.2 + C2 (TsNavBar, TsTopBar, TsItemBar, TsCommandRows, TsChoice, recorder, SubRow, ShowFrame, Dots) + composition test red→green | ✓ |
| old variants and pre-V12 demo pages gone | A.2 unused list, A.3 11 pages + 9 study files | ✓ (K1) |
| one demo page per screen = final mockup | A.3 + C4 + sheets ×4 viewed | ✓ |
| structure/function kept, sizes not targets (AT-260) | «same API, client compiles», size rows out | ✓ |
| no FULL | D5 | ✓ |

Mockup checks I made myself: card bar Guide = Azu face, home bar Guide = ✦ on the CTA disc (`v12_final_bars`); «Guide me» card = Azu (`v12_final_cards`); era keys raised with a control rim, no rule line under them (`v12_final_media`); command row 1 in the deep well, discs raised (`v12_final_item`). All match the plan's targets.

## Additions (do them)
- **K1 · Don't delete what a final mockup shows.** A variant or type with 0 clients but drawn on a final mockup screen stays (its demo page uses it; PROPAGATE adopts it), like Q2. Re-check before deleting at least: TsMediaFrame `Progress` (item video line) and `Bleed`, TsNotice close mark (fold into the default, as the plan says), FullBalloon `TapeBeside`, the period-key ^ mark. List each kept-for-mockup item in the report.
- **K2 · Client-visible changes named.** Each token/variant change that changes a client page's look (Playful dark sky accent + deeper navy, Playful light bars .845, `soft`→`text` ink, `Selected/Open`→`Strong`) is listed in the report with the client pages it touches, so PROPAGATE knows.
- **K3 · Propagator's baseline reds.** S0 baseline already had 5 reds: MediaGallery/MediaTimeline prints yd «nav-bar-item-3 width 0» and V8Sweep Media «gallery page null». TsNavBar is rebuilt here: run those 3 Media fixtures at the end by name and report if they are fixed, same or worse (no worse allowed).
- **K4 · Retired-name guard** must also cover client USS/C# (not only kit USS), with the planted red.
- **K5 · Questions:** Q1–Q8 recommendations accepted.

## Answers
Q1 fold `soft` into `text` · Q2 keep both, PROPAGATE adopts · Q3 fold Globals into Kit · Q4 V12 nested drop · Q5 one key part, V12D · Q6 10,16,50 · Q7 not built, named · Q8 mock 2 / 1.5 px.
