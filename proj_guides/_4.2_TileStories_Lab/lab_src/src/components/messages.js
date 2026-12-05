/* Messages, badges, progress (merge P3.2; COMPONENT_MAP §2.1 rows 14-16; W's toast, .ds-banner, dsBadge, .ds-dot, .ds-prog). A toast
   confirms (one at a time, at the bottom or the top: F17); a banner guides, with one or two text actions (F16: Continue and Start again);
   an app-state notice (form system, round M2) is solid with its status colour on its edge, docked under the search (sysNotice);
   a badge counts or names a state (accent, soft, and correct for answers only: F18; Draft is the soft one, F19 dropped); a tag names a
   picture (over-media: the plate by default, the dark glass on the hero's shade: F20); progress is a bar, dots (F21), segments (F22),
   a ring (F23: progress only, never Status' condition rings), a countdown (F24) or words (F28). Unity: Components/ToastView (new, its own
   layer), Components/BadgeView (new), Components/ProgressView (new; the ring a Painter2D arc). */
var KIT_MSG={saved:T("Saved to your favourites","Guardado nos favoritos"),showT:T("Show a toast","Mostrar um aviso"),offline:T("You are offline. Pictures will load later.","Está sem rede. As imagens carregam mais tarde."),
  retry:T("Retry","Tentar de novo"),failed:T("The pictures did not load.","As imagens não carregaram."),paused:T("Tour paused at stop 3 of 7.","Visita em pausa na paragem 3 de 7."),again:T("Start again","Recomeçar"),cont:T("Continue","Continuar"),
  verified:T("Verified","Verificado"),draft:T("Draft","Rascunho"),seen:T("Seen","Visto"),right:T("Right","Certo"),wrong:T("Not quite","Ainda não"),of3:T("3 of 3","3 de 3"),then:T("Then","Antes"),now:T("Now","Agora"),
  ready:T("Getting the wall ready","A preparar a parede"),answer:T("Answer before the bar runs out","Responda antes de a barra acabar"),
  start:T("Start","Começar"),cueTip:T("Jump to any part","Salte para qualquer parte"),of:T("{n} of {m}","{n} de {m}"),question:T("Question {n} of {m}","Pergunta {n} de {m}"),
  dim:T("More light, please","Mais luz, por favor"),photo:T("Visit with the wall photo, no AR","Visitar com a foto da parede, sem RA"),keep:T("Keep AR on","Manter a RA"),close:T("Close","Fechar")};
// "2 of 4" in the visitor's language
function kitOf(n,m,w){return L(w||KIT_MSG.of).replace("{n}",fmtNum(n)).replace("{m}",fmtNum(m))}

/* ----- Toast and banner ----- */
componentDef("message",{name:"Toast and banner",family:"messages",cls:"ts-message",unity:"ToastView (new) on its own layer, over the sheet and under the dialogs",
  options:[fxPickOption("enter","enter_panel","Entrance"),{key:"cue",label:"Cue surface",values:["ink","glass"],labels:["Ink","Glass"],def:"ink",help:"A card cue told by a message (the Navigation Bar's tip, every cue that uses one): Ink, the inverse surface (dark in light mode, light in dark mode), so a cue stands out from a status message (call 25 G18). Glass: the toast's own light glass. Status toasts are always glass."},
    {key:"place",label:"Toasts appear",values:["bottom","top"],labels:["At the bottom","At the top"],def:"bottom",help:"Where a toast shows: at the bottom, above the bar (W), or at the top, for screens whose bottom the dock or a sheet holds (F17)."},
    {key:"action",label:"Action button",source:"configured:button",def:"text",help:"The button a toast's, a banner's and a notice's actions are drawn with (Retry, Continue, Undo): one of 1.2.4's configured buttons (Text by default). + New… makes a named copy of the one picked and opens it in 1.2.4."},
    {key:"choice",label:"A notice's two choices",values:["stack","row"],labels:["Stacked","One row"],def:"row",help:"A notice that offers a choice of two (round V1e: an AR notice, the wall's photo or Keep AR on): One row (the default): both under the words, the grey one on the left, the main one on the right. Stacked: the grey choice under the words across the notice, the main one under it on the right."},
    {key:"notice",label:"App-state notices",values:["disc","edge","tile"],labels:["Status disc","Edge strip","Icon tile"],def:"disc",help:"How a notice about the app itself looks (offline, slow network, back online, the flat wall, the wall out of view, the pack offer): the system family: a solid inverse plate (dark in light mode, light in dark mode), sans, straight, never glass, never serif, never drawn, docked under the search or over the bar, so it never reads as a place's label or the story. Status disc (the default): the status icon in a round disc of its colour. Edge strip: its colour as a strip down the left edge and on the icon. Icon tile: the icon in a small square of its colour. Their colours: the theme's --ts-system-* roles."}],
  /* V7b: the tones (an app-state notice's: Info, Success, Warning, Error), each its colour, its mark and its words: never colour alone */
  variants:{kinds:[["info","Info","info"],["ok","Success","positive"],["warn","Warning","warning"],["error","Error","destructive"]],states:["normal"]},
  sample:function(v){return{form:"system",tone:v.kind,icon:{info:"info",ok:"check",warn:"cloud",error:"close"}[v.kind],text:L({info:KIT_MSG.ready,ok:KIT_MSG.verified,warn:KIT_MSG.offline,error:KIT_MSG.failed}[v.kind]),actions:v.kind==="error"?[L(KIT_MSG.retry)]:null}},
  props:[["form","toast (it confirms; it goes by itself) / banner (it guides; it stays) / system (an app-state notice: solid, its status colour on its edge, docked by sysNotice)"],["tone","system: info / warn / ok / error (its status colour)"],["compact","system: one line, a small mark (a button when it opens more)"],["icon","an icon before the words"],["actions","a banner's one or two text buttons (F16); a toast's offer (Continue, Undo), with a quieter line under it"],["cue","a card cue's message: it takes the Cue surface (G18)"],["pick","system (round V1e): a choice of two under the words: a tonal (grey) secondary and a positive primary, laid out by A notice's two choices"],["close","system (round V1e): a × at the end of the words that closes it"]],
  // p: {form, icon, text, sub (a smaller line under the words), actions:[label | {label, kind, attrs, hook}], quiet:[the same, a quieter line under
  //    them], cue (a card cue: the Cue surface), stack (its offer a full row under the words), pick:[{label, attrs} secondary, {label, attrs} primary],
  //    close:{aria, attrs} (a ×), role (the host's: status / alertdialog), attrs, hook}
  html:function(p){var b=p.form==="banner",sy=p.form==="system",tag=sy&&p.button?"button":"div";
    /* its actions take the configured button the notice picks (V7b, the chain: Action button), unless the host names a kind */
    var pick=compPickProps("message","action"),act=function(a){return compHtml("button",typeof a==="string"?Object.assign({label:a},pick):Object.assign({},pick,a))};
    return'<'+tag+(tag==="button"?' type="button"':"")+' class="'+compCls("message",sy?["system","tone-"+(p.tone||"info"),p.compact?"compact":"",p.stack?"stack":"",p.pick?"pick":""]:[b?"banner":"toast",p.cue?"cue":"",p.actions&&!b?"acts":"",p.stack?"stack":""],p)+'"'+(tag==="button"?"":' role="'+(p.role||(b||sy?"status":"alert"))+'"')+(p.attrs||"")+'>'+(p.icon?'<span class="ts-message__icon">'+uiIcon(p.icon)+'</span>':"")+
      '<span class="ts-message__text">'+esc(p.text)+(p.sub?'<small class="ts-message__sub">'+esc(p.sub)+'</small>':"")+'</span>'+
      (p.actions?'<span class="ts-message__acts">'+p.actions.map(act).join("")+'</span>':"")+
      (p.close?'<button type="button" class="ts-message__x" aria-label="'+esc(p.close.aria)+'"'+(p.close.attrs||"")+'>'+uiIcon("close")+'</button>':"")+
      (p.pick?'<span class="ts-message__pick">'+compHtml("button",Object.assign({kind:"tonal",size:"s"},p.pick[0]))+compHtml("button",Object.assign({kind:"positive",size:"s"},p.pick[1]))+'</span>':"")+(p.quiet?'<span class="ts-message__quiet">'+p.quiet.map(act).join('<i class="ts-message__dot" aria-hidden="true"></i>')+'</span>':"")+'</'+tag+'>'},
  kit:function(){return kitRow("A toast · tap",'<div class="ts-kit__screen">'+compHtml("button",{label:L(KIT_MSG.showT),kind:"tonal",kit:"toast"})+
      (ui.kit.toast?'<div class="ts-message__place ts-message__place--'+compOpt("message","place")+'">'+compHtml("message",{form:"toast",icon:"check",text:L(KIT_MSG.saved)})+'</div>':"")+'</div>',"col")+
    kitRow("A card cue (G18: the Cue surface)",compHtml("message",{form:"toast",cue:true,text:L(KIT_MSG.cueTip)}),"col")+
    kitRow("App-state notices: warn, ok, info, a mark",compHtml("message",{form:"system",tone:"warn",icon:"cloud",text:L(KIT_MSG.offline),actions:[L(KIT_MSG.retry)]})+compHtml("message",{form:"system",tone:"ok",icon:"check",text:L(KIT_MSG.verified)})+
      compHtml("message",{form:"system",tone:"info",icon:"grid",compact:true,text:L(KIT_MSG.ready)}),"col")+
    kitRow("A notice with a choice of two and its × (round V1e: A notice's two choices)",compHtml("message",{form:"system",tone:"info",icon:"sun",text:L(KIT_MSG.dim),pick:[{label:L(KIT_MSG.photo)},{label:L(KIT_MSG.keep)}],close:{aria:L(KIT_MSG.close)}}),"col")+
    kitRow("Banners: one action, two (F16)",compHtml("message",{form:"banner",icon:"cloud",text:L(KIT_MSG.offline),actions:[L(KIT_MSG.retry)]})+compHtml("message",{form:"banner",text:L(KIT_MSG.paused),actions:[L(KIT_MSG.again),L(KIT_MSG.cont)]}),"col")}});
on("kit.button",function(arg){if(arg==="toast"){ui.kit.toast=!ui.kit.toast;return["message"]}});
/* the app-state notices' docks (round M2, the developer's review of 2026-12-01: they looked like place labels): one per screen edge, under
   the search (top) or over the bar (bottom); a host only hands its notice in (by its id in the one unprompted manager, services/unprompted.js),
   never draws its own place. The manager orders the dock (its class, then its priority: unpromptedDockOrder) and knows what shows: a
   system notice (a compact one a mark, never holding the offers back), or an offer the dock carries (the pack offer) in the one slot.
   Unity (PROPOSED): SystemNoticeDock, a column at the top and one at the foot of the screen layer, each notice a ToastView with the
   system class, fed by UnpromptedRegistry */
// Put one record's notice in a dock (html "" takes it out); cls: the host's own hook on its item; returns the item
function sysNotice(owner,where,html,cls){ph.querySelectorAll('.ts-sysdock > [data-sysown="'+owner+'"]').forEach(function(x){x.remove()});var w=null;
  if(html){var d=ph.querySelector(".ts-sysdock--"+where);if(!d){d=document.createElement("div");d.className="ts-sysdock ts-sysdock--"+where;ph.appendChild(d)}
    w=document.createElement("div");w.dataset.sysown=owner;w.className="ts-sysdock__item"+(cls?" "+cls:"");w.innerHTML=html;
    d.insertBefore(w,[].filter.call(d.children,function(c){return unpromptedDockOrder(c.dataset.sysown,owner)>0})[0]||null)}
  var rec=UNPROMPTED[owner];if(!rec)throw new Error("No unprompted record "+owner+" (unpromptedDef)");
  if(unpromptedSystem(rec))unpromptedNotice(owner,!!html,/ts-message--compact/.test(html||""));else if(!!html!==(ui.unp.showing===owner))unpromptedAfter(owner,html?"shown":"ended");
  ph.querySelectorAll(".ts-sysdock").forEach(function(d){if(!d.children.length)d.remove()});return w}

/* ----- Badge and tag ----- */
componentDef("badge",{name:"Badge and tag",family:"messages",cls:"ts-badge",unity:"BadgeView (new): ts-el-video__badge, nav-item__count, card-sources__chip--verified / --draft folded in",
  options:[{key:"tag",label:"Tags on a picture",values:["plate","glass"],labels:["Plate","Dark glass"],def:"plate",
    help:"Small labels on a picture (3D, 2:10, Then / Now). Plate: the tag ground, which follows the mode (Unity's labels today, F20). Dark glass: the hero's dark glass, the same in both modes. A tag on the hero's shade always takes the dark glass (its host picks it)."}],
  /* V7b: + Warning and Error (their fill and their mark) */
  variants:{kinds:[["accent","Accent","main"],["soft","Soft","tonal"],["correct","Correct","positive"],["warning","Warning","warning"],["error","Error","destructive"]],states:["normal"]},
  sample:function(v){return{text:L({accent:KIT_MSG.verified,soft:KIT_MSG.draft,correct:KIT_MSG.right,warning:KIT_MSG.draft,error:KIT_MSG.wrong}[v.kind]),tone:v.kind}},
  props:[["tone","accent / soft / correct (F18: answers only) / warning / error"],["form","badge / count dot / tag on a picture"],["surface","over-media: the host's pick for a tag on the hero's shade"]],
  // p: {text, tone, dot, tag, glass}
  html:function(p){var mods=p.tag?["tag",p.glass?"glass":""]:p.dot?["dot"]:[p.tone||"accent"],mk={correct:"check",warning:"info",error:"close"}[p.tone];
    return'<span class="'+compCls("badge",mods)+'">'+(mk&&!p.tag&&!p.dot?uiIcon(mk):"")+esc(p.text)+'</span>'},
  kit:function(){var b=function(p){return compHtml("badge",p)};
    return kitRow("Accent, soft, correct (F18)",b({text:L(KIT_MSG.verified)})+b({text:"3"})+b({text:L(KIT_MSG.draft),tone:"soft"})+b({text:L(KIT_MSG.seen),tone:"soft"})+b({text:L(KIT_MSG.right),tone:"correct"})+b({text:L(KIT_MSG.of3),tone:"correct"}))+
      kitRow("A count on a button",'<span class="ts-badge__on">'+compHtml("iconButton",{icon:"star"})+b({text:"3",dot:true})+'</span>')+
      kitRow("Tags on a picture (F20)",'<div class="ts-kit__pic ts-badge__pic" style="background-image:url('+mediaSrc("media:paco_before_1755")+')">'+b({text:L(KIT_MSG.then),tag:true})+b({text:L(KIT_MSG.now),tag:true})+b({text:"2:10",tag:true})+'</div>')}});

/* ----- The Reconstruction label (merge P5.3, EFFECTS_ORGANISATION §4, D5: at first view, one tap opens How we know) ----- */
componentDef("recon",{name:"Reconstruction label",family:"messages",cls:"ts-recon",parts:["ts-howknow"],unity:"ReconstructionLabelView (new): a tag on a reconstruction's frame, its tap the HowWeKnowSheet (media/library.js)",
  options:[{key:"form",label:"Shows",values:["words","icon"],labels:["Its word","The icon alone"],def:"words",
    help:"How the label reads on a reconstruction's picture or model: its word, “Reconstruction” (the default: a visitor reads it at first view, D5), or the icon alone, its word for screen readers. A frame under 120 px wide always takes the icon. Either way one tap opens How we know."}],
  props:[["id","the record it labels (media:<id>): How we know opens its evidence"],["ai","the AI mark, when AI took part (EU AI Act Art. 50)"],["compact","a frame under 120 px wide: the icon alone"],["inert","inside a control (a quiz's answer): shown, not a button"],
    ["kind","round B3 (_4.9 H1): a story's kind, History · Legend · Curiosity · Imagined, the label's word in the line (not on a picture); its tap opens the story's How we know"],["story","the story it labels (world/story-plan.js storyOf's id)"]],
  // p: {id, ai, compact, inert} or, for a story, {kind, story, inert}
  html:function(p){if(p.kind){var kw=TXT("st_kind_"+p.kind),kt=p.inert?"span":"button";
      return'<'+kt+(p.inert?"":' type="button" data-storyhow="'+esc(p.story||"")+'"')+' class="'+compCls("recon",["kind","kind-"+p.kind,p.inert?"inert":""],p)+'" aria-label="'+esc(kw+(p.inert?"":" · "+TXT("howknow_title")))+'">'+uiIcon("help")+'<span class="ts-recon__w">'+esc(kw)+'</span></'+kt+'>'}
    var w=TXT(p.anim?"anim_label":"recon_label"),tag=p.inert?"span":"button",mods=[p.compact?"compact":"",p.inert?"inert":"",p.anim?"anim":""];
    return'<'+tag+(p.inert?"":' type="button" data-howknow="'+esc(p.id)+'"')+' class="'+compCls("recon",mods,p)+'" aria-label="'+esc(w+(p.ai?" · "+TXT("recon_ai"):"")+(p.inert?"":" · "+TXT("howknow_title")))+'">'+
      uiIcon("help")+'<span class="ts-recon__w">'+esc(w)+'</span>'+(p.ai?'<span class="ts-recon__ai">'+esc(TXT("recon_ai"))+'</span>':"")+'</'+tag+'>'},
  kit:function(){var pic=function(h){return'<div class="ts-kit__pic ts-recon-host" style="background-image:url('+mediaSrc("media:paco_before_1755")+')" data-nolabel="1">'+h+'</div>'};
    return kitRow("On a reconstruction (its word)",pic(compHtml("recon",{id:"paco_before_1755"})))+kitRow("With the AI mark",pic(compHtml("recon",{id:"paco_before_1755",ai:true})))+
      kitRow("Compact (a small frame), inert (inside an answer)",pic(compHtml("recon",{id:"paco_before_1755",compact:true}))+pic(compHtml("recon",{id:"paco_before_1755",inert:true})))}});
/* ----- Progress ----- */
componentDef("progress",{name:"Progress",family:"messages",cls:"ts-progress",unity:"ProgressView (new): nav-progress*, poi-card-mini__fill, card-story__segment, card-gallery__dot folded in; the ring by a Painter2D arc",
  options:[{key:"count",label:"The count in words",values:["on","off"],labels:["On","Off"],def:"on",help:"“2 of 4” beside the dots and the segments (F28): what the dots say, for every visitor and the screen reader."}],
  props:[["form","bar / dots (F21) / segments (F22) / ring (F23, progress only) / countdown (F24) / count (F28)"],["value","how far: a share, or n of m"]],
  // p: {form, v (0-1), n, m, label, secs, icon}
  html:function(p){var f=p.form||"bar",words=compOpt("progress","count")==="on",cnt=function(){return'<span class="ts-progress__count">'+esc(kitOf(p.n,p.m,p.label))+'</span>'},h="";
    if(f==="bar"||f==="countdown")h='<span class="ts-progress__track"><i class="ts-progress__fill" style="width:'+Math.round(p.v*100)+'%"></i></span>'+(f==="countdown"?'<b class="ts-progress__secs">'+esc(fmtNum(p.secs))+' s</b>':"");
    else if(f==="dots")h='<span class="ts-progress__dots">'+Array.apply(null,Array(p.m)).map(function(_,i){return'<i'+(i===p.n-1?' class="ts-progress__on"':"")+'></i>'}).join("")+'</span>'+(words?cnt():"");
    else if(f==="segments")h='<span class="ts-progress__segs">'+Array.apply(null,Array(p.m)).map(function(_,i){return'<i class="'+(i<p.n-1?"ts-progress__read":i===p.n-1?"ts-progress__on":"")+'"></i>'}).join("")+'</span>'+(words?cnt():"");
    else if(f==="ring")h='<span class="ts-progress__ring"><svg class="ts-progress__svg" viewBox="0 0 36 36" aria-hidden="true"><circle cx="18" cy="18" r="15.5" pathLength="100"></circle><circle class="ts-progress__arc" cx="18" cy="18" r="15.5" pathLength="100" style="stroke-dasharray:'+Math.round(p.v*100)+' 100"></circle></svg>'+uiIcon(p.icon||"spark")+'</span>'+(words?cnt():"");
    else h=cnt();
    return'<div class="'+compCls("progress",[f],p)+'" role="progressbar" aria-valuemin="0" aria-valuemax="100" aria-valuenow="'+Math.round((p.v!=null?p.v:p.n/p.m)*100)+'">'+h+'</div>'},
  kit:function(){var P=function(p){return compHtml("progress",p)},c=ui.kit.count;
    return kitRow("Bar",'<div class="ts-progress__head"><b>'+esc(L(KIT_MSG.ready))+'</b><b>64%</b></div>'+P({form:"bar",v:0.64}),"col")+
      kitRow("Dots (F21) and segments (F22)",P({form:"dots",n:2,m:4})+P({form:"segments",n:3,m:5}),"col")+
      kitRow("Ring (F23): progress only",P({form:"ring",v:4/7,n:4,m:7}))+
      kitRow("Countdown (F24): tap Start",'<div class="ts-progress__head"><span>'+esc(L(KIT_MSG.answer))+'</span></div>'+P({form:"countdown",v:c/5,secs:c})+compHtml("button",{label:L(KIT_MSG.start),kind:"tonal",size:"s",kit:"count"}),"col")+
      kitRow("Words (F28)",P({form:"count",n:2,m:4})+P({form:"count",n:1,m:3,label:KIT_MSG.question}))}});
/* the kit's countdown: five seconds, one step a second (the bar steps; Reduce Motion keeps the steps and the words) */
var KIT_COUNT_T=null;
on("kit.button",function(arg){if(arg!=="count")return;clearInterval(KIT_COUNT_T);ui.kit.count=5;
  KIT_COUNT_T=setInterval(function(){ui.kit.count=Math.max(0,ui.kit.count-1);if(ui.view==="kit")kitRedraw("progress");if(!ui.kit.count)clearInterval(KIT_COUNT_T)},1000);return["progress"]});
