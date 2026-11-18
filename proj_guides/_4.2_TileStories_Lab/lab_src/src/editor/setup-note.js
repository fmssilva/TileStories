/* The Detail Card tab's note on the order of setting up a card. */
/* ----- the setup flow, where the developer works: at the top of the Detail Card tab ----- */
on("edCard.html",function(h){var i=h.search(/<details\b/);var flow='<div class="note flow"><b>Setting up a card, in order.</b> 4.3 Blocks: elements and their named styles, the block layouts made of them, then each block\'s own options, preview and page. 4.1 Card and 4.2 Sections: how the card opens and looks, and its chapters. 4.4 Motion and card effects and 4.6 Card Controls: movement and the parts around the content. Then Places › 3.3.7 Card: a place\'s blocks and their pages\' content. Opening any part shows it on the phone.</div>';
  return i>=0?h.slice(0,i)+flow+h.slice(i):flow+h});
