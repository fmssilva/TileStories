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
function dsInkParts(){dsInkFlat(true);var out=[],pr=ph.getBoundingClientRect(),tw=document.createTreeWalker(ph,NodeFilter.SHOW_TEXT),n,box=function(r){return{x:r.left-pr.left,y:r.top-pr.top,w:r.width,h:r.height}};
  /* round V1b: each line's own box (a wrapped, centred text's union box reached past its round balloon onto the outline: 1.00:1) */
  while((n=tw.nextNode())){if(!n.nodeValue.trim())continue;var el=n.parentElement;if(!el||el.closest("svg,style,script,.tap-morph,.hapring"))continue;var rg=document.createRange();rg.selectNodeContents(n);
    var cs=getComputedStyle(el),fs=parseFloat(cs.fontSize),big=fs>=24||fs>=18.66&&+cs.fontWeight>=700;
    [].forEach.call(rg.getClientRects(),function(lr){var r=dsInkClip(el,lr);if(!r||r.width<2||!dsInkShown(el,r))return;
      out.push({what:(el.className&&String(el.className).split(" ")[0]||el.tagName.toLowerCase())+' "'+n.nodeValue.trim().slice(0,28)+'"',kind:big?"large":"text",ink:dsInkRgba(cs.color),box:box(r)})})}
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
function dsInkMeasure(b64,parts){return new Promise(function(res){var im=new Image();im.onload=function(){var cv=document.createElement("canvas");cv.width=im.width;cv.height=im.height;var x=cv.getContext("2d");x.drawImage(im,0,0);
    var pr=ph.getBoundingClientRect(),k=im.width/pr.width,d=x.getImageData(0,0,im.width,im.height).data,W=im.width,H=im.height;
    /* round V1b: the box inset by 1 px (its rounding never reaches a neighbour's rim or ink), kept at least one pixel */
    var rows=(parts||dsInkParts()).map(function(p){var ins=p.box.w>3&&p.box.h>3?1:0,x0=Math.max(0,Math.floor((p.box.x+ins)*k)),y0=Math.max(0,Math.floor((p.box.y+ins)*k)),x1=Math.min(W,Math.ceil((p.box.x+p.box.w-ins)*k)),y1=Math.min(H,Math.ceil((p.box.y+p.box.h-ins)*k)),
        ink=p.ink,worst=null,kw=Infinity;
      for(var yy=y0;yy<y1;yy++)for(var xx=x0;xx<x1;xx++){var i=(yy*W+xx)*4,c=[d[i],d[i+1],d[i+2]],kc=dsInkKey(ink,c);if(kc<kw){kw=kc;worst=c}}
      if(!worst)return null;var inkW=ink[3]<1?themeOver(ink,worst):ink,ratio=dsInkRatio(ink,worst),need=p.kind==="text"?4.5:3;
      return{what:p.what,kind:p.kind,need:need,ratio:Math.round(ratio*100)/100,ink:inkW.slice(0,3),worst:worst}}).filter(Boolean);
    res({parts:rows.length,fails:rows.filter(function(r){return r.ratio<r.need}),worst:rows.slice().sort(function(a,b){return a.ratio/a.need-b.ratio/b.need}).slice(0,5)})};im.src="data:image/png;base64,"+b64})}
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
KIT_SPECS.forEach(function(x){AGSCENES.push({id:"ds_spec_"+x[0],where:"wall",label:"Design system · specimen "+x[0]+" · "+x[1].toLowerCase()+": every kind × state × context of its families, in the look the phone shows",
  q:T("nothing: opens the specimen","nada: abre o espécime"),
  expect:T("Every variant drawn under its state's name; a variant that does not exist is a dash with its reason; app chrome over a camera picture.","Cada variante desenhada sob o nome do seu estado; uma variante que não existe é um traço com a razão; o cromo da app sobre uma imagem da câmara."),
  setup:function(){},
  act:function(){goScreen(KIT_VIEW[x[0]],{stop:"full",draw:true});var c=ph.querySelectorAll("[data-var]"),na=ph.querySelectorAll("[data-var] .ts-kit__na,.ts-kit__vnone");
    return gsWait(300).then(function(){return[c.length>0,c.length+" variants on specimen "+x[0]+", "+na.length+" not offered",[].map.call(c,function(e){return e.dataset.var})]})}})});
