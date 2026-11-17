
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


## `And now: Lab round -- merge P2.1 + P2.2 (the one voice service, coverage and the composed lines), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- Read `PROTOTYPE_STRUCTURE.md`, `README.md`, `STATE_MAP.md` and `VOICE_MAP.md` in full.
- **VOICE_MAP §2 (the one service), §3 (coverage) and §5 items 1-2 (P2.1, P2.2) are this round's spec.**
- Its §6 decisions are all accepted: plan §5 call 12.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 2: Azure for everything;
- call 3: the automatic coverage check;
- call 4: the AI Guide's config in two places. Only the `D` / `P` shape is built here; the Editor rows come in P2.3;
- call 5: live answers only where a key may be. A published page has no key and labels the device voice;
- call 8: the phone's voice now, the good voices rendered;
- call 12: the voice map's decisions.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes: the Architect reviews and commits.
- P1b.2 is done (`c3737c1`). It gave you `core/profile.js` (`P.profile`, `reduceMotion()`, `audienceNow()`) and `editor/kit.js`. Build on them.

Domain spec, read ALL lines: `_4.2_Lab_Merge_Plan.md` (§1-3, §5), then the "P2" row of its table.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5: one home per feature, extension points, every feature in the Editor.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.
- `voicebench/README.md`: the sets, `render.py`, `pack.py`, `export_script.js`.

WORKER MODEL: Opus + effort High. Shared ground: every speaker in the Lab (steps, tips, beats, answers, the tour's end, Back to the game).

SUBAGENTS: read-only audits only (Sonnet).

TEST PLAN:
- **No opening baseline:** P1b.2 closed green on CORE, and the FULL tier ran at P1b.2. The next FULL is in about 4 rounds.
- **The machine is yours alone:** the Architect runs no tests while you work.
- **Shared ground, so the round closes on CORE:**
  - first the self-test over every walk, with `bad=0`;
  - then `node run_tests.js --core`.
  - The new test files join the core set.
- **Also run every existing test file that touches speech:**
  - list them with a grep for `say(`, `voiceNow`, `recAudio` and `speechSynthesis`;
  - run each one alone.
- **Limits:** one test file at a time, 10 minutes each. A timing check that fails once is rerun alone before it is called red.

WHAT (acceptance):
1. **P2.1, the voice service** (VOICE_MAP §5.1):
   - `D.guide.voice`, `P.guide` and `D.app.settings.guide` in `core/state.js`, described in STATE_MAP.
   - `services/voice.js` holds `guideVoiceFor(ctx)`, `voiceNow()`, the current line for every source, and the controls.
   - `services/voice-live.js` holds the live voice.
   - Every caller listed in §5.1 moves onto the service.
   - `guide/voice.js` and `agent/live-voice.js` are emptied into the service, with no alias left. The mouth stays in `mascot/mouth.js`.
   - **Call 12 applies:**
     - the voice list includes the phone's voice, and it speaks everything, the answers included;
     - a line with no recording follows "The voice" or "Silent";
     - the speeds are Unity's `AudioSpeedRule` presets.
2. **Bugs to fix on the way:**
   - VOICE_MAP's open item: Back to the game restores a recorded line in the device voice.
   - P1b.2's open item: choosing an audience writes its Guidance preset into `D.guidance`. A visitor's choice must never reach `D`: make it a read.
3. **P2.2, coverage and the composed lines** (VOICE_MAP §5.2, §3):
   - `services/voice-coverage.js` holds the line registry. Each owner module adds its own lines.
   - The composed lines are reshaped per §3 and call 12.
   - `voicebench/export_script.js` reads the registry.
   - **New lines get recorded:** when the registry adds lines (the enumerated slots, the split sentences), run `render.py` for both Azure sets (Ryan · Duarte and Sonia · Raquel).
     - It skips the lines already recorded, and the `--mouth` flag re-records any line that came back without mouth curves.
     - Then pack both sets with one `pack.py azure-ryan-duarte azure-sonia-raquel` call, because a call writes `packs.js` with only the sets named in it.
     - The Azure key is in `voicebench/.env`. Never copy it anywhere else.
   - **Every voice offered to visitors covers 100 %:**
     - ElevenLabs (52 of 513 lines) is not offered to visitors. It stays developer-only and is labelled so.
     - Delete Gemini's 8 MP3s that sit outside the manifest (call 12).
4. **Keys:** no key may go into a build or a published page. The published case (no key) speaks with the device voice and says so.

LOOK:
- Capture the phone at a step, a tip, an answer and Back to the game, once with each voice choice (Ryan · Duarte, Sonia · Raquel, the phone's voice). Show the captions and any "live" or "device voice" label.
- Capture the published-page case, with no key.
- Capture the coverage list as it stands, in the Editor or the console: P2.3 gives it its rows.
- Judge each as a designer. Fix what is broken; list for P2.3 and P3 what only needs design.

TESTS (real input, each with `MUTATE=1`):
- the ones VOICE_MAP §5.1 and §5.2 name:
  - a Node test of `guideVoiceFor` covering every rule;
  - real clicks: the visitor's voice changes every speaker, Forget brings the author's voice back, and resume, seek, speed and Back to the game keep the source;
  - a voice below 100 % fails;
  - an edited word shows in coverage with its owner;
  - every composed line is listed with how it speaks;
- one test that a visitor's audience pick leaves `D` untouched, `D.guidance` included.

DOCS: update PROTOTYPE_STRUCTURE (the voice rule and the new module rows), README, STATE_MAP, VOICE_MAP (mark each row done) and `voicebench/README.md`.

OUT OF SCOPE:
- P2.3: the Guide tab's Voice and guide rows, the App tab's Settings, and the visitor's Settings › The guide;
- the language and motion services (P2.3);
- the token Worker (after the merge);
- components and colours (P3).

Stop when CORE is green, the speech test files are green, the new tests and their mutations pass, the captures are judged and the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- the coverage numbers per voice;
- test counts;
- capture paths with verdicts;
- every visible difference, with its reason;
- anything open;
- one commit message.


## `And now (parallel, read only): Lab prep -- the screens map (prepares P4), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab, READ ONLY. It runs beside the P2.1 + P2.2 builder, which edits `src/` and runs the browser tests. If the Architect's prompt names this section, it is your brief.

**Why:** P4 ports W's world and App screens into the home Lab, over 3-4 rounds. This map makes P4's briefs exact before P4 starts.

**Files:**
- Write `proj_guides/_4.2_TileStories_Lab/lab_src/SCREENS_MAP.md`, a new doc at version 0, shaped like `VOICE_MAP.md`.
- Scratch goes in your own folder.
- Never edit `src/`, tests, tools or other docs. Make no git writes.
- **Run no browser, no tests and no captures:** the builder's timing tests turn red under load. Read B's code from `git archive HEAD` into your scratch folder; the builder is changing `src/` under you. For pictures, use the existing captures in `proj_guides/_4.2_TileStories_Lab/design_review/` and `DESIGN_REVIEW.md`.

**Read first:**
- `_4.2_Lab_Merge_Plan.md`: §1-5 (above all calls 7, 9, 10, 11, 12, 13) and the P4 row;
- `lab_src/COMPONENT_MAP.md`, `DESIGN_REVIEW.md`, `THEME_MAP.md` §3, `STATE_MAP.md`, `PROTOTYPE_STRUCTURE.md` (the router in `src/screen/`);
- the frozen World Lab, read only: `proj_guides/_4.1.2_Prototype/lab_src`. It holds the camera, wall, markers, regions, Wall Life, On tap, and the App screens (Start, Onboarding, Main AR, Explore, Settings + You, Coming soon, the album), plus its regress and sweep checks.

THE MAP HOLDS:
1. **Every W screen and world part P4 ports:**
   - its W files and state;
   - its B counterpart if any (merged with it, e.g. Onboarding with B's First pages);
   - its home in B's structure (module, router screen or overlay);
   - its Editor rows (kit widgets) with their demos;
   - its Unity path.
2. **The non-AR path** (Explore → card, with the guide): what exists, what is missing, and the test that proves it.
3. **W's checks** (regress, sweep): each one is either ported into the Node runner, merged with a B test, or dropped (with a reason).
4. **Collisions:** where W and B both own a thing (settings, profile, language, motion, the dock, the card opening). Name the one owner per plan calls 7 and 9-13.
5. **The order of work:** P4's 3-4 rounds, each with its files (sizes), its tests, what it needs first (P2.3, P3), and what can run alongside it safely.
6. **Open decisions,** in plain words with a recommendation, framed as "which default for this Editor option".

WORKER MODEL: Opus. SUBAGENTS: read-only (Sonnet) if useful.

**Final report:**
- the map's summary;
- the rounds and their sizes;
- the decisions;
- anything that blocks.


## `And now (parallel, read only): Lab prep -- the media map (prepares P5), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab, READ ONLY. It runs beside the P2.1 + P2.2 builder and the screens mapper. If the Architect's prompt names this section, it is your brief.

**Why:** P5 makes one component each for 3D (three.js), 360, Then & now, before / after and the gallery. Each one has inline and full-screen hosts, and the 3D wall object shares the model, the orbit rules and the config. This map makes P5's brief exact.

**Files:**
- Write `proj_guides/_4.2_TileStories_Lab/lab_src/MEDIA_MAP.md`, a new doc at version 0, shaped like `VOICE_MAP.md`.
- The same limits as the screens map: read only, `git archive HEAD` in your scratch folder, and no browser, tests or captures.

**Read first:**
- `_4.2_Lab_Merge_Plan.md` §1-5 and the P5 row. Call 11 matters most here: hero depth layers per hero, the tile cube only in Playful, and Azu's 3D portrait in the bar's disc.
- `lab_src/COMPONENT_MAP.md`, `DESIGN_REVIEW.md` (the "wow" layer), `THEME_MAP.md`.
- The memory rule "Lab features must be Unity-buildable": name each effect's Unity path (Native / Build with its mobile cost / Import). Browser-only is rejected.
- `proj_guides/skills/Feature_Prototyping.md` 3.2: the production paths and the UI Toolkit limits.
- B's media blocks and mascot 3D (`src/card/`, `src/mascot/azu3d.js`, `assets/mascot/*.glb.js`) and W's 3D and wall objects (`proj_guides/_4.1.2_Prototype/lab_src`).
- In Unity, read only: search `Assets/` for the existing 3D, 360, gallery and compare views.

THE MAP HOLDS:
1. **Every media path today**, in B and in W: its files, config, hosts (inline, full screen, wall, AR) and Unity counterpart.
2. **The one component per medium:** its API, its config in `D` (one shape shared by the card block, the AR screen and the wall), its hosts, its Editor rows (kit widgets) with demos, and its Unity names (checked against existing types).
3. **Performance and publishing:**
   - each medium's mobile cost;
   - the host's limits (web types only; models as `.glb.js`; 16 MB a file);
   - lazy loading.
4. **The order of work:** P5's 2 rounds, with files (sizes), the tests (including the "one 3D configuration shows in a card block, on the AR screen and on the wall" check), what it needs first (P3, P4), and what can run alongside.
5. **Open decisions,** in plain words with a recommendation, framed as "which default for this Editor option".

WORKER MODEL: Opus. SUBAGENTS: read-only (Sonnet) if useful.

**Final report:**
- the map's summary;
- the rounds and their sizes;
- the decisions;
- anything that blocks.


## `DO THIS IN 2 MAIN STEPS: PLAN AND ACT`
## `STEP 1 - PLAN`
Before you start executing and implementing things, perform a critical review of the project on disk, and prepare a granular blueprint for the given tasks to be done. For that do the following: 

### 1.1. Guidelines & Architecture Re-Grounding
- Workspace rules: read ./.clinerules/ (specifically 00-process.md, 10-structure.md, 20-code-quality.md, 30-design-system.md, 40-testing.md, 50-terminal_and_tools.md, 60-finishing.md)
- Structure map: read ./.clinerules/10-structure.md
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
   - **WHERE:** Exact disk paths per 10-structure.md.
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


