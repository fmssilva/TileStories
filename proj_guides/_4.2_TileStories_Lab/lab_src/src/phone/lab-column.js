/* The phone's column of the Lab page (round P10.2, part 10; Lab only: the Lab's frame around the phone, never in the app, no Unity part).
   - The column is the screen's height under the page's top; the phone takes the column's width as far as it goes (call 153 b: the
     developer sizes the phone by dragging the column's edge; screen/device.js deviceFrame reads labColumnBox and labColScale), and the
     column scrolls when the phone is taller than the window; the Editor pane scrolls on its own. The default width (416 px) holds the
     390 px phone at exactly scale 1 (crisp hairlines): a scale within LABCOL_SNAP of 1 that still fits is 1.
   - A handle on its border to the Editor resizes it; its width is remembered (localStorage, every access wrapped).
   - The preview bar sits under the phone and folds to one chip, "EDITOR ▸" (phone/preview-bar.js; the choice remembered here).
   - Keyboard twins of the phone's moves while the pointer is over the phone or the phone has focus: the arrows pan (as a one-finger
     drag), Ctrl+arrows turn (as Alt+drag: yaw, pitch), + and - zoom (as the wheel or a pinch). The wheel over the phone stays the
     wall's zoom. */
var LABCOL_KEY="tilestories.lab.column",LABCOL_MIN=76;
function labStore(k,v){try{if(v===undefined)return localStorage.getItem(k);if(v===null)localStorage.removeItem(k);else localStorage.setItem(k,String(v))}catch(e){return null}}
LAB.colW=+labStore(LABCOL_KEY+".w")||0;LAB.ptoolFolded=labStore(LABCOL_KEY+".bar")==="folded";
/* the column mode: the page wide enough for two columns (under 1000 px the page keeps one column and its own scroll) */
function labColOn(){return window.innerWidth>1000}
/* the grid's height (the screen's height under the page's top) and the column's width */
function labColLayout(){var g=document.querySelector(".grid");if(!g)return;var on=labColOn();g.classList.toggle("lab-col",on);if(!on){g.style.removeProperty("--lab-col-h");return}
  var top=g.getBoundingClientRect().top+window.scrollY;g.style.setProperty("--lab-col-h",Math.max(420,window.innerHeight-top-8)+"px");
  var gw=g.getBoundingClientRect().width;if(LAB.colW)g.style.setProperty("--lab-col-w",Math.max(LABCOL_MIN,Math.min(gw*0.7,LAB.colW))+"px");else g.style.removeProperty("--lab-col-w");
  var v=g.querySelector(".view");if(v&&!v.querySelector(".lab-colgrip"))v.insertAdjacentHTML("beforeend",'<div class="lab-colgrip" role="separator" aria-orientation="vertical" aria-label="Resize the phone\'s column" title="Drag to resize the phone\'s column"></div>')}
/* the room the phone has in its column: the stage's width less its margin (w) and its whole inner width (room); the height less the
   preview bar under the phone (h, for the reader that wants it); null outside the column mode */
function labColumnBox(){if(!labColOn())return null;var st=document.querySelector(".grid.lab-col .stagebg");if(!st)return null;var pt=document.getElementById("ptool"),pth=pt&&pt.offsetHeight&&LAB.previewBar?pt.offsetHeight+10:0;
  return{w:st.clientWidth-24,room:st.clientWidth,h:st.clientHeight-20-pth}}
/* the phone's scale in the column (call 153 b): the column's width over the phone's, never under LABCOL_KMIN (the column narrows to about 2 cm on request, 2026-12-01); within LABCOL_SNAP of 1 it
   is 1 when the phone still fits the stage (the default width, its thin scrollbar's gutter taken: crisp hairlines) */
var LABCOL_SNAP=0.03,LABCOL_KMIN=0.05;
function labColScale(col,w){var k=Math.max(LABCOL_KMIN,col.w/w);return Math.abs(k-1)<=LABCOL_SNAP&&w<=col.room?1:k}
/* the handle: a drag on the column's border to the Editor sets its width */
var labGrip=null;
document.addEventListener("pointerdown",function(e){var h=e.target.closest&&e.target.closest(".lab-colgrip");if(!h)return;var v=h.parentElement;labGrip={x:e.clientX,w:v.getBoundingClientRect().width};h.classList.add("on");h.setPointerCapture&&h.setPointerCapture(e.pointerId);e.preventDefault()},true);
document.addEventListener("pointermove",function(e){if(!labGrip)return;LAB.colW=Math.round(labGrip.w+e.clientX-labGrip.x);labColLayout();deviceFrame()},true);
document.addEventListener("pointerup",function(){if(!labGrip)return;labGrip=null;var h=document.querySelector(".lab-colgrip.on");if(h)h.classList.remove("on");labStore(LABCOL_KEY+".w",LAB.colW);renderPhone(false)},true);
window.addEventListener("resize",function(){labColLayout()});
on("renderPhone.before",function(){labColLayout()});
/* the bar's last two buttons: the moves (its help: every way to move the Lab's phone) and Fold */
var labBarH=-1;
on("renderPhone.after",function(){var pt=document.getElementById("ptool");if(!pt)return;pt.classList.toggle("folded",!!LAB.ptoolFolded);
  if(!LAB.ptoolFolded&&!pt.querySelector('[data-pt="fold"]'))pt.insertAdjacentHTML("beforeend",'<button type="button" data-pt="moves" title="'+TXH("pbar_tip_moves")+'" aria-label="'+TXH("pbar_tip_moves")+'">?</button><button type="button" data-pt="fold" aria-expanded="true" title="'+TXH("pbar_fold")+'" aria-label="'+TXH("pbar_fold")+'">&#9666;</button>');
  // the bar is filled after the phone was scaled: a bar of another height scales the phone again, so it is never cut
  if(pt.offsetHeight!==labBarH){labBarH=pt.offsetHeight;deviceFrame()}});
/* the bar folded or open (phone/preview-bar.js draws the chip) */
function labBarFold(v){LAB.ptoolFolded=!!v;labStore(LABCOL_KEY+".bar",v?"folded":null);renderPhone(false)}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('#ptool [data-pt="fold"],#ptool [data-pt="unfold"]');if(!b)return;e.stopPropagation();e.preventDefault();labBarFold(b.dataset.pt==="fold")},true);
/* the keyboard twins of the phone's moves */
var labPhoneHot=false;ph.addEventListener("pointerenter",function(){labPhoneHot=true});ph.addEventListener("pointerleave",function(){labPhoneHot=false});
var LABKEY_STEP={pan:48,turn:5,zoom:1.1};
document.addEventListener("keydown",function(e){if(!(labPhoneHot||ph.contains(document.activeElement)))return;var t=e.target;if(t&&/^(INPUT|TEXTAREA|SELECT)$/.test(t.tagName)||t&&t.isContentEditable)return;
  /* a phone control that owns the arrow keys (a slider: the search map's strip) keeps them */
  if(t&&t.getAttribute&&t.getAttribute("role")==="slider")return;
  if(ui.view!=="main"||ui.stop!=="closed")return;var k=e.key,ar={ArrowLeft:[-1,0],ArrowRight:[1,0],ArrowUp:[0,-1],ArrowDown:[0,1]}[k];
  if(ar&&(e.ctrlKey||e.metaKey)){camTurn(ui.camYaw+ar[0]*LABKEY_STEP.turn,ui.camPitch-ar[1]*LABKEY_STEP.turn,ui.camRoll)}
  else if(ar){var g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;if(sx>0)ui.camX=camPanClamp(ui.camX+ar[0]*LABKEY_STEP.pan/sx);if(sy>0)ui.camY=camPanClamp(ui.camY+ar[1]*LABKEY_STEP.pan/sy);emit("phone.moved");camPaint();camLayer()}
  else if(k==="+"||k==="="||k==="-"||k==="_"){ui.camZoom=camZoomClamp(ui.camZoom*(k==="+"||k==="="?LABKEY_STEP.zoom:1/LABKEY_STEP.zoom));emit("phone.moved");camPaint();camLayer()}
  else return;e.preventDefault();e.stopPropagation()},true);
