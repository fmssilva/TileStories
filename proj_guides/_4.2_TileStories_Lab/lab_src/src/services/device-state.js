/* The phone's own states the visitor meets in one line each (round L2e; Unity M2a: Services' device state, PowerSaveRule over Android's
   PowerManager.isPowerSaveMode (a small plugin) and AudioInterruptionRule over AudioSettings / OnApplicationPause):
   - battery saver: lighter effects (the device tier one step down, the motion never above Calm: the Calm floor), said once in the dock: "Battery saver is
     on: lighter effects, same visit";
   - a call interrupting the audio: the guide's voice, the music and the Mini player pause; after it, "A call paused the guide. Tap to go
     on." (a tap resumes; nothing resumes by itself);
   - a weak network with the live voice: the guide's words show at once while the voice catches up (services/offline.js's voice form).
   The Lab's stand-ins are the Preview strip's Battery saver and A call (LAB.phone.saver, LAB.phone.call); each notice is a record of
   the one unprompted manager (services/unprompted.js). */
LAB.phone.saver=false;LAB.phone.call=false;
ui.devState={tier:null,saidSaver:false,saverShow:false,callPaused:false};
// Battery saver on / off (the stand-in for the phone's own)
/* round L3e (the M2 kit's PowerSaveRule): the device tier one step down (2 high, 1 mid, 0 low; never under 0) and the Calm floor
   (core/profile.js profileResolve); off: the tier back as it was */
function devSaver(on){var DS=ui.devState,was=!!LAB.phone.saver;LAB.phone.saver=!!on;if(on&&!was){DS.tier=LAB.deviceTier;LAB.deviceTier=Math.max(0,(LAB.deviceTier==null?2:+LAB.deviceTier)-1)}else if(!on&&was){LAB.deviceTier=DS.tier;DS.tier=null}
  if(on!==was)emit("profileChanged","battery saver");
  if(on&&!DS.saidSaver){DS.saidSaver=true;DS.saverShow=true;clearTimeout(DS.saverT);DS.saverT=setTimeout(function(){DS.saverShow=false;devStatePaint()},6000)}else if(!on)DS.saverShow=false;devStatePaint();worldKick()}
// A call starts (on) or ends (off): the audio pauses; after it, one tap goes on
/* round L3e (kit finding): "Tap to go on" whenever anything was paused (the tour, the Mini player); the tap resumes what was playing */
function devCall(on){var DS=ui.devState;LAB.phone.call=!!on;if(on){var tour=!!(G.on&&!G.paused),mini=!!(ui.mini&&ui.mini.playing);DS.callWas={tour:tour,mini:mini};DS.callPaused=tour||mini;if(tour)pauseTour();if(G.music)musicDuck(true);if(mini){ui.mini.playing=false;miniPaint()}}
  else if(G.music)musicDuck(false);devStatePaint()}
// The dock's lines for these states
function devStatePaint(){var DS=ui.devState;
  sysNotice("power.saver","top",LAB.phone.saver&&DS.saverShow?compHtml("message",{form:"system",tone:"info",icon:"spark",text:TXT("power_saver")}):"");
  sysNotice("audio.call","top",!LAB.phone.call&&DS.callPaused?compHtml("message",{form:"system",tone:"info",icon:"sound",button:true,text:TXT("audio_call"),attrs:' data-devcall="go"'}):"")}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-devcall="go"]');if(!t)return;e.stopPropagation();var was=ui.devState.callWas||{};ui.devState.callPaused=false;if(was.tour!==false&&G.on&&G.paused)resumeTour();if(was.mini&&ui.mini&&!ui.mini.playing){ui.mini.playing=true;miniPaint()}devStatePaint()},true);
/* the Preview strip's stand-ins (also in Unity: the dev panel's simulated states) */
on("ptool.html",function(h){return h+'<button type="button" data-pt="phoneSaver" aria-pressed="'+!!LAB.phone.saver+'" title="'+TXH("pbar_tip_saver")+'">'+TXH("pbar_saver")+'</button>'+
  '<button type="button" data-pt="phoneCall" aria-pressed="'+!!LAB.phone.call+'" title="'+TXH("pbar_tip_call")+'">'+TXH("pbar_call")+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('#ptool [data-pt="phoneSaver"],#ptool [data-pt="phoneCall"]');if(!b)return;e.preventDefault();e.stopPropagation();
  if(b.dataset.pt==="phoneSaver")devSaver(!LAB.phone.saver);else devCall(!LAB.phone.call);renderAll(true)},true);
unpromptedDef("power.saver",{cls:"notice",priority:14,pace:"once",name:"Battery saver is on: lighter effects (said once)",node:"1.5",unity:"PowerSaveRule"});
unpromptedDef("audio.call",{cls:"notice",priority:16,pace:"state",name:"A call paused the guide: tap to go on",node:"1.5",unity:"AudioInterruptionRule"});
