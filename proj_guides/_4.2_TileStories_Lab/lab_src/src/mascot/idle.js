/* The idle variety (P8.3, _3.9 §4 "Idle", §6; call 89 d): now and then, Fun only, Azu shifts its weight or looks around, so it reads as
   alive while it waits. Two records of the library's Idle family (mascot/gestures.js: shift, around), each procedural (the root's tilt
   and dip, the head's turn, posed after the clips in mascot/azu3d.js, as the look-at is), played through the director (its budget a
   place, its cooldown, one moving thing at a time: any other gesture replaces it, the lowest rank). The rules, in order (idleRule,
   pure: tests/test12n):
   - the audience's switch, D.guide.idleOn (declared by Audience: Fun On, Expert Off; Guide › The mascot › Gestures);
   - the mascot shown and Lively (an audience's Calm liveliness: none);
   - the motion: none at the motion level Calm, none under Reduce Motion;
   - never while the visitor reads (the director's visitorReads), the voice plays, a tour tells its words (playing, not paused or
     waiting), a Request's ladder runs, or anything else moves;
   - never in a place's first IDLE.first_s seconds (the open point, else the wall), and at least IDLE.gap_s between two idles;
   - then, each second, a chance (IDLE.chance) so it never comes like clockwork; the two take turns.
   Where the live 3D does not draw (the still), no idle. Unity: AzuIdle (a MonoBehaviour on the mascot, its tick a coroutine) over a pure
   IdleRule, the poses AzuStance's and the look's. */
D.guide.idleOn=true;scopeDeclare("D.guide.idleOn",["audience"]);D.guide.idleOn=scopeFull("D.guide.idleOn",function(c){return c.audience!=="expert"});
var IDLE={first_s:20,gap_s:25,chance:0.06,place:"",since:0,last:-1e9,next:"shift",log:[]};
/* the rule (pure): s = {on, mascotOn, life, form, reads, voice, telling, request, busy, sinceS, gapS}; {ok, why} */
function idleRule(s){if(!s.on)return{ok:false,why:"its audience has no idle variety (Fun only)"};
  if(!s.mascotOn)return{ok:false,why:"the mascot is off"};if(s.life!=="lively")return{ok:false,why:"the mascot is Calm for this audience"};
  if(s.form==="still")return{ok:false,why:"Reduce Motion: none"};if(s.form==="calm")return{ok:false,why:"the motion level Calm: none"};
  if(s.reads)return{ok:false,why:"the visitor reads"};if(s.voice)return{ok:false,why:"the voice plays"};if(s.telling)return{ok:false,why:"the tour tells its words"};
  if(s.request)return{ok:false,why:"a Request's ladder runs"};if(s.busy)return{ok:false,why:"another gesture plays"};
  if(s.sinceS<IDLE.first_s)return{ok:false,why:"the place's first "+IDLE.first_s+" s"};if(s.gapS<IDLE.gap_s)return{ok:false,why:"the last idle was "+Math.round(s.gapS)+" s ago"};
  return{ok:true,why:""}}
/* the state now, for the rule */
function idleState(now){var pl=gesturePlace();if(pl!==IDLE.place){IDLE.place=pl;IDLE.since=now}var d=gestureMay(IDLE.next);
  return{on:pv("D.guide.idleOn")!==false,mascotOn:guideSetting("mascot")!==false,life:guideLife(),form:d.form,reads:visitorReads(now).on,voice:!!(G.utter||G.recAudio),
    telling:!!(G.on&&!G.paused&&!G.waiting),request:!!(G.req&&!G.req.done),busy:!!gestureNow(),sinceS:(now-IDLE.since)/1000,gapS:(now-IDLE.last)/1000}}
/* one tick: the rule, the chance, then the next idle through the director (its budget and cooldown there) */
function idleTick(now){now=now==null?performance.now():now;if(!Azu3D.canvas()||!Azu3D.canvas().isConnected)return null;var s=idleState(now),r=idleRule(s);if(!r.ok)return r;
  if(Math.random()>=IDLE.chance)return{ok:false,why:"not this second (chance)"};var id=IDLE.next,d=gesturePlay(id,{why:"the idle variety"});
  if(d.ok){IDLE.last=now;IDLE.next=id==="shift"?"around":"shift";if(id==="shift"&&G.gs.cur)G.gs.cur.o.side=Math.random()<.5?-1:1;IDLE.log.push({id:id,at:Math.round(now),place:s&&IDLE.place})}
  else IDLE.next=id==="shift"?"around":"shift";return d}
setInterval(function(){idleTick()},1000);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.idleOn|"));
/* its row's demo: the guide's mascot looks around (the Idle record's ▶) */
rowDemos({"D.guide.idleOn":{tour:"g1",act:function(){pauseTour();gsDemo("around")},ringAfter:600,ring:".mascot"}});
