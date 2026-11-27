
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


## `And now: Lab round -- P10.5 sections, the hunt and the album by looking (calls 118, 132, 133), proj_guides\_4.5.1_Route_Flexibility_And_Roadmap.md`
GATE: Lab.

**Where we are:**
- **P10.4 is done** (d332403, its lines rendered in bad4527; review item 131). The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **The developer made call 132. Read it:** Azu stays home at the welcome; Just look around leaves the wall free; a late joiner has under half the minutes left; this round.
- **The FULL tier ran after P10.4** (item 133: 141 files, 27 red in the run, 25 still red when rerun alone). Its reds are part A of this round.
- **This round is `_4.5.1` §6's P10.5 row.** Read first:
  - `_4.5` C5 (the sections and their arithmetic), G1 (the hunt), G7 (the album by looking), §5.1's "The game" row, §5.3's Editor table, Q6 and Q11;
  - call 118 (b) (two kinds of stamp) and (e) (sections as zones, cut automatically, refined by the author);
  - how the Lab's album, Find it on the wall, Ask about the view's hunt (`hunt.found`) and Places › Zones (3.2, planned) work today (EDITOR_INDEX 1.3, 3.2, 6.0, 6.2).

**The PC:** one heavy process at a time.
- Use the `...\scratchpad\HEAVY_RUNNING` lock.
- Free memory over ~3 GB and the CPU under ~40 %.
- Check for stray processes. Run reruns as ONE background script.
- No self-test, and NOT the FULL or core tier: the Architect runs those.

### A. The FULL tier's reds (first)
Each file below stayed red when the Architect reran it alone (logs in `...\scratchpad\tri104\<file>.log`). For each one:
- decide **stale check** (the Lab changed on purpose in P10.1-P10.4: update the check to the new design, and say which call made the change) or **real bug** (fix the code);
- never loosen a check just to pass it; never delete one without naming the call that retired it;
- report each file in one line: stale or real, what changed, green alone after.

Flaky (green alone, leave): test11u, test9g.

- **test10a** (1):
  - [opening] back plays the closing: the page shrinks into the preview, the card where the visitor left it (the preview 90 px down, as before) {"cl":[{"d...
- **test10e** (2) -- the P10.2 Lab shell: the phone frame size:
  - [size] phone_p: 390 x 844, its frame scaled to fit (never resized), portrait {"d":"phone_p","w":390,"h":844,"land":false,"tab":false,"k":1.01026,"r":[...
  - [size] phone_p: 390 x 844, its frame scaled to fit (never resized), portrait {"d":"phone_p","w":390,"h":844,"land":false,"tab":false,"k":1.01026,"r":[...
- **test10r** (1) -- likely real: `world/route-way.js` calls reduceMotion() itself; ask the service:
  - [asked] no module decides by itself what "reduced" means: no reduceMotion() call outside the service ["world\\route-way.js: 1"]
- **test10v** (1):
  - [sizes] measured: buttons S 40 / M 48 / L 56; icon buttons 36 / 44 / 52 in a 48 target (D1-D3); the switch 52 x 32, its knob 24 (D4-D6); the slider's...
- **test11a** (1):
  - [edge] ...in Clear the edge is 3:1 or more against its ground on the rendered pixel, in the four looks; Quiet (a real click) puts the hairline back {"...
- **test11f** (1):
  - [dock-xl] at Text XL the open dock's eyebrow, in its four Looks, overlaps no control and is not cut (its words whole) {"xlBad":["paper {\"text\":\"Azu...
- **test11j** (1):
  - [publish] publish.py --stage on a clean copy runs the three checks and stages the page {"code":1,"out":"(allowed 0)\nok unity lint: 83 CSS files, 174...
- **test11s** (2) -- likely real: a `world/` file uses a retired store or term (see the log's list):
  - [tags] blocks, story rows, steps and places carry one tag shape ({len, aud}, known values, no old store); the shipped steps as tags (g5, g8 From Class...
  - [none] no hidden[, step len, shortTour, deepDive or Keep / Skip store left in src/ (the migration rule in core/scope.js apart) ["world\\route-plan.js:...
- **test11v** (4):
  - [build] tools/effects_check.js passes on the tree (every look declares Calm, Reduced, a still and a cost; the wall within its budget) ""
  - [build] a look without Calm (Rise) fails the check, named ""
  - [build] a wall over its budget fails the check (the declared budget 25 lowered to 2: every use on the wall, the places included, over it) ""
  - [library] Looks by kind lists every kind (17), each with its looks counted and, when it lives elsewhere, its home ["Card motions · Entrance · 8 looks...
- **test11w** (3):
  - [life] the wall's uses play: the birds, the guest and the curtain, and the night facade revealed ["ow3","tw1","tw2","rp3","rp4"]
  - [tap] a real click on Story opens the card at its opening stop (half), the card that exists, and On tap closes ["main","half","half","square",false]
  - [regress] the six Wall Life templates are on the wall (each at least once: P9.1 added the palace Ships at the quay, a second agent, call 111) ["agent"...
- **test11x** (1):
  - [camera] from the side (20°) a lifted On-tap part (Floating panels, 10 cm) moves apart from its place and the needle joins them; a flat one stays with...
- **test11z** (2) -- older than P10 (red on HEAD before P10.4): Then's box as wide as the wipe:
  - [compare] inline, Two pictures: a real drag moves the wipe (0.5 in the middle) and stops it at 0.02 and 0.98; Then's box as wide as the wipe, its pict...
  - [compare] inline, The tiles on the wall: a real drag moves the wipe (0.5 in the middle) and stops it at 0.02 and 0.98; Then's box as wide as the wipe,...
- **test12a** (1):
  - [rise] the showcase place (The lost building rises) plays its clip: the model's drawn pixels grow over the rise; a use that picks Stands shows it at o...
- **test12b** (2) -- [records] older than P10 (P9.2-P9.3's data, item 120):
  - [records] every use names a record by media:<id> and it resolves (64 uses: the cards, the story, the hero, the gallery, the terms, the samples, the wa...
  - [ready] Library › 5.1's Ready for visitors line counts what a pack holds that is not approved (the stand-in model In review); a real click on its Appr...
- **test12j** (1):
  - [matrix] each ▶ of each kind's 4.3 rows (a real click on its label) reaches its part: the ring found and in view on the phone (Premium light EN M, Pla...
- **test12u** (3) -- likely stale: P10.1-P10.3 made Deep's pace and You, in order / You, open play:
  - [record] the automatic "A tour of the wall" first: from the places, Azu leading, at Quick and Classic, its name in every language {"id":"wall_tour","f...
  - [record] who leads: Azu plays; You, in order and You, open are declared, later [{"key":"azu","name":"Azu","plays":true},{"key":"ordered","name":"You,...
  - [plan] Deep has no pace yet (the full planner, P10.2) {"len":"deep","pace":{"stop":180,"walk":25},"stops":[{"place":"p1","card":"k1","budget":180,"tri...
- **test8n** (2) -- likely stale or real from the P10.2 Lab shell (the bar under the phone): the phone measures 853 / 730, not 844:
  - The page: no title above the phone; the phone is 390 x 844 and its frame fits the window (900 - 48 >= 844: at its size) ["none",11,853,390,844]
  - ...a shorter window: the same 844 px phone, its frame scaled to 760 - 48 [844,730]
- **test8q** (1):
  - [peek] Azu rises in a box whose bottom is the block's top edge (it clips), the 3D model's live canvas inside it (its still hidden) null
- **test8u** (1):
  - Scenes: 8 in the console, the guide's 7 (round 7: its controls' scenes), the guidance's 55 (rounds g1 and g2: 5 each; g3: 2; g4: 2; g5: 3; g6: 4; g7:...
- **test9ea** (2) -- the Guide tab's rows (132 now; "Where the tour..." added) and its FOCUS:
  - ...it holds every former 6 · Guide row: 128 before, 132 now, the same rows (and the 12 foldouts) {"missing":[],"extra":["Where the tour plays|D.guide....
  - ...opening a section shows its part on the phone (FOCUS): Guide panel, Azu (Mascot), The start [["s7dock","",""],["s7mascot",".gblock|found|923",""],[...
- **test9u** (1) -- crashed alone (a timeout in `skip`, line 150); in FULL it failed [pace]:
  - [pace] three Tell me more in a row (real taps): the pace is deep, the next step offers it first ("More coming") and its deep part comes by itself afte...
- **test9v** (0) -- crashed alone and in FULL: waits for `#ph .te-po` (line 165):
- **test9x** (1):
  - [name] ...and nowhere in the Editor does "Azu" remain: the Guide tab's text, help, labels and placeholders, every foldout open (the name is Lumi now)...
- **test9y** (8) -- the P10.2 Lab shell (the full-height left column): the Editor's pinned headers and its links:
  - [links] A real click on Ask about the view's reference row "Edit in Guide › The mascot speaks up" (The mascot comments) opens its path (4 · The mascot...
  - [links] ...Captions' Highlight link (round 19, a real click): 1 · The mascot › Speech on screen open, its header just under its section's, its start n...
  - [sticky] Scrolled by the wheel inside 2 · The tour › Guide panel: the section's header pinned at the top (0 px) and the panel's just under it, its top...
  - [sticky] ...a row scrolled to (Talk button) lands under the pinned headers, not under them (its top 70 px, the headers' bottom 76 px), and is the one...
  - [sticky] A real tap on the pinned Guide panel header scrolls back to its start (its top just under the section's header, 34 px) and leaves it open [tr...
  - [sticky] ...a third level (Ways in › Guide button) does not pin: it scrolls away under Ways in, which is pinned at 34 px ["static",true,-16.25]
  - and 2 more (the log)
- **test9z** (1):
  - [chip] the card's quiz chip 8 px or more from its eyebrow's words (the quiz's eyebrow), a 44 px hit area or more, and clear of the mascot {"gap":65.2,...

### B. Build
1. **Sections (C5, Q11 a): one zone concept used by all.**
   - `D.wall.zones` with kinds: **section** (a band of the wall with its standing spot and name) and **find** (a detail with no card: a shape or a point);
   - "Cut into N sections" on The wall cuts the wall automatically (default from the arithmetic in C5, ~8 for the real 22.5 m wall; for the Lab's wall pick what reads well, say 4-5), each named from its places; the author can rename, move an edge and set its standing spot;
   - the sections feed: **the strip's chapters** (WallStripView groups its beads by section), **the album's sets** (a set = a section's places and finds, automatic) and **the standing spots** (a section's spot, shown in the Editor; Unity: `WallSection`);
   - Places › Zones (3.2) minimal: the list as its accordion (each row a zone; opened: kind, shape, standing spot for a section, the "find" tag, its Reader line), in place.
2. **The hunt (G1): find it on the wall.**
   - `D.wall.games[]` of kind `hunt`; automatic: the zones tagged "find" (plus places, if chosen) become the hunt;
   - the content: **8-10 finds on the Lab's wall** (details with no card: a ship, a bell, a bird, a window...), Fun 6 for Quick;
   - each find shows as **a crop of the wall** (from the wall's picture, the hero's crop code) or **a riddle** ("something that rings"), Fun voiced; Expert's form: "find the detail that dates this church" with its explanation;
   - found by: aim the ring and hold it in the middle 1.2 s (Find it's rule and timings), or tap it; hints climb the insistence ladder (Remind, Come closer with a direction, Knock, I'll show you: Azu walks to it); a wrong answer costs nothing; it pauses for Ask and a Solemn scene; RM: no ring pulse; text L: the crop is bigger;
   - never a crop of a repeated pattern tile; a find accepts any matching zone;
   - **Play** on the welcome opens the hunt (Fun); Expert's Play may say "soon" until the quiz rally (P10.7); the hunt is also in the ✦ menu and Explore;
   - the rest view's still form (the crop as a list to tick by tapping the photo).
3. **The album by looking (G7, call 118 b).**
   - two kinds of stamp: a place stamp when its stop or card is done (as today), and **a detail stamp only when its find is found on the wall**;
   - `P.found` gains `zone:<id>`; the album's sets are the sections (automatic), each set's items its places and finds;
   - a set completed unlocks "Hear the set's story" (a line in place; a short warm line for each Lab section);
   - Expert sees "Places seen 9 of 14" in You, no stickers.
4. **Experiences › 6.0 and 6.2 minimal.**
   - 6.0 Shared rules: the hunt's defaults (found by: hold 1.2 s / tap; the hint ladder's pace; the reward), each a code declaration with its value shown passively;
   - 6.2 Games: a list node, the automatic hunt first ("Automatic · from the finds · N finds"); opened: its finds in order (open by default), each find in place (crop or riddle, its words EN / PT, Fun / Expert), its reward, Shown, Try.
5. **The two P10.4 marks:**
   - while the doors show, Azu stands over the palace's name label: move him (he stays home, call 132 a) or move the label by the wall labels' spot rule;
   - the three smaller doors (Play, Watch the wall, Just look around) read as loose text: make them read as buttons, in the four looks and text L.
6. **New guide lines** (the hunt's start, each find's riddle and its found line, the hints, the set's story, the end): EN and PT, Fun and Expert, warm, never "Now + name". Register them; the Architect renders them.

### Tests (each alone; the feature's tests)
1. **Node tests** for the cut into sections, the sets from the sections, the hunt from the finds and the detail stamp (only by looking), with MUTATE.
2. **A console scene `wt_hunt`,** through the real controls:
   - Play on the welcome opens the hunt; a crop, then a riddle;
   - hold the ring 1.2 s on a find: found, its detail stamp; a tap also finds;
   - a hint climbs the ladder to I'll show you;
   - a set completed: its story offered;
   - the strip's chapters by section.
3. **A feature file**, with MUTATE. test13d, test13c, test13b, test13a, test12z, test12y and test12v stay green alone; run the new file twice. Every file of part A green alone.
4. **The print `p105\cap\hunt.png`:**
   - the sections on the wall and in the strip;
   - the hunt (a crop, a riddle, a hint, found), Premium / Playful × light / dark, plus text L;
   - the album with a detail stamp and a set completed;
   - 6.2 opened;
   - the two P10.4 marks fixed, before and after.

**Out of this round:** quests (G8), put it back (G4), the quiz rally, the sound walk, set rewards beyond the story, the FULL and core tiers (the Architect's), Unity, paid media.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p105\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round. Order: A, 5, 1, 2, 3, 4, 6, then the tests.

WHAT (acceptance):
1. **Every part A file** is green alone, each named stale (with its call) or real (fixed).
2. **The wall is cut into sections**, and they feed the strip, the album's sets and the standing spots.
3. **The hunt plays** from Play: crops and riddles, the ring's hold, the ladder; detail stamps only by looking.
4. **6.0 and 6.2** show the hunt; the two P10.4 marks are fixed.
5. **The tests are green alone, the print is made,** and the merge plan has "P10.5 done" and the tracker.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- EDITOR_INDEX changes;
- the decisions;
- the questions (each one says what the feature does first);
- the new lines;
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


