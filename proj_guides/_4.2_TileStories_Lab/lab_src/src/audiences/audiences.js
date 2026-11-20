/* Audiences: Who's exploring (the one question: Expert, Fun, Skip; call 38), the blocks each audience is shown (until P3.5b6's tags)
   and the guide's steps per time. Each audience's words are the content words' cells (core/scope.js, merge P3.5b5: a content word is a Language · Audience cell table, edited with the scope bar). The model itself (P.profile, D.app.audiences, D.app.times, the resolution)
   is core/profile.js; the definitions' rows are App › Profiles (editor/app-tab.js), which this module fills with Who's exploring.
   Each audience's Guidance preset (App › Profiles › Audience › Guidance preset: Expert → First visit, Fun → Family):
   the audience set (Who's exploring, Settings, the profile bar) is the point audience.set, which the guidance joins to write that preset
   (guidance/service.js). Unity: AudienceSettings.guidancePreset, a GuidancePreset reference.
   Where Who's exploring is asked (D.app.onboarding.askAudience: At the app's start / On the first card / Never: the default). At the app's
   start the first pages ask it (guidance's First pages › Who's exploring shows this same screen: onbShow(host), no copy) and the first card
   does not; On the first card, the card's own screen; Never, neither asks. An answer (a choice or Skip) is the point audience.asked.
   Unity: AudienceSettings.whereToAsk (an enum), read by the OnboardingController and the first card */
COMP.s8onb=["Profiles","Who's exploring"];COMP.s8set=["Profiles","Audience in Settings"];COMP.s8look=["Profiles","Audience"];
FOCUS.s8onb=["card",".hero","half"];FOCUS.s8set=["card",".hero","half"];FOCUS.s8look=["story",'[data-ref="r:r2"]',"full"];
/* where Who's exploring is asked (round 8): the first pages, the first card, or never (every visitor on the default audience) */
var AUD_WHERE=[["start","At the app's start"],["card","On the first card"],["never","Never (the default)"]];
/* the guide's steps per time: a step may be left out on a short tour (Quick), or told only on a deep one (Deep) */
(function(){var by=function(id){return byId(D.tour.guideSteps,id)};if(by("g5"))by("g5").len="notquick";if(by("g8"))by("g8").len="notquick";var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g7"});
  if(j>=0&&!by("g7x"))D.tour.guideSteps.splice(j+1,0,{id:"g7x",view:"story",ref:"r:r9",act:"show",len:"deep",text:T("What was lost with it: the library of some seventy thousand books and the royal archive, burnt in the fire that followed the earthquake.","O que se perdeu com ele: a biblioteca de cerca de setenta mil livros e o arquivo real, queimados no incêndio que se seguiu ao terramoto.")})})();
function stepFits(st){var t=lengthDef(),ok=!audienceDef().hidden[st.ref]&&(st.len==="deep"?t.deepDive:st.len==="notquick"?!t.shortTour:true);return pipe("stepFits.ok",ok,st)}
on("startTour.before",function(){if(!ui.howSaved&&!ui.fullSteps){ui.fullSteps=D.tour.guideSteps;D.tour.guideSteps=ui.fullSteps.filter(stepFits)}});
on("stopTour.after",function(){if(ui.fullSteps){D.tour.guideSteps=ui.fullSteps;ui.fullSteps=null}});
/* ----- the card for an audience: its hidden blocks only (an audience changes no design: call 37 a; the design varies by Style and Mode) ----- */
on("renderPhone.before",function(keep,cx){var a=cx.aud=audienceNow(),A=D.app.audiences[a];
  /* the audience set, or its Guidance preset changed: the guidance writes that preset (audience.set) */
  var gp=a+"|"+(A.guidancePreset||"");if(ui.audGd!==gp){ui.audGd=gp;emit("audience.set",a,A.guidancePreset)}});on("renderPhone.after",function(keep,cx){var a=cx.aud;
  var A=D.app.audiences[a];
  var hide=A.hidden||{};scr.querySelectorAll("[data-ref]").forEach(function(el){var h=!!hide[el.dataset.ref];el.classList.toggle("audhidden",h)});
  var ask=D.app.onboarding.askAudience==="card"&&!P.profile.asked&&ui.view==="card"&&ui.stop!=="closed"&&ui.stop!=="peek",ob=ph.querySelector(".onb:not(.onb-start)");if(!ask&&ob)ob.remove();else if(ask&&!ob)onbShow()});
/* ----- the first card: "Who's exploring?" One screen, two choices, Skip = the default audience (Expert) ----- */
/* each audience's UI icon (components/registry.js's UI_ICONS) */
var AUDICON={expert:"expert",fun:"people"};
/* host: the first pages' layer (Where to ask = At the app's start): the same screen, drawn there (onb-start) */
function onbShow(host){ph.querySelectorAll(".onb").forEach(function(o){o.remove()});var d=document.createElement("div");d.className="onb"+(host?" onb-start":"");d.setAttribute("role","dialog");d.setAttribute("aria-modal","true");d.setAttribute("aria-label",TXT("aud_title"));
  /* the registry's parts: the title role, the choice's option cards (an icon tile, the name, its line), Skip a text button, the note a caption */
  d.innerHTML='<div class="onb-in"><b class="onb-t '+compCls("type",["title"])+'">'+TXH("aud_title")+'</b>'+
    compHtml("choice",{items:PROFILE_AUDIENCES.map(function(a){return{text:TXT("aud_"+a),line:TXT("aud_"+a+"_line"),icon:AUDICON[a],attrs:' data-onb="'+a+'"'}}),sel:PROFILE_AUDIENCES.indexOf(audienceNow())})+
    compHtml("button",{label:TXT("aud_skip"),kind:"text",attrs:' data-onb="skip"'})+'<small class="onb-note '+compCls("type",["caption"])+'">'+TXH("aud_note")+'</small></div>';d.tabIndex=-1;(host||ph).appendChild(d);d.focus({preventScroll:true})}
/* an answer: the same P.profile field the bar and Settings write (setProfile), then the point audience.asked */
ph.addEventListener("click",function(e){var b=e.target.closest("[data-onb]");if(!b)return;e.stopPropagation();var a=b.dataset.onb;P.profile.asked=true;setProfile("audience",a==="skip"?profileDefaults().audience:a);var o=ph.querySelector(".onb");if(o)o.remove();emit("audience.asked",P.profile.audience,a==="skip");renderAll(true)},true);
/* ----- Editor: App › Profiles (Who's exploring); Places › 4 · Audiences (coverage); the Guide script's time per step ----- */
/* App › 1.3 Screens (editor/tree.js): Onboarding's Who's exploring (where it is asked, Try) and Settings and You's audience words, each
   drawn alone (edPart) */
edPart("s8onb",function(){return comp("s8onb","asked once: Expert or Fun; Skip = the default (Expert)",row("Where to ask",pseg("D.app.onboarding.askAudience",AUD_WHERE.map(function(x){return x[0]}),AUD_WHERE.map(function(x){return x[1]})),"Where the one screen (two choices and Skip) is asked, once: At the app's start (the first pages ask it, after Hello: Guide › 7.4 The mascot speaks up › Sequences › First pages; the first card then does not), On the first card (the first time a card opens), or Never (every visitor is on the default audience, App › 1.1 › The visitor's defaults). Never again after an answer or a Skip; Settings and the profile bar can change it.")+
      row("Try",'<button class="del" type="button" data-onbtry="1">Show it now</button>',"")+ownbar("s8onb")+ownPanels("s8onb"))});
edPart("s8set",function(){return comp("s8set","in the visitor's Settings: who's exploring, the visit length, the theme, light or dark, the text size, motion",ownbar("s8set")+ownPanels("s8set"))});
/* Detail Card › 4.7 See it as: the chips a visitor picks during the visit (audiences/lenses.js fills it) */
on("edCard.html",function(h){var sec=fo("s8","See it as",["new","NEW"],'<div class="note">Who is visiting (the audiences, their time, Who\'s exploring) is the App tab\'s Profiles.</div>',1);
  var d=document.createElement("div");d.innerHTML=h;var g=d.querySelector('[data-fo="s7"]');if(g)g.insertAdjacentHTML("afterend",sec);else{var i=d.innerHTML.lastIndexOf('<div class="json">');d.innerHTML=d.innerHTML.slice(0,i)+sec+d.innerHTML.slice(i)}
  return d.innerHTML});
function blockRefs(){var out=[];(D.poi.card||[]).forEach(function(b){out.push({ref:"b:"+b.id,label:(b.kind||"Block")+" · "+b.id.replace(/^b_/,"")})});return out}
/* Places › 3.3.7 Card › Shown to each audience: each block, shown or hidden for each audience (D.app.audiences[a].hidden; P3.5b6 makes
   it a tag on the block). A step's Visit length sits in its slot of 3.3.8 */
on("edMarker.html",function(h0){var d=document.createElement("div");d.innerHTML=h0;
  var t='<div class="note">Which blocks each audience is shown on this point (a block hidden for one audience is not on its card).</div><table class="tbl cov"><thead><tr><th>Block</th>'+PROFILE_AUDIENCES.map(function(a){return'<th>'+AUDN[a]+'</th>'}).join("")+'</tr></thead><tbody>'+
    blockRefs().map(function(b){return'<tr><td>'+esc(b.label)+'</td>'+PROFILE_AUDIENCES.map(function(a){var h=!!D.app.audiences[a].hidden[b.ref];return'<td><button type="button" class="covc '+(h?"hidden":"default")+'" data-ovh="'+b.ref+'|'+a+'">'+(h?"Hidden":"Shown")+'</button></td>'}).join("")+'</tr>'}).join("")+'</tbody></table>';
  var sec=fo("m4","Shown to each audience",["new","NEW"],t,1);var i=d.innerHTML.lastIndexOf('<div class="json">');var html=i<0?d.innerHTML+sec:d.innerHTML.slice(0,i)+sec+d.innerHTML.slice(i);
  d.innerHTML=html;var st=ui.sel.gstep&&byId(ui.fullSteps||D.tour.guideSteps,ui.sel.gstep),slot=st&&d.querySelector('[data-pick="gstep"][data-id="'+cssq(st.id)+'"] + tr.slot td:last-child');
  if(slot)slot.insertAdjacentHTML("afterbegin",row("Visit length",kSelectTag('data-glen="'+st.id+'"')+[["","Every time"],["notquick","Not on Quick"],["deep","Deep only"]].map(function(o){return'<option value="'+o[0]+'"'+((st.len||"")===o[0]?" selected":"")+'>'+o[1]+'</option>'}).join("")+'</select>',"Which times tell this step: every one, all but Quick (App › Profiles › Time › A short tour), or Deep only (Deep dive)."));
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-ovh],[data-onbtry]");if(!t)return;e.stopPropagation();var q;
  if(t.dataset.onbtry){audWhereShow();return}
  if(t.dataset.ovh){q=t.dataset.ovh.split("|");var h=D.app.audiences[q[1]].hidden;if(h[q[0]])delete h[q[0]];else h[q[0]]=1;renderAll(true)}},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset)return;
  if(t.dataset.glen){e.stopImmediatePropagation();var st=byId(ui.fullSteps||D.tour.guideSteps,t.dataset.glen);if(t.value)st.len=t.value;else delete st.len}},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.app\\.onboarding\\.askAudience|D\\.app\\.audiences\\.\\w+\\.(guidancePreset|character|mascotLife|hidden)|D\\.app\\.times\\."));
/* each row's demo: the card as that audience sees it; the first-card question */
/* Where to ask (and its Try): where the question appears now. At the app's start: the first pages from Who's exploring (Guide › Guidance ›
   First pages); On the first card: the card's screen; Never: no question, a chip says so */
function audWhereShow(){var w=D.app.onboarding.askAudience;P.profile.asked=false;
  if(w==="start"){gdPagesPreview("pg_aud");return}
  if(w==="never"){P.profile.asked=true;goScreen("card",{stop:"half"});renderPhone(false);gdChip("Where to ask · Never: no question, every visitor is "+AUDN[D.app.defaultAudience]);setTimeout(function(){gdChip(null)},3200);return}
  goScreen("card");if(ui.stop==="closed"||ui.stop==="peek")sheetTo("half");renderPhone(false)}
rowDemos({"D.app.onboarding.askAudience":{stop:"half",act:function(){audWhereShow()},ring:".onb|.gdchip"}});
/* an audience's Guidance preset: that preset simulated (Guide › 7.6 Test › Simulate a visit), two visit-minutes ×10 on the wall */
rowDemos(PROFILE_AUDIENCES.reduce(function(m,a){m["D.app.audiences."+a+".guidancePreset"]={wall:true,act:function(){gdDemoAudPreset(a)},ringAfter:600,ring:".gdchip|.gdbub"};return m},{}));
