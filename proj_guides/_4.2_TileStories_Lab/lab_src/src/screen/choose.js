/* Onboarding's Choose page (merge P4.3, call 14: "Choose is one page, one question per page an option"; SCREENS_MAP §1.8; from the
   frozen World Lab's 34_profiles.js onboardingScreen): the first pages' second page (Hello › Choose › the camera › the wall), the run
   and its rules the guidance's (guidance/service.js: first launch only, Skip, the progress). B's Who's exploring is its "who" question:
   ONE set of pages, defined once (the First pages' item pg_choose, guidance/catalog.js). Its questions, each the visitor's pick of the
   same P.profile field the scope bar and Settings write (setProfile, src "settings": a pick moves the scope bar's options):
   - the style (Pick a look: Premium · Playful, the page restyles as it is picked), App › 1.3 › Onboarding › Ask the style;
   - who is exploring (Expert · Fun), asked here when App › 1.1's Where to ask is At the app's start;
   - how long (Quick · Normal · Deep, with their minutes), Ask how long;
   - interests (the wall's Topics as chips, optional), Ask interests.
   Their order and On / Off: App › 1.3.2 › Onboarding › Questions (round L2c), an item list over the screens' section registry (host
   onboarding: each question a sectionDef here, Who's exploring audiences.js's); each still asked only where its Where to ask says. Over
   them the quick icons (Quick icons: an item list of the app's actions, Light or dark, the language, the text size: each one tap, the
   phone's own setting by default). One page (the default) or one question per page (Layout); a page holding only Who's exploring is its
   own screen (audiences.js onbShow).
   Unity: UI/Screen/Onboarding (one UXML page per question, or one ScrollView). */
/* round P10.7g (call 145 a, _4.7 §6.7): How long and interests have Where to ask (At the start · In the tour, the default · Never): In the
   tour, How long is the first route's panel (world/time-panel.js) and interests an in-tour ask (world/tour-asks.js); Choose asks only the look */
D.app.onboarding={askAudience:"card",askStyle:true,askLength:"tour",askInterests:"tour",layout:"one",
  questions:[{section:"style"},{section:"aud"},{section:"length"},{section:"interests"}],
  quickIcons:[{action:"mode",icon:"sun",word:"settings_mode"},{action:"language",icon:"chat",word:"language_switch"},{action:"text_size",icon:"lines",word:"settings_text"}]};
/* the start's Depth lines (round P10.7t): Azu's word on the picked level, Fun and Expert, registered for the voice */
["depth_pick_quick","depth_pick_classic","depth_pick_deep"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
on("voice.lines",function(R){R.auds(function(a){var who=AUDN[a]||a;PROFILE_LENGTHS.forEach(function(t){R.add("screen/choose","Choose · the Depth · "+LENGTH_NAMES[t]+" picked ("+who+")",TXT("depth_pick_"+t))})})});
/* the questions Choose asks now, in the author's order (all: the Editor's plan, whether or not the visitor answered Who's exploring) */
function chooseQs(all){return sectionsOf("onboarding",D.app.onboarding.questions,{all:!!all})}
/* the run's entries for Choose: one page, or one per question (pg_choose:<question>) */
function chooseRun(all){var q=chooseQs(all);if(!q.length)return[];return D.app.onboarding.layout==="each"&&q.length>1?q.map(function(k){return"pg_choose:"+k}):["pg_choose"]}
/* the quick icons (round L2c): actions of the app's one registry, each one tap; its words carry the state now (label) */
function chooseRepaint(){renderAll(true);if(G.gd.pages)gdPagePaint(false)}
actionDef("mode",{name:"Light or dark (one tap: the other)",icon:"sun",word:"settings_mode",scopes:["app"],label:function(){return TXT(profileNow().mode==="dark"?"mode_dark":"mode_light")},
  run:function(){setProfile("mode",profileNow().mode==="dark"?"light":"dark","settings");chooseRepaint();return true}});
actionDef("language",{name:"The language (one tap: the next)",icon:"chat",word:"language_switch",scopes:["app"],offers:function(){return langCodes().length>1},label:function(){return langNow().lang.toUpperCase()},
  run:function(){var ls=langCodes();setProfile("lang",ls[(ls.indexOf(langNow().lang)+1)%ls.length],"settings");chooseRepaint();return true}});
actionDef("text_size",{name:"The text size (one tap: the next)",icon:"lines",word:"settings_text",scopes:["app"],label:function(){var t=P.profile.text;return TXT("text_"+(t==="phone"?"m":t))},
  run:function(){var t=P.profile.text;setProfile("text",PROFILE_TEXTS[(PROFILE_TEXTS.indexOf(t)+1)%PROFILE_TEXTS.length],"settings");chooseRepaint();return true}});
function chooseQuickItems(){return(D.app.onboarding.quickIcons||[]).filter(function(it){var a=ACTION[it.action];return it.on!==false&&a&&(!a.offers||a.offers({}))})}
function chooseQuick(){var its=chooseQuickItems();if(!its.length)return"";
  return'<div class="chs-quick" role="group" aria-label="'+TXH("onb_quick")+'">'+its.map(function(it){var a=ACTION[it.action];
    return compHtml("chip",{kind:"suggestion",icon:it.icon||a.icon,label:a.label?a.label():TXT(it.word||a.word),attrs:' data-chsact="'+esc(it.action)+'" aria-label="'+esc(TXT(it.word||a.word))+'"'})}).join("")+'</div>'}
/* one question's section */
function chooseQ(k){var R=SECTION.onboarding[k];return R?R.draw():""}
/* each question a section of the onboarding host (Who's exploring: audiences.js registers it) */
function chooseSec(k,word,html,opt){return'<section class="chs-q" data-chsq="'+k+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+(opt?' <small>'+TXH("onb_optional")+'</small>':"")+'</b>'+html+'</section>'}
/* the questions as sections of the onboarding host: each draws its section, says when Choose asks it (offers: its Where to ask), and
   holds its own Editor rows (App › 1.3.2 › Onboarding › Questions, each item in place) */
var CHS_ROW_WHERE=function(k,h){return row("Where to ask",pseg("D.app.onboarding."+k,ASK_WHERE.map(function(x){return x[0]}),ASK_WHERE.map(function(x){return x[1]})),h)};
sectionDef("onboarding","style",{name:"Pick a look",line:"Premium or Playful, the page restyling as it is picked",on:"D.app.onboarding.askStyle",draw:function(){var r=profileNow();var st=themeOptions("style").map(function(o){return o.option});return chooseSec("style","onb_style",compHtml("choice",{layout:"grid",items:st.map(function(s){return{text:TXT("style_"+s),line:TXT("onb_style_"+s),icon:s==="playful"?"sparkle":"spark",attrs:' data-chs="style|'+s+'"'}}),sel:st.indexOf(r.style)}))}});
  // round P10.7t (call 147 a): the visit's length is the experience's Depth, each level with its real time (the wall tour's), and Azu's word
  // on the one picked (what it means: the best of each place, more always one tap away)
sectionDef("onboarding","length",{name:"How long",line:"Quick, Normal or Deep, with their minutes",offers:function(){return D.app.onboarding.askLength==="start"},
  rows:function(){return CHS_ROW_WHERE("askLength","In the tour (the default, call 145 a): asked at the first route's panel (How long shall we take?), Normal until then. At the start: here in Choose. Never: the default stands (Settings › Your visit has it).")},
  draw:function(){var r=profileNow();var mins=vtLevelMins();return chooseSec("length","onb_length",compHtml("choice",{layout:"grid",items:PROFILE_LENGTHS.map(function(t){return{text:TXT("length_"+t),line:fmt(TXT("length_minutes"),fmtNum(mins[t])),attrs:' data-chs="length|'+t+'"'}}),sel:PROFILE_LENGTHS.indexOf(r.length)})+
    '<small class="chs-note chs-depth '+compCls("type",["caption"])+'" data-depthline="'+r.length+'">'+esc(TXT("depth_pick_"+r.length))+'</small>')}});
sectionDef("onboarding","interests",{name:"Interests",line:"Anything you love? The wall's interests as chips",offers:function(){return D.app.onboarding.askInterests==="start"&&wallInterests().length>0},
  rows:function(){return CHS_ROW_WHERE("askInterests","In the tour (the default): Azu asks once, at "+askById("interests").when+" (its words: Experiences › 6.0 › Azu's offers). At the start: here in Choose. Never: the visit's memory learns instead (Settings › Your visit has it).")},
  draw:function(){var pr=P.profile;var ints=pr.interests||[];return chooseSec("interests","onb_interests",compHtml("chipRow",{layout:"wrap",chips:wallInterests().map(function(l){return compHtml("chip",{label:L(l.name),on:ints.indexOf(l.id)>=0,attrs:' data-chs="int|'+l.id+'"'})})}),true)}});
/* Who's exploring's section (its Where to ask is the audiences' own, App › 1.1 and below: audiences.js) */
sectionDef("onboarding","aud",{name:"Who's exploring",line:"Expert or Fun, asked here when Where to ask is At the app's start",offers:function(c){return D.app.onboarding.askAudience==="start"&&(c&&c.all||!P.profile.asked)},
  at:["Where to ask: Who's exploring",null,"1.3.2","s8onb"],
  draw:function(){return chooseSec("aud","aud_title",audChoice(function(a){return' data-chs="audience|'+a+'"'},uiEntering("page"))+'<small class="chs-note '+compCls("type",["caption"])+'">'+TXH("onb_aud_note")+'</small>'+pipe("aud.extra",""));}});
/* the page: its head (the welcome, the quick icons), its questions, the note; the guidance's layer adds the dots, Let's go and Skip */
function chooseHtml(qs){var O=D.app.onboarding,one=qs.length>1||D.app.onboarding.layout!=="each";
  return'<div class="chs" data-qs="'+qs.join(",")+'"><div class="chs-head">'+(one||qs[0]==="style"?chooseQuick():"")+'<small class="'+compCls("type",["eyebrow"])+'">'+TXH("onb_eyebrow")+'</small><b class="'+compCls("type",["display"])+'">'+TXH(profileNow().style==="playful"?"onb_title_fun":"onb_title")+'</b></div>'+
    qs.map(chooseQ).join("")+'<small class="chs-foot '+compCls("type",["caption"])+'">'+TXH("onb_later")+'</small></div>'}
/* a pick: the same P.profile field as the scope bar and Settings; the page repaints in place (a style pick restyles it) */
ph.addEventListener("click",function(e){var qa=e.target.closest&&e.target.closest("[data-chsact]");if(qa&&G.gd.pages){e.stopPropagation();feedback("tap");doAction(qa.dataset.chsact,null,"the quick icons");gdLog("event","Choose: "+qa.dataset.chsact);return}
  var b=e.target.closest&&e.target.closest("[data-chs]");if(!b||!G.gd.pages)return;e.stopPropagation();var q=b.dataset.chs.split("|"),k=q[0],v=q[1];feedback("tap");
  if(k==="int"){var a=(P.profile.interests||[]).slice(),i=a.indexOf(v);if(i>=0)a.splice(i,1);else a.push(v);setProfile("interests",a,"settings")}
  else{if(k==="audience")P.profile.asked=true;setProfile(k,v,"settings")}
  gdLog("event","Choose: "+k+" "+v);renderAll(true);gdPagePaint(false);
  // call 153 d: Azu says the picked Depth's line aloud (its recorded line in the visitor's voice set), the words under the choice
  if(k==="length")say(TXT("depth_pick_"+v),function(){},function(){},{owner:"screen/choose"})},true);
/* Let's go on a page that asked Who's exploring: the audience is answered (the default stands when the visitor picked none) */
function chooseDone(n){if(n&&n.it&&n.it.page==="choose"&&(n.q?n.q==="aud":chooseQs().indexOf("aud")>=0))P.profile.asked=true}
/* the self-test's signature: Choose as drawn for the bar's options (its questions, its layout's run) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.onboarding\.(ask(Style|Length|Interests)|quick|layout|questions)/))return;cx.choose=chooseRun(true).join()+chooseHtml(chooseQs(true))});
on("modelSig.sig",function(s,cx){return s+(cx.choose||"")});
