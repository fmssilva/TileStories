# E · What the older guides decided that the plan lost (2026-12-02, read-only)

- **Question:** what did the guides under `proj_guides/` decide, promise or leave as TODO that `_6.0`, the structure or `EditorIndex.json` has lost or contradicts?
- **Read:** every guide file outside `_archive/`, images and `lab_src` (five parallel readers + my own slice: `_0`, `_5.*`, `_7.1`, the to-do files, `_6.4`). Checked against `_6.0` (the 406-line file: F0, T1b, PR, L2d, M2a/b/c), the kits `_6.8`-`_6.13`, `EditorIndex.json`, `Assets/Framework`, `Packages/manifest.json`.
- **Not done:** no Unity, no tests, no Lab build. "Verified" = a file read or a grep, nothing run.
- **Marks:** **[V]** guide side and plan/code side both checked · **[V+]** re-checked by me after the reader · **[S]** suspected (one side only, or an inference).
- `_6.0:N` = line N of the current plan. Guide lines are `file:line`.
- **New fact (Architect's relay, 2 Dec):** no museum visit; the developer's printed wall is the final wall, tested this Thursday; the pilot device is his tablet. Items it changes are marked **(fact)**.

## 0 · Verdict

- The **feature** content survived well: the Lab built it, `_4.12` decided it, the index has rows.
- What got lost sits in five places:
  1. the **Lab → Unity card delta** (`_3.3`), which no block owns;
  2. **privacy, children and provenance rules** the studies set and the kits softened or reversed;
  3. the **study protocol** (`_7.1`) and the **thesis claim** (`_0`), which the plan no longer serves as written;
  4. the **legacy marker domains** (`_2.x`): built, but their device checks never ran and M3 changes their assumptions;
  5. two **invisible backlogs**: `__mixed_TODOs.md` (871 lines) and the "Para o backlog Unity" lists of `_4.11` / `_4.12`.
- The plan itself is now stale on the museum **(fact)**: item 1 below.

## 1 · Per guide (owns · status · lost)

### 1.1 Base AR and markers
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_1-1_Base_AR_status.md` | Phase-1 AR bring-up log + audit | done, history | none; pre-M0b paths |
| `_1.1_Base_AR.md` | older copy of the same log | superseded by `_1-1` | none |
| `_1.2_Marker_Positioning.md` | one 3D position + `position_verified` lock | built | "one 3D point, final" vs M3 wall units (item 24) |
| `_2.0_Labels_And_Fonts_Design.md` | label gap, size, font, per-level override | built | labels ignore text size; no minimum legible size (22) |
| `_2.1_Marker_Orientation.md` | alignment × facing, billboard | built; device Tier 2 open | landscape test never run (8); per-POI rotation vs faces (23) |
| `_2.2.1`-`_2.2.3` Marker / Badge / Outline | shape, colour, badge, `StatusRamp` | built; "not verified by eye" on device | none of weight |
| `_2.2.4_Markers_Effects.md` | 6 marker effects | built | config model superseded by M2/M3 effect looks; LOD flake (21) |
| `_2.2.5_POI_design_options.html`, `_2.2.5_Marker_Design_Archive.md` | early options | superseded | none |
| `_2.3_Marker_Hierarchy.md` | levels, validation | built | missing-level rule: index and code disagree (19) |
| `_2.4_Marker_LOD.md` | bands, crowding, clusters, FOV zoom | built; device tasks A/B open | zoom never proven on a device (8); bands tuned on a 3 m room (8); raw px (9) |
| `_2.5_Marker_Displacement.md` | 3 algorithms, leader lines | built; 1 OPEN row | size-aware overlap undecided (20); px thresholds (9) |
| `_2.5.1`, `_2.5.2` | none | 0 bytes | delete |
| `_2.6_Select_Filter_Search.md` | selection, search, filters, minimap, voice | built; 7 open items | filter tray hides "Remove filter"; stray leader line (32) |
| `_2.6.1`, `_2.6.2` | vision answers; device checklist | 9 device boxes unticked | protocol never run (8) |
| `_2.6.3__curr_plan_tracker copy.md`, `_2.6.4_…Archive.md` | stray copies | stale | a tracker copy in the root is a trap (rule 1) |
| `_2.7.1`, `_2.7.2` | vision + device handover | no results recorded | zoom H1-H7 (8) |
| `_2.7_Corrections_TODO.md` | empty tracker | no items | archive |
| `_2.8_Undo_Redo_Save.md` | 4-case undo hand test | deferred | undo never reconciles rig children (18) |
| `_2.9_Validation.md` | one question (3 lines) | unanswered in code | (19) |
| `_Test_Suite_1.md`, `_2.md` | tier lists, review 2 | superseded by `_3` | F10, F11 in no later list [S] |
| `_Test_Suite_3.md` + `ROUND_T1` | T1 chunks F1-F8 | in the plan (T1, T1b) | F8 quarantine closure (10) |

### 1.2 The card
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_3.1_POI_Card_Blocks.md` | sheet, block contract, 34 kinds | closed 2026-10-02 | poll backend, visited tick, deferred kinds, tuning-constant rows (26, 33) |
| `_3.1.1_Audit.md` | close-out audit | closed; ~25 items sent to `__mixed_TODOs` | same; the device list (27) |
| `_3.2_POI_Card_Navigation.md` | 16 nav elements, layouts, Back | closed; mostly superseded by `_3.3` §17 | old elements still registered (3) |
| `_3.2.1_Audit.md` | audit + 38-row triage | closed | LATER rows 2, 11, 12, 13 in no plan (33) |
| `_3.3_POI_Card_Styles.md` | the Lab card target vs "Unity today", D1-D8, §16 limits, §17 open | live; 6 Partly, 5 Not yet | the whole card delta (2, 3, 10, 15, 16) |
| `detail_card/DESIGN.md` (+ `DESIGN (1).md`) | a Stitch export (other fonts, palette) | superseded | conflicts with M2.0 |
| `detail_card/design_notas.md` | early PT notes | consumed by D1-D8 | none |
| `detail_card/content/CONTENT_MAP.md`, `SOURCES.md` | LivingRoom media + licences | done | credit lines on the card (34) |

### 1.3 Guide, audiences, agent, mascot
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_3.4_The_Guide_Study.md` | tour, voice, dock, camera Ask | study; half superseded | mascot budgets (12); tour under a screen reader (30) |
| `_3.5_Audiences_Study.md` | audiences, privacy, address form | model superseded | profile "never sent to analytics" (4); tu / polite undecided (29) |
| `_3.6_Guide_Agent_Study.md` | Ask: loop, tools, cost, proxy | Lab built; Unity path changed | proxy spec, eval set (17) |
| `_3.7_Mascot_Pipeline_Study.md` | picture → 3D, formats, licences | study + built record | CC BY credit, A-pose, budgets (12) |
| `_3.8_Guidance_Study.md` | scheduler, kinds, onboarding | decided 2026-11-06 | scheduler in no kit (7); "Nothing is recorded" (4); real-visitor tuning (31) |
| `_3.9_Azu_Alive_Study.md` | gestures, director, ladder | decided; Lab is truth | whisper not rendered, knock cue missing (35) |
| `_3.8_guidance_plans/plan_A`, `plan_B`, `guide_polish_plan`, `brief_round1-22` | source plans, executed briefs | done | none |
| `_3.8_guidance_plans/check_round23_blocks.md` | a card design check, in the guide folder | fix status untraced | H1-H6 card findings (34) |
| `_3.8_guidance_plans/research_tour_entertainment.md` | 21 tour-game ideas | ~6 built | the rest carry no "dropped / later" mark |
| `mascote/` | concept PNGs, 5 GLB + .blend, `rig_meshy.py` | 187 MB in git, no README | no spec; junk PNGs, `.blend1` |

### 1.4 World, design system, Lab plans
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_4.1_World_Design.md` | raw PT voice notes | stale transcript | none |
| `_4.1.1_World_Design_Research.md` | Explore research, Splines for regions | research | spline spike (11) |
| `_4.1.3_World_Editor_Spec.md` | W-Lab Editor rules + the only Region spec | half stale | Region renderer (11); per-field ↺ overrides contradict the Editor rules |
| `_4.1.4_Wall_Life_Spec.md` | K1-K6, masks, wall canvas | superseded by templates | wall canvas / occluder helpers (36); one video decoder (25) |
| `_4.1.5`, `_4.1.6`, `_4.1.10`-`_4.1.13` | W-Lab plans, log, hand-off | stale / frozen | 75 % live-wall rule (28) |
| `_4.1.7_App_Design_System.md` | fixed rules + tokens | current; knob list old | glass luminance limit, Reduce Transparency (37) |
| `_4.1.8_Markers_And_Regions_Design.md` | wall ink, region values | principles valid, presets stale | region values + 3 open Unity decisions (11) |
| `_4.1.9_Visitor_Profiles.md` | old profile model | contradicted | archive |
| `_4.1.9b_Playful_Look_Spec.md` | Playful v1 tokens | superseded by `_6.13` | none |
| `_4.1.9c_Research_Kids_Design.md` | kids research | valid | no streak / timer / loss for Fun has no guard (38) |
| `_4.1.9d_Unity_Feasibility.md` | CSS → USS, budgets | valid; §6 audits deleted files | UI texture budget (39) |
| `_4.2_Lab_Merge_Plan.md` | merge phases, calls 1-226 | the decision record: keep | token service; three-wall tracking test (6, 17) |
| `_4.2.1_Handoff.md` | merged-Lab hand-off | stale; old link, "both voice sets" | archive or one page |
| `_4.2_TileStories_Lab/README.md`, `ROUND_L2c.md` | folder map; running brief | fine | none |
| `_4.2_TileStories_Lab/ROUND_L3.md` | L3 brief | older than `_6.0`'s L3 row | regenerate before launch |
| `research/R1`, `R2`, `R4`, `R6`, `MEDIA_SOURCING.md` | 3D, video, competitors, effects feasibility, media decisions | research, valid | flash cap (13); C2PA (14); video cap (25); scene budgets (39) |
| `design_review/p33b_audit.md` | P3.3b literal audit | closed phase | archive |

### 1.5 Feature studies
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_4.3_Tour_In_The_World_Study.md` | balloon, stages, rest view | built in Lab | "< 3 flashes per second" (13) |
| `_4.4_Content_Generation_Study.md` | Make media, provenance, costs | decided; index 5.7 (M14) | C2PA + SynthID, exclusion list, input-rights gate (14) |
| `_4.4.1_Media_Platforms_And_Libraries_Study.md` | library first, licence filter | decided | the licence filter; January budget (14, 40) |
| `_4.5_Wall_Experiences_Study.md` | routes, games, moments | built | rejected "social feed" vs M14 moderation (41) |
| `_4.5.1_Route_Flexibility_And_Roadmap.md` | planner, roadmap | built; time-fit rules stale | store rating, QR link; "kept for later" list (42) |
| `_4.6_Search_And_Your_Own_Route_Study.md` | finder, My list | built | results announced to screen readers [S] |
| `_4.6.1_Visit_Time_And_The_Search_Map_Study.md` | importance, Depth, strip + loupe | decided | nothing; it supersedes `_4.5` / `_4.5.1` |
| `_4.7_Suggestions_Study.md` | facets, graph, privacy | built | Fun never consents (4); no shared counts (41) |
| `_4.8_Timeline_Study.md` | axes, TimeState | done | Steps axis absent from `_4.12` [S] |
| `_4.9_Storytelling_And_Reels_Study.md` | story, reel, cameo | built | cameo's woman voice vs Ryan · Duarte only (15b) |
| `_4.10_Map_Overlay_Study.md` | georeference, map layers | built | option ids M1-M17 clash with block names |
| `_4.11_Unity_Plan_Input.md` | domain map, data shapes, spikes | §2-§5, §8, §10 valid | Unity-tagged items without a home (5) |
| `_4.12_Decision_Sheets.md` | per-domain sheets | overview stale (structure A, nine blocks) | "Para o backlog Unity" lists (5) |

### 1.6 Editor, study, to-dos, old plan
| File | Owns | Status | Lost / contradicted |
|---|---|---|---|
| `_5.1_Editor_Tab.md` | how to build and debug the POI Editor window | live header; body describes one `config.json` + Copy to StreamingAssets | 3 open Editor TODOs (:1790-1800); dev-feature build guard rule (43) |
| `_5.1.1_Editor_Archive.md` | archive | stale | move to `_archive/` |
| `_5.1.2_Editor_Default_Icons.md` | default category + badge seeding plan | done (header 2026-08-06) | none |
| `_7.0_Domain_Briefings/*` | M2 + M2.0 briefings | current | none |
| `_7.1_Evaluation_protocol.md` | the on-site study: consent, instruments, logs | written for 3 outdoor/museum sites | instruments not in PR; in-app SUS contradicts it; sites stale (6) |
| `_0_work_plan.md` | the 6-month thesis plan: 3 walls, stages, RQ map, risks | superseded by `_6.0`, never bannered | the three-wall claim; RQ5 instrument; event taxonomy (6) |
| `___todo.md` | guide notes + rounds 19-22 checklist | all [DONE]; "still to try" steps 5-12 open | none lost |
| `__mixed_TODOs.md` | 871 lines of parked items since Sept | no file reads it | the invisible backlog (5) |
| `__Architect_Todo.md`, `__curr_plan_tracker*.md` | live to-dos | current; "M8 the pilot" is an old number | `_P0` tracker stale |
| `__Architect_Handoff.md` | the `_3.3` prototype rounds hand-off | stale (2026-11-07) | archive |
| `__Services_And_Keys.md` | accounts and keys | current | spend limits belong in R |
| `_6.4_R_Track_Checklist.md` | the developer-only tasks | stale: museum, "M8", bundle id open | refresh from the R row (1) |
| `__cond.md`, `___oliv.md` | not TileStories | stray personal notes | move out of the repo |

## 2 · Lost and contradicted, ranked

### A. Fix before the next block or this Thursday

1. **(X) [V+] (fact) The plan still plans a museum.**
   - `_6.0:134` (museum agreement, spike 1 at the museum), `:135` (museum photo + measurements), `:136` ("Immersal maps of the real wall", "one full session on the real wall"), the spike table (1, 3, 4 "museum"), §8 ("first download on the museum's Wi-Fi", "the museum's agreement"), `_6.4` items 2-3.
   - Consequences to decide, not assumed here: is "Faces (the U)" still M3's first item when the final wall is three flat prints; does spike 3 (Wi-Fi) retire with packs installed in the build; does spike 4 become "contrast on the prints, lit and shaded".
   - **Edit:** R, P, PR rows + spike table + §8 + §9 "the development wall" reworded to "the printed wall is the final wall; pilot on the developer's tablet"; `_6.4` refreshed; the 22 m U marked as scale fixture only, or kept with its reason.

2. **(X) [V] The Lab → Unity card delta has no block; P writes final cards now.**
   - `_3.3:469-471`, `:499`: nine kinds leave (Rich Text, Pull Quote, Process Steps, Fun Fact, Person, Story Chapters, Zoom Image, Show On Wall, Swatches); Inline and Patterns arrive; elements 14 → 24 with named styles.
   - Unity registers 35 kinds; the Lab 28. Index 4.3 shows "Block layouts" and "Element looks" as decided rows on a node shown built; the code has neither type. M12 (`_6.0:155`) says only "card migration".
   - Risk: §3 says Panorama content is lossless-only.
   - **Edit:** M12 + Card kit: "kind retirements (9) + Inline + Patterns + elements + per-kind preview/page settings"; P now: "no Panorama card uses the nine leaving kinds", or move the retirement migration to M3.

3. **(c) [V] Card controls and old navigation owned by no block.**
   - Not yet in Unity: Contents sheet, Section pager, Next Up, Items before More, Term page, Hints, Loading states (`_3.3:72`, `:847-880`). Index 4.6 bundles them as decided rows.
   - Seven old nav elements still registered (`Card/Runtime/Navigation/Screen/BuiltInNavElements.cs:18-61`); `_3.3:1852-1858` retires them. Four tests are ignored "after the pilot": no such block.
   - **Edit:** M12 lists both, or a card-controls block before M5 (the tour drives the card); L12 splits the 4.6 rows.

4. **(X) [V+] Privacy and children: three rules the kits reversed.**
   - **Audience in every event:** `_3.5:162-166` (profile never sent to analytics; Fun = children). The M2 kit sends `aud`, `look`, `len` (`_6.8_M2_Services_Kit/Runtime/Rules/Consent/MetricsEventRule.cs:53,102`).
   - **Fun never consents:** `_4.7:252`, `:798-804` (Portugal's age is 13; nothing needing consent runs for Fun). The index's consent row has one "Yes" for all; the plan now names guardian screens (`_6.0:145`) but no rule for what stays off.
   - **"Nothing is recorded":** the camera line (`lab_src/src/core/words.js:209`, `:211`, from `_3.8:167`) goes into the words importer; camera Ask, selfie and clip then make it false.
   - **Edit:** developer decision before M2a: `aud` recorded and said in the ethics text, or dropped outside study mode; L2d prints the Fun path; M2b permission texts reword the camera line.

5. **(c) [V] Two backlogs no plan file reads.**
   - `__mixed_TODOs.md`: the card guides' sink (`:328-406`, `:603-625`) + repo, Editor and device items. 0 references from `_6.0`, `_6.12`, `_6.15`.
   - `_4.12:95-97` + each sheet's "Para o backlog Unity"; `_4.11:504-609`. `A_coverage.md:200` flagged it; still open. Samples with 0 hits anywhere: headwear under a prop, "New medal" toast, witness quotes, caption beside the target.
   - **Edit:** one triage pass into blocks / L rounds / dropped, then archive `__mixed_TODOs.md`; each kit README gets "§Backlog from `_4.11` §8".

6. **(X) [V+] The study and the thesis claim.**
   - **In-app questionnaires:** `_7.1:284-296` says never build SUS / UEQ-S into the app (validated wording; the survey's usability contaminates the score). M13 builds "Study mode (SUS, UEQ-S)" (`_6.0:156`). The pilot uses paper, so only M13 conflicts.
   - **Instruments not in PR:** the pre/post knowledge check per wall (RQ5, `_7.1:122-155`), context questions (`:107-118`), the session log row (`:38-56`), separate photo consent (`:91-93`), instruments frozen and piloted on 2-3 people (`:26-32`), observation notes (`:185-200`). `_6.0` has 0 hits for knowledge check (as an instrument), context questions, RQ.
   - **Sites:** `_7.1` assumes Chafariz Velho, the mural and the museum, outdoors, intercept recruiting **(fact: none of them now)**.
   - **Three walls:** the thesis's generalisability claim = the same code on three structurally different walls (`_0_work_plan.md:38-49`, `:179-190`, `:2481-2487`); the mural proves an absent status axis and a non-historical lapse axis. The plan: Panorama + LivingRoom; `Apps/Chafariz`, `Mural`, `TestWall` "candidates or deleted" at M14 (`_6.0:157`).
   - **Edit:** PR row: "instruments frozen: SUS, UEQ-S, exit survey, 5-6 knowledge items for the printed wall, context questions, session log sheet, photo consent"; M13: study mode = session id + export, questionnaires stay outside, or the reason to bring them in; §9: one line on what carries the generalisability claim (M14's second wall, and which one); `_7.1` rewritten for the printed wall.

7. **(c) [V] M5's rules are mostly outside the guide kit.**
   - `_6.10/PORT_MAP.md:186-205` leaves out the guidance scheduler (`_3.8:93-115`), the catalog, the tour-from-card builder, Tell me more, saved place, tour end, leash, the gesture director and ladder. The Lab's screen-reader, Calm and Solemn gates sit in that unported part.
   - `_6.0` §5: part 2 = "mascot + Ask/tour-beat registries" only.
   - **Edit:** §5 kit row for `_6.10` part 2 names them, with its date; or M5 splits.

8. **(c) [V] (fact) The legacy marker device checks never ran; this Thursday is the wall.**
   - Zoom: "do not mark done until one mechanism visibly works on-device" (`_2.7.2:15-34`, `_2.4:21-23`). No `projectionMatrix` fallback in `Assets/Framework` [V+]; no zoom step in `_6.7`.
   - LOD bands (< 2 m all, < 7 m 15, beyond 5; `WallConfigData.cs:684-686`) were tuned in a 3 m room.
   - Unticked: `_2.6.2:16-29` (9 boxes), `_2.4:463-470`, `_2.1:785-798`.
   - The plan never names LOD, clusters, displacement, orientation or zoom [V+: 0 hits each]; the index keeps them "as they are" (M3).
   - **Edit:** the Thursday list + the `device-session` skill gain one "legacy marker walk" (zoom H1-H7, bands at 1-5 m, landscape labels, taps on small markers); M3 row: "LOD bands re-tuned for the wall".

9. **(X) [V] Crowding and displacement thresholds are raw pixels; the pilot is a tablet.**
   - `_2.4:114` (40 px), `_2.5:52-55`, `_2.6:99` (60 px); no dpi scaling in `Wall/Runtime`.
   - §6 demands four formats.
   - **Edit:** M3: thresholds in pt or scaled by a reference height, with a migration; in the four-format visual test.

10. **(c) [V] Quarantined tests tied to work no row names.**
    - 33 `Ignore("redesign: …")` in `Framework/Card`; 27 name "M2 - the card onto the global tokens G1-G43" (D1's contrast guarantees, `_3.3:27-35`). The M2 row has no card restyle; only `__Architect_Todo.md` (M2.0c) does.
    - `_Test_Suite_3.md:133`, `:206`: F8 closure was due "by M2.0 step 4/6".
    - T1b now says "each quarantine entry names its block" (`_6.0:144`): this is the content of that step.
    - **Edit:** M2b (or M2.0c) row + gate: "the card onto the global tokens; the card quarantine closed or re-dated".

### B. Fold into the block that owns them

11. **(X) [V] Regions: no renderer deliverable; Splines arrives at M10.** `_4.1.3:84-179`, `:238-243`; `_4.1.8:70-115`. Index row `region-shapes-and-knots` is M3; `_6.9/PORT_MAP.md:49` leaves `wallPath` unported; §8 lists Splines at M10. **Edit:** M3 + `_6.9`: region drawing with the mesh decision; Splines to M3 or "own mesh"; L3 says which `_4.1.8` values survive.
12. **(c) [V] The mascot's asset facts.** Budgets (`_3.4:457`: 5-15k triangles, < 50 bones) vs the Lab's 22-24k models (`_3.7:197`); all five are Meshy free tier, CC BY 4.0, credit required (`_3.7:185-186`); arms fused to the coat, lift 65° at most (`_3.7:221-225`). 0 hits for Meshy, triangle, A-pose in the plan [V+]. **(X) [S]** P's fallback "the Lab's 2D mascot as a billboard" (`_6.0:135`): the 2D sources were removed (`_3.7:13-14`). **Edit:** the mascot spec (P) carries budgets, clip list, morphs, the credit line, A-pose yes/no; fallback reworded to "the Lab's GLB as it is".
13. **(X) [V+] Flash cap.** `_4.3:346`, `_4.5:571`, `R6:356`: under 3 flashes per second (WCAG 2.3.1); the Lab's build checks it. The M3 kit declares `flicker_hz` 0-5 (`_6.9_M3_Wall_Kit/Runtime/Rules/WallLife/WallLifeLookRule.cs:64`). 0 hits for "flash" in the plan. **Edit:** `_6.9` range 0-3 + a test; M6 scene validator; a §8 Accessibility line.
14. **(c) [V] Media provenance and licence rules.** C2PA / SynthID machine marks on shipped AI media (`_4.4:337`, `:443`; `MEDIA_SOURCING.md:50`): 0 hits anywhere; only the visible label is covered. Licence filter (`_4.4.1:75-78`: CC0 / PD / CC BY only; store assets never as AI references) and provider exclusions (`_4.4:442`): no rule row. **(X) [S]** "licences are warnings until publish" also softens the input-rights gate (`_4.4:438-441`), yet sending a partner's image to a provider cannot be undone. **Edit:** R: "AI Act Art. 50: label + machine mark"; M14 5.7: Generate off for unknown input rights; `MediaReadyRule` warns on NC / ND / SA.
15. **(c) [V] "Follow the phone" mode.** `_3.3:249`; index row tagged M2.0 (built), `ThemeModeRule.cs` has no system step [V+]. **Edit:** M2b a11y + the Plugins line.
    - **15b (X) [V] Cameo voices.** `_4.9:1095-1100` and `_4.12:523`: a woman's cameo is Sonia · Raquel; §9: Ryan · Duarte only. **Edit:** §9 exception, or cameos use the set voice.
16. **(X) [V] Reduce Motion has two homes.** The card reads its own `container.reduce_motion` (`CardConfigData.cs:352`); the 3D block's Auto Spin ignores it (`ModelTurntableBlockView.cs:37`); M2 builds the OS switch in Services. **Edit:** M2b: the card reads Services' motion level; the field migrated; a test.
17. **(c) [V] Ask and voice services.** Proxy requirements (`_3.6:153`, `:174`: session token, rate limits, budget alert; first token by 2.5 s, stop at 8 s): M15 says only "key off the device". The 50-question pt-PT / EN eval (`_3.6:146`): 0 hits. The live-voice token service (`_4.2_Lab_Merge_Plan.md:113-118`, "not to be forgotten"): 0 hits. **Edit:** M15 row lists the proxy's requirements + the speech token; M5 gate: N saved Ask cases run by hand.
18. **(c) [V] Undo does not reconcile the Scene rig.** `_2.8:9-13`; `RigLifecycle.cs:21-24` skips missing children. Matters more with per-document undo. **Edit:** M2c or M3: add/delete place undo + 2 tests.
19. **(X) [V] A place with a missing level.** Index 2.2: "falls back to the last level"; code: a 12 cm `Fallback` (`MarkerHierarchyResolver.cs:55`); `_2.9` asks for a blocking validator. **Edit:** M3 "markers' new rules" + the severity; delete `_2.9`.
20. **(c) [V] Size-aware overlap: an open developer decision** (`_2.5:27`, `:293-297`). On tap and place numbers add more boxes. **Edit:** the M3 briefing decides.
21. **(c) [V] Two flakes with unknown cause, tracked only in old guides** (`_2.2.4:45`, `_2.1:9`, `_2.6:266`); both tests run unmarked; M3 rewrites that tap path. **Edit:** M3 step 1.
22. **(c) [V code, S design] Wall labels and accessibility.** No minimum apparent label size; the text-size step does not reach wall labels (`_2.0:105-120`). **Edit:** M3 Label look + the contrast spike.
23. **(X) [V] (fact) Flat-wall assumption vs faces.** `_2.4:102-108`, `_2.1:202-206`: coplanar markers, per-POI rotation; the kit never names LOD, displacement or clusters at a corner. Lower priority if the final wall is flat prints (item 1). **Edit:** M3 + `_6.9`: facing from the face frame; groups per face.
24. **(X) [V] Position model.** `_1.2:100-113` "final: one 3D point" vs kit `PORT_MAP.md` §9 (wall units on plane walls). **Edit:** one line on the verified lock for plane walls; banner on `_1.2`.
25. **(c) [V] Videos at once.** `_4.1.4:111`, `R2:273-288`: 1-2 players, stacked-alpha check under AR. No cap in index 1.5 or the effect rules. **Edit:** M2a policy row (default 1); spike 2 names stacked alpha.
26. **(c) [V] Poll results.** `IPollResults` has no implementation; 0 hits in plan and index. **Edit:** M13 senders, or §9 "own choice only".
27. **(c) [S] Card device checks have no Thursday** (`__mixed_TODOs.md:333-371`: place_in_ar size and drift, gyro, Android Back; "bold text" 0 hits). **Edit:** the M2 Thursday or the M12 gate.
28. **(c) [V] "75 % of the screen stays the live wall (55 % with a card)"** (`_4.1.9c:105`, `_4.1.13:91`): no gate. **Edit:** M2b gate, four formats.
29. **(c) [V] How the guide addresses the visitor in pt-PT** (tu / polite; `_3.5:168-199`, "to decide"): 0 hits. **Edit:** one question before the 15 Jan text freeze.
30. **(c) [S] The tour under a screen reader** (`_3.4:235`, `_3.8:140-141`). **Edit:** `_6.10` part 2 + M15's pass names the tour.
31. **(c) [V] Tuning with real visitors** (`_3.8:267-268`: tips per 15 min; `_3.9:39`). **Edit:** PR: one observation line from the session file.

### C. Decide once, in one line

32. `_2.6:257-265` small UX items (stray leader line, hidden "Remove filter", centre-only zoom) [S] → M3 / M10.
33. `_3.2.1` LATER rows (per-point nav override, reopen memory, breadcrumb for block full screens); nine PROPOSED options never judged (`_3.3:1859-1863`: Transcript, double tap to zoom, Resume…); deferred kinds; five tuning constants without rows (rule 4b) → L12.
34. Credits reachable on the card for every picture; `check_round23_blocks.md` H1-H6 (pins at 2.19:1, quiz right/wrong by colour alone) [S] → M12 gate / L12.
35. Whisper recipe, knock cue (`_3.9:148`, `:153`) [S] → P voices; M2 cue list.
36. Wall Life authoring helpers (`_4.1.4:67-97`) → L3: retire or M14.
37. Glass blur ships only with the luminance test; Reduce Transparency → Solid (`_4.1.7:103-108`) → M15.
38. Kids' reward rule (no streaks, timers, loss; `_4.1.9c:57-58`) [S] → Games kit: a rule test.
39. Budgets §8 lacks: draw calls, triangles, texture memory (`R1:339`, `_4.1.9d:54-56`) [S]; the old plan's "≥ 25 fps" target (`_0_work_plan.md` §13) is replaced by "frame p95", with no number written yet.
40. January media budget and caps; paid Gemini tier (`_4.4.1:524-530`, `:96`) [S] → P.
41. "What other visitors chose" (`_4.9:447`, kept in `_4.12:688`) and M14 "social switches + moderation" vs the studies' no-shared-data / no-visitor-content rule (`_4.7:800`, `_4.9:1052`) [V] → drop, or name the sender and R.
42. Store rating, a QR / app link opening a wall or place (`_4.5.1:421-423`); "kept for later" lists (Node Graph, ring wall, outdoors) [V] → one "after M15 / not planned" list in §9.
43. `com.immersal.core` unpinned (`Packages/manifest.json:4`, a bare git URL; `__mixed_TODOs.md:657`) [V+] → §8 Repo: pin to the lock's commit.
44. Per-language place names: `POIData.name` is one string (`WallConfigData.cs:553`; `__mixed_TODOs.md:733`) [V+ code; S whether M2's cells cover it] → name it in M2a's words line.
45. A USS lint test for silent import mistakes (`__mixed_TODOs.md:664`) [S] → F0's guards.
46. Bystanders in keepsakes (`R6:367`); the R row covers Ask frames only [V] → R + M11.
47. Editor TODOs: apply a starter to every empty place, preview a preset, narrow window (`_5.1:1790-1800`) → M2c or dropped.
48. A tracker on a second, different wall (`R6:452-512`; `_4.2_Lab_Merge_Plan.md:251`) [V] → joins item 6's decision on the second wall.

## 3 · Stale guides a builder could wrongly follow

| Guide | The trap | Superseded by | Proposal |
|---|---|---|---|
| All `_1.x`, `_2.x`, `_3.1`, `_3.2`, `_5.1` body | pre-M0b paths; "one `config.json`", "Save → Copy to StreamingAssets"; `adb logcat -s Unity` | `_6.0` §3, §4.6; `_6.2_M0b_Move_Map` | one banner line each; fix the device steps when they move into `device-session` |
| `_0_work_plan.md` | Firebase, 2D mascot, "no multiplayer", "no day/night", profiles tourist / student / academic / child, `x_norm` schema | `_6.0` whole | archive after lifting §1 (three walls), §7 analytics list, §8 RQ map into item 6 |
| `_7.1_Evaluation_protocol.md` | three outdoor / museum sites, council notice | **(fact)** | rewrite for the printed wall; keep §3, §5, §8, §12 |
| `_6.4_R_Track_Checklist.md` | museum tasks, "M8", bundle id open | `_6.0` R row | refresh (already listed in the row) |
| `_1.1_Base_AR.md` | older copy of `_1-1` | `_1-1` | archive both as history |
| `_2.5.1`, `_2.5.2`, `_2.7_Corrections_TODO.md`, `_2.8`, `_2.9` | empty or chat fragments | items 18, 19 | delete after lifting |
| `_2.7.1`, `_2.7.2`, `_2.6.2` | old block numbers; unrun device lists | item 8 | merge into `device-session`, archive |
| `_2.2.5_*`, `_2.6.3__curr_plan_tracker copy.md`, `_2.6.4_*`, `_5.1.1_Editor_Archive.md` | old designs; a second "tracker" in the root | — | move to `_archive/` |
| `_2.2.4` effects config | per-level Ripple / Halo slots | M2 effect looks + M3 `EffectDirector` | archive when M3 lands |
| `_3.1`, `_3.2`, `_3.1.1`, `_3.2.1` | old nav, `CardStringTable`, `PlayerPrefsCardStateStore`, the nine leaving kinds | `_3.3` §17, `_6.0` §3 | archive; first lift `NavBackRule`, `NavScrollRule`, the gesture rule into the Card kit |
| `_3.3_POI_Card_Styles.md` | "one theme, two modes", "five tabs", "looks per audience", every "Unity today" line | `_6.13`, the index, `_6.10` | cut to "Card kit input" (§1, the delta table, §8, §10, §17); move §16 (measured Unity limits) to `_6.13` |
| `detail_card/DESIGN*.md`, `design_notas.md` | another font and palette | M2.0 | archive |
| `_3.4` §2, `_3.6` §2 + §7, `_3.7` §2 + §6-7 | Azure / ElevenLabs voices, Cloudflare Worker, Rive, Spine | §9 (Ryan · Duarte, dev key, one 3D source) | header "historical"; keep `_3.6` §2-3 as the M15 proxy's input |
| `_3.5` §3 | Family / Explorer / Expert; look per audience | Expert / Fun × Depth; style apart | archive; keep §3.8-3.9 as open inputs |
| `_3.8:255-259`, `_3.9:55`, and the studies' "Unity path" notes (`_4.8:1078`, `_4.9:699`, `_4.10:512`) | ScriptableObject catalogs, `Runtime/Circuits` | authored JSON per document (§3) | banner; fix the same note in the index's `unity` fields (L5) |
| `_3.8_guidance_plans/` | executed briefs | — | archive the folder; keep `research_tour_entertainment.md` §4 as M7's backlog; move `check_round23_blocks.md` to the card |
| `_4.1_World_Design.md`, `_4.1.5`, `_4.1.6`, `_4.1.9`, `_4.1.9b`, `_4.1.10`-`_4.1.13` | W-Lab tokens, six tap styles, Pointing 1-8, "Ages 7-11" | `_6.13`, `_6.14/R3_ontap`, `_6.9`, index 1.3 | archive all |
| `_4.1.3`, `_4.1.4`, `_4.1.8` | per-field ↺ overrides; "no attention budget"; nine region presets | `_6.0` §7, the M3 loop cap, index 2.3 | merge the Region spec and the wall-ink principles into `_6.9`, archive the rest |
| `_4.2.1_Handoff.md`, `__Architect_Handoff.md`, `__curr_plan_tracker_P0.md` | old artifact link, "no Unity until told", "both voice sets" | `CLAUDE.md`, `__AI_Architect.md`, `_6.0` | archive |
| `_4.5`, `_4.5.1`, `_4.6` S3 | "Classic 30 ± 3 min", automatic cuts, the two-band map | `_4.6.1` v1 | banner pointing to `_4.6.1` |
| `_4.10` | option ids M1-M17 read like blocks; Cesium, Google photo city | `_4.12` §4, M9 | banner; fix `_4.11:545` ("M13 Unity" = the map screen) |
| `_4.4`, `_4.4.1`, `MEDIA_SOURCING.md` | prices, $10 caps, build blockers | the M2 kit's credits answer; licences as warnings | merge the licence columns into the Authoring kit; archive the price tables |
| `_4.11` §6 + §9, `_4.12` overview | structure A, nine blocks, `classic` | `_6.0` §1-§4 | banner; `_4.12` refresh is already in L2c |
| `ROUND_L3.md` | older than the L3 row | `_6.0` §5 | regenerate before launch |
| `_Test_Suite_1.md`, `_2.md` | old tiers | `_3` | copy F10, F11 into `_3` §9, archive |
| `mascote/` | no README: which GLB, which licence | the mascot spec | add one, or let the spec own it; delete `.blend1` and the junk PNGs |
| `__cond.md`, `___oliv.md` | not this project | — | move out of the repo |

## 4 · Checked and covered (not lost)

- Tracking-loss states, speech backend, visitor strings, thermal run, marker tap → card, Reduce Motion gate.
- Make media flow, record shape, credits page, second reviewer row, georeference, no GPS, open map data only, rest view, Linked places, importance 1-10, Depth names, crowd rule, voice search, Forget.
- 45 s phone-up comfort, Coming soon, safe standing spots, device tiers, flat wall without AR, AI and Reconstruction labels, still fallback.
- Bluetooth / call audio interruption (M2b), QR fallback for tracking (spike 1's plan B), time-to-new-wall (M14), synonyms (built: `Find/Runtime/Data/SynonymGroup.cs`), the dev-feature build guard (built: `AppShell/Editor/Build/DevFeatureBuildGuard.cs`; the rule itself lives only in `_5.1:564-580`: lift it to the rules when `_5.1` is cut).
- Rounds 19-22 of `___todo.md`: all [DONE].
