# DOMAINS.md · the domain table `tools/ctx.py` reads

One row per domain: its folder, level, Editor owners and material. `ctx.py <Domain>` prints the row in section 8 and uses the
owners for section 6; `ctx.py --domains` prints every row; `ctx.py --check` reports a path here that is missing on disk.
Spec: `proj_guides/_6.11_Rules_Review/new/tools/ctx_spec.md`.

**How to read the columns.**
- **Folder:** under `TileStories/Assets/`. A planned domain's folder is created with its first file (then set Status to built).
- **Level:** the assembly level (`AssemblyLevelTests` holds the real table; ctx.py reads it there). `above` = Editor, DevTools, tests.
- **Status:** built · planned (no folder yet) · scaffold (a kept wall folder, not yet a working wall).
- **Milestone:** the `_6.0` §4 milestones that build or extend it, in order.
- **Editor owners:** the EditorIndex.json `owner` keys this domain owns (`time`, `map`, `play`, `screens`, `phones`... are not folder
  names), or `node:<number>` for one node. ctx.py prints those nodes in full, plus every other node with a row naming the owner.
- **Guide, Kit:** under `proj_guides/`. **Sheet:** the `## <n>` section of `proj_guides/_4.12_Decision_Sheets.md`.
- **Lab files:** globs under `proj_guides/_4.2_TileStories_Lab/lab_src/` (the closed Lab's modules for this domain). Lab-only, no
  domain: `src/page/*`, `src/phone/lab-*`, `src/phone/preview-bar.js`.
- **Token sheets:** under `TileStories/Assets/Framework/`.
- Cells hold several values separated by `;`. `-` = none.

## Settings
- EditorIndex: TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/_6.1_Editor_Index/EditorIndex.json
- EditorIndexHead: TileStories/Assets/Framework/PoiEditor/EDITOR_INDEX.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md
- Notes: tools/structure/notes.tsv; tools/notes.tsv
- STRICT: off
- Caps: ctx 70k; bigpicture 4k; worker 66k; architect 86k; claude 2k
- Big: Card, PoiEditor
- Collapsed: TextMesh Pro, XR, Settings, Plugins, UI Toolkit, AddressableAssetsData

## Domains
| Domain | Folder | Level | Status | Milestone | Editor owners | Guide | Kit | Sheet | Lab files | Token sheets |
|---|---|---|---|---|---|---|---|---|---|---|
| Services | Framework/Services | 0-2 | built | M2.0; M2; M15 | services | _4.1.7_App_Design_System.md; _4.1.9_Visitor_Profiles.md; _3.5_Audiences_Study.md; _7.0_Domain_Briefings/M2_Servicos_e_App.md; _7.0_Domain_Briefings/M2_design_system.md | _6.8_M2_Services_Kit; _6.13_Design_System_Kit | 1 | src/core/*; src/services/*; src/components/*; src/media/*; src/audiences/audiences.*; src/phone/feedback.js | Services/Runtime/Ui/Theme/Generated/Theme.default.uss |
| Wall | Framework/Wall | 3-4 | built | M3 | wall | _1.1_Base_AR.md; _1.2_Marker_Positioning.md; _2.1_Marker_Orientation.md; _2.2.1_Marker_Design.md; _2.2.2_Badge_Design.md; _2.2.3_Outline_Design.md; _2.2.4_Markers_Effects.md; _2.3_Marker_Hierarchy.md; _2.4_Marker_LOD.md; _2.5_Marker_Displacement.md; _4.1.4_Wall_Life_Spec.md; _4.1.8_Markers_And_Regions_Design.md | _6.9_M3_Wall_Kit; _6.3_M1_Data_Kit | 2 | src/world/wall.js; src/world/wall-scene.*; src/world/wall-strip.*; src/world/wall-life.js; src/world/wall-hosts.*; src/world/long-wall.js; src/world/markers.*; src/world/labels.js; src/world/places.js; src/world/place-numbers.js; src/world/zones.js; src/world/zone-plan.js; src/world/on-tap.*; src/world/standing-spots.*; src/world/geometry.js; src/world/camera.js; src/world/world.js; src/world/world-stage.js; src/world/under-river.js; src/world/pointing.js; src/world/caption-anchors.js | - |
| WallTime | Framework/WallTime | 5 | built | M1; M4 | time | _4.8_Timeline_Study.md | _6.6_M1_WallTime_Kit | 3 | src/world/time-card.*; src/world/time-control.*; src/world/time-day*; src/world/time-journey.js; src/world/time-loupe.*; src/world/time-panel.*; src/world/time-plan.js; src/world/time-play-plan.js; src/world/time-scenes.js; src/world/time-wall.js | - |
| Find | Framework/Find | 7 | built | M10 | find; node:2.6 | _2.6_Select_Filter_Search.md; _4.6_Search_And_Your_Own_Route_Study.md; _4.6.1_Visit_Time_And_The_Search_Map_Study.md | - | 7 | src/world/find*; src/world/wall-loupe.*; src/world/loupe-plan.js | - |
| Media | Framework/Media | 7 | scaffold | U-MD | media | _4.2_TileStories_Lab/design_review/md2_media.html; _4.2_TileStories_Lab/design_review/decisions/media.md; _6.15_Foundation_Review/plans/U-MD_media_plano.md | - | - | src/core/media.js; src/media/* | - |
| Card | Framework/Card | 8 | built | M1; M2.0; M9; M12 | card | _3.1_POI_Card_Blocks.md; _3.2_POI_Card_Navigation.md; _3.3_POI_Card_Styles.md | - | 5 | src/card/*; src/blocks/*; src/audiences/lenses.* | Card/Runtime/Sheet/Screen/CardTokens.uss |
| AppShell | Framework/AppShell | 15 | built | M2.0; M2; M15 | screens | _4.1.12_Onboarding_Settings_OnTap.md; _4.1.5_World_Features_Plan.md | - | 1 | src/screen/start.*; src/screen/explore.js; src/screen/you.*; src/screen/main.*; src/screen/router.js; src/screen/choose.js; src/screen/device.js; src/screen/screen.css; src/phone/shell.js; src/phone/sheet.*; src/phone/grabber.*; src/phone/settings.js; src/phone/redraw.js | - |
| PoiEditor | Framework/PoiEditor | above | built | M1; every milestone; M14 | editor | _5.1_Editor_Tab.md; _6.1_Editor_Index/README.md; _2.8_Undo_Redo_Save.md; _2.9_Validation.md | _6.1_Editor_Index | 13 | src/editor/* | - |
| DevTools | Framework/DevTools | above | built | M1; M2.0; M2 | node:0.7 | - | - | - | src/agent/scenes.*; src/phone/preview-tools.js; src/world/matrix-scenes.js; src/world/play-scenes.js; src/world/ontap-scenes.js | - |
| TestKit | Framework/TestKit | above | built | M0; M2 | - | _Test_Suite_1.md; _Test_Suite_2.md | - | - | - | - |
| LivingRoom | Apps/LivingRoom | wall | built | M1 | - | - | _6.3_M1_Data_Kit | - | - | - |
| Panorama | Apps/Panorama | wall | scaffold | M3 | - | - | _6.5_Panorama_Dev_Wall | - | - | - |
| Geo | Framework/Geo | 6 | scaffold | M9 | map | _4.10_Map_Overlay_Study.md | - | 4 | src/world/geo-*; src/world/map-layers.*; src/world/city-screen.* | - |
| Guide | Framework/Guide | 9 | built | M1; M5 | guide | _3.4_The_Guide_Study.md; _3.6_Guide_Agent_Study.md; _3.7_Mascot_Pipeline_Study.md; _3.8_Guidance_Study.md; _3.9_Azu_Alive_Study.md; _4.3_Tour_In_The_World_Study.md | _6.10_Guide_Kit | 6 | src/guide/*; src/mascot/*; src/guidance/*; src/agent/agent.*; src/agent/tools.js; src/agent/console.js; src/world/tour-*; src/world/world-tour.*; src/world/ask-plan.js; src/world/camera-ask.*; src/world/guide-button.*; src/world/balloon-leash.js; src/world/look-away.js; src/world/step-onwall.js | - |
| Stories | Framework/Stories | 10 | scaffold | M6 | stories | _4.9_Storytelling_And_Reels_Study.md | - | 8 | src/world/story-*; src/world/moment-*; src/world/wall-moments.js; src/world/wall-show.js; src/world/show-watch.*; src/world/wall-acts.*; src/world/sound-walk.* | - |
| Games | Framework/Games | 12 | scaffold | M7 | play | _4.5_Wall_Experiences_Study.md | - | 9 | src/world/game-*; src/world/wall-hunt.*; src/world/wall-puzzle.*; src/world/wall-quest.*; src/world/wall-rally.*; src/world/wall-sort.*; src/world/wall-questions.js; src/world/time-games.*; src/screen/challenge.* | - |
| SharedPlay | Framework/SharedPlay | 14 | scaffold | M8 | phones | - | - | 11 | src/phone/shared-play.*; src/phone/session-plan.js | - |
| Routes | Framework/Routes | 11 | scaffold | M10 | routes | _4.5.1_Route_Flexibility_And_Roadmap.md; _4.6_Search_And_Your_Own_Route_Study.md; _4.7_Suggestions_Study.md | - | 7 | src/world/route-*; src/world/suggest*; src/world/wall-route.*; src/world/wall-welcome.*; src/world/visit-time.js | - |
| Album | Framework/Album | 13 | scaffold | M11 | album | - | - | 10 | src/screen/album.js; src/screen/capture*; src/screen/postcard-story.*; src/screen/visit-card.js; src/screen/clip.js | - |
| Feedback | Framework/Feedback | 14 | scaffold | M13 | feedback | _7.1_Evaluation_protocol.md | - | 12 | src/feedback/* | - |
