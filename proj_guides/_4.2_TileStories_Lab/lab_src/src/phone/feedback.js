/* Feedback: haptics and sounds (App › 1.4 Sound and haptics; M2, 2026-12-01: designed to 80 %). Each channel plays only while the
   author's is on (Haptics, Sounds) and the visitor's switch allows it (Settings › Sound and motion › Vibration, Sounds: P.vis).
   - UI sounds (D.app.sound.sounds): the named sounds, each a look asset (Lab: drawn by Web Audio; Unity: an AudioClip, ui_<id>.ogg) with
     its own volume under the app's.
   - Cues (D.card.fb.events, its Unity home SoundSettings.cues): a named haptic plus a sound that a card, a game, a screen or the mascot
     plays; feedback(id) plays one. The card's events pick theirs in Detail Card › 4.1 › Sound (D.card.sound: open, tap, jump, slide,
     locate), so feedback("open") plays the cue the card picked.
   - The audio mix: one ducking rule, the guide's Under the voice (Guide › 7.1, D.guide.musicDuck) for the music, a scene's sounds and the
     sound of the place; UI sounds under the voice (D.app.sound.underVoice: As usual or Quieter); another sound starting (1.5's s1c).
   ui.fbLast is what the last feedback(id) played: {id, cue, hap, snd} (null where that channel stayed quiet). Unity PROPOSED: SoundSettings
   (sounds, cues, mix), CueRule (plain C#: an event -> its cue -> its haptic and clip), an AudioMixer group "UI" ducked by the guide's snapshot. */
D.card.fb={haptics:true,hStrength:"medium",sound:false,volume:0.5,events:[
 {id:"open",ev:"The card opens",hap:"light",snd:"whoosh"},{id:"tap",ev:"A tap on a block",hap:"light",snd:"none"},{id:"jump",ev:"A jump to a section",hap:"selection",snd:"tick"},
 {id:"slide",ev:"A slider or scrub moves",hap:"selection",snd:"none"},{id:"right",ev:"A right answer",hap:"success",snd:"chime"},{id:"wrong",ev:"A wrong answer",hap:"warning",snd:"buzz"},
 {id:"collect",ev:"A stamp collected",hap:"heavy",snd:"stamp"},{id:"locate",ev:"Show me where it is",hap:"medium",snd:"ping"},
 {id:"knock",ev:"The mascot knocks on the glass (a Request's knock, Fun)",hap:"double",snd:"knock"},
 {id:"rumble",ev:"A scene's rumble on the wall (a pulse a beat of the shake)",hap:"rumble",snd:"rumble"},{id:"done",ev:"Done: something saved or sent",hap:"success",snd:"chime"}]};
var HAPS=[["none","None"],["selection","Selection tick"],["light","Light"],["medium","Medium"],["heavy","Heavy"],["success","Success"],["warning","Warning"],["double","Double knock"],["rumble","Rumble"]];
D.app.sound={underVoice:"quiet",sounds:[{id:"tick",name:"Tick",vol:1},{id:"whoosh",name:"Whoosh",vol:1},{id:"chime",name:"Chime",vol:1},{id:"buzz",name:"Soft buzz",vol:1},
  {id:"stamp",name:"Stamp",vol:1},{id:"ping",name:"Ping",vol:1},{id:"knock",name:"Knock on the glass",vol:1},{id:"rumble",name:"Low rumble",vol:1}]};
D.card.sound={open:"open",tap:"tap",jump:"jump",slide:"slide",locate:"locate"};
// The named sounds as the pickers offer them
function sndOpts(){return[["none","None"]].concat(D.app.sound.sounds.map(function(s){return[s.id,s.name]}))}
// One cue by id (a card event's pick, or the cue itself)
function cueOf(id){return byId(D.card.fb.events,id)}
/* the card's events and the cue each plays (Detail Card › 4.1 › Sound) */
var CARD_SOUND_EVENTS=[["open","The card opens"],["tap","A tap on a block"],["jump","A jump to a section"],["slide","A slider or a swipe"],["locate","Show me where it is"]];
/* who plays each cue (the Cues' Played by line); a card event's from D.card.sound */
var CUE_PLAYED={right:"A right answer: the card's quiz, the games",wrong:"A wrong answer: the card's quiz, the games",collect:"A stamp collected: the album, the hunt",knock:"The mascot's Request (Fun): Guide › 7.1",rumble:"A scene's rumble on the wall",done:"Something saved or sent: a correction, a keepsake, a sticker"};
function cuePlayedBy(id){var by=CARD_SOUND_EVENTS.filter(function(e){return D.card.sound[e[0]]===id}).map(function(e){return e[1]+" (4.1)"});if(CUE_PLAYED[id])by.push(CUE_PLAYED[id]);return by.join(" · ")||"Nothing picks it now"}
var actx=null;
var SND_GAIN=1;
function tone(f,t0,d,type,g){var o=actx.createOscillator(),v=actx.createGain();o.type=type||"sine";o.frequency.setValueAtTime(f,actx.currentTime+t0);v.gain.setValueAtTime(0,actx.currentTime+t0);v.gain.linearRampToValueAtTime(g*D.card.fb.volume*SND_GAIN,actx.currentTime+t0+0.01);v.gain.exponentialRampToValueAtTime(0.0001,actx.currentTime+t0+d);o.connect(v);v.connect(actx.destination);o.start(actx.currentTime+t0);o.stop(actx.currentTime+t0+d+0.02)}
/* a sound's gain: its own volume, and Quieter (half) while the guide speaks when the mix says so */
function sndGain(k){var s=byId(D.app.sound.sounds,k);return(s?+s.vol:1)*(D.app.sound.underVoice==="quiet"&&G.utter?0.5:1)}
function playSound(k,force){if(!force&&(!D.card.fb.sound||P.vis.sounds===false)||k==="none")return false;SND_GAIN=sndGain(k);try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();
  if(k==="knock"){tone(220,0,.06,"triangle",.4);tone(220,.16,.06,"triangle",.4)}if(k==="rumble"){tone(55,0,.6,"sawtooth",.18);tone(41,.05,.7,"sine",.3)}
  if(k==="tick")tone(1800,0,.04,"square",.08);if(k==="chime"){tone(880,0,.5,"sine",.25);tone(1318,.09,.6,"sine",.2)}if(k==="ping")tone(1568,0,.7,"sine",.25);
  if(k==="buzz")tone(140,0,.18,"sawtooth",.12);if(k==="stamp"){tone(90,0,.18,"sine",.45);tone(180,0,.08,"square",.08)}
  if(k==="whoosh"){var n=actx.createBufferSource(),b=actx.createBuffer(1,actx.sampleRate*.35,actx.sampleRate),d=b.getChannelData(0);for(var i=0;i<d.length;i++)d[i]=(Math.random()*2-1)*Math.sin(Math.PI*i/d.length);n.buffer=b;var fl=actx.createBiquadFilter();fl.type="bandpass";fl.frequency.value=900;var g=actx.createGain();g.gain.value=.25*D.card.fb.volume;n.connect(fl);fl.connect(g);g.connect(actx.destination);n.start()}}catch(e){}return true}
var HAPMS={selection:[8],light:[12],medium:[22],heavy:[40],success:[14,60,22],warning:[30,50,30],double:[14,90,14],rumble:[36,40,24]};
function buzz(k){if(!D.card.fb.haptics||P.vis.vibration===false||k==="none")return false;var p=HAPMS[k]||[10];if(D.card.fb.hStrength==="soft")p=p.map(function(x){return Math.round(x*.6)});if(D.card.fb.hStrength==="strong")p=p.map(function(x){return Math.round(x*1.5)});
  try{if(navigator.vibrate)navigator.vibrate(p)}catch(e){}var r=document.createElement("div");r.className="hapring hap-"+k;r.textContent=k==="selection"?"tick":k;ph.appendChild(r);setTimeout(function(){r.remove()},700);return true}
// Play a moment: a card event plays the cue the card picked (4.1 › Sound), anything else the cue of that name
function feedback(id){var c=D.card.sound.hasOwnProperty(id)?D.card.sound[id]:id;if(c==="none"){ui.fbLast={id:id,cue:"none",hap:null,snd:null};return}var e=cueOf(c);if(!e)return;
  ui.fbLast={id:id,cue:e.id,hap:buzz(e.hap)?e.hap:null,snd:playSound(e.snd)?e.snd:null}}
ed.addEventListener("click",function(e){var tr=e.target.closest("[data-try]");if(tr){e.stopPropagation();feedback(tr.dataset.try);return}
  var ts=e.target.closest("[data-trysnd]");if(ts){e.stopPropagation();ui.fbLast={id:"sound",snd:playSound(ts.dataset.trysnd,true)?ts.dataset.trysnd:null}}},true);
/* each sound row's demo: it plays (the ring where the phone would buzz, the sound through Web Audio) */
rowDemos(function(key){var m=/^D\.card\.fb\.events\.(\d+)\./.exec(key);if(m)return{wait:0,act:function(){var e=D.card.fb.events[+m[1]];if(e)feedback(e.id)},ring:".hapring|#ph"};
  m=/^D\.app\.sound\.sounds\.(\d+)\./.exec(key);if(m)return{wait:0,act:function(){var s=D.app.sound.sounds[+m[1]];if(s)playSound(s.id,true)},ring:"#ph"};
  if(key==="D.app.sound.underVoice")return{wait:0,act:function(){feedback("right")},ring:".hapring|#ph"};
  m=/^D\.card\.sound\.(\w+)$/.exec(key);if(m)return{wait:0,act:function(){feedback(m[1])},ring:".hapring|#ph"}});
