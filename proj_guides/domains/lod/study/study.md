# LOD on the wall · study (29 Dec)

**Scope:**
- how many marks show at once, by distance and zoom;
- names: when, how long, collisions;
- clusters and «+N»;
- «Places here»;
- what hides under a panel;
- priority.

The mark itself (shape, size in pt, states, regions) is the markers domain: `domains/markers/study/study.md`. This study builds on its §2.3-§2.4 and takes them over.

**Prints:** `img/` (real Panorama photo, 36 places from the data, 4 looks, phone 390×844 + tablet 1180×820). Source: `img/_src/` (`node capture.js`). The bottom-left caption on each screen gives in view / shown / «+N».

---

> ## Tens de decidir (só isto)
> *(rec. = what the rounds follow if you don't answer)*
>
> 1. **Do the LOD parts of the markers study move here, and leave it?** These are its D5 (clusters), D6 (never hide), D7 (presence), D10 (leader line) and its §2.3-§2.4.
>    - **rec.: yes.** The markers study keeps D1-D4, D8, D9, D11 and D12.
>    - Its D4 (`place.priority`) becomes question 5 here.
> 2. **Should one pure rule (`LodPlaceRule`) replace today's 6 mechanisms and 5 opacity writers?**
>    - The 6 mechanisms: distance bands, count cap, shrink, cluster, force displacement, the label Tuck.
>    - **rec.: yes** (§3.1).
> 3. **When does each level show?**
>    - **rec.:** Hub and Landmark always (the collision decides); Detail only when S ≤ 2.5 m.
>    - S = the width of wall seen at that mark's depth, divided by the flat wall's zoom.
>    - Change to markers D7: there, Landmarks showed only at S ≤ 6 m. Print `far_tablet`: with that rule a tablet at 8 m showed 1 of 16 places.
> 4. **What box collides: the drawn mark or the 44 pt touch area?**
>    - **rec.: the drawn mark, at least 24 pt.** The 44 pt touch goes to the nearest centre. This follows WCAG 2.5.8.
>    - With 44 pt boxes, the mid view showed 3 of 12 places.
> 5. **How is importance stored inside a level?**
>    - **rec.: `place.importance` = high / normal / low (empty = normal).** It replaces the integer `place.priority`.
>    - Order: never-hide › level › importance › `place_order` (stable).
>    - No «nearest to the screen centre» tie-break: it flips while the visitor pans.
>    - The migration from 5 levels to 3 loses nothing: old levels 3/4/5 become Detail high/normal/low.
> 6. **Degrade before hiding?**
>    - **rec.: yes.** A name drops first.
>    - A Landmark chip with no room shows as its dot. Prints `mid_*`: the 3 dots on the right are Landmarks.
> 7. **Is there a ceiling on marks per screen?** **rec.: phone 12, tablet 20** (tune on 20 Jan).
> 8. **How is «+N» shown?**
>    - **rec. A: one screen pill «+N places here»** (TsChip, kind suggestion) that opens «Places here».
>    - No cluster disc, and no «+N» on a neighbour (it reads as that place's count).
>    - «+N» on zone labels comes later, when zones are drawn. Print `opt_plus_phone`.
> 9. **What is «Places here»?**
>    - **rec.:** a kit sheet listing every place in view (shown and hidden), in rule order.
>    - A row opens that place's On tap (chosen = shown).
>    - It is also the screen reader's way in.
>    - The pill is hidden when N = 0, while a panel or sheet has the focus, and in a Find game.
> 10. **Which name goes on the wall?**
>     - **rec.: `short_name`** (the field and its Editor row exist; it is empty on all 36 places).
>     - 27 of 36 Panorama names are over 22 characters, up to 63.
>     - Never an ellipsis and never cut. Too long with no short name → the name drops and the mark stays. The Editor warns.
>     - Print `opt_names_phone`.
> 11. **What never hides, and what happens under a panel?**
>     - **rec.:** these never hide: chosen, pinned, featured (Guide/route), search hit, game target.
>     - Other places under an open panel hide and are not counted in «+N».
>     - The chosen place under a panel pins to the edge: today's `WorldLayer.Tuck`, moved into the rule.
> 12. **Leader lines?** **rec.: none** (markers D10). A name always sits beside its mark.
> 13. **Visitor setting?**
>     - **rec.: no new key.** The existing `wall.labels` (declared, no reader) gets this rule as its reader.
>     - Off = marks only; the chosen place keeps its name.
>     - The text size already makes names larger, so fewer fit, and «Places here» covers the rest.
> 14. **Before 20 Jan?**
>     - **rec.:** the pure rule + EditMode tests + data (`short_name`, importance) before 20 Jan.
>     - It is wired into the app after U-MARK-1, so the tablet session can tune it.
>     - The big deletion comes after you OK the prints.

---

## 1. What exists

### 1.1 Unity (`TileStories/Assets/Framework/Wall/…`)
- **`Runtime/Markers/LODController.cs` (872 lines) runs every 0.2 s.** In order:
  - cull by the camera cone;
  - real distance per mark (÷ flat-wall zoom);
  - bands (<2 m all, <7 m 15, beyond 5);
  - crowding at 40 px, with 5 responses (default hybrid: shrink, then cluster at ≥ 5 neighbours);
  - the count cap;
  - a fade of 0.3 s;
  - then step 8 = displacement.
- **Displacement:** `Rules/MarkerOverlapResolver.cs` (890 lines).
  - 3 algorithms; force-directed is the default.
  - Leader lines (`MarkerLeaderLine`).
  - Tie-break `symmetric` (`DisplacementTieBreakStrategy`).
  - `PriorityLadder` (panel › Azu › marker › label) exists, but does not order marks.
- **Clusters:**
  - `ClusterGrouping` (union-find, chains);
  - `MarkerClusterView` (432 lines: pie + «+N», sized in metres);
  - `MarkerClusterSelectable` and `POI_Cluster.prefab`.
- **Opacity has 5 writers on `MarkerView`:**
  - visible (LOD);
  - selection (`SelectionHighlightController` / `SelectionAlphaRule`, the search filter);
  - density (shrink);
  - content shown (`WallArSessionHost`);
  - given way (`WallPanelView` and `PlaceWorldGroup`: others under a panel).
  - The `WorldLayer.Tuck` also moves the chosen mark to the panel edge and hides its label.
  - So "is this mark visible?" has 6 owners.
- **Data:**
  - `lod_settings` and `displacement_settings` are in no wall file: code defaults only.
  - Priority exists only per level (`hierarchy_levels[].priority`, 1-5).
  - `short_name` exists on places (Editor row in SpecificMarker); none is filled.
  - Panorama: 5 L1, 12 L2, 12 L3, 5 L4, 2 L5; 3 zones (sections).
- **Editor:** Global Scene › LOD (`POIEditorToolWindow.LodZoom.cs`, 319 lines + help 201) and Displacement (161 + help 184); demo field, Live LOD readout, Suggest Values.
- **Visitor:** `wall.labels` is declared in `WallRegistrations` with reader «later». Nothing reads it.
- **Tests:** 50 test files name these classes. About 3,900 runtime/Editor/Dev lines are in Displacement/Cluster/DemoField/Lod/LeaderLine files.

### 1.2 Lab (`lab_src/src/world/`)
- **`labels.js` `labelsPlace`:** candidate positions (look's place, right, left, above, below, 4 corners).
  - Lower priority gives way.
  - It keeps off chrome (hard boxes) and models.
  - A name with no room is hidden.
- **No mark LOD and no clusters on the wall.** Clusters exist only in the search loupe (`loupe-plan.js`: 44 pt, leader-based, no chaining).

### 1.3 Decided on paper
- WM-04: LOD by distance, marks only.
- WM-05: a name under an open panel hides.
- WP-48: the ladder.
- WM-03: the lower-priority one gives way.
- WP-54: the anchor never hides while its panel is open.
- `_4.1.8` §3: labels measured from the mark's centre, never covering their own mark.
- Markers study §2.3: one placement rule (Mapbox model), presence by S, «+N» by zone or neighbour.

### 1.4 What is wrong today
- **Six mechanisms with one goal («don't overlap») fight each other.**
  - Shrink changes the size that displacement measures.
  - Clusters leave displacement.
  - Tuck moves marks that displacement also moves.
  - It was never tuned on a device (`_2.4` §7.6 still open).
- **Metres to the visitor are the wrong unit.** The same 3 m shows a different width on a phone and on a tablet, and on the flat wall with zoom.
- **Displacement moves a mark off its place.** A mark is the place, so it should not be pushed.
- **The cluster pie jumps with tracking jitter** (Azuma 2003). Its «+N» says nothing about what is inside.
- **Names: no short form.** 27/36 Panorama names do not fit one line of a chip.

---

## 2. Critique of the markers study's draft (what changes here)
| Markers draft | Problem (seen in the prints) | Here |
|---|---|---|
| Landmark shows at S ≤ 6 m | a tablet at 8 m showed only 1 Hub on an empty strip | Landmark always; collision + cap decide |
| 44 pt touch box collides | mid phone: 3 of 12 shown; 2 Hubs 27 cm apart could never both show | drawn box ≥ 24 pt collides; the touch goes to the nearest centre |
| tie-break: nearest to the screen centre | the order flips while panning → blinking | stable `place_order` |
| `place.priority` integer | a free number to invent per place; no Editor meaning | 3-step importance; a lossless migration |
| «+N» badge on the nearest visible neighbour | reads as «Sé has 7 things» | one screen pill + «Places here» |
| one S for the view | the LivingRoom is a 3D room (marks up to 30 cm off the wall) | S per mark at its own depth |
| no cap | at 1.4 m on the tablet, collision alone lets ~40 through | cap 12 / 20 |

**Far view on the phone** (markers agent's note: «mostly blank plaster»):
- In portrait, a 114 cm wall at 8 m is a 49 pt strip, so 2 of 16 places fit (`far_phone`).
- Accepted: that is what the camera sees.
- The pill tells the visitor «+14 places here» and the list answers. No special far mode.

---

## 3. Recommended model

### 3.1 One pass: `LodPlaceRule` (pure, `Wall/Runtime/Rules/World/`)
It runs in the `WorldLayer` frame pass (LateUpdate, after the camera pose), at 5 Hz. The fades run every frame.

**Input:** per place:
- screen point;
- depth;
- level;
- importance;
- `place_order`;
- flags: chosen, pinned, featured, hit, target, time state, filter match;
- measured mark box and name box per form.

The keep-out boxes (screen band chrome, open panels, Azu, sheets) and the screen class (phone / tablet) are also inputs.

**Output per place:**
- `Hidden`, `Dot`, `Full` (medallion / chip), or `EdgePinned`;
- name side: below, above, right, left, or none;
- plus the «+N» count and the in-view list.

**Steps:**
1. **In view:** in front of the camera, inside the screen, its wall face not back-on.
2. **Present:**
   - never-hide → yes;
   - Detail only if S_mark ≤ 2.5 m;
   - under a keep-out → no (not counted).
3. **Order:** never-hide › level (Hub, Landmark, Detail) › importance › `place_order`.
4. **Marks:**
   - Each takes its drawn box (≥ 24 pt) plus a 4 pt gap.
   - No room → a Landmark tries its dot form → otherwise hidden.
   - Stops at the cap (phone 12, tablet 20); never-hide marks pass the cap.
5. **Names, after all marks, in the same order:**
   - Hub: below › above › right › left.
   - Detail named (chosen, or S ≤ 1.5 m): right › left.
   - The Landmark chip is its own name.
   - The last side is tried first; no room → no name.
6. **Stability:**
   - a mark already shown gets 15 % box slack;
   - a change commits after 2 agreeing cycles;
   - fade 250 ms (Reduce Motion: fade only).
7. **«+N»** = in view, present-able, not shown, and not under a keep-out.

**MarkerView only draws** what it is told. Search dim, time ghost and the interest filter are inputs to the rule, not more opacity writers:
- a filter mismatch = `Dot` at 40 %;
- the time states come from the Tempo domain.

### 3.2 Importance and levels
- **The level is the look** (markers domain): Hub medallion, Landmark chip, Detail dot.
- **Importance is the order inside a level:** high / normal / low.
- **Migration of the 5 old levels:**
  - 1 → Hub;
  - 2 → Landmark;
  - 3 / 4 / 5 → Detail high / normal / low.
  - A pure migrator in `WallDataFiles`.
- **Data to set by hand:** Castelo vs Sé (27 cm apart, both Hubs) → Castelo high. Otherwise `place_order` lets Sé win (prints `mid_*`).

### 3.3 Names
- The text is `short_name`, else the name. Never cut or ellipsised.
- At most one line: chip 14 pt (≤ ~22 characters on a phone), Hub plate 15 pt display.
- No leader line. `_4.1.8` §3 rule: a name never covers its own mark.
- `wall.labels` off → no names except the chosen place.
- **Text size (L, XL):** bigger boxes → fewer names; Hubs and the chosen place keep theirs.

### 3.4 «+N» and «Places here»
- **The pill:** the kit `TsChip` (suggestion) with a pin icon, value «+N», text «places here» and a chevron.
  - It sits above the nav bar, centred in the screen band (`ScreenBandRule` row).
  - It counts the places in view only; it updates with the 2-cycle commit (no ticking).
- **The tap opens «Places here»:** `TsSheet` (Half) + `TsList` / `TsListRow` with `WallDot`.
  - Title «Places here»; sub-line «N in view · M on the wall · come closer to see more».
  - Rows in rule order.
  - A row tap → the router opens that place's On tap (`PlaceSelect`). It becomes chosen, so it shows on the wall.
- **Not shown:** N = 0; during a Find game (it would give the answer); while a panel or sheet is focused (the panel is the focus).

### 3.5 Under a panel
- **Others under an open panel, Azu or a sheet:** hidden (fade), not counted.
- **The chosen place under its own panel:** pinned to the panel edge with the Helpers edge glow and chevron. This is today's `WorldStackRule.Tuck` math; the rule now owns the decision.
- **A laid piece over a mark:** depth, not LOD (`SinkUnder`, world-container §20g). Unchanged.

---

## 4. The six dimensions
| Part | Design + kit | Code (one owner) | Editor | Data | Settings | Navigation |
|---|---|---|---|---|---|---|
| Who shows, form, name side | marks = markers domain (`TsPlaceMark`, `TsChip` wall variant) | `LodPlaceRule` (pure, EditMode); run by `WorldLayer`; `MarkerView` draws only | 2.5 In the world › **LOD** (replaces the LOD + Displacement sections): Details show when the wall seen ≤ (m) · Detail names when ≤ (m) · Gap (pt) · At most on screen (phone · tablet) · ▶ «Who shows» on the Panorama demo stage + readout (in view / shown / +N) | `markers.json › lod {detail_shows_m 2.5, detail_names_m 1.5, gap_pt 4, cap: {phone 12, tablet 20}}`; empty = framework default; `lod_settings`, `displacement_settings` and `demo_field` keys removed (ignored on load) | — | — |
| Importance | — | rule order | 3 Places table: column **Importance** (high / normal / low) | `place.importance` (new; empty = normal); migrator from 5 levels | — | — |
| Wall name | `TsChip` / plate text, one line | rule reads `PlaceText` short-or-full | 3.3 a POI › Short name (exists) + a warning if the name is > 22 characters with no short name | `place.short_name` (exists; fill 27 Panorama places) | `wall.labels` (exists; reader = the rule) · text size | — |
| «+N» pill | `TsChip` suggestion + value (kit, no new part) | rule count → `ScreenBandRule` row | read-only row «+N pill» in 2.5 › LOD | — | — | tap → «Places here» |
| «Places here» | `TsSheet` Half + `TsList` / `TsListRow` WallDot | a small page, `PathPage` of the sheet skeleton | — (no options) | — | — | path `wall/places-here`; Back closes; a row → On tap of the place |
| Under a panel | Helpers edge glow (`EdgeIndicatorView`) | keep-outs from `WorldLayer` (panels, Azu, sheets, chrome) | read-only «Who gives way» (exists) | — | — | — |

**App tab demo (rule 8):** «Who shows» on the Panorama demo stage. Each ▶ is one print:
- far / mid / near;
- phone / tablet;
- a crowd + the pill;
- the chosen place under a panel;
- text XL.

It replaces the LOD demo field, the Cluster gallery and the Displacement demo.

---

## 5. What gets deleted (after the prints are OK'd)
- **Runtime:**
  - `ClusterGrouping`, `MarkerClusterView`, `MarkerClusterSelectable`, `POI_Cluster.prefab`;
  - `MarkerOverlapResolver`, `DisplacementTieBreakStrategy`, `DisplacementStats`;
  - `MarkerLeaderLine`;
  - the `LODController` bands, density, cap and displacement (its cone culling and cadence move to `WorldLayer`);
  - `LodStats` → the rule's readout;
  - the `MarkerView` channels: density, given way, and selection as an alpha writer.
- **Editor:**
  - `POIEditorToolWindow.LodZoom*`, `.Displacement*`;
  - `LodEditorRules`, `LodAutoSuggest`;
  - the `LivePlayMode{Lod,Displacement,DemoField,DisplacementDemo}Applier`.
- **Dev:** DemoField*, ClusterGallery*, Displacement demo + gallery, `ClusterPrefabWiring`.
- **Size:** about 3,900 lines and about 50 test files re-pointed or deleted.
- **Docs:** `_2.4`, `_2.5` and the label parts of `_2.0` go to the archive at the domain close-out (`domain-review`).

---

## 6. Rounds
| # | Round | Size | What | Needs |
|---|---|---|---|---|
| 1 | **U-LOD-RULE** | M | `LodPlaceRule` pure + EditMode tests (the prints' 7 scenes as fixtures: in view / shown / +N); `place.importance` + migrator; `lod` data block; no app change | answers 2-7 |
| 2 | **U-LOD-DATA** | S | `short_name` for the 27 long Panorama names (PT + EN), importance for the Panorama + LivingRoom places; Editor warning | 5, 10 |
| 3 | **U-LOD-WIRE** | M | `WorldLayer` runs the rule; `MarkerView` draws only; pill + «Places here» (kit parts, router path); `wall.labels` reader; Tuck → rule; demo stage ▶; prints of the real app (LivingRoom + Panorama, phone + tablet, 4 looks) | U-MARK-1 (markers) |
| 4 | R12 tablet (20 Jan) | — | tune S, gap, cap, slack; the cost at 36 marks | 3 |
| 5 | **U-LOD-CLEAN** | M | §5 deletions, tests re-pointed, Editor sections replaced | your OK on the round-3 prints |

**Neighbours:**
- **Tempo:** it sends the time state per place as an input; the LOD only orders.
- **Search + Filters:** hits are never-hide; a mismatch is a dimmed dot.
- **Games:** the target is never-hide; no pill in Find.
- **Guide:** featured is never-hide.

---

## 7. Sources
- Mapbox, symbol placement: sort key, collision = hide, variable anchor trying the previous one first (docs.mapbox.com/help/troubleshooting/optimize-map-label-placement/).
- Köppel et al. 2021, POI aggregation in mobile AR: aggregate «super labels» 90 % vs 73 % correct (arxiv.org/abs/2102.07735). This supports the pill + list, not a jittering cluster.
- Azuma & Furmanski 2003: 2D label solving is unstable under tracking jitter (cs.unc.edu/~azuma/ismar2003.pdf). Hence the slack + 2-cycle commit and no displacement.
- Tatzgern et al. 2016, adaptive information density: the cap.
- WCAG 2.2 2.5.8: targets under 24 px pass when their 24 px circles don't overlap. Hence the collision box ≥ 24 pt and touch to the nearest centre.
- `_2.4` and `_2.5` (history C1-C20 kept there until close-out).
