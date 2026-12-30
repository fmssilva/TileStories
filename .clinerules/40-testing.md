# 40 · Testing (core)
Shared (worker tests; Architect sets tiers + reviews selections). Procedures = skills, must-read per round kind (worker packet §1): `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `device-session`.

## 1. Order, per step
1. **Implement** where ctx.py says; reuse first.
2. **Compile clean:** zero `error CS`, assemblies rebuilt (`00` §4).
3. **Visual walk:** every action, variant, format and Editor row printed and judged as design (skill `visual-check` §1); fix, recapture until right. A gate: its table goes in the report. Unity skin: + the mockup | Unity sheet and diff list (`visual-check` §1).
4. **Automatic tests** against the accepted look: EditMode (pure rules) → PlayMode (real input) → the round's tier.
- Never test a look about to change. Stop when verified.

## 2. What and how
- **Every option tested; each check in one owning layer:** contracts/guards · pure rules · seams without a scene · Phase A galleries (own every look) · scene flows (Phase B, one per Lab console scene) · one walk over all Editor rows · evidence/device outside timed runs. Duplicate check → leaves the costlier layer.
- **Real code, real input, no mocks.** Only timing + target point are the test's.
- **Real fixtures, one home** (named by the plan doc):
  - card: one reference card via `ReferenceCard` (`Golden`, `BlockOf(kind[, look])`, `SecondCard`, `Edge.*`), never a hard-coded key; look × content matrices only in the gallery;
  - markers/world: LivingRoom sets (Lamp 12+ POIs, Painting, Camera);
  - content found by role; never change a POI's identity fields.
- **Can the harness reach the state?** First test question of the plan. If not, extend the harness first (the mock camera once zeroed roll).
- **Each new test seen failing once.**
- **Seams:** A feeds B / stay in sync → a composed test, both real, from the real bootstrap (`WallSession`), with or before unit tests. A grep for a call site isn't proof.
- **Comment claiming another component's guarantee = untested.** Test it or reword it.
- **Precise tests:**
  1. pinned frame (another frame taken explicitly);
  2. expected values from source (`TokenPx`, wall data, gallery defs);
  3. positions relative to element/container;
  4. preconditions asserted with numbers; never pass on a 0;
  5. test-owned time; waits end on conditions/frames;
  6. every tolerance named, never widened to go green;
  7. real input stays real.
- **A red:** test wrong or logic wrong? ≤ 3 fixes, pick, apply, rerun. Gone on rerun → reproduce on purpose before "flaky". Never edit content, re-baseline to the demo wall, or touch quarantined tests.
- **No test opens a modal** (it freezes Unity + MCP). Use `EditorDecision.Responder`. Stalled call → assume a dialog; report; queue nothing.
- **Renders outside `Assets/`:** `TestEvidence/<domain>/` via `TestEvidence.PathFor`. Delete `Assets/InitTestScene*.unity` leftovers. **Capture showing another app = private → delete.**
- **Asset file edited on disk** (`.meta`, `.prefab`, `.asset`, media) → refresh/reimport before trusting. Bug unchanged after a correct fix → suspect stale cache.
- **Phase A → B:** isolated gallery in `<Domain>/Dev/` (simplest variant first), then the real flow. B-only bug = data/integration. Single-state element: no gallery.

## 3. Tiers and caps
- Tests only after the change, never «for safety»: the worker runs its round's Feature tier (below). CORE, FULL, a baseline, a whole EditMode run: only by the Architect's name.

| Tier | When | What | Cap |
|---|---|---|---|
| Feature | every round, each change | `tools/compile.py`; the fixtures the round file names + every fixture a grep for the changed type/method/key finds, EditMode and PlayMode by `test_names` in one go; print walks `[Explicit]`, named only by the round that owns them; after a fix rerun only the red cases, the whole selection once at the end | ≤ 10 min |
| CORE | every 4-5 rounds; a SHARED GROUND round (Architect orders) | `category_names: ["Core"]` PlayMode, then the full EditMode suite (every guard) | **≤ 15 min** (times: `unity-test-run` §5) |
| FULL | after merged blocks (night/away); every 12-15 rounds; before close-out, device session, build | everything | **≤ 60 min** |

- **Caps are hard.** Past a cap → fixed in the same round: faster fixtures (scene once per fixture, condition waits), shared scenes, or a check moved to a cheaper tier with one owner. Never by dropping a regression or contract guard.
- **CORE:** cheapest critical-path test per domain on the shipped default + cross-domain seams; `[Category("Core")]`; never slow classes or option matrices (`_Test_Suite_1.md` §3). New critical path → tag it.
- **SHARED GROUND:** test infra (`CardTestInput`, `SearchSceneFixture`, harnesses, `FixedFrameForTheRun`, path tables, `StaticState`), `WallSession`, `PanelSettings`, tokens, sheet/stack/host stops, layout/binding lifecycle, domain-wide registries/rules (`BlockRegistry`, `BlockStackBuilder`, `CardNavModel`). Not: a view in an existing slot, Editor-only code, back-compatible data fields, a new kind in own files, docs.
- **Feature over its cap:** the grep selection would pass 10 min (a shared file selects every fixture) → run the changed component's own fixtures + `CardSmoke`; the wide check is CORE's or FULL's job. Say so in the report.
- Wider tier confirms, never discovers.
- Count by rounds, never dates.
- **Long runs:** main project, MCP, after merge. Meanwhile only Unity-free work outside `Assets/`. Reds → items of the running round, rerun alone (never a 2nd FULL).
- **Quarantine:** `[Ignore("redesign: <what>; <block>")]`, listed in `RedesignQuarantine`; never fixed, that block rewrites it. Stable contracts never enter.
- MEASUREMENTS skip unless `TestEvidence/<domain>/MEASURING` exists.

## 4. Running (recipe: `unity-test-run`)
- Only MCP `run_tests`. Never chain `TestRunnerApi` (blocking modal).
- **Compile clean first.** Never compile, save a `.cs` or import during a run (kills it, orphans the job).
- **Unity stays behind (developer works in other apps; a run that raises Unity is a bug):**
  - **Start, then sleep.** `run_tests` → one background watcher on Editor.log (`[TestRun] ended` after the run's offset) → do nothing with Unity until it wakes you → `get_test_job` once. No status checks in between: any `get_test_job` while the job runs raises Unity (the MCP server's focus nudge; proof in `%LOCALAPPDATA%/UnityMCP/Logs/unity_mcp_server.log`, «nudge»). Never `wait_timeout`.
  - Enforced: the project hook `.claude/hooks/test_job_guard.py` denies `get_test_job` with `wait_timeout` or while Editor.log has a `[TestRun] started` without its `ended`. A deny = keep sleeping; never work around it. A lost run (no `ended` ever) → say so in the report.
  - Report: the count of «nudge» lines in that server log since your round started (must be 0).
  - Game view = «Play Unfocused» (a Live or PlayMode test entering Play Mode raises a «Play Focused» one); Preflight checks it.
  - No capture or helper window left open; prints render off-screen.
- **`test_names`, `group_names` = JSON arrays.** A comma string runs 0 tests.
- **Zero failures, never a count.** New tests present by name; unchanged total = stale build.
- **Copy `TestResults.xml` after every run** (all failures past the 25 cap; next run overwrites).

## 5. Visual evidence
- **The agent looks.** Every visible change captured + checked before reporting: numbered falsifiable claims answered from the capture, plus design questions (fills its frame? hierarchy at 390 px? finished?). Never "looks good" unopened.
- **Arithmetic + eye:** measured tests and visual judgement; neither replaces the other.
- **Four formats:** phone portrait 390×844, phone landscape, tablet portrait, tablet landscape. Feature: 4 for changed screens. CORE: phone portrait + tablet landscape. FULL: 4 for all. One test owns it.
- **No capture possible:** finish the rest, record pending items (POI Editor: `_5.1` "Verifying and debugging layout"), say so; never claim the check.
