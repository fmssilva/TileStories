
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


## `And now: Lab round -- B2 Where: the wall in the world, and today's city on the tiles (calls 178, 184), proj_guides\_4.10_Map_Overlay_Study.md`
GATE: Lab.

**Where we are:**
- **B1 is done** (review item 183; its answers call 184).
  - The wall has one shared time (`G.time`, `setTime`, `timeChanged`, `D.wall.time`), and the city grows and loses its places through it.
  - The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is B2, the second shared foundation of call 178:** Where, the wall in the world. It is `_4.10`'s P10.M1, plus the core of P10.M2 (today's streets, shoreline and spots on the tiles).
  - It is a foundation. Later rounds read its API: B3's beats carry a Where; the map's 80 % round adds "you are here", the arrow and Today's city screen; games ask "where is it today?".
  - Design `geoToWall` / `wallToGeo` and the place's today spot for those readers.
- **Read first:**
  - `_4.10_Map_Overlay_Study.md`:
    - §2 what exists;
    - §3.3 Google's terms: nothing of Google's is drawn on the painting;
    - §5.1-5.4 and §5.6 the data, the bake, the layers, the reach and the fixed rules;
    - §6.2 the P10.M1 and P10.M2 rows;
  - calls 178 and 184;
  - `_4.5.1` §6.1.1;
  - B1's `world/time-plan.js` and `time-wall.js` (the time API the layers read);
  - `_4.9` only for what a beat's Where needs.
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.
- **Data:** open data only, credited (OpenStreetMap ODbL; DGT CC BY 4.0; Wikidata CC0).
  - One small Overpass query, made once, becomes a fixture for the Lab's section, with no key. Free and open, no sign-ups.
  - Google is never an input to a bake (a build check refuses it).
- **No paid media.** Only the Ryan · Duarte voice set is rendered and published. No size or performance work.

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
0. **B1's answers first (call 184),** on B1's time model:
   - **(a) The sweep:**
     - Fun gets four ticks (1147 "Long, long ago").
     - Moving between ticks (a tap, ⌂, a tour step) sweeps the years in between quickly and smoothly, so the places appear one by one in chronological order.
     - For every profile; Reduce Motion steps through them; Calm goes slower.
   - **(b) What follows the time:**
     - The damage rings and badges stay on at every date (a foreshadowing).
     - The place's real representation follows the ruler's date: the marker's look, a 3D model, its pictures, its uses on the wall.
     - Without touching the ruler, the wall is as painted, c. 1700.
     - Fix B1's "rings hidden while the ruler is open".
   - **(c) Highlights:**
     - The ruler is uniform, in its normal colours.
     - A **highlight** is a component the developer adds on an axis (3.1 › Time: its span, name and zoom), drawn in an accent colour token (orange in both themes; pass the theme ratchet).
     - The first one is the earthquake. Tapping it opens its **zoom ruler**: a smaller ruler over the span the developer sets (hours, one or more days), here the morning of 1 November and the day after, reusing the quake's acts and stops.
     - Its own pictures come in the Time 80 % round.
     - Show the global ruler and the zoom ruler together, like a mini-map and its zoom.
   - Test them in the feature file (`tm_sweep`, `tm_rings`, `tm_highlight`), and put them in the print.
1. **The wall in the world (the foundation),** `world/geo-plan.js`, pure, as in `_4.10` §5.1:
   - **The fit:** `geoFit` (along the river, by the strip camera, then the smooth warp, with the fold check); `geoToWall` and `wallToGeo`; `geoProblems`.
   - **The data:** `D.wall.geo` with the Lab photo's real section, which is São Paulo and the riverfront around it (`_4.10`'s Q8 answer), and 10-12 control points marked **demo**.
   - **The site:** `site` (the wall's spot and facing). It sits beside the Immersal map in Places › 3.1 › Tracking, as **Georeference**, one record with the map id:
     - Immersal gives the phone's pose in the wall's frame;
     - this record ties that frame to the world and the painting to geography;
     - "derived when the Immersal map is geo-aligned" is a passive line.
   - **The fit is shown, never hidden:** a passive line ("Median 38 m · worst: …"), and each point's error in metres and in tiles.
2. **Each place's spot today:**
   - `poi.today` becomes a record (`at: {lat, lon}`, `state` Standing / In part / Gone, `from: wikidata | osm | author`), migrating `today` with one reader.
   - The Lab's stand-in places get demo spots, marked demo.
   - In 3.3.1 › Today: Where it stands today (Confirm · Pick · Same as painted).
   - 3.3.2's painted spot, read only, from `wallToGeo`.
3. **The wow: today's city on the tiles** (P10.M2's core):
   - **The layers:** the look family **Map layer** (Library › 5.2), with:
     - `ml_streets`: today's main streets as thin glowing lines;
     - `ml_shore`: today's shoreline running through the painted ships;
     - `ml_spots`: each place where it stands today, with "this way, 2.8 km" from the wall's site.
   - **The bake:** the layers are made once in the Editor into wall units, as media records with their sources and credit. A new fit re-bakes them in one Undo step. The phone needs no map engine, no network and no key.
   - **The one look rule:**
     - the painting dims to at most 70 % (85 % for Calm);
     - the lines keep a constant width;
     - at most 5 street names;
     - a reveal along the river (Reduce Motion fades);
     - the art is always visible under every layer.
   - **The time link** (B1's API): the layers carry a When of Today.
     - When the time control reaches Today, the visitor is offered "See today's city" (a cue Time and date).
     - From ✦ › **Today's city** (cue Button), the layers move the wall's time to Today with `by:"map"`.
     - Back at ⌂ As painted, they fade.
   - **The forms:** Fun ("where is it now?"), Expert (street names and the fit's honesty line, "drawn to about 40 m"), Calm, Reduce Motion, the four looks, and text L.
4. **The Editor:**
   - 3.1 › Tracking › **Georeference** in place:
     - the site and facing;
     - the control points as an accordion with Confirm · Off;
     - drag a point on the wall, and the passive fit line changes;
     - Re-bake is automatic.
   - 5.2 › Map layer looks.
   - 3.3.1 › Today.
   - Each row's ▶ shows its layer on the wall.
5. **New guide lines** (the offer at Today, the streets, the shoreline, "where it stands today", the honesty line): EN and PT; warm, never "Now + name"; register them only.

### Tests (each alone; the feature's tests)
1. **A Node test for the fit and the bake,** with MUTATE on each rule:
   - a synthetic wall made from a known strip camera: the fit recovers it within 1 %;
   - a moved point raises the worst;
   - two crossed points make a fold;
   - a street's points land within the fit's error;
   - the credit is on;
   - Google is refused as a bake source;
   - the layers' When is Today.
2. **Scenes, through the real controls:**
   - **`geo_points`:** open 3.1 › Georeference, drag a point; the fit line and the worst point change;
   - **`geo_streets`:** ✦ › Today's city; the streets reveal, and the time moves to Today;
   - **`geo_shore`:** the shoreline through the ships;
   - **`geo_spots`:** a place's today spot with "this way";
   - **`geo_time`:** drag the time control to Today; the offer; ⌂ fades the layers.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test14f, test14g, test14b, test14c, test14d, test12s and test8u.
4. **The print `b2\cap\where.png`:**
   - the streets, the shoreline and the spots on the tiles, in Fun and Expert;
   - the offer at Today;
   - the Editor's Georeference with the fit line, and 3.3.1 › Today;
   - the four looks, plus text L.

**Out of this round:**
- "you are here", the arrow, Go see it and Today's city screen (the map's 80 % round);
- the 3D Baixa from the painter's eye;
- B3;
- Google's photo city (Unity);
- any paid media;
- the FULL and core tiers;
- Unity;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\b2\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-3 with their tests and hand off 4-5 in the tracker). Order: 0, 1, 2, 3, 4, 5, then the tests.

WHAT (acceptance):
0. **The ruler sweeps in chronological order, the rings stay on, and the quake is a highlight with its zoom ruler** (call 184).
1. **One georeference per wall, beside the Immersal map,** with a shown fit and one API (`geoToWall` / `wallToGeo`) that later rounds read.
2. **Each place has its spot today.**
3. **Today's streets, shoreline and spots glow on the tiles,** tied to the time control's Today, in the four looks.
4. **The tests are green alone and the print is made.** The merge plan has "B2 done" (the next free number; re-read the file's end; the last is 184), and the tracker is current.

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


