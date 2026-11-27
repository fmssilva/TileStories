/* The microphone's stand-in (round P10.7e, study _4.6 S9; Lab only, never in the app, no Unity part: the phone's own recogniser listens
   there, SpeechInput PROPOSED). When the browser has no speech recogniser, or it cannot listen (a headless browser, a blocked microphone),
   or LAB.noMic is set (the scenes), the search field's microphone (world/find.js findMic) opens this plain block at the phone's foot: three
   phrases a visitor might say, in the visitor's language. A press "says" one: its words reach the field one at a time, as a recogniser's
   interim results do, through the same findHeard, and the block goes. Nothing here tries to look like a real microphone. */
LAB.noMic=false;
var LAB_MIC_SAYS=["lab_mic_1","lab_mic_2","lab_mic_3"];
/* the block for a host's field: its caption and its phrases */
function labMicHtml(host){return'<div class="lab-mic" data-labmic="'+host+'"><span>'+TXH("lab_mic")+'</span><div class="lab-mic__says">'+
  LAB_MIC_SAYS.map(function(k){return'<button type="button" tabindex="-1" class="lab-mic__say" data-labsay="'+k+'">'+TXH(k)+'</button>'}).join("")+'</div></div>'}
function labMicOpen(host){labMicClose();ph.insertAdjacentHTML("beforeend",labMicHtml(host));emit("labMic.open",host)}
function labMicClose(){ph.querySelectorAll(".lab-mic").forEach(function(x){x.remove()})}
/* a phrase "said": its words typed into the field one by one (the recogniser's interim results), then the block goes; the press never
   takes the field's focus */
function labMicSay(host,text){var ws=String(text).split(" "),i=0;labMicClose();(function next(){i++;findHeard(host,ws.slice(0,i).join(" "));if(i<ws.length)setTimeout(next,themeMs("--ts-duration-fast")||120)})()}
ph.addEventListener("pointerdown",function(e){var b=e.target.closest&&e.target.closest("[data-labsay]");if(!b)return;e.preventDefault();e.stopPropagation();var host=b.closest("[data-labmic]").dataset.labmic;labMicSay(host,TXT(b.dataset.labsay))},true);
/* the field let go (its search closed): the block goes with it */
ph.addEventListener("focusout",function(){setTimeout(function(){if(!ui.find.open)labMicClose()},0)},true);
