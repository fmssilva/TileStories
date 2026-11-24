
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


## `And now: Lab round -- merge P6.8 (the last FULL reds: the 4 lines, the slow frames, the 360 after the 3D; the safe cuts), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P6.7 (07f8d84) brought 26 of the FULL tier's 41 reds to green and fixed three real bugs. Its report is in the merge plan's entry 84 and in `scratchpad\p67\` (`reds.md`, `HANDOFF.md`, `probe1.txt` to `probe6.txt`). Read them first.
- The developer then made call 85. Read it with calls 83 and 84.

**The PC (call 77 c, read first):** this is a 16 GB laptop, and the developer had to restart it twice when test runs grew to 8 GB.
- One heavy process at a time: one Edge or Playwright run, never two.
- Every self-test goes through `tests/runtest8.ps1`, with its memory guard.
- Before every timed run, check that free memory is over ~3 GB and the CPU is under ~40 %.
- If a run gets close to its guard, stop it and say so. Do not wait it out.

**This round adds no designs.** It turns the last 15 reds green, so that P7 starts with the FULL tier green.

### A · The 4 lines (call 85 a: approved)
1. P6.6's intro stride gave the Ribeira tour's 3D and 360 steps new intro lines in EN and PT: 4 lines, with no recording in the two Azure sets.
2. **Approved spend: these lines only,** in Ryan · Duarte and Sonia · Raquel. That is 8 Azure renders, about 400 characters.
   - Before you render, list the lines `voicebench/render.py` would render, with their characters, and write the list in `p68\render_plan.txt`.
   - If the list holds more than 8 renders or more than 600 characters, stop and report it. Render nothing.
   - No other generation: no ElevenLabs, no images, no other lines.
3. Pack the sets again (`voicebench/pack.py`). Then test10m, test10n, test10p, test10q and test9x [voice] must pass alone.
4. Never print or copy the keys. `render.py` reads them from where it already does.

### B · The slow frames (call 85 b)
1. **Find what makes the page slow.** With the card's 3D or 360 in view, the headless page runs at 1–3 fps, and under 1 fps on the Lisbon panorama. P6.7's probe 5 showed that turning off backdrop-filter, hiding the canvases, or Calm doesn't change it.
   - Trace one slow frame (Chrome's performance trace through Playwright, or a `PerformanceObserver` on long tasks).
   - Name the owner of the cost.
   - Fix it there if the fix is in the Lab. A visitor on a slow phone would feel the same frames.
2. **The placement checks wait for the tour's own landing:** test9da, test9sf, test9sg, test11g, test9h, test9v and the wall bubbles in test9f, test9g, test9k and test9x [tap here].
   - Each check waits for the event the tour sends when its scroll has landed, if there is one, and then measures. If there isn't one, add it at the tour's owner (`guide/autotour.js`, or wherever its scroll ends).
   - A check that is still red after the landing is a real bug. Fix it at its owner: Azu's place, or `gdSolve`'s choice for the bubbles.
3. **test12a [360]:** the 360's full screen never reports ready after the 3D's full screen. See `media/stage.js`, fix it at its owner, and say what held it.
4. **test9f's 15-minute scene:** "Tap a marker" never shows. Find out why and fix it at its owner.

### C · The quiz showcase at the written tour's end (call 85 c)
- The quiz showcase is 499 px tall against 424 px of room above the What next? panel.
- **Decision: the showcase's head must be in view,** its question and its answers whole, above the panel. The rest of the quiz may run under it, reached by scrolling.
- Change where the tour stops, at its owner. Change test9v [written] to say this, with the reason (call 85 c).
- Captures, before and after: the end of the written tour, in Premium and Playful, light and dark, PT at text L.

### D · The safe cuts (call 85 d)
Only these four. Each one names what still covers the cut part, in a comment at the check:
- test11t [pace] / [ratio]: re-sim on 2 combinations instead of 5. The 6 are covered by [same].
- test9db: press one row per foldout, and check the rest with `rowDemoOf`. Covered by test9n's NO DEMO and the self-test. Do the same in test9dc if it shares the code.
- test9ja: 2 of its 4 audience × language combinations. Covered by test11t [same].
- test9v: press the demo button on 3 rows only. Covered by the test9n / test9db demos.

Leave test12j as it is (call 83 a). Make no other cut. Give each file's time before and after.

**Out of this round:** new designs; Unity; P7.

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §5, calls 16, 17, 64 to 85;
- `scratchpad\p67\` (`reds.md`, `HANDOFF.md`, the probes).

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan:** `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.18.0.

**Setup:**
- `python build.py` must show every check at 0. The ratchets only go down.
- **No git writes** of any kind: no add, commit, stash, worktree, reset, restore or checkout, even with no paths. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p68\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start, by its pid. Never stop a process you did not start.
- **No other test run shares the PC this round.**
- **Captures:** take them after the entrance motion has settled.
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.
- If you watch a run with tail or a loop, stop it before you hand back.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels" (the guarded runner).

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `blocks/`, `components/`, `core/`, `world/`, `media/`, `editor/`, `guide/`, `mascot/`, `tests/`, `tools/`, `voicebench/`, `build.py`.
- **Budget:** one round. If it runs low, stop at a green point and write `p68\HANDOFF.md`, with the files left.
- **Order of work:** A first, then B.1, then B.2 to B.4, then C, then D.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **The 15 reds of P6.7 pass alone.** If any can't, it is in `p68\reds.md`, with what holds it and the next step.
2. **The slow frame's owner is named,** and fixed if the fix is in the Lab. Give the fps before and after with the 3D, the 360 and the Lisbon panorama in view.
3. **The quiz showcase's head is in view** at the written tour's end.
4. **The four cuts are made,** each naming what covers it, with the times before and after.
5. **Docs:**
   - EDITOR_INDEX, if a node changed;
   - PROTOTYPE_STRUCTURE;
   - README;
   - the merge plan's "P6.8 done";
   - the tracker.

LOOK:
- C's captures;
- any real bug's fix that changes what the visitor sees, before and after.

Use Premium and Playful, light and dark, PT at text L, and the Editor on its dark skin.

TESTS. One run at a time, each under the guard:
- each of the 15, alone;
- each file you cut, alone;
- the core tier once at the end (`node run_tests.js --core`);
- the full self-test, once at the end (`runtest8.ps1` with no `-tabs`), with its time and each walk's peak.

Use real input where there is a screen. Leave no run going when you hand back. Send ONE final report.

Final report:
- the 4 lines: what was rendered, its characters, and the five voice files' results;
- the slow frame: its owner, the fix, the fps before and after;
- the table of the 15: what held each, and what was done in one line;
- the real bugs, each in 2 lines;
- the cuts, with the times before and after;
- the files changed;
- the captures' paths;
- the test counts, the core's result, and the self-test's time and peaks;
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


