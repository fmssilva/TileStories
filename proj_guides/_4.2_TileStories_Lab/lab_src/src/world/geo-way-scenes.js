/* Ask the guide's console scenes for the map round (round 80 % · The map, calls 178, 199; study _4.10 M5-M7, M9-M11, M13, M14, M16), each
   through the developer's and the visitor's own controls, checking what the phone shows:
   - geo_here: ✦ › Today's city: You are here at the wall's right end (the museum, 3 km past it); during a tour of the wall, the strip's
     museum mark; a place tapped: its badge without the arrow while the facing is not verified; Places › The wall › Georeference ›
     Facing verified On (a real click): the arrow, turned by the bearing minus the facing;
   - geo_go: the card's Map today page: Directions opens Go see it (the guide's line); Settings › Maps app Ask offers Google, Apple and the phone's own map app (geo:); the
     URL carries only the destination; Save it for later puts it in My list and on the visit card's To see in the city; never during a tour
     step;
   - geo_city: the search's map › Today's city: the static map, the band, the pins, You at the edge; a pin's summary (the strip shares the
     pick); Show me on the wall;
   - geo_rise: Today's city › City in 3D: the city rises out of the tiles cell by cell, its credit shows; Reduce Motion: a cross-fade;
   - geo_wipe: the 1755 step's scene: act 3 draws the new grid over the region, act 4 wipes from the photo to today's city;
   - geo_quiz: the rally asks Where is this today?: its answer box where the georeference puts the station; held in the ring, right;
   - st_more: the palace's card: its Stories section shows 3, then More stories ›, which opens Explore › Stories at the place's section. */
var GWSC={};
function gwsSetup(){ctsSetup();GWSC.v=D.wall.geo.site.verified;GWSC.maps=P.prefs.maps;GWSC.fav=P.favourites.slice();GWSC.later=P.cityLater.slice();ui.gw.dry=true;ui.gw.saidArrow=false}
function gwsPut(){D.wall.geo.site.verified=GWSC.v;P.prefs.maps=GWSC.maps;P.favourites=GWSC.fav||[];P.cityLater=GWSC.later||[];ui.gw.dry=false;gwGoClose();tapClose();ui.cityPick=null;if(ui.view!=="main")goScreen("main",{stop:"closed"});
  if(typeof capClose==="function")capClose()}
function gwsEnd(r){gwsPut();return gsgEnd(r)}

AGSCENES.push({id:"geo_here",where:"wall",label:"From the wall to the city · You are here at the wall's end; the strip's museum mark; a tapped place's badge, its arrow only once the facing is verified",
  q:T("nothing: opens Today's city, starts the tour of the wall, taps a place, then sets Facing verified On in Places › The wall › Georeference","nada: abre A cidade de hoje, começa a visita da parede, toca num lugar e depois liga Orientação verificada em Locais › A parede › Georreferência"),
  expect:T("You are here at the wall's right end: the museum, 3 km past it; the strip marks the museum at its end; the tapped place shows how far it is, and the arrow only once the facing is verified.","Está aqui na ponta direita da parede: o museu, a 3 km; a faixa marca o museu na ponta; o lugar tocado mostra a distância, e a seta só quando a orientação está verificada."),
  setup:function(){gwsSetup();D.wall.geo.site.verified=false},
  act:function(){var d={},bad=function(why){return gwsEnd([false,why,d])};
    return gsgOpen().then(function(ok){var h=ph.querySelector(".gw-here");d.here=h?h.textContent:"";d.cls=h?h.className:"";if(!ok||!/past this end/.test(d.here)||!/gw-here--right/.test(d.cls))return bad("You are here is not at the wall's right end ("+JSON.stringify(d)+")");
      mlClose();rtStart("wall_tour",{why:"the scene",from:"start",pose:true});return twUntil(function(){return!!ph.querySelector(".wstrip .ws-museum")},9000)}).then(function(r){if(Array.isArray(r))return r;d.strip=r;if(!r)return bad("the strip shows no museum mark");
      rtEndRoute("the scene");if(G.on)stopTour();goScreen("main",{stop:"closed"});renderPhone(false);mainLookAt(0.6,0.75);tapOpen("twin_tower_church");return twUntil(function(){return!!ph.querySelector(".gw-dir")},4000)}).then(function(r){if(Array.isArray(r))return r;
      var b=ph.querySelector(".gw-dir");d.badge0=b?b.textContent:"";d.arrow0=!!ph.querySelector(".gw-dir .gw-dir__arrow");if(!b||d.arrow0||!/km/.test(d.badge0))return bad("before the facing is verified the badge must show the distance without the arrow ("+JSON.stringify(d)+")");
      ui.tab="places";ui.level=9;ui.op["wall:geo"]=true;renderAll(false);var c=ed.querySelector('[data-set="@D.wall.geo.site.verified"][data-v="true"]');if(!c)return bad("no Facing verified control");c.click();return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      ui.op["wall:geo"]=false;renderAll(false);goScreen("main",{stop:"closed"});renderPhone(false);tapOpen("twin_tower_church");return twUntil(function(){return!!ph.querySelector(".gw-dir .gw-dir__arrow")},4000)}).then(function(r){if(Array.isArray(r))return r;
      var a=ph.querySelector(".gw-dir .gw-dir__arrow"),w=gwWay(placeById("twin_tower_church"));d.angle=a?+a.dataset.angle:null;d.want=w.angle;d.verified=D.wall.geo.site.verified;
      if(!a||d.angle!==w.angle||!(d.verified===true||d.verified==="true"))return bad("the verified facing did not show the arrow at bearing minus facing ("+JSON.stringify(d)+")");
      return gwsEnd([true,"“"+d.here.trim()+"”; the strip's museum mark; the badge “"+d.badge0.trim()+"” without the arrow, then the arrow at "+d.angle+"° (bearing "+w.bearing+"° − facing "+D.wall.geo.site.facing_deg+"°)",d])})}});

AGSCENES.push({id:"geo_go",where:"wall",label:"From the wall to the city · Go see it from the card's map: the maps app with only the destination; Save it for later on the visit card; never in a tour step",
  q:T("nothing: opens the palace's Map today, presses Directions, Google Maps, Save it for later, then the visit card; then tries again during a tour step","nada: abre o Mapa de hoje do paço, carrega em Direções, Google Maps, Guardar para depois e depois o cartão da visita; depois tenta durante um passo da visita"),
  expect:T("The sheet with the guide's line; Google Maps opens a URL with only the destination; saved, the place is in My list and on the visit card under To see in the city; during a tour step no Go see it is offered.","A folha com a frase do guia; o Google Maps abre um URL só com o destino; guardado, o lugar fica na Minha lista e no cartão da visita em Para ver na cidade; durante um passo da visita não há Ir ver."),
  setup:function(){gwsSetup();P.prefs.maps="ask";P.cityLater=[];P.favourites=P.favourites.filter(function(x){return x!=="ribeira_palace"})},
  act:function(){var d={},bad=function(why){return gwsEnd([false,why,d])};pointOpen("painting");pageOpen("today_map");renderPhone(false);
    return twUntil(function(){return!!ph.querySelector('.tmap-real [data-gwgo],[data-gwgo$="|card"]')},5000).then(function(ok){d.map=!!ph.querySelector(".tmap-real img");if(!ok||!d.map)return bad("the card's Map today has no real map with Directions");
      gsTap('[data-gwgo$="|card"]');return twUntil(function(){return!!ph.querySelector(".gw-go")},3000)}).then(function(r){if(Array.isArray(r))return r;d.btns=[].map.call(ph.querySelectorAll(".gw-go [data-gwopen]"),function(x){return x.dataset.gwopen}).join();
      if(d.btns!=="google,apple,geo")return bad("Ask does not offer Google, Apple and the phone's own map app ("+d.btns+")");gsTap('.gw-go [data-gwopen="google"]');d.url=ui.gw.url;var at=placeTodaySpot(placeById("ribeira_palace"));
      if(!/^https:\/\/www\.google\.com\/maps\/dir\/\?api=1&destination=/.test(d.url)||/origin|saddr|daddr=Current/i.test(d.url)||d.url.indexOf(String(at.lat))<0)return bad("the URL is not destination-only ("+d.url+")");
      gsTap('.gw-go [data-gwsave]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.fav=favOn("ribeira_palace");d.later=P.cityLater.slice();if(!d.fav||d.later.indexOf("ribeira_palace")<0)return bad("Save it for later did not reach My list and the visit's list");
      gwGoClose();goScreen("main",{stop:"closed"});renderPhone(false);vcLast={};capDemo("card");return twUntil(function(){return!!vcLast.rows},8000)}).then(function(r){if(Array.isArray(r))return r;d.rows=(vcLast.rows||[]).slice();d.city=vcLast.city;
      if(d.rows.indexOf("city")<0||!d.city||!/Praça do Comércio/.test(d.city.names.join()))return bad("the visit card has no To see in the city ("+JSON.stringify(d)+")");if(typeof capClose==="function")capClose();
      G.on=true;d.inStep=gwGoOpen("ribeira_palace","card");G.on=false;if(d.inStep)return bad("Go see it opened during a tour step");
      return gwsEnd([true,"Directions → the sheet (Google · Apple); the URL “"+d.url+"”; saved: My list and the visit card's To see in the city ("+d.city.names.join(", ")+"); none in a tour step",d])})}});

AGSCENES.push({id:"geo_city",where:"wall",label:"Today's city · the search's map switched to Today's city: the static map, the band, the pins, You; a pin's summary; Show me on the wall",
  q:T("nothing: opens the search's map, switches it to Today's city, taps a pin, then Show me on the wall","nada: abre o mapa da pesquisa, muda para A cidade de hoje, toca num alfinete e depois em Mostrar na parede"),
  expect:T("Today's map of the section with the painting's stretch of river as a band, numbered sections, each place's pin and You at the edge; a pin opens its summary; Show me on the wall turns the wall to it.","O mapa de hoje da secção com o troço de rio da pintura como uma faixa, as secções numeradas, o alfinete de cada lugar e Está aqui na margem; um alfinete abre o seu resumo; Mostrar na parede vira a parede para ele."),
  setup:function(){gwsSetup()},
  act:function(){var d={},bad=function(why){return gwsEnd([false,why,d])};goScreen("main",{stop:"closed"});renderPhone(false);mainOpenSearch();
    return twUntil(function(){return!!ph.querySelector('[data-csswitch="city"]')},4000).then(function(ok){if(!ok)return bad("the search's map has no Today's city switch");gsTap('[data-csswitch="city"]');return twUntil(function(){return ui.view==="city"&&!!ph.querySelector(".cs-map img")},4000)}).then(function(r){if(Array.isArray(r))return r;
      d.view=ui.view;d.pins=ph.querySelectorAll(".cs-pin").length;d.band=!!ph.querySelector(".cs-band");d.secs=ph.querySelectorAll(".cs-sec").length;d.you=(ph.querySelector(".cs-you")||{}).className||"";d.credit=(ph.querySelector(".cs-credit")||{}).textContent||"";
      if(!r||d.pins<4||!d.band||d.secs<1||!/is-edge/.test(d.you)||!/OpenStreetMap/.test(d.credit))return bad("Today's city is not drawn ("+JSON.stringify(d)+")");
      gsTap('.cs-pin[data-cspin="twin_tower_church"]');return twUntil(function(){return!!ph.querySelector(".cs-pick")},3000)}).then(function(r){if(Array.isArray(r))return r;d.pick=(ph.querySelector(".cs-pick")||{}).textContent||"";d.strip=ui.wstPick;
      if(!r||!/São Paulo/.test(d.pick)||d.strip!=="twin_tower_church")return bad("the pin's summary did not open, or the strip does not share the pick ("+JSON.stringify(d)+")");
      gsTap('[data-csshow="twin_tower_church"]');return twUntil(function(){return ui.view==="main"&&ui.tap&&ui.tap.id==="twin_tower_church"},4000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Show me on the wall did not turn the wall to the place");
      return gwsEnd([true,d.pins+" pins, the band with "+d.secs+" section(s), You at the edge; the pick “"+d.pick.slice(0,60)+"” (the strip's too); Show me on the wall → the place in focus",d])})}});

AGSCENES.push({id:"geo_rise",where:"wall",label:"Today's city · City in 3D: today's city rises out of the tiles along the tile grid; Reduce Motion: a cross-fade",
  q:T("nothing: opens Today's city, presses City in 3D; then again with Reduce Motion","nada: abre A cidade de hoje e carrega em Cidade em 3D; depois outra vez com Reduzir movimento"),
  expect:T("The white-glaze city with its cobalt edges rises cell by cell out of the tiles, its credit in the bar; with Reduce Motion it cross-fades in.","A cidade em vidrado branco com arestas de cobalto ergue-se célula a célula dos azulejos, com o crédito na barra; com Reduzir movimento aparece num esbatido."),
  setup:function(){gwsSetup()},
  act:function(){var d={},bad=function(why){return gwsEnd([false,why,d])},ks=[];
    var rise=function(rm){return gsgOpen().then(function(ok){if(!ok)return false;if(rm)twMotion("reduced");ks=[];var iv=setInterval(function(){if(RISE.k!=null)ks.push(Math.round(RISE.k*100)/100)},80);RISE.k=null;gsTap('.ml-bar [data-ml="city3d"]');
      return twUntil(function(){return RISE.k>=1},14000).then(function(r){clearInterval(iv);return r})})};
    return rise().then(function(ok){d.full={ks:ks.filter(function(v,i){return v>0&&v<1&&ks.indexOf(v)===i}).length,form:RISE.form,bar:(ph.querySelector(".ml-bar")||{}).textContent||""};
      if(!ok||d.full.ks<4||d.full.form!=="full"||!/City in 3D: ©/.test(d.full.bar))return bad("the city did not rise along the grid with its credit ("+JSON.stringify(d)+")");
      ui.city.layers.city3d=false;gsgEnd([true,""]);return gsWait(600).then(function(){ctsSetup();return rise(true)})}).then(function(r){if(Array.isArray(r))return r;d.rm={form:RISE.form};twMotion("");ui.city.layers.city3d=false;
      if(!r||d.rm.form!=="reduced")return bad("Reduce Motion did not cross-fade ("+JSON.stringify(d)+")");
      return gwsEnd([true,"the city rose over "+d.full.ks+" frames with its credit; Reduce Motion: its cross-fade",d])})}});

AGSCENES.push({id:"geo_wipe",where:"wall",label:"The city through time · act 3 draws the new grid over the old city; act 4 wipes from the photo to today's city from the painter's eye",
  q:T("nothing: starts the palace's tour at its 1755 step and presses Show me","nada: começa a visita do paço no passo de 1755 e carrega em Mostra-me"),
  expect:T("As the arcades rise, today's streets draw over the region, tagged Reconstruction · from the 1756 plan; in today's act the photo comes, then a wipe crosses to today's city from the painter's eye.","Enquanto as arcadas sobem, as ruas de hoje desenham-se sobre a região, com Reconstituição · segundo o plano de 1756; no ato de hoje vem a fotografia e depois uma cortina passa para a cidade de hoje vista pelo pintor."),
  setup:function(){gwsSetup()},
  act:function(){var d={grid:0,wipes:[]},bad=function(why){return gwsEnd([false,why,d])};wsDemo();twUntil(function(){return!!ui.wt},4000).then(function(){if(ui.wt)wtPose(wtPlace())});
    return twUntil(function(){return G.scene&&!G.scene.sc.kind&&G.scene.phase==="offer"&&ph.querySelector('[data-ws="show"]')},40000).then(function(r){if(!r)return bad("the 1755 step offered no scene");d.shows=actOf(G.scene.sc,"today").shows;gsTap('[data-ws="show"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},4000)}).then(function(r){if(Array.isArray(r))return r;
      G.scene.speed=6;var iv=setInterval(function(){d.grid=Math.max(d.grid,RISE.grid||0);if(RISE.wipe!=null)d.wipes.push(Math.round(RISE.wipe*100)/100)},60);
      return twUntil(function(){return!G.scene||G.scene.phase==="slider"},60000).then(function(ok){clearInterval(iv);return ok})}).then(function(r){if(Array.isArray(r))return r;var mid=d.wipes.filter(function(v,i){return v>0&&v<1&&d.wipes.indexOf(v)===i}).length;d.mid=mid;d.max=Math.max.apply(null,[0].concat(d.wipes));d.wipes=d.wipes.length;
      if(!r||!(d.grid>0.5)||!(RISE.gridN>0)||mid<3||d.max<1||d.shows!=="both")return bad("the grid or the wipe did not play ("+JSON.stringify(d)+")");
      return gwsEnd([true,"act 3: the grid drawn ("+RISE.gridN+" streets in the region); act 4: the photo, then the wipe over "+mid+" frames to today's city",d])})}});

AGSCENES.push({id:"geo_quiz",where:"wall",label:"Where is this today? · the rally asks where the Cais do Sodré station stands today; the answer held in the ring",
  q:T("nothing: starts the rally on Where is this today? and holds the station's spot in the ring","nada: começa o rally com Onde fica isto hoje? e segura o sítio da estação no anel"),
  expect:T("The question names today's station; its spot is where the georeference puts it, as wide as the fit's error; held in the ring, the answer is right and its explanation follows.","A pergunta nomeia a estação de hoje; o seu sítio é onde a georreferência o põe, com a largura do erro do ajuste; segurado no anel, a resposta está certa e segue-se a explicação."),
  setup:function(){gwsSetup();TWSC.wr={rr:(rallyGame()||{}).route,rs:(rallyGame()||{}).shown,ra:P.prefs.rallyAlong,len:P.profile.length}},
  act:function(){var d={},bad=function(why){gwsPut();return wrPut([false,why,d])};if(!rallyStart("the scene",{n:1,at:"today:cais_sodre"}))return bad("the rally did not start on the question");
    return twUntil(function(){return ui.rally&&ui.rally.phase==="ask"},10000).then(function(ok){d.q=ui.rally&&ui.rally.it.q;d.ok=ui.rally&&ui.rally.it.ok[0];d.box=wqAnsBox("today:cais_sodre");if(!ok||d.ok!=="today:cais_sodre"||!/Cais do Sodré/.test(d.q||"")||!d.box)return bad("the rally does not ask Where is this today? ("+JSON.stringify(d)+")");
      wrAim("today:cais_sodre");return twUntil(function(){return ui.rally&&ui.rally.phase==="done"},12000)}).then(function(r){if(Array.isArray(r))return r;d.verdict=ui.rally&&ui.rally.verdict;
      if(!r||!d.verdict||d.verdict.ok!==true)return bad("holding the station's spot was not right ("+JSON.stringify(d)+")");
      gwsPut();return wrPut([true,"“"+String(d.q).slice(0,70)+"…”; its box "+Math.round(d.box.x1-d.box.x0)+" units wide at the station's spot; held in the ring: right",d])})}});

AGSCENES.push({id:"st_more",where:"wall",label:"Stories · the palace's card shows its 3 nearest stories, then More stories ›, which opens Explore › Stories at the place's section",
  q:T("nothing: opens the palace's card, then presses More stories","nada: abre o cartão do paço e carrega em Mais histórias"),
  expect:T("Three stories under the picture, the palace's own first, then More stories (n) ›; it opens Explore with the shelf at the palace's section.","Três histórias sob a imagem, primeiro as do paço, depois Mais histórias (n) ›; abre o Explorar com a estante na secção do paço."),
  setup:function(){gwsSetup();storyMemReset();pointOpen("painting");goScreen("main",{stop:"full"});renderPhone(false)},
  act:function(){var d={},bad=function(why){return gwsEnd([false,why,d])};
    return twUntil(function(){return!!ph.querySelector(".st-shelf")},4000).then(function(ok){var rows=[].map.call(ph.querySelectorAll(".st-shelf [data-xpstory]"),function(x){return x.dataset.xpstory});d.rows=rows;d.more=(ph.querySelector("[data-stmore]")||{}).textContent||"";
      var all=stCardStories("painting").length;d.all=all;if(!ok||rows.length!==3||all<=3||!/More stories \(\d+\)/.test(d.more))return bad("the card's Stories section does not show 3 and More stories ("+JSON.stringify(d)+")");
      gsTap("[data-stmore]");return twUntil(function(){return ui.view==="explore"&&!!ph.querySelector(".xp-st")},4000)}).then(function(r){if(Array.isArray(r))return r;d.view=ui.view;if(!r)return bad("More stories did not open Explore › Stories");
      return gwsEnd([true,"3 of "+d.all+" ("+d.rows.join(", ")+"), “"+d.more.trim()+"” → Explore › Stories",d])})}});
