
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


## `And now: Lab round -- merge P3.5b6 (what shows, as tags: each block, story row, guide step and place says the visit lengths and audiences it is for), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited. Every edit lands only in those options' cells, and the phone shows it at once. b1 to b5 are done:
- the core, the bar, and editing on any option;
- the ⚠ and Undo with options;
- design by Style and Mode only;
- the audiences Expert · Fun;
- each word as one box in the bar's language (b4);
- the content's words by Language · Audience, one word list (b5).

**This round, b6, makes "what shows" a set of tags on the content** (call 34). How it looks and how it is said are cells, one value per option. What shows is not: the author writes the full version once and restricts it.
- **Today**, "what shows" lives in four places:
  - `D.app.audiences[a].hidden[ref]`: the blocks hidden for an audience, edited in 3.3.7 Card › "Shown to each audience";
  - a guide step's `len` ("notquick" / "deep"), edited in the step's "Visit length" row;
  - a step's Keep / Skip (call 21);
  - `D.app.times[t].shortTour` / `deepDive`, two flags per visit length (App › times; read by `stepFits` and Tell me more's `tmLover`).
- **After b6**, each block, story row (paragraph), guide step and place carries **one tag set**:
  - **its visit length:** From Quick (every visit) / From Classic / Deep only;
  - **its audiences:** Expert, Fun (both by default).
  - **No tag means every visit length and every audience.** A new block, row, step or place is for everyone by default.
  - **Topics** join the same tag set in P4. Leave room for them in the shape, but build nothing for them.
- **One reader** answers "is this item shown for these options?" for every kind, the way `pv` reads a cell.
  - `stepFits`, the card's hidden blocks, the story's rows, Tell me more's deep parts and the places all go through it.
  - **No reader looks at a visit length's flags.** `shortTour` and `deepDive` go: Quick is "items from Quick", and Deep adds the Deep-only items and Tell me more's deep parts.
- **Visit length stays a bar dimension:** for the preview, and for the pace's numbers (places, pointers, tips per tour), which are cells.

**It also does two more things:**
- the first-sentence option of call 42 (b);
- the stale tests b5 named, plus test9ja's toast.

**The model:**
- In `_4.2_Lab_Merge_Plan.md` §5, read calls 21, 33, 34, 35, 37, 40, 41 and 42 in full, plus the "P3.5b4 done" and "P3.5b5 done" texts under item 33.
- Then the survey `lab_src/tools/p35b_map.md`: §6.1 "b6", for the files and the risks, and §6.2 for the developer's answers.
- **Call 34 replaces the survey where they differ.** "Shown by Audience" is not a set of cells; it is tags.

**The migration** (one rule, in `scopeExpandAll` or beside it, as b3a and b5 did; no alias):
- `D.app.audiences[a].hidden[ref]` becomes the block's audiences tag. A block hidden for Fun is tagged Expert only.
- A step's `len` becomes its visit-length tag: "notquick" is From Classic, "deep" is Deep only.
- **Keep / Skip** becomes the same tags: a skipped step is shown to no visit length. That leaves **one way to hide a step**.
  - Read call 21 and say in the report what Skip became.
- `D.app.times[*].shortTour` / `deepDive` go, along with App › times' two rows "A short tour" and "Deep dive". Name where their help text went.
- The Story block's "Story length" (`tree.js` TODO) becomes its rows' visit-length tags.
- **The phone must not change.** For each of the 6 combinations (Expert / Fun × Quick / Classic / Deep), the phone shows exactly what it shows at HEAD:
  - the card's blocks and story rows;
  - the guide's steps, in order;
  - Tell me more's deep parts;
  - the places.
  - Pin it **first**: a `tests/test11s_base.json` taken at HEAD, before any change, the way b3b's `test11p_base.json` pinned the words.

**The Editor:** fast, with no per-field clicks (see the memory rule: modes, code declarations, passive signals).
- **One widget** for the tags, in `editor/kit.js` (for example `kTags`), used by every kind: block, story row, step and place. It shows two chip groups:
  - Visit length: From Quick · From Classic · Deep only;
  - Audiences: Expert · Fun.
  - It sits in the item's own foldout, where the step's "Visit length" row is today.
- **Passive signals:**
  - **A tag chip** on an item's row header, only when the item is restricted (for example "Classic+" or "Fun only"). An item for everyone shows nothing.
  - **Dimmed in the Editor's lists, with a short reason** ("Not on Quick · Fun"), when an item is not shown at the bar's Visit length · Audience. The phone already follows the bar.
- 3.3.7's "Shown to each audience" table goes; its job is now the tags on each block.
- **Name every Editor node you add or remove** in EDITOR_INDEX **v2.3.15**, with its top note.

**Call 42 (b): a first sentence over the made tour's limit**
- Today `atCapText` (`guide/autotour.js`) cuts a first sentence longer than `D.guide.atCap` (40 words) at the cap and adds "…". Expert's Story r2 is one sentence of 41 words, so its made step stops one word short.
- **Add an Editor option** beside the made tour's word limit, "A first sentence over the limit": **Kept whole** (the default) / Cut with "…".
- With Kept whole, a first sentence over the limit is said in full. Its step in the Guide script shows a passive ⚠, "runs long: N words over the limit".
- test9u [deep] was rewritten in b5 to expect the cut. Bring it to the new end state.

**The stale tests, and test9ja** (items of this round). For each one, give the cause and say whether you fixed the code or the check:
- test8r, test9c, test9v, test9w and test9p still read or write step and quiz words as `.text.en` / `.pt` / `q.q.en`, which are cells since b5. Read through `wordFor` / `pv`; write through the bar (`tests/bar.js`) or `scopeWordSet`.
- test10y [places] still expects 3.3.9 in the node list.
- test10o may need vm stubs: `wordFor` now calls `scopeWordCell` and `audienceNow`.
- **test9ja, "+ Add guidance… says so":**
  - the Breather toast is read after its own 8-second timer has removed it. Red 3 times alone after b5, green at b5's parent.
  - The file went from 147 s to 185-291 s.
  - Find the cause, measured, not guessed: which step got slower, and why.
- **The core run at e7ff2c5** is running on a worktree while you work. The Architect will send you its other reds by message. Take them as items of this round, with the same rules.
- Rewrite each check to the end state. Never just delete it.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`: the rules of `core/scope.js`, `audiences/audiences.js` and the kit;
  - `lab_src/EDITOR_INDEX.md` v2.3.14: 3.3.7, 3.3.8, App › times and the made tour's settings.
- **Then read:**
  - `STATE_MAP.md`, "The cells" and the audiences;
  - in `src/`: `audiences/audiences.js` (`stepFits`, the card's hidden blocks, "Shown to each audience", the step's Visit length row), `core/profile.js` (`D.app.times`), `editor/app-tab.js:95-105`, `guide/tour.js` (Keep / Skip, `startTour.before`), `guide/tell-more.js` (`tmLover`), `guide/saved-place.js`, `guide/tour-end.js`, `guide/autotour.js` (`atCapText`), `editor/tree.js`, `editor/marker-tab.js`, `editor/kit.js`.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b6\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - **8643 is taken by the core run's worktree.** For the "before" captures, serve a `git archive` of HEAD on **8644**.
  - Stop every server you start when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 3 (the tiers, and the paragraph on rounds that change shared code) and step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/scope.js`, `core/profile.js`, `audiences/audiences.js`, `editor/kit.js`.
- **Budget:** work in the order below. If your budget runs low, stop at a green point and write `p35b6\HANDOFF.md` (what is done, what is not, the exact next step). Then report.
  - A good green point: items 1-3 done, items 4-5 left.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every reader and writer of `hidden`, `len`, Keep / Skip, `shortTour`, `deepDive`, `stepFits`, `tmLover` and the Story length, with file:line.
2. For each stale test: the failing line and what it reads, from a run of the file alone. Keep it read-only.

WHAT (acceptance), in this order:
1. **The base first:** `tests/test11s_base.json`, the phone's shown items for the 6 combinations at HEAD.
2. **The tags:** one tag set on blocks, story rows, steps and places, with one reader. The migration is done; `hidden`, `len`, Keep / Skip, `shortTour` and `deepDive` are gone with no alias; the phone equals the base.
3. **The Editor:** `kTags` on every kind, the passive chip and the dimmed rows; 3.3.7's table and App › times' two rows gone.
4. **Call 42 (b):** the first-sentence option and its ⚠.
5. **The stale tests and test9ja**, plus whatever the core run sends.
6. **Docs:**
   - EDITOR_INDEX v2.3.15;
   - STATE_MAP (the tags, the migration);
   - PROTOTYPE_STRUCTURE;
   - README (the new test);
   - the merge plan's "P3.5b6 done" under item 33;
   - the plan tracker.

LOOK (captures at the Editor's width on its dark skin, and the phone at 390×844; mosaics in the scratch folder):
- **Before (HEAD on 8644) and after:**
  - 3.3.7 on a block hidden for Fun;
  - a step marked Not on Quick and a Deep-only step in 3.3.8;
  - App › times.
- **After only:**
  - the tag widget on a block, a story row, a step and a place;
  - the passive chip;
  - the dimmed rows with the bar on Fun · Quick;
  - the phone on Fun · Quick and Expert · Deep.
- **Call 42 (b):** Expert's r2 step, Kept whole (its ⚠) and Cut with "…".
- Name every pixel of the phone that differs, and its cause.

TESTS. Feature tier only (README "Levels"). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **New `tests/test11s.js`:**
  - [same] for each of the 6 combinations, the phone's shown items equal `test11s_base.json`;
  - [tags] blocks, story rows, steps and places carry one tag shape; a new block is for everyone; one reader answers for every kind;
  - [edit] by real clicks, tagging a block Expert only hides it on the Fun phone at once and keeps it on Expert; tagging a step Deep only removes it from Classic's tour; one Undo puts each back;
  - [signals] the chip shows on a restricted item only; with the bar on Fun · Quick, the hidden items are dimmed with their reason;
  - [long] Kept whole says Expert's r2 in full, with its ⚠; Cut with "…" cuts it;
  - [none] no `hidden[`, `.len ===`, `shortTour`, `deepDive` or Keep / Skip store left in `src/`;
  - MUTATE:
    - a reader that ignores the audiences tag;
    - Deep-only items shown on Classic;
    - Kept whole that still cuts.
- **Rerun alone:**
  - test11r, test11p, test11k and test11l;
  - test8l (the steps' half), test8n, test9u;
  - every file of item 5.
- **The self-tests:** `tests/runtest8.ps1 -tabs app`, the places tab, and the tabs whose rows you moved. Each must be bad=0.
- **Nothing else.** List the test files you expect the next core run to turn red, with the check and why.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. Also check the CPU: if it is above about 40 %, wait. The core run on the worktree uses the CPU too.
  - A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE:
- Topics, their Editor and the phone's Interests (P4).
- The guide's tips, Show less, the guidance presets and their per-profile columns (b7).
- The mascot's introduction's review mark (b7, call 42 c).
- Adding a language or an audience.
- The scope bar's height.
- G38 and G39.
- Unity.

Stop when:
- items 1-6 are done;
- test11s and its mutations pass;
- the reruns are green;
- the self-tests are bad=0;
- the captures and the pixel diff are named;
- the docs are updated.

Final report:
- STEP 1's plan (short), and the learning summaries;
- the files changed, by item;
- the tag shape and its one reader;
- what each old store became (hidden, len, Keep / Skip, shortTour, deepDive, the Story length), and where each removed Editor row went;
- for each stale test and core red: the cause, and whether you fixed the code or the check;
- test9ja's cause, measured;
- test counts, and the files you expect the next core run to turn red;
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


