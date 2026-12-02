/* The app shell's console scenes (round L2c, Lab only), pressed by hand and by test15o:
   - shell_bar: the action bar from the one action registry: Explore · ✦ · You; a sixth button on (the Editor warns, the phone shows 5);
     the bar's Explore pressed opens Explore;
   - shell_lists: the three hosts on one item list: Choose's questions moved (How long first), Settings' areas moved (Sound and motion
     first), Explore's order for Fun and for Expert (the games before the tours for Fun only);
   - shell_mini: the card's audio playing, the card closed: the Mini player in the guide's Mini slot in each of the four Looks, then
     Under the search; Stop sends it away;
   - net_forms: each screen without a network (Main AR, Explore, the card, You, Ask): the notice or the card's offline state, and the
     forms the offline registry lists for it. Each scene puts back what it changed. */
var SHSC={};
function shSetup(){SHSC.k={D:JSON.stringify({main:D.app.main,onb:D.app.onboarding,set:D.app.settings.areas,xp:D.app.explore.sections}),aud:P.profile.audience,look:D.guide.look};
  if(LAB.wall!=="lisbon")setWall("lisbon");if(G.on)stopTour();if(ui.tap)tapClose();closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false)}
function shEnd(r){var k=SHSC.k||{};if(k.D){var o=JSON.parse(k.D);D.app.main=o.main;D.app.onboarding=o.onb;D.app.settings.areas=o.set;D.app.explore.sections=o.xp}
  if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}if(k.look)D.guide.look=k.look;ui.mini=null;LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();
  if(G.gd&&G.gd.pages)gdPagesEnd("scene",false);closeOverlays();goScreen("main",{stop:"closed"});renderPhone(false);SHSC.k=null;return r}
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
AGSCENES.push({id:"shell_mini",where:"wall",label:"App shell · the card's Mini player: the audio playing, the card closed, in the guide's Mini slot in the 4 Looks, then Under the search; Stop",
  q:T("nothing: plays the card's audio guide, closes the card, steps the Looks","nada: toca o guia áudio do cartão, fecha o cartão, passa pelos aspetos"),
  expect:T("A small player above the action bar in Paper glass, Ink glass, Player sheet and Teleprompter; Under the search a slim bar at the top; Stop sends it away.","Um pequeno leitor acima da barra em cada aspeto; Debaixo da pesquisa uma barra fina no topo; Parar manda-o embora."),
  setup:shSetup,
  act:function(){var d={looks:[]};miniDemo();DLOOKS.forEach(function(l){D.guide.look=l[0];miniPaint();var e=ph.querySelector(".cmini");d.looks.push([l[0],!!e&&e.dataset.look,!!e&&e.querySelectorAll("[data-cmini]").length])});
    D.app.main.miniPlayer="top";miniPaint();var t=ph.querySelector(".cmini");d.top=!!t&&t.classList.contains("cmini--top");D.app.main.miniPlayer="guide";miniPaint();
    var s=ph.querySelector('.cmini [data-cmini="stop"]');if(s)s.click();d.gone=!ph.querySelector(".cmini")&&!ui.mini;
    var ok=d.looks.every(function(x){return x[0]===x[1]&&x[2]>=2})&&d.top&&d.gone;
    return Promise.resolve(shEnd([ok,ok?"the Mini player in 4 Looks, Under the search, Stop: gone":"the Mini player: "+JSON.stringify(d),d]))}});
AGSCENES.push({id:"net_forms",where:"wall",label:"Without a network · each screen offline (Main AR, Explore, the card, You, Ask): what it shows and the forms the registry lists for it",
  q:T("nothing: drops the network, then visits each screen","nada: corta a rede e visita cada ecrã"),
  expect:T("Main AR and Explore the offline notice; the card its offline state; You works as usual; Ask its offline reading; each screen's forms listed.","O ecrã AR e Explorar o aviso; o cartão o seu estado sem rede; Você igual; Perguntar a leitura sem rede; as formas de cada ecrã listadas."),
  setup:shSetup,
  act:function(){var d={},seen=function(k){return{note:!!ph.querySelector(".net-note"),state:!!ph.querySelector(".ts-state,.cst-offline,[data-state=offline]"),forms:offlineFormsOn(k).map(function(f){return f.id})}};
    LAB.phone.net="offline";netFollow();renderPhone(false);d.main=seen("main");goScreen("explore",{stop:"closed"});renderPhone(false);d.explore=seen("explore");
    goScreen("you");renderPhone(false);d.you=seen("you");goScreen("main",{stop:"closed"});renderPhone(false);openOverlay("ask");renderPhone(true);d.ask=seen("ask");d.ask.note2=netForm("ask");closeOverlay("ask");
    var ok=d.main.note&&d.main.forms.length>0&&d.explore.forms.length>0&&d.ask.forms.indexOf("ask")>=0&&/offline reading/.test(d.ask.note2);
    return Promise.resolve(shEnd([ok,ok?"offline: Main AR and Explore with the notice, Ask's offline reading; forms per screen listed":"offline: "+JSON.stringify(d),d]))}});
