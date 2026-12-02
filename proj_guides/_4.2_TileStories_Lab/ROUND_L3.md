## `And now: Lab round L3 -- Wall · M3 ready: the pilot cut first (AR states, On tap's picks, Wall Life, regions), then the later rows`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` wall nodes). Starts after L2d and L2e are committed and Unity F0b is merged (one builder in `src/`, one writer of the index).
Goal: every M3 item decided in the Lab, so Unity M3 starts with nothing open (Lab ahead of Unity, `__AI_Architect.md` §5). The pilot's part of M3 (`_6.0` §4.2 M3 "Pilot slice") is decided first and can be handed to the M3 brief alone. L2b (the On-tap composer) and L2d (On tap = node 2.7) are in.
Replaces:
- On tap's old picks in the Lab's code (`editor/world-rows.js`: the old layout bar and panels drawn after the composer; the three picks in 2.2, 2.4, 3.3.3): **migrated** to Recipe picks (one cascade: app → wall → level → place); 2.3 › The tag looks: **merged** into the recipes' bodies at rest;
- `D.wall.standM` (one distance): **migrated** to a safe spot's default reach;
- a category's and a condition's single colour: **migrated** to a Look sub-row with a Style · Mode cell;
- Wall Life's fixed parts: **migrated** to templates (records);
- the corner decision prints of the older brief: **deleted** (no wall has corners).
First open: Editor › 2 Marker Config › 2.2 Hierarchy Levels: each level picks a Recipe from 2.7, no old On-tap layout pick anywhere; the console's new scene cycles the seven AR session states on the phone, each as a system notice or as content; the wall at the default looks as before.
Read:
- `_6.0` §4.2 row M3 (pilot slice · after the pilot · not doing) and §5 row L3; §3 (the data tree, word cells);
- `proj_guides/_5.2_Editor_Hierarchy.md` §3 tab 2 + tab 3, §4 #11, #13, #19, #20;
- `proj_guides/_6.15_Foundation_Review/D_lab_features.md` §1.1 (Wall: the rows marked missing, implied, plan-only, not-in-Lab) + G16, G17; `E_guides.md` items 11, 19, 20, 22, 36;
- `proj_guides/_6.12_Plan_Audit/B_lab_gaps.md` row "Places, markers, labels, LOD" + items 11, 41-43 + §4 decisions 5 and 8;
- `proj_guides/_6.9_M3_Wall_Kit/` README + PORT_MAP (what Unity expects); `_4.1.8_Markers_And_Regions_Design.md` (region values);
- `world/*`, `core/effects.js`, `editor/world-rows.js`, `tree.js`;
- Lab `README.md`.
Editor nodes: 2.1, 2.2, 2.3, 2.4, 2.7; 3.1.1, 3.1.2, 3.1.3, 3.1.5, 3.2, 3.3.1-3.3.3, 3.3.5; 1.3.3 (the visitor's wall switches), 1.3.4 (the out-of-view hint, the flat wall); 9.2.
Build (mark each item's Unity path; **the pilot cut = 1-7**):
1. **M3 coverage check first:** one table, each item of the `_6.0` M3 row → Lab status (decided + where, print, Editor row) or gap; the pilot slice's items on top. Design gaps are built in this round; engineering-only ones are named for the M3 brief.
2. **AR session states** (localising, tracking, limited, lost, relocalising, background, resume): what the visitor sees in each, on the system-notices family or as content (said per state); one print per state × 2 styles; a console scene cycling them; the event each change writes (name + fields, for `_6.0` §4.6).
3. **The flat wall without AR:** its row (`D.app.main.noAR`: Flat · Explore), what the main screen shows, one print; the tour on the wall's photo.
4. **On tap's picks, one vocabulary:** 2.2 / 2.4 / 3.3.3 pick a Recipe (12 recipes); the old layout bar and panels removed from the Lab; 2.3 › The tag looks = the recipes' bodies at rest; the row "Its categories → 2.1"; the line fix (when the joint lies within an elbow of the clearance column, the line runs straight to the joint, as the kit does).
5. **Wall Life parts as templates** (the `LifeTemplateRegistry` shape): each part a record; Editor rows; the 2-3 templates the pilot uses named; every look ≤ 3 flashes per second (a passive rule + the build's check).
6. **Condition badge** default (one pick + print); **region drawing:** which `_4.1.8` values survive (fill, edge, knots), for Wall's own mesh; one print per surviving look on the lit and the shaded wall.
7. **The readiness report's lines** (tab 9.2): per section, places with a card, a guide script, alt text, credits; each line's home row gets its `check`.
8. **The 4 visible `later` wall rows:** Label look (with a minimum apparent size and the text-size step), Tag looks, Readiness, a region's media fill. Data, Editor rows with demos, prints × 4 looks.
9. **The 7 author-only rows** (Name and config, Quieter overrides, Name and summary, Takes part, category keywords, default picks, Other shapes): "build as written" in the index, with the field list each needs; quiet hours gets its key and one line of what it does.
10. **Standing:** safe standing spots + On tap printed on the lit and the shaded wall; `standM` → a spot's default reach (data + row; the `until` mark of L2d closed); `SS_RULES` as a passive row.
11. **Taxonomy colours:** 2.1 a category's colour and 2.4 a condition's colour → a "Look" sub-row with a Style · Mode cell (the outdoor-contrast rule per cell).
12. **Small behaviours with no row** (designed or cut, one line each): `TAP_SCALE` (the float grows with zoom), the pan/zoom range hooks, "You" + the distance to a place, the visitor's switches (Names, Arrows, Life on the tiles, mini-map: their `P.prefs` keys named in the `prefs` slice), a place with a missing level (the rule + its severity), size-aware overlap (the question for the M3 briefing, with a print of each answer).
13. **Passive rows:** place vocabularies (the region roles river, roofline, tile, window included), `TAP_ROW_MAX`. **Field maps:** 2.2 and 2.3's Unity-only rows → the Lab rows they become. **The six wall modules** named as rules for the kit (pointing, standing spots, place numbers, caption anchors, under the river, the strip).
14. **Media:** the wall reveal's looks, each media kind's default look pick, Media here cells; Wall Life's authoring helpers (wall canvas, occluders): retired, or named for M14b.
15. **`tree.js` TODO sync** with the index's `labTodos`; the **NO EFFECT** decision recorded (each block declares its own rows' behaviour; L2d marked the ten).
Contrast: every look change passes test15k [contrast], sunlit wall included.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items touched + test15k, test15n, test10x, test10y, `runtest8.ps1 -tabs places,global`; `render_index.py --check`; console scenes for each new flow (the AR states cycle; the flat wall).
- Heavy lock for every run. ≤ 20 min first runs (reruns of reds reported apart).
Stop when: 1-15 built, prints saved, rows in the index, feature tests green. **Budget stop order:** 1-7 (the pilot cut: report it as soon as it is green, the M3 brief starts from it), then 10, 11, 8, 9, 12-15; hand off what is left.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1), `EditorIndex.json` rows (`render_index.py --check`), `STATE_MAP.md` for the new keys.
Out: Unity; faces, corners and handover (not doing); the strip, edge pointers, under the river beyond naming their rules (M3 rest takes them as built in the Lab); publishing; paid calls. Git: none.
WORKER MODEL: Opus + high, because the round decides M3's data shapes (recipes' cascade, templates, taxonomy looks) that Unity ports. SUBAGENTS: at most one, for the coverage table and the field maps (Sonnet + medium).
Report extras: the coverage table; the pilot cut's status apart; each item's Unity path; the designed-or-cut list with its verdicts; the M3 brief's open points.
System notes: yes.
