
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


## `And now: Lab round -- merge P8.2 (a livelier Azu: expression: the step's Gesture row, a tip's gesture, celebrate and shrug, the Secret line; the sit fixed), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- **P8.0 (90c2ac0):** the gesture library and the director, the look-at and the lean, the live 3D Azu in the tips, 7.1 › Gestures.
- **P8.0b (e146ce1):** one mascot source, the 3D models.
- **P8.1 (83f87cf, call 95):** the placement gestures: the edge lean, the sit on a block's edge, the hop over, in `mascot/placement.js`.
- **The developer made call 96 after P8.1. Read it:**
  - (a) the edge lean is variant (a), back to the edge; "belly in" goes;
  - (b) the sit is fixed in this round;
  - (c) the hop is accepted as built.
- This round is `_3.9_Azu_Alive_Study.md` §8 P8.2, the Expression family, placed by the author. Read §3, §4, §5 (1, 2 and 4) and §7.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Every self-test goes through `tests/runtest8.ps1`.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.

### A · The step's Gesture row (study §5.1)
- **A row beside the step's Mood in the tour editor.** It picks an Expression gesture and when it plays:
  - at the start;
  - at the end;
  - at a word of the line, chosen by tapping the word in the line, edited in place (memory "edit in place": no picker dialog, no per-field override button).
- Nothing else is set there: the rest comes from the library record.
- It plays through the director, which may skip it (the reading rule, the budget, Calm, Reduce Motion).
  - The row's passive mark says when it will not play and why, for example "Under Reduce Motion: a still pose" or "For Expert (Calm): not played".
- **The data:** the step's own field, at its lowest owner, read the same way in Unity. Name the field.

### B · A tip's gesture (study §5.2)
- A guidance tip can carry an Expression gesture, played when the tip shows. The tips keep their own triggers.
- It is edited in place in the tip's own row in the Editor, with the same mark as A.

### C · Celebrate and shrug (the new clips)
- **Celebrate a right answer:**
  - one short hop, 1.5 s at most;
  - only after the visitor's own action (a right guess, a found marker). Name the hooks you wire it to.
- **Shrug:** for an answer Azu doesn't know, or a "not here". Name the hooks.
- **The clips:** keyed by script in Blender 5.2 (`proj_guides/mascote/3d/rig_meshy.py`, as the 7 clips were), for every model. That spends no credits.
  - The models whose arms are fused to the coat lift an arm only to ~65°: say what each clip does on each model.
  - Keep the existing clips unchanged.
- **The records:** each has its Calm form, its Reduce Motion form (a still pose, no hop), its budget and its Unity key (the Animator trigger and its layer).

### D · The Secret line (study §5.4)
1. **A new kind of line,** at most one per place. Azu leans in, with its hand by its mouth (a procedural pose, or a whisper clip if the pose does not read), and shows a "psst" bubble: smaller, with its own style built from the tokens.
   - The Lab's checks (the theme ratchet, the components) stay at 0.
   - The bubble stays inside the Unity-buildable set (memory "Lab features must be Unity-buildable").
2. **The voice:** read which voices the Lab uses per language. Then check, from the providers' docs, whether each can whisper in EN and PT (Azure's SSML `style="whispering"`, or another way).
   - Write the answer in a table: voice, language, whisper yes/no, how.
   - **Render nothing, and spend no credits.** Until the developer approves a render, the Secret line plays its existing voice, or none. Say which.
3. **Editing:** the line's kind is picked where the line is edited, in place. The mark says when a second Secret line in a place will not play.

### E · The sit fixed (call 96 b, folded in)
- **The edge is the block's visible surface** (its card's background, or the first box that paints), not the element's box. Today the clip line floats ~20 px above the "Did you know?" card at step 2 (`scratchpad\p81\cap\z_sit.png`).
  - The peek and the sit keep one rule: never cover words or a picture.
- **The front arm is drawn in front of the block,** as a second pass of the same canvas (the arm's part only) over the block, so the figure reads as sitting, not peeking.
  - Unity: the MascotFront camera's layer, as P8.1's record says.
  - If a sit pose or clip is needed for the arm to rest on the edge, key it in Blender as in C.
- **Remove the "belly in" variant** (call 96 a), its knob and its code.

**Out of this round:**
- the Request step, the ladder and the knock (P8.3);
- any voice render;
- Unity;
- the FULL tier.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report; the Architect edits it), `LANG_MOTION_MAP.md`, `COMPONENT_MAP.md`.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p82\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet). One may map the voices and their whisper support.
- **Budget:** one round. If it runs low, stop at a green point and write `p82\HANDOFF.md`.

**THE LOOK (design gate, memory "math and eye"; the developer judges from prints):**
1. **Celebrate and shrug:** a 6-frame strip each, explorer and soldier.
2. **The Secret line:** the "psst" bubble next to a normal bubble, in Premium and Playful, light and dark, EN and PT.
3. **The sit:** step 2 before and after, at the phone's real size and zoomed ×2, with the arm in front. Judge it by eye: does it read as sitting on the edge?
4. **The Editor:** the step's Gesture row with a word picked, and the tip's gesture row, each with a mark.
5. Tune what does not read, and say what you changed.

WHAT (acceptance):
1. **The Gesture row and the tip's gesture** exist, are edited in place, play through the director, and carry their marks.
2. **Celebrate and shrug** are clips on every model, with records and hooks.
3. **The Secret line** exists with its bubble, plus the voices' whisper table, with no render.
4. **The sit** sits on the visible edge with its arm in front, and never covers words.
5. **"Belly in" is gone.**
6. **Each Unity path** is named.
7. **The merge plan's "P8.2 done"** and the tracker.

TESTS. One run at a time, each alone:
- **A new Azu file** (the next free name after `test12l`), with MUTATE:
  - [row]: a step's gesture at the start, the end and a word fires the director's decision at that moment; under Reduce Motion the still pose; the mark matches;
  - [tip]: a tip's gesture plays when the tip shows;
  - [clips]: celebrate and shrug exist on every model, and celebrate fires only after the visitor's action;
  - [secret]: the bubble's kind, one per place (a second does not play, and the mark says so);
  - [sit]: the clip line on the visible surface (within 1 px), the arm drawn in front, no words covered.
- test12l, test12k, test9x, test9e.
- **The full self-test once,** with its time and peaks.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the captures' paths;
- the voices' whisper table;
- the test counts, and the self-test's time and peaks;
- EDITOR_INDEX changes;
- the decisions, each with its options and your recommendation;
- the questions for the developer;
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


