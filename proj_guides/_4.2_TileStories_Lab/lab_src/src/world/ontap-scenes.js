/* Ask the guide's console scenes for the M2 review round (the developer's notes of 2026-12-01), each through the visitor's own taps,
   checking what the phone shows (tests/test15j presses the same):
   - ot_row: On tap's one row, Story · Guide · Save · the media slot (Media with several, the medium's own button with one); Media's
     chooser and a medium opened from it; Guide starts the place's tour;
   - ot_world: On tap in the world: the tag beside its place, on the wall, tied by its line to the marker, clear of its place's box, the
     other markers, its standing model, the search and the bar, the line within Line at most; turned 30 deg the same; no free spot near
     enough: the docked card at the foot with the same row;
   - sys_notices: the app-state notices (offline, back online, the flat wall, the wall out of view, the pack offer) in one solid look,
     never glass, docked under the search, stacked, never on each other;
   - ptr_two: at most 2 pointers anywhere along the wall; the place picked in the search first among them. */
var OTSC={};
function otsSetup(){twSetup();OTSC.k={tap:JSON.stringify(D.app.onTap),ptr:JSON.stringify(D.app.pointing),fav:P.favourites.slice()};ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);renderPhone(false)}
function otsEnd(r){var k=OTSC.k||{};if(k.tap)D.app.onTap=JSON.parse(k.tap);if(k.ptr)D.app.pointing=JSON.parse(k.ptr);if(k.fav)P.favourites=k.fav;OTSC.k=null;
  LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();LAB.noAR=false;ui.packOffer=false;packOfferPaint();if(ui.view!=="main")goScreen("main",{stop:"closed"});return twPut(r)}
/* a phone box (px) of an element */
function otsBox(el){var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,r=el.getBoundingClientRect();return{x:(r.left-pr.left)/q,y:(r.top-pr.top)/q,w:r.width/q,h:r.height/q}}
/* the row's buttons as drawn: their actions, and whether they stand in one line */
function otsRow(){var bs=[].slice.call(ph.querySelectorAll(".tapc .tap-row [data-tapact]")),tops=bs.map(function(b){return Math.round(otsBox(b).y)});
  return{acts:bs.map(function(b){return b.dataset.tapact}),one:tops.every(function(t){return Math.abs(t-tops[0])<=2})}}
/* what On tap's float covers: the place's own box, another marker, a standing model, the band; and its line's knot on the marker */
function otsWorld(p){var f=ph.querySelector(".tapc .tap-float");if(!f)return{none:true};var b=otsBox(f),g=parseFloat(themeVar("--ts-space-1"))||4,hit=function(r){return lbHit(b,r,-g)},
    ob=wtPlaceBox(p),a=worldToScreen(ob.x0,ob.y0),z=worldToScreen(ob.x1,ob.y1),own={x:Math.min(a.x,z.x),y:Math.min(a.y,z.y),w:Math.abs(z.x-a.x),h:Math.abs(z.y-a.y)},
    marks=D.wall.pois.filter(function(q){return q!==p&&scopeShown(q,scopeNow())}).map(function(q){var s=worldToScreen(q.pos.x,q.pos.y);return{x:s.x-4,y:s.y-4,w:8,h:8,id:q.id}}),
    models=[].map.call(ph.querySelectorAll("[data-m3dwall]"),otsBox).filter(function(r){return r.w>0}),bd=tapBand(),k=ph.querySelector(".tapc .tap-line__knot"),kb=k?otsBox(k):null,M=worldToScreen(p.pos.x,p.pos.y);
  return{box:b,own:hit(own),marks:marks.filter(hit).map(function(m){return m.id}),models:models.filter(hit).length,band:b.x>=bd.x0-1&&b.x+b.w<=bd.x1+1&&b.y>=bd.y0-1&&b.y+b.h<=bd.y1+1,
    knot:kb?Math.round(Math.hypot(kb.x+kb.w/2-M.x,kb.y+kb.h/2-M.y)):null,spot:ui.tap&&ui.tap.spot,plane:!!ph.querySelector(".tapc .tap-plane"),tf:(ph.querySelector(".tapc .tap-plane")||{style:{}}).style.transform||""}}
function otsWorldBad(w,max){return w.none?"no float":w.own?"the float covers its own place":w.marks.length?"the float covers "+w.marks.join():w.models?"the float covers a standing model":!w.band?"the float leaves the band":
  w.knot==null||w.knot>3?"the line's knot is not on the marker ("+w.knot+" px)":!w.spot||w.spot.cm>max+0.5?"the line is longer than Line at most":""}

AGSCENES.push({id:"ot_row",where:"wall",label:"On tap · one row: Story, Guide, Save, Media; Media opens its chooser; one medium shows its own button; Guide starts the tour",
  q:T("nothing: taps the Ribeira Palace, reads the row, taps Media then Gallery; taps the Twin-tower church; taps the palace again, then Guide","nada: toca no Paço da Ribeira, lê a fila, toca em Multimédia e em Galeria; toca na Igreja das duas torres; volta ao paço e toca em Guia"),
  expect:T("One row, never wrapping: Story, Guide, Save, Media. Media opens a small chooser (Then & now, Gallery, 3D, 360) and Gallery opens the pictures. The Twin-tower church, with only pictures, shows Gallery in the slot. Guide starts the palace's tour.","Uma fila, sem quebrar: História, Guia, Guardar, Multimédia. Multimédia abre uma pequena escolha (Antes e agora, Galeria, 3D, 360) e Galeria abre as imagens. A Igreja das duas torres, só com imagens, mostra Galeria. Guia começa a visita do paço."),
  setup:otsSetup,
  act:function(){var d={},bad=function(why){return otsEnd([false,why,d])};tapOpen("ribeira_palace");
    // the entrance played out (its buttons pop in one after another) before the row is measured
    return gsWait(900).then(function(){d.row=otsRow();if(d.row.acts.join()!=="card,guide,save,media"||!d.row.one)return bad("the row is not Story, Guide, Save, Media in one line ("+JSON.stringify(d.row)+")");
      d.labels=[].map.call(ph.querySelectorAll(".tapc .tap-row .ts-ibtn__label"),function(x){return x.textContent}).join("|");
      gsTap('.tapc .tap-row [data-tapact="media"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      d.chooser=[].map.call(ph.querySelectorAll(".tapc .tap-media [data-tapact]"),function(b){return b.dataset.tapact});d.still=otsRow().acts.join();
      if(d.chooser.join()!=="then_now,gallery,model_screen,pano"||d.still!=="card,guide,save,media")return bad("Media's chooser does not offer the four media over the row");
      gsTap('.tapc .tap-media [data-tapact="gallery"]');return twUntil(function(){return ui.view==="viewer"},3000)}).then(function(r){if(Array.isArray(r))return r;d.viewer=r;if(!r)return bad("Gallery from the chooser did not open the pictures");
      goScreen("main",{stop:"closed"});renderPhone(false);tapOpen("twin_tower_church");return gsWait(900)}).then(function(r){if(Array.isArray(r))return r;d.twin=otsRow().acts.join();
      if(d.twin!=="card,guide,save,gallery")return bad("one medium does not take the slot with its own button ("+d.twin+")");
      tapClose();tapOpen("ribeira_palace");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;gsTap('.tapc .tap-row [data-tapact="guide"]');return twUntil(function(){return G.on},4000)}).then(function(r){if(Array.isArray(r))return r;d.tour=r;
      if(!r)return bad("Guide did not start the place's tour");
      return otsEnd([true,"the row "+d.labels+" in one line; Media's chooser: "+d.chooser.join(", ")+"; Gallery opened the viewer; the Twin-tower church: "+d.twin+"; Guide started the tour",d])})}});

AGSCENES.push({id:"ot_world",where:"wall",label:"On tap in the world · beside its place on the wall, tied by its line; clear of its place, the markers, its model, the search and the bar; turned 30°; too near: docked",
  q:T("nothing: taps the Ribeira Palace from the front, turns the phone 30°, then with Line at most 20 cm taps it again","nada: toca no Paço da Ribeira de frente, roda o telemóvel 30°, e com Linha no máximo 20 cm toca outra vez"),
  expect:T("The tag lies on the wall beside the palace, its line from the marker, covering neither the palace, its model, another marker, the search nor the bar; turned, it turns with the wall, the line still on the marker; with 20 cm there is no free spot that near, so the card docks at the foot with the same row.","A etiqueta fica na parede ao lado do paço, com a linha a partir do marcador, sem tapar o paço, o modelo, outro marcador, a pesquisa nem a barra; rodado, roda com a parede e a linha continua no marcador; com 20 cm não há lugar livre tão perto e o cartão fica em baixo com a mesma fila."),
  setup:otsSetup,
  act:function(){var d={},bad=function(why){return otsEnd([false,why,d])},p=placeById("ribeira_palace");D.app.onTap.placement="wall";D.app.onTap.line_cm=60;tapOpen("ribeira_palace");
    return gsWait(700).then(function(){d.front=otsWorld(p);var w=otsWorldBad(d.front,60);if(w)return bad("from the front: "+w);if(!d.front.plane)return bad("the float is not on the wall's plane");
      camTurn(30,0,0);renderPhone(false);return gsWait(700)}).then(function(r){if(Array.isArray(r))return r;d.turned=otsWorld(p);var w=otsWorldBad(d.turned,60);if(w)return bad("turned 30°: "+w);if(!/rotateY\(30/.test(d.turned.tf))return bad("turned, the float does not lie on the wall ("+d.turned.tf+")");
      camTurn(0,0,0);tapClose();D.app.onTap.line_cm=20;tapOpen("ribeira_palace");return gsWait(700)}).then(function(r){if(Array.isArray(r))return r;d.near={docked:!!ph.querySelector(".tapc .tap-docked"),row:otsRow().acts.join()};
      if(!d.near.docked||d.near.row!=="card,guide,save,media")return bad("with Line at most 20 cm the card did not dock with the row ("+JSON.stringify(d.near)+")");
      return otsEnd([true,"front: on the wall, side "+d.front.spot.side+", the line "+Math.round(d.front.spot.cm)+" cm, its knot on the marker; turned 30°: "+d.turned.spot.side+", "+Math.round(d.turned.spot.cm)+" cm; Line at most 20 cm: docked with Story, Guide, Save, Media",d])})}});

AGSCENES.push({id:"sys_notices",where:"wall",label:"App-state notices · offline, back online, the flat wall, the wall out of view, the pack offer: one solid look under the search, never glass",
  q:T("nothing: the network drops, OK folds the banner, the network returns; a phone without AR; the phone turned away; the pack offer","nada: a rede cai, OK recolhe o aviso, a rede volta; um telemóvel sem RA; o telemóvel virado para o lado; a oferta do pacote"),
  expect:T("Each notice is solid (never glass), with small corners and its status colour on its edge, docked under the search, stacked without touching, never in the middle of the wall.","Cada aviso é sólido (nunca vidro), de cantos pequenos e com a cor do estado na borda, sob a pesquisa, empilhados sem se tocarem, nunca a meio da parede."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=function(why){return otsEnd([false,why,d])},edge=parseFloat(themeVar("--ts-system-edge"))||4,
    look=function(name){var ms=[].slice.call(ph.querySelectorAll(".ts-sysdock .ts-message"));if(!ms.length)return name+": none shown";var top=ph.querySelector(".mainc .mn-top"),tb=top?otsBox(top):null,boxes=ms.map(otsBox);
      for(var i=0;i<ms.length;i++){var m=ms[i],cs=getComputedStyle(m),dock=m.closest(".ts-sysdock");d.rows.push(name+": "+cs.backgroundColor+" "+cs.borderLeftWidth);
        if(!m.classList.contains("ts-message--system"))return name+": not the system form";if(/rgba\(.*, 0(\.\d+)?\)$/.test(cs.backgroundColor)&&!/, 1\)$/.test(cs.backgroundColor))return name+": its ground is see-through ("+cs.backgroundColor+")";
        if((cs.backdropFilter||"none")!=="none")return name+": glass (a blur)";if(Math.abs(parseFloat(cs.borderLeftWidth)-edge)>0.5&&!m.classList.contains("ts-message--notice-tile")&&!m.classList.contains("ts-message--notice-disc"))return name+": no status edge";
        if(m.classList.contains("ts-message--notice-disc")){var ic=m.querySelector(".ts-message__icon");if(!ic||getComputedStyle(ic).borderRadius==="0px")return name+": no status disc"}
        if(!dock||!dock.classList.contains("ts-sysdock--top"))return name+": not in the dock under the search";if(tb&&boxes[i].y<tb.y+tb.h)return name+": over the search";
        for(var j=0;j<i;j++)if(lbHit(boxes[i],boxes[j],0))return name+": on another notice"}return""};
    LAB.phone.net="offline";netFollow();var w=look("offline");if(w)return Promise.resolve(bad(w));gsTap("[data-netok]");
    return gsWait(200).then(function(){var w=look("the offline mark");if(w)return bad(w);LAB.noAR=true;renderPhone(false);return gsWait(200)}).then(function(r){if(Array.isArray(r))return r;var w=look("the mark and the flat wall");if(w)return bad(w);
      d.stack=ph.querySelectorAll(".ts-sysdock--top .ts-message").length;if(d.stack<2)return bad("the flat wall and the offline mark do not stack");LAB.noAR=false;LAB.phone.net=null;netFollow();renderPhone(false);return gsWait(200)}).then(function(r){if(Array.isArray(r))return r;
      var w=look("back online");if(w)return bad(w);camTurn(70,0,0);renderPhone(false);return gsWait(200)}).then(function(r){if(Array.isArray(r))return r;var w=look("the wall out of view");if(w)return bad(w);
      camTurn(0,0,0);P.packs={full:"none",offered:false};ui.fbx.consent=false;packOfferShow();return gsWait(200)}).then(function(r){if(Array.isArray(r))return r;var w=look("the pack offer");if(w)return bad(w);
      return otsEnd([true,"offline, the mark, the mark with the flat wall ("+d.stack+" stacked), back online, the wall out of view and the pack offer: solid, their status edge, docked under the search",d])})}});

AGSCENES.push({id:"ptr_two",where:"wall",label:"Pointers · at most 2 anywhere along the wall; the place picked in the search first among them",
  q:T("nothing: pans the wall end to end; then picks the Hilltop convent in the search while it is off the screen","nada: percorre a parede de ponta a ponta; depois escolhe o Convento do alto na pesquisa quando está fora do ecrã"),
  expect:T("Never more than 2 pointers at the screen's edges; with a place picked off the screen, its pointer is the first of the 2.","Nunca mais de 2 setas nas margens do ecrã; com um lugar escolhido fora do ecrã, a sua seta é a primeira das 2."),
  setup:otsSetup,
  act:function(){var d={n:[]},bad=function(why){return otsEnd([false,why,d])};D.app.pointing.max=2;D.app.pointing.others="top";
    [0,0.25,0.5,0.75,1].forEach(function(x){ui.camX=x;camTurn(0,0,0);renderPhone(false);d.n.push(ph.querySelectorAll(".mn-ptr:not([hidden])").length)});
    if(Math.max.apply(null,d.n)>2||Math.max.apply(null,d.n)<1)return Promise.resolve(bad("pointers along the wall: "+d.n.join(",")));
    var far=D.wall.pois.filter(function(q){var s=worldToScreen(q.pos.x,q.pos.y);return q.card&&(s.x<0||s.x>ph.offsetWidth)})[0];if(!far)return Promise.resolve(bad("no place off the screen"));d.pick=far.id;
    tapOpen(far.id,{find:true});renderPhone(false);return gsWait(300).then(function(){var ps=[].slice.call(ph.querySelectorAll(".mn-ptr"));d.tg=ps.map(function(e){return e.dataset.mainptr+(e.classList.contains("is-tg")?"*":"")});
      if(ps.length>2||!ps.length||ps[0].dataset.mainptr!==far.id||!ps[0].classList.contains("is-tg"))return bad("the picked place is not the first of at most 2 pointers ("+d.tg.join()+")");
      return otsEnd([true,"pointers along the wall: "+d.n.join(", ")+"; picked "+far.id+": "+d.tg.join(", "),d])})}});
