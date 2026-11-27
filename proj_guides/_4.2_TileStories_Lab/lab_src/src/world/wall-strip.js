/* The wall strip, Settings' Wall mini-map (round P10.2, call 121 e, Q8 a: one element; study _4.5 C2, _4.5.1 §5; Unity: one UI Toolkit
   WallStripView, the wall texture's uvRect, over the main screen and the rest view; the beads and You from RouteState and the camera).
   - One element, two forms. Outside a route it is the mini-map of Main AR (the wall's picture, the camera's window, the places' dots; a
     tap turns there), placed by Marker Config › 2.6 (only when the wall is out of view by default). During a route (playing, or held and
     still dimmed) it is the strip: the whole wall as a thin band at the top, with the route's beads in the plan's order (filled done,
     hollow partial, skipped for later or kept for next time, ringed ahead, the next one lit) and You (where the visitor stands).
   - Folded by default to a thin bar (the beads and You as marks on a line) until tapped; open, the band of the wall's picture with the
     numbered beads, You, the plan's minutes left and the fold button. A tap on a bead names it with its distance ("Torreão · → 2 m")
     and offers Go there (a jump).
   - In the rest view (the phone lowered, the Mini's Rest, no camera) it opens by itself and is the rest view's mover: a tap on the band
     glides the photo there, a tap on a bead goes to that stop.
   - Settings › On the wall › Wall mini-map: Auto (the default: the strip during a route, the mini-map where 2.6 places it), Always (the
     mini-map always too), Off (neither). */
ui.wstOpen=false;ui.wstPick=null;
/* the route the strip shows: playing, or held and still dimmed after its offer (world/route-way.js rtWayState) */
function wstRoute(){var W=typeof rtWayState==="function"?rtWayState():null;return W&&W.R&&W.R.state?W:null}
/* the strip shows: the Lisbon wall, the visitor's Wall mini-map not Off, a route on the wall, no card or panel over it */
function wstOn(){return LAB.wall==="lisbon"&&prefOf("minimap")!=="off"&&!!wstRoute()&&ui.view==="main"&&ui.stop==="closed"&&LAB.screen!=="scene"&&!overlayOn("settings")&&!overlayOn("ask")}
function wstResting(){return!!(ui.wt&&ui.wt.rest)||!cameraOn()}
function wstIsOpen(){return ui.wstOpen||wstResting()}
/* a wall point's share along the band (0-100) */
function wstX(x){return Math.max(0,Math.min(100,x/D.wall.plane.w*100))}
/* the band's slice of the picture: the places' height band, centred (background-position y in %) */
function wstSliceY(R){var ys=R.stops.map(function(s){return placeById(s.place).pos.y}),m=(Math.min.apply(null,ys)+Math.max.apply(null,ys))/2;return Math.max(0,Math.min(100,m/D.wall.plane.h*100))}
/* each bead's state, in the plan's order (the stops played first): done, partial, later (skipped or for next time), next, ahead */
function wstBeads(R){var st=R.state,P=rtWayPath(R),nx=routeNext(st),later=(st.skipped||[]).concat(st.dropped||[]);
  var seq=P.seq.concat(later.filter(function(id){return P.seq.indexOf(id)<0}));
  // round P10.3: You, open has no order to number: the places seen are ticked; round P10.4 (call 129 c): the others show the place's small
  // icon (its category's symbol: church, palace, arch...), on a light disc
  var free=routeKind(rtRoute(R.id))==="free";
  return seq.map(function(id,i){var p=placeById(id),s=st.done.indexOf(id)>=0?"done":st.partial[id]?"partial":later.indexOf(id)>=0?"later":id===nx?"next":"ahead";return{id:id,n:i+1,lab:free?(s==="done"?"\u2713":""):fmtNum(i+1),icon:free&&s!=="done"?wallCat(p).symbol:"",x:wstX(p.pos.x),s:s,name:rtName(id)}})}
/* the strip's chapters (round P10.5, C5, call 118 e): the wall's sections (world/zones.js), each its share of the band, its number and
   name; the beads fall into them by where their places are. Unity: WallStripView's chapter marks from the WallSection assets */
function wstChapters(){return wallSections().map(function(s,k){return{id:s.id,n:k+1,l:wstX(s.x0),r:wstX(s.x1),name:L(s.z.name)}})}
function wstChapterAt(pct){var cs=wstChapters();for(var i=0;i<cs.length;i++)if(pct>=cs[i].l&&(pct<cs[i].r||i===cs.length-1))return cs[i];return null}
/* You: where the visitor stands along the wall (the camera's centre), or null */
function wstYou(){var v=visitorAlongWall();return v==null?null:Math.max(0,Math.min(100,v*100))}
/* the camera's window on the band (the screen's left and right edges back on the wall) */
function wstView(){var g=camGeom();if(!g.dw)return null;var a=camUnproject(0,g.H/2),b=camUnproject(g.W,g.H/2),l=(a.x-g.ox)/g.dw*100,r=(b.x-g.ox)/g.dw*100;return{l:Math.max(0,Math.min(100,l)),w:Math.max(1,Math.min(100,r)-Math.max(0,l))}}
function wstHtml(){var W=wstRoute();if(!W)return"";var R=W.R,bs=wstBeads(R),you=wstYou(),open=wstIsOpen(),rest=wstResting(),cls="wstrip"+(open?" is-open":"")+(rest?" is-rest":"")+(W.dim?" is-dim":"")+(mainOn()?" on-main":"");
  var chs=wstChapters(),edges=function(c){return chs.slice(1).map(function(ch){return'<i class="'+c+'" style="left:'+ch.l.toFixed(1)+'%"></i>'}).join("")};
  if(!open)return'<div class="'+cls+'"><button type="button" class="ws-bar" data-ws="open" aria-label="'+TXH("rt_strip_open")+'" aria-expanded="false"><span class="ws-line"></span>'+edges("ws-cut")+
    bs.map(function(b){return'<i class="ws-mk ws-mk--'+b.s+'" style="left:'+b.x.toFixed(1)+'%"></i>'}).join("")+(you!=null?'<i class="ws-mk ws-you" style="left:'+you.toFixed(1)+'%"></i>':"")+'</button></div>';
  var v=wstView(),pk=ui.wstPick&&bs.filter(function(b){return b.id===ui.wstPick})[0],min=rtMinNow(R),left=R.state.order.length?min:0;
  var ch=you!=null?wstChapterAt(you):null,cap=pk?esc(pk.name+(wallFar(pk.id)?" · "+wallFar(pk.id):""))+(!(R.phase==="stop"&&R.stops[R.i]&&pk.id===R.stops[R.i].place)?" "+compHtml("chip",{label:TXT("rt_strip_go"),on:true,attrs:' data-ws="go" data-wsid="'+esc(pk.id)+'"'}):""):(ch?'<b class="ws-chname">'+esc(fmtNum(ch.n)+". "+ch.name)+'</b>':"")+esc(fmt(TXT("rt_strip_left"),fmtNum(left)));
  return'<div class="'+cls+'" role="group" aria-label="'+TXH("rt_strip")+'"><div class="ws-band" data-ws="band" style="background-image:url('+curWall().img()+');background-position:50% '+wstSliceY(R).toFixed(1)+'%">'+
    edges("ws-sec")+chs.map(function(c){return'<span class="ws-chn'+(ch&&ch.id===c.id?" is-here":"")+'" style="left:'+c.l.toFixed(1)+'%" aria-hidden="true">'+esc(fmtNum(c.n))+'</span>'}).join("")+
    (v?'<span class="ws-view" style="left:'+v.l.toFixed(1)+'%;width:'+v.w.toFixed(1)+'%"></span>':"")+(you!=null?'<span class="ws-you" style="left:'+you.toFixed(1)+'%"><b>'+TXH("rt_strip_you")+'</b></span>':"")+
    bs.map(function(b){return'<button type="button" class="ws-bead ws-bead--'+b.s+(b.icon?" ws-bead--icon":"")+(pk&&pk.id===b.id?" is-picked":"")+'" style="left:'+b.x.toFixed(1)+'%" data-ws="bead" data-wsid="'+esc(b.id)+'" aria-label="'+esc(b.n+". "+b.name)+'">'+(b.icon?uiIcon(b.icon):esc(b.lab))+'</button>'}).join("")+'</div>'+
    '<div class="ws-foot"><span class="ws-cap">'+cap+'</span>'+(rest?"":compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("rt_strip_fold"),attrs:' data-ws="fold"'}))+'</div></div>'}
/* the layer: drawn over the wall while it shows, kept when nothing changed (no flicker while the camera moves) */
var WST={html:""};
function wstPaint(){var h=wstOn()?wstHtml():"",el=ph.querySelector(".wstrip");if(h===WST.html&&(!!el===!!h))return;WST.html=h;if(el)el.remove();if(!h)return;var d=document.createElement("div");d.innerHTML=h;ph.appendChild(d.firstChild);wstYouChapter()}
/* round P10.6 (the P10.5 review's mark): a section's number badge never touches the You label: the badge within a space-2 gap of it joins it
   ("3 You": the number inside the label, on its chapter's colour) and its own badge hides. Measured once drawn (the strip's width varies).
   Unity: the strip's label layout (a UI Toolkit row) */
function wstYouChapter(){var y=ph.querySelector(".wstrip .ws-you b");if(!y)return;var yr=y.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth,g=(parseFloat(themeVar("--ts-space-2"))||8)*q;
  ph.querySelectorAll(".wstrip .ws-chn").forEach(function(c){var r=c.getBoundingClientRect();if(r.right+g<yr.left||r.left-g>yr.right||r.bottom+g<yr.top||r.top-g>yr.bottom)return;
    c.classList.add("is-joined");if(!y.querySelector(".ws-chn-in"))y.insertAdjacentHTML("afterbegin",'<i class="ws-chn-in'+(c.classList.contains("is-here")?" is-here":"")+'" aria-hidden="true">'+esc(c.textContent)+'</i>')})}
on("renderPhone.after",wstPaint);on("camPaint.after",wstPaint);on("wt.rest",function(){WST.html="";wstPaint()});on("profileChanged",function(){WST.html="";wstPaint()});
["route.started","route.stop","route.link","route.held","route.ended","route.continued","route.skipped","route.dropped","route.busy","route.choose"].forEach(function(n){on(n,function(){if(n==="route.started"||n==="route.ended")ui.wstPick=null;setTimeout(wstPaint,0)})});
setInterval(function(){if(wstRoute())wstPaint()},1000);
/* a tap: open, fold, a bead (named with Go there; in the rest view it goes there), the band in the rest view (the photo glides there) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ws]");if(!t)return;e.stopPropagation();e.preventDefault();var k=t.dataset.ws,W=wstRoute();feedback("tap");
  if(k==="open"){ui.wstOpen=true}else if(k==="fold"){ui.wstOpen=false;ui.wstPick=null}
  else if(k==="bead"||k==="go"){var id=t.dataset.wsid;if(k==="bead"&&!wstResting()&&ui.wstPick!==id){ui.wstPick=id}else{ui.wstPick=null;wstGo(W,id)}}
  else if(k==="band"&&wstResting()){var r=t.getBoundingClientRect();wstGlideTo((e.clientX-r.left)/r.width)}
  WST.html="";wstPaint()},true);
/* go to a stop from the strip: a jump while the route plays, Continue with that stop while it is held */
function wstGo(W,id){if(!W)return;var R=W.R;if(W.dim){rtContinue(R.id,id===routeNext(R.state)?null:id);return}var k=rtIdx(R,id);if(k>=0&&!(k===R.i&&R.phase==="stop"))rtJump(k)}
/* the rest view's mover: the photo glides so the band's point is in the middle of the phone */
function wstGlideTo(f){var g=camGeom(),sx=g.dw-g.W;if(!(sx>0))return;var b=Math.max(0,Math.min(1,(f*g.dw-g.W/2)/sx)),a=ui.camX,t0=performance.now(),d=themeMs("--ts-duration-long")||1100;
  if(motionOf("travel")!=="play"){ui.camX=b;camTurn(0,0,0);return}(function s(now){var t=Math.min(1,(now-t0)/d),q=t<.5?2*t*t:1-Math.pow(-2*t+2,2)/2;ui.camX=a+(b-a)*q;camTurn(0,0,0);if(t<1)requestAnimationFrame(s)})(t0)}

/* the camera's window on the wall's picture (the screen's corners back on the wall), in % of the picture: {x0, y0, w, h} */
function wstCamBox(){var g=camGeom(),W=g.W,H=g.H,c=[[0,0],[W,0],[W,H],[0,H]].map(function(q){var f=camUnproject(q[0],q[1]);return[(f.x-g.ox)/g.dw*100,(f.y-g.oy)/g.dh*100]}),
    cl=function(v){return Math.max(-5,Math.min(105,v))},xs=c.map(function(q){return cl(q[0])}),ys=c.map(function(q){return cl(q[1])}),x0=Math.min.apply(null,xs),y0=Math.min.apply(null,ys);
  return{x0:x0,y0:y0,w:Math.max.apply(null,xs)-x0,h:Math.max.apply(null,ys)-y0}}
function wstBoxCss(b){return"left:"+b.x0.toFixed(1)+"%;top:"+b.y0.toFixed(1)+"%;width:"+b.w.toFixed(1)+"%;height:"+b.h.toFixed(1)+"%"}
/* ----- the mini-map form (Main AR's Where am I, merge P4.2; outside a route): the wall's picture, the camera's window, the places' dots;
   drawn by screen/main.js's chrome ----- */
function wstMapHtml(){var M=D.app.main,at=M.minimap.at,pm=prefOf("minimap");if(pm==="off"||wstOn())return"";if(pm==="always"&&at==="lost")at="bottom";if(at==="off"||at==="lost"&&!camAway())return"";
  var dots=M.minimap.dots?mainPlaces().map(function(p){var u=p.place?p.place.pos.x/D.wall.plane.w*100:null,v=p.place?p.place.pos.y/D.wall.plane.h*100:null;if(u==null){var w=(D.wall.wallPois||[]).filter(function(q){return q.id===p.id})[0];u=w.u*100;v=w.v*100}
    return'<i class="mn-dot'+(findCatOk(p.place)?"":" dim")+'" style="left:'+u.toFixed(1)+'%;top:'+v.toFixed(1)+'%"></i>'}).join(""):"";
  return'<button type="button" class="mn-map'+(at==="top"?" top":"")+'" data-main="map" aria-label="'+TXH("main_map")+'"><span class="mn-pic" style="background-image:url('+curWall().img()+');aspect-ratio:'+curWall().w+' / '+curWall().h+'">'+
    '<span class="mn-view" style="'+wstBoxCss(wstCamBox())+'"></span>'+dots+'</span></button>'}

/* ----- the search form (round P10.7c, call 143 k, call 145 B4; study _4.6.1 B5, §6.1; Unity PROPOSED: WallStripView, Mode Search): the
   whole wall at the search panel's foot (world/find.js's popup on Main AR; on the phone just above the keyboard), a band of the wall's
   picture at the panel's width, or a thumbnail for a wall nearer a square (world/loupe-plan.js stripGeom: the Lab's 93 x 64). It shows
   the places (the typed words' matches lit, the focused row's ringed, the filter's others dimmed, a ♥ on those in My list), the camera's
   window (You) and the loupe's frame; its chapters' numbers are the section filter's buttons. It never picks a place: a touch opens the
   loupe (world/wall-loupe.js). For the screen reader it is one adjustable element (a slider by section: Enter opens the loupe) ----- */
function wstFindHtml(G){var F=ui.find,lo=F.loupe,W=G.wall,st=G.strip,typed=!!F.q.trim(),hit={},n=0,act=F.items[F.act],on=act&&act.pick==="place"?act.id:"",lists=findFilterLists();
  if(typed&&F.res)F.res.rows.forEach(function(r){if(r.e.kind==="place"&&!hit[r.e.id]){hit[r.e.id]=1;n++}});
  var dots=G.places.map(function(q){var p=q.p,c="fdm-pt"+(hit[q.id]?" is-hit":typed?" dim":"")+(findCatOk(p)?"":" dim")+(on===q.id?" is-on":"");
      return'<i class="'+c+'" data-fdmpt="'+esc(q.id)+'" style="left:'+(q.x/W.w*100).toFixed(1)+'%;top:'+(q.y/W.h*100).toFixed(1)+'%">'+(favOn(q.id)?'<b class="fdm-fav">'+uiIcon("heart")+'</b>':"")+'</i>'}).join(""),
    chs=wstChapters(),sec=lpSectionNow(G),fr=lo?loupeCrop(lo.c,G.size,lo.ppm,W):null,
    frame=fr?'<span class="fdm-frame" style="'+wstBoxCss({x0:fr.x0/W.w*100,y0:fr.y0/W.h*100,w:fr.s/W.w*100,h:fr.s/W.h*100})+'"></span>':"",
    edges=chs.slice(1).map(function(c){return'<i class="fdm-sec" style="left:'+c.l.toFixed(1)+'%"></i>'}).join(""),
    nums=lists.sec?chs.map(function(c){var pr=ui.findFilter.sec===c.id;return'<button type="button" class="fdm-chn'+(pr?" is-on":"")+'" data-fdmsec="'+esc(c.id)+'" style="left:'+((c.l+c.r)/2).toFixed(1)+'%" aria-pressed="'+pr+'" aria-label="'+esc(fmt(TXT("find_sec_filter"),fmtNum(c.n)+". "+c.name))+'">'+esc(fmtNum(c.n))+'</button>'}).join(""):"",
    cap=typed?fmt(TXT("find_map_hits"),fmtNum(n)):TXT("find_map_slide"),
    vt=sec?fmtNum(sec.n)+". "+sec.name+": "+(sec.names.length?sec.names.join(", "):TXT("find_map_empty")):"";
  return'<div class="fdmap" data-fdmap>'+compHtml("panel",{kind:"glass",bare:true,hook:"fdm-bar",html:'<span class="fdm-cap"'+(typed?"":' data-fdsay="find_loupe_hint"')+'>'+esc(cap)+'</span>'+
      '<div class="fdm-map" data-fdm="map" role="slider" tabindex="-1" aria-label="'+esc(fmt(TXT("find_map_aria"),fmtNum(n)))+'" aria-valuemin="1" aria-valuemax="'+chs.length+'" aria-valuenow="'+(sec?sec.n:1)+'" aria-valuetext="'+esc(vt)+'" '+
        'style="width:'+st.w.toFixed(0)+'px;height:'+st.h.toFixed(0)+'px;background-image:url('+curWall().img()+')">'+edges+'<span class="fdm-view" style="'+wstBoxCss(wstCamBox())+'"></span>'+dots+frame+nums+'</div>'+
      '<span class="fdm-ico" aria-hidden="true">'+uiIcon("search")+'</span>'})+lpLoupeHtml(G)+'</div>'}
