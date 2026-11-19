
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


## `And now: Lab round -- merge P3.4a2, finish (the guide's parts on the registry, Azu during the tour), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**This round finishes P3.4a2.** The first builder stopped at its session budget with the work uncommitted in the tree. You start from that tree, not from HEAD.
- **Do not redo the work.** Read its handoff first: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p34a2\HANDOFF.md`. It lists what was built, the tests, the docs already updated, and what is open.
- The round's full brief (its WHAT 1-7, LOOK, TESTS, DOCS, OUT OF SCOPE) is beside it as `p34a2\BRIEF.md`. It still applies. This brief lists only what is left.
- The builder's scratch folder is `scratchpad\p34a2\`: its capture script (`gshots.js`, `gshots2.js`), the "before" Lab at `333c855` (`before\`), and the old captures (`cb\` before, `ca\` after). Use your own folder `scratchpad\p34a2b\` for new files.
- `git diff 333c855 -- .` from `lab_src` is the whole round so far (HEAD `5024cf0` only adds the brief).

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- **The two maps, read before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"): `PROTOTYPE_STRUCTURE.md` and `lab_src/EDITOR_INDEX.md` (v2.3.5; nodes 1.2, 4.6, 7.1, 7.2, 7.3, 7.5). The docs already carry the first builder's updates: read them as they are now.
- Also read `COMPONENT_MAP.md` §4-§5 and `THEME_MAP.md` §1.5.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5, calls 7, 9, 15, 17, 22, 24, 25 and 27. A value approved in those calls changes only with the developer's yes. No new global token or role without a reason in the report.

**Setup:**
- `npm install` is done. `python build.py` shows every check at 0 today: keep it so.
- No git writes, including no `git stash`: the Architect reviews and commits.
- The Lab server on port 8642 is running; the "before" server on 8643 is stopped (start it again from `p34a2\before\` the way `gshots.js` expects, if you need it).

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground: the guide on every card, the registry (`components/*`), the self-test walks.

SUBAGENTS: read-only audits only (Sonnet). Useful: for test9s 07's two checks, the morph timing and the line clamp (below); the list of tests that pin the guide's markup with what each pins.

WHAT (acceptance):

1. **test9s green three runs in a row on its own** (call 27). Today `07 panel` fails two checks every run:
   - **[44 px], Paper glass Open:** the controls row's bottom probe lands on the next row since the dock's buttons became 48 pt Icon buttons (they were 44). Fix the layout, not the probe: the controls row owns its 48 pt targets (gap or row height on a space token), and nothing overlaps a target.
   - **[4.5:1], Ink glass Open, step g5:** the teleprompter line before the told one ("Inside: a library…") measures 2.15-2.53 at 844 and 712. Find the cause before fixing it. Candidates the first builder named: the morph now on `--ts-duration-slow` (360 ms, was 320), so the check samples mid-fade; how g15lib reads a line clamp. If the measured line is a fading past line that is meant to be dim, say so and show where the contrast rule exempts it (call 15); do not weaken the check to pass.
   - Then `test11g` (Azu A/B) green three runs in a row too: one of its first runs failed one check, and the cause is unknown. Find it.
2. **Fix what the old captures show** (`p34a2\m_menu_pl.png`, `m_msg_pl.png`, `m_dock_pl.png`; top row before, bottom row after):
   - **Ask about the view's Ask button** now truncates its words ("Ask about the Ribeira P…"); before, they fitted. A main Button shows its full words: it grows or wraps, per the Button component's rule.
   - **The ✦ Guide button** shows only the ✦ in the after shot of the scrolled card (third column), where before it read "✦ Guide". Find out whether the scene differs or the label was lost; if lost, bring it back.
   - **The beat card** (the quiz question, first column): a told line ("…hen King Manuel I found the old") and some purple marks now show just above the card, where before the card's top edge sat clean. Find the cause (the card's height, its fade, the told line's place) and fix it if it is this round's.
   - The first builder fixed these after its captures; check each in the new captures: the toast's stacked offer (Continue full-row), Ink's handle, Paper's head wrapping, the words' line heights, the section icons' size, the chip's 48 pt minimum width, the seek's z-index.
3. **The tests that pin the guide's markup, not yet run:** test9o, 9w, 9x, 9z, 9db, 8p, 8s, 9h, 9m, 9v, 9sb, 9sc, 9sd. Run each alone. A red that comes from this round's markup is fixed in the code if the behaviour broke, or in the test if only a pinned class changed (say which, with old and new values).
4. **The docs** the first builder updated: check they match the final code, and add what the fixes change.

LOOK:
- Retake every capture in the round's LOOK list (`p34a2\BRIEF.md`), in the four looks (Premium light and dark, Playful light and dark), each beside its capture at `333c855`. This includes the scenes the first builder did not take or did not view: the 712 px tall block in A and in B (Azu's place), the open dock at Text M and XL, and the dark and Playful looks.
- Make the before/after mosaics and **view every one yourself**. Judge each as a designer: does the guide read as one system with the card? Is any change bigger than "today's look, tidied", apart from the named fixes? Name each visible change with its cause.

TESTS:
- `test11f` and `test11g` exist. Keep their checks real; each still turns red with `MUTATE=1`.
- If a fix needs a new check (the Ask button's full words, the beat card's clean top), add it to `test11f` with its mutation.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words, 12 against 11). This round touches the guide, so rerun each alone once and say whether its red is still the old one.
- The round closes on, in this order and after the last code change:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. test9s and test11g, three runs in a row each; test11f, test10j, test10h, test10t and the WHAT 3 files, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

OUT OF SCOPE: as in `p34a2\BRIEF.md` (P3.4b1-b3, P4's bars, P3.5b, P6, Unity). The Looks' own px sizes in the dock (avatars, card, capsule) stay for P3.4b2; list them.

Stop when:
- test9s and test11g are green three times in a row each;
- the WHAT 2 fixes are in and seen in the captures;
- the WHAT 3 tests are run and green, or each red explained as a known one;
- the self-test is `bad=0`; CORE and the reruns are green;
- the ratchet is lowered or unchanged; the captures are judged;
- the docs match the code.

Final report (the whole round, both builders, so it can be committed as one):
- the plan (short) and the learning summaries;
- changes by area, with each guide part and the component it became;
- test counts;
- the ratchet's four counts before (at `333c855`: 376 / 74 / 82 / 45) and after, and the Unity lint's items (309 before);
- capture paths with verdicts, and the click counts for the new 7.1 row;
- the tests whose pinned values changed, with old and new values;
- any proposed index change;
- anything open;
- the notes for the next Global Styles review (the first builder's list, plus yours);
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


