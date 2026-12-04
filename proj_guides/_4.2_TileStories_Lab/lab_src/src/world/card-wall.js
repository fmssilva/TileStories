/* The card on the wall (round V1b, the developer's notes of 2026-12-04): the card's other presentation, in the world beside its place,
   reached from the card's Screen ‖ Wall toggle (card/chrome.js) when no tour plays (a tour goes to the wall as the tour itself:
   world/world-tour.js wtFromCard). One structure in both styles (30 §3.2, style is a skin): a panel beside the place on its free side,
   facing the screen, at the card's reading sizes, tied to the place by a thin string; Premium a clean light-glass panel, Playful the same
   panel as a pinned note (its pin, a slight turn). Its parts: in the card header's order X (close: the card and the guide stop) and the
   toggle (Screen opens the card at Half); then the eyebrow, the title and the card's part now (the hero's line, then the story's
   paragraphs, one at a time: › next). The guide talking goes on.
   Its form (Guide › 7.2 › In the world › The card on the wall, until the developer picks): Panel, or Fan: the card's parts fanned at
   depths, the front one readable and facing the camera, the others smaller behind it; a tap on one brings it forward.
   Where a story opens (the same node): On the screen (the default: On tap's Story opens the card) or On the wall (this panel).
   State: ui.cw {place (the wall's place), front (the part in front)}. Unity: CardOnWallView (a UI Toolkit panel in a world-space
   UIDocument at the place, billboarded: Native), the fan's depth by scale, translate and a tint per layer (Native; no z-index: the DOM
   order), the string a LineRenderer (Native), Playful's pin and turn (rotate: Native). */
D.guide.storyWhere="screen";D.guide.cwForm="panel";
ui.cw=null;
function cwOn(){return!!ui.cw&&ui.view==="main"}
/* the wall's place of the card open now (world/world-tour.js wtPlaceOfCard), when the card may go there */
function cwCan(){return ui.view==="main"&&LAB.wall==="lisbon"&&!!wtPlaceOfCard()}
var cwClean=function(s){return String(s||"").replace(/\[\[|\]\]/g,"")};
/* the card's parts, in reading order: the hero (eyebrow, title, line), then each story paragraph under its heading */
function cwParts(){var h=D.poi.hero,out=[{eye:L(h.eyebrow||T("","")),title:L(h.title),text:L(h.line||T("",""))}],head=L(h.title);
  (D.poi.story||[]).forEach(function(r){if(r.kind==="heading"&&r.c){head=cwClean(L(r.c.text));return}var t="";
    if(r.kind==="paragraph"&&r.c)t=L(r.c.text);else if(r.pattern&&r.slots){var s=r.slots.filter(function(x){return x.text}).pop();t=s?L(s.text):""}
    if(t&&out.length<5)out.push({eye:L(h.title),title:head,text:cwClean(t)})});
  return out}
function cwShow(){var p=wtPlaceOfCard();if(!p)return false;ui.cw={place:p.id,front:0,point:ui.m&&ui.m.poi||"painting"};sheetTo("closed");feedback("open");renderPhone(false);emit("cw.shown",p.id);return true}
function cwOff(){if(!ui.cw)return;ui.cw=null;var o=ph.querySelector(".cwall");if(o)o.remove()}
/* one part's panel (the front one with its header and next) */
function cwPartHtml(q,i,front,n){return'<div class="cw-b ts-mat-glass ts-mat-glass--raised ts-mat-glass--read'+(front?" cw-b--front":"")+'" data-cwb="'+i+'"'+(front?"":' role="button" tabindex="0" aria-label="'+esc(q.title)+'"')+'>'+
  (front?'<div class="cw-h">'+compHtml("iconButton",{icon:"close",size:"s",over:true,aria:TXT("card_close"),attrs:' data-cwx="1"'})+cardWhereHtml("wall",false)+'</div>':"")+
  '<small class="cw-eye">'+esc(q.eye)+'</small><b class="cw-t">'+esc(q.title)+'</b>'+(q.text?'<p class="cw-p">'+esc(q.text)+'</p>':"")+
  (front&&n>1?'<div class="cw-f"><span class="cw-n">'+(i+1)+' / '+n+'</span>'+compHtml("iconButton",{icon:"next",size:"s",over:true,aria:TXT("cw_next"),attrs:' data-cwn="1"'})+'</div>':"")+'</div>'}
function cwHtml(){var parts=cwParts(),f=Math.min(ui.cw.front,parts.length-1),fan=D.guide.cwForm==="fan",h="";
  /* the fan: the parts behind first (the DOM order is the depth), the front one last */
  if(fan){for(var k=Math.min(2,parts.length-1);k>=1;k--){var j=(f+k)%parts.length;h+='<div class="cw-depth cw-depth--'+k+'">'+cwPartHtml(parts[j],j,false,parts.length)+'</div>'}}
  return'<div class="cwall cwall--'+(fan?"fan":"panel")+'" role="dialog" aria-label="'+esc(parts[0].title)+'"><svg class="cw-str" aria-hidden="true"><line/></svg><div class="cw-stack">'+h+cwPartHtml(parts[f],f,true,parts.length)+'</div></div>'}
/* its place beside the place: the free side (away from the screen's nearer edge), its middle at the place's height inside the safe band */
function cwPlace(el){var p=byId(D.wall.pois,ui.cw.place);if(!p||!el)return;var s=worldToScreen(p.pos.x,p.pos.y),W=ph.offsetWidth,H=ph.offsetHeight,st=el.querySelector(".cw-stack"),
    w=st.offsetWidth,h=st.offsetHeight,gap=parseFloat(themeVar("--ts-space-6"))||32,right=s.x<W/2,x=right?s.x+gap:s.x-gap-w,top=parseFloat(themeVar("--ts-touch-target"))||44;
  /* no room on either side (a phone held up): above the place, else under it */
  var y=s.y-h/2,vert=(right?W-s.x-gap:s.x-gap)<w+8;if(vert){x=s.x-w/2;y=s.y-gap-h>=top*2?s.y-gap-h:s.y+gap}
  x=Math.max(8,Math.min(W-w-8,x));y=Math.max(top*2,Math.min(H-h-top*2.5,y));st.style.left=Math.round(x)+"px";st.style.top=Math.round(y)+"px";
  /* the string: from the place to the panel's nearest edge */
  var ex=vert?Math.max(x+top,Math.min(x+w-top,s.x)):right?x:x+w,ey=vert?(y>s.y?y:y+h):y+Math.min(h/2,top);
  var ln=el.querySelector(".cw-str line");if(ln){ln.setAttribute("x1",s.x.toFixed(1));ln.setAttribute("y1",s.y.toFixed(1));ln.setAttribute("x2",ex.toFixed(1));ln.setAttribute("y2",ey.toFixed(1))}}
function cwPaint(){var o=ph.querySelector(".cwall");if(o)o.remove();if(!cwOn())return;var d=document.createElement("div");d.innerHTML=cwHtml();var el=d.firstChild,w=document.getElementById("world");
  ph.insertBefore(el,w?w.nextSibling:null);cwPlace(el)}
on("renderPhone.after",cwPaint);
on("camPaint.after",function(){if(cwOn())cwPlace(ph.querySelector(".cwall"))});
/* another screen, a marker's card, a tour: the panel goes */
on("screenChanged",function(d){if(ui.cw&&(ui.view!=="main"||ui.stop!=="closed"))cwOff()});
on("tap.opened",cwOff);
/* the wall's chrome stays away while the card is on the wall (it is the card, open) */
on("main.covered",function(){if(cwOn())return true});
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".cwall"))return;
  if(t.closest("[data-cwx]")){e.stopPropagation();cwOff();if(G.on&&firstAnswer("stopTap.answer")===undefined)stopTour();feedback("tap");renderPhone(false);return}
  if(t.closest("[data-cwn]")){e.stopPropagation();ui.cw.front=(ui.cw.front+1)%cwParts().length;feedback("tap");cwPaint();return}
  var b=t.closest(".cw-b:not(.cw-b--front)");if(b){e.stopPropagation();ui.cw.front=+b.dataset.cwb;feedback("tap");cwPaint();return}},true);
/* Where a story opens: On the wall (On tap's Story; never a marker's own tap while the camera is off) */
on("card.where",function(id,why){if(D.guide.storyWhere!=="wall"||why!=="tap"||!cameraOn())return;pointOpen(id);goScreen("main",{stop:"closed"});return cwShow()||undefined});
/* ----- the Editor: Guide › 7.2 › In the world (world/world-tour.js's foldout), its two rows ----- */
on("gtWorld.rows",function(h){return h+row("Where a story opens",pseg("D.guide.storyWhere",["screen","wall"],["On the screen","On the wall"]),"On tap's Story: the card on the screen (the default; the tour plays on the wall) or the card on the wall, beside its place. Either way the card's header holds the Screen ‖ Wall toggle, both ways.")+
  row("The card on the wall",pseg("D.guide.cwForm",["panel","fan"],["Panel","Fan"]),"Panel: one panel beside the place, its parts one at a time (› next); Premium a clean light glass, Playful the same panel as a pinned note. Fan: the card's parts fanned at depths, the front one readable and facing the camera, the others smaller behind it; a tap brings one forward. Unity: CardOnWallView in a world-space UIDocument (Native).")});
function cwDemo(){if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);cwShow()}
rowDemos(function(key){if(key==="D.guide.cwForm"||key==="D.guide.storyWhere")return{wall:true,wait:0,act:cwDemo,ring:".cwall .cw-stack"}});
/* the self-test's signature: the panel as drawn for its form */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.guide\.(cwForm|storyWhere)/))return h;var k=ui.cw;ui.cw={place:"",front:0};var x="#cw:"+D.guide.storyWhere+":"+cwHtml();ui.cw=k;return h+x});
/* Ask Azu's console: the card on the wall in its two forms (the V1b prints), by the toggle as the visitor presses it */
AGSCENES.push({id:"v1b_cardwall",where:"wall",label:"V1b · the card on the wall: the card's Screen ‖ Wall toggle, then the panel beside its place (Panel, then Fan)",
  q:T("nothing: opens the Ribeira Palace's card and presses Wall in its header","nada: abre o cartão do Paço da Ribeira e carrega em Parede no cabeçalho"),
  expect:T("The card goes; a panel beside the place, tied by a string, its title and its first part readable; Fan: the parts fanned behind it; Screen brings the card back.","O cartão sai; um painel ao lado do sítio, preso por um fio, com o título e a primeira parte legíveis; Leque: as partes em leque atrás; Ecrã traz o cartão de volta."),
  setup:function(){if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();cwOff();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose(true);pointOpen("painting");goScreen("main",{stop:"half"});renderAll(false)},
  act:function(){var d={},b=ph.querySelector('.ts-topbar [data-cw="wall"]');if(!b)return Promise.resolve([false,"no Wall in the card's header",d]);b.click();
    return gsWait(500).then(function(){var s=ph.querySelector(".cwall .cw-stack");d.panel=!!s;d.card=ui.stop;var r=s&&s.getBoundingClientRect(),P=ph.getBoundingClientRect();d.inside=!!r&&r.left>=P.left-1&&r.right<=P.right+1;
      if(!d.panel||d.card!=="closed"||!d.inside)return[false,"the panel beside the place",d];var sc=ph.querySelector('.cwall [data-cw="screen"]');sc.click();return gsWait(500).then(function(){d.back=ui.stop;return[d.back==="half"&&!ph.querySelector(".cwall"),"the card on the wall and back",d]})})}});
