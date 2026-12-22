/* U-WC2-STUDY (page only, never src): the world container v2 mockups, injected over the Lab's own wall (camera + world + markers).
   Every piece is an App tab part by name (compHtml: panel, iconButton, button, message, edge, chip, slider, segmented, switch) on the
   theme's tokens; a part the kit lacks is drawn on tokens and tagged «kit novo» on the page (wc2-snap*: SnapAid outline + arrow,
   wc2-ring: the 3D ring, wc2-trail: the flight trail). No look literal: every colour is a var(--ts-*). */
(function(){if(window.WC2)return;var X=window.WC2={};
var A=function(f){return"assets/"+f};
/* the decided accent (AT-253): the Lab's Playful still has its old marigold accent; the mockup takes Premium light's blue for Playful light and AT-253's sky blue for Playful dark */
X.accPL=getComputedStyle(ph).getPropertyValue("--ts-accent").trim();X.accOnPL=getComputedStyle(ph).getPropertyValue("--ts-on-accent").trim();
X.accent=function(k){var d=ph.querySelector("#wc2");if(!d||k.charAt(0)!=="y")return;d.style.setProperty("--ts-accent",k==="yd"?"#93B5EE":X.accPL);d.style.setProperty("--ts-on-accent",k==="yd"?"#14213D":X.accOnPL)};
var PIC={proc:A("paco_before_1755.jpg"),sq:A("lebas_1757_patriarchal_square.jpg"),tw:A("lebas_1757_patriarchal_tower.jpg"),g1:A("paco_gallery_1.jpg"),
  g2:A("paco_gallery_2.jpg"),g3:A("paco_gallery_3.jpg"),hero:A("paco_hero.jpg"),arch:A("azulejo_arch_still.png"),pano:A("media/tiled_room_360.jpg"),
  ruins:A("media/s11_s3_lebas_ruins.jpg"),today:A("scene_today_still.jpg"),rebuild:A("scene_rebuild1758_still.jpg"),azu:A("wc2_azu.png")};X.PIC=PIC;
var css=document.createElement("style");css.textContent=[
'#wc2{position:absolute;inset:0;z-index:60;pointer-events:none;font-family:var(--ts-font-body);color:var(--ts-ink)}',
'#wc2 *{box-sizing:border-box}',
'.wc2-abs{position:absolute}',
'.wc2-hide{display:none!important}','.wc2-vh{visibility:hidden!important}',
/* head: one glass bar (the item page's head, md-13): ✕ · title + line · on-the-wall disc · ‹ */
'.wc2-head{left:10px;right:10px;top:10px}.wc2-head .ts-panel{border-radius:var(--ts-radius-xl)}',
'.wc2-head__row{display:flex;align-items:center;gap:var(--ts-space-2);padding:6px 8px}',
'.wc2-head__t{flex:1;min-width:0;display:flex;flex-direction:column;line-height:1.15}',
'.wc2-head__t b{font-family:var(--ts-font-display);font-size:19px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}',
'.wc2-head__t small{font-size:13px;color:var(--ts-ink-2)}.wc2-head__t small i{font-style:normal;color:var(--ts-accent-text)}',
/* the piece on the tiles: a picture in the Media frame's radius, its wall shadow */
'.wc2-piece{border-radius:var(--ts-radius-s);background-size:cover;background-position:center;box-shadow:var(--ts-elevation-2)}',
'.wc2-piece--see{opacity:.55}',
/* chosen frame (TsShowFrame): the four gold corners */
'.wc2-corner{position:absolute;width:22px;height:22px;border:3px solid var(--ts-wall-mark);filter:drop-shadow(0 0 4px var(--ts-wall-mark))}',
'.wc2-corner--tl{left:-6px;top:-6px;border-right:0;border-bottom:0;border-top-left-radius:6px}.wc2-corner--tr{right:-6px;top:-6px;border-left:0;border-bottom:0;border-top-right-radius:6px}',
'.wc2-corner--bl{left:-6px;bottom:-6px;border-right:0;border-top:0;border-bottom-left-radius:6px}.wc2-corner--br{right:-6px;bottom:-6px;border-left:0;border-top:0;border-bottom-right-radius:6px}',
/* kit novo · SnapAid: the spot's dashed outline + the arrow from the piece to the spot */
'.wc2-snap{position:absolute;border:2.5px dashed var(--ts-wall-mark);border-radius:var(--ts-radius-s);box-shadow:0 0 0 1px var(--ts-text-halo),0 0 14px color-mix(in srgb,var(--ts-wall-mark) 45%,transparent)}',
'.wc2-snap--accent{border-color:var(--ts-accent);box-shadow:0 0 0 1px var(--ts-text-halo)}',
'.wc2-snap--flash{border-style:solid;background:color-mix(in srgb,var(--ts-wall-mark) 30%,transparent)}',
'.wc2-svg{position:absolute;inset:0;width:100%;height:100%;overflow:visible}',
'.wc2-svg .halo{fill:none;stroke:var(--ts-text-halo);stroke-width:7;stroke-linecap:round}',
'.wc2-svg .ink{fill:none;stroke:var(--ts-wall-mark);stroke-width:3.5;stroke-linecap:round;stroke-dasharray:1 9}',
'.wc2-svg .ink--solid{stroke-dasharray:none}.wc2-svg .head{fill:var(--ts-wall-mark);stroke:var(--ts-text-halo);stroke-width:1.5}',
'.wc2-svg .acc{stroke:var(--ts-accent)}.wc2-svg .head.acc{fill:var(--ts-accent)}',
/* kit novo · the 3D ring under a floating model */
'.wc2-ring{position:absolute;border-radius:50%;border:2px dashed var(--ts-on-scrim);box-shadow:0 0 0 1px color-mix(in srgb,var(--ts-ink) 35%,transparent);background:radial-gradient(closest-side,color-mix(in srgb,var(--ts-ink) 40%,transparent),transparent)}',
/* kit novo · the flight trail (WorldFlyRule's rasto): three ghosts of the piece */
'.wc2-ghost{position:absolute;border-radius:var(--ts-radius-s);background-size:cover;background-position:center}',
/* the item's commands tab under the piece (TsCommandRows, Form: tab): a glass tab hanging from the piece */
'.wc2-cmds .ts-panel{border-radius:0 0 var(--ts-radius-xl) var(--ts-radius-xl)}',
'.wc2-cmds--capsule .ts-panel{border-radius:var(--ts-radius-xl)}',
'.wc2-cmds__row{display:flex;align-items:center;justify-content:center;gap:6px;padding:6px 8px}',
'.wc2-cmds__sep{width:1px;align-self:stretch;margin:6px 2px;background:var(--ts-line)}',
/* the dock (the item's description panel, 2 magnets): grabber + eyebrow + title + body + ⌄ */
'.wc2-dock{left:8px;right:8px}.wc2-dock .ts-panel{border-radius:var(--ts-radius-xl);height:100%}',
'.wc2-dock__in{position:relative;padding:22px 18px 12px}',
'.wc2-grab{position:absolute;left:50%;top:8px;width:40px;height:5px;margin-left:-20px;border-radius:3px;background:var(--ts-ink-3)}',
'.wc2-dock__x{position:absolute;right:10px;top:14px}',
'.wc2-dock small{display:block;font-size:12px;letter-spacing:.08em;text-transform:uppercase;color:var(--ts-ink-2);font-weight:600}',
'.wc2-dock b{display:block;font-family:var(--ts-font-display);font-size:21px;line-height:1.2;margin:4px 40px 6px 0}',
'.wc2-dock p{margin:0 0 6px;font-size:15px;line-height:1.4;color:var(--ts-ink)}',
'.wc2-dock mark{background:none;color:var(--ts-accent-text);font-weight:600}',
/* the item bar (TsItemBar): Azu · thumbnails · n of N */
'.wc2-ibar{left:8px;right:8px;bottom:8px;height:66px}.wc2-ibar .ts-panel{border-radius:var(--ts-radius-xl);height:100%}',
'.wc2-ibar__row{display:flex;align-items:center;gap:8px;padding:6px 10px;height:100%}',
'.wc2-ibar__azu{width:52px;height:52px;border-radius:50%;background-size:cover;background-position:center 30%;box-shadow:0 0 0 2.5px var(--ts-wall-mark);flex:none}',
'.wc2-ibar__t{width:46px;height:46px;border-radius:var(--ts-radius-m);background-size:cover;background-position:center;flex:none}',
'.wc2-ibar__t--on{box-shadow:0 0 0 3px var(--ts-accent)}',
'.wc2-ibar__n{margin-left:auto;font-size:15px;white-space:nowrap}.wc2-ibar__n b{font-weight:700}',
/* a pill under the top line (TsNotice, form toast) */
'.wc2-pill{left:0;right:0;display:flex;justify-content:center}',
/* the chosen «on the wall» disc (md-13: a ring + a ✓ badge): wc2-chosen = accent (option A), wc2-chosen--gold = the CTA gold (option B) */
'#wc2 .wc2-chosen{position:relative}#wc2 .wc2-chosen .ts-ibtn__disc{box-shadow:0 0 0 3px var(--ts-accent)}#wc2 .wc2-chosen::after{content:"✓";position:absolute;right:-4px;top:-4px;width:18px;height:18px;border-radius:50%;background:var(--ts-accent);color:var(--ts-on-accent);font:700 11px/18px var(--ts-font-body);text-align:center;box-shadow:0 0 0 1.5px var(--ts-bg)}',
'#wc2 .wc2-chosen--gold .ts-ibtn__disc{box-shadow:0 0 0 3px var(--ts-wall-mark),0 0 10px var(--ts-wall-mark)}#wc2 .wc2-chosen--gold::after{background:var(--ts-wall-mark);color:var(--ts-ink)}',
/* the question: TsNotice banner, option «stack» (proposed): words on top, the two actions full width under them */
'#wc2 .ts-message--stack{flex-wrap:wrap}#wc2 .ts-message--stack .ts-message__text{flex:1 1 70%}#wc2 .ts-message--stack .ts-message__acts{flex:1 1 100%;display:flex;flex-direction:column;align-items:stretch;gap:8px;margin-top:8px}#wc2 .ts-message--stack .ts-message__acts .ts-btn{width:100%;justify-content:center}#wc2 .ts-message--stack .ts-message__acts .ts-btn{min-height:var(--ts-button-height-s)}',
/* labels on a strip frame (mockup captions, not app UI) */
'.wc2-cap{position:absolute;left:8px;top:8px;z-index:80;padding:3px 8px;border-radius:6px;background:var(--ts-ink);color:var(--ts-bg);font:600 11px/1.3 var(--ts-font-body)}',
'.wc2-touch{position:absolute;width:38px;height:38px;border-radius:50%;border:2px solid var(--ts-on-scrim);background:color-mix(in srgb,var(--ts-on-scrim) 35%,transparent);box-shadow:0 0 0 1px var(--ts-ink-3)}',
'.wc2-noTap{position:absolute;font-size:11px;font-weight:600;color:var(--ts-ink);background:var(--ts-glass-panel);border-radius:10px;padding:2px 7px}',
/* Full: the picture edge to edge */
'.wc2-full{inset:0;background-position:center}',
'.wc2-blur{inset:-20px;background-size:cover;background-position:center;filter:blur(18px) saturate(.9);transform:scale(1.08)}',
/* the wall faded (off the wall ≥ 1 s): the Lab's world layer dimmed */
'.wc2-off .world,.wc2-off .wall{filter:saturate(.6)}',
/* markers given way (inert option B) */
'.wc2-givenway .world .label,.wc2-givenway .world [class*="label"],.wc2-givenway .world [class*="marker"]{opacity:.35}'
].join("\n");document.head.appendChild(css);

var C=function(id,p){return compHtml(id,p||{})};
var ib=function(icon,o){o=o||{};return C("iconButton",Object.assign({icon:icon,kind:o.kind||"glass",size:o.size||"m",aria:icon},o))};
var abs=function(r,cls,html,st){return'<div class="wc2-abs '+(cls||"")+'" style="left:'+r[0]+'px;top:'+r[1]+'px;width:'+r[2]+'px;height:'+r[3]+'px;'+(st||"")+'">'+(html||"")+'</div>'};
X.ib=ib;X.C=C;X.abs=abs;

/* the scene host: hides the Lab's own chrome, keeps camera + world (the wall and its markers) */
X.reset=function(o){o=o||{};var old=ph.querySelector("#wc2");if(old)old.remove();ph.querySelectorAll(".wc2-hide,.wc2-vh").forEach(function(e){e.classList.remove("wc2-hide","wc2-vh")});if(o.lab)ph.dataset.wc2lab="1";else delete ph.dataset.wc2lab;
  if(!o.lab)["mainc","scr","ts-navbar","ts-sheet__grab","gw-ring","gdbub","gbtn-wrap","azfab","ts-model-wall","ts-model-wall__label","hint","ts-sysdock"].forEach(function(c){ph.querySelectorAll(":scope > ."+c.split(" ")[0]).forEach(function(e){e.classList.add("wc2-hide")})});
  ph.classList.remove("wc2-off","wc2-givenway");if(o.lab){var d0=document.createElement("div");d0.id="wc2";ph.appendChild(d0);return d0}
  ["world","wall","camera"].forEach(function(c){var e=ph.querySelector(":scope > ."+c);if(e){e.style.opacity=o.noWall?"0":""}});
  if(o.markers===false){var w=ph.querySelector(":scope > .world");if(w)w.style.opacity="0"}
  var d=document.createElement("div");d.id="wc2";ph.appendChild(d);return d};
X.rehide=function(){if(!ph.querySelector("#wc2")||ph.dataset.wc2lab)return;[].forEach.call(ph.children,function(e){if(!/^(camera|world|wall)$/.test(e.className.split(" ")[0])&&e.id!=="wc2"&&e.id!=="camera")e.classList.add("wc2-vh")})};
X.add=function(html){ph.querySelector("#wc2").insertAdjacentHTML("beforeend",html)};
X.cap=function(){};
X.worldOpacity=function(v){["world"].forEach(function(c){var e=ph.querySelector(":scope > ."+c);if(e)e.style.opacity=v})};

/* parts */
X.head=function(title,line,o){o=o||{};var t='<span class="wc2-head__t"><b>'+esc(title)+'</b><small>'+(o.crumb?'<i>'+o.crumb+'</i>':esc(line||""))+'</small></span>';
  var html='<div class="wc2-head__row">'+ib("close",{size:"s"})+t+(o.noWall?"":ib("onScreen",{size:"s"}))+ib("back",{size:"s"})+'</div>';
  return'<div class="wc2-abs wc2-head">'+C("panel",{kind:"glass",bare:true,html:html})+'</div>'};
X.piece=function(r,pic,o){o=o||{};var inner=(o.corners?'<i class="wc2-corner wc2-corner--tl"></i><i class="wc2-corner wc2-corner--tr"></i><i class="wc2-corner wc2-corner--bl"></i><i class="wc2-corner wc2-corner--br"></i>':"")+(o.html||"");
  return abs(r,"wc2-piece"+(o.see?" wc2-piece--see":"")+(o.cls?" "+o.cls:""),inner,'background-image:url('+pic+');'+(o.st||"")).replace('<div ','<div data-nolabel="1" ')};
X.cmds=function(r,list,o){o=o||{};var row=list.map(function(x){return x==="|"?'<i class="wc2-cmds__sep"></i>':typeof x==="string"?ib(x,{size:"s"}):ib(x.icon,Object.assign({size:"s"},x))}).join("");
  return'<div class="wc2-abs wc2-cmds'+(o.capsule?" wc2-cmds--capsule":"")+'" style="left:'+(r[0]+r[2]/2)+'px;top:'+r[1]+'px;transform:translateX(-50%);width:max-content">'+C("panel",{kind:"glass",bare:true,html:'<div class="wc2-cmds__row">'+row+'</div>'})+'</div>'};
X.dock=function(top,eyebrow,title,body,o){o=o||{};var h=(o.h||(844-top-82));
  var html='<div class="wc2-dock__in"><i class="wc2-grab"></i><span class="wc2-dock__x">'+ib("down",{size:"s"})+'</span><small>'+esc(eyebrow)+'</small><b>'+esc(title)+'</b>'+body+'</div>';
  return'<div class="wc2-abs wc2-dock" style="top:'+top+'px;height:'+h+'px">'+C("panel",{kind:"glass",bare:true,html:html})+'</div>'};
X.ibar=function(n,on){var th=[PIC.proc,PIC.sq,PIC.arch,PIC.pano].map(function(p,i){return'<i data-nolabel="1" class="wc2-ibar__t'+(i===on?" wc2-ibar__t--on":"")+'" style="background-image:url('+p+')"></i>'}).join("");
  return'<div class="wc2-abs wc2-ibar">'+C("panel",{kind:"glass",bare:true,html:'<div class="wc2-ibar__row"><i class="wc2-ibar__azu" style="background-image:url('+PIC.azu+')"></i>'+th+'<span class="wc2-ibar__n"><b>'+n+'</b> of 12</span></div>'})+'</div>'};
X.pill=function(top,text,icon,o){o=o||{};return'<div class="wc2-abs wc2-pill" style="top:'+top+'px">'+C("message",Object.assign({form:"toast",text:text,icon:icon},o))+'</div>'};
X.corners=function(r){return abs(r,"","<i class=\"wc2-corner wc2-corner--tl\"></i><i class=\"wc2-corner wc2-corner--tr\"></i><i class=\"wc2-corner wc2-corner--bl\"></i><i class=\"wc2-corner wc2-corner--br\"></i>")};
X.snap=function(r,o){o=o||{};return abs(r,"wc2-snap"+(o.accent?" wc2-snap--accent":"")+(o.flash?" wc2-snap--flash":""),"")};
/* the arrow from the piece's middle to the spot's middle: a soft S, dotted, its head at the spot */
X.arrow=function(a,b,o){o=o||{};var mx=(a[0]+b[0])/2,my=(a[1]+b[1])/2,dx=b[0]-a[0],dy=b[1]-a[1],c1=[a[0]+dx*.1-dy*.25,a[1]+dy*.1+dx*.25],c2=[b[0]-dx*.1+dy*.15,b[1]-dy*.1-dx*.15];
  var d="M"+a+" C"+c1+" "+c2+" "+b,ang=Math.atan2(b[1]-c2[1],b[0]-c2[0]),L=14,W=8,p1=[b[0]-L*Math.cos(ang)+W*Math.sin(ang),b[1]-L*Math.sin(ang)-W*Math.cos(ang)],p2=[b[0]-L*Math.cos(ang)-W*Math.sin(ang),b[1]-L*Math.sin(ang)+W*Math.cos(ang)];
  var k=o.accent?" acc":"";return'<svg class="wc2-svg" viewBox="0 0 390 844"><path class="halo" d="'+d+'"/><path class="ink'+k+'" d="'+d+'"/><path class="head'+k+'" d="M'+b+" L"+p1+" L"+p2+' Z"/></svg>'};
X.edge=function(side,cx,cy,stage,o){o=o||{};return'<div class="wc2-abs" style="inset:0">'+C("edge",Object.assign({stage:stage||"edge",side:side,cx:cx,cy:cy},o))+'</div>'};
X.ring=function(r){return abs(r,"wc2-ring","")};
X.ghosts=function(list,pic){return list.map(function(g){return abs(g,"wc2-ghost","",'background-image:url('+pic+');opacity:'+g[4]+';transform:rotate('+(g[5]||0)+'deg)').replace('<div ','<div data-nolabel="1" ')}).join("")};
X.touch=function(x,y){return'<i class="wc2-touch" style="left:'+(x-19)+'px;top:'+(y-19)+'px"></i>'};
X.notap=function(x,y,t){return'<span class="wc2-noTap" style="left:'+x+'px;top:'+y+'px">'+esc(t)+'</span>'};
X.esc=esc;
})();
