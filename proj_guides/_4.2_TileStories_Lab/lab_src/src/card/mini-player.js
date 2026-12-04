/* The Mini player: the card minimised (round V1b; the one Mini element, EDITOR_INDEX 1.2.4: "one element for the card's audio and the
   guide's Mini"). ⌄ in the card's header, or a swipe down from Half, minimises the card (the sheet's Peek stop, now the Mini): the wall
   comes back with its top row and the action bar, and the card stays as a small "now playing" sheet docked above the bar while the guide
   talks on and the card's audio plays on (Detail Card › 4.1 › Mini player › Keeps playing). Its parts, in the card header's order: X
   (close: the card and the guide stop; the stop's toast offers Continue), the place's picture and name with what plays now (the guide's
   step, else the place's line), Play / Pause while the guide talks (round V1e: in a tour or not: miniTalks), the Screen ‖ Wall toggle (card/chrome.js, icons), ⌃ (the card at
   Half where it was; a tap on the words too); the guide's progress along its foot. While it shows, the guide's dock gives it the slot
   (one Mini). A landscape phone: the same pill at the leading foot (the rail is the trailing edge); a tablet: centred over the bar.
   Glass: the light glass over the camera (30 §3.5). Unity: MiniPlayerView (Card), placed by the AppShell above the NavBarView; the
   sheet's Peek stop is its state (SheetStop.Mini). */
function miniOn(){return ui.view==="main"&&ui.stop==="peek"}
// the guide talks now (a tour, or a line said or held outside one): the Mini shows Pause (Play while held)
function miniTalks(){return G.on||voiceTalking()}
/* what plays now: the guide's step, else the place's line */
function miniLineText(){if(G.on){var st=D.tour.guideSteps[G.i];return nameIn(TXT("mini_step"),"{0}",String(G.i+1)).replace("{1}",String(D.tour.guideSteps.length))+(st?" · "+stepTitle(st):"")}return L(D.poi.hero.line||D.poi.hero.eyebrow||T("",""))}
function miniHtml(){var h=D.poi.hero,pic=mediaSrc(h.pic||"media:paco_hero");
  return'<div class="gd-mrow gd-main">'+compHtml("iconButton",{icon:"close",size:"s",aria:TXT("card_close"),attrs:' data-cmini="close"'})+
    '<span class="cmini__pic" aria-hidden="true"><img alt="" src="'+esc(pic)+'"></span>'+
    '<span class="gd-line cmini__line" data-cmini="open" role="button" tabindex="0"><b class="gd-mt">'+esc(L(h.title))+'</b><small class="cmini__time">'+esc(miniLineText())+'</small></span>'+
    (miniTalks()?dkPP("cmini__pp","s"):"")+cardWhereHtml("screen",true)+compHtml("iconButton",{icon:"up",size:"s",aria:TXT("mini_player_open"),attrs:' data-cmini="open"'})+'</div>'+
    (miniCapOn()?'<p class="cmini__cap" aria-live="polite">'+esc(miniCap())+'</p>':"")+(G.on?compHtml("progress",{form:"bar",v:gbProgress(),hook:"gd-mprog cmini__prog"}):"")}
/* the live caption (the developer, V1b review: status in view, deaf visitors follow the guide): the sentence said now, while the guide talks
   and the visitor's captions are on (Settings › The guide › Captions) */
function miniCapOn(){return G.on&&guideSetting("captions")!==false}
function miniCap(){var w=G.words||[],k=G.hl&&G.hl.k>=0?G.hl.k:0;if(!w.length)return"";var a=typeof sentenceStart==="function"?sentenceStart(k):Math.max(0,k-6),e=a;
  while(e<w.length-1&&!/[.!?\u2026](["\u201d\u00bb)]*)$/.test(w[e].w))e++;return w.slice(a,e+1).map(function(x){return x.w}).join(" ")}
setInterval(function(){if(!miniOn()||!miniCapOn())return;var c=ph.querySelector(".cmini__cap"),t=miniCap();if(c&&c.textContent!==t)c.textContent=t},300);
function miniPaint(){var o=ph.querySelector(".cmini");if(o)o.remove();ph.classList.toggle("card-min",miniOn());if(miniOn()){var d=document.createElement("div");
  d.className="cmini cmini--card ts-mat-glass ts-mat-glass--raised";d.setAttribute("role","region");d.setAttribute("aria-label",L(D.poi.hero.title));d.innerHTML=miniHtml();ph.appendChild(d)}
  /* round V1d: Azu's home stands above it (world/guide-button.js), and comes back once it is gone */
  emit("miniPaint.after")}
on("renderPhone.after",miniPaint);on("configChanged",miniPaint);on("profileChanged",miniPaint);
/* round V1e: a line starts, ends or pauses outside a tour: Pause shows or goes */
["say.after","sayDevice.ended","voiceNow","guide.paused"].forEach(function(ev){on(ev,function(){if(miniOn())setTimeout(miniPaint,0)})});
/* the guide's step and progress move on while it talks */
on("runStep.before",function(){if(miniOn())setTimeout(miniPaint,0)});
/* a tap: close (the card and the guide stop: card/chrome-pinned.js cardCloseStop); open (the card at Half, where it was) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cmini]");if(!t||!miniOn())return;e.stopPropagation();var k=t.dataset.cmini;
  if(k==="close"){cardCloseStop();return}feedback("open");sheetTo("half");renderPhone(false)},true);
/* its demo (Detail Card › 4.1 › Mini player): the card opened, then minimised by its ⌄ as the visitor does */
function miniDemo(){if(LAB.wall!=="lisbon")setWall("lisbon");if(G.on)stopTour();if(ui.tap)tapClose();pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);
  var b=ph.querySelector('[data-act="cardmin"]');if(b)b.click()}
rowDemos(function(key){if(key==="D.card.cardCfg.keepAudio")return{wall:true,wait:0,act:miniDemo,ring:".cmini"}});
/* the self-test's signature: the Mini as drawn */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.card\.cardCfg\.keepAudio/))return h;return h+"#mini:"+D.card.cardCfg.keepAudio});
