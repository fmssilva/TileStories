/* The app screens' Editor rows (merge P4.3, EDITOR_INDEX §4.1, App › 1.3 Screens): Start, Onboarding's Choose page, You (under Settings
   and You) and the Album; Marker Config › 2.5 Displacement (the wall's labels). Every row is the kit's (editor/kit.js), one Undo step an
   edit, and its demo opens the screen it changes with its part ringed. The words are each part's own (Aa: Languages & Terms by owner).
   Unity: the screens' settings in the app's config (UI/Screen/Onboarding, Gamification), WallConfigData.displacement. */
COMP["ap:start"]=["Screens","Start"];COMP["ap:onb"]=["Screens","Choose"];COMP["ap:you"]=["Screens","You"];COMP["ap:album"]=["Screens","Album"];
edPart("ap:start",function(){var SP="D.app.start";return fo("ap:start",'Start <span class="sub">· the app\'s first screen, every launch: the wall\'s picture, the name, the loader</span>',null,function(){
  return note("Start shows at every launch (Guide › 7.6 Test › Start the app). On a first run it shows its Start button, which hands over to the first pages (Hello › Choose › the camera); on a later launch it is a loading screen with no button that hands over to the wall by itself. Its words: Aa below.")+
    row("Show Start",pseg(SP+".on",["true","false"],["On","Off"]),"Off: the app opens on the first pages or the wall at once.")+
    row("A later launch holds",pslider(SP+".hold",1,4,0.5),"Seconds the loading screen stays on a later launch before it hands over to the wall by itself (no button: the visitor has seen the welcome).",true)+
    row("Loading lines",pseg(SP+".lines",["true","false"],["On","Off"]),"A line of humour under the tiles loader while the app loads (W's “Painting the tiles… mind your head on the 3D.”).",true)+ownbar("ap:start")+ownPanels("ap:start")},2)});
edPart("ap:onb",function(){var O="D.app.onboarding";return fo("ap:onb",'Choose <span class="sub">· the first pages\' questions: the style, who, how long, interests</span>',null,function(){
  return note("The first pages' second page (First pages, below, runs the sequence, its Skip and its memory). Each answer is the visitor's pick of the same profile the scope bar and Settings show. Who's exploring is asked here when Where to ask (above) is At the app's start; with no question the page is skipped.")+
    row("Ask the style",pseg(O+".askStyle",["true","false"],["On","Off"]),"Pick a look: Premium or Playful, the page restyling as it is picked (W's Ask the look).")+
    row("Ask how long",pseg(O+".askLength",["true","false"],["On","Off"]),"Quick, Classic or Deep, with their minutes (App › 1.1 › Visit lengths).")+
    row("Ask interests",pseg(O+".askInterests",["true","false"],["On","Off"]),"Anything you love? The wall's Topics as chips, optional: the card's See it as starts on the first one.")+
    row("Quick icons",pseg(O+".quick",["true","false"],["On","Off"]),"Light or dark, the language and the text size as small chips at the top: one tap each, the phone's own setting by default.")+
    row("Layout",pseg(O+".layout",["one","each"],["One page","One question per page"]),"One page (W's, the default): every question on one scrolling page with Let's go. One question per page: a page each, with the progress dots; Who's exploring alone is the first card's own screen.")+ownbar("ap:onb")+ownPanels("ap:onb")},2)});
edPart("ap:you",function(){var Y="D.app.you";return fo("ap:you",'You <span class="sub">· the action bar\'s You: who and how, found, My list, the album, Settings</span>',null,function(){
  return note("You is the visitor's own screen: its head (the audience, the visit length and the style as chips: a tap opens Settings), My list (every ♥ in the app lands here: On tap's, search's rows, Explore's places), the album's row (when the album shows) and Settings.")+
    row("Stats",pseg(Y+".stats",["true","false"],["On","Off"]),"Three numbers in the head: places found, in My list, the album's; and the progress over the wall's places.")+
    row("My list",pseg(Y+".saved",["true","false"],["On","Off"]),"The one list the visitor keeps (today's Saved, renamed): every ♥ adds a place (On tap, search's rows, Explore's places), in the order added, each the place's row with its ♥ pressed; a row turns the phone to that place and opens its tap.")+ownbar("ap:you")+ownPanels("ap:you")},2)});
edPart("ap:album",function(){var A="D.app.album";return fo("ap:album",'Album <span class="sub">· the wall\'s places to find, in sets; on in Playful</span>',null,function(){
  return note("Two kinds of stamp (call 118 b): a place's when its card opens (not its Coming soon state); a detail's only when it is found on the wall (the hunt, Experiences › 6.2). The card's Collect block shows the same collection, its button opens the album. Expert sees no stickers: You says Places seen n of m.")+
    row("Album",pseg(A+".on",["playful","all","off"],["Playful only","Every style","Off"]),"Where the album shows: You's row, the bar's Album button, the sticker. Playful only (the default, call 14): for the Playful style.")+
    row("Sticker when a place is found",pseg(A+".sticker",["true","false"],["On","Off"]),"A small card at the top for a moment: “New sticker! You found …” and the set's count, with the success feedback.",true)+
    rowRo("Sets",albumSets().map(function(x){return L(x.s.name)+" ("+x.items.length+")"}).join(" · "),"The album's sets are the wall's sections (Places › Zones, automatic): each set holds its section's places and finds. A completed set offers Hear the set's story (the section's story, edited on its zone).")+
    /* round P10.7 (G7): the stamps, the album's first panel: each route's (automatic) and each badge's (in place: its name; its rule a
       code declaration of the work plan's trigger kinds) */
    rowRo("Route stamps",D.wall.routes.map(function(r){return fmt(TXT("stamp_route"),L(r.name))}).join(" · "),"A route walked to its end gives its stamp (Experiences › 6.1, automatic: one a route). Expert sees the stamps as a plain count in You, no stickers.")+
    note("Badges: each a stamp the visitor earns by what they do (the work plan's badges), opened: its name and its rule.")+
    (D.wall.badges||[]).map(function(b,i){var r=b.rule||{},rl=r.type==="first_route_completed"?"the first route walked to its end":r.type==="first_visit_of_category"?"the first place of the category "+L(wallCat({category:r.category}).name)+" seen":
      r.type==="first_visit_of_status"?"the first place seen whose condition is "+(r.steps||[]).map(function(k){var c=conditionStep(k);return c?L(c.row.name):k}).join(" or "):r.type==="poi_count_threshold"?r.count+" places seen":r.type;
      return fo("ab:"+b.id,esc(L(b.name))+' <span class="sub">· '+esc(rl)+'</span>',null,function(){return row("Its name",kWords(b.name,function(l){return'aria-label="'+esc("The badge's name ("+langNameEn(l)+")")+'"'}),"The stamp's name in the album and on the sticker, in the scope bar's language.")+
        rowRo("Earned by",rl,"The work plan's trigger kinds (first route completed, first of a category, first of a condition, a count of places): a code declaration (BadgeRule, PROPOSED). Earned once, kept on the phone.")},3)}).join("")+ownbar("ap:album")+ownPanels("ap:album")},2)});
/* Show Start and the sticker change what happens (at a launch, at a find), not a drawing: behaviour for the self-test; their demos show them */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.start\\.on$|D\\.app\\.album\\.sticker$|"));
/* each row's demo: the screen it changes */
function asDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose()}
rowDemos(function(key){
  if(/^D\.app\.start\./.test(key))return{wait:0,act:function(){if(G.gd.pages)gdPagesEnd("a demo",false);startShow(null,!/hold/.test(key))},ring:/lines/.test(key)?".st-ld|.st":/hold/.test(key)?".ts-state|.st":".st"};
  if(/^D\.app\.onboarding\.(askStyle|askLength|askInterests|quick|layout)$/.test(key)){var q={askStyle:"style",askLength:"length",askInterests:"interests"}[key.split(".").pop()];
    return{wait:0,act:function(){var r=chooseRun(true);gdPagesPreview(q&&r.indexOf("pg_choose:"+q)>=0?"pg_choose:"+q:r[0]||"pg_choose")},ring:q?'.chs [data-chsq="'+q+'"]|.chs':/quick/.test(key)?".chs-quick|.chs":".chs|.gdpages"}}
  if(/^D\.app\.you\./.test(key))return{wait:0,act:function(){asDemoWall();goScreen("you");renderPhone(false)},ring:/saved/.test(key)?'[data-yousec="saved"]|.you':".you-stats|.you"};
  if(/^D\.app\.album\./.test(key))return{wait:0,act:function(){asDemoWall();if(/sticker/.test(key)){goScreen("main",{stop:"closed"});renderPhone(false);ui.sticker={id:"castle_hill",at:Date.now()};stickerPaint()}else{goScreen("album");renderPhone(false)}},ring:/sticker/.test(key)?".al-cel":".al|.you"};
  if(/^D\.wall\.displacement\./.test(key))return{wall:true,wait:0,act:function(){asDemoWall();if(!camFlat())camTurn(0,0,0);renderPhone(false)},ring:"#world"}});
/* ----- Marker Config › 2.5 Displacement (Unity's DisplacementSettings, world/labels.js) ----- */
function dispRows(){var P="D.wall.displacement";
  return note("The wall's labels make room for each other: a label that would cover another, or another place's marker, moves; every label stays inside the screen, between the search and the action bar.")+
    row("Enable Displacement",pseg(P+".enabled",["true","false"],["On","Off"]),"Off: each label sits where its look puts it (still kept inside the screen).")+
    row("Algorithm",psel(P+".displacement_algorithm",[["candidate_position","Candidate Position"],["fixed_axis","Fixed Axis"],["force_directed","Force Directed"]]),"Candidate Position: the look's place first, then right, left, above, below and the corners, the first that is free. Fixed Axis: up and down only. Force Directed: the labels push each other apart.",true)+
    row("Who Gives Way",pseg(P+".displacement_tiebreak",["lower_priority_only","symmetric"],["Lower priority only","Symmetric"]),"Lower priority only: the higher level keeps its place. Symmetric: in reading order.",true)+
    row("Overlap Distance (px)",pslider(P+".overlap_threshold_px",0,40,1),"The gap two labels keep between them.",true)+
    row("Max Move (px)",pslider(P+".max_displacement_px",0,400,10),"How far a label may move; one that still overlaps beyond it is hidden.",true)+
    row("Enable Leader Lines",pseg(P+".leader_lines_enabled",["true","false"],["On","Off"]),"A thin line from the place to its label once the label moved.",true)+
    row("Style",pseg(P+".leader_line_style",["straight","dashed","elbow"],["Straight","Dashed","Elbow"]),"The leader line's shape.",true)+
    row("Min Length (px)",pslider(P+".leader_line_min_distance_px",0,200,1),"A label moved less than this has no line.",true)+
    row("Opacity",pslider(P+".leader_line_opacity",0,1,0.05),"The line's opacity.",true)}
