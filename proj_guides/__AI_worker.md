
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


## `And now: Lab round -- merge P3.5b3b (the audiences become Expert · Fun with their cells migrated; one Editor redraw while the page loads), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.5b is the scope bar.** At the top of the Editor, the author picks the options being edited. Every edit lands only in those options' cells, and the phone shows it at once.
- b1, b2a, b2b and b3a are done: the core, the bar, editing on any option, the ⚠, Undo with options, and design by Style and Mode only.

**This round, b3b, turns the three audiences into two: Expert and Fun** (calls 33 d-e and 38). It also makes the page load with **one Editor redraw** instead of four or five (the developer's answer to the b3a review, P1).

**The model: calls 33, 37 and 38 in `_4.2_Lab_Merge_Plan.md` §5. Read them in full, plus the "P3.5b3a done" text under item 33.**

**The two audiences**
- **Ids and names:**
  - EN: Expert · Fun. PT: Especialista · Diversão. "Divertido" stays Playful's name in Settings.
  - Code ids: `expert` and `fun`.
  - Descriptions:
    - Fun keeps Family's: "Short stories, games and a playful guide" / "Histórias curtas, jogos e um guia brincalhão".
    - Expert keeps today's: "Dates, sources and the details" / "Datas, fontes e os pormenores".
  - Age band: Fun 7-11, Expert 12+.
- **The visitor's default audience is Expert.** Onboarding's Skip means the default, so it opens on Expert.
- **Fun is today's Family, entirely:** its words, mascot (Lively), guidance preset, character and what it hides. A Fun visitor sees exactly what a Family visitor sees at HEAD.
- **Expert takes:**
  - today's Expert words where they are written, and Explorer's words everywhere else;
  - Explorer's values for everything that is not a word: the mascot (The guide's), the guidance preset (First visit), the character, and nothing hidden.
  - Expert's own picks such as Calm, its preset and the hidden quiz (`hidden:{"b:b_quiz":1}`) do not carry over (call 33 d). Name each one you drop in the report.
  - Expert's AI drafting brief (`AUDBRIEF.expert`) stays: it describes how Expert's words are written.
- **Where the words live:**
  - Today Explorer is the base text, and Family and Expert hold overrides (`ovMap` / `setOv`).
  - After the round, Expert is the default and the base. Fun holds its own words.
  - **Acceptance test:** for every field, the text a Fun visitor reads equals Family's text at HEAD, and the text an Expert visitor reads equals Expert's text at HEAD. Check this field by field in both languages, not on samples.
  - Where Fun has no words of its own, it reads what Family read at HEAD: Explorer's text, not Expert's. Write those into Fun's cells, so Fun keeps them when Expert's base changes.
  - Words by audience as cells is b5: keep today's override mechanism, with the two audiences.
- **Cells keyed by audience** (the mascot's style and model, and any other field declared with Audience): reuse `scopeRekey` in `scopeExpandAll`.
  - `audience:expert` takes Explorer's value, and `audience:fun` takes Family's.
  - An older config with the three audiences re-keys on load by the same rule.
  - One rule, in one place. No alias for `family` or `explorer`.
- **Outside the audiences:**
  - The guidance presets keep their own names (Family, First visit, Expert: guidance options, b7).
  - The guidance service's scripted visitors:
    - "Expert", the returning visitor, is a visitor and not the audience, so it stays;
    - "Family on a Solemn wall" becomes "Fun on a Solemn wall", with `aud:"fun"`.
  - The treasure hunt ("Family only") becomes Fun only.
- **On screen:**
  - the bar's Audience tab: Expert · Fun;
  - 1.1's audience table: two columns, Expert (default) and Fun;
  - the visitor's defaults: Audience = Expert;
  - Settings' "Who's exploring?";
  - onboarding;
  - the words grid ("What each audience reads", `audiences.js`);
  - the help texts that name Family or Explorer;
  - CardStrings' audience words (mark them PROPOSED to Unity if they change).

**One Editor redraw while the page loads**
- **The cause** (b3a measured it): five things arrive late and each calls `renderEditor()`. A redraw takes 5-9 s, and the load event lands at 28-45 s. A CPU profile puts `renderEditor` at 24 of the 28 s.
  - the scripts `voicebench/out/voicesets.js`, `out-private/voicesets.js` and `music/tracks.js`, each in its `onload`;
  - `speechSynthesis` `voiceschanged` (`services/voice.js:82`);
  - the `window.claude` promise (`agent/agent.js:21`).
- **The fix:** these late arrivals ask for one redraw that runs once, after the last of them, through one shared helper.
  - b2b's deferred redraw after a Mode change (a `setTimeout`) uses the same helper.
  - Find any other "redraw later" in `src/` and make it use the helper too, or say why not.
- **Measure** with `scratchpad\loadtime.js` (load and LAB in ms), on HEAD's copy and on yours, 3 runs each, on mains power.
  - Expected: load at about 12 s.
  - Also count the `renderEditor` calls from navigation to load.
- The Editor must show what it showed before. A test or tool that waited for one of those redraws must still pass.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - `PROTOTYPE_STRUCTURE.md`, the rules of `core/scope.js` and `core/profile.js`;
  - `lab_src/EDITOR_INDEX.md` v2.3.11, sections 1.1 and 8 (Languages & Terms, the audiences' words). Update it to **v2.3.12**, with its top note.
- **Then read:**
  - `STATE_MAP.md`, "The cells" and the audiences;
  - in `src/`: `core/profile.js` (`PROFILE_AUDIENCES`, the audiences' table at :25-34, `profileResolve`), `core/scope.js` (`scopeRekey`, `scopeExpandAll`), `audiences/audiences.js`, `core/words.js` (the audience words), `editor/app-tab.js` (1.1), `guidance/service.js`, `guidance/scheduler.js`, `guidance/present.js`, `guidance/catalog.js`, `agent/agent.js:21`, `services/voice.js:82`, and the scripts' loaders (find them).

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0, the theme ratchet included.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b3b\`.
- The Lab server runs on 8642; leave it running.
  - For the "before" captures and the HEAD word dump, serve a `git archive` of HEAD on 8643.
  - Stop that server when you finish, and any other you start.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, step 3 (the tiers, and the paragraph on rounds that change shared code) and step 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `core/profile.js`, `core/scope.js`, `core/words.js`, the Editor's redraw (`editor/`).
- **Budget:** work in the order below. If your budget runs low, stop at a green point and write `p35b3b\HANDOFF.md` (what is done, what is not, the exact next step). Then report.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. Every reader of an audience id (`family`, `explorer`, `expert`, `PROFILE_AUDIENCES`, `AUDN`, `AUDICON`, `aud:`), in `src/` and `tests/`, with file:line. Separate "the audience" from other uses of the same word: the guidance presets, the scripted visitor "Expert", the component families in `registry.js`.
2. Every caller of `renderEditor()` that runs on a late arrival (a script's `onload`, an event, a promise), with file:line.

WHAT (acceptance), in this order:
1. **Expert · Fun.** Two audiences everywhere, with the ids, names, descriptions and default above. No `family` or `explorer` audience is left in `src/`, and no alias.
2. **The migration.**
   - Fun reads exactly Family's words and Expert exactly Expert's, field by field in EN and PT.
   - The non-word values follow the rule above.
   - Cells keyed by audience are re-keyed by `scopeRekey`, and an older three-audience config re-keys on load.
3. **One redraw on load,** through one helper, measured before and after.
4. **The tests that name the old audiences** (37 files under `tests/`, `bar.js` and `reachcard.js` among them). Update each to Expert · Fun in this round:
   - Where the check's claim still holds with the new names, rename. Most uses mean "the default" (Explorer → Expert) or "the children's audience" (Family → Fun).
   - Where a claim depended on Explorer differing from Expert, rewrite it for the end state. Never just delete it.
   - Also rewrite test10h [look] and test11b [panels], which b3a left red on purpose (the plain theme reset; Family's sticker). Check the same plain reset in test11c, test11d (`reachcard.js`) and test11e.
5. **Docs:**
   - EDITOR_INDEX v2.3.12;
   - STATE_MAP (the two audiences, the migration);
   - PROTOTYPE_STRUCTURE (the redraw helper);
   - README (the new test);
   - the merge plan's "P3.5b3b done" under item 33;
   - the plan tracker.

LOOK (captures at 390×844 and at the Editor's width; the Editor on its dark skin; mosaics in the scratch folder):
- **The phone, before (HEAD on 8643) and after:**
  - Family at HEAD next to Fun now: the wall, the card at Full, the guide's welcome. Expected: identical.
  - Expert at HEAD next to Expert now, on the card: the words identical; name what differs (the mascot's liveliness, the quiz now shown).
  - Explorer at HEAD next to Expert now, on the story's first paragraph: Expert's words where written.
  - Settings' "Who's exploring?" and onboarding's question, in EN and PT, light.
  - Name every pixel that differs and its cause.
- **The Editor:** the bar's Audience tab; 1.1's audience table and the visitor's defaults; the words grid.

TESTS. Feature tier only (README "Levels"). Use real input where there is a screen. Run each new check with `MUTATE=1`, which must turn it red.
- **New `tests/test11p.js`:**
  - [names] the bar, 1.1, Settings and onboarding show Expert · Fun (EN) and Especialista · Diversão (PT), with their descriptions; the default is Expert.
  - [words] every field's text for Fun equals Family's at HEAD, and for Expert equals Expert's at HEAD, in EN and PT. Compare against a dump recorded on HEAD's copy and stored next to the test (as `test11l_base.json` does).
  - [values] the non-word values: Fun = Family's (Lively, its preset, the quiz hidden as at HEAD); Expert = Explorer's (the quiz shown).
  - [rekey] an older config with `explorer` / `family` / `expert` cells re-keys on load by the rule.
  - [load] from navigation to load, `renderEditor` runs at most twice, and the Editor still shows every tab.
  - [none] no `family` or `explorer` audience in `src/`.
  - MUTATE: Fun falls back to Expert's words; Expert keeps its hidden quiz; each late arrival redraws on its own.
- **Rerun alone:** test11o, test11n, test11m, test11k, test10h, test11b, and test11l.
  - test11l's base must change (two audiences, 48 combinations). Say why, check its [one] claims first, and re-record it on HEAD's copy with HEAD's own data, as b3a did.
- **The tab's self-test:** `tests/runtest8.ps1 -tabs app`, bad=0.
- **Nothing else.** The other renamed test files are not rerun here. The Architect runs the CORE right after this round, on a worktree, alongside b4.
  - List every test file you changed. For each one, say whether you only renamed or also rewrote a check, and why.
- **Check the power state before every timed run:** `(Get-CimInstance Win32_Battery).BatteryStatus`; 2 means mains. Also check the CPU: if it is above about 40 %, wait.
  - A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE:
- Words in boxes (b4) and words by audience as cells (b5).
- What shows as tags (b6).
- The guide's tips, Show less and the guidance presets' names (b7).
- Adding, removing or renaming a dimension's options in the Editor.
- The scope bar's height.
- Topics (P4).
- G38 and G39.
- Unity.

Stop when:
- items 1-5 are done;
- test11p and its mutations pass;
- the reruns are green;
- `-tabs app` is bad=0;
- the load is measured;
- the captures and the pixel diff are named;
- the docs are updated.

Final report:
- STEP 1's plan (short), and the learning summaries;
- the files changed, by item;
- every Expert pick dropped, and every place the old names stayed on purpose (with why);
- the load times before and after (3 runs each), and the `renderEditor` count;
- test counts, and the test files changed (renamed or rewritten);
- the files you expect the core run to turn red, with the check and why;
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


