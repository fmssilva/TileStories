/* The Preview's replay (Lab only, its Lab-only group; phone/preview-bar.js): the Game view's Replay, the motion from the top. */
on("ptool.html",function(h){return h+'<button type="button" data-ereplay="1" title="Replay the motion from the top">&#8635;</button>'});
document.addEventListener("click",function(e){var r=e.target.closest&&e.target.closest("#ptool [data-ereplay]");if(r){e.stopPropagation();var b=document.getElementById("replay");if(b)b.click()}},true);
