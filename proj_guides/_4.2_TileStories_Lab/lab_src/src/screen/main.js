/* Main AR (merge P4.2, call 14's screens line, call 53 a; from the frozen World Lab's 31_main.js mainChrome, BAR, nearPoi, wallAway,
   minimap): the router's screen "main", the wall the visitor looks at, and its chrome while no card is open. Its parts, each an
   option of App › Screens › Main AR screen (D.app.main), each on the shared components:
   - the finding parts: one search field (search's own, world/find.js: suggestions as the visitor types, places first, then the question
     handed to Ask about the view; its filter chips and the map with its loupe, round P10.7c), its voice and filter buttons (the filter
     button opens the search on its chips), "Near …" (the place nearest the screen's centre);
   - Where am I: the wall mini-map (the panorama, the camera's window, the places' dots; a tap turns there), by default only while the
     phone points away from the wall, with Help's hint ("Point your phone at the tiles"); during a route it is the wall strip, one element
     (world/wall-strip.js draws both);
   - the action bar (the navigation bar component, glass): an item list (round L2c, App › 1.3.4 › Action bar › Buttons) of the app's
     actions (screen/router.js actionDef, scope app: Explore, You, Settings, the album... each registered by its owner), 2 to MAIN_BAR_MAX
     on; the guide's ✦ (action menu) in its raised middle slot (world/guide-button.js draws the ✦; it stands there while the bar shows);
   - the zoom buttons (Unity's zoom_settings.show_ui_buttons), Pointing (world/pointing.js).
   Lab only: the preview bar's Phone · Scene switch (LAB.screen): Scene is W's Wall view, the wall without the app's chrome, every
   shape outlined. Unity: one UI Toolkit screen over the camera (UI/Screen/Main, new), NavBarView, MinimapView, SearchUIHost. */
D.app.main={minimap:{at:"lost",dots:true,city:"second"},near:"search",
  buttons:{items:[{action:"explore",icon:"list",word:"explore_open"},{action:"menu",icon:"sparkles",word:"main_bar_guide"},{action:"you",icon:"user",word:"main_bar_you"}]},hints:{tracking:true},zoom:{buttons:false},noAR:"flat",noCam:"flat",
  /* round V1b: the top buttons after the search, apart from it (an item list over the same action registry as the bar: the gear opens
     Settings, the AR button its panel, world/ar-states.js); App › 1.3.4 › Top buttons. Unity: TopButtonsConfig (an ItemList), IconButtonViews */
  top:{items:[{action:"settings",icon:"gear",word:"main_bar_settings"},{action:"arstatus",icon:"ar",word:"ar_btn"}]},
  /* round V1e: a phone held sideways: the bar a rail at the trailing side (the height is the scarce side) or a bar at the foot, centred at
     the format's max width (App › 1.3.4 › Action bar › A phone held sideways). Unity: FormatRule's class ts-landbar-foot on the root */
  landBar:"rail",
  /* round V7f1: the AR screen's composer (App › 1.3.4 › Composer): where the Mini stands (bar: in the bar's place, the default; above:
     over the bar, the capsule in the AI button: card/mini-player.js), where Azu starts (float: at his home bottom left; btn: in the AI
     button: world/guide-button.js azIn; the visitor's own place wins), the guide panel's place and height (world/guide-button.js
     gbPanelPlace). Unity: ArScreenComposerConfig (app/screens.json) */
  miniPlayer:"bar",azuStart:"float",guidePanel:{place:"sheet",h:46}};
var MAIN_TOP_MAX=3;
/* the action bar's look (M2, 2026-12-01; EDITOR_INDEX 1.2's "The action bar's look"): design cells (Style · Mode), each style's own value
   what an empty cell shows; edited in place on 1.3 › Main AR screen › Action bar (a reference row on 1.2). No current tab: the bar opens a
   place, it is not a tab bar. Unity: NavBarView's classes from the ThemeAsset's cells */
/* form (round V1b, the developer's "more wow"; one cell until he picks): dock, the split dock (the bar's glass pill with the AI button
   raised in its middle, breathing Azu's glow; its ring the guide's status); pill, the glass pill alone; tabs, a tab bar (the wall a tab,
   the chosen one's highlight sliding): it reverses M2's "not a tab bar". Unity: NavBarView's form class; the glow a 9-slice sprite
   (Import), the breath a scheduled scale and opacity, the slide a translate transition (Native) */
var MAIN_BAR_LOOK={fill:{glass:"glass",balloons:"solid"},labels:{glass:"both",balloons:"both"},shape:{glass:"floating",balloons:"floating"},form:{glass:"dock",balloons:"dock"},highlight:{glass:"menu",balloons:"menu"}};
D.app.main.bar={};Object.keys(MAIN_BAR_LOOK).forEach(function(k){var p="D.app.main.bar."+k;scopeDeclare(p,"design",MAIN_BAR_LOOK[k]);D.app.main.bar[k]=scopeFullOwn(p)});
/* the action bar's buttons (round L2c): ItemRefs {action, icon, word, on} over the one action registry (scope app); the default bar is W's
   Explore · ✦ · You (call 55 a): Settings lives inside You. At most MAIN_BAR_MAX show (declared here: more on is an Editor warning, never a
   lock); fewer than 2 and the bar does not show. Unity: ActionBarConfig (an ItemList) drawn by NavBarView, ItemListRule.Resolve */
var MAIN_BAR_MAX=5;
/* the map as an action (the action bar's items): the search opened on its map */
actionDef("map",{name:"Open the search's map",icon:"compass",word:"main_bar_map",scopes:["app"],run:function(){mainOpenSearch();return true}});
/* the chrome shows on the main screen with the camera, while no card, tour, tap or panel covers the wall (the ✦ menu keeps it) */
/* round V1b: also while the card is minimised (the Mini above the bar), its tour talking on; round V7f1: and while the card is on the wall
   (the top row stays in every Mini state) */
function mainOn(){return mainBarOn()&&!ui.tap}
/* round V7h1 (the developer, 06 Dec: the ✦ always lives in the bar, never a lone corner button): the bar stays while On tap is open; the
   top row, the AR panel and the hints wait (On tap's own reader takes the top). Unity: NavBarView shown by the same rule */
function mainBarOn(){return ui.view==="main"&&(ui.stop==="closed"||ui.stop==="peek")&&cameraOn()&&LAB.screen!=="scene"&&(!G.on||ui.stop==="peek")&&firstAnswer("main.covered")!==true&&!overlayOn("ask")&&!overlayOn("settings")&&!overlayOn("contents")}
/* the bar's buttons shown: on, registered and fitting the app's lists, the first MAIN_BAR_MAX (their icon and words: the item's, else its action's) */
function mainBarItems(){return(pv("D.app.main.buttons.items")||[]).filter(function(it){var a=it&&ACTION[it.action];return it.on!==false&&a&&(!a.scopes||a.scopes.indexOf("app")>=0)}).slice(0,MAIN_BAR_MAX)}
function mainBarKeys(){return mainBarItems().map(function(it){return it.action})}
/* the ✦ stands in the bar's middle slot when the bar offers the guide */
function mainBarHasGuide(){return mainBarOn()&&mainBarKeys().indexOf("menu")>=0}
/* the places a visitor may find on this wall (the authored wall's places on the panorama, a Lab wall's points) */
function mainPlaces(){return LAB.wall==="lisbon"?D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return{id:p.id,name:L(p.name),cat:p.category,x:s.x,y:s.y,place:p}}):
  (D.wall.wallPois||[]).map(function(p){var s=poiScreen(p);return{id:p.id,name:L(p.name),cat:"",x:s.x,y:s.y,place:null}})}
/* the place nearest the screen's centre, close enough to it (W: within 22 % of the screen's width) */
function mainNear(){if(camAway())return null;var W=ph.offsetWidth,H=ph.offsetHeight,best=null,bd=W*0.22;mainPlaces().forEach(function(p){var d=Math.hypot(p.x-W/2,p.y-H/2);if(d<bd){bd=d;best=p}});return best}
/* the search opened (the bar's Map, the field's filter button): its field focused, so its chips and its map show (world/find.js) */
function mainOpenSearch(){var q=ph.querySelector(".mn-search .fd-q");if(q)q.focus({preventScroll:true})}

/* ----- the chrome's parts ----- */
/* the field's placeholder: "Near …" the place nearest the centre (when the option is on, a place is near and the wall is found: never while
   the session is still finding it, round V1), else the plain one */
function mainSearchPh(np){return D.app.main.near==="search"&&np&&(typeof arContent!=="function"||arContent()==="shown")?nameIn(TXT("main_near"),"{0}",np.name):TXT("main_search_ph")}
/* the search field: search's own (world/find.js findFieldHtml: its suggestions, keys and live region), with the voice and filter buttons */
function mainSearch(){if(!findOn())return"";var ph1=mainSearchPh(mainNear());
  /* the voice (1.3.7 › Search box › Voice, round P10.7e): its microphone fills the field (search's own, world/find.js), or opens Ask */
  return'<div class="mn-search">'+findFieldHtml("main",ph1,(findVoice()==="ask"?compHtml("iconButton",{icon:"mic",size:"s",aria:TXT("main_voice"),context:"field",attrs:' data-main="voice"'}):"")+findFieldTools("main")+
    /* round P10.7d: the field's other tools (My list's pill, world/route-mine.js) */
    pipe("main.searchTools",""),TXT("main_search_ph"))+'</div>'}
/* the mini-map: one element with the route's wall strip (round P10.2, Q8 a): world/wall-strip.js draws both forms */
function mainMinimap(){return wstMapHtml()}
/* the main screen's app-state notice (round M2: the system form, in the dock under the search, components/messages.js sysNotice): the AR
   session's hint (round L3f: world/ar-states.js arHintHtml, one per state: finding the wall, pointed away, too dark, moving fast, too far,
   lost, finding it again, the camera off, the flat wall's mark), only while the chrome shows */
function mainHintHtml(){if(!mainOn())return["",""];return arHintHtml()}
/* round V1b: the AR hint is the AR button's panel (world/ar-states.js arPanelHtml, drawn in the top row); the dock keeps the other notices */
function mainHint(){return sysNotice("main.hint","top","","")}
function mainZoom(){if(!D.app.main.zoom.buttons)return"";return'<div class="mn-zoom">'+compHtml("iconButton",{icon:"add",aria:TXT("main_zoom_in"),attrs:' data-main="zin"'})+compHtml("iconButton",{icon:"minus",aria:TXT("main_zoom_out"),attrs:' data-main="zout"'})+'</div>'}
/* the bar in its form: tabs adds the wall as the first tab, chosen (the visitor is on it) */
function mainHiKey(){var ks=mainBarKeys(),h=pv("D.app.main.bar.highlight");return!ks.length||!COMPONENTS.navBar.hiOn()?"":h==="first"?ks[0]:h==="last"?ks[ks.length-1]:ks.indexOf(h)>=0?h:""}
function mainChosenKey(){return ui.barChosen||(overlayOn("menu")?"menu":"")}
function mainBar(){var its=mainBarItems();if(its.length<2)return"";var form=pv("D.app.main.bar.form")||"dock",tabs=form==="tabs",items=its.map(function(it){var a=ACTION[it.action];return{id:it.action,label:TXT(it.word||a.word),icon:it.action==="menu"?"":uiIcon(it.icon||a.icon),colour:"ink",on:it.action===mainChosenKey()}});
  if(tabs)items.unshift({id:"wall",label:TXT("main_bar_wall"),icon:uiIcon("onWall"),colour:"ink",on:!mainChosenKey()});
  return'<div class="mn-bar mn-bar--'+form+'">'+compHtml("navBar",{hook:(pv("D.app.main.bar.fill")==="glass"?"ts-mat-glass ts-mat-glass--raised ts-mat-glass--lift-m ":"")+"ts-mat-glass--straight",fill:pv("D.app.main.bar.fill"),indicator:"pill",chosenIcon:"plain",chosenColour:"ink",iconColour:"neutral",highlight:mainHiKey(),labels:pv("D.app.main.bar.labels"),shape:pv("D.app.main.bar.shape"),items:items})+'</div>'}
/* the top buttons shown (round V1b): on, registered, the first MAIN_TOP_MAX; an action on the bar too shows once, on the bar */
function mainTopItems(){var bar=mainBarKeys();return(pv("D.app.main.top.items")||[]).filter(function(it){return it&&it.on!==false&&ACTION[it.action]&&bar.indexOf(it.action)<0}).slice(0,MAIN_TOP_MAX)}
/* each a glass disc over the camera; the AR button is its owner's (world/ar-states.js arBtnHtml: its status dot) */
function mainTopBtns(){var its=mainTopItems();if(!its.length)return"";return'<div class="mn-tbtns">'+its.map(function(it){var a=ACTION[it.action];
  return it.action==="arstatus"?arBtnHtml():compHtml("iconButton",{icon:it.icon||a.icon,over:true,aria:TXT(it.word||a.word),attrs:' data-maintop="'+it.action+'"'})}).join("")+'</div>'}
/* the chrome, laid over the wall (one layer, .mainc; Pointing draws its pointers in it); the top row: the search, the top buttons, the AR panel */
/* round V7f1: the Mini in the bar's place (card/mini-player.js miniReplacesBar): no bar under it */
/* round V7h1: the AR panel decided first, so the AR button shows it open in the same drawing */
function mainChrome(){var pop=arPanelHtml();return'<div class="mainc" data-items="'+mainBarItems().length+'"><div class="mn-top">'+mainSearch()+mainTopBtns()+pop+'</div>'+mainMinimap()+mainZoom()+pointersHtml()+(typeof miniReplacesBar==="function"&&miniReplacesBar()?"":mainBar())+'</div>'}
/* the chrome drawn again: an open search keeps its field and its words (world/find.js findHold) */
function mainPaint(){findHold(mainDraw)}
/* the self-test sees A phone held sideways (V7b): the phone's class it toggles, which only a landscape phone shows */
on("modelSig.sig",function(h){return h+"#landbar:"+ph.classList.contains("ts-landbar-foot")});
function mainDraw(){var o=ph.querySelector(".mainc");if(o)o.remove();ph.classList.toggle("ts-landbar-foot",D.app.main.landBar==="foot");ph.classList.toggle("mainbar",mainBarHasGuide());ph.classList.toggle("bar-dock",mainBarHasGuide()&&(pv("D.app.main.bar.form")||"dock")==="dock");ph.classList.toggle("on-scene",LAB.screen==="scene"&&ui.view==="main");
  /* a tour on the wall keeps only the pointers (call 113 c: dimmed like the markers, under the balloon; world/world-tour.js answers) */
  /* (the Time round: the pointers belong to the main screen; another screen over the wall, Explore, You, never shows them) */
  mainHint();var only=ui.view==="main"&&!mainOn()&&firstAnswer("main.pointersOnly")===true,bar=!mainOn()&&mainBarOn();if(!mainOn()&&!only&&!bar)return;
  /* On tap open (round V7h1): the bar alone, with the pointers when On tap keeps them */
  var d=document.createElement("div");d.innerHTML=only||bar?'<div class="mainc mainc--ptr'+(bar?" mainc--bar":"")+'" data-items="'+mainBarItems().length+'">'+(only?pointersHtml():"")+(bar?mainBar():"")+'</div>':mainChrome();var el=d.firstChild,w=document.getElementById("wall");ph.insertBefore(el,w?w.nextSibling:null);pointersFit(el);emit("main.drawn",el)}
on("renderPhone.after",function(){mainPaint();if(mainBarHasGuide()&&!ph.querySelector(".gbtn-wrap:not(.intour)"))fabLayer()});
/* the camera moved: the parts that read it follow (Near, the map's window, the hint, the pointers), the field keeps its focus */
on("camPaint.after",function(){if(!mainOn())return;var a=document.activeElement,typing=a&&a.closest&&(a.classList.contains("fd-q")||a.closest(".mainc .fd--open"));if(typing)return;mainPaint()});
on("configChanged",function(){if(ui.view==="main")mainPaint()});on("tap.opened",function(){mainPaint();fabLayer()});on("tap.closed",function(){mainPaint();fabLayer()});on("profileChanged",function(){if(ui.view==="main")mainPaint()});

/* ----- what the visitor does ----- */
/* the camera turned frontal to a point of the wall (fx, fy: its fractions of the wall's width and height), that point at the screen's
   centre (the Lab's pan standing in for the visitor walking there) */
function mainLookAt(fx,fy){var g=camGeom(),sx=g.W-g.dw,sy=g.H-g.dh;ui.camYaw=ui.camPitch=ui.camRoll=0;
  if(sx)ui.camX=Math.max(0,Math.min(1,(g.W/2-fx*g.dw)/sx));if(sy)ui.camY=Math.max(0,Math.min(1,(g.H/2-fy*g.dh)/sy));emit("phone.moved");camPaint()}
/* a found place: the camera turns to it and its On tap opens; a Lab wall's point: Ask names it */
function mainGoPlace(id){findReset();var p=D.wall.pois.filter(function(x){return x.id===id})[0];if(LAB.wall==="lisbon"&&p){var pl=D.wall.plane;mainLookAt(p.pos.x/pl.w,p.pos.y/pl.h);renderPhone(false);tapOpen(id);return}
  renderPhone(false);var w=(D.wall.wallPois||[]).filter(function(x){return x.id===id})[0];if(w)camAsk(L(w.name))}
/* a question the places do not answer goes to Ask about the view, as typed */
function mainAsk(q){findReset();renderPhone(false);camAsk(q)}
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".mainc"))return;
  var it=t.closest("[data-navsec]");if(it&&ACTION[it.dataset.navsec]){e.stopPropagation();feedback("tap");ui.barChosen=it.dataset.navsec==="menu"?"":it.dataset.navsec;doAction(it.dataset.navsec,null,"the action bar");if(ui.view!=="main")ui.barChosen="";return}
  var tb=t.closest("[data-maintop]");if(tb&&ACTION[tb.dataset.maintop]){e.stopPropagation();feedback("tap");doAction(tb.dataset.maintop,null,"the top buttons");return}
  var b=t.closest("[data-main]");if(!b)return;e.stopPropagation();var k=b.dataset.main;
  if(k==="voice"){findReset();openOverlay("ask");renderPhone(true);emit("view.opened","the search's voice")}
  else if(k==="zin"||k==="zout"){ui.camZoom=camZoomClamp(ui.camZoom*(k==="zin"?1.25:0.8));emit("phone.moved");camPaint();camLayer()}
  else if(k==="map"){var r=b.getBoundingClientRect();mainLookAt((e.clientX-r.left)/r.width,(e.clientY-r.top)/r.height);renderPhone(false)}},true);

/* ----- Lab only: the preview bar's Phone · Scene switch (LAB.screen) ----- */
on("ptool.html",function(h){return h+'<button type="button" data-pt="scene" aria-pressed="'+(LAB.screen==="scene")+'" title="'+TXH("pbar_tip_scene")+'">'+TXH(LAB.screen==="scene"?"pbar_scene":"pbar_phone_scene")+'</button>'});
function sceneSet(on){LAB.screen=on?"scene":"phone";if(on){if(ui.tap)tapClose();goScreen("main",{stop:"closed"});closeOverlays()}renderPhone(false);worldKick()}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="scene"]');if(!b)return;e.stopPropagation();e.preventDefault();sceneSet(LAB.screen!=="scene")},true);

/* the self-test's signature: the chrome as drawn for the bar's options (its words, its parts, the bar's items) */
/* (the search's own parts, its chips and its map, sign through world/find.js's signature) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.(main|pointing)/))return;var un=viewAs("main"),st=ui.stop,keep=[ui.camYaw];ui.stop="closed";
  try{cx.main=mainHintHtml().join("")+mainChrome()+"#bar:"+mainBarKeys().join(",")+"#near:"+mainSearchPh({name:"…"});ui.camYaw=70;cx.main+="#away:"+mainHintHtml().join("")+mainMinimap()}finally{ui.stop=st;ui.camYaw=keep[0];un()}});
on("modelSig.sig",function(s,cx){return s+(cx.main||"")});
COMP["ap:main"]=["Screens","Main AR screen"];
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
/* (round L3f: the planned record ar.state merged here: one hint system, world/ar-states.js) */
unpromptedDef("main.hint",{cls:"notice",priority:20,pace:"state",name:"The AR session's hint: finding the wall, pointed away, too dark, moving fast, too far, lost, finding it again, the camera off; the flat wall's mark",node:"1.3.4",unity:"ArStateHintView"});
