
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


## `And now: Lab round -- merge P6.5 (the Media, Guides and AR blocks, designed anew; the small fixes folded in), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P6.4 redesigned Knowledge Check, Poll, Collect and Feedback, finished the Editor's edit-in-place work, hid the wall's 3D under the card and made the self-test light (512b6ea).
- The developer reviewed `design_review/blocks_5.html` and made call 79. Read it with calls 70, 73, 75, 77 and 78.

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

### A · The family: Media, Guides and AR
The blocks: **Gallery**, **Before and After**, **Video**, **3D Model**, **360 Panorama**, **Audio Guide**, **Place In AR**.

For each block:
1. **Look first:** today's block in the four looks, PT at text L.
2. **Write 3 lines** on the immersive version.
3. **Build it from the shared parts** (P5's media components are the hosts). A missing part goes to App › 1.2 › Components or becomes an element, with its "Used by N". Nothing is drawn inside the block.
4. **Keep the other strong directions** as options on 4.3, each with its ▶.

What each block must solve (`scratchpad\p60\P6_PLAN.md`, the P6.5 rows):
- **Video and 360 Panorama look different at rest.** Today both are a picture with a round button. Each must say what it is before the tap (motion for the video; the panorama's sweep and its drag hint for 360).
- **Place In AR (M12):**
  - its glow no longer outshines Actions' main button: one main Button rule, not two (`.arfocal` vs `.apills .focal`, `card/blocks.css`);
  - its hand-drawn part goes, so the [reuse] ratchet reaches **0** in every kind.
- **Gallery, Before and After, 3D Model, Audio Guide:** each one's pages (its media) edited in place in its 3.3.7 foldout, as the Story's are.
- **One media frame:** the media kinds share one frame, caption and credit part, and one play/expand control.

### B · Folded in (call 79 b)
1. **The old tests:** the core run on 512b6ea (`scratchpad\core_out_512b6ea\`) lists the reds. Fix each test that still clicks a table that became an accordion (`tr.pick[data-pick="gstep"]`, the old lens matrix, the fonts tables). Fix the test's selector, not the page. A red that is a real page bug gets fixed at its owner, named in the report.
   The core run on 512b6ea (run alone, 32 min; its self-test bad=0) has **19 red files of 38**. The core tier had not finished since P5.3, so these reds come from P6.0 to P6.4, not only P6.4. `core.json` there has each file's failed lines.
   - **Rerun each red file alone first.** Only what is red alone counts.
   - **Then sort each red into one of two kinds:**
     - **Stale:** the test points at a control that moved. Fix the selector or the expectation, and say what moved.
     - **A real bug:** fix it at its owner.
   - **The 19 files, and what the run said:**
     - **Crashed before their checks** (a control no longer visible or found): test10k, test10n, test10p (`@D.wall.langs.list.1.locale`, now in 8.1's accordion), test9n (`m.page` = gallery).
     - **Editor order and placement:** test10q (7.1's rows), test10x [once] (1.3 and 7.1 parts drawn twice or off their node), test9t [skip] and [mine] (the Guide script's steps), test9u [deep] and [minutes], test10u (a click timed out).
     - **Components and their reach:** test10v and test10w (the registry now has 30 components, with Stamp and Question), test11c [reach-card] and [reach-blocks], test11l [same] (the 48 option combinations no longer sign as the base).
     - **Possibly real bugs, look closely:**
       - test10h [accent]: App › Accent no longer reaches the Story's Open Row;
       - test10c [http]: an `assets/` file the page names does not answer;
       - test10g [call15]: the additions list in App › Design system;
       - test10b [roots];
       - test9da: Azu over words on step g1 in dark (463 px);
       - test8n: "Moving on" when a block scrolls away.
2. **Words that wrap at text L:** Feedback's "Pouco útil" (two lines) and the guide button's "Visita com o guia · 3 min" ("min" alone on its line). Fix it at the owner (the Choice's or the pill's layout, or a non-breaking space between number and unit in the words' formatter), not per string.
3. **Compare Points' place names:** it still keeps its own names. It reads them from `world/places.js` (`placeById`), as Related does.

**Out of this round:** P6.6's closing (every kind's reach table, the whole demo card in the matrix, the FULL tier). Unity.

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §3, the P6 row; §5, calls 16, 17, 64-79;
- `scratchpad\p60\P6_PLAN.md` (the P6.5 rows: M12, Video vs 360);
- `design_review/blocks_5.html`.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan:** `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.16.0. Read §0.1 ("Edit in place") and the nodes this round touches: 1.2 Components, 3.3.7, 4.3, and each media kind's node.

**Setup:**
- `python build.py` must show every check at 0. The ratchets only go down.
- **No git writes**, including `git stash` and `git worktree`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p65\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start, by its pid. Never stop a process you did not start.
- **No other test run shares the PC this round.**
- **Captures:** take them after the entrance motion has settled.
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels" (the guarded runner).

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `blocks/`, `components/`, `core/`, `world/`, `media/`, `editor/`, `guide/`, `audiences/`, `screen/`, `tests/`, `tools/`, `build.py`.
- **Budget:** one long round. If it runs low, stop at a green point and write `p65\HANDOFF.md`.
- **Order of work:** B.1 first (the core tier green again), then A, then B.2 and B.3.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **The seven blocks are designed anew** and built from the shared parts. Each has before and after captures in the four looks, PT at text L. The other directions stay as options with their ▶.
2. **The [reuse] ratchet is at 0** (Place In AR's part gone); one main Button rule. Every ratchet is the same or lower.
3. **B is done:** each core red named in B.1 passes when rerun alone; no wrap in B.2's two places at text L; Compare Points reads `places.js`.
4. **The Editor:** every new row is on its index node, edited in place, and the self-test reaches it.
5. **Docs:**
   - EDITOR_INDEX v2.17.0 with its top note;
   - PROTOTYPE_STRUCTURE;
   - README;
   - the merge plan's "P6.5 done";
   - the tracker.

LOOK (Premium and Playful, light and dark, PT at text L; the Editor on its dark skin):
- each block before (8644) and after, and after a tap where it has one;
- Video and 360 side by side at rest;
- Place In AR beside Actions' main button;
- each Editor node changed, before and after.

TESTS. Feature tier only, one run at a time, each under the guard:
- the round's own test file and its MUTATE;
- each core test fixed in B.1, rerun alone;
- the full self-test, once at the end (`runtest8.ps1` with no `-tabs`), with its time and each walk's peak;
- test12h.

Use real input where there is a screen. Leave no run going when you hand back. Send ONE final report.

**The new file:**
- one section per block (its measurable promises);
- [rest] Video and 360 differ at rest (a measurable difference, not only the icon);
- [main] one main Button rule: Place In AR's and Actions' main button draw the same emphasis;
- [wrap] "Pouco útil" and the guide pill's minutes each on one line at text L;
- [compare] Compare Points' names are `places.js`'s (a renamed place reaches the block).

OUT OF SCOPE:
- P6.6's closing and the FULL tier.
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


