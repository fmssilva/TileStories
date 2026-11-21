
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


## `And now: Lab round -- merge P3.5b7b (Show less on the words' row; which guidance level is in force), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** b1 to b7 are done (commit e9ee3fd). b7 moved the guidance (Azu's tips, `src/guidance/`) into the framework:
- the tips' words are content words (Language · Audience);
- Shown is tags;
- At most a tour is a cell by Visit length;
- App tips carry Show less.

**This short round, b7b, fixes two things from b7's review (call 44).** The Architect runs FULL right after it.

1. **Show less on the words' row (call 44 a).** Today the link is a block under the words, with a 44 px tall tap area. It makes an App tip's bubble one row taller. "Ask about the view" then no longer fits beside Azu, and the placement moves it up the wall onto Terreiro do Paço's marker (b7's `diff_ph_tip.png`).
   - Put the link at the end of the words' row: "Ask me about anything you see. <u>Show less</u>". It wraps to its own row only when the row is full.
   - Its tap area stays at least 44 × 44 px, but it must not make the row taller: let the hit area overflow, with negative margins or a pseudo-element.
   - The bubble keeps its place beside Azu. Its height equals the same bubble without the link, whenever the link fits.
   - The words are a `<button data-gdbub>` today (`gdBubHtml`, `guidance/present.js`). Change the bubble's layout only as far as the link needs. The CTA, the ✕ and the tail keep their places.
   - Unity: name the path, e.g. a HorizontalLayoutGroup with wrap, or the link as a TMP link inside the words' text with its own hit rect.
2. **Which guidance level is in force (call 44 b).** test9i has been red since f6ac0d3 (17 Nov) on [aud] and [talk]. `gdInForce` (`guidance/catalog.js`) makes the audience's level win whenever it differs from 7.4's Guidance level (`D.app.audiences.<a>.guidancePreset`: Expert → First visit, Fun → Family).
   - So picking Quiet (or any level) in 7.4 changes nothing in Simulate a visit. The Editor shows one level while the phone uses another.
   - Make **one rule** and state it in STEP 1's plan. Recommended, in the framework's way (call 34: a number that varies by an option is a cell by that option):
     - The Guidance level is a value by Audience. 7.4's Guidance level row edits the bar audience's cell. With the bar on Fun it reads Family; on Expert, First visit.
     - App › Profiles › Audience › Guidance level is the same value. Keep one owner, the lowest (domain-centric): the row lives in 7.4 and Profiles reads it back, or Profiles' row goes. Name which in EDITOR_INDEX.
     - The rows a preset writes (Talkativeness, the room, the limits, each kind's cap and gap, the Mix) show the values in force for the bar's audience.
     - A hand change makes that audience's level Custom. If that needs those numbers as cells by Audience, use the scope's cells (`scopeField`), with no new store.
   - If the rule grows beyond a short round, stop after STEP 1. Write the plan to `p35b7b\PLAN.md` and report, before building item 2.
   - The visitor's side must not change: Who's exploring → Fun still gives the Family values in force, and Expert in Settings gives First visit.

**The model:** in `_4.2_Lab_Merge_Plan.md` §5, read calls 33 (f), 34, 43 and 44, and the "P3.5b7 done" text under item 33.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`: `core/scope.js`'s rules (`scopeField`, the cells) and the guidance's part;
  - `lab_src/EDITOR_INDEX.md` v2.3.16: 7.4 Overall (Guidance level, Talkativeness), and App › Profiles › Audience.
- **Then read:**
  - in `src/`: `guidance/present.js` (`gdBubHtml`, `gdLessOn`, `gdLessOpen`), `guidance/present.css` (`.gdless`), the bubble placement it calls, `guidance/catalog.js` (`gdInForce`, `gdPresetOf`, `gdPresetWrite`, `gdTalk`), `guidance/service.js` (`gdCtxBase`, `audience.set`), `guidance/editor.js` (the Guidance level row, Custom), `audiences/audiences.js`, `editor/app-tab.js` (the Guidance level row);
  - the tests `test9i.js` and `test11t.js`.

**Setup:**
- `python build.py` must show every check at 0: the theme ratchet, `js syntax` and the Unity lint.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b7b\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - Stop every server you start when you finish.
  - Never stop a process you did not start: name each one by its pid before stopping it.
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step. A PC restart must not lose the round.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `guidance/*`, `core/scope.js` if item 2 needs cells.
- **Budget:** item 1 first. A good green point is item 1 done with its checks. If the budget runs low, write `p35b7b\HANDOFF.md` and report.

SUBAGENTS: none needed. If you use one, read-only only (Sonnet).

WHAT (acceptance), in this order:
1. **Show less on the words' row.**
   - With the link, "Ask about the view"'s bubble is beside Azu, where it was at HEAD before b7 (adbf8ad).
   - When the link fits, the bubble's height equals the same bubble without the link.
   - The link's tap area is at least 44 × 44 px.
   - The panel and its levels work as in b7.
2. **One guidance level in force**, by the rule in your plan:
   - 7.4's Guidance level and Simulate a visit agree for the bar's audience;
   - Quiet in 7.4 makes that audience's simulated visit quieter;
   - test9i is green, updated to the rule where it pinned the old one.
3. **Docs:**
   - EDITOR_INDEX v2.3.17, with its top note and the rows you moved;
   - STATE_MAP;
   - PROTOTYPE_STRUCTURE;
   - README (the checks);
   - the merge plan's "P3.5b7b done" under item 33;
   - the tracker.

LOOK (the phone at 390×844, light and dark; the Editor at its width on its dark skin; mosaics in the scratch folder):
- **Before (b7 HEAD on 8644) and after:**
  - an App tip with Show less (the default wall);
  - a long App tip where the link wraps;
  - the panel;
  - 7.4's Overall with the bar on Expert and on Fun;
  - App › Profiles › Audience.
- **The pixel diff:**
  - the tip phone against adbf8ad (before b7);
  - only the link's own pixels may differ.
  - Name every other differing pixel and its cause.

TESTS. Feature tier only (README "Levels"). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **In `tests/test11t.js`:**
  - [less] the bubble beside Azu, and the same height as without the link, when it fits;
  - [less] the link's tap rect is at least 44 × 44;
  - [level] Quiet picked in 7.4 (a real select) with the bar on Fun changes Fun's simulated visit only;
  - MUTATE:
    - the link on its own row;
    - the audience's level ignored.
- **Rerun alone:** test9i, 9ja, 9p, 9t, 11t, 11s.
- **The self-tests:** the guide and app tabs. Each must be bad=0.
- **Nothing else.** The Architect runs FULL after this round. List the files you expect FULL to turn red, with the check and why.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. Also check the CPU: if it is above about 40 %, wait.
  - A timing check that fails once is rerun alone before it is called red.
  - Run the guidance tests alone, one at a time.

OUT OF SCOPE:
- Topics (P4).
- New presets.
- The scope bar's height.
- G38 and G39.
- Unity.

Stop when:
- items 1-3 are done (or STEP 1's plan is reported, if item 2 is too big);
- the new checks and their mutations pass;
- the reruns are green;
- the self-tests are bad=0;
- the captures and the pixel diff are named.

Final report:
- STEP 1's plan (short), with the rule for item 2;
- the files changed, by item;
- where each moved or removed Editor row went;
- test counts, and the files you expect FULL to turn red;
- the pixel-diff results and the mosaics' paths;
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


