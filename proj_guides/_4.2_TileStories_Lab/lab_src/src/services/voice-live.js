/* The live voice (merge P2.1, VOICE_MAP.md §2): the Azure and ElevenLabs providers, the source say.live. Its provider and voices come
   from the resolver (services/voice.js's guideVoiceFor: the set's own, or D.guide.voice.live's), never from the keys file, which keeps
   only the keys. A live line plays as a recorded one (the service's controls act on G.recAudio); the mouth follows it (mascot/mouth.js).
   Unity: the live provider behind GuideVoiceService, its audio from the token Worker (after the merge: no key in a build). */
var AZ_SDK="https://cdn.jsdelivr.net/npm/microsoft-cognitiveservices-speech-sdk@1.43.0/distrib/browser/microsoft.cognitiveservices.speech.sdk.bundle-min.js";
var LV={last:null,sdk:null,wait:false,held:false,cache:[]};
/* a letter's shape (ElevenLabs gives letters, not visemes) */
var LV_CH={a:"A",á:"A",à:"A",ã:"A",â:"A",e:"E",é:"E",ê:"E",i:"E",í:"E",y:"E",o:"O",ó:"O",ô:"O",õ:"O",u:"O",ú:"O",w:"O",m:"M",b:"M",p:"M",f:"chew",v:"chew"};
function lvWords(text){var out=[],re=/\S+/g,m;while((m=re.exec(text)))out.push({i:m.index,w:m[0]});return out}
function lvBuf(b64){var s=atob(b64),u=new Uint8Array(s.length);for(var i=0;i<s.length;i++)u[i]=s.charCodeAt(i);return u.buffer}
/* words with no time of their own take their neighbours' (a number the voice read out, a sign) */
function lvFill(ws,n){var out=[];for(var j=0;j<n;j++)out.push(ws[j]||null);for(j=0;j<n;j++)if(!out[j]){var p=j-1;while(p>=0&&!out[p])p--;var q=j+1;while(q<n&&!out[q])q++;var a=p>=0?out[p][1]:0,b=q<n&&out[q]?out[q][0]:a+.3;out[j]=[a,Math.max(a+.05,b)]}return out}

/* ----- ElevenLabs: /with-timestamps gives the audio and each character's start and end ----- */
function lvEleven(text,s){var k=window.LABKEYS;
  return fetch("https://api.elevenlabs.io/v1/text-to-speech/"+s.voice+"/with-timestamps?output_format=mp3_44100_64",{method:"POST",headers:{"xi-api-key":k.eleven,"Content-Type":"application/json"},
      body:JSON.stringify({text:text,model_id:s.model||"eleven_flash_v2_5",voice_settings:{stability:.45,similarity_boost:.8}})})
    .then(function(r){if(!r.ok)throw new Error("ElevenLabs answered "+r.status);return r.json()})
    .then(function(j){var a=j.alignment||j.normalized_alignment||{},ch=a.characters||[],st=a.character_start_times_seconds||[],en=a.character_end_times_seconds||[],ws=lvWords(text),times=[],vis=[],last="";
      if(ch.length===text.length){ws.forEach(function(w,n){times[n]=[st[w.i],en[w.i+w.w.length-1]]})}
      else{var n=-1,inW=false;ch.forEach(function(c,i){if(/\s/.test(c)){inW=false;return}if(!inW){n++;inW=true;times[n]=[st[i],en[i]]}else if(times[n])times[n][1]=en[i]})}
      ch.forEach(function(c,i){var s2=LV_CH[String(c).toLowerCase()];if(/[.,!?;:]/.test(c)){vis.push({t:en[i],s:"M"});last="M";return}if(s2&&s2!==last){vis.push({t:st[i],s:s2});last=s2}});
      if(en.length)vis.push({t:en[en.length-1],s:"M"});
      return{audio:lvBuf(j.audio_base64),words:lvFill(times,ws.length),vis:vis,from:"the letters at their times"}})}

/* ----- Azure: the Speech SDK (loaded on demand) gives the audio, each word's boundary and the facial curves (SSML asks for them; the
   word offsets map back to the text) ----- */
function lvSdk(){if(window.SpeechSDK)return Promise.resolve(window.SpeechSDK);if(LV.sdk)return LV.sdk;
  LV.sdk=new Promise(function(res,rej){var s=document.createElement("script");s.src=AZ_SDK;s.onload=function(){window.SpeechSDK?res(window.SpeechSDK):rej(new Error("the Azure Speech SDK did not load"))};
    s.onerror=function(){LV.sdk=null;rej(new Error("could not load the Azure Speech SDK"))};document.head.appendChild(s)});return LV.sdk}
function lvSsml(text,voice){var head='<speak version="1.0" xmlns="http://www.w3.org/2001/10/synthesis" xmlns:mstts="http://www.w3.org/2001/mstts" xml:lang="'+voice.slice(0,5)+'"><voice name="'+voice+'"><mstts:viseme type="FacialExpression"/>',body="",back=[];
  for(var i=0;i<text.length;i++){var c=text[i],e=c==="&"?"&amp;":c==="<"?"&lt;":c===">"?"&gt;":c;body+=e;for(var j=0;j<e.length;j++)back.push(i)}return{ssml:head+body+"</voice></speak>",at:head.length,back:back}}
function lvAzure(text,s){var k=window.LABKEYS;return lvSdk().then(function(SDK){return new Promise(function(res,rej){
    var voice=s.voice,cfg=SDK.SpeechConfig.fromSubscription(k.azure,k.azureRegion);cfg.speechSynthesisVoiceName=voice;
    cfg.speechSynthesisOutputFormat=SDK.SpeechSynthesisOutputFormat.Audio24Khz48KBitRateMonoMp3;
    var syn=new SDK.SpeechSynthesizer(cfg,null),chunks=[],bounds=[],sm=lvSsml(text,voice),ids=0;
    syn.visemeReceived=function(x,e){ids++;if(e.animation)try{chunks.push(JSON.parse(e.animation))}catch(y){}};
    syn.wordBoundary=function(x,e){var o=e.textOffset-sm.at;if(o>=0&&o<sm.back.length)bounds.push({t:e.audioOffset/1e7,d:(e.duration||0)/1e7,o:sm.back[o]})};
    syn.speakSsmlAsync(sm.ssml,function(r){try{syn.close()}catch(x){}if(r.reason!==SDK.ResultReason.SynthesizingAudioCompleted){rej(new Error("Azure: "+(r.errorDetails||"no audio")));return}
      var ws=lvWords(text),times=[];bounds.forEach(function(b){for(var n=0;n<ws.length;n++)if(b.o>=ws[n].i&&b.o<ws[n].i+ws[n].w.length){if(!times[n])times[n]=[b.t,b.t+Math.max(.05,b.d)];break}});
      chunks.sort(function(a,b){return a.FrameIndex-b.FrameIndex});var f=[];chunks.forEach(function(c){(c.BlendShapes||[]).forEach(function(b){f.push(mouthOfBlend(b))})});
      res({audio:r.audioData,words:lvFill(times,ws.length),vis:[],mouth:f.length?{fps:60,f:f}:null,shapes:f.length||ids,from:f.length?"Azure's facial curves":"Azure's visemes"})},
      function(e){try{syn.close()}catch(x){}rej(new Error("Azure: "+e))})})})}

/* ----- the live line plays as a recorded line, from its word; paused while its audio was being made, it waits for Resume ----- */
function lvPlay(l,r,from){var text=l.text,onWord=l.onWord,onEnd=l.onEnd,held=LV.held;stopSpeech();G.words=lvWords(text);G.recWords=r.words;G.visTrack=r.vis;
  G.hl={k:-1,at:0,p:0,cpm:0,ended:false,last:0,seen:true,start:performance.now(),target:G.hl&&G.hl.target};G.noVoice=false;
  var url=URL.createObjectURL(new Blob([r.audio],{type:"audio/mpeg"})),a=new Audio(url),vi=-1;a.muted=!!P.guide.mute;a.playbackRate=guideSpeed();G.rate=a.playbackRate;
  if(from>0&&r.words[from]){try{a.currentTime=r.words[from][0]}catch(e){}G.hl.k=from-1}
  G.recAudio=a;G.utter={recorded:true,live:true};G.lastWordAt=performance.now();musicDuck(true);
  var rest=function(){if(ph.querySelector(".mascot"))azMouth(restShape(azMood()))};
  var fin=function(){if(G.recAudio!==a)return;G.recAudio=null;G.utter=null;G.recWords=null;G.visTrack=null;musicDuck(false);if(G.hl)G.hl.ended=true;URL.revokeObjectURL(url);rest();onEnd()};
  a.addEventListener("ended",fin);a.addEventListener("error",function(){if(G.recAudio!==a)return;G.recAudio=null;G.utter=null;G.recWords=null;G.visTrack=null;LV.last={provider:LV.last&&LV.last.provider,err:"the audio did not play"};rest();lvHandOn()});
  var tick=function(){if(G.recAudio!==a)return;var t=a.currentTime,w=G.recWords,k=-1;for(var j=0;j<w.length;j++){if(w[j][0]<=t+.02)k=j;else break}
    if(k>=0&&k!==G.hl.k){/* every word passed since the last frame, in order (a slow frame never skips one) */for(var q=G.hl.k>=0&&G.hl.k<k?G.hl.k+1:k;q<k;q++)onWord(q);onWord(k);G.lastWordAt=performance.now()}if(k>=0&&G.hl)G.hl.at=performance.now()-(t-w[k][0])*1000/(a.playbackRate||1);if(!a.paused)G.lastWordAt=performance.now();
    if(mouthHeld(a)){if(vi!==-2){vi=-2;rest()}}else{var v=G.visTrack||[],n=Math.max(-1,vi);while(n+1<v.length&&v[n+1].t<=t)n++;if(n!==vi){vi=n;if(ph.querySelector(".mascot")&&n>=0)azMouth(v[n].s)}}
    requestAnimationFrame(tick)};
  if(!held){var p=a.play();if(p&&p.catch)p.catch(function(){if(G.recAudio===a){a.muted=true;a.play().catch(function(){})}})}requestAnimationFrame(tick);emit("lvPlay.after",text,r)}
/* while the voice's own shapes move the mouth, the letters-per-word mouth stands down (the word light goes on) */
on("markWord.before",function(cx){if(G.visTrack){cx.lips=D.guide.lips;D.guide.lips=false}});on("markWord.done",function(cx){if("lips" in cx)D.guide.lips=cx.lips});
on("stopSpeech.before",function(){G.lvSeq=(G.lvSeq||0)+1;G.visTrack=null;LV.wait=false;LV.held=false});
/* a live line that fails hands its line on to the next source, and says why */
function lvHandOn(){var l=LV.last||{},n=LIVE_NAME[l.provider]||"The live voice";voiceNext("live",{not:n+" failed ("+(l.err||"no audio")+")",short:n+" failed"})}
/* the last few renders kept, so a line said again from a word (Back to the game, a beat resumed) is not made twice */
function lvCached(s,text){var key=s.provider+"|"+s.voice+"|"+text;for(var i=0;i<LV.cache.length;i++)if(LV.cache[i].key===key)return LV.cache[i].r;return null}
function lvKeep(s,text,r){LV.cache.unshift({key:s.provider+"|"+s.voice+"|"+text,r:r});LV.cache.length=Math.min(LV.cache.length,4)}
/* the source say.live: a line the recorded set lacks, or an answer first (the resolver's order); s is the resolver's live entry */
function lvSay(l,s){var text=l.text;if(!text)return;var c=lvCached(s,text);if(c){LV.last={provider:s.provider,answer:l.kind==="answer",ms:0,shapes:c.shapes||c.vis.length,words:c.words.length,from:c.from,kept:true};lvPlay(l,c,l.from);return{speaks:LIVE_NAME[s.provider]}}
  var t0=performance.now(),my=G.lvSeq=(G.lvSeq||0)+1;LV.wait=true;LV.held=false;
  (s.provider==="azure"?lvAzure(text,s):lvEleven(text,s)).then(function(r){if(G.lvSeq!==my)return;LV.wait=false;lvKeep(s,text,r);LV.last={provider:s.provider,answer:l.kind==="answer",ms:Math.round(performance.now()-t0),shapes:r.shapes||r.vis.length,words:r.words.length,from:r.from};
      if(G.seekOnPlay!=null){var k=G.seekOnPlay;G.seekOnPlay=null;lvPlay(l,r,k)}else lvPlay(l,r,l.from);emit("lvStatus")})
    .catch(function(e){if(G.lvSeq!==my)return;LV.wait=false;LV.last={provider:s.provider,answer:l.kind==="answer",err:String(e&&e.message||e)};console.warn("live voice",e);emit("lvStatus");lvHandOn()});return{speaks:LIVE_NAME[s.provider]}}
on("say.live",lvSay);
on("say.before",function(){G.seekOnPlay=null});
/* the controls while the audio is being made: it comes paused (held), muted, or seeks to its word when it arrives */
on("voicePause.live",function(){if(LV.wait){LV.held=true;return true}});
on("voiceResume.live",function(){if(LV.wait){LV.held=false;return true}});
on("voiceSeek.live",function(k){if(LV.wait){G.seekOnPlay=k;return true}});
on("voiceMute.live",function(){if(LV.wait)return true});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("voice.failed",{cls:"notice",priority:15,pace:"own",name:"The live voice failed and was handed on",node:"7.1",unity:"VoiceService"});
