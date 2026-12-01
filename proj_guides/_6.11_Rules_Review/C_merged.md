# 6.11 · C · The merged proposal (the Architect, 2026-12-01)

**Inputs.** Two independent reviews: `A_lean.md` (lean structure) and `B_risk.md` (failure risk). They agree on almost everything. This file merges them into one change list for the critique (D) and then the developer's approval. Nothing is applied yet.

## The finding both reached
- **The volume is too high.** A worker is told to read about 530 k chars, roughly 130 k tokens, before its first file: `.clinerules` in full (340 k), `EDITOR_INDEX.md` (169 k) and its packet (23 k).
- **The problem is how the rules reach the worker, not the rules themselves.** Most past mistakes already have a good rule, but:
  - after a compaction only the brief and the tracker are re-read;
  - seven standing Unity rules live in the per-round section, which the Architect replaces at every brief;
  - five rules contradict each other;
  - several lessons sit only in memory or in a kit's `checks.md`.
- **The hand-written tree has drifted.** 76 code files are missing from it and 62 lines are cut off mid-sentence.
- **The token rule is broken without anyone noticing.** `SearchUI.uss` defines its own `rgba` palette, and `ThemeTokenGuardTests` never scans WallTime's `TimeControl.uss`.

## The target shape
| Layer | What | Size | Loaded |
|---|---|---|---|
| `CLAUDE.md` | P1-P9 principles + S1-S12 standing rules, one line each with a pointer to its home | ≤ 8 k | automatically, in every session and subagent, and again after compaction |
| Role packet | Architect or worker: the full rule map (one line per rule home, skill, hook, script) + the role's own steps | Architect ≤ 25 k, worker ≤ 20 k | read first |
| Core rules | `.clinerules` 00, 10 (principles only, the tree removed), 20, 30, 40 (core only), 60 | together ≤ 35 k | read in full by both roles |
| Generated context | `tools/ctx.py <Domain>` from disk: the path to the root with siblings, the domain's subtree with one-line descriptions, the lower domains it may reference, the asmdef level table, its EditorIndex nodes, the `--ts-*` token names, its guide / kit / decision sheet (from `DOMAINS.md`) | 25-40 k | read at the start of every round, for the round's domain(s) |
| Skills | procedures read on demand | — | when the task needs them |
| Hooks + guards | the mechanical standing rules | — | always on |

**Always-read budget:** a worker reads ≤ 55 k of rules (about 14 k tokens) plus 25-40 k of its domain's generated context. That is about a fifth of today. The Architect reads ≤ 65 k plus the generated context of the block it reviews. `ctx.py --budget` fails when a layer grows past its cap.

**Structure knowledge is never cut.** Every worker still reads the structure from its domain up to the root, the levels, its Editor nodes and the tokens. Before creating anything it runs `ctx.py --find <words>`, which searches every file name and description in the project. What changes is that this comes generated from disk, so it cannot drift, instead of from a 207 k hand-written tree.

## The change list
### Do first, whatever else is decided
1. **Fix the contradictions:**
   - AskUserQuestion is gone everywhere: questions go in plain chat;
   - `get_test_job` is never polled during a run;
   - Unity tests never run in a worktree;
   - no `git push` in a brief's GATE;
   - one table of run times, in `40`;
   - the Editor index source is the JSON;
   - the worker packet names `30-ui-content.md`.
2. **Move the seven standing Unity rules out of the round section** into the worker packet's standing part. The round section then holds only the round: its goal, its build list, its gates and its out-of-scope.
3. **Give every lesson that has no rule a home:**
   - commit by pathspec while a builder works;
   - USS urls are absolute;
   - no large test asset in a runtime `Resources/`;
   - keys are never shown in chat;
   - the token homes;
   - Style is design, Audience is content;
   - credits and licences are warnings until publishing.

### The new pieces
4. **`CLAUDE.md`** (≤ 8 k): the principles and standing rules that must survive compaction, each one line with a pointer. The worker packet's line "I don't have CLAUDE.md in this project" is removed.
5. **`tools/ctx.py`** replaces `10` §5's tree and the "read EDITOR_INDEX in full" instruction:
   - modes `<Domain>`, `--find`, `--tree`, `--check` and `--budget`;
   - a file's description lives in its header comment; folders and non-code files go in `notes.tsv`;
   - `--check` fails on a file without a description;
   - `DOMAINS.md` maps each domain to its guide, kit, decision sheet, Lab files and token sheets.
6. **The PreToolUse guard** (about 80 lines of Python plus permission deny rules) blocks:
   - `git add -A`, `--all`, `.` and `commit -a`;
   - a commit without `-- <paths>` while a builder is on the branch;
   - checkout, switch, reset, stash or merge while Unity.exe runs (it still allows `checkout -- <file>`);
   - reading `.secrets/`, `.env` or `keys.local.js`;
   - `get_test_job` while a run is open;
   - FULL or a build under 3 GB free.
7. **EditMode guards with allow-lists that can only shrink:**
   - `TokenUsageGuardTests`: every runtime `.uss` found automatically, no colour or size literals outside the theme and token sheets, no literal C# colour constants;
   - no `url("../`;
   - no file over 5 MB in a runtime `Resources/`.
8. **Scripts:**
   - `tools/wait_testrun.sh`: waits for the end line, copies `TestResults.xml`, lists every failure past the 25 cap;
   - `tools/round_check.py`: before every report and commit, checks for strays, keys in the staged diff, relative urls, pointers to missing files, and the budget.
9. **Skills** (`.claude/skills/`) for the procedures:
   - `unity-test-run`;
   - `unity-playmode-fixture`;
   - `visual-check`;
   - `device-build-and-session`;
   - `lab-round-and-publish`;
   - `kit-making`;
   - `domain-close`;
   - `guidelines-review`.
   
   `proj_guides/skills` moves there, and "read `_Skills_Index.md` every session" goes.

### What shrinks or goes
10. **`40-testing`** goes from 54 k to a core of about 7 k (the tiers, the gates, one owner per check, real input, precise tests, the run-times table, the 4 visual formats, the quarantine). The rest moves into the skills.
11. **`10-structure`** goes from 220 k to its principles (§1, about 12 k). The tree is generated (5), and §3's stage plan and §6's repeated notes go.
12. **Deleted:**
    - `50` §5.2-5.4 (the Cline-era tool names, `edit_file.py`, "run EditMode + PlayMode after every edit");
    - the uGUI/TMP code samples in `40` 4.5;
    - the dated paragraphs in the Architect packet;
    - `__AI_models.md`, which is archived.
13. **One home per rule.** PLAN/ACT, the evidence rule and the final report's shape live in the worker packet only. The stale-build and InitTestScene texts keep one copy each.
14. **Obsolete memories are deleted:**
    - `prototype-only-for-now`;
    - `focus-on-ai-guide-domain`;
    - `architect-no-closing-askuserquestion`;
    - the popup clause of night mode.

### What stays exactly
- the learning summaries;
- plan, then act;
- explicit staging;
- one heavy process at a time;
- no secrets printed;
- questions in plain chat;
- the Architect verifies on disk;
- the 3+3 options analysis, for a new owner or a new pattern.

## What the developer may dislike (asked in chat before applying)
- **The browsable tree goes.** `ctx.py --tree` prints it, generated.
- **Workers no longer read `EDITOR_INDEX.md` in full.** They get their domain's nodes from `ctx.py`, plus `--find` over every node.
- **`40-testing` becomes a core plus skills.** A worker reads a procedure only when its task needs it.
- **AskUserQuestion is no longer used as an alarm** when a worker needs the developer at the Unity Editor. The chat line plus the existing sound hook replace it.
- **`__AI_models.md` is archived.**
- **The 3+3 options analysis is kept only for new owners and new patterns,** not for every change.

## Order of work (each step can be reviewed alone)
1. Contradictions, the standing rules moved, the lessons homed (1-3).
2. `CLAUDE.md` (4).
3. `ctx.py`, `DOMAINS.md`, the descriptions, then `10` cut (5, 11).
4. Hooks and scripts (6, 8).
5. Guards in Unity, as a small Unity block (7).
6. `40` split into skills, then the deletions (9, 10, 12-14).
7. **The trial.** The next worker round runs on the new packets alone. The Architect compares its result with the old way.
