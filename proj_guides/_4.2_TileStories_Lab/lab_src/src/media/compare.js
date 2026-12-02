/* Compare (merge P5.0, call 58 c, MEDIA_MAP §2.3; the merge plan §5 call 14's media line): B's Before / After element and the frozen
   World Lab's Then & now (js/30_tap.js actionView "then_now") as ONE component with two sources, a handle over two aligned pictures:
   - Two pictures (B's): the place's Then picture and its Now picture;
   - The tiles on the wall (W's): the place's own tiles cut from the wall's picture as Then, its Now picture over them.
   Its configuration is the place's Before and After block (Places › 3.3.7, in the block's foldout: its source, its two pictures, their labels); On tap's
   Then & now reads that block by its key (one configuration, MEDIA_MAP decision 2). Its look is the element's named look (Library › 5.2
   › Interactive › Before / After: where the wipe starts, its labels, the full-screen button). Two hosts, the component unchanged:
   - inline: the card's Before and After block and a story row (the Media frame around it);
   - full screen: the screen "compare" (always dark: the viewer's rule), opened by the inline host's ⤢ and by On tap's Then & now.
   The wipe: a real drag anywhere on the picture moves it; compareWipe holds it at 0.02-0.98 (a fixed rule: the handle never leaves the
   frame). Drawn without clip-path: Then sits in a box as wide as the wipe with overflow hidden, its picture the frame's full width
   (Unity's BeforeClip). Unity: BeforeAfterBlockView (inline, its takeover display the full screen), CompareWipeRule PROPOSED in place of
   its Clamp01, the field source PROPOSED. */
var COMPARE_MIN=0.02,COMPARE_MAX=0.98;
/* the wipe's rule (pure): a finger at x across a frame w wide puts the wipe there, held 0.02-0.98 */
function compareWipe(x,w){return Math.max(COMPARE_MIN,Math.min(COMPARE_MAX,w>0?x/w:0.5))}
/* the place a card's point stands on (the wall's places carry the point they open) */
function comparePlace(pointId){return D.wall.pois.filter(function(q){return q.card===pointId})[0]||null}
/* a point's Compare: its card's Before and After block (the open point's is D.poi's), else null */
function compareBlockOf(pointId){var cur=ui.m&&ui.m.poi||"painting",card=pointId&&pointId!==cur&&POINTS[pointId]?POINTS[pointId].card:D.poi.card;
  return(card||[]).filter(function(b){return b.kind==="before_after"})[0]||null}
/* one configuration: the block's content over the element's sample (LAB.demoC, Detail Card's demo content) */
function compareCfg(c,pointId){var dc=LAB.demoC.before_after||{};c=c||{};if(c.source==="stops")return compareStopsCfg(c,pointId);
  return{source:c.source||"pictures",before:c.before||dc.before||"media:paco_before_1755",after:c.after||dc.after||"media:paco_gallery_2",blabel:c.blabel||dc.blabel,alabel:c.alabel||dc.alabel,point:pointId||(ui.m&&ui.m.poi)||"painting"}}
/* round Time 80 % (_4.8 C2): Two stops, the block's sides are stops of the wall's Years axis (Then: As painted by default; Now: Today), their
   pictures and labels from the stops, so a label is always true: a stop's picture is its act's record (the rebuilding's arcades,
   today's river front), the quake's the ruins' engraving, and a stop with no picture of its own is the place's tiles on the wall */
var COMPARE_STOP_PIC={quake:"media:paco_gallery_2"};
function compareStopPic(id){var sc=(D.wall.scenes||[]).filter(function(x){return x.id==="quake1755"})[0],a=sc&&typeof actOf==="function"?actOf(sc,id):null;return a&&a.media?a.media:COMPARE_STOP_PIC[id]||""}
function compareStopWord(id){var s=typeof stopOf==="function"?stopOf("years",id):null;if(!s)return T(id,id);var d=parseDate(s.date);return d&&d.now?s.name:T(s.date+" · "+s.name.en,s.date+" · "+s.name.pt)}
/* (Time, part 2) each side its own stop's picture: Now on a stop with no picture of its own (c. 1500, the 1580s) shows the place's tiles,
   as Then does, never another stop's picture under its label */
function compareStopsCfg(c,pointId){var b=c.bstop||"c1700",a=c.astop||"today",bp=compareStopPic(b),ap=compareStopPic(a);
  return{source:bp?"pictures":"tiles",before:bp,after:ap,nowTiles:!ap,blabel:compareStopWord(b),alabel:compareStopWord(a),point:pointId||(ui.m&&ui.m.poi)||"painting",stops:{b:b,a:a}}}
/* Now: its picture, or the place's tiles (a stop with no picture of its own) */
function compareNow(cfg){var pl=cfg.nowTiles?comparePlace(cfg.point):null;return pl?'<span class="ts-compare__now ts-compare__tiles" style="'+tapPicture(pl,cfg.box)+'"></span>':'<img class="ts-compare__now" alt="" src="'+mediaSrc(cfg.after)+'">'}
/* Then: a picture, or the place's tiles cut from the wall's picture (W's: the place's box and a margin, world/on-tap.js tapPicture) */
function compareThen(cfg){var pl=cfg.source==="tiles"?comparePlace(cfg.point):null;
  return pl?'<span class="ts-compare__tiles" style="'+tapPicture(pl,cfg.box)+'"></span>':'<img alt="" src="'+mediaSrc(cfg.before)+'">'}
/* the component: cfg (compareCfg), o (the look's options: start 25/50/75, labels on/off, full on/off), host "inline" | "full" */
function compareHtml(cfg,o,host){o=o||{};var x=(+o.start||50)/100,full=host==="full",lab=function(w,side){var t=L(w)||TXT(side==="then"?(cfg.source==="tiles"?"compare_tiles":"before_label"):cfg.nowTiles?"compare_tiles":"after_label");
    return'<span class="ts-compare__label ts-compare__label--'+side+'">'+compHtml("badge",{text:t,tag:true})+'</span>'};
  var over='<span class="ts-compare__then" aria-hidden="true"><span class="ts-compare__thenpic">'+compareThen(cfg)+'</span></span>'+
    (o.labels!=="off"?lab(cfg.blabel,"then")+lab(cfg.alabel,"now"):"")+
    '<span class="ts-compare__handle" aria-hidden="true"><span class="ts-compare__knob">'+uiIcon("compare")+'</span></span>';
  var attrs=' data-compare="'+host+'" data-src="'+cfg.source+'" role="slider" tabindex="0" aria-label="'+TXH("compare_name")+'" aria-valuemin="2" aria-valuemax="98" aria-valuenow="'+Math.round(x*100)+'"';
  return compHtml("media",{cls:"ts-compare ts-compare--"+host+" ts-compare--"+cfg.source,attrs:attrs,style:"--x:"+(x*100)+"%",pic:compareNow(cfg),over:over,fill:full,wide:!full,
    control:!full&&o.full!=="off"?"expand":"",ctl:{aria:TXT("compare_full"),attrs:' data-cmpfull="1"'},rec:!full&&cfg.source!=="tiles"?cfg.before:""})}
/* the element kind before_after draws the component (its look the element's style, its content the row's or the block's) */
on("renderEl.answer",function(a){if(a.kind!=="before_after")return;var c=a.c&&Object.keys(a.c).length?a.c:null,h=compareHtml(compareCfg(c,a.c&&a.c.point),a.style&&a.style.o,"inline");
  return a.still?h:wrapMv(h,entranceOf(a.style||{}),a.i)});
/* the wipe set at f (0-1, held by the rule) */
function compareSet(el,f){f=Math.max(COMPARE_MIN,Math.min(COMPARE_MAX,f));el.style.setProperty("--x",(f*100).toFixed(1)+"%");el.setAttribute("aria-valuenow",Math.round(f*100));el.dataset.pos=f.toFixed(3);return f}
/* a real drag: pointer down anywhere on the picture, the wipe follows the finger (the full-screen button is a button, not the picture) */
ph.addEventListener("pointerdown",function(e){var el=e.target.closest&&e.target.closest("[data-compare]");if(!el||e.target.closest("[data-cmpfull],[data-howknow]"))return;
  try{el.setPointerCapture(e.pointerId)}catch(x){}
  var mv=function(ev){var b=el.getBoundingClientRect();compareSet(el,compareWipe(ev.clientX-b.left,b.width))},up=function(){el.removeEventListener("pointermove",mv);el.removeEventListener("pointerup",up);el.removeEventListener("pointercancel",up);feedback("slide")};
  mv(e);el.addEventListener("pointermove",mv);el.addEventListener("pointerup",up);el.addEventListener("pointercancel",up)},true);
/* the keyboard: the arrows move it by a tenth */
ph.addEventListener("keydown",function(e){var el=e.target.closest&&e.target.closest("[data-compare]");if(!el||(e.key!=="ArrowLeft"&&e.key!=="ArrowRight"))return;e.preventDefault();compareSet(el,(+el.dataset.pos||0.5)+(e.key==="ArrowLeft"?-0.1:0.1))});
/* ----- the full-screen host ----- */
ui.compare=null;   // {point, from: "card" | "tap", place: the wall's place tapped}: the Compare open full screen
function compareOpen(pointId,from,place){ui.compare={point:pointId||(ui.m&&ui.m.poi)||"painting",from:from||"card",place:place||null};goScreen("compare");renderPhone(false);emit("compare.opened",ui.compare)}
function compareScreen(){var pt=ui.compare&&ui.compare.point||(ui.m&&ui.m.poi)||"painting",b=compareBlockOf(pt),cfg=compareCfg(b&&b.c,pt),st=kstyle("before_after","before_after");
  return mediaViewHtml(TXT("compare_title"),mediaViewName(ui.compare,pt),compareHtml(cfg,st&&st.o,"full"))}
screenDef("compare",{name:"Compare, full screen",draw:compareScreen,over:"main"});
/* On tap's Then & now (the router's action view, W's key): the place's Compare full screen, over the wall */
actionDef("then_now",{name:"Then & now",icon:"compare",word:"tap_then_now",scopes:["place"],offers:function(p){return!!compareBlockOf(p.card)},run:function(id,why,place){compareOpen(id,"tap",place);return true}});
/* ----- the Editor: the place's Compare, in its block's foldout on Places › 3.3.7 (its one configuration; the card's block and On tap read it) ----- */
COMP["pl:media"]=["Places","Media"];
blockMediaDef("before_after","pl:media",function(b0,i0){var i=b0&&b0.kind==="before_after"?i0:-1;if(i<0)D.poi.card.forEach(function(b,j){if(i<0&&b.kind==="before_after")i=j});   /* drawn in its block's foldout (3.3.7, P6.5): that block */
  return fo("pl:media",'Media <span class="sub">· this place\'s components: its Then &amp; now</span>',null,function(){
    if(i<0)return note("This place's card has no Before and After block: add one in 3.3.7 Card to give it a Then & now.");
    var b=D.poi.card[i],P="D.poi.card."+i+".c.",opts=mediaOpts(["picture"]);b.c=b.c||{};
    return fo("pl:cmp",'Then &amp; now <span class="sub">· Compare: one wipe, two sources; the card\'s Before and After block and On tap\'s Then &amp; now</span>',null,function(){
      var stops=b.c.source==="stops",yo=(axisOf("years")||{stops:[]}).stops.map(function(s){return[s.id,(s.date?s.date+" · ":"")+L(s.name)]});
      return row("Source",pseg(P+"source",["stops","pictures","tiles"],["Two stops","Two pictures","The tiles on the wall"]),"Two stops: Then and Now are stops of the wall's time (Places › The wall › Time), their pictures and labels from the stops, so a label is always true. Two pictures: Then and Now. The tiles on the wall: this place's own tiles, cut from the wall's picture, as Then, with the Now picture over them.")+
        (stops?row("Then stop",psel(P+"bstop",yo),"The stop under the wipe's left side (empty: As painted, the place's tiles).",true)+row("Now stop",psel(P+"astop",yo),"The stop the wipe uncovers (empty: Today, today's picture).",true):"")+
        (b.c.source==="tiles"||stops?"":row("Then picture",psel(P+"before",opts),"The picture under the wipe's left side.",true))+
        (stops?"":row("Now picture",psel(P+"after",opts),"The picture the wipe uncovers at the right.",true))+
        (stops?"":row("Then label",kWords(b.c.blabel,function(){return'data-cmpw="blabel"'}),"Its name on the picture (Labels Shown, the element's look). Empty: “Before”, or “The tiles”.")+
        row("Now label",kWords(b.c.alabel,function(){return'data-cmpw="alabel"'}),"Empty: “After”."))},3)},2)});
/* each row's demo: the card at Full, its Before and After block (by its key, the block at that place in the card) in view and ringed */
rowDemos(function(key){var b=/^D\.poi\.card\.\d+\.c\.(source|before|after|bstop|astop)$/.test(key)&&D.poi.card[+key.split(".")[3]];if(!b||b.kind!=="before_after")return;var r='[data-ref="b:'+b.id+'"]';
  return{wait:0,act:function(){goScreen("main",{stop:"full"});renderPhone(false);var e=scr.querySelector(r);if(e)e.scrollIntoView({block:"center"})},ring:r+' [data-compare]|'+r}});
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest("[data-cmpfull]")){e.stopPropagation();e.preventDefault();var it=t.closest("[data-ref]"),pt=ui.m&&ui.m.poi||"painting";compareOpen(pt,"card")}},true);
/* the self-test's signature: a Compare whose block names no labels (the fallback words before_label, after_label, compare_tiles), with
   both sources, and the full-screen host (compare_title) */
on("modelSig.before",function(cx){if(!sigWant(/before_label|after_label|compare_|before_after/))return;var un=viewAs("compare");
  try{cx.cmp=compareHtml({source:"pictures",before:"media:paco_before_1755",after:"media:paco_gallery_2",point:"painting"},{},"inline")+compareHtml({source:"tiles",before:"media:paco_before_1755",after:"media:paco_gallery_2",point:"painting"},{},"inline")+compareScreen()}finally{un()}});
on("modelSig.sig",function(s,cx){return s+(cx.cmp||"")});
