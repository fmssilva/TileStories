/* The Mini (round V7f1, the V1f4 mockup; EDITOR_INDEX 1.2.4: "one element for the card's audio and the guide's Mini"): the one small
   sheet at the screen's foot for the card while it is not open, in two states. Minimised: ⌄ in the card's header, or a swipe down from
   Half (the sheet's Peek stop). On the wall: the card beside its place (world/card-wall.js, ui.cw). The guide talks on in both; the
   card's audio plays on (Detail Card › 4.1 › Mini player › Keeps playing).
   Row 1: X · the place's photo and name (a tap opens the card at Half, on the screen) · while the guide speaks, the guide capsule
   (guide/capsule.js) and -10 s · "Put it on the wall" (minimised) or ⌄ (on the wall: back to minimised). Row 2: the live caption, full
   width, while the guide speaks (Settings › The guide › Captions).
   Its place (App › 1.3.4 › The AR screen's composer › Mini position, D.app.main.miniPlayer): Replaces the bar (the default: the Mini
   stands where the action bar was, the AI button with it; the capsule in the Mini) or Above the bar (the bar stays; the capsule sits in
   the AI button, world/guide-button.js; -10 s and the caption stay here). On the wall it always takes the bar's place.
   X while the guide speaks asks first (guide/controls.js, Guide › 7.2 › Stop): the Mini stays until it is answered; silent, X closes.
   The media pop-out above it: a step whose block has a picture or a video shows it until the next step; a tap opens the card at Half
   at that block.
   Every piece over the wall is a bottom sheet (world/world.js WORLD_CONTROLS): names keep above it, markers under it hide.
   Glass: the light glass over the camera (30 §3.5). Unity: MiniPlayerView (Card), placed by the AppShell in the NavBarView's slot (or
   above it); the sheet's Peek stop is its state (SheetStop.Mini), CardOnWall its other; MediaPopOutView beside it. */
/* minimised, or the card on the wall */
function miniOn(){return ui.view==="main"&&(ui.stop==="peek"||miniWall())}
function miniWall(){return typeof cwOn==="function"&&cwOn()}
/* the Mini stands in the action bar's place (the bar and its AI button are not drawn) */
function miniReplacesBar(){return miniOn()&&(miniWall()||D.app.main.miniPlayer!=="above")}
// the guide talks now (a tour, or a line said or held outside one)
function miniTalks(){return G.on||voiceTalking()}
/* the capsule sits in the Mini (Replaces the bar), else in the AI button */
function miniCapsuleHere(){return miniTalks()&&D.guide.miniCtl!=="line"&&(miniReplacesBar()||!mainBarHasGuide())}
/* what plays now: the guide's step, else the place's line */
function miniLineText(){if(G.on){var st=D.tour.guideSteps[G.i];return nameIn(TXT("mini_step"),"{0}",String(G.i+1)).replace("{1}",String(D.tour.guideSteps.length))+(st?" · "+stepTitle(st):"")}return L(D.poi.hero.line||D.poi.hero.eyebrow||T("",""))}
/* the line under the name: none while the caption row speaks; on the wall, how to read it here */
function miniSubText(){if(miniCapOn())return"";if(miniTalks())return miniLineText();return miniWall()?TXT("mini_wall_line"):miniLineText()}
function miniHtml(){var h=D.poi.hero,pic=mediaSrc(h.pic||"media:paco_hero"),talk=miniTalks(),sub=miniSubText(),line=D.guide.miniCtl==="line"&&talk;
  var ctl=talk?(miniCapsuleHere()?gcapHtml({b10:true,hook:"cmini__gcap"}):G.on?dkSkip("back10","cmini__b10"):"")+(D.guide.miniCtl==="pausestop"&&G.on?dkStopB("cmini__stop"):""):"";
  /* round V7f2: the card on the wall moved or sized by the visitor: Back to its place, before ⌄ (only while it is moved) */
  var home=miniWall()&&wpMoved(ui.cw)?compHtml("chip",{label:TXT("cw_home"),attrs:' data-cmini="home"'}):"";
  var end=miniWall()?home+compHtml("iconButton",{icon:"down",size:"s",aria:TXT("mini_off_wall"),attrs:' data-cmini="down"'}):typeof cwCan==="function"&&cwCan()&&D.card.ctl.top.where?compHtml("iconButton",{icon:"toWall",size:"s",aria:TXT("mini_to_wall"),attrs:' data-cmini="wall"'}):"";
  return'<div class="gd-mrow gd-main">'+compHtml("iconButton",{icon:"close",size:"s",aria:TXT("card_close"),attrs:' data-cmini="close"'})+
    '<span class="gd-line cmini__line" data-cmini="'+(line?"pp":"open")+'" role="button" tabindex="0" aria-label="'+esc(L(h.title))+" · "+TXH(line?(G.paused?"gcap_resume":"gcap_pause"):"mini_open_here")+'">'+
      /* round V7f2: no photo while the capsule or Back to its place shows, so the name keeps its room (it read "The…") */
      (miniCapsuleHere()||home?"":'<span class="cmini__pic" aria-hidden="true"><img alt="" src="'+esc(pic)+'"></span>')+'<span class="cmini__words"><b class="gd-mt">'+esc(L(h.title))+'</b>'+(sub?'<small class="cmini__time">'+esc(sub)+'</small>':"")+'</span></span>'+
    ctl+end+'</div>'+(miniCapOn()?'<p class="cmini__cap" aria-live="polite">'+esc(miniCap())+'</p>':"")}
/* the live caption (the developer, V1b review: status in view, deaf visitors follow the guide): the sentence said now, while the guide talks
   and the visitor's captions are on (Settings › The guide › Captions); two lines at most, full width */
function miniCapOn(){return G.on&&guideSetting("captions")!==false}
function miniCap(){var w=G.words||[],k=G.hl&&G.hl.k>=0?G.hl.k:0;if(!w.length)return"";var a=typeof sentenceStart==="function"?sentenceStart(k):Math.max(0,k-6),e=a;
  while(e<w.length-1&&!/[.!?…](["”»)]*)$/.test(w[e].w))e++;return w.slice(a,e+1).map(function(x){return x.w}).join(" ")}
setInterval(function(){if(!miniOn()||!miniCapOn())return;var c=ph.querySelector(".cmini__cap"),t=miniCap();if(c&&c.textContent!==t)c.textContent=t},300);
function miniPaint(){var o=ph.querySelector(".cmini"),had=!!o;if(o)o.remove();ph.classList.toggle("card-min",ui.view==="main"&&ui.stop==="peek");ph.classList.toggle("mini-wall",miniWall());ph.classList.toggle("mini-bar",miniReplacesBar());
  if(miniOn()){var d=document.createElement("div");d.className="cmini cmini--card ts-mat-glass ts-mat-glass--raised"+(miniReplacesBar()?" cmini--bar":"")+(miniWall()?" cmini--wall":"")+(miniCapOn()?" cmini--cap":"");d.setAttribute("role","region");d.setAttribute("aria-label",L(D.poi.hero.title));d.innerHTML=miniHtml();ph.appendChild(d);
    /* it enters as a panel (the style's Effect defaults, 1.2.9) the first time it shows, never at a redraw */
    if(!had&&!ui.miniShown)fxPlay(d,fxResolve("enter_panel"));ui.miniShown=true}else ui.miniShown=false;
  mpopPaint();
  /* round V1d: Azu's home stands above it (world/guide-button.js), and comes back once it is gone */
  emit("miniPaint.after")}
ui.miniShown=false;
on("renderPhone.after",miniPaint);on("configChanged",miniPaint);on("profileChanged",miniPaint);
/* round V1e: a line starts, ends or pauses outside a tour: the capsule shows or goes */
["say.after","sayDevice.ended","voiceNow","guide.paused","guide.resumed","stopTour.after"].forEach(function(ev){on(ev,function(){if(miniOn())setTimeout(miniPaint,0)})});
/* the guide's step moves on while it talks */
on("runStep.before",function(){if(miniOn())setTimeout(miniPaint,0)});
/* a tap: close (asks first while the guide speaks: guide/controls.js miniStopAsk); open (the card at Half, on the screen); the wall and back */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cmini]");if(!t||!miniOn())return;e.stopPropagation();var k=t.dataset.cmini;
  if(k==="close"){if(miniTalks()&&firstAnswer("miniClose.answer")===true)return;if(miniWall())cwOff();mpopHide();cardCloseStop();return}
  if(k==="pp"){if(G.paused)resumeTour();else{G.explicitPause=true;pauseTour();G.explicitPause=false}miniPaint();return}
  if(k==="wall"){feedback("tap");cwShow();return}
  if(k==="down"){feedback("tap");cwOff();sheetTo("peek");renderPhone(false);return}
  if(k==="home"){feedback("tap");wpHome(ui.cw);miniPaint();return}
  feedback("open");if(miniWall()){cardWhere("screen");return}sheetTo("half");renderPhone(false)},true);

/* ----- the media pop-out (round V7f1): a step whose block has a picture or a video shows it above the Mini until the next step; a tap
   opens the card at Half at that block. Automatic: no per-block flag. Unity: MediaPopOutView (a UITK panel over the Mini: Native) ----- */
ui.mpop=null;
/* the first picture of a block or a story row (its media records: the before of a pair, a gallery's first, a video's still) */
function stepMediaOf(st){if(!st||!st.ref||st.ref==="hero")return null;var m=/^(b|r):(.+)$/.exec(st.ref);if(!m)return null;var it=byId(m[1]==="b"?D.poi.card:D.poi.story,m[2]);if(!it)return null;
  var js=JSON.stringify(it.c||it.slots||{}),hit=/"(media:[\w.-]+)"/.exec(js),kind=it.kind||"";
  if(!hit&&!/^(gallery|video|image|picture|carousel|before_after)$/.test(kind))return null;
  return{src:mediaSrc(hit?hit[1]:D.poi.hero.pic||"media:paco_hero"),title:stepTitle(st),ref:st.ref,step:st.id}}
function mpopHtml(m){return'<div class="mpop ts-mat-glass ts-mat-glass--raised ts-mat-glass--read" role="button" tabindex="0" data-mpop="1" aria-label="'+esc(TXT("mpop_eyebrow")+" · "+m.title+" · "+TXT("mpop_open"))+'">'+
  '<span class="mpop__pic" aria-hidden="true"><img alt="" src="'+esc(m.src)+'"></span><span class="mpop__w"><small>'+TXH("mpop_eyebrow")+'</small><b>'+esc(m.title)+'</b></span>'+
  compHtml("iconButton",{icon:"up",size:"s",aria:TXT("mpop_open"),attrs:' data-mpop="1"'})+'</div>'}
function mpopHide(){ui.mpop=null;var o=ph.querySelector(".mpop");if(o)o.remove()}
/* drawn with the Mini, just above it (its left edge) */
function mpopPaint(){var o=ph.querySelector(".mpop"),had=o&&o.dataset.step;if(o)o.remove();var cm=ph.querySelector(".cmini");if(!ui.mpop||!cm||!G.on)return;var w=document.createElement("div");w.innerHTML=mpopHtml(ui.mpop);var el=w.firstChild;el.dataset.step=ui.mpop.step;ph.appendChild(el);
  var gap=parseFloat(themeVar("--ts-space-2"))||8;el.style.bottom=Math.round(ph.offsetHeight-phRect(cm).t+gap)+"px";if(had!==ui.mpop.step)fxPlay(el,fxResolve("enter_panel"))}
/* until the next step: a step starting takes it away, its own picture (if any) comes back once it runs */
on("runStep.before",function(){if(ui.mpop)mpopHide()});
on("runStep.after",function(){var st=D.tour.guideSteps[G.i];ui.mpop=stepMediaOf(st);if(miniOn())mpopPaint()});
on("stopTour.after",mpopHide);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-mpop]");if(!t||!ui.mpop)return;e.stopPropagation();var ref=ui.mpop.ref;feedback("open");mpopHide();if(miniWall())cwOff();sheetTo("half");renderPhone(false);
  setTimeout(function(){var el=scr.querySelector('[data-ref="'+ref+'"]');if(el)scr.scrollTop=Math.max(0,el.offsetTop-24)},60)},true);

/* ----- the Editor: Detail Card › 4.1 › Mini player (s1mini): the Mini's content while the guide talks (D.guide.miniCtl: the dock's Mini
   in the card takes the same choice) ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;if(!d.querySelector('[data-fo="s1mini"]'))return h;
  addRows(d,"s1mini",row("Controls while the guide talks",pseg("D.guide.miniCtl",["pause","pausestop","line"],["The capsule and −10 s","The capsule, −10 s and Stop","Tap on the line"]),"Row 1 while the guide talks, in both states (minimised, on the wall): the capsule (Azu's face, the progress ring, the voice wave; a tap pauses or resumes) and −10 s (the default); the same with a Stop button; or no buttons (a tap on the name pauses or resumes). Row 2 is the live caption (the visitor's Captions). The guide's panel in the card shows the same at its Mini. The capsule's place: App › 1.3.4 › Mini position."));
  return d.innerHTML});
/* its demo (Detail Card › 4.1 › Mini player): the card opened, then minimised by its ⌄ as the visitor does */
function miniDemo(){if(LAB.wall!=="lisbon")setWall("lisbon");if(G.on)stopTour();if(ui.tap)tapClose();if(miniWall())cwOff();pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);
  var b=ph.querySelector('[data-act="cardmin"]');if(b)b.click()}
/* the guide talking with the card minimised: a tour started, then ⌄ */
function miniTourDemo(){miniDemo();sheetTo("half");renderPhone(false);startTour();var b=ph.querySelector('[data-act="cardmin"]');if(b)b.click()}
rowDemos(function(key){if(key==="D.card.cardCfg.keepAudio")return{wall:true,wait:0,act:miniDemo,ring:".cmini"};if(key==="D.guide.miniCtl")return{wall:true,wait:0,act:miniTourDemo,ring:".cmini"}});
/* the self-test's signature: the Mini as drawn */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.(card\.cardCfg\.keepAudio|guide\.miniCtl|app\.main\.miniPlayer)/))return h;return h+"#mini:"+D.card.cardCfg.keepAudio+"|"+D.guide.miniCtl+"|"+D.app.main.miniPlayer});
