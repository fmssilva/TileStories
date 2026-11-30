/* Controls (merge P3.2; COMPONENT_MAP §2.1 rows 5-7; W's dsSeg, dsSwitch, .ds-range). A group of exclusive choices is a segmented
   control (W: the pills-as-radio of B's Settings go); an On / Off of the visitor's is a switch (52 x 32, call 15 D4-D6); the slider's
   knob is 28 (D7) and it may carry marks (F8: its ends' words and the answer's pin, for Guess the year). Unity: Components/SegmentedView
   (new; guess: ToggleButtonGroup restyled), a Toggle restyled as the switch, AudioScrubber lifted into Components/ as the slider. */
var KIT_CTL={ptpt:T("Português (Portugal)","Português (Portugal)"),then:T("Then","Antes"),both:T("Both","Ambos"),now:T("Now","Agora"),light:T("Light","Claro"),dark:T("Dark","Escuro"),phone:T("Phone","Telemóvel"),
  sound:T("Sound on the wall","Som na parede"),tips:T("Tips from Azu","Dicas do Azu"),guess:T("Your guess","O seu palpite"),answer:T("1755","1755"),from:T("1500","1500"),to:T("1900","1900")};

/* ----- Segmented: 2-5 segments, 40 pt high ----- */
componentDef("segmented",{name:"Segmented",family:"controls",cls:"ts-seg",unity:"SegmentedView (new; guess: Unity 6's ToggleButtonGroup restyled): card-settings__choice and ViewModeControl folded in",
  options:[{key:"selected",label:"Selected",values:["thumb","fill"],labels:["Raised thumb","Accent fill"],def:{premium:"thumb",playful:"fill"},varies:"design",
    help:"How the chosen segment shows it. Raised thumb: a lifted surface under bold words (W). Accent fill: the accent with a ✓. A look may pick its own (Playful: Accent fill)."}],
  props:[["segments","2-5, each its words"],["chosen","the one picked"],["width","full in a row"],["disabled","not now (a locked choice shows its value)"]],
  // p: {items:[words], cur, kit, label (the group's name, for the screen reader), attrs:[the host's data hooks, one per segment], disabled}
  html:function(p){var fill=compOpt("segmented","selected")==="fill",at=p.attrs||[];
    return'<div class="'+compCls("segmented")+'" role="radiogroup"'+(p.label?' aria-label="'+esc(p.label)+'"':"")+'>'+p.items.map(function(w,i){var on=i===p.cur;
      return'<button type="button" role="radio" aria-checked="'+on+'" class="ts-seg__item'+(on?" ts-seg__item--on":"")+'"'+(p.kit?' data-kit="segmented:'+i+'"':"")+(at[i]||"")+(p.disabled?" disabled":"")+'>'+(on?uiIcon("check"):"")+'<span>'+esc(w)+'</span></button>'}).join("")+'</div>'},
  kit:function(){return kitRow("One of a few · tap",compHtml("segmented",{items:[L(KIT_CTL.then),L(KIT_CTL.both),L(KIT_CTL.now)],cur:ui.kit.seg,kit:1}),"col")+
    kitRow("Two",compHtml("segmented",{items:[L(KIT_CTL.light),L(KIT_CTL.dark)],cur:0}),"col")+
    kitRow("Long words (G22): a list of rows when a word does not fit",compHtml("segmented",{items:[L(KIT_CTL.ptpt),L(KIT_CTL.phone),"English"],cur:0}),"col")},
  act:function(arg){ui.kit.seg=+arg;return["segmented"]}});

/* ----- Switch: 52 x 32, a 24 knob; the whole row is its target ----- */
componentDef("switch",{name:"Switch",family:"controls",cls:"ts-switch",unity:"a Toggle restyled (track and knob); card-feedback__vote--on folded in",
  options:[{key:"mark",label:"✓ on the knob",values:["off","on"],labels:["Off","On"],def:"off",help:"A ✓ on the knob while the switch is on: the state told by a shape as well as the knob's side and the accent."}],
  props:[["on","its state"],["disabled","not now"]],
  // p: {on, disabled, label (its words, for the screen reader), kit, attrs (the host's data hooks)}
  html:function(p){return'<button type="button" role="switch" aria-checked="'+!!p.on+'" aria-label="'+esc(p.label||"")+'" class="'+compCls("switch",[p.on?"on":""])+'"'+(p.disabled?" disabled":"")+(p.kit?' data-kit="switch:'+p.kit+'"':"")+(p.attrs||"")+'>'+
    '<i class="ts-switch__knob">'+(p.on&&compOpt("switch","mark")==="on"?uiIcon("check"):"")+'</i></button>'},
  kit:function(){var K=ui.kit;return kitRow("Tap them",kitState(compHtml("switch",{on:K.sw[0],label:L(KIT_CTL.sound),kit:0}),"On")+kitState(compHtml("switch",{on:K.sw[1],label:L(KIT_CTL.tips),kit:1}),"Off")+
    kitState(compHtml("switch",{on:true,disabled:true}),"Disabled"))},
  act:function(arg){ui.kit.sw[+arg]=!ui.kit.sw[+arg];return["switch","list"]}});

/* ----- Slider: a track, its fill and a 28 knob; marks (F8) ----- */
componentDef("slider",{name:"Slider",family:"controls",cls:"ts-slider",unity:"AudioScrubber lifted into Components/ (the marks: the end words and the pin as children of the track)",
  options:[{key:"value",label:"Its value",values:["shown","hidden"],labels:["Shown","Hidden"],def:"shown",help:"The value in words above the track's end, as it moves."}],
  props:[["value","0-1"],["marks","the ends' words and a pin (F8)"],["lands","round Time, part 3 (_4.8 G1): cards landed on the track, each a small card at its year with its order (the timeline sort's fly-back)"],["words","what it sets (its label)"],["ticks","named marks along the track (round P10.7d: the time control's Quick, Normal and Deep)"],
    ["steps","a slider of whole steps: its screen reader's numbers and the words it says (aria-valuetext)"],
    ["bands","highlights along the track (round B2, call 184 c: the time control's events, in --ts-time-highlight): from, to 0-1, the host's hooks"],
    ["eras","quiet spans above the track, in a row of their own tall enough for their words (80 → 100 %: Expert's eras on the time control): from, to 0-1, label, title, the host's hooks"],
    ["tick icon","a tick's picture (80 → 100 %: Fun's picture ticks), a UI icon before its words"]],
  // p: {v 0-1, label, marks:{from, to, pin 0-1, pinLabel}, valueText, kit, ticks:[{at 0-1, label}], bands:[{from, to 0-1, label, attrs}], aria:{min, max, now, text}, attrs (the host's data hooks on the track)}
  html:function(p){var pc=p.ticks?Math.round(p.v*1000)/10+"%":Math.round(p.v*100)+"%",m=p.marks,a=p.aria;
    return'<div class="'+compCls("slider",[m?"marks":"",p.ticks?"ticks":"",p.lands&&p.lands.length?"lands":""])+'">'+'<div class="ts-slider__head"><span>'+esc(p.label||"")+'</span><b class="ts-slider__value">'+esc(p.valueText||pc)+'</b></div>'+
      '<div class="ts-slider__track" role="slider" tabindex="0" aria-label="'+esc(p.label||"")+'" aria-valuemin="'+(a?a.min:0)+'" aria-valuemax="'+(a?a.max:100)+'" aria-valuenow="'+(a?a.now:Math.round(p.v*100))+'"'+(a&&a.text?' aria-valuetext="'+esc(a.text)+'"':"")+(p.kit?' data-kitdrag="'+p.kit+'"':"")+(p.attrs||"")+'>'+
        '<i class="ts-slider__fill" style="width:'+pc+'"></i>'+(m?'<i class="ts-slider__pin" style="left:'+Math.round(m.pin*100)+'%"><em>'+esc(m.pinLabel)+'</em></i>':"")+
        (p.eras||[]).map(function(r){return'<i class="ts-slider__era" style="left:'+Math.round(r.from*1000)/10+'%;width:'+Math.round((r.to-r.from)*1000)/10+'%"'+(r.title?' title="'+esc(r.title)+'"':"")+(r.attrs||"")+'>'+(r.label?'<em>'+esc(r.label)+'</em>':"")+'</i>'}).join("")+
        (p.bands||[]).map(function(b){return'<i class="ts-slider__band" style="left:'+Math.round(b.from*1000)/10+'%;width:'+Math.round((b.to-b.from)*1000)/10+'%"'+(b.attrs||"")+'>'+(b.label?'<em>'+esc(b.label)+'</em>':"")+'</i>'}).join("")+
        (p.lands||[]).map(function(l){return'<i class="ts-slider__land" style="left:'+Math.round(l.at*1000)/10+'%" role="img" aria-label="'+esc(l.label)+'" title="'+esc(l.label)+'"><em>'+esc(String(l.n))+'</em></i>'}).join("")+
        (p.ticks||[]).map(function(t){return'<i class="ts-slider__tick'+(t.hl?" ts-slider__tick--hl":"")+(t.at<=0.001?" ts-slider__tick--start":t.at>=0.999?" ts-slider__tick--end":"")+(t.icon?" ts-slider__tick--pic":"")+'" style="left:'+Math.round(t.at*1000)/10+'%"><em>'+(t.icon?uiIcon(t.icon):"")+esc(t.label)+'</em></i>'}).join("")+'<i class="ts-slider__thumb" style="left:'+pc+'"></i></div>'+
      (m?'<div class="ts-slider__ends"><span>'+esc(m.from)+'</span><span>'+esc(m.to)+'</span></div>':"")+'</div>'},
  kit:function(){var v=ui.kit.slide,year=Math.round(1500+v*400);
    return kitRow("Drag it",compHtml("slider",{v:v,label:L(KIT_CTL.then)+" ⇄ "+L(KIT_CTL.now),kit:"a"}),"col")+
      kitRow("With marks (F8)",compHtml("slider",{v:v,label:L(KIT_CTL.guess),valueText:String(year),marks:{from:L(KIT_CTL.from),to:L(KIT_CTL.to),pin:0.64,pinLabel:L(KIT_CTL.answer)}}),"col")}});
/* the kit's slider follows the pointer (Unity: AudioScrubber's PointerMove); one value for both */
ph.addEventListener("pointerdown",function(e){var t=e.target.closest&&e.target.closest("[data-kitdrag]");if(!t||!scr.contains(t))return;e.preventDefault();
  var r=t.getBoundingClientRect(),put=function(x){ui.kit.slide=Math.max(0,Math.min(1,(x-r.left)/r.width));kitRedraw("slider")};put(e.clientX);
  var mv=function(ev){put(ev.clientX)},up=function(){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up)};
  document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)});
/* call 25 G22: a segment grows with its words (40 pt at least; the words wrap only at a space); a group where a word still does not fit
   is drawn as a list of rows with a ✓ (ts-seg--list). Measured after each draw (Unity: SegmentedView's label preferred width against
   its segment; the list is the list component) */
function segFit(g){g.classList.remove("ts-seg--list");var over=[].some.call(g.querySelectorAll(".ts-seg__item span"),function(s){return s.scrollWidth>s.clientWidth+1});g.classList.toggle("ts-seg--list",over)}
// Every segmented group under a root
function segsFit(root){(root||ph).querySelectorAll(".ts-seg").forEach(segFit)}
compFit(segsFit);
