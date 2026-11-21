/* Audiences: Who's exploring (the one question: Expert, Fun, Skip; call 38), and what shows (merge P3.5b6, call 34): the content's
   tags applied on the phone (the card's blocks and story rows, the tour's steps) and edited in the Editor (each kind's tags, its chip,
   its dimmed row). Each audience's words are the content words' cells (core/scope.js, merge P3.5b5: a content word is a Language · Audience cell table, edited with the scope bar). The model itself (P.profile, D.app.audiences, D.app.times, the resolution)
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
/* ----- what shows (merge P3.5b6, call 34): each block, story row, guide step and place carries its tags; core/scope.js has the one
   reader (scopeShown), the one write (scopeTagSet) and the migration of the stores they replaced (scopeTagsMigrate). Unity: ShownRule
   over each item's ShownTags ----- */
// The item a ref names on the open point: a block ("b:<id>"), a story row ("r:<id>"), a step ("g:<id>"), a place ("p:<id>"); null for
// any other ref (the hero, a section: nothing to restrict)
// A card section ("s:<id>"), a guidance item ("gi:<id>") or group ("gg:<id>") too (merge P3.5b7)
function tagItem(ref){var m=/^(b|r|g|p|s|gi|gg):(.+)$/.exec(String(ref||""));if(!m)return null;
  if(m[1]==="gi")return D.guidance.items[m[2]]||null;if(m[1]==="gg")return gdGroupById(m[2]);if(m[1]==="s")return byId(D.card.sections,m[2])||null;
  return byId(m[1]==="b"?D.poi.card:m[1]==="r"?D.poi.story:m[1]==="g"?(ui.fullSteps||D.tour.guideSteps):(D.wall.wallPois||[]),m[2])||null}
/* a step is told when its own tags and the block or row it shows are shown to this visitor; then the other modules' rules (stepFits.ok) */
function stepFits(st){var ctx=scopeNow(),ok=scopeShown(st,ctx)&&scopeShown(tagItem(st.ref),ctx);return pipe("stepFits.ok",ok,st)}
on("startTour.before",function(){if(!ui.howSaved&&!ui.fullSteps){ui.fullSteps=D.tour.guideSteps;D.tour.guideSteps=ui.fullSteps.filter(stepFits)}});
on("stopTour.after",function(){if(ui.fullSteps){D.tour.guideSteps=ui.fullSteps;ui.fullSteps=null}});
/* ----- the card for an audience and a visit length: the blocks and story rows its tags leave out are not drawn (an audience changes no
   design: call 37 a) ----- */
on("renderPhone.before",function(keep,cx){var a=cx.aud=audienceNow(),A=D.app.audiences[a];
  /* the audience set, or its Guidance preset changed: the guidance writes that preset (audience.set) */
  var gp=a+"|"+(A.guidancePreset||"");if(ui.audGd!==gp){ui.audGd=gp;emit("audience.set",a,A.guidancePreset)}});on("renderPhone.after",function(keep,cx){
  var ctx=scopeNow();scr.querySelectorAll('[data-ref^="b:"],[data-ref^="r:"]').forEach(function(el){el.classList.toggle("tagout",!scopeShown(tagItem(el.dataset.ref),ctx))});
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
/* ----- the tags in the Editor (EDITOR_INDEX §1.4 "Shown"): one widget, editor/kit.js kTags, in each item's own foldout (a block's in
   3.3.7 The blocks, a story row's in 3.3.7 Pages › Story, a step's in 3.3.8, written by guide/tour.js; a place's in 3.3.1); the passive
   chip on a restricted item's row and its row dimmed, with the reason, when the scope bar's Visit length · Audience leaves it out ----- */
on("edMarker.html",function(h0){var d=document.createElement("div");d.innerHTML=h0;
  d.querySelectorAll('tr.pick[data-pick="cblock"],tr.pick[data-pick="row"]').forEach(function(tr){var bk=tr.dataset.pick==="cblock",ref=(bk?"b:":"r:")+tr.dataset.id,it=tagItem(ref);if(!it)return;
    var td=tr.children[bk?2:1],mk=kTagMarks(it);if(td&&mk){td.insertAdjacentHTML("beforeend",mk);td.classList.add("tagcell")}if(kTagWhy(it))tr.classList.add("tagdim");
    if(bk?ui.sel.cblock!==it.id:ui.sel.row!==it.id)return;
    for(var n=tr.nextElementSibling;n&&n.classList.contains("slot");n=n.nextElementSibling){if(n.querySelector(".picker"))continue;
      var f=bk?n.querySelector(".fields"):n.lastElementChild;if(f)f.insertAdjacentHTML("afterbegin",kTagsRow(it,ref));break}});
  return d.innerHTML});
/* a place's tags: Places › 3.3.1 Identity of the open POI (editor/tree.js places the part) */
function tagPlaceNow(){return byId(D.wall.wallPois||[],ui.m&&ui.m.poi||"painting")}
edPart("tags:place",function(){var p=tagPlaceNow();return p?kTagsRow(p,"p:"+p.id):""});
/* a chip of the tags: the one write (scopeTagSet), one Undo step (the Editor's write point), the phone at once */
ed.addEventListener("click",function(e){var b=e.target.closest("[data-tag]");if(!b)return;e.stopPropagation();if(b.disabled)return;var q=b.dataset.tag.split("|"),it=tagItem(q[0]);
  if(it&&scopeTagSet(it,q[1],q[2]))renderAll(true)},true);
ed.addEventListener("click",function(e){var t=e.target.closest("[data-onbtry]");if(!t)return;e.stopPropagation();audWhereShow()},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.app\\.onboarding\\.askAudience|D\\.app\\.audiences\\.\\w+\\.(guidancePreset|character|mascotLife)|D\\.app\\.times\\."));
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
