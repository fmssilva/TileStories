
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


## `And now: Lab round -- 80 % · Stories: the shelf, the weave, the endings, the tile comic, myth or fact, S2 and S3 (calls 178, 196), proj_guides\_4.9_Storytelling_And_Reels_Study.md`
GATE: Lab.

**Where we are:**
- **The foundations are done:**
  - B1 When: the wall's time.
  - B2 Where: the wall in the world.
  - B3 The beat: `story-plan.js`, `story-show.js`, S1 and S4.
- **The 80 % rounds done so far:**
  - **Routes:** S5 as a story route, the cameo's prop and voice, topic routes, the Butterfly.
  - **Time:** the zoom into 1755, the day, time in the card.
  - The merge plan's last items record them. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is "80 % · Stories"** in `_4.5.1` §6.1.1: `_4.9`'s **P10.11c** (stories everywhere) and **P10.11d** (story formats), built to 80 % on B3's beat.
- **Read first:**
  - **`_4.9_Storytelling_And_Reels_Study.md`:**
    - §4's F5 (the tile comic), F8 (close your eyes), F10 (the endings: a, myth or fact; b, the question; c, tell it back);
    - P4 (the weave), P7 (the ambient offer), P8 (the visit card);
    - §5.4 (the reach), §5.5 (the story spine), §5.6 (the Editor), §5.7 (the pipeline and its costs), §5.8 (the fixed rules);
    - §5.9 S2 "Two ravens and a ship" and S3 (the opera);
    - §6.2's P10.11c and P10.11d rows.
  - Calls 178 and 196 (Time's questions, decided overnight).
  - B3's `story-plan.js`, `story-show.js`, `story-editor.js`; Routes' `story-route.js`; P10.7g's one pace (`OFFER_PACE`); P10.10's visit card.
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.

**Media.** The developer approved the five-story pilot in call 178: about $0.63 in all, one comic panel per story plus at most one short video shot.
- **The painting first:**
  - pan and zoom;
  - the wall's effects;
  - the acts by reference;
  - then free engravings and portraits (Wikimedia Commons, public domain; for S2, Lisbon's coat of arms).
- **Then the tile comic (F5):**
  - At most 2 takes per panel, and only for the stories that need one (S2's ship and ravens, S3's opera; S1, S4 and S5 only if the painting cannot show the beat).
  - In the painted tile style: cobalt on tin white, flat, no photorealism.
  - Use Nano Banana 2.1 (about $0.034 a take).
- **At most one short video shot** (about $0.28; Gemini Omni Flash, on `hero/scripts/h4_generate.py`'s pattern), only where nothing else can show the beat.
- **The rules for every paid call:**
  - one new script, `hero/scripts/s11_media.py`, on `h6_images.py`'s pattern;
  - the ledger row is written BEFORE each call (`h4_lib.ledger_open` / `ledger_close`, `hero/COSTS.json`);
  - the key is read in-process only, with `h4_lib.key`;
  - never print a key, and never write one to any file, page or log;
  - **the total spend stays under $0.63.**
- **Pick the takes with the most wow.** The Lab uses drafts only.
- **No other paid media.** The Architect renders the Ryan · Duarte voices (and the cameo voices). No size or performance work.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test, and NOT the FULL or core tier.**
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **Time's answers first (call 196):**
   - **(3) The day is cyclic:** on the dial (`world/time-day.js`), night leads on to dawn. A drag past night carries on to dawn; a tap glides forward round the clock, never back through the day. Keep its speed rule (at most 2.2 light changes a second; Calm slower; Reduce Motion a cut) and test it in `tm_day` (night › dawn without passing dusk).
1. **The shelf (P10.11c):**
   - Explore › Stories, grouped by section, with "n of m heard". A finite list: no feed, nothing autoplays the next.
   - The card's Stories section lists every story of the place, read only, each with "Edit in its home ›" in the Editor.
   - The album's set stories become one-beat stories through `storyOf`.
   - The visit's memory `heard` (Heard ✓, never offered twice); it is kept across visits only if the visitor allows it.
2. **The weave (P4, §5.5):**
   - On the wall tour, the welcome's hook is paid off at the finale.
   - Finite teasers between stops, each paid off at the next.
   - The callback at the end.
   - Once a tour, a cameo.
3. **The ambient story offer (P7):**
   - A story is offered when its first place is held in view 12 s.
   - It goes through the one pace (`OFFER_PACE`) and the one owner of the guide's offers.
   - At most one unprompted story offer every 4 minutes.
4. **The endings (F10):**
   - **Myth or fact** (a): for S2 and S3.
   - **The question** (b): it may join the rally.
   - **Tell it back** (c): for Fun.
   - Never two stories in a row ending on a question.
5. **The two new stories:**
   - **S2 "Two ravens and a ship"** (Legend; its kind's line first; the find "a ship on the river with a bird above it").
   - **S3** (the opera) as `_4.9` §5.9 outlines it.
   - Each in Quick, Classic and Deep, Fun and Expert, EN and PT, with their comic panel where made.
6. **Story formats (P10.11d):**
   - **The tile comic** (F5): a panel as a beat's media, shown in both hosts, labelled as the app's drawing.
   - **Close your eyes** (F8): a sound beat on the existing beds, with a "close your eyes" cue and Reduce Motion's still.
7. **The visit card's Your stories** (P8): the stories heard on the visit card (P10.10); On / Off in App › 1.3.
8. **The Editor** (`_4.9` §5.6), edited in place, with no per-field override button:
   - App › 1.3 Screens › Explore menu › Stories (On / Off and its order);
   - 6.0 Shared rules › Stories (the reel's code declarations, The thread On / Off, the end's pace: passive);
   - 6.4's beat Media through Make media in place (the panel);
   - a place's Stories section (a view);
   - 1.3 › The visit card › Your stories.
   - Every new row gets its ▸ demo and its ? help through the row demos (test9x checks it).
9. **New guide lines** (S2, S3, the teasers, the callbacks, the offers, myth or fact, tell it back, the shelf's words): EN and PT, warm, never "Now + name". Register them only.

### Tests (each alone; the feature's tests)
1. **A Node test** for the shelf's grouping and counts, `heard`, the weave's pairs (each teaser paid off), the endings' rule (never two questions in a row) and the offer's pace, with MUTATE on each rule.
2. **Scenes, through the real controls:**
   - **`st_shelf`:** Explore › Stories; play one; Heard ✓; "n of m heard" moves.
   - **`st_weave`:** the wall tour's hook, a teaser and its payoff.
   - **`st_offer`:** a place held 12 s; the offer; a second offer waits the pace.
   - **`st_myth`:** S2's myth or fact, both answers.
   - **`st_comic`:** a panel beat in the film and on the wall.
   - **`st_card`:** the visit card's Your stories.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These must stay green alone: test14j, test14k, test14l, test14m, test14o (the dial), test8u, test9x, and the files this round touches (name them).
4. **The print `stories\cap\stories.png`:**
   - the shelf;
   - S2 with its panel and myth or fact;
   - S3;
   - a teaser and its payoff;
   - the offer;
   - the visit card's Your stories;
   - the Editor's rows;
   - the four looks, plus text L.

**Out of this round:**
- several phones (P10.12);
- Unity;
- any paid media beyond the pilot;
- the FULL and core tiers;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\stories\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-5 with their tests and hand off 6-9 in the tracker). Order: 0, 1, 5, 4, 2, 3, 6, 7, 8, 9, then the tests.

WHAT (acceptance):
0. **Night leads on to dawn on the dial** (call 196).
1. **The shelf, the heard memory and the card's Stories section work,** finite and honest.
2. **The weave pays every teaser off,** and the ambient offer keeps the one pace.
3. **S2 and S3 play with their endings** (myth or fact, the question, tell it back) and their panels.
4. **The visit card lists the stories heard.**
5. **The tests are green alone and the print is made.** The merge plan has "Stories 80 % done" (the next free number; re-read the file's end; the last is 196), and the tracker is current, including what was spent.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the media (searched, made, spent);
- the EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines (cameo lines and their voices listed apart);
- the "To 100 %" list;
- anything open;
- the time;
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


