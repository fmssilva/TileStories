/* Ask the guide's console scenes for the M2 review round (the developer's notes of 2026-12-01), each through the visitor's own taps,
   checking what the phone shows (tests/test15j presses the same):
   - ot_row: On tap's one row, Story · Guide · Save · the media slot (Media with several, the medium's own button with one); Media's
     chooser and a medium opened from it; Guide starts the place's tour;
   - ot_world: On tap in the world: the tag beside its place, on the wall, tied by its line to the marker, clear of its place's box, the
     other markers, its standing model, the search and the bar, the line within Line at most; turned 30 deg the same; no free spot near
     enough: the docked card at the foot with the same row;
   - sys_notices: the app-state notices (offline, back online, the flat wall, the wall out of view, the pack offer) in one solid look,
     never glass, docked under the search, stacked, never on each other;
   - ptr_two: at most 2 pointers anywhere along the wall; the place picked in the search first among them;
   - round L2b, the composer (tests/test15n): ontap_recipes (every recipe x 4 looks: round L2c's merged Minimal, Sheet with tiles, Card
     only too; Card only opens the card), ontap_matrix (every part's options one at a time on
     the default recipe), ontap_turn (0-60 deg: the hinge). */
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
    models=[].map.call(ph.querySelectorAll("[data-m3dwall]"),otsBox).filter(function(r){return r.w>0}),bd=tapBand(),k=ph.querySelector(".tapc .tap-line__knot,.tapc .tcp-ring"),kb=k?otsBox(k):null,M=worldToScreen(p.pos.x,p.pos.y);
  return{box:b,own:hit(own),marks:marks.filter(hit).map(function(m){return m.id}),models:models.filter(hit).length,band:b.x>=bd.x0-1&&b.x+b.w<=bd.x1+1&&b.y>=bd.y0-1&&b.y+b.h<=bd.y1+1,
    knot:kb?Math.round(Math.hypot(kb.x+kb.w/2-M.x,kb.y+kb.h/2-M.y)):null,spot:ui.tap&&ui.tap.spot,plane:!!ph.querySelector(".tapc .tap-plane"),tf:(ph.querySelector(".tapc .tap-plane")||{style:{}}).style.transform||""}}
function otsWorldBad(w,max){return w.none?"no float":w.own?"the float covers its own place":w.marks.length?"the float covers "+w.marks.join():w.models?"the float covers a standing model":!w.band?"the float leaves the band":
  w.knot==null||w.knot>3?"the line's knot is not on the marker ("+w.knot+" px)":!w.spot||w.spot.cm>max+0.5?"the line is longer than Line at most":""}

AGSCENES.push({id:"ot_row",where:"wall",label:"On tap · one row: Story, Guide, Save, Media; Media opens its chooser; one medium shows its own button; Guide starts the tour",
  q:T("nothing: taps the Ribeira Palace, reads the row, taps Media then Gallery; taps the Twin-tower church; taps the palace again, then Guide","nada: toca no Paço da Ribeira, lê a fila, toca em Multimédia e em Galeria; toca na Igreja das duas torres; volta ao paço e toca em Guia"),
  expect:T("One row, never wrapping: Story, Guide, Save, Media. Media opens its four kinds (Then & now, Gallery, 3D, 360) the way the recipe says (the Plaque: in place of the line and the row, with Back) and Gallery opens the pictures. The Twin-tower church, with only pictures, shows Gallery in the slot. Guide starts the palace's tour.","Uma fila, sem quebrar: História, Guia, Guardar, Multimédia. Multimédia abre uma pequena escolha (Antes e agora, Galeria, 3D, 360) e Galeria abre as imagens. A Igreja das duas torres, só com imagens, mostra Galeria. Guia começa a visita do paço."),
  setup:otsSetup,
  act:function(){var d={},bad=function(why){return otsEnd([false,why,d])};tapOpen("ribeira_palace");
    // the entrance played out (its buttons pop in one after another) before the row is measured
    return gsWait(900).then(function(){d.row=otsRow();if(d.row.acts.join()!=="card,guide,save,media"||!d.row.one)return bad("the row is not Story, Guide, Save, Media in one line ("+JSON.stringify(d.row)+")");
      d.labels=[].map.call(ph.querySelectorAll(".tapc .tap-row .ts-ibtn__label"),function(x){return x.textContent}).join("|");
      gsTap('.tapc .tap-row [data-tapact="media"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;
      d.chooser=[].map.call(ph.querySelectorAll(".tapc .tap-media [data-tapact],.tapc .tcp-inline .tcp-grid [data-tapact],.tapc .tcp-over [data-tapact],.tapc .tcp-arcb [data-tapact]"),function(b){return b.dataset.tapact}).filter(function(a){return a!=="media"});
      d.back=!!ph.querySelector('.tapc [data-tapact="media"][aria-expanded="true"]');
      if(d.chooser.join()!=="then_now,gallery,model_screen,pano"||!d.back)return bad("Media does not open the four media with its way back ("+JSON.stringify(d)+")");
      gsTap('.tapc .tap-media [data-tapact="gallery"],.tapc .tcp-grid [data-tapact="gallery"],.tapc .tcp-over [data-tapact="gallery"],.tapc .tcp-arcb [data-tapact="gallery"]');return twUntil(function(){return ui.view==="viewer"},3000)}).then(function(r){if(Array.isArray(r))return r;d.viewer=r;if(!r)return bad("Gallery from the chooser did not open the pictures");
      goScreen("main",{stop:"closed"});renderPhone(false);tapOpen("twin_tower_church");return gsWait(900)}).then(function(r){if(Array.isArray(r))return r;d.twin=otsRow().acts.join();
      if(d.twin!=="card,guide,save,gallery")return bad("one medium does not take the slot with its own button ("+d.twin+")");
      tapClose();tapOpen("ribeira_palace");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;gsTap('.tapc .tap-row [data-tapact="guide"]');return twUntil(function(){return G.on},4000)}).then(function(r){if(Array.isArray(r))return r;d.tour=r;
      if(!r)return bad("Guide did not start the place's tour");
      return otsEnd([true,"the row "+d.labels+" in one line; Media's kinds: "+d.chooser.join(", ")+"; Gallery opened the viewer; the Twin-tower church: "+d.twin+"; Guide started the tour",d])})}});

AGSCENES.push({id:"ot_world",where:"wall",label:"On tap in the world · beside its place on the wall, tied by its line; clear of its place, the markers, its model, the search and the bar; turned 30°; too near: docked",
  q:T("nothing: taps the Ribeira Palace from the front, turns the phone 30°, then with Line at most 20 cm taps it again","nada: toca no Paço da Ribeira de frente, roda o telemóvel 30°, e com Linha no máximo 20 cm toca outra vez"),
  expect:T("The tag lies on the wall beside the palace, its line from the marker, covering neither the palace, its model, another marker, the search nor the bar; turned, it turns with the wall, the line still on the marker; with 20 cm there is no free spot that near, so the card docks at the foot with the same row.","A etiqueta fica na parede ao lado do paço, com a linha a partir do marcador, sem tapar o paço, o modelo, outro marcador, a pesquisa nem a barra; rodado, roda com a parede e a linha continua no marcador; com 20 cm não há lugar livre tão perto e o cartão fica em baixo com a mesma fila."),
  setup:otsSetup,
  act:function(){var d={},bad=function(why){return otsEnd([false,why,d])},p=placeById("ribeira_palace");otsCell("D.app.onTap.compose.facing","wall");D.app.onTap.line_cm=60;appTapDemo(0);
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
/* ----- round L2b: the composer's scenes (ontap_recipes, ontap_matrix, ontap_turn) and the measures they and tests/test15n read: the open
   float inside the screen band, every button at least 44 pt, no two words' boxes overlapping, every word 4.5:1 on its own ground ----- */
var OTS_TOUCH=44,OTS_WORDS_OVERLAP_PX2=1,OTS_CONTRAST=4.5;
// A word's ground: the first box up its tree with an opaque ground, else a drawn body's declared one (--tcp-ground), else none
function otsGroundOf(el){for(var e=el;e&&e!==ph&&!e.classList.contains("tapc");e=e.parentElement){var cs=getComputedStyle(e),bg=themeRgbaCss(cs.backgroundColor);if(bg[3]>=0.9)return bg;
    if(e.matches(".tcp-body,.tcp-plate,.tcp-mini__word,.tcp-kind,.tcp-chip")){var g=cs.getPropertyValue("--tcp-ground").trim();if(g)return themeRgbaCss(g)}}return null}
// Seen: shown, and no step-back (a dimmed body under Media's kinds) between it and the layer
function otsSeen(el){if(!el.getClientRects().length)return false;for(var e=el,a=1;e&&e!==ph;e=e.parentElement){var cs=getComputedStyle(e);if(cs.visibility==="hidden"||cs.display==="none")return false;a*=parseFloat(cs.opacity);if(a<0.5)return false}return true}
// The open layer's measures (the composed float, its arc, Media's kinds): {none, docked, band, small, overlap, low, plan, warns}
function otsComposeMeasure(){var c=ph.querySelector(".tapc:not(.tapdet)");if(!c||!ui.tap)return{none:true};if(ui.tap.docked)return{docked:true,plan:ui.tap.plan,warns:(ui.tap.warns||[]).map(function(w){return w.text})};
  var bd=tapBand(),out={band:true,small:[],overlap:[],low:[],plan:ui.tap.plan,warns:(ui.tap.warns||[]).map(function(w){return w.text}),boxes:0};
  [].forEach.call(c.querySelectorAll(".tap-float,.tcp-arcb,.tcp-over"),function(e){if(!otsSeen(e))return;var b=otsBox(e);out.boxes++;if(b.x<bd.x0-1||b.y<bd.y0-1||b.x+b.w>bd.x1+1||b.y+b.h>bd.y1+1){out.band=false;out.out=b}});
  [].forEach.call(c.querySelectorAll("[data-tapact]"),function(e){if(e.matches(".tcp-body,.tap-tag,.tap-pic,.tap-words")||!otsSeen(e))return;var b=otsBox(e);if(b.w<OTS_TOUCH-0.5||b.h<OTS_TOUCH-0.5)out.small.push(e.dataset.tapact+" "+Math.round(b.w)+"x"+Math.round(b.h))});
  /* each word's box in its own layout (inside the float: offsets from the float, so a turned plate, the sway or a tilted note is the
     words' own frame, not a wider screen box; the arc's words on the screen) */
  var words=[],tw=document.createTreeWalker(c,NodeFilter.SHOW_TEXT),n,pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;while((n=tw.nextNode())){if(!n.nodeValue.trim())continue;var el=n.parentElement;if(!el||el.closest("svg")||!otsSeen(el))continue;
    var fl=el.closest(".tap-float"),box=null;if(fl){var x=0,y=0,e=el;while(e&&e!==fl){x+=e.offsetLeft;y+=e.offsetTop;e=e.offsetParent}if(e===fl)box={x:x,y:y,w:el.offsetWidth,h:el.offsetHeight,g:"float"}}
    if(!box){var rg=document.createRange();rg.selectNodeContents(n);var r=rg.getBoundingClientRect();if(!r.width||!r.height)continue;box={x:(r.left-pr.left)/q,y:(r.top-pr.top)/q,w:r.width/q,h:r.height/q,g:"screen"}}
    if(!box.w||!box.h)continue;words.push({el:el,t:n.nodeValue.trim().slice(0,18),x:box.x,y:box.y,w:box.w,h:box.h,g:box.g})}
  words.forEach(function(a,i){for(var j=i+1;j<words.length;j++){var b=words[j];if(a.el===b.el||a.g!==b.g||a.el.contains(b.el)||b.el.contains(a.el))continue;var ix=Math.min(a.x+a.w,b.x+b.w)-Math.max(a.x,b.x),iy=Math.min(a.y+a.h,b.y+b.h)-Math.max(a.y,b.y);
      if(ix>0&&iy>0&&ix*iy>OTS_WORDS_OVERLAP_PX2)out.overlap.push(a.t+" / "+b.t+" "+Math.round(ix*iy)+" px2")}
    var g=otsGroundOf(a.el),f=themeRgbaCss(getComputedStyle(a.el).color),k=g?themeContrast(f,g):0;if(k<OTS_CONTRAST)out.low.push(a.t+" "+(g?k.toFixed(2):"no ground"))});
  out.words=words.length;return out}
// What a measure says is wrong ("" when nothing)
function otsComposeBad(m){return m.none?"nothing open":m.docked?"":!m.band?"leaves the band "+JSON.stringify(m.out):m.small.length?"buttons under 44 pt: "+m.small.join(", "):m.overlap.length?"words overlap: "+m.overlap.slice(0,3).join("; "):m.low.length?"words under 4.5:1: "+m.low.slice(0,3).join("; "):""}
// Set a design cell of On tap at the look now (the scope bar's options), only that cell
function otsCell(path,v){scopeSet(path,v,{fill:false})}
// Open (or repaint) the palace in the middle of the view, its entrance done: closed, then with Media's kinds open
function otsComposeOpen(media){if(!ui.tap||ui.tap.id!=="ribeira_palace"){appTapDemo(0)}ui.tap.slim=false;ui.tap.enter=false;ui.tap.media=!!media;tapPaint();return otsComposeMeasure()}
// A batch of combinations on the look now: each part set (others from the recipe), measured closed and open; the failures, the docked,
// the warnings hit. Lab only: tests/test15n runs every Body x Buttons place x Line x Sub-buttons x Layers in batches
function otsComposeSweep(list){var r={n:0,bad:[],docked:0,warns:{},opened:0},keep={};TAP_PART_ORDER.forEach(function(k){keep[k]=JSON.stringify(D.app.onTap.compose[k])});
  try{list.forEach(function(cmb){Object.keys(cmb).forEach(function(k){otsCell("D.app.onTap.compose."+k,cmb[k])});r.n++;
      [false,true].forEach(function(md){var m=otsComposeOpen(md),w=otsComposeBad(m);if(m.docked)r.docked++;if(md&&ui.tap.media&&ph.querySelector(".tcp-inline,.tcp-over,.tcp-arcb--close"))r.opened++;
        (m.warns||[]).forEach(function(t){r.warns[t]=(r.warns[t]||0)+1});if(w)r.bad.push(JSON.stringify(cmb)+(md?" open":"")+": "+w)})})}
  catch(e){r.bad.push("threw: "+e.message)}
  TAP_PART_ORDER.forEach(function(k){D.app.onTap.compose[k]=JSON.parse(keep[k])});return r}

AGSCENES.push({id:"ontap_recipes",where:"wall",label:"On tap · every recipe (12, W's looks merged) in the 4 looks: each opens on the Ribeira Palace, inside the screen, buttons 44 pt, no words on words, every word 4.5:1; Card only opens the card",
  q:T("nothing: picks each recipe in Premium and Playful, light and dark, and opens the palace","nada: escolhe cada receita em Premium e Playful, claro e escuro, e abre o paço"),
  expect:T("Plaque, Balloon bunch, Bubble, Fan-out, Panel + ring, Constellation (on a phone: Single, and the Editor says so), Signpost, Pinned note, Lectern and Minimal each open beside the palace in every look, readable and in reach; Sheet with tiles docks at the foot; Card only opens the card.","Placa, Balões, Balão de fala, Leque, Painel + anel, Constelação (num telemóvel: Simples, e o Editor diz porquê), Tabuleta, Nota afixada, Púlpito e Mínimo abrem ao lado do paço em todos os aspetos, legíveis e ao alcance; Folha com mosaicos fica ao fundo; Só o cartão abre o cartão."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],st0=P.profile.style,md0=P.profile.mode,i=0,looks=[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]],all=[];
    looks.forEach(function(l){TAP_RECIPES.forEach(function(r){all.push([l,r])})});
    var step=function(){if(i>=all.length){P.profile.style=st0;P.profile.mode=md0;emit("profileChanged","style");return otsEnd([!bad.length,bad.length?bad.slice(0,4).join(" | "):all.length+" openings: every recipe in every look inside the screen, its buttons 44 pt, its words apart and 4.5:1; Card only opened the card",d])}
      var l=all[i][0],r=all[i][1];i++;if(P.profile.style!==l[0]||P.profile.mode!==l[1]){P.profile.style=l[0];P.profile.mode=l[1];emit("profileChanged","style")}
      otsCell("D.app.onTap.recipe",r.key);tapClose();appTapDemo(0);
      /* Card only: no float, the place's card opened at its stop */
      if(r.parts.body==="cardonly"){var opened=!ui.tap&&ui.view==="main"&&ui.stop!=="closed";d.rows.push(l.join(" ")+" cardonly "+(opened?"the card at "+ui.stop:"no card"));if(!opened)bad.push(l.join(" ")+" Card only: the card did not open");
        sheetTo("closed");renderPhone(false);return gsWait(120).then(step)}
      ui.tap.enter=false;tapPaint();var m=otsComposeMeasure(),w=otsComposeBad(m);d.rows.push(l.join(" ")+" "+r.key+(m.docked?" docked":"")+(m.warns&&m.warns.length?" ("+m.warns.join("; ")+")":""));
      if(w)bad.push(l.join(" ")+" "+r.name+": "+w);return gsWait(120).then(step)};
    return step()}});

AGSCENES.push({id:"ontap_matrix",where:"wall",label:"On tap · every part's options one at a time on the default recipe: each applies, or falls back with its warning named",
  q:T("nothing: on the look's default recipe, sets each part to each of its options and opens the palace","nada: na receita por omissão do aspeto, põe cada parte em cada opção e abre o paço"),
  expect:T("Each option shows on the phone; an option that cannot go with the rest falls back and the Editor names why (\"Arc round the marker needs a marker: using Small dot\").","Cada opção aparece no telemóvel; uma opção que não combina com o resto recua e o Editor diz porquê."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],list=[];TAP_PART_ORDER.forEach(function(k){TAP_PARTS[k].opts.forEach(function(o){list.push([k,o])})});var i=0;
    var step=function(){if(i>=list.length)return otsEnd([!bad.length,bad.length?bad.slice(0,4).join(" | "):list.length+" options, each applied or named in a warning",d]);
      var k=list[i][0],o=list[i][1];i++;TAP_PART_ORDER.forEach(function(x){otsCell("D.app.onTap.compose."+x,"recipe")});otsCell("D.app.onTap.compose."+k,o.key);tapClose();appTapDemo(0);
      if(!ui.tap){var op=ui.view==="main"&&ui.stop!=="closed";d.rows.push(k+"="+o.key+" -> "+(op?"the card at "+ui.stop:"nothing"));if(!op)bad.push(k+" "+o.name+": the card did not open");sheetTo("closed");renderPhone(false);return gsWait(80).then(step)}
      ui.tap.enter=false;tapPaint();
      var m=otsComposeMeasure(),got=ui.tap.plan&&ui.tap.plan[k],named=(ui.tap.warns||[]).filter(function(w){return w.part===k}).map(function(w){return w.text});d.rows.push(k+"="+o.key+" -> "+got+(named.length?" ("+named.join("; ")+")":""));
      if(got!==o.key&&!named.length&&!(k==="picture"&&ui.tap.slim))bad.push(k+" "+o.name+": changed to "+got+" with no warning");if(k==="picture"&&ui.tap.slim)d.rows[d.rows.length-1]+=" (no room here: drawn without its picture)";var w=otsComposeBad(m);if(w)bad.push(k+" "+o.name+": "+w);return gsWait(80).then(step)};
    return step()}});

AGSCENES.push({id:"ontap_turn",where:"wall",label:"On tap · the phone turned 0 to 60 deg: the panel stays on the wall; past 30 deg it hinges toward the phone, never seen past 30",
  q:T("nothing: opens the palace and turns the phone from 0 to 60 degrees","nada: abre o paço e roda o telemóvel de 0 a 60 graus"),
  expect:T("Up to 30 degrees the panel lies flat on the wall; past it, it turns on its near edge so it is seen at 30 degrees at most; its line stays on the marker.","Até 30 graus o painel fica na parede; depois roda sobre a aresta mais próxima e nunca se vê a mais de 30 graus; a linha fica no marcador."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],yaws=[0,15,30,45,60],i=0;otsCell("D.app.onTap.compose.facing","wall");appTapDemo(0);
    var step=function(){if(i>=yaws.length){camTurn(0,0,0);return otsEnd([!bad.length,bad.length?bad.join(" | "):"0-60 deg: on the wall, hinged past "+TAP_DECL.hinge_deg+" deg, seen at most "+TAP_DECL.hinge_deg+" deg",d])}
      var y=yaws[i++];camTurn(y,0,0);if(ui.tap){ui.tap.enter=false;tapPaint()}var s=ui.tap&&ui.tap.spot;d.rows.push(y+" deg: "+(s?(s.wall?"wall":"phone")+" hinge "+(s.hinge||0).toFixed(0)+" seen "+(s.seen==null?"-":s.seen.toFixed(0)):"docked"));
      if(s&&s.wall&&s.seen!=null&&s.seen>TAP_DECL.hinge_deg+0.5)bad.push(y+" deg: seen at "+s.seen.toFixed(1));return gsWait(250).then(step)};
    return step()}});
