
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


## `And now: Lab round -- merge P3.5a2 (the Editor as an outline), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**A short round.** P3.5a (`5a9e438`) drew the eight tabs from one registry (`editor/tree.js`, `editor/plan.js`). This round changes
how they open and what they show at first sight. The developer must understand each tab in 2 seconds.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` **v2.3**. This round's spec is its §0.1 (the outline), §0.2 (each tab's first line), §4.3
    (Places as lists) and the glossary row "Marker Config".
- **Also read:** `README.md`, `STATE_MAP.md`, and `EDITOR_MIGRATION_MAP.md` §2 (the registry) and §8 (how P3.5a was built).
- **Your plan names, for each new or moved piece,** its folder and its index node. If something does not fit the index, write the
  proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan call that applies:** `_4.2_Lab_Merge_Plan.md` §5, **call 23** (read its six bullets).

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases. The POI picker is removed in the same round the list replaces it.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground: every Editor tab's opening state, the shell, `tree.js`, `plan.js`, the self-test walks.

SUBAGENTS: read-only audits only (Sonnet). A useful one: list every test file that opens a tab and expects a foldout open or closed, or
picks a POI with today's picker, before you change either.

WHAT (acceptance), the plan's P3.5a2 row and index §0.1-§0.2:
1. **Each tab opens as an outline** (§0.1). At first open, under the tab's first line:
   - its level-1 nodes are open;
   - each level-2 part is one collapsed line: name, short sub, and a count where it lists things ("12 POIs", "7 parts");
   - nothing deeper is open.

   Details:
   - A level-1 node that holds only rows, with no level-2 parts, stays one collapsed line with its count. That way the first sight never
     shows fields.
   - The Editor remembers, per tab, what the developer opened (in `ui`, never saved with the wall).
   - Open to level, Find and Collapse all stay. Collapse all returns the tab to its outline.
2. **Places shows three lists** (§4.3): **The wall**, **Zones** and **POIs**, as three headings.
   - At first open the headings are open and their items are collapsed. A POI opens on its sections 3.3.1-3.3.10, also collapsed.
   - Opening a POI makes it the phone's current POI, as the picker did.
   - **The list replaces the POI picker.** Remove the picker and its code, with no alias.
   - **The POIs list holds the order.** Each row has Move earlier / Move later (the glossary's words), as one Undo step. The phone's "N."
     numbering follows the new order.
   - The Lab has no zone data yet, so Zones shows the heading with its TODO lines (point 3).
   - Experiences and the Library use the same outline: their lists appear where the Lab has the data, and TODO lines appear where it
     does not.
3. **The final tree, with its placeholders** (§0.1):
   - Every node of index §4 is drawn in its place. Check that `tree.js` has every node of the §4 tables.
   - A **planned node** stays dimmed with its round ("PLANNED · P5.3"). When opened, it lists its parts as TODO lines.
   - A **partly built node** shows its built parts, then one **TODO** line for each part of its index "Owns" cell that is not built yet.
     Each TODO line names the round that builds it: the plan's table (P3.3, P3.4, P3.5b, P4, P5.x, P6) or "Unity".
   - Keep the TODO lines as data on the node in `tree.js`, never as text written in a module.
   - The final report lists every TODO line whose round you inferred, not read, so the Architect can check it.
   - Never group planned nodes into one "Later" line.
4. **Each tab's first line** is §0.2's text, word for word (Editor words: one language). Where a tab already has an intro paragraph:
   - keep what §0.2 does not say as that line's (i) help;
   - drop what it repeats;
   - say in the report which you did.
5. **Global Scene → Marker Config.**
   - Rename the tab's label and every Editor word, test and doc of the Lab that names the tab.
   - The tab id stays `global` (the glossary).
   - "Global Scene" joins the structure test's retired words for the Editor's labels. W's and Unity's own names in the docs stay as
     they are.
6. **DC37:** in 7.5 Ask the mascot, Ask about the view shows What's in view's state as a reference row ("Edit in Guide › 7.4 ›"),
   never its own switch (index 7.5). Update test8s, test9e and test9g, and remove test10x's allowed duplicate.
7. **The Experiences tab button looks dim** next to the others in the tab bar (the Architect's capture: `C:/Users/franc/AppData/Local/Temp/claude/40339de5183b80ad/2bab6f8c-33fb-4cd2-9e78-7d5d95377279/scratchpad/p35a_final/exp_L1_premium_light.png`). Find out why and fix it if it is a bug. If it is meant (a planned look), make it read as a tab that works.

LOOK:
- Capture each of the eight tabs at first open, with the phone beside it, in Premium light and Playful dark.
- Capture Places with one POI open, and the POIs list after a Move later.
- Judge each capture as a designer: can a newcomer say what the tab holds in 2 seconds? Are the TODO lines quiet, never louder than built
  rows? Do counts sit right-aligned on one line?
- Count the clicks of the three P3.5a tasks, plus "open the Ribeira Palace's card blocks". None may get longer than in P3.5a.

TESTS (real input, each with `MUTATE=1`), in test10x or a new test10y:
- **[outline]:** for each tab, a real click on the tab button shows its level-1 nodes open, every level-2 part collapsed, nothing deeper
  open, and the first line present. MUTATE opens one level-2 part by default, and the check must go red.
- **[todo]:** every planned node, and every partly built node with unbuilt parts, has its TODO lines, each with a round. MUTATE drops one,
  and the check must go red.
- **[places]:** the three headings are there; opening a POI selects it on the phone; Move later moves it in the list and in the phone's
  numbering, and Undo restores it. MUTATE breaks the order write, and the check must go red.
- **[name]:** no Editor label says "Global Scene".

TEST PLAN:
- **The machine is yours alone:** no FULL run this round.
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words).
- **Shared ground** (every tab's opening state), so the round closes on:
  1. the self-test over every walk, with `bad=0` (update its baselines once if the outline changes what it walks, and say so);
  2. `node run_tests.js --core`;
  3. every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red. Check the power state first: the PC must be on mains.

DOCS:
- PROTOTYPE_STRUCTURE (the outline's rule in `plan.js`; TODO lines on `tree.js` nodes; how a round removes a TODO line when it builds the
  part);
- STATE_MAP (`ui`'s remembered opens; the POI order's data path);
- EDITOR_MIGRATION_MAP §8 (what differs);
- README if the baselines change;
- the plan tracker.

OUT OF SCOPE:
- the scope bar and profile values (P3.5b);
- the card's chrome and the dock (P3.3, P3.4);
- zone data and any new data path beyond the POI order;
- Unity.

Stop when the outline tests and their mutations pass, the self-test is `bad=0`, CORE and the reruns are green, the captures are judged
and the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- test counts;
- capture paths with verdicts, and the click counts;
- the inferred TODO rounds;
- any proposed index change;
- anything open;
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


