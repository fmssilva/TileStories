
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


## `And now: Lab round -- merge P3.4a2 (the guide's parts on the registry, Azu during the tour), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where this round sits** (call 27, the developer, 2026-11-19):
- P3.4a (Lab v18, commit `333c855`) built call 25's G13-G24 and put the guide's panels on tokens. The guide's parts are still the guide's own markup.
- **P3.4a2 (this round)** finishes the guide.
- Then **P3.4b1, b2 and b3** (call 26):
  - b1: the Lab's chrome and the mascot's art in regions, and a strict ratchet;
  - b2: the phone's literals in `guidance/*` and three card files;
  - b3: the literals no round owns.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src` (HEAD = the commit that briefs this round, Lab v18).
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` (v2.3.5).
    - This round's nodes: **1.2 Design system** (the components the guide's parts move onto), **7.1 The mascot** (Azu's place during the tour), **7.2 The tour**, **7.3 Games on the tour**, **7.5 Ask the mascot** (Ask about the view), and **4.6** (the card's sections, for SICON).
    - Find each node in the index; do not guess.
- **Also read:**
  - P3.4a's report (its "Left open" list is this round's scope; recorded under call 25 in `_4.2_Lab_Merge_Plan.md` §5, and its call 27 bullet);
  - `COMPONENT_MAP.md` §2-§5 (the registry, its components and their options, the reach test);
  - `THEME_MAP.md` (the tokens, the composed-clearance note);
  - `DESIGN_REVIEW.md`, `README.md`, `STATE_MAP.md`;
  - the design system: `proj_guides/_4.1.7_App_Design_System.md` §2-§3 and `_4.1.9b_Playful_Look_Spec.md`.
- **Your plan names, for each part,** the registry component it becomes (or why none fits), its folder and its index node. If something does not fit the index, write the proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 7: W's design wins for components;
- call 9: the metrics;
- call 15: the P3 theme gate;
- call 17: the component gate;
- call 22: the P3.2 approvals;
- calls 24 and 25: the global styles;
- **call 27: this round, and Azu's place during the tour.**

A value approved in calls 9, 15, 17, 22, 24 or 25 changes only with the developer's yes. **No new global token or role without a reason in the report**; add any as `proposed:true` in the ThemeAsset additions, with its Unity path, and list it under "For the next Global Styles review".

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground:
- the guide on every card;
- the registry (`components/*`);
- the self-test walks, including the guide walk.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. for each guide part below, the registry component it matches, the options it would need, and every test that pins its markup or class;
2. the dock's px geometry (widths, heights, offsets, clearances) with the nearest token or metric for each;
3. the SICON glyphs in `card/sections.js` against `uiIcon()`'s set: the ones already there, and the ones to add.

WHAT (acceptance):

1. **Azu during the tour (test9s; call 27):**
   - **A, the default:** Azu moves to the told line only when the scroll lands or the told line changes. It does not glide while the words scroll.
     - P3.4a's trace (`scratchpad/p34a/p06.js`) shows the cause: `azuPlace` runs every frame from `guide/focus.js`'s loop, on a 0.6 s top transition.
   - **B, the option:** when no free room is beside the told words, Azu parks by the ✦ in the foot band.
   - One Editor row on 7.1 (the mascot), with A as its default. Its name and words follow the house style ("Where Azu waits while the words scroll", or better). Its demo shows both.
   - Unity: name the path (where the MascotService places Azu, and the scroll-landed event it listens to).
   - Done when test9s passes three runs in a row on its own, in both A and B.
2. **The guide's parts on the registry** (call 7; P3.4a left them as the guide's own markup on tokens):
   - the dock (its bar, its open panel, its buttons and icon buttons, its progress);
   - the beat's bubble and its chips;
   - the toasts;
   - the tour end;
   - the game layer;
   - the ✦ menu (a list of rows);
   - Ask about the view, including its **suggestion chips** (`data-cchip`). These have no chip style today, and have had none since before P3.4a: they become the chip component.
   - Each part is drawn by `compHtml()` with the component's options. The guide keeps only its own behaviour.
   - Where a part needs an option the component lacks, add the option to the component (with its Editor row on 1.2) rather than a guide-only class.
   - **The look must not change**, apart from the fixes named here: "today's look, tidied", proved by captures before and after.
3. **The dock's geometry on tokens:**
   - widths, heights and offsets onto the space and size tokens;
   - the four composed clearances (28, 34, 64, 18) either stay composed or become one metric. Recommend which in the report; do not invent an approved value.
4. **The open dock at Text XL:** the eyebrow ("Azu · Stop 1 of 10") is clipped, and since P3.4a it sits under the Aa button.
   - Fix it so the eyebrow wraps or truncates with its full words reachable, and never sits under a control, at every text size.
   - test10j's [xl] check gets a real text-box requirement again. P3.4a dropped it because the "10" glyph became lines.
5. **SICON on `uiIcon()`:** `card/sections.js`'s 32 section glyphs join `uiIcon()`'s set (one line set, one home). The section icons look the same.
6. **The reach test's guide half** (`COMPONENT_MAP.md` §4):
   - every guide part in WHAT 2 is reached by the reach test;
   - an option on its component changes it on the phone.
7. **Notes for the next Global Styles review** (do not build): any option this round added to a component, any value that looks wrong on its new component, and the dock metric (WHAT 3).

LOOK:
- Capture these in the four looks (Premium light and dark, Playful light and dark), each beside its capture at `333c855`:
  - the dock at rest and open, in its four looks (Ink, Paper, Player, Prompter);
  - the open dock at Text M and XL;
  - a beat with its bubble and chips;
  - a toast;
  - the tour end;
  - the game layer;
  - the ✦ menu (open it: the ✦ hides while the hero's Start shows, so scroll past the hero first; P3.4a's `gshots.js` has the scene);
  - Ask about the view with its suggestion chips;
  - a tour step on a tall block on a 712 px phone, in A and in B (Azu's place);
  - the section icons.
- Judge each as a designer:
  - Does the guide read as one system with the card?
  - Is any change bigger than "today's look, tidied", apart from the named fixes?

TESTS (real input, each with `MUTATE=1`, which must turn the check red), in a new test file (or two, if one would run over 4 minutes):
- **[azu-place]:**
  - A: while the tour scrolls, Azu's box does not move between samples, and moves once after the scroll lands;
  - B: with no free room beside the words, Azu sits by the ✦;
  - in both, nothing is over the told words.
  - MUTATE brings back the per-frame placement.
- **[guide-parts]:** each part in WHAT 2 is a registry component (its root carries the component's class), and one option changes it on the phone. MUTATE draws one with the old markup.
- **[cchips]:** Ask about the view's suggestions are chips: a ≥ 44 px target, the chip's ground and words, a real tap that asks. MUTATE strips the class.
- **[dock-xl]:** at Text XL the open dock's eyebrow overlaps no control, and its words are reachable. MUTATE puts it back under Aa.
- **[sicon]:** `card/sections.js` holds no inline glyph set, and each section icon is a `uiIcon()` icon. MUTATE adds one inline.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words, 12 against 11).
  - This round touches the guide, so if one of these changes, say whether the red is still the old one.
  - test9s is yours (WHAT 1).
- **Shared ground** (the guide on every card, the registry), so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. test9s (three runs in a row) and every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- COMPONENT_MAP: §4's guide half, §5 (P3.4a2 done);
- THEME_MAP: the dock's tokens, and any new option;
- PROTOTYPE_STRUCTURE: the moved parts and the new 7.1 row;
- STATE_MAP: the new `D` field for Azu's place;
- LANG_MOTION_MAP: Azu's move on landing (a travel, under Reduced);
- DESIGN_REVIEW: the items this closes;
- README: the new test files;
- the plan tracker.

OUT OF SCOPE:
- P3.4b1-b3 (call 26): `guidance/*`'s literals, `core/base.css`, `core/assets.js`, `card/page-open.js`, `card/effects.js`, the mascot's CSS and art, `phone/sheet.css`, the ratchet's rules, the regions.
- The one floating bar and the action bar (P4).
- The scope bar and "What a theme changes" (P3.5b).
- The quiz answers' markup, the block fonts as role classes, the audio's "1x" disc (P6).
- Unity.

Stop when:
- the tests and their mutations pass;
- test9s is green three times in a row;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the ratchet is lowered (or unchanged);
- the captures are judged;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area, with each guide part and the component it became;
- test counts;
- the ratchet's four counts before and after, and the Unity lint's items;
- capture paths with verdicts, and the click counts for the new 7.1 row;
- the tests whose pinned values changed, with old and new values;
- any proposed index change;
- anything open;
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


