/* Ask the guide's console scenes for the beat: stories on the wall and like a film (round B3, calls 178, 187; study _4.9; Lab only),
   each through the developer's own controls:
   - st_wall: the palace's card › its Story block › Tell it on the wall: each beat lights its target (the spotlight, the aim target) in
     the plan's order, Next by Next; Look up offers Another story here · Back to the wall; Back ends it, the wall's time home;
   - st_film: the card's ▶ Watch: the reel (upright, its segments one a beat), a tap moves forward and the frame glides to the next
     detail; Look up gives the wall back (the aim on the last place) with the two chips;
   - st_pombal: Experiences › 6.4 › S1's Try ▶ On the wall at Classic: its beats set the wall's time by its acts (1755 with the zoom's 09:40,
     1758, today), "people say" on the disputed beat (and said once), the cameo's card "as he might have said";
   - st_square: S4 on the square's card, Tell it on the wall: the find's ladder (the hint at 6 s), then the visitor aims at the square
     and holds (found); the end's offer Yes plays the show's square part, labelled Added by the app; then Look up;
   - st_editor: Experiences › 6.4 › S1, a beat's Length changed by its select: the passive Plays in line changes; Undo puts it back; the
     palace's card's Story block shows its story rows in place (Kind, How sure, Hook, The end). */
/* the scene's state restored: no story, the palace's card the open point, the wall home */
function stsEnd(r){if(G.story)storyEnd("the scene");pointOpen("painting");if(timeAway())timeHome("home");ui.tab="places";goScreen("main",{stop:"closed"});return wmsPut(r)}
/* the setup: a visitor at the wall (the scenes' wmsSetup), no way kept for the show, the guide's offer quiet, a card open at Full */
function stsSetup(pt){ctsSetup();sgMem().showWay="";storyMemReset();pointOpen(pt||"painting");goScreen("main",{stop:"full"});renderPhone(false)}
/* the card's Story block's button (film | wall) pressed as the visitor does */
function stsCardPlay(way){return gsWait(500).then(function(){var b=ph.querySelector('[data-stplay^="'+way+'|"]');if(!b)return false;b.scrollIntoView({block:"center"});return gsWait(200).then(function(){gsTouch(b);return twUntil(function(){return G.story&&G.story.way===way},4000)})})}
/* the step running now */
function stsStep(){var s=G.story;return s&&s.steps[s.step]||{}}
/* Next (the wall's caption) or a tap on the reel, until the step k; at each beat cb(beat) records what shows */
function stsWalk(until,cb){var n=0;return new Promise(function(res){(function go(){var s=G.story,st=stsStep();if(!s||n++>40)return res(false);if(st.k===until)return res(true);
  var b=st.k==="beat"?s.plan.beats[st.i]:null;twUntil(function(){return!G.timeGlide},4000).then(function(){return gsWait(350)}).then(function(){if(b&&cb)cb(b,s);
    var t=s.way==="film"&&!s.looking?ph.querySelector(".st-reel__frame"):ph.querySelector('.st-cap [data-st="next"]');if(!t||s.offer)return res(false);gsTouch(t);return gsWait(250)}).then(go)})()})}

AGSCENES.push({id:"st_wall",where:"wall",label:"Stories · the card's Story block › Tell it on the wall: the beats light their targets in order; Look up; Back to the wall",
  q:T("nothing: opens the palace's card, presses Tell it on the wall, then Next at each beat, then Back to the wall","nada: abre o cartão do paço, carrega em Contar na parede, depois em Seguinte a cada momento e por fim em Voltar à parede"),
  expect:T("The guide tells the palace's story on the wall: each beat lights its part (the rest dimmed) with the aim target on it, in order; it ends on Look up with Another story here and Back to the wall.","O guia conta a história do paço na parede: cada momento acende a sua parte (o resto escurece) com a mira em cima, por ordem; acaba em Olhe para cima, com Outra história aqui e Voltar à parede."),
  setup:function(){stsSetup("painting")},
  act:function(){var d={lit:[],aim:0},bad=function(why){return stsEnd([false,why,d])};
    return stsCardPlay("wall").then(function(ok){if(!ok)return bad("Tell it on the wall did not start the story on the wall");d.plan=G.story.plan.beats.map(function(b){return b.id});
      return stsWalk("look",function(b,s){var L0=s.lit,W0=WORLD.told;d.lit.push(b.id+":"+(L0&&L0.box===b.where.box&&W0&&W0.box===b.where.box?"lit":"no"));if(ph.querySelector(".wch-aim,.wch-arrow"))d.aim++})}).then(function(r){if(Array.isArray(r))return r;
      d.chips=[].map.call(ph.querySelectorAll('.st-cap [data-st]'),function(x){return x.dataset.st});if(!r||d.lit.length!==d.plan.length||d.lit.some(function(x){return!/:lit$/.test(x)})||d.lit.map(function(x){return x.split(":")[0]}).join()!==d.plan.join()||d.aim<d.plan.length||d.chips.join()!=="another,back")return bad("the beats did not light their targets in order, or Look up has not its two chips ("+JSON.stringify(d)+")");
      gsTap('.st-cap [data-st="back"]');return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;d.end=G.storyLast&&G.storyLast.why;d.home=!timeAway();if(G.story||d.end!=="back to the wall"||!d.home)return bad("Back to the wall did not end it with the wall home ("+JSON.stringify(d)+")");
      return stsEnd([true,d.plan.length+" beats lit in order ("+d.plan.join(", ")+"), the aim on each; Look up: Another story here · Back to the wall; back, the wall home",d])})}});

AGSCENES.push({id:"st_film",where:"wall",label:"Stories · the card's ▶ Watch: the reel, its segments, a tap forward, Look up with the aim target",
  q:T("nothing: opens the palace's card, presses Watch, taps the reel at each beat","nada: abre o cartão do paço, carrega em Ver e toca no filme a cada momento"),
  expect:T("An upright reel frames each beat's detail, one segment a beat; a tap moves forward and the frame glides to the next; at the end the wall comes back with the aim target on the palace and the two chips.","Um filme ao alto enquadra o pormenor de cada momento, um segmento por momento; um toque avança e o enquadramento desliza para o seguinte; no fim a parede volta, com a mira no paço e os dois botões."),
  setup:function(){stsSetup("painting")},
  act:function(){var d={frames:[],taps:0},bad=function(why){return stsEnd([false,why,d])};
    return stsCardPlay("film").then(function(ok){if(!ok||!ph.querySelector(".st-reel"))return bad("Watch did not open the reel");d.segs=ph.querySelectorAll(".st-reel__segs i").length;d.n=G.story.plan.beats.length;
      return stsWalk("look",function(b,s){d.frames.push(Math.round(ui.camZoom*1000)/1000+"@"+Math.round(ui.camX*100)/100+","+Math.round(ui.camY*100)/100)})}).then(function(r){if(Array.isArray(r))return r;
      d.taps=G.story?G.story.taps:0;d.reel=!!ph.querySelector(".st-reel");d.aim=!!ph.querySelector(".wch-aim,.wch-arrow");d.chips=[].map.call(ph.querySelectorAll('.st-cap [data-st]'),function(x){return x.dataset.st});
      var moved=d.frames.filter(function(f,i){return i&&f!==d.frames[i-1]}).length;
      if(!r||d.segs!==d.n||d.frames.length!==d.n||moved<Math.min(3,d.n-1)||d.taps<d.n||d.reel||!d.aim||d.chips.indexOf("back")<0)return bad("the reel did not frame each beat, move forward by a tap and end on Look up ("+JSON.stringify(d)+")");
      gsTap('.st-cap [data-st="back"]');return stsEnd([true,"the reel: "+d.segs+" segments, "+d.taps+" taps forward, the frame moved "+moved+" times; Look up: the wall back, the aim on the palace, "+d.chips.join(" · "),d])})}});

AGSCENES.push({id:"st_pombal",where:"wall",label:"Stories · S1 Pombal at Classic (6.4's Try): its acts by reference set the wall's time; people say; the cameo's label",
  q:T("nothing: in Experiences › 6.4 Stories presses S1's Try ▶ On the wall, then Next at each beat","nada: em Experiências › 6.4 Histórias carrega em Experimentar ▶ Na parede da S1 e depois em Seguinte a cada momento"),
  expect:T("At Classic: the first beat sets the wall at 1755 with the zoom's 09:40 (the cracks); People say shows on the king's beat and is said once; Pombal's card says as he might have said; the arcades' beat sets 1758, the last today.","Em Clássica: o primeiro momento põe a parede em 1755 com as 09:40 do zoom (as fendas); Diz-se aparece no momento do rei e é dito uma vez; o cartão de Pombal diz como talvez tivesse dito; o momento das arcadas põe 1758, o último hoje."),
  setup:function(){stsSetup("painting");goScreen("main",{stop:"closed"});ui.tab="exp";ui.level=9;ui.storyEd="s1_pombal";ui.op["sty:s1_pombal"]=true;renderAll(false)},
  act:function(){var d={at:{}},bad=function(why){return stsEnd([false,why,d])},yr=function(){return timeYear("years",timeState().years)};
    var b=ed.querySelector('[data-sttry="wall|s1_pombal"]');if(!b)return Promise.resolve(bad("6.4 shows no Try for S1"));b.click();
    return twUntil(function(){return G.story&&G.story.id==="s1_pombal"},3000).then(function(ok){if(!ok)return bad("Try did not tell S1");d.plan=G.story.plan.beats.map(function(x){return x.id});
      return stsWalk("look",function(x){var z=timeState().zoom,c=ph.querySelector(".st-cap");d.at[x.id]={y:Math.round(yr()),z:z?z.id+"@"+z.v:"",ps:!!(c&&/People say/.test(c.textContent)),cam:(ph.querySelector(".st-cameo")||{}).textContent||""}})}).then(function(r){if(Array.isArray(r))return r;
      d.said=(G.story?G.story.said:[]).filter(function(t){return t===TXT("st_people_say_line")}).length;var A=d.at,ref=storyOf("s1_pombal").beats[0];d.ref=!!ref.act&&ref.act.key;
      if(!r||d.plan.join()!=="p1,p2,p3,p5,p6,p7,p8"||A.p1.y!==1755||A.p1.z!=="hl_quake@1"||!A.p2.ps||d.said!==1||!/as he might have said/.test(A.p3.cam)||A.p7.y!==1758||A.p8.y<2000||d.ref!=="quake")return bad("S1 did not set the time by its acts with its honesty labels ("+JSON.stringify(d)+")");
      return stsEnd([true,"Classic: "+d.plan.join(", ")+"; p1 at 1755 (zoom 09:40), p7 at 1758, p8 today; People say on p2 (said once); the cameo “"+A.p3.cam+"”",d])})}});

AGSCENES.push({id:"st_square",where:"wall",label:"Stories · S4 The empty square on the wall: the find's ladder, the aim and hold, the end's offer (Added by the app), Look up",
  q:T("nothing: opens the square's card, presses Tell it on the wall, waits for the hint, aims at the square and holds, then Yes to the offer","nada: abre o cartão da praça, carrega em Contar na parede, espera pela pista, aponta para a praça e segura, e depois Sim à oferta"),
  expect:T("The hook asks what is missing; after 6 s the hint (Look for people…); aimed at the square and held, it is found; at the end Yes fills the square with people, labelled Added by the app; then Look up.","O gancho pergunta o que falta; aos 6 s a pista (Procure pessoas…); apontada a praça e segurada, fica encontrada; no fim Sim enche a praça de gente, com Acrescentado pela app; depois Olhe para cima."),
  setup:function(){stsSetup("square")},
  act:function(){var d={},bad=function(why){return stsEnd([false,why,d])};
    return stsCardPlay("wall").then(function(ok){if(!ok)return bad("Tell it on the wall did not start S4");d.kind=G.story.plan.kind;return twUntil(function(){return stsStep().k==="find"},30000)}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("no find after the hook");
      return twUntil(function(){var c=ph.querySelector(".st-cap");return c&&/Look for people/.test(c.textContent)},9000)}).then(function(r){if(Array.isArray(r))return r;d.hint=r;
      // the visitor turns the phone to the square (the Lab's camera stands in for the phone's pose)
      var F=G.story.find;wchFilmPut({cx:(F.box.x0+F.box.x1)/2,cy:(F.box.y0+F.box.y1)/2,span:D.wall.plane.w*0.2});camPaint();camLayer();return twUntil(function(){return G.story&&G.story.found},4000)}).then(function(r){if(Array.isArray(r))return r;d.found=G.story&&G.story.found;
      return stsWalk("end").then(function(){return twUntil(function(){return G.story&&G.story.offer},20000)})}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("the end offered nothing ("+JSON.stringify(d)+")");
      gsTap('.st-cap [data-st="yes"]');return gsWait(600)}).then(function(r){if(Array.isArray(r))return r;var c=ph.querySelector(".st-cap");d.added=G.story&&G.story.added;d.label=!!(c&&/Added by the app/.test(c.textContent));d.sq1=lifeNow().filter(function(x){return x.id==="sq1"&&x.run>=0}).length;
      return twUntil(function(){return G.story&&G.story.looking},12000)}).then(function(r){if(Array.isArray(r))return r;d.look=r;
      if(d.kind!=="curiosity"||!d.hint||d.found!=="held"||d.added!=="sq1"||!d.label||!d.look)return bad("S4's find, ladder or end offer did not play ("+JSON.stringify(d)+")");
      return stsEnd([true,"Curiosity; the hint at 6 s; found by aiming and holding; Yes: sq1 plays, labelled Added by the app; Look up",d])})}});

AGSCENES.push({id:"st_editor",where:"editor",label:"Stories · the Editor: 6.4 Stories (S1 in place) and the card's Story block rows; a beat's Length changes the passive Plays in line; Undo",
  q:T("nothing: opens Experiences › 6.4 Stories › S1, sets the king's beat to Deep only, then Undo; then Places › the palace › 7 Card › its Story block","nada: abre Experiências › 6.4 Histórias › S1, põe o momento do rei em Só Aprofundada e depois Desfazer; depois Locais › o paço › 7 Cartão › o seu bloco História"),
  expect:T("6.4 lists Automatic · from the cards first, then S1 with its rows and beats; the king's beat at Deep only shortens Classic in the Plays in line; Undo brings it back; the palace's Story block has its story rows in place.","A 6.4 lista primeiro Automático · dos cartões e depois a S1 com as suas linhas e momentos; o momento do rei em Só Aprofundada encurta a Clássica na linha Dura; Desfazer devolve-a; o bloco História do paço tem as suas linhas no lugar."),
  setup:function(){stsSetup("painting");goScreen("main",{stop:"closed"});ui.tab="exp";ui.level=9;ui.storyEd="s1_pombal";Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["sty:s1_pombal"]=true;ui.op["stb:s1_pombal:p2"]=true;renderAll(false)},
  act:function(){var d={},bad=function(why){return stsEnd([false,why,d])},line=function(){var r=[].filter.call(ed.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&/^Plays in/.test(l.textContent)})[0];return r?r.textContent:""};
    d.items=[].map.call(ed.querySelectorAll('[data-fo^="sty:"] > summary'),function(x){return x.textContent.slice(0,30)});d.l0=line();d.u0=undoCan().undo;
    var s=ed.querySelector('[data-sel="@D.wall.stories.0.beats.1.tags.len"]');if(!s||!d.l0)return Promise.resolve(bad("6.4 shows no S1 rows or no Length on the king's beat ("+JSON.stringify(d)+")"));
    s.value="deep";s.dispatchEvent(new Event("change",{bubbles:true}));return gsWait(500).then(function(){d.l1=line();d.u1=undoCan().undo;undo();renderAll(false);return gsWait(400)}).then(function(){d.l2=line();
      if(!/^Automatic/.test(d.items[0]||"")||d.l1===d.l0||d.u1!==d.u0+1||d.l2!==d.l0)return bad("a beat's Length did not change the Plays in line as one Undo step ("+JSON.stringify(d)+")");
      ui.tab="places";ui.level=9;Object.keys(ui.op).forEach(function(k){ui.op[k]=false});ui.op["poi:ribeira_palace"]=true;ui.op["n:3.3.7"]=true;ui.op["mcard"]=true;ui.op["cb:b_story"]=true;ui.op["cbs:b_story"]=true;renderAll(false);return gsWait(600)}).then(function(r){if(Array.isArray(r))return r;
      var f=ed.querySelector('[data-fo="cbs:b_story"]'),t=f?f.textContent:"";d.card=["Kind","How sure","Hook","The end","Reached from"].filter(function(w){return t.indexOf(w)>=0});
      if(d.card.length<5)return bad("the palace's Story block has not its story rows ("+JSON.stringify(d)+")");
      return stsEnd([true,"6.4: "+d.items.length+" items (Automatic first); “"+d.l0.slice(0,60)+"” → “"+d.l1.slice(0,60)+"”; Undo back; the card's Story block: "+d.card.join(", "),d])})}});
