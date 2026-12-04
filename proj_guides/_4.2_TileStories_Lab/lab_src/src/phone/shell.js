/* The phone: renderPhone, the screens' top bar, the demo screen, show and the phone's own taps. */
/* ---------- phone ---------- */
var scr=document.getElementById("scr"),ph=document.getElementById("ph"),hint=document.getElementById("hint"),fit=document.getElementById("fit");
/* a page's top bar: the top bar component (components/surfaces.js), its back to the card and the breadcrumb (the point › its section ›
   the page); a module may answer another (card/chrome.js: the breadcrumb Off) */
function topbar(crumb){var ans=firstAnswer("topbar.answer",crumb);if(ans!==undefined)return ans;
  /* round V1d: pre: the card's Screen ‖ Wall toggle (icons) where the card offers it on its pages (a wall tour playing in the card) */
  return compHtml("topBar",{lead:"back",trail:"none",form:"compact",crumb:esc(L(D.poi.hero.title))+' &#8250; '+crumb,pre:cardWhereHtml("screen",true),go:{lead:"main"},aria:{lead:TXT("page_back")}})}
function layerHead(t,s){return '<div class="layerhead">'+t+'<small>'+s+'</small></div>'}
function demoScreen(){var h=topbar("<b>"+esc(L(UI.demo))+"</b>")+'<div class="pg">';
  h+=layerHead("Motion","Each motion on real parts. Motion Family: <b>"+esc((effectLook(D.blocks.family)||{}).name)+"</b> · Replay: <b>"+(D.blocks.replay==="every"?"Every Pass":"Once")+"</b>.");
  Object.keys(TYPES).forEach(function(t){effectLooks(t).forEach(function(m){h+=motionDemo(m)})});
  h+=layerHead("Interaction","Try each one: tap, hold, drag, swipe, scroll, tilt.");D.blocks.inter.forEach(function(x){h+=interDemo(x)});
  h+=layerHead("Effects","Edges, line dividers, light and moving effects (the Look Kit).");["edge","line","light","moving"].forEach(function(k){effectLooks(k).forEach(function(f){h+=effectDemo(f)})});
  h+=layerHead("Elements","Each element in each of its styles. ★ = the default a new row gets.");
  KINDS.forEach(function(K){(D.blocks.styles[K.k]||[]).forEach(function(st){h+='<div class="item" data-ref="s:'+st.id+'"><span class="tag">'+esc(K.n)+' · <b>'+esc(st.name)+(st.def?" ★":"")+'</b></span><div class="blk">'+renderEl(K.k,st,{},0)+'</div></div>'})});
  h+=layerHead("Patterns","Groups of elements with their styles; a marker fills the content.");
  D.blocks.patterns.forEach(function(p){h+='<div class="item" data-ref="p:'+p.id+'"><span class="tag">Pattern · <b>'+esc(p.name)+'</b></span><div class="blk">'+p.rows.map(function(r,i){return layoutRowHtml(r,i,null)}).join("")+'</div></div>'});
  return pipe("demoScreen.html",h+'</div>');}
screenDef("demo",{name:"The demo (Blocks)",draw:demoScreen});
/* ----- the focus ring's halo (Focus ring = Halo, call 29; Unity: a second outline element on the focused control, or a sprite) -----
   One element (.ts-focushalo, core/base.css) in the root that draws the control (the phone, an Editor preview): over the control the keyboard or switch control
   focuses, its box the control's grown by the ring (the outline's offset + width), so its soft shadow lies outside the ring, never in
   the gap; it follows the control each frame (a scroll, a move) and goes with the focus. None while --ts-tint-focus-halo is 0 (Accent) */
var FOCUS_HALO={el:null,on:null,raf:0};
// The halo's tint on a control ("" or "0": no halo)
function focusHaloTint(c){var t=getComputedStyle(c).getPropertyValue("--ts-tint-focus-halo").trim();return t&&t!=="0"?t:""}
// Put the halo over the focused control: its box in the host's own px (the Lab scales the phone), its corners the ring's
function focusHaloPlace(){var c=FOCUS_HALO.on,h=FOCUS_HALO.el;if(!c||!h||!c.isConnected||!focusHaloTint(c)){focusHaloOff();return}
  var host=h.offsetParent||h.parentNode,hr=host.getBoundingClientRect(),k=hr.width/host.offsetWidth||1,r=c.getBoundingClientRect(),cs=getComputedStyle(c),
    g=(parseFloat(cs.outlineOffset)||0)+(parseFloat(cs.outlineWidth)||0),px=function(v){return v+"px"},
    corner=function(v){return/%$/.test(v)?v:parseFloat(v)>0?px(parseFloat(v)+g):"0"};
  h.style.left=px((r.left-hr.left)/k-host.clientLeft-g);h.style.top=px((r.top-hr.top)/k-host.clientTop-g);
  h.style.width=px(r.width/k+2*g);h.style.height=px(r.height/k+2*g);
  h.style.borderRadius=[cs.borderTopLeftRadius,cs.borderTopRightRadius,cs.borderBottomRightRadius,cs.borderBottomLeftRadius].map(corner).join(" ");
  FOCUS_HALO.raf=requestAnimationFrame(focusHaloPlace)}
// Take the halo away (the focus left, the control went, the option is Accent)
function focusHaloOff(){cancelAnimationFrame(FOCUS_HALO.raf);if(FOCUS_HALO.el)FOCUS_HALO.el.remove();FOCUS_HALO.el=FOCUS_HALO.on=null}
document.addEventListener("focusin",function(e){var c=e.target,root=c&&c.closest&&c.closest(".ts-app");focusHaloOff();
  if(!root||!c.matches("button,select,input,textarea,summary")||!c.matches(":focus-visible")||!focusHaloTint(c))return;
  var h=document.createElement("div");h.className="ts-focushalo";h.setAttribute("aria-hidden","true");root.appendChild(h);FOCUS_HALO.el=h;FOCUS_HALO.on=c;focusHaloPlace()});
document.addEventListener("focusout",function(e){if(e.target===FOCUS_HALO.on)focusHaloOff()});
/* the phone: the features before (latest first) and after (in module order), sharing the call's notes cx */
function renderPhone(keep){if(noDraw)return;var cx={};emitLatestFirst("renderPhone.before",keep,cx);var top=keep?scr.scrollTop:0;deviceFrame();
  themeMark(ph);
  scr.innerHTML=screenHtml();
  document.getElementById("ptool").innerHTML=ptool();
  var nb=document.getElementById("navbar");nb.innerHTML=navbar();nb.className=navBarCls();nb.style.display=ui.view==="main"?"":"none";
  hint.style.display=ui.view==="main"?"":"none";hint.firstChild.textContent="The card · "+L(D.poi.hero.title);
  splitPieces();scr.scrollTop=top;observe();initTransitions();initBoxes();onScroll(scr);applyFocus();
  emit("renderPhone.after",keep,cx)}
function applyFocus(){var on=LAB.focusOn&&ui.view==="demo"&&LAB.focusRef;scr.classList.toggle("focusing",!!on);
  scr.querySelectorAll(".item.focus").forEach(function(x){x.classList.remove("focus")});if(on){var el=scr.querySelector('[data-ref="'+LAB.focusRef+'"]');if(el)el.classList.add("focus")}}
function flashRef(ref){if(noDraw)return;var el=scr.querySelector('[data-ref="'+ref+'"]');if(!el)return;var y=el.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-70;
  scr.scrollTo({top:Math.max(0,y),behavior:scrollBehavior()});if(ui.view!=="demo"){el.classList.remove("flash");void el.offsetWidth;el.classList.add("flash")}}
function show(view,ref){if(noDraw){goScreen(view);return}if(ref&&view==="demo")LAB.focusRef=ref;if(ui.view!==view)goScreen(view,{draw:true});else applyFocus();if(ref)setTimeout(function(){flashRef(ref)},40)}
/* replay: jump back without a transition, then play forward */
function replayIn(root){var els=root.querySelectorAll(".mv");els.forEach(function(el){el.style.transition="none";el.classList.remove("in")});void root.offsetWidth;
  requestAnimationFrame(function(){els.forEach(function(el){el.style.transition=""});requestAnimationFrame(function(){els.forEach(function(el){el.classList.add("in")})})})}
/* the preview bar's Focus (docked above the phone, outside it) */
document.addEventListener("click",function(e){var pt=e.target.closest&&e.target.closest('#ptool [data-pt="focusOn"]');if(pt){e.stopPropagation();LAB.focusOn=!LAB.focusOn;renderAll(true)}},true);
ph.addEventListener("click",function(e){var t=e.target;
  /* a tap inside an embedded block (call 68) stays in it: never its host's page (H1: the host opens from its Open Row only) */
  var g=t.closest("[data-go]"),nest=t.closest("[data-nest]");if(g&&!t.closest(".kq,[data-hspot]")&&!nestKeeps(t,g)){goScreen(g.dataset.go,{draw:true});return}
  /* Expand here: the block unfolds, its Open Row says See less and its chevron turns (M2) */
  var ex=t.closest("[data-expand]");if(ex&&!nestKeeps(t,ex)){var on=ex.classList.toggle("opened"),ow=ex.querySelector(".ts-openrow--expand .ts-openrow__words"),it=ex.closest("[data-ref^='b:']");if(ow)ow.textContent=TXT(on?"open_row_collapse":"open_row_expand");ex.setAttribute("aria-expanded",String(on));
    /* the trace (M2, P6.3): the block stays open this visit, drawn again so */
    if(it)(ui.opened=ui.opened||{})[it.dataset.ref.slice(2)]=on;return}
  var fl=t.closest("[data-flip]");if(fl){var fon=fl.classList.toggle("on");fl.classList.toggle("back",!fon);fl.setAttribute("aria-pressed",String(fon));return}
  if(t.closest("[data-aplay],[data-aspeed],[data-achap]")&&audioTap(t))return;
  var an=t.closest('[data-anim="tap"]');if(an){an.classList.remove("play");void an.offsetWidth;an.classList.add("play");return}
  var dr=t.closest("[data-door]");if(dr){var op=dr.dataset.open!=="1";dr.dataset.open=op?"1":"0";dr.querySelector(".l").style.transform=op?"rotateY(-75deg)":"";dr.querySelector(".r").style.transform=op?"rotateY(75deg)":"";return}
  var hsp=t.closest("[data-hspot]");if(hsp){hotspotTap(hsp);return}
  var ch=t.closest("[data-c]");if(ch){var box=ch.closest("[data-choice]");box.querySelectorAll("[data-c]").forEach(function(x){x.setAttribute("aria-pressed",String(x===ch))});box.querySelector("p").textContent=L(ch.dataset.c==="0"?T("Manuel I moved the court to the river around 1500.","D. Manuel I mudou a corte para o rio por volta de 1500."):T("The royal library held some 70,000 books, lost in 1755.","A biblioteca real guardava cerca de 70 000 livros, perdidos em 1755."));return}
  var tb=t.closest("[data-turn]");if(tb){var tv=tb.parentNode.previousElementSibling;if(tv&&tv.classList.contains("trv"))turn(tv,+tb.dataset.turn);return}
  var rp=t.closest("[data-reveal-play]");if(rp){var row=rp.closest(".fx").querySelector(".tilerow"),ts=row.querySelectorAll(".t");ts.forEach(function(x){x.style.transition="none"});row.classList.add("hidden");void row.offsetWidth;
    requestAnimationFrame(function(){ts.forEach(function(x){x.style.transition=""});requestAnimationFrame(function(){row.classList.remove("hidden")})});return}
  var p=t.closest("[data-play]");if(p){var m=effectLook(p.dataset.play),bx=p.closest(".mdemo");
    if(m.type==="entrance")replayIn(bx);else if(m.type==="transition")turn(bx.querySelector(".trv"),1);
    else if(m.type==="scroll"){var mb=bx.querySelector(".mbox");mb.scrollTop=0;setTimeout(function(){mb.scrollTo({top:mb.scrollHeight,behavior:"smooth"})},60)}
    else if(m.type==="imported"){var a2=bx.querySelector("[data-anim]");if(a2){a2.classList.remove("play","loop");a2.querySelectorAll(".draw").forEach(function(d){d.style.strokeDashoffset=""});void a2.offsetWidth;a2.classList.add("play")}var d2=bx.querySelector("[data-door]");if(d2)d2.click()}
    else{var em=bx.querySelector("[data-em]");em.style.animation="none";void em.offsetWidth;em.style.animation=""}}});
document.getElementById("replay").addEventListener("click",function(){scr.scrollTop=0;renderPhone(false);if(LAB.focusRef&&ui.view==="demo")setTimeout(function(){flashRef(LAB.focusRef)},60)});
