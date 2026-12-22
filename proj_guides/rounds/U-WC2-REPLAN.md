# U-WC2-REPLAN · world-container · the build plan, refined in 6 dimensions, kit first
Size: M
Stage: plan (the developer's go, 22 Dec: «refina bem o plano … e depois de refinar podes implementar»; build rounds start on my read, design details left to Unity option sheets)
Base: 418bcf1
Paths: TestEvidence/rounds/U-WC2-REPLAN/*; proj_guides/domains/world-container/_world-container.md
Model: Opus, medium

Goal: turn `_world-container.md` §11–§20b into a build plan a builder can follow round by round, with every piece mapped to what the kit (App tab) already has, so nothing is made twice and client pages (Media, On tap, Guide, 3D, Games, Compose) only call the skeleton.
Replaces: §19's round table (rewritten in place).
Out: no Unity, no code; read the code to map, write only the plan and §19.
Look: n/a (look = kit tokens now; option sheets in Unity at the end, §20b)

## Pack
- Decisions in force: `_world-container.md` §11–§20b word for word (hierarchy, states, aids as one sequence, one overlap snap, edge chevrons phone/person, no fade off wall, 3-point match, distance by screen fraction, command bar width rule, printer, inert wall, Full background). `_media.md` §6 (item skeleton, panels, Full exits), §14–§17. `app-tab/_app-tab.md` rules + `app-tab/kit.md` (parts list). `navbar/_navbar.md` §3 (PathPage is the only writer to the path). `settings/_settings.md` + `settings/keys.md` (U-SET1 registry: `wall.hints`, `motion.reduce`).
- Skills: `page-build` (checklist rows 1–8 for each skeleton), `domain-planning` (3 WHERE × 3 HOW only where a new owner is really needed).

## The plan must give (≤ 4 pages, in `TestEvidence/rounds/U-WC2-REPLAN/plan.md`)
1. **Kit map:** for each visible piece (outline, arrow, edge chevron + icon, pulse, edge glow, pill/label, question notice, command bar, 3D ring, flight trail, «on the wall» chip, seal/sparks) → the existing kit part/token it uses, or «kit novo» with its level (L1–L5) and why no existing part fits. Default = existing part + token; a new part only when two or more clients need it.
2. **Skeleton map:** which skeletons clients call (`PlaceWorldGroup`, the item skeleton in `PagePlace.World`, `WorldLayer`, `SnapAidRule`…), and per client (Media, On tap, card, Guide/Azu, 3D, Games, Compose) the one call it makes and the switches it sets (e.g. games: overlap threshold, aids off).
3. **The 6 dimensions per round:** design (kit parts + tokens; option sheet named for the later skin), code (owners, pure `*Rule` classes, tests), Editor (nodes, rows, ▶ demos; «Match 3 points», «Best seen from»), data (`world.json`, `wall.json`, place/media fields), settings (keys in the registry: `wall.hints`, snap overlap per level as author data not a visitor key, motion), navigation (does a state add a path line? Full/world page through `PathPage`; Back behaviour in each state).
4. **Rounds in order:** ≤ 6 acceptance rows each, size, depends-on; motor first, clients last; the skin round U-WC2-7 = Unity option sheets only.
5. **Open design details** left for the option sheets (list only).
6. **Risks** (≤ 5).
Then rewrite `_world-container.md` §19 from the plan (table only).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | kit map: every visible piece → existing part/token or «kit novo» with reason | file: TestEvidence/rounds/U-WC2-REPLAN/plan.md | §1 | open |
| 2 | code | skeleton map + the one call per client | file: TestEvidence/rounds/U-WC2-REPLAN/plan.md | §2 | open |
| 3 | editor | Editor rows per round (nodes, ▶ demos) | file: TestEvidence/rounds/U-WC2-REPLAN/plan.md | §3 | open |
| 4 | data | data + settings + navigation per round | file: TestEvidence/rounds/U-WC2-REPLAN/plan.md | §3 | open |
| 5 | settings | rounds table rewritten in §19 | file: proj_guides/domains/world-container/_world-container.md | §19 | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
