/* NAV-PATH-LIST study (page only, never src): «Your path history» (navbar §5, MD-540/541, NB-60..95) in the decided App tab language,
   drawn over the Lab's own wall (camera + world). Every piece is named by its kit part (data-kit): TsPanelBar(Top) + TsTopBar + PathLineView,
   PathListView = TsSurface solid (open top, one surface with the head) + TsText eyebrow + TsListRow(Chosen, ChosenPlain) + TsList of TsListRow
   + TsButton tonal full; TsVeil glass; under it the item page (TsCommandRows, TsTextPanel, TsItemBar). Sizes are the Lab's tokens
   (--ts-space-*, --ts-radius-*, --ts-row-height-2, fonts, inks, accent). The faces are the decided prints' reads (item-aspeto-looks.jpg,
   controlos-looks.jpg), set per look below as the study's stand-ins for --ts-surf-raised-n1/n2-face and --ts-surf-glass-solid: the Lab's
   own glass is still the 08 Dec kit (U-LAB-CATCHUP left.md 2-4). Playful: the same glass and relief + the thin hand line (AT-275). */
(function(){if(window.NPL)return;var X=window.NPL={};
var A=function(f){return"assets/"+f};
var PIC={proc:A("paco_before_1755.jpg"),sq:A("lebas_1757_patriarchal_square.jpg"),tw:A("lebas_1757_patriarchal_tower.jpg"),g1:A("paco_gallery_1.jpg"),
  g2:A("paco_gallery_2.jpg"),g3:A("paco_gallery_3.jpg"),hero:A("paco_hero.jpg"),arch:A("azulejo_arch_still.png"),pano:A("media/tiled_room_360.jpg"),
  ruins:A("media/s11_s3_lebas_ruins.jpg"),today:A("scene_today_still.jpg"),rebuild:A("scene_rebuild1758_still.jpg"),azu:A("mascot/thumbs/explorer.png"),
  night:A("media/t3_night_take1.jpg"),arms:A("media/s11_s2_arms.jpg")};X.PIC=PIC;
/* the decided faces per look (prints' reads): n1 = a level-1 face over the wall, n2 = a face one step up, solid = n1 at full cover */
var LOOK={
  pl:{n1:"rgba(244,242,238,.80)",solid:"rgb(241,240,237)",n2:"rgb(252,251,249)",rim:"rgba(255,255,255,.95)",drop:"0 1px 2px rgba(20,17,13,.10),0 8px 22px rgba(20,17,13,.16)",
      hand:"transparent",gloss:"transparent",veil:"rgba(236,232,224,.62)",accent:"rgb(30,58,138)",onacc:"#fff",disc:"rgb(250,249,246)",tonal:"rgb(232,227,217)",well:"rgba(20,17,13,.06)"},
  pd:{n1:"rgba(30,31,36,.88)",solid:"rgb(31,32,37)",n2:"rgb(44,45,51)",rim:"rgba(255,255,255,.10)",drop:"0 1px 2px rgba(0,0,0,.4),0 10px 26px rgba(0,0,0,.45)",
      hand:"transparent",gloss:"transparent",veil:"rgba(8,8,10,.58)",accent:"rgb(226,216,198)",onacc:"rgb(20,17,13)",disc:"rgb(52,53,59)",tonal:"rgb(58,58,62)",well:"rgba(0,0,0,.25)"},
  yl:{n1:"rgba(244,243,241,.82)",solid:"rgb(243,242,240)",n2:"rgb(253,253,252)",rim:"rgba(255,255,255,.95)",drop:"0 1px 2px rgba(20,17,13,.10),0 8px 22px rgba(20,17,13,.16)",
      hand:"rgb(27,42,107)",gloss:"rgba(255,255,255,.95)",veil:"rgba(236,234,230,.62)",accent:"rgb(30,58,138)",onacc:"#fff",disc:"rgb(250,250,249)",tonal:"rgb(230,232,242)",well:"rgba(27,42,107,.07)"},
  yd:{n1:"rgba(28,35,82,.92)",solid:"rgb(28,35,82)",n2:"rgb(38,47,104)",rim:"rgba(255,255,255,.12)",drop:"0 1px 2px rgba(0,0,0,.4),0 10px 26px rgba(0,0,0,.45)",
      hand:"rgba(246,242,230,.92)",gloss:"rgba(255,255,255,.55)",veil:"rgba(8,12,36,.58)",accent:"rgb(147,181,238)",onacc:"rgb(20,33,61)",disc:"rgb(42,52,112)",tonal:"rgb(50,62,128)",well:"rgba(0,0,0,.22)"}};
var css=document.createElement("style");css.textContent=[
'#npl{position:absolute;inset:0;z-index:60;pointer-events:none;font-family:var(--ts-font-body);color:var(--ts-ink);overflow:hidden}',
'#npl *{box-sizing:border-box}','.npl-abs{position:absolute!important}','.npl-hide{display:none!important}','#ph > .ts-message{display:none!important}','.npl-vh,.npl-vh *{visibility:hidden!important}',
/* a level-1 surface (TsSurface raised n1): the one glass, its rim light on top, its drop; Playful adds the thin hand line + the brush gloss */
'.npl-surf{position:relative;background:var(--np-n1);border-radius:var(--ts-radius-xl);box-shadow:inset 0 1px 0 var(--np-rim),var(--np-drop)}',
'.npl-surf--solid{background:var(--np-solid)}',
'.npl-surf--n2{background:var(--np-n2);border-radius:var(--ts-radius-l);box-shadow:inset 0 1px 0 var(--np-rim),0 1px 3px rgba(0,0,0,.08)}',
'[data-look^=y] .npl-surf{outline:1.6px solid var(--np-hand);outline-offset:-1px}',
'[data-look^=y] .npl-surf::before{content:"";position:absolute;left:10px;top:7px;width:46px;height:14px;border-top:2.5px solid var(--np-gloss);border-left:2.5px solid var(--np-gloss);border-top-left-radius:16px;opacity:.9;pointer-events:none}',
'[data-look^=y] .npl-surf--n2{outline-width:1.2px}',
'[data-look^=y] .npl-surf--n2::before,[data-look^=y] .npl-nogloss::before{display:none}',
/* the icon disc (TsIconButton glass, size s, Context head) */
'.npl-disc{width:44px;height:44px;flex:none;border-radius:50%;display:grid;place-items:center;background:var(--np-disc);color:var(--ts-ink);box-shadow:inset 0 1px 0 var(--np-rim),0 1px 3px rgba(0,0,0,.18)}',
'[data-look^=y] .npl-disc{outline:1.4px solid var(--np-hand);outline-offset:-1px}',
'.npl-disc svg{width:20px;height:20px}',
'.npl-disc--ring{box-shadow:inset 0 1px 0 var(--np-rim),0 0 0 2.5px var(--ts-accent-2),0 0 10px color-mix(in srgb,var(--ts-accent-2) 60%,transparent)}',
/* the head: TsPanelBar Top + TsTopBar (✕ · title + PathLineView · on the wall · ‹) */
'.npl-head{left:10px;right:10px;top:10px;height:66px}',
'.npl-head__row{display:flex;align-items:center;gap:var(--ts-space-2);padding:0 10px;height:66px}',
'.npl-head__t{flex:1;min-width:0;display:flex;flex-direction:column;line-height:1.15;padding-left:4px}',
'.npl-head__t b{font-family:var(--ts-font-display);font-weight:600;font-size:20px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}',
'.npl-path{display:flex;align-items:center;white-space:nowrap;font-size:14.5px;font-weight:600;color:var(--np-path);margin-top:3px;min-width:0}',
'.npl-path i{font-style:normal;flex:none}.npl-path .s{margin:0 4px;opacity:.8;flex:none}.npl-path .last{min-width:0;overflow:hidden;text-overflow:ellipsis;flex:0 1 auto}',
'.npl-path .pill{padding:0 6px;border-radius:10px;background:color-mix(in srgb,var(--np-path) 14%,transparent);flex:none}',
'.npl-path--measure .last{flex:none}',
/* PathListView: one surface from the head's top to its foot (the head turned Opaque); stops 96 pt before the screen's foot at most */
'.npl-list{left:10px;right:10px;top:10px;display:flex;flex-direction:column;border-radius:var(--ts-radius-xl)}',
'.npl-list__body{display:flex;flex-direction:column;min-height:0;flex:1;padding:0 var(--ts-space-4) var(--ts-space-4)}',
'.npl-eyebrow{font-size:var(--ts-size-eyebrow);letter-spacing:var(--ts-eyebrow-tracking);text-transform:uppercase;font-weight:700;color:var(--ts-ink-2)}',
'[data-look^=y] .npl-eyebrow{text-transform:none;letter-spacing:0;font-size:14px}',
'.npl-list__title{margin:var(--ts-space-2) var(--ts-space-1) var(--ts-space-3)}',
'.npl-list__sec{margin:var(--ts-space-4) var(--ts-space-2) var(--ts-space-2)}',
/* TsListRow: thumb 56 (the page\'s own picture, else its type icon in a sunk tile), name in 2 lines, type · where from, chevron › */
'.npl-row{display:flex;align-items:center;gap:var(--ts-space-3);min-height:var(--ts-row-height-2);padding:8px 0}',
'.npl-row__pic{flex:none;width:56px;height:56px;border-radius:var(--ts-radius-m);background-size:cover;background-position:center;box-shadow:0 0 0 1px rgba(0,0,0,.08)}',
'.npl-row__ico{flex:none;width:56px;height:56px;border-radius:var(--ts-radius-m);display:grid;place-items:center;background:var(--np-well);color:var(--ts-ink-2);box-shadow:inset 0 1px 3px rgba(0,0,0,.12)}',
'.npl-row__ico svg{width:24px;height:24px}',
'.npl-row__m{flex:1;min-width:0;display:flex;flex-direction:column;gap:2px}',
'.npl-row__m b{font-weight:700;font-size:16px;line-height:1.25;display:-webkit-box;-webkit-line-clamp:2;-webkit-box-orient:vertical;overflow:hidden}',
'.npl-row__m small{font-size:14px;color:var(--ts-ink-2);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}',
'.npl-row__m small em{font-style:normal}',
'.npl-row__chev{flex:none;color:var(--ts-ink-2);width:20px;height:20px}.npl-row__chev svg{width:18px;height:18px}',
'.npl-rows .npl-row+.npl-row .npl-row__m{position:relative}',
'.npl-rows .npl-row+.npl-row{border-top:var(--ts-line-width) solid var(--np-hairline)}',
'.npl-rows{padding:0 var(--ts-space-3)}',
/* the page shown (TsListRow Chosen + ChosenPlain): its own card, the accent edge on its left, not a target (no chevron) */
'.npl-here{padding:0 var(--ts-space-3);overflow:hidden}',
'.npl-here::after{content:"";position:absolute;left:0;top:0;bottom:0;width:5px;background:var(--ts-accent);border-radius:var(--ts-radius-l) 0 0 var(--ts-radius-l)}',
'.npl-here .npl-row__m b{font-size:16px}',
'.npl-here .npl-row__m b span{font-weight:400;color:var(--ts-ink-2)}',
/* the scroller (TsScroll): only the list scrolls, it fades what it cuts */
'.npl-scroll{position:relative;min-height:0;flex:1;overflow:hidden}',
'.npl-scroll__in{position:relative}',
'.npl-scroll--fadeT{-webkit-mask-image:linear-gradient(to bottom,transparent 0,#000 34px,#000 100%)}',
'.npl-scroll--fadeB{-webkit-mask-image:linear-gradient(to bottom,#000 0,#000 calc(100% - 44px),transparent 100%)}',
'.npl-scroll--fadeTB{-webkit-mask-image:linear-gradient(to bottom,transparent 0,#000 34px,#000 calc(100% - 44px),transparent 100%)}',
/* Cancel: TsButton tonal (Secondary), full width, fixed at the foot over a hairline */
'.npl-foot{flex:none;margin-top:var(--ts-space-3);padding-top:var(--ts-space-3);border-top:var(--ts-line-width) solid var(--np-hairline)}',
'.npl-btn{height:48px;border-radius:var(--ts-pill-radius);display:grid;place-items:center;background:var(--np-tonal);color:var(--ts-ink);font-weight:700;font-size:16px;box-shadow:inset 0 1px 0 var(--np-rim),0 1px 2px rgba(0,0,0,.12)}',
'[data-look^=y] .npl-btn{outline:1.4px solid var(--np-hand);outline-offset:-1px}',
/* TsVeil glass over the rest; tap outside = Cancel */
'.npl-veil{inset:0;background:var(--np-veil)}',
/* the item page under it */
'.npl-stage{left:10px;right:10px;top:88px;height:330px;overflow:hidden}',
'.npl-stage__pic{position:absolute;inset:0;background-size:58%;background-position:center 40%;background-repeat:no-repeat}',
'.npl-cmds{display:flex;justify-content:space-around;align-items:center;position:absolute;left:0;right:0;bottom:0;height:76px;border-top:var(--ts-line-width) solid var(--np-hairline)}',
'.npl-dock{left:10px;right:10px;top:430px;height:316px;padding:26px 20px 12px}',
'.npl-dock small{display:block;font-size:12px;letter-spacing:.08em;text-transform:uppercase;color:var(--ts-ink-2);font-weight:700}',
'[data-look^=y] .npl-dock small{text-transform:none;letter-spacing:0;font-size:13px}',
'.npl-dock b{display:block;font-family:var(--ts-font-display);font-weight:600;font-size:23px;line-height:1.2;margin:4px 40px 8px 0}',
'.npl-dock p{margin:0;font-size:15.5px;line-height:1.45}',
'.npl-grab{position:absolute;left:50%;top:9px;width:40px;height:5px;margin-left:-20px;border-radius:3px;background:var(--ts-ink-2);opacity:.5}',
'.npl-ibar{left:10px;right:10px;bottom:10px;height:72px;display:flex;align-items:center;gap:8px;padding:0 12px}',
'.npl-ibar__azu{width:52px;height:52px;border-radius:50%;background-size:cover;background-position:center 25%;box-shadow:0 0 0 2.5px var(--ts-accent-2);flex:none;background-color:var(--np-n2)}',
'.npl-ibar__t{width:50px;height:50px;border-radius:var(--ts-radius-m);background-size:cover;background-position:center;flex:none}',
'.npl-ibar__t--on{box-shadow:0 0 0 3px var(--ts-accent)}',
'.npl-ibar__n{margin-left:auto;font-size:15px;white-space:nowrap}.npl-ibar__n b{font-weight:700}',
/* study marks (not app UI): a touch, a caption chip */
'.npl-touch{position:absolute;width:40px;height:40px;border-radius:50%;border:2px solid #fff;background:rgba(255,255,255,.35);box-shadow:0 0 0 1.5px rgba(0,0,0,.45)}',
'.npl-cap{position:absolute;z-index:90;padding:3px 8px;border-radius:6px;background:#1d1a15;color:#fff;font:600 12px/1.3 system-ui}',
'.npl-ruler{position:absolute;left:0;right:0;border-top:1.5px dashed #c2410c}.npl-ruler span{position:absolute;right:12px;top:-20px;font:700 11px system-ui;color:#c2410c;background:#fff;padding:1px 5px;border-radius:4px}'
].join("\n");document.head.appendChild(css);
var esc=function(s){return String(s).replace(/[&<>"]/g,function(c){return{"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;"}[c]})};X.esc=esc;
var ico=function(n){return uiIcon(n)};
var disc=function(n,o){o=o||{};return'<span data-kit="TsIconButton" class="npl-disc'+(o.ring?" npl-disc--ring":"")+'">'+ico(n)+'</span>'};X.disc=disc;

X.reset=function(k){var old=ph.querySelector("#npl");if(old)old.remove();ph.querySelectorAll(".npl-hide,.npl-vh").forEach(function(e){e.classList.remove("npl-hide","npl-vh")});
  ["mainc","scr","ts-navbar","ts-sheet__grab","gw-ring","gdbub","gbtn-wrap","azfab","ts-model-wall","ts-model-wall__label","hint","ts-sysdock"].forEach(function(c){ph.querySelectorAll(":scope > ."+c).forEach(function(e){e.classList.add("npl-hide")})});
  var w=ph.querySelector(":scope > .world");if(w)w.style.opacity="0";
  var d=document.createElement("div");d.id="npl";d.dataset.look=k;var L=LOOK[k];
  d.style.cssText="--np-n1:"+L.n1+";--np-solid:"+L.solid+";--np-n2:"+L.n2+";--np-rim:"+L.rim+";--np-drop:"+L.drop+";--np-hand:"+L.hand+";--np-gloss:"+L.gloss+";--np-veil:"+L.veil+
    ";--ts-accent:"+L.accent+";--ts-on-accent:"+L.onacc+";--np-path:"+L.accent+";--np-disc:"+L.disc+";--np-tonal:"+L.tonal+";--np-well:"+L.well+";--np-hairline:color-mix(in srgb,var(--ts-ink) 14%,transparent)";
  ph.appendChild(d);return d};
X.rehide=function(){if(!ph.querySelector("#npl"))return;[].forEach.call(ph.children,function(e){if(!/^(camera|world|wall)$/.test(e.className.split(" ")[0])&&e.id!=="npl"&&e.id!=="camera")e.classList.add("npl-vh")})};
X.add=function(html){ph.querySelector("#npl").insertAdjacentHTML("beforeend",html)};

/* the path line (PathLineView): parts = [{t, pill}] already fitted by PathCrumbFitRule (whole names; «…» for the middle) */
X.pathIn=function(parts){return parts.map(function(p,i){var last=i===parts.length-1;
  return(i?'<i class="s">›</i>':"")+(p==="…"?'<i class="pill">…</i>':'<i class="'+(last?"last":"")+'">'+esc(p)+'</i>')}).join("")};
X.path=function(parts,o){o=o||{};return'<span data-kit="PathLineView" class="npl-path'+(o.open?" npl-path--open":"")+'" data-parts="'+esc(JSON.stringify(parts))+'">'+X.pathIn(parts)+'</span>'};
/* PathCrumbFitRule (22 Dez): whole names; the middle ones leave first (one «…»), «Home» and the previous page stay; only then the previous ends in «…» */
X.fit=function(){ph.querySelectorAll("#npl .npl-path").forEach(function(e){var parts=JSON.parse(e.dataset.parts);e.style.overflow="hidden";
  for(var cut=0;cut<=parts.length-2;cut++){var shown=cut?[parts[0],"…"].concat(parts.slice(1+cut)):parts;if(cut&&shown.length>parts.length)continue;e.innerHTML=X.pathIn(shown);e.classList.add("npl-path--measure");var ok=e.scrollWidth<=e.clientWidth+0.5;e.classList.remove("npl-path--measure");if(ok)return}
  e.innerHTML=X.pathIn([parts[0],"…",parts[parts.length-1]])})};
X.headRow=function(title,parts,o){o=o||{};return'<div class="npl-head__row" data-kit="TsTopBar">'+disc("close")+'<span class="npl-head__t"><b>'+esc(title)+'</b>'+X.path(parts,o)+'</span>'+disc("onWall")+disc("back")+'</div>'};
X.head=function(title,parts,o){return'<div class="npl-abs npl-head npl-surf" data-kit="TsPanelBar Top">'+X.headRow(title,parts,o)+'</div>'};

/* one row (TsListRow, Picture option NB-92: the page\'s own picture, else the type icon) */
X.row=function(r){return'<div class="npl-row" data-kit="TsListRow">'+(r.pic?'<span data-nolabel="1" class="npl-row__pic" style="background-image:url('+r.pic+')"></span>':'<span class="npl-row__ico">'+ico(r.icon||"list")+'</span>')+
  '<span class="npl-row__m"><b>'+(r.titleHtml||esc(r.title))+'</b><small>'+(r.lineHtml||esc(r.line||""))+'</small></span>'+(r.here?"":'<span class="npl-row__chev">'+ico("chev")+'</span>')+'</div>'};
/* the list: here = the page shown, rows = the previous pages (most recent first, the root last), o.h = panel height, o.scroll = px scrolled */
X.list=function(title,parts,n,here,rows,o){o=o||{};
  var hr='<div class="npl-surf npl-surf--n2 npl-here" data-kit="TsListRow Chosen · ChosenPlain">'+X.row(Object.assign({here:true,titleHtml:'<span>You are here:</span> '+esc(here.title)},here))+'</div>';
  var rs='<div class="npl-surf npl-surf--n2 npl-rows" data-kit="TsList">'+rows.map(X.row).join("")+'</div>';
  var fade=o.fade||"";
  var body='<div class="npl-list__body"><div class="npl-eyebrow npl-list__title" data-kit="TsText eyebrow">Your path history · '+n+' pages</div>'+hr+
    '<div class="npl-eyebrow npl-list__sec" data-kit="TsText eyebrow">Previous pages</div>'+
    '<div class="npl-scroll'+(fade?" npl-scroll--"+fade:"")+'" data-kit="TsScroll"><div class="npl-scroll__in" style="top:'+(-(o.scroll||0))+'px">'+rs+'</div></div>'+
    '<div class="npl-foot"><div class="npl-btn" data-kit="TsButton tonal · Full">Cancel</div></div></div>';
  return'<div class="npl-abs npl-list npl-surf npl-surf--solid" data-kit="PathListView · TsSurface solid" style="'+(o.h?"height:"+o.h+"px;":"")+(o.clip!=null?"clip-path:inset(0 0 "+o.clip+"% 0 round 30px);":"")+'">'+X.headRow(title,parts,{open:true})+body+'</div>'};
X.veil=function(o){o=o||{};return'<div class="npl-abs npl-veil" data-kit="TsVeil glass" style="'+(o.a!=null?"opacity:"+o.a:"")+'"></div>'};

/* the item page under the list: a 3D model block (stage + command row), the description panel, the item bar */
X.itemPage=function(o){o=o||{};var cm=[disc("frame"),disc("sparkles"),disc("onWall",{ring:true}),disc("expand")].join("");
  return'<div class="npl-abs npl-stage npl-surf" data-kit="item block"><div data-nolabel="1" class="npl-stage__pic" style="background-image:url('+(o.pic||PIC.arch)+')"></div><div class="npl-cmds" data-kit="TsCommandRows">'+cm+'</div></div>'+
   '<div class="npl-abs npl-dock npl-surf" data-kit="TsTextPanel"><i class="npl-grab"></i><span style="position:absolute;right:14px;top:16px">'+disc("down")+'</span><small>'+esc(o.eyebrow||"3D model · c. 1700")+'</small><b>'+esc(o.title||"The Ribeira Palace")+'</b><p>'+esc(o.body||"Turn it with one finger; pinch to see it closer. Four points tell what each part was. The palace stood on this square from 1511 until the earthquake of 1755.")+'</p></div>'+
   X.ibar(3,2)};
X.ibar=function(n,on){var th=[PIC.proc,PIC.sq,PIC.arch,PIC.pano].map(function(p,i){return'<i data-nolabel="1" class="npl-ibar__t'+(i===on?" npl-ibar__t--on":"")+'" style="background-image:url('+p+')"></i>'}).join("");
  return'<div class="npl-abs npl-ibar npl-surf" data-kit="TsItemBar"><i data-nolabel="1" class="npl-ibar__azu" style="background-image:url('+PIC.azu+')"></i>'+th+'<span class="npl-ibar__n"><b>'+n+'</b> of 12</span></div>'};
X.touch=function(x,y){return'<i class="npl-touch" style="left:'+(x-20)+'px;top:'+(y-20)+'px"></i>'};
X.cap=function(x,y,t){return'<span class="npl-cap" style="left:'+x+'px;top:'+y+'px">'+esc(t)+'</span>'};
X.ruler=function(y,t){return'<div class="npl-ruler" style="top:'+y+'px"><span>'+esc(t)+'</span></div>'};
})();
