/* The gallery (merge P5.0, call 58 c, MEDIA_MAP §2.4): B's carousel element, its Gallery page and its picture viewer as ONE component,
   its pictures one list (galleryPics: the open point's D.poi.galleryImgs, records by media:<id>, Places › 3.3.7, in the Gallery block's foldout, each with its
   focus point, the record's, kept in view by every crop; another point's Gallery block). Its look is the carousel element's named look (Library › 5.2 › Media › Carousel: Peek strip, the default, One at a time, Grid,
   Filmstrip, Stack; the marks), its viewer's options are Picture viewer's (Library › 5.2). Hosts, the component unchanged:
   - inline: the card's Gallery block and a story row. Peek strip opens it: a swipe strip, the next picture peeking at the edge (a native
     scroll with snap). One at a time: one frame that pages by a real swipe (or ‹ ›), its turn the look's Transition, played by
     card/motion.js's turn() through effectResolve (Reduce Motion: its fade or cut);
   - the Gallery page (the block's page: every picture, a tap opens the viewer there);
   - full screen: the viewer (screen "viewer", always dark: a fixed rule): a swipe or a chip turns it, a tap zooms 2x; opened by a tap
     on a picture inline or on the page, and by On tap's Gallery (world/on-tap.js).
   Merge P6.5 (the one media frame): each frame of the Peek strip and of One at a time carries the shared Full screen control at its
   corner (the same as Before and After's, 3D's and 360's: a tap on it, or on the picture, opens the viewer there); under the strip, the
   picture in view's own caption and credit (its record's, Library › 5.1), following the strip's scroll as its dots do; the viewer reads
   the same caption and credit.
   Unity: GalleryBlockView (CarouselElement; its variant one PROPOSED), PictureViewer, ZoomPanSurface. */
/* the open point's pictures (Places › 3.3.7, the Gallery block's foldout) */
D.poi.galleryImgs=["media:paco_gallery_1","media:paco_gallery_2","media:paco_gallery_3","media:paco_before_1755"];
ui.viewerAt=0;ui.gallery=null;   // the viewer's picture, and {point, from: "card" | "tap"} while it is open
var GALLERY_SWIPE=40;   // px: a swipe is a horizontal move this long, more across than down (a tap is under 10 px: BLOCKS_MAP's rule)
/* a point's pictures: the open point's own list, another point's Gallery block */
function galleryPics(pointId){var cur=ui.m&&ui.m.poi||"painting";if(!pointId||pointId===cur)return pipe("gallery.items",D.poi.galleryImgs);
  var b=((POINTS[pointId]||{}).card||[]).filter(function(x){return x.kind==="gallery"})[0];return pipe("gallery.items",b&&b.c&&b.c.imgs||[])}
/* the still look of each layout: Peek strip, Grid, Filmstrip, Stack, One at a time (its first frame) */
function carouselStill(st,c){var o=st.o,ci=c.imgs||D.poi.galleryImgs,arch=o.frame==="arch"?" arch":"",h;
  var marks=o.marks==="dots"?'<div class="cmarks">'+ci.map(function(x,i){return'<i class="'+(i===0?"on":"")+'"></i>'}).join("")+'</div>':o.marks==="count"?'<div class="cmarks n">'+esc(fmt(TXT("viewer_position"),1,ci.length))+'</div>':"";
  var big=!o.layout||o.layout==="peek"||o.layout==="one",M=function(x,more,j){return compHtml("media",{cls:"fr"+(more&&more.cls?" "+more.cls:""),attrs:' data-gpic="'+j+'" data-mref="'+esc(x)+'"',pic:'<img alt="" src="'+mediaSrc(x)+'" style="object-position:'+mediaFocus(x)+'">',shape:elShape(o),over:more&&more.over,
    control:big?"expand":"",ctl:{aria:fmt(TXT("viewer_position"),j+1,ci.length)}})};
  if(o.layout==="grid")h='<div class="cgrid'+arch+'">'+ci.slice(0,4).map(function(x,i){return M(x,{over:i===3&&ci.length>4?'<em class="cmore">+'+(ci.length-3)+'</em>':""},i)}).join("")+'</div>';
  else if(o.layout==="film")h='<div class="cfilm'+arch+'">'+M(ci[0],{cls:"big"},0)+'<div class="thumbsrow">'+ci.map(function(x,i){return compHtml("media",{cls:i===0?"on":"",bg:mediaSrc(x),fill:true})}).join("")+'</div></div>';
  else if(o.layout==="stack")h='<div class="cstack'+arch+'">'+ci.slice(0,2).map(function(x,i){return M(x,null,i)}).join("")+'<div class="fmt">'+esc(fmt(TXT("gallery_count"),ci.length))+'</div></div>';
  else if(o.layout==="one")h='<div class="cone'+arch+'">'+M(ci[0],null,0)+'<span class="carr l">&#8249;</span><span class="carr r">&#8250;</span></div>';
  else h='<div class="el-car'+(o.width==="inset"?" inset":"")+'">'+ci.map(function(x,i){return M(x,null,i)}).join("")+'</div>';
  return h+marks+(big?galleryCapHtml(ci[0]):"")}
/* the picture in view's own words and credit (its record's), under the strip: the Media frame's caption part */
function galleryCapHtml(ref){var r=mediaRec(ref),cap=r&&r.caption?L(r.caption):"";return'<p class="ts-media__caption ts-gallery__cap" data-gcap="'+esc(ref||"")+'">'+(cap?esc(cap)+(mediaCredit(r)?' <small>'+esc(mediaCredit(r))+'</small>':""):"")+'</p>'}
/* One at a time, live: the frame the turn plays in (card/motion.js initTransitions fills it), the counter on each frame, and Previous / Next,
   the shared Icon button (outline, on the card's panel: no button of the block's own, P6.6), under it (phone/shell.js turns on data-turn) */
function galleryOne(st,ci){var tm=effectResolve({look:st.turn||"t_slide"});   /* the deck's stacked cards are the look's layout, not a played value */
  return'<div class="trv'+(tm&&tm.style==="deck"?" deck":"")+'" data-trv="'+(tm?tm.id:"t_slide")+'" data-imgs="'+ci.join(",")+'" data-swipe="1"></div><div class="ts-gallery__turn">'+compHtml("iconButton",{icon:"back",kind:"outline",aria:TXT("carousel_prev"),attrs:' data-turn="-1"'})+compHtml("iconButton",{icon:"chev",kind:"outline",aria:TXT("carousel_next"),attrs:' data-turn="1"'})+'</div>'}
/* the Peek strip's dots follow its scroll (M1): the lit dot is the frame nearest the strip's inset (its scroll padding) */
function galleryDotsFollow(c){if(!c.classList||!c.classList.contains("el-car"))return;var m=c.parentNode&&c.parentNode.querySelector(":scope > .cmarks:not(.n)")||{querySelectorAll:function(){return[]}};
  var x0=c.getBoundingClientRect().left+(parseFloat(getComputedStyle(c).scrollPaddingInlineStart)||0),best=0,bd=Infinity;[].forEach.call(c.children,function(f,i){var d=Math.abs(f.getBoundingClientRect().left-x0);if(d<bd){bd=d;best=i}});
  m.querySelectorAll("i").forEach(function(d,i){d.classList.toggle("on",i===best)});
  var cp=c.parentNode.querySelector(":scope > [data-gcap]"),fr=c.children[best];if(cp&&fr&&fr.dataset.mref&&cp.dataset.gcap!==fr.dataset.mref)cp.outerHTML=galleryCapHtml(fr.dataset.mref)}
document.addEventListener("scroll",function(e){galleryDotsFollow(e.target)},true);
/* (80 → 100 % · The map) the look's Order (Library › 5.2 › Carousel › Order): As listed, or By date (the pictures in the order of what
   they depict, Library › 5.1 › Depicts, the undated last: world/time-play-plan.js galleryByDate) */
function galleryOrder(ci,order){return order==="date"&&typeof galleryByDate==="function"?galleryByDate(ci):ci}
/* By date's year band under the pictures: each dated picture's year, once ("1662 · 1687 · 1755 · 1757"), today's as the word */
function galleryYearsHtml(ci){var y=typeof galleryYears==="function"?galleryYears(ci):[];return y.length?'<p class="ts-gallery__years">'+y.map(function(v){return esc(v==="today"?TXT("gallery_years_today"):v)}).join(" · ")+'</p>':""}
/* the component inline: live (One at a time pages; the others are their still look, the strip scrolling), its caption under it */
function galleryHtml(st,c,live){var o=st.o||{},ci=galleryOrder(c.imgs||D.poi.galleryImgs.slice(0,3),o.gorder),c2=Object.assign({},c,{imgs:ci});
  var h='<div class="ts-gallery ts-gallery--'+(o.layout||"peek")+'" data-gallery="'+(c.point||"")+'"'+(o.gorder==="date"?' data-gorder="date"':"")+'>'+(live&&o.layout==="one"?galleryOne(st,ci):carouselStill(st,c2))+(o.gorder==="date"?galleryYearsHtml(ci):"")+'</div>';
  return h+(c.cap?'<div class="el-pic el-pic--cap"><figcaption>'+esc(L(c.cap))+'</figcaption></div>':"")}
on("renderEl.answer",function(a){if(a.kind!=="carousel")return;var c=a.c||{},st=a.style||{o:{}};if(!Object.keys(c).length)c=LAB.demoC.carousel||{};
  var h=galleryHtml(st,c,!a.still);return a.still?h:wrapMv(h,entranceOf(st),a.i)});
/* a swipe on One at a time turns it (the frame's own pointer events; a vertical move scrolls the card) */
ph.addEventListener("pointerdown",function(e){var t=e.target.closest&&e.target.closest(".trv[data-swipe]");if(!t)return;var x0=e.clientX,y0=e.clientY;
  var up=function(ev){document.removeEventListener("pointerup",up,true);var dx=ev.clientX-x0,dy=ev.clientY-y0;if(Math.abs(dx)>=GALLERY_SWIPE&&Math.abs(dx)>Math.abs(dy)){turn(t,dx<0?1:-1);feedback("slide");t.dataset.swiped="1"}};
  document.addEventListener("pointerup",up,true)},true);
/* ----- the full-screen host: the viewer ----- */
/* the place's pictures in the viewer as an action (the one registry: On tap's media) */
actionDef("gallery",{name:"Gallery",icon:"gallery",word:"tap_gallery",scopes:["place"],offers:function(p){return galleryPics(p.card).length>0},run:function(id,why){galleryOpen(id,0,why||"tap");return true}});
function galleryOpen(pointId,at,from,order){ui.gallery={point:pointId||(ui.m&&ui.m.poi)||"painting",from:from||"card",order:order||""};ui.viewerAt=at||0;goScreen("viewer");renderPhone(false);emit("gallery.opened",ui.gallery)}
/* the viewer's pictures: the point's, in the order of the gallery it was opened from (the Gallery page: the card's Gallery block's look) */
function galleryViewerPics(){return galleryOrder(galleryPics(ui.gallery&&ui.gallery.point),ui.gallery&&ui.gallery.order)}
function galleryPageOrder(){return typeof kstyle==="function"?(kstyle("gallery","carousel").o||{}).gorder||"":""}
function viewerScreen(){var imgs=galleryViewerPics(),i=ui.viewerAt%Math.max(1,imgs.length),c=D.card.ctl.viewer.counter;
  return '<div class="viewer" data-viewer="'+(ui.gallery&&ui.gallery.from||"page")+'"><div class="vtop"><button type="button" data-vback="1" aria-label="'+TXH("page_back")+'">&#8249;</button>'+(c==="chips"?'<div class="vchips">'+imgs.map(function(x,j){return'<button type="button" data-vat="'+j+'" aria-pressed="'+(j===i)+'" aria-label="'+esc(fmt(TXT("viewer_position"),j+1,imgs.length))+'"><i></i></button>'}).join("")+'</div><span class="vcount">'+esc(fmt(TXT("viewer_position"),i+1,imgs.length))+'</span>':c==="count"?'<span class="vcount">'+esc(fmt(TXT("viewer_position"),i+1,imgs.length))+'</span>':"<span></span>")+'</div>'+
   compHtml("media",{cls:"vpic",pic:'<img alt="" src="'+mediaSrc(imgs[i])+'">',fill:true})+'<div class="vcapt">'+galleryViewerWords(imgs[i])+'<em>'+TXH("zoom_hint")+'</em></div></div>'}
/* the viewer's words: the picture's own caption and credit (its record's) */
function galleryViewerWords(ref){var r=mediaRec(ref);return r?esc(r.caption?L(r.caption):r.name)+(mediaCredit(r)?' <small>'+esc(mediaCredit(r))+'</small>':""):""}
screenDef("viewer",{name:"The picture viewer",draw:viewerScreen,over:"main"});
/* a tap on a picture (inline or on the page) opens the viewer there; a chip, a swipe or the arrows turn it; a tap on the picture zooms */
document.addEventListener("click",function(e){var t=e.target;if(!ph.contains(t))return;
  /* One at a time: a swipe's own click is swallowed (it turned the frame); a tap opens the viewer at the picture in the frame */
  var tv=t.closest(".ts-gallery .trv");if(tv){e.stopPropagation();e.preventDefault();if(tv.dataset.swiped){delete tv.dataset.swiped;return}galleryOpen(tv.closest("[data-gallery]").dataset.gallery||null,+tv.dataset.i||0,"card");return}
  var gp=t.closest(".ts-gallery [data-gpic]");if(gp){e.stopPropagation();e.preventDefault();var gh=t.closest("[data-gallery]"),go=gh.dataset.gorder||"";
    if(go){galleryOpen(gh.dataset.gallery||null,0,"card",go);ui.viewerAt=Math.max(0,galleryViewerPics().indexOf(gp.dataset.mref));renderPhone(false);return}galleryOpen(gh.dataset.gallery||null,+gp.dataset.gpic,"card");return}
  var vi=t.closest(".blk .el-pic img, .blk .fr img");if(vi&&ui.view==="gallery"){e.stopPropagation();var all=Array.prototype.slice.call(scr.querySelectorAll(".blk img"));galleryOpen(null,Math.max(0,all.indexOf(vi)),"page",galleryPageOrder());return}
  var va=t.closest("[data-vat]");if(va){e.stopPropagation();ui.viewerAt=+va.dataset.vat;renderPhone(false);return}
  if(t.closest("[data-vback]")&&ui.view==="viewer"){e.stopPropagation();var from=ui.gallery&&ui.gallery.from;ui.gallery=null;if(from==="page"){goScreen("gallery");renderPhone(false)}else back();return}
  var vp=t.closest(".viewer img");if(vp&&!ui.viewerSwiped){e.stopPropagation();vp.classList.toggle("z2");return}},true);
ph.addEventListener("pointerdown",function(e){var v=e.target.closest&&e.target.closest(".viewer .vpic");if(!v)return;var x0=e.clientX,y0=e.clientY;ui.viewerSwiped=false;
  var up=function(ev){document.removeEventListener("pointerup",up,true);var dx=ev.clientX-x0,dy=ev.clientY-y0,n=galleryViewerPics().length;
    if(n&&Math.abs(dx)>=GALLERY_SWIPE&&Math.abs(dx)>Math.abs(dy)){ui.viewerSwiped=true;ui.viewerAt=(ui.viewerAt+(dx<0?1:-1)+n)%n;feedback("slide");renderPhone(false);setTimeout(function(){ui.viewerSwiped=false},0)}};
  document.addEventListener("pointerup",up,true)},true);
/* ----- the Gallery page and its pictures in the Editor ----- */
function galleryScreen(){emitLatestFirst("galleryScreen.before");return pipe("galleryScreen.html",topbar(esc(L(secById("media").name))+" &#8250; <b>"+TXH("gallery_name")+"</b>")+'<div class="pg"><div class="blk">'+galleryOrder(D.poi.galleryImgs,galleryPageOrder()).map(function(g,i){return renderEl("picture",defStyle("picture"),{img:g,cap:T("Picture "+(i+1),"Imagem "+(i+1))},i)}).join("")+'</div></div>')}
ed.addEventListener("click",function(e){var g=e.target.closest("[data-gal]");if(!g)return;e.stopPropagation();var a=D.poi.galleryImgs,i=a.indexOf(g.dataset.gal);if(i>=0)a.splice(i,1);else a.push(g.dataset.gal);D.poi.galleryImgs=a;renderEditor();goScreen("gallery");renderPhone(false)},true);

screenDef("gallery",{name:"The gallery page",draw:galleryScreen});
/* ----- the Editor: the place's gallery, in the Gallery block's foldout (Places › 3.3.7): its pictures (records, by media:<id>) and each picture's focus
   point, set on the picture (a click where its subject is; the centre by default). The focus point is the picture's own (its record's
   focus, Library › 5.1 shows it): One at a time and every cover crop keep it in view ----- */
COMP["pl:gal"]=["Places","Media"];
blockMediaDef("gallery","pl:gal",function(){var a=D.poi.galleryImgs;
  return fo("pl:gal",'Gallery <span class="sub">· this place\'s pictures, each with its focus point: the Gallery block, its page and On tap\'s Gallery</span>',null,function(){
    return row("Pictures",'<div class="assets">'+mediaPicRefs().map(function(r){var m=mediaRec(r);return'<button type="button" data-gal="'+esc(r)+'" aria-pressed="'+(a.indexOf(r)>=0)+'" style="background-image:url('+mediaSrc(r)+')" aria-label="'+esc(m.name)+'"></button>'}).join("")+'</div>',"Tap to add or remove; the order is the tap order. Each is a record of Library › 5.1.")+
      a.map(function(r,j){var m=mediaRec(r);if(!m)return"";return row("Focus · "+(j+1),'<span class="ml-focus" data-mlfocus="'+esc(r)+'" role="img" aria-label="'+esc(m.name)+'" style="background-image:url('+mediaSrc(r)+')"><i class="ml-focus__dot" style="left:'+m.focus[0]+'%;top:'+m.focus[1]+'%"></i></span> <span class="ro">'+m.focus[0]+' % · '+m.focus[1]+' %</span>',
        "Click the picture where its subject is: a crop keeps that point in view (One at a time). The centre by default.")}).join("")},2)});
/* a click on the picture sets its focus point (one Undo step: the Editor's click) */
ed.addEventListener("click",function(e){var f=e.target.closest&&e.target.closest("[data-mlfocus]");if(!f)return;e.stopPropagation();var r=mediaRec(f.dataset.mlfocus),b=f.getBoundingClientRect();if(!r||!b.width)return;
  r.focus=[Math.round(Math.max(0,Math.min(100,(e.clientX-b.left)/b.width*100))),Math.round(Math.max(0,Math.min(100,(e.clientY-b.top)/b.height*100)))];renderEditor();renderPhone(true)},true);
rowDemos({"pl:gal":{wait:0,act:function(){goScreen("main",{stop:"full"});renderPhone(false);var e=scr.querySelector('[data-ref="b:b_gal"]');if(e)e.scrollIntoView({block:"center"})},ring:'[data-ref="b:b_gal"] .ts-gallery'}});
