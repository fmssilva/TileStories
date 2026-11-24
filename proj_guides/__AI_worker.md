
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


## `And now: Lab round -- merge P8.0 (a livelier Azu: the gesture library and the director, procedural look-at and lean, the live 3D Azu in the tips), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**Where we are:**
- P7 is closed (P7.1, call 90): one Lab, the archive with its README, test9x by round 19.7's rule, Atkinson 500.
- P8 makes Azu livelier, with **gestures as components** (call 89). The model is `proj_guides/_3.9_Azu_Alive_Study.md`: read all of it. This round is its §8 P8.0, the foundation the later rounds stand on:
  - P8.1: the placement gestures;
  - P8.2: expression;
  - P8.3: attention, the insistence ladder;
  - P8.4: review.
- Read call 89 and the calls before it in the merge plan.

**The PC (call 77 c):** this is a 16 GB laptop.
- One heavy process at a time.
- Every self-test goes through `tests/runtest8.ps1`.
- Free memory over ~3 GB and the CPU under ~40 % before each timed run.

### A · The gesture record and the library (`mascot/gestures.js`)
1. **One record per gesture,** with the fields of the study's §4: id, name, family, what it does (a clip or a procedural pose; travel; scale ≤ 1.25; sound; haptic; duration), under Calm, under Reduce Motion, its budget (most per place, cooldown, may play while the visitor reads), and its Unity key (the Animator trigger, an IK goal, the layer).
2. **Make it uniform with the effects library** (`core/effects.js`, memory "prefer uniform patterns"). Its records already carry `calm`, `reduced`, `still` and `cost`, and they name a motion kind.
   - Use the same field names where the meaning is the same.
   - The gestures read `services/motion.js`: add a motion kind for them if none fits (the "mascot" kind the study names is not in `MOTION_KINDS` today; say what you add).
   - Say whether a gesture could be an effects kind instead of its own library, and recommend one. Build the one you recommend if it is no bigger.
3. **This round's records** are only the gestures that play today or that this round adds:
   - look at, lean (Placement);
   - point, wave, think (Expression, today's clips).
   - The others come with their rounds. Do not list gestures that cannot play.
4. **The data lives in the Guide domain** (`D.guide`, at its lowest owner). It is one library for every audience: the audience's gain comes from the liveliness (`guideLife()`: Lively or Calm), not from per-audience copies.

### B · The director (`mascot/director.js`)
- `may(id, ctx)` answers whether a gesture plays now, and if not, why. `play(id, ctx)` plays it through the director. It keeps the study's §6 rules:
  - one moving thing at a time;
  - nothing moves while the visitor reads, except the Placement family and pointing;
  - the budget per place, and the cooldown;
  - any touch on the phone cancels a gesture in play;
  - Calm and Reduce Motion use the record's substitute, read from `services/motion.js`;
  - the audience's gain (Lively larger and more often, Calm smaller and rarer).
- Today's callers start their gestures through it: the tour's point, the wave at the tour's start, think while the answer comes. Each keeps how it looks today.
- **Fire an event per decision** (played, or skipped with its reason). The tests and the Editor read it.
- "The visitor reads" needs one definition. Name the signal you use (the words on screen with no voice, a scroll in the last N s, ...) and why.

### C · Procedural look-at and lean (`mascot/azu3d.js`)
- **After the mixer, pose the bones from code:** the head turns toward a target, and the body leans. Each is clamped (start at ±30° yaw, ±20° pitch, ±12° lean), eased, and layered on the clip, never replacing it.
- **The targets:**
  - during a tour, the block or part being told (the one the figure points at);
  - for ~1.5 s, a thing the visitor taps on the phone;
  - else the visitor (facing front).
  - The target is a point on the phone, turned into the camera's angles.
- **Every model:** the built-in models name the bones `head` and `body`; the soldier maps them through `mixamorig:Head` and `mixamorig:Spine` (`proj_guides/mascote/3d/rig_meshy.py`). Read the names from each GLB, don't guess them. A model without a head bone does no look-at, and the 3D model row says so.
- **Calm:** smaller angles. **Reduce Motion:** the pose is set without easing, no follow while the target moves.
- **The Tile of light and the 2.5D tile** keep today's 2D lean (`data-gdlean`). Say in one line what look-at means for them, and build it only if it is small.
- **Unity:** `LateUpdate` bone rotations, or Animation Rigging's Multi-Aim, clamped. Name it in the record's Unity key and in the code comment.

### D · The live 3D Azu in the tips (study §7)
- `Azu3D` keeps one canvas, which moves to the active host: the tour's figure, the peek, the walker, and now the tips' figure (`.azfab` on the wall and the tip's own figure).
  - The hosts are never shown at once. Check this, and say what happens if two ask at the same moment.
- **The still PNG (`mascotStill()`) stays only where Azu does not act:**
  - the hero's row;
  - the What next? pill;
  - the tour's end card;
  - the You screen's avatar;
  - the gblock.
  - List each `mascotStill()` use in a table: live or still, and why.
- **test9x measures the figure's opaque pixels from the still** (`.azstill`). With the live canvas, it must measure the pixels that show: the canvas (its drawing buffer is kept) or the still. Keep its 4 px rule and its MUTATE.
- **The self-test does not load the 3D** (`isSelfTest`), so the still stays there. Say whether any self-test walk changes.

### E · The Editor: 7.1 The mascot › Gestures
- **A new foldout in 7.1 The mascot, beside Liveliness.** The library is its accordion, edited in place (memory "edit in place": the collapsed rows are the table, with no summary table). Each gesture's row:
  - its name and family;
  - what it does;
  - its Calm and Reduce Motion forms;
  - its budget;
  - its Unity key;
  - a ▶ that plays it on the guide's Azu. The ▶ goes through the director, with a demo flag that lifts only the budget and the reading rule.
- **Passive signals, with no click:** under each gesture, what does not play now and why, for example "Under Reduce Motion: a still pose" or "The model has no head bone: no look-at".
- **The 3D model's Play a clip row stays** (it checks the model's contract). Say whether it should fold into the library, and recommend one.
- **EDITOR_INDEX** is the Architect's. Send the 7.1 row's new words in the report, and do not edit the file.

### F · The nav bar's labels at 500 (call 91 a)
- The bottom nav bar's labels draw at 600 in the Lab; the developer set them at Medium (500) everywhere, as `_4.1.7` says. Change the Lab to 500. The chosen tab keeps its own weight (say what it is).
- Add a minimum gap between two labels, a token, so they never touch. Today Playful, PT, text L shows "HistóriasMultimédia". Name the token and its value.
- Before and after captures of the nav bar: Premium and Playful, light and dark, PT and EN, text M and L. Run the font and nav tests (test10v, test10w, test11c).
- Unity (out of this round): write in `_4.1.7` that its USS moves to the Medium face.

**Out of this round:**
- the placement solver's new places (edge lean, sit on a block, hop over: P8.1);
- the Gesture row, the Secret, celebrate and shrug (P8.2);
- the Request step, the ladder and the knock (P8.3);
- new clips in Blender;
- any voice render;
- Unity;
- the FULL tier.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`. HEAD is the commit that briefs this round.
- **The maps:** `PROTOTYPE_STRUCTURE.md`, `README.md` (the one entry), `EDITOR_INDEX.md`, `LANG_MOTION_MAP.md` (motion), `COMPONENT_MAP.md`.
- **New modules** go where `PROTOTYPE_STRUCTURE.md` says the mascot domain lives, and the map names them.

**Setup:**
- `python build.py` must show every check at 0.
- **No git writes** of any kind: no add, commit, stash, worktree, mv, rm, reset, restore or checkout. The Architect reviews and commits.
- Scratch folder: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p80\`.
- **Ports:**
  - The Lab server runs on 8642; leave it running.
  - For "before" captures, serve a `git archive` of HEAD on 8644, and stop it by its pid.
- Keep `proj_guides/__curr_plan_tracker.md` current.

WORKER MODEL: Opus, effort High. SUBAGENTS: read-only only (Sonnet).
- **Order of work:** A and B first (the data and the rules), then C, D, E.
- **Budget:** one round. If it runs low, stop at a green point and write `p80\HANDOFF.md`.

**THE LOOK (design gate, memory "math and eye"):**
- **A capture strip** of the explorer model (the default) and the soldier (its Mixamo bones): looking at a block on the left, on the right, above, and at a tap. Mark each strip with its target point.
- **A tip on the wall,** before (the still) and after (the live figure), in Premium and Playful, light and dark.
- **The 7.1 Gestures foldout,** collapsed and with one gesture open.
- Judge each one yourself: does the head turn read as looking at the thing? Is the turn too much, or too little to see? Tune the clamps to what reads, and say the values.

WHAT (acceptance):
1. **The library and the director exist.** Today's point, wave and think go through the director and look as they did.
2. **Look-at and lean play on the 3D models,** clamped and layered on the clips, with their Calm and Reduce Motion forms.
3. **The tips' Azu is the live 3D** where Azu acts, and the still where it doesn't, with the table.
4. **7.1 › Gestures** is edited in place, with each ▶ and the passive signals.
5. **Each feature's Unity path** is named in its record and its comment.
6. **The merge plan's "P8.0 done"** and the tracker.

TESTS. One run at a time, each alone (memory "Lab tests must stay short": the round's own files):
- **A new Azu file** (the next free name after `test12j`, in `tests/README.md`'s form), with MUTATE:
  - [director]: each rule, turned red by a mutation that removes it. That covers one at a time, the reading lock, the budget, the cooldown, a touch cancelling, the Calm and Reduce Motion substitutes, and the gain.
  - [look]: the head bone's angles point at the target within the clamp, the body's lean likewise, and under Reduce Motion no easing.
  - [host]: the live canvas in the tip's figure while a tip shows, the still on the hero's row, never two hosts at once.
  - [editor]: the foldout's rows, a ▶ that plays (the event fired), a passive signal that matches the state.
- **test9x and test9da:** the tip's figure and Azu beside the block.
  - If test9da passes its 300 s limit, split it by its own sections: the contrast and the scenes go into a new file, keeping every check.
- **The full self-test once** at the end, with its time and its peaks.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the captures' paths;
- the test counts, and the self-test's time and peaks;
- the 7.1 row's new words for EDITOR_INDEX;
- the decisions, each with its options and your recommendation (the effects kind or own library; the reading signal; Play a clip; the 2D sources' look-at);
- anything open;
- the round's time;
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


