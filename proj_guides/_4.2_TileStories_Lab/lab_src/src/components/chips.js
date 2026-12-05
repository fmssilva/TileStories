/* Chips (merge P3.2; COMPONENT_MAP §2.1 rows 3-4, decision 2; W's dsChip and the lens row). One chip with two kinds (F5): a filter (a
   Toggle: it has a selected state) and a suggestion (a Button: it acts on a tap: a question, an answer, Tell me more); a suggestion may
   show its value (F6: the speed chip). The row scrolls with an edge fade (W) or wraps (F7). Unity: Components/ChipView (new; a Toggle
   for filters, a Button for suggestions) and the row as NavStrip + a FadePainter edge. */
var KIT_CHIP={family:T("Family","Família"),history:T("History","História"),art:T("Art","Arte"),y1755:T("1755","1755"),who:T("Who built it?","Quem a construiu?"),
  more:T("Tell me more","Conte-me mais"),why:T("Why the tiles?","Porquê os azulejos?"),fell:T("What fell in 1755?","O que caiu em 1755?"),speed:T("Speed","Velocidade"),
  listen:T("Listen · 2 min","Ouvir · 2 min"),story:T("Story","História"),media:T("Media","Média"),guides:T("Listen","Ouvir"),play:T("Play","Jogar"),visit:T("Visit","Visitar")};
/* the speeds the value chip steps through (Unity's AudioSpeedRule presets, the Narration list) */
var KIT_SPEEDS=[1,1.25,1.5,0.75];

/* ----- Chip: 32 pt in a 48 pt target, 15 pt words ----- */
componentDef("chip",{name:"Chip",family:"chips",cls:"ts-chip",unity:"ChipView (new): a Toggle (filter) or a Button (suggestion); facet-chip and card-audio__chip folded in",
  options:[fxPickOption("press","press","Press motion"),{key:"selected",label:"Selected",values:["tint","fill"],labels:["Tint","Fill"],def:{glass:"tint",balloons:"fill"},varies:"design",
     help:"How a selected filter chip shows it. Tint: an accent wash and ring (quiet: the main button stays the one accent fill in view, rule D5). Fill: the accent fill. Always bold too, never colour alone. A look may pick its own (Playful: Fill)."},
    {key:"check",label:"✓ when selected",values:["on","off"],labels:["On","Off"],def:"on",help:"A ✓ before the words of a selected filter chip: the state told by a shape as well as a colour."}],
  /* V7b: an input chip (a pick the visitor made, its ✕ takes it away) and the Warning and Error tones; a suggestion acts, never selected */
  variants:{kinds:[["filter","Filter","tonal"],["suggestion","Suggestion","text"],["input","Input (with its ✕)","tonal"],["warning","Warning","warning"],["destructive","Error","destructive"]],
    states:["normal","pressed","selected","disabled","focus"],
    na:function(v){return v.state==="selected"&&v.kind!=="filter"?"Only a filter chip is chosen: the others act or name a state":""}},
  sample:function(v){return{label:L(v.kind==="input"?KIT_CHIP.y1755:v.kind==="warning"||v.kind==="destructive"?KIT_CHIP.art:KIT_CHIP.family),kind:v.kind,on:v.state==="selected",state:v.state==="selected"||v.state==="normal"?"":v.state}},
  props:[["kind","filter / suggestion (F5) / input (its ✕) / warning / destructive (Error)"],["state","pressed / disabled / focus"],["value","a value after the words (F6: Speed 1.25×)"],["dot","a section's dot: shown where the chips mix sections (search, filters); a page's chips hide it, the ✓ alone marks the chosen one (call 25 G13: the use's Section dot)"],["icon","an icon before the words"],["selected","a filter's state"],["surface","over-media: on a picture (F29)"]],
  // p: {label (none: the value alone, Speed's 1.25×), kind, on, open (round L3b: its group open / the current choice), value, dot (a colour token), icon, over, kit, act (the host's hook: data-act),
  //    attrs (the host's data hooks), hook (its class names), after (the host's live child inside it: a countdown bar)}
  html:function(p){var k=p.kind||"filter",sug=k==="suggestion",tog=k==="filter",on=tog&&!!p.on,st=p.state||"",tone=k==="warning"||k==="destructive";
    return'<button type="button" class="'+compCls("chip",[sug?"suggestion":"filter",k!=="filter"&&!sug?k:"",on?"on":"",p.open?"open":"",p.over?"over-media":"",st],p)+'"'+(tog?' role="checkbox" aria-checked="'+on+'"':"")+(st==="disabled"?" disabled":"")+(p.kit?' data-kit="chip:'+p.kit+'"':"")+(p.act?' data-act="'+p.act+'"':"")+(p.attrs||"")+'>'+
      (on&&compOpt("chip","check")==="on"?uiIcon("check"):tone?uiIcon(k==="warning"?"info":"close"):p.icon?uiIcon(p.icon):"")+(p.dot?'<i class="ts-chip__dot" style="background:var('+p.dot+')"></i>':"")+(p.label?'<span>'+esc(p.label)+'</span>':"")+(p.value?'<b class="ts-chip__value">'+esc(p.value)+'</b>':"")+
      (k==="input"?'<span class="ts-chip__x" aria-hidden="true">'+uiIcon("close")+'</span>':"")+(p.after||"")+'</button>'},
  kit:function(){var c=function(p){return compHtml("chip",p)},K=ui.kit,dots=["--ts-family-guides","--ts-family-about","--ts-family-media","--ts-family-play"];
    return kitRow("Filters · tap them",[KIT_CHIP.family,KIT_CHIP.history,KIT_CHIP.art,KIT_CHIP.y1755].map(function(w,i){return c({label:L(w),on:K.chips[i],dot:dots[i],kit:"f"+i})}).join(""))+
      kitRow("Suggestions (F5)",c({label:L(KIT_CHIP.who),kind:"suggestion"})+c({label:L(KIT_CHIP.more),kind:"suggestion",icon:"spark"})+kitState(c({label:L(KIT_CHIP.more),kind:"suggestion",icon:"spark",open:true}),"Open"))+
      kitRow("With its value (F6): tap it",c({label:L(KIT_CHIP.speed),kind:"suggestion",value:fmtNum(K.speed)+"×",kit:"speed"}))+
      kitRow("Over a picture (F29)",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+c({label:L(KIT_CHIP.listen),kind:"suggestion",icon:"play",over:true})+'</div>')},
  act:function(arg){if(arg==="speed")ui.kit.speed=KIT_SPEEDS[(KIT_SPEEDS.indexOf(ui.kit.speed)+1)%KIT_SPEEDS.length];else ui.kit.chips[+arg.slice(1)]=!ui.kit.chips[+arg.slice(1)];return["chip","chipRow"]}});

/* ----- Chip row: scrolls with an edge fade (W's lens row), or wraps (F7: two or three questions read whole) ----- */
componentDef("chipRow",{name:"Chip row",family:"chips",cls:"ts-chiprow",unity:"NavStrip + a FadePainter edge (scroll); a wrapping row as .facet-chips (wrap)",
  options:[{key:"edge",label:"Edge fade",values:["fade","none"],labels:["On","Off"],def:"fade",help:"A row that scrolls (its chips do not fit) fades at its far edge, with room at its end, so a cut chip reads as more this way (call 25 G14; Unity's FadePainter on the ScrollView's edge). A row that fits shows no fade. Off: no fade."}],
  props:[["layout","scroll / wrap (F7)"],["chips","its chips (filters or suggestions)"]],
  // p: {layout, chips: [html]}
  html:function(p){return'<div class="'+compCls("chipRow",[p.layout==="wrap"?"wrap":"scroll"],p)+'"'+(p.attrs||"")+'><div class="ts-chiprow__in">'+p.chips.join("")+'</div></div>'},
  kit:function(){var c=function(p){return compHtml("chip",p)},K=ui.kit;
    return kitRow("Scroll (W's)",compHtml("chipRow",{layout:"scroll",chips:[KIT_CHIP.story,KIT_CHIP.media,KIT_CHIP.guides,KIT_CHIP.play,KIT_CHIP.visit,KIT_CHIP.history,KIT_CHIP.family,KIT_CHIP.art,KIT_CHIP.who,KIT_CHIP.why].map(function(w,i){return c({label:L(w),on:i===0})})}),"col")+
      kitRow("Fits: no fade (G14)",compHtml("chipRow",{layout:"scroll",chips:[KIT_CHIP.story,KIT_CHIP.media].map(function(w,i){return c({label:L(w),on:i===0})})}),"col")+
      kitRow("Wrap (F7)",compHtml("chipRow",{layout:"wrap",chips:[KIT_CHIP.who,KIT_CHIP.why,KIT_CHIP.fell].map(function(w){return c({label:L(w),kind:"suggestion"})})}),"col")}});
/* call 25 G14: a scrolling row that overflows says so: ts-chiprow--over (the fade and the end padding), ts-chiprow--end once it is
   scrolled to its end (the fade goes: nothing more that way). Measured after each draw and on the row's own scroll (Unity: the
   ScrollView's content width against its viewport, the FadePainter's alpha) */
function chipRowFit(r){var i=r.querySelector(".ts-chiprow__in");if(!i)return;var over=r.classList.contains("ts-chiprow--scroll")&&i.scrollWidth>i.clientWidth+1;
  r.classList.toggle("ts-chiprow--over",over);r.classList.toggle("ts-chiprow--end",over&&i.scrollLeft+i.clientWidth>=i.scrollWidth-1)}
// Every chip row under a root
function chipRowsFit(root){(root||ph).querySelectorAll(".ts-chiprow").forEach(chipRowFit)}
compFit(chipRowsFit);
ph.addEventListener("scroll",function(e){var t=e.target;if(t&&t.classList&&t.classList.contains("ts-chiprow__in"))chipRowFit(t.parentNode)},true);
