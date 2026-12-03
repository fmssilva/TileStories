/* The guide's button (✦) and Azu beside it (fabLayer): the ✦ is the visitor's own way in, always in one place, its menu (the tour, Ask, Ask about the view, the guide's settings; opening it is menu.opened), its label folding once seen, during a tour the progress ring and the dock shown or hidden; Azu beside it takes the initiative through the guidance (Guide › Guidance: its remarks on what the camera sees, Content › What's in view; the hint that points at the ✦, App › The wall › The ✦). */
D.guide.gbtn="both";D.guide.gbIcon="star";D.guide.gbSide="left";D.guide.gbFold=true;
G.gb={shown:0,folded:false};
COMP.s7gbtn=["Guide","Guide button"];
/* the mascot's face for the ✦ (art: drawn in the theme's roles, not a line icon; Unity: a sprite) */
/* not an icon (the guide button's face, the mascot): drawn here, Unity a sprite */
var GBFACE='<svg viewBox="0 0 24 24" aria-hidden="true"><rect x="3.2" y="3.2" width="17.6" height="17.6" rx="4.6" style="fill:var(--ts-surface);stroke:var(--ts-accent)" stroke-width="1.8"/><circle cx="9.2" cy="11" r="1.7" style="fill:var(--ts-ink)"/><circle cx="14.8" cy="11" r="1.7" style="fill:var(--ts-ink)"/><path d="M9.3 15q2.7 2.1 5.4 0" style="stroke:var(--ts-ink)" stroke-width="1.6" fill="none" stroke-linecap="round"/></svg>';
/* the ✦ menu's glyphs (uiIcon(): components/registry.js) */
var GBICO={again:"again",quiz:"star",tour:"play",ask:"chat",view:"eye",settings:"sliders",how:"help",try:"try",next:"compass"};
/* guidance round 15b, the developer (2026-11-11): Mascot Off (Guide › 7.1 Azu › Mascot) is the ✦ alone: no Azu picture beside it, on the
   card and on the wall (Guide button = Azu only shows the ✦ then); a guide bubble with no Azu beside it carries a small ✦ (guidance/present.js) */
function gbOn(){return D.guide.gbtn!=="azu"||guideSetting("mascot")===false}
function gbAzu(){return D.guide.gbtn!=="star"&&guideSetting("mascot")!==false}
/* ----- the ✦: bottom left (or right), above the Navigation Bar on the card once the hero's Start the guide is out of sight (the hero is the
   way in until then), in the corner on the wall; during a tour above the dock, or at Compact where the dock was ----- */
function heroStartSeen(){var g=scr.querySelector(".hero .gstart");if(!g)return false;var r=g.getBoundingClientRect(),b=scr.getBoundingClientRect();return r.bottom>b.top&&r.top<b.bottom}
/* during a tour: how far it has come, the step done and the share of the line said */
function gbProgress(){var n=D.tour.guideSteps.length||1,w=(G.words||[]).length,k=G.hl&&G.hl.k>=0?G.hl.k+1:0;return Math.min(1,(G.i+(w?Math.min(1,k/w):0))/n)}
var GBC=2*Math.PI*22.5;
function gbHtml(tour){var c=D.guide,ic=c.gbIcon,word=ic==="word",p=tour?gbProgress():0,fold=!word&&(tour||c.gbFold&&G.gb.folded);
  return'<button type="button" class="gbtn ic-'+ic+(tour?" tour":"")+'" data-gbtn="1" aria-label="'+TXH(tour?"gb_toggle":"gb_name")+'"'+(tour?' aria-pressed="'+(ui.dockH!=="compact")+'"':' aria-haspopup="menu" aria-expanded="'+!!overlayOn("menu")+'"')+'>'+
    /* not an icon (a progress ring): drawn here, Unity Painter2D */
    (tour&&!word?'<svg class="gb-ring" viewBox="0 0 52 52" aria-hidden="true"><circle cx="26" cy="26" r="22.5" class="tr"/><circle cx="26" cy="26" r="22.5" class="pg" style="stroke-dasharray:'+(GBC*p).toFixed(1)+' '+GBC.toFixed(1)+'"/></svg>':"")+
    (word?"":'<span class="gb-ic">'+(ic==="face"?GBFACE:uiIcon("sparkles","fill"))+'</span>')+'<span class="gb-lab'+(fold?" fold":"")+'">'+TXH("gb_label")+'</span>'+(tour&&word?'<i class="gb-bar" style="width:'+(p*100).toFixed(1)+'%"></i>':"")+'</button>'}
/* the guide's place (round L3d): one rule in every format, never over words. On the wall the ✦ stands in the action bar's middle slot (the
   rail's on a landscape phone) with Azu beside the bar; while a sheet covers the bar (the card at Half or Full) the ✦ takes the
   sheet's foot, its leading corner after Close, and Azu yields (the card's own Start the guide carries him); on Explore the ✦ sits in the head's corner, in the
   page's flow. Unity: GuideButtonView's anchor = the visible bar's middle slot (ActionBar | the sheet's NavBar | the screen's head) */
function gbSpot(tour){return tour?"tour":ui.view==="explore"?"head":ui.stop==="closed"?"wall":"foot"}
function gbWrapHtml(tour){var place=gbSpot(tour),wall=place==="wall",az=gbAzu()&&wall?'<button type="button" class="azfab'+(wall?" onwall":"")+'" aria-label="'+TXH("fab_label")+'">'+mascotStill()+'</button>':"",
    pz=tour&&ui.dockH==="compact"?'<button type="button" class="gb-pause" data-g="'+(G.paused?"play":"pause")+'" aria-label="'+(G.paused?TXH("guide_ctrl_play"):TXH("guide_ctrl_pause"))+'">'+uiIcon(G.paused?"play":"pause")+'</button>':"";
  return'<div class="gbtn-wrap side-'+D.guide.gbSide+(wall?" onwall":"")+(tour?" intour":"")+(place==="foot"?" gb-infoot":place==="head"?" gb-inhead":"")+'" data-gbplace="'+place+'">'+(gbOn()||!wall?gbHtml(tour):"")+pz+az+'</div>'}
function fabLayer(){emitLatestFirst("fabLayer.before");ph.querySelectorAll(".gbtn-wrap:not(.intour),.gbmenu").forEach(function(x){x.remove()});
  if(!(ui.view==="main"||ui.view==="explore"&&!cameraOn())||G.on||G.gb.tour||ui.stop==="peek"||(overlayOn("ask")&&ui.stop==="closed")||(ui.stop!=="closed"&&heroStartSeen())){setOverlay("menu",false);gbBand();return}
  var xh=gbSpot(false)==="head"&&ph.querySelector(".xp-h");if(xh){var xc=xh.querySelector("[data-xpwall]");(xc||xh).insertAdjacentHTML(xc?"beforebegin":"beforeend",gbWrapHtml(false))}
  else ph.insertAdjacentHTML("beforeend",gbWrapHtml(false));
  if(overlayOn("menu")){ph.insertAdjacentHTML("beforeend",gbMenuHtml());placeNear(ph.querySelector(".gbmenu"))}
  gbClear();gbFootAlign();gbAvoid();gbBand();emit("fabLayer.after")}
/* on a sheet the ✦ stands in the card's own bar when that bar is the sheet's foot (Half: Close · ✦ … Contents), right after Close, on the
   bar's line; with the bar up at the head (Full) it keeps the foot's leading corner (the style sheet's place) */
function gbFootAlign(){var w=ph.querySelector(".gbtn-wrap.gb-infoot"),bar=ph.querySelector(".ts-topbar__bar");if(!w||!bar||!bar.getClientRects().length)return;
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
function gbMenu(open){var was=overlayOn("menu");setOverlay("menu",open==null?!overlayOn("menu"):open);fabLayer();if(overlayOn("menu")&&!was)emit("menu.opened","the ✦")}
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
function azuTapDo(act){if(act==="menu"){gbMenu();return}if(act==="dock"){ui.dockH=ui.dockH==="compact"?"mini":"compact";renderGuide();return}if(act==="point"){if(!gdPull("gbhint","Tap on the mascot = Points to the ✦"))azPoke();return}azPoke()}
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
    row("Side",pseg("D.guide.gbSide",["left","right"],["Left","Right"]),"Bottom left (the thumb of a right hand reaches the card's middle; the Locate Button keeps its place) or bottom right. The mascot stands beside it, on the inside.",true)+
    row("Label folds after 4 s",pseg("D.guide.gbFold",["true","false"],["On","Off"]),"On: the button says Guide beside the ✦ for 4 s of being seen (time counts only while it shows), then folds into the ✦, once a visit: the Locate Button's rule and code. Off: the word stays.",true)+
    '<div class="note">Unity: a UI Toolkit Button in the card\'s root, absolutely placed above the Navigation Bar (or the dock); the ring is drawn by generateVisualContent with Painter2D (Arc and Stroke, checked), its end angle the tour\'s progress; the label folds by a USS transition on width and opacity.</div>'));
  var f=innerOf(d,"s7gbtn");if(f)f.insertAdjacentHTML("beforeend",ownbar("s7gbtn")+ownPanels("s7gbtn"));return d.innerHTML});
/* a tap on Azu, and when the label folds (its time seen): behaviour */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(azuTap|gbFold|"));
/* each row's demo: the card scrolled past the hero, the ✦ and Azu; the label shown again, to fold */
rowDemos({"D.guide.gbtn":{past:true,ring:".gbtn-wrap"},"D.guide.gbIcon":{past:true,ring:".gbtn|.gbtn-wrap"},"D.guide.gbSide":{past:true,ring:".gbtn-wrap"},
  "D.guide.gbFold":{past:true,act:function(){G.gb.folded=false;G.gb.shown=0;fabLayer()},ring:".gbtn|.gbtn-wrap"}});
