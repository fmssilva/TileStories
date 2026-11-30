/* Journeys, A day in 1700 and the palace's model through time (round 80 % · Play and extras, calls 178, 202; study _4.8 J1, J2, V2, M1;
   the rules: world/time-play-plan.js journeyPlan, storyOfJourney, dayShowV):
   - J1, journeys: a 6.3 moment of kind Journey is an ordered list of the Years axis's stops. "The city through time" holds the
     earthquake scene's acts by reference (its stops are the acts: one home), so on the wall it plays in the scene's frame exactly as
     before (offered, Show me, Skip, the stills, the time control after it); "The palace's three lives" is authored (c. 1500 → the 1580s →
     1755), each stop its seconds per visit length and its line. Experiences › 6.3 lists them with the shows; each stop edited in place.
   - V2, a journey as a film: the story reel (world/story-show.js) plays it, each stop a beat: the years sweep to the stop, the rest view
     frames the stop's region, letterboxed, and the stop's line is its caption (Reduce Motion cuts). How to watch: the visitor's choice,
     On the phone, On the wall.
   - J2, A day in 1700: a show moment along the Day axis (6.3 › the show › Along: The day): as it plays the Day axis follows its clock,
     dawn (the sky, the river waking) → the morning (the ships, the carriage, people crossing the square: the market by day) → dusk (the
     bells) → night (the lanterns on the ships); its grade blends with the time (world/time-day.js draws the looks). Quick (45 s) ends at
     dusk; Calm its four stills, each at its hour, cross-faded; Reduce Motion the stills, cut (no glow ramp). At its end the day goes home.
   - (round Time, part 3) A day in 1700's day is data: each Day stop's share of the show (6.3 › the show › Along: The day, its rows in
     place), a Quick visit's its own; Expert's top bar names the hour by its bell (Prime, Terce, Vespers, Compline: 3.1 › Time › The day ›
     a stop › Its bell); Fun's guide wakes the city as it begins (dy_wake, delighted).
   - M1, the palace's model belongs to its time: the model on the wall ("The palace rises") stands only while its place stands
     (placeAt: before 1755); as the years sweep back across 1755 it rises again out of the tiles (its rise replays, from the moment the
     sweep crosses), and going past 1755 it sinks into the tiles with its place (round Time, part 3: its rise played backwards, Calm a
     fade, Reduce Motion a cut; media/model.js modelWallSinking), never a cut for the visitor who sees motion.
   - (round Time, part 3, J3) "The morning of 1 November" is a 6.3 journey over the earthquake's zoom (its stops the zoom's hours, edited
     in place like the others), its quiet and then the rebuilding line as the wall reaches 1758; Watch the morning in the zoom plays it
     (Expert, Normal and Deep). Its eyewitness quotes wait for the historian.
   Unity PROPOSED: WallMomentDefinition of kind Journey (its stops: TimeStop references, JourneyTracks generated from them), MomentFilmRunner
   (the reel's film way), a Timeline TimeState track driving the Day axis (a custom PlayableAsset), EffectUse.When on the model's use with
   ModelOnWallView playing its rise and its reverse. */
["jn_offer","jn_lives_1500","jn_lives_1580","jn_lives_1755","dy_offer","dy_end","dy_wake","jn_morning_hook","jn_morning_0930","jn_morning_0940","jn_morning_1020","jn_morning_noon","jn_morning_after","jn_morning_rebuild"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var JN={last:null,m1:{rises:0,downs:0,wait:{}},day:null};

/* ----- J1: a journey's plan for the visitor now, and its start ----- */
function jnCtx(){return Object.assign(wsCtx(),{len:lengthNow()})}
function jnPlan(m){return journeyPlan(m,jnCtx(),scenePlan)}
/* the way it plays: the author's (On the phone · On the wall), else the visitor's pick this visit; no camera, the film */
function jnWay(m,o){if(o&&(o.way==="film"||o.way==="wall"))return o.way;if(!cameraOn())return"film";if(m.watch==="film"||m.watch==="wall")return m.watch;return sgMem().showWay==="film"?"film":"wall"}
/* start a journey: a journey that holds a scene's acts on the wall is that scene (its frame, as built); else, and as a film, the reel */
function jnStart(m,o){o=o||{};var way=jnWay(m,o),sc=m.scene?(D.wall.scenes||[]).filter(function(x){return x.id===m.scene})[0]:null;JN.last={id:m.id,way:way,host:sc&&way==="wall"?"scene":"reel",by:o.why||"the visitor"};
  if(sc&&way==="wall"){if(G.story)storyEnd("a journey");return sceneShow(sc,wsPlan(sc),{why:o.why||"the visitor's start"})}
  return storyPlay("journey:"+m.id,{way:way,by:o.why||"the visitor"})}
/* its line in 6.3's list and its plan in words */
/* a stop's words: an axis's stop, or a zoom's hour ("09:40 · The ground shakes") */
function jnStopWords(m,key){if(m.zoom){var h=hlOf(m.zoom),z=h&&h.zoom.stops.filter(function(x){return x.id===key})[0];return z?L(z.at)+" · "+L(z.name):key}return tmStopWords(axisOf("years"),key)}
function jnLine(m){var p=jnPlan(m);return{sub:"a journey"+(m.zoom?" over a zoom":"")+" · "+(m.stops||[]).map(function(s){return jnStopWords(m,s.key)}).join(" → ")+" · "+p.len_s+" s",count:(m.stops||[]).length+" stops"}}
function jnPlanLine(p){return p.len_s+" s"+(p.scene?", in the scene's frame on the wall, or the reel as a film":", in the reel (a film) or on the wall")+": "+p.stops.map(function(s){return s.key+" "+s.t0+"-"+s.t1+" s"}).join(", ")+
  (p.stills.length?", "+p.form+": "+p.stills.length+" stills":"")+(p.dropped.length?". Left out: "+p.dropped.map(function(d){return d.key+" ("+d.why+")"}).join("; "):"")}

/* ----- J2: A day in 1700, the Day axis along the show's clock ----- */
function jnDayShow(){var s=wmNow();if(!s||s.phase!=="play")return null;var m=momentById(s.sc.moment);return m&&m.along==="day"?{s:s,m:m}:null}
on("world.drawUnder",function(){var d=jnDayShow();if(!d)return;var s=d.s,p=s.plan,A=axisOf("day"),v;if(!A)return;WORLD.busy=true;
  if(p.form!=="full"){var St=momentStillAt(p,Math.min(s.t,p.len_s-0.001)),st=St&&(d.m.stills||[]).filter(function(x){return x.key===St.key})[0];v=st?Math.max(0,stopIndex(A,st.hour)):0}
  else v=dayShowV(p.len_s,s.t,{len:lengthNow(),knots:dayKnots(d.m,A,lengthNow())});
  var was=JN.day&&JN.day.id===d.m.id?JN.day.at:"";JN.day={id:d.m.id,v:v,t:s.t,form:p.form,seen:(JN.day&&JN.day.id===d.m.id?JN.day.seen:{})};JN.day.at=A.stops[timeStop(A,v)].id;JN.day.seen[JN.day.at]=1;
  if(timeState().day!==v)setTime("day",v,"moment");if(was!==JN.day.at)wsTop(true)});
/* (round Time, part 3, J2) Expert: the top bar names the hour as the bells rang it ("Vespers · Dusk"), the Day stop the show is at */
function jnBellNow(){var d=JN.day,A=axisOf("day");if(!d||d.done||!A||audienceNow()!=="expert")return"";var st=stopOf(A,d.at);return st&&st.bell&&L(st.bell)?L(st.bell)+" · "+L(st.name):""}
on("ws.topLabel",function(s){if(!s||!s.sc||s.sc.kind!=="show"||(momentById(s.sc.moment)||{}).along!=="day")return;var b=jnBellNow();if(b)return'<span class="wa-year jn-bell">'+esc(b)+'</span>'});
/* (round Time, part 3, J2) Fun: the guide wakes the city as the show begins (its beat line, dy_wake), delighted while it says it */
var JN_WAKE={s:3};
on("scene.play",function(s){if(s.sc.kind!=="show"||(momentById(s.sc.moment)||{}).along!=="day"||s.plan.version!=="fun"||s.plan.form!=="full")return;JN.wake=performance.now()+JN_WAKE.s*1000;if(typeof azApply==="function")azApply();emit("jn.wake",s.sc.moment);
  setTimeout(function(){JN.wake=0;if(typeof azApply==="function")azApply()},JN_WAKE.s*1000)});
on("azMood.answer",function(){if(JN.wake&&performance.now()<JN.wake)return"big"});
on("scene.play",function(s){if(s.sc.kind==="show"&&(momentById(s.sc.moment)||{}).along==="day")JN.day={id:s.sc.moment,v:0,t:0,form:s.plan.form,seen:{}}});
/* its end: the day goes home (the painting's own daylight) */
on("scene.end",function(s){if(!s||!s.sc||s.sc.kind!=="show"||(momentById(s.sc.moment)||{}).along!=="day")return;var A=axisOf("day");if(A&&timeState().day!==axisHome(A))setTime("day",axisHome(A),"home");if(JN.day)JN.day.done=true});

/* ----- M1: the palace's model through time: its rise replays as its place comes back (the years swept back before 1755) ----- */
on("timeChanged",function(e){if(!e||e.axis!=="years"||typeof modelWallUses!=="function")return;modelWallUses().forEach(function(w){var wait=!!firstAnswer("life.timeWait",{p:w.p,u:w.u}),was=JN.m1.wait[w.p.id];
  if(was===true&&!wait){delete MODEL_RISE[w.p.id];JN.m1.rises++;JN.m1.last={place:w.p.id,up:true,y:timeYear("years",e.v)}}else if(was===false&&wait){JN.m1.downs++;JN.m1.last={place:w.p.id,up:false,y:timeYear("years",e.v)}}
  JN.m1.wait[w.p.id]=wait});
  // the wall's models placed at once as the years cross: the rise (or the sink) starts with the sweep, not at the next repaint
  if(typeof modelWallPlace==="function")modelWallPlace()});

/* ----- the voice registry: the journeys' lines, A day in 1700's offer and end ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["jn_lives_1500","The palace's three lives · c. 1500"],["jn_lives_1580","The palace's three lives · the 1580s"],["jn_lives_1755","The palace's three lives · 1755"],
  ["dy_offer","A day in 1700 · the offer"],["dy_end","A day in 1700 · the end line"]].forEach(function(x){V.add("world/time-journey","Journey · "+x[1]+who,fmt(V.tx(x[0]),"75"))});
  // (round Time, part 3, J3) the morning of 1 November: Expert only (never Fun)
  if(a!=="fun")[["jn_morning_hook","the hook"],["jn_morning_0930","09:30"],["jn_morning_0940","09:40"],["jn_morning_1020","10:20"],["jn_morning_noon","noon"],["jn_morning_after","the day after"],["jn_morning_rebuild","the rebuilding, after the quiet"]].forEach(function(x){
    V.add("world/time-journey","Journey · The morning of 1 November · "+x[1]+who,V.tx(x[0]))})})});

/* (decision pass, step 1) a journey's stops edited in place: + Add a stop (the next stop of its axis, or of its zoom, after the last one,
   the order the build checks; the last stop's seconds and frame; its own line, a new word to write) and Remove this stop (one stays at
   least). A journey that holds a scene's acts adds them on the scene (one home). One Undo step each. Unity: WallMomentDefinition's
   stops (a ReorderableList of TimeStop references) */
function jnNextStop(m){var ks=journeyStops(m),used=(m.stops||[]).map(function(s){return s.key}),last=used.length?ks.indexOf(used[used.length-1]):-1;
  for(var i=last+1;i<ks.length;i++)if(used.indexOf(ks[i])<0)return ks[i];return""}
function jnAddStop(m){var k=jnNextStop(m);if(!k)return null;var ss=m.stops||(m.stops=[]),last=ss[ss.length-1]||{},w="jn_"+m.id+"_"+k.replace(/[^a-z0-9_]/gi,"_");
  if(!D.words.tx[w]){D.words.tx[w]={en:"",pt:""};TXOWN[w]="exp:moment";TXP[w]=L(m.name)+" · "+jnStopWords(m,k);
    TXW[w]="A journey's stop's line, added in the Editor (6.3): said as the years reach the stop. A voice line (to render).";TXF[w]="";scopeDeclare("D.words.tx."+w,"words")}
  var s={key:k,at:Object.assign({quick:8,classic:10,deep:12},last.at||{}),line:w};if(last.frame)s.frame=JSON.parse(JSON.stringify(last.frame));ss.push(s);return s}
function jnRemoveStop(m,j){if(!m.stops||m.stops.length<2||!m.stops[j])return false;m.stops.splice(j,1);return true}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-jnstop]");if(!t)return;e.preventDefault();e.stopPropagation();var q=t.dataset.jnstop.split("|"),m=D.wall.moments[+q[1]];if(!m||m.kind!=="journey"||m.scene)return;
  if(q[0]==="add"){var s=jnAddStop(m);if(s){ui.op["jns:"+m.id+":"+(m.stops.length-1)]=true;renderAll(true)}return}
  if(jnRemoveStop(m,+q[2]))renderAll(true)},true);
/* ----- the Editor: Experiences › 6.3 Moments › a journey, in place (its stops as an accordion: the collapsed rows are the table) ----- */
function jnRows(m,b,i,lens,starts,tail){var A=axisOf("years"),sc=m.scene?(D.wall.scenes||[]).filter(function(x){return x.id===m.scene})[0]:null,opts=journeyStops(m).map(function(id){return[id,jnStopWords(m,id)]});
  return rowRo("Kind","A journey"+(sc?" · the scene's acts":m.zoom?" · over the earthquake's zoom":""),"An ordered list of the Years axis's stops (Places › The wall › Time), each its seconds per visit length and its line. "+(sc?"Its stops are the earthquake scene's acts, by reference (one home): on the wall it plays in the scene's frame as built; edit them here or on the scene's foldout.":"It plays as a film in the reel, or on the wall with the guide (the years sweep to each stop, its region framed).")+" Unity: WallMomentDefinition of kind Journey, JourneyTracks.")+
    (sc?refRow("Its scene",sc.name,'data-gonode="3.1|wall:onwall"',"Open Places › The wall › On the wall ›","The scene's foldout keeps its acts' files and labels; the journey reads them."):"")+
    (m.stops||[]).map(function(s,j){var sb=b+".stops."+j,a=sc?actOf(sc,s.key):null;
      return fo("jns:"+m.id+":"+j,fmtNum(j+1)+" · <b>"+esc(jnStopWords(m,s.key))+'</b> <span class="sub">· '+(s.quake?"the scene's own length":["quick","classic","deep"].map(function(k){return(+(s.at||{})[k]||0)+" s"}).join(" · "))+'</span>',null,function(){
        return(sc?rowRo("The stop",tmStopWords(A,s.key)+" · an act of the scene ("+L(a.name)+")","An act's stop is its key: the scene's acts follow the axis's order (the build checks it)."):row("The stop",psel(sb+".key",opts),m.zoom?"An hour of the highlight's zoom (Places › The wall › Time › its Highlights): the zoom opens on it as the stop plays, its clock in the caption. The hours keep their order (the build checks it).":"A stop of the Years axis, picked from Places › The wall › Time. The stops keep the axis's order (the build checks it)."))+
          (s.quake?"":["quick","classic","deep"].map(function(k){return row("Seconds · "+WM_LEN_NAMES[k],pslider(sb+".at."+k,0,40,1),"Its seconds on a "+k+" visit (0: left out). A Quick journey keeps to "+ACT_RULES.quick_s+" s.")}).join(""))+
          (s.line&&!sc?row("Its line",mpTx(s.line,true),"Said as the years reach it (Fun's and Expert's versions with the scope bar): warm, a guide's words."):"")+
          (sc?"":row("",'<button class="ubtn sm" type="button" data-jnstop="del|'+i+'|'+j+'"'+((m.stops||[]).length<2?" disabled":"")+'>Remove this stop</button>',"Takes the stop out of the journey (a journey keeps one stop at least). One Undo step."))},4)}).join("")+
    (sc?rowRo("Add a stop","the scene's acts","Its stops are the earthquake scene's acts, by reference: an act is added on the scene's foldout (one home)."):
      row("",'<button class="ubtn sm" type="button" data-jnstop="add|'+i+'"'+(jnNextStop(m)?"":" disabled")+'>+ Add a stop</button>',jnNextStop(m)?"A new stop at "+jnStopWords(m,jnNextStop(m))+" (the next "+(m.zoom?"hour of the zoom":"stop of the Years axis")+" after the last one), the last stop's seconds and frame, its line to write. One Undo step.":"Every "+(m.zoom?"hour of the zoom":"stop of the axis")+" after the last one is in the journey already."))+
    // (round Time, part 3, J3) a journey's own end: the quiet, then the rebuilding line as the wall reaches its stop
    (m.end?rowRo("Its end","the quiet ("+STORY_RULES.quiet_s+" s), then the rebuilding line at "+tmStopWords(A,m.end.stop),"A fixed rule (the scene's quiet: no words while the last hour sinks in), then the line below as the wall reaches its stop.")+
      row("The rebuilding line",mpTx(m.end.line,true),"Said after the quiet, as the wall reaches "+tmStopWords(A,m.end.stop)+": the city beginning again. Its eyewitness quotes (How we know) wait for the historian."):"")+
    (m.story&&m.story.hook?row("Its hook",mpTx(m.story.hook,true),"Said as it begins (History, How sure: "+m.story.sure+(m.story.solemn?", Solemn: no music, never playful":"")+")."):"")+
    (m.auds?rowRo("Who and when",m.auds.filter(function(a){return!!AUDN[a]}).map(function(a){return AUDN[a]}).join(" and ")+" · "+(m.lens||[]).map(function(k){return WM_LEN_NAMES[k]}).join(" and ")+" visits","Reached from its zoom (Watch the morning); never for Fun, never on a Quick visit."):"")+
    row("How to watch",pseg(b+".watch",["choice","film","wall"],["The visitor's choice","On the phone","On the wall"]),"On the phone: the reel plays it as a film (the rest view frames each stop's region, letterboxed; Reduce Motion cuts). On the wall: "+(sc?"the scene's frame, as built":"the guide on the wall, the years sweeping to each stop")+". Without the camera the film.")+
    lens+starts+tail}
