/* Hand-drawn pieces (App › 1.2 Styles › Materials › Balloon): one generator, handShape, for every Playful part; handFit paints each part. */
var HAND_KINDS={brush:{lo:0.42,hi:1.6,breaks:0},gen:{lo:1,hi:1,breaks:0}};
var HAND_PARTS=[".ts-btn",".ts-ibtn__disc",".ts-chip",".ts-seg",".ts-seg__item",".ts-switch",".ts-switch__knob",".ts-slider__track",".ts-slider__thumb",".ts-slider__tick",".ts-field",".ts-list",".ts-tile",".ts-stamp",
  ".ts-panel",".ts-sheet",".ts-dialog",".ts-topbar",".ts-navbar",".ts-navbar__icon",".ts-hi",".ts-message",".ts-badge",".ts-recon",".ts-bubble",".ts-choice__opt",".ts-media",".ts-pointer",".ts-hill",".ts-type--mark",
  ".ts-frame",".ts-pagefoot__link",".ts-nextup",".ts-mat-glass",".ts-mat-glass--outline",".ts-mat-balloon",".ts-mat-solid--lip",".ts-mat-solid--lip-s",".ts-mat-frame",".ts-state__tiles i",".ts-drawn",".ts-subrow__tab",".ts-subrow__rule",".tap-ball"].join(",");
var HAND_CACHE={},HAND_N=0;
function handRnd(seed){var s=((seed|0)+1)*9301+49297;return function(){s=(s*9301+49297)%233280;return s/233280}}
function handF(v){return v.toFixed(1)}
function handCol(c){var a=(typeof themeRgba==="function"&&themeRgba(c||""))||(typeof themeRgbaCss==="function"?themeRgbaCss(c||""):null);return a||[0,0,0,0]}
function handHex(a){return"#"+[0,1,2].map(function(i){return("0"+Math.round(a[i]).toString(16)).slice(-2)}).join("")}
function handPaint(c){var a=handCol(c);return'fill="'+handHex(a)+'"'+(a[3]<1?' fill-opacity="'+a[3].toFixed(3)+'"':"")}
function handRatio(a,b){var x=handCol(a),y=handCol(b);return typeof themeContrast==="function"?themeContrast([x[0],x[1],x[2],1],[y[0],y[1],y[2],1]):21}
function handDark(s){if(!s.ground)return false;var g=handCol(s.ground),k=handCol(s.ink);return g[3]>0.5&&themeLum(g)<themeLum(k)}
function handInk(s){if(!s.face||handCol(s.face)[3]<0.5)return s.ink;var on=handDark(s)?s.ground:s.face,best=s.ink,r=handRatio(s.ink,on);
  (s.inkAlt||[]).forEach(function(c){var q=handRatio(c,on);if(r<3&&q>r){best=c;r=q}});return best}
function handDeep(c){var a=handCol(c),r=a[0]/255,g=a[1]/255,b=a[2]/255,mx=Math.max(r,g,b),mn=Math.min(r,g,b),l=(mx+mn)/2,d=mx-mn,h=0;
  if(d)h=mx===r?((g-b)/d+6)%6:mx===g?(b-r)/d+2:(r-g)/d+4;l*=0.5;var C=Math.min(d,1-Math.abs(2*l-1)),X=C*(1-Math.abs(h%2-1)),m=l-C/2,
  q=h<1?[C,X,0]:h<2?[X,C,0]:h<3?[0,C,X]:h<4?[0,X,C]:h<5?[X,0,C]:[C,0,X];return handHex(q.map(function(v){return(v+m)*255}))}
function handLip(s){return handDark(s)&&s.face&&handCol(s.face)[3]>0.5&&handRatio(s.face,s.ground)>=3?handDeep(s.face):s.lipCol||handInk(s)}
function handOutline(s,step){var w=s.w,h=s.h,y0=0,hh=h;if(s.band){y0=(h-s.band)/2;hh=s.band}
  if(s.shape==="balloon")return handPear(w,h,step);
  if(s.shape==="circle"){var rx=w/2,ry=h/2,n=Math.max(28,Math.round(Math.PI*(rx+ry)/step)),out=[];for(var i=0;i<n;i++){var a=-Math.PI/2+2*Math.PI*i/n;out.push([rx+rx*Math.cos(a),ry+ry*Math.sin(a)])}return out}
  if(s.shape==="hill"){var m=Math.max(24,Math.round(Math.PI*(w/2+h)/2/step)),p=[];for(var j=0;j<=m;j++){var b=Math.PI+Math.PI*j/m;var q=[w/2+w/2*Math.cos(b),h+h*Math.sin(b)];if(j===0||j===m)q.open=true;p.push(q)}
    for(var k=1;k<8;k++){var z=[w-w*k/8,h];z.open=true;p.push(z)}return p}
  var x0=0,ww=w,tl=null,r=s.shape==="pill"?Math.min(ww,hh)/2:Math.min(s.r||0,ww/2,hh/2);
  if(s.tail){var T=s.tail,side=T.side;tl={side:side,depth:T.depth,half:T.half,pos:T.pos};
    if(T.inside){if(side==="l"){x0+=T.depth;ww-=T.depth}if(side==="r")ww-=T.depth;if(side==="t"){y0+=T.depth;hh-=T.depth}if(side==="b")hh-=T.depth;r=Math.min(r,ww/2,hh/2)}}
  var ring=shapeRing(x0,y0,ww,hh,r,step,tl);
  if(s.open==="b")ring.forEach(function(q){if(q[1]>=y0+hh-0.5&&q[0]>x0+r*0.6&&q[0]<x0+ww-r*0.6)q.open=true});
  return ring}
// AT-26/33: the balloon shape, a hand-drawn pear (wider at the top, narrowing HAND_PEAR to a soft point) with its knot under it, where the
// line ties (the «Balão completo», every balloon of the On tap; Unity: TsRoughFrame shape Balloon)
var HAND_PEAR=0.17;
function handPear(w,h,step){var kn=Math.max(6,Math.min(16,h*0.14)),cx=w/2,rx=w/2,ry=(h-kn)/2.1,cy=ry,n=Math.max(40,Math.round(Math.PI*(rx+ry)/step)),out=[],kw=Math.max(2.6,w*0.06);
  for(var i=0;i<n;i++){var a=-Math.PI/2+2*Math.PI*i/n,c=Math.cos(a),sn=Math.sin(a),dn=Math.max(0,sn),wk=1-HAND_PEAR*dn*(0.55+0.45*dn),x=cx+rx*c*wk,y=cy+ry*sn+(dn>0?ry*0.1*Math.pow(dn,5):0);
    if(sn>0.9&&Math.abs(x-cx)<kw)continue;out.push([x,y])}
  /* the knot: the neck closes in, then a small flared tie under it (clockwise: right to left along the bottom) */
  var k=out.findIndex(function(p,j){return j>0&&out[j-1][0]>cx&&p[0]<cx&&p[1]>cy}),yb=cy+ry*1.1;if(k<0)k=Math.round(out.length/2);
  out.splice(k,0,[cx+kw,yb-0.5],[cx+kw*0.6,yb+kn*0.35],[cx+kw*1.8,h-0.6],[cx-kw*1.8,h-0.6],[cx-kw*0.6,yb+kn*0.35],[cx-kw,yb-0.5]);return out}
function handCentre(s,P,R,amp){var N=P.length,ph=[R()*6.28,R()*6.28,R()*6.28,R()*6.28],per=0;
  for(var i=0;i<N;i++){var a=P[i],b=P[(i+1)%N];per+=Math.hypot(b[0]-a[0],b[1]-a[1])}
  var k1=Math.max(2,Math.round(per/170)),k2=Math.max(3,Math.round(per/60)),k3=Math.max(2,Math.round(per/120));
  var C=P.map(function(q,i){var a=P[(i+N-1)%N],b=P[(i+1)%N],dx=b[0]-a[0],dy=b[1]-a[1],d=Math.hypot(dx,dy)||1,nx=dy/d,ny=-dx/d,u=i/N,
    w=q.tip?0:amp*(0.65*Math.sin(6.283*k1*u+ph[0])+0.35*Math.sin(6.283*k2*u+ph[1]));var c=[q[0]+nx*w,q[1]+ny*w,nx,ny,u];c.open=q.open;c.tip=q.tip;return c});
  var W=C.map(function(c){var a=0.5+0.5*Math.sin(6.283*k3*c[4]+ph[2]),t=0.5+0.5*Math.sin(6.283*(k3*2+1)*c[4]+ph[3]);return s.lw*(s.lo+(s.hi-s.lo)*(0.7*a+0.3*t))});
  return{C:C,W:W,per:per}}
function handGaps(s,G,R){var gaps=[];if(!(s.breaks>0)||G.per<90)return gaps;var n=Math.max(1,Math.round(G.per/300*s.breaks));
  for(var g=0;g<n;g++){var gc=(g+0.2+R()*0.6)/n,gl=Math.min(0.06,(5+R()*4)/G.per);if(G.C.some(function(c){return c.tip&&Math.abs(c[4]-gc)<gl*2}))continue;gaps.push([gc-gl/2,gc-gl/6],[gc+gl/6,gc+gl/2])}
  return gaps}
function handRibbon(C,W,gaps,dx,dy){var inGap=function(c){return c.open||gaps.some(function(q){return c[4]>q[0]&&c[4]<q[1]})},out="",run=[],N=C.length;
  var flush=function(){if(run.length<2){run=[];return}var pt=function(p){return handF(p[0]+dx)+","+handF(p[1]+dy)},
      Lf=run.map(function(i){var c=C[i],h=W[i]/2;return[c[0]+c[2]*h,c[1]+c[3]*h]}),Rt=run.map(function(i){var c=C[i],h=W[i]/2;return[c[0]-c[2]*h,c[1]-c[3]*h]}).reverse(),
      e=W[run[run.length-1]]/2,s0=W[run[0]]/2;
    out+="M"+Lf.map(pt).join("L")+"A"+handF(e)+","+handF(e)+" 0 0 1 "+pt(Rt[0])+"L"+Rt.map(pt).join("L")+"A"+handF(s0)+","+handF(s0)+" 0 0 1 "+pt(Lf[0])+"Z";run=[]};
  var start=0;for(var k=0;k<N;k++)if(inGap(C[k])){start=k;break}
  for(var i=0;i<=N;i++){var j=(start+i)%N;if(i<N&&!inGap(C[j]))run.push(j);else{if(i===N&&!inGap(C[j]))run.push(j);flush()}}
  return out}
function handFace(C,dx,dy){return"M"+C.map(function(c){return handF(c[0]+dx)+","+handF(c[1]+dy)}).join("L")+"Z"}
function handTaper(pts,wmax){var n=pts.length;if(n<2)return"";var L=[],Rr=[];
  pts.forEach(function(p,i){var a=pts[Math.max(0,i-1)],b=pts[Math.min(n-1,i+1)],dx=b[0]-a[0],dy=b[1]-a[1],d=Math.hypot(dx,dy)||1,t=i/(n-1),w=wmax*Math.pow(Math.sin(Math.PI*t),0.7)/2;
    L.push([p[0]+dy/d*w,p[1]-dx/d*w]);Rr.unshift([p[0]-dy/d*w,p[1]+dx/d*w])});
  return"M"+L.concat(Rr).map(function(p){return handF(p[0])+","+handF(p[1])}).join("L")+"Z"}
function handShine(s,R){var w=s.w,h=s.h,y0=s.band?(h-s.band)/2:0,hh=s.band||h;if(!s.shine||Math.min(w,hh)<16)return"";var pts=[],wm=Math.max(1.6,Math.min(Math.min(w,hh)*0.1,7));
  if(s.shape==="circle"){var rx=w/2*0.64,ry=h/2*0.64,a0=(198+R()*18)*Math.PI/180,a1=a0+(48+R()*26)*Math.PI/180;for(var i=0;i<=12;i++){var a=a0+(a1-a0)*i/12;pts.push([w/2+rx*Math.cos(a),h/2+ry*Math.sin(a)])}}
  else{var r=s.shape==="pill"?Math.min(w,hh)/2:Math.max(8,Math.min(s.r||8,w/2,hh/2)),ins=s.lw*1.4+r*0.34,cx=r,cy=y0+r,rr=Math.max(3,r-ins),a2=(186+R()*10)*Math.PI/180,a3=270*Math.PI/180,run=Math.min(w*0.22,60)*(0.5+0.5*R());
    for(var j=0;j<=10;j++){var b=a2+(a3-a2)*j/10;pts.push([cx+rr*Math.cos(b),cy+rr*Math.sin(b)])}
    for(var k=1;k<=6;k++)pts.push([cx+run*k/6,cy-rr+Math.sin(k/6*Math.PI)*R()*1.2])}
  return'<path d="'+handTaper(pts,wm)+'" '+handPaint(s.shine)+'/>'}
function handBrush(s,R){var w=s.w,h=s.h,n=Math.max(12,Math.round(w/6)),top=[],bot=[],mid=h*0.54,amp=h*0.06;
  for(var i=0;i<=n;i++){var t=i/n,x=-h*0.15+(w+h*0.3)*t,thick=h*(0.36+0.1*Math.sin(t*Math.PI*1.7+R()*0.6))*(0.75+0.25*Math.sin(Math.PI*t)),yc=mid+amp*Math.sin(t*5.2+R()*0.4);
    top.push([x,yc-thick*(0.92+R()*0.16)]);bot.unshift([x,yc+thick*(0.92+R()*0.16)])}
  var d="M"+top.concat(bot).map(function(p){return handF(p[0])+","+handF(p[1])}).join("L")+"Z",hair="";
  [[-1,0],[1,w]].forEach(function(e){for(var k=0;k<4;k++){var y=mid+(k-1.5)*h*0.17+R()*2,x0=e[1],len=h*(0.25+R()*0.35);
    hair+='<path d="'+handTaper([[x0,y],[x0+e[0]*len*0.5,y+R()*2-1],[x0+e[0]*len,y+R()*3-1.5]],Math.max(1.2,h*0.06))+'" '+handPaint(s.face)+' opacity="'+(0.45+R()*0.35).toFixed(2)+'"/>'}});
  var o=Math.ceil(h*0.45+2);return{svg:'<path d="'+d+'" '+handPaint(s.face)+'/>'+hair+'<path d="'+handTaper([[w*0.06,mid-h*0.12],[w*0.25,mid-h*0.16],[w*0.45,mid-h*0.13]],Math.max(1.5,h*0.07))+'" '+handPaint(s.shine||s.face)+' opacity=".45"/>',o:{t:2,r:o,b:2,l:o}}}
function handShape(s){var R=handRnd(s.seed),body="",lip=s.lip||0,ldx=s.lipDx||0;
  if(s.shape==="brush"){var B=handBrush(s,R);return{svg:B.svg,o:B.o}}
  var P=handOutline(s,s.step||3),G=handCentre(s,P,R,s.amp||0),gaps=handGaps(s,G,R),ink=handInk(s),hi=s.lw*s.hi/2+(s.amp||0)+1.5,tail=s.tail&&!s.tail.inside?s.tail:null,
    o={t:hi+(tail&&tail.side==="t"?tail.depth:0),r:hi+(tail&&tail.side==="r"?tail.depth:0)+Math.max(0,ldx),b:hi+lip+(tail&&tail.side==="b"?tail.depth:0),l:hi+(tail&&tail.side==="l"?tail.depth:0)};
  if(s.ring){var g=(s.ringGap||3)+s.lw,RC=G.C.map(function(c){var q=[c[0]+c[2]*g,c[1]+c[3]*g,c[2],c[3],c[4]];return q}),RW=G.W.map(function(v){return v*1.15});
    body+='<path d="'+handRibbon(RC,RW,handGaps(s,{C:RC,per:G.per},handRnd(s.seed+7)),0,lip*0.5)+'" '+handPaint(s.ring)+'/>';var e=g+s.lw;o.t+=e;o.r+=e;o.b+=e;o.l+=e}
  if(lip){body+=(s.face&&handCol(s.face)[3]>0.5?'<path d="'+handFace(G.C,ldx,lip)+'" '+handPaint(handLip(s))+'/>':"")+'<path d="'+handRibbon(G.C,G.W,gaps,ldx,lip)+'" '+handPaint(ink)+'/>'}
  if(s.face){var fc=handCol(s.face);if(fc[3]>0){var fd=handFace(G.C,0,0);
    if(s.volume&&fc[3]>0.9){var sh=handCol(handLip(s)),mix=[0,1,2].map(function(i){return Math.round(fc[i]+(sh[i]-fc[i])*0.16)}),up=Math.max(2,s.lw*1.3);
      body+='<clipPath id="v"><path d="'+fd+'"/></clipPath><g clip-path="url(#v)"><path d="'+fd+'" fill="'+handHex(mix)+'"/><path d="'+handFace(G.C,0,-up)+'" '+handPaint(s.face)+'/></g>'}
    else body+='<path d="'+fd+'" '+handPaint(s.face)+'/>'}}
  if(s.stitch){var sg=s.lw+6,ic=handCol(ink);body+='<path d="M'+G.C.map(function(c){return handF(c[0]-c[2]*sg)+","+handF(c[1]-c[3]*sg)}).join("L")+'Z" fill="none" stroke="'+handHex(ic)+'" stroke-opacity=".25" stroke-width="'+handF(Math.max(1,s.lw*0.45))+'" stroke-dasharray="5 4"/>'}
  body+='<path d="'+handRibbon(G.C,G.W,gaps,0,0)+'" '+handPaint(ink)+'/>';
  if(s.face&&handCol(s.face)[3]>0.5)body+=handShine(s,R);
  return{svg:body,o:o,ink:ink}}
function handBorder(s){var g=handShape(s),o=g.o,W=s.w+o.l+o.r,H=s.h+o.t+o.b,
    svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+handF(W)+'" height="'+handF(H)+'" viewBox="'+handF(-o.l)+" "+handF(-o.t)+" "+handF(W)+" "+handF(H)+'">'+g.svg+'</svg>';
  return'url("data:image/svg+xml,'+encodeURIComponent(svg)+'") 0 fill / 0 / '+handF(o.t)+"px "+handF(o.r)+"px "+handF(o.b)+"px "+handF(o.l)+"px stretch"}
function handVal(cs,n){return cs.getPropertyValue(n).trim()}
function handLen(cs,n,el){var v=handVal(cs,n);if(!v)return 0;if(/%$/.test(v))return parseFloat(v)/100*(el?el.offsetWidth:0);return parseFloat(v)||0}
function handLine(){var o=(typeof materialOpts==="function"&&materialOpts("balloon"))||{},k=o.outline==="w"||!o.outline?"hand":o.outline;
  if(k==="hand")return{lo:o.lineLo==null?0.62:+o.lineLo,hi:o.lineHi==null?1.32:+o.lineHi,breaks:o.lineBreaks==null?1:+o.lineBreaks};return HAND_KINDS[k]}
function handSpec(el,cs){var shape=handVal(cs,"--hand");if(!shape||shape==="none")return null;var w=el.offsetWidth,h=el.offsetHeight;if(!w||!h)return null;
  var tall=shape==="pill"&&h>72;if(tall)shape="box";
  var K=handLine(),o=(typeof materialOpts==="function"&&materialOpts("balloon"))||{},tl=el.dataset.tail||handVal(cs,"--hand-tail"),tail=null,depth=parseFloat(handVal(cs,"--ts-bubble-tail"))||12;
  if(tl){var q=tl.split(/[:\s]+/),side=q[0],at=q[1]||"50%",len=side==="t"||side==="b"?w:h,pos=/%$/.test(at)?parseFloat(at)/100*len:parseFloat(at);tail={side:side,pos:pos,depth:depth,half:depth*0.8,inside:!!el.dataset.tail}}
  var seed=el.dataset.seed!=null?+el.dataset.seed:(el.parentNode?Array.prototype.indexOf.call(el.parentNode.children,el):0)+String(el.className).length%7;
  return{shape:shape,w:w,h:h,r:tall?parseFloat(handVal(cs,"--ts-radius-xl"))||28:handLen(cs,"--hand-r"),seed:seed,lw:(parseFloat(handVal(cs,"--ts-outline-width"))||2)*(parseFloat(handVal(cs,"--hand-lw"))||1),lo:K.lo,hi:K.hi,breaks:handVal(cs,"--hand-breaks")?+handVal(cs,"--hand-breaks"):K.breaks,
    amp:Math.min(parseFloat(handVal(cs,"--ts-wobble"))||0,Math.min(w,h)*0.06),lip:handLen(cs,"--hand-lip"),lipDx:handLen(cs,"--hand-lip-x"),face:handVal(cs,"--hand-face")==="auto"?cs.backgroundColor:handVal(cs,"--hand-face"),ink:handVal(cs,"--hand-ink")||handVal(cs,"--ts-outline"),ground:handVal(cs,"--ts-bg"),
    inkAlt:handVal(cs,"--hand-ink-swap")==="off"?[]:[handVal(cs,"--ts-outline"),handVal(cs,"--ts-shadow-hard"),handVal(cs,"--ts-ink"),handVal(cs,"--ts-sheet-open")],lipCol:handVal(cs,"--hand-lip-col")||handVal(cs,"--ts-shadow-hard"),shine:o.volume==="off"||handVal(cs,"--hand-shine")==="none"?"":handVal(cs,"--ts-shine"),
    volume:o.volume!=="off"&&handVal(cs,"--hand-volume")==="on",ring:handVal(cs,"--hand-ring"),ringGap:handLen(cs,"--ts-focus-gap")||3,tail:tail,band:handLen(cs,"--hand-band"),open:handVal(cs,"--hand-open"),stitch:handVal(cs,"--hand-stitch")==="on"||el.classList.contains("ts-drawn--stitch")}}
function handFitOne(el){if(!el||!el.matches||!el.matches(HAND_PARTS))return;var cs=getComputedStyle(el),s=handSpec(el,cs);
  if(!s){if(el.dataset.handk){delete el.dataset.handk;el.style.removeProperty("--hand-up");el.style.removeProperty("--hand-down");el.classList.remove("ts-drawn--on")}return}
  var wp=handVal(cs,"--hand-w"),W=(materialOpts("balloon")||{}).outline==="w"&&wp,k=JSON.stringify(s)+(W?wp:"");if(el.dataset.handk===k)return;el.dataset.handk=k;
  if(el.classList.contains("ts-drawn"))el.classList.add("ts-drawn--on");
  if(s.tail&&s.tail.inside){var sd=s.tail.side,lw=s.lw/2;el.dataset.tailTip=sd==="t"?s.tail.pos+" "+lw:sd==="b"?s.tail.pos+" "+(s.h-lw):sd==="l"?lw+" "+s.tail.pos:(s.w-lw)+" "+s.tail.pos}
  if(W){el.style.setProperty("--hand-up","var(--kb-"+wp+"-up)");el.style.setProperty("--hand-down","var(--kb-"+wp+")");return}
  var up=HAND_CACHE[k];if(!up){if(++HAND_N>600){HAND_CACHE={};HAND_N=0}up=HAND_CACHE[k]=[handBorder(s),s.lip?handBorder(Object.assign({},s,{lip:0,lipDx:0})):null]}
  el.style.setProperty("--hand-up",up[0]);el.style.setProperty("--hand-down",up[1]||up[0])}
function handFit(root){if(!root||!root.querySelectorAll)return;if(root.matches&&root.matches(HAND_PARTS))handFitOne(root);root.querySelectorAll(HAND_PARTS).forEach(handFitOne)}
function handSpecs(root){var out=[];(root||ph).querySelectorAll(HAND_PARTS).forEach(function(el){var s=handSpec(el,getComputedStyle(el));if(s)out.push({part:String(el.className).split(" ")[0],spec:s})});return out}
compFit(handFit);
new MutationObserver(function(ms){var seen=[];ms.forEach(function(m){var t=m.target;if(seen.indexOf(t)<0){seen.push(t);handFit(t)}})}).observe(ph,{attributes:true,attributeFilter:["class"],subtree:true});
ph.addEventListener("focusin",function(e){var t=e.target;if(t&&t.matches&&t.matches(":focus-visible"))t.classList.add("ts-hand-focus")});
ph.addEventListener("focusout",function(e){var t=e.target;if(t&&t.classList)t.classList.remove("ts-hand-focus")});
on("configChanged",function(){requestAnimationFrame(function(){handFit(ph)})});
