# 6.11 · E · Loss audit of `new/` (2026-12-01)
Read in full: old packets, `.clinerules` 00-60 (`10` §0-§4, §6), `proj_guides/skills/*`; new `CLAUDE.md`, packets, `.clinerules`, 15 skills, `CHANGES.md`, `HOOKS.md`, `ctx_spec.md`; `C`, `D`. Real rule files untouched; no git writes.

## 1. Counts (behaviour-changing rules, approx.; wording/repeats ignored)
| Class | n |
|---|---|
| Kept (meaning survives, one home) | ~330 |
| Merged (two+ old rules → one bullet, or moved to a skill/ctx.py) | ~34 |
| Deliberately deleted (in `CHANGES` §4 or a D/decision item) | ~53 |
| **Silently lost → restored** | **20** (+ 2 consistency fixes = 22 edits) |
| Silently lost → safe to drop | 14 |

## 2. Restored (silently lost; a role would work worse)
| # | Old rule (source) | Why it matters | New home |
|---|---|---|---|
| R1 | Edit-mode build guard opens a modal; announce, never unattended (`40` 4.2.2; code: `DevFeatureBuildCheck` → `EditorDecision.Ask`) | MCP-driven device build with a dev switch on freezes Unity + MCP overnight | `device-session` §2 |
| R2 | GATE: one Game-view + one POI Editor capture, opened (old Arch template GATE) | Covered Unity found at the end, not the start; Arch §7 b) still named "GATE captures" | worker §2 |
| R3 | `___todo.md` ticks [DONE] only when built, seen, tested (memory; only in Arch §8) | Worker-needed rule sat only in an Architect file | worker §4 |
| R4 | Force compile when edits don't show: `AssetDatabase.Refresh(ForceSynchronousImport)` + `RequestScriptCompilation` (`60` 6.1) | Stale-build loop with no way out but restart | `unity-test-run` §6 |
| R5 | Verify Unity/package APIs from docs, not memory (worker 1.3) | Hallucinated APIs; only the Lab skill had it | `20` §1 |
| R6 | A component a built scene holds = runtime code (`10` §1.4) | Scene components put in `Editor/`/`Dev/` break release builds | `10` §1.4 |
| R7 | Domain planning "Consolidate": one data shape, folders, code layout, shared mechanisms, refactors first, block order (Domain_Planning step 4) | Per-group designs never unified → one mechanism per group | `domain-planning` §3 |
| R8 | Ideas outside the domain → `__mixed_TODOs.md` (old brief template) | Scope creep or lost ideas | worker §4 |
| R9 | End: LivingRoom scene open, ready to play, no test scene (worker 2.5) | Developer/Architect open Unity on a test or `InitTestScene` | worker §4 |
| R10 | Rewrite history a worker appended to guides (Arch §0 hygiene) | Version-0 rule had no reviewer | Arch §2 Docs |
| R11 | Round decisions go in the brief, never a guide (Arch §0) | Guides fill with one-round decisions | Arch §6 |
| R12 | A red a skipped run should have caught → tighten the cadence/selection (Arch §2, `60` 6.4) | Worker reports it (`round-close` 4) but nobody acted | Arch §2 Tests |
| R13 | Architect reruns via the test recipe (Arch §2 "run tests yourself") | Architect polls `get_test_job`, raising Unity | Arch §2 → `unity-test-run` |
| R14 | Lab: Architect reruns the round's own file once, never the builder's runs (Feature_Prototyping 3.6) | Duplicate heavy runs | Arch §2 |
| R15 | Lab core/full on a worktree of merged HEAD beside the next round; shared-code round pulls core forward (Feature_Prototyping 3.6) | Lab long tiers block rounds or never run | `lab-round` §3 |
| R16 | Docs check includes `_5.1` (Arch §2) | Editor guide drifts from code | Arch §2 Docs |
| R17 | Stay in the current domain unless another blocks it (Arch §3) | Findings sprawl across domains | Arch §2 Classify |
| R18 | Brief: "Stop when <condition>. Update <docs>." (old template) | Worker §4 stops on "the round's stop condition" the template no longer asked for | Arch §6 template |
| R19 | Messy code → propose a clean refactor, get agreement (`00` Academic quality) | New "Refactor in place" read against scope lock = unasked refactors | `00` §2.8 |
| R20 | Domain review finish: plain summary of the domain + how to test each option (Domain_Review) | Developer's teaching view of a closed domain | `domain-review` Result |
| F1 | Contradiction: Arch §3 "no worker writing" vs §8 "commit by pathspec while a builder works" | Architect never commits during a round, or commits a builder's files | Arch §3 → "no worker writing these paths" |
| F2 | D §2.3 probes missing from the trial: subagent quotes `CLAUDE.md`; forced `/compact` | `CLAUDE.md` delivery assumed, not checked | `ctx_spec.md` Trial |

## 3. Silently lost → safe
| Old rule | Why safe |
|---|---|
| Planned files live in the domain doc until they exist (`10` §6) | No hand tree; descriptions sit in real files; `--check` drops dead rows |
| `TileStories > Detail Logs` menu; summaries stay plain `Debug.Log` (`20` 2.1) | Code + `DevLog` own it; "off by default" kept |
| Developer never touches Unity during a run (`40` 4.2.3) | a/b/c lines given word for word by the Architect; agents can't enforce it |
| No MCP → tell the person to Reimport (`40` 4.3) | MCP is a GATE; no MCP = stop |
| "Tests stay on scope": other components at default (`40` 4.2) | One owning layer per check + matrices only in galleries (`40` §2) |
| Card review phase: keep its row + smoke test current (`40` 4.2) | Phase stale (CHANGES); selection recipe kept in `unity-test-run` §2 |
| Build the mock tracker first (Tier A, `40` 4.1) | Built; cheapest tier kept in `device-session` §1 |
| Reference card = Ribeira Palace (`00`) | `ReferenceCard` API kept; name lives in code |
| `TestDialogGuard` answers Cancel (`40` 4.2.2) | Code detail; `EditorDecision.Responder` rule kept |
| Tracking precision per option in a group spec (Feature_Prototyping) | Unity spike rule covers it (`domain-planning` §3) |
| `PROTOTYPE_STRUCTURE.md` opener line (Feature_Prototyping) | The file exists with it |
| `_Vision_Tests` / `_Human_Tests` inputs (Domain_Review) | None exist |
| End-of-chat review's fixed PT closing sentence | `guidelines-review` keeps an English one |
| Arch "what runs now" + `git log -1` check | §7 covers next round; commit pathspec check kept |

## 4. Deliberate deletions not listed in `CHANGES` §4
- Domain guide missing → old "STOP and ask"; new Arch §1 "create it (`domain-planning`)". Consistent with continuous mode; add a `CHANGES` row on apply.
- `40` Tier 0.5 checks (topmost hit, truncation) dropped with the snippets; "nothing clipped/covered" kept in `visual-check` §1. Fine for UI Toolkit.

## 5. Role split
- Worker always-read (`CLAUDE.md` + packet + `00`-`60`) + must-read table covers every worker rule found. Two gaps fixed: R3 (`___todo.md`, Architect-only) and R2 (GATE capture, implied only by Arch §7 b).
- Architect-only rules a worker needs: none left. Commit/push/placement/night mode/publishing = Architect, correctly.
- Architect needed a pointer to `unity-test-run` for reruns (R13); no other worker skill is required by Architect actions.
- Lab worktree (R15) scoped "Lab only; Unity never" so it can't contradict `00` §3.

## 6. D's "must not lose" (all present)
| D item | Home |
|---|---|
| L1 safety checks | `50` §1, `CLAUDE.md` 10 |
| L2 safe editing/scripts | `50` §2 |
| L3 seams + comment claims | `40` §2 |
| L4 no modals | `40` §2, `unity-test-run` §6, `device-session` §2 (R1) |
| L5 harness reach | `40` §2 |
| L6 private captures | `40` §2, `visual-check` §4, worker §5 |
| L7 asset refresh | `40` §2 |
| L8 JSON arrays, zero failures, stale build | `40` §4, `00` §4 |
| L9 SHARED GROUND, Core tag | `40` §3 |
| L10 look first, checklist | `40` §1, §5, `visual-check` |
| L11 fixture rules per round | worker §1 table → `unity-playmode-fixture` |
| L12 measure on panel | `20` §1 |
| L13-L14 `_5.1`, index head, cell model | `editor-rows` §1, `ctx_spec` round context 6 |
| L15 token roles + homes | `30` §1, `ctx_spec` 7 |
| L16 planned levels, `Dev/` intentional | `10` §2, §3 |
| L17 lossless migration | `ctx_spec` Migration (still to run) |
| L18 paid calls, Lab print = spec | `00` §3, §2.9 |
| L19 report conflicts | `00` §3 |
| L20 sibling grep | `60` §2 |
| Placement channel, learning summaries | Arch §7, worker §5/§7, `round-close` 13, Arch §2 |

## 7. Sizes after fixes (chars)
| Set | Before E | After E |
|---|---|---|
| Worker always-read | 29.5 k | **30.1 k** (cap ~66 k) |
| Architect always-read | 34.1 k | **34.8 k** (cap ~86 k) |
| `.clinerules` 00-60 | 22.2 k | 22.6 k |
| Unity-block must-reads | 12.1 k | 12.3 k |
| Skills total | 34.5 k | 35.3 k |
- `CHANGES` §1 updated to these figures.

## 8. Remaining risk
- **`ctx.py` not built:** structure, Editor index and token knowledge all ride on it; the tree archive is the only fallback until the trial passes.
- **Skill reads not enforced:** the must-read table is a rule, not a hook; the trial must count skills read vs the table.
- **Tree "why" notes** (e.g. `MarkerSymbols/` under `Resources/`) survive only if the migration's lossless check runs.
- **`CLAUDE.md` delivery** to subagents and after compaction: unverified until the F2 probes.
- **Memory still contradicts** (`stage-only-the-rounds-paths`, `look-for-safe-parallel-work`) until `CHANGES` §5 is applied; workers read the memory index.
- **FULL over its 60-min cap** today; the first maintenance round owns it.
