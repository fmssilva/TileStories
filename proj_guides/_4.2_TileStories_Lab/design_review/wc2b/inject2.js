/* U-WC2-STUDY2 (page only, never src): the pieces the developer's comments reopened (_world-container.md §20), over U-WC2-STUDY's
   scene host (../wc2/inject.js, window.WC2). Every piece is a kit part by name on the theme's tokens; what the kit lacks is tagged
   «kit novo» on the page: the edge tag (EdgeIndicatorView + an icon: phone or person, anchored to the screen or to a piece), the soft
   3D arrow (TsSnapAid's arrow), the world command bar's width rule (TsCommandRows, Form: tab, width = the piece's, clamped). */
(function(){var X=window.WC2;if(!X||X.v2)return;X.v2=1;
var css=document.createElement("style");css.textContent=[
/* kit novo · the edge tag: the kit's chevron (edgeChevron) + an icon disc on the same plate; its own glow band (EdgeIndicatorView's) */
'.wc2b-tag{position:absolute;display:flex;align-items:center;gap:3px;translate:-50% -50%;z-index:3}',
'.wc2b-tag--v{flex-direction:column}',
'.wc2b-tag .ts-edge__chev{width:var(--ts-edge-chevron);height:var(--ts-edge-chevron)}',
'.wc2b-ico{display:flex;align-items:center;justify-content:center;width:calc(var(--ts-edge-chevron) + 6px);height:calc(var(--ts-edge-chevron) + 6px);border-radius:50%;background:var(--ts-text-halo);box-shadow:0 0 0 1.2px color-mix(in srgb,var(--ts-on-scrim) 55%,transparent);color:var(--ts-wall-mark)}',
'.wc2b-ico svg{width:62%;height:62%;fill:none;stroke:currentColor;stroke-width:2;stroke-linecap:round;stroke-linejoin:round}',
'.wc2b-lbl{position:absolute;translate:0 -50%;z-index:3;white-space:nowrap}',
'.wc2b-lbl .ts-message{padding-top:6px;padding-bottom:6px}',
/* the arrow, soft 3D: a tapering ribbon, translucent gold, a light ridge and a soft shadow on the wall */
'.wc2b-arrow{position:absolute;inset:0;width:100%;height:100%;overflow:visible;filter:drop-shadow(0 5px 6px color-mix(in srgb,var(--ts-ink) 35%,transparent))}',
'.wc2b-arrow .body{fill:var(--ts-wall-mark);fill-opacity:.62;stroke:var(--ts-text-halo);stroke-opacity:.55;stroke-width:1.2;stroke-linejoin:round}',
'.wc2b-arrow .ridge{fill:none;stroke:var(--ts-on-scrim);stroke-opacity:.55;stroke-width:2;stroke-linecap:round}',
'.wc2b-arrow--solid .body{fill-opacity:1;stroke-opacity:1}.wc2b-arrow--solid .ridge{stroke-opacity:.8}',
'.wc2b-bead{position:absolute;translate:-50% -50%}.wc2b-bead .ts-edge__chev{width:var(--ts-edge-chevron);height:var(--ts-edge-chevron)}',
/* the world command bar (TsCommandRows Form: tab), its width from the rule; the buttons spread over it */
'.wc2b-bar .ts-panel{border-radius:0 0 var(--ts-radius-xl) var(--ts-radius-xl)}.wc2b-bar--in .ts-panel{border-radius:var(--ts-radius-xl)}',
'.wc2b-bar__row{display:flex;align-items:center;justify-content:space-evenly;gap:4px;padding:6px 8px}',
'.wc2b-dim{position:absolute;height:0;border-top:1.5px dashed var(--ts-ink-2);z-index:5}.wc2b-dim b{position:absolute;left:50%;top:-20px;translate:-50% 0;font:600 11px/1.2 var(--ts-font-body);color:var(--ts-ink);background:var(--ts-glass-panel);padding:1px 6px;border-radius:8px;white-space:nowrap}',
/* the question: icons on the two actions (stacked notice, U-WC2-STUDY) and the two-tile option */
'#wc2 .ts-message--stack .ts-message__acts .ts-btn svg{flex:none}',
'#wc2 .wc2b-tiles .ts-message--stack .ts-message__acts{flex-direction:row}#wc2 .wc2b-tiles .ts-message--stack .ts-message__acts .ts-btn{flex:1;width:auto;height:auto;min-height:76px;flex-direction:column;gap:4px;padding:10px 6px;white-space:normal;text-align:center}'
].join("\n");document.head.appendChild(css);

var deg={r:0,b:90,l:180,t:-90};
/* the edge tag: side = where the spot is; at = [x,y] its middle; icon phone | user; o.glow draws the side's band; o.a = pulse frame
   opacity, o.s its scale (the slow pulse, shown as frames) */
X.tag=function(side,at,icon,o){o=o||{};var v=side==="l"||side==="r",rev=side==="l"||side==="t";
  var ico='<span class="wc2b-ico">'+uiIcon(icon)+'</span>',ch=edgeChevron(deg[side]);
  var st='left:'+at[0]+'px;top:'+at[1]+'px;'+(o.a!=null?'opacity:'+o.a+';':'')+(o.s?'scale:'+o.s+';':'');
  /* the chevron is outermost (towards the spot), the icon inside it */
  return'<span class="wc2b-tag'+(v?"":" wc2b-tag--v")+'" style="'+st+'">'+(rev?ch+ico:ico+ch)+'</span>'};
X.glow=function(side,c,o){o=o||{};var hz=side==="l"||side==="r";return'<div class="ts-edge" style="'+(o.a!=null?'opacity:'+o.a:'')+'"><span class="ts-edge__glow ts-edge__glow--'+side+'" style="'+(hz?'top:'+(c-170):'left:'+(c-170))+'px"></span></div>'};
X.lbl=function(x,y,text,icon,right){return'<div class="wc2b-lbl" style="'+(right?'right:'+(390-x):'left:'+x)+'px;top:'+y+'px">'+X.C("message",{form:"toast",text:text,icon:icon})+'</div>'};

/* the soft 3D arrow from a (the piece) to b (the spot): a ribbon tapering 3 -> 8 px half-width along a soft curve, then a wide head */
X.arrow3d=function(a,b,o){o=o||{};var dx=b[0]-a[0],dy=b[1]-a[1],c=[a[0]+dx*.5-dy*.22,a[1]+dy*.5+dx*.22];
  var P=function(t){var u=1-t;return[u*u*a[0]+2*u*t*c[0]+t*t*b[0],u*u*a[1]+2*u*t*c[1]+t*t*b[1]]};
  var T=function(t){var u=1-t,x=2*u*(c[0]-a[0])+2*t*(b[0]-c[0]),y=2*u*(c[1]-a[1])+2*t*(b[1]-c[1]),l=Math.hypot(x,y)||1;return[x/l,y/l]};
  var hs=o.head||0.8,L=[],R=[],ridge=[],N=24;
  for(var i=0;i<=N;i++){var t=hs*i/N,p=P(t),d=T(t),w=3+5*(t/hs);L.push([p[0]-d[1]*w,p[1]+d[0]*w]);R.push([p[0]+d[1]*w,p[1]-d[0]*w]);ridge.push([p[0]-d[1]*w*.25,p[1]+d[0]*w*.25])}
  var ph=P(hs),dh=T(hs),hw=17,tip=b;
  var poly=L.concat([[ph[0]-dh[1]*hw,ph[1]+dh[0]*hw],tip,[ph[0]+dh[1]*hw,ph[1]-dh[0]*hw]]).concat(R.reverse());
  var f=function(q){return q.map(function(z){return z[0].toFixed(1)+","+z[1].toFixed(1)}).join(" ")};
  return'<svg class="wc2b-arrow'+(o.solid?" wc2b-arrow--solid":"")+'" viewBox="0 0 390 844"><polygon class="body" points="'+f(poly)+'"/><polyline class="ridge" points="'+f(ridge.slice(2))+'"/></svg>'};
/* option C: the tour's Bead (the kit chevron) three times along the way */
X.beads=function(a,b){var h="";for(var i=1;i<=3;i++){var t=i/4,x=a[0]+(b[0]-a[0])*t,y=a[1]+(b[1]-a[1])*t,d=Math.atan2(b[1]-a[1],b[0]-a[0])*180/Math.PI;h+='<span class="wc2b-bead" style="left:'+x+'px;top:'+y+'px;opacity:'+(.45+.18*i)+'">'+edgeChevron(d)+'</span>'}return h};

/* the world command bar: width = the piece's, clamped to [min for the buttons, 90 % of the screen], centred on the piece's base
   (kept on screen); the base below the visible bottom (vb) -> the bar moves up inside the piece */
X.barW=function(n){return n*44+(n-1)*4+16};
X.bar=function(r,list,o){o=o||{};var n=list.filter(function(x){return x!=="|"}).length,min=X.barW(n),max=Math.round(390*.9),w=Math.max(min,Math.min(r[2],max));
  var cx=r[0]+r[2]/2,left=Math.max(8,Math.min(390-8-w,cx-w/2)),vb=o.vb||844,h=56,top=r[1]+r[3],inside=top+h>vb;if(inside)top=vb-h-10;
  var row=list.map(function(x){return x==="|"?'<i class="wc2-cmds__sep"></i>':typeof x==="string"?X.ib(x,{size:"s"}):X.ib(x.icon,Object.assign({size:"s"},x))}).join("");
  return'<div class="wc2-abs wc2b-bar'+(inside?" wc2b-bar--in":"")+'" style="left:'+left+'px;top:'+top+'px;width:'+w+'px">'+X.C("panel",{kind:"glass",bare:true,html:'<div class="wc2b-bar__row">'+row+'</div>'})+'</div>'+
    (o.dim?'<div class="wc2b-dim" style="left:'+left+'px;width:'+w+'px;top:'+(top+h+(inside?-h-8:16))+'px"><b>'+o.dim+'</b></div>':"")};
X.CMDS=[{icon:"eye"},"sparkles",{icon:"toWall",kind:"cta"},"expand"];
})();
