# Markers v6 · completeness audit of `_markers.md` §2.1 (30 Dec)

This audit only reads. It checks `_markers.md` §2.1, together with §2.2, §3, §7, §8 and §10.

**Sources read in full:**
- the ten old docs `_1.2`, `_2.0`, `_2.1`, `_2.2.1`-`_2.2.4`, `_2.3`, `_2.4`, `_2.5`;
- the Unity marker runtime and Editor code (`Framework/Wall/Runtime/Markers/`, `Rules/`, `Services/.../TsPointMarker`, `TsRingMark`, `RingMarkRule`, `UIAccessibility`, `PoiEditor/Editor/MarkerConfig/`, `WallTime/Editor/MarkerTimeRow`, `Wall/Editor/WorldRows`);
- the Lab marker pages (`lab_src/src/world/*`, `core/effects.js`, `editor/*`) and `EDITOR_INDEX.md`;
- two data docs the inventory never names: `_6.0_Unity_Plan_Inputs/data.md` §5 and `_6.3_M1_Data_Kit/files.md` §2 + `schemas/markers.schema.json`.

Two read-only sub-agents read the code and the Lab. I spot-checked their key claims (`WallConfigData.cs:25`, `MarkerVisualResolver.cs:85-96`, `WorldSizeRule.cs:37`, `WallDemoHost.cs:79-83`, `LODController.cs:230`) and they hold.

**Verdict:**
- The §2.1 line references are almost all right.
- §2.1 has **31 missing items**, **14 wrong statuses or claims** and **15 contradictions** where the v6 plan re-decides or breaks something a source already decided, without saying so.
- Each item below gives its source (file:line), what it is, and the fix.

Paths are relative to `TileStories/Assets/Framework/` (code), `proj_guides/` (docs) or `proj_guides/_4.2_TileStories_Lab/lab_src/src/` (Lab).

---

## 1 · Missing from §2.1 (add a row)

### 1a · Old docs
| # | Source | What | Status to give · fix |
|---|---|---|---|
| M1 | `_2.2.4:153-164`, `_2.3:347-372`, `_2.1:768-783`, `_2.2.1:196-207` | **Live Play Mode config:** `LivePlayModeConfigPush` → dispatcher → 5 appliers (`Marker`, `Effects`, `Orientation`, `PoiLevel`, `Lod`/`Displacement`), each fingerprinting only its own columns. `LiveSyncFieldMatrixTests` has one test per Editor field. Every field U-MARK-LOOK/SIZE/STATES removes or adds must change a fingerprint and its matrix test. | CONSTRUÍDO. Add a row to B, and add "appliers + `LiveSyncFieldMatrixTests`" to the scope of U-MARK-LOOK, U-MARK-SIZE and U-MARK-STATES. |
| M2 | `_2.2.4:180, 237`, `_2.3:265-268`, `_2.0:70-74` | **`effect_defaults.preview`** is the one switch behind three Editor entries: "Add effects demo grid", "Add Hierarchy demo grid" and "Add Labels demo grid" (plus Base marker). §3 Dados removes `effect_defaults` (the Data Kit already moves `preview` out of `markers.json`, `files.md:71`), but in code the switch is a field of `EffectDefaults`. | CONSTRUÍDO (dev). §3 and U-MARK-LOOK: move `preview` to its own dev block before `effect_defaults` goes. Otherwise the demo grids die. |
| M3 | `_2.3:250-260` | **Per-level Facing Override: "weighed and rejected" dropping it.** It is fully wired, live and tested. | DECIDIDO (old). See contradiction X1. |
| M4 | `_2.3:86-89`, `_2.2.4:148`, `_2.2.1:257` | **Reveal per level** (`reveal_delay_s`, `reveal_duration_s`; deliberately per level). Fallback 0.35 s. LivingRoom staggers 0/0.2/0.5/0.8/1.0 s. | CONSTRUÍDO. Add the row. D6/D17 must say whether reveal stays (X1, X9). |
| M5 | `_2.3:240-248` | "**No starter-row seeding** for levels: levels are wall-specific." `+ Add` seeds 12 cm / 0.35 s. | DECIDIDO (old); superseded by D17 (3 fixed, seeded levels). Mark it so in U-MARK-DOCS. |
| M6 | `_2.3:342`, `:218` | `ValidateHierarchyLevelSizeRange`: soft 0.5-100 cm check, with a warning icon in the row. | CONSTRUÍDO. U-MARK-SIZE: the check must also cover the D1 ceiling/floor cells. |
| M7 | `_2.1:686-688` | Non-goal: **no Layout Group or Content Size Fitter in the marker prefab** (content fixed and bounded). | DECIDIDO. A constraint on U-MARK-SIZE: a re-layout by size must be hand-written (see X12). |
| M8 | `_2.1:694-696` | **Never rename `MarkerBillboard`**: the prefab holds its script GUID `862249da…`. | DECIDIDO. Add the row; it is a rule for every U-MARK round. |
| M9 | `_2.1:180, 199-200, 443-453` | Defaults: `facing_mode` = **always_facing_camera**, `facing_basis` view_plane, `vertical_alignment_mode` world_up (chosen by the developer). LivingRoom ships **yaw_only** (`_2.1:20`). | CONSTRUÍDO. Add the numbers to the `_2.1` §2/§4 row (D18 says "the container turns"; say how by default). |
| M10 | `_2.1:275-296` | Cut on purpose: `roll_snap_mode`, exposed pitch clamp, exposed smoothing, `badge_corner_mode`. The badge simply follows the root. | DECIDIDO. Add the row (keeps a later round from bringing them back). |
| M11 | `_2.2.1:126-129`, `_2.2.3:253` | **The ring is always a circle, never shape-matched** (PNG art exists only for the circle). | DECIDIDO (old). U-MARK-LOOK: with the vector `RingMarkRule`, say whether the ring follows the D3 kit shape. Recommendation: keep it a circle. |
| M12 | `_2.2.1:133-145` | "A category is free-form wall data, **forever**; never hardcode a category switch." Any number of categories; a hash colour if not listed. | DECIDIDO (old). D14 gives 8 colour numbers: decide what category 9+ gets (recommendation: the 1-8 numbers repeat, and the Editor warns) and that the hash colour goes. |
| M13 | `_2.2.1:147-152`, `_2.3:73-77` | **Per-POI custom symbol** (`has_custom_symbol` / `custom_symbol_key`, a PNG key). It is the only per-POI visual override. | CONSTRUÍDO; no v6 decision. D13: decide "custom symbol = a `TsIcons` key" (recommended) or "it goes". |
| M14 | `_2.2.2:105-109`, `_2.2.3:147-150` | **Status-fallback badge** (rule 4): a known status with no badge category gives a badge in the status colour with the category icon. `StatusRamp` also feeds it. | CONSTRUÍDO. See X5. |
| M15 | `_2.2.3:111-112`, `:19-24` | **`status_pct` per POI**: Status % slider, auto-spaced percentages, resolved by `status_level_key` first. `same_hue` darkens by pct. | CONSTRUÍDO. P14/D10 must say whether pct stays (recommendation: it goes; the condition is one of the steps). |
| M16 | `_2.2.1:352-354`, `_2.2.2:59, 103`, `_2.2.3:116-119` | By-key lookups: the `unknown` outline row and the `unknown_damage` badge row. "Status unknown" auto-selects both (`ApplyUnknownStatusDefaults`). | CONSTRUÍDO. U-MARK-STATES: the merged Condition table needs **one** fixed "Not known" key that both old lookups map to. |
| M17 | `_2.2.3:113-115` | "Every status level is **fully opaque**; a ring never fades." | DECIDIDO (old). Superseded by D10/D12 (lost and to-come are half transparent). Say so in the `_2.2.3` row. |
| M18 | `_2.0:79-85, 137-147` | **`FontKeyLibrary` is also the kit theme's font source**: TextCore `uiFont`, `ThemeAsset.type` roles, static atlases, `ShippedTextGlyphTests`. | CONSTRUÍDO (kit). The row ":35-59, 79-85 CONFLITO (fontes = kit)" must say that the library **stays**; only the per-wall marker font pick (`label_font_key`, "Add font") goes. |
| M19 | `_2.0:105-120` | Why the per-level label override exists: **accessibility** (one level's text stays legible). | DECIDIDO (old). When `override_label_style` goes, name its replacement (`LookText` + the D15 floor). |
| M20 | `_2.4:448` | Decision: "**Global FOV zoom over a local magnifier or a cropped camera texture**". | DECIDIDO (old). See X2. |
| M21 | `_2.4:150-153, 195`; `_2.5:119` | Clusters are sized in metres from the **largest member's symbol** (×1.2, ≥ 44 px by projection). The flat wall's lens follows its zoom so markers keep their screen size. The leader line takes the category colour × opacity. | CONSTRUÍDO. U-MARK-SIZE must carry the cluster size and the flat-wall field of view (X12). The leader line reads the D14 token in U-MARK-LOOK. |
| M22 | `_6.0_Unity_Plan_Inputs/data.md:461-467`, `_6.3_M1_Data_Kit/files.md:60-74`, `schemas/markers.schema.json` | The data plan says `markers.json` = "**every marker look** and behaviour". It moves the look keys "as they are" and plans **new** `tag_looks`, `condition_scale`, `effect picks`. | Missing source. CONFLITO with D3/D6. U-MARK-DOCS: mark it superseded. U-MARK-LOOK: the v4→v6 migration updates `files.md` §2, `data.md` §5 and `markers.schema.json`. |

### 1b · Unity code and Editor (table B/C)
| # | Source | What | Status · fix |
|---|---|---|---|
| M23 | `PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs:372-522` | **Per-place marker rows:** Hierarchy Level, Use Custom Symbol (the picker writes a PNG into the wall library, :385-421), Badge category, Has status, Status level, Status %, Status unknown. Also the read-only "Effects: …" line (`_2.2.4:227`). | CONSTRUÍDO; CONFLITO (P14, D13, D17). Add a row to C. |
| M24 | `Wall/Editor/WorldRows.cs:525, 532, 711-762` | The **1.2.8 Marker class rows are live, editable cells**: Turn Up/Face/Cap, **At least (px) 44**, Under an open control, In front (cm). Only `lift_cm` is read at runtime. | CONSTRUÍDO (Editor); Turn/min/hide MORTO at runtime. Fix C:101 ("Planned W5" is wrong) and see X7. |
| M25 | `Find/Runtime/Screen/Minimap/MinimapView.cs:126-129`; `OnTap/.../OnTapView.cs:137` | **Other consumers of the marker look:** the minimap reads `CategoryPalette` (hash colour + PNG); the On tap eyebrow uses `MarkerView.CategoryIcon` (a PNG). | CONSTRUÍDO. U-MARK-LOOK must move both (D13/D14). |
| M26 | `Wall/Runtime/Rules/CategoryPalette.cs:16-26` | A fixed category→icon map `KnownIcons` (8 entries, maritime→anchor, landscape→leaf). It breaks `_2.2.1:133` "never hardcode a category". | CONFLITO (D13, `_2.2.1:133`). Add the row; it goes in U-MARK-LOOK. |
| M27 | `Rules/SelectionAlphaRule.cs`, `Selection/SelectionHighlightController.cs:71`; `MarkerView.cs:734-735` | **Dimmed state is built** (selection dim 0.3, filter-mismatch alpha). Selected forces alpha 1 and scale 1 over the LOD hide/shrink. | CONSTRUÍDO. This is D6 "filtro = esbatido" and "escolhido". Name it as the base of U-MARK-STATES. |
| M28 | `POI_Marker.prefab:388, 635` | **The Label text is a raycast target** (`m_RaycastTarget: 1`), like the Symbol background. The tap area is symbol + label, not "o símbolo" (§2.2:167). | CONSTRUÍDO. Fix §2.2:167. D16d: decide whether the label counts as touch area. |
| M29 | `Wall/Runtime/Data/WallConfigData.cs:25`; `MarkerVisualSettings.cs:82-84`; `MarkerVisualResolver.cs:73, 92` | Code default **`marker_outline_mode = "none"`** (missing key = no ring); a ring also needs `outline_levels`. The unknown "?" badge shows whenever `HasOutlineLevels`, **even with `marker_use_badge` off**. That contradicts `_2.2.2:100` and §2.2:132. | CONSTRUÍDO. See X6. Fix §2.2:132 ("off by default" is not true for "?"). |
| M30 | `Kit/DefaultBadgeCategories.cs:32-56`; `StatusRamp.cs:32, 41-48`; `MarkerVisualResolver.cs:60, 150`; `BadgeCategoryPalette.cs:35`; `MarkerClusterView.cs:30-45, 301-310`; `MarkerView.cs:248, 322, 622` | **Look values not in the §2.2:174 list:** the badge seeds #22C55E/#F97316/#991B1B/#71717A (a 4th colour set, red-green); the stock 6-step ramp; unknown grey **#8C8F94** (not #71717A); same-hue 0.62/0.72/0.09/0.28; badge grey 0.70 and Editor #B3B3B3; hash S0.38/V0.55; cluster disc and ratios 0.58/0.5/0.32/0.14; effect margin ×1.35; label width 0.42 m; label cut at 29 characters. #E3BD72 is also written in `WallMarkerStyle.cs:154` and `MarkerDesign.cs:244`. #F2CA71 is written 6×, the ratios 6×. | ERRO (written more than once). Add them to the §2.2:174 row and to achado (4). |
| M31 | `MarkerRingView.cs:17-22`, `MarkerVisualsParser` `NormalizeLineStyle`; `MarkerDesign.cs:435-442` | Custom ring line keys (e.g. `line_wavy`) pass through to the icon library: today's only hook for the D11 wavy line. `RecomputeLevelPercentSpacing` overwrites the seeds' pct on every add/delete. | CONSTRUÍDO. Add to row B:70. Drop with the PNGs (D13). |

### 1c · Lab (table D)
| # | Source | What | Status · fix |
|---|---|---|---|
| L1 | `world/wall-loupe.js:1-22, 44, 78`, `world/loupe-plan.js:1-15` (`LOUPE_RULES` 160 pt, 28 pt gap, 84 pt/m, steps 3/5.3/8×), `world/find.js:316-323` (1.3.7 The map) | **A built Lab loupe:** a computed zoom so every pair is ≥ 44 pt apart; a "2" cluster below 44 pt that zooms on tap; names in the margins; a tap opens On tap docked; screen-reader, Fun, Text L and Reduce Motion variants; its own screen mark `fdl-disc`. | Lab CONSTRUÍDO. Missing; §2.2:170 "Lupa: nada" is wrong. It is the ancestor of D16 V2/V3 and a D18 consumer (X3). |
| L2 | `on-tap-compose.js:119-123, 146-158, 420-422`, `on-tap.js:203-204`, `world.js:90-94` | The marker while On tap is open: Show / Small dot (14 pt in a 24 pt ring) / Hide. A per-recipe `focus` (ring/pulse/spotlight/none). | Lab; CONFLITO D6 (selected = full face + 1 ripple). Add the row. |
| L3 | `editor/world-rows.js` (`pl:look`, 3.3.3), `places.js:128-133` | **Per-place and per-shape look picks** (Shows as, Point look, Region look, On tap). | Lab; CONFLITO D3. Add the row. |
| L4 | `world.js:76, 79-81, 85-100, 109-188`, `visit-time.js:18` | The Lab **draws regions** (draw-on, breathe, comet, sweep, focus spotlight). Other values: tour spotlight dim 0.55; depth-prepared place alpha 0.5, size 0.75; point at 0.75 when presence = both; reveal 0.4 s + level delay, regions staggered 0.25 s. | Lab. Fix §2.2:147 ("nada desenha" is true only for Unity). Feeds D7 / U-REGION-1. |
| L5 | `core/effects.js:294, 297-301` | Effect policy: **at most 3 loops in view**; the frame guard drops marker effects to calm, then to still. | Lab DECIDIDO. Input to D6 (the plan has no loop cap). |
| L6 | `world/time-wall.js:7-8, 41-43`, `world.js:215-218` | Condition rings and badges stay at every date (call 184 b). Pop 0.45 s. The told place is never hidden. Fun has no lost-year tag. Lost = a hollow dashed ink outline with a faint symbol. | Lab DECIDIDO. Add to row D:119; check against the D10/D12 states. |
| L7 | `places.js:24-26, 203-211`; `pointing.js:32-38, 62`; `markers.js:42` | `CAT_NONE` = white + "?" (Unity uses a hash colour). `placeRow`: the list row's category symbol (another D18 mark). Edge pointers: category dot, ranked by level, max 2. `D.wall.markers.world` (2.4 In the world). DOM markers are buttons with aria-label. | Lab. Add to D. The edge pointers are MK-8 (§9). |

---

## 2 · Wrong statuses or claims in §2.1 / §2.2
| # | Where | Is | Should be (evidence) |
|---|---|---|---|
| W1 | B:82, achado (5) | `InitialiseMarker` "sem chamador" | Used by dev code: `Wall/Dev/WallDemoHost.cs:79, 81, 83` (demo field, displacement demo, search demo). Status: CONSTRUÍDO (dev). |
| W2 | B:73 | `GetNeighborCount` "só testes" | Zero callers, tests included (`LODController.cs:230`): MORTO. |
| W3 | B:83 | `PlacePresenceRule` "MORTO no runtime" | `LifeWait` is live (`WallTime/Runtime/State/WallTimeHost.cs:148`). Only `At` and `Alpha` are dead (achado 5 has this right). |
| W4 | B:78, C:101 | `WorldClasses.Marker` "MORTO (só lift_cm)", `wc:markers` "Planned W5" | `PriorityLadder.Steps` (`Rules/World/PriorityLadder.cs:14`) also reads it, and the Editor cells are editable (M24). |
| W5 | B:85, §2.2:164 | `TsPointMarker` "disco na cor da categoria" | The colour comes from the **number** (`SurfaceRule.Category(number)`, `SurfaceRule.cs:55`, which cycles the tokens), not from a place's category. D18 needs a category input separate from the number (X13). |
| W6 | B:86, §8 D16d | `MinTapTarget` 44 = a note "nenhum token o move" | A decision recorded in code: U-CL K9a, C1-5, AT-191, "an accessibility rule, not a look" (`UIAccessibility.cs:57-59`). It is used by `TsButton:52`, `TsChip:23`, `TsProgress:120`, `ShowFrameRule:23`, `AvatarBadgeRule:20`. The token is at `Theme.default.asset:370`, not 365. |
| W7 | §2.2:167, §8 D16d | "Lab 44 e 48" | The Lab token is **48 px** (`core/theme.js:30`, call 15 B1, from Unity CardTokens.uss). 44 is only a fallback (`world.js:403, 424`, `pointing.js:38, 62`), `WORLD_DEF.marker.min` (`world.js:300`) and the loupe pair rule. `worldHit` (`world.js:452`) reads the 48 token: hit radius = 24 px. |
| W8 | D:113 | Lab priority 0 = position vs "Unity ≥ 1" | The Unity runtime also treats ≤ 0 as the row position (`MarkerHierarchyResolver.cs:189-210`, `_2.3:142-146`). Only the Editor clamps to ≥ 1 (`GlobalScene.cs:185`). It is not a Lab/Unity conflict. |
| W9 | A:51 | Clusters "cores fixas" | Code: a single-hue ramp from the dominant category colour (`MarkerClusterView.cs:214-240, 314-325`). The old doc's claim is stale. |
| W10 | D:117 | "Lab só"; "«Classic» do índice não existe" | It should be CONFLITO D3/D6: an editable look library per wall, with per-level/per-place/per-shape picks. `pt_medallion` halo, Tile disc and `mk_pin` loop at rest (`effects.js:204, 206, 219, 292`). "Classic" is a stale rename note (EDITOR_INDEX 2.4: "Classic is named Pin (P16)"), not a missing look. |
| W11 | D:112 | CONFLITO only "com as 2 tabelas do Unity" | It also conflicts with **D10/D11**: Lab altered = dashed, ruin = dotted, lost = faint broken (`places.js:36-37, 48-50`); D10 has no "altered" step; there is no wavy line. The category colour is a free hex (`world-rows.js:97`) against D14. |
| W12 | D:165 | Lab point sizes "CONSTRUÍDO só no Lab; `_4.1.8` velho" | The Lab marker is a **fixed screen size** (`size_pt` × 1/zoom, `world.js:204`; `WORLD_DEF.marker.cm` null; `lv:looks` has no cm): CONFLITO with D1. |
| W13 | D:121-122, C:107 | Lab rows / index | Missing pieces: the Lab "+ Add a level / Remove" (`world-rows.js:122-145`, call 153 e) and the index 2.2 "+ Add a level · Remove", both killed by D17. Index 2.4 "Symbols (outline ring sprites)" dies under D13. Index 2.4 "Marker looks"/default picks is decided against D3. The Lab still files `ap:world` under **1.2.11** (`tree.js:46, 49, 99, 102`; `world.js:289`) while the index says 1.2.8. The index already has no `g:8`; only `tree.js:130` keeps it. `TOPIC_RANK` is at `place-numbers.js:10`, not :8/22 (§2.2:155). |
| W14 | A:25 (`_2.0`) | "7 chaves" | 13 font keys (7 + 6 from the design system, `LabelsAndFontsHelp.cs:18-31`). Also: B:65 omits `POIAnchor` on the prefab root. |

---

## 3 · Contradictions: the v6 plan re-decides or breaks a source decision without saying so
| # | Plan text | Source already decided / built | Fix |
|---|---|---|---|
| X1 | §3 Editor/Dados and D17: level = "nome, prioridade, cm, teto/chão" | The level also carries **Facing Override** (kept on purpose, `_2.3:250-260`), Reveal delay/duration (`_2.3:86-89`), Search Keywords (they feed the search index, `_2.3:371`), Details and Spin Ring. U-MARK-SIZE says "o `MarkerBillboard` (Facing) fica como está", which contradicts §3. | Write the full kept column list in §3/D17. Recommendation: keep Facing, Reveal, Keywords and Details; Spin and the effects go under D6. |
| X2 | D16 V3: a frozen frame cropped to the zone | `_2.4:448`: "Global FOV zoom over a local magnifier or a **cropped camera texture**". The zoom was removed 23 Dec (`_2.4:182-195`). | Add one line to D16: "replaces `_2.4:448`; the FOV zoom no longer exists". U-MARK-DOCS marks `_2.4:448`. |
| X3 | D16e B (open inside the sheet), §11 "V2 tapa a parede" | The **Lab loupe is built** (L1): pick → field closes → On tap docked, a 44 pt pair rule with a "2" cluster, Reduce Motion and screen-reader variants. | Cite it in §11/§12 as the reference prototype, and say what B changes (On tap inside the sheet, not docked). Reuse `LOUPE_RULES` for the "zoom calculado". |
| X4 | D16d: "um só token = 44 pt"; `UIAccessibility.MinTapTarget` reads the token | The code records 44 as an accessibility rule that **no token moves** (U-CL K9a, AT-191, W6). The token 48 is the Lab/Unity decision call 15 B1 (W7). | D16d must say it replaces U-CL K9a and call 15 B1, then run one change across every listed user (TsButton, TsChip, ShowFrameRule…). |
| X5 | D15 "selo só com ícone"; v5 Map key: the badge only for ?, crane, clock | `_2.2.2:105-109` rule 4 (**status-fallback badge**: status colour + category icon) is built and tested (`NoBadgeCategoryPoi_KnownStatus_FallsBackToStatusColouredBadge`). The Lab gives every step its own glyph badge on a `--ts-status-*` disc, "never colour alone" (call 75 a; `places.js:38-50`, `world.js:237-241`, `city-screen.js:81-96`). | D10/D15/U-MARK-STATES: say that rule 4 and the Lab's per-step glyph badges go, and that "never colour alone" is kept by the line pattern (D10). |
| X6 | §3 Dados: `marker_outline_mode` goes | Code default "none" (M29): with the key gone, **every ring disappears**. | U-MARK-LOOK: the ring is always on (or the default changes) before the key goes; add a test. |
| X7 | D1/D15: ceiling/floor cells in 2.2 | 1.2.8 Marker class already has **At least (px) / At most** cells (`WorldRows.cs:733`, M24), and in **px**. | U-MARK-SIZE: one home. Recommendation: 2.2 owns size; the 1.2.8 Marker min becomes "≥ touch token" (read-only) in pt. |
| X8 | D16d: "pt → px pelo dpi (`WorldSizeRule.DpPerCm` já existe)" | `DpPerCm` is a **constant** `160 / 2.54` (`WorldSizeRule.cs:37`). The real screen dpi is `AppShell/Runtime/Format/AppFormatHost.cs:23` (`DpiNow`). | Fix the D16d text and the U-MARK-SIZE scope: px = pt × `DpiNow` / 72 (or dp × dpi / 160). |
| X9 | D6: repouso quieto; Reduce Motion stops the cycle | Besides the effects, these also loop or animate: **ring spin** per level (`rotate_contour`, 60°/s, `MarkerRingView.cs:82-90`); **Reveal** on scaled time (`MarkerRevealEffect`); the LOD/selection fades. No marker runtime file reads `MotionReduce`. | D6/U-MARK-STATES: spin goes (or only in Featured); Reveal and fades follow Reduce Motion. |
| X10 | D9: gold = search/result only | Today's default ring is **gold** (#E3BD72 uniform, `_2.2.3:37-41`; the stock ramp is gold to rust). The Lab condition ring is drawn in gold wall ink (`world.js:231-236`). | U-MARK-LOOK: say the gold condition ring goes (the line takes the category colour, D10), or gold means two things. |
| X11 | §12 "Filtro ligado: esbatidos… continuam tocáveis" | D:116 keeps the Lab's "alfa < 0,5 não toca" as DECIDIDO (`world.js:453`). Unity keeps taps down to alpha > 0.001 (`MarkerView.cs:659, 736`). Filter dim = 0.3. | Pick one rule. Recommendation: filter-dimmed stays tappable; only LOD-hiding/merging stops taps (`_2.4:172`). Fix D:116. |
| X12 | U-MARK-SIZE (M): "escreve o diâmetro do símbolo" | Everything reads the diameter **once**, in ApplyVisuals: ring/badge/label rects (`MarkerLayout.Apply`), label font = `SizeCm/100 × ratio` (`MarkerView.cs:188`), effect layers (`MarkerEffect.cs:15-18`), cluster diameter (`MarkerClusterView.cs:283`), the overlap/panel radius (`GetVisualRadiusWorld`, `WallPanelView.cs:634`), and the fixed root 0.30×0.15 m and label 0.25×0.06 m (prefab :51, :364). There are no Layout Groups (M7). `PxForCm` assumes a **horizontal 64° FOV** (`WorldSizeRule.cs:16`) while the AR FOV is vertical. It ignores the flat wall's zoomed lens (M21) and the foreshortening of `wall_fixed`/`yaw_only` markers seen at an angle. | Widen the U-MARK-SIZE scope: a re-layout on every size change, clusters, the real FOV, the flat-wall zoom. Consider size L. |
| X13 | D18: `TsPointMarker` gets symbol + line + badge; "nenhuma peça nova" | `TsPointMarker` picks its colour from its **number** (W5). The Lab has three other screen marks to fold in: `fdl-disc` (loupe), `placeRow` symbol, the edge-pointer dot (L1, L7). | D18: add a category colour input separate from the number, and list the Lab marks it replaces. |
| X14 | D10 lines (cheio · longo · médio · curto · nenhum) + D11 wavy | `RingMarkRule` has solid, dash_long, dash_medium, dash_short, **dotted** (`RingMarkRule.cs:10-22`), with no wavy and no "none". The Unity seeds map unknown → dotted (`DefaultOutlineLevels.cs`). | U-MARK-LOOK: add wavy and none; dotted goes or is remapped; migrate the seeds. |
| X15 | D2 "níveis globais (uma definição, tudo a usa)" + D17 "globais" vs §10 "cm por nível: parâmetros do Editor **por parede**" and §3 "2.2 = 3 níveis" | The plan contradicts itself on where the levels live (the App tab or per wall). | §10/D17: one sentence. Recommendation: names and priority global (App); cm and ceiling/floor per wall. |

---

## 4 · Minor (fold into U-MARK-DOCS)
- `_1.2:98`: build/play guard against shipping the rig in the scene. This is CONSTRUÍDO; add it to the `_1.2` §4-6 row.
- `_2.2.4:194` vs `_2.0:181`: "config is never hand-edited" vs "a direct text edit of `config.json` in lockstep". The v4→v6 migration must pick one method (recommendation: through the Editor Save, then a JSON round trip).
- `_2.2.4:280`: tests that load the shipped config reset `effect_defaults.preview` (a test isolation rule). It moves with M2.
- `_2.3:496-506`: the Tier 1 vision pass of the MarkerGallery is still outstanding (ABERTO). `_2.4:21-23`: the device walk is open. Add both to the open items.
- `_2.2.1:244`: the Hierarchy Levels (i) help says "viewing-distance sizing = future". It changes with D1.
- `_2.5:55-56`: label_only hides a lower-priority label at the cap (`ResolveLabelsToHide`). This is LOD/displacement and is fine as is.
- `data.md:484` `PlaceData.also[]` (up to 2 extra categories, Lab `places.js`): no marker meaning is decided (one colour or several?). Add it as ABERTO.

## 5 · Counts
- 31 missing items: 22 docs/data (M1-M22) + 9 code/Editor (M23-M31). The 7 Lab rows (L1-L7) are counted with the contradictions where they overlap.
- 14 wrong statuses or claims (W1-W14).
- 15 contradictions (X1-X15).
- 7 minor.

**The three most important:**
1. **X1/M3:** D17's level columns silently drop Facing Override (kept on purpose in `_2.3:250-260`), Reveal and Keywords, and contradict U-MARK-SIZE.
2. **X12 + X8:** U-MARK-SIZE is under-scoped. The diameter is read once by seven consumers. `PxForCm` assumes the wrong FOV, and `DpPerCm` is not a dpi.
3. **L1/X3:** a built Lab loupe (`wall-loupe.js`, 44 pt pair rule, docked On tap) is missing from the inventory, and D16/D16e re-decide it without citing it. Next to it: **M1/M2**, the Live Play Mode appliers and the `effect_defaults.preview` switch that the data migration would break.
