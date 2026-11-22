/* Each block's full page (kpage); the picture viewer is media/gallery.js's. */
/* ----- pages: every kind with a page; page chips; the video player ----- */
ui.pageKind="Timeline";
function pageChips(kind){if(!D.card.ctl.pageChips)return "";var sid=secOfKind(kind),sib=D.poi.card.concat(LAB.demoCard).filter(function(b,i,a){return secOfKind(b.kind)===sid&&a.findIndex(function(x){return x.kind===b.kind})===i});
  /* the chip row (components/chips.js): one filter chip per block of the page's section, the page's own selected; a chip reaches the 48 pt target */
  return '<div class="card-pagechips">'+compHtml("chipRow",{layout:"scroll",chips:sib.map(function(b){return compHtml("chip",{label:kindName(b.kind),on:b.kind===kind,dot:D.card.ctl.pageChipDot==="show"?"--ts-"+SEC_TOKEN_OF(secById(sid).colour):"",
    attrs:' data-go="'+(b.kind==="Story"?"story":b.kind==="Gallery"?"gallery":"kpage")+'" data-kind="'+esc(b.kind)+'"'})})})+'</div>'}
function kpageBody(k){var o=function(key){return kopt(k,key)};
  if(k==="Timeline")return '<div class="tl">'+[["c. 1500","The court moves to the river"],["1580s","The Torreão rises"],["1755","Earthquake, fire and tsunami"],["1758","The Pombaline plan"]].map(function(e){return'<div><b>'+e[0]+'</b><span>'+e[1]+'</span></div>'}).join("")+(o("now")==="true"?'<div><b>'+TXH("timeline_now")+'</b><span>The Praça do Comércio</span></div>':"")+'</div>';
  if(k==="Dialogue")return KPREV.Dialogue(D.poi.card.filter(function(b){return b.kind==="Dialogue"})[0]||{kind:"Dialogue"})+'<div class="dlg"><p class="them">'+esc(L(T("It rises at the corner, over the water.","Ergue-se no canto, sobre a água.")))+'</p></div><div class="dopts"><button type="button">'+TXH("dialogue_again")+'</button></div>';
  if(k==="Video"){var cap=o("captions")==="inherit"?D.card.ctl.player.captions:o("captions")==="true";return '<div class="vplayer">'+compHtml("media",{pic:'<img alt="" src="'+mediaSrc("media:paco_hero")+'">',fill:true,over:'<i class="vplay">&#9654;</i>'+(cap?'<span class="vcap">'+esc(L(T("From the square, the road climbs to the castle.","Da praça, a rua sobe até ao castelo.")))+'</span>':"")})+'<div class="vbar"><span>0:12 / 0:55</span><button type="button" aria-pressed="'+cap+'">'+TXH("player_captions")+'</button><button type="button">'+TXH("video_full_screen")+'</button></div></div><div class="achap"><small>'+TXH("video_chapters")+'</small><button type="button">0:00 The square</button><button type="button">0:30 The castle</button></div><button type="button" class="ubtn2">'+TXH("transcript")+'</button>'}
  if(k==="3D Model")return renderEl("model_3d",kstyle(k,"model_3d"),{},0,false)+(o("room")==="true"?'<button type="button" class="arfocal">'+TXH("model_in_room")+'</button>':"");
  if(k==="360 Panorama")return renderEl("panorama",kstyle(k,"panorama"),{},0,false);
  if(k==="Knowledge Check")return KPREV["Knowledge Check"](D.poi.card.filter(function(b){return b.kind==="Knowledge Check"})[0]||{kind:"Knowledge Check"})+'<div class="kq"><b>'+esc(L(T("When did the opera house open?","Quando abriu a ópera?")))+'</b><button type="button" data-ok="1">1755</button><button type="button">1700</button></div>'+(o("score")==="end"?'<div class="kscore">'+esc(fmt(TXT("quiz_score"),2,3))+'</div>':"")+(o("retry")==="true"?'<button type="button" class="ubtn2">'+TXH("quiz_retry")+'</button>':"");
  if(k==="Hotspot Image")return renderEl("hotspot",kstyle(k,"hotspot"),{},0,false)+'<ol class="hslist"><li>'+esc(L(T("The Torreão, the corner tower of the 1580s.","O Torreão, a torre de canto dos anos 1580.")))+'</li><li>'+esc(L(T("The royal chapel.","A capela real.")))+'</li></ol>';
  if(k==="Today Map")return KPREV["Today Map"]()+'<button type="button" class="arfocal">'+TXH("today_map_directions")+'</button>';
  return ""}
function kpageScreen(){var k=ui.pageKind;ui._pk=k;var h=topbar(esc(L(secById(secOfKind(k)).name))+" &#8250; <b>"+esc(k)+"</b>")+pageChips(k)+'<div class="pg"><div class="blk">'+kpageBody(k)+'</div></div>'+pageFoot(["main",L(secById(secOfKind(k)).name)],["main",L(UI.visit)]);ui._pk=null;return h}
on("storyScreen.html",function(h){var ch=kopt("Story","layout")==="chapters";
  h=h.replace('<div class="pg">',pageChips("Story")+(ch?'<div class="chapbar"><span class="on"></span><span></span><span></span><small>'+esc(fmt(TXT("story_chapter_of"),1,3))+'</small></div>':"")+'<div class="pg">');return h});
on("galleryScreen.html",function(h){return h.replace('<div class="pg">',pageChips("Gallery")+'<div class="pg">')});
screenDef("kpage",{name:"A block's page",draw:kpageScreen,over:"main"});
/* a page is drawn in the card screen's frame: the card's layers as for the card, then the page in the sheet and the card's own layers hidden */
on("renderPhone.before",function(keep,cx){var s=SCREEN[ui.view];if(s&&s.over){cx.page=ui.view;cx.unview=viewAs(s.over)}});
on("renderPhone.after",function(keep,cx){ph.classList.toggle("on-page",!!cx.page);if(cx.page){cx.unview();scr.innerHTML=screenHtml();scr.style.top="0px";
    var nb=document.getElementById("navbar");if(nb)nb.style.display="none";[".ts-locate",".card-sticky",".vset",".card-contents",".ts-sheet__head--peek","#topband"].forEach(function(k){[].forEach.call(ph.querySelectorAll(k),function(o){o.style.display="none"})});
    var w=document.getElementById("wall");if(w)w.style.display="none";var gb=document.getElementById("grab");if(gb)gb.style.display="none"}});
document.addEventListener("click",function(e){var t=e.target;if(!ph.contains(t))return;var g=t.closest('[data-go="kpage"]');if(g&&!t.closest(".kq button,[data-m3d],[data-pano]")){e.stopPropagation();ui.pageKind=g.dataset.kind;goScreen("kpage");renderPhone(false);return}
  var gp=t.closest('[data-go="story"][data-kind],[data-go="gallery"][data-kind]');if(gp&&ui.view!=="main"){e.stopPropagation();goScreen(gp.dataset.go);renderPhone(false);return}
  },true);
/* a block kind's full page on the phone (a row's demo, the spec's page): the story, the gallery, or its own page */
function pageOpen(kind){if(kind==="Story")goScreen("story");else if(kind==="Gallery")goScreen("gallery");else{ui.pageKind=kind;goScreen("kpage")}}
