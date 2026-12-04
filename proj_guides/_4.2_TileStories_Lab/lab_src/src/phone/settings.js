/* The visitor's Settings (settingsPanel), titled Settings / Definições, opened from You (and the card's gear): the World prototype's
   areas (merge P4.3, call 14; W's 34_profiles.js settingsScreen), each a heading over its groups:
   - Your visit: Who's exploring?, How long do you have?, Anything you love? (the wall's Topics as chips, P.profile.interests: the
     card's See it as starts on the first one, audiences/lenses.js);
   - Look and reading: Style, Light or dark, Text size, Language (2 languages or more, when 8.1 › Visitor may change it is Yes);
   - On the wall (offered by 1.3 Main AR › Visitor may change On the wall): the wall mini-map (Auto / Always / Off), Names on the wall, Arrows to places off
     the screen, Life on the tiles: the visitor's own, P.prefs, read by the main screen, the world, Pointing and Wall Life;
   - Sound and motion (call 57 b, W's two switches): Sounds and Vibration, the visitor's own (P.vis.sounds, P.vis.vibration, read by
     phone/feedback.js), each shown while App › 1.4 Feedback uses its channel (Sounds On, Haptics On: never a switch that does nothing)
     and App's Settings offers the area; Reduce motion (always: accessibility is never hidden);
   - The guide: the guide's own slot (settingsSlot.guide: world/guide-button.js, guidance/present.js);
   - Help and about (App's Help and about): See the welcome again (the first pages), Privacy, About (the credits page: its domain answers
     the event settings.help, media/library.js), then the slot settingsSlot.help.
   The areas' order and On / Off: App › 1.3.3 › Settings › Areas (round L2c), an item list over the screens' section registry (host
   settings); an area's own switch stays in its element (On the wall: Main AR; Help and about: 1.3.3); Look and reading and Sound and
   motion are never off (the text size and Reduce motion are accessibility).
   The profile is P.profile (core/profile.js: the ONE profile the Editor's scope bar shows too; setProfile with src "settings"), each
   group one dimension on its own (call 36 c); a follow pick reads Phone / Telemóvel. New visitor (Help and about's end, and the Editor's
   Forget) is services/slices.js's forgetVisitor: every save slice but the downloads; never D. */
/* Settings as an action (the action bar's items): the overlay over the screen */
actionDef("settings",{name:"Open Settings",icon:"gear",word:"main_bar_settings",scopes:["app"],run:function(){openOverlay("settings");renderPhone(true);return true}});
function visDefaults(){return{sounds:true,vibration:true}}
P.vis=visDefaults();setOverlay("settings",false);
/* round P10.7g: suggest (Settings › The guide › Suggestions: visit, look, off) and rallyAlong (› Quiz along the tour: "" not chosen, Off
   until asked; stops; off) are words, not switches (SETTINGS_PREF_WORDS) */
/* arOff (round V1b): the visitor's own AR off, the AR panel's Use the wall's photo (world/ar-states.js); azuHome: where the visitor moved
   Azu ({portrait, landscape}: each {side, y}, world/guide-button.js) */
function prefsDefaults(){return{minimap:"auto",labels:true,pointers:true,life:true,suggest:"visit",rallyAlong:"",arOff:false,azuHome:null,azuTip:false}}
var SETTINGS_PREF_WORDS=["minimap","suggest","rallyAlong"];
P.prefs=prefsDefaults();
/* a visitor preference, read by its feature (Pointing, the world, Wall Life, the mini-map) */
function prefOf(k){return P.prefs[k]}
ed.addEventListener("click",function(e){var t=e.target;
  if(t.closest("[data-secreset]")){e.stopPropagation();D.card.sections=JSON.parse(SECTIONS0);scopeExpandAll();renderAll(true);show("main");return}
  if(t.closest("[data-contents-try]")){e.stopPropagation();goScreen("main",{stop:"full"});setOverlay("contents",true);renderPhone(false);return}},true);
/* the sheet at Full (as the Contents sheet) whose body scrolls; each group its label in the Label caps role (call 25 G23: it follows the
   look's small labels) and its control: an exclusive choice the segmented, the visitor's On / Off the switch. Other domains add their
   groups by NAMED SLOT, never by finding words in the sheet: settingsSlot.guide (after Sound and motion: the guide's voice, speed,
   captions, music, the mascot, tips, games: world/guide-button.js, guidance/present.js) and settingsSlot.help (Help and about's end:
   How to use the card). Unity: the Settings view's slot elements, each filled by its domain's view; two columns in one ScrollView on a
   tablet (W) */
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
// One area's heading: its icon and its name in the Label role (as The guide's own heading)
function settingsArea(icon,word,cls){return'<h3 class="varea '+cls+'">'+uiIcon(icon)+'<span>'+TXH(word)+'</span></h3>'}
// One row that opens something (Help and about): its words, a line, a chevron
function settingsLink(cls,word,line,act,attrs){return'<button type="button" class="vlink '+cls+'"'+(act?' data-vhelp="'+act+'"':"")+(attrs||"")+'><span><b>'+TXH(word)+'</b>'+(line?'<small>'+TXH(line)+'</small>':"")+'</span>'+uiIcon("chev")+'</button>'}
/* the screens Settings draws over: the main screen and You (the Lab's demo card has its own, phone/redraw.js) */
function settingsHost(){return ui.view==="main"||ui.view==="you"}
/* the panel over the sheet's own scrim at Full (round V3: the screen behind dimmed, one focal point; a tap on it closes, as its X), its
   head, then its areas in the author's order (App › 1.3.3 › Settings › Areas, round L2c: an item list over the screens'
   section registry, host settings; each area a sectionDef below, Downloads services/packs.js's) */
function settingsPanel(){return'<span class="ts-sheet__dim vset-dim" data-vset-close="dim" aria-hidden="true"></span><div class="'+compCls("sheet",["sized","full"])+' vset" role="dialog" aria-label="'+TXH("settings_title")+'">'+
   compHtml("sheet",{part:"head",title:TXT("settings_title"),trail:compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-vset-close="1"'})})+
   sectionsHtml("settings",D.app.settings.areas,{})+'</div>'}
/* each segment names its field: the profile's (data-prof: the same field the scope bar writes), the visitor's own (data-vis) or a preference (data-vpref) */
/* a profile field the study holds (services/study.js studyHeld: the lock, Adaptive Off) is drawn disabled */
function settingsGrp(title,cls,key,attr,items,cur){return settingsSeg(title,cls,attr,key,items,cur,attr==="prof"&&studyHeld(key))}
/* the one line why, under an area's heading while the study holds one of its profile fields (round V3) */
function settingsHeld(keys){return keys.some(studyHeld)?'<small class="vsub vheld">'+TXH("settings_held")+'</small>':""}
sectionDef("settings","visit",{name:"Your visit",line:"who is exploring, how long, the topics",draw:function(){var r=profileNow(),pr=P.profile,ints=pr.interests||[];
  var topics=wallInterests().length?settingsGroup(TXT("onb_interests"),"vint",compHtml("chipRow",{layout:"wrap",chips:wallInterests().map(function(l){return compHtml("chip",{label:L(l.name),on:ints.indexOf(l.id)>=0,attrs:' data-vint="'+l.id+'"'})})}))+'<small class="vsub">'+TXH("settings_int_line")+'</small>':"";
  return'<section class="vsec" data-varea="visit">'+settingsArea("pin","settings_a_visit","vvisit")+settingsHeld(["audience","length"])+
   settingsGrp(TXT("settings_aud"),"vaud","audience","prof",PROFILE_AUDIENCES.map(function(a){return[a,TXT("aud_"+a)]}),r.audience)+
   settingsGrp(TXT("settings_length"),"vlength","length","prof",PROFILE_LENGTHS.map(function(t){return[t,TXT("length_"+t)]}),r.length)+
   '<small class="vsub">'+esc(fmt(TXT("length_minutes"),fmtNum(vtLevelMins()[r.length]||1)))+'</small>'+topics+pipe("settingsSlot.visit","")+'</section>'}});
sectionDef("settings","look",{name:"Look and reading",line:"the style, light or dark, the text size, the language",fixed:"The text size is never hidden (accessibility).",draw:function(){
  var langs=(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l.code}),r=profileNow(),pr=P.profile,phone=TXT("mode_phone"),styles=themeOptions("style").map(function(o){return o.option});
  return'<section class="vsec" data-varea="look">'+settingsArea("eye","settings_a_look","vlook")+settingsHeld(["style","mode","text"])+
   settingsGrp(TXT("settings_style"),"vstyle","style","prof",styles.map(function(l){return[l,TXT("style_"+l)]}),r.style)+
   settingsGrp(TXT("settings_mode"),"vmode","mode","prof",[["phone",phone],["light",TXT("mode_light")],["dark",TXT("mode_dark")]],pr.mode)+
   settingsGrp(TXT("settings_text"),"vtext","text","prof",PROFILE_TEXTS.map(function(t){return[t,TXT("text_"+t)]}),pr.text)+
   (langs.length>1&&D.app.settings.language!==false?settingsGrp(TXT("language_switch"),"vlang","lang","vis",[["phone",phone]].concat(langs.map(function(l){return[l.code,l.name||l.code]})),pr.lang==="phone"?"phone":langNow().lang):"")+'</section>'}});
sectionDef("settings","wall",{name:"On the wall",line:"the mini-map, names, arrows, life on the tiles",on:"D.app.settings.wall",at:["Visitor may change On the wall","D.app.settings.wall","1.3.4","ap:main"],draw:function(){var R=P.prefs;
  return'<section class="vsec" data-varea="wall">'+settingsArea("map","settings_a_wall","vwall")+
     settingsGrp(TXT("settings_minimap"),"vminimap","minimap","vpref",[["auto",TXT("settings_minimap_auto")],["always",TXT("settings_minimap_always")],["off",TXT("settings_off")]],R.minimap)+'<small class="vsub">'+TXH("settings_minimap_line")+'</small>'+
     settingsSwitch(TXT("settings_labels"),"vlabels","vpref","labels",R.labels)+settingsSwitch(TXT("settings_pointers"),"vpointers","vpref","pointers",R.pointers)+settingsSwitch(TXT("settings_life"),"vlife","vpref","life",R.life)+pipe("settingsSlot.wall","")+'</section>'}});
sectionDef("settings","sound",{name:"Sound and motion",line:"Sounds, Vibration, the place's sound, Reduce motion",fixed:"Reduce motion is never hidden (accessibility).",draw:function(){var pr=P.profile,AS=D.app.settings,phone=TXT("mode_phone");
  return'<section class="vsec" data-varea="sound">'+settingsArea("sound","settings_a_sound","vsound")+
   /* round P10.8: the Sounds switch shows when the app's UI sounds are on, or the wall plays sounds of its own (settings.sounds: the sound walk) */
   (AS.sound!==false&&(D.app.cues.sound||pipe("settings.sounds",false))?settingsSwitch(TXT("settings_sounds"),"vsounds","vis","sounds",P.vis.sounds!==false):"")+
   (AS.sound!==false&&D.app.cues.haptics?settingsSwitch(TXT("settings_vibration"),"vvibration","vis","vibration",P.vis.vibration!==false):"")+pipe("settings.soundRows","")+
   settingsGrp(TXT("settings_reduce"),"vreduce","motion","prof",[["phone",phone],["reduced",TXT("reduce_on")]],pr.motion)+'<small class="vsub vreduce-line">'+TXH("settings_reduce_line")+'</small>'+'</section>'}});
/* the guide's area: its domains' slot (settingsSlot.guide: world/guide-button.js, guidance/present.js, world/tour-asks.js) */
sectionDef("settings","guide",{name:"The guide",line:"its voice, speed, captions, music, the mascot, tips and games",draw:function(){return pipe("settingsSlot.guide","")}});
sectionDef("settings","help",{name:"Help and about",line:"the welcome again, privacy, about, how to use the card",on:"D.app.settings.help",at:["Help and about in Settings","D.app.settings.help","1.3.3","set:help"],draw:function(){
  return'<section class="vsec" data-varea="help">'+settingsArea("info","settings_a_help","vhelp")+settingsLink("vwelcome","settings_welcome","settings_welcome_line","welcome")+
     settingsLink("vprivacy","settings_privacy","settings_privacy_line","privacy")+settingsLink("vabout","settings_about","settings_about_line","credits")+pipe("settingsSlot.help","")+'</section>'}});
/* the self-test's signature: Settings as drawn for the bar's options (its areas, in order) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.settings\.areas/))return;cx.setareas=sectionsOf("settings",D.app.settings.areas,{}).join()});
on("modelSig.sig",function(s,cx){return s+(cx.setareas||"")});
/* the panel over the phone (round L-dup: its one home, its drawing, its place and its taps): drawn again at every redraw while open over
   Main AR, You or the demo card, its scroll kept (a tap on one of its choices redraws the phone: the sheet stays where the visitor is) */
on("renderPhone.after",function(){var vs=ph.querySelector(".vset"),top=vs?vs.scrollTop:0;[".vset",".vset-dim"].forEach(function(k){var o=ph.querySelector(k);if(o)o.remove()});
  if((settingsHost()||ui.view==="democard")&&overlayOn("settings")){ph.insertAdjacentHTML("beforeend",settingsPanel());var nv=ph.querySelector(".vset");if(nv&&top)nv.scrollTop=top}});
/* close (its ✕ and the dim); the visitor's own (data-vis: sounds, vibration, ambience, the language) and the profile's (data-prof: the same
   P.profile field as the scope bar, setProfile, core/profile.js) */
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest("[data-vset-close]")){e.stopPropagation();setOverlay("settings",false);renderPhone(true);return}
  if(!t.closest(".vset"))return;
  var vo=t.closest("[data-vis]");if(vo){e.stopPropagation();var p=vo.dataset.vis.split("|");if(p[0]==="lang"){setProfile("lang",p[1],"settings");renderAll(true);return}if(p[0]==="sounds"||p[0]==="vibration"||p[0]==="ambience")P.vis[p[0]]=p[1]==="true";emit("profileChanged",p[0]);renderAll(true);return}
  var pf=t.closest("[data-prof]");if(pf){e.stopPropagation();if(pf.disabled)return;var q=pf.dataset.prof.split("|");setProfile(q[0],q[1],"settings");renderAll(true);return}},true);
/* the visitor's own preferences and topics: P, never D (no Undo step); See the welcome again: the first pages again */
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".vset"))return;
  var pf=t.closest("[data-vpref]");if(pf){e.stopPropagation();var q=pf.dataset.vpref.split("|"),k=q[0];P.prefs[k]=SETTINGS_PREF_WORDS.indexOf(k)>=0?q[1]:q[1]==="true";emit("profileChanged","prefs");renderAll(true);return}
  var it=t.closest("[data-vint]");if(it){e.stopPropagation();var id=it.dataset.vint,a=(P.profile.interests||[]).slice(),i=a.indexOf(id);if(i>=0)a.splice(i,1);else a.push(id);setProfile("interests",a,"settings");renderAll(true);return}
  var hp=t.closest("[data-vhelp]");if(hp){e.stopPropagation();if(hp.dataset.vhelp==="welcome"){setOverlay("settings",false);onbAgain()}else emit("settings.help",hp.dataset.vhelp)}},true);
