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
/* the sheet at Full (as the Contents sheet) whose body scrolls; each group's words a <small> (the guide joins its groups before
   "<small>Feedback": world/guide-button.js, guidance/present.js), each exclusive choice a segmented control, the visitor's On / Off a switch */
function settingsPanel(){var langs=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}),r=profileNow(),pr=P.profile;
  /* one group: its words, then the segmented control; each segment names its field: the profile's (data-prof: the same field the profile
     bar writes) or the visitor's own (data-vis); a locked group (Expert's time) shows its value, disabled */
  var grp=function(title,cls,key,attr,items,cur,lock){return'<small>'+esc(title)+'</small><div class="vgrp'+(cls?" "+cls:"")+'">'+compHtml("segmented",{label:title,items:items.map(function(i){return i[1]}),
    cur:items.map(function(i){return i[0]}).indexOf(cur),attrs:items.map(function(i){return' data-'+attr+'="'+key+'|'+i[0]+'"'}),disabled:lock})+'</div>'};
  var looks=["auto"].concat(themeOptions("look").map(function(o){return o.option}));
  return pipe("settingsPanel.html",'<div class="'+compCls("sheet",["sized","full"])+' vset" role="dialog" aria-label="'+TXH("visitor_settings")+'">'+
   compHtml("sheet",{part:"head",title:TXT("visitor_settings"),trail:compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-vset-close="1"'})})+
   (langs.length>1&&D.app.settings.language!==false?grp(TXT("language_switch"),"vlang","lang","vis",langs.map(function(l){return[l.code,l.name||l.code]}),langNow().lang):"")+
   grp(TXT("settings_aud"),"","audience","prof",PROFILE_AUDIENCES.map(function(a){return[a,TXT("aud_"+a)]}),r.audience)+
   grp(TXT("settings_time"),"","time","prof",PROFILE_TIMES.map(function(t){return[t,TXT("time_"+t)]}),r.time,r.timeLocked)+
   '<small class="vsub">'+(r.timeLocked?TXH("time_locked"):esc(fmt(TXT("time_minutes"),D.app.times[r.time].minutes)))+'</small>'+
   grp(TXT("settings_look"),"","look","prof",looks.map(function(l){return[l,TXT("look_"+l)]}),pr.look)+
   grp(TXT("settings_appearance"),"","mode","prof",[["light",TXT("mode_light")],["dark",TXT("mode_dark")],["phone",TXT("mode_system")]],pr.mode)+
   grp(TXT("settings_text"),"","text","prof",PROFILE_TEXTS.map(function(t){return[t,TXT("text_"+t)]}),pr.text)+
   grp(TXT("settings_motion"),"","motion","prof",[["phone",TXT("mode_system")],["reduced",TXT("motion_reduced")]],pr.motion)+
   '<small>'+TXH("settings_feedback")+'</small><div class="vgrp vswitch"><span>'+TXH(P.vis.feedback?"settings_on":"settings_off")+'</span>'+compHtml("switch",{on:P.vis.feedback,label:TXT("settings_feedback"),attrs:' data-vis="feedback|'+!P.vis.feedback+'"'})+'</div></div>')}
