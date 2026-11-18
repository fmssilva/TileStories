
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


## `And now: Lab round -- merge P3.3b2 (the card's states, cues and panels), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.3b's second round.** P3.3b1 (commit after `d57f549`, Lab v16) built the approved global styles (call 24, G1-G12) into the theme
and the registry, and moved the blocks onto them. This round moves **the rest of the card** onto the same tokens and parts:
- the card's states and cues;
- the term popup and the term page;
- Settings;
- See it as, Who's exploring and the Family ornament;
- Explore;
- the look assets: Fonts and UI icons (1.2's TODO line);
- the reach test's card half.

After this round only the guide (P3.4) and W's screens (P4) still carry literals.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` (v2.3.3).
    - This round's nodes are **1.2 Design system** (the look assets, the components), **4.6** (the card's states and cues, the
      controls), **4.1 Card**, and the nodes that own Settings, See it as, Who's exploring and Explore. Find each in the index; do not
      guess.
    - Read §0.1 too: the outline and its TODO lines. "Fonts and UI icons, the look assets" is this round's TODO (`editor/tree.js:46`).
      When it is built, its TODO line goes.
- **Also read:**
  - `COMPONENT_MAP.md`: §4 (the reach test), §5's P3.3b1 row (done) and P3.3b2 row (this round, exact), §6 decisions 1 and 7;
  - `THEME_MAP.md` (the call 24 tokens and roles, the ThemeAsset additions), `DESIGN_REVIEW.md` (I10), `README.md`, `STATE_MAP.md`;
  - the design system: `proj_guides/_4.1.7_App_Design_System.md` §2-§3 and `_4.1.9b_Playful_Look_Spec.md`;
  - Fonts: `proj_guides/_2.0_Labels_And_Fonts_Design.md` (one library for the UI and the marker labels; Unity's FontKeyLibrary);
  - W's look assets: `proj_guides/_4.1.2_Prototype/lab_src/js/32_design.js` (its "Spacing and shape" kit page: icons, the icon line;
    `DS_FONT`, `DS_DISPLAY`, `DS_ROUNDED`). W is frozen: read it, never edit it.
- **The audit:** `_4.2_TileStories_Lab/design_review/p33b_audit.md`, Part A's tables for this round's files (states, hints, terms,
  Settings, audiences, lenses, screen). **Its line numbers predate P3.3a and P3.3b1**: re-derive every line before you edit it, and
  skip a value that is already gone.
- **Your plan names, for each new or moved piece,** its folder and its index node. If something does not fit the index, write the
  proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 7: W's design wins for components;
- call 9: the metrics;
- call 15: the P3 theme gate;
- call 17: the component gate (F3, F18, F19, F20, F27);
- call 22: the P3.2 approvals;
- **call 24: the merge improves the global styles; G1-G12 approved and built in P3.3b1.** Use its tokens and roles: the control
  edge, the tint steps (7 / 14 / 30), the three shadow recipes with the halo ring and text halo, the type roles (Label caps, Stat,
  Ornament), the 4 pt grid and `--ts-card-gutter`, `--ts-on-scrim-3`, the Panel's Inside a card (Flat).

A value approved in calls 9, 15, 17, 22 or 24 changes only with the developer's yes. **No new global token or role without a
reason in the report**; if this round's parts need one, add it as `proposed:true` in the ThemeAsset additions, with its Unity path,
and list it under "For the next Global Styles review".

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases. A token that only renames another is an alias: change the
  readers.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground: every card the visitor sees, the card's states, `core/theme.js`, the registry, the
self-test walks.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. re-derive Part A's tables for this round's files against today's code;
2. list every test that pins a literal or a class this round changes (states, hints, terms, Settings, audiences, lenses, Explore);
3. list where the UI icons and the font families are written today (`UI_ICONS`, `uiIcon`, inline `<svg>`, `font-family`), outside
   the registry.

WHAT (acceptance):

1. **The card's states onto the registry** (`card/states.*`):
   - the loading skeleton, tiles and spinner onto the states component;
   - the offline banner and the done toast onto the message (toast, banner);
   - the done button onto the button's done state;
   - the mascot bubble onto the bubble;
   - the AR looks (scan, lost) are kept and redrawn on the tokens.

2. **The card's cues onto the tokens** (`card/hints.*`):
   - the hint tip onto the message;
   - the bar's ring, the term glow, the Before / After sweep and the strip's slide on the tokens, using the halo ring, the tint
     steps and the motion tokens (pulse, the curves);
   - each loop obeys Calm and Reduced.

3. **The term popup and the term page** (`card/terms.js`):
   - their CSS moves out of `editor/texts.css` into the card's CSS, so the ratchet sees it;
   - they are drawn by registry parts where one fits (the popup is a sheet or a dialog: say which, and why);
   - their literals go (the audit lists 1 colour and 3 sizes).

4. **Settings** (`.vset`, `phone/settings.js`) on the registry and the tokens. A rule shared with Contents stays where it is (P3.3a
   owns Contents); say which rules are shared.

5. **See it as, Who's exploring and the Family ornament** (`audiences/*`):
   - the Family ornament on `--ts-accent` and `--ts-bg` (G12's carry-over);
   - **See it as's bar (`.lensbar`) gets the 13 floor at Text S** (P3.3b1 measured 10.8 and 12.6). Then remove `.lensbar` from
     `tests/test11a.js` [floor]'s exclusions.
   - The Editor's Audiences coverage cells (Marker > Audiences) stay out: they are Editor chrome.

6. **Explore** (`screen/*`) on the registry and the tokens.

7. **Fonts and UI icons, the look assets (1.2).**
   - **Fonts:** one library for the UI and the marker labels (`_2.0`, FontKeyLibrary).
     - 1.2 shows each face with its role (display, body, Playful's rounded face), an Aa sample in the four looks, and its Unity
       font key.
     - A face that varies by theme is a closed choice of the theme, edited with the scope bar like the other theme values.
     - The marker labels' use is a reference row to 2.4, never a second switch.
   - **UI icons:** the one line set (`UI_ICONS` in `components/registry.js`, the 24 grid, `--ts-icon-stroke`), shown in 1.2 as a grid
     with each icon's name. Show the icon line's option where it already exists, and Playful's doodles where they exist (say where they
     live, or that there are none yet).
     - Every icon in this round's files comes from `uiIcon()`. List any inline `<svg>` icon left outside this round's files.
     - Unity: `CardIcons.VectorGlyph` and sprites (name it in the ThemeAsset additions).
   - The TODO line in `editor/tree.js` goes.
   - Count the clicks to Fonts and to UI icons from a fresh tab.

8. **The reach test's card half** (COMPONENT_MAP §4).
   - For each card part in §4's table, cover:
     - P3.3a's chrome;
     - P3.3b1's blocks, the Media frame, the viewer and the player;
     - this round's states, cues and panels.
   - It switches each profile option by the profile bar with real clicks: look, mode, text size, audience and motion.
   - It checks that each computed value equals the resolved token, and changes when its token changes. A **fixed** value must not
     change.
   - A static scan fails a rule for a listed part that holds a literal.
   - A part missing from the list fails the test.
   - Update §4's table where a row is now wrong. Add rows for the parts this round and P3.3b1 brought: Media frame, viewer, player,
     states, cues, term popup, Settings, See it as, Who's exploring, Explore.
   - Say how long it takes. If it takes over 3 minutes, split it, and say which half joins the core set.

9. **The ratchet.** Lower the counts with `--lower` by this round's share; they never go up. Report the four counts before and after,
   and the Unity lint's items.

10. **Carry-overs:**
    - `card/card-base.css` and `card/hero.css` still carry literals in Lab-only skin rules: `.ptool`, `.chip`, `.bcard`, the test tile.
      Mark them `LAB ONLY {…}` (P3.3b1's region) if they are Lab-only, or tokenise them if the visitor sees them. Say which.
    - The Premium dark bubble tail hairline stays for P3.4 (the dock).
    - The card-only parts (`components/card.js`) keep their homes at 4.1, 4.2 and 4.6. If a state or cue changes one of them, change it
      in the component, not in the card.
    - Under 13 at Text S, **not this round**: the guide's hero start button and the Guide block's small text are P3.4's. Leave them in
      test11a's exclusions.

11. **For the next Global Styles review (do not build).** Write each of these with a recommendation in the report:
    - any new token or role this round needed;
    - any state or cue whose approved value looks wrong on the new tokens.

    P3.3b1's three notes are already recorded:
    - the page chip's double mark;
    - the clipped fourth chip;
    - one "fade to the card" role.

    Do not build them.

LOOK:
- Capture each state, cue and panel in the four looks (Premium light and dark, Playful light and dark):
  - the loading states (skeleton, tiles, spinner);
  - the offline banner and the done toast;
  - the done button;
  - the mascot bubble;
  - the AR scan and lost looks;
  - a hint tip, the bar's ring, a term glow;
  - the term popup and the term page;
  - Settings;
  - See it as, at Text S and Text L;
  - Who's exploring with the Family ornament;
  - Explore;
  - 1.2's Fonts and UI icons rows.

  Put each beside its capture at the P3.3b1 commit, so the change shows.
- Judge each as a designer:
  - Does every state, cue and panel read as one system with the chrome and the blocks (call 7)?
  - Do the cues show without colour alone?
  - Is any change bigger than "today's look, tidied"?
- Switch Text size, Density, Control edges and Shadows, and capture one state and one panel in each.

TESTS (real input, each with `MUTATE=1`, which must turn the check red), in a new test file (or two, if the reach test's card half
is its own file):
- **[states]:** each loading state, message, done button and bubble is drawn by its registry part in all four looks. MUTATE gives one
  its own literal back.
- **[cues]:** each cue uses its tokens. Under Reduced, each loop stops or becomes a fade. MUTATE puts a literal duration back on one.
- **[terms]:** the term popup's and page's CSS is outside `editor/`, and the ratchet counts it. A real tap on a term opens the popup on
  the tokens. MUTATE moves one rule back.
- **[panels]:** Settings, See it as, Who's exploring and Explore read their tokens. `.lensbar` is at least 13 at Text S. MUTATE writes
  12 px.
- **[assets]:** 1.2's Fonts and UI icons rows exist, each reached by real clicks. Each icon in the grid is drawn by `uiIcon()`. Each
  face's sample uses its theme font token. MUTATE removes one icon from `UI_ICONS`.
- **[reach-card]:** the reach test's card half, as in WHAT 8. MUTATE breaks one part's link to its token.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.** The Architect runs FULL after this round, on a worktree.
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words). This round
  touches `card/states.*`, so if test8h's s5states words change, say whether the red is still the old one.
- **Shared ground** (every card, the theme), so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- THEME_MAP: this round's literals done; any proposed token;
- COMPONENT_MAP: §4 the reach test's table complete for the card; §5 P3.3b2 done, P3.4's list exact;
- PROTOTYPE_STRUCTURE: the new rows (Fonts, UI icons, the term CSS's new home);
- DESIGN_REVIEW: I10 and the items this closes;
- STATE_MAP: if a new `D.theme`, `D.app` or `D.card` field appears;
- README: the new test files, the core set if the reach test's card half joins it;
- the plan tracker.

OUT OF SCOPE:
- the dock and the guide's panels, the guide's hero start button, the Guide block's small text (P3.4);
- the one floating bar and the action bar (P4);
- the scope bar (P3.5b);
- "What a theme changes" (V9, P3.5b);
- P3.3b1's review notes (the page chip's marks, the fourth chip, the fade role);
- the quiz answers' markup, the block fonts as role classes, the audio's "1x" disc (P6);
- Unity.

Stop when:
- the tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the ratchet is lowered;
- the captures are judged;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- test counts, and the reach test's time;
- the ratchet's four counts before and after, and the Unity lint's items;
- capture paths with verdicts, and the click counts;
- the tests whose pinned values changed, with old and new values;
- any proposed index change;
- anything open, including any part you could not move, and why;
- the notes for the next Global Styles review;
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


