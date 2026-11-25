/* The Guide Dock (the guide panel): Compact (hidden), Mini, Peek, Full, drawn in one of four Looks (round 11: Paper glass, Ink glass,
   Player sheet, Teleprompter); Pause and Stop at Mini, the hide control; the words like a teleprompter, the progress bar, the voice moving,
   the speed chip; the bubble, the talk button and its states, the conversation, the suggested questions; the ✦ growing into it. */
D.guide.panel="dock";D.guide.dockStart="mini";D.guide.miniCtl="pause";D.guide.swipeCompact=true;D.guide.bubbles="own";D.guide.talk="both";D.guide.earcons=true;D.guide.chips=true;
/* round 11: the panel's Look and its parts */
D.guide.look="ink";D.guide.pWords="prompter";D.guide.pBars=true;D.guide.pSpeed=true;
ui.dockH="mini";G.talk="idle";G.thread=[];
COMP.s7dock=["Guide","Guide panel"];FOCUS.s7dock=["main",".gblock","full"];
/* the demo point's suggested questions (the point's content; Places › Guide script) */
D.tour.guideAsks=[T("What happened in 1755?","O que aconteceu em 1755?"),T("Who lived here?","Quem viveu aqui?"),T("Show me the palace","Mostra-me o palácio"),T("What was inside?","O que havia lá dentro?")];
function dockOn(){return D.guide.panel==="dock"}
/* a step's name: the point (the hero), the story's heading above the row being told, else the block's title */
function stepTitle(st){if(!st)return"";if(st.ref==="hero")return pointName();
  if(st.ref.indexOf("r:")===0){var j=D.poi.story.findIndex(function(r){return"r:"+r.id===st.ref});for(var i=j;i>=0;i--){var r=D.poi.story[i];if(r.kind==="heading"&&r.c&&r.c.text)return L(r.c.text)}
    var rr=D.poi.story[j];if(rr&&rr.c&&rr.c.text)return(L(rr.c.text).match(/\S+/g)||[]).slice(0,6).join(" ")+"…"}
  var c=corpus().filter(function(x){return x.ref===st.ref})[0];return c?c.title:""}
/* own words or a block's words: a block's words are read where they are; Azu's own words go in its bubble */
function blockWords(t){var st=D.tour.guideSteps[G.i],el=st&&stepEl(st),n=function(x){return String(x||"").replace(/\s+/g," ").trim()};return!!(el&&t&&n(el.textContent).indexOf(n(t).slice(0,60))>=0)}
var TALKW={idle:"dock_tap_talk",listening:"dock_listening",thinking:"dock_thinking",speaking:"dock_tap_stop",interrupted:"dock_go_ahead",notheard:"dock_not_heard"};
function talkState(){if(G.talk==="listening"||G.talk==="notheard"||G.talk==="interrupted")return G.talk;if(G.busy)return"thinking";if(G.on&&!G.paused&&(G.utter||G.timer))return"speaking";return"idle"}

/* ----- round 11: the Looks. Each has two states on the dock's heights: Mini (its pill, capsule, mini player or one line) at Mini, and
   Open (its panel) at Peek and Full. Peek = Open (asking by typing focuses its field: the keyboard, ✦ › Ask); Full = Open with the whole
   text shown (Read all: the tour's lines so far and the conversation, the line said now marked); Compact = hidden, as before.
   Unity: one UXML template per Look (a VisualTreeAsset), the same controller and the same element names (gd-play, gd-seek…), so a Look
   is a swap of template and USS; the glass is a translucent fill with a light edge (no backdrop blur in 6.3), a gradient a ramp texture */
var DLOOKS=[["paper","Paper glass"],["ink","Ink glass"],["player","Player sheet"],["prompter","Teleprompter"]];
function dkLook(){var l=D.guide.look;return DLOOKS.some(function(x){return x[0]===l})?l:"ink"}
/* the icons of the drawn Looks: uiIcon() (components/registry.js), the transport filled (uiIcon(k, "fill")), the chevrons a line */
/* ----- the time: each stop's length from its words' timing (a recorded line's own word times, else the words at the voice's speed) ----- */
function stopSecs(j){return stepSecs(D.tour.guideSteps[j])}
/* a step's seconds (its recorded words' times, else its words at the visitor's speed): the bar's and the tour plan's (guidance round 12) */
function stepSecs(st){if(!st)return 0;var t=stepText(st),sp=guideSpeed(),r=typeof recFile==="function"?recFile(t):null,w=r&&r.file&&r.file.words;
  if(w&&w.length)return w[w.length-1][1]/sp+.7;return Math.max(1,(t.match(/\S+/g)||[]).length)*60/(170*sp)+.7}
function dkTimes(){var a=[],tot=0;for(var j=0;j<D.tour.guideSteps.length;j++){var s=stopSecs(j);a.push({at:tot,len:s});tot+=s}return{stops:a,tot:tot}}
/* the share of the line said: the stop's own line (a recorded line by its clock, else its words) */
function dkShare(){var st=D.tour.guideSteps[G.i];if(!st||!voiceSaying(stepText(st)))return 0;if(G.recAudio&&G.recAudio.duration>0)return Math.min(1,G.recAudio.currentTime/G.recAudio.duration);
  var w=(G.words||[]).length,k=G.hl&&G.hl.k>=0?G.hl.k+1:0;return w?Math.min(1,k/w):0}
function dkElapsed(T){var c=T.stops[G.i];return c?c.at+dkShare()*(c.len-.7):0}
function mmss(s){s=Math.max(0,Math.round(s));return Math.floor(s/60)+":"+("0"+s%60).slice(-2)}
/* ----- the progress bar: one segment a stop (its length the stop's), the knob where the voice is; a drag seeks (guide/controls.js) ----- */
/* guidance round 12: the quiz's star at the end of the progress line, in every Look (Fun › On the tour's promise: gdQuizStar) */
function dkQStar(c){var q=typeof gdQuizStar==="function"?gdQuizStar():"";return q?'<span class="gd-qstar'+(q==="pending"?" pend":"")+(c?" "+c:"")+'" role="img" aria-label="'+TXH("tour_star")+'" title="'+TXH("tour_star")+'">'+uiIcon("star","fill")+'</span>':""}
function dkSeek(kind){var T=dkTimes(),el=dkElapsed(T),n=D.tour.guideSteps.length,sh=dkShare(),qs=dkQStar("sk");
  return'<div class="gd-seg gd-seek sk-'+kind+(qs?" qs":"")+'" role="slider" tabindex="0" aria-label="'+TXH("dock_seek")+'" aria-valuemin="0" aria-valuemax="'+Math.round(T.tot)+'" aria-valuenow="'+Math.round(el)+'" aria-valuetext="'+esc(mmss(el)+" / "+mmss(T.tot)+" · "+fmt(TXT("dock_stop_of"),G.i+1,n))+'">'+
    '<span class="sk-track">'+T.stops.map(function(s,j){return'<i data-gseg="'+j+'" class="'+(j<G.i?"done":j===G.i?"now":"")+'" style="flex:'+s.len.toFixed(2)+' 1 0"><b style="width:'+(j<G.i?100:j===G.i?sh*100:0).toFixed(1)+'%"></b></i>'}).join("")+'</span>'+
    '<span class="sk-knob" aria-hidden="true"></span>'+qs+'</div>'}
function dkTimeHtml(kind){var T=dkTimes(),el=dkElapsed(T);if(kind==="both")return'<span class="gd-time" data-t="both">'+mmss(el)+" / "+mmss(T.tot)+'</span>';
  return'<span class="gd-time" data-t="'+kind+'">'+(kind==="el"?mmss(el):kind==="rem"?"-"+mmss(T.tot-el):mmss(T.tot))+'</span>'}
/* ----- the words like a teleprompter: the line said now, its spoken word marked, the line before faded above it and the next below;
   they move up as the voice goes on. A line is a sentence, or a phrase of a long one (at a comma after 5 words, at most 12 words).
   Unity: three Labels in a VisualElement; on a new line their translate is animated up (experimental.animation), the word marked by
   rich text (<mark>) from the voice's word times ----- */
function tpLines(text){var ws=String(text||"").match(/\S+/g)||[],out=[],a=0;for(var i=0;i<ws.length;i++){var w=ws[i],n=i-a+1;
    if(/[.!?…]["”»)]*$/.test(w)||(/[,:;—]["”»)]*$/.test(w)&&n>=5)||n>=12||i===ws.length-1){out.push({a:a,b:i});a=i+1}}return{ws:ws,ls:out}}
function tpLineOf(ls,k){for(var i=0;i<ls.length;i++)if(k<=ls[i].b)return i;return Math.max(0,ls.length-1)}
/* the word being said in this text (its index), when this text is the line being said */
function dkWordK(text){return voiceSaying(text)&&G.hl&&G.hl.k>=0?G.hl.k:-1}
function tpWords(Pl,a,b,k){var h="";for(var j=a;j<=b;j++)h+=(j>a?" ":"")+'<span class="tw'+(j<k?" said":j===k?" on":"")+'" data-k="'+j+'">'+esc(Pl.ws[j])+'</span>';return h}
function tpHtml(text,variant){var Pl=tpLines(text),k=dkWordK(text),i=tpLineOf(Pl.ls,Math.max(0,k));
  if(variant==="mini"){var l=Pl.ls[i];if(!l)return'<div class="gd-tp tp-mini" data-line="0" data-v="mini"><p class="tp-now">&nbsp;</p></div>';var a0=k>l.a+2?k-2:l.a;return'<div class="gd-tp tp-mini" data-line="'+i+'" data-v="mini"><p class="tp-now">'+(a0>l.a?"…":"")+tpWords(Pl,a0,l.b,k)+'</p></div>'}
  var sp={ink:[1,0],paper:[1,1],player:[0,0],prompter:[2,1]}[variant]||[1,1],out="",line=function(x,c){var l=Pl.ls[x];return'<p class="'+c+(l?"":" tp-empty")+'">'+(l?tpWords(Pl,l.a,l.b,c==="tp-now"?k:-1):"&nbsp;")+'</p>'};
  for(var b=sp[0];b>=1;b--)out+=line(i-b,"tp-prev");out+=line(i,"tp-now");for(var a=1;a<=sp[1];a++)out+=line(i+a,"tp-next");
  return'<div class="gd-tp tp-'+variant+'" data-line="'+i+'" data-v="'+variant+'">'+out+'</div>'}
function dkWordsOn(){return D.guide.pWords!=="off"&&!!guideSetting("captions")}
/* the words move on with the voice: a new line slides up; within a line the word said is marked */
function dkWord(k){if(!dkWordsOn()||G.tpText==null||!voiceSaying(G.tpText))return;var Pl=tpLines(G.tpText);
  ph.querySelectorAll(".gdock .gd-tp").forEach(function(tp){var i=tpLineOf(Pl.ls,Math.max(0,k));if(tp.dataset.v==="mini"){var x0=document.createElement("div");x0.innerHTML=tpHtml(G.tpText,"mini");tp.replaceWith(x0.firstChild);return}if(String(i)!==tp.dataset.line){var v=tp.dataset.v,x=document.createElement("div");x.innerHTML=tpHtml(G.tpText,v);var n=x.firstChild;if(motionOf("transition")==="play"&&+i>+tp.dataset.line)n.classList.add("tp-up");tp.replaceWith(n);return}
    tp.querySelectorAll(".tp-now .tw").forEach(function(w){var j=+w.dataset.k;w.classList.toggle("said",j<k);w.classList.toggle("on",j===k)})});
  ph.querySelectorAll(".gdock .gm-now .tw").forEach(function(w){var j=+w.dataset.k;w.classList.toggle("said",j<k);w.classList.toggle("on",j===k)})}
on("markWord.after",function(k){if(G.on&&dockOn())dkWord(k)});
/* round 21: the panel's lines, its whole text and the Mini's line are lit by the one highlighter (guide/highlight.js) */
on("hlBoxes.add",function(out){if(!G.on||!dockOn()||!hlSaying(G.tpText))return;ph.querySelectorAll(".gdock .gd-tp .tp-now,.gdock .gm-now").forEach(function(b){out.push([b,"panel"])})});
/* ----- the parts every Look shares ----- */
function dkAv(c){return'<span class="gd-av'+(c?" "+c:"")+'" aria-hidden="true">'+mascotStill()+'</span>'}
function dkBars(n){if(!D.guide.pBars)return"";var h="";for(var i=0;i<n;i++)h+="<i></i>";return'<span class="gd-bars" aria-hidden="true">'+h+'</span>'}
/* P3.4a2: every control is a registry part (components/buttons.js, chips.js): the Icon button, plain on the panel (the transport), outline
   (the keyboard), main (Play, Pause: the one accent fill); M 44 in its 48 pt target, Play L 52 (call 15 D3); the dock keeps only its
   hooks (gd-*: its place in each Look's layout, the tests' handles) and data-g / data-dock, its behaviour. In the Teleprompter's capsule
   (media chrome) the parts are over media. Unity: IconButtonView in the dock's UXML, the element names gd-* */
function dkIB(hook,p){return compHtml("iconButton",Object.assign({kind:"plain",hook:hook,over:/\bgd-capsule-in\b/.test(hook)},p))}
function dkPP(c,size){var p=G.paused;return dkIB(c,{icon:p?"play":"pause",fill:true,kind:"main",size:size||"m",aria:p?TXT("guide_ctrl_play"):TXT("guide_ctrl_pause"),attrs:' data-g="'+(p?"play":"pause")+'"'})}
function dkStopB(c){return dkIB(c,{icon:"stop",fill:true,aria:TXT("guide_ctrl_stop"),attrs:' data-g="stop"'})}
function dkStep(k,c){return dkIB(c,{icon:k,fill:true,aria:TXT("guide_ctrl_"+k),attrs:' data-g="'+k+'"'})}
/* a speed as the visitor reads it, in the language's own form (1.5 or 1,5: services/language.js's fmtNum) */
function spd(v){return fmtNum(+(+v).toFixed(2))}
/* the speed chip: shown when the panel has it and the speeds offer a choice (AudioSpeedRule.OffersChoice: Off has only normal speed) */
function dkSpeed(over){if(D.guide.pSpeed===false||voiceSpeeds().length<2)return"";var v=guideSpeed();return compHtml("chip",{kind:"suggestion",value:spd(v)+"×",over:over,hook:"gd-speed",attrs:' data-g="speed" aria-label="'+esc(fmt(TXT("dock_speed"),spd(v)))+'"'})}
/* round 21: back 10 s and forward 10 s beside Play (guide/controls.js's seekBy, on the tour's timeline) */
function dkSkip(k,c){return dkIB("gd-skip"+(c?" "+c:""),{icon:k,aria:TXT(k==="back10"?"dock_back10":"dock_fwd10"),attrs:' data-g="'+k+'"'})}
/* c "gd-capsule": the Teleprompter's capsule, media chrome (its parts over media) */
function dkCtl(c){var o=c==="gd-capsule"?" gd-capsule-in":"";return'<div class="gd-ctl'+(c?" "+c:"")+'">'+dkSpeed(!!o)+dkStep("prev","gd-pn"+o)+dkSkip("back10",o.trim())+dkPP("gd-play"+o,"l")+dkSkip("fwd10",o.trim())+dkStep("next","gd-pn"+o)+dkStopB("gd-stopb"+o)+'</div>'}
function dkKb(){return dkIB("gd-kb",{icon:"keyboard",kind:"outline",aria:TXT("dock_type"),attrs:' data-dock="type"'})}
/* Controls at Mini: Pause + Stop, Pause only, or Tap on the line (no buttons; the keyboard to ask by typing) */
function dkMiniCtl(){var mc=D.guide.miniCtl,o=dkLook()==="prompter"?" gd-capsule-in":"",more=pipe("dock.miniCtl","",o);if(mc==="line")return dkKb()+more;return'<div class="gd-mini">'+dkSkip("back10","gd-mc gd-mback"+o)+dkPP("gd-mc gd-mpp"+o)+(mc==="pausestop"?dkStopB("gd-mc gd-mstop"+o):"")+more+'</div>'}
/* the open button: the up chevron (an icon button); the Player's is the mascot's face (its art is the button: the dock's own) */
function dkOpenB(c,cap){return c?'<button type="button" class="gd-grab '+c+'" data-dock="cycle" aria-label="'+TXH("dock_open")+'">'+dkAv()+'</button>':dkIB("gd-grab gd-openb"+(cap?" gd-capsule-in":""),{icon:"up",aria:TXT("dock_open"),attrs:' data-dock="cycle"'})}
/* the hide tab on the Mini's top edge: its tab of surface is the dock's (::before), the chevron an icon button */
function dkHide(){return dkIB("gd-hide",{icon:"down",aria:TXT("dock_hide"),attrs:' data-dock="hide"'})}
function dkHandle(h){return'<button type="button" class="gd-grab gd-handle" data-dock="cycle" aria-label="'+TXH(h==="full"?"dock_collapse":"dock_expand")+'"><i></i></button>'}
function dkSmall(){return dkIB("gd-small",{icon:"down",aria:TXT("dock_small"),attrs:' data-dock="mini"'})}
/* Aa: the words on or off (the button's own words, struck through when off) */
function dkAa(){return dkWordsOff()?"":dkIB("gd-aa",{more:"Aa",aria:TXT("dock_words"),attrs:' data-g="cc" aria-pressed="'+!!guideSetting("captions")+'"'})}
function dkWordsOff(){return D.guide.pWords==="off"}
/* Read all: an icon button (Paper glass, Ink glass) or a text button (Player, Teleprompter) */
function dkAll(h,icon){var f=h==="full",at=' data-dock="readall" aria-pressed="'+f+'"',w=TXT(f?"dock_readless":"dock_readall");
  return icon?dkIB("gd-all ic",{icon:icon,aria:w,attrs:at}):compHtml("button",{label:w,kind:"text",hook:"gd-all",attrs:at})}
/* the questions ready to tap: suggestion chips in a chip row that scrolls (its edge fade the row's option) */
function dkChips(kb){var c=D.guide.chips?D.tour.guideAsks.map(function(q,i){return compHtml("chip",{kind:"suggestion",label:L(q),attrs:' data-chip="'+i+'"'})}):[];
  return c.length||kb?compHtml("chipRow",{layout:"scroll",hook:"gd-chips",chips:(kb?[dkKb()]:[]).concat(c)}):""}
function dkForm(){return'<form class="gd-form"><input data-visitor id="gq" class="gin" type="text" autocomplete="off" placeholder="'+TXH("dock_ask_ph")+'" aria-label="'+TXH("dock_type")+'"><button type="submit" class="'+compCls("iconButton",["main"],{hook:"gd-send"})+'" aria-label="'+TXH("dock_send")+'"><span class="ts-ibtn__disc">'+uiIcon("send")+'</span></button></form>'}
function dkTalk(ts,label){return'<button type="button" class="gd-talk s-'+ts+'" data-talk="1" aria-label="'+TXH("dock_ask")+'"><i class="ring"></i><i class="ring r2"></i>'+(label?uiIcon("wave")+'<span>'+TXH("dock_voice")+'</span>':uiIcon("mic"))+'</button>'}
function dkHint(ts){return'<div class="gd-hint'+(/listening|thinking|interrupted|notheard/.test(ts)?" on":"")+'" aria-live="polite">'+TXH(TALKW[ts])+'</div>'}
function dkStatus(ts){return G.paused?TXH("dock_paused"):ts!=="idle"&&ts!=="speaking"?TXH(TALKW[ts]):TXH("dock_telling")}
/* the whole text (Full): the tour's lines so far and the questions and answers, the line said now marked */
function dkThread(){var now=-1;G.thread.forEach(function(m,i){if(m.who==="azu"&&m.text===G.tpText)now=i});
  return'<div class="gd-thread" aria-live="polite">'+pipe("dockThread.html",G.thread.map(function(m,i){if(i!==now)return'<div class="gm-'+m.who+'">'+esc(m.text)+'</div>';var Pl=tpLines(m.text);return'<div class="gm-'+m.who+' gm-now">'+tpWords(Pl,0,Pl.ws.length-1,dkWordK(m.text))+'</div>'}).join(""))+
    (G.busy?'<div class="gm-azu typing"><i></i><i></i><i></i></div>':"")+(G.micNote?'<div class="gm-note">'+esc(G.micNote)+'</div>':"")+'</div>'}
/* the words area of Open: the teleprompter (Peek), the whole text (Full); Words Off: none (the words still light up in the block) */
function dkWords(h,v){if(h==="full")return dkThread();if(dkWordsOff())return"";return dkWordsOn()?tpHtml(G.tpText||"",v):'<div class="gd-tp gd-tpoff" data-v="'+v+'"><p class="tp-now">&nbsp;</p></div>'}
/* ----- the four Looks, drawn as the Architect's layouts (scratchpad gp/project: Main = Paper glass, InkGlass, Player, Prompter) ----- */
/* the Mini's progress line: the Progress bar (its track and fill the component's; the dock places it on its edge) */
function dkMProg(c){var T=dkTimes(),f=T.tot?dkElapsed(T)/T.tot:0;return compHtml("progress",{form:"bar",v:f,hook:"gd-mprog"+(c?" "+c:"")})}
function dockMini(L){var n=D.tour.guideSteps.length,st=D.tour.guideSteps[G.i],lab=fmt(TXT("dock_stop_of"),G.i+1,n),ctl=dkMiniCtl(),line=dkWordsOn()?tpHtml(G.tpText||"","mini"):"";
  if(L==="paper")return'<div class="gd-mrow gd-main">'+dkAv()+'<div class="gd-line" data-dock="playpause"><small class="gd-stop">'+esc(mascotName())+' · '+esc(lab)+dkBars(7)+'</small>'+(line||'<span class="gd-mt">'+esc(stepTitle(st))+'</span>')+'</div>'+ctl+dkOpenB()+'</div>'+dkMProg("")+dkQStar("m-paper")+dkHide();
  if(L==="player")return dkMProg("top")+dkQStar("m-player")+'<div class="gd-mrow gd-main">'+dkOpenB("gd-avb")+'<div class="gd-line" data-dock="playpause"><b class="gd-mt">'+esc(stepTitle(st))+'</b><small class="gd-stop">'+esc(mascotName())+' · '+esc(lab)+' · '+dkTimeHtml("el")+'</small></div>'+ctl+dkStep("next","gd-mnext")+'</div>'+dkHide();
  if(L==="prompter")return(line?'<div class="gd-pline">'+line+'</div>':"")+'<div class="gd-mrow gd-main gd-capsule"><span class="gd-line" data-dock="playpause"><small class="gd-stop vh">'+esc(lab+" · "+stepTitle(st))+'</small>'+dkBars(7)+'</span>'+ctl+dkOpenB(null,true)+dkQStar("m-cap")+'</div>'+dkHide();
  /* Ink glass: Azu inside its progress ring, the voice's bars, Pause, open */
  return'<div class="gd-mrow gd-main"><span class="gd-ring" aria-hidden="true"><svg viewBox="0 0 52 52"><circle cx="26" cy="26" r="23" class="tr"/><circle cx="26" cy="26" r="23" class="pg"/></svg>'+dkAv()+dkQStar("m-ring")+'</span><span class="gd-line" data-dock="playpause"><small class="gd-stop vh">'+esc(lab+" · "+stepTitle(st))+'</small>'+dkBars(7)+'</span>'+ctl+dkOpenB()+'</div>'+dkHide()}
/* the eyebrow ("Azu · Stop 3 of 10"): where it wraps (a large text size, a wide face), it breaks after "Azu ·", never inside "Stop 3 of
   10" (its spaces non-breaking: a lone "10" on the second line read as a stray number). Unity: the Label's text with U+00A0 in the stop */
function dkEye(lab,up){var a=mascotName(),b=lab;if(up){a=a.toUpperCase();b=b.toUpperCase()}return'<small class="gd-eye">'+esc(a)+' · '+esc(b).replace(/ /g,"&nbsp;")+'</small>'}
function dockOpen(L,h,ts){var n=D.tour.guideSteps.length,st=D.tour.guideSteps[G.i],lab=fmt(TXT("dock_stop_of"),G.i+1,n),nm=stepTitle(st),stop='<span class="gd-stop">'+esc(lab)+(nm?" · "+esc(nm):"")+'</span>',typing=h==="peek"&&G.typing;
  if(L==="paper")return dkHandle(h)+'<div class="gd-head">'+dkAv()+'<div class="gd-who"><b>'+esc(mascotName())+dkBars(9)+'</b><small class="gd-status">'+dkStatus(ts)+'</small></div><span class="gd-sp"></span>'+dkAa()+dkAll(h,"lines")+dkSmall()+'</div>'+
    dkWords(h,"paper")+'<div class="gd-where"><div class="gd-lab">'+stop+dkTimeHtml("both")+'</div>'+dkSeek("segs")+'</div>'+dkCtl()+
    '<div class="gd-askrow"><span class="gd-askf">'+uiIcon("keyboard")+dkForm()+'</span>'+dkTalk(ts)+'</div>'+dkChips(false)+dkHint(ts);
  if(L==="player")return dkHandle(h)+dkSmall()+'<div class="gd-card"><div class="gd-cardw">'+dkEye(lab,true)+dkWords(h,"player")+'</div><div class="gd-side">'+dkAll(h)+dkAa()+'</div></div>'+
    '<div class="gd-where">'+dkSeek("line")+'<div class="gd-lab3">'+dkTimeHtml("el")+stop+dkTimeHtml("rem")+'</div></div>'+dkCtl()+dkChips(false)+
    '<div class="gd-askbar">'+dkForm()+dkTalk(ts,true)+'</div>'+dkHint(ts);
  if(L==="prompter")return dkHandle(h)+'<div class="gd-head">'+dkAv()+dkEye(lab,true)+'<span class="gd-sp"></span>'+dkAll(h)+dkAa()+dkSmall()+'</div>'+dkWords(h,"prompter")+
    '<div class="gd-where gd-hrow">'+dkTimeHtml("el")+dkSeek("hair")+dkTimeHtml("tot")+'</div><div class="gd-lab gd-lab1">'+stop+'</div>'+(typing||h==="full"?'<div class="gd-askrow">'+dkForm()+'</div>'+dkChips(false):dkChips(true))+
    '<div class="gd-botrow">'+dkCtl("gd-capsule")+dkTalk(ts)+'</div>'+dkHint(ts);
  /* Ink glass */
  /* round 21 (21.1, the developer: "too big, with too big elements"): a head row (the mascot, its name and the stop, Aa, Read all, small),
     the words full width at 18 px, the controls in one row */
  return dkHandle(h)+'<div class="gd-head">'+dkAv()+dkEye(lab,false)+'<span class="gd-sp"></span>'+dkAa()+dkAll(h,"all")+dkSmall()+'</div>'+'<div class="gd-wrow">'+dkWords(h,"ink")+'</div>'+
    '<div class="gd-where gd-hrow">'+dkTimeHtml("el")+dkSeek("dots")+dkTimeHtml("tot")+'</div>'+dkCtl()+dkChips(false)+'<div class="gd-askrow">'+dkForm()+dkTalk(ts)+'</div>'+dkHint(ts)}
function dockHtml(h){var L=dkLook(),ts=talkState();return h==="mini"?dockMini(L):dockOpen(L,h,ts)}
/* ----- the progress, the time and the ring follow the voice (4 times a second); a drag on the bar holds them (guide/controls.js) ----- */
function dkTick(){var d=ph.querySelector(".gdock");if(!d||!G.on)return;var T=dkTimes(),el=dkElapsed(T),sh=dkShare(),f=T.tot?el/T.tot:0;
  if(!G.seekDrag){var sk=d.querySelector(".gd-seek");if(sk){sk.querySelectorAll("[data-gseg]").forEach(function(s){var j=+s.dataset.gseg;s.className=j<G.i?"done":j===G.i?"now":"";var b=s.firstChild;if(b)b.style.width=(j<G.i?100:j===G.i?sh*100:0).toFixed(1)+"%"});
      sk.setAttribute("aria-valuenow",Math.round(el));sk.setAttribute("aria-valuetext",mmss(el)+" / "+mmss(T.tot)+" · "+fmt(TXT("dock_stop_of"),G.i+1,D.tour.guideSteps.length));dkKnob(sk,G.i,sh)}
    d.querySelectorAll(".gd-time").forEach(function(t){var k=t.dataset.t;t.textContent=k==="both"?mmss(el)+" / "+mmss(T.tot):k==="el"?mmss(el):k==="rem"?"-"+mmss(T.tot-el):mmss(T.tot)})}
  d.querySelectorAll(".gd-mprog .ts-progress__fill").forEach(function(b){b.style.width=(f*100).toFixed(1)+"%"});var pg=d.querySelector(".gd-ring .pg");if(pg)pg.style.strokeDasharray=(2*Math.PI*23*f).toFixed(1)+" 200"}
/* the knob on a stop's segment, at the share given */
function dkKnob(sk,j,sh){var s=sk.querySelector('[data-gseg="'+j+'"]'),k=sk.querySelector(".sk-knob");if(!s||!k)return;var a=sk.getBoundingClientRect(),r=s.getBoundingClientRect(),q=a.width/(sk.offsetWidth||1);if(!a.width)return;k.style.left=((r.left-a.left+sh*r.width)/q).toFixed(1)+"px"}
setInterval(dkTick,250);
/* ----- the voice moving: the bars (and Ink glass's ring of light) move only while the voice speaks, from its level (guide/voice.js's
   voiceLevel); still when paused. Unity: the bars are VisualElements whose style.scale follows the level each frame ----- */
var BARS={raf:0,cur:[],t0:0};
function barsLoop(){BARS.raf=0;var bs=ph.querySelectorAll(".gdock .gd-bars i");if(!bs.length||!G.on)return;var lv=voiceLevel(),t=performance.now()/1000;G.barsLvl=lv;
  for(var i=0;i<bs.length;i++){var shape=.45+.55*Math.abs(Math.sin(t*(5.3+i*1.7)+i*1.9)*Math.cos(t*(2.1+i*.6)+i)),want=.18+.82*Math.min(1,lv*shape*1.3),c=BARS.cur[i]==null?.18:BARS.cur[i];c+=(want-c)*(lv>0?.5:.35);if(lv<=0&&c<.19)c=.18;BARS.cur[i]=c;bs[i].style.transform="scaleY("+c.toFixed(3)+")"}
  BARS.raf=requestAnimationFrame(barsLoop)}
function barsStart(){if(!BARS.raf)BARS.raf=requestAnimationFrame(barsLoop)}

/* the dock replaces the captions box and the control bar; the old ones stay as the "Captions bar". Compact: no dock (the voice goes on; the
   guide's button shows the progress and a pause); Azu's own words in its bubble (Compact, and at Mini in the Looks without a line of
   words: Ink glass, Player sheet), a block's words lit in the block; at Open the words are the panel's teleprompter */
on("renderGuide.after",function(text){var old=ph.querySelector(".gdock"),oldR=old&&old.getClientRects().length?phRect(old):null,oldH=old&&old.dataset.h,oldL=old&&old.dataset.look;
  ["gdock","gbubble"].forEach(function(c){var o=ph.querySelector("."+c);if(o)o.remove()});if(!G.on||!dockOn()){if(oldR)dkMorph(oldR,null,oldL);return}
  var cap=ph.querySelector(".gcap"),bar=ph.querySelector(".gbar"),ask=ph.querySelector(".gask");if(bar)bar.remove();if(ask)ask.remove();
  var st=D.tour.guideSteps[G.i],t=text!=null?text:stepText(st),own=cap&&!blockWords(t);G.tpText=t;if(G.askOpen&&ui.dockH!=="full")ui.dockH="full";if(ui.dockH!=="peek")G.typing=false;
  var ts=talkState(),compact=ui.dockH==="compact",L=dkLook(),line=L==="paper"||L==="prompter",d=null;
  if(!compact){d=document.createElement("div");d.className="gdock h-"+ui.dockH+" lk-"+L+pipe("dock.cls","");d.dataset.h=ui.dockH;d.dataset.look=L;d.setAttribute("role","region");d.setAttribute("aria-label",TXT("dock_label"));d.innerHTML=dockHtml(ui.dockH);ph.appendChild(d)}
  /* the words: Azu's own in its bubble (Compact; Mini of a Look with no line), else in the panel; a block's words are lit in the block */
  /* round 21: at Mini and Compact a tour's words go where Speech on screen › Words during a tour says (guide/teleprompter.js):
     the teleprompter (no bubble), the bubble by the mascot's head, or Off */
  var tw=D.guide.tourWords,low=compact||ui.dockH==="mini",toBub=!low||tw==="bubble";
  if(cap){if(own&&toBub&&(compact||D.guide.bubbles==="own"&&(ui.dockH==="mini"&&(!line||!dkWordsOn())||ui.dockH==="peek"&&dkWordsOff()))){var b=document.createElement("div");b.className="gbubble";b.setAttribute("role","status");cap.classList.add("gb-text");b.appendChild(cap);ph.appendChild(b);placeBubble()}
    else cap.remove()}
  var th=d&&d.querySelector(".gd-thread");if(th){var nw=th.querySelector(".gm-now");th.scrollTop=nw&&!G.askOpen?Math.max(0,nw.offsetTop-th.offsetTop-24):th.scrollHeight}var m=ph.querySelector(".mascot");if(m)m.dataset.state=ts;
  if(d){dkTick();barsStart();if(!oldR)dkMorph(G.morphFrom||dkStarAt(),d,L);else if(oldH!==ui.dockH&&oldL===L)dkMorph(oldR,d,L);else if(G.morph&&performance.now()<G.morph.end)dkHold(d)}else if(oldR)dkMorph(oldR,null,oldL);G.morphFrom=null;
  if(d&&G.typing){var gi=d.querySelector("#gq");if(gi)gi.focus({preventScroll:true})}});
/* ----- the ✦ grows into the panel (Morph.dc.html): a tap on the ✦, or a tour starting, widens the ✦'s circle into the pill, then the
   panel (320 ms); the ✦ fades out and stays hidden while the panel shows (world/guide-button.js); closing shrinks the panel back into the
   ✦. A change of height glides the same way. Reduce Motion: a crossfade. Unity: the panel's width, height, border-radius and position
   animated (USS transitions, or experimental.animation with the named ease-out curve: no cubic-bezier in 6.3), its children's opacity
   from Azu down, the ✦'s opacity ----- */
function phRect(el){var pr=ph.getBoundingClientRect(),q=pr.height/(ph.offsetHeight||1),r=el.getBoundingClientRect();return{l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,w:r.width/q,h:r.height/q}}
/* where the ✦ is (or would be): the tour's ✦ at Compact, the card's, else its corner */
function dkStarAt(){var b=ph.querySelector(".gbtn-wrap .gbtn");if(b&&b.getClientRects().length)return phRect(b);return{l:D.guide.gbSide==="right"?ph.offsetWidth-68:12,t:ph.offsetHeight-78,w:56,h:56}}
/* the morph's length: the slow duration (Reduce Motion: its own, the motion service's) */
function dkMorphMs(){return themeMs("--ts-duration-slow")}
function dkHold(d){d.classList.add("gd-in");if(G.morph.end-performance.now()>200){d.classList.add("gd-in0");setTimeout(function(){d.classList.remove("gd-in0")},Math.max(0,G.morph.end-performance.now()-200))}setTimeout(function(){d.classList.remove("gd-in","gd-in0")},Math.max(0,G.morph.end-performance.now())+30)}
/* a morph's end: the panel on the screen now shows its own surface (a redraw during the morph made a new one) */
function dkMorphEnd(my){if(G.morph===my)G.morph=null;var c=ph.querySelector(".gdock");if(c)c.classList.remove("gd-in","gd-in0")}
function dkMorph(from,d,L){var old=ph.querySelector(".gd-morph");if(old)old.remove();var to=d?phRect(d):null;
  var mo=motionOf("transition");if(mo!=="play"){var ms=motionMs("fade");if(ms&&d&&d.animate)d.animate([{opacity:0},{opacity:1}],{duration:ms,easing:motionEase("out-cubic")});if(!d&&ms)dkStarIn(ms);return}
  var s=document.createElement("div");s.className="gd-morph lk-"+L+(d?" grow":" shrink");s.setAttribute("aria-hidden","true");s.innerHTML='<span class="gd-mstar">'+uiIcon("sparkles","fill")+'</span>';
  var tok=function(n){return getComputedStyle(ph).getPropertyValue(n).trim()},btn=tok("--ts-action-button");
  var cs=d&&getComputedStyle(d),surf=d?(L==="prompter"?getComputedStyle(ph).getPropertyValue("--ts-sheet-open"):cs.backgroundColor):null,rad=d?(L==="prompter"?themeVar("--ts-radius-xl"):cs.borderRadius):null,star=function(r){return{left:r.l+"px",top:r.t+"px",width:r.w+"px",height:r.h+"px",borderRadius:Math.min(r.w,r.h)/2+"px"}};
  var go=function(a,b,ab,bb,ar,br){Object.assign(s.style,a,{background:ab,borderRadius:ar||a.borderRadius});ph.appendChild(s);s.style.transitionDuration=dkMorphMs()+"ms";void s.offsetWidth;s.classList.add("go");Object.assign(s.style,b,{background:bb,borderRadius:br||b.borderRadius})};
  var end=performance.now()+dkMorphMs(),my=G.morph={end:end};
  if(d){d.classList.add("gd-in","gd-in0");setTimeout(function(){d.classList.remove("gd-in0")},from.w>80?60:120);var A=star(from),B={left:to.l+"px",top:to.t+"px",width:to.w+"px",height:to.h+"px"};if(from.w>80){A.borderRadius=rad}
    go(A,B,from.w>80?surf:btn,surf,null,rad);setTimeout(function(){dkMorphEnd(my);s.remove()},dkMorphMs()+20);return}
  /* closing: into the ✦ (once it is drawn: the tour's at Compact, the card's after the tour) */
  Object.assign(s.style,{left:from.l+"px",top:from.t+"px",width:from.w+"px",height:from.h+"px",borderRadius:themeVar("--ts-radius-xl"),background:tok("--ts-panel")});ph.appendChild(s);
  requestAnimationFrame(function(){var tgt=dkStarAt();go({left:from.l+"px",top:from.t+"px",width:from.w+"px",height:from.h+"px",borderRadius:themeVar("--ts-radius-xl")},star(tgt),tok("--ts-panel"),btn);s.classList.add("into");
    var w=ph.querySelector(".gbtn-wrap");if(w)w.classList.add("gd-arriving");setTimeout(function(){s.remove();var w2=ph.querySelector(".gbtn-wrap.gd-arriving");if(w2)w2.classList.remove("gd-arriving");dkMorphEnd(my)},dkMorphMs()+20)})}
function dkStarIn(ms){var w=ph.querySelector(".gbtn-wrap");if(w&&w.animate)w.animate([{opacity:0},{opacity:1}],{duration:ms,easing:motionEase("out-cubic")})}
/* the dock's markup reaches the phone's signature: its Look, its height at the start and its Open, its controls at Mini, its parts */
on("modelSig.sig",function(h){if(!sigWant(/D\.guide\.(dockStart|miniCtl|chips|panel|look|pWords|pBars|pSpeed)/))return h;var keep=ui.dockH;ui.dockH=D.guide.dockStart;var x="#dock:"+D.guide.panel+"|"+ui.dockH+"|"+(ui.dockH==="compact"?"":dockHtml(ui.dockH))+"|"+dockHtml("peek");ui.dockH=keep;return h+x});
/* the bubble sits just above the dock, its tail towards Azu */
function placeBubble(){var b=ph.querySelector(".gbubble"),d=ph.querySelector(".gdock")||ph.querySelector(".gbtn-wrap.intour"),m=ph.querySelector(".mascot");if(!b||b.classList.contains("gb-head"))return;var hd=d&&d.querySelector(".gd-hide"),top=d?Math.min(phRect(d.querySelector(".gd-mrow")||d).t,hd?phRect(hd).t:1e9):ph.offsetHeight-16;
  b.style.bottom=(ph.offsetHeight-top+10)+"px";var up=m&&m.offsetTop+30<top-b.offsetHeight-10;b.classList.toggle("tail-up",!!up)}
/* the free height for the block being told: above the dock and the bubble */
/* round 19: a beat card of the games on the tour (not one sent away) is part of what covers the card's foot, so the step's words (the hero's at the
   teaser) are placed above it too (print 17) */
function freeHeight(){var box=scr.getBoundingClientRect(),lo=box.bottom;[".gcap",".gbar",".gdock",".gbubble:not(.gb-head)",".gbtn-wrap.intour",".gtmore",".gdbeat:not(.bt-away)",".gtele:not(.tl-out)"].forEach(function(s){var e=ph.querySelector(s);if(e){var r=e.getBoundingClientRect();if(r.height)lo=Math.min(lo,r.top)}});return{top:box.top,bottom:lo}}
/* keep the talk state and the bubble's place in step with the voice */
/* a bubble shows one sentence at a time (2 lines at most), the sentence being said */
function bubbleSentence(){var b=ph.querySelector(".gbubble .gcap");if(!b)return;var ws=b.querySelectorAll(".gw"),k=Math.max(0,G.hl&&G.hl.k>=0?G.hl.k:0),sid=[],n=0;
  for(var i=0;i<ws.length;i++){sid.push(n);if(/[.!?…]["”»)]*$/.test(ws[i].textContent))n++}var cur=sid[Math.min(k,ws.length-1)];for(var j=0;j<ws.length;j++)ws[j].classList.toggle("gb-off",sid[j]!==cur)}
setInterval(function(){if(!G.on||!dockOn())return;bubbleSentence();var t=ph.querySelector(".gd-talk"),ts=talkState(),m=ph.querySelector(".mascot");if(m&&m.dataset.state!==ts)m.dataset.state=ts;/* Azu's state follows at every height (round 11: the Mini has no talk button) */if(t&&!t.classList.contains("s-"+ts)){t.className="gd-talk s-"+ts;var h=ph.querySelector(".gd-hint");if(h){h.textContent=TXT(TALKW[ts]);h.classList.toggle("on",/listening|thinking|interrupted|notheard/.test(ts))}}
  var stt=ph.querySelector(".gd-status");if(stt){var w=dkStatus(ts);if(stt.innerHTML!==w)stt.innerHTML=w}if(ph.querySelector(".gd-bars"))barsStart();placeBubble();keepStepClear()},150);
/* the conversation: the tour's lines and the questions and answers */
on("runStep.after",function(){var st=D.tour.guideSteps[G.i];if(st){var t=stepText(st);if(t&&(!G.thread.length||G.thread[G.thread.length-1].text!==t))G.thread.push({who:"azu",text:t});if(G.thread.length>60)G.thread.shift()}});
on("ask.before",function(q){G.thread.push({who:"me",text:q.trim()});G.micNote="";G.talk="idle"});
/* the answer goes to the conversation once, when it is given (spoken by any voice, or not spoken); its words show as it is said */
on("ask.after",function(t,turn){if(!t)return;G.thread.push(turn?{who:"azu",text:t,turn:turn}:{who:"azu",text:t});if(G.thread.length>60)G.thread.shift()});
on("say.before",function(text){if(G.askOpen&&G.answer&&text===G.answer)renderGuide(text)});
on("startTour.before",function(){ui.dockH=D.guide.dockStart;G.thread=[];G.talk="idle";G.askOpen=false;G.answer="";G.micNote=""});
/* ----- the talk button: a tap listens until the visitor stops; a long press is hold-to-talk; speaking, a tap interrupts and listens ----- */
function earcon(up){if(!D.guide.earcons)return;try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();var o=actx.createOscillator(),g=actx.createGain(),t=actx.currentTime;o.type="sine";o.frequency.setValueAtTime(up?620:880,t);o.frequency.exponentialRampToValueAtTime(up?880:560,t+.12);g.gain.setValueAtTime(.0001,t);g.gain.exponentialRampToValueAtTime(.08,t+.02);g.gain.exponentialRampToValueAtTime(.0001,t+.16);o.connect(g);g.connect(actx.destination);o.start(t);o.stop(t+.18)}catch(e){}}
function micBlockedNote(){return TXT(window.top!==window?"dock_mic_framed":"dock_mic_none")}
function listen(hold){var R=window.SpeechRecognition||window.webkitSpeechRecognition;if(G.on&&!G.paused&&(G.utter||G.timer)){pauseTour();G.talk="interrupted";earcon(false);haptic()}
  if(!R){heard(null,"none");return}var rec;try{rec=new R()}catch(e){heard(null,"none");return}
  rec.lang=langLocale();rec.interimResults=true;rec.continuous=!!hold;G.rec=rec;var got="";
  rec.onresult=function(ev){got="";for(var i=0;i<ev.results.length;i++)got+=ev.results[i][0].transcript;var h=ph.querySelector(".gd-hint");if(h)h.textContent=got||TXT("dock_listening")};
  rec.onerror=function(e){G.rec=null;heard(null,e.error)};rec.onend=function(){if(G.rec!==rec)return;G.rec=null;heard(got,null)};
  try{rec.start();G.talk="listening";earcon(true);haptic();renderGuide()}catch(e){heard(null,"start")}}
function heard(q,err){if(firstAnswer("heard.answer",q,err)!==undefined)return;if(q&&q.trim()){G.talk="idle";earcon(false);ask(q);return}
  G.talk="notheard";if(err&&err!=="no-speech"&&err!=="aborted"){G.micNote=micBlockedNote();ui.dockH="full";G.askOpen=true}renderGuide();try{if(navigator.vibrate)navigator.vibrate([10,60,10])}catch(e){}
  setTimeout(function(){if(G.talk==="notheard"){G.talk="idle";renderGuide();var i=ph.querySelector("#gq");if(i&&ui.dockH==="full")i.focus({preventScroll:true})}},2200)}
var talkDown=null;
ph.addEventListener("pointerdown",function(e){var t=e.target.closest("[data-talk]");if(!t)return;e.preventDefault();e.stopPropagation();var mode=D.guide.talk;
  talkDown={at:performance.now(),hold:false,timer:mode!=="tap"?setTimeout(function(){if(!talkDown)return;talkDown.hold=true;listen(true)},380):0}},true);
ph.addEventListener("pointerup",function(e){if(!talkDown)return;var td=talkDown;talkDown=null;clearTimeout(td.timer);e.stopPropagation();
  if(td.hold){if(G.rec)try{G.rec.stop()}catch(x){}return}
  if(D.guide.talk==="hold"){G.talk="notheard";G.micNote="";renderGuide();var h=ph.querySelector(".gd-hint");if(h)h.textContent=TXT("dock_hold_hint");setTimeout(function(){G.talk="idle";renderGuide()},1600);return}
  if(G.rec){try{G.rec.stop()}catch(x){}return}listen(false)},true);
/* the dock's own taps: its height, play / pause on the line, typing, Read all, a suggested question (a step's segment is the progress
   bar's: guide/controls.js seeks) */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-dock],[data-chip]");if(!t||!ph.querySelector(".gdock"))return;e.stopPropagation();
  if(t.dataset.chip!=null){ask(L(D.tour.guideAsks[+t.dataset.chip]));return}
  var k=t.dataset.dock;if(k==="hide"){ui.dockH="compact";G.askOpen=false;renderGuide();return}if(k==="cycle"){ui.dockH={mini:"peek",peek:"full",full:"mini"}[ui.dockH];G.askOpen=ui.dockH==="full";renderGuide();return}
  if(k==="mini"){ui.dockH="mini";G.askOpen=false;renderGuide();return}
  if(k==="readall"){ui.dockH=ui.dockH==="full"?"peek":"full";G.askOpen=false;renderGuide();return}
  if(k==="playpause"){if(ui.dockH==="full")return;if(G.paused)resumeTour();else{G.explicitPause=true;pauseTour();G.explicitPause=false}return}
  /* the keyboard: Open (Peek) with the typed question focused */
  if(k==="type"){ui.dockH="peek";G.typing=true;G.askOpen=false;renderGuide();var i=ph.querySelector("#gq");if(i)i.focus({preventScroll:true})}},true);
/* a swipe on the grabber (the handle, the open chevron) or on the Mini: up raises the dock one height, down lowers it; down at Mini
   hides it (Compact) when Swipe down to Compact is on */
/* the swipe ends wherever the finger lifts (the Mini sits at the foot: a swipe down leaves the phone), so its end is heard on the document */
var grabY=null;ph.addEventListener("pointerdown",function(e){if(e.target.closest(".gd-grab,.gdock.h-mini .gd-mrow"))grabY=e.clientY},true);
document.addEventListener("pointerup",function(e){if(grabY==null)return;var dy=e.clientY-grabY;grabY=null;if(Math.abs(dy)<24)return;var o=["compact","mini","peek","full"],i=o.indexOf(ui.dockH),lo=D.guide.swipeCompact?0:1;
  ui.dockH=o[Math.max(lo,Math.min(3,i+(dy<0?1:-1)))];G.askOpen=ui.dockH==="full";G.swiped=performance.now();e.stopPropagation();renderGuide()},true);
/* a swipe is not a tap: the click that follows it does nothing */
ph.addEventListener("click",function(e){if(G.swiped&&performance.now()-G.swiped<400&&e.target.closest(".gdock")){G.swiped=0;e.stopPropagation();e.preventDefault()}},true);
ph.addEventListener("submit",function(e){var f=e.target.closest(".gd-form");if(!f)return;e.preventDefault();e.stopPropagation();var i=f.querySelector("#gq");if(i&&i.value.trim()){var q=i.value;i.value="";ask(q)}},true);

/* Editor: Guide tab > Guide panel (after Captions); Places › Guide script > Suggested questions */
var LOOKW={paper:"Paper glass: the card's paper as a glass pill (Mini: the mascot, the step, a line of words, Pause) and a glass panel (Open: the mascot and its voice's bars, the words, the stops as segments, the controls with a terracotta Play, the ask field and the questions).",
  ink:"Ink glass (the Architect's pick): a dark capsule (Mini: the mascot inside its progress ring, the voice's bars, a saffron Pause) and a dark glass panel (Open: the mascot beside the words, the line said now large with its word in saffron, a line with a dot for each stop, the controls around a large saffron Play, the questions, the ask field and the microphone in its ring).",
  player:"Player sheet: a music player's mini bar docked at the foot (Mini: the mascot, the step's name, the time, Pause, Next) and a white sheet (Open: the words in a caption card with Read all, a scrubber, the time and what is left, a large black Play, the questions, a dark ask bar with Voice).",
  prompter:"Teleprompter: no box; one line of words over the paper's fade and a small capsule (Mini); Open: the words scroll up large over the fade, a hairline with its knob, the questions and the keyboard, and a capsule of controls beside a terracotta microphone."};
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var ca=d.querySelector('[data-fo="s7cap"]');if(!ca)return d.innerHTML;
  ca.insertAdjacentHTML("beforebegin",comp("s7dock","one panel for the tour's words, its controls and the conversation",
    row("Panel",pseg("D.guide.panel",["dock","captions"],["Dock","Captions bar"]),"Dock: one panel at the bottom in its Look, with its heights: Mini (the Look's pill, capsule, mini player or one line: the step, the voice, Pause and Stop), Peek (Open: the panel with the words, the progress, the controls, the questions and the ask field), Full (Open with the whole text: Read all) and Compact (hidden: the voice goes on, the guide's button shows the progress and a pause). The ✦ grows into it and it shrinks back into the ✦. The grabber or a swipe changes its height; the chevron hides it. Captions bar: the captions box over the control bar.")+
    row("Look",pseg("D.guide.look",DLOOKS.map(function(x){return x[0]}),DLOOKS.map(function(x){return x[1]})),LOOKW[dkLook()]+" Each in light and dark, the same controls, the same heights. Unity: one UXML template per Look with the same element names, swapped with its USS; no backdrop blur (a translucent fill with a light edge), a gradient as a ramp texture.",true)+
    row("Words",pseg("D.guide.pWords",["prompter","off"],["Teleprompter","Off"]),"Teleprompter: the line said now, its spoken word marked, the line before faded above it and the next below; they move up as the voice goes on (never fixed bubbles). The visitor's Aa shows or hides them, Read all shows the whole text. Off: no words in the panel (a block's words still light up in the block; the mascot's own words go to its bubble).",true)+
    row("Voice moving",pseg("D.guide.pBars",["true","false"],["On","Off"]),"On: bars (Ink glass's Mini: with the mascot's ring) move only while the voice speaks: a recorded or live voice by its level (the Lab: an AnalyserNode where the page may read the audio, else the line's own mouth curve or its word times; Unity: AudioSource.GetOutputData), the device voice by its word events. Still when paused.",true)+
    row("Speed button",pseg("D.guide.pSpeed",["true","false"],["Shown","Hidden"]),"A chip in the controls: 0.5× · 0.75× · 1× · 1.25× · 1.5× · 1.75× · 2×, the visitor's own (the voice follows at once); its first value is 1 · The mascot › Voice › Speed.",true)+
    row("Starts at",pseg("D.guide.dockStart",["mini","peek","compact"],["Mini","Peek","Compact"]),"Its height when the tour starts (the ✦ grows into it). Compact: the tour starts hidden; a tap on the guide's button brings the dock at Mini.",true)+
    row("Controls at Mini",pseg("D.guide.miniCtl",["pausestop","pause","line"],["Pause + Stop","Pause only","Tap on the line"]),"Pause + Stop: two buttons (44 px) in the Mini, in the Look's style. Pause only: the same without Stop (Stop is in Open). Tap on the line: no buttons; a tap on the Mini's line (or the voice's bars) pauses or plays, and a keyboard button asks by typing.",true)+
    row("Swipe down to Compact",pseg("D.guide.swipeCompact",["true","false"],["On","Off"]),"On: a swipe down on the Mini hides the dock (Compact); the voice goes on. Off: Mini is the lowest a swipe goes; the chevron and the guide's button still hide it.",true)+
    row("The mascot's own words",pseg("D.guide.bubbles",["own","panel"],["In a bubble","In the panel"]),"In a bubble: what the mascot says in its own words (the welcome, an ask, an answer) appears in a bubble above the Mini, its tail towards the mascot, in the Looks whose Mini has no line of words (Ink glass, Player sheet) and at Compact; Paper glass and Teleprompter show them in their Mini's line. In Open the words are the panel's. A block's words light up in the block itself. Every line also goes to the whole text (Full).")+
    row("Talk button",pseg("D.guide.talk",["both","tap","hold"],["Tap or hold","Tap","Hold"]),"The microphone in Open, beside the ask field. Tap: listens until the visitor stops speaking; a second tap sends. Hold: listens while held, sends on release. While the mascot speaks, the button interrupts it and listens. Its states show on it and in words under it (listening, thinking, go ahead, not heard). Never always-listening.")+
    row("Sounds",pseg("D.guide.earcons",["true","false"],["On","Off"]),"A short rising tone when it starts listening and a falling one when it stops (under 300 ms). With a light haptic.")+
    row("Suggested questions",pseg("D.guide.chips",["true","false"],["Shown","Hidden"]),"Chips in Open (the point's own, in the Guide script), ready to tap: a tap asks it.")+
    row("Try",'<button class="del" type="button" data-docktry="1">Try</button>',"Starts the tour with the dock.")));
  var f=innerOf(d,"s7dock");if(f)f.insertAdjacentHTML("beforeend",ownbar("s7dock")+ownPanels("s7dock"));return d.innerHTML});
/* the place's suggested questions, under its Guide script's steps (guide/tour.js, "gscript.end") */
on("gscript.end",function(e){return e+row("Suggested questions",'<div class="gasks">'+D.tour.guideAsks.map(function(q,i){return'<div class="btnrow">'+kWords(q,function(l){return'data-gask="'+i+'|'+l+'" aria-label="'+esc("Suggested question "+(i+1)+" ("+langNameEn(l)+")")+'"'})+'<button class="del" type="button" data-gaskdel="'+i+'">Remove</button></div>'}).join("")+
    '<button class="ubtn sm" type="button" data-gaskadd="1">+ Add a question</button></div>',"Chips in the guide panel, in the scope bar's language: questions a visitor might ask here. A tap asks the mascot.")});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.gask)return;e.stopImmediatePropagation();var q=t.dataset.gask.split("|");kWordSet(D.tour.guideAsks[+q[0]],q[1],t.value)},true);
ed.addEventListener("click",function(e){var t=e.target.closest("[data-gaskadd],[data-gaskdel],[data-docktry]");if(!t)return;e.stopPropagation();
  if(t.dataset.docktry){if(G.on)stopTour();D.guide.panel="dock";startTour();return}
  if(t.dataset.gaskadd)D.tour.guideAsks.push(T("",""));else D.tour.guideAsks.splice(+t.dataset.gaskdel,1);renderEditor()},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(panel|dockStart|bubbles|talk|earcons|chips|swipeCompact|azuWait|"));

/* the guide's Azu moves level with a block (beside its words, besideWords) with a hop; with none, to its resting height */
function moveMascot(el){var m=ph.querySelector(".mascot");if(!m)return;var p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth,y=120;
  if(el){var r=el.getBoundingClientRect();y=besideWords(m,Math.max(70,Math.min(ph.offsetHeight-210,(r.top-p.top)/k+10)),70,ph.offsetHeight-210,el)}if(azuTopTo(m,y))return;m.classList.remove("hop");void m.offsetWidth;m.classList.add("hop")}
/* call 102 a: while the guide's panel stands at Full it covers the guide's figure, so a change of place there is a fade (out, then in at
   the new place), never the glide of its top nor a hop behind the panel. Unity: MascotService's move, a CanvasGroup alpha tween instead
   of the position tween while the panel's height is Full */
function azuUnderPanel(){return ui.dockH==="full"&&!!ph.querySelector(".gdock.h-full")}
/* the figure's new height: at Full a fade (true: the fade plays), else its top (the CSS glide) */
function azuTopTo(m,y){var A=m.style.top||m.offsetTop+"px",B=Math.round(y)+"px",f=motionMs("fade");
  if(!azuUnderPanel()||!m.animate||!f||A===B||motionOf("travel")==="cut"){m.style.top=B;return false}
  m.style.transition="none";m.style.top=B;void m.offsetWidth;
  m.animate([{opacity:1,top:A},{opacity:0,top:A,offset:.5},{opacity:0,top:B,offset:.5},{opacity:1,top:B}],{duration:f+f,easing:motionEase("linear")});
  G.azFade={at:performance.now(),ms:f+f,from:A,to:B};requestAnimationFrame(function(){m.style.transition=""});return true}
/* Azu's place: never under the dock or the bubble; with the bubble on the welcome (the hero), it sits beside the bubble, just above the dock */
function pointAt(tg){var m=ph.querySelector(".mascot");if(!m)return;if(G.moment)tg=null;var st=D.tour.guideSteps[G.i],b=ph.querySelector(".gbubble");
  if(dockOn()&&b&&st&&st.ref==="hero"){var y0=Math.max(70,b.offsetTop+b.offsetHeight-64),gw=ph.querySelector(".gbtn-wrap.intour.side-right");if(gw)y0=Math.max(70,Math.min(y0,gw.offsetTop-70));if(Math.abs((parseFloat(m.style.top)||0)-y0)>2)m.style.top=y0+"px";m.classList.remove("pointing");gestureEnd("point","the welcome: nothing to point at");return}
  if(!tg){m.classList.remove("pointing");gestureEnd("point","nothing told to point at");azuKeep(m);return}
  /* the 3D model points with its own clip (the point gesture, below), as the ✦'s Azu does */
  azuPlace(m,tg.y,tg.el,false);
  /* the head looks at the part told (a Placement gesture: mascot/azu3d.js's az3dAim reads it while it is fresh); the point plays only
     through the director (mascot/director.js: one moving thing at a time, Mascot Off; asked each frame, a decision only when it changes) */
  G.azLookAt={x:tg.x,y:tg.y,key:"step:"+G.i+":"+(tg.el&&tg.el.dataset&&tg.el.dataset.ref||""),at:performance.now()};
  if(!gesturePlay("point").ok){m.classList.remove("pointing");return}
  m.classList.add("pointing")}
/* the tour stops: its point ends with it (the director holds no gesture of a tour that is gone) */
on("stopTour.before",function(){gestureEnd("point","the tour stopped");azSitEnd(false);G.azSitNo=null;var m=ph.querySelector(".mascot");if(m&&m.dataset.azPlace){delete m.dataset.azPlace;m.style.right=""}})
/* guidance round 15b: Azu's height, level with what is told (ty, in the phone's px) and never over a word; asked every frame by
   guide/focus.js's loop, so it follows the scroll. The 2 px dead band (no jitter while the scroll glides) no longer keeps Azu where it now
   covers a word: a smooth scroll lands a pixel or two from where Azu was placed, the words moved under it, and Azu stood there 1-5 px into
   a line. stay: only step off a word, from where it stands (paused: the visitor's own scroll). Unity: the same placement on the
   ScrollView's scroll end (and each frame of a scroll tween) */
/* P3.4a2 (call 27): Where the mascot waits while the words scroll (D.guide.azuWait; Guide › 7.1 › Manner). The place is worked out every
   frame, but while the tour scrolls (its glide, the step's own placing, or the scroll still moving since the last frame) the mascot holds
   where it is: it moves once the scroll lands, or when the told line changes at rest; it never glides over the words being scrolled.
   Beside the words (A, the default): level with the told line, beside it. By the ✦ (B): when no height beside the told words is free of
   them, it parks above the ✦ in the foot band (the dock's right end where the dock stands for the ✦). Under Reduce Motion the move is a
   cut (guide/focus.css). Unity: MascotService.PlaceBesideTold, called on the card ScrollView's scroll end (TourScroller.Landed) and on
   the voice's line change (GuideVoiceService.LineChanged), never per frame of a scroll */
D.guide.azuWait="beside";
/* the scroll's state for the mascot: "moving" (the tour's glide or its placing runs, or the scroll moved since the last frame), "settling"
   (still for less than the base duration: the tour's own second placing starts a moment after its glide lands, one landing, not two) or ""
   at rest */
function azuScrolling(){var st=scr.scrollTop,was=G.azSt,now=performance.now();G.azSt=st;
  if(!!(typeof TS!=="undefined"&&TS.tw)||now<(G.autoScrollTill||0)||(was!=null&&Math.abs(st-was)>.5)){G.azStill=now;return"moving"}return now-(G.azStill||0)<themeMs("--ts-duration")?"settling":""}
/* a move begun just before the scroll (the told line changed as the visitor tapped Next) stops where it is when the scroll starts: the
   mascot never glides while the words scroll (its 0.6 s travel would run on into the scroll). Unity: MascotService kills its top tween
   on TourScroller.Started */
on("tourScroll.start",function(){var m=ph.querySelector(".mascot");if(!m||!G.on)return;var t=m.offsetTop;if(Math.abs(t-(parseFloat(m.style.top)||0))<.5)return;
  m.style.transition="none";m.style.top=t+"px";void m.offsetWidth;m.style.transition=""});
/* B's place: in the foot band, standing behind the ✦ (its column over the ✦'s, its feet a space-2 down behind the ✦'s row, which is drawn
   over them: clear of the told words' eyebrow above); where the dock stands
   for the ✦, above the dock's right end. None when neither shows. Returns {y, right} in the phone's px. (The finish: it stood beside the
   ✦, feet level, which in a tour is under the ✦ row's own Pause and its words: hidden there) */
function azuPark(m){var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,mr=m.getBoundingClientRect(),w=mr.width/q,h=mr.height/q,gap=parseFloat(themeVar("--ts-space-2")),
    b=ph.querySelector(".gbtn-wrap .gbtn"),d=ph.querySelector(".gdock");
  if(b&&b.getClientRects().length){var r=b.getBoundingClientRect(),row=b.closest(".gbtn-wrap")||b,rt=(row.getBoundingClientRect().top-pr.top)/q,cx=(r.left+r.width/2-pr.left)/q;
    return{y:Math.round(rt+gap-h),right:Math.round(ph.offsetWidth-cx-w/2)}}
  if(d&&d.getClientRects().length){var dr=d.getBoundingClientRect();return{y:Math.round((dr.top-pr.top)/q-h-gap),right:Math.round(ph.offsetWidth-(dr.right-pr.left)/q)}}
  return null}
function azuPlace(m,ty,el,stay){var fb=freeHeight(),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,lo=(fb.bottom-pr.top)/q-72,cur=parseFloat(m.style.top)||0;
  /* while the words move the mascot holds; once they land it waits out the settling only where it stands clear of them: a landing that
     left words under it is stepped off at once (it stood on them for the settling and its 150 ms loop, about 0.5 s, before) */
  var sc=azuScrolling();if(sc==="moving"||sc==="settling"&&!azuOver(m,cur,wordBoxes(el)).length)return cur;
  var y=stay?cur:Math.max(70,Math.min(lo,ty-27)),over=azuOver(m,cur,wordBoxes(el)).length;if(stay&&!over)return cur;
  y=besideWords(m,y,70,lo,el);
  /* P8.1: no free height beside the told words: the edge lean (mascot/placement.js), first at the right edge (partly past it, side on),
     then the left edge, the change of side a hop over the block between; the place it already has is kept while it stays free */
  /* then the sit on the told block's top edge (mascot/peek.js: a free point of the edge), before the left edge's change of side */
  var y1=stay?cur:Math.max(70,Math.min(lo,ty-27)),covered=azuOver(m,y,wordBoxes(el)).length,ed=covered?azuEdgeTry(m,y1,70,lo,el,["right"]):null,key="step:"+G.i;
  if(!ed&&covered&&el&&G.on){if(G.azSit&&G.azSit.hold&&G.azSit.key===key)return cur;if(!G.azSitNo||G.azSitNo!==key){if(azPeek(el,{hold:true,key:key}))return cur;G.azSitNo=key}}
  if(G.azSit&&G.azSit.hold)azSitEnd(false);
  if(!ed&&covered)ed=azuEdgeTry(m,y1,70,lo,el,["left"]);
  if(ed){azuEdgeSet(m,ed,el);if(Math.abs(cur-ed.y)>2)azuTopTo(m,ed.y);return ed.y}
  if(m.dataset.azPlace)azuEdgeSet(m,null,el);
  var park=D.guide.azuWait==="star"&&azuOver(m,y,wordBoxes(el)).length?azuPark(m):null;
  /* the finish: no free height beside the told words and no park (A, or B with no ✦): it waits under the open panel (round 15's place: the
     panel's top a space-5 above its head), never over a told word (a new tile no longer starts there, so the place is taken here) */
  if(!park&&azuOver(m,y,wordBoxes(el)).length){var dk=ph.querySelector(".gdock");if(dk&&dk.getClientRects().length&&!dk.classList.contains("h-mini")){var dr=dk.getBoundingClientRect(),dy=(dr.top-pr.top)/q+parseFloat(themeVar("--ts-space-5"));if(dy+m.offsetHeight<=(dr.bottom-pr.top)/q)y=dy}}
  if(park){y=park.y;m.style.right=park.right+"px"}else if(m.classList.contains("az-park"))m.style.right="";m.classList.toggle("az-park",!!park);
  if(Math.abs(cur-y)>2||over)azuTopTo(m,y);return y}
/* its row: on Guide › 7.1 The mascot › Manner; its demo the tour on a tall block (the ring on the mascot), so each value is seen */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var r=rowEl(d,"s7mascot","Moods");
  if(r)r.insertAdjacentHTML("afterend",row("Where the mascot waits while the words scroll",pseg("D.guide.azuWait",["beside","star"],["Beside the words","By the ✦"]),
    "While the tour scrolls to the next part of the card, the mascot stays where it is and moves once the scroll lands (or when the told line changes), so it never glides over the words. Beside the words: it stands level with the told line, beside it. By the ✦: when there is no free room beside the told words, it waits by the ✦ at the foot of the screen."));
  return d.innerHTML});
rowDemos({"D.guide.azuWait":{tour:"g2",dock:"compact",ring:".mascot"}});
/* not pointing (Azu points Off, a pause, Ask): placed by moveMascot as the step starts, before the block's scroll lands, Azu was never
   placed again. Now, playing, it follows the block as when it points (without the arm); paused, it only steps off a word scrolled under
   it. Never in a Moment, a beat of the tour or Find it on the wall (their own places), nor while it waits under the panel (round 15) */
function azuKeep(m){var st=D.tour.guideSteps[G.i],el=st&&st.act!=="intro"&&stepEl(st);if(!el||!m.getClientRects().length||G.moment||(G.gd&&G.gd.bt)||/\b(gd-onbeat|gd-findto|center)\b/.test(m.className))return;
  var d=ph.querySelector(".gdock"),mr=m.getBoundingClientRect();if(d&&d.getClientRects().length){var dr=d.getBoundingClientRect(),ov=Math.max(0,Math.min(mr.right,dr.right)-Math.max(mr.left,dr.left))*Math.max(0,Math.min(mr.bottom,dr.bottom)-Math.max(mr.top,dr.top));if(ov>=.9*mr.width*mr.height)return}
  var r=el.getBoundingClientRect(),box=scr.getBoundingClientRect(),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,seen=r.bottom>box.top&&r.top<box.bottom;
  azuPlace(m,seen?((Math.max(r.top,box.top)+Math.min(r.bottom,box.bottom))/2-pr.top)/q:0,el,G.paused||G.askOpen||!seen)}
/* Azu points from beside the block, never over words: the ink of the words on the screen (each line of text, as a Range draws it:
   the block's and its neighbours') is measured, and Azu takes the nearest height where its tile covers none of them (above or below a
   line, or beside the block). Unity: the glyph boxes from TextElement.PostProcessTextVertices, the same search on the Azu element's top.
   Round 15b: the boxes are kept while the scroll, the phone, the card's height, where the sheet's scroll sits in the phone and where the told
   block sits (its top and height) are unchanged, and for 300 ms at most (measured again once a font has loaded too). On the first tour
   after the page loads the words of the told block moved under Azu with every one of those unchanged (the card's fonts and pictures still
   settling): the boxes were stale, Azu stood on a place "free" by them, 103 px² over a line, and the 2 px dead band kept it there
   (Unity: the glyph boxes measured again on the ScrollView's, the block's and its labels' geometryChanged) */
if(document.fonts&&document.fonts.addEventListener)document.fonts.addEventListener("loadingdone",function(){G.wbKey=null});
function wordBoxes(el){var pk=ph.getBoundingClientRect(),qk=pk.height/ph.offsetHeight,er=el?el.getBoundingClientRect():null,
    key=G.i+"|"+ui.view+"|"+scr.scrollTop.toFixed(1)+"|"+ph.offsetHeight+"|"+scr.scrollHeight+"|"+((scr.getBoundingClientRect().top-pk.top)/qk).toFixed(1)+"|"+(er?((er.top-pk.top)/qk).toFixed(1)+"/"+(er.height/qk).toFixed(1):0);var now=performance.now();if(G.wbKey===key&&G.wbEl===el&&now-G.wbAt<300)return G.wb;G.wbEl=el;G.wbAt=now;
  var out=[],pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,sb=scr.getBoundingClientRect(),w=document.createTreeWalker(scr,NodeFilter.SHOW_TEXT),n,rg=document.createRange();
  while((n=w.nextNode())){if(!/\S/.test(n.nodeValue)||!n.parentElement)continue;var pb=n.parentElement.getBoundingClientRect();if(pb.bottom<sb.top||pb.top>sb.bottom||!pb.height)continue;
    var cs=getComputedStyle(n.parentElement);if(cs.visibility==="hidden"||cs.display==="none"||cs.opacity==="0")continue;rg.selectNodeContents(n);
    Array.prototype.forEach.call(rg.getClientRects(),function(r){if(r.width&&r.height&&r.bottom>sb.top&&r.top<sb.bottom)out.push({l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q})})}
  G.wbKey=key;G.wb=out;return out}
/* round 15b: a line counts when Azu's box comes within 1 px of it, above or below (it allowed 1 px into it): with the sub-pixel of a
   smooth scroll's end and the 2 px dead band, Azu could rest 1.3-1.8 px into a line (21-103 px²) that this check called clear. Beside it
   the 1 px of a line box's edge still does not count */
/* (P8.1: while it leans at an edge, its place beside the words is still judged in its own column, right:8, never where it leans) */
function azuOver(m,y,boxes,x){var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,r=m.getBoundingClientRect();if(!x&&m.dataset.azPlace){var W=ph.offsetWidth,w=m.offsetWidth;x={l:W-8-w,r:W-8}}
  var l=x?x.l:(r.left-pr.left)/q,rt=x?x.r:(r.right-pr.left)/q,h=r.height/q;
  return boxes.filter(function(b){return b.r>l+1&&b.l<rt-1&&b.b>y-1&&b.t<y+h+1})}
/* P8.1, the edge lean in the tour: the figure's box at a side's edge place ({l, r}: the part inside the phone, what can cover words), its
   CSS right, from the figure as it stands facing the visitor (kept while it leans: G.azTourFr) */
function azuEdgeX(m,side){var w=m.offsetWidth,W=ph.offsetWidth,eo=azEdgeNow();if(!eo)return null;if(!m.dataset.azPlace||!G.azTourFr){var a=gdPR(m);G.azTourFr=gdFigRel(m,a)}
  var A=azEdgeBox(side,W,G.azTourFr,w,m.offsetHeight,0,eo.in_view);return{l:Math.max(0,A.l),r:Math.min(W,A.r),right:W-A.r}}
/* the nearest free height for a side's edge place (none in reach: null): {at: "edge-right" | "edge-left", y, right} */
function azuEdgeTry(m,y,top,lo,el,sides){var boxes=wordBoxes(el),h=m.offsetHeight,out=null;
  (sides||["right","left"]).some(function(sd){var x=azuEdgeX(m,sd);if(!x)return true;var best=null;
    if(!azuOver(m,y,boxes,x).length)best=y;else boxes.forEach(function(b){[b.t-h-3,b.b+3].forEach(function(c){if(c<top||c>lo||azuOver(m,c,boxes,x).length)return;if(best===null||Math.abs(c-y)<Math.abs(best-y))best=c})});
    if(best!==null)out={at:"edge-"+sd,y:Math.round(best),right:Math.round(x.right)};return out!==null});
  return out}
/* take a place (null: back beside the words): its right, its data-az-place (the 3D stance reads it); a change of side (the right column
   to the left edge, or back) hops over the told block and its words (mascot/placement.js's hopArc and hopPlay) */
function azuEdgeSet(m,ed,el){var was=m.dataset.azPlace||"",at=ed?ed.at:"";if(was===at)return;
  var side0=was==="edge-left"?-1:1,side1=at==="edge-left"?-1:1,from=gdPR(m);
  if(at){m.dataset.azPlace=at;m.style.right=ed.right+"px";gesturePlay("edge",{why:"the tour: no free height beside the told words"})}else{delete m.dataset.azPlace;m.style.right="";G.azTourFr=null}
  if(side0===side1)return;
  m.style.transition="none";if(ed)m.style.top=ed.y+"px";void m.offsetWidth;var to=gdPR(m),fr=G.azTourFr||gdFigRel(m,to),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,
    /* what lies between: the told block (its words and its picture inside it); the arc clears its top edge */
    obs=el?[(function(r){return{l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q}})(el.getBoundingClientRect())]:[],
    arc=azuUnderPanel()?{fade:"the panel at Full covers the figure",from:(from.l-to.l)+"px "+(from.t-to.t)+"px",to:"0px 0px",over:[]}:hopArc(from.l-to.l,from.t-to.t,0,0,fr,{l:to.l,t:to.t},obs,gestureMay("hop").o.lift_px||0,ph.offsetHeight);
  G.azLastArc=arc;hopPlay(m,arc,side1>side0?1:-1,arc.fade?"the tour: a change of side, faded ("+arc.fade+")":"the tour: a change of side");requestAnimationFrame(function(){m.style.transition=""})}
function azuCover(m,y,boxes){return azuOver(m,y,boxes).reduce(function(a,b){var r=m.getBoundingClientRect(),q=ph.getBoundingClientRect().height/ph.offsetHeight,h=r.height/q;return a+Math.max(0,Math.min(b.b,y+h)-Math.max(b.t,y))},0)}
/* the nearest height with no word under Azu; none in reach: the least covered of them (round 15b: it stayed where it was, over the words) */
function besideWords(m,y,top,lo,el){if(!el)return y;var boxes=wordBoxes(el);if(!azuOver(m,y,boxes).length)return y;var h=m.getBoundingClientRect().height/(ph.getBoundingClientRect().height/ph.offsetHeight),best=null,least=y,lv=azuCover(m,y,boxes);
  boxes.forEach(function(b){[b.t-h-3,b.b+3].forEach(function(c){if(c<top||c>lo)return;if(azuOver(m,c,boxes).length){var v=azuCover(m,c,boxes);if(v<lv){lv=v;least=c}return}if(best===null||Math.abs(c-y)<Math.abs(best-y))best=c})});
  return best===null?least:best}
/* each row's demo: the tour at that height, the part ringed; a swipe; the talk button; the chips at Peek */
rowDemos({"D.guide.look":{tour:"g1",dock:"peek",ring:".gdock"},"D.guide.pWords":{tour:"g1",dock:"peek",ring:".gd-tp|.gd-wrow|.gdock"},"D.guide.pBars":{tour:"g1",dock:"mini",ring:".gd-bars|.gdock"},
  "D.guide.pSpeed":{tour:"g1",dock:"peek",ring:".gd-speed|.gd-ctl"},"D.guide.panel":{tour:"g1",ring:".gdock|.gbar"},"D.guide.dockStart":{tour:"g1",ring:".gdock|.gbtn-wrap.intour"},"D.guide.miniCtl":{tour:"g1",dock:"mini",ring:".gd-mini|.gd-line"},
  "D.guide.swipeCompact":{tour:"g1",dock:"mini",act:function(){var g=ph.querySelector(".gd-grab");if(g)gsTouch(g,90)},ring:function(){return ui.dockH==="compact"?".gbtn-wrap.intour":".gd-grab"}},
  "D.guide.bubbles":{tour:true,ring:".gbubble|.gd-tp|.gtele"},"D.guide.talk":{tour:"g1",dock:"peek",ring:".gd-talk"},"D.guide.earcons":{tour:"g1",dock:"peek",act:function(){earcon(true)},ring:".gd-talk"},"D.guide.chips":{tour:"g1",dock:"peek",ring:".gd-chips"}});
