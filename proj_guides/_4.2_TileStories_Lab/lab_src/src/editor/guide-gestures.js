/* The Guide tab › 7.1 The mascot › Gestures (P8.0, _3.9 §4 and §6): the gesture library (mascot/gestures.js, D.guide.gestures) edited in
   place, one foldout a gesture (its collapsed line is the table: its name, its family, what it does, a ▶ and what does not play now). Open:
   what it does and its knobs, its Calm and Reduce Motion forms, its budget, its Unity key, its uses; the liveliness' gain once above them.
   Each ▶ plays the gesture on the guide's Azu through the director (mascot/director.js) with the demo flag, which lifts only the budget
   and the reading rule. Under each gesture, with no click, what does not play now and why (gestureSignals). Unity: the POI Editor's Guide
   tab draws the GestureLibrary's AzuGesture assets the same way, each with its preview action. */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var s7=innerOf(d,"s7");if(!s7)return d.innerHTML;
  s7.insertAdjacentHTML("beforeend",fo("gt:gestures",'Gestures <span class="sub">· what the mascot does: look at, lean, lean on the edge, sit, hop over, point, wave, think, celebrate, shrug, whisper, remind, come closer, knock, the idle variety; each with its ▶</span>',null,gsRows,2));return d.innerHTML});
/* the foldout's body: the rules in one line, the liveliness' gain, then one foldout a gesture */
function gsRows(){return note("One library for every audience. Placement (look at, lean, lean on the edge, sit on a block's edge, hop over) is chosen by the placers, never by the author; each ▶ takes the guide's mascot to a case where it is chosen; Expression is placed by the author (a step's Gesture row in Places › Guide script, a tip's gesture in The mascot speaks up, a Secret line), asked by the tour and Ask, and by the visitor's own action (celebrate a right answer or a find, shrug at an answer not found). The director plays each one: one moving thing at a time, nothing while the visitor reads but Placement and pointing, its budget and cooldown, and any touch on the phone cancels it.")+
  row("When the mascot is Calm (liveliness)",'<span class="uses">size</span> '+pslider("D.guide.gestureGain.size",0.3,1,0.05)+' <span class="uses">how often</span> '+pslider("D.guide.gestureGain.often",0.25,1,0.05),
    "The mascot's liveliness, not the motion level: when the mascot is Calm for an audience (1.1's The mascot, or 7.1 › Manner › Liveliness), its look-at and lean turn by this share of the Lively angles (applied once: the turn and its clamps together), and an Expression gesture plays this share as often (fewer a place, a longer cooldown). Lively plays each gesture as it is. Unity: GuideConfig.gestureGain.")+
  row("While an Expression gesture plays: grows to",'<span class="uses">scale</span> '+pslider("D.guide.gestureGrow.scale",1,1.25,0.01)+' <span class="uses">when Calm</span> '+pslider("D.guide.gestureGrow.calm",1,1.25,0.01)+expMarksHtml(expGrowMarks()),
    "While an Expression gesture plays (wave, think, celebrate, shrug, whisper; not the tour's point, which lasts the whole step) the mascot grows to this size (1.25: 64 to 80 px) over the gesture's start and back after its end, eased, about its feet so it stays in its place. When Calm (the motion level Calm, or the mascot Calm for the audience): the second value. Never under Reduce Motion. Where the grown figure would cover words (the card's, a bubble's, a marker's name) it does not grow; with the guide's panel at Full the gesture plays on the panel's small mascot instead, at its own size. Unity: GuideConfig.expressionGrow, the figure's RawImage scale about its feet.")+
  row("Idle variety",pseg("D.guide.idleOn",["true","false"],["On","Off"]),"For the scope bar's audience (Fun On, Expert Off): now and then, rarely, the mascot shifts its weight or looks around (the Idle family below). Never while the visitor reads or the voice plays, never in a place's first "+IDLE.first_s+" s, at least "+IDLE.gap_s+" s apart, each at most its budget a place; none when the mascot is Calm, at the motion level Calm or under Reduce Motion. Unity: GuideConfig.idleVariety per audience.")+
  D.guide.gestures.map(gsGesture).join("")}
/* one gesture's foldout: its collapsed line (name, family, what it does, ▶, and a mark for each thing that does not play now, its
   sentence on hover and inside) and its rows */
function gsGesture(g,i){var fam=gestureFamily(g.family),sig=gestureSignals(g.id),p="D.guide.gestures."+i;
  var title=esc(g.name)+' <span class="sub">· '+esc(fam.name)+" · "+esc(GS_CASE[g.id]?GS_CASE[g.id].short:g.o.does==="pose"?"a pose from code":"the "+g.o.clip+" clip")+'</span>';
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
  if(GS_KNOBS[g.id]){out+=gsRo(g,"Where its ▶ shows it",GS_CASE[g.id].where,"The case the ▶ takes the guide's mascot to: there the placers choose this gesture by its cost, as they would for a visitor.");
    GS_KNOBS[g.id].forEach(function(k){out+=k[1]==="seg"?row(k[2],pseg(p+".o."+k[0],k[3],k[4]),k[5]):row(k[1],pslider(p+".o."+k[0],k[2],k[3],k[4]),k[5])})}
  else if(GS_MORE[g.id])GS_MORE[g.id].forEach(function(k){out+=row(k[1],pslider(p+".o."+k[0],k[2],k[3],k[4]),k[5])});
  else if(g.o.does==="pose"){if(g.o.bone==="head")out+=row("Turn left or right (°)",pslider(p+".o.yaw_deg",0,45,1),"The most the head turns toward its target, each side (the target's angle is clamped to it). Lively's value; When the mascot is Calm (liveliness) scales it.")+row("Turn up or down (°)",pslider(p+".o.pitch_deg",0,30,1),"The most the head tilts up or down toward its target.");
    else out+=row("Lean (°)",pslider(p+".o.lean_deg",0,20,1),"The most the body leans toward the head's target (half the head's turn, clamped to this).");
    out+=row("Eases in (s)",pslider(p+".o.ease_s",0.05,0.6,0.01),"How long the turn takes to settle on a new target (an exponential ease: about two thirds of the way in this time).")}
  else{out+=gsRo(g,"Clip",g.o.clip,"The 3D model's clip it plays (each model has the seven clips).");
    out+=g.o.dur_s?row("Duration (s)",pslider(p+".o.dur_s",0.5,5,0.1),"How long it plays, then it ends by itself."):gsRo(g,"Duration","held while its cause lasts","It plays while what asks for it lasts: the part told, the answer coming.")}
  out+=gsRo(g,"Travel · scale · sound · haptic",(g.o.travel||"none")+" · "+g.o.scale+" · "+(g.o.sound||"none")+" · "+(g.o.haptic?"App › Sound and haptics › "+((byId(D.card.fb.events,g.o.haptic)||{}).ev||g.o.haptic):"none"),"Its travel (none, the edge, the sit, the hop over), its size (a scale is at most 1.25: Come closer's and the knock's growth toward the glass), its sound (the Lab has no knock sound: none) and its haptic (a feedback event of App › Sound and haptics).");
  out+=GS_MORE[g.id]&&g.calm&&typeof g.calm==="object"?Object.keys(g.calm).map(function(k){var d=GS_MORE[g.id].filter(function(x){return x[0]===k})[0];return d?row("At the motion level Calm: "+d[1].toLowerCase(),pslider(p+".calm."+k,d[2],d[3],d[4]),"At the motion level Calm it plays smaller: "+d[5]):g.o.does==="clip"&&k==="weight"?row("At the motion level Calm: how much of the clip",pslider(p+".calm.weight",0.2,1,0.05),"At the motion level Calm the clip plays this share of its motion."):""}).join(""):
    g.calm==="same"?gsRo(g,"At the motion level Calm","as it is","At the motion level Calm (no loop the visitor did not start; the visitor's motion, not the mascot's liveliness) it plays as it is."):
    g.o.does==="clip"?row("At the motion level Calm: how much of the clip",pslider(p+".calm.weight",0.2,1,0.05),"At the motion level Calm the clip plays this share of its motion over the rest pose (1 = whole): a smaller celebration, a lower hop. When the mascot is Calm (liveliness) scales it again."):
    GS_KNOBS[g.id]?Object.keys(g.calm).map(function(k){var d=GS_KNOBS[g.id].filter(function(x){return x[0]===k})[0];return row("At the motion level Calm: "+d[1].toLowerCase(),pslider(p+".calm."+k,d[2],d[3],d[4]),"At the motion level Calm it plays smaller: "+d[5])}).join(""):
    (g.o.bone==="head"?row("At the motion level Calm: turn (°)",pslider(p+".calm.yaw_deg",0,45,1),"At the motion level Calm the head turns at most this far each side.")+row("At the motion level Calm: tilt (°)",pslider(p+".calm.pitch_deg",0,30,1),"At the motion level Calm the head tilts at most this far."):
      row("At the motion level Calm: lean (°)",pslider(p+".calm.lean_deg",0,20,1),"At the motion level Calm the body leans at most this far."));
  out+=gsRo(g,"Under Reduce Motion",g.still,"Its still form: a pose, never travel nor scale (the mascot kind's Reduced cell, services/motion.js).");
  if(g.family==="placement")out+=gsRo(g,"Budget","no limit · no cooldown · plays while the visitor reads","Placement is the layer under every gesture: it costs no room and never waits.");
  else out+=row("Most a place",pslider(p+".budget.place",0,5,1),"How many times it plays at one place (the open point, else the wall) in a visit; 0 = no limit. When the mascot is Calm (liveliness) lowers it.")+
    row("Cooldown (s)",pslider(p+".budget.cooldown_s",0,60,1),"The least time between two plays. When the mascot is Calm (liveliness) lengthens it.")+
    gsRo(g,"While the visitor reads",b.reading?"plays":"waits",b.reading?"Pointing at what is told helps the reading, so it plays.":"Nothing moves while the visitor reads but Placement and pointing (a fixed rule: motion competes with the words).");
  out+=gsRo(g,"Unity",[g.unity.trigger?"Animator trigger "+g.unity.trigger:"",g.unity.ik,"layer "+g.unity.layer].filter(Boolean).join(" · "),"Where it lives in Unity: a gesture asset of the library; a clip is an Animator trigger on the gestures' override layer (an upper-body mask), a pose a LateUpdate rotation or an Animation Rigging constraint on the additive layer.");
  out+=row("Asked by",'<div class="gsro"><div>'+effectUsesOf(g.id).map(function(u){var n=edNode(u.node);return'<span class="uses">'+esc(u.where)+'</span> <button class="ubtn sm" type="button" data-gonode="'+esc(u.node)+'">Go to '+esc(n?n.id+" "+n.title:u.node)+' &#8250;</button>'}).join("<br>")+'</div>'+gsPlayBtn(g)+'</div>',"The parts that ask the director for it (the ▸ plays it).");
  return out}
/* what a gesture does not do now and why (the passive signals: read from the state, no click): [{k: its mark, t: its sentence}]; []
   when it plays as it is */
function gestureSignals(id){var k=["Mascot Off","Reduce Motion: still","Motion level Calm","Mascot Calm","no bone","visitor reads","no free edge","edge has words","not this audience"];var g=gestureOf(id),out=[],m=motionNow(),life=guideLife(),b=gestureBudgetFor(g,gestureGainFor(life));
  if(guideSetting("mascot")===false)out.push("Mascot Off: no gesture plays.");
  if(m.reduce)out.push("Under Reduce Motion ("+m.why+"): "+g.still+".");
  else if(m.calm&&g.calm!=="same")out.push("At the motion level Calm: "+looksForm(g.calm)+".");
  if(life!=="lively")out.push("The mascot is Calm (liveliness) for this audience: "+(g.o.does==="pose"?"its angles × "+D.guide.gestureGain.size:"rarer")+(b.place||b.cooldown_s?"; at most "+(b.place||"any number")+" a place, every "+Math.round(b.cooldown_s)+" s":"")+".");
  if(g.o.does==="pose"&&(g.o.bone==="head"||g.o.bone==="body")){var bn=az3dBonesNow();if(bn&&!bn[g.o.bone])out.push("The model has no "+g.o.bone+" bone: no "+(g.id==="look"?"look-at":"lean")+".")}
  if(!b.reading){var r=visitorReads();if(r.on)out.push("Not now: the visitor reads ("+r.why+").")}
  /* the placers' own (P8.1): what they cannot choose now, in the case on the phone (the tour's told block, the tip showing) */
  if(id==="edge"&&!gsEdgeFree())out.push("No free edge now: both edge places would cover the words or the target.");
  if(id==="sit"&&G.on){var st=D.tour.guideSteps[G.i],el=st&&stepEl(st);if(el&&!G.azSit&&!azSitOn(el))out.push("This block's edge has words: no point of its top edge is free, so the placers do not sit there.")}
  /* P8.3: the idle variety and the ladder's rungs, for the scope bar's audience */
  if(g.family==="idle"&&pv("D.guide.idleOn")===false)out.push("Not for this audience: its idle variety is Off (Fun only).");
  if(g.family==="attention"){var u=attnPlan(attnLadder(),{life:life}).filter(function(x){return x.id===id})[0];if(u&&!u.plays)out.push("Not for this audience: "+u.why+" (Asking the visitor).")}
  return out.map(function(t){var m=/^Mascot Off/.test(t)?0:/^Under Reduce Motion/.test(t)?1:/^At the motion level Calm/.test(t)?2:/^The mascot is Calm/.test(t)?3:/^The model has no/.test(t)?4:/^No free edge/.test(t)?6:/^This block's edge/.test(t)?7:/^Not for this audience/.test(t)?8:5;return{k:k[m],t:t}})}
/* is an edge place free in the case on the phone (a tip showing: one of the solver's edge places costs no words and no target; the
   tour: the told block has an edge height free); true when there is no case to judge */
function gsEdgeFree(){if(G.gd&&G.gd.cur&&gdMascot()){var b=ph.querySelector(".gdbub:not(.gd-out)");if(!b)return true;var sv=gdSolve(G.gd.cur,b.offsetWidth,b.offsetHeight);return(sv.all||[]).some(function(x){return/^edge-/.test(x.side)&&x.s<500})}
  if(G.on){var m=ph.querySelector(".mascot"),st=D.tour.guideSteps[G.i],el=st&&stepEl(st);if(m&&el)return!!azuEdgeTry(m,parseFloat(m.style.top)||120,70,ph.offsetHeight-210,el)}return true}
/* the placement gestures' Editor rows (P8.1): [knob, "seg", label, values, words, help] or [knob, label, min, max, step, help]; and the case
   each ▶ takes the guide's mascot to */
var GS_KNOBS={edge:[["root_yaw_deg","Side on (°)",0,80,1,"How far the body turns side on (0 = facing the visitor)."],["tilt_deg","Leans on the edge (°)",0,20,1,"How far the whole figure tips toward the edge, its shoulder on the glass."],
    ["lean_deg","The body (°)",0,15,1,"The spine's lean toward the edge, its back to it."],["face_deg","The face toward the middle (°)",0,45,1,"Where the face looks, from the front toward the screen's middle (the head's look at its target adds to it)."],
    ["in_view","In view (share)",0.4,0.8,0.01,"The share of the figure kept in the phone; the phone hides the rest (its head and face stay in view)."],["ease_s","Eases in (s)",0.05,0.6,0.01,"How long the pose takes to settle."]],
  sit:[["ease_s","Rises in (s)",0.05,0.6,0.01,"How long it takes to rise over the edge."]],
  hop:[["lift_px","Lift over (px)",0,40,1,"How far above what lies between its lowest point passes (the arc always clears it; this is the margin above)."],["crouch","Crouch (share)",0,0.15,0.01,"How low it crouches before the take-off and on the landing, a share of its height (never a scale)."],
    ["bend_deg","Bend (°)",0,30,1,"How far the body bends forward in the crouch."],["lean_deg","Leans into the hop (°)",0,20,1,"How far the body leans toward where it goes, in the air."],["dur_s","Duration (s)",0.3,1.5,0.05,"The hop's time, the crouch and the landing included."]]};
/* the Attention and Idle records' knobs (P8.3): [knob, label, min, max, step, help] */
var GS_MORE={remind:[["look_s","Looks at the visitor (s)",0.3,2,0.1,"How long the head turns to the visitor before the arm points at the thing again."],["dur_s","Duration (s)",1,4,0.1,"The whole remind: the look, then the point."]],
  closer:[["bend_deg","Toward the glass (°)",0,25,1,"How far the body bends toward the visitor."],["scale","Grows to (scale)",1,1.25,0.01,"How much it grows toward the glass, at most 1.25 (none under Reduce Motion)."],["ease_s","Eases in (s)",0.05,0.8,0.01,"How long it takes to come closer."]],
  knock:[["scale","Grows to (scale)",1,1.25,0.01,"How close it comes to the glass while it knocks, at most 1.25 (none under Reduce Motion)."],["tap1","First knock (share)",0.2,0.6,0.01,"When the first knock lands, a share of the clip: its ripple and the haptic then."],["tap2","Second knock (share)",0.4,0.9,0.01,"When the second knock lands: its ripple."]],
  shift:[["tilt_deg","Tips (°)",0,10,0.5,"How far the figure tips onto one side."],["dur_s","Duration (s)",1,5,0.1,"The shift and the settling back."]],
  around:[["yaw_deg","Looks aside (°)",0,45,1,"How far the head turns to each side."],["dur_s","Duration (s)",1,6,0.1,"Left, right, then back at the visitor."]]};
var GS_CASE={edge:{short:"a place partly past the edge",where:"the wall at the Ribeira Palace's own pan, its Tap here. tip: the Torreão's marker left of the head, the phone's edge right of it, so the bubble's only side is inward from the edge"},
  sit:{short:"a place on the told block's edge",where:"the card at Full, the Quick facts block's top edge: the peek rises at the point of the edge whose figure covers no words (the guide block's words above it kept clear)"},
  hop:{short:"an arc over what lies between",where:"the wall at the Ribeira Palace's own pan, its Tap here. tip: from beside the ✦ over the Ribeira Palace's marker and its name to the edge"}};
/* the ▶: the guide's Azu (the tour opened and paused, as Play a clip does), then the gesture through the director with the demo flag; a
   pose looks at a point beside the figure (left and up) for 2.5 s */
function gsDemo(id){if(GS_CASE[id])return gsDemoCase(id);if(!G.on){goScreen("main");if(ui.stop==="closed")sheetTo("half");renderPhone(false);startTour();pauseTour()}var g=gestureOf(id);
  if(g.family==="placement"){var m=ph.querySelector(".mascot"),r=m?gdPR(m):{l:200,t:400};G.gs.demo={x:r.l-120,y:r.t-60,at:performance.now(),ms:2500}}
  var d=gesturePlay(id,{demo:true,why:"the Editor's ▶"});if(id==="knock"&&d.ok)attnKnockFx(d,function(){return gestureIn("knock")});return d}
/* a placement gesture's ▶: the guide's mascot taken to its case (GS_CASE), where the placers choose it */
function gsDemoCase(id){if(G.on)stopTour();var d=gesturePlay(id,{demo:true,why:"the Editor's ▶"});
  if(id==="sit"){gdStop("test");goScreen("main",{stop:"full"});renderPhone(false);var el=scr.querySelector('[data-ref="b:b_facts"]')||scr.querySelector('[data-ref^="b:"]');
    if(el){scr.scrollTop+=el.getBoundingClientRect().top-scr.getBoundingClientRect().top-260;setTimeout(function(){azPeek(el)},120)}return d}
  setOverlay("ask",false);setOverlay("menu",false);setWall("ribeira");sheetTo("closed");renderPhone(false);var it=gdItemNow("tapmarker");
  if(it){var my=gdDemoBegin();var c=gdDemoShow(it,6000);gdChip(GS_CASE[id].where);gdDemoEnd(my,6300)}return d}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-gsplay]");if(!t)return;e.preventDefault();e.stopPropagation();gsDemo(t.dataset.gsplay)},true);
/* each row's demo: the gesture played on the guide's Azu (the gain's: the look) */
rowDemos(function(key){var m=/^D\.guide\.gestures\.(\d+)\./.exec(key),g=m?D.guide.gestures[+m[1]]:/^D\.guide\.gestureGain\./.test(key)?gestureOf("look"):null;
  if(g&&GS_CASE[g.id])return{act:function(){gsDemo(g.id)},ring:".azpeek|.azfab|.mascot"};
  if(g)return{tour:"g1",act:function(){pauseTour();gsDemo(g.id)},ring:".mascot"}});
/* the self-test: a gesture's knobs change how Azu moves, not the still phone it compares */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.gesture|"));
