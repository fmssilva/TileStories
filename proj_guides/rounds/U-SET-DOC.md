# U-SET-DOC · settings · one settings doc, no duplicates
Size: S
Stage: build
Base: 6162235
Paths: proj_guides/domains/settings/*; proj_guides/_4.1.12_Onboarding_Settings_OnTap.md; proj_guides/_4.2_TileStories_Lab/design_review/decisions/settings-explore-you.md; TestEvidence/rounds/U-SET-DOC/*
Model: Sonnet, medium

Goal: `proj_guides/domains/settings/_settings.md` is the only settings plan: every key, decision in force, page, Editor home and round is there once; the old sources are archived or point to it.
Replaces: `settings_ontology.md` (merged, then `arquivo/`), `TestEvidence/rounds/U-SETTINGS/plan.md` + `keys.md` (their content merged; the files stay as evidence), `_4.1.12` §2 (marked old, points to `_settings.md`)
Out: no code, no Unity; decision IDs (SE-xx) stay in their decisions file, `_settings.md` keeps only what is in force with its ID; no new decisions.
Look: `domains/settings/_settings.md` (its header lists the 4 sources and where each goes)

## Pack
- Decisions in force: the ones already written in `_settings.md` §1–§5 (22 Dec) win over any older line in the sources; the SE-xx lines marked [x] in `settings-explore-you.md`; U-SETTINGS plan §2–§8 accepted (Q2 A, Q3 E-A, Q4, Q6 yes; F12 yes).
- Sources (read whole): `domains/settings/settings_ontology.md`, `TestEvidence/rounds/U-SETTINGS/plan.md`, `keys.md`, `inventory.md`, `_4.2_TileStories_Lab/design_review/decisions/settings-explore-you.md`, `_4.1.12_Onboarding_Settings_OnTap.md` §2.
- Format: `domains/_exemplo/LEIA-ME.md`; PT-PT; sections stay as now (1 Registo · 2 Página · 3 Editor · 4 Som e vibração · 5 Movimento), plus the key table (one row per key: id, tipo, por omissão, âmbito, linha do Editor, quem lê, [SIM]/[X]) with the 4 new sound keys and `motion.reduce` Full·Calm·Reduced.
- Restrictions: v1 doc, no history or changelog; each fact once.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | data | key table in `_settings.md`: all keys of keys.md + the 22 Dec ones, no key twice | file: proj_guides/domains/settings/_settings.md | ~40 rows | done |
| 2 | settings | ontology merged; old file in `domains/settings/arquivo/`; `_4.1.12` §2 marked old with a pointer | file: proj_guides/domains/settings/arquivo/settings_ontology.md | moved | open: missing proj_guides/domains/settings/arquivo/settings_ontology.md |
| 3 | design | §2 names the decided mockup (`st1_settings.html` ST1c + `design_review/st1s/` prints) and SE-30/39/49 | file: proj_guides/domains/settings/_settings.md | 1 section | done |
| 4 | editor | §3: Editor rows per key kind (plan §7) | file: proj_guides/domains/settings/_settings.md | 1 section | done |
| 5 | code | n/a: docs only | n/a: docs only | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
