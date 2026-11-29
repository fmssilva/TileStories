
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


## `And now: Lab round -- P10.13 · The whole prototype fits together: the matrix pass, the FULL tier alone, and the Unity plan's input (calls 115, 137, 178, 205), proj_guides\_4.5.1_Route_Flexibility_And_Roadmap.md`
GATE: Lab.

**Where we are:**
- **The foundations are done:** B1 When, B2 Where, B3 The beat.
- **The 80 % rounds are all done:**
  - **Routes:** story and topic routes, the Butterfly.
  - **Time:** the zoom into 1755, the day (a circle), time in the card.
  - **Stories:** the shelf, the weave, the endings, S2 and S3.
  - **The map:** You are here, the arrow, Go see it, Today's city, the Baixa from the painter's eye.
  - **Play and extras:** the loupe, a day in 1700, Guess the year, several phones.
  - The merge plan's last items record them. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is P10.13** in `_4.5.1` §6 and §6.1.1: "The whole prototype fits together".
  - The matrix pass over every route, game and moment.
  - **The FULL tier, alone.**
  - The Unity plan's input.
  
  **It builds no new feature.** It finds where the domains built one by one collide, and fixes those seams. What follows is the 80 → 100 % phase, domain by domain.
- **Read first:**
  - `_4.5.1` §6 (P10.13's row) and §6.1.1;
  - calls 115 (a: no Unity work until the whole prototype is finished, then a global structure and a defined plan), 137 (e: Search as your own route) and 178 (d: the 80 % rule; the old FULL list moves to the last phase, except reds that block a round);
  - call 205 (Play and extras' questions, decided by the Architect) and item 204 (its review: the weak frames);
  - `lab_src/README.md` "Levels" (the full tier, the baseline, the 300 s rule) and `tests/README.md`;
  - `lab_src/PROTOTYPE_STRUCTURE.md` (the module table) and `lab_src/EDITOR_INDEX.md` (each "Unity PROPOSED" name);
  - the tracker's "To 100 %" list.

**Media: none. No paid calls.** The Architect renders the Ryan · Duarte voices of any new line. No size or performance work.

**The PC (this round is the heaviest of all):**
- **The FULL tier runs ALONE**, as ONE background script under the `...\scratchpad\HEAVY_RUNNING` lock, about 3.5 h plus the mutations.
  - While it runs: **no browser, no other test, no build loop.** Only reading and writing docs.
  - Keep free memory over ~3 GB and the CPU under ~40 % before you start it; check for stray processes before and after.
  - Never put it under Monitor (its expiry leaves the loop alive). Never run two heavy things at once: the PC froze twice.
- If you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test walk** beyond what the full tier itself runs.
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **Play and extras' answers first (call 205):**
   - **(2) The time games' switches move to 6.2 Games** (Guess the year, Which came first?), edited in place there; 3.1 › Time keeps a passive line "Games through time: in 6.2 ›". test10x, test10y and test9x follow.
   - **The map's City in 3D is now drawn from the buildings' footprints** (H8 take 2, 3366 footprints; the Architect, 89f7edd): its rise goes into the print, standing and rising, in the phone.
   - **test14i is flaky:** two different scenes each failed once today (geo_shore: the layer taps did not register; geo_time: the control at Today did not offer today's city), each green on its rerun alone. Find the race (bin a or b if a visitor can meet it, else c).
   - **Item 204's weak frames, checked first in the matrix:** A day in 1700's four hours must read as the Time round's looks do (Dawn, Dusk, Night with its floor, the lanterns): if the show does not drive the day's looks, that is a seam (a); the two phones' frame shows both phones; Ask's panel closes before the loupe opens (a seam if the loupe opens under it).
1. **The FULL tier, alone** (start it first, in the background):
   - `tests/runtest8.ps1`, then `node run_tests.js` (every file), then every mutation the tests name (`MUTATE=1`). One script, its output in `...\scratchpad\p1013\full\`.
   - Keep `TestResults`-style evidence: each file's last line and its reds, in one table.
   - **Sort every red into three bins:**
     - **(a) a seam:** two domains collide (for example a route's stack against a story's weave, the time state against a card, the map's badge against a tour step). Fix these in this round.
     - **(b) a blocker:** it stops a path a visitor takes at 80 %. Fix these too.
     - **(c) the rest:** older reds, single-domain polish, a stale expectation. Each goes to "To 100 %" under its domain, with the test's name and its first failing line.
   - **A test whose expectation is stale** (the feature changed on purpose in a later round): update the test, never the feature, and say which call changed it.
   - The results replace `tests_baseline.json` (a new baseline), after the fixes' files are rerun alone.
2. **The Unity plan's input** (written while the full tier runs: reading and writing only). A new study, `proj_guides/_4.11_Unity_Plan_Input.md`:
   - **The domain map:** each domain (the wall, the card, the guide, routes, time, stories, the map, play, the album and the end, the Editor, the services), its Lab modules, its lowest owner, and what it reads from the others. One picture plus a table.
   - **The PROPOSED names:** every "Unity PROPOSED" name in EDITOR_INDEX and the studies (`RouteState`, `RoutePlanner`, `StoryShelf`, `StoryWeave`, ...), each with its domain, what it owns, and the Lab module it comes from. Duplicates or overlaps are flagged.
   - **The data shapes:** the records the Editor writes (the wall, a place, a card's blocks, a story and its beats, a route, the time axes, the georeference, a media record, a question, a moment), each as a short schema, with the one home of each field.
   - **The Lab-to-Unity map:** each Lab technique that Unity will do another way (a canvas lighten → a shader's max(), a pre-rendered H8 → a live mesh or Google's 3D city, the BroadcastChannel → real networking, ...), collected from the rounds' reports and EDITOR_INDEX.
   - **Search as your own route** (P10.7b, call 137 e) as it stands in the Lab, and how it joins Make it mine.
   - **The "To 100 %" lists merged by domain** (the tracker's, plus the full tier's bin c), each item tagged Lab · Unity · both.
   - **The open questions** for the developer, each saying what the feature does first, with a recommended option.
   - It proposes a global structure; **the developer decides it** (call 115 a). No Unity code, no Unity project changes.
3. **The matrix pass** (after the full tier ends; browser work, under the lock):
   - **The rows:** every route (A tour of the wall, the topic routes, S5 the story route, the visitor's own route from Search), every game (the hunt, the quiz rally, put the tiles back, Fun's quest, Guess the year, the pairs, Where is this today?), every moment and show (the acts, a day in 1700, the reels, the stories on the shelf).
   - **The columns:** the four looks; Fun, Classic and Expert; Quick, Calm and Reduce Motion; text L; a detour and its return (the Butterfly, Ask, a card); time moved (the years, the day); two phones.
   - Played **through the real controls**, as the console's scenes (a new family `mx_*`, one per row, each stepping through its columns), never a separate test page.
   - Each cell: works · breaks · n/a. A break is sorted into the same three bins as 1. Fix (a) and (b).
   - The matrix itself is a table in `_4.11` (§ The matrix), the rows by the columns.
4. **The Editor fits together:** test10x and test10y green alone against EDITOR_INDEX; every row added in the 80 % rounds has its ▸ demo and its ? help (test9x). Fix gaps in place.

### Tests
- The full tier (1) is this round's main test. Then **each file a fix touched, rerun alone**, and the new `mx_*` scenes run twice.
- **The print `p1013\cap\matrix.png`:** a contact sheet with one frame per matrix row in its most demanding cell (Fun at text L, Calm, a detour mid-way), plus each fixed seam before and after.

**Out of this round:**
- new features;
- Unity code;
- any paid media;
- any size or performance work;
- the 80 → 100 % polish itself (it is listed, not done).

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p1013\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward and merged by domain.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one long round. If it runs long, finish 1 and 2 with the reds sorted, and hand off 3 and 4 in the tracker. Order: 0, start 1 in the background, 2 while it runs, then 3, then 4, then the reruns.

WHAT (acceptance):
1. **The full tier has run alone, with every red sorted:** the seams and blockers fixed, the rest in "To 100 %"; a new baseline.
2. **`_4.11_Unity_Plan_Input.md` exists:** the domain map, the PROPOSED names, the data shapes, the Lab-to-Unity map, Search as your own route, the merged "To 100 %" and the open questions.
3. **The matrix is played through the real controls and recorded in `_4.11`.**
4. **The Editor's index and rows agree** (test10x, test10y, test9x green alone).
5. **The merge plan has "P10.13 done"** (the next free number; re-read the file's end; the last is 205), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the full tier's numbers (files, checks, reds by bin) and its time;
- the prints;
- the fixes (each seam: what collided and how it was fixed);
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- any new lines;
- the "To 100 %" list by domain;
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


