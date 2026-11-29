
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


## `And now: Lab round -- 80 → 100 % · The wall and Time (calls 178, 207, 208), proj_guides\_4.11_Unity_Plan_Input.md §8.1, §8.2`
GATE: Lab.

**Where we are:**
- **P10.13 is done and reviewed (items 206, 207):**
  - The full tier ran alone, with every red sorted and a new baseline.
  - The matrix (16 rows by 14 columns) is played through the real controls.
  - `_4.11_Unity_Plan_Input.md` is written.
  - The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **The 80 → 100 % phase begins.** It goes domain by domain in `_4.11` §6's order: Services and the wall, then Time, the map, the card's time and today, stories and moments, routes with Search, play, the album and the end, and several phones.
- **This round is the first: the wall and Time.** Services has no item of its own (§8.11).
- **The Architect decided, with the developer out (item 208, to confirm):**
  - `_4.11` §9 question 3: the Lab-tagged items come first.
  - Question 9: the day's looks fold into the effects' Looks by kind.
- **Read first:**
  - `_4.11` §1 (the wall's and Time's rows), §8.1 The wall, §8.2 Time, §8.12 (the rows below) and §9 question 9;
  - call 178 (the 80 % rule: "To 100 %" is this phase) and items 206-208 of `_4.2_Lab_Merge_Plan.md`;
  - `_4.8` (the Time study: T1-T5) where an item names it;
  - `lab_src/README.md` "Levels" and `tests/README.md`;
  - `PROTOTYPE_STRUCTURE.md` and `EDITOR_INDEX.md` (3.1 › Time, 5.2 Looks).

**Media:**
- **$0. No paid calls.**
- Pictures and sounds come only from public-domain or CC0 sources. At most 1-2 drafts each, picked for wow, with the source and licence in the media record (memory "prototype media: drafts only").
- The Architect renders the Ryan · Duarte voices of any new line.
- No size or performance work.

**The PC:**
- One heavy process at a time, under the `...\scratchpad\HEAVY_RUNNING` lock.
- Before a run: free memory over ~3 GB and CPU under ~40 %. Check for strays before and after.
- Long loops go in ONE background script, never under Monitor.
- Never delete a file you did not create.
- Keep the tracker current after each sub-step.

### Build (each item to 100 %, or a line saying why it stays: Unity, the historian's content, a paid asset)
0. **The review's note (item 207):**
   - The wall's ✦ menu holds every domain's row and now scrolls inside its room.
   - At text L its rows had squeezed into each other. Fixed with `flex-shrink:0`; test9s [rows] guards it.
   - **The matrix's `mxShown` checks only a part's width:** add "no row inside it overlaps the next" so the matrix catches this kind of break itself. test14v-y follow.
1. **The day's looks, one look system (question 9):**
   - `D.wall.dayLooks` (Dawn, Dusk, Night) fold into the effects' Looks by kind: one family, one Calm / Reduce Motion / still declaration each. `tools/effects_check.js` and test11v follow (§8.12: "Looks by kind 18; the budget check").
   - **Dusk's warm grade reads faintly at 390 px:** tune it in Library › 5.2 › The time of day.
   - **The 17 "NO EFFECT" rows of the day's looks' grades** (the self-test's bad) get their demo: a look's frame on the phone.
   - **The Day axis becomes cyclic** (night → dawn forward), one dial per wall. Fun gets a lever and the guide yawning at night.
2. **The time state, safe:**
   - `G.time` holds stop ids, not indices, so an Undo that adds or removes a stop never sends the wall home.
   - The fixed rules become data with their rows:
     - home after a 30 min pause;
     - one control on screen (the time control and the city bar are never open together).
   - The Timeline block's "Now" picture and the Header's Split then and now become data (today, code literals).
   - Calm's growth goes "an era at a time".
   - Fun's ruler: the first tick's words are no longer clipped at the track's left end.
3. **The card in time:**
   - C3's reorder: When-tagged blocks and rows come first in that year.
   - The condition line ("In 1758: in ruins").
   - Fun's picture ticks and the guide holding a lever.
   - Expert's era bands, the true-spacing switch and the durations.
   - A step's stop picker per step (3.3.8). Fun's lever and the Expert's date said aloud.
4. **The zoom and the day:**
   - The zoom's own pictures: Le Bas's engravings (public domain), 1-2 drafts. A use can be tagged to a zoom hour.
   - Lit like now: the sunset's minute (Expert) and the museum's opening hours.
   - S1's beds: dawn birds and a night watchman. 13 June and Christmas: CC0 library sounds only.
   - Before and After's Two stops: the other stops show the place's tiles.
   - G1's fly-back: the cards land on the track as marks.
   - J3 as a 6.3 journey: a rebuilding line after the quiet. The eyewitness quotes stay listed, as they wait for the historian.
5. **Play through time:**
   - **The loupe:** Expert's How we know for each change, the edge arrow, a fade-in, and the glass inside a scene or a story.
   - **What changed:** Expert's change list per region, and the Time detective stamp's art.
   - **A day in 1700:** the bells' hour names (Expert), Fun's guide waking the city, and its 6.3 row (Along: the day is data).
   - **M1:** the model's sink is a cut, and the rise follows the replay. The gaiola at 1758 stays listed (its Blender model).
6. **The wall:**
   - **Label crowding** where several long "· until 1755" names meet on the long wall: a shorter Lost tag, or the tag on focus only.
   - **The spots' words** go on focus only at small sizes.
   - **The stray `drawImage` with a 0-size canvas** at camera zoom 0.3: find it, or prove it cannot happen.
7. **This domain's bin (c) reds** (`_4.11` §8.12):
   - test10r: `reduceMotion()` is called outside the motion service (geo-rise and others). Ask the service.
   - test11v: the effects check, done with 1.
   - test11m's `time_` word key in time-loupe.js.
   - Any other red file that 1-6 touch.
   - A stale expectation: update the test, never the feature, and name the call that changed it.

### Tests
- **The feature tests of every file touched**, each rerun alone. Then the matrix's time rows: test14y (the acts, A day in 1700) and test14x (Guess the year). Also test14g, test13z, test10x, test10y and test9x.
- **The core tier is due:** P10.13 was the full tier, and this is the next round. Do not run it this round.
- **The print `t100\cap\time100.png`:**
  - the day's four looks on the wall at 390 px (dusk visibly warm);
  - the cyclic dial;
  - the card at 1758 with its condition line;
  - Fun's and Expert's rulers;
  - the zoom with its engraving;
  - the loupe's How we know;
  - the long wall's labels before and after.

**Out of this round:**
- the other domains;
- Unity code;
- paid media;
- size or performance work;
- items tagged Unity, which stay listed.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\t100\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current: its "To 100 %" list carries the items left.
- Tick `_4.11` §8.1 and §8.2's items done, with the round's name.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one long round. If it runs long, finish 0-3 and hand off 4-7 in the tracker. Order: 0, 1, 2, 3, 6, 7, 4, 5, then the reruns.

WHAT (acceptance):
1. **§8.1 and §8.2's Lab items are each done, or carry a line saying why they stay.**
2. **One look system:** the day's looks are Looks by kind, dusk reads warm at 390 px, and every grade row has its demo.
3. **The time state holds ids,** and its rules are data with their rows.
4. **The matrix catches overlapping rows.** test14v-y are green alone, twice.
5. **The merge plan has "80 → 100 % · The wall and Time done"** (the next free number; re-read the file's end; the last is 208), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- any new lines;
- what stays in "To 100 %" and why;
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


