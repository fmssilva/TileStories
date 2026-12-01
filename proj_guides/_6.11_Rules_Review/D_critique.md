# 6.11 · D · Red-team critique of `C_merged.md` (2026-12-01)

**Scope.** I read C, A and B, the two packets, every `.clinerules` file (`10` §0-§4 and §6 in full, §5 sampled), the memory files C touches, `.claude/settings*.json`, `ThemeTokenGuardTests`, `LivingRoomDeviceBuildTests`, the `EDITOR_INDEX.md` head and `Theme.default.uss`. I changed no rule files.

**Overall.** The diagnosis is right: the volume is too high, the rules reach the worker badly and the hand-written tree has drifted. But the change list has four kinds of problem:
- it would be applied while M1 part 2 is running;
- it moves procedures that every Unity round needs into skills that only load if a trigger fires;
- its budgets do not add up;
- its deletions and hooks are coarse enough to lose rules and to block correct commands.

---

## 1. The five most serious problems

1. **The proposal is unsafe to apply now.**
   - The M1 builder is editing `.clinerules/10-structure.md` right now (it is uncommitted and modified in `git status`), and `__curr_plan_tracker.md` too.
   - After a compaction the builder re-reads the `## And now:` section. Change 2 moves the standing Unity rules out of that section. Done mid-round, that triggers the exact loss C diagnoses.
   - A root `CLAUDE.md` and any new hooks take effect in the running sessions: after a compaction, in any subagent the builder spawns, and for the Architect's own M1 commit. A `CLAUDE.md` that says "run `ctx.py`" before `ctx.py` exists misleads the builder.
   - Header-comment migration across 76+ `.cs` files means compiles under the builder's runs, and edits to files it owns.
2. **"Skills on demand" breaks the requirement that the system depends on rules, not briefs.**
   - Every Unity block writes PlayMode tests with real input, runs tests and takes captures. So `unity-test-run`, `unity-playmode-fixture` and `visual-check` are needed in every round. They are not occasional.
   - A trigger the model may skip is the weakest delivery for these rules. A skill's text also does not survive a compaction any better than a rule file does.
   - C also **drops A's `editor-rows` skill**. Today `_5.1` §0 reaches a worker only through the Architect's brief template ("REQUIRED READING… `_5.1` HOW TO USE + section 0"). That fails the "never miss the Editor tab" requirement.
3. **The budgets are inconsistent, and `40`-core at 7 k cannot hold the load-bearing test rules.**
   - C's own layers add up to more than its caps. Worker: 8 + 20 + 35 = 63 k, against a cap of 55 k. Architect: 8 + 25 + 35 = 68 k, against 65 k, and it must also read the worker packet to review against it and to write the round.
   - The items listed in §3 below need about 12 k of `40`-core (see §2.5).
   - A hard `--budget` fail creates the wrong incentive: an agent will cut rules to fit.
4. **`ctx.py` as specified does not yet replace the full read for the three things the developer named.**
   - **Structure:** `--find` is lexical. A's lower domains are printed as names only, yet the shared ground (Services, `Services/Ui/Shared`, LookKit, TestKit) is exactly where a helper hides under another name.
   - **Editor:** the slice is by owner. The owners (`map`, `play`, `screens`, `phones`, `editor`, `lab`) do not match the folders, and C does not include the index head's "Before you add an Editor row" 1-7 or the cell model (§1.4).
   - **Tokens:** names only. Each token's role line, the comment in `Theme.default.uss`, is what stops the wrong token being picked.
   - **Failure modes:** `--check` fails on day one, and there is no fallback when the script breaks.
   - **Order:** C deletes the tree in step 3, before the trial proves `ctx.py`.
5. **The hooks will falsely block correct commands, and an unattended agent stalls on a block.**
   - A naive `git add .` pattern blocks `git add .clinerules/…`, `.claude/…` and `.gitignore`.
   - "checkout or switch while Unity runs" blocks `git checkout -b unity/m2`. That is how every Unity block's branch is created, with Unity open.
   - Blocking `reset` blocks `git reset -- <paths>`, the repair for a mis-staged index (the 2b3ba52 incident).
   - "while a builder is on the branch" cannot be detected. No signal exists.
   - A crashed run leaves `[TestRun] started` with no `ended`. The `get_test_job` block then fires exactly during orphan healing, when the job status is needed.
   - "FULL under 3 GB": on this 16 GB PC, with Unity, VS Code and a browser open, that blocks the overnight FULL indefinitely.

   Separately, deleting `50` §5.2-5.4 wholesale loses "never switch off a tool's safety check" and the script-writing lessons.

---

## 2. Answers to the brief's questions

### 2.1 Lost knowledge (every real loss, with file and section)
| # | What | Where today | What C does | Consequence |
|---|---|---|---|---|
| L1 | Never switch off a tool's safety check (`safety_checks: false`); the brief's approval of an act is not approval to disable a guard | `50` §5.2 | Deleted with "§5.2-5.4" | **Real loss.** Also lost: "do not edit or trigger the alert hook" and "never repeat the same failing call" |
| L2 | Never rewrite a file from memory; re-read after an edit; keep the encoding; no inline `python -c` with nested quotes; scripts through Write, never heredocs with apostrophes | `50` §5.4; memory `bash-heredoc…` | Deleted. Item 3 does not list it | Real loss (B #40) |
| L3 | Composition / seam tests; a comment that claims an invariant is not one | `40` 4.2.1 | Not in C's `40`-core list | **Real loss.** The failure was found three times |
| L4 | No test may open a modal; use `EditorDecision.Responder`; a stalled call means "assume a dialog is open" | `40` 4.2.2 | Not in core; skill not named | A frozen MCP overnight |
| L5 | "Can the harness reach the state?" is the first step of the plan | `40` 4.1 | Not in C's core list (A kept 3 lines) | Plans built on unreachable states |
| L6 | A capture that shows another application is private: delete it | `40` 4.2.4, 4.5 | Not mentioned | Privacy |
| L7 | AssetDatabase refresh after editing an asset file | `40` 4.3 | Not mentioned | Stale-asset false greens |
| L8 | `test_names` is a JSON array (a comma-separated string runs 0 tests); zero failures, never a count; a total that did not move means a stale build | `40` 4.2, `00` Evidence | Only "gates"; detail goes to a skill | A silent false green |
| L9 | The SHARED GROUND definition; tag a new critical path `[Category("Core")]` | `40` 4.2 | "the tiers" only | Wrong tier decisions (the Architect's job) |
| L10 | Look first; a numbered falsifiable checklist; the design questions ("fills its frame", 10A.2b) | `40` 4.5 | Goes to `visual-check` | Every round with something visible needs it |
| L11 | Real input ignores focus; the fixed frame (never re-pinned); the demo-wall pins; visitor-state isolation (never PlayerPrefs); relative measures (`TapInReach`) | `40` 4.2.3 | Goes to `unity-playmode-fixture` | Needed in every Unity round, so trigger risk on every round |
| L12 | Measure text only while the element is on a panel (136 MB of warnings) | `40` 4.2.6 | Goes to the test-run skill | It is a **view-code** rule. A view writer never opens a test skill. Move it to `20` |
| L13 | Read `_5.1` HOW TO USE + the subject index when a round touches Editor rows | Architect §6 template only | No rule, and `editor-rows` dropped | Fails the Editor-tab requirement |
| L14 | The index head: "Before you add an Editor row" 1-7; the cell model §1.4 | `EDITOR_INDEX.md` head | Not in the `ctx.py` output spec | Rows in the wrong place; per-field overrides |
| L15 | Token roles and token homes (`Theme.default.asset` → generated USS, never edited by hand; `*Tokens.uss` sizes only; `TokenPx` in tests; a missing role is a proposal) | the USS comments; B G8 | "the token homes" in item 3, but `ctx.py` prints names only | Wrong-token or invented-token values |
| L16 | The planned levels of domains not yet born (Geo 6, Guide 9 … Feedback 14); "`Dev/` is intentional, not garbage" | `10` §4 | Item 11 keeps "§1 only". `ctx.py` reads asmdefs, which do not exist yet for those domains | M2+ domains get the wrong levels; a health review deletes galleries |
| L17 | The "why" notes in tree lines (e.g. `MarkerSymbols/` must stay under `Resources/`; the room scan sits in an Editor `Resources/`) | `10` §5 | "migrated once", with no loss check | Placement reasons vanish |
| L18 | Paid calls only when the brief names them; in the Unity phase the Lab's approved print and the decision sheet are the spec, and nothing is explored | brief only (B G10, G11) | Not in item 3 | Still depends on the brief |
| L19 | "If a rule and the code disagree, or two rules do, report it; never pick one silently" | B §5 #21; `00` Stop & Clarify | C rewrites C8 but adds no replacement | Silent picks |
| L20 | Sibling plan-file grep at finish | `60` 6.2 | Not mentioned in C (A keeps it) | Stale facts in other guides |

**Can a trigger be relied on?** No, not for `unity-playmode-fixture`.
- An agent writing a fixture thinks "write a test", not "open a skill".
- Skills are matched from a one-line description, and invoking one is optional.
- The tracker and the compaction re-read do not reload a skill.

**Rule:** a deterministic table in the worker packet, *round kind → must-read*:
- a Unity block reads `unity-test-run`, `unity-playmode-fixture` and `visual-check` at STEP 1;
- a round that touches Editor rows reads `editor-rows`;
- a device round reads `device-session`.

Real triggers are kept only for the rare ones: `kit-making`, `domain-close`, `guidelines-review`.

### 2.2 Generated structure (`ctx.py`)
- **Does a slice plus `--find` replace the whole tree?** Only with five additions:
  - a. `--find` searches each file's **whole** header block, plus its public type and member names (regex over `public|internal (static )?(class|struct|enum|interface|…)` and method signatures). Then `TokenPx`, `TapInReach` and `PathFor` are findable.
  - b. The shared-ground domains (Services, `Services/Ui`, LookKit, TestKit) are always printed **with descriptions**, not names only.
  - c. For Card, `--focus` must not depend on the brief. Default to descriptions for the folders the plan names, plus the public names everywhere.
  - d. The plan records the `--find` queries it ran. The Architect re-runs one with other words.
  - e. The maintenance `Code_Health_Review` stays the backstop for semantic duplicates.
- **Cross-domain duplicates under another name:** today's full read finds them only because a model skims 1,250 lines semantically. `--find` will not, without (a), (b) and (d).
- **The 76 missing descriptions.**
  - 970 of the 999 `.cs` files already have a comment before their first type (measured), so code is mostly covered. Their quality is uneven.
  - The real gap is non-code files (scenes, assets, JSON, media folders), which go to `notes.tsv`, a smaller hand-written list that can still drift.
  - **Who writes a description:** the creator of the file, in the same round.
  - **Enforcement:**
    - a cheap EditMode guard for `.cs`, `.uss` and `.uxml` headers, with a shrink-only allow-list, so it runs in every Feature tier as a rule;
    - `round_check` for `notes.tsv`.
  - **Start:** `--check` **warns** until a migration block seeds the descriptions, then fails.
  - **The migration:** its own small Unity block, with a **lossless check**. Every tree description must land in a header or `notes.tsv`; the 62 cut-off lines are rewritten and listed.
- **If `ctx.py` breaks:**
  - It becomes a single point of failure for structure knowledge.
  - It needs its own Python tests, run by `round_check`.
  - A failed `ctx.py` is a GATE item. The fallback is `--tree`, or Glob plus `10` §1, said in the report.
  - The folder-to-owner map (`time`, `map`, `play` …) lives in `DOMAINS.md`, and `round_check` checks its paths.
  - Build `ctx.py` **after** M1 step 4 moves `EditorIndex.json` into `PoiEditor/`. Its path comes from one place.
- **Keep `10` §5 until the trial passes.** Delete it in the commit after the trial, not in step 3.

### 2.3 `CLAUDE.md`
- **It loads everywhere, so every line must be true in every context.**
  - "Keep going on the recommendation; only a destructive act waits" and "S9: re-read the round section" are **round** rules. In the developer's own quick chats, they make Claude act instead of answer. Scope them: "In an Architect or worker session…".
  - "Pushing is the developer's" must not stop a developer chat that asks for a push. Say "agents never push unless the developer asks in that chat".
  - Unity-only principles (P3's `--ts-*`, P6) also reach Lab subagents. Add one line: "Lab rounds: the Lab's README sets the paths and tokens".
  - No machine paths (the Unity version, the instance id) in `CLAUDE.md`. They drift. Keep them in the packet's standing part.
- **The VS Code extension** (memory `developer-uses-vscode-extension-not-cli`):
  - Every setup step must be a file edit (`CLAUDE.md`, `.claude/settings*.json`, `.claude/skills/`), never `claude …` CLI commands or the CLI-only `/hooks` menu.
  - Hook edits take effect at the next conversation, so the developer restarts the chat after each hook change.
  - The trial must run **in the extension**, not in a terminal `claude -p`.
  - Note that `.claude/settings.local.json` is **tracked in git** and already holds the alert hooks. Put the new guards in the tracked `settings.json`, with one owner.
- **Delivery claims to verify, not assume:**
  - A says `CLAUDE.md` reaches `Explore` agents. Built-in read-only agents may skip `CLAUDE.md`.
  - Whether a subagent worker's own compaction reloads it.
  - Probe both in the trial: ask a subagent to quote S1, and force a `/compact`.
- **The conflict with `__AI_worker.md`** ("I don't have CLAUDE.md…, read them all") must be removed **in the same commit** that adds `CLAUDE.md`. Otherwise a worker reads both and double-loads. That commit can only land between rounds.
- **One home:** each P/S line is a one-line summary with a pointer, and the home wins on any difference. `round_check` verifies that every pointer resolves. Only the Architect edits `CLAUDE.md`.
- **Missed by both: the alarm.**
  - Workers run as **subagents**. The developer never sees their chat, and the `Notification` idle hook fires only for the main session.
  - So "a chat line plus the sound hook" reaches nobody when a worker needs Unity in front.
  - **Rule:** the Architect gives the a/b/c Unity placement per phase in "Your tasks now". A worker never waits on the developer: if a capture is impossible it finishes everything else, records the pending verification and says so in the report.
  - Also missed: the learning summaries of a subagent worker are invisible until the final report. Decide where they land (a report section is enough), so the developer's main teaching requirement is not silently dropped.

### 2.4 Hooks
| Guard | Verdict | Why / how |
|---|---|---|
| `git add -A` / `--all` / `:/` / `commit -a` / `-am` | **Keep** | Block `.` only as a whole word: `git add\s+(--\s+)?\.(\s\|$)`. Never block a path that starts with a dot. Cover `git -C <dir> add`. |
| Commit without `-- <paths>` | **Change** | Require it **always** for agent commits. There is no "builder on the branch" signal, so do not invent a lock file that can go stale. |
| checkout / switch / reset / stash / merge while Unity runs | **Change** | Block only commands that change the tree to another ref: `checkout <ref>`, `switch <ref>`, `reset --hard`, `stash`, `merge` that is not `--ff-only` of the current branch, `rebase`. **Allow** `checkout -b` / `switch -c`, `checkout -- <file>`, `reset [HEAD] -- <paths>`, `restore --staged`, `push . HEAD:master`. Unity detection through `tasklist` runs only for `git` commands. |
| Secrets | **Change** | Use `permissions.deny` (Read globs), not regexes over shell text. The pre-commit key scan (B A8) also covers the developer's own commits. |
| `get_test_job` while a run is open | **Change** | Block only if the open `started` line is younger than about 2 × the tier's run time. Name the override file in the message. Otherwise orphan healing is blocked. |
| FULL / build under 3 GB | **Drop as a hook** | Put a check-and-wait loop in `wait_testrun.py` or a `heavy_run` script. A block cannot wait, and an unattended agent either loops (spending tokens) or stops. |
| **New:** `run_tests` with a string `test_names` | **Add** | Reject a comma-separated string, because it silently runs 0 tests (L8). Cheap and exact. |

- **Engineering:**
  - One Python dispatcher. A narrow matcher (`Bash|PowerShell|mcp__UnityMCP__get_test_job|mcp__UnityMCP__run_tests`), with an early exit for anything else.
  - **Fail open:** an exception exits 1 (non-blocking), never 2.
  - Every block is logged to the scratchpad for the trial.
  - Call `py -3` or the full path, not `python`, which can hit the Microsoft Store alias.
  - On Windows each synchronous Python start costs about 100-300 ms, not 50 ms. On top of that, an asynchronous `alert.ps1` PowerShell process already runs after *every* tool call.
  - The existing `PreToolUse` matcher `AskUserQuestion` becomes dead config.
- **Maintenance cost:** low only if the regex list stays a small table with one test file of real command strings (the false-block cases above included).

### 2.5 Budgets
- **What a Unity block's worker really reads** (honest figure):

  | Item | Size |
  |---|---|
  | `CLAUDE.md` | ≤ 8 k |
  | Worker packet (standing part ≈ 4 k included) | ≤ 18 k |
  | Core `.clinerules` | ≤ 40 k |
  | **Always-read subtotal** | **≈ 66 k** |
  | Generated context (with shared-ground descriptions, the index head, token roles) | ≤ 45 k |
  | Round-kind must-reads (test-run, fixture, visual) | ≈ 30 k |
  | The `DOMAINS.md` row's sheet and kit | 15-30 k |
  | **Total** | **≈ 155-170 k (≈ 40 k tokens)** |

  That is about a third of today's 530 k: still a large gain, and true.
- **The core `.clinerules` ≤ 40 k, file by file:**

  | File | Size | What it holds |
  |---|---|---|
  | `00` | ≈ 6 k | |
  | `10` | ≈ 9 k | §1 + the level table with the planned slots |
  | `20` | ≈ 6 k | + measure text on a panel; + the file header line |
  | `30` | ≈ 4 k | + token homes; contrast 4.5:1 / 3:1 and 44 px |
  | `40` | ≈ 12 k | |
  | `60` | ≈ 3 k | |

- **Architect:** ≈ 86 k always (`CLAUDE.md` 8 + its packet 20 + the worker packet 18 + core 40), plus the reviewed block's generated context.
- **`--budget` warns.** Only the Architect may raise a cap, in the commit that does it.
- **What is load-bearing in `40` (47-55 k) and must stay in `40`-core:** L3-L10, the tiers with SHARED GROUND and the Core tag, the quarantine, precise tests (4.2.4b), and "test wrong or logic wrong, three fixes".
- **What can go to skills:** the run-times table, the MCP quirks, the batch fallback, the orphan healing, the watcher recipe, the a/b/c wording, the gallery recipes, edit-mode parity, the device protocol.

### 2.6 Order of work and the trial
**Safe now, while M1 part 2 runs:**
- change 14 (memory cleanup): the obsolete index lines are loaded into every worker today, and `prototype-only-for-now` is actively wrong;
- the Architect's own packet;
- drafts kept inside `_6.11/`: `CLAUDE.md`, the packets, the `40` core;
- `tools/ctx.py`, written but not referenced by any rule yet. It is outside `Assets/`, so nothing compiles.

**After the M1 part 2 report is reviewed and committed, before the M2 brief:**
- changes 1-4 and 9-13, as one rules commit;
- the hooks, in the tracked `settings.json`, followed by a new conversation.

**As a small Unity block (or M2's first block, shared ground, CORE):**
- the guards (7);
- the description migration.

**Trial design.**
- **A/B on the plan, with no Unity.**
  - Replay the STEP 1 PLAN of a past block (M1 part 1's WallTime step) twice: once on the old rules, once on the new.
  - Then the first real M2 round runs on the new set.
- **Measure:**
  - characters read before the first edit;
  - pieces placed outside the plan's folder or index node;
  - duplicates: for each new type, the Architect's `--find` with different words, plus a grep;
  - new literals (the token guard) and new allow-list lines;
  - Editor rows on the right node;
  - Skill invocations against the round-kind table;
  - hook blocks and false blocks (from the log);
  - `get_test_job` calls during runs (`TestRunRecorder` focus gains);
  - behaviour after a forced `/compact` (are S1-S5 still obeyed?);
  - whether a subagent can quote `CLAUDE.md`;
  - rework count at review, against M0b, M0c and M1.
- **Pass:** no rise in misplacements, duplicates or literals, and no false block that stalled work. Only then delete `10` §5.

### 2.7 Missed by both reviewers
- **The existing owners already do part of item 7.**
  - `ThemeTokenGuardTests` misses `TimeControl.uss` because its `Components()` is a **hand-written list**. Fix that owner (discover every `.uss` under `RuntimeRoots` and Apps, and add the literal ban) rather than add a parallel `TokenUsageGuardTests`.
  - `LivingRoomDeviceBuildTests` already checks for "no shipped Resources file over 8 MB" for the app. Generalise it into TestKit with one threshold, rather than add a 5 MB second check.
  - Both follow "one owner per check".
- **More contradictions** that C's item 1 omits:
  - `00` "halt immediately", and worker 1.7c and 2.5 "STOP and wait";
  - BLOCK vs FEATURE naming, and BLOCK as the "EditMode half" (`40`) vs "full EditMode always" (Architect §4);
  - `git add` then `commit -m` in Architect §4 **and** `60` 6.4, which contradicts the pathspec lesson;
  - Architect §6.7 ("developer's `/clear`, never SendMessage") vs the worker packet ("run by the Architect as a subagent");
  - `40` 4.2 "What gets a unit test" vs "every option is tested";
  - `00` "Defaults judged in the real scene" vs "the Lab print is the spec";
  - `50` 5.1 redirect to `__out.txt` at the root vs keeping scratch files out of the repo;
  - `40` 4.2.5's exception, "a short front run may use `get_test_job` with `wait_timeout`". Drop it.
- **Memory hygiene beyond the four files:**
  - `look-for-safe-parallel-work` still recommends "FULL on a git worktree" (Lab-era), which contradicts "no worktree for Unity work";
  - `stage-only-the-rounds-paths` lists Lab paths as the ones to stage.

  Both index lines reach workers. Scope them to "Lab".
- **`wait_testrun`:**
  - write it in Python like the other tools, not `.sh`;
  - fail loudly on a total of 0 tests;
  - start it with `run_in_background`, never under Monitor (memory `long-test-loops-not-under-monitor`). That one line is all that survives of the dropped `long-runs` content, and it belongs in `unity-test-run`.
- **The pointer churn:** moving `proj_guides/skills/` breaks the references in the domain guides, the handoff and the kits. Run the `round_check` pointer check in the same commit.

---

## 3. Verdict per change
| # | Change | Verdict | How |
|---|---|---|---|
| 1 | Fix the contradictions | **Change** | Add the eight from §2.7. Architect packet now; the rest between rounds |
| 2 | The standing Unity rules into the packet | **Keep** | Between rounds only. Machine paths in the packet's standing part, not in `CLAUDE.md` |
| 3 | Home the lessons | **Change** | Add L1, L2, L6, L8, L12, L18, L19 |
| 4 | `CLAUDE.md` | **Change** | Lines scoped by role; developer-chat-safe push wording; no machine paths; pointers checked; same commit as the packet edit; delivery probed in the trial |
| 5 | `ctx.py` | **Change** | Whole header block plus public names for `--find`; shared ground with descriptions; index head + cell model; token roles; `--check` warns until the migration; tests and a GATE fallback; built after the M1 EditorIndex move |
| 6 | PreToolUse guard | **Change** | Per the §2.4 table: precise regexes, commit always with `--`, allow-lists, age cutoff, the memory block dropped, a `test_names` check added, fail open, log every block |
| 7 | EditMode guards | **Change** | Extend `ThemeTokenGuardTests` and generalise `LivingRoomDeviceBuildTests`; a new test only for `url("../`; their own Unity block |
| 8 | Scripts | **Keep** | `wait_testrun` in Python, fail on 0 tests, background only. `round_check` with warn and fail levels |
| 9 | Skills | **Change** | A round-kind → must-read table in the packet; `editor-rows` restored; triggers only for the rare skills |
| 10 | `40` to a core plus skills | **Change** | A core of about 12 k (the §2.5 list); measure-on-panel to `20`; recipes to skills |
| 11 | `10` cut | **Change** | Keep §1 + the level table with the planned slots + the `Dev/` line. Delete §5 only after the lossless migration and the trial; §6's delete affordance to `_5.1` |
| 12 | Deletions | **Change** | Keep L1 and L2 from `50`; reword 5.1. The snippets, `__AI_models.md` and the dated paragraphs go as proposed |
| 13 | One home per rule | **Keep** | Evidence (stale build) stays in `00`, which both roles read, not in the worker packet only |
| 14 | Obsolete memories | **Keep** | Move to step 0 (safe now); also scope the two Lab-era memories |

## 4. "Must not lose" items the proposal does not protect
1. L1, never disabling a tool's safety check.
2. L2, safe editing and scripting.
3. L3, seam tests and comment-claimed invariants.
4. L4, no modals in tests.
5. L5, harness reach.
6. L6, private captures deleted.
7. L7, asset refresh.
8. L8, the `test_names` array, zero failures and the stale-build signal.
9. L9, shared ground and the Core tag.
10. L10, look first and the falsifiable design checklist.
11. L11, the PlayMode fixture rules as a per-round must-read.
12. L12, measure text only on a panel (move it to `20`).
13. L13 and L14, the Editor tab: `_5.1` reading by rule, the index head and the cell model in `ctx.py`.
14. L15, token roles and homes.
15. L16, the planned assembly levels and `Dev/` intentional.
16. L17, a lossless tree migration.
17. L18, paid calls; Lab print = spec.
18. L19, report rule conflicts.
19. L20, the sibling plan-file grep.
20. A Unity placement channel for subagent workers, and where their learning summaries land.

## 5. Corrected budget
| Layer | C | Corrected |
|---|---|---|
| `CLAUDE.md` | ≤ 8 k | ≤ 8 k |
| Worker packet | ≤ 20 k | ≤ 18 k (with the standing Unity part and the round-kind table) |
| Architect packet | ≤ 25 k | ≤ 20 k |
| Core `.clinerules` | ≤ 35 k (`40` at 7 k) | ≤ 40 k (`40` at about 12 k) |
| **Worker always-read** | "≤ 55 k" (really 63 k) | **≈ 66 k** |
| **Architect always-read** | "≤ 65 k" (really 68 k, + the worker packet) | **≈ 86 k** |
| Generated context | 25-40 k | ≤ 45 k |
| Round-kind must-reads | not counted | ≈ 30 k for a Unity block |
| Enforcement | `--budget` fails | `--budget` warns; the Architect raises a cap explicitly |
