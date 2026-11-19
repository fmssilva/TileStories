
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


## `And now: Lab round -- merge P3.4b2 (the phone's literals onto tokens, G31 and G36, the focus ring), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.4b is three rounds** (call 26). **P3.4b1 is done** (`d567131`):
- the Lab's chrome is in `LAB ONLY {}` regions and the mascot's art in `DATA {}`;
- the dead code is gone;
- the ratchet is strict (24 / 10 / 71 / 37, plus 27 regions); the Unity lint is at 269.

**This round, P3.4b2, is visible.** The developer looks at it before it closes, so the captures and their mosaics are part of the work, not an extra.

**P3.4b3 (next, not this round):** `mascot/*.css`, `phone/sheet.css`, the literal kinds at 0, `publish.py` running the checks.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src` (HEAD = the commit that briefs this round, after P3.4b1's `d567131`, Lab v19).
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md`.
    - This round adds **one row** (the focus ring, item 4) and **removes one** (the guide's own dark-panels row, item 6).
    - Name both nodes in your report. The Architect writes the index's version note; you do not edit `EDITOR_INDEX.md`.
- **Also read:**
  - `THEME_MAP.md` §1.2 (the regions, the ratchet), §1.5, §2 and §4;
  - `COMPONENT_MAP.md` §4 and §5 (P3.4b2's row is your list);
  - `README.md`'s Levels;
  - `tools/p34b_map.md` (the survey: its §2 verdicts for the phone's lines, §7's surprises);
  - `tools/p34b_literals.py`: run it on today's files first and work from its lines. The survey's lines are older.
- **The design calls**, from `_4.2_Lab_Merge_Plan.md` §5:
  - call 15: the theme gate;
  - call 25: G13-G24, including G18's pattern, a per-use pick on a component's option;
  - call 26: this split, and `--ts-duration-long` at 1.1 s;
  - call 28: G25-G36, **read G31 and G36 in full**.
  - The approval page `design_review/global_styles_3.html` has G31's and G36's captures.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.
- Scratch folder for captures, mosaics and notes: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p34b2\`.
- The Lab server runs on 8642; leave it running. For the before copy (`git archive d567131`), use port 8643, and stop that server when you finish.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.

WORKER MODEL: Opus + effort High.
- Shared ground: `core/base.css`, `core/theme.js` (the tokens), the components (`components/*`), the self-test walks.
- **Budget:** the work below is large. Do it in the order given. If your budget runs low, stop at a green point, write `p34b2\HANDOFF.md` (what is done, what is not, the exact next step), and report. Do not leave a red tree.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. the phone's literals on today's lines, each with the token it maps to and whether the value changes;
2. every test that pins a value this round changes (a duration, a shadow, a colour, `D.guide.darkPanels`, the beat card's rule);
3. where the dock's Looks set their own px sizes.

WHAT (acceptance), in this order:

1. **`--ts-duration-long`, 1.1 s** (call 26): a new duration token in `core/theme.js`, with its row in 1.2's Motion (Unity: a MotionService constant). The glint, the mascot's walk and the demo finger read it. No visible change.
2. **The phone's motion literals onto the motion tokens:**
   - `guidance/present.css` (27 durations, 12 curves) and `guidance/present.js` (10 durations, 11 curves);
   - `guidance/editor.js:391`'s demo swipe (2);
   - `card/page-open.js`: its 2 curves, and `PO_MS` 460 and `PO_BACK_MS` 380 onto `motionMs()`;
   - `present.js`'s `1700:1000`.
   - The seek ring's 2.4 s goes onto the pulse.
   - **The rule:** a value maps to its token, and the token wins over the old value. **Every value that changes** goes in one table in your report: file, line, what moves, old value, new value, token.
   - JS animations the lint cannot see (`page-open.js`'s `clipPath` and `translate`, `present.js`'s `boxShadow`): each gets a `unity:` comment tag naming its Unity path (a mask sprite, a scale, a sprite tint).
3. **The phone's other literals:**
   - present.css's 6 sizes under 13 px onto the type roles;
   - `card/effects.js` (3 colours, 1 size);
   - `core/assets.js` (the Today Map pin's 5 colours).
4. **The phone's focus ring** (the developer, today):
   - The outline around a phone button under keyboard or switch control becomes a token.
   - **An Editor row on 1.2**, "Focus ring", with two values:
     - **Accent**, the default: the look's accent colour;
     - **Halo**: the cue's halo ring.
   - The Lab's own ring (its LAB ONLY half in `base.css`) stays as it is.
   - Check 3:1 against the grounds it sits on, in Premium and Playful, light and dark. If the accent fails somewhere, name it; do not pick a colour of your own.
5. **G31: a Floating option on the bubble** (call 28, A):
   - Floating = padding space-4, gap space-3, the overlay shadow.
   - The beat card uses it, and the ✦ signature stays.
   - The beat card's own rule over the bubble (P3.4a2's) goes.
   - The option is a row on 1.2 › Components › Bubble, with its default; the beat card picks Floating in code.
6. **G36: one dark-panels option, on the panel component** (call 28, A; the same pattern as G18's Cue surface):
   - 1.2's Panel option "Dark panels' light" (None / Aurora) gets a per-use pick: the guide's panel and teleprompter take Aurora, as today; every other panel takes None.
   - `D.guide.darkPanels` and its row on 7.2 go, and 7.2 shows a reference to 1.2.
   - The guide's old "Ink glass" value: show what the guide's panels look like under None. If None differs from the old Ink glass, name the difference.
   - Every reader of `D.guide.darkPanels` moves: `guide/panel-look.js`, `guide/teleprompter.js`'s signature, the row's demo, tests. Use no alias.
7. **present.css's Unity-lint items:**
   - its 13 phone shadows onto `--ts-shadow-*`, tagged `unity: sprite` (dark panels then lose them, as the rest of the app does);
   - its 14 `@keyframes`, each with a `tween:` tag;
   - its `translate` items.
   - The Unity lint goes down; list the items before and after.
8. **The dock's Looks' own px sizes** (P3.4a2's leftover): the avatars, the Player's card and the capsule, onto the size and space tokens. Any size that changes goes in the table.
9. **Small, no visible change:** declare `--u-line` and `--u-panel` in base.css's `--u-*` set at the fallbacks they use today (`#3A3A3A`, and `editor/texts.css`'s fallback). They are inside the LAB ONLY region.

LOOK (the developer's gate):
- Before = `d567131` on 8643, after = the working tree on 8642. 390×844, Premium and Playful, light and dark.
- **Mosaics**, before beside after, in the scratch folder, one per subject:
  - the beat card (G31);
  - the guide's panel and teleprompter in dark mode, plus one other panel in dark mode (G36);
  - the focus ring on a phone button, both values, light and dark;
  - the dock in its four Looks (item 8);
  - a guide beat with its shadows (item 7);
  - the Today Map pin and the effects (item 3).
- **Timing changes** cannot be seen in a still. List each in the table with old and new value, and name the three the developer is most likely to notice.
- Look at every mosaic yourself before the report, and name any difference you did not expect.

TESTS (real input, each with `MUTATE=1`, which must turn the check red), in a new test file (or two, if one would run over 4 minutes):
- **[long]** `--ts-duration-long` is 1.1 s and the glint, the walk and the finger read it.
- **[motion]** no duration or curve literal is left in the phone's half of the round's files. The ratchet's counts are lower, and every changed value equals its token. MUTATE puts one literal back.
- **[focus]** a real Tab onto a phone button:
  - the ring is the accent;
  - after the Editor row is set to Halo, it is the halo;
  - 3:1 on the grounds.
  - MUTATE puts the old #6FA8FF back.
- **[floating]**
  - the beat card is the bubble with Floating: padding space-4, gap space-3, the overlay shadow, the ✦ eyebrow;
  - no guide rule styles it.
  - MUTATE restores the guide's rule.
- **[darkpanels]**
  - `D.guide.darkPanels` is gone;
  - in dark mode, the guide's panel and teleprompter show Aurora and another panel shows None;
  - changing 1.2's row changes the guide's pick only where it should;
  - 7.2 shows the reference.
  - MUTATE brings the guide's row back.
- **[shadows]** present.css's phone shadows are tokens tagged `unity: sprite`, and every `@keyframes` has a `tween:` tag. MUTATE removes one tag.
- **Editor clicks:** count the clicks to the two new or changed rows from a fresh tab; say each count.

TEST PLAN:
- **Check the power state before every timed run** (`(Get-CimInstance Win32_Battery).BatteryStatus`, 2 = mains). If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:**
  - test9i (4), test9l (3), test9p (1), test9q (2);
  - test8h (s5states words, 12 against 11);
  - red since before P3.4a2: test9m (crashes at section 9), test9w ([today] poll, [pause] scroll), test9h ([room]).
- **Shared ground**, so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. test10t, test11b, test11f, test11g, test11h and every other test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.
- `python build.py --lower` after the work: every count goes down or stays the same.

DOCS:
- THEME_MAP: `--ts-duration-long`; the focus ring's token; the shadows' Unity path;
- COMPONENT_MAP §4 and §5: the bubble's Floating option, the panel's per-use pick, b2 done;
- STATE_MAP: `D.guide.darkPanels` gone, the new focus-ring state;
- LANG_MOTION_MAP: the motion moves;
- README: the new test file;
- PROTOTYPE_STRUCTURE: any file's role that changes;
- DESIGN_REVIEW: the items this closes;
- the merge plan's "P3.4b2 done" under item 26;
- the plan tracker.

OUT OF SCOPE:
- P3.4b3: `mascot/azu2d.css`, `azu-gl.css`, `azu3d.css`, `models.css`, `tile-styles.css`, `phone/sheet.css`; the reactions' one DATA home; the literal kinds at `{}`; `publish.py` running the checks.
- The survey files in `tools/` (they stay until b3).
- Any approved value changing outside this list. If a token's value looks wrong, write it as a note for the next Global Styles review; do not change it.
- Unity.

Stop when:
- items 1-9 are done;
- the tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the mosaics are made and looked at;
- the ratchet and the lint are lowered;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- the changed-values table, with the three timings most likely to be noticed;
- the mosaics' paths, each with one line on what changed;
- the focus ring's contrast results;
- G31 and G36 as built, with the Editor nodes and click counts;
- test counts and the pinned values that changed (old and new);
- the ratchet's counts and the Unity lint's items, before and after;
- anything open;
- notes for P3.4b3 and for the next Global Styles review;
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


