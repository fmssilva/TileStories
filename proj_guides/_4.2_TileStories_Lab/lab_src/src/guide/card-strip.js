/* The guide's panel in the card (round L-DC3; WP-123..125, 131): while the guide talks and the card is open on the screen (Half or Full) the
   dock's Mini is this strip at the card's foot: the line said now (one line, the word said underlined), then ↺ 10 s · Azu in the tour's
   progress ring · the voice's bars · ⏸ · ↑. ↑ opens the dock's options (Peek), trimmed: no handle, no "Azu · stop n of m", no Aa, no
   Read all, no Azu drawing; its chevron in the top-right corner. Azu's tap and ⏸ are the same pause (WP-124); the hero's Azu, the floating
   Azu and the ✦ hide while the panel shows (one Azu). Full: the strip stands above the section bar when it shows. The card minimised or on
   the wall is the Mini (card/mini-player.js), not this. Unity: GuideCardStrip (a VisualElement at the PoiCardSheetView's foot, built from
   the dock's parts: IconButtonView, the guide ring, the bars) and the GuideOptionsSheet's trim (Native). */
function gsOn(){return G.on&&dockOn()&&ui.view==="main"&&(ui.stop==="half"||ui.stop==="full")&&!(typeof miniOn==="function"&&miniOn())}
/* not an icon (a progress ring): drawn here, Unity Painter2D */
function gsHtml(){var line=dkWordsOn()?tpHtml(G.tpText||"","mini"):"";
  return(line?'<div class="gs-cap">'+line+'</div>':"")+'<div class="gd-mrow gd-main gs-row">'+dkSkip("back10","gs-b10")+
    '<span class="gd-ring" data-dock="playpause" role="button" tabindex="0" aria-label="'+TXH(G.paused?"gcap_resume":"gcap_pause")+'"><svg viewBox="0 0 52 52"><circle cx="26" cy="26" r="23" class="tr"/><circle cx="26" cy="26" r="23" class="pg"/></svg>'+dkAv()+'</span>'+
    '<span class="gd-line gs-wave" data-dock="playpause">'+dkBars(9)+'</span>'+dkPP("gs-pp")+dkOpenB()+'</div>'}
/* the panel stands at the card's foot, above the section bar while that shows */
function gsPlace(){var d=ph.querySelector(".gdock.gd-strip");if(!d)return;var nb=document.getElementById("navbar"),gap=parseFloat(themeVar("--ts-space-2"))||8;
  d.style.bottom=nb&&getComputedStyle(nb).display!=="none"&&nb.getClientRects().length?Math.round(ph.offsetHeight-phRect(nb).t+gap)+"px":""}
/* the options, trimmed (WP-125): the chevron to the corner, the rest of the head and the handle gone */
function gsTrim(d){d.classList.add("gd-trim");var sm=d.querySelector(".gd-small");if(sm)d.insertBefore(sm,d.firstChild);
  d.querySelectorAll(".gd-handle,.gd-head,.gd-eye,.gd-who,.gd-sp,.gd-aa,.gd-all,.gd-side").forEach(function(e){e.remove()});
  d.querySelectorAll(".gd-wrow .gd-av,.gd-card .gd-av").forEach(function(e){e.remove()})}
on("renderGuide.after",function(){var d=ph.querySelector(".gdock"),card=G.on&&ui.view==="main"&&(ui.stop==="half"||ui.stop==="full");
  ph.classList.toggle("gs-on",!!d&&card);if(!d)return;
  if(d.dataset.h==="mini"&&gsOn())d.classList.add("gd-strip");else if(d.dataset.h!=="mini"&&card)gsTrim(d);gsPlace()});
scr.addEventListener("scroll",function(){if(G.on)gsPlace()},{passive:true});
on("renderPhone.after",function(){if(G.on)setTimeout(gsPlace,0)});
