/* U-WC2-STUDY3 (page only, never src): the world container's whole flow, over U-WC2-STUDY's scene host (../wc2/inject.js) and
   STUDY2's pieces (../wc2b/inject2.js). Every piece is a kit part by name on the theme's tokens (panel, iconButton, message, edge chevron,
   TsShowFrame corners, the Lab's own scan frame and minimap). New here, tagged «opção nova» on the page: the edge tag at any angle
   (EdgeIndicatorView › Angle), the bar's soft chevron (TsCommandRows › Folded), the wall minimap over the item page (MinimapView reused),
   the frozen piece (on the glass while the wall is lost). No look literal: every colour is a var(--ts-*). */
(function(){var X=window.WC2;if(!X||X.v3)return;X.v3=1;
var css=document.createElement("style");css.textContent=[
/* the scan frame (ScanFrameView = TsShowFrame look scan): four light corners, a light shade */
'.wc3-scan i{position:absolute;width:34px;height:34px;border:3.5px solid var(--ts-on-scrim);filter:drop-shadow(0 0 3px color-mix(in srgb,var(--ts-ink) 45%,transparent))}',
'.wc3-scan .tl{left:0;top:0;border-right:0;border-bottom:0;border-top-left-radius:8px}.wc3-scan .tr{right:0;top:0;border-left:0;border-bottom:0;border-top-right-radius:8px}',
'.wc3-scan .bl{left:0;bottom:0;border-right:0;border-top:0;border-bottom-left-radius:8px}.wc3-scan .br{right:0;bottom:0;border-left:0;border-top:0;border-bottom-right-radius:8px}',
'.wc3-shade{position:absolute;inset:0;background:color-mix(in srgb,var(--ts-ink) 14%,transparent)}',
/* the edge tag at any angle: icon disc + the kit chevron turned to the true bearing, the chevron outside towards the spot */
'.wc3-tag{position:absolute;width:0;height:0;z-index:3}',
'.wc3-tag .wc2b-ico{position:absolute;translate:-50% -50%}',
'.wc3-tag .ts-edge__chev{position:absolute;translate:-50% -50%;width:var(--ts-edge-chevron);height:var(--ts-edge-chevron)}',
/* the bar folded: a soft chevron tab at the piece's base (TsCommandRows › Folded) */
'.wc3-glow{position:absolute;pointer-events:none;z-index:2}.wc3-glow--l,.wc3-glow--r{width:44px;height:300px}.wc3-glow--t,.wc3-glow--b{height:44px;width:300px}',
'.wc3-glow--l{left:0;background:radial-gradient(ellipse at 0% 50%,color-mix(in srgb,var(--ts-wall-mark) 90%,transparent) 0%,color-mix(in srgb,var(--ts-wall-mark) 35%,transparent) 45%,transparent 72%)}.wc3-glow--r{right:0;background:radial-gradient(ellipse at 100% 50%,color-mix(in srgb,var(--ts-wall-mark) 90%,transparent) 0%,color-mix(in srgb,var(--ts-wall-mark) 35%,transparent) 45%,transparent 72%)}',
'.wc3-glow--t{top:0;background:radial-gradient(ellipse at 50% 0%,color-mix(in srgb,var(--ts-wall-mark) 90%,transparent) 0%,color-mix(in srgb,var(--ts-wall-mark) 35%,transparent) 45%,transparent 72%)}.wc3-glow--b{bottom:0;background:radial-gradient(ellipse at 50% 100%,color-mix(in srgb,var(--ts-wall-mark) 90%,transparent) 0%,color-mix(in srgb,var(--ts-wall-mark) 35%,transparent) 45%,transparent 72%)}',
'.wc3-fold{position:absolute;translate:-50% 0;opacity:.92}.wc3-fold .ts-panel{border-radius:0 0 14px 14px}',
'.wc3-fold__in{display:flex;align-items:center;justify-content:center;width:54px;height:26px;color:var(--ts-ink)}.wc3-fold__in svg{width:20px;height:20px;rotate:90deg}',
/* the wall minimap over the item page (MinimapView's glass): the wall, its places, the camera's view */
'.wc3-mini{position:absolute;right:10px;width:118px}.wc3-mini .ts-panel{border-radius:var(--ts-radius-l)}',
'.wc3-mini svg{display:block;width:100%;height:auto}',
'.wc3-mini .wall{fill:color-mix(in srgb,var(--ts-accent) 22%,transparent);stroke:var(--ts-accent);stroke-width:1.5}',
'.wc3-mini .dot{fill:var(--ts-ink-3)}.wc3-mini .dot--on{fill:var(--ts-wall-mark);stroke:var(--ts-text-halo);stroke-width:1}',
'.wc3-mini .view{fill:none;stroke:var(--ts-ink);stroke-width:1.6;stroke-dasharray:3 3}',
'.wc3-mini .cone{fill:color-mix(in srgb,var(--ts-ink) 12%,transparent)}',
'.wc3-mini small{display:block;text-align:center;font:600 11px/1.2 var(--ts-font-body);color:var(--ts-ink-2);padding:0 0 5px}',
/* the celebration: the seal pill + a few gold sparks (CelebrateEffect Premium) */
'.wc3-spark{position:absolute;color:var(--ts-wall-mark);filter:drop-shadow(0 0 4px var(--ts-wall-mark))}.wc3-spark svg{width:100%;height:100%;fill:currentColor;stroke:currentColor}',
/* the frozen piece: on the glass, no corners, a deeper shadow */
'.wc3-frozen{box-shadow:var(--ts-elevation-3)!important}',
/* a piece the wall fades with it */
'.wc3-gone{opacity:.0}.wc3-ghost{opacity:.28}',
/* the finger mark for a two-finger gesture */
'.wc3-arc{position:absolute;inset:0;width:100%;height:100%;overflow:visible}.wc3-arc path{fill:none;stroke:var(--ts-on-scrim);stroke-width:2.5;stroke-dasharray:4 4}'
].join("\n");document.head.appendChild(css);

/* pan the camera by (dx, dy) screen px from the scene's start: the wall moves the other way (turning the phone) */
X.pan=function(dx,dy){var g=camGeom();ui.camX=0.82+(dx||0)/Math.max(1,g.dw-g.W);ui.camY=0.5+(dy||0)/Math.max(1,g.dh-g.H);camPaint();if(typeof camLayer==="function")camLayer();renderPhone(false)};
X.scan=function(r,o){o=o||{};return(o.shade?'<div class="wc3-shade"></div>':'')+X.abs(r,"wc3-scan",'<i class="tl"></i><i class="tr"></i><i class="bl"></i><i class="br"></i>',o.a!=null?'opacity:'+o.a:'')};
/* the tag: at = the icon's middle; deg = the bearing to the spot (0 right, 90 down); the chevron sits `off` px further along it */
X.tagAt=function(at,deg,icon,o){o=o||{};var r=deg*Math.PI/180,off=o.off||30,cx=Math.cos(r)*off,cy=Math.sin(r)*off;
  return'<span class="wc3-tag" style="left:'+at[0]+'px;top:'+at[1]+'px;'+(o.a!=null?'opacity:'+o.a:'')+'"><span class="wc2b-ico">'+uiIcon(icon)+'</span><span style="position:absolute;left:'+cx.toFixed(1)+'px;top:'+cy.toFixed(1)+'px">'+edgeChevron(deg)+'</span></span>'};
X.glow3=function(side,c,o){o=o||{};var hz=side==="l"||side==="r";return'<div class="wc3-glow wc3-glow--'+side+'" style="'+(hz?'top:'+(c-150):'left:'+(c-150))+'px;'+(o.a!=null?'opacity:'+o.a:'')+'"></div>'};
X.fold=function(cx,top){return'<div class="wc3-fold" style="left:'+cx+'px;top:'+top+'px">'+X.C("panel",{kind:"glass",bare:true,html:'<span class="wc3-fold__in">'+uiIcon("chev")+'</span>'})+'</div>'};
/* the minimap: the wall (0..100 x 0..40), the open place's dot, the camera's view rect [x,y,w,h] in the same units */
X.mini=function(top,view,o){o=o||{};var dots=[[18,14],[34,26],[52,12],[66,28],[84,18]].map(function(d,i){return'<circle class="dot'+(i===(o.on==null?1:o.on)?' dot--on':'')+'" cx="'+(d[0]+10)+'" cy="'+(d[1]+12)+'" r="'+(i===(o.on==null?1:o.on)?4:2.4)+'"/>'}).join("");
  var v=view||[120,6,30,50],svg='<svg viewBox="0 0 120 70"><rect class="wall" x="10" y="12" width="100" height="40" rx="3"/>'+dots+'<rect class="view" x="'+(v[0]+10)+'" y="'+(v[1]+12)+'" width="'+v[2]+'" height="'+v[3]+'" rx="3"/></svg>';
  return'<div class="wc3-mini" style="top:'+top+'px">'+X.C("panel",{kind:"glass",bare:true,html:svg+(o.words?'<small>'+X.esc(o.words)+'</small>':'')})+'</div>'};
X.sparks=function(list){return list.map(function(s){return'<span class="wc3-spark" style="left:'+s[0]+'px;top:'+s[1]+'px;width:'+s[2]+'px;height:'+s[2]+'px">'+uiIcon("sparkle")+'</span>'}).join("")};
X.question=function(top){return'<div class="wc2-abs" style="left:12px;right:12px;top:'+top+'px">'+X.C("message",{form:"banner",icon:"scan",stack:true,text:"We lost the wall.",sub:"Point at the wall to find it again, or see it all on screen.",actions:[{label:"See it on screen",kind:"tonal",icon:"onScreen"},{label:"Continue on the wall",kind:"main",icon:"onWall"}]})+'</div>'};
X.notice=function(top,text,sub,icon){return'<div class="wc2-abs" style="left:12px;right:12px;top:'+top+'px">'+X.C("message",{form:"banner",icon:icon||"scan",text:text,sub:sub})+'</div>'};
/* two fingers: a pinch or a twist (dashed arc between them) */
X.twist=function(a,b){var mx=(a[0]+b[0])/2,my=(a[1]+b[1])/2;return X.touch(a[0],a[1])+X.touch(b[0],b[1])+'<svg class="wc3-arc" viewBox="0 0 390 844"><path d="M'+a+' Q'+(mx+40)+','+(my-40)+' '+b+'"/></svg>'};
X.STD=function(W,o){o=o||{};W.add(W.head(o.title||"The royal procession",o.line||"Photo · 1662"))};
})();
