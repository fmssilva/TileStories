/* The Editor's tree: the Lab's side of the one index (TileStories/Assets/Framework/PoiEditor/EditorIndex.json, the source of every tab,
   node and row; build.py embeds it as ED_INDEX). The index gives each tab its name and first line, and each node its number, name,
   sub-line, milestone, shown state and TODO lines (its later rows: build.py's ed_index); this file gives only what the Lab draws: the
   tabs' buttons, the nodes in order (a node is the index's node whose lab.node is its id) and where every module's part sits on them
   (ED_PLAN). Modules keep making their foldouts and rows; the engine (editor/plan.js) places them here and draws each tab as an outline
   (EDITOR_INDEX §0.1). A node the Lab draws no part of is one dimmed line with its milestone; a node the index lacks is said in the
   console (test10x fails on it).
   A new row: add it to a foldout its module owns, place that foldout (or the row, by its key) on its node below, and add the row to the
   index (its node, its part). A new node is added to EditorIndex.json first (the developer's decision), then here.
   Unity: the POI Editor's tabs and their Foldouts, in this order (the index's own renderer).

   ED_TABS: {id, cls (the button's colour class), help (its (i): what the tab's old intro said that the line does not), src (the tab's own
   document), head / tail (parts drawn above / under the nodes), first (nodes drawn before the others: a node that borrows rows from
   another's parts), after (the pipe its joiners fill once placed)}; label and line come from the index.
   ED_NODES: {id (the index's lab.node), tab, tabs (a node drawn as tabs: the ED_LISTS id of its tabs and panes; a child's pane names its tab), fo (a foldout of today kept as the node, so its open state, word owner and tests hold; else
   "n:<id>"), parent (a node inside a node), list, items and counts (a list node, Places' three and Experiences' Routes: its heading's
   name, the edList id of its items, the module's: each item a level-2 line, the one being edited holding the node's parts; the words of
   its count, one and many)}; num, title, sub, block, todo and planned (a node with no part drawn here: its milestone) come from the index.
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
var ED_INDEX=__EDINDEX__;
var ED_TABS=[
  {id:"app",cls:"ap",src:"app",first:["1.5"],help:"The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them."},
  {id:"global",cls:"g",src:"global",help:"A mixed tab: 2.7 On tap is the app's (every wall), the rest this wall's. Its sections are Unity's existing ones; the Lab draws them locked until P4 ports them."},
  {id:"places",cls:"s",src:"marker",help:"Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows."},
  {id:"card",cls:"c",src:"card",help:"Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.6 Card (a place's blocks and their pages' content). Opening any part shows it on the phone."},
  {id:"library",cls:"lib",src:null},
  {id:"exp",cls:"exp",src:null},
  {id:"guide",cls:"gd",src:"guide",first:["7.6"],after:"edGuide.html",tail:[{part:"guide:json"}]},
  {id:"words",cls:"w",src:"words",help:"The terms are one list the search and the card both read. The Texts check lists every text of the wall: a text edited there is the same value as at its part."},
  /* tab 9 Publish (round L2d): its nodes are dimmed lines until L2e draws its view (generated from the rows' check) */
  {id:"publish",cls:"pub",src:null}];
var ED_NODES=[
  {id:"1.1",tab:"app",fo:"ap:prof"},
  /* 1.2 Styles (V7a): a tab per style (the scope bar's Theme using it), then Materials and Effects; pane: the tab a child shows in */
  {id:"1.2",tab:"app",tabs:"app:styles"},
  {id:"1.2.1",tab:"app",parent:"1.2",pane:"style",fo:"ap:look"},{id:"1.2.3",tab:"app",parent:"1.2",pane:"style"},{id:"1.2.4",tab:"app",parent:"1.2",pane:"style",fo:"ap:comp"},
  {id:"1.2.7",tab:"app",parent:"1.2",pane:"style",fo:"ap:panels"},{id:"1.2.9",tab:"app",parent:"1.2",pane:"style",fo:"ap:fxdef"},{id:"1.2.8",tab:"app",parent:"1.2",pane:"templates",fo:"ap:tpl"},
  {id:"1.2.10",tab:"app",parent:"1.2",pane:"materials",fo:"ap:mat"},{id:"1.2.5",tab:"app",parent:"1.2",pane:"effects",fo:"ap:motion"},
  /* round WC-L1 (WP-67): the world container, defined on the App tab (a wall only changes it in 2.5) */
  {id:"1.2.11",tab:"app",parent:"1.2",fo:"ap:world"},{id:"1.2.6",tab:"app",parent:"1.2",fo:"ap:free"},
  {id:"1.3",tab:"app"},
  {id:"1.3.1",tab:"app",parent:"1.3",fo:"ap:acts"},{id:"1.3.2",tab:"app",parent:"1.3"},{id:"1.3.3",tab:"app",parent:"1.3",fo:"n:setyou"},
  {id:"1.3.4",tab:"app",parent:"1.3",fo:"ap:main"},{id:"1.3.6",tab:"app",parent:"1.3"},{id:"1.3.7",tab:"app",parent:"1.3",fo:"g:10"},
  {id:"1.4",tab:"app"},{id:"1.5",tab:"app"},{id:"1.6",tab:"app"},{id:"1.7",tab:"app",fo:"ap:feedback"},{id:"1.8",tab:"app",fo:"exp:sharedplay"},
  {id:"1.9",tab:"app"},{id:"1.9.1",tab:"app",parent:"1.9"},{id:"1.9.2",tab:"app",parent:"1.9",fo:"ap:capture"},{id:"1.9.3",tab:"app",parent:"1.9",fo:"ap:album"},
  {id:"2.1",tab:"global",fo:"cat:table"},{id:"2.2",tab:"global",fo:"g:6"},{id:"2.3",tab:"global",fo:"g:0"},{id:"2.4",tab:"global"},{id:"2.5",tab:"global"},
  {id:"2.7",tab:"global",fo:"tap:looks"},
  {id:"3.1",tab:"places",list:"The wall",items:"places:wall",counts:["wall","walls"]},
  {id:"3.1.1",tab:"places",parent:"3.1"},{id:"3.1.2",tab:"places",parent:"3.1",fo:"wall:scale"},{id:"3.1.3",tab:"places",parent:"3.1"},{id:"3.1.4",tab:"places",parent:"3.1",fo:"wall:time"},
  {id:"3.1.5",tab:"places",parent:"3.1"},{id:"3.1.6",tab:"places",parent:"3.1",fo:"wall:questions"},{id:"3.1.7",tab:"places",parent:"3.1",fo:"wall:geo"},
  {id:"3.2",tab:"places",list:"Zones",items:"places:zones",counts:["zone","zones"]},
  {id:"3.3",tab:"places",list:"POIs",items:"places:pois",counts:["POI","POIs"]},
  {id:"3.3.1",tab:"places",parent:"3.3"},{id:"3.3.2",tab:"places",parent:"3.3"},{id:"3.3.3",tab:"places",parent:"3.3",fo:"pl:look"},{id:"3.3.4",tab:"places",parent:"3.3",fo:"pl:mediarefs"},
  {id:"3.3.5",tab:"places",parent:"3.3",fo:"pl:onwall"},
  /* the index's 3.3.6 Card and 3.3.7 Guide script: the Lab keeps their ids (3.3.7, 3.3.8: links and tests name them), the index gives their numbers */
  {id:"3.3.7",tab:"places",parent:"3.3",fo:"n:3.3.7"},{id:"3.3.8",tab:"places",parent:"3.3",fo:"m3"},
  {id:"4.1",tab:"card",fo:"s1"},{id:"4.2",tab:"card",fo:"s2"},{id:"4.3",tab:"card",fo:"s3"},{id:"4.4",tab:"card",fo:"s4"},{id:"4.5",tab:"card"},
  {id:"4.6",tab:"card",fo:"s5"},{id:"4.7",tab:"card",fo:"s8"},{id:"4.9",tab:"card",fo:"cw:onwall"},
  /* the index's 4.8 Test: each tab's Test node last */
  {id:"4.0",tab:"card",fo:"s0"},
  {id:"5.1",tab:"library",fo:"ml:all"},{id:"5.2",tab:"library"},{id:"5.3",tab:"library"},{id:"5.4",tab:"library"},{id:"5.5",tab:"library",fo:"ml:packs"},{id:"5.6",tab:"library"},{id:"5.7",tab:"library"},
  {id:"6.0",tab:"exp"},
  {id:"6.1",tab:"exp",list:"Routes",items:"exp:routes",counts:["route","routes"]},
  {id:"6.2",tab:"exp",list:"Games",items:"exp:games",counts:["game","games"]},
  {id:"6.3",tab:"exp",list:"Moments",items:"exp:moments",counts:["moment","moments"]},
  {id:"6.4",tab:"exp",list:"Stories",items:"exp:stories",counts:["story","stories"]},
  {id:"7.0",tab:"guide"},
  {id:"7.1",tab:"guide",fo:"s7mascot"},
  {id:"7.1.1",tab:"guide",parent:"7.1"},{id:"7.1.2",tab:"guide",parent:"7.1",fo:"gt:voice"},{id:"7.1.3",tab:"guide",parent:"7.1"},
  {id:"7.1.4",tab:"guide",parent:"7.1"},{id:"7.1.5",tab:"guide",parent:"7.1",fo:"gt:gestures"},{id:"7.1.6",tab:"guide",parent:"7.1",fo:"gt:ladder"},
  {id:"7.2",tab:"guide",fo:"gt1"},{id:"7.3",tab:"guide",fo:"gd:g:ontour"},{id:"7.4",tab:"guide",fo:"gt4"},{id:"7.5",tab:"guide",fo:"gt3"},
  {id:"7.6",tab:"guide",fo:"gt0"},
  {id:"8.1",tab:"words",fo:"w1"},{id:"8.2",tab:"words",fo:"w2"},{id:"8.3",tab:"words",fo:"w3"},
  {id:"9.1",tab:"publish",fo:"pub:9.1"},{id:"9.2",tab:"publish",fo:"pub:9.2"},{id:"9.3",tab:"publish",fo:"pub:9.3"},{id:"9.4",tab:"publish",fo:"pub:9.4"},{id:"9.5",tab:"publish",fo:"pub:9.5"},{id:"9.6",tab:"publish",fo:"pub:9.6"},{id:"9.7",tab:"publish",fo:"pub:9.7"}];
/* the nodes the Lab draws as read-only views although the index places no part on them (tab 9 Publish: editor/publish-tab.js) */
var ED_LAB_VIEWS=["9.1","9.2","9.3","9.4","9.5","9.6","9.7"];
/* each tab's name and first line, each node's number, name, sub-line, milestone and TODO lines, from the index (a node it lacks: said) */
ED_TABS.forEach(function(t){var x=ED_INDEX.tabs[t.id];t.label=x?x.name:t.id;t.line=x?x.line:""});
ED_NODES.forEach(function(n){var x=ED_INDEX.nodes[n.id];if(!x){n.title=n.id;console.warn("Editor tree: the node "+n.id+" is not in EditorIndex.json (lab.node)");return}
  n.num=x.n;n.title=x.name;n.sub=x.sub;n.block=x.block;n.shown=x.shown;n.todo=x.todo;n.scope=x.scope;if(!x.drawn&&ED_LAB_VIEWS.indexOf(n.id)<0)n.planned=x.block});
var ED_PLAN={
  /* E1: a part named as its node, or its node's only part, is the node's own body ({all} a document's foldout, {inline} a part drawn
     alone; the node's fo is the part's id): opening a node shows its options, never the same title again */
  "1.1":[{all:"ap:prof"}],
  "1.2.1":[{all:"ap:look"},{fo:"ap:tok"},{fo:"ap:adds"}],
  "1.2.3":[{fo:"ap:fonts"},{fo:"ap:type"},{fo:"ap:icons"},{fo:"ap:frames"}],
  "1.2.4":[{all:"ap:comp"}],
  "1.2.7":[{all:"ap:panels"}],
  "1.2.9":[{all:"ap:fxdef"}],
  "1.2.8":[{all:"ap:tpl"}],
  "1.2.10":[{all:"ap:mat"}],
  "1.2.5":[{all:"ap:motion"},{ref:"D.app.cues.haptics",to:"1.4",label:"The cues: every one, its sound, its haptic and their channels",at:"ap:uicues"}],
  "1.2.11":[{inline:"ap:world"}],
  "1.2.6":[{all:"ap:free"}],
  "1.3.1":[{inline:"ap:acts"}],
  "1.3.2":[{part:"gd:launch"},{part:"ap:start"},{fo:"n:onb",t:"Onboarding",s:"Choose, Who's exploring, the first pages",parts:[{part:"ap:onb"},{part:"s8onb"},{part:"gd:g:pages"}]}],
  "1.3.3":[{fo:"ap:set"},{part:"s8set"},{part:"s5settings"},{part:"set:downloads"},{part:"set:ambience"},{part:"ap:you"},{part:"set:help"}],
  "1.3.4":[{inline:"ap:main"}],
  /* Today's city's switch is drawn with the mini-map (1.3.7 › Wall mini-map) until its own part (M9) */
  "1.3.6":[{part:"ap:explore"},{ref:"D.app.main.minimap.city",to:"1.3.7",label:"Today's city",at:"g:10m"}],
  /* Find: the global document's Select, Filter & Search foldout, whole (its parts keep their ids) */
  "1.3.7":[{from:"g:10",src:"global",borrow:true},{all:"g:10"}],
  "2.7":[{inline:"tap:looks"},{part:"wc:ontap"}],
  "1.8":[{inline:"exp:sharedplay"}],
  /* What next?'s sections are drawn with the tour's end (7.2 › The tour's end) until L11 moves them */
  "1.9.1":[{ref:"D.guide.teSec",to:"7.2",label:"What next?'s sections",at:"s7end"}],
  "1.9.2":[{inline:"ap:capture"},{part:"ap:clip"},{part:"ap:capstory"}],
  "1.9.3":[{inline:"ap:album"}],
  "1.4":[{part:"ap:uicues"},{part:"s4h"}],
  "7.4":[{ref:"D.guidance.kinds",to:"1.3.2",label:"First pages",at:"gd:g:pages"},{part:"exp:offers"}],
  /* Performance (round L2d): the frame guard (drawn in 1.2.5's motion foldout) and Bright light's threshold (1.2.1's looks) borrowed by key */
  "9.1":[{inline:"pub:9.1"}],"9.2":[{inline:"pub:9.2"}],"9.3":[{inline:"pub:9.3"}],"9.4":[{inline:"pub:9.4"}],"9.5":[{inline:"pub:9.5"}],"9.6":[{inline:"pub:9.6"}],"9.7":[{inline:"pub:9.7"}],
  "1.5":[{part:"pol:access"},{part:"pol:fxmasters"},{part:"pol:fx"},{part:"pol:unprompted"},{part:"pol:comfort"},{part:"s1c"},{part:"pol:net"},{part:"pol:packs"},
    {fo:"pol:perf",t:"Performance",s:"the phone's tier, the frame guard, Bright light's threshold",parts:[{from:"ap:motion",borrow:true},{row:/^D\.app\.effectPolicy\.guard\./},
      {from:"ap:look",borrow:true},{row:"D.app.brightLight.threshold"}]}],
  "1.7":[{inline:"ap:feedback"}],
  "2.1":[{inline:"cat:table"}],
  "2.2":[{all:"g:6"},{part:"lv:looks"}],
  "2.3":[{all:"g:0"},{part:"tag:playing"},{part:"lb:numbers"},{part:"wc:labels"}],
  "2.4":[{part:"mk:looks"},{part:"cond:table"},{part:"mk:time"},{part:"mk:rank"},{part:"wc:markers"},{fo:"g:1"},{fo:"g:3"},{fo:"g:4"},{fo:"g:5"}],
  "2.5":[{part:"g:world"},{fo:"g:2"},{fo:"g:7"},{fo:"g:8"},{fo:"g:9"}],
  "6.0":[{part:"exp:shared"},{part:"exp:gamerules"},{part:"exp:suggest"},{part:"exp:storyrules"},
    {fo:"gt:stories",t:"Stories' words",s:"the story words: the kinds, people say, Look up, Another story here, the offer",parts:[{words:"gt:stories"}]}],
  "6.2":[{part:"exp:game"},{part:"exp:challenge"}],
  "6.1":[{part:"exp:route"}],
  "6.3":[{part:"exp:moment"}],
  "6.4":[{part:"exp:story"}],
  "3.3.2":[{part:"pl:shapes"},{part:"pl:geo"}],
  "3.1.1":[{part:"s1m"},{part:"wall:theme"}],
  "3.1.2":[{inline:"wall:scale"}],
  "3.1.3":[{part:"wall:spots"},{part:"wall:leash"}],
  "3.1.4":[{inline:"wall:time"},{part:"wc:patches"}],
  "3.1.5":[{part:"wall:onwall"},{part:"wall:captions"},{part:"wall:underriver"},{part:"wall:all"}],
  "3.1.6":[{inline:"wall:questions"}],
  "3.1.7":[{inline:"wall:geo"}],
  "3.2":[{part:"wall:sections"},{part:"pl:zones"}],
  "3.3.3":[{inline:"pl:look"}],
  "3.3.4":[{inline:"pl:mediarefs"},{part:"pl:make"}],
  "5.1":[{all:"ml:all",src:"library"},{fo:"mk:queue",src:"library"}],
  "5.7":[{fo:"mk:providers",src:"library"},{fo:"mk:kinds",src:"library"},{fo:"mk:caps",src:"library"},{fo:"mk:style",src:"library"},{fo:"mk:templates",src:"library"},{fo:"mk:jobs",src:"library"}],
  "5.5":[{all:"ml:packs",src:"library"},{part:"ml:offer"}],
  "3.3.5":[{inline:"pl:onwall"}],
  "3.3.1":[{from:"m3",borrow:true},{row:"D.poi.solemn"},{h:"What it is",s:"its category, Also, Today and Built"},{part:"pl:cats"},{part:"pl:keywords"},{part:"tags:place"},
    {h:"Its facts",s:"what links it to other places: picked from Languages & Terms › 8.2"},{part:"pl:facts"},{fo:"m5"},{part:"pl:links"}],
  "3.3.7":[{fo:"m0"},{fo:"mcard"},{part:"pl:stories"},{part:"pl:learnmore"}],
  "3.3.8":[{all:"m3"},{from:"s7end",src:"guide",borrow:true},{h:"The tour's end here",s:"its picks are the place's Linked places (3.3.1)"},{row:/^D\.guide\.teBlock\./}],
  "4.0":[{all:"s0"}],
  "4.1":[{all:"s1"},{part:"s1snd"}],
  "4.2":[{all:"s2"}],
  "4.3":[{all:"s3"},{fo:"n:guideon",t:"The guide on a card",s:"the Header's Start the guide and the Guide block",parts:[{from:"s7hero",borrow:true},{row:"D.guide.heroButton"},{fo:"s7block"}]}],
  "4.4":[{all:"s4"}],
  "4.5":[{part:"tpl:starters"}],
  "4.6":[{all:"s5"}],
  "4.7":[{all:"s8"},{part:"s8topics"}],
  "4.9":[{inline:"cw:onwall"},{part:"wc:cardwall",addIn:[{part:"wc:cardline"}]}],
  "5.2":[{fo:"lk:looks",src:"library"},{fo:"eg:Media",src:"library"},{fo:"eg:Interactive",src:"library"},{fo:"s5viewer",src:"card"}],
  "7.1.1":[{fo:"s7who"},
    {fo:"gt:look",t:"Look",s:"what the mascot is: its character and its 3D model",parts:[{from:"s7mascot",borrow:true},"Character",{part:"set:guide.mascot"},"Model","Props",
      {fo:"gt:tools",t:"Model tools",s:"the 3D model's clips, Import… and a model from a picture",deep:true,badge:LAB_ONLY,parts:["3D model","Play a clip","Import…","Generate from a picture"]}]}],
  "7.1.2":[{from:"s7vg"},"The voice",{part:"set:guide.voice"},"Offered to visitors","Coverage","Speaking now","Speeds","Speed",{part:"set:guide.speed"},
      "A line with no recording","The cameo voice","Voice in this browser","Spoken answer","Voice of the answers","ElevenLabs model",{h:"Music",s:"under the voice"},{from:"s7voice"},"Music bed",{part:"set:guide.music"},"Music volume","Under the voice","Track","Credit","Playing now"],
  "7.1.3":[{fo:"gt:speech",t:"Speech on screen",s:"how its words show while it speaks: one highlighter, the teleprompter, the bubble, the panels' look",parts:[{from:"s7cap",borrow:true},{cls:"mpspeech"},"Highlight what is read","Highlight style","Trail","Glide",
      {h:"Where the words show",s:"during a tour and outside it"},"Words during a tour","Its height","A tip's bubble",{h:"The panels",s:"the Mini, the open panel and the teleprompter"},"The panels in dark mode","Try"]},
    /* Captions after Speech on screen: it borrows Captions' highlight rows first, so no row is drawn twice */
    {fo:"s7cap",add:[{part:"set:guide.captions"}]}],
  "7.1.4":[{fo:"gt:manner",t:"Manner",s:"how big, how lively, how it speaks and moves",parts:[{from:"s7mascot",borrow:true},"Size","Liveliness","Mouth","How it moves","Moods","Where the mascot waits while the words scroll","Tap on the mascot","Try"]},
    {fo:"gt:moments",t:"The mascot's moments",s:"when it introduces itself, and its walk to the wall",parts:[{from:"s7mascot",borrow:true},"Introduction","Walks to the wall","Try"]}],
  /* the gesture library (P8.0, _3.9 §4): editor/guide-gestures.js */
  "7.1.5":[{all:"gt:gestures"}],
  "7.1.6":[{all:"gt:ladder"}],
  /* drawn after its six nodes: whatever they left of the mascot's foldout (said in the console), and its words */
  "7.1":[{from:"s7mascot"},{part:"wc:azu"},{words:"s7mascot"}],
  "7.3":[{fo:"s7coach"}],
  "7.2":[{rules:1},{fo:"s7auto"},{fo:"s7more"},{fo:"s7focus"},{fo:"s7move"},
    {fo:"s7dock",add:[{h:"Tour controls",s:"previous, pause, next, sound, captions, Ask and stop: their words"},{words:"s7tour"}]},
    {fo:"gt:ways",t:"Ways in",s:"how a visitor starts the tour, or picks it up again",parts:[{fo:"s7gbtn"},{fo:"s7hero"},{fo:"s7resume"}]},{part:"gt:world"},{fo:"s7end"}],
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
var ED_WAS={gt2:"s7mascot",s7tour:"s7dock",s7voice:"gt:voice","n:1.3.4":"ap:main","n:1.3.3":"n:setyou","n:2.7":"tap:looks","n:1.7":"ap:feedback"};
