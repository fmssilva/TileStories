/* The search map's loupe (round P10.7c, call 143 k, call 145 B4; study _4.6.1 B5, §6.1): while the visitor searches on Main AR, the strip
   at the search panel's foot (world/wall-strip.js wstFindHtml, in world/find.js's popup) and, over it, a square loupe that shows a part of
   the wall enlarged, its places tappable. The numbers are world/loupe-plan.js's.
   - Touch and drag along the strip: the loupe appears 28 pt above the strip, centred on the finger, following it (the strip is coarse: 1
     pt of finger moves the loupe by 6.3 cm of the real wall); its frame is drawn on the strip; a small tail points at the finger.
   - Release: the loupe stays, its places tappable. Drag the strip again to move it fast; drag inside it to move it finely (1 pt = 1.2 cm);
     − / + (3x, 5.3x, 8x the strip) and a pinch zoom it; places closer than 44 pt are one cluster ("2": a tap zooms in on them).
   - The names: in the square's margins above and below the wall's band with a short leader (the long wall), else beside each place
     (a wall that fills the square, the Lab's). Expert: metre ticks along its lower edge. Fun: a round magnifying glass with a thick rim,
     big stamps, one zoom. Reduce Motion: it fades in (0.2 s), no scale-up, no momentum. Text L: a 200 pt loupe, − / + whole touch targets.
   - Azu's hint, the first time the map shows in a visit (its caption's line, world/find.js findSayOnce); once the loupe has opened he
     no longer explains it.
   - The keyboard stays up: every touch keeps the field's focus. A tap on a place picks it: the field closes (the keyboard goes down) and
     its summary card opens (world/on-tap.js, docked while the place is off the screen). ✕, a new letter, the field cleared or a tap
     outside the loupe and the strip closes the loupe.
   - The screen reader: the strip is one adjustable element (a slider by section): Up / Right and Down / Left move the loupe one section
     and say what is in it; Enter opens it at the focused row's place (else where the visitor stands); its places are buttons; Escape
     closes it.
   State: ui.find.loupe {c: its centre on the wall (m), ppm} (null: closed; world/find.js's findReset closes it). Unity (PROPOSED):
   WallLoupeView (a UI Toolkit VisualElement drawing the wall texture's uvRect, its place markers pooled), StripScrubManipulator (a
   PointerManipulator on the strip: down, move, up) and LoupePanManipulator (inside the loupe: one finger pans, two pinch), WallGeometry
   (world/loupe-plan.js) shared by the strip's frame and the loupe's crop; the screen reader through Unity's accessibility hierarchy. */
var LP={drag:null,ptrs:{},pinch:null,moved:false};
/* the map shows: Main AR's field open, Marker Config › 2.6 › Search box › The map On, the authored wall */
function lpOn(){var F=ui.find;return F.host==="main"&&F.open&&D.app.main.search.map!==false&&LAB.wall==="lisbon"}
/* the wall in metres (its scale's length, the picture's proportions) and the places a visitor may see on it, in metres */
function lpWall(){var w=rtWall(),pl=D.wall.plane;return{w:w.lengthM,h:w.lengthM*pl.h/pl.w}}
function lpPlaces(W){var pl=D.wall.plane;return D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){return{id:p.id,p:p,x:p.pos.x/pl.w*W.w,y:p.pos.y/pl.h*W.h}})}
/* the geometry now: the wall, its places, the strip, the scale (the default, the steps) and the loupe's size (200 pt at text L) */
function lpGeom(){var W=lpWall(),P=lpPlaces(W),sc=loupeScale(W,P),big=["l","xl"].indexOf(profileNow().text)>=0;
  return{wall:W,places:P,strip:stripGeom(W),map:sc.map,need:sc.need,ppm0:sc.ppm,steps:loupeSteps(sc.ppm,sc.map),size:big?LOUPE_RULES.sizeL:LOUPE_RULES.size,big:big}}
/* the section at the loupe's centre (else where the visitor stands, else the first): its number, name and the places in it */
function lpSectionNow(G){var lo=ui.find.loupe,v=visitorAlongWall(),x=lo?lo.c.x/G.wall.w:v!=null?v:0,cs=wstChapters(),c=wstChapterAt(x*100)||cs[0];if(!c)return null;
  var s=wallSections().filter(function(z){return z.id===c.id})[0];return{id:c.id,n:c.n,name:c.name,x0:s.x0,x1:s.x1,names:G.places.filter(function(q){return q.p.pos.x>=s.x0&&q.p.pos.x<s.x1}).map(function(q){return L(q.p.name)})}}
/* the loupe opened (or moved) to a point of the wall (m), at the default scale when it was closed */
function lpOpenAt(G,c){var F=ui.find,o=F.loupe;F.loupe={c:lpClamp(G,c),ppm:o?o.ppm:G.ppm0};ui.findSaid.find_loupe_hint=true}
function lpClamp(G,c){return{x:Math.max(0,Math.min(G.wall.w,c.x)),y:Math.max(0,Math.min(G.wall.h,c.y))}}
/* the loupe's drawing: the wall's crop, its places (or clusters) as buttons with their names, the tail, the controls, Expert's metres */
function lpLoupeHtml(G){var lo=ui.find.loupe;if(!lo)return"";var sz=G.size,ppm=lo.ppm,W=G.wall,cr=loupeCrop(lo.c,sz,ppm,W),v=loupeView(sz,ppm,W,G.map),fun=audienceNow()==="fun",F=ui.find,
    typed=!!F.q.trim(),hit={};if(typed&&F.res)F.res.rows.forEach(function(r){if(r.e.kind==="place")hit[r.e.id]=1});
  var pts=G.places.map(function(q){return{id:q.id,q:q,x:(q.x-cr.x0)*ppm,y:(q.y-cr.y0)*ppm}}).filter(function(o){return o.x>=0&&o.x<=sz&&o.y>=0&&o.y<=sz}),
    cls=loupeClusters(pts,LOUPE_RULES.pair),marg=v.margin>=LOUPE_RULES.label,top=(sz-v.band)/2,sec=lpSectionNow(G),
    pic='background-image:url('+curWall().img()+');background-size:'+(W.w*ppm).toFixed(1)+'px '+(W.h*ppm).toFixed(1)+'px;background-position:'+(-cr.x0*ppm).toFixed(1)+'px '+(-cr.y0*ppm).toFixed(1)+'px',
    h=cls.map(function(c,k){if(c.ids.length>1)return'<button type="button" class="fdl-cl" data-fdlcl="'+k+'" style="left:'+c.x.toFixed(0)+'px;top:'+c.y.toFixed(0)+'px" aria-label="'+esc(fmt(TXT("find_loupe_cluster"),fmtNum(c.ids.length)))+'">'+esc(fmtNum(c.ids.length))+'</button>';
      var o=pts.filter(function(x){return x.id===c.ids[0]})[0],p=o.q.p,nm=L(p.name),up=o.y>sz/2,edge=LOUPE_RULES.pair*1.4,named=!typed||hit[p.id],
        cl="fdl-pt"+(hit[p.id]?" is-hit":typed?" dim":"")+(findCatOk(p)?"":" dim")+(marg?" fdl-pt--m"+(up?"b":"t"):up?" fdl-pt--up":"")+(o.x<edge?" fdl-pt--l":o.x>sz-edge?" fdl-pt--r":"");
      return'<button type="button" class="'+cl+'" data-fdlpick="'+esc(p.id)+'" style="left:'+o.x.toFixed(0)+'px;top:'+o.y.toFixed(0)+'px'+(marg?';--fdl-lead:'+(up?sz-o.y-v.margin/2:o.y-v.margin/2).toFixed(0)+'px':'')+'" aria-label="'+esc(nm+(p.soon?" · "+TXT("tap_soon"):""))+'">'+
        '<span class="fdl-disc">'+uiIcon(wallCat(p).symbol)+(favOn(p.id)?'<b class="fdl-fav">'+uiIcon("heart")+'</b>':"")+'</span>'+(marg&&named?'<i class="fdl-lead" aria-hidden="true"></i>':"")+(named?'<b class="fdl-name">'+esc(nm)+'</b>':"")+'</button>'}).join("");
  /* Expert's metres along the lower edge (whole metres in the crop) */
  var ticks="";if(audienceNow()==="expert"){for(var m=Math.ceil(cr.x0);m<=cr.x0+cr.s;m++)ticks+='<i class="fdl-tick" style="left:'+((m-cr.x0)*ppm).toFixed(0)+'px">'+esc(fmt(TXT("find_loupe_m"),fmtNum(m)))+'</i>'}
  var z=G.steps,ctl=fun?"":compHtml("iconButton",{icon:"minus",size:G.big?"":"s",aria:TXT("find_loupe_out"),attrs:' data-fdl="zout"'+(ppm<=z[0]+0.5?" disabled":""),hook:"fdl-zout"})+
      compHtml("iconButton",{icon:"add",size:G.big?"":"s",aria:TXT("find_loupe_in"),attrs:' data-fdl="zin"'+(ppm>=z[2]-0.5?" disabled":""),hook:"fdl-zin"});
  return'<div class="fdl'+(fun?" fdl--fun":"")+(G.big?" fdl--big":"")+(marg?" fdl--marg":"")+'" role="group" aria-label="'+esc(fmt(TXT("find_loupe_aria"),sec?sec.name:""))+'" style="left:0;bottom:calc(100% + '+LOUPE_RULES.gap+'px);width:'+sz+'px;height:'+sz+'px;--fdl-band:'+v.band.toFixed(0)+'px;--fdl-top:'+top.toFixed(0)+'px">'+
    '<div class="fdl-in"><div class="fdl-pic" data-fdl="pan" style="'+pic+'"></div>'+h+ticks+'</div><i class="fdl-tail" aria-hidden="true"></i>'+(fun?'<i class="fdl-handle" aria-hidden="true"></i>':"")+
    compHtml("iconButton",{icon:"close",size:"s",aria:TXT("find_loupe_close"),attrs:' data-fdl="close"',hook:"fdl-x"})+ctl+'</div>'}
/* the loupe placed over the strip: its centre above the finger's point on the strip (the loupe's centre on the wall), kept 16 pt inside
   the phone; the tail pointing at that point (measured on the phone: the strip's place depends on the panel's rows) */
function lpPlace(){var map=ph.querySelector(".fdm-map"),lp=ph.querySelector(".fdl"),box=ph.querySelector(".fdmap"),lo=ui.find.loupe;if(!map||!lp||!box||!lo)return;
  var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,mr=map.getBoundingClientRect(),br=box.getBoundingClientRect(),G=lpGeom(),
    fx=(mr.left-pr.left)/q+lo.c.x/G.wall.w*mr.width/q,c=loupeCentre(fx,G.size,ph.offsetWidth);
  lp.style.left=(c.x-G.size/2-(br.left-pr.left)/q).toFixed(0)+"px";lp.style.setProperty("--fdl-tail",c.tail.toFixed(0)+"px");lpNamesIn(lp,q)}
/* each place's name kept inside the square (a name wider than the room beside its place slides inwards; measured once drawn) */
function lpNamesIn(lp,q){var inr=lp.querySelector(".fdl-in");if(!inr)return;var r0=inr.getBoundingClientRect(),m=(parseFloat(themeVar("--ts-space-1"))||4)*q;
  lp.querySelectorAll(".fdl-name").forEach(function(n){n.style.marginLeft="";var r=n.getBoundingClientRect(),d=r.left<r0.left+m?r0.left+m-r.left:r.right>r0.right-m?r0.right-m-r.right:0;if(d)n.style.marginLeft=(d/q).toFixed(0)+"px"})}
/* the strip's frame, the loupe's crop and its places drawn again in place (a drag: nothing else of the panel moves) */
function lpUpdate(){var box=ph.querySelector(".fdmap");if(!box)return;var G=lpGeom(),d=document.createElement("div");d.innerHTML=wstFindHtml(G);var nu=d.firstChild;
  var keep=box.querySelector(".fdm-map"),nmap=nu.querySelector(".fdm-map");if(keep&&nmap){keep.innerHTML=nmap.innerHTML;["aria-valuenow","aria-valuetext","aria-label"].forEach(function(a){keep.setAttribute(a,nmap.getAttribute(a))})}
  var cap=box.querySelector(".fdm-cap"),ncap=nu.querySelector(".fdm-cap");if(cap&&ncap)cap.textContent=ncap.textContent;
  var old=box.querySelector(".fdl"),nl=nu.querySelector(".fdl");if(old&&nl){old.className=nl.className;old.setAttribute("style",nl.getAttribute("style"));old.innerHTML=nl.innerHTML}else if(old)old.remove();else if(nl)box.appendChild(nl);lpPlace()}
/* the point of the wall (m) under a pointer on the strip's map */
function lpAt(e,map,G){var r=map.getBoundingClientRect();return{x:(e.clientX-r.left)/r.width*G.wall.w,y:(e.clientY-r.top)/r.height*G.wall.h}}
/* the loupe closed, the panel kept */
function lpClose(){if(!ui.find.loupe)return;ui.find.loupe=null;lpUpdate()}
/* a zoom step (− / +) or a pinch's scale, kept within the steps; Fun has one zoom */
function lpZoom(G,ppm){var lo=ui.find.loupe;if(!lo)return;lo.ppm=Math.max(G.steps[0],Math.min(G.steps[2],ppm));lpUpdate()}
function lpStep(G,d){var lo=ui.find.loupe;if(!lo)return;var z=G.steps,i=0;for(var k=0;k<z.length;k++)if(Math.abs(z[k]-lo.ppm)<Math.abs(z[i]-lo.ppm))i=k;lpZoom(G,z[Math.max(0,Math.min(z.length-1,i+d))])}
/* a place picked in the loupe: Recent remembers it, the field closes (the keyboard goes down for the card), its summary card opens */
function lpPick(id){findRemember({id:id});var f=ph.querySelector(".fd-q");findReset();if(f)f.blur();feedback("tap");tapOpen(id,{find:true});renderPhone(false)}
/* the screen reader's step: the loupe one section on (or back), opened when it was closed */
function lpSectionStep(d){var G=lpGeom(),s=lpSectionNow(G),cs=wallSections(),i=s?cs.map(function(z){return z.id}).indexOf(s.id):0,n=ui.find.loupe?Math.max(0,Math.min(cs.length-1,i+d)):i,z=cs[n],pl=D.wall.plane;if(!z)return;
  lpOpenAt(G,{x:(z.x0+z.x1)/2/pl.w*G.wall.w,y:G.wall.h/2});lpUpdate()}
/* Enter on the strip: the loupe at the focused row's place, else where the visitor stands */
function lpOpenHere(){var G=lpGeom(),F=ui.find,it=F.items[F.act],q=it&&it.pick==="place"?G.places.filter(function(x){return x.id===it.id})[0]:null,v=visitorAlongWall();
  lpOpenAt(G,q?{x:q.x,y:q.y}:{x:(v==null?0.5:v)*G.wall.w,y:G.wall.h/2});lpUpdate()}

/* ----- the gestures: on the strip (the scrub), inside the loupe (the fine drag, the pinch); the field keeps its focus ----- */
ph.addEventListener("pointerdown",function(e){var t=e.target;if(!t.closest||!lpOn())return;var map=t.closest(".fdm-map"),lp=t.closest(".fdl");
  /* a first finger starts a new gesture (a pointer whose up was lost never turns the next touch into a pinch) */
  if(e.isPrimary){LP.ptrs={};LP.pinch=null;LP.drag=null;LP.moved=false}
  if(map&&!t.closest("[data-fdmsec]")){e.preventDefault();var G=lpGeom();LP.drag={kind:"strip",id:e.pointerId};try{map.setPointerCapture(e.pointerId)}catch(x){}lpOpenAt(G,lpAt(e,map,G));lpUpdate();return}
  /* inside the loupe: the picture, or a place (a press that moves past the touch slop pans; one that does not is its tap) */
  if(lp&&(!t.closest("button")||t.closest("[data-fdlpick],[data-fdlcl]"))&&ui.find.loupe){e.preventDefault();LP.moved=false;LP.ptrs[e.pointerId]={x:e.clientX,y:e.clientY};var ids=Object.keys(LP.ptrs),lo=ui.find.loupe;if(!t.closest("button"))try{lp.setPointerCapture(e.pointerId)}catch(x){}
    if(ids.length>=2){var a=LP.ptrs[ids[0]],b=LP.ptrs[ids[1]];LP.pinch={d:Math.hypot(a.x-b.x,a.y-b.y)||1,ppm:lo.ppm};LP.drag=null}else LP.drag={kind:"fine",id:e.pointerId,x:e.clientX,y:e.clientY,c:{x:lo.c.x,y:lo.c.y}}}},true);
ph.addEventListener("pointermove",function(e){if(!LP.drag&&!LP.pinch)return;var lo=ui.find.loupe,q=ph.getBoundingClientRect().width/ph.offsetWidth,G;if(!lo){LP.drag=null;LP.pinch=null;return}
  if(LP.ptrs[e.pointerId])LP.ptrs[e.pointerId]={x:e.clientX,y:e.clientY};
  if(LP.pinch){var ids=Object.keys(LP.ptrs),a=LP.ptrs[ids[0]],b=LP.ptrs[ids[1]];if(a&&b){G=lpGeom();if(audienceNow()!=="fun")lpZoom(G,LP.pinch.ppm*Math.hypot(a.x-b.x,a.y-b.y)/LP.pinch.d)}e.preventDefault();return}
  if(LP.drag.id!==e.pointerId)return;e.preventDefault();G=lpGeom();
  if(LP.drag.kind==="strip"){var map=ph.querySelector(".fdm-map");if(map)lo.c=lpClamp(G,lpAt(e,map,G))}
  else{var dx=(e.clientX-LP.drag.x)/q,dy=(e.clientY-LP.drag.y)/q;if(!LP.moved&&Math.hypot(dx,dy)<LOUPE_RULES.slop)return;if(!LP.moved){var lpx=ph.querySelector(".fdl");try{if(lpx)lpx.setPointerCapture(e.pointerId)}catch(x){}}LP.moved=true;lo.c=lpClamp(G,{x:LP.drag.c.x-dx/lo.ppm,y:LP.drag.c.y-dy/lo.ppm})}
  lpUpdate()},true);
["pointerup","pointercancel"].forEach(function(n){ph.addEventListener(n,function(e){delete LP.ptrs[e.pointerId];if(Object.keys(LP.ptrs).length<2)LP.pinch=null;if(LP.drag&&LP.drag.id===e.pointerId)LP.drag=null},true)});
/* the loupe's buttons, the strip's chapters (the section filter), and a tap outside both closes the loupe */
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!lpOn())return;var G;
  /* the click that ends a pan inside the loupe picks nothing */
  if(LP.moved&&t.closest(".fdl")){LP.moved=false;e.stopPropagation();return}
  var pk=t.closest("[data-fdlpick]");if(pk){e.stopPropagation();lpPick(pk.dataset.fdlpick);return}
  var cl=t.closest("[data-fdlcl]");if(cl){e.stopPropagation();G=lpGeom();var lo=ui.find.loupe,sz=G.size,cr=loupeCrop(lo.c,sz,lo.ppm,G.wall),r=cl.getBoundingClientRect(),lr=cl.closest(".fdl").getBoundingClientRect(),k=sz/lr.width;
    lo.c=lpClamp(G,{x:cr.x0+((r.left+r.width/2)-lr.left)*k/lo.ppm,y:cr.y0+((r.top+r.height/2)-lr.top)*k/lo.ppm});lpStep(G,1);return}
  var b=t.closest("[data-fdl]");if(b&&b.dataset.fdl!=="pan"){e.stopPropagation();G=lpGeom();var k2=b.dataset.fdl;if(k2==="close")lpClose();else if(k2==="zin")lpStep(G,1);else if(k2==="zout")lpStep(G,-1);return}
  var s=t.closest("[data-fdmsec]");if(s){e.stopPropagation();feedback("tap");findSecToggle(s.dataset.fdmsec);return}
  if(ui.find.loupe&&!t.closest(".fdl")&&!t.closest(".fdm-map"))lpClose()},true);
/* the screen reader's adjustable strip (the keys a phone's swipes and double-tap send) */
ph.addEventListener("keydown",function(e){var t=e.target;if(!t.classList||!lpOn())return;var onMap=t.classList.contains("fdm-map"),inL=t.closest&&t.closest(".fdl");if(!onMap&&!inL)return;var k=e.key;
  if(onMap&&(k==="ArrowRight"||k==="ArrowUp")){e.preventDefault();lpSectionStep(1)}else if(onMap&&(k==="ArrowLeft"||k==="ArrowDown")){e.preventDefault();lpSectionStep(-1)}
  else if(onMap&&(k==="Enter"||k===" ")){e.preventDefault();lpOpenHere()}else if(k==="Escape"&&ui.find.loupe){e.preventDefault();e.stopPropagation();lpClose();var m=ph.querySelector(".fdm-map");if(m)m.focus()}},true);
/* the popup drawn again (world/find.js): the loupe placed over its strip */
on("find.painted",function(){if(lpOn())lpPlace()});
