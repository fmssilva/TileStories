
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


## `And now: Lab round -- merge P3.5b5 (words by audience: each content word is a Language · Audience cell, edited with the bar; the core run's reds), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited. Every edit lands only in those options' cells, and the phone shows it at once. b1 to b4 are done:
- the core, the bar, and editing on any option;
- the ⚠ and Undo with options;
- design by Style and Mode only;
- the audiences Expert · Fun;
- each word as one box in the bar's language (b4).

**This round, b5, makes the content's words vary by Audience as well as Language.** It does this the same way as every other declared field (calls 33 g, 34, 35, 37 b):
- **Today:** the content words are `{en, pt}`. Fun's own words are overrides (`D.words.ov`, `setOv`), edited in the 3.3.9 grid "What each audience reads". Fun inherits Expert's text field by field.
- **After b5:** each content word is a cell table keyed `lang|audience` and read through `pv`. Its box (b4's `kWords`) edits the cell of the bar's Language and Audience. The 3.3.9 grid goes, because the bar replaces it (the survey's §7 point 5: per-audience columns are a pattern the bar replaces).

**It also fixes the reds of the core run at ce9123a and the tests b4 left stale, and it counts every empty word on the bar** (call 41).

**The model:**
- In `_4.2_Lab_Merge_Plan.md` §5, read calls 33, 34, 35, 37, 40 and 41 in full, plus the "P3.5b3b done" and "P3.5b4 done" texts under item 33.
- Then the survey `lab_src/tools/p35b_map.md`: §6.1 "b5", for the files, the reader list and the risks, and §7 points 9 and 10.
- **Visit length does not change words** (call 34). Ignore the survey's "and visit length".

**Which words vary by audience**
- **The content's words**, kind `words` (Language · Audience). These are what a visitor reads and hears about the place:
  - the story's paragraphs and headings;
  - the blocks' texts;
  - the guide's Says and its steps' words;
  - Tell me more;
  - the games' and the quiz's words;
  - the terms' definitions;
  - the hero title;
  - the topic names;
  - the mascot's introduction.
  - Start from the fields 3.3.9 lists today (`ovFields`), then add every content word b4 moved to `kWords`.
- **The app's own words** stay Language only, kind `ui` (or the name you find fits `core/scope.js`). These are the interface: CardStrings, Settings, the buttons, the onboarding's question, and the audience and visit-length names.
- **Decided in one place:** the kind of each word family is declared once, the way `SCOPE_KINDS` and `scopeDeclare` declare the other fields. List the split in the report: which families are content and which are interface.

**The migration**
- Every content word gets the four cells `en|expert`, `en|fun`, `pt|expert` and `pt|fun`.
  - Expert's cells take today's text.
  - Fun's cells take Fun's own words where they are written, and today's text elsewhere.
  - So a Fun visitor and an Expert visitor read exactly what they read at HEAD. b3b's `test11p_base.json` already pins this field by field.
- `D.words.ov` and its readers go: `ovMap`, `setOv`, `ovState`, `hashOf`, "Inherited", "Own words N of M".
  - There is no default audience to inherit from (call 33 a). An edit on Expert never reaches Fun (call 35).
  - "For everyone" copies a new text into the other audience's cell only where that cell is empty (b2b).
- **Kept as a passive mark on the box:** an AI draft to review. It shows as a small "AI draft · to review" on that cell's box, and "Still right" clears it.
- **Removed:** "Check: the default changed". It has no meaning without a default. Say so in the report.
- One migration rule, in `scopeExpandAll`, as b3a and b3b did. No alias.

**The readers** (the survey's widest set, §6.1 "b5"):
- `core/words.js` `L`, and `services/language.js`;
- b4 made `wordFor` return the language or nothing. Now it reads the cell: no fallback to another language or another audience (call 41 a);
- `card/blocks.js` `wordIn`: its `o.en` fallback goes;
- `guide/tour.js`, `guidance/editor.js`, `guide/autotour.js`, `agent/*`, `card/terms.js`;
- `guide/voice-test.js` and `services/voice-coverage.js`: the voice coverage stays 100 % for each audience. Run `voicebench/export_script.js`. Its line count and characters must stay as at HEAD.
- **No reader may iterate a word's keys** (survey §7 point 9).

**The bar's empty count covers every word** (call 41 b):
- `wordsEmptyAll` and the Texts check's list (`locRefs`) become one list of every word: content and interface, every language, and every audience for content.
- The hero title, the topic names, Tell me more, After the gesture, the suggested questions, and the games' and quiz's words join it, so they also appear in the Texts check (8.3).
- An empty word cell shows nothing on the phone, gets its row's ⚠, and counts on the bar.

**The core run's reds at ce9123a, and b4's stale tests** (the list is in `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\core_out_ce9123a\REDS.md`). These are items of this round. For each one, give the cause and say whether you fixed the code or the check.
1. **Probably fixed by b268ded** (the 12 recorded lines): test10p [locale], test10q [editor] [set] [offer], test10f [voice]. Rerun each alone to confirm.
2. **To explain or fix:**
   - test10f [list] ×2 (the published layout; green in the main folder at b2b);
   - test10j [xl] premium / playful (the open dock in a tour: text clipped or overlapping);
   - test10l (crashed at load, `:29`);
   - test10m (TimeoutError, `:31` from `:60`);
   - test10t (crashed after 3 passes);
   - test10u [glass] C10 ("Playful (it picks Glass Solid)": stale since b3a, or a real change?);
   - test8n "the quiz promised: scrolled to Test yourself" (Expert now sees the quiz; Expert's opt-in offer stays, call 40 b);
   - test9da (TimeoutError, `:27` from `:150`);
   - test9u [deep] ("no deep part where there is nothing deeper … the quiz …").
3. **Stale since b4** (b4's report; the inputs are now one box per word):
   - test9r: the "label:Its name · EN/PT" key needs an entry in the RENAMED map; also the `[data-tx]` count per Says row, and the `mascot_joke_2|pt` locator;
   - test9k (the jokes' `[data-tx]` count, now one per joke);
   - test9t (`:467` fills `[data-tx="…|pt"]`);
   - test9x (`:76` loops the en / pt inputs);
   - test9ja (`:195`).
   - A check that needs PT moves the bar to PT with `tests/bar.js`, as a person would.
- Rewrite each check to the end state, after this round's change to the words. Never just delete it.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`: the rules of `core/scope.js`, `core/words.js`, and `kWords`;
  - `lab_src/EDITOR_INDEX.md` v2.3.13: 3.3.9, 8.x (Languages & Terms), and the nodes with content words. Update it to **v2.3.14**, with its top note. Name 3.3.9's removal.
- **Then read:**
  - `STATE_MAP.md`, "The cells" and the audiences;
  - `LANG_MOTION_MAP.md`;
  - in `src/`: `core/scope.js`, `core/words.js`, `services/language.js`, `audiences/audiences.js`, `editor/kit.js` (`kWords`, `rowWarn`, `scopeBarAt`), `editor/words-tab.js` (`locRefs`, `wordsEmptyAll`), `card/blocks.js`, and the readers above.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b5\`.
- The Lab server runs on 8642; leave it running.
  - For the "before" captures, serve a `git archive` of HEAD on 8643.
  - Stop every server you start when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 3 (the tiers, and the paragraph on rounds that change shared code) and step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/scope.js`, `core/words.js`, `services/language.js`, `editor/kit.js`.
- **Budget:** this is the widest round yet. Work in the order below. If your budget runs low, stop at a green point and write `p35b5\HANDOFF.md` (what is done, what is not, the exact next step). Then report.
  - A good green point: items 1-3 done, item 4's reds left.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every reader of a content word's `{en, pt}`, and of `D.words.ov`, `ovMap`, `setOv` and `ovState`, with file:line. Split them into content and interface.
2. For each red in item 4: the failing line and what it reads, from a run of the file alone. Batch them, and keep it read-only.

WHAT (acceptance), in this order:
1. **Content words are Language · Audience cells**, declared by kind in one place, read through `pv`, and edited by `kWords` at the bar's options. The interface words stay Language only.
2. **The migration:**
   - Fun and Expert read exactly what they read at HEAD (`test11p`'s base).
   - `D.words.ov` and 3.3.9 are gone, with no alias.
   - The AI-draft mark is on the box.
3. **Every word is in one list:** the bar's count, the Texts check and the row ⚠ read the same list.
4. **The reds:** items 1-3 above, each with its cause.
5. **Docs:**
   - EDITOR_INDEX v2.3.14;
   - STATE_MAP (the word cells, the migration);
   - LANG_MOTION_MAP;
   - PROTOTYPE_STRUCTURE;
   - README (the new test);
   - the merge plan's "P3.5b5 done" under item 33;
   - the plan tracker.

LOOK (captures at the Editor's width on its dark skin, and the phone at 390×844; mosaics in the scratch folder):
- **Before (HEAD on 8643) and after:**
  - the Story paragraph on Expert · EN, Fun · EN and Fun · PT;
  - a guide step's Says on Fun;
  - 3.3.9's place: gone in the after captures.
- An edit on Fun · PT (real keys): the phone on Fun · PT shows it at once, and Expert · PT keeps its text.
- An empty Fun word: its ⚠, the bar's count, and the phone on Fun showing nothing there.
- The Texts check (8.3) with the newly listed words.
- Name every pixel of the phone that differs, and its cause.

TESTS. Feature tier only (README "Levels"). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **New `tests/test11r.js`:**
  - [cells] the content words are four-cell tables read through `pv`; the interface words have two cells (Language only);
  - [edit] on Fun · PT (the bar by real clicks), typing in the Story paragraph's box changes only `pt|fun`. The phone on Fun · PT shows it at once, and Expert · PT is unchanged;
  - [fill] For everyone copies a new text into the other audience's empty cell only;
  - [same] every content word on Expert and on Fun, in EN and PT, equals `test11p_base.json`;
  - [list] the bar's count, the Texts check and the row ⚠ agree on a set of emptied words, one from each newly listed family;
  - [none] no `D.words.ov`, `setOv`, `ovMap` or `ovState` left in `src/`, no reader that iterates a word's keys, and no `o.en` fallback;
  - MUTATE:
    - an edit that writes both audiences;
    - Fun falling back to Expert's cell;
    - a newly listed family left out of the bar's count.
- **Rerun alone:**
  - test11p, test11q, test11n and test11k;
  - test11l, if your cells touch its combinations;
  - test8l (the words' half, per the survey);
  - test10n (the coverage);
  - and every file of item 4.
- **The self-tests:** `tests/runtest8.ps1 -tabs app`, the words tab (the texts walk), and the tabs whose words you moved. Each must be bad=0.
- **Nothing else.** List the test files you expect the next core run to turn red, with the check and why.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. Also check the CPU: if it is above about 40 %, wait.
  - A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE:
- What shows, as tags (b6), including Expert's own quiz offer's opt-in logic beyond its words.
- The guide's tips, Show less and the guidance presets (b7).
- Adding a language or an audience.
- The scope bar's height.
- Topics as a dimension (P4).
- G38 and G39.
- Unity.

Stop when:
- items 1-5 are done;
- test11r and its mutations pass;
- the reruns are green;
- the self-tests are bad=0;
- the captures and the pixel diff are named;
- the docs are updated.

Final report:
- STEP 1's plan (short), and the learning summaries;
- the files changed, by item;
- the content / interface split;
- what 3.3.9's removal took away, and where each part went;
- for each red: the cause, and whether you fixed the code or the check;
- test counts, and the files you expect the core run to turn red;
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


