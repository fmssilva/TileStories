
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


## `And now: Lab round -- The developer's notes: Feedback, session roles and the small adds, to "decided" (calls 225, 226), proj_guides\__night_diary.md (30 Nov, the developer's decisions)`
GATE: Lab.

**Where we are:**
- **The map is done in the Lab (items 218-225).** Time was done before it. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **A new rule from the developer (item 226; memory "prototype-done-when-decided"):** a feature is done in the Lab when it is **decided**, not when it is complete. That means five things are settled:
  1. its data shape (the records and the one home of each field);
  2. its Editor rows (where the author edits it, and how many clicks);
  3. its main flow, played through the real controls with the domains it touches;
  4. its look (one print per look);
  5. its Unity path, named.
  
  Polish, rare cases, final content and tuned values go to the Unity backlog. **This round builds every item below to "decided", never further.**
- **The developer reviewed a year of notes and approved a triage (item 226).** This round builds it.
- **Read first:**
  - `proj_guides/__night_diary.md`: the last two sections, "The developer back" and "The developer's decisions on the notes";
  - items 224-226 of `_4.2_Lab_Merge_Plan.md`;
  - `_4.11_Unity_Plan_Input.md`: §1 the domain map, §2 the PROPOSED names, §3 the data shapes, and §6;
  - `phone/shared-play.js` and `phone/session-plan.js` (several phones, P10.12);
  - the end's postcard and share (P10.10, `screen/` and `world/` modules), and the album's medals;
  - `lab_src/README.md` "Levels", `PROTOTYPE_STRUCTURE.md` and `EDITOR_INDEX.md`.

**Media and services:**
- **$0. No paid calls.** No network calls to any form or analytics service from the Lab.
- **Feedback "sends" in the Lab to a local outbox:** a list on the page, shown in the Editor, exportable as JSON. The real endpoints are Unity's: Web3Forms, Unity Analytics, a Google Apps Script sheet. Name them in the Unity path.
- Stickers and brushes are drawn in code or SVG (a $0 draft set), never fetched.
- The Architect renders the Ryan · Duarte voices of any new line.
- No size or performance work.

**The PC:**
- One heavy process at a time, under the `...\scratchpad\HEAVY_RUNNING` lock.
- Before a run: free memory over ~3 GB and CPU under ~40 %. Check for strays before and after.
- Long loops go in ONE background script, never under Monitor.
- To stop a batch, kill its whole process tree.
- Never delete a file you did not create.
- Keep the tracker current after each sub-step.

### Build (each to "decided"; each item's report says its data shape, its Editor rows, its flow, its look, its Unity path)
1. **A new domain, Feedback** (its own folder of modules, its lowest owner, added to `_4.11` §1 and §2):
   - **a. Content: correct and add.**
     - Every card and block gets "Suggest a correction" and "Add something".
     - A short form sends: where (place › block › field), the current text, the proposed text, the language and the app's version.
     - The message is readable by a person: the developer applies corrections by hand in the POI Editor, with no import.
     - **"Learn more" links** per place (Google Arts & Culture, the museum, a book, a documentary), as one block kind or one row family, the author's.
   - **b. The app: an opinion.**
     - At the end of the visit: 1-5 stars and a comment, asked once; the author sets when.
     - **Study mode** (an Editor switch, Off by default) adds the standard questionnaires, SUS and UEQ-S, at the end.
   - **c. Automatic metrics.**
     - **One event schema:** an anonymous id, the session, the event (a feature opened or completed, the time spent, an error), the audience, the look, the variant.
     - A consent screen before any metric (GDPR), with an anonymous id only.
     - In the Lab, the events go to the outbox and the Editor's live log.
     - **Unity path:** Unity Analytics for dashboards, plus a raw copy of study-mode events in a Google Sheet via a small Apps Script, one row per visitor, CSV for the thesis.
   - **d. A/B experiments.**
     - In study mode, the author marks which of a feature's existing options are compared (for example marker vs outline, Quick vs Calm).
     - The app picks one per visitor, keeps it for the visit, and logs it on every event.
   - **The Editor:** an App › Feedback tab section holding the form's endpoint name, when to ask, study mode, the questionnaires, the experiments and the consent text, edited in place.
2. **Several phones get roles** (phone/session-plan.js, P10.12):
   - **A Guide:** for example a teacher's tablet. It leads the years, the scenes and shows, and the route.
   - **Followers** choose Follow or Explore. Explore keeps their own view and time; "Back to the guide" re-joins.
   - **The museum's big screen is a follower with no camera:** one layout mock, a display of what the guide shows.
   - Roles are messages and a field on the session. Nothing typed or said leaves a phone, as today.
   - Played through the real controls (two phone frames, plus a display frame).
3. **The small adds:**
   - **Numbers on the wall's places:** a label option. A family or a class says "I'm looking at 23", and the numbers are the same as Today's city's pins.
   - **Markers ranked by the visit's topic:** a topic route or a filter raises its places' markers a size, and lowers the rest.
   - **Pins coloured by fate:** lost, survived, the same today. One map layer look, with its legend.
   - **"See it in Street View"** in Go see it: a link only (Unity opens the app or the browser).
   - **Fun's "under the river":** pointing the phone down below the river line shows fish, a boat's keel and a diver. A $0 code-drawn draft, Fun only, with Calm and Reduce Motion forms.
   - **Caption anchors:**
     - The panel's physical captions become anchors in the Editor (3.1 › On the wall: a spot on the painting linked to its place).
     - Tapping a caption seen through the camera lights its place, with a line from the caption to it.
     - The Lab's painting has no physical captions: mark two stand-in anchors and say so.
4. **The end, to share:**
   - **The postcard as a story:** stickers (a $0 drawn set: the ship, the ravens, a tile, Azu-free shapes), text and a finger brush (3 brushes, 6 colours from the theme), with Undo. Then share.
   - **A short clip to share:** in the Lab a mock of its flow (Record 10 s, the preview, Share). The Unity path is the native recorder.
   - **The month's challenge, without a server:**
     - The museum writes a challenge in the Editor: its words, its goal ("find the 5 ships"), its dates, its prize line.
     - The visitor sees it on the welcome and in the album. Completing it shows a "Show this at the desk" screen with a code made from the date and the challenge.
     - No accounts, no ranking.
5. **Anything red that 1-4 touch;** a stale expectation names the call that changed it.

### Tests
- **The feature tests of every new or touched file,** each rerun alone (a new test15f, and more if needed). Also test15e, test15d, test14v-y (the matrix: add the roles' column if cheap), test10x, test10y and test9x.
- **The core tier is not due:** the third round since it ran.
- **The print `fb\cap\notes.png`:**
  - the correction form and its readable message;
  - the end's stars;
  - study mode's SUS;
  - the consent screen;
  - the Editor's App › Feedback with the live log and an experiment;
  - the Guide and a follower (Follow and Explore) and the display frame;
  - the numbers on the wall;
  - the topic ranking;
  - the fate colours;
  - under the river;
  - a caption anchor lit;
  - the postcard with stickers and a brush stroke;
  - the clip mock;
  - the month's challenge and its desk screen.

**Out of this round:**
- network calls to real services;
- rankings with accounts;
- the big screen as its own mode (it is a follower);
- Unity code;
- paid media;
- size or performance work;
- polish beyond "decided".

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\fb\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Add the Feedback domain and the roles to `_4.11` (§1, §2, §3, and §8 with a "Decided" line per item).
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one long round. If it runs long, finish 1 and 2 and hand off 3 and 4 in the tracker. Order: 1, 2, 3, 4, 5, then the reruns.

WHAT (acceptance):
1. **The Feedback domain is decided:** the content form, the opinion, study mode, consent, the event schema, the experiments, its Editor rows, and its Unity path.
2. **Several phones have roles,** played through the real controls.
3. **The small adds and the end's three items are each decided,** with their data, rows, flow, look and Unity path.
4. **The merge plan has "The developer's notes: Feedback, roles and adds done"** (the next free number; re-read the file's end; the last is 226), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- each item's five "decided" points in one line each;
- the files changed;
- the prints (full absolute paths);
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first, with a recommended option);
- any new lines (EN and PT, with their keys);
- what goes to the Unity backlog and why;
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


