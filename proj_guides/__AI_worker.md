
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


## `And now: Lab round -- merge P8.5 (Azu at Full, the gesture's size, the wave at the start; the FULL tier's reds), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- **P8 is closed** (P8.0-P8.4, last 80d9d19; call 101).
- **The developer made call 102. Read it:**
  - (a) with the guide's panel at Full, Azu changes place with the fade, and the panel's small Azu plays the gesture;
  - (b) Azu grows to 1.25 while an Expression gesture plays;
  - (c) the wave at the tour's start plays before the words show.
- **The FULL tier ran on 80d9d19, by the Architect alone:**
  - the self-test passed: ok=3051, bad=0;
  - every mutation turned something red;
  - **31 of 125 test files have reds,** listed in `scratchpad\full_out_80d9d19\reds.txt`, with the per-check results in `full.json` beside it.
  - Compared with the last FULL (656dd52): 17 of these files were red then too, 14 are new, and 24 that were red then are green now.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Every self-test goes through `tests/runtest8.ps1`.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.
- **The rerun of the reds is long:** run it as ONE background script that runs the files one at a time and prints a summary. Never two at once.

### A · Call 102
1. **(a) The panel at Full:**
   - Azu's change of place uses the fade, not the hop, while the panel covers it.
   - Expression gestures play on the panel's own small Azu (its avatar in the panel's head), so they are seen. Name how the avatar plays a gesture: the live canvas moved there, or a still pose swap. Say which reads at its size, and why.
   - Unity: the panel's avatar is a RenderTexture or a second camera's view; name it.
2. **(b) The size while a gesture plays:**
   - The figure grows to 1.25 over the gesture's start and back at its end, eased, centred on its feet, so it does not move off its place.
   - The placers keep the grown figure's box clear of words. If the grown box would cover words, it does not grow; say how often that happens on the Ribeira Palace's tour.
   - Never under Reduce Motion. Under Calm, 1.1.
   - It is a knob of the Expression family in 7.1 › Gestures, with its mark.
3. **(c) The wave at the tour's start** "arrives with its words" (as a tip's gesture does) and plays before the first words show, even with the voice off. After it, the reading rule holds.
4. **THE LOOK:**
   - point, wave, think and shrug at 64 px and grown, side by side, explorer and soldier;
   - the panel at Full with the avatar's shrug and celebrate.
   - The developer judges from the prints.

### B · The FULL tier's reds (every one, at its lowest owner)
- **Read each red check in `reds.txt`, then rerun its file alone in the main tree** (not a worktree). Sort each red into one of these:
  1. **A real bug:** fix the code;
  2. **A stale check:** the design moved on in a round the FULL tier never ran (P7-P8: the 2D sources removed, the new clips, the Request step, the edge lean). Update the check to today's design and its call, and name the call. **Never loosen a tolerance or delete a check to make it green;**
  3. **Load only:** green when run alone twice.
- **The groups the Architect sees** (confirm or correct each):
  - **The clip contract** (test8w, test8x): "seven clips" is now twelve or more since P8.2-P8.3. Today's contract is the model's required clips list.
    - `azu_tile.glb` lacks the new clips. Say whether it is still used anywhere. If it is not, it goes (with the developer's approval: list it as a question). If it is, `add_clips` keys it.
  - **The edge lean against the guide's target rules** (test9s, test9sc, test9sd: [44 px] and [inside], `button.azfab` and `div.mascot`):
    - The edge lean stands partly outside the phone by design (call 96).
    - Its tap target must still be at least 44 × 44 inside the phone. Extend the hit area inward, and keep the drawn figure as it is.
    - The check counts the hit area inside the phone. Update [inside] to say the figure may pass the edge only in the edge lean, and its hit area may not.
  - **test9s's contrast:** "Guide" on the card's guide button in dark is 4.49:1; it must be ≥ 4.5. Fix the token, not the test.
  - **The voice** (test10m and test9da crash on the Sonia · Raquel pick; test10n, test10p, test10q, test9x [voice]):
    - The registry has 601 lines and `voicebench/script.json` 575: run `export_script.js` (it renders nothing).
    - Then count, per voice set and language, the lines with no recording, and which round added them (P8's rung, Request and Secret lines, ...).
    - **Render nothing.** The Architect asks the developer to approve a render with those counts.
    - The tests that need full coverage stay red until then. Say which, and why.
    - The two crashes must not crash: a set that left the offer is not pickable, and the test then says so as a check.
  - **The guide's placement and hops** (test9ja, test9z, test11g, test9da's step g1, test9g's ✦ after 4 pokes): P8.1 changed the hop and the places. Check each against calls 95-96.
  - **The Request / quiz** (test9ja's ghost finger on Before / After, test9w, test9f, test9h): P8.4 made the before-and-after a Request (the hand leaves it to the visitor). Check each against call 100 d.
  - **The Editor's lists and demos** (test9x [settings], test9g's 82 rows, test9db, test9ea, test9r, test11v's 17 kinds, test10g's additions, test11l's 48 signatures): the P8 rows. Each new row has its ▸ demo and its ? help.
  - **The others** (test8q, test9a, test9n, test11w, test11x, test12a, test12m): sort them.
- **The table in the report:** file, check, sort (bug / stale / load), what changed, and the call it follows.

**Out of this round:**
- voice renders and new sounds;
- new gestures;
- Unity;
- the FULL tier (the Architect reruns only the red files after this round).

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report; the Architect edits it), `LANG_MOTION_MAP.md`, `COMPONENT_MAP.md`, `STATE_MAP.md`, `VOICE_MAP.md`.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p85\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet). One may sort the reds by reading the checks and the calls before you rerun anything.
- **Budget:** one round. If it runs low, stop at a green point, write `p85\HANDOFF.md` with the reds table so far, and say what is left.

WHAT (acceptance):
1. **Call 102's three items** are built, with prints.
2. **Every one of the 31 files is green when run alone,** or red only for the missing recordings, with the counts for the developer.
3. **The reds table,** each red with its sort and its call.
4. **The merge plan's "P8.5 done"** and the tracker.

TESTS. One run at a time, each alone:
- the round's own A checks, added to the Azu file they belong to (test12k for the director's size and the wave; test12m for the panel's avatar), with MUTATE;
- **the 31 files from `reds.txt`,** in one background script, one at a time;
- test12k-test12n;
- **the full self-test once,** with its time and peaks.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed and deleted;
- the prints' paths;
- the reds table;
- the voice counts (set × language: lines missing, the round that added them);
- the test counts, and the self-test's time and peaks;
- EDITOR_INDEX changes;
- the decisions, each with its options and your recommendation;
- the questions for the developer (the render first, with its counts);
- anything open;
- the round's time;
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


