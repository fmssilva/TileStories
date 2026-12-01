# B · The rule system through the failure-risk lens

A proposal: no rule file was edited. **L** = load-bearing, **P** = procedural (a skill or on-demand), **J** = junk (obsolete,
repeated or contradictory). Sources: memory = `~/.claude/projects/.../memory/<file>`; diary = `proj_guides/__night_diary.md`;
merge = `proj_guides/_4.2_Lab_Merge_Plan.md` (item number).

## 0. Verdict

1. **Most of the old failures already have a good rule.** The risk is in how the rule reaches the worker:
   - Workers are told to read about 340 k chars of `.clinerules`, plus `EDITOR_INDEX.md` (169 k) and their domain material.
   - After a compaction they re-read only the brief and the tracker (`00-process` §1). The rules read at the start are then
     summarised away.
2. **Seven standing Unity rules live in the per-round `## And now:` section** of `__AI_worker.md`, which the Architect replaces at
   every brief. They are lost at the next swap:
   - checkout with Unity open;
   - chaining TestRunnerApi;
   - TestResults.xml;
   - the restart procedure;
   - one heavy run at a time;
   - MCP-only;
   - the developer's facts (app id, the tablet, Thursdays).
3. **The rule files contradict each other in five places that cause real failures:**
   - stalls on AskUserQuestion;
   - polling `get_test_job`;
   - worktrees for Unity runs;
   - pushing;
   - tier budgets.

   An agent obeys whichever rule it read last.
4. **Three recent mistakes have no rule a worker reads:**
   - the Architect's commit sweeping the builder's staged index;
   - relative USS paths breaking after a move;
   - a 305 MB test model in a runtime `Resources/` folder.

   Two principles are also missing from the core: token homes, and Style vs Audience.
5. **The cheapest robust fix** has four parts:
   - a short, auto-loaded core (`CLAUDE.md`, under 100 lines). It survives compaction and reaches every subagent.
   - four EditMode guards and one hook. They remove whole failure classes.
   - generated structure slices per domain;
   - skills for the procedures.

## 1. The lesson ledger: real mistakes and the rule that prevents each

"Reads?" asks whether a worker meets the rule at the moment it matters.

| # | Mistake (what happened) | Source | Rule today, where | Reads? | Proposal |
|---|---|---|---|---|---|
| 1 | Relative `url("../...")` in `About.uss` broke after the M0b move: 9 FULL reds | diary "M0b merged"; commit 8aef53f | only `_6.2_M0b_Move_Map/checks.md` (a one-off kit) | no | Guard A3b. One line in the core |
| 2 | `git add -A` swept other work into round 17c, which was pushed | memory stage-only-the-rounds-paths | `60` 6.4; Architect §4 | yes | Hook A2 (the deny rule) |
| 3 | The Architect's `git add + commit` committed the builder's staged renames; 2b3ba52 does not compile alone | diary "M0c merged"; memory stage-only | **none in the packets.** Architect §4 still says `git add`, then `git commit -m` | no | `git commit -m "..." -- <paths>` in `60` 6.4 and Architect §4. Hook A2 |
| 4 | `git checkout master` with Unity open: the old tree came back under the Editor, plus CRLF noise | memory never-checkout; diary | Architect §4. For the worker: only in `And now` (swapped out) | at risk | Core line. Hook A2 |
| 5 | A chained `TestRunnerApi` raised a "save Untitled" modal and froze MCP | memory never-chain-testrunnerapi | only in `And now` | at risk | Core line. Test-run skill |
| 6 | `get_test_job` polls raised Unity about 10 times per run | memory mcp-get-test-job-focus-nudge | `40` 4.2.3 / 4.2.5. **Contradicted** by `40` §4.2 "Preferred path" (steps 2-3) and `60` 6.1 ("`run_tests` + `get_test_job`") | contradicted | Delete both stale lines. Hook A2 (get_test_job during a run) |
| 7 | 25-failure cap; the full list is in TestResults.xml, which the next run overwrites | memory full-failure-list | `40` §4.2 says "re-run past the 25th" (the worse path); XML only in `And now` | partly | Test-run skill: copy the XML after every run |
| 8 | Two heavy runs at once froze the 16 GB PC twice | memory look-for-safe-parallel | `40` §4.2 (no worktree, > 3 GB free). **Contradicted** by Architect §4 ("CORE or FULL then runs on a `git worktree` of `master`") | contradicted | Delete the worktree line from Architect §4. Keep one home |
| 9 | One compile error left stale assemblies: counts froze, "green" | `00` Evidence | `00` Evidence, `40` 4.2.5, `60` 6.1 (three copies) | yes | Keep one home (`00` Evidence); the others point to it |
| 10 | A compile during a run destroyed it: orphan job, InitTestScene leftovers | `40` 4.2.5 | `40` 4.2.5 | yes | Core line; details in the skill |
| 11 | A native dialog froze the MCP bridge | memory unity-mcp-editornotice | `40` 4.2.2; `_5.1` "Popups" | yes | Keep |
| 12 | Tests passed only with Unity focused, or at one lucky window size | `40` 4.2.3 | `40` 4.2.3; `FixedFrameForTheRun` | yes | Keep (writing PlayMode tests) |
| 13 | A "dark" picked by hand coloured a test | `40` 4.2.3 | `VisitorStateIsolationTests` (automated) | n/a | Keep, 1 line |
| 14 | One session's Editor log grew to 823 MB | `40` 4.2.6 | `40` 4.2.6; DevLog | yes | Keep, 2 lines |
| 15 | Renders in Assets/; InitTestScene leftovers | `40` 4.2.4 | `TestEvidenceRuleTests` (automated). Also stated in `10` §4, `40` 4.2.4 and 4.2.5 | yes | One line |
| 16 | A visual check said "correct", but the subject was drawn at a fifth of its stage (10A.2b) | `40` 4.5 | `40` 4.5 | yes | Keep |
| 17 | Composition was never tested (filter tray, synonyms; three audits) | `40` 4.2.1 | `40` 4.2.1 | yes | Keep, compressed |
| 18 | The harness could not reach the state: roll was zeroed in the mock | `40` 4.1 | `40` 4.1 | yes | Keep 3 lines; drop the rest of 4.1 |
| 19 | An Editor preview never called the real `Initialise` | `40` 4.4.1 | `40` 4.4.1 | yes | Keep, on demand |
| 20 | Popup buttons did not do what their labels said | memory popup-buttons | `_5.1` "Popups" (indexed) | on demand | Keep. Core line: "one test per button" |
| 21 | Editor messages named ids | memory editor-messages | `_5.1`; `MessagesNameRowsNotKeysTests` (automated) | yes | Keep |
| 22 | Guide text named LivingRoom's POIs | memory editor-guide-text | `00` Framework Completeness; `_5.1` | yes | Keep |
| 23 | Per-field "Override" buttons | memory editor-fast-no-per-field-clicks | Lab `EDITOR_INDEX.md`, `_6.1` README; not in `.clinerules` or `_5.1` §0 | buried (169 k) | Core line. `_5.1` §0 subject "Editor principles" |
| 24 | A summary table above the accordions (P6.2v) | memory editor-edit-in-place | `EDITOR_INDEX.md` §0.1 rule 4 | buried | Same |
| 25 | Texts placed by key prefix, not on their element (three times) | memory editor-texts-on-their-ui-element | memory; `EDITOR_INDEX.md` | buried | Same |
| 26 | Type buckets (one Library tab, one Languages tab) | memory domain-centric-lowest-owner | `10` §1.4 (folders only); `EDITOR_INDEX.md` | partly | Core: "lowest common owner, promoted never copied" |
| 27 | Robotic tour words ("Now the story.") | memory guide-words-warm | **memory only** (and `_3.4` study) | no | One line in the Guide domain guide / kit `_6.10` (M5) |
| 28 | "Chalk lines: For Fun" mixed Style with Audience | memory style-is-design-audience-is-content | Lab README, `EDITOR_INDEX.md` | no (Unity) | Core principle (M2 builds profiles and the scope bar) |
| 29 | Duplicated mechanisms (360 / Then & now / 3D written twice; the two finders) | merge §1, items 159-169; `20` | `20` "Prove it isn't already built"; `00` structure-map search; the Lab's `reuse` ratchet. **Unity has no guard** | yes | Structure slices A4. Core line |
| 30 | Hard-coded colours and values (the Lab counted 776 literals in 40 files) | merge P3 (ratchet 776 → 0) | `30` "No hardcoded visual values" (vague: names no token home); Architect §2. In Unity, `ThemeTokenGuardTests` covers only card, search and zoom, and the colour ban only `CardTokens.uss`. Today `SearchUI.uss` has its own `rgba` palette, `ZoomControlView.uss` has literals, `MarkerClusterView` has literal colours, and `TimeControl.uss` (WallTime) is not scanned at all | partly | Core token line. Guard A3a |
| 31 | A 305 MB room scan in a runtime `Resources/` folder went into the `.apk` | diary "M1 part 1" | only the file's own line in the `10` tree | no | Guard A3c. Core line |
| 32 | Three API keys shown in a chat (all replaced) | `__Services_And_Keys.md` §"Gemini, Azure..." | `__Services_And_Keys.md`; Lab README. **No core rule** | no | Core line. Hook A2 (deny reads). Pre-commit scan A8 |
| 33 | Test-tier creep: Lab rounds of 4-4.7 h; "touches core, so CORE" | memory lab-tests-must-stay-short | `40` §4.2 tiers. **Budgets disagree:** CORE ~10.9 min (`40`), ≤ 15 (`_6.0` §6), ~30 (Architect §4); FULL ~60 / ≤ 90 / ~90 | contradicted | One table in `40`; the others point to it |
| 34 | FULL tracked by date, missed for 14 blocks | memory; `40` | `40` §4.2; Architect §4 | yes | Keep |
| 35 | Questions the developer could not answer ("who is a Tour lover?") | memory questions-explain-the-feature-first | **memory only.** `60` 6.4 asks only for "a recommended option" | no | Core line |
| 36 | AskUserQuestion popups stalled work while the developer was away | memory continuous-autonomous-mode | `60` 6.4 (no popup). **Contradicted** by `40` 4.2.5 ("with the AskUserQuestion tool... Pronto / Espera"), `50` 5.2 ("A real decision goes through AskUserQuestion"), worker 1.7 c ("STOP and wait for my answer") and 2.5 ("STOP with one AskUserQuestion") | contradicted | Delete all four |
| 37 | A builder stopped on a hung walk; the Architect waited about 7 h | memory lab-tests-must-stay-short | memory only | no | Skill: long runs (time limits, watchdog) |
| 38 | A Monitor expired and a loop stayed alive; two loops at once | memory long-test-loops-not-under-monitor | memory only | no | Same skill |
| 39 | Worktree removal hung for 80 min; a path past 260 chars broke a build | memory long-test-loops | memory only | no | Same skill (Lab) |
| 40 | Bash heredocs with apostrophes fail | memory bash-heredoc-apostrophes | memory only; `50` 5.4 (Cline wording) | no | One core line |
| 41 | A summary claimed files were missing, then they were found elsewhere | worker 1.2 | worker 1.2; `00` Evidence | yes | Keep |
| 42 | Guides grew into logs | `00` "version 0" | `00`; `_5.1` "How to update" | yes | Keep; lint in A5 |
| 43 | Quarantined or demo-wall tests "fixed" by editing content | `40` quarantine; 4.2.3 | `40` | yes | Keep |
| 44 | SDF font atlases dirtied by TMP | Architect GATE template | Architect §6 template | stale? | The atlases became static (commit 6db17e5; `10` "static atlases only"). Verify, then drop the GATE item |
| 45 | Paid generation without asking | memory render-guide-voice-lines, prototype-media-drafts-only | brief "Out: paid calls" only | brief | Core line: paid calls only when the brief names them |

## 2. Every rule, classified

### `.clinerules/00-process.md`

| Section | Class | Note |
|---|---|---|
| §1 Roles, PLAN / ACT order | L | Keep |
| §1 "Skills: read `_Skills_Index.md` every session" | P | Real Claude skills trigger by description (A6) |
| §1 After compaction, re-read brief + tracker | L | Add "and `CLAUDE.md` is always loaded" (A1) |
| §1 Delegating to subagents | P | Keep two lines in the core: "Unity has one owner" and "a subagent's report is input, not proof". The rest goes to `skills/Subagents.md` |
| §2 Academic reference / no shims | L | Keep |
| §2 Patience over speed | J | A slogan; Evidence covers it |
| §2 Stop & Clarify "halt immediately" | J as worded | Conflicts with continuous mode. Rewrite: "flag it, take the recommended option, report it; stop only for a real trade-off the guides do not settle" |
| §2 Framework completeness (option / fixed rule / dropped) | L | Keep. Add Style vs Audience (#28) |
| §2 Configured in the Editor | L | Keep |
| §2 Define, assign, place | L | Keep |
| §2 Unity's normal way of working | L | Keep |
| §2 Defaults judged in the real scene | L, stale | Rewrite for the Unity phase: "the Lab's approved print and decision sheet are the spec; the device confirms; nothing is explored in Unity" (today only in the M1 brief) |
| §2 Real fixtures, one home | L | Keep the rule. The `ReferenceCard` API detail goes to the Card guide |
| §2 Two maps before every plan | L | Keep. The `EditorIndex.json` path changes at M1 step 4: give it one home (A7) |
| §2 Version 0, never a log | L | Keep, 4 lines |
| §2 Structure map, "one line per file" | L | Delivery changes (A4) |
| §2 Evidence Discipline | L | The single home for "a status word is not evidence" |
| §3 PLAN MODE 1-5 | J (repeat) | The worker packet STEP 1 says the same. Keep one home and point to it |
| §3 "3 structural + 3 implementation options" | P | Only when the brief or kit has not decided. Kits already fix WHERE (`_6.x` README "Where each file goes") |
| §3 ACT build → compile → look → test | L | Keep (the one home; the packet and `40` 4.5 point here) |
| §3 Teach as you go | L | Standing |

### `.clinerules/10-structure.md` (220 k)

| Section | Class | Note |
|---|---|---|
| §0 How to edit | L | 3 lines |
| §1.1-§1.6 Principles | **L, the core of structure knowledge** | Keep all of it; fix the pointer to `verdict_structure.md` (a plan input) |
| §2 How to read | J (repeat of §1) | Merge into §1 |
| §3 Stage-by-stage construction | J | Obsolete ("UI/Screen/Cards", "Circuits"…); `_6.0` §4 replaced it |
| §4 config.json facts | J soon | M1 deletes config.json |
| §4 Dev/ is intentional; assemblies by level | L | Keep |
| §4 TestEvidence, InitTestScene | J (repeat) | Guarded by `TestEvidenceRuleTests` |
| §5 The tree (about 1,250 lines) | L as knowledge, risky as delivery | 60 committed WallTime files are summarised per folder (`Rules/ -- the kit's 15 pure rules…`), which works; the rest is per file. Generate it and slice it (A4) |
| §5 root line "proj_guides/ -- (_0_work_plan.md, _2.1 through _2.6…)" | J | Obsolete |
| §6 Notes for future edits | J | Repeats §0 and `60` 6.3. The POI-Editor delete-button line belongs in `_5.1` |

### `.clinerules/20-code-quality.md`

| Rule | Class | Note |
|---|---|---|
| MonoBehaviours thin | L | |
| Configuration is data | L | |
| No god class + Session gravity | L | Compress to 3 lines (the `WallSession` split proves it matters) |
| Prefer duplication over fragile abstraction | L | Add: "similar-looking code may repeat; a *mechanism* never" (it reads as if it conflicts with the next rule) |
| (i) popup trap | P | Move to `_5.1` "Popups". Its text calls `HelpInfoPopup` "planned", but it exists |
| Use what Unity gives you | L | |
| Prove it isn't already built | **L (top)** | |
| No speculative code | L | Add: "options decided in the Lab are not speculative" |
| Developer-only never reaches the app | L | Fix the path: `AppShell/Editor/Build/DevFeatureBuildGuard.cs` |
| Names; C# naming "pick one convention" | L-light / J | Name the convention once, or drop the line |
| One comment per method; inline why | L-light | Add "one header line per file" (it feeds A4) |
| ASCII only + visitor-language exception | L | |
| Logging minimal + DevLog | L | |
| Assert, don't log | L | |
| §2.2 Errors "use MCP to confirm" | J | Repeats `40` 4.2.5 and `60` 6.1 |

### `.clinerules/30-ui-content.md`

| Rule | Class | Note |
|---|---|---|
| No hardcoded visual values | L, **too vague** | Name the homes (§5 item 8) |
| No hardcoded strings | L | |
| Focal point, earns its place, no templates, progressive disclosure | L (quality) | 4 lines; the Lab prints now carry most of it |
| Accessibility | L | |
| Works without the camera | L | |

### `.clinerules/40-testing.md` (55 k)

| Section | Class | Note |
|---|---|---|
| Intro | J | |
| 4.1 Tiers A-D | L 3 lines + J | Keep "can the harness reach the state?" and the use of each tier in 4 lines. "Build the mock first" is done (`MockLocalizationProvider`) |
| 4.2 "What gets a unit test" filter | J | Contradicts the project: every option is tested; layouts are pinned in PlayMode |
| 4.2 "Preferred path" with `get_test_job` | J | Contradicts 4.2.5 (#6) |
| Zero failures, never counts | L | |
| Tiers BLOCK / CORE / FULL, shared ground, quarantine | L | One home for tiers and budgets. Rename BLOCK to Feature to match `_6.0` and the briefs |
| RUN TIMES, `assembly_names`, `test_names` JSON, `group_names`, 25-cap, MEASUREMENTS, `[Explicit]`, review-phase CardSmoke | P | Test-run skill |
| Batch-mode fallback | P | Skill appendix |
| "Test wrong or logic wrong; three fixes" | L | |
| 4.2.1 Composition; comment ≠ invariant | L | Compress to 4 lines |
| 4.2.2 Modals | L (rule) / P (details) | |
| 4.2.3 Focus settings, drag ≠ stack distance, rerun is not a finish, pinned frame, demo-wall pins, visitor state, measure relative, no windows left | L when writing PlayMode tests | A "Writing a PlayMode test" subject, read on demand |
| 4.2.3 The focus-nudge mechanism, TestRunRecorder | P | |
| 4.2.3 a / b / c Portuguese actions | P (Architect) | Lives in Architect §6.8 |
| 4.2.3 Editor gesture in one tick | P | `_5.1` "Tests" |
| 4.2.4 Renders outside Assets | L, 1 line | Guarded |
| 4.2.4b Precise tests (7 points) | **L (top)** | |
| 4.2.5 Serialize, compile clean before a run, wait on the log | L | Core: 3 lines; watcher commands in the skill |
| 4.2.5 AskUserQuestion "Pronto / Espera" | J | Contradiction (#36) |
| 4.2.5 Auto Refresh preference; orphan-job healing | P | |
| 4.2.6 Small log | L, 2 lines | |
| 4.3 Asset refresh | L 2 lines + J | The batch-mode asymmetry prose is J |
| 4.4 Four formats; Phase A / B; not every domain needs a gallery | L | |
| 4.4 Recipe table | P | |
| 4.4.1 Edit-mode parity | L on demand | Editor preview work |
| 4.5 Tier 0; falsifiable checklists; look before test; the visual check is the agent's; Editor on screen | L | "Look before test" has three copies: keep the `00` §3 one |
| 4.5 Tier 0.5 code samples (`GraphicRaycaster`, `isTextTruncated`) | J | The screens are UI Toolkit; the project's own checks (`ThemePixelSet`, `RingContrast`) replaced them |
| 4.5 Handoff between tiers | J (repeat) | `00` Evidence |
| 4.6 Human-in-the-loop | P | Device-session skill (with `_6.7`) |

### `.clinerules/50-terminal_and_tools.md`

| Rule | Class | Note |
|---|---|---|
| `;` not `&&` | L, reword | True for PowerShell 5.1 only; the Bash tool takes `&&` |
| Don't pipe, redirect to `__out.txt` | J | Cline-era; it leaves stray files at the root, where `git add` sweeps them |
| Alert hook: do not edit or trigger it | L-light | |
| "A real decision goes through AskUserQuestion" | J | #36 |
| Strict parameters (`read_file`, `write_to_file`, `search_files`, `execute_command`) | J | Cline tool names |
| Error pivot | J | Generic |
| Never switch off a tool's safety check | **L** | |
| 5.3 Read file (`read_file` `start_line`) | J | Cline |
| 5.4 File edit (`editor` tool quirks, `edit_file.py`) | J | Keep 3 lines: never rewrite from memory; scripts through the Write tool, not heredocs (#40); keep line endings |
| 5.4 "Verify after every edit: `run_tests` EditMode + PlayMode" | J | Contradicts the tiers |
| Temp files prefixed `__` | L, reword | Scratch goes in the session scratchpad, never the repo |

### `.clinerules/60-finishing.md`

| Rule | Class | Note |
|---|---|---|
| 6.1 Verify before done | L | Point to `00` Evidence; drop "`run_tests` + `get_test_job` (preferred)" (#6) |
| 6.2 Status rows in place; grep sibling plan files | L | |
| 6.2 Archive naming | P | Domain-close skill |
| 6.3 Update the tree | L | Or automated (A4) |
| 6.4 Final report | L | Fix the commit line (#3) |
| 6.4 Close in plain text | L | |
| Learning summaries are separate | L | |

### `proj_guides/__AI_worker.md`

| Part | Class | Note |
|---|---|---|
| Two kinds of round | L | The Lab lines are P (the Lab is closed for Unity): a Lab-round skill |
| Run as a subagent, no AskUserQuestion | L | |
| GATE: UnityMCP works | L | The `telemetry_status` detail is P |
| "CLAUDE.md: I don't have it… read them all" | L intent, weak delivery | A1 |
| `And now` → "Never `git checkout`…", "Unity rules", "The developer's answers" | **L, misplaced** | Standing rules in the swapped section (#4, #5, #7, #8). Move them to the core / skill / `_6.0` §9 |
| 1.1 list names `30-design-system.md` | J (bug) | The file is `30-ui-content.md` |
| 1.1 `EDITOR_INDEX.md` "in full" | risky | 169 k. Read the round's node slice (A7) |
| 1.1 "read all the lines on all these files" | risky | About 500 k chars; see §5 |
| 1.2 Audit on disk, compile, no baseline run | L | |
| 1.2 `read_file` pagination | J | Cline |
| 1.3 "Tavily MCP" | J | Not among this project's MCP servers |
| 1.4 WHAT / HOW / WHERE / WHY / TESTS | L | "No mock code" is said three times: keep it once |
| 1.5 Principles | J (repeat of `00` §2) | Point to it |
| 1.5 3 + 3 options | P | Only when the kit or brief has not decided |
| 1.7 c "STOP and wait for my answer" | J | #36 |
| 2.1 Tracker; 2.2 scope lock; 2.3 cycle | L | 2.3 should point to `00` §3, not restate it |
| 2.4 Terminal (`editor` tool, `edit_file.py`) | J | |
| 2.4b Keep going; text-only reply ends the turn; session budget | **L (top)** | "GATE… the Oswald font restored" is stale (#44) |
| 2.5 "STOP with one AskUserQuestion so the alarm rings" | J | #36 |
| 2.5 LivingRoom scene ready to play | L-light | |
| Teacher / learning summaries | L | Standing. Say it once, without the repeated capitals |

### `proj_guides/__AI_Architect.md`

| Part | Class | Note |
|---|---|---|
| §0 Where rules live; guide hygiene | L | |
| §1 Read `10-structure` "only where the block touched" | risky | The Architect writes the WHERE of every brief: read the principles + the overview slice (A4) |
| §1 "No domain guide: STOP AND ASK" | J as worded | Name or create the guide; the domain registry (A7) |
| §1 Editor index owner | L | The path changes at M1 |
| §2 Verify on disk; §3 classify | **L (top)** | |
| §4 Untracked files; commit only when certain; explicit staging; `push . HEAD:master`; pushing is the developer's | L | |
| §4 "How to commit: `git add` + `git commit -m`" | **J, dangerous** | #3: use `git commit -m "…" -- <paths>` after `git diff --cached --name-only` |
| §4 Tier budgets ("CORE ~30 min", "FULL ~90 min") | J | #33; point to `40` |
| §4 "While the developer reviews the card component by component (from 2026-10-28)" | J | Obsolete |
| §4 "CORE or FULL then runs on a `git worktree` of `master`" | **J, dangerous** | #8; Lab-era |
| §4 Maintenance cadence | P | Skills |
| §5 Block size, model and effort, SUBAGENTS line | L | |
| §5 References check ("Lessons learned live in those sections; a Worker that skips them repeats old bugs") | L, but brief-dependent | That is the dependency the developer wants removed: the core (A1) carries it |
| §5b Closing a domain | P | Domain-close skill |
| §6 Answer order; Worker brief; Your tasks now; close in plain text | L | |
| §6 Template GATE: "`git push` if the branch is ahead" | J | Contradicts "pushing is the developer's" (§4, `60` 6.4) |
| §6 Template GATE: SDF fonts `git checkout --` | J? | #44 |
| §6.7 "Never send with SendMessage… the developer's `/clear`" | J for subagent rounds | Lab and Unity rounds run as subagents now |

### `proj_guides/skills/_Skills_Index.md` and memory

| Item | Class | Note |
|---|---|---|
| "Read at the start of every session" | P | A6 |
| `Feature_Prototyping` row: "published in `_x.y.N_Prototype/`" | J | The Labs merged; the Lab is closed |
| "Last maintenance: none yet" | J | The count lives in the Architect's answer |
| Memory: obsolete files that contradict today | J | `prototype-only-for-now` ("no Unity until the developer says": Unity started 2026-11-30); `focus-on-ai-guide-domain` (the merge is done); `architect-no-closing-askuserquestion` (superseded); the night-mode AskUserQuestion clause. A worker sees their one-line index entries, which still read as live rules |
| Memory: worker rules held only in memory bodies | gap | Workers see only the `MEMORY.md` index line, never the body: #23-28, #35, #40, #45. Move each to its rule home |

## 3. Gaps

1. **Rules a worker never reads:**
   - G1: the standing Unity rules sit in the swapped `And now` section.
   - G2: the commit-pathspec lesson (#3).
   - G3: relative USS paths (#1), only in a move kit.
   - G4: runtime `Resources/` size (#31), only in one tree line.
   - G5: memory-only rules (#27, #35, #40, #45).
   - G6: the Editor principles (#23-26) live in the Lab's 169 k `EDITOR_INDEX.md` and in memory. `_5.1` §0 has none of them, and the Unity Editor shell is being built now (M1 step 4, M2).
2. **Failures with no rule:**
   - G7: secrets (#32).
   - G8: token homes (#30). No rule names `Theme.default.asset` → generated `Theme.default.uss` (never edited by hand), a component's own `*Tokens.uss` (sizes, no colour), the `--ts-el-*` component tokens, `CardTestInput.TokenPx` in tests, or "a missing role is a proposal, never a local value".
   - G9: Style vs Audience (#28).
   - G10: "nothing explored in Unity; follow the approved print" (brief only).
   - G11: paid calls (#45).
   - G12: questions explain the feature (#35).
3. **Contradictions that make an agent fail** (G13). Fix all five in one pass:
   - #6: polling `get_test_job`;
   - #8: worktrees for Unity runs;
   - #33: tier budgets;
   - #36: AskUserQuestion;
   - pushing (Architect §6 template vs Architect §4 and `60` 6.4).
4. **Delivery gaps:**
   - G14, compaction: the 340 k read is summarised away and only the brief and the tracker are re-read.
   - G15, domain guide: nothing maps a domain to its guide, kit, decision sheet, Editor nodes, Lab files and token sheets. Each brief hand-lists them, so "the system depends on rules, not briefs" fails here.
   - G16, imminent stale pointers: M1 step 4 moves `EditorIndex.json` into `PoiEditor/`, and M1 step 1 deletes `config.json`. About eight rule lines name the old places (`00` §2, `10` §4 and the root tree, `20` 2.1, Architect §1, worker 1.1, `_6.1` README).
   - G17, the Lab weight still sits in the worker packet: `PROTOTYPE_STRUCTURE.md` (505 k) is "read in full" for a Lab round.

## 4. Automation that removes a failure class

| # | What | Kills | Cost | Failure mode, and its answer |
|---|---|---|---|---|
| **A1** | **`CLAUDE.md` at the repo root, under 100 lines:** §5's list, each line pointing to its home section. No `@` imports of big files | #4, #5, #6, #36 and G5, G13, G14: every rule-reach failure. Claude Code loads it into every session and subagent and re-injects it after compaction; memory bodies and `.clinerules` get neither | Half a day; then keep it in step with `.clinerules` | It grows into a second rulebook. A5 fails over 100 lines; one line per rule, details only in the home |
| **A2** | **PreToolUse guard** (`.claude/settings.json`). Permission `deny` rules for: `Bash(git add -A*)`, `Bash(git add --all*)`, `Bash(git add .)`, `Bash(git commit -a*)`, and `Read(.secrets/**)`, `Read(**/keys.local.js)`, `Read(**/.env)`. One small Python hook (Bash / PowerShell / `mcp__UnityMCP__get_test_job`) blocks: `git commit` without ` -- <paths>`; `git checkout <ref>` / `switch` / `reset --hard` / `stash` / `merge` while `Unity.exe` runs (it allows `git checkout -- <file>`); `cat` / `type` / `Get-Content` of the secret files; `get_test_job` while the Editor log's last `[TestRun] started` has no `ended`. The exit-2 message says what to do instead | #2, #3, #4, #6, #32 for good, for workers, subagents and the Architect alike | About 80 lines of Python; about 50 ms per call (an early exit unless the command starts with `git`, `cat`, `type` or `gc`) | False positives (a FULL worktree's own `git add`): the message names the safe form. Script bypasses (`python x.py` that runs git): accepted, the guard covers the common path. Adapting it later means editing one regex list |
| **A3** | **Four EditMode guards** in `TestKit/EditMode`, in the Feature tier's EditMode half, so every block runs them. Each has a shrink-only allow-list with a reason per line (the `RulePurityTests` pattern). **a** Tokens: every `.uss` under `FrameworkPaths.RuntimeRoots` and Apps is discovered, not listed (it would catch `TimeControl.uss` today); no colour, size or duration literal outside `Theme/Generated` and `*Tokens.uss`; no colour in `*Tokens.uss`; literal-only `new Color(` / `Color32(` constants in `Runtime/` (computed colours pass). Seed the allow-list with `SearchUI.uss`, `ZoomControlView.uss` and `MarkerClusterView`. **b** No `url("../` crossing folders in `.uss` / `.uxml` / `.tss`. **c** No file over 5 MB in a non-Editor `Resources/` folder. **d** Every first-party folder under Framework and Apps is in the structure map, and every map entry exists | #1, #30, #31 and tree drift, for good. The Lab's ratchet proved the method (776 → 0, then "the build refuses a new literal") | About 1 day; under 1 s per run | The allow-lists rot: only shrinking is allowed, and the Architect reviews each added line. A guard scanning 0 files passes falsely: assert a count above 0 (`10` §1.6 already says so) |
| **A4** | **Generated structure slices.** `tools/structure.py` builds `structure/_overview.md` (folder level, every domain, plus `10` §1 principles) and `structure/<Domain>.md` (per file: the one-line description from the file's header comment). Seed the header comments once from today's tree lines with a script. The worker reads the overview, its domain's slice and the slices of the domains it calls | #29 (duplicates: what exists is findable and current) and #31-like "wrong place". Removes the 220 k read and the hand-maintained drift (60 committed WallTime files are folder-level only today) | 1-2 days; a header line per file (`20` gains "one header line per file") | Header comments go stale: the same risk as today, but beside the code; A3d and A5 flag a missing header. Keeps full structure knowledge, as the constraint demands |
| **A5** | **`tools/round_check.py`** (the worker runs it before its report, the Architect before committing). It checks: changed paths vs the structure map; stray files (`__*.txt`, `InitTestScene*`, untracked files outside the round's paths); key patterns in the staged diff; `url("../`; a version-0 lint on changed guides ("(added at", dates, "was / now"); rule pointers (every path cited in `.clinerules` and the packets exists, which catches G16 and `30-design-system.md`); the `CLAUDE.md` length | The Architect's manual "no strays, no key, build at 0" line on every review (merge items 165-232); stale pointers; guide logs | About 150 lines of Python, 2 s | Noise: warn vs fail levels; only precise patterns fail |
| A6 | **Claude skills** (`.claude/skills/<name>/SKILL.md`, loaded on demand by description): `unity-test-run` (tiers, JSON params, Editor-log watcher, XML copy, 25-cap, orphan healing, batch fallback); `unity-restart`; `device-build` (DeviceBuild, size report, `adb`, `_6.7`, `40` 4.6); `lab-round` + `lab-publish`; `make-kit`; `domain-close` (Domain_Review, archive naming); `maintenance`; `long-runs` (#37-39) | About 30 k chars leave the always-read rules; procedures stop drifting between files | Move existing text; no new rules | A skill does not trigger: the packet's one-line table "task → skill" names it |
| A7 | **Domain registry** `proj_guides/DOMAINS.md`: one row per domain giving folder, level, guide(s), kit, decision-sheet section, `EditorIndex` owner / block filter, Lab files and token sheets. A generated `EditorIndex` slice per round (`render_index.py --block M2` or `--owner card`, from the JSON's `owner` / `block` fields) | G15, G16 (one home per path); "its domain guide" and "the Editor tab" stop depending on the brief | Half a day; about 15 rows | Stale rows: A5 checks every path |
| A8 | Git `pre-commit` hook (repo-wide): key patterns, files over 50 MB outside LFS | #32 for the developer's own commits too | 1 h | Slows commits by about 1 s |

## 5. The "must never be lost" list (the `CLAUDE.md` core)

Twenty-two lines carry every failure class above. Each points to the place with the detail. **Delivery:** `CLAUDE.md`
(always loaded, survives compaction, reaches subagents) holds these lines verbatim. `.clinerules` keeps the detail. Each packet
opens with "`CLAUDE.md` is the core; this file is your procedure". Nothing here drops structure, principles or tokens.

**Structure (`10` §1; slices in `structure/`)**
1. Framework never names a wall. A wall never names another wall. A system moves to Framework only when a second wall needs it unchanged.
2. A domain is `Framework/<Domain>/{Runtime/{Data,Rules,<Feature>/{Screen,World}},Editor,Tests/{EditMode,PlayMode},Dev}`, one
   runtime assembly per domain:
   - arrows point down the levels; an upward need goes through the lower domain's registry or typed event;
   - Rules are pure and Data inert;
   - the runtime never names Editor or Dev code.
3. Before you create any file, class or function, search the structure slice and the code, and extend what exists. Each thing
   lives at its users' lowest common owner and is promoted, never copied.
4. Name paths only through `FrameworkPaths` / `EditorPaths` / `TestPaths`. Reset statics in `StaticState`. USS / UXML
   references are absolute (`/Assets/...`) or same-folder. Nothing large goes in a runtime `Resources/` folder.
5. Every create, move or delete updates the structure map in the same session.

**Editor (`EditorIndex.json` via `DOMAINS.md`; `_5.1` §0 by its index)**

6. Every option is a row on its index node, with:
   - an (i) help;
   - a default;
   - undo and save;
   - live sync;
   - an app-agnostic test guide that names Editor controls.

   Propose index changes; the Architect owns the index.
7. Edit in place: a list is its accordion. A text sits on its UI element. No per-field override clicks: use the scope bar plus
   declarations in code. Messages name things, never ids. One real test per popup button. The only modal is `EditorDecision`.

**Tokens (`30`)**

8. No literal colour, size, radius, duration or font in C#, UXML or USS:
   - the theme's tokens come from `Theme.default.asset` → the generated `Theme.default.uss` (never edited by hand);
   - a component's own sizes go in its `*Tokens.uss` (no colours there), plus the `--ts-el-*` component tokens;
   - tests read `TokenPx`;
   - a missing role is a proposal to the Architect, never a local value.

**Principles (`00` §2)**

9. A framework has every good option:
   - an option, if it depends on taste or on the wall;
   - a fixed rule with its reason in the guide;
   - dropped, if nobody would miss it.

   Define, assign, place: named styles, no per-item overrides. Use Unity's own tools. Style sets the looks; Audience and Depth set the content.
10. In the Unity phase, the Lab's approved print and the decision sheet are the spec: nothing is explored and there are no new
    looks. No shims and no speculative code. Visitor words go in string tables (UTF-8, real accents); code is ASCII. Detail logs go through `DevLog`.

**Process (`00` §3, `40`, `60`)**
11. Plan before you act. The plan names the folder and the index node of every piece. Keep to the scope.
12. Build → compile clean (zero `error CS`, the assemblies' dates moved) → look (captures and a numbered checklist of falsifiable
    claims) → PlayMode tests → the tier. A status word or a test count is not evidence.
13. Unity has one owner and runs one job at a time, through the MCP only:
    - compile clean before a run, and never compile during one;
    - wait for `[TestRun] ended` in the Editor log, and never poll `get_test_job`;
    - copy `TestResults.xml` after the run;
    - never chain `TestRunnerApi`, and never open a modal;
    - one heavy process at a time, with more than 3 GB free.

    The details are in the skill `unity-test-run`.
14. Tests use real input, never mocks, and are precise yet robust (`40` 4.2.4b). Each is seen failing without the fix. Fixtures
    come from the guide. Never edit content or a quarantined test to turn a test green. The bar is zero failures, never a count.
15. Git:
    - no git writes unless the brief says;
    - never `git add -A`;
    - commit with `git commit -m "<one line>" -- <paths>`;
    - never checkout, switch or reset while Unity runs (fast-forward with `git push . HEAD:master`);
    - never push.
16. Never print, read or paste a key (`.secrets/`, `keys.local.js`, `.env`). Make paid calls only when the brief names them.
17. Continuous mode: never stop to ask; take the recommended option.

    Questions go in the report. Each question:
    - names the feature in one plain sentence;
    - gives the options with their consequences;
    - gives your recommendation.

    A reply with only text ends your turn, so keep going with a tool call.
18. Give learning summaries along the way. End with the final report of `60` 6.4. Past the session budget, hand off and never leave the tree red.
19. Guides are version 0: rewrite in place, never log. A lesson enters as a better rule, where it is read.
20. Scripts go through the Write tool into the scratchpad, never as heredocs with apostrophes. Scratch files never go in the repo.
    In PowerShell 5.1, chain with `;`.
21. If a rule and the code disagree, or two rules disagree, report it. Never pick one silently.
22. A subagent's report is input, not proof. Only one agent drives Unity.

**Reading plan this enables (a Unity worker):**
- always: `CLAUDE.md`, its packet (procedure only, about 12 k), and the trimmed `.clinerules` (about 60 k without the tree, the procedures and the junk);
- `structure/_overview.md` plus its domain slices;
- its `DOMAINS.md` row and everything it lists: the guide, the kit, the decision-sheet section, the round's `EditorIndex` slice;
- skills, when their trigger fires.

That is about 120-150 k chars instead of about 500 k, with the load-bearing core re-read every turn.

## 6. Order of work (smallest risk first)

1. **The contradictions** (G13) and the Architect's commit line (#3), plus the five J pointers (`30-design-system.md`, the
   DevFeatureBuildGuard path, Tavily, `HelpInfoPopup` "planned", the root `proj_guides/` line). One Architect edit; 30 minutes.
2. **Move the standing rules out of `And now`** (G1), and the developer's facts into `_6.0` §9.
3. **`CLAUDE.md`** (A1) and **the hook** (A2).
4. **The guards** (A3) in the next Unity block with shared ground, which is due a CORE run anyway.
5. **Skills** (A6) and **`DOMAINS.md`** (A7), before M2's first brief.
6. **Structure slices** (A4) and **`round_check`** (A5) in the first maintenance block.
7. **Memory hygiene:** retire the four obsolete files, and move the bodies of the memory-only rules to their homes (§2, the last table).
