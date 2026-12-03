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
/* round L3g (the entry rethought): Choose is two pages by default, each one purpose: the look (the style, light or dark, the text size,
   with a live preview: the page restyles as it is picked) and the visit (who's exploring, the language; How long and interests when their
   Where to ask is At the start). Each question's page is its section's own (page: look | visit). Who's exploring is asked here (the
   developer's structure, 2026-12-03); the language also sits on every entry page's top chip */
D.app.onboarding={askAudience:"start",askStyle:true,askMode:true,askText:true,askLang:true,askLength:"tour",askInterests:"tour",layout:"two",
  questions:[{section:"style"},{section:"mode"},{section:"text"},{section:"aud"},{section:"lang"},{section:"length"},{section:"interests"}],
  quickIcons:[{action:"mode",icon:"sun",word:"settings_mode"},{action:"text_size",icon:"lines",word:"settings_text"}]};
/* the pages of the two-page layout, in order, and a question's page */
var CHS_PAGES=["look","visit"];
function chsPageOf(k){var R=SECTION.onboarding[k];return R&&R.page||"visit"}
function chsOnPage(qs,pg){return qs.filter(function(k){return chsPageOf(k)===pg})}
/* the start's Depth lines (round P10.7t): Azu's word on the picked level, Fun and Expert, registered for the voice */
["depth_pick_quick","depth_pick_classic","depth_pick_deep"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
on("voice.lines",function(R){R.auds(function(a){var who=AUDN[a]||a;PROFILE_LENGTHS.forEach(function(t){R.add("screen/choose","Choose · the Depth · "+LENGTH_NAMES[t]+" picked ("+who+")",TXT("depth_pick_"+t))})})});
/* the questions Choose asks now, in the author's order (all: the Editor's plan, whether or not the visitor answered Who's exploring) */
function chooseQs(all){return sectionsOf("onboarding",D.app.onboarding.questions,{all:!!all})}
/* the run's entries for Choose: one page, or one per question (pg_choose:<question>) */
function chooseRun(all){var q=chooseQs(all),lay=D.app.onboarding.layout;if(!q.length)return[];if(lay==="each"&&q.length>1)return q.map(function(k){return"pg_choose:"+k});
  /* two pages (the default): one entry a page that asks something now ("pg_choose:@look"); a single page left is the one page */
  if(lay==="two"){var pg=CHS_PAGES.filter(function(x){return chsOnPage(q,x).length});if(pg.length>1)return pg.map(function(x){return"pg_choose:@"+x})}
  return["pg_choose"]}
/* the quick icons (round L2c): actions of the app's one registry, each one tap; its words carry the state now (label) */
function chooseRepaint(){renderAll(true);if(G.gd.pages)gdPagePaint(false)}
actionDef("mode",{name:"Light or dark (one tap: the other)",icon:"sun",word:"settings_mode",scopes:["app"],label:function(){return TXT(profileNow().mode==="dark"?"mode_dark":"mode_light")},
  run:function(){setProfile("mode",profileNow().mode==="dark"?"light":"dark","settings");chooseRepaint();return true}});
actionDef("language",{name:"The language (one tap: the next)",icon:"chat",word:"language_switch",scopes:["app"],offers:function(){return langCodes().length>1},label:function(){return langNow().lang.toUpperCase()},
  run:function(){var ls=langCodes();setProfile("lang",ls[(ls.indexOf(langNow().lang)+1)%ls.length],"settings");chooseRepaint();return true}});
actionDef("text_size",{name:"The text size (one tap: the next)",icon:"lines",word:"settings_text",scopes:["app"],label:function(){var t=P.profile.text;return TXT("text_"+(t==="phone"?"m":t))},
  run:function(){var t=P.profile.text;setProfile("text",PROFILE_TEXTS[(PROFILE_TEXTS.indexOf(t)+1)%PROFILE_TEXTS.length],"settings");chooseRepaint();return true}});
/* round L3g: a quick icon whose question is on the page is not drawn twice (the language: the top chip of every entry page) */
var CHS_QUICK_Q={mode:"mode",text_size:"text",language:"lang"};
function chooseQuickItems(qs){return(D.app.onboarding.quickIcons||[]).filter(function(it){var a=ACTION[it.action];return it.on!==false&&a&&(!a.offers||a.offers({}))&&it.action!=="language"&&!(qs&&qs.indexOf(CHS_QUICK_Q[it.action])>=0)})}
function chooseQuick(qs){var its=chooseQuickItems(qs);if(!its.length)return"";
  return'<div class="chs-quick" role="group" aria-label="'+TXH("onb_quick")+'">'+its.map(function(it){var a=ACTION[it.action];
    return compHtml("chip",{kind:"suggestion",icon:it.icon||a.icon,label:a.label?a.label():TXT(it.word||a.word),attrs:' data-chsact="'+esc(it.action)+'" aria-label="'+esc(TXT(it.word||a.word))+'"'})}).join("")+'</div>'}
/* one question's section */
function chooseQ(k){var R=SECTION.onboarding[k];return R?R.draw():""}
/* each question a section of the onboarding host (Who's exploring: audiences.js registers it) */
function chooseSec(k,word,html,opt){return'<section class="chs-q" data-chsq="'+k+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+(opt?' <small>'+TXH("onb_optional")+'</small>':"")+'</b>'+html+'</section>'}
/* the questions as sections of the onboarding host: each draws its section, says when Choose asks it (offers: its Where to ask), and
   holds its own Editor rows (App › 1.3.2 › Onboarding › Questions, each item in place) */
var CHS_ROW_WHERE=function(k,h){return row("Where to ask",pseg("D.app.onboarding."+k,ASK_WHERE.map(function(x){return x[0]}),ASK_WHERE.map(function(x){return x[1]})),h)};
sectionDef("onboarding","style",{name:"Pick a look",line:"Premium or Playful, the page restyling as it is picked",page:"look",on:"D.app.onboarding.askStyle",draw:function(){var r=profileNow();var st=themeOptions("style").map(function(o){return o.option});return chooseSec("style","onb_style",compHtml("choice",{layout:"grid",items:st.map(function(s){return{text:TXT("style_"+s),line:TXT("onb_style_"+s),icon:s==="playful"?"sparkle":"spark",attrs:' data-chs="style|'+s+'"'}}),sel:st.indexOf(r.style)}))}});
  // round P10.7t (call 147 a): the visit's length is the experience's Depth, each level with its real time (the wall tour's), and Azu's word
  // on the one picked (what it means: the best of each place, more always one tap away)
sectionDef("onboarding","length",{name:"How long",line:"Quick, Normal or Deep, with their minutes",page:"visit",offers:function(){return D.app.onboarding.askLength==="start"},
  rows:function(){return CHS_ROW_WHERE("askLength","In the tour (the default, call 145 a): asked at the first route's panel (How long shall we take?), Normal until then. At the start: here in Choose. Never: the default stands (Settings › Your visit has it).")},
  draw:function(){var r=profileNow();var mins=vtLevelMins();return chooseSec("length","onb_length",compHtml("choice",{layout:"grid",items:PROFILE_LENGTHS.map(function(t){return{text:TXT("length_"+t),line:fmt(TXT("length_minutes"),fmtNum(mins[t])),attrs:' data-chs="length|'+t+'"'}}),sel:PROFILE_LENGTHS.indexOf(r.length)})+
    '<small class="chs-note chs-depth '+compCls("type",["caption"])+'" data-depthline="'+r.length+'">'+esc(TXT("depth_pick_"+r.length))+'</small>')}});
sectionDef("onboarding","interests",{name:"Interests",line:"Anything you love? The wall's interests as chips",page:"visit",offers:function(){return D.app.onboarding.askInterests==="start"&&wallInterests().length>0},
  rows:function(){return CHS_ROW_WHERE("askInterests","In the tour (the default): Azu asks once, at "+askById("interests").when+" (its words: Experiences › 6.0 › Azu's offers). At the start: here in Choose. Never: the visit's memory learns instead (Settings › Your visit has it).")},
  draw:function(){var pr=P.profile;var ints=pr.interests||[];return chooseSec("interests","onb_interests",compHtml("chipRow",{layout:"wrap",chips:wallInterests().map(function(l){return compHtml("chip",{label:L(l.name),on:ints.indexOf(l.id)>=0,attrs:' data-chs="int|'+l.id+'"'})})}),true)}});
/* Who's exploring's section (its Where to ask is the audiences' own, App › 1.1 and below: audiences.js) */
sectionDef("onboarding","aud",{name:"Who's exploring",line:"Expert or Fun, asked here when Where to ask is At the app's start",page:"visit",offers:function(c){return D.app.onboarding.askAudience==="start"&&(c&&c.all||!P.profile.asked)},
  at:["Where to ask: Who's exploring",null,"1.3.2","s8onb"],
  draw:function(){return chooseSec("aud","aud_title",audChoice(function(a){return' data-chs="audience|'+a+'"'},uiEntering("page"))+'<small class="chs-note '+compCls("type",["caption"])+'">'+TXH("onb_aud_note")+'</small>'+pipe("aud.extra",""));}});
/* round L3g: the look page's questions (each segmented: one tap, the effect at once), and the visit page's language */
sectionDef("onboarding","mode",{name:"Light or dark",line:"Light or Dark, the page changing as it is picked (the phone's own until then)",page:"look",on:"D.app.onboarding.askMode",
  draw:function(){var m=themeMode();return chooseSec("mode","onb_mode",compHtml("segmented",{items:[TXT("mode_light"),TXT("mode_dark")],cur:m==="dark"?1:0,label:TXT("onb_mode"),attrs:[' data-chs="mode|light"',' data-chs="mode|dark"']}))}});
var CHS_TEXTS=["s","m","l","xl"];
sectionDef("onboarding","text",{name:"Text size",line:"S, M, L or XL, every word on the page at that size at once",page:"look",on:"D.app.onboarding.askText",
  draw:function(){var t=P.profile.text==="phone"?"m":P.profile.text;return chooseSec("text","onb_text",compHtml("segmented",{items:CHS_TEXTS.map(function(x){return TXT("text_"+x)}),cur:CHS_TEXTS.indexOf(t),label:TXT("onb_text"),attrs:CHS_TEXTS.map(function(x){return' data-chs="text|'+x+'"'})}))}});
sectionDef("onboarding","lang",{name:"Language",line:"The app's language (and the guide's voice), when the wall has more than one",page:"visit",on:"D.app.onboarding.askLang",offers:function(){return langCodes().length>1},
  draw:function(){var ls=langCodes();return chooseSec("lang","onb_lang",compHtml("segmented",{items:ls.map(function(l){return langName(l)}),cur:ls.indexOf(langNow().lang),label:TXT("onb_lang"),attrs:ls.map(function(l){return' data-chs="lang|'+l+'"'})})+
    '<small class="chs-note '+compCls("type",["caption"])+'">'+TXH("onb_lang_l")+'</small>')}});
/* the look page's live preview (round L3g): a band of the wall with one of its markers and a place's words, drawn in the look, the mode
   and the text size just picked (the camera's demo's band: guidance/present.js gdCamDemoPick). Unity: a small EntryPreview element (an
   Image with a uv rect, one marker view, a label) on the theme's variables (Native) */
function choosePreview(){var d=typeof gdCamDemoPick==="function"?gdCamDemoPick():null;if(!d)return"";var o=d.ms[1]||d.ms[0];
  return'<div class="chs-pv" aria-hidden="true"><span class="chs-pv__pic" style="background-image:url('+startPicUrl()+');background-size:'+d.size+';background-position:'+d.pos+'"></span>'+
    '<span class="gdpg-view__mk chs-pv__mk" data-cdmk="'+esc(o.m.id)+'" style="left:'+o.x.toFixed(1)+'%;top:'+o.y.toFixed(1)+'%"><canvas></canvas></span>'+
    '<span class="chs-pv__card"><b class="chs-pv__t">'+esc(L(o.m.name))+'</b><span class="chs-pv__l">'+TXH("onb_sample_l")+'</span></span></div>'}
/* the page: its head (the look page: the welcome, its title and the preview; the visit page and one page: its title), the quick icons
   when their questions are not on it, its questions, the note on the last page; the guidance's layer adds the dots, Let's go and Skip */
function chooseHtml(qs,pg){var look=pg==="look",last=pg!=="look";
  var head=look?'<small class="'+compCls("type",["eyebrow"])+'">'+TXH("onb_eyebrow")+'</small><b class="'+compCls("type",["display"])+'">'+TXH("onb_look_t")+'</b><span class="chs-lede '+compCls("type",["caption"])+'">'+TXH("onb_look_l")+'</span>'+choosePreview():
    (pg?"":'<small class="'+compCls("type",["eyebrow"])+'">'+TXH("onb_eyebrow")+'</small>')+'<b class="'+compCls("type",["display"])+'">'+TXH("onb_title")+'</b>';
  return'<div class="chs'+(pg?" chs--"+pg:"")+'" data-qs="'+qs.join(",")+'"><div class="chs-head">'+chooseQuick(pg?chooseQs():qs)+head+'</div>'+
    qs.map(chooseQ).join("")+(last?'<small class="chs-foot '+compCls("type",["caption"])+'">'+TXH("onb_later")+'</small>':"")+'</div>'}
/* a pick: the same P.profile field as the scope bar and Settings; the page repaints in place (a style pick restyles it) */
ph.addEventListener("click",function(e){var qa=e.target.closest&&e.target.closest("[data-chsact]");if(qa&&G.gd.pages){e.stopPropagation();feedback("tap");doAction(qa.dataset.chsact,null,"the quick icons");gdLog("event","Choose: "+qa.dataset.chsact);return}
  var b=e.target.closest&&e.target.closest("[data-chs]");if(!b||!G.gd.pages)return;e.stopPropagation();var q=b.dataset.chs.split("|"),k=q[0],v=q[1];feedback("tap");
  if(k==="int"){var a=(P.profile.interests||[]).slice(),i=a.indexOf(v);if(i>=0)a.splice(i,1);else a.push(v);setProfile("interests",a,"settings")}
  else{if(k==="audience")P.profile.asked=true;setProfile(k,v,"settings")}
  gdLog("event","Choose: "+k+" "+v);renderAll(true);gdPagePaint(false);
  // call 153 d: Azu says the picked Depth's line aloud (its recorded line in the visitor's voice set), the words under the choice
  if(k==="length")say(TXT("depth_pick_"+v),function(){},function(){},{owner:"screen/choose"})},true);
/* Let's go on a page that asked Who's exploring: the audience is answered (the default stands when the visitor picked none) */
function chooseDone(n){if(!n||!n.it||n.it.page!=="choose")return;var qs=n.q?(n.q.charAt(0)==="@"?chsOnPage(chooseQs(),n.q.slice(1)):[n.q]):chooseQs();if(qs.indexOf("aud")>=0)P.profile.asked=true}
/* a child's visit (round L3h): the guardian's and the child's yes preselect Playful (the look page) and Fun (the visit page); nothing
   locked, an adult's yes keeps the app's defaults. Unity: ConsentRule's ChildPath sets the entry's profile defaults before ChooseView */
on("fb.consent",function(v){if(v!=="yes"||P.fb.who!=="guardian + assent")return;setProfile("style","playful","settings");setProfile("audience","fun","settings");
  if(typeof gdLog==="function")gdLog("event","a child's visit: Playful and Fun preselected");renderAll(true);if(G.gd.pages)gdPagePaint(false)});
/* the self-test's signature: Choose as drawn for the bar's options (its questions, its layout's run) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.onboarding\.(ask(Style|Mode|Text|Lang|Length|Interests)|quick|layout|questions)/))return;var q=chooseQs(true);cx.choose=chooseRun(true).join()+chooseHtml(q)+CHS_PAGES.map(function(x){return chooseHtml(chsOnPage(q,x),x)}).join("")});
on("modelSig.sig",function(s,cx){return s+(cx.choose||"")});
