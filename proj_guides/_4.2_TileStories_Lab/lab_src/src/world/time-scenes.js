/* The city through time and the show for everyone, tested in the prototype (round P10.9; study _4.5 E3, E2, call 174; Lab only): the
   console's scenes press what the developer presses. ct_acts plays the 1755 step's scene (its four acts, the rebuilding line, the time
   slider dragged back to c. 1700, Done; then Calm's four stills); ws_film takes the show at A tour of the wall's end "On your phone"
   (the rest view glides to the ships, the bells and the square, and ends on the palace); ws_ar starts it from the ✦ menu "On the wall"
   (the good spot: stepped back with the zoom-out key and to the side with the arrow keys; the aim target on the ships, then the bells);
   ws_quick ends a Quick tour with the 45 s show; hero_wall plays the heroes' drafts (the living quay, the door over its cover patch,
   the palace's colour along the grid), each labelled. Round B1: tm_grow, tm_home, tm_fun, tm_cue and tm_editor (the wall's time, at the end). */
var CTSC={};
/* the scene's own setup on top of the moments' (world/moment-scenes.js wmsSetup): the visit's way to watch forgotten */
/* (and the solemn scene's quiet minutes before a show, so each scene starts as a fresh visit) */
function ctsSetup(){wmsSetup();CTSC.way=sgMem().showWay;sgMem().showWay="";CTSC.zb=D.app.main.zoom.buttons;CTSC.sol=sgMem().solemnEnd;sgMem().solemnEnd=0}
function ctsPut(r){sgMem().showWay=CTSC.way;sgMem().solemnEnd=CTSC.sol||0;D.app.main.zoom.buttons=CTSC.zb;ph.dispatchEvent(new PointerEvent("pointerleave"));return wmsPut(r)}
/* a key the developer presses with the pointer over the phone (world's keyboard twins: - steps back, the arrows step to the side) */
function ctsKey(k){ph.dispatchEvent(new PointerEvent("pointerenter"));document.dispatchEvent(new KeyboardEvent("keydown",{key:k,bubbles:true,cancelable:true}))}
/* A tour of the wall played to its last stop's end (the other stops skipped as seen): the finale's offer */
function ctsTourEnd(){rtStart("wall_tour",{why:"the scene",from:"start",pose:true});return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},15000).then(function(ok){if(!ok)return false;
  var R=ui.route,cur=R.stops[R.i].place;R.stops.forEach(function(s){if(s.place!==cur)R.state=routeReduce(R.state,{type:"skip",id:s.place,how:"seen"},rtCtx(R,rtHere()))});
  rtsEnd();return twUntil(function(){return G.scene&&G.scene.sc.kind==="show"&&G.scene.phase==="offer"&&G.scene.at},40000)/* 40 s: since Stories 80 % the tour's end plays the weave's callback (about 10 s) before the show's offer and its line */})}
/* the slider's track pressed at a share of its width (the visitor's drag ends there) */
function ctsSlide(el,f){var r=el.getBoundingClientRect(),o={bubbles:true,cancelable:true,composed:true,pointerId:53,pointerType:"touch",isPrimary:true,clientX:r.left+r.width*f,clientY:r.top+r.height/2};
  el.dispatchEvent(new PointerEvent("pointerdown",o));document.dispatchEvent(new PointerEvent("pointerup",o))}
function ctsChips(){return[].map.call(ph.querySelectorAll('[data-ws="show"],[data-ws="film"],[data-ws="wall"],[data-ws="tell"]'),function(x){return x.dataset.ws}).join()}

AGSCENES.push({id:"ct_acts",where:"wall",label:"The city through time · the 1755 step's scene: c. 1700, the quake, the rebuilding, today on the palace; the slider back to c. 1700; Calm's four stills",
  q:T("nothing: starts the palace's tour at its 1755 step, presses Show me, drags the years slider back to c. 1700 and presses Done; then at Calm plays it again",
    "nada: começa a visita do paço no passo de 1755, carrega em Mostra-me, arrasta o seletor dos anos até c. 1700 e carrega em Pronto; depois em Calma toca outra vez"),
  expect:T("The wall c. 1700 with its line, the earthquake, then on the palace's front the Praça do Comércio's arcades rise tile by tile (Reconstruction at the top) with the rebuilding line, then today's square fades in. The years slider appears; at c. 1700 the palace is back. At Calm: four stills, one an act.",
    "A parede c. 1700 com a sua frase, o terramoto, depois na frente do paço as arcadas da Praça do Comércio sobem azulejo a azulejo (Reconstituição em cima) com a frase da reconstrução, depois a praça de hoje aparece. Surge o seletor dos anos; em c. 1700 o paço volta. Em Calma: quatro imagens, uma por ato."),
  setup:function(){wmsSetup()},
  act:function(){var d={labels:{}},bad=function(why){return wmsPut([false,why,d])};wsDemo();twUntil(function(){return!!ui.wt},4000).then(function(){if(ui.wt)wtPose(wtPlace())});
    return twUntil(function(){return G.scene&&!G.scene.sc.kind&&G.scene.phase==="offer"&&ph.querySelector('[data-ws="show"]')},40000).then(function(r){if(!r)return bad("the 1755 step offered no scene");d.len=G.scene.plan.len_s;d.acts=G.scene.plan.acts.map(function(a){return a.key});
      if(d.acts.join()!=="c1700,quake,rebuild,today")return bad("the plan's acts are not the four in order ("+d.acts+")");gsTap('[data-ws="show"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},4000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Show me did not play it");
      G.scene.speed=6;var w=setInterval(function(){var s=G.scene;if(!s||!s.plan.acts)return;var k=actAt(s.plan,s.t);if(k>=0){var key=s.plan.acts[k].key,t=ph.querySelector(".ws-top");if(t&&!d.labels[key])d.labels[key]=t.textContent}},60);
      return twUntil(function(){return G.scene&&G.scene.phase==="slider"},60000).then(function(ok){clearInterval(w);return ok})}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;if(!r)return bad("the slider did not follow the acts ("+(s&&s.phase)+")");
      d.seen=s.actsSeen;d.k=s.actKSeen;d.said=Object.keys(s.said);if(d.seen.join()!=="c1700,quake,rebuild,today")return bad("the acts did not play in order ("+d.seen+")");
      if(!(d.k.rebuild>=1&&d.k.today>=1))return bad("the rebuilding or today did not draw on the region ("+JSON.stringify(d.k)+")");
      if(!/Reconstruction/.test(d.labels.rebuild||"")||!/1758/.test(d.labels.rebuild||""))return bad("act 3 has no label at the top ("+JSON.stringify(d.labels)+")");
      if(!d.said.some(function(t){return/Pombal/.test(t)})||!d.said.some(function(t){return/Today the Praça|today's city/.test(t)}))return bad("the rebuilding's or today's line was not said ("+d.said.join(" | ")+")");
      var rg=ph.querySelector('.tc [data-tc="v"]');if(!rg)return bad("no time control on the phone");d.v0=timeState().years;ctsSlide(rg,0);return tmsSettle().then(function(){return gsWait(300)}).then(function(){d.v=timeState().years;d.at=s.actK;d.top=(ph.querySelector(".ws-top")||{}).textContent||"";
        if(d.v!==stopIndex("years","c1700")||d.at.a!=="c1700"||d.at.k!==0||!/c\. 1700/.test(d.top))return bad("the slider did not take the region back to c. 1700 ("+JSON.stringify({v:d.v,at:d.at,top:d.top})+")");
        gsTap('.tc [data-tc="done"]');return twUntil(function(){return!G.scene||G.scene!==s},3000)})}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Done did not close the slider");d.last=G.sceneLast.acts;
      sceneEnd("aborted");if(G.on)stopTour();twMotion("calm");wsDemo();twUntil(function(){return!!ui.wt},4000).then(function(){if(ui.wt)wtPose(wtPlace())});return twUntil(function(){return G.scene&&G.scene.phase==="offer"&&ph.querySelector('[data-ws="show"]')},40000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("the scene was not offered at Calm");
      gsTap('[data-ws="show"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},4000)}).then(function(r){if(Array.isArray(r))return r;var p=G.scene.plan;d.calm=p.stills.map(function(x){return x.key});
      if(p.form!=="calm"||d.calm.join()!=="before,cracks,arcades,today")return bad("Calm's stills are not one an act ("+p.form+": "+d.calm+")");G.scene.t=(p.stills[2].t0+p.stills[2].t1)/2;
      return gsWait(400).then(function(){d.calmAt=G.scene&&G.scene.actK&&G.scene.actK.still;twMotion("");if(d.calmAt!=="arcades")return bad("Calm's third still did not draw the arcades ("+d.calmAt+")");
        return wmsPut([true,"acts "+d.seen.join(" → ")+" ("+d.len+" s), act 3's label “"+d.labels.rebuild+"”, the rebuilding and today's lines said; the slider back to c. 1700 ("+d.top+"), Done; Calm: "+d.calm.join(", "),d])})})}});

AGSCENES.push({id:"ws_film",where:"wall",label:"The show for everyone · at A tour of the wall's end: the two ways and Not now; On your phone: the show's span, then the ships, the bells, the square, ending on the palace",
  q:T("nothing: plays A tour of the wall to its end at Normal and presses On your phone, like a film",
    "nada: toca Uma volta à parede até ao fim em Normal e carrega em No telemóvel, como um filme"),
  expect:T("At the tour's end Azu offers the show with three chips: On your phone, like a film · On the wall · Not now. On your phone: the show's span shows (from its first part to the palace), then the view glides to the ships, the bells and the square as each plays, and ends on the palace in light; the camera comes back after.",
    "No fim da visita o Azu oferece o espetáculo com três botões: No telemóvel, como um filme · Na parede · Agora não. No telemóvel: aparece o troço do espetáculo (da primeira parte ao paço), depois a vista desliza para os barcos, os sinos e o largo à medida que tocam, e acaba no paço à luz; a câmara volta depois."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return ctsPut([false,why,d])};
    return ctsTourEnd().then(function(r){if(!r)return bad("the tour's end offered no show ("+(ui.route&&ui.route.showWhy||"")+")");d.chips=ctsChips();if(d.chips!=="film,wall,tell")return bad("the offer's chips are not the two ways and Not now ("+d.chips+")");
      d.cam0=[ui.camX,ui.camY,ui.camZoom];gsTap('[data-ws="film"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},4000)}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;if(!r)return bad("On your phone did not play it");
      d.way=s.way;d.kept=sgMem().showWay;d.z0=Math.round(ui.camZoom*100)/100;d.film=ph.classList.contains("wch-film");var v0=wchView(),sp0=s.span;d.view=[Math.round(v0.x0),Math.round(v0.x1)];d.span=[Math.round(sp0.x0),Math.round(sp0.x1)];
      // call 177 b: the opening frames the show's span (its first part to the palace), not the whole wall: the view holds it, and no more than a fifth wider
      if(d.way!=="film"||d.kept!=="film"||!d.film||!(v0.x0<=sp0.x0+2&&v0.x1>=sp0.x1-2)||(v0.x1-v0.x0)>(sp0.x1-sp0.x0)*1.2+2)return bad("the film did not open on the show's span ("+JSON.stringify(d)+")");
      d.shots=s.shots.map(function(x){return x.uses.join("+")});s.speed=6;// (the scene wrapped: a finale's scene carries a then of its own, which a promise would take for a thenable)
      return twUntil(function(){return!G.scene||G.scene!==s||G.scene.phase!=="play"},40000).then(function(){return{s:s}})}).then(function(w){if(Array.isArray(w))return w;var s=w.s;
      d.seen=(s.filmSeen||[]).map(function(i){return i<0?"wall":d.shots[i]});var has=function(re){return d.seen.some(function(x){return re.test(x)})};
      if(!has(/rp2/)||!has(/tw3|dc2/)||!has(/sq1/))return bad("the film did not glide to the ships, the bells and the square ("+d.seen.join(" | ")+")");if(!/rp5/.test(d.seen[d.seen.length-1]))return bad("the film did not end on the palace ("+d.seen.join(" | ")+")");
      if(G.scene)sceneEnd("aborted");d.cam1=[ui.camX,ui.camY,ui.camZoom];if(Math.abs(d.cam1[2]-d.cam0[2])>0.01)return bad("the camera did not come back ("+d.cam0+" → "+d.cam1+")");
      return ctsPut([true,"the offer's chips "+d.chips+"; On your phone: the show's span ("+d.span.join("-")+", the view "+d.view.join("-")+"), then "+d.seen.join(" → ")+"; the way kept for the visit, the camera back",d])})}});

AGSCENES.push({id:"ws_ar",where:"wall",label:"The show for everyone · from the ✦ menu On the wall: the good spot (back and to the side), then the aim target on the ships, then the bells",
  q:T("nothing: opens the ✦ menu, presses The wall comes alive, then On the wall; steps back with the zoom-out key and to the side with the arrow keys",
    "nada: abre o menu ✦, carrega em A parede ganha vida e depois em Na parede; recua com a tecla de afastar e vai para o lado com as setas"),
  expect:T("Azu asks how to watch; On the wall: he asks you to step back and to the side, a meter shows how much of the wall is in view; at the spot he says so and the show starts. A pilot's sight sits on the ships, then moves to the bells (an arrow at the edge when it is off the screen).",
    "O Azu pergunta como ver; Na parede: pede para recuar e ir para o lado, um medidor mostra quanto da parede está à vista; no sítio certo diz-o e o espetáculo começa. Uma mira fica nos barcos e depois passa para os sinos (uma seta na borda quando está fora do ecrã)."),
  setup:function(){ctsSetup()},
  act:function(){var d={keys:0},bad=function(why){return ctsPut([false,why,d])};gbMenu(true);
    return gsWait(300).then(function(){var b=ph.querySelector('[data-gbgo="mo:alive"]');if(!b)return bad("the ✦ menu has no show");gsTouch(b);return twUntil(function(){return G.scene&&G.scene.phase==="offer"&&ph.querySelector('[data-ws="wall"]')},6000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the ✦ menu did not ask the way");d.chips=ctsChips();gsTap('[data-ws="wall"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"&&G.scene.hold==="spot"&&ph.querySelector(".wch-spot")},4000)}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;
      if(!r)return bad("On the wall did not start the good spot");d.fit0=s.spot.g.fit;d.say0=s.spot.g.say;if(d.say0!=="back")return bad("the good spot did not ask to step back first ("+JSON.stringify(s.spot.g)+")");
      // step back (the zoom-out key), then to the side (the arrow keys), as the meter says
      return(function step(n){var g=G.scene&&G.scene.spot&&G.scene.spot.g;if(!G.scene||G.scene.hold!=="spot"||n>40)return Promise.resolve();d.keys++;ctsKey(g.say==="back"?"-":g.side==="left"?"ArrowLeft":"ArrowRight");return gsWait(160).then(function(){return step(n+1)})})(0).then(function(){return twUntil(function(){return G.scene&&!G.scene.hold},12000)})}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;
      if(!r||!s)return bad("the good spot was not reached ("+JSON.stringify(s&&s.spot&&s.spot.g)+", "+d.keys+" keys)");d.spot={done:s.spot.done,said:s.spot.said,fit:s.spot.g.fit};if(s.spot.said[0]!=="sw_spot_back"||s.spot.done!=="the good spot")return bad("the good spot's words did not lead there ("+JSON.stringify(d.spot)+")");
      return twUntil(function(){return s.aim.i>=0&&ph.querySelector(".wch-aim")},4000).then(function(){var sh=s.shots[s.aim.i],a=ph.querySelector(".wch-aim");d.first=sh&&sh.uses.join("+");d.aimAt=a&&[parseFloat(a.style.left),parseFloat(a.style.top)];
        var b=sh&&sh.box,P=b&&worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2);d.target=P&&[Math.round(P.x),Math.round(P.y)];if(!/rp2/.test(d.first||"")||!d.aimAt||Math.hypot(d.aimAt[0]-P.x,d.aimAt[1]-P.y)>2)return bad("the aim target is not on the ships ("+JSON.stringify(d)+")");
        s.speed=5;return twUntil(function(){return s.aim.i>=1},12000)})}).then(function(r){if(Array.isArray(r))return r;var s=G.scene;if(!r||!s)return bad("the aim target did not move on");var sh=s.shots[s.aim.i];d.second=sh.uses.join("+");d.said=s.aim.said;
      if(!/tw3|dc2/.test(d.second))return bad("the aim target did not move to the bells ("+d.second+")");var a=ph.querySelector(".wch-aim"),ar=ph.querySelector(".wch-arrow");d.off=!!(a&&a.classList.contains("is-off"));d.arrow=!!ar;if(d.off&&!d.arrow)return bad("the bells are off the screen and no arrow points to them");
      if(G.scene)sceneEnd("aborted");return ctsPut([true,"the ✦ menu asked "+d.chips+"; On the wall: “step back” at "+Math.round(d.fit0*100)+" %, "+d.keys+" keys to "+Math.round(d.spot.fit*100)+" % ("+d.spot.said.join(", ")+"); the aim on "+d.first+", then "+d.second+(d.off?" (off the screen, its arrow)":""),d])})}});

AGSCENES.push({id:"ws_quick",where:"wall",label:"The show for everyone · a Quick tour of the wall ends with the 45 s show",
  q:T("nothing: plays A tour of the wall to its end at Quick and presses On your phone, like a film",
    "nada: toca Uma volta à parede até ao fim em Rápida e carrega em No telemóvel, como um filme"),
  expect:T("At the Quick tour's end Azu offers the show, \"About 45 seconds\", and it plays its 45 s form.","No fim da visita Rápida o Azu oferece o espetáculo, \"Cerca de 45 segundos\", e toca a sua forma de 45 s."),
  setup:function(){ctsSetup();P.profile.length="quick";emit("profileChanged","length")},
  act:function(){var d={},bad=function(why){return ctsPut([false,why,d])};
    return ctsTourEnd().then(function(r){if(!r)return bad("the Quick tour's end offered no show ("+(ui.route&&ui.route.showWhy||"")+")");var s=G.scene;d.said=Object.keys(s.said);d.len=s.plan.len_s;
      if(d.len!==45||!d.said.some(function(t){return/About 45 seconds/.test(t)}))return bad("the offer is not the 45 s show ("+d.len+": "+d.said.join(" | ")+")");gsTap('[data-ws="film"]');return twUntil(function(){return G.scene&&G.scene.phase==="play"},4000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r)return bad("the 45 s show did not play");d.parts=G.scene.plan.parts.length;d.last=G.scene.plan.parts[d.parts-1].t0;sceneEnd("aborted");return ctsPut(d.last<45?[true,"Quick's tour ends with the show offered “"+d.said[d.said.length-1]+"”, its "+d.parts+" parts in 45 s (the last at "+d.last+" s)",d]:[false,"a part starts after 45 s",d])})}});

AGSCENES.push({id:"hero_wall",where:"wall",label:"The heroes' drafts on the wall · the living quay, the door over its cover patch, the palace's colour along the grid, each labelled",
  q:T("nothing: frames the quay, the Twin-tower church's door and the palace, and plays each one's draft",
    "nada: enquadra o cais, a porta da Igreja das torres gémeas e o paço, e toca o rascunho de cada um"),
  expect:T("The quay moves (Animated with AI); the church's door opens over plain wall, its patch's outline hidden by the wall's grain (Reconstruction · AI); the palace turns to colour tile by tile along the grid (Reconstruction · AI).",
    "O cais mexe (Animado com IA); a porta da igreja abre-se sobre parede lisa, o contorno do remendo escondido pelo grão da parede (Reconstituição · IA); o paço ganha cor azulejo a azulejo pela grelha (Reconstituição · IA)."),
  setup:function(){wmsSetup()},
  act:function(){var d={},bad=function(why){return wmsPut([false,why,d])},frame=function(b,z){mmFrame(b,z);return gsWait(300)},lab=function(id){var e=ph.querySelector('[data-whlabel="'+id+'"]');return e?e.textContent.replace(/\s+/g," ").trim():""};
    return frame([190,380,400,441.5],1.6).then(function(){lifeFire("rp3","the scene");return twUntil(function(){var v=(lifeHostNow().video||[]).filter(function(x){return x.id==="h4_quay_living"})[0];return v&&v.drawn>2&&lab("rp3")},20000)}).then(function(r){d.quay={rung:(WH.rung.rp3||{}).rung,label:lab("rp3")};
      if(!r||d.quay.rung!=="file"||!/Animated/.test(d.quay.label))return bad("the living quay did not play its draft with its label ("+JSON.stringify(d.quay)+")");
      return frame([515,325,555,370],2.6).then(function(){lifeFire("tw4","the scene");return twUntil(function(){var x=lifeNow().filter(function(q){return q.id==="tw4"})[0];return x&&x.env>=0.99&&lab("tw4")},8000)})}).then(function(r){if(Array.isArray(r))return r;d.door={rung:(WH.rung.tw4||{}).rung,label:lab("tw4")};
      if(!r||!/Reconstruction/.test(d.door.label))return bad("the door did not open over its cover patch with its label ("+JSON.stringify(d.door)+")");
      return frame([280,273,500,397],1.4).then(function(){lifeFire("rp6","the scene");d.env=[];var w=setInterval(function(){var x=lifeNow().filter(function(q){return q.id==="rp6"})[0];if(x)d.env.push(x.env)},80);return twUntil(function(){var x=lifeNow().filter(function(q){return q.id==="rp6"})[0];return x&&x.env>=0.99&&lab("rp6")},10000).then(function(ok){clearInterval(w);return ok})})}).then(function(r){if(Array.isArray(r))return r;
      d.colour={label:lab("rp6"),partial:d.env.filter(function(v){return v>0.05&&v<0.95}).length};if(!r||!/Reconstruction/.test(d.colour.label)||!/AI/.test(d.colour.label)||d.colour.partial<2)return bad("the palace's colour did not reveal along the grid with its label ("+JSON.stringify(d.colour)+")");
      return wmsPut([true,"the quay: its draft (“"+d.quay.label+"”); the door: “"+d.door.label+"”; the palace's colour: "+d.colour.partial+" frames of the reveal, “"+d.colour.label+"”",d])})}});

/* ----- round B1 (calls 178, 181; study _4.8 W1, W3): the wall's time through its controls: the ✦ menu's Through time, the time control's
   track, ⌂ As painted, the Editor's Time. tm_grow drags the years 1147 → 1755 → today (the markers wait, appear, take the Lost look);
   tm_home returns to c. 1700; tm_fun shows Fun's three ticks; tm_cue a use with a When shows and hides; tm_editor accepts a proposal ----- */
/* the control opened as the visitor opens it: the ✦'s menu, its Through time row */
function tmsOpen(){gbMenu(true);return gsWait(300).then(function(){var r=ph.querySelector('[data-gbgo="time"]');if(!r)return false;gsTap('[data-gbgo="time"]');return twUntil(function(){return!!ph.querySelector('.tc [data-tc="v"]')},3000)})}
/* the track pressed at a tick (its index among the control's ticks): the sweep runs to it (round B2), then a wait for the markers' pops */
function tmsTick(j){var el=ph.querySelector('.tc [data-tc="v"]'),n=Math.max(1,tcTicks().length-1);if(!el)return gsWait(0).then(function(){return false});ctsSlide(el,j/n);return tmsSettle().then(function(){return gsWait(600)}).then(function(){return true})}
/* the sweep running ends (a tap, ⌂, a highlight) */
function tmsSettle(){return gsWait(50).then(function(){return twUntil(function(){return!G.timeGlide},6000)})}
/* each place's marker now (world.placeTime: its state and its alpha) */
function tmsMarks(){var now=performance.now()/1000,o={};D.wall.pois.forEach(function(p){var t=twlPlace(p,now);o[p.id]=t?{st:t.state,a:Math.round(t.a*100)/100,gone:t.gone,tag:t.tag}:null});return o}
function tmsShown(m){return Object.keys(m).filter(function(k){return m[k]&&m[k].a>0.5}).length}
function tmsEnd(r){if(ui.tc)tcHide();timeHome("home");return wmsPut(r)}

AGSCENES.push({id:"tm_grow",where:"wall",label:"Through time · the city grows: the ✦ menu's Through time, the track dragged to 1147, 1755 and today; the markers wait, appear and take the Lost look",
  q:T("nothing: opens Through time from the ✦ menu and drags the years to 1147, then 1755, then today",
    "nada: abre Através do tempo no menu ✦ e arrasta os anos até 1147, depois 1755, depois hoje"),
  expect:T("At 1147 only Castle Hill and the place with no year show; by 1755 every place stands and the struck ones show their condition; today the palace, the Twin-tower church and the Arched gate are hollow, “until 1755” by their names.",
    "Em 1147 só aparecem a Colina do Castelo e o lugar sem ano; em 1755 todos os lugares estão de pé e os atingidos mostram o seu estado; hoje o paço, a Igreja das duas torres e a Porta em arco estão vazados, com “até 1755” junto ao nome."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])},ids;
    return tmsOpen().then(function(ok){if(!ok)return bad("the ✦ menu has no Through time, or it opened no control");ids=tcTicks();d.ticks=ids.join();if(ids.length!==7)return bad("Expert's control has not every stop ("+d.ticks+")");return tmsTick(0)}).then(function(r){if(Array.isArray(r))return r;
      d.y0=timeYear("years",timeState().years);d.m0=tmsMarks();d.n0=tmsShown(d.m0);d.v0=(ph.querySelector(".tc .ts-slider__value")||{}).textContent;
      if(d.y0!==1147||d.m0.domed_church.a>0.05||d.m0.ribeira_palace.a>0.05||!(d.m0.castle_hill.a>0.95)||!(d.m0.arcaded_house.a>0.95)||!/1147/.test(d.v0))return bad("at 1147 the places not built yet still show ("+JSON.stringify({y:d.y0,v:d.v0,m:d.m0})+")");
      return tmsTick(ids.indexOf("quake"))}).then(function(r){if(Array.isArray(r))return r;d.m1=tmsMarks();d.n1=tmsShown(d.m1);
      if(d.n1!==D.wall.pois.length||d.m1.ribeira_palace.st!=="struck"||d.m1.twin_tower_church.st!=="struck")return bad("at 1755 the city is not all there, its struck places not struck ("+JSON.stringify(d.m1)+")");
      return tmsTick(ids.length-1)}).then(function(r){if(Array.isArray(r))return r;d.m2=tmsMarks();var g=["ribeira_palace","twin_tower_church","arched_gate"];
      if(!g.every(function(k){return d.m2[k].st==="gone"&&d.m2[k].gone&&/1755/.test(d.m2[k].tag)})||d.m2.castle_hill.st==="gone")return bad("today the lost places have not the Lost look ("+JSON.stringify(d.m2)+")");
      d.by=timeState().by;if(d.by!=="visitor")return bad("the control did not move the clock as the visitor's ("+d.by+")");
      return tmsEnd([true,"1147: "+d.n0+" places (Castle Hill, the house with no year); 1755: all "+d.n1+", the palace struck; today: "+g.length+" places hollow, “"+d.m2.ribeira_palace.tag+"”; moved by the "+d.by,d])})}});

AGSCENES.push({id:"tm_home",where:"wall",label:"Through time · ⌂ As painted: the years dragged to today, then ⌂ glides home to c. 1700",
  q:T("nothing: opens Through time, drags to today and presses As painted","nada: abre Através do tempo, arrasta até hoje e carrega em Como foi pintada"),
  expect:T("The wall glides back to c. 1700 (As painted); the control says it, every marker as painted.","A parede volta suavemente a c. 1700 (Como foi pintada); o controlo di-lo, cada marcador como foi pintado."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");return tmsTick(tcTicks().length-1)}).then(function(r){if(Array.isArray(r))return r;d.away=timeAway();if(!d.away)return bad("the track did not move the wall's time");
      gsTap('.tc [data-tc="home"]');return twUntil(function(){return timeState().years===axisHome("years")},3500)}).then(function(r){if(Array.isArray(r))return r;d.v=timeState().years;d.by=timeState().by;d.val=(ph.querySelector(".tc .ts-slider__value")||{}).textContent;d.m=tmsMarks();
      if(!r||d.by!=="home"||!/c\. 1700/.test(d.val)||!Object.keys(d.m).every(function(k){return!d.m[k]||d.m[k].a>0.95&&!d.m[k].gone}))return bad("⌂ did not take the wall home ("+JSON.stringify(d)+")");
      return tmsEnd([true,"today, then ⌂: “"+d.val+"”, by "+d.by+", every marker as painted",d])})}});

AGSCENES.push({id:"tm_fun",where:"wall",label:"Through time · Fun: four ticks in words (Long, long ago, Long ago, The big shake, Today)",
  q:T("nothing: at Fun, opens Through time from the ✦ menu","nada: em Diversão, abre Através do tempo no menu ✦"),
  expect:T("Four ticks: Long, long ago, Long ago, The big shake, Today; the track moves between them.","Quatro marcas: Há muito, muito tempo, Há muito tempo, O grande abanão, Hoje; a barra move-se entre elas."),
  setup:function(){ctsSetup();P.profile.audience="fun";emit("profileChanged","audience")},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");d.ticks=tcTicks().join();d.words=[].map.call(ph.querySelectorAll(".tc .ts-slider__tick em"),function(e){return e.textContent});d.fun=ph.querySelector(".tc").classList.contains("tc--fun");
      if(d.ticks!=="y1147,c1700,quake,today"||d.words.length!==4||d.words[0]!==L(stopOf("years","y1147").fun)||d.words[1]!==L(stopOf("years","c1700").fun)||!d.fun)return bad("Fun's control has not its four ticks in words ("+JSON.stringify(d)+")");return tmsTick(2)}).then(function(r){if(Array.isArray(r))return r;d.at=axisOf("years").stops[timeStop("years",timeState().years)].id;
      if(d.at!=="quake")return bad("the third tick is not the big shake ("+d.at+")");return tmsEnd([true,"four ticks: "+d.words.join(" · ")+"; the third one is the quake",d])})}});

AGSCENES.push({id:"tm_cue",where:"wall",label:"Through time · the cue Time and date: the palace in depth (until 1755) shows at c. 1700, waits today, shows again at home",
  q:T("nothing: opens Through time, drags to today, then presses As painted","nada: abre Através do tempo, arrasta até hoje e carrega em Como foi pintada"),
  expect:T("The palace's depth layers stand while the palace stands, wait after 1755 (its When), and come back as painted.","As camadas de profundidade do paço estão lá enquanto o paço existe, esperam depois de 1755 (o seu Quando) e voltam como foi pintada."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])},rp=function(){return lifeNow().filter(function(x){return x.id==="rp4"})[0]||{}};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.home=rp();if(/When/.test(d.home.paused||""))return bad("at c. 1700 the use waits ("+JSON.stringify(d.home)+")");
      return tmsTick(tcTicks().length-1)}).then(function(r){if(Array.isArray(r))return r;d.today=rp();if(!/its When/.test(d.today.paused||"")||d.today.on)return bad("today the use still plays ("+JSON.stringify(d.today)+")");
      gsTap('.tc [data-tc="home"]');return twUntil(function(){return timeState().years===axisHome("years")},3500)}).then(function(r){if(Array.isArray(r))return r;d.back=rp();if(/When/.test(d.back.paused||""))return bad("back home the use still waits ("+JSON.stringify(d.back)+")");
      return tmsEnd([true,"c. 1700: plays; today: “"+d.today.paused+"”; home: plays again",d])})}});

AGSCENES.push({id:"tm_editor",where:"wall",label:"Through time · the Editor's Places › The wall › Time: Accept a proposed stop (1590, the Twin-tower church); the control shows its tick; Undo",
  q:T("nothing: in Places › The wall › Time presses Accept on 1590, opens Through time, then Undo","nada: em Locais › A parede › Tempo carrega em Aceitar em 1590, abre Através do tempo e depois Desfazer"),
  expect:T("1590 joins the Years axis between the 1580s and c. 1700, and the control has its tick; Undo takes it out.","1590 entra no eixo dos anos entre a década de 1580 e c. 1700, e o controlo tem a sua marca; Desfazer retira-a."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])};ui.tab="places";ui.level=9;ui.op["wall:time"]=true;ui.op["tm:years"]=true;renderAll(false);
    var ps=tmProposals(),i=ps.map(function(p){return p.id}).indexOf("p1590"),b=ed.querySelector('[data-tmacc="'+i+'"]');d.props=ps.map(function(p){return p.id}).join();d.u0=undoCan().undo;
    if(i<0||!b)return bad("Time does not propose 1590 with an Accept ("+d.props+")");b.click();
    return gsWait(300).then(function(){d.stops=axisOf("years").stops.map(function(s){return s.id}).join();d.u1=undoCan().undo;if(d.stops.indexOf("y1580,y1590,c1700")<0||d.u1!==d.u0+1)return bad("Accept did not put 1590 in time order as one Undo step ("+JSON.stringify(d)+")");
      return tmsOpen()}).then(function(r){if(Array.isArray(r))return r;d.ticks=tcTicks().join();d.words=[].map.call(ph.querySelectorAll(".tc .ts-slider__tick em"),function(e){return e.textContent});if(d.ticks.indexOf("y1590")<0||d.words.indexOf("1590")<0)return bad("the control has no 1590 tick ("+JSON.stringify(d)+")");
      tcHide();undo();renderAll(false);return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.after=axisOf("years").stops.map(function(s){return s.id}).join();if(d.after.indexOf("y1590")>=0)return bad("Undo did not take 1590 out ("+d.after+")");
      return tmsEnd([true,"Accept: "+d.stops+"; the control's ticks "+d.words.join(" · ")+"; Undo: "+d.after,d])})}});

/* ----- round B2 (call 184): the sweep, the rings always on, the highlight and its zoom ruler, through the control's own presses ----- */
/* each place's first moment over half its strength (a pop) while the sweep runs, in ms since the press; -> a promise of {id: ms} */
function tmsWatch(ms){var t0=performance.now(),seen={},was={},R={};return new Promise(function(res){var iv=setInterval(function(){var m=tmsMarks();Object.keys(m).forEach(function(id){var on=!!m[id]&&m[id].a>0.5;
    if(was[id]!=null&&on!==was[id]&&R[id]==null)R[id]=Math.round(performance.now()-t0);was[id]=on});if(performance.now()-t0>ms&&!G.timeGlide){clearInterval(iv);res(R)}},40)})}
AGSCENES.push({id:"tm_sweep",where:"wall",label:"Through time · the sweep: a tap on 1147, then on today; the places go and come one by one, in the order of time",
  q:T("nothing: opens Through time from the ✦ menu, taps 1147, then today","nada: abre Através do tempo no menu ✦, toca em 1147 e depois em hoje"),
  expect:T("Back to 1147 the places leave one by one, the newest first; on to today they come back one by one, the castle first; the years sweep, they never jump.","Até 1147 os lugares saem um a um, os mais novos primeiro; até hoje voltam um a um, o castelo primeiro; os anos varrem, nunca saltam."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])},ids;
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");ids=tcTicks();ctsSlide(ph.querySelector('.tc [data-tc="v"]'),0);d.sw=G.timeGlide?G.timeGlide.sw.events.map(function(e){return e.y}):null;return tmsWatch(600)}).then(function(r){if(Array.isArray(r))return r;d.back=r;
      ctsSlide(ph.querySelector('.tc [data-tc="v"]'),1);return tmsWatch(600)}).then(function(r){if(Array.isArray(r))return r;d.fwd=r;
      var yr=function(id){var p=placeById(id);return Math.min.apply(null,(p.built||[9999]).concat([9999]))},o=Object.keys(d.fwd).filter(function(id){return yr(id)<9999}).sort(function(a,b){return d.fwd[a]-d.fwd[b]}),
        ob=Object.keys(d.back).sort(function(a,b){return d.back[a]-d.back[b]}),inOrder=o.every(function(id,i){return i===0||yr(id)>=yr(o[i-1])}),backOrder=ob.every(function(id,i){return i===0||yr(id)<=yr(ob[i-1])}),
        times=o.map(function(id){return d.fwd[id]}),distinct=times.filter(function(t,i){return i===0||t-times[i-1]>=150}).length;d.order=o;d.bo=ob;
      if(!d.sw||d.sw.length<4||o.length<4||!inOrder||!backOrder||distinct<4)return bad("the places did not come one by one in the order of time ("+JSON.stringify(d)+")");
      return tmsEnd([true,"back: "+ob.join(", ")+"; forward: "+o.map(function(id){return id+" "+d.fwd[id]+" ms"}).join(", "),d])})}});
AGSCENES.push({id:"tm_rings",where:"wall",label:"Through time · the rings stay on at every date; the 3D palace and the region's pictures follow the time",
  q:T("nothing: opens Through time, taps 1147, c. 1700 and today","nada: abre Através do tempo e toca em 1147, c. 1700 e hoje"),
  expect:T("The damage rings show at c. 1700 and today; at 1147 the palace's 3D model is gone, back at c. 1700; today its region shows today's river front.","Os anéis de dano aparecem em c. 1700 e hoje; em 1147 o modelo 3D do paço desaparece, volta em c. 1700; hoje a sua região mostra a frente ribeirinha de hoje."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])},ids,m3=function(){return!!ph.querySelector('[data-m3dwall="ribeira_palace"]')&&!(typeof MODEL_SINK!=="undefined"&&MODEL_SINK.ribeira_palace)},   /* a model sinking away is gone (Time, part 3's M1 sink, call 213: stale since then) */ring=function(){var t=twlPlace(placeById("castle_hill"),performance.now()/1000);return t?t.ring:null};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");ids=tcTicks();return tmsTick(0)}).then(function(r){if(Array.isArray(r))return r;d.y1147={m3:m3(),ring:ring()};
      return tmsTick(ids.indexOf("c1700"))}).then(function(r){if(Array.isArray(r))return r;d.c1700={m3:m3(),ring:ring(),st:(twlPlace(placeById("castle_hill"),performance.now()/1000)||{}).state};
      return tmsTick(ids.length-1)}).then(function(r){if(Array.isArray(r))return r;d.today={m3:m3(),ring:ring(),wa:WA.stop};
      if(d.y1147.m3||!d.c1700.m3||d.c1700.ring!==true||d.c1700.st!=="standing"||d.today.ring!==true||d.today.m3||!d.today.wa||[d.today.wa.a,d.today.wa.b].indexOf("today")<0)return bad("the rings or the place's representation do not follow the time ("+JSON.stringify(d)+")");
      return tmsEnd([true,"rings at c. 1700 (standing) and today; the 3D palace: 1147 none, c. 1700 standing, today none; today's region "+JSON.stringify(d.today.wa),d])})}});
AGSCENES.push({id:"tm_highlight",where:"wall",label:"Through time · the earthquake's highlight: a tap opens its zoom ruler (the morning of 1 November 1755) under the years; its stops show the scene's stills; Back to the years",
  q:T("nothing: opens Through time, taps the orange earthquake, slides its zoom ruler, then Back to the years","nada: abre Através do tempo, toca no terramoto a laranja, desliza a régua de pormenor e volta aos anos"),
  expect:T("The years sweep to 1755 and the zoom ruler opens under them, joined by its lens; 09:40 shows the cracks, 10:20 the river; Back to the years closes it.","Os anos varrem até 1755 e a régua de pormenor abre por baixo, ligada pela lente; 09:40 mostra as fendas, 10:20 o rio; Voltar aos anos fecha-a."),
  setup:function(){ctsSetup()},
  act:function(){var d={},bad=function(why){return tmsEnd([false,why,d])};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");d.band=!!ph.querySelector('.tc .ts-slider__band[data-hl="hl_quake"]');if(!d.band)return bad("no highlight band on the ruler");gsTap('.tc [data-tc="hl"]');
      return twUntil(function(){var z=timeState().zoom;return z&&z.id==="hl_quake"},6000)}).then(function(r){if(Array.isArray(r))return r;d.y=timeYear("years",timeState().years);d.zoom=!!ph.querySelector(".tc__zoom");d.lens=!!ph.querySelector(".tc__lens polygon");d.global=!!ph.querySelector('.tc [data-tc="v"]');
      if(!r||d.y!==1755||!d.zoom||!d.lens||!d.global)return bad("the zoom ruler did not open under the years ("+JSON.stringify(d)+")");
      var z=ph.querySelector('.tc [data-tc="z"]');ctsSlide(z,0.25);return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;d.at1={v:timeState().zoom.v,still:WA.zoomStill};ctsSlide(ph.querySelector('.tc [data-tc="z"]'),0.5);return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;
      d.at2={v:timeState().zoom.v,still:WA.zoomStill,val:(ph.querySelector(".tc__zoom .ts-slider__value")||{}).textContent};
      if(!d.at1.still||d.at1.still.a!=="cracks"||!d.at2.still||d.at2.still.a!=="river"||!/10:20/.test(d.at2.val))return bad("the zoom's stops do not show the scene's stills ("+JSON.stringify(d)+")");
      gsTap('.tc [data-tc="zback"]');return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;d.back={z:timeState().zoom,y:timeYear("years",timeState().years),box:!!ph.querySelector(".tc__zoom")};
      if(d.back.z||d.back.box||d.back.y!==1755)return bad("Back to the years did not close the zoom ("+JSON.stringify(d.back)+")");
      return tmsEnd([true,"1755 · its zoom: 09:40 the cracks, “"+d.at2.val+"” the river; back to the years at 1755",d])})}});
