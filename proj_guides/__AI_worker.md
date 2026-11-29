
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


## `And now: Lab round -- 80 % · Play and extras: a day in 1700, the time loupe, Guess the year, and several phones (calls 178, 202), proj_guides\_4.8_Timeline_Study.md`
GATE: Lab.

**Where we are:**
- **The foundations are done:** B1 When, B2 Where, B3 The beat.
- **The 80 % rounds done so far:**
  - **Routes:** story and topic routes, the Butterfly.
  - **Time:** the zoom into 1755, the day (now a circle), time in the card.
  - **Stories:** the shelf, the weave, the endings, S2 and S3.
  - **The map:** You are here, the arrow, Go see it, Today's city, the Baixa from the painter's eye, Where is it today.
  - The merge plan's last items record them. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is "80 % · Play and extras"** in `_4.5.1` §6.1.1. It covers:
  - `_4.8`'s **P10.T4** (journeys, a day in 1700, the time loupe) and **P10.T5** (games and Ask through time);
  - `_4.5`'s **E8** as **P10.12** (several phones, Lab only).
  
  This is the last 80 % round before P10.13.
- **Read first:**
  - **`_4.8_Timeline_Study.md`:**
    - J1, J2 (journeys and the show along the day);
    - W5 (the time loupe) and G3 (What changed);
    - V2 (journeys as a film);
    - M1 (the palace's model rises);
    - G2 (Guess the year), G4 (Fun's pairs), G5 (Ask's `set_time`), G6 (the postcard's stamp);
    - L2 (the era filters), C5 (the Gallery by date);
    - §5 the framework;
    - §6.2's P10.T4 and P10.T5 rows;
    - its question about the loupe.
  - **`_4.5_Wall_Experiences_Study.md`:** E8.
  - **`_4.5.1`:** §4.2 (the late joiner) and the P10.12 row.
  - Calls 178 and 202 (the map's questions, decided by the Architect).
  - B1's `world/time-plan.js`, `time-control.js`, `time-wall.js`; the Time round's `time-day.js`, `time-card.js`; the moments (6.3) and the acts (test14b, test14c); P10.10's postcard and visit card.
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.

**Media: $0 only.** The loupe and What changed use the palace's existing patches (P10.T1, H7, H3). The palace's rising model uses the existing H2 model or its renders; there is no .glb in the Lab beyond what already ships. No paid calls. The Architect renders the Ryan · Duarte voices. No size or performance work.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **Two phone frames double the page's load.** Test them in one page, never two browsers at once.
- **No self-test, and NOT the FULL or core tier.**
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **The map's answers first (call 202):** nothing to build. Facing stays as built; the footprints are the Architect's (do not query Overpass).
   Carry the map round's "To 100 %" forward untouched.
1. **The time loupe (W5) and What changed (G3):**
   - **First, a print** of the loupe on the palace (its patches before and after 1755) in two forms. Choose the one with the most wow, and record why.
   - The loupe is a glass the visitor drags over the wall that shows another time inside it (the Years stop picked on its rim).
   - What changed: the loupe finds the arcades on the palace by hand. Fun's "magic glass" finds three changes for a stamp.
2. **A day in 1700 (J2) and journeys (J1, V2):**
   - The show along the day: the wall's dawn to night with the city's uses (the market by day, the lanterns at night), in its Quick, Calm and Reduce Motion forms.
   - J1: journeys are 6.3 moments. The acts migrate onto them, and test14b and test14c must stay identical.
   - V2: a journey plays as a film in the reel host.
3. **The palace's model rises (M1):** before 1755, as the years sweep, using the existing model or its renders.
4. **Games and Ask through time (P10.T5):**
   - G2 Guess the year (Kind Year in the question bank; three guesses);
   - G4 Fun's pairs;
   - G5 Ask's `set_time` (Ask moves the wall: "show me the palace before the quake");
   - G6 the postcard's stamp (the wall's year on it);
   - L2 Explore's era filters;
   - C5 the Gallery by date.
5. **Several phones (P10.12, E8, Lab only, developer-only):**
   - A second phone frame in the Lab page (the preview bar's "Add a phone"), sharing the session through a BroadcastChannel (or in-page events), with only the clock and the events sent.
   - Scenes and shows play in sync; a find on one phone ticks for all; the shared route state.
   - The late joiner: "You joined at stop 4: hear the first three on the bench?"
   - No chat, no names.
   - 6.0 › Shared play: On · Off, its join words.
6. **The Editor** (`_4.8` §5.8, E8's row), edited in place, with no per-field override button. Every new row gets its ▸ demo and its ? help through the row demos (test9x checks it).
7. **New guide lines** (the loupe, What changed, a day in 1700, Guess the year, the pairs, Ask's time, the stamp, the joiner): EN and PT, Fun and Expert, warm, never "Now + name". Register them only.

### Tests (each alone; the feature's tests)
1. **A Node test** with MUTATE on each rule:
   - the loupe's stop pick;
   - What changed's three finds;
   - Guess the year's scoring (close · right);
   - `set_time`'s parse;
   - the era filter;
   - the session's events (a find ticks once per phone; the late joiner's rest view).
2. **Scenes, through the real controls:**
   - **`tm_loupe`:** the loupe finds the arcades by hand.
   - **`tm_journey`:** a journey as a moment; the acts identical.
   - **`tm_dayshow`:** A day in 1700 in its Quick, Calm and Reduce Motion forms.
   - **`tm_guess`:** three guesses.
   - **`tm_ask`:** Ask moves the wall.
   - **`mp_two`:** two phones in sync, a shared find, the late joiner.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These must stay green alone: test14b, test14c (the acts), test14j, test14k, test14l, test14m, test14o, test14q, test14r, test14s (the map's), test8u, test9x, and the files this round touches (name them).
4. **The print `play\cap\play80.png`:**
   - the loupe (both forms first, then the one chosen);
   - What changed;
   - A day in 1700;
   - the rising palace;
   - Guess the year;
   - the pairs;
   - Ask's time;
   - the stamp;
   - two phones;
   - the Editor's rows;
   - the four looks, plus text L.

**Out of this round:**
- real networking (Unity);
- the FULL and core tiers (P10.13);
- Unity;
- any paid media;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\play\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-4 with their tests and hand off 5-7 in the tracker). Order: 0, 1, 2, 3, 4, 5, 6, 7, then the tests.

WHAT (acceptance):
1. **The loupe shows another time on the wall by hand,** and What changed finds the palace's changes.
2. **A day in 1700 plays from dawn to night** with the city's uses. Journeys are moments, and the acts are unchanged.
3. **Guess the year, the pairs, Ask's time and the stamp work.**
4. **Two phone frames share one session,** in sync, with a shared find and the late joiner.
5. **The tests are green alone and the print is made.** The merge plan has "Play and extras 80 % done" (the next free number; re-read the file's end; the last is 202), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines;
- the "To 100 %" list;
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


