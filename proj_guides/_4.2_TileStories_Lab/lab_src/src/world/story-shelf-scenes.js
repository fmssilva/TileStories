/* Ask the guide's console scenes for stories everywhere and the story formats (round 80 % Stories, calls 178, 196; study _4.9; Lab only),
   each through the developer's own controls:
   - st_shelf: Explore › Stories (n of m heard, grouped by the wall's sections); a row tells S3; Back to the wall; the row says Heard ✓, the
     count moved, and the palace's card's Stories section shows 3 unheard ones (call 199 (2): heard after unheard, S3 left to More stories);
   - st_weave: Explore › Tours' A tour of the wall at Normal: the first stop's opening ends on the hook (S1's tease), the link to the
     palace teases S3, the palace's opening pays it off, Pombal's cameo once (the wig), the end pays the hook off and calls S3 back;
   - st_offer: the palace held in view 12 s: the guide offers S1 (one owner, the one pace); Not now; the river's gate held 12 s: no second
     offer (the pace); four minutes later (the Lab clock) held again: S2 is offered;
   - st_myth: S2 on the wall: myth or fact, Myth (right: the verdict), then its find (aim and hold); S2 again with Fact (not quite); then S3
     right after it ends told, not asked (never two asks in a row);
   - st_comic: S2's first beat: the tile comic's panel unfolds beside its place on the wall (labelled as the app's drawing), then the
     sound beat (close your eyes: the wall dimmed, the cue, the sounds' caption); like a film the panel over the reel's frame; Reduce
     Motion: at once;
   - st_card: S3 heard, the visit card (1.3 › Capture and share's Try) lists Your stories; its row Off leaves it out. */
function sssSetup(){stsSetup("painting");goScreen("main",{stop:"closed"});renderPhone(false)}
function sssEnd(r){if(ui.route)rtEndRoute("the scene");return stsEnd(r)}
/* Next on the wall's caption, a tap on the reel */
function sssNext(s){var t=s.way==="film"&&!s.looking?ph.querySelector(".st-reel__frame"):ph.querySelector('.st-cap [data-st="next"]');if(t)gsTouch(t);return!!t}
/* Next until the step kind k (cb at each beat) */
function sssWalk(k,cb){var n=0;return new Promise(function(res){(function go(){var s=G.story,st=stsStep();if(!s||n++>50)return res(false);if(st.k===k)return res(true);
  twUntil(function(){return!G.timeGlide},4000).then(function(){return gsWait(300)}).then(function(){if(st.k==="beat"&&cb)cb(s.plan.beats[st.i],s);sssNext(s);return gsWait(250)}).then(go)})()})}
/* the visitor turns the phone to a box (the Lab's camera stands in for the phone's pose) */
function sssAim(b){wchFilmPut({cx:(b.x0+b.x1)/2,cy:(b.y0+b.y1)/2,span:D.wall.plane.w*0.2});camPaint();camLayer()}
/* a route's condition waited for, the stop's choices answered with their default as the visitor taps it (Normal's Next stop) */
function sssOn(ok){return function(){var R=ui.route,c=R&&R.choose;if(c){var b=ph.querySelector('[data-rtc="'+RT_CHOOSE_DEF[c.kind]+'"]');if(b&&!b._sss){b._sss=1;gsTouch(b)}}return ok()}}
/* the route played out from here: each stop let end, its choice's default, turned to the next, until the route ends (d.last: the last stop's exit) */
function sssPlayOut(d){return new Promise(function(res){var n=0;(function go(){var R=ui.route;if(!R||n++>8){res(true);return}if(R.phase==="stop"&&G.on){if(R.state.order.length<=1)d.last={exit:R.exit};rtsEnd()}
  twUntil(sssOn(function(){var x=ui.route;return!x||x.phase==="link"}),25000).then(function(){if(ui.route&&ui.route.phase==="link")rtsTurn();return twUntil(sssOn(function(){var x=ui.route;return!x||x.phase==="stop"&&G.on}),15000)}).then(function(){return gsWait(400)}).then(go)})()})}
/* a story told from start to Look up by Next (myth or fact picked when asked), then Back to the wall */
function sssTell(pick){return sssWalk("end").then(function(){return twUntil(function(){return!G.story||G.story.myth||G.story.looking},20000)}).then(function(){var s=G.story;if(s&&s.myth){var c=ph.querySelector('[data-st="myth"][data-pick="'+(pick||"myth")+'"]');if(c)gsTouch(c)}
  return twUntil(function(){var x=G.story;if(x&&x.find&&x.way==="wall")sssAim(x.find.box);return!x||x.looking},30000)}).then(function(){var b=ph.querySelector('.st-cap [data-st="back"]');if(b)gsTouch(b);return gsWait(400)})}

AGSCENES.push({id:"st_shelf",where:"wall",label:"Stories · Explore › Stories: the shelf by section, n of m heard; a story told; Heard ✓ on the shelf and on the card",
  q:T("nothing: opens Explore, taps Seven months of opera in Stories, Next to its end, Back to the wall, then Explore and the palace's card again","nada: abre Explorar, toca em Sete meses de ópera nas Histórias, Seguinte até ao fim, Voltar à parede, depois Explorar e o cartão do paço outra vez"),
  expect:T("Explore lists the wall's stories by section with “0 of 8 heard”; the opera story plays on the wall and ends on Look up; back in Explore its row says Heard ✓ and the count is 1 of 8; the palace's card lists its stories under the hero, the opera one Heard ✓.","Explorar lista as histórias da parede por secção, com “0 de 8 ouvidas”; a da ópera conta-se na parede e acaba em Olhe para cima; de volta a Explorar, a sua linha diz Ouvida ✓ e a contagem é 1 de 8; o cartão do paço lista as suas histórias por baixo da imagem, a da ópera Ouvida ✓."),
  setup:function(){sssSetup();goScreen("explore",{stop:"closed"});renderPhone(false)},
  act:function(){var d={},bad=function(why){return sssEnd([false,why,d])},cnt=function(){var e=ph.querySelector(".xp-st__n");return e?e.textContent:""};
    var sec=ph.querySelector('[data-xpsec="stories"]');if(!sec)return Promise.resolve(bad("Explore has no Stories"));d.n0=cnt();d.groups=sec.querySelectorAll(".xp-zone").length;d.rows=sec.querySelectorAll("[data-xpstory]").length;
    var row=sec.querySelector('[data-xpstory="s3_opera"]');if(!row)return Promise.resolve(bad("no S3 row ("+JSON.stringify(d)+")"));row.scrollIntoView({block:"center"});
    return gsWait(200).then(function(){gsTouch(row);return twUntil(function(){return G.story&&G.story.id==="s3_opera"},4000)}).then(function(ok){if(!ok)return bad("the row did not tell the story");d.way=G.story.way;d.by=G.story.by;return sssTell("myth")}).then(function(r){if(Array.isArray(r))return r;
      d.end=G.storyLast&&G.storyLast.why;goScreen("explore",{stop:"closed"});renderPhone(false);return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;var row2=ph.querySelector('[data-xpstory="s3_opera"]');d.n1=cnt();d.heard=!!row2&&row2.dataset.heard==="1"&&/Heard ✓/.test(row2.textContent);
      goScreen("main",{stop:"closed"});renderPhone(false);pointOpen("painting");goScreen("main",{stop:"full"});renderPhone(false);return twUntil(function(){return!!ph.querySelector(".st-shelf")},4000)}).then(function(r){if(Array.isArray(r))return r;var cs=ph.querySelector(".st-shelf");d.card=cs?[].map.call(cs.querySelectorAll("[data-xpstory]"),function(x){return x.dataset.xpstory+(x.dataset.heard?"✓":"")}):[];
      var m0=/^(\d+) of (\d+)/.exec(d.n0)||[],m1=/^(\d+) of (\d+)/.exec(d.n1)||[];
      if(d.groups<2||d.rows<5||m0[1]!=="0"||m1[1]!=="1"||m0[2]!==m1[2]||!d.heard||d.end!=="back to the wall"||d.by!=="the shelf"||d.card.length!==3||d.card.some(function(x){return/✓$/.test(x)}))return bad("the shelf, Heard ✓ or the card's Stories are not right ("+JSON.stringify(d)+")");
      return sssEnd([true,"Explore › Stories: "+d.rows+" stories in "+d.groups+" sections, “"+d.n0+"” → “"+d.n1+"”; S3 told "+d.way+", Heard ✓; the palace's card (call 199 (2): 3, unheard first, S3 heard left to More stories): "+d.card.join(", "),d])})}});

AGSCENES.push({id:"st_weave",where:"wall",label:"Stories · the weave on A tour of the wall: the hook, a teaser paid off at the next stop, the cameo once, the end's payoff and callback",
  q:T("nothing: taps Explore › Tours' A tour of the wall at Normal, lets each stop end and turns to the next","nada: toca em Explorar › Visitas › Uma volta à parede em Normal, deixa cada paragem acabar e vira-se para a seguinte"),
  expect:T("The first stop's opening ends on a question (why isn't the palace there anymore?); the link to the palace teases the opera house; the palace's opening pays it off; after the palace Pombal speaks once, the guide wearing the wig; the last line answers the question and recalls the opera house.","A abertura da primeira paragem acaba numa pergunta (porque é que o paço já lá não está?); a passagem para o paço anuncia a casa da ópera; a abertura do paço cumpre a promessa; depois do paço o Pombal fala uma vez, com o guia de peruca; a última fala responde à pergunta e recorda a ópera."),
  setup:function(){sssSetup();P.profile.length="classic";P.profile.audience="expert";emit("profileChanged","length");goScreen("explore",{stop:"closed"});renderPhone(false)},
  act:function(){var d={},R0=null,bad=function(why){return sssEnd([false,why,d])},w=function(k){return storyWord((D.wall.stories.filter(function(x){return x.id===k[0]})[0]||{})[k[1]],stCtx())};
    var row=ph.querySelector('[data-xproute="wall_tour"]');if(!row)return Promise.resolve(bad("Explore › Tours has no A tour of the wall"));rtPoseAt("arched_gate");gsTouch(row);
    return twUntil(function(){return ui.route&&ui.wt&&G.on&&ui.route.i===0},6000).then(function(ok){R0=ui.route;if(!ok)return bad("the route did not start");var tz=D.tour.guideSteps[0];d.stops=R0.stops.map(function(s){return s.place});d.first=tz?stepText(tz):"";
      d.hook=d.first.indexOf(w(["s1_pombal","tease"]))>=0;rtsEnd();return twUntil(sssOn(function(){return ui.route&&ui.route.phase==="link"}),25000)}).then(function(r){if(Array.isArray(r))return r;d.link=R0.saidLink||"";d.tease=d.link.indexOf(w(["s3_opera","tease"]))>=0;
      rtsTurn();return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on&&ui.route.i===1},12000)}).then(function(r){if(Array.isArray(r))return r;var tz=D.tour.guideSteps[0];d.second=tz?stepText(tz):"";d.payoff=d.second.indexOf(w(["s3_opera","gist"]))>=0;
      rtsEnd();return twUntil(sssOn(function(){return!!(R0.weave&&R0.weave.cameoAt)}),25000)}).then(function(r){if(Array.isArray(r))return r;d.cameo=(R0.weave||{}).cameoAt;d.wig=!!(G.azProp&&G.azProp.id==="wig");
      return twUntil(sssOn(function(){return ui.route&&ui.route.phase==="link"}),30000)}).then(function(r){if(Array.isArray(r))return r;rtsTurn();return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},12000)}).then(function(r){if(Array.isArray(r))return r;
      return sssPlayOut(d)}).then(function(r){if(Array.isArray(r))return r;var W=R0.weave||{};d.exit=(d.last&&d.last.exit)||"";d.answer=d.exit.indexOf(w(["s1_pombal","gist"]))>=0;d.callback=d.exit.indexOf(w(["s3_opera","callback"]))>=0;
      d.said=(W.said||[]).map(function(x){return x.split(":")[0]});d.unpaid=Object.keys(W.teased||{}).filter(function(p){return!(W.paid||{})[p]});d.cameos=d.said.filter(function(x){return x==="cameo"}).length;
      if(!d.hook||!d.tease||!d.payoff||!d.cameo||d.cameo.story!=="s1_pombal"||!d.wig||!d.answer||!d.callback||d.unpaid.length||d.cameos!==1)return bad("the weave did not hook, tease, pay off and call back ("+JSON.stringify(d).slice(0,700)+")");
      return sssEnd([true,"hook at "+d.stops[0]+"; the teaser on the link to the palace, paid off there; Pombal's cameo once (the wig); the end: the hook's answer and the opera's callback ("+d.said.join(", ")+")",d])})}});

AGSCENES.push({id:"st_offer",where:"wall",label:"Stories · the ambient story offer: a story's first place held 12 s; Not now; a second place waits the pace; four minutes later another story",
  q:T("nothing: (Offer it at the real hour Off for the scene) stands before the palace for 12 s, taps Not now; stands before the arched gate 12 s; then, four minutes later on the Lab clock, again","nada: fica diante do paço 12 s, toca em Agora não; fica diante da porta em arco 12 s; depois, quatro minutos mais tarde no relógio do Lab, outra vez"),
  expect:T("After 12 s on the palace the guide offers its story (Bury the dead…); after Not now the arched gate held 12 s brings no offer (one every 4 minutes); four minutes later it offers Two ravens and a ship.","Ao fim de 12 s no paço o guia oferece a sua história (Enterrar os mortos…); depois de Agora não, a porta em arco segurada 12 s não traz oferta (uma a cada 4 minutos); quatro minutos depois oferece Dois corvos e um navio."),
  setup:function(){sssSetup();OFSC.k={on:D.wall.routeRules.ambient.on,s:D.wall.routeRules.ambient.s,clock:LAB.rtClock||0,rh:(axisOf("day")||{}).realHour};if(axisOf("day"))axisOf("day").realHour="off";D.wall.routeRules.ambient.on=true;D.wall.routeRules.ambient.s=12;ui.amb.seen={};P.suggest=sgMemNew();sgMem().t0=rtNow()-10*60000;sgMem().pace={asks:OFFER_PACE.asks_max};LAB.rtClock=LAB.rtClock||0},
  act:function(){var d={},put=function(r){var k=OFSC.k||{};D.wall.routeRules.ambient.on=k.on;D.wall.routeRules.ambient.s=k.s;LAB.rtClock=k.clock||0;if(axisOf("day")&&k.rh)axisOf("day").realHour=k.rh;ambHide();stDraw("ask",null,null);return sssEnd(r)},bad=function(why){return put([false,why,d])},ask=function(){var e=ph.querySelector(".st-ask");return e?e.dataset.story||"":""};
    rfsStand("ribeira_palace");var t0=performance.now();return twUntil(function(){return!!ask()},17000).then(function(ok){d.first={id:ask(),s:Math.round((performance.now()-t0)/100)/10};if(!ok)return bad("no story offered at the palace ("+JSON.stringify(d)+")");
      gsTap('.st-ask [data-stask="no"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;rfsStand("arched_gate");return gsWait(14500)}).then(function(r){if(Array.isArray(r))return r;d.second={story:ask(),place:!!ph.querySelector(".rt-amb"),why:storyOfferDue(stOfferStories(),"arched_gate",stMem(),rtNow()).why,pace:sgPace("ambient").why};
      if(d.second.story||d.second.place)return bad("a second unprompted offer came at once ("+JSON.stringify(d)+")");
      LAB.rtClock=(LAB.rtClock||0)+4.2*60000;ui.amb.seen={};rfsStand("castle_hill");return gsWait(600).then(function(){rfsStand("arched_gate");t0=performance.now();return twUntil(function(){return!!ask()},17000)})}).then(function(r){if(Array.isArray(r))return r;d.third={id:ask(),s:Math.round((performance.now()-t0)/100)/10};
      if(d.first.id!=="s1_pombal"||d.first.s<11||d.third.id!=="s2_ravens")return bad("the offers did not keep the 12 s and the pace ("+JSON.stringify(d)+")");
      return put([true,"S1 offered after "+d.first.s+" s at the palace; the arched gate held 12 s: none ("+d.second.pace+"); 4 min later: S2 after "+d.third.s+" s",d])})}});
var OFSC={k:null};

AGSCENES.push({id:"st_myth",where:"wall",label:"Stories · S2 myth or fact: Myth (right), its find; Fact (not quite); then S3 told, not asked (never two asks in a row)",
  q:T("nothing: tells Two ravens and a ship on the wall, picks Myth, finds the ship; tells it again and picks Fact; then tells Seven months of opera","nada: conta Dois corvos e um navio na parede, escolhe Mito, encontra o navio; conta-a outra vez e escolhe Facto; depois conta Sete meses de ópera"),
  expect:T("S2 opens with its legend line; at its end Myth or fact?: Myth is right (the verdict), then the find on the river; Fact says not quite and the verdict; S3 right after ends with its answer told, not asked.","A S2 abre com a frase de lenda; no fim, Mito ou facto?: Mito está certo (o veredicto), depois a procura no rio; Facto diz não exatamente e o veredicto; a S3 logo a seguir acaba com a resposta dita, não perguntada."),
  setup:function(){sssSetup()},
  act:function(){var d={},bad=function(why){return sssEnd([false,why,d])},verdict=function(){var c=ph.querySelector(".st-cap");return c?(c.querySelector(".ts-badge")||{}).textContent||"":""};
    storyPlay("s2_ravens",{way:"wall",by:"the scene"});d.kind=G.story.plan.kind;d.first=(G.story.steps[0]||{}).k;
    return sssWalk("end").then(function(){return twUntil(function(){return G.story&&G.story.myth},20000)}).then(function(ok){if(!ok)return bad("no myth or fact at the end");d.chips=[].map.call(ph.querySelectorAll('.st-cap [data-st="myth"]'),function(x){return x.textContent});
      gsTap('.st-cap [data-st="myth"][data-pick="myth"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.right=G.story.mythPick;d.v1=verdict();return twUntil(function(){return G.story&&G.story.find},20000)}).then(function(r){if(Array.isArray(r))return r;
      d.find=!!(G.story&&G.story.find);if(G.story&&G.story.find)sssAim(G.story.find.box);return twUntil(function(){return G.story&&G.story.looking},20000)}).then(function(r){if(Array.isArray(r))return r;d.found=G.story&&G.story.found;gsTap('.st-cap [data-st="back"]');
      storyMemReset();storyPlay("s2_ravens",{way:"wall",by:"the scene"});return sssWalk("end")}).then(function(r){if(Array.isArray(r))return r;return twUntil(function(){return G.story&&G.story.myth},20000)}).then(function(r){if(Array.isArray(r))return r;
      gsTap('.st-cap [data-st="myth"][data-pick="fact"]');return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.wrong=G.story.mythPick;d.v2=verdict();return twUntil(function(){var s=G.story;if(s&&s.find)sssNext(s);return s&&s.looking},30000)}).then(function(r){if(Array.isArray(r))return r;
      gsTap('.st-cap [data-st="back"]');storyPlay("s3_opera",{way:"wall",by:"the scene"});d.s3=G.story.plan.end;storyEnd("the scene");
      if(d.kind!=="legend"||d.first!=="kind"||d.chips.length!==2||!d.right||!d.right.right||!/Myth/.test(d.v1)||!d.find||d.found!=="held"||!d.wrong||d.wrong.right||!/Not quite/.test(d.v2)||d.s3.kind!=="told"||!d.s3.held)
        return bad("myth or fact, its find or the two-asks rule did not play ("+JSON.stringify(d)+")");
      return sssEnd([true,"Legend, its line first; Myth or fact ("+d.chips.join(" · ")+"): Myth “"+d.v1+"”, the ship found ("+d.found+"); Fact “"+d.v2+"”; S3 next: told (held)",d])})}});

AGSCENES.push({id:"st_comic",where:"wall",label:"Stories · the tile comic: S2's panel unfolds beside its place on the wall and over the reel; the sound beat (close your eyes); Reduce Motion at once",
  q:T("nothing: tells Two ravens and a ship on the wall (its panel, then Next to the river's sound), then like a film, then with Reduce Motion","nada: conta Dois corvos e um navio na parede (o painel, depois Seguinte até ao som do rio), depois como um filme, depois com Reduzir movimento"),
  expect:T("On the wall the panel unfolds tile by tile beside the gate, labelled Drawn for you by the app · AI; the next beat dims the wall with Close your eyes and the river's sounds named; like a film the panel stands over the reel; with Reduce Motion it appears at once.","Na parede o painel desdobra-se azulejo a azulejo ao lado da porta, com Desenhado para ti pela app · IA; o momento seguinte escurece a parede com Fecha os olhos e os sons do rio nomeados; como filme o painel fica sobre o filme; com Reduzir movimento aparece de uma vez."),
  setup:function(){sssSetup()},
  act:function(){var d={},bad=function(why){return sssEnd([false,why,d])},at=function(id){return twUntil(function(){var s=G.story,st=stsStep();if(s&&st.k!=="beat")sssNext(s);return s&&st.k==="beat"&&s.plan.beats[st.i].id===id},20000)};
    storyPlay("s2_ravens",{way:"wall",by:"the scene"});return at("r1").then(function(ok){if(!ok)return bad("no first beat");var P0=G.story.panel;d.mid=P0?P0.n:-1;return gsWait(1900)}).then(function(r){if(Array.isArray(r))return r;var s=G.story,P0=s.panel,e=ph.querySelector(".st-panel");
      d.wall={rec:P0&&P0.rec,done:!!(P0&&P0.done),label:e?e.textContent:"",side:P0&&P0.side,canvas:!!(e&&e.querySelector("canvas"))};sssNext(s);return at("r2")}).then(function(r){if(Array.isArray(r))return r;return gsWait(600)}).then(function(r){if(Array.isArray(r))return r;var c=ph.querySelector(".st-cap");
      d.eyes={dim:ph.classList.contains("st-eyes"),cue:(ph.querySelector(".st-eyes-cue")||{}).textContent||"",sounds:!!(c&&/\[the river/.test(c.textContent)),panel:!!ph.querySelector(".st-panel"),bed:G.story.eyes&&G.story.eyes.rec};
      storyEnd("the scene");storyPlay("s2_ravens",{way:"film",by:"the scene"});return at("r1")}).then(function(r){if(Array.isArray(r))return r;return gsWait(1900)}).then(function(r){if(Array.isArray(r))return r;var P0=G.story.panel;d.film={on:!!ph.querySelector(".st-panel--film"),done:!!(P0&&P0.done)};
      storyEnd("the scene");twMotion("reduced");storyPlay("s2_ravens",{way:"film",by:"the scene"});return at("r1")}).then(function(r){if(Array.isArray(r))return r;return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;var P0=G.story.panel;d.rm={cut:!!(P0&&P0.cut),done:!!(P0&&P0.done)};storyEnd("the scene");twMotion("");
      if(d.wall.rec!=="s11_s2_panel"||!d.wall.done||d.mid>=64||!/Drawn for you by the app/.test(d.wall.label)||!d.wall.canvas||!d.eyes.dim||!/Close your eyes/.test(d.eyes.cue)||!d.eyes.sounds||d.eyes.panel||d.eyes.bed!=="h6_bed_river"||!d.film.on||!d.film.done||!d.rm.cut||!d.rm.done)
        return bad("the panel, the sound beat or their forms did not play ("+JSON.stringify(d)+")");
      return sssEnd([true,"the panel unfolded ("+d.mid+" tiles at its start, then all, "+d.wall.side+" of its place), “"+d.wall.label+"”; close your eyes: the wall dimmed, the river's bed, its sounds named; the film: over the reel; Reduce Motion: at once",d])})}});

AGSCENES.push({id:"st_card",where:"wall",label:"Stories · the visit card's Your stories: the stories heard this visit; its row Off",
  q:T("nothing: tells Seven months of opera, then opens 1.3 › Capture and share › Try › The visit card; then Your stories Off","nada: conta Sete meses de ópera e abre 1.3 › Capturar e partilhar › Experimentar › O cartão da visita; depois As tuas histórias desligado"),
  expect:T("The visit card says You heard 1 of the wall's 8 stories with Seven months of opera starred; with Your stories Off the row is left out.","O cartão da visita diz Ouviu 1 das 8 histórias da parede, com Sete meses de ópera em destaque; com As tuas histórias desligado a linha sai."),
  setup:function(){sssSetup();CDSC.k=D.app.capture.rows.stories},
  act:function(){var d={},put=function(r){D.app.capture.rows.stories=CDSC.k!==false;if(typeof capClose==="function")capClose();return sssEnd(r)},bad=function(why){return put([false,why,d])};
    storyPlay("s3_opera",{way:"film",by:"the scene"});return sssTell("myth").then(function(){d.heard=stMem().heard.slice();capDemo("card");return twUntil(function(){return vcLast.rows&&ph.querySelector(".cap-sheet")},8000)}).then(function(){return gsWait(600)}).then(function(){d.on={rows:(vcLast.rows||[]).slice(),st:vcLast.stories};
      D.app.capture.rows.stories=false;vcLast={};capDemo("card");return twUntil(function(){return!!vcLast.rows},8000)}).then(function(){d.off=(vcLast.rows||[]).slice();
      if(d.heard.indexOf("s3_opera")<0||d.on.rows.indexOf("stories")<0||!d.on.st||d.on.st.n!==1||d.on.st.names[0]!=="Seven months of opera"||d.off.indexOf("stories")>=0)return bad("the visit card's Your stories is not right ("+JSON.stringify(d)+")");
      return put([true,"the card: "+d.on.rows.join(", ")+"; “"+d.on.st.n+" of "+d.on.st.of+"”: "+d.on.st.names.join(", ")+"; Off: "+d.off.join(", "),d])})}});
var CDSC={k:null};
