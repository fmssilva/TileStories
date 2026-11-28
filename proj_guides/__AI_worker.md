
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


## `And now: Lab round -- P10.9 The city through time, and the show for everyone (calls 118, 173, 174), proj_guides\_4.5_Wall_Experiences_Study.md`
GATE: Lab.

**Where we are:**
- **P10.8 is done** (review item 172): moments, the show (E2), Dusk and the sound walk. The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is `_4.5.1` §6.1's P10.9 row** (E3's acts 3-4 and the slider, on the palace's region), plus the developer's P10.8 answers (call 174).
- **Read first:**
  - `_4.5` §4 (E) E3 and the scene frame at the head of (E);
  - call 118 (Q8: the palace's region first);
  - calls 173 and 174 (library first; drafts only in the prototype; the show's two ways to watch);
  - `_4.4` §4 (Make media, the hosts, the ladder) and the earthquake scene (`world/wall-scene.js`, P9.1-P9.2);
  - P10.8's `wall-show.js`, `moment-plan.js` and the rest view.
- **The media are drafts only** (call 174 d): pick by the effect's wow, never by accuracy. No paid calls from this round.
- **A hero agent works in `hero/H7/` at the same time:**
  - it looks for library sources for acts 3 and 4 first (public-domain engravings of the Pombaline Praça do Comércio, a free photo of today's river front);
  - it makes 2 cheap AI drafts of act 3;
  - it writes `hero/H7/READY.json` with the suggested records.
  - Read it near the end. If it is not there yet, the acts play their code twins (a tinted repaint and a crossfade) and the records come in the next round as one swap.
  - Do not edit `hero/`.
- **Only the Ryan · Duarte voice set is rendered and published.** No size or performance work.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **The hero agent may hold the lock** (as `heroes`). Wait for it.
- **No self-test, and NOT the FULL or core tier.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
1. **E3 · the city through time, on the palace's region:**
   - Two new acts after the earthquake in the same scene (one `WallScene`; acts as region patches):
     - act 3 is the Pombaline rebuilding (the Praça do Comércio's arcades rise where the palace stood);
     - act 4 is today (a photo crossfade of the river front).
   - **The time slider:** the kind's control after the scene. Code, a continuous control: c. 1700 → the quake → the rebuilding → today.
   - **Labels and How we know:** each act carries its label ("Reconstruction · AI" for an AI repaint; "Reconstruction" for an engraving recoloured by code). Today's photo carries its credit.
   - **Forms:** Fun ("and they built it again, stronger"); Expert (dates and the Marquis of Pombal's plan); Calm and RM (four stills); Quick (acts 1-3 in 40 s, the region only).
   - **The Editor:** Places › The wall › On the wall › the scene gains Acts, each with its forms and its record, in place.
   - **Make media's sources** follow the library-first order (call 173 g): Code look · Stock · Upload · Blender · Capture · Generate.
2. **The show for everyone (call 174 a-c):**
   - **The offer reads "Show me" / "Not now".** Not now closes it; the show stays in the ✦ menu.
   - **The show is Quick's finale too,** in its 45 s form (Classic 75 s, Deep 90 s).
   - **Two ways to watch, the visitor's choice. Analyse the best flow first** (step 1 of the brief's 2 main steps), then build it:
     - **On the phone (a film):** the rest view shows the whole wall and glides to each part as it plays, ending on the palace. The phone can be lowered.
     - **On the real wall (AR):**
       - Azu first guides the visitor to a good spot: step back and to the side, so most of the wall fits;
       - during the show, an **aim target** (like a pilot's sight, at the spot the camera should point) plus an arrow and Azu lead the eye to each part;
       - a part the visitor misses is not replayed; the show goes on.
     - **Tours try to end at a strategic point** for the show (a far end, or further back). The planner adds this as a soft rule for the finale's last stop.
     - The choice is asked once at the offer ("On your phone, like a film · On the wall"). It is remembered for the visit, and each way names its Unity path.
   - **Put the print of the flow in front of the developer:** the choice, the move-back guide, the aim target and the film.
3. **The heroes' drafts on the wall** (call 174 d; read `hero/H4`, `hero/H6` READY.json; do not edit `hero/`):
   - **The living quay:** the most striking take already made. That is probably the 720p take 3, post-processed like draft b's preview with the same mask, palette lock, grout and ping-pong; or draft b's stacked MP4 as it is if processing a take is heavy.
     - Use the Living-panel host on the quay. Draft, labelled "Animated with AI". The code twin stays the fallback.
     - Any processing runs under the lock, writes into `lab_src/assets/` (not `hero/`), and keeps its script beside the round's scratch.
   - **The cover patch:** take 3 (`hero/H6/door_cover.png`) on the Twin-tower church's door. A free grain pass in code makes the arch's outline vanish. The door opens over it.
   - **The palace's colour:** the most striking colour draft already made (take 6 recolours in place; takes 1-4 paste a domed palace, which may be more striking: pick by wow). Use the Repaint host with its reveal along the tile grid, labelled "Reconstruction · AI".
4. **Fold-ins:**
   - **test12r** is red twice alone (its quake section: "Cannot set properties of null (setting 'speed')"). It is real: fix it.
   - **test13b** keeps a null `.state` after wt_lead: fix it.
   - **test12j [matrix],** test12g [inplace] and test13h [roles] [editor] (P10.8's report): decide stale or real.
   - **The rest of the handed-off FULL list** (the tracker): timebox to about a quarter of the round, and hand the rest off by name.
5. **New guide lines** (the acts' Fun and Expert lines, the slider's, the show's choice, the move-back guide, the aim target's prompts):
   - EN and PT;
   - warm, never "Now + name";
   - register them only; the Architect renders them in Ryan · Duarte.

### Tests (each alone; the feature's tests)
1. **A Node test for the acts and the show's ways,** with MUTATE on each rule:
   - the acts' order and lengths per visit length (Quick 40 s, region only);
   - the slider's four stops;
   - the show's finale for Quick, Classic and Deep (45, 75 and 90 s);
   - "Not now" never replays the offer the same visit;
   - the strategic end as a soft rule (it never breaks the route's other rules).
2. **Scenes, through the real controls:**
   - **`ct_acts`:** the quake plays, then acts 3 and 4 on the palace; the slider goes back to c. 1700; Calm shows the stills.
   - **`ws_film`:** the show's offer; "On your phone"; the rest view glides to the ships, the bells and the square, and ends on the palace.
   - **`ws_ar`:** "On the wall"; the move-back guide; the aim target sits on the ships' part, then moves to the bells.
   - **`ws_quick`:** Quick's tour ends with the 45 s show.
   - **`hero_wall`:** the living quay plays on the quay, the door opens over its cover patch, and the palace's colour reveals along the grid. Each is labelled.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test14a, test13z, test13y, test13x, test13u, test12s, test11y and test8q, plus test12r and test13b once fixed.
4. **The print `p109\cap\time.png`:**
   - the four acts and the slider;
   - the show's choice;
   - the move-back guide;
   - the aim target;
   - the film's glide;
   - the living quay, the door and the colour on the wall;
   - the Editor's Acts;
   - the four looks, plus text L.

**Out of this round:**
- E3 on the whole wall;
- the photo moment (P10.10);
- any paid media (the hero agent's);
- the FULL and core tiers;
- Unity;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p109\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 1-3 with their tests and hand off 4-5 in the tracker). Order: 2 (the flow's analysis first), 1, 3, 5, 4, then the tests.

WHAT (acceptance):
1. **The palace's region** goes from c. 1700 through the quake and the rebuilding to today, with a slider, labelled.
2. **The show is offered at every tour's end** with "Not now", and plays as a film or on the wall, the visitor's choice, guided in AR by the aim target.
3. **The heroes' drafts** play on the wall with their labels.
4. **test12r and test13b are green alone, the tests are green alone and the print is made.** The merge plan has "P10.9 done" (the next free number; re-read the file's end; the last is 174), and the tracker is current.

Send ONE final report:
- what each part changed, in 2 lines;
- the files changed;
- the prints;
- the reds;
- the counts;
- the EDITOR_INDEX changes;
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


