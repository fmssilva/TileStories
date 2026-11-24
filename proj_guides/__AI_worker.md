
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


## `And now: Lab round -- merge P8.1 (a livelier Azu: the placement gestures: lean on the screen's edge, sit on a block's edge, hop over a block), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- **P8.0 (90c2ac0, call 92):** the gesture library (a kind of the effects library), the director, the look-at and the lean, the live 3D Azu in the tips, 7.1 › Gestures.
- **P8.0b (e146ce1, call 94):** Azu has one source, the 3D models; the model's still picture is the one fallback; the peek and the walk live in `mascot/peek.js` and `mascot/walk.js`.
- This round is `_3.9_Azu_Alive_Study.md` §8 P8.1: the Placement family's gestures, chosen by the placers, never by the author. Read §4 "The placement gestures fix the corner cases", §6 and §7.
- The developer asked for this (call 89): *Azu side on, "belly in", pressed against the screen's edge, so the corner cases are solved in a fun way*, and *hopping over a block so as not to stand on a picture*.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Every self-test goes through `tests/runtest8.ps1`.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.

### A · Lean on the screen's edge (a new place for both placers)
1. **A new candidate at each side of the phone,** in the tips' `gdSolve` (`guidance/present.js`) and the tour's `besideWords` (`guide/dock.js`). Today the phone's edge costs ×20.
   - Azu stands partly off the screen, clipped by the phone: its head and face stay in view, about 40-60 % of the figure. Measure it and name the value.
   - It is side on, pressed against the edge, and its bubble opens inward.
   - It is chosen by cost like the others, not forced: it should win where today's places cover words or a marker, or leave the bubble no side.
2. **The pose is procedural** (the bones and the model's root from code, layered on the clip, as P8.0's look-at is): the root turned side on, the body pressed to the edge, the head turned in toward the bubble and its target.
   - **Build two variants and capture both for the developer to choose:**
     - (a) **back to the edge:** Azu's back against the phone's side, facing in;
     - (b) **"belly in":** side on, the body drawn in against the edge (a lean of the body bone, never a scale), the head turned in.
   - Call 89 quotes the developer's words. Read them; don't guess.
3. **The Ribeira Palace's "Tap here." at the wall's own pan** (the Torreão's marker left of the head, the phone's edge right of it) must now get a side.
   - test9x's [tap here] changes: at that pan, the bubble is beside the head with the edge lean. "Above the head" stays allowed only where no place, the edge lean included, gives a free side. Keep its 4 px tail rule and its MUTATE.

### B · Sit on a block's edge
- **A candidate on the top edge of the block being told** (`_3.7` §4: the body behind the block, an arm in front). It is only offered where the figure covers no words and no picture's subject.
- **The peek is this same place.** Today the peek covers words: in the guide block "Meet the Ribeira Palace with the guide", Azu stands over "ask anything any time". The capture is `scratchpad\p80b\cap\after_peek.png`, and it is the same at HEAD.
  - The peek and the sit use one rule: a point on the block's top edge where the figure's box, measured by its opaque pixels, covers no text.
  - If no point is free, the figure goes elsewhere. It never covers the words.
- **The tour's tell (the told block)** may sit Azu there, in place of beside the words, when that place costs less.

### C · Hop over a block
- **A change of side or place arcs over the block between,** instead of crossing its words or its picture: today `moveMascot` / `gdArcFrames` draw a flat 2D hop.
  - The arc clears the block's top edge (measure the clearance).
  - The position comes from code; the pose is crouch, air, land.
- **The poses:** first procedural (the body bone and the root). If a pose does not read on the capture, key it as a clip by script in Blender 5.2 (`proj_guides/mascote/3d/rig_meshy.py`, as the 7 clips were) for every model. That spends no credits.
  - Keep the existing clips as they are, and say which way you went.
- **Calm:** a lower arc. **Reduce Motion:** no arc; the travel kind's reduced form (a fade out and in at the new place).

### D · The library, the director, the Editor
- The three are records of the gesture library (the Placement family): edge lean, sit, hop over. Each has its Calm and Reduce Motion forms, its budget and its Unity key.
- They play through the director, which already lets the Placement family play while the visitor reads.
- **7.1 › Gestures shows them** with their ▶.
  - A placement gesture's ▶ needs a place to show: it moves the guide's Azu to the nearest case where that gesture is chosen. Say which cases.
  - Its passive marks say when the placers can't choose it now, for example "no free edge" or "this block's edge has words".
- **Unity:**
  - the edge lean and the sit are a position from code plus the root's yaw and the bones in `LateUpdate`, clipped by the screen's RectMask;
  - the hop is the arc from code, with the Animator's crouch, air and land.
  - Name each one in its record.

### E · Fixes from P8.0b's review (folded in)
- **test9e: 46/2.** The tip's figure sits 3 px² over words on the wall's Tap-a-marker tip, since P8.0's live canvas. The placers' rule is "the figure covers no words", measured on the pixels that show. Fix the placement, not the test.

**Out of this round:**
- the Gesture row, the Secret, celebrate and shrug (P8.2);
- the Request step and the ladder (P8.3);
- voice renders;
- Unity;
- the FULL tier.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md`, `EDITOR_INDEX.md` (send changes in the report; the Architect edits it), `LANG_MOTION_MAP.md`, `COMPONENT_MAP.md`.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p81\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet).
- **Budget:** one round. If it runs low, stop at a green point and write `p81\HANDOFF.md`.

**THE LOOK (design gate, memory "math and eye"; the developer chooses from prints):**
1. **The edge lean, variants (a) and (b):**
   - explorer and soldier;
   - left edge and right edge;
   - in a tip on the wall (the Ribeira Palace's "Tap here." at its own pan) and in a tour step.
   - Premium and Playful, light.
2. **The sit on a block's edge:** the guide block (the case above) and a told block in a tour, before and after.
3. **The hop over:** a strip of 6 frames across a change of side over a picture block, with the arc's path drawn on.
4. **Judge each one by eye:**
   - Does the edge lean read as a character leaning on the glass, or as one cut off?
   - Does the sit read as sitting?
   - Does the hop clear the block?
   - Tune it, and say what you changed.

WHAT (acceptance):
1. **The three placement gestures exist** in the library, are chosen by `gdSolve` and `besideWords` by cost, and play through the director, with their Calm and Reduce Motion forms.
2. **The Torreão case has a side.**
3. **The peek and the sit never cover words.**
4. **The hop clears the block.**
5. **test9e is green.**
6. **7.1 › Gestures shows them** with their ▶ and their marks.
7. **Each Unity path** is named.
8. **The merge plan's "P8.1 done"** and the tracker.

TESTS. One run at a time, each alone:
- **A new Azu file** (the next free name after `test12k`), with MUTATE, measured by the test's own arithmetic on the pixels that show:
  - [edge]: chosen where today's places fail; the head in view; the share of the figure in view; the bubble inward and on a free side, its tail on the head; under Reduce Motion no travel;
  - [sit]: on the told block's top edge, covering no text; the peek likewise; none when the edge has no free point;
  - [hop]: the arc's lowest point over the block clears its top; Calm lower; Reduce Motion a fade with no arc;
  - [editor]: the three records, their ▶ and their marks.
- test9x, test9e, test9da, test12k.
- **The full self-test once,** with its time and peaks.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the captures' paths (variants (a) and (b) side by side on one sheet);
- the test counts, and the self-test's time and peaks;
- EDITOR_INDEX changes;
- the decisions, each with its options and your recommendation (procedural or Blender clips; the share in view; which ▶ cases);
- the questions for the developer (the edge lean's variant first);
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


