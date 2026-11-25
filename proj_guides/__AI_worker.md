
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


## `And now: Lab round -- P9.0 the tour on the wall, v0 (calls 106, 108), proj_guides\_4.3_Tour_In_The_World_Study.md`
GATE: Lab.

**Where we are:**
- **P8.6 is done** (3464976; call 107).
- **The developer made two calls. Read both:**
  - **Call 106** sets the base of the world tour, on the study `proj_guides/_4.3_Tour_In_The_World_Study.md`:
    - Tour plays on the wall;
    - the balloon has its position in the world and its size on the screen, with a spring and a leash;
    - past the leash, the string lets go;
    - lowering the phone gives the rest view;
    - world stages come from each block kind.
  - **Call 108:** test9ea's cut, and the reds that fold into this round.
- **Read the study's §4 (a), (b), (e), (f), (g) and §8 before you start.** This round is §8's P9.0. The study names each piece's Unity path; keep them.
- **Still open, so build the study's recommended default as provisional and show it on the print:**
  - Q6, where the words go: (a) in the balloon, 2 lines at most, moving to the teleprompter at text L and up.
  - Q10, Azu in the world: (a) on a ledge by the place, and the edge lean when away.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.
- Run a rerun of several files as ONE background script, one file at a time, with the lock file. Never two at once.
- Before each run, check for stray node, Edge or bash test processes.
- Every self-test goes through `tests/runtest8.ps1`. There is no self-test this round.

### A · The balloon (study A1-A3, A6, A7)
1. **On tap's tag gets a "Playing" state on the wall.** It is the same panel component, not a new one.
   - It sits beside the place on its free side (the labels solver) and never covers the place's region.
   - Its position comes from the wall; its size is in pt (constant on screen, as the markers are). It billboards.
2. **The string:** the existing needle becomes a soft string with a sag, and thins as it stretches.
3. **Three sizes, Bead / Caption / Panel**, chosen by the step's stage:
   - the wall acts → Bead;
   - the guide tells → Caption (2 lines at most);
   - the step asks → Panel (the block's compact form, at most 60 % of the screen's height).
   - A tap goes up one size. The size changes only between sentences.
   - Premium is paper; Playful is a sticker with a ribbon string. Opaque in AR.
4. **The spring and the leash on the wall plane:**
   - The balloon moves only once the place leaves a dead zone (the middle 60 %).
   - It moves on a critically damped spring (0.3-0.4 s, no wobble; one soft overshoot in Fun).
   - It goes up to the leash: metres on the wall, defaulting to about 25° of turn from the standing spot, the row showing both ("1.2 m ≈ 25°").
   - Under Reduce Motion it fades to its new place (0.2 s).
   - Write it as a pure rule (`BalloonLeashRule`) with its own Node test.
5. **The controls stay in the dock's Mini.** "Words during a tour" (`D.guide.tourWords`) gains "In the balloon"; only one of the balloon or the teleprompter shows the words at a time.
6. **The Editor:**
   - the tag looks (Marker Config) gain the Playing state per look;
   - the sizes and the spring are global tokens in App;
   - the leash goes in Places › The wall beside the standing spots;
   - the size per stage is a table in Guide › 2 The tour › In the world.
   - No per-field override buttons. Each row has its ▸ demo.

### B · Tour from On tap, and the card (study G1-G5)
1. **"Where the tour plays: On the wall / In the card"** in Guide › 2, default On the wall when the camera is on.
   - `doAction("tour")` gets that stage.
   - Story still opens the card.
   - Without the camera, the tour plays on the rest view of the wall's photo.
2. **⤢ on the balloon** morphs it into the card at Half, at the same step. The tour goes on there as today.
3. **"Back to the wall"** in the card during a tour brings the balloon back at the current step.
4. **The end:** the balloon becomes the What next? panel (the existing sections in the Panel size).
5. **The full card is always one tap away.** A card-only kind shows "More in the card" in the balloon.

### C · Three kinds on the wall (study §4.b; call 106 d)
1. **Each block kind declares its stage once:** a default stage plus the allowed ones, a code declaration in the kind's own module. Detail Card › 3 shows it as each kind's "In the world" row, with its ▸ demo on the wall.
2. **Build three kinds:**
   - **Quick facts pinned on the wall (new):** each fact a chip with a leader line to the part it names, falling back to the balloon when no part is named.
   - **Before / After on the wall:** Compare's existing source "The tiles on the wall".
   - **3D standing:** exists; wire it to the stage.
   - Every other kind plays in the Caption.
3. **Places › POI › Guide script:** each step shows its stage as a passive line ("On the wall · from its kind"), with the step's choice in the same Where row as the Gesture row. Where a region role is missing, the step falls back one stage quieter and its line says so.

### D · Azu on the wall (study E1, E3; provisional per Q10)
1. **The tour starts with Azu's hop onto a ledge by the place** (the region's foot), using the walker's wall host (`mascot/walk.js`). He is never under 64 pt on screen and never inside the region's box.
2. **He looks at the told part and points**, using the existing director and its rules.
3. **When the place is away:** the existing edge lean on the place's side, pointing back, plus the existing ladder.
4. **Reduce Motion:** he appears, no hop. **Mascot Off:** the Bead only.

### E · Look-away and the rest view (study F1, F3, F4)
1. **`LookAwayRule`:** a pure rule with a Node test, five states (In view, Edging, Away, Lowered, Lost), as in the study's table.
   - **Away:** the string lets go and a Bead docks at the screen's edge with an arrow, shrinking as the place nears.
   - A voice-only step goes on; a step that needs the wall (derived from its stage, never a switch) waits at its sentence's end and asks with the ladder.
   - **Return:** the string ties again and the step resumes from its sentence (`G.resumeAt`).
2. **The rest view:** a still of the wall at the place's pose (the reference photo in the Lab), with every overlay still playing on it.
   - It starts when the phone is lowered; the dock gets a Rest button.
   - The preview bar gets a developer-only "Lower the phone" switch.
3. **App › Policy › Comfort, as global values:**
   - the dead zone;
   - the grace before Away (1 s);
   - the tilt for Lowered (45°);
   - the longest phone-up time (45 s);
   - "Lowering the phone: Rest view / Pause the tour".

### F · The open reds (call 108; each at its lowest owner)
1. **test9ea:** apply call 85 d's cut, one row pressed per foldout in 4 · Guidance. Keep the every-row-declares-a-demo check. It must finish under 300 s.
2. **test8w [mouth]:** red alone on b3a1ba6 too. After `azMouth("A")` and 300 ms, Open reads about 0.001. Find what closes the mouth (the loudness driver, the paused tour, the decay) and sort it: a bug fixed, or a stale check updated to its call. **Never loosen a tolerance.**
3. **test9ja's ghost finger on Before / After:** dump the finger's state inside the file's sequence at the moment the cue shows, find why it is not seen, and fix it.

### G · Tests and the print
1. **Hand tests in Ask Azu's console**, each pressing the real controls the developer presses: `tw_start`, `tw_leash`, `tw_away`, `tw_lower`, `tw_card`.
2. **A new feature test file for the world tour,** with a MUTATE that turns its checks red, plus the Node tests of the two pure rules.
3. **The print, `p90\cap\tw_sheet.png`,** Premium / Playful × light / dark, plus text L:
   - the balloon's three sizes;
   - the string at rest and stretched;
   - the docked Bead with its arrow;
   - Azu on the ledge;
   - Quick facts pinned on the wall;
   - the rest view.
   - The look is provisional until the developer has seen this sheet.

**Out of this round:**
- the earthquake and every special scene;
- the step's On the wall row (P9.1);
- the flip tile and the other kinds' stages;
- new voice lines and renders (list any new line, and render nothing);
- new models;
- Unity;
- the FULL tier.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report; the Architect edits it), `LANG_MOTION_MAP.md`, `COMPONENT_MAP.md`, `STATE_MAP.md`, `VOICE_MAP.md`.
- **The Editor rules:**
  - options inside the element they configure;
  - no summary tables;
  - no per-field override buttons;
  - help text that names no specific app;
  - Azu's words warm, never "Now + block name".

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p90\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet).
- **Budget:** one round. If it runs low, stop at a green point and write `p90\HANDOFF.md` with what is left. A to E come first, then F.

WHAT (acceptance):
1. **Tour from On tap plays on the wall:** the balloon with three sizes, the spring, the leash and the string; ⤢ to the card and back at the same step.
2. **Three kinds** use their declared stage, and each kind shows its "In the world" row.
3. **Azu on the ledge**, and the edge lean when away.
4. **Look-away and the rest view** work from the preview bar's switch and the Rest button.
5. **The five hand-test scenes** pass from the console.
6. **test9ea is under 300 s; test8w [mouth] and test9ja's finger are sorted.**
7. **The print sheet is made,** and the merge plan has "P9.0 done" and the tracker.

TESTS. One run at a time, each alone (feature tests only, about 5-15 min each; no self-test this round):
- the new world-tour file and the two rules' Node tests;
- test8w, test9ea, test9ja;
- the files of the modules you change that cover On tap, the card's stops and the tour: name them in the report;
- test11l. If its base changes, every difference must be a named call; anything else is a bug.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints' paths;
- the reds table: file, check, sort, what changed, its call;
- the test counts and times;
- EDITOR_INDEX changes;
- the decisions, each with its options and your recommendation;
- the questions for the developer (each one says what the feature does first);
- any new voice lines;
- anything open;
- the round's time;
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


