/* The Guide's tour: its settings and steps (D.guide, D.tour.guideSteps), startTour, runStep (a step's line heard: tourStep.ended), next, the captions (renderGuide) and the teaser; its length (tourMinutes). */
Object.assign(D.guide,{heroButton:true,block:true,music:true,captions:true,highlight:true,coach:true,mascot:true,ask:"ai"});
/* a guide setting as the visitor gets it: the visitor's own choice (P.guide: Settings › The guide, the tour's CC / Aa) where the App's
   Settings offer it (D.app.settings.guide), else the author's (D.guide). The visitor's choice never writes D (STATE_MAP.md); the voice
   and its speed are the voice service's (services/voice.js) */
function guideSetting(k){return D.app.settings.guide[k]!==false&&P.guide[k]!=null?P.guide[k]:D.guide[k]}
/* the written tour of the Ribeira Palace; a step's tags say which visits and audiences hear it (core/scope.js scopeShown, merge P3.5b6):
   g5 and g8 From Normal (a Quick visit leaves them out), g7x Deep only (what was lost, told on a Deep visit). The steps that ask the
   visitor (their Kind, call 100 d): g2 and g6 are Requests (mascot/attention.js: tap the flip card, drag across the before and after; their
   own Remind and Come closer lines), g9 a Quiz (guide/person.js: the visitor's own answer). In a tour on the wall (round P9.1, their
   On the wall rows, world/step-onwall.js): g4's ships sail by the quay at "river" (its 17th word, Expert's line), g7 offers the earthquake's
   scene after its line */
D.tour.guideSteps=[
 {id:"g0",view:"main",ref:"hero",act:"teaser",text:TAud({expert:T("The Ribeira Palace: the royal residence for about two and a half centuries, until the earthquake of 1755. Let us go through what is known of it.","O Paço da Ribeira: residência real durante cerca de dois séculos e meio, até ao terramoto de 1755. Vejamos o que se sabe dele."),fun:T("Hi! I'm {name}. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?","Olá! Sou o {name}. Reis e rainhas viveram aqui, junto ao rio, durante muito tempo. Queres ver o palácio deles?")})},
 {id:"g1",view:"main",ref:"b:b_facts",act:"show",text:T("It was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.","Foi casa real durante cerca de duzentos e cinquenta anos, até se perder a um de novembro de 1755.")},
 {id:"g2",view:"main",ref:"b:b_fun",act:"show",kind:"request",request:{act:"tap",on:"flip"},asks:{remind:T("Go on, tap the card to flip it.","Vá, toque no cartão para o virar."),closer:T("Just one tap on the card, and you'll see what's on the other side.","Basta um toque no cartão e vê o que está do outro lado.")},text:T("Here is something surprising. Tap the card to flip it.","Aqui está algo surpreendente. Toque no cartão para o virar.")},
 {id:"g3",view:"story",ref:"r:r1",act:"open",text:T("Want to see the palace as it really was? Two hundred and fifty years by the river.","Quer ver o paço como era de verdade? Duzentos e cinquenta anos à beira-rio.")},
 {id:"g4",view:"story",ref:"r:r2",act:"read",onWall:"rp2",onWallAt:"word",onWallWord:{"en|expert":16,"en|fun":22,"pt|expert":17,"pt|fun":24},text:null},
 {id:"g5",view:"story",ref:"r:r5",act:"show",tags:{len:"classic"},text:T("Inside: a library of some seventy thousand books, the royal archive, a chapel, and next door a brand new opera house.","Lá dentro: uma biblioteca com cerca de setenta mil livros, o arquivo real, uma capela e, ao lado, uma ópera acabada de construir.")},
 {id:"g6",view:"story",ref:"r:r6",act:"show",kind:"request",request:{act:"drag",on:"compare"},asks:{remind:T("Drag the line across the picture.","Arraste a linha sobre a imagem."),closer:T("Slide it all the way across, and see what changed.","Deslize até ao fim e veja o que mudou.")},text:T("Drag across the picture: the palace before 1755, and the square that took its place.","Arraste sobre a imagem: o palácio antes de 1755 e a praça que ficou no seu lugar.")},
 {id:"g7",view:"story",ref:"r:r9",act:"read",onWall:"quake1755",onWallAt:"end",text:null,more:T("The king and his family were at Belém that morning, outside the city, and were spared.","O rei e a família estavam em Belém nessa manhã, fora da cidade, e escaparam.")},
 {id:"g7x",view:"story",ref:"r:r9",act:"show",tags:{len:"deep"},text:T("What was lost with it: the library of some seventy thousand books and the royal archive, burnt in the fire that followed the earthquake.","O que se perdeu com ele: a biblioteca de cerca de setenta mil livros e o arquivo real, queimados no incêndio que se seguiu ao terramoto.")},
 {id:"g8",view:"main",ref:"b:b_gal",act:"show",tags:{len:"classic"},text:T("Back on the card, the gallery shows the square through three centuries.","De volta ao cartão, a galeria mostra a praça ao longo de três séculos.")},
 {id:"g9",view:"main",ref:"b:b_quiz",act:"show",kind:"quiz",ans:"g4",text:T("Ready for a question? Which king moved the court to the river? Tap your answer.","Pronto para uma pergunta? Que rei mudou a corte para o rio? Toque na sua resposta.")},
 {id:"g10",view:"main",ref:"hero",act:"end",text:T("That was the Ribeira Palace. Ask me anything, or explore on your own.","Este foi o Paço da Ribeira. Pergunte-me o que quiser, ou explore sozinho.")}];
var G={on:false,i:0,paused:false,waiting:false,timer:null,utter:null,words:[],music:null,askOpen:false,answer:"",busy:false,ctl:null};
/* the tour's length in minutes, as the hero's button and the guidance's invitation (A tour of {point}) say it: a point's (id; the open
   one when none) as a module answers (guidance round 16: a tour made from the card, its words at the voice's speed), else the written
   tour's 3 */
function tourMinutes(id){var m=firstAnswer("tourMinutes.answer",id);return m!==undefined?m:3}
/* a tour's length in words (round 16b, the developer): under 2 minutes "short", from 2 its minutes ("3 min"); round 16c (the developer:
   the minutes everywhere): the hero's button, the Guide block's line and the ✦ menu's Start the tour all say it */
function tourLength(m){return+m<2?TXT("guide_duration_short"):fmt(TXT("guide_duration"),m)}
/* a step's line: a module may answer for it (stepText.answer: a step staged out of the wall says what to do there, world/world-stage.js),
   else its own words, else its story row's */
/* the version of a step's line the phone hears now (call 113 b): its own cell's key (language and audience: the declared kind of
   D.tour.guideSteps.*.text, core/scope.js), what a word tapped in the line is stored by */
function stepVersion(ctx){return scopeKey("D.tour.guideSteps.0.text",ctx||scopeNow())||""}
/* a version's name in the Editor: "Expert · EN" */
function stepVersionName(ver){var o=scopeKeyCtx("D.tour.guideSteps.0.text",ver);return[AUDN[o.audience]||o.audience,String(o.lang||"").toUpperCase()].filter(Boolean).join(" · ")}
/* the step's line in one version (its own words, else its story row's), its words as the voice splits them */
function stepWordsIn(st,ver){var o=st.text||(function(){var r=byId(D.poi.story,String(st.ref||"").slice(2));return r&&r.c?r.c.text:null})(),t=o&&typeof o==="object"?o[ver]:"";return String(t||"").match(/\S+/g)||[]}
/* the Editor's "when" of a step's moment row (the Gesture row, the On the wall row; call 113 b): At the start / At the end / At a word;
   at a word, the line's words in the version shown (the scope bar's language and audience) to tap, the one tapped lit, and under them each
   version's word, "not set" where none was tapped (that version plays at the step's start). p: the step's path; atK, wordK: its fields */
function stepMomentHtml(p,st,atK,wordK){var ver=stepVersion(),m=stepMomentOf(st[atK],st[wordK],ver),ws=String(stepText(st)||"").match(/\S+/g)||[],
    h=pseg(p+"."+atK,["start","end","word"],["At the start","At the end","At a word"]);
  if(String(st[atK]||"")!=="word")return h;if(!st[wordK]||typeof st[wordK]!=="object")st[wordK]={};
  h+=segOf(ws.map(function(w,i){return{attrs:'data-set="@'+p+"."+wordK+"."+ver+'" data-v="'+i+'"',label:esc(w),on:m.word===i}}),"seg--words stg-words");
  return h+'<div class="uses stg-vers" data-stgvers="'+esc(wordK)+'">'+scopeCombos(scopeDims("D.tour.guideSteps.0.text")).map(function(c){var v=stepVersion(c),n=st[wordK][v],w=n!=null?stepWordsIn(st,v)[+n]:"";
    return'<span class="stg-ver'+(v===ver?" on":"")+'" data-ver="'+esc(v)+'">'+esc(stepVersionName(v))+": "+(n==null?"<i>not set</i>":w?"“"+esc(w)+"”":"word "+(+n+1))+'</span>'}).join(" · ")+'</div>'}
/* the marks of a step's moment for the version shown: its word not set (it plays at the start), or not in this version's line */
function stepMomentMarks(st,atK,wordK,words){var ver=stepVersion(),m=stepMomentOf(st[atK],st[wordK],ver),out=[];
  if(m.unset)out.push({k:"not set",t:"No word tapped for "+stepVersionName(ver)+": it plays at the step's start. Tap its word in this version's line."});
  else if(m.at==="word"&&m.word>=words)out.push({k:"no such word",t:"Its word is not in this version's line: it plays at the step's end."});return out}
function stepText(st){var w=firstAnswer("stepText.answer",st);if(w!==undefined)return w;if(st.text)return L(st.text);var r=byId(D.poi.story,st.ref.slice(2));return r&&r.c?L(r.c.text):""}
/* ----- the music bed (round 11): a track that loops under the voice and ducks while Azu speaks. Music volume 0-100 % (15), Under the
   voice: how low it ducks, a share of its volume (30 %); Track: the manifest's approved tracks (../music/tracks.js: id, name, file,
   licence, author, source; the first the default), the Soft drone (built in: three sine tones), or Add your own… (a file, this session).
   The visitor's Settings › The guide › Music picks a feeling and a volume of their own (Visitor can choose the music). The Lab: a
   looping <audio> (a file from this computer: its volume is the gain, the page may not route it through Web Audio) or the drone's
   GainNode. Unity: an AudioSource with loop, an AudioMixer group and two snapshots (normal / ducked) blended while the voice speaks;
   Add your own is an AudioClip field in the POI Editor ----- */
/* the developer, 2026-11-28 (P10.8): the tours play their music by default, the Explorer track at 75 %, to make them livelier; it ducks
   under Azu's voice (musicDuck) and the visitor's own pick in Settings › The guide › Music still wins */
D.guide.musicVol=75;D.guide.musicDuck=30;D.guide.musicTrack="exploration";
var MUSIC_FULL=1/3;
window.MUSICTRACKS=window.MUSICTRACKS||[];
scriptFirst(["music/tracks.js","../music/tracks.js"],renderEditorLater);
function musicTracks(){var seen={};return(window.MUSICTRACKS||[]).filter(function(t){if(!t||!t.id||seen[t.id])return false;seen[t.id]=1;return true})}
/* a track whose licence asks for it (CC BY-SA) carries its credit line {en, pt}: shown under its choice and in Settings' Music credits */
function musicCredit(id){var t=musicTrackById(id);return t&&t.credit?L(t.credit):""}
function musicCredits(){return musicTracks().filter(function(t){return t.credit}).map(function(t){return L(t.credit)})}
function musicTrackById(id){return musicTracks().filter(function(t){return t.id===id})[0]||null}
/* the track that plays now: the visitor's choice, else the Editor's (Music bed On: its Track; Off: none) */
function musicPick(){var v=P.guide.music;if(v!=null&&D.app.settings.guide.music!==false)return v;return D.guide.music?D.guide.musicTrack:"off"}
function musicVol(){var v=P.guide.musicVol!=null&&D.app.settings.guide.music!==false?P.guide.musicVol:D.guide.musicVol;return Math.max(0,Math.min(100,+v||0))/100}
/* what a pick plays, and why when it stands in for another (no silent fallback) */
function musicSource(id){if(id==="drone")return{kind:"drone",name:"Soft drone (built in)"};
  if(id==="own")return G.musicOwn?{kind:"file",url:G.musicOwn.url,name:G.musicOwn.name}:{kind:"drone",name:"Soft drone (built in)",why:"no file chosen yet for Add your own…"};
  var t=musicTrackById(id);return t?{kind:"file",url:t.url||t.file,name:L(t.name),t:t}:{kind:"drone",name:"Soft drone (built in)",why:"“"+id+"” is not in music/tracks.js on this page"}}
/* the level: the volume, ducked under the voice */
function musicTarget(){var g=G.music;if(!g)return 0;var v=musicVol()*(g.kind==="drone"?MUSIC_FULL:1);return g.ducked?v*(Math.max(0,Math.min(100,+D.guide.musicDuck))/100):v}
function musicLevel(){var g=G.music;if(!g)return 0;return g.kind==="drone"?g.gain.gain.value:g.audio.volume}
function musicSet(fast){var g=G.music;if(!g)return;var v=musicTarget();if(g.kind==="drone"){g.gain.gain.setTargetAtTime(v,actx.currentTime,fast?0.02:0.3);return}
  clearInterval(g.tw);if(fast){g.audio.volume=Math.min(1,v);return}var a=g.audio;g.tw=setInterval(function(){var d=v-a.volume;if(Math.abs(d)<.004){a.volume=Math.min(1,v);clearInterval(g.tw);return}a.volume=Math.max(0,Math.min(1,a.volume+d*.25))},40)}
function musicOn(on,id){try{var want=on?(id||musicPick()):"off";if(G.music&&(!on||G.music.id!==want)){var g=G.music;G.music=null;clearInterval(g.tw);if(g.kind==="drone"){g.oscs.forEach(function(o){try{o.stop()}catch(e){}});g.gain.disconnect()}else{g.audio.pause();g.audio.src=""}}
  if(!on||want==="off"){G.musicNow=null;musicNowShow();return}if(G.music)return;var src=musicSource(want);
  if(src.kind==="drone"){actx=actx||new (window.AudioContext||window.webkitAudioContext)();if(actx.state==="suspended")actx.resume();var gn=actx.createGain();gn.gain.value=0.0001;gn.connect(actx.destination);var oscs=[];
    [196,246.9,293.7].forEach(function(f,i){var o=actx.createOscillator();o.type="sine";o.frequency.value=f;var l=actx.createOscillator(),lg=actx.createGain();l.frequency.value=.07+i*.03;lg.gain.value=1.2;l.connect(lg);lg.connect(o.frequency);o.connect(gn);o.start();l.start();oscs.push(o,l)});
    G.music={id:want,kind:"drone",gain:gn,oscs:oscs,ducked:false}}
  else{var a=new Audio(src.url);a.loop=true;a.preload="auto";a.volume=0;G.music={id:want,kind:"file",audio:a,ducked:false};var p=a.play();if(p&&p.catch)p.catch(function(){})}
  G.musicNow=src;musicNowShow();musicSet(false)}catch(e){}}
function musicDuck(d){if(!G.music||G.music.ducked===!!d)return;G.music.ducked=!!d;musicSet(false)}
/* a change in the Editor or Settings: the track swapped, the level set */
function musicApply(){var want=musicPick();if(G.musicDemo&&want==="off")want=D.guide.musicTrack;if((!G.on&&!G.musicDemo)||want==="off"){musicOn(false);return}
  if(G.music&&G.music.id!==want){var d=G.music.ducked;musicOn(false);musicOn(true,want);if(G.music){G.music.ducked=d;musicSet(true)}}else if(!G.music)musicOn(true,want);else musicSet(false)}
/* a music row's demo: the music plays a few seconds at that setting, ducking under a line of Azu's (the tour's), then stops */
function musicDemo(){clearTimeout(G.musicDemoT);G.musicDemo=true;musicApply();G.musicDemoT=setTimeout(function(){G.musicDemo=false;if(!(G.on&&musicPick()!=="off"))musicOn(false)},7000)}
/* Playing now: the Editor says what plays, and why when it stands in */
function musicNowText(){var n=G.musicNow;if(!n)return"Nothing at the moment.";return n.name+(n.t?" · "+n.t.licence+", "+n.t.author:"")+(n.why?" (the Soft drone plays: "+n.why+")":"")}
function musicNowShow(){var e=ed.querySelector(".musicnow");if(e)e.textContent=musicNowText()}
/* Add your own…: a file from this computer, for this session */
function musicPickFile(){var i=document.createElement("input");i.type="file";i.accept="audio/*";i.onchange=function(){var f=i.files&&i.files[0];if(!f)return;if(G.musicOwn)URL.revokeObjectURL(G.musicOwn.url);G.musicOwn={name:f.name,url:URL.createObjectURL(f)};D.guide.musicTrack="own";
    if(G.music&&G.music.id==="own")musicOn(false);musicApply();renderEditor()};i.click()}
ed.addEventListener("change",function(e){var t=e.target;if(t.dataset&&t.dataset.sel==="@D.guide.musicTrack"&&t.value==="own"&&!noDraw&&!LAB._stKey)setTimeout(musicPickFile,0)},false);

/* ----- the tour ----- */
/* startTour(from): from the start, or from a step kept by a stop (from = {id: the step}; the features before it know which) */
/* the tour's next step, ms after now: one timer, owned by the tour run that set it (G.run), cancelled by a stop; so a stopped tour's
   step never advances a tour started right after it */
/* the one move-on timer: owned by the tour run and the step that set it (a jump, Previous, a seek or ⤢ runs another step first: the
   timer of the step before must not move the tour on from it; at the last step it would stop the tour) */
function tourNextLater(ms){clearTimeout(G.nextT);var run=G.run,i=G.i;G.nextT=setTimeout(function(){G.nextT=null;if(G.on&&!G.paused&&G.run===run&&G.i===i)next()},ms)}
/* the tour plays on the wall (round P9.0, call 106 a: world/world-tour.js answers tour.onWall): no card sheet, no travel to the block's
   view, no scroll; the block's stage and the balloon carry the step */
function tourOnWall(){return firstAnswer("tour.onWall")===true}
function startTour(from){emitLatestFirst("startTour.before",from);clearTimeout(G.nextT);G.run=(G.run||0)+1;G.on=true;G.i=0;G.paused=false;if(!tourOnWall())sheetTo("full");if(from){var j=D.tour.guideSteps.findIndex(function(s){return s.id===from.id});G.i=Math.max(0,j)}if(musicPick()!=="off")musicOn(true);feedback("open");runStep();emit("startTour.after",from)}
function stopTour(){emitLatestFirst("stopTour.before");clearTimeout(G.nextT);G.nextT=null;G.on=false;G.waiting=false;stopSpeech();musicOn(false);clearGuideMarks();renderGuide();emit("stopTour.after")}
/* round 22 (22.3): a step in another view is first reached as a visitor would (runStep.travel: guide/demo-hand.js taps the story's
   preview or the page's back, the app's own opening plays, then it runs this step again); the scroll is the tour's natural scroll
   (guide/tour-scroll.js's tourScroll) */
function runStep(){var wall=G.on&&tourOnWall();if(G.on&&!wall&&firstAnswer("runStep.travel",D.tour.guideSteps[G.i])===true)return;clearTimeout(G.nextT);G.nextT=null;emitLatestFirst("runStep.before");var st=G.on&&D.tour.guideSteps[G.i];if(G.on&&!st)stopTour();else if(st){G.waiting=false;
  /* round V7f1: the card minimised or on the wall stays the Mini through the tour: a step never opens another screen under it */
  if(!wall&&ui.view!==st.view&&!(typeof miniOn==="function"&&miniOn())){goScreen(st.view);renderPhone(false)}
  clearGuideMarks();var el=wall?null:st.ref==="hero"?scr.querySelector(".hero"):scr.querySelector('[data-ref="'+st.ref+'"]');
  if(el){el.classList.add("gfocus");var y=el.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-80;tourScroll(Math.max(0,st.ref==="hero"?0:y))}
  if(st.act==="teaser")teaser(true);
  var text=stepText(st),target=st.act==="read"&&D.guide.highlight&&el?el.querySelector(".el-par,.el-lede"):null;if(target)wrapWords(target);
  /* call 27: a new step does not move the mascot now (it would glide over the words scrolling to the block): guide/dock.js's azuPlace places
     it when the scroll lands; only a first tile is placed at once */
  renderGuide(text);if(G.azNew)moveMascot(el);
  /* a line of a kind with its own voice recipe (stepLine.recipe: the Secret line, mascot/expression.js) */
  say(text,function(k){markWord(k,target)},function(){if(!G.on||G.paused||D.tour.guideSteps[G.i]!==st)return;emit("tourStep.ended",st);
    /* a module may hold the step for the visitor (tourStep.hold: a Request, mascot/attention.js; a Quiz, guide/person.js) */
    if(firstAnswer("tourStep.hold",st)===true)return;
    /* round P10.7g: tour.ending first (the tour heard to its end: the visit's memory, the in-tour asks); the end (round 17c): a feature may answer for it (tourEnd.answer: guide/tour-end.js, where the tour leaves the visitor and What next?), else Ask opens */
    if(st.act==="end"){emit("tour.ending",st);if(firstAnswer("tourEnd.answer",st)===undefined){G.askOpen=D.guide.ask!=="off";renderGuide(text)}return}
    tourNextLater(700)},{recipe:firstAnswer("stepLine.recipe",st)||""})}emit("runStep.after")}
/* next: a feature may answer for it (next.answer) and go on later with nextStep; how: "skip" when the visitor pressed Next (Skip ahead,
   round 17: Tell me more counts it), else the step ended on its own */
function next(how){if(firstAnswer("next.answer",how)===undefined)nextStep()}
function nextStep(){teaser(false);if(G.i<D.tour.guideSteps.length-1){G.i++;runStep()}else stopTour()}
function prev(){teaser(false);if(G.i>0){G.i--;runStep()}}
function wrapWords(el){if(el.dataset.wrapped)return;var t=el.textContent,re=/\S+/g,m,h="",last=0;while((m=re.exec(t))){h+=esc(t.slice(last,m.index))+'<span class="gw">'+esc(m[0])+'</span>';last=m.index+m[0].length}el.innerHTML=h+esc(t.slice(last));el.dataset.wrapped="1"}
function clearGuideMarks(){scr.querySelectorAll(".gfocus").forEach(function(x){x.classList.remove("gfocus")});var c=ph.querySelector(".gcoach");if(c)c.remove();emit("clearGuideMarks.after")}
/* the teaser at the hero: its picture drifts, and the point's own pictures follow one another (heroPics, card/hero.js: the palace's four;
   a point drawn as a crop of the wall keeps its crop, round 16b); after it, the point's own picture again (heroPaint) */
function teaser(on){var h=scr.querySelector(".hero");if(!h)return;h.classList.toggle("teasing",on&&motionOf("ambient loop")==="play");clearInterval(G.tz);
  var imgs=heroPics();if(on&&motionOf("ambient loop")==="play"&&imgs.length>1){var i=0;G.tz=setInterval(function(){if(!G.on||G.paused)return;i=(i+1)%imgs.length;if(i)h.style.backgroundImage="url("+imgs[i]+")";else heroPaint(h)},2600)}else if(!on)heroPaint(h)}
function renderGuide(text){var typing=document.activeElement&&document.activeElement.id==="gq"?{v:document.activeElement.value,at:document.activeElement.selectionStart}:null,oldM=ph.querySelector(".mascot"),oldTop=oldM&&oldM.style.top;["gbar","gcap","mascot","gask","gresume"].forEach(function(c){var o=ph.querySelector("."+c);if(o)o.remove()});var pt=document.getElementById("ptool");if(pt)pt.style.display=G.on?"none":"";
  if(!G.on){var nb0=document.getElementById("navbar");if(nb0&&ui.view==="main")nb0.style.display=D.card.ctl.bar.on&&ui.stop!=="peek"&&ui.stop!=="closed"?"":"none"}else{
  var nb=document.getElementById("navbar");if(nb)nb.style.display="none";var lp=ph.querySelector(".ts-locate");if(lp)lp.remove();
  var st=D.tour.guideSteps[G.i],t=text!=null?text:stepText(st);
  if(guideSetting("captions")){var cap=document.createElement("div");cap.className="gcap";cap.innerHTML=t.split(/(\s+)/).map(function(w){return/^\s+$/.test(w)?w:'<span class="gw">'+esc(w)+'</span>'}).join("")+(G.waiting?'<em>'+(TXH("guide_your_turn"))+'</em>':"");ph.appendChild(cap)}
  var bar=document.createElement("div");bar.className="gbar";
  bar.innerHTML='<div class="gseg">'+D.tour.guideSteps.map(function(s,j){return'<i class="'+(j<G.i?"done":j===G.i?"now":"")+'"></i>'}).join("")+'</div><div class="gbtns">'+
   '<button type="button" data-g="prev" aria-label="'+TXH("guide_ctrl_prev")+'">&#9198;</button><button type="button" data-g="'+(G.paused?"play":"pause")+'" aria-label="'+(G.paused?TXH("guide_ctrl_play"):TXH("guide_ctrl_pause"))+'">'+(G.paused?"&#9654;":"&#10074;&#10074;")+'</button><button type="button" data-g="next" aria-label="'+TXH("guide_ctrl_next")+'">&#9197;</button>'+
   '<button type="button" data-g="mute" aria-pressed="'+!!P.guide.mute+'" aria-label="'+TXH("guide_ctrl_mute")+'">'+(P.guide.mute?"&#128263;":"&#128266;")+'</button><button type="button" data-g="cc" aria-pressed="'+guideSetting("captions")+'">'+TXH("guide_ctrl_captions")+'</button>'+
   (D.guide.ask!=="off"?'<button type="button" data-g="ask" class="askb">'+(TXH("guide_ask_button"))+'</button>':"")+'<button type="button" data-g="stop" aria-label="'+TXH("guide_ctrl_stop")+'">&#10005;</button></div>';ph.appendChild(bar);
  if(guideSetting("mascot")){var m=document.createElement("div");m.className="mascot"+(motionOf("mascot")!=="play"?" still":"")+(G.utter||G.timer?" talk":"");m.innerHTML=mascotStill();m.style.top=oldTop||"120px";ph.appendChild(m);var el=st.ref==="hero"?scr.querySelector(".hero"):scr.querySelector('[data-ref="'+st.ref+'"]');
    /* call 27: the new tile takes the old one's place and waits there (guide/dock.js's azuPlace moves it once the scroll lands or the told
       line changes at rest); only a first tile is placed at once */
    G.azNew=!oldTop;if(!oldTop)moveMascot(el)}
  /* paused: a Resume pill (with the dock, its own Play at Mini and the guide button's at Compact offer it) */
  if(G.paused&&!G.askOpen&&!dockOn()){var rs=document.createElement("button");rs.type="button";rs.className="gresume";rs.dataset.g="play";rs.textContent=TXT("guide_resume");ph.appendChild(rs)}
  if(G.askOpen){var a=document.createElement("div");a.className="gask";var ai=D.guide.ask==="ai";
    a.innerHTML='<div class="gaskh"><b>'+(TXH("guide_ask_title"))+'</b><span>'+(ai?TXH("guide_ask_mode_ai"):TXH("guide_ask_mode_search"))+'</span><button type="button" data-g="askclose" aria-label="'+TXH("guide_ask_close")+'">&#10005;</button></div>'+
     '<div class="gans" aria-live="polite">'+(G.answer?esc(G.answer):'<span class="hintq">'+(TXH("guide_ask_example"))+'</span>')+'</div>'+
     '<form class="gform">'+compHtml("field",{part:"input",text:"caption",inputHook:"gin",placeholder:TXT("guide_ask_placeholder"),attrs:' id="gq" autocomplete="off"'})+'<button type="button" data-g="mic" aria-label="'+TXH("guide_ask_mic")+'">&#127908;</button><button type="submit" '+(G.busy?"disabled":"")+'>'+(G.busy?"…":(TXH("guide_ask_send")))+'</button>'+(G.busy?'<button type="button" data-g="stopask">'+TXH("guide_ask_stop")+'</button>':"")+'</form>';ph.appendChild(a)}}emit("renderGuide.after",text);
  /* a redraw while the visitor types in Ask keeps the field, its words and the caret (the panel is rebuilt, the typing is not lost) */
  var q=typing&&document.getElementById("gq");if(q&&document.activeElement!==q){if(!q.value)q.value=typing.v;q.focus({preventScroll:true});try{q.setSelectionRange(typing.at,typing.at)}catch(x){}}}
/* ----- hooks into the card: hero button, Guide block, take-over ----- */
on("cardScreen.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  if(D.guide.heroButton){var w=d.querySelector(".hero .w");if(w)w.insertAdjacentHTML("beforeend",'<button type="button" class="gstart" data-g="start">&#9654; '+TXH("guide_start")+' <span class="gstart__len">· '+esc(tourLength(tourMinutes()))+'</span></button>')}
  if(D.guide.block){var ab=d.querySelector('[data-ref="sec:about"] .ts-opener');if(ab)ab.insertAdjacentHTML("afterend",'<div class="item" data-ref="b:b_guide"><button type="button" class="gblock" data-g="start"><span class="gm">'+(guideSetting("mascot")?mascotStill():sicon("playRound",48))+'</span><span><b>'+esc(nameIn(TXT("guide_block_title"),"{0}",L(D.poi.hero.title)))+'</b><small>'+esc(fmt(TXT("guide_block_line"),tourLength(tourMinutes())))+'</small></span></button></div>')}
  return d.innerHTML});
ph.addEventListener("click",function(e){var t=e.target,g=t.closest("[data-g]");
  if(!g)return;e.stopPropagation();var k=g.dataset.g;
  if(k==="start"){if(ui.view!=="main"){goScreen("main")}startTour()}else if(k==="pause")pauseTour();else if(k==="play"){G.askOpen=false;resumeTour()}else if(k==="next"){stopSpeech();G.paused=false;next("skip")}else if(k==="prev"){if(firstAnswer("prevTap.answer")===undefined){stopSpeech();G.paused=false;prev()}}
  else if(k==="stop"){if(firstAnswer("stopTap.answer")===undefined)stopTour()}else if(k==="mute"){P.guide.mute=!P.guide.mute;emit("profileChanged","guide.mute");voiceMute(P.guide.mute);renderGuide()}else if(k==="cc"){P.guide.captions=!guideSetting("captions");emit("profileChanged","guide.captions");renderGuide()}
  else if(k==="ask"){pauseTour();G.askOpen=true;renderGuide();var i=ph.querySelector("#gq");if(i)i.focus()}else if(k==="askclose"){G.askOpen=false;renderGuide()}
  else if(k==="stopask"&&G.ctl)G.ctl.abort();
  else if(k==="mic"){var R=window.SpeechRecognition||window.webkitSpeechRecognition;if(!R){G.answer=TXT("guide_no_mic");renderGuide();return}
    var rec=new R();rec.lang=langLocale();rec.onresult=function(ev){var q=ev.results[0][0].transcript;var i2=ph.querySelector("#gq");if(i2)i2.value=q;ask(q)};try{rec.start();G.answer=TXT("guide_listening");var a=ph.querySelector(".gans");if(a)a.textContent=G.answer}catch(err){}}},true);
["wheel","touchmove"].forEach(function(ev){scr.addEventListener(ev,function(){if(G.on&&!G.paused&&!G.waiting)pauseTour()},{passive:true})});
on("renderPhone.after",function(keep){if(G.on)renderGuide()});

/* ----- the Editor: Detail Card > 7 · Guide, Places › 3 · Guide script ----- */
on("edCard.html",function(h){var c=D.guide;
  var gb=row("Start from the hero",pseg("D.guide.heroButton",["true","false"],["Shown","Hidden"]),"A Start the guide button on the hero (replaces the Listen pill).")+
   row("Guide block",pseg("D.guide.block",["true","false"],["Shown","Hidden"]),"A Guide block first in the first section.")+
   row("Music bed",pseg("D.guide.music",["true","false"],["On","Off"]),"Soft music that loops under the voice and ducks while the mascot speaks. Off: none, unless the visitor picks one in Settings › The guide › Music.")+
   row("Music volume",pslider("D.guide.musicVol",0,100,5),"0-100 % (75): the music's level against the voice (the visitor's own in Settings when they set it).",true)+
   row("Under the voice",pslider("D.guide.musicDuck",0,100,5),"How low the music goes while the mascot speaks, as a share of its volume (30 %); it comes back up between the lines. Unity: an AudioMixer snapshot.",true)+
   row("Track",psel("D.guide.musicTrack",musicTracks().map(function(t){return[t.id,L(t.name)+" · "+t.licence+", "+t.author]}).concat([["drone","Soft drone (built in)"],["own",G.musicOwn?"Your file · "+G.musicOwn.name:"Add your own…"]])),
     (musicTracks().length?musicTracks().length+" approved tracks from music/tracks.js (each with its licence and source; the Architect adds them), then the Soft drone, then Add your own… (a file from this computer, for this session; Unity: an AudioClip in the POI Editor). The first track is the default.":"music/tracks.js is not on this page: only the Soft drone and Add your own… (the Exploration default plays the Soft drone, and Playing now says so)."),true)+
   (musicCredit(D.guide.musicTrack)?row("Credit",'<span class="uses mcredit">'+esc(musicCredit(D.guide.musicTrack))+'</span>',"This track's licence asks for this credit: the visitor sees it under the choice and in Settings › The guide › Music credits.",true):"")+
   row("Playing now",'<span class="uses musicnow">'+esc(musicNowText())+'</span>'+mpPlay("musicnow"),"The music playing now and its licence, and why when the Soft drone stands in for a track this page does not have (no silent fallback).",true)+
   row("Captions",pseg("D.guide.captions",["true","false"],["On","Off"]),"On by default (accessibility, noisy places).")+pipe("captions.rows","")+row("Highlight what is read",pseg("D.guide.highlight",["true","false"],["On","Off"]),"The words light up in the text as they are spoken.")+
   row("Mascot",pseg("D.guide.mascot",["true","false"],["On","Off"]),"A small tile character that follows the block being told. Still under Reduce Motion. Off: no mascot anywhere: the ✦ alone on the card and on the wall, and the guide's bubbles signed with a small ✦ in their corner.")+
   row("Ask the guide",pseg("D.guide.ask",["off","search","ai"],["Off","Search (offline)","AI (cloud)"]),"Search: offline keyword search that jumps to a block. AI: answers only from this card's content and scrolls to the block that helps.")+
   '<div class="note fixed">Fixed rules: one visible pause that stops voice, scroll and mascot (WCAG 2.2.2); any drag by the visitor pauses the tour and offers Resume; captions available; Reduce Motion = no auto-scroll animation, a still mascot.</div>';
  var sec=fo("s7",'Guide <span class="sub">· the narrated tour and Ask the guide</span>',["new","NEW"],gb,1);
  var i=h.lastIndexOf('<div class="json">');return h.slice(0,i)+sec+h.slice(i)});
/* the Guide script (3.3.8, call 75 d: edit in place): one foldout per step, in order. Its line is the table's (its number, what it shows,
   what it does, the start of what it says, its Shown chip; dimmed with the reason when the scope bar leaves it out); opened, the step's
   own rows right there. The modules that add the script's rows ("gscript.note", "gscript.top" above the steps, "gscript.list" the steps
   themselves, "gscript.end" under them) and a step's rows join by name, never by finding a table in the drawn HTML:
   "gstep.line" (marks on its line), "gstep.first" (rows above Does), "gstep.words" (rows after Says), "gstep.last" (rows at its end),
   each called with the step. The selected step (ui.sel.gstep: a link, Find, a test) opens by itself. Unity: the GuideScript asset's
   steps as a ReorderableList of foldouts */
function gstepShows(st,via){var c=corpus().filter(function(x){return x.ref===st.ref})[0];
  return st.ref==="hero"?"The hero (teaser)":c?c.title:via&&via.kind?"The "+via.kind:st.at&&st.at.kind?"The "+st.at.kind+" (no longer on the card)":"A block no longer on the card"}
function gstepFo(st,j,all){var via=tagItem(st.ref),says=String(stepText(st)||"");
  var title=(j+1)+'. <b>'+esc(gstepShows(st,via))+'</b> <span class="uses">· '+esc(st.act)+'</span>'+(says?' <span class="sub">· '+esc(says.slice(0,56))+(says.length>56?"…":"")+'</span>':"")+gstepImp(st,via)+kTagMarks(st,via)+pipe("gstep.line","",st);
  var h=fo("gs:"+st.id,title,null,function(){return pipe("gstep.first","",st,j)+gstepCtl(st,j,all)+
    (st.text?row("Says",kWords(st.text,function(lg){return'data-gtext="'+st.id+'|'+lg+'"'},{rows:2}),"What the guide says at this step, in the scope bar's language."):'<div class="note">Reads the block\'s own text.</div>')+
    pipe("gstep.words","",st,j)+pipe("gstep.last","",st,j)},ui.sel.gstep===st.id?0:2,ui.sel.gstep===st.id);
  return kTagWhy(st,via)?kTagDimFo(h):h}
on("edMarker.html",function(h){var all=ui.fullSteps||D.tour.guideSteps;
  /* the steps at rest (ui.fullSteps while a tour plays its filtered copy) */
  var t=pipe("gscript.note",'<div class="note">The tour of this point: one foldout per step, in order. Each step shows a block, says its words, and may ask the visitor (its Kind: a Request, or a quiz to answer).</div>')+vtPlaceHead()+
    pipe("gscript.top","")+pipe("gscript.list",all.map(function(st,j){return gstepFo(st,j,all)}).join(""))+pipe("gscript.end","");
  var sec=fo("m3","Guide script",["new","NEW"],t,1);var i=h.lastIndexOf('<div class="json">');return h.slice(0,i)+sec+h.slice(i)});
/* a step's importance on its collapsed row (round P10.7t, study V9): the frame (the teaser, the end) has none (the route always says it);
   a written step with its own words its dropdown; a step that reads its block or row, or one made from the card, its item's number */
function gstepImp(st,via){if(/^(teaser|end|intro|recap)$/.test(st.act))return"";var secs=vtStepSecsLabel(st.id),gen=atIsGen(ui.fullSteps||D.tour.guideSteps);
  if((gen||!st.text)&&via)return kImp(st,"g:"+st.id,{from:via,fromWord:via&&via.kind&&byId(D.poi.card,via.id)===via?"block":"row",secs:secs});
  return kImp(st,"g:"+st.id,{secs:secs})}
/* a written step's own controls (guidance round 16, the written tour edited step by step): what it does, where it is shown (its tags,
   one widget for every kind: editor/kit.js kTags; Never is the one way to leave a step out, call 21), its place in the tour */
var GSTEP_ACTS=[["teaser","The teaser (on the hero)"],["show","Show the block and say its line"],["read","Read the block's own words"],["open","Open the block's page"],["end","The end (Ask me anything)"]];
function gstepCtl(st,j,all){return row("Does",kSelectTag('data-gact="'+st.id+'"')+GSTEP_ACTS.map(function(a){return'<option value="'+a[0]+'"'+(st.act===a[0]?" selected":"")+'>'+esc(a[1])+'</option>'}).join("")+'</select>',"What the guide does at this step. Read lights the block's own words as they are said, so its line must be the block's words.")+
  kTagsRow(st,"g:"+st.id)+kTopicsRow("g:"+st.id)+
  row("Order",'<div class="btnrow"><button class="del" type="button" data-gmv="'+st.id+'|-1"'+(j===0?" disabled":"")+'>Move earlier</button><button class="del" type="button" data-gmv="'+st.id+'|1"'+(j===all.length-1?" disabled":"")+'>Move later</button></div>',"Moves the step one place in the tour.")}
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.gact)return;e.stopImmediatePropagation();var st=byId(D.tour.guideSteps,t.dataset.gact);if(!st)return;st.act=t.value;renderEditor()},true);
ed.addEventListener("click",function(e){var k=e.target.closest("[data-gmv]");if(!k)return;e.stopPropagation();
  var m=k.dataset.gmv.split("|"),i=D.tour.guideSteps.findIndex(function(s){return s.id===m[0]}),j=i+(+m[1]);if(i<0||j<0||j>=D.tour.guideSteps.length)return;swap(D.tour.guideSteps,i,j);renderEditor()},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset.gtext)return;e.stopImmediatePropagation();var q=t.dataset.gtext.split("|"),st=byId(D.tour.guideSteps,q[0]);kWordSet(st.text,q[1],t.value)},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.(voice|speed|music|captions|highlight|coach|ask)|"));
/* each row's demo (editor/demo.js): the tour at a step, the part the row changes ringed */
rowDemos({"mp:musicnow":{tour:"g1",act:function(){musicDemo()},ring:".gdock|.gbar"},"D.guide.music":{tour:"g1",act:function(){musicDemo()},ring:".gdock|.gbar"},"D.guide.musicVol":{tour:"g1",act:function(){musicDemo()},ring:".gdock|.gbar"},"D.guide.musicDuck":{tour:"g1",act:function(){musicDemo()},ring:".gdock|.gbar"},
  "D.guide.musicTrack":{tour:"g1",act:function(){musicDemo()},ring:".gdock|.gbar"},
  "D.guide.heroButton":{stop:"full",ring:".hero .gstart|.hero"},"D.guide.block":{stop:"full",scroll:'[data-ref="b:b_guide"]',ring:".gblock|[data-ref=\"sec:about\"]"},
  "D.guide.captions":{tour:"g1",ring:".gbubble|.gdock|.gbar"},"D.guide.highlight":{tour:"g4",ring:".gfocus"},"D.guide.coach":{tour:"g9",ring:".gcoach|.gfocus"},
  "D.guide.mascot":{tour:"g1",ring:".mascot|.gfocus"},"D.guide.ask":{tour:true,dock:"full",act:function(){ask(L(D.tour.guideAsks[0]))},ringAfter:1400,ring:".gd-thread|.gask"}});
/* the voice registry (services/voice-coverage.js): each tour's steps (written ones as each audience hears them) and their after-words; a
   flip step with no after-words reads the card's back: the card's own words, listed too */
on("voice.lines",function(R){var l=R.lang;R.tours(function(T){T.steps.forEach(function(st,j){var wh=T.label+" · step "+(j+1)+T.an,
    txt=st.text?wordIn(st.text,l):(function(){var r=st.ref&&st.ref.indexOf("r:")===0?byId(D.poi.story,st.ref.slice(2)):null;return r&&r.c&&T.point.id===(ui.m&&ui.m.poi||"painting")?wordIn(r.c.text,l):""})();
  if(st.text&&T.aud)txt=L(st.text);R.add("guide/tour",wh,txt,undefined,firstAnswer("stepLine.recipe",st));if(st.after&&wordIn(st.after,l))R.add("guide/tour",wh+" · after the gesture",T.aud?L(st.after):wordIn(st.after,l));
  else if((st.request||{}).on==="flip"){var b=st.ref&&st.ref.indexOf("b:")===0?(pointOf(T.point.id).card||[]).filter(function(x){return x.id===st.ref.slice(2)})[0]:null,bk=b&&kindWords(b).back;
    if(bk)R.add("card/blocks",wh+" · the flipped card's back (the card's words)",wordIn(bk,l))}})})});
/* without a network (services/offline.js, round L2c): the tours and their recorded voices are on the phone */
offlineFormDef("tour",{name:"The tours and their recorded voices, the games",owner:"guide/tour.js",screens:["main","card"],forms:{}});
