/* Audiences: Who's exploring (the one question: Expert, Fun, Skip; call 38), and what shows (merge P3.5b6, call 34): the content's
   tags applied on the phone (the card's blocks and story rows, the tour's steps) and edited in the Editor (each kind's tags, its chip,
   its dimmed row). Each audience's words are the content words' cells (core/scope.js, merge P3.5b5: a content word is a Language · Audience cell table, edited with the scope bar). The model itself (P.profile, D.app.audiences, D.app.times, the resolution)
   is core/profile.js; the definitions' rows are App › Profiles (editor/app-tab.js), which this module fills with Who's exploring.
   The audience set (Who's exploring, Settings, the profile bar) is the point audience.set, which the guidance joins (guidance/service.js:
   its log names the pace in force; how much Azu speaks is Talkativeness's cells by Audience × Visit length, merge P3.5b7c).
   Where Who's exploring is asked (D.app.onboarding.askAudience: At the app's start / On the first card / Never: the default). At the app's
   start the first pages ask it (guidance's First pages › Who's exploring shows this same screen: onbShow(host), no copy) and the first card
   does not; On the first card, the card's own screen; Never, neither asks. An answer (a choice or Skip) is the point audience.asked.
   Unity: AudienceSettings.whereToAsk (an enum), read by the OnboardingController and the first card */
COMP.s8onb=["Profiles","Who's exploring"];COMP.s8set=["Profiles","Audience in Settings"];COMP.s8look=["Profiles","Audience"];
FOCUS.s8onb=["main",".hero","half"];FOCUS.s8set=["main",".hero","half"];FOCUS.s8look=["story",'[data-ref="r:r2"]',"full"];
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
function stepFits(st){var ok=stepShown(st,tagItem(st.ref),scopeNow());return pipe("stepFits.ok",ok,st)}
on("startTour.before",function(){if(!ui.howSaved&&!ui.fullSteps){ui.fullSteps=D.tour.guideSteps;D.tour.guideSteps=ui.fullSteps.filter(stepFits)}});
on("stopTour.after",function(){if(ui.fullSteps){D.tour.guideSteps=ui.fullSteps;ui.fullSteps=null}});
/* ----- the card for an audience and a visit length: the blocks and story rows its tags leave out are not drawn (an audience changes no
   design: call 37 a) ----- */
on("renderPhone.before",function(keep,cx){var a=cx.aud=audienceNow(),A=D.app.audiences[a];
  /* the audience set: the point audience.set (the guidance logs it) */
  if(ui.audGd!==a){ui.audGd=a;emit("audience.set",a)}});on("renderPhone.after",function(keep,cx){
  // round P10.7t (call 147 a): the card holds its Depth's blocks; the prepared ones (the next importances) are one tap away (More about this
  // place, world/visit-time.js cardItemShown); a block a playing tour shows is always drawn
  var ctx=scopeNow(),told={};if(G.on)(D.tour.guideSteps||[]).forEach(function(st){if(st.ref)told[st.ref]=true});
  scr.querySelectorAll('[data-ref^="b:"],[data-ref^="r:"]').forEach(function(el){el.classList.toggle("tagout",!told[el.dataset.ref]&&!cardItemShown(tagItem(el.dataset.ref),ctx))});
  var om=scr.querySelector(".card-more");if(om)om.remove();var nm=ui.view==="main"?cardMoreCount(ctx):0;
  if(nm){var lastB=[].slice.call(scr.querySelectorAll('[data-ref^="b:"]:not(.tagout)')).pop();if(lastB)lastB.insertAdjacentHTML("afterend",'<div class="card-more">'+compHtml("button",{label:fmt(TXT("depth_more"),fmtNum(nm)),kind:"tonal",attrs:' data-cardmore="1"'})+'</div>')}
  var ask=D.app.onboarding.askAudience==="card"&&!P.profile.asked&&ui.view==="main"&&ui.stop!=="closed"&&ui.stop!=="peek",ob=ph.querySelector(".onb:not(.onb-start)");if(!ask&&ob)ob.remove();else if(ask&&!ob)onbShow()});
/* ----- the first card: "Who's exploring?" One screen, two choices, Skip = the default audience (Expert) ----- */
/* each audience's UI icon (components/registry.js's UI_ICONS) */
var AUDICON={expert:"expert",fun:"people"};
/* the one Who's exploring question: the choice's option cards (an icon tile, the name, its line), the current audience picked; its host
   names each card's hook (this screen's data-onb, Choose's data-chs: screen/choose.js), so the question is defined once */
function audChoice(hook,enter){return compHtml("choice",{enter:!!enter,items:PROFILE_AUDIENCES.map(function(a){return{text:TXT("aud_"+a),line:TXT("aud_"+a+"_line"),icon:AUDICON[a],attrs:hook(a)}}),sel:PROFILE_AUDIENCES.indexOf(audienceNow())})}
/* host: the first pages' layer (Where to ask = At the app's start, Choose asking only who): the same screen, drawn there (onb-start) */
function onbShow(host){ph.querySelectorAll(".onb").forEach(function(o){o.remove()});var d=document.createElement("div");d.className="onb ent-words"+(host?" onb-start":"");d.setAttribute("role","dialog");d.setAttribute("aria-modal","true");d.setAttribute("aria-label",TXT("aud_title"));
  /* the registry's parts: the title role, the choice's option cards (an icon tile, the name, its line), Skip a text button, the note a caption */
  d.innerHTML=entryBgHtml()+'<div class="onb-in"><b class="onb-t '+compCls("type",["title"])+'">'+TXH("aud_title")+'</b>'+
    audChoice(function(a){return' data-onb="'+a+'"'})+
    pipe("aud.extra","")+compHtml("button",{label:TXT("aud_skip"),kind:"text",attrs:' data-onb="skip"'})+'<small class="onb-note '+compCls("type",["caption"])+'">'+TXH("aud_note")+'</small></div>';d.tabIndex=-1;(host||ph).appendChild(d);d.focus({preventScroll:true})}
/* an answer: the same P.profile field the bar and Settings write (setProfile), then the point audience.asked */
ph.addEventListener("click",function(e){var b=e.target.closest("[data-onb]");if(!b)return;e.stopPropagation();var a=b.dataset.onb;P.profile.asked=true;setProfile("audience",a==="skip"?profileDefaults().audience:a);var o=ph.querySelector(".onb");if(o)o.remove();emit("audience.asked",P.profile.audience,a==="skip");renderAll(true)},true);
/* ----- Editor: App › Profiles (Who's exploring); Places › 4 · Audiences (coverage); the Guide script's time per step ----- */
/* App › 1.3 Screens (editor/tree.js): Onboarding's Who's exploring (where it is asked, Try) and Settings and You's audience words, each
   drawn alone (edPart) */
edPart("s8onb",function(){return comp("s8onb","asked once: Expert or Fun; Skip = the default (Expert)",row("Where to ask",pseg("D.app.onboarding.askAudience",AUD_WHERE.map(function(x){return x[0]}),AUD_WHERE.map(function(x){return x[1]})),"Where the one screen (two choices and Skip) is asked, once: At the app's start (the first pages ask it, after Hello: Guide › 7.4 The mascot speaks up › Sequences › First pages; the first card then does not), On the first card (the first time a card opens), or Never (every visitor is on the default audience, App › 1.1 › The visitor's defaults). Never again after an answer or a Skip; Settings and the profile bar can change it.")+
      pipe("s8onb.rows","")+row("Try",'<button class="del" type="button" data-onbtry="1">Show it now</button>',"")+ownbar("s8onb")+ownPanels("s8onb"))});
edPart("s8set",function(){return comp("s8set","in the visitor's Settings: who's exploring, the Depth, the theme, light or dark, the text size, motion",ownbar("s8set")+ownPanels("s8set"))});
/* Detail Card › 4.7 See it as: the chips a visitor picks during the visit (audiences/lenses.js fills it) */
on("edCard.html",function(h){var sec=fo("s8","See it as",["new","NEW"],'<div class="note">Who is visiting (the audiences, their time, Who\'s exploring) is the App tab\'s Profiles.</div>',1);
  var d=document.createElement("div");d.innerHTML=h;var g=d.querySelector('[data-fo="s7"]');if(g)g.insertAdjacentHTML("afterend",sec);else{var i=d.innerHTML.lastIndexOf('<div class="json">');d.innerHTML=d.innerHTML.slice(0,i)+sec+d.innerHTML.slice(i)}
  return d.innerHTML});
/* ----- the tags in the Editor (EDITOR_INDEX §1.4 "Shown"): one widget, editor/kit.js kTags, in each item's own foldout, drawn by its
   owner (a block's and a story row's by 3.3.7's foldouts, editor/marker-tab.js; a step's in 3.3.8 by guide/tour.js; a place's in 3.3.1
   here); the passive chip on a restricted item's line and the line dimmed, with the reason, when the scope bar's Visit length ·
   Audience leaves it out ----- */
/* a place's tags: Places › 3.3.1 Identity of the open POI (editor/tree.js places the part) */
function tagPlaceNow(){return byId(D.wall.wallPois||[],ui.m&&ui.m.poi||"painting")}
edPart("tags:place",function(){var p=tagPlaceNow();return p?kTagsRow(p,"p:"+p.id):""});
/* a chip of the tags: the one write (scopeTagSet), one Undo step (the Editor's write point), the phone at once */
ed.addEventListener("click",function(e){var b=e.target.closest("[data-tag]");if(!b)return;e.stopPropagation();e.preventDefault();if(b.disabled)return;var q=b.dataset.tag.split("|"),it=tagItem(q[0]);
  if(q[1]==="imp"||q[1]==="more"||b.closest(".kimp"))ui.impOpen=null;if(it&&scopeTagSet(it,q[1],q[2]))renderAll(true);else renderEditor()},true);
/* the importance dropdown (editor/kit.js kImp): click 1 opens its table (one open at a time), click 2 picks (above); on a collapsed row
   it never opens the row. The keyboard in the open table: a digit picks (0 = 10), the arrows move, Escape closes */
ed.addEventListener("click",function(e){var b=e.target.closest("[data-impopen]");if(!b){if(ui.impOpen&&!e.target.closest(".kimp")){ui.impOpen=null;renderEditor()}return}e.stopPropagation();e.preventDefault();
  ui.impOpen=ui.impOpen===b.dataset.impopen?null:b.dataset.impopen;renderEditor();var c=ed.querySelector('.kimp__tbl [aria-selected="true"]')||ed.querySelector(".kimp__tbl .kimp__c");if(c)c.focus({preventScroll:true})},true);
ed.addEventListener("keydown",function(e){if(!ui.impOpen)return;var tbl=e.target.closest&&e.target.closest(".kimp__tbl");if(!tbl&&!(e.target.closest&&e.target.closest("[data-impopen]")))return;
  var cs=[].slice.call(ed.querySelectorAll(".kimp__tbl .kimp__c")),i=cs.indexOf(document.activeElement);
  if(e.key==="Escape"){e.preventDefault();var k=ui.impOpen;ui.impOpen=null;renderEditor();var ch=ed.querySelector('[data-impopen="'+k.replace(/"/g,'\\"')+'"]');if(ch)ch.focus({preventScroll:true});return}
  if(/^[0-9]$/.test(e.key)){e.preventDefault();var c=cs[(+e.key||10)-1];if(c)c.click();return}
  if(e.key==="ArrowRight"||e.key==="ArrowDown"){e.preventDefault();if(cs.length)cs[Math.min(cs.length-1,i+1)].focus()}else if(e.key==="ArrowLeft"||e.key==="ArrowUp"){e.preventDefault();if(cs.length)cs[Math.max(0,i-1)].focus()}},true);
ed.addEventListener("click",function(e){var t=e.target.closest("[data-onbtry]");if(!t)return;e.stopPropagation();audWhereShow()},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.app\\.onboarding\\.askAudience|D\\.app\\.audiences\\.\\w+\\.(character|mascotLife)"));
/* each row's demo: the card as that audience sees it; the first-card question */
/* Where to ask (and its Try): where the question appears now. At the app's start: the first pages from Who's exploring (Guide › Guidance ›
   First pages); On the first card: the card's screen; Never: no question, a chip says so */
function audWhereShow(){var w=D.app.onboarding.askAudience;P.profile.asked=false;
  if(w==="start"){gdPagesPreview(chooseRun(true).filter(function(id){return id.split(":@")[1]===chsPageOf("audience")})[0]||"pg_choose");return}
  if(w==="never"){P.profile.asked=true;goScreen("main",{stop:"half"});renderPhone(false);gdChip("Where to ask · Never: no question, every visitor is "+AUDN[D.app.defaultAudience]);setTimeout(function(){gdChip(null)},3200);return}
  goScreen("main");if(ui.stop==="closed"||ui.stop==="peek")sheetTo("half");renderPhone(false)}
rowDemos({"D.app.onboarding.askAudience":{stop:"half",act:function(){audWhereShow()},ring:".onb|.gdchip|[data-chsq=\"audience\"]"}});
/* the card's More about this place (round P10.7t): the prepared blocks open in place, in the author's order, for this card and visit */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-cardmore]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");
  cardMoreOpen(scopeNow());renderPhone(true);emit("card.more",ui.m&&ui.m.poi||"painting")},true);
