/* The close and settings buttons pinned to the sheet's top; the demo card's close. */
/* ----- close and settings: pinned to the sheet's top (sticky in the sheet, phone/grabber.css); the top band carries them once it shows ----- */
on("topBand.after",function(){var tb=document.getElementById("topband"),c=scr.querySelector(":scope > .ts-topbar--over-media");if(c)c.style.visibility=tb&&tb.style.display!=="none"?"hidden":""});
/* ----- the demo card closes back to where it was opened from (a card, the wall, Demo Components); its settings open like the card's ----- */
/* round V1b: the card's X closes it and stops the guide (the stop's toast offers Continue: guide/controls.js answers stopTap.answer); ⌄
   minimises it to the Mini (card/mini-player.js); the Screen ‖ Wall toggle: the card on the wall, or a tour moving to the wall */
function cardCloseStop(){if(ui.wt&&ui.wt.where==="card"&&typeof wtEnd==="function")wtEnd();if(G.on&&firstAnswer("stopTap.answer")===undefined)stopTour();feedback("tap");sheetTo("closed");renderPhone(false)}
/* round V1d: a wall tour playing in the card goes back to the wall from any page of the card (a story step's page too) */
/* round L-DC4 (WP-110: Wall = the tablet + the Mini, with the guide too): a tour moves to the wall's balloon only when the card cannot go
   there, or when the tour already plays in the card from the wall (wtInCard) */
function cardWhere(k){feedback("tap");if(k==="wall"){if(G.on&&typeof wtFromCard==="function"&&(wtInCard()||!cwCan())&&wtFromCard())return;if(ui.view!=="main")return;cwShow();return}
  if(cwOn()){var pt=ui.cw.point;cwOff();doAction("card",pt||null,"the card on the wall");sheetTo("half");renderPhone(false);return}if(ui.wt&&ui.wt.where==="wall"&&typeof wtToCard==="function"){wtToCard();return}if(ui.stop==="peek"){sheetTo("half");renderPhone(false);return}if(ui.stop==="half"){sheetTo("full");renderPhone(false)}}
ph.addEventListener("click",function(e){var t=e.target,w=t.closest&&t.closest("[data-cw]");if(w){e.stopPropagation();if(w.getAttribute("aria-pressed")!=="true")cardWhere(w.dataset.cw);return}
  var ch=t.closest('[data-act="cardclose"],[data-act="cardmin"]');if(!ch)return;var x=ch.dataset.act==="cardclose";
  if(ui.view==="democard"){e.stopPropagation();var b=ui.beforeDemo||{view:"main",stop:"closed"};goScreen(b.view,{stop:b.stop});setOverlay("settings",false);renderPhone(false);return}
  if(ui.view!=="main")return;e.stopPropagation();if(x){cardCloseStop();return}feedback("tap");sheetTo(ui.stop==="full"?"half":"peek");renderPhone(false)},true);
