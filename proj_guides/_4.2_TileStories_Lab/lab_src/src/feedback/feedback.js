/* The Feedback domain in the Lab (round The developer's notes, calls 225-226; the rules: feedback/feedback-plan.js): what the visitor
   tells the museum, and what the app measures, with the visitor's consent. App › 1.7 Feedback edits it, in place.
   - Where everything goes: in Unity, a content message and the visit's opinion go to Web3Forms (to the museum's email, readable, the
     developer applies a correction by hand in the POI Editor), the metrics to Unity Analytics (its dashboards) and, in study mode, a raw
     copy of the events to a Google Sheet through a small Apps Script (one row a visitor, CSV for the thesis). In the Lab nothing leaves
     the page: every send lands in the outbox (LAB.outbox), shown in 1.7's live log, exportable as JSON and as the sheet's CSV.
   - Consent (GDPR): before any metric, once a visit, after Start, the first step over Hello (the developer, 2026-12-01: it stays there,
     simple and easy to read; round L2f: its own calm page, never a panel over Hello): a few short lines (one yes covers the metrics and the crash reports; nothing typed or said, no photo; Ask's
     questions go to an AI service; everything works either way), Yes (an anonymous id, never the phone's) or No thanks, and More: the
     privacy sheet with the details and the yes as a switch, changed at any time (also Settings › Help and about › Privacy). Nothing is
     measured before Yes, nothing after No. A correction the visitor sends needs no consent (the visitor writes and sends it).
   - Offline (services/network.js): a send with no network waits in the outbox (state waiting) and goes when the network is back.
   - The metrics: one event schema (fbEvent): a place's card opened, a route or a scene played and ended (its time), a keepsake made, the
     opinion's answers, a page error. Only ids, never the words typed.
   - A/B experiments (study mode only): the author marks which of the framework's own options are compared (how places show: Markers or
     Outlines; Depth: Quick or Normal; the style); at consent each visitor gets one option per experiment (fbPick, kept for
     the visit), applied through the profile (style, length) or the world's presence answer, and logged on every event.
   State: D.app.feedback (the author's), P.fb (the visitor's: consent, id, session, variant, asked), ui.fbx (what shows), LAB.outbox (the
   Lab's stand-in for the network). Unity PROPOSED: FeedbackSettings (asset), FeedbackOutbox (Web3Forms, Analytics, the sheet; queued
   offline), ConsentView, ExperimentRule, MetricsLogger. */
COMP["ap:feedback"]=["Feedback","Feedback"];
D.app.feedback={ages:{study:18,metrics:13},endpoint:"Web3Forms · tilestories-content",content:true,ask:"any",study:false,sus:true,ueqs:true,metrics:true,
  experiments:[{id:"x_presence",what:"presence",on:false},{id:"x_length",what:"length",on:false},{id:"x_style",what:"theme",on:false}]};
/* the framework's options an experiment may compare (fixed: each one already a visitor's or an author's option) */
var FB_EXP_KINDS={presence:{name:"How places show",options:["point","region"],names:["Markers","Outlines"]},
  length:{name:"Depth",options:["quick","classic"],names:["Quick","Normal"]},theme:{name:"The theme",options:["premium","playful"],names:["Premium","Playful"]}};
P.fb={consent:null,who:"",id:"",session:"",variant:{},asked:{},open:{}};
ui.fbx={consent:false,form:null,pick:false,op:null,sent:null,dry:false,opened:[]};
LAB.outbox=[];
function fbCfg(){return D.app.feedback}
function fbIs(k){var v=fbCfg()[k];return v===true||v==="true"}
function fbStudyOn(){return fbIs("study")}
function fbMetricsOn(){return fbIs("metrics")}

/* ----- the outbox: the Lab's stand-in for the network (Unity: Web3Forms, Unity Analytics, the Apps Script sheet) ----- */
function fbSend(kind,to,body){var r={n:LAB.outbox.length+1,kind:kind,to:to,at:new Date().toISOString(),body:body,state:netLive()?"sent":"waiting"};LAB.outbox.push(r);if(r.state==="sent")emit("fb.sent",r);fbLogPaint();return r}
/* the network is back (services/network.js): what waited goes, oldest first; the count for "Back online" */
on("net.back",function(){var w=LAB.outbox.filter(function(r){return r.state==="waiting"});w.forEach(function(r){r.state="sent";r.sentAt=new Date().toISOString();emit("fb.sent",r)});fbLogPaint();return w.length});
function fbOutboxJson(){return JSON.stringify(LAB.outbox,null,2)}
/* the study sheet: one row a visitor from the events sent */
function fbSheetCsv(){var by={};LAB.outbox.filter(function(r){return r.kind==="event"}).forEach(function(r){(by[r.body.id]=by[r.body.id]||[]).push(r.body)});return fbCsv(Object.keys(by).map(function(id){return fbSheetRow(by[id])}))}

/* ----- consent: once a visit, after Start, before any metric ----- */
function fbConsentDue(){return fbMetricsOn()&&P.fb.consent==null}
on("start.done",function(){if(fbConsentDue())fbConsentShow()});
/* the consent's steps (round L2e, children-ready): "adult" (who may say yes alone: D.app.feedback.ages, study or metrics), "guardian" (the
   grown-up decides for a child), then "assent" (the child's own yes, in a child's words); a no at any step is a no, nothing kept */
function fbConsentShow(){ui.fbx.consent=true;ui.fbx.step="adult";unpromptedAfter("consent","shown");fbConsentDraw()}
// The age that may say yes alone (study mode: the study's)
function fbConsentAge(){var A=fbCfg().ages||{};return+(fbStudyOn()?A.study:A.metrics)||18}
/* the consent's words (round L3g, the developer: a question, then bullets): what a yes collects, what is never collected, the promise
   (anonymous, never sold or shared, the app the same either way) and the small print (Ask's questions go to an AI service whatever the
   answer: so "never your voice" stays true); the study's line first in study mode; the details are the privacy sheet's */
var FB_YES=["fb_consent_y1","fb_consent_y2","fb_consent_y3"],FB_NEVER=["fb_consent_n1","fb_consent_n2","fb_consent_n3"];
function fbConsentKeys(){return(fbStudyOn()?["fb_consent_study_l0"]:[]).concat(FB_YES,FB_NEVER,["fb_consent_promise","fb_consent_ai"])}
function fbConsentLines(){return fbConsentKeys().map(function(k){return TXT(k)})}
/* each line's mark (a shape, never colour alone): collected ✓, never ✕; the study, the guardian; the child's lines */
var FB_LINE_ICON={fb_consent_study_l0:"people",fb_guardian_line:"people",fb_assent_l1:"list",fb_assent_l2:"close",fb_assent_l3:"check"};
/* the two lists side by side on a wide screen, one under the other on a phone: We collect (✓ on the positive tone), We never collect (✕) */
function fbGroupHtml(head,keys,yes){return'<section class="fb-consent__g fb-consent__g--'+(yes?"yes":"no")+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(head)+'</b><ul class="fb-consent__lines">'+
  keys.map(function(k){return'<li><span class="fb-consent__ic">'+uiIcon(yes?"check":"close")+'</span><span>'+TXH(k)+'</span></li>'}).join("")+'</ul></section>'}
function fbListsHtml(){return'<div class="fb-consent__gs">'+fbGroupHtml("fb_consent_h_yes",FB_YES,true)+fbGroupHtml("fb_consent_h_no",FB_NEVER,false)+'</div>'+
  '<p class="fb-consent__promise">'+TXH("fb_consent_promise")+'</p><p class="fb-consent__ai">'+TXH("fb_consent_ai")+'</p>'}
/* the answer's two buttons (round L3g, the developer: Yes green and on the right; No on the left, a real button): the same size, side by
   side, the colour alone saying which is which (a consent freely given: never a bigger Yes, never a faint No) */
function fbYesNo(no,yes,yesAct){return'<div class="fb-acts fb-acts--yn">'+compHtml("button",{label:TXT(no),kind:"outline",role:"story",attrs:' data-fbconsent="no"'})+compHtml("button",{label:TXT(yes),kind:"positive",attrs:' data-fbconsent="'+yesAct+'"'})+'</div>'}
function fbLinesHtml(keys,texts){return'<ul class="fb-consent__lines">'+texts.map(function(t,i){return'<li><span class="fb-consent__ic">'+uiIcon(FB_LINE_ICON[keys[i]]||"info")+'</span><span>'+esc(t)+'</span></li>'}).join("")+'</ul>'}
/* the consent's page (round L2f): one calm page in the sheet's ground, never a panel over another screen: the words (eyebrow, title, the
   age line, the lines) and the foot (Yes and No the same size, side by side; then the links). A landscape screen puts the foot beside
   the words. Unity: ConsentView, a full-screen view with two containers the format's class lays out */
function fbPageHtml(o){return'<div class="fb-page ent-words '+o.hook+'" role="dialog" aria-label="'+esc(o.title)+'"'+(o.attrs||"")+'>'+entryBgHtml()+'<div class="fb-page__top">'+entryLangHtml()+'</div><div class="fb-page__scroll"><div class="fb-page__in"><div class="fb-page__words">'+
  (o.eyebrow?'<small class="'+compCls("type",["eyebrow"])+'">'+esc(o.eyebrow)+'</small>':"")+'<h2 class="fb-page__t '+compCls("type",["display"])+'">'+esc(o.title)+'</h2>'+o.html+'</div><div class="fb-page__foot">'+o.foot+'</div></div></div></div>'}
/* a page leaves by fading (tween: its opacity; cut under Reduce Motion) */
function fbPageOut(el){if(!el)return;if(motionOf("transition")!=="play"){el.remove();return}el.classList.add("fb-out");setTimeout(function(){el.remove()},motionMs("fade"))}
function fbConsentDraw(){var el=ph.querySelector(".fb-consent:not(.fb-out)");if(!ui.fbx.consent){fbPageOut(el);return}var w=document.createElement("div");
  var st=ui.fbx.step||"adult";if(st!=="adult")w.innerHTML=fbConsentChildHtml(st);
  else w.innerHTML=fbPageHtml({hook:"fb-consent",attrs:' data-fbstep="adult"',eyebrow:TXT("fb_consent_eye"),title:TXT("fb_consent_title"),
    html:'<p class="fb-consent__age">'+esc(fmt(TXT("fb_consent_who_adult"),fmtNum(fbConsentAge())))+'</p>'+(fbStudyOn()?fbLinesHtml(["fb_consent_study_l0"],[TXT("fb_consent_study_l0")]):"")+fbListsHtml(),
    foot:fbYesNo("fb_consent_no","fb_consent_yes","yes")+
      '<div class="fb-acts fb-acts--links">'+compHtml("button",{label:TXT("fb_consent_more"),kind:"text",attrs:' data-fbprivacy="open"'})+
      compHtml("button",{label:TXT("fb_consent_who_child"),kind:"text",attrs:' data-fbconsent="child"'})+'</div>'});
  /* a step replaces the last in place (no second entrance) */
  if(el){w.firstChild.classList.add("fb-still");el.replaceWith(w.firstChild)}else ph.appendChild(w.firstChild)}
/* the guardian's consent, then the child's assent: the same page, its own words */
function fbConsentChildHtml(st){var g=st==="guardian",lines=g?(fbStudyOn()?["fb_consent_study_l0"]:[]).concat(["fb_guardian_line"]):["fb_assent_l1","fb_assent_l2","fb_assent_l3"];
  return fbPageHtml({hook:"fb-consent",attrs:' data-fbstep="'+st+'"',eyebrow:TXT(g?"fb_guardian_eye":"fb_assent_eye"),title:TXT(g?"fb_guardian_title":"fb_assent_title"),
    html:(g?'<p class="fb-consent__age fb-consent__why">'+esc(fmt(TXT("fb_guardian_why"),fmtNum(fbConsentAge())))+'</p>':"")+fbLinesHtml(lines,lines.map(function(k){return TXT(k)}))+(g?fbListsHtml():""),
    foot:fbYesNo(g?"fb_consent_no":"fb_assent_no",g?"fb_guardian_yes":"fb_assent_yes",g?"guardian":"assent")})}
/* the privacy sheet (the consent's More, Settings › Help and about › Privacy): the details, where things go, the camera's line and the
   yes as a switch (the visitor changes their answer at any time: Off stops the counting, On starts it with a new anonymous session) */
/* a group of the privacy sheet (round L3d): its heading, then each sentence of its words on its own marked line (the words stay one
   text per group in the table; the sheet only breaks them at their sentences) */
function fbPrivacyGroup(head,text){var ss=String(text).split(/(?<=[.!?])\s+/).filter(function(x){return x.trim()});
  return'<section class="fb-privacy__g"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(head)+'</b><ul class="fb-privacy__l">'+ss.map(function(x){return'<li>'+esc(x)+'</li>'}).join("")+'</ul></section>'}
function fbPrivacyDraw(){var el=ph.querySelector(".fb-privacy:not(.fb-out)");if(!ui.fbx.privacy){fbPageOut(el);return}var w=document.createElement("div"),on=P.fb.consent==="yes";
  w.innerHTML=fbPageHtml({hook:"fb-privacy",title:TXT("fb_privacy_title"),
    html:fbPrivacyGroup("fb_privacy_h_yes",TXT(fbStudyOn()?"fb_consent_study":"fb_consent_line"))+fbPrivacyGroup("fb_privacy_h_where",TXT("fb_privacy_where"))+fbPrivacyGroup("fb_privacy_h_cam",TXT("settings_privacy_line")+"."),
    foot:(fbMetricsOn()?'<div class="vgrp vswitch fb-privacy__yes"><span>'+TXH("fb_privacy_count")+'</span>'+compHtml("switch",{on:on,label:TXT("fb_privacy_count"),attrs:' data-fbprivacy="'+(on?"no":"yes")+'"'})+'</div>':"")+
      '<div class="fb-acts">'+compHtml("button",{label:TXT("fb_privacy_close"),kind:"tonal",attrs:' data-fbprivacy="close"'})+'</div>'});
  if(el){w.firstChild.classList.add("fb-still");el.replaceWith(w.firstChild)}else ph.appendChild(w.firstChild)}
function fbPrivacyOpen(on){ui.fbx.privacy=!!on;fbPrivacyDraw()}
/* the entry's language chip changed the language: the consent and the privacy sheet in it at once (round L3g) */
on("entry.lang",function(){if(ui.fbx.consent)fbConsentDraw();if(ui.fbx.privacy)fbPrivacyDraw()});
on("settings.help",function(k){if(k==="privacy")fbPrivacyOpen(true)});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-fbprivacy]");if(!t)return;e.preventDefault();e.stopPropagation();var k=t.dataset.fbprivacy;
  if(k==="open")fbPrivacyOpen(true);else if(k==="close")fbPrivacyOpen(false);
  else{var was=P.fb.consent;if(k==="yes"&&was!=="yes"){if(P.fb.who==="guardian + assent"){ui.fbx.privacy=false;fbPrivacyDraw();ui.fbx.consent=true;fbConsent("child");return}fbConsent("yes")}else if(k==="no"){P.fb.consent="no";emit("fb.consent","no")}fbPrivacyDraw()}},true);
/* the answer: Yes starts the visit's anonymous id, its session and its variants; No keeps everything off for the visit */
function fbConsent(v){if(v==="child"||v==="guardian"){ui.fbx.step=v==="child"?"guardian":"assent";fbConsentDraw();return}
  P.fb.who=v==="assent"?"guardian + assent":v==="yes"?"adult":"";if(v==="assent")v="yes";unpromptedAfter("consent",v==="yes"?"taken":"notnow");P.fb.consent=v;ui.fbx.consent=false;ui.fbx.step="";fbConsentDraw();if(v==="yes")fbStart();emit("fb.consent",v)}
function fbStart(){P.fb.id=P.fb.id||fbAnonId();P.fb.session=studySessionId();P.fb.variant={};
  if(fbStudyOn())(fbCfg().experiments||[]).forEach(function(x){if(!(x.on===true||x.on==="true"))return;var K=FB_EXP_KINDS[x.what];if(!K)return;P.fb.variant[x.id]=fbPick(P.fb.id,{id:x.id,options:K.options})});
  fbApply();fbLog("consent","app","yes · "+(P.fb.who||"adult"));studyStartLog()}
/* a variant applied: the profile's own options (the style, the Depth) as the visitor's pick; the presence through the world's answer */
function fbApply(){var V=P.fb.variant;(fbCfg().experiments||[]).forEach(function(x){var v=V[x.id];if(!v)return;if(x.what==="theme")setProfile("theme",v,"experiment");if(x.what==="length")setProfile("length",v,"experiment")});worldKick()}
function fbVariantOf(what){var x=(fbCfg().experiments||[]).filter(function(e){return e.what===what})[0];return x?P.fb.variant[x.id]||"":""}
on("world.presence",function(p){var v=fbVariantOf("presence");if(!v)return;if(v==="region")return p.world.shapes&&p.world.shapes.length?"region":undefined;return"point"});

/* ----- the metrics: one event schema, only after Yes ----- */
function fbBase(){var pr=profileNow(),V=P.fb.variant;return{id:P.fb.id,session:P.fb.session,aud:audienceNow(),look:pr.style+" · "+themeMode(),len:pr.length,lang:langNow().lang,variant:Object.keys(V).length?V:undefined,study:fbStudyOn()||undefined,adapt:LAB.study.adapt?"on":"off",cond:LAB.study.cond||undefined}}
/* one event (only after the yes): a line of the session's file (services/study.js studyWrite: the profile fields with it, the study's own
   record), then its copy to the remote sender, which never carries the profile fields outside study mode (_6.0 section 9 Privacy) */
function fbLog(ev,feature,what,ms,n){if(P.fb.consent!=="yes"||!fbMetricsOn())return null;var e=fbEvent(fbBase(),{ev:ev,feature:feature,what:what,ms:ms,n:n,t:new Date().toISOString()});if(!e)return null;
  studyWrite(e);var out=Object.assign({},e);if(!fbStudyOn())["aud","look","len","lang","adapt","cond"].forEach(function(k){delete out[k]});
  fbSend("event","Unity Analytics"+(fbStudyOn()?" + the study sheet":""),out);return e}
function fbOpened(k){P.fb.open[k]=Date.now()}
function fbSpent(k){var t=P.fb.open[k];delete P.fb.open[k];return t?Date.now()-t:undefined}
on("card.opened",function(){var p=pointPlace(svPoi());fbLog("open","card",p?p.id:svPoi())});
on("route.started",function(id){id=String(id||"");fbOpened("route:"+id);fbLog("open","route",id)});
on("route.ended",function(why,R){var id=R&&R.id||"";fbLog(why==="end"?"complete":"time","route",id,fbSpent("route:"+id))});
on("scene.play",function(s){var id=s&&s.sc?(s.sc.moment||s.sc.id):"";fbOpened("scene:"+id);fbLog("open","scene",id)});
on("scene.end",function(s){var id=s&&s.sc?(s.sc.moment||s.sc.id):"";fbLog("complete","scene",id,fbSpent("scene:"+id))});
on("capture.made",function(k){fbLog("complete","keepsake",k)});
window.addEventListener("error",function(e){fbLog("error","app",String(e&&e.message||"").slice(0,40))});

/* ----- the Editor: App › 1.7 Feedback (in place) ----- */
function fbLogHtml(){var L0=LAB.outbox.slice(-8).reverse();return'<div class="fb-log" data-fblog="1">'+(L0.length?L0.map(function(r){var b=r.body||{};
    return'<div class="fb-log__r'+(r.state==="waiting"?" is-waiting":"")+'"><b>'+esc(r.n+" · "+r.kind)+(r.state==="waiting"?" · waiting for the network":"")+'</b> <span>'+esc(r.to)+'</span><code>'+esc(r.kind==="event"?b.ev+" · "+(b.feature||"")+" · "+(b.what||"")+(b.variant?" · "+JSON.stringify(b.variant):""):b.subject||JSON.stringify(b).slice(0,90))+'</code></div>'}).join(""):'<i>Nothing sent yet.</i>')+'</div>'}
function fbLogPaint(){var el=ed&&ed.querySelector("[data-fblog]");if(el)el.outerHTML=fbLogHtml()}
edPart("ap:feedback",function(){var C="D.app.feedback",F=fbCfg();return fo("ap:feedback",'Feedback <span class="sub">· corrections and additions, the visit\'s opinion, study mode, consent and metrics</span>',null,function(){
  return note("What the visitor tells the museum and what the app measures. A correction is read by a person and applied by hand in the POI Editor. Metrics only after the visitor's Yes, with an anonymous id. Unity: Web3Forms (messages), Unity Analytics (dashboards), a Google Sheet by Apps Script (study mode's raw events, one row a visitor). The Lab sends nothing: everything lands in the outbox below.")+
    row("Where messages go",kField('data-path="'+C+'.endpoint" value="'+esc(F.endpoint)+'" aria-label="Where messages go"'),"The form service and its form's name (Unity: Web3Forms' access key is kept in the build settings, never in this file). Corrections, additions and the opinion go there as a readable email.")+
    row("Suggest a correction · Add something",pseg(C+".content",["true","false"],["On","Off"]),"Every card's foot: Suggest a correction (then tap the part) and Add something. A short form sends where (place › block › field), the text now, the text proposed, the language and the app's version. Each place's Learn more links: Places › its POI › 3.3.7 Card.")+
    row("Ask for an opinion",pseg(C+".ask",["any","route","never"],["At a tour's or a route's end","At a route's end only","Never"]),"Once a visit, at the end: What next? gains How was your visit? with five stars under the keepsakes (never a pop-up over the end); a star opens the short sheet: the stars, a comment, Send or Not now. Unity: OpinionAskRule (PROPOSED).")+
    row("Study mode",pseg(C+".study",["false","true"],["Off","On"]),"Off by default: for a study (the thesis). On adds the standard questionnaires after the stars and the experiments below; the consent says it is a study. Unity: the events also go to the study sheet.")+
    row("SUS",pseg(C+".sus",["true","false"],["On","Off"]),"The System Usability Scale: ten statements, 1-5 (0-100). Its words are the standard's, never edited.",true)+
    row("UEQ-S",pseg(C+".ueqs",["true","false"],["On","Off"]),"The short User Experience Questionnaire: eight pairs of words, 7 points (pragmatic and hedonic quality).",true)+
    (F.experiments||[]).map(function(x,i){var K=FB_EXP_KINDS[x.what]||{name:x.what,names:[]},on=x.on===true||x.on==="true";
      return fo("fbx:"+x.id,esc(K.name)+' <span class="sub">· an experiment · '+esc(K.names.join(" vs "))+" · "+(on?"On":"Off")+'</span>',null,function(){
        return row("Compared",pseg(C+".experiments."+i+".on",["false","true"],["Off","On"]),"In study mode each visitor gets one of "+K.names.join(" or ")+" (picked from the anonymous id, kept for the visit) and every event says which.")+
          rowRo("Its options",K.names.join(" · "),"The framework's own options: nothing new to build, the visitor simply gets one.")},3)}).join("")+
    row("Automatic metrics",pseg(C+".metrics",["true","false"],["On, after consent","Off"]),"On: the consent once a visit, the first step after Start, over Hello: a few short lines (one yes covers the metrics and the crash reports; nothing typed or said, no photo; Ask's questions go to an AI service; everything works either way), Yes, No thanks and More (the privacy sheet: the details and the yes as a switch, changed at any time; also Settings › Help and about › Privacy). Off: no consent asked, nothing measured.")+
    row("Yes alone from (metrics)",pslider(C+".ages.metrics",13,18,1),"The age from which a visitor says yes alone when Study mode is Off (13: Portugal's digital consent age). The consent's first line says it (For people aged 13 or over); younger: A child, with a grown-up (the guardian's consent, then the child's own yes).",true)+
    row("Yes alone from (study)",pslider(C+".ages.study",13,21,1),"The same age while Study mode is On (18, the research norm; the ethics approval may change it). With Study mode Off this row changes nothing on the phone.",true)+
    rowRo("Without a network","Messages, the opinion and the events wait on the phone, then go","A send with no network waits in the outbox (the live log says waiting for the network) and goes, oldest first, when the network is back (App › 1.5 › Without a network). Unity: FeedbackOutbox's queue, kept on the phone across a restart.")+
    rowRo("The event's fields",FB_EVENT_FIELDS.join(" · "),"One schema for every event: an anonymous id, the session, the event (open, complete, time, error, answer, consent), the feature, the audience, the look, the variant. Never a name or the words typed.")+
    ownbar("ap:feedback")+ownPanels("ap:feedback")+
    row("The live log",fbLogHtml()+'<div class="fb-log__a"><button class="ubtn sm" type="button" data-fbx="json">Export JSON</button> <button class="ubtn sm" type="button" data-fbx="csv">The sheet (CSV)</button> <button class="ubtn sm" type="button" data-fbx="clear">Clear</button> <button class="ubtn sm" type="button" data-fbx="consent">Show the consent</button></div>'+labOnlyTag(),"Lab only: what would have been sent, newest first (Unity: nothing to see here, the services' own dashboards).")},2)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-fbx]");if(!t)return;e.preventDefault();e.stopPropagation();var k=t.dataset.fbx;
  if(k==="clear"){LAB.outbox=[];fbLogPaint();return}if(k==="consent"){P.fb.consent=null;fbDemoPhone();fbConsentShow();return}
  var txt=k==="json"?fbOutboxJson():fbSheetCsv(),u=URL.createObjectURL(new Blob([txt],{type:k==="json"?"application/json":"text/csv"})),a=document.createElement("a");a.href=u;a.download="tilestories-outbox."+(k==="json"?"json":"csv");
  document.body.appendChild(a);a.click();a.remove();setTimeout(function(){URL.revokeObjectURL(u)},4000);ui.fbx.exported=k},true);
function fbDemoPhone(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}}
/* what happens at the visit's start and end, not a drawing (M2, 2026-12-01: the self-test's reds): the metrics and the consent, the
   opinion's moment, study mode and its questionnaires, the experiments */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.feedback\\.(endpoint|experiments\\.\\d+\\.on|ask|study|sus|ueqs|metrics|ages\\.(study|metrics))$|"));
rowDemos(function(key){if(key==="D.app.feedback.metrics"||/^D\.app\.feedback\.(study|ages\.(study|metrics)|experiments\.\d+\.on)$/.test(key)||/^tx:fb_consent/.test(key))return{wall:true,wait:300,act:function(){P.fb.consent=null;fbDemoPhone();fbConsentShow()},ring:".fb-consent"}});
/* without a network (services/offline.js, round L2c): what is sent waits in the outbox */
offlineFormDef("send",{name:"Messages, the opinion and the metrics",owner:"feedback/feedback.js",screens:["card","settings"],forms:{offline:"Wait on the phone, then go when the network is back",slow:"Wait on the phone, then go"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("consent",{cls:"ask",priority:90,pace:"once",el:".fb-consent",name:"The consent (once, after Start)",node:"1.7",unity:"ConsentView"});
