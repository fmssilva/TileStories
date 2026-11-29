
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


## `And now: Lab round -- 80 % · Routes: P10.11 More routes, with the story route S5 and the cameo (calls 178, 190), proj_guides\_4.5.1_Route_Flexibility_And_Roadmap.md`
GATE: Lab.

**Where we are:**
- **The three shared foundations are done:** B1 When (`G.time`, `setTime`), B2 Where (`D.wall.geo`, `geoToWall` / `wallToGeo`, `poi.today`), B3 The beat (`world/story-plan.js`: the Story record on beats, `storyOf`, `storyPlan`, `storyReach`, the two hosts in `world/story-show.js`, S1 and S4). B3's review is item 189; its answers are call 190.
  - The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is the first 80 % feature round of call 178:** Routes, `_4.5.1` §6.1.1's "80 % · Routes": P10.11 as planned (`_4.5.1` §6.1, its P10.11 row), built on B3's beat.
- **Read first:**
  - `_4.5.1_Route_Flexibility_And_Roadmap.md`: §6.1's P10.11 row and §6.1.1; Parallel Tracks (its row in the modes table) and the interruption table (the Butterfly, the stack);
  - `_4.5_Wall_Experiences_Study.md`: T3 (themed routes), T4 (the link beat), T7 (a story route), T8 (resume), §5.4 (the example to play by hand);
  - `_4.9_Storytelling_And_Reels_Study.md`: §5.1 (a beat's `link`, `teller`, `choice`), §5.9 S5 "A ship comes in, c. 1700", §6.2's P10.11 row, Q5's answer (the cameo voice);
  - calls 178 and 190;
  - the existing route code: `world/route-plan.js`, `wall-route.js`, `route-mine.js`, `route-resume.js`, `route-choices.js`, `route-lead.js`; and B3's `story-plan.js`, `story-show.js`, `story-editor.js`.
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.
- **No paid media.** Voices: the Ryan · Duarte set, and the approved cameo voices (the Architect renders them after the round). No size or performance work.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test, and NOT the FULL or core tier.**
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **B3's answers first (call 190):**
   - **(a) The cameo's prop on the guide's head.**
     - When a cameo speaks, the guide puts the prop on (a wig for Pombal, a captain's hat for S5's captain) and takes it off after; on the wall, in the reel and in the card.
     - Props are look assets in Guide › 7.1 (the mascot's look), reusable by any cameo, attached to the model's head bone. Build them as $0 drafts (simple three.js shapes, or a small drawn sprite in 2D surfaces).
     - Reduce Motion: the prop appears, no flourish.
     - Unity name: `MascotProp` (an attachment on the head bone).
   - **(b)** The caption on the wall stays above the action bar; beside the target is Unity's (already in "To 100 %").
1. **The story route (S5 "A ship comes in, c. 1700", T7):**
   - A route with Type: Story reads its links from its story's beats (`link: stopPlaceId`), never its own words (`_4.9` §5.1, P3).
   - S5 as a 6.4 story (kind Imagined, "Tomé is made up. Everything he sees is real") with its stops (the river → the square → the palace → the Twin-tower church's bells → Castle Hill), its links (T4: the guide walks the ledge, the next marker pulses), the captain's cameo, and **the one dilemma** (F9 at the square: the cargo or the market, then they rejoin).
   - Quick, Classic and Deep by the beats' tags; Fun and Expert; EN and PT.
   - The ending: the callback ("Find Tomé's ship again on the river") and Fun's tell it back.
   - Reached from Explore › Tours (as a route) and from the story's card surfaces (as a story); Fun's welcome may offer it as "the story tour".
2. **The cameo voice (Q5, approved):**
   - A cameo beat's `teller.voice: "other"` plays in the voice set's other voice: Sonia (EN) and Raquel (PT) for a woman's cameo; for a man's (Pombal, the captain), Ryan and Duarte lowered in pitch and pace (SSML, about −10 % pitch, −8 % rate).
   - Register each cameo line with its voice and prosody, so the voicebench script and `render.py` can render it (extend them if needed, without rendering: the Architect renders after the round).
   - Guide › 7.1 › Voice and guide: "The cameo voice" as a passive code declaration.
3. **Themed routes (T3):** every wall topic with at least 3 places becomes a route ("Automatic · topic" in 6.1; Hide · Make it mine), ranked by onboarding's interests; at most 3 in the wall's welcome, the rest in Explore.
4. **Written routes, topics and icon:** a route's topics (from 4.7) and its icon in 6.1; Make it mine copies an automatic route into an editable one.
5. **Parallel Tracks:** starting another route during a route is a switch, the **Butterfly** prompt ("Switch to … ? Your place here is kept"); the paused route goes on **a stack**; Explore's row says Continue (stop n of m); resume follows `_4.5.1` §4.3's rules.
6. **Explore's Games and Moments rows** (as planned in P10.11).
7. **The Editor**, edited in place, no per-field override button:
   - 6.1 › a route › Type: Story › Its story (a picker into 6.4); its links edited in the story;
   - 6.4 › a beat's Link (before a stop) and Choice (at most one a story);
   - 6.1's automatic topic routes; topics and icon;
   - 7.1 › the props (a look asset list);
   - count the clicks.
8. **New guide lines** (S5's beats and links, the captain's cameo, the dilemma, the Butterfly, Continue, the themed routes' intros): EN and PT; warm, never "Now + name"; register them only.

### Tests (each alone; the feature's tests)
1. **A Node test** for the story route's plan and the stack, with MUTATE on each rule: the links come from the beats; Quick / Classic / Deep pick the stops; one choice at most; the stack pushes, pops and resumes at the cut stop; a themed route needs 3 places.
2. **Scenes, through the real controls:**
   - **`rt_story`:** Explore › Tours › A ship comes in; the links walk the ledge; the captain's cameo with the hat on the guide's head;
   - **`rt_choice`:** the dilemma at the square; each branch rejoins;
   - **`rt_theme`:** a themed route from the topics, started from the welcome;
   - **`rt_butterfly`:** start another route mid-route; the Butterfly; Continue from Explore at the cut stop;
   - **`rt_prop`:** Pombal's wig on the guide's head in S1 (on the wall and in the reel);
   - **`rt_editor`:** 6.1 Type: Story › Its story; 6.4's Link and Choice; the passive "Plays in" changes.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test14j, test14k, test14g, test8u, and the route files this round touches (name them).
4. **The print `p1011\cap\routes.png`:**
   - S5 on the wall (a link, the cameo with the hat, the dilemma), in Fun and Expert;
   - Pombal's wig in S1;
   - a themed route at the welcome; the Butterfly and Continue;
   - the Editor's 6.1 Type: Story, 6.4's Link and Choice, 7.1's props;
   - the four looks, plus text L.

**Out of this round:**
- the shelf, the weave, the endings beyond S5's, the comic, myth or fact, S2 and S3 (80 % · Stories);
- several phones and crowds beyond what exists;
- rendering any voice (the Architect does it);
- any paid media;
- the FULL and core tiers;
- Unity;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p1011\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-2 and 5 with their tests and hand off 3, 4, 6-8 in the tracker). Order: 0, 1, 2, 5, 3, 4, 6, 7, 8, then the tests.

WHAT (acceptance):
0. **A cameo puts its prop on the guide's head** (call 190).
1. **S5 plays as a story route** whose links are its beats, with the captain's cameo and one dilemma, in three lengths, two audiences, two languages.
2. **Cameo lines are registered with their voice,** ready for the Architect's render.
3. **Themed routes appear from the topics,** at most 3 at the welcome.
4. **A second route started mid-route is a Butterfly switch with a stack,** and Continue resumes at the cut stop.
5. **The tests are green alone and the print is made.** The merge plan has "P10.11 done" (the next free number; re-read the file's end; the last is 190), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines (with the cameo lines and their voices listed apart);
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


