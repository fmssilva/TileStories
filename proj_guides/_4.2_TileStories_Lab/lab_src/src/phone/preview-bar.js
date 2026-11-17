/* The preview bar on the phone (ptool): the Lab's tools over the phone: focus, and (their modules join it) the devices (screen/device.js),
   the camera (screen/explore.js), the wall (world/markers.js). The visitor's profile (look, mode, audience, time, text, motion, language)
   is the profile bar above the Editor (editor/kit.js). */
LAB.previewBar=true;
function ptool(){
  return pipe("ptool.html",'<span class="lbl">'+TXH("pbar_label")+'</span>'+
   '<button type="button" data-pt="focusOn" aria-pressed="'+LAB.focusOn+'" title="'+TXH("pbar_tip_focus")+'">'+TXH("pbar_focus")+'</button>')}
on("renderPhone.after",function(keep){var pt=document.getElementById("ptool");if(pt)pt.style.display=LAB.previewBar?"":"none"});
