/* The director (P8.0, _3.9 §6): the one place that decides whether a gesture of the library (mascot/gestures.js) plays now, so no author
   and no caller has to remember the rules. gestureMay(id, ctx) answers {ok, why, form, gain, o}; gesturePlay(id, ctx) plays it through
   here (the caller then shows it: the clip, the class, the pose); gestureEnd(id, why) when its cause is over; any touch on the phone
   cancels the Expression gesture in play. The rules, in order:
   - the mascot is shown (Mascot Off: nothing plays);
   - one moving thing at a time: one Expression gesture in play; a higher rank replaces it (celebrate, shrug and whisper over think over
     point over wave), a lower one is skipped. The author's own gesture (ctx.author: a step's Gesture row, a tip's gesture, a Secret line;
     P8.2) comes before the ones nobody placed: it replaces the tour's point or wave and they wait while it plays. Placement (look at,
     lean, the edge, the sit, the hop) is the additive layer under it: it never blocks and is never blocked by it;
   - nothing moves while the visitor reads, but the Placement family and pointing (the record's budget.reading). A gesture that arrives
     with its words (ctx.arrive: a step's start, a tip as it shows, an answer, the visitor's own action's result) plays before they are
     read: only the visitor's own scroll counts then;
   - the budget: the most a place (the open point, else the wall) and the cooldown, both scaled by the liveliness' gain;
   - Calm and Reduce Motion: the record's own form, from the effects library's one gate (effectResolve: the motion kind "mascot" of
     services/motion.js); under Reduce Motion the still plays (a pose, no travel, no scale);
   - the audience's gain: guideLife() Lively plays the record as it is, Calm smaller and rarer (D.guide.gestureGain).
   A demo (the Editor's ▶, ctx.demo) lifts only the budget and the reading rule. Every decision is one event, "gesture.decided"
   {id, act: play | skip | end | cancel, why, form, demo, at}, kept in G.gs.log (the tests and the Editor read it).
   "The visitor reads" (visitorReads): the guide's words on screen that no voice says (a tour step muted, a tip or an answer not spoken),
   or the visitor's own scroll or drag on the phone in the last GESTURE_READ_S seconds.
   Unity: AzuDirector (a MonoBehaviour on the mascot: it holds the one in play and the counts) calling GestureRule.May (plain C#, pure,
   EditMode-tested), the touch from the Input System's first press, the reading signal from the guide's own state. */
var GESTURE_READ_S=3;
G.gs={cur:null,count:{},last:{},said:{},log:[],tap:null,demo:null,handAt:-1e9};
/* the place a budget counts in: the open point, else the wall */
function gesturePlace(){return ui.m&&ui.m.poi||"wall"}
/* does the visitor read now? {on, why}; arrive: the words on screen came with the gesture, not read yet (only the visitor's scroll counts) */
function visitorReads(now,arrive){now=now==null?performance.now():now;var voiced=!!G.utter&&!P.guide.mute;
  if(now-G.gs.handAt<GESTURE_READ_S*1000)return{on:true,why:"the visitor scrolled "+((now-G.gs.handAt)/1000).toFixed(1)+" s ago"};
  if(arrive)return{on:false,why:""};
  if(G.on&&!G.paused&&P.guide.mute)return{on:true,why:"the tour's words, muted"};
  if(G.gd&&G.gd.cur&&!voiced)return{on:true,why:"a tip's words, not spoken"};
  if(G.askOpen&&G.answer&&!G.busy&&!voiced)return{on:true,why:"an answer's words, not spoken"};
  return{on:false,why:""}}
/* the rule (pure: every input an argument; tests/test12k turns each rule off in a copy): g the record, s = {cur, count (this gesture at
   this place), lastAt, now, reading {on, why}, mascotOn, demo, author (the author placed it), gain {size, often}}. Returns {ok, why} */
function gestureRule(g,s){if(!g)return{ok:false,why:"no such gesture"};
  if(!s.mascotOn)return{ok:false,why:"the mascot is off"};
  var c=s.cur,b=gestureBudgetFor(g,s.gain);
  if(g.family!=="placement"&&c&&c.id!==g.id&&c.author&&!s.author)return{ok:false,why:"one moving thing at a time: "+c.name+", the author's, is playing"};
  if(g.family!=="placement"&&c&&c.id!==g.id&&c.rank>=g.rank&&!(s.author&&!c.author))return{ok:false,why:"one moving thing at a time: "+c.name+" is playing"};
  if(g.family!=="placement"&&c&&c.id===g.id)return{ok:true,why:"in play"};
  if(!s.demo&&!b.reading&&s.reading.on)return{ok:false,why:"the visitor reads ("+s.reading.why+")"};
  if(!s.demo&&b.place&&s.count>=b.place)return{ok:false,why:"its budget: "+b.place+" at this place"};
  if(!s.demo&&b.cooldown_s&&s.now-s.lastAt<b.cooldown_s*1000)return{ok:false,why:"its cooldown: "+Math.round(b.cooldown_s)+" s"};
  return{ok:true,why:""}}
/* the one in play, or null (its time up: ended here) */
function gestureNow(){var c=G.gs.cur;if(c&&c.till&&performance.now()>=c.till){G.gs.cur=null;gestureTell({id:c.id,act:"end",why:"its time is up",form:c.form,demo:c.demo})}return G.gs.cur}
/* is this gesture in play now? */
function gestureIn(id){var c=gestureNow();return!!c&&c.id===id}
/* may the gesture play now: the rule, then its form and values from the effects library's gate, scaled by the gain */
function gestureMay(id,ctx){ctx=ctx||{};var g=gestureOf(id),now=performance.now(),place=ctx.place||gesturePlace(),gain=gestureGainFor(guideLife()),
    s={cur:gestureNow(),count:((G.gs.count[place]||{})[id])||0,lastAt:G.gs.last[id]==null?-1e9:G.gs.last[id],now:now,reading:ctx.reading||visitorReads(now,ctx.arrive),
      mascotOn:guideSetting("mascot")!==false,demo:!!ctx.demo,author:!!ctx.author,gain:gain},r=gestureRule(g,s);
  if(!g)return{ok:false,why:r.why};
  var res=effectResolve({look:id}),o=res?res.o:g.o,form=res?res.fx.form:"full",out={};
  /* every knob as resolved; the sizes (an angle, *_deg, a height, *_px, and a clip's weight) scaled by the gain once */
  Object.keys(o).forEach(function(k){out[k]=(/_(deg|px)$/.test(k)||k==="weight")&&typeof o[k]==="number"?o[k]*gain.size:o[k]});
  return{ok:r.ok,why:r.why||(form==="still"?"Reduce Motion: "+g.still:form==="calm"?"Calm: its calm form":""),form:form,gain:gain,place:place,o:out}}
/* one decision told: kept (the last 60) and emitted */
function gestureTell(e){e.at=Math.round(performance.now());G.gs.log.push(e);if(G.gs.log.length>60)G.gs.log.shift();emit("gesture.decided",e)}
/* play a gesture through the director: its decision (a skip is told once while its reason holds; a gesture asked again while in play is
   no new decision) */
function gesturePlay(id,ctx){ctx=ctx||{};var d=gestureMay(id,ctx),g=gestureOf(id),c=G.gs.cur;
  if(!d.ok){if(G.gs.said[id]!==d.why){G.gs.said[id]=d.why;gestureTell({id:id,act:"skip",why:d.why,form:d.form,demo:!!ctx.demo})}return d}
  if(g.family!=="placement"&&c&&c.id===id)return d;
  G.gs.said[id]="";
  if(g.family==="placement"){gestureTell({id:id,act:"play",why:ctx.why||d.why,form:d.form,demo:!!ctx.demo});return d}
  if(c)gestureTell({id:c.id,act:"cancel",why:"replaced by "+g.name,form:c.form,demo:c.demo});
  var now=performance.now(),cnt=G.gs.count[d.place]=G.gs.count[d.place]||{};
  G.gs.cur={id:id,name:g.name,rank:g.rank,at:now,till:d.o.dur_s?now+d.o.dur_s*1000:ctx.demo?now+3000:0,form:d.form,demo:!!ctx.demo,author:!!ctx.author,o:d.o};
  if(!ctx.demo){cnt[id]=(cnt[id]||0)+1;G.gs.last[id]=now}
  gestureTell({id:id,act:"play",why:ctx.why||d.why,form:d.form,demo:!!ctx.demo,author:!!ctx.author});return d}
/* its cause is over (the part told, the answer come); a demo ends by its own time or a touch */
function gestureEnd(id,why){var c=G.gs.cur;if(c&&c.id===id&&!c.demo){G.gs.cur=null;gestureTell({id:id,act:"end",why:why||"",form:c.form,demo:c.demo})}}
/* a touch on the phone cancels the gesture in play */
function gestureCancel(why){var c=G.gs.cur;if(!c)return;G.gs.cur=null;gestureTell({id:c.id,act:"cancel",why:why,form:c.form,demo:c.demo})}
/* a new visit (the tests, Forget): no counts, no cooldowns, nothing in play */
function gestureReset(){G.gs.cur=null;G.gs.count={};G.gs.last={};G.gs.said={};G.gs.log=[];G.gs.tap=null;G.gs.demo=null;G.gs.handAt=-1e9}
/* the touch: any press on the phone cancels the Expression gesture in play, and the head turns to it for 1.5 s (mascot/azu3d.js); a
   drag or a wheel is the visitor's own scroll (the reading signal) */
ph.addEventListener("pointerdown",function(e){var r=ph.getBoundingClientRect(),q=r.height/ph.offsetHeight;G.gs.tap={x:(e.clientX-r.left)/q,y:(e.clientY-r.top)/q,at:performance.now()};gestureCancel("a touch on the phone")},true);
ph.addEventListener("pointermove",function(e){if(e.buttons)G.gs.handAt=performance.now()},true);
ph.addEventListener("wheel",function(){G.gs.handAt=performance.now()},{capture:true,passive:true});
