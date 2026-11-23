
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


## `And now: Lab round -- merge P6.3 (the Stories, Visit and Navigation blocks, designed anew; the Editor edits in place), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P6.2 redesigned the About blocks (commit e33f848).
- P6.2v gave the wall's categories and condition one table each, in Marker Config › 2.1 and 2.4 › Condition (commit 2625bf8).
- The developer reviewed both (`design_review/blocks_3.html`, `design_review/vocabularies_2.html`) and made calls 73 and 75. Read both calls in the merge plan.

**The developer's direction for P6 (call 70 d, kept by call 73 a; read it twice):** the blocks were never designed. P6 is not a repair pass. Design every block anew, from its parts up:
- **The layers:** components → elements → parts → blocks (call 68).
- **The look:** modern, minimalist, "wow" and immersive, in Premium and in Playful, light and dark.
- **Content:** for one place only, the Ribeira Palace.
- **The demo card** keeps showing every block, element and part, each with its ▶.
- **No separate design-study round** (call 73 a): design and build in this round. The best direction is the default; the other good directions stay as Editor options.
- **The design gate:** `design-work-needs-math-and-eye-and-review-gates`. Do arithmetic checks *and* a designer's look. A builder who designs and builds in one pass tends to play safe and only tidy what exists. Do not: for each block, first write the bold version, then build it.

### A · The family: Stories, Visit, Navigation (P6_PLAN's P6.3 rows)
The blocks: **Timeline**, **Dialogue**, **Today Map**, **Related**, **Practical Info**, **Sources**, **Contents**.

For each block:
1. **Look first.** Capture today's block in the four looks (PT at text L). Then write 3 lines on what a modern, immersive version would do: editorial type, generous space, the picture used boldly, motion that means something, depth. Ground it in the shared tokens, not in the block's own values.
2. **Build it from the shared parts.** If a part the design needs does not exist, add it to App › 1.2 › Components, or as an element, with its "Used by N". Never draw it inside the block (the [reuse] check).
3. **Keep any other strong direction as an option** on 4.3 › its kind, with its ▶.

What each block must solve (P6_PLAN):
- **Timeline:**
  - its strip snaps to the inset and its dots follow (M1);
  - the Ribeira events in PT;
  - dates in the type token's lining figures.
- **Dialogue:**
  - the "You" bubble no longer fills the demo card;
  - its 3 hand-drawn parts go to 0 on the [reuse] ratchet;
  - its `color-mix` tint gets a named Unity path.
- **Today Map:** place words in place of raw coordinates ("38.7075, -9.1364" never shows to a visitor).
- **Related:**
  - the strip snaps (M1);
  - it uses the places' names in the visitor's language, already read from the wall by P6.2v;
  - each place shows its category symbol from 2.1.
- **Practical Info:**
  - its values line up;
  - a label row (M7);
  - See more / See less leave a trace (M2).
- **Sources:**
  - a chosen state (M2);
  - credits that read as an editorial footnote, not a raw list.
- **Contents:** the card's sections, as a calm way to jump.
- **Embedded blocks** (blocks inside blocks, P6.1): an embedded block's words are filled in place, on 3.3.7, in the POI's Card.

### B · The vocabularies' loose ends (call 75 a, b)
1. **The badge's colour comes from the table.**
   - Each 2.4 › Condition step holds a **colour role**: a calm scale from green to deep red, from the theme's tokens, never a literal.
   - The marker's badge disc and Status's badge take that colour, so the state reads at a glance.
   - It is still one definition: the [lists] check stays at 0.
   - Check contrast: the symbol is 4.5:1 or more on its disc in the four looks.
2. **Status reads the place's own condition** from Places › the POI, not words kept in the block. One more copy goes.
3. **The Header's category line reads 2.1,** with its symbol (call 73 kept it "until the vocabularies round").
4. **Lost gets its own line:** a faint, broken ring, so Ruin and Lost no longer look alike. The outline levels and the line styles stay one choice per step (P6.2v's decision 1); add the fifth style.

### C · The Editor: edit in place (call 75 d, "very important, for everything")
**The rule,** now in EDITOR_INDEX §0.1, "Edit in place, next to the thing":
- A list of things is drawn as its **accordion directly**, never as a summary table with the accordion after it.
- Each collapsed row is the table's line: its symbol, its name, its key values and its count of users. Opening it edits that thing right there.
- Every option, word (Aa) and demo sits inside the element it configures, next to it. Nothing about one element is split into a second place.

What to change:
1. **2.1 Categories and 2.4 › Condition:** remove the summary tables. The collapsed rows carry what the table showed: the symbol or badge, the name (EN · PT), the colour or the line sample, and the count of places.
2. **The audit's findings:** the Architect's read-only audit checked about 80 nodes against the code. Besides 2.1 and 2.4, it found 7 violations and 6 borderline cases. The paths are Editor paths; the files are under `lab_src/src/`. Confirm each one against the code before you change it.
   - **8.1 Languages** (`editor/words-tab.js:68-70, 92-104`): a table of the languages, then loose rows per language ("DE · its locale", "DE · ready for visitors"). Fix: one accordion per language. Its line shows the code, name, role and readiness; opened, it holds the locale, the Earlier / Later moves and Delete. (M)
   - **1.1 Profiles › Audience and Visit length** (`editor/app-tab.js` `appAudienceTable`, `appTimeTable`): matrices with one column per item. Fix: one accordion per audience and per visit length, each with its fields inside. (M)
   - **1.3 Screens › Settings and You › Settings** (`app-tab.js` `APP_SET_ROWS`, `appSettingsRows`): a separate on/off list for options of elements configured elsewhere. Fix: move each switch into the element it offers. Voice, speed, captions, music and mascot each get a "Visitor may change it" row beside them (Guide 7.1). Sound, help and language move to their own homes. Settings keeps a read-only "Settings shows" view that links back. (M)
   - **1.1 Visitor's defaults vs 1.2 Theme and mode** (`app-tab.js` `appDefaultRows`): the theme's Style and Mode are edited in 1.1, and 1.2 only links to them. Fix: Style and Mode go into 1.2 › Theme and mode. 1.1 keeps the language, audience and visit-length defaults. Change the index (D23, node 1.1). (S)
   - **3.3.7 Card › The blocks and Pages** (`editor/marker-tab.js:4-48`): one block is split across two foldouts. Its placement is in The blocks; its content is in Pages, picked with a "Page of" select. Fix: each block is one accordion holding its placement and its content, and a block with a page opens its content inside it. This is where A's "embedded block's words filled in place" lands. (L)
   - **3.3.10 Lenses** (`audiences/lenses.js` ~52-56): a Yes/No matrix of every block, story row and guide step against the topics. Fix: add a "Topics" row inside each block, story row and guide step, beside Shown. 3.3.10 keeps the turn-on and "Shown from", with the tagged count linking back. Change the index (node 3.3.10). (M)
   - **4.2 Sections vs 4.3 Blocks** (`editor/card-tab.js` ~44-47, ~73-78): a block's section is set as chips on each section, and the block's own accordion cannot change it. Fix: a "Section" row inside each block accordion in 4.3. The sections then show their blocks as links. (S)
   - **Borderline cases, settled by the Architect:**
     - **Tables whose selected row opens a slot below** (Places' block and story tables, 8.2 Terms at `words-tab.js:72-81`, the 4.7 topics table): convert them to the same accordion, so the Editor has one pattern (`prefer-uniform-patterns-across-domains`).
     - **1.2 › Fonts' two read-only tables** (the Aa matrix and the faces list) repeat what the Display face rows set. Fold what they add into those rows, and drop the repeats.
     - **1.2 › Additions for the ThemeAsset** is a developer ledger, not a copy. It stays, marked read-only.
     - **1.3 Main AR screen's finding switches** (`editor/app-main.js:7-17`) vs Marker Config › 2.6: give each finding part one home, with its switch inside it. Change the index if it prescribes the split.
     - **2.4's locked Unity sections** (g:1 Marker, g:3 Badge, g:4 Outline): when they are ported, they merge into the Categories and Condition rows, never beside them. Note this on the node; no work now.
     - **7.5 Ask the mascot's three sub-foldouts** are one node's parts. They stay.
   - **If the budget is short:** do 2.1, 2.4, 3.3.7, 4.2/4.3 and 1.1/1.2 first. Leave the rest in the HANDOFF, named.
3. **Add a build check.** It fails if an Editor node draws the same rows twice, as a table and as accordions. Add it to the Editor's existing checks or to `tools/`, with 0 allowed.

### D · Ride-alongs (small, from P6.2)
- The Header's thumbnail on 4.3 is blank.
- The guide's ✦ crosses the hero title as it enters.

**Out of this round:** Place In AR's 1 hand-drawn part (P6.5), Poll, Feedback and Collect (P6.4).

**The model:**
- `_4.2_Lab_Merge_Plan.md`: §3, the P6 row; §5, calls 16, 17, 64-75;
- `scratchpad\p60\P6_PLAN.md` (the P6.3 rows, M1, M2, M7);
- `design_review/blocks_3.html` and `design_review/vocabularies_2.html`.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The two maps, read before you plan:** `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` v2.14.0. Read their rules, §0.1 (the new rule), their top notes and the nodes this round touches: 2.1, 2.4, 3.3.7, 4.3, 1.2 Components.

**Setup:**
- `python build.py` must show every check at 0. The ratchets only go down.
- **No git writes**, including no `git stash`. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p63\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644.
  - **8643 belongs to the Architect's core run** (a worktree under `C:\Users\franc\wtc_*`). Never touch it, its processes or its folder.
  - Stop every server you start when you finish.
  - Never stop a process you did not start: name each one by its pid before stopping it.
- **Before every timed run:** check the power (`(Get-CimInstance Win32_Battery).BatteryStatus`, 2 = mains), the CPU (wait if it is above about 40 %) and the free memory (wait if it is under about 2 GB). The core run shares this PC, so waits are normal.
- **Captures:** take them once the entrance motion has settled (call 73 c).
- Keep `proj_guides/__curr_plan_tracker.md` current, step by step.
- **The core tier runs alongside this round.** Its reds may reach you as items by message. Fix the reds that fall on this round's ground. Note the others in the report.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md`, steps 3 and 5.
- `.clinerules/00-process.md`, Shared Core Rules: no shims, no aliases, the lowest owner.
- The Lab README, "Levels".

WORKER MODEL: Opus, effort High.
- **Shared ground:** `card/`, `blocks/`, `components/`, `core/`, `world/`, `editor/`, `screen/`, `tests/`, `tools/`, `build.py`.
- **Budget:** one long round. If it runs low, stop at a green point and write `p63\HANDOFF.md`. Order of work: B first (small), then C, then A, then D.

SUBAGENTS: read-only only (Sonnet).

WHAT (acceptance):
1. **The seven blocks are designed anew** and built from the shared parts. Each has before and after captures in Premium and Playful, light and dark, PT at text L. Each keeps its alternatives as options with their ▶.
2. **Dialogue's hand-drawn parts are at 0.** Every ratchet is the same or lower.
3. **B is done:**
   - the badge's colour comes from 2.4;
   - Status reads the place;
   - the Header reads 2.1;
   - Lost has its own line.
4. **C is done:**
   - no summary tables;
   - the audit's items are fixed;
   - the new check is at 0.
5. **D is done.**
6. **The Editor:**
   - every new row is on its index node, with no code-name labels;
   - the self-test reaches the new rows.
7. **Docs:**
   - EDITOR_INDEX v2.15.0, with its top note;
   - PROTOTYPE_STRUCTURE;
   - README (the tests);
   - the merge plan's "P6.3 done";
   - the tracker.

LOOK (the phone in Premium and Playful, light and dark, PT at text L; the Editor on its dark skin, forced; mosaics in the scratch folder):
- each block before (8644) and after;
- the marks sheet (the 5 steps with their coloured badges and lines, light and dark);
- Status with its coloured badge;
- the Header with its category symbol;
- 2.1 and 2.4 › Condition in the Editor, before and after;
- each Editor node the audit changed, before and after.

TESTS. Feature tier only: the round's own test file and its MUTATE, the self-tests of the Detail Card and Marker Config tabs, test12f (the vocabularies) and test12d. Use real input where there is a screen. One timed run at a time, and none still running when you hand back. Send ONE final report.
- **The new file** has one section per block (its design's measurable promises) and these sections:
  - [badge] the badge's colour from 2.4, edited by its control, reaches the marker and Status;
  - [status] Status follows the place's condition;
  - [inplace] no node draws its rows twice, and the check fails on a copy.

OUT OF SCOPE:
- P6.4-P6.6's blocks.
- The core and FULL tiers (the Architect runs core).
- Unity.

Stop when:
- items 1-7 are done, or a HANDOFF names what is left;
- the new checks and their mutations pass;
- both self-tests are bad=0.

Final report:
- the design of each block in 2 lines;
- the files changed;
- the captures' paths;
- the test counts;
- the decisions, each with its options and your recommendation;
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


