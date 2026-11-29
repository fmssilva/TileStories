/* Ask the guide's console scenes for the round 80 % · Play and extras (calls 178, 202; study _4.8 W5, G2-G6, J1, J2, V2, M1; _4.5 E8; Lab
   only), each through the developer's and the visitor's own controls:
   - tm_loupe: the ✦ menu's Time loupe, its Find what changed chip, the glass dragged by the finger from a corner onto the palace: inside
     it today's river front, and the arcades' change found once held;
   - tm_journey: "The city through time" is a journey whose stops are the scene's acts (its plan the acts' plan, second for second), On
     the wall it plays in the scene's frame; "The palace's three lives" plays as a film in the reel, the years sweeping to each stop;
   - tm_dayshow: A day in 1700 from dawn to night (the Day axis following the show's clock); Quick ends at dusk; Calm its stills, each at
     its hour; Reduce Motion the stills;
   - tm_guess: Guess the year, three guesses on the time control by presses on its track: right, close, right; the wall goes home after;
   - tm_ask: Ask about the view "Show me the palace before the earthquake" moves the wall to c. 1700, "What was here in 1600?" to 1600;
   - mp_two: Experiences › 6.0 › Shared play On, the preview bar's Add a phone: the second phone follows the wall's time and a show,
     a find ticks on both (once per phone), and a late joiner is offered the stops it missed. */
var PLSC={};
/* the years the wall passed through (tm_journey's film), as the clock moved */
on("timeChanged",function(e){if(PLSC.seen&&e&&e.axis==="years"){var A=axisOf("years"),id=A.stops[timeStop(A,e.v)].id;if(PLSC.seen.indexOf(id)<0)PLSC.seen.push(id)}});
function plsSetup(){ctsSetup();PLSC.k={lp:JSON.stringify(D.wall.time.loupe),len:P.profile.length,aud:P.profile.audience};mainLookAt(0.5,0.75);renderPhone(false)}
function plsEnd(r){if(ui.tl)tlClose();if(ui.guess)tgEnd();if(G.story)storyEnd("the scene");if(ui.tc)tcHide();timeHome("home");var k=PLSC.k||{};if(k.lp)D.wall.time.loupe=JSON.parse(k.lp);P.profile.length=k.len||"classic";P.profile.audience=k.aud||"expert";emit("profileChanged","audience");return ctsPut(r)}
/* a drag with the finger on the phone: pointerdown on el, moves in n steps to (x, y) phone px, pointerup */
function plsDrag(el,x,y,n){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,b=el.getBoundingClientRect(),x0=b.left+b.width/2,y0=b.top+b.height/2,x1=r.left+x*q,y1=r.top+y*q,o={bubbles:true,cancelable:true,pointerId:7,isPrimary:true};
  el.dispatchEvent(new PointerEvent("pointerdown",Object.assign({clientX:x0,clientY:y0},o)));for(var i=1;i<=(n||8);i++)ph.dispatchEvent(new PointerEvent("pointermove",Object.assign({clientX:x0+(x1-x0)*i/(n||8),clientY:y0+(y1-y0)*i/(n||8)},o)));
  ph.dispatchEvent(new PointerEvent("pointerup",Object.assign({clientX:x1,clientY:y1},o)))}

AGSCENES.push({id:"tm_loupe",where:"wall",label:"Through time · the time loupe: dragged by hand onto the palace, it shows today's river front and finds the arcades' change",
  q:T("nothing: opens ✦ › Time loupe, presses Find what changed, drags the glass onto the palace and holds it","nada: abre ✦ › Lupa do tempo, carrega em Descobrir o que mudou, arrasta a lupa para o paço e segura-a"),
  expect:T("The glass opens on Today; dragged onto the palace it shows today's square inside the circle, and held there the change is found (1 of 3).","A lupa abre em Hoje; arrastada para o paço mostra a praça de hoje dentro do círculo e, segurada, a mudança é encontrada (1 de 3)."),
  setup:function(){plsSetup();D.wall.time.loupe.on=true;D.wall.time.loupe.look="clear"},
  act:function(){var d={},bad=function(why){return plsEnd([false,why,d])};gbMenu(true);
    return gsWait(300).then(function(){if(!ph.querySelector('[data-gbgo="loupe"]'))return bad("the ✦ menu has no Time loupe");gsTap('[data-gbgo="loupe"]');return twUntil(function(){return!!ph.querySelector(".tlp")},3000)}).then(function(r){if(Array.isArray(r))return r;
      d.stop=ui.tl&&ui.tl.stop;tlDraw();var c=ph.querySelector('[data-tlgame="changed"]');if(!r||d.stop!=="today"||!c)return bad("the glass did not open on Today with its chip ("+JSON.stringify(d)+")");c.click();
      // from a corner, the glass dragged by the finger onto the palace's front
      var T0=ui.tl,c0=loupeCircle(T0.r+20,T0.r+130,ph.offsetWidth,ph.offsetHeight,audienceNow());T0.x=c0.x;T0.y=c0.y;tlDraw();d.from=[T0.x,T0.y];var s=waStub({sc:1}),B=waBox(s),P0=worldToScreen((B.x0+B.x1)/2,(B.y0+B.y1)/2);d.to=[Math.round(P0.x),Math.round(P0.y)];
      plsDrag(ph.querySelector(".tlp__glass"),P0.x,P0.y,10);return twUntil(function(){return ui.tl&&ui.tl.game&&ui.tl.game.found.indexOf("patch:today")>=0},6000)}).then(function(r){if(Array.isArray(r))return r;
      d.at=[ui.tl.x,ui.tl.y];d.drawn=TL.drawn;d.found=ui.tl.game.found.slice();d.count=(ph.querySelector(".tlp__count")||{}).textContent||"";
      if(!r||!d.drawn||d.drawn.stop!=="today"||Math.hypot(d.at[0]-d.to[0],d.at[1]-d.to[1])>40)return bad("the glass dragged onto the palace did not find its change ("+JSON.stringify(d)+")");
      return plsEnd([true,"the glass dragged from "+d.from.map(Math.round)+" to the palace "+d.to+": today inside it, the arcades' change found ("+d.count+")",d])})}});

AGSCENES.push({id:"tm_journey",where:"wall",label:"Through time · journeys: The city through time is the scene's acts (identical), on the wall in its frame; The palace's three lives as a film",
  q:T("nothing: plays the journeys from Experiences › 6.3","nada: toca as viagens de Experiências › 6.3"),
  expect:T("The city through time's stops are the acts, second for second, and it plays in the earthquake scene's frame; The palace's three lives plays in the reel, the years at c. 1500, the 1580s, 1755.","As paragens de A cidade ao longo do tempo são os atos, segundo a segundo, e toca na moldura da cena do terramoto; As três vidas do paço toca no rolo, os anos em c. 1500, 1580, 1755."),
  setup:function(){plsSetup()},
  act:function(){var d={},bad=function(why){return plsEnd([false,why,d])},m=momentById("through_time"),sc=(D.wall.scenes||[]).filter(function(x){return x.id==="quake1755"})[0];
    if(!m||m.stops!==sc.acts)return bad("the journey does not hold the scene's acts");var c=Object.assign(wsCtx(),{len:"classic"}),jp=journeyPlan(m,c,scenePlan),ap=actsPlan(sc,scenePlan(sc,c),c);
    d.journey=jp.stops.map(function(s){return s.key+" "+s.t0+"-"+s.t1}).join(", ");d.acts=ap.acts.map(function(a){return a.key+" "+a.t0+"-"+a.t1}).join(", ");if(d.journey!==d.acts||jp.len_s!==ap.len_s)return bad("the journey's plan is not the acts' ("+JSON.stringify(d)+")");
    wmStart(m,{way:"wall",why:"the scene"});d.scene=G.scene&&G.scene.sc.id;if(d.scene!=="quake1755")return bad("on the wall the journey did not play in the scene's frame");sceneEnd("aborted");
    var seen=PLSC.seen=[];wmStart(momentById("palace_lives"),{way:"film",why:"the scene"});d.story=G.story&&G.story.id;d.way=G.story&&G.story.way;if(d.story!=="journey:palace_lives"||d.way!=="film")return bad("the authored journey did not play as a film ("+JSON.stringify(d)+")");
    var iv=setInterval(function(){if(G.story&&G.story.step<G.story.steps.length-1&&!G.story.find)stGo(G.story.step+1)},1500);
    return twUntil(function(){return seen.indexOf("quake")>=0||!G.story},30000).then(function(){clearInterval(iv);PLSC.seen=null;d.seen=seen.join(",");
      if(seen.indexOf("y1500")<0||seen.indexOf("y1580")<0||seen.indexOf("quake")<0)return bad("the film did not sweep the years to its stops ("+JSON.stringify(d)+")");
      return plsEnd([true,"the acts' plan, second for second ("+d.acts+"); on the wall the scene's frame; the film's years "+d.seen,d])})}});

AGSCENES.push({id:"tm_dayshow",where:"wall",label:"Through time · A day in 1700: dawn to night on the wall (the Day axis follows the show), Quick ends at dusk, Calm and Reduce Motion its stills",
  q:T("nothing: plays A day in 1700 at Normal, then Quick, Calm and Reduce Motion","nada: toca Um dia em 1700 em Normal, depois Rápida, Calma e Reduzir movimento"),
  expect:T("Normal: dawn, morning, dusk and night pass as the show plays, and the day goes home at its end; Quick ends at dusk; Calm and Reduce Motion play its stills, each at its hour.","Normal: madrugada, manhã, fim do dia e noite passam durante o espetáculo, e o dia volta a casa no fim; a Rápida acaba ao fim do dia; Calma e Reduzir movimento tocam as imagens paradas, cada uma na sua hora."),
  setup:function(){plsSetup()},
  act:function(){var d={},bad=function(why){return plsEnd([false,why,d])};
    var run=function(len,motion){P.profile.length=len;twMotion(motion);JN.day=null;wmStart(momentById("day1700"),{why:"the scene"});if(G.scene)G.scene.speed=8;
      return twUntil(function(){return JN.day&&JN.day.done},40000).then(function(ok){var r={ok:ok,form:JN.day&&JN.day.form,seen:JN.day?Object.keys(JN.day.seen).join(","):"",home:timeState().day===axisHome("day")};twMotion("");return r})};
    return run("classic","").then(function(r){d.full=r;if(!r.ok||r.form!=="full"||r.seen!=="dawn,morning,dusk,night"||!r.home)return bad("Normal did not pass from dawn to night and home ("+JSON.stringify(d)+")");return run("quick","")}).then(function(r){if(Array.isArray(r))return r;d.quick=r;
      if(!r.ok||/night/.test(r.seen)||!/dusk/.test(r.seen))return bad("Quick did not end at dusk ("+JSON.stringify(d)+")");return run("classic","calm")}).then(function(r){if(Array.isArray(r))return r;d.calm=r;
      if(!r.ok||r.form!=="calm"||r.seen!=="dawn,morning,dusk,night")return bad("Calm did not play its stills at their hours ("+JSON.stringify(d)+")");return run("classic","reduced")}).then(function(r){if(Array.isArray(r))return r;d.rm=r;
      if(!r.ok||r.form!=="reduced"||r.seen!=="dawn,morning,dusk,night")return bad("Reduce Motion did not play its stills ("+JSON.stringify(d)+")");
      return plsEnd([true,"Normal "+d.full.seen+" then home; Quick "+d.quick.seen+"; Calm and Reduce Motion their stills at "+d.calm.seen,d])})}});

AGSCENES.push({id:"tm_guess",where:"wall",label:"Guess the year · three guesses on the time control's track: right, close, right; then home",
  q:T("nothing: opens ✦ › Guess the year and presses the track three times, then That's my guess","nada: abre ✦ › Adivinha o ano e carrega na faixa três vezes, depois em É o meu palpite"),
  expect:T("1758 for the arcades: right; 1600 for the Torreão (1580s): close, 11 years out; 1758 for the earthquake (1755): right, within 5 years; the wall goes home.","1758 para as arcadas: certo; 1600 para o Torreão (anos 1580): perto, 11 anos; 1758 para o terramoto (1755): certo, a menos de 5 anos; a parede volta a casa."),
  setup:function(){plsSetup()},
  act:function(){var d={v:[]},bad=function(why){return plsEnd([false,why,d])},years=[1758,1600,1758],i=0;gbMenu(true);
    return gsWait(300).then(function(){if(!ph.querySelector('[data-gbgo="guess"]'))return bad("the ✦ menu has no Guess the year");gsTap('[data-gbgo="guess"]');return twUntil(function(){return ui.guess&&ui.tc&&ph.querySelector("[data-tgcheck]")},3000)}).then(function nx(r){if(Array.isArray(r))return r;
      if(!r)return bad("question "+(i+1)+" did not show with the control ("+JSON.stringify(d)+")");var v=timeVOf("years",years[i]);tcTap(tcFracOf(v));
      return twUntil(function(){return!ui.tc||!ui.tc.glide},4000).then(function(){gsTap("[data-tgcheck]");return twUntil(function(){return ui.guess&&ui.guess.verdict},2000)}).then(function(ok){if(!ok)return bad("no verdict for guess "+(i+1));
        d.v.push(ui.guess.verdict.verdict+" "+ui.guess.verdict.off);i++;gsTap("[data-tgnext]");if(i>=3)return twUntil(function(){return!ui.guess},2000);return twUntil(function(){return ui.guess&&ui.guess.phase==="ask"&&ui.tc&&ph.querySelector("[data-tgcheck]")},3000).then(nx)})}).then(function(r){if(Array.isArray(r))return r;
      d.home=!timeAway();if(d.v.join(",")!=="right 0,close 11,right 3"||!d.home)return bad("the three guesses did not score right, close, right, or the wall did not go home ("+JSON.stringify(d)+")");
      return plsEnd([true,"three guesses: "+d.v.join(" · ")+" (years out); home after",d])})}});

AGSCENES.push({id:"tm_ask",where:"wall",label:"Ask through time · \"Show me the palace before the earthquake\" moves the wall to c. 1700; \"What was here in 1600?\" to 1600",
  q:T("Show me the palace before the earthquake. · What was here in 1600?","Mostre-me o paço antes do terramoto. · O que havia aqui em 1600?"),
  expect:T("The wall at today goes back to c. 1700 (as painted), the control opens on it and the guide says so; then to 1600, between the stops.","A parede em hoje volta a c. 1700 (como foi pintada), o controlo abre e o guia di-lo; depois a 1600, entre as paragens."),
  setup:function(){plsSetup();setTime("years",stopIndex("years","today"),"visitor")},
  act:function(){var d={},bad=function(why){return plsEnd([false,why,d])};camAsk("Show me the palace before the earthquake");
    return twUntil(function(){return timeStop("years",timeState().years)===stopIndex("years","c1700")&&!(ui.tc&&ui.tc.glide)},5000).then(function(ok){d.a1=G.cam.answer;d.by=timeState().by;
      if(!ok||d.by!=="ask"||!/1700/.test(d.a1||""))return bad("Ask did not move the wall to c. 1700 ("+JSON.stringify(d)+")");camAsk("What was here in 1600?");
      return twUntil(function(){return Math.abs(timeYear("years",timeState().years)-1600)<1&&!(ui.tc&&ui.tc.glide)},5000)}).then(function(ok){if(Array.isArray(ok))return ok;d.a2=G.cam.answer;d.y=timeYear("years",timeState().years);
      if(!ok||!/1600/.test(d.a2||""))return bad("Ask did not move the wall to 1600 ("+JSON.stringify(d)+")");
      return plsEnd([true,"“"+d.a1+"” · “"+d.a2+"”",d])})}});

AGSCENES.push({id:"mp_two",where:"wall",label:"Several phones (Lab only) · Add a phone: the second phone follows the time and a show; a find ticks on both, once per phone; the late joiner",
  q:T("nothing: sets Shared play On, presses Add a phone, moves the time, starts a show, finds a change; then a phone joins at stop 4","nada: liga a Partilha, carrega em Juntar um telemóvel, move o tempo, começa um espetáculo, encontra uma mudança; depois um telemóvel junta-se na paragem 4"),
  expect:T("The second frame's wall follows to 1758 and plays the same show; the find ticks on it once; a phone joining at stop 4 is offered the first three on the bench.","A parede da segunda moldura segue para 1758 e toca o mesmo espetáculo; a descoberta conta lá uma vez; um telemóvel que se junta na paragem 4 recebe a oferta das três primeiras no banco."),
  setup:function(){plsSetup();PLSC.sh=D.app.shared.on;D.app.shared.on=true;SP.finds={};SP.log=[];spRepaintBar()},
  act:function(){var d={},F=null,W=function(){return F&&F.contentWindow},bad=function(why){var f=document.querySelector(".lab-phone2");if(f)f.remove();D.app.shared.on=PLSC.sh;spRepaintBar();return plsEnd([false,why,d])},
      add=function(){var b=document.querySelector('#ptool [data-pt="addPhone"]');if(!b)return null;b.click();return document.querySelector(".lab-phone2")};
    F=add();if(!F)return bad("the preview bar has no Add a phone");
    var S2=function(){var w=W();return w&&w.labPhone2?w.labPhone2.state():null};
    return twUntil(function(){return!!(S2()&&SP.peers.phone2)},60000).then(function(ok){if(!ok)return bad("the second phone did not join");
      setTime("years",stopIndex("years","rebuild"),"visitor");return twUntil(function(){return S2().years===stopIndex("years","rebuild")},5000)}).then(function(ok){if(Array.isArray(ok))return ok;d.time=S2().years;if(!ok)return bad("the second phone's wall did not follow the time");
      timeHome("home");wmStart(momentById("alive"),{why:"the scene"});return twUntil(function(){return S2().scene==="alive"},6000)}).then(function(ok){if(Array.isArray(ok))return ok;d.show=!!ok;if(G.scene)sceneEnd("the scene");if(!ok)return bad("the second phone did not play the show");
      var w=W();w.labPhone2.loupe("changed");emit("tl.found","patch:today");emit("tl.found","patch:today");return twUntil(function(){return S2().found.indexOf("patch:today")>=0},4000).then(function(ok2){
        d.finds=(S2().finds["patch:today"]||[]).join(",");d.sent=SP.log.filter(function(x){return x.out==="event"&&x.what==="find"}).length;w.labPhone2.close();if(!ok2||d.sent!==1||d.finds!=="phone1")return bad("the find did not tick once on the second phone ("+JSON.stringify(d)+")");
        // the late joiner: a route at its fourth stop, then a new phone joins
        F.remove();rtStart("wall_tour",{why:"the scene",from:"start"});if(!ui.route)return bad("no route started");ui.route.i=3;emit("route.stop");F=add();if(!F)F=add();
        return twUntil(function(){var x=S2();return!!(x&&x.join)},60000)})}).then(function(ok){if(Array.isArray(ok))return ok;var x=S2();d.join=x&&x.join?x.join.line:"";d.missed=x&&x.join?x.join.missed:0;
      if(!ok||!/stop 4/.test(d.join)||d.missed!==3)return bad("the late joiner was not offered the stops it missed ("+JSON.stringify(d)+")");
      if(ui.route)rtEndRoute("the scene");if(G.on)stopTour();F.remove();D.app.shared.on=PLSC.sh;spRepaintBar();
      return plsEnd([true,"the second phone at "+d.time+" with the first, the show in sync, the find ticked once ("+d.finds+"), the joiner: “"+d.join+"”",d])})}});
