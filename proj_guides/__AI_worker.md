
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


## `And now: Lab round -- 80 → 100 % · The map and the card's today (calls 178, 216, 217), proj_guides\_4.11_Unity_Plan_Input.md §8.3, §8.4`
GATE: Lab.

**Where we are:**
- **Time is done to 100 % in the Lab (items 209-217).** It brought:
  - one look system;
  - the time state on ids;
  - the card in time;
  - the eras readable at text M and L;
  - the zoom's Le Bas engravings;
  - Lit like now's minute and hours;
  - the loupe's arrow and How we know;
  - A day in 1700's bells and its 6.3 row;
  - M1's sink and rise;
  - J3 as a 6.3 journey.
  
  Its remaining items each carry their reason: Unity, the historian, or a free sound we could not find. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is the next domain in `_4.11` §6's order: the map, with the card's time and today** (§6's blocks 3 and 4).
- **The Architect decided, with the developer out (item 217, to confirm):**
  - The loupe's arrow shows even without a game: it invites the hunt.
  - Expert's How we know shows for every change, found or not; Fun never sees the list.
- **Read first:**
  - `_4.11` §8.3 The map and §8.4 The card;
  - items 215-217 of `_4.2_Lab_Merge_Plan.md`;
  - `_4.10` (the map study, M2-M16) where an item names it;
  - `lab_src/README.md` "Levels" (the core tier) and `tests/README.md`;
  - `PROTOTYPE_STRUCTURE.md` and `EDITOR_INDEX.md` (3.1 › Tracking › Georeference, 3.3.1 › Today, 2.6 Today's city, 5.2 Map layers).

**Media:**
- **$0. No paid calls.**
- Old plans only from public-domain sources (the 1756-58 Baixa plan, Tinoco's 1650 plan), 1-2 drafts, with the source and licence in the media record.
- Wikidata's public API is allowed for the registration proposals: no key, no account.
- Map data stays © OpenStreetMap contributors, credited as today.
- The Architect renders the Ryan · Duarte voices of any new line.
- No size or performance work.

**The PC:**
- One heavy process at a time, under the `...\scratchpad\HEAVY_RUNNING` lock.
- Before a run: free memory over ~3 GB and CPU under ~40 %. Check for strays before and after.
- Long loops go in ONE background script, never under Monitor.
- To stop a batch, kill its whole process tree.
- Never delete a file you did not create.
- Keep the tracker current after each sub-step.

### Build (each item to 100 %, or a line saying why it stays: Unity, the historian's content, a paid asset)
0. **The review's notes (item 216), each with a print before and after:**
   - **G1's numbered marks on the time control's track cover the highlight's label** (mark 3 over "The earthquake"). The marks and the highlight's label never share a spot.
   - **M1's sink, in the print:** its three frames were identical (the model already gone in the first). Show that the model really sinks into the tiles, visibly and over its time, and print three frames that differ.
1. **One source for a place's today:**
   - The card's Today Map reads `place.today.at`. Today, the Ribeira Palace's spot reads "Praça Dom Luís I" in Today's city's list but "Praça do Comércio" in its Today Map. Make it one source and one name.
   - **The card (§8.4):** its pictures by the date (the Gallery by Depicts: 5.2 › Gallery looks › Order's row and the year band; `galleryYears` is already built). The square's Story block preview shows the palace's picture (one storyPic).
2. **You are here and the way:**
   - You are here on the Wall Locator and in the welcome; Expert's "the Madre de Deus convent, 1509" line.
   - The badge: a place held in view, the "all of Lisbon around you" ring, and Reduce Motion's no-swing.
   - Go see it: Expert's walking and transit times, the opening line, the `geo:` URL, and Fun's "Let's go!" to the Reader.
   - A tour step's today form, Ask's `show_today` tool, and the route's end's offer.
3. **Today's city:**
   - Expert's street names, a scale bar, the search's filters on the pins, and Calm's no fly-to.
   - The route's line, the treasure map's lines, and a dark treasure form.
   - Fun's chalk lines as a Playful style option.
   - **The rise:** Fun's pop and soft tick, Expert's heights on tap, and the sources line.
   - **The old plans:**
     - the 1756-58 plan's old streets (faint, "Reconstruction"), and the whole Baixa after the plan's georeference;
     - M8: Tinoco's 1650 plan draped.
     
     Expert's street years and the shore's landfill strip wait for the historian: they stay listed, with the 1700 shore.
   - **M16:** more Where today questions, Expert's drag, the distance off in metres, "Warmer" by distance, and the bank's Add a spot.
4. **The Editor's georeference:**
   - Pick on the map (a real map picker in the Editor).
   - The control points' keyboard nudge and snapping.
   - Half-automatic registration: Wikidata proposals by name, and the point proposer.
   - The fit's along-river stage per section, the 22 m panel's piecewise scale, and the camera's section blending tested on one section.
   - App › 1.2 › Components › Map: build it, or say why it stays proposed.
5. **This domain's bin (c) reds** (`_4.11` §8.12), and anything red that 0-4 touch. A stale expectation names the call that changed it.

### Tests
- **The feature tests of every file touched,** each rerun alone. Also:
  - the map's own files (test14i and the geo_* scenes);
  - the matrix's "Where is this today?" row (test14x);
  - test15a, test15b, test10x, test10y and test9x.
- **The core tier is due** (the fourth round since the full tier): run it alone at the round's end, as ONE background script under the lock (`lab_src/README.md` "Levels"). Sort its reds as P10.13 did:
  - (a) a seam;
  - (b) a blocker;
  - (c) the rest, into `_4.11` §8.12.
- **The print `m100\cap\map100.png`:**
  - step 0 before and after;
  - the card's Today Map and Today's city naming the palace's spot alike;
  - the Gallery by date;
  - You are here on the Locator;
  - Go see it for Expert and Fun;
  - Today's city with street names and a scale bar;
  - a dark treasure map;
  - the rise with Expert's heights;
  - the old plan's streets;
  - the map picker in the Editor.

**Out of this round:**
- the other domains;
- Unity code;
- paid media;
- size or performance work;
- items tagged Unity, which stay listed.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\m100\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Tick `_4.11` §8.3 and §8.4's items done, with the round's name.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one long round. If it runs long, finish 0-2 and the core tier, and hand off the rest in the tracker. Order: 0, 1, 2, 3, 4, 5, then the core tier alone, then the reruns.

WHAT (acceptance):
1. **§8.3 and §8.4's Lab items are each done, or carry a line saying why they stay.**
2. **A place's today has one source,** and the card and Today's city name it alike.
3. **The core tier has run alone, with its reds sorted.**
4. **The merge plan has "80 → 100 % · The map and the card's today done"** (the next free number; re-read the file's end; the last is 217), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints (full absolute paths);
- the counts (with the core tier's numbers and its time);
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first, with a recommended option);
- any new lines (EN and PT, with their keys);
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


