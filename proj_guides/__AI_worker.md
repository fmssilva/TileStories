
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


## `And now: Lab round -- 80 % · The map: you are here, the arrow, Go see it, Today's city, and the Baixa from the painter's eye (calls 178, 199), proj_guides\_4.10_Map_Overlay_Study.md`
GATE: Lab.

**Where we are:**
- **The foundations are done:**
  - B1 When: `G.time`, `setTime`, the time control.
  - B2 Where: `world/geo-plan.js` (`geoFit`, `geoToWall` / `wallToGeo`, `geoBearing`, `geoDistance`, `geoWalkMin`, `placePaintedSpot`); `poi.today`; the Map layers `ml_*` (streets, shore, spots) with the OSM fixture.
  - B3 The beat: `storyOf`, `storyPlan`, the two hosts.
- **The 80 % rounds done so far:**
  - **Routes:** story and topic routes, the Butterfly.
  - **Time:** the zoom into 1755, the day, time in the card.
  - **Stories:** the shelf, the weave, the endings, S2 and S3.
  - The merge plan's last items record them. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is "80 % · The map"** in `_4.5.1` §6.1.1: `_4.10`'s **P10.M3** (from the wall to the city) and **P10.M4** (today's city from the painter's eye), built to 80 % on B2's georeference.
- **Read first:**
  - **`_4.10_Map_Overlay_Study.md`:**
    - §4 M5, M6 (a only), M7, M8, M9, M10, M11, M13, M14, M16;
    - §5.1 (the registration), §5.4 (the one owner of each way in), §5.6 (the fixed rules: privacy, network, licences);
    - §6.2's P10.M3 and P10.M4 rows.
  - Calls 178 and 199 (Stories' questions, decided overnight).
  - Plan item 185 (B2 done) and `world/geo-plan.js`, `world/geo-scenes.js`, the Map layers; `world/wall-strip.js` (the strip's You), `world/route-way.js` (the edge pointer), `guide/tour-end.js` (What next?), `screen/visit-card.js` (P10.10), `card/blocks.js`'s Today Map, `screen/main.js`'s Map button.
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.

**Media: $0 only.**
- **The Baixa from the painter's eye (M6 a):** a Blender draft (Blender 5.2 is at `C:\Program Files\Blender Foundation\Blender 5.2`).
  - Plain massing: OSM building footprints (one Overpass query for the Lab section, credited "© OpenStreetMap contributors, ODbL"), heights from `height` or `building:levels` (× 3.2 m; 12 m when unknown).
  - Render it from B2's fitted strip camera for the Lab section, in the ceramic look: white glaze, cobalt edges.
  - 1-2 drafts, picked for wow, as one pre-rendered image (and a depth or mask pass if the rise needs it). **No .glb in the Lab.**
  - Write the steps as a new `hero/H8/` folder with its script and a README (sources, credits, the command).
- **The static maps (M13, M14):** draw them ourselves from the OSM fixture's data (streets, shore, footprints) with Python. **Never download map tiles in bulk; no API keys; no paid service.**
- **M8 (one draped old map), only if time allows:** a public-domain or CC0 scan of Tinoco's 1650 plan of the Baixa from the city's open-data catalogue, with its terms recorded.
- **No other media; no paid calls.** The Architect renders the Ryan · Duarte voices. No size or performance work.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock (a Blender render counts as heavy);
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes, Blender included;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests or Blender at a time, always under the lock.
- **No self-test, and NOT the FULL or core tier.**
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **Stories' answers first (call 199):**
   - **(2) The card's Stories section shows 3, then "More stories ›"** (`world/story-shelf.js`; the palace's card listed 8): the 3 nearest the place first (its own place's stories, then the ones passing through), unheard before heard. "More stories ›" opens Explore › Stories on that place's section. Test it in `st_card` or its scene.
1. **You are here (M9):** the museum's spot on the painting from `D.wall.geo.site` (or "the museum, 400 m past this end" off the right end), on the wall and on the strip. Never GPS. Fun's sticker with the guide waving from it.
2. **This way, and how far (M10):** with a place in focus, a direction badge, an arrow and the distance, from `geoBearing(site, today.at)` minus the wall's facing.
   - Hidden until the facing is **Verified** (a wrong value never shows), with the passive line on 3.1.
   - Fun: walking minutes or "a tram ride", never km alone; Expert: km and the bearing in words.
3. **Go see it (M11):**
   - From the card's Today Map, from M2's tap and from What next?. It opens a Maps URL in a new tab with only the destination.
   - The Lab's Settings › Maps app (Ask · Google · Apple).
   - The guide's warm line first, plus "Save it for later": it joins My list, and the visit card shows "To see in the city".
   - Fun's button is addressed to the grown-up. Never offered during a tour step.
4. **The card's Today Map, made real (M14):** a static map drawn from the fixture per place (its credit on it), with today's spot, You and the painted spot. **Show it on the wall** (the wall flies there, M2's leader lit). Directions works (M11).
5. **Today's city screen (M13):** the Map button's second view **On the wall · Today's city**.
   - A static map of the section, with the panorama's band along the shore (its sections numbered as on the strip), the places' today spots, You, and the route's stops.
   - A tap shows the summary card; Show me on the wall. The selection is shared with the strip.
   - Fun: the treasure-map look. Text L: the list first.
6. **The Baixa from the painter's eye (M6 a, M7, M5):**
   - The H8 draft rises out of the tiles along the tile grid, through the Repaint host (Calm: one slow rise; Reduce Motion: a cross-fade).
   - M7: act 4's "today's city" form beside the photo, a wipe on `_4.8`'s control (3.1's Acts: "Today shows: the photo · today's city · both").
   - M5: the grid over the old city as a part of act 3, labelled "Reconstruction · from the 1756 plan".
7. **Where today, in play (M16):** "Where is this today?" in the question bank (the rally can use it).
8. **The Editor** (`_4.10`'s Editor rows), edited in place, with no per-field override button:
   - 3.1 › Georeference › The wall's site;
   - 4.3 › Today Map (Look: Map · Then and now; Show it on the wall);
   - App › 1.3 › What next? › Go see it;
   - Marker Config › 2.6 › Wall mini-map › Today's city;
   - App › 1.2 › Components › Map;
   - the look `ml_city3d` (Library › 5.2) and its use on 3.1 › On the wall;
   - `ml_grid` as an act's part.
   - Every new row gets its ▸ demo and its ? help through the row demos (test9x checks it).
9. **New guide lines** (You are here, the arrow's words, Go see it, Save it for later, Today's city, the rise, the grid; Fun and Expert): EN and PT, warm, never "Now + name". Register them only.

### Tests (each alone; the feature's tests)
1. **A Node test** with MUTATE on each rule:
   - bearings and distances against hand-checked values (haversine, two or three real pairs; B2's `geoDistance` / `geoBearing`);
   - a facing that is not Verified hides the arrow;
   - the Maps URL carries only the destination;
   - Fun's distance words.
2. **Scenes, through the real controls:**
   - **`geo_here`:** You are here on the wall and the strip; the arrow appears only once Verified.
   - **`geo_go`:** Go see it from the card; the URL; Save it for later reaches the visit card.
   - **`geo_city`:** Today's city screen; tap a pin; Show me on the wall.
   - **`geo_rise`:** the massing rises; Reduce Motion's cross-fade.
   - **`geo_wipe`:** act 4's today's-city wipe.
   - **`geo_quiz`:** Where is this today?
3. **The feature file**, with MUTATE. Run the new file twice.
   - These must stay green alone: test14i (B2's geo scenes), test14q (the stories' scenes), test14j, test14k, test14l, test14m, test14o, test8u, test9x, and the files this round touches (name them).
4. **The print `map\cap\map80.png`:**
   - You are here;
   - the arrow (Fun and Expert);
   - Go see it with Save it for later;
   - the card's real Today Map;
   - Today's city screen;
   - the Baixa rising and the wipe;
   - the grid over the old city;
   - the Editor's rows;
   - the four looks, plus text L.

**Out of this round:**
- M6 b (Google's photo city), M12 (Street View), M15 (outdoors);
- a live map engine or network in the published Lab;
- several phones (P10.12);
- Unity;
- any paid media;
- the FULL and core tiers;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\map\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.
- Scan any new hero script for keys yourself before you finish (none may appear in a file).

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-5 with their tests and hand off 6-9 in the tracker). Order: 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, then the tests.

WHAT (acceptance):
0. **The card's Stories section shows 3 and More stories ›** (call 199).
1. **The wall shows You are here,** and a Verified facing shows the way and the distance to each place.
2. **Go see it hands off to the visitor's maps** with only the destination, and Save it for later reaches the visit card.
3. **The card's Today Map and Today's city screen are real maps** (static, drawn from open data, credited).
4. **The Baixa rises from the tiles from the painter's eye** (the H8 draft), and act 4 wipes to it.
5. **The tests are green alone and the print is made.** The merge plan has "The map 80 % done" (the next free number; re-read the file's end; the last is 199), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the media (sources, credits, the H8 command);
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


