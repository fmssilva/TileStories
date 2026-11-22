/* The peek row's place, the next card's peek and the Locate Button at the peek stop. */
/* Peek: the title row (the sheet's head, components/surfaces.js) starts at the sheet's own top */
function peekFix(){var pr=ph.querySelector(".ts-sheet__head--peek");if(pr)pr.style.top=stopTop("peek")+"px"}
/* Next card peek (Detail Card › 4.1, D.card.cardCfg.peekNext): at Peek, a suggestion chip naming the next point in the wall's order
   (core/content.js's poiList); a tap opens that point's card at Half. Unity: a ChipView in the card's peek row, the next marker's card */
function peekNextPoint(){var l=poiList(),i=l.map(function(x){return x.id}).indexOf(ui.m&&ui.m.poi||"painting");return l.length>1?l[(i+1)%l.length]:null}
function peekNext(){var o=ph.querySelector(".ts-peeknext");if(o)o.remove();var nx=ui.view==="main"&&ui.stop==="peek"&&D.card.cardCfg.peekNext&&peekNextPoint();if(!nx)return;
  ph.insertAdjacentHTML("beforeend",'<div class="ts-peeknext" style="bottom:'+(devH()-stopTop("peek"))+'px">'+compHtml("chip",{kind:"suggestion",label:TXT("peek_next_label")+L(nx.name),icon:"up",act:"peeknext"})+'</div>')}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-act="peeknext"]');if(!t||ui.view!=="main")return;e.stopPropagation();var nx=peekNextPoint();if(!nx)return;
  pointOpen(nx.id);feedback("tap");sheetTo("half");renderAll(true)},true);
/* the locate label shows only where the hero's words leave it room (Unity: LabelFits) */
on("renderPhone.after",function(keep){peekFix();peekNext();locFit()});scr.addEventListener("scroll",locFit,{passive:true});
/* the pin shows on the card (Half, Full); never at Peek, and never under a screen drawn over the card's frame (a full-screen medium:
   Compare, the viewer, 3D, 360; a block's page): call 60 b, it came back over them */
on("renderPhone.after",function(keep){var lp=ph.querySelector(".ts-locate");if(lp)lp.style.display=ui.view!=="main"||ui.stop==="peek"?"none":"";setTimeout(locFit,420)});
/* its row's demo: the card at Peek, the chip ringed */
rowDemos({"D.card.cardCfg.peekNext":{stop:"peek",wait:0,ring:".ts-peeknext .ts-chip|.ts-sheet__head--peek"}});
