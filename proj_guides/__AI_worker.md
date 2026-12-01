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

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5). Start ACT.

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
- One heavy run; FULL/build only with > 3 GB free; never build during a test run.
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

## `And now: Lab round -- Services · Find · Wall · system notices, 2 pointers, On tap in the world`
GATE: Lab. Branch: `unity/m2-services` (Lab paths only).
Goal: the developer's review of the M2 prints (2026-12-01):
- app-state notices look like place labels → give them their own look;
- too many pointers on screen → 2;
- the On-tap panel has 8 buttons in two rows and covers its building → ≤ 5 buttons in one row, laid in the world on the wall, tied to its place by a line, clear of the place's region and 3D model.
Read: `ctx.py Services`, `ctx.py Wall --focus On tap` (or `--find "on tap"`); Lab `README.md`; `src/world/on-tap.js`, `src/world/pointing.js`, `src/services/network.js|css`, `src/world/camera.js` (camLift, worldToScreen), `placeBox`; prints in `proj_guides/_7.0_Domain_Briefings/M2_page/prints/` 13, 13b, 14, 20.
Editor nodes: App › 1.3 On tap; App › Screens › Main AR screen (its Pointing); App › 1.5 Without a network.
Build:
1. **System notices, one look of their own.**
   - Which: every app-state notice: offline banner + mark, back online, slow network, the no-AR "Flat wall · drag to look around" chip, "wall out of view" hint, tracking lost, the pack offer. Find them all (`grep compHtml("message"`, `.net-`, the no-AR chip).
   - Today they reuse the glass pills of the place labels. The new family: solid (not glass), small radius, status icon on a tinted edge, docked to a screen edge (under the search or above the bar), never over the wall's places.
   - Tokens `--ts-system-*` in the theme (one home); Premium/Playful × light/dark.
   - Show 2 variants side by side in one print, take the recommended, say why.
   - One shared component (`message` gains `form: system`, or a new one); no notice draws its own.
2. **Pointers: at most 2 on screen.** Default `D.app.pointing.max` = 2, with the target counted inside the 2 (target first). Any other edge pointer (route link, search) counts too. The Editor row keeps its range; default 2.
3. **On tap: ≤ 5 buttons, one row, clear jobs.**
   - Story (main), Tour, Ask, Save + one media button. One medium → that medium's button. Several → "Media", which opens a small chooser of Then & now · Gallery · 3D · 360.
   - `TAP_ROW_MAX` 5; the row never wraps; drop the break element and the two-row code. Labels: Story, Tour, Ask, Save (not "My list").
   - Editor 1.3: Button order = the 4 + the media slot; the media switches stay.
4. **On tap in the world.**
   - The tag/panel is laid on the wall plane by default. Editor row "Placement": On the wall (default) · Facing the phone.
   - A thin line ties it to its place's marker.
   - Its spot: the side with the most free wall within a max distance (Editor row "Line, at most" in cm on the real wall; default 60 cm; check it on the 22.5 m wall). It keeps clear of the place's region (`placeBox`), its 3D model's projected bounds (the reconstructions), other places' markers, the search and the bar.
   - No free spot within the max → the docked card at the foot (exists).
   - Size: world-anchored position, readable screen size (clamped min/max).
   - Prints: front, turned 30° (line visible), place near an edge, a place with a 3D model.
   - Name each piece's Unity path (World Space UI Toolkit panel or a world canvas; the line a LineRenderer). Verify the API exists in Unity 6.3 (`unity_docs` or the docs).
5. **test10x / test10y** read `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` (the source) instead of `EDITOR_INDEX.md` §4 rows; both green.
TEST PLAN: baseline none. Tier Feature: the new test file(s) for 1-4; the existing on-tap, pointing and network test files that change; test10x, test10y; `runtest8.ps1 -tabs` for App. ≤ 15 min of tests.
6. **Developer's follow-up (2026-12-01), overrides 3-4 where they differ:**
   - **Guide, not Tour + Ask:** Tour and Ask are both the guide → one "Guide" button with the mascot's simple symbol. It starts the guide on this place (its tour if it has one, else it offers to ask); Ask is a chip inside the guide. Row: Story (opens the card) · Guide · Save · Media = 4.
   - **The line has a style:** a knob "Line": Straight · Spring · None. Each Style declares its own default: Premium Straight (thin, still), Playful Spring (a coil that settles with a small bounce).
   - **The panel's shape per Style:** Premium a plaque (small radius, thin line). Playful a bubble (large radius, its tail toward the line, 2 pt outline, hard shadow). Both from the theme's knobs and tokens, no hard-coded values.
   - **Entrance:** the panel and its buttons enter with the existing motion tokens (`--ts-duration-*`, `--ts-ease-*`, spring), buttons staggered. Through `effectResolve`/`effectGate`: Calm = still line, Reduced = fade, Still = none. Declare its cost class. Parallax only through `camLift`. No new blur.
   - Prints: Premium vs Playful side by side, front + turned 30°, Reduce Motion.
Stop when: 1-6 built, prints judged, feature tests green. Docs: Lab `PROTOTYPE_STRUCTURE.md` rows, the module headers. `EditorIndex.json` changes → proposed in the report (Architect owns it).
Out: Unity; the M2 builder; publishing. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because world placement and avoidance are design + geometry. SUBAGENTS: none.
Report extras: buttons per place before/after; pointer count before/after; free-spot hits vs docked over the wall's places. System notes: yes (first round on the new rules: what was missing, what was too much).
