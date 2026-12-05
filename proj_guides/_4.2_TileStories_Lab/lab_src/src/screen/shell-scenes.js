/* The app shell's console scenes (round L2c, Lab only), pressed by hand and by test15o:
   - shell_bar: the action bar from the one action registry: Explore · ✦ · You; a sixth button on (the Editor warns, the phone shows 5);
     the bar's Explore pressed opens Explore;
   - shell_lists: the three hosts on one item list: Choose's questions moved (How long first), Settings' areas moved (Sound and motion
     first), Explore's order for Fun and for Expert (the games before the tours for Fun only);
   - shell_mini: the card's audio playing, the card closed: the Mini player in the guide's Mini slot in each of the four Looks, then
     Under the search; Stop sends it away;
   - net_forms: each screen without a network (Main AR, Explore, the card, You, Ask): the notice or the card's offline state, and the
     forms the offline registry lists for it;
   - forget (round L2d, tests/test15p): one value in every key of every save slice (services/slices.js), both saved-place stores, the visit's
     memory; Settings › Help and about › New visitor pressed and confirmed: only the downloads are left, a new id, consent unasked.
   Each scene puts back what it changed. */
var SHSC={};
function shSetup(){SHSC.k={D:JSON.stringify({main:D.app.main,onb:D.app.onboarding,set:D.app.settings.areas,xp:D.app.explore.sections}),aud:P.profile.audience,look:D.guide.look};
  if(LAB.wall!=="lisbon")setWall("lisbon");if(G.on)stopTour();if(ui.tap)tapClose();closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false)}
function shEnd(r){var k=SHSC.k||{};if(k.D){var o=JSON.parse(k.D);D.app.main=o.main;D.app.onboarding=o.onb;D.app.settings.areas=o.set;D.app.explore.sections=o.xp}
  if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}if(k.look)D.guide.look=k.look;ui.mini=null;LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();
  if(G.gd&&G.gd.pages)gdPagesEnd("scene",false);closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);SHSC.k=null;return r}
AGSCENES.push({id:"shell_settings",where:"wall",label:"App shell · Settings over a dimmed screen: a tap on the dim closes it; Adaptive Off holds the visit's choices with one line why; Look and reading missing from the list still shows",
  q:T("nothing: opens Settings from the wall's gear, taps the dim, turns Adaptive Off, drops an area from the list","nada: abre as Definições pela roda da parede, toca no escurecido, desliga o Adaptativo, tira uma área da lista"),
  expect:T("The screen behind dimmed and a tap on it closes Settings; with Adaptive Off the audience, length and style are dimmed and a line says the study keeps them; Look and reading still shows.","O ecrã por trás escurecido e um toque nele fecha as Definições; com o Adaptativo desligado o público, o tempo e o estilo ficam esbatidos e uma linha diz que o estudo os mantém; Estilo e leitura continua lá."),
  setup:shSetup,
  act:function(){var d={},ad=LAB.study.adapt;goScreen("main",{stop:"closed"});renderPhone(false);var g=ph.querySelector('.mn-tbtns [data-maintop="settings"]');if(g)g.click();
    var dim=ph.querySelector(".vset-dim");d.dim=!!dim&&dim.offsetWidth>0&&dim.offsetHeight>0;if(dim)dim.click();d.closed=!overlayOn("settings")&&!ph.querySelector(".vset,.vset-dim");
    LAB.study.adapt=false;openOverlay("settings");renderPhone(true);d.held=ph.querySelectorAll('.vset [data-prof^="audience|"][disabled],.vset [data-prof^="length|"][disabled],.vset [data-prof^="style|"][disabled]').length;
    d.line=ph.querySelectorAll(".vset .vheld").length;d.free=ph.querySelectorAll('.vset [data-prof^="text|"][disabled]').length;LAB.study.adapt=ad;
    D.app.settings.areas=D.app.settings.areas.filter(function(x){return x.section!=="look"});renderPhone(true);d.areas=[].map.call(ph.querySelectorAll(".vset [data-varea]"),function(e){return e.dataset.varea});
    var ok=d.dim&&d.closed&&d.held>=7&&d.line===2&&d.free===0&&d.areas.indexOf("look")>=0;
    return Promise.resolve(shEnd([ok,ok?"Settings: dimmed behind, a tap there closed it; Adaptive Off: "+d.held+" choices held, the line twice; Look and reading kept ("+d.areas.join(", ")+")":"Settings: "+JSON.stringify(d),d]))}});
/* the bar's buttons as the phone draws them (their action keys, left to right) */
function shBarKeys(){return[].map.call(ph.querySelectorAll(".mn-bar [data-navsec]"),function(e){return e.dataset.navsec})}
AGSCENES.push({id:"shell_bar",where:"wall",label:"App shell · the action bar from the one action registry: Explore · ✦ · You; a 6th button on warns and shows 5; Explore opens Explore",
  q:T("nothing: draws the bar, adds buttons, presses Explore","nada: desenha a barra, junta botões, carrega em Explorar"),
  expect:T("Explore · ✦ · You; with six on the phone shows the first five and the Editor warns; the bar's Explore opens Explore.","Explorar · ✦ · Você; com seis ligados o telefone mostra os cinco primeiros e o Editor avisa; o Explorar da barra abre Explorar."),
  setup:shSetup,
  act:function(){var d={};d.def=shBarKeys();var L=D.app.main.buttons.items;["album","settings","map"].forEach(function(k){L.push({action:k,icon:ACTION[k].icon,word:ACTION[k].word})});renderPhone(false);
    d.six=L.filter(function(it){return it.on!==false}).length;d.shown=shBarKeys();var b=ph.querySelector('.mn-bar [data-navsec="explore"]');if(b)b.click();d.view=ui.view;
    var ok=d.def.join()==="explore,menu,you"&&d.six===6&&d.shown.length===5&&d.view==="explore";
    return Promise.resolve(shEnd([ok,ok?"the bar from the registry: "+d.def.join(" · ")+"; 6 on, 5 shown; Explore opened":"the bar: "+JSON.stringify(d),d]))}});
AGSCENES.push({id:"shell_lists",where:"wall",label:"App shell · three hosts, one item list: Choose's questions, Settings' areas, Explore's order per audience",
  q:T("nothing: moves a question, an area, and reads Explore for Fun and Expert","nada: move uma pergunta, uma área, e lê Explorar para Divertido e Especialista"),
  expect:T("Choose asks How long first; Settings opens on Sound and motion; Explore shows the games before the tours for Fun, after them for Expert.","Escolher pergunta primeiro Quanto tempo; as Definições abrem em Som e movimento; Explorar mostra os jogos antes das visitas para Divertido, depois para Especialista."),
  setup:shSetup,
  act:function(){var d={},O=D.app.onboarding;O.askLength="start";O.askInterests="start";var q=O.questions,i=q.map(function(x){return x.section}).indexOf("length");q.unshift(q.splice(i,1)[0]);d.choose=chooseQs(true);
    var A=D.app.settings.areas,j=A.map(function(x){return x.section}).indexOf("sound");A.unshift(A.splice(j,1)[0]);openOverlay("settings");renderPhone(true);
    d.areas=[].map.call(ph.querySelectorAll(".vset [data-varea]"),function(e){return e.dataset.varea});closeOverlay("settings");
    var secs=function(a){P.profile.audience=a;emit("profileChanged","audience");goScreen("explore",{stop:"closed"});renderPhone(false);return[].map.call(ph.querySelectorAll(".xp [data-xpsec]"),function(e){return e.dataset.xpsec})};
    d.fun=secs("fun");d.expert=secs("expert");var gi=function(l){var g=l.indexOf("games"),t=l.indexOf("tour");return g<0||t<0?"":g<t?"before":"after"};
    var ok=d.choose[0]==="length"&&d.areas[0]==="sound"&&gi(d.fun)==="before"&&gi(d.expert)==="after";
    return Promise.resolve(shEnd([ok,ok?"Choose: "+d.choose.join(", ")+"; Settings: "+d.areas[0]+" first; Explore: games "+gi(d.fun)+" the tours for Fun, "+gi(d.expert)+" for Expert":"the lists: "+JSON.stringify(d),d]))}});
AGSCENES.push({id:"shell_mini",where:"wall",label:"App shell · the card minimised (rounds V1b, V7f1): ⌄ in the card's header, the Mini in the bar's place with the wall's top row back, a tap on its name opens it again, X closes it",
  q:T("nothing: opens the Ribeira Palace's card, presses ⌄, then ⌃, then ⌄ and X","nada: abre o cartão do Paço da Ribeira, carrega em ⌄, depois ⌃, depois ⌄ e X"),
  expect:T("⌄: the card leaves, a small sheet in the action bar's place with the place's name, the search back; a tap on the name: the card at Half again; X: the card closed, no Mini.","⌄: o cartão sai, uma folha pequena no lugar da barra com o nome do sítio, a pesquisa de volta; um toque no nome: o cartão a Meio outra vez; X: o cartão fechado, sem Mini."),
  setup:shSetup,
  act:function(){var d={};pointOpen("painting");goScreen("main",{stop:"half"});renderPhone(false);var m=ph.querySelector('[data-act="cardmin"]');if(!m)return Promise.resolve(shEnd([false,"no ⌄ in the card's header",d]));m.click();
    d.min=ui.stop;d.mini=!!ph.querySelector(".cmini");d.chrome=!!ph.querySelector(".mainc .mn-search")&&!ph.querySelector(".mainc .mn-bar")===(D.app.main.miniPlayer!=="above");var o=ph.querySelector('.cmini [data-cmini="open"]');if(o)o.click();d.open=ui.stop;
    m=ph.querySelector('[data-act="cardmin"]');if(m)m.click();var x=ph.querySelector('.cmini [data-cmini="close"]');if(x)x.click();d.closed=ui.stop;d.gone=!ph.querySelector(".cmini");
    var ok=d.min==="peek"&&d.mini&&d.chrome&&d.open==="half"&&d.closed==="closed"&&d.gone;
    return Promise.resolve(shEnd([ok,ok?"⌄: the Mini with the wall's top row; its name: Half; X: closed":"the Mini: "+JSON.stringify(d),d]))}});
AGSCENES.push({id:"net_forms",where:"wall",label:"Without a network · each screen offline (Main AR, Explore, the card, You, Ask): what it shows and the forms the registry lists for it",
  q:T("nothing: drops the network, then visits each screen","nada: corta a rede e visita cada ecrã"),
  expect:T("Main AR and Explore the offline notice; the card its offline state; You works as usual; Ask its offline reading; each screen's forms listed.","O ecrã AR e Explorar o aviso; o cartão o seu estado sem rede; Você igual; Perguntar a leitura sem rede; as formas de cada ecrã listadas."),
  setup:shSetup,
  act:function(){var d={},seen=function(k){return{note:!!ph.querySelector(".net-note"),state:!!ph.querySelector(".ts-state,.cst-offline,[data-state=offline]"),forms:offlineFormsOn(k).map(function(f){return f.id})}};
    LAB.phone.net="offline";netFollow();renderPhone(false);d.main=seen("main");goScreen("explore",{stop:"closed"});renderPhone(false);d.explore=seen("explore");
    goScreen("you");renderPhone(false);d.you=seen("you");goScreen("main",{stop:"closed"});renderPhone(false);openOverlay("ask");renderPhone(true);d.ask=seen("ask");d.ask.note2=netForm("ask");closeOverlay("ask");
    var ok=d.main.note&&d.main.forms.length>0&&d.explore.forms.length>0&&d.ask.forms.indexOf("ask")>=0&&/offline reading/.test(d.ask.note2);
    return Promise.resolve(shEnd([ok,ok?"offline: Main AR and Explore with the notice, Ask's offline reading; forms per screen listed":"offline: "+JSON.stringify(d),d]))}});
/* the forget scene's one value per declared key (a slice without its filler here fails the scene: a new key is filled too) */
var FORGET_FILL={"P.profile":function(){P.profile.audience="fun";P.profile.interests=["architecture"];P.profile.asked=true},"P.prefs":function(){P.prefs.labels=false},
  "P.vis":function(){P.vis.sounds=false},"P.gdVisitor.prefs":function(){P.gdVisitor.prefs.tips="off"},"P.fb":function(){P.fb={consent:true,id:"v-filled",session:"s-filled",variant:{},asked:{},open:{}}},
  "P.packs":function(){P.packs={full:"showcase",offered:true}},"P.storyRead":function(){P.storyRead={ribeira_palace:0.5}},"P.lens":function(){P.lens="architecture"},
  "ui.kq":function(){ui.kq={filled:{i:1,sel:0,right:1}}},"ui.chosen":function(){ui.chosen={filled:1}},"P.guide":function(){P.guide={voice:"device"}},"P.introSeen":function(){P.introSeen=true},
  "P.asksDone":function(){P.asksDone={filled:true}},"P.gdVisitor":function(){P.gdVisitor.visits=3},"P.stories":function(){P.stories={filled:1}},"P.cityLater":function(){P.cityLater=["ribeira_palace"]},
  "P.favourites":function(){P.favourites=["ribeira_palace"]},"P.myRoute":function(){P.myRoute={order:"mine",ids:["ribeira_palace"],roles:{}}},"P.routeTime":function(){P.routeTime={wall_tour:{target:600}}},
  "P.findRecent":function(){P.findRecent=[{q:"filled"}]},"P.found":function(){P.found=["castle_hill"]},"P.suggest":function(){P.suggest=sgMemNew();P.suggest.heard=["ribeira_palace"]}};
/* a key's value now (a path into P or ui), as JSON */
function fgGet(k){var o=k.split(".")[0]==="ui"?ui:P;return JSON.stringify(k.split(".").slice(1).reduce(function(v,x){return v==null?v:v[x]},o))}
/* the browser stores' keys under the slices' prefixes */
function fgStored(){var s=svStore(),out=[];SAVE_SLICES.forEach(function(sl){(sl.stores||[]).forEach(function(px){if(s){for(var i=0;i<s.length;i++){var k=s.key(i);if(k&&k.indexOf(px)===0)out.push(k)}}})});
  return out.concat(Object.keys(G.svMem||{}).map(function(k){return"mem:"+k}))}
AGSCENES.push({id:"forget",where:"wall",label:"New visitor · every save slice filled, then Settings › Help and about › New visitor: only the downloads stay, a new id, consent asked again",
  q:T("nothing: fills every key the app remembers, then starts again as a new visitor","nada: preenche tudo o que a app guarda e começa de novo como novo visitante"),
  expect:T("What is left: the downloads only; a new anonymous id; consent not yet given; no saved place.","Fica só o que foi descarregado; um novo id anónimo; o consentimento por dar; nenhum lugar guardado."),
  setup:function(){shSetup();var keys=[];SAVE_SLICES.forEach(function(s){keys=keys.concat(s.keys,s.session||[])});SESSION_STATE.forEach(function(x){keys.push(x.key)});
    SHSC.fg={keys:keys,keep:keys.map(fgGet),mem:JSON.stringify(G.svMem||{})}},
  act:function(){var F=SHSC.fg,d={missing:[],left:[],kept:[]};F.keys.forEach(function(k){if(FORGET_FILL[k])FORGET_FILL[k]();else d.missing.push(k)});
    svWrite("ribeira_palace",{v:1,poi:"ribeira_palace",t:Date.now(),visit:"an earlier visit"});var s=svStore();if(s)s.setItem(RT_KEY+"wall_tour",JSON.stringify({v:1,id:"wall_tour",t:Date.now()}));else G.svMem["route:wall_tour"]="{}";
    var filled={};F.keys.forEach(function(k){filled[k]=fgGet(k)});d.stored0=fgStored().length;
    goScreen("you");openOverlay("settings");renderPhone(true);var a=ph.querySelector('.vset [data-vnew="ask"]');if(a)a.click();d.asked=!!ph.querySelector('.vset [data-vnew="yes"]');
    var y=ph.querySelector('.vset [data-vnew="yes"]');if(y)y.click();d.done=!overlayOn("settings")&&(ui.view==="start"||!!G.gd.pages);clearTimeout(startTimer);ui.startNext=null;if(G.gd.pages)gdPagesEnd("the forget scene",false);
    F.keys.forEach(function(k){if(fgGet(k)===filled[k])d.left.push(k)});d.id=P.fb.id;d.consent=P.fb.consent;d.stored=fgStored();
    var ok=!d.missing.length&&d.asked&&d.done&&d.left.join()==="P.packs"&&/^v-/.test(d.id)&&d.id!=="v-filled"&&d.consent==null&&d.stored0>=2&&!d.stored.length;
    fgRestore();goScreen("main",{stop:"closed",reset:true});return Promise.resolve(shEnd([ok,ok?"New visitor: left only "+d.left.join()+"; a new id "+d.id+"; consent unasked; the app started again; "+d.stored0+" saved places dropped":"forget: "+JSON.stringify(d),d]))}});
/* the visitor's state put back as the scene found it */
function fgRestore(){var F=SHSC.fg;if(!F)return;F.keys.forEach(function(k,i){var path=k.split("."),o=path[0]==="ui"?ui:P,v=F.keep[i]===undefined?undefined:JSON.parse(F.keep[i]);if(o==null)return;
    for(var j=1;j<path.length-1;j++)o=o[path[j]];o[path[path.length-1]]=v});G.svMem=JSON.parse(F.mem);var s=svStore();if(s){s.removeItem(SV_KEY+"ribeira_palace");s.removeItem(RT_KEY+"wall_tour")}SHSC.fg=null}
