/* The close and settings buttons pinned to the sheet's top; the demo card's close. */
/* ----- close and settings: pinned to the sheet's top (sticky in the sheet, phone/grabber.css); the top band carries them once it shows ----- */
on("topBand.after",function(){var tb=document.getElementById("topband"),c=scr.querySelector(":scope > .ts-topbar--over-media");if(c)c.style.visibility=tb&&tb.style.display!=="none"?"hidden":""});
/* ----- the demo card closes back to where it was opened from (a card, the wall, Demo Components); its settings open like the card's ----- */
ph.addEventListener("click",function(e){var t=e.target,ch=t.closest('[data-act="cardclose"],[data-act="cardsettings"]');if(!ch)return;var x=ch.dataset.act==="cardclose";
  if(ui.view==="democard"){e.stopPropagation();if(x){var b=ui.beforeDemo||{view:"card",stop:"closed"};goScreen(b.view,{stop:b.stop});setOverlay("settings",false);renderPhone(false)}else{setOverlay("settings",!overlayOn("settings"));renderPhone(true)}return}
  if(ui.view==="card"&&x){e.stopPropagation();sheetTo("closed");renderPhone(false)}},true);
