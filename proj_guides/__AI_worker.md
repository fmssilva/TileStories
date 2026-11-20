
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


## `And now: Lab round -- merge P3.5b2b (edit any option: view only goes, the ⚠ on empty cells, "Filling an empty field", Undo names the options, the dimensions independent), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited, every edit lands only in those options' cells, and the phone shows it at once.
- b1 built the core (`core/scope.js`).
- b2a built the bar, the one profile with Settings, the visitor's defaults in 1.1, and one round of view only off the defaults.
- **This round, b2b, lets the author edit on any option, and makes the five dimensions independent of each other.**

**The model: calls 33, 35 and 36 in `_4.2_Lab_Merge_Plan.md` §5. Read them in full.**
- **Every option is equal; there is no "All" and no base.**
- An edit writes only the cell of the bar's options (call 35). There is no multi-pick and there are no linked cells.
- **"Filling an empty field"** (call 33 b) is an Editor row under 0 › Editor tools:
  - **For everyone** (the default): a value written for one option is also copied into every other option's cell that is empty;
  - **Only this option**: the value goes into that one cell.
  - A cell that has a value is never touched by a copy.
- **An empty cell shows nothing to the visitor** (call 33 c). The Editor shows the developer a ⚠ on it, as a passive signal, and one view lists every empty cell.
- **No ↺ per field** (call 36 e). Undo is the one way back, and its label names the field and the options, e.g. "Undo: Accent → Garden (Premium · Dark)". A cell is emptied on purpose by clearing the field.
- **The dimensions are independent** (call 36 c):
  - the Style has nothing to do with the audience;
  - Settings' Style is Premium · Playful, and "Auto" goes;
  - an audience no longer picks its own style nor its own visit length: Family's Playful and Quick go, and so do Expert's Deep and its lock (`lengthLocked`);
  - every dimension starts on its own visitor default (1.1).
  - This is a visible change: Family now opens in Premium · Classic.
- **Mode's visitor default becomes Phone** (call 36 a). Language stays Phone or the fallback (36 b).

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round; b2a is at 0d95804.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`'s rules for `core/scope.js` and `core/profile.js`;
  - `lab_src/EDITOR_INDEX.md` v2.3.9: the scope bar, 1.1, and 0 › Editor tools. This round adds rows: update the index to **v2.3.10**, with its top note.
- **Then read:**
  - `lab_src/tools/p35b_map.md` §6.1 "b2b". Its toast, marks, ↺ and "Use for all" are replaced by the model above.
  - `STATE_MAP.md`, "The cells" and the one profile.
  - In `src/`: `core/scope.js`, `core/profile.js` (`profileOptions` :50-60, `profileResolve`), `core/undo.js`, `editor/shell.js` (view only, `undoBar`), `editor/kit.js` (`row()`, `scopeBar`), `editor/app-tab.js` (1.1), `phone/settings.js`.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b2b\`.
- The Lab server runs on 8642; leave it running. For the "before" captures, serve a `git archive` of HEAD on 8643, and stop that server when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3, **including its new paragraph on rounds that change shared code**, and step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels", **including "A round that changes shared code still closes on its feature tests"**.

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/profile.js`, `core/scope.js`, `core/undo.js`, the Editor's shell and kit.
- **Budget:** work in the order below. If your budget runs low, stop at a green point, write `p35b2b\HANDOFF.md` (what is done, what is not, the exact next step), and report.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every reader of an audience's `style`, `length` or `lengthLocked`, and of the follow picks `style: "auto"` and `length: ""`, with file:line.
2. Every place that writes a declared field, to check that each goes through `scopeSet`, so the ⚠ and the fill hold everywhere.

WHAT (acceptance), in this order:

1. **The dimensions independent (call 36 c, a):**
   - In `core/profile.js`, `profileOptions` resolves each dimension from the visitor's pick, else that dimension's visitor default. The audience never sets the style or the visit length.
   - These go, with every reader: `D.app.audiences.<a>.style`, `.length`, `lengthLocked`, `style: "auto"` and the length follow pick.
   - 1.1's audience columns lose Style and Visit length.
   - Settings' Style shows Premium · Playful.
   - The bar's "Family's" marks go.
   - Mode's visitor default is Phone.
   - No alias.
2. **Edit any option:**
   - Remove b2a's view only: the `shell.js` capture, the line, and "Back to the defaults" as a view-only exit. Keep the "Only previews" hold and its "Back to the bar".
   - Every edit lands in the bar's cell through `scopeSet`.
3. **Undo names the options:** `undoSnap` takes the field's label and, for a declared field, the options of the cell written. The Undo bar reads, e.g., "Undo: Accent → Garden (Premium · Dark)". An undeclared field reads as today.
4. **"Filling an empty field":**
   - The row goes under 0 › Editor tools: For everyone (default) / Only this option. `scopeSet`'s `fill` reads it.
   - Clearing a field empties only its cell; a clear is never copied.
5. **The ⚠ on empty cells:**
   - `row()` shows a small ⚠ on a declared row whose cell for the bar's options is empty. It is passive: no button, and its tooltip names the options.
   - One view lists every empty cell by field name and options, each a link that opens the row with the bar set to those options. It is reached from a count on the bar, e.g. "⚠ 2 empty", shown only when any cell is empty.
   - Names, not ids, in every message.
   - Time the draw on the Guide tab: no row may slow the tab by more than 10 %.
6. **Docs:**
   - EDITOR_INDEX v2.3.10;
   - STATE_MAP (no view only, the fill row, the independent dimensions);
   - PROTOTYPE_STRUCTURE;
   - THEME_MAP (Style has no Auto);
   - README (the new test);
   - the merge plan's "P3.5b2b done" under item 33;
   - the plan tracker.

LOOK (captures at 390×844 for the phone and at the Editor's width; the Editor on its dark skin; mosaics in the scratch folder):
- **The Editor:**
  - a row with an edit on Playful · Dark and its Undo label;
  - a row showing the ⚠, with its tooltip;
  - the bar's "⚠ n empty" and the list it opens;
  - the "Filling an empty field" row;
  - 1.1 without the audiences' Style and Visit length.
- **The phone, before and after (the HEAD copy on 8643):**
  - Family's first screen and card at Full;
  - Expert's tour, Classic now;
  - Settings' Style row in EN and PT, light and dark.
  - Name every pixel that differs and its cause. Expected: only Family's style and the visit lengths, plus Settings' Style row.

TESTS. This is the feature tier only, per the new rule: real input where there is a screen, and each new check run with `MUTATE=1`, which must turn it red.
- **New `tests/test11n.js`:**
  - [edit] on Playful · Dark, an edit lands in that cell only, and the phone shows it at once;
  - [undo] the Undo label names the field and the options; Undo puts the cell back;
  - [fill] For everyone fills only empty cells, Only this option writes one, and a clear is never copied;
  - [warn] an emptied cell shows the ⚠ and the bar's count; the list opens the row on those options; the phone shows nothing there;
  - [indep] Family opens on the visitor defaults (Premium · Classic), Expert is not locked to Deep, and changing the audience changes neither the style nor the visit length;
  - [names] no `lengthLocked`, no audience `style` / `length`, no Style "auto", and no view-only line left in `src/`.
  - MUTATE: a fill that overwrites, an audience that still sets the style, and an Undo label without the options.
- **The tab's self-test:** `tests/runtest8.ps1 -tabs app` (from PowerShell), bad=0.
- **Two named files, rerun alone:** `test11m` (the bar) and `test11k` (the scope core).
- **Nothing else.** Other test files that pin Family's Playful, Expert's Deep or view only wait for the core run. The Architect starts that run on a worktree alongside the next round. List the ones you expect to go red, with the check and why, so that run's reds are known in advance.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. If it is on battery, stop the timing checks and say so.
- A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE:
- The audiences becoming Expert · Fun, their named design picks (Expert's Sharp, the ornaments), and the migration of their cells (b3).
- Words in boxes (b4) and words by audience (b5).
- What shows as tags (b6).
- The guide's tips and Show less (b7).
- Adding, removing or renaming a dimension's options in the Editor.
- Topics (P4).
- G38 and G39.
- Unity.

Stop when:
- items 1-6 are done;
- test11n and its mutations pass;
- `-tabs app` is bad=0;
- test11m and test11k are green;
- the captures and the pixel diff are named;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- the files changed, by item;
- the readers of the audiences' style and length that were removed;
- test counts, and the test files you expect the core run to turn red (file, check, why);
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


