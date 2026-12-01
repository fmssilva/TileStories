## `And now: Lab round L2c -- Services and the app shell · L2's hand-off (M2 ready)`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json`). Starts after L2b is committed (one builder in `src/`).
Goal: every M2 item decided in the Lab, so Unity M2 starts with nothing open (Lab ahead of Unity, `__AI_Architect.md` §5).
Read:
- `_6.0` §5 rows L2, L2c and §4 row M2;
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §3 (item lists), `F_config_domains.md` (M2 domains);
- `editor/kit.js` (`itemList`), `screen/router.js` (`actionDef`), `phone/feedback.js`;
- `proj_guides/_6.13_*_Kit/` PORT_MAP (the Unity names M2 will use);
- Lab `README.md`.
Already in Unity (M2.0b), so match it: `UiCueService` + `IHaptics`; `ItemListField` drawer (pick, move, remove, + Add, warnings, never locks); actions registry boot; `app/design.json` (theme, bright light, Reduce Motion, cues).
Build (in order; mark each item's Unity path):
1. **(i) Action bar** on `actionDef` + one item list (the kit's `itemList`); cap + warning, never a lock.
2. **(k) Onboarding, Settings, Explore lists** as item lists on the same kit (one pattern, three hosts).
3. **(j) Guidance buttons** picked from the action registry, not hard-coded.
4. **(a) Mini player** in the guide's Mini slot: one print per look (4) + its Editor row.
5. **(l) Offline forms registry** + the "Without a network" state: what each screen shows offline; one row per form.
6. **(m) Haptics and sound out of `D.card`** into the app's cue settings (the Unity `app_design.cues` shape); 1.4 Sound row refers to 1.2.5 cues. Settings › Sound and motion: Sounds (cues, scenes, place sound; never the guide or haptics) + Vibration (haptics) as decided.
7. **(n) Audience and depth traits** on 1.1 (Expert/Fun + Depth = content, never looks).
8. **(e) `_4.12` refresh** + one bulk OK page (a row per decided item, PT-PT, prints).
9. **(o) `render_index.py`** checks that every row's data key exists in `D` (a missing key = a named error).
10. **Playful weight check (from Unity M2.0c):** measure the Fredoka "l" stem in px on the `ds_approve` sheet at 28/56/112 px (ink across a row). Unity measures 4.17 / 8.27 / 16.55 px. Report both; > 5 % heavier in the Lab = gamma blending, say so.
11. **test13d (from L2b):** the wake works now; still red: a 5th door (`route:theme:architecture`) vs the test's 4, [continue], [ambient] (the offer never comes since L2), [marks] (needs ambient). Fix the cause or the stale expectation; say which.
Contrast: every look change passes test15k [contrast], sunlit wall included.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items touched + test15k, test10x, test10y, test13d, `runtest8.ps1 -tabs app`; console scenes for each new flow.
- Heavy lock for every run. ≤ 20 min first runs (reruns of reds reported apart).
Stop when: 1-11 built, rows in the index, feature tests green. Budget stop: 1-5, hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1), `EditorIndex.json` rows (`render_index.py --check`).
Out: Unity; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: at most one, for mechanical item-list migrations (Sonnet + medium).
Report extras: items done vs handed off; each item's Unity path; index changes; the M2 brief's open points (should be none).
System notes: no.
