/* The wall's moments (round P10.8, calls 115, 170; study _4.5 §4 (E) E2, E4 b, §5.1, §5.3): pure, Node-testable (tests/test13z runs this
   file as the page runs it; tools/effects_check.js runs momentProblems in the build). Experiences › 6.3 Moments lists them.
   - A moment is a named order of the uses that already exist (D11): its parts, each a use picked from Places (a place's or the wall's
     Media here on the wall) at a second, in time order. It plays in the scene frame (world/wall-scene.js: offered with its length, Show me
     / Just tell me, lowered, skipped; its Calm and Reduce Motion forms) and fires its parts through Wall Life (world/wall-life.js lifeFire:
     the moment's uses play together, every other use waits). The first row of 6.3 is Automatic: every use that points at the content,
     left to right (momentAuto).
   - E2, the show ("The wall comes alive", 60-90 s across the whole wall): ships on the river, the bells left to right, people on the
     square and a carriage, birds over the roofs, the palace in light at the end. Each visit length has its length (Quick 45 s): the
     parts start sooner on a shorter show, each playing its own run, never sped up; a part that would start after the end is left out.
     Calm: its four stills cross-faded with their sound; Reduce Motion: the stills (cuts or 0.2 s fades); Fun: Azu conducts (a beat at
     each part's start); Expert: the end line about the painters' workshop (its words' Expert cell). The budget: the show counts alone
     (its parts' uses play at once while every other use waits), as a scene does. Offered once a visit as the finale of every tour (round P10.9: Quick's too)
     (world/suggest-plan.js offerPace "show": none within 10 minutes of another show or scene, never two shows in a row).
   - E4 b, Dusk (automatic): every region with the role Window or door (world/places.js REGION_ROLES) glows, one by one left to right
     (one light change each, under 3 a second), with a warm grade over the wall: painted glows only, never darkening. Calm: all at once,
     no flicker; Reduce Motion: a still (all on, no ramp).
   Unity: WallMomentDefinition (a ScriptableObject: its parts, lengths, stills and words), WallMomentRule and DuskRule (plain C#,
   EditMode-tested: this file), the WallMoment Timeline (a PlayableDirector whose Signal track fires EffectUses into the EffectDirector);
   Dusk's glows region materials with an emissive tint, the warm grade URP's soft grade on the wall copy only. */

/* the fixed rules: the show's length bounds (study E2: 60-90 s, Quick 45), Calm's stills, a sound part's seconds, Dusk's pace (a glow
   every step_s, at most max_hz light changes a second: WCAG 2.3.1), the automatic row's spacing */
var MOMENT_RULES={show_min_s:45,show_max_s:90,stills:4,sound_s:6,cross_s:1.5,max_hz:3,auto_gap_s:6,run_parts:["agent","particles","guest","flat","hinged"]};
/* the wall's moments (Experiences › 6.3): the automatic row first, then the show, then Dusk. A part {use, at_s}; a still {key, name, uses}
   (Calm's and Reduce Motion's frames, each its uses' still frames and their sounds); words: the offer ({0} the seconds), the end line
   (Expert: the painters' workshop), Fun's beat (Azu conducting); finale: offered as Classic's and Deep's finale; visitor: started from
   the ✦ menu and the welcome's Watch the wall */
D.wall.moments=[
  {id:"auto",kind:"show",auto:"points",name:T("Automatic","Automático"),len:{quick:30,classic:45,deep:60},base_s:45,parts:[],stills:[],words:{offer:"ws_show_offer",end:"ws_show_end",beat:"ws_show_beat"},finale:false,visitor:false},
  {id:"alive",kind:"show",name:T("The wall comes alive","A parede ganha vida"),len:{quick:45,classic:75,deep:90},base_s:75,
    parts:[{use:"ow3",at_s:0},{use:"rp3",at_s:1},{use:"rp2",at_s:3},{use:"tw3",at_s:14},{use:"dc2",at_s:19},{use:"sq1",at_s:26},{use:"ow4",at_s:36},{use:"ow1",at_s:46},{use:"rp5",at_s:58}],
    stills:[{key:"river",name:T("Ships on the river","Barcos no rio"),uses:["rp3","rp2"]},{key:"bells",name:T("The bells","Os sinos"),uses:["tw3","dc2"]},
      {key:"square",name:T("The square","O largo"),uses:["sq1","ow4"]},{key:"light",name:T("The palace in light","O paço à luz"),uses:["rp5"]}],
    words:{offer:"ws_show_offer",end:"ws_show_end",beat:"ws_show_beat"},finale:true,visitor:true,watch:"choice"},
  {id:"dusk",kind:"dusk",auto:"window",name:T("Dusk","Ao cair da tarde"),len:{quick:20,classic:30,deep:40},step_s:0.6,ramp_s:0.8,grade:0.14,cost:"medium",
    words:{offer:"ws_dusk_offer",end:"ws_dusk_end"},finale:false,visitor:true}];

/* the visit lengths a moment has a length for, shortest first */
var MOMENT_LENGTHS=["quick","classic","deep"];
/* a moment by its id */
function momentById(id){return(D.wall.moments||[]).filter(function(m){return m.id===id})[0]||null}
/* the automatic row's parts: every use that points at the content, left to right, one every auto_gap_s. uses [{id, x, points}] */
function momentAuto(uses){return(uses||[]).filter(function(u){return u&&u.points}).slice().sort(function(a,b){return a.x-b.x}).map(function(u,i){return{use:u.id,at_s:i*MOMENT_RULES.auto_gap_s}})}
/* a moment's parts as authored (the automatic row's computed), in time order */
function momentParts(m,uses){return(m.auto==="points"?momentAuto(uses):(m.parts||[]).slice()).sort(function(a,b){return a.at_s-b.at_s})}
/* a moment for a visitor (WallMomentRule). ctx {len (quick | classic | deep), aud, reduce, calm, fade_s (Reduce Motion's fade: 0.2 or 0),
   uses: [{id, part (its template), run_s (one run), x, points}]}. Returns {id, len_s, form (full | calm | reduced), version (fun |
   expert), parts [{use, t0, t1, x}] in time order, dropped [{use, why}], stills [{key, t0, t1, uses}], fade_s, beats [s] (Fun: Azu
   conducts at each part's start), endLine (the end line is said)} */
function momentPlan(m,ctx){var lk=m.len&&m.len[ctx.len]?ctx.len:"classic",L=+(m.len||{})[lk]||+m.base_s||60,base=+m.base_s||L,k=L/base,
    by={},out={id:m.id,len_s:L,form:ctx.reduce?"reduced":ctx.calm?"calm":"full",version:ctx.aud==="fun"?"fun":"expert",parts:[],dropped:[],stills:[],fade_s:0,beats:[],endLine:!!(m.words&&m.words.end)};
  (ctx.uses||[]).forEach(function(u){by[u.id]=u});
  // each part at its second on this length (a shorter show starts it sooner); it plays its own run, never sped up: a run part for one
  // run, a sound for sound_s, a loop or a repaint to the end; one starting at or after the end is left out
  momentParts(m,ctx.uses).forEach(function(p){var u=by[p.use];if(!u){out.dropped.push({use:p.use,why:"no such use on this wall"});return}
    var t0=Math.round(p.at_s*k*10)/10;if(t0>=L){out.dropped.push({use:p.use,why:"it starts after the "+L+" s"});return}
    var d=MOMENT_RULES.run_parts.indexOf(u.part)>=0?+u.run_s||4:u.part==="sound"?MOMENT_RULES.sound_s:L-t0;
    out.parts.push({use:p.use,t0:t0,t1:Math.min(L,Math.round((t0+d)*10)/10),x:+u.x||0})});
  if(out.form!=="full"){var St=(m.stills||[]).filter(function(s){return(s.uses||[]).some(function(id){return!!by[id]})}),n=St.length||1;
    out.stills=St.map(function(s,i){return{key:s.key,t0:Math.round(L*i/n*10)/10,t1:Math.round(L*(i+1)/n*10)/10,uses:(s.uses||[]).filter(function(id){return!!by[id]})}});
    out.fade_s=out.form==="calm"?MOMENT_RULES.cross_s:+ctx.fade_s||0}
  if(out.version==="fun"&&out.form==="full")out.beats=out.parts.map(function(p){return p.t0}).filter(function(t,i,a){return a.indexOf(t)===i});
  return out}
/* the still showing at t (s), and the share of the next one over it (its cross-fade) */
function momentStillAt(plan,t){var St=plan.stills;if(!St.length)return null;for(var i=0;i<St.length;i++)if(t<St[i].t1||i===St.length-1){var f=plan.fade_s,q=f>0&&i<St.length-1?Math.max(0,Math.min(1,(t-(St[i].t1-f))/f)):0;return{i:i,key:St[i].key,next:q}}return null}
/* the parts due at t that have not fired yet (fired: {use: true}) */
function momentDue(plan,t,fired){return plan.parts.filter(function(p){return t>=p.t0&&!fired[p.use]})}
/* Dusk for a visitor (DuskRule). wins [{id, x}] the regions with the role Window or door; ctx {len, reduce, calm}. Returns {len_s, form,
   glows [{id, t0, ramp_s}] left to right one by one (Calm: all at t 0 over a slow fade, no flicker; Reduce Motion: all on at once,
   no ramp), grade (the warm grade's strength), hz (light changes a second)} */
function duskPlan(m,wins,ctx){var lk=m.len&&m.len[ctx.len]?ctx.len:"classic",L=+(m.len||{})[lk]||30,form=ctx.reduce?"reduced":ctx.calm?"calm":"full",step=Math.max(1/MOMENT_RULES.max_hz+0.01,+m.step_s||0.6),
    W=(wins||[]).slice().sort(function(a,b){return a.x-b.x}),ramp=form==="reduced"?0:form==="calm"?MOMENT_RULES.cross_s:+m.ramp_s||0.8;
  return{len_s:L,form:form,grade:+m.grade||0,step_s:form==="full"?step:0,hz:form==="full"&&W.length>1?Math.round(1/step*100)/100:0,
    glows:W.map(function(w,i){return{id:w.id,x:w.x,t0:form==="full"?Math.round(i*step*100)/100:0,ramp_s:ramp}})}}
/* a glow's share at t (0..1): rising over its ramp, then on; fading out over the moment's last second */
function duskGlowAt(plan,g,t){var r=g.ramp_s,up=r>0?Math.max(0,Math.min(1,(t-g.t0)/r)):t>=g.t0?1:0,out=Math.max(0,Math.min(1,plan.len_s-t));return Math.min(up,plan.form==="reduced"?1:out)}
/* the points a moment costs: its parts' uses at once (they play together while the rest waits), Dusk its own class */
function momentCost(m,uses,costs){if(m.kind==="dusk")return+(costs||{})[m.cost]||0;var by={};(uses||[]).forEach(function(u){by[u.id]=u});var seen={};
  return momentParts(m,uses).reduce(function(n,p){if(seen[p.use]||!by[p.use])return n;seen[p.use]=1;return n+(+(costs||{})[by[p.use].cost]||0)},0)}
/* the build's check (tools/effects_check.js): each moment's parts in time order, each a use the wall has, a length per visit length (each
   no shorter than the one before; a show's within 45-90 s), a show's four stills, its offer line, Dusk under 3 light changes a second,
   the cost alone within the wall's budget. uses [{id, cost, points, x}]. Returns the problems, one line each */
function momentProblems(moments,uses,budget,costs){var out=[],by={};(uses||[]).forEach(function(u){by[u.id]=u});
  (moments||[]).forEach(function(m){var n=(m.name&&m.name.en||m.id)+" (a moment)",prev=0;
    MOMENT_LENGTHS.forEach(function(k){var v=+(m.len||{})[k];if(!(v>0))out.push(n+": no length for "+k);else if(v<prev)out.push(n+": "+k+" is shorter than the visit before");else prev=v;
      if(m.kind==="show"&&!m.auto&&v>0&&(v<MOMENT_RULES.show_min_s||v>MOMENT_RULES.show_max_s))out.push(n+": "+k+" lasts "+v+" s (a show lasts "+MOMENT_RULES.show_min_s+"-"+MOMENT_RULES.show_max_s+" s)")});
    if(!m.words||!m.words.offer)out.push(n+": no offer line");
    if(m.kind==="show"&&!m.auto){var ps=m.parts||[];if(!ps.length)out.push(n+": no parts");
      ps.forEach(function(p,i){if(!by[p.use])out.push(n+": a part picks "+p.use+", which no use on this wall has");if(i&&p.at_s<ps[i-1].at_s)out.push(n+": its parts are not in time order ("+p.use+" at "+p.at_s+" s)")});
      if((m.stills||[]).length!==MOMENT_RULES.stills)out.push(n+": Calm needs "+MOMENT_RULES.stills+" stills (it has "+(m.stills||[]).length+")")}
    if(m.kind==="dusk"&&!(1/(+m.step_s||0.001)<MOMENT_RULES.max_hz))out.push(n+": a glow every "+m.step_s+" s is "+MOMENT_RULES.max_hz+" or more light changes a second");
    var c=momentCost(m,uses,costs);if(budget!=null&&c>budget)out.push(n+": costs "+c+" alone, over the wall's budget of "+budget)});
  return out}

/* ----- round P10.9 (call 174 a-c): the show for everyone, two ways to watch (Unity PROPOSED: ShowShotRule, FilmPathRule, GoodSpotRule,
   plain C#, EditMode-tested: these functions) -----
   - The shots: the show's parts grouped by time (a part starting within shot_gap_s of a shot's first joins it), each shot the box round
     its uses, held until the next shot starts; Calm's and Reduce Motion's stills are a shot each. The film glides to them and the aim
     target sits on them: one list for both ways.
   - The film (on the phone): the rest view opens on the show's span (its first part to the palace, with open_room round it, never wider than
     the wall: on a long wall it stays large; held open_s, the establishing shot, call 177 b), then glides to each shot (arriving lead_s before its first part,
     never sooner than hold_s after the last arrival), framing its box with room round it, and stays on the last (the palace). Calm glides
     slower; Reduce Motion cuts.
   - On the wall (AR): the good spot first: the share of the show's span in view (spot_fit: most of the wall) and the view's middle near
     the span's middle (spot_side of its width): "back", "side" (left or right) or "ok". */
MOMENT_RULES.shot_gap_s=4;MOMENT_RULES.lead_s=0.6;MOMENT_RULES.hold_s=2;MOMENT_RULES.glide_s=1.4;MOMENT_RULES.calm_glide_s=2.4;MOMENT_RULES.open_s=4;
MOMENT_RULES.shot_room=2.4;MOMENT_RULES.open_room=1.1;MOMENT_RULES.shot_min=0.22;MOMENT_RULES.spot_fit=0.7;MOMENT_RULES.spot_side=0.15;MOMENT_RULES.ways=["film","wall"];
/* the shots of a plan. boxes {use id: {x0, y0, x1, y1, points}} (wall units; points: the use points at the content). Returns [{i, t0, t1, uses, box}] in time order */
function showShots(plan,boxes){var out=[],B=boxes||{},src=plan.form==="full"?plan.parts.map(function(p){return{t0:p.t0,uses:[p.use]}}):(plan.stills||[]).map(function(s){return{t0:s.t0,uses:s.uses.slice(),still:s.key}});
  src.forEach(function(q){var cur=out[out.length-1];if(cur&&!q.still&&q.t0-cur.t0<MOMENT_RULES.shot_gap_s){q.uses.forEach(function(u){if(cur.uses.indexOf(u)<0)cur.uses.push(u)})}else out.push({t0:q.t0,uses:q.uses.slice(),still:q.still||""})});
  // the shot's box: round its uses that point at the content (the ships, the bells: what the eye is led to), else round them all
  var round=function(ids){var bb=null;ids.forEach(function(u){var b=B[u];if(!b)return;bb=bb?{x0:Math.min(bb.x0,b.x0),y0:Math.min(bb.y0,b.y0),x1:Math.max(bb.x1,b.x1),y1:Math.max(bb.y1,b.y1)}:{x0:b.x0,y0:b.y0,x1:b.x1,y1:b.y1}});return bb};
  out.forEach(function(s,i){s.i=i;s.t1=i<out.length-1?out[i+1].t0:plan.len_s;s.box=round(s.uses.filter(function(u){return B[u]&&B[u].points}))||round(s.uses)});
  return out.filter(function(s){return!!s.box}).map(function(s,i){s.i=i;return s})}
/* the show's span on the wall: the box round every shot */
function showSpan(shots){var b=null;(shots||[]).forEach(function(s){b=b?{x0:Math.min(b.x0,s.box.x0),y0:Math.min(b.y0,s.box.y0),x1:Math.max(b.x1,s.box.x1),y1:Math.max(b.y1,s.box.y1)}:Object.assign({},s.box)});return b}
/* the film's path: keyframes {t0 (its glide starts), t1 (it arrives), cx, cy (the frame's middle, wall units), span (the wall's width the
   frame shows), shot (-1: the opening, the show's span)}. wall {w, h}; ctx {reduce, calm} */
function filmPath(shots,wall,ctx){ctx=ctx||{};var R=MOMENT_RULES,g=ctx.reduce?0:ctx.calm?R.calm_glide_s:R.glide_s,sp=showSpan(shots)||{x0:0,y0:0,x1:wall.w,y1:wall.h},
    ow=Math.min(wall.w,(sp.x1-sp.x0)*R.open_room),out=[{t0:0,t1:0,cx:(sp.x0+sp.x1)/2,cy:(sp.y0+sp.y1)/2,span:Math.round(ow*10)/10,shot:-1}],arrived=R.open_s-R.hold_s;
  (shots||[]).forEach(function(s){var b=s.box,w=Math.min(wall.w,Math.max(wall.w*R.shot_min,(b.x1-b.x0)*R.shot_room)),t1=Math.max(arrived+Math.max(R.hold_s,g),s.t0-R.lead_s+(ctx.reduce?R.lead_s:0)),t0=Math.max(0,t1-g);
    out.push({t0:Math.round(t0*100)/100,t1:Math.round(t1*100)/100,cx:(b.x0+b.x1)/2,cy:(b.y0+b.y1)/2,span:Math.round(w*10)/10,shot:s.i});arrived=t1});return out}
/* where the film's frame is at t: between the keyframe it left and the one it glides to (an ease in and out; a cut under Reduce Motion) */
function filmAt(path,t){var k=0;for(var i=1;i<path.length;i++)if(t>=path[i].t0)k=i;var a=path[Math.max(0,k-1)],b=path[k];if(k===0)return{cx:b.cx,cy:b.cy,span:b.span,shot:b.shot,u:1};
  var u=b.t1>b.t0?Math.max(0,Math.min(1,(t-b.t0)/(b.t1-b.t0))):1,e=u<0.5?2*u*u:1-Math.pow(-2*u+2,2)/2;
  return{cx:a.cx+(b.cx-a.cx)*e,cy:a.cy+(b.cy-a.cy)*e,span:a.span+(b.span-a.span)*e,shot:u>=1?b.shot:a.shot,u:u}}
/* the good spot: view {x0, x1} (what the camera sees across, wall units), span {x0, x1}, best (the share the furthest standing spot can
   see: a long wall never fits, so the target is most of what can: spot_fit, or 95 % of best). Returns {fit (0..1), want, off (the view's
   middle from the span's middle, a share of the span), say: "back" | "side" | "ok", side: "left" | "right" | "" (the way to step)} */
function spotGuide(view,span,best){var R=MOMENT_RULES,sw=Math.max(1e-6,span.x1-span.x0),fit=Math.max(0,Math.min(view.x1,span.x1)-Math.max(view.x0,span.x0))/sw,want=Math.min(R.spot_fit,best!=null?+best*0.95:1),
    off=((view.x0+view.x1)/2-(span.x0+span.x1)/2)/sw,side=off>R.spot_side?"left":off<-R.spot_side?"right":"";
  // step back while the view is too narrow to hold the target (more width), then to the side while its middle is off (more of it in)
  var wide=(view.x1-view.x0)/sw;return{fit:Math.round(fit*100)/100,want:Math.round(want*100)/100,wide:Math.round(wide*100)/100,off:Math.round(off*100)/100,side:side,say:wide<want?"back":side?"side":"ok"}}
/* the shot playing at t (the aim target's): its index, else -1 */
function shotAt(shots,t){var k=-1;(shots||[]).forEach(function(s,i){if(t>=s.t0)k=i});return k}
