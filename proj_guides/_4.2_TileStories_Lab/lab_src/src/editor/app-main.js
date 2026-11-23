/* The main screen's Editor rows (merge P4.2, EDITOR_INDEX §4.1, App › Screens): Main AR screen (the finding parts' places, Where am I,
   Help, the zoom buttons), its Action bar and Pointing, and the Explore menu. Every row is the kit's (editor/kit.js), one Undo step an
   edit; each row's demo is the main screen on the Lisbon 1755 wall with its part ringed (Explore's: Explore). The finding parts' own
   options and words are Marker Config › Select, Filter & Search's; the coach mark is the guidance's (Guide › The mascot speaks up).
   Unity: the Main screen's settings (UI/Screen/Main, new), NavBarView's items, the Explore screen's sections. */
var AM_BAR_OPTS=[["","None"],["explore","Explore"],["azu","The guide (✦)"],["you","You"],["tours","Tours"],["map","Map"],["album","The album"],["settings","Settings"]];
edPart("ap:main",function(){var M="D.app.main";return fo("ap:main",'Main AR screen <span class="sub">· what the visitor sees over the wall: finding, where am I, help, the bar</span>',null,function(){
  return note("The finding parts' options and words are Marker Config › Select, Filter & Search's; here: where they sit. The coach mark is the guide's (Guide › The mascot speaks up).")+
    edRefRow("Its categories: the chips, the results' lines, the pointers' dot",null,"2.1","cat:table")+
    row("Search",pseg(M+".search.at",["top","off"],["At the top","Off"]),"One field: it finds a place first (its On tap opens), then hands any other question to Ask about the view.")+
    row("Voice",pseg(M+".search.voice",["true","false"],["On","Off"]),"A microphone in the field: it opens Ask about the view to talk.",true)+
    row("Filter button",pseg(M+".search.filter",["true","false"],["On","Off"]),"Opens the category filter.",true)+
    row("Category filter",psel(M+".lenses.at",[["filter","Behind the filter button"],["search","Always, under the search"],["off","Off"]]),"Chips of the wall's categories: the chosen one dims the other places on the wall, in the mini-map and among the pointers. Behind the filter button keeps the screen calm until the visitor asks.")+
    row("“Near …”",pseg(M+".near",["search","off"],["In the search field","Off"]),"The place nearest the screen's centre names the search field: “Near Twin-tower church”.")+
    row("Wall mini-map",psel(M+".minimap.at",[["lost","Only when the wall is out of view"],["bottom","Always, bottom corner"],["top","Always, top corner"],["off","Off"]]),"The whole wall as a thumbnail: a bright window shows what the camera sees; a tap turns there.")+
    row("Places on the map",pseg(M+".minimap.dots",["true","false"],["On","Off"]),"A dot for each place on the mini-map.",true)+
    row("Hint when the wall is out of view",pseg(M+".hints.tracking",["true","false"],["On","Off"]),"While the phone points away from the wall: “Point your phone at the tiles”.")+
    row("Zoom buttons",pseg(M+".zoom.buttons",["true","false"],["On","Off"]),"+ and − at the screen's edge, beside two fingers' zoom (Unity: the wall's zoom settings, Show On-Screen Buttons).")+
    fo("ap:bar",'Action bar <span class="sub">· '+esc(mainBarItems().map(function(k){return TXT(MAIN_BAR[k].word)}).join(" · "))+'</span>',null,function(){
      return note("The bar at the bottom of the main screen: 2 to 5 of the app's destinations, left to right. The guide's ✦ stands in its slot, raised. Fewer than 2: the bar does not show.")+
        [0,1,2,3,4].map(function(i){return row("Button "+(i+1),psel(M+".buttons.items."+i,AM_BAR_OPTS),"What this place of the bar opens. The default is W's Explore · ✦ · You: Settings and Saved live inside You.")}).join("")},3)+
    fo("ap:point",'Pointing <span class="sub">· pointers to the places off the screen</span>',null,function(){var P="D.app.pointing";
      return row("Point to",pseg(P+".others",["off","top","all"],["Off","The best few","All"]),"Which places off the screen get a pointer at its edge. The best: the higher level first, then the nearer turn.")+
        row("How many",pslider(P+".max",1,8,1),"With The best few: at most this many.",true)+
        row("Pointer",pseg(P+".look",["chip","dot","arrow"],["Chip with the name","Dot","Arrow"]),"How a pointer looks.")+
        row("How far",pseg(P+".how_far",["off","deg"],["Off","Degrees to turn"]),"On a chip: how far to turn the phone.")},3)},2)});
edPart("ap:explore",function(){var E="D.app.explore";return fo("ap:explore",'Explore menu <span class="sub">· the places, the tours and the search</span>',null,function(){
  return edRefRow("Its categories: each place's line",null,"2.1","cat:table")+note("Explore lists what there is to see, and without the camera it is the app's home. Games and Moments join it when they open something (Experiences); a wall-only feature is hidden without the camera.")+
    row("Places",pseg(E+".places",["true","false"],["On","Off"]),"The places with a card, in the wall's order: a tap opens the card.")+
    row("Tours",pseg(E+".tours",["true","false"],["On","Off"]),"Each place's guided tour: a tap opens its card with the tour.")+
    row("Search",pseg(E+".search",["true","false"],["On","Off"]),"One field: it filters the places and tours; with the camera, a question no place answers goes to Ask about the view.")},2)});
/* each row's demo: the main screen on the Lisbon 1755 wall, the part ringed (the wall turned away for the mini-map and the hint) */
function amDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon")}
rowDemos(function(key){
  if(/^D\.app\.explore\./.test(key))return{view:"explore",stop:"closed",ring:".xp"};
  var away=/^D\.app\.main\.(minimap\.(at|dots)|hints\.tracking)$/.test(key),ring=/search|near/.test(key)?".mn-search":/lenses/.test(key)?".mn-lens|.mn-search":/minimap/.test(key)?".mn-map":/hints/.test(key)?".mn-hint":/zoom/.test(key)?".mn-zoom":/buttons/.test(key)?".mn-bar":".mn-ptr|.mainc";
  if(/^D\.app\.(main|pointing)\./.test(key))return{wall:true,wait:0,act:function(){amDemoWall();if(ui.tap)tapClose();if(away)camTurn(70,0,0);else if(!camFlat())camTurn(0,0,0);if(/lenses/.test(key))ui.catOpen=true;renderPhone(false)},ring:ring}});
