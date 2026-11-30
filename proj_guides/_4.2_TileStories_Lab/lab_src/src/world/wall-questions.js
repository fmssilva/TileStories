/* The wall's question bank (round P10.7, D19; study _4.5 G6, §5.3; EDITOR_INDEX 3.1 › Questions). Unity (PROPOSED): GuideQuestion assets in
   the wall's folder (a ScriptableObject each: its words per language and audience, its answers as WallPlace or WallZone references), read
   by QuizRally, the tour's quiz and Knowledge Check blocks.
   - Questions about several places live here, with what they are about: the wall holds both places (D19 A). A question about one place
     stays in that place's bank (Places › the POI › Guide script, 3.3.8) and is read there, never copied.
   - A question: its words (Fun and Expert each their own, EN and PT), its right answer (a place, or a section of the wall: "zone:<id>"),
     its choices (the places it asks the visitor to pick among: they glow on the wall, and the choice buttons name them), its explanation
     (said after any answer), its Shown (every visitor, Fun only, Expert only, never).
   - Places › The wall › Questions: the bank as its accordion, each question in place (edit in place, no table).
   State: D.wall.questions. */
D.wall.questions=[
  {id:"q_survived",shown:"all",ok:["arched_gate"],choices:["arched_gate","twin_tower_church","ribeira_palace"],
    q:TAud({fun:T("One of these three came through the great earthquake of 1755 still standing. Can you point at it?","Um destes três aguentou o grande terramoto de 1755 de pé. Consegues apontar para ele?"),
      expert:T("Which of these survived 1755? Point at it.","Qual destes sobreviveu a 1755? Aponte para ele.")}),
    why:TAud({fun:T("The arched gate is still standing! The church with two towers and the palace were lost.","A porta em arco ainda está de pé! A igreja das duas torres e o palácio perderam-se."),
      expert:T("The arched gate survived intact; the twin-tower church and the Ribeira Palace were both lost in 1755.","A porta em arco sobreviveu intacta; a igreja das duas torres e o Paço da Ribeira perderam-se ambos em 1755.")})},
  {id:"q_king",shown:"all",ok:["ribeira_palace"],choices:["ribeira_palace","castle_hill","domed_church"],
    q:TAud({fun:T("Where did the king live, right by the river? Point at his palace!","Onde vivia o rei, mesmo junto ao rio? Aponta para o palácio dele!"),
      expert:T("Before 1755 the king lived by the river, not on the hill. Point at his palace.","Antes de 1755 o rei vivia junto ao rio, e não na colina. Aponte para o seu palácio.")}),
    why:TAud({fun:T("The Ribeira Palace! The king could step out of his door and watch the ships come in.","O Paço da Ribeira! O rei saía à porta e via os navios a chegar."),
      expert:T("Around 1500 King Manuel I left the castle and moved the court down to the Ribeira Palace, on the river.","Por volta de 1500, D. Manuel I deixou o castelo e mudou a corte para o Paço da Ribeira, junto ao rio.")})},
  {id:"q_goods",shown:"all",ok:["arched_gate"],choices:["arched_gate","castle_hill","twin_tower_church"],
    q:TAud({fun:T("Boats brought sacks and barrels to the city. Where did the goods come up from the river?","Os barcos traziam sacos e barris para a cidade. Por onde subiam as mercadorias do rio?"),
      expert:T("Point at the way the goods came up from the river into the city.","Aponte para o caminho por onde as mercadorias subiam do rio para a cidade.")}),
    why:TAud({fun:T("Through the arched gate! Carts rolled the goods up into the streets.","Pela porta em arco! As carroças levavam as mercadorias rua acima."),
      expert:T("The arched gate opened the riverside road to the town: the river was the city's main way in for goods.","A porta em arco abria a estrada ribeirinha à cidade: o rio era a principal entrada das mercadorias.")})},
  {id:"q_hill",shown:"all",ok:["castle_hill"],choices:["castle_hill","ribeira_palace","arched_gate"],
    q:TAud({fun:T("Which place sits high above the town, like a lookout? Point at it!","Que lugar fica bem alto, por cima da cidade, como um miradouro? Aponta para ele!"),
      expert:T("The kings lived up here before they moved down to the river. Point at the old royal hill.","Os reis viveram aqui em cima antes de descerem para o rio. Aponte para a antiga colina real.")}),
    why:TAud({fun:T("Castle Hill! From up there you could see the whole river.","A Colina do Castelo! Lá de cima via-se o rio inteiro."),
      expert:T("The castle on its hill was the royal seat until the court moved to the river around 1500.","O castelo, na sua colina, foi a sede real até a corte se mudar para o rio, por volta de 1500.")})},
  {id:"q_dome",shown:"all",ok:["domed_church"],choices:["domed_church","twin_tower_church"],
    q:TAud({fun:T("Find the church with a round roof, like half an egg!","Encontra a igreja com um telhado redondo, como meio ovo!"),
      expert:T("Two churches stand on the right of the wall. Point at the one crowned by a dome.","Há duas igrejas do lado direito da parede. Aponte para a que é coroada por uma cúpula.")}),
    why:TAud({fun:T("That's the domed church! Its dome watched over the upper town.","É a igreja da cúpula! A sua cúpula vigiava a cidade alta."),
      expert:T("The domed church stood over the upper town; 1755 damaged it, but did not destroy it.","A igreja da cúpula erguia-se sobre a cidade alta; 1755 danificou-a, mas não a destruiu.")})},
  {id:"q_towers",shown:"all",ok:["twin_tower_church"],choices:["twin_tower_church","domed_church"],
    q:TAud({fun:T("Which church had two towers, side by side?","Que igreja tinha duas torres, lado a lado?"),
      expert:T("Point at the baroque church on the river square that 1755 took away.","Aponte para a igreja barroca da praça do rio que 1755 levou.")}),
    why:TAud({fun:T("The twin-tower church! Sadly, the earthquake knocked it down.","A igreja das duas torres! Infelizmente, o terramoto deitou-a abaixo."),
      expert:T("The twin-tower church, a baroque church on the river square, was lost in 1755.","A igreja das duas torres, uma igreja barroca na praça do rio, perdeu-se em 1755.")})},
  {id:"q_torreao",shown:"all",ok:["ribeira_palace"],choices:["ribeira_palace","domed_church","twin_tower_church"],
    q:TAud({fun:T("A tall tower was built on the corner of the king's home. Which place did it belong to?","Construíram uma torre alta no canto da casa do rei. A que lugar pertencia?"),
      expert:T("The Torreão rose in the 1580s at the corner of one of these. Point at it.","O Torreão ergueu-se na década de 1580 no canto de um destes. Aponte para ele.")}),
    why:TAud({fun:T("The palace! Its corner tower stood right over the water.","O palácio! A torre do canto ficava mesmo por cima da água."),
      expert:T("The Torreão was the Ribeira Palace's corner tower, raised in the 1580s under Philip I.","O Torreão era a torre de canto do Paço da Ribeira, erguida na década de 1580, no reinado de Filipe I.")})},
  {id:"q_damaged",shown:"all",ok:["domed_church"],choices:["domed_church","ribeira_palace","twin_tower_church"],
    q:TAud({fun:T("The earthquake knocked two of these down, but one was only hurt. Which one?","O terramoto deitou abaixo dois destes, mas um ficou só ferido. Qual?"),
      expert:T("Of these three, only one was damaged but not lost in 1755. Which?","Destes três, só um ficou danificado sem se perder em 1755. Qual?")}),
    why:TAud({fun:T("The domed church! It was hurt, but it stayed up.","A igreja da cúpula! Ficou ferida, mas aguentou-se de pé."),
      expert:T("The domed church was damaged; the palace and the twin-tower church were lost.","A igreja da cúpula ficou danificada; o paço e a igreja das duas torres perderam-se.")})},
  {id:"q_square",shown:"expert",ok:["ribeira_palace"],choices:["ribeira_palace","castle_hill","arched_gate"],
    q:TAud({fun:T("After the earthquake, a big square was built where one of these stood. Which one?","Depois do terramoto, construíram uma grande praça onde ficava um destes. Qual?"),
      expert:T("After 1755 a great square took the place of one of these. Point at it.","Depois de 1755, uma grande praça ocupou o lugar de um destes. Aponte para ele.")}),
    why:TAud({fun:T("The palace! Today its ground is a huge square by the river.","O palácio! Hoje o seu chão é uma praça enorme junto ao rio."),
      expert:T("Where the palace stood, the Terreiro do Paço was rebuilt as the Praça do Comércio.","Onde ficava o paço, o Terreiro do Paço foi reconstruído como Praça do Comércio.")})},
  {id:"q_river",shown:"fun",ok:["zone:sec_3"],choices:["zone:sec_3","zone:sec_1"],
    q:TAud({fun:T("Where on the wall is the river, with its boats and its people? Point at that part!","Onde é que está o rio na parede, com os barcos e as pessoas? Aponta para essa parte!"),
      expert:T("Point at the part of the wall along the river.","Aponte para a parte da parede junto ao rio.")}),
    why:TAud({fun:T("By the river! That's where the boats landed and people walked along the shore.","Junto ao rio! Era aí que os barcos chegavam e as pessoas passeavam pela margem."),
      expert:T("The river front: the quays, the boats and the people walking along the shore.","A frente ribeirinha: os cais, os barcos e as pessoas a passear pela margem.")})},
  /* round 80 % · The map (_4.10 M16): Where is this today? A question of the kind Where today: its answers are spots of today's city
     ("today:<key>", its spots: each with its name and where it is, from the open map data), each answer's box on the wall where the wall's
     georeference puts it, as wide as the fit's error (world/geo-plan.js); the rally asks it like any other. Unity: WallQuestion kind
     WhereToday (PROPOSED) */
  {id:"q_today_station",kind:"where_today",shown:"all",ok:["today:cais_sodre"],choices:["today:cais_sodre","today:ribeira_market","today:sao_paulo"],
    spots:{cais_sodre:{name:T("the Cais do Sodré station","a estação do Cais do Sodré"),at:{lat:38.7059,lon:-9.1446},from:"osm"},
      ribeira_market:{name:T("the Ribeira market","o Mercado da Ribeira"),at:{lat:38.7068,lon:-9.1459},from:"osm"},
      sao_paulo:{name:T("the Igreja de São Paulo","a Igreja de São Paulo"),at:{lat:38.70796,lon:-9.14547},from:"osm:way/95417232"}},
    q:TAud({fun:T("Where is this today? Today, trains and ferries leave from the Cais do Sodré station. Can you point where it is on the painting?","Onde fica isto hoje? Hoje, os comboios e os barcos partem da estação do Cais do Sodré. Consegues apontar onde fica na pintura?"),
      expert:T("Where is this today? Point at the spot on the painting where the Cais do Sodré station stands now.","Onde fica isto hoje? Aponte o sítio da pintura onde hoje fica a estação do Cais do Sodré.")}),
    why:TAud({fun:T("Right there, by the water! In the painting it's still the river's edge: the land was built out later.","Mesmo ali, junto à água! Na pintura ainda é a beira do rio: o terreno foi ganho mais tarde."),
      expert:T("The station stands on land won from the Tagus in the 19th century: in the painting this is still the shore.","A estação está em terra ganha ao Tejo no século XIX: na pintura isto ainda é a margem.")})},
  /* (80 → 100 % · The map, part 2, M16) two more: a lookout on the hill and a church rebuilt after 1755; their spots from the open map
     data (the fixture's places, world/geo-osm-lab.js) */
  {id:"q_today_lookout",kind:"where_today",shown:"all",ok:["today:catarina_view"],choices:["today:catarina_view","today:sao_paulo","today:cais_sodre"],
    spots:{catarina_view:{name:T("the Santa Catarina lookout","o Miradouro de Santa Catarina"),at:{lat:38.70945,lon:-9.14772},from:"osm:node/11265825736"}},
    q:TAud({fun:T("Where is this today? Today people sit on the Santa Catarina lookout to watch the ships. Can you find its hill on the painting?","Onde fica isto hoje? Hoje as pessoas sentam-se no Miradouro de Santa Catarina a ver os barcos. Consegues encontrar a sua colina na pintura?"),
      expert:T("Where is this today? Point at the spot where the Santa Catarina lookout opens over the river now.","Onde fica isto hoje? Aponte o sítio onde hoje se abre o Miradouro de Santa Catarina sobre o rio.")}),
    why:TAud({fun:T("Up there, on the slope! From the lookout you can see the whole river, like the painter did.","Ali em cima, na encosta! Do miradouro vê-se o rio todo, como o pintor viu."),
      expert:T("The lookout sits on the Santa Catarina hill, above the riverfront the painting shows.","O miradouro fica na colina de Santa Catarina, por cima da frente ribeirinha que a pintura mostra.")})},
  {id:"q_today_church",kind:"where_today",shown:"all",ok:["today:sao_paulo"],choices:["today:sao_paulo","today:catarina_view","today:ribeira_market"],
    q:TAud({fun:T("Where is this today? The Igreja de São Paulo was built again after the big shake, on its old square. Can you point where?","Onde fica isto hoje? A Igreja de São Paulo foi construída de novo depois do grande abanão, no seu largo antigo. Consegues apontar onde?"),
      expert:T("Where is this today? Point at the Igreja de São Paulo, rebuilt after 1755 on its old square.","Onde fica isto hoje? Aponte a Igreja de São Paulo, reconstruída depois de 1755 no seu largo antigo.")}),
    why:TAud({fun:T("Right there, near the river! The church you see today stands where the old one fell.","Mesmo ali, perto do rio! A igreja de hoje está onde a antiga caiu."),
      expert:T("The church was rebuilt on the same square after the earthquake; the painting shows the one before it.","A igreja foi reconstruída no mesmo largo depois do terramoto; a pintura mostra a que existia antes.")})}];
/* round 80 % · Play and extras (G2): questions of kind Year, Guess the year's (world/time-games.js; the rally leaves them out): the change
   they show (a place), their answer a date the one parser reads (a year, a decade), Fun's and Expert's words */
D.wall.questions.push(
  {id:"q_year_arcades",kind:"year",shown:"all",ans:"1758",ok:["ribeira_palace"],choices:[],
    q:TAud({fun:T("Where the palace stood, a new square with arcades rose. When do you think it was built?","Onde estava o paço, nasceu uma praça nova com arcadas. Quando achas que foi construída?"),
      expert:T("Where the palace stood, the arcades of a new square rose. When did the building begin?","Onde estava o paço, ergueram-se as arcadas de uma praça nova. Quando começou a obra?")}),
    why:TAud({fun:T("Right after the big shake, the city was built again, stronger than before!","Logo a seguir ao grande abanão, a cidade foi construída de novo, mais forte do que antes!"),
      expert:T("Work on the new square began in 1758, in Pombal's plan, on the palace's ruins.","A obra da praça nova começou em 1758, no plano de Pombal, sobre as ruínas do paço.")})},
  {id:"q_year_torreao",kind:"year",shown:"all",ans:"1580s",ok:["ribeira_palace"],choices:[],
    q:TAud({fun:T("A tall tower once stood over the river at the palace's end. When did it go up?","Uma torre alta erguia-se sobre o rio, na ponta do paço. Quando foi construída?"),
      expert:T("The Torreão, the palace's tower over the river: when did it rise?","O Torreão, a torre do paço sobre o rio: quando se ergueu?")}),
    why:TAud({fun:T("It went up when a king from Spain ruled Portugal, more than four hundred years ago.","Foi construída quando um rei de Espanha governava Portugal, há mais de quatrocentos anos."),
      expert:T("Philip II of Spain, also king of Portugal, had it built in the 1580s, to Filippo Terzi's design.","Filipe II de Espanha, também rei de Portugal, mandou-o construir nos anos 1580, com desenho de Filippo Terzi.")})},
  {id:"q_year_quake",kind:"year",shown:"all",ans:"1755",ok:["twin_tower_church"],choices:[],
    q:TAud({fun:T("This church with two towers fell in the big shake. In which year was that?","Esta igreja com duas torres caiu no grande abanão. Em que ano foi?"),
      expert:T("The church with two towers fell in the earthquake. In which year?","A igreja das duas torres caiu no terramoto. Em que ano?")}),
    why:TAud({fun:T("It was on All Saints' Day, the first of November, 1755.","Foi no Dia de Todos os Santos, o primeiro de novembro de 1755."),
      expert:T("The morning of 1 November 1755: the earthquake, the wave and the fires.","A manhã de 1 de novembro de 1755: o terramoto, a onda e os incêndios.")})});
COMP["pl:questions"]=["Places","The wall › Questions"];
/* a question by its id; an answer's name (a place's, or a section's) and its box on the wall (a place: RALLY_RULES.box round its point; a
   section: its band, the wall's height) */
/* round 80 % Stories (F10 b): a heard story's question joins the bank by its id ("st:<story>", world/story-shelf.js) */
function wqById(id){return(D.wall.questions||[]).filter(function(q){return q.id===id})[0]||firstAnswer("wall.question",id)||null}
/* a Where today answer's spot ("today:<key>": the bank's spots), its name and its box on the wall (as wide as the fit's error, in the wall's
   units along the river; at least RALLY_RULES.box) */
function wqTodaySpot(id){var m=/^today:(.+)$/.exec(id||"");if(!m)return null;var q=(D.wall.questions||[]).filter(function(x){return x.spots&&x.spots[m[1]]})[0];return q?q.spots[m[1]]:null}
/* (80 → 100 % · The map, part 2, M16) how far a wall spot is from a Where today answer's spot today, in metres (the tap's spot met with the
   ground: wallToGeo), rounded to the honesty line's step; null without a fit */
function wqTodayOffM(id,w){var sp=wqTodaySpot(id),g=sp&&w?wallToGeo(w.x,w.y):null;if(!g)return null;var st=GEO_RULES.honest_step*2;return Math.max(st,Math.round(geoDistance(g,sp.at)/st)*st)}
/* the warmer ladder by distance: the first miss Warm (within warm_m) or Cold, then Warmer or Colder than the last; Expert reads the
   metres off too. -> {key, m, words} */
var WQ_RULES={warm_m:250};
function wqWarm(m,prev,aud){var key=prev==null?(m<=WQ_RULES.warm_m?"wq_warm":"wq_cold"):m<prev?"wq_warmer":"wq_colder";return{key:key,m:m,words:TXT(key)+(aud==="expert"?" "+fmt(TXT("wq_off_m"),fmtNum(m)):"")}}
function wqTodayBox(sp){var F=geoNow(),v=sp&&geoToWall(sp.at.lat,sp.at.lon,null,F);if(!v)return null;var r=Math.max(RALLY_RULES.box[0]/2,(F.median_m||0)*geoAlongB(F,v.x));return{x0:v.x-r,x1:v.x+r,y0:v.y-r,y1:v.y+r}}
function wqAnsName(id){var ts=wqTodaySpot(id);if(ts)return L(ts.name);var m=/^zone:(.+)$/.exec(id||"");if(m){var z=zoneById(m[1]);return z?L(z.name):m[1]}var p=placeById(id);return p?L(p.name):id}
function wqAnsBox(id){var ts=wqTodaySpot(id);if(ts)return wqTodayBox(ts);var m=/^zone:(.+)$/.exec(id||""),H=D.wall.plane.h;if(m){var s=wallSections().filter(function(x){return x.id===m[1]})[0];if(s)return{x0:s.x0,x1:s.x1,y0:0,y1:H};var z=zoneById(m[1]);return z&&z.box||null}
  var p=placeById(id);if(!p)return null;var w=RALLY_RULES.box[0]/2,h=RALLY_RULES.box[1]/2;return{x0:p.pos.x-w,x1:p.pos.x+w,y0:p.pos.y-h,y1:p.pos.y+h}}
/* what an answer may be: the wall's places with a card, then its sections */
function wqAnsOpts(){return D.wall.pois.filter(function(p){return!p.soon}).map(function(p){return[p.id,L(p.name)]}).concat(wallSections().map(function(s){return["zone:"+s.id,L(s.z.name)+" (a section)"]})).concat([].concat.apply([],(D.wall.questions||[]).filter(function(q){return q.spots}).map(function(q){return Object.keys(q.spots).map(function(k){return["today:"+k,L(q.spots[k].name)+" (today's city)"]})})))}

/* ----- the Editor: Places › 3.1 The wall › Questions (the bank as its accordion, each question in place) ----- */
edPart("wall:questions",function(){var qs=D.wall.questions||[];return fo("wall:questions",'Questions <span class="sub">· about several places: the quiz rally asks them, its answers on the wall</span>',null,function(){
  var h=note("Questions that compare places (D19): each one's right answer is a place or a section of the wall, its choices glow on the wall while it is asked, and its explanation follows any answer. A question about one place stays in that place's Guide script (3.3.8). Read by the quiz rally (Experiences › 6.2); Unity: GuideQuestion assets.");
  qs.forEach(function(q,i){var Q="D.wall.questions."+i,opts=wqAnsOpts(),sh={all:"every visitor",fun:"Fun",expert:"Expert",never:"never"}[q.shown]||q.shown;
    h+=fo("wq:"+q.id,fmtNum(i+1)+". "+esc(String(L(q.q)).slice(0,56))+'… <span class="sub">· '+esc(wqAnsName(q.ok[0]))+" · "+sh+'</span>',null,function(){
      if(q.kind==="year")return rowRo("Kind","Year (G2): Guess the year asks it; its answer a date ("+q.ans+" · "+tmSpanWords(q.ans)+"), scored close or right, never a fail","Expert slides the time control to a guess, Fun picks one of three stops (world/time-games.js); the rally leaves it out.")+
        row("The question",kWords(q.q,function(l){return'aria-label="'+esc("The question ("+langNameEn(l)+")")+'"'},{rows:2}),"What the guide asks while the change shows, Fun and Expert each their own.")+
        row("It shows",psel(Q+".ok.0",opts),"The place the change is on: its card's spot is lit while the question is asked.")+
        row("The explanation",kWords(q.why,function(l){return'aria-label="'+esc("The explanation ("+langNameEn(l)+")")+'"'},{rows:2}),"Said after the guess, right or not.")+
        row("Shown",pseg(Q+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is asked it.");
      return(q.kind==="where_today"?gpSpotsHtml(q,i)+rowRo("Kind","Where today (M16): its answers are spots of today's city, each one's box on the wall where the georeference puts it, as wide as the fit's error (about "+(geoHonestM()||"?")+" m)","The rally asks it like any other question; a spot where the fit is poor would be unfair, so the fit's line on 3.1 › Georeference is its check."):"")+row("The question",kWords(q.q,function(l){return'aria-label="'+esc("The question ("+langNameEn(l)+")")+'"'},{rows:2}),"What the mascot asks (and the card shows), in the scope bar's language and audience: Fun and Expert each their own.")+
        row("The right answer",psel(Q+".ok.0",opts),"A place of the wall, or a section of it. Held in the ring, tapped on the wall or picked among the choices. A near miss counts (6.0 › Games).")+
        q.choices.map(function(c,k){return row("Choice "+fmtNum(k+1),psel(Q+".choices."+k,opts),"The places the visitor picks among: they glow on the wall while the question is asked, and the choice buttons name them. The right answer is one of them.")}).join("")+
        row("The explanation",kWords(q.why,function(l){return'aria-label="'+esc("The explanation ("+langNameEn(l)+")")+'"'},{rows:2}),"Said after any answer, right or not (a wrong answer costs nothing). Fun: a warm fact; Expert: the explanation.")+
        row("Shown",pseg(Q+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is asked it.")+
        refRow("Asked by","the quiz rally",'data-wqgo="rally"',"Open Experiences › 6.2 ›","The rally reads the bank in place: its places, how many per visit length, along a route or as a finale.")},3)});
  return h},2)});
/* the way to a game that asks the bank (the rally; since P10.13 Guess the year, data-wqgo its game's id), or back to the bank (data-wqbank) */
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-wqgo]");if(!b)return;e.stopPropagation();e.preventDefault();if(b.dataset.wqbank){edGoNode("3.1|wall:questions");return}
  var g=D.wall.games.filter(function(x){return x.id===b.dataset.wqgo})[0]||D.wall.games.filter(function(x){return x.kind==="rally"})[0];if(!g)return;
  ui.game=g.id;ui.tab="exp";ui.op["n:6.2"]=true;ui.op["game:"+g.id]=true;renderEditor()},true);
