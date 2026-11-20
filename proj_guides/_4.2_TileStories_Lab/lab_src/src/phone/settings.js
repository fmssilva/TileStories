/* The visitor's Settings panel (settingsPanel): the language, the profile (P.profile, core/profile.js: Who's exploring, the time, the look,
   light or dark, the text size, motion: the same fields the profile bar and Who's exploring write, through setProfile) and the
   visitor's feedback (P.vis: haptics and sounds; the guide's choices are P.guide: world/guide-button.js). The language (P.profile.lang, through
   setProfile) shows with 2 languages or more, when App › Settings offers it (D.app.settings.language). Forget (Detail Card › Saved answers)
   clears the visitor's memory: the profile (the language with it), P.vis, the answers, the guide's choices (voice, speed, captions, music,
   the mascot, mute); never D. */
P.vis={feedback:true};setOverlay("settings",false);
ed.addEventListener("click",function(e){var t=e.target;
  if(t.closest("[data-forget]")){e.stopPropagation();P.vis={feedback:true};P.kqDone={};P.guide={};profileForget();renderAll(true);t.textContent="Forgotten";setTimeout(function(){renderEditor()},900);return}
  if(t.closest("[data-secreset]")){e.stopPropagation();D.card.sections=JSON.parse(SECTIONS0);scopeExpandAll();renderAll(true);show("card");return}
  if(t.closest("[data-contents-try]")){e.stopPropagation();goScreen("card",{stop:"full"});setOverlay("contents",true);renderPhone(false);return}},true);
/* the Navigation Bar: shape, fill, the chosen item, labels, More */
/* the visitor's settings panel and the Contents sheet */
/* the sheet at Full (as the Contents sheet) whose body scrolls; each group its label in the Label caps role (call 25 G23: it follows the
   look's small labels) and its control: an exclusive choice the segmented, the visitor's On / Off the switch. Other domains add their
   groups by NAMED SLOT, never by finding words in the sheet: settingsSlot.guide (after the profile, before the feedback: the guide's
   voice, speed, captions, music, the mascot, tips, games: world/guide-button.js, guidance/present.js) and settingsSlot.help (at the end:
   How to use the card). Unity: the Settings view's slot elements, each filled by its domain's view */
// One group's label: the Label caps role on a <small>
function settingsLabel(t){return compHtml("type",{role:"labelCaps",tag:"small",text:t})}
// One group: its label, then its control (cls names the group for its readers and its Editor demo)
function settingsGroup(title,cls,control){return settingsLabel(title)+'<div class="vgrp'+(cls?" "+cls:"")+'">'+control+'</div>'}
// One exclusive choice: the segmented; items [[value, words]], attr the data hook each segment carries (key|value)
function settingsSeg(title,cls,attr,key,items,cur,lock){return settingsGroup(title,cls,compHtml("segmented",{label:title,items:items.map(function(i){return i[1]}),
  cur:items.map(function(i){return i[0]}).indexOf(cur),attrs:items.map(function(i){return' data-'+attr+'="'+key+'|'+i[0]+'"'}),disabled:lock}))}
// One On / Off: the switch on a row with its state's word; a tap writes the other state (attr: key|next, next by default !on)
function settingsSwitch(title,cls,attr,key,on,next){return settingsGroup(title,"vswitch"+(cls?" "+cls:""),'<span>'+TXH(on?"settings_on":"settings_off")+'</span>'+
  compHtml("switch",{on:on,label:title,attrs:' data-'+attr+'="'+key+'|'+(next!==undefined?next:!on)+'"'}))}
function settingsPanel(){var langs=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}),r=profileNow(),pr=P.profile;
  /* each segment names its field: the profile's (data-prof: the same field the profile bar writes) or the visitor's own (data-vis); a
     locked group (Expert's time) shows its value, disabled */
  var grp=function(title,cls,key,attr,items,cur,lock){return settingsSeg(title,cls,attr,key,items,cur,lock)};
  var looks=["auto"].concat(themeOptions("look").map(function(o){return o.option}));
  return('<div class="'+compCls("sheet",["sized","full"])+' vset" role="dialog" aria-label="'+TXH("visitor_settings")+'">'+
   compHtml("sheet",{part:"head",title:TXT("visitor_settings"),trail:compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-vset-close="1"'})})+
   (langs.length>1&&D.app.settings.language!==false?grp(TXT("language_switch"),"vlang","lang","vis",langs.map(function(l){return[l.code,l.name||l.code]}),langNow().lang):"")+
   grp(TXT("settings_aud"),"","audience","prof",PROFILE_AUDIENCES.map(function(a){return[a,TXT("aud_"+a)]}),r.audience)+
   grp(TXT("settings_length"),"","length","prof",PROFILE_LENGTHS.map(function(t){return[t,TXT("length_"+t)]}),r.length,r.lengthLocked)+
   '<small class="vsub">'+(r.lengthLocked?TXH("length_locked"):esc(fmt(TXT("length_minutes"),D.app.times[r.length].minutes)))+'</small>'+
   grp(TXT("settings_style"),"","style","prof",looks.map(function(l){return[l,TXT("style_"+l)]}),pr.style)+
   grp(TXT("settings_appearance"),"","mode","prof",[["light",TXT("mode_light")],["dark",TXT("mode_dark")],["phone",TXT("mode_system")]],pr.mode)+
   grp(TXT("settings_text"),"","text","prof",PROFILE_TEXTS.map(function(t){return[t,TXT("text_"+t)]}),pr.text)+
   grp(TXT("settings_motion"),"","motion","prof",[["phone",TXT("mode_system")],["reduced",TXT("motion_reduced")]],pr.motion)+
   pipe("settingsSlot.guide","")+settingsSwitch(TXT("settings_feedback"),"vfeedback","vis","feedback",P.vis.feedback)+pipe("settingsSlot.help","")+'</div>')}
