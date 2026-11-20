/* The Editor's tree: the one registry of its tabs, its nodes and where every module's part sits (EDITOR_INDEX.md v2.3 §0 and §4,
   EDITOR_MIGRATION_MAP.md §2.2). This is the only place an Editor order is written: the tab buttons, each tab's first line, each node's
   number and title, the parts of each node, in order, and each node's TODO lines (its parts not built yet). Modules keep making their
   foldouts and rows; the engine (editor/plan.js) places them here and draws each tab as an outline (EDITOR_INDEX §0.1).
   A new row: add it to a foldout its module owns, then place that foldout (or the row, by its key) on its node below; a new node is
   added to EDITOR_INDEX.md first (merge plan call 19). A round that builds a part drops that part's TODO line from its node here.
   Unity: the POI Editor's tabs and their Foldouts, in this order.

   ED_TABS: {id, label, cls (the button's colour class), line (the tab's first line, EDITOR_INDEX §0.2 word for word), help (its (i): what
   the tab's old intro said that the line does not), src (the tab's own document), head / tail (parts drawn above / under the nodes),
   first (nodes drawn before the others: a node that borrows rows from another's parts), after (the pipe its joiners fill once placed)}.
   ED_NODES: {id, tab, title, sub, fo (a foldout of today kept as the node, so its open state, word owner and tests hold; else
   "n:<id>"), parent (a node inside a node), planned (the round that builds it: nothing of it is built), todo ([[part, round]]: each
   part of the index's "Owns" cell not built yet, with the round that builds it: P3.3b1, P3.3b2, P3.4, P3.5b, P4, P4.0, P5, P5.3, P6, after P6,
   after the merge, or Unity), list, items and counts (a list node, Places' three: its heading's name, the edList id of its items, the
   module's: each item a level-2 line, the one being edited holding the node's parts; the words of its count, one and many)}.
   ED_PLAN: each node's parts, in order (plan.js, edPlace):
     {all:id}                 every part of that foldout's body, in order (the node that keeps a foldout of today)
     {fo:id[,src]}            a foldout, whole (it keeps its id; src names another document: card, guide, library, marker, app, global, words)
     {part:id}                a part drawn alone (edPart): a small part another tab draws, without building that tab's document
     {fo:id,t,s,parts,deep}   a foldout made here with these parts (deep: it opens one level later, an Editor or developer part)
     {fo:id,add:parts}        a foldout of today with more at its end
     {from:id[,src,borrow]}   the foldout whose rows the next parts take (borrow: leave the foldout itself where it is)
     "Label" / {row:key}      a row of the current foldout, by its label / by its key (rowKey: its @path); {row:/re/} every row whose key matches
     {ref:path,to:node,label,at} a reference row: the value read only, and "Edit in … ›" to the node that owns it (at: the foldout it opens)
     {words:o}, {cls:c}, {drop:c}, {h,s,lab}, {rules:1}   an owner's Aa bar, a node by its class, nodes left out, a heading, the tour's fixed rules */
var ED_TABS=[
  {id:"app",label:"App",cls:"ap",src:"app",line:"The app around every wall: profiles, the design system, the screens, sound and policy. A wall's own values are in Places › The wall.",
    help:"The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them."},
  {id:"global",label:"Marker Config",cls:"g",src:"global",line:"How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall.",
    help:"It also holds how a visitor finds the markers: search, filters and the minimap (2.6 Select, Filter & Search). Its sections are Unity's existing ones; the Lab draws them locked until P4 ports them."},
  {id:"places",label:"Places",cls:"s",src:"marker",line:"The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library.",
    help:"Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows."},
  {id:"card",label:"Detail Card",cls:"c",src:"card",line:"The design every card and page follows. A place's blocks and words are in Places › its POI › Card.",
    help:"Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.7 Card (a place's blocks and their pages' content). Opening any part shows it on the phone."},
  {id:"library",label:"Library",cls:"lib",src:null,line:"All the wall's media in one view, the media looks, and the packs, credits and authoring rules. A file is edited in its home's Media."},
  {id:"exp",label:"Experiences",cls:"exp",src:null,line:"Routes, games and moments across places, in an order or with a goal. The places themselves are in Places."},
  {id:"guide",label:"Guide",cls:"gd",src:"guide",line:"The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script.",
    first:["7.6"],after:"edGuide.html",tail:[{part:"guide:json"}]},
  {id:"words",label:"Languages & Terms",cls:"w",src:"words",line:"The wall's languages and its shared words. Every other word is edited where it is used.",
    help:"The terms are one list the search and the card both read. The Texts check lists every text of the wall: a text edited there is the same value as at its part."}];
var ED_NODES=[
  {id:"1.1",tab:"app",title:"Profiles",sub:"the audiences and the visit lengths a visitor picks, each defined once",fo:"ap:prof",
    todo:[["What an audience changes (V8): its own values across the wall","P3.5b"],["What a visit length changes (V11)","P3.5b"],["Interests: the emphasis rule (glow and ★ on markers, first among pointers)","P4"]]},
  {id:"1.2",tab:"app",title:"Design system",sub:"the theme and mode, depth and motion, the shared UI components, the ThemeAsset's additions",
    todo:[["What a theme changes (V9): Premium's or Playful's own values across the wall","P3.5b"],["Playful's doodles in UI icons (W's kids kit)","P4"],["The action bar's look","P4"],["The Reconstruction label and its “How we know” sheet","P5.3"]]},
  {id:"1.3",tab:"app",title:"Screens",sub:"the screens around the wall: Onboarding, Settings and You",
    todo:[["Start: loading lines, its words, its picture","P4"],["Onboarding's pages: hello, how long, the theme, interests, the camera","P4"],["Main AR screen: the action bar, the finding parts' places, Where am I, Help, Pointing, Zoom buttons","P4"],
      ["On tap: the default layout, the button order, its looks","P4"],["Coming soon on the wall","P4"],["Explore menu: entries, order, Longest tour","P4"],["Capture and share","after P6"],["Album: Collection games and stickers","P4"]]},
  {id:"1.4",tab:"app",title:"Sound and haptics",sub:"haptics, UI sounds and the feedback events",
    todo:[["UI sounds, the look assets","P4"],["Feedback events: a named event, its haptic and sound","P4"],["The audio mix: the voice ducks music and the sound of the place","P4"]]},
  {id:"1.5",tab:"app",title:"Policy",sub:"what plays at once: overlapping sounds, earbuds, the locked screen",
    todo:[["Showcase moments at once, loops in view","P4.0"],["Device tier, battery saver, the budget rules","P4.0"],["The visitor gate (read only)","P4.0"],["The second reviewer","P5.3"],
      ["The pack tier budgets and the Wi-Fi rule","P5.3"],["Hand tracking used","P5"],["Social switches and moderation","after the merge"]]},
  {id:"1.6",tab:"app",title:"On every wall",sub:"app-level media and the media several walls share",planned:"P5.3",
    todo:[["App-level Media here: uses that play on every wall","P4.0"],["App media: the media several walls share","P5.3"],["Cross-wall routes, a read-only list","P4"]]},
  {id:"2.1",tab:"global",title:"Categories",sub:"the category table: label, colour, symbol, keywords, interest label",planned:"P4",
    todo:[["The category table: label in every language, colour, symbol, keywords","P4"],["Each category's interest label","P4"]]},
  {id:"2.2",tab:"global",title:"Hierarchy Levels",sub:"what shows at each level of the wall",fo:"g:6",
    todo:[["Shown at rest: a level's POIs before a tap, by visit length","P4"]]},
  {id:"2.3",tab:"global",title:"Labels and tags",sub:"the marker label looks and the tag looks",fo:"g:0",
    todo:[["The tag looks, one family: label, chip, card, immersive, panel","P4"]]},
  {id:"2.4",tab:"global",title:"Markers",sub:"the marker looks, the badge, the outline and the marker effects",
    todo:[["Region looks, with their fill's media options","P4"],["The wall's default picks: point, region, label, tag, On-tap layout","P4"],["Symbols: the wall's set and the outline ring sprites","P4"]]},
  {id:"2.5",tab:"global",title:"Orientation · LOD · Zoom · Displacement",sub:"how markers face, thin out, zoom and make room"},
  {id:"2.6",tab:"global",title:"Select, Filter & Search",sub:"selection, search, filters, results, minimap, voice, keyword fields",fo:"g:10",
    todo:[["Results panel and the no-results messages","P4"],["Recent searches and search suggestions","P4"],["Voice indicator","P4"],["Minimap: dots, size, projection, bounds","P4"]]},
  {id:"2.7",tab:"global",title:"Test",sub:"the Lab's simulated alignment error and the Style and Precision views",planned:"P4",
    todo:[["The simulated alignment error","P4"],["Notes on the Style and Precision views","P4"]]},
  {id:"3.1",tab:"places",title:"The wall",sub:"the wall's own: its media and its theme over the app's default",list:"The wall",items:"places:wall",counts:["wall","walls"],
    todo:[["Name and config","P4"],["Tracking: map, reference photo, georeference, QR code, fine-lock photos","Unity"],["The measured alignment error and field-test results","Unity"],["Safe standing spots","P4"],
      ["Budget: its value and meter","P4.0"],["Quieter overrides (quiet hours)","P4.0"],["Rights and permissions","P5.3"],["Sources: the wall's bibliography","P5.3"],["Start from a kit","after P6"],
      ["On the wall: Media here","P4.0"],["Everything on this wall (V4)","P4.0"],["Questions about several places","P4"]]},
  {id:"3.2",tab:"places",title:"A zone",sub:"a shape with no card: its media, on the wall",planned:"P4",list:"Zones",
    todo:[["A zone's name and shape: area, line or point","P4"],["Its Media","P5.3"],["On the wall: its Media here","P4.0"]]},
  {id:"3.3",tab:"places",title:"A POI",sub:"one place: its identity, card, guide script, audiences and lenses",list:"POIs",items:"places:pois",counts:["POI","POIs"]},
  {id:"3.3.1",tab:"places",parent:"3.3",title:"Identity",sub:"what the place is: name, category, Solemn point",
    todo:[["Name and summary, in every language","P4"],["Category, level, keywords","P4"],["Readiness: Ready or Coming soon","P4"],["Condition","P4"],["Takes part in search, the minimap and pointers","P4"]]},
  {id:"3.3.2",tab:"places",parent:"3.3",title:"Position and shape",sub:"position, facing, the Verified lock, region shapes",planned:"P4",
    todo:[["Position and facing","P4"],["The Verified lock","P4"],["Lat / lon, derived","P4"],["Region shapes and knots","P4"]]},
  {id:"3.3.3",tab:"places",parent:"3.3",title:"Marker look",sub:"its picks: point, region and label looks, badge, symbol, On-tap layout",planned:"P4",
    todo:[["Layers over its level's","P4"],["Point, region and label looks","P4"],["Badge category and custom symbol","P4"],["On-tap layout","P4"]]},
  {id:"3.3.4",tab:"places",parent:"3.3",title:"Media",sub:"the files and components made for this place, each with its record",planned:"P5.3",
    todo:[["The files and components made for this place","P5.3"],["Each file's record and each component's configuration","P5.3"],["Map and directions","P5"],["Add · Move up","P5.3"]]},
  {id:"3.3.5",tab:"places",parent:"3.3",title:"On the wall",sub:"this place's media shown on the wall",planned:"P4",
    todo:[["This place's Media here: its look, intensity, placement, cue, links","P4.0"]]},
  {id:"3.3.6",tab:"places",parent:"3.3",title:"Buttons on tap",sub:"the quick buttons when the marker is tapped",planned:"P4",
    todo:[["Automatic or By hand","P4"],["Shown or hidden on this POI","P4"],["Each button cell's look","P4"]]},
  {id:"3.3.7",tab:"places",parent:"3.3",title:"Card",sub:"its sections, its blocks in order and each block's content",fo:"n:3.3.7",
    todo:[["Each block's and row's Shown","P3.5b"],["Media here cells and their links","P4.0"],["The Sources block","P6"],["A Knowledge Check's picks from the question banks","P6"]]},
  {id:"3.3.8",tab:"places",parent:"3.3",title:"Guide script",sub:"the place's tour, its questions, jokes and the tour's end here",fo:"m3",
    todo:[["Each step's Shown, by audience and visit length","P3.5b"],["The tour's end's own questions for this place","P4"]]},
  {id:"3.3.10",tab:"places",parent:"3.3",title:"Lenses",sub:"which topics each block, row and step is about",fo:"m5"},
  {id:"4.0",tab:"card",title:"Test",sub:"Editor tools, never in the app: the demo card and the preview bar",fo:"s0"},
  {id:"4.1",tab:"card",title:"Card",sub:"how the sheet opens and looks, the next card's peek, the mini player",fo:"s1",
    todo:[["Sound: the named sound for each card event","P4"]]},
  {id:"4.2",tab:"card",title:"Sections",sub:"the card's chapters, one per Navigation Bar item",fo:"s2"},
  {id:"4.3",tab:"card",title:"Blocks",sub:"the element looks, the block layouts, each block kind and the guide's entries on a card",fo:"s3",
    todo:[["The Story block's Story length, by visit length","P3.5b"],["Place in AR's default distance and height","P5"]]},
  {id:"4.4",tab:"card",title:"Motion and card effects",sub:"how parts move and shine: motions, interactions, card effects",fo:"s4",
    todo:[["Ornaments: Stickers, Base or Off, by theme and audience","P3.5b"]]},
  {id:"4.5",tab:"card",title:"Templates",sub:"the card starters a place applies (copied)",
    todo:[["Block templates","P6"],["Page templates for experience pages","P4"]]},
  {id:"4.6",tab:"card",title:"Card Controls",sub:"the parts around the content: bar, top bar, page chrome, locate button",fo:"s5",
    todo:[["Deep dive row, shown by visit length","P6"],["The soon state and its page text","P4"]]},
  {id:"4.7",tab:"card",title:"See it as",sub:"the topics a visitor picks on the card",fo:"s8"},
  {id:"5.1",tab:"library",title:"All media",sub:"every file and component from every home, with its audits",planned:"P5.3",
    todo:[["Every file and component from every home","P5.3"],["Group by home or by what it does; chips: type, review, Unused, AI-made, licence","P5.3"],["Bulk review and licence, the review queue","P5.3"],
      ["The “Ready for visitors · media” line","P5.3"],["Used in N places","P5.3"]]},
  {id:"5.2",tab:"library",title:"Media looks",sub:"each media kind's named looks, in a card",
    todo:[["Each kind's presentation: controls, defaults, gallery layouts, the viewer's and player's options","P5"],["Wall effects' looks: Wall Life, the wall reveal","P4.0"],["A model's look on the wall","P5"],
      ["The sound of the place's look","P4.0"],["Calm, Reduced and a still for each look","P4.0"],["Each kind's default look pick","P4.0"]]},
  {id:"5.3",tab:"library",title:"Framework stock",sub:"the framework's stock media, read only",planned:"P5.3",
    todo:[["The framework's stock media, read only","P5.3"]]},
  {id:"5.4",tab:"library",title:"Wall Kits",sub:"sets of looks and uses copied onto a wall",planned:"after P6",
    todo:[["The framework's kits, read only","after P6"],["The wall's own kits","after P6"]]},
  {id:"5.5",tab:"library",title:"Packs",sub:"what each pack holds and the pack meter",planned:"P5.3",
    todo:[["The packs and what each holds","P5.3"],["What is offered before the visit","P5.3"],["The pack meter","P5.3"]]},
  {id:"5.6",tab:"library",title:"Labels, credits and partners",sub:"the label rules, the partners, the credits page",planned:"P5.3",
    todo:[["The label rules: the Reconstruction label and the AI disclosure","P5.3"],["The partners: name, logo, reuse terms","P5.3"],["The credits page's contents","P5.3"]]},
  {id:"5.7",tab:"library",title:"Authoring",sub:"generation jobs, providers, caps and spend",planned:"after the merge",
    todo:[["Generation jobs and their queue","after the merge"],["Providers, caps and the spend meter","after the merge"],["The style guide and prompt templates","after the merge"],["The assistant's jobs and guardrails","after the merge"]]},
  {id:"6.0",tab:"exp",title:"Shared rules",sub:"the defaults every route and game starts with",planned:"P4",
    todo:[["The defaults every route starts with","P4"],["The defaults of every game of a type","P4"]]},
  {id:"6.1",tab:"exp",title:"Routes",sub:"routes across places: stops, topics, minutes",planned:"P4",
    todo:[["A route's name, type, topics, minutes and icon","P4"],["Its stops: a place, a line, a page of blocks","P4"],["Its Media","P5.3"],["Routes that cross walls","P4"]]},
  {id:"6.2",tab:"exp",title:"Games",sub:"hunts, quiz rallies and Collections",planned:"P4",
    todo:[["Hunts: targets, found by, reward","P4"],["Quiz rallies: which places, scoring","P4"],["Collections: Playful's tile album, its reward and sticker","P4"],["Each game's page and icon","P4"],["Its Media","P5.3"]]},
  {id:"6.3",tab:"exp",title:"Moments",sub:"named orders of existing media",planned:"P4",
    todo:[["Named orders of Media here","P4"],["How one starts: the visitor, a date","P4"]]},
  {id:"7.0",tab:"guide",title:"Media",sub:"the guide's music tracks and voice files, each with its record",planned:"P5.3",
    todo:[["Music tracks and voice recordings, each with its record","P5.3"],["Add","P5.3"]]},
  {id:"7.1",tab:"guide",title:"The mascot",sub:"who it is, its look, voice, speech on screen, captions, manner and moments",fo:"s7mascot",
    todo:[["Seasonal looks and when they apply","P4"],["Its portrait in the action bar and the Mascot peek","P4"]]},
  {id:"7.2",tab:"guide",title:"The tour",sub:"the story told: from the card, focus, the panel, the ways in and its end",fo:"gt1"},
  {id:"7.3",tab:"guide",title:"Games on the tour",sub:"the quiz, Guess the year, Don't say it!, Find it on the wall, the breather",fo:"gd:g:ontour"},
  {id:"7.4",tab:"guide",title:"The mascot speaks up",sub:"tips, remarks, play, walkthroughs and the first pages",fo:"gt4",
    todo:[["The coach mark","P4"]]},
  {id:"7.5",tab:"guide",title:"Ask the mascot",sub:"the visitor's questions: what the visitor sees, what the mascot reads, the engine",fo:"gt3"},
  {id:"7.6",tab:"guide",title:"Test",sub:"Editor tools, never in the app: start the app, the visitor, a simulated visit, the voice test",fo:"gt0"},
  {id:"8.1",tab:"words",title:"Languages",sub:"the wall's languages, for every text",fo:"w1",
    todo:[["Ready for visitors: alt text and captions, N of M","P5.3"]]},
  {id:"8.2",tab:"words",title:"Terms",sub:"the glossary and the search's synonyms, one list",fo:"w2"},
  {id:"8.3",tab:"words",title:"Texts check",sub:"every text of the wall in one list, for translators",fo:"w3"}];
var ED_PLAN={
  "1.1":[{all:"ap:prof"}],
  "1.2":[{fo:"ap:look"},{fo:"ap:depth"},{fo:"ap:fonts"},{fo:"ap:icons"},{fo:"ap:comp"},{fo:"ap:adds"},{fo:"ap:free"}],
  "1.3":[{fo:"n:onb",t:"Onboarding",s:"the first run: who's exploring, where it is asked, the first pages",parts:[{part:"s8onb"},{ref:"D.guidance.kinds",to:"7.4",label:"First pages",at:"gd:g:pages"}]},
    {fo:"n:setyou",t:"Settings and You",s:"what the visitor may change, and the words of its panel",parts:[{fo:"ap:set"},{part:"s8set"},{part:"s5settings"}]}],
  "1.4":[{part:"s4h"}],
  "1.5":[{part:"s1c"}],
  "2.2":[{all:"g:6"}],
  "2.3":[{all:"g:0"}],
  "2.4":[{fo:"g:1"},{fo:"g:3"},{fo:"g:4"},{fo:"g:5"}],
  "2.5":[{fo:"g:2"},{fo:"g:7"},{fo:"g:8"},{fo:"g:9"}],
  "2.6":[{all:"g:10"}],
  "3.1":[{part:"s1m"},{part:"wall:theme"}],
  "3.3.1":[{from:"m3",borrow:true},{row:"D.poi.solemn"}],
  "3.3.7":[{fo:"m0"},{fo:"mcard"},{fo:"mpages"},{fo:"m4"}],
  "3.3.8":[{all:"m3"},{from:"s7end",src:"guide",borrow:true},{h:"The tour's end here",s:"this place's picks after its tour"},{row:/^D\.guide\.(tePicks|teBlock)\./}],
  "3.3.10":[{all:"m5"}],
  "4.0":[{all:"s0"}],
  "4.1":[{all:"s1"}],
  "4.2":[{all:"s2"}],
  "4.3":[{all:"s3"},{fo:"n:guideon",t:"The guide on a card",s:"the Header's Start the guide and the Guide block",parts:[{from:"s7hero",borrow:true},{row:"D.guide.heroButton"},{fo:"s7block"}]}],
  "4.4":[{all:"s4"}],
  "4.5":[{part:"tpl:starters"}],
  "4.6":[{all:"s5"}],
  "4.7":[{all:"s8"},{part:"s8topics"}],
  "5.2":[{fo:"eg:Media",src:"library"},{fo:"eg:Interactive",src:"library"}],
  "7.1":[{from:"s7mascot"},{fo:"s7who"},
    {fo:"gt:look",t:"Look",s:"what the mascot is: its character, its source, its tile or its model",parts:[{from:"s7mascot"},"Character","Mascot source","Glaze","Pattern","Light","Corners","Preview","Model",
      {fo:"gt:tools",t:"Model tools",s:"the 3D model's clips, Import… and a model from a picture (Mascot source = 3D model)",deep:true,badge:LAB_ONLY,parts:["3D model","Play a clip","Import…","Generate from a picture"]}]},
    {fo:"gt:voice",t:"Voice and guide",s:"its voice and who may hear which, its speed, a line with no recording, the answers, the music under it",parts:[{from:"s7vg"},"The voice","Offered to visitors","Coverage","Speaking now","Speeds","Speed",
      "A line with no recording","Voice in this browser","Spoken answer","Voice of the answers","ElevenLabs model",{h:"Music",s:"under the voice"},{from:"s7voice"},"Music bed","Music volume","Under the voice","Track","Credit","Playing now"]},
    {fo:"gt:speech",t:"Speech on screen",s:"how its words show while it speaks: one highlighter, the teleprompter, the bubble, the panels' look",parts:[{from:"s7cap",borrow:true},{cls:"mpspeech"},"Highlight what is read","Highlight style","Trail","Glide",
      {h:"Where the words show",s:"during a tour and outside it"},"Words during a tour","Its height","A tip's bubble",{h:"The panels",s:"the Mini, the open panel and the teleprompter"},"The panels in dark mode","Try"]},
    /* Captions after Speech on screen: it borrows Captions' highlight rows first, so no row is drawn twice */
    {fo:"s7cap"},
    {fo:"gt:manner",t:"Manner",s:"how big, how lively, how it speaks and moves",parts:[{from:"s7mascot"},"Size","Liveliness","Mouth","How it moves","Moods","Where the mascot waits while the words scroll","Tap on the mascot","Try"]},
    {fo:"gt:moments",t:"The mascot's moments",s:"when it introduces itself, and its walk to the wall",parts:[{from:"s7mascot"},"Introduction","Walks to the wall","Try"]},
    {words:"s7mascot"}],
  "7.2":[{rules:1},{fo:"s7auto"},{fo:"s7more"},{fo:"s7focus"},{fo:"s7move"},{fo:"s7coach"},
    {fo:"s7dock",add:[{h:"Tour controls",s:"previous, pause, next, sound, captions, Ask and stop: their words"},{words:"s7tour"}]},
    {fo:"gt:ways",t:"Ways in",s:"how a visitor starts the tour, or picks it up again",parts:[{fo:"s7gbtn"},{fo:"s7hero"},{fo:"s7resume"}]},{fo:"s7end"}],
  "7.5":[{fo:"s7ask",t:"What the visitor sees",s:"the question box, Ask about the view, the answers and how they sound",parts:[{from:"s7ask"},"Answers from",{fo:"s7cam"},{from:"s7agent"},
      "The answers' voice","Link cards","Trace under each answer",{h:"The panel's words",s:"the question box, the mic, Ask's title"},{words:"s7ask"},{h:"The answers' words",s:"under an answer, its chips, its notes"},{words:"s7agent"}]},
    {fo:"gt:know",t:"Knowledge",s:"what the mascot answers from, and what it may do in the app",parts:[{from:"s7agent"},"App context","What is sent",{cls:"agpre"},"Photo of the view","What it reads","General knowledge",
      {h:"Its tools",s:"what it can do in the app"},{cls:"agtools"},"Targets","Actions in the app"]},
    {fo:"s7agent",t:"The engine",s:"the model, its key, its limits and the test console (for the developer)",deep:true,parts:[{from:"s7agent"},{drop:"agh"},"Guide mode",
      {h:"The model"},"Model","Gemini model","Claude API model","Claude tier (published)","Longest answer","Cost",{h:"Inputs"},"Text and voice",
      {h:"Services and keys",s:"this computer's keys",lab:1},{cls:"agstat"},"Paste a key","Test the key",{h:"Limits"},"Model steps","Timeout","Questions a session",{h:"Test console",s:"the scenes, by hand",lab:1},{cls:"agcon"}]}],
  /* the Lab's wall (Ask about the view's Wall (the Lab)) is a stand-in only the Lab has: an Editor tool, so it is here */
  "7.6":[{h:"The Lab's wall",s:"its stand-in for the camera, never in the app"},{from:"s7cam",borrow:true},"Wall (the Lab)",{fo:"s7vtest"}],
  "8.1":[{all:"w1"}],
  "8.2":[{all:"w2"}],
  "8.3":[{all:"w3"}]};
/* the foldout a document draws its parts in (the guide's modules draw theirs inside the Detail Card's Guide section) */
var ED_ROOTS={guide:"s7"};
/* the documents a tab's parts come from (built once per draw): the modules' own drawings, each with its joiners */
var ED_SOURCES={card:function(){return edCardDoc()},guide:function(){return edCardDoc("guide")},library:function(){return edCardDoc("library")},
  marker:function(){return edMarker()},app:function(){return edApp()},global:function(){return edGlobal()},words:function(){return edWords()}};
/* a foldout's open depth when it differs from its place in the tree: an Editor or developer part one level later; an item's groups never by
   level alone (only the self-test's walk, level 9, opens them) */
var ED_DEEP={"gd:visitor":1,"gt:tools":1,s7agent:1};
var ED_DEPTH_RULES=[[/^gd:f:/,function(){return 9}],[/^gd:i:/,function(n){return Math.max(n,3)}]];
/* foldouts taken apart or renamed, and the place a saved open state of each opens now (once) */
var ED_WAS={gt2:"s7mascot",s7tour:"s7dock",s7voice:"gt:voice"};
