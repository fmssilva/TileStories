/* The Lab's long wall (round P10.7w, call 153 c; Lab only: a stand-in, no Unity part. The real wall is long already, 22.5 m, its places,
   sections and finds authored on it; this only lets the Lab walk a wall that long). The Lab's default wall.
   - The picture: the Lisbon 1755 panorama's one picture repeated LONG_WALL.copies times side by side, one long, detailed panel. No 6x file
     is stored: the main view tiles the one picture (world/wall.js camPaint, a repeated background), and the readers of the wall's pixels
     (Wall Life, the stage's texture, the crops, the strip and the loupe) read one picture the page tiles at run time (lwPicture: a canvas,
     then an object URL), through WALLS.lisbon.img() as before.
   - The places: today's seven spread along it, one or two a copy, plus copies of the existing places (each its own id and name, their
     cards reused) where the wall needs more: LONG_WALL.places, each at its painted building's spot in its copy. The Ribeira Palace keeps
     the first copy, so its media's boxes on the picture (core/media.js fits) stay true.
   - What follows the wall: six sections, one a copy (the cut of world/zone-plan.js), with warm names and stories; the finds' boxes set in
     the copies where they spread the hunt along the wall, their reader lines saying where; the scale verified (its photo's own scale,
     3.8 px a cm: about 10.1 m), so the routes' distances show (the old Real length's job, folded here: Real length stays on the short
     wall only).
   - The switch: the preview bar's "Long wall" (labWallLength) goes back to today's short wall and again; it rebuilds the wall's places,
     zones and sections from their authored state (edits to them are not kept) and clears Undo. ?wall=short opens the page on the short
     wall (the older tests pin it so: tests/pw.js labUrl). */
var LONG_WALL={copies:6,tile:640,tilePx:1280,
  /* each place and its copy (0 the left end); a copy of a place: from (the place it copies), its own id and name */
  places:[
    {id:"arcaded_house",copy:0},{id:"ribeira_palace",copy:0},
    {id:"castle_hill",copy:1},{from:"twin_tower_church",id:"twin_tower_church_w",copy:1,name:T("The Twin-tower church (west)","A Igreja das duas torres (poente)")},
    {id:"arched_gate",copy:2},{from:"domed_church",id:"domed_church_w",copy:2,name:T("The Domed church (west)","A Igreja da cúpula (poente)")},
    {from:"castle_hill",id:"castle_hill_e",copy:3,name:T("Castle Hill (east)","A Colina do Castelo (nascente)")},{id:"twin_tower_church",copy:3},
    {from:"arched_gate",id:"arched_gate_e",copy:4,name:T("The Arched gate (east)","A Porta em arco (nascente)")},{id:"domed_church",copy:4},
    {id:"hilltop_convent",copy:5},{from:"twin_tower_church",id:"twin_tower_church_e",copy:5,name:T("The Twin-tower church (east)","A Igreja das duas torres (nascente)")}],
  /* each find zone's copy, and its reader line where the old one no longer says where it is */
  finds:{zf_carriage:{copy:0},zf_cross:{copy:1},zf_walkers:{copy:1,reader:T("Near the shore, on the stretch up to the castle.","Junto à margem, no troço que sobe ao castelo.")},
    zf_procession:{copy:2,reader:T("Through the arched gate's stretch, a little above the shore.","No troço da porta em arco, um pouco acima da margem.")},
    zf_fence:{copy:3,reader:T("By the church square, low down, standing in the river.","Junto ao largo da igreja, cá em baixo, dentro do rio.")},zf_walkers_2:{copy:3},
    zf_dome:{copy:4,reader:T("Under the dome: among the churches high on the hill.","Debaixo da cúpula: entre as igrejas no alto da colina.")},zf_cross_2:{copy:4},
    zf_boatman:{copy:5},zf_belltower:{copy:5,reader:T("Up near the top, over the hilltop convent's roofs.","Lá em cima, sobre os telhados do convento no alto.")}},
  /* round P10.8 (_4.5 E5): the six sections' period sounds (zones.js ZONE_SOUNDS_LAB's shape): the river and its gulls by the palace,
     the market up to the castle and through the gate, the church bells on the square and under the dome, a small convent bell at the end */
  sounds:{sec_1:{clip:"media:h6_bed_river",vol:60,cap:T("[the river and the gulls]","[o rio e as gaivotas]"),job:"river"},sec_2:{clip:"media:h6_bed_market",vol:60,cap:T("[the market]","[o mercado]"),job:"market",at:"day"},
    sec_3:{clip:"media:h6_bed_market",vol:55,cap:T("[the market]","[o mercado]"),job:"market",at:"day"},sec_4:{clip:"media:sfx_bell_distant",vol:60,cap:T("[church bells]","[sinos de igreja]")},
    sec_5:{clip:"media:sfx_bell_distant",vol:50,cap:T("[church bells]","[sinos de igreja]")},sec_6:{clip:"media:sfx_bell_distant",vol:35,cap:T("[a convent bell]","[o sino de um convento]")}},
  /* the six sections' names, by hand as an author would, and their stories (the album's "Hear the set's story") */
  names:{sec_1:T("By the king's palace","Junto ao paço do rei"),sec_2:T("Up to the castle","A subir ao castelo"),sec_3:T("Through the arched gate","Pela porta em arco"),
    sec_4:T("The church square","O largo da igreja"),sec_5:T("Under the dome","Debaixo da cúpula"),sec_6:T("The quiet hilltop","O alto sossegado")},
  stories:{
    sec_1:TAud({fun:T("The king lived right here by the river! Carriages rolled past, and the arcaded houses watched it all.","O rei vivia mesmo aqui junto ao rio! Passavam carruagens, e as casas com arcadas viam tudo."),
      expert:T("The royal palace stood on the river, with the court's coaches and the arcaded houses along the road.","O paço real erguia-se junto ao rio, com os coches da corte e as casas com arcadas ao longo da estrada.")}),
    sec_2:TAud({fun:T("Up, up, up to the castle on its hill, with a church with two towers waving below.","Sobe, sobe, sobe até ao castelo na colina, com uma igreja de duas torres lá em baixo."),
      expert:T("The castle hill rises over this stretch, a twin-tower church below it on the square.","A colina do castelo ergue-se sobre este troço, com uma igreja de duas torres no largo, em baixo.")}),
    sec_3:TAud({fun:T("Everything the boats brought came through this gate: fish, spices and even a procession!","Tudo o que os barcos traziam passava por esta porta: peixe, especiarias e até uma procissão!"),
      expert:T("Goods climbed from the river through the arched gate, while processions crossed the square above it.","As mercadorias subiam do rio pela porta em arco, enquanto as procissões atravessavam o largo por cima.")}),
    sec_4:TAud({fun:T("Two tall towers ring their bells over the square, and the boats tie up to posts in the water.","Duas torres altas tocam os sinos sobre o largo, e os barcos prendem-se às estacas na água."),
      expert:T("The twin-tower church framed the square; below it, rows of posts held the boats close to the shore.","A igreja das duas torres enquadrava o largo; em baixo, filas de estacas seguravam os barcos junto à margem.")}),
    sec_5:TAud({fun:T("Look up at that round dome! It watched over the upper town like a big stone hat.","Olha para aquela cúpula redonda! Vigiava a cidade alta como um grande chapéu de pedra."),
      expert:T("A domed church crowned the upper town here, its cupola a landmark seen from the river.","Uma igreja com cúpula coroava aqui a cidade alta, o seu zimbório um marco visto do rio.")}),
    sec_6:TAud({fun:T("Up here it's calm: a convent, a little bell going ding-dong, and a boatman rowing home.","Aqui em cima é calmo: um convento, um sininho a fazer dlim-dlão e um barqueiro a remar para casa."),
      expert:T("The far end is quieter: a hilltop convent, its small bell tower and the boats rowing along the shore.","O extremo é mais sossegado: um convento no alto, a sua pequena torre sineira e os barcos a remar junto à margem.")})}};
/* the wall the page opens on: the long one, unless ?wall=short (the older tests' pin) */
LAB.wallLen=/[?&]wall=short(&|$)/.test(location.search)?"short":"long";
/* today's short wall as authored (its places, zones, plane and scale), kept to rebuild either wall from */
var LW_SHORT=JSON.parse(JSON.stringify({pois:D.wall.pois,zones:D.wall.zones,w:D.wall.plane.w,sectionsN:D.wall.sectionsN,scaleOk:D.wall.scaleOk}));
/* a place moved dx units along the wall: its position, its shapes' knots, its parts' points and boxes */
function lwShift(p,dx){p.pos.x+=dx;(p.world.shapes||[]).forEach(function(sh){sh.knots.forEach(function(k){k.x+=dx})});
  (p.world.parts||[]).forEach(function(q){if(q.at)q.at.x+=dx;if(q.box){q.box.x0+=dx;q.box.x1+=dx}});return p}
/* the long wall's places from the short wall's (a copy: its own id and name, no card point, its Media here kept only where a shape of its
   own anchors it, each use its own id; round P10.7d, call 156: one hierarchy level below its source, so the wall's Hubs stay unique), in
   wall order */
function longWallPlaces(short){var by={};short.forEach(function(p){by[p.id]=p});
  return LONG_WALL.places.map(function(e){var p=lwShift(JSON.parse(JSON.stringify(by[e.from||e.id])),e.copy*LONG_WALL.tile);
    if(e.from){p.id=e.id;p.name=e.name;delete p.point;p.level=lwLevelBelow(p.level);p.world.onWall=(p.world.onWall||[]).filter(function(u){return u.placement&&u.placement.anchor}).map(function(u){return Object.assign({},u,{id:u.id+"_c"+e.copy})})}
    return p}).sort(function(a,b){return a.pos.x-b.pos.x})}
/* the hierarchy level just below a level (by the levels' Priority; the lowest stays itself) */
function lwLevelBelow(key){var ls=D.wall.levels.slice().sort(function(a,b){return(+a.priority||99)-(+b.priority||99)}),i=ls.map(function(l){return l.key}).indexOf(key);return i>=0&&i<ls.length-1?ls[i+1].key:key}
/* the long wall's finds from the short wall's: each zone's box in its copy, its reader line where it says where */
function longWallFinds(zones){return zones.filter(function(z){return z.kind==="find"}).map(function(z0){var z=JSON.parse(JSON.stringify(z0)),f=LONG_WALL.finds[z.id]||{copy:0},dx=f.copy*LONG_WALL.tile;
  if(z.box){z.box.x0+=dx;z.box.x1+=dx}if(z.at)z.at.x+=dx;if(f.reader)z.reader=f.reader;return z})}
/* the wall built for a length ("long" | "short"): its places, plane, zones and sections, its scale; the camera framed on the palace */
function longWallApply(len){var sw=JSON.parse(JSON.stringify(LW_SHORT)),long=len==="long",n=long?LONG_WALL.copies:1;
  D.wall.plane.w=sw.w*n;WALLS.lisbon.w=LONG_WALL.tilePx*n;WALLS.lisbon.copies=n;
  if(!long){D.wall.pois=sw.pois;D.wall.zones=sw.zones;D.wall.sectionsN=sw.sectionsN;D.wall.scaleOk=sw.scaleOk}
  else{D.wall.pois=longWallPlaces(sw.pois);D.wall.zones=longWallFinds(sw.zones);zonesCutWall(LONG_WALL.copies,LONG_WALL.names);
    D.wall.zones.forEach(function(z){if(z.kind!=="section")return;if(LONG_WALL.stories[z.id])z.story=LONG_WALL.stories[z.id];z.sound=zoneSoundOf(z.id,LONG_WALL.sounds)});D.wall.scaleOk=true}
  longWallFrame()}
/* the camera on the Ribeira Palace (the Lab's first view, as on the short wall: call 53 a) */
function longWallFrame(){var p=placeById("ribeira_palace"),pl=D.wall.plane,d=dev(),W=ph.offsetWidth||d.w,H=ph.offsetHeight||d.h,wl=WALLS.lisbon,k=Math.max(W/wl.w,H/wl.h)*ui.camZoom,dw=wl.w*k;
  if(LAB.wallLen!=="long"){ui.camX=.82;return}if(p&&dw>W)ui.camX=Math.max(0,Math.min(1,(p.pos.x/pl.w*dw-W/2)/(dw-W)))}

/* ----- the picture: one picture tiled at run time (no stored 6x file) ----- */
var LW={url:null,busy:false,failed:false},lwTileSrc=WALLS.lisbon.img;
WALLS.lisbon.copies=1;
/* the one picture (the main view tiles it), and the long picture once tiled (else the one picture) */
WALLS.lisbon.tileImg=function(){return lwTileSrc.call(WALLS.lisbon)};
WALLS.lisbon.img=function(){return LAB.wallLen==="long"&&LW.url?LW.url:lwTileSrc.call(WALLS.lisbon)};
/* tile the picture into one canvas, then an object URL (over file:// the canvas cannot be read back: the readers keep the one picture) */
function lwPicture(){if(LW.url||LW.busy||LW.failed)return;LW.busy=true;var im=new Image();
  im.onload=function(){try{var n=LONG_WALL.copies,c=document.createElement("canvas");c.width=im.naturalWidth*n;c.height=im.naturalHeight;var x=c.getContext("2d");
      for(var k=0;k<n;k++)x.drawImage(im,k*im.naturalWidth,0);
      c.toBlob(function(b){LW.busy=false;if(!b){LW.failed=true;return}LW.url=URL.createObjectURL(b);lwPictureChanged()},"image/jpeg",0.92)}catch(e){LW.busy=false;LW.failed=true}};
  im.onerror=function(){LW.busy=false;LW.failed=true};im.src=WALLS.lisbon.tileImg()}
/* the picture's readers start again from the picture now (Wall Life's image, the stage's texture and palette, the scenes' photo) */
function lwPictureChanged(){LIFE.img=null;WH.pal=null;if(typeof TWSC!=="undefined")TWSC.photo=null;
  if(WH.gl)stageTexture(WALLS.lisbon.img()).then(function(t){WH.gl.wall=t;worldKick()}).catch(function(){});renderPhone(false);worldKick()}
/* the switch: the other wall, built from its authored state; Undo starts again (its steps hold the other wall) */
function labWallLength(len){if(len!=="long")len="short";if(len===LAB.wallLen)return;if(LAB.realLength)rtRealLength(false);LAB.wallLen=len;
  if(G.on)stopTour();if(typeof rtEndRoute==="function")rtEndRoute("the wall's length");findReset();tapClose();
  longWallApply(len);RT_MEMO={};undoPast.length=0;undoFuture.length=0;emit("undo.changed");emit("configChanged","edit");
  if(len==="long")lwPicture();lwPictureChanged();renderAll(true)}
if(LAB.wallLen==="long"){longWallApply("long");lwPicture()}
on("ptool.html",function(h){return h+'<button type="button" data-pt="longwall" aria-pressed="'+(LAB.wallLen==="long")+'" title="'+TXH("pbar_tip_longwall")+'">'+TXH("pbar_longwall")+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="longwall"]');if(!b)return;e.stopPropagation();e.preventDefault();labWallLength(LAB.wallLen==="long"?"short":"long")},true);
/* ----- the console's scene lw_walk (round P10.7w): the long wall walked through the developer's own controls (Lab only) ----- */
var LWSC={k:null};
/* a press on the search map's strip at a wall point (its fraction along the wall): the loupe opens there, as a finger does */
function lwStripPress(fx){var m=ph.querySelector(".fdm-map");if(!m)return false;var r=m.getBoundingClientRect(),o={bubbles:true,cancelable:true,composed:true,pointerId:61,pointerType:"touch",isPrimary:true,clientX:r.left+fx*r.width,clientY:r.top+r.height/2};
  m.dispatchEvent(new PointerEvent("pointerdown",o));m.dispatchEvent(new PointerEvent("pointerup",o));return true}
/* the section at the middle of the view (its number, 1 the left end), or 0 */
function lwSectionHere(){var g=camGeom(),ss=wallSections();if(!g.dw)return 0;var s=zoneSectionOf((g.W/2-g.ox)/g.dw*D.wall.plane.w,ss);return s?ss.indexOf(s)+1:0}
function lwPut(r){var k=LWSC.k||{};if(k.len&&LAB.wallLen!==k.len)labWallLength(k.len);findReset();if(k.len0)setProfile("length",k.len0,"settings");LWSC.k=null;return twPut(r)}
AGSCENES.push({id:"lw_walk",where:"wall",label:"The long wall · a walk along it by drags, a search for a place in another section through the keyboard's stand-in and the loupe on the strip, the strip's six chapters, the short wall and back by the preview bar's Long wall",
  q:T("nothing: drags the wall to the left three times, taps the search field, types c, a, s on the keyboard's stand-in, presses the strip at Castle Hill (east), then presses Long wall on the preview bar twice",
    "nada: arrasta a parede para a esquerda três vezes, toca no campo de pesquisa, escreve c, a, s no teclado substituto, carrega na faixa na Colina do Castelo (nascente) e depois carrega duas vezes em Parede longa na barra"),
  expect:T("The view walks right along the long wall into its second section and on; the search lists Castle Hill (east), four sections along, and the strip, just above the keyboard's stand-in, opens the loupe on it; the strip shows the six sections' chapters; Long wall off brings today's short wall (7 places, 4 sections), on again the long one (12 places, 6 sections)",
    "A vista anda para a direita ao longo da parede longa até à segunda secção e mais além; a pesquisa mostra a Colina do Castelo (nascente), quatro secções adiante, e a faixa, logo acima do teclado substituto, abre a lupa nela; a faixa mostra os capítulos das seis secções; Parede longa desligada traz a parede curta de hoje (7 lugares, 4 secções), ligada outra vez a longa (12 lugares, 6 secções)"),
  setup:function(){twSetup();LWSC.k={len:LAB.wallLen,len0:P.profile.length};if(LAB.wallLen!=="long")labWallLength("long");setProfile("length","classic","settings");findReset();goScreen("main",{stop:"closed"});ui.camZoom=1.1;longWallFrame();renderAll(true)},
  act:function(){var d={},bad=function(why){return lwPut([false,why,d])};
    // ----- 1. the walk: three drags to the left (the phone turned right along the wall)
    d.sec0=lwSectionHere();d.x0=ui.camX;twDrag(-700,0,8);twDrag(-700,0,8);twDrag(-700,0,8);d.x1=ui.camX;d.sec1=lwSectionHere();
    if(!(d.sec0===1&&d.sec1>=2&&d.x1>d.x0))return Promise.resolve(bad("the drags did not walk the view along the long wall (section "+d.sec0+" -> "+d.sec1+")"));
    // ----- 2. the search: the field tapped, c a s on the keyboard's stand-in
    var f=ph.querySelector(".fd--main .fd-q");if(!f)return Promise.resolve(bad("Main AR shows no search field"));gsTouch(f);f.focus();
    return gsWait(300).then(function(){d.kb=!!ph.querySelector(".lab-kb");["c","a","s"].forEach(function(k){gsTouch(ph.querySelector('[data-labkey="'+k+'"]'))});return gsWait(500)}).then(function(){
      var q=ph.querySelector(".fd-q"),kb=ph.querySelector(".lab-kb"),map=ph.querySelector(".fdmap");d.q=q&&q.value;d.rows=[].map.call(ph.querySelectorAll(".fd-row"),function(r){return r.textContent}).join(" | ");
      d.gap=kb&&map?Math.round(kb.getBoundingClientRect().top-map.getBoundingClientRect().bottom):null;var p=placeById("castle_hill_e");var ss=wallSections();d.secOf=p?ss.indexOf(zoneSectionOf(p.pos.x,ss))+1:0;
      if(!d.kb||d.q!=="cas"||d.rows.indexOf(L(p.name))<0||!(d.gap>=0&&d.gap<=24))return bad("the keyboard's stand-in did not type the search above the map (“"+d.q+"”, gap "+d.gap+")");
      // ----- 3. the loupe finds it: a press on the strip at its place
      d.chn=ph.querySelectorAll(".fdm-sec").length+1;d.chapters=wstChapters().map(function(c){return c.name}).join(" | ");
      if(!lwStripPress(p.pos.x/D.wall.plane.w))return bad("the search shows no strip");return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;
      var lp=ph.querySelector(".fdl"),pk=lp&&lp.querySelector('[data-fdlpick="castle_hill_e"]');d.loupe=!!lp;d.inLoupe=!!pk;d.secs=wallSections().length;
      if(!pk||d.secOf<=d.sec1)return bad("the loupe did not open on Castle Hill (east) in another section ("+d.secOf+")");
      if(d.secs!==6||d.chn!==6||d.chapters!==wallSections().map(function(s){return L(s.z.name)}).join(" | "))return bad("the strip did not show the six sections' chapters ("+d.chn+": "+d.chapters+")");
      // ----- 4. the short wall and back: the preview bar's Long wall, twice
      findReset();var b=document.querySelector('#ptool [data-pt="longwall"]');if(!b)return bad("the preview bar shows no Long wall");b.click();
      d.short=[LAB.wallLen,D.wall.pois.length,wallSections().length,D.wall.plane.w];b=document.querySelector('#ptool [data-pt="longwall"]');b.click();d.long=[LAB.wallLen,D.wall.pois.length,wallSections().length,D.wall.plane.w];
      if(d.short.join()!=="short,7,4,640"||d.long.join()!=="long,12,6,3840")return bad("Long wall did not switch to the short wall and back ("+d.short+" / "+d.long+")");
      return lwPut([true,"the drags walked from section "+d.sec0+" to "+d.sec1+"; c a s on the keyboard's stand-in found Castle Hill (east) in section "+d.secOf+" and the strip "+d.gap+" px above the keyboard opened the loupe on it; six chapters ("+d.chapters+"); Long wall: "+d.short.join(" ")+" then "+d.long.join(" "),d])})}});
