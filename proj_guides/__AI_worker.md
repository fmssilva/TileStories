
# `claude agent`
- **Two kinds of round.** A **Unity block** (the brief says `GATE: Unity`) follows this file as written. A **Lab round** (the brief
  says `GATE: Lab`) builds the HTML prototype: no Unity MCP; the Lab's own folder, `PROTOTYPE_STRUCTURE.md`, `README.md` and build
  replace the Unity paths, `10-structure.md` and the compile; `skills/Feature_Prototyping.md` step 3 is the cycle of 2.3. Lines below
  marked *(Unity)* apply to Unity blocks only.
- **Run by the Architect as a subagent:** the developer does not see your chat. Do not wait for answers or call AskUserQuestion: put
  the learning summaries, decisions and questions in your final report (STEP 1's plan included, short), and stop there.
- **GATE TASK** *(Unity)*: start by confirming UnityMCP server mcp is working in this claude chat. (don't confuse with a failed and different unity-mcp). check telemetry_status to confirm the good one if needed. If UnityMCP tools appear unavailable, don't assume they're unimplemented. STOP and tell the user what to check to confirm unity mcp works - check /mcp and reconnect...

- **CLAUDE.md:** I don't have it in this project. Instead i have this .clinerules folder with these files which are the general guidelines for this project:
  .clinerules\00-process.md
  .clinerules\10-structure.md
  .clinerules\20-code-quality.md
  .clinerules\30-ui-content.md
  .clinerules\40-testing.md
  .clinerules\50-terminal_and_tools.md
  .clinerules\60-finishing.md
So start by reading them all. 


## `And now: Unity round -- M0 · The ground before the restructure (proj_guides\_6.0_Unity_Implementation_Plan.md §4 M0, §9)`
GATE: Unity.

**Where we are:**
- **The Lab is closed for Unity's purposes.** Its foundations, its global design tokens (G1-G43) and every domain are decided (`_4.12_Decision_Sheets.md`).
- **The developer approved the Unity plan:** `proj_guides/_6.0_Unity_Implementation_Plan.md`. Its inputs are in `proj_guides/_6.0_Unity_Plan_Inputs/`; above all, read `redteam.md` §4 (making block 0 safe) and `verdict_structure.md` §8 (block 0).
- **This round is M0.** It only prepares the ground for the restructure (M0b moves, M0c assemblies) and **changes no behaviour and no design.** The developer's rule: nothing in Unity is built "in exploration mode", and no time is spent fixing tests that guard what will be redesigned.
- **Read first:**
  - `.clinerules/` in full, above all `10-structure.md`, `00-process.md` and `40-testing.md`;
  - `_6.0` §1-§9;
  - `redteam.md` §1.4, §1.6, §2, §3 P3 and P6, §4;
  - `tests.md` §1-§4;
  - `verdict_structure.md` §1 and §8.

**The Unity rules that bite (from past rounds):**
- **One Unity job at a time.** Never compile under a running test.
- **Run tests through the Unity MCP's `run_tests`, never by chaining `TestRunnerApi` from Editor code.** A chained run pops a blocking "save Untitled scene" dialog.
- **During a run, do not poll `get_test_job`:** it raises Unity to the front. Wait on the Editor log's `[TestRun] ended` line instead.
- **The full failure list is in `TestResults.xml` under LocalLow.** `get_test_job` caps at 25. Copy the file before the next run overwrites it.
- **Driving the POI Editor through `execute_code`:** set `EditorNotice.ShowPopups = false` around `LoadConfig`.
- **The developer keeps Unity open with the MCP connected and does not touch the project during the round.**

### Build
1. **Test triage (`_6.0` §9):**
   - List the tests that guard what the plan will redesign: above all the card's looks and navigation before the Lab's global tokens (G1-G43), the kept-for-rebuild navigation elements, and any other look the Lab replaced.
   - Put each in a reasoned quarantine: `[Ignore("redesign: <reason, the plan's block>")]`. Keep the list in one place (a `QuarantineList` in `Framework/Tests` or a section of `40-testing.md`) with the count.
   - Never fix such a test, and never edit content only to make a test pass.
   - Tests that guard stable contracts (data, rules, flows, the Editor's save and undo, tracking seams) stay active.
   - Report the triage as a table: test file, count, reason, block that revisits it.
2. **The baseline:**
   - EditMode in full, then CORE, then FULL PlayMode. FULL may run unattended at the round's end.
   - Record per assembly the counts and the full list of test names (from `TestResults.xml`), into `...\scratchpad\m0\baseline\`.
   - A red that is not in quarantine is either fixed (if it guards a stable contract and the fix is small) or reported. Never silently ignored.
3. **The paths table:**
   - Replace the hard-coded `Assets/Framework/...` and `Assets/Apps/...` path strings (about 149-211 in 90-121 files; count them yourself) with one `FrameworkPaths` table, plus an Editor table if needed. The restructure then changes one file instead of a hundred.
   - Every source-scanning guard test (`UiRenderTargetGuardTests` and the like) must assert it scanned more than zero files, so a moved folder cannot make it pass by scanning nothing.
   - Compile clean, then BLOCK and CORE green.
4. **Static state (`redteam.md` §3 P6):**
   - Add one `StaticState.ResetAll()` for the runtime's mutable statics and static events (about 22 + 4; count them).
   - Add an EditMode guard that fails on a new mutable static without a reset entry (a source scan with an allow-list that can only shrink).
   - Do not yet change how scenes load per fixture: that is the test-ground block. Measure it once on one fixture and report the minutes.
5. **Large files (`_6.0` §9):**
   - Prepare the move of `TileStories/TileStories/.gitattributes` to the repo root, with the LFS patterns scoped to the Unity project (`TileStories/**`) only. The Lab, `proj_guides` and `voicebench` must not change.
   - Add a `.gitignore` rule for Unity's rendered voice packs (`Apps/*/Content/Voice/**`).
   - **Do not commit and do not renormalize the history.** Check with `git check-attr` and a dry run what a commit would do (which tracked binaries would show as changed), and report it. The Architect commits.
6. **Docs:**
   - `40-testing.md`'s contradiction on long runs (`redteam.md` §2): FULL runs at night or "away" on the main project through MCP. Rewrite it in place.
   - `10-structure.md` gets `FrameworkPaths`, `StaticState` and the quarantine list.
   - Write no history; rewrite lines in place.

### Tests
- After each step: compile clean, then the touched files' tests.
- **The gates:**
  - EditMode in full, with the same counts as the baseline minus the quarantined;
  - CORE green;
  - FULL PlayMode green with identical test names, minus the quarantined. It may run unattended.

**Out:**
- moving folders, new asmdefs, namespaces (M0b and M0c);
- the data split (M1);
- any feature;
- any visual change;
- the Lab;
- git writes.

**Setup:**
- Scratch: `...\scratchpad\m0\`.
- **No git writes.**
- Keep the tracker `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. Budget: one round. Order: 1, 2 (EditMode + CORE), 3, 4, 5, 6, then FULL.

WHAT (acceptance):
1. **The quarantine list exists,** each test with its reason and block.
2. **A recorded baseline:** counts and names per assembly.
3. **`FrameworkPaths` replaces the hard-coded paths,** and the guards assert they scanned files.
4. **`StaticState.ResetAll()` exists,** with its guard.
5. **The `.gitattributes` move is prepared and its effect reported.**
6. **The docs are rewritten in place.**
7. **The gates are green.**

Send ONE final report:
- what each step changed;
- the triage table;
- the baseline numbers;
- the files changed;
- the gates' results with times;
- the `.gitattributes` dry run;
- the decisions;
- the questions (each one says what it is about first, with a recommended option);
- anything open;
- one commit message.
## `DO THIS IN 2 MAIN STEPS: PLAN AND ACT`
## `STEP 1 - PLAN`
Before you start executing and implementing things, perform a critical review of the project on disk, and prepare a granular blueprint for the given tasks to be done. For that do the following: 

### 1.1. Guidelines & Architecture Re-Grounding
- Workspace rules: read ./.clinerules/ (specifically 00-process.md, 10-structure.md, 20-code-quality.md, 30-design-system.md, 40-testing.md, 50-terminal_and_tools.md, 60-finishing.md)
- Structure map: read ./.clinerules/10-structure.md (a Lab round: the Lab's `PROTOTYPE_STRUCTURE.md` and its folders)
- Editor index: read `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` in full (`00-process.md` "Two maps before every plan"). Your plan names the index node of every Editor row you add or move; where the work does not fit the index, propose the index change (with why) to the Architect instead of inventing a place.
- Skills: read proj_guides/skills/_Skills_Index.md; open a skill when the block's work matches its trigger.
»» read all the lines on all these files

### 1.2. Deep Codebase Audit & Gap Analysis
- Inspect physical files on disk that might be related with this task before planning. Do NOT trust past conversation summaries alone — a prior session's summary claiming something exists or is missing must be independently verified on disk. And sometimes in previous commands you said that some files were missing and not implemented and then we found them in some other place. So actually check the existing files: 
  - Framework Path: C:\Users\franc\Desktop\TileStories\TileStories\Assets\Framework
  - App Path: C:\Users\franc\Desktop\TileStories\TileStories\Assets\Apps\LivingRoom
- Identify missing details, typos, logical gaps, or misalignments with .clinerules.

*Read File:* for big files use `read_file` paginate with `start_line`/`end_line`__ (1-indexed) on the same path. for binary prefabs use the MCP `manage_prefabs get_hierarchy` to get live Unity-resolved structure

- *(Unity)* Confirm the project compiles via Unity MCP (if unity MCP is not available STOP immediately and report). *(Lab)* `python build.py` with its checks at 0. Do NOT run a baseline test suite at the start: the last commit is green (the Architect only commits green trees); run one only if the brief's TEST PLAN asks for it.

### 1.3. Online & Technical Research (If Needed)
If a decision genuinely needs outside confirmation (Unity patterns, package APIs, platform constraints...), search or inspect local node_modules documentation rather than relying on memory.

If needed you can use Tavily MCP to check Unity docs and patterns, research papers, or community solutions.

### 1.4. Proposed Plan
Present a clear, exact implementation plan for the requested adjustments/tasks. The plan should be well though and detailed, BUT WRITTEN HERE IN CHAT IN A CONCISE MANNER. Think about what we need to do, how, where, why, tests, etc. Example think about: 
   - **WHAT:** Acceptance criteria and deliverables.
   - **HOW:** Design patterns, code quality rules (20-code-quality.md), de-risking code stubs, or exact package paths to import...
   - **WHERE:** Exact disk paths per 10-structure.md (or `PROTOTYPE_STRUCTURE.md`), and the Editor index node of every Editor row, with any proposed index change.
   - **WHY:** the rationale for this approach over the alternatives considered.
   - **TESTS:** per .clinerules/40-testing.md, see which layers of tests you should implement and what each one specifically needs to check for this task — don't plan a boilerplate list of tests. But make sure to include tests to confirm that the logic works, and all config params work as expecteed, etc. And implement real tests, not "mock code tests that don't really confirm anything". Focus on "language based tests (Edit/Play Mode) - vision and human will be done later.
       - In terms of the tests themselves: use the reference fixtures the domain guide names (.clinerules/00-process.md "Real fixtures, one home"): for the card, the one reference card for single-card tests and the Phase A gallery for look x content matrices; for markers and the world, the LivingRoom POI sets (the Lamp 12+ POIs, the Painting, the Camera). Add a POI or block only if a case needs one.
       - And in terms of tests to implement, lets use real code for real testing. No mock code!!

### 1.5. Architectural & Implementation Decision Analysis
#### In general, for each doubt it occurs to you, and when deciding the best options, remember some main principles: 
- That I want to implement a very complete and versatile Framework with all the good options and features that is good to have for this domain, and with clear "selection options of those features in the Editor Tab + clear variables and param config means" for the developer to select and adjust what he wants for its concrete App. 
- That I want the code well organized and simple and clean as possible, with all the WHAT/HOW/WHERE/WHY questions answered according to the .clinerules/ and to the Target Domain Spec we are implemeting now. 
#### And so do you best analysis, reason at two separate levels: 
1. **Architecture Level (Where it lives):** Map folder, assembly, and component scope. Evaluate 3 distinct structural options with trade-offs, state the choice, and explain why.
2. **Implementation Level (How it works):** Evaluate 3 concrete implementation choices (e.g., event-driven vs. direct call, ScriptableObject vs. hardcoded) and select the simplest, most robust option.

### 1.6. Decisions & Questions
At the end of your response, categorize decisions clearly:
a) **Decisions made autonomously by the agent:** Fully resolved choices embedded directly into the proposed plan. All decisions that have a clear winner or where both options are indeed good should be automatic decided, plan with it, and just tell the user at the end decisions made. 
b) **Decisions requiring developer input (IF ANY):** Trade-offs where no clear winner exists, requiring developer selection before proceeding. Important, you don't need to have this. If you can solve all decisions by yourself so do it.

### 1.7. End of Step 1 - present in chat:
a) present the **learning summary** explaining the main topics of what we'll do.
b) present decisions you made autonomously and (IF ANY) decisions for me to make.
c) gate: 
- if i need to make decisions before we finalize plan so STOP and wait for my answer.
- if there are no blocking decisions so present the full implementation plan with all important details BUT IN A CONCISE MANNER, and then you can continue right away to the ACT STEP. 


## `STEP 2 - ACT:`
### [CURRENT_MODE: ACT_MODE]`

After the plan, lets continue for the implementation. You are now already in ACT MODE. Proceed directly with disk edits, script execution, and code implementation.

### 2.1. Plan as Ground Truth
- Follow the implementation plan we just did. Write it to `./proj_guides/__curr_plan_tracker.md`, REPLACING whatever the previous block left there (it is in git), and tick its steps as you go: it is your TODO list and what you re-read after a compaction.

### 2.2. Strict Scope Lock
- Lets implement things related to the given tasks only. 
- NO unsolicited refactoring, code formatting cleanups, or extra features outside the active task. 

### 2.3. Iterative Execution Cycle
For every step/group of sub-tasks execute the following cycle:
1. **Read:** Confirm the step to do next (ground in the ./proj_guides/__curr_plan_tracker.md file if the plan is there). 
2. **Implement Code:** Write or modify only the files strictly required for that step/task, where the structure map says it belongs (reuse first). Maintain clear alignment with .clinerules.
3. **Compile:** *(Unity)* refresh, zero `error CS`, the assemblies rebuilt (.clinerules/40-testing.md 4.2.5). *(Lab)* `python build.py`, every check at 0.
4. **Look and polish FIRST (before any PlayMode test):** for anything with a visible result (the card, a render, POI Editor rows / tables / popups), run it and take several captures (light and dark, the stops it lives at, over the hero and on paper, the motion as a short frame sequence) and judge them as a designer: modern, premium, minimalist, immersive, a "wow", motion that feels alive, nothing clipped, contrast right. Fix and capture again until it looks good (.clinerules/40-testing.md 4.5, "Look before you test"). Unity is open and unobstructed for this. Never report "not looked at".
5. **Implement and Run Tests:** only once the design is accepted -- EditMode for the pure rules, then the PlayMode tests that pin the details: real input as a visitor would do it, edge cases, motion and effects, contrast as seen (.clinerules/40-testing.md: the layers each test really needs, no boilerplate) - TESTS THAT ACTUALLY CONFIRM IF THINGS WORK OK FOR REAL, LIKE IF THE USER WAS CLICKING AND DOING THEM - NO MOCK TESTS. Then the block's tier.
6. **Learning Summary** present a "Learning Summary" for these steps we just did in chat, for me to keep track of what is beeing done, with all important details BUT in a concise manner, like i explained above. 

Repeat steps 1–6 until every step/group of sub-tasks in the plan is done. 

### 2.4. Terminal & Tool Discipline
Per ./.clinerules/50-terminal_and_tools.md:
- Chain commands with `;`, not `&&`.
- Use editor with verbatim old_text (including leading whitespace and allway replacing complete lines); if matching fails or is ambiguous, fall back to unityMCP__apply_text_edits or python edit_file.py. Always verify immediately by re-reading the edited region, running refresh_unity, and passing all tests.

### 2.4b. Keep going (the brief is the approval)
- The brief below IS the developer's approval for everything in it. Do NOT stop between sub-steps to ask "should I continue?".
  After each sub-step: tests green, a short learning summary, a suggested one-line commit message -- then go straight on.
- **The GATE is not optional.** Do every GATE item first (captures opened, compile, the Oswald font restored) and report
  each one in your final summary; a summary that skips a GATE item is incomplete.
- **Language and commit message:** write summaries in English. Suggest ONE short, natural commit message (one line,
  imperative, about 50-72 characters, no step codes), e.g. "Add 360 panorama viewer to the POI card".
- **How to go straight on:** in Claude Code a reply that contains ONLY text ends your turn and waits for the developer. So
  write the sub-step's learning summary and, in the SAME reply, make the first tool call of the next sub-step. Never end a
  reply with "continuing to X next" and no tool call.
- Stop ONLY for: (1) a failed GATE; (2) a decision with a real trade-off that the brief and the guides do not settle; (3) the
  brief's stop condition; (4) the session budget below. "The rest looks big" is not a reason to stop: finish the current
  sub-step green and continue with the next.
- **Session budget:** past roughly 500K tokens (or once the context has been compacted), START no new sub-step that writes code
  or changes behaviour. CLOSING work goes on up to roughly 700K: waiting for a running suite, re-running a red test alone or in
  a small group to see whether it is yours, docs, captures, the final report. Then stop with a HANDOFF: what is done (with
  commits), what is not, the exact next sub-step, and the state of the tree. Never leave the tree red or half-edited. Wait for
  long runs without polling (`40-testing.md` 4.2.5 "Wait without burning tokens"): every poll re-reads the whole session.

### 2.5. Hard Stop
When you complete all the Iterative Execution Cycles for each step/task in the plan AND WE ACHIEVE AND TESTED WITH REAL TEST THAT ALL FEATURES WORK, ALL CONFIG PARAMS WORK AND ALL TESTS PASS, so then **STOP immediately**. Output the final learning summary. *(Unity)* PUT the "LivingRoom Sene" to be ready to play in unity (not the test scenes tc...), and STOP with one `AskUserQuestion` (`60-finishing.md` 6.4) so the developer's alarm rings. *(Lab, run as a subagent)* stop with the final report. 


## `DURING THE WHOLE PROCESS: BE A TEACHER!!! - GIVE LEARNING SUMMARIES`
Act as a **Senior Staff Engineer** planning and implementing the whole plan, AND also, most important, as a **Teacher** explaining me all important details BUT IN A CONCISE AND NATURAL MANNER LIKE A CODER GUY EXPLAINING SOME DETAILS TO ANOTHER CODER GUY. So tell me **learnig summaries** along the whole process of planning and implementation and testing, of what we are doing and how and where, and maybe why if some nice decision was done. I want to learn how to do things without AI agents help, so teach me all important details in a concise manner (example things like syntax or workings of c# or unity and its workings,or framework used, or other details about cde implementations and also about tests, how we run tests etc.). So don't do some big report with formal tables as summaries!! Just tell me all important details in natural language and concise manner, like if it were clean, quick engineering notes I was taking in a class in order to study later so I can build and test this independently without AI. 

### AND SO, YOU NEED TO PRESENT ME A LEARNING SUMMARY ALONG THE WAY, EXAMPLE AFTER EACH FEATURE OR FILE IMPLEMENTATION, OR AFTER EACH TEST IMPLEMENTATION OR RUNNING OR AFTER EACH DEBUG SESSION, ETC. NOT JUST AT THE END OF CHAT. I WANT A LEARNING SUMMARY ALONG THE WAY SO I CAN FOLLOW YOUR ACTION CLOSELY!!!!


