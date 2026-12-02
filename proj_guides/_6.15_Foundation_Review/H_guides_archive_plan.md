# H · Guides hygiene: the list for the Architect

- Source: `E_guides.md` §1 + §3. Nothing here is applied: no file was moved, deleted or bannered.
- **Action per file:** `archive` (move to `proj_guides/_archive/`, history kept by git) · `banner` (one line at the head, the text given) · `cut` (keep the named sections, archive the rest) · `rewrite` · `delete` (0 bytes or a stray copy) · `out` (not this project: leaves the repo, the developer's decision) · `keep`.
- **Lift first:** what must be copied to its new home before the file goes. An archive with an open lift is not done.
- **Order:** (1) deletes + stray copies, (2) banners (cheap, stop the traps now), (3) lifts with their block's kit, (4) archives.
- Banner form, one line, v1 text: `> Historical (decisions kept; paths, data model and block numbers are older than _6.0). Current: <pointer>.`

## 1. The list

| File | Action | Banner text · lift first |
|---|---|---|
| `_0_work_plan.md` | archive | Lift: §1 (three walls), §7 (analytics list), §8 (RQ map) → `P_pilot_priorities.md` already holds them; the thesis text is R's |
| `_1.1_Base_AR.md` | archive | Older copy of `_1-1` |
| `_1-1_Base_AR_status.md` | archive | History; nothing to lift |
| `_1.2_Marker_Positioning.md` | banner | "Current: `_6.9` PORT_MAP §9 (wall units on plane walls); the Verified lock: `_6.0` M3" |
| `_2.0_Labels_And_Fonts_Design.md` | banner | "Current: `_6.0` §3 + M3 (label minimum size, text-size step)" |
| `_2.1_Marker_Orientation.md` | banner | "Current: `_6.0` M3; device steps: skill `device-session` (the legacy marker walk)" |
| `_2.2.1`, `_2.2.2`, `_2.2.3` (Marker, Badge, Outline) | banner | "Current: index 2.4; `_6.0` M3" |
| `_2.2.4_Markers_Effects.md` | banner now · archive when M3 lands | "Effect config superseded by M2a's effect looks + M3's `EffectDirector`"; lift: the LOD flake note → M3's first step (in the plan) |
| `_2.2.5_POI_design_options.html`, `_2.2.5_Marker_Design_Archive.md` | archive | — |
| `_2.3_Marker_Hierarchy.md` | banner | "Missing-level rule: `_6.0` M3" |
| `_2.4_Marker_LOD.md` | banner | "Bands re-tuned in M3 from the 3 Dec walk; thresholds move to pt"; lift: device tasks A/B → `device-session` |
| `_2.5_Marker_Displacement.md` | banner | "Size-aware overlap: decided in M3's briefing; thresholds move to pt" |
| `_2.5.1`, `_2.5.2` | delete | 0 bytes |
| `_2.6_Select_Filter_Search.md` | banner | "Editor node now 1.3.7 Find; small UX items: `_6.0` M10" |
| `_2.6.1`, `_2.7.1` (vision answers) | archive | — |
| `_2.6.2`, `_2.7.2` (device checklists) | archive | Lift: the nine boxes + zoom H1-H7 → skill `device-session` "legacy marker walk" (`_6.0` §4.3) |
| `_2.6.3__curr_plan_tracker copy.md` | delete | A second tracker in the root (rule 1's trap) |
| `_2.6.4_…Archive.md` | archive | — |
| `_2.7_Corrections_TODO.md` | delete | Empty tracker |
| `_2.8_Undo_Redo_Save.md` | delete | Lift: "undo reconciles the rig" → `_6.0` M3 rest (done in the plan) |
| `_2.9_Validation.md` | delete | Lift: the missing-level question → `_6.0` M3 (done in the plan) |
| `_Test_Suite_1.md`, `_Test_Suite_2.md` | archive | Lift: F10, F11 → `_Test_Suite_3.md` §9 |
| `_Test_Suite_3.md`, `ROUND_T1` | keep | — |
| `_3.1_POI_Card_Blocks.md`, `_3.1.1_Audit.md`, `_3.2_POI_Card_Navigation.md`, `_3.2.1_Audit.md` | archive | Lift: `NavBackRule`, `NavScrollRule`, the gesture rule → the Card delta kit (M12a); `_3.2.1`'s LATER rows → L12 (in the plan) |
| `_3.3_POI_Card_Styles.md` | cut | Keep as "Card delta kit input": §1, the delta table, §8, §10, §17; move §16 (measured Unity limits) to `_6.13_Design_System_Kit`; archive the rest ("one theme, two modes", "five tabs", every "Unity today" line) |
| `detail_card/DESIGN.md`, `DESIGN (1).md`, `design_notas.md` | archive | Another font and palette than M2.0 |
| `detail_card/content/CONTENT_MAP.md`, `SOURCES.md` | keep until M2a | Lift at M2a: licences → the media records' source / licence / credit |
| `_3.4_The_Guide_Study.md` | banner | "§2 (Azure / ElevenLabs voices) historical. Current: `_6.0` §9 (Ryan · Duarte, device voice, the proxy in M15)"; lift: mascot budgets → P's mascot spec (in the plan) |
| `_3.5_Audiences_Study.md` | banner | "§3 (Family / Explorer / Expert; a look per audience) historical. Current: Expert / Fun × Depth, Style apart. §3.8-3.9 stay open inputs; privacy rules: `_6.0` §9 Privacy" |
| `_3.6_Guide_Agent_Study.md` | banner | "§7 historical. §2-3 = the M15 proxy's input (`_6.0` M15)" |
| `_3.7_Mascot_Pipeline_Study.md` | banner | "§2, §6-7 (Rive, Spine) historical. Credit + budgets: P's mascot spec" |
| `_3.8_Guidance_Study.md`, `_3.9_Azu_Alive_Study.md` | banner | "Unity path notes (ScriptableObject catalogs) historical. Current: authored JSON per document (`_6.0` §3); rules ported in `_6.10` part 2b" |
| `_3.8_guidance_plans/` (plans, `brief_round1-22`) | archive | Lift: `research_tour_entertainment.md` §4 → the Games kit's §Backlog; `check_round23_blocks.md` (H1-H6) → L12 / M12b's gate |
| `mascote/` | keep | Add a README (which GLB, its licence, the CC BY line) or let P's mascot spec own it; `.blend1` and the junk PNGs: delete (the developer's files: his OK) |
| `_4.1_World_Design.md`, `_4.1.5`, `_4.1.6`, `_4.1.9_Visitor_Profiles.md`, `_4.1.9b_Playful_Look_Spec.md`, `_4.1.10`-`_4.1.13` | archive | Lift: the "75 % of the screen stays the live wall" rule → `_6.0` M2b's gate (done in the plan) |
| `_4.1.1_World_Design_Research.md` | banner | "Research. Regions are drawn by Wall's own mesh (`_6.0` M3)" |
| `_4.1.3_World_Editor_Spec.md`, `_4.1.4_Wall_Life_Spec.md`, `_4.1.8_Markers_And_Regions_Design.md` | cut | Lift: the Region spec + the wall-ink principles + the region values L3 keeps → `_6.9`; archive the rest (per-field ↺ overrides, "no attention budget", nine region presets) |
| `_4.1.7_App_Design_System.md` | keep | Refresh its knob list from `_6.13`; the glass luminance limit + Reduce Transparency are in `_6.0` M15 |
| `_4.1.9c_Research_Kids_Design.md`, `_4.1.9d_Unity_Feasibility.md` | keep | `_4.1.9d` §6 audits deleted files: one banner line on that section |
| `_4.2_Lab_Merge_Plan.md` | keep | The decision record (calls 1-226) |
| `_4.2.1_Handoff.md` | archive | Old artifact link, "both voice sets" |
| `_4.2_TileStories_Lab/README.md`, `ROUND_L2c.md`, `ROUND_L2d.md`, `ROUND_L3.md` | keep | — |
| `_4.2_TileStories_Lab/research/R1`, `R2`, `R4`, `R6`, `MEDIA_SOURCING.md` | keep | Archive only `MEDIA_SOURCING.md`'s price tables after the licence columns reach the Authoring kit |
| `_4.2_TileStories_Lab/design_review/p33b_audit.md` | archive | Closed phase |
| `_4.3_Tour_In_The_World_Study.md` | keep | Flash cap is in `_6.0` §1, §8 |
| `_4.4_Content_Generation_Study.md`, `_4.4.1_Media_Platforms_And_Libraries_Study.md` | banner | "Prices, caps and build blockers historical. Current: licences warn until publish, generation refused on unknown input rights (`_6.0` §9 Privacy, M14b)"; lift: the licence columns → the Authoring kit |
| `_4.5_Wall_Experiences_Study.md`, `_4.5.1_Route_Flexibility_And_Roadmap.md`, `_4.6_Search_And_Your_Own_Route_Study.md` (S3) | banner | "Time-fit rules and the two-band map superseded by `_4.6.1`" |
| `_4.6.1`, `_4.7`, `_4.8`, `_4.9` | keep | `_4.8:1078`, `_4.9:699`: one banner line on their "Unity path" note (JSON documents) |
| `_4.10_Map_Overlay_Study.md` | banner | "Option ids M1-M17 are study options, not plan blocks. Current block: M9"; fix `_4.11:545` ("M13 Unity" = the map screen) |
| `_4.11_Unity_Plan_Input.md` | banner | "§6 + §9 (structure A, nine blocks) historical; §2-§5, §8, §10 valid. Its Unity backlog: `_6.16_Backlog_Triage.md`" (after BT) |
| `_4.12_Decision_Sheets.md` | keep | Overview refreshed in L2c; its "Para o backlog Unity" lists → a pointer to `_6.16` after BT |
| `_5.1_Editor_Tab.md` | keep | Head replaced (this pass); body: fix "one `config.json`", "Copy to StreamingAssets", `adb logcat -s Unity` when a block touches the subject; lift: the dev-feature build guard rule (`:564-580`) → the rules |
| `_5.1.1_Editor_Archive.md` | archive | — |
| `_5.1.2_Editor_Default_Icons.md` | archive | Done plan |
| `_5.2_Editor_Hierarchy.md` | keep | New (this pass) |
| `_6.4_R_Track_Checklist.md` | rewrite | From `_6.0`'s R row: no museum, no "M8", bundle id closed, the paper pack, the ethics request, late-February accounts |
| `_7.0_Domain_Briefings/*` | keep | — |
| `_7.1_Evaluation_protocol.md` | rewrite | For the printed wall and invited adults (R); keep §3, §5, §8, §12; sites, recruitment and the council notice go |
| `___todo.md` | keep | The developer's |
| `__mixed_TODOs.md` | archive after BT | Every item triaged into `_6.16_Backlog_Triage.md` first |
| `__Architect_Todo.md`, `__curr_plan_tracker.md` | keep | Fix "M8 the pilot" (an old number) |
| `__curr_plan_tracker_P0.md`, `__Architect_Handoff.md` | archive | Stale (2026-11-07) |
| `__Services_And_Keys.md` | keep | Spend limits also named in `_6.0` R |
| `__cond.md`, `___oliv.md` | out | Not TileStories: the developer moves them out of the repo |
| `report/_latex_work_plan.md` | banner | "Historical (old research questions, AR vs no app, 50+ visitors). Current: the thesis's proposed-solution chapter" |

## 2. Counts

- delete 6 · out 2 · archive ≈ 30 files + 1 folder · banner ≈ 22 · cut 4 · rewrite 2 · keep the rest.
- Lifts still open after this pass (each named above): `device-session` (the legacy marker walk), the Card delta kit (nav rules), the Games kit (tour-game ideas), `_6.9` (regions, wall ink), the Authoring kit (licence columns), `_Test_Suite_3.md` (F10, F11), the rules (the dev-feature build guard), `_6.13` (`_3.3` §16).

## 3. Not in E's list, same pass

- Memory notes retired after F0a3: `unity-mcp-editornotice-dialog-freeze`, `never-chain-testrunnerapi-from-editor-code` (the guards hold them).
- Skills to update after F0a3: `unity-test-run` §1, `device-session` (`Preflight()`, `Begin("mcp")`).
- `ROUND_L3.md` regenerated (this pass); `F0_brief.md` holds F0a3.
