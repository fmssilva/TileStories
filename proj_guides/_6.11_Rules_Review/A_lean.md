# Rules review A: lean structure

**Status:** a proposal. No rule file has changed.
**Lens:** the leanest system that still keeps every rule that matters.
**Measured on disk on 2026-12-01.** Sizes are in characters (k = 1,000). Tokens are roughly chars / 4.

---

## 0. The verdict in five lines

1. **What a worker reads today:** about **530 k chars (about 130 k tokens)** before it opens a file of its own. That is:
   - `.clinerules` in full: 340 k;
   - `EDITOR_INDEX.md` "in full" (worker packet 1.1): 169 k;
   - the worker packet: 23 k.

   About 207 k of the total is a hand-written copy of the disk (the `10-structure` §5 tree), and that copy has drifted:
   - 76 of the 1,046 code files under `Framework/` are missing from it;
   - 62 of its lines are cut off mid-sentence.
2. **Real duplication:** about **30 k** of the 125 k non-tree rule text (24 %) repeats another file. **10 contradictions** stop the rules from being executable as written (§1.3).
3. **What the agents follow comes from CLAUDE.md, the role packets, a few rule files, and generated slices.**
   - **A small `CLAUDE.md`, about 7 k.** It holds the principles and the standing rules. Claude Code loads it into every session and every subagent, and it survives compaction.
   - **Two role packets,** which mirror the whole system.
   - **Four short core files, about 21 k.**
   - **One command, `tools/ctx.py <Domain>`.** It prints, from disk and from the data:
     - the domain's structure slice up to the root;
     - its Editor index nodes;
     - the tokens;
     - its decision sheet.
4. **Detailed recipes become skills, and the mechanical rules become hooks.**
   - Skills are read on demand: test-run mechanics, PlayMode fixtures, the visual check, devices.
   - Hooks enforce the standing rules: git staging, no checkout while Unity runs, one heavy run, no `get_test_job` polling, no secrets.
5. **The always-read budget:**
   - **worker:** about 45 k of rules plus about 35 k of generated project map (about 20 k tokens);
   - **Architect:** about 55 k.

   That is about 1/6 of today, with no rule lost (§5 lists every deletion and where its content goes).

---

## 1. Inventory

The tables use these short forms:
- **Who:** W = worker, A = Architect, B = both, D = on demand.
- **Dup:** where else the same rule lives.
- **Verdict:** K = keep, C = compress, M = move, X = delete, G = generate.

### 1.1 File by file, section by section

**`__AI_worker.md` (23.0 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| head "claude agent" | 1.5 | Round kinds, run as a subagent, the MCP gate, "no CLAUDE.md: read all .clinerules" | W | 00 §1 | C. CLAUDE.md replaces the last part |
| And now (round) | 9.4 | The M1 round: where, read, build, tests, Unity rules, answers, report | W | Unity rules repeat 40 4.2.5, 4.2.3 and memory | K. Cap it at 5 k; the Unity rules move to a skill and hooks |
| 1.1 Re-grounding | 0.8 | Read every rule file, the structure, the Editor index, the skills index | W | 00 §2 "Two maps", 00 §3 PLAN 1 | C. The read set plus `ctx.py`. Its `30-design-system.md` does not exist |
| 1.2 Audit | 1.3 | Verify on disk, compile, no baseline run | W | 00 §3 PLAN 2, Arch §4 | K. One home |
| 1.3 Research | 0.3 | Web or docs, "Tavily MCP" | W | | C. Tavily is not installed |
| 1.4 Proposed plan | 1.7 | WHAT, HOW, WHERE, WHY, TESTS; real fixtures; no mocks | W | 00 "Real fixtures", 40 4.2 | K. Trim |
| 1.5 Decision analysis | 1.2 | Framework principles; 3 WHERE and 3 HOW options | W | 00 §3 PLAN 3-4, 00 Framework | K. Apply only to a new owner or piece |
| 1.6-1.7 Decisions, end of step 1 | 1.1 | Autonomous decisions vs the developer's | W | 00 §3 PLAN 5 | K |
| 2.1-2.2 Tracker, scope lock | 0.5 | The plan tracker; nothing extra | W | 00 §3 ACT 1, Arch §0 | K. One home |
| 2.3 Execution cycle | 1.9 | Read, build, compile, look, test, learn | W | 00 §3 ACT 2, 40 4.5 "Look before you test" | K. One home |
| 2.4 Tools | 0.4 | `;`, the editor tool, `edit_file.py` | W | 50 | C |
| 2.4b Keep going | 1.9 | The brief is the approval; stop reasons; the session budget | W | memory continuous mode | K |
| 2.5 Hard stop | 0.5 | Stop; the LivingRoom scene; **end with AskUserQuestion** | W | contradicts 60 6.4 | C. Remove AskUserQuestion |
| Teacher (×2 headings) | 1.4 | Learning summaries along the way | W | 00 §3 ACT 3, 60 6.4 last ¶, 2.3 step 6 | K. A standing rule: one home, wording kept |

**`__AI_Architect.md` (19.4 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| head | 1.0 | Role and rights (no code; guides, git, MCP checks) | A | | K |
| 0 Where rules live | 1.3 | One home per rule; guide hygiene | A | 00 version 0 | C. The worker packet's Rule map replaces it |
| 1 Ground | 1.3 | Read set; owns the Editor index | A | 00 Two maps | C. The path is stale: it says `EDITOR_INDEX.md`, but the JSON is the source |
| 2 Verify on disk | 1.5 | Git, code, visuals, tests, docs | A | | K |
| 3 Classify | 0.5 | BLOCKER … FUTURE | A | | K |
| 4 Logistics | 4.7 | Commit, staging, test plan, tiers ×3 ¶, maintenance | A | 40 4.2 (tiers), 60 6.4 (commit), memory | C. One tier ¶. Delete the stale "card review from 2026-10-28" ¶ and the **worktree** sentence (contradiction C2) |
| 5 Plan next block | 3.2 | Size, model and effort, subagents, references | A | 00 §1 subagents | K. Trim the subagent lines |
| 5b Close a domain | 0.7 | Domain_Review and the hand-off | A | skill | K |
| 6 Answer + template | 5.2 | Answer order, the brief template, the developer's tasks | A | 60 6.4 | C. A slimmer template: the rules carry the rest |

**`00-process.md` (13.4 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 1 Roles and modes | 1.2 | Two agents, the skills index, PLAN/ACT, compaction | B | both packets | M. To CLAUDE.md (3 lines) and the packets |
| Delegating to subagents | 2.1 | When, which rung, the brief, verification, Unity's one owner | B | `skills/Subagents.md` (3.4 k), Arch §5 | M. To the skill; 3 lines in CLAUDE.md |
| Architectural standards | 0.6 | Reference quality, no shims, stop and clarify | B | | M. To CLAUDE.md. "Halt immediately" clashes with continuous mode (C8) |
| Framework completeness | 2.9 | All good options; the Editor row recipe; define, assign, place; Unity's way; real fixtures | B | EDITOR_INDEX head 1-5, memory | M. Principles to CLAUDE.md; fixtures to 40-core |
| Two maps | 1.1 | Read the structure and the Editor index in full | B | worker 1.1, Arch §1 | G. Replaced by `ctx.py` slices and `--find` |
| Version 0 | 1.4 | Rewrite in place, no history; the structure-map line | B | 10 §0, 10 §6, 60 6.2, 60 6.3, _5.1 "How to update" 2-3, Arch §0 | M. One rule in CLAUDE.md |
| Evidence | 1.2 | Mechanical proof; stale-build signals | B | 60 6.1, 40 4.2.5, 40 4.5 handoff | M. To 40-core "Evidence" (one home) |
| 3 PLAN / ACT | 2.7 | Plan and act steps | B | worker 1.x / 2.x | X. The worker packet holds them |

**`10-structure.md` (220.3 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 0 How to edit | 0.9 | Tree format, one line per file | B | 10 §6, 60 6.3 | G. The generator owns the format |
| 1.1-1.6 Principles | 6.9 | Framework/Apps, Editor split, menus, domain shape, assemblies, UI boundary, path tables, static state | B | _6.0 §1-2 | K. The always-read structure rules |
| 2 How to read | 0.6 | The two boundaries, domain rank | B | 1.1-1.2 | C. Fold into §1 |
| 3 Stage sequence | 0.5 | Stage 0-6 plan | – | stale; _6.0 §4 owns the order | X |
| 4 Standing facts | 2.9 | Walls, config copy, Dev/, **level table**, TestEvidence | B | 40 4.2.4 (TestEvidence), _6.0 §2 | K for the level table; X for the rest (stale after the M1 split, or duplicated) |
| 5 Tree | 207.1 | Every file, one line each | B | the disk itself | **G** |
| 6 Notes | 1.0 | Edit rules; POI delete affordance | B | §0, 60 6.3 | X. The delete affordance moves to _5.1 |

How big each slice of the §5 tree is:

| Slice | k | Lines |
|---|---|---|
| Services | 21.4 | 139 |
| Wall | 23.1 | 184 |
| WallTime | 2.4 | 15 |
| Find | 7.1 | 59 |
| **Card** | **98.7** | **503** |
| AppShell | 2.7 | 19 |
| PoiEditor | 32.0 | 195 |
| DevTools | 2.1 | 13 |
| TestKit | 9.2 | 43 |
| Apps/LivingRoom | 6.6 | 58 |

**`20-code-quality.md` (10.3 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 2 Code rules | 6.1 | Thin MonoBehaviours, config is data, no god class, session classes, duplication vs abstraction, the (i) trap, use packages, prove it isn't built, no speculation, dev-only, names | B | 00 shims; _5.1 (dev-only, popups) | C to about 3.5 k. The (i) trap moves to _5.1 "Popups" |
| 2.1 Comments, logging | 4.0 | Method comment, why-comments, ASCII, visitor text, log prefix, DevLog, assert | B | 40 4.2.6 (DevLog) | C to about 2 k |
| 2.2 Errors | 0.2 | Compile check via MCP | B | 40 4.2.5, 60 6.1 | X |

**`30-ui-content.md` (2.6 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 3 UI rules | 2.6 | Tokens, strings tables, focal point, earn its place, no templates, progressive disclosure, accessibility, no-camera path | B | | K. Make the token rule concrete (`ctx.py --tokens`; only `--ts-*` variables) |

**`40-testing.md` (54.0 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 4 intro | 0.4 | Two questions | B | | X |
| 4.1 Dev loop A-D | 3.8 | Mock, XR sim, device, field; the harness-reach lesson | D | 4.6 | C. 3 lines in core; C/D go to the `device-session` skill |
| 4.2 What gets a test | 9.5 | Filter; MCP path; **tiers**; assemblies; quarantine; shared ground; MCP quirks; batch fallback | B | Arch §4 (×3), _6.0 §6, Test_Suite_Review | Split. Filter, tiers, shared ground and quarantine go to core (about 3 k). Run times, MCP quirks and batch go to the `unity-test-run` skill |
| 4.2.1 Composition | 3.2 | Seam tests; comment-claimed invariants | B | | C to 2 rules (0.5 k) |
| 4.2.2 Modal dialogs | 1.2 | No test opens a modal | B | memory | C. Core, 2 lines |
| 4.2.3 Focus, windows | 9.8 | Input ignores focus, drag ratio, flakes, focus nudge, background run, IMGUI ticks, windows, Unity placement a/b/c, frame pin, demo-wall pins, visitor state, relative measures | D | 4.2.5, memory, worker brief | M. To the `unity-playmode-fixture` skill. Placement a/b/c goes to `visual-check` |
| 4.2.4 Renders outside Assets | 1.1 | TestEvidence | B | 10 §4 | C. Core, 1 line |
| 4.2.4b Precise tests | 1.8 | 7 checks | B | | K. Core |
| 4.2.5 One job at a time | 4.3 | Compile first, serialize, wait without polling, **AskUserQuestion**, orphan healing | B | worker brief, memory ×2, 60 6.1 | Split. 3 rules to core; recipe to the skill and a script; hooks enforce it |
| 4.2.6 Small log | 1.3 | Stack trace none, DevLog, measure on panel | D | 20 2.1 | M. To the skill |
| 4.3 Asset refresh | 2.2 | Refresh after editing an asset file | B | 60 6.1 | C. 2 lines |
| 4.4 Phase A/B | 3.8 | Four formats, Phase A, Phase B, recipes, Dev/ | B | _6.0 §4, §9 | C. Core 1 k; recipes to the `visual-check` skill |
| 4.4.1 Edit-mode parity | 2.4 | Editor tool calls the real entry point | D | | M. To the skill, 3 lines |
| 4.5 Verification tiers | 7.9 | Tier 0, 0.5 (code snippets), 1, look first, the agent looks, the Editor on screen, Tier 2, handoff | B | 00 ACT, worker 2.3, 00 Evidence | Split. Core: look first, the agent looks, evidence. Skill: checklist method, captures. X: the snippets (`ContrastRatio` exists in code) |
| 4.6 Human-in-the-loop | 1.3 | Device rounds | D | _6.7 | M. To `device-session` |

**`50-terminal_and_tools.md` (6.7 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 5.1 PowerShell | 0.4 | `;`, redirect to a file | B | worker 2.4 | K. Into the worker packet "Tools" |
| 5.2 Tools | 1.3 | Alert hook (**AskUserQuestion for decisions**), Cline parameter compliance, pivot, safety checks | B | | C. Keep pivot and safety checks; X the rest (C1) |
| 5.3-5.4 Read and edit | 4.9 | Cline's `read_file`, `editor`, `search_files`, `execute_command`, the indentation bug, `edit_file.py`, "run_tests EditMode + PlayMode after every edit" | – | contradicts the tiers (C4) | X. Cline-era tooling; Claude Code's Read and Edit work differently. Keep: re-read after editing; scripts via Write (the heredoc memory) |
| temp files | 0.1 | `__` prefix, delete | B | | K |

**`60-finishing.md` (8.1 k)**

| § | k | Purpose | Who | Dup | Verdict |
|---|---|---|---|---|---|
| 6.1 Verify | 2.2 | Compile proof, asset refresh, captures, tests (**get_test_job preferred**), claims | B | 00 Evidence, 40 4.2.5 | M. To 40-core Evidence (C3) |
| 6.2 Plan file | 2.3 | Update the domain guide in place; grep sibling guides; archive naming | B | 00 version 0 | C to 0.8 k. Keep the sibling grep |
| 6.3 Structure guide | 1.1 | Update the tree by hand | B | 10 §0, §6 | X. Generated, plus `--check` |
| 6.4 Final report | 2.6 | Report shape; commit; close in plain text | W (A reads it) | Arch §6 | M. To the worker packet §4 |

**Other inputs:**
- **The skills (`proj_guides/skills/`, 42 k without the example files).**
  - `_Skills_Index.md` (3 k) must be read at every session start; Claude Code's own skills make that unnecessary.
  - `Subagents.md` duplicates 00 §1.
  - `End_Of_Task_Guidelines_Review.md` (8 k, Portuguese) overlaps `Guidelines_Review.md`.
  - `Feature_Prototyping.md` is for Lab rounds only.
- **`__AI_models.md` (10 k):** free models for Cline. It is junk for this system.
- **`EditorIndex.json` (287 k) and `EDITOR_INDEX.md` (169 k).**
  - The head's "Before you add an Editor row" 1-7 (2.5 k) is the best principles card in the repo.
  - A per-owner compact slice is only 0.3-5.4 k: services 5.4, guide 5.4, wall 5.2, card 3.6, time 1.5.
- **`_5.1_Editor_Tab.md` (226 k):** already on demand. Its "I am doing X → read Y" index is the right pattern. It describes today's three-tab window, which M1 replaces.
- **Global tokens:**
  - `Theme.default.uss` holds 167 unique `--ts-*` names. It is generated from `Theme.default.asset`. The names alone are 3.2 k.
  - The card's own token files hold another 4 k of names.
  - `Find/Runtime/Screen/Search/SearchUI.uss` defines its own `--surface`, `--accent` and others with literal colours: 15 hits. **The token rule is broken today, and nothing catches it.**
- **The domain guides are 100-240 k each** (`_3.1` 217 k, `_3.2` 242 k, `_4.8` 113 k), so they can never be read "in full". The compact domain guide for a Unity block already exists:
  - the decision sheet section of `_4.12` (4-7 k per domain);
  - plus the block's kit README (10-26 k).
- **Memory (83 k):** about 12 files hold project principles that no rule file gives a worker:
  - domain-centric lowest owner;
  - edit in place;
  - no per-field clicks;
  - texts on their UI element;
  - names, not ids;
  - app-agnostic guide text;
  - style vs audience;
  - uniform patterns;
  - popup UX;
  - merging every good option.

  Only the Architect sees them, so they reach workers only through good briefs. That is the dependency the developer wants removed.
- **The night diary (39 k):** a log, which is correct for a diary. Its rule-worthy lessons are already in the memory: commit with `-- <paths>`, never checkout, the M0b relative USS paths.

### 1.2 Real duplication (one rule, several homes)

| Rule | Homes | Extra copies, k |
|---|---|---|
| Test tiers, when each runs | 40 4.2; Arch §4 (3 ¶); Test_Suite_Review; _6.0 §6 | 4.0 |
| Plan / act steps | 00 §3; worker 1.x-2.3 | 2.7 |
| Version 0 / no history | 00; 10 §0; 10 §6; 60 6.2; 60 6.3; _5.1; Arch §0 | 2.5 |
| Evidence / compile proof | 00; 60 6.1; 40 4.2.5; 40 4.5; 20 2.2; 50 | 2.5 |
| Subagents | 00 §1; skill; Arch §5 | 2.5 |
| Update the tree on file changes | 60 6.3; 10 §0; 10 §6; 00; _5.1 #10 | 1.8 |
| Don't poll `get_test_job` | 40 4.2.3; 40 4.2.5; worker brief; memory ×2 | 1.5 |
| Look before you test | 00 ACT; worker 2.3; 40 4.5 | 1.5 |
| Two maps | 00; worker 1.1; Arch §1 | 1.5 |
| Commit style and explicit staging | Arch §4; worker 2.4b; 60 6.4; memory | 1.2 |
| Learning summaries | 00 ACT 3; worker ×3; 60 6.4 | 1.0 |
| Assembly levels | 10 §1.4 and §4; _6.0 §2 | 1.0 |
| Phase A/B, four formats | 40 4.4; _6.0 §4, §9; brief | 1.0 |
| No opening baseline run | 00 PLAN 2; worker 1.2; Arch §4; template | 0.8 |
| TestEvidence and InitTestScene | 40 4.2.4; 10 §4 | 0.7 |
| Tools: `;` and edits | 50; worker 2.4 | 0.5 |
| Scope lock | 00; worker 2.2; Arch §0 | 0.4 |
| **Total** | | **about 30 k** |

On top of that:
- **The tree duplicates the disk:** 207 k.
- **Junk or stale text, about 20 k:** Cline tooling, `__AI_models.md`, the stage plan, the contrast snippets, the stale card-review paragraph, Tavily, the "proj_guides/ -- _0_work_plan, _2.1…" line.

### 1.3 Contradictions (fix these first, whatever else is chosen)

| # | Rule A | Rule B |
|---|---|---|
| C1 | Use AskUserQuestion: 50 5.2 (decisions), 40 4.2.5 (Unity placement), worker 2.5 (end of round) | Never use it: 60 6.4, Arch §6.9, memory (continuous mode) |
| C2 | CORE/FULL run "on a git worktree of master" (Arch §4) | No worktree for Unity work (40 4.2, 00 §1, _6.0 §5) |
| C3 | Run tests with `run_tests` + `get_test_job` "(preferred)" (60 6.1, 40 4.2) | Never poll `get_test_job` during a run (40 4.2.3, 4.2.5, brief) |
| C4 | After every edit, run EditMode + PlayMode with zero failures (50) | The tier policy (40 4.2) |
| C5 | CORE takes 10.9 min (40 run times), ~12 min (40 bullet), ~30 min (Arch §4, Test_Suite_Review) | ≤ 15 min (_6.0 §6) |
| C6 | The Editor index is `EDITOR_INDEX.md`: read it in full (worker 1.1, Arch §1) | The JSON is the source; the .md is generated (00, _6.1 README) |
| C7 | Worker 1.1 lists `30-design-system.md` | The file is `30-ui-content.md` |
| C8 | "Stop & clarify: halt immediately" (00) | Keep going on the recommended option (worker 2.4b, memory) |
| C9 | The first tier is called BLOCK (40, Arch) | The first tier is called FEATURE (40 4.4, _6.0, the M1 brief) |
| C10 | BLOCK runs the full EditMode suite (Test_Suite_Review) | BLOCK runs the "EditMode half" (40 4.2) |

---

## 2. The target architecture

### 2.1 Layers

| Layer | What | Size | Loaded |
|---|---|---|---|
| **L0 `CLAUDE.md`** (repo root) | The project in 3 lines; the **Principles** P1-P9; the **Standing rules** S1-S9; which packet each role reads | ≤ 8 k | Automatically: every session, every subagent, again after compaction |
| **L1 role packets** | Worker: the round section plus PLAN/ACT/FINISH, the teaching rule and the **Rule map** (the mirror). Architect: review, verify, plan, brief, commit | W ≤ 16 k + round ≤ 5 k; A ≤ 14 k | Read in full at session start |
| **L2 core rules** (`.clinerules/`) | `10-structure` (rules only, no tree), `20-code`, `30-ui`, `40-testing` (core only) | ≈ 21 k | Read in full by both roles |
| **L3 generated context** | `python tools/ctx.py <Domain> [--focus <path>]` | ≈ 25-40 k | Run at session start, and again after compaction |
| **L4 on demand** | Skills (`.claude/skills/`), the `_5.1` subjects, the domain study sections the round names, `_6.0`, the kits | as needed | Through a skill's trigger or a path the round section names |
| **L5 automation** | Hooks (`.claude/settings.json`), scripts (`tools/`), guard tests | – | Always on; costs no reading |

**Why `CLAUDE.md`:** it is the only text Claude Code guarantees to every agent. That includes the Lab builder subagent, `Explore` agents, and the worker after a compaction, when rules read at the start have already been summarised away. Principles that "must never be missed" belong there.

⚠ **The worker packet says "CLAUDE.md: I don't have it in this project".** That may be a deliberate leftover from the Cline days. If the developer prefers not to have one, the fallback is `.clinerules/00-principles.md`, read first by both packets. The cost is losing the compaction-proof and subagent-proof loading.

### 2.2 What is always read, per role

| | Worker | Architect |
|---|---|---|
| `CLAUDE.md` (auto) | 7 k | 7 k |
| Own packet | 16 k + round ≤ 5 k | 14 k |
| Worker packet (to review against it and write its round) | – | 16 k |
| `10-structure` rules | 7 k | 7 k |
| `20-code` | 5.5 k | 5.5 k |
| `30-ui` | 2.6 k | 2.6 k |
| `40-testing` core | 7 k | 7 k |
| **Rules subtotal** | **≈ 45-50 k (≈ 12 k tokens)** | **≈ 59 k (≈ 15 k tokens)** |
| `ctx.py <Domain>` | 25-40 k | the reviewed block's domain, 25-40 k |
| The domain decision sheet and the kit README the round names | 15-30 k | as needed |

### 2.3 What becomes generated

**`tools/ctx.py`** (Python, standard library, about 300 lines). One command prints everything a worker must know about its domain:

```
python tools/ctx.py WallTime --focus Runtime/Rules
```

1. **The structure slice, from disk.**
   - **The path to the root:** `Assets/` → `Framework/` → `WallTime/`. At each level every sibling is shown with its one-line description (sibling domains at folder level only).
   - **The domain's full subtree:** each file with its line. In a big domain (Card, PoiEditor), only the `--focus` folders have descriptions; the rest is listed by name. That keeps Card under about 20 k instead of 99 k.
   - **The lower-level domains it may reference:** their folders and file names, so it can see what already exists below it before it builds.
   - **The asmdef level table,** read from the `.asmdef` files.
2. **The domain's Editor index nodes** (from `EditorIndex.json`, by `owner`, plus the rows that name the owner): number, name, status, part and rows. Before them comes the 1 k "tree at a glance" (§4.0), so a row can be placed in another tab. The script maps folder names to index owners (WallTime → time, Find → routes …).
3. **The tokens:** the 167 global `--ts-*` names, grouped by prefix, plus the domain's own token file names (3-7 k).
4. **The domain's decision sheet section** from `_4.12` (and, with `--kit`, the kit README path).
5. **The search mode:** `ctx.py --find "time state"` greps every file name and description in the whole project and prints the matching lines with their paths. This is the anti-duplication step that the plan must run before it creates anything (P2).
6. **The check:** `ctx.py --check` lists any first-party file without a description, and any description whose file is gone. It is run in the worker's finish step and the Architect's review (and, optionally, as an EditMode guard).
7. **The whole tree:** `ctx.py --tree` prints all of it, for the developer to browse.

**Where the one-line descriptions live (lowest owner, no copy):**
- **Code files** (`.cs .uss .uxml .py .js`): the first line of the file's header comment. Most files already have one (`VttRule.cs`, `CardConfigData.cs`). 20-code gains one rule: "a file's first comment line says what it is". A one-time migration script moves today's tree line into any file that has no header.
- **Folders and non-code files** (scenes, assets, JSON, media folders): `tools/structure/notes.tsv`, one `path<TAB>line` per row (about 200 rows), migrated once from today's tree.
- **Third-party folders** stay at folder level, as `10-structure` §0 says today.

**How nothing is lost:** today's line for each file moves into the file or into `notes.tsv`. The structure itself always comes from the disk. `--check` makes a missing line visible.

Compared with today:
- **The 76 missing files** cannot be missed: they show, flagged.
- **The 62 cut lines** are fixed once, in the migration.

### 2.4 What becomes on demand, and how it is triggered

| Content | Becomes | Trigger |
|---|---|---|
| 40 4.2 run times, MCP job quirks, batch fallback, 4.2.5 recipe, orphan healing, 4.2.6 | skill **`unity-test-run`** plus the script `tools/wait_testrun.sh` | Any test run; the core rule names it |
| 40 4.2.3 input and focus, frame pin, demo-wall pins, visitor state, relative measures, IMGUI ticks, windows; 4.2.4 | skill **`unity-playmode-fixture`** | Writing or debugging a PlayMode test |
| 40 4.5 Tier 1 checklist, the Editor on screen, Unity placement a/b/c, four formats, 4.4 recipes, 4.4.1 | skill **`visual-check`** | Anything visible changed |
| 40 4.1 C/D, 4.6, `_6.7` checklist, `DeviceBuild` | skill **`device-session`** | A device build or a Thursday session |
| The worker brief's Unity restart steps (menu exit, relaunch path, wait for state) | skill **`unity-restart`** | Unity must restart |
| `_5.1` section 0 | skill **`editor-rows`**: "read `_5.1` HOW TO USE, then the one subject" | Adding or changing an Editor row or a popup |
| 00 §1 subagents plus `Subagents.md` | skill **`subagents`** | Delegating |
| Domain_Planning, Domain_Review, Code_Health, Test_Suite, Guidelines (plus End_Of_Task merged in), Feature_Prototyping | skills of the same names (Architect) | Their existing triggers |
| Domain studies (100-240 k) | Read by section only | The round section names the sections |

**Why Claude Code skills (`.claude/skills/<name>/SKILL.md`) and not `proj_guides/skills/`:**
- only each skill's one-line description sits in context, and the agent opens the skill when its trigger matches;
- that deletes "read `_Skills_Index.md` at every session start".

The worker packet's Rule map still lists every skill with its trigger, as the backup and as the mirror.

### 2.5 What is deleted (details in §5)

- the hand-written tree;
- the stage plan;
- the Cline tooling text;
- every duplicated copy of a rule;
- the AskUserQuestion instructions;
- the contrast and raycast snippets;
- the stale paragraphs;
- `__AI_models.md` (to `_archive/`).

### 2.6 The target `CLAUDE.md` (draft, ≈ 6.5 k)

> **TileStories:** a Unity 6.3 AR framework for stories on tile walls, plus the HTML Lab prototype. Two roles:
> - the **Architect** follows `proj_guides/__AI_Architect.md`;
> - the **Worker** follows `proj_guides/__AI_worker.md` (its `## And now:` section is the round).
>
> If you are a subagent with a narrow task, follow your brief and the rules below.
>
> **Principles (never skipped):**
> - **P1 Domain first, lowest owner.** One folder per domain (`Framework/<Domain>/{Runtime,Editor,Tests,Dev}`). Each thing lives at the lowest common owner of its users, and moves up (never copied) when a second owner needs it.
> - **P2 No duplication.** Before you create a file, class, function or doc, run `tools/ctx.py --find <words>` and grep. Extend what exists, or fix it in place.
> - **P3 Tokens and data, never literals.**
>   - Colours, sizes, spacing, radii, fonts and motion come from `--ts-*` tokens (`ctx.py --tokens`).
>   - Visitor words come from string tables.
>   - Wall values come from the wall's data.
> - **P4 Editor rows inside the element they configure.**
>   - Every option is a row on its `EditorIndex.json` node, with (i) help, a default, undo and save, and live sync.
>   - A list is its accordion.
>   - Use modes, never a per-field override.
>   - Labels name things, not ids. Editor words are app-agnostic.
>   - A row with no node is a proposal to the Architect.
> - **P5 A framework.**
>   - Every good option, with a good default.
>   - A fixed rule only when one answer is right for every wall.
>   - No knobs nobody would change.
>   - Define, assign, place.
> - **P6 Arrows point down.**
>   - Assemblies reference lower levels only. An upward need goes through a registry or event owned by the lower domain.
>   - Runtime never names Editor or Dev code.
>   - `Rules/` stay pure and `Data/` stays inert.
>   - No shims or adapters: refactor cleanly.
> - **P7 Unity's own way:** Unity's tools and packages, never a private copy of one.
> - **P8 Style is design, audience is content.**
> - **P9 One pattern across domains.**
>
> **Standing rules:**
> - **S1 Git.**
>   - Stage explicit paths only, never `git add -A` or `git add .`. While another agent works, use `git commit -m "…" -- <paths>`.
>   - With Unity open, never `git checkout` or `git switch` to another branch. Fast-forward with `git push . HEAD:master`.
>   - Workers make no git writes unless the round says so. Pushing is the developer's.
>   - A commit message is one imperative line, 50-72 chars, with no trailer.
> - **S2 One heavy process at a time:** a test run, a build or a Lab walk. Check for more than 3 GB of free memory first. Never compile under a running test. Unity has one owner.
> - **S3 No secrets printed** (keys, `.secrets/`, keystores). They never go into git, logs or builds.
> - **S4 Questions in plain chat.**
>   - Each one says what the feature does first, then gives a recommended option.
>   - Never use `AskUserQuestion`.
>   - Keep going on the recommendation. Only a destructive or irreversible act waits.
> - **S5 Evidence.** Nothing is "done" without re-derived proof: asserts that ran, named tests, captures you opened. A tool's status word is not proof.
> - **S6 Guides are version 0.** Rewrite in place, with no history. A lesson enters as a better rule, where it is read at the moment it matters.
> - **S7 Language.**
>   - Reports and code are in English.
>   - Code, logs and Editor labels are ASCII.
>   - Visitor content is in real language, in data.
> - **S8 Learning summaries** along the way (worker packet §5).
> - **S9 After a compaction,** re-read the round section and `__curr_plan_tracker.md`, then rerun `ctx.py`.

---

## 3. Hooks, scripts, skills

| # | What | Replaces | Maintenance | Failure mode |
|---|---|---|---|---|
| H1 | **Git guard** (PreToolUse on Bash and PowerShell, `.claude/hooks/git_guard.ps1`). Blocks (exit 2, with the reason fed back): `git add -A`/`--all`/`.`, `git commit -a`, `push --force`. Blocks `git checkout <branch>` and `git switch` while `Unity.exe` is running. `git checkout -- <file>` is allowed | 4 copies of the staging rule and 3 of the checkout rule (one line stays in S1) | One ~40-line script; the regexes rarely change | A missed variant (`git add :/`) falls back to the written rule. A false positive is fixed by widening the allow pattern |
| H2 | **Heavy-run guard** (PreToolUse on `mcp__UnityMCP__run_tests`, `mcp__UnityMCP__manage_build`, and Bash matching `run_tests.js`, `runtest8`, `-batchmode`). It refuses when free memory is under 3 GB, or when the Editor.log's last `[TestRun] started` has no `ended`, or when a Lab test node process runs | S2 written as a memory guard in 3 places; the PC freezes | ~50 lines; depends on `TestRunBoundary` writing its two lines | A stale "started" (a crashed run) blocks every run. Fix: a `Temp/heavy_ok` file overrides it once, and the hook says so |
| H3 | **No-poll guard** (PreToolUse on `mcp__UnityMCP__get_test_job`). It refuses while a run is open in the Editor.log and points to the watcher | 5 copies of the focus-nudge rule. It also settles C3 | Shares H2's log reader | Same as H2. The one allowed exception today (a short foreground run with `wait_timeout`) is dropped: always wait for the end line |
| H4 | **Secrets:** `permissions.deny` for `Read(./.secrets/**)`, `Read(**/*.keystore)`, `Bash(*keys.env*)` | S3's enforcement | 3 settings lines | A key echoed by a script's own output; S3 still covers that |
| H5 | **Compaction re-ground:** a SessionStart hook with matcher `compact` prints S9's three steps | Relying on the agent remembering the rule | 1 line | None worth noting |
| T1 | **`tools/ctx.py`** (§2.3) | The tree (207 k), the full `EDITOR_INDEX` read (169 k), the token grep, 60 6.3, 10 §0 and §6 | ~300 lines plus `notes.tsv`. It changes only when the folder kinds change | A wrong owner mapping gives an incomplete Editor slice. `--check` and the Architect's review catch a missing node |
| T2 | **`tools/wait_testrun.sh`.** It saves the log offset, waits for `[TestRun] ended`, copies `TestResults.xml` to the scratchpad, and prints the counts and every failure from the XML (no 25 cap) | The 4-step recipe in 40 4.2.5 and 3 memory notes | ~40 lines | The log line format changes; the script fails loudly |
| T3 | **`tools/gate.ps1`.** It reports how many commits the branch is ahead, restores the two SDF fonts if they are modified, and prints the branch and the free memory | The GATE paragraph in every brief | ~25 lines | None worth noting; compile and captures stay MCP steps |
| T4 | **`TokenUsageGuardTests`** (EditMode, like `RulePurityTests`). A USS, UXML or C# colour or size literal, or a non-`--ts-` custom variable, outside the theme and token files fails the test. It has an allow-list with a reason per line that can only shrink. It starts with SearchUI.uss's 15 hits | P3 currently relies on reading alone | One test, ~80 lines | A literal in a form the regex misses. The allow-list gives each exception a reason |
| T5 | **`ctx.py --budget`.** It prints the always-read size per role. The Guidelines_Review skill fails when a role is over budget | The rules creeping back toward 340 k | 20 lines | None worth noting |

**Skills:** the list is in §2.4. Each costs one frontmatter header. If a skill does not trigger by itself, the Rule map's trigger column is the backup.

**Not proposed:**
- path-scoped `.claude/rules/` (it adds a third loading mechanism for little gain);
- a hook that edits files;
- anything that keeps generated text in git and must be refreshed by hand.

---

## 4. The budget, with reasons

**The proposal:**
- **always-read rules:** worker **≤ 50 k chars (about 12 k tokens)**, Architect **≤ 60 k (about 15 k tokens)**;
- **plus generated context:** ≤ 40 k per domain;
- **`CLAUDE.md`:** ≤ 8 k, because it is loaded into every subagent too.

**The reasons:**
1. **Rules compete with the work.** The M1 worker's budget is about 500 k tokens. Today about 130 k tokens (26 %) go to rules and maps before the first file is read.
2. **Reading rules at the start does not keep them in view.** Instructions read early sit far behind hours of tool output, and a compaction summarises them away. Only `CLAUDE.md` is re-injected. A smaller set of rules read in full beats a large one that gets skimmed. Today's packet has to demand "read all the lines" three times.
3. **The developer must be able to review the whole system.** 50-60 k chars is one sitting. 340 k is not.
4. **Specific beats general.** What a worker gets wrong (the wrong folder, a duplicate, a hard-coded value) is fixed better by a command that shows the exact neighbours and tokens, and by a guard that fails, than by a longer text.
5. **The budget holds as the project grows.** The tree, the index and the tokens grow, but they are generated and sliced per domain, so the always-read set stays flat. T5 measures it.

---

## 5. Every rule deleted or merged

⚠ marks the ones the developer may dislike.

| # | Rule | Where now | Why it can go / where its content goes |
|---|---|---|---|
| 1 | ⚠ The hand-written project tree | 10 §5 (207 k) | Generated from disk (§2.3). It drifted: 76 files missing, 62 lines cut. Descriptions move into file headers and `notes.tsv`; `ctx.py --tree` gives the developer the whole tree to browse |
| 2 | Update the tree when files change | 60 6.3, 10 §0, 10 §6, 00, _5.1 #10 | `ctx.py --check` replaces it; one finish-step line remains |
| 3 | Stage-by-stage sequence | 10 §3 | Stale; `_6.0` §4 owns the order |
| 4 | Standing facts: config copy, Dev/, TestEvidence | 10 §4 | Stale after the M1 split, or duplicated in 40 4.2.4. The level table stays |
| 5 | POI delete affordance | 10 §6 | Moves to `_5.1` "Tables" |
| 6 | ⚠ "Read both maps in full" | 00, worker 1.1, Arch §1 | Replaced by the slice plus `--find` (the full read is 389 k). The structure is still read: from the domain up to the root, plus the lower domains |
| 7 | PLAN/ACT MODE | 00 §3 | Merged into the worker packet (one home) |
| 8 | Delegating to subagents | 00 §1 | Merged into the `subagents` skill; 3 lines in CLAUDE.md |
| 9 | ⚠ "Stop & clarify: halt immediately" | 00 | Becomes S4: flag it, take the recommended option, wait only for destructive acts (C8) |
| 10 | Version 0, the structure-map line | 00, 10, 60 6.2, Arch §0, _5.1 | One rule: S6. `_5.1` keeps only its own format rules |
| 11 | Evidence | 00, 60 6.1, 40 4.5 handoff, 20 2.2 | One home: 40-core "Evidence" plus S5 |
| 12 | ⚠ Read and edit with the `editor` tool; `edit_file.py`; parameter compliance | 50 5.2-5.4 | Cline's tools; Claude Code's Edit has neither the indentation bug nor these tool names. Kept: re-read after editing; multi-line scripts via Write (memory) |
| 13 | "After every edit run EditMode + PlayMode" | 50 | Contradicts the tiers (C4) |
| 14 | ⚠ "A real decision goes through AskUserQuestion" | 50 5.2 | C1 / S4. The idle alarm (`alert.ps1` on Notification) still rings |
| 15 | ⚠ Ask about Unity placement with AskUserQuestion ("Pronto / Espera") | 40 4.2.5 | One chat line with the a/b/c action, then go on. If a capture shows another app, the agent finishes the rest and asks once in plain text before the report |
| 16 | ⚠ End the round with AskUserQuestion so the alarm rings | worker 2.5 | C1. The idle Notification hook rings anyway |
| 17 | Errors via MCP | 20 2.2 | Duplicates the compile rule |
| 18 | The (i) popup trap | 20 | Moves to `_5.1` "Popups" (domain-specific) |
| 19 | The session/orchestrator essay | 20 | Compressed to 2 lines; the rule is kept |
| 20 | Mock localization, XR simulation | 40 4.1 | Compressed to 3 lines; the harness-reach lesson is kept |
| 21 | "Preferred path: `run_tests` + `get_test_job`" | 40 4.2, 60 6.1 | C3. H3 and T2 replace it |
| 22 | Composition and comment-invariant lessons | 40 4.2.1 (3.2 k) | Compressed to 2 rules (0.5 k) |
| 23 | Asset refresh | 40 4.3 (2.2 k) | 2 lines |
| 24 | Contrast and raycast code snippets | 40 4.5 | The code exists in the project (`ContrastRatio` in card tests and rules) |
| 25 | ⚠ Run times with numbers | 40 4.2 | Moved to the `unity-test-run` skill, read from `fixture_times.csv`. One CORE figure in one place (C5) |
| 26 | Test-tier paragraphs ×3; "card reviewed component by component from 2026-10-28" | Arch §4 | One paragraph pointing to 40-core; the stale one is deleted |
| 27 | "CORE or FULL on a git worktree of master" | Arch §4 | C2: Unity runs on the main project, overnight |
| 28 | "Where the rules live" | Arch §0 | Replaced by the worker packet's Rule map |
| 29 | GATE fonts and push paragraph | Arch template, brief | `tools/gate.ps1` |
| 30 | "No CLAUDE.md, read every .clinerules file" | worker head | CLAUDE.md and the read set |
| 31 | Tavily | worker 1.3 | Not installed |
| 32 | ⚠ The 3 + 3 options analysis for every step | worker 1.5, 00 §3 | Kept for a new owner, service or architectural piece only. A pattern-following step states its pattern instead |
| 33 | The Teacher section's repeated capitals heading | worker | Wording kept in one paragraph, with the cadence "after each feature, test or debug" (standing rule) |
| 34 | Read `_Skills_Index.md` at every session start | 00 §1, Arch §1, worker 1.1 | Claude Code skills; the Rule map lists them |
| 35 | ⚠ End-of-chat review (8 k, Portuguese) | skills | Merged into Guidelines_Review |
| 36 | ⚠ `__AI_models.md` (Cline free models) | proj_guides | Moved to `_archive/` |
| 37 | Archive naming rule | 60 6.2 | One line: "archive under the next minor number" |
| 38 | Final report shape | 60 6.4 | Moved to the worker packet §4; the Architect reads it there |
| 39 | `verdict_structure.md section 3` without a path; "proj_guides/ -- _0_work_plan, _2.1…" | 10 §1.4, §5 tail | Path fixed; the line becomes generated |
| 40 | `30-design-system.md` | worker 1.1 | Wrong name (C7) |

**Added (no rule lost, and one gap closed):**
- The memory-only principles become P1-P9 in CLAUDE.md, so a worker gets them without a good brief: lowest owner, edit in place, modes not per-field clicks, names not ids, app-agnostic words, style vs audience, uniform patterns. The detailed versions stay in the EDITOR_INDEX head and `_5.1`.
- "A file's first comment line says what it is" (20-code).
- "Before creating anything, run `ctx.py --find`" (P2).
- "Only `--ts-*` custom properties" (30-ui), held by T4.

---

## 6. The worker packet's target shape (the mirror)

| § | Holds | k |
|---|---|---|
| 0 `And now:` | The Architect writes only this section:<br>- the round kind (Unity or Lab);<br>- the domain and `--focus`;<br>- the extra reading (kit, decision sheet, study sections);<br>- the steps with acceptance;<br>- the tier;<br>- out of scope;<br>- the report extras;<br>- model and effort | ≤ 5 |
| 1 Start | Read: this packet, `10/20/30/40-core`. Run `tools/gate.ps1` and `ctx.py`. Check the MCP and the compile | 1.5 |
| 2 Plan | Audit on disk; `--find` before creating anything; WHERE, HOW and the options (new owners only); each piece's folder, index node and tokens; decisions a/b; the tracker | 3 |
| 3 Act | Build, compile, look, test, learn; scope lock; keep going; the session budget; the tools (`;`, output to a file, pivot, never disable a safety check) | 4 |
| 4 Finish | The round's tier; `ctx.py --check`; the plan file and the sibling grep; the report shape (from 60 6.4) | 2.5 |
| 5 Teach | The learning summaries rule | 1 |
| R Rule map | One line per rule home, which together cover the whole system:<br>- CLAUDE.md P/S;<br>- each core file's sections;<br>- each skill and its trigger;<br>- each hook and script and what it enforces;<br>- `_5.1`, `_6.0`, the kits, the domain sheets, the memory's role | 4 |

The Architect packet keeps §§1-6 as today, trimmed to ≤ 14 k, and points to §R for the map.

**Reading both packets** gives the developer:
- every procedure in full;
- one line for every rule elsewhere;
- with the four core files (21 k), every rule word for word.

---

## 7. Order of work (each step reviewable alone)

1. **Fix C1-C10.** Pure text edits, about 1 hour. Worth doing whatever else is decided.
2. **Write `CLAUDE.md`** (§2.6) and cut the duplicates it absorbs.
3. **Build `ctx.py`,** with the description migration and `notes.tsv`, then delete 10 §5.
4. **Add the hooks** H1-H5 and the scripts T2 and T3.
5. **Move the skills** into `.claude/skills/` and split 40 into its core part and skills.
6. **Add the T4 guard and the T5 budget.** Run one round and compare: files placed, duplicates, literals.
