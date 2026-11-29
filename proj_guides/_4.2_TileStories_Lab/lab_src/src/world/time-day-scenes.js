/* Ask the guide's console scenes for the Time 80 % round (calls 178, 184, 193; study _4.8 A2-A5, L1, W4, C1-C4, J3, J4; Lab only), each
   through the developer's own controls:
   - tm_zoom: the ✦ menu's Through time, the earthquake's band (its ⌕), the zoom slid to 09:40: the breadcrumb 1755 › 1 November, Expert's
     clock at 09:40, the city held still (the Solemn frame); the breadcrumb's 1755 back to the years; then Watch the morning (J3): the
     morning told as a story, its beats the zoom's hours, the caption's clock;
   - tm_day: the dial from dawn to night (each a tap on the dial): Dawn's mist, Night's floor (no pixel of the wall below the painting's
     darkest blue), its painted part and the lanterns on the ships (W4), under 3 light changes a second; today at night the lanterns wait;
   - tm_now: the preview bar's Lab clock pressed to a dusk hour: the guide's offer at a pause; Show me opens the control at dusk; on
     1 November (Test › Today is) Expert is offered the earthquake's morning;
   - tm_card: the control at 1758, a tap on the Twin-tower church and its card: the chip In 1758, the Timeline lit on 1758 (C1, C3), the
     life line (C4); the card closed, the control is back at 1758; See it on the wall on the 1580s moves the wall there; the chip's × home;
   - tm_step: the palace's tour: its step with a Go to a time (Manuel's court: c. 1500; the Torreão at Deep: the 1580s) sweeps the wall
     there, the next step brings it home, and the tour's end leaves it home (J4). */
var TDSC={};
function tdsSetup(){ctsSetup();if(ui.m&&ui.m.poi!=="painting")pointOpen("painting");TDSC.k={clock:LAB.clockPick,today:LAB.gdToday||"",rh:(axisOf("day")||{}).realHour};LAB.clockPick=null;LAB.gdToday="";sgMem().offered={};TD.freeT0=0;if(ui.tc)tcHide();timeHome("home")}
function tdsEnd(r){var k=TDSC.k||{};if(ui.m&&ui.m.poi!=="painting")pointOpen("painting");LAB.clockPick=k.clock||null;LAB.gdToday=k.today||"";tdOfferHide();if(G.story)storyEnd("the scene");if(G.on)stopTour();tdGlideStop();return tmsEnd(r)}
/* a tap on the dial at a stop's angle (the developer's finger on the knob's ring) */
function tdsDial(i){var el=ph.querySelector(".tc [data-tcday] .tc-day__dial");if(!el)return false;var r=el.getBoundingClientRect(),a=tdAngle(i)*Math.PI/180,R=r.width*0.36,x=r.left+r.width/2+R*Math.sin(a),y=r.top+r.height/2-R*Math.cos(a),
    o={bubbles:true,cancelable:true,composed:true,pointerId:57,pointerType:"touch",isPrimary:true,clientX:x,clientY:y};el.dispatchEvent(new PointerEvent("pointerdown",o));document.dispatchEvent(new PointerEvent("pointerup",o));return true}
/* the day's glide and its light changes a second (the plan of the glide running now) */
function tdsDayWait(){return twUntil(function(){return!G.dayGlide},6000).then(function(){return gsWait(350)})}
/* the darkest pixel of the wall's copy in the middle of the phone (the world's canvas, after the grade): [r, g, b] each its minimum */
function tdsDarkest(){var c=document.getElementById("world");if(!c)return null;var x=c.getContext("2d"),w=Math.round(c.width*0.5),h=Math.round(c.height*0.25),d=x.getImageData(Math.round(c.width*0.25),Math.round(c.height*0.3),w,h).data,m=[255,255,255];
  for(var i=0;i<d.length;i+=4*7){if(d[i+3]<250)continue;m[0]=Math.min(m[0],d[i]);m[1]=Math.min(m[1],d[i+1]);m[2]=Math.min(m[2],d[i+2])}return m}

AGSCENES.push({id:"tm_zoom",where:"wall",label:"Through time · the zoom into 1755: the band's ⌕, 09:40, the breadcrumb back; Watch the morning told hour by hour",
  q:T("nothing: opens Through time, taps the earthquake, slides to 09:40, taps the breadcrumb's 1755; then opens it again and presses Watch the morning","nada: abre Através do tempo, toca no terramoto, desliza até 09:40, toca no 1755 do caminho; depois abre de novo e carrega em Ver a manhã"),
  expect:T("The zoom shows “1755 › 1 November”, the clock at twenty to ten and the cracks; the city holds still. 1755 goes back to the years. Watch the morning tells the morning hour by hour, the clock in its caption.","O pormenor mostra «1755 › 1 de novembro», o relógio às dez menos vinte e as fendas; a cidade fica parada. O 1755 volta aos anos. Ver a manhã conta a manhã hora a hora, com o relógio na legenda."),
  setup:function(){tdsSetup()},
  act:function(){var d={},bad=function(why){return tdsEnd([false,why,d])};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");d.zoomin=!!ph.querySelector('.tc .ts-slider__band .tc__zoomin');gsTap('.tc [data-tc="hl"]');return twUntil(function(){var z=timeState().zoom;return z&&z.id==="hl_quake"},6000)}).then(function(r){if(Array.isArray(r))return r;
      if(!r||!d.zoomin)return bad("the band's ⌕ did not open the zoom ("+JSON.stringify(d)+")");ctsSlide(ph.querySelector('.tc [data-tc="z"]'),0.25);return gsWait(700)}).then(function(r){if(Array.isArray(r))return r;
      d.crumb=(ph.querySelector(".tc__crumb")||{}).textContent||"";d.hour=+((ph.querySelector(".tc__clock")||{dataset:{}}).dataset.hour||0);d.still=WA.zoomStill&&WA.zoomStill.a;var lc=lifeNow().filter(function(x){return x.id==="ow3"})[0]||{};d.life=lc.paused||"";var mu=P.guide.mute;P.guide.mute=false;d.sound=swSilent();P.guide.mute=mu;
      if(!/1755\s*›\s*1 November/.test(d.crumb)||Math.abs(d.hour-9.667)>0.01||d.still!=="cracks"||!/holds still/.test(d.life)||!/quiet/.test(d.sound))return bad("09:40 is not the zoom's hour, its crumb, its still or the city held still ("+JSON.stringify(d)+")");
      gsTap('.tc [data-tc="zback"]');return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;d.back={z:timeState().zoom,y:timeYear("years",timeState().years)};if(d.back.z||d.back.y!==1755)return bad("the breadcrumb's 1755 did not go back to the years ("+JSON.stringify(d.back)+")");
      gsTap('.tc [data-tc="hl"]');return twUntil(function(){return!!ph.querySelector('.tc [data-tc="zwatch"]')},5000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("no Watch the morning in the zoom (Expert, Classic)");
      gsTap('.tc [data-tc="zwatch"]');return twUntil(function(){return G.story&&G.story.id==="zoom:hl_quake"},4000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Watch the morning told nothing");d.hours=[];
      var walk=function(n){var s=G.story;if(!s||n>12)return gsWait(0);var z=timeState().zoom;if(z){var zs=zoomNow();if(zs&&d.hours.indexOf(L(zs.stop.at))<0)d.hours.push(L(zs.stop.at))}d.cap=d.cap||!!ph.querySelector(".st-cap .st-cap__clock");
        var t=ph.querySelector('.st-cap [data-st="next"]');if(t)gsTouch(t);return gsWait(900).then(function(){return walk(n+1)})};return gsWait(1200).then(function(){return walk(0)})}).then(function(r){if(Array.isArray(r))return r;
      if(d.hours.length<4||d.hours[0]!=="09:30"||!d.cap)return bad("the morning was not told hour by hour with its clock ("+JSON.stringify(d)+")");
      return tdsEnd([true,"“"+d.crumb.replace(/\s+/g," ")+"”, the clock at "+d.hour+", the cracks, the city held still; 1755 back to the years; the morning told at "+d.hours.join(" · "),d])})}});

AGSCENES.push({id:"tm_day",where:"wall",label:"Through time · the day: the dial from dawn to night; Night's floor and painted part, the lanterns; today at night they wait",
  q:T("nothing: opens Through time, taps the dial's dawn, then its night, then drags the years to today","nada: abre Através do tempo, toca na madrugada do botão, depois na noite, depois arrasta os anos até hoje"),
  expect:T("Dawn: a cool pale wall, mist on the river. Night: the painted night (never below the tiles' darkest blue), the palace at night, the windows and the ships' lanterns lit, never 3 light changes a second. Today at night the 1700 lanterns wait.","Madrugada: uma parede fresca e pálida, névoa no rio. Noite: a noite pintada (nunca abaixo do azul mais escuro dos azulejos), o paço à noite, as janelas e as lanternas dos navios acesas, nunca 3 mudanças de luz por segundo. Hoje à noite as lanternas de 1700 esperam."),
  setup:function(){tdsSetup()},
  act:function(){var d={},bad=function(why){return tdsEnd([false,why,d])},lan=function(){return lifeNow().filter(function(x){return x.id==="ow_lanterns"})[0]||{}};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");if(!tdsDial(0))return bad("the control has no dial");d.hz=[];d.hz.push(G.dayGlide?G.dayGlide.plan.hz:0);return tdsDayWait()}).then(function(r){if(Array.isArray(r))return r;
      d.dawn={at:timeStop("day",timeState().day),drawn:TD.drawn,word:(ph.querySelector(".tc-day__word")||{}).textContent,lan:lan().on};if(d.dawn.at!==0||!d.dawn.drawn||d.dawn.drawn.a!=="tod_dawn"||!d.dawn.drawn.mist||d.dawn.lan)return bad("the dial's dawn did not grade the wall ("+JSON.stringify(d)+")");
      tdsDial(3);d.hz.push(G.dayGlide?G.dayGlide.plan.hz:0);return tdsDayWait()}).then(function(r){if(Array.isArray(r))return r;return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;var dr=TD.drawn||{},fl=dayLookOf("tod_night").floor,m=tdsDarkest();
      d.night={drawn:dr,dark:m,lan:lan().on,word:(ph.querySelector(".tc-day__word")||{}).textContent};
      if(!dr.floor||dr.b!=="tod_night"||dr.kb!==1||dr.patch!=="t3_night"||!dr.glows||!d.night.lan||!m||m[0]<fl[0]-3||m[1]<fl[1]-3||m[2]<fl[2]-3||d.hz.some(function(h){return!(h<DAY_RULES.max_hz)}))
        return bad("the night is not painted over its floor with its lanterns, or the light changed too fast ("+JSON.stringify(d)+")");
      return tmsTick(tcTicks().length-1)}).then(function(r){if(Array.isArray(r))return r;d.today=lan();if(d.today.on||!/When/.test(d.today.paused||""))return bad("today at night the 1700 lanterns still play ("+JSON.stringify(d.today)+")");
      return tdsEnd([true,"dawn: “"+d.dawn.word+"”, the mist; night: “"+d.night.word+"”, the floor (the darkest pixel "+d.night.dark.join(",")+"), the palace at night, "+d.night.drawn.glows+" windows, the lanterns; "+d.hz.join(" / ")+" light changes a second; today: the lanterns wait",d])})}});

AGSCENES.push({id:"tm_now",where:"wall",label:"Through time · Lit like now: the Lab clock at dusk, the guide's offer, Show me; 1 November's offer (Expert)",
  q:T("nothing: presses the preview bar's The hour until dusk, waits at the wall; Show me; then sets Test › Today is to 1 November","nada: carrega em A hora da barra de pré-visualização até ao entardecer, espera na parede; Mostra-me; depois põe Teste › Hoje é a 1 de novembro"),
  expect:T("At a pause the guide offers the city at dusk; Show me opens the time control and the wall turns to dusk. On 1 November the guide offers the earthquake's morning, soberly.","Numa pausa o guia oferece a cidade ao entardecer; Mostra-me abre o controlo do tempo e a parede passa ao entardecer. A 1 de novembro o guia oferece a manhã do terramoto, com sobriedade."),
  setup:function(){tdsSetup()},
  act:function(){var d={},bad=function(why){return tdsEnd([false,why,d])},hour=function(){var b=document.querySelector('[data-pt="hour"]');if(b)b.click();return!!b};
    for(var i=0;i<3;i++)if(!hour())return bad("the preview bar has no The hour");d.pick=LAB.clockPick;d.phase=tdPhaseNow().phase;if(d.pick!=="dusk"||d.phase!=="dusk")return bad("The hour did not reach a dusk hour ("+JSON.stringify(d)+")");
    return twUntil(function(){return!!ph.querySelector(".td-offer")},TD_RULES.pause_s*1000+6000).then(function(r){d.offer=(ph.querySelector(".td-offer")||{}).textContent||"";if(!r||!/dusk/.test(d.offer))return bad("no offer at dusk ("+JSON.stringify(d)+")");
      gsTap('.td-offer [data-tdo="yes"]');return twUntil(function(){return!!ui.tc&&!G.dayGlide&&timeState().day===stopIndex("day","dusk")},5000).then(function(ok){return gsWait(400).then(function(){return ok})})}).then(function(r){if(Array.isArray(r))return r;d.by=timeState().by;d.drawn=TD.drawn;
      if(!r||d.by!=="offer"||!d.drawn||d.drawn.a!=="tod_dusk")return bad("Show me did not turn the wall to dusk ("+JSON.stringify(d)+")");
      tcHide();timeHome("home");LAB.clockPick=null;LAB.gdToday=new Date().getFullYear()+"-11-01";sgMem().offered={};sgMem().pace={};TD.freeT0=0;
      return twUntil(function(){return!!ph.querySelector(".td-offer")},TD_RULES.pause_s*1000+6000)}).then(function(r){if(Array.isArray(r))return r;d.nov=(ph.querySelector(".td-offer")||{}).textContent||"";if(!r||!/first of November/.test(d.nov))return bad("no offer on 1 November ("+JSON.stringify(d)+")");
      gsTap('.td-offer [data-tdo="yes"]');return twUntil(function(){var z=timeState().zoom;return z&&z.id==="hl_quake"},6000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Show me on 1 November did not open the morning");
      return tdsEnd([true,"dusk: “"+d.offer.slice(0,60)+"”, Show me: the wall at dusk (by the offer); 1 November: “"+d.nov.slice(0,50)+"”, the morning opens",d])})}});

AGSCENES.push({id:"tm_card",where:"wall",label:"Time in the card · a card opened at 1758 opens on 1758 (the chip, the Timeline, the life line); See it moves the wall",
  q:T("nothing: opens Through time, taps 1758, taps the Twin-tower church and its card; closes it; opens it again and taps See it on the wall on the 1580s; then the chip's ×","nada: abre Através do tempo, toca em 1758, toca na Igreja das duas torres e no cartão; fecha-o; abre-o de novo e toca em Ver na parede nos anos 1580; depois no × do chip"),
  expect:T("The card shows In 1758 under its picture, its Timeline lit on 1758, its life line; closed, the control is back at 1758; See it lowers the card and the wall sweeps to the 1580s; the chip's × takes the wall home.","O cartão mostra Em 1758 sob a imagem, a cronologia acesa em 1758, a linha da sua vida; fechado, o controlo volta a 1758; Ver na parede baixa o cartão e a parede vai até aos anos 1580; o × do chip leva a parede para casa."),
  setup:function(){tdsSetup()},
  act:function(){var d={},bad=function(why){return tdsEnd([false,why,d])},open=function(){tapOpen("twin_tower_church");return gsWait(400).then(function(){gsTap('.tapc [data-tapact="card"]');return twUntil(function(){return ui.stop!=="closed"&&!!ph.querySelector(".tlr")},4000)})};
    return tmsOpen().then(function(ok){if(!ok)return bad("no control from the ✦ menu");return tmsTick(tcTicks().indexOf("rebuild"))}).then(function(r){if(Array.isArray(r))return r;d.y=timeYear("years",timeState().years);return open()}).then(function(r){if(Array.isArray(r))return r;
      d.card={chip:(ph.querySelector("[data-tmchip]")||{}).textContent||"",lit:(ph.querySelector(".tlr__ev.is-at .tlr__date")||{}).textContent||"",see:[].map.call(ph.querySelectorAll("[data-tmsee]"),function(b){return b.dataset.tmsee}),life:(ph.querySelector(".tm-life")||{}).textContent||"",y:timeYear("years",timeState().years)};
      if(!r||d.y!==1758||!/In 1758/.test(d.card.chip)||d.card.lit!=="1758"||d.card.see.indexOf("y1580")<0&&d.card.see.indexOf("rebuild")<0||!/built/.test(d.card.life)||d.card.y!==1758)return bad("the card opened at 1758 is not at 1758 ("+JSON.stringify(d)+")");
      goScreen("main",{stop:"closed"});renderPhone(false);return gsWait(600)}).then(function(r){if(Array.isArray(r))return r;d.back={tc:!!ui.tc,y:timeYear("years",timeState().years)};if(!d.back.tc||d.back.y!==1758)return bad("closing the card did not bring the control back at 1758 ("+JSON.stringify(d.back)+")");
      tcHide();return open()}).then(function(r){if(Array.isArray(r))return r;var id=ph.querySelector('[data-tmsee="y1500"]')?"y1500":"quake";d.seeId=id;gsTap('[data-tmsee="'+id+'"]');return twUntil(function(){return ui.stop==="closed"&&!!ui.tc&&!G.timeGlide},6000)}).then(function(r){if(Array.isArray(r))return r;
      d.see={at:axisOf("years").stops[timeStop("years",timeState().years)].id,by:timeState().by};if(!r||d.see.at!==d.seeId||d.see.by!=="card")return bad("See it on the wall did not move the wall ("+JSON.stringify(d)+")");
      tcHide();return open()}).then(function(r){if(Array.isArray(r))return r;gsTap("[data-tmchip]");return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;d.home=timeState().years===axisHome("years")&&!ph.querySelector("[data-tmchip]");
      if(!d.home)return bad("the chip's × did not take the wall home");goScreen("main",{stop:"closed"});renderPhone(false);
      return tdsEnd([true,"1758: “"+d.card.chip+"”, the Timeline lit on "+d.card.lit+", See it on "+d.card.see.join(", ")+", “"+d.card.life.replace(/\s+/g," ").slice(0,50)+"”; closed: the control at 1758; See it: the wall at "+d.see.at+" by the card; × home",d])})}});

AGSCENES.push({id:"tm_step",where:"wall",label:"Time in the tour · a step's Go to a time: the palace's step sweeps the wall to its time (Manuel's court c. 1500; the Torreão, Deep, the 1580s), the next brings it home",
  q:T("nothing: starts the palace's tour and presses Next to the step with a Go to a time, then Next again, then stops the tour","nada: começa a visita do paço e carrega em Seguinte até ao passo com Ir a um tempo, depois Seguinte outra vez, depois para a visita"),
  expect:T("At that step the wall sweeps to its time (Manuel's court, c. 1500: the later places wait); the next step brings it home to c. 1700; the tour's end leaves it home.","Nesse passo a parede vai até ao seu tempo (a corte de D. Manuel, c. 1500: os lugares posteriores esperam); o passo seguinte trá-la de volta a c. 1700; o fim da visita deixa-a em casa."),
  setup:function(){tdsSetup();P.introSeen=true},
  act:function(){var d={},bad=function(why){return tdsEnd([false,why,d])},ref=function(){var st=G.on&&D.tour.guideSteps[G.i];return st?st.ref:""};
    startTour();return twUntil(function(){return G.on},4000).then(function(ok){if(!ok)return bad("the palace's tour did not start");d.refs=D.tour.guideSteps.map(function(s){return s.ref}).join();var ts=D.tour.guideSteps.filter(function(s){return!!stepTimeOf(s,atTour().time)})[0];if(!ts)return bad("the tour has no step with a Go to a time ("+d.refs+")");d.ref=ts.ref;d.want=stepTimeOf(ts,atTour().time);
      var go=function(n){if(ref()===d.ref||n>20||!G.on)return gsWait(0);var b=ph.querySelector('[data-g="next"]');if(b)b.click();else nextStep();return gsWait(400).then(function(){return go(n+1)})};return go(0)}).then(function(r){if(Array.isArray(r))return r;
      return twUntil(function(){return!G.timeGlide&&timeState().by==="step"},5000)}).then(function(r){if(Array.isArray(r))return r;d.at={id:axisOf("years").stops[timeStop("years",timeState().years)].id,by:timeState().by,palace:(tmsMarks().arcaded_house||{}).st};
      if(d.at.id!==d.want||d.at.by!=="step")return bad("the step did not move the wall to its time ("+JSON.stringify(d)+")");
      var b=ph.querySelector('[data-g="next"]');if(b)b.click();else nextStep();return twUntil(function(){return!G.timeGlide&&timeState().years===axisHome("years")},5000)}).then(function(r){if(Array.isArray(r))return r;d.next=r;if(!r)return bad("the next step did not bring the wall home ("+JSON.stringify(d)+")");
      startTour();return twUntil(function(){return G.on},3000)}).then(function(r){if(Array.isArray(r))return r;G.i=Math.max(0,D.tour.guideSteps.map(function(s){return s.ref}).indexOf(d.ref));runStep();return twUntil(function(){return!G.timeGlide&&timeState().by==="step"&&timeAway()},5000)}).then(function(r){if(Array.isArray(r))return r;
      stopTour();return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.end=timeState().years===axisHome("years");if(!d.end)return bad("stopping the tour in 1580 did not take the wall home");
      return tdsEnd([true,"the step "+d.ref+": the wall at "+d.at.id+" by the "+d.at.by+"; the next step: home; the tour stopped there: home",d])})}});
