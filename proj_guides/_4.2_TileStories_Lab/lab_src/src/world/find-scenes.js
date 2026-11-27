/* Search tested in the prototype (round P10.7b, call 141 a; study _4.6 §8's P10.7b row; Lab only): the scenes press what a visitor
   presses. The field is typed into letter by letter (its value and an input event, as a phone's keyboard does), the arrow keys and Enter
   are the field's keydown, the rows and the ♥ are touched (world/find.js, screen/you.js). The wall's scale is taken as verified while a
   scene runs, so the rows show their distance. Round P10.7c: fs_loupe drags along the search map's strip and inside its loupe with a
   finger's pointer events (fsDrag), presses + and a place, then a filter chip and a chapter of the map. */
var FSSC={};
/* the field's words typed letter by letter into the search field on the phone */
function fsType(text){var f=ph.querySelector(".fd-q");if(!f)return false;f.focus();text.split("").forEach(function(c){f.value+=c;f.dispatchEvent(new InputEvent("input",{bubbles:true,data:c,inputType:"insertText"}))});return true}
/* a key pressed in the field */
function fsKey(k){var f=ph.querySelector(".fd-q");if(!f)return false;f.dispatchEvent(new KeyboardEvent("keydown",{key:k,bubbles:true,cancelable:true}));return true}
/* the field's state as a screen reader meets it: expanded, the active cell, the live region's words, the focus */
function fsAria(){var f=ph.querySelector(".fd-q")||{getAttribute:function(){return null}},lv=ph.querySelector(".fd-live");
  return{expanded:f.getAttribute("aria-expanded"),active:f.getAttribute("aria-activedescendant"),live:lv?lv.textContent:"",focus:document.activeElement===f,open:!!ph.querySelector(".fd-pop:not([hidden])")}}
/* the scenes' start: the wall, Expert, nothing in My list nor in Recent, the scale verified, standing at Castle hill (the churches a metre
   away to the right) */
function fsSetup(){twSetup();FSSC.k={fav:P.favourites.slice(),rec:(P.findRecent||[]).slice(),scale:D.wall.scaleOk,aud:P.profile.audience,said:ui.findSaid};
  P.favourites=[];P.findRecent=[];ui.findSaid={};D.wall.scaleOk=true;P.profile.audience="expert";emit("profileChanged","audience");findReset();tapClose();goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("castle_hill")}
function fsPut(r){var k=FSSC.k||{};findReset();ui.findFilter={cats:[],sec:""};var f=ph.querySelector(".fd-q");if(f)f.blur();if(k.fav)P.favourites=k.fav;if(k.rec)P.findRecent=k.rec;D.wall.scaleOk=k.scale;if(k.said)ui.findSaid=k.said;
  if(k.aud&&k.aud!==P.profile.audience){P.profile.audience=k.aud;emit("profileChanged","audience")}FSSC.k=null;return twPut(r)}
AGSCENES.push({id:"fs_suggest",where:"wall",label:"Search · suggestions as you type: “chu” shows the churches (category, name in bold, distance, ♥); ♥ one, find it in My list; pick a row and the place opens",
  q:T("nothing: taps the search field, types “chu”, taps the ♥ of the first row, then that row; then You › My list",
    "nada: toca no campo de pesquisa, escreve “chu”, toca no ♥ da primeira linha, depois nessa linha; depois Você › A minha lista"),
  expect:T("From the first letters the rows appear: each church with its category (Religious), its name with “chu” in bold, its distance (→ 1 m) and its ♥, then Ask Azu last. The ♥ fills and the place joins My list; the row opens the place (the wall turns to it and its On tap opens); You › My list holds it.",
    "Desde as primeiras letras surgem as linhas: cada igreja com a sua categoria (Religioso), o nome com “chu” a negrito, a distância (→ 1 m) e o seu ♥, e Perguntar ao Azu no fim. O ♥ enche-se e o lugar entra em A minha lista; a linha abre o lugar (a parede vira-se para ele e abre o seu toque); Você › A minha lista tem-no."),
  setup:fsSetup,
  act:function(){var d={},bad=function(why){return fsPut([false,why,d])};
    if(!fsType("chu"))return Promise.resolve(bad("Main AR shows no search field"));
    return gsWait(450).then(function(){var rows=[].map.call(ph.querySelectorAll(".fd-pop .fd-row"),function(r){var t=r.querySelector(".ts-row__text");return{cat:(t.querySelector("small")||{}).textContent||"",bold:[].map.call(t.querySelectorAll(".ts-row__hit"),function(b){return b.textContent}).join(),
        name:(t.querySelector("b")||{}).textContent||"",far:(r.querySelector(".ts-row__trail small")||{}).textContent||"",fav:!!r.querySelector("[data-fav]"),k:r.dataset.fdk}});d.rows=rows;d.aria=fsAria();
      var pl=rows.filter(function(r){return r.fav});if(pl.length<2||!pl.every(function(r){return/Religious|Religioso/.test(r.cat)&&/chu/i.test(r.bold)&&/→|←/.test(r.far)}))return bad("the rows lack the category, the bold letters, the distance or the ♥");
      if(!/Ask|Perguntar/.test(rows[rows.length-1].name))return bad("the last row is not Ask Azu");
      var id=ui.find.items[0].id;d.id=id;gsTap('.fd-pop .fd-row[data-fdk="0"] [data-fav]');return gsWait(250).then(function(){d.fav={inList:favOn(id),pressed:(ph.querySelector('.fd-pop .fd-row[data-fdk="0"] [data-fav]')||{}).getAttribute&&ph.querySelector('.fd-pop .fd-row[data-fdk="0"] [data-fav]').getAttribute("aria-pressed"),open:fsAria().open};
        if(!d.fav.inList||d.fav.pressed!=="true"||!d.fav.open)return bad("the ♥ did not put the place in My list, or the rows closed");
        gsTap('.fd-pop .fd-row[data-fdk="0"] .ts-row__text');return twUntil(function(){return ui.tap&&ui.tap.id===id},3000)})}).then(function(r){if(Array.isArray(r))return r;
      d.opened=!!r;if(!r)return bad("the row did not open the place (its On tap)");tapClose();goScreen("you");renderPhone(false);
      d.mine=[].map.call(ph.querySelectorAll('[data-yousec="saved"] [data-youplace]'),function(x){return x.dataset.youplace});if(d.mine.indexOf(d.id)<0)return bad("You › My list does not hold the place");
      return fsPut([true,d.rows.length+" rows for “chu” (the churches with Religious, “chu” in bold, "+d.rows[0].far+", ♥; Ask last); ♥ put "+d.id+" in My list; its row opened it; My list holds it",d])})}});
AGSCENES.push({id:"fs_keys",where:"wall",label:"Search · the keys and the screen reader: Down, Right to the ♥, Enter, Left, Escape; the live region counts; Enter opens the place",
  q:T("nothing: types “pal” in the search field; Down, Right, Enter; Left; Down, Up; Escape; Down, Down, Enter; then focuses the empty field",
    "nada: escreve “pal” no campo de pesquisa; Baixo, Direita, Enter; Esquerda; Baixo, Cima; Escape; Baixo, Baixo, Enter; depois foca o campo vazio"),
  expect:T("The live region says “1 place.”; Down names the palace's row, Right its ♥, Enter adds it (the rows stay), Left comes back, Down reaches Ask and Up returns; Escape closes the rows with the focus in the field; Down opens them again and Enter opens the palace; the empty field then shows it under Recent.",
    "A região viva diz “1 lugar.”; Baixo nomeia a linha do paço, Direita o seu ♥, Enter junta-o (as linhas ficam), Esquerda volta, Baixo chega a Perguntar e Cima regressa; Escape fecha as linhas com o foco no campo; Baixo abre-as de novo e Enter abre o paço; o campo vazio mostra-o depois em Recentes."),
  setup:fsSetup,
  act:function(){var d={steps:[]},bad=function(why){return fsPut([false,why,d])},A=function(k){fsKey(k);var a=fsAria();d.steps.push(k+":"+(a.active||"-")+(a.open?"":"(closed)"));return a};
    if(!fsType("pal"))return Promise.resolve(bad("Main AR shows no search field"));
    return gsWait(450).then(function(){d.live=fsAria().live;if(!/^1 (place|lugar)\./.test(d.live))return bad("the live region did not say one place ("+d.live+")");
      var a=A("ArrowDown");if(a.active!=="fd-main-0-0"||ph.querySelector("#fd-main-0-0").closest(".fd-row").getAttribute("aria-selected")!=="true")return bad("Down did not name the palace's row");
      a=A("ArrowRight");if(a.active!=="fd-main-0-1")return bad("Right did not reach the ♥");
      a=A("Enter");if(!favOn("ribeira_palace")||!a.open)return bad("Enter on the ♥ did not add the palace (or closed the rows)");
      a=A("ArrowLeft");if(a.active!=="fd-main-0-0")return bad("Left did not come back to the row");
      a=A("ArrowDown");if(a.active!=="fd-main-1-0"||ui.find.items[1].pick!=="ask")return bad("Down did not reach the Ask row");
      a=A("ArrowUp");if(a.active!=="fd-main-0-0")return bad("Up did not come back");
      a=A("Escape");if(a.open||a.expanded!=="false"||!a.focus||a.active)return bad("Escape did not close the rows keeping the focus in the field");
      A("ArrowDown");a=A("ArrowDown");if(a.active!=="fd-main-0-0")return bad("Down did not open the rows again");
      fsKey("Enter");return twUntil(function(){return ui.tap&&ui.tap.id==="ribeira_palace"},3000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Enter did not open the palace");
      d.recent=(P.findRecent||[]).map(function(x){return x.id||x.q});tapClose();renderPhone(false);var f=ph.querySelector(".fd-q");f.focus();return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;
      d.rec=[].map.call(ph.querySelectorAll(".fd-pop .fd-row .ts-row__text b"),function(b){return b.textContent});d.live2=fsAria().live;
      if(d.recent[0]!=="ribeira_palace"||!d.rec.length||!/Palace|Paço/.test(d.rec[0]))return bad("the empty field does not show the palace under Recent");
      return fsPut([true,"live “"+d.live+"”; "+d.steps.join(" ")+"; Enter opened the palace; Recent: "+d.rec[0],d])})}});
/* a finger dragged on an element: down at (x0, y0) in the phone's page px, n moves to (x1, y1), up unless held (the loupe's gestures read
   the pointer's id and its page point) */
function fsDrag(el,x0,y0,x1,y1,n,hold){if(!el)return false;var o=function(x,y){return{bubbles:true,cancelable:true,composed:true,pointerId:53,pointerType:"touch",isPrimary:true,clientX:x,clientY:y}};
  /* the moves and the up go to the phone, as a captured pointer's do (the loupe redraws what lies under the finger) */
  el.dispatchEvent(new PointerEvent("pointerdown",o(x0,y0)));for(var i=1;i<=n;i++)ph.dispatchEvent(new PointerEvent("pointermove",o(x0+(x1-x0)*i/n,y0+(y1-y0)*i/n)));if(!hold)ph.dispatchEvent(new PointerEvent("pointerup",o(x1,y1)));return true}
/* the loupe now, as the visitor sees it: open, its centre on the wall (m), its scale, its box's left (px) */
function fsLoupe(){var l=ui.find.loupe,b=ph.querySelector(".fdl");return{open:!!l&&!!b,x:l?l.c.x:null,ppm:l?l.ppm:null,left:b?b.getBoundingClientRect().left:null,focus:document.activeElement===ph.querySelector(".fd-q")}}
AGSCENES.push({id:"fs_loupe",where:"wall",label:"Search · the map's loupe: type “pa”, drag along the strip (the loupe follows), release (it stays), drag inside it, +, tap a place (its card); a filter chip and a chapter of the map",
  q:T("nothing: types “pa”, drags a finger along the little map at the panel's foot, lets go, drags inside the loupe, presses +, taps a place in it; then opens the search again, taps Religious and a chapter of the map, and closes it",
    "nada: escreve “pa”, arrasta um dedo pelo mapinha ao fundo do painel, larga, arrasta dentro da lupa, carrega em +, toca num lugar dentro dela; depois abre outra vez a pesquisa, toca em Religioso e num capítulo do mapa, e fecha-a"),
  expect:T("A square loupe appears over the strip and follows the finger; let go, it stays; a drag inside it moves the wall finely; + zooms in; the keyboard stays up all along (the field keeps the focus); a tap on a place closes the search and opens its summary card (docked when the place is off the screen, the pointer naming it). Religious keeps the churches (its count on the chip) and dims the rest; the chapter filters to that section; closed, the field shows the filter's pill.",
    "Uma lupa quadrada aparece sobre a faixa e segue o dedo; ao largar, fica; um arrasto dentro dela move a parede com precisão; + aproxima; o teclado fica sempre aberto (o campo mantém o foco); um toque num lugar fecha a pesquisa e abre o seu cartão-resumo (encostado em baixo quando o lugar está fora do ecrã, com o ponteiro a nomeá-lo). Religioso guarda as igrejas (a contagem no chip) e esbate o resto; o capítulo filtra essa secção; fechado, o campo mostra a pílula do filtro."),
  setup:fsSetup,
  act:function(){var d={},bad=function(why){return fsPut([false,why,d])};
    if(!fsType("pa"))return Promise.resolve(bad("Main AR shows no search field"));
    return gsWait(450).then(function(){var map=ph.querySelector(".fdm-map");if(!map)return bad("the search shows no map at its foot");var r=map.getBoundingClientRect(),y=r.top+r.height*0.6;
      fsDrag(map,r.left+r.width*0.2,y,r.left+r.width*0.45,y,4,true);d.a=fsLoupe();fsDrag(map,r.left+r.width*0.45,y,r.left+r.width*0.8,y,4,true);d.b=fsLoupe();
      ph.dispatchEvent(new PointerEvent("pointerup",{bubbles:true,pointerId:53,clientX:r.left+r.width*0.8,clientY:y}));return gsWait(200)}).then(function(r){if(Array.isArray(r))return r;d.c=fsLoupe();
      if(!d.a.open||!(d.b.x>d.a.x)||!(d.b.left>=d.a.left))return bad("the loupe did not appear or did not follow the finger");
      if(!d.c.open||Math.abs(d.c.x-d.b.x)>1e-9)return bad("the loupe did not stay where the finger let go");
      var pic=ph.querySelector(".fdl-pic"),pr=pic.getBoundingClientRect(),q=ph.getBoundingClientRect().width/ph.offsetWidth;fsDrag(pic,pr.left+pr.width/2,pr.top+pr.height/2,pr.left+pr.width/2+30*q,pr.top+pr.height/2,5);d.e=fsLoupe();
      d.fine=d.c.x-d.e.x;if(!(Math.abs(d.fine-30/d.c.ppm)<0.005||d.e.x===0))return bad("a drag inside the loupe did not move it finely ("+d.fine.toFixed(3)+" m for 30 pt)");
      gsTap('.fdl [data-fdl="zin"]');return gsWait(250)}).then(function(r){if(Array.isArray(r))return r;d.z=fsLoupe();if(!(d.z.ppm>d.e.ppm))return bad("+ did not zoom in");
      if(!d.a.focus||!d.c.focus||!d.z.focus)return bad("the field lost its focus (the keyboard would go down)");
      var pt=ph.querySelector(".fdl [data-fdlpick]");if(!pt)return bad("no place in the loupe to tap");d.pick=pt.dataset.fdlpick;gsTap('.fdl [data-fdlpick="'+d.pick+'"]');
      return twUntil(function(){return ui.tap&&ui.tap.id===d.pick&&ph.querySelector(".tapc")},3000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("a place tapped in the loupe opened no card");
      d.docked=!!ph.querySelector(".tapc .tap-docked");d.ptr=d.docked?!!ph.querySelector('.mn-ptr.is-tg[data-mainptr="'+d.pick+'"]'):true;if(!d.ptr)return bad("the docked card's place has no pointer");
      d.closed=!ui.find.open&&document.activeElement!==ph.querySelector(".fd-q");tapClose();renderPhone(false);
      var f=ph.querySelector(".fd-q");f.focus();return gsWait(350)}).then(function(r){if(Array.isArray(r))return r;
      /* Religious: the churches' category (read from the place, never a copy of 2.1's key) */
      d.rel=placeById("twin_tower_church").category;var chip=ph.querySelector('.fd-chips [data-fdcat="'+d.rel+'"]');if(!chip)return bad("no Religious chip under the field");d.count=(chip.querySelector(".ts-chip__value")||{}).textContent;gsTap('.fd-chips [data-fdcat="'+d.rel+'"]');
      return gsWait(250)}).then(function(r){if(Array.isArray(r))return r;d.rows=ui.find.items.filter(function(it){return it.pick==="place"}).map(function(it){return it.id});
      if(ui.findFilter.cats.join()!==d.rel||!d.rows.every(function(id){return placeById(id).category===d.rel}))return bad("Religious did not keep only the churches");
      var ch=ph.querySelector(".fdm-chn");if(!ch)return bad("the map has no chapter to tap");d.sec=ch.dataset.fdmsec;gsTap('.fdm-chn[data-fdmsec="'+d.sec+'"]');return gsWait(250)}).then(function(r){if(Array.isArray(r))return r;
      if(ui.findFilter.sec!==d.sec)return bad("the chapter did not filter to its section");var f=ph.querySelector(".fd-q");f.blur();return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      d.pill=(ph.querySelector(".mn-search .fd-pill")||{}).textContent||"";if(!d.pill)return bad("the closed field shows no filter pill");d.dim=!findCatOk(placeById("castle_hill"));
      return fsPut([true,"the loupe followed the finger ("+d.a.x.toFixed(2)+" → "+d.b.x.toFixed(2)+" m), stayed, moved "+d.fine.toFixed(3)+" m for 30 pt inside, + to "+Math.round(d.z.ppm)+" pt a metre, the field kept its focus; "+d.pick+" opened its card"+(d.docked?" docked, its pointer lit":"")+"; Religious "+d.count+" kept "+d.rows.length+" rows; chapter "+d.sec+"; pill “"+d.pill+"”",d])})}});

/* Your own route tested in the prototype (round P10.7d; Lab only): fs_go hearts three places in Explore, opens My list from its pill by
   the search field and presses Go; fs_reorder drags a row by its handle (a finger's pointer events), presses Move down, then Let Azu order
   it. Each starts from fsSetup (nothing in My list, the scale verified, standing at Castle hill) and puts the visitor's route back. */
var MNSC={k:null};
function mnSetup(){fsSetup();MNSC.k={mine:JSON.stringify(P.myRoute),rt:JSON.stringify(P.routeTime)};P.myRoute={order:"plan",ids:[],roles:{}};P.routeTime={};mineSheetClose(true)}
function mnPut(r){var k=MNSC.k||{};mineSheetClose(true);rtEndRoute("the scene");rtLeadHide();if(k.mine)P.myRoute=JSON.parse(k.mine);if(k.rt)P.routeTime=JSON.parse(k.rt);ui.mine.said="";MNSC.k=null;return fsPut(r)}
/* hearts places in Explore › Places (their ♥), in the order given */
function mnHeart(ids){goScreen("explore",{stop:"closed"});renderPhone(false);var n=0;ids.forEach(function(id){var h=ph.querySelector('[data-xpplace="'+id+'"] [data-fav]');if(h&&gsTouch(h))n++});return n}
/* the sheet's rows, in order */
function mnRows(){return[].map.call(ph.querySelectorAll(".mine-sheet [data-mineplace]"),function(e){return e.dataset.mineplace})}
AGSCENES.push({id:"fs_go",where:"wall",label:"Your own route · heart three places, open My list: its planner's order live, the passive line and the line on the wall; Go",
  q:T("nothing: in Explore › Places hearts the Domed church, the Ribeira Palace and the Twin-tower church; on the wall taps My list's pill, reads the rows, then Go",
    "nada: em Explorar › Lugares põe ♥ na Igreja da cúpula, no Paço da Ribeira e na Igreja das duas torres; na parede toca na pílula de A minha lista, lê as linhas e depois Ir"),
  expect:T("The pill by the search field says 3; the sheet lists the three places in the planner's order from where the visitor stands (not the order they were hearted), each with its minutes, a line with the minutes, the walking and the first place, and the route's line on the wall in that order; Go starts Your route at once with Azu's start line naming the first place.",
    "A pílula junto ao campo de pesquisa diz 3; a folha mostra os três lugares pela ordem do planeador a partir de onde o visitante está (não pela ordem dos ♥), cada um com os seus minutos, uma linha com os minutos, a caminhada e o primeiro lugar, e a linha da rota na parede nessa ordem; Ir começa logo A sua rota, com a frase de início do Azu a nomear o primeiro lugar."),
  setup:mnSetup,
  act:function(){var d={},bad=function(why){return mnPut([false,why,d])},ids=["domed_church","ribeira_palace","twin_tower_church"];
    d.hearted=mnHeart(ids);if(d.hearted!==3||P.favourites.join()!==ids.join())return Promise.resolve(bad("the three ♥ did not fill My list ("+P.favourites.join()+")"));
    goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("castle_hill");var pill=ph.querySelector('.mn-search [data-mine="open"]');d.pill=pill?pill.getAttribute("aria-label"):"";
    if(!pill||!/3/.test(d.pill))return Promise.resolve(bad("Main AR shows no My list pill with 3"));gsTouch(pill);
    return gsWait(400).then(function(){d.rows=mnRows();d.plan=minePlan().order;d.line=(ph.querySelector(".mine-sheet .mine-line")||{}).textContent||"";var W=rtWayState();d.way=W?W.R.state.order:null;
      if(d.rows.join()!==d.plan.join()||d.rows.join()===ids.join())return bad("the rows are not the planner's order ("+d.rows.join()+" vs "+d.plan.join()+")");
      if(!/min/.test(d.line)||d.line.toLowerCase().indexOf(rtName(d.plan[0]).toLowerCase())<0||!/ m /.test(d.line))return bad("the passive line lacks the minutes, the walking or the first place ("+d.line+")");
      if(!d.way||d.way.join()!==d.plan.join())return bad("the line on the wall does not show the plan");
      gsTap('.mine-sheet [data-mine="go"]');return twUntil(function(){return ui.route&&ui.route.id==="mine"&&ui.route.entry},8000)}).then(function(r){if(Array.isArray(r))return r;var R=ui.route;d.entry=R?R.entry:"";d.order=R?R.state.order:[];
      if(!r||d.entry!==rtFill(TXT("mine_start"),[null,null,rtName(d.order[0])])||d.order.join()!==d.plan.join()||ph.querySelector(".mine-sheet"))return bad("Go did not start Your route in the plan's order with its start line ("+d.entry+")");
      return mnPut([true,"the pill said “"+d.pill+"”; the rows "+d.rows.map(rtName).join(", ")+" (hearted "+ids.map(rtName).join(", ")+"); “"+d.line+"”; Go: “"+d.entry+"”",d])})}});
AGSCENES.push({id:"fs_reorder",where:"wall",label:"Your own route · drag a stop by its handle to the top, Move down, then Let Azu order it (the walking it saves)",
  q:T("nothing: with three places in My list, opens its sheet, drags the last row's handle to the top, presses the first row's Move down, then Let Azu order it",
    "nada: com três lugares em A minha lista, abre a folha, arrasta a pega da última linha para o topo, carrega em Descer na primeira linha e depois em Deixar o Azu ordenar"),
  expect:T("The row follows the finger and lands first; the order is now the visitor's (kept), with Let Azu order it and the walking the visitor's order adds; Move down moves a row one place; Let Azu order it brings back the planner's order and Azu says it walks less.",
    "A linha segue o dedo e fica em primeiro; a ordem passa a ser a do visitante (mantida), com Deixar o Azu ordenar e a caminhada que a ordem do visitante acrescenta; Descer move uma linha um lugar; Deixar o Azu ordenar repõe a ordem do planeador e o Azu diz que anda menos."),
  setup:mnSetup,
  act:function(){var d={},bad=function(why){return mnPut([false,why,d])};P.favourites=["ribeira_palace","twin_tower_church","domed_church"];emit("favourites.changed");rfsStand("castle_hill");mineSheetOpen();
    return gsWait(400).then(function(){d.r0=mnRows();var g=ph.querySelectorAll(".mine-sheet [data-minedrag]"),last=g[g.length-1],rows=ph.querySelectorAll(".mine-sheet [data-minek]");if(!last||rows.length!==3)return bad("the sheet has no handles");
      var dy=rows[0].getBoundingClientRect().top-rows[2].getBoundingClientRect().top-8;gsTouch(last,dy);return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      d.r1=mnRows();d.own=(ph.querySelector(".mine-sheet .mine-own")||{}).textContent||"";d.x=mineExtra();
      if(d.r1[0]!==d.r0[2]||P.myRoute.order!=="mine"||routeKind(rtRoute("mine"))!=="kept"||d.own.indexOf(TXT("mine_letazu"))<0)return bad("the drag did not move the last row first and keep the visitor's order ("+d.r1.join()+", "+P.myRoute.order+")");
      if(d.x.extra>=0.5&&d.own.indexOf(fmtNum(Math.round(d.x.extra)))<0)return bad("the walking the visitor's order adds is not said ("+d.own+")");
      gsTap('.mine-sheet [data-mine="down"][data-minei="0"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.r2=mnRows();
      if(d.r2[1]!==d.r1[0]||d.r2[0]!==d.r1[1])return bad("Move down did not move the first row one place ("+d.r2.join()+")");
      gsTap('.mine-sheet [data-mine="letazu"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.r3=mnRows();d.said=(ph.querySelector(".mine-sheet .mine-said")||{}).textContent||"";
      if(P.myRoute.order!=="plan"||d.r3.join()!==minePlan().order.join()||d.said!==TXT("mine_letazu_said")||ph.querySelector(".mine-sheet .mine-own"))return bad("Let Azu order it did not bring back the planner's order with Azu's word ("+d.r3.join()+")");
      return mnPut([true,"dragged "+rtName(d.r0[2])+" first (“"+d.own+"”); Move down: "+d.r2.map(rtName).join(", ")+"; Let Azu order it: "+d.r3.map(rtName).join(", ")+" (“"+d.said+"”)",d])})}});
