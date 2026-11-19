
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


## `And now: Lab round -- merge P3.4a (call 25's styles, the dock and the guide's panels), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.4 runs as two rounds** (the developer, 2026-11-19):
- **P3.4a (this round):**
  - call 25's twelve approved styles, G13-G24;
  - the dock and the guide's panels (`guide/*`, `world/guide-button.*`, `world/camera-ask.*`, `agent/*.css`);
  - the guide's groups inside Settings;
  - the guide's icons.
- **P3.4b (next):**
  - `guidance/*` (present, editor);
  - the mascot (its drawn art marked `DATA`);
  - `core/base.css`'s guide and Lab chrome rules, `core/assets.js`;
  - the three card files left over (`card/page-open.js`, `card/effects.js`);
  - the reach test's guide half;
  - **the ratchet at 0**, after which the build refuses a new literal.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src` (HEAD `1e4252d`, Lab v17).
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` (v2.3.4).
    - This round's nodes are **1.2 Design system** (the theme rows and the components G13-G24 touch) and **7.1-7.5** (the guide: the
      mascot, the tour, games, speaking up, Ask).
    - Also **4.6** (the card's cues and Loading and states) and the node that owns Settings.
    - Find each node in the index; do not guess.
- **Also read:**
  - `COMPONENT_MAP.md`: §4 (the reach test), §5's P3.4 row (split it into P3.4a and P3.4b as above), §6 decisions 1 and 7;
  - `THEME_MAP.md` (the call 24 and call 25 tokens and roles, the ThemeAsset additions), `DESIGN_REVIEW.md`, `README.md`,
    `STATE_MAP.md`;
  - the design system: `proj_guides/_4.1.7_App_Design_System.md` §2-§3 and `_4.1.9b_Playful_Look_Spec.md`.
- **The approvals, read in full:**
  - `_4.2_TileStories_Lab/design_review/global_styles_2.html`: G13-G24, "Approved 2026-11-19: all 12 as recommended";
  - its record in `_4.2_Lab_Merge_Plan.md` §5, call 25;
  - call 24's page (`global_styles.html`) for the rules the new items build on.
- **Your plan names, for each new or moved piece,** its folder and its index node. If something does not fit the index, write the
  proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 7: W's design wins for components;
- call 9: the metrics;
- call 15: the P3 theme gate;
- call 17: the component gate (F2, F3, F15, F18-F20, F27);
- call 22: the P3.2 approvals;
- call 24: G1-G12, built in P3.3b1;
- **call 25: G13-G24, approved, built in this round.**

A value approved in calls 9, 15, 17, 22, 24 or 25 changes only with the developer's yes. G24 changes call 22's segmented thumb, and
G18 changes P3.3b2's tip: both are approved. **No new global token or role beyond call 25's without a reason in the report**; add any as
`proposed:true` in the ThemeAsset additions, with its Unity path, and list it under "For the next Global Styles review".

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases. A token that only renames another is an alias: change the
  readers.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground:
- the guide on every card;
- `core/theme.js` and the registry;
- the self-test walks, including the guide walk.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. list every literal (colour, size, radius, shadow, duration, curve) in this round's files, with its file:line and its nearest token;
2. list every test that pins a literal, a class or a markup string this round changes (the dock, the bubbles, Settings' guide
   groups, the hero start button, the Guide block);
3. list the inline `<svg>` icons in this round's files and in `card/sections.js` (SICON), `card/controls.js` (SIC, SLIDERS, DOTS) and
   `components/card.js` (the locate pin).

WHAT (acceptance):

1. **Call 25, built as approved.** Each item goes into `core/theme.js` tokens or a `src/components/` part, in all four looks
   (Premium light and dark, Playful light and dark). Each gets an entry in "Additions for the ThemeAsset" with its Unity path (the
   page's "Unity" lines):
   - **G13:**
     - the chip's option **Section dot** (Show / Hide), set to Hide on page chips; the ✓ alone marks the chosen one;
     - chips that mix sections (search, filters) keep their dot.
   - **G14:** the chip row's **Edge fade** is On by default when the row overflows, with end padding so a cut chip reads as "more this
     way".
   - **G15:**
     - a gradient role `--ts-fade-card` (clear to the card's ground);
     - the card's top band uses it, and so does every other part that fades over the card;
     - `--ts-top-fade` stays for screens over the app's ground.
   - **G16:**
     - a fourth tint step `--ts-tint-cue` 60 %, beside faint 7, wash 14 and ring 30;
     - P3.3b2's "twice the ring" cues read it;
     - Unity: `FamilyTint(family, cue)`.
   - **G17:**
     - a motion-table rule: under Reduced, a cue stands still at full strength for its reading time, then fades out;
     - it is written in the motion table, not per cue.
   - **G18:**
     - the message's option **Surface**: Glass / Ink (the inverse surface: dark in light mode, light in dark mode);
     - card cues (the hint tip and every cue that uses a message) are Ink;
     - status toasts stay Glass.
   - **G19:** skeleton shapes use `--ts-hair` everywhere, the kit included (as P3.3b2 built; confirm and pin it in a test).
   - **G20:** the loader's option **Tiles**: Azulejo (default) / Plain (W's squares).
   - **G21:** F2's tonal done stays (confirm and pin it in a test).
   - **G22:**
     - a segment grows with its words: 40 pt at least, and the words wrap only at a space;
     - if a word still does not fit, the group is drawn as a list of rows with a ✓;
     - check Settings at Text L and XL.
   - **G23:**
     - every group label uses the Label caps role, which follows the look (Premium capitals, Playful sentence case);
     - Settings follows once its sheet has named slots (WHAT 3).
   - **G24:** Premium's raised thumb takes the control edge (`--ts-control-edge`), so it follows the Control edges option.

   Each new option gets its Editor row on its index node (1.2's components, or the card's use at 4.6), with a demo. Count the clicks
   to each from a fresh tab.

2. **The dock and the guide's panels on the registry and the tokens:**
   - The dock is a composite with the panel style.
   - These parts come from registry parts where one fits:
     - the beats, the bubbles (the Premium dark bubble tail hairline is fixed here), the chips and the toasts;
     - the tour end and the game layer;
     - ✦ and its menu;
     - Ask about the view (`world/camera-ask.*`) and the guide button (`world/guide-button.*`);
     - the captions and teleprompter, the spotlight and focus, the demo hand and the highlight;
     - the tell-more, readalong, person, voice-test, saved-place and mascot-profile parts.
   - The agent's chrome (`agent/*.css`) moves onto the tokens. A Lab-only console stays Lab-only, marked `LAB ONLY {…}`.
   - Every literal in these files goes (decision 7: the nearest token).
   - Each loop obeys Calm and Reduced, and each cue follows G17.
   - Say which parts became registry parts and which stayed the guide's own markup on tokens, and why.

3. **The guide's groups inside Settings:**
   - Each group (voice, speed, captions, music, tips, games, How to use the card) moves onto the segmented control and the switch.
     Today each is `.vset .vo` pills.
   - The Settings sheet gets **named slots**, so the guide adds its groups by slot, not by finding the string `<small>Feedback`.
   - The group labels then use Label caps (G23).

4. **The guide's text under 13 at Text S:**
   - Two places: the hero start button (`.gstart`, measured 12.15) and the Guide block's small text (`.gblock`, measured 11.25).
   - Each is raised to 13 at Text S.
   - Then remove both from `tests/test11a.js` [floor]'s exclusions.

5. **Icons:**
   - Every inline `<svg>` icon in this round's files comes from `uiIcon()`.
   - So do `card/sections.js` (SICON), `card/controls.js` (SIC, SLIDERS, DOTS) and `components/card.js`'s locate pin, unless the glyph
     is art rather than an icon. Say which.
   - A missing glyph joins `UI_ICONS` on the 24 grid. It is added to the ThemeAsset's awaiting row for `CardIcons.VectorGlyph`.

6. **The reach test (COMPONENT_MAP §4):** add rows for the parts this round moves (the dock and its parts, Settings' guide groups).
   Extend `tests/reachcard.js` only if it stays under 3 minutes a file; otherwise leave the guide half to P3.4b and say so.

7. **The ratchet.** Lower the counts with `--lower` by this round's share; they never go up. Report the four counts before and after,
   and the Unity lint's items.

8. **For the next Global Styles review (do not build):** write each finding with a recommendation in the report:
   - any new token or role this round needed;
   - any guide part whose approved value looks wrong on the new tokens;
   - anything the Ink cue (G18) changes that the developer should see.
9. **test9s, the mascot over the words (FULL after P3.3b2):**
   - The problem: test9s's `[0 px] … nothing over the words being told` was red in three runs out of three, with one state each time and a different state in each run:
     - `06 azu-card` (`azu-card_paper_compact_light-712`);
     - `08 focus-block-spotlight` (`focus-block-spotlight_ink_mini_light`, 962 px²).
   - The culprit was always `div.mascot.hop.lively`. test9s was green in the FULL before P3.3a.
   - Find the cause: P3.3a-b2's new block spacing and frames moving the words under the mascot's place, or a race in the mascot's placement (its hop, its `bob`, test9s's `settle`).
   - Fix the cause, not the test: the mascot's place rule must keep clear of the words.
   - If the test's settle is what is wrong, say why with the evidence.
   - Done when test9s passes three runs in a row on its own.

LOOK:
- Capture these in the four looks (Premium light and dark, Playful light and dark):
  - the dock at rest and open;
  - a beat with its bubble and chips;
  - the tour end;
  - the game layer;
  - ✦ and its menu;
  - Ask about the view;
  - the captions and the teleprompter;
  - the spotlight and the demo hand;
  - Settings with the guide's groups, at Text M and Text L;
  - the hero start button and the Guide block at Text S;
  - each G item: the page chips (G13), a scrolling chip row (G14), the top band (G15), a cue in Ink with its ring (G16, G18), a cue
    under Reduced (G17), the tiles loader in both options (G20), the segmented control at Text XL (G22), Premium's chosen segment in
    Clear and Quiet (G24).

  Put each beside its capture at the P3.3b2 commit (`71d08a3`), so the change shows.
- Judge each as a designer:
  - Does the guide read as one system with the card (call 7)?
  - Do the cues show without colour alone?
  - Is any change bigger than "today's look, tidied", apart from the approved G items?

TESTS (real input, each with `MUTATE=1`, which must turn the check red), in a new test file (or two, if one would run over 4
minutes):
- **[chips]:**
  - G13: the chosen page chip shows a ✓ and no dot, and a filter chip keeps its dot;
  - G14: an overflowing row has its edge fade.
  - MUTATE shows the dot again.
- **[fade]:**
  - G15: the top band's gradient ends on the card's ground, in both modes.
  - MUTATE points it at `--ts-top-fade`.
- **[cues]:**
  - G16: a cue's ring reads `--ts-tint-cue`;
  - G17: under Reduced, a cue does not loop;
  - G18: the hint tip is Ink and a status toast is Glass.
  - MUTATE makes the tip Glass.
- **[loaders]:**
  - G19: skeleton shapes are `--ts-hair`;
  - G20: Tiles switches between Azulejo and Plain;
  - G21: the done state is tonal with ✓ and its word.
  - MUTATE breaks one.
- **[segmented]:**
  - G22: at Text XL no segment breaks inside a word, and an overflowing group becomes a list;
  - G24: Premium's chosen segment has the control edge, at 3:1 or more in Clear, measured on the rendered pixel.
  - MUTATE narrows one segment.
- **[labels]:**
  - G23: group labels are capitals in Premium and sentence case in Playful, Settings included.
  - MUTATE forces capitals.
- **[dock]:** each dock part in WHAT 2 reads its tokens or is drawn by its registry part, in all four looks. MUTATE puts a literal back.
- **[settings-guide]:**
  - the guide's groups sit in their named slots, on the segmented control and the switch;
  - a real tap changes each one's value.
  - MUTATE removes a slot.
- **[floor]:** `.gstart` and `.gblock` are at least 13 at Text S (test11a). MUTATE writes 12 px.
- **[icons]:** this round's files hold no inline `<svg>` icon outside `uiIcon()`. MUTATE adds one.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.** FULL ran after P3.3b2:
  - self-test `bad=0`;
  - only the known reds, plus test9s (WHAT 9);
  - test10f and test9w were red under load and green alone;
  - test8t (a renamed row) and test10r (a mutation that missed on CRLF) were fixed in the tests before this round.
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words, 12 against
  11). This round touches the guide, so if test9i, test9l, test9p or test9q change, say whether the red is still the old one.
- **Shared ground** (the guide on every card, the theme), so the round closes on:
  1. the self-test over every walk, with `bad=0`;
  2. `node run_tests.js --core`;
  3. every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- THEME_MAP: call 25's tokens and roles, this round's literals done, the ThemeAsset additions with their Unity paths;
- COMPONENT_MAP: §4's new rows; §5 P3.4 split into P3.4a (done) and P3.4b (its exact list);
- PROTOTYPE_STRUCTURE: the new options and the Settings slots;
- DESIGN_REVIEW: the items this closes;
- STATE_MAP: if a new `D` field appears;
- README: the new test files;
- the plan tracker.

OUT OF SCOPE:
- P3.4b:
  - `guidance/*` (present, editor);
  - `mascot/*`;
  - `core/base.css`'s guide and Lab chrome rules;
  - `core/assets.js`, `card/page-open.js`, `card/effects.js`;
  - the reach test's guide half, if it does not fit here;
  - the ratchet at 0 and the build's refusal.
- `phone/sheet.css`'s wall markers (`.mk`, W's markers in P4).
- The one floating bar and the action bar (P4).
- The scope bar and "What a theme changes" (P3.5b).
- The quiz answers' markup, the block fonts as role classes, the audio's "1x" disc (P6).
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
- test counts;
- the ratchet's four counts before and after, and the Unity lint's items;
- capture paths with verdicts, and the click counts;
- the tests whose pinned values changed, with old and new values;
- any proposed index change;
- anything open, including any G item you could not build as approved, and why;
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


