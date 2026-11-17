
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


## `And now: Lab round -- merge P2.3a (the voice's Editor and Settings rows, the App tab's Settings, the language service), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- Read `PROTOTYPE_STRUCTURE.md`, `README.md`, `STATE_MAP.md`, `VOICE_MAP.md` and `LANG_MOTION_MAP.md` in full.
- **This round's spec:**
  - VOICE_MAP §5.3 (the Editor and Settings);
  - LANG_MOTION_MAP §3.1 (the language service);
  - LANG_MOTION_MAP §4: the language and Settings rows only;
  - LANG_MOTION_MAP §5 item 1 and the language tests.
- The motion service is P2.3b, the next round: leave `reduceMotion()`, `.reduce` and the motion rows as they are.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 4: the AI Guide config in two places;
- call 12: the voice map's decisions. The App tab's Settings section starts here, in W's shape (`D.app.settings`);
- call 13: the language decisions. P2.3 is split, and this round is P2.3a;
- call 14: Settings stays an overlay in W's look.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes: the Architect reviews and commits.
- P2.1 + P2.2 is done (`f6ac0d3`): `services/voice.js`, `voice-live.js`, `voice-coverage.js` and `editor/guide-voice.js`. P1b.2 gave you `core/profile.js` and `editor/kit.js`.

Domain spec, read ALL lines: `_4.2_Lab_Merge_Plan.md` (§1-3, §5), then the "P2" row of its table.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5: one home per feature, extension points, every feature in the Editor, each row naming its demo.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.
- `.clinerules/30-ui-content.md`: no hardcoded visible text.

WORKER MODEL: Opus + effort High. Shared ground: the visitor's language, which every word and every speaker reads, and the Guide, App, Languages & Terms and Card tabs.

SUBAGENTS: read-only audits only (Sonnet), e.g. the list of `P.lang` readers or the bypasses of LANG_MOTION_MAP §1.2.

TEST PLAN:
- **No opening baseline:** P2.1 + P2.2 closed green on CORE.
- **The machine is yours alone:** the Architect runs no tests while you work.
- **Shared ground, so the round closes on CORE:**
  - first the self-test over every walk, with `bad=0`;
  - then `node run_tests.js --core`.
  - The new test files join the core set.
- **Also rerun alone** `test10i`, `test10k`, `test10l`, `test10m` and `test10n`, plus every test file that reads `P.lang` (grep them).
- **Limits:** one test file at a time, 10 minutes each. A timing check that fails once is rerun alone before it is called red.

WHAT (acceptance):
1. **The voice's Editor and Settings** (VOICE_MAP §5.3, call 12):
   - the Guide tab's Voice and guide rows, each with its ▸ demo and one Undo step;
   - the App tab's Settings section (`D.app.settings.guide` and the language row "The visitor may change the language");
   - the visitor's Settings › The guide;
   - Forget.
   - **Carry-overs from P2.1 + P2.2:**
     - the cut labels ("A line with no record…", "Voice of the answ…") read whole;
     - Coverage's ▸ demo sits on its row;
     - `tools/review/inventory.json` no longer lists `D.guide.voiceSet`;
     - Don't say it!'s "I said it 1 times" reads correctly in both languages, and its recorded line matches the new wording.
2. **The language service** (LANG_MOTION_MAP §3.1, §5.1, call 13):
   - `services/language.js` holds `langResolve` (pure), `langNow`, `wordFor` (Unity's fallback order), `langLocale`, `fmtNum`, `fmtList`, `withLang`, and the `langPack` registry.
   - `P.lang` becomes `P.profile.lang`. Every reader moves to `langNow()`, with no alias. The structure check counts `P.lang`: 0.
   - Every writer goes through `setProfile` / `withLang`. Forget clears it.
   - **The bypasses of §1.2:**
     - the visible words go into the word table with owners;
     - the locale picks go on `langLocale()`, including the voice service's device voice and the recognition's and the AI's locale;
     - the grammar goes on packs;
     - numbers and lists go on `fmtNum` / `fmtList`;
     - the phone gets its `lang` attribute.
     - The structure check counts a `lang === "pt"`-style comparison outside `services/language.js`: 0.
   - `D.wall.langs.opensIn` and `near` are read. Call 13's defaults apply: the phone's language, and another region uses it.
   - A language with no grammar pack speaks the plain form and is listed as missing.
   - Right-to-left languages stay out of the Add list.
   - The preview bar gets the phone's language as a Lab-only stand-in.
   - The Card tab's Preview language row is removed.
3. **The language rows of LANG_MOTION_MAP §4,** in the kit's widgets, each with its ▸ demo and one Undo step:
   - a locale per language;
   - "Ready for visitors" (read-only);
   - "Same language, another region";
   - Opens in, now working.

LOOK:
- Capture the phone in Portuguese:
  - a step and a tip;
  - the card;
  - the tour's end;
  - Settings, with the speed chip showing "1,5×".
- Capture the language with no pack (French added).
- Capture the Editor's Guide › Voice and guide, App › Settings, and Languages & Terms.
- Judge each as a designer. Fix what is broken (cut, overlapping, an English word left on a Portuguese screen). List for P3 what only needs design.

TESTS (real input, each with `MUTATE=1`), as LANG_MOTION_MAP §5 lists for the language:
- the Node test of `langResolve` and `wordFor`;
- the language by real clicks;
- the Portuguese sweep;
- a language with no pack;
- an Editor change of the voice set or the offer reaches the phone, and Undo returns it (VOICE_MAP §5.3).

DOCS:
- PROTOTYPE_STRUCTURE: the language rule (no `lang==="pt"`) and the new module rows;
- README;
- STATE_MAP (`P.profile.lang`, `D.app.settings`, `D.wall.langs`);
- VOICE_MAP and LANG_MOTION_MAP: mark each row done.

OUT OF SCOPE:
- the motion service, Calm and the `.reduce` rename (P2.3b);
- components and colours (P3);
- W's screens (P4).

Stop when CORE is green, the reruns are green, the new tests and their mutations pass, the captures are judged and the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- test counts;
- capture paths with verdicts;
- every visible difference, with its reason;
- anything open;
- one commit message.


## `And now (parallel, read only): Lab prep -- the blocks map (prepares P6), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab, READ ONLY. It runs beside the P2.3a builder, which edits `src/` and runs the browser tests. If the Architect's prompt names this section, it is your brief.

**Why:** P6 rebuilds every Detail Card block only from P3's components and the tokens, with round 23's design decisions. `_3.8_guidance_plans/check_round23_blocks.md` (H1-H6, M1-M13) was written before the merge. This map makes P6's plan exact against the merged Lab.

**Files:**
- Write `proj_guides/_4.2_TileStories_Lab/lab_src/BLOCKS_MAP.md`, a new doc at version 0, shaped like `VOICE_MAP.md`.
- Scratch goes in your own folder.
- Never edit `src/`, tests, tools or other docs. Make no git writes.
- **Run no browser, no tests and no captures:** the builder's timing tests turn red under load. Read B's code from `git archive HEAD` into your scratch folder. For pictures, use the existing captures in `proj_guides/_4.2_TileStories_Lab/design_review/` and `DESIGN_REVIEW.md`.

**Read first:**
- `_4.2_Lab_Merge_Plan.md` §1-5 (above all calls 7, 9, 11, 14, 15) and the P3 and P6 rows;
- `_3.8_guidance_plans/check_round23_blocks.md`;
- `lab_src/COMPONENT_MAP.md`, `DESIGN_REVIEW.md`, `MEDIA_MAP.md`, `THEME_MAP.md`;
- `design_review/theme_proposals.html` (call 15's approved tokens);
- B's blocks: `src/card/` (`blocks.js`, `elements.js`, `contents.js`, `interactions.js`, and their CSS);
- Unity's card blocks, read only (search `Assets/` for the block views and `CardTokens.uss`).

THE MAP HOLDS:
1. **Every block kind B has, and every kind Unity has.** For each one:
   - its files and literals;
   - which P3 components it will be built from (COMPONENT_MAP's names);
   - its Editor rows and demo;
   - its Unity view;
   - the round 23 decisions (H / M) that touch it, each checked as still valid, changed by a later call, or done.
2. **The rename of B's block kinds to Unity's keys** (`"3D Model"` → `model_3d`). MEDIA_MAP recommends doing it at P6's start: list every place it touches.
3. **The reach test's block part:** what "every visible part of every block switches with every profile option" checks, per block.
4. **The order of work:** P6's 4-6 rounds, block by block, each with its files (sizes), its tests and captures (both looks, both modes, text L, the audiences, the 4 devices), what it needs first (P3, P5), and what can run alongside it safely.
5. **Open decisions,** in plain words with a recommendation, framed as "which default for this Editor option".

WORKER MODEL: Opus. SUBAGENTS: read-only (Sonnet) if useful.

**Final report:**
- the map's summary;
- the rounds and their sizes;
- the decisions;
- anything that blocks.


## `DO THIS IN 2 MAIN STEPS: PLAN AND ACT`
## `STEP 1 - PLAN`
Before you start executing and implementing things, perform a critical review of the project on disk, and prepare a granular blueprint for the given tasks to be done. For that do the following: 

### 1.1. Guidelines & Architecture Re-Grounding
- Workspace rules: read ./.clinerules/ (specifically 00-process.md, 10-structure.md, 20-code-quality.md, 30-design-system.md, 40-testing.md, 50-terminal_and_tools.md, 60-finishing.md)
- Structure map: read ./.clinerules/10-structure.md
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
   - **WHERE:** Exact disk paths per 10-structure.md.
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


