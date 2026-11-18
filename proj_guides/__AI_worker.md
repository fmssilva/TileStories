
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


## `And now: Lab round -- merge P3.3b1 (the global styles and the blocks), proj_guides\_4.2_Lab_Merge_Plan.md`
GATE: Lab.

**P3.3b runs as two rounds.** COMPONENT_MAP §5's P3.3b row, plus the twelve approved Global Styles proposals (call 24), is too much for
one round:
- **P3.3b1 (this round): the global styles and the blocks.** The approved adjustments G1-G12 are built into the theme and the registry.
  Then the blocks, the elements, the hero, the block widgets and the picture viewer move onto them.
- **P3.3b2 (next): the card's states, cues and panels.** These are `card/states.*`, `card/hints.*`, the term popup and page, Settings,
  See it as, Who's exploring, Explore (`audiences/*`, `screen/*`), Fonts and UI icons (1.2), and the reach test's card half. P3.3b2
  uses the tokens this round adds.

**The Lab:** `proj_guides/_4.2_TileStories_Lab/lab_src`.
- **The two maps, read in full before you plan** (`.clinerules/00-process.md`, "Two maps before every plan"):
  - the structure: `PROTOTYPE_STRUCTURE.md` and the Lab's folders;
  - the Editor index: `lab_src/EDITOR_INDEX.md` (its latest version).
    - This round's nodes are **1.2 Design system** (the theme rows and the components) and **4.3 Blocks** (each kind's options, the
      element looks).
    - **4.1 Card** if the card gutter belongs there (see WHAT 2).
    - Read §0.1 too: the outline and its TODO lines.
- **Also read:**
  - `COMPONENT_MAP.md`: §5's P3.3a row (done) and P3.3b row; §6 decisions 1 and 7;
  - `THEME_MAP.md`, `DESIGN_REVIEW.md`, `README.md`, `STATE_MAP.md`;
  - the design system: `proj_guides/_4.1.7_App_Design_System.md` §2-§3 (the fixed rules, the Roundness and Shadows tables) and
    `_4.1.9b_Playful_Look_Spec.md`.
- **The approvals, read both in full:**
  - `_4.2_TileStories_Lab/design_review/global_styles.html`: G1-G12 and the Architect's scope calls, "Approved 2026-11-18: all 12 as
    recommended";
  - `_4.2_TileStories_Lab/design_review/p33b_audit.md`:
    - Part A: every literal in scope, with its file:line and its nearest token;
    - Part B: the reasoning behind each G;
    - its open questions, now answered by the page.
  - **The audit's line numbers predate P3.3a.** P3.3a moved the chrome, so re-derive every line before you edit it. If a value the
    audit lists is already gone, skip it.
- **Your plan names, for each new or moved piece,** its folder and its index node. If something does not fit the index, write the
  proposed index change, with why, in the plan and the final report. Do not edit `EDITOR_INDEX.md` yourself: the Architect owns it.

**Plan calls that apply:** `_4.2_Lab_Merge_Plan.md` §5:
- call 7: W's design wins for components;
- call 9: the metrics;
- call 15: the P3 theme gate;
- call 17: the component gate, including F3, F18, F19, F20 and F27;
- call 22: the P3.2 approvals, including R3 and N1;
- **call 24: the merge improves the global styles; G1-G12 approved.**

A value approved in calls 9, 15, 17 or 22 changes only with the developer's yes. G4's Compact 6 → 4 is approved.

**Setup:**
- `npm install` is done. `python build.py` must show every check at 0.
- No git writes, including no `git stash`: the Architect reviews and commits.

REQUIRED READING:
- `proj_guides/skills/Feature_Prototyping.md` step 3 and step 5.
- `.clinerules/00-process.md` Shared Core Rules: no shims, no aliases.
  - A token that only renames another (`--old: var(--new)`) is an alias: change the readers.
  - `--ts-control-edge` and `--ts-radius-card` are roles that an Editor option resolves, so they are allowed. Say in each token's note
    why it is a role.
- `.clinerules/30-ui-content.md`.

WORKER MODEL: Opus + effort High. Shared ground: every card the visitor sees, `core/theme.js`, `card/*.css`, `core/base.css`, the
self-test walks.

SUBAGENTS: read-only audits only (Sonnet). Useful ones:
1. re-derive Part A's table against today's files (after P3.3a);
2. list every test that pins a block's literal (colour, size, radius, duration) or a block class this round renames;
3. measure the seven dense widgets of G3 at Text size L, before you plan.

WHAT (acceptance):

1. **The global styles, built as approved (call 24).** Each item goes into `core/theme.js` tokens or a `src/components/` part, in all
   four looks:
   - Premium light and dark;
   - Playful light and dark, through the theme's own mechanism.

   Each also gets an entry in "Additions for the ThemeAsset" with its Unity path (the page's "Unity" line). The items:
   - **G1 Media frame:** a registry part.
     - It carries one radius token, the `--ts-video-letterbox` ground and the `--ts-picture-dim` overlay (call 17 F27: 0 in light,
       black at 8 % in dark).
     - Its options: Dim Off / **Standard**, Shape **Rounded** / Arch (Unity: a mask sprite), Bleed **Off** / On, and a caption.
     - It has its Playful frame, its demo and its reach entry, like P3.2's parts.
     - The video poster's `opacity:.85` goes.
     - The hero keeps its own shade (F27).
   - **G2 Control edges:**
     - `--ts-control-edge`, a role resolved by the Editor option "Control edges": **Clear** (`--ts-line`) / Quiet (`--ts-hair`, today's
       look).
     - It is the border colour of every control whose edge is its only outline: answer, option, choice, segmented, and **W's chip**.
     - `--ts-hair` stays for dividers and panel rims.
     - The 48 pt targets come from the registry's parts (no new token).
   - **G3 Type:**
     - every block size snaps to the theme's sizes, and the font is written through the type roles;
     - add **Stat 34**, **Ornament 64** and the role **Label caps** (13, bold, tracked with `--ts-open-eyebrow-tracking`);
     - no half-pixel sizes; nothing under 13;
     - drop every `calc(…*var(--ts-text-step))` on a size that becomes a token (the theme already applies the step).
   - **G4 Spacing:**
     - snap to the 4 pt steps (no jump over 2 px);
     - add the card metric `--ts-card-gutter` 20, with **16 in Compact**;
     - Compact's small step goes **6 → 4**;
     - no new space step (call 15 B1).
   - **G5 Radii:**
     - snap: 14 and 10 → m; 8 and 6 → s; pills → `--ts-pill-radius`; 32 pt chips → `--ts-chip-radius`; no 999 px;
     - `--ts-radius-card` is a role resolved by the Editor option "Block cards": **Medium** (today's look) / Large (20, the spec's
       Roundness table);
     - **delete the Roundness overrides** in `card/controls.css` (the `!important` 4 px and 24 px rules) once the blocks read the
       tokens;
     - check that the Roundness knob reaches every block.
   - **G6 Shadows:**
     - three recipes: floating (elevation 1), raised (2) and overlay (3), on the elevation colours;
     - a **halo ring** (width `--ts-chosen-border`; accent or `--ts-on-scrim`) and a **text halo** (with `--ts-text-halo`);
     - every block shadow takes the nearest;
     - the design system's "Shadows" option (Off / **Standard** / Strong) picks the set;
     - the geometry is Lab-only data (Unity: tinted 9-slice sprites; no offsets in the ThemeAsset);
     - dark panels keep "no shadow".
   - **G7 Motion:**
     - add `--ts-duration-pulse` 1.8 s, `--ts-duration-drift` 26 s and `--ts-ease-in-out` (ease-in-out-cubic, a USS keyword);
     - the entrance curve `cubic-bezier(.2,.8,.2,1)` maps to `--ts-ease`;
     - the loops keep obeying Calm and Reduced; say so in the tokens' notes;
     - 120 / 220 / 360 / 500 ms and fade 200 stay.
   - **G8 Tints:**
     - three steps, faint 7 %, wash 14 % and ring 30 %, each usable with `--fam` or `--ts-accent`; they replace the eight percentages;
     - Unity: a C# `FamilyTint(family, step)`. Name it in the ThemeAsset additions.
   - **G9:** `--ts-on-scrim-3` #BDB6AA, the same in both modes, for the viewer's and player's credit and counter.
   - **G10:** a Panel inside a card is flat by default (elevation None, the second surface). Raised stays an option.
   - **G11:**
     - Sources: Verified takes the accent badge (F18) and Draft the soft badge (F19);
     - the Knowledge Check's wrong answer always shows ✗ (R3), and the right one shows ✓;
     - nothing is marked by colour alone.
   - **G12:**
     - borders are 1 px (hairline) or 2 px (chosen); B's 1.5 px goes;
     - the duplicates are deleted;
     - the Family ornament is P3.3b2's (it lives in `audiences.css`).

2. **Each new option gets an Editor row, born on its index node.**
   - In 1.2 Design system:
     - the theme's rows: Control edges, Block cards, Shadows, the new type roles, the motion additions, the tint steps, `--ts-on-scrim-3`;
     - the components' rows: Media frame, the Panel's flat default, the chip's edge.
   - In 4.3 Blocks: a kind's own options, if one changes.
   - `--ts-card-gutter` is card-only. Place it by the ownership rule: 4.1 Card (Card layout), or 1.2's spacing. Say which, and why.
   - A reference row, never a second switch, where a value lives elsewhere.
   - Count the clicks to each new row from a fresh tab.

3. **The blocks onto the global styles.** These files and parts carry no colour, size, radius, shadow, duration or curve of their own
   after this round (decision 7: the nearest token; Part A gives each one):
   - `card/blocks.css`, `card/card-base.css`, `card/elements.css`, `card/hero.css`;
   - `core/base.css`'s elements and its motion and effect demos (about lines 109-213 before P3.3a);
   - the block kinds' JS (`card/blocks.js`, `card/elements.js`);
   - every interactive widget (Before and After, Hotspot, Turntable, Panorama, Animation, Flip, Hold, Deck, Scroll story, Tilt,
     Choice, Audio, Knowledge Check);
   - **the hero's own rules** and **the block's own title and text** (`.bprev .bt`, `h3`, `p`), per the scope calls;
   - **the picture viewer and the video player** (G1, G9);
   - every block picture, drawn by the Media frame (the 20 places in Part A6, including the inline `<img>` in `blocks.js`).

   Also:
   - **The Today Map's drawn water** is authored art: keep its colours and give its label the 13 floor. The swatch element's five
     sample colours are content, not styling.
   - **The demo cards** ("Demo Components") are Lab pages, developer-only since P3.3a. Mark them Lab-only so the ratchet leaves them out
     (say how); tokenise them only where it is cheap.

4. **The seven dense widgets get their layout pass (G3).** They are the Status scale's five cells, the viewer's counter (it becomes
   Progress dots, COMPONENT_MAP §2.1 row 16), the Hold ring's label, and the small chips in `card-base.css`. At 13 pt and at Text size L
   none clips or overflows; each wraps or takes a second line.

5. **The ratchet.**
   - Fix its two false matches in `tools/theme_ratchet.py`:
     - the duration regex reads years and decades like `1580s` as durations;
     - the colour regex reads `#fade`.
   - Exempt the swatches' sample colours as data.
   - Lower the counts with `--lower`. It goes down by the blocks' share (the audit expects about 90+ colours, 40+ sizes under 13 and
     20+ durations, plus the 14 false matches) and never up.
   - Report the four counts before and after.

6. **Tests that pin a block's old value are updated** (scope call), each named in the report with the old and new value.

7. **The metrics follow COMPONENT_MAP §6 decision 1:** W's where a fixed rule applies (13 pt minimum, the 48 target), `CardTokens.uss`
   elsewhere.

8. **Carry-overs:**
   - if you edit `core/theme.js` and call 22's `awaiting` flags are still there, drop them;
   - the Premium dark bubble tail hairline stays for P3.4 (the dock).
   - P3.3a's card-only parts (`components/card.js`) keep their homes at 4.1, 4.2 and 4.6, with reference rows in 1.2 (index
     v2.3.2). If a G item changes one of them (G2's edge on the page chips, G5's radii), change it in the component, not in the card.

9. **For the next Global Styles review (do not build; write each with a recommendation in the report):**
   - The selected page chip shows a ✓ and the section's dot: two marks for one state.
   - With 48 pt chips, a page's fourth chip is cut at the edge, and nothing says the row scrolls.
   - The card's top band fades into `--ts-sheet-open`, not `--ts-top-fade`, because the dark `--ts-top-fade` is darker than the card.
     Should the theme have one "fade to the card" role?

LOOK:
- Capture a card with the most block kinds at Full in the four looks (Premium light and dark, Playful light and dark), plus:
  - the block page of a picture block;
  - the viewer;
  - a Knowledge Check with one right and one wrong answer;
  - Sources;
  - the Status scale at Text size L.

  Put each beside its capture at the P3.3a commit (`cea2c2d`), so the change shows.
- Judge each as a designer:
  - Does every block read as one system with the chrome (call 7)?
  - Do the pictures share one frame, and do they dim in dark?
  - Do the answer buttons show their edge (Clear) and look like 48 pt targets?
  - Does Playful show its frames?
  - Is any change bigger than "today's look, tidied", apart from the approved visible changes: G11's badges and ✓ ✗, the entrance
    curve, the poster's dim, Compact's step?
- Switch Control edges, Block cards, Shadows, Text size and Density, and capture one block in each. Each knob must now reach every
  block.

TESTS (real input, each with `MUTATE=1`), in a new test file:
- **[tokens]:** each G1-G12 token and role exists, in all four looks, with its approved value, and resolves through its Editor option.
  MUTATE changes one value, and the check must go red.
- **[media]:** every block picture is drawn by the Media frame. The dim is 0 in light and F27's value in dark. Arch and Bleed work.
  MUTATE gives one picture its own radius back, and the check must go red.
- **[edge]:**
  - every answer, option, choice, segmented and chip uses `--ts-control-edge`;
  - in Clear the edge is at least 3 to 1 against its ground, measured on the rendered pixel in all four looks;
  - Quiet switches it back.

  MUTATE puts `--ts-hair` back on one, and the check must go red.
- **[floor]:** no font size under 13 and no half-pixel size in this round's files, rendered at Text size S. MUTATE writes 12 px, and
  the check must go red.
- **[knobs]:** Density Compact reaches block padding and the gutter (16). Roundness and Block cards reach every block radius. Shadows
  Off removes block shadows. MUTATE breaks one block's link to a knob, and the check must go red.
- **[status]:** Verified has the accent badge, Draft the soft badge, and the wrong answer shows ✗ with its colour. MUTATE removes the ✗,
  and the check must go red.
- **[dense]:** the seven widgets do not clip or overflow at Text size L in the four looks. MUTATE narrows one, and the check must go
  red.

TEST PLAN:
- **Check the power state first: the PC must be on mains.** If it is on battery, stop the timing checks and say so.
- **No FULL run this round.**
- **Known reds, not yours unless you touch them:** test9i (4), test9l (3), test9p (1), test9q (2), test8h (s5states words).
- **Shared ground** (every card, the theme), so the round closes on:
  1. the self-test over every walk, with `bad=0` (update its baselines once if the blocks change what it walks, and say so);
  2. `node run_tests.js --core`;
  3. every test file you edited that is not in the core set, rerun alone, one at a time.

  A timing check that fails once is rerun alone before it is called red.

DOCS:
- THEME_MAP: the new tokens and roles, the blocks' literals done, the ThemeAsset additions with their Unity paths;
- COMPONENT_MAP: §2 the Media frame; §5 P3.3b1 done, and P3.3b2's list exact;
- PROTOTYPE_STRUCTURE: the Media frame's rows;
- DESIGN_REVIEW: the items this closes;
- STATE_MAP: if a new `D.theme` or `D.card` field appears;
- README: if the baselines change;
- the plan tracker.

OUT OF SCOPE:
- P3.3b2:
  - `card/states.*` and `card/hints.*`;
  - the term popup and page, including moving their CSS out of `editor/texts.css`;
  - Settings (`.vset`, `phone/settings.js`; where a rule is shared with Contents, leave it);
  - See it as, Who's exploring and the Family ornament (`audiences/*`);
  - Explore (`screen/*`);
  - Fonts and UI icons;
  - the reach test's card half;
- the dock and the guide's panels (P3.4);
- the one floating bar and the action bar (P4);
- the scope bar (P3.5b);
- Unity.

Stop when:
- the seven tests and their mutations pass;
- the self-test is `bad=0`;
- CORE and the reruns are green;
- the ratchet is lowered;
- the captures are judged;
- the docs are updated.

Final report:
- STEP 1's plan (short) and the learning summaries;
- changes by area;
- test counts;
- the ratchet's four counts before and after;
- capture paths with verdicts, and the click counts;
- the tests whose pinned values changed, with old and new values;
- any proposed index change;
- anything open, including any G item you could not build as approved, and why;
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


