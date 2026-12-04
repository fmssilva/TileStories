/* The app screens' Editor rows (merge P4.3, EDITOR_INDEX §4.1, App › 1.3 Screens): Start, Onboarding's Choose page, You (under Settings
   and You) and the Album; Marker Config › 2.5 Displacement (the wall's labels). Every row is the kit's (editor/kit.js), one Undo step an
   edit, and its demo opens the screen it changes with its part ringed. The words are each part's own (Aa: Languages & Terms by owner).
   Unity: the screens' settings in the app's config (UI/Screen/Onboarding, Gamification), WallConfigData.displacement. */
COMP["ap:start"]=["Screens","Start"];COMP["ap:onb"]=["Screens","Choose"];COMP["ap:you"]=["Screens","You"];COMP["ap:album"]=["Screens","Album"];
edPart("ap:start",function(){var SP="D.app.start";return fo("ap:start",'Start <span class="sub">· the app\'s first screen, every launch: the wall\'s picture, the name, the loader</span>',null,function(){
  return note("Start shows at every launch (Guide › 7.6 Test › Start the app): a title moment, never a page to read or press (round L3g). It holds at least its hold and until the launch is ready, then hands over by itself: on a first run to the consent and the first pages (the look › the visit › Azu's welcome › the camera's panel on the wall), on a later launch to the wall. Its words: Aa below.")+
    row("Show Start",pseg(SP+".on",["true","false"],["On","Off"]),"Off: the app opens on the first pages or the wall at once.")+
    row("Holds at least",pslider(SP+".hold",0.6,3,0.2),"The least time Start stays, in seconds (1.2 by default): long enough to read the wall's name, never a wait. It stays longer only while the launch is not ready (the Lab logs both times: Guide › 7.6 › the Log).",true)+
    row("Loading lines",pseg(SP+".lines",["true","false"],["On","Off"]),"A line of humour under the tiles loader while the app loads (W's “Painting the tiles… mind your head on the 3D.”).",true)+ownbar("ap:start")+ownPanels("ap:start")},2)});
edPart("ap:onb",function(){var O="D.app.onboarding";return fo("ap:onb",'Choose <span class="sub">· the first pages\' questions, and where each is asked: the style, who, how long, interests, together</span>',null,function(){
  return note("The first pages' choices, after the consent and before Azu's welcome (First pages, below, runs the sequence, its Skip and its memory). Each answer is the visitor's pick of the same profile the scope bar and Settings show. Who's exploring is asked here when Where to ask (above) is At the app's start; with no question the page is skipped.")+
    itemList(O+".questions","onboarding",0,{id:"il:onbq",registry:"section",title:"Questions",item:"question",words:"inline",sub:"Choose's questions, in order; each holds where it is asked"})+
    itemList(O+".quickIcons","app",0,{id:"il:onbquick",title:"Quick icons",item:"quick icon",words:"inline",sub:"small chips at the top, one tap each: light or dark, the language, the text size",
      help:"What this chip does: one of the app's actions (App › 1.3.1); its words show its state now (Light, EN, Text M). None on: no chips."})+
    row("Layout",pseg(O+".layout",["two","one","each"],["Two pages: the look, the visit","One page","One question per page"]),"Two pages (the default, round L3g): the look (the style, light or dark, the text size, with a live preview) then the visit (who's exploring, the language; How long and interests when asked at the start); each question's page is its own. One page: every question on one scrolling page. One question per page: a page each, with the progress dots; Who's exploring alone is the first card's own screen.")+ownbar("ap:onb")+ownPanels("ap:onb")},2)});
edPart("ap:you",function(){var Y="D.app.you";return fo("ap:you",'You <span class="sub">· the action bar\'s You: who and how, found, My list, the album, Settings</span>',null,function(){
  return note("You is the visitor's own screen: its head (the audience, the visit length and the style as chips: a tap opens Settings), My list (every ♥ in the app lands here: On tap's, search's rows, Explore's places), the album's row (when the album shows) and Settings.")+
    row("Stats",pseg(Y+".stats",["true","false"],["On","Off"]),"Three numbers in the head: places found, in My list, the album's; and the progress over the wall's places.")+
    row("My list",pseg(Y+".saved",["true","false"],["On","Off"]),"The one list the visitor keeps (today's Saved, renamed): every ♥ adds a place (On tap, search's rows, Explore's places), in the order added, each the place's row with its ♥ pressed; a row turns the phone to that place and opens its tap.")+ownbar("ap:you")+ownPanels("ap:you")},2)});
edPart("ap:album",function(){var A="D.app.album";return fo("ap:album",'Album <span class="sub">· the wall\'s places to find, in sets; on in Playful</span>',null,function(){
  return note("Two kinds of stamp (call 118 b): a place's when its card opens (not its Coming soon state); a detail's only when it is found on the wall (the hunt, Experiences › 6.2). The card's Collect block shows the same collection, its button opens the album. Expert sees no stickers: You says Places seen n of m.")+
    row("Album",pseg(A+".on",["playful","all","off"],["Playful only","Every style","Off"]),"Where the album shows: You's row, the bar's Album button, the sticker. Playful only (the default, call 14): for the Playful style.")+
    row("Sticker when a place is found",pseg(A+".sticker",["true","false"],["On","Off"]),"A small card at the top for a moment: “New sticker! You found …” and the set's count, with the success feedback.",true)+
    rowRo("Sets",albumSets().map(function(x){return L(x.s.name)+" ("+x.items.length+")"}).join(" · "),"The album's sets are the wall's sections (Places › Zones, automatic): each set holds its section's places and finds. A completed set offers Hear the set's story (the section's story, edited on its zone).")+
    /* round P10.7 (G7): the stamps, the album's first panel: each route's (automatic), then the wall's medals (round P10.7f: their home is
       Experiences › 6.2 › Medals, shown here passively) */
    rowRo("Route stamps",D.wall.routes.map(function(r){return fmt(TXT("stamp_route"),L(r.name))}).join(" · "),"A route walked to its end gives its stamp (Experiences › 6.1, automatic: one a route). Expert sees the stamps as a plain count in You, no stickers.")+
    refRow("Medals",fmtNum((D.wall.medals||[]).length)+" medals, and a medal for each of the album's sets",'data-gonode="6.2|game:medals"',"Edit in Experiences › Games › Medals","The medals are the wall's (round P10.7f): each one rule, a facet, a value and a count, edited in place in Experiences › 6.2 › Medals; the album shows them on its first panel.")+ownbar("ap:album")+ownPanels("ap:album")},2)});
/* Show Start and the sticker change what happens (at a launch, at a find), not a drawing: behaviour for the self-test; their demos show them */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.start\\.on$|D\\.app\\.album\\.sticker$|D\\.app\\.onboarding\\.(layout|askTogether)$|D\\.app\\.depth\\.extra(Levels|Imp)$|"));
/* each row's demo: the screen it changes */
/* ----- App › 1.3.1 Actions (round L2c): the one action registry, read only (screen/router.js actionDef): each action's name, key, the
   lists it fits, its icon and words, when it is offered, and the item lists that use it now (each a link to its home) ----- */
COMP["ap:acts"]=["Screens","Actions"];
/* the item lists over the registry (their homes), and the guidance items' Buttons: where an action is used */
var ACT_USERS=[["D.app.main.buttons.items","the action bar","1.3.4","il:bar"],["D.app.main.top.items","the top buttons","1.3.4","il:top"],["D.app.onboarding.quickIcons","the quick icons","1.3.2","il:onbquick"],
  ["D.app.onTap.buttons","On tap's buttons","2.7","tapl:buttons"],["D.app.onTap.media","On tap's media","2.7","tapl:media"],["D.app.onTap.found","On tap from the search","2.7","tapl:found"]];
function actUsedIn(k){var out=ACT_USERS.filter(function(u){return(getPath(u[0])||[]).some(function(it){return it&&it.action===k})});
  var gd=Object.keys(D.guidance.items||{}).filter(function(id){return D.guidance.items[id].button===k}).length;return{lists:out,gd:gd}}
edPart("ap:acts",function(){return fo("ap:acts",'Actions <span class="sub">· '+Object.keys(ACTION).length+' actions: every button a list can offer, and where each is used</span>',null,function(){
  return note("One registry: a feature registers its actions in its own code; every item list (the action bar, the quick icons, On tap, a tip's Button) picks from it by the lists it fits. Read only: what each does is its feature's.")+
    Object.keys(ACTION).map(function(k){var a=ACTION[k],u=actUsedIn(k),sc=a.scopes?a.scopes.join(" · "):"every list";
      return fo("act:"+k,esc(a.name||k)+' <span class="sub">· '+esc(k)+" · "+esc(sc)+(u.lists.length||u.gd?"":" · not used")+'</span>',null,function(){
        return rowRo("Fits",sc,"The lists it may be picked in (place: On tap; app: the action bar, the quick icons; guide: a tip's Button).")+
          rowRo("Icon · words",(a.icon||"none")+" · "+(a.word?TXT(a.word):"none"),"Its default icon (the line set) and words (its Aa at its owner); an item may pick its own.")+
          rowRo("Offered",a.offers?"when the place or the moment offers it":"always",a.stays?"Running it keeps its host open (On tap stays).":"")+
          u.lists.map(function(x){return edRefRow("Used in "+x[1],null,x[2],x[3])}).join("")+(u.gd?rowRo("Used by tips",u.gd+" guidance item"+(u.gd>1?"s":"")+"' Button","Guide › 7.4 › each item's Button."):"")},3)}).join("")},2)});
function asDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose()}
rowDemos(function(key){
  if(/^D\.app\.start\./.test(key))return{wait:0,act:function(){if(G.gd.pages)gdPagesEnd("a demo",false);startShow(null,!/hold/.test(key))},ring:/lines/.test(key)?".st-ld|.st":/hold/.test(key)?".ts-state|.st":".st"};
  if(/^D\.app\.onboarding\.(ask(Style|Mode|Text|Lang|Length|Interests)|layout|questions\.|quickIcons\.)/.test(key)){var m=/questions\.(\d+)/.exec(key),it=m&&D.app.onboarding.questions[+m[1]],
      q=it?it.section:{askStyle:"style",askMode:"mode",askText:"text",askLang:"lang",askLength:"length",askInterests:"interests"}[key.split(".").pop()];
    /* the page that holds the question (round L3g: the look or the visit page in the two-page layout) */
    return{wait:0,act:function(){var r=chooseRun(true),pg=q?"pg_choose:@"+chsPageOf(q):"";gdPagesPreview(q&&r.indexOf("pg_choose:"+q)>=0?"pg_choose:"+q:pg&&r.indexOf(pg)>=0?pg:r[0]||"pg_choose")},ring:q?'.chs [data-chsq="'+q+'"]|.chs':/quick/.test(key)?".chs-quick|.chs":".chs|.gdpages"}}
  if(/^D\.app\.you\./.test(key))return{wait:0,act:function(){asDemoWall();goScreen("you");renderPhone(false)},ring:/saved/.test(key)?'[data-yousec="saved"]|.you':".you-stats|.you"};
  if(/^D\.app\.album\./.test(key))return{wait:0,act:function(){asDemoWall();if(/sticker/.test(key)){goScreen("main",{stop:"closed"});renderPhone(false);ui.sticker={id:"castle_hill",at:Date.now()};stickerPaint()}else{goScreen("album");renderPhone(false)}},ring:/sticker/.test(key)?".al-cel":".al|.you"};
  if(/^D\.wall\.displacement\./.test(key))return{wall:true,wait:0,act:function(){asDemoWall();if(!camFlat())camTurn(0,0,0);renderPhone(false)},ring:"#world"}});
/* ----- Marker Config › 2.5 Displacement (Unity's DisplacementSettings, world/labels.js) ----- */
function dispRows(){var P="D.wall.displacement";
  return note("The wall's labels make room for each other: a label that would cover another, another place's marker or an open panel or pointer, moves; every label stays inside the screen, between the search and the action bar. Distances are in points (pt), so a phone and a tablet keep the same spacing. Unity: the *_px fields become *_pt (M3i).")+
    row("Enable Displacement",pseg(P+".enabled",["true","false"],["On","Off"]),"Off: each label sits where its look puts it (still kept inside the screen).")+
    row("Algorithm",psel(P+".displacement_algorithm",[["candidate_position","Candidate Position"],["fixed_axis","Fixed Axis"],["force_directed","Force Directed"]]),"Candidate Position: the look's place first, then right, left, above, below and the corners, the first that is free. Fixed Axis: up and down only. Force Directed: the labels push each other apart.",true)+
    row("Who Gives Way",pseg(P+".displacement_tiebreak",["lower_priority_only","symmetric"],["Lower priority only","Symmetric"]),"Lower priority only: the higher level keeps its place. Symmetric: in reading order.",true)+
    row("Overlap Distance (pt)",pslider(P+".overlap_threshold_px",0,40,1),"The gap two labels keep between them.",true)+
    row("Max Move (pt)",pslider(P+".max_displacement_px",0,400,10),"How far a label may move; one that still overlaps beyond it is hidden.",true)+
    row("Enable Leader Lines",pseg(P+".leader_lines_enabled",["true","false"],["On","Off"]),"A thin line from the place to its label once the label moved.",true)+
    row("Style",pseg(P+".leader_line_style",["straight","dashed","elbow"],["Straight","Dashed","Elbow"]),"The leader line's shape.",true)+
    row("Min Length (pt)",pslider(P+".leader_line_min_distance_px",0,200,1),"A label moved less than this has no line.",true)+
    row("Opacity",pslider(P+".leader_line_opacity",0,1,0.05),"The line's opacity.",true)}
