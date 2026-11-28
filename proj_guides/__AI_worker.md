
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


## `And now: Lab round -- P10.8 The wall comes alive (calls 115, 170), proj_guides\_4.5_Wall_Experiences_Study.md`
GATE: Lab.

**Where we are:**
- **P10.7g is done** (review item 169). Built: the suggestions' engine, the moments, the one pace and the in-tour asks. Its 680 lines are rendered in Ryan · Duarte, and the Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is `_4.5.1` §6.1's P10.8 row.** It is the shape of `_4.5` §8's old P10.6 row.
- **Read first:**
  - `_4.5` §4 (E): E2 (the show), E4 (only b, the window glows) and E5 (the sound walk); the scene frame at the head of (E); §5.1 (the show: at most one per 10 minutes, offered, never two in a row); §5.3 (the Editor);
  - `_4.4` §5 (the hosts, the ladder file → code twin → still);
  - call 115 (the method: the easiest way that shows it, with its Unity path named) and call 170 (the developer's answers to P10.7g);
  - the Wall Life uses as they are (`lifeFire`, the Living panel, the river flows, the carriage, a sound on a region), Zones and sections (P10.5), the earthquake scene's frame, and P10.7g's `offerPace`.
- **The developer's answers to P10.7g (call 170):**
  - (a) **A place added at a stop's end comes next.** It is the next stop, the rest of the route follows it, and the minutes stay honest. Update `routeReduce`'s `insert` and test13y's sg_stop.
  - (b) **The article is per language and per name.** EN "Castle Hill" has none, "the Arched gate" has one; in PT every name has its own. Store it on the name, not as a rule.
  - (c) **"Looking at" uses the view's central band,** as the wake does (P10.7e), not the older Ribeira wall's middle cell. The palace then gets its 12 s look offer. Check test13b against it.
- **The paid heroes H4-H6 run in parallel, outside `src/`,** by the Architect's hero agent in `hero/`. Do not touch `hero/`. E2 uses today's assets: the code twins and the approved H1-H3. The quay's living video may replace its twin later, as one record swap.
- **Only the Ryan · Duarte voice set is rendered and published.** Spend no time on size or performance work: this is a prototype.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **The hero agent may hold the lock** for its local processing (masks, ffmpeg). Wait while it does; it waits for you too.
- **No self-test, and NOT the FULL or core tier** (core ran in P10.7g).
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
1. **Moments (6.3)** (`D.wall.moments[]`, `{parts:[{use, at_s}]}`, fired through `lifeFire`):
   - a moment is a named order of the uses that already exist;
   - the Editor's 6.3 lists each moment's parts in time order, in place: each part a use picked from Places, at a second;
   - each moment has its offer line and its length per visit length;
   - the first row is "Automatic · every use that points at the content, left to right";
   - the scene frame (offered with its length, Show me / Just tell me, lowered and skipped) is reused as it is.
2. **E2 · the show**, 60-90 s across the whole wall:
   - ships sail in on the river, the bells ring left to right, people cross the square and a carriage passes, birds lift from the castle, and it ends on the palace in light;
   - **Quick:** 45 s;
   - **Calm:** 4 stills crossfading with the sound;
   - **RM:** stills;
   - **Fun:** Azu conducts;
   - **Expert:** a line about the painters' workshop at the end;
   - **the budget:** the show counts alone (as scenes do), is offered once a visit, and is the finale of Classic and Deep;
   - it follows P10.7g's one pace: never two shows in a row, at most one per 10 minutes.
3. **E4 b · the window glows** (6.3 › Dusk, automatic):
   - every region with the role "Window or door" glows one by one, as canvas tints and glow sprites;
   - Calm: on at once, no flicker; RM: a still; always under 3 flashes a second;
   - painted glows and a warm grade only, never darkening.
   - (The full dusk, E4 a, stays for later.)
4. **E5 · the sound walk:**
   - each section's period sound crossfades by `visitorAlongWall()`, under Azu's voice (the guide's mix and ducking);
   - Places › Zones › each section › its sound, in place;
   - Calm: low; off when the visitor's Sounds is off; captions describe it ("[bells]");
   - use the Lab's existing sfx; register what is missing as job cards; no paid render.
5. **The answers (a) (b) (c) above.**
6. **New guide lines** (the show's offer and its Fun and Expert lines, the sound walk's captions):
   - EN and PT, Fun and Expert;
   - warm, never "Now + name";
   - register them only; the Architect renders them in Ryan · Duarte.
7. **P10.7g's open polish point:** What next?'s "For you" eyebrow does not show in its row.
- Each part names its Unity path (`_4.5` E2: a `WallMoment` Timeline firing EffectUses; E4 b: region materials with an emissive tint; E5: AudioSources per section).

### Tests (each alone; the feature's tests)
1. **A Node test for the moments,** with MUTATE on each rule:
   - parts in time order;
   - Automatic left to right;
   - Quick 45 s;
   - one show a visit, none within 10 minutes of another;
   - the budget counts the show alone;
   - the sound walk's crossfade weights along the wall.
2. **Scenes, through the real controls:**
   - **`wl_show`:** Classic's tour reaches its end; the show is offered with its length; Show me; the parts fire in order; skip works; Quick's is 45 s.
   - **`wl_calm`:** Calm shows 4 stills crossfading; RM shows a still.
   - **`wl_glow`:** Dusk; the windows glow one by one; Calm on at once.
   - **`wl_walk`:** the visitor moves along the wall; the section's sound crossfades; the caption names it; Sounds off is silent.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test13y, test13x, test13w, test13u, test13l, test12r, test12q, test12s, test11y and test8q.
4. **FULL fold-ins handed off by P10.7g** (the tracker lists each). Timebox them to about a quarter of the round; hand the rest off by name.
   - First the groups this round touches: routes and the strip (test12x, test12z, test13b, test8p, test12r) and the tour's words and minutes (test9t ×6, test9u ×2; the articles change [article]).
   - Then test10m and test10n (a complete stand-in set) and test12b (name a record).
   - Make test13y's ask_quiz and test9da's drag and Compact waits deterministic: each was red once and green on a rerun alone (review item 169).
   - Stale means rewrite the check to today's design, citing the call; real means fix the code; never weaken a check.
5. **The print `p108\cap\alive.png`:**
   - the show's offer;
   - three moments of the show;
   - Calm's still;
   - the window glows;
   - the sound walk's caption;
   - the Editor's 6.3 (a moment's parts) and Zones › a section's sound;
   - the four looks, plus text L.

**Out of this round:**
- E3 (P10.9), E1's changes, the full dusk (E4 a), E9;
- the paid heroes (the Architect's hero agent);
- the FULL and core tiers;
- Unity;
- paid media;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\p108\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 1-3 with their tests and hand off 4-7 in the tracker). Order: 5, 1, 2, 3, 4, 6, 7, the FULL fold-ins, then the tests.

WHAT (acceptance):
1. **Moments** are authored in 6.3 and fire their parts in order.
2. **The show** plays across the wall as Classic's finale, with its Quick, Calm, RM, Fun and Expert forms.
3. **The windows glow** and **the sound walk** crossfades by section.
4. **The answers** (added next, the per-name article, the central band) are built.
5. **The tests are green alone and the print is made.** The merge plan has "P10.8 done" (the next free number; re-read the file's end), and the tracker is current.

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


