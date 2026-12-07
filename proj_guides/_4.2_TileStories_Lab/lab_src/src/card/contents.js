/* The Contents sheet and each block's reading time (contentsSheet, minsOf). */
setOverlay("contents",false);
/* a tap on the bar: the merged jump rule, and More (registered on the document so it runs before the older handlers) */
document.addEventListener("click",function(e){var t=e.target;if(!ph.contains(t)||ui.view!=="main")return;
  if(t.closest("#navbar [data-navmore]")){e.stopPropagation();setOverlay("contents",true);renderPhone(true);return}
  var it=t.closest("#navbar [data-navsec]");if(!it)return;e.stopPropagation();cardJumpTo(it.dataset.navsec)},true);
/* a jump to a section (the bar's item, a Contents block's row): the merged jump rule, Card Controls › Jumps (its motion, the stop it opens to) */
function cardJumpTo(id){feedback("jump");ui.activeSec=ui.navChosen=id;ui.openSecs[id]=true;
  if(D.card.ctl.jump.opens==="full")sheetTo("full");renderPhone(true);
  var el=scr.querySelector('[data-ref="sec:'+id+'"]');if(el)scr.scrollTo({top:el.offsetTop-60,behavior:D.card.ctl.jump.motion==="smooth"?scrollBehavior():"auto"})}
/* the Contents sheet: the sheet component at Full (its head with a close button), the filter chips' row, the list of sections and blocks
   (their reading time, the read ticks at the row's start, F11); Detail Card › 4.6 › Contents sheet (D.card.ctl.contents) */
function contentsSheet(){var c=D.card.ctl.contents,runs=cardRuns();if(!c.on)return "";
  var chips=c.chips?compHtml("chipRow",{layout:"scroll",chips:[fmt(TXT("nav_facet_up_to"),2),fmt(TXT("nav_facet_up_to"),5),TXT("nav_facet_no_headphones"),TXT("nav_facet_no_camera"),TXT("nav_facet_no_network"),TXT("nav_facet_clear")].map(function(w){return compHtml("chip",{label:w})})}):"";
  var mins=function(b){return fmt(TXT("nav_contents_minutes"),minsOf(b))},tick=c.ticks?"start":"";
  var rows=c.rows==="sections"?[].concat.apply([],runs.map(function(r,k){return[{lead:{dot:1},title:L(r.sec.name),trail:{meta:String(r.blocks.length)},tick:tick,read:k===0,attrs:' data-csec="'+r.sec.id+'"'}].concat(r.blocks.map(function(b,j){return{title:kindName(b.kind),indent:true,trail:{meta:mins(b)},tick:tick,read:k===0&&j===0}}))})):
    D.poi.card.map(function(b,j){return{lead:{dot:1},title:kindName(b.kind),trail:{meta:mins(b)},tick:tick,read:j<2}});
  return pipe("contentsSheet.html",'<div class="'+compCls("sheet",["sized","full"])+' card-contents" role="dialog" aria-label="'+esc(TXT("nav_menu"))+'">'+
    compHtml("sheet",{part:"head",title:TXT("nav_menu"),trail:compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-csheet-close="1"'})})+'<div class="ts-sheet__body">'+chips+compHtml("list",{rows:rows})+'</div></div>')}
var KMIN={"story":4,"gallery":2,"video":1,"audio_guide":3,"timeline":2,"dialogue":2,"knowledge_check":2};function minsOf(b){return b.minsMode==="hand"?b.mins:(KMIN[b.kind]||1)}
