/* The visitor's state as save slices, and the one Forget (New visitor).
   One table of every P key and browser store.
   Unity: Services' SaveSliceRegistry (slice id, version, migrate, clear), one file per slice in persistentDataPath (_6.0 §3's table);
   each domain's Host registers its slice and declares its keys. The Lab keeps P in memory and two browser stores (the saved places).
   - SAVE_SLICES: {id, owner (the Unity domain), module (where its keys are born), keys (P paths), stores (browser storage prefixes),
     session (ui keys this visit holds: the Lab keeps the card's answers in memory, Unity's CardLocalState saves them), forget ("clear" or
     "keep": packs are kept, a download is never deleted), reset (each key back as a new visitor has it), parts (named partial clears)}.
   - SESSION_STATE: the visit's own memory, never saved (P.suggest); a new visitor starts a new visit, so Forget clears it too.
   - LAB_STORES: the browser keys only the Lab's tools keep (never the visitor's), each with its reason.
   - forgetVisitor(): every slice but packs, the session memory, both saved-place stores, a new anonymous id with consent asked again.
     One function: Settings › Help and about › New visitor (the visitor), the Editor's Forget (Detail Card › Test) and the console's
     forget scene. forgetPart(slice, part): a named partial clear (guidance's "tips": Show me tips and questions again).
   check_structure.js reads keys, stores and LAB_STORES from this file's code: a P key or a localStorage key no slice declares fails the
   build (STATE_MAP.md's P rows name their slice). */
var SAVE_SLICES=[
  {id:"profile",owner:"Services",module:"core/profile.js",keys:["P.profile"],forget:"clear",reset:function(){profileForget()}},
  {id:"prefs",owner:"Services",module:"phone/settings.js",keys:["P.prefs","P.vis","P.gdVisitor.prefs"],forget:"clear",reset:function(){P.prefs=prefsDefaults();P.vis=visDefaults()}},
  {id:"consent",owner:"Services",module:"feedback/feedback.js",keys:["P.fb"],forget:"clear",reset:function(){P.fb={consent:null,who:"",id:fbAnonId(),session:"",variant:{},asked:{},open:{}}}},
  {id:"packs",owner:"Services",module:"services/packs.js",keys:["P.packs"],forget:"keep"},
  {id:"study",owner:"Services",module:"services/study.js",keys:[],stores:["tilestories.session."],forget:"keep",why:"the study's session files: they leave with Export sessions and are erased by id on request (M13), never by New visitor"},
  {id:"card",owner:"Card",module:"card/blocks.js",keys:["P.storyRead","P.lens"],session:["ui.kq","ui.chosen"],forget:"clear",reset:function(){P.storyRead={};P.lens="";ui.kq={};ui.chosen={}}},
  {id:"guide",owner:"Guide",module:"guide/saved-place.js",keys:["P.guide","P.introSeen","P.asksDone"],stores:["tilestories.tourPlace."],forget:"clear",
    reset:function(){P.guide={};P.introSeen=false;P.asksDone={};sliceDropStore("tilestories.tourPlace.",function(k){return k.indexOf("route:")!==0})}},
  {id:"guidance",owner:"Guide",module:"guidance/service.js",keys:["P.gdVisitor"],forget:"clear",reset:function(){gdResetVisitor()},
    parts:{tips:function(){gdTipsAgain();emit("gd.tipsAgain")}}},
  {id:"stories",owner:"Stories",module:"world/story-shelf.js",keys:["P.stories"],forget:"clear",reset:function(){P.stories=null}},
  {id:"geo",owner:"Geo",module:"world/geo-way.js",keys:["P.cityLater"],forget:"clear",reset:function(){P.cityLater=[]}},
  {id:"routes",owner:"Routes",module:"world/route-mine.js",keys:["P.favourites","P.myRoute","P.routeTime"],stores:["tilestories.routePlace."],forget:"clear",
    reset:function(){P.favourites=[];P.myRoute={order:"plan",ids:[],roles:{}};P.routeTime={};sliceDropStore("tilestories.routePlace.",function(k){return k.indexOf("route:")===0})}},
  {id:"find",owner:"Find",module:"world/find.js",keys:["P.findRecent"],forget:"clear",reset:function(){P.findRecent=[]}},
  {id:"album",owner:"Album",module:"screen/album.js",keys:["P.found"],forget:"clear",reset:function(){P.found=[]}}];
var SESSION_STATE=[{key:"P.suggest",module:"world/suggest-moments.js",why:"the visit's memory: signals, dismissed, offered; never saved by design",reset:function(){P.suggest=sgMemNew()}}];
var LAB_STORES=[
  {key:"lab.agentKeys",why:"this computer's provider keys for Ask (the Lab's engine panel); never the visitor's"},
  {key:"tsVoiceRatings",why:"the voice bench's ratings (Guide › Test), the developer's own"},
  {key:"tilestories.lab.",why:"the Lab column's width, the preview bar's fold (phone/lab-column.js labStore, phone/preview-bar.js), Edit as's and the Editor preferences' folds (editor/kit.js, editor/prefs.js) and Aim off the wall (world/camera.js)"}];
/* one browser store's keys dropped by prefix, and its in-memory twin (G.svMem: the storage blocked) by the test given */
function sliceDropStore(prefix,memTest){Object.keys(G.svMem||{}).forEach(function(k){if(memTest(k))delete G.svMem[k]});var s=typeof svStore==="function"?svStore():null;if(!s)return;
  try{var ks=[];for(var i=0;i<s.length;i++){var k=s.key(i);if(k&&k.indexOf(prefix)===0)ks.push(k)}ks.forEach(function(k){s.removeItem(k)})}catch(e){}}
function sliceOf(id){return SAVE_SLICES.filter(function(s){return s.id===id})[0]||null}
/* New visitor: every slice but the kept ones, the visit's memory, a new id and consent asked again; one event, then the phone redrawn */
function forgetVisitor(){var done=[];studyEnd("new visitor");SAVE_SLICES.forEach(function(s){if(s.forget==="clear"){s.reset();done.push(s.id)}});SESSION_STATE.forEach(function(x){x.reset()});
  emit("visitor.forgotten",done);renderAll(true);return done}
/* one named partial clear of a slice (guidance's tips) */
function forgetPart(id,part){var s=sliceOf(id),f=s&&s.parts&&s.parts[part];if(!f)return false;f();return true}
/* the Editor's Forget (Detail Card › Test › Saved answers): the same New visitor */
ed.addEventListener("click",function(e){var t=e.target;if(!t.closest("[data-forget]"))return;e.stopPropagation();forgetVisitor();t.textContent="Forgotten";setTimeout(function(){renderEditor()},900)},true);
/* Settings › Help and about › New visitor: the row, then one confirm in place (Start again · Cancel); Start again clears, then the app
   starts again as a first run (round V3: Start, the consent, the first pages: guidance/service.js gdLaunch; Unity AppStudy.NewVisitor,
   then the launch host) */
function newVisitorHtml(){if(ui.nvAsk)return'<div class="vgrp vnewvisitor vnv-ask" role="group" aria-label="'+TXH("settings_newvisitor")+'"><span><b>'+TXH("settings_newvisitor_ask")+'</b><small>'+TXH("settings_newvisitor_line")+'</small></span>'+
    compHtml("button",{label:TXT("settings_newvisitor_yes"),kind:"tonal",size:"s",attrs:' data-vnew="yes"'})+compHtml("button",{label:TXT("settings_newvisitor_no"),kind:"text",size:"s",attrs:' data-vnew="no"'})+'</div>';
  return'<button type="button" class="vlink vnewvisitor" data-vnew="ask"><span><b>'+TXH("settings_newvisitor")+'</b><small>'+TXH("settings_newvisitor_line")+'</small></span>'+uiIcon("chev")+'</button>'}
on("settingsSlot.help",function(h){return h+newVisitorHtml()});
on("screenChanged",function(d){if(d&&d.kind==="close"&&d.id==="settings")ui.nvAsk=false});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-vnew]");if(!t)return;e.stopPropagation();var v=t.dataset.vnew;
  if(v==="yes"){ui.nvAsk=false;forgetVisitor();gdLaunch("first");return}
  ui.nvAsk=v==="ask";renderPhone(true)},true);
/* the Editor: App › 1.3.3 › Help and about: the New visitor row (its demo opens the confirm) and what the app remembers, one line a slice */
on("appSetRow.help",function(h){return h+row("New visitor",'<button class="ubtn sm" type="button" data-nvtry="1">Show the confirm</button>',"Settings › Help and about: one confirm, then the visitor starts again: every saved slice but the downloads is cleared, a new anonymous id, consent asked again. The Editor's Forget (Detail Card › Test) does the same.")+
  fo("set:remembers",'What the app remembers <span class="sub">· one line a saved slice: what New visitor clears or keeps</span>',null,function(){return SAVE_SLICES.map(function(s){return rowRo("Remembers: "+s.id,s.keys.concat(s.stores||[]).join(", ")+(s.forget==="keep"?" · kept by New visitor":" · cleared by New visitor"),"Read only: the slice "+s.id+" ("+s.owner+"), declared in services/slices.js; Unity's SaveSliceRegistry registers the same.")}).join("")+
  rowRo("Remembers: this visit only","P.suggest · cleared by New visitor, never saved","Read only: the visit's memory, session only by design.")},3)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-nvtry]");if(!t)return;e.stopPropagation();ui.nvAsk=true;setOverlay("settings",true);renderPhone(true);
  var v=ph.querySelector(".vset"),g=v&&v.querySelector(".vnewvisitor");if(v&&g)v.scrollTop=Math.max(0,g.offsetTop-60)},true);
