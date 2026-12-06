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
     the default recipe), ontap_turn (0-60 deg: the hinge);
   - round L3b, the developer's review (tests/test15nb): ontap_bodystays (every pickable option of every other part on every body: the
     body never changes; a greyed one forced: the dependent yields), ontap_visible (each pickable option of each part a body draws changes
     the drawing), ontap_turnsweep (every recipe through yaw -60..60 and pitch -40..40: the body stays, on the screen, its centre < 24 pt a
     5 deg step), ontap_string (the bunch: one main string to the balloon's tie, every tie on it, no knot), ontap_picture (every picture
     covers its frame), ontap_lines (every Line x body draws or is greyed), ontap_selected (the marker's selected state, Media's open
     button in every Button look), ontap_offwall (the view past the wall's edge). */
var OTSC={};
function otsSetup(){twSetup();OTSC.k={tap:JSON.stringify(D.app.onTap),ptr:JSON.stringify(D.app.pointing),fav:P.favourites.slice()};ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);renderPhone(false)}
function otsEnd(r){var k=OTSC.k||{};if(k.tap)D.app.onTap=JSON.parse(k.tap);if(k.ptr)D.app.pointing=JSON.parse(k.ptr);if(k.fav)P.favourites=k.fav;OTSC.k=null;
  LAB.phone.net=null;ui.net={state:null,shown:"",at:0,sent:0};netPaint();LAB.noAR=false;ui.packOffer=false;packOfferPaint();if(ui.view!=="main")goScreen("main",{stop:"closed"});return twPut(r)}
/* a phone box (px) of an element */
function otsBox(el){var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,r=el.getBoundingClientRect();return{x:(r.left-pr.left)/q,y:(r.top-pr.top)/q,w:r.width/q,h:r.height/q}}
/* the row's buttons as drawn: their actions, and whether they stand in one line */
// (each top in the row's own layout: a plate turned a degree, Fan-out's, keeps its row one line)
function otsRow(){var bs=[].slice.call(ph.querySelectorAll(".tapc .tap-row [data-tapact]")),tops=bs.map(function(b){var y=0,e=b;while(e){y+=e.offsetTop;e=e.offsetParent}return Math.round(y)});
  return{acts:bs.map(function(b){return b.dataset.tapact}),one:tops.every(function(t){return Math.abs(t-tops[0])<=2})}}
/* what On tap's float covers: the place's own box, another marker, a standing model, the band; and its line's knot on the marker */
function otsWorld(p){var f=ph.querySelector(".tapc .tap-float");if(!f)return{none:true};var b=otsBox(f),g=parseFloat(themeVar("--ts-space-1"))||4,hit=function(r){return lbHit(b,r,-g)},
    ob=wtPlaceBox(p),a=worldToScreen(ob.x0,ob.y0),z=worldToScreen(ob.x1,ob.y1),own={x:Math.min(a.x,z.x),y:Math.min(a.y,z.y),w:Math.abs(z.x-a.x),h:Math.abs(z.y-a.y)},
    marks=D.wall.pois.filter(function(q){return q!==p&&scopeShown(q,scopeNow())}).map(function(q){var s=worldToScreen(q.pos.x,q.pos.y);return{x:s.x-4,y:s.y-4,w:8,h:8,id:q.id}}),
    models=[].map.call(ph.querySelectorAll("[data-m3dwall]"),otsBox).filter(function(r){return r.w>0}),bd=worldBand(),k=ph.querySelector(".tapc .tap-line__knot,.tapc .tcp-ring"),kb=k?otsBox(k):null,M=worldToScreen(p.pos.x,p.pos.y);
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

AGSCENES.push({id:"ot_world",where:"wall",label:"On tap in the world · beside its place on the wall, tied by its line; clear of its place, the markers, its model, the search and the bar; turned 30°; too near: the same body, inside the screen",
  q:T("nothing: taps the Ribeira Palace from the front, turns the phone 30°, then with Line at most 20 cm taps it again","nada: toca no Paço da Ribeira de frente, roda o telemóvel 30°, e com Linha no máximo 20 cm toca outra vez"),
  expect:T("The tag lies on the wall beside the palace, its line from the marker, covering neither the palace, its model, another marker, the search nor the bar; turned, it turns with the wall, the line still on the marker; with 20 cm there is no free spot that near, yet the panel keeps its body and stays inside the screen (it never turns into the docked card).","A etiqueta fica na parede ao lado do paço, com a linha a partir do marcador, sem tapar o paço, o modelo, outro marcador, a pesquisa nem a barra; rodado, roda com a parede e a linha continua no marcador; com 20 cm não há lugar livre tão perto, mas o painel mantém o corpo e fica dentro do ecrã (nunca passa a cartão em baixo)."),
  setup:otsSetup,
  act:function(){var d={},bad=function(why){return otsEnd([false,why,d])},p=placeById("ribeira_palace");D.app.onTap.world.turn.cap=null;D.app.onTap.world.line_cm=null;appTapDemo(0);
    return gsWait(700).then(function(){d.front=otsWorld(p);var w=otsWorldBad(d.front,60);if(w)return bad("from the front: "+w);if(!d.front.plane)return bad("the float is not on the wall's plane");
      camTurn(30,0,0);renderPhone(false);return gsWait(700)}).then(function(r){if(Array.isArray(r))return r;d.turned=otsWorld(p);var w=otsWorldBad(d.turned,60);if(w&&!(w==="the float covers its own place"&&d.turned.spot&&d.turned.spot.clamped))return bad("turned 30°: "+w);if(!/rotateY\(30/.test(d.turned.tf))return bad("turned, the float does not lie on the wall ("+d.turned.tf+")");
      camTurn(0,0,0);tapClose();D.app.onTap.world.line_cm=20;tapOpen("ribeira_palace");return gsWait(700)}).then(function(r){if(Array.isArray(r))return r;var w=otsWorld(p),R=tapRecipe(tapRecipeOf(p));d.near={docked:!!ph.querySelector(".tapc .tap-docked"),body:ui.tap&&ui.tap.plan&&ui.tap.plan.body,band:w.band};
      if(d.near.docked||d.near.body!==R.parts.body||!d.near.band)return bad("with Line at most 20 cm the panel did not keep its body inside the screen ("+JSON.stringify(d.near)+")");
      return otsEnd([true,"front: on the wall, side "+d.front.spot.side+", the line "+Math.round(d.front.spot.cm)+" cm, its knot on the marker; turned 30°: "+d.turned.spot.side+", "+Math.round(d.turned.spot.cm)+" cm; Line at most 20 cm: the same "+d.near.body+" inside the screen",d])})}});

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
  var bd=worldBand(),out={band:true,small:[],overlap:[],low:[],plan:ui.tap.plan,warns:(ui.tap.warns||[]).map(function(w){return w.text}),boxes:0};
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
function otsComposeOpen(media){if(!ui.tap||ui.tap.id!=="ribeira_palace"){appTapDemo(0)}ui.tap.enter=false;ui.tap.media=!!media;tapPaint();return otsComposeMeasure()}
// A batch of combinations on the look now: each part set (others from the recipe), measured closed and open; the failures, the docked,
// the warnings hit; a combination with a greyed option (it cannot be picked) counted apart. Lab only: tests/test15n runs every Body x
// Buttons place x Line x Sub-buttons x Layers in batches
function otsComposeSweep(list){var r={n:0,greyed:0,bad:[],docked:0,warns:{},opened:0},keep={},env=tapEnv(),rc=pv("D.app.onTap.recipe");TAP_PART_ORDER.forEach(function(k){keep[k]=JSON.stringify(D.app.onTap.compose[k])});
  try{list.forEach(function(cmb){var x=tapComposeResolve(rc,cmb,env);if(x.warns.length||Object.keys(cmb).some(function(k){return x.plan[k]!==cmb[k]&&x.unused.indexOf(k)<0})){r.greyed++;return}
      Object.keys(cmb).forEach(function(k){otsCell("D.app.onTap.compose."+k,cmb[k])});r.n++;
      [false,true].forEach(function(md){var m=otsComposeOpen(md),w=otsComposeBad(m);if(m.docked)r.docked++;if(md&&ui.tap.media&&ph.querySelector(".tcp-inline,.tcp-over,.tcp-arcb--close"))r.opened++;
        (m.warns||[]).forEach(function(t){r.warns[t]=(r.warns[t]||0)+1});if(w)r.bad.push(JSON.stringify(cmb)+(md?" open":"")+": "+w)})})}
  catch(e){r.bad.push("threw: "+e.message)}
  TAP_PART_ORDER.forEach(function(k){D.app.onTap.compose[k]=JSON.parse(keep[k])});return r}

AGSCENES.push({id:"ontap_recipes",where:"wall",label:"On tap · every recipe (12, W's looks merged) in the 4 looks: each opens on the Ribeira Palace, inside the screen, buttons 44 pt, no words on words, every word 4.5:1; Card only opens the card",
  q:T("nothing: picks each recipe in Premium and Playful, light and dark, and opens the palace","nada: escolhe cada receita em Premium e Playful, claro e escuro, e abre o paço"),
  expect:T("Plaque, Balloon bunch, Bubble, Fan-out, Panel + ring, Constellation (on a phone: Single, and the Editor says so), Signpost, Pinned note, Lectern and Minimal each open beside the palace in every look, readable and in reach; Sheet with tiles docks at the foot; Card only opens the card.","Placa, Balões, Balão de fala, Leque, Painel + anel, Constelação (num telemóvel: Simples, e o Editor diz porquê), Tabuleta, Nota afixada, Púlpito e Mínimo abrem ao lado do paço em todos os aspetos, legíveis e ao alcance; Folha com mosaicos fica ao fundo; Só o cartão abre o cartão."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],st0=P.profile.theme,md0=P.profile.mode,i=0,looks=[["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]],all=[];
    looks.forEach(function(l){TAP_RECIPES.forEach(function(r){all.push([l,r])})});
    var step=function(){if(i>=all.length){P.profile.theme=st0;P.profile.mode=md0;emit("profileChanged","theme");return otsEnd([!bad.length,bad.length?bad.slice(0,4).join(" | "):all.length+" openings: every recipe in every look inside the screen, its buttons 44 pt, its words apart and 4.5:1; Card only opened the card",d])}
      var l=all[i][0],r=all[i][1];i++;if(P.profile.theme!==l[0]||P.profile.mode!==l[1]){P.profile.theme=l[0];P.profile.mode=l[1];emit("profileChanged","theme")}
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
      if(got!==o.key&&!named.length&&ui.tap.plan&&(ui.tap.plan.unused||[]).indexOf(k)<0&&tapUses(ui.tap.plan,k))bad.push(k+" "+o.name+": changed to "+got+" with no warning");var w=otsComposeBad(m);if(w)bad.push(k+" "+o.name+": "+w);return gsWait(80).then(step)};
    return step()}});

AGSCENES.push({id:"ontap_turn",where:"wall",label:"On tap · the phone turned 0 to 60 deg: the panel stays on the wall and turns toward the phone up to the Wall panel's cap (30 deg)",
  q:T("nothing: opens the palace and turns the phone from 0 to 60 degrees","nada: abre o paço e roda o telemóvel de 0 a 60 graus"),
  expect:T("The panel turns toward the phone as it turns, up to 30 degrees (On tap › In the world › Turn, at most); past it, it is seen at the rest of the angle; its line stays on the marker.","O painel roda para o telemóvel até 30 graus (On tap › No mundo › Virar, no máximo); depois vê-se com o resto do ângulo; a linha fica no marcador."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],yaws=[0,15,30,45,60],i=0,cap=worldClassOf("ontap").turn.cap;appTapDemo(0);
    var step=function(){if(i>=yaws.length){camTurn(0,0,0);return otsEnd([!bad.length,bad.length?bad.join(" | "):"0-60 deg: on the wall, turned toward the phone up to "+cap+" deg (On tap's turn cap), seen at yaw minus the turn",d])}
      var y=yaws[i++];camTurn(y,0,0);if(ui.tap){ui.tap.enter=false;tapPaint()}var s=ui.tap&&ui.tap.spot;d.rows.push(y+" deg: "+(s?(s.wall?"wall":"phone")+" hinge "+(s.hinge||0).toFixed(0)+" seen "+(s.seen==null?"-":s.seen.toFixed(0)):"docked"));
      if(s&&s.wall&&(Math.abs((s.hinge||0)-Math.min(cap,y))>0.5||s.seen==null||Math.abs(s.seen-(y-Math.min(cap,y)))>0.5))bad.push(y+" deg: turned "+(s.hinge||0).toFixed(1)+", seen at "+(s.seen==null?"-":s.seen.toFixed(1)));return gsWait(250).then(step)};
    return step()}});

/* ----- round L3b, the developer's review (tests/test15nb presses these) ----- */
var OTS_STEP_PT=24,OTS_COVER=0.98,OTS_TIE_PT=1.5;
// Every compose cell back to the recipe (the look's cell), the recipe the look's default or the one named
function otsReset(rc){otsCell("D.app.onTap.recipe",rc||TAP_STYLE_RECIPE[themeStyleOf(P.profile.theme)]);TAP_PART_ORDER.forEach(function(k){otsCell("D.app.onTap.compose."+k,"recipe")})}
// The palace's plan now and the env the Editor greys with
function otsPlan(){var p=placeById("ribeira_palace");return tapPlanFor(p)}
// Paint the palace now (its entrance done, the slide settled) and read the plan
function otsPaint(media){if(!ui.tap||ui.tap.id!=="ribeira_palace")appTapDemo(ui.camYaw||0);if(!ui.tap)return null;ui.tap.enter=false;ui.tap.media=!!media;tapPaint();otsSettle();return ui.tap&&ui.tap.plan}
// The float's slide finished at once (the checks read where it rests)
function otsSettle(){if(ui.tap&&ui.tap.slide){ui.tap.slide.t0=-1e9;tapPaint()}}
// A drawing's signature: what the eye sees of the layer (each element's box, ground, ink, its paths and the motion it plays) and the
// marker's pixels on the wall
function otsSig(){var c=ph.querySelector(".tapc:not(.tapdet)");if(!c)return"none";var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,out=[];
  c.querySelectorAll("*").forEach(function(e){if(e.closest("svg")&&e.tagName.toLowerCase()!=="path"&&e.tagName.toLowerCase()!=="circle")return;var r=e.getBoundingClientRect();if(!r.width&&!r.height)return;var cs=getComputedStyle(e);
    out.push([Math.round((r.left-pr.left)/q),Math.round((r.top-pr.top)/q),Math.round(r.width/q),Math.round(r.height/q),cs.backgroundColor,cs.color,cs.fontWeight,cs.stroke,cs.strokeWidth,cs.strokeDasharray,cs.animationName,cs.fill,otsHash(cs.backgroundImage),e.getAttribute("d")||""].join(","))});
  var wc=document.getElementById("world"),p=placeById("ribeira_palace"),m=p&&worldToScreen(p.pos.x,p.pos.y),px="";WORLD.focusT0=-1e9;worldFrame();
  if(wc&&m){var k=wc.width/ph.offsetWidth,x=wc.getContext("2d").getImageData(Math.max(0,Math.round(m.x*k)-14),Math.max(0,Math.round(m.y*k)-14),28,28).data,sum=0;for(var i=0;i<x.length;i+=16)sum=(sum*31+x[i]+x[i+1]*3+x[i+2]*7)%1000003;px=sum}
  return out.join("|")+"#"+px}
// A string's short hash (a ground's picture or drawn frame told apart)
function otsHash(t){var h=0;for(var i=0;i<t.length;i++)h=(h*31+t.charCodeAt(i))%1000003;return h}
// Each part's state where its options show: Sub-buttons with Media open, Facing turned, Lift turned (its parallax); the Entrance and the
// Idle are motion: drawn with motion on (the entrance as it opens)
var OTS_PART_STATE={sub:{media:true},lift:{yaw:25},entrance:{motion:true,enter:true},idle:{motion:true}};

AGSCENES.push({id:"ontap_bodystays",where:"wall",label:"On tap · the body never changes: on every body, every option of every other part that can be picked leaves the body as it is; a greyed one forced in: the dependent yields, the body stays",
  q:T("nothing: on each body, picks each option of each other part and opens the palace","nada: em cada corpo, escolhe cada opção de cada outra parte e abre o paço"),
  expect:T("The body stays the one picked every time; an option greyed for that body (its reason named in the Editor) never changes the body, even when forced into the data.","O corpo fica sempre o escolhido; uma opção acinzentada para esse corpo (com a razão no Editor) nunca muda o corpo, mesmo forçada nos dados."),
  setup:otsSetup,
  act:function(){var d={picks:0,greyed:0,rows:[]},bad=[],env=tapEnv();
    TAP_PARTS.body.opts.forEach(function(B){otsReset();otsCell("D.app.onTap.compose.body",B.key);
      TAP_PART_ORDER.forEach(function(k){if(k==="body")return;TAP_PARTS[k].opts.forEach(function(o){var base=otsPlan().plan,why=tapOptionWhy(k,o.key,base,env);
        otsCell("D.app.onTap.compose."+k,o.key);var r=otsPlan();if(why)d.greyed++;else d.picks++;
        if(r.plan.body!==B.key)bad.push(B.key+": "+k+"="+o.key+(why?" (greyed: "+why+")":"")+" changed the body to "+r.plan.body);
        if(!why&&tapUses(r.plan,k)&&r.plan[k]!==o.key&&!r.warns.some(function(w){return w.part===k}))bad.push(B.key+": "+k+"="+o.key+" pickable but drawn as "+r.plan[k]+" with no warning");
        if(B.key!=="cardonly"&&!why&&d.picks%7===0){var pl=otsPaint(false);if(!pl||pl.body!==B.key)bad.push(B.key+": "+k+"="+o.key+" painted another body ("+(pl&&pl.body)+")")}
        otsCell("D.app.onTap.compose."+k,"recipe")})})});
    otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.slice(0,6).join(" | "):d.picks+" picks and "+d.greyed+" greyed options on "+TAP_PARTS.body.opts.length+" bodies: the body never changed",d])}});

AGSCENES.push({id:"ontap_visible",where:"wall",label:"On tap · every option that can be picked shows: on each body, each pickable option of each part it draws changes the drawing (Sub-buttons with Media open, Facing and Lift turned)",
  q:T("nothing: on each body, draws each pickable option of each part and compares what the phone shows","nada: em cada corpo, desenha cada opção possível de cada parte e compara o que o telemóvel mostra"),
  expect:T("No two pickable options of a part draw the same phone on any body.","Nenhumas duas opções possíveis de uma parte desenham o mesmo telemóvel em nenhum corpo."),
  setup:otsSetup,
  act:function(){var d={n:0,same:[]},env=tapEnv();
    TAP_PARTS.body.opts.forEach(function(B){if(B.key==="cardonly"||B.key==="sheet")return;otsReset();otsCell("D.app.onTap.compose.body",B.key);
      TAP_PART_ORDER.forEach(function(k){if(k==="body")return;var base=otsPlan().plan;if(!tapUses(base,k)||(otsPlan().unused||[]).indexOf(k)>=0)return;var st=OTS_PART_STATE[k]||{},seen={};
        if(st.motion)twMotion("");tapClose();appTapDemo(st.yaw||0);
        TAP_PARTS[k].opts.forEach(function(o){if(tapOptionWhy(k,o.key,base,env))return;otsCell("D.app.onTap.compose."+k,o.key);if(!ui.tap)appTapDemo(st.yaw||0);if(!ui.tap)return;
          ui.tap.enter=!!st.enter;ui.tap.media=!!st.media;ui.tap.keep=null;tapPaint();if(!st.enter)otsSettle();if(!ui.tap||!ui.tap.plan||ui.tap.plan[k]!==o.key)return;
          var sg=otsSig();d.n++;if(seen[sg])d.same.push(B.key+": "+k+" "+seen[sg]+" = "+o.key);else seen[sg]=o.key});
        if(st.motion)twMotion("reduced");otsCell("D.app.onTap.compose."+k,"recipe");camTurn(0,0,0)})});
    otsReset();tapClose();camTurn(0,0,0);return otsEnd([!d.same.length,d.same.length?d.same.slice(0,8).join(" | "):d.n+" pickable options drawn: each changes the phone",d])}});

AGSCENES.push({id:"ontap_turnsweep",where:"wall",label:"On tap · turning the phone never changes the body: every recipe through yaw -60..60 and pitch -40..40 in 5 deg steps stays the same body, on the screen, its centre moving less than 24 pt a step (or less than that beyond the wall's own motion under it)",
  q:T("nothing: opens the palace with each recipe and turns the phone side to side, then up and down","nada: abre o paço com cada receita e roda o telemóvel de lado a lado, depois para cima e para baixo"),
  expect:T("The panel keeps its body at every angle (no docked card), slides to stay inside the screen and rests on the edge on its marker's side; its line follows.","O painel mantém o corpo em todos os ângulos (nenhum cartão em baixo), desliza para ficar dentro do ecrã e encosta à margem do lado do marcador; a linha acompanha."),
  setup:otsSetup,
  act:function(){var d={rows:[],worst:0},bad=[],bd=worldBand();
    TAP_RECIPES.forEach(function(R){if(R.parts.body==="cardonly"||R.parts.body==="sheet")return;otsReset(R.key);tapClose();camTurn(0,0,0);appTapDemo(0);otsPaint(false);var body=ui.tap.plan.body,prev=null,mx=0;
      var poses=[];for(var y=0;y>=-60;y-=5)poses.push([y,0]);for(y=-55;y<=60;y+=5)poses.push([y,0]);for(y=55;y>=0;y-=5)poses.push([y,0]);for(var t=5;t<=40;t+=5)poses.push([0,t]);for(t=35;t>=-40;t-=5)poses.push([0,t]);
      poses.forEach(function(ps){camTurn(ps[0],ps[1],0);if(!ui.tap)return;otsPaint(false);var f=ph.querySelector(".tapc .tap-float");
        if(!ui.tap.plan||ui.tap.plan.body!==body||ui.tap.docked||!f){bad.push(R.key+" at "+ps+": "+(ui.tap.docked?"docked":"body "+(ui.tap.plan&&ui.tap.plan.body)));return}
        /* its centre, and where the wall under it is seen (a float carried by the wall far from the screen's middle moves with it) */
        var b=otsBox(f),c={x:b.x+b.w/2,y:b.y+b.h/2},sp=ui.tap.spot,wc=sp?camProject(sp.x+sp.w/2,sp.y+sp.h/2,0):c;c.wx=wc.x;c.wy=wc.y;if(b.x<bd.x0-2||b.y<bd.y0-2||b.x+b.w>bd.x1+2||b.y+b.h>bd.y1+2)bad.push(R.key+" at "+ps+": off the screen's band "+JSON.stringify(b));
        if(prev){var mv=Math.hypot(c.x-prev.x,c.y-prev.y),own=Math.hypot(c.x-prev.x-(c.wx-prev.wx),c.y-prev.y-(c.wy-prev.wy));mx=Math.max(mx,Math.min(mv,own));if(mv>=OTS_STEP_PT&&own>=OTS_STEP_PT)bad.push(R.key+" at "+ps+": moved "+mv.toFixed(1)+" pt in one step ("+own.toFixed(1)+" beyond the wall under it)")}prev=c});
      d.rows.push(R.key+" "+mx.toFixed(1)+" pt");d.worst=Math.max(d.worst,mx)});
    camTurn(0,0,0);otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.slice(0,6).join(" | "):"every recipe through yaw -60..60 and pitch -40..40: the same body, on the screen, at most "+d.worst.toFixed(1)+" pt a step",d])}});

// The bunch's string as drawn: the main string's ends, its points, each tie's ends (phone px, from the front)
function otsString(){var f=ph.querySelector(".tapc .tap-float"),core=ph.querySelector(".tapc svg.tcp-line .tcp-line__core"),ties=[].slice.call(ph.querySelectorAll(".tapc .tcp-ties__core")),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;if(!f||!core)return null;
  var scr=function(path,l){var pt=path.getPointAtLength(l),m=path.getScreenCTM(),x=m.a*pt.x+m.c*pt.y+m.e,y=m.b*pt.x+m.d*pt.y+m.f;return{x:(x-pr.left)/q,y:(y-pr.top)/q}},L=core.getTotalLength(),main=[];for(var i=0;i<=200;i++)main.push(scr(core,L*i/200));
  var near=function(pt){return Math.min.apply(null,main.map(function(m){return Math.hypot(m.x-pt.x,m.y-pt.y)}))},tie=ph.querySelector(".tapc .tcp-balloon__tie"),tb=tie?otsBox(tie):null;
  return{end:main[200],start:main[0],tieBox:tb,knot:!!ph.querySelector(".tapc .tcp-knot"),items:ph.querySelectorAll(".tapc .tcp-bunch > .tcp-bunch__item").length,ties:ties.map(function(t){var e=scr(t,t.getTotalLength());return near(e)}),
    balls:[].map.call(ph.querySelectorAll(".tapc .tcp-bunch .tcp-mini__ball"),function(b){return Math.round(b.offsetWidth*10)/10}),hits:[].map.call(ph.querySelectorAll(".tapc .tcp-bunch .tcp-mini"),function(b){var r=otsBox(b);return Math.min(r.w,r.h)})}}
AGSCENES.push({id:"ontap_string",where:"wall",label:"On tap · the bunch: one main string from the marker straight to the balloon's tie, every small balloon tied onto it, no knot in the air; the small balloons of seeded sizes, 44 pt to tap",
  q:T("nothing: opens the palace with the Balloon bunch","nada: abre o paço com os Balões"),
  expect:T("The main string ends at the balloon's tie; each small balloon's string ends on the main string; nothing hangs loose; the small balloons differ a little in size and keep it.","A linha principal acaba no nó do balão; a linha de cada balão pequeno acaba na principal; nada fica solto; os balões pequenos diferem um pouco de tamanho e mantêm-no."),
  setup:otsSetup,
  act:function(){var bad=[];otsReset("balloon");tapClose();appTapDemo(0);otsPaint(false);var a=otsString();otsPaint(false);var b=otsString();
    if(!a)return otsEnd([false,"no main string drawn",{}]);
    var tieC=a.tieBox&&{x:a.tieBox.x+a.tieBox.w/2,y:a.tieBox.y+a.tieBox.h};if(!tieC||Math.hypot(a.end.x-tieC.x,a.end.y-tieC.y)>3)bad.push("the main string ends "+(tieC?Math.hypot(a.end.x-tieC.x,a.end.y-tieC.y).toFixed(1)+" pt":"far")+" from the balloon's tie");
    if(a.knot)bad.push("a knot hangs in the air");if(a.ties.length!==a.items)bad.push(a.ties.length+" ties for "+a.items+" small balloons");
    a.ties.forEach(function(t,i){if(t>OTS_TIE_PT)bad.push("tie "+i+" ends "+t.toFixed(1)+" pt off the main string")});
    var uniq={};a.balls.forEach(function(w){uniq[w]=1});if(Object.keys(uniq).length<Math.min(3,a.balls.length))bad.push("the small balloons all one size "+a.balls.join());
    if(JSON.stringify(a.balls)!==JSON.stringify(b.balls))bad.push("their sizes change on a repaint");if(a.hits.some(function(h){return h<OTS_TOUCH-0.5}))bad.push("a tap target under 44 pt: "+a.hits.join());
    var mini=parseFloat(themeVar("--ts-ontap-mini"))||0;if(a.balls.some(function(w){return w>54}))bad.push("a small balloon as large as before ("+a.balls.join()+")");
    otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.join(" | "):"one main string to the tie, "+a.ties.length+" ties on it (worst "+Math.max.apply(null,a.ties).toFixed(2)+" pt), balloons "+a.balls.join("/")+" px",a])}});

// Each picture's drawn box over its frame: the share of the frame it covers (the frame: its box with overflow hidden)
function otsCover(){var out=[];ph.querySelectorAll(".tapc .tcp-pic__img,.tapc .tap-bleed__pic").forEach(function(el){if(!el.offsetWidth)return;var fr=el.parentElement,cs=getComputedStyle(el),sz=cs.backgroundSize.split(" ").map(parseFloat),ps=cs.backgroundPosition.split(" ").map(parseFloat);
    if(!(sz[0]>0)||!(sz[1]>0)){out.push(0);return}var ex=el.offsetLeft,ey=el.offsetTop,ix0=ex+ps[0],iy0=ey+ps[1],ix1=ix0+sz[0],iy1=iy0+sz[1],fw=fr.clientWidth,fh=fr.clientHeight,
      w=Math.max(0,Math.min(ix1,fw,ex+el.offsetWidth)-Math.max(ix0,0,ex)),h=Math.max(0,Math.min(iy1,fh,ey+el.offsetHeight)-Math.max(iy0,0,ey));out.push(fw*fh?w*h/(fw*fh):0)});return out}
AGSCENES.push({id:"ontap_picture",where:"wall",label:"On tap · the picture covers its frame: every recipe in the 4 looks and every Picture option on every body: its drawn box covers at least 98 % of its frame",
  q:T("nothing: opens the palace with each recipe in each look, then each Picture option on each body","nada: abre o paço com cada receita em cada aspeto, depois cada opção de Imagem em cada corpo"),
  expect:T("Every picture fills its frame (centred on the place), never sitting in a corner.","Cada imagem enche a moldura (centrada no lugar), nunca encostada a um canto."),
  setup:otsSetup,
  act:function(){var d={n:0,worst:1},bad=[],st0=P.profile.theme,md0=P.profile.mode,env;
    [["premium","light"],["premium","dark"],["playful","light"],["playful","dark"]].forEach(function(l){P.profile.theme=l[0];P.profile.mode=l[1];emit("profileChanged","theme");
      TAP_RECIPES.forEach(function(R){if(R.parts.body==="cardonly")return;otsReset(R.key);tapClose();appTapDemo(0);if(!ui.tap||ui.tap.docked)return;otsPaint(false);otsCover().forEach(function(c){d.n++;d.worst=Math.min(d.worst,c);if(c<OTS_COVER)bad.push(l.join(" ")+" "+R.key+": "+(c*100).toFixed(1)+" %")})})});
    P.profile.theme="playful";P.profile.mode="light";emit("profileChanged","theme");env=tapEnv();
    TAP_PARTS.body.opts.forEach(function(B){if(B.key==="cardonly"||B.key==="sheet"||B.key==="none")return;otsReset();otsCell("D.app.onTap.compose.body",B.key);
      TAP_PARTS.picture.opts.forEach(function(o){if(o.key==="none"||tapOptionWhy("picture",o.key,otsPlan().plan,env))return;otsCell("D.app.onTap.compose.picture",o.key);tapClose();appTapDemo(0);otsPaint(false);
        var cv=otsCover();if(!cv.length)bad.push(B.key+" "+o.key+": no picture drawn");cv.forEach(function(c){d.n++;d.worst=Math.min(d.worst,c);if(c<OTS_COVER)bad.push(B.key+" "+o.key+": "+(c*100).toFixed(1)+" %")})});otsCell("D.app.onTap.compose.picture","recipe")});
    P.profile.theme=st0;P.profile.mode=md0;emit("profileChanged","theme");otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.slice(0,6).join(" | "):d.n+" pictures, each covers its frame (worst "+(d.worst*100).toFixed(1)+" %)",d])}});

AGSCENES.push({id:"ontap_lines",where:"wall",label:"On tap · every Line works with every body: each draws its own line from the marker to the panel, or is greyed with its reason; the Route the same",
  q:T("nothing: on each body, draws each Line, then each Route","nada: em cada corpo, desenha cada Linha, depois cada Percurso"),
  expect:T("Each Line draws (its own shape, width and colour) on every body; None draws none; one that cannot go (None with the buttons on strings) is greyed with its reason.","Cada Linha desenha-se (com forma, largura e cor próprias) em cada corpo; Nenhuma não desenha; a que não pode (Nenhuma com botões em fios) fica acinzentada com a razão."),
  setup:otsSetup,
  act:function(){var d={n:0,greyed:0},bad=[],env=tapEnv(),lineSig=function(){var c=ph.querySelector(".tapc svg.tcp-line .tcp-line__core");if(!c)return null;var cs=getComputedStyle(c);return[c.getAttribute("d"),cs.stroke,cs.strokeWidth,cs.strokeDasharray].join("|")};
    TAP_PARTS.body.opts.forEach(function(B){if(!tapUses({body:B.key},"line"))return;otsReset();otsCell("D.app.onTap.compose.body",B.key);var seen={};
      ["line","route"].forEach(function(k){TAP_PARTS[k].opts.forEach(function(o){var why=tapOptionWhy(k,o.key,otsPlan().plan,env);if(why){d.greyed++;return}otsCell("D.app.onTap.compose."+k,o.key);tapClose();appTapDemo(0);otsPaint(false);var sg=lineSig();d.n++;
        if(k==="line"&&o.key==="none"){if(sg)bad.push(B.key+": None draws a line")}else if(!sg)bad.push(B.key+": "+k+" "+o.name+" draws no line");else if(seen[k+sg])bad.push(B.key+": "+k+" "+o.key+" draws as "+seen[k+sg]);else seen[k+sg]=o.key});
        otsCell("D.app.onTap.compose."+k,"recipe")})});
    otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.slice(0,6).join(" | "):d.n+" lines and routes drawn, each its own; "+d.greyed+" greyed with their reason",d])}});

AGSCENES.push({id:"ontap_selected",where:"wall",label:"On tap · selected states: the marker painted while its On tap is open (both styles); Media shows it is open in every Button look while its sub-buttons show",
  q:T("nothing: opens and closes the palace, then opens Media in each Button look","nada: abre e fecha o paço, depois abre Multimédia em cada aspeto de botão"),
  expect:T("The marker is painted and ringed while On tap is open; the Media button turns bolder with a ring while its sub-buttons show.","O marcador fica pintado e com anel com o toque aberto; o botão Multimédia fica mais forte com um anel enquanto mostra os sub-botões."),
  setup:otsSetup,
  act:function(){var d={},bad=[],st0=P.profile.theme,mpx=function(){var wc=document.getElementById("world"),p=placeById("ribeira_palace"),m=worldToScreen(p.pos.x,p.pos.y),k=wc.width/ph.offsetWidth,x=wc.getContext("2d").getImageData(Math.round(m.x*k)-10,Math.round(m.y*k)-10,20,20).data,s=[0,0,0];for(var i=0;i<x.length;i+=4){s[0]+=x[i];s[1]+=x[i+1];s[2]+=x[i+2]}return s.map(function(v){return Math.round(v/(x.length/4))})};
    ["premium","playful"].forEach(function(st){P.profile.theme=st;emit("profileChanged","theme");otsReset();tapClose();worldFrame();var off=mpx();appTapDemo(0);otsPaint(false);WORLD.focusT0=-1e9;worldFrame();var on=mpx(),dl=Math.abs(on[0]-off[0])+Math.abs(on[1]-off[1])+Math.abs(on[2]-off[2]);d[st]={off:off,on:on,delta:dl};if(dl<40)bad.push(st+": the marker looks the same open ("+dl+")")});
    P.profile.theme="playful";emit("profileChanged","theme");otsReset();
    ["pill","roles","chips","minis"].forEach(function(lk){otsCell("D.app.onTap.compose.place",lk==="minis"?"strings":"inbody");otsCell("D.app.onTap.compose.look",lk);otsCell("D.app.onTap.compose.sub","floatup");tapClose();appTapDemo(0);otsPaint(true);
      var m=ph.querySelector('.tapc [data-tapact="media"][aria-expanded="true"]'),lab=m&&(m.querySelector(".ts-ibtn__label,.tcp-mini__word")||m),open=m&&/(ts-ibtn--open|ts-chip--open|ts-btn--open|tcp-mini--open)/.test(m.className),fw=lab?+getComputedStyle(lab).fontWeight:0;
      d[lk]={open:open,weight:fw};if(!open||fw<700)bad.push(lk+": Media open shows no open state ("+JSON.stringify(d[lk])+")")});
    P.profile.theme=st0;emit("profileChanged","theme");otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.join(" | "):"the marker painted when open in both styles; Media open in the 4 Button looks",d])}});

AGSCENES.push({id:"ontap_offwall",where:"wall",label:"On tap · the view past the wall's edge: panned and turned off the picture, nothing breaks, the panel stays on the screen with its body, the pointer shows the place",
  q:T("nothing: opens the palace, then pans past the picture's left edge and turns away","nada: abre o paço, depois arrasta para lá da margem esquerda da imagem e roda"),
  expect:T("The view passes the edge; the panel keeps its body inside the screen, resting on the edge on its marker's side; with the marker off the screen the pointer names the palace.","A vista passa a margem; o painel mantém o corpo dentro do ecrã, encostado do lado do marcador; com o marcador fora do ecrã o ponteiro aponta o paço."),
  setup:otsSetup,
  act:function(){var d={rows:[]},bad=[],bd=worldBand();otsReset();tapClose();ui.camZoom=1.6;appTapDemo(0);otsPaint(false);var body=ui.tap.plan.body;
    [[-0.5,0.5,0,0],[1.5,0.5,0,0],[-0.6,-0.4,30,10],[1.6,1.4,-45,-20]].forEach(function(v){ui.camX=camPanClamp(v[0]);ui.camY=camPanClamp(v[1]);camTurn(v[2],v[3],0);if(!ui.tap){bad.push("On tap closed at "+v);return}otsPaint(false);
      var f=ph.querySelector(".tapc .tap-float"),b=f&&otsBox(f),p=placeById("ribeira_palace"),s=worldToScreen(p.pos.x,p.pos.y),off=s.behind||s.x<0||s.x>ph.offsetWidth||s.y<0||s.y>ph.offsetHeight,tg=firstAnswer("pointers.target");
      d.rows.push(v.join(",")+": camX "+ui.camX.toFixed(2)+(off?" marker off":"")+(b?" float "+Math.round(b.x)+","+Math.round(b.y):" no float"));
      if(ui.camX!==v[0]&&Math.abs(v[0]-0.5)>0.6)bad.push("the pan did not pass the edge ("+ui.camX+")");if(!f||ui.tap.plan.body!==body||ui.tap.docked)bad.push(v+": the body changed or docked");
      else if(b.x<bd.x0-2||b.y<bd.y0-2||b.x+b.w>bd.x1+2||b.y+b.h>bd.y1+2)bad.push(v+": the panel leaves the screen");if(off&&!(tg&&tg.id==="ribeira_palace"))bad.push(v+": the marker is off the screen and the pointer does not name the palace")});
    camTurn(0,0,0);ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camPaint();otsReset();tapClose();return otsEnd([!bad.length,bad.length?bad.slice(0,6).join(" | "):"past the edges: the same body on the screen, the pointer on the palace",d])}});
