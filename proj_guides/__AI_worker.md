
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


## `And now: Unity round -- M1 · The walking skeleton (proj_guides\_6.0_Unity_Implementation_Plan.md §4 M1)`
GATE: Unity. Branch: `unity/m1-skeleton` from master (after M0c is merged).

**Where we are:**
- **The structure is in place:** M0b (moves) and M0c (assemblies, namespaces, `WallSession` split).
- **M1 builds ONE thin path end to end, on an Android phone, before any big block.** It de-risks at once:
  - the data split;
  - a new domain born in the new layout (`WallTime`);
  - the Editor's part registry;
  - Addressables and the voice;
  - the device pipeline.
- **The Lab decided every behaviour and look used here.** Nothing is explored.
- **Read first:**
  - `_6.0` §1-§9;
  - `proj_guides/_6.3_M1_Data_Kit/README.md` and every file it names (the data split's full specification, with golden files);
  - `proj_guides/_6.1_Editor_Index/README.md` and `EditorIndex.json`;
  - from the Lab: `src/world/time-plan.js`, `time-control.js`, `time-card.js`, `guide/autotour.js`, and `voicebench/out/voicesets.js` (the voice line keys);
  - `.clinerules` in full.

### Build, in order
0. **The device, FIRST (Thursday 3 December's session needs it; ready by Wednesday 2 December, 20:00):**
   - a development build profile (Android, debug keystore);
   - crash reporting on, after consent: one consent covers metrics and crash reports; a development build on the developer's device always reports (`_6.8_M2_Services_Kit/README.md`, the decisions);
   - an on-screen frame-time read-out in development builds;
   - a batch build script that writes a build log and a size report.
   - **Ask's key:** a development-only settings field that keeps an Anthropic API key in the device's secure storage. It is never in the build, git or logs, and it is unused until the guide's block.
   - **The Thursday build is the app as it is on the branch at that moment** (the LivingRoom app, whatever M1 steps are done). Write the `.apk` to `TileStories/Builds/Android/` (git-ignored; add the line if missing), and give the `adb install -r` command.
   - The SDK is ready: Unity's Android support is installed, and `adb` is at `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`.
   - The build is a heavy run. Never build while a test run is going on.
   - Report the build size and the build time, then go on with step 1.

1. **The wall's documents** (the kit's 10 steps):
   - the C# round-trip test first (does `JsonUtility` restore dropped fields in lists?);
   - `Split` / `Assemble` with the LivingRoom split once into `Apps/LivingRoom/Data/`, matching the kit's golden files byte for byte;
   - per-document undo, Save and live push;
   - the developer switches leave the data and become Editor state;
   - the bake to `StreamingAssets/<Wall>/index.json` (git-ignored);
   - the validator's first rules.
   - the media and effect schemas regenerated from `proj_guides/_6.8_M2_Services_Kit/` (`MediaRecord`, `MediaDocument`, the effect kinds; README "Decided by the Architect, part 2" item 10). Port no M2 rule here.
   
   Delete `config.json`, its committed StreamingAssets copy and `generate_config.py` **only after the round-trip and the gates are green.** The Architect commits the deletion.
2. **WallTime is born** (`Framework/WallTime/{Runtime,Editor,Tests,Dev}`, asmdef at level L5, namespace `TileStories.WallTime`):
   - **Start from the kit `proj_guides/_6.6_M1_WallTime_Kit/`.** It holds the Data records, 15 pure rules, `TimeState` and 59 NUnit tests, already green outside Unity. Read its README and PORT_MAP.
   - The Architect decided its open questions as recommended:
     - `time.schema.json` is regenerated from the records;
     - a content's When is a list of `TimeTag`;
     - the anniversary offer is wall data (`date_offers`);
     - M1 keeps finding the axes by the ids "years" / "day";
     - journeys go to Stories, Guess the year and AskTimeParse to Games, the era facet to Find; DayShowRule and GalleryOrderRule stay;
     - the Today words and the sun phases become data in M2.
     - the kit's `LangCell` is NOT added: use `ScopeCell` from `proj_guides/_6.8_M2_Services_Kit/Runtime/Records/ScopeCell.cs` (the same JSON), in `TileStories.Services`.
   - its Data (the axes, stops, highlights);
   - its Rules ported one to one from `time-plan.js`, with their EditMode tests ported from the Lab's Node tests;
   - one `TimeState` per wall;
   - the time control (UI Toolkit, the Lab's approved look and the global tokens);
   - the card's time chip in Card (it reads `TimeState`).
3. **One voiced tour step** (Addressables is not installed yet: add `com.unity.addressables` and name its version in the report):
   - the tour's first step on the LivingRoom's reference place speaks one line from an Addressables voice pack (Ryan · Duarte, the Lab's rendered clip, keyed by its text hash);
   - the read-along follows it.
4. **The Editor shell's part registry:**
   - `PoiEditor/EditorIndex.json` (moved from `proj_guides/_6.1_Editor_Index/`);
   - one outline renderer per tab;
   - `[EditorPart(id)]` drawers; today's sections registered as parts as they are;
   - one new node, 3.1.x The wall's time;
   - the EditMode test that fails a node without a drawer, or a drawer without a node;
   - **the 300-place measurement:** ms per repaint with a synthetic wall of 300 places. If over budget, the shell's form is the Architect's decision.
### Tests
- Each step: the feature tier.
- **Gates:**
  - EditMode in full;
  - CORE;
  - FULL PlayMode unattended (memory over 3 GB);
  - **the device check:** the app opens on the phone, the wall localises in the living room, the time control moves the years, the chip follows, and the tour step speaks. The frame time and the build size are reported.

**Out:**
- profiles and the scope bar (M2);
- every other domain;
- new looks;
- paid calls;
- git writes (the Architect commits on the branch).

- **Never `git checkout` another branch or commit while Unity is open.**

**Unity rules:**
- **Drive Unity only through the Unity MCP** (instance `TileStories@d41388e4a2b2ebd4`).
- **Running tests:**
  - Run them with `run_tests`, then wait for `[TestRun] ended` in `%LOCALAPPDATA%\Unity\Editor\Editor.log`.
  - Do not poll `get_test_job` during a run.
  - The full results are in `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`. Copy it after each run, because the next run overwrites it.
  - Never chain `TestRunnerApi` from Editor code.
- **One heavy run at a time.** Before FULL, check that free memory is over 3 GB, and wait if it is under.
- **If Unity must restart:**
  1. Close it with File/Exit through `execute_menu_item`. `execute_code` blocks `EditorApplication.Exit`.
  2. Relaunch it detached: `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`.
  3. Wait for `mcpforunity://editor/state`. The MCP's auto-start is on.
- **The M0c reference names ** are in `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\m0b\runs\`: `editmode_full_names.txt`, `core_playmode_names.txt` and `full_playmode_names.txt`.

**The developer's answers:**
- **The app:** name "TileStories", bundle id `pt.tilestories.app`.
- **The pilot device is a Samsung tablet.** The phone layouts must hold on a tablet: the Lab's phone layout centred at its maximum width is the pilot's form, and a full tablet layout comes after the pilot. Name each screen that breaks on a tablet.
- **The device sessions** (performance, tracking on the printed wall) are on Thursdays, grouped and short. Prepare the build and a checklist the day before, so the session interrupts the developer as little as possible.

WORKER MODEL: Opus, effort High.

Send ONE final report:
- what each step changed;
- the device numbers: build size and time;
- the 300-place measurement;
- the gates with times;
- the decisions;
- the questions, each with a recommended option;
- the exact list of changed and added paths;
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


