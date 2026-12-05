/* The steps staged on the wall (round P9.0, call 106 d; study _4.3 §4 b): the three kinds built in this round, each from its kind's
   declaration (src/blocks/registry.js `stage`), every other kind playing in the balloon's Caption (world/world-tour.js).
   - Quick facts pinned on the wall: each fact a small chip by the part of the place it names (the place's named parts, world/places.js
     `world.parts`: each part carries one fact by its place in the list), a leader line from the chip to a dot on the part; a fact no part
     carries stays in the balloon. Unity: a world-space chip per fact with a LineRenderer leader, under the wall's root.
   - Before / After on the wall: Compare's own source The tiles on the wall (media/compare.js), the wipe laid over the place on the real
     wall, the place's tiles cut from the wall's picture at the same box as Then, the After picture over them, its handle dragged on the
     wall (a Request's drag is done there). Unity: a quad on the wall's plane, Shader Graph's wipe (CompareWipeRule).
   - 3D standing: the place's model standing on the wall (media/model.js, "The lost building rises") replays its rise for the step.
   - The flip card's tile (round P9.1, the Inline block's flip card, study §4 b fun_fact): a tile of the wall (the place's part whose
     role is Tile) glows; "tap the tile" (the step's Request, its words the wall's: stepText.answer, stepAsk.answer); a tap turns it out
     of the wall on its hinge, the fact on its back (the card's own words, read as the Request's After). Its hinge: the side with room
     for the back. Reduce Motion: no turn, the back fades in beside the tile. No Tile marked: the balloon's Panel (the kind's `fall`).
     Unity: a hinged quad, its front the wall-projection material (the tile's own pixels), its back a world-space panel.
   Every stage has a still (the rest view draws it as it is). */
var WS={st:null,stage:null,place:null};
/* the step's stage drawn on the wall (once a step); a step in the balloon draws nothing here */
function wsShow(st,s,p){wsClear();WS.st=st;WS.stage=s;WS.place=p;if(!s||!p)return;var l=wtLayer().querySelector(".wt-stage");
  if(s.kind==="quick_facts"&&s.stage==="wall")l.innerHTML=wsFactsHtml(st,p);
  else if(s.kind==="before_after"&&s.stage==="wall")l.innerHTML=wsCompareHtml(st,p);
  else if(s.kind==="model_3d"&&s.stage==="out")modelWallReplay();
  else if(s.kind==="inline"&&(s.stage==="out"||s.stage==="wall")&&wsFlipOf(st))l.innerHTML=wsFlipHtml(st,p);
  l.dataset.kind=s.kind;l.dataset.stage=s.stage}
function wsClear(){WS.st=null;WS.stage=null;var l=ph.querySelector(".wtour .wt-stage");if(l){l.innerHTML="";delete l.dataset.kind;delete l.dataset.stage}}
/* ----- Quick facts ----- */
/* the step's facts as [label, value] (the block's words) */
function wsFacts(st){var b=st&&/^b:/.test(st.ref)?byId(D.poi.card||[],st.ref.slice(2)):null;if(!b)return[];return(kindWords(b,"quick_facts").facts||[]).map(function(f){return[L(f[0]),L(f[1])]})}
/* the parts that carry a fact, each with its fact */
function wsPinned(st,p){var f=wsFacts(st);return(p.world.parts||[]).filter(function(q){return f[q.fact]}).map(function(q){return{part:q,fact:f[q.fact]}})}
/* not an icon (the fact leader lines, data-driven): drawn here, Unity Painter2D */
function wsFactsHtml(st,p){return'<svg class="wt-leads" aria-hidden="true"></svg>'+wsPinned(st,p).map(function(x){return'<div class="wt-fact" data-part="'+esc(x.part.key)+'">'+
  compHtml("panel",{kind:"solid",bare:true,hook:"wt-factp",html:'<small class="wt-fl">'+esc(x.fact[0])+'</small><b class="wt-fv">'+esc(x.fact[1])+'</b>'})+'</div>'}).join("")}
/* the facts no part carries: in the balloon (a Caption's extra rows) */
function wsBalloonExtra(){if(!WS.stage||WS.stage.kind!=="quick_facts"||!WS.place)return"";var f=wsFacts(WS.st),pinned=WS.stage.stage==="wall"?wsPinned(WS.st,WS.place).map(function(x){return x.part.fact}):[];
  return f.filter(function(x,i){return pinned.indexOf(i)<0}).map(function(x){return'<span class="wt-frow"><small>'+esc(x[0])+'</small> <b>'+esc(x[1])+'</b></span>'}).join("")}
/* ----- Before / After ----- */
/* the wall's box the wipe lies on (units): the place's shapes, else the model standing there, else a box round its point */
function wsCompareBox(p){var b=placeBox(p);if(b.x1-b.x0>8&&b.y1-b.y0>8)return b;var m=modelWallBoxes().filter(function(x){return x.id==="m3d:"+p.id})[0],h=m?m.box.w:24*D.wall.plane.pxcm,w=h*4/3;
  return{x0:p.pos.x-w/2,y0:p.pos.y-h,x1:p.pos.x+w/2,y1:p.pos.y+h*0.12}}
function wsCompareHtml(st,p){var r=byId(D.poi.story||[],String(st.ref).slice(2)),sl=(r&&r.slots||[]).filter(function(x){return x&&x.before})[0]||{},cfg=compareCfg({source:"tiles",before:sl.before,after:sl.after},p.card);cfg.box=wsCompareBox(p);
  return'<div class="wt-cmp">'+compareHtml(cfg,{start:50,labels:"on",full:"off"},"wall")+'</div>'}
/* ----- the flip card's tile ----- */
/* the step's flip card: its words {label, front, back}, else null (an Inline block without a flip card) */
function wsFlipOf(st){var b=st&&/^b:/.test(st.ref||"")?byId(D.poi.card||[],st.ref.slice(2)):null;if(!b||b.kind!=="inline")return null;var w=kindWords(b,"inline");
  return w&&w.back?{front:L(w.text),back:L(w.back)}:null}
/* the place's Tile part (its role), else null */
function wsTileOf(p){return(p&&p.world.parts||[]).filter(function(q){return q.role==="tile"})[0]||null}
function wsFlipHtml(st,p){var f=wsFlipOf(st),rm=motionOf("transition")!=="play";
  return'<div class="wt-flip'+(rm?" rm":"")+'" data-flip role="button" tabindex="0" aria-pressed="false" aria-label="'+esc(TXT("fun_fact_hint"))+'"><div class="in2"><div class="fc wt-tilef"></div>'+
    '<div class="bc">'+compHtml("panel",{kind:"solid",bare:true,hook:"wt-flipp",html:'<b class="wt-fl">'+esc(TXT("fun_fact_label"))+'</b><small class="wt-flipq">'+esc(f.front)+'</small><p class="wt-flipa">'+esc(f.back)+'</p>'})+'</div></div>'+
    '<span class="wt-flipcue">'+uiIcon("turn")+'<span>'+esc(TXT("fun_fact_hint"))+'</span></span></div>'}
/* each frame: the tile at its part on the wall, its true size (14 cm, never under the touch target nor over 112 pt), its front the
   wall's own pixels; the hinge on the side with room for the back */
function wsFlipPlace(p,fl){var q=wsTileOf(p);if(!q)return;var A=worldToScreen(q.at.x,q.at.y),g=camGeom(),k=g.dw/D.wall.plane.w,tt=parseFloat(themeVar("--ts-touch-target"))||48,
    sz=Math.max(tt,Math.min(112,wsGrid().g*k)),cw=parseFloat(themeVar("--ts-balloon-caption"))||260,W=ph.offsetWidth,x=A.x-sz/2,y=A.y-sz/2,hinge=x-cw>=12?"left":"right";
  fl.style.left=x.toFixed(1)+"px";fl.style.top=y.toFixed(1)+"px";fl.style.width=sz.toFixed(1)+"px";fl.style.height=sz.toFixed(1)+"px";fl.dataset.hinge=hinge;
  // the back beside the hinge, kept inside the screen (where neither side has room it opens over the tile, the front gone to its hinge)
  var bc=fl.querySelector(".bc");if(bc){if(hinge==="left"){bc.style.left="";bc.style.right="100%"}else{bc.style.right="";bc.style.left=Math.min(sz,W-12-cw-x).toFixed(1)+"px"}}
  var f=fl.querySelector(".wt-tilef"),src=WALLS.lisbon.img(),a=worldToScreen(0,0),z=worldToScreen(D.wall.plane.w,D.wall.plane.h);
  f.style.backgroundImage='url("'+src+'")';f.style.backgroundSize=(z.x-a.x).toFixed(1)+"px "+(z.y-a.y).toFixed(1)+"px";f.style.backgroundPosition=(a.x-x).toFixed(1)+"px "+(a.y-y).toFixed(1)+"px"}
/* the step's line on the wall: tap the tile, not the card (only while the step is staged as the tile) */
function wsFlipStaged(st){if(!st||typeof wtWall!=="function"||!wtWall()||!G.on||ui.wt.where!=="wall")return false;var p=wtPlace();if(!p)return false;var s=wtStageOf(st,p);return s.kind==="inline"&&(s.stage==="out"||s.stage==="wall")&&!!wsFlipOf(st)}
on("stepText.answer",function(st){if(st&&st.kind==="request"&&wsFlipStaged(st))return TXT("ws_flip_ask")});
on("stepAsk.answer",function(st,id){if((id==="remind"||id==="closer")&&wsFlipStaged(st))return TXT("ws_flip_"+id)});
on("voice.lines",function(R){["ask","remind","closer"].forEach(function(k){R.add("world/world-stage","The tour on the wall · the flip card's tile · "+k,R.tx("ws_flip_"+k))})});

/* ----- each frame: the stage follows the camera ----- */
function wsPlace(p,l){var sg=l.querySelector(".wt-stage");if(!sg||!WS.stage)return;var W=ph.offsetWidth,H=ph.offsetHeight;
  var leads=sg.querySelector(".wt-leads");if(leads){leads.setAttribute("viewBox","0 0 "+W+" "+H);var d="";
    [].forEach.call(sg.querySelectorAll(".wt-fact"),function(el,i){var q=(p.world.parts||[]).filter(function(x){return x.key===el.dataset.part})[0];if(!q)return;var A=worldToScreen(q.at.x,q.at.y),w=el.offsetWidth,h=el.offsetHeight,
      up=A.y-h-36>worldBand().y0,x=Math.max(12,Math.min(W-12-w,A.x+(i%2?12:-w-12))),y=up?A.y-h-28:A.y+28;el.style.left=x.toFixed(1)+"px";el.style.top=y.toFixed(1)+"px";
      var E={x:Math.max(x,Math.min(x+w,A.x)),y:up?y+h:y};d+='<path d="M'+A.x.toFixed(1)+' '+A.y.toFixed(1)+' L'+E.x.toFixed(1)+' '+E.y.toFixed(1)+'"/><circle cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="3"/>'});
    leads.innerHTML=d}
  var fl=sg.querySelector(".wt-flip");if(fl)wsFlipPlace(p,fl);
  var c=sg.querySelector(".wt-cmp");if(c){var b=wsCompareBox(p),a=worldToScreen(b.x0,b.y0),z=worldToScreen(b.x1,b.y1);c.style.left=Math.min(a.x,z.x).toFixed(1)+"px";c.style.top=Math.min(a.y,z.y).toFixed(1)+"px";
    c.style.width=Math.abs(z.x-a.x).toFixed(1)+"px";c.style.height=Math.abs(z.y-a.y).toFixed(1)+"px"}}
/* the told part (Azu points at it): the wipe, the first fact, the model */
function wsTold(){var sg=ph.querySelector(".wtour .wt-stage");if(!sg||!WS.stage)return null;return sg.querySelector(".wt-cmp,.wt-fact,.wt-flip")||(WS.stage.kind==="model_3d"&&WS.place?ph.querySelector('[data-m3dwall="'+WS.place.id+'"]'):null)}
/* the step's element on the wall (a Request on the wipe is done there) */
function wsElOf(st){if(!WS.st||WS.st!==st)return null;var sg=ph.querySelector(".wtour .wt-stage");return sg?sg.querySelector(".wt-cmp [data-compare]")||sg.querySelector(".wt-flip")||sg.querySelector(".wt-fact")&&sg:null}
