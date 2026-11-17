/* The preview bar on the phone (ptool): the Lab's tools over the phone: focus, and (their modules join it) the devices (screen/device.js),
   the camera (screen/explore.js), the wall (world/markers.js), and the phone's language (LAB.phone.lang: This computer's, en-GB, pt-PT,
   pt-BR, fr-FR; the language service reads it before the browser's). The visitor's profile (look, mode, audience, time, text, motion, language)
   is the profile bar above the Editor (editor/kit.js). */
LAB.previewBar=true;
function ptool(){
  return pipe("ptool.html",'<span class="lbl">'+TXH("pbar_label")+'</span>'+
   '<button type="button" data-pt="focusOn" aria-pressed="'+LAB.focusOn+'" title="'+TXH("pbar_tip_focus")+'">'+TXH("pbar_focus")+'</button>'+
   '<button type="button" data-pt="phoneLang" aria-pressed="'+!!LAB.phone.lang+'" title="'+TXH("pbar_tip_phone")+'">'+esc(fmt(TXT("pbar_phone"),LAB.phone.lang||TXT("pbar_phone_here")))+'</button>')}
/* the phone's language, a stand-in for the phone's own setting (developer-only): a tap goes to the next one, This computer's first */
var PBAR_PHONE_LANGS=[null,"en-GB","pt-PT","pt-BR","fr-FR"];
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="phoneLang"]');if(!b)return;e.stopPropagation();e.preventDefault();
  LAB.phone.lang=PBAR_PHONE_LANGS[(PBAR_PHONE_LANGS.indexOf(LAB.phone.lang)+1)%PBAR_PHONE_LANGS.length];emit("profileChanged","phone");renderAll(true)},true);
on("renderPhone.after",function(keep){var pt=document.getElementById("ptool");if(pt)pt.style.display=LAB.previewBar?"":"none"});
