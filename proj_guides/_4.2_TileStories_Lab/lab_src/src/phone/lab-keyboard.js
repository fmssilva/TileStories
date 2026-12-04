/* The keyboard's stand-in (call 153 a; Lab only, never in the app, no Unity part: the phone's own keyboard comes up there). While Main
   AR's search field has the focus (world/find.js: the phone's ph--finding), a plain block sits where a phone's keyboard would, at the
   phone's foot and as tall as the study's keyboard with its predictive bar (world/loupe-plan.js SEARCH_LAYOUT.kb), so the search map
   (the strip and its loupe) sits where it would on a phone: just above it. Three letter keys type into the field; a press keeps the
   field's focus (as a real keyboard's would). Nothing here tries to look like a real keyboard. */
var LAB_KB_KEYS=["c","a","s"];
/* the block's markup: its keys and a caption naming it a stand-in */
function labKbHtml(){return'<div class="lab-kb" aria-hidden="true" data-labkb="1"><span class="lab-kb__cap">'+TXH("lab_kb")+'</span><div class="lab-kb__keys">'+
  LAB_KB_KEYS.map(function(k){return'<button type="button" tabindex="-1" class="lab-kb__key" data-labkey="'+k+'">'+k+'</button>'}).join("")+'</div></div>'}
/* the block shown while the field is focused (and gone with it); the search map moved down to sit just above it */
function labKbPaint(){var on=ph.classList.contains("ph--finding"),kb=ph.querySelector(".lab-kb");
  if(!on){if(kb)kb.remove();return}
  if(!kb){ph.insertAdjacentHTML("beforeend",labKbHtml());kb=ph.querySelector(".lab-kb")}
  kb.style.height=labKbH()+"px";labKbMapPlace(kb)}
/* its height: the study's keyboard, at most half the screen (a landscape phone's keyboard is about half its height) */
function labKbH(){return Math.min(SEARCH_LAYOUT.kb,Math.round(devH()*.5))}
/* the map's foot at the keyboard's top less the panel's gap (the layout of world/loupe-plan.js searchLayout); the rows' panel ends above
   the map (its rows scroll there, as on a phone) */
function labKbMapPlace(kb){var m=ph.querySelector(".fdmap");if(!m)return;var q=ph.getBoundingClientRect().height/ph.offsetHeight||1,gap=SEARCH_LAYOUT.gap,gl=ph.querySelector(".fd-glass");
  m.style.transform="";m.style.display="";if(gl)gl.style.maxHeight="";var top=kb.getBoundingClientRect().top/q-gap-m.getBoundingClientRect().height/q;
  // the rows' panel first (its height moves the map in the flow), then the map down to its place
  if(gl){var room=top-gl.getBoundingClientRect().top/q-gap;
    /* no room for one row above the map (a landscape phone): the map steps aside and the rows take its place */
    if(room<SEARCH_LAYOUT.row){m.style.display="none";room=kb.getBoundingClientRect().top/q-gl.getBoundingClientRect().top/q-gap}
    if(room>0&&room<gl.offsetHeight)gl.style.maxHeight=room.toFixed(0)+"px"}
  if(m.style.display==="none")return;
  m.style.transform="translateY("+(top-m.getBoundingClientRect().top/q).toFixed(0)+"px)"}
on("find.painted",function(){labKbPaint()});
/* the field's focus left: the block goes once world/find.js has closed the popup */
ph.addEventListener("focusout",function(){setTimeout(function(){labKbPaint()},0)},true);
/* a key types its letter into the focused field (the field's own input event: the search runs as for a typed letter); the press never
   takes the focus */
ph.addEventListener("pointerdown",function(e){var b=e.target.closest&&e.target.closest("[data-labkey]");if(!b)return;e.preventDefault();e.stopPropagation();
  var inp=ph.querySelector(".fd--open .fd-q")||(document.activeElement&&document.activeElement.classList.contains("fd-q")?document.activeElement:null);if(!inp)return;
  inp.value+=b.dataset.labkey;inp.dispatchEvent(new Event("input",{bubbles:true}))},true);
