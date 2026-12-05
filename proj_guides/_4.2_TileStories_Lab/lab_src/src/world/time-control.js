/* The time control (round B1, calls 178, 181; study _4.8 W1, §5.4; the rules: world/time-plan.js): one control, every host, the
   wall's one clock under the visitor's finger. Extracted from P10.9's slider (world/wall-acts.js):
   - a track over the axis's stops (sequential: equal steps between the ticks), dragged or moved with the arrow keys; it moves the wall's
     time (setTime, by the visitor or the journey) and every reader follows (the acts' patches, the markers, the uses' When);
   - its ticks: on a journey (after the quake's acts) the journey's stops; from the ✦ menu (Through time) the stops this visitor sees, by
     importance (Fun the four of importance 1, words before numbers: Long, long ago, Long ago, The big shake, Today; Expert every stop
     with its date); the ruler uniform, in its normal colours (round B2, call 184 c);
   - the sweep (round B2, call 184 a): a tap on the track, ⌂ and a host's move sweep the years between (world/time-plan.js timeSweep:
     each place's Built or Lost year on its own beat, in time order; Calm slower; Reduce Motion steps); a drag follows the finger;
   - a highlight (call 184 c): an event of the axis as an orange band on the track (--ts-time-highlight) with its name; a tap opens its
     zoom ruler under the global one, joined by a lens (a mini-map and its zoom): the zoom's own stops (the morning of 1 November 1755 and
     the day after), the wall showing the scene's still at each (world/wall-acts.js); Back to the years closes it;
   - ⌂ As painted: the wall's home in one tap (a sweep), the guide's line;
   - Done, or 25 s untouched: it closes and the wall goes home (a journey: its scene ends, as P10.9's slider did);
   - the four looks from the theme's tokens; text L: the ticks as dots and the stop's name large; Calm: it settles on a stop when let
     go; Reduce Motion: it snaps to the stops;
   - the guide's lines: the offer as it opens from the ✦, As painted, the city growing and a lost place (world/time-wall.js says those two).
   Places › The wall › Time is its Editor (the axes and their stops in place, the Automatic proposals, each row's ▶).
   Unity: TimeControlView (UI Toolkit: a Slider with tick elements, a Button for As painted), placed low over the AR view, above the
   action bar; TimeState's one writer. */
["tc_title","tc_home","tc_done","tc_spacing","tc_spacing_aria","tc_era_years","tc_aria","tc_menu_line","tc_offer","tc_home_line","tc_hl_aria","tc_zoom_aria","tc_zoom_back","tc_zoom_line","tc_zoom_watch","tm_crumb_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var TC_RULES={idle_s:25,step:0.1};
/* is the control open (and on which host) */
function tcOpen(){return!!ui.tc}
/* the tick stops of the open control (their ids) and their indices on the Years axis */
function tcTicks(){return ui.tc?ui.tc.stops:[]}
function tcIdx(){var A=axisOf("years");return tcTicks().map(function(id){return stopIndex(A,id)})}
/* the visitor's stops of an axis (axisStops for the phone's audience and visit length) */
function tcVisible(){return axisStops("years",{aud:audienceNow(),len:lengthNow()}).map(function(s){return s.id})}
/* a share of the track (0..1) as the axis's position, and back: the ticks are equal steps, the axis moves evenly between two ticks; with
   Expert's True spacing (80 → 100 %: ui.tc.spacing) the track is the years themselves, first tick to last (1700 and 1758 close, 1147 far) */
function tcTrue(){return!!(ui.tc&&ui.tc.spacing)}
function tcYears(){var A=axisOf("years"),ix=tcIdx();return[timeYear(A,ix[0]||0),timeYear(A,ix[ix.length-1]||0)]}
function tcVOf(f){var ix=tcIdx(),n=ix.length-1;if(n<1)return ix[0]||0;f=Math.max(0,Math.min(1,f));
  if(tcTrue()){var Y=tcYears();return timeVOf("years",Y[0]+f*(Y[1]-Y[0]))}var x=f*n,i=Math.min(n-1,Math.floor(x));return ix[i]+(x-i)*(ix[i+1]-ix[i])}
function tcFracOf(v){var ix=tcIdx(),n=ix.length-1;if(n<1)return 0;if(v<=ix[0])return 0;if(v>=ix[n])return 1;
  if(tcTrue()){var Y=tcYears(),y=timeYear("years",v);return Y[1]>Y[0]?Math.max(0,Math.min(1,(y-Y[0])/(Y[1]-Y[0]))):0}
  for(var i=0;i<n;i++)if(v<=ix[i+1])return(i+(v-ix[i])/Math.max(0.001,ix[i+1]-ix[i]))/n;return 1}
/* a tick's place on the track (its share): equal steps, or by its year (True spacing) */
function tcTickAt(j,n){return tcTrue()?tcFracOf(tcIdx()[j]):j/n}
/* Expert's eras above the track (80 → 100 %, B1's To 100 %; Time, part 2: their own row): the wall's eras (Languages & Terms › eras: a
   span of years each), each where its years fall on the ruler, in a row of its own above the highlights' names (a highlight's name never
   covers an era), tall enough for its words at every text size. Each era reads: its name, or its short form when the name does not fit
   (tcErasFit, measured after the draw), or its initial; a tap (Enter, Space) shows its full title, its years and how long it lasted,
   under the ruler (ui.tc.era). None for Fun */
function tcEras(){if(audTrait("plainTime")||typeof termsOf!=="function")return[];var Y=tcYears(),on=ui.tc&&ui.tc.era;
  return termsOf("era").map(function(e){var lo=Math.max(Y[0],e.from==null?Y[0]:+e.from),hi=Math.min(Y[1],e.to==null?Y[1]:+e.to);if(!(hi>lo))return null;
    var a=tcFracOf(timeVOf("years",lo)),b=tcFracOf(timeVOf("years",hi)),yrs=Math.round(hi-lo),nm=L(e.name),title=tcEraTitle(e,yrs),sh=eraShortOf(e);
    return{from:a,to:b,label:nm,title:title,yrs:yrs,id:e.id,attrs:' data-tc="era" data-era="'+esc(e.id)+'" data-short="'+esc(sh)+'" data-cut="'+esc(eraShort(nm))+'" data-tiny="'+esc(nm.charAt(0)+".")+'" data-form="full" role="button" tabindex="0" aria-label="'+esc(title)+'" aria-pressed="'+(on===e.id)+'"'}}).filter(Boolean)}
/* an era's full title: its name, its years ("until 1495" for an open start) and how long it lasted on the ruler */
function tcEraTitle(e,yrs){return L(e.name)+" · "+(e.from==null?"until ":e.from+"-")+(e.to==null?"":e.to)+" · "+fmt(TXT("tc_era_years"),yrs)}
/* an era's short form (a fixed rule, the dictionary's way): the name cut after its third or fourth letter, ending on a consonant, and a
   full stop ("Medieval" Med., "Philippine" Phil., "Pombaline" Pomb.); a name of five letters or fewer stays whole */
function eraShort(nm){nm=String(nm||"");if(nm.length<=5)return nm;var cut=/[aeiouáéíóúâêôãõà]/i.test(nm.charAt(3))?3:4;return nm.slice(0,cut)+"."}
/* an era's short form for the visitor: the author's own Short name (Languages & Terms › eras › Short name, item 214), else the rule's cut */
function eraShortOf(e){var own=e&&e.short?String(L(e.short)||"").trim():"";return own||eraShort(L(e&&e.name))}
/* each era's words fitted to its bracket after the draw: the name, else its short form (the author's own, else the rule's cut), else the
   rule's cut when the author's is longer, else the initial (data-form says which) */
function tcErasFit(el){el.querySelectorAll('.ts-slider__era[data-era]').forEach(function(r){var m=r.querySelector("em");if(!m)return;var over=function(){return m.scrollWidth>m.clientWidth+0.5};
  if(over()){m.textContent=r.dataset.short;r.dataset.form="short"}if(over()&&r.dataset.cut!==r.dataset.short){m.textContent=r.dataset.cut;r.dataset.form="cut"}if(over()){m.textContent=r.dataset.tiny;r.dataset.form="tiny"}})}
/* (round Time, part 3, G1) the cards the timeline sort landed (ui.tc.lands), each a small card on the track at its year, its order */
function tcLands(T0){return((T0&&T0.lands)||[]).map(function(l){return{at:tcFracOf(timeVOf("years",l.y)),label:l.label,n:l.n}})}
/* an era tapped: its full title under the ruler (again: it closes) */
function tcEraTap(id){var T0=ui.tc;if(!T0)return;T0.lastTouch=performance.now();feedback("tap");T0.era=T0.era===id?null:id;emit("tc.era",T0.era);tcDraw();var k=ph.querySelector('.tc [data-era="'+id+'"]');if(k)k.focus()}
/* the words a tick and the value show: a journey's act its own tick word (P10.9's: c. 1700, 1755, 1758, Today); Fun a stop's own words
   (Long ago), else its name; Expert its date (Today for now) */
function tcStopWord(id,full){var A=axisOf("years"),s=stopOf(A,id),T0=ui.tc;if(!s)return"";if(T0&&T0.scene){var a=actOf(T0.scene.sc,id);if(a)return TXT(a.stop)}
  var fun=audienceNow()==="fun",d=parseDate(s.date),date=d&&d.now?L(s.name):s.date;if(fun)return L(s.fun||s.name);return full?date+(d&&d.now?"":" · "+L(s.name)):date}
/* open it: o {host: "menu" (the ✦'s Through time) | "journey" (after a scene's acts), stops (the ticks' ids; a menu: the visitor's), scene
   (the journey's scene, its end on Done), line (said as it opens: the ✦'s offer)} */
function tcShow(o){o=o||{};if(timeRules().oneControl&&ui.city&&ui.city.on&&typeof mlClose==="function")mlClose();var TS=timeState();ui.tc={host:o.host||"menu",stops:o.stops||tcVisible(),scene:o.scene||null,by:o.host==="journey"?"journey":"visitor",lastTouch:performance.now(),
    slid:{from:TS.years,stops:[timeStop("years",TS.years)],moves:0},said:[],glide:null};
  if(o.scene)o.scene.slid=ui.tc.slid;tcDraw();emit("tc.opened",ui.tc.host);
  if(o.line){ui.tc.said.push(o.line);say(TXT(o.line),function(){},function(){})}
  clearInterval(TCI);TCI=setInterval(function(){var T0=ui.tc;if(!T0){clearInterval(TCI);return}if(T0.glide)return;
    if(performance.now()-T0.lastTouch>TC_RULES.idle_s*1000&&!(T0.scene&&T0.scene.saying)){clearInterval(TCI);tcDone("idle")}},500)}
var TCI=0;
/* close it with no move of the time (its host decides: a scene's end, ⌂) */
// (Time, part 2) the state first, then the zoom, then the element: closing a zoom redraws an open control, so a control still marked
// open while its zoom closed drew a second, orphan panel
function tcHide(){var was=ui.tc;ui.tc=null;clearInterval(TCI);if(was&&was.glide)timeGlideStop();if(timeState().zoom)setZoom(null,0,"home");ph.querySelectorAll(".tc").forEach(function(el){el.remove()});if(was)emit("tc.closed",was.host)}
/* Done, or the quiet time: a journey ends its scene (the scene's end takes the wall home); the ✦'s control glides home and closes */
function tcDone(why){var T0=ui.tc;if(!T0)return;if(T0.scene){if(T0.scene.log)wsLog(T0.scene,why==="idle"?"slider idle":"slider done");sceneEnd("its end");return}
  tcGlide(axisHome("years"),"home",function(){tcHide()})}
/* draw it: ⌂ As painted, the shared Slider over its ticks, Done; placed under the scene's top bar on a journey (clear of the guide's
   ledge and dock), else low over the view, above the main screen's action bar */
function tcDraw(){var T0=ui.tc;if(!T0)return;var el=ph.querySelector(".tc");if(!el){el=document.createElement("div");el.className="tc";ph.appendChild(el)}
  var TS=timeState(),A=axisOf("years"),big=["l","xl"].indexOf(profileNow().text)>=0,fun=audienceNow()==="fun",ids=T0.stops,n=Math.max(1,ids.length-1),f=tcFracOf(TS.years),cur=A.stops[timeStop(A,TS.years)].id,
    at=ids.indexOf(cur),word=tcStopWord(cur,true);
  var hls=tcHls(),Z=TS.zoom?hlOf(TS.zoom.id):null,eras=Z?[]:tcEras();
  el.className="tc tc--"+T0.host+(big?" tc--big":"")+(fun?" tc--fun":"")+(Z?" tc--zoom":"")+(eras.length?" tc--eras":"");el.setAttribute("role","group");el.setAttribute("aria-label",TXT("tc_title"));
  // the stop now (its date and name: the focal point), the track over the ticks (a highlight its band), the zoom ruler when one is open,
  // then the actions: ⌂ As painted, a host's own (the map's offer at Today), Done
  // a tick inside a highlight whose words are the band's own (Fun's "The big shake") leaves them to the band: the name shows once
  var lastAt=-1,ticks=ids.map(function(id,j){var w=big?"":tcStopWord(id,false),h0=hls.filter(function(h){return h.ids.indexOf(id)>=0})[0],at=tcTickAt(j,n),s=stopOf(A,id);
    // true spacing: a tick too close to the last named one keeps its dot (its words in the value when the wall is there)
    if(tcTrue()&&lastAt>=0&&at-lastAt<0.12&&id!==cur)w="";if(w)lastAt=at;return{at:at,label:h0&&tcSameWords(w,h0.label)?"":w,hl:!!h0,icon:fun&&!big&&s&&s.pic?s.pic:""}});
  var eraOn=T0.era&&eras.filter(function(r){return r.id===T0.era})[0];
  var lands=tcLands(T0);
  el.innerHTML=compHtml("slider",{v:f,label:"",valueText:word,ticks:ticks,eras:eras,lands:lands,
      bands:hls.map(function(h){return{from:h.from,to:h.to,label:h.label,attrs:' data-tc="hl" data-hl="'+esc(h.id)+'" role="button" tabindex="0" aria-label="'+esc(fmt(TXT("tc_hl_aria"),h.label))+'"'+(Z&&Z.id===h.id?' aria-pressed="true"':' aria-pressed="false"')}}),
      aria:{min:1,max:ids.length,now:Math.round((f*n+1)*100)/100,text:TXT("tc_aria")+", "+word+(at>=0?", "+(at+1)+" / "+ids.length:"")},attrs:' data-tc="v"'+(tcTrue()?' data-spacing="true"':"")}).replace(/(<i class="ts-slider__band"[^>]*><em>[^<]*)(<\/em>)/g,"$1"+tcZoomIn()+"$2")+
    (Z?tcZoomHtml(Z,TS.zoom.v):"")+(eraOn?'<p class="tc__era" role="status">'+esc(eraOn.title)+'</p>':"")+
    '<div class="tc__acts">'+compHtml("chip",{label:TXT("tc_home"),icon:"home",kind:"suggestion",attrs:' data-tc="home"'+(TS.years===axisHome(A)?' aria-current="true"':"")})+
    (!fun&&!Z&&!big?compHtml("chip",{label:TXT("tc_spacing"),icon:"lines",kind:"filter",attrs:' data-tc="spacing" aria-pressed="'+tcTrue()+'" aria-label="'+esc(TXT("tc_spacing_aria"))+'"'}):"")+
    pipe("tc.acts","",T0)+compHtml("chip",{label:TXT("tc_done"),kind:"suggestion",attrs:' data-tc="done"'})+'</div>';
  if(Z)tcLens(el,Z.id);if(eras.length)tcErasFit(el);
  // Fun: the guide holds the ruler's thumb, a lever it pulls through time (the mascot's still on the thumb; Mascot Off: the thumb alone)
  var th=fun&&!Z&&typeof gbAzu==="function"&&gbAzu()&&typeof mascotStill==="function"?el.querySelector('[data-tc="v"] .ts-slider__thumb'):null;if(th){th.classList.add("tc__lever");th.insertAdjacentHTML("beforeend",'<span class="tc__guide">'+mascotStill()+'</span>')}
  // a journey: under the scene's top bar (clear of the guide's ledge and the dock); the ✦'s: low, above the guide and the action bar
  if(T0.host==="journey"){el.style.bottom="";el.style.top=(worldBand().y0+48)+"px"}else{
    /* round V4: a bar that stands as a rail (a landscape phone) bounds the control at its side, not from below (its top is the screen's: the
       control sat above the screen, unseen, and hid every name on the wall); the guide's button inside the rail is the rail's */
    var bar=ph.querySelector(".mainc .mn-bar"),rail=bar&&bar.getClientRects().length&&bar.offsetHeight>bar.offsetWidth?bar.offsetLeft:null,
      pr=ph.getBoundingClientRect(),k=pr.width/ph.offsetWidth||1,
      lo=[".gbtn-wrap",".mainc .mn-bar"].map(function(q){var x=ph.querySelector(q),r=x&&x.getClientRects().length?x.getBoundingClientRect():null;return r&&!(rail!=null&&(r.left-pr.left)/k>=rail-1)?(r.top-pr.top)/k:ph.offsetHeight}),b=ph.offsetHeight-Math.min.apply(null,lo)+8;
    el.style.top="";el.style.bottom=b+"px";el.style.right=rail!=null?(ph.offsetWidth-rail+8)+"px":""}}
/* the visitor moves it (a drag, a key): the wall's time follows; Reduce Motion snaps to the nearest tick at once */
function tcSet(f,why){var T0=ui.tc;if(!T0)return;if(T0.glide){timeGlideStop();T0.glide=null}var ix=tcIdx(),n=ix.length-1;
  if(motionOf("travel")!=="play"&&n>0)f=Math.round(f*n)/n;var v=Math.round(tcVOf(f)*100)/100;T0.lastTouch=performance.now();T0.slid.moves++;
  setTime("years",v,T0.by);var i=timeStop("years",v);if(T0.slid.stops[T0.slid.stops.length-1]!==i)T0.slid.stops.push(i);T0.slid.min=Math.min(T0.slid.min==null?99:T0.slid.min,v)}
/* let go: Calm settles on the nearest tick (a glide), Reduce Motion is already there */
function tcRelease(){var T0=ui.tc;if(!T0||!motionCalm())return;var ix=tcIdx(),n=ix.length-1,f=tcFracOf(timeState().years);tcGlide(ix[Math.round(f*n)],T0.by)}
/* the sweep (call 184 a) of the wall's Years axis to v (by), the one runner every host uses (the control's tap and ⌂, the map's Today's
   city, a tour step later): world/time-plan.js timeSweep paces it (each place's year on its own beat; Calm slower; Reduce Motion holds
   each beat, a cut). then() at its end. G.timeGlide is the sweep running (its plan for the tests and the console) */
function timeGlide(v,by,then){var TS=timeState(),from=TS.years,sw=timeSweep("years",from,v,{places:D.wall.pois,calm:motionCalm(),reduce:motionOf("transition")!=="play"}),t0=performance.now();
  timeGlideStop();if(!sw.dur_s){setTime("years",v,by);if(then)then();return}
  var run=G.timeGlide={sw:sw,to:v,by:by,raf:0},step=function(now){if(G.timeGlide!==run)return;var t=(now-t0)/1000;
    if(t<sw.dur_s){setTime("years",Math.round(sweepAt(sw,t)*1000)/1000,by);run.raf=requestAnimationFrame(step)}else{G.timeGlide=null;
      // the sweep's end is always heard (P10.13, the seam with the map's offer at Today): when the last frame already reached v, setTime
      // changes nothing and says nothing, so the readers that wait for the sweep to end (the offer, the control's chips) get it here
      if(!setTime("years",v,by)){var x=timeState().years;emit("timeChanged",{axis:"years",v:x,was:x,by:by,settled:true})}if(then)then()}};
  run.raf=requestAnimationFrame(step)}
/* a sweep stopped where it is (a drag takes over, the control closes) */
function timeGlideStop(){var g=G.timeGlide;if(g){cancelAnimationFrame(g.raf);G.timeGlide=null}}
/* the control's glide: the shared sweep, the control marked busy while it runs */
function tcGlide(v,by,then){var T0=ui.tc;if(T0)T0.glide=true;timeGlide(v,by,function(){if(ui.tc){ui.tc.glide=null;tcDraw()}if(then)then()})}
/* a tap on the track (no drag): the sweep to the point tapped (Calm and Reduce Motion: to the nearest tick), the visitor's */
function tcTap(f){var T0=ui.tc;if(!T0)return;var ix=tcIdx(),n=ix.length-1;f=Math.max(0,Math.min(1,f));if((motionOf("travel")!=="play"||motionCalm())&&n>0)f=Math.round(f*n)/n;var v=Math.round(tcVOf(f)*100)/100;
  T0.lastTouch=performance.now();T0.slid.moves++;feedback("tap");tcGlide(v,T0.by,function(){var T1=ui.tc;if(!T1)return;var i=timeStop("years",v);if(T1.slid.stops[T1.slid.stops.length-1]!==i)T1.slid.stops.push(i);T1.slid.min=Math.min(T1.slid.min==null?99:T1.slid.min,v)})}
/* ⌂ As painted: home, and the guide's line */
function tcHome(){var T0=ui.tc;if(!T0)return;T0.lastTouch=performance.now();feedback("tap");tcGlide(axisHome("years"),"home");if(T0.said.indexOf("tc_home_line")<0||T0.scene){T0.said.push("tc_home_line");say(TXT("tc_home_line"),function(){},function(){})}}
/* every reader follows the clock: the control's value, the scene's top bar, the wall */
on("timeChanged",function(c){var TS=timeState(),Z=TS.zoom?hlOf(TS.zoom.id):null;
  // a zoom belongs to its highlight's span: the years leaving it close the zoom (a drag away, ⌂)
  if(Z&&c&&c.axis==="years"){var sp=hlSpanV("years",Z);if(TS.years<sp.v0-0.05||TS.years>sp.v1+0.05)setZoom(null,0,c.by||"visitor")}
  if(ui.tc)tcDraw();if(G.scene&&G.scene.phase==="slider")wsTop(true);worldKick()});
/* the track follows the pointer from its press (Unity: the Slider's PointerMove), its keys; ⌂ and Done */
ph.addEventListener("pointerdown",function(e){if(!ui.tc||!e.target.closest)return;var hb=e.target.closest('.tc [data-tc="hl"]');if(hb){e.preventDefault();e.stopPropagation();tcHlOpen(hb.dataset.hl);return}
  var er=e.target.closest('.tc [data-tc="era"]');if(er){e.preventDefault();e.stopPropagation();tcEraTap(er.dataset.era);return}
  var z=e.target.closest('.tc [data-tc="z"]');if(z){e.preventDefault();e.stopPropagation();var zf=function(x){var r=z.getBoundingClientRect();return(x-r.left)/r.width};tcZoomSet(zf(e.clientX));
    var zm=function(ev){tcZoomSet(zf(ev.clientX))},zu=function(){document.removeEventListener("pointermove",zm);document.removeEventListener("pointerup",zu);tcZoomRelease()};document.addEventListener("pointermove",zm);document.addEventListener("pointerup",zu);return}
  var t=e.target.closest('[data-tc="v"]');if(!t)return;e.preventDefault();e.stopPropagation();
  // a tap sweeps to the point tapped; a drag (past the tap slop) follows the finger
  var x0=e.clientX,drag=false,fr=function(x){var r=ph.querySelector('.tc [data-tc="v"]').getBoundingClientRect();return(x-r.left)/r.width};
  var mv=function(ev){if(!drag&&!tapMoved(ev.clientX-x0,0))return;drag=true;tcSet(fr(ev.clientX),"drag")},
    up=function(ev){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up);if(drag)tcRelease();else tcTap(fr(ev.clientX))};
  document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);
ph.addEventListener("keydown",function(e){var hb=e.target.closest&&e.target.closest('.tc [data-tc="hl"]');if(hb&&ui.tc&&(e.key==="Enter"||e.key===" ")){e.preventDefault();e.stopPropagation();tcHlOpen(hb.dataset.hl);return}
  var er=e.target.closest&&e.target.closest('.tc [data-tc="era"]');if(er&&ui.tc&&(e.key==="Enter"||e.key===" ")){e.preventDefault();e.stopPropagation();tcEraTap(er.dataset.era);return}
  var z=e.target.closest&&e.target.closest('.tc [data-tc="z"]');if(z&&ui.tc){var zd={ArrowLeft:-1,ArrowDown:-1,ArrowRight:1,ArrowUp:1}[e.key];if(zd==null)return;e.preventDefault();e.stopPropagation();var Z0=timeState().zoom,H0=Z0&&hlOf(Z0.id);if(!H0)return;
    // the zoom's arrows step a whole stop (its moments are few)
    setZoom(Z0.id,Math.round(Z0.v)+zd,"visitor");var zk=ph.querySelector('.tc [data-tc="z"]');if(zk)zk.focus();return}
  var t=e.target.closest&&e.target.closest('[data-tc="v"]');if(!t||!ui.tc)return;var n=Math.max(1,tcIdx().length-1),d={ArrowLeft:-TC_RULES.step,ArrowDown:-TC_RULES.step,ArrowRight:TC_RULES.step,ArrowUp:TC_RULES.step,Home:-9,End:9}[e.key];if(d==null)return;
  e.preventDefault();e.stopPropagation();
  // Reduce Motion snaps to the ticks: its arrows step a whole tick (a tenth would snap back to the same one)
  tcSet(tcFracOf(timeState().years)+(motionOf("travel")!=="play"&&Math.abs(d)<1?(d<0?-1:1):d)/n,"key");tcRelease();var k=ph.querySelector('.tc [data-tc="v"]');if(k)k.focus()},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('.tc [data-tc="home"],.tc [data-tc="done"],.tc [data-tc="zback"],.tc [data-tc="zwatch"],.tc [data-tc="spacing"]');if(!t||!ui.tc)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.tc==="home"){tcHome();return}if(t.dataset.tc==="spacing"){feedback("tap");ui.tc.lastTouch=performance.now();ui.tc.spacing=!ui.tc.spacing;emit("tc.spacing",ui.tc.spacing);tcDraw();var sb=ph.querySelector('.tc [data-tc="spacing"]');if(sb)sb.focus();return}if(t.dataset.tc==="zwatch"){feedback("tap");var sid=t.dataset.story;storyPlay(sid,{by:"the zoom"});return}if(t.dataset.tc==="zback"){feedback("tap");ui.tc.lastTouch=performance.now();setZoom(null,0,"visitor");if(ui.tc.said.indexOf("tm_crumb_line")<0){ui.tc.said.push("tm_crumb_line");say(TXT("tm_crumb_line"),function(){},function(){})}return}feedback("tap");tcDone("done")},true);

/* ----- the highlights on the ruler and the zoom ruler (round B2, call 184 c) ----- */
/* the highlights the open control shows: each its band on the track (its span; a single year a short band round its tick), its label
   (Fun's words), the ticks inside it */
var TC_HL={min:0.05};
function tcHls(){var T0=ui.tc;if(!T0)return[];var ix=tcIdx(),A=axisOf("years"),fun=audienceNow()==="fun";if(ix.length<2)return[];
  return axisHighlights(A).map(function(h){var sp=hlSpanV(A,h);if(sp.v1<ix[0]-0.01||sp.v0>ix[ix.length-1]+0.01||!h.zoom||!(h.zoom.stops||[]).length)return null;var a=tcFracOf(sp.v0),b=tcFracOf(sp.v1),m=(a+b)/2,w=Math.max(TC_HL.min,b-a);
    return{id:h.id,from:Math.max(0,m-w/2),to:Math.min(1,m+w/2),label:L(fun&&h.fun||h.name),ids:T0.stops.filter(function(id){var i=stopIndex(A,id);return i>=sp.v0-0.01&&i<=sp.v1+0.01})}}).filter(Boolean)}
/* round Time 80 % (A2): the ⌕ beside a highlight's name on the ruler, a tap opens its zoom (the band is the touch target) */
function tcZoomIn(){return'<span class="tc__zoomin" aria-hidden="true">'+uiIcon("search")+'</span>'}
/* two labels say the same words (case and the end's punctuation aside) */
function tcSameWords(a,b){var n=function(s){return String(s||"").toLowerCase().replace(/[!?.\s]+$/,"").trim()};return!!a&&n(a)===n(b)}
/* a highlight tapped: the years sweep to its span and its zoom opens at its first stop (again: it closes) */
function tcHlOpen(id){var T0=ui.tc,h=hlOf(id);if(!T0||!h)return;T0.lastTouch=performance.now();feedback("tap");var TS=timeState();if(TS.zoom&&TS.zoom.id===id){setZoom(null,0,"visitor");return}
  var sp=hlSpanV("years",h),by=T0.by;tcGlide(sp.v0,by,function(){setZoom(id,0,by);if(ui.tc&&ui.tc.said.indexOf("tc_zoom_line")<0&&!(G.scene&&G.scene.saying)){ui.tc.said.push("tc_zoom_line");say(TXT("tc_zoom_line"),function(){},function(){})}emit("tc.zoomed",id)})}
/* the zoom ruler moved by the visitor (a drag, a tap): Reduce Motion snaps to its stops */
function tcZoomSet(f){var T0=ui.tc,Z=timeState().zoom,h=Z&&hlOf(Z.id);if(!T0||!h)return;var n=Math.max(1,h.zoom.stops.length-1);f=Math.max(0,Math.min(1,f));if(motionOf("travel")!=="play")f=Math.round(f*n)/n;T0.lastTouch=performance.now();setZoom(Z.id,Math.round(f*n*100)/100,"visitor")}
/* let go: Calm settles on the nearest stop */
function tcZoomRelease(){var Z=timeState().zoom;if(Z&&motionCalm())setZoom(Z.id,Math.round(Z.v),"visitor")}
/* the zoom ruler: its day and moment (the focal point), its track over its stops (Expert their hours; Fun none: its words above), Back
   to the years */
/* round Time 80 % (A2, J3): the head is a breadcrumb, "‹ 1755 › 1 November" (its year the way back to the years); Expert's clock face
   beside the moment (its hands at the zoom's hour, zoomHour, between two stops by the blend); Watch the morning (J3: the zoom told as a
   story, Expert at Normal and Deep) */
function tcCrumbDay(cur){return L(cur.day||T("","")).replace(/\s*\d{4}$/,"").replace(/\s+de\s*$/,"")}
function tcClock(h,v){var hr=zoomHour(h,v);if(hr==null)return"";var a=clockHands(hr),hand=function(cls,deg,len){var r=deg*Math.PI/180;return'<line class="'+cls+'" x1="12" y1="12" x2="'+(12+len*Math.sin(r)).toFixed(2)+'" y2="'+(12-len*Math.cos(r)).toFixed(2)+'"></line>'};
  /* not an icon (the clock face, hands driven by the time): drawn here, Unity Painter2D */
  return'<svg class="tc__clock" viewBox="0 0 24 24" aria-hidden="true" data-hour="'+hr+'"><circle cx="12" cy="12" r="10.5"></circle>'+hand("tc__clock-h",a.h,5.5)+hand("tc__clock-m",a.m,8)+'<circle class="tc__clock-c" cx="12" cy="12" r="1.3"></circle></svg>'}
/* (round Time, part 3, J3) the zoom's journey the visitor may watch (its audiences and lengths: Expert at Normal and Deep) */
function tcMorningStory(h){var m=h&&typeof journeyOfZoom==="function"?journeyOfZoom(h.id,audienceNow(),lengthNow()):null;return m&&storyOf("journey:"+m.id)?"journey:"+m.id:""}
/* the story's caption (world/story-show.js) while a zoom is open: the clock face and the hour instead of the date (J3) */
on("st.capTop",function(h,s){var zn=zoomNow();if(!zn||audienceNow()==="fun")return h;var Z=timeState().zoom;return h+'<span class="st-cap__clock">'+tcClock(zn.h,Z.v)+'<b>'+esc(L(zn.stop.at))+'</b></span>'});
function tcZoomHtml(h,v){var st=h.zoom.stops,n=Math.max(1,st.length-1),za=zoomAt(h,v),cur=st[za.i],fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0,
    word=fun?L(cur.fun||cur.name):L(cur.at)+" · "+L(cur.name),sto=tcMorningStory(h);
  return'<div class="tc__zoom" data-zoom="'+esc(h.id)+'"><div class="tc__zhead"><nav class="tc__crumb" aria-label="'+esc(TXT("tc_zoom_aria"))+'">'+
      '<button type="button" class="tc__crumb-back" data-tc="zback" aria-label="'+esc(TXT("tc_zoom_back"))+'">'+uiIcon("back")+esc(h.span.from)+'</button><span class="tc__crumb-sep" aria-hidden="true">›</span><b class="tc__zday">'+esc(tcCrumbDay(cur))+'</b></nav>'+
      (sto?compHtml("chip",{label:TXT("tc_zoom_watch"),icon:"play",kind:"suggestion",attrs:' data-tc="zwatch" data-story="'+esc(sto)+'"'}):"")+'</div>'+
    (fun?"":'<div class="tc__zclock">'+tcClock(h,v)+'</div>')+
    compHtml("slider",{v:v/n,label:"",valueText:word,ticks:st.map(function(s,j){return{at:j/n,label:big||fun?"":L(s.at)}}),
      aria:{min:1,max:st.length,now:Math.round((v+1)*100)/100,text:TXT("tc_zoom_aria")+", "+L(cur.day||T("",""))+", "+word+", "+(za.i+1)+" / "+st.length},attrs:' data-tc="z"'})+tcZoomPic(cur)+'</div>'}
/* (Time, part 2) the zoom's own picture: a stop may name a picture of its own (a record: Le Bas's 1757 engravings at Noon and the day
   after), shown under the zoom's ruler as a print with its caption and credit, beside the scene's still on the wall; a stop without one
   shows none. Unity: TimeZoomStop.picture, a UI Toolkit image in TimeControlView's zoom box */
function tcZoomPic(s){var r=s&&s.pic?mediaRec(s.pic):null;if(!r)return"";
  return'<figure class="tc__zpic" data-zpic="'+esc(r.id)+'"><img src="'+esc(mediaUrl(r))+'" alt="'+esc(L(r.caption||T("","")))+'"><figcaption><b>'+esc(L(r.caption||T("","")))+'</b><span>'+esc(mediaCredit(r))+'</span></figcaption></figure>'}
/* the lens between the highlight's band and the zoom ruler (a mini-map and its zoom): an outline from the band's ends to the zoom's box */
function tcLens(el,id){var b=el.querySelector('.ts-slider__band[data-hl="'+id+'"]'),z=el.querySelector(".tc__zoom");if(!b||!z)return;var r0=el.getBoundingClientRect(),rb=b.getBoundingClientRect(),rz=z.getBoundingClientRect(),
    X=function(x){return Math.round((x-r0.left)*10)/10},Y=function(y){return Math.round((y-r0.top)*10)/10},pts=[[X(rb.left),Y(rb.bottom)],[X(rb.right),Y(rb.bottom)],[X(rz.right),Y(rz.top)],[X(rz.left),Y(rz.top)]];
  /* not an icon (the loupe lens outline, data-driven): drawn here, Unity Painter2D */
  el.insertAdjacentHTML("afterbegin",'<svg class="tc__lens" aria-hidden="true" width="'+Math.round(r0.width)+'" height="'+Math.round(r0.height)+'"><polygon points="'+pts.map(function(p){return p.join(",")}).join(" ")+'"></polygon>'+
    '<line x1="'+pts[0][0]+'" y1="'+pts[0][1]+'" x2="'+pts[3][0]+'" y2="'+pts[3][1]+'"></line><line x1="'+pts[1][0]+'" y1="'+pts[1][1]+'" x2="'+pts[2][0]+'" y2="'+pts[2][1]+'"></line></svg>')}
/* the screen changes (a card opens, another screen): the ✦'s control closes and the wall goes home; a journey's is its scene's */
/* (round Time 80 %, _4.8 C3) a card opened from the wall while its time is away keeps that time: the control steps aside and comes back
   when the card closes (the card's chip In 1758 × takes it home); another screen still sends the wall home */
on("screenChanged",function(){var card=ui.view==="main"&&ui.stop!=="closed";
  if(ui.tc&&!ui.tc.scene&&(ui.view!=="main"||ui.stop!=="closed")){tcHide();if(card&&timeAway())ui.tcBack=true;else timeHome("home");return}
  if(ui.tcBack&&ui.view!=="main"){ui.tcBack=false;timeHome("home");return}
  if(ui.tcBack&&!ui.tc&&ui.view==="main"&&ui.stop==="closed"){ui.tcBack=false;if(timeAway())tcShow({host:"menu"})}});

/* ----- home after a pause (D.wall.time.rules.home_min; TimeRule.PauseHome): the phone put away (the page hidden) or left untouched that
   long; the first touch or look back finds the wall at home (a scene or a story playing keeps its own time) ----- */
var TM_PAUSE={last:Date.now()};
function tmPauseCheck(){var now=Date.now(),gap=now-TM_PAUSE.last;TM_PAUSE.last=now;if(!timePauseHome(gap)||G.scene||G.story||!(timeAway()||timeState().zoom))return false;
  if(ui.tc)tcHide();timeGlideStop();timeHome("home");emit("time.pausedHome",Math.round(gap/60000));return true}
ph.addEventListener("pointerdown",tmPauseCheck,true);ph.addEventListener("keydown",tmPauseCheck,true);
document.addEventListener("visibilitychange",function(){if(document.hidden)TM_PAUSE.last=Date.now();else tmPauseCheck()});
/* the self-test: a stop's Fun's picture changes Fun's ruler (the ticks Fun sees: each its picture and its words), drawn here as Fun's view */
on("modelSig.sig",function(h){if(!sigWant(/D\.wall\.time\.axes\.\d+\.stops\.\d+\.(pic|fun)$/))return h;return h+"#tcfun:"+axisStops("years",{aud:"fun",len:"classic"}).map(function(s){return(s.pic||"")+":"+L(s.fun||s.name)}).join(",")});
/* a rule's row changes no picture: what it does is behaviour (the self-test's class) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.time\\.rules\\.|"));

/* ----- the ✦ menu: Through time (the wall on the phone, a Years axis with stops, no scene or control already open) ----- */
function tcOffered(){var A=axisOf("years");return!!A&&A.stops.length>1&&worldOn()&&ui.stop==="closed"&&!G.scene&&!ui.tc}
on("gb.items",function(out){if(!tcOffered())return out;var i=out.indexOf("view");out=out.slice();out.splice(i>=0?i+1:out.length,0,"time");return out});
on("gb.item",function(k){if(k==="time")return{title:TXT("tc_title"),line:TXT("tc_menu_line"),icon:"clock"}});
on("gb.go",function(k){if(k!=="time")return;tcShow({host:"menu",line:"tc_offer"});return true});

/* ----- the voice registry: the control's lines, each audience ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tc_offer","the offer"],["tc_home_line","As painted"],["tc_zoom_line","the zoom ruler opens"],["tm_crumb_line","the breadcrumb back to the years"]].forEach(function(x){V.add("world/time-control","Through time · "+x[1]+who,V.tx(x[0]))})})});

/* ----- Editor: Places › The wall › Time, in place (Unity WallTimeDefinition): each axis a foldout, its stops an accordion (a collapsed
   row: the date, the name, the importance, ▶ that moves the wall there), first the Automatic proposals (from the places' Built years,
   the Timeline blocks and the pictures), each with Accept · Hide ----- */
/* the wall's Timeline events, for the proposals: every card's Timeline block (the demo card's and the points'), each date and words */
function tmEvents(){var out=[],add=function(where,bl){(bl||[]).forEach(function(b){if(b.kind!=="timeline")return;var ev=b.c&&b.c.events||kindWords(b,"timeline").events||[];ev.forEach(function(e){out.push({date:e[0],text:e[1],src:where+" › "+b.id})})})};
  add("the Ribeira Palace",D.poi.card);Object.keys(POINTS).forEach(function(k){if(POINTS[k].card)add(POINTS[k].label,POINTS[k].card)});return out}
function tmProposals(){return timeProposals("years",{places:D.wall.pois,events:tmEvents(),media:D.media})}
var TM_FROM={built:"from a place's Built year",timeline:"from a Timeline block's date",media:"from what a picture depicts"};
edPart("wall:time",function(){var T0=D.wall.time,props=tmProposals(),TS=timeState();return fo("wall:time",'The wall\'s time <span class="sub">· the wall\'s axes and their stops: where the wall rests, and what the time control offers</span>',null,function(){
  return rowRo("Through time",T0.axes.map(function(a){return L(a.name)+" ("+a.stops.length+" stops, home "+tmStopWords(a,a.home)+")"}).join(" · "),
      "The wall's one clock: every surface reads it (the scene's acts, the markers through time, the uses' When, the card's Timeline). A wall with no axis shows no time control. Unity: WallTimeDefinition, TimeState.")+
    tmRulesRows()+
    T0.axes.map(function(a,ai){var b="D.wall.time.axes."+ai,yrs=a.kind==="years",vis=yrs?tcVisible():null;
      return fo("tm:"+a.id,esc(L(a.name))+' <span class="sub">· '+(yrs?"years, from "+esc(a.stops[0].date)+" to "+esc(tmStopWords(a,a.stops[a.stops.length-1].id)):"the day: "+a.stops.map(function(s){return esc(L(s.name))}).join(", "))+'</span>',null,function(){
        return row("Home",psel(b+".home",a.stops.map(function(s){return[s.id,tmStopWords(a,s.id)]})),yrs?"Where the wall rests: As painted, the panel's own date. ⌂ on the time control comes back here; a tour's end and a long pause too.":"The hour the wall rests at (the painting's daylight).")+
          (yrs?row("Automatic",props.length?props.map(function(p,pi){return'<div class="tm-prop"><span><b>'+esc(p.date)+'</b> · '+esc(L(p.name))+' <span class="sub">'+esc(TM_FROM[p.from])+'</span></span><button class="ubtn sm" type="button" data-tmacc="'+pi+'">Accept</button><button class="ubtn sm" type="button" data-tmhide="'+esc(p.id)+'">Hide</button></div>'}).join(""):note("Nothing to propose: every Built year, Timeline date and picture of this wall has its stop."),
            "Proposed from the places' Built years, the Timeline blocks' dates and the pictures' Depicts: a stop the wall's content implies. Accept adds it (importance 3: Expert sees it); Hide keeps it out of this list."):
            (typeof tdAxisRows==="function"?tdAxisRows(a,b):""))+
          a.stops.map(function(s,si){var sb=b+".stops."+si,hidden=vis&&vis.indexOf(s.id)<0,at=timeStop(a,TS[a.id])===si;
            return fo("tms:"+a.id+":"+s.id,(s.date?'<b>'+esc(s.date)+'</b> · ':"")+esc(L(s.name))+' <span class="sub">· importance '+esc(String(s.imp||1))+(hidden?" · hidden for this scope ("+(audienceNow()==="fun"?"Fun sees importance 1":"Quick sees 1-2")+")":"")+(a.home===s.id?" · home":"")+'</span> <button class="ubtn sm'+(at?" on":"")+'" type="button" data-tmgo="'+esc(a.id+"|"+si)+'" title="Move the wall\'s time here">▶</button>',null,function(){
              return(yrs?row("Date",kField('data-tmdate="'+esc(ai+"|"+si)+'" value="'+esc(s.date)+'" aria-label="Its date"'),"A year (1755), a decade (1580s), about a year (c. 1500), a span (1495-1505) or today: one date parser reads it ("+tmSpanWords(s.date)+").")+
                rowRo("It is","year "+(stopYear(s)!=null?Math.round(stopYear(s)):"?")+(s.scene?" · plays the scene "+s.scene:"")+(actOfAny(s.id)?" · an act of the earthquake's scene (its patches: On the wall › the scene's Acts)":"")+(s.from?" · accepted "+s.from:""),"What reads this stop: the markers through time (each place's Built and Lost), the scene's acts, the uses' When."):"")+
                row("Name",tmWords(ai,si,"name"),"What the time control and the guide call it, in every language.")+
                (yrs?row("Fun's words",tmWords(ai,si,"fun"),"Fun's own words for it, when they differ (Long ago, The big shake): words before numbers. Empty: its name."):"")+
                (yrs?row("Fun's picture",psel(sb+".pic",[["","None"]].concat(TM_PICS.map(function(k){return[k,TM_PIC_WORDS[k]]}))),"The picture on its tick of Fun's ruler (a picture before numbers), above its words."):"")+
                row("Importance",pseg(sb+".imp",["1","2","3"],["1","2","3"]),"Who sees it, as places do: Fun sees importance 1 (four ticks), Expert at a Quick visit 1-2, Expert every stop.")+
                (!yrs&&typeof tdStopRows==="function"?tdStopRows(a,s,sb):"")},4)}).join("")+
          (yrs?tmHighlights(a,ai):"")},3)}).join("")+pipe("tm.rows","")})});
/* 3.1 › The wall's time › Rules (80 → 100 %): the rules a wall may set, as data (D.wall.time.rules; Unity WallTimeDefinition's fields):
   Home after a pause (an option: a museum's visit pauses longer than a street's) and One control on screen (a fixed rule, shown: two
   controls of the same clock on the AR view at once compete for the visitor's eye and thumb) */
function tmRulesRows(){var R=timeRules();return fo("tm:rules",'Rules <span class="sub">· home after '+(+R.home_min>0?R.home_min+" min":"never")+' of pause · one control on screen</span>',null,function(){
  return row("Home after a pause",psel("D.wall.time.rules.home_min",[["0","Never"],["10","10 min"],["30","30 min"],["60","1 hour"]]),"A visit left this long (the phone put away, or nothing touched) comes back to the wall at home, As painted: the visitor who looks up again finds the wall as it is, not a time they had forgotten. Never: the wall stays where they left it.")+
    rowRo("One control on screen",R.oneControl?"On: the time control and Today's city never open together":"Off","A fixed rule: the one opening takes the other's place (Today's city from the control's offer closes the control; Through time closes Today's city). Two controls of the same clock on the AR view would compete for the visitor's eye and thumb.")},3)}
/* 3.1 › Time › an axis's Highlights (round B2, call 184 c): each an event of the axis drawn in the accent on the uniform ruler, its span,
   its name, and its zoom ruler (the span it opens, its unit, its stops: each a moment and the scene's still it shows), in place; + Add a
   highlight at the stop the wall shows; each row's ▶ opens its zoom on the phone. Unity: TimeHighlight entries on TimeAxisDefinition */
function tmHighlights(a,ai){var b="D.wall.time.axes."+ai+".highlights",H=a.highlights||[];
  return fo("tmh:"+a.id,'Highlights <span class="sub">· '+(H.length?H.length+(H.length===1?" event":" events")+" in the accent on the ruler, each with its zoom ruler":"none yet")+'</span>',null,function(){
    return H.map(function(h,hi){var hb=b+"."+hi,Z=h.zoom||{stops:[]};
      return fo("tmhl:"+h.id,'<b>'+esc(L(h.name))+'</b> <span class="sub">· '+esc(h.span.from+(h.span.to&&h.span.to!==h.span.from?" to "+h.span.to:""))+" · its zoom: "+(Z.stops.length?Z.stops.length+" stops, "+esc(Z.from||"")+" to "+esc(Z.to||""):"no stops yet")+
          '</span> <button class="ubtn sm" type="button" data-tmhgo="'+esc(h.id)+'" title="Open its zoom ruler on the phone">▶</button>',null,function(){
        return row("Name",kWords(h.name||T("",""),function(){return'data-tmhword="'+ai+"|"+hi+'|name"'},{kind:"required"}),"What the ruler's band and the guide call it, in every language.")+
          row("Fun's words",kWords(h.fun||T("",""),function(){return'data-tmhword="'+ai+"|"+hi+'|fun"'},{kind:"optional"}),"Fun's own name for it (The big shake). Empty: its name.")+
          row("Its span",'<span class="tm-when">'+kField('data-tmhspan="'+ai+"|"+hi+'|from" value="'+esc(h.span.from||"")+'" aria-label="Its span: from"')+" to "+kField('data-tmhspan="'+ai+"|"+hi+'|to" value="'+esc(h.span.to||"")+'" aria-label="Its span: to"')+'</span>',
            "The years it covers on this axis (a year, a decade, c. 1500): the ruler draws it as an orange band ("+tmSpanWords(h.span.from)+(h.span.to&&h.span.to!==h.span.from?" to "+tmSpanWords(h.span.to):"")+"); a single year a short band round its tick.")+
          row("Its zoom opens",'<span class="tm-when">'+kField('data-tmhzoom="'+ai+"|"+hi+'|from" value="'+esc(Z.from||"")+'" aria-label="Its zoom: from"')+" to "+kField('data-tmhzoom="'+ai+"|"+hi+'|to" value="'+esc(Z.to||"")+'" aria-label="Its zoom: to"')+'</span>',
            "The span its zoom ruler shows: a morning hour by hour, one day or several (here the morning of 1 November and the day after).")+
          row("Unit",pseg(hb+".zoom.unit",["hours","days"],["Hours","Days"]),"How its zoom ruler counts: hours (a morning) or days (a siege, a voyage).")+
          rowRo("Its stops",Z.stops.length?Z.stops.map(function(z){return L(z.at)+" "+L(z.name)+" (the still: "+z.still+")"}).join(" · "):"none yet: its band shows, its zoom opens when it has two",
            "Each a moment of the zoom ruler, the scene's still it shows on the wall (the earthquake's Calm stills: before, cracks, river, ash) and its act.")+
          Z.stops.map(function(z,zi){return row(L(z.at)+" · its picture",psel(hb+".zoom.stops."+zi+".pic",[["","None (the scene's still only)"]].concat(mediaOpts(["picture"]))),
            "A picture of this moment of its own, under the zoom's ruler with its caption and credit (an engraving, a document): "+(z.pic&&mediaRec(z.pic)?mediaRec(z.pic).name:"none")+". The wall keeps the scene's still.")}).join("")},4)}).join("")+
      row("Add",'<button class="ubtn sm" type="button" data-tmhadd="'+ai+'">+ Add a highlight</button>',"A new event on this axis at the stop the wall shows now ("+tmStopWords(a,a.stops[timeStop(a,timeState()[a.id])].id)+"): set its span, its name and its zoom above.")},3)}
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-tmhword],[data-tmhspan],[data-tmhzoom]");if(!t)return;e.stopImmediatePropagation();
  var q=(t.dataset.tmhword||t.dataset.tmhspan||t.dataset.tmhzoom).split("|"),h=(D.wall.time.axes[+q[0]].highlights||[])[+q[1]];if(!h)return;
  if(t.dataset.tmhword){if(!h[q[2]])h[q[2]]=T("","");kWordSet(h[q[2]],kWordsLang(),t.value)}else if(t.dataset.tmhspan)h.span[q[2]]=String(t.value).trim();else{h.zoom=h.zoom||{stops:[]};h.zoom[q[2]]=String(t.value).trim()}
  clearTimeout(ui.tmhT);ui.tmhT=setTimeout(function(){if(ui.tc)tcDraw()},250)},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-tmhadd],[data-tmhgo]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.tmhgo){var h=hlOf(t.dataset.tmhgo);if(!h)return;if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});if(!ui.tc)tcShow({host:"menu"});tcHlOpen(h.id);return}
  // one Undo step (the Editor's own click step): a new highlight at the stop the wall shows, its zoom with no stops yet
  var A=D.wall.time.axes[+t.dataset.tmhadd],st=A.stops[timeStop(A,timeState()[A.id])],n=(A.highlights||[]).length+1;A.highlights=A.highlights||[];
  A.highlights.push({id:"hl_"+Date.now().toString(36),name:T("Highlight "+n,"Destaque "+n),span:{from:st.date,to:st.date},zoom:{from:"",to:"",unit:"hours",stops:[]}});renderAll(true)},true);
/* the pictures a stop may show on Fun's ruler (UI icons) and their words */
var TM_PICS=["tower","crown","church","frame","crack","ruins","grid","ship","camera","landmark"],TM_PIC_WORDS={tower:"A tower",crown:"A crown",church:"A church",frame:"A painting",crack:"A crack",ruins:"Ruins",grid:"A new grid",ship:"A ship",camera:"A camera (today)",landmark:"A landmark"};
/* the stop's words in the Editor: its date and name */
function tmStopWords(a,id){var s=stopOf(a,id);return s?(s.date?s.date+" · ":"")+L(s.name):id}
function tmSpanWords(d){var p=parseDate(d);return!p?"no year":p.now?"this year, now":p.lo===p.hi?String(p.lo):p.lo+" to "+p.hi}
/* a stop that is an act of a scene */
function actOfAny(id){return(D.wall.scenes||[]).some(function(sc){return!!actOf(sc,id)})}
/* a stop's words (its name, Fun's words: T(en, pt) on the stop) in the scope bar's language: the kit's word box (an empty Fun's words is
   made on the first letter typed, never by a drawing) */
function tmWords(ai,si,f){var s=D.wall.time.axes[ai].stops[si];return kWords(s[f]||T("",""),function(){return'data-tmword="'+ai+"|"+si+"|"+f+'"'},{kind:f==="fun"?"optional":"required"})}
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-tmword]");if(!t)return;var q=t.dataset.tmword.split("|"),s=D.wall.time.axes[+q[0]].stops[+q[1]];if(!s)return;
  if(!s[q[2]])s[q[2]]=T("","");kWordSet(s[q[2]],kWordsLang(),t.value);clearTimeout(ui.tmWordT);ui.tmWordT=setTimeout(function(){if(ui.tc)tcDraw()},250)},true);
/* the Editor's actions: Accept, Hide, ▶ (the wall's time moves there, the Lab's wall shown), a date typed; each one Undo step */
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-tmacc],[data-tmhide],[data-tmgo]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.tmgo){var q=t.dataset.tmgo.split("|");if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});setTime(q[0],+q[1],"editor");renderAll(false);worldKick();return}
  // one Undo step each: the Editor's own click step (editor/shell.js) holds D as it was
  if(t.dataset.tmhide){D.wall.time.hidden.push(t.dataset.tmhide);renderAll(true);return}
  var p=tmProposals()[+t.dataset.tmacc];if(!p)return;timeAccept(axisOf("years"),p);
  // the clock keeps its stop by itself (G.time holds stop ids, 80 → 100 %): its index reads one on when the new stop comes before it
  var TS=timeState();emit("configChanged");emit("timeChanged",{axis:"years",v:TS.years,was:TS.years,by:"editor"});renderAll(true);worldKick()},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.tmdate)return;e.stopImmediatePropagation();var q=t.dataset.tmdate.split("|"),s=D.wall.time.axes[+q[0]].stops[+q[1]];if(!s)return;
  s.date=String(t.value).trim();clearTimeout(ui.tmDateT);ui.tmDateT=setTimeout(function(){emit("configChanged");renderPhone(true);worldKick()},250)},true);
/* an Undo that adds or takes away a stop: the wall stays on its stop (G.time holds stop ids, 80 → 100 %); the readers redraw at its new
   index (the control's ticks, the markers) */
on("undo.applied",function(){if(!G.time)return;if(ui.tc)tcDraw();worldKick()});
rowDemos(function(key){var zs=/^D\.wall\.time\.axes\.\d+\.highlights\.(\d+)\.zoom\.stops\.(\d+)\./.exec(key);
  // a zoom stop's own row: the zoom open at that stop (its picture under the ruler)
  if(zs)return{wall:true,wait:0,act:function(){if(!ui.tc)tcShow({host:"menu"});var h=axisHighlights("years")[+zs[1]];if(!h)return;setTime("years",hlSpanV("years",h).v0,"editor");setZoom(h.id,+zs[2],"editor")},ring:".tc"};
  if(/^D\.wall\.time\.axes\.\d+\.highlights\./.test(key)||/^tx:tc_(zoom|hl)_/.test(key))return{wall:true,wait:0,act:function(){if(!ui.tc)tcShow({host:"menu"});var h=axisHighlights("years")[0];if(h&&!timeState().zoom)tcHlOpen(h.id)},ring:".tc"};
  if(/^D\.wall\.time\./.test(key)||/^tx:tc_/.test(key))return{wall:true,wait:0,act:function(){if(!ui.tc)tcShow({host:"menu"})},ring:".tc"}});
