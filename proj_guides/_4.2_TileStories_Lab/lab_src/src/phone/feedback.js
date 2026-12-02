/* Feedback: haptics and sounds (App › 1.4 Sound and haptics; M2, 2026-12-01: designed to 80 %). Each channel plays only while the
   author's is on (Haptics, Sounds) and the visitor's switch allows it (Settings › Sound and motion › Vibration, Sounds: P.vis).
   - UI sounds (D.app.sound.sounds): the named sounds, each a look asset (Lab: drawn by Web Audio; Unity: an AudioClip, ui_<id>.ogg) with
     its own volume under the app's.
   - The app's cue settings (round L2c: out of the card's record, D.app.cues, into the app's, D.app.cues: Unity's app/design.json cues,
     UiCueSettings {haptics, haptics_strength, sound, volume, cues}; the Lab's camelCase hapticsStrength; each cue's ev is the Editor's
     name for it): the channels (Haptics and its strength, Sounds and its volume: App › 1.2.5 › Cues) and the named cues;
   - Cues (D.app.cues.cues): a named haptic plus a sound that a card, a game, a screen or the mascot
     plays; feedback(id) plays one. The card's events pick theirs in Detail Card › 4.1 › Sound (D.card.sound: open, tap, jump, slide,
     locate), so feedback("open") plays the cue the card picked.
   - The audio mix (round L2e): one table, MIX_LAYERS (the voice first, then a scene's sounds, the music bed, the sound of the place, UI
     sounds), and one ducking rule, mixGain: while the guide speaks every layer under it plays at Under the voice (Guide › 7.1,
     D.guide.musicDuck); another sound starting is 1.5's s1c. Every code-made sound is a cue: the talk button's earcons (listen,
     listen_end) and the city's rise tick (rise) included.
   - The UI cues (round L1c, App › 1.4 Cues; R2 §3): the design system's six, each On, its volume and its haptic pattern (UI_CUES):
     Tap (a button), Open (On tap, a sheet), Found (a pin or a find), Reward (a stamp or sticker earned), Soft oops (a wrong answer: a
     "hmm", never a buzzer, no haptic), Page turn (an entry page, a card page). Their sounds are draft files (sfx/ui/<id>.wav, made by
     tools/cue_wavs.py); a sound whose file has not loaded plays its Web Audio stand-in, and the Editor says so. Reduce Motion keeps them.
     The Lab's haptic: navigator.vibrate (Android Chrome) and the ring on the phone where it would buzz (ui.fbLog, the console's ds_cues).
   ui.fbLast is what the last feedback(id) played: {id, cue, hap, snd} (null where that channel stayed quiet). Unity PROPOSED: SoundSettings
   (sounds, cues, mix), CueRule (plain C#: an event -> its cue -> its haptic and clip), an AudioMixer group "UI" ducked by the guide's snapshot. */
D.app.cues={haptics:true,hapticsStrength:"medium",sound:false,volume:0.5,cues:[
 {id:"open",ev:"Open: On tap, a sheet, the card",hap:"light",snd:"open",on:true,vol:1},{id:"tap",ev:"Tap: a button, a block",hap:"selection",snd:"tick",on:true,vol:0.6},
 {id:"found",ev:"Found: a pin or a find on the wall",hap:"success",snd:"found",on:true,vol:1},{id:"page",ev:"Page turn: an entry page, a card page",hap:"selection",snd:"page",on:true,vol:0.7},{id:"jump",ev:"A jump to a section",hap:"selection",snd:"tick"},
 {id:"slide",ev:"A slider or scrub moves",hap:"selection",snd:"none"},{id:"right",ev:"A right answer",hap:"success",snd:"chime"},{id:"wrong",ev:"Soft oops: a wrong answer",hap:"none",snd:"hmm",on:true,vol:0.8},
 {id:"collect",ev:"Reward: a stamp or sticker earned",hap:"reward",snd:"reward",on:true,vol:1},{id:"locate",ev:"Show me where it is",hap:"medium",snd:"ping"},
 {id:"knock",ev:"The mascot knocks on the glass (a Request's knock, Fun)",hap:"double",snd:"knock"},
 {id:"rumble",ev:"A scene's rumble on the wall (a pulse a beat of the shake)",hap:"rumble",snd:"rumble"},{id:"done",ev:"Done: something saved or sent",hap:"success",snd:"chime"},
 {id:"listen",ev:"The mic opens (the talk button's earcon)",hap:"selection",snd:"listen_up",on:true,vol:0.8},{id:"listen_end",ev:"The mic closes (the talk button's earcon)",hap:"none",snd:"listen_down",on:true,vol:0.8},
 {id:"rise",ev:"The city rises (Fun's soft tick, every few columns)",hap:"none",snd:"rise_tick",on:true,vol:0.5}]};
var HAPS=[["none","None"],["selection","Selection tick"],["light","Light"],["medium","Medium"],["heavy","Heavy"],["success","Success"],["reward","Reward (success twice)"],["warning","Warning"],["double","Double knock"],["rumble","Rumble"]];
/* the design system's UI cues (1.2.5), in the order the Editor lists them; the other cues stay 1.4's */
var UI_CUES=["tap","open","found","collect","wrong","page"];
D.app.sound={sounds:[{id:"tick",name:"Tick",vol:1,file:"ui/tick.wav"},{id:"open",name:"Open",vol:1,file:"ui/open.wav"},{id:"found",name:"Found",vol:1,file:"ui/found.wav"},
  {id:"reward",name:"Reward chime",vol:1,file:"ui/reward.wav"},{id:"hmm",name:"Hmm (soft oops)",vol:1,file:"ui/hmm.wav"},{id:"page",name:"Page turn",vol:1,file:"ui/page.wav"},{id:"whoosh",name:"Whoosh",vol:1},{id:"chime",name:"Chime",vol:1},{id:"buzz",name:"Soft buzz",vol:1},
  {id:"stamp",name:"Stamp",vol:1},{id:"ping",name:"Ping",vol:1},{id:"knock",name:"Knock on the glass",vol:1},{id:"rumble",name:"Low rumble",vol:1},
  {id:"listen_up",name:"Mic opens (a rising note)",vol:1},{id:"listen_down",name:"Mic closes (a falling note)",vol:1},{id:"rise_tick",name:"Rise tick",vol:1}]};
/* the mix: its layers in order (the voice first; every other layer ducks under it) */
var MIX_LAYERS=[["voice","The guide's voice: never ducked"],["scene","A scene's sounds"],["music","The music bed"],["place","The sound of the place"],["ui","UI sounds (the cues)"]];
// A layer's gain now: 1, or Under the voice (7.1) while the guide speaks (the one ducking rule; Unity: the AudioMixer's voice snapshot)
function mixGain(layer){return layer==="voice"||!(G.utter||G.scene&&G.scene.saying)?1:Math.max(0,Math.min(100,+D.guide.musicDuck))/100}
D.card.sound={open:"open",tap:"tap",jump:"jump",slide:"slide",locate:"locate"};
// The named sounds as the pickers offer them
function sndOpts(){return[["none","None"]].concat(D.app.sound.sounds.map(function(s){return[s.id,s.name]}))}
// One cue by id (a card event's pick, or the cue itself)
function cueOf(id){return byId(D.app.cues.cues,id)}
/* the card's events and the cue each plays (Detail Card › 4.1 › Sound) */
var CARD_SOUND_EVENTS=[["open","The card opens"],["tap","A tap on a block"],["jump","A jump to a section"],["slide","A slider or a swipe"],["locate","Show me where it is"]];
/* who plays each cue (the Cues' Played by line); a card event's from D.card.sound */
var CUE_PLAYED={right:"A right answer: the card's quiz, the games",wrong:"A wrong answer: the card's quiz, the games",collect:"A sticker or stamp earned: the album",
  tap:"Every button and icon button of the phone (the kit's press)",open:"On tap opening on a place",found:"A find on the wall: the hunt, a story's find, Find it on the wall",page:"An entry page (Hello, the first pages), a block's page",knock:"The mascot's Request (Fun): Guide › 7.1",rumble:"A scene's rumble on the wall",done:"Something saved or sent: a correction, a keepsake, a sticker"};
function cuePlayedBy(id){var by=CARD_SOUND_EVENTS.filter(function(e){return D.card.sound[e[0]]===id}).map(function(e){return e[1]+" (4.1)"});if(CUE_PLAYED[id])by.push(CUE_PLAYED[id]);return by.join(" · ")||"Nothing picks it now"}
var actx=null;
var SND_GAIN=1;
function tone(f,t0,d,type,g){var o=actx.createOscillator(),v=actx.createGain();o.type=type||"sine";o.frequency.setValueAtTime(f,actx.currentTime+t0);v.gain.setValueAtTime(0,actx.currentTime+t0);v.gain.linearRampToValueAtTime(g*D.app.cues.volume*SND_GAIN,actx.currentTime+t0+0.01);v.gain.exponentialRampToValueAtTime(0.0001,actx.currentTime+t0+d);o.connect(v);v.connect(actx.destination);o.start(actx.currentTime+t0);o.stop(actx.currentTime+t0+d+0.02)}
/* a sound's gain: its own volume, under the mix's one ducking rule */
function sndGain(k){var s=byId(D.app.sound.sounds,k);return(s?+s.vol:1)*mixGain("ui")}
/* a UI sound's draft file (sfx/ui/, beside the page: world/wall-scene.js's SFXBASE), decoded once; null until it is, false when it failed */
var SND_BUF={};
function sndBuf(k){var s=byId(D.app.sound.sounds,k);if(!s||!s.file)return false;if(SND_BUF[k]!==undefined)return SND_BUF[k];SND_BUF[k]=null;
  try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();fetch((window.SFXBASE||"../sfx/")+s.file).then(function(r){if(!r.ok)throw 0;return r.arrayBuffer()}).then(function(a){return actx.decodeAudioData(a)}).then(function(b){SND_BUF[k]=b}).catch(function(){SND_BUF[k]=false})}catch(e){SND_BUF[k]=false}return null}
// Where a sound comes from now: its file, or the Web Audio stand-in (the Editor's line)
function sndFrom(k){var s=byId(D.app.sound.sounds,k);if(!s||!s.file)return"Web Audio (drawn in code)";var b=sndBuf(k);return b?"its file sfx/"+s.file:b===null?"loading sfx/"+s.file+" (the stand-in plays meanwhile)":"the stand-in: sfx/"+s.file+" did not load (open over tools/serve.py)"}
function playSound(k,force,vol){if(!force&&(!D.app.cues.sound||P.vis.sounds===false)||k==="none")return false;SND_GAIN=sndGain(k)*(vol==null?1:+vol);try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();
  var fb=sndBuf(k);if(fb){var src=actx.createBufferSource(),gv=actx.createGain();src.buffer=fb;gv.gain.value=D.app.cues.volume*SND_GAIN*2;src.connect(gv);gv.connect(actx.destination);src.start();return true}
  if(k==="open"||k==="found"){tone(660,0,.12,"sine",.2);tone(k==="found"?1320:880,.08,.16,"sine",.2)}if(k==="reward"){tone(1047,0,.3,"sine",.2);tone(1319,.08,.35,"sine",.2);tone(1568,.16,.45,"sine",.22)}
  if(k==="hmm"){tone(330,0,.14,"sine",.2);tone(262,.1,.16,"sine",.18)}if(k==="page")tone(1800,0,.05,"triangle",.05);
  if(k==="knock"){tone(220,0,.06,"triangle",.4);tone(220,.16,.06,"triangle",.4)}if(k==="rumble"){tone(55,0,.6,"sawtooth",.18);tone(41,.05,.7,"sine",.3)}
  if(k==="listen_up"){tone(620,0,.07,"sine",.12);tone(880,.06,.1,"sine",.12)}if(k==="listen_down"){tone(880,0,.07,"sine",.12);tone(560,.06,.1,"sine",.12)}if(k==="rise_tick")tone(1320,0,.06,"sine",.06);
  if(k==="tick")tone(1800,0,.04,"square",.08);if(k==="chime"){tone(880,0,.5,"sine",.25);tone(1318,.09,.6,"sine",.2)}if(k==="ping")tone(1568,0,.7,"sine",.25);
  if(k==="buzz")tone(140,0,.18,"sawtooth",.12);if(k==="stamp"){tone(90,0,.18,"sine",.45);tone(180,0,.08,"square",.08)}
  if(k==="whoosh"){var n=actx.createBufferSource(),b=actx.createBuffer(1,actx.sampleRate*.35,actx.sampleRate),d=b.getChannelData(0);for(var i=0;i<d.length;i++)d[i]=(Math.random()*2-1)*Math.sin(Math.PI*i/d.length);n.buffer=b;var fl=actx.createBiquadFilter();fl.type="bandpass";fl.frequency.value=900;var g=actx.createGain();g.gain.value=.25*D.app.cues.volume;n.connect(fl);fl.connect(g);g.connect(actx.destination);n.start()}}catch(e){}return true}
var HAPMS={selection:[8],light:[12],medium:[22],heavy:[40],success:[14,60,22],reward:[14,60,22,90,14,60,22],warning:[30,50,30],double:[14,90,14],rumble:[36,40,24]};
// A haptic's pattern as the Editor shows it (ms on, off, on…)
function hapPattern(k){return k==="none"?"none":(HAPMS[k]||[10]).join(" · ")+" ms"}
function buzz(k){if(!D.app.cues.haptics||P.vis.vibration===false||k==="none")return false;var p=HAPMS[k]||[10];if(D.app.cues.hapticsStrength==="soft")p=p.map(function(x){return Math.round(x*.6)});if(D.app.cues.hapticsStrength==="strong")p=p.map(function(x){return Math.round(x*1.5)});
  try{if(navigator.vibrate)navigator.vibrate(p)}catch(e){}(ui.fbLog=ui.fbLog||[]).push({hap:k,ms:p.join(" "),t:Math.round(performance.now())});if(ui.fbLog.length>20)ui.fbLog.shift();var r=document.createElement("div");r.className="hapring hap-"+k;r.textContent=k==="selection"?"tick":k;ph.appendChild(r);setTimeout(function(){r.remove()},700);return true}
// Play a moment: a card event plays the cue the card picked (4.1 › Sound), anything else the cue of that name
function feedback(id){var c=D.card.sound.hasOwnProperty(id)?D.card.sound[id]:id;if(c==="none"){ui.fbLast={id:id,cue:"none",hap:null,snd:null};return}var e=cueOf(c);if(!e)return;
  /* one press plays one cue: the same cue again within a frame (a button's own call and the kit's press) is the same moment */
  var now=performance.now();if(ui.fbLast&&ui.fbLast.cue===e.id&&now-(ui.fbLastAt||0)<40)return;ui.fbLastAt=now;
  if(e.on===false){ui.fbLast={id:id,cue:e.id,hap:null,snd:null,off:true};return}
  var v=e.vol==null?1:+e.vol,snd=v>0&&playSound(e.snd,false,v);
  ui.fbLast={id:id,cue:e.id,hap:buzz(e.hap)?e.hap:null,snd:snd?e.snd:null}}
/* the kit's press (round L1c): every button and icon button of the phone answers with the Tap cue (seen, heard, felt: R2 §1.2) */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest(".ts-btn,.ts-ibtn");if(b&&!b.disabled)feedback("tap")});
ed.addEventListener("click",function(e){var tr=e.target.closest("[data-try]");if(tr){e.stopPropagation();feedback(tr.dataset.try);return}
  var ts=e.target.closest("[data-trysnd]");if(ts){e.stopPropagation();ui.fbLast={id:"sound",snd:playSound(ts.dataset.trysnd,true)?ts.dataset.trysnd:null}}},true);
/* each sound row's demo: it plays (the ring where the phone would buzz, the sound through Web Audio) */
rowDemos(function(key){var m=/^D\.app\.cues\.cues\.(\d+)\./.exec(key);if(m)return{wait:0,act:function(){var e=D.app.cues.cues[+m[1]];if(e)feedback(e.id)},ring:".hapring|#ph"};
  m=/^D\.app\.sound\.sounds\.(\d+)\./.exec(key);if(m)return{wait:0,act:function(){var s=D.app.sound.sounds[+m[1]];if(s)playSound(s.id,true)},ring:"#ph"};
  m=/^D\.card\.sound\.(\w+)$/.exec(key);if(m)return{wait:0,act:function(){feedback(m[1])},ring:".hapring|#ph"}});
