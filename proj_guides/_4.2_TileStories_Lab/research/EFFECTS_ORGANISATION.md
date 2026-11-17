# Effects, markers and media: one organisation (version 0, 2026-11-17)

The synthesis of six research reports, written for the developer's decisions. Each report cites its sources and marks its guesses.
- `MEDIA_SOURCING.md`, the synthesis of R1-R3:
  - `R1_3d_models.md`: 3D;
  - `R2_video_animation.md`: video;
  - `R3_features_organisation.md`: features and the Media Library.
- `R4_ar_mural_competitors.md`: what mural and landmark AR products do.
- `R5_authoring_layers.md`: how authoring tools layer definitions, instances and scopes, and the proposal for TileStories.
- `R6_wall_effects_feasibility.md`: tracking on azulejo walls, the effect families, comfort, law, the field test.

## 1 · The answer: five layers, one resolver (R5)

| Layer | Says | Holds |
|---|---|---|
| **1 · Library** | **what** an effect or asset is | the assets (3D, video, images, sound), each with its provenance, licence, AI record, evidence and certainty, LODs, still fallback, label and review state (R3); the **effect presets**, each a definition with declared knobs, a Calm and a Reduced form, a cost class and a default trigger |
| **2 · Uses** | **where** an effect plays | a use picks a preset at the smallest scope that holds everything it touches: App → Wall → Level → Zone / Region → POI → Block. It stores only the pick, an intensity (Soft / Normal / Strong), its placement and its cue. Another look means a new named wall version of the preset, never per-value overrides (the plan's rule) |
| **3 · Cues** | **when** it plays | one list of triggers: wall found, in view, focus, tap, card open, tour step, guide line, time and date |
| **4 · App policy** | **how much at once** | one showcase moment at a time; at most 3 looping effects in view; a cost budget per wall (the build refuses a wall over it); device tiers |
| **5 · Visitor gate** | **how little** | Reduce Motion, Calm, the look and the audience can only choose a quieter variant, never raise one |

**"General vs specific" in one sentence:** the Library says what an effect is, a use says where and when, the App says how much at once, and the visitor says how little.

TileStories already does this in 8 places, each built differently: Unity's `EffectDefaults`, the media / sprite / font libraries, the Block Library's `field_defaults`, and W's region, point, On tap and Wall Life styles. The resolver unifies them, and its four Reduce Motion gates become one.

**Unity names**, checked: none clashes in `Assets/`, and they avoid Unity's own `Preset`, `Volume`, `VisualEffect` and the nested `Cue`.
- `EffectDefinition`, `EffectLibrary`;
- `EffectUse`, `EffectCue`;
- `EffectResolver`, `EffectGateRule`, `EffectDirector`;
- `WallKit`, `WallZone`.

## 2 · Markers and triggers (R4, R6)

**Marker shapes:**
- a point;
- a region mask;
- an edge line;
- a set of tile cells;
- the whole facade;
- a Zone: a shape with no card, for effects only.

**Immersal is the one tracker** (the developer's decision, 2026-11-17, replacing the research's "one tracker per scale"):
- Each wall has one Immersal map (`immersal_map_id`). Every marker shape (point, region, zone, line, whole wall) and the georeference are placed in that map's frame, and `ImmersalWallTracker` positions all of it.
- The art has soft edges by default. Immersal's registration on a facade is about 5-30 cm (a guess).
- **An image fine-lock** (2-3 reference photos of a panel) is optional. It is added only where the field test shows drift on a tile-edge effect, and it registers into the same map frame, never a second coordinate system.
- ARCore Geospatial stays a note, only for content far from any mapped wall.

- A GPS radius unlocks the place. Every wall has a QR code.
- **Fallback for every effect:** it takes a background picture and a wall pose. In AR these are the camera and the tracker; in the non-AR path and the Lab, they are the wall's reference photo and a fixed pose. Nothing needs the camera to be seen.

**Azulejo caution:**
- Pattern tiles (*padrão*) are poor image targets: repetition and glaze. For those, track the building, not the tiles.
- Figurative panels, and crops that include a door, a plaque or ironwork, are good targets.
- Repeating patterns make good animated content.

**Lisbon coverage** is unconfirmed for both Google and Apple. Both can be checked from a desk with the real coordinates.

## 3 · The effect catalogue (R6's top 12 by wow-to-risk)

1. a portal into the past;
2. the living panel;
3. sound zones;
4. glaze glint and light sweep;
5. one figure moves (needs a clean plate);
6. then and now, from the photographer's spot;
7. particles;
8. a figure steps out of the panel;
9. windows glow at dusk;
10. tiles spread across the facade;
11. a lost building rises;
12. relighting.

**Art rules:**
- redraw the whole panel instead of laying a see-through copy over it;
- adding light is forgiving, darkening the real wall is not;
- under 3 flashes per second;
- a "freeze the frame" option.

**Device tiers, chosen at run time:**

| Tier | What it has | Effects |
|---|---|---|
| 0 | no AR: photo mode + sound | any phone |
| 1 | basic AR | 1-7, 9 |
| 2 | depth / Geospatial | 8, 10, 11 |
| 3 | LiDAR | relighting extras |

**How they are made:**
- shaders first, AI video for real movement (R2);
- Unity's Particle System, not VFX Graph, which is still a preview on mobile;
- a simple facade stand-in for occlusion.

## 4 · Media governance (R1-R3)
- **Sourcing** in four tiers: lost heroes from a partner or a hybrid Blender + AI rebuild; standing buildings by photogrammetry or LiDAR + OSM; props from CC0, then paid AI; squares from OSM + LiDAR + procedural.
- **Licence traps:** Google 3D Tiles, Cesium and Mapbox cannot ship; Hunyuan and MiniMax exclude the EU; free tiers are non-commercial; Eleven Music is limited below Scale.
- **Review:** Draft → In review → Approved → Retired. Only approved assets ship.
- **Disclosure:** every reconstruction shows a "Reconstruction" tag (plus the EU icon when AI took part, AI Act Art. 50) and "How we know"; every AI clip carries a C2PA manifest.
- **Law (R6):**
  - Portugal's freedom of panorama likely excludes commercial use, so animating 20th-century or living artists' tiles needs a licence;
  - scanning a listed monument may need its managing body's permission;
  - Geospatial needs Google's privacy disclosure text; Immersal on-device is the private option;
  - the souvenir photo gets a face blur.

## 5 · The decisions (each "which default for this Editor option")

**Structure (R5, R3)**
1. The five-layer model, with one resolver.
2. A use stores only a pick, an intensity, a placement and a cue. Another look is a new named wall version.
3. Presets live in the framework and in the wall, wall first. An App library exists only for apps with several walls.
4. Zones (shapes with no card) are On.
5. Variants go one level deep.
6. Editing a preset applies it everywhere, showing "Used by N", with Undo.
7. Wall Kits are copied on apply, with "Compare with the kit".
8. **One Library tab** (the seventh Editor tab) holds assets and presets.
9. Uses are edited on their target, plus a read-only "Everything on this wall" list.
10. Blocks refer to assets by library key (`media:<id>`).

**Triggers and fallback (R4, R6)**

11. Each effect family has a default trigger.
12. The trigger stack: GPS unlock + the wall's Immersal map (an image fine-lock only where the field test shows drift); the fallbacks are tap-to-place, then the 2D card; a QR code at each wall.
13. Every effect also runs without AR (background + pose), a fixed rule.

**Comfort and budget (R5, R3, R6)**

14. One showcase moment at a time and at most 3 loops in view. Each effect declares a cost class, and the build refuses a wall over its budget.
15. Every effect declares its Calm and Reduced forms and a still image (a build check).
16. The look and the audience only pick variants, never raise.
17. "Lower the phone" after 45 s, and "freeze the frame" On.
18. The detail level and the device tier are Auto, with a battery saver below 20 %.

**Media (R3)**

19. Only approved assets ship (a fixed rule). A second reviewer is Off by default, On for institutions.
20. The reconstruction tag shows at first view, with "How we know". Certainty is shown on demand. The souvenir photo carries the label and the credit.
21. Packs download before the visit, on Wi-Fi, with Essential + Full selected. Showcase content streams when near.
22. Every paid job asks first, with a monthly cap per provider. The assistant finds and drafts; placing asks.
23. The period sound bed is Off until chosen. "Place it in your room" happens in the app.

**Phases (R5, R3, R6)**

24. A new **P4.0 "Effects foundation"** round before P4.1:
    - the definition / use / cue / resolver / gate shapes;
    - the Library tab's preset half;
    - W's styles moved onto it.

    **P5.3 "Media Library v0"** follows P5.2. **Wall Kits** come after P6. A **field tracking test** on three Lisbon walls comes first when the Unity work resumes.

## 6 · For the developer (not code)
- **Partners:** the Museu de Lisboa (the pre-1755 city model) and CHAIA / University of Évora (the Ribeira Palace).
- **Desk checks before Unity resumes:**
  - Google's and Apple's coverage for the real wall coordinates;
  - ARCore's `arcoreimg` image score on real tile photos.
- **Accounts:** re-authorise ElevenLabs; a paid image-to-3D plan when content starts.
- **Rights:** a licence for any 20th-century or living artist's tile work; the managing bodies' permission to scan listed monuments.

## 7 · Added by the developer (2026-11-17, after the organisation mock)
- **A use, in practice:** "this media, on this surface, with this look, when this happens". The file exists once; every place it appears is one use. On screen a use is shown as "Media here", never by the word "use". There are five surfaces, each edited in one fixed place:
  - **on the wall, by itself** (it plays on its cue): Marker › the place › On the wall;
  - **quick buttons on the marker** (shown in the world view when a marker is tapped): Marker › the POI › Buttons on tap;
  - **a card block**: Card;
  - **an experience page** (a route stop, a game): Experiences › its page;
  - **links between surfaces** (for example, the card's "Show it on the wall" opens the same media on the wall): an action of a use, never a copy.

  The Library shows "Used in N places", with a link to each one.
- **Composition in four levels, always by reference to the Library:**
  1. elements (the files);
  2. components (an element plus its controls, defined once in code), for example a carousel, then-and-now or an image tour;
  3. panels (the card's blocks: a grid of components and text);
  4. pages (the card, an experience page, the wall scene).

  A panel holds no panel. A gallery or a then-and-now is a component, not an asset. One component has two presentations, In a card and On the wall.
- **The Experiences tab** (the eighth) holds routes and games.
- **The Media Library is per wall for now,** with the folder as each element's home: `<wall>/media/_wall/`, `pois/<poi>/`, `zones/<zone>/`. "Add" copies the chosen file there. The home does not limit where an element is used. An App library comes only with several walls.

## 8 · The mock v2's 24 open points: all recommendations accepted (2026-11-17)
1. Hunt targets and lines are zones, in point or line shape. A route's path is drawn from its stops.
2. A new cue, **Button**: an on-screen button toggles, for example, Today's map.
3. One cue per media. Each gesture cue declares its framework fallback (a draggable lens, a tap).
4. Intensity applies on the wall only. In cards and pages, Calm and Reduce Motion pick the variant, and an AR-only control hides below its device tier.
5. A wall may have several planes, each with its photo pose in the wall record.
6. The georeference is stored per wall. It is derived when the Immersal map is already geo-aligned.
7. App-level media counts against every wall's budget. A showcase wins by:
   1. the route's order;
   2. then the visitor's gesture;
   3. then the most recent.
8. Media listens for Tour step; a stop owns only its page. The Guide line cue references a Guide line id.
9. A wall look derives one level from a framework look.
10. Every visitor-facing word is translated in Languages & Terms.
11. A panel belongs to one page; reusing one means duplicating it.
12. The button sheet uses the In a card presentation. A link stores its own look, and it counts against the budget while it is open.
13. Image-tour stops belong to their component.
14. A route's page-only media has its home in `media/routes/<route>/`.
15. Versions are a list inside one element. Old versions stay as Retired.
16. Only approved elements ship. A component left incomplete is hidden.
17. Effects with no file (glint, particles, window light) are components too, for uniformity.
18. "Move to App" moves shared elements to an App Library when a second wall arrives.

**Still open, for the Editor index (`lab_src/EDITOR_INDEX.md`):**
- where panels and templates live versus the Card tab;
- looks versus templates;
- whether "Kinds reference" belongs in the Editor;
- how elements and components are grouped.
