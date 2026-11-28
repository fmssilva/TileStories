/* The time control (round B1, calls 178, 181; study _4.8 W1, §5.4; the rules: world/time-plan.js): one control, every host, the
   wall's one clock under the visitor's finger. Extracted from P10.9's slider (world/wall-acts.js):
   - a track over the axis's stops (sequential: equal steps between the ticks), dragged or moved with the arrow keys; it moves the wall's
     time (setTime, by the visitor or the journey) and every reader follows (the acts' patches, the markers, the uses' When);
   - its ticks: on a journey (after the quake's acts) the journey's stops; from the ✦ menu (Through time) the stops this visitor sees, by
     importance (Fun the three of importance 1, words before numbers: Long ago, The big shake, Today; Expert every stop with its date);
   - ⌂ As painted: the wall's home in one tap (a glide, 0.6-2 s by distance; Reduce Motion a cut), the guide's line;
   - Done, or 25 s untouched: it closes and the wall goes home (a journey: its scene ends, as P10.9's slider did);
   - the four looks from the theme's tokens; text L: the ticks as dots and the stop's name large; Calm: it settles on a stop when let
     go; Reduce Motion: it snaps to the stops;
   - the guide's lines: the offer as it opens from the ✦, As painted, the city growing and a lost place (world/time-wall.js says those two).
   Places › The wall › Time is its Editor (the axes and their stops in place, the Automatic proposals, each row's ▶).
   Unity: TimeControlView (UI Toolkit: a Slider with tick elements, a Button for As painted), placed low over the AR view, above the
   action bar; TimeState's one writer. */
["tc_title","tc_home","tc_done","tc_aria","tc_menu_line","tc_offer","tc_home_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var TC_RULES={idle_s:25,step:0.1};
/* is the control open (and on which host) */
function tcOpen(){return!!ui.tc}
/* the tick stops of the open control (their ids) and their indices on the Years axis */
function tcTicks(){return ui.tc?ui.tc.stops:[]}
function tcIdx(){var A=axisOf("years");return tcTicks().map(function(id){return stopIndex(A,id)})}
/* the visitor's stops of an axis (axisStops for the phone's audience and visit length) */
function tcVisible(){return axisStops("years",{aud:audienceNow(),len:lengthNow()}).map(function(s){return s.id})}
/* a share of the track (0..1) as the axis's position, and back: the ticks are equal steps, the axis moves evenly between two ticks */
function tcVOf(f){var ix=tcIdx(),n=ix.length-1;if(n<1)return ix[0]||0;var x=Math.max(0,Math.min(1,f))*n,i=Math.min(n-1,Math.floor(x));return ix[i]+(x-i)*(ix[i+1]-ix[i])}
function tcFracOf(v){var ix=tcIdx(),n=ix.length-1;if(n<1)return 0;if(v<=ix[0])return 0;if(v>=ix[n])return 1;for(var i=0;i<n;i++)if(v<=ix[i+1])return(i+(v-ix[i])/Math.max(0.001,ix[i+1]-ix[i]))/n;return 1}
/* the words a tick and the value show: a journey's act its own tick word (P10.9's: c. 1700, 1755, 1758, Today); Fun a stop's own words
   (Long ago), else its name; Expert its date (Today for now) */
function tcStopWord(id,full){var A=axisOf("years"),s=stopOf(A,id),T0=ui.tc;if(!s)return"";if(T0&&T0.scene){var a=actOf(T0.scene.sc,id);if(a)return TXT(a.stop)}
  var fun=audienceNow()==="fun",d=parseDate(s.date),date=d&&d.now?L(s.name):s.date;if(fun)return L(s.fun||s.name);return full?date+(d&&d.now?"":" · "+L(s.name)):date}
/* open it: o {host: "menu" (the ✦'s Through time) | "journey" (after a scene's acts), stops (the ticks' ids; a menu: the visitor's), scene
   (the journey's scene, its end on Done), line (said as it opens: the ✦'s offer)} */
function tcShow(o){o=o||{};var TS=timeState();ui.tc={host:o.host||"menu",stops:o.stops||tcVisible(),scene:o.scene||null,by:o.host==="journey"?"journey":"visitor",lastTouch:performance.now(),
    slid:{from:TS.years,stops:[timeStop("years",TS.years)],moves:0},said:[],glide:null};
  if(o.scene)o.scene.slid=ui.tc.slid;tcDraw();emit("tc.opened",ui.tc.host);
  if(o.line){ui.tc.said.push(o.line);say(TXT(o.line),function(){},function(){})}
  clearInterval(TCI);TCI=setInterval(function(){var T0=ui.tc;if(!T0){clearInterval(TCI);return}if(T0.glide)return;
    if(performance.now()-T0.lastTouch>TC_RULES.idle_s*1000&&!(T0.scene&&T0.scene.saying)){clearInterval(TCI);tcDone("idle")}},500)}
var TCI=0;
/* close it with no move of the time (its host decides: a scene's end, ⌂) */
function tcHide(){var el=ph.querySelector(".tc");if(el)el.remove();if(ui.tc&&ui.tc.glide)cancelAnimationFrame(ui.tc.glide);clearInterval(TCI);var was=ui.tc;ui.tc=null;if(was)emit("tc.closed",was.host)}
/* Done, or the quiet time: a journey ends its scene (the scene's end takes the wall home); the ✦'s control glides home and closes */
function tcDone(why){var T0=ui.tc;if(!T0)return;if(T0.scene){if(T0.scene.log)wsLog(T0.scene,why==="idle"?"slider idle":"slider done");sceneEnd("its end");return}
  tcGlide(axisHome("years"),"home",function(){tcHide()})}
/* draw it: ⌂ As painted, the shared Slider over its ticks, Done; placed under the scene's top bar on a journey (clear of the guide's
   ledge and dock), else low over the view, above the main screen's action bar */
function tcDraw(){var T0=ui.tc;if(!T0)return;var el=ph.querySelector(".tc");if(!el){el=document.createElement("div");el.className="tc";ph.appendChild(el)}
  var TS=timeState(),A=axisOf("years"),big=["l","xl"].indexOf(profileNow().text)>=0,fun=audienceNow()==="fun",ids=T0.stops,n=Math.max(1,ids.length-1),f=tcFracOf(TS.years),cur=A.stops[timeStop(A,TS.years)].id,
    at=ids.indexOf(cur),word=tcStopWord(cur,true);
  el.className="tc tc--"+T0.host+(big?" tc--big":"")+(fun?" tc--fun":"");el.setAttribute("role","group");el.setAttribute("aria-label",TXT("tc_title"));
  // the stop now (its date and name: the focal point), the track over the ticks, then the actions: ⌂ As painted, Done
  el.innerHTML=compHtml("slider",{v:f,label:"",valueText:word,ticks:ids.map(function(id,j){return{at:j/n,label:big?"":tcStopWord(id,false)}}),
      aria:{min:1,max:ids.length,now:Math.round((f*n+1)*100)/100,text:TXT("tc_aria")+", "+word+(at>=0?", "+(at+1)+" / "+ids.length:"")},attrs:' data-tc="v"'})+
    '<div class="tc__acts">'+compHtml("chip",{label:TXT("tc_home"),icon:"home",kind:"suggestion",attrs:' data-tc="home"'+(TS.years===axisHome(A)?' aria-current="true"':"")})+
    compHtml("chip",{label:TXT("tc_done"),kind:"suggestion",attrs:' data-tc="done"'})+'</div>';
  // a journey: under the scene's top bar (clear of the guide's ledge and the dock); the ✦'s: low, above the guide and the action bar
  if(T0.host==="journey"){el.style.bottom="";el.style.top=(wtTopBand()+48)+"px"}else{var lo=[".gbtn-wrap",".mainc .mn-bar"].map(function(q){var x=ph.querySelector(q);return x&&x.getClientRects().length?x.offsetTop:ph.offsetHeight}),b=ph.offsetHeight-Math.min.apply(null,lo)+8;el.style.top="";el.style.bottom=b+"px"}}
/* the visitor moves it (a drag, a key): the wall's time follows; Reduce Motion snaps to the nearest tick at once */
function tcSet(f,why){var T0=ui.tc;if(!T0)return;if(T0.glide){cancelAnimationFrame(T0.glide);T0.glide=null}var ix=tcIdx(),n=ix.length-1;
  if(reduceMotion()&&n>0)f=Math.round(f*n)/n;var v=Math.round(tcVOf(f)*100)/100;T0.lastTouch=performance.now();T0.slid.moves++;
  setTime("years",v,T0.by);var i=timeStop("years",v);if(T0.slid.stops[T0.slid.stops.length-1]!==i)T0.slid.stops.push(i);T0.slid.min=Math.min(T0.slid.min==null?99:T0.slid.min,v)}
/* let go: Calm settles on the nearest tick (a glide), Reduce Motion is already there */
function tcRelease(){var T0=ui.tc;if(!T0||!motionCalm())return;var ix=tcIdx(),n=ix.length-1,f=tcFracOf(timeState().years);tcGlide(ix[Math.round(f*n)],T0.by)}
/* a glide of the wall's time to v (by): 0.6-2 s by the stops it passes; Reduce Motion a cut. then() at its end */
function tcGlide(v,by,then){var TS=timeState(),from=TS.years,d=Math.abs(v-from),G0=TIME_RULES.glide_s,dur=reduceMotion()||d<0.01?0:Math.max(G0[0],Math.min(G0[1],d*0.4))*1000,t0=performance.now(),T0=ui.tc;
  if(T0&&T0.glide)cancelAnimationFrame(T0.glide);if(!dur){setTime("years",v,by);if(then)then();return}
  var step=function(now){var k=Math.min(1,(now-t0)/dur),e=k<0.5?4*k*k*k:1-Math.pow(-2*k+2,3)/2;setTime("years",Math.round((from+(v-from)*e)*1000)/1000,by);
    if(k<1){if(ui.tc)ui.tc.glide=requestAnimationFrame(step);else requestAnimationFrame(step)}else{if(ui.tc)ui.tc.glide=null;if(then)then()}};
  var id=requestAnimationFrame(step);if(T0)T0.glide=id}
/* ⌂ As painted: home, and the guide's line */
function tcHome(){var T0=ui.tc;if(!T0)return;T0.lastTouch=performance.now();feedback("tap");tcGlide(axisHome("years"),"home");if(T0.said.indexOf("tc_home_line")<0||T0.scene){T0.said.push("tc_home_line");say(TXT("tc_home_line"),function(){},function(){})}}
/* every reader follows the clock: the control's value, the scene's top bar, the wall */
on("timeChanged",function(){if(ui.tc)tcDraw();if(G.scene&&G.scene.phase==="slider")wsTop(true);worldKick()});
/* the track follows the pointer from its press (Unity: the Slider's PointerMove), its keys; ⌂ and Done */
ph.addEventListener("pointerdown",function(e){var t=e.target.closest&&e.target.closest('[data-tc="v"]');if(!t||!ui.tc)return;e.preventDefault();e.stopPropagation();
  var put=function(x){var r=ph.querySelector('.tc [data-tc="v"]').getBoundingClientRect();tcSet((x-r.left)/r.width,"drag")};put(e.clientX);
  var mv=function(ev){put(ev.clientX)},up=function(){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up);tcRelease()};document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);
ph.addEventListener("keydown",function(e){var t=e.target.closest&&e.target.closest('[data-tc="v"]');if(!t||!ui.tc)return;var n=Math.max(1,tcIdx().length-1),d={ArrowLeft:-TC_RULES.step,ArrowDown:-TC_RULES.step,ArrowRight:TC_RULES.step,ArrowUp:TC_RULES.step,Home:-9,End:9}[e.key];if(d==null)return;
  e.preventDefault();e.stopPropagation();
  // Reduce Motion snaps to the ticks: its arrows step a whole tick (a tenth would snap back to the same one)
  tcSet(tcFracOf(timeState().years)+(reduceMotion()&&Math.abs(d)<1?(d<0?-1:1):d)/n,"key");tcRelease();var k=ph.querySelector('.tc [data-tc="v"]');if(k)k.focus()},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('.tc [data-tc="home"],.tc [data-tc="done"]');if(!t||!ui.tc)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.tc==="home"){tcHome();return}feedback("tap");tcDone("done")},true);
/* the screen changes (a card opens, another screen): the ✦'s control closes and the wall goes home; a journey's is its scene's */
on("screenChanged",function(){if(ui.tc&&!ui.tc.scene&&(ui.view!=="main"||ui.stop!=="closed")){tcHide();timeHome("home")}});

/* ----- the ✦ menu: Through time (the wall on the phone, a Years axis with stops, no scene or control already open) ----- */
function tcOffered(){var A=axisOf("years");return!!A&&A.stops.length>1&&worldOn()&&ui.stop==="closed"&&!G.scene&&!ui.tc}
on("gb.items",function(out){if(!tcOffered())return out;var i=out.indexOf("view");out=out.slice();out.splice(i>=0?i+1:out.length,0,"time");return out});
on("gb.item",function(k){if(k==="time")return{title:TXT("tc_title"),line:TXT("tc_menu_line"),icon:"clock"}});
on("gb.go",function(k){if(k!=="time")return;tcShow({host:"menu",line:"tc_offer"});return true});

/* ----- the voice registry: the control's lines, each audience ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tc_offer","the offer"],["tc_home_line","As painted"]].forEach(function(x){V.add("world/time-control","Through time · "+x[1]+who,V.tx(x[0]))})})});

/* ----- Editor: Places › The wall › Time, in place (Unity WallTimeDefinition): each axis a foldout, its stops an accordion (a collapsed
   row: the date, the name, the importance, ▶ that moves the wall there), first the Automatic proposals (from the places' Built years,
   the Timeline blocks and the pictures), each with Accept · Hide ----- */
/* the wall's Timeline events, for the proposals: every card's Timeline block (the demo card's and the points'), each date and words */
function tmEvents(){var out=[],add=function(where,bl){(bl||[]).forEach(function(b){if(b.kind!=="timeline")return;var ev=b.c&&b.c.events||kindWords(b,"timeline").events||[];ev.forEach(function(e){out.push({date:e[0],text:e[1],src:where+" › "+b.id})})})};
  add("the Ribeira Palace",D.poi.card);Object.keys(POINTS).forEach(function(k){if(POINTS[k].card)add(POINTS[k].label,POINTS[k].card)});return out}
function tmProposals(){return timeProposals("years",{places:D.wall.pois,events:tmEvents(),media:D.media})}
var TM_FROM={built:"from a place's Built year",timeline:"from a Timeline block's date",media:"from what a picture depicts"};
edPart("wall:time",function(){var T0=D.wall.time,props=tmProposals(),TS=timeState();return fo("wall:time",'Time <span class="sub">· the wall\'s axes and their stops: where the wall rests, and what the time control offers</span>',null,function(){
  return rowRo("Through time",T0.axes.map(function(a){return L(a.name)+" ("+a.stops.length+" stops, home "+tmStopWords(a,a.home)+")"}).join(" · "),
      "The wall's one clock: every surface reads it (the scene's acts, the markers through time, the uses' When, the card's Timeline). A wall with no axis shows no time control. Unity: WallTimeDefinition, TimeState.")+
    T0.axes.map(function(a,ai){var b="D.wall.time.axes."+ai,yrs=a.kind==="years",vis=yrs?tcVisible():null;
      return fo("tm:"+a.id,esc(L(a.name))+' <span class="sub">· '+(yrs?"years, from "+esc(a.stops[0].date)+" to "+esc(tmStopWords(a,a.stops[a.stops.length-1].id)):"the day: "+a.stops.map(function(s){return esc(L(s.name))}).join(", "))+'</span>',null,function(){
        return row("Home",psel(b+".home",a.stops.map(function(s){return[s.id,tmStopWords(a,s.id)]})),yrs?"Where the wall rests: As painted, the panel's own date. ⌂ on the time control comes back here; a tour's end and a long pause too.":"The hour the wall rests at (the painting's daylight).")+
          (yrs?row("Automatic",props.length?props.map(function(p,pi){return'<div class="tm-prop"><span><b>'+esc(p.date)+'</b> · '+esc(L(p.name))+' <span class="sub">'+esc(TM_FROM[p.from])+'</span></span><button class="ubtn sm" type="button" data-tmacc="'+pi+'">Accept</button><button class="ubtn sm" type="button" data-tmhide="'+esc(p.id)+'">Hide</button></div>'}).join(""):note("Nothing to propose: every Built year, Timeline date and picture of this wall has its stop."),
            "Proposed from the places' Built years, the Timeline blocks' dates and the pictures' Depicts: a stop the wall's content implies. Accept adds it (importance 3: Expert sees it); Hide keeps it out of this list."):
            rowRo("Its stops on the wall","Dusk plays the Dusk moment (Experiences › Moments) and sets this axis while it plays; the dial and the night come later","The Day axis declared: dawn, morning, dusk, night. Every reader of the day reads it (the looks, the glows); a use's When may name its stops."))+
          a.stops.map(function(s,si){var sb=b+".stops."+si,hidden=vis&&vis.indexOf(s.id)<0,at=timeStop(a,TS[a.id])===si;
            return fo("tms:"+a.id+":"+s.id,(s.date?'<b>'+esc(s.date)+'</b> · ':"")+esc(L(s.name))+' <span class="sub">· importance '+esc(String(s.imp||1))+(hidden?" · hidden for this scope ("+(audienceNow()==="fun"?"Fun sees importance 1":"Quick sees 1-2")+")":"")+(a.home===s.id?" · home":"")+'</span> <button class="ubtn sm'+(at?" on":"")+'" type="button" data-tmgo="'+esc(a.id+"|"+si)+'" title="Move the wall\'s time here">▶</button>',null,function(){
              return(yrs?row("Date",kField('data-tmdate="'+esc(ai+"|"+si)+'" value="'+esc(s.date)+'" aria-label="Its date"'),"A year (1755), a decade (1580s), about a year (c. 1500), a span (1495-1505) or today: one date parser reads it ("+tmSpanWords(s.date)+").")+
                rowRo("It is","year "+(stopYear(s)!=null?Math.round(stopYear(s)):"?")+(s.scene?" · plays the scene "+s.scene:"")+(actOfAny(s.id)?" · an act of the earthquake's scene (its patches: On the wall › the scene's Acts)":"")+(s.from?" · accepted "+s.from:""),"What reads this stop: the markers through time (each place's Built and Lost), the scene's acts, the uses' When."):"")+
                row("Name",tmWords(ai,si,"name"),"What the time control and the guide call it, in every language.")+
                (yrs?row("Fun's words",tmWords(ai,si,"fun"),"Fun's own words for it, when they differ (Long ago, The big shake): words before numbers. Empty: its name."):"")+
                row("Importance",pseg(sb+".imp",["1","2","3"],["1","2","3"]),"Who sees it, as places do: Fun sees importance 1 (three ticks), Expert at a Quick visit 1-2, Expert every stop.")},4)}).join("")},3)}).join("")})});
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
  var p=tmProposals()[+t.dataset.tmacc];if(!p)return;var TS=timeState(),y=parseDate(p.date).y,A=axisOf("years"),i=A.stops.filter(function(s){var d=parseDate(s.date);return d&&d.y<y}).length,id=timeAccept(A,p);
  // the clock keeps its stop: a stop added before it moves its index on by one
  if(TS.years>=i)TS.years=Math.round((TS.years+1)*1000)/1000;emit("configChanged");emit("timeChanged",{axis:"years",v:TS.years,by:"editor"});renderAll(true);worldKick()},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.tmdate)return;e.stopImmediatePropagation();var q=t.dataset.tmdate.split("|"),s=D.wall.time.axes[+q[0]].stops[+q[1]];if(!s)return;
  s.date=String(t.value).trim();clearTimeout(ui.tmDateT);ui.tmDateT=setTimeout(function(){emit("configChanged");renderPhone(true);worldKick()},250)},true);
/* an Undo that adds or takes away a stop moves the stops' indices: the wall goes home rather than read another stop */
var TM_N=0;on("undo.applied",function(){var A=axisOf("years"),n=A?A.stops.length:0;if(TM_N&&n!==TM_N&&G.time)timeHome("editor");TM_N=n});
on("timeChanged",function(){var A=axisOf("years");TM_N=A?A.stops.length:0});
rowDemos(function(key){if(/^D\.wall\.time\./.test(key)||/^tx:tc_/.test(key))return{wall:true,wait:0,act:function(){if(!ui.tc)tcShow({host:"menu"})},ring:".tc"}});
