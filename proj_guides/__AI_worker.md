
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


## `And now: Lab round -- merge P6.7 (the FULL tier's reds: rerun alone, sort, fix), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P6.6 closed P6 (656dd52). The developer reviewed `design_review/blocks_7.html` and made call 83. Read it with calls 70, 73, 75, 77 and 79 to 82.
- The FULL tier then ran alone on a git worktree of 656dd52, port 8643, for 3 h 29 min:
  - the self-test was clean: ok=3055, bad=0, 8.0 min, peak 864 MB;
  - **41 of the 123 test files were red.** The full set had not run since P5.

**The run's output:** `scratchpad\full_out_656dd52\`
- `full.json`: per file, pass, fail, the failed lines and any crash;
- `full.txt`: the run's log.

**The PC (call 77 c, read first):** this is a 16 GB laptop, and the developer had to restart it twice when test runs grew to 8 GB.
- One heavy process at a time: one Edge or Playwright run, never two.
- Every self-test goes through `tests/runtest8.ps1`, with its memory guard.
- Before every timed run, check that free memory is over ~3 GB and the CPU is under ~40 %.
- If a run gets close to its guard, stop it and say so. Do not wait it out.

**This round adds no designs.** It makes the full tier green again and keeps it reliable. Same method as P6.5 B.1.

### A · The 41 reds
1. **Rerun each red file alone, on this tree** (the Lab on 8642). Only what is red alone counts. Write each file's result in `p67\reds.md`, as you go.
2. **Sort each red that stays red into one of three kinds:**
   - **The environment:** the worktree lacks files that git ignores, so the test failed there and passes here. Name each such file.
   - **Stale:** the test points at a part that P6 moved, redrew or renamed. Update the selector or the expectation, and say what moved. Or retire the check, naming the test that already covers it.
     - Retire only when a named check covers the same thing.
     - No check is weakened to pass.
   - **A real bug:** fix it at its owner, and say what was wrong in one line.
3. **The 41 files, and what the run said:**
   - **Crashed before their checks** (a control not found or not visible):
     - test10a;
     - test10m: Settings' `voice|azure-sonia-raquel`;
     - test11m;
     - test8k: a select, line 103;
     - test9o: the `guide.music` row's label;
     - test9p, line 225;
     - test9w: a fill, line 222.
   - **The Editor's tables, moved in P6:**
     - test11n, test11o, test11p, test11t: 1.1's audience table, whose rows they no longer find;
     - test9x [settings]: the foldouts' rows.
   - **The voices:**
     - test10n, test10p, test10q, test9x [voice]/[audit]: Sonia · Raquel's offer and the coverage;
     - test10m.
     - Check whether the recordings were in the worktree first: `voicebench/out-private` was copied, but `assets/media` and `assets/mascot` (ignored) were not.
   - **The redrawn blocks:**
     - test12c: reuse, audio, quiz, status;
     - test12f: Compare's rows, still naming Lisbon Cathedral;
     - test11d [reach-card]: Video play;
     - test11y [album]: Collect;
     - test12a: [3d] Starting angle reaching the three hosts, [360] a real drag.
   - **The base signatures:** test11l [same]/[one] and test11s [same]. P6 is meant to change them, as in P5.0 and P6.5. Record the base again on this tree, and say so.
   - **The guide and Azu:**
     - test9sf, test9sg: Azu over the words after a quick step jump;
     - test9da;
     - test9f [the stage];
     - test9h [room];
     - test9v [written];
     - test9z [chip];
     - test9x [tap here];
     - test11g [azu-place];
     - test9b, test9ea, test9g, test9i, test9k;
     - test8j, test8m, test8q, test8z.
   - **Other:** test10f [list], the assets/ list.

### B · A reliable FULL tier
1. **The test copy needs the ignored files.** The Architect's FULL run makes a git worktree, and it copies only `keys.local.js` and `voicebench/out-private`. Add one list to the Lab of the local, ignored paths a test copy needs, for example `tests/local_paths.txt`, and say in the README how a copy uses it. Never list a key file's contents. Each path is copied, never committed.
2. **The tier's time:** the full set took 209 min. List the ten slowest files with their times. Propose cuts, each naming the test that already covers it. Make no cut this round; they are a decision for the developer.

**Out of this round:** new designs; Unity; P7.

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §5, calls 16, 17 and 64 to 83;
- `scratchpad\p60\P6_PLAN.md`;
- `scratchpad\brief_p65.md` B.1, the same method.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan:** `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.18.0, with §0.1 ("Edit in place").

**Setup:**
- `python build.py` must show every check at 0. The ratchets only go down.
- **No git writes** of any kind: no add, commit, stash, worktree or checkout, even with no paths. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p67\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start, by its pid. Never stop a process you did not start.
- **No other test run shares the PC this round.**
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.
- If you watch a run with tail or a loop, stop it before you hand back.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels" (the guarded runner).

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `blocks/`, `components/`, `core/`, `world/`, `media/`, `editor/`, `guide/`, `tests/`, `tools/`, `build.py`.
- **Budget:** one round. If it runs low, stop at a green point and write `p67\HANDOFF.md`, with the files left.
- **Order of work:** A.1 for every file first (the sorting), then the real bugs, then the stale ones, then B.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **Every one of the 41 files passes alone,** or is in `reds.md` as the environment with the missing file named.
2. **Each real bug** is fixed at its owner. Each test changed or retired names what moved or what covers it.
3. **The local paths list** exists, and the README says how a test copy uses it.
4. **The ten slowest files** are listed, with the proposed cuts.
5. **Docs:**
   - EDITOR_INDEX, if a node changed;
   - PROTOTYPE_STRUCTURE;
   - README;
   - the merge plan's "P6.7 done";
   - the tracker.

LOOK: a capture only where a real bug changed what the visitor or the Editor shows, before and after. Use Premium and Playful, light and dark, PT at text L, and the Editor on its dark skin.

TESTS. One run at a time, each under the guard:
- each of the 41, alone;
- the core tier once at the end (`node run_tests.js --core`), since you touched shared tests;
- the full self-test, once at the end (`runtest8.ps1` with no `-tabs`), with its time and each walk's peak.

Use real input where there is a screen. Leave no run going when you hand back. Send ONE final report.

Final report:
- the table of the 41: the kind, and in one line what was done;
- the real bugs, each in 2 lines;
- the files changed;
- the captures' paths, if any;
- the test counts, the core's result, and the self-test's time and peaks;
- the ten slowest files and the proposed cuts;
- the decisions, each with its options and your recommendation;
- anything open;
- the round's time, and how much of it was tests;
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


