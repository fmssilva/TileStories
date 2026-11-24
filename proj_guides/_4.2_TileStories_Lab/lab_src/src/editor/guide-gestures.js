/* The Guide tab › 7.1 The mascot › Gestures (P8.0, _3.9 §4 and §6): the gesture library (mascot/gestures.js, D.guide.gestures) edited in
   place, one foldout a gesture (its collapsed line is the table: its name, its family, what it does, a ▶ and what does not play now). Open:
   what it does and its knobs, its Calm and Reduce Motion forms, its budget, its Unity key, its uses; the liveliness' gain once above them.
   Each ▶ plays the gesture on the guide's Azu through the director (mascot/director.js) with the demo flag, which lifts only the budget
   and the reading rule. Under each gesture, with no click, what does not play now and why (gestureSignals). Unity: the POI Editor's Guide
   tab draws the GestureLibrary's AzuGesture assets the same way, each with its preview action. */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var s7=innerOf(d,"s7");if(!s7)return d.innerHTML;
  s7.insertAdjacentHTML("beforeend",fo("gt:gestures",'Gestures <span class="sub">· what the mascot does: look at, lean, point, wave, think; each with its ▶</span>',null,gsRows,2));return d.innerHTML});
/* the foldout's body: the rules in one line, the liveliness' gain, then one foldout a gesture */
function gsRows(){return note("One library for every audience. Placement (look at, lean) plays by itself; Expression is asked by the tour and Ask today (a step's Gesture row and a tip come next). The director plays each one: one moving thing at a time, nothing while the visitor reads but Placement and pointing, its budget and cooldown, and any touch on the phone cancels it.")+
  row("Calm's gain",'<span class="uses">size</span> '+pslider("D.guide.gestureGain.size",0.3,1,0.05)+' <span class="uses">how often</span> '+pslider("D.guide.gestureGain.often",0.25,1,0.05),
    "When the mascot is Calm for an audience (1.1's The mascot, or 7.1 › Manner › Liveliness): its look-at and lean turn by this share of the Lively angles, and an Expression gesture plays this share as often (fewer a place, a longer cooldown). Lively plays each gesture as it is. Unity: GuideConfig.gestureGain.")+
  D.guide.gestures.map(gsGesture).join("")}
/* one gesture's foldout: its collapsed line (name, family, what it does, ▶, and a mark for each thing that does not play now, its
   sentence on hover and inside) and its rows */
function gsGesture(g,i){var fam=gestureFamily(g.family),sig=gestureSignals(g.id),p="D.guide.gestures."+i;
  var title=esc(g.name)+' <span class="sub">· '+esc(fam.name)+" · "+esc(g.o.does==="pose"?"a pose from code":"the "+g.o.clip+" clip")+'</span>';
  var play=gsPlayBtn(g);
  var marks=sig.map(function(s){return badge("warn",esc(s.k),'data-gssig="'+esc(g.id)+'" title="'+esc(s.t)+'"')}).join("");
  return fo("gs:"+g.id,title,null,function(){return gsBody(g,i,p,sig)},3,null,marks+play)}
/* the ▸ that plays a gesture on the guide's mascot (through the director, the demo flag) */
function gsPlayBtn(g){return'<span class="atin"><button class="atplay" type="button" data-gsplay="'+esc(g.id)+'" title="Play it on the guide\'s mascot" aria-label="Play '+esc(g.name)+' on the guide\'s mascot">&#9656;</button></span>'}
/* a read-only row of a gesture, with its own ▸ */
function gsRo(g,label,value,h){return row(label,'<div class="gsro"><span class="ro">'+esc(value)+'</span>'+gsPlayBtn(g)+'</div>',h)}
/* the rows: the signals first (passive), then what it does, its forms, its budget, its Unity key, its uses */
function gsBody(g,i,p,sig){var b=g.budget,out=sig.map(function(s){return note(esc(s.t),"warn")}).join("");
  out+=gsRo(g,"What it does",g.what,"What the gesture is and who places it: "+gestureFamily(g.family).who+".");
  var last=G.gs.log.filter(function(e){return e.id===g.id}).pop();
  out+=gsRo(g,"Last decision",last?({play:"played",skip:"skipped",end:"ended",cancel:"cancelled"})[last.act]+(last.why?": "+last.why:"")+(last.demo?" (the ▶)":"")+" · "+Math.round((performance.now()-last.at)/1000)+" s ago":"none yet in this visit","The director's last decision on it (mascot/director.js: one event a decision), as the Editor was drawn.");
  if(g.o.does==="pose"){if(g.o.bone==="head")out+=row("Turn left or right (°)",pslider(p+".o.yaw_deg",0,45,1),"The most the head turns toward its target, each side (the target's angle is clamped to it). Lively's value; Calm's gain scales it.")+row("Turn up or down (°)",pslider(p+".o.pitch_deg",0,30,1),"The most the head tilts up or down toward its target.");
    else out+=row("Lean (°)",pslider(p+".o.lean_deg",0,20,1),"The most the body leans toward the head's target (half the head's turn, clamped to this).");
    out+=row("Eases in (s)",pslider(p+".o.ease_s",0.05,0.6,0.01),"How long the turn takes to settle on a new target (an exponential ease: about two thirds of the way in this time).")}
  else{out+=gsRo(g,"Clip",g.o.clip,"The 3D model's clip it plays (each model has the seven clips; the drawn tiles show their own state).");
    out+=g.o.dur_s?row("Duration (s)",pslider(p+".o.dur_s",0.5,5,0.1),"How long it plays, then it ends by itself."):gsRo(g,"Duration","held while its cause lasts","It plays while what asks for it lasts: the part told, the answer coming.")}
  out+=gsRo(g,"Travel · scale · sound · haptic","none · 1 · none · none","Today's gestures stay in place at their size, silent: the hop over, the edge lean, the knock and its haptic come with their rounds (P8.1-P8.3); a scale is at most 1.25.");
  out+=g.calm==="same"?gsRo(g,"Under Calm","as it is","At the motion level Calm (no loop the visitor did not start) it plays as it is."):
    (g.o.bone==="head"?row("Under Calm: turn (°)",pslider(p+".calm.yaw_deg",0,45,1),"At the motion level Calm the head turns at most this far each side.")+row("Under Calm: tilt (°)",pslider(p+".calm.pitch_deg",0,30,1),"At the motion level Calm the head tilts at most this far."):
      row("Under Calm: lean (°)",pslider(p+".calm.lean_deg",0,20,1),"At the motion level Calm the body leans at most this far."));
  out+=gsRo(g,"Under Reduce Motion",g.still,"Its still form: a pose, never travel nor scale (the mascot kind's Reduced cell, services/motion.js).");
  if(g.family==="placement")out+=gsRo(g,"Budget","no limit · no cooldown · plays while the visitor reads","Placement is the layer under every gesture: it costs no room and never waits.");
  else out+=row("Most a place",pslider(p+".budget.place",0,5,1),"How many times it plays at one place (the open point, else the wall) in a visit; 0 = no limit. Calm's gain lowers it.")+
    row("Cooldown (s)",pslider(p+".budget.cooldown_s",0,60,1),"The least time between two plays. Calm's gain lengthens it.")+
    gsRo(g,"While the visitor reads",b.reading?"plays":"waits",b.reading?"Pointing at what is told helps the reading, so it plays.":"Nothing moves while the visitor reads but Placement and pointing (a fixed rule: motion competes with the words).");
  out+=gsRo(g,"Unity",[g.unity.trigger?"Animator trigger "+g.unity.trigger:"",g.unity.ik,"layer "+g.unity.layer].filter(Boolean).join(" · "),"Where it lives in Unity: a gesture asset of the library; a clip is an Animator trigger on the gestures' override layer (an upper-body mask), a pose a LateUpdate rotation or an Animation Rigging constraint on the additive layer.");
  out+=row("Asked by",'<div class="gsro"><div>'+effectUsesOf(g.id).map(function(u){var n=edNode(u.node);return'<span class="uses">'+esc(u.where)+'</span> <button class="ubtn sm" type="button" data-gonode="'+esc(u.node)+'">Go to '+esc(n?n.id+" "+n.title:u.node)+' &#8250;</button>'}).join("<br>")+'</div>'+gsPlayBtn(g)+'</div>',"The parts that ask the director for it (the ▸ plays it).");
  return out}
/* what a gesture does not do now and why (the passive signals: read from the state, no click): [{k: its mark, t: its sentence}]; []
   when it plays as it is */
function gestureSignals(id){var k=["Mascot Off","Reduce Motion: still","Calm: smaller","Calm audience","no bones","no clip","no bone","visitor reads"];var g=gestureOf(id),out=[],m=motionNow(),life=guideLife(),b=gestureBudgetFor(g,gestureGainFor(life)),src=pv("D.guide.azuStyle"),srcName=src==="light"?"Tile of light":"2.5D tile";
  if(guideSetting("mascot")===false)out.push("Mascot Off: no gesture plays.");
  if(m.reduce)out.push("Under Reduce Motion ("+m.why+"): "+g.still+".");
  else if(m.calm&&g.calm!=="same")out.push("Under Calm: "+looksForm(g.calm)+".");
  if(life!=="lively")out.push("The mascot is Calm for this audience: "+(g.o.does==="pose"?"its angles × "+D.guide.gestureGain.size:"rarer")+(b.place||b.cooldown_s?"; at most "+(b.place||"any number")+" a place, every "+Math.round(b.cooldown_s)+" s":"")+".");
  if(src!=="glb"){if(g.o.does==="pose")out.push("The "+srcName+" has no bones: "+(g.id==="look"?"no look-at.":"no lean of its own (its picture keeps its 2D lean beside a tip's target)."));
    else if(g.id!=="point")out.push("The "+srcName+" has no "+g.o.clip+" clip: it shows its own state.")}
  else if(g.o.does==="pose"){var bn=az3dBonesNow();if(bn&&!bn[g.o.bone])out.push("The model has no "+g.o.bone+" bone: no "+(g.id==="look"?"look-at":"lean")+".")}
  if(!b.reading){var r=visitorReads();if(r.on)out.push("Not now: the visitor reads ("+r.why+").")}
  return out.map(function(t){var m=/^Mascot Off/.test(t)?0:/^Under Reduce Motion/.test(t)?1:/^Under Calm/.test(t)?2:/^The mascot is Calm/.test(t)?3:/has no bones/.test(t)?4:/ clip:/.test(t)?5:/^The model has no/.test(t)?6:7;return{k:k[m],t:t}})}
/* the ▶: the guide's Azu (the tour opened and paused, as Play a clip does), then the gesture through the director with the demo flag; a
   pose looks at a point beside the figure (left and up) for 2.5 s */
function gsDemo(id){if(!G.on){goScreen("main");if(ui.stop==="closed")sheetTo("half");renderPhone(false);startTour();pauseTour()}var g=gestureOf(id);
  if(g.family==="placement"){var m=ph.querySelector(".mascot"),r=m?gdPR(m):{l:200,t:400};G.gs.demo={x:r.l-120,y:r.t-60,at:performance.now(),ms:2500}}
  return gesturePlay(id,{demo:true,why:"the Editor's ▶"})}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-gsplay]");if(!t)return;e.preventDefault();e.stopPropagation();gsDemo(t.dataset.gsplay)},true);
/* each row's demo: the gesture played on the guide's Azu (the gain's: the look) */
rowDemos(function(key){var m=/^D\.guide\.gestures\.(\d+)\./.exec(key),g=m?D.guide.gestures[+m[1]]:/^D\.guide\.gestureGain\./.test(key)?gestureOf("look"):null;
  if(g)return{tour:"g1",act:function(){pauseTour();gsDemo(g.id)},ring:".mascot"}});
/* the self-test: a gesture's knobs change how Azu moves, not the still phone it compares */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.gesture|"));
