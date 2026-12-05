/* The sound walk (round P10.8, calls 115, 170; study _4.5 E5, _4.4 §3.6; the shares: world/zone-plan.js walkWeights).
   - As the visitor walks along the wall, each section's period sound (Places › 3.2 Zones › a section › Its sound: D.wall.zones[].sound)
     crossfades by where they stand (visitorAlongWall(): the camera's place on the wall), an equal-power crossfade over SOUND_WALK.fade_m
     around each section's edge, every sound looped.
   - Under Azu's voice: the guide's mix (Guide › Narration › Under the voice, as the music and a scene's sounds are ducked: wall-scene.js
     wsSndDuck); low at the motion level Calm (SCENE_CALM_SOUND); silent when the tour is muted or the visitor's Sounds is Off
     (Settings › Sound and motion), and while a scene takes the wall or a moment plays (their own sounds play).
   - Captions describe it: with the visitor's captions on (Settings › The guide), the section's caption ("[church bells]") shows while its
     sound plays, the one heard most.
   - A sound not made yet is a job card (Library › 5.7 › Jobs, one each: an ElevenLabs Sound Effects v3 loop, never rendered here: no paid
     media); its section stays silent until its take is approved.
   Unity: an AudioSource per section on the wall root (spatialBlend 1, looped, Steam Audio), its volume the share of the visitor's place
   along the wall (SoundWalkRule, plain C#), on the wall's AudioMixer group under the guide's snapshot; the caption a UI Toolkit label. */
var SOUND_WALK={fade_m:1.2,fade_max:0.6,tick_ms:150,ramp_s:0.25};
/* the sounds still to make: each a job card's prompt (study _4.4 §3.6: ambient beds per region) */
var SW_JOBS={river:{name:"The river and the gulls",prompt:"A calm river lapping at a stone quay with distant seagulls, Lisbon in 1700, wooden boats creaking, no voices, no music, seamless loop"},
  market:{name:"The market",prompt:"A busy eighteenth-century street market, the murmur of a crowd, a cart's wheels on cobbles, a distant vendor's call, no clear words, no music, seamless loop"}};
var SW={src:{},now:null,nowAt:{},lastNow:null};
/* round Time 80 % (_4.8 S1): the beds follow the wall's time, from the existing beds only. A bed's When on the Day axis (its at: always, by
   day, at night; the market by day); the day's loudness (a fixed rule: the dawn's birds and gulls a little lower, the night quiet), blended
   between two stops; while a highlight's zoom holds the city still (the quake's silence) every bed is silent. Unity: SectionAudio's
   TimeTag and the mixer's snapshot by the Day axis */
var SW_DAY={dawn:0.7,morning:1,dusk:0.85,night:0.4},SW_AT={always:null,day:{axis:"day",stops:["dawn","morning","dusk"]},night:{axis:"day",stops:["dusk","night"]}};
function swDayGain(){var A=typeof axisOf==="function"?axisOf("day"):null;if(!A)return 1;var t=timeAt(A,timeState().day),ga=SW_DAY[t.a],gb=SW_DAY[t.b];return Math.round(((ga==null?1:ga)*(1-t.k)+(gb==null?1:gb)*t.k)*1000)/1000}
function swFits(sn){var w=SW_AT[sn&&sn.at||"always"];return!w||whenFits(w)}
/* (Time, part 2, S1) the year's sounds: on a date the wall marks (Test › Today is in the Lab, the phone's date in the app) a bed over the
   whole wall under the sections' beds: Saint Anthony's night (13 June, distant fireworks) and Christmas (bells). Library sounds only
   (CC0, public domain). Its volume follows the day's loudness, Calm and the guide's voice as the beds do; silent where the walk is.
   Places › The wall › Time › The day › The year's sounds. Unity: SectionAudio's date bed, a TimeTag of kind Date */
D.wall.dateSounds=D.wall.dateSounds||[{md:"06-13",name:T("Saint Anthony's night","Noite de Santo António"),clip:"media:sfx_june13_fireworks",vol:35,cap:T("[distant fireworks]","[fogo de artifício ao longe]")},
  {md:"12-25",name:T("Christmas","Natal"),clip:"media:sfx_christmas_bells",vol:35,cap:T("[Christmas bells]","[sinos de Natal]")}];
function swDateSound(){var md=(LAB.gdToday||gdTodayISO()).slice(5,10);return(D.wall.dateSounds||[]).filter(function(x){return x.md===md&&x.clip})[0]||null}
/* (80 → 100 % · The map, part 2, S1) the day's beds: at a stop of the Day axis, a bed over the whole wall under the sections' beds: dawn
   birds at dawn (the ocean dawn chorus; the plain one its second take, a pick of the row), the night watchman at night, composed: the
   crickets' loop and, now and then, his steps and then his hand bell (now: the one-shots in order). Each its share of the wall's time of
   day (as the Day axis blends two stops), under the day's loudness, Calm and the guide's voice as every bed. Library sounds only (CC0).
   Places › The wall › Time › The day › The day's beds. Unity: SectionAudio's day bed (a TimeTag of kind Day) and its one-shots */
D.wall.daySounds=D.wall.daySounds||[{stop:"dawn",name:T("Dawn birds","Pássaros da madrugada"),clip:"media:sfx_dawn_chorus_ocean",vol:45,cap:T("[dawn birds by the river]","[pássaros da madrugada junto ao rio]"),now:[]},
  {stop:"night",name:T("The night watchman","O guarda-noturno"),clip:"media:sfx_night_crickets",vol:40,cap:T("[crickets; a watchman's steps and his bell]","[grilos; os passos do guarda-noturno e a sua sineta]"),now:["media:sfx_watch_steps","media:sfx_hand_bell"]}];
/* the fixed rule of the now and then: the first after first_s at that stop, then every every_s (a random pick between the two), each
   one-shot gap_s after the one before it, a little over the bed (over) */
var SW_NOW={first_s:6,every_s:[40,75],gap_s:3,over:1.4};
/* a day bed's share of the wall's time of day now (0..1: the stop's own weight between the two stops the dial stands between) */
function swDayShare(stop){var A=typeof axisOf==="function"?axisOf("day"):null;if(!A||!stop)return 0;var t=timeAt(A,timeState().day);return Math.round(((t.a===stop?1-t.k:0)+(t.b===stop?t.k:0))*1000)/1000}
/* a one-shot over the bed (not looped), at a gain; its buffer as the beds' (decoded once) */
function swOneShot(clip,g){var b=wsSndLoad(clip);if(!b)return false;try{var src=actx.createBufferSource(),gn=actx.createGain();src.buffer=b;gn.gain.value=Math.min(1,g);src.connect(gn);gn.connect(actx.destination);src.start();return true}catch(e){return false}}
/* the now and then of a day bed playing at gain g (SW.nowAt: when the next is due; SW.lastNow: what played, for the scenes and tests) */
function swNowTick(id,b,g){var now=performance.now(),at=SW.nowAt[id];if(at==null){SW.nowAt[id]=now+SW_NOW.first_s*1000;return}if(now<at)return;var R=SW_NOW.every_s;SW.nowAt[id]=now+(R[0]+Math.random()*(R[1]-R[0]))*1000;
  (b.now||[]).forEach(function(c,i){setTimeout(function(){if(SW.src[id])swOneShot(c,g*SW_NOW.over)},i*SW_NOW.gap_s*1000)});SW.lastNow={id:id,clips:(b.now||[]).slice(),t:now};emit("sw.now",id)}
/* the sections and their sounds, with their edges (wall units) */
function swSections(){return wallSections().map(function(s){return{id:s.id,x0:s.x0,x1:s.x1,z:s.z,snd:s.z.sound||{clip:"",vol:0,cap:T("","")}}})}
/* the fade's width in the wall's units: fade_m, but never more than SOUND_WALK.fade_max of the narrowest section (each keeps its middle) */
function swFadeU(secs){var w=rtWall(),f=SOUND_WALK.fade_m/Math.max(0.1,w.lengthM)*D.wall.plane.w,n=Math.min.apply(null,(secs||[]).map(function(s){return s.x1-s.x0}).concat([D.wall.plane.w]));return Math.min(f,n*SOUND_WALK.fade_max)}
/* why the walk is silent now ("" when it plays) */
function swSilent(){if(LAB.wall!=="lisbon"||ui.view!=="main")return"not on the wall";var a=visitorAlongWall();if(a==null)return"no camera: the rest view";
  var w=wsSndSilent();if(w)return w;if(P.vis.ambience===false)return"the visitor's Sound of the place is Off (Settings › Sound and motion)";if(G.scene&&(G.scene.phase==="play"||G.scene.phase==="lines"))return"a scene or a moment plays";
  var zn=typeof zoomNow==="function"?zoomNow():null;if(zn&&zn.stop.life!=="on")return"the zoom's quiet (the quake's silence)";return""}
/* every tick: the shares where the visitor stands, each section's source and its gain (ducked under Azu, low at Calm), the caption */
function swTick(){var why=swSilent(),secs=swSections(),a=visitorAlongWall(),x=a==null?null:a*D.wall.plane.w,W=x==null?{}:walkWeights(secs,x,swFadeU(secs)),
    calm=motionNow().calm,duck=wsSndDuck(),now={x:x==null?null:Math.round(x),at:a==null?null:Math.round(a*rtWall().lengthM*10)/10,w:W,g:{},playing:[],why:why,cap:"",sec:""};
  var top=null;secs.forEach(function(s){var sn=s.snd,w=W[s.id]||0,g=why||!sn.clip||!swFits(sn)?0:walkGain(w)*Math.max(0,Math.min(100,+sn.vol||0))/100*swRecGain(sn.clip)*(calm?SCENE_CALM_SOUND:1)*duck*swDayGain();
    now.g[s.id]=Math.round(g*1000)/1000;if(w>((top&&W[top.id])||0))top=s;
    var SN=SW.src[s.id];if(g<=0.001){if(SN)swStop(s.id);return}
    if(!SN||SN.clip!==sn.clip){if(SN)swStop(s.id);SN=swStart(s.id,sn.clip);if(!SN)return}
    try{SN.gn.gain.setTargetAtTime(g,actx.currentTime,SOUND_WALK.ramp_s)}catch(e){}now.playing.push(s.id)});
  // the date's bed over the whole wall (no share of the walk: it is the city's day)
  var ds=swDateSound(),dg=ds&&!why?Math.max(0,Math.min(100,+ds.vol||0))/100*swRecGain(ds.clip)*(calm?SCENE_CALM_SOUND:1)*duck*swDayGain():0,DS=SW.src.date;now.g.date=Math.round(dg*1000)/1000;now.date=ds?ds.md:"";
  if(dg<=0.001){if(DS)swStop("date")}else{if(!DS||DS.clip!==ds.clip){if(DS)swStop("date");DS=swStart("date",ds.clip)}if(DS){try{DS.gn.gain.setTargetAtTime(dg,actx.currentTime,SOUND_WALK.ramp_s)}catch(e){}now.playing.push("date")}}
  // (S1) the day's beds over the whole wall, each its share of the time of day; the night's now and then over its loop
  var dayCap="";(D.wall.daySounds||[]).forEach(function(b,i){var id="day"+i,sh=swDayShare(b.stop),g=b.clip&&!why&&sh>0?sh*Math.max(0,Math.min(100,+b.vol||0))/100*swRecGain(b.clip)*(calm?SCENE_CALM_SOUND:1)*duck*swDayGain():0,BS=SW.src[id];now.g[id]=Math.round(g*1000)/1000;
    if(g<=0.001){if(BS)swStop(id);SW.nowAt[id]=null;return}if(!BS||BS.clip!==b.clip){if(BS)swStop(id);BS=swStart(id,b.clip)}if(!BS)return;try{BS.gn.gain.setTargetAtTime(g,actx.currentTime,SOUND_WALK.ramp_s)}catch(e){}now.playing.push(id);if(sh>=0.5&&!dayCap)dayCap=L(b.cap);
    if((b.now||[]).length&&sh>=0.5)swNowTick(id,b,g)});
  // the caption: the section's (else the date's), with the day's bed after it (the time of day is part of what is heard)
  now.sec=top?top.id:"";var cap=guideSetting("captions")?[top&&now.playing.indexOf(top.id)>=0?L(top.snd.cap):now.playing.indexOf("date")>=0?L(ds.cap):"",dayCap].filter(Boolean).join(" "):"";now.cap=cap;SW.now=now;swCaption(cap)}
/* a record's own gain (its format.gain_db: a quiet bed lifted to a bed's level, H6's +20 dB and +12 dB), as a factor */
function swRecGain(clip){var r=mediaRec(clip),db=r&&r.format?+r.format.gain_db||0:0;return Math.pow(10,db/20)}
/* a section's loop started (its file decoded once: wall-scene.js wsSndLoad); null while it loads */
function swStart(id,clip){var b=wsSndLoad(clip);if(!b)return null;try{if(actx.state==="suspended")actx.resume();var src=actx.createBufferSource(),gn=actx.createGain();src.buffer=b;src.loop=true;gn.gain.value=0;src.connect(gn);gn.connect(actx.destination);src.start();
  return SW.src[id]={src:src,gn:gn,clip:clip}}catch(e){return null}}
function swStop(id){var SN=SW.src[id];if(!SN)return;try{SN.gn.gain.setTargetAtTime(0,actx.currentTime,0.1);SN.src.stop(actx.currentTime+0.5)}catch(e){}delete SW.src[id]}
setInterval(swTick,SOUND_WALK.tick_ms);
/* the caption on the phone (the captions' place: under the top band, at the left) */
function swCaption(t){var e=ph.querySelector(".sw-cap");if(!t){if(e)e.remove();return}if(!e){e=document.createElement("div");e.className="sw-cap";e.setAttribute("aria-live","polite");ph.appendChild(e)}
  if(e.textContent!==t)e.textContent=t;e.style.top=(worldBand().y0+parseFloat(themeVar("--ts-touch-target")||48))+"px"}
/* the visitor's Sounds switch (Settings › Sound and motion) shows while the wall's sections have sounds: the walk can be turned off */
on("settings.sounds",function(v){return v||swSections().some(function(s){return!!s.snd.clip})});
/* what the walk does now (the tests, the console, the Editor's line) */
function soundWalkNow(){return SW.now}

/* ----- the job cards for the sounds still to make (Library › 5.7 › Jobs): one per job, never twice ----- */
function swJobs(){var used={};swSections().forEach(function(s){if(s.snd.job&&!s.snd.clip)used[s.snd.job]=1});
  Object.keys(used).forEach(function(k){var J=SW_JOBS[k],id="walk_"+k;if(!J||D.authoring.jobs.some(function(j){return j.use===id}))return;
    D.authoring.jobs.push({id:"job_"+id,kind:"bed",record:{kind:"sound",role:"bed"},home:"_wall",use:id,crop:null,input:{record:"",name:"",rights:"own"},source:"generate",
      generator:{id:"eleven_sfx3",provider:"elevenlabs",model:"eleven_text_to_sound_v3",version:"3"},format:{s:20,loop:true},takes:3,prompt:J.prompt,negatives:"no voices, no music",twin:"",
      quote:{usd:0,credits:mediaPriceRow("eleven_sfx3").credits*20*3,line:"3 takes of a 20 s loop: "+(mediaPriceRow("eleven_sfx3").credits*60)+" credits (ElevenLabs Sound Effects v3, "+mediaPriceRow("eleven_sfx3").credits+" a second)",prices_checked:mediaPriceRow("eleven_sfx3").checked||MEDIA_PRICES.checked},when:mkToday(),state:"written",
      returns:"a result JSON: {job, takes: [{file, qa: {length_s, size_mb}}]} with the files beside the Lab; the take approved becomes the section's sound"})})}
swJobs();

/* ----- the Editor: Places › 3.2 Zones › a section › Its sound (in place, through zones.js's zone.rows) ----- */
on("zone.rows",function(h,z,P){if(z.kind!=="section")return h;var sn=z.sound||{},job=sn.job&&!sn.clip?D.authoring.jobs.filter(function(j){return j.use==="walk_"+sn.job})[0]:null;
  return h+row("Its sound",psel(P+".sound.clip",[["","None (silent)"]].concat(D.media.filter(function(r){return r.kind==="sound"}).map(function(r){return["media:"+r.id,r.name]}))),"The section's period sound in the sound walk (E5): looped while the visitor stands here, crossfading with the next section's over "+SOUND_WALK.fade_m+" m round their edge, under Azu's voice (ducked as the music), low at Calm, silent when the visitor's Sounds is Off. A file is a Library record (Library › All media).")+
    (job?rowRo("Its recording",job.id+" · "+SW_JOBS[sn.job].name+" · "+job.state+" (Library › 5.7 › Jobs)","Not made yet: its job card waits for the Architect's runner (ElevenLabs Sound Effects v3, a 20 s loop); the section is silent until a take is approved and picked here."):"")+
    row("Its volume",pslider(P+".sound.vol",0,100,5),"Its loudness at the section's middle (%).",true)+
    row("When",pseg(P+".sound.at",["always","day","night"],["Always","By day","At night"]),"Its When on the wall's Day axis (the time control's dial): Always, By day (dawn to dusk: the market) or At night (dusk and night). The day sets the beds' loudness too (the night quiet), and a highlight's zoom silences them (the quake's silence).",true)+
    row("Its caption",kWords(sn.cap,function(l){return'aria-label="'+esc("The sound's caption ("+langNameEn(l)+")")+'"'}),"What the captions say while it plays (the visitor's captions on: Settings › The guide), in brackets: \"[church bells]\".",true)+
    rowRo("Now",swNowLine(z.id),"Where the preview phone stands, this section's share of the walk and its gain (the walk's rule: a fixed rule, SoundWalkRule PROPOSED).",true)});
function swNowLine(id){var n=SW.now;if(!n)return"the phone is not on the wall";if(n.why)return"silent: "+n.why;return"share "+Math.round((n.w[id]||0)*100)+" %, gain "+Math.round((n.g[id]||0)*100)+" %"+(n.cap&&n.sec===id?", the caption shows "+n.cap:"")}
/* each row's demo: the phone on the wall at the section's middle (its sound heard, its caption with the captions on) */
rowDemos(function(key){var m=/^D\.wall\.zones\.(\d+)\.sound\./.exec(key);if(m)return{wall:true,wait:0,act:function(){var z=D.wall.zones[+m[1]],s=z&&wallSections().filter(function(x){return x.id===z.id})[0];if(s&&typeof mainLookAt==="function"){mainLookAt((s.x0+s.x1)/2/D.wall.plane.w,0.5);renderPhone(false)}},ring:".sw-cap|.mainc"}});
