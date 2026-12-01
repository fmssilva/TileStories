# 6.11 · CHANGES (staged in `new/`; nothing applied)

## 0. Apply order (between rounds, after M1 part 2 is committed)
1. Build `tools/ctx.py` + `proj_guides/DOMAINS.md` + `tools/structure/notes.tsv` (spec `tools/ctx_spec.md`), after M1 step 4 moves `EditorIndex.json`.
2. One rules commit: `CLAUDE.md`, both packets, `.clinerules/*`, `.claude/skills/*`. Same commit: old `10` §5 → `.clinerules/10-structure_tree_archive.md` (fallback only); `proj_guides/skills/` → stub README pointing to `.claude/skills/` + grep/fix pointers in guides, kits, handoff.
3. New conversation (skills + `CLAUDE.md` load at start).
4. Description migration (small Unity block), then the trial (`ctx_spec.md`), then delete the tree archive.
5. Propose: `__AI_models.md` → `proj_guides/_archive/` (not moved).

## 1. Read paths per role (after the split)
| Role | Always reads | Chars |
|---|---|---|
| Worker | `CLAUDE.md` + worker packet + `.clinerules/00-60` | **30.1 k** (budget ~66 k) |
| Architect | `CLAUDE.md` + Architect packet + `.clinerules/00-60` + worker packet head/§1/§8 | **34.8 k** (budget ~86 k) + `__Architect_Todo.md` 2.4 k |
| Before | worker: `.clinerules` 320 k + `EDITOR_INDEX.md` 169 k + packet 23 k + skills index 3 k | ≈ 515 k |
| | Architect: `.clinerules` minus `10` 95 k + packet 19 k + index 3 k + slices of `10`/index | ≈ 118 k + |
- Per round on top (worker): round section ≤ 5 k; `ctx.py` ≤ 70 k; Unity-block must-reads 12.3 k (+ `editor-rows` 2.9 k).
- Loss audit restorations (22 bullets): `_6.11` `E_loss_audit.md`.
- Skills load only by the must-read table or a trigger; Architect skills never reach a worker's always-read set.

## 2. Section roles, sizes, split decisions
| Section | Role | Chars | Split / shared | Why |
|---|---|---|---|---|
| `CLAUDE.md` | both | 1.3 k | shared | routing + 10 lines; tiny |
| `00` §1 Roles | both | 0.5 k | shared | one line per role |
| `00` §2 Principles | both | 1.8 k | shared | reviewed + obeyed by both |
| `00` §3 Working rules | both (2 [A]/[W] fragments) | 1.0 k | shared | role fragments ~60 chars |
| `00` §4-§5 Evidence, version 0 | both | 0.9 k | shared | |
| `10` all | both | 5.4 k | shared | Architect writes WHERE, worker places |
| `20` all | both | 2.6 k | shared | worker writes, Architect reviews |
| `30` all | both | 1.6 k | shared | |
| `40` §1-§3 | both | 5.0 k | shared | Architect sets tiers/caps, judges selections |
| `40` §4 Running | worker (Architect on reruns) | 0.6 k | shared | too small to split |
| `40` §5 Visual | both | 0.7 k | shared | Architect checks captures |
| `50` | both (1 [A] fragment) | 1.2 k | shared | Architect edits guides too |
| `60` §1-§2 | both | 0.7 k | shared | |
| `60` §3 | [W]/[A] one line each | 0.1 k | shared | pointers only |
| worker packet head, §1, §8 | both | 1.9 k | Architect reads these only | must-read table + rule map (mirror) |
| worker packet §0, §2-§7 | worker | 3.9 k | **split** (Architect skips) | worker procedure the Architect never runs |
| Architect packet all | Architect | 8.5 k | **split** (own file) | talking, review, commit, brief, recurring |
| old 60 §6.4 report shape | worker | → `round-close` 2.0 k | **split** | worker template; Architect's review answer → its §7 |
| old `round-close` Architect notes | Architect | → Architect §2 | **split** | learning summaries + system notes handling |
| Lab publishing | Architect | → `lab-publish` 0.7 k | **split** from `lab-round` | workers never publish |
| `domain-planning` "Options" | worker (rare) | 0.5 k inside 3.8 k | kept in the planning skill | decision 8; worker opens it only for an undecided new owner (see §6) |
| skills: unity-test-run, playmode-fixture, visual-check, editor-rows, device-session, lab-round, round-close, code-health, test-suite | worker | 1.4-3.9 k each | worker-only | must-read table |
| skills: domain-planning, kit-making, guidelines-review, lab-publish | Architect | 0.7-3.8 k | Architect-only | triggers |
| skills: domain-review (A triggers, W runs), subagents | both | 2.2 k, 1.7 k | shared | |

## 3. Sizes before → after (chars)
| File | Before | After |
|---|---|---|
| `CLAUDE.md` | — | 1,274 |
| `.clinerules/00-process.md` | 13,409 | 4,318 |
| `.clinerules/10-structure.md` | 224,722 | 5,419 (tree → archive, then deleted) |
| `.clinerules/20-code-quality.md` | 10,321 | 2,598 |
| `.clinerules/30-ui-content.md` | 2,595 | 1,612 |
| `.clinerules/40-testing.md` | 54,005 | 6,355 (+ skills) |
| `.clinerules/50-terminal_and_tools.md` | 6,692 | 1,221 |
| `.clinerules/60-finishing.md` | 8,145 | 876 |
| `proj_guides/__AI_worker.md` | 23,033 | 5,807 (+ round ≤ 5 k) |
| `proj_guides/__AI_Architect.md` | 19,412 | 8,515 |
| `proj_guides/__AI_models.md` | 9,942 | archive (proposed) |
| `proj_guides/skills/*` (9 files) | 42,148 | → `.claude/skills/` 15 skills, 34,505 total |
| `tools/ctx_spec.md` | — | 6,033 |
| `HOOKS.md` | — | 1,940 |

## 4. Moved, merged, deleted
| Rule | From | To | Why |
|---|---|---|---|
| 7 standing Unity rules (checkout, TestRunnerApi, XML, restart, heavy run, MCP-only, machine/app facts) | worker "And now" | worker §6; XML/chain → `40` §4 | lost at each brief swap (B G1) |
| M0c reference names | worker "And now" | deleted | round-specific |
| Developer facts: tablet pilot | worker "And now" | `30` §3 | UI invariant |
| Thursday sessions | worker "And now" | `device-session` | |
| "No CLAUDE.md; read all .clinerules" | worker head | `CLAUDE.md` + worker §0 | D: same commit |
| Two maps, read in full | `00`, worker 1.1, Arch §1 | `10` §0 (`ctx.py`) | decisions 3-4 |
| Read `_Skills_Index.md` each session | `00` §1, both packets | deleted; `.claude/skills` + must-read table | Claude Code skills |
| PLAN/ACT steps | `00` §3 + worker 1.x-2.x | worker §3-§4; principle in `00` §1 | one home |
| Delegating to subagents | `00` §1 + `Subagents.md` | skill `subagents`; 1 line `00` §3 | one home |
| Stop & clarify "halt immediately" | `00` | `00` §3 keep going + report conflicts | contradiction (C8) |
| Patience over speed | `00` | deleted | slogan; evidence covers it |
| Defaults judged in the real scene | `00` | `00` §2.9 Lab print = spec | D contradiction |
| Real fixtures | `00` | `40` §2 | test rule |
| Evidence | `00`, `60` 6.1, `40` 4.5, `20` 2.2 | `00` §4 | one home (D: stays shared) |
| Version 0 | `00`, `10` §0/§6, `60`, Arch §0 | `00` §5 | one home |
| 3+3 options | worker 1.5, `00` §3 | `domain-planning` "Options" | decision 8; only for undecided new owners |
| Style vs Audience, lowest owner, uniform pattern, merge options | memory | `00` §2 | workers never saw memory |
| Secrets, paid calls, rule conflicts | memory, briefs, B #21 | `00` §3 | L18, L19, G7 |
| Tree, how to edit it, notes, update-the-tree | `10` §0/§5/§6, `60` 6.3 | `ctx.py` + `notes.tsv` + `--check` | decision 3 |
| Stage plan | `10` §3 | deleted | stale |
| How to read | `10` §2 | `10` §1 | repeat |
| TestEvidence, InitTestScene | `10` §4 + `40` 4.2.4 | `40` §2 | one home |
| POI delete affordance | `10` §6 | `editor-rows` §3 | Editor rule |
| USS urls absolute; no large runtime Resources | M0b kit, tree line | `10` §1.6 | B G3, G4 |
| verdict_structure pointer | `10` §1.4 | path fixed | |
| (i) popup trap | `20` | `20` §1, one line | kept short |
| DevFeatureBuildGuard path | `20` | fixed (`AppShell/Editor/Build/`) | stale path |
| Session gravity essay | `20` | 1 bullet | compress |
| Errors via MCP | `20` 2.2 | deleted | dup of `40` §4 |
| Measure text on a panel | `40` 4.2.6 | `20` §1 | view rule (L12) |
| File header line | — | `20` §3 | feeds `ctx.py` |
| Token homes; missing role = proposal | B G8 | `30` §1 | L15 |
| Warm guide words; credits = warnings | memory | `30` §2 | |
| Contrast numbers, 44 px | `40` 4.5 snippets | `30` §3 | snippets deleted (code exists) |
| "What gets a unit test" filter | `40` 4.2 | `40` §2 owning layers | contradicted "every option tested" |
| "Preferred path run_tests + get_test_job" | `40` 4.2, `60` 6.1 | deleted; `40` §4 | contradiction (C3) |
| `get_test_job` `wait_timeout` exception | `40` 4.2.5 | deleted | D |
| AskUserQuestion "Pronto/Espera" | `40` 4.2.5, `50`, worker 1.7c/2.5 | deleted; a/b/c in Arch §7 | decision 1 |
| BLOCK tier | `40`, Arch §4 | Feature | naming (C9, C10) |
| Tier budgets (12/30, 90 min) | `40`, Arch §4, Test_Suite_Review | `40` §3: CORE ≤ 15, FULL ≤ 60, hard, fix in round | decision 5 (C5) |
| Card review phase paragraph (2026-10-28) | Arch §4 | deleted; selection recipe → `unity-test-run` §2 | stale |
| CORE/FULL on a worktree | Arch §4 | deleted; `40` §3 main project | C2 |
| Run times, params, watcher, orphan, batch, log, Auto Refresh | `40` 4.2, 4.2.5, 4.2.6 | `unity-test-run` | procedure |
| Focus, frame, pins, visitor state, relative measures, IMGUI, windows | `40` 4.2.3 | `unity-playmode-fixture` | procedure (must-read) |
| Look first, checklist, formats, Phase A/B recipes, parity | `40` 4.4-4.5 | `40` §1, §5 + `visual-check` | |
| Unity placement a/b/c | `40` 4.2.3 | Arch §7 | only the Architect talks to the developer |
| Tier 0.5 code snippets, Tier 2, handoff | `40` 4.5 | deleted | UI Toolkit; dup of evidence |
| Asset refresh (2.2 k) | `40` 4.3 | `40` §2, 2 lines | L7 |
| Composition + comment invariants (3.2 k) | `40` 4.2.1 | `40` §2, 2 lines | L3 |
| Dev loop tiers A-D, human-in-the-loop | `40` 4.1, 4.6 | `device-session`; harness reach → `40` §2 | L5 |
| Cline tools (`read_file`, `editor`, `edit_file.py`, params) | `50` 5.2-5.4 | deleted | Cline-era |
| "Run EditMode + PlayMode after every edit" | `50` | deleted | contradicts tiers (C4) |
| Never disable safety; safe editing; scripts via Write | `50`, memory | `50` §1-§2 | L1, L2 |
| Redirect to `__out.txt` at root | `50` 5.1 | scratchpad | D |
| Alert hook text | `50` 5.2 | deleted | hooks removed |
| Long loops, VS Code not CLI | memory | `50` §3 | |
| Sibling grep, plan file in place | `60` 6.2 | `60` §2 | L20 |
| Archive naming | `60` 6.2 | `domain-review` "Close" | moment |
| Final report shape | `60` 6.4 | `round-close` (+ counts, times, paths, learning, system notes) | decision 9 |
| GATE: `git push`, SDF fonts | Arch template | deleted | push contradiction; fonts static since 6db17e5 |
| Arch may push | Arch head | only when asked | D |
| `git add` + `commit -m` | Arch §4, `60` 6.4 | pathspec, Arch §3 | 2b3ba52 |
| "Never SendMessage; developer's /clear" | Arch §6.7 | Agent tool launch | workers are subagents |
| Dev picks model, opens chat | Arch §6.8 | deleted | Architect launches |
| Tavily, `30-design-system.md` | worker | deleted / fixed | not installed / wrong name |
| Teacher section (caps ×2) | worker | worker §7 + report section | D: summaries must reach him |
| Recurring tasks | Todo, memory | Arch §8 | decision 10 |
| Domain_Planning + Feature_Prototyping steps 1, 4, 6 | skills | `domain-planning` | decision 8 |
| Feature_Prototyping steps 2-3, 5 | skill | `lab-round` (Lab page layout details dropped: the merged Lab + README hold them) | |
| End_Of_Task (PT) + Guidelines_Review | skills | `guidelines-review` SELF + FULL | merge |
| — | — | new `kit-making`, `editor-rows`, `device-session`, `lab-publish` | D, A |

## 5. Memory (proposals; not edited)
- `MEMORY.md` still indexes 3 deleted files: `architect-no-closing-askuserquestion`, `prototype-only-for-now`, `focus-on-ai-guide-domain` → drop the lines.
- Not indexed yet: `device-builds-only-when-needed`, `licences-are-warnings-until-publish`, `developer-domain-briefing-before-unity-block` → index or let them retire (rules now hold them).
- Scope to "Lab": `look-for-safe-parallel-work` (FULL on a worktree), `stage-only-the-rounds-paths` (Lab paths), `lab-tests-must-stay-short` (worktree).
- Now homed in rules (memory may shrink to a pointer): editor-messages, popup-buttons, app-agnostic, editornotice, never-chain, heredoc, focus-nudge, full-failure-xml, texts-on-element, edit-in-place, per-field-clicks, lowest-owner, uniform-patterns, merge-options, style-audience, questions-feature-first, guide-words, never-checkout, stage-paths, continuous-mode, night-mode, long-loops, lab rules, done-when-decided, licences, device-builds, domain-briefing.

## 6. Unsure
1. **FULL is already over its cap** (~60 min PlayMode + 4.6 min EditMode); the first maintenance block must bring it under. `_6.0` §6 still says FULL 60-90 → fix there.
2. **Feature tier = EditMode half,** not full EditMode (old Arch §4). Recommend the half; full EditMode rides in CORE/FULL.
3. **"Its domain and everything above it"** read as: its ancestors to the root + shared ground + the lower domains it may reference. Confirm.
4. **Options analysis** kept inside `domain-planning` (decision 8) although the worker uses it: alternative = a 0.5 k `options-analysis` skill, so workers never read Architect procedure.
5. **Learning summaries:** only in the worker's report; the Architect saves + sends them with SendUserFile. Where to save (scratchpad vs a tracked `proj_guides/__learning_notes.md`)? Recommend tracked.
6. **Tap target 44 px** (`30`) vs the Lab's 48 pt. Recommend 44 px minimum in Unity.
7. **Chat language:** "answer in his language" assumed.
8. **Rule map kept in the worker packet** (decision 11) though it carries ~0.2 k of Architect lines; the Architect reads §1 + §8.
9. **Tree archive not updated during the trial** (fallback only; it may drift for a round or two).
10. **SDF fonts GATE item dropped** on the strength of commit 6db17e5 ("make the marker fonts static"); not re-verified in Unity.
11. **No hooks written** (`HOOKS.md`): the git guard is optional until the mistake recurs.
12. `_5.1` untouched: the (i) trap and delete affordance stay in rules/skills rather than moving into `_5.1`.

> After the rules are applied, this file and the `_6.11_Rules_Review/` proposals are deleted (rules are v1, no changelog; history = git).
