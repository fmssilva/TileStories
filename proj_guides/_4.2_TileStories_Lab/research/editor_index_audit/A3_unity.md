# A3 · Unity audit of the Editor index v1

Auditor 3 of 5. Domain: Unity, `TileStories/Assets/Framework/Editor/` (the POI Editor in full, plus Theme, Wizard, Validation, Dev, DevTools, Import, Baker, Fonts and the root build checks), with the inspectors of the ScriptableObjects an author edits.
Index audited: `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` v1 (§0-§9), with call 19 (`_4.2_Lab_Merge_Plan.md:248-262`).
Read only, 2026-11-17. The Unity MCP was not connected, so everything comes from the files on disk.

**Paths.** `U:` = `TileStories/Assets/Framework/Editor/POIEditor/`. `E:` = `TileStories/Assets/Framework/Editor/`. `R:` = `TileStories/Assets/Framework/Runtime/`. `WCD` = `R:Core/WallConfigData.cs`. `CCD` = `R:Core/CardConfigData.cs`.

**Method.**
1. Each item went through the decision tree of §3 exactly as written: first yes wins, and step 10 uses the owner table.
2. The node the tree gives is compared with where the index puts the item: the §4 tables ("Owns" / "Never owns") and the §5.3 Unity inventory.

**Statuses:**
- **OK:** the tree and the tables agree.
- **MISSING:** no node fits.
- **AMBIGUOUS:** the tree allows two or more nodes.
- **MISPLACED:** the index puts the item where the ownership rule says it does not belong.
- **CONFLICT:** the tables or inventory disagree with the tree, or with each other.
- **DEV-ONLY:** a developer tool, not an author row.

**Empty folders.** `E:Wizard/`, `E:Validation/`, `E:Dev/` and `E:Baker/` hold no files. There is nothing to audit there.

---

## A · Coverage table

### A.1 · The window, outside the tabs (W)

| # | Item | Stored in | Tree → node | Index places it | Status |
|---|---|---|---|---|---|
| W1 | Three tab buttons: Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:18-23, 363-391`) | — | — | §5.6: eight tabs; Specific Marker → Places | OK |
| W2a | Scene Configuration › **Config path**: which wall's `config.json` is open (`U:POIEditorToolWindow.cs:555-560`; `U:AssetPaths/…AssetPaths.cs:33-42`) | EditorPrefs / window state | Step 3 needs an "owning tab", and this has none. Steps 4-10: no node opens a wall. | "Outside the tabs" lists only the profile bar, Undo / Redo and the phone's preview bar (§0:81) | MISSING |
| W2b | Scene Configuration › Streaming path, Marker prefab, Wall mesh (reference) (`U:POIEditorToolWindow.cs:561-570`) | window state | step 3 | — | DEV-ONLY |
| W3 | Load & Populate Rig; Clear Rig (`U:POIEditorToolWindow.cs:579-595`; `U:RigLifecycle/…RigLifecycle.cs:100-179`) | scene | step 3 | — | DEV-ONLY |
| W4 | Save All to JSON; Copy to StreamingAssets (`U:POIEditorToolWindow.cs:600-614`; `U:ConfigData/…ConfigFileIO.cs`) | file | no node | "Outside the tabs" has no Save | MISSING |
| W5 | Undo / Redo (`U:POIEditorToolWindow.cs:616-626`; `U:ConfigData/…ConfigHistory.cs`) | history | — | §0:81 "Undo / Redo" | OK |
| W6 | The Play / Build gate when stand-in markers remain (`U:POIEditorToolWindow.cs:148-235`; `E:POIEditorRigSafetyCheck.cs:16`; `E:POIEditorRigBuildCheck.cs`) | — | step 3 | — | DEV-ONLY |
| W7 | The dev-feature build check dialog (`E:DevFeatureBuildCheck.cs:13-45`; `E:DevFeatureBuildGuard.cs:17`) | — | step 3 | — | DEV-ONLY |
| W8 | Config validation alerts on load and save: hierarchy keys, taxonomy references, size range, density, LOD bands (`U:ConfigData/…ConfigValidation.cs:15-224`) | — | Not dev-only: the author fixes their data. The tree has no step for "a warning about data". Step 10 gives each owner's node; 2.7 "Test & validate" also fits. | 2.7 owns "the domain tests" | AMBIGUOUS |
| W9 | Menu "TileStories/Reset Hidden Messages" (`U:Shared/Popups/EditorNotice.cs:74`) | EditorPrefs | step 3 | — | DEV-ONLY |
| W10 | Moving and rotating a marker in the Scene view; the Verified lock reverts a move (`U:POIEditorToolWindow.cs:88-137`; `U:SpecificMarker/…MarkerSceneEdit.cs:16-167`) | `poi.position`, `editor_rotation_*` | step 9 → Places → 3.3.2 | 3.3.2 Unity column: `MarkerSceneEdit.cs` | OK |

### A.2 · Global Scene tab (G)

Foldout order (`U:GlobalScene/…GlobalScene.cs:10-53`): Labels, Text & Fonts · Marker · Orientation · Badge · Outline · Effects · Hierarchy Levels · LOD · Zoom · Displacement · Select, Filter & Search.
Every section ends with a "Test" sub-foldout (`U:Shared/…DomainTest.cs:28-44`). It holds an optional preview switch, then three guides: How to Scene Test, How to Playmode Test, How to Device Test.

| # | Item | Stored in | Tree → node | Index places it | Status |
|---|---|---|---|---|---|
| G1 | Labels › Marker Label: Gap (x symbol), Font size (x symbol) (`U:GlobalScene/…LabelsAndFonts.cs:27-33`) | `WCD:55-56` | step 10 → every marker → 2.3 | 2.3 | OK |
| G2 | Labels › Font picker and **Add font**: registers a dropped TMP font into the wall's font library (`…LabelsAndFonts.cs:44-64`) | `label_font_key` `WCD:60`; the wall FontLibrary asset | The pick: step 10 → 2.3. The font itself is a file: step 8 → "its home", which would be Places › the wall › Media. The same FontKeyLibrary also feeds App › Design system › Type (T9). | 2.3 | AMBIGUOUS |
| G3 | Labels › the wall's font list: Select Font List, Stop Using Wall Fonts (`…LabelsAndFonts.cs:68-88`) | `label_font_library_resources_path` `WCD:66` | step 8 (a set of files) → the wall's Media, or step 10 → 2.3 | not named | AMBIGUOUS |
| G4 | Labels › Test: Add Labels demo grid, Base marker, 3 guides (`…LabelsAndFonts.cs:38, 93-104`) | `effect_defaults.preview` `WCD:261` (saved in the wall) | step 3 → "the owning tab's Preview & Test" | 2.7 (one node per tab) | DEV-ONLY |
| G5 | Marker: Background shape, Icon colour, Icon size (`U:GlobalScene/…MarkerDesign.cs:42-51`) | `WCD:16, 48-49` | step 6 → 2.4 | 2.4 | OK |
| G6 | Marker › **Category Symbols** table: label, symbol, colour, details, "+ Add category", a delete guard counting POIs (`…MarkerDesign.cs:57-94`; `U:Shared/…SymbolTable.cs:170-285`) | `category_styles` `WCD:93, 381-408` | **Step 6 fires first.** A category row is "a named way one kind looks (edit once, all change)": icon + colour for every POI of that category. So the tree gives 2.4. | Table: 2.1 Categories. §5.3 maps Unity's Global Scene foldouts to "2.2-2.6" and never names 2.1, although Unity's categories live in the Marker foldout. | CONFLICT |
| G7 | Search Keywords column of the Category, Badge and Outline tables (`…SymbolTable.cs:188, 260-285`) | `search_keywords` `WCD:408, 433, 462` | Step 4 ("a word") says only "its content field": that is a way to edit, not a node. Step 5 fails (the words are not terms). Step 10 → Global Scene, but is it the row's node (2.1 / 2.4) or 2.6 "keyword fields"? | 2.1 / 2.4 say nothing; 2.6 owns "keyword fields" | AMBIGUOUS |
| G8 | Category Names Per Language (`…MarkerDesign.cs:104-133`) | `label_by_language` `WCD:392` | step 4 → the category's field, every language → 2.1 | 2.1 "label (every language, in its row)" | OK |
| G9 | The wall's icon library: auto-created, sprites dropped into `Assets/Apps/<Wall>/MarkerAssets/` are auto-imported; outline ring PNGs live there too (`…SymbolTable.cs:10-34`; `U:MarkerSymbolTexturePostprocessor.cs:1-8`; `…MarkerDesign.cs:286-291`) | `marker_icon_library_resources_path` `WCD:87`; `*_IconLibrary.asset` | Step 8 (files) → Places › the wall › Media. The look that uses them points to 2.4. | §9 leaves this unchecked; 2.4 "Never owns" is silent | AMBIGUOUS |
| G10 | Marker › Test (3 guides) (`…MarkerDesign.cs:98`) | — | step 3 | 2.7 | DEV-ONLY |
| G11 | Orientation › Vertical Alignment: Marker, Label, Badge, Clusters, Up Reference, Custom Up X/Y/Z (`U:GlobalScene/…Orientation.cs:53-90`) | `orientation_settings` `WCD:784-790` | step 10 → 2.5 | 2.5 | OK |
| G12 | Orientation › Facing Options: Facing, Facing Basis (`…Orientation.cs:95-110`) | same | 2.5 | 2.5 | OK |
| G13 | Orientation › Update Cost: Update Mode, Update Interval, Camera Delta (`…Orientation.cs:113-122`) | same | 2.5 | 2.5 (note: it touches App › Policy's device tier) | OK |
| G14 | Orientation › Test: Scene-Mode Preview (`…Orientation.cs:48-50`) | `orientation_settings.edit_mode_preview_enabled` (saved) | step 3 | 2.7 | DEV-ONLY |
| G15 | Badge: Enable badge, back shape, corner, size (`…MarkerDesign.cs:139-154`) | `WCD:22, 36-41` | step 6 → 2.4 | 2.4 | OK |
| G16 | Badge Categories table: label, symbol, colour, details, + Add (`…MarkerDesign.cs:160-190`) | `badge_categories` `WCD:97, 412-433` | step 6 → 2.4 | 2.4 data column | OK (but see C: the visitor reads this label on a filter chip, and it is stored in one language only) |
| G17 | Badge › Test (`…MarkerDesign.cs:144, 192`) | — | step 3 | 2.7 | DEV-ONLY |
| G18 | Outline: Enable, Outline Colour mode (Uniform / Same hue / Per type), Outline colour, Ring size, Contour spin (`…MarkerDesign.cs:212-241`) | `WCD:28-44, 81` | step 6 → 2.4 | 2.4 | OK |
| G19 | Outline Types table: label, style sprite, colour, keywords, details, + Add (`…MarkerDesign.cs:250-416`) | `outline_levels` `WCD:437-462` | step 6 → 2.4 | 2.4 | OK |
| G20 | Outline › Test: Add outline demo grid, Base marker (`…MarkerDesign.cs:28-35, 218`) | `outline_preview` `WCD:70` (saved) | step 3 | 2.7 | DEV-ONLY |
| G21 | Effects: Enable effects, then one foldout per effect (Pulse, Ripple Rings, Ripple Discs, Halo Ring, Halo Disc, Beacon), each with its parameters and tint (`U:GlobalScene/…Effects.cs:31-136, 172-200`) | `effect_defaults` `WCD:248-366` | step 6 → 2.4 marker effects | 2.4 (DC28 covers the word) | OK |
| G22 | Effects › Test: Add effects demo grid (`U:GlobalScene/…EffectsTest.cs:20-34`) | `effect_defaults.preview` (saved) | step 3 | 2.7 | DEV-ONLY |
| G23 | Hierarchy Levels: Name, Priority, Details (`U:GlobalScene/…GlobalScene.cs:109-124, 216-227`) | `hierarchy_levels` `WCD:466-489` | step 10 → 2.2 | 2.2 | OK |
| G24 | Hierarchy Levels › the look values each level holds: Marker Size (cm), Show Marker Label?, Ripple / Halo / Pulse picks, Spin Ring, Reveal Delay / Duration (`…GlobalScene.cs:129-188, 233-305`) | `WCD:493-528` | Step 6: a level is "a named way markers look" (size, label, effects, reveal) → 2.4 | Table 2.2 says a level owns "its layers … and its look picks"; the looks themselves → 2.4. Unity's level stores **values**, not picks. | CONFLICT |
| G25 | Hierarchy Levels › "Aa" Marker Label Style popup: this level's own gap, font size and font (`…GlobalScene.cs:259-265`; `U:Shared/Popups/LevelLabelStylePopup.cs`; `…LabelsAndFonts.cs:126-189`) | `override_label_style`, `label_*` `WCD:505-508` | step 10 → Global Scene: 2.2 (the level's row) or 2.3 (label typography)? | not named. **"Aa" here means typography, but the index's "Aa" means words.** | AMBIGUOUS |
| G26 | Hierarchy Levels › Facing Override (`…GlobalScene.cs:191-196, 310-313`) | `facing_mode_override` `WCD:533` | 2.2 (the level) vs 2.5 (facing) | not named | AMBIGUOUS |
| G27 | Hierarchy Levels › Search Keywords (`…GlobalScene.cs:200-202, 320`) | `WCD:489` | the same split as G7: 2.2 vs 2.6 | not named | AMBIGUOUS |
| G28 | Hierarchy Levels › + Add level, delete guard (`…GlobalScene.cs:325-372`) | — | 2.2 | 2.2 | OK |
| G29 | Hierarchy › Test: Add Hierarchy demo grid (`…GlobalScene.cs:375-397`) | `effect_defaults.preview` (saved) | step 3 | 2.7 | DEV-ONLY |
| G30 | LOD: Enable; Distance Bands table (Up to m, Max markers, details), + Add band, Suggest Values, Band Hysteresis (`U:GlobalScene/…LodZoom.cs:45, 125-200`) | `lod_settings` `WCD:656-725` | 2.5 | 2.5 | OK |
| G31 | LOD › Crowding: Response, Crowding Radius, Shrink Starts At, Crowded At, Shrink Floor, Safety Net, Safety Multiplier (`…LodZoom.cs:220-247`) | same | 2.5 | 2.5 | OK |
| G32 | LOD › Clusters: Cluster Icon, Cluster Size, Band Source, Cluster Band Hysteresis, Dissolve Grace (`…LodZoom.cs:250-262`) | same | 2.5 | 2.5 | OK |
| G33 | LOD › Transitions & Performance: Fade, Evaluation Interval, Frustum Culling, Culling Margin (`…LodZoom.cs:264-275`) | same | 2.5 | 2.5 | OK |
| G34 | LOD › Test: demo field (on, labels, markers per level, Dense Clump, Clump Radius, field box, Reshuffle), Live LOD Readout (`…LodZoom.cs:57-123, 278-320`) | `demo_field` `WCD:74, 170-185` (saved) | step 3 | 2.7 | DEV-ONLY |
| G35 | Zoom: Enable Zoom; Zoom Range Min / Max; Double-Tap Step / Levels / Window, Transition, Tap Tolerance (`…LodZoom.cs:360-379`) | `zoom_settings` `WCD:695-708` | Step 10: the users are the AR camera view, not the markers. "The screens … around the wall" → App › Screens › Main AR screen, or "every marker" → 2.5. | 2.5 "how markers … zoom" | AMBIGUOUS |
| G36 | Zoom › **Show On-Screen Buttons**: zoom in, zoom out, back to 1x (`…LodZoom.cs:380`; help `…LodZoomHelp.cs:172-174`) | `zoom_settings.show_ui_buttons` | These are UI parts on the main screen: step 10 → App › Screens (1.3), and their look → 1.2 | 2.5 | MISPLACED |
| G37 | Zoom › Test (`…LodZoom.cs:384`) | — | step 3 | 2.7 | DEV-ONLY |
| G38 | Displacement: Enable; Overlap Distance; What Moves, Algorithm, Who Gives Way, Max Move (`U:GlobalScene/…Displacement.cs:29-69`) | `displacement_settings` `WCD:731-751` | 2.5 | 2.5 | OK |
| G39 | Displacement › Leader Lines: enable, Style, Min Length, Width, Opacity (`…Displacement.cs:72-90`) | same | 2.5 | 2.5 | OK |
| G40 | Displacement › Test: demo (markers per group, spread, distance, labels, reference copies, run LOD), Live Displacement Readout (`…Displacement.cs:39, 92-127`) | `displacement_demo` `WCD:78, 193-208` (saved) | step 3 | 2.7 | DEV-ONLY |
| G41 | Select, Filter & Search: Enable Select & Search (`U:GlobalScene/…SearchFilter.cs:41`) | `select_filter_search` `WCD:133` | 2.6 | 2.6 | OK |
| G42 | Selection: Highlight Selection, Dim Others To, Zoom on Select (Zoom Trigger, Crowd Radius, Min Neighbours, Zoom Factor) (`…SearchFilter.cs:60-82`) | same | 2.6 | 2.6 "selection" | OK |
| G43 | Search: Search Mode, Match Words, Partial Words, Typo Tolerance (`…SearchFilter.cs:84-94`) | same | 2.6 (search behaviour) | 2.6 | OK |
| G44 | Search › No-Results Message, No-Results (Filters) (`…SearchFilter.cs:95-96`) | single strings, `R:Core/SelectFilterSearchSettings.cs:77-79` | Step 4 → "its UI element's Aa", but which element and which tab? Both 2.6 (the Search box's Aa) and 1.3 Main AR screen (its search) list search. | 2.6 owns "the Search box … with their Aa"; 1.3 owns "search" | AMBIGUOUS |
| G45 | Filters: Category / Badge / Status / Level Filter, Filtered-Out Markers, Dim Filtered To, Relax Suggestion (`…SearchFilter.cs:100-113`) | same | 2.6 or 1.3 | **2.6 "filters" and 1.3 "category filter"** | AMBIGUOUS |
| G46 | Results & Views: Default View (List / Map / Highlight), Remember Last View, Recent Searches, Suggestions, Suggestion Source (`…SearchFilter.cs:116-130`) | same | 2.6 "results" or 1.3 Main AR screen | both | AMBIGUOUS |
| G47 | **Minimap**: Enable, Visibility, Dot Style, Dot Size, Tap Target, Projection, Bounds (`…SearchFilter.cs:132-155`) | `select_filter_search.minimap` | step 10 → the screens around the wall → App? Or "every marker" → Global Scene? | no node names a minimap (2.6, 1.3 "where am I"?) | MISSING |
| G48 | Voice: Enable Voice Search, Voice Indicator (`…SearchFilter.cs:157-166`) | `select_filter_search.voice` | 2.6 (the Search box component) or 1.3 | not named | AMBIGUOUS |
| G49 | Keywords & Synonyms › Keyword Fields table: Label, Required, Filter, + Add (`…SearchFilter.cs:168-178, 223-273`) | `search_fields` `WCD:141` | 2.6 | 2.6 "keyword fields" | OK (C: a field that is a filter shows its label to the visitor, in one language only) |
| G50 | Keywords & Synonyms › **Synonym Groups**: Word, Same meaning, + Add (`…SearchFilter.cs:180-185, 284-317`) | `synonym_groups` `WCD:142` | Step 5 asks "a term shared by search, cards **and** the guide?". A synonym serves search only, so the step fails → step 10 → 2.6. | 2.6 "Never owns: synonyms (→ 8.2)"; §5.6 merges them into Terms | CONFLICT |
| G51 | Search › Test: search demo (markers per category, Test Cases, labels, distance, spacing, run LOD), Try a query + Search, Demo Query, Live Search Readout (`…SearchFilter.cs:323-401`) | `search_demo` `WCD:151, 218-233` (saved) | step 3 | 2.7 | DEV-ONLY |

### A.3 · Specific Marker tab → Places (S)

POI list: `U:SpecificMarker/…SpecificMarker.cs:10-278`. Each POI has these foldouts (`:243-273`): Position · Marker Style · Badge Style (only with badge on) · Outline (only with outline on) · Summary & Keywords · Card Content.

| # | Item | Stored in | Tree → node | Index places it | Status |
|---|---|---|---|---|---|
| S1 | "+ Add first POI"; the POI name, renamed with the pencil (`…SpecificMarker.cs:14-18, 88-160, 187-193`) | `poi.name` `WCD:540` | step 4 → its content field → 3.3.1 | 3.3.1 (DC34: one language today) | OK |
| S2 | Header › Focus in Scene (crosshair) (`…SpecificMarker.cs:180-185`) | — | step 3 | — (the Lab's "Focus on what I edit" is 4.0) | DEV-ONLY |
| S3 | Header › reorder ↑ ↓ (the POI list order, which feeds the "N." numbering) (`…SpecificMarker.cs:195-209`) | order of `pois[]` | No node owns "the order of places". Unknown (guess) whether the visitor sees this order. | not named | MISSING |
| S4 | Header › "Add a new POI below this one, copied from it"; Delete POI with a confirm (`…SpecificMarker.cs:211-230, 309-339`) | `pois[]` | Places tree | 3.3 | OK |
| S5 | Position › Verified toggle + help on the foldout header (`U:SpecificMarker/…PositionTabs.cs:123`; `U:POIEditorToolWindow.cs:35, 61-84`) | `position_verified` `WCD:559` | step 9 → 3.3.2 | 3.3.2 (Verified is not named) | OK |
| S6 | Position › Facing X / Y / Z sliders (`…PositionTabs.cs:59-61`) | `editor_rotation_*` `WCD:550-556` | step 9 → 3.3.2 | 3.3.2 "position" (rotation not named) | OK |
| S7 | Position › coordinates, read only (`…PositionTabs.cs:72-80`) | `position` `WCD:558` | 3.3.2 | 3.3.2 | OK |
| S8 | Marker Style › **Category** pick (`…SpecificMarker.cs:347-349`) | `poi.category` `WCD:541` | step 10 → POI → Places, but which foldout? | **3.3.1 Owns "category"; §5.3 maps "Marker Style → 3.3.3"** | CONFLICT |
| S9 | Marker Style › **Hierarchy Level** pick (`…SpecificMarker.cs:351-360`) | `hierarchy_level_key` `WCD:600` | the same | **3.3.1 Owns "level"; §5.3 → 3.3.3; 3.3.3 says the On-tap default is "its level's"** | CONFLICT |
| S10 | Marker Style › read-only note of the effects and reveal the level gives (`…SpecificMarker.cs:364-366`) | computed | a reference to 2.2 | — | OK |
| S11 | Marker Style › Use Custom Symbol + the sprite (`…SpecificMarker.cs:368-390`) | `has_custom_symbol`, `custom_symbol_key` `WCD:605-608`. The sprite is written into the **wall** icon library under the key `<poi>_symbol` (`:388`). | The switch is a declared property → 3.3.3. The sprite is a file: step 8 → 3.3.4 Media. The code makes its home the wall's library. | 3.3.3 "declared properties such as a custom symbol icon" | AMBIGUOUS |
| S12 | Badge Style › Badge category (`…SpecificMarker.cs:393-399`) | `badge_category` `WCD:591` | 3.3.3 | 3.3.3 | OK |
| S13 | Outline › Has status, Status level, Status %, Status unknown (sets the unknown badge too) (`…SpecificMarker.cs:404-494`) | `has_status`, `status_*` `WCD:579-595` | A fact about the place (its damage) → 3.3.1, or a marker pick → 3.3.3? | **3.3.1 Owns "status"; 3.3.3 data has `status_level_key`** | AMBIGUOUS |
| S14 | Summary & Keywords › Summary (`…SpecificMarker.cs:609-624`) | `summary` `WCD:560` | step 4 → 3.3.1 | 3.3.1 | OK |
| S15 | Summary & Keywords › one list per Keyword Field (Required marked) + Others (`…SpecificMarker.cs:538-593`) | `search_keyword_fields`, `search_keywords` `WCD:566-572` | 3.3.1 | 3.3.1 "keywords" | OK |
| S16 | Summary & Keywords › "Found by (read-only)" (`…SpecificMarker.cs:595-605`) | computed | a view | — | OK |
| S17 | Card Content › "card is off" note; Blocks title (`U:SpecificMarker/…CardContent.cs:36-43`) | — | 3.3.7 | 3.3.7 | OK |
| S18 | Card Starter row: replace the blocks, with a confirm (`U:SpecificMarker/…CardStarter.cs:24-70`; starters in code `CardStarters.cs:3-5`) | `poi.card` | apply: 3.3.7; definitions: 4.5 (code) | 3.3.7 / 4.5 | OK |
| S19 | Blocks table: ^ / v, Kind (opens the block), Variant (incl. "(Block Library default)"), Display (Inline / Expandable / Takeover), delete, one-line summary (`…CardContent.cs:53-123`) | `BlockInstanceData` `CCD:402-413` | 3.3.7 (declared properties, D17) | 3.3.7 | OK |
| S20 | Block warnings: not-shown reasons, missing glossary terms, sticky extra buttons, compare-with-itself, header without picture, hero title over 3 lines, show-after-reading mid-card, poll, dialogue, question rows, repeated actions (`…CardContent.cs:126-143, 268-348`) | computed | 3.3.7 | 3.3.7 "the card's warnings" | OK |
| S21 | "+ Add block" with the kind picker by family (`…CardContent.cs:201-214`) | `poi.card.blocks` | 3.3.7 | 3.3.7 | OK |
| S22 | "+ From a template…" (`…CardContent.cs:216-218`) | — | 3.3.7 (apply) / 4.5 | 3.3.7 / 4.5 | OK |
| S23 | Open block › Emphasis (`U:DetailCard/…BlockFieldDrawer.cs:43`) | `emphasis` `CCD:413` | 3.3.7 declared | 3.3.7 | OK |
| S24 | Open block › text fields in every language; Items repeater rows (`…BlockFieldDrawer.cs:97, 155-170`) | `BlockFieldValue.text`, `items` `CCD:419-451` | step 4 → the content field → 3.3.7 | 3.3.7 | OK |
| S25 | Open block › Choice, Toggle, Number, Url, Time, Colour fields (`…BlockFieldDrawer.cs:60-94`; `.Values.cs`) | `CCD:423-425` | 3.3.7 | 3.3.7 | OK |
| S26 | Open block › POI reference, Block reference (`…BlockFieldDrawer.cs:67-70`; `.References.cs`) | `value` | 3.3.7 | 3.3.7 | OK |
| S27 | Open block › Asset field (a file under the Media Folder) and per-language assets (`…BlockFieldDrawer.cs:79-85`; `…BlockFieldDrawer.Assets.cs:18-76`) | `asset`, `asset_by_language` `CCD:426-429` | Step 8: the file's home is 3.3.4; the block holds a Media here cell (D13). | 3.3.7 "Media here cells", 3.3.4 | OK (C: the data change is not in §5.6) |
| S28 | Asset field › "Pick default…" / "Clear default" (framework or wall stock) (`….Assets.cs:37-45`; `U:Shared/Popups/CardMediaDefaultPickerPopup.cs`) | stock key | a reference to 5.3 / 3.1 | 5.3 / 3.1 | OK |
| S29 | Composed block › Template: name, Re-apply, Save as template (`U:SpecificMarker/…ComposedBlock.cs:80-120`) | `block_templates` `CCD:57, 128-135` | Re-apply: 3.3.7; save: 4.5 (E2) | 3.3.7 / 4.5 | OK |
| S30 | Composed block › Page rows table: element, "Valid." mark, duplicate, delete, drag, "+ Add element" palette (`…ComposedBlock.cs:136-309`) | element rows in the block | 3.3.7 | 3.3.7 (the Validated review mark is not named) | OK |
| S31 | Element row › content texts in every language (`U:SpecificMarker/…ElementRowEditor.cs:32`) | the block | step 4 → 3.3.7 | 3.3.7 | OK |
| S32 | Element row › media items: File, **Caption** (every language), **Credit**, poster (`…ElementRowEditor.cs:148-207`) | in the block row | Step 8 fires first: "a file **plus its own content**" → 3.3.4 Media (D9 names captions as the component's content; credit and licence are in the file record, §8.15). | 3.3.7 "each block's content … and its Media here cells" | CONFLICT |
| S33 | Element row › **Look** part: the element kind's closed style options, set per row (`…ElementRowEditor.cs:37-44`) | the row's values | Not a named look, so step 6 does not fire. As a declared property (D17) → 3.3.7. Or is it the element's look → 4.3? | §5.1 says "a block's Look pick is a pick; its values → 4.3"; 4.3's Unity column is only the Block Library. **"Look" here is not a Look in the glossary's sense.** | AMBIGUOUS |
| S34 | Element row › Motion part (Effect + Strength); the block's Motion table, "the page's choreography" (`…ElementRowEditor.cs:46-64`; `…ComposedBlock.cs:388-420`) | the row's values | 3.3.7 (a declared variant + intensity) vs 4.4 "the named motions" | 4.4 Unity column: "new (looks)" | AMBIGUOUS |
| S35 | Element row › Tap part (Nothing / Open The Viewer / Play In Place / Open The Player) (`…ElementRowEditor.cs:76`) | the row | 3.3.7 declared | 3.3.7 | OK |
| S36 | Element row › "Use in the preview (linked)" / "Copy to the preview" (`…ElementRowEditor.cs:86-102`) | the block | 3.3.7 | 3.3.7 | OK |
| S37 | Composed block › Page Chrome override: Inherit / Override, Breadcrumb, Previous / Next (`…ComposedBlock.cs:359-371`; `R:Blocks/Elements/BlockSurfaces.cs:72`) | the block | 3.3.7 | 3.3.7, worked example 19 | OK |
| S38 | Composed block › **Preview**: Mode, Tap, Block Entry, "Shows", custom preview rows (link, unlink, remove, add) (`U:SpecificMarker/…ElementPreview.cs:21-214`) | the block | 3.3.7 | 3.3.7 (glossary clash with "Preview & Test", see B) | OK |
| S39 | Composed block › Open Row override: Inherit / Override, Words in every language, Emphasis (`…ElementPreview.cs:223-237`) | the block | 3.3.7 | 3.3.7 (Component Overrides, DC33) | OK |
| S40 | Composed block › Reading Time: Auto / Set by hand, Minutes (`…ElementPreview.cs:247-256`) | the block | 3.3.7 | 3.3.7 | OK |

### A.4 · Detail Card tab (D)

Foldout order (`U:DetailCard/…DetailCard.cs:47-55`): Card Container · Sections · Navigation · Locate Button · Block Library · Card Components · Card Texts · Glossary · Default Media.

| # | Item | Stored in | Tree → node | Index places it | Status |
|---|---|---|---|---|---|
| D1 | Card Container › Enable Detail Card (`…DetailCard.cs:62`) | `card_settings.enabled` `CCD:19` | 4.1 | 4.1 | OK |
| D2 | Card Container › Languages (the first one is the fallback) (`…DetailCard.cs:184-196`) | `card_settings.languages` `CCD:21` | step 5 → 8.1 | 8.1 (DC32) | OK |
| D3 | Card Container › **Default Mode** (Light / Dark): "the colours the app opens in on this wall" (`…DetailCard.cs:69`; help `…DetailCardHelp.cs:100-103`) | `card_settings.default_mode` `CCD:50`; a second copy in `ThemeAsset.defaultMode` (`R:UI/Theme/ThemeAsset.cs:19-20`) | Step 2: the visitor switches it → `P` + the author's default "at the thing's home". The thing is the app's colour mode → 1.2 "look and mode". | §5.3 "Card Container → 4.1" | CONFLICT |
| D4 | Card Container › Media Folder (`…DetailCard.cs:70`) | `media_resources_path` `CCD:24` | step 8 → 3.1 the wall › Media | 3.1 data column; 4.1 "Never owns: the media folders" | OK |
| D5 | Card Container › Open At, Half Height Max, Full Height, Top Band, Blocks (Open / Cards), Tap Outside Closes (`…DetailCard.cs:71-77`) | `container` `CCD:329-346` | 4.1 Sheet / Look | 4.1 | OK |
| D6 | Card Container › Keep Audio Playing (the mini player) (`…DetailCard.cs:78`) | `CCD:348` | 4.1 "Mini player" | 4.1 | OK |
| D7 | Card Container › **Audio Overlap** (switch to or queue the new one; "two never play together") (`…DetailCard.cs:79`; help `…DetailCardHelp.cs:77-80`) | `CCD:351` | The step-10 table: "what plays at once → App" → 1.5 Policy (or 1.4) | §5.3 → 4.1 | CONFLICT |
| D8 | Card Container › Android Earbud Check (`…DetailCard.cs:80`) | `CCD:355` | A device workaround: App (1.5 device tier), code, or 4.1? | 4.1 | AMBIGUOUS |
| D9 | Card Container › Reduce Motion ("the wall's own default; a visitor setting is planned") (`…DetailCard.cs:81`; help `:88-91`) | `CCD:358` | Step 2 → `P` + the default at the thing's home: 1.2 ("Under Reduce Motion", `D.app.motion`) or 4.1? | 1.2 owns "Under Reduce Motion"; §5.3 → 4.1 | AMBIGUOUS |
| D10 | Card Container › Peek Next Card (`…DetailCard.cs:82`) | `CCD:361` | 4.1 | 4.1 "Next card peek" | OK |
| D11 | Card Container › **Placed Model Control** (the AR chip) (`…DetailCard.cs:83-87`) | `navigation.placed_model_control` `CCD:191` | 4.6 | **4.6 lists "Placed model chip"; §5.3 → 4.1** | CONFLICT |
| D12 | Card Container › Test: Reset Saved Card State, **Preview Language**, Show demo card (Demo Point, Demo Stop), Open Gallery (`…DetailCard.cs:90-160`; `U:DetailCard/CardGalleryOpener.cs`) | `demo_card`, `preview_language` `CCD:43-47` (saved in the wall) | step 3 → 4.0 | 4.0's Unity column says "none"; §6.2 says the Preview language row "is removed (call 13)" | DEV-ONLY (see B-8) |
| D13 | **Sections** (in Unity, a style): Start, Divider, Divider Image, Colour, Intensity, Tint Depth, Motion, Replay, Vary (`U:DetailCard/…CardSections.cs:22-60`) | `sections` `CCD:90-116` | The glossary says "a section start, a divider" = **Edges and dividers** → 4.4; the motion → 4.4; Colour → 4.2 | §5.3 "Sections → 4.2" | CONFLICT |
| D14 | Sections › Test (`…CardSections.cs:62`) | — | step 3 | 4.0 | DEV-ONLY |
| D15 | Navigation › Navigation Bar: Enabled, Position, Shape, Fill, Indicator, Raised Depth, Chosen Icon, Labels, Icon Colour, Chosen Colour, Bold Chosen Icon, Show, Hide While Scrolling, Locate Button, Sticky Action (`U:DetailCard/…CardNavigationBar.cs:35-83`) | `navigation.bar` `CCD:237-272` | 4.6 | 4.6 | OK |
| D16 | Navigation › **Bar Groups**: Name in every language, Icon, Chosen Icon, Colour, Families, Section Style, shown, reorder, + Add group, Reset To The Families (`…CardNavigationBar.cs:101-211`; `…CardSections.cs:66-81`) | `bar.items` `CCD:280-297` | **4.2's own Owns: "each section (name in every language, icon, colour, start, shown, its block kinds)"** | §5.3 "Navigation → 4.6" | CONFLICT |
| D17 | Navigation › Shape › **Layout** (Scroll / Accordion) (`U:DetailCard/…CardNavigation.cs:66`; help `…CardNavigationHelp.cs:72-75`) | `navigation.layout` `CCD:206` | Worked example 3: "how every card lays out its sections: Detail Card › Card › Look › Layout" → 4.1 | §5.3 → 4.6 | CONFLICT |
| D18 | Navigation › Shape › Block Order, Families table (Order, Family, At The End), Group By (`…CardNavigation.cs:68-74, 138-175`) | `block_order`, `families`, `group_by` `CCD:159-164, 222-229` | The order and grouping of the card's sections → 4.2? or the navigation → 4.6? | 4.6 | AMBIGUOUS |
| D19 | Navigation › When Navigation Shows: Show Navigation From, Show Navigation At, Hide While Scrolling (`…CardNavigation.cs:78-84`) | `CCD:166, 194-197` | 4.6 | 4.6 | OK |
| D20 | Navigation › How They Look: Open One At A Time (accordion) (`…CardNavigation.cs:88-90`) | `accordion_one_open` `CCD:208` | goes with D17's Layout: 4.1 or 4.6 | 4.6 | AMBIGUOUS |
| D21 | Navigation › What A Jump Does: Follow Scroll, Jump Opens Card To, Back Button (`…CardNavigation.cs:93-99`) | `CCD:170-177` | 4.6 | 4.6 "Back" | OK |
| D21b | Navigation › Jump Motion (`…CardNavigation.cs:98`) | `jump_motion` `CCD:174` | 4.6 or 4.4 "named motions" | 4.6 | AMBIGUOUS |
| D22 | Navigation › Test: Preview Navigation, Preview Point (`…CardNavigation.cs:101`; `…CardNavigationPreview.cs:45-50`) | `demo_card` (saved) | step 3 | 4.0 | DEV-ONLY |
| D23 | Locate Button: Style, Colour, Size, Float (`U:DetailCard/…CardLocate.cs:23-36`) | `locate` `CCD:69-80` | 4.6 | 4.6 | OK |
| D24 | Locate Button › Test (`…CardLocate.cs:38`) | — | step 3 | 4.0 | DEV-ONLY |
| D25 | Block Library: Kind, Family, Enabled (Header locked), Default Variant, Details, (i) (`…DetailCard.cs:200-249`) | `kinds` `CCD:369-376` | 4.3 | 4.3 | OK |
| D26 | Block Library › field defaults ("Default Hero Motion", "Words On Picture", "Scale Mode", "Keep Model On Switch", "Fit", "Rows") (`…DetailCard.cs:260-298`; `R:Blocks/BuiltInBlocks.About.cs:170-196`, `.Ar.cs:92-121`, `.Media.cs:66-75`, `.Navigation.cs:38-47`) | `field_defaults` `CCD:379-387` | A block kind's defaults → 4.3. But a 3D model's Fit / Scale Mode is "a named way one media kind looks": step 6 → 5.2. Hero Motion → 4.4? | 4.3 (DC19 settles the same split for the viewer and player only) | AMBIGUOUS |
| D27 | Block Library › Templates table: open, name, Duplicate, Delete, the template's rows (looks and motion, no content) (`U:DetailCard/…BlockTemplates.cs:30-145`) | `block_templates` `CCD:57, 128` | step 7 → 4.5 | 4.5 | OK |
| D28 | Block Library › Test (`…DetailCard.cs:254`) | — | step 3 | 4.0 | DEV-ONLY |
| D29 | Card Components › Open Row: Emphasis (`U:DetailCard/…CardComponents.cs:23-28`) | `components.open_row_emphasis` `CCD:144` | 4.6 | 4.6 | OK |
| D30 | Card Components › Page Chrome: Breadcrumb, Previous / Next (`…CardComponents.cs:32-36`) | `CCD:147-148` | 4.6 | 4.6 | OK |
| D31 | Card Components › Test (`…CardComponents.cs:38`) | — | step 3 | 4.0 | DEV-ONLY |
| D32 | Card Texts: one row per framework text, one field per wall language (`U:DetailCard/…CardTexts.cs:22-50`) | `card_settings.strings` `CCD:37` | step 4 → each element's Aa; 8.3 is the view | DC31 | OK |
| D33 | Card Texts › "<App> (app texts)": the wall's wording of an app's own texts (`…CardTexts.cs:39-46`) | the same `strings` | step 4 | DC31 / 8.3 filter "App texts" | OK |
| D34 | Card Texts › Test (`…CardTexts.cs:50`) | — | step 3 | — | DEV-ONLY |
| D35 | Glossary: Term, definition in every language, + Add term, delete (`U:DetailCard/…CardGlossary.cs:21-49`) | `glossary` `CCD:40, 313-317` | step 5 → 8.2 | 8.2 | OK |
| D36 | Glossary › Test (`…CardGlossary.cs:55`) | — | step 3 | — | DEV-ONLY |
| D37 | Default Media › **Default Media Library**: the wall's own stock (`U:DetailCard/…CardDefaultMedia.cs:43`; help `…DetailCardHelp.cs:344-347`) | `default_media_library_resources_path` `CCD:28` | step 8 → 3.1 the wall › Media | **3.1 and 5.3 "Never owns" say 3.1; §5.3 and §5.6 send all of "Default Media" → 5.3** | CONFLICT |
| D38 | Default Media › Framework defaults table, read only (`…CardDefaultMedia.cs:47-81`) | `CardMediaLibrary.asset` | E4 → 5.3 | 5.3 | OK |
| D39 | Default Media › Test (`…CardDefaultMedia.cs:84`) | — | step 3 | — | DEV-ONLY |

### A.5 · The other Editor tools and the ScriptableObject inspectors (T)

| # | Item | Stored in | Tree → node | Index places it | Status |
|---|---|---|---|---|---|
| T1 | ThemeAsset inspector (the default inspector): key, defaultMode, shared tokens (colours, lengths, numbers, durations, easings, font styles), modes, type (font library, display and body fonts, weights, display selectors) (`R:UI/Theme/ThemeAsset.cs:16-32, 67-127`; `E:Theme/ThemeAssetEditor.cs:10-14`) | `Theme.default.asset` | step 6 → 1.2 | 1.2 "ThemeAsset" | OK |
| T2 | ThemeAsset › knobs: a wall's closed choices (accent, roundness, motion level), "not generated yet" (`ThemeAsset.cs:28-29, 132-136`) | the asset | 1.2 (definitions); the wall's pick has no home (DC30) | 1.2 | OK |
| T3 | Theme inspector › "is the USS current?" + Regenerate USS (`E:Theme/ThemeAssetEditor.cs:17-25`; `E:Theme/ThemeUssGenerator.cs`) | generated `.uss` | step 3 | — | DEV-ONLY |
| T4 | CardStringTable, the framework's `CardStrings.asset` (`R:UI/Screen/Cards/CardStringTable.cs:10-22`) | the asset | E4 → each Aa's placeholder and ↺ | E4 | OK |
| T5 | CardStringTable of an **app** (`Assets/Apps/LivingRoom/Resources/LivingRoom/LivingRoomCardStrings.asset`; read by `CardStringSources`) | the asset | Step 4 → "its element's Aa". But the chain is wall → **app** → framework (`CardStrings.cs:4-10`), and no node or exception names where the app's own wording is edited. | E4 covers the framework only; 1.6 "On every wall" holds no words | MISSING |
| T6 | CardMediaLibrary, the framework stock (`R:Blocks/Media/CardMediaLibrary.cs:12-25`) | `CardMediaLibrary.asset` | E4 → 5.3 | 5.3 | OK |
| T7 | Menu "TileStories/Dev/Regenerate Default Media Library" (`E:DevTools/CardMediaLibraryGenerator.cs:38`) | — | step 3 | — | DEV-ONLY |
| T8 | SpriteKeyLibrary, framework: `IconLibrary.asset`, `ShapeLibrary.asset` (type of the shape library guessed) (`R:UI/World/Markers/SpriteKeyLibrary.cs:10-20`) | assets | E4 → shown read only "at the home of what they default": 2.4 (marker symbols), 5.3 (stock), or 1.2 (icons)? | §9: "not checked" | AMBIGUOUS |
| T9 | FontKeyLibrary, framework `FontLibrary.asset`: used by the marker labels (2.3) **and** the theme's type (`ThemeAsset.cs:115`) (`R:UI/World/Markers/FontKeyLibrary.cs:17-29`) | the asset | Two users in two domains → move up → App 1.2? Or 2.3? | not named | AMBIGUOUS |
| T10 | Menu "TileStories/Fonts/Rebuild Theme Font Atlases"; ShippedTextCharacters (`E:Fonts/FontAtlasBuilder.cs:70`; `E:Fonts/ShippedTextCharacters.cs`) | — | step 3 | — | DEV-ONLY |
| T11 | `.vtt` importer: caption files (`E:Import/VttTextImporter.cs:11-22`) | text asset | A pipeline step. The captions it imports belong to a media component (3.3.4, D9). | — | DEV-ONLY |
| T12 | Menu "TileStories/Dev/Log/…" (Wall, Markers, LOD, Search, Card, Tracking, All Off) (`E:DevTools/DevLogMenu.cs:16-29`) | EditorPrefs | step 3 | — | DEV-ONLY |
| T13 | CardGalleryVideoGenerator, GlbWriter, ClusterPrefabWiring (no menu) (`E:DevTools/*`) | — | step 3 | — | DEV-ONLY |

Not counted, because they have no author-facing UI: `E:Theme/HeroTitleMeasure.cs` (it feeds S20's hero-title warning), `U:LivePlayModeConfig/*` (it pushes the config into Play Mode, one applier per domain), `U:Shared/*` helpers, and the help-text partials.

---

## B · Every item that is not OK, with a fix

### B.1 · CONFLICT (13)

| # | Problem | Fix |
|---|---|---|
| G6 | Step 6 catches a category row (icon + colour), so the tree sends it to 2.4 while the table says 2.1. §5.3 never names 2.1 for Unity's categories, which live in the Marker foldout. | **Decision tree, step 6:** add "A row of a wall vocabulary (category, hierarchy level, badge category, outline type) is a table (E7), not a look, even when it carries an icon, colour or size. Go to step 10." **§5.3:** "Global Scene › Marker › Category Symbols → 2.1; the rest of Marker → 2.4". |
| G24 | Unity's levels hold values (size, label, effects, reveal), not picks of named looks. 2.2 says levels hold only "look picks". | **2.2 Owns:** "each level's own values: size, show label, label style, effect picks, spin ring, reveal timing, facing override, extra keywords. A level is a definition row (E7), so values are allowed there." Apply the step-6 fix above. |
| G50 | The step-5 wording ("shared by search, cards **and** the guide") excludes synonyms, which serve search only. The tree gives 2.6; the table gives 8.2. | **Step 5:** "Is it a language, a glossary term, or a group of words search treats as the same (synonyms)? → Languages & Terms." Or drop "and the guide". |
| S8, S9 | Category and level picks: 3.3.1 owns them, but §5.3 maps Unity's Marker Style to 3.3.3. | Pick one. Suggested: **3.3.1 Identity** owns "what the place is" (category, level, status facts). **3.3.3** owns "how its marker looks" (badge, custom symbol, outline type, On-tap layout). Then fix §5.3: "Marker Style › Category, Hierarchy Level → 3.3.1; Use Custom Symbol → 3.3.3". |
| S32 | A row's media caption and credit are stored in the block, but step 8 and D9 give captions to the media component (3.3.4). | **3.3.7 Never owns:** "a file's caption, credit, licence and poster (→ 3.3.4 Media)". **§5.6:** add a row "Element-row media (`ElementRow` file, caption, credit, poster) → a Media here cell + the component's captions". |
| D3 | Default Mode (Light / Dark) is the app's colour mode, so it belongs to 1.2, not 4.1. The value is also stored twice (`card_settings.default_mode`, `ThemeAsset.defaultMode`). | **§5.3:** "Card Container › Default Mode → 1.2 (the wall's default mode; the visitor's pick → `P`)". **§5.5:** a new ✱ DC35 for the two homes. **§5.6:** "`card_settings.default_mode` → the wall's theme pick (DC30)". |
| D7 | Audio Overlap is "what plays at once": the step-10 table sends it to App, but §5.3 sends it to 4.1. | **§5.3:** "Audio Overlap → 1.5 Policy (one audio at a time is app policy)", or state in 4.1 "Never owns: what plays at once (→ 1.5)". Keep Keep Audio Playing in 4.1 › Mini player. |
| D11 | 4.6 lists the Placed model chip; §5.3 sends all of Card Container to 4.1. | **§5.3:** list Card Container row by row: Languages → 8.1, Default Mode → 1.2, Media Folder → 3.1, Audio Overlap → 1.5, Placed Model Control → 4.6, the rest → 4.1. |
| D13 | Unity's "Sections" is a section **style** (start, divider, colour, intensity, tint, motion). The glossary puts "section start, divider" in 4.4. | Choose: either **4.2 Owns** adds "the section style: start, divider (+ image), colour, intensity, tint depth, motion, replay, vary", and the glossary's "Edges and dividers" row adds "(card parts only; a section's start and divider → 4.2)"; or §5.3 says "Sections → 4.4 (start, divider, motion) + 4.2 (colour)". The first split is cleaner. |
| D16 | Unity's Bar Groups are exactly what 4.2 calls "each section". §5.3 sends them to 4.6. | **§5.3:** "Navigation › Bar Groups → 4.2 (each section: name, icon, colour, start, shown, its families); the Navigation Bar component → 4.6". **Glossary:** add "Family" (a block kind's group: content, media, actions…) and "Section = a named group of families". |
| D17 | Worked example 3 puts the card layout in 4.1 › Look › Layout; Unity's Layout (Scroll / Accordion) is in Navigation, and §5.3 sends it to 4.6. | **§5.3:** "Navigation › Shape › Layout, Open One At A Time → 4.1 Look › Layout". |
| D37 | 3.1 says the wall's own stock is a wall Media home. §5.3 and §5.6 send all of Default Media to 5.3. | **§5.3 and §5.6:** "Default Media › Default Media Library (the wall's own stock) → 3.1 the wall › Media; Framework defaults → 5.3". |

### B.2 · AMBIGUOUS (25)

| # | The nodes it could go to | The question that fails | Fix |
|---|---|---|---|
| W8 | each owner's node / 2.7 | The tree has no step for "a warning about the data". | **New rule in §8:** "A data warning shows on the row it is about (its home), and in a Problems list of the tab (a view, §1.6)". Add V9 "Problems" to §1.6. |
| G2, G3, T9 | 2.3 / 1.2 Type / 3.1 the wall › Media | Step 8 catches every file, including fonts. One font list serves two domains. | **Step 8:** "a file shown as **content** to the visitor (media)". **New step 8b:** "a file that is part of a look (a font, a symbol, a ring style, a divider picture, an icon) → an asset of that look's domain, in the domain's asset list". Then fonts used by both the labels and the UI → 1.2 › Type › Fonts (moved up), with 2.3 picking from it. |
| G7, G27 | the row's node (2.1 / 2.2 / 2.4) / 2.6 | Step 4 ("a word") gives a way to edit, not a node. | **Step 4:** "→ edited in place, every language. *Where* is the home of the element or the field: continue at step 6." **2.6 Owns:** "the keyword fields, and the extra keywords on every taxonomy row" (or say each table owns its own keywords column; pick one). |
| G9, S11, T8 | 2.4 / 3.1 Media / 3.3.4 / 5.3 / 1.2 | Whether marker symbols are media files or look assets. | Use step 8b. **2.4 Owns:** "the wall's symbol set (its icon library, `MarkerAssets/`)". **3.3.3:** "a custom symbol picks from the symbol set or adds to it". Settle §9's open question: marker symbols ≠ UI icons. |
| G25 | 2.2 / 2.3 | Whether a per-level label style override belongs to the level or to the typography. | **2.2 Owns** names "its label style (overrides 2.3's wall default)". **Glossary:** Unity's level button "Aa" means the label *style*. Rename it "Label style" (or a typeface icon) so that "Aa" always means words (D1). |
| G26 | 2.2 / 2.5 | The same question for a per-level facing override. | **2.2 Owns** lists "facing override (over 2.5)". |
| G35 | 2.5 / 1.3 Main AR screen | "Every marker" or "the screens around the wall"? Zoom is the camera, not the markers. | **2.5 Owns:** "Zoom: how the AR view magnifies (range, gestures), which the markers follow". Then add **1.3 Main AR screen › Zoom buttons** (G36). Or move Zoom to 1.3 entirely: in that case §5.6 must list it, because `zoom_settings` is per wall today. |
| G44, G45, G46, G48 | 2.6 / 1.3 Main AR screen | 1.3 lists "search, category filter" and 2.6 lists "filters, results". | **Split the boundary:** 2.6 owns how search and filters **behave** (matching, facets, dimming, results logic, voice input, keyword fields), with the Search box, Filters button, results panel, no-results messages and voice indicator components and their Aa. 1.3 Main AR screen only **places** them (which are on the screen, in what order). Write this in both nodes' "Never owns". |
| S13 | 3.3.1 / 3.3.3 | Is "status" (damage %) a fact about the place or a marker pick? | Under the S8 fix: **3.3.1** "status (has status, its outline type, %, unknown)"; **3.3.3** "Never owns: status". Also rename one of the two "status" meanings (3.3.1 already has "Ready / Coming soon, status"). |
| S33, S34 | 3.3.7 / 4.3 / 4.4 | Unity's element rows set closed style and motion options per row, with no named element look. | **§1.4 "Checked against what exists":** add a row "Unity element rows: Look, Motion and Tap are closed options the element kind declares (`ElementKindDefinition` StyleFields, MotionChoices) → declared properties, D17 A: fits". **4.3:** "Unity has no named element looks yet; when added, a row's Look becomes a pick + declared overrides". **Glossary:** Unity's "Look" part → "Style options". |
| D8 | 4.1 / 1.5 / code | A device workaround. | **Step 1 or 10:** "a device or platform workaround is App › Policy (device tier) when the author may switch it, else code". Suggested: 1.5. |
| D9 | 4.1 / 1.2 / `P` | Reduce Motion. | **1.2 Owns:** "Reduce Motion: the app's default, by the motion service". The visitor's switch → 1.3 Settings and You. Remove it from 4.1; §5.6: `container.reduce_motion` → `D.app.motion`. |
| D18, D20 | 4.2 / 4.6 / 4.1 | Is a family a section? | Under the D16 fix: Block Order, Families and Group By → **4.2**; Open One At A Time → **4.1** (with Layout). |
| D21b | 4.6 / 4.4 | A control's motion. | **4.4 Never owns:** "a control's own motion option (→ that control, 4.6)". Or the other way round: pick one. |
| D26 | 4.3 / 5.2 | A media-kind default (Fit, Scale Mode, Keep Model On Switch) set in the Block Library. | Extend the DC19 rule: "a block kind's default that only describes how its **media** shows (model Fit, AR Scale Mode) → 5.2 Media looks; the block's own options → 4.3". |

### B.3 · MISSING (5)

| # | Fix |
|---|---|
| W2a | **§0 "Outside the tabs":** add "the wall picker (which wall is open; Unity: the config path)". |
| W4 | **§0:** add "Save (Unity: Save All to JSON + Copy to StreamingAssets; the Lab saves as it goes)". |
| S3 | **Places tree:** "the order of POIs (the list order; it is also the visitor's order wherever one is used: guess)". Check whether the runtime reads `pois[]` order. |
| G47 | **2.6 Owns:** add "the Minimap (on, visibility, dots, projection, bounds)". Under the G44 split, 1.3 Main AR screen only places it. |
| T5 | **E4:** rename it to "framework **and app** defaults". **§4.1 1.6 On every wall:** add "the app's own wording of UI words (the app's string table)", shown at each Aa as the layer between the wall and the framework. Or state in 8.3 "↺ returns to the app's wording, then the framework's". |

### B.4 · MISPLACED (1)

| # | Fix |
|---|---|
| G36 | **1.3 Main AR screen** gains "Zoom buttons (shown or not)" with their Aa. 2.5 keeps "Zoom › gestures". §5.6 lists `zoom_settings.show_ui_buttons` moving to the app's screen settings (or it stays per wall and E6 applies). |

### B.5 · DEV-ONLY (32): where the index should mention them

- **The per-section Test sub-foldouts.** There are 26 of them: G4, G10, G14, G17, G20, G22, G29, G34, G37, G40, G51, D12, D14, D22, D24, D28, D31, D34, D36, D39, and the remaining D Tests. Today step 3 sends them to "the owning tab's Preview & Test, marked LAB ONLY", which conflicts with Unity in three ways:
  1. Unity has one Test per **section**, not one per tab (`U:Shared/…DomainTest.cs:3-7`).
  2. 4.0's Unity column says "none", although Detail Card has 9 Test foldouts.
  3. 2.7's name differs ("Test & validate").

  **Fix step 3:** "→ the **Test** sub-foldout at the end of the section it tests (marked DEV ONLY), plus the tab's **Preview & Test** for tools that span the tab (LAB ONLY where Unity has none)." Rename 2.7 to "Preview & Test" for uniformity (memory "prefer uniform patterns across domains").
- **Developer settings saved in the wall's config** (D12's Preview Language and demo card; G4, G20 and G22's preview; G14; G34; G40; G51): see C.2-3.
- **The window's developer chrome** (W2b, W3, W6, W7, W9) and the **menus and pipelines** (T3, T7, T10, T11, T12, T13): add a short §0 line "Unity only, outside the tabs: rig load and clear, file paths, build gates, Dev menus". No node is needed.
- **S2 Focus in Scene:** the Unity twin of 4.0's "Focus on what I edit". Name it in 4.0's Unity column and in a Places "Preview & Test".

---

## C · Sibling boundaries that overlap, and Unity data changes §5.6 misses

### C.1 · Overlapping siblings (from Unity's evidence)

| Siblings | Evidence | Sharpen with |
|---|---|---|
| 1.3 Main AR screen ↔ 2.6 Select, Filter & Search | Both list search and the category filter; minimap, voice and results views are in neither (G44-G48) | Behaviour + components → 2.6; placement on the screen → 1.3 |
| 1.3 Main AR screen ↔ 2.5 Zoom | On-screen zoom buttons (G36); zoom is the camera (G35) | 1.3 gets the Zoom buttons; 2.5 says "the markers follow the zoom" |
| 4.1 Card (Sound, Mini player) ↔ 1.4 Sound and haptics ↔ 1.5 Policy | Audio Overlap, Earbud Check (D7, D8) | "What plays at once" → 1.5 only |
| 4.1 Look › Layout ↔ 4.6 Card Controls | Unity's Layout and Accordion are in Navigation (D17, D20) | Layout → 4.1 |
| 4.2 Sections ↔ 4.6 (Navigation) ↔ 4.4 (edges, motion) | Bar Groups = sections (D16); section style = start + divider + motion (D13); Families (D18) | 4.2 owns the sections, their style and their families; 4.6 owns the bar component; 4.4 owns card-part looks only |
| 1.2 Design system ↔ 4.1 | Default Mode (D3), Reduce Motion (D9) | Mode and Reduce Motion → 1.2 |
| 2.1 Categories ↔ 2.4 Markers | Category rows carry icon + colour; Unity draws them inside Marker (G6) | Step-6 exception for vocabularies (B.1 G6) |
| 2.2 Levels ↔ 2.3 / 2.5 / 2.6 | Per-level label style, facing override, keywords (G25-G27) | 2.2 owns every per-level value, named as "over 2.x's default" |
| 3.3.1 Identity ↔ 3.3.3 Marker look | Category, level, status (S8, S9, S13) | 3.3.1 = what the place is; 3.3.3 = how its marker looks |
| 3.3.4 Media ↔ 3.3.7 Card | Asset fields, captions, credits, posters in the block (S27, S32) | 3.3.7 Never owns: files and their captions or credits |
| 3.3.3 / 2.4 ↔ 3.1 the wall › Media | The custom symbol sprite goes into the wall icon library (S11, G9) | Step 8b: look assets ≠ media |
| 2.3 ↔ 1.2 Type | One FontKeyLibrary type and asset for both (G2, T9) | Fonts → 1.2, picked by 2.3 |
| 2.6 ↔ 8.2 Terms | Synonyms (G50) | Step 5 wording |
| 2.7 / 4.0 ↔ per-section Tests | Unity has a Test per section (B.5) | Step 3 rewrite |
| 4.3 Blocks ↔ 5.2 Media looks | Fit, Scale Mode as Block Library field defaults (D26) | Extend DC19 |
| 4.5 Templates ↔ 4.3 | Unity draws Templates inside the Block Library foldout (`…DetailCard.cs:251-252`) | Fine: only the §5.3 wording ("Block Library + Templates (inside it)") |

### C.2 · Unity data changes the target forces that §5.6 does not list

1. **Block media fields become references** (D13, D9). `BlockFieldValue.asset` / `asset_by_language` (`CCD:426-429`), `BlockItemFieldValue.asset` (`CCD:450-451`) and the element rows' file, caption, credit and poster (`…ElementRowEditor.cs:148-207`) store paths and words inside the block. The target is a Media here cell → a media component with its captions. §5.6 lists only `ArPlacementRequest.BlockKey`.
2. **Look assets outside `media/`.** The wall's icon library (`marker_icon_library_resources_path` `WCD:87`, `Assets/Apps/<Wall>/MarkerAssets/`, auto-imported by `U:MarkerSymbolTexturePostprocessor.cs`) and the wall's font library (`WCD:66`) are per-wall asset homes. §5.6's media sub-folders do not mention them, nor say whether they stay.
3. **Developer settings saved in the wall's `config.json`:** `outline_preview`, `demo_field`, `displacement_demo`, `search_demo` (`WCD:70-78, 151`), `effect_defaults.preview` (`WCD:261`), `orientation_settings.edit_mode_preview_enabled`, `card_settings.demo_card`, `card_settings.preview_language` (`CCD:43-47`). The target (4.0's data `LAB.test`, "never what the visitor sees") implies moving them to Editor-only state. Not listed.
4. **Visitor-facing words stored in one language.** §5.6 lists only the POI name and summary (DC34). Also single-language:
   - `BadgeCategoryEntry.label` (shown on filter chips, `WCD:418`);
   - `OutlineLevelEntry.label` (`WCD:443`);
   - `HierarchyLevelEntry.level_name` (Level Filter, `WCD:474`);
   - `SearchFieldDefinition` labels (filter facets);
   - `no_results_message` / `no_results_filters_message` (`R:Core/SelectFilterSearchSettings.cs:77-79`).

   Whether each is visitor-facing needs a runtime check (the badge one is stated in `…MarkerDesign.cs:164`).
5. **Two homes for the colour mode:** `card_settings.default_mode` (`CCD:50`) and `ThemeAsset.defaultMode` (`ThemeAsset.cs:20`). The target 1.2 needs one value (D3).
6. **Reduce Motion:** `container.reduce_motion` (`CCD:358`) → the app's motion setting (`D.app.motion`) under 1.2 (D9). Not listed.
7. **Sections and families:** if 4.2 owns the sections (D16), `navigation.bar.items` and `navigation.families` (`CCD:162, 275-297`) are its data. A rename or move, or at least a documented mapping, is not listed.
8. **The languages' data path:** §5.6 moves the Languages *row* to 8.1, but `card_settings.languages` (`CCD:21`) also drives Global Scene (`…MarkerDesign.cs:106`). State it explicitly: either E6 keeps it there, or it becomes `wall.languages`.
9. **App word layer:** `CardStringSources` app tables (T5) need a key → owner map, like the framework's (§5.6 names only `CardStrings.Keys`).
10. **Theme knobs:** the wall's pick of a knob option (accent, roundness, motion level) has no field in `WallConfigData` (`ThemeAsset.cs:28` "not generated yet"). DC30 is noted, but there is no §5.6 row.
11. **Index nodes with no Unity row today** (for completeness, not a fault): 3.1's `wall_name` and `immersal_map_id` (`WCD:11-12`) have no Editor row. Zones, Media, Routes and the others are already marked "new".

### C.3 · Glossary collisions found in Unity (add to D1 / §2.3)

| Word | Unity meaning | Index meaning | Fix |
|---|---|---|---|
| **Aa** | a level's Marker Label **Style** (`…GlobalScene.cs:259`) | a UI element's **words** | Rename Unity's button to "Label style" |
| **Look** | an element row's closed style options (`…ComposedBlock.cs:50`) | a named, linked look | "Style options" for the row part |
| **Preview** | the visitor-facing preview of a composed block (`…ElementPreview.cs:21`) | Preview & Test (developer) | Keep "Preview" for the block; call the developer part "Test" |
| **Layout** | Navigation › Layout (Scroll / Accordion) | Card › Look › Layout, and Block layout | One term each: "Card layout" vs "Block layout" |
| **Sections** | Unity: a section style; Bar Groups = sections | 4.2: the list of sections | See D13 / D16 |
| **Motion** | section Motion, row Motion, Jump Motion, Reduce Motion | 4.4 named motions | Prefix by owner in labels |
| **Status** | a POI's damage % (outline) | 3.3.1 "Ready / Coming soon, status" | "Condition" for the damage (suggestion) |
| **Default Media** | the wall's own stock + framework stock | 5.3 "Framework stock" only | Split (D37) |

---

## D · Counts

| Group | Items | OK | MISSING | AMBIGUOUS | MISPLACED | CONFLICT | DEV-ONLY |
|---|---|---|---|---|---|---|---|
| W · outside the tabs | 11 | 3 | 2 | 1 | 0 | 0 | 5 |
| G · Global Scene | 51 | 23 | 1 | 12 | 1 | 3 | 11 |
| S · Specific Marker → Places | 40 | 31 | 1 | 4 | 0 | 3 | 1 |
| D · Detail Card | 40 | 18 | 0 | 6 | 0 | 7 | 9 |
| T · other tools and SO inspectors | 13 | 4 | 1 | 2 | 0 | 0 | 6 |
| **Total** | **155** | **79** | **5** | **25** | **1** | **13** | **32** |

---

## Not checked

- **Field-level coverage inside each block kind.** Each kind's fields come from `BlockKindDefinition` and are drawn generically (`…BlockFieldDrawer.cs`). They were audited per field *type*, not per kind × field.
- **Whether the visitor reads the badge, outline, level and keyword-field labels** (C.2-4), and **whether the runtime uses the POI list order** (S3). Not traced in the runtime.
- **The Inspector of `CardStringTable`, `CardMediaLibrary`, `SpriteKeyLibrary` and `FontKeyLibrary`** was taken as Unity's default inspector: no custom editors exist (grep of `CustomEditor` finds only ThemeAsset). The type of `ShapeLibrary.asset` is guessed (SpriteKeyLibrary).
- **The help texts' wording** was not audited for index terms.
- **Unity's real window** was not seen (no MCP): foldout visibility conditions were read from code.
