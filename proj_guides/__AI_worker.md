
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


## `And now: Lab round -- merge P3.5b1 (the scope core: one resolver, one write, cells per option, no visible change), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar:** at the top of the Editor the author picks the options being edited (Style, Mode, Language, Audience, Visit length), every edit lands only in those options' cells, and the phone shows it at once.
- It runs as eight rounds (call 32).
- **This round, b1, builds the core and changes nothing visible.** The bar itself comes in b2a.

**The model is call 33's. Read it in full; it replaces the survey's base-and-override model:**
- **No "All" and no base profile.** Every option of a dimension is equal.
- **A declared field holds one cell per combination of the options of the dimensions it varies by.** A field varying by Audience and Visit length has 2 × 3 = 6 cells.
- **Reading:** the phone reads the cell for the visitor's current options, exactly.
  - An empty cell resolves to *empty*, and its reader shows nothing.
  - Never fall back to another option.
- **Writing:** a write sets the current cell. With "Filling an empty field" on **For everyone** (the default), the same value is also copied into every other cell of that field that is empty.
  - A cell that has a value is never touched by a copy.
  - Later edits reach only the cell edited.
- **The five dimensions are fixed, and their options are data** (an editable list per dimension; the Editor row comes later):
  - **Style:** premium · playful;
  - **Mode:** light · dark;
  - **Language:** the wall's languages;
  - **Audience:** today still explorer · family · expert (the move to Expert · Fun is b3's, because it is visible);
  - **Visit length:** quick · classic · deep.
- **What a field varies by is declared once, by kind** (call 33 (g)):
  - design varies by Style · Mode;
  - words by Language · Audience;
  - what shows and how much by Audience · Visit length.
  - A row may declare its own (D4's table).

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src` (HEAD = the commit that briefs this round, Lab v21).
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md`;
  - the Editor index: `lab_src/EDITOR_INDEX.md` (v2.3.8). This round adds no Editor row.
- **The survey this round starts from:** `lab_src/tools/p35b_map.md`.
  - §1: the write paths, the 7 per-profile stores and their 15 resolvers, the 9 edits the phone never shows.
  - §3: the data moves.
  - §4: the tests.
  - §6.1: b1's file list.
  - §7: the surprises.
  - Its model (`{all, by}`, a base) is replaced by call 33's; its file list and risks still hold.
- **Also read:**
  - `research/PROFILE_CONTEXT_EDITING.md` v2 (the study; its "All" and base parts are superseded by call 33);
  - `STATE_MAP.md`;
  - `src/core/profile.js`, `src/core/state.js`, `src/core/undo.js`, `src/editor/shell.js`, `src/editor/kit.js`.
- **The design calls**, `_4.2_Lab_Merge_Plan.md` §5: 20, 21, 32 and **33**.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet at 0 included.
- No git writes, including no `git stash`: the Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b1\`.
- The Lab server runs on 8642; leave it running. For the before copy (`git archive` of HEAD), use port 8643, and stop that server when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.

WORKER MODEL: Opus + effort High.
- Shared ground: `core/*` (every page), the components' registry, the self-test walks.
- **Budget:** work in the order below. If your budget runs low, stop at a green point, write `p35b1\HANDOFF.md` (done, not done, the exact next step), and report.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. every direct reader of a per-profile value today (the map's 15 resolvers, plus any the map missed), with file:line;
2. every reader of `P.profile.look` and `P.profile.time` (about 11 and 12);
3. the 19 test files that click the Editor's profile bar, and how each drives it.

WHAT (acceptance), in this order:

1. **`core/scope.js`, the one place a scoped value is read and written:**
   - the five dimensions and their option lists, as data;
   - the declarations by kind, and the per-field declarations;
   - `scopeKey(field, ctx)`, the cell key of a field for a context (only the dimensions the field varies by, in a fixed order);
   - `pv(path)`, the value for the phone's current options: the exact cell, or empty;
   - `scopeSet(path, value, {fill})`, which writes the current cell and, with fill, copies into the empty cells only;
   - `scopeCells(path)`, every cell of a field with its key and whether it is empty (for the ⚠ and the views later).
   - Unity: one ProfileValues service (a cell table per field) and a ScopeDimensions asset; write the mapping as a comment.
2. **The readers go through `pv`:** the 15 resolvers of the map's §1.3 and the card's readers (`card/controls.js`, `card/sections.js`, `card/blocks.js`, `card/chrome.js`), `core/theme.js`'s wall theme, and `components/registry.js`'s `compLookPick` / `compOpt`.
   - No reader keeps its own per-profile lookup.
3. **The writes go through `scopeSet`:**
   - `editor/card-tab.js:77-85` (the `@path` rows);
   - `editor/app-tab.js:71` (the wall theme);
   - `editor/selftest.js` (`curOf`).
   - With every option on its visitor default the Editor behaves as today.
4. **The stores move to cells, with no visible change:**
   - On load, each declared field's value today is expanded into its cells: every combination gets exactly the value the phone shows for it today (today's base copied into every cell, then each per-profile value into its own cells).
   - Today's 7 stores keep only what is not yet declared. Move what this round's readers need; list what later rounds move.
5. **The code's names follow call 33**, with no visible change:
   - `P.profile.look` → `P.profile.style`, `P.profile.time` → `P.profile.length`, with every reader;
   - the internal word keys `look_*` / `time_*` where they name the dimension (the words shown do not change: b2a renames what the visitor reads);
   - the guide's `D.guide.panel` value `classic` → `captions`, its label unchanged until b2a.
   - No alias: every reader moves.
6. **The bar tests share one helper:** a new `tests/bar.js` drives the Editor's profile bar (today's bar, the same clicks). The 19 test files that click the bar use it, so b2a changes one file.
7. **`mascot/size.js`'s `azCharApply`** (map §7.3: a phone draw writes author data outside Undo) stops writing `D.guide.*`. The mascot's character for an audience is read through `pv`, and the phone looks the same.

LOOK:
- No visible change is the point. Prove it with a pixel diff against HEAD on 8643, at 390×844, Premium and Playful, light and dark:
  - the wall;
  - the card at Full;
  - Settings;
  - Who's exploring;
  - the tour's dock;
  - a block page;
  - each of today's three audiences on the card and the tour;
  - Quick and Deep on the tour.
- Any pixel that differs is named with its cause. Expected: none.

TESTS (real input where there is a screen; Node where it is the core; each with `MUTATE=1`, which must turn the check red):
- **New `tests/test11k.js` (Node), the resolver table, about 40 rows:**
  - a field varying by Audience reads the Fun cell for Fun;
  - an empty cell is empty, never another option's;
  - fill copies only into empty cells and never overwrites;
  - Only this option writes one cell;
  - a field that does not vary by a dimension ignores it;
  - a cell key has a fixed order.
  - MUTATE: a fallback to another option, and a copy that overwrites.
- **New `tests/test11l.js`, expand-all:**
  - with every declared field expanded into cells, `modelSig` is identical for every combination of today's options on the card, the story, the demo and the gallery;
  - one changed cell changes only that combination.
  - MUTATE: skip one reader's move.
- **The 19 bar tests:** green through `tests/bar.js`.
- **[names]:** no `profile.look`, `profile.time` or `D.guide.panel==="classic"` left in `src/`.

TEST PLAN:
- **Check the power state before every timed run** (`(Get-CimInstance Win32_Battery).BatteryStatus`, 2 = mains). If it is on battery, stop the timing checks and say so.
- **This round touches `core/`, so it closes on CORE.** No FULL.
- **Known reds, not yours unless you touch them:**
  - test9i (4), test9l (3), test9p (1), test9q (2);
  - test8h (s5states words, 12 against 11);
  - test9x [promise];
  - test9m (crashes at section 9), test9w ([today] poll, [pause] scroll), test9h ([room]).
- **Shared ground**, so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. test11k, test11l, the 19 bar tests and every other test file you edited that is not in the core set, rerun alone.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- PROTOTYPE_STRUCTURE: `core/scope.js` and its rules;
- STATE_MAP: the cells, the stores that moved and those that wait, the renamed keys;
- THEME_MAP: Style's and Mode's names;
- README: the new tests and `tests/bar.js`;
- the merge plan's "P3.5b1 done" under item 33;
- the plan tracker.

OUT OF SCOPE:
- The bar's look and its tabs, View only, the visitor-facing names (b2a).
- Editing off the defaults: the ⚠ on empty cells, the "Filling an empty field" row, ↺ (b2b).
- The audiences becoming Expert and Fun, and the review views (b3).
- Words in boxes (b4), words by audience (b5), Shown (b6), the guide's tips (b7).
- Perspectives (W's Interests, the card's See it as): open, not this round.
- G38 and G39 (call 31): the next round that touches the theme's look.
- Unity.

Stop when:
- items 1-7 are done;
- the tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the pixel diffs show no change;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- the readers and writers moved, by file, and those left for later rounds, with the round each belongs to;
- the stores moved and the cell counts per field kind;
- test counts and the pinned values that changed (old and new);
- the pixel-diff results;
- anything open, including any place call 33's model is hard to fit;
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


