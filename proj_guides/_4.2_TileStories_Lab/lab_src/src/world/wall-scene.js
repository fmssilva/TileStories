/* A scene on the wall, and the earthquake v1 (rounds P9.1-P9.2, calls 111 and 113; study _4.3 §4 d D0-D3; the rules: world/wall-moments.js).
   The scene frame, the same for every scene (a Timeline in Unity, never an earthquake special):
   - Offered, never forced: picked by its step's On the wall row (world/step-onwall.js), after the step's line Azu says the one-line
     notice and asks with the length ("Shall I show you? About 40 seconds."), the balloon carrying Show me / Just tell me. It is a
     Request with a choice on the insistence ladder's times (mascot/attention.js attnPlan: Ask, Remind; at I'll show you's time it goes
     gently on without the scene: a choice is never made for the visitor).
   - Show me: the scene takes the wall (Wall Life suspended: LIFE.suspend; the spotlight lifts for a whole-wall scene, stays for a
     region), the balloon a Bead, the Reconstruction label (its record's How we know) and Skip at the top, the music ducked; it counts its
     cost alone in the wall's budget. It goes on lowered (the rest view draws the same layers) and can be skipped; the rebuilding line
     always follows, skipped or not.
   - The Solemn mood while it is offered and plays (mascot/face.js asks azMood.answer: serious; the guidance asks solemn.now: no fun).
   - Haptics: a pulse a beat of the rumble (phone/feedback.js's event "rumble": the phone's haptics setting and the visitor's Vibration;
     the Lab shows the phone's haptic ring); none in Calm's stills, none under Reduce Motion unless chosen. Sound: the guide's mix (the
     music ducked) and the scene's own sounds, each at its part from where it happens (below, "the scene's sounds").
   The earthquake's parts, drawn on the wall's canvas under the places (world/world.js world.drawUnder), each where it happens:
   - the rumble: the wall's own picture (its repaint copy) shaken a few mm, decaying, its edges feathered (never the camera); dust
     falling from the rooflines (Expert);
   - the cracks: hairlines (1-2 px at phone size) with a light edge, spreading out from the palace along the tile grid (14 cm tiles);
     the asset maker's crack reveal (hero/H2c/) when its record is approved, the code twin else (round P9.4);
   - the fall: the palace's roofline (its Roofline part) dropping behind its cover patch (a repaint of the gap from the wall above it),
     a dust cloud; Fun: tiles falling from the roofline like cards;
   - the river (the wall's River part): the water draws back from the quay, then rises over it, its ripples scrolling (Expert);
   - the fire: a slow glow over the city's rooflines at 1.5 Hz (Expert only, never Fun; under 3 flashes a second);
   - the quiet: the wall in ash grey, its one line in the balloon; then the rebuilding line, the colour back (Fun: the gaiola's place,
     a labelled placeholder until its model).
   Calm: four or five stills cross-faded (before, the cracks and the fall, the river where it plays, ash grey, rebuilt), the sound low;
   Reduce Motion: the stills with cuts or 0.2 s fades, the sound kept. Scope: the whole wall, or the place's region (tier 0-1 phones, a
   Quick visit: wall-moments.js scenePlan), without the water and fire layers. While it plays the model standing on the wall steps aside.
   Unity: WallScene (a PlayableDirector Timeline in the wall's World Content prefab: a repaint track, a crack mask's progress on the tile
   grid in Shader Graph, a Particle System for the dust, the roofline a repaint quad dropping behind its cover patch (a wall-projection
   material), hinged pieces for the falling tiles, the river a mesh sheet over the River region with a scrolling normal map, the fire an
   emissive overlay at 1.5 Hz, a desaturate track, a haptics track through the platform's haptics, Audio tracks of 3D AudioSources), WallSceneRunner (the offer through RequestRunner, Skip, the rest view, the suspend of the EffectDirector). */

/* Lab only: the phone's device tier (Unity's DeviceTier: 0-1 low, 2 mid, 3 high), set by the console's scenes and the tests */
LAB.deviceTier=2;
["ws_quake_notice","ws_quake_offer","ws_quake_quiet","ws_quake_rebuild","ws_offer_remind","ws_offer_on","ws_show_me","ws_just_tell"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
G.scene=null;G.sceneLast=null;
function wsCtx(){var m=motionNow(),sc=(D.wall.scenes||[])[0]||{};return{aud:audienceNow(),len:lengthNow(),reduce:!!m.reduce,calm:!!m.calm,tier:LAB.deviceTier,ageMin:audienceNow()==="fun"?7:12,
  haptics:!!D.app.cues.haptics&&P.vis.vibration!==false,rmHaptics:false,fade_s:D.app.motion.reduced==="cut"?0:(motionMs("fade")||200)/1000,cross_s:+sc.cross_s||1.5}}
/* the scene's plan for a visitor: the earthquake's own (scenePlan), with its acts when it has them (world/time-plan.js actsPlan, round P10.9) */
function wsPlan(sc,ctx){ctx=ctx||wsCtx();var p=scenePlan(sc,ctx);return sc.acts&&typeof actsPlan==="function"?actsPlan(sc,p,ctx):p}
function wsOn(){return!!G.scene}
function wsPlaying(){return!!G.scene&&(G.scene.phase==="play"||G.scene.phase==="lines")}
/* the scene's words in the visitor's language and audience; the offer with its length */
function wsWord(sc,k){return TXT(sc.words[k])}
function wsOfferLine(sc,plan){return fmt(TXT(sc.words.offer),plan.len_s)}
function wsLog(s,ev,why){s.log.push({ev:ev,why:why||"",t:Math.round((performance.now()-s.born)/100)/10});emit("scene.event",ev,why)}

/* ----- the offer: a Request with a choice -----
   Round P10.8 (_4.5 E2, E4 b): every moment of Experiences › 6.3 plays in this frame too (sc.kind "show" | "dusk", world/wall-show.js):
   o {plan (its own plan: world/moment-plan.js), then (called at its end instead of the tour going on: the route's finale), why}; a moment
   has no notice and no quiet line, says its end line (sc.words.end) and does not take the wall (its own parts play: LIFE.show) */
function wsNew(sc,st,plan,o){return{sc:sc,st:st,i:G.i,run:G.run,plan:plan,phase:"offer",born:performance.now(),clock:0,speed:1,choice:"",log:[],pulses:0,said:{},rung:"ask",saying:false,lastTouch:-1e9,snd:[],then:o&&o.then||null,why:o&&o.why||"",started:!!(o&&o.started)}}
function sceneOffer(sc,st,o){var plan=o&&o.plan||wsPlan(sc);if(plan.offer===false){G.sceneLast={id:sc.id,offered:false,why:plan.why,log:[]};return false}
  var s=G.scene=wsNew(sc,st,plan,o);
  (plan.sounds||[]).forEach(function(q){wsSndLoad(q.clip)});
  G.waiting=true;wsLog(s,"offer",plan.len_s+" s, "+plan.version+", "+plan.form+(plan.scope?", "+plan.scope:""));if(ui.wt){ui.wt.size="caption";ui.wt.home=null;ui.wt.key=""}
  // the notice, then the ask (after the step's own line has ended)
  setTimeout(function(){if(G.scene!==s)return;wsSay(s,(sc.words.notice?[wsWord(sc,"notice")]:[]).concat([o&&o.line||wsOfferLine(sc,plan)]),function(){s.at=performance.now()})},250);return true}
/* a moment the visitor started (the ✦ menu, Watch the wall, the Editor's Try): it plays at once, no offer (they chose it) */
function sceneShow(sc,plan,o){if(G.scene)sceneEnd("aborted");var s=G.scene=wsNew(sc,null,plan,Object.assign({},o,{started:true}));s.choice="show";wsLog(s,"show me",s.why||"the visitor's start");scenePlay();return true}
function wsSay(s,lines,then){var i=0;s.saying=true;(function nx(){if(G.scene!==s)return;if(i>=lines.length){s.saying=false;if(then)then();return}var t=lines[i++];s.said[t]=1;renderGuide(t);if(ui.wt)ui.wt.key="";say(t,function(k){markWord(k,null)},nx)})()}
/* the ladder's clock for the offer: it runs while nothing is said and the phone is quiet; Remind at its time, then at I'll show you's
   time the guide goes gently on without the scene */
setInterval(function(){var s=G.scene;if(!s||s.phase!=="offer"||!s.at||s.saying||G.paused)return;var now=performance.now();if(now-s.lastTouch<ATTN_QUIET_S*1000)return;
  s.clock+=(now-(s.tick||now))*s.speed;s.tick=now;var plan=attnPlan(attnLadder(),{life:guideLife()}),rem=plan.filter(function(u){return u.id==="remind"})[0],show=plan[plan.length-1];
  if(rem&&rem.plays&&s.rung==="ask"&&s.clock>=rem.at*1000){s.rung="remind";gesturePlay("remind",{arrive:true,why:"a scene's offer: Remind"});wsLog(s,"remind");wsSay(s,[TXT(s.sc.kind?"ws_offer_remind_m":"ws_offer_remind")])}
  else if(s.clock>=show.at*1000){wsLog(s,"gave up","no answer by "+show.at+" s: on without the scene");wsSay(s,[TXT("ws_offer_on")],function(){wsChoose("tell","no answer")})}},100);
ph.addEventListener("pointerdown",function(e){var s=G.scene;if(s&&s.phase==="offer"&&e.isTrusted&&!(e.target.closest&&e.target.closest("[data-ws]")))s.lastTouch=performance.now()},true);
/* the visitor's choice (a tap on a chip, or the ladder's gentle way on) */
/* (a tap while a line is still said cuts it: its end never comes, so the scene is free to speak again, round P10.9) */
function wsChoose(c,why){var s=G.scene;if(!s||s.phase!=="offer")return;s.choice=c;stopSpeech();s.saying=false;wsLog(s,c==="show"?"show me":"just tell me",why);if(c==="show"){scenePlay();return}
  // round P10.9 (call 174 c): a moment's Not now closes the offer (it has nothing to tell without its images; it stays in the ✦ menu)
  if(s.sc.kind){sceneEnd("not now");return}sceneEnd("just tell me")}

/* ----- the run ----- */
function scenePlay(){var s=G.scene;if(!s)return;s.phase="play";ph.classList.add("ws-playing");s.t=0;s.last=performance.now();if(!s.sc.kind)LIFE.suspend="the scene “"+s.sc.name+"”";if(ui.wt){ui.wt.size="bead";ui.wt.home=null;ui.wt.key=""}musicDuck(true);wsTop(true);wsLog(s,"play");s.sndPlan=(s.plan.sounds||[]).map(function(q){return Object.assign({},q)});
  emit("scene.play",s);requestAnimationFrame(wsFrame)}
function wsFrame(now){var s=G.scene;if(!s||s.phase==="offer"||s.phase==="slider")return;var dt=Math.min(0.25,(now-s.last)/1000)*s.speed;s.last=now;if(!G.paused&&!s.hold)s.t+=dt;var p=s.plan,t=s.t;
  // a pulse a beat of the rumble while the shake is felt
  if(s.phase==="play"&&p.haptics&&p.form!=="calm"){var sh=sceneShakeAt(p,t),beat=Math.floor(t/0.5);if(p.form==="reduced"?scenePartAt(p,t)==="rumble":sh.k>0.15){if(beat!==s.beat){s.beat=beat;s.pulses++;feedback("rumble")}}}
  wsSndTick(s);if(s.sc.kind){emit("scene.frame",s,t);if(G.scene!==s)return}
  // round P10.9: a scene with acts (world/wall-acts.js): each act's start (its line, the rebuilding at act 3), the slider after it
  if(p.acts){emit("scene.acts",s,t);if(G.scene!==s)return}
  var part=s.sc.kind?"":p.form==="full"?scenePartAt(p,t):(sceneStillAt(p,t)||{}).key;if(part&&part!==s.part){s.part=part;s.seen=(s.seen||[]).concat([part]);wsLog(s,"part",part)}
  // the quiet's line, said in the balloon
  if(s.phase==="play"&&s.sc.words.quiet&&t>=p.quietAt&&!s.quiet){s.quiet=true;if(ui.wt){ui.wt.size="caption";ui.wt.home=null;ui.wt.key=""}wsSay(s,[wsWord(s.sc,"quiet")])}
  // the end of its time: the rebuilding line, the colour back
  if(s.phase==="play"&&t>=p.len_s&&!s.saying)wsRebuild(s);
  worldKick();requestAnimationFrame(wsFrame)}
function wsRebuild(s){if(s.phase!=="play")return;s.phase="lines";if(s.rebuildAt==null)s.rebuildAt=s.t;wsLog(s,"rebuild");if(ui.wt){ui.wt.size="caption";ui.wt.home=null;ui.wt.key=""}
  var ch=(s.sndPlan||[]).filter(function(q){return q.t<0&&!q.done}).map(function(q){q.done=true;return wsSndPlay(s,q)}).some(function(r){return r.played});
  // a scene's rebuilding line (a scene with acts said it at act 3: none again); a moment's end line (none: it ends); then the scene's
  // control after it, if it has one (scene.after: world/wall-acts.js's time slider), else the end
  var endK=s.sc.words.rebuild?(s.rebuilt?"":"rebuild"):s.sc.words.end&&s.plan.endLine!==false?"end":"",fin=function(){if(firstAnswer("scene.after",s)===true)return;sceneEnd("its end")};if(!endK){fin();return}
  s.saying=true;setTimeout(function(){if(G.scene!==s)return;wsSay(s,[wsWord(s.sc,endK)],fin)},ch?WS_CHORD_LEAD_MS:0)}
/* the rebuilding begins inside the run (a scene with acts: act 3): its chord, then its line, the colour coming back; the run goes on */
function wsRebuildStart(s){if(s.rebuilt||s.phase!=="play")return;s.rebuilt=true;s.rebuildAt=s.t;wsLog(s,"rebuild","act 3");if(ui.wt){ui.wt.size="caption";ui.wt.home=null;ui.wt.key=""}
  var ch=(s.sndPlan||[]).filter(function(q){return q.t<0&&!q.done}).map(function(q){q.done=true;return wsSndPlay(s,q)}).some(function(r){return r.played});
  s.saying=true;setTimeout(function(){if(G.scene!==s)return;wsSay(s,[wsWord(s.sc,"rebuild")])},ch?WS_CHORD_LEAD_MS:0)}
/* the rebuilding's chord leads its line by a moment */
var WS_CHORD_LEAD_MS=900;
/* Skip: the visuals stop, the rebuilding line still follows (a loss is never left without it) */
function sceneSkip(){var s=G.scene;if(!s||s.phase!=="play")return;stopSpeech();wsSndStop();(s.sndPlan||[]).forEach(function(q){if(q.t>=0)q.done=true});s.saying=false;s.skipped=true;wsLog(s,"skip");s.t=Math.max(s.t,s.plan.len_s);wsRebuild(s)}
function sceneEnd(why){var s=G.scene;if(!s)return;G.scene=null;ph.classList.remove("ws-playing");LIFE.suspend="";musicDuck(false);wsTop(false);wsLog(s,"end",why);if(why==="aborted")wsSndStop();
  G.sceneLast={id:s.sc.id,kind:s.sc.kind||"scene",offered:!s.started,choice:s.choice,log:s.log,plan:s.plan,pulses:s.pulses,seen:s.seen||[],skipped:!!s.skipped,said:Object.keys(s.said),snd:s.snd,k:s.kSeen||{},fired:s.fired||[],crack:{rung:s.crackRung,file:s.crackFile||null,px:s.crackPx||null}};
  emit("scene.end",s,why);
  // the route's finale goes on with the route (its then), never with the tour's next step
  if(s.then){var f=s.then;s.then=null;if(why!=="aborted")setTimeout(f,0);worldKick();return}
  if(ui.wt){ui.wt.size=ui.wt.stage?balloonSizeFor(ui.wt.stage.stage,wtAsks(D.tour.guideSteps[G.i]),D.guide.wtSize):"caption";ui.wt.home=null;ui.wt.key=""}
  if(G.on&&G.i===s.i&&G.run===s.run&&why!=="aborted"){G.waiting=false;tourNextLater(700)}worldKick()}
on("runStep.before",function(){if(G.scene)sceneEnd("aborted")});
on("stopTour.before",function(){if(G.scene)sceneEnd("aborted")});
/* the step waits for the scene (its offer, its run, its lines) */
on("tourStep.hold",function(st){var s=G.scene;if(s&&s.st===st)return true});
/* the Solemn mood while a scene is offered or plays */
on("azMood.answer",function(){if(G.scene&&G.scene.sc.solemn)return"serious"});
on("solemn.now",function(){if(G.scene&&G.scene.sc.solemn)return true});
/* a whole-wall scene takes the wall: the told place's spotlight lifts while it plays (a region's stays) */
on("scene.takesWall",function(){return wsPlaying()&&G.scene.plan.scope==="wall"?true:undefined});

/* ----- the balloon's words and the top bar ----- */
on("wt.balloon",function(){var s=G.scene;if(!s)return;
  // the chips: Show me and Just tell me; a moment's own (ws.chips, world/show-watch.js: Not now, a show's two ways)
  if(s.phase==="offer")return(s.sc.words.notice?'<span class="ws-notice">'+esc(wsWord(s.sc,"notice"))+'</span>':"")+'<span class="ws-chips">'+(firstAnswer("ws.chips",s)||compHtml("chip",{label:TXT("ws_show_me"),attrs:' data-ws="show"'})+compHtml("chip",{label:TXT("ws_just_tell"),attrs:' data-ws="tell"'}))+'</span>';
  if(s.phase==="lines"&&s.plan.version==="fun"&&!s.sc.kind)return'<span class="ws-gaiola">'+uiIcon("landmark")+'<span>'+esc(TXT("ws_gaiola_ph"))+'</span></span>';return""});
function wsTop(on){var l=ph.querySelector(".wtour"),t=ph.querySelector(".ws-top");if(!on){if(t)t.remove();return}if(!l&&!G.scene.sc.kind)return;if(!t){t=document.createElement("div");t.className="ws-top"+(l?"":" ws-top--free");(l||ph).appendChild(t)}
  // the label: the scene's record's, or the act playing's (ws.topLabel: world/wall-acts.js); Skip while it plays
  var lab=firstAnswer("ws.topLabel",G.scene);t.innerHTML=(lab!=null?lab:G.scene.sc.record?compHtml("recon",{id:G.scene.sc.record}):"")+(G.scene.phase==="play"?compHtml("chip",{label:TXT("ws_skip"),attrs:' data-ws="skip"'}):"");t.style.top=worldBand().y0+"px"}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ws]");if(!t||!G.scene)return;e.stopPropagation();e.preventDefault();var k=t.dataset.ws;
  if(k==="show"||k==="tell"){feedback("tap");if(k==="show"){try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();if(actx.state==="suspended")actx.resume()}catch(x){}}wsChoose(k,"the visitor's tap")}else if(k==="skip"){feedback("tap");sceneSkip()}},true);

/* ----- the scene's sounds (call 113; Unity: the WallScene Timeline's Audio tracks, each a 3D AudioSource at its part's place on the wall,
   spatialBlend 1, on the wall's AudioMixer group: ducked under the guide's voice by the mixer's snapshot, as the music) -----
   Each sound of the plan plays once at its time from where it happens (the Lab: a StereoPanner from the place's x on the screen, followed
   as the phone turns), under the guide's mix: the music ducked while the scene plays, the sound ducked under Azu's words (the music's
   Under the voice share: Guide › Narration), never over them. Calm keeps it low (the plan's volume); Reduce Motion keeps it; the
   tour's mute and the visitor's Sounds (Settings › Sound and motion) silence it, and the log says so. The files: the Library's sound
   records (core/media.js), loaded from sfx/ beside the page (sfx/sounds.js's folder: the published layout and tools/serve.py's) */
window.SFXBASE=window.SFXBASE||"";
scriptFirst(["sfx/sounds.js","../sfx/sounds.js"]);
var WS_SND={buf:{},live:[]};
function wsSndUrl(ref){var f=mediaSrc(ref);if(f&&!/^sfx\//.test(f))return f;return f&&window.SFXBASE?window.SFXBASE+f.replace(/^sfx\//,""):""}
/* a sound's file decoded once (Web Audio); null until it is */
function wsSndLoad(ref){if(WS_SND.buf[ref]!==undefined)return WS_SND.buf[ref];var u=wsSndUrl(ref);if(!u)return null;WS_SND.buf[ref]=null;
  try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();fetch(u).then(function(r){return r.arrayBuffer()}).then(function(a){return actx.decodeAudioData(a)}).then(function(b){WS_SND.buf[ref]=b}).catch(function(){WS_SND.buf[ref]=false})}catch(e){WS_SND.buf[ref]=false}return null}
/* why the scene's sounds are silent now ("" when they play) */
function wsSndSilent(){return P.guide.mute?"the tour is muted":P.vis.sounds===false?"the visitor's Sounds is Off (Settings › Sound and motion)":""}
/* where a sound comes from on the screen: the place's named part ("roofline"), the place itself ("palace"), or the wall's middle */
function wsSndPan(s,from){if(from==="wall")return 0;var p=placeById(s.sc.place);if(!p)return 0;var q=(p.world.parts||[]).filter(function(x){return x.key===from||x.role===from})[0],at=q?q.at:p.pos,P=worldToScreen(at.x,at.y),W=ph.offsetWidth;
  return Math.max(-1,Math.min(1,(P.x-W/2)/(W/2)*0.8))}
/* the share it plays at now: ducked under Azu's words */
/* a scene's sounds under the voice: the mix's one ducking rule (phone/feedback.js mixGain) */
function wsSndDuck(){return mixGain("scene")}
function wsSndPlay(s,q){var why=wsSndSilent(),rec={key:q.key,clip:q.clip,t:Math.round(s.t*10)/10,vol:q.vol,played:false,why:why};s.snd.push(rec);if(why)return rec;
  var b=wsSndLoad(q.clip);if(!b){rec.why=b===false?"its file did not load ("+mediaSrc(q.clip)+")":"its file is still loading";return rec}
  try{if(actx.state==="suspended")actx.resume();var src=actx.createBufferSource(),pn=actx.createStereoPanner(),gn=actx.createGain();src.buffer=b;pn.pan.value=wsSndPan(s,q.from);gn.gain.value=q.vol*wsSndDuck();
    src.connect(pn);pn.connect(gn);gn.connect(actx.destination);src.start();var L={q:q,src:src,pn:pn,gn:gn,at:performance.now(),dur:b.duration};WS_SND.live.push(L);src.onended=function(){WS_SND.live=WS_SND.live.filter(function(x){return x!==L})};
    rec.played=true;rec.pan=Math.round(pn.pan.value*100)/100;rec.dur=Math.round(b.duration*10)/10;rec.ctx=actx.state}catch(e){rec.why="Web Audio: "+e.message}return rec}
/* each frame: the sounds due, the live ones' pan (the phone turned) and duck (Azu speaking) */
function wsSndTick(s){if(!s.sndPlan)return;if(s.phase==="play")s.sndPlan.forEach(function(q){if(!q.done&&q.t>=0&&s.t>=q.t){q.done=true;wsSndPlay(s,q)}});
  WS_SND.live.forEach(function(L){try{L.pn.pan.setTargetAtTime(wsSndPan(s,L.q.from),actx.currentTime,0.05);L.gn.gain.setTargetAtTime(wsSndSilent()?0:L.q.vol*wsSndDuck(),actx.currentTime,0.12)}catch(e){}})}
/* all the scene's sounds stopped (a skip keeps none of the parts' sounds; the end and an abort stop the rest) */
function wsSndStop(){WS_SND.live.forEach(function(L){try{L.gn.gain.setTargetAtTime(0,actx.currentTime,0.08);L.src.stop(actx.currentTime+0.4)}catch(e){}});WS_SND.live=[]}

/* ----- the drawing (on the wall's canvas, under the places) ----- */
/* the scope's box on the wall (units): the whole wall, or the place's box and a margin of 8 cm (its region) */
function wsScope(s){var pl=D.wall.plane;if(s.plan.scope==="wall")return{x0:0,y0:0,x1:pl.w,y1:pl.h,wall:true};var p=placeById(s.sc.place),b=p?wtPlaceBox(p):{x0:0,y0:0,x1:pl.w,y1:pl.h},m=8*pl.pxcm;
  return{x0:Math.max(0,b.x0-m),y0:Math.max(0,b.y0-m*1.6),x1:Math.min(pl.w,b.x1+m),y1:Math.min(pl.h,b.y1+m*0.6)}}
/* the azulejo grid: the wall's (world/places.js D.wall.tiles: a tile's cm and its first corner), a cell's size in the wall's units */
function wsGrid(){var t=D.wall.tiles||{cm:14,ox:0,oy:0};return{g:t.cm*D.wall.plane.pxcm,ox:+t.ox||0,oy:+t.oy||0}}
function wsSnap(v,o,g){return o+Math.round((v-o)/g)*g}
function wsFloor(v,o,g){return o+Math.floor((v-o)/g)*g}
/* a seeded number in 0..1 (the same cracks and dust each run: an authored Timeline, never physics) */
function wsRand(i){var x=Math.sin(i*127.1+311.7)*43758.5453;return x-Math.floor(x)}
/* the scene's named parts on the wall: the told place's part of a role (its box, else a box round its point), else the scope */
function wsPartBox(s,role,B){var p=placeById(s.sc.place),q=p&&(p.world.parts||[]).filter(function(x){return x.role===role})[0];if(!q)return null;
  var b=q.box||{x0:q.at.x-10,y0:q.at.y-6,x1:q.at.x+10,y1:q.at.y+6};return{x0:Math.max(B.x0,b.x0),y0:Math.max(B.y0,b.y0),x1:Math.min(B.x1,b.x1),y1:Math.min(B.y1,b.y1),at:q.at}}
/* the cracks: grid walks out from the palace (its roofline's foot), each heading its own way round the compass along the tile joints
   (the glaze breaks at the grout), with a short branch across a tile; more and longer in Expert. Seeded: the same cracks each run */
function wsWalk(x,y,dx,dy,steps,seed,B,st){var pts=[[x,y]],ax=Math.abs(dx),ay=Math.abs(dy);for(var k=0;k<steps;k++){if(wsRand(seed*13+k)<ax/(ax+ay+1e-6))x+=dx<0?-st:st;else y+=dy<0?-st:st;
  x=Math.max(B.x0,Math.min(B.x1,x));y=Math.max(B.y0,Math.min(B.y1,y));pts.push([x,y])}return pts}
function wsCracks(s,B){if(s.cracks&&s.cracksKey===JSON.stringify(B))return s.cracks;var Gr=wsGrid(),g=Gr.g,fun=s.plan.version==="fun",n=fun?5:10,out=[],
    rf=wsPartBox(s,"roofline",B),p=placeById(s.sc.place),o=rf?{x:(rf.x0+rf.x1)/2,y:rf.y1}:p?{x:p.pos.x,y:p.pos.y}:{x:(B.x0+B.x1)/2,y:(B.y0+B.y1)/2},
    steps=B.wall?(fun?3:5):(fun?2:3),ox=wsSnap(o.x,Gr.ox,g),oy=wsSnap(o.y,Gr.oy,g);
  for(var i=0;i<n;i++){var a=(i+wsRand(i+7)*0.6)/n*Math.PI*2+0.4,dx=Math.cos(a),dy=Math.sin(a),st=steps+Math.floor(wsRand(i+50)*3),P=wsWalk(ox,oy,dx,dy,st*2,i,B,g/2);out.push({pts:P,d:0});
    for(var j=2;j<P.length-1;j+=3){var b2=a+(wsRand(i*5+j)<0.5?-1:1)*Math.PI/2.5;out.push({pts:wsWalk(P[j][0],P[j][1],Math.cos(b2),Math.sin(b2),2,i*7+j+200,B,g/2),d:j/(P.length-1)})}}
  s.cracks=out;s.cracksKey=JSON.stringify(B);return out}
/* the falling tiles (Fun): cells of the roofline (else near the place's top), each falling, turning like a card and fading */
function wsTiles(s,B){if(s.tiles&&s.tilesKey===JSON.stringify(B))return s.tiles;var Gr=wsGrid(),g=Gr.g,out=[],rf=wsPartBox(s,"roofline",B)||{x0:B.x0,y0:B.y0,x1:B.x1,y1:B.y0+g};
  for(var i=0;i<5;i++){var x=wsFloor(rf.x0+(rf.x1-rf.x0)*(i+0.5)/5,Gr.ox,g/2),y=wsFloor(rf.y0+(rf.y1-rf.y0)*wsRand(i+5)*0.6,Gr.oy,g/2);out.push({x:x,y:y,g:g/2,d:i/5*0.6+wsRand(i)*0.1,dir:wsRand(i+3)<0.5?-1:1})}
  s.tiles=out;s.tilesKey=JSON.stringify(B);return out}
/* the scope's feathered mask: what of the copy shows (a soft edge hides an imprecise registration) */
function wsMask(x,B,e,f){x.globalCompositeOperation="destination-in";x.filter="blur("+(f*e.sc*e.dpr)+"px)";x.fillStyle=c32(WALL_ART.black,1);x.fillRect(B.x0+f,B.y0+f,B.x1-B.x0-2*f,B.y1-B.y0-2*f);x.filter="none";x.globalCompositeOperation="source-over"}
function wsLayer(e,k,draw,B,alpha,op){var o=worldOff("ws"+k,e);if(!o.width||!o.height)return;var x=o.getContext("2d");x.setTransform.apply(x,e.base);draw(x);if(B&&!B.wall)wsMask(x,B,e,2*D.wall.plane.pxcm);
  e.ctx.save();e.ctx.setTransform(1,0,0,1,0,0);e.ctx.globalAlpha=alpha==null?1:alpha;if(op)e.ctx.globalCompositeOperation=op;e.ctx.drawImage(o,0,0);e.ctx.restore()}
function wsPic(x,B,dx,dy,filter){var pl=D.wall.plane;if(!LIFE.img||!LIFE.img.complete)return;x.save();x.beginPath();x.rect(B.x0,B.y0,B.x1-B.x0,B.y1-B.y0);x.clip();x.filter=filter||"none";x.drawImage(LIFE.img,dx||0,dy||0,pl.w,pl.h);x.restore()}
/* a part of the wall's picture (a box in the wall's units) drawn into another box */
function wsPicPart(x,src,dst){var pl=D.wall.plane,iw=LIFE.img.naturalWidth/pl.w,ih=LIFE.img.naturalHeight/pl.h;x.drawImage(LIFE.img,src.x0*iw,src.y0*ih,(src.x1-src.x0)*iw,(src.y1-src.y0)*ih,dst.x0,dst.y0,dst.x1-dst.x0,dst.y1-dst.y0)}
/* the cracks drawn to k (0..1), the code twin (round P9.4, call 117: the thick black lines read as a cartoon outline): each grows out
   from the palace, a hairline sized in the phone's px at the wall's framing (WS_CRACK: its dark core 1-2 px, thinning out from the
   palace, the branches thinner; Fun a little finer), with a 1 px light edge just below and right of it (the glaze chipped, lit from
   above), a little off the joint's line (a crack's zigzag); the camera's zoom magnifies it as it does the wall (a crack in the glaze, as
   the asset's mask). s.pxu: the phone's px per wall unit at that framing (the drawing's e.sc) */
var WS_CRACK={core_px:1.7,fun_px:1.4,min_px:0.8,branch:0.65,edge_px:1,edge_dx:0.5,edge_dy:0.7,edge_a:0.7,core_a:0.92,zig_cm:0.45};
function wsCrackDraw(x,s,B,k){var pl=D.wall.plane,fun=s.plan.version==="fun",u=1/Math.max(0.05,s.pxu||1),K=WS_CRACK,w=(fun?K.fun_px:K.core_px)*u,zz=K.zig_cm*pl.pxcm,SUB=7;wsCracks(s,B).forEach(function(C,i){var P=C.pts,n=P.length-1,kk=C.d?Math.max(0,(k-C.d*0.8)/(1-C.d*0.8)):k,upto=Math.max(0,Math.min(n,kk*n*(1+wsRand(i+90)*0.2)));if(upto<=0)return;
  // the crack's points: each joint in short legs, each a little off the joint's line (a crack's zigzag), the joints themselves kept
  var Q=[[P[0][0],P[0][1]]];for(var j=1;j<=Math.ceil(upto);j++){var a=P[j-1],b=P[j],f=Math.min(1,upto-(j-1)),dx=b[0]-a[0],dy=b[1]-a[1],L=Math.hypot(dx,dy)||1,nx=-dy/L,ny=dx/L;
    for(var q=1;q<=SUB;q++){var u=Math.min(f,q/SUB),o=q<SUB&&u<f?(wsRand(i*31+j*7+q)-0.5)*2*zz*Math.sin(Math.PI*q/SUB):0;Q.push([a[0]+dx*u+nx*o,a[1]+dy*u+ny*o]);if(u>=f)break}}
  // drawn leg by leg, thinning out from the palace: its light edge (1 px, offset below and right) first, then its dark core on the line
  var w0=C.d?w*K.branch:w,m=Q.length-1,ox=K.edge_dx*u,oy=K.edge_dy*u;x.lineCap="round";x.lineJoin="round";
  x.strokeStyle=c32(WALL_ART.tin,K.edge_a);x.lineWidth=K.edge_px*u;x.beginPath();Q.forEach(function(q,r){if(r)x.lineTo(q[0]+ox,q[1]+oy);else x.moveTo(q[0]+ox,q[1]+oy)});x.stroke();
  x.strokeStyle=c32(WALL_ART.under,K.core_a);for(var r=1;r<=m;r++){x.lineWidth=Math.max(K.min_px*u,w0*(1-0.5*(r/Math.max(m,SUB*3))));x.beginPath();x.moveTo(Q[r-1][0],Q[r-1][1]);x.lineTo(Q[r][0],Q[r][1]);x.stroke()}s.crackPx={core:Math.round(w0/u*100)/100,edge:K.edge_px}})}
/* the cracks at k (the part's progress 0..1) in their layer: the asset's mask revealed (its progress eased out, k = 1 - (1 - u)^2; Fun
   stops at its fun_k, the palace's part) when the cracks part's file plays, else the code twin's hairlines. s.crackRung says which */
function wsCracksLayer(e,s,B,k,alpha,key){var g=wsPartRung(s.sc,"cracks","the code cracks");s.crackRung={rung:g.rung,why:g.why,rec:g.rec?g.rec.id:""};
  if(g.rung==="file"&&g.rec){var f=g.rec.format||{},u=Math.max(0,Math.min(1,k)),kk=(f.ease==="out2"?1-(1-u)*(1-u):u)*(s.plan.version==="fun"&&f.fun_k?+f.fun_k:1),b=whOnScreen(e,B),M=null;
    wsLayer(e,key||"cracks",function(x){M=whMaskDraw({sc:e.sc,dpr:e.dpr,ctx:x},g.rec,kk,b)},B,alpha);s.crackFile={state:M&&M.state,k:M&&M.k,drawn:M&&M.drawn};if(M&&M.state==="ready")return true}
  wsLayer(e,key||"cracks",function(x){wsCrackDraw(x,s,B,k)},B,alpha);return false}
/* the dust: from the rooflines while the wall shakes (Expert), a cloud from the palace's foot as its roofline falls */
function wsDust(x,s,B,t,r){var pl=D.wall.plane,u=pl.pxcm,n=46;for(var i=0;i<n;i++){var a=wsRand(i),b=wsRand(i+300),life=2.4,ph0=a*life,tt=(t-r.t0+ph0)%life,q=tt/life,
    x0=B.x0+(B.x1-B.x0)*b,y0=B.y0+(B.y1-B.y0)*0.12*a,px=x0+Math.sin(t*1.3+i)*u*1.2,py=y0+q*q*u*18,al=(1-q)*0.55*Math.max(0,1-(t-r.t0)/(r.t1-r.t0)*0.6);
  if(al<=0)continue;x.fillStyle=c32(WALL_ART.tin,al);x.beginPath();x.arc(px,py,u*(0.25+a*0.35),0,7);x.fill()}}
function wsDustCloud(x,rf,u,al){var pl=D.wall.plane,c=pl.pxcm,w=rf.x1-rf.x0,n=34;if(al<=0)return;x.save();x.filter="blur("+(0.9*c)+"px)";for(var i=0;i<n;i++){var a=wsRand(i+700),b=wsRand(i+800),
    r=c*(1.6+a*2.2)*(0.6+u*1.3),px=rf.x0+w*b+(b-0.5)*w*0.6*u,py=rf.y1-(rf.y1-rf.y0)*(0.1+a*1.1)*u-c*4*u*u;
  x.fillStyle=c32(a<0.55?WALL_ART.tin:WALL_ART.silt,al*(0.8-a*0.35));x.beginPath();x.arc(px,py,r,0,7);x.fill()}x.restore()}
/* the fall (Expert): the cover patch over the roofline's box (the gap repainted from the wall just above it), then the roofline cut
   from the picture dropping into it in the part's first half, tilting, and sinking behind the front (clipped at the box's foot), a dark
   broken edge where it tore away */
/* the cover patch over the roofline's box: the gap repainted from the wall just above it, a jagged dark torn edge at its foot (the code
   fall's, and under a file's fall from its first motion) */
function wsCoverPatch(x,rf){var h=rf.y1-rf.y0,c=D.wall.plane.pxcm;if(!LIFE.img||!LIFE.img.complete)return;
  var f0=x.filter&&x.filter!=="none"?x.filter+" ":"";x.save();x.filter=f0+"blur("+(0.12*c)+"px)";wsPicPart(x,{x0:rf.x0,y0:rf.y0-h,x1:rf.x1,y1:rf.y0},{x0:rf.x0,y0:rf.y0,x1:rf.x1,y1:rf.y1});x.restore();
  // the torn edge: a jagged line along the foot of what is left, drawn as the cracks are (round P9.4): a hairline at the wall's framing
  // with its light edge just below and right, never a thick outline
  var u=1/Math.max(0.05,G.scene&&G.scene.pxu||1),K=WS_CRACK,edge=function(ox,oy){x.beginPath();for(var X=rf.x0,i=0;X<=rf.x1+0.01;X+=c*1.2,i++){var Y=rf.y1-c*(0.4+wsRand(i+500)*1.4);if(i===0)x.moveTo(X+ox,Y+oy);else x.lineTo(X+ox,Y+oy)}};
  edge(K.edge_dx*u,K.edge_dy*u);x.strokeStyle=c32(WALL_ART.tin,K.edge_a);x.lineWidth=K.edge_px*u;x.stroke();
  edge(0,0);x.strokeStyle=c32(WALL_ART.under,K.core_a);x.lineWidth=K.core_px*1.2*u;x.stroke()}
function wsFallDraw(x,s,rf,u){var h=rf.y1-rf.y0,pl=D.wall.plane,c=pl.pxcm;if(!LIFE.img||!LIFE.img.complete)return;if(s.k)s.k.fall=u;
  var f0=x.filter&&x.filter!=="none"?x.filter+" ":"";wsCoverPatch(x,rf);
  var v=Math.min(1,u/0.5);if(v>=1)return;var d=v*v*h*1.4,rot=v*v*0.1;x.save();x.beginPath();x.rect(rf.x0-h,rf.y0-h,rf.x1-rf.x0+2*h,rf.y1-rf.y0+h);x.clip();x.globalAlpha=Math.max(0,1-v*v*0.8);
  x.filter=f0||"none";x.translate((rf.x0+rf.x1)/2,rf.y1);x.rotate(rot);x.translate(-(rf.x0+rf.x1)/2,-rf.y1+d);wsPicPart(x,rf,rf);x.restore()}
/* the river (the wall's River part): the water draws back from the quay (the riverbed bared), then rises over the quay as a sheet, its
   ripples scrolling (Unity: a mesh sheet with a scrolling normal map), its edge foaming; it sinks back as the part ends */
function wsRiverDraw(x,s,rv,u,t,still){var pl=D.wall.plane,c=pl.pxcm,h=rv.y1-rv.y0,quay=rv.y0-8*c,top,bed=0;
  if(still){top=quay}else if(u<0.3){bed=u/0.3;top=rv.y0+h*0.55*bed}else if(u<0.45){bed=1;top=rv.y0+h*0.55}else{var v=(u-0.45)/0.4;bed=Math.max(0,1-v*2);top=v>=1?quay+(rv.y1-quay)*Math.max(0,(u-0.85)/0.15):rv.y0+h*0.55-(rv.y0+h*0.55-quay)*(1-Math.pow(1-Math.min(1,v),2))}
  // the bared riverbed above the water drawing back, and the line the water left at the quay
  if(bed>0){x.fillStyle=c32(WALL_ART.silt,0.78*bed);x.fillRect(rv.x0,rv.y0,rv.x1-rv.x0,h*0.55);x.fillStyle=c32(WALL_ART.tin,0.7*bed);x.fillRect(rv.x0,rv.y0-0.25*c,rv.x1-rv.x0,0.5*c)}
  if(top>=rv.y1)return;if(s.k)s.k.river=still?1:u;var wv=function(X){return Math.sin(X/(5*c)+t*1.7)*0.8*c+Math.sin(X/(2.3*c)-t*2.3)*0.35*c};
  x.beginPath();x.moveTo(rv.x0,rv.y1);for(var X=rv.x0;X<=rv.x1;X+=c)x.lineTo(X,top+wv(X));x.lineTo(rv.x1,rv.y1);x.closePath();
  x.fillStyle=c32(WALL_ART.water,0.72);x.fill();
  // the ripples: thin light lines scrolling along the sheet (the normal map's stand-in)
  x.save();x.clip();x.strokeStyle=c32(WALL_ART.tin,0.28);x.lineWidth=0.3*c;for(var y=top+2*c,k=0;y<rv.y1;y+=2.4*c,k++){x.beginPath();for(var X2=rv.x0;X2<=rv.x1;X2+=c){var yy=y+Math.sin((X2+t*12*c*(k%2?1:-0.7))/(3*c)+k)*0.5*c;if(X2===rv.x0)x.moveTo(X2,yy);else x.lineTo(X2,yy)}x.stroke()}x.restore();
  x.beginPath();for(var X3=rv.x0;X3<=rv.x1;X3+=c){if(X3===rv.x0)x.moveTo(X3,top+wv(X3));else x.lineTo(X3,top+wv(X3))}x.strokeStyle=c32(WALL_ART.tin,0.85);x.lineWidth=0.6*c;x.stroke()}
/* the fire (Expert): a slow glow over the city, rising and sinking at 1.5 Hz (never a flash: under 3 a second, WCAG 2.3.1), at the
   rooflines of the places in the scope */
var WS_FIRE_HZ=1.5;
function wsFireDraw(x,s,B,u,t){var c=D.wall.plane.pxcm,env=Math.min(1,u/0.25)*Math.min(1,(1-u)/0.3),pulse=0.75+0.25*Math.sin(t*Math.PI*2*WS_FIRE_HZ),al=env*pulse;if(al<=0)return;s.fireK=al;s.k.fire=u;
  // glows along the city's band (the rooflines above the river front), seeded, each a slow pulse a little out of step with the next
  var Gr=wsGrid(),y0=Math.max(B.y0,170),y1=Math.min(B.y1,340),sp=[];for(var X=B.x0+20,i=0;X<B.x1;X+=Gr.g*1.25,i++)sp.push({x:X+(wsRand(i+40)-0.5)*Gr.g*0.6,y:y0+(y1-y0)*(0.25+wsRand(i+41)*0.7),r:(10+wsRand(i+42)*7)*c,ph:wsRand(i+43)*Math.PI});
  sp.forEach(function(q){var a2=env*(0.75+0.25*Math.sin(t*Math.PI*2*WS_FIRE_HZ+q.ph)),g=x.createRadialGradient(q.x,q.y,0,q.x,q.y,q.r);
    g.addColorStop(0,c32(WALL_ART.fire,0.62*a2));g.addColorStop(0.5,c32(WALL_ART.ember,0.34*a2));g.addColorStop(1,c32(WALL_ART.ember,0));x.fillStyle=g;x.fillRect(q.x-q.r,q.y-q.r,2*q.r,2*q.r)})}
function wsTilesDraw(x,s,B,t,r){var u=(t-r.t0)/Math.max(0.001,r.t1-r.t0);if(u<0||!LIFE.img||!LIFE.img.complete)return;if(s.k)s.k.fall=Math.min(1,u);var pl=D.wall.plane,iw=LIFE.img.naturalWidth/pl.w,ih=LIFE.img.naturalHeight/pl.h;
  wsTiles(s,B).forEach(function(T){var q=Math.max(0,Math.min(1,(u-T.d)/0.45));if(q<=0){return}var y=T.y+q*q*T.g*6,rot=T.dir*q*Math.PI*0.9,sq=Math.abs(Math.cos(q*Math.PI*1.5));
    // its gap left in the wall, then the tile falling, turning like a card (its width the card's turn)
    x.fillStyle=c32(WALL_ART.under,0.6);x.fillRect(T.x,T.y,T.g,T.g);if(q>=1)return;x.save();x.globalAlpha=1-q*0.85;x.translate(T.x+T.g/2,y+T.g/2);x.rotate(rot*0.3);x.scale(Math.max(0.08,sq),1);
    x.drawImage(LIFE.img,T.x*iw,T.y*ih,T.g*iw,T.g*ih,-T.g/2,-T.g/2,T.g,T.g);x.restore()})}
/* the rebuilt still: the colour back and the new Baixa's grid drawn faintly over it (Pombal's plan, a reconstruction) */
function wsGridDraw(x,B,al){var pl=D.wall.plane,Gr=wsGrid(),g=Gr.g*2;x.strokeStyle=c32(WALL_ART.fx,0.55*al);x.lineWidth=0.25*pl.pxcm;x.beginPath();
  for(var gx=wsFloor(B.x0,Gr.ox,g)+g;gx<B.x1;gx+=g){x.moveTo(gx,B.y0);x.lineTo(gx,B.y1)}for(var gy=wsFloor(B.y0,Gr.oy,g)+g;gy<B.y1;gy+=g){x.moveTo(B.x0,gy);x.lineTo(B.x1,gy)}x.stroke()}
var WS_ASH="grayscale(1) brightness(0.74) contrast(0.92)";
/* what the fall left (the stills, the ash): Expert's cover patch over the roofline, Fun's gaps */
function wsFallen(x,s,B){var rf=wsPartBox(s,"roofline",B);if(!rf)return;if(s.plan.version==="fun"){wsTiles(s,B).forEach(function(T){x.fillStyle=c32(WALL_ART.under,0.6);x.fillRect(T.x,T.y,T.g,T.g)});return}wsFallDraw(x,s,rf,1)}
/* one still of the Calm and Reduce Motion forms */
function wsStillDraw(e,s,B,key,al){if(al<=0||key==="before")return;var rv=wsPartBox(s,"river",B);
  if(key==="cracks"){wsLayer(e,"st1",function(x){wsFallen(x,s,B)},B,al);wsCracksLayer(e,s,B,1,al,"st1c")}
  else if(key==="river"){wsLayer(e,"st4",function(x){wsFallen(x,s,B)},B,al);wsCracksLayer(e,s,B,1,al,"st4c");if(rv)wsLayer(e,"st4r",function(x){wsRiverDraw(x,s,rv,1,0,true)},B,al)}
  else if(key==="ash"){wsLayer(e,"st2",function(x){wsPic(x,B,0,0,WS_ASH);x.save();x.filter=WS_ASH;wsFallen(x,s,B);x.restore()},B,al);wsCracksLayer(e,s,B,1,al,"st2c")}
  else if(key==="rebuilt")wsLayer(e,"st3",function(x){wsGridDraw(x,B,1)},B,al)}
on("world.drawUnder",function(e,now){var s=G.scene;if(!s||s.phase==="offer"||s.phase==="slider"||s.sc.kind)return;var p=s.plan,t=s.t,B=wsScope(s),pl=D.wall.plane;WORLD.busy=true;s.pxu=e.sc;
  if(p.form!=="full"){var St=sceneStillAt(p,Math.min(t,p.len_s-0.001));if(s.phase==="lines"&&!p.acts)St={i:p.stills.length-1,key:"rebuilt",next:0};if(!St)return;wsStillDraw(e,s,B,St.key,1-St.next);if(St.next>0)wsStillDraw(e,s,B,p.stills[St.i+1].key,St.next);s.still=St.key;return}
  var part=function(k){return p.parts.filter(function(q){return q.key===k})[0]},R=part("rumble"),F=part("fall"),Q=part("quiet"),rf=wsPartBox(s,"roofline",B),rv=wsPartBox(s,"river",B),
    kF=sceneK(p,"fall",t),kR=sceneK(p,"river",t),kX=sceneK(p,"fire",t),lines=s.phase!=="play"||s.rebuildAt!=null,back=lines?Math.max(0,1-(t-s.rebuildAt)/2.5):1;s.k={};
  // the rumble: the wall's own copy shaken (mm -> the wall's units), decaying; its dust (Expert)
  var sh=sceneShakeAt(p,t),mm=pl.pxcm/10;s.shake=sh;if(sh.k>0)wsLayer(e,"rumble",function(x){wsPic(x,B,sh.x*mm,sh.y*mm);if(p.dust)wsDust(x,s,B,t,R)},B);
  // the quiet: ash grey (eased in over 2 s), then the colour back under the rebuilding line
  var ash=Q?Math.max(0,Math.min(1,(t-Q.t0)/2)):0;if(lines)ash*=back;s.ash=ash;
  if(ash>0)wsLayer(e,"ash",function(x){wsPic(x,B,0,0,WS_ASH)},B,ash);
  // the fall: a file when the track picks one and it plays (round P9.3: H2's Blender video or GLB, its ladder: else the code); Expert's
  // roofline into its cover patch with its dust cloud; Fun's tiles like cards (what it left stays until the rebuilding)
  var ck=sceneK(p,"cracks",t)||0,cA=lines?Math.max(0.15,ash):1,cracked=false,cracks=function(){if(ck>0&&!cracked){cracked=true;wsCracksLayer(e,s,B,ck,cA)}};s.crackK=ck;
  if(kF>0&&F&&rf&&wsFallFile(e,s,F,rf,t,now,cracks)){}else
  if(kF>0&&F){wsLayer(e,"fall",function(x){if(p.falling)wsTilesDraw(x,s,B,t,F);else if(rf){if(ash>0){x.filter=WS_ASH}wsFallDraw(x,s,rf,kF);x.filter="none";var du=Math.max(0,(t-F.t0-(F.t1-F.t0)*0.15)/Math.max(0.001,(F.t1-F.t0)*0.85+4));if(du>0&&du<1)wsDustCloud(x,rf,Math.min(1,du*2),Math.min(1,du*8)*(1-du))}},B,lines?back:1)}
  // the cracks: out from the palace along the tile grid, then they stay (fading under the rebuilding line)
  cracks();
  // the river over the quay
  if(kR>0&&kR<1&&rv){wsLayer(e,"river",function(x){wsRiverDraw(x,s,rv,kR,t)},B)}
  // the fire's glow, added over the city
  if(kX>0&&kX<1){wsLayer(e,"fire",function(x){wsFireDraw(x,s,B,kX,t)},B,1)}else s.fireK=0;
  // what each part reached (the tests and the console read it: a part that never drew is not there)
  s.k.cracks=ck;s.k.rumble=sh.k;s.k.ash=ash;s.kSeen=s.kSeen||{};Object.keys(s.k).forEach(function(k){s.kSeen[k]=Math.max(s.kSeen[k]||0,s.k[k])});
  if(lines&&p.version==="fun")wsLayer(e,"grid",function(x){wsGridDraw(x,B,Math.min(1,(t-s.rebuildAt)/2))},B)});

/* the fall track's file (round P9.3, study _4.4 §9.6 H2): the scene part's media, a video on the Living panel host or a GLB with its
   clip on the model's wall slot, over the roofline's box, from the part's start; its ladder (a Draft or a weak phone: the code fall).
   Returns true when the file drew (the code fall then stays out). Unity: the WallScene Timeline's fall track plays a VideoPlayer clip or
   the GLB's Animation track */
/* a scene part's file and its rung (the fall, the cracks: round P9.4): the part's media, its ladder (a Draft or a weak phone: its code) */
function wsPartRung(sc,key,code){var q=(sc.parts||[]).filter(function(x){return x.key===key})[0],rec=q&&q.media?mediaRec(q.media):null,R=ui.mkReview;
  var g=mediaRung(rec,{preview:!!(R&&rec&&R.take===rec.id&&R.scene),tier:LAB.deviceTier});if(!rec)g.why=code+" (no file picked)";else if(g.rung!=="file")g.why+=": "+code;return{rec:rec,rung:g.rung,why:g.why}}
function wsFallRung(sc){return wsPartRung(sc,"fall","the code fall")}
function wsFallFile(e,s,F,rf,t,now,between){var g=wsFallRung(s.sc);s.fallRung={rung:g.rung,why:g.why,rec:g.rec?g.rec.id:""};if(g.rung!=="file"||s.plan.version==="fun")return false;var rec=g.rec,u=t-F.t0;
  // the cover patch over the roofline from the file's first motion (the shards leave the wall's own roofline): the file's own picture
  // (H2's, Poisson-blended round the box), else the code's
  var cv=(rec.fits||{}).cover,live=rec.kind!=="model"||(MODEL_CLIP_NOW[rec.id]||{}).state==="ready";
  if(u>=(+(rec.format||{}).first_motion_s||0)&&live){if(cv&&cv.file){var I=whImg(cv.file);if(I.ok)e.ctx.drawImage(I.im,cv.box[0],cv.box[1],cv.box[2]-cv.box[0],cv.box[3]-cv.box[1]);else wsCoverPatch(e.ctx,rf)}else if(cv==="code")wsCoverPatch(e.ctx,rf)}
  // the cracks over the cover patch, under the falling shards (H2c's READY: the roofline's first crack runs up through it)
  if(between&&(rec.kind!=="model"||(MODEL_CLIP_NOW[rec.id]||{}).state==="ready"))between();
  if(rec.kind==="video"){whVideoDraw(e,null,rec,whRecBox(rec,{u:{}})||rf,now,{at:u,cross_s:0});s.k.fall=Math.min(1,u/Math.max(0.1,F.t1-F.t0));s.fallDrawn=(s.fallDrawn||0)+1;return true}
  if(rec.kind==="model"){var M=modelClipDraw(e,rec,(rec.format||{}).clip||"",u,whRecBox(rec,{u:{}})||rf);s.fallClip={state:M.state,clip:M.clip,t:M.t,drawn:M.drawn};if(M.state!=="ready")return false;s.k.fall=Math.min(1,u/Math.max(0.1,F.t1-F.t0));s.fallDrawn=(s.fallDrawn||0)+1;return true}
  return false}
/* How we know of a scene's record lists the files it plays with their credits (round P9.4, call 117 b: the fall's GLB, made from the
   CC BY-SA photo): each part's file that plays for visitors now (its ladder's file rung) */
on("howknow.with",function(a,r){(D.wall.scenes||[]).forEach(function(sc){if(!r||sc.record!==r.id)return;var g=wsFallRung(sc);if(g.rung==="file"&&g.rec)a=a.concat([g.rec]);  var c=wsPartRung(sc,"cracks","the code cracks");if(c.rung==="file"&&c.rec)a=a.concat([c.rec])});return a});
/* ----- the voice registry (services/voice-coverage.js): each scene's lines for each audience, the offer at each visit's length ----- */
on("voice.lines",function(R){(D.wall.scenes||[]).forEach(function(sc){var nm=sc.name;R.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
    R.add("world/wall-scene","Scene · "+nm+" · the notice"+who,R.tx(sc.words.notice));
    SCENE_LENGTHS.forEach(function(k){R.add("world/wall-scene","Scene · "+nm+" · the offer, "+k+who,fmt(R.tx(sc.words.offer),sc.len[k]))});
    R.add("world/wall-scene","Scene · "+nm+" · the quiet"+who,R.tx(sc.words.quiet));R.add("world/wall-scene","Scene · "+nm+" · the rebuilding"+who,R.tx(sc.words.rebuild));
    R.add("world/wall-scene","Scene · the offer's Remind"+who,R.tx("ws_offer_remind"));R.add("world/wall-scene","Scene · the offer, going on without it"+who,R.tx("ws_offer_on"))})})});

/* ----- Editor: Places › The wall › On the wall, a foldout per scene (like its uses) ----- */
var WS_SCOPES=[["wall","The whole wall"],["region","The place's region"]];
on("wallOnWall.after",function(h){return h+(D.wall.scenes||[]).map(function(sc,i){var b="D.wall.scenes."+i,p=placeById(sc.place),pl=wsPlan(sc);
  return fo("wsc:"+sc.id,'Scene · '+esc(sc.name)+' <span class="sub">· '+esc(p?L(p.name):"")+', '+pl.len_s+' s now, Solemn</span>',null,function(){
    return rowRo("Told at",(p?L(p.name):"?")+" · its step's On the wall row picks it (Places › the place › Guide script)","A scene starts the one way anything on the wall starts: a step's On the wall row. It plays after that step's line, offered first (Show me / Just tell me).")+
      row("Scope",pseg(b+".scope",WS_SCOPES.map(function(x){return x[0]}),WS_SCOPES.map(function(x){return x[1]})),"Where it plays: the whole wall, or the place's region only. A tier 0-1 phone and a Quick visit always get the region (a fixed rule: less to draw, a shorter scene).")+
      SCENE_LENGTHS.map(function(k){return row("Length · "+(k==="quick"?"Quick":k==="classic"?"Normal":"Deep"),pslider(b+".len."+k,10,90,5),"How long it lasts on a "+k+" visit (s); the offer says it (“About "+sc.len[k]+" seconds”).")}).join("")+
      row("Sensitive notice",mpTx(sc.words.notice),"One line said and shown before the offer: what the scene shows, plainly (tens of thousands died in 1755: no thrill, and the rebuilding always follows).")+
      row("Minimum age",pslider(b+".minAge",0,16,1),"Under it the scene is not offered (this audience's youngest age: Fun 7, Expert 12).")+
      row("Haptics under Reduce Motion",pseg(b+".haptics.rm",["false","true"],["Off","On"]),"The rumble's pulses follow the phone's haptics (App › Sound and haptics, the visitor's Vibration); under Reduce Motion none unless this is On.")+
      row("The offer",mpTx(sc.words.offer),"Azu's ask, {0} its length in seconds for the visit.")+row("The quiet line",mpTx(sc.words.quiet,true),"Said in the balloon as the wall turns ash grey.")+row("The rebuilding line",mpTx(sc.words.rebuild,true),"Said after the scene, always (skipped or not): the city that rose again.")+
      rowRo("Mood","Solemn","While it is offered and plays: Azu serious, no jokes, no celebrate (fixed).")+
      rowRo("Its record",TXT("recon_label")+" · "+TXT("howknow_title"),"The Reconstruction label at the top while it plays; a tap opens How we know (Library › its record).")+
      wsFallRow(sc,b)+wsCracksRow(sc,b)+pipe("wsc.rows","",sc,b)+
      rowRo("For this visit",wsPlanLine(pl),"What plays for the scope bar's visitor (audience, visit length, motion) on a tier "+LAB.deviceTier+" phone: each part's seconds, and each part left out with why. A part keeps its own time: one that does not fit a visit is left out, never sped up, and the time it held is taken out (the scene is shorter).")+
      sc.parts.map(function(q){return rowRo("Part · "+q.name,SCENE_LENGTHS.map(function(k){var a=(q.at||{})[k];return(k==="quick"?"Quick":k==="classic"?"Normal":"Deep")+" "+(a?a[0]+"-"+a[1]+" s":"left out")}).join(" · ")+" (its shortest "+q.min_s+" s"+(q.versions?"; "+q.versions.map(function(v){return AUDN[v]||v}).join(", ")+" only":"")+(q.layer?"; its "+q.layer+" layer: not on the region":"")+"). Full: "+q.full+". Fun: "+q.fun+". Calm: "+q.calm+". Reduce Motion: "+q.reduced+". Still: "+q.still+".",
        "When it plays at each visit length, and its forms, declared (a build check fails a part without one, or a time shorter than its shortest); under 3 flashes a second ("+q.flash_hz+" now).")}).join("")+
      (sc.sounds||[]).map(function(q,j){var sb=b+".sounds."+j;return row("Sound · "+q.name,psel(sb+".clip",D.media.filter(function(r){return r.kind==="sound"}).map(function(r){return["media:"+r.id,r.name]}))+pslider(sb+".vol",0,100,5),
        "The sound "+(q.part==="rebuild"?"at the rebuilding line, a moment before it is said":"at the "+(q.at==="end"?"end":"start")+" of "+((sc.parts.filter(function(x){return x.key===q.part})[0]||{}).name||q.part))+", from "+(q.from==="wall"?"the wall's middle":"where it happens (the place's "+q.from+")")+", and its volume (%). It plays under the guide's mix: the music ducked, itself ducked under Azu's words (Guide › Narration › Under the voice); low at the motion level Calm; kept under Reduce Motion; silent when the tour is muted or the visitor's Sounds is Off. A file is a Library record (Library › All media).")}).join("")},3)}).join("")});
/* the fall track's pick (round P9.3): the code fall, or a file of the Library (H2's video or GLB), and the rung it plays now */
function wsFallRow(sc,b){var j=(sc.parts||[]).map(function(x){return x.key}).indexOf("fall");if(j<0)return"";var g=wsFallRung(sc);
  return row("The fall plays",psel(b+".parts."+j+".media",[["","The code fall (the roofline drops behind its cover patch)"]].concat(D.media.filter(function(r){return r.role==="effect"&&(r.kind==="video"||r.kind==="model")}).map(function(r){return["media:"+r.id,r.name+" · "+mediaWord(MEDIA_REVIEW,r.review)]}))),
    "What the palace's fall plays: the code fall, or a file made for it (H2: the Blender fall as a stacked-alpha video on the Living panel host, or as a GLB with its clip on the model's wall slot), over the roofline's box from the part's start. A file plays once it is approved (a Draft plays the code fall; the review previews it). Fun keeps its tiles like cards.")+
    rowRo("Plays now",g.rung==="file"?(g.rec.name+" · "+MEDIA_KINDS[g.rec.kind]):"The code fall: "+g.why,"Which rung of the ladder plays the fall now, and why.")}
/* the cracks part's pick (round P9.4): the code hairlines, or a crack mask with its reveal map (H2c), and the rung it plays now */
function wsCracksRow(sc,b){var j=(sc.parts||[]).map(function(x){return x.key}).indexOf("cracks");if(j<0)return"";var g=wsPartRung(sc,"cracks","the code cracks");
  return row("The cracks play",psel(b+".parts."+j+".media",[["","The code cracks (hairlines along the joints, a light edge)"]].concat(D.media.filter(function(r){return r.role==="mask"&&r.files&&r.files.reveal}).map(function(r){return["media:"+r.id,r.name+" · "+mediaWord(MEDIA_REVIEW,r.review)]}))),
    "What the cracks part plays: the code's hairlines, or a crack mask made for it (H2c: the cracks drawn along the joints and across the glaze, revealed from the palace out by its reveal map), over the fall's cover patch and under its shards. A file plays once it is approved. Fun reveals the palace's part only.")+
    rowRo("Cracks now",g.rung==="file"?(g.rec.name+" · "+MEDIA_KINDS[g.rec.kind]):"The code cracks: "+g.why,"Which rung of the ladder plays the cracks now, and why.")}
/* the plan for the scope bar's visitor, in one line: the parts with their seconds, the ones left out */
function wsPlanLine(pl){return pl.len_s+" s, "+(pl.scope==="wall"?"the whole wall":"the region")+", "+(pl.version==="fun"?"Fun's gentle version":"Expert's")+(pl.form==="full"?"":pl.form==="calm"?", Calm's "+pl.stills.length+" stills":", Reduce Motion's "+pl.stills.length+" stills")+": "+
  pl.parts.map(function(p){return p.key+" "+Math.round(p.t0)+"-"+Math.round(p.t1)+" s"}).join(", ")+(pl.dropped.length?". Left out: "+pl.dropped.map(function(d){return d.key+" ("+d.why+")"}).join("; "):"")}
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.scenes\\.|"));
/* each row's demo: the tour on the wall at the 1755 step, the offer shown */
function wsDemo(){var st=D.tour.guideSteps.filter(function(x){return x.onWall&&sowScene(x.onWall)})[0];if(st)wtDemoTour(st.id)}
rowDemos(function(key){if(/^D\.wall\.scenes\./.test(key)||/^tx:ws_quake_/.test(key))return{wall:true,wait:0,act:wsDemo,ring:".wt-ball|.wtour"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("scene.quake",{cls:"offer",priority:35,pace:"own",name:"A scene offered by its step: Show me, Just tell me (counts in the show's 10 minutes)",node:"6.3",unity:"SceneOfferRule"});
