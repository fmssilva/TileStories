# U-KIT-SCAN · app-tab · audit: motion, sound, haptics, page state, and which domains still build their own UI
Size: M
Stage: build (read-only audit: the output is a report, no code)
Base: c01026e
Paths: TestEvidence/rounds/U-KIT-SCAN/*
Model: Opus, medium

Goal: one report that says, for every kit part and every app screen, what it already brings (motion, sound, haptic, state on return, kit use) and the list of fixes, ordered, each with its owner — so the next kit round is a plan, not a search.
Replaces: nothing (audit)
Out: READ ONLY. No edit outside the evidence folder; no Unity (another round owns it).
Look: n/a

## Pack
- Developer (21 Dec): «o levantamento do kit inclui efeitos, sons, vibrações/haptic? selecionar, abrir painel, scroll, carrossel/grelha a aparecer… o zoom a partir do botão e de volta já é inerente ao esqueleto ou fácil de configurar?» + «screen total à App tab… há mais algum subdomínio que estamos a esquecer? world component?»
- Known: engine `Services/Runtime/Ui/Motion/UiMotion.cs` + `Services/Runtime/Rules/Motion/MotionRule.cs` (16 kinds, Reduce Motion, Calm); `Services/Runtime/Ui/Cues/UiCueService.cs` (6 cues + IHaptics); `TsPressable` plays the press cue; few parts carry motion (TsSheet, TsNavBar, TsOpenRow…); no «open from the button and back» part; Media has its own `MediaTileMotion` (a domain copy?).
- Page state: `RouterRule` (AppShell) + port `ScreenRouter`/`IScreenRouter` (Services) + NB-60..84; `PageView` (kit page skeleton) only wires the path bar; each owner calls Visit / PageReturned by hand (Media, Card).
- Domains to scan: AppShell (onboarding, notices), Card, Guide, Album, Find, Games, Stories, Routes, SharedPlay, Wall, WallTime, Geo, Media, PoiEditor (runtime side only), plus proj_guides/domains/world-container and settings docs.
- Read: `proj_guides/domains/app-tab/kit.md`, `_app-tab.md`, skill page-build, `ctx.py --level L0` and `--level L1 <Domain>` per domain.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | per kit part: motion kind, sound, haptic it brings; how a page configures it; gaps (open-from-button and back, grid/carousel enter, scroll-to) | file: TestEvidence/rounds/U-KIT-SCAN/motion.md | table, every part of kit.md | done |
| 2 | code | page state: what a page skeleton must give the router, a proposal for `PageView` to own it (2-3 options + rec.) | file: TestEvidence/rounds/U-KIT-SCAN/state.md | 1 section | done |
| 3 | code | every domain/screen: kit use vs own UI parts/motion (counts + files), sub-domains not yet reviewed (world-container…) | file: TestEvidence/rounds/U-KIT-SCAN/domains.md | table, all domains | done |
| 4 | design | ordered fix list: each = owner (kit part / skeleton / domain), size, needs an option sheet or not | file: TestEvidence/rounds/U-KIT-SCAN/fixes.md | ≤ 20 items | done |
| 5 | editor | n/a | n/a: read-only audit, no Editor rows | — | open: n/a needs a reason |
| 7 | data | n/a | n/a: read-only audit, no data change | — | open |
| 6 | settings | which visitor choices touch motion/sound/haptic (Reduce Motion, Calm, sounds, vibration) and who owns their keys today | file: TestEvidence/rounds/U-KIT-SCAN/motion.md | 1 section | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
