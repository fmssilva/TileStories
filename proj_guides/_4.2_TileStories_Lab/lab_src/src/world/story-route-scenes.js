/* Ask the guide's console scenes for more routes (round P10.11; study _4.5 T3, T4, T7, §5.4, _4.5.1 §4.3, _4.9 §5.9 S5, F6, F9; Lab only),
   each through the developer's own controls:
   - rt_story: Explore › Tours › A ship comes in: S5 told on the wall as a route at Classic; each link beat walks the guide along the ledge
     to its stop (its marker pulsing); the captain's cameo with his hat on the guide's head, off for the guide's line after;
   - rt_choice: the dilemma at the square: The market plays its own beat at once, then the paths rejoin; again with The cargo;
   - rt_theme: the wall's welcome offers a topic route (ranked by the visitor's interest), started from its chip, its warm intro;
   - rt_butterfly: the wall tour playing, Explore › A ship comes in: the Butterfly; Switch; × (held); Explore's rows say Continue (stop n
     of m); Continue the wall tour at the stop it was cut at; (the Time round, call 193 b) the tour held by a card's balloon, Take me
     there asks the Butterfly too, the tour kept on the stack and resumed at its cut stop;
   - rt_prop: S1 from 6.4's Try, on the wall and like a film: Pombal's wig on the guide's head while he speaks;
   - rt_editor: 6.1 › A ship comes in › Type: Story › Its story; 6.4 › a beat's Link set to none changes 6.1's passive Its stops, Undo
     puts it back; the dilemma's Choice row; 7.1 › Props. */
var RSSC={};
/* the setup: a visitor at the wall (the story scenes' setup), no route playing or paused, Classic, Expert */
function rssSetup(){stsSetup("painting");if(G.story)storyEnd("the scene");rtEndRoute("the scene");ui.routeStack=[];D.wall.routes.forEach(function(r){rtDrop(r.id)});RSSC.k={len:P.profile.length,aud:P.profile.audience,ints:(P.profile.interests||[]).slice(),wl:D.app.welcome.on};
  P.profile.length="classic";P.profile.audience="expert";emit("profileChanged","audience");goScreen("main",{stop:"closed"});renderPhone(false)}
function rssEnd(r){if(G.story)storyEnd("the scene");if(G.azProp)azPropOff();var rs=ph.querySelector(".rs-ask");if(rs)rs.remove();ui.rsAsk=null;if(ui.wl&&ui.wl.phase)wlClose("the scene");rtEndRoute("the scene");ui.routeStack=[];
  var k=RSSC.k||{};if(k.len)P.profile.length=k.len;if(k.aud)P.profile.audience=k.aud;if(k.ints)P.profile.interests=k.ints;if(k.wl!=null)D.app.welcome.on=k.wl;emit("profileChanged","audience");return stsEnd(r)}
/* Explore › Tours: the row of a route, tapped as the visitor does */
function rssExploreRow(id){goScreen("explore",{stop:"closed"});renderPhone(false);return gsWait(500).then(function(){var r=ph.querySelector('[data-xproute="'+id+'"]');if(!r)return null;var t=r.textContent;r.scrollIntoView({block:"center"});return gsWait(200).then(function(){gsTouch(r);return t})})}
/* Next on the wall's caption (a dilemma: its first pick), until the step k (or, for "choice", until the dilemma waits); cb(step, story) at each step */
function rssWalk(until,cb){var n=0;return new Promise(function(res){(function go(){var s=G.story,st=s&&s.steps[s.step]||{};if(!s||n++>40)return res(false);if(st.k===until||s.choosing&&until==="choice")return res(true);
  twUntil(function(){return!G.timeGlide},4000).then(function(){return gsWait(450)}).then(function(){if(cb)cb(st,s);var t=s.way==="film"&&!s.looking?ph.querySelector(".st-reel__frame"):ph.querySelector('.st-cap [data-st="next"]');if(s.choosing&&until==="choice")return res(true);if(s.choosing){gsTap('.st-cap [data-pick="a"]');return gsWait(300)}if(!t||s.offer)return res(false);gsTouch(t);return gsWait(300)}).then(go)})()})}
function rssBeat(st,s){return st&&st.i!=null?s.plan.beats[st.i]:null}

AGSCENES.push({id:"rt_story",where:"wall",label:"Routes · Explore › Tours › A ship comes in: the story route, its links walk the ledge, the captain's hat on the guide's head",
  q:T("nothing: opens Explore, taps A ship comes in, then Next at each beat","nada: abre Explorar, toca em Chega um navio e depois em Seguinte a cada momento"),
  expect:T("S5 is told on the wall at Classic, four stops (the river, the square, the palace, the bells); at each link the guide walks along the ledge to the next stop, its marker pulsing; the captain speaks with his hat on the guide's head, and the guide takes it off for its own line.","A S5 é contada na parede em Clássica, quatro paragens (o rio, a praça, o paço, os sinos); a cada ligação o guia caminha pela borda até à paragem seguinte, o marcador a pulsar; o capitão fala com o chapéu na cabeça do guia, e o guia tira-o para a sua própria frase."),
  setup:function(){rssSetup()},
  act:function(){var d={links:[],hat:"",hatOn:"",after:""},bad=function(why){return rssEnd([false,why,d])};
    return rssExploreRow("ship_route").then(function(t){d.row=t;return twUntil(function(){return G.story&&G.story.route==="ship_route"},4000)}).then(function(ok){if(!ok)return bad("Explore's row did not start the story route");var s=G.story;d.by=s.by;d.stops=s.plan.stops.slice();d.way=s.way;
      return rssWalk("look",function(st,s2){var b=rssBeat(st,s2);if(!b)return;var w=ph.querySelector(".azwalker.az-wall");
        if(b.link)d.links.push(b.id+">"+b.link+":"+(s2.linking===b.link?"walk":"no")+(w?"":"(no guide)")+(s2.lit&&s2.lit.place===b.link?":lit":""));
        if(b.cameo){d.hat=G.azProp?G.azProp.id:"";var I=Azu3D.propInfo();d.hatOn=I?I.parent:(ph.querySelector(".az-prop")?"sprite":"");d.card=!!ph.querySelector(".st-cameo .st-guide")}
        if(b.id==="l1")d.after=G.azProp?"still on":"off"})}).then(function(r){if(Array.isArray(r))return r;
      var A=d.stops.join();if(!r||d.way!=="wall"||A!=="arched_gate,twin_tower_church,ribeira_palace,domed_church"||d.links.length!==3||d.links.some(function(x){return!/:walk(:lit)?$/.test(x)})||d.hat!=="captain_hat"||!d.hatOn||d.after!=="off"||!d.card)
        return bad("the story route did not walk its links or wear the captain's hat ("+JSON.stringify(d)+")");
      return rssEnd([true,"Classic: "+d.stops.length+" stops ("+A+"); the links "+d.links.join(", ")+"; the captain's hat on the "+d.hatOn+", off at the link",d])})}});

AGSCENES.push({id:"rt_choice",where:"wall",label:"Routes · S5's dilemma at the square: a pick plays its own beat at once, then the paths rejoin",
  q:T("nothing: plays A ship comes in, taps The market at the square; again with The cargo","nada: põe Chega um navio a tocar, toca em O mercado na praça; e de novo com A carga"),
  expect:T("At the square the guide asks: the cargo or the market? The market's beat plays at once (fish, oranges, bread), then the join line, then the story walks on to the palace; the cargo's the same way.","Na praça o guia pergunta: a carga ou o mercado? O momento do mercado toca logo (peixe, laranjas, pão), depois a frase que junta, e a história segue para o paço; a carga da mesma maneira."),
  setup:function(){rssSetup()},
  act:function(){var d={},bad=function(why){return rssEnd([false,why,d])};
    var one=function(k){if(G.story)storyEnd("again");rtStart("ship_route",{why:"the scene"});return rssWalk("choice").then(function(ok){if(!ok)return{k:k,ok:false};var chips=[].map.call(ph.querySelectorAll('.st-cap [data-st="pick"]'),function(x){return x.textContent});
      gsTap('.st-cap [data-pick="'+k+'"]');return twUntil(function(){var s=G.story,st=s&&s.steps[s.step];return s&&st&&st.i!=null&&s.plan.beats[st.i].id==="l2"},30000).then(function(r){var s=G.story;return{k:k,ok:r,chips:chips,chose:s&&s.chose,seen:s?s.seen.slice():[]}})})};
    return one("b").then(function(a){d.b=a;return one("a")}).then(function(b){d.a=b;var B=d.b,A=d.a;
      if(!B.ok||!A.ok||B.chips.join()!=="The cargo,The market"||B.chose.id!=="t3b"||A.chose.id!=="t3a"||B.seen.indexOf("t3b")<0||B.seen.indexOf("t3a")>=0||A.seen.indexOf("t3a")<0||B.seen.slice(-1)[0]!=="l2"||A.seen.slice(-1)[0]!=="l2")
        return bad("the dilemma did not play the picked branch and rejoin ("+JSON.stringify(d)+")");
      return rssEnd([true,"the market: "+B.seen.join(", ")+" · the cargo: "+A.seen.join(", ")+" (each rejoins at l2)",d])})}});

AGSCENES.push({id:"rt_theme",where:"wall",label:"Routes · a topic route from the topics, offered at the wall's welcome (ranked by the visitor's interest), started from its chip",
  q:T("nothing: plays the wall's welcome for a visitor who likes architecture, taps the topic route's chip","nada: põe as boas-vindas da parede a tocar para um visitante que gosta de arquitetura e toca no botão da visita temática"),
  expect:T("The welcome offers, beside its tour, at most three other routes, the visitor's topic first; its chip starts that topic's route at its first stop, with its warm intro.","As boas-vindas oferecem, ao lado da visita, no máximo três outras visitas, o tema do visitante primeiro; o botão começa a visita desse tema na primeira paragem, com a sua introdução calorosa."),
  setup:function(){rssSetup();P.profile.interests=["architecture"];D.app.welcome.on=true},
  act:function(){var d={},bad=function(why){return rssEnd([false,why,d])};d.themes=rthRanked().map(function(r){return r.id+":"+rthStops(r).length});
    wlPlay("the scene");return twUntil(function(){return!!ph.querySelector('.wl-doors [data-wl^="route:"]')},12000).then(function(ok){d.chips=[].map.call(ph.querySelectorAll('.wl-doors [data-wl^="route:"]'),function(x){return x.dataset.wl+"="+x.textContent});
      if(!ok)return bad("the welcome offered no other route ("+JSON.stringify(d)+")");gsTap('.wl-doors [data-wl="route:theme:architecture"]');return twUntil(function(){return ui.route&&ui.route.id==="theme:architecture"&&G.on},8000)}).then(function(r){if(Array.isArray(r))return r;
      var R=ui.route;d.started=!!r;d.stops=R?R.stops.length:0;d.entry=R?R.entry:"";
      if(!r||d.chips.length>ROUTE_FLEX.welcome_max||!/^route:theme:architecture=/.test(d.chips[0]||"")||d.stops<3||!/Architecture/.test(d.entry)||/^Now /.test(d.entry))return bad("the topic route was not offered first or did not start with its intro ("+JSON.stringify(d)+")");
      return rssEnd([true,"the welcome's routes: "+d.chips.join(" · ")+"; started: "+d.stops+" stops, “"+d.entry+"”",d])})}});

AGSCENES.push({id:"rt_butterfly",where:"wall",label:"Routes · Parallel Tracks: another route mid-route asks the Butterfly; Switch; Continue from Explore at the cut stop",
  q:T("nothing: plays the wall tour, opens Explore, taps A ship comes in, Switch, then × on the story, then Explore › the wall tour's Continue","nada: põe a visita da parede a tocar, abre Explorar, toca em Chega um navio, Mudar, depois × na história e Explorar › Continuar da visita da parede"),
  expect:T("The guide asks “Switch to “A ship comes in”? Your place here is kept”; Switch plays the story, the wall tour paused on the stack; after ×, Explore's rows both say Continue the tour (stop n of m); the wall tour's Continue goes back to the stop it was cut at. Then a tap on Castle Hill holds the tour (its card's balloon); Take me there asks the Butterfly too, Switch keeps the tour on the stack, and Continue after it resumes at its cut stop.","O guia pergunta «Mudar para «Chega um navio»? O seu lugar aqui fica guardado»; Mudar toca a história, a visita da parede em pausa na pilha; depois do ×, as duas linhas de Explorar dizem Continuar a visita (paragem n de m); o Continuar da visita da parede volta à paragem onde foi cortada. Depois um toque na Colina do Castelo segura a visita (o balão do seu cartão); Levar-me lá também pergunta pela Borboleta, Mudar guarda a visita na pilha e o Continuar depois retoma na paragem cortada."),
  setup:function(){rssSetup()},
  act:function(){var d={},bad=function(why){return rssEnd([false,why,d])};rtStart("wall_tour",{why:"the scene"});
    return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},8000).then(function(ok){if(!ok)return bad("the wall tour did not start");d.cut=ui.route.stops[ui.route.i].place;return gsWait(1200)}).then(function(r){if(Array.isArray(r))return r;
      return rssExploreRow("ship_route")}).then(function(r){if(Array.isArray(r))return r;return twUntil(function(){return!!ph.querySelector(".rs-ask")},3000)}).then(function(r){if(Array.isArray(r))return r;d.ask=(ph.querySelector(".rs-ask")||{}).textContent||"";
      if(!r)return bad("no Butterfly ("+JSON.stringify(d)+")");gsTap('.rs-ask [data-rsw="yes"]');return twUntil(function(){return G.story&&G.story.route==="ship_route"},5000)}).then(function(r){if(Array.isArray(r))return r;d.switched=!!r;d.stack=ui.routeStack.map(function(x){return x.id});
      return gsWait(1500).then(function(){gsTap('.st-cap [data-st="stop"]');return gsWait(400)})}).then(function(r){if(Array.isArray(r))return r;d.stack2=ui.routeStack.map(function(x){return x.id+"@"+(x.kind==="story"?x.stop:(x.state.done||[]).length)});
      goScreen("explore",{stop:"closed"});renderPhone(false);return gsWait(500)}).then(function(r){if(Array.isArray(r))return r;var row=function(id){var e=ph.querySelector('[data-xproute="'+id+'"]');return e?e.textContent:""};d.rowTour=row("wall_tour");d.rowShip=row("ship_route");
      var e=ph.querySelector('[data-xproute="wall_tour"]');if(!e)return bad("no wall tour row");gsTouch(e);return twUntil(function(){return ui.route&&ui.route.id==="wall_tour"&&ui.route.i>=0},8000)}).then(function(r){if(Array.isArray(r))return r;var R=ui.route;d.back=R?R.stops[R.i].place:"";
      if(!/Switch to/.test(d.ask)||!/kept/.test(d.ask)||!d.switched||d.stack.join()!=="wall_tour"||d.stack2.length!==2||!/Continue the tour \(stop \d+ of \d+\)/.test(d.rowTour)||!/Continue the tour \(stop \d+ of \d+\)/.test(d.rowShip)||d.back!==d.cut)
        return bad("the Butterfly, the stack or Continue did not work ("+JSON.stringify(d)+")");
      // (call 193 b, the Time round) any detour keeps the route: the wall tour held by a tap on Castle Hill (its card's balloon), then
      // Take me there from that balloon asks the Butterfly too; Switch puts the wall tour on the stack; ending the other route offers it back
      return twUntil(function(){return ui.route&&ui.route.phase==="stop"&&G.on},8000)}).then(function(r){if(Array.isArray(r))return r;d.cut2=ui.route?ui.route.stops[ui.route.i].place:"";
      firstAnswer("world.tap",placeById("castle_hill"));return twUntil(function(){return!ui.route&&!!ui.routeHeld&&ui.tap&&ui.tap.id==="castle_hill"},4000)}).then(function(r){if(Array.isArray(r))return r;d.held2=!!r;
      if(!r)return bad("the tap did not hold the wall tour ("+JSON.stringify(d)+")");tapAct("take");return twUntil(function(){return!!ph.querySelector(".rs-ask")},3000)}).then(function(r){if(Array.isArray(r))return r;
      d.ask2=(ph.querySelector(".rs-ask")||{}).textContent||"";if(!r)return bad("Take me there with the tour held by a card did not ask the Butterfly ("+JSON.stringify(d)+")");gsTap('.rs-ask [data-rsw="yes"]');
      return twUntil(function(){return ui.route&&ui.route.id==="take"},5000)}).then(function(r){if(Array.isArray(r))return r;d.stack3=ui.routeStack.map(function(x){return x.id});if(!r||d.stack3.indexOf("wall_tour")<0)return bad("Switch did not keep the held wall tour on the stack ("+JSON.stringify(d)+")");
      rtEndRoute("the scene's End");return gsWait(300)}).then(function(r){if(Array.isArray(r))return r;d.offer=rtHeldOffer("wall_tour");if(!d.offer)return bad("the held wall tour is not offered back ("+JSON.stringify(d)+")");
      rtContinue("wall_tour");return twUntil(function(){return ui.route&&ui.route.id==="wall_tour"&&ui.route.i>=0},8000)}).then(function(r){if(Array.isArray(r))return r;d.back2=ui.route?ui.route.stops[ui.route.i].place:"";
      if(d.back2!==d.cut2)return bad("Continue after the card's detour did not resume at the cut stop ("+JSON.stringify(d)+")");
      return rssEnd([true,"“"+d.ask.slice(0,70)+"”; Switch; the stack "+d.stack2.join(", ")+"; Explore: “"+d.rowTour.slice(0,60)+"”; Continue back at "+d.back+"; held by a card: Take me there asks “"+d.ask2.slice(0,40)+"”, the stack "+d.stack3.join(", ")+", Continue at "+d.back2,d])})}});

AGSCENES.push({id:"rt_prop",where:"wall",label:"Routes · the cameo's prop: Pombal's wig on the guide's head in S1, on the wall and in the reel",
  q:T("nothing: in Experiences › 6.4 presses S1's Try ▶ On the wall, then Next to Pombal; then ▶ Like a film, the same","nada: em Experiências › 6.4 carrega em Experimentar ▶ Na parede da S1, depois Seguinte até ao Pombal; depois ▶ Como um filme, o mesmo"),
  expect:T("When Pombal speaks the guide wears the wig (on its 3D model's head, or drawn on its picture), in the cameo's card; it takes it off for its own line after. The same in the reel.","Quando o Pombal fala o guia põe a peruca (na cabeça do modelo 3D, ou desenhada na imagem), no cartão do cameo; tira-a para a sua própria frase a seguir. O mesmo no filme."),
  setup:function(){rssSetup();ui.tab="exp";ui.level=9;ui.storyEd="s1_pombal";ui.op["sty:s1_pombal"]=true;renderAll(false)},
  act:function(){var d={},bad=function(why){return rssEnd([false,why,d])};
    var way=function(w){var b=ed.querySelector('[data-sttry="'+w+'|s1_pombal"]');if(!b)return Promise.resolve({w:w,ok:false});if(G.story)storyEnd("again");b.click();var o={w:w};
      return twUntil(function(){return G.story&&G.story.way===w},3000).then(function(){return rssWalk("look",function(st,s){var x=rssBeat(st,s);if(!x)return;if(x.id==="p3"){o.prop=G.azProp?G.azProp.id:"";var I=Azu3D.propInfo();o.on=I?I.parent:(ph.querySelector(".st-guide .az-prop")?"sprite":"");o.card=!!ph.querySelector(".st-cameo .st-guide")}
        if(x.id==="p5")o.after=G.azProp?"still on":"off"})}).then(function(){return o})};
    return way("wall").then(function(a){d.wall=a;return way("film")}).then(function(b){d.film=b;var ok=function(o){return o.prop==="wig"&&!!o.on&&o.card&&o.after==="off"};
      if(!ok(d.wall)||!ok(d.film))return bad("the wig was not on the guide's head while Pombal spoke ("+JSON.stringify(d)+")");
      return rssEnd([true,"the wall: the wig on the "+d.wall.on+"; the reel: on the "+d.film.on+"; off after, both",d])})}});

AGSCENES.push({id:"rt_editor",where:"editor",label:"Routes · the Editor: 6.1 Type: Story › Its story; 6.4's Link changes 6.1's passive Its stops (Undo back); the Choice row; 7.1's Props",
  q:T("nothing: opens 6.1 › A ship comes in, then 6.4 › S5's bells link set to none, back to 6.1, Undo; then 7.1 › Look","nada: abre 6.1 › Chega um navio, depois 6.4 › a ligação dos sinos da S5 posta a nenhuma, de volta à 6.1, Desfazer; depois 7.1 › Aspeto"),
  expect:T("6.1 shows the story route with Type: Story and Its story (S5) and its stops from the links; in 6.4 the bells' Link set to none drops the Domed church from Classic's stops; Undo brings it back; S5's dilemma shows its Choice; 7.1 lists the wig and the captain's hat.","A 6.1 mostra a visita da história com Tipo: História e A sua história (S5) e as paragens das ligações; na 6.4 a ligação dos sinos posta a nenhuma tira a Igreja da cúpula das paragens da Clássica; Desfazer devolve-a; o dilema da S5 mostra a sua Escolha; a 7.1 lista a peruca e o chapéu do capitão."),
  setup:function(){rssSetup();goScreen("main",{stop:"closed"})},
  act:function(){var d={},bad=function(why){return rssEnd([false,why,d])},open=function(tab,fo,extra){ui.tab=tab;ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op[fo]=true;(extra||[]).forEach(function(k){ui.op[k]=true});renderAll(false);return gsWait(500)},
      rowTxt=function(lab){var r=[].filter.call(ed.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&l.textContent.trim().indexOf(lab)===0})[0];return r?r.textContent:""},i=D.wall.routes.map(function(r){return r.id}).indexOf("ship_route"),j=D.wall.stories.map(function(s){return s.id}).indexOf("s5_ship");
    ui.routeEd="ship_route";return open("exp","route:ship_route").then(function(){d.type=!!ed.querySelector('[data-seg="@D.wall.routes.'+i+'.type"],[data-path="D.wall.routes.'+i+'.type"]')||/Type/.test(rowTxt("Type"));d.story=(ed.querySelector('[data-sel="@D.wall.routes.'+i+'.story"]')||{}).value;d.s0=rowTxt("Its stops");
      ui.storyEd="s5_ship";var bi=D.wall.stories[j].beats.map(function(b){return b.id}).indexOf("l3");d.u0=undoCan().undo;return open("exp","sty:s5_ship",["stb:s5_ship:l3","stb:s5_ship:t3"]).then(function(){var cf=ed.querySelector('[data-fo="stb:s5_ship:t3"]');d.choice=cf?[].filter.call(cf.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&/^Choice/.test(l.textContent.trim())}).map(function(x){return x.textContent}).join(""):"";var s=ed.querySelector('[data-sel="@D.wall.stories.'+j+'.beats.'+bi+'.link"]');if(!s)return false;
        s.value="";s.dispatchEvent(new Event("change",{bubbles:true}));return gsWait(500).then(function(){return true})})}).then(function(ok){if(!ok)return bad("6.4 shows no Link on the bells' beat ("+JSON.stringify(d)+")");d.u1=undoCan().undo;ui.routeEd="ship_route";return open("exp","route:ship_route")}).then(function(r){if(Array.isArray(r))return r;d.s1=rowTxt("Its stops");
      undo();renderAll(false);return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;d.s2=rowTxt("Its stops");return open("guide","gt:look",["n:7.1","s7mascot"])}).then(function(r){if(Array.isArray(r))return r;d.props=rowTxt("Props");
      var cls=function(t){return(/Normal: ([^·]*)/.exec(t)||[])[1]||""};
      if(d.story!=="s5_ship"||!/Domed church/.test(cls(d.s0))||/Domed church/.test(cls(d.s1))||d.u1!==d.u0+1||d.s2!==d.s0||!/The cargo/.test(d.choice)||!/Worn by: Bury the dead/.test(d.props)||!/The ship's captain/.test(d.props))
        return bad("the Editor's rows did not edit the story route in place ("+JSON.stringify(d)+")");
      return rssEnd([true,"6.1 Its story s5_ship; Classic's stops “"+cls(d.s0).trim()+"” → “"+cls(d.s1).trim()+"”, Undo back; the Choice “"+d.choice.slice(0,50)+"”; 7.1 Props: the wig and the captain's hat",d])})}});
