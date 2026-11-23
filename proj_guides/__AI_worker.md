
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


## `And now: Lab round -- merge P6.1 (the blocks' shared rules), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P6.0 (commit 9d9c1c9) did three things:**
- planned P6 in six batches (`scratchpad\p60\P6_PLAN.md`; the merge plan's item 65);
- rebuilt the High batch on the shared parts;
- added the three block build checks: [reach], [literal] and [reuse], with "Used by N blocks" on App › 1.2.

The developer reviewed it (call 67). P6.1 is the batch of shared rules that every later block round stands on.

**The developer's direction:**
- The Lab is a prototype for design and structure. Keep the round lean.
- **Tests (call 67 d): feature tests only.** That means:
  - the round's own test file and its MUTATE;
  - the self-test of the tabs you touch;
  - at most 1-2 named files that test a shared function you changed.

  No core tier and no FULL in this round. One timed run at a time, and none still running when you hand back.

**STEP A, small and first:**
1. **test9w's 2 reds from P6.0** (`scratchpad\p60\HANDOFF.md`): [today]'s Poll part and [pause]'s "no scroll". Trace who sets `scr.scrollTop`; the suspects are listed in the HANDOFF. Fix the cause at its owner, then rerun test9w alone.
2. **Call 67:**
   - **(a) The condition scale is a step bar:** five joined segments filled up to the place's step, with the step's name under it, never boxes that look like buttons. It fits in PT at text L. Status and Compare Points share it.
   - **(b) One condition scale:** the wall's 4 outline levels are drawn from the card's 5 steps (Ruin and Lost share the last). One declaration, read by both the card and the marker's outline.
   - **(c) Approved:** `--ts-tap-slop` 10 px, and the word `wall_locator_this` ("This place" / "Este local"). Drop their P marks.
3. **The audio bar in Premium:** its track and its fill are too alike, so the bar reads full at 0:00. Give the track its own role (the shared Progress component's track), and meet 3:1 between the fill and the track in all four looks.

**STEP B, P6.1's batch (P6_PLAN's P6.1 rows):**
1. **The rename to Unity's keys,** and **a block registry:** one declaration per block kind, owning its visitor name, its label row, its Open Row words, and the parts the reach test reads. It takes over `tests/reachblocks.js`'s table with no alias.
2. **M3, a visitor name per block kind:** there are no Editor names on the phone. That covers Up next, the page's top bar, the chips, and the 4 kinds with no `kind_*` word (Inline, 3D Model, 360 Panorama, Contents). The names are in EN and PT, in Languages & Terms. The place names show in PT on PT.
3. **M7, a label row on every block:** Auto, Own words or None (call 16). Practical Info gets at least "Visiting".
4. **M8, Open Row words per kind** ("See all 4 pictures", "Read the story", …). Each is 44 px, and the arrow is its own element that stays still under Reduce Motion.
5. **M1, the swipe strips** (Timeline, Related, Gallery): they snap to the inset, never to x = 0, and the gallery's dots follow the scroll.
6. **M2 and M6, a chosen state after a tap:**
   - Poll and Feedback move onto the Choice component, with one question font;
   - Practical Info's "See more" becomes "See less" with its chevron turned;
   - Collect shows "Added".
7. **One block-spacing token** for the rhythm between blocks; no block's own margins.
8. **Digits without the slashed zero** in dates and times (the body font's alternate).

The [reuse] and [literal] ratchets must go down for every kind this round touches.

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §3, the P6 row; §5, item 236 (BLOCKS_MAP §4) and calls 16, 64-67;
- `scratchpad\p60\P6_PLAN.md`;
- `proj_guides/_3.8_guidance_plans/check_round23_blocks.md`.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"): `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.11.0. Read their rules, their top notes and the nodes this round touches (4.3 Blocks, 1.2 Components, 2.x outline, 8.x words).

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p61\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start when you finish.
  - Never stop a process you did not start: name each one by its pid before stopping it.
- **Before every timed run:** check the power (`(Get-CimInstance Win32_Battery).BatteryStatus`, 2 = mains), the CPU (wait if it is above about 40 %) and the free memory (wait if it is under about 2 GB).
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `components/`, `core/`, `editor/`, `world/` (the outline), `tests/`, `build.py`.
- **Budget:** one long round. STEP A comes first. If the budget runs low, stop at a green point and write `p61\HANDOFF.md`.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **STEP A:** test9w is green or explained. The step bar and the one scale are done. The two values are approved. The audio bar reads its fill in every look.
2. **The block registry** owns the visitor names, the labels, the Open Row words and the reach parts, with no alias.
3. **M1, M2/M6, M3, M7, M8, the spacing token and the digits** are done in the four looks, light and dark, PT and EN, at text L. Every target is 44 px.
4. **The ratchets went down** for each kind touched.
5. **The Editor:** every new row is on its index node, with its ▶, and has no code-name label. The self-test reaches the new rows.
6. **Docs:**
   - EDITOR_INDEX v2.12.0, with its top note;
   - PROTOTYPE_STRUCTURE;
   - README (the tests);
   - the merge plan's "P6.1 done";
   - the tracker.

LOOK (the phone in Premium and Playful, light and dark, PT at text L; the Editor on its dark skin, forced; mosaics in the scratch folder):
- the whole demo card, before (8644) and after;
- the step bar in Status and Compare;
- the marker outline from the same scale;
- the audio bar at 0:00 and mid-way;
- a Poll and a Feedback after a tap;
- Up next and a page's top bar in PT.

TESTS. Feature tier (call 67 d). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **One new test file:**
  - [names] no Editor name on the phone, EN and PT;
  - [label] each block's label row follows its option;
  - [openrow] the words per kind and 44 px;
  - [strip] the snap at the inset and the dots following;
  - [chosen] Poll, Feedback, See more and Collect leave their state;
  - [scale] the step bar, and the outline drawn from the same steps;
  - [audio] the fill is visible at 0:00 and grows.
- **Rerun alone:** test9w, test12c, and the self-tests of the Detail Card and App tabs.
- **Check the power state before every timed run.**

OUT OF SCOPE:
- P6.2-P6.6's blocks (unless a shared rule touches them).
- The core and FULL tiers.
- Unity.

Stop when:
- items 1-6 are done, or a HANDOFF names what is left;
- the new checks and their mutations pass;
- the reruns are green, or explained;
- the self-tests are bad=0.

Final report:
- what was built;
- the files changed;
- the captures' paths;
- the test counts;
- the decisions, each with its options and your recommendation;
- anything open;
- the time the round took, and how much of it was tests;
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


