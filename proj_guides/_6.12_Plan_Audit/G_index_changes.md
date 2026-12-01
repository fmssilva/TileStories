# G · EditorIndex.json changes for the next Lab round

- File: `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` (then `render_index.py`, `EDITOR_INDEX.md` §4 regenerated).
- Source: `_6.0` §4 (milestones M0-M15), §7; audits C §5.3, E §2, F §3; `M2_design_system.md` §6; the developer's ruling of 2026-12-01 (the index covers the final app).
- Applied by the L1/L2 Lab rounds (1.2 split in L1; the rest in L2), with `tree.js` + `ED_PLAN` kept in step.

## 0 · Global

| Key | Change |
|---|---|
| `indexVersion` | 0 → 1; `date` = the round's date; `counts` recomputed |
| `legend.block` | "the Unity milestone that builds it (`_6.0` §4): M1 … M15; LAB = never built; none = no Unity part". Values `M4-M7`, `M9+`, `after the pilot` removed (every one remapped below) |
| `legend.status` | unchanged (decided · Unity-only · later = the design state) |
| `legend.shown` (new) | "built: its drawer is registered · planned: decided, waits for its milestone · later: designed in the Lab round before its milestone · LAB". The Editor dims every part without a registered drawer and shows its milestone as a chip; `EditorPartRegistry` fails a part whose block is in `BuiltBlocks` without a drawer |
| `legend.kind.itemList` (new) | "an ordered list of registry keys: pick from the registry, Icon, Words (Aa), On/Off, ↑↓, Remove, + Add; ⚠ an unknown key or over the cap (warns, never locks)". Row fields: `registry`, `scope` (app · place · guide · keepsake · card), `max` (declared in code, shown read-only). `render_index.py` renders "(item list)"; Unity draws it with `ItemListField` |
| `legend.owner.find` (new) | "Search and filters" |
| `legend.owner.routes` | "Routes and suggestions" |
| tabs | each tab gains `block` = its first milestone (table §1) |
| moves | row ids never change on a move; each move is appended to `moved` as `{id, from, to}`. A 1.3 group that becomes a node gives its id to the node and is removed as a row |
| checks | `render_index.py` fails a `data` key whose root the Lab's `D`/`P` model lacks; `EditorPartRegistry` the same against the records |

## 1 · Tabs

| Tab | Title | Owner | Milestone | Shown |
|---|---|---|---|---|
| 0 | Editor tools | editor | M1 | built |
| 1 | App | services | M2.0 | planned |
| 2 | Marker Config | wall | M3 | built (part) |
| 3 | Places | wall | M3 | built (part) |
| 4 | Detail Card | card | M1 (built) · M12 | built (part) |
| 5 | Library | services | M2 | built (part) |
| 6 | Experiences | routes | M6 | planned |
| 7 | Guide | guide | M5 | planned |
| 8 | Languages & Terms | services | M2 | built (part) |

## 2 · Nodes (the final app, every one)

Shown = today's state with `BuiltBlocks = {M1}`; built = a drawer exists (the 22 of M1).

| Node | Id | Title | Owner | Milestone | Shown | Change |
|---|---|---|---|---|---|---|
| 0.1 | tools.editing | Editing | editor | M1 | built | row "The wall picker" M1 → M2 (later until L2's row); "Save" help |
| 0.2 | tools.the-scope-bar | The scope bar | editor | M2 | planned | — |
| 0.3 | tools.profile-differences | Profile differences | editor | M14 | later | `after the pilot` → M14; `unity` |
| 0.4 | tools.the-preview-bar | The preview bar | lab | none | LAB | `unity` names DevTools' dev panel + scenario runner (M2) |
| 0.5 | tools.the-scene-view | The Scene view | editor | M1 | built | — |
| 0.6 | tools.editor-navigation | Editor navigation | editor | M1 | built | row "Open to level · Find" → M2; row added "Only the visible rows draw" |
| 0.7 | tools.unity-s-developer-chrome | Unity's developer chrome | editor | M1 | built | — |
| 0.8 | tools.the-assistant-s-panel | The assistant's panel | editor | M14 | later | `after the pilot` → M14; `unity` |
| **0.9** | **tools.readiness-and-publishing** | **Readiness and publishing** (new, part `tools:ready`) | editor | M3 · M14 | planned | 2 rows added |
| 1.1 | app.profiles | Profiles | services | M2 | planned | row added "Audience traits" |
| 1.2 | app.design-system | Design system | services | M2.0 | planned | container; its 14 rows move to 1.2.1-1.2.6, 7.2, 1.3.4 |
| **1.2.1** | app.design-system.looks | Looks (`ap:look`) | services | M2.0 | planned | see §3.1 |
| **1.2.2** | app.design-system.tokens | Tokens (`ap:tok`, new; flag DEV) | services | M2.0 | planned | see §3.1; `ap:adds` retired into it |
| **1.2.3** | app.design-system.primitives | Primitives (`ap:fonts`, `ap:type` new, `ap:icons`, `ap:frames` new, `ap:surf` new) | services | M2.0 | planned | see §3.1 |
| **1.2.4** | app.design-system.components | Components (`ap:comp`, `ap:c:<id>`) | services | M2.0 | planned | see §3.1 |
| **1.2.5** | app.design-system.motion | Motion (`ap:motion`, new) | services | M2.0 | planned | see §3.1 |
| **1.2.6** | app.design-system.lab-tools | Lab tools (`ap:free`) | lab | none | LAB | see §3.1 |
| 1.3 | app.screens | Screens | screens | M2.0 | planned | container; groups become 1.3.2-1.3.6; What next?, Capture and share, Album → 1.9 |
| **1.3.1** | app.screens.actions | Actions [V] (`ap:acts`, new) | services | M2.0 | planned | see §3.2 |
| **1.3.2** | app.screens.start-and-first-run | Start and first run (`ap:start`, `ap:onb`, `s8onb`, `gd:g:pages`) | screens | M2.0 | planned | groups Start + Onboarding; see §3.2 |
| **1.3.3** | app.screens.settings-and-you | Settings and You (`ap:set`, `s8set`, `s5settings`, `set:help`, `ap:you`, `set:downloads`, `set:ambience`) | screens | M2.0 · M2 | planned | see §3.2 |
| **1.3.4** | app.screens.main-ar-screen | Main AR screen (`ap:main`, `ap:bar` new) | screens | M2 | planned | see §3.2 |
| **1.3.5** | app.screens.on-tap | On tap (`tap:looks`) | **wall** | M3 | planned | owner screens → wall; see §3.2 |
| **1.3.6** | app.screens.explore-and-today-s-city | Explore and Today's city (`ap:explore`, `ap:city`) | screens; `ap:city` map | M2 · M9 | planned | see §3.2 |
| 1.4 | app.sound-and-haptics | Sound and haptics | services | M2 | planned | keys (§4); 3 rows flip |
| 1.5 | app.policy | Policy (+ `pol:net`, `pol:packs`) | services | M2 | planned | see §3.3 |
| 1.6 | app.on-every-wall | On every wall | services | M14 | later | `after the pilot` → M14 |
| 1.7 | app.feedback | Feedback | feedback | M2 · M13 | planned | consent + metrics rows M2 (owner services); the rest M13 |
| 1.8 | app.together | Together | phones | M8 | planned | `M9+` → M8; row "A moment shared…" M4-M7 → M8 |
| **1.9** | **app.after-the-visit** | **After the visit** (new) | album | M11 | planned | container; 22 rows moved off 1.3 |
| **1.9.1** | app.after-the-visit.what-next | What next? (`ap:whatnext`) | album | M11 | planned | see §3.4 |
| **1.9.2** | app.after-the-visit.capture-and-share | Capture and share (`ap:capture`, `ap:capstory`, `ap:clip`) | album | M11 | planned | see §3.4 |
| **1.9.3** | app.after-the-visit.album | Album (`ap:album`) | album | M11 | planned | see §3.4 |
| 2.1 | global.categories | Categories | wall | M3 | built | "Each category's keywords" later → decided (build as written) |
| 2.2 | global.hierarchy-levels | Hierarchy Levels | wall | M3 | built | — |
| 2.3 | global.labels-and-tags | Labels and tags | wall | M3 | built (part) | "The tag looks" stays later (L3 designs) |
| 2.4 | global.markers | Markers | wall | M3 | built (part) | key (§4); "A region look's media fill" later (L3); "The wall's default label and tag picks" → decided (build as written) |
| 2.5 | global.orientation-lod-zoom-displacement | Orientation · LOD · Zoom · Displacement | wall | M3 | built | — |
| 2.6 | global.select-filter-search | Select, Filter & Search | **find** | M10 | built (part) | owner routes → find; M4-M7 → M10; rows Era filter, Minimap, Voice indicator → M10 (later, L10); ref "Today's city" → M9 |
| 3.1 | places.the-wall | The wall | wall | M3 | planned | container; + 3.1.7 |
| 3.1.1 | places.the-wall.identity-and-theme | Identity and theme | wall | M3 | planned | see §3.5 |
| 3.1.2 | places.the-wall.tracking | Tracking (`wall:scale`) | **wall** | M3 | planned | owner map → wall; M4-M7 → M3; part `wall:geo` + its 7 rows → 3.1.7 |
| 3.1.3 | places.the-wall.standing | Standing | wall | M3 | planned | — |
| 3.1.4 | places.the-wall.the-wall-s-time | The wall's time | time | M4 | built (`wall:time`) | M4-M7 → M4; 3 rows added (§3.5) |
| 3.1.5 | places.the-wall.on-the-wall | On the wall | wall | M3 | planned | key (§4); rows "A scene", "The scene's acts" → M6 (owner stories); "The map uses" → M9 (owner map) |
| 3.1.6 | places.the-wall.questions | Questions | play | M7 | planned | `M9+` → M7 |
| **3.1.7** | **places.the-wall.georeference** | **Georeference** (`wall:geo`, moved) | map | M9 | planned | 7 rows moved from 3.1.2; 1 row added (§3.5) |
| 3.2 | places.a-zone | A zone | wall | M3 | planned | "Other shapes" → decided (build as written); "Its Media · On the wall" → M14 |
| 3.3 | places.a-poi | A POI | wall | M3 | built (`places:pois`) | `unity` |
| 3.3.1 | places.a-poi.identity | Identity | wall | M3 | planned | "Name and summary", "Takes part" → decided (build as written); "Readiness" later (L3) |
| 3.3.2 | places.a-poi.position-and-shape | Position and shape | wall | M3 | planned | `pl:geo` (map) → M9 |
| 3.3.3 | places.a-poi.marker-look | Marker look | wall | M3 | planned | "Label look" later (L3) |
| 3.3.4 | places.a-poi.media | Media | card | M3 | planned | M4-M7 → M3; role [V] → [I], help "Make in 5.1 ›"; "Add · Move up" → M14 |
| 3.3.5 | places.a-poi.on-the-wall | On the wall | wall | M3 | planned | key (§4); data key on "Plays · Make media" |
| 3.3.6 | places.a-poi.card | Card | card | M3 · M6 · M12 | planned | M4-M7 → M3 (content entry for the 8 Jan report); `pl:stories` → M6; `pl:learnmore` owner feedback → card, M12; "A Knowledge Check's picks" `M9+` → M12; "The Sources block" → M12; "The blocks" help: a place picks a named look (no "Component Overrides") |
| 3.3.7 | places.a-poi.guide-script | Guide script | guide | M5 | planned | M4-M7 → M5; "The tour's end's own questions" later (L5) |
| 4.1 | card.card | Card (`s1`, + `s1snd`) | card | M1 · M12 | built | M4-M7 → M12; "Sound" → M2, part `s1snd`, decided after the OK |
| 4.2 | card.sections | Sections | card | M1 · M12 | built | M4-M7 → M12 |
| 4.3 | card.blocks | Blocks | card | M1 · M12 | built | M4-M7 → M12; "Learn more" owner feedback → card; "The guide on a card" (`n:guideon`) → M5; "Place in AR's default distance and height" → M12 (later, L12) |
| 4.4 | card.motion-and-card-effects | Motion and card effects | card | M12 | planned | M4-M7 → M12; data key on "Look assets" |
| 4.5 | card.templates | Templates | card | M1 · M12 | built (`tpl:blocks`) | M4-M7 → M12; "Page templates" → M12 (later, L12) |
| 4.6 | card.card-controls | Card Controls | card | M1 · M2.0 · M12 | built | restyle M2.0; Navigation bar → ref to 1.2.4; 2 rows added (§3.6) |
| 4.7 | card.see-it-as | See it as | card | M12 | planned | M4-M7 → M12; `unity` |
| 4.8 | card.test | Test | lab | none | LAB | — |
| 5.1 | library.all-media | All media | services | M2 | planned | "Group by home · chips · search", "Bulk review and licence" → M14 |
| 5.2 | library.media-looks | Media looks | services | M2 | planned | "The wall reveal's looks · the sound of the place's look", "Each media kind's default look pick" M2 → M3 (later, L3); "The video player's options" M2 → M6 (later, L6); passive row added "Wall Life parts" (owner wall, M3) |
| 5.3 | library.framework-stock | Framework stock | services | M2 | built | — |
| 5.4 | library.wall-kits | Wall Kits | services | M14 | later | `after the pilot` → M14 |
| 5.5 | library.packs | Packs (+ `ml:offer`) | services | M2 | planned | `unity`; data key on "The packs"; "What is offered before the visit" part `ml:offer`, decided after the OK |
| 5.6 | library.labels-credits-and-partners | Labels, credits and partners | services | M14 | later | `after the pilot` → M14; `unity` |
| 5.7 | library.authoring | Authoring | services | M14 | planned | `after the pilot` → M14; `unity`; data keys (§4) |
| 6.0 | exp.shared-rules | Shared rules | routes | M6 · M7 · M10 | planned | `exp:storyrules` M6, `exp:gamerules` M7, `exp:shared` + `exp:suggest` M10; 3 passive rows added (§3.7) |
| 6.1 | exp.routes | Routes | routes | M10 | planned | key (§4); data key on "The interest routes"; "Written routes from scratch", "Its stops' own lines and a page of blocks" → M10 (later, L10); "Its Media", "Routes that cross walls" → M14 |
| 6.2 | exp.games | Games | play | M7 | planned | `M9+` → M7; 7 fixed rows → one item list (§3.7) |
| 6.3 | exp.moments | Moments | stories | M6 | planned | M4-M7 → M6; "A day in 1700", "How one starts: a date" → M6 (later, L6) |
| 6.4 | exp.stories | Stories | stories | M6 | planned | M4-M7 → M6; "A panel's caption" → M6 (later, L6) |
| 7.0 | guide.media | Media | guide | M14 | later | `after the pilot` → M14; `unity` |
| 7.1 | guide.the-mascot | The mascot | guide | M5 | planned | M4-M7 → M5 (7.1 and 7.1.1-7.1.6) |
| 7.1.1 | guide.the-mascot.who-and-look | Who and look | guide | M5 | planned | "Seasonal looks", "Its portrait in the action bar · the Mascot peek" → M5 (later, L5) |
| 7.1.2 | guide.the-mascot.voice-and-guide | Voice and guide | guide | M5 | planned | — |
| 7.1.3 | guide.the-mascot.speech-on-screen-and-captions | Speech on screen and captions | guide | M5 | planned | `unity` |
| 7.1.4 | guide.the-mascot.manner-and-moments | Manner and moments | guide | M5 | planned | — |
| 7.1.5 | guide.the-mascot.gestures | Gestures | guide | M5 | planned | — |
| 7.1.6 | guide.the-mascot.asking-the-visitor | Asking the visitor | guide | M5 | planned | — |
| 7.2 | guide.the-tour | The tour | guide | M5 | planned | M4-M7 → M5; 2 rows added (§3.8); `s7tour` into `s7dock`'s `lab` list |
| 7.3 | guide.games-on-the-tour | Games on the tour | guide | M7 | planned | M4-M7 → M7; 4 game rows owner → play (§3.8) |
| 7.4 | guide.the-mascot-speaks-up | The mascot speaks up | guide | M5 | planned | M4-M7 → M5; "The coach mark" → M5 (later, L5); item Button → registry pick (§3.8) |
| 7.5 | guide.ask-the-mascot | Ask the mascot | guide | M5 · M15 | planned | M4-M7 → M5; row added "The Ask service" (M15) |
| 7.6 | guide.test | Test | lab | none | LAB | part `guide:json` flag LAB |
| 8.1 | words.languages | Languages | services | M2 | planned | "Ready for visitors: alt text and captions" → decided after the OK |
| 8.2 | words.terms | Terms | services | M2 | built | — |
| 8.3 | words.texts-check | Texts check | services | M2 | built | "Export · import" flag DEV; data key on "Filters" (`ui`) |

- **`unity` added** (9 nodes): 0.3 `PoiEditor/Editor/ProfileDiff`; 0.8 `PoiEditor/Editor/Assistant`; 3.3 `Wall/Editor/Places`; 4.7 `Card/Editor/SeeItAs`; 5.5 `Services/Editor/Packs`; 5.6 `Services/Editor/Credits`; 5.7 `Services/Editor/Authoring`; 7.0 `Guide/Editor/Media`; 7.1.3 `Guide/Editor/Captions` (drawers in their domain's `Editor/`).

## 3 · Rows added or moved

Format: name · id (new rows: `<node id>.<slug>`) · kind · status · block · data · part · notes.

### 3.1 · 1.2 split (the 14 rows of 1.2)

| From 1.2 row | To | Result |
|---|---|---|
| The style and the mode a new visitor starts on | 1.2.1 | split: "Style a visitor starts on" (row, `D.app.theme.style`) + "Mode a visitor starts on" (row, `D.app.theme.mode`) |
| The theme's tokens (DEV) | 1.2.2 | absorbed by "Colour roles" |
| The app's closed choices (`D.app.theme`) | 1.2.1 | one row per knob, each a design cell, data `D.app.theme.<knob>`: Accent · Roundness · Block cards · Density (+ Card gutter, read only) · Control edges · Focus ring · Shadows · Glass · Motion level |
| Depth and motion (`D.app.motion`) | 1.2.1 · 1.2.2 · 1.2.5 | its knob rows → 1.2.1; its 4 durations + easing → 1.2.2 Motion; its 4 tint rows → 1.2.2 Tints · Gradient; "Under Reduce Motion" → 1.2.5 (`D.app.motion.reduced`) |
| The tour balloon's sizes (passive) | 7.2 `gt:world` | moved (Guide owns it) |
| Fonts | 1.2.3 | moved |
| UI icons | 1.2.3 | moved |
| Playful's doodles in UI icons | 1.2.3 | later, M2 → **M15** |
| Components (list) | 1.2.4 | moved; each component gains read-only sub-rows › Variants › Parts › States (demos) › Enter and exit (a 1.2.5 pick) |
| The action bar's look | 1.3.4 `ap:bar` | renamed "Action bar › Fill · Labels · Shape" (per-use props of the Navigation bar); decided after the OK; M2 |
| Components › Map | 1.2.4 | later, M4-M7 → **M9**; owner map |
| The card-only parts (ref) | 1.2.4 | kept, ref → 4.6 |
| Additions for the ThemeAsset (DEV) | 1.2.2 | retired: an Addition mark on each token row + a family filter "only additions"; part `ap:adds` retired |
| Free colours · the kit page background (LAB) | 1.2.6 | moved |

| New row | Node | Kind | Status | Block | Data | Notes |
|---|---|---|---|---|---|---|
| Styles | 1.2.1 | list (read only) | decided | M2.0 | `D.theme.knobs` (style) | Premium · Playful: each style's own knob options, fonts, frames; styles declared in the ThemeAsset |
| Colour roles | 1.2.2 | list | decided | M2.0 | `D.theme` | each token × cell; contrast badge; Free colours (LAB) and `--ts-on-scrim-3` absorbed |
| Tints · Gradient | 1.2.2 | list | decided | M2.0 | `D.theme` | absorbs the 4 tint rows |
| Type sizes · Space · Radius (read only per Roundness) · Lines and outlines · Shadows and elevation · Glass · Motion · Effects alphas · Sizes | 1.2.2 | list each | decided | M2.0 | `D.theme` | Space absorbs Card gutter; Shadows absorbs `--ts-shadow-ring`, `-text`; Sizes absorbs the balloon sizes' tokens |
| Layers | 1.2.2 | list | decided | none | `D.theme` | flag LAB |
| Text steps | 1.2.3 | passive | decided | M2.0 | — | S 0.9 · M 1 · L 1.2 · XL 1.36; 13 pt floor |
| Type roles | 1.2.3 | row | decided | M2.0 | `D.theme` | moved from Components (type) |
| Playful frames | 1.2.3 | passive | decided | M2.0 | — | 9 × flat/raised × light/dark = 34; slices DEV |
| Surfaces | 1.2.3 | row | decided | M2.0 | `D.theme` | glass · solid · photo · ink; elevation 1-3; aurora |
| Components › Navigation bar | 1.2.4 | row | decided | M2.0 | `D.card.ctl` | moved up from 4.6 (2 users: card, action bar) |
| Components › Pointer | 1.2.4 | row | later | M2.0 | `D.app.pointing` | from `world/pointing.js` (L1) |
| Components › Card | 1.2.4 | row | later | M2.0 | — | E Q4 (recommended): thumb, eyebrow, title, line, actions = an item list; On tap, Tile, the summary card use it (L1) |
| Enter and exit presets | 1.2.5 | list | later | M2.0 | `D.theme` (motion) | Rise · Pop · Fade · Exit fade: from, distance, duration, easing tokens; Calm + Reduced forms (L1) |
| The kit page | 1.2.6 | action | decided | none | — | flag LAB; a link |
| Formats · the tablet layout | 1.2.1 | row | later | **M15** | — | phone layout centred on the tablet until M15 (L15) |

### 3.2 · 1.3 split (1.3.1-1.3.6)

- **1.3.1 Actions [V]:** row added "The app's actions" · `app.screens.actions.the-app-s-actions` · view, list, read only · decided · M2.0 · data — (the `ActionRegistry`) · help "name, owner, icon, words, offered when, Used in (links)".
- **1.3.2 Start and first run:** moved: group Start (4 rows) and group Onboarding (7 rows, without "Help and about"). Added:
  - "Onboarding › Questions" · itemList · later · M2.0 · `D.app.onboarding` · registry `SectionRegistry`, scope app (L2);
  - "Onboarding › Quick icons" · itemList · later · M2.0 · `D.app.onboarding` · registry `ActionRegistry`, scope app (L2); "Quick icons · Layout" keeps the layout only.
  - `lab` list of `ap:onb` gains `n:onb`.
- **1.3.3 Settings and You:** moved: group Settings and You (10 rows) + "Help and about" (`set:help`). Changed:
  - "Downloads · Sound of the place" (later, M2) → 2 rows: "Downloads" (part `set:downloads`, `D.app.settings.downloads`) + "Sound of the place" (part `set:ambience`, `D.app.settings.ambience`); decided after the OK; M2;
  - "Maps app": data `P.maps` → `P.prefs.maps`; owner map; block M9;
  - "You": block M2 (the node's Settings rows are M2.0).
  - Added "Settings › Areas" · itemList · later · M2.0 · `D.app.settings` · registry `SectionRegistry`, scope app; the named slots kept (L2).
  - `lab` list of `ap:set` gains `n:setyou`.
- **1.3.4 Main AR screen:** moved: group Main AR screen (8 rows). Changed:
  - "Action bar" → "Action bar › Buttons" · itemList · decided · M2 · `D.app.main.buttons.items` · registry `ActionRegistry`, scope app, max 5 (replaces the 5 "Button n" selects; L2);
  - "Action bar › Fill · Labels · Shape" (from 1.2, part `ap:bar`);
  - "The Mini player's place": later → decided (the guide Mini's slot; after L2's print); M2;
  - "Pointing": block M3, owner wall;
  - "Where am I · the wall strip", "Hint when the wall is out of view": block M3, owner wall;
  - "The wall's welcome": block M10, owner routes.
- **1.3.5 On tap** (owner wall, M3): moved: group On tap (6 rows). Changed:
  - data `D.app.tap` → `D.app.onTap` (group and rows); "The app's default layout" → `D.app.onTap.placement`;
  - "The base button order · the Auto rule" → 3 itemList rows: "Buttons" (`D.app.onTap.buttons`), "Media" (`D.app.onTap.media`), "From the search" (`D.app.onTap.found`) · decided · M3 · registry `ActionRegistry`, scope place, max 5;
  - "Button labels · when the phone moves · Ask field" keeps `D.app.onTap`; row added "Line at most" · row · decided · M3 · `D.app.onTap.line`.
- **1.3.6 Explore and Today's city:** moved: group Explore menu (6 rows) + group Today's city (6 rows, owner map, M9). Changed:
  - "Where it sits" → "Explore › Sections" · itemList · later · M2 · `D.app.explore` · registry `SectionRegistry`, scope app (L2);
  - "Stories", "The shelf now", "Moments": block M6 (owner stories); "Moments" gains data `D.app.explore.stories` (the Lab's key; confirm in L2);
  - "Games · the order by audience": later → decided after the OK; M2; becomes a cell of "Explore › Sections" (Audience), never `gamesFirst:"fun"`.

### 3.3 · 1.4, 1.5, 1.7 (Services)

- **1.4:** "UI sounds", "Cues", "The audio mix": data `D.app.cues` → `D.app.sound` (`.sounds`, `.underVoice`); later → decided after the OK; M2. "Haptics", "Haptics' strength": data `D.card.fb.*` → `D.app.haptics` (after L2 moves the record out of `D.card`).
- **1.5:** parts added `pol:net`, `pol:packs`.
  - Row added **"Without a network"** · `app.policy.without-a-network` · itemList · decided · M2 · `D.app.offline` · part `pol:net` · owner services · registry `OfflineFormRegistry` (each feature's offline form: Ask, tour, links…; words in Aa); help "What each feature does with no network or a slow one; the notice and the wait before it shows (`D.app.offline.notice`, `.slowWait`)".
  - "The pack tier budgets and the Wi-Fi rule" → part `pol:packs`, data `D.app.packs`; later → decided after the OK; M2.
  - "The second reviewer", "Social switches and moderation": `after the pilot` → M14 (later, L14).
  - "Device tier, battery saver, the budget rules": M2, Unity-only (kept).
- **1.7:** "Automatic metrics", "The event's fields", "The consent's words": block M2, owner services. The other 6 rows: block M13. "Compared (the experiments)": help "picks any declared scope field" (L13).
- **1.1:** row added "Audience traits" · in "The audiences" list, per item · later · M2 · `D.app.audiences` · help "declared traits (playful, opt-in…) that behaviour reads instead of the audience's name" (L2).

### 3.4 · 1.9 After the visit (22 rows off 1.3)

| Node | Moved from 1.3 | Changed / added |
|---|---|---|
| 1.9.1 What next? | group What next? (7 rows) | added "Sections" · itemList · decided · M11 · `D.guide.teSec` + `teOrder` · registry `SectionRegistry`, scope guide (each section's options inside its item); "Small actions" → itemList · later · M11 · `D.guide.teSec.act` · registry `ActionRegistry`, scope guide (L11); "Go see it": block M9, owner map |
| 1.9.2 Capture and share | group Capture and share (10 rows) | added "Buttons" · itemList · later · M11 · `D.app.capture` · registry `ActionRegistry`, scope keepsake (share, selfie, postcard, card) (L11); added "Clip › Buttons" · itemList · later · M11 · `D.app.capture.clip` · scope keepsake (share, again); "The postmark": later, M4-M7 → M11, owner time |
| 1.9.3 Album | group Album (5 rows) | "Album": help "shown by Audience (Fun), its own switch; never by Style" (L11) |

### 3.5 · Places

- **3.1.1:** "Quieter overrides" → renamed "Quiet hours (quieter than 1.5)", later → decided (build as written), M3. "Name and config" → decided (build as written). "Rights and permissions", "Sources", "Start from a kit": `after the pilot` → M14 (later).
- **3.1.4:** rows added (all later, M4, L4):
  - "The day › Date offers" · row · `date_offers` (kit `_6.6`; Lab key set in L4) · replaces `TIME_OFFERS`;
  - "Quick acts" · itemList · registry: the wall's acts (scope place) · replaces `ACT_RULES.quick_acts`;
  - "Sun" · ref → 3.1.7 "The site" (`D.wall.geo.site`) · replaces `SUN_RULES`.
- **3.1.7 Georeference:** moved from 3.1.2: "The site · Facing · Facing verified", "The control points", "The fit", "Proposals", "The sections · The old plans", "You are here · The way to the places", "All of Lisbon around you". Row added "The tile size" · row · later · M9 · `D.wall.geo` · replaces `GEO_RULES.tile_cm` (L9).
- **3.1.2 Tracking** keeps `wall:scale`: "The wall's scale", "The Immersal map, reference photo, QR code, fine-lock photos", "The measured alignment error and field-test results" (M3).

### 3.6 · Card

- **4.6:** rows added: "Top bar buttons" · itemList · later · M12 · `D.card.ctl` · registry `ActionRegistry`, scope card (close, settings…); "Sticky action" · row (registry pick) · later · M12 · `D.card.ctl` (L12). "Navigation bar · Section pager · Open Row · Expand Row": the bar's look → ref to 1.2.4; the pager and rows stay.

### 3.7 · Experiences

- **6.2 Games:** the 7 rows "Find it on the wall", "Put the tiles back", "Azu's lost tiles", "Quiz rally", "Timeline sort", "Guess the year", "Which came first?" → one row "Games" · `exp.games.games` · itemList · decided · M7 · `D.wall.games` · part `exp:games` (new) · registry `GameKindRegistry`, scope place · each item: kind, its rules, page + icon; today's 7 = the default list. "Medals": block M11, owner album. "Expert's quest", "Written hunts", "Each game's page and icon": `M9+` → M7 (later, L7). "Its Media" → M14.
- **6.0:** passive rows added: "Route flexibility" (`ROUTE_FLEX`; M10; owner routes), "The shelf" (`SHELF_RULES` teasers as Audience × Depth cells; M6; owner stories), "Each game kind's rules" (`PUZZLE_FORMS`, `RALLY_RULES`, `SORT_RULES`, `HUNT_RULES`, `YEAR_RULES`, `PAIR_RULES`, `WQ_RULES`; M7; owner play).

### 3.8 · Guide

- **7.2:** rows added: "The ✦ menu" · `guide.the-tour.the-star-menu` · itemList · later · M5 · `D.guide` (key set in L5) · part `gt:ways` · registry `ActionRegistry`, scope guide · grouped Play ›, Through time ›, Watch ›; today's order the default; pins and conditions live in each action's `pin` + `offers` (L5). "The tour balloon's sizes" (passive, from 1.2) in `gt:world`.
- **7.3:** "The quiz", "Guess the year on the tour", "Don't say it! · Find it on the wall · the breather", "Asking during a game" → owner play.
- **7.4:** in "The groups and their items": each item's Button → a registry pick (`ActionRegistry`, scope guide; show and hunt become actions); replaces `GD_BUTTONS` (L5).
- **7.5:** row added "The Ask service" · row · Unity-only · M15 · — · help "the proxy that holds the model key; the dev-build key field until then".

### 3.9 · Editor tools

- **0.6:** row added "Only the visible rows draw" · `tools.editor-navigation.only-the-visible-rows-draw` · passive · decided · M2 · — · part `tools:nav` · help "the Places outline draws only the rows on screen: ≤ 16 ms per repaint at 300 places with one POI open".
- **0.9 Readiness and publishing** (part `tools:ready`):
  - "The readiness report" · view · decided · M3 · — · per section: places with card, guide script, alt text, credits; content counts; warns only;
  - "Before publishing" · view · later · M14 · — · missing credits, rights and licences listed; warns, never blocks build, tests or play.
- **0.1:** "Save" help → "Save writes each changed document; the build bakes the runtime copy."

## 4 · Data keys

**Wrong (6 keys, 17 rows):**

| Key today | Correct | Rows |
|---|---|---|
| `D.app.tap` | `D.app.onTap` (+ `.buttons`, `.media`, `.found`, `.placement`, `.line`) | 1.3 On tap group + 3 rows |
| `D.app.cues` | `D.app.sound` (`.sounds`, `.underVoice`) | 1.4 UI sounds, Cues, The audio mix |
| `D.wall.mediaHere` | `D.wall.onWall` | 3.1.5 Its Media here, A scene, The scene's acts, The map uses; 3.3.5 Each use, Its cue Time and date, Points at the content |
| `D.wall.markerTime` | `D.wall.timeMarkers` | 2.4 Through time |
| `P.myList` | `P.favourites` | 6.1 Your own route |
| `P.maps` | `P.prefs.maps` | 1.3 Maps app |

**Missing on decided rows (C §3.3; set in L2):**

| Row | Key |
|---|---|
| 5.7 Each kind · Caps and spend · The style guide · Prompt templates · Jobs | `D.authoring.kinds` · `.caps` · `.style` · `.templates` · `.jobs` |
| 5.7 Providers | passive (the code list `MEDIA_PROVIDERS`) |
| 5.5 The packs | `D.app.packs` |
| 1.3 Moments (Explore) | `D.app.explore.stories` (confirm) |
| 1.3 The settings panel | the card's settings record (L2 names it) |
| 3.3.5 Plays · Make media for this use | `D.wall.onWall` |
| 4.4 Look assets | `D.effects.looks` (confirm) |
| 6.1 The interest routes | `D.wall.routes` (interest kind; confirm) |
| 8.3 Filters | `ui` (view state) |

## 5 · The 6 missing M2 parts

| Part | Node | On row | Status |
|---|---|---|---|
| `set:downloads` | 1.3.3 | "Downloads" | decided after the OK |
| `set:ambience` | 1.3.3 | "Sound of the place" | decided after the OK |
| `pol:net` | 1.5 | "Without a network" (new) | decided |
| `pol:packs` | 1.5 | "The pack tier budgets and the Wi-Fi rule" | decided after the OK |
| `ml:offer` | 5.5 | "What is offered before the visit" | decided after the OK |
| `s1snd` | 4.1 | "Sound" | decided after the OK |

- Also: `lab` lists gain `n:onb` (`ap:onb`), `n:setyou` (`ap:set`), `s7tour` (`s7dock`).
- "Decided after the OK" = the 10 M2 rows of `__Architect_Todo` (1.2 action bar's look, 1.3 Downloads + Sound of the place, 1.3 Games order, 1.4 ×3, 1.5 packs + Wi-Fi, 4.1 Sound, 5.5 offered before the visit, 8.1 alt text and captions), flipped once the developer approves the M2 page.

## 6 · Block remap summary (every old value)

| Old block | New |
|---|---|
| M1 | M1 (0.1 wall picker → M2; 0.6 Open to level · Find → M2) |
| M2 | M2.0 (1.2, 1.3.1-1.3.3) · M2 (the rest) · M3 (5.2 ×2) · M6 (5.2 video) · M15 (doodles) |
| M3 | M3 |
| M4-M7 | M3 (3.3.4, 3.3.6 content) · M4 (3.1.4) · M5 (7.1-7.2, 7.4-7.5, 3.3.7, `n:guideon`) · M6 (6.3, 6.4, `pl:stories`, 1.8 moment shared → M8) · M7 (7.3) · M9 (1.2 Map, 1.3.6 city) · M10 (2.6, 6.0, 6.1) · M11 (postmark) · M12 (4.x, Learn more) |
| M9+ | M7 (3.1.6, 6.2) · M8 (1.8) · M12 (Knowledge Check's picks) |
| after the pilot | M14 (0.3, 0.8, 1.6, 5.4, 5.6, 5.7, 7.0, 3.1.1 ×3, 3.2 / 6.1 / 6.2 Its Media, 6.1 cross walls, 3.3.4 Add · Move up, 5.1 ×2, 1.5 ×2) · M12 (Sources block, page templates) |

## 7 · Counts after (approximate; `render_index.py` sets them)
- Nodes: 74 → 92 (+18: 0.9, 1.2.1-1.2.6, 1.3.1-1.3.6, 1.9, 1.9.1-1.9.3, 3.1.7).
- Rows: 515 → about 560 (≈ +55 added, −14 merged or retired: 6.2's 7 → 1, the tokens' and additions' rows, 1.3 group rows that became nodes).
- Every node, part and row carries a block in M1-M15, LAB or none; no `M4-M7`, `M9+` or `after the pilot` left.
