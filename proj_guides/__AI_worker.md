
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


## `And now: Lab round -- P10.7g Suggestions: the engine, the moments, the one pace and the in-tour asks (calls 145, 164, 166), proj_guides\_4.7_Suggestions_Study.md`
GATE: Lab.

**Where we are:**
- **P10.7f is done** (review item 165): the facets, the graph (`world/suggest-graph.js`), the Linked places accordion and the themed medals. Its 70 new lines are rendered in Ryan · Duarte. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is `_4.7` §9's P10.7g row.** It is the last suggestions round before P10.8.
- **Read first:**
  - calls 145 (C1 only at pauses, A3, X1, T the in-tour asks), 164 and 166;
  - `_4.7` v1 §4.5 (the ranker on the graph), §4.7 (Azu's line per facet), §4.8 (the visit's memory), §4.9 (the gates), §5 (W) (F) (A) (T), §6.1 to §6.3, §6.7 (configure during the tour) and §9's P10.7g row;
  - P10.7f's `suggest-graph.js`, `suggest.js` and `medalsEarned`, and P10.7e's `facetFilter`.
- **The developer's answers to P10.7f (call 166):**
  - every place's name carries its article, as the palace's does (EN "the Arched gate", PT "a Igreja das duas torres");
  - the Arched gate gets the study's Also: Economic. Its edge with the palace reads 0.98; update test13u and test13m's counts.
- **Only the Ryan · Duarte voice set is rendered and published.** Spend no time on size or performance work: this is a prototype.
- **FULL fold-ins:** see the end of this brief.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test, and NOT the FULL tier.** Run the **core tier once, alone, at the end** (§9's row): `node run_tests.js` with the core list, as ONE background script under the lock.
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
1. **The engine** (`world/suggest-plan.js`, pure, over the graph):
   - `suggestRank` and `suggestWhy`;
   - `offerPace`;
   - the visit's memory, with Fun learning too;
   - the gates of §4.9 before any score.
2. **The moments** (C1: only where the visitor already pauses):
   - W1: a stop's end, with Add to the tour and the honest minutes;
   - W3: the look;
   - W4: What next?'s For you;
   - W5: the search's For you.
   - Each uses §4.7's `sg_*` lines. Also build A3 and X1 (Fun gets one chip and a motif line).
3. **The one pace** for the ambient offer, the look and the asks:
   - when two are due at once, the ask goes first;
   - at most three asks a visit;
   - nothing during the earthquake or for 2 min after;
   - if the visitor stays silent, the default stays.
4. **The in-tour asks** (`world/tour-asks.js`, `TOUR_ASKS`):
   - interests, the quiz along the tour, exploring together, captions;
   - Settings' new rows;
   - App › 1.3's Where to ask, for the four questions;
   - 6.0 › Azu's offers;
   - Settings › The guide › Suggestions.
5. **P10.7f's EDITOR_INDEX proposals** (review item 165; its report: 3.3.1 Linked places and Its facts, 3.3.7 Facts, 3.3.8 → 3.3.1, 3.2 a find's Motif, 8.2 the facet kinds, 6.2 › Medals and 1.3 → 6.2, 2.6 Still standing, 4.3 Points from): write them into EDITOR_INDEX with this round's own.
6. **The answers above:** the articles on the Lab's places (EN and PT, every place, the hero's and the lines' forms), and the gate's Economic Also.
7. **New guide lines** (the asks, the moments' lines, the pace's):
   - EN and PT, Fun and Expert;
   - warm, never "Now + name";
   - register them only; the Architect renders them in Ryan · Duarte.
- **Kept for later** (after P10.8): the ghost bead (H3), the wildcard (D2), the Related block's For you source.

### Tests (each alone; the feature's tests)
1. **test13w extended** (Node), with MUTATE on each rule:
   - the ranker's top 3 of §4.5;
   - the session's three steps;
   - the pace with the asks (two due at once → the ask first; three asks at most; silence keeps the default);
   - the gate's 0.98.
2. **Scenes, through the real controls:**
   - **`sg_stop`:** the wall tour; the palace's end offers Castle hill with the king's line; Add; the minutes are honest.
   - **`ask_quiz`:** at the second stop's end, "Sorry to interrupt…"; Yes → a question at the next stop; Settings shows Quiz along the tour: At stops.
   - **`ask_pace`:** an ambient offer at 3:00, so the interests ask waits until 7:00; nothing during the earthquake or for 2 min after.
   - **`sg_fun`:** Fun shows one chip and a motif line, and the memory learns.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test13x, test13u, test13v, test13t, test13m, test13n, test13l, test12v, test11y and test8q.
4. **The core tier, once, alone, at the end.** List its reds; fix only the ones this round caused.
5. **The print `p107g\cap\suggest.png`:**
   - the stop's end offer;
   - the look;
   - What next?'s For you;
   - the search's For you;
   - an in-tour ask;
   - Settings › The guide › Suggestions;
   - 6.0 › Azu's offers;
   - the four looks, plus text L.

**Out of this round:**
- the ghost bead, the wildcard and the Related block's For you;
- the FULL tier (the Architect's);
- Unity;
- paid media;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p107g\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 1-3 with their tests and hand off 4-7 in the tracker). Order: 6, 1, 2, 3, 4, 5, 7, the FULL fold-ins, then the tests.

WHAT (acceptance):
1. **The engine** gives the study's top 3, and the pace orders the offers and the asks.
2. **The four moments** offer with their reasons and accept in one tap.
3. **The in-tour asks** ask once at a pause and set the setting; Settings shows it.
4. **The places carry their articles**, and the gate is Economic too.
5. **The tests are green alone, the core tier ran and the print is made.** The merge plan has "P10.7g done" (the next free number; re-read the file's end), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines;
- anything open;
- the time;
- one commit message.

### FULL fold-ins (the Architect's triage of the 2026-11-27 FULL, item 167)
The FULL tier ran from 23:30 on 2026-11-27 to 04:01 (271 min). It ran at 79e989d with P10.7f still in progress in the tree, and 41 files failed. The Architect then reran those 41 alone at 8cfb558, after the 70 lines were rendered:
- **Green alone:** test10p, test10q, test9f, test9x, test13w and test13x.
- **Still red:** the rest, listed below with the Architect's reading.

**How to work through them:**
- For each file, decide whether the test is **stale** or the code has a **real regression**:
  - **stale** means the design moved on: rewrite the check to today's design, citing the call;
  - **real** means a regression: fix the code.
- Timebox this to about a quarter of the round. Hand the rest off in the tracker by name.
- Never weaken a check just to make it green.
- Run each file alone, once your own work is done and before the core tier.

1. **Stale: Sonia · Raquel is no longer offered (call 161 e).**
   - test10m: [every], plus [keep] ×3. Use a complete stand-in set, as test10q and test9x do.
   - test9da: Sonia offered.
   - test10n: [offer] and [composed]. Check what [offer] still expects beyond Ryan · Duarte 1885/1885 plus the device.
2. **Stale: names, counts and retired features:**
   - test11m: the bar's last tab is "Depth", not "Visit length". Use today's name.
   - test11n: "⚠ 109 empty" instead of "⚠ 1 empty". Make the test's own empty cell the only one, or count relative to the base.
   - test12f: Related's Picked by hand is now Linked places (P10.7f).
   - test13f: the album's stamps are now medals; You says Stamps.
   - test8u: the console's scene counts (the new sg_* and md_* scenes).
   - test10y [todo]: node 6.2 has no TODO lines. Add them, or drop it from the planned nodes if it is built.
   - test12b: a media record that does not resolve. Name it.
   - test9b: the live ElevenLabs answer (network). Mark it as needing the network and leave it out of the tiers' expected greens.
3. **Real (probably): rows with no demo.**
   - `D.app.depth.extraLevels` and `D.app.depth.extraImp` have no demo.
   - Affected: test9db ×3, test9ea, test9n ×2, test9dc (crash at a null scrollIntoView, probably the same rows).
   - Give the rows their demos.
4. **Real (probably): the tags and Shown.**
   - test11s (10 fails, then a timeout), test11t (5, then a timeout), test12g [inplace], test8l (Fun in the block's Shown, then a timeout), test11u [varies] ×2.
   - The block's Shown foldout and the tag migration (`{len, aud}`) disagree with these tests since P10.7c/d's Depth and visit-length work. Find out which side moved.
5. **Real (probably): routes and the strip.**
   - test12x: wt_flex, "tapping Castle hill did not hold the route", then a null `.state`.
   - test12z: the mini-map strip Off/Auto and Rest, then a null `.phase`.
   - test13b: a null `.state`.
   - test8p: a route's numbered pins; "I can't see any point of the wall right now".
   - test12r: tw_spot "the spotlight or the balloon's fixes are not all there".
6. **Real (probably): the tour's words and minutes.**
   - test9t ×6 ([teaser], [minutes], [intro], [short], [length], [article]) and test9u ×2 ([deep], [minutes]).
   - The tour's minutes or its intro lines changed. Note that [article] overlaps this round's articles.
7. **Others to read:**
   - test10x: 3.3.1 `pl:keywords` is drawn 129 times on 3.1. That is real: a row drawn on the wrong node.
   - test10h: Glass = Solid.
   - test12m: celebrate/shrug hooks (the medals' stickers?).
   - test9s: the ✦ menu's list is 35 px into the notch at 712.
   - test9i: [ratio] and [x10]; "Expert · Normal" is now the depth's name.
   - test8n: a shorter window's frame, 730 instead of 844.
   - test11q and test11v: click timeouts.
8. **Known, leave as is:**
   - test10c [http]: the page is 5.37 MB, over the test's 5 MB. Raise the bound to 8 MB (no size work in the prototype; call 161 e).
   - test11l: the 48 combinations' signatures. Re-baseline them only if your change explains them.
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


