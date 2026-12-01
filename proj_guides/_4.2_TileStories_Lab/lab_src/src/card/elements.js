/* The elements: renderEl, their options merged with Unity's, the steps list (the carousel is media/gallery.js's, Compare media/compare.js's). */
function colourVar(c){return c==="accent"?"var(--ts-accent)":c==="neutral"?"var(--ts-ink-2)":"var(--fam)"}
/* ---------- render one element ---------- */
function C(c,k,f){return L(c&&c[k],f)}
/* an element: an own answer, or the plain one (its content first) through renderEl.html; every result through renderEl.final */
function renderEl(kind,style,c,i,still){var a={kind:kind,style:style,c:c,i:i,still:still},ans=firstAnswer("renderEl.answer",a);if(ans!==undefined)return pipe("renderEl.final",ans,a);
  c=pipe("renderEl.content",c,kind);c=c||{};var o=style.o||{},h="";
  var tone=o.tone?" t-"+o.tone:"",size=o.size&&o.size!=="m"?" s-"+o.size:"",al=o.align==="centre"?" a-centre":"";
  var scroll=!still&&style.scroll&&style.scroll!=="none"?' data-scroll="'+style.scroll+'"':"";
  switch(kind){
   case"title":h='<h3 class="el-title'+tone+size+al+'">'+esc(C(c,"text",DEMO.title))+'</h3>';break;
   case"eyebrow":h='<div class="el-eyebrow'+tone+al+'">'+esc(C(c,"text",DEMO.eyebrow))+'</div>';break;
   case"heading":h='<h4 class="el-heading'+tone+size+(o.rule==="on"?" rule":"")+'">'+esc(C(c,"text",DEMO.heading))+'</h4>';break;
   case"lede":h='<p class="el-lede'+size+al+'">'+esc(C(c,"text",DEMO.lede))+'</p>';break;
   case"paragraph":h='<p class="el-par'+(o.dropcap==="on"?" dropcap":"")+'">'+gloss(C(c,"text",DEMO.paragraph))+'</p>';break;
   case"callout":var ti=C(c,"title",DEMO.ctitle),tx=C(c,"text",DEMO.ctext);
     /* the Fun Fact (P6.2): its cue on the front (the turn icon and the hint), the back on its own plate; Turn: over (scale X) or a cross-fade */
     if(o.calltap==="flip"&&!still)h='<div class="flip flip--'+(o.turn||"scale")+'" data-flip role="button" tabindex="0" aria-pressed="false"><div class="in2"><div class="fc"><b>'+esc(TXT("fun_fact_label"))+'</b><p>'+esc(tx)+'</p><span class="flip__cue">'+uiIcon("turn")+'<span>'+esc(TXT("fun_fact_hint"))+'</span></span></div><div class="bc"><b>'+esc(ti)+'</b><p>'+esc(C(c,"back",DEMO.back))+'</p><span class="flip__cue">'+uiIcon("turn")+'</span></div></div></div>';
     else h='<div class="el-callout '+(o.tone||"neutral")+size+'"><b class="'+tone+'">'+esc(ti)+'</b><p>'+esc(tx)+'</p></div>';break;
   case"pull_quote":h='<blockquote class="el-quote '+(o.variant||"serif")+'"><q>'+esc(C(c,"text",DEMO.quote))+'</q><cite>'+esc(c.cite||DEMO.cite)+'</cite></blockquote>';break;
   case"list":var tag=o.marker==="numbers"?"ol":"ul",items=(c.items&&wordFor(c.items))||wordFor(DEMO.list);h='<'+tag+' class="el-list">'+items.map(function(x){return"<li>"+esc(x)+"</li>"}).join("")+'</'+tag+'>';break;
   case"picture":var im=c.img||"media:paco_gallery_3",cap=C(c,"cap",DEMO.piccap);
     if(o.pictap==="hold"&&!still)h=compHtml("media",{cls:"hold cover",attrs:" data-hold",pic:'<img alt="" src="'+mediaSrc(im)+'">',over:'<div class="ring"></div>'});
     else if(o.pictap==="tilt"&&!still)h=compHtml("media",{cls:"tilt",attrs:" data-tilt",pic:'<img alt="" src="'+mediaSrc(im)+'">'});
     else h='<figure class="el-pic'+(o.width==="bleed"?" bleed":"")+(o.frame==="arch"?" arch":"")+'">'+compHtml("media",{cls:"fr",pic:'<img alt="" src="'+mediaSrc(im)+'"'+scroll+'>',shape:elShape(o),bleed:elBleed(o),wide:true})+'<figcaption>'+esc(cap)+(c.credit?' · '+esc(c.credit):'')+'</figcaption></figure>';break;
   case"picture_pair":var pi=c.imgs||["media:paco_before_1755","media:paco_gallery_2"];h='<figure class="el-pair'+(o.width==="bleed"?" bleed":"")+'">'+pi.slice(0,2).map(function(x){return compHtml("media",{cls:"fr",pic:'<img alt="" src="'+mediaSrc(x)+'">',shape:elShape(o)})}).join("")+'</figure><div class="el-pic el-pic--cap"><figcaption>'+esc(C(c,"cap",DEMO.paircap))+'</figcaption></div>';break;
   case"video":var vcap=C(c,"cap",DEMO.vidcap),vm=/\s*·\s*(\d+:\d+)\s*$/.exec(vcap);
     h=compHtml("media",{cls:"el-vid",pic:'<img alt="" src="'+mediaSrc(c.img||"media:paco_hero")+'"'+scroll+'>',shape:elShape(o),bleed:elBleed(o),wide:true,
       tag:kindName("video")+(vm?" · "+vm[1]:""),control:"play",ctl:{aria:TXT("audio_play"),attrs:' data-vplay="1"'},drift:c.rest!=="still",caption:vm?vcap.slice(0,vm.index):vcap});break;
   case"audio":h=audioPlayerHtml(c,o);break;
   case"animation":h='<div class="anim'+(o.trigger==="loop"&&!still?" loop":"")+(still?" play":"")+'" data-anim="'+(o.trigger||"enter")+'">'+ANIMSVG+'<small>'+(c.file?esc(c.file)+' · ':'')+esc(({lottie:"Lottie",rive:"Rive",video:"Video + alpha",unity:"Unity Animation"})[o.source||"lottie"])+' · '+esc(({enter:"plays on view",loop:"loops",tap:"tap to play",scrub:"scrubs with the scroll"})[o.trigger||"enter"])+'</small></div>';break;
   case"hotspot":h=hotspotHtml(c,o);break;
   case"scrolly":h=still?'<figure class="el-pic">'+compHtml("media",{cls:"fr",pic:'<img alt="" src="'+mediaSrc("media:paco_gallery_3")+'">',wide:true})+'</figure>':'<div class="scrub" data-scrub>'+compHtml("media",{cls:"stick",fill:true,pic:'<img alt="" src="'+mediaSrc("media:paco_gallery_3")+'"><img alt="" src="'+mediaSrc("media:paco_before_1755")+'" style="opacity:0"><img alt="" src="'+mediaSrc("media:paco_gallery_2")+'" style="opacity:0">'})+
     [T("1662: the palace along the river.","1662: o palácio ao longo do rio."),T("Before 1755: the Torreão and the opera.","Antes de 1755: o Torreão e a ópera."),T("Today: the square that took its place.","Hoje: a praça que ficou no seu lugar.")].map(function(s,j){var it=c.items&&wordFor(c.items);return'<div class="step">'+esc(it&&it[j]!=null?it[j]:L(s))+'</div>'}).join("")+'<div class="scrub-end"></div></div>';break;
   /* DATA { the Today Map's drawn water: authored art (its colours stay in both modes), not styling: the theme's ratchet skips it */
   /* not an icon (a map picture): drawn here, Unity a sprite */
   case"map":h='<div class="map"><svg viewBox="0 0 320 200"><path d="M0 150C60 130 120 165 180 150S290 120 320 135V200H0Z" fill="#9FC1D6" opacity=".7"/><text x="222" y="186" font-size="13" fill="#2E5870" font-family="sans-serif">Tagus</text><rect x="120" y="92" width="70" height="42" fill="none" stroke="var(--fam)" stroke-width="2"/><path d="M60 40L120 92M190 92L260 50M155 92V20" stroke="var(--ts-ink-2)" stroke-width="1.5" opacity=".5"/><g transform="translate(145 70)">'+PIN.replace("<svg",'<svg width="22" height="30"')+'</g></svg></div>';break;
   /* } DATA */
   case"timeline":var ev=[["c. 1500",T("The court moves to the river","A corte muda-se para o rio")],["1580s",T("The Torreão rises","Ergue-se o Torreão")],["1755",T("Earthquake, fire and tsunami","Terramoto, incêndio e maremoto")]];if(c.items&&wordFor(c.items))ev=wordFor(c.items).map(function(s){var p=s.split(" · ");return[p[0],p.slice(1).join(" · ")]});
     h='<div class="tl">'+ev.map(function(e){return'<div><b>'+e[0]+'</b><span>'+esc(L(e[1]))+'</span></div>'}).join("")+'</div>';break;
   /* DATA { the swatches' five sample colours: content (a wall's visitor-facing colour list), not styling: the theme's ratchet skips this region */
    case"swatches":h='<div class="sw">'+[["#1F4E9C","Cobalt"],["#C99A3B","Ochre"],["#B4572E","Terracotta"],["#EFE9DC","Lime white"],["#4E7A6B","River green"]].map(function(s){return'<div><i class="'+(o.swsize==="s"?"sw-s":"")+'" style="background:'+s[0]+'"></i><small>'+s[1]+'</small></div>'}).join("")+'</div>';break;
    /* } DATA */
   case"divider":var f=effectResolve({look:o.uses||"l_hair"});h=f?(f.grp==="edge"?'<div class="el-edge">'+edgeSvg(f)+'</div>':lineSvg(f)):'<div class="el-div missing"></div>';break;
   case"spacer":h='<div class="el-sp el-sp--'+(o.space||"m")+'"></div>';break;}
  return pipe("renderEl.final",pipe("renderEl.html",still?h:wrapMv(h,entranceOf(style),i),a),a);}
/* ----- element options: the merged lists ----- */
Object.assign(OPTDEF.tone,{v:["neutral","family","accent","inverse"],vl:["Neutral","Section colour","Accent","Inverse"],h:"Section colour = the colour of the section the block sits in. Inverse: light words on a dark plate. Every tone keeps 7:1 (a fixed rule)."});
Object.assign(OPTDEF.marker,{v:["bullets","numbers","steps"],vl:["Bullets","Numbers","Steps"],h:"Numbers when the order is information. Steps: circles joined by a line, each item a title and an optional text (from Process Steps)."});
Object.assign(OPTDEF.pictap,{v:["viewer","none","hold","tilt"],vl:["Open the viewer","None","Hold to Reveal","Tilt to Look"],h:"Open the viewer: a tap opens the picture full screen (Card Controls › Picture viewer). Hold to Reveal hides it until a press; Tilt to Look moves it with the phone."});
Object.assign(OPTDEF.layout,{v:["peek","one","grid","film","stack"],vl:["Peek strip","One at a time","Grid","Filmstrip","Stack"],h:"Peek strip: a swipe strip (Card › Look › Swipe strips sets the edge). One at a time: a full frame that turns with the Transition. Grid: 2 x 2 and \"+N\". Filmstrip: one large picture over a row of thumbnails. Stack: pictures one under another, the count below."});
Object.assign(OPTDEF.gyro,{l:"Look around by",v:["off","on"],vl:["Dragging","Turning the phone"],h:"Turning the phone falls back to dragging when the phone has no gyroscope. In a preview, only a horizontal drag pans."});
Object.assign(OPTDEF.space,{h:"16 / 32 / 48 pt, steps of the theme's spacing scale."});
Object.assign(OPTDEF,{
 pinlook:{l:"Pin look",v:["plate","section"],vl:["Plate","Section colour"],h:"Plate: each pin on the action button's ground, its number in the ink (both modes). Section colour: the section's colour, its number in the ink on it. A chosen pin (its note open) wears the accent's ring.",p:1},
 cshape:{l:"Shape",v:["box","postcard"],vl:["Box","Postcard"],h:"Postcard: a slightly tilted card with a white border (from Fun Fact's Postcard look); a named asymmetry (D7)."},
 noimg:{l:"With no picture",v:["hide","initial"],vl:["Hide","Show the next heading's initial"],h:"When a row has no picture yet: leave it out, or show the next heading's first letter in an arch (from Person)."},
 ratio:{l:"Proportion",v:["auto","3:2","4:3","1:1"],vl:["As the picture","3:2","4:3","1:1"],h:"As the picture: the frame takes the picture's own proportion, from 4:5 to 2:1.",p:1},
 pptap:{l:"Interaction",v:["viewer","none"],vl:["Open the viewer","None"],h:"A tap opens the viewer at the picture tapped."},
 marks:{l:"Position marks",v:["dots","count","none"],vl:["Dots","Counter","None"],h:"Under the strip or frame: dots, \"2 of 4\", or nothing."},
 vtap:{l:"On tap",v:["here","player"],vl:["Play here","Open the player"],h:"Play here: it plays in place, with a full-screen button on the same playback. Open the player: the Video player page."},
 speed:{l:"Speed button",v:["narration","wide","off"],vl:["Narration","Wide","Off"],h:"The speeds the visitor's button steps through: Narration 0.75-1.5x, Wide 0.5-2x. Off hides it."},
 acap:{l:"Captions",v:["on","off"],vl:["On at start","Off at start"],h:"The captions line under the player; the visitor can switch it."},
 fit:{l:"Fit",v:["yaw","sphere","rest","visible"],vl:["Yaw safe","Sphere","At rest","Visible"],h:"How large the model is drawn. Yaw safe: it stays whole as it turns. Visible: a scan is sized to what is seen."},
 rotate:{l:"Visitor may turn it",v:["on","off"],vl:["On","Off"],h:"On: a drag turns the model (across in the card, both ways full screen). Off: it stands as set (its start yaw), and the hint says so."},
 zoom:{l:"Visitor may zoom",v:["on","off"],vl:["On","Off"],h:"On: the wheel or a pinch brings it closer (1x to 3x). On the wall it never zooms: the visitor walks closer (its wall look)."},
 code:{l:"Show colour code",v:["off","on"],vl:["Off","On"],h:"The #RRGGBB under each name. A swatch's colour is content, so it is not bound by the no-free-colour rule; its words keep 7:1."},
 swlayout:{l:"Layout",v:["row","grid"],vl:["Row","Grid"],h:"Grid: two columns, with each swatch's note."},
 gorder:{l:"Order",v:["author","date"],vl:["As listed","By date"],h:"By date: the pictures in the order of what they depict (Library › 5.1 › Depicts; a picture with no year after the dated ones), with a band of their years under them (1662 · 1687 · 1755). The viewer turns in the same order."},
 turn:{l:"Turn",v:["scale","fade"],vl:["Turn over","Cross-fade"],h:"Tap to Flip only: how the card shows its other side. Turn over: it narrows to nothing and opens on the back (Unity: a scale X tween). Cross-fade: the back fades in over the front. Under Reduce Motion it always fades.",p:1}});
OPTS.heading=["tone","size","align","rule"];OPTS.pull_quote=["variant","tone"];OPTS.callout=["tone","size","cshape","calltap","turn"];OPTS.picture=["width","frame","ratio","pictap","noimg"];
OPTS.picture_pair=["width","frame","pptap"];OPTS.carousel=["layout","marks","width","frame","gorder"];OPTS.video=["width","frame","vtap"];OPTS.audio=["alook","speed","acap"];
OPTS.model_3d=["fit","spin","rotate","zoom"];OPTS.hotspot=["pulse","pinlook"];OPTS.map=[];OPTS.swatches=["swsize","swlayout","code"];
var ODEF={gorder:"author",pinlook:"plate",turn:"scale",tone:"neutral",align:"start",cshape:"box",ratio:"auto",pictap:"viewer",noimg:"hide",frame:"rect",pptap:"viewer",marks:"dots",width:"inset",vtap:"here",speed:"narration",acap:"on",fit:"yaw",rotate:"on",zoom:"on",code:"off",swlayout:"row"};
Object.keys(D.blocks.styles).forEach(function(k){(D.blocks.styles[k]||[]).forEach(function(st){(OPTS[k]||[]).forEach(function(o){if(st.o[o]==null)st.o[o]=ODEF[o]!=null?ODEF[o]:OPTDEF[o].v[0]});if(st.o.pictap==="none"&&k==="picture"&&st.id==="st16")st.o.pictap="viewer"})});
(D.blocks.styles.carousel||[]).forEach(function(st){st.o.width="bleed"});(D.blocks.styles.pull_quote||[]).forEach(function(st){st.o.tone="family"});
D.blocks.styles.title[0].o.size="l";D.blocks.styles.lede[0].o.size="l";
D.blocks.styles.callout.push({id:"st46",name:"Postcard",o:{tone:"family",size:"m",cshape:"postcard",calltap:"none"},enter:"tilt",proposed:1});
D.blocks.styles.list.push({id:"st47",name:"Steps",o:{marker:"steps"},enter:"family"});
D.blocks.styles.carousel.push({id:"st48",name:"Grid",o:{layout:"grid",marks:"none",width:"inset",frame:"rect"},enter:"fade"},{id:"st49",name:"Filmstrip",o:{layout:"film",marks:"count",width:"inset",frame:"rect"},enter:"fade"});
var ptSteps=patternById("pt5");if(ptSteps)ptSteps.rows[1].style="st47";
D.blocks.patterns.push({id:"pt11",name:"Text",cat:"Text",rows:[{kind:"paragraph",style:"st8"}]},{id:"pt10",name:"Text with headings",cat:"Text",rows:[{kind:"heading",style:"st5"},{kind:"paragraph",style:"st8"}]});
/* ----- drawing the new options ----- */
/* a picture element's own shape and bleed for its Media frame (components/media.js): its Frame and its Width; a style that has none takes
   the app's (Design system › Media frame) */
function elShape(o){return o.frame==="arch"?"arch":o.frame?"rounded":""}
function elBleed(o){return o.width==="bleed"?"bleed":o.width?"inset":""}
/* the audio player (merge P6.0, H3; BLOCKS_MAP: two rows): Play (the icon button, main: the one Play in view), the title and its time, the
   speed as a chip with its value (the speeds: Unity's AudioSpeedRule presets, services/voice.js; Off hides it); then the progress bar across
   the whole width (the Progress component, named the seek bar); the captions under it. Unity: AudioPlayerView in two rows */
function audioPlayBtn(playing,onPanel){return mediaPlayButton(playing," data-aplay",null,onPanel)}
/* the audio's cover (merge P6.5, the one media frame): the place's picture with the one Play over it (Cover: The place's picture, the
   default; None: the Play on the player's panel) */
function audioCoverHtml(c,playing){return compHtml("media",{cls:"audio__cover",pic:'<img alt="" src="'+mediaSrc(c.cover||D.poi.hero.pic||"media:paco_hero")+'">',control:"play",ctl:{playing:playing,attrs:" data-aplay"}})}
function audioPlayerHtml(c,o){var cap=C(c,"cap",T("Guided tour · 3:11","Visita guiada · 3:11")),m=/\s*·\s*(\d+:\d+)\s*$/.exec(cap),title=m?cap.slice(0,m.index):cap;
  var cover=c.coverOn!=="none";
  return'<div class="audio'+(cover?" audio--cover":"")+'" data-audio data-speeds="'+esc(o.speed||"narration")+'"><div class="audio__top">'+(cover?audioCoverHtml(c,false):audioPlayBtn(false,true))+'<div class="audio__meta"><b class="audio__title">'+esc(title)+'</b><small class="audio__time">0:00'+(m?" / "+esc(m[1]):"")+'</small></div>'+
    (o.speed!=="off"?compHtml("chip",{kind:"suggestion",value:fmtNum(1)+"×",attrs:' data-aspeed aria-label="'+TXH("audio_speed")+'"'}):"")+'</div>'+
    '<div class="audio__seek" aria-label="'+TXH("audio_seek")+'">'+compHtml("progress",{form:"bar",v:0})+'</div>'+
    (o.acap==="on"?'<p class="audio__cap">'+esc(L(T("For about 250 years the kings lived by the river…","Durante cerca de 250 anos os reis viveram junto ao rio…")))+'</p>':"")+'</div>'}
/* a tap on the player: Play / Pause (the progress runs while it plays); the speed chip steps through its speeds; a chapter starts it */
function audioTap(t){var a=t.closest("[data-audio]")||(t.closest("[data-achap]")&&t.closest(".item,.blk")||document).querySelector("[data-audio]");if(!a)return false;
  if(t.closest("[data-aspeed]")){var ch=t.closest("[data-aspeed]"),sp=AUDIO_SPEEDS[a.dataset.speeds]||AUDIO_SPEEDS.narration,v=parseFloat((ch.querySelector(".ts-chip__value")||{}).textContent)||1,nx=sp[(sp.indexOf(v)+1)%sp.length];
    ch.outerHTML=compHtml("chip",{kind:"suggestion",value:fmtNum(nx)+"×",attrs:' data-aspeed aria-label="'+TXH("audio_speed")+'"'});return true}
  var on=t.closest("[data-achap]")?true:!a.classList.contains("playing"),b=a.querySelector("[data-aplay]");a.classList.toggle("playing",on);if(b)b.outerHTML=audioPlayBtn(on,!a.classList.contains("audio--cover"));return true}
/* the hotspot picture (merge P6.0, H2): numbered pins on the picture, each a button in the 48 pt target, its disc the Pin look (Plate: the
   action button's ground and the ink; Section colour: the section's colour and the ink on it); a tap on a pin shows its note in the panel at
   the picture's foot and marks the pin chosen (the accent's ring, aria-pressed); a second tap closes it. Its spots: the content's
   [x %, y %, words]. Unity: HotspotImageBlockView, pins as Buttons, HotspotNote */
function hotspotHtml(c,o){var sp=c.spots||KWORDS["hotspot_image"].spots;
  return compHtml("media",{cls:"hs hs--"+(o.pinlook||"plate"),pic:'<img alt="" src="'+mediaSrc(c.img||"media:paco_gallery_3")+'">',over:sp.map(function(p,i){return'<button class="pin'+(o.pulse==="still"?" still":"")+'" type="button" data-hspot="'+i+'" aria-pressed="false" data-note="'+esc(L(p[2]))+'" style="left:'+p[0]+'%;top:'+p[1]+'%"><span>'+(i+1)+'</span></button>'}).join("")+'<div class="pop" role="status"></div>'})}
function hotspotTap(pin){var hs=pin.closest(".hs"),pop=hs.querySelector(".pop"),on=pin.getAttribute("aria-pressed")!=="true";
  hs.querySelectorAll("[data-hspot]").forEach(function(p){p.setAttribute("aria-pressed","false");p.classList.remove("pin--on")});
  if(on){pin.setAttribute("aria-pressed","true");pin.classList.add("pin--on");pop.innerHTML='<b>'+esc(pin.textContent)+'</b>'+esc(pin.dataset.note)}pop.classList.toggle("on",on)}
/* "opens the viewer" on a picture: a tag (the badge component), top right */
function viewerTag(){return'<span class="vbadge" aria-hidden="true">'+compHtml("badge",{text:"⤢",tag:true})+'</span>'}
function stepsList(items){return '<ol class="el-steps">'+items.map(function(x,i){var p=String(x).split(": ");return'<li><i>'+(i+1)+'</i><div><b>'+esc(p[0])+'</b>'+(p[1]?'<span>'+esc(p[1])+'</span>':"")+'</div></li>'}).join("")+'</ol>'}
on("renderEl.answer",function(a){var kind=a.kind,style=a.style,c=a.c,i=a.i,still=a.still,o=(style&&style.o)||{};c=c||{};
  if(kind==="list"&&o.marker==="steps"){if(!Object.keys(c).length)c=LAB.demoC.list||{};var it=(c.items&&wordFor(c.items))||wordFor(DEMO.list);var hl=stepsList(it);return still?hl:wrapMv(hl,entranceOf(style),i)}
  if(kind==="picture"&&c.img==="__none"){var hn=o.noimg==="initial"?'<figure class="el-pic arch noimg">'+compHtml("media",{cls:"fr",shape:"arch",pic:'<span>'+esc(L(DEMO.heading).charAt(0))+'</span>'})+'</figure>':"";return hn}});
on("renderEl.html",function(h,a){var kind=a.kind,o=(a.style&&a.style.o)||{};
  if(kind==="heading"&&o.align==="centre")h=h.replace('class="el-heading','class="el-heading a-centre');
  if(kind==="pull_quote")h=h.replace('class="el-quote ','class="el-quote tq-'+(o.tone||"family")+' ');
  if(kind==="callout"&&o.cshape==="postcard")h=h.replace(/class="(el-callout|flip)/,'class="$1 postcard');
  if(kind==="callout"&&o.tone==="inverse")h=h.replace('class="el-callout inverse','class="el-callout inverse');
  if(kind==="picture"){if(o.ratio&&o.ratio!=="auto")h=h.replace(' fr"',' fr" style="aspect-ratio:'+o.ratio.replace(":","/")+'"');if(o.pictap==="viewer")h=h.replace(/( fr"[^>]*>)/,'$1'+viewerTag())}
  if(kind==="picture_pair"){if(o.frame==="arch")h=h.replace('class="el-pair','class="el-pair arch');if(o.pptap==="viewer")h=h.replace(/( fr"[^>]*>)/,'$1'+viewerTag())}
  if(kind==="swatches"){if(o.swlayout==="grid")h=h.replace('class="sw"','class="sw grid"');if(o.code==="on")h=h.replace(/<i class="([^"]*)" style="background:(#[0-9A-Fa-f]{6})"><\/i><small>([^<]*)<\/small>/g,'<i class="$1" style="background:$2"></i><small>$3<code>$2</code></small>')}
  return h});
/* the Lab's map look leaves: the map is an authored picture */
(D.blocks.styles.map||[]).forEach(function(st){delete st.o.mlook});
ed.addEventListener("change",function(e){var t=e.target;if(t.dataset.sel!=="style.self")return;e.stopImmediatePropagation();var st=styleById(ui.sel.style);if(!st)return;st.self=t.value;renderAll(true);show("demo","s:"+st.id)},true);
/* ----- the Editor: notes and rows ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var en=innerOf(d,"s3e");if(en)en.insertAdjacentHTML("afterbegin",'<div class="note">An app may register its own element kinds; they appear here with their styles.</div>');
  d.querySelectorAll('[data-fo^="el:"] .inner').forEach(function(f){f.querySelectorAll(":scope > .row").forEach(function(r){var lb=r.querySelector("label");if(lb&&lb.textContent==="Proportion")lb.insertAdjacentHTML("beforeend",' '+propTag())})});
  var st=styleById(ui.sel.style);if(st&&(kindOfStyle(st.id)==="picture"||kindOfStyle(st.id)==="video")){var f=innerOf(d,"el:"+kindOfStyle(st.id)),ws=f&&Array.prototype.filter.call(f.querySelectorAll(":scope > .row"),function(r){var l=r.querySelector("label");return l&&l.textContent==="With the scroll"})[0];
    if(ws)ws.insertAdjacentHTML("afterend",row("By itself",sel("style.self",[["none","None"]].concat(effectLooks("self").map(function(m){return[m.id,m.name]})),st.self||"none"),"A slow move with no scroll (Unity's Slow Zoom and Pan). Only the picture nearest the middle moves by itself.",true))}
  addRows(d,"s4m",'<div class="note fixed">Fixed rules: the stagger stops growing after 5 rows; only the picture nearest the middle moves by itself; Reduce Motion makes every part whole and still.</div>');
  var bt=d.querySelector('button[disabled][title^="Lab: an SVG"]');if(bt)bt.textContent="+ Import an edge (SVG or a tileable PNG strip)";
  if(D.card.ctl.openrow==="shine"&&D.card.secCfg.look==="cards"&&D.card.secCfg.rim)addRows(d,"s5openrow",'<div class="note warn">Rim light is on (Sections › All sections): the card already has its one glow (D5). Shine adds a second.</div>');
  return d.innerHTML});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(o\\.speed|o\\.pptap|"));
on("modelSig.before",function(cx){var x="";if(sigWant(/^o\.noimg/))(D.blocks.styles.picture||[]).forEach(function(st){x+=renderEl("picture",st,{img:"__none"},0,true)});cx.noimg=x});on("modelSig.sig",function(s,cx){return s+cx.noimg});
