/* The preview bar's replay (the bar is docked above the phone, outside it: call 55 d, it never covers the app; phone/preview-bar.js). */
function editorTools(){var pt=document.getElementById("ptool");if(!pt||LAB.ptoolFolded)return;
  if(!pt.querySelector("[data-ereplay]"))pt.insertAdjacentHTML("beforeend",'<button type="button" data-ereplay="1" title="Replay the motion from the top">&#8635;</button>')}
document.addEventListener("click",function(e){var r=e.target.closest&&e.target.closest("#ptool [data-ereplay]");if(r){e.stopPropagation();var b=document.getElementById("replay");if(b)b.click()}},true);
