/* The Locate Button's room and its place at the Mini stop (round V1b: Peek became the Mini, card/mini-player.js; its title row and the next
   card's chip went). */
/* the locate label shows only where the hero's words leave it room (Unity: LabelFits) */
on("renderPhone.after",function(keep){locFit()});scr.addEventListener("scroll",locFit,{passive:true});
/* the pin shows on the card (Half, Full); never at Peek, and never under a screen drawn over the card's frame (a full-screen medium:
   Compare, the viewer, 3D, 360; a block's page): call 60 b, it came back over them */
on("renderPhone.after",function(keep){var lp=ph.querySelector(".ts-locate");if(lp)lp.style.display=ui.view!=="main"||ui.stop==="peek"?"none":"";setTimeout(locFit,420)});

