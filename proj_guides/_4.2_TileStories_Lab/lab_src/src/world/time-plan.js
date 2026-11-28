/* E3 · the city through time (round P10.9, calls 118 Q8, 173, 174; study _4.5 §4 (E) E3): pure, Node-testable (tests/test14b runs this
   file as the page runs it; tools/effects_check.js runs actsProblems in the build). The earthquake scene gains acts, on the palace's
   region first (Q8), in one WallScene:
   - act 1, c. 1700: the wall as it is (the panel's own date), act 1's line;
   - act 2, the earthquake: the built v1 (world/wall-moments.js scenePlan) at its length, its parts after act 1;
   - act 3, the rebuilding (1758): the Praça do Comércio's arcades rise where the palace stood, a region patch revealed along the tile
     grid; the rebuilding line is said as it begins (Fun: built again, stronger; Expert: the dates and Pombal's plan);
   - act 4, today: today's river front crossfades in over the region (a photo with its credit; its code twin until the photo).
   Each act carries its record and so its label: Reconstruction · AI for an AI repaint, Reconstruction for an engraving recoloured by
   code (or the code's own patch), the photo's credit for today. Quick: acts 1-3 in 40 s, the region only (act 4 has no time at a Quick
   visit; act 3 takes the rest of the 40 s). Calm and Reduce Motion: four stills, one an act (Quick three). Then the time slider, the
   kind's control (6.3's rule: a continuous control is code): c. 1700 → the quake → the rebuilding → today, continuous.
   Unity PROPOSED: WallSceneActs (the acts on the WallSceneDefinition), ActsRule and TimeSliderRule (plain C#, EditMode-tested: this file);
   the acts' patches region quads on the WallScene Timeline (a grid-reveal Shader Graph, a crossfade track), the slider a UI Toolkit Slider. */

/* the fixed rules: Quick's three acts in 40 s; the slider's stops in order; the slider's quiet time before the tour goes on by itself */
var ACT_RULES={quick_s:40,quick_acts:["c1700","quake","rebuild"],stops:["c1700","quake","rebuild","today"],slider_idle_s:25,reveal:0.6,cross_s:2.5};
/* the scene's acts (Places › The wall › On the wall › the scene's Acts): each its seconds per visit length (the quake: the scene's own),
   its shortest, its line, its still's key (stillKey: Calm and Reduce Motion), its slider stop's word, whether it plays on the region, its record (the
   label and How we know), its file (media: a picture record, H7's drafts; none: the code twin) and its forms in words */
(D.wall.scenes||[]).filter(function(s){return s.id==="quake1755"}).forEach(function(sc){sc.actsOn=true;
  sc.acts=[{key:"c1700",name:T("c. 1700 · the wall as it is","c. 1700 · a parede como é"),stop:"ws_stop_1700",at:{quick:4,classic:6,deep:8},min_s:3,line:"ws_act_1700",stillKey:"before",record:"",
      full:"the wall as it is, the panel's own date at the top and act 1's line",fun:"the same, Fun's line",calm:"still 1: the wall c. 1700",reduced:"still 1",still:"the wall as it is"},
    {key:"quake",name:T("The earthquake · 1755","O terramoto · 1755"),stop:"ws_stop_1755",quake:true,stillKey:"cracks",record:"scene_quake1755",
      full:"the earthquake's parts at their own seconds (its rows above)",fun:"Fun's gentle version",calm:"still 2: the cracks and the fall",reduced:"still 2",still:"the cracks and the fall"},
    {key:"rebuild",name:T("The rebuilding · 1758","A reconstrução · 1758"),stop:"ws_stop_1758",at:{quick:16,classic:16,deep:20},min_s:8,region:true,line:"ws_quake_rebuild",stillKey:"arcades",record:"scene_rebuild1758",media:"media:h7_act3_ai_take1",twin:"arcades",
      full:"the Praça do Comércio's arcades rise where the palace stood, tile by tile along the grid (its code twin a tinted repaint; a picture record, an engraving recoloured or an AI repaint, in its place)",fun:"the same, Fun's line: built again, stronger",calm:"still 3: the arcades standing",reduced:"still 3",still:"the arcades standing"},
    {key:"today",name:T("Today","Hoje"),stop:"ws_stop_today",at:{classic:12,deep:16},min_s:8,region:true,line:"ws_act_today",stillKey:"today",record:"scene_today",media:"media:h7_act4_today",twin:"today",
      full:"today's river front crossfades in over the region (a photo with its credit; its code twin the square's colours today)",fun:"the same, Fun's line",calm:"still 4: today",reduced:"still 4",still:"today's river front"}]});
var ACT_FORMS=["full","fun","calm","reduced","still"];
/* an act by its key */
function actOf(sc,key){return(sc&&sc.acts||[]).filter(function(a){return a.key===key})[0]||null}
/* the scene with its acts for a visitor (ActsRule): qp the earthquake's own plan (scenePlan); ctx as scenePlan's. Returns a new plan:
   the quake's parts, sounds and quiet shifted after act 1, acts [{key, t0, t1, region, line, record}], dropped acts {key, why}, the
   rebuilding's second (rebuild_s), its length, and Calm's and Reduce Motion's stills (one an act) */
function actsPlan(sc,qp,ctx){if(!sc||!sc.acts||!sc.acts.length||sc.actsOn===false)return qp;var p=JSON.parse(JSON.stringify(qp)),lk=ctx.len==="quick"||ctx.len==="deep"?ctx.len:"classic",acts=[],dropped=[],t=0;
  sc.acts.forEach(function(a){if(lk==="quick"&&ACT_RULES.quick_acts.indexOf(a.key)<0){dropped.push({key:a.key,why:"a Quick visit plays acts 1-3 only"});return}
    var d=a.quake?qp.len_s:+(a.at||{})[lk];if(!a.quake&&!(d>0)){dropped.push({key:a.key,why:"no time at a "+lk+" visit"});return}
    // Quick: act 3 takes what is left of the 40 s (never under its shortest)
    if(lk==="quick"&&a.key==="rebuild")d=Math.max(+a.min_s||0,ACT_RULES.quick_s-t);
    acts.push({key:a.key,t0:Math.round(t*10)/10,t1:Math.round((t+d)*10)/10,region:!!a.region,line:a.line||"",record:a.record||"",quake:!!a.quake});t+=d});
  var q=acts.filter(function(a){return a.quake})[0],off=q?q.t0:0;
  p.parts.forEach(function(x){x.t0+=off;x.t1+=off});p.quietAt+=off;p.sounds.forEach(function(x){if(x.t>=0)x.t+=off});
  p.acts=acts;p.actsDropped=dropped;p.len_s=Math.round(t*10)/10;p.quake_s=[off,off+qp.len_s];var rb=acts.filter(function(a){return a.key==="rebuild"})[0];p.rebuild_s=rb?rb.t0:p.len_s;
  // Calm and Reduce Motion: one still an act, each for its act's span; the quake's sounds fitted into its still's span
  if(p.form!=="full"){var L=p.len_s;p.stills=acts.map(function(a){var A=actOf(sc,a.key);return{key:A.stillKey,act:a.key,t0:a.t0,t1:a.t1}});var qs=p.stills.filter(function(s){return s.act==="quake"})[0];
    p.sounds=qp.sounds.map(function(x){var y=Object.assign({},x);if(y.t>=0&&qs)y.t=qs.t0+(qp.len_s?x.t/qp.len_s:0)*(qs.t1-qs.t0);return y});p.len_s=L}
  return p}
/* the act playing at t (s): its index in plan.acts, else -1 */
function actAt(plan,t){var k=-1;(plan.acts||[]).forEach(function(a,i){if(t>=a.t0)k=i});return k}
/* an act's progress at t: 0 before it, 1 once its reveal is done (act 3: the first reveal share of its span; act 4: its crossfade) */
function actK(plan,key,t){var a=(plan.acts||[]).filter(function(x){return x.key===key})[0];if(!a)return 0;var span=key==="today"?ACT_RULES.cross_s:(a.t1-a.t0)*ACT_RULES.reveal;return Math.max(0,Math.min(1,(t-a.t0)/Math.max(0.01,span)))}
/* the time slider (TimeSliderRule): v from 0 (c. 1700) to 3 (today), continuous. Returns {a, b (the stops either side), k (b's share)} */
function timeAt(v){var st=ACT_RULES.stops,n=st.length-1,x=Math.max(0,Math.min(n,+v||0)),i=Math.min(n-1,Math.floor(x));return{a:st[i],b:st[i+1],k:Math.round((x-i)*1000)/1000}}
/* the stop nearest v (its index) */
function timeStop(v){return Math.max(0,Math.min(ACT_RULES.stops.length-1,Math.round(+v||0)))}
/* the build's check: each act its forms, its still, its stop's word, a time for Classic and Deep (the quake its own), Quick's three acts
   within 40 s, the acts in the slider's order, a region act's record. Returns the problems, one line each */
function actsProblems(scenes,qlen){var out=[];(scenes||[]).forEach(function(sc){if(!sc.acts)return;var n=(sc.name||sc.id)+" (its acts)";
  if(sc.acts.map(function(a){return a.key}).join()!==ACT_RULES.stops.join())out.push(n+": the acts are not c. 1700, the quake, the rebuilding, today in that order");
  sc.acts.forEach(function(a){ACT_FORMS.forEach(function(f){if(!a[f]||typeof a[f]!=="string")out.push(n+" › "+a.key+": no "+f+" form")});if(!a.stillKey)out.push(n+" › "+a.key+": no still");if(!a.stop)out.push(n+" › "+a.key+": no slider stop");
    if(!a.quake)["classic","deep"].forEach(function(k){if(!(+(a.at||{})[k]>=+a.min_s))out.push(n+" › "+a.key+": no "+k+" time of at least "+a.min_s+" s")});if(a.region&&!a.record)out.push(n+" › "+a.key+": no record (its label)")});
  var a1=actOf(sc,"c1700"),rb=actOf(sc,"rebuild");if(a1&&rb&&qlen!=null&&+a1.at.quick+qlen+(+rb.min_s)>ACT_RULES.quick_s)out.push(n+": Quick's acts 1-3 do not fit "+ACT_RULES.quick_s+" s")});return out}
