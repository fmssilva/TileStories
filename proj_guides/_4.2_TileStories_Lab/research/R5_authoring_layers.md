# R5 · Authoring layers: how TileStories organises effects, media, scopes and triggers

Research and architecture study, 2026-11-17. It answers the developer's question:

> "What is the definition of general options for effects and media and their configurations, vs adding specific POIs, vs some
> things and effects at the wall level and not the POI level? How do we organise all of this so the framework makes a wow app easy
> and configurable?"

**What was read (read only):**
- `proj_guides/_4.2_Lab_Merge_Plan.md` (§1-5, the phase table, calls 1-17);
- in `_4.2_TileStories_Lab/lab_src/`: `STATE_MAP.md`, `THEME_MAP.md` §3-4, `SCREENS_MAP.md` §0-1.6, `MEDIA_MAP.md` §0-2, `BLOCKS_MAP.md` §0-1.2, `src/core/state.js` (the Block Library's effects), `src/editor/global-tab.js` (Global Scene's sections);
- `research/MEDIA_SOURCING.md` and `research/R3_features_organisation.md`, plus R4's summary;
- in Unity under `TileStories/Assets/Framework/Runtime/`: `Core/WallConfigData.cs` (`EffectDefaults`, `HierarchyLevelEntry`, `POIData`), `Core/CardConfigData.cs` (`BlockKindSetting.field_defaults`, `BlockInstanceData`), `POI/MarkerVisualSettings.cs`, `POI/MarkerVisualResolver.cs`, `UI/Screen/Cards/IBlockView.cs` (`BlockBindContext`), `Blocks/Media/CardMediaLibrary.cs`, `UI/Theme/ThemeAsset.cs`, `UI/LookKit/Reveal.cs`.

Nothing in the repository was changed or run. "(guess)" marks a judgement that was not measured, **PROPOSED** marks a new field, name or Unity change for the developer to approve, and **[unverified]** marks a web fact that could not be confirmed on a live page.

---

## 0 · Executive summary

- **Every serious authoring tool uses the same five-part model.** These are the tools that make "wow" easy: Lens Studio, Effect House, Reality Composer Pro 3, Mattercraft, Unity, Unreal, Figma, design tokens, Gutenberg and ECS editors.
  1. **A definition** is made once: a prefab, a prototype, a VFX asset, a component or a token.
  2. **Its declared parameters** are the only knobs a user of it may turn: `@input`, exposed properties, User parameters, component properties, "Enable overrides".
  3. **An instance (a use)** is placed somewhere. It keeps a live link to the definition and stores only its differences.
  4. **Scopes** decide which use wins: global, then local, then the object. The clearest example is the URP Volume or Unreal Post Process Volume model of a global profile, local volumes, priority and blend.
  5. **Templates** copy a ready-made arrangement in one click and then let the author change it: Lens templates, Sanity initial values, unsynced patterns.
- **The tools that age well add two guard rails:**
  - **Only declared parameters can be overridden.**
  - **Explicit verbs settle drift:** Apply / Revert in Unity and Lens; Propagate / Reset / Make Unique in Reality Composer Pro 3.
- **The tools that age badly:**
  - They allow any field to be overridden on any instance (Godot's Editable Children, Unity's deep variant chains).
  - Or they copy without a link and lose track of the copies (Unity Presets, detached Figma instances).
  - Two of these tools also died: Adobe Aero closed in Dec 2025 and Meta Spark in Jan 2025. That is a reminder to own the model ourselves.
- **TileStories already uses this model in about eight places, each built differently.** The places:
  - in Unity:
    - `EffectDefaults` defines how the six marker effects look, and each `HierarchyLevelEntry` picks which ones run;
    - `CardMediaLibrary`, `SpriteKeyLibrary` and `FontKeyLibrary` resolve a key "wall first, then Framework";
    - the Block Library's `field_defaults` give a wall-wide default that a block overrides by storing a value.
  - in the Lab:
    - region styles, point styles and On tap's named styles;
    - Wall Life rows;
    - the card's Block Library of effects, motions and styles.

  What is missing is **one shape** shared by all of them, so that an author learns it once. Also missing are a home for **wall-wide effects** (ambient light, particles, a sound bed, the wall's reveal), **one trigger vocabulary**, and **one profile gate**.
- **The proposal is one model of five layers:**
  1. **Library**: the assets (R3's Media Library) and the **definitions** (named presets with parameters). The Framework ships them, and a wall adds its own or makes variants.
  2. **Uses**: a definition placed on a target. The target is at one of seven scopes: **App → Wall → Level → Zone / Region → POI → Block**.
  3. **Cues**: what starts a use and what stops it. One vocabulary: the wall is found, in view, focus, tap, card open, a tour step, a guide line, time, a date, found or collected.
  4. **Policies**: the App's rules. One showcase moment at a time, a cost budget, and which effects a visitor may switch off.
  5. **The visitor's gate**: Motion, Detail level, battery and sound. It can only **lower** an effect, to its declared Calm, Reduced, still or hidden form. Look and audience may only pick a variant the author made, of the same cost or lower.
- **The answer to "general vs specific", in one line:** *the Library says what an effect is; a use says where and when; the App says how much at once; the visitor says how little.*
  - Wall-level things are effects whose target or trigger is the whole wall: its reveal on being found, ambient light and time of day, particles over the river or sky zone, the sound bed, the dim when a card opens, and the wall's Wall Life schedule.
  - POI-level things belong to one place: the lost building rising, Then & now on the wall, a 3D object, a marker's showcase shimmer.
  - **The rule:** a use lives on the smallest scope that contains everything it touches and the thing that starts it.
- **Tuning without override hell.** A use stores only three things:
  1. its **pick** (which definition);
  2. an **Intensity** chosen from Soft / Normal / Strong, which are named levels each definition declares;
  3. its **placement and cue** fields (anchor, corners, delay, every), which are content.

  A different look is **"Save as a new preset"**: a wall variant of the definition, one level deep, with ↺ back to the base. This keeps the plan's rule that "values are never overridden one by one per POI" (§2, "Define, assign, place"), and it still gives the "apply in 2 taps, then tune" flow.
- **Wow made easy:**
  - **Wall Kits**: named bundles of uses, such as "Quiet heritage", "Living panel" and "Showcase night". Applying one copies the uses, which then link live to their definitions.
  - **Suggested presets** per target.
  - **A live thumbnail** on every preset card.
  - **A ▸ demo** on every use.
- **Where it lands:**
  - **A new round P4.0, "Effects foundation"** (PROPOSED, 1 round), before P4.1: the registry, the scope resolver, the cue bus, the profile gate, the preset picker widget, and the Library tab's Effects section. With it, P4 ports W's region styles, point styles, On tap styles and Wall Life **once**, straight into the shared shape.
  - P5 adds the media definitions, and P5.3 (R3) adds the Media section.
  - P6 aligns the Block Library.
  - Kits come after P6.
  - The Unity port waits for the developer's go. The names are checked: no clash in `Assets/`, and `Preset`, `Volume`, `VisualEffect` and `Cue` are avoided.

## 1 · The decisions for the developer

Each decision is "which default for this Editor option or rule", with a recommendation. Every other good option stays in the Editor, because this is a framework.

| # | The feature, in plain words | Option | Recommended default | Other choices kept |
|---|---|---|---|---|
| D1 | One way to set up every effect and every medium: made once, used in many places, started by a cue, lowered by the visitor | The model (§4.1) | **Library → Uses → Cues → Policies → Gate, with one resolver** | -- (the shape, not an option) |
| D2 | How one place makes a preset look a bit different | Per-use tuning | **Pick + Intensity (Soft / Normal / Strong) + placement and cue fields; for another look, "Save as a new preset" (a wall variant)** | Per-field overrides on a use: **not offered** (plan §2; the build refuses a use field that the definition does not declare) |
| D3 | Where the presets live | Definition scopes | **Framework (shipped) + Wall (its own and its variants)**, looked up wall first, as `CardMediaLibrary` is | + an App library when one app has more than one wall (an option of the App tab) |
| D4 | Effects on a part of the wall that is not a place (the river, the sky, a frieze) | Zones | **On: a Zone is a shape on the wall with no card** (W's shape tools; it can carry effects and Wall Life) | Off (effects only on POIs' own shapes) |
| D5 | How deep "a version of a version" may go | Variant depth | **1** (a wall variant of a Framework preset; no variant of a variant) | 2 (developer-only) |
| D6 | What happens when a preset used in many places is edited | Editing a shared preset | **Edit applies everywhere it is used; the editor shows "Used by N", a ▸ demo cycling those places, Undo; "Save as a new preset" beside it** | Ask each time |
| D7 | What starts each kind of effect when the author has not said | Default cue per family | **Marker effects: always (by level). Wall reveal: the wall is found. Ambient: the wall is found, then loops. Wall Life: in view (each kind's own). Region looks: focus. The rise: the place's first tap. Then & now on the wall: its On tap button. Card ornaments: the block is seen** | Any cue from the vocabulary (§4.4) a family allows |
| D8 | Not too much at once | Concurrency policy (App) | **One showcase moment at a time; at most 3 looping effects in view; Wall Life and ambient sleep while the card is at Full** | Per App: 1-6 looping effects; "showcase queue" or "showcase replaces" |
| D9 | Every effect has a calm twin | Declared reduced forms | **Required (a build check): each definition declares its Calm and Reduced forms (still, once, fade 0.2 s, hidden); default per family (§4.5)** | -- (a fixed rule) |
| D10 | What look and audience may do to an effect | Profile mapping | **Only pick the author's look variant of the same preset (cost the same or lower); never add an effect or raise the intensity** | Off (look and audience ignore effects) |
| D11 | Starting a wall from a ready-made set of effects | Wall Kits | **Copy on apply, each use tagged "from Kit X"; "Compare with the kit" shows the differences and can re-apply; no live third layer** | Live kits (a use follows the kit's later edits): not recommended |
| D12 | Where presets are made | Library home | **One Library tab (R3's Media tab, renamed): Media · Effects · Point styles · Region looks · On-tap styles · Wall Life · Kits** | Keep the named styles in Global Scene (SCREENS_MAP today), Effects as a new Global Scene section |
| D13 | Where an effect is put on a wall, a level, a place or a block | Use home | **On its target**: Global Scene (the wall, zones, the level table), Specific Marker (the POI, its shapes, its blocks), Card tab (block kinds); plus a read-only "Everything on this wall" list with jumps | A central list where uses are also edited (a second home: not recommended) |
| D14 | When this is built | Phase | **A new P4.0 "Effects foundation" round before P4.1**; Media in P5.3 (R3); Kits after P6 | Fold into P4.1 (bigger round); everything after the merge |
| D15 | A wall that would run too hot | Cost budget | **Each definition declares a cost class (Low / Medium / High, guess-calibrated on a mid-range phone); the Editor warns over the App's budget and the build refuses a wall whose worst-case in-view sum is over 2 High or 4 Medium (guess, to measure in P5.1)** | Per App: the numbers |

## 2 · Part 1: how the best tools layer it (November 2026)

### 2.1 · Each tool's layers

| Tool (status Nov 2026) | Definition | Declared parameters | Instance and overrides | Scopes | How templates make wow easy | Drift control |
|---|---|---|---|---|---|---|
| **Snap Lens Studio 5.x** (Lens Studio AI and the Mobile / Web Lens Studio announced at Lens Fest, 16 Oct 2025) | Prefab; Custom Component (a script plus every resource it needs, shared through the Asset Library) | `// @input` (JS) or `@input` on a `BaseScriptComponent` (TS): typed Inspector fields | A prefab instance stores only what differs; its name and root transform are always its own; nested prefabs compose bottom-up | Project → scene → object | Templates and Asset Library packages; Lens Studio AI builds a lens by chat | Apply / Revert / Highlight in the Inspector, at the selected nesting level |
| **TikTok Effect House** (alive: v5.16.0, 26 Oct 2026; "Ask AI" renamed Effect House AI) | Templates; Material Editor Subgraphs; prefabs exported as package assets (v5.x); Visual Scripting and a Script component (APJS) | Subgraph inputs; script fields | Per-instance prefab overrides **[unverified]** | Project → scene | A Templates tab: open, swap your assets, publish | -- |
| **Reality Composer Pro 3** (a standalone app; RCP2 Timelines migrate to **Sequences**; Xcode 27+ to link) | Prototype (a source asset) | Components; materials are shared references (texture settings are per texture, never per material) | Instance edits are **overrides**, marked with a dot; **Retarget** an instance to another prototype and its overrides re-apply | Project bundle (`.realitycomposerpro`) → scene → entity | Prototypes plus Sequences, Behavior Trees, Script Graph | **Propagate** (push an override into the prototype), **Reset** (drop overrides, keep the link), **Make Unique** (break the link) |
| **Adobe Aero** (**closed**: end of availability 6 Nov 2025, data deleted Dec 2025) | Behaviour = Trigger → Actions (from memory) | Action settings | Per object | Scene | Starter assets | -- (a lesson in vendor risk) |
| **Zappar Mattercraft** | **zcomponent** (a reusable component) | **Link to Component Prop → New Component Prop…**: name, type, default, group, hint, values | Linked props show in Node Properties; editing them changes **that instance only** | Project → scene → node | Project templates; Layers / Clips / **States** / Timelines; Behaviours trigger States | Only linked props can change |
| **Artivive** (Bridge) | A trigger image (the artwork) and its stacked layers | Layer settings | None: one artwork, one set of layers | Artwork | Built-in Bridge effects, Custom Effect Layers, a Particle Effect Layer; a 0-5 trackability rating | -- (no reuse at all: the simple end of the range) |
| **Unity 6** | Prefab, nested prefab, **Prefab Variant**; **ScriptableObject** (shared data); **VFX Graph** Visual Effect Asset (Subgraphs) | VFX **Exposed** Blackboard properties; serialised fields | Per-instance overrides (bold, blue bar); **VFX: tick a property on the Visual Effect component**; overrides of arrays and lists (6000.6) | **URP Volumes:** a Default Volume Profile → per-quality global → **Global** / **Local** volumes (collider), **Priority**, **Blend Distance**; each Volume Profile has per-property override toggles | **Presets** and the **Preset Manager** (defaults by filter and folder): copy-on-apply, **no live link** | Apply / Revert per override, per selection, or all, to a chosen target |
| **Unreal Engine 5** | Blueprint class → child Blueprint; Data Asset / Primary Data Asset; **Niagara** system with **inheritable emitters** (parent → child); Material → **Material Instance** | **Instance Editable** variables; Niagara **User Parameters** (`User.`); material parameters | Per placed actor in Details; a Material Instance overrides only the parameters ticked | **Post Process Volumes:** **Infinite Extent (Unbound)** = global; **Priority**, **Blend Radius**, **Blend Weight** | Starter content; Niagara templates | A parameter is overridden only by its tick |
| **Figma** (Schema 2025: **Slots**, **Extended collections**) | Component (and its variants) | Component properties: **Boolean, Instance swap, Text, Variant, Slot**; nested instances can be exposed | An instance keeps its overrides and still receives updates; **Detach** breaks the link | Library → file → frame; **Variables** with **modes**, aliasing; **Extended collections** inherit a base, override chosen values, still receive new ones | Library components; Slots let an instance add layers without detaching | Design System Analytics counts detaches; "Detached Instance Finder" plugins |
| **Design tokens (DTCG Format 2025.10, stable, 28 Oct 2025; a Community Group report, not a W3C standard)** | A token; a group | `$type` (inherited from the parent group), `$value` | **Alias** `{group.token}`; `$ref` (JSON Pointer) for a sub-value; group **`$extends`**: the same path means the local token wins whole | **Tiers:** reference (primitive) → system (semantic) → component (Material 3's `ref` / `sys` / `comp`) | A theme switches a whole tier at once | `$deprecated` |
| **WordPress Gutenberg** | Block; **synced pattern** (once "reusable block"); theme.json; block style variations | **Pattern overrides** (6.5 / 6.6): "Enable overrides" on chosen blocks, built on the Block Bindings API | A placement may change only the enabled blocks; layout and design stay synced | theme.json root → per block (`styles.blocks.core/x`) → a block's own style | Unsynced patterns: copied on insert | Edit Original |
| **Sanity** | Schema `document` and `object` types | Fields | Documents | Project → dataset | **Initial Value Templates** (named, with parameters): copied at creation, no link | -- |
| **ECS / level editors** | **Flecs** prefab (an entity); **Godot** saved scene, inherited scene; Source / Hammer entity class (FGD) | Components; exported properties; keyvalues | Flecs `(IsA, prefab)`: components shared until an instance overrides them, `auto_override` for ones always owned; Godot stores changed properties per instance; **Editable Children** opens the inside (fragile) | World → prefab → entity | Prefab chains | -- |

### 2.2 · The common model
```
 Library (assets)         Definition (preset)              Use (instance)                  Scope resolution
 ───────────────          ─────────────────────            ──────────────────              ─────────────────────────────
 files, with              name, family, params             target + pick of definition      Framework → App → Wall → Level
 provenance and   ──────▶ (each: type, range, default,  ─▶ + declared tunables only     ──▶ → Zone/Region → POI → Block:
 review                   tunable?), named intensities,    + placement (content)            the nearest use wins; a variant
                          reduced forms, cost, cues it      + cue (what starts / stops)      replaces its base whole
                          accepts, Unity path               live link to the definition
                                    ▲
                                    │ copy on apply (no live link)
                            Template / Kit
```
1. **Definition**: the thing made once (Prefab, Prototype, zcomponent, VFX asset, Niagara system, Figma component, token, synced pattern).
2. **Parameters**: **declared, typed, with defaults and ranges** (`@input`, Component Prop, Exposed, User., component properties, `$type`). The declaration is the contract between the maker and the user.
3. **Instance (use)**: it is placed, keeps a **live link**, and stores only its differences (Prefab, RCP, Flecs, Figma, synced patterns).
4. **Overrides**:
   - The good tools restrict them to declared parameters: Mattercraft linked props, VFX ticks, WP "Enable overrides", Figma properties and slots, Material Instance ticks.
   - The fragile ones let any field change: Godot Editable Children, deep Prefab Variant chains.
5. **Inheritance**:
   - live chains: a Prefab Variant of a Variant, a child Blueprint, inheritable Niagara emitters, Extended collections, `$extends`;
   - or flat aliases: tokens.
6. **Scopes**: **global → local → object**, with **priority and blend** when two overlap (URP and Unreal volumes). Tokens add the **tier** idea: semantic names sit between raw values and their uses, so that changing a look changes one tier.
7. **Templates**: **copy-on-apply** starting points (Lens templates, Unity Presets, Sanity templates, unsynced patterns). They are fast, but they drift by design.
8. **Reconciliation verbs**: Apply / Revert, Propagate / Reset / Make Unique / Retarget. These are how a tool lets an author see and settle drift.

### 2.3 · What makes "wow" easy, and what spoils it
- **Easy wow:**
  - **Pick, then see it at once:** templates, live thumbnails, Retarget keeping local tweaks.
  - **Few knobs, well named:** Mattercraft's prop groups, Figma's four property types.
  - **One place to tune all of them:** a definition edit propagates.
  - **A trigger vocabulary an author can read** (Aero's Trigger → Action, Mattercraft's Behaviours → States).
- **What spoils it:**
  - **Override hell:** any field overridable at any depth. Unity forum users warn that variants "set up the users to fail… due to the temptation to use overrides and variants".
  - **Silent copies:** detached Figma instances, Unity Presets.
  - **Knob walls** with no defaults.
  - **Vendor death:** Aero, Meta Spark and 8th Wall's hosted platform (R4).

## 3 · TileStories today: the same model, built eight ways

| Domain | Definition | Use / assignment | Scope chain today | Trigger | Reduce Motion | Where (Lab / Unity) |
|---|---|---|---|---|---|---|
| **Marker effects** (pulse, ripple rings / discs, halo ring / disc, beacon) | `EffectDefaults.<effect>` parameter blocks, with an `enabled` per effect (`WallConfigData.cs:248-370`) | `HierarchyLevelEntry.ripple_effect`, `halo_effect`, `pulse`, `rotate_contour`, `reveal_delay_s` / `reveal_duration_s` (`:511-528`) | wall defines → **level** picks | always, and the level's reveal | `effects_enabled` master switch ("useful … as a reduce motion option") | Unity (exists); Lab Global Scene › Effects (headings) |
| **Marker look** | `MarkerVisualSettings.Resolve(config)`: one wall-level look | per POI: category, status, badge, `custom_symbol_key`; per level: label style override (`override_label_style`) | wall → level → POI (a few fields) | -- | -- | Unity (exists) |
| **Point styles** | W's named presets (glass chip, pin dot, medallion, tile, the Playful Tile disc) | `pointStyleOf`: preview › the **look's preset** › POI › level › wall default | wall → level → POI, + look | intro (reveal) | -- | W (P4 ports); PROPOSED for Unity as `MarkerVisualSettings` presets |
| **Region looks** | `D.wall.region_styles` (9: line, vertices, fill incl. media / video, motion: intro, idle, focus) | `styleKeyFor` = shape › POI › level › wall default | wall → level → POI → shape | intro / idle / focus | -- | W (P4) |
| **On tap** | six named styles + base elements, tag and action components | per POI `on_tap.style` and button show / hide; per level `tap_layout`; `D.app.tap` | app → wall → level → POI | tap | -- | W (P4) |
| **Wall Life** (K1-K6: repaint, flat, hinged, agent, particles, guest) | the kind (code) with **its settings on every row** (no presets) | rows on the wall (`D.wall.life.wall[]`) or per POI (`world.content[]`): anchor shape, trigger, delay, every, reduce | wall or POI | `TRIGS` per row | each row's own "reduce" + `life.settings.reduce_motion_state` | W (P4) |
| **Media** | the media components (P5: model, panorama, compare, gallery); the asset by path or `default:<key>` | the card block's fields; On tap and the wall read the block by key (MEDIA_MAP decision 2) | **Framework → Wall** for files (`CardMediaLibrary`, wall first); kind → **wall Block Library** (`field_defaults`) → block for fields | block seen, open row, On tap's button, `rise` on the first tap | per component (still, poster) | Unity (exists, card); Lab P5 |
| **Card effects and motions** | `D.blocks.effects` (edges, lines, light, moving), `motions`, `inter`, `styles` (★ default), `patterns` | a block picks `enter` / `tap` / `orow` ("inherit" or its own); kind defaults in `D.card.blockDefs` | wall Block Library → block | entrance on view | the motion service | Lab; Unity Block Library (`BlockKindSetting`, `default_variant`, `field_defaults`) |
| **Theme** | ThemeAsset tokens, modes, **knobs** (`ThemeKnobOption`) | the wall picks `D.wall.theme.mode` / `.motion`; the visitor `P.profile.*` | base → look → mode → knobs → text step (THEME_MAP §3 "a sum of dimensions, never their product") | `profileChanged` | `P.profile.motion` + `D.wall.theme.motion` | Unity (exists) and Lab |

**What this shows:**
1. **The "define, assign, place" idea is already everywhere, but with eight shapes.** Each has its own resolver order, its own way to mark a default, and its own reduce rule. An author has to learn it eight times, and the reach test has to check eight paths.
2. **Wall-level effects have no home.** The wall's reveal when it is found, ambient light and time of day, particles over a zone, the sound bed (R3 F13) and the dim behind an open card are not in any table. Wall Life's wall rows come closest.
3. **Triggers are named per domain.** W's `TRIGS`, the level reveal, region intro / idle / focus, block entrance, On tap, the tour. There is no shared list, and no "tour step" or "guide line" cue that any effect could use. Yet R3 found that "the voice leads" is the strongest wow (Smartify, the Story Centre).
4. **Reduce Motion is solved four ways:**
   - a wall master switch (`effects_enabled`);
   - a per-row "reduce";
   - a per-component still;
   - the motion service.
5. **Unity already holds the best patterns, which should be reused:**
   - **definitions at the wall, picks at the level** (`EffectDefaults` + level columns);
   - **wall-first lookup over a Framework default** (`CardMediaLibrary`, `SpriteKeyLibrary`, `FontKeyLibrary`);
   - **library defaults a block reads when it stores no value** (`BlockLibraryRule.Choice`);
   - **one pure resolver** (`MarkerVisualResolver`, "what does this config mean has one answer").

## 4 · Part 2: the proposed model

### 4.1 · The five layers

| Layer | What it is | Who sets it | Stored in (Lab → Unity) |
|---|---|---|---|
| **1 · Library** | **Assets** (R3's `MediaAsset`: files, provenance, review, still, pack tier) and **definitions** (named presets) | the author (and the Framework's shipped set) | `D.lib.media`, `D.lib.effects` (+ the Framework catalogue in code) → `MediaLibrary` and `EffectLibrary` (PROPOSED): a Framework asset + the wall's list in `config.json`, resolved wall first |
| **2 · Uses** | "this definition, here": a pick, an intensity, placement fields | the author, on the target | on the target: the App, the wall, a level row, a zone or shape, a POI, a block → the same objects in `config.json` |
| **3 · Cues** | what starts and stops a use | the author (a default per family) | inside the use (`cue`) |
| **4 · Policies** | how much at once, budgets, what visitors may switch off | the author, in the App tab | `D.app.effects` → `config.json` app settings |
| **5 · The visitor's gate** | Motion (Follow / Calm / Reduced), Detail level and battery, sound, look, audience | the visitor (Settings, the profile bar in the Lab) | `P.profile`, `P.prefs` → PlayerPrefs (guess) |

**A definition** (PROPOSED `EffectDefinition`; the Lab's `D.lib.effects[<key>]`):

| Field | Meaning |
|---|---|
| `key`, `name` (a words key), `family` | `marker` · `region_look` · `point_style` · `on_tap_style` · `wall_life` · `ambient` (light, particles, sound bed, time of day) · `wall_reveal` · `world_object` (rise, Then & now on the wall, a placed model's entrance) · `transition` (the card's arrival, the dim) · `card_ornament` (edges, lines, light, moving) |
| `scopes` | the scopes it may be used at (e.g. `ambient`: wall, zone; `wall_life`: wall, zone, shape, POI) |
| `params[]` | each: `key`, type, range, default, **`tunable`** (rarely true: placement-like values only, e.g. a particle count's density is not tunable, a sprite path is) |
| `intensities` | **Soft / Normal / Strong**: three named sets of parameter values (the default Normal) |
| `reduced` | `calm` and `reduced` forms: `still` / `once` / `fade` (0.2 s) / `hidden` / `poster_play` (D9) |
| `cues` | the cues it accepts, and its default (D7) |
| `cost` | Low / Medium / High (D15) |
| `colour` | **token roles only** (`accent`, `family`, `ink`, `glow`: the Lab's card effects already use `colour:"family"`); no hex in a definition (the P3 ratchet rule, extended) |
| `looks` | optional: its Premium / Playful variant keys (D10) |
| `base` | for a wall variant: the Framework key it varies, and its changed params (depth 1, D5) |
| `unity` | `path` (Native / Build / Import, never Browser-only) and the component that runs it (e.g. `MarkerPulseEffect`, `ParticleSystem`, a URP shader) |
| `demo` | the ▸ demo key that shows it |

**A use** (PROPOSED `EffectUse`):

| Field | Meaning |
|---|---|
| `def` | the definition key (Framework or wall) |
| `intensity` | `soft` / `normal` / `strong` |
| `cue` | `{on, delay_s, every_s:[min, max], once, stop}` (§4.4) |
| `place` | the target's placement fields the definition declares: anchor shape, corners, offset, the media asset key (`media:<id>`), a sprite |
| `on` | On / Off (a use can be kept switched off while drafting) |
| `kit` | read-only: the kit it came from (D11) |

Anything else on a use is refused by the build (D2): this is the guard against override creep.

### 4.2 · The scopes and what belongs at each

| Scope | Its target | What belongs here (examples) | Typical cues |
|---|---|---|---|
| **Framework** | the shipped catalogue | definitions only (no uses) | -- |
| **App** | every wall of the app | policies (D8, D15), the default Wall Kit, the card's transition, the dim behind the card | -- |
| **Wall** | the whole wall | **the wall's reveal** (tiles turn in when it is found: Unity's `Reveal` already does the turning-in for rows, v6), **ambient** (a warm light, dust motes in the sun, the river's glints, time of day or 1 November), **the sound bed**, the wall's Wall Life schedule, the default region look / point style / On tap style | wall found, time, date, tour start / end |
| **Level** | every marker of a hierarchy level | marker effects (pulse, halo, ripple, beacon: Unity's level columns), the level's point style, region look, On tap style, reveal timing | always, level shown |
| **Zone / Region** | a shape: a zone (no card, D4) or a POI's shape | living tiles in an outline (a video or a shader fill), a region look's idle shimmer, particles in a zone (sea mist over the river panel), Wall Life anchored to a shape | in view, focus, every N s |
| **POI** | one place | the lost building rising, Then & now on the wall, a placed 3D object's entrance, a showcase marker shimmer, its On tap style pick, Wall Life rows of the place | first tap, tap, card open / close, tour step, found |
| **Block** | one card block | media display (the block's fields), card ornaments, the hero's depth drift, the block's entrance | block seen, open row, card stop |

**The placement rule:** *a use lives on the smallest scope that contains everything it touches and the thing that starts it.* For example:
- dust motes over the whole panel belong to the **wall**;
- mist over the river belongs to a **zone**;
- a bird crossing one scene belongs to a **shape** of that POI;
- the palace rising belongs to the **POI**;
- the 3D model's turntable belongs to the **block**.

**Resolution** (one pure resolver, PROPOSED `EffectResolver`, the shape of `MarkerVisualResolver`):
1. **Gather** the uses on the target and on its ancestors (block → POI → shape / zone → level → wall → app).
2. **Slots.** Per *slot*, the nearest scope wins. A slot is a family's single place, such as "the marker effect", "the region look", "the On tap style" or "the hero drift". Families with a slot are picked, never stacked. Additive families (ambient, Wall Life, world objects) **add up**, within the policy (D8).
3. **Definitions.** Resolve the definition **wall first, then Framework**. A variant replaces its base whole, with no merge per field (the DTCG `$extends` "same path, local wins" rule).
4. **Values.** Apply the intensity's values, then the use's `place` values.
5. **Gate.** Apply the visitor's gate last (§4.5).

### 4.3 · General options vs specific places: three kinds of "general"
The developer's question mixes three different things. Each gets its own home:

| Kind | What it is | Example | Home |
|---|---|---|---|
| **A definition** (what an effect *is*) | a preset and its parameters | "Gold shimmer: period 1.6 s, glow 0.3, Soft / Normal / Strong" | Library tab |
| **A policy** (how much the app allows) | rules over all walls | "one showcase moment at a time", the cost budget, "visitors may turn off the sound bed" | App tab › Effects |
| **A visitor's choice** (how little this visitor wants) | lowers, never raises | Reduce Motion, Calm, Detail level, sound bed off | Settings (P), the profile bar in the Lab |

**Specific places** never hold a definition. They hold **uses**: a pick, an intensity and their placement.

### 4.4 · Cues (what starts an effect)
**PROPOSED** `EffectCue`: one vocabulary, read by every family. Each cue maps to an event that already exists or is planned.

| Cue | Starts when | Lab event | Unity source |
|---|---|---|---|
| `always` | as long as it is shown | -- | -- |
| `wall_found` | the wall is recognised | `phone.moved` / the wall shown (P4) | `IWallTracker` localised |
| `level_shown` | a hierarchy level appears (LOD, zoom) | P4's levels | `MarkerHierarchyResolver`, LOD |
| `in_view` | the target enters the view (with a dwell, 0.5 s default) | the camera's `onScreen` | the AR camera's frustum (LOD's culling) |
| `focus` | the target is centred or aimed at | W's focus | the reticle / selection |
| `tap` / `first_tap` | the marker or zone is tapped (first time only) | On tap | `SelectionEventBus` |
| `card_open` / `card_close` / `card_stop` | the card opens, closes, reaches a stop | `screenChanged`, the sheet's stop | `ICardEvents`, `SheetStopRule.Stop` |
| `block_seen` | a block scrolls into view | the block's entrance | the card's view (exists for entrances) |
| `tour_step` | the guide's tour reaches a step (by its id) | the tour's `on`/`emit` hooks | the tour asset per marker (GuideTour, guess) |
| `guide_line` | Azu says a given line (by its key), so the voice leads | `say()` events (P2's voice service) | `GuideVoiceService` (PROPOSED in VOICE_MAP) |
| `found` / `collected` | a place is found or a tile collected (Playful) | `P.found` | the album (P4.4) |
| `after` / `every` | a delay after another cue; every N-M seconds | the frame loop's clock | a scheduler in the director |
| `time` / `date` | a clock window or a date (the morning of 1 November) | `LAB` time override | the device clock |
| `button` | the visitor presses "Show me" (On tap's action, a block's Open Row) | `doAction(key)` | the action views |

**Stop** is a cue too: `stop: {on:"card_close" | "out_of_view" | "after", …}`. By default a use stops when it is out of view, and a once-only use stops at its end.

**The voice leads.** A tour step or a guide line can start any POI-scope or wall-scope use. That is R3's best wow ("Look up: the palace stood right here", with the rise playing on that line).

### 4.5 · The visitor's gate (it can only lower)
**PROPOSED** `EffectGateRule`, a pure rule. It takes the profile and the definition and returns a form: `full` → `calm` → `reduced` → `still` → `hidden`. The visitor's settings can only move an effect towards `hidden`.

| Visitor input | What it does | Default per family when lowered (D9) |
|---|---|---|
| Motion **Follow** | full | -- |
| Motion **Calm** (call 13) | no loops the visitor did not start | ambient: still frame; Wall Life loops: hidden until tapped; marker pulse: still ring; region idle: still; the rise: plays (the visitor started it) |
| Motion **Reduced** | no movement; 0.2 s fades (C13) | the rise: shown risen with a fade; reveals: fade; particles: hidden; video fills: poster; card ornaments: still |
| **Detail level** (R3 D13: Auto, Battery saver below 20 %) | caps the cost class | High → its `still` / Low form; Battery saver: ambient and particles hidden |
| **Sound** | the sound bed only when chosen (call 11, R3 D12) | -- |
| **Look** (Premium / Playful) | picks the author's look variant of the same definition (D10), cost the same or lower | none: no variant means the base |
| **Audience** | the same as the look (Family → Playful variants by default, THEME_MAP §3); an audience never adds an effect | -- |

**The rule** is "a sum of dimensions, never their product" (THEME_MAP §3). The look picks the variant, the intensity sets the values, and the gate lowers the form. These are three steps, each a single choice.

### 4.6 · Media in the same model
- **Assets** are Library records (R3 §4.2: `MediaAsset`, review, still, pack tier). Uses refer to them by `media:<id>` (R3 D16).
- **The media components** (P5: model, panorama, compare, gallery) are **definitions of how a medium is shown**. Their display defaults already live in the Block Library: Unity's `BlockKindSetting.default_variant` and `field_defaults` (`LibraryDefault`). So "a wall's 3D models fit Yaw safe and spin" is a **wall-scope default**, and a block storing its own value is the use. That is the same shape, already in Unity.
- **The configuration stays in the block** (MEDIA_MAP decision 2). The wall object and On tap read it by key.
- **World media effects become picks of definitions:**
  - The block's `rise` On / Off becomes `rise: none | <definition key>`, for example "Rise from the tiles: 1.2 s clip, ghost 40 %" or later "Tile-grid dissolve". The rise is then a `world_object` definition with its reduced forms.
  - Compare's `corners` and `wall_picture` stay placement.
  - The hero's `depth` / `layers` stay content. Its `drift` becomes the hero's `card_ornament` pick, keeping its 6 pt default.
- **Media used as an effect** (a region's video fill, a zone's living tiles, an ambient sound bed) is a use whose `place.media` names a Library asset. Its still is the asset's `motion.still` (R3 D8). So the gate always has a still to fall back on.

### 4.7 · What moves where

| Today (Lab `D` / Unity) | Becomes | Editor home (before → after) |
|---|---|---|
| W `D.point_styles` → planned `D.wall.point_styles` | definitions, family `point_style` (`D.lib.effects`, wall scope) | Global Scene › Point styles → **Library › Point styles** |
| `D.wall.point_default` | a wall-scope use (the slot "point style") | Global Scene › the wall (unchanged place) |
| W `D.styles` → planned `D.wall.region_styles` | definitions, family `region_look` | Global Scene › Region styles → **Library › Region looks** |
| `D.wall.region_default`, per POI `style_override`, per shape `style` | uses at wall, POI, shape (the slot "region look") | Global Scene / Specific Marker › Shapes (unchanged) |
| W `D.tap_layouts` → planned `D.wall.on_tap.styles` (+ base elements, tag and action components) | definitions, family `on_tap_style` (the components stay its parameters) | Global Scene › On-tap styles → **Library › On-tap styles** |
| `D.wall.on_tap.default`, per level `tap_layout`, per POI `on_tap.style` | uses (the slot "On tap style"); a POI's button show / hide stays content | Global Scene / Specific Marker (unchanged) |
| W `D.life.wall[]`, per POI `world.content[]` (with each kind's settings on the row) | **definitions** per kind, with presets ("Bird crossing", "Cloth in the wind", "Door swings open", "Pigeons", "Passer-by") + **uses** (anchor, cue, delay, every) | Global Scene › Wall Life and Specific Marker › Alive: the rows keep their place; the kind's settings go to **Library › Wall Life** |
| W `life.settings.reduce_motion_state`, each row's `reduce` | gone: the definition's `reduced` forms + the gate | -- |
| Unity `EffectDefaults` (pulse, ripple, halo, beacon parameter blocks) | definitions, family `marker` (the Framework's six, the wall's own values as variants) | Global Scene › Effects → **Library › Effects › Marker** |
| Unity `EffectDefaults.effects_enabled` | a policy ("marker effects On") plus the gate's Detail level | App › Effects |
| Unity `HierarchyLevelEntry.ripple_effect` / `halo_effect` / `pulse` / `rotate_contour` | **level-scope uses** (kept as the level table's Effects column) | Global Scene › Hierarchy Levels (unchanged) |
| `D.blocks.effects` (card edges, lines, light, moving) | definitions, family `card_ornament` (same shape, block scope) | **Card tab's Block Library** (stays: card-only, Unity's `card_settings`), drawn with the same widgets |
| `D.blocks.motions` (entrances), `styles`, `patterns`, `inter` | unchanged homes (the card's Block Library); they adopt the same row shape (★ default, used by, ▸) | Card tab (unchanged) |
| `model_3d.rise` (MEDIA_MAP, PROPOSED On / Off) | `rise: none | <world_object key>` | Specific Marker › the 3D block (unchanged place) |
| R3 `D.media.assets` | `D.lib.media` | **Library › Media** (R3's Media tab, renamed Library) |
| `D.wall.theme.motion` (the author's motion level) | stays (a theme knob); read by the gate | App › Depth and motion (unchanged) |
| `P.profile.motion`, `P.prefs` (life, sound), R3's `P.prefs.detail`, `P.prefs.soundBed` | the gate's inputs | Settings (unchanged) |

### 4.8 · What is new
- **Ambient and wall reveal definitions.** None exist today. A starting set:
  - Reveal: "Tiles turn in" (Unity's `Reveal` drives this for rows: reuse its options), "Glaze sweep" (a light band across the glaze).
  - Ambient: "Warm afternoon light", "Dust motes", "River glints" (a zone), "Sea mist" (a zone), "1 November morning" (a date cue).
  - Sound bed: "Bells", "River", "Market".
  - World object: the rise; "Then & now on the wall" as a world object fed by the Compare block.
- **Zones** (D4): a shape on the wall with no card. W's shape tools are reused, and a zone can be named for the guide.
- **The cue vocabulary** and its bus (§4.4). It is the one place a tour step or a guide line can start an effect.
- **Policies:** the App tab › Effects (D8, D15).
- **Wall Kits** (D11). A kit is a named list of uses for the wall, its levels and its zones by role (for example "the sky zone"), plus a thumbnail. Three Framework kits:
  - **Quiet heritage**: a gold shimmer on level P, a still region look, "Tiles turn in", no ambient.
  - **Living panel**: Wall Life on the figurative scenes, river glints, a soft halo.
  - **Showcase night**: the rise on showcase places, warm light, the sound bed offered.
- **"Everything on this wall"**: a read-only list of every use, grouped by scope, with its cost and its ▸, and a jump to its home (D13).

### 4.9 · Unity names (checked against `Assets/` on 2026-11-17)

| PROPOSED | Kind | Clash check |
|---|---|---|
| `EffectDefinition` | `[Serializable]` class (definition) | none |
| `EffectLibrary` | ScriptableObject: the Framework's set (`Resources/TileStories/EffectLibrary.asset`), + the wall's list in `config.json` (`effect_library`), looked up wall first by `EffectLibraryLookup` (as `CardMediaLibraryLookup`) | none |
| `EffectUse` | `[Serializable]` on `WallConfigData` (`effects`), `HierarchyLevelEntry` (keeps today's columns, migrated later), zone and shape data, `POIData` (`effects`) | none |
| `EffectCue` | enum + `EffectCueBus` (static, as `SelectionEventBus`) | none (avoid a bare `Cue`: `VttRule` and `CardPagerView` have nested `Cue` types) |
| `EffectResolver` | pure static (as `MarkerVisualResolver`) | none |
| `EffectGateRule` | pure rule (as `SheetStopRule`, `RevealRule`) | none |
| `EffectDirector` | MonoBehaviour under the wall's root: runs uses, the budget, the showcase queue | none |
| `EffectFamily`, `EffectIntensity`, `EffectCost` | enums | none |
| `WallKit` | ScriptableObject (the Framework's kits) | none |
| `WallZone` | `[Serializable]` (a shape with no card) | none |
| `MediaLibrary`, `MediaAsset` | R3's names | none |

**Unity names avoided on purpose:**
- `Preset` (`UnityEditor.Presets.Preset`);
- `Volume` and `VolumeProfile` (URP; the project has a `DefaultVolumeProfile.asset`);
- `VisualEffect` / `VisualEffectAsset` (VFX Graph);
- `Placement` (nested in `ArPlacementRule` and `SpotlightCropRule`);
- `Trigger` (an Animator concept).

`EffectDefaults` keeps its name until its migration (§5.4).

**Folders (guess):**
- `Runtime/Effects/` for the data and the rules;
- `Runtime/UI/World/Effects/` for the views (beside `UI/World/Markers/` and `GuideCharacter/`);
- the Wall Life kinds under `UI/World/WallLife/` (SCREENS_MAP's guess).

The ambient light is **Native** (a URP light and the AR light estimation). Particles are **Native** (`ParticleSystem`; VFX Graph only where compute is available, guess). Region fills and the rise are **Build** (URP shaders). Wall Life is **Import** + **Build** (SCREENS_MAP §1.5).

### 4.10 · The Editor screens

**The Library tab** (D12) is R3's Media tab, renamed. It is an accordion like the other tabs, each row with ▸ demo and ? help. Its sections:
- **Media**: R3 §4.3, unchanged.
- **Effects**, by family.
- **Point styles**.
- **Region looks**.
- **On-tap styles**.
- **Wall Life**.
- **Kits**.

Each section is a grid of **preset cards**: a live looping thumbnail, the name, a Framework or Wall badge, the cost dot, and "Used by N". A card opens as a foldout with these parts:
- *Parameters*: grouped and typed. A Framework definition shows them read-only with **"Make a wall version"**.
- *Intensities*: Soft / Normal / Strong side by side, each with its demo.
- *When motion is reduced*: the Calm and Reduced forms, each with its demo, with the profile bar's Motion applied.
- *Looks*: the Premium and Playful variants.
- *Cost*.
- *Used by*: links that open each use in its home.
- *Unity*: its path and component, read-only.

A wall version shows the bold + blue bar + ↺ only on its changed parameters. This is the plan's one allowed marking ("where Unity has the same idea … like a Prefab Variant").

**Applying a preset in 2 taps, then tuning it:**
1. **Tap 1:** in the Scene view (P4's Phone | Scene switch), select the target: the wall, a zone, a shape or a marker. A **✦ Add effect** chip appears on its selection toolbar. In Specific Marker and Global Scene the same chip heads the target's "Alive" group.
2. **Tap 2:** a sheet of preset cards opens, **filtered to what the target allows** (its scope, D-families), with "Suggested here" first. Suggestions use the target's category, its level, and whether it has a 3D block or a then picture. Tapping a card applies it with Normal intensity and its default cue, and **the demo plays at once** on the phone.
3. **Tune:** the new use's rows appear in the target's home:
   - **Preset** (`psel`, with thumbnails);
   - **Intensity** (`seg` Soft / Normal / Strong);
   - **Starts when** (`psel` of the cues the definition allows), with **Delay** and **Every** indented under it;
   - the placement fields;
   - **On / Off**;
   - ▸ demo;
   - **Edit preset (used by 4)…** and **Save as a new preset…**

   Each change is one Undo step.
4. **A whole wall in 2 taps:** Global Scene › the wall › **Start from a kit** shows the kit cards, each with a before / after demo of the whole wall. Apply copies the uses and tags them "from Kit". **Compare with the kit** later lists the differences.

**Where uses are edited** (D13):
- Global Scene: the wall, zones, the level table's Effects column, and "Everything on this wall";
- Specific Marker: the POI's Alive group, its shapes, its blocks;
- Card tab: the block kinds;
- App tab › Effects: the policies (D8, D15) and what visitors may switch off.

**The Unity POI Editor** mirrors this. Each preset card is a UI Toolkit `VisualElement` with a RenderTexture thumbnail (guess). The rows map as Popup → `DropdownField`, Segmented → `ToolbarToggle` group, and the used-by list → `ReorderableList` (THEME_MAP §4's mapping).

### 4.11 · The build checks
Each check is in the Lab's `build.py` / `check_structure.js` and in a Node test. Later each one is a Unity EditMode test.

1. **No dangling keys.** Every use names an existing definition. A definition in use cannot be deleted: the Editor shows its users.
2. **Declared fields only.** A use holds only `def`, `intensity`, `cue`, `place` (with the definition's declared placement keys) and `on`. Any other field fails the build. This is the override-creep guard (D2).
3. **Variant depth ≤ 1** (D5). A variant's base exists.
4. **Reduced forms declared** (D9). Every definition has its Calm and Reduced forms. Every moving media use has a still (R3 D8).
5. **The gate reach test.** It switches Motion (Follow / Calm / Reduced), Detail level, Battery saver and sound, and checks that **every active use** changes to its declared form. No effect may keep moving under Reduced. This is the effects' counterpart of P3's reach test.
6. **Scope and cue are allowed.** A use sits at a scope its family allows, and its cue is one the definition accepts (`in_view` needs a shape, zone or POI; `tour_step` names an existing step).
7. **Budget** (D15). A wall's worst-case in-view sum is computed by the camera sweep (W's sweep, ported in P4) and must stay within the App's budget. The Editor warns, and the build refuses.
8. **Tokens only.** A definition's colours are token roles. A hex value fails (the P3 ratchet extended to `D.lib.effects`).
9. **Unity-buildable.** Every definition names its Unity path (Native / Build / Import) and component. A Browser-only technique fails, as the Unity lint already does.
10. **Library hygiene.** Unused definitions are listed as a warning, not a failure. Kit references resolve. A use's `media:<id>` is Approved for visitor packs (R3 D3).
11. **Words.** Every definition's name and every zone's name exist in every wall language, through the language service.

## 5 · Part 3: a critical analysis

### 5.1 · Alternatives

| | **A · Keep eight homes** (today's path: each domain's own named styles, P4 ports W as it is) | **B · Full live inheritance** (Prefab-Variant / Figma style: any field overridable at any scope, chains of variants) | **C · Volumes** (URP / Unreal style: global and local "effect profiles" with priority and blend, everything layered) | **D · Timeline per wall** (RCP Sequences / Mattercraft States: the author scripts the wall as a show) | **Recommended: E · Library, Uses, Cues, Gate** |
|---|---|---|---|---|---|
| Learn once | No: 8 shapes | Yes | Yes | Yes for shows, not for markers | Yes |
| Easy wow | Medium (W's presets are good) | Medium (power, but many knobs) | Medium (blending is invisible to authors) | High for one showcase, low for 100 places | High (kits, suggested presets, live thumbnails) |
| Tuning per place | per domain | anything, anywhere | by adding a local volume | by editing the timeline | intensity + "Save as a new preset" |
| Override hell risk | Low (each is small) | **High** | Medium (priority puzzles; "undefined order when priorities tie", Unreal) | Low | Low (declared fields only, depth 1) |
| Unity fit | each needs its own code | Prefab Variants exist, but the wall's data is JSON (`config.json`), not prefabs | URP Volumes exist, but only for post-processing | Timeline exists; heavy per wall | the existing patterns (`EffectDefaults` + levels, wall-first libraries, `field_defaults`, pure resolvers) |
| Accessibility | four reduce rules | per field | blend weights can leak motion | a calm twin of a whole show | one gate, one test |
| Plan rules | keeps "define, assign, place" | **breaks** "never overridden one by one per POI" | bends it | keeps it | keeps it |
| Cost to build | 0 now, then 8 times the same work | high (diff, apply, revert UI) | medium | high | 1 round (P4.0) + porting P4 into it |

**Take from the others:**
- From **C**, **slots** (one winner per family per target) and **blend**: a reduced form fades in 0.2 s instead of snapping.
- From **D**, the **cue chain** (`after` a cue, `tour_step`). One "moment" can be built as a few uses with chained cues, so no separate timeline editor is needed. A timeline remains a later option for the rise's richer form (P5's clip is the simple one).
- From **B**, the **variant with ↺**, limited to one level and to whole definitions.
- From **A**, each domain's **good presets**: W's six On tap styles, its nine region styles, its point styles and its Wall Life kinds all become Framework definitions, so nothing good is lost (the "framework merges all good options" rule).

### 5.2 · The pitfalls and their guards

| Pitfall | How it bites | The guard |
|---|---|---|
| **Override hell** | 40 places each with "just one tweak"; nobody knows why one marker looks different; changing the preset changes 39 | declared fields only (check 2); tuning by named intensity; a different look is a **named** wall version, visible in Used by |
| **Too many knobs** | a definition with 25 sliders on the first screen | the Library shows intensities first, parameters folded; a use shows 4 rows (Preset, Intensity, Starts when, On); parameters are typed, with ranges and defaults; developer-only rows marked as such |
| **Preset sprawl** (the opposite: 30 "Gold shimmer 2") | every tweak saved as a new preset | "Save as a new preset" asks for a name and shows the closest existing one; the unused warning (check 10); the depth limit |
| **Presets drifting** | a kit applied in March no longer matches the kit; a Framework update changes a wall's look silently | kits are copies, tagged, with **Compare with the kit**; Framework definitions are **versioned** and a wall variant pins its base's version, so a Framework change shows as "base updated: review" (RCP's Reset / Propagate idea) |
| **Stacking** (performance, visual noise) | ambient + Wall Life + marker pulse + a region video, all in view | slots (one per family per target); policies (D8); the cost budget (D15, check 7); things sleep while the card is at Full |
| **Accessibility gaps** | a new effect with no calm twin | check 4 + the gate reach test (check 5) |
| **Trigger spaghetti** | cues that start cues that start cues | one level of `after` chaining in v0 (guess); "Everything on this wall" shows each use's cue in words ("When Azu says 'the palace stood here'") |
| **Migration** | eight existing shapes, Unity data in `config.json` | Lab first, Unity later (the "prototype only" rule): P4 ports W's data straight into the new shape, never into an interim one. For Unity (when the developer says so): `EffectDefaults` becomes the Framework's six `marker` definitions plus the wall's variants (its values compared with the Framework's: a variant only where they differ), and the level columns become level-scope uses. A one-shot converter with a round-trip test (as `BlockKindRoundTripTests`), with no alias layer (`00-process`: no shims) |
| **The developer's mental model** | "is this a style, an effect or a setting?" | the three kinds of "general" (§4.3) are printed at the top of the Library tab; every row's ? help says which layer it is |

### 5.3 · The recommendation
**Adopt E (D1), built as a foundation round before P4 (D14).**

- **Why now:**
  - P4 is about to port W's region styles, point styles, On tap styles and Wall Life (about 330 KB of JS). Porting them into the shared shape costs the same as porting them into eight shapes. Changing them after P4 costs a second port.
  - The Editor's Global Scene rows for these do not exist yet in the home Lab. They are headings today (`editor/global-tab.js` GSECS). So moving their definitions to the Library tab costs nothing.
  - Every element of E is already proven in Unity's code. E unifies; it does not invent.
- **What E deliberately does not do:**
  - no per-field overrides;
  - no live kits;
  - no timeline editor in v0;
  - no variant chains;
  - no effect that a visitor's profile can raise.

### 5.4 · Where it lands

| Phase | What lands |
|---|---|
| **P4.0 · Effects foundation** (NEW, PROPOSED, 1 round, after P3) | `src/effects/` (the definition registry and the Framework catalogue, the resolver with slots, the cue bus on B's hooks `on` / `emit`, the gate, the director with the policies and the budget); `D.lib.effects`, `D.app.effects` in `core/state.js` + `STATE_MAP.md`; the kit widget **preset picker** (card grid with live thumbnails) and the use rows; the Library tab's shell with the Effects section (the marker family first: Unity's six effects, so the Lab and Unity agree); checks 1-6 and 8-9; the gate reach test's frame. Size (guess): about 10 files, 1,200 lines |
| **P4.1-P4.4** (as planned, onto P4.0) | P4.1: the wall, zones (D4), region looks and point styles **as Library definitions**, the level table's Effects column, the wall reveal and the first ambient definitions. P4.2: On tap styles as definitions. P4.3: Wall Life kinds as definitions with presets, uses with cues; Azu's disc. P4.4: Settings' Detail level and Sound of the place (the gate's inputs); "Everything on this wall"; the budget check (check 7) on the ported sweep |
| **P5.1-P5.2** | `world_object` definitions: the rise (a pick on the 3D block), Then & now on the wall; the hero's drift as a pick; media used as effects (region and zone fills) |
| **P5.3** (R3, PROPOSED) | Library › Media (the `MediaAsset` records, review, labels); `media:<id>` in uses; check 10 |
| **P6** | the Block Library's rows (`D.blocks.effects`, motions, styles) take the same shape (★ default, used by, ▸, reduced forms); `card_ornament` definitions; block-scope cues (`block_seen`) |
| **After P6** (1 small round, PROPOSED) | Wall Kits (D11): three Framework kits, Start from a kit, Compare with the kit |
| **After the merge** (the developer's go for Unity) | `EffectDefinition`, `EffectLibrary`, `EffectUse`, `EffectCue`, `EffectResolver`, `EffectGateRule`, `EffectDirector`; the `EffectDefaults` migration; the POI Editor's Library and preset picker; the time of day and the date cues on the device clock |

**Safe parallel work** (the "look for safe parallel work" rule):
- the Framework catalogue's content (names, words EN / PT, intensities, reduced forms, Unity paths for about 30 definitions) can be drafted as a data file outside `src/` while P3 runs;
- the kits' three before / after captures can be drafted too.

## Sources

**Snap Lens Studio**
- Script components and `@input`: https://developers.snap.com/lens-studio/features/scripting/script-components
- Prefabs: https://docs.lensstudio.com/develop/foundation/lens-studio-workflow/prefabs
- Lens Fest 2025 (Lens Studio AI, Mobile / Web): https://newsroom.snap.com/lens-fest-2025

**TikTok Effect House**
- Release notes (v5.16.0, Effect House AI): https://effecthouse.tiktok.com/latest/release-notes-latest
- Template tutorial: https://effecthouse.tiktok.com/learn/guides/tutorials/template-tutorials/randomizer-2d

**Apple Reality Composer Pro**
- Prototypes, overrides, Propagate / Reset / Make Unique: https://developer.apple.com/documentation/realitycomposerpro/realitycomposerpro-essentials-understandingprototypes
- Migrating to RCP 3 (Timelines → Sequences): https://developer.apple.com/documentation/realitycomposerpro/realitycomposerpro-essentials-updating-migrated-assets-to-reality-composer-pro-3
- RCP2 timelines (WWDC24): https://developer.apple.com/videos/play/wwdc2024/10102/

**Adobe Aero (closed)**
- https://helpx.adobe.com/aero/aero-end-of-support-faq.html
- https://community.adobe.com/questions-82/announcing-adobe-aero-end-of-support-1219182
- https://en.wikipedia.org/wiki/Adobe_Aero
- Its Trigger → Action taxonomy is from memory **[unverified]**.

**Zappar Mattercraft**
- Component props: https://docs.zap.works/mattercraft/zcomponents/component-props/
- Animation system: https://docs.zap.works/mattercraft/animation-system/
- Timelines: https://docs.zap.works/mattercraft/animation-system/timelines/

**Artivive**
- https://www.artivive.com/
- https://www.artivive.com/course/module-2

**Unity 6**
- Prefab Variants: https://docs.unity3d.com/6000.0/Documentation/Manual/PrefabVariants.html
- Instance overrides: https://docs.unity3d.com/Manual/PrefabInstanceOverrides.html
- Presets: https://docs.unity3d.com/6000.0/Documentation/Manual/Presets.html
- ScriptableObject: https://docs.unity3d.com/6000.0/Documentation/Manual/class-ScriptableObject.html
- VFX Graph properties: https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.0/manual/Properties.html
- URP Volumes: https://docs.unity3d.com/6000.1/Documentation/Manual/urp/Volumes.html
- Volume component reference: https://docs.unity3d.com/6000.1/Documentation/Manual/urp/volume-component-reference.html

**Unreal Engine 5**
- Niagara (inheritance, User parameters): https://dev.epicgames.com/documentation/unreal-engine/overview-of-niagara-effects-for-unreal-engine
- Post Process Volumes: https://dev.epicgames.com/documentation/unreal-engine/post-process-effects-in-unreal-engine
- Material Instances: https://dev.epicgames.com/documentation/en-us/unreal-engine/instanced-materials-in-unreal-engine **[URL unverified]**
- Blueprint "Instance Editable" and Data Assets: from memory **[unverified]**.

**Figma**
- Component properties: https://help.figma.com/hc/en-us/articles/5579474826519-Explore-component-properties
- Slots: https://help.figma.com/hc/en-us/articles/38231200344599
- Extended collections: https://help.figma.com/hc/en-us/articles/36346281624471-Extend-a-variable-collection
- Schema 2025: https://www.figma.com/blog/schema-2025-design-systems-recap/
- Detach: https://help.figma.com/hc/en-us/articles/360038665754-Detach-an-instance-from-the-component

**Design tokens**
- DTCG first stable version: https://www.w3.org/community/design-tokens/2025/10/28/design-tokens-specification-reaches-first-stable-version/
- Format 2025.10: https://www.designtokens.org/TR/2025.10/format/
- Material 3 tokens (ref / sys / comp): https://m3.material.io/foundations/design-tokens

**WordPress and Sanity**
- Synced pattern overrides: https://developer.wordpress.org/news/2024/06/an-introduction-to-overrides-in-synced-patterns/
- Sanity schema types: https://www.sanity.io/docs/studio/schema-types
- Initial value templates: https://www.sanity.io/docs/studio/initial-value-templates

**ECS and level editors**
- Flecs prefabs: https://www.flecs.dev/flecs/PrefabsManual.html
- Godot scenes and instances: https://docs.godotengine.org/en/stable/getting_started/step_by_step/nodes_and_scenes.html
- Godot `Node` (`is_editable_instance`): https://docs.godotengine.org/en/stable/classes/class_node.html

**Drift and pitfalls**
- Unity forum on variants and overrides: https://discussions.unity.com/t/gameobjects-not-in-same-order-as-in-prefab/719626
- Detached Figma instances: https://www.reddit.com/r/FigmaDesign/comments/1td5u1n/detached_instances_slowly_destroyed_our_design/

**Not verified on a live page:**
- Effect House per-instance prefab overrides;
- the RCP 3 equivalent of promoted Shader Graph inputs;
- a Mattercraft "Variants" feature (none found);
- a DTCG Resolver module;
- WordPress 6.9 custom override attributes (a community source only).

**Project files (read only):**
- `proj_guides/_4.2_Lab_Merge_Plan.md`;
- `_4.2_TileStories_Lab/lab_src/STATE_MAP.md`, `THEME_MAP.md`, `SCREENS_MAP.md`, `MEDIA_MAP.md`, `BLOCKS_MAP.md`, `src/core/state.js`, `src/editor/global-tab.js`;
- `_4.2_TileStories_Lab/research/MEDIA_SOURCING.md`, `R3_features_organisation.md`; R4 (scratchpad);
- `TileStories/Assets/Framework/Runtime/Core/WallConfigData.cs`, `Core/CardConfigData.cs`, `POI/MarkerVisualSettings.cs`, `POI/MarkerVisualResolver.cs`, `UI/Screen/Cards/IBlockView.cs`, `Blocks/Media/CardMediaLibrary.cs`, `UI/Theme/ThemeAsset.cs`, `UI/LookKit/Reveal.cs`.
