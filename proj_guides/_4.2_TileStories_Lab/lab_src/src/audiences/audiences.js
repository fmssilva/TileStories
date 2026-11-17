/* Audiences: Who's exploring (the one question: Family, Explorer, Expert, Skip), the texts written per audience (one entry per field and
   audience, Draft with AI) and the guide's steps per time. The model itself (P.profile, D.app.audiences, D.app.times, the resolution)
   is core/profile.js; the definitions' rows are App › Profiles (editor/app-tab.js), which this module fills with Who's exploring.
   Each audience's Guidance preset (App › Profiles › Audience › Guidance preset: Family → Family, Explorer → First visit, Expert → Expert):
   the audience set (Who's exploring, Settings, the profile bar) is the point audience.set, which the guidance joins to write that preset
   (guidance/service.js). Unity: AudienceSettings.guidancePreset, a GuidancePreset reference.
   Where Who's exploring is asked (D.app.onboarding.askAudience: At the app's start / On the first card / Never: Explorer). At the app's
   start the first pages ask it (guidance's First pages › Who's exploring shows this same screen: onbShow(host), no copy) and the first card
   does not; On the first card, the card's own screen; Never, neither asks. An answer (a choice or Skip) is the point audience.asked.
   Unity: AudienceSettings.whereToAsk (an enum), read by the OnboardingController and the first card */
COMP.s8onb=["Profiles","Who's exploring"];COMP.s8set=["Profiles","Audience in Settings"];COMP.s8look=["Profiles","Audience"];
FOCUS.s8onb=["card",".hero","half"];FOCUS.s8set=["card",".hero","half"];FOCUS.s8look=["story",'[data-ref="r:r2"]',"full"];
/* where Who's exploring is asked (round 8): the first pages, the first card, or never (every visitor an Explorer) */
var AUD_WHERE=[["start","At the app's start"],["card","On the first card"],["never","Never (Explorer)"]];
/* ----- overrides: stored apart from the texts (the texts keep only their languages), one entry per field and audience ----- */
D.words.ov={};
function hashOf(o){var s=JSON.stringify([o&&o.en||"",o&&o.pt||""]),h=0;for(var i=0;i<s.length;i++)h=(h*31+s.charCodeAt(i))|0;return String(h)}
/* the fields an audience can change: the story's texts and the guide's words, each with its default object */
function ovFields(){var out=[];D.poi.story.forEach(function(r){if(r.c&&r.c.text&&typeof r.c.text==="object")out.push({id:"r:"+r.id,get:r.c.text,label:"Story · "+(KIND[r.kind]?KIND[r.kind].n:r.kind)+" · "+String(Lbase(r.c.text)).slice(0,38)+"…",ref:"r:"+r.id})});
  (ui.fullSteps||D.tour.guideSteps).forEach(function(st,j){if(st.text)out.push({id:"g:"+st.id,get:st.text,label:"Guide · step "+(j+1)+" · "+String(Lbase(st.text)).slice(0,34)+"…",ref:st.ref})});return out}
var OVMAP=null;function ovMap(){OVMAP=new Map();ovFields().forEach(function(f){OVMAP.set(f.get,f.id)})}
function ovEntry(id,a){return D.words.ov[id]&&D.words.ov[id][a]||null}
function ovState(id,a){var e=ovEntry(id,a);if(a==="explorer"||!e)return"inherited";if(e.source==="ai"&&!e.reviewed)return"draft";var f=ovFields().filter(function(x){return x.id===id})[0];return f&&e.basedOn!==hashOf(f.get)?"stale":"over"}
function setOv(id,a,text,source,reviewed){var f=ovFields().filter(function(x){return x.id===id})[0];D.words.ov[id]=D.words.ov[id]||{};D.words.ov[id][a]={text:text,source:source||"human",reviewed:reviewed!==false,basedOn:f?hashOf(f.get):""}}
/* the content in the visitor's language: the audience's own words for this field when it has them (reviewed), else the default's */
on("L.answer",function(o,f){if(o&&typeof o==="object"&&audienceNow()!=="explorer"){if(!OVMAP)ovMap();var id=OVMAP.get(o);if(id){var e=ovEntry(id,audienceNow());if(e&&!(e.source==="ai"&&!e.reviewed)&&e.text[langNow().lang])return e.text[langNow().lang]}}});
/* the demo point: Family and Expert words for the story's first paragraph and the guide's welcome; an AI draft to review; a stale one */
(function(){ovMap();
  setOv("r:r2","family",T("King Manuel thought his castle on the hill was too small. So around 1500 he built a new palace right by the river, and filled it with the riches the ships brought back from India!","O rei D. Manuel achava o castelo no monte pequeno demais. Por isso, por volta de 1500, construiu um palácio novo mesmo junto ao rio, e encheu-o com as riquezas que os navios traziam da Índia!"));
  setOv("r:r2","expert",T("Around 1500 Manuel I moved the court from the castle on the hill down to the river front, beside the docks, and paid for the new palace with the wealth of the India voyages: the crown now lived where its trade arrived.","Por volta de 1500, D. Manuel I mudou a corte do castelo no monte para a frente ribeirinha, junto às docas, e pagou o novo paço com a riqueza das viagens à Índia: a coroa passava a viver onde o seu comércio chegava."));
  setOv("g:g0","family",T("Hi! I'm {name}. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?","Olá! Sou o {name}. Reis e rainhas viveram aqui, junto ao rio, durante muito tempo. Queres ver o palácio deles?"));
  setOv("g:g0","expert",T("The Ribeira Palace: the royal residence for about two and a half centuries, until the earthquake of 1755. Let us go through what is known of it.","O Paço da Ribeira: residência real durante cerca de dois séculos e meio, até ao terramoto de 1755. Vejamos o que se sabe dele."));
  setOv("r:r9","family",T("Then one morning in 1755 a huge earthquake shook Lisbon, and the palace was lost.","Até que, numa manhã de 1755, um grande terramoto abanou Lisboa, e o palácio perdeu-se."),"ai",false);
  setOv("r:r4","expert",T("Later kings kept adding to it; under Philip I the river front gained a new wing and its corner tower.","Os reis seguintes foram-lhe acrescentando partes; com Filipe I, a frente do rio ganhou uma ala nova e o seu torreão."));D.words.ov["r:r4"].expert.basedOn="an older default"})();
/* the guide's steps per time: a step may be left out on a short tour (Quick), or told only on a deep one (Deep) */
(function(){var by=function(id){return byId(D.tour.guideSteps,id)};if(by("g5"))by("g5").len="notquick";if(by("g8"))by("g8").len="notquick";var j=D.tour.guideSteps.findIndex(function(s){return s.id==="g7"});
  if(j>=0&&!by("g7x"))D.tour.guideSteps.splice(j+1,0,{id:"g7x",view:"story",ref:"r:r9",act:"show",len:"deep",text:T("What was lost with it: the library of some seventy thousand books and the royal archive, burnt in the fire that followed the earthquake.","O que se perdeu com ele: a biblioteca de cerca de setenta mil livros e o arquivo real, queimados no incêndio que se seguiu ao terramoto.")})})();
function stepFits(st){var t=timeDef(),ok=!audienceDef().hidden[st.ref]&&(st.len==="deep"?t.deepDive:st.len==="notquick"?!t.shortTour:true);return pipe("stepFits.ok",ok,st)}
on("startTour.before",function(){if(!ui.howSaved&&!ui.fullSteps){ui.fullSteps=D.tour.guideSteps;D.tour.guideSteps=ui.fullSteps.filter(stepFits)}ovMap()});
on("stopTour.after",function(){if(ui.fullSteps){D.tour.guideSteps=ui.fullSteps;ui.fullSteps=null}});
/* ----- the card for an audience: its ornaments, its hidden blocks (its look, roundness and density are theme picks: core/profile.js) ----- */
on("renderPhone.before",function(keep,cx){var a=cx.aud=audienceNow(),A=D.app.audiences[a];
  /* the audience set, or its Guidance preset changed: the guidance writes that preset (audience.set) */
  var gp=a+"|"+(A.guidancePreset||"");if(ui.audGd!==gp){ui.audGd=gp;emit("audience.set",a,A.guidancePreset)}ovMap()});on("renderPhone.after",function(keep,cx){var a=cx.aud;
  var A=D.app.audiences[a];PROFILE_AUDIENCES.forEach(function(x){ph.classList.toggle("aud-"+x,x===a&&x!=="explorer")});
  ph.dataset.orn=A.ornaments;
  var hide=A.hidden||{};scr.querySelectorAll("[data-ref]").forEach(function(el){var h=!!hide[el.dataset.ref];el.classList.toggle("audhidden",h)});
  var ask=D.app.onboarding.askAudience==="card"&&!P.profile.asked&&ui.view==="card"&&ui.stop!=="closed"&&ui.stop!=="peek",ob=ph.querySelector(".onb:not(.onb-start)");if(!ask&&ob)ob.remove();else if(ask&&!ob)onbShow()});
/* ----- the first card: "Who's exploring today?" One screen, three choices, Skip = Explorer ----- */
var AUDICON={family:'<svg viewBox="0 0 40 40" aria-hidden="true"><circle cx="14" cy="11" r="5"/><circle cx="28" cy="15" r="4"/><path d="M5 34c0-7 4-12 9-12s9 5 9 12M21 34c0-6 3-10 7-10s7 4 7 10"/></svg>',
  explorer:'<svg viewBox="0 0 40 40" aria-hidden="true"><circle cx="20" cy="20" r="14"/><path d="M25 15l-3 8-7 2 3-8z"/></svg>',
  expert:'<svg viewBox="0 0 40 40" aria-hidden="true"><circle cx="17" cy="17" r="10"/><path d="M24.5 24.5L34 34M12 17h10M17 12v10"/></svg>'};
/* host: the first pages' layer (Where to ask = At the app's start): the same screen, drawn there (onb-start) */
function onbShow(host){ph.querySelectorAll(".onb").forEach(function(o){o.remove()});var d=document.createElement("div");d.className="onb"+(host?" onb-start":"");d.setAttribute("role","dialog");d.setAttribute("aria-modal","true");d.setAttribute("aria-label",TXT("aud_title"));
  d.innerHTML='<div class="onb-in"><b class="onb-t">'+TXH("aud_title")+'</b>'+PROFILE_AUDIENCES.map(function(a){return'<button type="button" class="onb-c onb-'+a+'" data-onb="'+a+'" aria-pressed="'+(audienceNow()===a)+'"><span class="onb-ic">'+AUDICON[a]+'</span><span class="onb-tx"><strong>'+TXH("aud_"+a)+'</strong><small>'+TXH("aud_"+a+"_line")+'</small></span></button>'}).join("")+
    '<button type="button" class="onb-skip" data-onb="skip">'+TXH("aud_skip")+'</button><small class="onb-note">'+TXH("aud_note")+'</small></div>';d.tabIndex=-1;(host||ph).appendChild(d);d.focus({preventScroll:true})}
/* an answer: the same P.profile field the bar and Settings write (setProfile), then the point audience.asked */
ph.addEventListener("click",function(e){var b=e.target.closest("[data-onb]");if(!b)return;e.stopPropagation();var a=b.dataset.onb;P.profile.asked=true;setProfile("audience",a==="skip"?"explorer":a);var o=ph.querySelector(".onb");if(o)o.remove();emit("audience.asked",P.profile.audience,a==="skip");renderAll(true)},true);
/* ----- Editor: App › Profiles (Who's exploring); Specific Marker > 4 · Audiences (coverage); the Guide script's time per step ----- */
var AUDN={family:"Family",explorer:"Explorer",expert:"Expert"};
/* App › Profiles (editor/app-tab.js): Who's exploring (where it is asked, Try) and the visitor's Settings rows, with their words */
on("appProfiles.html",function(h){return h+comp("s8onb","asked once: Family, Explorer or Expert; Skip = Explorer",row("Where to ask",pseg("D.app.onboarding.askAudience",AUD_WHERE.map(function(x){return x[0]}),AUD_WHERE.map(function(x){return x[1]})),"Where the one screen (three choices and Skip) is asked, once: At the app's start (the first pages ask it, after Hello: Guide › 4 · The mascot speaks up › Sequences › First pages; the first card then does not), On the first card (the first time a card opens), or Never (every visitor is an Explorer). Never again after an answer or a Skip; Settings and the profile bar can change it.")+
      row("Try",'<button class="del" type="button" data-onbtry="1">Show it now</button>',"")+ownbar("s8onb")+ownPanels("s8onb"))+
    comp("s8set","in the visitor's Settings: who's exploring, the time, the look, light or dark, the text size, motion",ownbar("s8set")+ownPanels("s8set"))});
/* Detail Card › 6 · See it as: the chips a visitor picks during the visit (audiences/lenses.js fills it) */
on("edCard.html",function(h){var sec=fo("s8",'<span class="acct">6 · See it as</span> <span class="sub">· the topics a visitor picks on the card (who is visiting: App › Profiles)</span>',["new","NEW"],'<div class="note">Who is visiting (the audiences, their time, Who\'s exploring) is the App tab\'s Profiles.</div>',1);
  var d=document.createElement("div");d.innerHTML=h;var g=d.querySelector('[data-fo="s7"]');if(g)g.insertAdjacentHTML("afterend",sec);else{var i=d.innerHTML.lastIndexOf('<div class="json">');d.innerHTML=d.innerHTML.slice(0,i)+sec+d.innerHTML.slice(i)}
  return d.innerHTML});
var OVLAB={inherited:"Inherited",over:"Own words",stale:"Check: the default changed",draft:"AI draft · to review",hidden:"Hidden"};
function blockRefs(){var out=[];(D.poi.card||[]).forEach(function(b){out.push({ref:"b:"+b.id,label:(b.kind||"Block")+" · "+b.id.replace(/^b_/,"")})});return out}
on("edMarker.html",function(h0){var d=document.createElement("div");d.innerHTML=h0;
  var fs=ovFields(),tot={family:0,expert:0},sel=ui.sel.ov||"";
  var t='<div class="note">What each audience reads on this point. Explorer is the default; Family and Expert inherit it field by field until a field gets its own words. A tap on a cell opens it.</div><table class="tbl cov"><thead><tr><th>Field</th>'+PROFILE_AUDIENCES.map(function(a){return'<th>'+AUDN[a]+'</th>'}).join("")+'</tr></thead><tbody>';
  fs.forEach(function(f){t+='<tr><td>'+esc(f.label)+'</td>'+PROFILE_AUDIENCES.map(function(a){var st=a==="explorer"?"default":ovState(f.id,a);if(st!=="inherited"&&st!=="default")tot[a]++;
      return'<td><button type="button" class="covc '+st+(sel===f.id+"|"+a?" sel":"")+'" data-ovc="'+f.id+'|'+a+'">'+(st==="default"?"Default":OVLAB[st])+'</button></td>'}).join("")+'</tr>';
    if(sel.indexOf(f.id+"|")===0){var a=sel.split("|")[1];if(a!=="explorer")t+='<tr class="slot"><td colspan="4">'+ovEditor(f,a)+'</td></tr>'}});
  t+='<tr><td><b>Own words</b></td><td></td><td>'+tot.family+' of '+fs.length+'</td><td>'+tot.expert+' of '+fs.length+'</td></tr></tbody></table>';
  t+='<div class="note">Blocks shown to each audience:</div><table class="tbl cov"><thead><tr><th>Block</th>'+PROFILE_AUDIENCES.map(function(a){return'<th>'+AUDN[a]+'</th>'}).join("")+'</tr></thead><tbody>'+
    blockRefs().map(function(b){return'<tr><td>'+esc(b.label)+'</td>'+PROFILE_AUDIENCES.map(function(a){var h=!!D.app.audiences[a].hidden[b.ref];return'<td><button type="button" class="covc '+(h?"hidden":"default")+'" data-ovh="'+b.ref+'|'+a+'">'+(h?"Hidden":"Shown")+'</button></td>'}).join("")+'</tr>'}).join("")+'</tbody></table>';
  var sec=fo("m4","4 · Audiences",["new","NEW"],t,1);var i=d.innerHTML.lastIndexOf('<div class="json">');var html=i<0?d.innerHTML+sec:d.innerHTML.slice(0,i)+sec+d.innerHTML.slice(i);
  d.innerHTML=html;var st=ui.sel.gstep&&byId(ui.fullSteps||D.tour.guideSteps,ui.sel.gstep),slot=st&&d.querySelector('[data-pick="gstep"][data-id="'+cssq(st.id)+'"] + tr.slot td:last-child');
  if(slot)slot.insertAdjacentHTML("afterbegin",row("Time",kSelectTag('data-glen="'+st.id+'"')+[["","Every time"],["notquick","Not on Quick"],["deep","Deep only"]].map(function(o){return'<option value="'+o[0]+'"'+((st.len||"")===o[0]?" selected":"")+'>'+o[1]+'</option>'}).join("")+'</select>',"Which times tell this step: every one, all but Quick (App › Profiles › Time › A short tour), or Deep only (Deep dive)."));
  return d.innerHTML});
/* one override open: the default beside it, its words per language, Back to the default, Draft with AI (flags new names, dates and numbers), Reviewed */
function newTokens(draft,base){var have=(" "+[base.en,base.pt].join(" ")+" ").toLowerCase(),out=[];
  /* a number anywhere, or a capitalised word that does not start its sentence, which the default does not have */
  String(draft).split(/(?<=[.!?])\s+/).forEach(function(sen){(sen.match(/[\p{L}\p{N}][\p{L}\p{N}'’-]*/gu)||[]).forEach(function(w,i){if((/^\d/.test(w)||(i>0&&/^\p{Lu}/u.test(w)))&&have.indexOf(w.toLowerCase())<0&&out.indexOf(w)<0)out.push(w)})});return out}
function ovEditor(f,a){var e=ovEntry(f.id,a),st=ovState(f.id,a),txt=e?e.text:{en:"",pt:""};
  var flags=e&&e.source==="ai"?newTokens([txt.en,txt.pt].join(" "),f.get):[];
  return'<div class="ovx"><div class="ovcol"><small>Default (Explorer)</small><p>'+esc(f.get.en||"")+'</p><p class="uses">'+esc(f.get.pt||"")+'</p></div><div class="ovcol"><small>'+AUDN[a]+(e&&e.source==="ai"?" · AI draft":"")+'</small>'+
    kAreaTag('rows="3" data-ovt="'+f.id+'|'+a+'|en" placeholder="(inherits the default)"')+esc(txt.en||"")+'</textarea>'+kAreaTag('rows="3" data-ovt="'+f.id+'|'+a+'|pt" placeholder="(herda o default)"')+esc(txt.pt||"")+'</textarea>'+
    (flags.length?'<div class="ovflag" role="note">Not in the default: <b>'+flags.map(esc).join("</b>, <b>")+'</b>. Check each before it ships.</div>':"")+
    (st==="stale"?'<div class="ovflag">The default changed after these words were written.</div>':"")+
    '<div class="btnrow">'+(e?'<button class="ubtn sm" type="button" data-ovback="'+f.id+'|'+a+'">Back to the default</button>':"")+'<button class="ubtn sm" type="button" data-ovai="'+f.id+'|'+a+'">'+(ui.ovBusy===f.id+"|"+a?"Drafting…":"Draft with AI")+'</button>'+
    (e&&e.source==="ai"?'<span class="ovrev">'+onOffKey("data-ovrev",f.id+"|"+a,e.reviewed,["Reviewed","Not yet"])+' it can ship</span>':"")+(st==="stale"?'<button class="ubtn sm" type="button" data-ovok="'+f.id+'|'+a+'">Still right</button>':"")+'</div></div></div>'}
var AUDBRIEF={family:"a family with children of about 6 to 12: warm and playful, short sentences, simple words",expert:"an expert visitor (a historian): precise and sober, dense, with the period's proper terms"};
function ovDraft(id,a){var f=ovFields().filter(function(x){return x.id===id})[0];if(!f)return;if(!sampleFn){ui.ovNote="AI is not available here (it runs inside the published Lab).";renderEditor();return}
  ui.ovBusy=id+"|"+a;renderEditor();
  var prompt="Rewrite this heritage text for "+AUDBRIEF[a]+". Use ONLY facts that are in the text: add no names, dates, numbers, places or events. Keep it about the same length or shorter. Return JSON only: {\"en\":\"...\",\"pt\":\"...\"} with pt in European Portuguese.\n\nEN: "+(f.get.en||"")+"\nPT: "+(f.get.pt||"");
  sampleFn(prompt,{modelTier:"quick"}).then(function(r){var j=null;try{j=JSON.parse(String(r.text).replace(/^[^{]*/,"").replace(/[^}]*$/,""))}catch(x){}
    ui.ovBusy=null;if(j&&(j.en||j.pt))setOv(id,a,{en:j.en||"",pt:j.pt||""},"ai",false);else ui.ovNote="The draft could not be read; try again.";renderEditor()}).catch(function(){ui.ovBusy=null;ui.ovNote="The AI could not answer; try again.";renderEditor()})}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-ovc],[data-ovh],[data-ovback],[data-ovai],[data-ovok],[data-onbtry]");if(!t)return;e.stopPropagation();var q;
  if(t.dataset.onbtry){audWhereShow();return}
  if(t.dataset.ovc){q=t.dataset.ovc;ui.sel.ov=ui.sel.ov===q?"":q;renderEditor();return}
  if(t.dataset.ovh){q=t.dataset.ovh.split("|");var h=D.app.audiences[q[1]].hidden;if(h[q[0]])delete h[q[0]];else h[q[0]]=1;renderAll(true);return}
  if(t.dataset.ovback){q=t.dataset.ovback.split("|");delete D.words.ov[q[0]][q[1]];renderAll(true);return}
  if(t.dataset.ovok){q=t.dataset.ovok.split("|");var f=ovFields().filter(function(x){return x.id===q[0]})[0];D.words.ov[q[0]][q[1]].basedOn=hashOf(f.get);renderEditor();return}
  if(t.dataset.ovai){q=t.dataset.ovai.split("|");ovDraft(q[0],q[1])}},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.ovt)return;e.stopImmediatePropagation();var q=t.dataset.ovt.split("|"),en=ovEntry(q[0],q[1]);
  if(!en){setOv(q[0],q[1],{en:"",pt:""},"human",true);en=ovEntry(q[0],q[1])}en.text[q[2]]=t.value;if(!en.text.en&&!en.text.pt)delete D.words.ov[q[0]][q[1]];clearTimeout(ui.ovT);ui.ovT=setTimeout(function(){renderPhone(true)},250)},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset)return;if(t.dataset.ovrev){e.stopImmediatePropagation();var q=t.dataset.ovrev.split("|");ovEntry(q[0],q[1]).reviewed=t.checked;renderAll(true);return}
  if(t.dataset.glen){e.stopImmediatePropagation();var st=byId(ui.fullSteps||D.tour.guideSteps,t.dataset.glen);if(t.value)st.len=t.value;else delete st.len}},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.app\\.onboarding\\.askAudience|D\\.app\\.audiences\\.\\w+\\.(guidancePreset|character|mascotLife|hidden)|D\\.app\\.times\\."));
/* each row's demo: the card as that audience sees it; the first-card question */
/* Where to ask (and its Try): where the question appears now. At the app's start: the first pages from Who's exploring (Guide › Guidance ›
   First pages); On the first card: the card's screen; Never: no question, a chip says so */
function audWhereShow(){var w=D.app.onboarding.askAudience;P.profile.asked=false;
  if(w==="start"){gdPagesPreview("pg_aud");return}
  if(w==="never"){P.profile.asked=true;goScreen("card",{stop:"half"});renderPhone(false);gdChip("Where to ask · Never: no question, every visitor is an Explorer");setTimeout(function(){gdChip(null)},3200);return}
  goScreen("card");if(ui.stop==="closed"||ui.stop==="peek")sheetTo("half");renderPhone(false)}
rowDemos({"D.app.onboarding.askAudience":{stop:"half",act:function(){audWhereShow()},ring:".onb|.gdchip"}});
/* an audience's Guidance preset: that preset simulated (Guide › 6 · Preview & Test › Simulate a visit), two visit-minutes ×10 on the wall */
rowDemos(PROFILE_AUDIENCES.reduce(function(m,a){m["D.app.audiences."+a+".guidancePreset"]={wall:true,act:function(){gdDemoAudPreset(a)},ringAfter:600,ring:".gdchip|.gdbub"};return m},{}));
