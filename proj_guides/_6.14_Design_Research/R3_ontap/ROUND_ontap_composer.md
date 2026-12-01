## `And now: Lab round L2b -- Wall · the On-tap composer (R3 defaults, every good option composable)`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json` 1.3.5). Starts after L2 is committed (one builder in `src/`).
Goal:
- On tap becomes a **composer**: the panel, the buttons, the line, the marker, the sub-buttons, facing, entrance and idle motion are independent parts, each picked from its own registry.
- A **Recipe** pick sets every part in one tap. Each part can then be overridden in place, per Style cell.
- Defaults = R3's recommendation (the developer, 2026-12-01).
- Every combination is valid or falls back with a named warning. Nothing breaks.
- This is the contract Unity M3 implements.
Read:
- `proj_guides/_6.14_Design_Research/R3_ontap/R3_ontap.md` (all) and `proto.html` (the sandbox: port its geometry and looks, not its code style);
- prints in `R3_ontap/prints/`;
- `lab_src/src/world/on-tap.js|css`, `components/shapes.js`, `services/motion.js`, `screen/router.js` (`actionDef`), `editor/kit.js` (`itemList`);
- Lab `README.md`.
Editor nodes: App › 1.3.5 On tap; Places › a place's On-tap override (Marker with a model).

Decided (the developer: "recommended as defaults, but every GOOD option available in the Editor to try, configure and compose"):
1. **Parts and their registries** (one `Def` per option: key, name, Unity path, needs, cost):

| Part | Options (good only) | Premium default | Playful default |
|---|---|---|---|
| Body | Plaque (shadow box) · Bubble · Card · Lectern · Balloon · Signpost · Pinned note · None (buttons only) | Plaque | Balloon |
| Picture | Arch window (recessed) · Bleed with scrim · Round portrait · Top strip · None | Arch window | Round portrait |
| Buttons place | In the body (one row) · Arc round the marker · Floating beside the body · On strings (balloons) | In the body | On strings |
| Button look | Pill + glass discs · Role discs with lips · Mini balloons · Chips | Pill + discs | Mini balloons |
| Layers | Single · Fan-out · Constellation (tablet or landscape only; a phone falls back to Single and says so) | Single | Single |
| Line | Straight · String · Spring · Rod (brass) · Post (wood) · Pencil · None | Straight | String |
| Line route | Around the model · Direct (x-ray, dashed behind it) | Around | Around |
| Marker with a model or region | Show · Small dot · Hide (wall default, place override) | Small dot | Small dot |
| Sub-buttons open | Inline swap · Arc fan · Ring turn · Float up | Inline swap | Float up |
| Facing | Wall (sticky, hinge past 30°) · Phone | Wall | Wall |
| Entrance | Grow from the line's end · Inflate · Pop · Swing · Slap · Fly from the marker (on the shared presets) | Grow | Inflate |
| Idle motion | None · Bob · Sway (Calm or Reduced = still) | None | Bob |

2. **Recipes** (one pick sets every part):
   - Plaque, Balloon bunch, Bubble, Fan-out, Panel + ring, Constellation, Signpost, Pinned note, Lectern;
   - the Style default = its recipe;
   - an overridden part shows a dot and "Back to the recipe".
   Recipes are data, so a new recipe is one record.
3. **Compatibility as data:** each Def declares `needs` (for example "On strings" needs a Line other than None; "Constellation" needs width ≥ 600 pt). The resolver returns the plan plus warnings. An incompatible pick falls back to the nearest valid option, and the Editor names it ("Arc round the marker needs a marker: using Small dot"). Never a crash, never a silent change.
4. **From the R3 report:**
   - line 3 pt + 2 pt halo, 24 pt anchor ring, joint dot;
   - hinge at 30°;
   - eyebrows 13 px;
   - panels 290 pt;
   - Premium-light discs get a 1.5 pt ink rim;
   - the contrast walk covers every recipe on the sunlit wall.
   The hinge angle and the line widths are code declarations (passive rows).
Also in this round (Architect, 2026-12-01):
- **From the L2 report:**
  - test13d: dismiss the consent sheet in its first-run path, then re-check the guide's offer wake.
  - test10g: retire it; Unity's `ThemeParityTests` owns the Lab → Unity token contract now. Keep its non-token checks if it has any, else delete it, saying so.
  - On tap's tag and docked summary draw through the kit's Card (`components/surfaces.js`).
  - Contrast: re-check the dark `--ts-surface-2` in linear light (Unity keeps #26231F, which passes its measured audit); align the Lab.
- **M2 validation answers 2-6, now decided:** the recommendations stand.
  - Mark these `EditorIndex.json` rows decided: 1.2 action bar look; 1.3 Downloads and Sound of the place; 1.3 Games order; 1.4 UI sounds, Cues and mix; 1.5 packs and Wi-Fi; 4.1 Sound; 5.5 offered before the visit; 8.1 alt text and captions.
  - New: a **Vibration** On/Off in Settings › Sound and motion. "Sounds" mutes cues, scenes and the place's sound, but never the guide or the haptics. Vibration mutes the haptics.
- **Idle motion goes through the effects system.** Never a loop of its own: Bob and Sway are effect looks in `core/effects.js` (kind idle, cost light, Calm = half amplitude, Reduced and Still = still), counted in `D.app.effectPolicy`'s "at most 3 loops in view".
  - **Easy to tap while moving:** the hit area stays at the rest position, grown by the amplitude.
  - The visual moves ≤ 4 pt and ≤ 3°.
  - The motion pauses while a finger is down, and for 1 s after.
  - Test it in test15n: a tap at the rest centre, at every phase, opens the right action.
- **Frame guard** (the effects' live budget; the rule + its 1.2.5 rows; Unity `EffectDirector` in M3):
  - when the frame time stays over its budget (33 ms) for 2 s, loops drop one form (Full → Calm → still), lowest priority first;
  - they come back after 10 s under budget;
  - a Lab console slider fakes the frame time (`ds_frameguard`).
  - The Thursday device sessions set the real values.

Build:
1. Registries + resolver (`world/on-tap-compose.js`): Defs, recipes, needs, fallback, warnings. The existing On-tap placement solver (free side, ≤ 60 cm, clear of region and model) works on the resolved plan's footprint.
2. Each part drawn on the kit (`shapes.js` RoughFrame for the Playful bodies, the motif clip, motion presets).
3. **Editor 1.3.5** (editor-rows skill):
   - Recipe (design cell per Style);
   - a "Compose" foldout with one row per part, each option's demo playing on the phone;
   - the item lists for buttons unchanged.
   Count the clicks: recipe = 1.
4. **Ask Azu's console:**
   - `ontap_recipes` cycles the 9 recipes × 4 looks;
   - `ontap_matrix` steps through every part's options one at a time on the default;
   - `ontap_turn` sweeps 0-60°.
5. Prints, saved in `R3_ontap/prints/lab/`:
   - recipes × 4 looks at 0° and 45°;
   - the sunlit wall;
   - Media open per sub-button mode.
TEST PLAN:
- Baseline: none.
- Tier Feature: new `test15n` [compose] with:
  - every combination of Body × Buttons place × Line × Sub-buttons × Layers on both Styles, resolved: no exception; the plan inside the screen band; buttons ≥ 44 pt; 0 px of words overlapping; contrast ≥ 4.5:1;
  - the fallback warnings named;
  - recipes round-trip;
  - `MUTATE=1` drops a `needs` check and goes red.
- Also test15j, test15k, test10x, test10y, `runtest8 -tabs app`.
- Heavy lock for every run. ≤ 20 min.
Stop when: the composer, the 9 recipes, the 1.3.5 rows and the prints are done, and test15n and the Feature tier are green.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers, `EditorIndex.json` 1.3.5 rows (`render_index.py --check`).
Out: Unity; publishing. Paid calls: none. Git: none.
WORKER MODEL: Opus + high (geometry, many looks). SUBAGENTS: at most one, for the Def records (Sonnet + medium).
Report extras:
- the combinations tested and the fallbacks hit;
- the recipe list with parts;
- the port notes for `_6.9` (the M3 kit: `OnTapComposeRule` + registries + the exhaustive test).
System notes: no.
