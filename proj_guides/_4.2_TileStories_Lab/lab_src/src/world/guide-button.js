/* The guide's button (✦) and Azu beside it (fabLayer): the ✦ is the visitor's own way in, always in one place, its menu (the tour, Ask, Ask about the view, the guide's settings; opening it is menu.opened), its label folding once seen, during a tour the progress ring and the dock shown or hidden; Azu beside it takes the initiative through the guidance (Guide › Guidance: its remarks on what the camera sees, Content › What's in view; the hint that points at the ✦, App › The wall › The ✦). */
D.guide.gbtn="both";D.guide.gbIcon="star";D.guide.gbSide="left";D.guide.gbFold=true;
G.gb={shown:0,folded:false};
COMP.s7gbtn=["Guide","Guide button"];
/* the mascot's face for the ✦ (art: drawn in the theme's roles, not a line icon; Unity: a sprite) */
/* not an icon (the guide button's face, the mascot): drawn here, Unity a sprite */
var GBFACE='<svg viewBox="0 0 24 24" aria-hidden="true"><rect x="3.2" y="3.2" width="17.6" height="17.6" rx="4.6" style="fill:var(--ts-surface);stroke:var(--ts-accent)" stroke-width="1.8"/><circle cx="9.2" cy="11" r="1.7" style="fill:var(--ts-ink)"/><circle cx="14.8" cy="11" r="1.7" style="fill:var(--ts-ink)"/><path d="M9.3 15q2.7 2.1 5.4 0" style="stroke:var(--ts-ink)" stroke-width="1.6" fill="none" stroke-linecap="round"/></svg>';
/* the ✦ menu's glyphs (uiIcon(): components/registry.js) */
var GBICO={again:"again",quiz:"star",tour:"play",ask:"chat",view:"eye",settings:"gear",how:"help",try:"try",next:"compass"};
/* guidance round 15b, the developer (2026-11-11): Mascot Off (Guide › 7.1 Azu › Mascot) is the ✦ alone: no Azu picture beside it, on the
   card and on the wall (Guide button = Azu only shows the ✦ then); a guide bubble with no Azu beside it carries a small ✦ (guidance/present.js) */
function gbOn(){return D.guide.gbtn!=="azu"||guideSetting("mascot")===false}
function gbAzu(){return D.guide.gbtn!=="star"&&guideSetting("mascot")!==false}
/* ----- the ✦: bottom left (or right), above the Navigation Bar on the card once the hero's Start the guide is out of sight (the hero is the
   way in until then), in the corner on the wall; during a tour above the dock, or at Compact where the dock was ----- */
/* round V1d: never while the card is the Mini (the Peek stop: its sheet hidden; on a landscape phone the hero still lay in the sheet's box and
   the AI button and Azu left the rail) */
function heroStartSeen(){var g=scr.querySelector(".hero .gstart");if(!g||ui.stop==="peek")return false;var r=g.getBoundingClientRect(),b=scr.getBoundingClientRect();return r.bottom>b.top&&r.top<b.bottom}
/* during a tour: how far it has come, the step done and the share of the line said */
function gbProgress(){var n=D.tour.guideSteps.length||1,w=(G.words||[]).length,k=G.hl&&G.hl.k>=0?G.hl.k+1:0;return Math.min(1,(G.i+(w?Math.min(1,k/w):0))/n)}
var GBC=2*Math.PI*22.5;
function gbHtml(tour){var c=D.guide,ic=c.gbIcon,word=ic==="word",p=tour?gbProgress():0,fold=!word&&(tour||c.gbFold&&G.gb.folded),rest=!tour&&azIn();
  var hiOwn=!tour&&!word&&!rest&&mainHiKey()==="menu";
  return'<button type="button" class="gbtn '+COMPONENTS.navBar.hiCls(hiOwn)+' ic-'+ic+(tour?" tour":"")+(rest?" gb-rest":"")+(!tour&&overlayOn("menu")?" gbtn--open":"")+'" data-gbtn="1" aria-label="'+TXH(tour?"gb_toggle":"gb_name")+'"'+(tour?' aria-pressed="'+(ui.dockH!=="compact")+'"':' aria-haspopup="menu" aria-expanded="'+!!overlayOn("menu")+'"')+'>'+
    /* not an icon (a progress ring): drawn here, Unity Painter2D */
    (tour&&!word?'<svg class="gb-ring" viewBox="0 0 52 52" aria-hidden="true"><circle cx="26" cy="26" r="22.5" class="tr"/><circle cx="26" cy="26" r="22.5" class="pg" style="stroke-dasharray:'+(GBC*p).toFixed(1)+' '+GBC.toFixed(1)+'"/></svg>':"")+
    (word?"":'<span class="gb-ic">'+(rest?mascotStill():ic==="face"?GBFACE:uiIcon("sparkles","fill"))+'</span>')+'<span class="gb-lab'+(fold?" fold":"")+'">'+TXH("gb_label")+'</span>'+(tour&&word?'<i class="gb-bar" style="width:'+(p*100).toFixed(1)+'%"></i>':"")+'</button>'}
/* the guide's place (round L3d): one rule in every format, never over words. On the wall the ✦ stands in the action bar's middle slot (the
   rail's on a landscape phone) with Azu beside the bar; while a sheet covers the bar (the card at Half or Full) the ✦ takes the
   sheet's foot, its leading corner after Close, and Azu yields (the card's own Start the guide carries him); on Explore the ✦ sits in the head's corner, in the
   page's flow. Unity: GuideButtonView's anchor = the visible bar's middle slot (ActionBar | the sheet's NavBar | the screen's head) */
function gbSpot(tour){return tour&&!(ui.view==="main"&&ui.stop==="peek")?"tour":ui.view==="explore"?"head":ui.stop==="closed"||ui.stop==="peek"?"wall":"foot"}
/* round V1c (the developer): the bar's middle is the AI button only; the mascot stands apart on the wall (at his home: world/guide-button.js
   azHome; with Guide button = The mascot only he is still the button). fab: fabLayer's copy (a minimised tour's included), taken away at
   its next draw: never a hidden copy left behind */
/* round V7f1: with the Mini above the bar and the guide talking, the AI button's slot holds the guide capsule (guide/capsule.js) */
function gbCapsuleHere(tour){return!!tour&&typeof miniOn==="function"&&miniOn()&&!miniReplacesBar()&&D.guide.miniCtl!=="line"}
function gbWrapHtml(tour,fab){var place=gbSpot(tour),wall=place==="wall",az=gbAzu()&&wall&&!(gbOn()&&azIn())?'<button type="button" class="azfab'+(wall?" onwall":"")+'" aria-label="'+TXH("fab_label")+'">'+mascotStill()+'</button>':"",
    pz=tour&&ui.dockH==="compact"?'<button type="button" class="gb-pause" data-g="'+(G.paused?"play":"pause")+'" aria-label="'+(G.paused?TXH("guide_ctrl_play"):TXH("guide_ctrl_pause"))+'">'+uiIcon(G.paused?"play":"pause")+'</button>':"";
  return'<div class="gbtn-wrap side-'+D.guide.gbSide+(wall?" onwall":"")+(tour&&!fab?" intour":tour?" gb-mintour":"")+(place==="foot"?" gb-infoot":place==="head"?" gb-inhead":"")+'" data-gbplace="'+place+'">'+(gbCapsuleHere(tour)?gcapHtml({hook:"gb-gcapsule"}):gbOn()||!wall?gbHtml(tour):"")+pz+az+'</div>'}
function fabLayer(){emitLatestFirst("fabLayer.before");ph.querySelectorAll(".gbtn-wrap:not(.intour),.gbmenu").forEach(function(x){x.remove()});
  /* round V1b: a tour playing with the card minimised keeps the button in the bar's slot, its ring the tour's progress (status in view) */
  var minTour=G.on&&ui.view==="main"&&ui.stop==="peek";
  if(!(ui.view==="main"||ui.view==="explore"&&!cameraOn())||G.on&&!minTour||G.gb.tour&&!minTour||(overlayOn("ask")&&ui.stop==="closed")||(ui.stop!=="closed"&&heroStartSeen())){setOverlay("menu",false);gbBand();return}
  var xh=gbSpot(false)==="head"&&ph.querySelector(".xp-h");if(xh){var xc=xh.querySelector("[data-xpwall]");(xc||xh).insertAdjacentHTML(xc?"beforebegin":"beforeend",gbWrapHtml(false))}
  else ph.insertAdjacentHTML("beforeend",gbWrapHtml(minTour,true));
  if(overlayOn("menu")){ph.insertAdjacentHTML("beforeend",gbMenuHtml());var gm=ph.querySelector(".gbmenu");gbPanelPlace(gm);gbGrowFrom(gm)}
  gbClear();gbFootAlign();gbAvoid();gbBand();emit("fabLayer.after")}
/* on a sheet the ✦ stands in the card's own bar when that bar is the sheet's foot (Half: Close · ✦ … Contents), right after Close, on the
   bar's line; with the bar up at the head (Full) it keeps the foot's leading corner (the style sheet's place) */
function gbFootAlign(){var w=ph.querySelector(".gbtn-wrap.gb-infoot"),bar=ph.querySelector(".ts-topbar__bar"),nb=document.getElementById("navbar");
  if(w&&nb&&nb.style.display!=="none"&&nb.getClientRects().length){var P=ph.getBoundingClientRect(),k=P.height/ph.offsetHeight||1,side=D.guide.gbSide==="right"?"right":"left";
    w.style.left=w.style.right="auto";w.style[side]=themeVar("--ts-space-3");w.style.bottom=Math.round((P.bottom-nb.getBoundingClientRect().top)/k+(parseFloat(themeVar("--ts-space-2"))||8))+"px";return}
  if(!w||!bar||!bar.getClientRects().length)return;
  var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight||1,b=bar.getBoundingClientRect(),top=(b.top-pr.top)/q,h=b.height/q;if(top<ph.offsetHeight/2)return;
  var first=bar.querySelector(".ts-ibtn"),fr=first?first.getBoundingClientRect():b,gap=parseFloat(themeVar("--ts-space-1"))||4;
  w.style.left=Math.round((fr.right-pr.left)/q+gap)+"px";w.style.right="auto";w.style.bottom=Math.max(parseFloat(themeVar("--ts-safe-bottom"))||0,Math.round(ph.offsetHeight-top-h+(h-w.offsetHeight)/2))+"px"}
/* the ✦ and Azu keep clear of what shares the foot of the screen: on the card, on the Locate Button's side, they rise above its pin */
function gbClear(){var w=ph.querySelector(".gbtn-wrap:not(.intour)");
  var lp=ph.querySelector(".ts-locate");if(!w||!lp||ui.stop==="closed"||getComputedStyle(lp).display==="none")return;var a=w.getBoundingClientRect(),b=lp.getBoundingClientRect(),q=ph.getBoundingClientRect().height/ph.offsetHeight;
  if(a.right>b.left&&a.left<b.right&&a.bottom>b.top&&a.top<b.bottom)w.style.bottom=Math.round((ph.getBoundingClientRect().bottom-b.top)/q+8)+"px"}
/* on the wall the ✦ keeps off the places (round P9.3, test12r's find: once a tour stopped, its label sat over the palace's marker and a
   tap there opened the ✦'s menu): over a marker or its name the label folds; still over one, the ✦ takes the other side of the screen, so a
   tap on a marker always reaches its place. Again each time the wall moves (camPaint.after). Unity: the guide button's anchor rule over
   the markers' screen rects (the same check, run on the camera's move) */
function gbAvoid(){var w=ph.querySelector(".gbtn-wrap:not(.intour)");if(!w)return;var base=D.guide.gbSide==="right",btn=w.querySelector(".gbtn"),az=w.querySelector(".azfab");w.classList.remove("gb-folded");w.classList.toggle("side-right",base);if(az)az.classList.remove("gb-through");G.gb.avoid="";
  if(ui.stop!=="closed"||!worldOn())return;var hits=function(el){return el?worldPlacesUnder(phRect(el),4):[]};
  // the ✦: its label folds, then it takes the other side; Azu beside it lets a tap through where he stands over a place
  var h=hits(btn);if(h.length){w.classList.add("gb-folded");G.gb.avoid="folded:"+h.join(",");h=hits(btn);if(h.length){w.classList.toggle("side-right",!base);G.gb.avoid="side:"+h.join(",")}}
  var ha=hits(az);if(ha.length){az.classList.add("gb-through");G.gb.avoid=(G.gb.avoid?G.gb.avoid+" · ":"")+"through:"+ha.join(",")}}
on("camPaint.after",function(){if(ph.querySelector(".gbtn-wrap:not(.intour)"))gbAvoid()});
/* on the card the ✦ and Azu never cover words: they stand on the card's foot band (card/chrome.js's cardFoot, the sheet's foot) */
/* in a tour the same rule for the tour's ✦ and its caption above the dock: a band of the dock's own colour behind that row (from just above
   the ✦ and the caption down under the dock), so the card's words (the hero's eyebrow at the first step) never sit under them */
function gbTourBand(){var w=ph.querySelector(".gbtn-wrap.intour"),d=ph.querySelector(".gdock"),old=ph.querySelector(".gbband.tour");
  if(!G.on||!w||!d||!w.getClientRects().length){if(old)old.remove();return}var top=w.offsetTop,bb=ph.querySelector(".gbubble");if(bb&&bb.getClientRects().length)top=Math.min(top,bb.offsetTop);
  var b=old||document.createElement("div"),t=Math.round(top-24);b.className="gbband tour";b.setAttribute("aria-hidden","true");b.style.top=t+"px";b.style.setProperty("--gbband",getComputedStyle(d).backgroundColor);if(!old)ph.insertBefore(b,d)}
function gbBand(){cardFoot()}
/* the label says "Guide" for 4 s of being seen, then folds into the ✦: the Locate Button's rule (card/locate.js's seenLabel) */
seenLabel({label:function(){return ph.querySelector(".gbtn:not(.tour) .gb-lab")},live:function(){return D.guide.gbFold&&D.guide.gbIcon!=="word"&&ui.view==="main"&&ui.stop!=="peek"},
  done:function(){return G.gb.folded},add:function(ms){return G.gb.shown+=ms},fold:function(){G.gb.folded=true;var l=ph.querySelector(".gbtn:not(.tour) .gb-lab");if(l)l.classList.add("fold")}});
/* the menu just above the ✦ and Azu, on their side */
var GB_NOTCH=47,GB_MENU_MIN=160;
function placeNear(d){var w=ph.querySelector(".gbtn-wrap");if(!w)return;var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,r=w.getBoundingClientRect();
  d.style.bottom=Math.round((pr.bottom-r.top)/q+8)+"px";if(D.guide.gbSide==="right"){d.style.right=Math.round((pr.right-r.right)/q)+"px";d.style.left="auto"}else{d.style.left=Math.round((r.left-pr.left)/q)+"px";d.style.right="auto"}
  /* the menu stays inside the phone's side margins: aligned to a ✦ near the edge (the wall's corner), its 224 px could run past it */
  /* (P10.13: every domain offers its row here (time, the map, the games, the moments, stories): on the wall the menu can grow past the
     phone's top; it keeps to the room above the ✦, under the notch (47 px), and scrolls inside it) */
  var room=Math.floor((r.top-pr.top)/q-8-GB_NOTCH);d.style.maxHeight=Math.max(GB_MENU_MIN,room)+"px";d.style.overflowY="auto";
  var m=parseFloat(themeVar("--ts-space-2"))||8,W=ph.offsetWidth,x=d.offsetLeft,dw=d.offsetWidth;if(x+dw>W-m){d.style.left=Math.max(m,W-m-dw)+"px";d.style.right="auto"}else if(x<m){d.style.left=m+"px";d.style.right="auto"}}
/* ----- round V7f1 (the V1f4 mockup): the guide panel's one place, whoever opens it (the AI button or Azu): App › 1.3.4 › Composer ›
   Guide panel. Sheet above the bar (the default): full width at the screen's sides, its foot above the bar (or the Mini in its place),
   its height --ts-guide-panel-h (a share of the screen, 46 %), the rows scrolling inside it. Centred card: the same height, centred
   between the top row and the bar. Things under it hide (world/world.js WORLD_CONTROLS). It still grows out of whoever opened it
   (gbGrowFrom: the page opens from its origin). Unity: GuidePanelView placed by the AppShell over the NavBarView (Native) ----- */
function gbPanelPlace(d){if(!d)return;var gp=D.app.main.guidePanel,H=ph.offsetHeight,m=parseFloat(themeVar("--ts-space-3"))||12,g=parseFloat(themeVar("--ts-space-2"))||8,
    bar=ph.querySelector(".mn-bar .ts-navbar")||ph.querySelector(".cmini"),bb=bar&&bar.getClientRects().length?phRect(bar):null,foot=bb&&bb.w>bb.h?bb.t-g:H-m,top=parseFloat(themeVar("--ts-touch-target"))*2||88,
    h=Math.round(Math.min(foot-top,H*Math.max(20,Math.min(80,+gp.h||46))/100));
  ph.style.setProperty("--ts-guide-panel-h",h+"px");d.classList.add("gb-sheet");d.classList.toggle("ts-sheet--stacked",ui.stop==="half"||ui.stop==="full");d.classList.toggle("gb-sheet--card",gp.place==="card");
  d.style.left=d.style.right=m+"px";d.style.width="auto";d.style.maxWidth="none";d.style.overflowY="auto";
  if(gp.place==="card"){d.style.bottom="auto";d.style.top=Math.round(top+(foot-top-h)/2)+"px";return}d.style.top="auto";d.style.bottom=Math.round(H-foot)+"px"}
/* ----- the ✦'s menu: Start (or Resume) the tour, Ask by typing or talking, Ask about the view (on the wall), How does this work? (Guide ›
   Guidance › How to use the card, In the ✦ menu: on the card it walks the card, on the wall one bubble says how the wall works), Things to
   try (round 9: Guide › Guidance › Overall › Things to try, In the ✦ menu: the checklist of the App items that teach; it opens whatever the
   visitor's Tips are, and while it has a row), the guide's settings ----- */
function gbItems(){var wall=ui.stop==="closed",out=[],hw=gdGroupById("howto");if(!wall||wallCardPoints().some(function(p){return p.id===(ui.m&&ui.m.poi||"painting")})){out.push("tour");/* round 17b: the one offer (a Stop in this visit, or a place kept from an earlier visit): Continue the tour (the tour item) and Start again */if(!G.on&&svOffer())out.push("again")}out.push("ask");if(wall&&D.wall.camCfg.on)out.push("view");if(hw&&hw.on!==false&&hw.inMenu)out.push("how");
  if(D.guidance.tryMenu!==false&&gdTryDefs().length)out.push("try");
  /* guidance round 12: the tour stopped for good before its promised quiz: Your 3 questions (from the steps heard), for the rest of the visit */
  if(typeof gdQuizOwed==="function"&&gdQuizOwed())out.splice(1,0,"quiz");out.push("settings");
  /* round 17c: after a tour ended here, What next? comes first until the visitor leaves the point (guide/tour-end.js) */
  if(!G.on&&typeof teOffered==="function"&&teOffered())out.unshift("next");
  /* round P10.1: a feature adds its own entries (gb.items; a held route's Continue and Start again: world/route-resume.js), each drawn by gb.item and run by gb.go.
     A fixed rule (decision pass, step 1): what plays on the wall (its moments, its games, A story here, the time control) is offered on the
     wall only (ui.stop "closed"); at Half the wall shows above the card, but the ✦ menu is the card's */
  return pipe("gb.items",out)}
/* P3.4a2: the menu is the List (components/lists.js) as a menu: each entry a row that acts on a tap, its icon in the row's tile, a second
   line where it has one (Continue's stop); the list's Dividers option draws between them; the menu's glass and its place are the ✦'s */
function gbMenuHtml(){var c=camView().central;return compHtml("list",{role:"menu",label:TXT("gb_name"),hook:"gbmenu",rows:gbItems().map(function(k){var own=firstAnswer("gb.item",k);if(own)return{button:true,title:own.title,line:own.line||"",lead:{icon:own.icon||"play"},attrs:' data-gbgo="'+k+'"'};
    var sv=k==="tour"&&!G.on?svOffer():null,t=k==="again"?TXT("sv_again"):k==="tour"?(sv?svLabel(sv):TXT("gb_start")+' · '+tourLength(tourMinutes())):k==="view"?(c?nameIn(TXT("gb_view_about"),"{0}",c.name):TXT("gb_view")):k==="how"?TXT("gd_how"):k==="try"?TXT("gd_try"):k==="quiz"?fmt(TXT("tour_menu_quiz"),gdQuizOwed()):k==="next"?TXT("te_title"):TXT("gb_"+k);
    return{button:true,title:t,line:sv&&sv.title?sv.title:"",lead:{icon:GBICO[k]},attrs:' data-gbgo="'+k+'"'}})})}
/* the ✦ as an action (the action bar's raised middle slot: the ✦ itself stands there, its tap opens its menu) */
actionDef("menu",{name:"The guide's ✦ and its menu",icon:"sparkles",face:"The ✦ itself (the guide's button stands in its slot)",word:"main_bar_guide",scopes:["app"],run:function(){gbMenu(true);return true}});
/* round V1c: the AI guide panel (today the ✦ menu: Start or Continue the tour, Ask, Ask about the view, ...; its content is designed in the AI
   guide phase) opened by the AI button or by the mascot, growing out of whichever was tapped (from: "azu" the mascot, else the button)
   and folding back into it */
function gbMenu(open,from){var was=overlayOn("menu");setOverlay("menu",open==null?!overlayOn("menu"):open);if(overlayOn("menu")&&!was){G.gb.from=from||"btn";G.gb.openAt=performance.now()}fabLayer();if(overlayOn("menu")&&!was)emit("menu.opened",G.gb.from==="azu"?"the mascot":"the ✦")}
/* the panel's origin: the tapped element's centre (its transform-origin), the entrance once per opening (a redraw keeps it still) */
function gbOrigin(){var az=G.gb.from==="azu"&&ph.querySelector(".azfab.az-free");return az||ph.querySelector(".gbtn-wrap:not(.intour) .gbtn")}
function gbGrowFrom(d){var o=gbOrigin();if(!d||!o)return;var a=phRect(o),m=phRect(d);d.style.transformOrigin=Math.round(a.l+a.w/2-m.l)+"px "+Math.round(a.t+a.h/2-m.t)+"px";
  if(G.gb.grown!==G.gb.openAt){G.gb.grown=G.gb.openAt;d.classList.add("gb-grow")}}
function gbGo(k){setOverlay("menu",false);if(firstAnswer("gb.go",k)===true){fabLayer();return}
  if(k==="tour"){if(!G.on&&svOffer())svContinue();else startTour();return}
  if(k==="again"){startTour();return}
  if(k==="next"){teSet("open");return}
  if(k==="ask"){if(firstAnswer("gbAsk.answer")!==undefined)return;startTour();pauseTour();G.askOpen=true;ui.dockH="full";renderGuide();var i=ph.querySelector("#gq");if(i)i.focus({preventScroll:true});return}
  if(k==="how"){fabLayer();gdWalk("the ✦ menu");return}
  if(k==="try"){fabLayer();gdTryOpen("the ✦ menu");return}
  if(k==="quiz"){fabLayer();gdQuizPull();return}
  if(k==="view"){setOverlay("ask",true);renderPhone(true);emit("view.opened","the ✦ menu");var q=ph.querySelector("#caq");if(q)q.focus({preventScroll:true});return}
  if(k==="settings"){setOverlay("settings",true);renderPhone(true);var v=ph.querySelector(".vset"),g=v&&v.querySelector(".vguide");if(g){v.scrollTop=Math.max(0,g.offsetTop-12);g.classList.remove("pfocus");void g.offsetWidth;g.classList.add("pfocus");setTimeout(function(){g.classList.remove("pfocus")},1800)}}}
/* a tour from a card at Half: the card rises to Full first (lowered again by the visitor, the tour goes on there) */
/* a tour starting: the card's ✦, its Azu and their band go (the tour has its own ✦ above the dock); the redraw that puts the card at Full
   runs before G.on is set, so it is marked as the tour's (G.gb.tour): fabLayer draws no second ✦ and Azu behind the tour's (guidance round 7's look fix) */
on("startTour.before",function(){var b=ph.querySelector(".gbtn-wrap .gbtn");G.morphFrom=b&&b.getClientRects().length?phRect(b):null;setOverlay("menu",false);ph.querySelectorAll(".gbtn-wrap,.gbmenu,.gbband").forEach(function(x){x.remove()});scr.style.paddingBottom="";if(ui.view==="main"&&ui.stop!=="full"&&!tourOnWall()){sheetTo("full");G.gb.tour=true;try{renderPhone(true)}finally{G.gb.tour=false}}});
on("stopTour.after",function(){ph.querySelectorAll(".gbtn-wrap.intour,.gbband.tour").forEach(function(x){x.remove()});fabLayer()});
/* ----- during a tour: the ✦ where the dock was (Compact), with the progress ring and a pause; a tap shows the dock again, the ✦ growing
   into it. Round 11: while the panel shows (Mini, Peek, Full) the ✦ is hidden: it became the panel (guide/dock.js's dkMorph) ----- */
on("renderGuide.after",function(){var o=ph.querySelector(".gbtn-wrap.intour");if(o)o.remove();if(!G.on||!gbOn()||!dockOn()||ui.dockH!=="compact")return;
  ph.insertAdjacentHTML("beforeend",gbWrapHtml(true));var w=ph.querySelector(".gbtn-wrap.intour"),d=ph.querySelector(".gdock");w.style.bottom=(d?ph.offsetHeight-d.offsetTop+8:22)+"px";placeBubble();gbTourBand()});
setInterval(function(){if(!G.on)return;var c=ph.querySelector(".gbtn.tour .pg"),b=ph.querySelector(".gbtn.tour .gb-bar"),p=gbProgress();if(c)c.style.strokeDasharray=(GBC*p).toFixed(1)+" "+GBC.toFixed(1);if(b)b.style.width=(p*100).toFixed(1)+"%";
  var w=ph.querySelector(".gbtn-wrap.intour"),d=ph.querySelector(".gdock");if(w)w.style.bottom=(d?ph.offsetHeight-d.offsetTop+8:22)+"px";gbTourBand()},200);
/* the bubble above the dock moves beside the ✦ (Mini, Peek), or above it (Compact) */
setInterval(function(){var b=ph.querySelector(".gbubble"),w=ph.querySelector(".gbtn-wrap.intour");if(!b)return;b.style.left=w&&ph.querySelector(".gdock")&&D.guide.gbSide==="left"?(w.offsetLeft+w.offsetWidth+8)+"px":"";b.style.right=w&&ph.querySelector(".gdock")&&D.guide.gbSide==="right"?(ph.offsetWidth-w.offsetLeft+8)+"px":""},150);
/* ----- the taps: the ✦ (its menu, or during a tour the dock), a menu item; a tap elsewhere closes the menu ----- */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gbtn],[data-gbgo]");
  if(!t){if(overlayOn("menu")&&!e.target.closest(".gbmenu,.azfab")){setOverlay("menu",false);fabLayer()}return}e.stopPropagation();
  if(t.dataset.gbtn){if(G.on){if(ui.dockH==="compact")G.morphFrom=phRect(t);ui.dockH=ui.dockH==="compact"?"mini":"compact";G.askOpen=false;renderGuide()}else gbMenu();return}
  if(t.dataset.gbgo){gbGo(t.dataset.gbgo);return}},true);
/* what a tap on Azu does (mascot/play.js asks): with the ✦ beside it, Mascot > Tap on Azu; as the button itself (Azu only), the ✦'s part.
   Points to the ✦ button pulls the guidance's The ✦ at once (guidance/service.js's gdPull; no ✦ to point at: it plays) */
function azuTapAct(){var c=D.guide;if(c.gbtn==="azu")return G.on?(ui.dockH==="compact"?"dock":"play"):"menu";if(c.azuTap==="menu")return G.on?"dock":"menu";return c.azuTap}
function azuTapDo(act){if(act==="menu"){gbMenu(null,"azu");return}if(act==="dock"){ui.dockH=ui.dockH==="compact"?"mini":"compact";renderGuide();return}if(act==="point"){if(!gdPull("gbhint","Tap on the mascot = Points to the ✦"))azPoke();return}azPoke()}
/* the card's scroll decides whether the hero's Start is still in sight */
var fabT=0;scr.addEventListener("scroll",function(){if(G.on||ui.stop==="closed")return;clearTimeout(fabT);fabT=setTimeout(function(){var had=!!ph.querySelector(".gbtn-wrap"),want=!heroStartSeen();if(had!==want)fabLayer()},120)},{passive:true});
/* and every 400 ms (a card still rising, a stop changed by a drag): the button follows what is on the screen */
setInterval(function(){if(G.on||ui.view!=="main"||ui.stop==="closed"||ui.stop==="peek")return;var had=!!ph.querySelector(".gbtn-wrap"),want=!heroStartSeen();if(had!==want)fabLayer();else if(had){gbClear();gbBand()}},400);
/* ----- the guide's settings, where the visitor's Settings live: the voice (the voices offered to visitors, each covering every line, and
   the phone's), its speed (the author's AudioSpeedRule preset: the chip's list), the captions, the music, the mascot; each only where the App's
   Settings offer it (D.app.settings.guide). The choices write P.guide, never D ----- */
on("settingsSlot.guide",function(h){var off=D.app.settings.guide,now={voice:voicePlan("line").set,speed:String(guideSpeed()),captions:guideSetting("captions"),mascot:guideSetting("mascot")};
  var mu=musicPick(),
    music=off.music===false?"":'<div class="vmusic">'+settingsSeg(TXT("settings_music"),"vmus","gmus","music",[["off",TXT("settings_music_off")]].concat(musicTracks().map(function(t){return[t.id,L(t.name)]})),mu)+(musicCredit(mu)?'<small class="vcredit">'+esc(musicCredit(mu))+'</small>':"")+
      '<label class="vvol"><span>'+TXH("settings_music_vol")+'</span><input data-visitor type="range" min="0" max="100" step="5" data-gmusvol="1" value="'+Math.round(musicVol()*100)+'" aria-label="'+TXH("settings_music_vol")+'"></label>'+(musicCredits().length?'<div class="vcredits">'+settingsLabel(TXT("settings_music_credits"))+musicCredits().map(function(c){return'<p>'+esc(c)+'</p>'}).join("")+'</div>':"")+'</div>';
  /* the guide's section: its title, then each group (the voice and the speed and the music the segmented; the captions and the
     mascot the switch); the guidance adds its tips and games to the same slot after them (guidance/present.js) */
  var sp=voiceSpeeds();return h+'<div class="vguide">'+settingsArea("sparkles","settings_guide","vguideh")+
    (off.voice!==false?settingsSeg(TXT("settings_voice"),"vvoice","gset","voice",voicesOffered().filter(function(id){return id!=="device"}).map(function(id){return[id,voiceSetVoices(id)]}).concat([["device",TXT("settings_voice_dev")]]),now.voice):"")+
    (off.speed!==false&&sp.length>1?settingsSeg(TXT("settings_speed"),"vspeed","gset","speed",sp.map(function(v){return[String(v),spd(v)+"×"]}),now.speed):"")+
    (off.captions!==false?settingsSwitch(TXT("settings_cc"),"vcc","gset","captions",!!now.captions):"")+music+
    (off.mascot===true?settingsSwitch(TXT("settings_mascot"),"vmascot","gset","mascot",!!now.mascot):"")+'</div>'});
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gset]");if(!t)return;e.stopPropagation();var q=t.dataset.gset.split("|");P.guide[q[0]]=q[0]==="speed"?parseFloat(q[1]):pval(q[1]);if(q[0]==="speed")voiceSpeed(P.guide.speed);emit("profileChanged","guide."+q[0]);renderAll(true)},true);
/* round 11: the visitor's music (Settings › The guide › Music): Off or a track's feeling, and its volume; it plays at once in a tour */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gmus]");if(!t)return;e.stopPropagation();P.guide.music=t.dataset.gmus.split("|")[1];emit("profileChanged","guide.music");musicApply();renderAll(true)},true);
ph.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.gmusvol)return;e.stopPropagation();P.guide.musicVol=+t.value;musicSet(false)},true);
/* the ✦ and Azu as the card shows them reach the phone's signature */
on("modelSig.sig",function(h){if(!sigWant(/D\.guide\.(gb|azuTap)/))return h;var m=overlayOn("menu");setOverlay("menu",false);var x="#gb:"+gbWrapHtml(false);setOverlay("menu",m);return h+x});

/* Editor: Guide tab > Guide button, after Guide panel */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var dk=d.querySelector('[data-fo="s7dock"]');if(!dk)return d.innerHTML;
  dk.insertAdjacentHTML("afterend",comp("s7gbtn","the visitor's own way in, always in one place, and the mascot beside it",
    row("Guide button",pseg("D.guide.gbtn",["both","azu","star"],["✦ and the mascot beside it","The mascot only","✦ only"]),"✦ and the mascot beside it: two roles. The ✦ is the visitor's: a tap opens its menu (Start or Resume the tour, Ask by typing or talking, Ask about the view on the wall, the guide's settings); during a tour it shows the progress as a ring and a tap shows or hides the dock. The mascot beside it takes the initiative (its remarks on the view and the hint to the ✦, said through Guide › 7.4 The mascot speaks up) and a tap on the mascot plays (Guide › 7.1 The mascot › Tap on the mascot). The mascot only: the mascot is the button, as before: a tap opens the menu, three taps and a long press still play; during a tour the mascot is the guide, and a tap at Compact brings the dock back. ✦ only: no mascot outside the tour; the guide's tips and remarks show as plain bubbles, signed with a small ✦. With Mascot Off (1 · The mascot) the ✦ shows alone whatever this says, and the plain bubbles carry the same ✦. On the card it shows once the hero's Start the guide is out of sight; on the wall, in the corner.")+
    row("Icon",pseg("D.guide.gbIcon",["star","face","word"],["✦","The mascot's face","The word"]),"What the button shows: the ✦ (the guide's own sign, gold on the dock's dark), the mascot's face (a small tile), or the word (Guide, never folded; during a tour the progress is a line under it).",true)+
    row("Label folds after 4 s",pseg("D.guide.gbFold",["true","false"],["On","Off"]),"On: the button says Guide beside the ✦ for 4 s of being seen (time counts only while it shows), then folds into the ✦, once a visit: the Locate Button's rule and code. Off: the word stays.",true)+
    '<div class="note">Unity: a UI Toolkit Button in the card\'s root, absolutely placed above the Navigation Bar (or the dock); the ring is drawn by generateVisualContent with Painter2D (Arc and Stroke, checked), its end angle the tour\'s progress; the label folds by a USS transition on width and opacity.</div>'));
  var f=innerOf(d,"s7gbtn");if(f)f.insertAdjacentHTML("beforeend",ownbar("s7gbtn")+ownPanels("s7gbtn"));return d.innerHTML});
/* a tap on Azu, and when the label folds (its time seen): behaviour */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(azuTap|gbFold|"));
/* each row's demo: the card scrolled past the hero, the ✦ and Azu; the label shown again, to fold */
rowDemos({"D.guide.gbtn":{past:true,ring:".gbtn-wrap"},"D.guide.gbIcon":{past:true,ring:".gbtn|.gbtn-wrap"},"D.guide.gbSide":{past:true,ring:".gbtn-wrap"},
  "D.guide.gbFold":{past:true,act:function(){G.gb.folded=false;G.gb.shown=0;fabLayer()},ring:".gbtn|.gbtn-wrap"}});

/* ----- round V1b (the developer: "Azu often blocks the screen"): the visitor moves Azu. A drag of the mascot beside the ✦ on the wall (8 px
   or more; a tap stays a tap) carries him under the finger; let go, he snaps to the nearer side's edge (his whole figure a
   space-2 inside it, round V7h0), at the height he was let go, kept between the top row and the action bar, and
   stays there (P.prefs.azuHome {side, y: a share of the screen's height}; Forget clears it). The visible twin: Settings › The guide ›
   Azu's place (Beside the ✦, Left edge, Right edge). Guide › 7.1 › The visitor may move Azu (On by default). A tip or a tour moves him
   from there as before; Reduce Motion: no spring. Unity: AzuDragRule (UITK PointerDown/Move/Up with CapturePointer, a critically damped
   spring in a scheduled update: Native), VisitorProfile's azu_home */
D.guide.azuDrag=true;
/* round V1d (the developer): his default home is the bottom left, floating above the bar (it was the right edge); never a slot in the bar */
var AZ_DRAG={slop:8,home:{side:"left",y:0.9}};
/* his place now (round V1c: never inside the AI button's group): the visitor's {side, y}, else his default edge; {side:"btn"}: he rests in
   the AI button (azIn) */
function azHome(){var h=D.guide.azuDrag&&P.prefs.azuHome||null;return h&&h.side!=="btn"?h:AZ_DRAG.home}
function azIn(){var h=P.prefs.azuHome||(D.app.main.azuStart==="btn"?{side:"btn"}:null);return!!(h&&h.side==="btn"&&gbOn()&&gbAzu()&&ui.view==="main"&&(ui.stop==="closed"||ui.stop==="peek"))}
/* the free place's box for a home: at its side's edge, at its height, inside the band between the top row and the bar */
function azHomeBox(h,w,hh){var W=ph.offsetWidth,H=ph.offsetHeight,t=parseFloat(themeVar("--ts-touch-target"))||44,lo=t*2.5,hi=H-hh-(parseFloat(themeVar("--ts-navbar-height"))||64)-t;
  /* round V1c: a rail at that side (a phone held sideways): he leans in from the rail's edge, never over it; with no bar under him he may go lower */
  var bar=ph.querySelector(".mn-bar .ts-navbar"),bb=bar&&bar.getClientRects().length?phRect(bar):null,rail=bb&&bb.h>bb.w,m=parseFloat(themeVar("--ts-space-2"))||8;if(rail)hi=H-hh-t;
  /* round V1d: the lean starts at the safe inset (a landscape phone's cut-out side), never under it */
  var sl=parseFloat(themeVar("--ts-safe-left"))||0,sr=parseFloat(themeVar("--ts-safe-right"))||0;
  /* round V7h0 (decided: the whole figure, floating above the bar): his box a space-2 inside the safe edge, never leaning past it */
  var x=h.side==="left"?(rail&&bb.l<W/2?bb.l+bb.w+m:sl+m):(rail&&bb.l>W/2?bb.l-m-w:W-sr-m-w);
  /* round V1d: a bottom sheet under him (the Mini: world/world.js WORLD_CONTROLS) lifts him above it; gone, he is back at his height */
  var sh=null;worldControls().forEach(function(b){if(b.l<x+w&&b.l+b.w>x&&b.t+b.h>H*0.6&&(sh===null||b.t<sh))sh=b.t});if(sh!==null)hi=Math.min(hi,sh-hh-m);
  return{x:x,y:Math.max(lo,Math.min(hi,h.y*H))}}
/* after each draw: the mascot taken out of the ✦'s group to his home */
function azHomePlace(){var az=ph.querySelector(".gbtn-wrap.onwall .azfab, .azfab.az-free"),h=azHome();if(!az||!gbOn())return;
  if(!az.classList.contains("az-free")){az.classList.add("az-free");ph.appendChild(az)}var b=azHomeBox(h,az.offsetWidth,az.offsetHeight);
  /* round V1d: never over a place's marker: he rises in 8 px steps (up to three touch targets); still over one, a tap passes through him */
  /* round V7h0: the open panel (the card on the wall, On tap) and its line come first on the ladder: he rises off them too */
  var pb=typeof wpOpenBox==="function"?wpOpenBox():null,ln=pb&&typeof wpOpenLine==="function"?wpOpenLine():null,
    onPanel=function(y){var a={l:b.x,t:y,w:w,h:hh};return!!pb&&(a.l<pb.l+pb.w&&a.l+a.w>pb.l&&a.t<pb.t+pb.h&&a.t+a.h>pb.t||!!ln&&wpSegHits(ln,a,2))};
  var w=az.offsetWidth,hh=az.offsetHeight,under=function(y){return(worldOn()&&ui.stop==="closed"?worldPlacesUnder({l:b.x,t:y,w:w,h:hh},4,true).length:0)+(onPanel(y)?1:0)},y=b.y,top=Math.max(0,b.y-3*(parseFloat(themeVar("--ts-touch-target"))||44));
  while(under(y)&&y-8>=top)y-=8;if(under(y))y=b.y;
  az.style.left=Math.round(b.x)+"px";az.style.top=Math.round(y)+"px";az.classList.toggle("az-left",h.side==="left");az.classList.toggle("gb-through",!!under(y))}
/* round V1c (the bar rechecked with the AI button alone): on the wall the AI button stands on its own slot's centre, whatever the bar's
   form (the Tab bar's four slots put it off the bar's middle: Explore crowded it); a rail (a phone held sideways) the same along its
   height. Unity: GuideButtonView's anchor = the slot's rect (Native) */
function gbSlotAlign(){var w=ph.querySelector(".gbtn-wrap.onwall:not(.intour)"),b=w&&w.querySelector(".gbtn"),sl=ph.querySelector('.mn-bar .ts-navbar__item[data-navsec="menu"]');if(!w||!b)return;w.style.marginLeft=w.style.marginTop="";if(!sl||!sl.getClientRects().length)return;
  var q=ph.getBoundingClientRect().width/ph.offsetWidth||1,a=b.getBoundingClientRect(),c=sl.getBoundingClientRect(),bar=sl.closest(".ts-navbar").getBoundingClientRect();
  if(bar.width>=bar.height)w.style.marginLeft=Math.round((c.left+c.width/2-a.left-a.width/2)/q)+"px";else w.style.marginTop=Math.round((c.top+c.height/2-a.top-a.height/2)/q)+"px"}
on("fabLayer.after",gbSlotAlign);
on("fabLayer.after",azHomePlace);on("miniPaint.after",azHomePlace);
/* round V7h0: the card on the wall is drawn after the bar (renderPhone.after): his place again once it stands, so he rises off it and its line */
on("renderPhone.after",function(){if(typeof cwOn==="function"&&cwOn())setTimeout(azHomePlace,0)});on("cw.shown",function(){setTimeout(azHomePlace,0)});on("wp.moved",function(){setTimeout(azHomePlace,0)});
/* round V1c: the AI panel opened by the mascot is placed once he stands at his home (after the draw that takes him out of the group) */
/* round V7f1: the panel opened by Azu grows out of him once he stands at his home (its place is the same: gbPanelPlace) */
on("fabLayer.after",function(){var gm=ph.querySelector(".gbmenu");if(gm&&G.gb.from==="azu")gbGrowFrom(gm)});
/* the first time Azu stands on the wall with the bar (the visitor may move him): his tip, once, said and shown beside him (P.prefs.azuTip;
   Forget clears it). Unity: a guidance tip (once) on the mascot (Native) */
function azTip(){var az=ph.querySelector(".gbtn-wrap.onwall .azfab");if(!az||!D.guide.azuDrag||P.prefs.azuTip||!mainOn()||G.on||D.guidance.on===false||G.gd&&G.gd.manual||typeof unpromptedMayNow==="function"&&!unpromptedMayNow("azu.tip"))return;P.prefs.azuTip=true;if(typeof unpromptedAfter==="function")unpromptedAfter("azu.tip","shown");
  var t=TXT("az_drag_tip"),b=document.createElement("div");b.className="az-tip";b.setAttribute("role","status");b.textContent=t;ph.appendChild(b);var r=az.getBoundingClientRect(),q=ph.getBoundingClientRect(),k=q.width/ph.offsetWidth||1;
  b.style.left=Math.max(8,Math.min(ph.offsetWidth-b.offsetWidth-8,(r.left-q.left)/k+r.width/k/2-b.offsetWidth/2))+"px";b.style.top=Math.max(8,(r.top-q.top)/k-b.offsetHeight-8)+"px";
  if(!P.guide.mute)say(t,null,null,{owner:"world/guide-button"});setTimeout(function(){b.remove();if(typeof unpromptedAfter==="function")unpromptedAfter("azu.tip","ended")},6000)}
/* after 10 s on the wall with nothing else (the one unprompted manager decides: never over a card, a tip, a sentence) */
var AZT=0;on("fabLayer.after",function(){clearTimeout(AZT);if(!P.prefs.azuTip)AZT=setTimeout(azTip,10000)});
unpromptedDef("azu.tip",{cls:"tip",priority:4,pace:"once",el:".az-tip",name:"Azu's first-time tip: he may be dragged",node:"7.1",unity:"AzuDragRule"});
on("voice.lines",function(R){R.add("world/guide-button","Azu's first-time tip: he may be dragged",R.tx("az_drag_tip"),"recorded")});
on("fabLayer.before",function(){ph.querySelectorAll(".azfab.az-free").forEach(function(x){x.remove()})});
/* round V1c: the drag listens on the document in the capture phase (the mascot's own pointerup stops at the phone: a tap left the drag
   listening, and the next finger move carried him off) */
ph.addEventListener("pointerdown",function(e){var az=e.target.closest&&e.target.closest(".azfab");if(!az||!D.guide.azuDrag||e.button>0)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth||1,
    r=az.getBoundingClientRect(),dx=(e.clientX-r.left)/q,dy=(e.clientY-r.top)/q,x0=e.clientX,y0=e.clientY,moved=false;
  function mv(ev){if(!moved&&Math.hypot(ev.clientX-x0,ev.clientY-y0)<AZ_DRAG.slop*q)return;if(!moved){moved=true;if(!az.classList.contains("az-free")){az.classList.add("az-free");ph.appendChild(az)}az.classList.add("az-carried");az.classList.remove("az-snap")}
    az.style.left=Math.round((ev.clientX-pr.left)/q-dx)+"px";az.style.top=Math.round((ev.clientY-pr.top)/q-dy)+"px";gbDropHalo(ev)}
  function up(ev){document.removeEventListener("pointermove",mv,true);document.removeEventListener("pointerup",up,true);gbDropHalo(null);if(!moved)return;az.classList.remove("az-carried");
    var cx=(ev.clientX-pr.left)/q-dx+az.offsetWidth/2,gb=ph.querySelector(".gbtn-wrap.onwall .gbtn"),gr=gb&&gb.getBoundingClientRect();
    az.dataset.dragged="1";setTimeout(function(){delete az.dataset.dragged},0);feedback("tap");
    if(gr&&ev.clientX>=gr.left-12&&ev.clientX<=gr.right+12&&ev.clientY>=gr.top-12&&ev.clientY<=gr.bottom+12){azJump(true);return}
    P.prefs.azuHome={side:cx<ph.offsetWidth/2?"left":"right",y:Math.round(((ev.clientY-pr.top)/q-dy)/ph.offsetHeight*1000)/1000};
    az.classList.add("az-snap");azHomePlace();emit("profileChanged","prefs")}
  document.addEventListener("pointermove",mv,true);document.addEventListener("pointerup",up,true)},true);
/* round V7f1: while Azu is carried over the AI button (its hit area, 12 px round it), a dashed "drop here" halo rings it, playing the
   style's Attention once as it appears. Unity: a ring sprite on the button (Import; UI Toolkit has no dashed border), the Attention preset */
function gbDropOver(ev){var gb=ph.querySelector(".gbtn-wrap.onwall .gbtn"),gr=gb&&gb.getBoundingClientRect();return gr&&ev.clientX>=gr.left-12&&ev.clientX<=gr.right+12&&ev.clientY>=gr.top-12&&ev.clientY<=gr.bottom+12?gb:null}
function gbDropHalo(ev){var gb=ev&&gbDropOver(ev),was=ph.querySelector(".gbtn.gb-drop");if(was&&was!==gb)was.classList.remove("gb-drop");if(gb&&!gb.classList.contains("gb-drop")){gb.classList.add("gb-drop");fxPlay(gb,fxResolve("attention"))}}
/* a drag is not a tap */
ph.addEventListener("click",function(e){var az=e.target.closest&&e.target.closest(".azfab");if(az&&az.dataset.dragged){e.stopPropagation();e.preventDefault()}},true);
/* the twin in Settings › The guide */
on("settingsSlot.guide",function(h){if(!D.guide.azuDrag||!gbAzu())return h;var c=azHome();
  return h+'<div class="vazu">'+settingsSeg(TXT("settings_azu_place"),"vazusel","azhome","azu",[["fab",TXT("settings_azu_fab")],["left",TXT("settings_azu_left")],["right",TXT("settings_azu_right")]],P.prefs.azuHome&&P.prefs.azuHome.side==="btn"?"fab":c.side)+'</div>'});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-azhome]");if(!b)return;e.stopPropagation();var v=b.dataset.azhome.split("|")[1];
  P.prefs.azuHome=v==="fab"?{side:"btn"}:{side:v,y:(P.prefs.azuHome&&P.prefs.azuHome.y)||AZ_DRAG.home.y};emit("profileChanged","prefs");renderAll(true)},true);
/* ----- round V1c: the mascot jumps into the AI button and rests there (dropped on it, or Settings › Azu's place › In the AI button), and
   jumps out (a drag out of the button, or Settings: an edge). One arc in, one out; Reduce Motion: a fade. Unity: AzuJumpRule (a UITK
   tween on translate, scale and opacity along an arc, Native). Thinking there and roaming the screen: the AI guide phase ----- */
function azJump(into){var az=ph.querySelector(".azfab.az-free"),gb=ph.querySelector(".gbtn-wrap.onwall .gbtn"),calm=motionOf("mascot")!=="play"||ph.classList.contains("ts-motion-reduced");
  var done=function(){P.prefs.azuHome=into?{side:"btn"}:{side:AZ_DRAG.home.side,y:AZ_DRAG.home.y};emit("profileChanged","prefs");emit("azu.jumped",into?"in":"out");fabLayer();
    if(!into){var na=ph.querySelector(".azfab.az-free"),g2=ph.querySelector(".gbtn-wrap.onwall .gbtn");if(na&&g2)azArc(na,g2,false,calm)}};
  if(into&&az&&gb){azArc(az,gb,true,calm).then(done);return}done()}
/* the arc between the mascot and the button (in: from him to it, shrinking; out: from it to him, growing) */
function azArc(az,gb,into,calm){var a=az.getBoundingClientRect(),b=gb.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth||1,
    dx=(b.left+b.width/2-a.left-a.width/2)/q,dy=(b.top+b.height/2-a.top-a.height/2)/q,ms=themeMs("--ts-duration-slow")||350,
    far={translate:dx+"px "+dy+"px",scale:.3,opacity:0},mid={translate:(dx/2)+"px "+(dy/2-60)+"px",scale:.75,opacity:1,offset:.5},near={translate:"0px 0px",scale:1,opacity:1};
  var k=calm?(into?[{opacity:1},{opacity:0}]:[{opacity:0},{opacity:1}]):into?[near,mid,far]:[far,mid,near];
  var an=az.animate(k,{duration:calm?ms:ms*1.6,easing:themeVar("--ts-ease-in-out"),fill:"forwards"});return an.finished.then(function(){an.cancel()},function(){})}
/* a drag out of the AI button while he rests there: he jumps out under the finger's side */
ph.addEventListener("pointerdown",function(e){var gb=e.target.closest&&e.target.closest(".gbtn.gb-rest");if(!gb||!D.guide.azuDrag||e.button>0)return;var x0=e.clientX,y0=e.clientY,q=ph.getBoundingClientRect().width/ph.offsetWidth||1;
  function mv(ev){if(Math.hypot(ev.clientX-x0,ev.clientY-y0)<AZ_DRAG.slop*3*q)return;document.removeEventListener("pointermove",mv,true);document.removeEventListener("pointerup",up,true);gb.dataset.dragged="1";setTimeout(function(){delete gb.dataset.dragged},0);
    AZ_DRAG.home.side=ev.clientX-ph.getBoundingClientRect().left<ph.getBoundingClientRect().width/2?"left":"right";azJump(false)}
  function up(){document.removeEventListener("pointermove",mv,true);document.removeEventListener("pointerup",up,true)}
  document.addEventListener("pointermove",mv,true);document.addEventListener("pointerup",up,true)},true);
ph.addEventListener("click",function(e){var gb=e.target.closest&&e.target.closest(".gbtn.gb-rest");if(gb&&gb.dataset.dragged){e.stopPropagation();e.preventDefault()}},true);
function azDragDemo(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();goScreen("main",{stop:"closed"});P.prefs.azuHome={side:"right",y:0.55};renderPhone(false)}
rowDemos(function(key){if(key==="D.guide.azuDrag")return{wall:true,wait:0,act:azDragDemo,ring:".azfab"}});
/* round V7f1: the composer's Azu and panel rows reach the phone's signature (where Azu starts, the panel's place and height) */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.app\.main\.(azuStart|guidePanel)/))return h;var k=P.prefs.azuHome;P.prefs.azuHome=null;var x="#azstart:"+(D.app.main.azuStart==="btn"?"btn":"float")+"#panel:"+D.app.main.guidePanel.place+"|"+D.app.main.guidePanel.h;P.prefs.azuHome=k;return h+x});
on("modelSig.sig",function(h){if(!sigWant(/^@D\.guide\.azuDrag/))return h;return h+"#azdrag:"+D.guide.azuDrag+JSON.stringify(azHome())});
