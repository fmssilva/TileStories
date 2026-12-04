/* The facets, the graph and the medals tested in the prototype (round P10.7f; study _4.7 §9's P10.7f row; Lab only), and round P10.7g's
   moments, pace and asks (sg_stop, ask_quiz, ask_pace, sg_fun, at this file's end): the scenes press
   what the developer presses. sg_graph works the Editor's Linked places accordion with real clicks (Places › 3.3.1: a row's Confirm and
   Hide, each one Undo step, both undone at the end); md_lost opens cards from the wall as a visitor does (a tap on the place, the card's
   button) and watches the themed medals stamp in the album. */
var SGSC={};
/* the Editor on a place's Identity with its Linked places open (the place edited: its POI item open) */
function sgScOpen(id){var p=placeById(id);ui.tab="places";ui.m.place=id;Object.keys(ui.op).forEach(function(k){if(/^(poi:|sg:)/.test(k))ui.op[k]=false});ui.op["n:3.3.1"]=true;ui.op["pl:links"]=true;
  /* a point with a card is edited as its POI item (the palace: the point "painting"), a place on the wall as its own item */
  if(p&&p.point){ui.m.place=null;if((ui.m.poi||"painting")!==p.point)pointOpen(p.point);ui.op["poi:"+p.point]=true}else ui.op["poi:"+id]=true;renderAll(false)}
/* a row's line (its summary's words) and its element */
function sgScRow(from,to){return ed.querySelector('details[data-fo="sg:'+from+':'+to+'"]')}
function sgScLine(from,to){var d=sgScRow(from,to),s=d&&d.querySelector(":scope > summary");return s?s.textContent.replace(/\s+/g," ").trim():""}
/* a row opened with a real click on its line, then one of its buttons pressed */
function sgScPress(from,to,kind){var d=sgScRow(from,to);if(!d)return false;if(!d.open){var s=d.querySelector(":scope > summary");if(s)s.click()}
  var b=ed.querySelector('[data-sgdo="'+kind+"|"+from+"|"+to+'"]');if(!b){ui.op["sg:"+from+":"+to]=true;renderEditor();b=ed.querySelector('[data-sgdo="'+kind+"|"+from+"|"+to+'"]')}if(!b)return false;b.click();return true}
AGSCENES.push({id:"sg_graph",where:"wall",label:"Linked places · the palace's: the twin church \"Same architect · Filippo Terzi\", to glance at; Confirm: the mark goes; Hide the domed church on the castle: struck through, the castle's links change; Undo each",
  q:T("nothing: opens Places › the palace › Identity › Linked places, opens the twin church's row and presses Confirm; then the castle's, the domed church's row, Hide; then Undo twice",
    "nada: abre Locais › o paço › Identidade › Lugares ligados, abre a linha da igreja das duas torres e carrega em Confirmar; depois a do castelo, a da igreja da cúpula, Esconder; depois Anular duas vezes"),
  expect:T("The palace's three rows: its two own links first, then the Twin-tower church with \"Same architect · Filippo Terzi\" and \"to glance at\". Confirm takes the mark away (one Undo step). On the castle, Hide strikes the domed church through and its Linked places change; two Undos bring both back.",
    "As três linhas do paço: as suas duas ligações primeiro, depois a Igreja das duas torres com \"Same architect · Filippo Terzi\" e \"to glance at\". Confirmar tira a marca (um passo de Anular). No castelo, Esconder risca a igreja da cúpula e os seus Lugares ligados mudam; duas vezes Anular repõe ambos."),
  setup:function(){twSetup();SGSC.k={tab:ui.tab,links:JSON.stringify(D.wall.pois.map(function(p){return p.links||[]})),aud:P.profile.audience,place:ui.m&&ui.m.place};P.profile.audience="expert";emit("profileChanged","audience")},
  act:function(){var d={},put=function(r){var k=SGSC.k||{};if(k.links){var L=JSON.parse(k.links);D.wall.pois.forEach(function(p,i){p.links=L[i]})}ui.tab=k.tab||ui.tab;if(ui.m)ui.m.place=k.place||null;
      if(k.aud&&k.aud!==P.profile.audience){P.profile.audience=k.aud;emit("profileChanged","audience")}SGSC.k=null;renderAll(false);return twPut(r)},bad=function(why){return put([false,why,d])};
    sgScOpen("ribeira_palace");return gsWait(300).then(function(){d.rows=[].map.call(ed.querySelectorAll('[data-fo="pl:links"] details[data-fo^="sg:ribeira_palace:"]'),function(x){return x.dataset.fo.split(":")[2]});
      d.twin=sgScLine("ribeira_palace","twin_tower_church");
      if(d.rows.slice(0,3).join()!=="arched_gate,castle_hill,twin_tower_church")return bad("the palace's Linked places are not its two own links, then the twin church ("+d.rows.join()+")");
      if(d.twin.indexOf("Same architect · Filippo Terzi")<0||d.twin.indexOf("to glance at")<0)return bad("the twin church's row does not say Same architect · Filippo Terzi, to glance at ("+d.twin+")");
      d.u0=undoCan().undo;if(!sgScPress("ribeira_palace","twin_tower_church","confirm"))return bad("no Confirm on the twin church's row");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      d.twin2=sgScLine("ribeira_palace","twin_tower_church");d.u1=undoCan().undo;
      if(d.twin2.indexOf("to glance at")>=0||d.twin2.indexOf("confirmed")<0)return bad("Confirm did not take the mark away ("+d.twin2+")");if(d.u1!==d.u0+1)return bad("Confirm was not one Undo step ("+d.u0+" → "+d.u1+")");
      d.c0=placeLinks(placeById("castle_hill"),"expert").top.map(function(e){return linkOther(e,"castle_hill")});sgScOpen("castle_hill");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      if(!sgScPress("castle_hill","domed_church","hide"))return bad("no Hide on the domed church's row of the castle");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      var row=sgScRow("castle_hill","domed_church");d.dome=sgScLine("castle_hill","domed_church");d.struck=!!(row&&row.querySelector(":scope > summary s"));d.u2=undoCan().undo;
      d.c1=placeLinks(placeById("castle_hill"),"expert").top.map(function(e){return linkOther(e,"castle_hill")});
      if(!d.struck||d.dome.indexOf("hidden")<0)return bad("Hide did not strike the domed church through ("+d.dome+")");if(d.c1.indexOf("domed_church")>=0||d.c1.join()===d.c0.join())return bad("the castle's Linked places did not change ("+d.c0.join()+" → "+d.c1.join()+")");
      if(d.u2!==d.u1+1)return bad("Hide was not one Undo step");var u=document.getElementById("undo");u.click();return gsWait(200).then(function(){u.click();return gsWait(300)})}).then(function(r){if(Array.isArray(r))return r;
      d.back=[linkState(placeLinks(placeById("ribeira_palace"),"expert").top[2]),placeLinks(placeById("castle_hill"),"expert").top.map(function(e){return linkOther(e,"castle_hill")}).join()];
      if(d.back[0]!=="glance"||d.back[1]!==d.c0.join())return bad("two Undos did not bring both back ("+d.back.join(" · ")+")");
      return put([true,"the palace: "+d.rows.join(", ")+"; the twin church “"+d.twin.slice(0,80)+"” → Confirm: “"+d.twin2.slice(0,60)+"”; the castle "+d.c0.join(", ")+" → Hide the domed church (struck): "+d.c1.join(", ")+"; two Undos: back",d])})}});
/* md_lost: a visitor in Fun and Playful (stickers on), nothing found; each place opened from the wall (its tap, then the card's Story) */
function mdScOpen(id){tapOpen(id);return gsWait(450).then(function(){gsTap('.tapc [data-tapact="card"]');return gsWait(600)}).then(function(){var q=(ui.sticker?[ui.sticker.it]:[]).concat(ui.stickerQ||[]).map(function(it){return it.entry||it.kind+":"+(it.p?it.p.id:"")});
  goScreen("main",{stop:"closed"});renderPhone(false);return q.join(" > ")})}
AGSCENES.push({id:"md_lost",where:"wall",label:"Medals · open the palace and the twin church: Lost in 1755 is stamped (its sticker, the album's tile); then the gate: Survivor of 1755",
  q:T("nothing: taps the palace on the wall and opens its card, then the twin church's; opens the album; then taps the Arched gate and opens its card",
    "nada: toca no paço na parede e abre o cartão, depois o da igreja das duas torres; abre o álbum; depois toca na porta em arco e abre o cartão"),
  expect:T("The palace gives Royal Power; with the twin church, both lost in 1755, Lost in 1755 is stamped (its sticker), and the album's Stamps show it earned; the gate, intact in 1755, gives Survivor of 1755.",
    "O paço dá Poder Real; com a igreja das duas torres, ambos perdidos em 1755, Perdido em 1755 é carimbado (o seu autocolante), e os Selos do álbum mostram-no ganho; a porta, intacta em 1755, dá Sobrevivente de 1755."),
  setup:function(){twSetup();SGSC.m={found:P.found.slice(),aud:P.profile.audience,theme:P.profile.theme,on:D.app.album.on,poi:ui.m&&ui.m.poi||"painting"};P.found=[];D.app.album.on="playful";P.profile.audience="fun";setProfile("theme","playful","the scene");emit("profileChanged","audience");setWall("lisbon")},
  act:function(){var d={},put=function(r){var k=SGSC.m||{};P.found=k.found||[];D.app.album.on=k.on||"playful";if(k.poi&&(ui.m.poi||"painting")!==k.poi)pointOpen(k.poi);if(k.theme)setProfile("theme",k.theme,"the scene");if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}SGSC.m=null;ui.sticker=null;return twPut(r)},bad=function(why){return put([false,why,d])};
    return mdScOpen("ribeira_palace").then(function(e){d.p=P.found.slice();if(!albumFound("ribeira_palace")||albumFound("medal:lost1755"))return bad("the palace alone: not stamped, or Lost in 1755 too early ("+d.p.join()+")");
      return mdScOpen("twin_tower_church")}).then(function(r){if(Array.isArray(r))return r;d.t=P.found.slice();d.stk=r;
      if(!albumFound("medal:lost1755"))return bad("the palace and the twin church did not stamp Lost in 1755 ("+d.t.join()+")");
      if(String(d.stk).indexOf("medal:lost1755")<0)return bad("Lost in 1755's sticker was not shown after the place's ("+d.stk+")");
      goScreen("album");renderPhone(false);return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;var t=ph.querySelector('[data-alset="stamps"] [data-alstamp="medal:lost1755"]');d.tile=t?[t.classList.contains("got"),t.textContent.replace(/\s+/g," ").trim()]:null;
      var lk=ph.querySelector('[data-alset="stamps"] [data-alstamp="medal:survivor"]');d.locked=lk?lk.textContent.replace(/\s+/g," ").trim():"";
      if(!d.tile||!d.tile[0]||!/Lost in 1755|Perdido em 1755/.test(d.tile[1]))return bad("the album's Stamps do not show Lost in 1755 earned");
      if(!/came through 1755|atravessou 1755/.test(d.locked))return bad("Survivor of 1755, locked, does not show its hint ("+d.locked+")");
      back();renderPhone(false);return mdScOpen("arched_gate")}).then(function(r){if(Array.isArray(r))return r;d.g=r;
      if(!albumFound("medal:survivor"))return bad("the gate did not stamp Survivor of 1755 ("+P.found.join()+")");
      return put([true,"the palace: "+d.p.join(", ")+"; + the twin church: "+d.t.filter(function(x){return/^medal:/.test(x)}).join(", ")+" (the stickers: "+d.stk+"); the album's tile “"+d.tile[1]+"” (Survivor locked: “"+d.locked+"”); the gate: Survivor of 1755",d])})}});
/* ----- round P10.7g: the moments, the one pace and the in-tour asks, pressed as the developer does (study _4.7 §9's P10.7g row) ----- */
/* the scenes' common state: the visit's memory fresh, the visit's clock at m minutes (the preview bar's +2 min's clock, LAB.rtClock), the
   asks answered none, the ambient offer quick (Look for 1 s: the scene's stand-in for 12 s), the audience; put back by sgsPut */
function sgsSetup(o){twSetup();SGSC.g={clock:LAB.rtClock||0,mem:P.suggest,done:P.asksDone,prefs:JSON.stringify(P.prefs),ints:(P.profile.interests||[]).slice(),aud:P.profile.audience,len:P.profile.length,
    amb:JSON.stringify(D.wall.routeRules.ambient),often:D.wall.offers.often,cap:P.guide.captions,dcap:D.guide.captions,snd:LAB.soundOff,tog:P.profile.together,fav:(P.favourites||[]).slice()};
  P.suggest=sgMemNew();P.asksDone={};P.prefs.rallyAlong="";P.profile.interests=o.ints||[];P.profile.audience=o.aud||"expert";P.profile.length="classic";emit("profileChanged","audience");
  D.wall.routeRules.ambient={on:!!o.amb,s:1};ui.amb.seen={};ui.amb.w=null;D.wall.offers.often=o.often||"sometimes";setWall("lisbon");sgsAt(o.min||0)}
/* a place held in the middle of the view, as a visitor does: the phone turned (a drag of the wall) until the place sits in the view's
   middle, read back after each drag (the camera's central place, guidance/service.js gdCentral) */
function sgsHold(id,n){n=n==null?6:n;var c=gdCentral(),v=camView().pois.filter(function(q){return rtPlaceOfPoint(q.id)===id})[0];if(c&&c.middle&&rtPlaceOfPoint(c.id)===id)return Promise.resolve(true);if(!n)return Promise.resolve(false);
  if(v)twDrag(ph.offsetWidth/2-v.x,ph.offsetHeight*0.45-v.y,6);else rfsStand(id);return gsWait(450).then(function(){return sgsHold(id,n-1)})}
/* the visit's clock set to m minutes since the visit's start */
function sgsAt(m){var Sm=sgMem();Sm.t0=rtNow()-m*60000}
function sgsAdd(m){LAB.rtClock=(+LAB.rtClock||0)+m*60000}
function sgsPut(r){var k=SGSC.g||{};if(ui.route)rtEndRoute("the scene");if(ui.rally)rallyEnd("the scene",true);if(G.scene)sceneEnd("aborted");askHide();sgLookHide();ambHide();ui.ask=null;
  LAB.rtClock=k.clock||0;P.suggest=k.mem||sgMemNew();P.asksDone=k.done||{};if(k.prefs)P.prefs=JSON.parse(k.prefs);P.profile.interests=k.ints||[];P.profile.length=k.len||P.profile.length;P.profile.together=k.tog;P.favourites=k.fav||[];
  if(k.amb)D.wall.routeRules.ambient=JSON.parse(k.amb);D.wall.offers.often=k.often||"sometimes";P.guide.captions=k.cap;D.guide.captions=k.dcap;LAB.soundOff=!!k.snd;if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}SGSC.g=null;setOverlay("settings",false);return twPut(r)}
/* a route's stop played to its end (the console's jump to its last step), then its choices or its ask */
function sgsStopEnd(){var R=ui.route;rtsEnd();return twUntil(function(){return ui.route!==R||R.choose||ph.querySelector(".ta-ask")||R.phase==="link"},20000)}
/* the choices' Next along the wall pressed, then the next stop reached (the phone turned to it) */
function sgsNext(){gsTap('[data-rtc="next"]');return twUntil(function(){return ui.route&&ui.route.phase==="link"},12000).then(function(){if(ui.route&&ui.route.phase==="link")rtsTurn();return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000)})}
function sgsChips(){return[].map.call(ph.querySelectorAll("[data-rtc]"),function(x){return x.dataset.rtc+":"+x.textContent.replace(/\s+/g," ").trim()})}
AGSCENES.push({id:"sg_stop",where:"wall",label:"Suggestions · the wall tour: at the palace's end, Choices offer Add Castle Hill with the court's line and its honest minutes; Add takes it into the tour",
  q:T("nothing: starts A tour of the wall at Normal, ends the gate's stop, presses Next, ends the palace's stop, then presses Add Castle Hill",
    "nada: começa Uma volta à parede em Normal, acaba a paragem da porta, carrega em Seguinte, acaba a paragem do paço e carrega em Juntar a Colina do Castelo"),
  expect:T("At the palace's end Azu says the court's line (\"The court moved down from the castle to the river…\") and the choices gain \"Add Castle Hill? · about N min\" (the castle is not on the tour), its reason under them; N is the castle's planned minutes. Add makes it the next stop, the rest of the tour after it (nothing cut), and Azu says the change (call 170 a).",
    "No fim do paço o Azu diz a frase da corte (\"A corte desceu do castelo…\") e as escolhas ganham \"Juntar a Colina do Castelo? · cerca de N min\"; N são os minutos planeados do castelo. Juntar faz dele a próxima paragem, o resto da visita depois (nada cortado), e o Azu diz a mudança."),
  setup:function(){sgsSetup({ints:["architecture"],often:"off",min:5})},
  act:function(){var d={},bad=function(why){return sgsPut([false,why,d])};
    rtStart("wall_tour",{why:"the scene",from:"start",pose:true});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000).then(function(ok){if(!ok)return bad("the wall tour did not start");
      // the stops before the palace played to their end, Next pressed at each (the planner's order: the gate first from the start)
      d.before=[];var n=0,toPalace=function(){var R=ui.route;if(!R)return false;var at=R.stops[R.i].place;if(at==="ribeira_palace")return sgsStopEnd();d.before.push(at);if(++n>3)return false;
        return sgsStopEnd().then(function(){if(!ui.route||!ui.route.choose)return false;return sgsNext()}).then(function(ok){return ok===false?false:toPalace()})};return toPalace()}).then(function(r){if(Array.isArray(r))return r;
      if(r===false||!ui.route)return bad("the tour did not reach the palace's end (played: "+d.before.join()+")");return twUntil(function(){return ph.querySelector('[data-rtc="add"]')||ui.route&&ui.route.choose&&!ui.route.choose.add},4000)}).then(function(r){if(Array.isArray(r))return r;
      var R=ui.route,c=R.choose;d.c2=sgsChips();d.said=G.tpText||"";d.title=(ph.querySelector(".rt-ctitle")||{}).textContent||"";
      if(!c||!c.add||c.add.id!=="castle_hill")return bad("the palace's choices do not offer Castle Hill ("+d.c2.join(" · ")+")");
      if(d.said.indexOf("The court moved down from the castle")<0)return bad("Azu did not say the court's line ("+d.said+")");
      var chip=d.c2.filter(function(x){return/^add:/.test(x)})[0]||"";d.chip=chip;if(chip.indexOf("Add Castle Hill?")<0||chip.indexOf("about "+c.add.min+" min")<0)return bad("the Add chip does not name the castle and its minutes ("+chip+")");
      d.min=c.add.min;d.on0=R.stops.length;gsTap('[data-rtc="add"]');return twUntil(function(){return rtIdx(R,"castle_hill")>=0&&R.state.order.indexOf("castle_hill")>=0},5000)}).then(function(r){if(Array.isArray(r))return r;var R=ui.route;
      if(!r)return bad("Add did not take the castle into the tour");var k=rtIdx(R,"castle_hill"),ps=R.plan.stops[k]||{};d.secs=Math.round(+ps.secs||0);d.order=R.state.order.slice();
      return twUntil(function(){return/That adds about \d+ minutes/.test(G.tpText||"")},4000).then(function(){d.said2=G.tpText||"";
        if(!/That adds about \d+ minutes/.test(d.said2)||d.said2.indexOf(String(d.min))<0)return bad("Azu did not say the honest change ("+d.said2+")");
        if(!(d.secs>0)||Math.abs(d.min*60-d.secs)>90)return bad("the minutes said ("+d.min+") are not the castle's planned time ("+d.secs+" s)");
        if(R.stops.length!==d.on0+1||d.order.length<2)return bad("the tour lost a stop when the castle was added ("+d.order.join()+")");
        // call 170 a: the place added comes next, the rest of the route after it
        if(d.order[0]!=="castle_hill"||!/next/.test(d.said2))return bad("the castle added is not the next stop ("+d.order.join()+"; “"+d.said2+"”)");
        return sgsPut([true,"the palace's choices: "+d.c2.join(" · ")+" (“"+d.title+"”); said “"+d.said.slice(0,90)+"…”; Add → “"+d.said2+"”; the castle planned "+d.secs+" s; the plan "+d.order.join(", "),d])})})}});
AGSCENES.push({id:"ask_quiz",where:"wall",label:"In-tour asks · the quiz: at the second stop's end \"Sorry to interrupt…\"; Yes, let's; a question at the next stop; Settings › The guide shows Quiz along the tour: At stops",
  q:T("nothing: starts A tour of the wall, ends two stops, answers Yes, let's, ends the next stop, then opens Settings",
    "nada: começa Uma volta à parede, acaba duas paragens, responde Sim, vamos, acaba a paragem seguinte e abre as Definições"),
  expect:T("No ask at the first stop's end; at the second's, before the choices, Azu asks \"Sorry to interrupt: shall we do a little quiz now and then, to keep us sharp?\"; Yes sets the visitor's Quiz along the tour to At stops; the next stop ends with a rally question; Settings › The guide shows Quiz along the tour: At stops.",
    "Sem pergunta no fim da primeira paragem; no fim da segunda, antes das escolhas, o Azu pergunta \"Desculpe interromper: fazemos um pequeno questionário…?\"; Sim põe Perguntas ao longo da visita em Nas paragens; a paragem seguinte acaba com uma pergunta do rali; as Definições mostram-no."),
  setup:function(){sgsSetup({ints:["architecture"],min:5})},
  act:function(){var d={},bad=function(why){return sgsPut([false,why,d])};if(!rallyPlayable())return bad("the rally does not play on this wall");
    rtStart("wall_tour",{why:"the scene",from:"start",pose:true});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000).then(function(ok){if(!ok)return bad("the wall tour did not start");return sgsStopEnd()}).then(function(r){if(Array.isArray(r))return r;
      d.ask1=!!ph.querySelector(".ta-ask");if(d.ask1)return bad("an ask came at the first stop's end");return sgsNext()}).then(function(r){if(Array.isArray(r))return r;return sgsStopEnd()}).then(function(r){if(Array.isArray(r))return r;
      var a=ph.querySelector('.ta-ask[data-taid="quiz"]');d.line=a?a.textContent.replace(/\s+/g," ").trim():"";d.choose=!!ui.route.choose;
      if(!a||d.line.indexOf("Sorry to interrupt")<0)return bad("no quiz ask at the second stop's end ("+d.line+")");if(d.choose)return bad("the choices showed with the ask (two at once)");
      gsTap('.ta-ask [data-ask="stops"]');return twUntil(function(){return ui.route&&ui.route.choose},6000)}).then(function(r){if(Array.isArray(r))return r;
      d.pref=P.prefs.rallyAlong;if(d.pref!=="stops")return bad("Yes did not set the quiz along the tour ("+d.pref+")");if(!r)return bad("the route did not go on to its choices after the answer");
      d.rally0=!!ui.rally;return sgsNext()}).then(function(r){if(Array.isArray(r))return r;if(d.rally0)return bad("the rally asked at the same stop as the ask");var tries=0,one=function(){tries++;d.at=ui.route&&ui.route.stops[ui.route.i].place;return sgsStopEnd().then(function(){if(ui.route&&ui.route.choose)gsTap('[data-rtc="next"]');return twUntil(function(){return ui.rally},6000)}).then(function(ok){if(ok||tries>=2||!ui.route)return ok;return twUntil(function(){return ui.route&&ui.route.phase==="link"},8000).then(function(){if(ui.route&&ui.route.phase==="link")rtsTurn();return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000)}).then(one)})};return one()}).then(function(r){if(Array.isArray(r))return r;
      d.rally=!!ui.rally;d.q=ui.rally&&ui.rally.it?L(ui.rally.it.q):"";if(!d.rally)return bad("no rally question at the next stops (the last tried: "+d.at+")");rallyEnd("the scene",true);rtEndRoute("the scene");
      setOverlay("settings",true);renderPhone(false);return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;var g=ph.querySelector(".vquiz");d.set=g?g.textContent.replace(/\s+/g," ").trim():"";d.on=g?[].map.call(g.querySelectorAll('[aria-pressed="true"],[aria-checked="true"],.on,.is-on'),function(x){return x.textContent.trim()}).join():"";
      if(!g||d.on.indexOf("At stops")<0)return bad("Settings does not show Quiz along the tour: At stops ("+d.set+" / "+d.on+")");
      return sgsPut([true,"no ask at the first stop; at the second “"+d.line.slice(0,80)+"…” before the choices; Yes → At stops; a question at "+rtName(d.at)+" (“"+d.q.slice(0,60)+"”); Settings: "+d.set,d])})}});
AGSCENES.push({id:"ask_pace",where:"wall",label:"In-tour asks · the one pace: an ambient offer at 3:00 (the twin church held), so the interests ask waits until 7:00; nothing during the earthquake or for 2 min after it",
  q:T("nothing: holds the Twin-tower church at 3:00 (the ambient offer), hears the gate's tour, waits to 4:00 and 7:00; then plays the earthquake's offer and waits after it",
    "nada: segura a igreja das duas torres aos 3:00 (a oferta ambiente), ouve a visita da porta, espera até aos 4:00 e 7:00; depois a oferta do terramoto e espera depois dela"),
  expect:T("The ambient offer at 3:00; the interests ask is due after the gate's tour but waits: at 4:00 nothing, at 7:00 it comes (\"I'd love to tell you more…\"). With the captions ask due, nothing during the earthquake's offer, nor 1 minute after it; 2 minutes after, it comes.",
    "A oferta ambiente aos 3:00; a pergunta dos interesses espera: aos 4:00 nada, aos 7:00 vem. Com a das legendas pendente, nada durante a oferta do terramoto, nem 1 minuto depois; 2 minutos depois, vem."),
  setup:function(){sgsSetup({amb:true,min:3})},
  act:function(){var d={},bad=function(why){return sgsPut([false,why,d])},has=function(id){return!!ph.querySelector('.ta-ask[data-taid="'+id+'"]')};
    goScreen("main",{stop:"closed"});renderPhone(false);return sgsHold("twin_tower_church").then(function(h){d.held=h;return twUntil(function(){return ph.querySelector(".rt-amb")},6000)}).then(function(ok){if(!ok)return bad("no ambient offer when the twin church was held at 3:00 (held: "+d.held+")");
      d.amb=true;gsTap('.rt-amb [data-amb="no"]');var p=placeById("arched_gate");doAction("tour",p.card,"the scene",p.id);return twUntil(function(){return G.on},8000)}).then(function(r){if(Array.isArray(r))return r;
      rtsEnd();return twUntil(function(){return sgMem().due.interests},20000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("the gate's tour heard did not make the interests ask due");
      if(G.on)stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);sgsAdd(1);return gsWait(2500)}).then(function(r){if(Array.isArray(r))return r;
      d.at4=has("interests");d.why4=unpromptedMayNow("guide.ask").why;if(d.at4)return bad("the interests ask came at 4:00, one minute after the ambient offer");sgsAdd(3);return twUntil(function(){return has("interests")},4000)}).then(function(r){if(Array.isArray(r))return r;
      d.line=(ph.querySelector(".ta-ask")||{textContent:""}).textContent.replace(/\s+/g," ").trim();if(!r||d.line.indexOf("I'd love to tell you more")<0)return bad("the interests ask did not come at 7:00 ("+d.line+")");
      gsTap('.ta-ask [data-ask]');d.ints=(P.profile.interests||[]).slice();if(!d.ints.length)return bad("an interest picked did not set the visitor's interests");
      // the earthquake: the captions ask due (a voiced line with the sound off), then the scene offered on the palace's tour
      D.guide.captions=false;P.guide.captions=undefined;LAB.soundOff=true;sgsAdd(1);say(TXT("rt_not_now"),function(){},function(){});return twUntil(function(){return sgMem().due.captions||has("captions")},4000)}).then(function(r){if(Array.isArray(r))return r;
      if(has("captions"))return bad("the captions ask came at 8:00, one minute after the interests ask");if(!sgMem().due.captions)return bad("a voiced line with the sound off did not make the captions ask due");
      tapClose();goScreen("main",{stop:"closed"});renderPhone(false);var pq=placeById("ribeira_palace");doAction("tour",pq.card,"the scene",pq.id);return twUntil(function(){return G.on},8000).then(function(ok){if(!ok)return false;twStep("g7");return twUntil(function(){return G.scene&&G.scene.phase==="offer"},30000)})}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("the earthquake was not offered (the tour: "+G.on+", step "+G.i+", the last scene: "+JSON.stringify(G.sceneLast&&{id:G.sceneLast.id,offered:G.sceneLast.offered,why:G.sceneLast.why})+")");
      sgsAdd(4);d.during=has("captions")||unpromptedMayNow("guide.ask").why;if(unpromptedMayNow("guide.ask").ok||has("captions"))return bad("the pace let an ask speak during the earthquake, at 12:00");sceneEnd("declined");if(G.on)stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);return gsWait(2500)}).then(function(r){if(Array.isArray(r))return r;
      d.after1=has("captions");d.why1=unpromptedMayNow("guide.ask").why;if(d.after1)return bad("the captions ask came right after the earthquake, at 12:00 (its gap was over)");sgsAdd(1);return gsWait(2500)}).then(function(r){if(Array.isArray(r))return r;
      d.after1b=has("captions");if(d.after1b)return bad("the captions ask came 1 minute after the earthquake");sgsAdd(1.2);return twUntil(function(){return has("captions")},4000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the captions ask did not come 2 minutes after the earthquake ("+unpromptedMayNow("guide.ask").why+")");gsTap('.ta-ask [data-ask="off"]');
      return sgsPut([true,"the ambient offer at 3:00; at 4:00 no ask ("+d.why4+"); at 7:00 “"+d.line.slice(0,60)+"…” → "+d.ints.join()+"; during the earthquake: "+d.during+"; right after: "+d.why1+"; 2 min after: the captions ask",d])})}});
AGSCENES.push({id:"sg_fun",where:"wall",label:"Suggestions · Fun: the twin church heard, then held again: one chip and a motif line (\"There are more domes over at the Domed church!\"), Maybe later!; the visit's memory learns",
  q:T("nothing: in Fun, hears the Twin-tower church's tour, holds it in view again, then presses Let's go!",
    "nada: em Divertido, ouve a visita da Igreja das duas torres, segura-a outra vez à vista e carrega em Vamos!"),
  expect:T("Held again after its tour, the twin church offers one place, in Fun's words: \"Still looking at the Twin-tower church? There are more domes over at the Domed church! Can you spot them?\", one chip (Let's go!) and Maybe later!; the visit's memory holds the tour heard and the look; Let's go! opens the Domed church.",
    "Segurada outra vez depois da visita, a igreja oferece um só lugar, nas palavras do Divertido (\"Há mais cúpulas ali na Igreja da cúpula!\"), um botão (Vamos!) e Talvez mais logo!; a memória da visita guarda a visita e o olhar; Vamos! abre a Igreja da cúpula."),
  setup:function(){sgsSetup({amb:true,aud:"fun",min:5,ints:["faith"]})},
  act:function(){var d={},bad=function(why){return sgsPut([false,why,d])},p=placeById("twin_tower_church");
    doAction("tour",p.card,"the scene",p.id);return twUntil(function(){return G.on},8000).then(function(ok){if(!ok)return bad("the twin church's tour did not start");rtsEnd();return twUntil(function(){return sgMem().heard.indexOf(p.id)>=0},20000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the tour's end was not kept in the visit's memory");d.ev0=sgMem().mem.events.length;if(G.on)stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);sgsAdd(4.5);return sgsHold(p.id).then(function(h){d.held=h;return twUntil(function(){return ph.querySelector(".sg-look")},8000)})}).then(function(r){if(Array.isArray(r))return r;var t=ph.querySelector(".sg-look");
      if(!t)return bad("no suggestion when the twin church was held again after its tour (held: "+d.held+"; "+unpromptedMayNow("suggest.look").why+")");d.line=(t.querySelector(".ts-message__text")||t).textContent.replace(/\s+/g," ").trim();
      d.main=t.querySelectorAll(".ts-message__acts [data-sglook]").length;d.quiet=[].map.call(t.querySelectorAll(".ts-message__quiet [data-sglook]"),function(x){return x.textContent.trim()});d.ev1=sgMem().mem.events.length;
      if(d.line.indexOf("There are more domes over at the Domed church")<0)return bad("Fun's line is not the motif line ("+d.line+")");
      if(d.main!==1||d.quiet.join()!=="Maybe later!")return bad("Fun does not show one chip and Maybe later! ("+d.main+" · "+d.quiet.join()+")");
      if(!(d.ev1>d.ev0&&d.ev0>=1))return bad("the visit's memory did not learn the tour and the look ("+d.ev0+" → "+d.ev1+")");
      gsTap('.sg-look [data-sglook="go"]');return twUntil(function(){return ui.tap&&ui.tap.id==="domed_church"},4000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("Let's go! did not open the Domed church");return sgsPut([true,"“"+d.line+"”; one chip, "+d.quiet.join()+"; the memory "+d.ev0+" → "+d.ev1+" events; Let's go! opened the Domed church",d])})}});
