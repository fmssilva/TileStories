/* The Phone preview (ptool; round E1: its groups The phone, Time, Dev panel and Lab only), the Editor panel's top strip, folded by default: the Lab's tools for the phone: focus, and (their modules join it) the devices (screen/device.js),
   the camera (screen/explore.js), the wall (world/markers.js), the phone's language (LAB.phone.lang: This computer's, en-GB, pt-PT,
   pt-BR, fr-FR; the language service reads it before the browser's) and the phone's Reduce Motion (LAB.phone.reduce: This computer's,
   Off, On; the profile reads it before the browser's). The visitor's profile (look, mode, audience, time, text, motion, language)
   is the profile bar above the Editor (editor/kit.js). */
LAB.previewBar=true;
/* the stand-ins for the phone's own settings (developer-only; null = this computer's own): its language (services/language.js's
   langEnv reads it before navigator.language), its Reduce Motion (core/profile.js's profileEnv reads it before matchMedia) and its
   network (services/network.js's netNow reads it before navigator.onLine: mobile data, slow, offline) */
LAB.phone={lang:null,reduce:null,net:null};
/* the Preview's controls (round L2: the developer's addendum, 2026-12-01; E1: grouped by what they stand in for): every module joins the
   flat list (ptool.html), then each control goes to its group (PV_GROUP: The phone, Time, Dev panel; its tooltip names Unity's equivalent,
   PV_UNITY) or the "Lab only" sub-fold (LAB). The words are the Editor's, in English, whatever the phone's language (withLang) */
var PV_UNITY={devbtns:"Unity's Device Simulator (native)",
  phoneLang:"the Localization package's Game-view locale menu",phoneReduce:"our simulated Reduce Motion (the Preview strip)",phoneNet:"our simulated network (the Preview strip)",
  hour:"our clock override (the Preview strip)",today:"our clock override (the Preview strip)",rtclock:"our clock override (the Preview strip)",noar:"our No AR simulation; AR Foundation's XR Simulation in the Editor",
  camera:"our No AR simulation; AR Foundation's XR Simulation in the Editor",researcher:"the dev panel's researcher tools (developer builds only, behind a gesture)",phoneSaver:"our simulated battery saver (the dev panel)",phoneCall:"our simulated call (the dev panel)"};
var PV_GROUP={devbtns:"phone",camera:"phone",noar:"phone",phoneLang:"phone",phoneReduce:"phone",hour:"time",today:"time",rtclock:"time",
  phoneNet:"dev",phoneSaver:"dev",phoneCall:"dev",researcher:"dev"};
var PV_GROUPS=[["phone","The phone"],["time","Time"],["dev","Dev panel"]];
// one control's key: its data-pt, the device group
function pvKey(el){return el.dataset&&el.dataset.pt||(el.classList.contains("devbtns")?"devbtns":"")}
// The language the Preview speaks: the Editor's, English (its words are Editor chrome, never the wall's)
var PV_LANG="en";
function ptool(){return withLang(PV_LANG,ptoolHtml)}
function ptoolHtml(){
  var flat=pipe("ptool.html",'<button type="button" data-pt="phoneLang" aria-pressed="'+!!LAB.phone.lang+'" title="'+TXH("pbar_tip_phone")+'">'+esc(fmt(TXT("pbar_phone"),LAB.phone.lang||TXT("pbar_phone_here")))+'</button>'+
   '<button type="button" data-pt="phoneReduce" aria-pressed="'+(LAB.phone.reduce!=null)+'" title="'+TXH("pbar_tip_reduce")+'">'+esc(fmt(TXT("pbar_reduce"),TXT(LAB.phone.reduce==null?"pbar_phone_here":LAB.phone.reduce?"pbar_reduce_on":"pbar_reduce_off")))+'</button>'+
   '<button type="button" data-pt="phoneNet" aria-pressed="'+!!LAB.phone.net+'" title="'+TXH("pbar_tip_net")+'">'+esc(fmt(TXT("pbar_net"),TXT(LAB.phone.net?"pbar_net_"+LAB.phone.net:"pbar_phone_here")))+'</button>'),
    box=document.createElement("div"),grp={},lab=[];box.innerHTML=flat;
  [].slice.call(box.children).forEach(function(el){var k=pvKey(el),u=PV_UNITY[k],g=PV_GROUP[k];if(u)el.title=(el.title?el.title+" · ":"")+"Unity: "+u;if(g)(grp[g]=grp[g]||[]).push(el.outerHTML);else lab.push(el.outerHTML)});
  return PV_GROUPS.map(function(g){return grp[g[0]]?'<div class="pv-group" role="group" data-pvg="'+g[0]+'" aria-label="'+g[1]+'"><span class="pv-h">'+g[1]+'</span>'+grp[g[0]].join("")+'</div>':""}).join("")+
    '<div class="pv-lab'+(LAB.pvLabOpen?" open":"")+'"><button type="button" class="pv-lab__head" data-pvlab="1" aria-expanded="'+!!LAB.pvLabOpen+'"><span class="lab">LAB</span> Lab only <span class="sub">· Unity has its own (the Scene view, XR Simulation&#39;s camera)</span></button><div class="pv-group" role="group" aria-label="Lab only">'+lab.join("")+
    '<span class="pv-note">'+TXH("pbar_standins")+'</span></div></div>'}
/* its own key (lab-column.js's LABCOL_KEY is set later in the page) */
var PV_KEY="tilestories.lab.preview";
/* the Preview folded or open (collapsed by default, remembered; under the tests' handles #probe and #selftest it opens, so their real clicks
   reach its controls) and its Lab-only sub-fold */
LAB.pvOpen=(function(){var v=labStore(PV_KEY);return v?v==="open":/^#(probe|selftest)/.test(location.hash)})();LAB.pvLabOpen=(function(){var v=labStore(PV_KEY+".lab");return v?v==="open":/^#(probe|selftest)/.test(location.hash)})();
function pvPaint(){var b=document.getElementById("labpv"),h=document.getElementById("labpvhead");if(!b||!h)return;b.classList.toggle("open",!!LAB.pvOpen);b.hidden=!LAB.previewBar;h.setAttribute("aria-expanded",String(!!LAB.pvOpen))}
document.getElementById("labpvhead").addEventListener("click",function(){LAB.pvOpen=!LAB.pvOpen;labStore(PV_KEY,LAB.pvOpen?"open":"folded");pvPaint()});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-pvlab]");if(!b)return;e.stopPropagation();LAB.pvLabOpen=!LAB.pvLabOpen;labStore(PV_KEY+".lab",LAB.pvLabOpen?"open":"folded");
  var w=b.parentElement;w.classList.toggle("open",LAB.pvLabOpen);b.setAttribute("aria-expanded",String(LAB.pvLabOpen))},true);
on("renderPhone.after",pvPaint);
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
