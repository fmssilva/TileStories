/* The voice service (merge P2.1, VOICE_MAP.md §2): one resolver for every speaker, guideVoiceFor(ctx), pure (a Node test runs it);
   say(), the one entry of every line and answer; the current line for every source; the controls (pause, resume, seek, speed, mute,
   stop, keep and restore); what speaks now and why (voiceNow). The author's part is D.guide.voice, the visitor's P.guide (where
   D.app.settings.guide offers it). Unity: GuideVoiceResolver (plain C#, EditMode tests) and GuideVoiceService (IAudioOutput, as
   CardAudioService uses it, and the platform's text to speech); GuideConfig.voice is a GuideVoiceSettings. */

/* ----- the speeds: Unity's AudioSpeedRule presets (Blocks/Audio/AudioSpeedRule.cs), so the dock's chip and Settings offer one list ----- */
var AUDIO_SPEEDS={narration:[0.75,1,1.25,1.5],wide:[0.5,0.75,1,1.25,1.5,2],off:[1]};
// The speeds of a preset, slowest first; an unknown preset is Narration (Unity's default)
function speedOptions(preset){return AUDIO_SPEEDS[preset]||AUDIO_SPEEDS.narration}
// The speed after v in the list, wrapping to the first; a speed the list lacks goes to normal speed (AudioSpeedRule.Next)
function speedNext(opts,v){for(var i=0;i<opts.length;i++)if(Math.abs(opts[i]-v)<0.001)return opts[(i+1)%opts.length];return 1}
// The speed in force: the visitor's (when Settings offers it), else the author's; Off is always normal speed
function voiceSpeedFor(voice,visitor,offer){if(voice.speeds==="off")return 1;var v=offer&&offer.speed!==false&&visitor&&visitor.speed!=null?+visitor.speed:+voice.speed;return v>0?v:1}

/* ----- the resolver: which sources speak a line, in which voices, at what speed, under which name. Pure: every input is in ctx.
   ctx = {lang, kind: "line" | "answer", voice: D.guide.voice, visitor: P.guide, offer: D.app.settings.guide,
          env: {keys: {azure, eleven}, published, sets: [{id, provider, voices, n, private, name}], offered: [ids], deviceVoices: {en, pt}}}
   returns {order: [{src:"recorded", set, voice} | {src:"live", provider, voice, model, ok, why} | {src:"device", voice} | {src:"silent"}],
            set, speed, speeds, label, standIn} ----- */
var LIVE_OF_SET={azure:"azure",edge:"azure",eleven:"eleven",gemini:"azure"};
var LIVE_NAME={azure:"Azure",eleven:"ElevenLabs",device:"the device voice"};
var LIVE_AZURE_DEFAULT={en:"en-GB-RyanNeural",pt:"pt-PT-DuarteNeural"};
function guideVoiceFor(ctx){var V=ctx.voice,env=ctx.env||{},lang=ctx.lang,answer=ctx.kind==="answer",sets=env.sets||[],vis=ctx.visitor||{},off=ctx.offer||{};
  /* rule 5: the visitor's voice replaces the author's set when Settings offers the voice and it is on the offered list (or the phone's) */
  var id=V.set,mine=off.voice!==false&&vis.voice!=null&&(vis.voice==="device"||(env.offered||[]).indexOf(vis.voice)>=0);if(mine)id=vis.voice;
  var speed=voiceSpeedFor(V,vis,off),speeds=V.speeds==="off"?[1]:speedOptions(V.speeds);
  /* rule 4: the device voice: the author's pick for the language, else the best for the accent */
  var dv=(env.deviceVoices||{})[lang]||[],pick=V.device&&V.device[lang],device={src:"device",voice:pick&&dv.indexOf(pick)>=0?pick:dv[0]||""};
  /* rule 5: the phone's voice speaks everything, the answers included (merge plan §5 call 12) */
  if(id==="device")return{order:[device],set:"device",speed:speed,speeds:speeds,label:"The phone's voice",standIn:"",mine:mine};
  /* a set not on this page: a published one stands in (this computer's private sets only when none is), the most lines first, and says so */
  var set=sets.filter(function(s){return s.id===id})[0]||null,standIn="";
  if(!set){set=sets.slice().sort(function(a,b){return(a.private?1:0)-(b.private?1:0)||(b.n||0)-(a.n||0)})[0]||null;if(set)standIn=voiceIdLabel(id)+" is not on this page: "+set.name+" stands in"}
  var rec={src:"recorded",set:set&&set.id,voice:set?set.name:"",ok:!!set,why:set?"":"no recorded voice set on this page"};
  /* rule 3: the live voice derives from the set (its provider and voices; Edge's voices are Azure's; Gemini takes Azure's default) */
  var L=V.live||{},prov=L.provider==="set"||!L.provider?(set&&LIVE_OF_SET[set.provider])||"azure":L.provider,lv;
  if(prov==="device")lv={src:"live",provider:"device",voice:"",model:"",ok:false,why:"the live voice is set to the device voice",short:"no live voice chosen"};
  /* the set's own voices when the live provider is the set's (Gemini's voices are not Azure's); else the ids the author gave the
     provider; else Azure's default */
  else{var sv=set&&set.voices&&set.voices[lang],voice=set&&LIVE_OF_SET[set.provider]===prov&&set.provider!=="gemini"&&sv?sv:(L.ids&&L.ids[lang])||(prov==="azure"?LIVE_AZURE_DEFAULT[lang]:"");
    var keys=env.keys||{},ok=!env.published&&!!keys[prov]&&!!voice&&env.net!==false;
    /* rule 7: a source that cannot speak says why (no network first: services/network.js, the phone's voice takes over) */
    var why=env.net===false?"no network on the phone":env.published?"no live voice in the published Lab":!keys[prov]?"no "+LIVE_NAME[prov]+" key on this page":!voice?"no "+LIVE_NAME[prov]+" voice for "+lang.toUpperCase():"";
    lv={src:"live",provider:prov,voice:voice,model:prov==="eleven"?L.model||"":"",ok:ok,why:why,short:env.net===false?"no network":env.published?"no live voice in the published Lab":!keys[prov]?"no live key on this page":why}}
  /* rule 1: a line: recorded, live, then the device or Silent; an answer: live, recorded, then the device, never Silent */
  var tail=!answer&&V.noRec==="silent"?{src:"silent"}:device;
  return{order:answer?[lv,rec,tail]:[rec,lv,tail],set:set?set.id:"",speed:speed,speeds:speeds,label:set?set.name:"The phone's voice",standIn:standIn,mine:mine}}

/* ----- the page's side: the environment the resolver reads ----- */
var VO={line:null,now:null,held:null,keys:null};
// The keys this page holds (this computer's keys.local.js; the published Lab has none)
function voiceKeys(){var k=window.LABKEYS||{};return{azure:!!(k.azure&&k.azureRegion),eleven:!!k.eleven}}
// The voice sets on this page, as the resolver reads them
function voiceSets(){return window.VOICESETS||[]}
function voiceSetsInfo(){return voiceSets().map(function(s){return{id:s.id,provider:s.provider,voices:s.voices||{},n:Object.keys(s.files||{}).length,private:!!s.private,name:voiceSetName(s)}})}
function voiceEnv(){var v=P.guide.voice;return{keys:voiceKeys(),published:!labLocal(),net:netLive(),sets:voiceSetsInfo(),deviceVoices:voiceDeviceNames(),
  /* the offered list costs the coverage: only asked when the visitor picked a set */
  offered:v&&v!=="device"?voicesOffered():[]}}
/* the device voices per wall language, by name */
function voiceDeviceNames(){var o={};langCodes().forEach(function(l){o[l]=voicesFor(l).map(function(x){return x.name})});return o}
function voiceCtx(kind){return{lang:langNow().lang,kind:kind||"line",voice:D.guide.voice,visitor:P.guide,offer:D.app.settings.guide,env:voiceEnv()}}
// The resolution for a line (or an answer) now
function voicePlan(kind){return guideVoiceFor(voiceCtx(kind))}
// The voice's speed now (the chip, the read-along, the tours' minutes)
function guideSpeed(){return voiceSpeedFor(D.guide.voice,P.guide,D.app.settings.guide)}
// The speeds the chip and Settings offer
function voiceSpeeds(){return D.guide.voice.speeds==="off"?[1]:speedOptions(D.guide.voice.speeds)}
// The set a line plays from now (the resolver's, or null for the phone's voice)
function currentSet(){var id=voicePlan("line").set;return voiceSets().filter(function(s){return s.id===id})[0]||null}
/* a set named by its voices, "Ryan · Duarte (Azure)": its English and Portuguese voices, then its provider */
var VOICE_PROV={azure:"Azure",eleven:"ElevenLabs",gemini:"Gemini",edge:"Edge, this computer only"};
function voiceSetName(set){if(!set)return"";var p=String(set.label||"").split(" · ")[1]||"",vs=p.split(" / ").map(function(v){return v.replace(/\s*\(.*?\)\s*/g,"").replace(/^[a-z]{2}-[A-Z]{2}-/,"").replace(/Neural$/,"").trim()}).filter(Boolean);
  if(vs.length<2&&set.voices)vs=["en","pt"].map(function(l){return String(set.voices[l]||"").replace(/^[a-z]{2}-[A-Z]{2}-/,"").replace(/Neural$/,"")}).filter(Boolean);
  return vs.join(" · ")+" ("+(VOICE_PROV[set.provider]||set.provider||"?")+")"}
function voiceIdName(id){var s=voiceSets().filter(function(x){return x.id===id})[0];return s?voiceSetName(s):voiceIdLabel(id)}
// A set's name from its id alone ("azure-sonia-raquel": "Sonia · Raquel (Azure)"), for a set not on this page
function voiceIdLabel(id){if(id==="device")return"The phone's voice";var q=String(id).split("-");return q.length>2?q.slice(1).map(function(w){return w.charAt(0).toUpperCase()+w.slice(1)}).join(" · ")+" ("+(VOICE_PROV[q[0]]||q[0])+")":String(id)}

/* ----- the device voices: the browser loads them lazily (the first getVoices() is empty) ----- */
var VOICES=[];function loadVoices(){if(window.speechSynthesis)VOICES=speechSynthesis.getVoices()||[];return VOICES.length}
if(window.speechSynthesis){loadVoices();var voicesSeen=false;speechSynthesis.addEventListener("voiceschanged",function(){loadVoices();if(!voicesSeen&&VOICES.length){voicesSeen=true;renderEditorLater()}})}
/* the voices for a language, best first: the exact accent (pt-PT, en-GB), then natural / neural voices, then the rest */
function voicesFor(lang){var want=[langLocale(lang),String(lang).split("-")[0]],out=[];
  want.forEach(function(w){VOICES.forEach(function(v){if((v.lang||"").replace("_","-").indexOf(w)===0&&out.indexOf(v)<0)out.push(v)})});
  var rank=function(v){return((v.lang||"").replace("_","-").indexOf(want[0])===0?0:2)+(/natural|neural|online|premium|enhanced/i.test(v.name)?0:1)};
  return out.map(function(v,i){return[v,i]}).sort(function(a,b){return rank(a[0])-rank(b[0])||a[1]-b[1]}).map(function(x){return x[0]})}
function voiceByName(lang,name){var vs=voicesFor(lang);for(var i=0;i<vs.length;i++)if(vs[i].name===name)return vs[i];return vs[0]||null}
function deviceVoiceCancel(){try{if(window.speechSynthesis)speechSynthesis.cancel()}catch(e){}}
function deviceVoiceSpeaking(){return!!window.speechSynthesis&&!speechSynthesis.paused}
on("sayDevice.wait",function(go){if(window.speechSynthesis&&!P.guide.mute&&!loadVoices()){var t0=Date.now();G.voiceWait=setInterval(function(){if(loadVoices()||Date.now()-t0>1500){clearInterval(G.voiceWait);G.voiceWait=null;go()}},50);return true}});
on("stopSpeech.before",function(){if(G.voiceWait){clearInterval(G.voiceWait);G.voiceWait=null}});

/* ----- the voice sets (voicebench/out: rendered with a provider's key; out-private: Edge, on this computer only, never published) ----- */
window.VOICESETS=window.VOICESETS||[];
(function(){scriptFirst(["voicebench/out/voicesets.js","../voicebench/out/voicesets.js"],renderEditorLater);if(labLocal())scriptFirst(["voicebench/out-private/voicesets.js","../voicebench/out-private/voicesets.js"],renderEditorLater);
  /* the published Lab (one artifact, at most 511 files): a set's lines come packed, a few scripts of data URIs (voicebench/pack.py,
     out/packs.js lists them); from this computer's disk the MP3s beside the manifest are read directly. Unity: the VoiceSet asset's clips */
  if(!labLocal()){var l=document.createElement("script");l.src="voicebench/out/packs.js";l.onerror=function(){};
    l.onload=function(){(window.VOICEPACKS||[]).forEach(function(p){var e=document.createElement("script");e.src="voicebench/out/"+p;e.onerror=function(){};document.head.appendChild(e)})};document.head.appendChild(l)}})();
/* a line is found by what it says: FNV-1a of "lang|text", the same key voicebench writes */
function fnvKey(s){var b=new TextEncoder().encode(s),h=0x811c9dc5;for(var i=0;i<b.length;i++){h^=b[i];h=Math.imul(h,0x01000193)>>>0}return("0000000"+h.toString(16)).slice(-8)}
/* the voice recipe (call 98 b): a kind of line rendered with its own settings, per language, so a render the developer approves later
   needs no code. voicebench/export_script.js writes each such line's recipe and settings into script.json, render.py applies them
   (Azure SSML) and keys the file by "lang|recipe|text" (voiceKey). The Secret line: EN Ryan whispers (style "whispering"), PT Duarte
   speaks soft and slower (prosody: Duarte cannot whisper). Unity: the VoiceSet's clip per line and recipe (GuideStep.lineKind Secret) */
/* round P10.11 (Q5, approved; call 178 b): a cameo's line (a story beat's teller.voice "other") in the voice set's other voice: a woman's
   cameo Sonia (EN) and Raquel (PT) (settings.voice: render.py renders that line with it, into the guide's own set); a man's (Pombal, the
   ship's captain) the set's own Ryan and Duarte lowered in pitch and pace (pt-PT has one male Azure voice, Duarte, the guide's own).
   Unity: the VoiceSet's clip per line and recipe (StoryBeat.teller's voice) */
var VOICE_RECIPES={secret:{name:"Secret line",en:{style:"whispering"},pt:{prosody:{volume:"x-soft",rate:"-10%"}}},
  cameo_man:{name:"a man's cameo voice",en:{prosody:{pitch:"-10%",rate:"-8%"}},pt:{prosody:{pitch:"-10%",rate:"-8%"}}},
  cameo_woman:{name:"a woman's cameo voice",en:{voice:"en-GB-SoniaNeural"},pt:{voice:"pt-PT-RaquelNeural"}}};
function voiceKey(lang,text,recipe){return fnvKey(lang+"|"+(recipe?recipe+"|":"")+String(text).trim())}
/* a line's recording in a set: with a recipe, its own rendering first, else the line's plain one (plain: true, the stand-in, said) */
function recFile(text,set,recipe){set=set||currentSet();if(!set||!text)return null;var lg=langNow().lang,f=recipe?set.files[voiceKey(lg,text,recipe)]:null,plain=false;
  if(!f){f=set.files[voiceKey(lg,text)];plain=!!recipe}return f?{set:set,file:f,plain:plain,url:(window.VOICEPACK&&window.VOICEPACK[set.id+"/"+f.src])||set.url+f.src}:null}
/* ----- the one estimator (round P10.7t, study _4.6.1 V8; Unity, PROPOSED: NarrationClock.Seconds(lineKey) over the same set.json word
   times): how long a line takes. The visitor's voice set has the line: its last word's end; else its words at 170 a minute; then the 0.7 s
   between lines; all at the visitor's speed. The planner, the seek bar and a tour's minutes all ask it. The word times are read from ONE
   reference set (the first set every visitor may be offered: published, not developer-only), never the author's or the visitor's pick:
   the minutes a line says ("a 2-minute tour") must not change with the voice picked, or the registered lines would no longer match a
   rendered set's (its coverage, Settings' offer) ----- */
var LINE_WPM=170,LINE_GAP_S=0.7;
function lineRefSet(){var dev=typeof VOICE_DEV_ONLY!=="undefined"?VOICE_DEV_ONLY:{};return voiceSets().filter(function(s){return!s.private&&!dev[s.provider]})[0]||null}
function lineSecs(text,speed,lang){if(!text)return 0;var sp=speed||1,set=lineRefSet(),lg=lang||langNow().lang,f=set&&set.files?set.files[voiceKey(lg,text)]:null,w=f&&f.words;
  if(w&&w.length)return w[w.length-1][1]/sp+LINE_GAP_S;return Math.max(1,(String(text).match(/\S+/g)||[]).length)*60/(LINE_WPM*sp)+LINE_GAP_S}

/* ----- say: the one entry. o = {kind: "line" (default) | "answer", from: the word to start at, owner, recipe (VOICE_RECIPES' key)}. The service keeps the current line
   (its text, kind, callbacks, source and word) whatever speaks it; each source answers {speaks: who} or {not: why, short: why} ----- */
function say(text,onWord,onEnd,o){o=o||{};emitLatestFirst("say.before",text);var kind=o.kind==="answer"?"answer":"line";
  VO.line={text:text,kind:kind,owner:o.owner||"",recipe:VOICE_RECIPES[o.recipe]?o.recipe:"",onWord:onWord,onEnd:onEnd,from:Math.max(0,o.from|0),why:[],plan:voicePlan(kind)};VO.held=null;
  voiceNext(null);emit("say.after",text)}
/* the line goes on after source src (null: from the first): a source that fails hands it on, with why */
function voiceNext(src,why){var l=VO.line;if(!l)return;if(why)l.why.push(why);var o=l.plan.order,i=0;if(src)for(var j=0;j<o.length;j++)if(o[j].src===src)i=j+1;
  for(;i<o.length;i++){var s=o[i];
    if(s.src==="device"){voiceNowSet("device",s.voice,l);sayDevice(l.text,l.onWord,l.onEnd,l.from,s.voice);return}
    if(s.src==="silent"){voiceNowSet("silent","",l);G.silentLine=true;try{sayDevice(l.text,l.onWord,l.onEnd,l.from,"")}finally{G.silentLine=false}return}
    if(!s.ok){l.why.push({not:s.why,short:s.short||s.why});continue}
    var r=firstAnswer("say."+s.src,l,s);if(r&&r.speaks){voiceNowSet(s.src,r.speaks,l);return}if(r&&r.not)l.why.push(r)}}
// The line being said now (or null), and whether text is it
function voiceLine(){return VO.line}
function voiceSaying(text){return!!VO.line&&text!=null&&VO.line.text===text}

/* ----- the device voice: before it (latest first), a wait for the voices (sayDevice.wait gets go), started once it speaks, ended when
   done, after it. from: the word it starts at (the words before it are not said, the word numbers stay the line's) ----- */
function sayDevice(text,onWord,onEnd,from,name){from=from|0;emitLatestFirst("sayDevice.before",text,onWord,onEnd);var silent=!!G.silentLine,end=function(){emit("sayDevice.ended");onEnd()};
  var go=function(){stopSpeech();var words=[],re=/\S+/g,m;while((m=re.exec(text)))words.push({i:m.index,w:m[0]});G.words=words;
    if(from>=words.length){end();return}var off=words[from]?words[from].i:0,sub=text.slice(off),part=words.slice(from).map(function(w){return{i:w.i-off,w:w.w}});
    var v=silent?null:voiceByName(langNow().lang,name),mute=P.guide.mute||ui.guideMuteOnce;musicDuck(true);
    if(v&&!mute){var u=new SpeechSynthesisUtterance(sub);u.voice=v;u.lang=v.lang;u.rate=guideSpeed();G.rate=u.rate;
      u.onboundary=function(e){if(e.name&&e.name!=="word")return;var k=0;for(var j=0;j<part.length;j++)if(part[j].i<=e.charIndex)k=j;onWord(k+from)};
      u.onend=function(){musicDuck(false);if(G.utter===u)end()};G.utter=u;speechSynthesis.speak(u)}
    else{var k=0,per=60000/(170*guideSpeed());G.rate=guideSpeed();onWord(from);G.timer=setInterval(function(){if(G.paused)return;k++;if(k>=part.length){clearInterval(G.timer);G.timer=null;musicDuck(false);end();return}onWord(k+from)},per)}
    if(from&&G.hl){G.hl.k=from;G.hl.p=from;G.hl.at=performance.now()}
    emit("sayDevice.started",text)};
  if(firstAnswer("sayDevice.wait",go)===undefined)go();emit("sayDevice.after",text)}
/* a device line that fails, or goes quiet without a pause, starts again from its word once; then its words go on by time (muted once) */
on("sayDevice.after",function(){
  if(G.utter&&!G.utter.recorded){var u=G.utter;u.addEventListener("error",function(e){if(G.utter!==u||e.error==="interrupted"||e.error==="canceled")return;voiceRetry()});
    u.addEventListener("boundary",function(){G.lastWordAt=performance.now()});G.lastWordAt=performance.now()}});
function voiceRetry(){var l=VO.line;if(!l)return;l.retries=(l.retries||0)+1;if(l.retries>1)ui.guideMuteOnce=true;deviceFrom(G.hl&&G.hl.k>=0?G.hl.k:0);ui.guideMuteOnce=false}
/* the watchdog: the device voice gone quiet for 4 s while speaking, not paused: start again from its word */
setInterval(function(){if(!G.on||G.paused||!G.utter||G.recAudio||!G.lastWordAt||!(G.hl&&G.hl.seen))return;if(performance.now()-G.lastWordAt>4000&&deviceVoiceSpeaking()){G.lastWordAt=performance.now();voiceRetry()}},1000);
// The current line said again by the device voice from word k (its source is the device: an audio seeks instead)
function deviceFrom(k){var l=VO.line;if(!l)return;var dv=l.plan.order.filter(function(s){return s.src==="device"||s.src==="silent"})[0];
  if(dv&&dv.src==="silent"){G.silentLine=true;try{sayDevice(l.text,l.onWord,l.onEnd,k,"")}finally{G.silentLine=false}}else sayDevice(l.text,l.onWord,l.onEnd,k,dv?dv.voice:"")}

/* ----- a recorded line, the source say.recorded: the audio's clock lights each word (its real start and end: the glide is exact) ----- */
function recSay(l,s){var set=voiceSets().filter(function(x){return x.id===s.set})[0];if(!set)return{not:"no recorded voice set on this page",short:"no recorded set"};
  var r=recFile(l.text,set,l.recipe);if(!r)return{not:"this line is not recorded in "+voiceSetName(set),short:"not recorded"};
  if(r.plain)l.why.push("no "+VOICE_RECIPES[l.recipe].name+" recording in "+voiceSetName(set)+" yet: its normal recording");recPlay(l,r,l.from);return{speaks:voiceSetName(set)}}
function recPlay(l,r,from){var text=l.text,onWord=l.onWord,onEnd=l.onEnd;stopSpeech();var words=[],re=/\S+/g,m;while((m=re.exec(text)))words.push({i:m.index,w:m[0]});G.words=words;G.recWords=r.file.words;
  G.hl={k:-1,at:0,p:0,cpm:0,ended:false,last:0,seen:true,start:performance.now(),target:G.hl&&G.hl.target};G.noVoice=false;
  var a=new Audio(r.url);a.preload="auto";a.muted=!!P.guide.mute;a.playbackRate=guideSpeed();G.rate=a.playbackRate;G.recAudio=a;G.utter={recorded:true};G.lastWordAt=performance.now();musicDuck(true);
  if(from>0&&r.file.words[from]){var t0=r.file.words[from][0];try{a.currentTime=t0}catch(e){}a.addEventListener("loadedmetadata",function(){if(a.currentTime<t0)a.currentTime=t0},{once:true});G.hl.k=from-1}
  var fin=function(){if(G.recAudio!==a)return;G.recAudio=null;G.utter=null;G.recWords=null;musicDuck(false);if(G.hl)G.hl.ended=true;onEnd()};
  a.addEventListener("ended",fin);a.addEventListener("error",function(){if(G.recAudio!==a)return;G.recAudio=null;G.utter=null;G.recWords=null;voiceNext("recorded",{not:"the recording did not play",short:"the recording did not play"})});
  var tick=function(){if(G.recAudio!==a)return;var t=a.currentTime,w=G.recWords,k=-1;for(var j=0;j<w.length;j++){if(w[j][0]<=t+.02)k=j;else break}
    if(k>=0&&k!==G.hl.k){/* every word passed since the last frame, in order (a slow frame never skips one) */for(var q=G.hl.k>=0&&G.hl.k<k?G.hl.k+1:k;q<k;q++)onWord(q);onWord(k);G.lastWordAt=performance.now()}if(k>=0&&G.hl){G.hl.at=performance.now()-(t-w[k][0])*1000/(a.playbackRate||1)}if(!a.paused)G.lastWordAt=performance.now();requestAnimationFrame(tick)};
  var p=a.play();if(p&&p.catch)p.catch(function(){if(G.recAudio===a){a.muted=true;a.play().catch(function(){})}});requestAnimationFrame(tick)}
on("say.recorded",recSay);
/* the glide uses the word's real length */
on("wordMs.answer",function(k){if(G.recWords&&G.recWords[k])return Math.max(60,(G.recWords[k][1]-G.recWords[k][0])*1000/((G.recAudio&&G.recAudio.playbackRate)||1))});
on("stopSpeech.before",function(){if(G.recAudio){try{G.recAudio.pause()}catch(e){}G.recAudio=null;G.utter=null;G.recWords=null}});

/* ----- the controls: each acts on the current line, whatever speaks it. An audio (a recorded or a live line) pauses, plays on and seeks
   as the app's AudioSource does; a live line still being made comes paused, muted or seeks when it arrives; the device voice stops at
   its word and speaks on from it. Resume, Previous, the 10 s seeks, Continue, the chip, the watchdog and Back to the game call them ----- */
function stopSpeech(){emitLatestFirst("stopSpeech.before");deviceVoiceCancel();G.utter=null;if(G.timer){clearInterval(G.timer);G.timer=null}}
function voiceStop(){VO.held=null;stopSpeech()}
// Pause what speaks; true when something was speaking
function voicePause(){if(G.recAudio){G.recAudio.pause();return true}if(firstAnswer("voicePause.live")!==undefined)return true;
  if(G.utter){VO.held={k:G.hl&&G.hl.k>=0?G.hl.k:0};G.utter=null;deviceVoiceCancel();return true}
  /* the words by time (no device voice, or Silent) hold on G.paused by themselves */
  return!!G.timer}
// Play on what was paused; true when something plays on
function voiceResume(){if(G.recAudio){G.recAudio.muted=!!P.guide.mute;G.recAudio.play().catch(function(){});return true}if(firstAnswer("voiceResume.live")!==undefined)return true;
  if(VO.held){var k=VO.held.k;VO.held=null;deviceFrom(k);return true}return false}
// A device line paused and kept (it speaks on from its word at voiceResume); voiceDrop forgets it
function voiceHeld(){return!!VO.held}
// round V1e: a guide line is being said or held paused now (the device voice, a recording, the words by time), in a tour or not
function voiceTalking(){return!!(G.utter||G.recAudio||G.timer||VO.held)}
function voiceDrop(){VO.held=null}
function voiceHeldAt(k){if(VO.held)VO.held.k=k}
// The current line from word k, whatever speaks it; false when no line is being said
function voiceSeek(k){if(G.recAudio&&G.recWords){var w=G.recWords[k];G.recAudio.currentTime=w?w[0]:0;if(G.hl)G.hl.k=k-1;return true}
  if(firstAnswer("voiceSeek.live",k)!==undefined)return true;
  if(G.voiceWait){G.seekOnStart=k;return true}
  if(VO.line&&(G.utter||G.timer||VO.held)){VO.held=null;deviceFrom(k);return true}return false}
on("sayDevice.started",function(){if(G.seekOnStart==null)return;var k=G.seekOnStart;G.seekOnStart=null;setTimeout(function(){deviceFrom(k)},0)});
on("say.before",function(){G.seekOnStart=null});
// The current line at speed v (an audio at once; the device voice speaks again from its word)
function voiceSpeed(v){G.rate=v;if(G.recAudio){G.recAudio.playbackRate=v;return}if(G.on&&!G.paused&&(G.utter||G.timer)&&VO.line)deviceFrom(G.hl&&G.hl.k>=0?G.hl.k:0)}
// Mute on or off (P.guide.mute is the visitor's, written by the dock's sound button): an audio goes on muted, its words with its clock
function voiceMute(on){if(G.recAudio){G.recAudio.muted=!!on;return}if(firstAnswer("voiceMute.live",on)!==undefined)return;if(on)stopSpeech()}
// The current line kept (Ask during a game) and said again later from its word, by the same sources
function voiceKeep(){var l=VO.line;return l?{text:l.text,kind:l.kind,owner:l.owner,onWord:l.onWord,onEnd:l.onEnd,k:G.hl&&G.hl.k>=0?G.hl.k:0}:null}
function voiceRestore(kept){if(!kept)return;say(kept.text,kept.onWord,kept.onEnd,{kind:kept.kind,owner:kept.owner,from:kept.k})}
/* the voice's level now, 0-1, for the panel's bars: still when nothing speaks or the line is paused; a recorded or live line by its own
   level (an AnalyserNode where the page may read its audio: mascot/mouth.js's loudness; else its mouth curve; else its word times); the
   device voice (or the words by time) by its word events. Unity: AudioSource.GetOutputData's RMS for an audio, the TextToSpeech word
   callbacks (Android onRangeStart, iOS willSpeakRangeOfSpeechString) for the device voice */
function voiceLevel(){if(!G.on||G.paused||G.moment)return 0;var a=G.recAudio,now=performance.now();
  if(a){if(a.paused)return 0;if(typeof LD!=="undefined"&&LD.audio===a&&LD.lvl>0)return Math.min(1,LD.lvl*1.4);
    if(typeof MT!=="undefined"&&MT.audio===a&&MT.track){var tr=MT.track,i=Math.min(tr.f.length-1,Math.floor(a.currentTime*tr.fps));if(i>=0)return Math.min(1,tr.f[i][0]*1.6+.08)}}
  else if(!G.utter&&!G.timer)return 0;
  var h=G.hl;if(!h||h.k<0||h.ended)return 0;var w=G.words[h.k],dt=now-h.at,len=w?w.w.length:4;return Math.max(0,Math.min(1,(.55+len*.05)*Math.exp(-dt/(260+len*30))))}
/* a sentence's first word: the start of the sentence word k is in */
function sentenceStart(k){var w=G.words||[],s=0;for(var j=0;j<Math.min(k,w.length);j++)if(/[.!?…]["”»)]*$/.test(w[j].w))s=j+1;return Math.max(0,Math.min(s,w.length-1))}

/* ----- what speaks now, and why when one source stands in for another (no silent fallback): voiceNow() for Speaking now and the checks;
   the point voiceNow when a line starts or a source hands it on ----- */
function voiceNowSet(src,who,l){VO.now={src:src,by:who,why:l.why.slice(),text:l.text,kind:l.kind,answer:l.kind==="answer",label:src==="recorded"||src==="live"?who:src==="silent"?"Silent":"The phone's voice",standIn:l.plan.standIn||""};emit("voiceNow",VO.now)}
function voiceNow(){return VO.now}
function voiceNowText(){var n=VO.now;if(!n)return"Nothing at the moment.";var w=n.why,why=w.length>1?w.map(function(x){return x.short}).join("; "):w.length?w[0].not:"";
  if(n.standIn)why=why?why+"; "+n.standIn:n.standIn;
  if(n.src==="recorded")return"Recorded · "+n.by+(why?" ("+why+")":"");
  if(n.src==="silent")return"Silent: the words on screen, no voice ("+(why?why+"; ":"")+"A line with no recording is Silent)";
  if(n.src==="live")return"Live · "+n.by+(why?" ("+why+")":n.answer?" (an answer: the live voice comes first)":"");
  return"The phone's voice"+(why?" ("+why+")":" (the voice chosen is the phone's)")+(G.noVoice?" · it has no voice for "+langNow().lang.toUpperCase()+" here: captions only":"")}
on("stopTour.after",function(){VO.line=null;VO.now=null;VO.held=null;emit("voiceNow",null)});
/* without a network (services/offline.js, round L2c): a live voice gives way to the phone's */
/* round L2e: the decided forms (the app never uses the device's voice, _6.0 section 9): offline the words shown, silent; on a slow network the
   words at once, the voice when it comes (words voice_offline, voice_weak). The Lab's live-voice path still falls back to the phone's voice until L5 builds the clip cache */
offlineFormDef("voice",{name:"A live voice (an answer spoken)",owner:"services/voice.js",screens:["ask","card"],forms:{offline:"The words shown, silent (a recorded clip still plays)",slow:"The words at once, the voice when it comes"}});
