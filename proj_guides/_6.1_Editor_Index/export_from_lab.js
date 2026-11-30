/* export_from_lab.js: the ONE-TIME exporter of the POI Editor's index, kept for the record (2026-11-30).

   What it did, once: it read the Lab's tree (lab_src/src/editor/tree.js: ED_TABS, ED_NODES, ED_PLAN) in a sandbox, applied the index
   clean-up the developer approved (_6.0_Unity_Plan_Inputs/editor.md §6 P1-P24 and §8, taken as recommended; _6.0 plan §7 and §9) and
   the rows recorded only in the old version log (EDITOR_INDEX v2.21.0-v2.38.0, plus merge plan item 231's proposed 2.39.0 rows), and
   wrote EditorIndex.json beside it. From then on EditorIndex.json is the source and Unity owns it (README.md): this script is NOT run
   again, and nothing writes the JSON back from the Lab (the Lab is closed).

   Run (Node 18+, no network, no browser): node export_from_lab.js [path to lab_src]  ->  EditorIndex.json
   It checks, and fails on any miss:
     - every part and foldout id that ED_PLAN places (and each node's own foldout) is placed on a node here, or retired with why;
     - every TODO line of ED_NODES is retagged (P17): a row of the index (status later or Unity-only, with its block) or retired with why;
     - ids are unique, every row has a status, every "to" of a reference names a node that exists.

   The data below is the clean-up written as code: N(number, name, options, rows, sub-nodes) a node, R(name, data, help, options, rows) a
   row, P(id, name, options) a part. Options strings are "key=value" pairs: st (decided | unity | later), flag (DEV | LAB), kind (row |
   group | ref | view | passive | action | words | list), part (the part id that draws the row), owner (a domain, when it differs from
   the node's), to (a reference's node), block (the Unity milestone), log (the version of the old log that recorded a row missing from
   the old §4), lab (the Lab part a new part is cut from). */
"use strict";
const fs = require("fs"), path = require("path"), vm = require("vm");
const LAB = process.argv[2] || path.join(__dirname, "..", "_4.2_TileStories_Lab", "lab_src");
const OUT = path.join(__dirname, "EditorIndex.json");

/* ---------- 1. the Lab's tree, read in a sandbox (tree.js is data; only LAB_ONLY is needed from the kit) ---------- */
const treeSrc = fs.readFileSync(path.join(LAB, "src", "editor", "tree.js"), "utf8");
const box = { LAB_ONLY: ["lab", "LAB ONLY"] };
vm.createContext(box);
vm.runInContext(treeSrc + ";this.__T={ED_TABS:ED_TABS,ED_NODES:ED_NODES,ED_PLAN:ED_PLAN};", box);
const LT = box.__T;

/* every part / foldout id the Lab places: ED_PLAN's all, fo, part, from (borrowed too), nested parts and add lists, and each node's fo */
function labIds() {
  const ids = new Set();
  const walk = (x) => {
    if (!x || typeof x !== "object" || x instanceof RegExp) return;
    if (Array.isArray(x)) return x.forEach(walk);
    ["all", "fo", "part", "from"].forEach((k) => { if (typeof x[k] === "string") ids.add(x[k]); });
    if (x.parts) walk(x.parts);
    if (x.add) walk(x.add);
  };
  Object.keys(LT.ED_PLAN).forEach((k) => walk(LT.ED_PLAN[k]));
  LT.ED_NODES.forEach((n) => { if (n.fo) ids.add(n.fo); });
  LT.ED_TABS.forEach((t) => { walk(t.head); walk(t.tail); });
  return [...ids].filter((i) => !/^n:/.test(i)); /* "n:..." are foldouts tree.js itself makes: drawn here as groups */
}
const LAB_TODOS = [];
LT.ED_NODES.forEach((n) => (n.todo || []).forEach((t) => LAB_TODOS.push({ node: n.id, text: t[0], round: t[1] })));

/* ---------- 2. the vocabulary ---------- */
const DOMAINS = {
  editor: "The Editor (POI Editor)", services: "Services",
  screens: "Screens and the phone", wall: "The wall", time: "Time", map: "The map", card: "The card", guide: "The guide",
  routes: "Routes, search and suggestions", stories: "Stories and moments", play: "Play", album: "The album and the end",
  phones: "Several phones", feedback: "Feedback", lab: "Lab only (never built in Unity)"
};
/* the Unity milestone that builds a domain's rows (_6.0 plan §4); a row may name its own */
const BLOCK_OF = {
  editor: "M1", services: "M2", screens: "M2", feedback: "M2", wall: "M3", time: "M4-M7", guide: "M4-M7", stories: "M4-M7",
  routes: "M4-M7", map: "M4-M7", card: "M4-M7", play: "M9+", album: "M9+", phones: "M9+", lab: "none"
};
/* parts this index adds that have no Lab counterpart (every other part id is the Lab's own edPart or foldout id) */
const NEW_PARTS = /^(tools:|lib:|gd:media$|ap:cues$|ap:everywall$|tpl:blocks$|tpl:pages$)/;
const STATUS = { decided: "decided", unity: "Unity-only", later: "later" };

/* ---------- 3. the DSL ---------- */
function opts(s) {
  const o = {};
  if (!s) return o;
  if (typeof s === "object") return Object.assign({}, s);
  s.trim().split(/\s+/).forEach((kv) => { const i = kv.indexOf("="); o[kv.slice(0, i)] = kv.slice(i + 1); });
  return o;
}
function R(name, data, help, o, rows) {
  if (Array.isArray(o)) { rows = o; o = ""; }
  return { _row: 1, name, data: data || null, help: help || "", o: opts(o), rows: rows || [] };
}
function P(id, name, o) { return Object.assign({ id, name }, opts(o)); }
function N(number, name, o, rows, nodes) { return Object.assign({ _node: 1, number, name, rows: rows || [], nodes: nodes || [] }, o); }

/* ---------- 4. the tree, cleaned up (version 0) ---------- */
const TABS = [];
function TAB(o, nodes) { TABS.push(Object.assign({ nodes }, o)); }

/* ===== 0 · Editor tools ===== */
TAB({ id: "tools", number: "0", name: "Editor tools", labTab: null, owner: "editor",
  line: "Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools.",
  help: "A tab gets a Test node only when it has a whole-tab tool (Detail Card 4.8, Guide 7.6). Unity's per-section Test sub-foldouts stay at the end of each section (DEV)." }, [
  N("0.1", "Editing", { owner: "editor", role: "[R]", sub: "Undo and Redo, the wall picker, Save",
    help: "How an edit is kept and undone, and which wall is open.", data: ["ui", "history"],
    unity: "POIEditorToolWindow toolbar; DrawConfigMutationScope (JSON-snapshot ConfigHistory, live push to Play Mode)",
    parts: [P("tools:editing", "Editing", "lab=editor/shell.js")] }, [
    R("Undo / Redo", "history", "One Undo step per field edit, its label naming the field and the scope bar's options (\"Card edge → Doodle (Playful · Light)\"). Undo is the only way back: there is no ↺ per field.", "part=tools:editing"),
    R("The wall picker", "ui", "Which wall and which config file the Editor opens. Unity has none today (DefaultConfigPath is the LivingRoom's).", "part=tools:editing st=later block=M1"),
    R("Save", null, "Unity: Save All to JSON and Copy to StreamingAssets. The Lab saves as it goes.", "part=tools:editing st=unity")
  ]),
  N("0.2", "The scope bar", { owner: "editor", role: "[R]", sub: "the editing scope for every tab: the options an edit lands in, and what the phone previews",
    help: "Five dimensions, fixed, in this order; every Editor edit lands in the cell of the bar's options (§1.4). The bar is Editor state, never saved with the wall; it opens on the visitor's defaults.",
    data: ["ui.scopeSettings", "ui.scopeFill", "ui.wordOther", "ui.scopeHold", "P.profile"], block: "M2",
    unity: "a toolbar on the POI Editor window; its preferences in EditorPrefs; ScopeDimensions asset; ProfileValues service",
    parts: [P("tools:scope", "The scope bar", "lab=editor/kit.js")] }, [
    R("Style", null, "Premium · Playful: the theme's look options. The visitor's default marked with a dot (its home: 1.1 The visitor's defaults).", "part=tools:scope"),
    R("Mode", null, "Light · Dark.", "part=tools:scope"),
    R("Language", null, "The wall's languages (8.1). A follow pick in Settings (Phone) shows the option it resolves to, tagged \"· Phone\".", "part=tools:scope"),
    R("Audience", null, "Expert · Fun. Independent of every other dimension: no audience sets the style or the depth.", "part=tools:scope"),
    R("Depth", null, "Quick · Normal · Deep. ¶ Was \"Visit length\"; the Lab's data key for Normal is `classic` (P16).", "part=tools:scope"),
    R("⚠ n empty", "ui", "Shown only while a declared cell is empty: the list of every empty cell by its row's name and options, each a link that puts the bar on those options and opens the row. It also counts the wall's words empty in the bar's language.", "part=tools:scope kind=view"),
    R("Varies", null, "A mark on a row whose field varies by a dimension the bar is on (\"varies by Style\"); a row that does not vary carries no mark on Language and Mode (the Editing line says it once).", "part=tools:scope kind=passive"),
    R("Filling an empty field", "ui.scopeFill", "For everyone (the default: a value written for one option also goes into every other option's empty cell; a cell that has a value is never touched; a clear is never copied) · Only this option.", "part=tools:scope"),
    R("A pick in the phone's Settings", "ui.scopeHold", "Moves the bar (the default) · Only previews (the bar keeps its options; a line says so, with Back to the bar).", "part=tools:scope"),
    R("The other language under a word", "ui.wordOther", "Shown (the default: under each word's box, the same word in the other language, muted and read only) · Hidden.", "part=tools:scope"),
    R("Text size", null, "Preview only, never an edit target: Phone · S · M · L · XL.", "part=tools:scope kind=passive"),
    R("Reduce motion", null, "Preview only: Phone · On.", "part=tools:scope kind=passive")
  ]),
  N("0.3", "Profile differences", { owner: "editor", role: "[V]", status: "later", block: "after the pilot",
    sub: "every cell of the wall that differs between options, with a filter by option",
    help: "One view over the cells of the whole wall. It stores nothing: each line links to its row. ¶ It replaces the old views V8 What an audience changes, V9 What a theme changes, V10 Profile differences and V11 What a visit length changes (editor.md §8 #10).",
    parts: [P("tools:diff", "Profile differences", "st=later")] }, [
    R("Differences by option", null, "Every field whose cells differ, grouped by home, filtered by Style, Mode, Language, Audience or Depth; Go to opens the row on those options.", "part=tools:diff kind=view st=later")
  ]),
  N("0.4", "The preview bar", { owner: "lab", role: "[R]", flag: "LAB", sub: "the Lab's stand-ins for a real phone, never in the app",
    help: "Under the phone, folded to \"EDITOR ▸\". Unity replaces it with Play Mode, the Device Simulator and each section's Test sub-foldout.",
    data: ["LAB.phone", "LAB"], unity: "none: Play Mode, the Device Simulator, DomainTest sub-foldouts",
    parts: [P("tools:preview", "The preview bar", "lab=phone/preview-bar.js flag=LAB")] }, [
    R("Follow my edits", "LAB", "The phone shows the part being edited.", "part=tools:preview flag=LAB"),
    R("Start the app · A later launch", "LAB", "Plays Start as on a first or a later launch.", "part=tools:preview flag=LAB"),
    R("Device · Camera", "LAB", "The phone's frame and the camera stand-in.", "part=tools:preview flag=LAB"),
    R("Lab wall · Long wall", "LAB", "Ribeira or Belém; the long wall (six copies of the picture, 12 places; `?wall=short` for the older tests).", "part=tools:preview flag=LAB"),
    R("Today is · The hour", "LAB", "The Lab clock: the date for the year's sounds and the hour for the real hour's offers.", "part=tools:preview flag=LAB log=2.26.0"),
    R("The phone and network stand-ins", "LAB", "Device tier, battery saver, offline, slow network.", "part=tools:preview flag=LAB"),
    R("Add a phone · Add the big screen", "LAB", "Several phones in one page: a second phone and the museum's big screen (a follower with no camera).", "part=tools:preview flag=LAB log=2.29.0"),
    R("Crowd in front", "LAB", "Developer-only: the next stop blocked.", "part=tools:preview flag=LAB"),
    R("The moves' help", "LAB", "\"?\": drag pans, wheel or pinch zooms, Alt+drag turns, Shift+wheel tilts, arrows pan, Ctrl+arrows turn.", "part=tools:preview flag=LAB kind=passive"),
    R("The phone's language and Reduce Motion", "LAB", "Shown read only: the scope bar sets them.", "part=tools:preview flag=LAB kind=passive")
  ]),
  N("0.5", "The Scene view", { owner: "editor", role: "[R]", sub: "where shapes, anchors, corners and offsets are drawn",
    help: "Every value it writes belongs to Places or Marker Config; the Scene view only draws handles for them.",
    status: "unity", unity: "Unity's own Scene view: move and rotate markers, the Verified lock (MarkerSceneEdit), Focus in Scene",
    tool: "Scene view", parts: [P("tools:scene", "The Scene view", "lab=world/geometry.js st=unity")] }, [
    R("Phone or Scene", "ui", "Which view the Editor's preview shows.", "part=tools:scene st=unity"),
    R("Wall, Style, Precision and Life modes", "ui", "The Scene view's overlays.", "part=tools:scene st=unity"),
    R("Handles", null, "A model's offset, Compare's corners, Wall Life anchors, a zone's shape, the georeference's control points.", "part=tools:scene st=unity"),
    R("✦ Add effect", null, "Adds a Media here use on the wall at the pointed spot (its home: the place's On the wall).", "part=tools:scene st=unity kind=action")
  ]),
  N("0.6", "Editor navigation", { owner: "editor", role: "[R]", sub: "the outline, the accordion bar, Open to level, Find, the demos",
    help: "A tab opens as an outline: its level-1 nodes open, each level-2 part one collapsed line with its count; nothing deeper. The Editor remembers what was opened. Planned nodes are dimmed with their status.",
    data: ["ui"], unity: "the tree-driven outline (§5.8): one renderer, the parts registered by id",
    parts: [P("tools:nav", "Editor navigation", "lab=editor/plan.js")] }, [
    R("The outline", "ui", "Each tab's first line, its nodes in this index's order, counts (\"12 POIs\", \"7 parts\"), planned nodes and their later rows.", "part=tools:nav"),
    R("The accordion bar", "ui", "Collapse all · One open at a time.", "part=tools:nav"),
    R("Open to level · Find", "ui", "Find a row by its name; a match opens its path.", "part=tools:nav"),
    R("Show each row's demo", "LAB.rowDemo", "A ▶ beside a row plays its demo on the phone. Unity: each section's Test sub-foldout and its demo hook.", "part=tools:nav"),
    R("Each tab's json box", null, "Read only: what the tab stores.", "part=tools:nav flag=DEV kind=passive"),
    R("The file:// notice", "LAB", "The Lab page opened from disk.", "part=tools:nav flag=LAB kind=passive")
  ]),
  N("0.7", "Unity's developer chrome", { owner: "editor", role: "[R]", flag: "DEV", status: "unity",
    sub: "project-wide machinery that never ships to visitors",
    help: "What these import or build belongs to its home (captions to their record, fonts to 1.2, the theme's USS to 1.2).",
    unity: "POIEditorToolWindow.cs; DevFeatureBuildCheck.cs; Editor/DevTools, Editor/Fonts, Editor/Theme/ThemeUssGenerator.cs; Shared/…DomainTest.cs",
    parts: [P("tools:chrome", "Developer chrome", "st=unity flag=DEV")] }, [
    R("Scene configuration", null, "The streaming path, the marker prefab, the rig's wall-mesh field (the mesh itself is 3.1's data).", "part=tools:chrome st=unity flag=DEV"),
    R("Load & Populate Rig · Clear Rig", null, "Builds the wall's rig in the scene.", "part=tools:chrome st=unity flag=DEV kind=action"),
    R("The Play and Build gate · the dev-feature build check", null, "Blocks a build with a developer feature left on.", "part=tools:chrome st=unity flag=DEV"),
    R("Reset Hidden Messages", null, "Shows the dismissed notices again.", "part=tools:chrome st=unity flag=DEV kind=action"),
    R("The Dev, Fonts and Log menus", null, "Regenerate USS, Regenerate Default Media, Rebuild Font Atlases, the .vtt importer, the generators.", "part=tools:chrome st=unity flag=DEV"),
    R("Each section's Test sub-foldout", null, "At the end of every section, with its three guides (DomainTest). Every new node gets one.", "part=tools:chrome st=unity flag=DEV")
  ]),
  N("0.8", "The assistant's panel", { owner: "editor", role: "[R]", flag: "LAB", status: "later", block: "after the pilot",
    sub: "where the Claude or MCP assistant works", help: "Its jobs, providers and spend are 5.7 Authoring's; its outputs land as drafts in their home's Media.",
    parts: [P("tools:assistant", "The assistant's panel", "st=later flag=LAB")] }, [
    R("The assistant's panel", null, "The panel where the assistant works.", "part=tools:assistant st=later flag=LAB")
  ])
]);

/* ===== 1 · App ===== */
TAB({ id: "app", number: "1", name: "App", labTab: "app", cls: "ap", owner: "services",
  line: "The app around every wall: profiles, the design system, the screens, sound, policy, feedback and phones together. A wall's own values are in Places › The wall.",
  help: "The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them." }, [
  N("1.1", "Profiles", { owner: "services", role: "[D]", lab: "1.1", sub: "the audiences and the depths a visitor picks, each defined once, and the visitor's defaults",
    help: "Definition rows, never scoped by the bar (\"Defines every audience\"). What an audience or a depth changes elsewhere is that field's own cells, at its home (§1.4).",
    data: ["D.app.audiences", "D.app.times", "D.app.depth", "D.app.defaultAudience", "D.app.defaultLength"],
    unity: "AudienceSettings, TimeSettings (ScopeDimensions' owners); config.json app settings",
    never: ["a look pick or any design value (→ that domain's default picks: design varies only by Style and Mode)", "the mascot's character and liveliness (→ 7.1.1, 7.1.4)", "how much the mascot speaks (→ 7.4 Talkativeness)", "a word's version (→ its holder's cells)", "a block's or step's Shown (→ 3.3.6, 3.3.7)", "where and how the visitor is asked (→ 1.3 Onboarding, Settings)", "the interests (→ 8.2, kind Interest)"],
    parts: [P("ap:prof", "Profiles"), P("ap:defaults", "The visitor's defaults"), P("s8look", "Audience"), P("ap:time", "Depth")] }, [
    R("The visitor's defaults", null, "Each dimension's option the phone starts on, marked on the scope bar; a change moves the preview onto it.", "part=ap:defaults kind=group", [
      R("Style · Mode", "D.app.theme.style", "References to 1.2 › Theme and mode, their home.", "part=ap:defaults kind=ref to=1.2"),
      R("Language", "D.wall.langs.opensIn", "Phone · the fallback; shown in 8.1 as a reference.", "part=ap:defaults"),
      R("Audience", "D.app.defaultAudience", "Expert (the default) · Fun.", "part=ap:defaults"),
      R("Depth", "D.app.defaultLength", "Quick · Normal · Deep.", "part=ap:defaults")
    ]),
    R("The audiences", "D.app.audiences", "Expert (12+, the default) and Fun (7-11): each one's name, Shown as (every language) and age band. An audience changes only content, never the design, never the style or the depth.", "part=s8look kind=list"),
    R("Depth", "D.app.depth", "Quick · Normal · Deep (PT Rápida · Normal · Aprofundada): how much of each place is told. ¶ The Lab's data key for Normal is `classic`; Unity's enum is Normal (P16).", "part=ap:time kind=group", [
      R("Shown as", "D.app.times", "Each depth's visitor name, every language.", "part=ap:time"),
      R("Tells", null, "Passive: Quick tells importance 1-3, Normal 1-6, Deep all (the importance tags, §1.4).", "part=ap:time kind=passive"),
      R("Places", "D.app.depth", "A hierarchy rank per level: which places show at each depth.", "part=ap:time"),
      R("Prepared beyond", "D.app.depth", "+1 level and +2 importances by default: prepared places show as quieter markers with no name; each further tap on the card's More opens as many importances more.", "part=ap:time")
    ])
  ]),
  N("1.2", "Design system", { owner: "services", role: "[D]", lab: "1.2", sub: "the theme per style and mode, depth and motion, fonts, UI icons and the shared UI components",
    help: "The app's default for every closed choice is here; a wall's own pick is 3.1.1 › Theme, one cell at a time. The closed choices are design cells (Style · Mode); an empty cell shows the style's own value.",
    data: ["D.theme", "D.app.theme", "D.app.motion"],
    unity: "ThemeAsset, Theme.default.uss, CardTokens.uss, Runtime/UI/Components, FontKeyLibrary",
    never: ["a part used on one screen (→ 1.3)", "card-only parts (→ 4.3, 4.6)", "the guide's own UI (→ 7.1, 7.2)", "finding parts (→ 2.6)", "media looks (→ 5.2)", "marker symbols (→ 2.4)", "a wall's own theme pick (→ 3.1.1 Theme)"],
    parts: [P("ap:look", "Theme and mode"), P("ap:depth", "Depth and motion"), P("ap:fonts", "Fonts"), P("ap:icons", "UI icons"), P("ap:comp", "Components"), P("ap:adds", "Additions for the ThemeAsset", "flag=DEV"), P("ap:free", "Free colours", "flag=LAB")] }, [
    R("The style and the mode a new visitor starts on", "D.app.theme.style", "The theme's own picks (and `.mode`); a wall's own start is 3.1.1 › Theme. They vary by nothing.", "part=ap:look"),
    R("The theme's tokens", "D.theme", "Per style and mode: colour roles (labels, tags, glass, panels, icon buttons), type and the text steps (Small labels), spacing and shape. Developer rows: the token test pins them.", "part=ap:look flag=DEV"),
    R("The app's closed choices", "D.app.theme", "Accent, roundness, Block cards, density (and the card gutter it sets, read only), Control edges, Shadows, glass, the focus ring, motion level: design cells (Style · Mode); Playful's own values (Cobalt, Round, Solid) are its cells.", "part=ap:look"),
    R("Depth and motion", "D.app.motion", "Shadows, blur, scrim, timing, easing, touch thresholds; Tint: cue (read only); the fade role; the chrome's step-back and parallax; Under Reduce Motion (Fades · Cuts) and the app's Reduce Motion default.", "part=ap:depth"),
    R("The tour balloon's sizes", null, "Read only: the Bead, Caption and Panel sizes, the string, the spring.", "part=ap:depth kind=passive"),
    R("Fonts", "D.theme", "One library for the UI and the marker labels; each face row holds its pick, its words (Aa) and its Unity key (DEV).", "part=ap:fonts"),
    R("UI icons", "D.theme", "The one line set.", "part=ap:icons"),
    R("Playful's doodles in UI icons", null, "W's kids kit as Playful's icon set.", "part=ap:icons st=later"),
    R("Components", "D.theme", "Each shared component with its options (design cells where it declares them), declared properties, words (Aa) and demo: button, icon button, chip (Edge fade), segmented, switch, slider, row and list, tile, panel, sheet, top bar, dialog, messages (Cue surface), badge, progress, loading (Tiles), bubble, choice, the Stamp, the type roles (Question), the Media frame, the Reconstruction label and How we know.", "part=ap:comp kind=list"),
    R("The action bar's look", null, "Current tab, bar, fill, labels.", "part=ap:comp st=later"),
    R("Components › Map", null, "A shared map component (moved up from 4.3's element look); waits on Unity's map engine.", "part=ap:comp st=later owner=map"),
    R("The card-only parts", null, "Navigation bar, Locate pin, Open Row, section opener, block frame, page foot, Next up: reference rows to 4.1, 4.2 and 4.6.", "part=ap:comp kind=ref to=4.6"),
    R("Additions for the ThemeAsset", null, "Tokens the Lab added, each with its approval state.", "part=ap:adds flag=DEV"),
    R("Free colours · the kit page background", null, "Lab-only colour tools.", "part=ap:free flag=LAB")
  ]),
  N("1.3", "Screens", { owner: "screens", role: "[I]", lab: "1.3", sub: "the screens around the wall: Start, Onboarding, Settings and You, Main AR, On tap, Explore, Today's city, What next?, Capture and share, the Album",
    help: "Each screen's options sit inside the element they configure. On tap also defines its looks [D].",
    data: ["D.app.start", "D.app.onboarding", "D.app.settings", "D.app.main", "D.app.explore", "D.app.capture", "D.app.album", "D.app.you", "D.guide.teSec"],
    unity: "Runtime/UI/Screen (UI Toolkit screens)",
    never: ["the first run's options (→ 1.1, 8.2, 8.1)", "the mascot's look and tips (→ 7.1, 7.4)", "tag looks (→ 2.3)", "the finding parts (→ 2.6)", "the Mini player itself (→ 4.1)", "the medals (→ 6.2)", "what an entry opens (→ Experiences, Places)"],
    parts: [P("ap:start", "Start"), P("ap:onb", "Choose"), P("s8onb", "Who's exploring"), P("gd:g:pages", "First pages"), P("set:help", "Help and about"),
      P("ap:set", "Settings shows"), P("s8set", "Audience in Settings"), P("s5settings", "Settings panel"), P("ap:you", "You"),
      P("ap:main", "Main AR screen"), P("tap:looks", "On tap"), P("ap:explore", "Explore menu"), P("ap:city", "Today's city", "lab=g:10m owner=map"),
      P("ap:whatnext", "What next?", "lab=s7end owner=album"), P("ap:capture", "Capture and share", "owner=album"), P("ap:capstory", "The postcard as a story", "owner=album"), P("ap:clip", "A short clip", "owner=album"), P("ap:album", "Album", "owner=album")] }, [
    R("Start", "D.app.start", "The app's first screen, every launch.", "part=ap:start kind=group", [
      R("Show Start", "D.app.start", "On · Off.", "part=ap:start"),
      R("A later launch holds", "D.app.start", "How long Start stays on a later launch.", "part=ap:start"),
      R("Loading lines", "D.app.start", "Its words (Aa) and its own picture.", "part=ap:start")
    ]),
    R("Onboarding", "D.app.onboarding", "The whole first run: its pages, their order, the questions and where each is asked.", "part=ap:onb kind=group", [
      R("Ask the style", "D.app.onboarding", "Asked on the first pages or not.", "part=ap:onb"),
      R("How long · Where to ask", "D.app.onboarding", "At the start · In the tour (the default) · Never. In the tour, How long is the first route's panel.", "part=ap:onb"),
      R("Interests · Where to ask", "D.app.onboarding", "At the start · In the tour (the default) · Never.", "part=ap:onb"),
      R("Exploring together · Where to ask", "D.app.onboarding.askTogether", "At the start · In the tour · Never: \"Exploring together? Yes, together / Just me\".", "part=ap:onb"),
      R("Quick icons · Layout", "D.app.onboarding", "The first pages' look.", "part=ap:onb"),
      R("Who's exploring · Where to ask", "D.app.onboarding.askAudience", "At the app's start · On the first card · Never: Expert or Fun; Skip = the default.", "part=s8onb"),
      R("First pages", "D.guidance.kinds", "The first pages' items, each with its words (the mascot's line on a page is that page's words).", "part=gd:g:pages"),
      R("Help and about", "D.app.settings", "Visitor may change it: Settings offers the first pages again.", "part=set:help")
    ]),
    R("Settings and You", "D.app.settings", "What Settings shows, each choice switched inside the element it offers, and You.", "part=ap:set kind=group", [
      R("Settings shows", "D.app.settings", "Read only: each choice the visitor may change, each switched in its element (the guide's in 7.1, Haptics in 1.4, the language in 8.1, On the wall in Main AR, Help here).", "part=ap:set kind=view"),
      R("Audience in Settings", "D.words.tx", "Who's exploring, the depth, the theme, light or dark, the text size, motion: their words.", "part=s8set kind=words"),
      R("The settings panel", null, "The card's top bar's settings: language and light or dark.", "part=s5settings"),
      R("Your visit › Exploring together", "P.profile.together", "The visitor's own switch.", "part=ap:set"),
      R("The guide › Quiz along the tour", "P.rallyAlong", "Off · At stops; shown while 6.2's quiz rally allows Along a route.", "part=ap:set kind=ref to=6.2"),
      R("The guide › Suggestions", "P.suggest", "From this visit · What I look at · Off.", "part=ap:set"),
      R("Show me tips and questions again", "P", "Resets what the guide has already asked.", "part=ap:set kind=action"),
      R("Maps app", "P.maps", "Ask each time · Google · Apple · Your phone's map app (a geo: link).", "part=ap:set owner=map log=2.28.0"),
      R("You", "D.app.you", "The action bar's You: Stats (Expert: Places seen n of m; Stamps n of m) and My list (the one list every ♥ writes; its rows in the route's order with Go).", "part=ap:you"),
      R("Downloads · Sound of the place", null, "The visitor's offline packs and the place's sound.", "part=ap:set st=later")
    ]),
    R("Main AR screen", "D.app.main", "What the visitor sees over the wall.", "part=ap:main kind=group", [
      R("Hint when the wall is out of view", "D.app.main", "The tracking hint.", "part=ap:main"),
      R("Zoom buttons", "D.app.main", "Stored per wall in Unity (zoom_settings.show_ui_buttons).", "part=ap:main"),
      R("Action bar", "D.app.main", "Its buttons (the app's destinations), their order and the mascot's slot.", "part=ap:main"),
      R("Pointing", "D.app.pointing", "Pointers to the places off the screen: Point to, How many (the one cap), Pointer, How far.", "part=ap:main"),
      R("The finding parts", null, "One reference row: each finding part's switch, place and words are 2.6's.", "part=ap:main kind=ref to=2.6"),
      R("Where am I · the wall strip", "D.app.main", "The mini-map and the route's wall strip are one element: folded to a bar, open on a tap.", "part=ap:main"),
      R("The wall's welcome", "D.app.welcome", "The welcome (On · Off), The wake (The wall wakes · None), Play (On · Off), Watch the wall (On · Off), Try; its words (Aa).", "part=ap:main"),
      R("The Mini player's place", null, "Where the card's Mini player sits after the card closes.", "part=ap:main st=later")
    ]),
    R("On tap", "D.app.tap", "What a tap on a place shows: its looks [D] and the app's default.", "part=tap:looks kind=group", [
      R("The app's default layout", "D.app.tap", "A design cell (Style · Mode); a wall's or a level's other pick is 2.4's or 2.2's.", "part=tap:looks"),
      R("On-tap layouts", "D.effects.looks", "What appears around the marker (ring, pulse, spotlight), the tag look it picks from 2.3 and its placement, actions, distance, the screen card.", "part=tap:looks kind=list"),
      R("Button groups", "D.effects.looks", "Radial, capsule, in the tag, dock, tiles; at most; labels under icons.", "part=tap:looks kind=list"),
      R("The base button order · the Auto rule", "D.app.tap", "Which media buttons a place shows, automatically from its blocks.", "part=tap:looks"),
      R("Button labels · when the phone moves · Ask field", "D.app.tap", "Their words and behaviour.", "part=tap:looks"),
      R("Coming soon on the wall", "D.app.soon", "Its badge and its line.", "part=tap:looks")
    ]),
    R("Explore menu", "D.app.explore", "The places, the stories, the tours, the moments and the search.", "part=ap:explore kind=group", [
      R("Places · Tours · Search", "D.app.explore", "Each entry on or off; an entry's word defaults to its target's name.", "part=ap:explore"),
      R("Stories", "D.app.explore", "On · Off: one switch for the shelf and the card's Stories section.", "part=ap:explore owner=stories log=2.27.0"),
      R("Where it sits", "D.app.explore", "After the places · Last.", "part=ap:explore owner=stories log=2.27.0"),
      R("The shelf now", null, "Passive: its stories, kinds and the heard count.", "part=ap:explore kind=passive owner=stories log=2.27.0"),
      R("Moments", null, "A section listing the wall's moments (owner 6.3).", "part=ap:explore owner=stories log=2.25.0"),
      R("Games · the order by audience", null, "A Games entry; games before tours for Fun.", "part=ap:explore st=later")
    ]),
    R("Today's city", "D.app.main.minimap.city", "The map's second view, a screen of its own: the search's map gains On the wall · Today's city. ¶ Moved from 2.6 › Wall mini-map (P20); its switch is drawn today in `g:10m`.", "part=ap:city owner=map kind=group", [
      R("Today's city", "D.app.main.minimap.city", "A second view · Off.", "part=ap:city owner=map log=2.28.0"),
      R("The city bar's profiles", null, "Passive, code over this row: Expert's street names and scale bar, Fun's big names, the filters, Calm's cut.", "part=ap:city owner=map kind=passive log=2.35.0"),
      R("The pins and the legend", null, "Passive: each place's pin carries the wall's condition badge (2.4 › Condition); the legend is drawn from that scale.", "part=ap:city owner=map kind=passive log=2.38.0"),
      R("Its layers", null, "Reference to 5.2 › Map layer looks.", "part=ap:city owner=map kind=ref to=5.2"),
      R("1650 plan", null, "Passive: the bar shows Tinoco's 1650 plan to Expert only (a fixed rule).", "part=ap:city owner=map kind=passive log=2.36.0")
    ]),
    R("What next?", "D.guide.teSec", "The panel that ends a tour or a route: its sections, each On · Off and ordered. ¶ Moved from 7.2 › The tour's end (P10); the Lab draws it in `s7end` (`guide/tour-end.js` TE_SECS).", "part=ap:whatnext owner=album kind=group", [
      R("Suggested questions", "D.guide.teSec.qs", "On · Off, its place in the panel.", "part=ap:whatnext"),
      R("Ask right away", "D.guide.teSec.ask", "On · Off, its place.", "part=ap:whatnext"),
      R("Explore nearby", "D.guide.teSec.near", "On · Off, its place.", "part=ap:whatnext"),
      R("Go see it", "D.guide.teSec.city", "On · Off, its place: the place's spot today, Directions, See it in Street View (a link).", "part=ap:whatnext owner=map log=2.28.0"),
      R("Small actions", "D.guide.teSec.act", "On · Off, its place.", "part=ap:whatnext"),
      R("The keepsakes", null, "Reference to Capture and share.", "part=ap:whatnext kind=ref to=1.3"),
      R("The opinion", null, "Reference to 1.7 › Ask for an opinion (five stars and a comment under the keepsakes).", "part=ap:whatnext kind=ref to=1.7")
    ]),
    R("Capture and share", "D.app.capture", "The postcard, the selfie with Azu, the visit card and the share sheet. An edit redraws the open keepsake.", "part=ap:capture owner=album kind=group", [
      R("Capture and share", "D.app.capture.on", "On · Off.", "part=ap:capture log=2.21.0"),
      R("Where it is offered", "D.app.capture", "At the route's end · Only in What next?.", "part=ap:capture log=2.21.0"),
      R("The postcard · The selfie composite", "D.app.capture", "Each On · Off.", "part=ap:capture log=2.21.0"),
      R("The frame", "D.app.capture", "A clean tile frame · the sticker frame (a design cell: Style · Mode).", "part=ap:capture log=2.21.0"),
      R("Fun's stickers and find count", "D.app.capture", "On · Off.", "part=ap:capture log=2.21.0"),
      R("The credit line", null, "Read only, fixed; its words in Aa.", "part=ap:capture kind=passive log=2.21.0"),
      R("The visit card", "D.app.capture.card", "Its rows: the time, the strip and the path as walked, the places seen, Fun's stamps, Expert's quiz score, the photo, To see in the city, Your stories.", "part=ap:capture log=2.21.0"),
      R("The postmark", null, "The wall's year on the postcard (data only so far).", "part=ap:capture st=later owner=time"),
      R("The postcard as a story", "D.app.capture.story", "On · Off: stickers, words and a finger brush before Share; its stickers and brushes read only.", "part=ap:capstory log=2.37.0"),
      R("A short clip", "D.app.capture.clip", "On · Off: Record ten seconds of the wall, the preview, Share (Unity: the native recorder).", "part=ap:clip log=2.37.0")
    ]),
    R("Album", "D.app.album", "The wall's places to find, in sets (on per style: a design cell).", "part=ap:album owner=album kind=group", [
      R("Album", "D.app.album", "On · Off, per style.", "part=ap:album"),
      R("Sticker when a place is found", "D.app.album", "Fun only; Expert has no stickers.", "part=ap:album"),
      R("Sets", null, "Passive, from the wall's sections (3.2): a set's places and finds; a set complete offers Hear the set's story.", "part=ap:album kind=passive"),
      R("Stamps · Route stamps", null, "Passive: a place's stamp, one automatic stamp per route.", "part=ap:album kind=passive"),
      R("Medals", null, "Reference to 6.2 › Medals.", "part=ap:album kind=ref to=6.2")
    ])
  ]),
  N("1.4", "Sound and haptics", { owner: "services", role: "[D]", lab: "1.4", sub: "haptics, UI sounds, the Cues and the audio mix",
    help: "A Cue is a named haptic plus a sound that a game, a card, a screen or an On-tap layout picks. ¶ Was \"feedback events\" (P7). UI sounds, the Cues and the audio mix were never designed in the Lab: they are decided in Unity's services block (M2).",
    data: ["D.card.fb", "D.app.cues"], unity: "AudioSource one-shots; native haptics",
    never: ["what plays at once (→ 1.5)", "the guide's music (→ 7.1.2)", "sounds on the wall (→ their Media here)", "which sound a card event plays (→ 4.1)", "messages to the museum (→ 1.7 Feedback)"],
    parts: [P("s4h", "Haptics"), P("ap:cues", "UI sounds, Cues and the mix", "st=later")] }, [
    R("Haptics", "D.card.fb.haptics", "On · Off: small vibrations on taps and moments; the visitor can turn them off in Settings.", "part=s4h"),
    R("Haptics' strength", "D.card.fb", "How strong.", "part=s4h"),
    R("UI sounds", "D.app.cues", "Named sounds, look assets.", "part=ap:cues st=later block=M2"),
    R("Cues", "D.app.cues", "A named Cue: its haptic and its sound (\"The mascot knocks\": the Double knock).", "part=ap:cues st=later block=M2"),
    R("The audio mix", "D.app.cues", "The app-wide ducking rule: the voice ducks the music and the sound of the place.", "part=ap:cues st=later block=M2")
  ]),
  N("1.5", "Policy", { owner: "services", role: "[R]", lab: "1.5", sub: "what plays at once, comfort on the wall, sound overlap, earbuds and the locked screen",
    help: "No lower owner on purpose: a wall may only be quieter, never louder (its quieter overrides are 3.1.1's).",
    data: ["D.app.effectPolicy", "D.app.policy"], unity: "EffectDirector, EffectGateRule",
    never: ["a wall's budget and quieter overrides (→ 3.1.1, 3.1.5)", "the mix (→ 1.4)", "the packs (→ 5.5)", "a tour's look of the rest of the wall (→ 7.2 In the world)"],
    parts: [P("pol:fx", "What plays at once"), P("pol:comfort", "Comfort"), P("s1c", "Sound")] }, [
    R("What plays at once", "D.app.effectPolicy", "Showcase moments at once, loops in view, the visitor gate (read only).", "part=pol:fx"),
    R("Comfort", "D.app.comfort", "A tour on the wall: Dead zone, Grace before Away (1 s), Tilt for Lowered (45°), Longest phone-up (45 s), Lowering the phone (Rest view · Pause the tour).", "part=pol:comfort"),
    R("Sound", "D.card.cardCfg", "Audio overlap (switch or queue), when earbuds disconnect, with the screen locked, the Android earbud check.", "part=s1c"),
    R("Device tier, battery saver, the budget rules", null, "Lower the phone, freeze the frame; measured on the phone (spike).", "part=pol:fx st=unity"),
    R("The second reviewer", null, "Off; On for institutions.", "part=pol:fx st=later block=after-the-pilot"),
    R("The pack tier budgets and the Wi-Fi rule", null, "Offer before the visit on Wi-Fi; Showcase streaming.", "part=pol:fx st=later block=M2"),
    R("Social switches and moderation", null, "For shared moments and visitor content (visitor content is never Media).", "part=pol:fx st=later block=after-the-pilot")
  ]),
  N("1.6", "On every wall", { owner: "services", role: "[I]", lab: "1.6", status: "later", block: "after the pilot",
    sub: "app-level media and the media several walls share", help: "With one wall, everything stays in the wall's Media; this node opens when a second wall arrives.",
    data: ["app.json"], unity: "EffectUse at App scope",
    parts: [P("ap:everywall", "On every wall", "st=later")] }, [
    R("App-level Media here", null, "Uses that play on every wall.", "part=ap:everywall st=later"),
    R("App media", null, "The home of media several walls share.", "part=ap:everywall st=later"),
    R("Cross-wall routes", null, "A read-only list; edited in 6.1.", "part=ap:everywall st=later kind=view")
  ]),
  N("1.7", "Feedback", { owner: "feedback", role: "[D]", lab: "1.7", sub: "what the visitor tells the museum and what the app measures: corrections, the opinion, study mode, consent, metrics, experiments",
    help: "One event schema (id, session, event, feature, audience, look, depth, language, variant, study, app). Nothing is measured before the visitor's Yes.",
    data: ["D.app.feedback", "P.fb"], unity: "FeedbackSettings, FeedbackOutbox (Web3Forms; Unity Analytics; the study sheet by Apps Script), ConsentView, ExperimentRule, MetricsLogger",
    never: ["a place's Learn more links (→ 3.3.6)", "the Cues' haptics and sounds (→ 1.4)"],
    parts: [P("ap:feedback", "Feedback")] }, [
    R("Where messages go", "D.app.feedback.endpoint", "The form service and its form's name (Unity: Web3Forms, to the museum's email).", "part=ap:feedback"),
    R("Suggest a correction · Add something", "D.app.feedback.content", "On · Off: every card's foot; a correction picks its block, then the field, the text now and the text proposed, the language and the app's version. Read by a person, applied by hand.", "part=ap:feedback"),
    R("Ask for an opinion", "D.app.feedback.ask", "At a tour's or a route's end · At a route's end only · Never: five stars and a comment under What next?'s keepsakes, once a visit.", "part=ap:feedback"),
    R("Study mode", "D.app.feedback.study", "Off · On, with SUS and UEQ-S after the stars (their words the standard's, never edited).", "part=ap:feedback"),
    R("Compared (the experiments)", "D.app.feedback.experiments", "An accordion: How places show (Markers · Outlines), Depth (Quick · Normal), The style (Premium · Playful); each Off · On; one option a visitor, from the anonymous id, kept for the visit, logged on every event.", "part=ap:feedback"),
    R("Automatic metrics", "D.app.feedback.metrics", "On, after consent (the default) · Off (a wall with no analytics account).", "part=ap:feedback"),
    R("The event's fields", null, "Read only: the one schema.", "part=ap:feedback flag=DEV kind=passive"),
    R("The consent's words", "D.words.tx", "Aa.", "part=ap:feedback kind=words"),
    R("The live log", "LAB", "The outbox, Export JSON, the sheet's CSV.", "part=ap:feedback flag=LAB")
  ]),
  N("1.8", "Together", { owner: "phones", role: "[R]", lab: null, sub: "several phones on one wall: shared play, its roles and its words",
    help: "Several phones on one wall: one leads, the others follow or explore. ¶ New node (P8): Shared play is app data (D.app.shared) and its own domain, moved from 6.0. The preview bar's Add a phone stays an Editor tool.",
    data: ["D.app.shared"], unity: "SharedSession (real networking), roles as a field on the messages",
    parts: [P("exp:sharedplay", "Shared play", "was=6.0")] }, [
    R("Shared play", "D.app.shared.on", "On · Off (Off by default).", "part=exp:sharedplay log=2.29.0"),
    R("Roles", "D.app.shared.roles", "Off · A guide and followers: the Guide (a teacher's tablet) leads the years, scenes, shows and the route; a follower Follows or Explores, and Back to the guide re-joins; the big screen is a follower with no camera.", "part=exp:sharedplay log=2.37.0"),
    R("Its join words", "D.words.tx", "Aa.", "part=exp:sharedplay kind=words log=2.29.0"),
    R("The late joiner", null, "Passive: \"You joined at stop 4: hear the first 3 on the bench?\".", "part=exp:sharedplay kind=passive log=2.29.0"),
    R("A moment shared by several phones", null, "A moment started on one phone plays on the others.", "part=exp:sharedplay st=later owner=stories")
  ])
]);

/* ===== 2 · Marker Config ===== */
TAB({ id: "global", number: "2", name: "Marker Config", labTab: "global", cls: "g", owner: "wall",
  line: "How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall.",
  help: "It also holds how a visitor finds the markers: search, filters and the minimap (2.6). Unity's existing Global Scene sections become these nodes' rows, never drawn beside them." }, [
  N("2.1", "Categories", { owner: "wall", role: "[D]", lab: "2.1", sub: "the category table: words, colour, symbol",
    help: "Categories are what a place is; the interests are 8.2's (kind Interest). ¶ Unity's Marker › Category Symbols section becomes these rows, never drawn beside them (P14).",
    data: ["D.wall.cats", "category_styles"], unity: "Marker › Category Symbols (MarkerDesign.cs), DefaultCategoryStyles",
    never: ["a POI's category (→ 3.3.1)", "the symbol files (→ 2.4 Symbols)", "the interests (→ 8.2)"],
    parts: [P("cat:table", "The categories", "lab=cat:table,g:1")] }, [
    R("Each category", "D.wall.cats", "Its label (every language), colour and symbol pick; its use count includes the places that have it as Also.", "part=cat:table kind=list"),
    R("Each category's keywords", "D.wall.cats", "The search's extra words for a category.", "part=cat:table st=later")
  ]),
  N("2.2", "Hierarchy Levels", { owner: "wall", role: "[D]", lab: "2.2", sub: "what shows at each level of the wall, and the looks each level picks",
    help: "Each level's picks override the wall's defaults (2.4); a POI's override the level's. Which places show at each depth is 1.1 › Depth › Places.",
    data: ["D.wall.levels", "hierarchy_levels"], unity: "Hierarchy Levels (GlobalScene.cs); its Aa button → Label style",
    parts: [P("g:6", "Hierarchy Levels", "st=unity"), P("lv:looks", "The wall's levels")] }, [
    R("Unity's Hierarchy Levels section", "hierarchy_levels", "Layers, picks and each level's own declared values: size, show label, label style, marker effect picks, spin ring, reveal delay and duration, facing, keywords.", "part=g:6 st=unity"),
    R("Each level", "D.wall.levels", "Its Name (every language), Priority (Hub 1, Landmark 2, Detail 3), its layers and picks (point, region, tag, model, On-tap); a passive Used for line.", "part=lv:looks kind=list"),
    R("+ Add a level · Remove", "D.wall.levels", "A new level goes last with the next Priority; a removed level's places fall back to the last level; one Undo step each.", "part=lv:looks kind=action")
  ]),
  N("2.3", "Labels and tags", { owner: "wall", role: "[D]", lab: "2.3", sub: "the marker label looks and the tag looks",
    help: "Who picks a label look: a point look names one, a level's Label style overrides it, a POI's pick overrides the level's.",
    data: ["label_*", "D.wall.labelNumbers"], unity: "LabelsAndFonts.cs; tag looks new",
    parts: [P("g:0", "Labels, Text & Fonts", "st=unity"), P("tag:playing", "Playing"), P("lb:numbers", "Numbers on the places")] }, [
    R("The marker label looks", "label_*", "Shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position.", "part=g:0 st=unity"),
    R("The tag looks", null, "One family: label, chip, card, immersive, panel; a level's tag layer uses one at rest, an On-tap layout picks one on tap.", "part=g:0 st=later block=M3"),
    R("Playing", "D.effects.looks", "Each tag look as the tour balloon on the wall.", "part=tag:playing"),
    R("Numbers on the places", "D.wall.labelNumbers", "Off · On: each place's name on the wall starts with its number, the same as Today's city's pins.", "part=lb:numbers log=2.37.0")
  ]),
  N("2.4", "Markers", { owner: "wall", role: "[D]", lab: "2.4", sub: "the marker looks, the condition scale and the marker's time",
    help: "The wall's default picks are design cells (Style · Mode). ¶ Unity's Badge and Outline sections become the Condition scale's rows; its Marker effects section becomes the marker effect looks (P14).",
    data: ["D.effects.looks", "D.effects.picks", "D.wall.conditions", "effect_defaults", "badge_categories", "outline_levels"],
    unity: "MarkerDesign.cs, Effects.cs; SpriteKeyLibrary (IconLibrary.asset); MarkerSymbolTexturePostprocessor.cs",
    never: ["a POI's pick (→ 3.3.3)", "a level's pick (→ 2.2)", "label looks (→ 2.3)", "what appears around a tapped marker (→ 1.3 On tap)", "media looks on the wall (→ 5.2)"],
    parts: [P("mk:looks", "Marker looks", "lab=mk:looks,g:5"), P("cond:table", "Condition", "lab=cond:table,g:3,g:4"), P("mk:time", "Through time", "owner=time")] }, [
    R("Marker looks", "D.effects.looks", "Point, region and marker effect looks (pulse, ripples, halo, beacon), intro, idle, how the marker reacts to a tap; each named, based on a framework look, Used by N. ¶ The Lab's look \"Classic\" is named Pin (P16).", "part=mk:looks kind=list"),
    R("The wall's default picks", "D.effects.picks", "Point, region, label, tag, On-tap layout, marker effects on: design cells (Style · Mode).", "part=mk:looks"),
    R("Condition", "D.wall.conditions", "The one scale: each step's words, order, outline (level and line style), badge symbol and colour; read by the marker's ring and badge, the card's Status and Compare Points, and Today's city's pins and legend.", "part=cond:table kind=list"),
    R("Through time", "D.wall.markerTime", "One mode per wall: Before it was built (Hide · Ghost · Always shown); Once it is gone (Hollow · Faded); Its year by the name (Short \"–1755\" · Full \"until 1755\" · On focus).", "part=mk:time owner=time log=2.22.0"),
    R("A region look's media fill", null, "Fit, opacity, plays.", "part=mk:looks st=later"),
    R("The wall's default label and tag picks", null, "Beside the marker picks.", "part=mk:looks st=later"),
    R("Symbols", null, "The wall's symbol set and the outline ring sprites (MarkerAssets/), a one-POI symbol (Used by 1), the framework's symbols read only.", "part=mk:looks st=unity")
  ]),
  N("2.5", "Orientation · LOD · Zoom · Displacement", { owner: "wall", role: "[D]", lab: "2.5", status: "unity", sub: "how markers face, thin out, zoom and make room",
    help: "Unity's existing sections, kept as they are (the Lab draws them locked).",
    data: ["orientation_settings", "lod_settings", "zoom_settings", "displacement_settings"], unity: "Orientation.cs, LodZoom.cs, Displacement.cs",
    parts: [P("g:2", "Orientation", "st=unity"), P("g:7", "LOD", "st=unity"), P("g:8", "Zoom", "st=unity"), P("g:9", "Displacement", "st=unity")] }, [
    R("Orientation", "orientation_settings", "How markers, labels and badges face the camera.", "part=g:2 st=unity"),
    R("LOD", "lod_settings", "How much detail shows with the distance.", "part=g:7 st=unity"),
    R("Zoom", "zoom_settings", "Range and gestures; the markers follow the zoom.", "part=g:8 st=unity"),
    R("Displacement", "displacement_settings", "How labels make room for each other: algorithm, who gives way, overlap, max move, leader lines.", "part=g:9 st=unity")
  ]),
  N("2.6", "Select, Filter & Search", { owner: "routes", role: "[D]", lab: "2.6", sub: "selection, search, filters, results, minimap, voice, keyword fields",
    help: "Its finding parts write the app's main screen (D.app.main): they are drawn here because they find this wall's markers. Today's city is a screen of its own (1.3). ¶ P24, P20.",
    data: ["D.app.main", "select_filter_search", "search_fields", "D.wall.topicRank"], unity: "SearchFilter.cs; TileStories.Find (WallLoupe, LoupePlan, FacetFilterRule)",
    never: ["the main screen's other parts (→ 1.3 Main AR)", "synonym groups (→ 8.2)", "a POI's keywords (→ 3.3.1)", "the answers to questions (→ 7.5)", "Today's city (→ 1.3)"],
    parts: [P("g:10", "Select, Filter & Search", "lab=g:10 st=unity"), P("g:10s", "Search box"), P("g:10f", "Filters button"), P("g:10m", "Wall mini-map"), P("mk:rank", "Markers by the visit's interest")] }, [
    R("Unity's Select, Filter & Search section", "select_filter_search", "Selection, matching, typo tolerance, facets and dimming, results and views, keyword fields; Synonym Groups → 8.2.", "part=g:10 st=unity"),
    R("Search box", "D.app.main", "Search (at the top · off), Near …; Suggestions (On · Off); What it finds (Places · Places and sections · Everything, the default: a running game hides its answers and offers its hint row); Recent searches (On · Off); Filters (Categories and sections · Categories · Sections · Off); The map (On · Off); Voice (Fills the field, the default · Opens Ask · Off); its words (Aa).", "part=g:10s"),
    R("The search box's declarations", null, "Passive: at most 5 results (4 at text L), Ask last, one typo from 5 letters, near you first; the strip and the loupe (160 pt, 200 at text L); every place can be found and tapped in the loupe.", "part=g:10s kind=passive"),
    R("Filters button", "D.app.main", "Filter button (it opens the search on its chips); the facets: categories, sections, interests, the 1755 fate.", "part=g:10f"),
    R("Era filter", null, "Expert: filter by era (proposed, data only).", "part=g:10f st=later owner=time"),
    R("Wall mini-map", "D.app.main.minimap", "When and where; Places on the map.", "part=g:10m"),
    R("Minimap: size, projection, bounds", null, "The mini-map's geometry.", "part=g:10m st=later"),
    R("Today's city", null, "Reference to 1.3 › Today's city (its switch lives there).", "part=g:10m kind=ref to=1.3"),
    R("Voice indicator", null, "The listening indicator.", "part=g:10s st=later"),
    R("Markers by the visit's interest", "D.wall.topicRank", "On · Off: while an interest route plays or a search filter is on, its places' markers grow (1.3x) and the rest shrink (0.8x). ¶ The Lab's label says \"topic\" (P6).", "part=mk:rank log=2.37.0")
  ])
]);

/* ===== 3 · Places ===== */
TAB({ id: "places", number: "3", name: "Places", labTab: "places", cls: "s", owner: "wall",
  line: "The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library.",
  help: "Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows." }, [
  N("3.1", "The wall", { owner: "wall", role: "[I]", lab: "3.1", sub: "the wall's own: identity and theme, tracking, standing, time, on the wall, questions",
    help: "The wall's item opens on its sections 3.1.1-3.1.6, collapsed. ¶ Split into numbered sections like a POI (P4).",
    list: { heading: "The wall", items: "places:wall", counts: ["wall", "walls"] }, data: ["D.wall"], unity: "WallConfigData, ImmersalWallTracker" }, [], [
    N("3.1.1", "Identity and theme", { owner: "wall", role: "[I]", lab: "3.1", sub: "name and config, its media, its theme over the app's default, rights, sources, a kit",
      help: "The wall's own theme: the app's default, or this wall's own pick, one cell at a time. ¶ D23 in the cell model (§1.4).",
      data: ["D.wall", "D.wall.theme"], unity: "WallConfigData (wall_name, immersal_map_id have no Editor row today)",
      parts: [P("s1m", "Media"), P("wall:theme", "Theme")] }, [
      R("Name and config", "D.wall", "The wall's name (every language) and its config file.", "part=s1m st=later block=M3"),
      R("Media", "D.wall", "Where the wall's media files live (`media/_wall/`, the wall's own stock).", "part=s1m"),
      R("Theme", "D.wall.theme", "This wall uses the app's default, or its own pick of each closed choice (style, mode, accent, roundness, Block cards, density, Control edges, Shadows, glass, motion level): the wall's cells; a cell the wall has not set follows the app.", "part=wall:theme"),
      R("Quieter overrides", null, "Quiet hours: a wall may only be quieter than 1.5.", "part=s1m st=later block=M3"),
      R("Rights and permissions", null, "Artwork licence, scanning permission.", "part=s1m st=later block=after-the-pilot"),
      R("Sources", null, "The wall's general bibliography (each record's sources are its own).", "part=s1m st=later block=after-the-pilot"),
      R("Start from a kit", null, "Applies a Wall Kit (5.4); Compare with the kit.", "part=s1m st=later block=after-the-pilot")
    ]),
    N("3.1.2", "Tracking", { owner: "map", role: "[I]", lab: "3.1", sub: "the wall's scale and its place in the world, beside the Immersal map",
      help: "The georeference is one record per wall, derived when the Immersal map is geo-aligned. A new fit re-bakes the map layers in one Undo step.",
      data: ["D.wall.plane", "D.wall.geo"], unity: "WallGeoreference, GeoWarp, GeoMapPicker, GeoSnap, WikidataProposer, PointProposer", tool: "Scene view (control points' handles)",
      parts: [P("wall:scale", "The wall's scale"), P("wall:geo", "Georeference")] }, [
      R("The wall's scale", "D.wall.plane", "Not verified · Verified, and its length in metres (passive); the routes' walks and the pointer's distance read it.", "part=wall:scale owner=wall"),
      R("The Immersal map, reference photo, QR code, fine-lock photos", "immersal_map_id", "Per panel, with light and review date; never shown to visitors.", "part=wall:scale st=unity owner=wall"),
      R("The measured alignment error and field-test results", null, "Read only, from the tracking spike.", "part=wall:scale st=unity owner=wall"),
      R("The site · Facing · Facing verified", "D.wall.geo", "The museum's site and the compass direction a visitor looks in when facing the tiles; directions show only once Facing is verified.", "part=wall:geo log=2.23.0"),
      R("The control points", "D.wall.geo.points", "An accordion: each Confirm · Off, its error in metres and in tiles, its handle on the wall; Pick on the map (snapped to a building's corner or a street's line, Alt free; the arrows nudge a metre, Shift 10 m; one Undo step a pick or a burst).", "part=wall:geo log=2.36.0"),
      R("The fit", null, "Passive: \"Median 31 m · 90 % under 48 m · worst: …\"; one straight stretch a section, joined (the 22 m panel's piecewise scale).", "part=wall:geo kind=passive log=2.23.0"),
      R("Proposals", "D.wall.geo.refused", "Wikidata's items by a place's name and the point proposer's (the painting's ends and its river line each quarter, with today's shore), each Accept · Refuse; a refused one is kept.", "part=wall:geo log=2.36.0"),
      R("The sections · The old plans", null, "Passive: each section's scale and eye; each old plan's points, fit and reach.", "part=wall:geo kind=passive log=2.36.0"),
      R("You are here · The way to the places", null, "Passive: the museum's spot from the wall's site, never GPS; \"Facing not verified: directions hidden\".", "part=wall:geo kind=passive log=2.28.0"),
      R("All of Lisbon around you", "D.wall.geo.ring", "On · Off: with Today's city on the wall and Facing verified, the main places at the screen's edge where their arrows point (never at Calm nor at text L).", "part=wall:geo log=2.34.0")
    ]),
    N("3.1.3", "Standing", { owner: "wall", role: "[I]", lab: "3.1", sub: "where the visitor stands: safe standing spots, the spot to watch the show, the leash",
      help: "The safe standing spots are defined here; a section (3.2) and a show (6.3) refer to them. The guide says where to stand as a lead-in before the tour's first words (the pill is its caption). ¶ One vocabulary for standing spots (P5). Merge plan item 231 proposed Safe standing spots under 3.1 › Tracking; with 3.1 split (P4) they sit here, and the floor plan reads 3.1.2's scale.",
      data: ["D.wall.spots", "D.wall.tooCloseM", "D.wall.showSpot", "D.wall.leashM", "D.wall.standM"],
      unity: "StandingSpot on the floor plan (from the tracking spike), StandingSpotRule, StandHereHint, StepBackHint", tool: "Scene view (the floor plan)",
      parts: [P("wall:spots", "Safe standing spots"), P("wall:leash", "The leash")] }, [
      R("Safe standing spots", "D.wall.spots", "The floor plan from above (the wall, its places, each spot's reach as a wedge, Too close as a band); Every place reached (passive); each spot in place: Its name, Along the wall, From the wall, Its reach (from, to); + Add a spot (the widest stretch no spot reaches) and Remove, one Undo step each.", "part=wall:spots log=2.39.0"),
      R("Too close", "D.wall.tooCloseM", "1 m: nearer, the pill says A step back until the visitor is 0.2 m past it (never during the show's good spot).", "part=wall:spots log=2.39.0"),
      R("Standing spot", "D.wall.standM", "The tour's standing distance.", "part=wall:leash"),
      R("A spot to watch the show", "D.wall.showSpot", "Along the wall and from the wall: while the finale is a show, a tour ends there and the good-spot guide starts from it.", "part=wall:leash log=2.21.0"),
      R("The leash", "D.wall.leashM", "How far the tour balloon follows the phone, shown as \"1.2 m ≈ 25°\".", "part=wall:leash")
    ]),
    N("3.1.4", "The wall's time", { owner: "time", role: "[I]", lab: "3.1", sub: "the wall's axes and their stops, highlights, the day, the rules, the time loupe",
      help: "One clock per wall, written only through one setter; every surface reads it. The time control offers the stops. ¶ Time is one of the domains, and a findable node (P4; editor.md §8 #2).",
      data: ["D.wall.time", "D.wall.dateSounds", "D.wall.daySounds"], unity: "WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeState, DayAxis, DayLook, TimeLoupe, SectionAudio",
      parts: [P("wall:time", "The wall's time")] }, [
      R("The axes", "D.wall.time.axes", "Through the years and The day, each a foldout with Home and the Automatic proposals (from the places' Built years, the media's Depicts and the Timeline blocks' dates; Accept · Hide).", "part=wall:time log=2.22.0"),
      R("The stops", "D.wall.time.axes", "An accordion: Date, It is, Name, Fun's words, Importance; ▶ moves the wall's time; a Years stop's Fun's picture.", "part=wall:time log=2.31.0"),
      R("Highlights", "D.wall.time.axes", "Each: name, Fun's words, span, its zoom (from, to, Hours · Days), its stops (each its hour, \"its picture\", its life); ▶ opens its zoom ruler; + Add a highlight. Its telling is 6.3's journey.", "part=wall:time log=2.32.0"),
      R("The day", "D.wall.time.axes", "Opens and Closes (whole hours), Offer it at the real hour (Offer · Off), each stop's Its look (As painted · Dawn · Dusk · Night) and Its bell (every language, optional).", "part=wall:time log=2.33.0"),
      R("The year's sounds", "D.wall.dateSounds", "Per marked date (13 June, Christmas): its sound (None · a sound record) and its volume; ▶ the phone on that date.", "part=wall:time log=2.32.0"),
      R("The day's beds", "D.wall.daySounds", "Per Day stop with a bed (Dawn: dawn birds; Night: the night watchman): its sound and its volume; the watchman's now-and-then is a fixed rule.", "part=wall:time log=2.35.0"),
      R("Rules", "D.wall.time.rules", "Home after a pause (Never · 10 min · 30 min, the default · 1 hour); One control on screen (passive: the time control and Today's city never open together).", "part=wall:time log=2.31.0"),
      R("The time loupe", "D.wall.time.loupe", "On · Off, Opens on (a stop), Look (Clear glass · Magnifier), At Calm (Off by default), What changed (passive).", "part=wall:time log=2.29.0"),
      R("Games through time", null, "Passive: Guess the year and Which came first? and who they are shown to (Edit in 6.2 ›), Ask through time (Ask's set_time), the postcard's stamp.", "part=wall:time kind=passive log=2.30.0")
    ]),
    N("3.1.5", "On the wall", { owner: "wall", role: "[I]", lab: "3.1", sub: "the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the river, the budget",
      help: "Every use is edited on its target. The budget counts the wall's uses (25, approved for the demo wall; a scene counted alone; the map uses as one group).",
      data: ["D.wall.mediaHere", "D.wall.budget", "D.wall.captions", "D.wall.underRiver"], unity: "EffectUse; WallMoment (Timeline) for a scene's acts", tool: "Timeline (a scene's acts)",
      parts: [P("wall:onwall", "On the wall"), P("wall:captions", "Caption anchors"), P("wall:underriver", "Under the river (Fun)"), P("wall:all", "Everything on this wall")] }, [
      R("Its Media here", "D.wall.mediaHere", "Each use: its look, intensity, placement, cue (Time and date: When, At a zoom's moment), links, Points at the content.", "part=wall:onwall kind=list"),
      R("A scene", "D.wall.mediaHere", "Told at, Scope (Wall · Region), Length per depth, Sensitive notice, Minimum age, Haptics under Reduce Motion, The offer, The quiet line, The rebuilding line, Mood (read only), Its record, each Part with its forms; For this visit (read only); six Sound rows; The fall plays · Plays now; The cracks play · Cracks now.", "part=wall:onwall"),
      R("The scene's acts", "D.wall.mediaHere", "Each act: its length per depth, its line (Fun · Expert), Calm's still, its media record (Edit ›); Act 3 · the new grid (On · Off); Act 4 · Today shows (photo · today's city · both); then The time slider (its four stops).", "part=wall:onwall owner=stories log=2.28.0"),
      R("The map uses", "D.wall.mediaHere", "Today's streets, Today's shore, Where they stand today, the Baixa from the painter's eye, Tinoco's plan of 1650 draped (cue Button; Expert only): counted as one group in the budget. Their look picks are design cells: Playful picks the chalk looks (5.2).", "part=wall:onwall owner=map log=2.36.0"),
      R("Caption anchors", "D.wall.captions", "An accordion: each printed caption's place and spot (the Lab's two are stand-ins).", "part=wall:captions log=2.37.0"),
      R("Under the river (Fun)", "D.wall.underRiver", "On · Off: pointing the phone down past the river line opens the water.", "part=wall:underriver log=2.37.0"),
      R("Budget", "D.wall.budget", "The value and its meter.", "part=wall:onwall"),
      R("Everything on this wall", null, "A view: every use, its cost against the budget.", "part=wall:all kind=view")
    ]),
    N("3.1.6", "Questions", { owner: "play", role: "[I]", lab: "3.1", sub: "the bank of questions about several places",
      help: "Read by the quiz rally, Guess the year and Knowledge Check blocks. One question record with its Kind (one WallQuestion), the place's own questions included (3.3.7).",
      data: ["D.wall.questions"], unity: "WallQuestion (one record, its Kind)", parts: [P("wall:questions", "Questions")] }, [
      R("Each question", "D.wall.questions", "In place: its answer (a place or a section), its choices, its explanation, Fun · Expert, every language, Shown.", "part=wall:questions kind=list"),
      R("Kind Where today", "D.wall.questions", "Its answers are today's spots: Its spots (each spot's name in every language and its picker) and + Add a spot (named after the nearest named place).", "part=wall:questions owner=map log=2.36.0"),
      R("Kind Year", "D.wall.questions", "The question, It shows, The explanation, Shown: Guess the year asks it.", "part=wall:questions owner=time log=2.29.0")
    ])
  ]),
  N("3.2", "A zone", { owner: "wall", role: "[I]", lab: "3.2", sub: "a shape with no card: a section of the wall or a find",
    help: "Opening a zone makes it current; while 3.2 is open the phone's wall draws the sections. The list's action Cut into N sections sits on the Zones heading. ¶ Moved from 3.1 (P5).",
    list: { heading: "Zones", items: "places:zones", counts: ["zone", "zones"] }, data: ["D.wall.zones"], unity: "WallZone, WallSection", tool: "Scene view or Splines (a zone's shape)",
    parts: [P("wall:sections", "The wall's sections", "was=3.1"), P("pl:zones", "A zone")] }, [
    R("Cut into N sections", "D.wall.zones", "The list's action: one Undo step; each section's story kept by its number; the real wall's count shown passively.", "part=wall:sections kind=action"),
    R("A section", "D.wall.zones", "Name, Its right edge, Its standing spot (a pick of 3.1.3's safe spots), The set's story, its set (passive).", "part=pl:zones kind=group", [
      R("Its sound", "D.wall.zones", "A sound record and When (Always · By day · At night).", "part=pl:zones log=2.26.0")
    ]),
    R("A find", "D.wall.zones", "Name, shape (a box for now), the find tag, Motif (8.2), A repeated pattern, Reader line (\"For the grown-up\"). Its words are 6.2's, stored on its first zone.", "part=pl:zones"),
    R("Other shapes", null, "A line or a point, drawn with handles on the wall.", "part=pl:zones st=later block=M3"),
    R("Its Media · On the wall", null, "A zone's own media and its Media here.", "part=pl:zones st=later block=after-the-pilot")
  ]),
  N("3.3", "A POI", { owner: "wall", role: "[I]", lab: "3.3", sub: "one place: its identity, position, marker look, media, on the wall, card and guide script",
    help: "The POIs list holds only points with a card; a point with no card is a zone. A POI opens on its sections 3.3.1-3.3.7, collapsed.",
    list: { heading: "POIs", items: "places:pois", counts: ["POI", "POIs"] }, data: ["D.wall.pois", "pois[]"] }, [], [
    N("3.3.1", "Identity", { owner: "wall", role: "[I]", lab: "3.3.1", sub: "what the place is, its facts, its interests and its linked places",
      help: "Its Interests row holds the roll-up from its blocks plus its own picks. ¶ The old 3.3.10 Lenses folded in (P6).",
      data: ["D.wall.pois", "D.poi.solemn"], unity: "Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords",
      never: ["the tables (→ 2.1, 2.2, 2.4)", "its marker's look (→ 3.3.3)"],
      parts: [P("m3:solemn", "Solemn point", "lab=m3"), P("pl:cats", "What it is"), P("pl:keywords", "Keywords"), P("tags:place", "Shown"), P("pl:facts", "Its facts", "lab=pl:facts,m5"), P("pl:links", "Linked places")] }, [
      R("Solemn point", "D.poi.solemn", "A solemn place: the guide's manner and the wall's play quiet down there.", "part=m3:solemn"),
      R("Name and summary", "pois[].name", "In every language.", "part=pl:cats st=later block=M3"),
      R("What it is", "D.wall.pois", "Category and Also (up to 2, one Undo step each), Level, Condition, Built.", "part=pl:cats"),
      R("Today", "D.wall.pois.today", "Where it stands today (Pick on the map · Pick on the wall · Confirm the nearest open-data feature · Same as painted; Standing · In part · Gone) and Its name today.", "part=pl:cats owner=map log=2.36.0"),
      R("Lost in", "D.wall.pois", "Beside Built; proposed from the scene's year when Today is Gone, with a read-only presence line.", "part=pl:cats owner=time log=2.22.0"),
      R("Keywords", "D.wall.pois.keywords", "Every language; the search reads them with 8.2's synonym groups.", "part=pl:keywords"),
      R("Shown", "D.wall.pois.tags", "The place's tags: its audiences and Never (its importance is its level's rank).", "part=tags:place log=2.3.15"),
      R("Its facts", "D.wall.pois.facts", "People (each with a role), Style, Function, Motifs: pickers from 8.2.", "part=pl:facts"),
      R("Interests", "D.wall.pois.facts", "The roll-up of its blocks' interests plus its own picks (8.2, kind Interest).", "part=pl:facts"),
      R("Linked places", "D.wall.pois.links", "The author's links and the code's top 3 proposals, each with its reason and strength: Confirm · Edit the why · Hide; n more, weaker; + Link a place.", "part=pl:links"),
      R("Readiness", null, "Ready · Coming soon.", "part=pl:cats st=later block=M3"),
      R("Takes part", null, "In search, the minimap and pointers.", "part=pl:cats st=later block=M3")
    ]),
    N("3.3.2", "Position and shape", { owner: "wall", role: "[I]", lab: "3.3.2", sub: "position, facing, the Verified lock, region shapes, its painted spot",
      help: "Drawn with handles in the Scene view.", data: ["poi.position", "poi.world.shapes"], unity: "Position (PositionTabs.cs), MarkerSceneEdit.cs", tool: "Scene view",
      parts: [P("pl:shapes", "Shapes"), P("pl:geo", "Its painted spot", "owner=map")] }, [
      R("Position and facing", "poi.position", "Moved and turned in the Scene view.", "part=pl:shapes st=unity"),
      R("The Verified lock", "poi.position", "Locks a verified position.", "part=pl:shapes st=unity"),
      R("Region shapes and knots", "poi.world.shapes", "Each shape of the place.", "part=pl:shapes"),
      R("Its painted spot", null, "Read only, from the georeference, with its drift from today's spot.", "part=pl:geo owner=map kind=passive log=2.23.0")
    ]),
    N("3.3.3", "Marker look", { owner: "wall", role: "[I]", lab: "3.3.3", sub: "its picks: layers, point, region and label looks, badge, symbol, On-tap layout",
      help: "Picks only, plus declared properties; values stay at 2.3 and 2.4.", data: ["poi.world.point_style", "on_tap.tap_layout", "badge_category", "has_custom_symbol"],
      unity: "Marker Style › Use Custom Symbol; Badge Style", parts: [P("pl:look", "Marker look")] }, [
      R("Layers · point look · region look per shape", "poi.world", "Over its level's.", "part=pl:look"),
      R("On-tap layout", "on_tap.tap_layout", "Default: its level's.", "part=pl:look"),
      R("Label look", null, "A pick of 2.3's label looks.", "part=pl:look st=later block=M3"),
      R("Badge category and custom symbol", "badge_category", "A pick from 2.4's symbols.", "part=pl:look st=unity")
    ]),
    N("3.3.4", "Media", { owner: "card", role: "[V]", lab: "3.3.4", sub: "this place's media, each a link to the block that shows it, each file with its record",
      help: "A view: it edits nothing of its own. Each record's home is 5.1; each block's media is edited in its block (3.3.6). ¶ P21.",
      data: ["D.media", "D.library.components"], unity: "the Media Library window", parts: [P("pl:mediarefs", "The place's media"), P("pl:make", "+ Make media", "owner=services")] }, [
      R("The place's media", null, "Each media block a link to its foldout on 3.3.6.", "part=pl:mediarefs kind=view"),
      R("+ Make media", null, "The flow in one foldout: kind, source and generator (Code look · Stock · Upload · Blender · Capture · Generate), the quote line, Generate → a job card, Add the files → Draft takes.", "part=pl:make kind=action"),
      R("Add · Move up", null, "Move a component up to the wall when a second place uses it (one Undo step, offered, never automatic).", "part=pl:mediarefs st=later block=after-the-pilot")
    ]),
    N("3.3.5", "On the wall", { owner: "wall", role: "[I]", lab: "3.3.5", sub: "this place's Media here on the wall",
      help: "Each use's placement is drawn in the Scene view.", data: ["D.wall.mediaHere"], unity: "EffectUse", tool: "Scene view (placement)",
      parts: [P("pl:onwall", "On the wall")] }, [
      R("Each use", "D.wall.mediaHere", "The look it picks, intensity, placement (anchor shape, offset, corners), cue, links.", "part=pl:onwall kind=list"),
      R("Its cue Time and date", "D.wall.mediaHere", "When (from, to) and At a zoom's moment (Any · each highlight's zoom stop).", "part=pl:onwall owner=time log=2.32.0"),
      R("Points at the content", "D.wall.mediaHere", "Yes · No: Expert plays only those in a tour.", "part=pl:onwall"),
      R("Plays · Make media for this use", null, "A passive Plays line and the make flow inline.", "part=pl:onwall")
    ]),
    N("3.3.6", "Card", { owner: "card", role: "[I]", lab: "3.3.7", was: "3.3.7", sub: "its sections, its blocks in order and each block's content",
      help: "One foldout per block, its content in place. Each block's and row's words are cells (Language · Audience); what shows is its tags (importance, Never, audiences), never a cell.",
      data: ["D.poi.card", "D.poi.story", "D.poi.hero", "place.learnMore", "pois[].card", "BlockInstanceData"],
      unity: "Card Content, CardStarter.cs, ComposedBlock.cs, ElementPreview.cs, ElementRowEditor.cs; LearnMoreBlockView",
      never: ["kinds' defaults and card-part looks (→ 4.3, 4.4)", "media looks (→ 5.2)", "templates (→ 4.5)", "a file's caption, credit, licence (→ 5.1)", "questions (→ 3.3.7, 3.1.6)"],
      parts: [P("m0", "Sections and starter"), P("mcard", "The blocks"), P("pl:stories", "Its Stories section", "owner=stories"), P("pl:learnmore", "Learn more", "owner=feedback")] }, [
      R("Sections hidden on this card · Card starter", "D.poi.card", "Apply a starter (4.5); copied, then its own.", "part=m0"),
      R("The blocks", "D.poi.card", "In order, each a foldout: its content first, its picks and declared properties (variant, display, emphasis, Component Overrides, Row options, row motion and tap).", "part=mcard kind=list"),
      R("+ Add block", "D.poi.card", "Offers every kind but the Header.", "part=mcard kind=action log=2.38.0"),
      R("A block's importance", "D.poi.card.tags", "On each block's collapsed row: 1-10 in the three groups' colours, Never after them; a block's Tell me more importance in its foldout.", "part=mcard"),
      R("A block's audiences · Interests · Facts", "D.poi.card.tags", "Its audiences; the wall's interests it is about; the people and styles its words name (a draft accepted in place).", "part=mcard"),
      R("A block's and a story row's When", "D.poi.card", "Beside Shown and Interests; proposed from the years in its words.", "part=mcard owner=time log=2.22.0"),
      R("Media here cells", "D.poi.card", "Each media cell and its links (Show it on the wall, On by default).", "part=mcard st=later block=M3"),
      R("Header", "D.poi.hero", "Its own title (default: the POI's name); Then picture (Split then and now's Then side).", "part=mcard log=2.31.0"),
      R("Before and After › Two stops", "D.poi.card", "Then stop and Now stop.", "part=mcard owner=time log=2.26.0"),
      R("Compare Points › Compares", "D.poi.card", "The place this block compares with (the places still to come left out).", "part=mcard"),
      R("A media block's media", "D.poi.card", "In its foldout: the Gallery's pictures and focus points, Before and After's pictures, the 3D model, the 360 picture, the Audio Guide's cover and chapters.", "part=mcard"),
      R("Story block › Its story", "D.poi.story", "Kind, How sure, Hook, Teller, The end, Look up, the passive lines and Try ▶; each page row's beat (When, Frame, On the wall, Disputed, Find, Length); the block's picture its own.", "part=mcard owner=stories log=2.24.0"),
      R("Its Stories section", null, "A view: every story touching the place, each with Edit in its home ›.", "part=pl:stories kind=view owner=stories log=2.27.0"),
      R("Learn more", "place.learnMore", "An accordion of the place's links: each Kind, its words, its address, Remove; + Add a link. Read by the card's foot and the Learn more block.", "part=pl:learnmore owner=feedback log=2.37.0"),
      R("A Knowledge Check's picks", null, "From its place's bank or the wall's (3.3.7, 3.1.6).", "part=mcard st=later block=M9+"),
      R("The Sources block", null, "The place's sources on the card.", "part=mcard st=later block=after-the-pilot"),
      R("The card's warnings", null, "Passive: what is missing on this card.", "part=mcard kind=passive")
    ]),
    N("3.3.7", "Guide script", { owner: "guide", role: "[I]", lab: "3.3.8", was: "3.3.8", sub: "the place's tour, its questions, game words, jokes and the tour's end here",
      help: "Any value keyed by a place is here, never in the Guide tab. Each step's words are cells (Language · Audience).",
      data: ["D.tour.guideSteps", "D.tour.tours", "D.tour.tourQ", "D.tour.tourGuess", "D.tour.tourWord", "D.tour.tourFind", "D.guide.ptJokes", "D.guide.tePicks", "D.guide.teBlock"],
      unity: "GuideTour; StepWorldUse",
      never: ["the tour's rules (→ 7.2)", "the games' rules (→ 7.3, 6.2)", "lines no single place owns (→ 7.4)", "questions about several places (→ 3.1.6)"],
      parts: [P("m3", "Guide script"), P("s7end:here", "The tour's end here", "lab=s7end")] }, [
      R("Its source", "D.tour.tours", "Written · From the card.", "part=m3"),
      R("The steps", "D.tour.guideSteps", "One foldout each: Does, its importance and audiences, Interests, Order, Says, mood, the line (Normal · Secret), Spots it names, After the gesture, Tell me more, its quiz question; the head shows the passive times (shortest · Quick · Normal · Deep), the place's level, its interests and its checks.", "part=m3 kind=list"),
      R("A step's gesture", "D.tour.guideSteps", "An Expression gesture: At the start · At the end · At a word (the word tapped in the line, one per version).", "part=m3"),
      R("A step's Kind", "D.tour.guideSteps", "Normal · Request · Quiz: a Request's Asks the visitor to (Tap · Drag · Turn · Swipe), On, and the rung lines.", "part=m3"),
      R("A step's Where and On the wall", "D.tour.guideSteps", "Where (passive: \"On the wall · from its kind\"); On the wall: From its block · None · a use · Scene · Today (where it stands, with Today's city's layer), at the start, at the end or at a word.", "part=m3 log=2.34.0"),
      R("A step's Go to a time", "D.tour.guideSteps", "A Years stop picker, each step its own; the wall goes home at the next step and at the tour's end.", "part=m3 owner=time log=2.31.0"),
      R("Questions", "D.tour.tourQ", "The place's one bank: quiz and Year questions, each its answers, hints and explanation. ¶ The tour's guess (`tourGuess`) joins the question record as kind Year (P11).", "part=m3 owner=play"),
      R("Game words", "D.tour.tourWord", "Don't say it!'s word and span; Find it's point, step and name.", "part=m3 owner=play"),
      R("Jokes · remarks · Suggested questions", "D.guide.ptJokes", "About this place.", "part=m3"),
      R("The tour's end here", "D.guide.teBlock", "Its end block; its picks are the place's Linked places (3.3.1).", "part=s7end:here"),
      R("The tour's end's own questions", null, "For this place.", "part=s7end:here st=later")
    ])
  ])
]);

/* ===== 4 · Detail Card ===== */
TAB({ id: "card", number: "4", name: "Detail Card", labTab: "card", cls: "c", owner: "card",
  line: "The design every card and page follows. A place's blocks and words are in Places › its POI › Card.",
  help: "Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.6 Card (a place's blocks and their pages' content). Opening any part shows it on the phone." }, [
  N("4.1", "Card", { owner: "card", role: "[D]", lab: "4.1", sub: "how the sheet opens and looks, the next card's peek, the mini player",
    help: "The card's default-look picks (the sheet and top band) are design cells (Style · Mode).",
    data: ["D.card.cardCfg", "container", "navigation.layout", "accordion_one_open"], unity: "Card Container; Navigation › Shape › Layout",
    parts: [P("s1", "Card")] }, [
    R("Sheet", "D.card.cardCfg", "Enable, opens at, half max, full, tap outside, the phone's Back.", "part=s1"),
    R("Card layout", "D.card.cardCfg", "Scroll · Accordion, Open one at a time, top band, swipe strips.", "part=s1"),
    R("Next card peek", "D.card.cardCfg", "At Peek a chip names the next place in the wall's order; a tap opens its card at Half.", "part=s1"),
    R("Mini player", "D.card.cardCfg", "Its look, resume, keep audio.", "part=s1"),
    R("Look", "D.card.cardCfg", "The sheet and top band picks.", "part=s1"),
    R("Sound", null, "Which Cue (1.4) the card plays on each card event.", "part=s1 st=later block=M2")
  ]),
  N("4.2", "Sections", { owner: "card", role: "[D]", lab: "4.2", sub: "the card's chapters, one per Navigation Bar item",
    data: ["D.card.secCfg", "D.card.sections", "sections", "navigation.bar.items", "families", "block_order", "group_by"],
    unity: "Sections; Navigation › Bar Groups, Block Order, Families", parts: [P("s2", "Sections")] }, [
    R("All sections", "D.card.secCfg", "Open or cards, glass light, rim light, block order, families and group by.", "part=s2"),
    R("The section style", "D.card.secCfg", "Start and divider (picks of 4.4's card effects), motion (a pick of 4.4's motions), colour, intensity, tint depth, replay, vary: design cells (Style · Mode).", "part=s2"),
    R("Each section", "D.card.sections", "Name (every language), icon, colour, start, its tags and On the bar, its families.", "part=s2 kind=list"),
    R("Next Up", "D.card.secCfg", "The next section's link.", "part=s2")
  ]),
  N("4.3", "Blocks", { owner: "card", role: "[D]", lab: "4.3", sub: "the element looks, the block layouts, each block kind and the guide's entries on a card",
    help: "A kind's option may be a design cell (Style · Mode) or a content cell (Audience: Knowledge Check's Try again for Fun).",
    data: ["D.card.blockDefs", "D.blocks.styles", "D.blocks.patterns", "kinds", "field_defaults"], unity: "Block Library (DetailCard.cs); BlockKindDefinition",
    never: ["media kinds' looks and defaults (→ 5.2)", "a place's blocks (→ 3.3.6)", "what the guide does when started (→ 7.2)"],
    parts: [P("s3", "Blocks"), P("n:guideon", "The guide on a card", "lab=s7hero,s7block owner=guide")] }, [
    R("Element looks", "D.blocks.styles", "Title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch row, divider, spacer: with Aa and demo content; a picture element's own Frame and Width.", "part=s3 kind=list"),
    R("Block layouts", "D.blocks.patterns", "Linked: a layout owns its rows' styles; a place only fills its content.", "part=s3 kind=list"),
    R("Each block kind", "D.card.blockDefs", "Offered, default variant, its options and declared properties, default words (Aa), its preview, its full page, its demo; every option a row with its ▶.", "part=s3 kind=list"),
    R("In the world", "D.card.blockDefs", "Each kind's default stage and the allowed ones (Inline: Out of the wall, the default · In the balloon), with its ▶ on the wall.", "part=s3"),
    R("Quick Facts › Its life line", "D.card.blockDefs", "Shown · Hidden.", "part=s3 owner=time log=2.26.0"),
    R("Today Map › Show it on the wall", "D.card.blockDefs", "On · Off; the map reads its place's name and spot from 3.3.1 › Today; Directions hands off to Go see it.", "part=s3 owner=map log=2.28.0"),
    R("Related › Points from", "D.card.blockDefs", "Linked (the place's Linked places) · Nearest.", "part=s3"),
    R("Learn more", "D.card.blockDefs", "The kind `learn_more` (family Visit): Look (Rows · Chips) and its Label; it reads the place's Learn more; a card holding it keeps its foot's links out.", "part=s3 owner=feedback log=2.38.0"),
    R("Was this useful?", "D.card.blockDefs", "The kind `feedback`: thumbs or stars under a block. ¶ Renamed from \"Feedback\" (P7); the key is unchanged.", "part=s3"),
    R("The guide on a card", "D.guide.heroButton", "The Header's Start the guide and the Guide block.", "part=n:guideon owner=guide"),
    R("Place in AR's default distance and height", null, "A model's real size is its component's; a showing's scale its Media here.", "part=s3 st=later")
  ]),
  N("4.4", "Motion and card effects", { owner: "card", role: "[D]", lab: "4.4", sub: "how parts move and shine: motions, interactions, card effects",
    help: "The default card-effect picks (the card's edge and its light) are design cells (Style · Mode): Playful's Doodle is Playful's cell.",
    data: ["D.blocks.motions", "D.blocks.inter", "D.blocks.effects"], unity: "new (looks); the Animation window for imported motions", tool: "Animation window (imported motions)",
    parts: [P("s4", "Motion and card effects")] }, [
    R("Card motions", "D.blocks.motions", "Entrance, transition, with the scroll, emphasis, imported, by itself.", "part=s4 kind=list"),
    R("Interactions", "D.blocks.inter", "How parts answer a touch.", "part=s4 kind=list"),
    R("Card effects", "D.blocks.effects", "Edges, line dividers, light (fade, tone, living glass, rim light), moving (reveal, drift); the card's arrival and the dim behind it.", "part=s4 kind=list"),
    R("Look assets", null, "Imported animation files, edge strips, divider pictures.", "part=s4"),
    R("The default card-effect picks", "D.blocks.effects", "The card's edge and its light.", "part=s4")
  ]),
  N("4.5", "Templates", { owner: "card", role: "[D]", lab: "4.5", sub: "the card starters a place applies (copied)",
    help: "Copied, never linked; each shows Picked in.", data: ["block_templates"], unity: "BlockTemplates.cs, CardStarters.cs",
    parts: [P("tpl:starters", "Card starters"), P("tpl:blocks", "Block templates", "st=unity"), P("tpl:pages", "Page templates", "st=later")] }, [
    R("Card starters", "D.card.starters", "Copied onto a place's card, then its own.", "part=tpl:starters kind=list"),
    R("Block templates", "block_templates", "Unity has them (drawn inside the Block Library).", "part=tpl:blocks st=unity"),
    R("Page templates", null, "For experience pages.", "part=tpl:pages st=later block=after-the-pilot")
  ]),
  N("4.6", "Card Controls", { owner: "card", role: "[D]", lab: "4.6", sub: "the parts around the content: bar, top bar, page chrome, locate button",
    help: "Each card-only part as one foldout: options, declared properties, Aa, demo.",
    data: ["D.card.ctl", "D.card.states", "navigation", "CardComponentSettings", "strings"], unity: "Navigation Bar, Locate Button, Card Components; Card Texts dissolves into each part's Aa",
    parts: [P("s5", "Card Controls")] }, [
    R("Navigation bar · Section pager · Open Row · Expand Row", "D.card.ctl", "Expand Row shows 4.1's Open one at a time.", "part=s5"),
    R("Back · Breadcrumb · Top bar · Page chrome", "D.card.ctl", "Page chrome's Section dot; Hide on page chips by default.", "part=s5"),
    R("Locate button · Sticky action", "D.card.ctl", "Locate's Style is a closed option.", "part=s5"),
    R("Glossary popup · Term page · Contents sheet", "D.card.ctl", "Their words and look (a term's content is 8.2's).", "part=s5"),
    R("Placed model chip · jump motion · Page foot · section opener · block frame", "D.card.ctl", "One part each.", "part=s5"),
    R("Loading and states", "D.card.states", "The soon state and its page text, the mascot and AR scan states (the skeleton, tiles and spinner are 1.2's).", "part=s5"),
    R("Hints", "D.card.hints", "The guidance as the card shows it (a view).", "part=s5 kind=view"),
    R("Picture viewer · Video player", "D.card.ctl", "Their words and Shown (their look values are 5.2's).", "part=s5")
  ]),
  N("4.7", "See it as", { owner: "card", role: "[D]", lab: "4.7", sub: "the lens settings: the interests a visitor picks on the card",
    help: "The lens settings; the list is 8.2's kind Interest; the chips offer only the interests the card's blocks carry. ¶ Keeps the lens settings only (P6).",
    data: ["D.card.lensCfg"], parts: [P("s8", "See it as"), P("s8topics", "The wall's interests")] }, [
    R("Lenses", "D.card.lensCfg", "On · Off, the minimum interests, on the story page too, shown from.", "part=s8"),
    R("The wall's interests", null, "Passive: read from 8.2 (kind Interest).", "part=s8topics kind=ref to=8.2")
  ]),
  N("4.8", "Test", { owner: "lab", role: "[R]", flag: "LAB", lab: "4.0", was: "4.0", sub: "Editor tools, never in the app: the demo card",
    help: "Editor tools, never in the app. ¶ Last in the tab (P23). Unity: Show demo card, Demo point and stop, Reset saved card state, Open Gallery (DEV), and each section's Test.",
    data: ["LAB.test", "LAB.rowDemo"], unity: "Card Container › Test (DetailCard.cs) and each section's Test", parts: [P("s0", "Test", "flag=LAB")] }, [
    R("The demo card", "LAB.test", "Tile on every card, Demo components.", "part=s0 flag=LAB"),
    R("Saved answers · Forget", "LAB.test", "The visitor's saved card state.", "part=s0 flag=LAB")
  ])
]);

/* ===== 5 · Library ===== */
TAB({ id: "library", number: "5", name: "Library", labTab: "library", cls: "lib", owner: "services",
  line: "All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it.",
  help: "Help, not a section: the Kinds and cues reference (what each kind can be and do) opens from every Add… menu." }, [
  N("5.1", "All media", { owner: "services", role: "[I]", lab: "5.1", sub: "every record, the one home of each, with its audits",
    data: ["D.media"], unity: "MediaRecord, MediaLibrary; the Media Library window",
    parts: [P("ml:all", "All media"), P("mk:queue", "Review queue")] }, [
    R("Each record", "D.media", "Source, licence, Credit (every language), Caption, AI record (derived), evidence and certainty (How we know), LODs, still, disclosure label (a fixed rule), review state, pack tier, a picture's focus point, Made by, Input rights, On the wall, Code twin.", "part=ml:all kind=list"),
    R("Depicts", "D.media", "The year or span the picture shows (proposed from its caption, name or credit); nothing depicting before 1800 is labelled Today.", "part=ml:all owner=time log=2.22.0"),
    R("Its role", "D.media", "Including A story's panel (labelled \"Drawn for you by the app · AI\").", "part=ml:all owner=stories log=2.27.0"),
    R("Used in N places", null, "A Go to each use.", "part=ml:all kind=passive"),
    R("Review queue", "D.media", "Takes on the wall beside the code twin, check chips, Approve; the label derived on approval.", "part=mk:queue"),
    R("Group by home · chips · search", null, "Type, review, Unused, AI-made, licence.", "part=ml:all st=later block=after-the-pilot"),
    R("Bulk review and licence", null, "Many records at once.", "part=ml:all st=later block=after-the-pilot")
  ]),
  N("5.2", "Media looks", { owner: "services", role: "[D]", lab: "5.2", sub: "each media kind's named looks, In a card and On the wall",
    help: "Values inside a look never vary by any option; a style changes the default-look picks (design cells). Each look has its Calm, Reduced, still, cost and cue.",
    data: ["D.effects.looks", "D.effects.picks", "D.blocks.styles"], unity: "EffectDefinition, EffectLibrary; MapLayerView; CarouselElement",
    parts: [P("lk:looks", "Looks by kind"), P("eg:Media", "Media elements"), P("eg:Interactive", "Interactive elements"), P("s5viewer", "Picture viewer")] }, [
    R("Looks by kind", "D.effects.looks", "Wall effects (the Wall Life looks, portals, art styles), a model's look on the wall, 3D on the wall.", "part=lk:looks kind=list"),
    R("Time of day looks", "D.effects.looks", "Dawn, Dusk, Night, each in place: Grade (Lighter · Darker), Its tint (read only), Strength, Its floor (read only), the windows' glows, Mist on the river, Stars, Its painted part (read only); used by the Day axis's stops.", "part=lk:looks owner=time log=2.31.0"),
    R("Map layer looks", "D.effects.looks", "Today's streets, today's shore, the spots, the city 3D, the grid, An old plan, draped (opacity, a fade); the casing, the glow's strength, the water band.", "part=lk:looks owner=map log=2.36.0"),
    R("Chalk lines", "D.effects.looks", "Off · On inside a look; Playful's map uses pick the chalk looks (a Style option), never an audience value. ¶ Was Off · For Fun · Always (P22, editor.md §8 #9: a look value never varies by audience).", "part=lk:looks owner=map log=2.35.0"),
    R("The presentation", "D.blocks.styles", "Shown controls, defaults, gallery layouts, the viewer's and player's options, captions on, the counter (Progress dots with \"2 of 4\").", "part=eg:Media"),
    R("Carousel › Order", "D.blocks.styles", "As listed (the default) · By date (the order of what each depicts, a band of years under them).", "part=eg:Media owner=time log=2.34.0"),
    R("Interactive elements", "D.blocks.styles", "Their looks.", "part=eg:Interactive"),
    R("Picture viewer", "D.card.ctl", "Its look values.", "part=s5viewer"),
    R("The video player's options", null, "Its look values.", "part=eg:Media st=later"),
    R("The wall reveal's looks · the sound of the place's look", null, "Two look families.", "part=lk:looks st=later"),
    R("Each media kind's default look pick", null, "In a card and On the wall: design cells (Style · Mode).", "part=lk:looks st=later")
  ]),
  N("5.3", "Framework stock", { owner: "services", role: "[R]", lab: "5.3", status: "unity", sub: "the framework's stock media, read only",
    help: "Unity has it (CardDefaultMedia); the Lab only planned it.", data: ["CardMediaLibrary"], unity: "CardDefaultMedia.cs",
    parts: [P("lib:stock", "Framework stock", "st=unity")] }, [
    R("The framework's stock media", "CardMediaLibrary", "Read only.", "part=lib:stock st=unity")
  ]),
  N("5.4", "Wall Kits", { owner: "services", role: "[R]", lab: "5.4", status: "later", block: "after the pilot", sub: "sets of looks and uses copied onto a wall",
    unity: "WallKit", parts: [P("lib:kits", "Wall Kits", "st=later")] }, [
    R("The framework's kits", null, "Read only.", "part=lib:kits st=later"),
    R("The wall's own kits", null, "Copied, never linked.", "part=lib:kits st=later")
  ]),
  N("5.5", "Packs", { owner: "services", role: "[R]", lab: "5.5", sub: "what each pack holds and the pack meter",
    parts: [P("ml:packs", "Packs")] }, [
    R("The packs", null, "Essential, Showcase…: what each holds (by each asset's pack tier) and its size.", "part=ml:packs kind=list"),
    R("What is offered before the visit", null, "On the museum's Wi-Fi.", "part=ml:packs st=later block=M2")
  ]),
  N("5.6", "Labels, credits and partners", { owner: "services", role: "[R]", lab: "5.6", status: "later", block: "after the pilot",
    sub: "the label rules, the partners, the credits page", help: "The rule is fixed today: a reconstruction's label, the AI mark.",
    parts: [P("lib:credits", "Labels, credits and partners", "st=later")] }, [
    R("The label rules", null, "When the Reconstruction label and the AI disclosure show.", "part=lib:credits st=later"),
    R("The partners", null, "Name, logo, reuse terms.", "part=lib:credits st=later"),
    R("The credits page's contents", null, "Computed from the records and the partners.", "part=lib:credits st=later")
  ]),
  N("5.7", "Authoring", { owner: "services", role: "[R]", lab: "5.7", block: "after the pilot", sub: "generation jobs, providers, caps and spend",
    help: "Providers, caps and spend are account-wide. Keys are never in the Editor.",
    parts: [P("mk:providers", "Providers", "flag=DEV"), P("mk:kinds", "Each kind"), P("mk:caps", "Caps and spend", "flag=DEV"), P("mk:style", "The style guide"), P("mk:templates", "Prompt templates"), P("mk:jobs", "Jobs")] }, [
    R("Providers", null, "Key found yes or no (never the key), prices with their date.", "part=mk:providers flag=DEV"),
    R("Each kind", null, "What can be made, including the Story panel (the tile comic, its prompt template).", "part=mk:kinds owner=stories log=2.27.0"),
    R("Caps and spend", null, "\"Paid jobs ask first\", a monthly cap per provider, the spend meter.", "part=mk:caps flag=DEV"),
    R("The style guide", null, "The wall's palette, negatives, motion rules.", "part=mk:style"),
    R("Prompt templates", null, "Per kind.", "part=mk:templates"),
    R("Jobs", null, "The queue: each job card.", "part=mk:jobs"),
    R("The assistant's jobs and guardrails", null, "What the assistant may make.", "part=mk:jobs st=later")
  ])
]);

/* ===== 6 · Experiences ===== */
TAB({ id: "exp", number: "6", name: "Experiences", labTab: "exp", cls: "exp", owner: "routes",
  line: "Routes, games, moments and stories across places, in an order or with a goal. The places themselves are in Places.",
  help: "6.0 holds the defaults every route, game or story starts with; an item sets its own value where it declares one." }, [
  N("6.0", "Shared rules", { owner: "routes", role: "[R]", lab: "6.0", sub: "the defaults every route, game and story starts with, and the suggestions",
    help: "The defaults every route, game and story starts with. ¶ Azu's offers moved to 7.4 (P9) and Shared play to 1.8 (P8).",
    data: ["D.wall.routeRules", "D.wall.gameRules", "D.wall.suggest", "D.wall.storyRules"], unity: "RouteRules, CrowdRule, AmbientPivotRule, SnapRule, FamilyRoles, StoryShelf, StoryWeave",
    parts: [P("exp:shared", "Routes"), P("exp:gamerules", "Games", "owner=play"), P("exp:suggest", "Suggestions"), P("exp:storyrules", "Stories", "owner=stories")] }, [
    R("Routes", "D.wall.routeRules", "At each stop, by depth (Go on by itself · Ask · Choices); When a stop is blocked (Another first · On the picture · Wait); The line (Along the foot · On the path zone · Off); The ambient offer (On · Off, Look for 6-30 s).", "part=exp:shared kind=group", [
      R("The visitor's time", null, "Passive: the visitor sets the time and may take places out; past their time the guide says it once a place.", "part=exp:shared kind=passive")
    ]),
    R("Games", "D.wall.gameRules", "The hunt (found by, the hints' pace, the reward); Put it back (pieces and snap, comfort); With a family (Roles · Off); the rally's answer rule, scoring and route rhythm; the sort's tries and cards; code declarations passive.", "part=exp:gamerules owner=play", [
      R("Search during a game", null, "Passive: it hides the answers and offers a hint.", "part=exp:gamerules kind=passive owner=play")
    ]),
    R("Suggestions", "D.wall.suggest", "On · Off, Learn from this visit; the ranker's and the gates' declarations and the moments (passive); their words (Aa).", "part=exp:suggest"),
    R("Stories", "D.wall.storyRules", "The reel's limits, The thread (On · Off), The thread now, The end's pace and The story offer (passive).", "part=exp:storyrules owner=stories log=2.27.0")
  ]),
  N("6.1", "Routes", { owner: "routes", role: "[I]", lab: "6.1", sub: "routes across places: who leads, stops, the plan per depth",
    help: "The items are the routes, the automatic \"A tour of the wall\" first; the visitor's own route is a read-only item after them.",
    list: { heading: "Routes", items: "exp:routes", counts: ["route", "routes"] },
    data: ["D.wall.routes"], unity: "WallRoute, RouteStop, RouteRunner, WallRouteBuilder, VisitPlanner, RouteStory, RouteStack, TopicRouteRule", tool: "Splines (the route line)",
    parts: [P("exp:route", "A route")] }, [
    R("Who leads", "D.wall.routes", "Azu · You, in order · You, open.", "part=exp:route"),
    R("Type · Made from · Order", "D.wall.routes", "List · Story; Made from the places; Order (passive, from Type and Who leads).", "part=exp:route"),
    R("Each stop", "D.wall.routes", "Its Role (— · Opens · Finale · Opens and ends); its seconds and blocks per level (passive).", "part=exp:route"),
    R("Plays at · From here", null, "Passive: the three depths' real times, the fitted plan, From here at the preview's position.", "part=exp:route kind=passive"),
    R("The route's words · Try · Try from here", "D.wall.routes", "Start, arrival, links by direction, end, Next along the wall, Explore's line.", "part=exp:route"),
    R("Interests · Icon", "D.wall.routes", "Its interests (8.2) and its icon (a design cell by Style). ¶ Was Topics (P6).", "part=exp:route log=2.25.0"),
    R("A story route", "D.wall.routes", "Its story (a picker into 6.4), Its stops (passive, from the story's Link beats), Plays at; Try ▶.", "part=exp:route owner=stories log=2.25.0"),
    R("The interest routes", null, "\"Automatic · interest\" (an interest with at least 3 places with a card): Made from, Shown, Plays at, Hide · Make it mine. ¶ The Lab says \"topic routes\" (P6).", "part=exp:route log=2.25.0"),
    R("The welcome", null, "Passive: what the wall's welcome would offer now to the scope bar's visitor.", "part=exp:route kind=passive"),
    R("Your own route", "P.myList", "A read-only item: Made from (My list), Its rules, Who leads, Make it mine; Make it a route (one Undo step).", "part=exp:route kind=view"),
    R("Written routes from scratch", null, "Add a route, its stops picked.", "part=exp:route st=later"),
    R("Its stops' own lines and a page of blocks", null, "Per stop.", "part=exp:route st=later"),
    R("Its Media", null, "`media/routes/<route>/`.", "part=exp:route st=later block=after-the-pilot"),
    R("Routes that cross walls", null, "Stored in app.json.", "part=exp:route st=later block=after-the-pilot")
  ]),
  N("6.2", "Games", { owner: "play", role: "[I]", lab: "6.2", sub: "the wall's games, the medals and the month's challenge",
    help: "One list of several kinds; each game's switch is its Shown. Guess the year is one game with two modes. ¶ P11, editor.md §8 #5.",
    list: { heading: "Games", items: "exp:games", counts: ["game", "games"] },
    data: ["D.wall.games", "D.wall.medals", "D.wall.challenge"], unity: "WallGame, WallHunt, FindRule, WallPuzzle, PuzzlePlan, WallQuest, QuestClue, QuizRally, SortPlan, YearScoreRule, GuessYearView, MedalRule",
    never: ["questions (→ 3.3.7 one place, 3.1.6 several)", "hunt zones (→ 3.2)", "the tour's pacing (→ 7.3)", "the defaults of a kind (→ 6.0)", "the Album screen (→ 1.3)"],
    parts: [P("exp:game", "A game"), P("exp:challenge", "The month's challenge")] }, [
    R("Find it on the wall", "D.wall.games", "The automatic hunt (from the finds): Order, Quick plays, each find in place (Shows as crop · riddle, the crop, its riddle, When found, Where → 3.2, For the grown-up), the reward (passive), Shown, Try.", "part=exp:game"),
    R("Put the tiles back", "D.wall.games", "Kind, Its section, its pieces in place as the scope bar's audience plays them, Shown, Try.", "part=exp:game"),
    R("Azu's lost tiles", "D.wall.games", "Kind, Its opening, Lost things, its clues in order (The find, The clue, The story, For the grown-up), Its ending, The reward (passive), Shown, Try.", "part=exp:game"),
    R("Quiz rally", "D.wall.games", "Its questions read in place, Its places (Asked · Left out), How many per depth, Scoring (6.0), Along a route (Off · A question at each stop · One finale) with Ask in the tour (On · Off), Shown, Try.", "part=exp:game"),
    R("Timeline sort", "D.wall.games", "Automatic · from the timelines; each card in place; On a route; Tries (6.0); Shown; Try.", "part=exp:game"),
    R("Guess the year", "D.wall.games", "Made from (3.1.6's and 3.3.7's Year questions), Scoring (passive: within 5 years right, within 25 close), Modes: On the wall (three a round) · On the tour (before a step: the tour's guess), Shown, Try. ¶ One game with two modes (P11); the tour's guess was 7.3's own game.", "part=exp:game owner=time log=2.30.0"),
    R("Which came first?", "D.wall.games", "Made from (passive: the Built years), Shown (Fun only · Never), Try.", "part=exp:game owner=time log=2.30.0"),
    R("Medals", "D.wall.medals", "An accordion in place: name, icon, Counts, Facet, Value, How many, the locked hint, + Add, the passive checks; a medal's art is code.", "part=exp:game owner=album"),
    R("The month's challenge", "D.wall.challenge", "On · Off, its words, its goal and how many, From, To, its prize, Today's code at the desk, Try.", "part=exp:challenge log=2.37.0"),
    R("Expert's quest", null, "\"The merchant's lost letter\" (optional).", "part=exp:game st=later"),
    R("Written hunts", null, "Beside the automatic one; places as finds.", "part=exp:game st=later"),
    R("Each game's page and icon", null, "Its page of blocks.", "part=exp:game st=later"),
    R("Its Media", null, "`media/games/<game>/`.", "part=exp:game st=later block=after-the-pilot")
  ]),
  N("6.3", "Moments", { owner: "stories", role: "[I]", lab: "6.3", sub: "shows and journeys: named orders of existing Media here",
    help: "Acts and a scene's parts are read by reference, never copied. A journey's stops are picked from 3.1.4.",
    list: { heading: "Moments", items: "exp:moments", counts: ["moment", "moments"] },
    data: ["D.wall.moments"], unity: "WallMomentDefinition (Show, Journey), its TimeState track", tool: "Timeline",
    parts: [P("exp:moment", "A moment")] }, [
    R("A show", "D.wall.moments", "Its Media here in order.", "part=exp:moment kind=group", [
      R("How to watch", "D.wall.moments", "Asked once a visit: On your phone, like a film · On the wall · Not now; On the phone (the whole wall, then the glide to each part); On the wall (the aim target and its edge arrow).", "part=exp:moment log=2.21.0"),
      R("The good spot · The tour's end", null, "The move-back guide's share of the wall in view; the tour ends by 3.1.3's A spot to watch the show.", "part=exp:moment kind=ref to=3.1.3 log=2.21.0"),
      R("Along", "D.wall.moments", "Its own time · The day; along the day: each Day stop's share (Normal and Deep; Quick: Not reached), a part's At (hour), a still's hour.", "part=exp:moment owner=time log=2.33.0")
    ]),
    R("A journey", "D.wall.moments", "Its scene (a link), its stops (each an act or a stop from 3.1.4, its seconds per depth, its line; Remove this stop; + Add a stop, the next stop of its axis or zoom), How to watch, Its end (passive: the quiet, then The rebuilding line), Its hook, Who and when (passive).", "part=exp:moment log=2.39.0"),
    R("The morning of 1 November", "D.wall.moments", "The journey over the earthquake zoom's hours.", "part=exp:moment owner=time log=2.33.0"),
    R("A day in 1700", "D.wall.moments", "A show along The day (its Along data only so far).", "part=exp:moment owner=time st=later"),
    R("How one starts: a date", null, "A moment that starts on its date.", "part=exp:moment st=later")
  ]),
  N("6.4", "Stories", { owner: "stories", role: "[I]", lab: "6.4", sub: "stories across places, and every card's story: kind, hook, beats, end",
    help: "One Story record on beats (When + Where + What), read by one function. The first row lists every card's story, read only.",
    list: { heading: "Stories", items: "exp:stories", counts: ["story", "stories"] },
    data: ["D.wall.stories"], unity: "StoryDefinition, StoryBeat, StoryRule, StoryRunner, HonestyLabelView",
    never: ["a one-place story (→ 3.3.6 its Story block)", "the story words (→ 7.2 Stories)", "an act's media (→ 3.1.5, 6.3)"],
    parts: [P("exp:story", "A story")] }, [
    R("Automatic · from the cards", null, "Read only, each with Edit in its card ›.", "part=exp:story kind=view"),
    R("Each story", "D.wall.stories", "Its name, Kind (History · Legend · Curiosity · Imagined), How sure, Hook, Teller, Look up; tease, gist, callback; passive Plays in, Reached from, Ready; Try ▶ (On the wall · Like a film).", "part=exp:story kind=list"),
    R("The end", "D.wall.stories", "Myth or fact (Its claim, Its verdict, The verdict's words), Tell it back (Fun), For the grown-up; a question shows The rally (passive).", "part=exp:story log=2.27.0"),
    R("The beats", "D.wall.stories", "Each: its line, When, Frame, On the wall, Disputed, Find and its length (From Normal), Media with Make a panel, Link, Choice (at most one a story), Its pick, Its join.", "part=exp:story kind=list log=2.27.0"),
    R("A beat's place and order", "D.wall.stories", "Its place (a picker; a new place clears the old part); Move earlier · Move later · Remove this beat (the dilemma moves as one); + Add a beat at the story's end; one Undo step each.", "part=exp:story log=2.39.0"),
    R("A panel's caption", null, "Fun's speech bubbles, Expert's dates.", "part=exp:story st=later")
  ])
]);

/* ===== 7 · Guide ===== */
TAB({ id: "guide", number: "7", name: "Guide", labTab: "guide", cls: "gd", owner: "guide",
  line: "The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script.",
  help: "Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, shown here read only with Edit ›." }, [
  N("7.0", "Media", { owner: "guide", role: "[I]", lab: "7.0", status: "later", block: "after the pilot", sub: "the guide's music tracks and voice files, each with its record",
    help: "Their records are Library › 5.1's today.", data: ["media/guide/"], parts: [P("gd:media", "Media", "st=later")] }, [
    R("Music tracks and voice recordings", null, "Each with its record.", "part=gd:media st=later"),
    R("Add", null, "A new track or recording.", "part=gd:media st=later kind=action"),
    R("Lines that play media", null, "A view: which guide lines start media (edited on their target).", "part=gd:media st=later kind=view")
  ]),
  N("7.1", "The mascot", { owner: "guide", role: "[D]", lab: "7.1", sub: "who it is, its look, voice, speech on screen, manner, gestures and how it asks the visitor",
    help: "The mascot's character and liveliness vary by Audience (cells); its default look pick by Style. ¶ Split into numbered sections (P19).",
    data: ["D.guide"], unity: "GuideConfig, GuideVoiceSettings" }, [], [
    N("7.1.1", "Who and look", { owner: "guide", role: "[D]", lab: "7.1", sub: "who it is, its character, its 3D model and props",
      data: ["D.guide.azuModel"], unity: "MascotProp (on the head bone)", tool: "Prefab Mode (the model and its props)",
      parts: [P("s7mascot", "The mascot's words"), P("s7who", "Who"), P("gt:look", "Look", "lab=gt:look,set:guide.mascot"), P("gt:tools", "Model tools", "flag=LAB")] }, [
      R("Who", "D.guide", "Its name and who it is.", "part=s7who"),
      R("Character", "D.guide.azuModel", "The character per audience (a cell by Audience): its 3D model, its still picture, preview; Visitor may change it.", "part=gt:look"),
      R("Model", "D.guide", "The 3D model.", "part=gt:look"),
      R("Props", "D.guide.props", "A look-asset list (the powdered wig, the captain's hat): each with Worn by (its cameo beats) and Try ▶.", "part=gt:look log=2.25.0"),
      R("Model tools", "LAB", "The model's clips, Import…, a model from a picture.", "part=gt:tools flag=LAB"),
      R("The mascot's words", "D.words.tx", "Aa.", "part=s7mascot kind=words"),
      R("Seasonal looks", null, "And when they apply.", "part=gt:look st=later"),
      R("Its portrait in the action bar · the Mascot peek", null, "The mascot on any screen.", "part=gt:look st=later")
    ]),
    N("7.1.2", "Voice and guide", { owner: "guide", role: "[D]", lab: "7.1", sub: "its voice and who may hear which, its speed, the answers, the music under it",
      data: ["D.guide.voice"], unity: "GuideVoiceService, GuideVoiceSettings", parts: [P("gt:voice", "Voice and guide", "lab=gt:voice,s7vg,s7voice,set:guide.voice,set:guide.speed,set:guide.music")] }, [
      R("The voice", "D.guide.voice", "The voice set (Visitor may change it), Offered to visitors, Coverage, Speaking now.", "part=gt:voice"),
      R("Speeds · Speed", "D.guide.voice", "The offered speeds and the default (Visitor may change it).", "part=gt:voice"),
      R("A line with no recording", "D.guide.voice", "What plays when a line has no render.", "part=gt:voice"),
      R("The cameo voice", null, "Passive: a man's cameo is the set's voice lowered (pitch −10 %, rate −8 %); a woman's is the set's other voice.", "part=gt:voice kind=passive log=2.25.0"),
      R("Spoken answer · Voice of the answers", "D.guide.voice", "How Ask's answers sound.", "part=gt:voice"),
      R("ElevenLabs model", "D.guide.voice", "The render engine's model.", "part=gt:voice flag=DEV"),
      R("Voice in this browser", "LAB", "The browser's own voice.", "part=gt:voice flag=LAB"),
      R("Music", "D.guide", "Music bed (Visitor may change it), Music volume, Under the voice, Track (a pick from 7.0; its credit is the file's record), Playing now.", "part=gt:voice")
    ]),
    N("7.1.3", "Speech on screen and captions", { owner: "guide", role: "[D]", lab: "7.1", sub: "how its words show while it speaks, and the captions",
      data: ["D.guide"], parts: [P("gt:speech", "Speech on screen"), P("s7cap", "Captions", "lab=s7cap,set:guide.captions")] }, [
      R("Highlight what is read", "D.guide", "Highlight style, Trail, Glide.", "part=gt:speech"),
      R("Where the words show", "D.guide", "Words during a tour (In the balloon, the default; at text L and in the card the teleprompter), Its height, A tip's bubble.", "part=gt:speech"),
      R("The panels", "D.guide", "The Mini, the open panel and the teleprompter; the panels in dark mode; Try.", "part=gt:speech"),
      R("Captions", "D.guide", "On (Visitor may change it) and their look.", "part=s7cap"),
      R("Ask when the sound is off", "D.guide", "On · Off: the in-tour ask.", "part=s7cap")
    ]),
    N("7.1.4", "Manner and moments", { owner: "guide", role: "[D]", lab: "7.1", sub: "how big, how lively, how it speaks and moves; its introduction and its walk",
      data: ["D.guide"], unity: "AzuDirector", parts: [P("gt:manner", "Manner"), P("gt:moments", "The mascot's moments")] }, [
      R("Size · Liveliness · Mouth · How it moves · Moods", "D.guide", "Liveliness is a cell by Audience.", "part=gt:manner"),
      R("Where the mascot waits while the words scroll", "D.guide", "Beside the words (the default) · By the ✦.", "part=gt:manner"),
      R("Tap on the mascot · Try", "D.guide", "What a tap does.", "part=gt:manner"),
      R("Introduction · Walks to the wall · Try", "D.guide", "When it introduces itself, and its walk to the wall.", "part=gt:moments")
    ]),
    N("7.1.5", "Gestures", { owner: "guide", role: "[D]", lab: "7.1", sub: "the gesture library: placement, expression, attention, idle",
      data: ["D.guide.gestures", "D.guide.gestureGain", "D.guide.gestureGrow", "D.guide.idleOn"], unity: "AzuGesture, GestureLibrary, AzuDirector",
      parts: [P("gt:gestures", "Gestures")] }, [
      R("Each gesture", "D.guide.gestures", "One foldout each, in place: what it does, its last decision, its knobs, Under Calm, Under Reduce Motion, its budget, Asked by; a mark when it does not play now and why.", "part=gt:gestures kind=list"),
      R("Its Unity key", "D.guide.gestures", "Per gesture.", "part=gt:gestures flag=DEV"),
      R("While an Expression gesture plays: grows to", "D.guide.gestureGrow", "1.25, under Calm 1.1, never under Reduce Motion.", "part=gt:gestures"),
      R("The liveliness' gain", "D.guide.gestureGain", "Size and how often.", "part=gt:gestures"),
      R("Idle variety", "D.guide.idleOn", "On · Off per audience (Fun only).", "part=gt:gestures")
    ]),
    N("7.1.6", "Asking the visitor", { owner: "guide", role: "[D]", lab: "7.1", sub: "the insistence ladder, one per audience",
      data: ["D.guide.ladder"], unity: "AzuLadder, RequestRunner", parts: [P("gt:ladder", "Asking the visitor")] }, [
      R("Stops at", "D.guide.ladder", "A cell by Audience.", "part=gt:ladder"),
      R("Each rung", "D.guide.ladder", "Remind, Come closer, Knock, I'll show you: its time, What happens ▶, Its line here ▶, Try, its own words.", "part=gt:ladder kind=list")
    ])
  ]),
  N("7.2", "The tour", { owner: "guide", role: "[D]", lab: "7.2", sub: "the story told: from the card, focus, the panel, the ways in, in the world and its end",
    data: ["D.guide", "D.tour.tours", "D.app.effectPolicy.tour"], unity: "GuideConfig, WorldTourController, TourStageResolver",
    never: ["a place's script and end picks (→ 3.3.7)", "captions and music (→ 7.1.2, 7.1.3)", "the Header's Start and the Guide block (→ 4.3)", "What next? (→ 1.3)", "a quiz's wait (→ 7.3)"],
    parts: [P("gt1:rules", "The tour's fixed rules", "lab=gt1"), P("s7auto", "Tour from the card"), P("s7more", "Tell me more"), P("s7focus", "Focus"), P("s7move", "The tour's movement"), P("s7dock", "Guide panel"),
      P("gt:ways", "Ways in", "lab=gt:ways,s7gbtn,s7hero,s7resume"), P("gt:world", "In the world"), P("s7end", "The tour's end"), P("gt:stories", "Stories", "owner=stories")] }, [
    R("Fixed rules", null, "Passive: the tour's rules.", "part=gt1:rules kind=passive"),
    R("Tour from the card", "D.guide", "With AI, words a step, teaser words, the mascot's intro lines per block kind.", "part=s7auto"),
    R("Tell me more", "D.guide", "A block's deeper parts, told by importance.", "part=s7more"),
    R("Focus · the spotlight, the demo hand and the beat card", "D.guide", "How the told place is shown.", "part=s7focus"),
    R("The tour's movement", "D.guide", "How the guide moves between stops.", "part=s7move"),
    R("Guide panel", "D.guide", "Look, words, voice moving, speed button, starts at, controls at Mini, the talk button, sounds, suggested questions shown; Tour controls' words (Aa).", "part=s7dock"),
    R("Ways in", "D.guide", "The Guide button (icon, side, label folds), the ✦ menu and its entries (Things to try, How to use the card, What next?, Today's city), Start the guide glows, Continue the tour; the ✦ menu at Half shows the card's own items only (a fixed rule).", "part=gt:ways"),
    R("In the world", "D.guide", "Where the tour plays (On the wall, the default with the camera · In the card) and the balloon's size per stage.", "part=gt:world"),
    R("During a tour: the rest of the wall", "D.app.effectPolicy.tour", "Dimmed (the default: the told place in the spotlight) · As is. ¶ Moved from 1.5 Policy (P12); its data key stays.", "part=gt:world"),
    R("Where to stand", null, "Passive: as a tour starts on the wall, the pill names the safe standing spot whose reach holds the place (3.1.3), once a spot a visit.", "part=gt:world kind=ref to=3.1.3 log=2.39.0"),
    R("The tour's end", "D.guide", "The end line and the scroll to the showcase; its rules and templates' words.", "part=s7end"),
    R("What next?", null, "Reference to 1.3 › What next?, where its sections live. ¶ P10.", "part=s7end kind=ref to=1.3"),
    R("Stories", "D.words.tx", "The story words: the kinds, People say, Look up, Another story here, the offer (Aa).", "part=gt:stories kind=words log=2.24.0")
  ]),
  N("7.3", "Games on the tour", { owner: "guide", role: "[D]", lab: "7.3", sub: "the tour's pacing of its games: the quiz, Don't say it!, Find it on the wall, the breather",
    help: "The tour's pacing of its games. Guess the year is 6.2's game with an On the tour mode; the quiz rally's Along a route is 6.2's. These rows vary by Audience, and At most a tour by Depth (cells). ¶ Keeps the tour's pacing only (P11).",
    data: ["D.guidance"], unity: "GuidanceCatalog (group ontour)", parts: [P("gd:g:ontour", "Games on the tour"), P("s7coach", "A quiz's wait", "was=7.2")] }, [
    R("On · one beat per · At most a tour", "D.guidance.kinds", "At most a tour is a cell by Depth (Quick 2, Normal 3, Deep 5); its Shown (the tags).", "part=gd:g:ontour"),
    R("The games' Liveliness", "D.guidance.kinds", "As the mascot · Calm: which games play (not the mascot's liveliness).", "part=gd:g:ontour"),
    R("The quiz", "D.guidance.kinds", "The tour's finale, from the place's questions (3.3.7).", "part=gd:g:ontour"),
    R("Guess the year on the tour", null, "Reference to 6.2 › Guess the year's On the tour mode.", "part=gd:g:ontour kind=ref to=6.2"),
    R("Don't say it! · Find it on the wall · the breather", "D.guidance.kinds", "Each game's rules and its Shown (Don't say it!'s tap window and false taps; Find it's give up and hint after).", "part=gd:g:ontour"),
    R("Asking during a game", "D.guidance.kinds", "What the guide may ask while a game runs.", "part=gd:g:ontour"),
    R("A quiz's wait", "D.guide", "Quiz hint, Insists, Waits and its words. ¶ Moved from 7.2 (P12).", "part=s7coach")
  ]),
  N("7.4", "The mascot speaks up", { owner: "guide", role: "[D]", lab: "7.4", sub: "tips, remarks, play and walkthroughs, Azu's offers; the first pages by a link",
    help: "How often the mascot speaks unprompted: Talkativeness and Azu's offers sit together. ¶ One home (P9).",
    data: ["D.guidance", "D.wall.offers"], unity: "GuidanceCatalog asset", parts: [P("gt4", "Guidance"), P("exp:offers", "Azu's offers", "was=6.0")] }, [
    R("Talkativeness", "D.guidance.pace", "The pace (a tip at most every N s) and the ratio (each kind's weight at the start and at the end of the visit): cells by Audience × Depth.", "part=gt4"),
    R("Overall", "D.guidance", "Remember across visits, Show less, the cue room, freshness, the learning.", "part=gt4"),
    R("The groups and their items", "D.guidance.items", "Each item with its words (content cells), its Shown (in Only if) and its gesture (in Show, with its mark).", "part=gt4 kind=list"),
    R("Azu the mascot", "D.guidance", "Whether the mascot joins the coach mark and the tips (a cell by Audience).", "part=gt4"),
    R("What's in view · Fun · sequences", "D.guidance", "The one What's in view switch; joke picks and seasonal lines; How to use the card.", "part=gt4"),
    R("Lines no single place owns · the suggested next place", "D.guidance", "Wall-wide or zone remarks; the mascot's suggestion (What next? opens it).", "part=gt4"),
    R("Azu's offers", "D.wall.offers", "How often (Rarely · Sometimes · Off) for every unprompted offer (the ambient offer's moment, a look suggestion, the in-tour asks); the asks with their moments (passive); their words (Aa).", "part=exp:offers"),
    R("First pages", "D.guidance.kinds", "Reference to 1.3 › Onboarding (Edit in App ›).", "part=gt4 kind=ref to=1.3"),
    R("The coach mark", null, "The coach mark's look and moments.", "part=gt4 st=later")
  ]),
  N("7.5", "Ask the mascot", { owner: "guide", role: "[D]", lab: "7.5", sub: "the visitor's questions: what the visitor sees, what the mascot reads, the engine",
    help: "For the pilot, Ask runs with real AI on the developer's own device: the key is pasted once in a development-build-only field and kept in the device's secure storage; never in the build or in git.",
    data: ["D.agent"], unity: "GuideConfig (Ask); Runtime/AI (Ask, agent tools)",
    parts: [P("s7ask", "What the visitor sees", "lab=gt3,s7ask"), P("s7cam", "Ask about the view"), P("gt:know", "Knowledge"), P("s7agent", "The engine", "flag=DEV")] }, [
    R("What the visitor sees", "D.agent", "Answers from, link cards, the trace under each answer, the answers' voice; the panel's and the answers' words (Aa).", "part=s7ask"),
    R("Ask about the view", "D.agent", "Shows What's in view's state (Edit › to 7.4); the Make me a route chip.", "part=s7cam"),
    R("Knowledge", "D.agent", "App context, What is sent, Photo of the view, What it reads, General knowledge.", "part=gt:know"),
    R("Its tools", "D.agent", "Targets and Actions in the app: list_add (Add to my list), set_time (Auto: moves the wall's time), show_today (Auto: draws a place's spot today and says how far).", "part=gt:know log=2.34.0"),
    R("The engine", "D.agent", "Guide mode, the model, its limits (longest answer, cost, model steps, timeout, questions a session), inputs (text and voice).", "part=s7agent flag=DEV"),
    R("Services and keys · the test console", "LAB", "This computer's keys (paste, test) and the scenes by hand.", "part=s7agent flag=LAB"),
    R("The development key field", null, "Development builds only: the key pasted once on the device, kept in its secure storage.", "part=s7agent flag=DEV st=unity block=M4-M7"),
    R("Names on the points", "LAB", "Lab-only names on the wall's points for Ask.", "part=s7ask flag=LAB")
  ]),
  N("7.6", "Test", { owner: "lab", role: "[R]", flag: "LAB", lab: "7.6", sub: "Editor tools, never in the app: the Lab's wall, the voice test, a simulated visit",
    help: "Last in the tab. Start the app and the clock are the preview bar's (0.4).", data: ["LAB", "ui"], unity: "none: each section's Test sub-foldout",
    parts: [P("gt0", "Test", "flag=LAB"), P("s7vtest", "Voice test", "flag=LAB"), P("guide:json", "The guide's json box", "flag=DEV")] }, [
    R("The Lab's wall", "LAB", "Its stand-in for the camera (Wall (the Lab)), never in the app.", "part=gt0 flag=LAB"),
    R("The voice test", "LAB", "Show next now, Why not now?, Log.", "part=s7vtest flag=LAB"),
    R("The visitor · Simulate a visit", "LAB", "New visit, leave for 31 min, reset, Details; the visitor-settings stand-ins only the Guide reads.", "part=gt0 flag=LAB"),
    R("The guide's json box", null, "Read only.", "part=guide:json flag=DEV kind=passive")
  ])
]);

/* ===== 8 · Languages & Terms ===== */
TAB({ id: "words", number: "8", name: "Languages & Terms", labTab: "words", cls: "w", owner: "services",
  line: "The wall's languages and its shared words. Every other word is edited where it is used.",
  help: "The terms are one list the search and the card both read. The Texts check lists every text of the wall: a text edited there is the same value as at its part." }, [
  N("8.1", "Languages", { owner: "services", role: "[D]", lab: "8.1", sub: "the wall's languages, for every text",
    data: ["D.wall.langs"], unity: "LanguageService; card_settings.languages; Unity Localization", parts: [P("w1", "Languages")] }, [
    R("The languages", "D.wall.langs", "Locales, fallback, another region; Opens in (a reference to 1.1 The visitor's defaults).", "part=w1 kind=list"),
    R("Ready for visitors", null, "Read only: words, voice coverage, grammar pack.", "part=w1 kind=passive"),
    R("Ready for visitors: alt text and captions", null, "N of M.", "part=w1 st=later")
  ]),
  N("8.2", "Terms", { owner: "services", role: "[D]", lab: "8.2", sub: "the glossary, the search's synonyms and the facts vocabulary, one list",
    help: "Each term has a Kind; the interests (kind Interest) are the wall's interests, read by 3.3.1, 4.7, 6.1 and 2.6.",
    data: ["D.wall.terms", "glossary", "synonym_groups"], unity: "CardGlossary.cs; Synonym Groups (SearchFilter.cs); TermEntry", parts: [P("w2", "Terms")] }, [
    R("Each term", "D.wall.terms", "Its words, definition and page in every language; Used by; Try a word.", "part=w2 kind=list"),
    R("Kind", "D.wall.terms", "Glossary · Synonyms · Person · Style · Era (a span of years) · Function (a short phrase) · Motif · Interest; a passive Used by n places.", "part=w2"),
    R("An Era's Short name", "D.wall.terms", "Every language, optional: the era's short form on Expert's ruler.", "part=w2 owner=time log=2.33.0"),
    R("+ Add an interest", "D.wall.terms", "A new term of kind Interest.", "part=w2 kind=action")
  ]),
  N("8.3", "Texts check", { owner: "services", role: "[V]", lab: "8.3", sub: "every text of the wall in one list, for translators",
    help: "Nothing of its own: each word with Lives in and Go to; it edits the same value as at its home.",
    data: ["D.words.tx"], unity: "CardStrings.asset; Unity Localization tables", parts: [P("w3", "Texts check")] }, [
    R("Every visitor word", "D.words.tx", "Interface, content, words inside components, questions, jokes, audience words, the hero's title, Open Row words, interest names: with Lives in and Go to.", "part=w3 kind=view"),
    R("Filters", null, "Missing a language, Empty, Interface, Content, Media, New, Retired, App texts.", "part=w3"),
    R("Export · import", null, "For translators.", "part=w3 kind=action")
  ])
]);

/* ---------- 5. what was retired, renamed and moved (the record) ---------- */
const RETIRED = [
  { id: "test27", name: "2.7 Test", was: "2.7", why: "Unity's per-section Test sub-foldouts cover it; the Lab's simulated alignment error and the Style and Precision notes were never built (editor.md §8 #10).", proposal: "§8 #10" },
  { id: "buttons", name: "3.3.6 Buttons on tap", was: "3.3.6", why: "No row, data or flow was ever built; 1.3 On tap's automatic media buttons cover it unless a per-place hand order is wanted (editor.md §8 #10). Card and Guide script are renumbered 3.3.6 and 3.3.7.", proposal: "§8 #10" },
  { id: "lenses", name: "3.3.10 Lenses", was: "3.3.10", labPart: "m5", why: "A summary that repeated each item's Interests row (call 75); folded into 3.3.1 › Its facts › Interests (P6). Closes the 3.3.9 hole.", proposal: "P6" },
  { id: "views", name: "What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11)", was: "1.1, 1.2", why: "One view, 0.3 Profile differences, filters by option; the scope bar's ⚠ n empty and the varies mark cover the rest (editor.md §8 #10).", proposal: "§8 #10" },
  { id: "try", name: "Try as a visitor", was: "1.1", why: "Never in src/; the scope bar previews any visitor's options on the phone.", proposal: "§8 #10" },
  { id: "emphasis", name: "Interests: the emphasis rule", was: "1.1", why: "Covered by 2.6 › Markers by the visit's interest (mk:rank); the interests themselves are 8.2's.", proposal: "Gap C" },
  { id: "interestlabel", name: "Each category's interest label", was: "2.1", why: "Interests are 8.2's kind Interest (E7, P10.7t).", proposal: "P17" },
  { id: "d31", name: "Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3)", was: "2.2, 4.3, 4.6, 1.3", why: "D31's per-feature depth cells, never built, superseded by Depth's importance model (1.1 Tells, Places, Prepared beyond). Pointing › How many stays (a plain number).", proposal: "P15" },
  { id: "ornaments", name: "Ornaments by audience", was: "4.4", why: "A design value varying by audience, against call 37 a (design varies only by Style and Mode).", proposal: "P15" },
  { id: "badges", name: "Album › Badges", was: "1.3", why: "No code holds D.wall.badges; the badges became 6.2's Medals.", proposal: "P13" },
  { id: "collections", name: "Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0)", was: "6.2, 1.3, 6.0", why: "Overtaken by the Album's passive Sets (from sections) and 6.2's Medals.", proposal: "§8 #10" },
  { id: "handgestures", name: "Settings: Detail level · hand gestures; Policy: Hand tracking used", was: "1.3, 1.5", why: "Detail level is Depth (already in Settings); mid-air hand gestures are out of v1 (merge plan item 226).", proposal: "P17" },
  { id: "mapdirections", name: "3.3.4 Map and directions", was: "3.3.4", why: "The Today Map block reads the place's spot from 3.3.1 › Today (one source with Today's city).", proposal: "P17" },
  { id: "pins", name: "2.6 › Today's city · Pins (By today's state · By fate)", was: "2.6", why: "Removed in v2.38.0: the pins carry the wall's one condition scale (2.4).", proposal: "log 2.38.0" },
  { id: "tod", name: "5.2 › The time of day (tod:looks)", was: "5.2", why: "Retired in v2.31.0 into Looks by kind's Time of day looks.", proposal: "log 2.31.0" },
  { id: "minutes", name: "1.1 › About minutes · Stops at most · A stop's telling at most", was: "1.1", why: "Retired by Depth (P10.7t): the fill block by block replaces the budgets.", proposal: "log (P10.7t)" },
  { id: "timegames", name: "3.1 › Time › Games through time's own switches (D.wall.time.games)", was: "3.1", why: "Retired in v2.30.0: the two games are 6.2's; 3.1.4 keeps a passive line.", proposal: "log 2.30.0" },
  { id: "unitybeside", name: "Unity's Marker, Badge, Outline and Marker effects sections drawn beside the new rows", was: "2.4", labPart: "g:1 g:3 g:4 g:5", why: "Ported into 2.1's categories, 2.4's Condition scale and 2.4's marker effect looks; never drawn beside them (v2.15.0's own rule).", proposal: "P14" }
];
const RENAMED = [
  { from: "Visit length (Quick · Classic · Deep)", to: "Depth (Quick · Normal · Deep)", note: "The Lab's data key for Normal stays `classic`; Unity's enum is Normal (no shim).", proposal: "P16" },
  { from: "Classic (the marker look)", to: "Pin", note: "So \"Classic\" names nothing.", proposal: "P16" },
  { from: "Topics", to: "Interests", note: "In 3.3.6, 3.3.7, 4.7, 6.1 and 2.6; \"topic routes\" are interest routes. The Lab's labels still say topic in places.", proposal: "P6" },
  { from: "Feedback events (1.4)", to: "Cues (D.app.cues)", note: "1.7's D.app.feedback is the Feedback domain.", proposal: "P7" },
  { from: "Feedback (the block kind)", to: "Was this useful?", note: "Key `feedback` unchanged.", proposal: "P7" },
  { from: "Theme · Family · Explorer", to: "Style · Fun · Expert", note: "Today's words in the scope bar and the cell keys.", proposal: "P3" },
  { from: "3.3.7 Card", to: "3.3.6 Card", note: "3.3.6 Buttons on tap retired.", proposal: "§8 #10" },
  { from: "3.3.8 Guide script", to: "3.3.7 Guide script", note: "Follows 3.3.6.", proposal: "§8 #10" },
  { from: "4.0 Test", to: "4.8 Test", note: "Each tab's Test node last.", proposal: "P23" }
];
const MOVED = [
  { what: "The wall's parts", from: "3.1", to: "3.1.1-3.1.6", proposal: "P4" },
  { what: "Cut into N sections (wall:sections)", from: "3.1", to: "3.2", proposal: "P5" },
  { what: "Shared play and Roles (exp:sharedplay)", from: "6.0", to: "1.8 Together", proposal: "P8" },
  { what: "Azu's offers (exp:offers)", from: "6.0", to: "7.4", proposal: "P9" },
  { what: "What next?'s sections", from: "7.2 › The tour's end (s7end)", to: "1.3 › What next?", proposal: "P10" },
  { what: "Guess the year on the tour", from: "7.3", to: "6.2 › Guess the year (mode On the tour); its questions to the question record", proposal: "P11" },
  { what: "During a tour: the rest of the wall", from: "1.5 (pol:fx)", to: "7.2 › In the world", proposal: "P12" },
  { what: "A quiz's wait (s7coach)", from: "7.2", to: "7.3", proposal: "P12" },
  { what: "Today's city", from: "2.6 › Wall mini-map", to: "1.3 › Today's city (2.6 keeps a reference)", proposal: "P20" },
  { what: "The mascot's foldouts", from: "7.1", to: "7.1.1-7.1.6", proposal: "P19" },
  { what: "Lenses' Interests roll-up (m5)", from: "3.3.10", to: "3.3.1 › Its facts › Interests", proposal: "P6" },
  { what: "Test", from: "4.0 (first)", to: "4.8 (last)", proposal: "P23" }
];

/* the Lab's TODO lines, each retagged (P17): the row (or retired entry) it became */
const TODO_MAP = {
  "What an audience changes (V8): its own values across the wall": "retired:views",
  "What a visit length changes (V11)": "retired:views",
  "Interests: the emphasis rule (glow and ★ on markers, first among pointers)": "retired:emphasis",
  "What a theme changes (V9): Premium's or Playful's own values across the wall": "retired:views",
  "Playful's doodles in UI icons (W's kids kit)": "1.2:Playful's doodles in UI icons",
  "The action bar's look": "1.2:The action bar's look",
  "Main AR screen: the Mini player's place": "1.3:The Mini player's place",
  "Explore menu: Games and Moments, the order by audience, Longest tour": "1.3:Games · the order by audience",
  "Album: the Collection games (6.2)": "retired:collections",
  "Settings and You: Downloads, Detail level, Sound of the place, hand gestures": "1.3:Downloads · Sound of the place",
  "UI sounds, the look assets": "1.4:UI sounds",
  "Feedback events: a named event, its haptic and sound": "1.4:Cues",
  "The audio mix: the voice ducks music and the sound of the place": "1.4:The audio mix",
  "Device tier, battery saver, the budget rules": "1.5:Device tier, battery saver, the budget rules",
  "The second reviewer": "1.5:The second reviewer",
  "The pack tier budgets and the Wi-Fi rule": "1.5:The pack tier budgets and the Wi-Fi rule",
  "Hand tracking used": "retired:handgestures",
  "Social switches and moderation": "1.5:Social switches and moderation",
  "App-level Media here: uses that play on every wall": "1.6:App-level Media here",
  "App media: the media several walls share": "1.6:App media",
  "Cross-wall routes, a read-only list": "1.6:Cross-wall routes",
  "Each category's keywords": "2.1:Each category's keywords",
  "Each category's interest label": "retired:interestlabel",
  "Shown at rest: a level's POIs before a tap, by visit length": "retired:d31",
  "The tag looks, one family: label, chip, card, immersive, panel": "2.3:The tag looks",
  "A region look's media fill: fit, opacity, plays": "2.4:A region look's media fill",
  "The wall's default label and tag picks": "2.4:The wall's default label and tag picks",
  "Symbols: the wall's set and the outline ring sprites": "2.4:Symbols",
  "Voice indicator": "2.6:Voice indicator",
  "Minimap: size, projection, bounds": "2.6:Minimap: size, projection, bounds",
  "The simulated alignment error": "retired:test27",
  "Notes on the Style and Precision views": "retired:test27",
  "Name and config": "3.1.1:Name and config",
  "Tracking: map, reference photo, QR code, fine-lock photos": "3.1.2:The Immersal map, reference photo, QR code, fine-lock photos",
  "The measured alignment error and field-test results": "3.1.2:The measured alignment error and field-test results",
  "Quieter overrides (quiet hours)": "3.1.1:Quieter overrides",
  "Rights and permissions": "3.1.1:Rights and permissions",
  "Sources: the wall's bibliography": "3.1.1:Sources",
  "Start from a kit": "3.1.1:Start from a kit",
  "Other shapes: a line or a point; drawn with handles on the wall": "3.2:Other shapes",
  "Its Media": "*",
  "On the wall: its Media here": "3.2:Its Media · On the wall",
  "Name and summary, in every language": "3.3.1:Name and summary",
  "Level": "3.3.1:What it is",
  "Readiness: Ready or Coming soon": "3.3.1:Readiness",
  "Condition": "3.3.1:What it is",
  "Takes part in search, the minimap and pointers": "3.3.1:Takes part",
  "Position and facing": "3.3.2:Position and facing",
  "The Verified lock": "3.3.2:The Verified lock",
  "Region shapes and knots": "3.3.2:Region shapes and knots",
  "Label look": "3.3.3:Label look",
  "Badge category and custom symbol": "3.3.3:Badge category and custom symbol",
  "Map and directions": "retired:mapdirections",
  "Add · Move up": "3.3.4:Add · Move up",
  "A Media here's placement and links": "3.3.5:Each use",
  "Automatic or By hand": "retired:buttons",
  "Shown or hidden on this POI": "retired:buttons",
  "Each button cell's look": "retired:buttons",
  "Media here cells and their links": "3.3.6:Media here cells",
  "The Sources block": "3.3.6:The Sources block",
  "A Knowledge Check's picks from the question banks": "3.3.6:A Knowledge Check's picks",
  "The tour's end's own questions for this place": "3.3.7:The tour's end's own questions",
  "Sound: the named sound for each card event": "4.1:Sound",
  "Place in AR's default distance and height": "4.3:Place in AR's default distance and height",
  "Ornaments: Stickers, Base or Off, by theme and audience": "retired:ornaments",
  "Block templates": "4.5:Block templates",
  "Page templates for experience pages": "4.5:Page templates",
  "Deep dive row, shown by visit length": "retired:d31",
  "Group by home; chips: type, review, Unused, AI-made, licence; search": "5.1:Group by home · chips · search",
  "Bulk review and licence": "5.1:Bulk review and licence",
  "The video player's options": "5.2:The video player's options",
  "The wall reveal's looks": "5.2:The wall reveal's looks · the sound of the place's look",
  "The sound of the place's look": "5.2:The wall reveal's looks · the sound of the place's look",
  "Each media kind's default look pick, by theme and audience": "5.2:Each media kind's default look pick",
  "The framework's stock media, read only": "5.3:The framework's stock media",
  "The framework's kits, read only": "5.4:The framework's kits",
  "The wall's own kits": "5.4:The wall's own kits",
  "What is offered before the visit": "5.5:What is offered before the visit",
  "The label rules' rows (the rule is fixed today: a reconstruction's label, the AI mark)": "5.6:The label rules",
  "The partners: name, logo, reuse terms": "5.6:The partners",
  "The credits page's contents": "5.6:The credits page's contents",
  "The assistant's jobs and guardrails": "5.7:The assistant's jobs and guardrails",
  "Written routes from scratch (Add a route, its stops picked)": "6.1:Written routes from scratch",
  "Its stops' own lines and a page of blocks": "6.1:Its stops' own lines and a page of blocks",
  "Routes that cross walls": "6.1:Routes that cross walls",
  "Expert's quest, “The merchant's lost letter” (optional)": "6.2:Expert's quest",
  "Written hunts beside the automatic one; places as finds": "6.2:Written hunts",
  "Collections: Playful's tile album as a game, its reward and sticker": "retired:collections",
  "Each game's page and icon": "6.2:Each game's page and icon",
  "How one starts: a date (E9)": "6.3:How one starts: a date",
  "Shared: several phones (E8)": "1.8:A moment shared by several phones",
  "A panel's caption: Fun's speech bubbles, Expert's dates": "6.4:A panel's caption",
  "Music tracks and voice recordings here (their records are Library › 5.1's today)": "7.0:Music tracks and voice recordings",
  "Add": "7.0:Add",
  "Seasonal looks and when they apply": "7.1.1:Seasonal looks",
  "Its portrait in the action bar and the Mascot peek": "7.1.1:Its portrait in the action bar · the Mascot peek",
  "The coach mark": "7.4:The coach mark",
  "Ready for visitors: alt text and captions, N of M": "8.1:Ready for visitors: alt text and captions"
};
/* "Its Media" appears on several nodes: each node's own row */
const TODO_MEDIA = { "3.2": "3.2:Its Media · On the wall", "6.1": "6.1:Its Media", "6.2": "6.2:Its Media" };

/* ---------- 6. build ---------- */
const slug = (s) => String(s).toLowerCase().normalize("NFKD").replace(/[^\w\s-]/g, " ").replace(/\s+/g, "-").replace(/-+/g, "-").replace(/^-|-$/g, "").slice(0, 48);
const ids = new Set(), byNumber = {}, rowsByNode = {};
let nRows = 0, nLog = 0, nNodes = 0;
const errs = [];
/* "the author's (i) text ¶ a note for the developer": the help is what the Editor shows; the note (the clean-up's why, the Lab's own
   names) never reaches the author */
function splitNote(h) { const i = (h || "").indexOf(" ¶ "); return i < 0 ? [h || "", null] : [h.slice(0, i), h.slice(i + 3)]; }
function uid(base) { let id = base, i = 2; while (ids.has(id)) id = base + "-" + i++; ids.add(id); return id; }
function blockOf(owner, given) { return given ? given.replace(/^after-the-pilot$/, "after the pilot") : BLOCK_OF[owner]; }
function buildRow(r, node, parentId) {
  const o = r.o, owner = o.owner || node.owner, st = o.st || (node.status === "later" ? "later" : node.status === "unity" ? "unity" : "decided");
  if (!STATUS[st]) errs.push("row " + r.name + ": bad status " + st);
  const id = uid((parentId || node.id) + "." + slug(r.name));
  const row = { id, name: r.name, kind: o.kind || "row", status: STATUS[st] };
  if (o.flag || node.flag) row.flag = o.flag || node.flag;
  if (owner !== node.owner) row.owner = owner;
  if (r.data) row.data = r.data;
  row.part = o.part || (node.parts[0] && node.parts[0].id) || null;
  if (o.to) row.to = o.to;
  const hn = splitNote(r.help);
  row.help = hn[0];
  if (hn[1]) row.note = hn[1];
  if (st !== "decided" || o.block) row.block = blockOf(owner, o.block || node.blockRaw);
  if (o.log) { row.addedFromLog = o.log; nLog++; }
  nRows++;
  (rowsByNode[node.number] = rowsByNode[node.number] || []).push(row);
  if (r.rows.length) row.rows = r.rows.map((c) => buildRow(c, node, id));
  return row;
}
function buildNode(n, tab, parent) {
  nNodes++;
  const owner = n.owner || (parent && parent.owner) || tab.owner;
  const id = uid((parent ? parent.id : tab.id) + "." + slug(n.name));
  const st = n.status || "decided";
  const node = { id, number: n.number, name: n.name, role: n.role || "", owner, status: STATUS[st] };
  if (n.flag) node.flag = n.flag;
  if (n.was) node.was = n.was;
  node.sub = n.sub || "";
  if (n.help) { const hn = splitNote(n.help); node.help = hn[0]; if (hn[1]) node.note = hn[1]; }
  node.block = n.block || BLOCK_OF[owner];
  if (n.list) node.list = n.list;
  if (n.data) node.data = n.data;
  if (n.unity) node.unity = n.unity;
  if (n.tool) node.unityTool = n.tool;
  node.test = owner === "lab" ? "the Lab's own (never in Unity)" : "its Test sub-foldout (DomainTest) and each row's demo hook";
  if (n.never) node.never = n.never;
  node.lab = { node: n.lab === undefined ? n.number : n.lab };
  node.parts = (n.parts || []).map((p) => {
    const q = { id: p.id, name: p.name, status: STATUS[p.st || (st === "later" ? "later" : st === "unity" ? "unity" : "decided")] };
    if (p.flag) q.flag = p.flag;
    if (p.owner) q.owner = p.owner;
    if (p.lab) q.lab = p.lab.split(","); else if (!NEW_PARTS.test(p.id)) q.lab = [p.id];
    if (p.was) q.was = p.was;
    return q;
  });
  const ctx = { id, number: n.number, owner, status: st, flag: n.flag, parts: node.parts, blockRaw: n.block };
  node.rows = n.rows.map((r) => buildRow(r, ctx));
  if (n.nodes.length) node.nodes = n.nodes.map((c) => buildNode(c, tab, node));
  byNumber[n.number] = node;
  return node;
}
const out = {
  format: "TileStories.EditorIndex", formatVersion: 1, indexVersion: "0", date: "2026-11-30",
  about: "The POI Editor's one tree: every tab, node and row, with its owner domain, help, data key, part and status. Source of truth from Unity M1 on; EDITOR_INDEX.md's tree section is generated from it (render_index.py).",
  exportedFrom: { lab: "proj_guides/_4.2_TileStories_Lab/lab_src/src/editor/tree.js (ED_TABS, ED_NODES, ED_PLAN)", cleanup: "proj_guides/_6.0_Unity_Plan_Inputs/editor.md (P1-P24, §8 as recommended)", log: "EDITOR_INDEX v2.21.0-v2.38.0 and merge plan item 231 (2.39.0, proposed)", exporter: "export_from_lab.js (one-time)" },
  legend: {
    status: { decided: "settled in the Lab (data shape, rows, flow, look, Unity path): build it as written", "Unity-only": "Unity holds it already or builds it its own way (no Lab design: drawn locked or absent in the Lab)", later: "Unity backlog: not designed in the Lab; its block says when" },
    role: { "[D]": "definitions", "[I]": "instances", "[V]": "a view (stores nothing)", "[R]": "rules" },
    flag: { DEV: "a developer row that also exists in Unity; never shipped to visitors", LAB: "only the Lab has it; Unity never builds it (its replacement is named)" },
    help: "the (i) text the author reads in the Editor", note: "for the developer only: the clean-up's why, the Lab's own names; never shown to the author",
    kind: { row: "a row", group: "a group of rows", list: "an accordion of items (its collapsed rows are the list)", ref: "a reference row: read only, Edit in … › to its home", view: "a view over other homes", passive: "a read-only declaration or line", action: "a button", words: "an Aa word bar" },
    owner: DOMAINS, block: "the Unity milestone that builds it (_6.0 plan §4)", part: "the id of the hand-written part that draws the row (the Lab's edPart / foldout id; Unity registers a drawer by the same id)", addedFromLog: "the old index version whose log alone recorded the row (missing from the old §4)"
  },
  tabs: TABS.map((t) => {
    const tab = { id: t.id, number: t.number, name: t.name, labTab: t.labTab, owner: t.owner, line: t.line };
    if (t.help) tab.help = t.help;
    tab.nodes = t.nodes.map((n) => buildNode(n, t, null));
    return tab;
  }),
  retired: RETIRED, renamed: RENAMED, moved: MOVED, labTodos: []
};

/* ---------- 7. checks ---------- */
const placed = new Set();
const walkN = (n) => { n.parts.forEach((p) => { placed.add(p.id); (p.lab || []).forEach((l) => placed.add(l)); }); (n.nodes || []).forEach(walkN); };
out.tabs.forEach((t) => t.nodes.forEach(walkN));
RETIRED.forEach((r) => (r.labPart || "").split(" ").filter(Boolean).forEach((l) => placed.add(l)));
const missing = labIds().filter((i) => !placed.has(i));
if (missing.length) errs.push("Lab parts not placed or retired: " + missing.join(", "));
const rowNames = {};
Object.keys(rowsByNode).forEach((num) => rowsByNode[num].forEach((r) => { rowNames[num + ":" + r.name] = r.id; }));
const retiredById = {}; RETIRED.forEach((r) => { retiredById[r.id] = r; });
LAB_TODOS.forEach((t) => {
  let to = TODO_MAP[t.text];
  if (to === "*") to = TODO_MEDIA[t.node];
  let now = null;
  if (!to) errs.push("TODO not retagged: " + t.node + " " + t.text);
  else if (to.startsWith("retired:")) { const k = to.slice(8); if (!retiredById[k]) errs.push("TODO retired to an unknown entry: " + k); else now = "retired:" + k; }
  else { now = rowNames[to]; if (!now) errs.push("TODO maps to no row: " + to); }
  out.labTodos.push({ labNode: t.node, text: t.text, labRound: t.round, now });
});
const walkTo = (rows) => rows.forEach((r) => { if (r.to && !byNumber[r.to]) errs.push("reference to a missing node: " + r.id + " → " + r.to); if (r.rows) walkTo(r.rows); });
Object.values(byNumber).forEach((n) => walkTo(n.rows));
const count = (k) => { let c = 0; Object.values(rowsByNode).forEach((rs) => rs.forEach((r) => { if (r.status === k) c++; })); return c; };
out.counts = { tabs: out.tabs.length, nodes: nNodes, rows: nRows, rowsAddedFromLog: nLog, decided: count("decided"), unityOnly: count("Unity-only"), later: count("later"), retired: RETIRED.length, labTodos: LAB_TODOS.length, labParts: labIds().length };
if (errs.length) { console.error("EXPORT FAILED\n- " + errs.join("\n- ")); process.exit(1); }
fs.writeFileSync(OUT, JSON.stringify(out, null, 1) + "\n", "utf8");
console.log("EditorIndex.json written:", JSON.stringify(out.counts));
