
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


## `And now: Lab round -- merge P3.5b7 (the guidance's own per-profile columns become words, tags and pace cells; Show less; a section's tags), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited. Every edit lands only in those options' cells, and the phone shows it at once. b1 to b6 are done:
- the core, the bar, and editing on any option;
- the ⚠ and Undo with options;
- design by Style and Mode only;
- the audiences Expert · Fun;
- each word as one box in the bar's language (b4);
- the content's words by Language · Audience (b5);
- what shows, as tags on blocks, story rows, steps and places (b6).

**This round, b7, is the last of P3.5b.** The guidance (Azu's tips: section 7 of the Editor, `src/guidance/`) still has its own per-audience columns. b7 moves each of them into the framework (D3 A, call 33 f), the same way b5 did the words and b6 did what shows:
- **The tips' words** (Says, the "+ Family" variants via `saysAud`): content words, kind `words` (Language · Audience). The "+ Family" buttons go, because the bar replaces them.
  - b5 left the guidance's lines as `ui` "until b7". Move them now. Fun's own variant becomes the `|fun` cells; every other cell takes today's text.
- **Which items and groups play for whom** (`auds`, `aud`, `tourLen`, `perQuick` / `perDeep`): **b6's tags** (`item.tags`, read by `scopeShown`).
- **The pace's numbers** (At most a tour, `perTour` and the like): **cells by Visit length**, like the other pace numbers (call 34).
- **"Returning visitor"** stops being a profile. It is the visit's history, so it stays a variant on the tip.
- **Show less** (call 33 f): an app-guidance tip carries a Show less link. It opens a small panel with the Tips levels (All · Essentials only · Off, the current one marked). This is the same choice as in Settings; it is not in onboarding.

**It also does these, from the reviews:**
1. **A card section's Shown becomes the same tags** (call 43 a). The plain switch `D.card.sections.*.shown` (`poiSec`) migrates into `tags`, with the same `kTags` widget, chip and dimmed row as b6. With no tag, a section is for everyone.
2. **Azu over the words** (call 43 b). With Expert's r2 kept whole (b6), a capture showed Azu over "India" and "trade" at the end of the paragraph. Measure it at r2's step, the way test9da measures g1 (0 px over any words). Fix it if it is real, and add the check.
3. **The mascot's introduction** (`guide/mascot-profile.js`, `introRev`) uses the word box's AI-draft mark ("AI draft · to review", Still right), not its own per-language review flag (call 42 c).
4. **The quiz step's label on Fun:** 3.3.8 reads "A block no longer on the card" for a step whose block exists but is Expert only. Show the block's name, with its reason ("Its block: Not on Fun").
5. **`build.py` parses JavaScript:** run `node --check` on every file in `src/` and `tests/`, and fail the build on a syntax error. b6 found that a syntax error passed the build.

**The model:**
- In `_4.2_Lab_Merge_Plan.md` §5, read calls 33 (in full: f, g), 34, 35, 41, 42 and 43, plus the "P3.5b5 done" and "P3.5b6 done" texts under item 33.
- Then the survey `lab_src/tools/p35b_map.md`: §6.1 "b7" (files, tests, risks), §6.2 D3 and D4, and the table rows that name the guidance (`auds`, `tourLen`, `saysAud`, `perTour`).
- **Calls 33 f and 34 replace the survey where they differ.** Shown is tags, not cells.

**The migration** (one rule, in `scopeExpandAll` or beside it, as b5 and b6 did; no alias):
- **Simulate a visit must not change.** For each Audience × Visit length (6 combinations), the simulator gives exactly the timeline it gives at HEAD.
  - test9i and test9q are deterministic. Pin it **first**: a `tests/test11t_base.json` taken at HEAD, before any change, the way b6 pinned the phone.
- Every guidance word Fun and Expert hear at HEAD is the same after. Check it against a base, as b5's `test11p_base.json` did.
- `auds`, `aud`, `tourLen`, `saysAud`, `perQuick`, `perDeep` and the "+ Family" buttons go, with no alias. Say in the report what each became.

**The Editor:** fast, with no per-field clicks (modes, code declarations, passive signals).
- A tip's words use `kWords` (one box in the bar's language, the other language under it).
- A tip's and a group's Shown use `kTags`, with the chip and the dimmed row with its reason, as b6 did.
- A pace number edits the bar's Visit length cell.
- **Name every Editor node or row you add, move or remove** in EDITOR_INDEX **v2.3.16**, with its top note.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`: the rules of `core/scope.js` (`scopeShown`, `scopeTagSet`, the word kinds), the kit (`kWords`, `kTags`);
  - `lab_src/EDITOR_INDEX.md` v2.3.15: section 7 (the guidance), 3.3.7's sections, and Settings' Tips.
- **Then read:**
  - `STATE_MAP.md` ("The cells", "What shows: the tags");
  - in `src/`: `guidance/catalog.js`, `guidance/scheduler.js`, `guidance/service.js`, `guidance/editor.js`, `guidance/present.js`, `guidance/scenes.js`, `card/sections.js` and `poiSec`, `guide/mascot-profile.js`, `editor/kit.js`, `editor/plan.js`, `core/scope.js`, and test9da's measure.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b7\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For the "before" captures and the bases, serve a `git archive` of HEAD on 8644.
  - Stop every server you start when you finish.
  - Never stop a process you did not start: name each one by its pid before stopping it.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 3 (the tiers, and the paragraph on rounds that change shared code) and step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/scope.js`, `editor/kit.js`, `guidance/*`, `build.py`.
- **Budget:** work in the order below. If your budget runs low, stop at a green point and write `p35b7\HANDOFF.md` (what is done, what is not, the exact next step). Then report.
  - A good green point: items 1-3 done, items 4-6 left.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every reader and writer of `auds`, `aud`, `tourLen`, `saysAud`, `perTour`, `perQuick`, `perDeep`, "Returning visitor" and `D.card.sections.*.shown`, with file:line.
2. For each guidance test (`test9p`, `9q`, `9t`, `9ja`, `9jb`, `9se`, `9i`): what it reads of those stores.

WHAT (acceptance), in this order:
1. **The bases first:** `tests/test11t_base.json` (Simulate a visit's timeline for the 6 combinations, and every guidance word on Expert and Fun, in EN and PT), taken at HEAD.
2. **The guidance in the framework:**
   - the words are cells;
   - Shown is tags;
   - the pace numbers are Visit length cells;
   - the old columns and the "+ Family" buttons are gone with no alias;
   - Returning visitor is a variant, not a profile;
   - the timelines and words equal the base.
3. **Show less** on an app-guidance tip, and its panel, the same choice as Settings' Tips.
4. **A section's tags** (item 1 above), and the quiz step's label (item 4).
5. **Azu over r2's words** (item 2), the mascot's introduction mark (item 3), and `node --check` in the build (item 5).
6. **Docs:**
   - EDITOR_INDEX v2.3.16;
   - STATE_MAP;
   - PROTOTYPE_STRUCTURE;
   - LANG_MOTION_MAP (the tips' words);
   - README (the new test);
   - the merge plan's "P3.5b7 done" under item 33;
   - the plan tracker.

LOOK (captures at the Editor's width on its dark skin, and the phone at 390×844; mosaics in the scratch folder):
- **Before (HEAD on 8644) and after:**
  - a tip in section 7 with its "+ Family" variant and its audience columns;
  - a group's At most a tour;
  - 3.3.7's sections.
- **After only:**
  - a tip on Fun · Quick: its box, its Shown, its chip, a dimmed tip with its reason;
  - Show less on the phone, and its panel;
  - a section tagged Deep only, dimmed on Quick;
  - the mascot's introduction with the AI mark;
  - the quiz step's label on Fun;
  - Expert's r2 step with Azu placed.
- Name every pixel of the phone that differs, and its cause.

TESTS. Feature tier only (README "Levels"). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **New `tests/test11t.js`:**
  - [same] Simulate a visit's timeline for each of the 6 combinations, and every guidance word, equal `test11t_base.json`;
  - [words] a tip's Says edited on Fun · PT by real keys changes only `pt|fun`; Expert keeps its words;
  - [tags] a tip tagged Expert only does not play on Fun; a group's At most a tour edited on Quick changes only Quick;
  - [less] Show less (a real tap) opens the panel, and a level picked there is the same value as Settings' Tips;
  - [section] a section tagged Deep only is hidden on Quick and shown on Deep, with its chip and dimmed row;
  - [azu] at r2's step, kept whole, Azu covers 0 px of words (light and dark);
  - [none] no `auds`, `saysAud`, `tourLen`, `perQuick`, `perDeep` or "+ Family" left in `src/`;
  - MUTATE:
    - a tip that ignores its tags;
    - a pace number written to every visit length;
    - Show less writing a value Settings does not read.
- **Rerun alone:**
  - test9p, 9q, 9t, 9ja, 9jb, 9se, 9i, 9da;
  - test11s, 11r, 11p and 11l;
  - test8l.
- **The self-tests:** the app, guide and guidance tabs, and the tabs whose rows you moved. Each must be bad=0.
- **Nothing else.** The Architect runs FULL after this round. List the test files you expect FULL to turn red, with the check and why.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. Also check the CPU: if it is above about 40 %, wait.
  - A timing check that fails once is rerun alone before it is called red.
  - The guidance tests are long (test9t about 270 s): run them alone, one at a time.

OUT OF SCOPE:
- Topics, their Editor and the phone's Interests (P4).
- The live answers' system prompt by audience, beyond moving its words if they are a declared word.
- Adding a language or an audience.
- The scope bar's height.
- G38 and G39.
- Unity.

Stop when:
- items 1-6 are done;
- test11t and its mutations pass;
- the reruns are green;
- the self-tests are bad=0;
- the captures and the pixel diff are named;
- the docs are updated.

Final report:
- STEP 1's plan (short), and the learning summaries;
- the files changed, by item;
- what each old guidance store became, and where each removed Editor row or button went;
- the Azu measure at r2 (before and after, light and dark);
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


