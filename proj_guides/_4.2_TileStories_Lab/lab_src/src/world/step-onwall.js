/* The place acts the step: a step's On the wall row (round P9.1, call 110; study _4.3 §4 c C2; the rule: world/wall-moments.js).
   - A step of a tour on the wall picks one of its place's world uses (Places › the POI › On the wall: a Wall Life use whose cue is Tour
     step / Guide line) or a scene told at the place (Places › The wall › On the wall), and when it plays: at the step's start, at its
     end, or at a word of its line, tapped in place, one word per version of the line (st.onWall, st.onWallAt, st.onWallWord: call 113 b):
     exactly the Gesture row's pattern (mascot/expression.js; the rule: world/wall-moments.js stepMomentOf).
     No pick ("From its block", the default): a use whose placement names the step's block plays at the step's start; None plays nothing.
   - It plays through the director (world/wall-life.js lifeFire: one moment at a time, the showcase slot; a fire that waited past its
     step is dropped) and counts in the wall's budget (the use is on the wall). Who sees it: worldUsePlays (Fun every one; another
     audience only the uses that point at the content); Calm and Reduce Motion play the use's own form (core/effects.js's gate).
   - A scene plays after its step's line (the director's rule: no stage motion while words are read): world/wall-scene.js offers it.
   - A word not in this language's line plays the use at the step's end, and the row says so.
   Only a tour on the wall plays it (the card's tour has no wall to act on).
   Unity: GuideStep.worldUse (StepWorldUse {useId, at: Start | End | Word, wordIndex}), fired by WorldTourController on the step's
   events into the EffectDirector (an Animator trigger, a PlayableDirector, ParticleSystem.Play or VideoPlayer.Play in the POI's World
   Content prefab). */

/* the world uses a step of this place may pick: its Wall Life uses cued by a tour step, and the wall's scenes told at it */
function sowUses(p){if(!p)return[];return(p.world.onWall||[]).filter(function(u){var r=effectResolve(u);return r&&r.kind==="wall life"&&(u.cue==="step"||u.cue==="line")})}
function sowScenes(p){return p?(D.wall.scenes||[]).filter(function(s){return s.place===p.id}):[]}
function sowScene(id){return(D.wall.scenes||[]).filter(function(s){return s.id===id})[0]||null}
/* the step's block (its key on the card), "" for a story row or the hero */
function sowBlockOf(st){return st&&/^b:/.test(st.ref||"")?st.ref.slice(2):""}
/* the step's pick on its place: {id, at, word, from, use, scene} */
function sowPick(st,p){if(st&&st.onWall==="today")return{id:"today",today:true,at:"start",word:-1,from:"step"};var k=stepWorldPick(st,sowUses(p),sowBlockOf(st),stepVersion());k.use=k.id?byId(sowUses(p),k.id):null;k.scene=k.id&&!k.use?sowScene(k.id):null;
  if(k.id&&!k.use&&!k.scene)k.missing=true;return k}
/* the use's verdict for the visitor now: worldUsePlays with the gate's form */
function sowVerdict(u){var r=u&&effectResolve(u);return worldUsePlays(u,{aud:audienceNow(),form:r?r.fx.form:"full"})}

/* ----- the run: G.sow while a step of a tour on the wall plays ----- */
G.sow=null;
function sowOn(){return G.on&&typeof wtWall==="function"&&wtWall()&&ui.wt.where==="wall"}
/* fire the step's pick: a use through the director, a scene's offer (world/wall-scene.js) */
function sowFire(s,why){if(!s||s.fired)return;s.fired=true;var k=s.pick;
  // (80 → 100 % · The map) the step's today form: where the place stands today (world/geo-way.js gwStepToday)
  if(k.today){var ok=typeof gwStepToday==="function"&&gwStepToday(wtPlace());s.log.push({act:ok?"today":"skip",id:"today",why:ok?why:"no spot today"});return}
  if(k.scene){s.log.push({act:"scene",id:k.scene.id,why:why});sceneOffer(k.scene,s.st);return}
  if(!k.use)return;var v=sowVerdict(k.use);s.verdict=v;
  if(!v.play){s.log.push({act:"skip",id:k.use.id,why:v.why});return}
  var ok=lifeFire(k.use.id,"step "+(G.i+1)+": "+why);s.log.push({act:ok?"play":"skip",id:k.use.id,form:v.form,why:ok?why:"the wall lacks it"});G.sowLast={id:k.use.id,step:s.st.id,why:why,form:v.form,at:performance.now()}}
on("runStep.before",function(){var st=G.on&&D.tour.guideSteps[G.i];G.sow=null;if(!st||!sowOn())return;var p=wtPlace(),k=sowPick(st,p);if(!k.id)return;
  G.sow={id:st.id,st:st,pick:k,fired:false,log:[]};
  // a scene always waits for the line's end; a use at a word not in this language's line plays at the end
  if(k.scene){k.at="end";return}if(k.at==="word"&&k.word>=sowWords(st).length)k.at="end";
  if(k.at==="start")sowFire(G.sow,"at its start")});
on("markWord.after",function(k){var s=G.sow,st=G.on&&D.tour.guideSteps[G.i];if(!s||!st||s.id!==st.id||s.fired||s.pick.at!=="word"||G.askOpen)return;
  if(k>=s.pick.word)sowFire(s,"at the word “"+((G.words[s.pick.word]||{}).w||"")+"”")});
on("tourStep.ended",function(st){var s=G.sow;if(!s||!st||s.id!==st.id||s.fired||s.pick.at!=="end")return;sowFire(s,"at its end")});
on("stopTour.before",function(){G.sow=null});
/* the line's words as the voice splits them, in the phone's language */
function sowWords(st){return String(stepText(st)||"").match(/\S+/g)||[]}

/* ----- the passive marks: what the step's pick does for the scope bar's options, with no click ----- */
function sowMarks(st,p,k){var out=[],who=AUDN[P.profile.audience]||P.profile.audience,m=motionNow();if(!k.id)return out;
  if(k.today){out.push({k:"today",t:"Today's city shows where the place stands today (the places' layer, its spot lit) as the step starts; it goes with the step."});return out}
  if(k.missing){out.push({k:"not on this place",t:"The step picks a use this place no longer has: nothing plays."});return out}
  if(k.scene){var pl=scenePlan(k.scene,wsCtx());out.push({k:"after its line",t:"A scene plays after the step's line (nothing moves on the wall while words are read), offered first: Show me / Just tell me."});
    if(!pl.offer)out.push({k:"not offered",t:"For "+who+": not offered ("+pl.why+")."});
    if(pl.scope!==k.scene.scope)out.push({k:"the region only",t:"For this visit or phone: on the place's region only ("+(lengthNow()==="quick"?"a Quick visit":"a tier 0-1 phone")+")."});
    if(pl.form!=="full")out.push({k:pl.form==="calm"?"Calm: four stills":"Reduce Motion: stills",t:pl.form==="calm"?"At the motion level Calm: four stills cross-fade, the sound low.":"Under Reduce Motion: the stills with cuts or 0.2 s fades"+(pl.haptics?"":", no haptics")+"."});
    return out}
  var v=sowVerdict(k.use);if(!v.play)out.push({k:"not played",t:"For "+who+": not played ("+v.why+")."});
  else if(v.form!=="full")out.push({k:v.form==="still"?"Reduce Motion: still":"Motion level Calm",t:"Plays "+v.why+"."});
  if(k.from==="block")out.push({k:"from its block",t:"No pick of its own: its block's use plays at the step's start."});
  return out}

/* ----- Editor: a step's On the wall row (Places › the POI › Guide script, beside the gesture) ----- */
on("gstep.first",function(h,st,j){var p=typeof wtPlaceOfCard==="function"?wtPlaceOfCard():null;if(!p)return h;var path=expStepPath(j),k=sowPick(st,p),uses=sowUses(p),scs=sowScenes(p),
    def=stepWorldPick({},uses,sowBlockOf(st),""),du=def.id?byId(uses,def.id):null,
    opts=[["auto","From its block"+(du?" ("+du.name+", at the start)":" (nothing)")],["none","None"]].concat(p.today&&p.today.at?[["today","Today: where it stands (Today's city)"]]:[]).concat(uses.map(function(u){return[u.id,u.name]})).concat(scs.map(function(s){return[s.id,"Scene · "+s.name]})),
    body=psel(path+".onWall",opts);
  if(k.from==="step"&&k.use)body+=stepMomentHtml(path,st,"onWallAt","onWallWord");
  body+=expMarksHtml((k.from==="step"&&k.use?stepMomentMarks(st,"onWallAt","onWallWord",sowWords(st).length):[]).concat(sowMarks(st,p,k)));
  return h+row("On the wall",body,"What the place does on the wall at this step, in a tour on the wall: one of its world uses (Places › the POI › On the wall, a use cued by a tour step) or a scene told here (Places › The wall › On the wall), and when: at the step's start, at its end, or at a word of its line (tap the word; it is kept for each version of the line, its language and audience: a version with none plays at the step's start). From its block: a use whose placement names the step's block plays at its start. It plays through the director, one moment at a time; the mark says when it will not play and why. A scene always plays after the line, offered first.")});
on("gstep.line",function(h,st){var p=typeof wtPlaceOfCard==="function"?wtPlaceOfCard():null,k=p?sowPick(st,p):null;if(!k||!k.id||k.from!=="step")return h;
  var nm=k.today?"Today":k.use?k.use.name:k.scene?k.scene.name:"?",ws=sowWords(st);return h+' <span class="uses">· on the wall: '+esc(nm)+" "+esc(k.scene?"after its line":k.at==="word"?"at “"+(ws[k.word]||"?")+"”":k.at==="end"?"at the end":"at the start")+'</span>'});
/* the self-test: a pick changes what plays on the wall during a tour (behaviour), not the still phone it compares */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.tour\\.guideSteps\\.\\d+\\.(onWall|onWallAt)|D\\.wall\\.pois\\.\\d+\\.world\\.onWall\\.\\d+\\.points|"));
/* each row's demo: the tour on the wall at that step */
rowDemos(function(key){var m=/^(?:D\.tour\.guideSteps|ui\.fullSteps)\.(\d+)\.(onWall|onWallAt)$/.exec(key);if(m){var st=(ui.fullSteps||D.tour.guideSteps)[+m[1]];return st?{wall:true,wait:0,act:function(){wtDemoTour(st.id)},ring:"#world|.wtour"}:null}
  var q=/^D\.wall\.pois\.(\d+)\.world\.onWall\.(\d+)\.points$/.exec(key);if(q)return{wall:true,wait:0,act:function(){var p=D.wall.pois[+q[1]],u=p&&p.world.onWall[+q[2]];wtDemoTour("g1");if(u)setTimeout(function(){lifeFire(u.id,"its row's demo")},1200)},ring:"#world"}});

/* ----- round Time 80 % (_4.8 J4): a tour step that moves time. A step's Go to a time (3.3.8 › a step › On the wall › Go to a time, a stop
   of the wall's Years axis; kept in the point's tour by the step's content ref, so a tour made again from the card keeps it): as the step
   begins the wall's time sweeps there (by the step: the markers, the region's pictures and the uses follow); at the next step without one
   it sweeps home; the tour's end, or its Stop, always takes the wall home (a fixed rule: a tour never leaves the wall in 1580). Calm: the
   sweep is slower; Reduce Motion: a cut (timeGlide's rules). Unity: GuideStep.TimeStop, applied by TourRunner through TimeState ----- */
/* the palace's tour: Manuel's row (r2) goes back to c. 1500, the Torreão's row (r4, Deep) to the 1580s */
(function(){var t=atTour("painting");t.time=t.time||{"r:r2":"y1500","r:r4":"y1580"}})();
function sowTimeGo(v){if(typeof timeGlide==="function")timeGlide(v,"step");else setTime("years",v,"step")}
/* the step's place among the steps on its block (0 the first): each step its own Go to a time (80 → 100 %) */
function sowStepK(steps,j){var st=steps[j];if(!st||!st.ref)return 0;var k=0;for(var i=0;i<j;i++){var s=steps[i];if(s&&s.ref===st.ref&&s.act!=="intro"&&s.act!=="teaser")k++}return k}
on("runStep.before",function(){var st=G.on&&D.tour.guideSteps[G.i];if(!st)return;var id=stepTimeOf(st,atTour().time,sowStepK(D.tour.guideSteps,G.i));
  if(id){G.stepTime=id;sowTimeGo(stopIndex("years",id));emit("step.time",id);return}
  if(G.stepTime){G.stepTime=null;sowTimeGo(axisHome("years"));emit("step.time","")}});
on("stopTour.before",function(){if(G.stepTime||timeState().by==="step"&&timeAway()){G.stepTime=null;timeHome("step")}});
/* (Time, part 2, call 208: Fun's lever and Expert's date said) a step that moves time says so as it begins: a lead-in before its words, in
   the step's own line (the read-along, the rendered clip and the tour's checks hear one line). Fun the lever (at_time_lever_back /
   _on), Expert the move and the date (at_time_back / _on, at_time_at: "Let's step back in time. We're in the 1580s.", the date left out
   when the step's words say its year), back or forward from the time before
   it (the step before's Go to a time, else home: a step without one sweeps home); a step that stays at the time before says none, and
   the other audiences none (the control's ruler and the markers show the move). The date as the timeline says it (at_date_*); Today
   says none (the step's words name it). Unity: GuideTourBuilder adds the lead-in from CardStrings at_time_* */
function sowDateSaid(date,lang){var W=function(k){return wordIn(D.words.tx[k],lang)},d=String(date||""),m=/^c\.\s*(\d{3,4})$/.exec(d);if(m)return fmt(W("at_date_circa"),m[1]);
  m=/^(\d{3}0)s$/.exec(d);if(m)return fmt(W("at_date_decade"),langPack("at.decadeYear",lang)?m[1]:d);return/^\d{3,4}$/.test(d)?fmt(W("at_date_year"),d):""}
function sowLead(id,prevI,aud,lang,body){var A=axisOf("years"),s=A&&stopOf(A,id);if(!s||aud!=="fun"&&aud!=="expert")return"";var back=stopIndex(A,id)<prevI,W=function(k){return wordIn(D.words.tx[k],lang)};
  if(aud==="fun")return W(back?"at_time_lever_back":"at_time_lever_on");
  // the date once: a step whose words already say its year ("Around 1500 Manuel I...") hears the move only
  var ds=sowDateSaid(s.date,lang),y=(/\d{3,4}/.exec(s.date||"")||[""])[0],has=!!y&&String(body||"").indexOf(y)>=0;return W(back?"at_time_back":"at_time_on")+(ds&&!has?" "+fmt(W("at_time_at"),ds):"")}
on("atSteps.out",function(out,poi){var A=axisOf("years");if(!A)return out;var times=atTour(poi).time,aud=audienceNow(),home=axisHome(A),prevI=home,langs=langCodes();
  out.forEach(function(s,j){if(s.act==="intro"||s.act==="teaser"||s.act==="end")return;var id=stepTimeOf(s,times,sowStepK(out,j));if(!id){prevI=home;return}var i=stopIndex(A,id);if(i===prevI)return;
    var lead={},any=false;langs.forEach(function(l){lead[l]=sowLead(id,prevI,aud,l,s.text&&typeof s.text==="object"?s.text[l]:s.text);if(lead[l])any=true});prevI=i;if(!any)return;
    var t=s.text&&typeof s.text==="object"?s.text:{},nt={};langs.forEach(function(l){nt[l]=lead[l]?lead[l]+" "+String(t[l]||""):String(t[l]||"")});s.text=nt;s.at=Object.assign({},s.at,{timeLead:lead})});
  return out});
/* the Editor: 3.3.8 › a step › On the wall › Go to a time, in place */
on("gstep.first",function(h,st,j){if(!st||!st.ref||st.act==="intro"||st.act==="teaser")return h;var poi=ui.m&&ui.m.poi||"painting",A=axisOf("years");if(!A)return h;var tt=atTour(poi);tt.time=tt.time||{};
  /* (80 → 100 %) each step its own stop picker: the first step on a block keeps its block's (the ref), a later one its own (ref#k), which
     takes its block's while none is picked */
  var all=ui.fullSteps||D.tour.guideSteps||[],k=j!=null?sowStepK(all,j):0,key=stepTimeKey(st,k),own=tt.time[key],inh=k>0?tt.time[st.ref]:"";
  return h+row("Go to a time",psel("D.tour.tours."+poi+".time."+key,[["",k>0?"As its block's first step"+(inh?" ("+tmStopWords(A,inh)+")":" (none)"):"None"]].concat(A.stops.map(function(s){return[s.id,(s.date?s.date+" · ":"")+L(s.name)]}))),
    "The wall's time sweeps to this stop as the step begins (the markers, the region's pictures and the uses follow), and back home at the next step without one; the tour's end always goes home. "+(own?"This step: "+tmStopWords(A,own)+".":inh?"This step: its block's, "+tmStopWords(A,inh)+".":"None: the wall stays where it is."))});
/* a step's Go to a time moves the wall when the step plays (a tour's behaviour, its demo the wall at that stop) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.tour\\.tours\\.[^.]+\\.time\\.|"));
rowDemos(function(key){var m=/^D\.tour\.tours\.[^.]+\.time\.(.+)$/.exec(key);if(!m)return;return{wall:true,wait:0,act:function(){var poi=ui.m&&ui.m.poi||"painting",id=(atTour(poi).time||{})[m[1]];if(!ui.tc)tcShow({host:"menu"});tcGlide(id?stopIndex("years",id):axisHome("years"),"editor")},ring:".tc"}});
