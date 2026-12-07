/* The card on the wall, "the tablet" (round V1b; round V7f2, the V1f4 mockup, states b, c, g): the card's other presentation, the content
   of the wall panel (world/wall-panel.js) beside its place. It is the phone's card itself, drawn at its 390 px (card/sections.js
   cardScreen) and scaled as a whole: no header, no nav bar, no grab handle, no margin, no buttons (its frame's rules, world/card-wall.css),
   the hero's picture to the frame's edge; it scrolls as the card does. Its controls live on the screen, in the Mini's on-the-wall state
   (card/mini-player.js: X · the place (a tap reads it on the screen) · ⌄; Back to its place while the visitor moved or sized it).
   The skin is the style's: Premium a thin dense-glass edge with volume, a fitted shadow and light on its top edge; Playful the hand-drawn
   Balloon frame, tape and a -2 deg tilt. With the guide: it scrolls to the block the step tells; the sentence said is lit there only when
   the step reads the block's own words (tour.js stepText: no text of its own); the caption stays in the Mini's row 2.
   Reached from the card's Screen ‖ Wall toggle (card/chrome.js) and the Mini's Put it on the wall; Where a story opens (Guide › 7.2 ›
   In the world) may open On tap's Story here. State: ui.cw {place, point, side, dx, dy, zoom (the panel's: wpPlace), scroll}.
   Unity: CardOnWallView, the card's UIDocument at 390 px inside WallPanelView (Native); the lit sentence a rich-text mark (Native). */
D.guide.storyWhere="screen";
ui.cw=null;
function cwOn(){return!!ui.cw&&ui.view==="main"}
/* the wall's place of the card open now (world/world-tour.js wtPlaceOfCard), when the card may go there */
function cwCan(){return ui.view==="main"&&LAB.wall==="lisbon"&&!!wtPlaceOfCard()}
/* the tablet's page height in the card's design px (390 wide: the V1f4 mockup's page); the card scrolls inside it */
var CW_DESIGN_H=560;
function cwShow(){var p=wtPlaceOfCard();if(!p)return false;ui.cw={place:p.id,point:ui.m&&ui.m.poi||"painting",side:null,dx:0,dy:0,zoom:1,scroll:0};sheetTo("closed");feedback("open");renderPhone(false);emit("cw.shown",p.id);return true}
function cwOff(){if(!ui.cw)return;ui.cw=null;edgeGuideClear("cw");var o=ph.querySelector(".cwall");if(o)o.remove();wpLineClear("cw")}
/* the panel: the line to its place, the frame (the skin) and the card at its design size */
function cwHtml(){return'<div class="cwall" role="region" aria-label="'+esc(L(D.poi.hero.title))+'">'+
  '<div class="wpanel cw-tab ts-mat-frame" data-wp="card"><div class="cw-clip ts-mat-frame__clip"><div class="cw-card" style="width:'+WP_DESIGN_W+'px;height:'+CW_DESIGN_H+'px">'+cwCardHtml()+'</div></div></div></div>'}
function cwCardHtml(){CW_DRAWING=true;try{return cardScreen()}finally{CW_DRAWING=false}}
/* its place: the wall panel's (size, spot, turn, the visitor's move), the card scaled into it (its content adapter: a UI document, WP-69),
   the line from its place's centre to its own; under an open control it hides */
/* the skin's reach past the panel's box (px): Playful's tape on the top-left corner (card-wall.css .cw-tab::before, about a space-5 up and
   left); the solver and the band take the panel with it (round WC-L2: the tape never touches the search's row) */
function cwOutset(tab){return tab&&tab.closest(".ts-touch-tape")?parseFloat(themeVar("--ts-space-5"))||24:0}
function cwPlace(el){if(!el||!ui.cw)return;var tab=el.querySelector(".wpanel"),card=el.querySelector(".cw-card"),k=wpScale("cardwall",CW_DESIGN_H),o=cwOutset(tab),r=wpPlace(ui.cw,WP_DESIGN_W*k+o,CW_DESIGN_H*k+o,"cardwall");
  if(!r){tab.classList.add("wp--under");wpLineClear("cw");edgeGuideClear("cw");return}ui.cw.at=r;var b={x:r.b.x+o,y:r.b.y+o,w:r.b.w-o,h:r.b.h-o},z=b.w/WP_DESIGN_W;
  tab.style.left=b.x.toFixed(1)+"px";tab.style.top=b.y.toFixed(1)+"px";tab.style.width=b.w.toFixed(1)+"px";tab.style.height=b.h.toFixed(1)+"px";
  /* the card fills the frame's inside exactly (the skin's edge round it): its 390 px scaled to the clip, its page as tall as the clip */
  var clip=el.querySelector(".cw-clip");z=(clip.offsetWidth||b.w)/WP_DESIGN_W;card.style.height=((clip.offsetHeight||b.h)/z).toFixed(1)+"px";card.style.transform="scale("+z.toFixed(4)+")";ui.cw.z=z;
  /* the turn: the panel turns toward the phone up to its cap; the rest of the angle is seen (the Lab's stand-in: the browser's 3D) */
  tab.style.transform=Math.abs(r.seen)>0.2?"perspective("+camFocal().toFixed(0)+"px) rotateY("+(-r.seen).toFixed(2)+"deg)":"";
  var under=wpUnder(b,"cardwall");tab.classList.toggle("wp--under",under);
  wpLineLayer("cw").innerHTML=under?"":wpLineSvg(r.A,{x:b.x+b.w/2,y:b.y+b.h/2},CW_LINE,1,null,wpLineWidth(),wpLineHoles(placeById(ui.cw.place)));
  /* round WC-L2 (D5): the tablet guided at the edge as On tap is (world/edge-guide.js) */
  edgeGuideApply("cw",ui.cw.place,tab)}
/* the tablet's line: straight, its place's centre to its own (the one line's plan) */
var CW_LINE={line:"straight"};
function cwPaint(){var o=ph.querySelector(".cwall");if(o)o.remove();if(!cwOn()){wpLineClear("cw");return}var d=document.createElement("div");d.innerHTML=cwHtml();var el=d.firstChild,w=document.getElementById("world");
  ph.insertBefore(el,w?w.nextSibling:null);var card=el.querySelector(".cw-card");card.scrollTop=ui.cw.scroll||0;card.addEventListener("scroll",function(){if(ui.cw)ui.cw.scroll=card.scrollTop});
  wpGestures(el.querySelector(".wpanel"),ui.cw,function(){cwPlace(el);miniPaint()});cwPlace(el);cwTold()}
on("renderPhone.after",cwPaint);
on("camPaint.after",function(){if(cwOn())cwPlace(ph.querySelector(".cwall"))});
on("miniPaint.after",function(){if(cwOn())cwPlace(ph.querySelector(".cwall"))});
/* moved or sized by the visitor: the Mini's Back to its place shows (and goes when it is back) */
on("wp.moved",function(st,moved){if(st===ui.cw&&!!ph.querySelector('.cmini [data-cmini="home"]')!==wpMoved(st))miniPaint();if(st===ui.cw&&!moved)cwPlace(ph.querySelector(".cwall"))});
/* another screen, a marker's card, a tour: the panel goes */
on("screenChanged",function(d){if(ui.cw&&(ui.view!=="main"||ui.stop!=="closed"))cwOff()});
on("tap.opened",cwOff);
/* ----- with the guide: the told block scrolled into view; the sentence said lit only when the step reads the block's own words ----- */
function cwTold(){var el=ph.querySelector(".cwall .cw-card");if(!el||!G.on)return;var st=D.tour.guideSteps[G.i];if(!st)return;
  /* a story's row (r:) is told inside the card's Story block (its rows are on the story's page, not on the card) */
  var sb=D.poi.card.filter(function(x){return x.kind==="story"})[0],b=st.ref==="hero"?el.querySelector(".hero"):el.querySelector('[data-ref="'+st.ref+'"]')||(/^r:/.test(st.ref)&&sb?el.querySelector('[data-ref="b:'+sb.id+'"]'):null);ui.cw.told=st.ref;
  if(b&&ui.cw.toldRef!==st.ref){ui.cw.toldRef=st.ref;var y=0,e=b;while(e&&e!==el){y+=e.offsetTop;e=e.offsetParent}el.scrollTop=st.ref==="hero"?0:Math.max(0,y-24);ui.cw.scroll=el.scrollTop}
  var old=el.querySelector("mark.cw-lit");if(old)old.replaceWith(document.createTextNode(old.textContent));
  var reads=!st.text&&st.ref!=="hero",said=reads&&typeof miniCap==="function"?miniCap():"";ui.cw.lit="";if(!b||!said)return;
  /* a story's row told: its words under the Story block's opening on the tablet (the phone opens the story's page there; the Lab's stand-in) */
  if(/^r:/.test(st.ref)&&!el.querySelector('.cw-told[data-told="'+st.ref+'"]')){var o=el.querySelector(".cw-told");if(o)o.remove();var pr=document.createElement("p");pr.className="cw-told";pr.dataset.told=st.ref;pr.textContent=stepText(st);b.appendChild(pr)}
  /* the sentence said, in the block's own words: the first text of the block holding it */
  var key=said.slice(0,24),w=document.createTreeWalker(b,NodeFilter.SHOW_TEXT),n;while((n=w.nextNode())){var i=n.nodeValue.indexOf(key);if(i<0)continue;
    var j=Math.min(n.nodeValue.length,i+said.length),r=document.createRange();r.setStart(n,i);r.setEnd(n,j);var m=document.createElement("mark");m.className="cw-lit";r.surroundContents(m);ui.cw.lit=m.textContent;break}
  /* the lit sentence in view (a story's row stands under its block's opening) */
  var lm=el.querySelector("mark.cw-lit");if(lm&&ui.cw.litRef!==st.ref){ui.cw.litRef=st.ref;var ly=0,q=lm;while(q&&q!==el){ly+=q.offsetTop;q=q.offsetParent}el.scrollTop=Math.max(0,ly-el.clientHeight*0.3);ui.cw.scroll=el.scrollTop}}
on("runStep.before",function(){if(cwOn())setTimeout(cwTold,0)});
setInterval(function(){if(cwOn()&&G.on&&!G.paused)cwTold()},300);
/* Where a story opens: On the wall (On tap's Story; never a marker's own tap while the camera is off) */
on("card.where",function(id,why){if(D.guide.storyWhere!=="wall"||why!=="tap"||!cameraOn())return;pointOpen(id);goScreen("main",{stop:"closed"});return cwShow()||undefined});
/* ----- the Editor: Guide › 7.2 › In the world (world/world-tour.js's foldout): Where a story opens; how the card looks on the wall is the
   card's 4.9 On the wall (editor/card-tab.js), its place, size and turn the Wall panel's (Marker Config › 2.5) ----- */
on("gtWorld.rows",function(h){return h+row("Where a story opens",pseg("D.guide.storyWhere",["screen","wall"],["On the screen","On the wall"]),"On tap's Story: the card on the screen (the default; the tour plays on the wall) or the card on the wall, beside its place. Either way the card's header holds the Screen ‖ Wall toggle, both ways.")});
function cwDemo(){if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);cwShow()}
rowDemos(function(key){if(key==="D.guide.storyWhere"||/^D\.card\.onWall\./.test(key))return{wall:true,wait:0,act:cwDemo,ring:".cwall .wpanel"}});
/* the self-test's signature: the tablet as drawn (its place, size and turn, the blocks it shows) */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.(guide\.storyWhere|card\.onWall\.)/))return h;return h+"#cw:"+D.guide.storyWhere+":"+cwBlocksShown().join(",")});
/* ----- the card's 4.9 On the wall (presentation only): which blocks the tablet shows, by importance (a block's tags.imp, D.card.onWall.imp:
   "tells" = the visitor's Tells now, else up to 1-3) ----- */
D.card.onWall={imp:"tells"};
/* the tablet's own values as a wall panel, and its line's (round V9L2): Detail Card › 4.9 On the wall › In the world; empty = the container's */
D.card.onWall.world=worldCell("panel");D.card.onWall.world.line=worldCell("line");
/* its Editor node, Detail Card › 4.9 On the wall: what the tablet shows; its place, size and turn: its In the world part (editor/world-rows.js wcPart) */
edPart("cw:onwall",function(){return fo("cw:onwall",'On the wall <span class="sub">· the card as the tablet beside its place: what it shows</span>',null,function(){
  return rowRo("What it shows","the card itself at 390 px, scaled; no header, nav bar or buttons","The phone's card, drawn at its own width and scaled as a whole; the hero's picture to the frame's edge. Its controls are the Mini's (4.1).")+
    row("Show blocks up to",pseg("D.card.onWall.imp",["tells","3","6","10"],["The visitor's Tells","Importance 1-3","1-6","Every block"]),"Which blocks the tablet shows, by each block's importance (its tags): the visitor's Tells by default (their Depth now: Quick 1-3, Normal 1-6, Deep all); the card on the screen keeps them all.")+
    rowRo("The guide's sentence","lit on the tablet only when the step reads the block's own words","With the guide, the tablet scrolls to the block the step tells; the sentence said is lit there only when the step reads that block's text; the caption stays in the Mini's row 2.")},2)});
/* the importance the tablet shows up to (Tells: the visitor's Depth now, core/scope.js depthTh) */
function cwImpMax(){var v=D.card.onWall.imp;return v==="tells"?depthTh(scopeNow().length):+v||10}
/* the blocks of the card the tablet shows (their ids), in order */
function cwBlocksShown(){var mx=cwImpMax();return D.poi.card.filter(function(b){return scopeImp(b)<=mx}).map(function(b){return b.id})}
/* while the tablet's copy of the card is drawn, the blocks over its importance are left out (the phone's card keeps them all) */
var CW_DRAWING=false;
on("cardRuns.runs",function(runs){if(!CW_DRAWING)return runs;var mx=cwImpMax();return runs.map(function(r){return{sec:r.sec,blocks:r.blocks.filter(function(b){return scopeImp(b)<=mx})}}).filter(function(r){return r.blocks.length})});
/* Ask Azu's console: the card on the wall by the toggle as the visitor presses it (the V1f4 prints) */
AGSCENES.push({id:"v1b_cardwall",where:"wall",label:"V7f2 · the card on the wall: the card's Screen ‖ Wall toggle, then the tablet beside its place (the card itself, scaled)",
  q:T("nothing: opens the Ribeira Palace's card and presses Wall in its header","nada: abre o cartão do Paço da Ribeira e carrega em Parede no cabeçalho"),
  expect:T("The card goes; the card itself, small, beside the place, tied by a line, no buttons on it, the Mini at the foot; a tap on the Mini's name brings the card back.","O cartão sai; o próprio cartão, pequeno, ao lado do sítio, preso por uma linha, sem botões, o Mini em baixo; um toque no nome do Mini traz o cartão de volta."),
  setup:function(){if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();cwOff();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose(true);pointOpen("painting");goScreen("main",{stop:"half"});renderAll(false)},
  act:function(){var d={},b=ph.querySelector('.ts-topbar [data-cw="wall"]');if(!b)return Promise.resolve([false,"no Wall in the card's header",d]);b.click();
    return gsWait(500).then(function(){var s=ph.querySelector(".cwall .wpanel");d.panel=!!s;d.card=ui.stop;var r=s&&s.getBoundingClientRect(),P=ph.getBoundingClientRect();d.inside=!!r&&r.left>=P.left-1&&r.right<=P.right+1;
      d.mini=!!ph.querySelector(".cmini.cmini--wall");d.buttons=s?[].filter.call(s.querySelectorAll("button,.ts-ibtn"),function(x){return x.getClientRects().length}).length:-1;
      if(!d.panel||d.card!=="closed"||!d.inside||!d.mini||d.buttons!==0)return[false,"the tablet beside the place, no buttons on it, the Mini on the wall",d];var sc=ph.querySelector('.cmini [data-cmini="open"]');sc.click();return gsWait(500).then(function(){d.back=ui.stop;return[d.back==="half"&&!ph.querySelector(".cwall"),"the card on the wall and back",d]})})}});
/* the tablet at a distance (the prints at 1, 2 and 3 m: the Lab's camera has no depth, so the scene sets it) and the turn seen from 35 deg */
[1,2,3].forEach(function(m){AGSCENES.push({id:"v7f2_dist"+m,where:"wall",label:"V7f2 · the tablet seen from "+m+" m (60 cm, 20-60 % of the screen)",q:T("nothing: puts the card on the wall, the visitor "+m+" m away","nada: põe o cartão na parede, o visitante a "+m+" m"),
  expect:T("The tablet takes "+Math.round(Math.max(20,Math.min(60,worldSizeFrac(60,m)*100)))+" % of the screen's width.","O tablet ocupa "+Math.round(Math.max(20,Math.min(60,worldSizeFrac(60,m)*100)))+" % da largura do ecrã."),
  setup:function(){LAB.wpDist=m;cwDemo()},act:function(){return gsWait(400).then(function(){var s=ph.querySelector(".cwall .wpanel"),w=s?s.offsetWidth/ph.offsetWidth:0;return[Math.abs(w*100-Math.max(20,Math.min(60,worldSizeFrac(60,m)*100)))<1.5,"the tablet "+Math.round(w*100)+" % of the width",{w:w}]})},end:function(){LAB.wpDist=null}})});
on("cw.shown",function(){setTimeout(worldHideUnder,0)});
/* round WC-L1 (WP-49, plan G12 F6): the band's low share (WORLD_LOW_SHARE, Unity ScreenBandRule.LowShare) on a real screen: the Mini at the
   foot reaches below 60 % of the screen, so it bounds the band from below and the tablet stands above it; the search's row bounds it from
   above (a row, not a control) */
AGSCENES.push({id:"wcl_band60",where:"wall",label:"WC-L1 · the band at 60 %: the Mini at the foot bounds the free band from below; the card on the wall stands inside it",
  q:T("nothing: puts the card on the wall, the Mini at the foot","nada: põe o cartão na parede, o Mini em baixo"),
  expect:T("The tablet stands between the search and the Mini, never under the Mini.","O tablet fica entre a pesquisa e o Mini, nunca por baixo do Mini."),
  setup:function(){cwDemo()},
  act:function(){return gsWait(500).then(function(){var m=ph.querySelector(".cmini"),t=ph.querySelector(".cwall .wpanel"),H=ph.offsetHeight,d={};if(!m||!t)return[false,"no Mini or no tablet",d];
    var mr=phRect(m),tr=phRect(t),B=worldBand(),gap=parseFloat(themeVar("--ts-space-2"))||8;d.miniEnd=Math.round(mr.t+mr.h);d.share=WORLD_LOW_SHARE;d.foot=Math.round(B.y1);d.miniTop=Math.round(mr.t);d.tabEnd=Math.round(tr.t+tr.h);
    return[mr.t+mr.h>H*WORLD_LOW_SHARE&&Math.abs(B.y1-(mr.t-gap))<1&&tr.t+tr.h<=mr.t+0.5,"the Mini ends below "+Math.round(WORLD_LOW_SHARE*100)+" %: the band's foot "+d.foot+" px, 8 px over the Mini; the tablet ends at "+d.tabEnd,d]})}});
