/* The facets, the graph and the medals tested in the prototype (round P10.7f; study _4.7 §9's P10.7f row; Lab only): the scenes press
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
  setup:function(){twSetup();SGSC.m={found:P.found.slice(),aud:P.profile.audience,style:P.profile.style,on:D.app.album.on,poi:ui.m&&ui.m.poi||"painting"};P.found=[];D.app.album.on="playful";P.profile.audience="fun";setProfile("style","playful","the scene");emit("profileChanged","audience");setWall("lisbon")},
  act:function(){var d={},put=function(r){var k=SGSC.m||{};P.found=k.found||[];D.app.album.on=k.on||"playful";if(k.poi&&(ui.m.poi||"painting")!==k.poi)pointOpen(k.poi);if(k.style)setProfile("style",k.style,"the scene");if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}SGSC.m=null;ui.sticker=null;return twPut(r)},bad=function(why){return put([false,why,d])};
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
