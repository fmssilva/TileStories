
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


## `And now: Lab round -- P10.7 the quiz rally, the timeline sort and the route's stamps (call 140), proj_guides\_4.5.1_Route_Flexibility_And_Roadmap.md`
GATE: Lab.

**Where we are:**
- **P10.6 is done.** It was committed in 64d3728, and its lines were rendered in 76c6595 (review item 139). The Lab is republished (version 18) at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **The developer made call 140. Read it:**
  - the gaps, the tray, the story and the section names stay as built;
  - this round comes next;
  - the rounds go on without a pause;
  - **the FULL tier runs tonight from 23:30** (see The PC below).
- **This round is the P10.7 row of `_4.5.1` §6.** Read these first:
  - in `_4.5`: G5 (the timeline sort), G6 (the quiz rally, places as answers), G7 (the album: the route's stamps), the games' shared rules at the top of (G), and §5.1's "The game" row (a game as its own door, or as a layer on the tour);
  - D19 (the wall's question bank, planned: Places › The wall › Questions);
  - how the place banks (3.3.8), the quiz promise and finale, `game-ask.js`'s hints and the Timeline block work today;
  - P10.5-P10.6's games: `world/wall-hunt.js` and its `huntStart(why, host)` host pattern, `world/game-plan.js`, `world/wall-quest.js`, 6.0 and 6.2's `GAME_EDIT[kind]`;
  - the work plan's badges.

**The PC:** one heavy process at a time.
- Use the `...\scratchpad\HEAVY_RUNNING` lock. Free memory must stay over ~3 GB and the CPU under ~40 %. Check for stray processes. Run reruns as ONE background script. If you use helper subagents, at most one of them runs tests at a time, and always under the lock. No self-test, and NOT the FULL or core tier.
- **From 23:30 tonight, the Architect's FULL tier takes the lock (`architect-full...`) for about 4 h.** While it holds the lock, keep building and run no browser test. Wait for the lock to be free.
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
1. **D19 · the wall's question bank** (Places › The wall › Questions):
   - questions about several places ("Which of these survived 1755? Point at it");
   - each question has its answers as places (or regions), its choices for a picked answer, its explanation, EN / PT, Fun / Expert;
   - seed 8-10 good questions for the Lab wall; the place banks (3.3.8) stay with their owners and are read, never copied.
2. **G6 · the quiz rally (places as answers):**
   - the visitor answers by aiming at a place and holding it (the hunt's ring, via the host pattern), by tapping a place on the wall, or by choosing;
   - a near miss counts, and the ladder points;
   - **along a route:** a question at each stop (layered on the tour: §5.1's "The game" row), or one finale;
   - Expert keeps its score; Fun gets stars, Try again and co-op;
   - Quick plays 3 questions, Deep 8;
   - it pauses for Ask and a Solemn scene, and has a still form in the rest view;
   - **Expert's Play** offers the rally first and the hunt beside it;
   - Unity: `QuizRally` over `GuideQuestion` assets.
3. **G5 · the timeline sort:**
   - each stop gives a card ("1580s · the Torreão rises"), automatically from the places' Timeline blocks;
   - at the end the visitor sorts 4-6 cards on a strip (Fun: 4 with pictures; Expert: 6, including 1755 and the Pombaline years);
   - 3 tries, then the answer;
   - on the wall, each card flies back to its place in order (Reduce Motion: they fade);
   - uncertain dates ("c. 1500") are grouped into eras, so the sort is fair;
   - Unity: a UI Toolkit drag list, then the fly-back in world space.
4. **The route's stamps (G7):**
   - a route completed gives its completion stamp;
   - the work plan's badges become album stamps ("Explorer": the first route completed; name the others from the work plan);
   - Expert sees them as a plain count in You, with no stickers.
5. **The Editor:**
   - **6.2:** Quiz rally (which places, how many per length, scoring from 6.0, along a route or as a finale, Shown, Try) and Timeline sort (Automatic · from the timelines; each card in place; Shown, Try), as `GAME_EDIT` kinds;
   - **6.0 › Games:** the rally's scoring and the sort's tries, as code declarations;
   - **Places › The wall › Questions:** the bank as its accordion, each question in place.
6. **New guide lines** (the rally's start, each question, right / near / wrong, the explanations, the sort's start and its end, the stamps):
   - EN and PT, Fun and Expert where they play;
   - warm, never "Now + name";
   - register them only; the Architect renders them.

### Tests (each alone; the feature's tests)
1. **Node tests**, with MUTATE:
   - the rally's question choice per length;
   - a near miss;
   - the sort's eras and tries;
   - the badges' rules.
2. **A console scene `wt_rally`,** through the real controls:
   - Expert's Play opens the rally: a question answered by holding the ring on a place, one by a tap, one by choosing;
   - a near miss;
   - the rally along the Classic route (a question at a stop);
   - the timeline sort with a wrong try, then right, and the fly-back;
   - the "Explorer" stamp after the first route.
3. **A feature file**, with MUTATE.
   - test13h, test13g, test13f, test13e, test13d, test12v and test8q stay green alone.
   - Run the new file twice.
4. **The print `p107\cap\rally.png`:**
   - the rally (a question, holding the ring, right, a near miss) and the sort (the strip, a try, the fly-back);
   - each in Premium / Playful × light / dark, plus text L;
   - the stamps in the album and Expert's You;
   - 6.2's rally and sort opened;
   - The wall's Questions.

**Out of this round:**
- Search as your own route (P10.7b; the Architect's study `_4.6` is written alongside: do not touch it);
- Expert's quest;
- the sound walk;
- the FULL and core tiers (the Architect's);
- Unity;
- paid media.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p107\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send the EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round. Order: 1, 2, 3, 4, 5, 6, then the tests.

WHAT (acceptance):
1. **The bank exists:** D19 holds 8-10 questions with places as answers.
2. **The rally plays:** by holding, by tapping and by choosing; a near miss counts; it plays along a route and as a finale; Fun and Expert each in its own form.
3. **The sort plays:** 3 tries, eras, the fly-back.
4. **The stamps:** a completed route's stamp and "Explorer" land in the album.
5. **The tests are green alone and the print is made.** The merge plan has "P10.7 done" (the next free number), and the tracker is current.

Send ONE final report with:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the EDITOR_INDEX changes;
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


