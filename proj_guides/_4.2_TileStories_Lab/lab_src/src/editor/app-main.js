/* The main screen's Editor rows (merge P4.2, EDITOR_INDEX §4.1, App › Screens): Main AR screen (Help, the zoom buttons, On the wall in
   Settings), its Action bar and Pointing, and the Explore menu; the finding parts (their switches, places and words) are 1.3.7 Find's
   (editor/global-tab.js findRows). Every row is the kit's (editor/kit.js), one Undo step an
   edit; each row's demo is the main screen on the Lisbon 1755 wall with its part ringed (Explore's: Explore). The finding parts' own
   options and words are Marker Config › Select, Filter & Search's; the coach mark is the guidance's (Guide › The mascot speaks up).
   Unity: the Main screen's settings (UI/Screen/Main, new), NavBarView's items, the Explore screen's sections. */
edPart("ap:main",function(){var M="D.app.main";return fo("ap:main",'Main AR screen <span class="sub">· what the visitor sees over the wall: where am I, help, the bar</span>',null,function(){
  return note("The finding parts (the search box, the filters, the mini-map) are App › 1.3.7 Find's: each with its switch, its place and its words. The coach mark is the guide's (Guide › The mascot speaks up).")+
    edRefRow("Its categories: the chips, the results' lines, the pointers' dot",null,"2.1","cat:table")+
    edRefRow("The finding parts: the search box, the filters, the mini-map",null,"1.3.7","g:10")+
    row("Hint when the wall is out of view",pseg(M+".hints.tracking",["true","false"],["On","Off"]),"The AR session's words under the search when the wall is out of view: pointed away (“Point your phone at the tiles”), too dark, moving fast, too far, lost, and after a few seconds finding the wall or finding it again. Off: only the scan frame's corners and the mini-map say it. The camera off and the flat wall's mark always show. Try each: the preview bar's AR menu.")+
    rowRo("The AR states",AR_STATES.map(function(s){return s.name+" ("+(s.words==="none"?"a visual only":s.words==="mark"?"a quiet mark":s.words==="its owner"?"its own pill":s.words==="after"?"words after "+AR_RULES[s.after]+" s":"words")+")"}).join(" · "),"Passive: what each state of the AR session shows on the wall (world/ar-states.js). One notice at a time under the search, never over On tap, a card or a tour; while words show Azu steps back. Unity reads the same list (ArSessionRule's states, the device's reason).")+
    row("A phone without AR",pseg(M+".noAR",["flat","explore"],["The flat wall","Explore"]),"A phone that cannot run AR (or a visitor who prefers not to): The flat wall (the default) shows the wall's flat tiled copy, panned and zoomed by a finger, with every marker, card, tour and story, as offline (all of it is on the phone); a small mark says so. Explore: the list, as with no camera. Try it: the preview bar's No AR. Unity: ARSession.state Unsupported opens the flat wall (the M1 Panorama Dev Wall's view).")+
    /* round L3g: the camera not on (Continue without camera, or refused): the wall's photo by default */
    row("Without the camera",pseg(M+".noCam",["flat","explore"],["The flat wall","Explore"]),"The camera not on (the visitor chose Continue without camera on its panel, or refused the phone's request): The flat wall (the default) shows the wall's photo with every marker, card, tour and story, and a quiet mark Turn on the camera that opens the camera's panel again. Explore: the list is home, its first row Turn on the camera.")+
    row("Zoom buttons",pseg(M+".zoom.buttons",["true","false"],["On","Off"]),"+ and − at the screen's edge, beside two fingers' zoom (Unity: the wall's zoom settings, Show On-Screen Buttons).")+appSetRow("wall")+
    fo("ap:bar",'Action bar <span class="sub">· '+esc(mainBarItems().map(function(it){return TXT(it.word||ACTION[it.action].word)}).join(" · "))+'</span>',null,function(){
      return note("The bar at the bottom of the main screen: 2 to "+MAIN_BAR_MAX+" of the app's actions, left to right. The guide's ✦ stands in its slot, raised. Fewer than 2 on: the bar does not show.")+
        itemList(M+".buttons.items","app",MAIN_BAR_MAX,{id:"il:bar",title:"Buttons",item:"button",sub:"left to right, each an action of the app",words:"inline",
          nest:{action:"menu",html:function(){return edRefRow("The \u2726 and its menu (what is inside this button)",null,"7.2","s7gbtn")}},
          help:"What this button opens: one of the app's actions (App › 1.3.1; a new one a feature registers shows here at once). The default is Explore · ✦ · You: Settings and My list live inside You."})+
        row("A phone held sideways",pseg(M+".landBar",["rail","foot"],["Rail at the side","Bar at the foot"]),"Where the bar stands on a phone held sideways. Rail at the side (the default): a column at the trailing edge, so the wall keeps the screen's whole height (the scarce side). Bar at the foot: the same bar as held up, centred at the format's max width; the wall loses its height under it. A tablet keeps the bar at the foot either way.")+
        '<div class="sub2 gth">Its look <span class="sub">· one cell per style and mode, as the scope bar is set; an empty cell shows the style\'s own</span></div>'+
        row("Fill",pseg(M+".bar.fill",["glass","solid"],["Glass","Solid"]),"Glass: the camera blurred behind a light tint (Premium's). Solid: the panel's colour, no blur (Playful's; cheaper on older phones).")+
        row("Labels",pseg(M+".bar.labels",["both","icon"],["Icon and words","Icon only"]),"Icon and words (the default, both styles): the words under each icon. Icon only: a quieter bar; each button keeps its name for a screen reader.")+
        row("Shape",pseg(M+".bar.shape",["floating","full"],["Floating","Full width"]),"Floating: a rounded bar with a margin, over the wall. Full width: edge to edge on the screen's foot. No current tab either way: the bar opens a place, it is not a tab bar.")+
        row("Form",pseg(M+".bar.form",["dock","pill","tabs"],["Split dock","Glass pill","Tab bar"]),"Split dock (the default): a narrower pill, the guide's AI button raised over its middle in a breathing glow (its ring shows the tour's progress). Glass pill: the bar alone, the button in its slot. Tab bar: the wall becomes the first tab and the chosen tab is highlighted; it reverses M2's \u201cnot a tab bar\u201d. Unity: NavBarView's form class; the glow a 9-slice sprite (Import), the breath and the slide USS transitions (Native).")},3)+
    fo("ap:top",'Top buttons <span class="sub">· '+esc(mainTopItems().map(function(it){return TXT(it.word||ACTION[it.action].word)}).join(" · ")||"none")+'</span>',null,function(){
      return note("Round buttons after the search, apart from it, on the action bar's grid (in landscape and on a tablet: centred at the format's max width, the search stretched). An action already on the action bar shows there only.")+
        itemList(M+".top.items","app",MAIN_TOP_MAX,{id:"il:top",title:"Buttons",item:"button",sub:"left to right after the search, each an action of the app",words:"inline",
          nest:{action:"arstatus",html:arBtnRows},
          help:"What this button opens: one of the app's actions. The default is Settings (the gear: the same page as You's) and the AR button (the AR cube; its dot says the state by colour, shape and motion: green pulsing found, orange half looking or limited, red with ! blinking lost, dark red with × the camera refused or an error, a hollow grey ring off; a tap opens the AR status panel, a new state its words, which fold back into it by themselves)."})},3)+
    fo("ap:point",'Pointing <span class="sub">· pointers to the places off the screen</span>',null,function(){var P="D.app.pointing";
      return row("Point to",pseg(P+".others",["off","top","all"],["Off","The best few","All"]),"Which places off the screen get a pointer at its edge. The best: the higher level first, then the nearer turn.")+
        row("How many",pslider(P+".max",1,8,1),"With The best few: at most this many pointers on the screen (2 by default), counting the target first (the route's next, the place picked in the search) and every other edge pointer (the tour's docked bead).",true)+
        row("Pointer",pseg(P+".look",["chip","dot","arrow"],["Chip with the name","Dot","Arrow"]),"How a pointer looks.")+
        row("How far",pseg(P+".how_far",["off","deg"],["Off","Degrees to turn"]),"On a chip: how far to turn the phone.")},3)+
    /* round P10.4: a part of the main screen another module owns adds its foldout here (world/wall-welcome.js: The wall's welcome) */
    pipe("apMain.parts","")},2)});
edPart("ap:explore",function(){var E="D.app.explore";return fo("ap:explore",'Explore menu <span class="sub">· the places, the stories, the tours and the search</span>',null,function(){
  return edRefRow("Its categories: each place's line",null,"2.1","cat:table")+note("Explore lists what there is to see, and without the camera it is the app's home. Games and Moments join it when they open something (Experiences); a wall-only feature is hidden without the camera.")+
    itemList(E+".sections","explore",0,{id:"il:xp",registry:"section",title:"Sections",item:"section",words:"inline",sub:"Explore's sections, in order: one order per audience (the scope bar), the switches shared"})+
    edRefRow("Its search field",null,"1.3.7","g:10s")+
    rowRo("The shelf now",typeof stShelfLine==="function"?stShelfLine():"","Passive: what the shelf lists (the stories across places of 6.4, every card's Story block, the album's set stories) and how many this visit has heard.")},2)});
/* each row's demo: the main screen on the Lisbon 1755 wall, the part ringed (the wall turned away for the mini-map and the hint) */
function amDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon");if(G.gd)G.gd.camLater=false}
rowDemos(function(key){
  if(key==="D.app.main.minimap.city"||/^D\.app\.main\.arPanel\./.test(key))return;
  /* round L3g: Without the camera: the wall as a visitor who chose Continue without camera meets it (the flat wall's mark, or Explore) */
  if(key==="D.app.main.noCam")return{wall:true,wait:0,act:function(){amDemoWall();if(ui.tap)tapClose();G.gd.camLater=true;goScreen(cameraOn()?"main":"explore",{stop:"closed",reset:true});renderPhone(false)},ring:".ar-hint--nocam|.xp-cam|.mainc"};   // world/city-screen.js shows Today's city
  if(/^D\.app\.explore\./.test(key))return{view:"explore",stop:"closed",ring:".xp"};
  /* round V1e: A phone held sideways: the wall on a phone held sideways */
  if(key==="D.app.main.landBar")return{wall:true,wait:0,act:function(){amDemoWall();if(ui.tap)tapClose();deviceTo("phone_l");renderPhone(false)},ring:".mn-bar"};
  var away=/^D\.app\.main\.(minimap\.(at|dots)|hints\.tracking)$/.test(key),ring=/top\.items/.test(key)?".mn-tbtns":/bar\.form/.test(key)?".mn-bar|.gbtn-wrap":/search|near/.test(key)?".mn-search":/minimap/.test(key)?".mn-map":/hints/.test(key)?".mn-hint":/zoom/.test(key)?".mn-zoom":/buttons/.test(key)?".mn-bar":".mn-ptr|.mainc";
  if(/^D\.app\.(main|pointing)\./.test(key))return{wall:true,wait:0,act:function(){amDemoWall();if(ui.tap)tapClose();if(away)camTurn(70,0,0);else if(!camFlat())camTurn(0,0,0);renderPhone(false)},ring:ring}});
/* A phone without AR changes what a phone without AR opens on (the preview bar's No AR shows it), not a drawing: behaviour for the self-test */
/* round V1e: A phone held sideways changes only a phone held sideways (its demo turns the phone; the self-test's phone stays upright) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.main\\.no(AR|Cam)$|D\\.app\\.main\\.landBar$|"));
