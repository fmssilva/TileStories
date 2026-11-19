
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


## `And now: Lab round -- merge P3.4b1 (the Lab's chrome and the art marked, the dead code gone, a strict ratchet), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.4b runs as three rounds** (the developer, call 26, 2026-11-19):
- **P3.4b1 (this round), no visible change:**
  - the Lab's own chrome goes in `LAB ONLY {}` regions;
  - the mascot's art goes in `DATA {}` regions;
  - the dead code goes;
  - the ratchet counts right and refuses new literals.
- **P3.4b2 (next):** the phone's ~80 literals in `guidance/*`, `card/page-open.js`, `card/effects.js` and `core/assets.js`, onto tokens, with `--ts-duration-long`; and present.css's Unity-lint items. These are visible, so they go through the developer's look.
- **P3.4b3 (last):** the 62 literals no round owns (`mascot/azu2d.css`, `mascot/azu-gl.css`, `phone/sheet.css`, `mascot/tile-styles.css`, `azu3d.css`, `models.css`); the json strict at `{}`; publish runs the checks.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src` (HEAD = the commit that briefs this round, after P3.4a2's `f4aae3c`, Lab v19).
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md`.
    - This round adds no Editor row: the regions are code markers.
    - Name the node only if a dead rule you delete was one's.
- **The survey this round starts from:** a read-only map at HEAD `6e16b19`, before P3.4a, copied into the repo for you as `lab_src/tools/p34b_map.md`.
  - §1: the per-file counts and "what the 515 really are".
  - §2: the LAB and phone verdict for each file, with lines.
  - §3: the mascot.
  - §5: the ratchet's problems A-F and the smallest design.
  - §7: the surprises.
  - Its line numbers are from before P3.4a. **Re-run the literal listing on today's files first** (the survey's `literals.py` is beside it as `tools/p34b_literals.py`) and work from the new lines.
- **Also read:** `THEME_MAP.md` §1.2, §2.2 and §4 (the Editor is never themed; `--u-*` is the Editor's skin), `COMPONENT_MAP.md` §5, `README.md`'s Levels, and `tools/theme_ratchet.py` and `tools/unity_lint.py` in full.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 15: the P3 theme gate;
- call 26: this split, the Lab chrome as LAB ONLY, `--ts-duration-long`.

**The rule for a region, strict:**
- `LAB ONLY` is only for what never ships in the app: the Editor (the Guide tab, the POI Editor, `--u-*`), the Lab page around the phone, the device's case, the Game view stand-in, developer-only screens and marks (`.testtile`, Demo Components' marks), and stand-ins for the phone's own OS UI (the permission alert, OS Settings).
- **Anything a visitor sees on the phone is never LAB ONLY**, however small.
- `DATA` is only for art: the mascot's palette and path data, its props, its reactions' timings when they are a Rive state.
- If a rule mixes the two, split it. The global focus ring at base.css:30 is the known case: a LAB rule for the Lab's controls, and the phone's rule on its token, with no visible change on the phone (same colour, or a token of that exact value).

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.

WORKER MODEL: Opus + effort High. Shared ground: the build's checks (every round's build runs them), `core/base.css` (every page), the self-test walks.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. re-list every literal in the P3.4b files on today's lines, with the survey's verdict carried over, and flag any line whose verdict changed because P3.4a moved it;
2. confirm each dead rule is dead: no reference in `src/`, `tests/`, `tools/` or the built page (selectors built in JS strings too);
3. list every test that reads the ratchet's json, a region marker, or a count this round changes.

WHAT (acceptance):

1. **The Lab's chrome in `LAB ONLY` regions** (the survey's 360, re-counted):
   - `guidance/editor.css`: one region around the whole file (its one phone rule, `.gdchip`, holds no literal: check it still holds none);
   - `core/base.css`: the Lab page palette, `--u-*`, the page header, the Game view, the `.ph` case, `.hint`, `.testtile`, the Demo marks, the POI Editor (the survey's 4-5 blocks);
   - `guidance/present.css`: `.gdchip`'s demo clock and the OS alert and OS Settings stand-ins;
   - `guidance/editor.js`: `GD_KIND_INK` (the Editor timeline's colours).
   - **The focus ring split** (above).
   - Done when no phone rule sits in a region. The test below proves it on the rendered page, not by reading the CSS.
2. **The mascot's art in `DATA`:**
   - `mascot/azu2d.js`: one region at the top, holding a named palette (for example `AZ_ART`) and the `MASCOT` and `AZPROPS` strings built from it; `azMouth2d`'s mouth fill moves into the palette.
   - `guidance/present.css`: Azu's flinch and shake (a mascot reaction).
   - The mascot looks exactly as before: a pixel diff of Azu in its states, before and after, is 0.
3. **The dead code gone:**
   - the first `MASCOT` (azu2d.js, overwritten before use);
   - `.vseg` (base.css);
   - `.gdmove` (editor.css);
   - `.bt-bar`'s `4s` (present.css, always set inline).
   - Each is proved dead by the audit before it goes.
4. **The ratchet counts right and refuses new literals** (`tools/theme_ratchet.py`; the survey's §5 design):
   - It initialises only when the json **file** is missing, never when the json is `{}`. With `{}`, any literal in any file fails.
   - `--lower` only lowers: per file and kind, `min(now, base)`. A file at 0 drops out, no file is added, and an increase still prints and fails.
   - It strips `/* */` comments before counting.
   - `easing:"cubic-bezier(` counts once.
   - Zero durations (`0s`, `0ms`) do not count.
   - It counts the regions per file as a fifth kind (`regions`), so a new `LAB ONLY` or `DATA` region is an increase and shows in review.
   - Ship the counting changes with the json in the same change: every count goes down or stays the same.
5. **The Unity lint skips `LAB ONLY` regions** (`tools/unity_lint.py`): the Lab's chrome never goes to Unity. `DATA` stays linted. Its count goes down by the regions' items. List them.
6. **The tests that pin the old counts:**
   - test10t.js:62 asserts the guide's colour share `> 0`. Make it hold at 0 (`>= 0`, and `=== 0` once the guide is done).
   - test10t.js:53's list of LAB selectors repeats the regions: read the region-stripped text instead, so the list has one home.
   - test11b.js:107 checks `SKIP_DIRS`. Keep `SKIP_DIRS` as it is: the region is the one mechanism.
7. **Notes for P3.4b2 and P3.4b3** (do not build): the survey's §7 items still open (`--u-line` and `--u-panel` undefined, the reactions in two files, durations in constants such as `PO_MS`, JS animations the lint cannot see), each with a recommendation.

LOOK:
- No visible change is the point. Prove it with a pixel diff against P3.4a2's commit (`f4aae3c`):
  - the phone: a card, the guide's beat, the tour end, Azu in its states, Settings;
  - the Lab: the Editor's Guide tab, the POI Editor, the Demo screen, the device's case;
  - the OS alert and OS Settings stand-ins, and the focus ring on a phone button and on a Lab button.
  - All in Premium light and dark.
- Any pixel that differs is named with its cause. Expected: none, apart from the focus ring if its colour moves onto a token of a different value. If it does, say so and keep the old value.

TESTS (real input, each with `MUTATE=1`, which must turn the check red), in a new test file (or two, if one would run over 4 minutes):
- **[ratchet]** on a fixture in a temp copy (never in `src/`):
  - one literal of each kind;
  - a literal in a comment (not counted);
  - `easing:"cubic-bezier(` (counted once);
  - `0ms` (not counted);
  - a `{}` json that stays strict;
  - `--lower` that never raises;
  - a new region counted as an increase.
  - MUTATE brings back one of the old behaviours.
- **[regions]:**
  - on the rendered page, no element inside the phone (`#ph .ts-app` and its overlays) takes a style from a rule inside a `LAB ONLY` region;
  - every region pair is closed.
  - MUTATE wraps a phone rule in a region.
- **[art]:** Azu's pixels unchanged in its states, and `MASCOT` built from the palette. MUTATE changes one palette colour.
- **[dead]:** the removed selectors are referenced nowhere. MUTATE adds one back with a reference.
- **[lint]:** the Unity lint skips `LAB ONLY` and still reads `DATA`. MUTATE moves one phone item into a region.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words, 12 against 11), and, red since before P3.4a2: test9m (crashes at section 9), test9w ([today] poll, [pause] scroll), test9h ([room]).
- **Shared ground**, so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. test10t, test11b and every other test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- THEME_MAP: the region rule (the strict one above), the ratchet's new counting and its fifth kind, the counts before and after;
- README: the ratchet's and the lint's behaviour, how to lower, the new test file;
- COMPONENT_MAP §5: P3.4b split into b1 (done), b2 and b3, each with its exact list;
- PROTOTYPE_STRUCTURE: if a file's role changes;
- DESIGN_REVIEW: the items this closes;
- the plan tracker.

OUT OF SCOPE:
- P3.4b2: the phone's literals (present.css and .js, editor.js:391's swipe, page-open.js, effects.js, assets.js), `--ts-duration-long`, present.css's shadows and tween tags.
- P3.4b3: azu2d.css, azu-gl.css, phone/sheet.css, tile-styles.css, azu3d.css, models.css; the json at `{}`; publish.py running the checks.
- Consolidating the Editor's own colours onto `--u-*`: optional, and not this round.
- P3.4a's and P3.4a2's files (`guide/*`, `world/guide-button.*`, `world/camera-ask.*`, `agent/*.css`, `components/*`, Settings' guide rules in present.css and present.js), apart from a region marker or a dead rule the audit proves.
- Unity.

Stop when:
- the tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the pixel diffs show no change;
- the ratchet is lowered;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- the regions by file, with what each holds and why it is Lab-only or art;
- the dead code removed, with its proof;
- test counts;
- the ratchet's counts before and after (four kinds plus regions), and the Unity lint's items before and after;
- the pixel-diff results;
- the tests whose pinned values changed, with old and new values;
- anything open;
- the notes for P3.4b2 and P3.4b3;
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


