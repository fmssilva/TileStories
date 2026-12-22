# U-SETTINGS · services · one global owner for the visitor's choices (key registry)
Size: L
Stage: plan (plan only; the developer gives the go)
Base: 9d91bff
Paths: TestEvidence/rounds/U-SETTINGS/*
Model: Opus, medium

Goal: every visitor choice (look, sounds, vibration, motion, language, voice, captions, media resume, gallery columns…) lives in one owner with one key registry; domains only read and write keys; one Editor home for the app's defaults; «New visitor» clears all.
Replaces: today's scattered stores (VisitorProfile.motion, DeviceStateStore visitor.sounds/vibration, card container.reduce_motion, Media session-only choices) — to be listed in the plan
Out: READ ONLY until the go: no edit outside the evidence folder; no Unity.
Look: n/a (Settings page look comes later, with its mockup)

## Pack
- Decided (developer 21 Dec): settings = the 5th dimension; «ontologia única de configs»: one global owner, one key registry; domains only read/write keys. Page memory (scroll, sections, point, time) is NOT settings: it is the router's page state (NB-60..84, `RouterRule`), session only.
- Existing study: `proj_guides/domains/settings/settings_ontology.md` (read whole).
- U-KIT-SCAN found: `TestEvidence/rounds/U-KIT-SCAN/motion.md` §settings (Reduce Motion read from 4 sources; sounds/vibration in DeviceStateStore; «Sound of the place» has no key) and fixes.md F12, F16.
- Media waits on it: `_media.md` §7 (resume `ts.media.resume.<id>`, Ask to continue default 1.2.12), §2 (filter/columns), B2.
- Plan must give: the key registry shape (id, type, default, scope app|wall|visitor, Editor row, who reads), where it lives (Services), save slices, migration of each existing store, the guard (a domain writing a visitor value outside the owner = red), ≤ 3 build rounds in order.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | inventory: every visitor choice today, its store, key, reader, writer | file: TestEvidence/rounds/U-SETTINGS/inventory.md | table, all domains | open |
| 2 | code | plan: owner, registry shape, save slices, guard, migration, build rounds (2-3 options where open + rec.) | file: TestEvidence/rounds/U-SETTINGS/plan.md | ≤ 3 pages | open |
| 3 | editor | where the app's defaults are edited (Editor node), one row per key kind | file: TestEvidence/rounds/U-SETTINGS/plan.md | 1 section | open |
| 4 | design | n/a | n/a: plan only, no look | — | open |
| 5 | settings | the key list v1 with defaults and scopes | file: TestEvidence/rounds/U-SETTINGS/keys.md | table | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
