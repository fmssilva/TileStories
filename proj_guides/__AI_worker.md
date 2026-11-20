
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


## `And now: Lab round -- merge P3.5b2a (the scope bar: five dimensions with their names, one profile with Settings, the Editor view only off the defaults), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited, every edit lands only in those options' cells, and the phone shows the result at once.
- b1 built the core: `core/scope.js`, with `pv` / `scopeSet` and a cell per option; there is no visible change.
- **This round, b2a, builds the bar the developer sees, plus the names the visitor reads.** Editing off the defaults comes in b2b.

**The model: calls 33, 34 and 35 in `_4.2_Lab_Merge_Plan.md` §5. Read them in full; they replace the survey's All-and-base model.**
- **No "All" and no base profile.** Each dimension's tab shows only its options, and every option is equal.
- **The five dimensions and their names:**

  | Dimension (EN / PT) | Options | What the phone asks |
  |---|---|---|
  | **Style** / Estilo | Premium · Playful | — |
  | **Mode** | Light · Dark | "Light or dark" / "Claro ou escuro" ("Appearance / Aspeto" retires) |
  | **Language** / Idioma | the wall's languages | — |
  | **Audience** | today still Explorer · Family · Expert (b3 makes them Expert · Fun) | "Who's exploring?" / "Quem explora?" |
  | **Visit length** / Duração da visita | Quick · Classic · Deep | "How long do you have?" / "Quanto tempo tem?" ("Time" retires) |

  - **Text size** and **Reduce motion** / Reduzir movimento are preview only, set apart on the bar. They are not dimensions.
  - The follow-the-phone value is **"Phone" / "Telemóvel"** everywhere.
  - The sheet is **"Settings" / "Definições"**.
  - The guide's old "Classic" panel reads **"Captions bar"** (b1 renamed its value to `captions`).
- **Call 35: an edit reaches only the cell of the bar's options.** There is no multi-pick and no linked cells.
- **D1 (call 32): one profile.** A real pick in the phone's Settings moves the bar to that option. A follow pick (Phone for Mode or Language, or the audience's own style or visit length) moves the bar to the option it resolves to. An Editor row 0 › Editor tools › "A pick in the phone's Settings" offers **Moves the bar** (default) / Only previews.
- **Call 33 (e): each dimension's default option for the visitor** is a row in 1.1 Profiles. The defaults are what the phone starts on: today's default audience, Explorer (b3 makes it Expert), Classic, Premium, the phone's mode, and the phone's language else the wall's. A default stores nothing special.
- **D7 (call 33 i): one round of view only.** While any dimension's tab is off its visitor default, the Editor is view only:
  - rows show their cell for the bar's options but take no edit;
  - one line under the bar names why, e.g. "View only: Mode is on Dark", with "Back to the defaults".
  - On the defaults, the Editor edits as it does after b1.
- **What the phone shows for each audience does not change this round.** An audience's own style and visit length picks keep working as today. They move in b3.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round; b1 is at 07d2331.
- **Read the two maps in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`, including `core/scope.js`'s rules;
  - `lab_src/EDITOR_INDEX.md` v2.3.8. This round adds rows and renames: update the index to **v2.3.9**, and write its top note.
- **Then read:**
  - `lab_src/tools/p35b_map.md` §6.1 "b2a". Its file list and risks hold, but its All parts are replaced by the model above.
  - `STATE_MAP.md` "The cells".
  - `src/core/scope.js`, `src/core/profile.js`, `src/editor/kit.js` (`profileBar`, about :117-133), `src/editor/shell.js`, `src/phone/settings.js`, `src/phone/preview-bar.js`, `src/editor/app-tab.js` (1.1).
  - `tests/bar.js`. The 19 bar tests already use it, so the new bar changes that one file.
- **The World prototype's onboarding and Settings, for the words and the order:** the captures in `design_review/scope_bar_1/` (W_settings_light_1, W_onboarding_light_1) and the page `design_review/scope_bar_1.html`.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b2a\`.
- The Lab server runs on 8642; leave it running. For the before copy (a `git archive` of HEAD), use port 8643, and stop that server when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The memories that the brief's rules come from:
  - every word on the phone in EN and PT;
  - names, not ids, in Editor messages;
  - no per-field override buttons.

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/profile.js`, `core/theme.js`, the Editor's kit and shell, and the self-test walks.
- **Budget:** work in the order below. If your budget runs low, stop at a green point, write `p35b2a\HANDOFF.md` (what is done, what is not, the exact next step), and report.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every word the visitor reads that names a dimension or its options: Settings, onboarding, Who's exploring, the dock's panel picker, Tell me more, the bar. Give file:line and the EN and PT text.
2. Every test that clicks Settings' Theme, Appearance, Time or Audience rows, or reads their words.

WHAT (acceptance), in this order:

1. **The bar, `scopeBar` in `editor/kit.js` (it replaces `profileBar`):**
   - Five tabs (Style, Mode, Language, Audience, Visit length), each listing only its options, with the visitor default marked.
   - Text size and Reduce motion set apart, labelled as preview only.
   - Words from the word table, in EN and PT. Look on the Editor's own tokens.
   - The theme knob's code name `look` becomes `style` with every reader, including the `.ts-look-*` classes. No alias.
   - The `data-pf` keys follow the new names.
   - `tests/bar.js` maps the new bar. The 19 bar tests stay green through it.
2. **One profile (D1):**
   - The bar and the phone read one store (`P.profile`).
   - A Settings pick moves the bar, per the row "A pick in the phone's Settings" (0 › Editor tools, new, default Moves the bar).
   - A follow pick moves the bar to the option it resolves to, and the bar shows that it follows (e.g. "Light · Phone").
   - Settings and the bar never disagree.
3. **The visitor defaults (call 33 e):** five rows in 1.1 Profiles, one per dimension, each picking the option the phone starts on (Mode and Language also offer Phone). The bar marks them.
4. **View only off the defaults (D7):**
   - A capture listener in `editor/shell.js` blocks edits while any tab is off its default.
   - The line under the bar names the dimensions that are off, by their names, with "Back to the defaults".
   - Undo and Redo stay usable. Navigation, foldouts, search and the outline still work.
5. **The visitor-facing renames:**
   - Settings' rows read Style, "Light or dark", Language, "Who's exploring?" and "How long do you have?", in W's order.
   - The follow value reads "Phone".
   - The sheet's title reads "Settings".
   - Reduce motion's label follows the table.
   - The dock's panel option reads "Captions bar".
   - Onboarding asks only what it asks today, with the new words.
   - EN and PT for every word.
   - The word keys follow (`settings_style`, `length_*` from b1). No old key stays.
6. **Docs:**
   - EDITOR_INDEX v2.3.9 (the bar, the 1.1 default rows, the 0 › Editor tools row, the renames);
   - THEME_MAP §3-4;
   - `LANG_MOTION_MAP.md`;
   - STATE_MAP (the one profile, the defaults);
   - PROTOTYPE_STRUCTURE;
   - README (the new test);
   - the merge plan's "P3.5b2a done" under item 33;
   - the plan tracker.

LOOK (captures at 390×844 for the phone and at the Editor's width for the bar; write the mosaics into the scratch folder):
- **The bar:** on the defaults; on Playful · Dark (view only, with its line); with Language on Phone; dark-skin Editor too.
- **Settings:** Premium and Playful, light and dark, in EN and PT.
- **The dock's panel picker**, showing "Captions bar".
- **Onboarding's audience question** in EN and PT.
- **A pixel diff of the phone against HEAD on 8643:**
  - the wall, the card at Full, the tour's dock and a block page, each in Premium and Playful × light and dark;
  - the three audiences on the card.
  - Only the renamed words may differ. Name every pixel that differs and its cause.

TESTS (real input where there is a screen; each new check run with `MUTATE=1`, which must turn it red):
- **New `tests/test11m.js`** (hand test 9 and call 21, by real clicks and taps):
  - [bar] the five tabs list only their options, with the defaults marked, and no "All";
  - [follow] the phone follows each tab (Style, Mode, Language, Audience, Visit length);
  - [settings] a Settings pick moves the bar, and with "Only previews" it does not;
  - [phone] a follow pick shows on the bar as followed;
  - [view] off a default, a click on a row changes nothing, and the line names the dimension; "Back to the defaults" returns, and an edit then lands;
  - [words] Settings' and the bar's words in EN and PT; no "Appearance", "Aspeto", "Time", "System" for Mode or Language, or "Classic" panel.
  - MUTATE: the bar not moving on a Settings pick, and an edit landing while off a default.
- Rewrite `test10j` ([bar], [same], [forget], [xl]) on one profile without All, plus `test10k` [mark], `test10h` [mode] and `test10s`, as the survey's §4 lists.
- **[names]:** no `look|`, `"Appearance"`, `appearance_`, `time_`, or `profileBar` left in `src/`. The theme knob is `style`.

TEST PLAN:
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. If it is on battery, stop the timing checks and say so.
- **This round touches `core/`, so it closes on CORE.** No FULL.
- **Known reds** (not yours unless you touch them):
  - test9i (4), test9l (3), test9p (1), test9q (2);
  - test8h (s5states words, 12 against 11);
  - test9x [promise];
  - test9m (crashes at section 9), test9w ([today] poll, [pause] scroll), test9h ([room]);
  - test10z [chrome] (1), test11e [dock] (1), test8j Spotlight (1).
- **The round closes on:**
  1. the self-test over every walk, with `bad=0`. The walk runs on the defaults.
  2. `node run_tests.js --core`. It now includes test11k and test11l; test11l's base stays b1's.
  3. test11m, the 19 bar tests, and every other test file you edited that is not in the core set, rerun alone.
- A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE:
- Editing off the defaults: the ⚠ on empty cells, the "Filling an empty field" row, ↺ (b2b).
- The audiences becoming Expert · Fun and their picks moving (b3).
- Words in boxes (b4) and words by audience (b5).
- What shows as tags (b6).
- The guide's tips and Show less (b7).
- Topics and W's onboarding questions for style and visit length (P4).
- G38 and G39 (call 31): only if this round touches the theme's look. It should not.
- Unity.

Stop when:
- items 1-6 are done;
- the tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the pixel diff shows only the renamed words;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- the bar's and Settings' words, EN and PT, as built;
- the files changed, by item;
- test counts and the pinned values that changed (old and new);
- the pixel-diff results and the mosaics' paths;
- anything open, including any place where calls 33-35 are hard to fit;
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


