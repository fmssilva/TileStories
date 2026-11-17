/* The visitor's Settings panel (settingsPanel): the language, the profile (P.profile, core/profile.js: Who's exploring, the time, the look,
   light or dark, the text size, motion: the same fields the profile bar and Who's exploring write, through setProfile) and the
   visitor's feedback (P.vis: haptics and sounds; the guide's choices are P.guide: world/guide-button.js). The language (P.profile.lang, through
   setProfile) shows with 2 languages or more, when App › Settings offers it (D.app.settings.language). Forget (Detail Card › Saved answers)
   clears the visitor's memory: the profile (the language with it), P.vis, the answers, the guide's choices (voice, speed, captions, music,
   the mascot, mute); never D. */
P.vis={feedback:true};setOverlay("settings",false);
ed.addEventListener("click",function(e){var t=e.target;
  if(t.closest("[data-forget]")){e.stopPropagation();P.vis={feedback:true};P.kqDone={};P.guide={};profileForget();renderAll(true);t.textContent="Forgotten";setTimeout(function(){renderEditor()},900);return}
  if(t.closest("[data-secreset]")){e.stopPropagation();D.card.sections=JSON.parse(SECTIONS0);renderAll(true);show("card");return}
  if(t.closest("[data-contents-try]")){e.stopPropagation();goScreen("card",{stop:"full"});setOverlay("contents",true);renderPhone(false);return}},true);
/* the Navigation Bar: shape, fill, the chosen item, labels, More */
/* the visitor's settings panel and the Contents sheet */
function settingsPanel(){var langs=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}),r=profileNow(),pr=P.profile;
  var opt=function(k,v,lab,cur){return'<button type="button" data-vis="'+k+'|'+v+'" aria-pressed="'+(cur===v)+'">'+esc(lab)+'</button>'};
  /* one profile choice: the same field the profile bar writes; a locked one (Expert's time) shows its value, disabled */
  var po=function(k,v,lab,cur,lock){return'<button type="button" data-prof="'+k+'|'+v+'" aria-pressed="'+(cur===v)+'"'+(lock?" disabled":"")+'>'+esc(lab)+'</button>'};
  var looks=["auto"].concat(themeOptions("look").map(function(o){return o.option}));
  return pipe("settingsPanel.html",'<div class="vset" role="dialog" aria-label="'+TXH("visitor_settings")+'"><div class="vh"><b>'+TXH("visitor_settings")+'</b><button type="button" data-vset-close="1" aria-label="'+TXH("close")+'">&#10005;</button></div>'+
   (langs.length>1&&D.app.settings.language!==false?'<small>'+TXH("language_switch")+'</small><div class="vo vlang">'+langs.map(function(l){return opt("lang",l.code,l.name||l.code,langNow().lang)}).join("")+'</div>':"")+
   '<small>'+TXH("settings_aud")+'</small><div class="vo">'+PROFILE_AUDIENCES.map(function(a){return po("audience",a,TXT("aud_"+a),r.audience)}).join("")+'</div>'+
   '<small>'+TXH("settings_time")+'</small><div class="vo">'+PROFILE_TIMES.map(function(t){return po("time",t,TXT("time_"+t),r.time,r.timeLocked)}).join("")+'</div>'+
   '<small class="vsub">'+(r.timeLocked?TXH("time_locked"):esc(fmt(TXT("time_minutes"),D.app.times[r.time].minutes)))+'</small>'+
   '<small>'+TXH("settings_look")+'</small><div class="vo">'+looks.map(function(l){return po("look",l,TXT("look_"+l),pr.look)}).join("")+'</div>'+
   '<small>'+TXH("settings_appearance")+'</small><div class="vo">'+po("mode","light",TXT("mode_light"),pr.mode)+po("mode","dark",TXT("mode_dark"),pr.mode)+po("mode","phone",TXT("mode_system"),pr.mode)+'</div>'+
   '<small>'+TXH("settings_text")+'</small><div class="vo">'+PROFILE_TEXTS.map(function(t){return po("text",t,TXT("text_"+t),pr.text)}).join("")+'</div>'+
   '<small>'+TXH("settings_motion")+'</small><div class="vo">'+po("motion","phone",TXT("mode_system"),pr.motion)+po("motion","reduced",TXT("motion_reduced"),pr.motion)+'</div>'+
   '<small>'+TXH("settings_feedback")+'</small><div class="vo">'+opt("feedback","true",TXT("settings_on"),String(P.vis.feedback))+opt("feedback","false",TXT("settings_off"),String(P.vis.feedback))+'</div></div>')}
