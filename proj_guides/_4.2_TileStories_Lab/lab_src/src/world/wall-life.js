/* Wall Life (merge P4.1, from the frozen World Lab's 08_wall_life.js): the wall's uses of the Wall Life looks played on the wall: the
   wall's own (D.wall.onWall, Places › The wall › On the wall) and each place's (its world.onWall, Places › the POI › On the wall), each
   resolved (core/effects.js effectResolve: the look's knobs, the use's intensity, the gate's form) and drawn by its look's template
   (repaint, flat animation, hinged piece, agent on a path, particles, screen guest). When each plays: its cue (In view: a repaint reveals
   once, a flat animation loops, an agent, particles and a guest come every N-M s; Focus: a hinged piece opens on the place's tap and
   closes with it). How much at once: the director (EffectDirector) holds App policy (D.app.effectPolicy: one showcase, at most N loops in
   view): a loop waits for a free slot, a showcase for the one before it. The gate's still form: a repeating part and a guest hide, a
   flat animation shows its still frame, a repaint and a hinged piece show their end at once. Unity: EffectDirector (the policy at run
   time), each template a prefab (PSD Importer + 2D Animation, ProBuilder slab, Spline Animate, Particle System, UI Toolkit guest).
   Round P9.1 (calls 110-111):
   - A use cued by a tour step (cue Tour step / Guide line: the step's On the wall row, world/step-onwall.js) plays only when fired
     (lifeFire), one run, as a moment: one at a time (the showcase slot), a fire that waited past its step dropped; its still form
     stands still for the run (the ship at the quay).
   - The told place's spotlight (world.told, world/world-tour.js; App › 1.5 › During a tour: Dimmed): the loops outside the place pause,
     at most one quiet loop plays inside it; As is: they play. Either way every use keeps off the place's box and its name (the tram
     fades out before it and back in after: lifeAvoid), the place's own uses off its name only.
   - A scene takes the wall (world/wall-scene.js sets LIFE.suspend): every use is suspended while it plays.
   Unity: the EffectDirector's tour state (the told place, its avoid boxes) and its moment queue; the agent's Spline Animate fades its
   sprite inside an avoid box.
   Round P9.3 (calls 114-115): the templates that play a file (the Living panel, the flow looks, depth layers, a sound on a region, a
   figure's sprite sheet) are world/wall-hosts.js's, each down the ladder (the file, its code twin, its still); the video and the flow
   loop in a loop slot, the layers and the sound stand (no slot). */

/* round L3f (M3h): the seven kinds Wall Life draws, each a record Unity ports as data (WallLifeKindRecord, one list in the app's policy):
   its part (the template), where it stands, when it plays (its trigger) and its budget by device tier: Full, Still (the look's still form)
   or Off on a Low, Mid and High phone (LAB.deviceTier 0, 1, 2: Services' DeviceTierRule; Battery saver one step down), beside the look's
   cost class against the wall's budget. Edited in place at Library › 5.2 › Looks by kind › Wall Life looks › The seven kinds
   (editor/looks.js). The file-played parts (a video, a flow, depth layers, a sound) are world/wall-hosts.js's media ladder, not kinds. */
var LIFE_WHERE={region:"a place's shape (its region) or a box on the wall",path:"a path along the wall (a place's line, or the use's own path)",band:"a band of the wall (a box; the roofs and sky by default)",points:"points on the wall, one light each",edge:"the screen's edge (left or right), over the wall"};
var LIFE_WHEN={reveal:"once, when its place appears (the wipe), then held",loop:"a loop while in view (it takes a loop slot)",focus:"opens on its place's tap, closes with it",every:"every N to M seconds while in view (a loop slot a run)",stand:"there while in view (no slot)"};
var LIFE_TIERS=["low","mid","high"],LIFE_FORMS=["full","still","off"];
D.effects.lifeKinds=[
  {part:"repaint",name:"Repaint",where:"region",when:"reveal",tiers:{low:"still",mid:"full",high:"full"}},
  {part:"flat",name:"Flat animation",where:"region",when:"loop",tiers:{low:"still",mid:"full",high:"full"}},
  {part:"hinged",name:"Hinged piece",where:"region",when:"focus",tiers:{low:"still",mid:"full",high:"full"}},
  {part:"agent",name:"Agent on a path",where:"path",when:"every",tiers:{low:"off",mid:"full",high:"full"}},
  {part:"particles",name:"Particles",where:"band",when:"every",tiers:{low:"off",mid:"still",high:"full"}},
  {part:"glow",name:"Glowing points",where:"points",when:"stand",tiers:{low:"still",mid:"full",high:"full"}},
  {part:"guest",name:"Screen guest",where:"edge",when:"every",tiers:{low:"full",mid:"full",high:"full"}}];
function lifeKind(part){return(D.effects.lifeKinds||[]).filter(function(k){return k.part===part})[0]||null}
/* a part's form on this phone's tier (full · still · off); a part that is not a kind (a file-played one): full */
function lifeTierForm(part,tier){var k=lifeKind(part);if(!k)return"full";var t=tier==null?(LAB.deviceTier==null?2:LAB.deviceTier):tier;return k.tiers[LIFE_TIERS[Math.max(0,Math.min(2,t))]]||"full"}

/* the wall's uses, the wall's own first, each with its place (null: the wall's) */
/* the wall's Wall Life uses (a place's 3D on the wall is media/model.js's: its look's kind tells them apart) */
function lifeUses(){var out=(D.wall.onWall||[]).map(function(u){return{u:u,p:null}});D.wall.pois.forEach(function(p){(p.world.onWall||[]).forEach(function(u){out.push({u:u,p:p})})});
  return out.filter(function(o){var r=effectResolve(o.u);return r&&r.kind==="wall life"})}
/* a use's anchor shape on its place */
function lifeShape(o){return o.p?o.p.world.shapes.filter(function(sh){return sh.key===(o.u.placement&&o.u.placement.anchor)})[0]||null:null}
/* the template's way to play: once at the reveal, a loop, every N-M s, or on focus */
function lifeTrigger(o,r){var part=r.o.part,k=lifeKind(part);if(o.u.cue==="step"||o.u.cue==="line"||o.u.cue==="moment")return"cue";if(part==="hinged"||o.u.cue==="focus")return"focus";if(k)return k.when;if(part==="video"||part==="flow")return"loop";if(part==="layers"||part==="sound"||part==="glow")return"stand";return"every"}
/* a showcase is a moment that transforms the wall (its look a transition: a repaint, a piece that opens); every other use is a loop */
function lifeShowcase(r){return(r.motion||EFFECT_KINDS["wall life"].motion)==="transition"}
/* how long one run lasts (s) */
function lifeRunLen(o,r){var k=r.o.part,v=r.o,pl=D.wall.plane;if(k==="agent"){var sh=lifeShape(o);return sh?wallLen(wallShape(sh,pl.pxcm).pts)/(v.speed_cm_s*pl.pxcm)+0.6:4}
  if(k==="particles")return(pl.w+60)/(v.speed_cm_s*pl.pxcm);if(k==="guest")return 0.7+v.stay_s+0.7;if(k==="flat")return 4;if(k==="hinged")return v.dur_s*2+2;if(k==="repaint")return(+v.wipe_s||0)+4;return 2}
/* is the use's anchor on the phone now (a wall's use: always) */
function lifeInView(o){var sh=lifeShape(o),b=sh?wallBox(sh.knots.map(function(q){return[q.x,q.y]})):(o.u.placement||{}).box||(o.u.placement||{}).part?lifeBox(o):null;if(!b)return true;var a=worldToScreen(b.x0,b.y0),z=worldToScreen(b.x1,b.y1);return z.x>0&&a.x<ph.offsetWidth&&z.y>0&&a.y<ph.offsetHeight}

/* show: a moment playing (world/wall-show.js, round P10.8): {name, fire: {useId: {at, len, still, why}}}, null when none */
var LIFE={run:{},showUntil:-1e9,img:null,fire:{},drawn:{},suspend:"",show:null};
function lifeReset(){LIFE.run={};LIFE.showUntil=-1e9;LIFE.fire={}}
/* a tour step's moment (world/step-onwall.js): the use plays one run when the showcase slot is free; a fire not played within ttl s
   (its step moved on) is dropped. Returns false for a use the wall lacks */
var LIFE_FIRE_TTL=8;
/* round P10.8 (_4.5 E2): while a moment plays (LIFE.show), a fire is one of its parts: o {len (s), still (its still frame: Calm's and
   Reduce Motion's stills)}; the moment's parts play together, each its own run (no showcase slot), and every other use waits */
function lifeFire(id,why,o){var u=lifeUses().filter(function(x){return x.u.id===id})[0];if(!u)return false;var now=performance.now()/1000;
  if(LIFE.show&&o){LIFE.show.fire[id]={at:now,len:+o.len||4,still:!!o.still,why:why||""};worldKick();return true}
  LIFE.fire[id]={at:now,why:why||"",ttl:LIFE_FIRE_TTL};worldKick();return true}
function lifeRand(a,b){return a+Math.random()*Math.max(0,b-a)}
/* every use's state now (the director: App policy's slots): {o, r, trig, env 0..1, run 0..1 or -1, t, still, waiting}. The loops in view
   share pol.loops slots: the runs already playing keep theirs, then the flat animations take theirs in order, then a run that is due
   starts if a slot is free (else it waits); a showcase starts only once the one before it has ended */
function lifeStates(now){var pol=D.app.effectPolicy,loops=0,out=[],due=[],ease=function(v){v=Math.max(0,Math.min(1,v));return 1-Math.pow(1-v,3)},
    T=WORLD.told,spot=!!(T&&T.dim),inside=0;
  lifeUses().forEach(function(o){var r=effectResolve(o.u);if(!r)return;var tf=lifeTierForm(r.o.part),trig=lifeTrigger(o,r),still=r.fx.form==="still"||tf==="still",id=o.u.id,
      R=LIFE.run[id]||(LIFE.run[id]={next:-1,runStart:-1e9,openT:-1e9,closeT:-1e9}),start=(o.p?placeStart(o.p):WORLD.t0)+(r.o.delay_s||0),
      st={o:o,r:r,R:R,trig:trig,start:start,env:0,run:-1,t:0,still:still,waiting:false,on:lifeInView(o)&&now>=start,paused:""};
    out.push(st);st.tier=tf;
    // round L3f: the kind's budget on this phone's tier: Off, it waits (Still: its still form, above)
    if(tf==="off"){st.on=false;st.paused="off on a "+LIFE_TIERS[LAB.deviceTier==null?2:LAB.deviceTier]+" phone (its kind's budget)";return}
    // a scene takes the wall: everything waits
    if(LIFE.suspend){st.on=false;st.paused=LIFE.suspend;return}
    // round B1: the cue Time and date: the use plays while its When fits the wall's time (world/time-plan.js whenFits); outside it, it
    // waits, and plays again from its start when the time comes back
    // (round Time 80 %, W4: any use may carry a When, the cue Time and date is the use with no other trigger: the carriage until 1755,
    // the lanterns at dusk and night)
    if((o.u.cue==="time"||o.u.when)&&!whenFits(o.u.when)){st.on=false;st.paused="its When ("+whenWords(o.u.when)+")";R.runStart=-1;R.openT=-1e9;return}
    // and a place's uses follow its presence through time (world/time-wall.js: not built yet, gone)
    var tw=firstAnswer("life.timeWait",o);if(tw){st.on=false;st.paused=tw;R.runStart=-1;R.openT=-1e9;return}
    // a moment plays (round P10.8): its fired parts play together, each one run of its own length; every other use waits
    if(LIFE.show){var M=LIFE.show.fire[id];st.show=true;if(!M){st.on=false;st.paused="the moment “"+LIFE.show.name+"”";return}
      var tt=now-M.at;st.on=true;if(tt<0||tt>M.len){st.env=0;return}st.t=tt;WORLD.busy=true;R.why=M.why;
      if(M.still||still){st.still=true;st.env=1;st.run=0.5;return}
      st.env=trig==="reveal"?Math.min(1,tt/Math.max(0.05,+r.o.wipe_s||0.05)):Math.min(1,tt/0.4,(M.len-tt)/0.4);st.run=Math.min(1,tt/Math.max(0.05,Math.min(M.len,lifeRunLen(o,r))));return}
    // a step's moment: one run when fired, in the showcase slot (one moment at a time)
    if(trig==="cue"){st.on=true;var rl=lifeRunLen(o,r),F=LIFE.fire[id];if(F&&now-F.at>F.ttl){delete LIFE.fire[id];F=null}
      if(F){if(now<LIFE.showUntil){st.waiting=true;return}R.runStart=now;LIFE.showUntil=now+rl;R.why=F.why;delete LIFE.fire[id]}
      // round P10.9: a fired transition opens over its own time and closes at its run's end (a repaint's wipe, a hinged piece's swing)
      if(now-R.runStart<=rl){var tq=now-R.runStart,rp=r.o.part==="repaint"?+r.o.wipe_s||0:r.o.part==="hinged"?+r.o.dur_s||0:0;st.run=Math.max(0,Math.min(1,tq/rl));st.env=rp>0?Math.max(0,Math.min(1,tq/rp,(rl-tq)/Math.min(rp,0.6))):1;st.t=tq;WORLD.busy=true}return}
    // the told place's spotlight: the loops outside it pause, one quiet loop inside it plays
    if(spot&&trig!=="focus"){if(!o.p||o.p.id!==T.id){st.on=false;st.paused="outside the told place";return}if(!lifeShowcase(r)&&++inside>1){st.on=false;st.paused="one loop inside the told place";return}}
    if(!st.on||still||trig!=="every")return;var rl=lifeRunLen(o,r);if(now-R.runStart<=rl){loops++;st.run=Math.max(0,Math.min(1,(now-R.runStart)/rl));st.env=1;st.t=now-R.runStart}});
  /* the continuous loops leave one slot to the wall's occasional runs (the birds, a guest) while any is in view: three always-on hosts
     (a flow, a curtain, a living panel) would otherwise hold every slot and the occasional ones would never play */
  var loopCap=pol.loops-(pol.loops>1&&out.some(function(x){return x.on&&!x.still&&x.trig==="every"})?1:0)-pipe("effects.loopsTaken",0);
  out.forEach(function(st){var o=st.o,r=st.r,R=st.R,show=lifeShowcase(r),start=st.start;if(!st.on||st.trig==="cue"||st.show)return;
    // a use that stands (depth layers, a sound): there while in view, no loop slot
    if(st.trig==="stand"){st.env=1;return}
    if(st.still){if(st.trig!=="every")st.env=1;return}
    if(st.trig==="loop"){if(loops>=loopCap){st.waiting=true;return}loops++;st.env=Math.min(1,(now-start)/0.5);st.run=((now-start)/lifeRunLen(o,r))%1;st.t=now-start;return}
    if(st.trig==="reveal"){var d=r.o.wipe_s||0;if(R.runStart<0){if(show&&now<LIFE.showUntil){st.waiting=true;return}R.runStart=now;if(show)LIFE.showUntil=now+d}
      st.env=d?Math.min(1,(now-R.runStart)/d):1;st.t=now-R.runStart;return}
    if(st.trig==="focus"){var dd=r.o.dur_s||0,isF=o.p&&WORLD.focus===o.p.id,closeOn=r.o.close_on_unfocus!==false;
      if(isF&&R.openT<WORLD.focusT0){if(show&&now<LIFE.showUntil){st.waiting=true;return}R.openT=now;R.runStart=now;if(show)LIFE.showUntil=now+dd}
      if(!isF&&R.openT>R.closeT&&closeOn)R.closeT=now;var open=R.openT>R.closeT;
      st.env=R.openT<0?0:dd?(open?ease((now-R.openT)/dd):1-ease((now-R.closeT)/dd)):(open?1:0);st.t=now-R.openT;return}
    if(st.run<0)due.push(st)});
  /* every N-M s: a due run starts in a free slot (a guest that hides on a card waits while one is open) */
  due.forEach(function(st){var o=st.o,r=st.r,R=st.R,rl=lifeRunLen(o,r);if(R.next<0)R.next=st.start+lifeRand(0.5,2);if(now<R.next)return;
    if(r.o.hide_on_card&&(ui.stop!=="closed"||ui.tap)){R.next=now+1.2;return}if(loops>=pol.loops){st.waiting=true;return}
    loops++;R.runStart=now;R.next=now+rl+lifeRand(r.o.every_min_s,r.o.every_max_s);st.run=0;st.env=1;st.t=0});
  return out}
/* the states as data (the tests' and the Editor's view of what plays now) */
function lifeNow(){var now=performance.now()/1000;return lifeStates(now).map(function(s){return{id:s.o.u.id,look:s.r.id,form:s.r.fx.form,trig:s.trig,env:Math.round(s.env*100)/100,run:s.run,waiting:s.waiting,loop:!lifeShowcase(s.r),on:s.on,paused:s.paused,tier:s.tier,place:s.o.p?s.o.p.id:"",why:s.R.why||""}})}
/* the boxes a use keeps off while a place is told (wall units, a margin round them): the told place's box and its name for every other
   use; its name only for the place's own uses (they act inside it) */
function lifeAvoid(s){var T=WORLD.told,m=1.5*D.wall.plane.pxcm,bx=[];if(T){var own=s.o.p&&s.o.p.id===T.id;if(!own&&T.box)bx.push(T.box);if(T.label)bx.push(T.label)}
  bx=bx.concat(lifeOfferBoxes());return bx.map(function(b){return{x0:b.x0-m,y0:b.y0-m,x1:b.x1+m,y1:b.y1+m}})}
/* round P10.4 (the P10.3 review: the tram showed half under the ambient offer, a yellow block over its top edge): an offer by Azu over
   the wall (the Stop toast's Message: the ambient offer, the route's Continue, the welcome's doors) is an avoid box too, so a passing use
   fades out before it and back in after; read once a frame (LIFE.offB). Unity: the EffectDirector's avoid boxes gain the toast's screen
   rect, unprojected onto the wall */
function lifeOfferBoxes(){if(LIFE.offB)return LIFE.offB;LIFE.offB=[].map.call(ph.querySelectorAll(".rt-offer"),function(e){var r=phRect(e),a=worldFromScreen(r.l,r.t),b=worldFromScreen(r.l+r.w,r.t+r.h);
  return{x0:Math.min(a.x,b.x),y0:Math.min(a.y,b.y),x1:Math.max(a.x,b.x),y1:Math.max(a.y,b.y)}});return LIFE.offB}
/* how much of a drawn box shows (0..1): 0 inside an avoid box, fading in over FADE wall units outside it */
function lifeAvoidK(bx,av){var f=2*D.wall.plane.pxcm,k=1;av.forEach(function(a){var dx=Math.max(a.x0-bx.x1,bx.x0-a.x1,0),dy=Math.max(a.y0-bx.y1,bx.y0-a.y1,0),d=Math.max(dx,dy);k=Math.min(k,d<=0?0:Math.min(1,d/f))});return k}

/* ----- one frame: the repaint and the flat animation under the places, the rest over them, the guest on the screen ----- */
function lifeDraw(e,now,layer){if(!prefOf("life"))return;if(!LIFE.img){LIFE.img=new Image();LIFE.img.onload=worldKick;LIFE.img.src=WALLS.lisbon.img()}
  if(layer==="under")LIFE.offB=null;var sts=layer==="under"?(LIFE.cur=lifeStates(now)):LIFE.cur||[];if(layer==="under")lifeHostsFrame(e,layer);
  sts.forEach(function(s){var k=s.r.o.part,sh=lifeShape(s.o);if(s.env>0&&s.env<1||s.run>=0||s.trig==="loop"&&s.env>0||s.waiting)WORLD.busy=true;
    if(layer==="under"){if(k==="repaint")lifeRepaint(e,s,sh);if(k==="flat")lifeFlat(e,s,sh);if(s.env>0&&s.on){if(k==="flow")lifeFlow(e,s,now);if(k==="video")lifeVideo(e,s,now);if(k==="layers")lifeLayers(e,s)}}
    else{if(k==="hinged")lifeHinged(e,s,sh);if(k==="agent")lifeAgent(e,s,sh);if(k==="particles")lifeParticles(e,s,sh);if(k==="guest")lifeGuest(e,s);if(k==="sound"&&s.env>0&&s.on)lifeSound(e,s);if(k==="glow"&&s.env>0&&s.on)lifeGlow(e,s)}});
  if(layer!=="under")lifeHostsFrame(e,layer)}
var LIFE_LOOKS={colour:"sepia(0.6) saturate(1.9) hue-rotate(-14deg) brightness(1.06)",night:"brightness(0.5) saturate(0.7) contrast(1.1)",cartoon:"saturate(2.2) contrast(1.5) brightness(1.05)",then:"sepia(0.85) contrast(1.15) brightness(0.95)",
  /* round P10.8: golden light (the show's end on the palace): warmer and brighter, never darker */
  golden:"sepia(0.3) saturate(1.3) brightness(1.18)"};
/* round Time 80 % (W4): lanterns, each point a warm glow and a small lit core; a slow flicker (flicker_hz, its depth flicker: 0 steady) */
function lifeGlow(e,s){var c=e.ctx,v=s.r.o,pts=(s.o.u.placement||{}).points||[],R=v.size_cm*e.pl.pxcm,t=s.still?0:s.t;if(v.flicker>0&&!s.still)WORLD.busy=true;
  c.save();c.globalCompositeOperation="lighter";pts.forEach(function(p,i){var f=1-v.flicker*0.5*(1+Math.sin(2*Math.PI*v.flicker_hz*t+i*1.7)),a=s.env*f,g=c.createRadialGradient(p[0],p[1],0,p[0],p[1],R);
    g.addColorStop(0,c32(LIFE_ART.glow,0.9*a));g.addColorStop(0.35,c32(LIFE_ART.glowEnd,0.45*a));g.addColorStop(1,c32(LIFE_ART.glowEnd,0));c.fillStyle=g;c.fillRect(p[0]-R,p[1]-R,2*R,2*R);
    c.fillStyle=c32(LIFE_ART.lit,a);c.beginPath();c.arc(p[0],p[1],R*0.14,0,2*Math.PI);c.fill()});c.restore()}
/* the art's colours (Color32) */
var LIFE_ART={night:[25,40,100],glow:[255,200,110],glowEnd:[255,160,60],warm:[247,199,122],deep:[90,46,18],fold:[90,60,30],frame:[60,40,25],
  lit:[255,205,120],dark:[40,18,8],wood:[107,74,46],tram:[232,197,71],tramBand:[59,42,18],glass:[207,231,245],wire:[42,42,42],wheel:[34,34,34],
  bird:[18,18,24],mist:[236,241,248],guest:[47,111,179],guestInk:[20,36,58]};
function lifeRepaint(e,s,sh){if(s.env<=0||!LIFE.img.complete)return;var g=sh?wallShape(sh,e.pl.pxcm):null,B0=!sh&&lifeBox(s.o);
  // round P10.8: a repaint placed on a named part's box (the palace in light) repaints that box
  if(B0)g={closed:true,pts:[[B0.x0,B0.y0],[B0.x1,B0.y0],[B0.x1,B0.y1],[B0.x0,B0.y1]]};if(!g||!g.closed)return;var v=s.r.o,pl=e.pl,o=worldOff("repaint",e),x=o.getContext("2d");
  // round P10.9 (study _4.4 §4.1: Repaint takes a picture): the use's picture record over its box when it plays (world/wall-hosts.js's
  // ladder: the file, else this look's code repaint, its twin), labelled; the reveal the same
  var rec=whRec(s.o),rg=rec&&rec.kind==="picture"?whRung(s,rec):null,I=rg&&rg.rung==="file"?whImg(rec.file):null,fb=rec&&rec.fits&&rec.fits.box;s.host=rg?rg.rung:"code";
  x.setTransform.apply(x,e.base);if(I&&I.ok&&fb){x.clearRect(-1e4,-1e4,2e4,2e4);x.drawImage(I.im,fb[0],fb[1],fb[2]-fb[0],fb[3]-fb[1]);WH.labels[s.o.u.id]={rec:rec.id,box:{x0:fb[0],y0:fb[1],x1:fb[2],y1:fb[3]}}}
  else{x.filter=LIFE_LOOKS[v.look]||"none";x.drawImage(LIFE.img,0,0,pl.w,pl.h);x.filter="none"}
  if(v.look==="golden"){x.globalCompositeOperation="source-atop";x.fillStyle=c32(LIFE_ART.warm,0.22);x.fillRect(0,0,pl.w,pl.h);x.globalCompositeOperation="source-over"}
  if(v.look==="night"){x.globalCompositeOperation="source-atop";x.fillStyle=c32(LIFE_ART.night,0.38);x.fillRect(0,0,pl.w,pl.h);x.globalCompositeOperation="lighter";
    s.o.p.world.shapes.filter(function(q){return q.type==="points"}).forEach(function(W){W.knots.forEach(function(q){var gr=x.createRadialGradient(q.x,q.y,0,q.x,q.y,9);gr.addColorStop(0,c32(LIFE_ART.glow,0.95));gr.addColorStop(1,c32(LIFE_ART.glowEnd,0));x.fillStyle=gr;x.fillRect(q.x-10,q.y-10,20,20)})});
    x.globalCompositeOperation="source-over"}
  var b=wallBox(g.pts),fe=v.feather_cm*pl.pxcm*e.sc*e.dpr*0.5;x.globalCompositeOperation="destination-in";if(fe>0)x.filter="blur("+fe+"px)";x.fillStyle=c32(WALL_ART.black,1);x.fill(wallPath(g.pts,true));x.filter="none";
  if(s.env<1&&v.reveal==="brush"){var rows=5,hh=(b.y1-b.y0)/rows,P=[];for(var i=0;i<=rows;i++){var y=b.y0+hh*(i+0.5),l=i%2?b.x1+8:b.x0-8,rr=i%2?b.x0-8:b.x1+8;P.push([l,y],[rr,y+hh*0.35])}
    var part=wallSlice(P,0,P.length-1,s.env);x.globalCompositeOperation="destination-in";x.lineWidth=hh*1.5;x.lineCap="round";x.lineJoin="round";x.strokeStyle=c32(WALL_ART.black,1);
    if(part.length>1)x.stroke(wallPath(part,false));else x.clearRect(-1e4,-1e4,2e4,2e4)}
  // round P10.9: the reveal along the tile grid: half-tile cells from the ground up, each row left to right (the colour comes back tile
  // by tile; Unity: a per-cell threshold in the repaint's Shader Graph)
  else if(s.env<1&&v.reveal==="grid"){var Tg=D.wall.tiles||{cm:14,ox:0,oy:0},gg=Tg.cm*pl.pxcm/2,cells=[];for(var cy=Tg.oy+Math.floor((b.y1-0.01-Tg.oy)/gg)*gg;cy+gg>b.y0;cy-=gg)for(var cx=Tg.ox+Math.floor((b.x0-Tg.ox)/gg)*gg;cx<b.x1;cx+=gg)cells.push([cx,cy]);
    var nn=Math.ceil(s.env*cells.length);x.globalCompositeOperation="destination-in";x.fillStyle=c32(WALL_ART.black,1);x.beginPath();cells.slice(0,nn).forEach(function(q){x.rect(q[0],q[1],gg,gg)});if(nn>0)x.fill();else x.clearRect(-1e4,-1e4,2e4,2e4)}
  else if(s.env<1){var wx=b.x0+(b.x1-b.x0+20)*s.env,gw=x.createLinearGradient(wx-20,0,wx,0);gw.addColorStop(0,c32(WALL_ART.black,1));gw.addColorStop(1,c32(WALL_ART.black,0));x.globalCompositeOperation="destination-in";x.fillStyle=gw;x.fillRect(b.x0-30,b.y0-30,b.x1-b.x0+60,b.y1-b.y0+60)}
  var c=e.ctx;if(!o.width||!o.height)return;c.save();c.setTransform(1,0,0,1,0,0);c.globalAlpha=Math.min(1,v.strength);c.drawImage(o,0,0);c.restore()}
function lifeFlat(e,s,sh){if(!sh||s.env<=0)return;var c=e.ctx,v=s.r.o,b=wallBox(sh.knots.map(function(q){return[q.x,q.y]})),w=b.x1-b.x0,hh=b.y1-b.y0,t=(s.still?0:s.t)*v.speed,amp=v.amp_cm*e.pl.pxcm*0.6;
  c.save();c.globalAlpha=s.env;c.beginPath();c.rect(b.x0,b.y0,w,hh);c.clip();
  if(v.cover){var gr=c.createRadialGradient(b.x0+w*.6,b.y0+hh*.4,1,b.x0+w*.6,b.y0+hh*.4,hh);gr.addColorStop(0,c32(LIFE_ART.warm,1));gr.addColorStop(1,c32(LIFE_ART.deep,1));c.fillStyle=gr;c.fillRect(b.x0,b.y0,w,hh)}
  var edge=function(y){return b.x0+w*(0.52+0.1*Math.sin((y-b.y0)/hh*2.4+t*2.1))+amp*Math.sin((y-b.y0)/hh*5+t*3.3)};
  c.beginPath();c.moveTo(b.x0,b.y0);c.lineTo(b.x0+w*0.5,b.y0);for(var i=0;i<=12;i++){var y=b.y0+hh*i/12;c.lineTo(edge(y),y)}c.lineTo(b.x0,b.y1);c.closePath();c.fillStyle=c32(v.color,1);c.fill();
  c.strokeStyle=c32(LIFE_ART.fold,0.35);c.lineWidth=0.6;for(var k=1;k<=3;k++){c.beginPath();for(var j=0;j<=12;j++){var yy=b.y0+hh*j/12,xx=b.x0+(edge(yy)-b.x0)*k/4;j?c.lineTo(xx,yy):c.moveTo(xx,yy)}c.stroke()}
  c.restore();c.save();c.strokeStyle=c32(LIFE_ART.frame,0.8);c.lineWidth=0.8;c.strokeRect(b.x0,b.y0,w,hh);c.restore()}
function lifeHinged(e,s,sh){if(!sh)return;var open=s.env;if(open<=0.001)return;var c=e.ctx,v=s.r.o,b=wallBox(sh.knots.map(function(q){return[q.x,q.y]})),w=b.x1-b.x0,hh=b.y1-b.y0,cy=(b.y0+b.y1)/2,a=open*v.angle_deg*Math.PI/180;
  // round P10.9 (call 174 d): a cover record under the door (Hinged panel takes a picture: the plain wall where the door was, H6's draft),
  // a grain pass from the wall's own glaze beside it hiding its outline; the opening then only inside the door's own shape
  var cov=whRec(s.o),cg=cov&&cov.role==="cover"?whRung(s,cov):null,CI=cg&&cg.rung==="file"?whImg(cov.file):null,cb=cov&&cov.fits&&cov.fits.box;s.host=cg?cg.rung:"code";
  c.save();if(CI&&CI.ok&&cb){var cw=cb[2]-cb[0],ch=cb[3]-cb[1];c.drawImage(CI.im,cb[0],cb[1],cw,ch);if(LIFE.img.complete&&(cov.format||{}).grain){c.globalCompositeOperation="soft-light";c.globalAlpha=0.7;
      c.drawImage(LIFE.img,(cb[0]-cw*1.1)/e.pl.w*LIFE.img.naturalWidth,cb[1]/e.pl.h*LIFE.img.naturalHeight,cw/e.pl.w*LIFE.img.naturalWidth,ch/e.pl.h*LIFE.img.naturalHeight,cb[0],cb[1],cw,ch);c.globalCompositeOperation="source-over";c.globalAlpha=1}
    WH.labels[s.o.u.id]={rec:cov.id,box:{x0:cb[0],y0:cb[1],x1:cb[2],y1:cb[3]}};c.beginPath();c.rect(b.x0,b.y0,w,hh);c.clip(wallPath(sh.knots.map(function(q){return[q.x,q.y]}),true))}
  // call 177 d: the doorway opens dark, with a soft warm glow deep inside (a small dim ember low in the dark, never a lit arch): it sits in
  // the tiles and keeps its mystery
  c.fillStyle=c32(LIFE_ART.dark,1);c.fillRect(b.x0,b.y0,w,hh);
  if(v.interior){var gx=b.x0+w/2,gy=b.y0+hh*.64,gr=c.createRadialGradient(gx,gy,0,gx,gy,Math.min(w,hh)*.5);gr.addColorStop(0,c32(LIFE_ART.warm,0.55*open));gr.addColorStop(0.5,c32(LIFE_ART.deep,0.35*open));gr.addColorStop(1,c32(LIFE_ART.dark,0));c.fillStyle=gr;c.fillRect(b.x0,b.y0,w,hh)}var hw=w/2,N=10,cosA=Math.cos(a),grow=1+0.22*Math.sin(a);
  [-1,1].forEach(function(side){var hinge=side<0?b.x0:b.x1;for(var i=0;i<N;i++){var u0=i/N,u1=(i+1)/N,k=1+(grow-1)*(u0+u1)/2,x0=side<0?hinge+hw*cosA*u0:hinge-hw*cosA*u0,x1=side<0?hinge+hw*cosA*u1:hinge-hw*cosA*u1,
    dx=Math.min(x0,x1),dw=Math.abs(x1-x0)+0.35,dh=hh*k,sx=side<0?b.x0+hw*u0:b.x1-hw*u1;
    if(cosA>0&&LIFE.img.complete)c.drawImage(LIFE.img,sx/e.pl.w*LIFE.img.naturalWidth,b.y0/e.pl.h*LIFE.img.naturalHeight,hw/N/e.pl.w*LIFE.img.naturalWidth,hh/e.pl.h*LIFE.img.naturalHeight,dx,cy-dh/2,dw,dh);
    else{c.fillStyle=c32(LIFE_ART.wood,1);c.fillRect(dx,cy-dh/2,dw,dh)}c.fillStyle=c32(WALL_ART.black,0.4*Math.sin(a)*(0.5+0.5*(u0+u1)/2));c.fillRect(dx,cy-dh/2,dw,dh)}});
  c.restore()}
function lifeAgent(e,s,sh){if(s.run<0)return;var B=!sh&&lifeBox(s.o),pp=(s.o.u.placement||{}).path,P=sh?wallShape(sh,e.pl.pxcm).pts:pp?pp:B?[[B.x0,B.y1],[B.x1,B.y1]]:[];if(P.length<2)return;var c=e.ctx,v=s.r.o,still=s.still,run=still?0.5:s.run,q=wallPointAt(P,wallLen(P)*run),sz=v.size_cm*e.pl.pxcm,dir=q.tx>=0?1:-1,fade=still?1:Math.max(0,Math.min(1,Math.min(run,1-run)*10));
  var w=sz*1.7,hg=v.sprite==="ship"?sz*1.5:sz*0.95,av=lifeAvoid(s),ak=av.length?lifeAvoidK({x0:q.x-w/2,y0:q.y-hg-1,x1:q.x+w/2,y1:q.y},av):1;LIFE.drawn[s.o.u.id]={x0:q.x-w/2,y0:q.y-hg-1,x1:q.x+w/2,y1:q.y,a:fade*ak,at:performance.now(),av:av};
  if(fade*ak<=0.01)return;
  whSheetCover(e,s,fade*ak);
  c.save();c.globalAlpha=fade*ak;c.translate(q.x,q.y);c.scale(dir,1);c.shadowColor=c32(WALL_ART.black,0.45);c.shadowBlur=3*e.dpr;
  // a sprite sheet record plays its frames (world/wall-hosts.js); its twin the look's own code sprite
  if(whSheetAgent(c,s,sz,still)){c.restore();return}
  if(v.sprite==="ship"){lifeShip(c,s,sz,still);c.restore();return}
  if(v.sprite==="carriage"){lifeCarriage(c,s,sz,still);c.restore();return}
  if(v.sprite==="walkers"){lifeWalkers(c,s,sz,still);c.restore();return}
  var bob=Math.sin(s.t*14)*0.25;c.translate(0,-hg/2-1+bob);c.fillStyle=c32(LIFE_ART.tram,1);c.beginPath();c.roundRect(-w/2,-hg/2,w,hg,sz*0.18);c.fill();
  c.shadowBlur=0;c.fillStyle=c32(LIFE_ART.tramBand,1);c.fillRect(-w/2,hg*0.18,w,hg*0.12);c.fillStyle=c32(LIFE_ART.glass,1);for(var i=0;i<3;i++)c.fillRect(-w/2+w*(0.1+i*0.29),-hg*0.32,w*0.22,hg*0.36);
  c.strokeStyle=c32(LIFE_ART.wire,1);c.lineWidth=0.6;c.beginPath();c.moveTo(0,-hg/2);c.lineTo(sz*0.3,-hg/2-sz*0.5);c.stroke();c.fillStyle=c32(LIFE_ART.wheel,1);[-w*0.3,w*0.3].forEach(function(x){c.beginPath();c.arc(x,hg/2,sz*0.12,0,7);c.fill()});
  c.restore()}
function lifeParticles(e,s,sh){if(s.run<0)return;var c=e.ctx,v=s.r.o,run=s.run,n=Math.round(v.count),pl=e.pl,b=sh?wallBox(sh.knots.map(function(q){return[q.x,q.y]})):{x0:0,x1:pl.w,y0:14,y1:90},av=lifeAvoid(s);
  c.save();for(var i=0;i<n;i++){var sd=Math.sin(i*12.9898)*43758.5453,r1=sd-Math.floor(sd),r2=(r1*7.13)%1,x=-30+(pl.w+60)*run+(r1-0.5)*40-i*4,y=b.y0+(b.y1-b.y0)*r2+Math.sin(s.t*1.6+i)*3,sz=3+r1*2.5,flap=Math.sin(s.t*11+i*1.7);
    if(av.length&&lifeAvoidK({x0:x-sz,y0:y-sz,x1:x+sz,y1:y+sz},av)<1)continue;
    c.strokeStyle=c32(LIFE_ART.bird,0.85);c.lineWidth=0.9;c.lineCap="round";c.beginPath();c.moveTo(x-sz,y-sz*0.55*flap);c.quadraticCurveTo(x-sz*0.4,y-sz*0.2,x,y);c.quadraticCurveTo(x+sz*0.4,y-sz*0.2,x+sz,y-sz*0.55*flap);c.stroke()}
  c.restore()}
/* the ship (Ships at the quay): a hull, a mast and a sail, rocking on the water (its still: upright). Unity: a PSD Importer sprite on
   the river front's spline, its rock an Animation clip */
function lifeShip(c,s,sz,still){var w=sz*1.6,hg=sz*0.42,rock=still?0:Math.sin(s.t*2.2)*0.07;c.rotate(rock);
  c.fillStyle=c32(LIFE_ART.wood,1);c.beginPath();c.moveTo(-w/2,-hg);c.lineTo(w/2,-hg);c.lineTo(w*0.38,0);c.lineTo(-w*0.4,0);c.closePath();c.fill();
  c.shadowBlur=0;c.fillStyle=c32(LIFE_ART.tramBand,1);c.fillRect(-w/2,-hg,w,hg*0.22);
  c.strokeStyle=c32(LIFE_ART.wire,1);c.lineWidth=0.7;c.beginPath();c.moveTo(-w*0.05,-hg);c.lineTo(-w*0.05,-hg-sz*1.05);c.stroke();
  c.fillStyle=c32(LIFE_ART.warm,0.95);c.beginPath();c.moveTo(-w*0.02,-hg-sz*0.98);c.quadraticCurveTo(w*0.36,-hg-sz*0.6,w*0.02,-hg-sz*0.12);c.closePath();c.fill();
  c.fillStyle=c32(LIFE_ART.glass,0.9);c.beginPath();c.moveTo(-w*0.08,-hg-sz*0.9);c.quadraticCurveTo(-w*0.34,-hg-sz*0.55,-w*0.08,-hg-sz*0.14);c.closePath();c.fill()}
/* the carriage (round P9.3, the code twin of the carriage's sprite cycle): a coach body on two wheels behind a horse, a small bob.
   Unity: a PSD Importer sprite on the road's spline */
function lifeCarriage(c,s,sz,still){var w=sz*1.5,hg=sz*0.62,bob=still?0:Math.sin(s.t*9)*0.2;c.translate(0,bob);
  c.fillStyle=c32(LIFE_ART.wood,1);c.fillRect(-w*0.15,-hg-sz*0.2,w*0.62,hg);c.fillStyle=c32(LIFE_ART.tramBand,1);c.fillRect(-w*0.15,-hg-sz*0.2,w*0.62,hg*0.18);
  c.fillStyle=c32(LIFE_ART.glass,0.9);c.fillRect(-w*0.08,-hg-sz*0.05+hg*0.2,w*0.18,hg*0.35);
  c.fillStyle=c32(LIFE_ART.deep,1);c.beginPath();c.ellipse(w*0.6,-sz*0.5,w*0.2,sz*0.16,0,0,7);c.fill();c.fillRect(w*0.66,-sz*0.85,sz*0.1,sz*0.35);
  c.strokeStyle=c32(LIFE_ART.wheel,1);c.lineWidth=0.7;[w*0.5,w*0.7].forEach(function(x){c.beginPath();c.moveTo(x,-sz*0.4);c.lineTo(x+(still?0:Math.sin(s.t*8+x)*sz*0.06),0);c.stroke()});
  c.fillStyle=c32(LIFE_ART.wheel,1);[w*0.0,w*0.36].forEach(function(x){c.beginPath();c.arc(x,-sz*0.18,sz*0.18,0,7);c.fill()})}
/* people walking (round P10.8, the code twin of a walkers' sprite cycle): three small figures in a line, each a head and a body, their
   steps a small bob out of step with each other (their still: standing). Unity: a PSD Importer sprite on the square's spline */
function lifeWalkers(c,s,sz,still){[0,1,2].forEach(function(i){var x=-i*sz*0.55,b=still?0:Math.abs(Math.sin(s.t*7+i*1.9))*sz*0.07,col=i===1?LIFE_ART.deep:LIFE_ART.wood;
  c.fillStyle=c32(col,1);c.beginPath();c.ellipse(x,-sz*0.36-b,sz*0.12,sz*0.24,0,0,7);c.fill();c.beginPath();c.arc(x,-sz*0.72-b,sz*0.1,0,7);c.fill()})}
/* the screen guest: a peek from the screen's edge (in screen px, not on the wall) */
function lifeGuest(e,s){if(s.run<0)return;var c=e.ctx,v=s.r.o,dpr=e.dpr,m=e.m||{x:0,y:0},X0=m.x*dpr,W=(m.x+e.W)*dpr,H=e.H*dpr,r=30*dpr,tot=lifeRunLen(s.o,s.r),tt=s.run*tot,ease=function(q){q=Math.max(0,Math.min(1,q));return 1-Math.pow(1-q,3)},
    k=ease(tt/0.7)-ease((tt-0.7-v.stay_s)/0.7),right=v.edge!=="left",x=right?W+r*1.2-k*r*2.4:X0-r*1.2+k*r*2.4,y=m.y*dpr+H*0.62;
  c.save();c.setTransform(1,0,0,1,0,0);c.translate(x,y);if(!right)c.scale(-1,1);c.rotate(-0.25*(1-k));c.shadowColor=c32(WALL_ART.black,0.4);c.shadowBlur=8*dpr;
  c.fillStyle=c32(LIFE_ART.guest,1);c.beginPath();c.roundRect(-r,-r,r*2,r*2,r*0.45);c.fill();c.shadowBlur=0;c.strokeStyle=c32(WALL_ART.white,0.55);c.lineWidth=2*dpr;c.beginPath();c.moveTo(-r,0);c.lineTo(r,0);c.moveTo(0,-r);c.lineTo(0,r);c.stroke();
  c.fillStyle=c32(WALL_ART.white,1);[-0.38,0.12].forEach(function(ex){c.beginPath();c.arc(r*ex,-r*0.28,r*0.17,0,7);c.fill()});c.fillStyle=c32(LIFE_ART.guestInk,1);[-0.42,0.08].forEach(function(ex){c.beginPath();c.arc(r*ex,-r*0.26,r*0.08,0,7);c.fill()});
  c.strokeStyle=c32(LIFE_ART.guestInk,1);c.lineWidth=2*dpr;c.beginPath();c.arc(-r*0.14,r*0.12,r*0.22,0.2,Math.PI-0.2);c.stroke();
  var wave=Math.sin(tt*9)*0.5;c.strokeStyle=c32(LIFE_ART.guest,1);c.lineWidth=6*dpr;c.lineCap="round";c.beginPath();c.moveTo(-r*0.95,r*0.1);c.lineTo(-r*1.45,-r*0.5+wave*r*0.3);c.stroke();
  c.restore()}
