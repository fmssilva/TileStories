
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


## `And now: Lab round -- merge P3.3a (the card's chrome onto the components), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.3 runs as two rounds.** COMPONENT_MAP §5 gives P3.3 about 30 files, so it is split:
- **P3.3a (this round): the card's chrome.** The parts around the blocks that every card shares move onto the components of P3.2's
  registry (`src/components/`).
- **P3.3b (next): the blocks' token pass and the card's panels.** The blocks' and the elements' literals mapped to the nearest token
  (COMPONENT_MAP §6 decision 7), the term popup, the viewer, Settings, See it as, Who's exploring, Explore, and the reach test's card
  half completed.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` **v2.3.1**. This round's nodes: **4.1 Card**, **4.2 Sections**, **4.6 Card Controls**,
    and **1.2 Design system** (the components' rows). Read §0.1 (the outline, its TODO lines) too.
- **Also read:** `COMPONENT_MAP.md` (§5 the P3.3 row, §6 decisions 1, 5 and 7), `THEME_MAP.md`, `DESIGN_REVIEW.md` (I6, I7, I14 and
  improvement 1), `README.md`, `STATE_MAP.md`, `EDITOR_MIGRATION_MAP.md` §5.3 (the files P3.3 shares).
- **Your plan names, for each new or moved piece,** its folder and its index node. If something does not fit the index, write the
  proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5, calls 7 (W's design wins for components), 9 (the metrics), 15 (the P3 theme
gate), 17 (the P3 component gate) and 22 (the P3.2 approvals).

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases. A duplicated family becomes one component with options, never an
  alias of the old classes (PROTOTYPE_STRUCTURE).
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground: every card the visitor sees, `card/*.css`, the self-test walks.

SUBAGENTS: read-only audits only (Sonnet). Useful ones: (1) list every class, inline style and literal of the chrome parts below, with
file:line and the component and token each maps to; (2) list every test that asserts a chrome part's class, size or colour.

WHAT (acceptance), COMPONENT_MAP §5's P3.3 row, the chrome half:
1. **The chrome parts onto the registry.** Each part below is drawn by a component of `src/components/` (or a new one there, with its
   Playful frame, its demo and its reach entry, if none fits), with its options, and none keeps its own colour, size, radius, shadow or
   duration:
   - the sheet, the grabber and the peek row;
   - the top band and the top bar; close and settings;
   - the nav bar: its inline styles move to the stylesheet;
   - the sticky action, the Locate label, the Open Row;
   - the section opener, the block frame, the page foot and the page chrome;
   - Contents;
   - the card's states and cues.
2. **Each part's Editor rows are born on their index node:** 4.6 Card Controls (one foldout per part: options, declared properties, Aa,
   demo), 4.1 Card (Sheet, Card layout, **Next card peek**), 4.2 Sections (the section opener and Next up). The components' own rows sit
   in 1.2 Design system › Components. A reference row, never a second switch, where a value lives elsewhere.
3. **The TODO lines this round builds go** (index §0.1): 4.1's "Next card peek", and 4.6's "Page chrome, page foot, section opener,
   block frame". 1.2's "Fonts and UI icons" stays for P3.3b. Say in the report which TODO lines you removed.
4. **DESIGN_REVIEW's card items:**
   - **I6** (the card's part): ✦, Azu, the Locate pin and Up next never float over the text above the section bar. The one bar itself is
     P4; this round only makes the card's bottom clear.
   - **I7:** "TEST · NOT IN THE APP · Demo Components" is developer-only: hidden in the visitor's view, shown in the Editor's.
   - **I14:** the back button and the page chips reach the 48 pt target (`--ts-button-height-s` 40 visible, 48 hit area, call 22 N1).
5. **The metrics follow COMPONENT_MAP §6 decision 1** (settled): W's where a fixed rule applies (13 pt minimum, the 48 target, nav bar
   64, disc 48, labels 13, grabber 36×5), `CardTokens.uss` elsewhere.
6. **The ratchet goes down by the chrome's share** and never up. Run `python tools/theme_ratchet.py --lower` at the end and report the
   four counts before and after.
7. **Carry-overs:**
   - if you edit `core/theme.js`, drop the `awaiting` flags of call 22's R1-R3 and N1-N2;
   - the Premium dark bubble tail hairline stays for P3.4 (the dock), and `--ts-picture-dim` on block pictures for P3.3b.

LOOK:
- Capture the card at Half and Full, a story page and a block page, in Premium light, Premium dark, Playful light and Playful dark,
  each beside its capture at HEAD (`b6dc910`) so the change shows.
- Judge each as a designer: does the chrome read as W's App design (call 7)? Is the card's bottom clear of the text (I6)? Do the back
  button and the chips look like touch targets (I14)? Does Playful show its frames?
- Count the clicks to reach each new 4.6 foldout from a fresh Detail Card tab.

TESTS (real input, each with `MUTATE=1`), in a new test file:
- **[chrome]:** each part of WHAT 1 is drawn by its component (its class from the registry) in all four looks, and no part keeps its
  own literal. MUTATE puts one literal back, and the check must go red.
- **[rows]:** each part's foldout is on its index node with a demo that rings the part on the phone. MUTATE moves one, and the check
  must go red.
- **[targets]:** the back button, the page chips, close and settings each have a 48 pt hit area. MUTATE shrinks one, and the check must
  go red.
- **[clear]:** at Half and Full, nothing floating covers the text above the section bar (I6). MUTATE lifts one floating part over it,
  and the check must go red.
- **[dev-only]:** I7's label is absent in the visitor's view and present in the Editor's.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words).
- **Shared ground** (every card), so the round closes on:
  1. the self-test over every walk, with `bad=0` (update its baselines once if the chrome changes what it walks, and say so);
  2. `node run_tests.js --core`;
  3. every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- PROTOTYPE_STRUCTURE (the chrome's rows in `card/` and `components/`);
- COMPONENT_MAP §5 (P3.3a done, P3.3b's list exact);
- THEME_MAP (the chrome's literals done);
- DESIGN_REVIEW (I6's card part, I7, I14 marked);
- STATE_MAP if a new `D.card` field appears;
- README if the baselines change;
- the plan tracker.

OUT OF SCOPE:
- P3.3b: the blocks' and the elements' literals, the term popup, the viewer, Settings, See it as, Who's exploring, Explore,
  `audiences/*`, `screen/*`, Fonts and UI icons;
- the dock and the guide's panels (P3.4);
- the one floating bar and the action bar (P4);
- the scope bar (P3.5b);
- Unity.

Stop when the chrome and rows tests and their mutations pass, the self-test is `bad=0`, CORE and the reruns are green, the captures are
judged and the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- test counts;
- the ratchet's four counts before and after;
- capture paths with verdicts, and the click counts;
- the TODO lines removed;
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


