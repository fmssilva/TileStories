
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


## `And now: Lab round -- merge P6.4 (the Play and Community blocks, designed anew; the Editor's in-place leftovers; a lighter self-test), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P6.3 redesigned the Stories, Visit and Navigation blocks and turned most of the Editor into edit-in-place (e9e6422).
- 1286c2c restored 3.3.7's Shown row and made the self-test run in guarded slices.
- The developer reviewed `design_review/blocks_4.html` and made call 77. Read it with calls 70, 73 and 75.

**The PC (call 77 c, read first):** this is a 16 GB laptop, and the developer had to restart it twice when test runs grew to 8 GB.
- One heavy process at a time: one Edge or Playwright run, never two.
- Every self-test goes through `tests/runtest8.ps1`, with its memory guard.
- Before every timed run, check that free memory is over ~3 GB and the CPU is under ~40 %.
- If a run gets close to its guard, stop it and say so. Do not wait it out.

**The direction for P6** (call 70 d, kept by 73 a): design every block anew from its parts up (components → elements → parts → blocks).
- **The look:** modern, minimalist, "wow" and immersive, in Premium and Playful, light and dark.
- **Content:** the Ribeira Palace only.
- **The demo card** shows every block, element and part, each with its ▶.
- **The default is the bold direction;** the other good ones stay as Editor options.
- **The design gate** (`design-work-needs-math-and-eye-and-review-gates`): arithmetic checks *and* a designer's look. Write the bold version of each block first, then build it. Do not just tidy what exists.

### A · The family: Play and Community
The blocks: **Knowledge Check**, **Poll**, **Collect**, **Feedback**.

For each block:
1. **Look first:** today's block in the four looks, PT at text L.
2. **Write 3 lines** on the immersive version.
3. **Build it from the shared parts.** A missing part goes to App › 1.2 › Components or becomes an element, with its "Used by N". Nothing is drawn inside the block.
4. **Keep the other strong directions** as options on 4.3, each with its ▶.

What each block must solve (P6_PLAN):
- **One question type for all four** (M6): Knowledge Check, Poll and Feedback ask in the same type role and use the same Choice component, with one chosen state.
- **Poll:**
  - its results are shown after a vote, as bars that read at a glance;
  - the pick leaves a trace (M2).
- **Collect:**
  - the stamp becomes the album's stamp, the wall's tile, drawn by a shared part. Its own `<svg>` goes, so its 1 hand-drawn part reaches 0;
  - collecting leaves a trace (M2) and links to the album (You).
- **Feedback:**
  - line icons from the shared set (M13), not colour emoji;
  - a "Thank you" chosen state (M2).
- **Knowledge Check:** keep P6.0's answer marks; align it with the one question type.

### B · The Editor: the in-place leftovers (call 75 d; `scratchpad\p63\HANDOFF.md` has each exact next step)
1. **3.3.10 Lenses:** a "Topics" row inside each block, story row and guide step, beside Shown. The Yes/No matrix goes. 3.3.10 keeps the turn-on and "Shown from", with a tagged count that links back. Change the index node.
2. **1.3 Settings and You › Settings:** each switch moves into the element it offers:
   - voice, speed, captions, music and the mascot get "Visitor may change it" in Guide 7.1;
   - sound, help and language go to their homes.

   Settings keeps a read-only "Settings shows" view, with links back.
3. **4.7 topics and the Guide script's steps** (`src/guide/tour.js:178`): convert them to the accordion. `tools/inplace_check.js` then lists 0 tables with a picked row's slot; make that count a ratchet at 0.
4. **1.2 Fonts:** fold its two tables into the Display face rows, and drop what they repeat.
5. **1.3 Main AR's finding switches vs Marker Config › 2.6:** one home per finding part, with its switch inside it. Change the index if it prescribes the split.
6. **The hooks** that target the rows you convert (`on("ed*.html")`, selectors, `audiences/*`, `guide/*`, `mascot/azu2d.js`, `editor/shell.js` steps): move each one into the foldout that draws the row. No hook may be left matching nothing. P6.3 lost Shown this way.

### C · Two fixes
1. **The wall's 3D model over the card.** As the card opens (Half), the wall's 3D object ("the lost building rises", with its Reconstruction label) is drawn over the hero's top line (`scratchpad\p63\frames\M.png`). Hide or clip it under the card's sheet at its owner (`media/stage.js` / `world/world.js`), with a Unity path (the card's canvas sorts above the AR layer).
2. **The places self-test walk:** it peaks at ~2.7 GB with slices of 10, over the 1.5 GB budget, and its texts walk ran past 20 min.
   - Find which tab's controls weigh the most (`-tabs places`, `-tabs app`, etc., one at a time).
   - Fix the cost at its owner: a smaller or cost-based slice, or a control that rebuilds too much.
   - Speed up the texts walk, or give it its own limit.
   - Goal: every walk under its budget, and the no-`-tabs` run finishing in about 10 min.

**Out of this round:** Place In AR's hand-drawn part (P6.5), the media blocks (P6.5).

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §3, the P6 row; §5, calls 16, 17, 64-77;
- `scratchpad\p60\P6_PLAN.md` (the P6.4 rows: M2, M6, M13);
- `scratchpad\p63\HANDOFF.md`;
- `design_review/blocks_4.html`.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan:** `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.15.0. Read §0.1 ("Edit in place") and the nodes this round touches: 1.2, 1.3, 2.6, 3.3.7, 3.3.10, 4.3, 4.7, 7.1.

**Setup:**
- `python build.py` must show every check at 0. The ratchets only go down.
- **No git writes**, including `git stash` and `git worktree`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p64\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start, by its pid. Never stop a process you did not start.
- **No other test run shares the PC this round.** The Architect runs core after you finish.
- **Captures:** take them after the entrance motion has settled.
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels" (the guarded runner).

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `blocks/`, `components/`, `core/`, `world/`, `media/`, `editor/`, `guide/`, `audiences/`, `screen/`, `tests/`, `tools/`, `build.py`.
- **Budget:** one long round. If it runs low, stop at a green point and write `p64\HANDOFF.md`.
- **Order of work:** C.2 first (it makes every later self-test cheap), then B, then A, then C.1.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **The four blocks are designed anew** and built from the shared parts. Each has before and after captures in the four looks, PT at text L. The other directions stay as options with their ▶.
2. **Collect's hand-drawn part is at 0.** Every ratchet is the same or lower.
3. **B is done:**
   - the in-place check counts 0 tables with a slot;
   - no hook matches nothing.
4. **C is done:**
   - no 3D over the card;
   - every self-test walk is under its budget;
   - the full self-test takes about 10 min.
5. **The Editor:** every new row is on its index node, and the self-test reaches it.
6. **Docs:**
   - EDITOR_INDEX v2.16.0 with its top note;
   - PROTOTYPE_STRUCTURE;
   - README;
   - the merge plan's "P6.4 done";
   - the tracker.

LOOK (Premium and Playful, light and dark, PT at text L; the Editor on its dark skin):
- each block before (8644) and after;
- the card opening over the wall, in 3 frames: no 3D over the title;
- each Editor node changed, before and after.

TESTS. Feature tier only, one run at a time, each under the guard:
- the round's own test file and its MUTATE;
- the full self-test, once at the end (`runtest8.ps1` with no `-tabs`), with its time and each walk's peak;
- test12g.

Use real input where there is a screen. Leave no run going when you hand back. Send ONE final report.

**The new file:**
- one section per block (its measurable promises);
- [question] one question type and one chosen state across the four;
- [inplace] Topics in a block's foldout, by real input, reaching the phone, and 0 tables with a slot;
- [settings] a "Visitor may change it" switch in 7.1 reaches the phone's Settings;
- [stage] no wall 3D pixel over the card's hero when the card is half open.

OUT OF SCOPE:
- P6.5's blocks.
- The core and FULL tiers.
- Unity.

Final report:
- each block's design in 2 lines;
- the files changed;
- the captures' paths;
- the test counts and the self-test's time and peaks;
- the decisions, each with its options and your recommendation;
- anything open;
- the round's time, and how much of it was tests;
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


