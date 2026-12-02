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

## `And now: Unity block F0a2 -- No unguarded central list · computed roots, discovered appliers, the missing guards, the domain template`
**Architect notes (2026-12-02, they win over the text below):**
- F0a is committed. It ALREADY built: `Scope` (App | Wall) on the family descriptor, and the one automatic bake step (`WallDataBakeStep.RemoveStaleWalls`, no menu). Skip those items here; verify them, do not rebuild.
- From F0a's report: reword the assert message naming `time.json` in `TimeControlSceneTests`; `WallDocumentFamily.cs` line 1 ≤ 15 words (`ctx.py --check`).
- Plan gate first (`§3.5`): plan + five answers, then stop. Read-only until the go.
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0a is merged. Lab rounds run beside you on Lab paths. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: every list a new domain must remember is computed, discovered or guarded, and one page says how a domain is added; a family knows its scope and the bake is one step. No visitor-facing change, no data change, no Editor change.
Replaces:
- `FrameworkPaths.RuntimeRoots` (`Services/Runtime/Paths/FrameworkPaths.cs:28-32`, hand list): **deleted**, computed in TestKit; its three readers **migrated** (`StaticStateGuardTests.cs:63`, `VisitorStateIsolationTests.cs:70`, `Services/Tests/EditMode/CardStringsTests.cs:154`);
- the 13 `new` appliers in `LivePlayModeConfigPush.cs:15-30`: **deleted**, discovered;
- `ItemCountOf` switch (`PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs:35-39`): **deleted**, a count provider beside the drawer;
- `RulePurityTests`' file-suffix scan (`:26`): **merged** into a folder scan;
- stay as hand lines, now guarded: `AppActions.Build` (`AppShell/Runtime/AppActions.cs:20-25`), `StaticState.Entries`, F0a's family composition.
First open: nothing new: the POI Editor (same outline, same "(26 POIs)" line), LivingRoom in Play and the live push behave as before. New on disk: guards and `proj_guides/DOMAIN_TEMPLATE.md`.
Read: `ctx.py PoiEditor`, `ctx.py AppShell`, `ctx.py Services --focus Runtime/Paths`; `B_structure.md` §3 S4, §5, §6; F0a's report (the context, the family composition); `TestKit/EditMode/StaticStateGuardTests.cs`, `RulePurityTests.cs` (the guard form).
Editor nodes: none (`EditorIndex.json` untouched).
Guards, every one in this round: as F0a (pure function + one real-tree call; planted cases handed in, never left in a scanned assembly; Editor discovery reads only the `TileStories.Editor` assembly, runtime scans only runtime assemblies; precondition > 0; shrink-only allow-lists with reasons).
Build (in order):
1. **No unguarded central list.**
   - a. (G1) Static-state roots computed in TestKit: every `Framework/<Domain>/{Runtime,Dev}` + `Services/LookKit` + `DevTools` (the whole folder). Precondition: ≥ 12 roots, today's 12 among them. `RuntimeRoots` deleted from `FrameworkPaths` (readers are tests only: grep first). New statics the wider scan finds: a reset entry in `StaticState`, or an allow-list line with its reason. `CardStringsTests`' scan widens: expected.
   - b. (G7) Live-push appliers discovered: concrete, non-nested types of the `TileStories.Editor` assembly with a parameterless constructor (as `Card/Tests/Live/LivePlayModeCardTests.cs:127`; the tests' nested `CountingApplier`s never join). Order: `int Order` on `ILivePlayModeApplier`, today's 13 at 10..130. Acceptance: the dispatcher's sequence = today's 13, same order (pinned in the test before the change); handed to the function: two appliers with one order value fail.
   - c. (G8) Actions: `CardActions` keeps its name; the guard matches `*Actions.Register(ActionRegistry)` in runtime assemblies. Acceptance (reflection, EditMode): each action such a `Register` adds to an empty registry is in `AppActions.Build()`; a domain with no `*Actions` class passes; handed to the function: an unregistered `Register` fails.
   - d. A list node's item count comes from its part: a count provider beside the drawer, legacy instance form included (`places:pois` is one), through F0a's context for static drawers. Acceptance: `ItemCountOf` deleted; `PoiEditor/Editor/Shell/` holds no part id outside an `[EditorPart(...)]` attribute (test); "(26 POIs)" asserted in `PoiEditorWindowHostTests`.
2. **The missing guards.**
   - G3 `RulePurityTests`: every file under `Runtime/Rules/` (not by suffix) + no mutable static (`StaticStateGuardTests`' detector reused, no second regex); allow-list B W1's five (all in `Wall/Runtime/Rules/`).
   - G4 `NoProfileLiteralsTests`: no quoted literal equal to a declared style, audience or depth option name in `Runtime/` outside `Data/`. Names read from the declared data, never typed in the test: styles today; audience and depth join when M2 declares them. Precondition ≥ 2 names read. Today's hits = a ratchet list, counted in the report.
   - G6 `DomainShapeTests`: every `Framework/<Domain>` with a runtime asmdef has `Tests/EditMode`, the `.asmref` of each folder it holds (`Runtime/Data`, `Editor`, `Tests/EditMode`, `Tests/PlayMode`, `Dev`; only folders that exist), and is referenced by `AppShell` (AppShell itself exempt), `Editor`, `Editor.Tests`, `Tests.Runtime`, `DevTools`. `Editor.Tests.Live` and the LivingRoom test asmdefs lacking WallTime + Guide: add, or a declared exception with its reason.
   - G10 `NoNewResourcesFolderTests`: no `Resources` folder under `Apps/**` beyond today's (LivingRoom's two, listed with "leaves at M2a / M3"), none new under `Framework/**` (ratchet of today's: Services, Card).
   - G11 `WordCellsGuardTests`: every `string` or list field of `TileStories.Data` marked or named as visitor text is word cells (`[{key, value}]`); today's other shapes (plain string, `{lang, value}`) = a shrink-only list, each line with the block that migrates it (`I_data_and_assets.md` §3's table). How a field is known to be visitor text (an attribute, a name rule): decided in the plan gate, the cheapest that needs no data change.
   - Acceptance: each guard red once on its handed-in case (named in the report), green on the tree.
3. **`proj_guides/DOMAIN_TEMPLATE.md`**: B §6's 25 steps, true after this round (steps 7, 10, 20, 21 in their new form), terse bullets, one example file to copy per step; the hand edits left, each with its guard. Proposed `10` §1.4 wording differences → the report (the Architect edits rules).
4. **Family `Scope` + the one bake step** (`I_data_and_assets.md` §2, §4; F0a's ground, its two follow-ups; no data change, no file moved).
   - `WallDocumentFamily` gains `Scope` (`App` · `Wall`); the store resolves a family's folder through one function per scope (`Data/app/`, `Data/` today). The legacy `app/design.json` family = App. No new field on `WallConfigData`.
   - The bake = one build step: it follows the build's wall filter for **every** family (time included), and first deletes every `StreamingAssets/<folder>` that is not a wall of this build nor Addressables' own. The menu `TileStories/Data/Bake wall data` → a developer tool "Bake to a temp folder and open it" (never writes under `Assets/`).
   - `DOMAIN_TEMPLATE.md` carries `_6.0` §3's tree and its six-line rule (`places/` everywhere, never `pois/`).
   - Acceptance: every family has a scope (test; `app/design.json` = App, the rest Wall); F0a's SHA test of LivingRoom's three baked files still equal; a planted stale folder `StreamingAssets/Old/` is gone after the step and `aa/` is kept (the step's planning as a pure function over a folder list); a wall not in the build is not baked, `time.json` included.
   - Not here (the Architect, git only, row AC of `_6.0`): `.gitignore` for the whole `StreamingAssets/*/`, the zero-reference deletions.
TEST PLAN:
- Baseline: none (F0a's CORE green).
- Feature, per step (EditMode; **full EditMode** for 1b: the round touches an Editor live push):
  - 1a: `StaticStateGuardTests`, `StaticStateResetTests`, `VisitorStateIsolationTests`, `CardStringsTests`;
  - 1b: `LivePlayModeConfigTests`, `LivePushFamiliesTests`, the Live push fixtures (`Card/Tests/Live`);
  - 1c: `ActionRegistryTests` + the new guard;
  - 1d: `EditorPartRegistryTests`, `PoiEditorWindowHostTests`;
  - 2: `RulePurityTests`, `NoProfileLiteralsTests`, `DomainShapeTests`.
  - 4: `WallDocumentFamilyTests`, `WallDataBakeTests`, `WallDataStoreTests`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: `StaticState`, path tables, the live-push list). FULL = the Architect's night run after the merge.
- Gates: zero failures; new tests present by name; times per run.
Stop when: 1-4 built, every acceptance shown, CORE green. **Budget stop order:** 1a → 1b → 1c → 1d → 2 (G6, G3, G4, G10, G11) → 3 → 4; past ~500 k tokens hand off the rest in that order (step 4 then becomes M2a's first step: M2a's app files need `Scope`).
Docs: `DOMAIN_TEMPLATE.md`; file headers; `ctx.py --check`.
Out: the wall data path and the context's shape (F0a's, read only, but for step 4's two follow-ups); any row, tab or index change; moving legacy drawers or any asset; the dialogs policy, `EditorAutomation`, the scan in `EditorDecisionTests` (F0a3); test fixtures' speed (T1b); `.clinerules/`, `.gitignore`. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because the patterns are F0a's; this round applies a known guard form (`StaticStateGuardTests`, `RulePurityTests`) to listed places. SUBAGENTS: Unity single owner; at most one read-only (the statics scan), ceiling Opus + medium.
Report extras: each guard's planted case; statics found by the wider scan; the ratchet counts (profile literals); what a new domain now edits by hand (expected: `AssemblyLevelTests.Levels`, asmdef references, one guarded line each in `AppActions.Build`, `StaticState.Entries`, the family composition). System notes: no.

---
