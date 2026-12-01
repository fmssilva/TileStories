/* The design direction's console scenes (round L1b, Lab only; App › 1.2): pressed by hand from Ask Azu's console and by tests/test15k.
   - ds_flow: steps the first flow in the look the phone shows now (Start, Hello, Who's exploring, the consent, the AR screen's labels and
     pointers, On tap on the Ribeira Palace, the card), each step held long enough to see, ending on the card.
   - ds_components: the three label families in the four looks (Premium / Playful x light / dark): app chrome (the search), content on the
     wall (On tap's tag, a place's name), system notices (offline); each sorted by ground, face and shape from what the phone draws, and every
     two families told apart in at least 2 of the 3 (the families rule). */
/* one part's family signs, read from what is drawn: ground (glass, paper, ink, picture), face (serif, rounded, sans), shape (pill, rect,
   arch, scallop, cartouche, drawn) */
function dsSigns(el,textEl){if(!el)return null;var cs=getComputedStyle(el),bg=themeRgbaCss(cs.backgroundColor),r=el.getBoundingClientRect(),dark=themeMode()==="dark",
    blur=cs.backdropFilter&&cs.backdropFilter!=="none"&&!/blur\(0px\)/.test(cs.backdropFilter),ground;
  if(el.querySelector(".tap-bleed"))ground="picture";
  else if(blur||bg[3]<0.95&&!el.classList.contains("ts-drawn--on"))ground="glass";
  else{var L=themeLum(el.classList.contains("ts-drawn--on")?themeRgbaCss(cs.getPropertyValue("--ts-app-glass")):bg);ground=(dark?L>0.5:L<0.12)?"ink":"paper"}
  var ff=getComputedStyle(textEl||el).fontFamily,face=/Fraunces/.test(ff.split(",")[0])?"serif":/Fredoka/.test(ff.split(",")[0])?"rounded":"sans";
  var shape=el.classList.contains("ts-drawn--on")?"drawn":el.dataset.motif&&el.dataset.motif!=="soft"&&el.style.clipPath?el.dataset.motif:parseFloat(cs.borderTopLeftRadius)>=r.height/2-1?"pill":"rect";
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
var DS_LOOKS=[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]];
AGSCENES.push({id:"ds_components",where:"wall",label:"Design system · the three label families (chrome, content on the wall, system notices) in the four looks, each pair apart in at least 2 of ground, face and shape",
  q:T("nothing: measures the search, On tap and the offline notice in each look","nada: mede a pesquisa, o toque e o aviso offline em cada aspeto"),
  expect:T("In every look the chrome is glass or plain, sans, a pill; the content serif or rounded, an arch or drawn; the notice an ink plate, sans, straight: every two at least 2 apart.","Em cada aspeto o cromado é vidro, sans, pílula; o conteúdo serifado ou arredondado, arco ou desenhado; o aviso uma placa escura, sans, reta: cada par difere em pelo menos 2."),
  setup:function(){},
  act:function(){var keep={style:P.profile.style,mode:P.profile.mode},res={},i=0,
      step=function(){if(i>=DS_LOOKS.length){P.profile.style=keep.style;P.profile.mode=keep.mode;emit("profileChanged","ds");renderAll(false);
          var bad=Object.keys(res).filter(function(k){var s=res[k].scores;return!s||s.chrome_content<2||s.chrome_system<2||s.content_system<2});
          return[!bad.length,bad.length?"the families are too alike in "+bad.join(", "):"every two families apart in at least 2, in the four looks",res]}
        var l=DS_LOOKS[i++];P.profile.style=l[0];P.profile.mode=l[1];emit("profileChanged","ds");renderAll(false);
        return dsFamilies().then(function(o){res[l.join(" ")]=o;return step()})};
    return gsWait(200).then(step)}});
AGSCENES.push({id:"ds_flow",where:"wall",label:"Design system · the first flow in the current look: Start, Hello, Who's exploring, consent, the AR labels and pointers, On tap, the card",
  q:T("nothing: steps the flow, about 2 s a step","nada: percorre o fluxo, cerca de 2 s por passo"),
  expect:T("Each step shows in the current look, one focal point, at most one filled button; it ends on the Ribeira Palace's card.","Cada passo aparece no aspeto atual, um foco, no máximo um botão cheio; acaba na ficha do Paço da Ribeira."),
  setup:function(){},
  act:function(){var seen=[],hold=+(LAB.dsHold||1800),filled=function(){var acc=getComputedStyle(ph).getPropertyValue("--ts-accent").trim(),probe=document.createElement("i");probe.style.color=acc;ph.appendChild(probe);acc=getComputedStyle(probe).color;probe.remove();
        /* the view's saturated fills: a button whose own ground is the accent and that is really on top at its middle (not under a page) */
        return[].filter.call(ph.querySelectorAll(".ts-btn,.ts-ibtn__disc"),function(b){var r=b.getBoundingClientRect();if(!r.width||getComputedStyle(b).backgroundColor!==acc)return false;
          var t=document.elementFromPoint(r.left+r.width/2,r.top+r.height/2);return!!t&&(t===b||b.contains(t)||t.contains(b))}).length},
      mark=function(k){seen.push({step:k,view:ui.view,filled:filled()})},
      steps=[["start",function(){startShow(null,true)}],["hello",function(){gdPagesPreview("pg_hello")}],["choose",function(){D.app.onboarding.askAudience="start";gdPagesPreview("pg_choose")}],
        ["consent",function(){if(G.gd.pages)gdPagesEnd("ds_flow",false);if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);fbConsentShow()}],
        ["labels",function(){ui.fbx.consent=false;fbConsentDraw();appTapDemo(0);tapClose();renderPhone(false)}],["ontap",function(){appTapDemo(0)}],["card",function(){tapAct("card")}]],i=0,
      next=function(){if(i>=steps.length){var bad=seen.filter(function(s){return s.filled>1});return[!bad.length&&ui.stop!=="closed",bad.length?"more than one filled button on "+bad.map(function(s){return s.step}).join(", "):"the flow stepped to the card",seen]}
        var s=steps[i++];s[1]();return gsWait(hold).then(function(){mark(s[0]);return next()})};
    return next()}});
