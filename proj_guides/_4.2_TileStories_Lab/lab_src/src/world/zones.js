/* The wall's zones (round P10.5, call 118 e, Q11 a; study _4.5 C5, G1, §5.3; EDITOR_INDEX 3.2): one concept used by all. A zone is a shape
   on the wall with no card: a section (a band of the wall, its standing spot and its name) or a find (a detail: a ship, a bell, a cross).
   - Sections are cut automatically ("Cut into N sections" on Places › The wall; the rules in world/zone-plan.js) and refined by the author
     (a name, an edge, the standing spot). They feed the wall strip's chapters (world/wall-strip.js), the album's sets (screen/album.js) and
     the standing spots (a section's spot, shown here; Unity: WallSection).
   - Finds are the hunt's (world/wall-hunt.js, Experiences › 6.2): the zones sharing a find tag are one find, found at any of them; a find's
     words (its riddle, Expert's question, its found line) live on its first zone and are edited in place on 6.2; a section's story (the
     album's "Hear the set's story") lives on the section and is edited here.
   - Places › Zones is a list node: each zone a line, the open one current (as the POIs), opened its rows in place; while the list is open
     the phone's wall draws the sections (their edges, names and standing spots) and the current find's box.
   Unity (PROPOSED): WallZone (a ScriptableObject: kind, shape, tag), WallSection (its band, its standing spot, the leash per section),
   the POI Editor's Zones list drawing the same rows. */
/* the cut the Lab's short wall takes (C5 says 8 for the real 22.5 m wall; the short 1.7 m stand-in reads well in 4; the long wall,
   world/long-wall.js, takes 6, one a copy of its picture) */
D.wall.sectionsN=4;
/* each find its motif (round P10.7f: a Motif term, Languages & Terms › 8.2; the places of its section show it: the suggestions and the
   medals read it). The Lab wall's finds, each box drawn tight round its detail by eye on the wall's picture (assets/wall/lisbon_1755.jpg, the plane's units = its
   px / 2; at 6 px a unit): eight finds, ten
   zones (the stone cross and the three walkers are painted twice: one find each, found at either). Their order is the hunt's */
var ZONE_FINDS_LAB=[
  {id:"zf_cross",find:"cross",motif:"mo_faith",name:T("A stone cross","Uma cruz de pedra"),reader:T("It is in the square by the river, just above the three walkers.","Está na praça junto ao rio, mesmo acima dos três caminhantes."),box:{x0:427,y0:345,x1:441,y1:368},
    riddle:TAud({fun:T("Two stone lines that cross, standing tall. Can you find them?","Duas linhas de pedra que se cruzam, bem altas. Consegues encontrá-las?"),expert:T("Find the stone cross that marked a square or a churchyard.","Encontre a cruz de pedra que assinalava um largo ou um adro.")}),
    found:TAud({fun:T("You found the stone cross! People stopped here to pray on their way.","Encontraste a cruz de pedra! As pessoas paravam aqui para rezar pelo caminho."),expert:T("Stone crosses like this one marked churchyards and crossroads all over the old city.","Cruzes de pedra como esta assinalavam adros e encruzilhadas por toda a cidade antiga.")})},
  {id:"zf_boatman",find:"boatman",motif:"mo_river",name:T("A boatman","Um barqueiro"),reader:T("Look at the far right, on the water near the bottom.","Olhe para a ponta direita, na água, lá em baixo."),box:{x0:608,y0:375,x1:634,y1:398},
    riddle:TAud({fun:T("Someone is rowing on the river. Where is the little boat?","Alguém está a remar no rio. Onde está o barquinho?"),expert:T("Find the small boat rowed on the Tagus: the river was the city's busiest street.","Encontre o pequeno barco a remos no Tejo: o rio era a rua mais movimentada da cidade.")}),
    found:TAud({fun:T("There's the boatman! Boats like his carried people and goods all day long.","Aí está o barqueiro! Barcos como o dele levavam pessoas e mercadorias o dia todo."),expert:T("Small boats ferried people and goods across the Tagus and along the quays every day.","Pequenos barcos levavam pessoas e mercadorias pelo Tejo e ao longo dos cais todos os dias.")})},
  {id:"zf_procession",find:"procession",motif:"mo_faith",name:T("A procession","Uma procissão"),reader:T("It is in the middle of the wall, a little above the shore.","Está a meio da parede, um pouco acima da margem."),box:{x0:346,y0:334,x1:388,y1:350},
    riddle:TAud({fun:T("Lots of people walking in a long line, one after another.","Muitas pessoas a caminhar numa fila comprida, umas atrás das outras."),expert:T("Find the procession crossing the square.","Encontre a procissão que atravessa a praça.")}),
    found:TAud({fun:T("A procession! On feast days long lines of people walked through the streets.","Uma procissão! Nos dias de festa, longas filas de pessoas desfilavam pelas ruas."),expert:T("Processions crossed the city's squares on feast days, a common sight before 1755.","As procissões atravessavam as praças da cidade nos dias de festa, uma imagem comum antes de 1755.")})},
  {id:"zf_dome",find:"dome",motif:"mo_domes",name:T("A domed tower","Uma torre com cúpula"),reader:T("Look to the right, among the churches high on the hill.","Olhe para a direita, entre as igrejas no alto da colina."),box:{x0:483,y0:174,x1:499,y1:204},
    riddle:TAud({fun:T("A round roof, like half an egg on top of a tower.","Um telhado redondo, como meio ovo em cima de uma torre."),expert:T("Find the tower crowned by a dome among the churches on the hill.","Encontre a torre coroada por uma cúpula entre as igrejas da colina.")}),
    found:TAud({fun:T("That's the one! Domes like this made the city's skyline round and grand.","É essa! Cúpulas como esta deixavam o horizonte da cidade redondo e imponente."),expert:T("Domes and bell towers rose above the roofs and drew the city's skyline.","Cúpulas e torres sineiras erguiam-se acima dos telhados e desenhavam o horizonte da cidade.")})},
  {id:"zf_fence",find:"fence",motif:"mo_river",name:T("Posts in the water","Estacas na água"),reader:T("Low down near the middle, standing in the river.","Cá em baixo, perto do meio, dentro do rio."),box:{x0:310,y0:397,x1:388,y1:420},
    riddle:TAud({fun:T("Wooden posts standing in the river, side by side.","Estacas de madeira dentro do rio, lado a lado."),expert:T("Find the row of posts in the water by the shore.","Encontre a fila de estacas na água junto à margem.")}),
    found:TAud({fun:T("Well spotted! Posts like these kept the boats close to the shore.","Bem visto! Estacas como estas seguravam os barcos junto à margem."),expert:T("Rows of posts in the shallows held boats and nets close to the shore.","Filas de estacas nas águas baixas seguravam barcos e redes junto à margem.")})},
  {id:"zf_walkers",find:"walkers",motif:"mo_people",name:T("Three walkers","Três caminhantes"),reader:T("Near the shore, just right of the middle.","Junto à margem, um pouco à direita do meio."),box:{x0:412,y0:396,x1:440,y1:414},
    riddle:TAud({fun:T("Three friends out for a walk together. Can you spot them?","Três amigos a passear juntos. Consegues vê-los?"),expert:T("Find the three figures walking side by side.","Encontre as três figuras que caminham lado a lado.")}),
    found:TAud({fun:T("Found them! I wonder where they were going.","Encontraste-os! Para onde iriam eles?"),expert:T("The painters filled the panel with small figures like these, to make the city feel alive.","Os pintores encheram o painel de pequenas figuras como estas, para dar vida à cidade.")})},
  {id:"zf_carriage",find:"carriage",motif:"mo_people",name:T("A carriage","Uma carruagem"),reader:T("At the far left, on the road under the houses.","Na ponta esquerda, na estrada por baixo das casas."),box:{x0:24,y0:333,x1:61,y1:349},
    riddle:TAud({fun:T("It has wheels, and horses pull it along.","Tem rodas, e são os cavalos que a puxam."),expert:T("Find the coach drawn by horses.","Encontre o coche puxado por cavalos.")}),
    found:TAud({fun:T("Clip-clop! You found the carriage. Only rich families rode in one.","Encontraste a carruagem! Só as famílias ricas andavam numa."),expert:T("A coach and horses: in the city of the 1700s only the wealthy rode in one.","Um coche e cavalos: na cidade do século XVIII só os mais ricos andavam num.")})},
  {id:"zf_belltower",find:"belltower",motif:"mo_bells",name:T("A small bell tower","Uma pequena torre sineira"),reader:T("Up near the top on the left, over the convent roofs.","Lá em cima, à esquerda, sobre os telhados do convento."),box:{x0:144,y0:126,x1:157,y1:140},
    riddle:TAud({fun:T("Something up high that rings: ding, dong!","Uma coisa lá no alto que toca: dlim, dlão!"),expert:T("Find the small bell tower that called the neighbourhood to Mass.","Encontre a pequena torre sineira que chamava o bairro à missa.")}),
    found:TAud({fun:T("Ding, dong! That's the bell tower.","Dlim, dlão! É a torre sineira."),expert:T("Bells marked the hours and called people to Mass long before clocks were common.","Os sinos marcavam as horas e chamavam as pessoas à missa, muito antes de os relógios serem comuns.")})},
  /* the second painting of two finds: found as the same find */
  {id:"zf_cross_2",find:"cross",name:T("A stone cross (by the hill)","Uma cruz de pedra (junto à colina)"),box:{x0:144,y0:222,x1:157,y1:237}},
  {id:"zf_walkers_2",find:"walkers",name:T("Three walkers (by the road)","Três caminhantes (junto à estrada)"),box:{x0:132,y0:331,x1:154,y1:345}}];
/* each Lab section's story (the album's "Hear the set's story", G7), by the cut's ids */
var ZONE_STORIES_LAB={
  sec_1:TAud({fun:T("Up here the town grew quiet: a convent on the hill, a coach on its way, and a little bell calling everyone to Mass.","Aqui em cima a cidade ficava sossegada: um convento na colina, um coche a caminho e um sininho a chamar todos à missa."),
    expert:T("This end of the panel shows the quieter town: a convent on the hill, a coach on the road and a small bell tower over the roofs.","Este extremo do painel mostra a cidade mais sossegada: um convento na colina, um coche na estrada e uma pequena torre sineira sobre os telhados.")}),
  sec_2:TAud({fun:T("The castle watched over everyone from its hill, and through the arched gate came everything the river brought.","O castelo vigiava todos lá do alto da colina, e pela porta em arco entrava tudo o que o rio trazia."),
    expert:T("The castle hill and the arched gate: the old defences above, and below them the way goods climbed from the river.","A colina do castelo e a porta em arco: as velhas defesas no alto e, por baixo, o caminho por onde as mercadorias subiam do rio.")}),
  sec_3:TAud({fun:T("Here was the heart of the city: the king's palace by the river, processions in the streets and boats tied up at the shore.","Aqui era o coração da cidade: o palácio do rei junto ao rio, procissões nas ruas e barcos presos junto à margem."),
    expert:T("The riverside square was the city's stage: the royal palace, the processions and the busy shore, all lost or changed in 1755.","A praça junto ao rio era o palco da cidade: o palácio real, as procissões e a margem cheia de vida, tudo perdido ou mudado em 1755.")}),
  sec_4:TAud({fun:T("So many towers and domes! Churches filled this part of the city, and boats rowed past below.","Tantas torres e cúpulas! As igrejas enchiam esta parte da cidade, e lá em baixo passavam barcos a remos."),
    expert:T("Churches crowd this end of the panel, their towers and domes drawing the skyline above the river traffic.","As igrejas enchem este extremo do painel, com as suas torres e cúpulas a desenhar o horizonte sobre o movimento do rio.")})};
/* round P10.8 (_4.5 E5, the sound walk: world/sound-walk.js): each Lab section's period sound, by the cut's ids: its clip (a Library sound
   record; "" while its recording waits for its job card: the section is silent), its volume (%), its caption in every language (what the
   captions say while it plays) and, for a sound still to make, its job (sound-walk.js SW_JOBS). The bells are the Lab's own recorded bell;
   the river and the market H6's ElevenLabs beds (Drafts, the developer's ear on the wall decides) */
var ZONE_SOUNDS_LAB={sec_1:{clip:"media:sfx_bell_distant",vol:40,cap:T("[a convent bell]","[o sino de um convento]")},sec_2:{clip:"media:h6_bed_market",vol:60,cap:T("[the market]","[o mercado]"),job:"market",at:"day"},
  sec_3:{clip:"media:h6_bed_river",vol:60,cap:T("[the river and the gulls]","[o rio e as gaivotas]"),job:"river"},sec_4:{clip:"media:sfx_bell_distant",vol:60,cap:T("[church bells]","[sinos de igreja]")}};
/* a section's sound, a copy of the Lab's by its id (none: silent, its caption empty) */
function zoneSoundOf(id,from){var s=(from||ZONE_SOUNDS_LAB)[id];return s?JSON.parse(JSON.stringify(s)):{clip:"",vol:60,cap:T("","")}}
/* call 137 a: the Lab wall's four sections, named by hand as an author would (warm, short, from what each shows); a new Cut (3.1) names
   its sections from their places again, and the author renames them in Zones (3.2) */
var ZONE_NAMES_LAB={sec_1:T("Up on the hill","Lá no alto da colina"),sec_2:T("At the castle's feet","Aos pés do castelo"),sec_3:T("By the river","Junto ao rio"),
  sec_4:T("Towers and domes","Torres e cúpulas")};
/* the places as the cut reads them */
function zonePlaces(){return D.wall.pois.map(function(p){return{id:p.id,x:p.pos.x,card:!!p.card,soon:!!p.soon}})}
/* a section's automatic name, from its places' names (" · " between them), in each language */
function zoneNameFrom(ids){var nm=function(l){return ids.map(function(id){var p=placeById(id);return p?wordIn(p.name,l):id}).join(" · ")};return ids.length?T(nm("en"),nm("pt")):null}
/* cut the wall into n sections: the sections replaced (a story kept by its section's id), the finds kept; own: hand-written names by the
   sections' ids (the Lab wall's first cut), none for a new Cut (its names from the places) */
function zonesCutWall(n,own){own=own||{};var old={};(D.wall.zones||[]).forEach(function(z){if(z.kind==="section")old[z.id]=z});
  var secs=zonesCut(n,D.wall.plane.w,zonePlaces()).map(function(s,k){var o=old[s.id]||{};return{id:s.id,kind:"section",name:zoneSectionName(own[s.id]||null,zoneNameFrom(s.from),T("Section "+(k+1),"Secção "+(k+1))),x1:s.x1,spot:s.spot,story:o.story||ZONE_STORIES_LAB[s.id]||TAud({fun:T("",""),expert:T("","")}),sound:o.sound||zoneSoundOf(s.id)}});
  D.wall.sectionsN=secs.length;D.wall.zones=secs.concat((D.wall.zones||[]).filter(function(z){return z.kind!=="section"}))}
D.wall.zones=ZONE_FINDS_LAB.map(function(z){return Object.assign({kind:"find",reader:T("","")},z)});
zonesCutWall(D.wall.sectionsN,ZONE_NAMES_LAB);
/* the wall's sections now ({id, x0, x1, z}) and its finds ({id, zones, home}) */
function wallSections(){return zoneSections(D.wall.zones)}
function wallFinds(){return zoneFinds(D.wall.zones)}
function zoneById(id){return(D.wall.zones||[]).filter(function(z){return z.id===id})[0]||null}
/* a section's metres on the wall (the routes' scale: world/route-way.js rtWall) */
function zoneMetres(x0,x1){var w=rtWall();return(x1-x0)/D.wall.plane.w*w.lengthM}
COMP["pl:zones"]=["Places","Zones"];

/* ----- the Editor: Places › 3.1 The wall › The wall's sections (the cut) ----- */
edPart("wall:sections",function(){return fo("wall:sections",'The wall\'s sections <span class="sub">· the wall cut into bands: the strip\'s chapters, the album\'s sets, the standing spots</span>',null,function(){var ss=wallSections();
  return row("Cut into",pslider("D.wall.sectionsN",1,12,1)+' <button class="del" type="button" data-zcut="1">Cut into '+fmtNum(+D.wall.sectionsN||1)+' sections</button>',"How many sections, then Cut: the wall is cut into that many equal bands, each named from its places (the ones with a card first, else its places coming soon), its standing spot in its middle. A cut replaces the sections (one Undo step; each section's story is kept by its number); refine each one in Zones (3.2): its name, its right edge, its standing spot. Unity: WallSectionCutter (PROPOSED).")+
    rowRo("For the real wall",sectionsForLength(ROUTE_FLEX.real_m,ROUTE_FLEX.section_m)+" sections (C5: a phone frame is about "+ROUTE_FLEX.section_m+" m of wall from 2.5 m away; the real wall is "+ROUTE_FLEX.real_m+" m)","The arithmetic of the study (C5), a fixed rule: the real wall's length over one phone frame's width. The Lab's short wall is cut into 4, which reads well at its size; the Lab's long wall into 6, one a copy of its picture.")+
    rowRo("Now",ss.map(function(s){return L(s.z.name)}).join(" | "),"The sections, left to right (open Zones to edit each one).")},2)});
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-zcut]");if(!b)return;e.preventDefault();e.stopPropagation();zonesCutWall(+D.wall.sectionsN||1);renderAll(true)},true);

/* ----- the Editor: Places › 3.2 Zones (a list node: each zone a line; the open one current) ----- */
ui.zone=null;
function zoneCur(){var z=zoneById(ui.zone);return z||(D.wall.zones||[])[0]||null}
function zoneSub(z){if(z.kind==="section"){var s=wallSections().filter(function(x){return x.id===z.id})[0];return"Section · "+(s?Math.round(s.x0)+" to "+Math.round(s.x1)+" of "+D.wall.plane.w+" units":"")}
  var f=zoneFindOf(wallFinds(),z.id);return"Find · tag “"+z.find+"”"+(f&&f.zones.length>1?" · one find, "+f.zones.length+" zones":"")}
edList("places:zones",function(){var cur=zoneCur(),ss=wallSections(),sets=zoneSetsOf(ss,zonePlaces(),wallFinds());
  return wallSections().map(function(s){return s.z}).concat((D.wall.zones||[]).filter(function(z){return z.kind!=="section"})).map(function(z){
    var n=z.kind==="section"?(function(){var st=sets.filter(function(x){return x.id===z.id})[0];return st?st.places.length+st.finds.length:0})():null;
    return{fo:"zone:"+z.id,title:L(z.name),sub:zoneSub(z),count:n!=null?n+(n===1?" item":" items"):"",cur:!!cur&&z.id===cur.id}})});
/* a zone's line opened by the developer: it becomes the current zone; the other zones' lines close */
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id)return;
  if(id==="n:3.2"){ui.zonesOnWall=!!d.open;worldKick();return}
  if(id.indexOf("zone:")!==0||!d.open||edQuiet(d))return;var zid=id.slice(5);Object.keys(ui.op).forEach(function(k){if(k.indexOf("zone:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;ui.zonesOnWall=true;
  if(zoneCur()&&zid===zoneCur().id)return;ui.zone=zid;renderAll(false)},true);
on("renderEditor.after",function(){if(ui.tab!=="places")ui.zonesOnWall=false});
edPart("pl:zones",function(){var z=zoneCur();if(!z)return note("No zones on this wall yet: Cut into N sections (3.1) makes its sections.");var i=D.wall.zones.indexOf(z),P="D.wall.zones."+i;
  if(z.kind==="section"){var ss=wallSections(),k=ss.map(function(s){return s.id}).indexOf(z.id),s=ss[k],nx=ss[k+1],st=zoneSetsOf(ss,zonePlaces(),wallFinds())[k],dist=+D.wall.standM||0;
    return rowRo("Kind","Section","A band of the wall (C5): the strip's chapter, the album's set, a standing spot. Made by Cut into N sections (3.1).")+
      row("Name",kWords(z.name,function(l){return'aria-label="'+esc("The section's name ("+langNameEn(l)+")")+'"'}),"Its name in the album's set and on the strip, in the scope bar's language. The cut names it from its places; rename it here.")+
      (nx?row("Its right edge",pslider(P+".x1",Math.ceil(s.x0+ZONE_CUT.edge_min),Math.floor(nx.x1-ZONE_CUT.edge_min),1),"Where this section ends and the next begins (the wall's units, "+D.wall.plane.w+" wide): about "+zoneMetres(s.x0,s.x1).toFixed(1)+" m of this wall now. The next section's left edge moves with it."):
        rowRo("Its right edge","the wall's right end","The last section ends at the wall's end."))+
      row("Standing spot",pslider(P+".spot.x",Math.ceil(s.x0),Math.floor(s.x1),1),"Where a visitor stands for this section, along the wall (its units): in front of it, "+dist+" m from the wall (Places › 3.1 › The leash's Standing spot). Unity: WallSection's standing spot, the leash per section.")+
      rowRo("Its set",(st.places.map(function(id){var p=placeById(id);return L(p.name)+(p.soon?" (soon: never blocks the set)":"")}).concat(st.finds.map(function(id){var f=wallFinds().filter(function(x){return x.id===id})[0];return L(f.home.name)+" (a find)"}))).join(" · ")||"nothing yet","The album's set (G7): its places and its finds, automatic from where they are on the wall.")+
      row("The set's story",kWords(z.story,function(l){return'aria-label="'+esc("The set's story ("+langNameEn(l)+")")+'"'},{rows:3,kind:"optional"}),"What Azu tells when the visitor completes this set in the album (Hear the set's story), in the scope bar's language and audience (Fun and Expert each their own). Empty: the set offers no story.")+
      pipe("zone.rows","",z,P)}
  var f=zoneFindOf(wallFinds(),z.id);
  return rowRo("Kind","Find","A detail with no card (G1): the hunt's (Experiences › 6.2). A find's words are edited there, in place.")+
    row("Name",kWords(z.name,function(l){return'aria-label="'+esc("The find's name ("+langNameEn(l)+")")+'"'}),"Its name in the album and in the Editor, in the scope bar's language.")+
    rowRo("Shape","a box: "+[z.box.x0,z.box.y0,z.box.x1,z.box.y1].map(Math.round).join(", ")+" (the wall's units; about "+zoneMetres(z.box.x0,z.box.x1).toFixed(2)+" m wide)","Drawn on the phone's wall while this zone is open. Unity: WallZone's shape, edited with the Scene view's handles.")+
    rowRo("The find tag","“"+z.find+"”"+(f&&f.zones.length>1?": one find with "+f.zones.filter(function(id){return id!==z.id}).map(function(id){return L(zoneById(id).name)}).join(", ")+" (found at any of them)":""),"The zones that share a find tag are one find: the hunt accepts any of them (a detail painted twice). Tagged zones become the automatic hunt.")+
    (f&&f.home===z?row("Motif",psel(P+".motif",[["","None"]].concat(termsOf("motif").map(function(t){return[t.id,L(t.name)]}))),"What the find shows (a Motif of Languages & Terms › 8.2): the places in its section show it too, so the suggestions link them (\"more domes over there\") and a medal may count it."):"")+
    row("A repeated pattern",pseg(P+".pattern",["false","true"],["No","Yes"]),"Yes for a zone on a pattern tile repeated across the wall: the hunt never shows it as a crop (a crop would match many tiles), only as a riddle.")+
    row("Reader line",kWords(z.reader,function(l){return'aria-label="'+esc("The Reader line ("+langNameEn(l)+")")+'"'},{rows:2,kind:"optional"}),"For the grown-up (G9's Reader, Experiences › 6.0 › Games › With a family): a whispered hint or an extra fact, the Reader's psst once the find's riddle or clue is said. Empty: the ladder's direction. Also in place on 6.2's finds and the quest's clues.")});
/* each row's demo: the phone's wall with the sections drawn (a zone's edge, spot or pattern changes what it draws) */
rowDemos(function(key){if(key==="D.wall.sectionsN"||/^D\.wall\.zones\.\d+\./.test(key))return{wall:true,wait:0,act:function(){ui.zonesOnWall=true;worldKick()},ring:".mainc|#camera"}});

/* ----- the phone's wall while Zones is open in the Editor: each section's edges, name and standing spot; the current find's box ----- */
on("world.drawOver",function(e){if(!ui.zonesOnWall||LAB.wall!=="lisbon")return;var x=e.ctx,u=1/e.sc,pl=e.pl,cur=zoneCur(),col=themeVar("--ts-wall-mark"),ink=c32(WALL_ART.white,1),
    // the names just under the screen's top chrome (the search), wherever the camera is
    ty=Math.max(6*u,worldFromScreen(0,(parseFloat(themeVar("--ts-touch-target"))||48)*2.4).y);x.save();
  wallSections().forEach(function(s,k){var on=cur&&cur.id===s.id;x.globalAlpha=on?0.18:0.06;x.fillStyle=col;x.fillRect(s.x0,0,s.x1-s.x0,pl.h);x.globalAlpha=1;x.strokeStyle=col;x.lineWidth=3*u;x.setLineDash([8*u,5*u]);
    if(k)x.beginPath(),x.moveTo(s.x0,0),x.lineTo(s.x0,pl.h),x.stroke();x.setLineDash([]);
    x.font="700 "+(13*u)+"px "+themeVar("--ts-font-body");x.textBaseline="top";x.lineWidth=3*u;x.strokeStyle=c32(WALL_ART.night,0.85);var t=fmtNum(k+1)+". "+L(s.z.name);x.strokeText(t,s.x0+6*u,ty);x.fillStyle=ink;x.fillText(t,s.x0+6*u,ty);
    var sx=s.z.spot&&s.z.spot.x;if(sx!=null){x.beginPath();x.moveTo(sx,pl.h-4*u);x.lineTo(sx-7*u,pl.h-16*u);x.lineTo(sx+7*u,pl.h-16*u);x.closePath();x.fillStyle=col;x.fill()}});
  if(cur&&cur.kind==="find"&&cur.box){var b=cur.box;x.globalAlpha=1;x.strokeStyle=col;x.lineWidth=3*u;x.strokeRect(b.x0,b.y0,b.x1-b.x0,b.y1-b.y0)}
  x.restore();WORLD.busy=true});
