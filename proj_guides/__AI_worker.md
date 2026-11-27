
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


## `And now: Lab round -- P10.7t the visit's time: importance, the real times and the Editor (calls 143, 145, 147), proj_guides\_4.6.1_Visit_Time_And_The_Search_Map_Study.md`
GATE: Lab.

**Where we are:**
- **P10.7c is done.** Its commit and lines are in review item 151, and the Lab is republished (version 29) at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is the engine of the visit's time.**
  - Read calls 143, 145 and 147 in full first. They are the developer's own design.
  - Then read `_4.6.1` v1.1: §0, §5 (the arithmetic and its fixtures in `scratchpad\s461\`), §6.2-§6.4 (the framework, the migration M3, the `route-plan.js` changes), V3 (a place's importance is its hierarchy level's Priority), V8 (the one estimator), V9 (the Editor) and V10.
  - Then read §9's P10.7t row, `_2.3_Marker_Hierarchy.md` (the hierarchy's rules, kept), and `_4.7` v1 §6.6 (the taxonomy: interests as a kind of Terms; on blocks, rolled up to the place).
- **The developer's design, in short:**
  - Each block has an importance from 1 to 10, plus Never. The playing order is always the author's order of a POI's blocks.
  - Quick, Normal and Deep (the dimension is named **Depth** / **Profundidade**; PT levels Rápida · Normal · Aprofundada) are references: the blocks of importance 1-3, 1-6 and all.
  - Each level's time is the **real** sum, never a target.
  - The visitor sets the time and the code fills to it. It takes blocks by importance, then by the place's importance (its hierarchy level's rank).
  - There is no floor and there are no automatic cuts.
  - The start screen keeps its visit-length choice. It sets the whole experience's Depth (which POIs by hierarchy, which blocks by importance), always preparing more than asked (for example one more hierarchy level and two more importance levels; the author's declarations).

**The PC:**
- **One heavy process at a time.**
  - Use the `...\scratchpad\HEAVY_RUNNING` lock.
  - Keep free memory over ~3 GB and the CPU under ~40 %.
  - Check for stray processes.
  - Run reruns as ONE background script.
  - If you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test, and NOT the FULL or core tier.**
- **From 23:30 tonight the Architect's FULL tier takes the lock (`architect-full...`) for about 4 h.** While it holds the lock, keep building and run no browser test. Wait for it to end before your own runs.
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build (`_4.6.1` §9's P10.7t row, with calls 145 and 147)
1. **The one estimator** (`lineSecs`, V8):
   - it uses the rendered word times when a line exists, else 170 words a minute;
   - it counts the steps that ask, the lines after a gesture, and a scene at its level's length.
2. **A block's importance** (`tags.imp`: 1-10 and Never) and **the migration M3 "wow first"** (§6.3; call 145 c: change the content freely so each feature shows well):
   - the M3 table as Lab data;
   - give the Lab's card tours a Deep worth having.
3. **A place's importance is its hierarchy level's rank** (V3, call 145 d):
   - `D.wall.levels[i].priority`, edited in Marker Config › 2.2 as a Priority row with a passive "Used for" line;
   - one reader, `levelRank(p)`, for the fill, the finder's tie-break, the pointers and the labels;
   - keep `_2.3`'s rules.
4. **Interests on blocks** (call 145 g, `_4.7` §6.6):
   - interests become a kind of Terms (8.2) with the seven: Architecture, Daily life, Power and politics, Faith, The sea and trade, The earthquake, Art and tiles;
   - a block's Topics row becomes Interests (pickers in place);
   - `placeInterests(p)` rolls them up to the place, weighted by each block's seconds;
   - **the `rtValue` fix:** compare the visitor's interests with the place's interests, never with its categories, and use `levelRank(p)`;
   - correct EDITOR_INDEX's E7 row in your report.
5. **The fill** (§6.4):
   - `routeUnits`, `routeFillOrder`, `routeTellAt`, `routeNotchFor`, `routeLevelTimes`, `routeRefill`, `routeOverNotice`, and `routePlan` on a target (block by block, call 143 f);
   - **retired:** `ROUTE_PACE`, `routeStopTrim`, `routeFit`'s shrink and drop, the floor, `routeLate` as a cut (the late joiner and the visit clock become information only), App › 1.1's minutes, the stops cap and the stop budgets;
   - name each removal.
6. **The start screen's length as the experience's Depth** (call 147 a):
   - the length chosen at the start sets which POIs show (by hierarchy) and which blocks inside them (by importance), in the detail card, the markers and the search;
   - it always prepares more than asked: +1 hierarchy level and +2 importance levels by default, as the author's declarations in App › 1.1;
   - it uses the same three-level form with the real times.
7. **"Classic" becomes "Normal"** in every visitor-facing word (the code key `classic` stays). The dimension is named Depth / Profundidade.
8. **The Editor** (V9, call 143 b):
   - **On each block's collapsed row**, an importance dropdown: click once to open a small table of 1-10 (plus Never), coloured by the default group (Quick 1-3, Normal 4-6, Deep 7-10); click again to pick it. Drop any Rank mode.
   - **The place's own importance** is its level, shown in place.
   - **The passive times:** each place's and each route's three real times; 6.1's three times; the passive checks.
   - No per-field override buttons.
9. **New guide lines:** only the words the start screen's Depth needs (EN and PT, Fun and Expert, warm). Register them; do not render. The visitor's panel and bars come in P10.7d.

### Tests (each alone; the feature's tests)
1. **A Node test with `_4.6.1` §5's fixtures** (the developer's numbers), with MUTATE on each rule:
   - the M3 table;
   - the wall tour at 2.0 / 4.8 / 6.2 / 7.2 min with Ryan;
   - the list at 1.2 / 3.7 / 4.8 / 5.8;
   - 27 notches, with Quick at 10, Normal at 20 and Deep at 26;
   - the authors' order kept;
   - Normal without the Domed church at 5.1;
   - the 20-place example's 13.7 / 57.7 / 76.6 / 90.0 and 30.1 min;
   - swapping two levels' Priority changes the fill's place order and the finder's tie-break;
   - the interest bonus now fires.
   - Adjust a fixture only where M3's content changed, and name it.
2. **A console scene `vt_rank`** through the real controls: open a place's block row, use the importance dropdown (two clicks), and the passive times change; change a level's Priority, and the fill order changes; pick a shorter length at the start, and a card shows fewer blocks while a deeper one is still reachable.
3. **The feature file**, with MUTATE. These stay green alone: test13n, test13m, test13l, test13j, test13h, test12v (the route's runner), test12u (planner checks: update them to the new model and name each retirement), test13c (the late joiner is information now), test11y and test8q. Run the new file twice.
4. **The print `p107t\cap\time.png`:**
   - the dropdown's table in the four looks;
   - the passive times;
   - the Priority row;
   - the start screen's Depth;
   - a card at Quick against Deep.

**Out of this round:**
- the visitor's level panel, time control, place bar and the time left during a tour (P10.7d);
- the graph and the medals (P10.7f);
- the in-tour asks (P10.7g);
- the FULL and core tiers (the Architect's);
- Unity;
- paid media.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p107t\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send the EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 1-5 with their tests and hand off 6-9 in the tracker). Order: 1, 2, 3, 4, 5, 7, 8, 6, 9, then the tests.

WHAT (acceptance):
1. **One estimator gives real times;** blocks carry importance, and places rank by their level's Priority.
2. **The fill works block by block to a target,** in the developer's order; the retired pieces are gone and named.
3. **Interests are on blocks,** and the interest bonus fires.
4. **The Editor's dropdown and passive times work,** and the start's length sets the experience's Depth with the extra levels.
5. **The tests are green alone and the print is made.** The merge plan has "P10.7t done" (the next free number; re-read the file's end), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines;
- anything open;
- the time;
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


