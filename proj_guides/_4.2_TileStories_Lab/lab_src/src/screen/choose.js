/* Onboarding's Choose page (merge P4.3, call 14: "Choose is one page, one question per page an option"; SCREENS_MAP §1.8; from the
   frozen World Lab's 34_profiles.js onboardingScreen): the first pages' second page (Hello › Choose › the camera › the wall), the run
   and its rules the guidance's (guidance/service.js: first launch only, Skip, the progress). B's Who's exploring is its "who" question:
   ONE set of pages, defined once (the First pages' item pg_choose, guidance/catalog.js). Its questions, each the visitor's pick of the
   same P.profile field the scope bar and Settings write (setProfile, src "settings": a pick moves the scope bar's options):
   - the style (Pick a look: Premium · Playful, the page restyles as it is picked), App › 1.3 › Onboarding › Ask the style;
   - who is exploring (Expert · Fun), asked here when App › 1.1's Where to ask is At the app's start;
   - how long (Quick · Normal · Deep, with their minutes), Ask how long;
   - interests (the wall's Topics as chips, optional), Ask interests.
   Over them the quick icons (Light or dark, the language, the text size: each one tap, the phone's own setting by default). One page
   (the default) or one question per page (Layout); a page holding only Who's exploring is its own screen (audiences.js onbShow).
   Unity: UI/Screen/Onboarding (one UXML page per question, or one ScrollView). */
/* round P10.7g (call 145 a, _4.7 §6.7): How long and interests have Where to ask (At the start · In the tour, the default · Never): In the
   tour, How long is the first route's panel (world/time-panel.js) and interests an in-tour ask (world/tour-asks.js); Choose asks only the look */
D.app.onboarding={askAudience:"card",askStyle:true,askLength:"tour",askInterests:"tour",quick:true,layout:"one"};
/* the start's Depth lines (round P10.7t): Azu's word on the picked level, Fun and Expert, registered for the voice */
["depth_pick_quick","depth_pick_classic","depth_pick_deep"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
on("voice.lines",function(R){R.auds(function(a){var who=AUDN[a]||a;PROFILE_LENGTHS.forEach(function(t){R.add("screen/choose","Choose · the Depth · "+LENGTH_NAMES[t]+" picked ("+who+")",TXT("depth_pick_"+t))})})});
/* the questions Choose asks now (all: the Editor's plan, whether or not the visitor answered Who's exploring) */
function chooseQs(all){var O=D.app.onboarding,q=[];if(O.askStyle)q.push("style");if(O.askAudience==="start"&&(all||!P.profile.asked))q.push("aud");if(O.askLength==="start")q.push("length");
  if(O.askInterests==="start"&&wallInterests().length)q.push("interests");return q}
/* the run's entries for Choose: one page, or one per question (pg_choose:<question>) */
function chooseRun(all){var q=chooseQs(all);if(!q.length)return[];return D.app.onboarding.layout==="each"&&q.length>1?q.map(function(k){return"pg_choose:"+k}):["pg_choose"]}
/* the quick icons: one tap each (the mode, the language, the text size) */
function chooseQuick(){var pr=P.profile,r=profileNow(),langs=langCodes(),dk=r.mode==="dark";
  return'<div class="chs-quick" role="group" aria-label="'+TXH("onb_quick")+'">'+compHtml("chip",{kind:"suggestion",icon:dk?"eye":"sun",label:TXT(dk?"mode_dark":"mode_light"),attrs:' data-chs="mode|'+(dk?"light":"dark")+'"'})+
    (langs.length>1?compHtml("chip",{kind:"suggestion",icon:"chat",label:langNow().lang.toUpperCase(),attrs:' data-chs="lang|'+langs[(langs.indexOf(langNow().lang)+1)%langs.length]+'"'}):"")+
    compHtml("chip",{kind:"suggestion",icon:"lines",label:TXT("text_"+(pr.text==="phone"?"m":pr.text)),attrs:' data-chs="text|'+PROFILE_TEXTS[(PROFILE_TEXTS.indexOf(pr.text)+1)%PROFILE_TEXTS.length]+'"'})+'</div>'}
/* one question's section */
function chooseQ(k){var r=profileNow(),pr=P.profile,sec=function(word,html,opt){return'<section class="chs-q" data-chsq="'+k+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+(opt?' <small>'+TXH("onb_optional")+'</small>':"")+'</b>'+html+'</section>'};
  if(k==="style"){var st=themeOptions("style").map(function(o){return o.option});return sec("onb_style",compHtml("choice",{layout:"grid",items:st.map(function(s){return{text:TXT("style_"+s),line:TXT("onb_style_"+s),icon:s==="playful"?"sparkle":"spark",attrs:' data-chs="style|'+s+'"'}}),sel:st.indexOf(r.style)}))}
  if(k==="aud")return sec("aud_title",audChoice(function(a){return' data-chs="audience|'+a+'"'},uiEntering("page"))+'<small class="chs-note '+compCls("type",["caption"])+'">'+TXH("onb_aud_note")+'</small>'+pipe("aud.extra",""));
  // round P10.7t (call 147 a): the visit's length is the experience's Depth, each level with its real time (the wall tour's), and Azu's word
  // on the one picked (what it means: the best of each place, more always one tap away)
  if(k==="length"){var mins=vtLevelMins();return sec("onb_length",compHtml("choice",{layout:"grid",items:PROFILE_LENGTHS.map(function(t){return{text:TXT("length_"+t),line:fmt(TXT("length_minutes"),fmtNum(mins[t])),attrs:' data-chs="length|'+t+'"'}}),sel:PROFILE_LENGTHS.indexOf(r.length)})+
    '<small class="chs-note chs-depth '+compCls("type",["caption"])+'" data-depthline="'+r.length+'">'+esc(TXT("depth_pick_"+r.length))+'</small>')}
  if(k==="interests"){var ints=pr.interests||[];return sec("onb_interests",compHtml("chipRow",{layout:"wrap",chips:wallInterests().map(function(l){return compHtml("chip",{label:L(l.name),on:ints.indexOf(l.id)>=0,attrs:' data-chs="int|'+l.id+'"'})})}),true)}
  return""}
/* the page: its head (the welcome, the quick icons), its questions, the note; the guidance's layer adds the dots, Let's go and Skip */
function chooseHtml(qs){var O=D.app.onboarding,one=qs.length>1||D.app.onboarding.layout!=="each";
  return'<div class="chs" data-qs="'+qs.join(",")+'"><div class="chs-head">'+(O.quick&&(one||qs[0]==="style")?chooseQuick():"")+'<small class="'+compCls("type",["eyebrow"])+'">'+TXH("onb_eyebrow")+'</small><b class="'+compCls("type",["display"])+'">'+TXH(profileNow().style==="playful"?"onb_title_fun":"onb_title")+'</b></div>'+
    qs.map(chooseQ).join("")+'<small class="chs-foot '+compCls("type",["caption"])+'">'+TXH("onb_later")+'</small></div>'}
/* a pick: the same P.profile field as the scope bar and Settings; the page repaints in place (a style pick restyles it) */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-chs]");if(!b||!G.gd.pages)return;e.stopPropagation();var q=b.dataset.chs.split("|"),k=q[0],v=q[1];feedback("tap");
  if(k==="int"){var a=(P.profile.interests||[]).slice(),i=a.indexOf(v);if(i>=0)a.splice(i,1);else a.push(v);setProfile("interests",a,"settings")}
  else{if(k==="audience")P.profile.asked=true;setProfile(k,v,"settings")}
  gdLog("event","Choose: "+k+" "+v);renderAll(true);gdPagePaint(false);
  // call 153 d: Azu says the picked Depth's line aloud (its recorded line in the visitor's voice set), the words under the choice
  if(k==="length")say(TXT("depth_pick_"+v),function(){},function(){},{owner:"screen/choose"})},true);
/* Let's go on a page that asked Who's exploring: the audience is answered (the default stands when the visitor picked none) */
function chooseDone(n){if(n&&n.it&&n.it.page==="choose"&&(n.q?n.q==="aud":chooseQs().indexOf("aud")>=0))P.profile.asked=true}
/* the self-test's signature: Choose as drawn for the bar's options (its questions, its layout's run) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.onboarding\.(ask(Style|Length|Interests)|quick|layout)/))return;cx.choose=chooseRun(true).join()+chooseHtml(chooseQs(true))});
on("modelSig.sig",function(s,cx){return s+(cx.choose||"")});
