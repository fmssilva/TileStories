/* The preview bar on the phone (ptool): the Lab's tools over the phone: focus, and (their modules join it) the devices (screen/device.js),
   the camera (screen/explore.js), the wall (world/markers.js), the phone's language (LAB.phone.lang: This computer's, en-GB, pt-PT,
   pt-BR, fr-FR; the language service reads it before the browser's) and the phone's Reduce Motion (LAB.phone.reduce: This computer's,
   Off, On; the profile reads it before the browser's). The visitor's profile (look, mode, audience, time, text, motion, language)
   is the profile bar above the Editor (editor/kit.js). */
LAB.previewBar=true;
/* the stand-ins for the phone's own settings (developer-only; null = this computer's own): its language (services/language.js's
   langEnv reads it before navigator.language), its Reduce Motion (core/profile.js's profileEnv reads it before matchMedia) and its
   network (services/network.js's netNow reads it before navigator.onLine: mobile data, slow, offline) */
LAB.phone={lang:null,reduce:null,net:null};
function ptool(){
  /* folded (round P10.2, part 10): one small chip; the choice is remembered (phone/lab-column.js) */
  if(LAB.ptoolFolded)return'<button type="button" data-pt="unfold" class="pt-chip" aria-expanded="false" title="'+TXH("pbar_tip_moves")+'">'+TXH("pbar_unfold")+'</button>';
  return pipe("ptool.html",'<span class="lbl">'+TXH("pbar_label")+'</span>'+
   '<button type="button" data-pt="focusOn" aria-pressed="'+LAB.focusOn+'" title="'+TXH("pbar_tip_focus")+'">'+TXH("pbar_focus")+'</button>'+
   '<button type="button" data-pt="phoneLang" aria-pressed="'+!!LAB.phone.lang+'" title="'+TXH("pbar_tip_phone")+'">'+esc(fmt(TXT("pbar_phone"),LAB.phone.lang||TXT("pbar_phone_here")))+'</button>'+
   '<button type="button" data-pt="phoneReduce" aria-pressed="'+(LAB.phone.reduce!=null)+'" title="'+TXH("pbar_tip_reduce")+'">'+esc(fmt(TXT("pbar_reduce"),TXT(LAB.phone.reduce==null?"pbar_phone_here":LAB.phone.reduce?"pbar_reduce_on":"pbar_reduce_off")))+'</button>'+
   '<button type="button" data-pt="phoneNet" aria-pressed="'+!!LAB.phone.net+'" title="'+TXH("pbar_tip_net")+'">'+esc(fmt(TXT("pbar_net"),TXT(LAB.phone.net?"pbar_net_"+LAB.phone.net:"pbar_phone_here")))+'</button>')}
/* the phone's language, a stand-in for the phone's own setting (developer-only): a tap goes to the next one, This computer's first */
var PBAR_PHONE_LANGS=[null,"en-GB","pt-PT","pt-BR","fr-FR"];
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="phoneLang"]');if(!b)return;e.stopPropagation();e.preventDefault();
  LAB.phone.lang=PBAR_PHONE_LANGS[(PBAR_PHONE_LANGS.indexOf(LAB.phone.lang)+1)%PBAR_PHONE_LANGS.length];emit("profileChanged","phone");renderAll(true)},true);
/* the phone's Reduce Motion, a stand-in for the phone's own accessibility setting (developer-only): This computer's, Off, On. The
   visitor's Phone pick follows it (core/profile.js's profileEnv reads it before matchMedia) */
var PBAR_PHONE_REDUCE=[null,false,true];
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="phoneReduce"]');if(!b)return;e.stopPropagation();e.preventDefault();
  LAB.phone.reduce=PBAR_PHONE_REDUCE[(PBAR_PHONE_REDUCE.indexOf(LAB.phone.reduce)+1)%PBAR_PHONE_REDUCE.length];emit("profileChanged","phone");renderAll(true)},true);
/* the phone's network, a stand-in (developer-only): this computer's, mobile data, slow, offline (services/network.js follows it) */
var PBAR_PHONE_NET=[null,"mobile","slow","offline"];
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="phoneNet"]');if(!b)return;e.stopPropagation();e.preventDefault();
  LAB.phone.net=PBAR_PHONE_NET[(PBAR_PHONE_NET.indexOf(LAB.phone.net)+1)%PBAR_PHONE_NET.length];emit("profileChanged","phone");renderAll(true)},true);
