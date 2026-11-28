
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


## `And now: Lab round -- B3 The beat: one shape for stories, acts and routes (calls 178, 187), proj_guides\_4.9_Storytelling_And_Reels_Study.md`
GATE: Lab.

**Where we are:**
- **B2 is done** (review item 186; its answers call 187).
  - The wall has one shared time (B1: `G.time`, `setTime`, `timeChanged`) and one place in the world (B2: `D.wall.geo`, `geoToWall` / `wallToGeo`, `poi.today`).
  - The Lab is republished at https://claude.ai/artifact/R5wHW9543kLu6Rf5XHfpmN.
- **This round is B3, the last shared foundation of call 178:** The beat. It is `_4.9`'s P10.11a, built as the shape every later round reads.
  - A **beat** is one moment of a story: **When** (B1's time) + **Where** (a part, a frame or a spot through B2) + **What** (its line, its wall use, an act by reference, a media).
  - The acts, the show's parts and the card's Story block become stories made of beats, each read by reference, never copied (D11).
  - Later rounds read it: P10.11's story route S5 (its links are beats) and the cameo; the shelf and the weave; Time's highlights (a zoom stop can be a beat); the map's "where is it today?".
- **Read first:**
  - `_4.9_Storytelling_And_Reels_Study.md`:
    - §2.3 the gap;
    - §5.1 the Story record;
    - §5.2 one story, five hosts (this round: on the wall, like a film, in the card);
    - §5.3 lengths and profiles;
    - §5.4 the reach;
    - §5.6 the Editor;
    - §5.8 the fixed rules;
    - §5.9 S1 and S4;
    - §6.2's P10.11a row;
  - calls 178 and 187;
  - `_4.5.1` §6.1.1;
  - B1's `world/time-plan.js` and B2's `world/geo-plan.js` (the When and the Where a beat carries);
  - P10.9's acts, film and aim (`world/wall-acts.js`, `show-watch.js`).
- **The 80 % rule (call 178 d):**
  - Build the main path to work, with good design and its wow in every look, and its Unity path named.
  - List the rest in the tracker under **"To 100 %"**.
  - Fix only reds that block this round.
- **No paid media.** Only the Ryan · Duarte voice set is rendered and published. No size or performance work. S1's cameo (Pombal's wig) is the words and a prop look only; its second voice is P10.11's.

**The PC:**
- **One heavy process at a time:**
  - use the `...\scratchpad\HEAVY_RUNNING` lock;
  - keep free memory over ~3 GB and the CPU under ~40 %;
  - check for stray processes;
  - run reruns as ONE background script;
  - if you use helper subagents, at most one runs tests at a time, always under the lock.
- **No self-test, and NOT the FULL or core tier.**
- **Never delete a file you did not create.**
- **Context:** keep the tracker current after each sub-step, so a handoff stays possible.

### Build
0. **B2's answers first (call 187):**
   - **(a)** The highlight's orange stays as built (`--ts-time-highlight`).
   - **(b) More contrast for Today's city,** keeping the one look rule (the art always visible, the painting dimmed to at most 70 %):
     - thicker street lines with a dark casing under the glow, and a brighter glow;
     - the shore's water band wider; the spots' rings larger;
     - the `--ts-map-*` tokens adjusted in both themes (pass the theme ratchet);
     - a before / after strip in the print (`b3\cap\map_contrast.png`), Premium and Playful, light and dark.
   - **(c)** Expert's honesty line keeps showing the current fit (it follows the fit by itself).
   - **From B2's review:** in Fun the highlight's name sits over the tick of the same name; show it once.
1. **The beat (the foundation),** `world/story-plan.js`, pure, as in `_4.9` §5.1:
   - **The record:** `Story` and `Beat` with When (B1) and Where (a part, a `box_cm` frame, or a spot through B2), and What (line, use, act or moment by reference, media).
   - **One reader:** `storyOf(id)` for a one-place story (its card's Story block) and a story across places (`D.wall.stories[]`).
   - **The plan:** `storyPlan(story, {len, aud, motion})` per length (Quick within Classic within Deep), audience and Reduce Motion / Calm.
   - **The reach:** `storyReach(story)`, derived, never typed (§5.4).
   - **The problems:** `storyProblems` in the build (§5.8: a beat that points at nothing on the wall; no kind; more than one choice, cameo or question; a cameo without a source not labelled "as he might have said").
   - **The adapters:** the acts (E3's), the show's parts and the card's Story block read as stories through `storyOf`, with no copy.
   - Unity names: `StoryDefinition`, `StoryBeat`, `StoryRule`, `StoryRunner`, `HonestyLabelView`.
2. **Two hosts, the two ways of the show:**
   - **On the wall:** each beat's part lit, its use fired, the guide pointing, the line in the balloon, the aim target when the part is off screen.
   - **Like a film (the reel):** upright 9:16 framing a detail by pan and zoom, captions, the segments, a tap forward (the tap always wins), and **Look up** at the end with the aim target. No feed: it ends on "Another story here · Back to the wall".
   - The visitor's show way (`sgMem().showWay`) picks the default; with the camera on, the wall first.
3. **The two stories (the wow):**
   - **S1 "Bury the dead, heal the living": Pombal and the rebuilding**, on Experiences › 6.4, its wall media being E3's acts by reference; the disputed lines say "people say"; the cameo as words and a prop.
   - **S4 "The empty square"**, on the square's card, with its find (aim at the square, hold, the ladder) and its end offer (the show's square part, labelled as the app's addition).
   - Each in Quick, Classic and Deep, Fun and Expert, EN and PT.
4. **The kind label and How we know:** History · Legend · Curiosity · Imagined (a `recon` variant), "people say" on a disputed beat, How we know as a Deep beat or a row.
5. **Triggers (reached, never typed):** the card's Story block (▶ Watch and Tell it on the wall), the moments and the guide's offers at the one pace (`OFFER_PACE`), the suggestions' facets (a story is a suggestion kind), and the finale's "Tell me the story" (Expert) after E3's acts.
6. **The Editor** (§5.6, edited in place, no per-field override button):
   - Places › the POI › 7 Card › the Story block: Kind, How sure, Hook, Teller, The end; each row (a beat) gains When, Frame, On the wall, Disputed, Find; passive "Plays in 40 s at Quick · 85 s at Classic", "Reached from: …"; Try ▶ (On the wall / Like a film).
   - Experiences › **6.4 Stories** (a new list node, an accordion; the first row "Automatic · from the cards").
   - Guide › 7.2 The tour › **Stories** (the story words, Aa in place).
   - Count the clicks: a card's story becomes a reel with zero clicks.
7. **Fold-ins:**
   - g3's "Now the story." (`guide/tour.js:17`) becomes a warm hook (never "Now + name").
   - T7's "1750" becomes c. 1700.
8. **New guide lines** (the kind lines, "people say", Look up, Another story here, the two stories' beats): EN and PT; warm; register them only.

### Tests (each alone; the feature's tests)
1. **A Node test of `story-plan.js`,** with MUTATE on each rule: the lengths nest (Quick within Classic within Deep); the profiles; a beat with no wall target is a problem; two choices are a problem; an act read by reference is not copied; the reach lists the card and 6.4.
2. **Scenes, through the real controls:**
   - **`st_wall`:** the card's Story block › Tell it on the wall; the beats light their parts, in order.
   - **`st_film`:** ▶ Watch; the reel's segments, a tap forward, Look up with the aim target.
   - **`st_pombal`:** S1 at Classic, its acts by reference, "people say".
   - **`st_square`:** S4's find, the ladder, the end offer.
   - **`st_editor`:** 6.4 Stories and the Story block's rows; a change shows in the passive length line.
3. **The feature file**, with MUTATE. Run the new file twice.
   - These stay green alone: test14h, test14i, test14f, test14g, test14d, test8u.
4. **The print `b3\cap\beat.png`:**
   - S1 and S4 on the wall and like a film, in Fun and Expert;
   - the kind label and How we know;
   - the Editor's Story block and 6.4;
   - the four looks, plus text L.

**Out of this round:**
- the shelf, the weave and the visit card's Your stories (P10.11c);
- S5, the cameo's second voice and the dilemma (P10.11);
- the comic, myth or fact and the sound story (P10.11d);
- any paid media;
- the FULL and core tiers;
- Unity;
- any size or performance work.

**Setup:**
- Build at 0. **No git writes.**
- Scratch folder: `...\scratchpad\b3\`.
- 8642 stays up. Stop 8644 by its port's process.
- Keep the tracker current, with its "To 100 %" list carried forward.
- Send EDITOR_INDEX changes in the report.

WORKER MODEL: Opus, effort High. Budget: one round (if it runs long, finish 0-5 with their tests and hand off 6-8 in the tracker). Order: 0, 1, 2, 3, 4, 5, 6, 7, 8, then the tests.

WHAT (acceptance):
0. **B2's answers are in** (call 187): Today's city stands out more, the art still visible.
1. **One Story record on beats (When + Where + What), read by one function,** with the acts, the show's parts and the card's Story block as stories by reference.
2. **Two hosts:** on the wall and like a film, ending on Look up.
3. **S1 and S4 play in three lengths, two audiences, two languages,** with their honesty labels.
4. **Stories are reached from the card, the offers, the suggestions and the finale,** and edited in place.
5. **The tests are green alone and the print is made.** The merge plan has "B3 done" (the next free number; re-read the file's end; the last is 187), and the tracker is current.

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
- the "To 100 %" list;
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


