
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


## `And now: Lab round -- P9.3 Make media v0 and the hero hosts (calls 114, 115), proj_guides\_4.4_Content_Generation_Study.md`
GATE: Lab.

**Where we are:**
- **P9.2 is done** (c645b15; call 114).
- **The developer made call 115. Read it:**
  - (a) the method: the easiest way that shows quality, with a Unity path named but possibly different. No Unity until the whole prototype is done.
  - (b) content generation is a framework of options for authors.
  - (c) the free hero tests first.
  - (d) the Wikimedia high-resolution photo is the generation source.
  - (e) the label rule.
  - (f) generation runs from a job card the Architect runs locally.
  - (g) the defaults taken: stacked-alpha MP4, the ladder file → code twin → still, music.
- **This round is the study's §9.** Read the study's §2, §4, §5, §6 and §9 before you start.
- **A second agent runs in parallel, outside `src/`:** the asset maker. It makes the free hero assets H2 (the Blender roofline fall) and H3 (depth layers and the carriage) into `proj_guides/_4.2_TileStories_Lab/hero/`, registered to the Lab's wall photo. It writes `hero/H2/READY.json` and `hero/H3/READY.json` when each is done. **You make H1 yourself** (a code look).
- **Defaults taken on P9.2's questions** (the developer may change them):
  - Fun's quake keeps the river out;
  - the pointers during a tour keep the best 3.

**The PC (call 77 c):** this is a 16 GB laptop.
- **One heavy process at a time, across BOTH agents:** test runs, Blender renders and model inference.
  - Before any heavy run, check that `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\HEAVY_RUNNING` does not exist, then create it with your name and the time. Delete it when the run ends.
  - If it exists, wait (poll every 60 s from a background script, never `sleep` in the foreground).
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.
- Run a rerun of several files as ONE background script, one file at a time.
- Before each run, check for stray node, Edge or bash test processes.
- No self-test this round.

### A · The record shape (study §9.1)
- `core/media.js` + `STATE_MAP.md`:
  - kinds `video`, `layers`, `sprite`, `text`;
  - the fields `role`, `files`, `format`, `fits`, `make`, `inputRights`, `fallback`;
  - `ai` derived from `make`;
  - `mediaProblems`' new checks;
  - `MEDIA_PRICES` (with its date) and the pure `mediaQuote`.
- **The label rule (call 115 e):** "Animated with AI" when it brings what is there to life; "Reconstruction · AI" when it shows a lost state. It is derived, never typed.

### B · Make media in place (study §9.2-9.4)
1. **+ Make media** in Places › POI › Media, and **Make media for this use** in the POI's On the wall use: the study's §4 steps as one foldout, with the quote line.
2. **Generate writes a job card:** a JSON with kind, crop, prompt, generator, quote, and the input's rights. It can be copied or downloaded. **"Add the files"** takes the Architect's outputs back as Draft takes.
3. **Review on the wall:**
   - the takes side by side on the region, with a toggle to the code twin;
   - the auto-check chips (from the job's QA JSON);
   - Approve.
   - Library › All media gains the Review queue.
4. **Library › Authoring v0:**
   - the providers: key found yes / no, from the Services check, **never the key**; prices with their date;
   - each kind's default generator and format;
   - the monthly cap per provider ($10) and the spend meter;
   - the style guide: the palette from the wall's art, negatives, motion rules;
   - prompt templates per kind.
- The Editor rules hold: in place, defaults from tokens, no per-field override buttons. Count the clicks (about 4 from a use to a job card).

### C · Four hosts on the wall (study §9.5)
- **The four hosts:**
  - **Living panel** (`part:"video"`): a stacked-alpha MP4 decoded through the stage's WebGL into the wall canvas, feathered, the grout re-laid, the palette LUT, frame 0 crossfaded from the wall. Unity: VideoPlayer → RT → Shader Graph.
  - **Depth layers** (`part:"layers"`): each layer drawn at its cm through the wall camera's projection. Unity: quads at z.
  - **A GLB on a part with a clip:** the model host's wall slot takes a record and a clip name. Unity: glTFast + Animation.
  - **A sound on a region:** an HRTF `PannerNode` at the region. Unity: AudioSource + Steam Audio.
- The agent template also takes a sprite-sheet record.
- No CSS masks or blends: canvas and WebGL only (the Unity lint).
- **The fixed ladder:** file → code twin (weak phones, load failures, Calm) → still (Reduce Motion).
- **Test each host with a small fixture file you make** (a 2 s stacked-alpha MP4 from ffmpeg, two PNG layers, the existing arch .glb), so the hosts do not wait on the asset maker.

### D · The hero assets in (study §9.6)
1. **H1, yours:** a flow-map code look on the sky row and the river row, with the grout re-laid and the palette locked. It loops with no seam over 60 s. It is the code twin the videos are judged against. Unity: a Shader Graph flow map.
2. **H2 and H3, from the asset maker,** if their `READY.json` exists before your tests:
   - **H2:** both outputs on the palace's Roofline part, as a choice of the scene's "fall" track: (a) the stacked MP4 on the Living panel host; (b) the GLB with its clip.
   - **H3:** the layers on the palace, and the carriage's sprite cycle on the agent template.
   - If an asset is not ready, its records stay Draft with the fixtures, and you say so in the report.
3. **Each asset gets its record** (make, inputRights from the Wikimedia file's licence, label).

### E · Small fixes
- **The guide's ✦ label over the palace marker** after a tour stops (test12r found it): a tap there must reach the place.

### F · Tests and prints
1. **Hand-test scenes in Ask Azu's console:** `mm_make` (a use → a quote → a job card), `mm_review` (takes on the wall → approve → the label), `mm_video`, `mm_layers`, `mm_glb`, `mm_sound`.
2. **A Node test of the quote rule, the label rule and the new checks**, with MUTATE.
3. **A feature file for the flow and the hosts**, with MUTATE.
4. test12q, test12r, test12p, test12o and test11l stay green alone.
5. **The prints, first:**
   - `p93\cap\make_media.png`: the flow's foldout, Premium / Playful × light / dark;
   - `p93\cap\heroes.png`: each hero on the wall beside its code twin.

**Out of this round:**
- Unity;
- the paid takes (H4-H6);
- swapping the Lab's wall photo for the Wikimedia one (a later call);
- 360 portals;
- guide-script drafting;
- new voice or sound generation.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report), `COMPONENT_MAP.md`, `STATE_MAP.md`, `VOICE_MAP.md`, and the media maps.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes.**
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p93\`.
- **Ports:** 8642 stays up. Serve the 8644 "before" copy and stop it by its port's process.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet).
- **Budget:** one round. If it runs low, stop at a green point and write `p93\HANDOFF.md`. A, then C (the hosts with fixtures), then B, then D, E.

WHAT (acceptance):
1. **The record shape and the label rule**, with Node tests.
2. **Make media in place** gives a job card in about 4 clicks, and its files come back as Draft takes.
3. **Review on the wall** and Authoring v0.
4. **The four hosts** play their fixtures and follow the ladder.
5. **H1 plays;** H2 and H3 play if ready.
6. **The scenes pass, the files are green alone, and the prints are made.**
7. **The merge plan has "P9.3 done"** and the tracker.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds table;
- the counts and times;
- EDITOR_INDEX changes;
- the decisions, with options and your recommendation;
- the questions for the developer (each one says what the feature does first);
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


