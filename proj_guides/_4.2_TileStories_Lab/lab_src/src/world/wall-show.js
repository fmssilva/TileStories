/* The wall's moments on the wall: E2 the show and E4 b Dusk (round P10.8, calls 115, 170; study _4.5 §4 (E) E2, E4 b, §5.1, §5.3; the rules:
   world/moment-plan.js). Experiences › 6.3 Moments edits them.
   - The scene frame, as it is (world/wall-scene.js): offered with its length (Show me / Just tell me in the balloon, the ladder's Remind),
     lowered (the rest view goes on), skipped (Skip at the top; the end line still follows), its Calm and Reduce Motion forms. A moment
     does not take the wall: its own parts play (Wall Life's LIFE.show, world/wall-life.js lifeFire: they play together, every other use
     waits) and nothing else of the wall's life runs meanwhile.
   - Where it starts: the route's finale at every visit length (round P10.9, call 174 b: Quick's 45 s too; route.afterStop at the last stop's end, after a game's finale if one is set;
     the one pace, world/suggest-plan.js offerPace "show": once a visit, never within 10 min of another show or a scene, never two shows
     in a row), the welcome's Watch the wall (the show plays; a tap ends it), the ✦ menu (each moment the visitor may start) and the
     Editor's Try.
   - The show's forms: full (each part fired at its second, each its own run); Calm (its four stills, each its uses' still frames under a
     warm light, cross-faded, their sounds low); Reduce Motion (the stills, cut or a 0.2 s fade); Fun (Azu conducts: his start line, a
     point at each part); Expert (the end line about the painters' workshop); Quick (45 s: the parts start sooner, never sped up).
   - Dusk: every region with the role Window or door glows one by one left to right (a painted glow and the window lit), a warm grade over
     the wall (a screen blend: it only ever brightens), under 3 light changes a second; Calm all at once; Reduce Motion a still.
   Unity: WallMoment (a PlayableDirector Timeline in the wall's World Content prefab: a Signal track firing EffectUses into the
   EffectDirector, its stills a Calm track), WallMomentRunner (the frame: WallSceneRunner's offer, Skip and rest view); Dusk's glows region
   materials with an emissive tint (on in order by a Timeline's Signal track), the warm grade URP's soft grade on the wall copy only. */
["ws_show_offer","ws_show_end","ws_show_beat","ws_dusk_offer","ws_dusk_end","ws_moment_row"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP["exp:moments"]=["Experiences","Moments"];
/* the wall's uses as the moments read them: {id, part (its template), run_s (one run), x (its middle on the wall), points, cost, name, place} */
function wmUses(){return lifeUses().map(function(o){var r=effectResolve(o.u),b=lifeBox(o);return{id:o.u.id,part:r?r.o.part:"",run_s:r?Math.round(lifeRunLen(o,r)*10)/10:4,x:b?(b.x0+b.x1)/2:o.p?o.p.pos.x:D.wall.plane.w/2,points:!!o.u.points,cost:r?r.cost:"",name:o.u.name,place:o.p?o.p.id:""}})}
/* the regions with the role Window or door, each window its own (a points shape: each knot one window), with its box */
function wmWindows(){var out=[];D.wall.pois.forEach(function(p){(p.world.shapes||[]).forEach(function(sh){if(sh.role!=="window")return;var g=wallShape(sh,D.wall.plane.pxcm);
  if(sh.type==="points")sh.knots.forEach(function(k,i){out.push({id:p.id+":"+sh.key+":"+i,x:k.x,box:{x0:k.x-3,y0:k.y-4,x1:k.x+3,y1:k.y+4},pts:null})});
  else if(g.pts.length>1){var b=wallBox(g.pts);out.push({id:p.id+":"+sh.key,x:(b.x0+b.x1)/2,box:b,pts:g.closed?g.pts:null})}})});return out}
/* the visitor's context for a plan */
function wmCtx(){var m=motionNow();return{len:lengthNow(),aud:audienceNow(),reduce:!!m.reduce,calm:!!m.calm,fade_s:D.app.motion.reduced==="cut"?0:(motionMs("fade")||200)/1000,uses:wmUses()}}
function wmPlan(m){return m.kind==="journey"?jnPlan(m):m.kind==="dusk"?duskPlan(m,wmWindows(),wmCtx()):momentPlan(m,wmCtx())}
/* the moment as the scene frame plays it */
function wmScene(m){return{id:"m_"+m.id,kind:m.kind,name:L(m.name),moment:m.id,words:m.words,record:""}}
/* the moment offered as the route's finale (the first with finale on), the ones the visitor may start */
function wmFinale(){return(D.wall.moments||[]).filter(function(m){return m.finale===true||m.finale==="true"})[0]||null}
function wmVisitor(){return(D.wall.moments||[]).filter(function(m){return(m.visitor===true||m.visitor==="true")&&(m.kind!=="show"||momentParts(m,wmUses()).length)})}
/* a moment started: offered in the tour's balloon (o.offer, its step o.st: the route's finale), else played at once (the visitor chose it) */
/* round 80 % · Play and extras (J1): a journey plays in its own host (world/time-journey.js: its scene's frame, or the story reel) */
function wmStart(m,o){o=o||{};if(!m||!worldOn())return false;if(m.kind==="journey")return jnStart(m,o);var plan=wmPlan(m),sc=wmScene(m);
  // round P10.9: a visitor's start that must ask the way first (world/show-watch.js): offered with the choice's line, never paced
  if(o.ask){if(G.scene)sceneEnd("aborted");return sceneOffer(sc,null,{plan:plan,why:o.why,line:TXT("sw_ask")})}
  if(o.offer){if(!sceneOffer(sc,o.st,{plan:plan,then:o.then,why:o.why}))return false;unpromptedAfter("show.finale","shown");if(typeof gdLog==="function")gdLog("event","a moment offered · "+sc.name+" · "+(o.why||""));return true}
  sceneShow(sc,plan,{then:o.then,why:o.why||"the visitor's start"});if(typeof gdLog==="function")gdLog("event","a moment · "+sc.name+" · "+(o.why||""));return true}
function wmNow(){var s=G.scene;return s&&s.sc.kind?s:null}

/* ----- the run: its parts fired at their seconds, the stills, Fun's conductor; the pace's record at its end ----- */
on("scene.play",function(s){if(!s.sc.kind)return;s.fired=[];s.firedMap={};s.beatsDone={};
  if(s.sc.kind==="show"){LIFE.show={name:s.sc.name,fire:{}};
    // Fun: Azu conducts (his start line; then a point at each part's start)
    if(s.plan.version==="fun"&&s.plan.form==="full"){var b=TXT(s.sc.words.beat);if(b)wsSay(s,[b])}}
  worldKick()});
on("scene.frame",function(s,t){if(!s.sc.kind||s.phase!=="play")return;var p=s.plan;
  if(s.sc.kind==="dusk"){(p.glows||[]).forEach(function(g){if(!s.firedMap[g.id]&&duskGlowAt(p,g,t)>=0.5){s.firedMap[g.id]=1;s.fired.push({use:g.id,t:Math.round(t*10)/10})}});return}
  if(p.form==="full"){momentDue(p,t,s.firedMap).forEach(function(q){s.firedMap[q.use]=1;s.fired.push({use:q.use,t:Math.round(t*10)/10});lifeFire(q.use,"the moment “"+s.sc.name+"”",{len:Math.max(0.5,q.t1-q.t0)});
      if(p.beats.indexOf(q.t0)>=0&&!s.beatsDone[q.t0]){s.beatsDone[q.t0]=1;gesturePlay("point",{why:"Fun: Azu conducts the show"})}});return}
  // Calm and Reduce Motion: each still's uses in their still frames for its stretch, their sounds with them
  var St=momentStillAt(p,Math.min(t,p.len_s-0.001));if(!St)return;var cur=p.stills[St.i];if(s.still!==cur.key){s.still=cur.key;s.fired.push({use:"still:"+cur.key,t:Math.round(t*10)/10});
    cur.uses.forEach(function(id){lifeFire(id,"the moment’s still “"+cur.key+"”",{len:Math.max(0.5,cur.t1-t),still:true})})}});
on("scene.end",function(s,why){if(s.sc.kind){if(s.sc.kind==="show")LIFE.show=null;if(s.choice==="show"&&why!=="aborted")unpromptedAfter("show.finale","played",s.sc.kind==="show"?"show":"scene");worldKick();return}
  // the earthquake (a scene) played: the 10 minutes before a show may be offered start now
  if(s.choice==="show"&&why!=="aborted")unpromptedAfter("show.finale","played","scene")});

/* ----- the drawing (on the wall's canvas, under the places): the stills' warm light, Dusk's grade and glows ----- */
/* the box round some uses (their boxes, else a box round their places) */
function wmUsesBox(ids){var B=null;lifeUses().forEach(function(o){if(ids.indexOf(o.u.id)<0)return;var b=lifeBox(o)||(o.p?{x0:o.p.pos.x-20,y0:o.p.pos.y-20,x1:o.p.pos.x+20,y1:o.p.pos.y+20}:null);if(!b)return;
  B=B?{x0:Math.min(B.x0,b.x0),y0:Math.min(B.y0,b.y0),x1:Math.max(B.x1,b.x1),y1:Math.max(B.y1,b.y1)}:{x0:b.x0,y0:b.y0,x1:b.x1,y1:b.y1}});return B}
/* a still's warm light over its box: a soft radial wash (a screen blend: it brightens, never darkens) */
function wmLight(c,B,a){if(!B||a<=0)return;var cx=(B.x0+B.x1)/2,cy=(B.y0+B.y1)/2,r=Math.max(B.x1-B.x0,B.y1-B.y0)*0.75+10,g=c.createRadialGradient(cx,cy,0,cx,cy,r);
  g.addColorStop(0,c32(LIFE_ART.warm,0.42*a));g.addColorStop(1,c32(LIFE_ART.warm,0));c.save();c.globalCompositeOperation="screen";c.fillStyle=g;c.fillRect(cx-r,cy-r,2*r,2*r);c.restore()}
on("world.drawUnder",function(e,now){var s=wmNow();if(!s||s.phase==="offer")return;var p=s.plan,t=s.t,c=e.ctx,pl=D.wall.plane;WORLD.busy=true;
  if(s.sc.kind==="show"){if(p.form==="full"||!p.stills.length)return;var St=momentStillAt(p,Math.min(t,p.len_s-0.001));if(s.phase==="lines")St={i:p.stills.length-1,next:0};if(!St)return;
    wmLight(c,wmUsesBox(p.stills[St.i].uses),1-St.next);if(St.next>0)wmLight(c,wmUsesBox(p.stills[St.i+1].uses),St.next);s.stillK={key:p.stills[St.i].key,next:Math.round(St.next*100)/100};return}
  // Dusk: the warm grade in over its first 1.5 s (out over its last), then each window's glow and its lit pane
  var env=p.form==="reduced"?1:Math.min(1,t/1.5,Math.max(0,p.len_s-t)),lines=s.phase==="lines";if(lines)env=Math.max(0,1-(t-p.len_s));s.gradeK=Math.round(env*p.grade*100)/100;
  c.save();c.globalCompositeOperation="screen";c.fillStyle=c32(LIFE_ART.warm,p.grade*env);c.fillRect(0,0,pl.w,pl.h);c.restore();
  var W={};wmWindows().forEach(function(w){W[w.id]=w});s.lit={};
  (p.glows||[]).forEach(function(g){var w=W[g.id],k=lines?env:duskGlowAt(p,g,t);if(!w||k<=0)return;s.lit[g.id]=Math.round(k*100)/100;var b=w.box,cx=(b.x0+b.x1)/2,cy=(b.y0+b.y1)/2,r=Math.max(b.x1-b.x0,b.y1-b.y0)*1.1+4;
    c.save();c.globalCompositeOperation="lighter";var gr=c.createRadialGradient(cx,cy,0,cx,cy,r);gr.addColorStop(0,c32(LIFE_ART.glow,0.75*k));gr.addColorStop(1,c32(LIFE_ART.glowEnd,0));c.fillStyle=gr;c.fillRect(cx-r,cy-r,2*r,2*r);
    if(w.pts){c.globalCompositeOperation="screen";c.fillStyle=c32(LIFE_ART.lit,0.6*k);c.fill(wallPath(w.pts,true))}c.restore()})});

/* ----- where a moment starts: the route's finale, Watch the wall, the ✦ menu ----- */
/* the finale (every visit length), once: the route's end with nothing else holding it (wall-route.js route.finale); a game's finale that
   played there (the rally's One finale, the timeline sort: they hold the end first) is the finale instead */
on("route.finale",function(R){if(R.showAsked||R.rlFinale||R.srtDone||!G.on)return;var m=wmFinale();if(!m)return;
  // round P10.9 (call 174 b): Quick's finale too, in its 45 s form (Normal 75 s, Deep 90 s)
  R.showAsked=true;var pc=unpromptedMayNow("show.finale");if(!pc.ok){R.showWhy="the pace: "+pc.why;return}
  return wmStart(m,{offer:true,st:D.tour.guideSteps[G.i]||null,why:"the route's finale",then:function(){if(ui.route===R&&!rtAfterStop(R))rtTourEnd()}})?true:undefined});
/* a finale offered or playing goes with its route: the route ended any other way (End, a new route, the scene's clean-up) ends it */
on("route.ended",function(){var s=wmNow();if(s&&s.then)sceneEnd("aborted")});
/* Watch the wall (App › 1.3 › The wall's welcome): the show plays while the chrome steps back; a tap ends the watch and skips it */
on("welcome.door",function(k){if(k!=="watch")return;var m=wmFinale()||wmVisitor()[0];if(m&&m.kind==="show")setTimeout(function(){if(ui.wl.phase==="watch")wmStart(m,{why:"Watch the wall"})},0)});
on("welcome.closed",function(why){var s=wmNow();if(why==="watch ended"&&s&&s.why==="Watch the wall"&&s.phase==="play")sceneSkip()});
/* (P10.13, the seam with the guide's ✦ menu: the wall's moments play on the wall, so they are offered on the wall only, never in the
   card's ✦ menu, where they had pushed the card's own items past the phone's top) */
on("gb.items",function(out){if(G.on||G.scene||ui.route||ui.stop!=="closed")return out;return out.concat(wmVisitor().map(function(m){return"mo:"+m.id}))});
on("gb.item",function(k){var m=/^mo:/.test(k)?momentById(k.slice(3)):null;if(!m)return;var pl=wmPlan(m);return{title:L(m.name),line:fmt(TXT("ws_moment_row"),fmtNum(Math.round(pl.len_s))),icon:m.kind==="dusk"?"spark":"sparkles"}});
on("gb.go",function(k){var m=/^mo:/.test(k)?momentById(k.slice(3)):null;if(!m)return;wmStart(m,{why:"the ✦ menu",ask:wchAsk(m)});return true});
/* the parts stay in time order whatever a second's edit does (the Editor's rows draw them so) */
on("configChanged",function(){(D.wall.moments||[]).forEach(function(m){if(m.parts)m.parts.sort(function(a,b){return a.at_s-b.at_s})})});

/* ----- the voice registry: each moment's offer at each visit length, its end line and Fun's start, each audience ----- */
on("voice.lines",function(V){var O="world/wall-show";(D.wall.moments||[]).forEach(function(m){if(m.kind==="show"&&!momentParts(m,wmUses()).length)return;var nm=L(m.name);V.auds(function(a){var who=" ("+(AUDN[a]||a)+")",w=m.words||{};
    if(m.finale===true||m.finale==="true")MOMENT_LENGTHS.forEach(function(k){V.add(O,"Moment · "+nm+" · the offer, "+k+who,fmt(V.tx(w.offer),m.len[k]))});
    if(w.end&&V.tx(w.end))V.add(O,"Moment · "+nm+" · the end line"+who,V.tx(w.end));if(w.beat&&V.tx(w.beat))V.add(O,"Moment · "+nm+" · the guide conducts"+who,V.tx(w.beat))})})});

/* ----- the Editor: Experiences › 6.3 Moments (a list: each moment one line, its rows inside; Automatic first) ----- */
ui.moment=null;
function wmCur(){return momentById(ui.moment)||(D.wall.moments||[])[1]||(D.wall.moments||[])[0]||null}
function wmUseName(id){var o=lifeUses().filter(function(x){return x.u.id===id})[0];return o?(o.p?L(o.p.name):"The wall")+" · "+o.u.name:id+" (missing)"}
function wmLine(m){var u=wmUses();if(m.kind==="journey")return jnLine(m);if(m.kind==="dusk"){var n=wmWindows().length;return{sub:"automatic · every region with the role Window or door glows",count:n+(n===1?" window":" windows")}}
  var n2=momentParts(m,u).length;return{sub:m.auto?"every use that points at the content, left to right":(m.finale===true||m.finale==="true"?"the finale of every tour · ":"")+momentPlan(m,Object.assign(wmCtx(),{len:"classic"})).len_s+" s",count:n2+(n2===1?" part":" parts")}}
edList("exp:moments",function(){var cur=wmCur();return(D.wall.moments||[]).map(function(m){var s=wmLine(m);return{fo:"mom:"+m.id,title:m.auto==="points"?"Automatic · every use that points at the content, left to right":L(m.name),sub:s.sub,count:s.count,cur:!!cur&&cur.id===m.id}})});
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("mom:")!==0||!d.open||edQuiet(d))return;var mid=id.slice(4);
  Object.keys(ui.op).forEach(function(k){if(k.indexOf("mom:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;if(wmCur()&&mid===wmCur().id)return;ui.moment=mid;renderAll(false)},true);
/* the plan for the scope bar's visitor in one line */
function wmPlanLine(m){var p=wmPlan(m);if(m.kind==="journey")return jnPlanLine(p);if(m.kind==="dusk")return p.len_s+" s, "+(p.form==="full"?p.glows.length+" windows one by one, one every "+p.step_s+" s ("+p.hz+" light changes a second)":p.form==="calm"?"Calm: every window on at once, no flicker":"Reduce Motion: a still, every window lit")+", the warm grade "+Math.round(p.grade*100)+" %";
  return p.len_s+" s, "+(p.form==="full"?(p.version==="fun"?"Fun: Azu conducts":"Expert")+": "+p.parts.map(function(q){return q.use+" "+q.t0+"-"+q.t1+" s"}).join(", "):(p.form==="calm"?"Calm":"Reduce Motion")+": "+p.stills.map(function(q){return q.key+" "+q.t0+"-"+q.t1+" s"}).join(", ")+(p.fade_s?", "+p.fade_s+" s cross-fades":", cuts"))+(p.dropped.length?". Left out: "+p.dropped.map(function(d){return d.use+" ("+d.why+")"}).join("; "):"")}
var WM_LEN_NAMES={quick:"Quick",classic:"Normal",deep:"Deep"};
/* (round Time, part 3, J2) along the day: the Day axis's stops as a picker, and each stop's share of the show (Normal and Deep; Quick) */
function wmDayOpts(){var A=axisOf("day");return A?A.stops.map(function(s){return[s.id,L(s.name)]}):[]}
function wmDayRows(m,b){var A=axisOf("day");if(!A)return"";m.day=m.day||[];
  return A.stops.map(function(st){var j=m.day.map(function(d){return d.stop}).indexOf(st.id);if(j<0){m.day.push({stop:st.id,at:null,quick:null});j=m.day.length-1}var db=b+".day."+j;
    return row(L(st.name)+" · at (% of the show)",pslider(db+".at",0,100,1),"When the day reaches "+L(st.name)+" on a Normal or Deep visit, as a share of the show's length (the axis glides between two stops).",true)+
      (m.day[j].quick==null?rowRo(L(st.name)+" · at, Quick","Not reached","A Quick show ends at dusk: its day never reaches this stop (a fixed rule, DayShowRule PROPOSED).",true):
        row(L(st.name)+" · at, Quick (%)",pslider(db+".quick",0,100,1),"The same on a Quick visit (a Quick show ends at dusk).",true))}).join("")}
edPart("exp:moment",function(){var m=wmCur();if(!m)return note("No moments on this wall yet.");var i=D.wall.moments.indexOf(m),b="D.wall.moments."+i,us=wmUses(),opts=us.map(function(u){return[u.id,wmUseName(u.id)]}),cost=momentCost(m,us.map(function(u){return{id:u.id,cost:u.cost}}),EFFECT_COSTS);
  var lens=MOMENT_LENGTHS.map(function(k){return row("Length · "+WM_LEN_NAMES[k],pslider(b+".len."+k,m.kind==="show"&&!m.auto?MOMENT_RULES.show_min_s:10,m.kind==="show"&&!m.auto?MOMENT_RULES.show_max_s:90,5),"How long it lasts on a "+k+" visit (s); the offer says it. A shorter one starts its parts sooner, each playing its own run (never sped up); a part that would start after the end is left out.")}).join("");
  var starts=row("The visitor may start it",pseg(b+".visitor",["true","false"],["On","Off"]),"On: it is in the ✦ menu"+(m.kind==="show"?", and the welcome's Watch the wall plays it":"")+" (how one starts: the visitor; a date comes later, E9).")+
    (m.kind==="show"&&!m.auto?row("Offered as the finale",pseg(b+".finale",["true","false"],["Every tour","Never"]),"At the route's last stop's end (Quick, Normal and Deep, each at its length), after a game's finale if one is set: offered with its length (the two ways or Show me, and Not now), once a visit, never within 10 min of another show or a scene and never two shows in a row (the one pace, Experiences › 6.0 › Azu's offers). Not now closes it; it stays in the ✦ menu.")+
      row("How to watch",pseg(b+".watch",["choice","film","wall"],["The visitor's choice","On the phone","On the wall"]),"The visitor's choice (the default): asked once at the offer, “On your phone, like a film” or “On the wall”, and kept for the visit; without the camera the film. On the phone: the rest view opens on the show's span (its first part to the palace) and glides to each part as it plays, ending on the palace (Unity: RestView and a Cinemachine camera per shot on the Timeline). On the wall: Azu first guides the visitor to a good spot (back and to the side, most of the wall in view), then an aim target and an arrow lead the eye to each part; a part missed is not replayed (Unity: AR Foundation, a reticle at Camera.WorldToScreenPoint).")+
      rowRo("The good spot",Math.round(MOMENT_RULES.spot_fit*100)+" % of the show's span in view, its middle within "+Math.round(MOMENT_RULES.spot_side*100)+" % · then Start here or the spot itself","A fixed rule (GoodSpotRule PROPOSED): before the show on the wall, the visitor steps back until most of the show's span fits, and to the side towards its middle; Start here starts it anyway.")+
      refRow("The tour's end",D.wall.showSpot&&D.wall.showSpot.x!=null?"By the spot to watch the show ("+Math.round(routeMetres({x:+D.wall.showSpot.x},rtWall())*10)/10+" m along the wall, "+(+D.wall.showSpot.backM||0)+" m back)":"No spot marked: the tour ends where it is shortest",'data-gonode="3.1|wall:leash"',"Edit in Places › The wall › The leash","A soft rule of the route planner while the finale is a show: the walk from the last stop to the spot counts too, so the tour ends by it, and On the wall's good-spot guide starts from it. An author's Finale, a story's order, a jump and a blocked stop always win."):"");
  var tail=rowRo("For this visit",wmPlanLine(m),"What plays for the scope bar's visitor (audience, visit length, motion): each part's seconds, the stills of Calm and Reduce Motion, what is left out and why.")+
    rowRo("Its cost",cost+" of "+D.wall.budget+" points, counted alone","While it plays its parts' uses play together and every other use waits, so it counts alone in the wall's budget (as a scene does); the build checks it (tools/effects_check.js).")+
    row("Try",'<button class="ubtn sm" type="button" data-wmtry="'+esc(m.id)+'">Play it on the phone</button>',"Plays it now on the preview phone, as the visitor would start it (no offer).");
  if(m.kind==="journey")return jnRows(m,b,i,lens,starts,tail);
  if(m.kind==="dusk"){var wins=wmWindows();
    return rowRo("Kind","Dusk · automatic","Every region with the role Window or door (Places › the place › 3.3.2 › its shapes' Role) glows, one by one from the left, with a warm grade over the wall: painted glows only, never darkening. Calm: all at once, no flicker; Reduce Motion: a still. Unity: region materials with an emissive tint, URP's soft grade on the wall copy only.")+
      rowRo("Its windows",wins.length+": "+wins.map(function(w){return w.id}).join(", ")||"none yet","Automatic, left to right: give a region the role Window or door to add it.")+
      row("A glow every",pslider(b+".step_s",0.4,2,0.1),"Seconds between two windows lighting (more than a third of a second: under 3 light changes a second, WCAG 2.3.1).")+
      row("The warm grade",pslider(b+".grade",0,0.3,0.02),"How warm the wall turns (a screen blend over the wall's copy: it brightens, never darkens).")+lens+
      row("The end line",mpTx(m.words.end,true),"Said as it ends.")+starts+tail}
  var parts=m.auto?rowRo("Its parts",momentParts(m,us).map(function(p){return p.at_s+" s · "+wmUseName(p.use)}).join(" · ")||"no use points at the content yet","Automatic: every use marked Points at the content (Places › the place › On the wall), left to right, one every "+MOMENT_RULES.auto_gap_s+" s."):
    (m.parts||[]).map(function(p,j){var pb=b+".parts."+j;return row(fmtNum(j+1)+" · at "+p.at_s+" s",psel(pb+".use",opts.some(function(o){return o[0]===p.use})?opts:[[p.use,p.use+" (missing)"]].concat(opts))+pslider(pb+".at_s",0,MOMENT_RULES.show_max_s,1)+' <button class="del" type="button" data-wmdel="'+i+'|'+j+'" aria-label="Remove this part">Remove</button>',
      "A use picked from Places (a place's or the wall's Media here on the wall) and the second it starts at on the authored length ("+m.base_s+" s). It plays its own run: a figure one pass, a sound "+MOMENT_RULES.sound_s+" s, a loop or a repaint to the end. The parts stay in time order.")+
      (m.along==="day"?row(fmtNum(j+1)+" · at (hour)",psel(pb+".hour",wmDayOpts()),"Along the day: the hour this part belongs to (the Day axis's stop), shown with it in the Editor's list and checked against the show's day.",true):"")}).join("")+
      row("Add a part",'<button class="ubtn sm" type="button" data-wmadd="'+i+'">+ Add a part</button>',"A new part at the end: then pick its use and its second.");
  return rowRo("Kind",m.auto?"A show · automatic":"A show","It plays across the whole wall in the scene frame: offered with its length, Show me / Just tell me, lowered, skipped. Calm: its four stills cross-faded with their sounds; Reduce Motion: the stills; Fun: Azu conducts; Expert: the end line. Unity: a WallMoment Timeline firing EffectUses.")+parts+
    (m.auto?"":row("Along",pseg(b+".along",["","day"],["Its own time","The day"]),"The day: as it plays the wall's Day axis follows its clock, dawn to night (its look blends with the hour), each Day stop at its share of the show (below); a Quick visit's day ends at dusk. Its own time: the day stays as it is. Unity: the WallMoment Timeline's TimeState track.")+
      (m.along==="day"?wmDayRows(m,b):"")+
      (m.along==="day"?(m.stills||[]).map(function(s,j){return row("Still · "+L(s.name),psel(b+".stills."+j+".hour",wmDayOpts()),"Calm and Reduce Motion: this still holds the Day axis at its hour ("+s.uses.join(", ")+"), cross-faded (Calm) or cut (Reduce Motion).",true)}).join(""):
      rowRo("Calm's stills",(m.stills||[]).map(function(s){return L(s.name)+" ("+s.uses.join(", ")+")"}).join(" · "),"Calm and Reduce Motion play these four frames, each its uses' still frames under a warm light, for a quarter of the length each.")))+lens+
    row("The offer",mpTx(m.words.offer),"Azu's ask at the finale ({0}: its length in seconds for the visit).")+row("The end line",mpTx(m.words.end,true),"Said as it ends, and for Just tell me (Expert: the painters' workshop; Fun: the conductor's bow).")+
    row("Azu conducts",mpTx(m.words.beat,true),"Fun: said as it begins; Azu then points at each part as it starts.")+starts+tail});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-wmtry],[data-wmadd],[data-wmdel]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.wmtry){var m=momentById(t.dataset.wmtry);if(G.on)stopTour();if(ui.view!=="main")goScreen("main",{stop:"closed"});renderPhone(false);wmStart(m,{why:"the Editor's Try"});return}
  if(t.dataset.wmadd!=null){var M=D.wall.moments[+t.dataset.wmadd],ps=M.parts||(M.parts=[]),last=ps.length?ps[ps.length-1].at_s:0,u=wmUses()[0];ps.push({use:u?u.id:"",at_s:Math.min(MOMENT_RULES.show_max_s,last+5)});renderAll(true);return}
  var q=t.dataset.wmdel.split("|"),M2=D.wall.moments[+q[0]];if(M2&&M2.parts){M2.parts.splice(+q[1],1);renderAll(true)}},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.moments\\.|"));
/* each row's demo: the moment played on the preview phone (its Try) */
function wmDemo(key){var m=/^D\.wall\.moments\.(\d+)\./.exec(key),M=m?D.wall.moments[+m[1]]:wmCur();if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);if(M)wmStart(M,{why:"the Editor's demo"})}
rowDemos(function(key){if(/^D\.wall\.moments\./.test(key)||/^tx:ws_(show|dusk)_/.test(key))return{wall:true,wait:0,act:function(){wmDemo(key)},ring:".ws-top|.mainc"}});
/* round P10.11 (_4.5.1 §6.1's P10.11 row): Explore's Moments, after its Games: each moment a visitor may start (wmVisitor: its Visitor may
   start it On, a show with parts), its name and its length; a tap plays it on the wall at once (the visitor chose it). A wall-only feature:
   without the camera the section is hidden, as Ask about the view is */
sectionDef("explore","moments",{name:"Moments",line:"each moment a visitor may start (with the camera)",offers:function(){return cameraOn()&&LAB.wall==="lisbon"},draw:function(){var h="",rows=wmVisitor().map(function(m){var p=wmPlan(m);
    return{lead:{icon:m.kind==="dusk"?"clock":"sparkle"},title:L(m.name),line:fmt(TXT("guide_duration"),fmtNum(Math.max(1,Math.round((p.len_s||60)/60)))),trail:{chev:1},attrs:' data-xpmoment="'+esc(m.id)+'" tabindex="0"'}});
  if(!rows.length)return h;return h+'<section class="xp-sec" data-xpsec="moments"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("explore_moments")+'</b>'+compHtml("list",{rows:rows})+'</section>'}});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xpmoment]");if(!t)return;e.stopPropagation();e.preventDefault();feedback("tap");findReset();var m=momentById(t.dataset.xpmoment);
  if(G.on)stopTour();goScreen("main",{stop:"closed"});renderPhone(false);if(m)wmStart(m,{why:"Explore"})},true);
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("show.finale",{cls:"offer",kind:"show",priority:35,pace:"offer",el:".ws-chips",name:"The show as a tour's finale",node:"6.3",unity:"ShowOfferRule"});
