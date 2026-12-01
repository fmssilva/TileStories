## `And now: Lab round L3 -- Wall · M3 ready: the later rows, standing spots, AR states, Wall Life`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` wall nodes). Starts after L2c is committed (one builder in `src/`).
Goal: every M3 item decided in the Lab, so Unity M3 starts with nothing open (Lab ahead of Unity, `__AI_Architect.md` §5). L2b (the On-tap composer) is already in.
Read:
- `_6.0` §4 row M3 (the whole list) and §5 row L3;
- `proj_guides/_6.12_Plan_Audit/B_lab_gaps.md` row "Places, markers, labels, LOD" + items 11, 41-43 + §4 decisions 5 and 8;
- `proj_guides/_6.9_M3_Wall_Kit/` README + PORT_MAP (what Unity expects);
- `world/*`, `core/effects.js`, `editor/world-rows.js`, `tree.js`;
- Lab `README.md`.
Build (mark each item's Unity path):
1. **M3 coverage check first:** one table, each item of the `_6.0` M3 row → Lab status (decided + where, print, Editor row) or gap. Gaps that are design (not engineering) are built in this round; engineering-only ones are named for the M3 brief.
2. **The 4 visible `later` wall rows:** Label look, Tag looks, Readiness, a region's media fill. Data, Editor rows with demos, prints × 4 looks.
3. **The 7 author-only rows** (Name and config, Quieter overrides, Name and summary, Takes part, category keywords, default picks, Other shapes): mark "build as written" in the index, with the field list each needs.
4. **Condition badge** default (one pick + print).
5. **AR session states** (localising, tracking, limited, lost, relocalising, background, resume): what the visitor sees in each, on the system-notices family; one print per state × 4 looks; a console scene cycling them.
6. **Safe standing spots + On tap prints** on the sunlit and the shaded wall.
7. **Wall Life parts as templates** (the `LifeTemplateRegistry` shape): each part a record; Editor rows.
8. **Passive rows:** place vocabularies, `TAP_ROW_MAX`.
9. **`tree.js` TODO sync** with the index's `labTodos`; the **NO EFFECT** decision recorded (Rec A: Unity backlog; each block declares its own rows' behaviour).
10. **On tap line fix (from the M3 kit port):** when the joint lies within an elbow of the clearance column, the line ends 16 pt past the joint; run it straight to the joint (as the kit does).
Contrast: every look change passes test15k [contrast], sunlit wall included.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items touched + test15k, test15n, test10x, test10y, `runtest8.ps1 -tabs places`; console scenes for each new flow.
- Heavy lock for every run. ≤ 20 min first runs (reruns of reds reported apart).
Stop when: 1-10 built, prints saved, rows in the index, feature tests green. Budget stop: 1, 2, 5; hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1), `EditorIndex.json` rows (`render_index.py --check`).
Out: Unity; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: at most one, for the coverage table (Sonnet + medium).
Report extras: the coverage table; each item's Unity path; the M3 brief's open points.
System notes: yes.
