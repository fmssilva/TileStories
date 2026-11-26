/* A scene on the wall, and the earthquake v0 (round P9.1, call 111; study _4.3 §4 d D0-D3; the rules: world/wall-moments.js).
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
     music ducked; no sound effect of its own: none is generated this round).
   The earthquake's parts, drawn on the wall's canvas under the places (world/world.js world.drawUnder):
   - the rumble: the wall's own picture (its repaint copy) shaken a few mm, decaying, its edges feathered (never the camera); dust
     falling from the rooflines (Expert), tiles falling like cards (Fun's gentle version);
   - the cracks: running along the tile grid (14 cm tiles), from the rooflines down;
   - the quiet: the wall in ash grey, its one line in the balloon; then the rebuilding line, the colour back (Fun: the gaiola's place,
     a labelled placeholder until its model).
   Calm: four stills cross-faded (before, the cracks, ash grey, rebuilt), the sound low; Reduce Motion: the stills with cuts or 0.2 s
   fades. Scope: the whole wall, or the place's region (tier 0-1 phones, a Quick visit: wall-moments.js scenePlan).
   Unity: WallScene (a PlayableDirector Timeline in the wall's World Content prefab: a repaint track, a crack mask's progress on the tile
   grid in Shader Graph, a Particle System for the dust, hinged pieces for the falling tiles, a desaturate track, a haptics track through
   the platform's haptics), WallSceneRunner (the offer through RequestRunner, Skip, the rest view, the suspend of the EffectDirector). */

/* Lab only: the phone's device tier (Unity's DeviceTier: 0-1 low, 2 mid, 3 high), set by the console's scenes and the tests */
LAB.deviceTier=2;
["ws_quake_notice","ws_quake_offer","ws_quake_quiet","ws_quake_rebuild","ws_offer_remind","ws_offer_on","ws_show_me","ws_just_tell"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
G.scene=null;G.sceneLast=null;
function wsCtx(){var m=motionNow(),sc=(D.wall.scenes||[])[0]||{};return{aud:audienceNow(),len:lengthNow(),reduce:!!m.reduce,calm:!!m.calm,tier:LAB.deviceTier,ageMin:audienceNow()==="fun"?7:12,
  haptics:!!D.card.fb.haptics&&P.vis.vibration!==false,rmHaptics:false,fade_s:D.app.motion.reduced==="cut"?0:(motionMs("fade")||200)/1000,cross_s:+sc.cross_s||1.5}}
function wsOn(){return!!G.scene}
function wsPlaying(){return!!G.scene&&(G.scene.phase==="play"||G.scene.phase==="lines")}
/* the scene's words in the visitor's language and audience; the offer with its length */
function wsWord(sc,k){return TXT(sc.words[k])}
function wsOfferLine(sc,plan){return fmt(TXT(sc.words.offer),plan.len_s)}
function wsLog(s,ev,why){s.log.push({ev:ev,why:why||"",t:Math.round((performance.now()-s.born)/100)/10});emit("scene.event",ev,why)}

/* ----- the offer: a Request with a choice ----- */
function sceneOffer(sc,st){var plan=scenePlan(sc,wsCtx());if(!plan.offer){G.sceneLast={id:sc.id,offered:false,why:plan.why,log:[]};return false}
  var s=G.scene={sc:sc,st:st,i:G.i,run:G.run,plan:plan,phase:"offer",born:performance.now(),clock:0,speed:1,choice:"",log:[],pulses:0,said:{},rung:"ask",saying:false,lastTouch:-1e9};
  G.waiting=true;wsLog(s,"offer",plan.len_s+" s, "+plan.version+", "+plan.form+", "+plan.scope);ui.wt.size="caption";ui.wt.home=null;ui.wt.key="";
  // the notice, then the ask (after the step's own line has ended)
  setTimeout(function(){if(G.scene!==s)return;wsSay(s,[wsWord(sc,"notice"),wsOfferLine(sc,plan)],function(){s.at=performance.now()})},250);return true}
function wsSay(s,lines,then){var i=0;s.saying=true;(function nx(){if(G.scene!==s)return;if(i>=lines.length){s.saying=false;if(then)then();return}var t=lines[i++];s.said[t]=1;renderGuide(t);ui.wt.key="";say(t,function(k){markWord(k,null)},nx)})()}
/* the ladder's clock for the offer: it runs while nothing is said and the phone is quiet; Remind at its time, then at I'll show you's
   time the guide goes gently on without the scene */
setInterval(function(){var s=G.scene;if(!s||s.phase!=="offer"||!s.at||s.saying||G.paused)return;var now=performance.now();if(now-s.lastTouch<ATTN_QUIET_S*1000)return;
  s.clock+=(now-(s.tick||now))*s.speed;s.tick=now;var plan=attnPlan(attnLadder(),{life:guideLife()}),rem=plan.filter(function(u){return u.id==="remind"})[0],show=plan[plan.length-1];
  if(rem&&rem.plays&&s.rung==="ask"&&s.clock>=rem.at*1000){s.rung="remind";gesturePlay("remind",{arrive:true,why:"a scene's offer: Remind"});wsLog(s,"remind");wsSay(s,[TXT("ws_offer_remind")])}
  else if(s.clock>=show.at*1000){wsLog(s,"gave up","no answer by "+show.at+" s: on without the scene");wsSay(s,[TXT("ws_offer_on")],function(){wsChoose("tell","no answer")})}},100);
ph.addEventListener("pointerdown",function(e){var s=G.scene;if(s&&s.phase==="offer"&&e.isTrusted&&!(e.target.closest&&e.target.closest("[data-ws]")))s.lastTouch=performance.now()},true);
/* the visitor's choice (a tap on a chip, or the ladder's gentle way on) */
function wsChoose(c,why){var s=G.scene;if(!s||s.phase!=="offer")return;s.choice=c;stopSpeech();wsLog(s,c==="show"?"show me":"just tell me",why);if(c==="show")scenePlay();else sceneEnd("just tell me")}

/* ----- the run ----- */
function scenePlay(){var s=G.scene;if(!s)return;s.phase="play";s.t=0;s.last=performance.now();LIFE.suspend="the scene “"+s.sc.name+"”";ui.wt.size="bead";ui.wt.home=null;ui.wt.key="";musicDuck(true);wsTop(true);wsLog(s,"play");
  requestAnimationFrame(wsFrame)}
function wsFrame(now){var s=G.scene;if(!s||s.phase==="offer")return;var dt=Math.min(0.25,(now-s.last)/1000)*s.speed;s.last=now;if(!G.paused)s.t+=dt;var p=s.plan,t=s.t;
  // a pulse a beat of the rumble while the shake is felt
  if(s.phase==="play"&&p.haptics&&p.form!=="calm"){var sh=sceneShakeAt(p,t),beat=Math.floor(t/0.5);if(p.form==="reduced"?scenePartAt(p,t)==="rumble":sh.k>0.15){if(beat!==s.beat){s.beat=beat;s.pulses++;feedback("rumble")}}}
  var part=p.form==="full"?scenePartAt(p,t):(sceneStillAt(p,t)||{}).key;if(part&&part!==s.part){s.part=part;s.seen=(s.seen||[]).concat([part]);wsLog(s,"part",part)}
  // the quiet's line, said in the balloon
  if(s.phase==="play"&&t>=p.quietAt&&!s.quiet){s.quiet=true;ui.wt.size="caption";ui.wt.home=null;ui.wt.key="";wsSay(s,[wsWord(s.sc,"quiet")])}
  // the end of its time: the rebuilding line, the colour back
  if(s.phase==="play"&&t>=p.len_s&&!s.saying)wsRebuild(s);
  worldKick();requestAnimationFrame(wsFrame)}
function wsRebuild(s){if(s.phase!=="play")return;s.phase="lines";s.rebuildAt=s.t;wsLog(s,"rebuild");ui.wt.size="caption";ui.wt.home=null;ui.wt.key="";wsSay(s,[wsWord(s.sc,"rebuild")],function(){sceneEnd("its end")})}
/* Skip: the visuals stop, the rebuilding line still follows (a loss is never left without it) */
function sceneSkip(){var s=G.scene;if(!s||s.phase!=="play")return;stopSpeech();s.saying=false;s.skipped=true;wsLog(s,"skip");s.t=Math.max(s.t,s.plan.len_s);wsRebuild(s)}
function sceneEnd(why){var s=G.scene;if(!s)return;G.scene=null;LIFE.suspend="";musicDuck(false);wsTop(false);wsLog(s,"end",why);
  G.sceneLast={id:s.sc.id,offered:true,choice:s.choice,log:s.log,plan:s.plan,pulses:s.pulses,seen:s.seen||[],skipped:!!s.skipped,said:Object.keys(s.said)};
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
  if(s.phase==="offer")return'<span class="ws-notice">'+esc(wsWord(s.sc,"notice"))+'</span><span class="ws-chips">'+compHtml("chip",{label:TXT("ws_show_me"),attrs:' data-ws="show"'})+compHtml("chip",{label:TXT("ws_just_tell"),attrs:' data-ws="tell"'})+'</span>';
  if(s.phase==="lines"&&s.plan.version==="fun")return'<span class="ws-gaiola">'+uiIcon("landmark")+'<span>'+esc(TXT("ws_gaiola_ph"))+'</span></span>';return""});
function wsTop(on){var l=ph.querySelector(".wtour"),t=l&&l.querySelector(".ws-top");if(!on){if(t)t.remove();return}if(!l)return;if(!t){t=document.createElement("div");t.className="ws-top";l.appendChild(t)}
  t.innerHTML=compHtml("recon",{id:G.scene.sc.record})+compHtml("chip",{label:TXT("ws_skip"),attrs:' data-ws="skip"'});t.style.top=wtTopBand()+"px"}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ws]");if(!t||!G.scene)return;e.stopPropagation();e.preventDefault();var k=t.dataset.ws;
  if(k==="show"||k==="tell"){feedback("tap");wsChoose(k,"the visitor's tap")}else if(k==="skip"){feedback("tap");sceneSkip()}},true);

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
/* the cracks: grid walks from the rooflines of the places in the scope, down and aside along the tile grid; n per version */
function wsCracks(s,B){if(s.cracks&&s.cracksKey===JSON.stringify(B))return s.cracks;var Gr=wsGrid(),g=Gr.g,n=s.plan.version==="fun"?4:8,out=[];
  var roofs=D.wall.pois.filter(function(p){return p.pos.x>=B.x0&&p.pos.x<=B.x1}).map(function(p){var b=placeBox(p);return{x:(b.x0+b.x1)/2,y:Math.max(B.y0,b.y0-g)}});if(!roofs.length)roofs=[{x:(B.x0+B.x1)/2,y:B.y0}];
  for(var i=0;i<n;i++){var r=roofs[i%roofs.length],x=wsSnap(r.x+(wsRand(i)-0.5)*g*4,Gr.ox,g),y=wsSnap(r.y,Gr.oy,g),pts=[[x,y]],steps=5+Math.floor(wsRand(i+50)*5);
    for(var k=0;k<steps;k++){if(wsRand(i*13+k)<0.62)y+=g;else x+=(wsRand(i*7+k)<0.5?-g:g);x=Math.max(B.x0,Math.min(B.x1,x));y=Math.max(B.y0,Math.min(B.y1,y));pts.push([x,y])}out.push(pts)}
  s.cracks=out;s.cracksKey=JSON.stringify(B);return out}
/* the falling tiles (Fun): grid cells near the rooflines, each falling, turning like a card and fading */
function wsTiles(s,B){if(s.tiles&&s.tilesKey===JSON.stringify(B))return s.tiles;var Gr=wsGrid(),g=Gr.g,out=[];
  D.wall.pois.filter(function(p){return p.pos.x>=B.x0&&p.pos.x<=B.x1}).forEach(function(p,j){var b=placeBox(p);for(var i=0;i<2;i++){var x=wsFloor((b.x0+b.x1)/2+(wsRand(j*5+i)-0.5)*g*3,Gr.ox,g),y=wsFloor(Math.max(B.y0,b.y0-g*0.5),Gr.oy,g);out.push({x:x,y:y,g:g,d:wsRand(j*9+i),dir:wsRand(j*3+i)<0.5?-1:1})}});
  s.tiles=out;s.tilesKey=JSON.stringify(B);return out}
/* the scope's feathered mask: what of the copy shows (a soft edge hides an imprecise registration) */
function wsMask(x,B,e,f){x.globalCompositeOperation="destination-in";x.filter="blur("+(f*e.sc*e.dpr)+"px)";x.fillStyle=c32(WALL_ART.black,1);x.fillRect(B.x0+f,B.y0+f,B.x1-B.x0-2*f,B.y1-B.y0-2*f);x.filter="none";x.globalCompositeOperation="source-over"}
function wsLayer(e,k,draw,B,alpha){var o=worldOff("ws"+k,e),x=o.getContext("2d");x.setTransform.apply(x,e.base);draw(x);if(B&&!B.wall)wsMask(x,B,e,2*D.wall.plane.pxcm);
  e.ctx.save();e.ctx.setTransform(1,0,0,1,0,0);e.ctx.globalAlpha=alpha==null?1:alpha;e.ctx.drawImage(o,0,0);e.ctx.restore()}
function wsPic(x,B,dx,dy,filter){var pl=D.wall.plane;if(!LIFE.img||!LIFE.img.complete)return;x.save();x.beginPath();x.rect(B.x0,B.y0,B.x1-B.x0,B.y1-B.y0);x.clip();x.filter=filter||"none";x.drawImage(LIFE.img,dx||0,dy||0,pl.w,pl.h);x.restore()}
function wsCrackDraw(x,s,B,k){var pl=D.wall.plane,w=0.3*pl.pxcm,zz=0.6*pl.pxcm;wsCracks(s,B).forEach(function(P,i){var n=P.length-1,upto=Math.max(0,Math.min(n,k*n*(1+wsRand(i+90)*0.25)));if(upto<=0)return;
  // each joint in 4 short legs, each a little off the joint's line (a crack's zigzag)
  x.beginPath();x.moveTo(P[0][0],P[0][1]);for(var j=1;j<=Math.ceil(upto);j++){var a=P[j-1],b=P[j],f=Math.min(1,upto-(j-1)),dx=b[0]-a[0],dy=b[1]-a[1],L=Math.hypot(dx,dy)||1,nx=-dy/L,ny=dx/L;
    for(var q=1;q<=6;q++){var u=Math.min(f,q/6),o=q<6&&u<f?(wsRand(i*31+j*7+q)-0.5)*2*zz:0;x.lineTo(a[0]+dx*u+nx*o,a[1]+dy*u+ny*o);if(u>=f)break}}
  // the crack: a dark core, its broken edge lit a little to one side (the glaze chipped)
  x.lineCap="round";x.lineJoin="miter";x.save();x.translate(0.18*pl.pxcm,0.18*pl.pxcm);x.strokeStyle=c32(WALL_ART.tin,0.45);x.lineWidth=w*0.8;x.stroke();x.restore();
  x.strokeStyle=c32(WALL_ART.under,0.95);x.lineWidth=w;x.stroke()})}
function wsDust(x,s,B,t,r){var pl=D.wall.plane,u=pl.pxcm,n=46;for(var i=0;i<n;i++){var a=wsRand(i),b=wsRand(i+300),life=2.4,ph0=a*life,tt=(t-r.t0+ph0)%life,q=tt/life,
    x0=B.x0+(B.x1-B.x0)*b,y0=B.y0+(B.y1-B.y0)*0.12*a,px=x0+Math.sin(t*1.3+i)*u*1.2,py=y0+q*q*u*18,al=(1-q)*0.55*Math.max(0,1-(t-r.t0)/(r.t1-r.t0)*0.6);
  if(al<=0)continue;x.fillStyle=c32(WALL_ART.tin,al);x.beginPath();x.arc(px,py,u*(0.25+a*0.35),0,7);x.fill()}}
function wsTilesDraw(x,s,B,t,r){var u=(t-r.t0)/Math.max(0.001,r.t1-r.t0);if(u<0||!LIFE.img||!LIFE.img.complete)return;var pl=D.wall.plane,iw=LIFE.img.naturalWidth/pl.w,ih=LIFE.img.naturalHeight/pl.h;
  wsTiles(s,B).forEach(function(T){var q=Math.max(0,Math.min(1,(u-T.d*0.5)/0.5));if(q<=0){return}var y=T.y+q*q*T.g*4,rot=T.dir*q*Math.PI*0.9,sq=Math.abs(Math.cos(q*Math.PI*1.5));
    // its gap left in the wall, then the tile falling, turning like a card (its width the card's turn)
    x.fillStyle=c32(WALL_ART.under,0.55);x.fillRect(T.x,T.y,T.g,T.g);x.save();x.globalAlpha=1-q*0.85;x.translate(T.x+T.g/2,y+T.g/2);x.rotate(rot*0.3);x.scale(Math.max(0.08,sq),1);
    x.drawImage(LIFE.img,T.x*iw,T.y*ih,T.g*iw,T.g*ih,-T.g/2,-T.g/2,T.g,T.g);x.restore()})}
/* the rebuilt still: the colour back and the new Baixa's grid drawn faintly over it (Pombal's plan, a reconstruction) */
function wsGridDraw(x,B,al){var pl=D.wall.plane,Gr=wsGrid(),g=Gr.g*2;x.strokeStyle=c32(WALL_ART.fx,0.55*al);x.lineWidth=0.25*pl.pxcm;x.beginPath();
  for(var gx=wsFloor(B.x0,Gr.ox,g)+g;gx<B.x1;gx+=g){x.moveTo(gx,B.y0);x.lineTo(gx,B.y1)}for(var gy=wsFloor(B.y0,Gr.oy,g)+g;gy<B.y1;gy+=g){x.moveTo(B.x0,gy);x.lineTo(B.x1,gy)}x.stroke()}
var WS_ASH="grayscale(1) brightness(0.74) contrast(0.92)";
/* one still of the Calm and Reduce Motion forms */
function wsStillDraw(e,s,B,key,al){if(al<=0||key==="before")return;
  if(key==="cracks")wsLayer(e,"st1",function(x){wsCrackDraw(x,s,B,1)},B,al);
  else if(key==="ash")wsLayer(e,"st2",function(x){wsPic(x,B,0,0,WS_ASH);wsCrackDraw(x,s,B,1)},B,al);
  else if(key==="rebuilt")wsLayer(e,"st3",function(x){wsGridDraw(x,B,1)},B,al)}
on("world.drawUnder",function(e,now){var s=G.scene;if(!s||s.phase==="offer")return;var p=s.plan,t=s.t,B=wsScope(s),pl=D.wall.plane;WORLD.busy=true;
  if(p.form!=="full"){var St=sceneStillAt(p,Math.min(t,p.len_s-0.001));if(s.phase==="lines")St={i:3,key:"rebuilt",next:0};if(!St)return;wsStillDraw(e,s,B,St.key,1-St.next);if(St.next>0)wsStillDraw(e,s,B,p.stills[St.i+1].key,St.next);s.still=St.key;return}
  var R=p.parts.filter(function(q){return q.key==="rumble"})[0],C=p.parts.filter(function(q){return q.key==="cracks"})[0],Q=p.parts.filter(function(q){return q.key==="quiet"})[0];
  // the rumble: the wall's own copy shaken (mm -> the wall's units), decaying; its dust or its falling tiles
  var sh=sceneShakeAt(p,t),mm=pl.pxcm/10;s.shake=sh;if(sh.k>0)wsLayer(e,"rumble",function(x){wsPic(x,B,sh.x*mm,sh.y*mm);if(p.dust)wsDust(x,s,B,t,R);if(p.falling)wsTilesDraw(x,s,B,t,R)},B);
  // the quiet: ash grey (eased in over 2 s), then the colour back under the rebuilding line
  var ash=Q?Math.max(0,Math.min(1,(t-Q.t0)/2)):0;if(s.phase==="lines")ash*=Math.max(0,1-(t-s.rebuildAt)/2.5);s.ash=ash;
  if(ash>0)wsLayer(e,"ash",function(x){wsPic(x,B,0,0,WS_ASH)},B,ash);
  // the cracks: along the tile grid, then they stay (fading with the ash under the rebuilding line)
  var ck=C?Math.max(0,Math.min(1,(t-C.t0)/Math.max(0.001,C.t1-C.t0))):0;s.crackK=ck;if(ck>0)wsLayer(e,"cracks",function(x){wsCrackDraw(x,s,B,ck)},B,s.phase==="lines"?Math.max(0.15,ash):1);
  if(s.phase==="lines"&&p.version==="fun")wsLayer(e,"grid",function(x){wsGridDraw(x,B,Math.min(1,(t-s.rebuildAt)/2))},B)});

/* ----- the voice registry (services/voice-coverage.js): each scene's lines for each audience, the offer at each visit's length ----- */
on("voice.lines",function(R){(D.wall.scenes||[]).forEach(function(sc){var nm=sc.name;R.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
    R.add("world/wall-scene","Scene · "+nm+" · the notice"+who,R.tx(sc.words.notice));
    SCENE_LENGTHS.forEach(function(k){R.add("world/wall-scene","Scene · "+nm+" · the offer, "+k+who,fmt(R.tx(sc.words.offer),sc.len[k]))});
    R.add("world/wall-scene","Scene · "+nm+" · the quiet"+who,R.tx(sc.words.quiet));R.add("world/wall-scene","Scene · "+nm+" · the rebuilding"+who,R.tx(sc.words.rebuild));
    R.add("world/wall-scene","Scene · the offer's Remind"+who,R.tx("ws_offer_remind"));R.add("world/wall-scene","Scene · the offer, going on without it"+who,R.tx("ws_offer_on"))})})});

/* ----- Editor: Places › The wall › On the wall, a foldout per scene (like its uses) ----- */
var WS_SCOPES=[["wall","The whole wall"],["region","The place's region"]];
on("wallOnWall.after",function(h){return h+(D.wall.scenes||[]).map(function(sc,i){var b="D.wall.scenes."+i,p=placeById(sc.place),pl=scenePlan(sc,wsCtx());
  return fo("wsc:"+sc.id,'Scene · '+esc(sc.name)+' <span class="sub">· '+esc(p?L(p.name):"")+', '+pl.len_s+' s now, Solemn</span>',null,function(){
    return rowRo("Told at",(p?L(p.name):"?")+" · its step's On the wall row picks it (Places › the place › Guide script)","A scene starts the one way anything on the wall starts: a step's On the wall row. It plays after that step's line, offered first (Show me / Just tell me).")+
      row("Scope",pseg(b+".scope",WS_SCOPES.map(function(x){return x[0]}),WS_SCOPES.map(function(x){return x[1]})),"Where it plays: the whole wall, or the place's region only. A tier 0-1 phone and a Quick visit always get the region (a fixed rule: less to draw, a shorter scene).")+
      SCENE_LENGTHS.map(function(k){return row("Length · "+(k==="quick"?"Quick":k==="classic"?"Classic":"Deep"),pslider(b+".len."+k,10,90,5),"How long it lasts on a "+k+" visit (s); the offer says it (“About "+sc.len[k]+" seconds”).")}).join("")+
      row("Sensitive notice",mpTx(sc.words.notice),"One line said and shown before the offer: what the scene shows, plainly (tens of thousands died in 1755: no thrill, and the rebuilding always follows).")+
      row("Minimum age",pslider(b+".minAge",0,16,1),"Under it the scene is not offered (this audience's youngest age: Fun 7, Expert 12).")+
      row("Haptics under Reduce Motion",pseg(b+".haptics.rm",["false","true"],["Off","On"]),"The rumble's pulses follow the phone's haptics (App › Sound and haptics, the visitor's Vibration); under Reduce Motion none unless this is On.")+
      row("The offer",mpTx(sc.words.offer),"Azu's ask, {0} its length in seconds for the visit.")+row("The quiet line",mpTx(sc.words.quiet,true),"Said in the balloon as the wall turns ash grey.")+row("The rebuilding line",mpTx(sc.words.rebuild,true),"Said after the scene, always (skipped or not): the city that rose again.")+
      rowRo("Mood","Solemn","While it is offered and plays: Azu serious, no jokes, no celebrate (fixed).")+
      rowRo("Its record",TXT("recon_label")+" · "+TXT("howknow_title"),"The Reconstruction label at the top while it plays; a tap opens How we know (Library › its record).")+
      sc.parts.map(function(q){return rowRo("Part · "+q.name,"Full: "+q.full+". Fun: "+q.fun+". Calm: "+q.calm+". Reduce Motion: "+q.reduced+". Still: "+q.still+".","Its forms, declared (a build check fails a part without one); under 3 flashes a second ("+q.flash_hz+" now).")}).join("")},3)}).join("")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.scenes\\.|"));
/* each row's demo: the tour on the wall at the 1755 step, the offer shown */
function wsDemo(){var st=D.tour.guideSteps.filter(function(x){return x.onWall&&sowScene(x.onWall)})[0];if(st)wtDemoTour(st.id)}
rowDemos(function(key){if(/^D\.wall\.scenes\./.test(key)||/^tx:ws_quake_/.test(key))return{wall:true,wait:0,act:wsDemo,ring:".wt-ball|.wtour"}});
