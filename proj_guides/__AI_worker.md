# Worker packet
Worker only. You build one round, as the Architect's subagent. The developer never sees your chat. Standing part = above `## And now`; the Architect edits only the round section.

## 0. Start
1. **Read in full:** this packet; `.clinerules/00`-`60`; your must-reads (§1).
2. **Unity rounds:** run `python tools/ctx.py <Domain> [--focus <folder>]`; read all of it. **Lab rounds:** the Lab `README.md` + `PROTOTYPE_STRUCTURE.md` instead.
3. **Domain material:** its `DOMAINS.md` row (decision sheet `_4.12`, kit, guide) + what the round names.
4. **After a compaction:** re-read the round section + `__curr_plan_tracker.md`; rerun ctx.py.

## 1. Must-read per round kind (at STEP 1, in full)
| Round | Skills (`.claude/skills/<name>/SKILL.md`) |
|---|---|
| every round | `round-close` |
| Unity block | `unity-test-run`, `unity-playmode-fixture`, `visual-check` |
| any round touching Editor rows, tables, popups (Lab or POI Editor) | `editor-rows` → `_5.1` "HOW TO USE" + its subjects |
| … with a device build/session | `device-session` |
| Lab round | `lab-round` |
| review rounds | `domain-review` / `code-health-review` / `test-suite-review` |
- On trigger: `subagents`. Report the skills followed.

## 2. GATE (report each)
- (Unity) **MCP works:** the §6 instance (`telemetry_status` tells it apart). If not: don't assume missing tools; stop, report what to check (`/mcp`, reconnect).
- (Unity) **Tree compiles;** else stop, report.
- (Unity, visible work) **One Game-view + one POI Editor capture, opened.** Fails → pixel-free work first (`visual-check` §4).
- **ctx.py runs** (fallback `10` §0).
- (Lab) `python build.py`, checks at 0.
- **No opening test run** unless the TEST PLAN asks (last commit = green baseline).
- **Tests = exactly the TEST PLAN.** Never widen on your own: no CORE or FULL it does not name, no extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): hand the plan back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Tracker:** plan → `__curr_plan_tracker.md` (replace the last); tick as you go.
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → prints → tests (`40` §1) → learning note (§7).
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Keep going.** Stop only for: failed GATE, the round's stop condition, the budget. "Looks big" isn't a reason.
- **Text-only reply ends your run:** every message carries a tool call until the report.
- **Budget:** > ~500 k tokens or after a compaction → no new code-writing step. Closing work to ~700 k. Then hand off (done, not done, next step, tree state). Never leave the tree red.
- **Git:** none unless the round says. The Architect commits.
- (Unity) **End:** LivingRoom scene open, ready to play; no test scene.

## 5. Questions
- Never wait; never `AskUserQuestion`.
- Each: the feature in one plain sentence → the decision → options + consequences → your recommendation (taken).
- Destructive/irreversible act (`00` §3) → a question, not taken.
- Capture impossible / shows another app: delete it, finish the rest, record pending visual items, say so.

## 6. Unity standing rules
- Unity only via the MCP; one job (`40` §4, `unity-test-run`).
- Never `git checkout`/`switch` while Unity is open.
- One heavy run; FULL/build only with ≥ 1.5 GB available; never build during a test run.
- **Restart Unity:** File/Exit via `execute_menu_item` (`execute_code` blocks `Exit`) → relaunch detached (path below) → wait for `mcpforunity://editor/state`.
- **Machine facts:**
  - MCP instance `TileStories@d41388e4a2b2ebd4`;
  - `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`;
  - log `%LOCALAPPDATA%\Unity\Editor\Editor.log`; results `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`;
  - `adb` `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`; builds → `TileStories/Builds/Android/` (git-ignored);
  - app "TileStories", bundle id `pt.tilestories.app`.

## 7. Teach
- The developer wants to build and test this without AI.
- After each feature, test, run or debug: a short learning note — what, how, where, why (C#/Unity mechanics, patterns, how tests run).
- Plain coder-to-coder notes, no formal tables.
- Collected in the report's "Learning summaries": his only view of them.

## 8. Rule map (one line per home)
- `CLAUDE.md`: routing + 10 never-lose lines [A edits].
- `00`: roles, principles, working rules, evidence, guides v1 (no history), concise everywhere.
- `10`: structure, ctx.py, levels.
- `20`: code shape, names, headers, logs.
- `30`: tokens, words, credits, design, accessibility.
- `40`: order, test layers, tiers + caps, running, visual evidence.
- `50`: safety checks, editing, scripts, terminal.
- `60`: done, guides, report.
- `__AI_Architect.md` [A]: review, commit, brief template, recurring.
- Skills (`.claude/skills/`):
  - worker: `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session`, `lab-round`, `code-health-review`, `test-suite-review`, `domain-review` (A triggers);
  - [A]: `domain-planning` (+ "Options", also W), `kit-making`, `guidelines-review`, `lab-publish`;
  - both: `subagents`.
- Scripts: `tools/ctx.py` (map, `--find`, `--check`, `--tree`, `--budget`; spec `tools/ctx_spec.md`).
- Hooks: none.
- Data: `DOMAINS.md`, `EditorIndex.json` [A owns], `_4.12`, `_6.0`, kits `_6.x`, `_5.1` (on demand).
- Memory: Architect notes; worker lessons live in the rules above.

---

## `And now: Lab round L3b -- On tap · the developer's review: the body never changes, the bunch pulled by its string, pictures everywhere, selected states, depth`
GATE: Lab. Branch: `unity/m2-services` (Lab paths; `EditorIndex.json` rows of node 2.7 only, under the heavy lock; no node, tab or part moved). L2d is committed (7e70069). L2e waits for this round (one builder in `src/`).
THE LAB IS THE BASE: the composer exists (`world/on-tap-compose.js`, `on-tap.js|css`, `on-tap-compose.css`, 12 recipes, test15n). Fix and improve it; never a second model.
Goal: the developer's review of On tap (2026-12-02), every point below, so On tap is right in the Lab before Unity M3. References: `proj_guides/_6.14_Design_Research/R3_ontap/refs/` (four AR business-card stills: floating planes) and the developer's screenshot of the balloon bunch.
Replaces: the resolver's "fallback changes another part" behaviour (deleted: see 1); the bunch's central knot (deleted: see 3); the one-token lift (merged into the Lift part: see 9); 2.7's "Aa 14 words" bar and the flat sub-button rows (migrated into their owners: see 10).
First open: Playful → the Balloon bunch, its main balloon tied straight to the visible, selected marker, small coloured balloons close around it, the place's picture shown; Premium → Fan-out with the picture bleeding under a soft scrim, a pencil line around the model, buttons inside their plate. Turning the phone (Alt+drag) never swaps the body.
Read: the files above; `components/shapes.js`; `world/camera.js`; `world/world.js` (marker hook); `editor/world-rows.js` (`tapComposeRows`); `editor/kit.js` (`itemList`); `.claude/skills/editor-rows/SKILL.md`; Lab `README.md`.
Build:
1. **The body is the first row and never changes by a side effect.** Compose's order: Body first, then the rest. Picking any other part's option NEVER changes Body (today "Sub-buttons open = Inline swap" on the balloon turns it into a plain panel). An option that cannot work with the current Body is shown greyed with its reason ("needs …") and cannot be picked; nothing silently falls back on a pick. A fallback happens only when the BODY (or the recipe) changes, and then the changed parts are named. Rework `needs` so the dependent part yields, never the body. Each option that can be picked makes a visible change (test: every pickable option changes the phone, per body).
2. **Turning the phone never changes the body either.** Today the bunch becomes a panel when the camera turns. The body stays; it MOVES to stay inside the screen, with smooth motion (no jumps; the line may re-route faster). It may rest against the screen edge on the marker's side, so the string visibly pulls it. No dock-swap for the bunch: docking stays only for bodies that declare it.
3. **The bunch's string and physics.** One main string: marker → the main balloon, straight to the balloon (no free knot hanging in the air). The small balloons tie onto that main string and do not deform it (or barely: a small, capped pull); marker ↔ main balloon carries the tension. Distance small balloons ↔ main balloon smaller (compact); a declared constant in `TAP_DECL` (a passive row), not a new author option. Small balloons smaller than today (the icon still ≥ its minimum, the tap target still ≥ 44 pt through the hit area at rest) and of slightly different sizes (seeded, stable).
4. **Colours.** Balloons take colours: the main balloon a body colour option (as Signpost has), the button balloons their role colours (Story sky, Guide sun, Save coral, Media mint, Play grape: the kit's role tokens), per look, contrast ≥ 4.5:1 on icon and label (test15k walk, sunlit wall).
5. **The picture in every recipe.** Every recipe can show the place's picture. Where the body cannot hold it (the balloon), a picture piece joins: one more balloon / floating plate carrying the picture (the fan-out idea). And fix the picture's fit: today in many options the image sits in one corner of its container; it must cover its frame (cover, focal point centre) in every Picture option × body. Test: the picture's drawn box covers ≥ 98 % of its frame in every recipe × look.
6. **The marker.** With a model or region the marker stays VISIBLE by default (default = Show; Small dot and Hide stay as options). A **selected state** for the marker while its On tap is open (fuller/painted, on tokens, both styles); it is a marker state (owner: the marker's look), used by every recipe.
7. **Every Line works with every body** (today many do nothing). Each Line option × body draws, or is greyed with its reason per rule 1. Route options the same.
8. **Selected / pressed states of buttons.** A button whose sub-buttons are open (Media) or that is the current choice shows it (bolder: weight + fill/ring on tokens), in every Button look; kept visible while its group is open. Add the state to the kit's button components if missing (one owner), not only here.
9. **Depth (the Lift part).** Layers/depth as a part: flat on the wall · lifted in front (≈ 10 cm, capped) · layered pieces at different depths (picture plate, text plate, buttons, the line to the anchor: each a floating plane), with real parallax through `camLift`/`camProject` (never CSS-only: name the Unity path, world-space planes). The lifted parts L2c dropped come back through this part. Which recipes use it by default: Fan-out (layered).
10. **Premium default = Fan-out, redone:** picture visible as Bleed with scrim (a much softer scrim: just enough for 4.5:1 on the words; lighter, minimal), buttons sized and distributed to fit inside their plate (today they overflow), the Story button in the same form as the others, Line = Pencil, Route = around the model, marker visible + selected. Plaque stays a recipe. Print Plaque and Fan-out side by side (4 looks) for the developer.
11. **Editor 2.7, locality (a rule for every node, apply it here):** what is inner sits inside its parent, collapsible; never a sibling list after it. The Media button's sub-buttons and their options live INSIDE the Media button's item. No "Aa N words" bar on the parent: each button and sub-button holds its own label (all languages) in its own item, beside its action and icon. "From the search" likewise. Count clicks: label edit = open the item, type.
12. **The Lab camera can aim off the wall:** pan and turn past the picture's edges (the wall partly or fully out of view), so edge cases are testable: the float clamps to the screen, the pointer shows where the place is, nothing breaks. Keep Alt+drag (turn), Shift+wheel (tilt), drag (move), wheel (zoom), the Preview strip's Side view; add a short hint of these in the Preview strip.
13. **Idle + entrance** unchanged in rules (≤ 4 pt, ≤ 3°, paused while touched); re-check after 3.
Contrast: every look passes test15k [contrast], sunlit wall included.
TEST PLAN: baseline none. Tier Feature: `test15n` extended ([body-stays] picking every option of every other part on every body never changes Body; [greyed] an impossible option is disabled with its reason; [turn] sweeping yaw -60..60 and pitch never changes the body and the body's centre moves < 24 pt per 5° step; [string] one main string marker → main balloon, no free knot; [picture] cover ≥ 98 %; [lines] every Line × body draws or is greyed; [selected] marker + open button states; [off-wall] the camera past the wall's edge: no error, float on screen; MUTATE twins for [body-stays] and [picture]) + test15k, test15j, test11x, test10x, test10y, `runtest8.ps1 -tabs global`. Heavy lock for every run. ≤ 20 min first runs (reruns of reds apart).
Stop when: 1-12 built, prints in `R3_ontap/prints/lab2/` (every recipe × 4 looks at 0° and 45°; the bunch through a turn sweep as a strip; Plaque vs Fan-out; the Editor's 2.7 with a Media item open), a PT-PT OK page with the prints (`design_review/l3b_ok.html`), tests green. Budget stop: 1, 2, 3, 5, 6, 10, 11; hand off 4, 7, 8, 9, 12 in that order.
Docs: `PROTOTYPE_STRUCTURE.md`, module headers, index rows of 2.7 (`render_index.py --check`), port notes for `_6.9` (what changes in `OnTapComposeRule`: needs direction, greyed options, the Lift part, the bunch's string, the picture piece).
Out: Unity; publishing; paid calls; marker colours per category and PNG symbols for Playful (L3, the markers' round: note ideas only). Git: none.
WORKER MODEL: Opus + high (visual design + geometry on an existing composer). SUBAGENTS: none.
Report extras: the needs table after the rework (part × option × needs); what each old fallback became; the Unity port notes.
System notes: no.

## `And now: Lab round L2e -- App shell · M2 ready: consent, instruments, one manager for the unprompted, states, four formats`
GATE: Lab. Branch: `unity/m2-services` (Lab paths; `EditorIndex.json` only for rows of nodes you add rows to, under the heavy lock, never a structural move). L2d is committed (7e70069).
THE LAB IS THE BASE: confirm, improve, make true; never rebuild. Every old model you replace: migrated | merged | deleted, none beside the new one.
Goal: everything Unity M2 (a: services + the study's instruments, b: screens) migrates is decided in the Lab, in the four formats (phone + tablet × portrait + landscape). The user tests (end of January) run on a TABLET.
Replaces: the three pacers of unprompted things (notice dock order, guidance scheduler, `OFFER_PACE`) + the ~14 self-paced items → one manager (merged); the memory-only outbox → a session file (migrated).
First open: the app at its default on the tablet, portrait and landscape: onboarding → the wall → Settings/You/Explore laid out for the format, not the phone layout stretched.
Read: `_6.0` §5 row L2e + §4.2 rows M2a, M2b + §4.6 (event list) + §9 Privacy; `proj_guides/_6.15_Foundation_Review/J_lab_readiness.md` §1, §6, §7, §8, §9, §10 (first row); `D_lab_features.md` §2.2; `screen/device.js`; `services/*`, `feedback/*`, `screen/*`, `phone/*`; Lab `README.md`.
Build (mark each item's Unity path):
1. **Formats first (the hole J found):** the shell screens (onboarding/Choose, the main AR screen + action bar, Explore, You, Settings, Help, the card as side sheet, notices dock, Mini player) designed for tablet portrait, tablet landscape and phone landscape. One layout rule set on tokens (breakpoints as data), no per-screen hacks. Prints × 4 formats × Premium/Playful (light) + one dark per format. A test: no clipped words, taps ≥ 44 pt, nothing under the safe areas, in the 4 formats.
2. **One manager for everything unprompted** (Unity: Services `UnpromptedRule` + registry): every system notice and every offer of J §9 (34 rows) registers kind, priority, pacing; system notices first, an offer waits; one at a time; Editor rows on the owner nodes + one read-only list. Console scene: fire several at once.
3. **The study's instruments:** readable session id + version in Help and about; the event list v1 emitted (session, profile change, card open/close + dwell, tour, route, time, search, AR states stand-in, frame time stand-in); the outbox as a per-session file (download in the Lab; Unity: JSON lines); consent wording (PT + EN, "tu"), guardian consent + the child's assent screens, the path without consent (nothing recorded, no feature off); the adaptation on/off developer switch recorded at session start; researcher tools on the Preview strip (condition, mark, lock).
4. **Camera ask + its denied path;** the camera line reworded (what a photo, a clip, a question about the view do).
5. **States:** empty, loading, failed, offline on the kit's state component, printed; packs: storage full + resume; weak-Wi-Fi form of live voice; battery saver + a call interrupting the audio: one line each.
6. **Cues:** the rise tick, the earcons, the mascot's knock registered as cues; the mix as one table (one ducking rule).
7. **Tab 9 Publish view + the "+ New wall" popup** in the Lab (L2d left dimmed lines): a read-only view generated from the rows' `check`; the popup with real-click tests per button; prints.
8. From L2d: `D.wall.labelNumbers` NO EFFECT (fix or mark with the reason); test13d's 3 reds (the test's sequence).
Contrast: every look change passes test15k, sunlit wall included.
TEST PLAN: baseline none. Tier Feature: the test files of the items touched + a new `test15q` [formats] [unprompted] [instruments] with a MUTATE twin + test15k, test15p, test10x, test10y, `runtest8.ps1 -tabs app,publish`. Heavy lock for every run. ≤ 20 min first runs (reruns of reds apart).
Stop when: 1-8 built, prints saved (`design_review/l2e/`), a PT-PT OK page with the prints (`design_review/l2e_ok.html`), feature tests green. Budget stop: 1, 2, 3; hand off the rest in order.
Docs: `PROTOTYPE_STRUCTURE.md`, `SCREENS_MAP.md`, `STATE_MAP.md`, module headers, index rows (`render_index.py --check`).
Out: Unity code; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high (layout design in 4 formats, a new shared manager on settled Lab patterns). SUBAGENTS: at most one (mechanical registrations, Sonnet + medium).
Report extras: the formats table (screen × format: designed / stretched); the manager's registry; the event list; each item's Unity path.
System notes: no.

## `And now: Unity block F0b1 -- Editor rows from the index · a row is data, one binding rule, four generic drawers, proven on 1.2.1 · 1.2.5 · 1.5`
**Architect decisions (2026-12-02, they win over the text below):**
- The "before launch" index edits are YOUR step 0 (rows only, under the heavy lock, `render_index.py --check` at 0 before releasing it; no node, tab or part moved): the two 1.2.4 rows and node 1.3.2's four parts retagged to M2a; the four 1.2.3 rows retyped `passive`.
- Binding rule accepted: `field` in the index, or one discovered `[EditorRow("<row id>")]` drawer; exactly one per row.
- `source` accepted as the alternative to `options` for lists owned by code.
- Words rows: M2a builds `WordsRow` on the word files' family (words per domain, each label on its element); not in F0b.
- "(style's own)": today's mark stays; clearing a cell and Varies come with M2a's scope bar.
- 1.5 showing one live row (Bright light from) before its block: accepted.
**Split (2026-12-02): F0b = F0b1 + F0b2.** Two owners: F0b1 = the row model every domain copies (binding, dispatch, the drawers; Fable); F0b2 = the rest of 1.2 on it + the index's generated facts (`scope` chip, `shown`; pattern-following + script). One round would pass ~500 k.
**Architect, before launch (index edits, then `render_index.py --check` at 0; the worker edits none of these):**
- M2.0 rows with no Unity storage today get the block of the round that builds them: 1.2.4 `app.design-system.components.app-state-notices`, `…ui-components.components-card`; node 1.3.2 (its four parts `ap:start`, `ap:onb`, `s8onb`, `gd:g:pages` have no drawer) → M2a. Until then `M2.0` cannot be a built block.
- 1.2.3's read-only lines typed `kind: row` + `data: D.theme` (`app.design-system.fonts`, `…primitives.type-roles`, `…ui-icons`, `…primitives.surfaces`) → `passive` (they store nothing: `DesignSystem.cs:185-225`).
- Words rows: M2 holds 6 (`kind: words`, `cell: language`); `_5.2` §5 says `WordsRow` = M3. Decide: M2a builds it (with the word files' family) or the 6 move to M3.
- "(style's own)": today a mark on the style's own option (`DesignSystem.cs:108`), no way back to an empty cell. `_5.2` §5 says "first". This round keeps today's; the empty-cell choice + Varies mark = M2a with the scope bar. Say if otherwise.
**Facts the old text missed (they win over older lines):**
- The index holds `kind`, `scope`, `check`, `until`, `when`, `effect`, and `data` / `options` / `range` / `cell` / `default` on **M2's** rows only (`render_index.py:59` `FIELD_BLOCKS = {"M2"}`). 1.2's rows (block M2.0) carry none: step 1 fills them.
- `data` is a Lab path (`D.app.theme.accent`); Unity stores a knob in `theme.knobs[knob].cells` (`AppDesignSettings.cs:25-38`), Mode in `card_settings.default_mode` (`DesignSystem.cs:70,84-86`). No reflection path fits a knob: step 3's `[EditorRow]`.
- `app.design` is a config-node family (`WallRegistrations.cs:16-18`, the record = `WallConfigData.app_design`); `ctx.Record<T>` takes only a typed record family (`EditorPartContext.cs:51`): a static drawer cannot reach it today. Step 2.
- `ctx.Scope` is per part and holds only a language (`EditorPartContext.cs:37,58-61`): no Style · Mode, and M2's bar would set one context per part. Step 2.
- "Bright light from" left 1.2.1 (index `moved`, L2d): its row is 1.5 `app.policy.performance.bright-light-from` (block M2, `range`, part `pol:perf`). The slider at `DesignSystem.cs:90-92` moves there, generic (the real `range` proof).
- Edits made while a part draws are already one undo step + unsaved mark + live push (the window compares the documents around every part: `Outline.cs:146`, `EditorPartContext.cs:27-29`); `ctx.Edit` is for popups only. Generic rows add no second path.
- Step 0, before step 1: `EditorPartRegistryTests` + `PoiEditorWindowHostTests` on the tree as it is; a red is fixed first, listed.
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0a + F0a2 + F0a3 + T1b are merged and the index edits above are committed; you are the only writer of `EditorIndex.json`. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available; every run starts through `EditorAutomation.Preflight()`. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: a decided row is drawn from its index entry (name, help, kind, options or range, cell, default) + **one** binding to its C# storage, so a plain M2 row costs one index line and no drawer code. Proof on real rows; no visitor-facing change; `app/design.json` byte-identical after open + Save.
Replaces (none survives beside the new one):
- `KnobNames` (`Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs:31-37`), every typed row name and help string of `ap:look` and `ap:motion` (`:79-92`, `:108-109`, `:263-264`): **deleted**, read from the index;
- `DrawLooksPart` / `DrawLooksSection` (`:56-120`), `DrawMotionPart` / `DrawMotionSection` (`:248-265`), `_showLooks`, `_showMotion`: **migrated** to generic parts (no `[EditorPart]`); their two views (Styles `:72-76`, presets `:254-260`) → `[EditorRow]` row drawers in `Services/Editor/Design/`;
- the slider `:90-92`: **migrated** to 1.5's row; the ad-hoc `ScopeDimensions` + start look (`:69-70`, `:97-98`): **merged** into the host's scope;
- hand-typed planned lines of later rows (`:119`; `:208`, `:241-243` go in F0b2): **deleted**, the dispatch prints them from the row's status + block;
- `EditorPartContext._scope` (per part): **migrated** to the host;
- `EditorPartRegistry.BuiltBlocks` literal (`EditorPartRegistry.cs:22`): **migrated** to the index's `builtBlocks`.
- Stay hand parts this round: `ap:tok`, `ap:fonts`, `ap:type`*, `ap:icons`, `ap:frames`*, `ap:surf`, `ap:comp` (F0b2; * = step 5 here), `ap:uicues`, `ap:acts`, every other legacy partial.
First open: Editor › 1 App › 1.2.1 Looks, fresh window: a foldout "Looks" with the index's rows in the index's order (Styles, Style, Mode, Bright light, the 14 knobs, the dimmed Formats line), names and (i) = the index's; the knobs edit the start look's cell as today. 1.2.5 the same. New: 1.5 shows one live row, "Bright light from", its other rows dimmed with their block. Nothing else moves.
Read: `ctx.py PoiEditor`, `ctx.py Services --focus Editor`; `proj_guides/_6.1_Editor_Index/README.md` (shape, schema); `_5.2_Editor_Hierarchy.md` §5; skill `editor-rows`; `_5.1` "HOW TO USE"; `C_editor.md` §1 M1, M2, M7, §7; `PoiEditor/Editor/Shell/*`, `Kit/POIEditorToolWindow.FieldRows.cs`; `Services/Runtime/Rules/Scope/*`, `ThemeCellRule.cs`; `WallTime/Editor/WallTimeEditorPart.cs` (the static form).
Editor nodes: 1.2.1, 1.2.5, 1.2.3 (`ap:type`, `ap:frames`), 1.5 (one row): row fields added. No row added, renamed, moved or re-scoped.
Build (in order):
1. **The row's fields in the index + `builtBlocks`.**
   - `field` = `<family id>:<the file's key path>` (`app.design:motion_reduced`, `app.design:bright_light.mode`, `card:default_mode`), only on rows whose `data` root is `D.*` and whose storage is one plain field or one `List<ScopeCell>`. `data` stays the Lab's.
   - `options` [{key, name}] typed in the index, **or** `source` naming the C# owner of a list that is never copied (the theme's styles, modes, a knob's options); never both. `range`, `cell`, `default` as M2's rows.
   - Filled for the decided, editable, non-LAB value rows of 1.2.1 and 1.2.5 (knobs: `cell: style-mode`, `source`, no `field`); 1.5's row gains `field` only.
   - Top level `builtBlocks: ["M1", "M2.0"]`; `render_index.py` reads it: a decided, editable, unflagged value row with a `D.*` root, of a built block (the row's own `block` wins over its node's), needs `cell` + (`options` | `range` | `source`); else a named error. `ROW_FIELDS` gains `field`.
   - Acceptance: `render_index.py --check` 0 errors; one field removed from a 1.2.1 row → the named error (shown once); the Lab's `python build.py` still 0.
2. **Unity reads them; the context gains what a generic row needs.**
   - `EditorIndex.Row` gains only what this round's drawers and tests use: `Help`, `Kind`, `Block`, `Data`, `Field`, `Options`, `Range`, `Cell`, `Default`, `Source`, `Shows`; `EditorIndex.BuiltBlocks`; `EditorPartRegistry.BuiltBlocks` reads it. (`check`, `until`, `when`, `effect`, `defaultBy`, `perItem`, `keys`: read by the block that uses them.)
   - **One scope per window, on the host:** `IEditorPartHost.Scope` (get / set) + `Dimensions`; default = the start look (the style and mode of `DesignSystem.cs:69-70`, one function) + the wall's first language. `ctx.Scope` forwards. M2's bar will write this one value.
   - **Any family's document from the context,** config-node families included (`app.design`, `card`): through `WallDataFileMap`'s key → config path, never a new field on `WallConfigData`. Shape = Options table in the plan gate.
   - Acceptance (`EditorPartRegistryTests` + a context fixture): the real index parses with `Options` / `Range` of 1.5's row equal to the JSON; `BuiltBlocks` = the index's; scope set on the host is what two different parts' contexts read; the context returns the live `app_design` object for `app.design` (same reference as the window's config).
3. **The binding rule + its guard** (shell; names no part or row id: `TheShell_HoldsNoPartIdOutsideAnEditorPartAttribute` stays green).
   - A row is bound by exactly one of: (a) `field`, resolved by reflection on the family's document: `string` / `bool` / `int` / `float` = a scalar, `List<ScopeCell>` = cells; (b) `[EditorRow("<row id>")] static void Draw(EditorPartContext ctx, EditorIndex.Row row)` in `<Domain>/Editor/` (found by `TypeCache`, the `TileStories.Editor` assembly only), for storage that is no plain field (the knobs' keyed cells), a view, or an Editor-state row (`ui`, `P`, `LAB` roots). It draws with the kit's family drawers, handing its own get / set / options.
   - A row drawer takes a **target** (the document, or the item a list hands in) so a nested or per-item row resolves against its item; no list drawer here.
   - Guard (`EditorRowBindingTests`, a pure function over a given index + types, one call on the real tree): every decided, editable, unflagged value row of a built block has (a) or (b), never both; every `field` resolves and its type fits `kind` + `cell` (`cell` ≠ `none` ⇔ `List<ScopeCell>`); every `[EditorRow]` id is a row of the index; a typed `default` is one of the `options` and equals the value of a fresh record at `field`; no `help` of a bound row names the Lab. Handed in, each red once: a wrong path, a `cell` on a scalar, both bindings, an unknown id, an unknown option, a default ≠ the record's.
4. **Four family drawers + the dispatch, proven on 1.2.1 and 1.5.**
   - Static, in `PoiEditor/Editor/Kit/` (a class, not a window partial), drawing through the existing `Draw*Field` rows (`FieldRows.cs:29-147`): **Choice · switch · number** (control from the field's type + `options` | `range`), **Cell** (reads and writes the host's scope cell through `ProfileValues` / `ThemeCellRule`; the style's own option marked as today; its `Problems` as warnings), **Reference** (`shows` value + "Edit in <node name> ›", selects the node's tab), **Passive** (name + (i); a value only from an `[EditorRow]`).
   - Dispatch: a part with an `[EditorPart]` drawer → it, whole, as today. A part without one → a framed foldout (the part's name, state by part id) with its rows in the index's order: LAB skipped; `[EditorRow]` → it; a bound value row, `ref`, `passive` → its family drawer; anything else (status `later`, an unbound row, a family not built) → one dimmed line "name -- planned, block". A `group` = a plain foldout over its nested rows, same dispatch. A node is built when a part has a drawer or ≥ 1 drawn row (`Outline.cs:193-201`).
   - Not built now (no real row; first user named): a greyed option with its reason → M2a's first dependent row; the bool control and nested groups are proven on a planted index + test host only (first real: M2a).
   - Acceptance, real window (`PoiEditorWindowHost`):
     - 1.2.1: each of the 14 knob rows, in each of the 4 Style × Mode cells (scope set on the host), shows that cell's resolved value and a pick changes only that cell of `app/design.json` (the other 3 + every other knob's text equal);
     - Style, Mode, Bright light written through the choice drawer to `theme.style`, `card_settings.default_mode`, `bright_light.mode`; "Bright light from" at 1.5 writes `bright_light.threshold` within the index's `range`; 1.2.1 draws no slider;
     - one Undo after each edit restores the file's text; the unsaved mark is set; `LivePlayModeDesignApplier`'s fingerprint changes;
     - every row label and (i) drawn in 1.2.1 = the index's `name` / `help` (asserted per row, in index order); the Formats line comes from its row;
     - a fresh LivingRoom: open + Save leaves `app/design.json` and `card.json` byte-identical;
     - a planted index (3 rows: bool, nested group, unbound) draws a toggle, a foldout with its row, a dimmed line;
     - `DesignSystemEditorTabTests`, `AppDesignHostTests` green, tightened or unchanged, never loosened.
   - LOOK: captures of 1.2.1 and 1.5 before / after, dark skin, default width + 620 pt, compared row by row (order, control, (i) column, widths).
5. **1.2.5 Motion and 1.2.3's passives.** `ap:motion`: presets view = an `[EditorRow]`; Under Reduce Motion = `field`; "Sound and haptics" = the reference drawer (its `to` resolves, the jump selects tab 1 at 1.4). `ap:type`, `ap:frames`: Text steps, Shapes, Playful frames = passive rows with their value from `[EditorRow]`s; their hand parts deleted.
   - Acceptance: Under Reduce Motion writes `motion_reduced`, Undo restores; the reference row's click selects 1.4's tab; the three passive rows show today's values (asserted against `TextStepRule`, the motif options, the frames folder); `DesignSystem.cs` holds no name or help literal of a migrated row (grep in the report) and no `KnobNames`.
TEST PLAN:
- Baseline: step 0's two fixtures (the index moved since the last CORE: 7e70069).
- Feature, per step (EditMode): 1 `render_index.py --check`, Lab `python build.py` · 2 `EditorPartRegistryTests`, the context fixture · 3 `EditorRowBindingTests` · 4 the family-drawer fixture, `DesignSystemEditorTabTests`, `AppDesignHostTests`, `PoiEditorWindowHostTests`, `WallDataStoreTests`, the Live push fixtures (`Card/Tests/Live`) · 5 the same drawer fixture + `EditorPartRegistryTests`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: the Editor shell and registry, the host's scope, `app/design.json`'s write path).
- Gates: zero failures; new tests by name; captures opened and judged; times per run.
Stop when: 0-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5; past ~450 k tokens hand off 5 to F0b2. Never a half-moved part: `ap:look` wholly generic or wholly as before.
Docs: `_6.1_Editor_Index/README.md` (`field`, `source`, `builtBlocks`, how Unity reads a row); `DOMAIN_TEMPLATE.md` steps 20 + 24 (a plain row = an index line; `[EditorRow]`; `builtBlocks` in the index); proposed lines for `_5.1`, skill `editor-rows` and `10` §1.4 → the report (the Architect applies); file headers; `ctx.py --check`.
Out (waits, with its owner):
- **F0b2:** 1.2.2-1.2.4's remaining parts, the scope chip, generated `shown`.
- **M2a:** the scope bar's UI (0.2), the empty-cell choice + Varies, greyed options with their reason, `PickRow`, `MediaRow`, `ItemListField`'s first callers + per-item rows, the list accordion's first use, Mode's own row in `app/design.json`, the `effect` rows' behaviour, Words (if decided above). **M2b:** `CueRow`. **M2c:** `ElementFoldout`'s one ▶ (`show`), `ActionRow`, tab 9 from `check`, `until` marks.
- **M3:** `ListAccordion` in full, `PresetCompose`, `SpecificMarker` on per-part drawers.
- Never Unity's: rows flagged LAB (skipped by the dispatch).
- Making `app.design` a typed record family, any data file's shape, `.clinerules/`, skills. Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because every later Editor row copies this binding, dispatch and the drawers; the acceptance is testable but the shape is new. SUBAGENTS: Unity single owner; one read-only for the 1.2.1 / 1.2.5 rows' `options` / `default` from the theme data and the record's initializers (Sonnet + medium), checked by `render_index.py` + step 3's guard.
Report extras: the Options tables (document access, `[EditorRow]` form for the 14 knobs); rows per family drawn now; of all decided rows by `kind` + `cell`, how many the dispatch covers with (a) alone; lines removed from `DesignSystem.cs`; each guard's planted case; helps that named the Lab. System notes: yes (the 4th-5th round since the last).

---
