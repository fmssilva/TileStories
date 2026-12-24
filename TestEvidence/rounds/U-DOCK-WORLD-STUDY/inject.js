/* U-DOCK-WORLD-STUDY (page only, never src): the card's Media gallery in the world (the dock over the AR camera), closed and with its
   filters open, in 3 options. Drawn over the Lab's own wall (camera + world) with the decided App tab language: the faces per look are the
   same reads as design_review/nav_path_list/inject.js (decided prints item-aspeto-looks.jpg, controlos-looks.jpg, U-KIT-TOPBAR topbar.jpg);
   sizes are the Lab's tokens. Every piece names its kit part (data-kit). */
(function(){if(window.DWS)return;var X=window.DWS={};
var A=function(f){return"assets/"+f};
var PIC=[A("paco_before_1755.jpg"),A("lebas_1757_patriarchal_square.jpg"),A("azulejo_arch_still.png"),A("media/tiled_room_360.jpg"),A("paco_gallery_1.jpg"),
  A("paco_gallery_2.jpg"),A("paco_gallery_3.jpg"),A("lebas_1757_patriarchal_tower.jpg"),A("scene_rebuild1758_still.jpg"),A("media/s11_s3_lebas_ruins.jpg"),A("scene_today_still.jpg"),A("paco_hero.jpg")];
var AZU=A("mascot/thumbs/explorer.png");
var LOOK={
  pl:{n1:"rgba(244,242,238,.84)",solid:"rgb(241,240,237)",n2:"rgb(252,251,249)",rim:"rgba(255,255,255,.95)",drop:"0 1px 2px rgba(20,17,13,.10),0 8px 22px rgba(20,17,13,.16)",
      hand:"transparent",gloss:"transparent",veil:"rgba(236,232,224,.55)",accent:"rgb(30,58,138)",onacc:"#fff",disc:"rgb(250,249,246)",tonal:"rgb(232,227,217)",well:"rgba(20,17,13,.06)",seg:"rgb(246,244,240)",segOn:"rgb(252,251,249)",segOnInk:"rgb(20,17,13)",line:"rgba(255,255,255,1)"},
  pd:{n1:"rgba(30,31,36,.90)",solid:"rgb(31,32,37)",n2:"rgb(44,45,51)",rim:"rgba(255,255,255,.10)",drop:"0 1px 2px rgba(0,0,0,.4),0 10px 26px rgba(0,0,0,.45)",
      hand:"transparent",gloss:"transparent",veil:"rgba(8,8,10,.50)",accent:"rgb(226,216,198)",onacc:"rgb(20,17,13)",disc:"rgb(52,53,59)",tonal:"rgb(58,58,62)",well:"rgba(0,0,0,.25)",seg:"rgb(12,12,14)",segOn:"rgb(40,40,44)",segOnInk:"#fff",line:"rgba(255,255,255,.55)"},
  yl:{n1:"rgba(244,243,241,.86)",solid:"rgb(243,242,240)",n2:"rgb(253,253,252)",rim:"rgba(255,255,255,.95)",drop:"0 1px 2px rgba(20,17,13,.10),0 8px 22px rgba(20,17,13,.16)",
      hand:"rgb(27,42,107)",gloss:"rgba(255,255,255,.95)",veil:"rgba(236,234,230,.55)",accent:"rgb(30,58,138)",onacc:"#fff",disc:"rgb(250,250,249)",tonal:"rgb(230,232,242)",well:"rgba(27,42,107,.07)",seg:"rgb(246,246,244)",segOn:"rgb(30,58,138)",segOnInk:"#fff",line:"rgba(255,255,255,1)"},
  yd:{n1:"rgba(28,35,82,.93)",solid:"rgb(28,35,82)",n2:"rgb(38,47,104)",rim:"rgba(255,255,255,.12)",drop:"0 1px 2px rgba(0,0,0,.4),0 10px 26px rgba(0,0,0,.45)",
      hand:"rgba(246,242,230,.92)",gloss:"rgba(255,255,255,.55)",veil:"rgba(8,12,36,.50)",accent:"rgb(147,181,238)",onacc:"rgb(20,33,61)",disc:"rgb(42,52,112)",tonal:"rgb(50,62,128)",well:"rgba(0,0,0,.22)",seg:"rgb(20,26,66)",segOn:"rgb(147,181,238)",segOnInk:"rgb(20,33,61)",line:"rgba(255,255,255,.55)"}};
var css=document.createElement("style");css.textContent=[
'#dws{position:absolute;inset:0;z-index:2147483000;pointer-events:none;font-family:var(--ts-font-body);color:var(--ts-ink);overflow:hidden}',
'#dws *{box-sizing:border-box}','.dws-abs{position:absolute!important}','.dws-hide{display:none!important}','#ph > .ts-message{display:none!important}','.dws-vh,.dws-vh *{visibility:hidden!important}',
/* TsSurface raised n1 (the one glass) + Playful hand line and gloss */
'.dws-surf{position:relative;background:var(--dw-n1);border-radius:var(--ts-radius-xl);box-shadow:inset 0 1px 0 var(--dw-rim),var(--dw-drop)}',
'.dws-surf--n2{background:var(--dw-n2);border-radius:var(--ts-radius-l);box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 3px rgba(0,0,0,.08)}',
'[data-look^=y] .dws-surf{outline:1.6px solid var(--dw-hand);outline-offset:-1px}',
'[data-look^=y] .dws-surf::before{content:"";position:absolute;left:12px;top:8px;width:46px;height:14px;border-top:2.5px solid var(--dw-gloss);border-left:2.5px solid var(--dw-gloss);border-top-left-radius:16px;opacity:.9;pointer-events:none}',
'[data-look^=y] .dws-surf--n2{outline-width:1.2px}','[data-look^=y] .dws-surf--n2::before,[data-look^=y] .dws-nogloss::before{display:none}',
/* TsIconButton glass s (head disc) */
'.dws-disc{width:40px;height:40px;flex:none;border-radius:50%;display:grid;place-items:center;background:var(--dw-disc);color:var(--ts-ink);box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 3px rgba(0,0,0,.18)}',
'[data-look^=y] .dws-disc{outline:1.4px solid var(--dw-hand);outline-offset:-1px}','.dws-disc svg{width:19px;height:19px}',
'.dws-disc--cta{box-shadow:inset 0 1px 0 var(--dw-rim),0 0 0 2px var(--ts-accent-2),0 0 8px color-mix(in srgb,var(--ts-accent-2) 55%,transparent)}',
/* TsTopBar over a TsPanelBar band (flush top, its fade tail) */
'.dws-top{left:0;right:0;top:0;border-radius:0 0 var(--ts-radius-xl) var(--ts-radius-xl)}',
'.dws-top__row{display:flex;align-items:center;gap:8px;padding:0 12px;height:60px}',
'.dws-top__t{flex:1;min-width:0;font-family:var(--ts-font-display);font-weight:600;font-size:19px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;padding-left:4px}',
/* line A (23 Dec): thin light line, strong at the centre, fading to the edges, between the bar and its filters */
'.dws-lineA{height:1.5px;margin:0 14px;background:linear-gradient(90deg,transparent,var(--dw-line) 30%,var(--dw-line) 70%,transparent);opacity:.95}',
'[data-look=pl] .dws-lineA,[data-look=yl] .dws-lineA{box-shadow:0 1px 0 rgba(20,17,13,.07)}',
'.dws-frow{display:flex;align-items:center;justify-content:space-between;gap:8px;padding:8px 12px 10px}',
/* TsSegmented compact */
'.dws-seg{display:flex;height:36px;border-radius:18px;background:var(--dw-seg);padding:3px;box-shadow:inset 0 1px 2px rgba(0,0,0,.12)}',
'[data-look^=y] .dws-seg{outline:1.2px solid var(--dw-hand);outline-offset:-1px}',
'.dws-seg i{font-style:normal;display:grid;place-items:center;padding:0 18px;border-radius:15px;font-size:14px;font-weight:600;color:var(--ts-ink-2)}',
'.dws-seg i.on{background:var(--dw-segOn);color:var(--dw-segOnInk);box-shadow:0 1px 3px rgba(0,0,0,.15)}',
/* TsField button compact: «All · 13» + sliders / ⌃ when open */
'.dws-field{display:flex;align-items:center;gap:6px;height:36px;padding:0 12px 0 14px;border-radius:18px;background:var(--dw-n2);font-weight:700;font-size:15px;box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 3px rgba(0,0,0,.14)}',
'[data-look^=y] .dws-field{outline:1.4px solid var(--dw-hand);outline-offset:-1px}',
'.dws-field--open{box-shadow:0 0 0 2px var(--ts-accent);color:var(--ts-accent)}','.dws-field svg{width:17px;height:17px}',
/* the filter panel's content (GalleryFilterBar on TsFilterPanel): kinds (icon chips), periods (chips), the time dots, the foot */
'.dws-fp{padding:4px 12px 10px}',
'.dws-kinds{display:flex;gap:14px;padding:4px 2px 8px;white-space:nowrap;overflow:hidden;-webkit-mask-image:linear-gradient(90deg,#000 85%,transparent)}',
'.dws-kind{display:flex;flex-direction:column;align-items:center;gap:4px;font-size:11.5px;font-weight:600;flex:none;width:58px}',
'.dws-kind b{width:38px;height:38px;border-radius:50%;display:grid;place-items:center;background:var(--dw-n2);box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 3px rgba(0,0,0,.16)}',
'[data-look^=y] .dws-kind b{outline:1.2px solid var(--dw-hand);outline-offset:-1px}',
'.dws-kind b svg{width:18px;height:18px}','.dws-kind.on b{box-shadow:0 0 0 2px var(--ts-accent);color:var(--ts-accent)}','.dws-kind.on{color:var(--ts-accent)}',
'.dws-chips{display:flex;gap:6px;padding:2px 0 8px}',
'.dws-chip{height:28px;padding:0 10px;border-radius:14px;display:grid;place-items:center;font-size:12px;font-weight:600;background:var(--dw-n2);box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 2px rgba(0,0,0,.14)}',
'[data-look^=y] .dws-chip{outline:1.2px solid var(--dw-hand);outline-offset:-1px}',
'.dws-dots{position:relative;display:flex;justify-content:space-between;padding:6px 10px 0}',
'.dws-dots::before{content:"";position:absolute;left:22px;right:22px;top:14px;height:2px;background:color-mix(in srgb,var(--ts-ink) 22%,transparent)}',
'.dws-dot{position:relative;display:flex;flex-direction:column;align-items:center;gap:6px;font-size:11.5px;width:52px}',
'.dws-dot b{width:16px;height:16px;border-radius:50%;background:var(--dw-n2);box-shadow:0 0 0 1.5px color-mix(in srgb,var(--ts-ink) 45%,transparent)}',
'.dws-dot.on b{box-shadow:0 0 0 3px var(--ts-accent-2)}',
'.dws-pfoot{display:flex;align-items:center;gap:10px;padding-top:10px}',
'.dws-pill{height:34px;padding:0 14px;border-radius:17px;display:flex;align-items:center;gap:6px;background:var(--dw-tonal);font-weight:700;font-size:13px;box-shadow:inset 0 1px 0 var(--dw-rim),0 1px 2px rgba(0,0,0,.12)}',
'[data-look^=y] .dws-pill{outline:1.4px solid var(--dw-hand);outline-offset:-1px}','.dws-pill svg{width:15px;height:15px}',
'.dws-shown{margin-left:auto;font-size:12.5px;color:var(--ts-ink-2)}',
/* the dock (TsSheet dock): grabber, head row, body */
'.dws-dock{left:6px;right:6px;border-radius:var(--ts-radius-xl) var(--ts-radius-xl) var(--ts-radius-xl) var(--ts-radius-xl);overflow:hidden}',
'.dws-grab{display:block;width:40px;height:5px;margin:7px auto 0;border-radius:3px;background:var(--ts-ink-2);opacity:.55}',
'.dws-grid{display:grid;grid-template-columns:repeat(3,1fr);gap:6px;padding:4px 10px 10px}',
'.dws-grid--mask{-webkit-mask-image:linear-gradient(#000 calc(100% - 40px),transparent)}',
'.dws-tile{position:relative;height:104px;border-radius:var(--ts-radius-m);background-size:cover;background-position:center;box-shadow:0 0 0 1px rgba(0,0,0,.08)}',
'.dws-tile--big{grid-column:span 2;grid-row:span 2;height:214px}',
'.dws-tile i{position:absolute;right:6px;top:6px;width:14px;height:14px;border-radius:50%;background:var(--ts-accent-2);box-shadow:0 0 0 2px rgba(255,255,255,.8)}',
'.dws-tile em{position:absolute;left:6px;bottom:6px;font:700 11px/1 var(--ts-font-body);font-style:normal;padding:4px 7px;border-radius:9px;background:var(--dw-n2);color:var(--ts-ink)}',
/* TsVeil over the grid while the panel is open */
'.dws-veil{position:absolute;left:0;right:0;bottom:0;background:var(--dw-veil)}',
/* the navbar (TsNavBar) */
'.dws-nav{left:8px;right:8px;bottom:8px;height:66px;display:flex;align-items:center;justify-content:space-around;padding:0 8px 0 4px;border-radius:33px}',
'.dws-nav span{display:flex;flex-direction:column;align-items:center;gap:2px;font-size:11px;color:var(--ts-ink-2);width:48px}','.dws-nav span svg{width:20px;height:20px}',
'.dws-nav .azu{width:50px;height:50px;border-radius:50%;background-size:cover;background-position:center 25%;background-color:var(--dw-n2);box-shadow:0 0 0 2.5px var(--ts-accent-2)}',
'.dws-nav .on b{width:40px;height:40px;border-radius:50%;display:grid;place-items:center;background:var(--ts-accent);color:var(--ts-on-accent)}','.dws-nav .on{color:var(--ts-accent);font-weight:700}',
/* the search bar (main bar over the camera), for the «hidden» marker only */
'.dws-cap{position:absolute;z-index:90;padding:3px 8px;border-radius:6px;background:#1d1a15;color:#fff;font:600 12px/1.3 system-ui;white-space:nowrap}',
'.dws-free{position:absolute;left:14px;right:14px;border:1.5px dashed rgba(255,255,255,.85);border-radius:8px;box-shadow:0 0 0 1px rgba(0,0,0,.25)}',
'.dws-free span{position:absolute;left:8px;top:6px;font:700 12px system-ui;color:#fff;text-shadow:0 1px 2px #000,0 0 6px #000}'
].join("\n");document.head.appendChild(css);
var esc=function(s){return String(s).replace(/[&<>"]/g,function(c){return{"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;"}[c]})};
var ico=function(n){return uiIcon(n)};
var disc=function(n,o){o=o||{};return'<span data-kit="TsIconButton glass s" class="dws-disc'+(o.cta?" dws-disc--cta":"")+'">'+ico(n)+'</span>'};X.disc=disc;
X.reset=function(k){var old=ph.querySelector("#dws");if(old)old.remove();ph.querySelectorAll(".dws-hide,.dws-vh").forEach(function(e){e.classList.remove("dws-hide","dws-vh")});
  var w=ph.querySelector(":scope > .world");if(w)w.style.opacity="0";
  var d=document.createElement("div");d.id="dws";d.dataset.look=k;var L=LOOK[k];
  d.style.cssText="--dw-n1:"+L.n1+";--dw-solid:"+L.solid+";--dw-n2:"+L.n2+";--dw-rim:"+L.rim+";--dw-drop:"+L.drop+";--dw-hand:"+L.hand+";--dw-gloss:"+L.gloss+";--dw-veil:"+L.veil+
    ";--ts-accent:"+L.accent+";--ts-on-accent:"+L.onacc+";--dw-disc:"+L.disc+";--dw-tonal:"+L.tonal+";--dw-well:"+L.well+";--dw-seg:"+L.seg+";--dw-segOn:"+L.segOn+";--dw-segOnInk:"+L.segOnInk+";--dw-line:"+L.line;
  ph.appendChild(d);return d};
X.rehide=function(){if(!ph.querySelector("#dws"))return;[].forEach.call(ph.children,function(e){if(!/^(camera|world|wall)$/.test(e.className.split(" ")[0])&&e.id!=="dws"&&e.id!=="camera")e.classList.add("dws-vh")})};
X.add=function(h){ph.querySelector("#dws").insertAdjacentHTML("beforeend",h)};
X.H=function(){return ph.getBoundingClientRect().height};
/* parts */
X.titleRow=function(){return'<div class="dws-top__row" data-kit="TsTopBar Row">'+disc("close")+'<span class="dws-top__t">Ribeira Palace</span>'+disc("onScreen",{cta:true})+disc("down")+'</div>'};
X.seg=function(){return'<span class="dws-seg" data-kit="TsSegmented compact"><i class="on">Grid</i><i>Timeline</i></span>'};
X.field=function(open){return'<span class="dws-field'+(open?" dws-field--open":"")+'" data-kit="TsField button compact">All · 13 '+ico(open?"up":"sliders")+'</span>'};
X.frow=function(open){return'<div class="dws-frow" data-kit="filters row">'+X.seg()+X.field(open)+'</div>'};
X.lineA=function(){return'<div class="dws-lineA" data-kit="TsTopBar.Filters line A"></div>'};
X.panel=function(){var kinds=[["all","All",1],["model3d","3D"],["compass","360°"],["sparkles","Animations"],["image","Then & now"]].map(function(q){return'<span class="dws-kind'+(q[2]?" on":"")+'"><b>'+ico(q[0])+'</b>'+q[1]+'</span>'}).join("");
  var chips=["Manu.","Philippine","Baroque","Pombaline"].map(function(c){return'<span class="dws-chip">'+c+'</span>'}).join("");
  var dots=["c. 1500","1580s","c. 1700","1755","Today"].map(function(c,i){return'<span class="dws-dot'+(i===3?" on":"")+'"><b></b>'+c+'</span>'}).join("");
  return'<div class="dws-fp" data-kit="GalleryFilterBar (TsFilterPanel body)"><div class="dws-kinds">'+kinds+'</div><div class="dws-chips">'+chips+'</div><div class="dws-dots">'+dots+'</div>'+
   '<div class="dws-pfoot"><span class="dws-pill">'+ico("lines")+'Story order</span><span class="dws-shown">13 shown</span>'+disc("up")+'</div></div>'};
X.PANEL_H=196;
/* the top bar: title only, or title + line A + filters row, or + the open panel */
X.top=function(mode){var h=X.titleRow();if(mode==="row"||mode==="open"){h+=X.lineA()+X.frow(mode==="open");if(mode==="open")h+=X.panel()}
  if(mode==="panel")h+=X.lineA()+X.panel();
  return'<div class="dws-abs dws-top dws-surf dws-nogloss" data-kit="TsPanelBar band · TsTopBar'+(mode!=="title"?" + Filters":"")+'">'+h+'</div>'};
X.grid=function(n,mask){var t="";for(var i=0;i<n;i++){var big=i===0;t+='<span data-nolabel="1" class="dws-tile'+(big?" dws-tile--big":"")+'" style="background-image:url('+PIC[i%PIC.length]+')">'+(i%3!==1?"<i></i>":"")+(i===1?"<em>▶ 0:55</em>":i===4?"<em>360</em>":"")+'</span>'}
  return'<div class="dws-grid'+(mask?" dws-grid--mask":"")+'" data-kit="TsMediaGrid">'+t+'</div>'};
/* the dock: top (px from the phone top), head = "none" | "row" (today: plain row) | "bar" (TsTopBar InPanel + line A) | "barOpen" */
X.dock=function(top,head,o){o=o||{};var H=X.H();var h='<span class="dws-grab" data-kit="TsGrabber"></span>';
  if(head==="row")h+=X.frow(false);
  if(head==="rowOpen")h+=X.frow(true);
  if(head==="bar")h+=X.frow(false);
  if(head==="barOpen")h+=X.frow(true)+X.lineA()+X.panel();
  if(head==="todayOpen")h+=X.frow(true)+'<div class="dws-surf dws-surf--n2 dws-nogloss" style="margin:2px 10px 6px" data-kit="TsFilterPanel in the scroll">'+X.panel()+'</div>';
  h+=X.grid(9,true);
  if(o.veil)h+='<div class="dws-veil" style="top:'+o.veil+'px" data-kit="TsVeil"></div>';
  return'<div class="dws-abs dws-dock dws-surf" data-kit="TsSheet dock" style="top:'+top+'px;bottom:80px">'+h+'</div>'};
X.nav=function(){var it=[["info","About"],["bookOpen","Stories"],["image","Media",1],["star","Games"],["pin","Visit"]].map(function(q){return q[2]?'<span class="on"><b>'+ico(q[0])+'</b>'+q[1]+'</span>':'<span>'+ico(q[0])+q[1]+'</span>'}).join("");
  return'<div class="dws-abs dws-nav dws-surf" data-kit="TsNavBar"><span><i data-nolabel="1" class="azu" style="background-image:url('+AZU+')"></i></span>'+it+'</div>'};
/* the camera's free band (WorldLayer.Band): from the top bar's foot to the dock's top */
X.free=function(){var t=ph.querySelector("#dws .dws-top"),d=ph.querySelector("#dws .dws-dock"),p=ph.getBoundingClientRect();if(!t||!d)return;
  var a=t.getBoundingClientRect().bottom-p.top+8,b=d.getBoundingClientRect().top-p.top-8,h=Math.max(0,Math.round(b-a));
  X.add('<div class="dws-free" style="top:'+a+'px;height:'+Math.max(0,b-a)+'px"><span>free camera '+h+' pt</span></div>');return h};
X.cap=function(x,y,t){return'<span class="dws-cap" style="left:'+x+'px;top:'+y+'px">'+esc(t)+'</span>'};
})();
