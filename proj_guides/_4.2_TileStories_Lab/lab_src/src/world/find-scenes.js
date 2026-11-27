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

