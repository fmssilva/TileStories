/* The main screen's Editor rows (merge P4.2, EDITOR_INDEX §4.1, App › Screens): Main AR screen (Help, the zoom buttons, On the wall in
   Settings), its Action bar and Pointing, and the Explore menu; the finding parts (their switches, places and words) are 2.6's
   (editor/global-tab.js findRows). Every row is the kit's (editor/kit.js), one Undo step an
   edit; each row's demo is the main screen on the Lisbon 1755 wall with its part ringed (Explore's: Explore). The finding parts' own
   options and words are Marker Config › Select, Filter & Search's; the coach mark is the guidance's (Guide › The mascot speaks up).
   Unity: the Main screen's settings (UI/Screen/Main, new), NavBarView's items, the Explore screen's sections. */
var AM_BAR_OPTS=[["","None"],["explore","Explore"],["azu","The guide (✦)"],["you","You"],["tours","Tours"],["map","Map"],["album","The album"],["settings","Settings"]];
edPart("ap:main",function(){var M="D.app.main";return fo("ap:main",'Main AR screen <span class="sub">· what the visitor sees over the wall: where am I, help, the bar</span>',null,function(){
  return note("The finding parts (the search box, the filters, the mini-map) are Marker Config › 2.6 Select, Filter & Search's: each with its switch, its place and its words. The coach mark is the guide's (Guide › The mascot speaks up).")+
    edRefRow("Its categories: the chips, the results' lines, the pointers' dot",null,"2.1","cat:table")+
    edRefRow("The finding parts: the search box, the filters, the mini-map",null,"2.6","g:10")+
    row("Hint when the wall is out of view",pseg(M+".hints.tracking",["true","false"],["On","Off"]),"While the phone points away from the wall: “Point your phone at the tiles”.")+
    row("A phone without AR",pseg(M+".noAR",["flat","explore"],["The flat wall","Explore"]),"A phone that cannot run AR (or a visitor who prefers not to): The flat wall (the default) shows the wall's flat tiled copy, panned and zoomed by a finger, with every marker, card, tour and story, as offline (all of it is on the phone); a small mark says so. Explore: the list, as with no camera. Try it: the preview bar's No AR. Unity: ARSession.state Unsupported opens the flat wall (the M1 Panorama Dev Wall's view).")+
    row("Zoom buttons",pseg(M+".zoom.buttons",["true","false"],["On","Off"]),"+ and − at the screen's edge, beside two fingers' zoom (Unity: the wall's zoom settings, Show On-Screen Buttons).")+appSetRow("wall")+
    fo("ap:bar",'Action bar <span class="sub">· '+esc(mainBarItems().map(function(k){return TXT(MAIN_BAR[k].word)}).join(" · "))+'</span>',null,function(){
      return note("The bar at the bottom of the main screen: 2 to 5 of the app's destinations, left to right. The guide's ✦ stands in its slot, raised. Fewer than 2: the bar does not show.")+
        [0,1,2,3,4].map(function(i){return row("Button "+(i+1),psel(M+".buttons.items."+i,AM_BAR_OPTS),"What this place of the bar opens. The default is W's Explore · ✦ · You: Settings and Saved live inside You.")}).join("")+
        '<div class="sub2 gth">Its look <span class="sub">· one cell per style and mode, as the scope bar is set; an empty cell shows the style\'s own</span></div>'+
        row("Fill",pseg(M+".bar.fill",["glass","solid"],["Glass","Solid"]),"Glass: the camera blurred behind a light tint (Premium's). Solid: the panel's colour, no blur (Playful's; cheaper on older phones).")+
        row("Labels",pseg(M+".bar.labels",["both","icon"],["Icon and words","Icon only"]),"Icon and words (the default, both styles): the words under each icon. Icon only: a quieter bar; each button keeps its name for a screen reader.")+
        row("Shape",pseg(M+".bar.shape",["floating","full"],["Floating","Full width"]),"Floating: a rounded bar with a margin, over the wall. Full width: edge to edge on the screen's foot. No current tab either way: the bar opens a place, it is not a tab bar.")},3)+
    fo("ap:point",'Pointing <span class="sub">· pointers to the places off the screen</span>',null,function(){var P="D.app.pointing";
      return row("Point to",pseg(P+".others",["off","top","all"],["Off","The best few","All"]),"Which places off the screen get a pointer at its edge. The best: the higher level first, then the nearer turn.")+
        row("How many",pslider(P+".max",1,8,1),"With The best few: at most this many pointers on the screen (2 by default), counting the target first (the route's next, the place picked in the search) and every other edge pointer (the tour's docked bead).",true)+
        row("Pointer",pseg(P+".look",["chip","dot","arrow"],["Chip with the name","Dot","Arrow"]),"How a pointer looks.")+
        row("How far",pseg(P+".how_far",["off","deg"],["Off","Degrees to turn"]),"On a chip: how far to turn the phone.")},3)+
    /* round P10.4: a part of the main screen another module owns adds its foldout here (world/wall-welcome.js: The wall's welcome) */
    pipe("apMain.parts","")},2)});
edPart("ap:explore",function(){var E="D.app.explore";return fo("ap:explore",'Explore menu <span class="sub">· the places, the stories, the tours and the search</span>',null,function(){
  return edRefRow("Its categories: each place's line",null,"2.1","cat:table")+note("Explore lists what there is to see, and without the camera it is the app's home. Games and Moments join it when they open something (Experiences); a wall-only feature is hidden without the camera.")+
    row("Places",pseg(E+".places",["true","false"],["On","Off"]),"The places with a card, in the wall's order: a tap opens the card.")+
    row("Tours",pseg(E+".tours",["true","false"],["On","Off"]),"Each place's guided tour: a tap opens its card with the tour.")+
    row("Search",pseg(E+".search",["true","false"],["On","Off"]),"One field: it filters the places and tours; with the camera, a question no place answers goes to Ask about the view.")+
    /* round 80 % Stories (_4.9 P6, §5.6): the shelf, finite and honest (world/story-shelf.js) */
    row("Stories",pseg(E+".stories",["true","false"],["On","Off"]),"The shelf: every story of the wall once, grouped by its sections, each with its kind, its length at this visit and Heard ✓, under “n of m heard”; and the card's Stories section (every story of the place, under its picture). A tap tells it on the wall with the camera, else like a film. A finite list: nothing plays the next story by itself, no streaks. Off: neither shows. Unity: StoryShelfView (PROPOSED).")+
    row("Games before the tours",pseg(E+".gamesFirst",["fun","all","never"],["For Fun","For everyone","Never"]),"The order of Explore's sections after the places: the games and moments before the tours for Fun (the default: play first), for every audience, or never (the tours first). An order, not a cell: the audience is the visitor's.")+
    row("Where it sits",pseg(E+".storiesAt",["places","last"],["After the places","Last"]),"Its place among Explore's sections: right after the places (the default), or last, after the tours, the games and the moments.",true)+
    rowRo("The shelf now",typeof stShelfLine==="function"?stShelfLine():"","Passive: what the shelf lists (the stories across places of 6.4, every card's Story block, the album's set stories) and how many this visit has heard.")},2)});
/* each row's demo: the main screen on the Lisbon 1755 wall, the part ringed (the wall turned away for the mini-map and the hint) */
function amDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon")}
rowDemos(function(key){
  if(key==="D.app.main.minimap.city")return;   // world/city-screen.js shows Today's city
  if(/^D\.app\.explore\./.test(key))return{view:"explore",stop:"closed",ring:".xp"};
  var away=/^D\.app\.main\.(minimap\.(at|dots)|hints\.tracking)$/.test(key),ring=/search|near/.test(key)?".mn-search":/minimap/.test(key)?".mn-map":/hints/.test(key)?".mn-hint":/zoom/.test(key)?".mn-zoom":/buttons/.test(key)?".mn-bar":".mn-ptr|.mainc";
  if(/^D\.app\.(main|pointing)\./.test(key))return{wall:true,wait:0,act:function(){amDemoWall();if(ui.tap)tapClose();if(away)camTurn(70,0,0);else if(!camFlat())camTurn(0,0,0);renderPhone(false)},ring:ring}});
/* A phone without AR changes what a phone without AR opens on (the preview bar's No AR shows it), not a drawing: behaviour for the self-test */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.main\\.noAR$|"));
