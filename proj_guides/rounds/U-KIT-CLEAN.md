# U-KIT-CLEAN · app-tab · old names out, kit catalogue, page skeleton rule
Size: M
Stage: build
Base: a11bdb4
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/Media/* (row 10 fixes only); TileStories/Assets/Framework/AppShell/*  (row 10 fixes only); TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/*/Runtime/**/*.uss (renames only); tools/*; proj_guides/domains/app-tab/*; proj_guides/__AI_worker.md; .claude/agents/builder.md
Model: Opus, medium

Goal: the App tab has only level-named tokens and no hard-coded colour; an agent building a page finds every kit part and page skeleton in one generated catalogue and uses the largest ones with almost no code.
Replaces: the 25 old (pre-level) token names: deleted (uses renamed to their level name, cells removed from the theme and valores.md); the 7 colour literals in the kit: moved to tokens.
Out: no visible change except rows 8 and 9. Every App-tab demo page and Media print looks the same before and after (pixel compare). No new look values.
Look: n/a (no change)

## Pack
- Developer (21 Dec): delete the old names (not keep-and-forbid); a script still makes any old name red so they can't come back. Catalogue of the kit + a written rule for agents that points to it. Page skeletons are made only when needed: «each new page uses a skeleton already built; if none fits, compose a new skeleton from the largest global components, put it in the kit, then use it».
- Old names in use (token_lint, 21 Dec): --ts-button-glass --ts-chevron-light-face --ts-chip-face --ts-chosen-border --ts-control-drop --ts-cta-halo --ts-cta-line --ts-glass-bar --ts-glass-drop --ts-glass-narrow --ts-glass-nested --ts-glass-over --ts-glass-panel --ts-glass-volume --ts-glint --ts-halo-rim --ts-hand-bold --ts-navbar-glass --ts-nested-line --ts-nested-volume --ts-outline --ts-panel --ts-period-key-face --ts-role --ts-well-face (+ any other `token_lint` lists). An old name whose value equals a level token → use that token; one with its own value → the matching level name (AT-272 prefixes: --ts-mat/surf/line/el/cmp-*); same value in all 4 looks after.
- Literals: TsVolume, VolumeRule, FullBalloonView, EdgeIndicatorView, TsNavBar, TsLight, TsGlassSource (kit_lint / UiKitGuard ratchet list them).
- Domain USS that use an old name: rename only (no other edit in domain files).
- Catalogue: `tools/kit_catalog.py` writes `proj_guides/domains/app-tab/kit.md` from the code: per part its level (L1–L5), class, one-line purpose (its header line), options (UXML attributes / public flags such as Fill), the demo page that shows it; skeletons (L5) on top. round_check fails if kit.md is out of date.
- Rule (≤ 6 lines, `__AI_worker.md` + builder.md): a page = a skeleton from kit.md + data; take the largest kit part that fits, never rebuild its insides; no skeleton fits → compose one from the largest kit parts, put it in the kit as L5, regenerate kit.md, then use it; zero look lines in the page (kit_lint §8).
- Developer (21 Dec): an agent that rebuilds in a page a part, component or skeleton that the App tab already has must fail like a colour literal does → row 7 (new domain UI classes ratchet; the catalogue is where the agent looks first).
- Restrictions: compile + the 3 fast checks before Unity; Unity only for the before/after prints and the guard tests; status line every 30 min.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | no old name defined or used; token_lint red on a planted old name | run: python tools/token_lint.py | 0 old names in use | open |
| 2 | code | 0 colour literals in kit components (the 7 moved to tokens); UiKitGuard literal ratchet green | test: UiKitGuardTests | green | open |
| 3 | design | App-tab demo pages + Media prints identical before/after in 4 looks | file: TestEvidence/rounds/U-KIT-CLEAN/pixel_compare.md | 0 changed pixels beyond run noise | open |
| 4 | code | kit.md generated, complete (every Ts* part and L5 skeleton), checked by round_check | run: python tools/kit_catalog.py --check | up to date | open |
| 5 | code | rule written in __AI_worker.md + builder.md, pointing to kit.md | file: proj_guides/__AI_worker.md | present, ≤ 6 lines | open |
| 7 | code | a new UI class (VisualElement subclass, USS block or UXML) in a domain fails unless kit.md has no part for it and the round file allows it by name; today's domain UI classes are the baseline (ratchet: may only shrink) | run: python tools/kit_lint.py | red on a planted domain copy of a kit part | open |
| 8 | design | the real reading lows of U-CL-PROP-MEDIA contrast.md fixed at their kit owners: s13 link words (PL/PD 3.6–4.5), s12 text (PD 2.6), s20 points title, s16 wall-frame words (PlD 1.9) | file: TestEvidence/rounds/U-KIT-CLEAN/contrast_lows.md | per-word ≥ floor | open |
| 9 | design | buttons have NO label by default everywhere (developer 21 Dec, asked twice): one kit default (TsIconButton / command discs show the label only when the page opts in by name for an essential case; the opt-ins listed in kit.md); today labels show in every item page (§6–13 «On the wall», «Step in», «Compose») | img: TestEvidence/rounds/U-KIT-CLEAN/labels_sheet.jpg | item pages and App-tab demo pages without labels, 4 looks | open |
| 10 | code | EditMode reds that appeared since c5b36c3 (from U-CL-PROP-MEDIA: TsMiniPlan purity, AppGlassHost static state, scroll_to_period pin, PlayfulOutline allowance, SubRowLooks, …) fixed; reds already at c5b36c3 listed with owner | file: TestEvidence/rounds/U-KIT-CLEAN/reds.md | 0 new reds | open |
| 6 | code | theme = valores.md; ThemeTokenGuard + EditMode guards green | test: ThemeTokenGuardTests | green | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
