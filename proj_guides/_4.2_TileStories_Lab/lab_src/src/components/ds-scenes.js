/* The design direction's console scenes (round L1b, Lab only; App › 1.2): pressed by hand from Ask Azu's console and by tests/test15k.
   - ds_flow: steps the first flow in the look the phone shows now (Start, Hello, Who's exploring, the consent, the AR screen's labels and
     pointers, On tap on the Ribeira Palace, the card), each step held long enough to see, ending on the card.
   - ds_components: the three label families in the four looks (Premium / Playful x light / dark): app chrome (the search), content on the
     wall (On tap's tag, a place's name), system notices (offline); each sorted by ground, face and shape from what the phone draws, and every
     two families told apart in at least 2 of the 3 (the families rule).
   - ds_cues (round L1c): plays each UI cue (1.2.5) and lists what it played: its sound, its haptic pattern (the phone's ring).
   - ds_frameguard (round L2b): the frame guard (1.2.5) by a fake frame time (LAB.frameMs, the console's slider): 50 ms until the loops
     step down (Wall Life, the markers, On tap's idle), then 16 ms until they all come back.
   - ds_sun (round L1c, the developer's addendum: the wall may be outdoors): the camera light from a shaded wall to a sunlit one (LAB.camLight),
     Bright light turning on past its threshold, and the contrast of every word and icon on the phone measured on what is drawn.
   - ds_approve (round L1c): the approval sheet: every value the developer approved on it (the L1b tokens, knob options and faces: Fredoka,
     the Fraunces display cuts, the system notice's tokens), each with its value in the four looks, and the L1c additions still awaiting.
   - The contrast walk (dsInkParts, dsInkMeasure; tests/test15k [contrast]): every visible word and icon's ink against the real pixels behind
     its box (a capture with the words and icons hidden), the worst pixel (the one nearest the ink: the darkest under dark ink, the lightest under
     light ink, round L-dup): words 4.5:1, large words (24 px, or 19 px bold) and icons 3:1. */
/* one part's family signs, read from what is drawn: ground (glass, paper, ink, picture), face (serif, rounded, sans), shape (pill, rect,
   arch, scallop, cartouche, drawn) */
function dsSigns(el,textEl){if(!el)return null;var cs=getComputedStyle(el),bg=themeRgbaCss(cs.backgroundColor),r=el.getBoundingClientRect(),dark=themeMode()==="dark",
    blur=cs.backdropFilter&&cs.backdropFilter!=="none"&&!/blur\(0px\)/.test(cs.backdropFilter),ground;
  var gr=cs.getPropertyValue("--tcp-ground").trim(),ball=!!el.querySelector(".tcp-balloon");
  if(el.querySelector(".tap-bleed"))ground="picture";
  else if(ball&&gr){var Lb=themeLum(themeRgbaCss(gr));ground=(dark?Lb>0.5:Lb<0.12)?"ink":"paper"}
  else if(blur||bg[3]<0.95&&!el.classList.contains("ts-drawn--on"))ground="glass";
  else{var L=themeLum(el.classList.contains("ts-drawn--on")?themeRgbaCss(cs.getPropertyValue("--ts-app-glass")):bg);ground=(dark?L>0.5:L<0.12)?"ink":"paper"}
  var ff=getComputedStyle(textEl||el).fontFamily,face=/Fraunces/.test(ff.split(",")[0])?"serif":/Fredoka/.test(ff.split(",")[0])?"rounded":"sans";
  var shape=el.classList.contains("ts-drawn--on")||ball?"drawn":el.querySelector(".tcp-pic--arch")?"arch":el.dataset.motif&&el.dataset.motif!=="soft"&&el.style.clipPath?el.dataset.motif:parseFloat(cs.borderTopLeftRadius)>=r.height/2-1?"pill":"rect";
  return{ground:ground,face:face,shape:shape}}
// a computed colour (its function form) as [r, g, b, a]
function themeRgbaCss(s){var m=/\(([^)]+)\)/.exec(s||"");if(!m)return[0,0,0,0];var v=m[1].split(/[ ,\/]+/).filter(Boolean).map(parseFloat);return[v[0],v[1],v[2],v.length>3?v[3]:1]}
// How many of ground, face and shape two families differ in
function dsDiff(a,b){return["ground","face","shape"].filter(function(k){return a[k]!==b[k]}).length}
// The three families on the phone now (the look the profile shows): chrome from the main screen, content from On tap and the wall's names,
// system from the offline notice; resolves {chrome, content, label, system, scores}
function dsFamilies(){var out={};LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};if(typeof netPaint==="function")netPaint();
  appTapDemo(0);return gsWait(900).then(function(){var s=ph.querySelector(".mn-search .ts-search, .mn-search > *")||ph.querySelector(".mainc .ts-chip, .mainc .ts-ptr");
    var tg=ph.querySelector(".tapc .tap-tagp");out.content=dsSigns(tg,tg&&tg.querySelector(".tap-name"));
    var lab=(WORLD.placed||[]).filter(function(q){return q.fam&&!q.hidden})[0];out.label=lab?lab.fam:null;
    tapClose();goScreen("main",{stop:"closed"});renderPhone(false);return gsWait(400)}).then(function(){var s=ph.querySelector(".mn-search .ts-panel");out.chrome=dsSigns(s,s&&s.querySelector("input"));
    netDemo();return gsWait(600)}).then(function(){var n=ph.querySelector(".ts-message--system");out.system=dsSigns(n,n&&n.querySelector(".ts-message__text"));
    LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();
    var c=out.chrome,t=out.content,y=out.system;out.scores=c&&t&&y?{chrome_content:dsDiff(c,t),chrome_system:dsDiff(c,y),content_system:dsDiff(t,y)}:null;return out})}
var DS_LOOKS=[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]];   /* [Theme, mode] */
/* the first flow's steps (ds_flow, the contrast walk): each puts the phone in its state; the last ones add what the flow passes by (the
   offline notice over the labels, the card's sheet at Full with its bar) */
var DS_FLOW_STEPS=[["start",function(){startShow(null,true)}],["hello",function(){gdPagesPreview("pg_hello")}],["choose",function(){D.app.onboarding.askAudience="start";gdPagesPreview("pg_choose")}],
  ["consent",function(){if(G.gd.pages)gdPagesEnd("ds_flow",false);if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);fbConsentShow()}],
  ["labels",function(){ui.fbx.consent=false;fbConsentDraw();appTapDemo(0);tapClose();renderPhone(false)}],["ontap",function(){appTapDemo(0)}],["card",function(){tapAct("card")}]];
var DS_MORE_STEPS=[["notice",function(){tapClose();goScreen("main",{stop:"closed"});renderPhone(false);netDemo()}],
  ["full",function(){LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();sheetTo("full");renderPhone(false)}]];
/* ----- the contrast on what is drawn (round L1c addendum A, B: the wall may be outdoors) ----- */
// Hide every word and icon of the phone (on), so a capture shows only what lies behind them; off puts them back
function dsInkHide(on){var st=document.getElementById("ds-inkhide");LAB.inkHide=!!on;if(typeof worldKick==="function")worldKick();if(!on){dsInkFlat(false);if(st)st.remove();return}if(st)return;st=document.createElement("style");st.id="ds-inkhide";
  st.textContent="#ph *{color:var(--ts-clear)!important;-webkit-text-fill-color:var(--ts-clear)!important;text-shadow:none!important;-webkit-text-stroke:0!important;caret-color:var(--ts-clear)!important}#ph *::placeholder,#ph *::before,#ph *::after{color:var(--ts-clear)!important;-webkit-text-fill-color:var(--ts-clear)!important}#ph svg.ts-icon{visibility:hidden!important}";document.head.appendChild(st)}
/* round V1e: the Lab's world-space stand-in (world/on-tap.js tapDepth: each piece's translateZ under the plane's perspective) is drawn away
   from its layout box, so a part's box missed its own pixels (On tap's Media icon read its disc's outline: 1.17:1). The measure takes the
   pieces flat (Unity: a World Space UIDocument per piece, the AR camera's projection; the words keep their own plate either way); dsInkHide(false)
   puts the depth back */
function dsInkFlat(on){if(!on){ph.querySelectorAll("[data-ink-t]").forEach(function(e){e.style.transform=e.dataset.inkT;delete e.dataset.inkT});return}
  ph.querySelectorAll(".tap-plane, .tap-plane *").forEach(function(e){var t=e.style.transform;if(!t||!/translateZ|perspective/.test(t))return;e.dataset.inkT=t;e.style.transform=t.replace(/(translateZ|perspective)\([^)]*\)/g,"").trim()})}
// Whether a part shows on the phone now: drawn, not hidden by an ancestor, on the phone, and on top at its middle
function dsInkShown(el,r){if(!r.width||!r.height)return false;var pr=ph.getBoundingClientRect();if(r.right<pr.left+1||r.left>pr.right-1||r.bottom<pr.top+1||r.top>pr.bottom-1)return false;
  /* round V1c: an icon's own aria-hidden (uiIcon marks every glyph so) is no reason: its parents decide (an aria-hidden layer is decoration) */
  for(var e=el;e&&e!==ph;e=e.parentElement){var cs=getComputedStyle(e);if(cs.display==="none"||cs.visibility==="hidden"||+cs.opacity<0.05||e.getAttribute("aria-hidden")==="true"&&!(e===el&&e.tagName.toLowerCase()==="svg"))return false}
  /* covered: a box with its own ground above it at its middle (a layer that lets taps through is not in the list: it never covers) */
  /* round V1d: a layer that lets taps through (the world's canvas, its wall labels) is never in that list: it takes taps for the question */
  var pe=el.style.pointerEvents,through=getComputedStyle(el).pointerEvents==="none";if(through)el.style.pointerEvents="auto";
  var L=document.elementsFromPoint(Math.max(pr.left+1,Math.min(pr.right-2,r.left+r.width/2)),Math.max(pr.top+1,Math.min(pr.bottom-2,r.top+r.height/2)));if(through)el.style.pointerEvents=pe;
  for(var i=0;i<L.length;i++){var t=L[i];if(t===el||el.contains(t)||t.contains(el))return true;if(!ph.contains(t)||t.tagName==="CANVAS")continue;var c=getComputedStyle(t);
    if(dsInkRgba(c.backgroundColor)[3]>0.5||c.backgroundImage!=="none")return false}return true}
// A computed colour as [r, g, b, a] (0-255, alpha 0-1)
function dsInkRgba(s){var m=/^color\(srgb ([^)]+)\)/.exec(String(s).trim());if(m){var v=m[1].split(/[ \/]+/).filter(Boolean).map(parseFloat);return[v[0]*255,v[1]*255,v[2]*255,v.length>3?v[3]:1]}return themeRgbaCss(s)}
// The part of a text's box that shows (round V1b): cut by every ancestor that clips its overflow (a clamped summary's hidden lines lie over
// the panel's outline: measured, they read 1.00:1); null when nothing shows
function dsInkClip(el,r){var l=r.left,t=r.top,R=r.right,b=r.bottom;for(var e=el;e&&e!==ph;e=e.parentElement){var cs=getComputedStyle(e);if(cs.overflow==="visible"&&cs.overflowX==="visible"&&cs.overflowY==="visible")continue;
    var q=e.getBoundingClientRect();l=Math.max(l,q.left);t=Math.max(t,q.top);R=Math.min(R,q.right);b=Math.min(b,q.bottom)}
  return R-l<1||b-t<1?null:{left:l,top:t,right:R,bottom:b,width:R-l,height:b-t}}
// Every visible word and icon: {what, kind (text | large | icon), ink, box (page px, relative to the phone)}
function dsInkParts(o){dsInkFlat(true);var out=[],pr=ph.getBoundingClientRect(),lt=o&&o.letters,tw=document.createTreeWalker(ph,NodeFilter.SHOW_TEXT),n,box=function(r){return{x:r.left-pr.left,y:r.top-pr.top,w:r.width,h:r.height}};
  /* round V1b: each line's own box (a wrapped, centred text's union box reached past its round balloon onto the outline: 1.00:1) */
  while((n=tw.nextNode())){if(!n.nodeValue.trim())continue;var el=n.parentElement;if(!el||el.closest("svg,style,script,.tap-morph,.hapring"))continue;var rg=document.createRange();rg.selectNodeContents(n);
    var cs=getComputedStyle(el),fs=parseFloat(cs.fontSize),big=fs>=24||fs>=18.66&&+cs.fontWeight>=700;
    [].forEach.call(rg.getClientRects(),function(lr){var r=dsInkClip(el,lr);if(!r||r.width<2||!dsInkShown(el,r))return;
      var q={what:(el.className&&String(el.className).split(" ")[0]||el.tagName.toLowerCase())+' "'+n.nodeValue.trim().slice(0,28)+'"',kind:big?"large":"text",ink:dsInkRgba(cs.color),box:box(r)};
      if(lt){var k=pr.width/ph.offsetWidth;q.letters=dsLetterBoxes(n,pr).map(function(L){return{x:L.x*k,y:L.y*k,w:L.w*k,h:L.h*k}}).filter(function(L){return L.x+L.w>q.box.x&&L.x<q.box.x+q.box.w&&L.y+L.h>q.box.y&&L.y<q.box.y+q.box.h})}out.push(q)})}
  /* the wall's labels, drawn on the world layer (world/world.js WORLD.placed: their box, ink and size) */
  var wc=ph.querySelector("#world,.world");   /* round V1c: the world layer is #world (".world" found none: no wall label was counted) */
  /* round V1d: measured on its words' own box (q.tb: inside the plate), as a DOM text's line box */
  (WORLD.placed||[]).forEach(function(q){if(q.hidden||!q.ink||!q.w||!wc)return;var k=pr.width/ph.offsetWidth,t=q.tb||q;if(!dsInkShown(wc,{left:pr.left+t.x*k,top:pr.top+t.y*k,right:pr.left+(t.x+t.w)*k,bottom:pr.top+(t.y+t.h)*k,width:t.w*k,height:t.h*k}))return;
    out.push({what:'wall label "'+String(q.text).slice(0,28)+'"',kind:q.px>=24?"large":"text",ink:dsInkRgba(q.ink),box:{x:t.x*k,y:t.y*k,w:t.w*k,h:t.h*k}})});
  ph.querySelectorAll("svg.ts-icon").forEach(function(s){var r=s.getBoundingClientRect();if(!dsInkShown(s,r))return;var p=s.querySelector("path,circle,rect,line,polyline")||s,cs=getComputedStyle(p),
      ink=cs.stroke&&cs.stroke!=="none"?cs.stroke:cs.fill&&cs.fill!=="none"?cs.fill:getComputedStyle(s).color,host=s.closest("[class]");
    out.push({what:"icon in "+(host&&host!==s?String(host.className).split(" ")[0]:"?")+(s.closest("[aria-label]")?' "'+s.closest("[aria-label]").getAttribute("aria-label").slice(0,24)+'"':""),kind:"icon",ink:dsInkRgba(ink),box:box(r)})});
  /* round V1c: an empty field's placeholder (its words in the field's ::placeholder colour, the measured run of its words) */
  ph.querySelectorAll("input[placeholder]").forEach(function(inp){var r=inp.getBoundingClientRect();if(inp.value||!inp.placeholder||!dsInkShown(inp,r))return;var cs=getComputedStyle(inp),c=document.createElement("canvas").getContext("2d");c.font=cs.font;
    var pl=parseFloat(cs.paddingLeft)||0,tw=Math.min(r.width-pl,c.measureText(inp.placeholder).width+2);if(tw<2)return;
    out.push({what:'placeholder "'+inp.placeholder.slice(0,24)+'"',kind:parseFloat(cs.fontSize)>=24?"large":"text",ink:dsInkRgba(getComputedStyle(inp,"::placeholder").color),box:{x:r.left-pr.left+pl,y:r.top-pr.top+r.height*0.25,w:tw,h:r.height*0.5}})});
  return out}
/* The parts' contrast on a capture (png, base64) taken with dsInkHide(true): for each part the worst pixel behind its box, the one nearest the
   ink (round L-dup: the darkest under dark ink, the lightest under light ink; a translucent ink composed over each pixel), and the ink's
   ratio on it; resolves {parts, fails, worst} (worst: the 5 lowest ratios). dsInkKey ranks the pixels (the lowest is the worst). */
function dsInkRatio(ink,c){var o=ink[3]<1?themeOver(ink,c):ink,a=themeLum(o),b=themeLum(c);return(Math.max(a,b)+0.05)/(Math.min(a,b)+0.05)}
function dsInkKey(ink,c){return dsInkRatio(ink,c)}
/* ----- round V7c: the rule per letter (30 §3.5, WCAG F83 "behind each letter"): in each letter at least 95 % of its stroke pixels at the
   threshold and none under 3:1 (icons and large words: 95 % at 3:1). The worst pixel stays the quick first pass: a part that passes it is
   done; a part that fails it is measured letter by letter ----- */
function dsLetterPass(rs,need){if(!rs||!rs.length)return true;var ok=0,lo=Infinity;rs.forEach(function(r){if(r>=need)ok++;if(r<lo)lo=r});return ok/rs.length>=0.95&&(need<=3||lo>=3)}
// Each letter's box of a text node (phone px), for the rule per letter
function dsLetterBoxes(n,pr){var out=[],t=n.nodeValue,k=pr.width/ph.offsetWidth;for(var i=0;i<t.length;i++){if(/\s/.test(t[i]))continue;var r=document.createRange();r.setStart(n,i);r.setEnd(n,i+1);var b=r.getBoundingClientRect();
    if(b.width>0.5&&b.height>0.5)out.push({ch:t[i],x:(b.left-pr.left)/k,y:(b.top-pr.top)/k,w:b.width/k,h:b.height/k})}return out}
// A letter's stroke pixels, drawn in its own font on a canvas at scale sc: [[x, y] in phone px] (ink coverage at least half)
function dsLetterStrokes(L,font,sc){sc=sc||2;var W=Math.ceil(L.w*sc)+2,H=Math.ceil(L.h*sc)+2,cv=document.createElement("canvas");cv.width=W;cv.height=H;var x=cv.getContext("2d");x.scale(sc,sc);x.font=font;x.textBaseline="alphabetic";   /* the canvas's own default fill: opaque black, the mask's ink */
  var m=x.measureText(L.ch),asc=m.actualBoundingBoxAscent||L.h*0.7,des=m.actualBoundingBoxDescent||0;x.fillText(L.ch,0,(L.h+asc-des)/2);var d=x.getImageData(0,0,W,H).data,out=[];
  for(var yy=0;yy<H;yy++)for(var xx=0;xx<W;xx++)if(d[(yy*W+xx)*4+3]>=128)out.push([L.x+xx/sc,L.y+yy/sc]);return out}
/* the glass pieces' letters on the phone now: every word whose nearest painted ground is the glass (--ts-glass-over: the material's class
   and the pieces that paint it), with its ink and its need */
function dsGlassColour(tok){var t=document.createElement("i");t.style.cssText="position:absolute;background:var("+(tok||"--ts-glass-over")+")";ph.appendChild(t);var c=getComputedStyle(t).backgroundColor;t.remove();return c}
function dsGroundOf(el){for(var e=el;e&&e!==ph;e=e.parentElement){var c=getComputedStyle(e).backgroundColor;if(dsInkRgba(c)[3]>0.02)return{el:e,c:c}}return null}
function dsGlassLetters(){var gc=dsGlassColour(),pr=ph.getBoundingClientRect(),tw=document.createTreeWalker(ph,NodeFilter.SHOW_TEXT),n,out=[];
  while((n=tw.nextNode())){if(!n.nodeValue.trim())continue;var el=n.parentElement;if(!el||el.closest("svg,style,script"))continue;var g=dsGroundOf(el);if(!g||g.c!==gc)continue;
    var r=el.getBoundingClientRect();if(!dsInkShown(el,r))continue;var cs=getComputedStyle(el),fs=parseFloat(cs.fontSize),big=fs>=24||fs>=18.66&&+cs.fontWeight>=700,font=cs.fontStyle+" "+cs.fontWeight+" "+cs.fontSize+" "+cs.fontFamily;
    dsLetterBoxes(n,pr).forEach(function(L){L.font=font;L.ink=dsInkRgba(cs.color);L.need=big?3:4.5;out.push(L)})}return out}
/* ----- the readability floor of the glass (round V7c; App › 1.2.1 Tokens › Glass's warning): the lowest linear opacity at which every letter
   on the glass passes the rule per letter, on V6's walls: the camera's picture (UI hidden) times 2.2 in linear light, clipped (sun: the white
   tiles at 255, the worst under light ink) and times 0.45 (shade: the worst under dark ink). Composed as Unity does, in linear light,
   analytically (no capture): the tint at the opacity over each stroke pixel's wall. The volume and the blur are not counted ----- */
function glassFloorCalc(wall,letters,tint,walls){var W=wall.width,H=wall.height,d=wall.data,tl=[0,1,2].map(function(i){return themeLin(tint[i])}),res={floor:0,wall:"",n:letters.length,unreached:false};
  var Ls=letters.map(function(L){var il=themeLum(L.ink),px=dsLetterStrokes(L,L.font).map(function(p){var x=Math.max(0,Math.min(W-1,Math.round(p[0]))),y=Math.max(0,Math.min(H-1,Math.round(p[1]))),i=(y*W+x)*4;return[themeLin(d[i]),themeLin(d[i+1]),themeLin(d[i+2])]});return{il:il,need:L.need,px:px}}).filter(function(x){return x.px.length>=3});
  (walls||[["sun",2.2],["shade",0.45]]).forEach(function(w){var pass=function(op){return Ls.every(function(L){return dsLetterPass(L.px.map(function(p){var c=[0,1,2].map(function(i){return op*tl[i]+(1-op)*Math.min(1,p[i]*w[1])}),
        ul=0.2126*c[0]+0.7152*c[1]+0.0722*c[2];return(Math.max(ul,L.il)+0.05)/(Math.min(ul,L.il)+0.05)}),L.need)})},lo=0,hi=1;
    if(!pass(1)){res.unreached=true;res.floor=1;res.wall=w[0];return}if(pass(0))return;for(var k=0;k<9;k++){var m=(lo+hi)/2;if(pass(m))hi=m;else lo=m}var f=Math.ceil(hi*100)/100;if(f>res.floor){res.floor=f;res.wall=w[0]}});
  if(!res.wall){res.wall="sun"}return res}
// Measure the floor of the style and mode the phone shows now (the camera's picture from screen/clip.js's frame, the letters on the glass)
function glassFloorMeasure(){var r=profileNow(),g=themeGlassAt(r.style,r.mode);if(!g)return Promise.resolve(null);var letters=dsGlassLetters();if(!letters.length)return Promise.resolve(null);
  return clipFrame({camera:true}).then(function(u){return new Promise(function(res){if(!u){res(null);return}var im=new Image();im.onload=function(){var cv=document.createElement("canvas");cv.width=im.width;cv.height=im.height;var x=cv.getContext("2d");x.drawImage(im,0,0);
    var f=glassFloorCalc(x.getImageData(0,0,im.width,im.height),letters,themeRgba(g.tint));f.style=r.style;f.mode=r.mode;ui.glassFloor=ui.glassFloor||{};ui.glassFloor[r.style+"|"+r.mode]=f;emit("glassFloor.measured",f);res(f)};im.src=u})})}
var GLASS_FLOOR_T=0;
function glassFloorSoon(){clearTimeout(GLASS_FLOOR_T);GLASS_FLOOR_T=setTimeout(function(){glassFloorMeasure().then(function(f){if(f&&typeof renderEditorLater==="function")renderEditorLater()})},700)}
/* every translucent ground right over the camera on the phone now (Main AR; a part that sits on another ground, the ✦ on the bar, is that
   ground's): the ones whose colour is not the glass token (one density: none) */
function glassLocalDensities(){var gc=dsGlassColour(),ab=dsGlassColour("--ts-action-button"),out=[],painted=function(e){for(var q=e.parentElement;q&&q!==ph;q=q.parentElement)if(dsInkRgba(getComputedStyle(q).backgroundColor)[3]>0.05)return true;return false};
  ph.querySelectorAll("*").forEach(function(e){if(e.closest(".scr,.ts-sheet,#world,svg"))return;var cs=getComputedStyle(e),c=dsInkRgba(cs.backgroundColor);if(c[3]<0.05||c[3]>0.99||painted(e)||cs.backgroundColor===ab)return;   /* the AI button: a control's own fill (V1c), not glass */
    var r=e.getBoundingClientRect();if(!dsInkShown(e,r)||r.width<8||r.height<8)return;if(cs.backgroundColor!==gc)out.push((String(e.className)||e.tagName).split(" ")[0]+" "+cs.backgroundColor)});return out}
AGSCENES.push({id:"ds_spec_d",where:"wall",label:"Design system · specimen d · a content page: the card page at Full (title, lede, quote, gallery, list, map) in the look the phone shows",
  q:T("nothing: opens the card page","nada: abre a página do cartão"),expect:T("The demo card at Full, its blocks in the current style and mode.","O cartão de demonstração em Inteiro, com os blocos no estilo e modo atuais."),setup:function(){},
  act:function(){kitSpecOpen("d");return gsWait(400).then(function(){var n=scr.querySelectorAll('[data-ref^="b:"]').length;return[ui.view==="democard"&&ui.stop==="full"&&n>0,"the card page at Full, "+n+" blocks",n]})}});
[["e","",""],["e_sun",1," · on the sunlit wall"],["e_shade",0," · on the shaded wall"]].forEach(function(v){AGSCENES.push({id:"ds_spec_"+v[0],where:"wall",label:"Design system · specimen e · the AR screen over the wall"+v[2]+": top row, AR panel, labels, Mini, bar; the glass's readability floor measured",
  q:T("nothing: opens the AR screen","nada: abre o ecrã de RA"),expect:T("Main AR with the AR panel open and the Mini; the glass one density; the floor measured (App › 1.2.1 Tokens › Glass).","O ecrã de RA com o painel aberto e o Mini; o vidro numa só densidade; o limite medido."),setup:function(){},
  act:function(){kitSpecOpen("e",v[1]===""?undefined:v[1]);return gsWait(900).then(glassFloorMeasure).then(function(f){var loc=glassLocalDensities();return[!!f&&!loc.length,f?"floor "+Math.round(f.floor*100)+" % ("+f.wall+" wall, "+f.n+" letters); local densities: "+(loc.length?loc.join(", "):"none"):"no glass letters measured",{floor:f,local:loc}]})}})});
function dsInkMeasure(b64,parts,b64ink){var ld=function(s){return new Promise(function(r){if(!s){r(null);return}var i=new Image();i.onload=function(){r(i)};i.src="data:image/png;base64,"+s})};
  return ld(b64ink).then(function(imk){return new Promise(function(res){var im=new Image();im.onload=function(){var cv=document.createElement("canvas");cv.width=im.width;cv.height=im.height;var x=cv.getContext("2d");x.drawImage(im,0,0);
    var pr=ph.getBoundingClientRect(),k=im.width/pr.width,d=x.getImageData(0,0,im.width,im.height).data,W=im.width,H=im.height,dk=null;
    if(imk){var cvk=document.createElement("canvas");cvk.width=W;cvk.height=H;var xk=cvk.getContext("2d");xk.drawImage(imk,0,0,W,H);dk=xk.getImageData(0,0,W,H).data}
    /* the rule per letter on one part: each letter's strokes (the capture with the ink against the one without: coverage at least half) */
    var perLetter=function(p,need){if(!dk||!p.letters||!p.letters.length)return null;var il=themeLum(p.ink),bad=0;p.letters.forEach(function(L){var rs=[],x0=Math.max(0,Math.floor(L.x*k)),y0=Math.max(0,Math.floor(L.y*k)),x1=Math.min(W,Math.ceil((L.x+L.w)*k)),y1=Math.min(H,Math.ceil((L.y+L.h)*k));
        for(var yy=y0;yy<y1;yy++)for(var xx=x0;xx<x1;xx++){var i=(yy*W+xx)*4,u=themeLum([d[i],d[i+1],d[i+2]]),f=themeLum([dk[i],dk[i+1],dk[i+2]]),dd=il-u;if(Math.abs(dd)<0.01||(f-u)/dd<0.5)continue;rs.push((Math.max(il,u)+0.05)/(Math.min(il,u)+0.05))}
        if(rs.length>=3&&!dsLetterPass(rs,need))bad++});return bad};
    /* round V1b: the box inset by 1 px (its rounding never reaches a neighbour's rim or ink), kept at least one pixel */
    var rows=(parts||dsInkParts()).map(function(p){var ins=p.box.w>3&&p.box.h>3?1:0,x0=Math.max(0,Math.floor((p.box.x+ins)*k)),y0=Math.max(0,Math.floor((p.box.y+ins)*k)),x1=Math.min(W,Math.ceil((p.box.x+p.box.w-ins)*k)),y1=Math.min(H,Math.ceil((p.box.y+p.box.h-ins)*k)),
        ink=p.ink,worst=null,kw=Infinity;
      for(var yy=y0;yy<y1;yy++)for(var xx=x0;xx<x1;xx++){var i=(yy*W+xx)*4,c=[d[i],d[i+1],d[i+2]],kc=dsInkKey(ink,c);if(kc<kw){kw=kc;worst=c}}
      if(!worst)return null;var inkW=ink[3]<1?themeOver(ink,worst):ink,ratio=dsInkRatio(ink,worst),need=p.kind==="text"?4.5:3,lb=ratio<need?perLetter(p,need):null;
      return{what:p.what,kind:p.kind,need:need,ratio:Math.round(ratio*100)/100,ink:inkW.slice(0,3),worst:worst,letters:lb===null?undefined:lb===0?"pass":lb+" failed"}}).filter(Boolean);
    res({parts:rows.length,fails:rows.filter(function(r){return r.ratio<r.need&&r.letters!=="pass"}),byLetter:rows.filter(function(r){return r.letters==="pass"}).length,worst:rows.slice().sort(function(a,b){return a.ratio/a.need-b.ratio/b.need}).slice(0,5)})};im.src="data:image/png;base64,"+b64})})}
AGSCENES.push({id:"ds_components",where:"wall",label:"Design system · the three label families (chrome, content on the wall, system notices) in the four looks, each pair apart in at least 2 of ground, face and shape",
  q:T("nothing: measures the search, On tap and the offline notice in each look","nada: mede a pesquisa, o toque e o aviso offline em cada aspeto"),
  expect:T("In every look the chrome is glass or plain, sans, a pill; the content serif or rounded, an arch or drawn; the notice an ink plate, sans, straight: every two at least 2 apart.","Em cada aspeto o cromado é vidro, sans, pílula; o conteúdo serifado ou arredondado, arco ou desenhado; o aviso uma placa escura, sans, reta: cada par difere em pelo menos 2."),
  setup:function(){},
  act:function(){var keep={theme:P.profile.theme,mode:P.profile.mode},res={},i=0,
      step=function(){if(i>=DS_LOOKS.length){P.profile.theme=keep.theme;P.profile.mode=keep.mode;emit("profileChanged","ds");renderAll(false);
          var bad=Object.keys(res).filter(function(k){var s=res[k].scores;return!s||s.chrome_content<2||s.chrome_system<2||s.content_system<2});
          return[!bad.length,bad.length?"the families are too alike in "+bad.join(", "):"every two families apart in at least 2, in the four looks",res]}
        var l=DS_LOOKS[i++];P.profile.theme=l[0];P.profile.mode=l[1];emit("profileChanged","ds");renderAll(false);
        return dsFamilies().then(function(o){res[l.join(" ")]=o;return step()})};
    return gsWait(200).then(step)}});
AGSCENES.push({id:"ds_flow",where:"wall",label:"Design system · the first flow in the current look: Start, Hello, Who's exploring, consent, the AR labels and pointers, On tap, the card",
  q:T("nothing: steps the flow, about 2 s a step","nada: percorre o fluxo, cerca de 2 s por passo"),
  expect:T("Each step shows in the current look, one focal point, at most one filled button; it ends on the Ribeira Palace's card.","Cada passo aparece no aspeto atual, um foco, no máximo um botão cheio; acaba na ficha do Paço da Ribeira."),
  setup:function(){},
  act:function(){var seen=[],hold=+(LAB.dsHold||1800),steps=DS_FLOW_STEPS,filled=function(){var acc=getComputedStyle(ph).getPropertyValue("--ts-accent").trim(),probe=document.createElement("i");probe.style.color=acc;ph.appendChild(probe);acc=getComputedStyle(probe).color;probe.remove();
        /* the view's saturated fills: a button whose own ground is the accent and that is really on top at its middle (not under a page) */
        return[].filter.call(ph.querySelectorAll(".ts-btn,.ts-ibtn__disc"),function(b){var r=b.getBoundingClientRect();if(!r.width||getComputedStyle(b).backgroundColor!==acc)return false;
          var t=document.elementFromPoint(r.left+r.width/2,r.top+r.height/2);return!!t&&(t===b||b.contains(t)||t.contains(b))}).length},
      mark=function(k){seen.push({step:k,view:ui.view,filled:filled()})},i=0,
      next=function(){if(i>=steps.length){var bad=seen.filter(function(s){return s.filled>1});return[!bad.length&&ui.stop!=="closed",bad.length?"more than one filled button on "+bad.map(function(s){return s.step}).join(", "):"the flow stepped to the card",seen]}
        var s=steps[i++];s[1]();return gsWait(hold).then(function(){mark(s[0]);return next()})};
    return next()}});
AGSCENES.push({id:"ds_cues",where:"wall",label:"Design system · the six UI cues (1.2.5): tap, open, found, reward, soft oops, page turn, each its sound and its haptic",
  q:T("nothing: plays each cue, a second apart","nada: toca cada sinal, um segundo de intervalo"),
  expect:T("Each cue plays its sound (Sounds On for the scene) and rings the phone where it would buzz (no ring for the soft oops: it has no haptic); the list says what each played.","Cada sinal toca o seu som (Sons ligados para a cena) e mostra o anel onde o telefone vibraria (sem anel no oops suave: não tem vibração); a lista diz o que cada um tocou."),
  setup:function(){},
  act:function(){var keep=D.app.cues.sound,seen=[],i=0;D.app.cues.sound=true;ui.fbLog=[];
    var step=function(){if(i>=UI_CUES.length){D.app.cues.sound=keep;var bad=seen.filter(function(s){var e=cueOf(s.cue);return!s.snd||(e.hap!=="none")!==!!s.hap});
        return[!bad.length,bad.length?"a cue played nothing: "+bad.map(function(s){return s.cue}).join(", "):"each cue played its sound and its haptic",seen]}
      var id=UI_CUES[i++];ui.fbLastAt=0;feedback(id);seen.push({cue:id,snd:ui.fbLast&&ui.fbLast.snd,hap:ui.fbLast&&ui.fbLast.hap,pattern:hapPattern(cueOf(id).hap),from:sndFrom(cueOf(id).snd)});return gsWait(900).then(step)};
    return gsWait(200).then(step)}});
AGSCENES.push({id:"ds_sun",where:"wall",label:"Design system · the wall outdoors: the camera light from a shaded wall to full sun, Bright light past its threshold (1.2.1)",
  q:T("nothing: turns the camera light up step by step, On tap open","nada: sobe a luz da câmara passo a passo, com o toque aberto"),
  expect:T("The wall darkens, then washes out to white; past the threshold the glass turns near solid and the labels' shadow stronger; the words stay readable throughout.","A parede escurece e depois fica branca; passado o limiar o vidro fica quase sólido e a sombra das etiquetas mais forte; as palavras ficam legíveis."),
  setup:function(){},
  act:function(){var seen=[],i=0,keep=LAB.camLight,vals=[0.15,0.5,0.75,0.85,1];if(LAB.wall!=="lisbon")setWall("lisbon");appTapDemo(0);
    var step=function(){if(i>=vals.length){LAB.camLight=keep;camLightPaint();var b=seen.filter(function(s){return(s.light>=+D.app.brightLight.threshold&&D.app.brightLight.mode!=="off")!==(s.state==="bright")});
        return[!b.length,b.length?"Bright light did not follow the threshold":"Bright light turned on past the threshold ("+D.app.brightLight.threshold+")",seen]}
      LAB.camLight=vals[i++];camLightPaint();return gsWait(600).then(function(){seen.push({light:LAB.camLight,state:sunNow(),cls:ph.classList.contains("ts-sun-bright")});return step()})};
    return gsWait(400).then(step)}});
/* the approval sheet's rows: each value marked with the sheet's approval (or awaiting, L1c's own), its value in the four looks */
function dsApprovalRows(){var mark=/L1c approval sheet/,rows=[],seen={},R=DS_LOOKS.map(function(l){return themeResolve(l[1],Object.assign({},themePicks(),{style:themeStyleOf(l[0])}))}),
    put=function(t,where,state){if(seen[t.name+state])return;seen[t.name+state]=1;rows.push({name:t.name,where:where,state:state,values:R.map(function(r){return String(r[t.name]===undefined?t.value:r[t.name])})})},
    walk=function(set,where){if(!set)return;THEME_KINDS.forEach(function(k){(set[k]||[]).forEach(function(t){if(mark.test(String(t.proposed)))put(t,where,"approved");else if(t.awaiting&&/L1c/.test(t.note||""))put(t,where,"awaiting")})})};
  walk(D.theme.shared,"theme");walk(D.theme.card,"card");D.theme.modes.forEach(function(m){walk(m.tokens,"theme · "+m.key)});
  D.theme.knobs.forEach(function(o){var w=o.knob+" · "+o.option+(o.style?" ("+o.style+")":"");if(mark.test(String(o.proposed)))rows.push({name:"option "+w,where:"knob",state:"approved",values:[o.note||""]});walk(o.shared,w);(o.modes||[]).forEach(function(m){walk(m.tokens,w+" · "+m.key)})});
  Object.keys(THEME_FONTS).forEach(function(k){if(mark.test(String(THEME_FONTS[k].proposed)))rows.push({name:"face "+k,where:"fonts",state:"approved",values:[THEME_FONTS[k].file]})});
  return rows}
AGSCENES.push({id:"ds_approve",where:"wall",label:"Design system · the approval sheet: the L1b tokens, knob options and faces (Fredoka, the Fraunces display cuts, the system notice), approved, with their values; L1c's additions awaiting",
  q:T("nothing: lists every value on the sheet","nada: lista cada valor da folha"),
  expect:T("Every L1b value approved, each with its value in Premium and Playful, light and dark; L1c's own additions (the tilt per kind, the panel title, the picture, the main disc, the focus ring, Bright light) awaiting.","Cada valor de L1b aprovado, com o seu valor em Premium e Playful, claro e escuro; as adições de L1c à espera."),
  setup:function(){},
  act:function(){var r=dsApprovalRows(),ap=r.filter(function(x){return x.state==="approved"}),aw=r.filter(function(x){return x.state==="awaiting"});
    return Promise.resolve([ap.length>0,ap.length+" values approved on the sheet, "+aw.length+" of L1c awaiting",r])}});
AGSCENES.push({id:"ds_frameguard",where:"wall",label:"Design system · the frame guard (1.2.5): a slow phone faked (frames of 50 ms), the loops step down, least important first; fast again, they come back",
  q:T("nothing: opens the Balloon bunch (its bob), fakes 50 ms frames until On tap's idle drops to Calm, then 16 ms frames until all come back","nada: abre os balões (a oscilar), finge imagens de 50 ms até a oscilação passar a Calma, e depois 16 ms até tudo voltar"),
  expect:T("Every 2 s over budget one loop steps down: Wall Life first, then the markers, then On tap's bob (half its travel); 10 s under budget and every loop is back.","A cada 2 s acima do orçamento um ciclo desce: primeiro a vida da parede, depois os marcadores, depois a oscilação do toque (metade); 10 s abaixo e tudo volta."),
  setup:function(){otsSetup();P.profile.theme="playful";emit("profileChanged","theme");otsCell("D.app.onTap.recipe","balloon");appTapDemo(0)},
  act:function(){var d={steps:[]},t0=Date.now();LAB.frameMs=50;effectGuardTick();
    return twUntil(function(){d.steps.push(EFFECT_GUARD.steps);return EFFECT_GUARD.steps>=3},9000).then(function(r){d.slow=ui.tap&&ui.tap.idle&&ui.tap.idle.form;d.slowS=Math.round((Date.now()-t0)/100)/10;LAB.frameMs=16;t0=Date.now();
      return twUntil(function(){return EFFECT_GUARD.steps===0},12000)}).then(function(r){d.back=ui.tap&&ui.tap.idle&&ui.tap.idle.form;d.backS=Math.round((Date.now()-t0)/100)/10;LAB.frameMs=null;
      var ok=d.slow==="calm"&&d.back==="full";P.profile.theme="premium";emit("profileChanged","theme");return otsEnd([ok,"50 ms frames: 3 steps in "+d.slowS+" s, the bob "+d.slow+"; 16 ms frames: back in "+d.backS+" s, the bob "+d.back,d])})}});
/* the specimens (V7b, the developer presses them from the console as test15z does): each opens its specimen screen and counts its variants
   drawn and the ones not offered (each with its reason); the contrast of every variant is test15z's [variants] (dsInkParts on each cell) */
KIT_SPECS.filter(function(x){return!/[de]/.test(x[0])}).forEach(function(x){AGSCENES.push({id:"ds_spec_"+x[0],where:"wall",label:"Design system · specimen "+x[0]+" · "+x[1].toLowerCase()+": every kind × state × context of its families, in the look the phone shows",
  q:T("nothing: opens the specimen","nada: abre o espécime"),
  expect:T("Every variant drawn under its state's name; a variant that does not exist is a dash with its reason; app chrome over a camera picture.","Cada variante desenhada sob o nome do seu estado; uma variante que não existe é um traço com a razão; o cromo da app sobre uma imagem da câmara."),
  setup:function(){},
  act:function(){goScreen(KIT_VIEW[x[0]],{stop:"full",draw:true});var c=ph.querySelectorAll("[data-var]"),na=ph.querySelectorAll("[data-var] .ts-kit__na,.ts-kit__vnone");
    return gsWait(300).then(function(){return[c.length>0,c.length+" variants on specimen "+x[0]+", "+na.length+" not offered",[].map.call(c,function(e){return e.dataset.var})]})}})});
