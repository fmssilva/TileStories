# U-CL SWEEP · off / defect list: what is not on the V8 glass, by owner (after the kit fixes)
Source: the census of the 18 real page shots x 4 looks (`TestEvidence/U-CL/sweep/after/*.tsv`), the sheets `at1/u_cl/sweep_<page>_after.jpg`, the per-box lists `off_list_before.md` / `off_list_after.md` (generated). Census counts over all shots: before kit-v8 406 · flat 193 · off 184; after kit-v8 432 · flat 217 · off 176 (after also counts the real media gallery, 56 picture tiles, which before printed the world by mistake).

## Fixed here at the kit owner (AT-243, re-printed in the after sheets)
| # | piece | owner | before | after |
|---|---|---|---|---|
| F1 | Command rows' two floors (`ts-commands__floor--item/--all`, media item, On tap Full) | `Page.uss` (kit) | own kinds `commands-item`/`commands-all`, no tokens: no V8 | `--vol: "glass"`: V8 volume + glints, 4 looks (q5) |
| F2 | Navigation bar body, Playful glass bar off the world (media item) | `Nav.uss` (kit) | hand line only, no glints | `glass` volume + glints |
| F3 | Navigation bar body, solid bar (the card's bar) | `Nav.uss` (kit) | no volume in any look | `solid` volume + glints, 4 looks |
| F4 | Navigation bar chosen disc (hi-face), Playful | `Nav.uss` (kit) | hand line, no glints | `control` volume + glints (AT-234) |
| F5 | **«See it as» eyebrow over the wall** (DemoGuide; dark looks worst in the V9 mockup) | `Type.uss` `.ts-type--on-picture` (the eyebrow type role on a picture) | white ink + AT-190 halo: **1.16-1.32 : 1** on the worst pixel round the ink | on the picture tag's plate (`--ts-chrome-glass-hero`): **7.0-10.3 : 1**, 4 looks (`at1/u_cl/see_it_as_before|after.jpg`) |

## Kit owner, not fixed: no V8 look decided for the kind (question to the Architect)
| piece | where | owner | why not fixed |
|---|---|---|---|
| Navigation bar with a raised chosen disc (bump): body off, `ts-navbar__disc` has no TsVolume | card bar with an item chosen (media gallery) | `TsNavBar.cs` + `NavBarShapeRule` | the bump shape is painted by the shape rule, TsVolume is a rounded rect: needs code + a mockup check |
| Segmented control (track kind, 2 theme rows) and its chosen thumb | Entry consent/choose/hello, DemoSettings | `Controls.uss`, theme `track`/`chosen` | the kind has rows in 2 looks only; V8 has no segmented print |
| Switch / slider knob and track (knob kind; unity toggle input, tracker, fill) | DemoSettings | `Controls.uss` | V8 has no control-track print |
| Card kind surfaces (`ts-surface--card`): Choose / Hello option cards (Premium), Downloads plate | Entry choose/hello, Settings > Downloads | `Surfaces.uss`, `TsSurface` card kind | no V8 card kind; Playful already has hand + glints |
| Field button box (`ts-field--button --content`) | media gallery filter | `Fields.uss` | content field: no volume kind |
| Sub-row periods (well, 2 rows) and its track line | DemoSettings time row | `Nav.uss` (SubRowView: paused C8) | paused C8 work, not touched |
| `ts-topbar__line` (Playful dark, 390x8) | media item, Explore | `Page.uss` | a rule, not a surface: by design |

## Next rounds (owners named, not this round)
| piece | where | owner |
|---|---|---|
| Avatar disc + badge (`ts-avbtn__*`), no volume | Guide panel, card, media | V9 (Guide AI panel, AT-242) |
| CTA head discs, `topbar-glow` kind (no glints) | card head, media item, DemoSettings | V9 (CTA = V8 control rim in gold) |
| Card sheet ground `poi-card`, `poi-card-stack`, page slot | card half/full, guide panel, media gallery | A6 (PoiCard.uss) |
| Card hero frame `card-hero__frame` | card | A10 (Media.uss) |
| About facts cells `card-facts__cell` | card full | A9 (About.uss) |
| «Through time» entry `ts-time-entry` (own pill) | every world page | A13 (TimeControl.uss) |
| AR status head badge `ar-panel__head-badge` | AR status | A2 (ArStatus.uss) |
| Explore page ground and body | world_explore | A2 (AppScreens.uss / Explore.uss) |
| Entry: choose preview `chs-pv`, camera body `entry-page__body`, `cam-view`, hills, page dots on `ts-topbar__lead` | Entry pages | A1 (Choose/Camera/Entry.uss) |
| Gallery scaffolding `cg-col` (the App-tab demo page ground) | DemoSettings, Downloads | dev gallery: by design |

## By design (counted, not glass)
Pictures (card hero picture, media tiles, item-bar thumbs), notices and toasts (PR-27; the toast's glass in `Surfaces.uss:84` contradicts PR-27: reported only), loaders (tiles, skeleton), the Guide Live lights, in-field and plain discs whose volume the kit hides on purpose (AT-216/217), type, icons, marks.
