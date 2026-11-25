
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


## `And now: Lab round -- P9.1 the wall acts (the balloon's fixes, the step's On the wall row, the earthquake v0, the flip tile; calls 110, 111)`
GATE: Lab.

**Where we are:**
- **P9.0 is done** (64f5353; call 109): the tour on the wall, v0.
- **The developer made two calls. Read both:**
  - **Call 110:** the look is approved with four fixes; words stay in the balloon; Azu stands on the balloon's side; the 45 s phone-up gives only a tip.
  - **Call 111:**
    - the earthquake on the whole wall;
    - Fun's gentle version (the gaiola model waits);
    - the rumble follows the phone's haptics;
    - **every guide line is rendered by default:** list your new lines and register them; the Architect renders them after the review.
- **Read the study** `proj_guides/_4.3_Tour_In_The_World_Study.md` §4 (c) C1-C2 and (d) D0-D3 before you start. This round is §8's P9.1. Keep each piece's Unity path.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.
- Run a rerun of several files as ONE background script, one file at a time, with the lock file. Never two at once.
- Before each run, check for stray node, Edge or bash test processes.
- No self-test this round.

### A · The balloon's four fixes and the choices (call 110)
1. **The spotlight (study C1).** While a world tour plays, dim the other places' markers and labels, and the wall outside the told place. Wall Life loops outside it pause; at most one quiet loop plays inside it. The setting is App › 1.5 Policy: "During a tour: the rest of the wall Dimmed (the default) / As is".
2. **Close and tied.** The balloon sits close to its place, on the side the labels solver gives (never among other places' labels), with the string clearly visible from the balloon to the place.
3. **Away is clear.** The docked Bead is larger, with a clear arrow and the place's name ("Ribeira Palace ←"), and readable in light and dark.
4. **Wall Life never covers the told place** or its name during its tour (the tram covered "The Ribeira Palace"). Its paths and loops avoid the place's box and its label while the place is told.
5. **Azu stands on the balloon's side** of the place, on its ledge, 64-96 pt (call 110 c).
6. **The 45 s phone-up gives only a tip** ("You can lower the phone"). The tour stays in AR; the rest view comes only from lowering the phone or Rest (call 110 d).
7. **A new sheet, `p91\cap\tw_sheet2.png`:** the same columns as P9.0's sheet, before and after, in Premium / Playful × light / dark.

### B · The step's On the wall row (study C2)
1. **A step picks one of its place's world uses and when it plays:** at the start, at the end, or at a word of its line, tapped in place.
   - It follows exactly the Gesture row's pattern (`st.gesture`, `gestureAt`): one widget pattern, not an override button.
   - It plays through the existing cue "Tour step / Guide line" and the existing director, one moment at a time, counted in the wall's budget.
2. **Profiles:**
   - Fun plays every one;
   - Expert plays only the uses marked "points at the content";
   - Calm and Reduce Motion play the use's own Calm or reduced form.
3. **The automatic tour's default:** a step on a block whose region has a use plays it at the step's start.
4. **Set it on the Ribeira Palace:** at least one use played at a word of a step's line.
5. **The Editor:** Places › POI › Guide script, the step's "On the wall" row (pick + when), beside Gesture. The uses stay in Places › POI › On the wall.

### C · The scene frame and the earthquake v0 (study D0, D1, D2; call 111 a-c)
1. **The scene frame (D0), a reusable mechanism (a Timeline in Unity), not an earthquake special:**
   - **Offered, never forced:** Azu asks with the length ("Shall I show you? About 40 seconds."), with the chips Show me / Just tell me. It is a Request with a choice, using the existing ladder.
   - **It can be lowered** (it goes on in the rest view) **and skipped.** Its Calm, Reduce Motion and still forms are declared, and a build check enforces them.
   - **It takes the wall:** ambient life is suspended, and the scene counts in the wall's budget.
   - **Sensitive content:** a one-line notice, a minimum age per scene, and the Solemn mood (no jokes, no celebrate). Under 3 flashes a second. The Reconstruction label and How we know.
2. **The earthquake v0 on the whole wall**, picked by the Ribeira step that tells of 1 November 1755 through B's On the wall row.
   - **Three parts:**
     - the rumble: a world-shake of the wall's own repaint copy, feathered, a few mm, decaying (never a camera shake), with dust from the rooflines;
     - the cracks running along the tile grid;
     - the quiet: the wall in ash grey and one line in the balloon.
   - **The scope is Region on tier 0-1 and for Quick** (D2), a choice on the scene.
   - **The versions:**
     - one per visit length (Q 20 s, C 40 s, D longer);
     - **Fun:** the gentle version (a smaller shake, tiles falling like cards, no fire, Azu steady on the ledge), then the rebuilding line. The gaiola model is not made this round; show its place with the existing 3D host's still or a labelled placeholder;
     - **Calm:** four stills cross-faded, the sound low;
     - **Reduce Motion:** the stills with cuts or 0.2 s fades, and no haptics unless chosen.
   - **Haptics** follow the phone's haptics setting (on by default; in the Lab, `navigator.vibrate` where present, plus a visible haptics pulse on the preview bar). Sound follows the guide's sound mix.
   - **Use only existing sounds.** New sound effects are not generated this round: list any you would want.
   - **The Editor:** Places › The wall › On the wall lists the scene, like its uses: scope, length per visit length, sensitive notice, minimum age, and its parts named with their forms.

### D · The flip tile (study §4.b, `fun_fact`)
- **The Fun fact's default stage becomes Out of the wall:** a tile on the wall flips (hinged) to show the fact on its back.
- The existing Request "tap the flip card" becomes "tap the tile". The balloon's Panel is its fallback.
- **Unity:** a hinged quad with the wall-projection material.

### E · The guide's new lines (call 111 d)
1. Register P9.0's `wt_look_left` and `wt_look_right`, and every line this round adds (the scene's offer, the notice, the quiet line, the rebuilding line, the phone-up tip if spoken), in the line registry (`services/voice-coverage.js`'s `voiceLines()`), EN and PT.
2. Check that `node voicebench/export_script.js` counts them. Render nothing; the Architect renders right after the review.
3. Azu's words are warm, like a human guide, never "Now + block name". The earthquake's lines are respectful (tens of thousands died): no thrill, and the rebuilding follows.

### F · If the budget allows (else list them as open)
- test9ja's isolated console check (the finger's path over words) and test9ea's FOCUS / Before-After demo in the file's sequence;
- test9ja (340-685 s) and test9da (484 s) over 300 s: find what is slow.

### G · Tests and prints
1. **Hand-test scenes in Ask Azu's console** that press the real controls:
   - `tw_spot` (the spotlight and the fixes);
   - `tw_onwall` (a use at a word);
   - `tw_quake` (offered, Show me, the parts, the quiet);
   - `tw_quake_calm` (stills);
   - `tw_flip` (the tile).
2. **A feature test file for P9.1** with a MUTATE that turns its checks red. Plus test12o and test12p, both still green.
3. **The prints:**
   - `p91\cap\tw_sheet2.png` (A);
   - `p91\cap\quake_sheet.png`: the quake's parts in Expert and Fun, plus Calm's stills, in Premium / Playful × light / dark.

**Out of this round:**
- the gaiola's model;
- new sound effects;
- the portal / 360 (D5);
- D4's data overlay;
- fire and the river's tsunami (P9.2);
- Unity;
- the FULL tier.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report; the Architect edits it), `LANG_MOTION_MAP.md`, `COMPONENT_MAP.md`, `STATE_MAP.md`, `VOICE_MAP.md`.
- **The Editor rules:**
  - options inside the element they configure;
  - no summary tables;
  - no per-field override buttons;
  - help text that names no specific app;
  - Azu's words warm.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p91\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet).
- **Budget:** one round. If it runs low, stop at a green point and write `p91\HANDOFF.md` with what is left. A first, then B, C, D, E; F only if time remains.

WHAT (acceptance):
1. **The four fixes are seen on the new sheet,** with Azu on the balloon's side and the 45 s tip.
2. **A step's On the wall row plays a use at a word** on the Ribeira Palace.
3. **The scene frame works,** and the earthquake v0 plays (offered, the three parts, the quiet) in Expert, Fun, Calm and Reduce Motion, whole wall and Region.
4. **The flip tile works.**
5. **Every new line is in the registry,** and the export counts it.
6. **The console scenes pass,** and the feature file, test12o and test12p are green alone. test11l is green, or its differences are named calls.
7. **The merge plan has "P9.1 done"** and the tracker.

TESTS. One run at a time, each alone (feature tests only, about 5-15 min each):
- the new feature file;
- test12o, test12p;
- the files of the modules you change (name them);
- test11l.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints' paths;
- the reds table: file, check, sort, what changed, its call;
- the test counts and times;
- EDITOR_INDEX changes;
- the decisions, each with its options and your recommendation;
- the questions for the developer (each one says what the feature does first);
- the new lines (keys, EN and PT) and the sound effects you would want;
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


