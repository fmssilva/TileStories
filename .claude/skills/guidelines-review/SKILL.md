---
name: guidelines-review
description: TileStories rule-system review - keep the rules few, clear and v1 so agents read the right context, plan well and never duplicate; the doc hierarchy, what each layer holds, the checks and the fix. Architect runs it (or briefs one Sonnet/Opus worker with this skill).
---

# Guidelines review
**Goal:** agents do the work right the first time with the fewest tokens and calls. Rules say only what an agent needs; nothing else.

## The doc hierarchy (one home per thing)
1. `proj_guides/__Architect_Refresh.md`: the Architect's summary of the way of working; `proj_guides/BOARD.md`: the live board; `proj_guides/rounds/`: one order per open round.
2. Roles: `__AI_Architect.md` (orchestrate, brief, check, talk to the developer) · `__AI_worker.md` (plan, build, prove).
3. Guidelines: `.clinerules/` (process, structure, code, UI, Unity, safety): the "how", one topic per file.
4. Skills: `.claude/skills/`: one recipe per kind of round.
5. Domain docs (lifecycle `00` §6): the plan doc (one per domain, v1); during the domain `design_review/decisions/<domain>.md` (decision IDs + [ ]) and the domain's decision page; the structures: Lab `PROTOTYPE_STRUCTURE.md` + `EDITOR_INDEX.md`, Unity `_6.0_Unity_Implementation_Plan.md` + `EditorIndex.json`.
- `CLAUDE.md` = the pointer to 1-2 (auto-loaded by every agent) + the "never lose" headlines, one line each, each with its home.
- Refresh §0-§7 may repeat a headline in one line pointing to its home; the home wins.
- Memory = the Architect's notes; workers never see it.

## What every rule set must force
- Read before planning: the role, the round file, its pack (decisions in force, mockup prints, owners). Only the domain lead reads the history.
- Look reference = decision doc + mockup prints, never the Lab; skin = the mockup's language, gate (`visual-check` §1).
- Base first: what exists (code, Editor rows, data, pages) with paths; duplicates → merge or delete step.
- Plan to the Architect with every decision ID ticked; nothing built before the go (skins/pages: the developer's OK).
- Structure grows simpler: domain-centric; templates, skeletons and general configs in one known place, instances apply them; no second copy of a look, rule, row or datum.
- Tests = the feature's own. CORE/FULL only when the Architect orders a round for it.
- Fewest tokens and calls; reports short.

## Checks (each finding → fix in place)
- **Every rule gets one fate:** test or guard · hook · script · skill · stays · out. A line that changes nothing an agent does goes out. The total never grows: `ctx.py --budget` before and after.
- Too long or vague: cut to bullets; one idea per line; no prose, no examples unless one prevents a known error; **use minimal tokens to say what an agent must do**.
- History anywhere (dates of who said what, "changed from", "was"): delete. Keep only "don't do X: it caused Y" where needed.
- One rule in two homes or contradicting: keep the newest decided rule at the lowest right home, point the other to it.
- Gaps: every memory rule a worker must follow lives in a worker-visible file (worker packet, `.clinerules/`, or the skill loaded for that round); the worker packet §1 table names every skill per round kind.
- Paths: every path a rule names exists.
- Invented work: extra security, data-protection, licence or review steps nobody asked for → delete (the real ones live in `.clinerules/50` and stay).
- Stale facts (retired docs, done rounds, old values): fix or delete.
- Structures vs the repo (folders, Editor tab tree, data layers): match them.
- Working files: no shared tracker, no diary; each agent keeps its plan in its report and its own scratch; the one tracking doc is `BOARD.md`; domain pending tasks in `domains/<domain>/_todo.md`.

## Output
- Edit in place, v1. Report: files changed, one line each; real choices as questions with a recommendation. No audit files left behind.
