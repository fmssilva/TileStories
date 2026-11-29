/* The beat (round B3, calls 178, 187; study _4.9 §5.1-5.4, §5.8, §6.2 P10.11a): one shape for stories, acts and routes. Pure,
   Node-testable (tests/test14j runs this file as the page runs it; tools/effects_check.js runs storyProblems in the build).
   - A story: its name, its kind (History · Legend · Curiosity · Imagined: the honesty label), how sure we are and its sources (How we
     know), its hook (the question first), its teller (the guide; a beat may hand over to a cameo), its beats and its end (a question,
     Fun's tell it back, an offer, or none; then Look up). Its places are derived from its beats, never typed.
   - A beat is one moment of a story: When (B1: a stop of the wall's Years axis, an act's stop, a highlight's zoom stop), Where (B2: a part
     of a place, a frame in cm on the wall, a place's spot today, else its place's marker) and What (its line; a wall use; an act or a
     show's part by reference; a media record), its honesty (disputed: "people say"; a cameo's quote: sourced, or "as he might have
     said"), a find (aim and hold) and its length tag (from Quick, from Classic, Deep only: Quick within Classic within Deep).
   - One reader, storyOf(id): a story across places is D.wall.stories[] (Experiences › 6.4); a story of one place is its card's Story block
     ("card:<point>": the block holds the story's fields, its page's rows are the beats, read by reference); the quake's acts and the show
     read as stories too ("acts:<scene>", "moment:<id>"), by reference, never copied (D11).
   - storyPlan (per length, audience, Calm / Reduce Motion and text size), storyReach (where a story is reached, derived, never typed) and
     storyProblems (the build's check of §5.8's fixed rules).
   Unity PROPOSED: StoryDefinition (a ScriptableObject in the wall's content), StoryBeat (a serialised class), StoryRule (plain C#,
   EditMode-tested: this file), StoryRunner (plays a plan on a host: world/story-show.js), HonestyLabelView. */

/* ----- the fixed rules (code, not settings: _4.9 §5.8) ----- */
/* the kinds and their honesty label; how sure; the ends; the lengths in order; the guide's pace (words a second) and the pause after a
   beat; a find's time to aim and hold, a cameo's hand-over; Calm's longer pause; text L's characters a caption; the reel's characters a
   beat and beats at Classic (code declarations); Calm's zoom; at most one choice, one cameo and one question a story; the kinds whose
   opening line is said (a legend, an imagined story); the frame round a place's marker (wall units) */
var STORY_RULES={kinds:["history","legend","curiosity","imagined"],sure:["high","medium","low"],ends:["question","myth","tellback","offer","callback","told","none"],asks:["question","myth"],
  lens:["quick","classic","deep"],wps:2.5,pad_s:1.2,find_s:5,cameo_s:1.5,calm_pad_s:1.5,text_l_chars:140,reel_chars:280,classic_max:8,
  calm_zoom:1.5,zoom:3,find_hold_s:1.2,max:{choice:1,cameo:1,question:1},kind_said:["legend","imagined"],marker_r:22,spot_r:12,
  quotes:["sourced","as_said"]};

/* the stories across places (Experiences › 6.4 Stories): S1, E3's acts told as a human story, its wall media the acts by reference */
D.wall.stories=[
 {id:"s1_pombal",name:T("Bury the dead, heal the living","Enterrar os mortos, cuidar dos vivos"),kind:"history",sure:"high",
  sources:[{by:"T. D. Kendrick",title:T("The Lisbon Earthquake (1956): the doubt about the famous words","O Terramoto de Lisboa (1956): a dúvida sobre as palavras famosas"),url:""},
    {by:"Arquivo Nacional da Torre do Tombo",title:T("The parish answers of 1756 (the Marquis of Pombal's questions)","As respostas das paróquias de 1756 (o inquérito do Marquês de Pombal)"),url:""}],
  hook:TAud({expert:T("The city lies in ruins, and the king turns to one man and asks: what now? What would you do first?","A cidade está em ruínas, e o rei vira-se para um homem e pergunta: e agora? O que faria primeiro?"),
    fun:T("The whole city has fallen down. If you were in charge, what would you do first?","A cidade inteira caiu. Se mandasses tu, o que fazias primeiro?")}),
  teller:"guide",
  beats:[
   {id:"p1",line:TAud({expert:T("The first of November, 1755. In one morning the palace, its seventy thousand books and the brand-new opera house were gone.","Primeiro de novembro de 1755. Numa só manhã, o paço, os seus setenta mil livros e a ópera acabada de estrear desapareceram."),
      fun:T("One November morning in 1755, the ground shook so hard that this whole palace, and all its books, came tumbling down.","Numa manhã de novembro de 1755, a terra tremeu tanto que este palácio inteiro, e todos os seus livros, vieram abaixo.")}),
    when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_shock"}},frame:{place:"ribeira_palace",part:"palace_front"},act:{scene:"quake1755",key:"quake"}},
   {id:"p2",line:TAud({expert:T("The king was out at Belém that morning, and was spared. Afterwards he could never again bear to sleep under a stone roof.","O rei estava em Belém nessa manhã e escapou. Depois disso, nunca mais conseguiu dormir debaixo de um teto de pedra."),
      fun:T("The king was out of town that morning, so he was safe. But he was so scared that he slept in a tent for years!","O rei estava fora da cidade nessa manhã, por isso ficou a salvo. Mas ficou com tanto medo que dormiu numa tenda durante anos!")}),
    when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_wave"}},frame:{place:"ribeira_palace",part:"river"},disputed:true,tags:{len:"classic"}},
   {id:"p3",line:T("Bury the dead, and heal the living.","Enterrem-se os mortos e cuidem-se os vivos."),
    after:TAud({expert:T("That's what people say he answered. Historians still argue about who really said it.","É o que dizem que ele respondeu. Os historiadores ainda discutem quem o disse de facto."),
      fun:T("That's what people say he answered. Grown-ups still argue about who really said it!","É o que dizem que ele respondeu. Os crescidos ainda discutem quem o disse mesmo!")}),
    teller:{who:T("The Marquis of Pombal","O Marquês de Pombal"),prop:"wig",voice:"other",quote:"as_said"},disputed:true,
    when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_after"}},frame:{place:"ribeira_palace",part:"palace_front"}},
   {id:"p4",line:TAud({expert:T("Then he did something nobody had done before: he sent questions to every parish. How long did the ground shake? Did the sea rise or fall first? Some call it the first survey of an earthquake.","Depois fez o que ninguém fizera antes: mandou perguntas a todas as paróquias. Quanto tempo tremeu a terra? O mar subiu ou desceu primeiro? Há quem lhe chame o primeiro inquérito a um sismo."),
      fun:T("Then he sent questions to every town: how long did the ground shake? Did the sea go up or down first? Like giant homework for a whole country!","Depois mandou perguntas a todas as terras: quanto tempo tremeu o chão? O mar subiu ou desceu primeiro? Como um trabalho de casa gigante para um país inteiro!")}),
    when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_after"}},frame:{box_cm:{x0:72,y0:72,x1:134,y1:104}},tags:{len:"deep"}},
   {id:"p5",line:TAud({expert:T("Manuel da Maia drew five plans; the king chose the boldest. Eugénio dos Santos and Carlos Mardel built it.","Manuel da Maia desenhou cinco planos; o rei escolheu o mais ousado. Eugénio dos Santos e Carlos Mardel construíram-no."),
      fun:T("And then a brand-new plan: straight streets, like a chessboard!","E depois um plano novinho: ruas direitas, como um tabuleiro de xadrez!")}),
    frame:{place:"ribeira_palace",part:"palace_front"},act:{scene:"quake1755",key:"rebuild"}},
   {id:"p6",line:TAud({expert:T("Inside the new walls they hid a wooden cage, the gaiola, that bends but does not break. As the story goes, soldiers marched around a model to test it.","Dentro das paredes novas esconderam uma gaiola de madeira, que verga mas não parte. Conta-se que soldados marcharam à volta de um modelo para a testar."),
      fun:T("Inside the new walls they hid a wooden cage that bends but doesn't break. The story goes that soldiers marched around a model to shake it!","Dentro das paredes novas esconderam uma gaiola de madeira que verga mas não parte. Conta-se que soldados marcharam à volta de um modelo para a abanar!")}),
    frame:{place:"ribeira_palace",part:"palace"},when:{stop:"rebuild"},disputed:true,tags:{len:"classic"}},
   {id:"p7",line:TAud({expert:T("Where the palace had stood, a great square opened to the river: the Praça do Comércio.","Onde estivera o paço, abriu-se uma grande praça para o rio: a Praça do Comércio."),
      fun:T("And where the palace had stood, they made a giant square, wide open to the river!","E onde estava o palácio, fizeram uma praça gigante, aberta para o rio!")}),
    frame:{place:"ribeira_palace",part:"palace_front"},act:{scene:"quake1755",key:"rebuild"}},
   {id:"p8",line:TAud({expert:T("You can still walk under those arcades today.","Ainda hoje se pode passear debaixo dessas arcadas."),fun:T("And guess what? You can walk under those arches today!","E sabes que mais? Hoje podes passear debaixo desses arcos!")}),
    frame:{place:"ribeira_palace",part:"palace_front"},act:{scene:"quake1755",key:"today"},tags:{len:"classic"}},
   {id:"p_how",how:true,line:T("How we know: the parishes' answers of 1756 survive in the national archive. The famous words were printed years later, and the historian T. D. Kendrick doubted Pombal ever said them.","Como sabemos: as respostas das paróquias de 1756 guardam-se no arquivo nacional. As palavras famosas só foram impressas anos depois, e o historiador T. D. Kendrick duvidou que Pombal as tivesse dito."),
    frame:{place:"ribeira_palace",part:"palace_front"},tags:{len:"deep",aud:["expert"]}}],
  end:{kind:"question",line:TAud({expert:T("A question for you: what did the new houses hide inside their walls?","Uma pergunta para si: o que escondiam as casas novas dentro das paredes?"),fun:T("Tell your grown-up what Pombal said first!","Conta ao teu crescido o que o Pombal disse primeiro!")}),
    fun:"tellback",answer:T("A wooden cage, the gaiola.","Uma gaiola de madeira."),
    look:TAud({expert:T("And the old palace? It's still right here, in the tiles, as it was.","E o velho paço? Continua aqui mesmo, nos azulejos, tal como era."),fun:T("And the old palace? It's still right here in the tiles. Look up and find it!","E o velho palácio? Continua aqui nos azulejos. Olha lá para cima e encontra-o!")}),
    // round 80 % Stories (F10 b): the question may join the quiz rally (Expert), as a question of the rally's own shape: point at the answer
    rally:{ok:["ribeira_palace"],choices:["ribeira_palace","twin_tower_church","arched_gate"],
      q:TAud({expert:T("After 1755, where did the great new square open to the river? Point at it.","Depois de 1755, onde se abriu a grande praça nova para o rio? Aponte para ela."),fun:T("Where did they build the giant square after the earthquake? Point at it!","Onde fizeram a praça gigante depois do terramoto? Aponta para ela!")}),
      why:TAud({expert:T("Where the Ribeira Palace had stood: the Praça do Comércio.","Onde estivera o Paço da Ribeira: a Praça do Comércio."),fun:T("Right where the palace used to be!","Mesmo onde era o palácio!")})}},
  // round 80 % Stories (P4, §5.5): the weave's words: its tease (the wall tour's hook, said at the welcome when this story is the finale's),
  // its gist (the payoff) and its callback (the end recalls it)
  tease:TAud({expert:T("Keep one question in mind as we walk: why isn't the great palace by the river there anymore? By the end, you'll know.","Guarde uma pergunta enquanto caminhamos: porque é que o grande paço junto ao rio já lá não está? No fim, vai saber."),
    fun:T("Here's a mystery for our walk: the biggest house on this wall isn't there anymore. Why? By the end, you'll know!","Um mistério para o nosso passeio: a maior casa desta parede já não existe. Porquê? No fim, vais saber!")}),
  gist:TAud({expert:T("And now you know why the palace isn't there anymore: one November morning in 1755 the earthquake took it, and the city opened a great square in its place.","E agora já sabe porque é que o paço já lá não está: numa manhã de novembro de 1755 o terramoto levou-o, e a cidade abriu uma grande praça no seu lugar."),
    fun:T("Now you know where the palace went: the great earthquake of 1755 knocked it down, and the city built a giant square right there!","Agora já sabes onde foi o palácio: o grande terramoto de 1755 deitou-o abaixo, e a cidade fez ali mesmo uma praça gigante!")})},
 /* round P10.11 (_4.9 §5.9 S5, P3, F6, F9; _4.5 T7): S5, the story route. Imagined (Tomé is made up, the places real), c. 1700 so he sees
    the city the wall shows. Its stops are its beats' links (link: the place the beat walks to), never typed: the Tagus (the Arched
    gate, the first beat's place) → the square (the Twin-tower church's card) → the Ribeira Palace → the bells (the Domed church) →
    Castle Hill. The captain's cameo (his hat on the guide's head, the man's cameo voice), one dilemma at the square (each branch a beat
    of its own, then they rejoin), and the end's callback: find Tomé's ship again on the river (Fun: then tell it back) */
 {id:"s5_ship",name:T("A ship comes in","Chega um navio"),kind:"imagined",sure:"high",
  sources:[{by:"the wall",title:T("The places, the ships and the bells are the painting's own (c. 1700); Tomé is made up","Os lugares, os navios e os sinos são do próprio painel (c. 1700); o Tomé é inventado"),url:""}],
  kind_line:TAud({expert:T("Tomé is made up. Everything he sees is real, and still right here in the tiles.","O Tomé é inventado. Tudo o que ele vê é real, e continua aqui mesmo nos azulejos."),
    fun:T("Tomé is made up, but everything he sees is real, and it's all still here in the tiles!","O Tomé é inventado, mas tudo o que ele vê é verdadeiro, e está tudo aqui nos azulejos!")}),
  hook:TAud({expert:T("Meet Tomé. He's twelve, and this is his first voyage. Tonight he'll sleep in Lisbon. Shall we follow him?","Conheça o Tomé. Tem doze anos e esta é a sua primeira viagem. Esta noite dorme em Lisboa. Vamos segui-lo?"),
    fun:T("Meet Tomé! He's twelve, it's his very first voyage, and tonight he sleeps in Lisbon. Shall we follow him?","Este é o Tomé! Tem doze anos, é a primeira viagem dele, e esta noite dorme em Lisboa. Vamos atrás dele?")}),
  teller:"guide",
  beats:[
   {id:"t1",line:TAud({expert:T("About 1700. His ship drops anchor in the Tagus among hundreds of masts: Lisbon is one of the busiest ports in Europe.","Por volta de 1700. O navio dele lança âncora no Tejo, entre centenas de mastros: Lisboa é um dos portos mais movimentados da Europa."),
      fun:T("His ship drops anchor in the Tagus. He's never seen so many masts!","O navio dele lança âncora no Tejo. Nunca viu tantos mastros!")}),
    frame:{place:"arched_gate",part:"shape_1"},use:"rp3"},
   {id:"t2",line:T("Off you go, boy, and don't get lost!","Vai lá, rapaz, e não te percas!"),
    after:TAud({expert:T("No pressure, then. Ship's boys were sent ashore on errands from their very first day.","Sem pressão, portanto. Os grumetes iam a terra fazer recados logo no primeiro dia."),fun:T("No pressure, then!","Sem pressão, portanto!")}),
    teller:{who:T("The ship's captain","O capitão do navio"),prop:"captain_hat",voice:"other",cast:"man",quote:"as_said"},frame:{place:"arched_gate",part:"shape_1"},tags:{len:"classic"}},
   {id:"l1",link:"twin_tower_church",line:TAud({expert:T("Tomé jumps onto the quay and follows the noise along the river, to the great square.","O Tomé salta para o cais e segue o barulho ao longo do rio, até à grande praça."),
      fun:T("Tomé jumps onto the quay and follows the noise…","O Tomé salta para o cais e vai atrás do barulho…")}),frame:{place:"twin_tower_church",part:"shape_6"}},
   {id:"t3",line:TAud({expert:T("At the square he stops. Follow the cargo to the palace, or his nose to the market?","Na praça, para. Seguir a carga até ao paço, ou o nariz até ao mercado?"),
      fun:T("Follow the cargo to the palace, or Tomé's nose to the market? You choose!","Seguir a carga até ao palácio, ou o nariz do Tomé até ao mercado? Escolhe tu!")}),
    frame:{place:"twin_tower_church",part:"shape_6"},choice:{a:"t3a",b:"t3b",
      join:TAud({expert:T("Both were real: the king's own warehouses stood right beside the market, and the whole square smelled of pepper and bread.","As duas eram verdade: os armazéns do próprio rei ficavam mesmo ao lado do mercado, e a praça inteira cheirava a pimenta e a pão."),
        fun:T("And guess what? Both were right here, side by side!","E sabes que mais? As duas coisas estavam mesmo aqui, lado a lado!")})},tags:{len:"classic"}},
   {id:"t3a",branch:true,pick:T("The cargo","A carga"),line:TAud({expert:T("Sacks of pepper from India, carried straight to the king's own warehouses.","Sacos de pimenta da Índia, levados direitinhos para os armazéns do próprio rei."),
      fun:T("Sacks of pepper from India, carried to the king's own warehouses!","Sacos de pimenta da Índia, levados para os armazéns do próprio rei!")}),frame:{place:"ribeira_palace",part:"quay"},tags:{len:"classic"}},
   {id:"t3b",branch:true,pick:T("The market","O mercado"),line:TAud({expert:T("Fish, oranges and bread hot from the oven: the market fed the whole city.","Peixe, laranjas e pão quentinho do forno: o mercado alimentava a cidade inteira."),
      fun:T("Fish, oranges, bread hot from the oven!","Peixe, laranjas, pão quentinho do forno!")}),frame:{place:"twin_tower_church",part:"shape_6"},use:"sq1",tags:{len:"classic"}},
   {id:"l2",link:"ribeira_palace",line:TAud({expert:T("Right beside the square stands the biggest house he has ever seen…","Mesmo ao lado da praça ergue-se a maior casa que ele alguma vez viu…"),
      fun:T("Right beside the square stands the biggest house he's ever seen…","Mesmo ao lado da praça está a maior casa que ele alguma vez viu…")}),frame:{place:"ribeira_palace",part:"palace_front"}},
   {id:"t4",line:TAud({expert:T("The king lives here, right by the river, where the ships come in: the court watches the trade arrive.","O rei vive aqui, mesmo junto ao rio, onde chegam os navios: a corte vê o comércio chegar."),
      fun:T("The king lives here, right by the river, where the ships come in!","O rei vive aqui, mesmo junto ao rio, onde chegam os navios!")}),frame:{place:"ribeira_palace",part:"palace"}},
   {id:"l3",link:"domed_church",line:T("Suddenly: bells. Dozens of them.","De repente: sinos. Dezenas deles."),use:"dc2",tags:{len:"classic"}},
   {id:"t5",line:TAud({expert:T("Every church in Lisbon is ringing. Tomé counts… and gives up.","Todas as igrejas de Lisboa estão a tocar. O Tomé conta… e desiste."),
      fun:T("Every church in Lisbon is ringing. Tomé counts… and gives up!","Todas as igrejas de Lisboa estão a tocar. O Tomé conta… e desiste!")}),frame:{place:"domed_church",part:"shape_1"},use:"tw3",tags:{len:"classic"}},
   {id:"l4",link:"castle_hill",line:T("He climbs. And climbs.","Ele sobe. E sobe."),frame:{place:"castle_hill",part:"shape_1"},tags:{len:"deep"}},
   {id:"t6",line:TAud({expert:T("From the castle hill he sees all of it at once: the river, the ships, the palace, the roofs. Just as you do now.","Do alto do castelo vê tudo de uma vez: o rio, os navios, o paço, os telhados. Tal como o vê agora."),
      fun:T("From up on the castle hill he sees everything at once: the river, the ships, the palace, the roofs. Just like you, now!","Lá do alto do castelo vê tudo de uma vez: o rio, os navios, o palácio, os telhados. Tal como tu, agora!")}),frame:{box_cm:{x0:4,y0:30,x1:158,y1:110}},tags:{len:"deep"}}],
  end:{kind:"callback",line:TAud({expert:T("Remember Tomé's ship? Find it again on the river.","Lembra-se do navio do Tomé? Encontre-o outra vez no rio."),fun:T("Remember Tomé's ship? Find it again on the river!","Lembras-te do navio do Tomé? Encontra-o outra vez no rio!")}),
    find:{place:"ribeira_palace",part:"river"},hint:TAud({expert:T("Look along the river, where the ships ride at anchor.","Procure ao longo do rio, onde os navios estão ancorados."),fun:T("Look along the river, where the ships are!","Procura ao longo do rio, onde estão os navios!")}),tell:T("Tell your grown-up what Tomé chose at the square!","Conta ao teu crescido o que o Tomé escolheu na praça!"),
    look:TAud({expert:T("And Tomé's Lisbon? It's still right here, in the tiles.","E a Lisboa do Tomé? Continua aqui mesmo, nos azulejos."),fun:T("And Tomé's Lisbon? It's all still here in the tiles. Look up!","E a Lisboa do Tomé? Está toda aqui nos azulejos. Olha lá para cima!")})}},
 /* round 80 % Stories (_4.9 §5.9 S2, F5, F8, F10 a, F11): S2 "Two ravens and a ship", a Legend (the relics' voyage of 1173 is recorded,
    the ravens are the legend): its kind's line first; its media the painting first (the ship on the river, the living river, the birds
    over it), then Lisbon's arms (an 1890 print, public domain) and the tile comic's panel (the app's drawing); Classic's sound beat (close
    your eyes: the river's bed); its end myth or fact, then the find "a ship on the river with a bird above it" (Fun then tells it back) */
 {id:"s2_ravens",name:T("Two ravens and a ship","Dois corvos e um navio"),kind:"legend",sure:"low",
  sources:[{by:"Lisbon's heraldry",title:T("The city's arms: a ship with a raven at the bow and the stern, after the relics of Saint Vincent (1173)","As armas da cidade: um navio com um corvo na proa e na popa, das relíquias de São Vicente (1173)"),url:""},
    {by:"The chronicles",title:T("The relics' voyage of 1173 is recorded; the ravens are the legend","A viagem das relíquias em 1173 está registada; os corvos são a lenda"),url:""}],
  kind_line:TAud({expert:T("This one's a legend. Nobody can prove it, but Lisbon has told it for eight hundred years.","Esta é uma lenda. Ninguém a pode provar, mas Lisboa conta-a há oitocentos anos."),
    fun:T("This one's a legend! Nobody can prove it, but Lisbon has been telling it for eight hundred years.","Esta é uma lenda! Ninguém a consegue provar, mas Lisboa conta-a há oitocentos anos.")}),
  hook:TAud({expert:T("Lisbon's coat of arms has a ship and two black birds on it. Why birds?","O brasão de Lisboa tem um navio e duas aves negras. Porquê aves?"),
    fun:T("Lisbon's flag has a ship and two black birds on it. Why birds, of all things?","A bandeira de Lisboa tem um navio e duas aves pretas. Porquê aves, logo?")}),
  teller:"guide",
  beats:[
   {id:"r1",line:TAud({expert:T("Long ago a saint called Vincent died far away in Spain. The story says two ravens guarded his body, so no animal could touch it.","Há muito tempo, um santo chamado Vicente morreu longe, em Espanha. Conta-se que dois corvos guardaram o seu corpo, para que nenhum animal lhe tocasse."),
      fun:T("Long ago, a saint called Vincent died far away. The story says two ravens stood guard over him, day and night!","Há muito tempo, um santo chamado Vicente morreu longe daqui. Conta-se que dois corvos o guardaram, de dia e de noite!")}),
    frame:{place:"arched_gate",part:"shape_1"},media:"media:s11_s2_panel"},
   {id:"r2",line:TAud({expert:T("Close your eyes for a moment and listen: the river, the oars, the gulls. Centuries later, in 1173, King Afonso Henriques sent a ship to bring the saint home to Lisbon…","Feche os olhos por um momento e escute: o rio, os remos, as gaivotas. Séculos depois, em 1173, o rei D. Afonso Henriques mandou um navio trazer o santo para Lisboa…"),
      fun:T("Close your eyes and listen: the river, the oars, the seagulls! Hundreds of years later, Portugal's very first king sent a ship to bring the saint home…","Fecha os olhos e escuta: o rio, os remos, as gaivotas! Centenas de anos depois, o primeiro rei de Portugal mandou um navio trazer o santo para casa…")}),
    after:TAud({expert:T("Open your eyes: there's the river.","Abra os olhos: ali está o rio."),fun:T("Now open your eyes: there's the river!","Agora abre os olhos: ali está o rio!")}),
    sounds:T("[the river lapping, oars, gulls]","[o rio a bater, remos, gaivotas]"),frame:{place:"ribeira_palace",part:"river"},media:"media:h6_bed_river",look:"none",tags:{len:"classic"}},
   {id:"r3",line:TAud({expert:T("…and the two ravens flew beside the ship all the way, up the coast and into the Tagus.","…e os dois corvos voaram ao lado do navio o caminho todo, costa acima e Tejo adentro."),
      fun:T("…and the two ravens flew right beside the ship, all the way up the coast and into this river!","…e os dois corvos voaram mesmo ao lado do navio, costa acima, até entrarem neste rio!")}),
    frame:{place:"ribeira_palace",part:"river"},use:"ow1"},
   {id:"r4",line:TAud({expert:T("That's why Lisbon's arms still show a ship with a raven at each end.","É por isso que as armas de Lisboa ainda mostram um navio com um corvo em cada ponta."),
      fun:T("That's why Lisbon's flag still has a ship with a raven at each end. Look for it in the streets today!","É por isso que a bandeira de Lisboa ainda tem um navio com um corvo em cada ponta. Procura-a hoje nas ruas!")}),
    frame:{place:"arched_gate",part:"shape_1"},media:"media:s11_s2_arms"},
   {id:"r_how",how:true,line:T("How we know: the ship that brought Saint Vincent's relics in 1173 is in the chronicles; the ravens are the legend's part, told ever since.","Como sabemos: o navio que trouxe as relíquias de São Vicente em 1173 está nas crónicas; os corvos são a parte da lenda, contada desde então."),
    frame:{place:"arched_gate",part:"shape_1"},tags:{len:"deep",aud:["expert"]}}],
  end:{kind:"myth",verdict:"myth",
    line:TAud({expert:T("Myth or fact: two ravens flew beside the ship all the way from the Algarve?","Mito ou facto: dois corvos voaram ao lado do navio desde o Algarve?"),fun:T("Myth or fact? Two ravens flew next to the ship all the way to Lisbon!","Mito ou facto? Dois corvos voaram ao lado do navio até Lisboa!")}),
    answer:TAud({expert:T("A legend! The ship and the saint's relics are history; the ravens are the part people love to tell.","Uma lenda! O navio e as relíquias do santo são história; os corvos são a parte que as pessoas adoram contar."),fun:T("It's a legend! Nobody saw the ravens for sure, but Lisbon loves this story.","É uma lenda! Ninguém viu os corvos de certeza, mas Lisboa adora esta história.")}),
    find:{place:"arched_gate",part:"shape_1"},find_line:TAud({expert:T("Now find a ship on the river with a bird above it.","Agora encontre um navio no rio com uma ave por cima."),fun:T("Now find a ship on the river with a bird above it!","Agora encontra um navio no rio com uma ave por cima!")}),
    hint:TAud({expert:T("Look along the river, at the ships by the arched gate.","Procure ao longo do rio, nos navios junto à porta em arco."),fun:T("Look along the river, near the arched gate!","Procura ao longo do rio, perto da porta em arco!")}),
    tell:T("Tell your grown-up why Lisbon's flag has two ravens!","Conta ao teu crescido porque é que a bandeira de Lisboa tem dois corvos!"),
    reader:T("For the grown-up: Saint Vincent is Lisbon's patron saint; his relics came up the Tagus by ship in 1173.","Para o crescido: São Vicente é o padroeiro de Lisboa; as suas relíquias subiram o Tejo de barco em 1173."),
    look:TAud({expert:T("And the ravens' river? It's right here in the tiles, ships and all.","E o rio dos corvos? Está aqui mesmo nos azulejos, com navios e tudo."),fun:T("And the ravens' river? It's right here in the tiles. Look up!","E o rio dos corvos? Está aqui nos azulejos. Olha lá para cima!")})},
  tease:TAud({expert:T("Keep an eye on the river ahead: two black birds are about to explain Lisbon's flag.","Fique de olho no rio mais à frente: duas aves negras vão explicar a bandeira de Lisboa."),
    fun:T("Watch the river up ahead: two black birds are going to tell us a secret about Lisbon's flag!","Olha para o rio ali à frente: duas aves pretas vão contar-nos um segredo da bandeira de Lisboa!")}),
  gist:TAud({expert:T("Here's the river I promised: the legend says two ravens guarded Saint Vincent's ship all the way here, and Lisbon's arms still carry them.","Aqui está o rio que prometi: diz a lenda que dois corvos guardaram o navio de São Vicente até aqui, e as armas de Lisboa ainda os mostram."),
    fun:T("Here's the river I promised! The legend says two ravens flew with a saint's ship all the way here, and they're still on Lisbon's flag.","Aqui está o rio que prometi! Diz a lenda que dois corvos voaram com o navio de um santo até aqui, e ainda estão na bandeira de Lisboa.")}),
  callback:TAud({expert:T("Remember the two ravens on the river? Look for them on Lisbon's flags and lampposts in the city today.","Lembra-se dos dois corvos no rio? Procure-os hoje nas bandeiras e candeeiros da cidade."),
    fun:T("Remember the two ravens on the river? Look for them on Lisbon's flags and lampposts today!","Lembras-te dos dois corvos no rio? Procura-os hoje nas bandeiras e candeeiros de Lisboa!")})},
 /* round 80 % Stories (_4.9 §5.9 S3, F5, F10 a): S3 "Seven months of opera", a Curiosity about the painting as a document of a date: the
    opera house beside the palace's west end, built fifty years after the tiles (an empty patch on the wall); the tile comic's panel of its
    façade (Imagined · AI) and Le Bas's engraving of its ruins (1757, public domain); its end myth or fact */
 {id:"s3_opera",name:T("Seven months of opera","Sete meses de ópera"),kind:"curiosity",sure:"high",
  sources:[{by:"The Ópera do Tejo",title:T("Opened on 31 March 1755 (Galli-Bibiena's design), destroyed on 1 November 1755","Inaugurada a 31 de março de 1755 (projeto de Galli-Bibiena), destruída a 1 de novembro de 1755"),url:""},
    {by:"Jacques-Philippe Le Bas",title:T("The ruins of the opera, an engraving of 1757","As ruínas da ópera, gravura de 1757"),url:"https://commons.wikimedia.org/wiki/File:Opera_do_Tejo_ruins_by_Jacques_Philippe_Le_Bas_1757.jpg"}],
  hook:TAud({expert:T("Lisbon built one of the grandest opera houses in Europe, right here beside the palace. Guess how long it lasted?","Lisboa construiu uma das maiores casas de ópera da Europa, mesmo aqui ao lado do paço. Adivinhe quanto tempo durou?"),
    fun:T("Lisbon built a giant, golden opera house right here, next to the palace. Guess how long it lasted!","Lisboa construiu uma ópera gigante e dourada mesmo aqui, ao lado do palácio. Adivinha quanto tempo durou!")}),
  teller:"guide",
  beats:[
   {id:"o1",line:TAud({expert:T("Seventy years? Seven years? Take a guess…","Setenta anos? Sete anos? Arrisque um palpite…"),fun:T("Seventy years? Seven years? Have a guess…","Setenta anos? Sete anos? Dá um palpite…")}),
    frame:{place:"ribeira_palace",box_cm:{x0:56,y0:74,x1:80,y1:102}}},
   {id:"o2",line:TAud({expert:T("Seven months! It opened on the 31st of March 1755, and the earthquake took it on the 1st of November.","Sete meses! Abriu a 31 de março de 1755, e o terramoto levou-a a 1 de novembro."),
      fun:T("Just seven months! It opened in the spring of 1755, and the big earthquake knocked it down that November.","Só sete meses! Abriu na primavera de 1755, e o grande terramoto deitou-a abaixo nesse novembro.")}),
    frame:{place:"ribeira_palace",box_cm:{x0:56,y0:74,x1:80,y1:102}}},
   {id:"o3",line:TAud({expert:T("King José loved opera, so he brought an Italian architect, Giovanni Carlo Galli-Bibiena, to build it.","O rei D. José adorava ópera, por isso trouxe um arquiteto italiano, Giovanni Carlo Galli-Bibiena, para a construir."),
      fun:T("King José loved opera so much that he brought a famous architect all the way from Italy to build it.","O rei D. José gostava tanto de ópera que trouxe um arquiteto famoso lá de Itália para a construir.")}),
    frame:{place:"ribeira_palace",part:"palace_front"},tags:{len:"classic"}},
   {id:"o4",line:TAud({expert:T("And here's the strange part: you won't find it in the tiles. The painter worked around 1700, fifty years before it was built.","E aqui vem a parte estranha: não a vai encontrar nos azulejos. O pintor trabalhou por volta de 1700, cinquenta anos antes de ela ser construída."),
      fun:T("And here's the funny part: it's not in the tiles! The painter finished fifty years before it was built.","E agora a parte engraçada: não está nos azulejos! O pintor acabou cinquenta anos antes de ela ser construída.")}),
    frame:{place:"ribeira_palace",box_cm:{x0:56,y0:74,x1:80,y1:102}}},
   {id:"o5",line:TAud({expert:T("So here is how it might have looked, drawn in tiles, just for you.","Por isso, aqui está como talvez fosse, desenhada em azulejos, só para si."),fun:T("So I drew it for you, in tiles, just as it might have looked!","Por isso desenhei-a para ti, em azulejos, tal como talvez fosse!")}),
    frame:{place:"ribeira_palace",box_cm:{x0:56,y0:74,x1:80,y1:102}},media:"media:s11_s3_panel",tags:{len:"classic"}},
   {id:"o6",line:TAud({expert:T("All that's left are drawings of its ruins, like this engraving by Le Bas, from 1757.","Só restam desenhos das suas ruínas, como esta gravura de Le Bas, de 1757."),fun:T("All that's left are old drawings of its ruins, like this one.","Só restam desenhos antigos das suas ruínas, como este.")}),
    frame:{place:"ribeira_palace",box_cm:{x0:56,y0:74,x1:80,y1:102}},media:"media:s11_s3_ruins",tags:{len:"deep"}}],
  end:{kind:"myth",verdict:"myth",
    line:TAud({expert:T("Myth or fact: the opera house is in the painting?","Mito ou facto: a casa da ópera está no painel?"),fun:T("Myth or fact? The opera house is in this tile painting!","Mito ou facto? A ópera está neste painel de azulejos!")}),
    answer:TAud({expert:T("Myth! It came fifty years after the tiles were painted.","Mito! Veio cinquenta anos depois de os azulejos serem pintados."),fun:T("Myth! The painter finished long before it was built.","Mito! O pintor acabou muito antes de ela ser construída.")}),
    tell:T("Tell your grown-up how long the opera house lasted!","Conta ao teu crescido quanto tempo durou a ópera!"),
    reader:T("For the grown-up: the Ópera do Tejo opened on 31 March 1755 and fell on 1 November, seven months later.","Para o crescido: a Ópera do Tejo abriu a 31 de março de 1755 e caiu a 1 de novembro, sete meses depois."),
    look:TAud({expert:T("And the palace beside it? It's still right here, in the tiles.","E o paço ao lado? Continua aqui mesmo, nos azulejos."),fun:T("And the palace next door? It's still right here in the tiles. Look up!","E o palácio ao lado? Continua aqui nos azulejos. Olha lá para cima!")})},
  tease:TAud({expert:T("At the palace, a lost neighbour waits: an opera house that lasted seven months.","No paço, espera-nos uma vizinha perdida: uma casa de ópera que durou sete meses."),
    fun:T("At the palace I'll tell you about an opera house that only lasted seven months!","No palácio conto-te de uma ópera que só durou sete meses!")}),
  gist:TAud({expert:T("The opera house I promised stood just beside the palace's west end: opened in March 1755, gone that November, and never in the tiles.","A ópera que prometi ficava mesmo ao lado do extremo poente do paço: abriu em março de 1755, desapareceu nesse novembro, e nunca esteve nos azulejos."),
    fun:T("The opera house I promised stood right next to the palace: it opened in spring 1755 and was gone by November!","A ópera que prometi ficava mesmo ao lado do palácio: abriu na primavera de 1755 e em novembro já não existia!")}),
  callback:TAud({expert:T("Remember the opera house that lasted seven months? You won't find it in the tiles: it came fifty years after them.","Lembra-se da ópera que durou sete meses? Não a encontra nos azulejos: veio cinquenta anos depois deles."),
    fun:T("Remember the opera house that lasted seven months? It's the one thing you'll never find in these tiles!","Lembras-te da ópera que durou sete meses? É a única coisa que nunca vais encontrar nestes azulejos!")})}];


/* ----- the words: a word's cell for a language and an audience (a TAud's "en|fun", else the language's plain word) ----- */
function storyWord(w,ctx){if(w==null)return"";if(typeof w==="string")return w;ctx=ctx||{};var l=ctx.lang||"en",v=w[l+"|"+(ctx.aud||"expert")];if(v==null||v==="")v=w[l];return v==null?"":String(v)}
/* a card's row's words (a beat read by reference): its text, its caption, else its block layout's last text */
function storyRowWord(r){if(!r)return null;var c=r.c||{};if(c.text)return c.text;if(c.cap)return c.cap;var sl=(r.slots||[]).filter(function(x){return x&&x.text});return sl.length?sl[sl.length-1].text:null}

/* an On / Off field (the Editor writes "true" / "false") */
function storyOn(v){return v===true||v==="true"}
/* a beat's find, when it names its part (an empty one: none) */
function storyFind(b){return b&&b.find&&b.find.part?b.find:null}

/* ----- one reader ----- */
/* the place a card belongs to (its point first, else the first place showing that card) */
function storyPointPlace(pt){var ps=D.wall.pois||[];return(ps.filter(function(p){return p.point===pt})[0]||ps.filter(function(p){return p.card===pt})[0]||{}).id||""}
/* the story of a card's Story block: the block's story fields, the page's rows as beats (by reference: each beat names its row) */
function storyOfCard(pt){var P=pointOf(pt),b=(P.card||[]).filter(function(x){return x.kind==="story"})[0];if(!b)return null;var St=(b.c&&b.c.story)||{},place=storyPointPlace(pt);
  var beats=(P.story||[]).filter(function(r){return r.kind!=="heading"&&storyRowWord(r)}).map(function(r){var B=r.beat||{};
    return{id:r.id,ref:"r:"+r.id,card:pt,place:place,when:B.when,frame:B.frame,use:B.use,act:B.act,moment:B.moment,disputed:storyOn(B.disputed),find:B.find,how:storyOn(B.how),teller:B.teller,
      tags:{len:B.len||"",aud:r.tags&&r.tags.aud}}});
  return{id:"card:"+pt,home:"card",point:pt,block:b.id,place:place,name:St.name||(b.c&&b.c.title)||(P.hero&&P.hero.title)||null,kind:St.kind||"",sure:St.sure||"",sources:St.sources||[],hook:St.hook||null,
    teller:St.teller||"guide",end:St.end||{kind:"none"},beats:beats}}
/* the quake's acts as a story (by reference: each beat names its act; its line is the act's own) */
function storyOfActs(id){var sc=(D.wall.scenes||[]).filter(function(x){return x.id===id})[0];if(!sc||!sc.acts)return null;
  return{id:"acts:"+id,home:"scene",scene:id,place:sc.place,name:null,title:sc.name,kind:"history",sure:"high",sources:[],hook:null,teller:"guide",end:{kind:"none"},
    beats:sc.acts.map(function(a){return{id:"act_"+a.key,act:{scene:id,key:a.key},place:sc.place,tags:{len:ACT_RULES.quick_acts.indexOf(a.key)>=0?"":"classic"}}})}}
/* a show's parts as a story (by reference: each beat names the moment's still, its uses the show's own); the people the show adds are the
   app's: its kind Imagined */
function storyOfMoment(id){var m=(D.wall.moments||[]).filter(function(x){return x.id===id})[0];if(!m||!(m.stills||[]).length)return null;
  return{id:"moment:"+id,home:"moment",moment:id,name:m.name,kind:"imagined",sure:"high",sources:[],hook:null,teller:"guide",end:{kind:"none"},
    beats:m.stills.map(function(x){return{id:"mo_"+x.key,moment:{id:id,part:x.key},line:x.name}})}}
/* any story by its id: a 6.4 story, "card:<point>", "acts:<scene>", "moment:<id>" (null when there is none) */
/* round Time 80 % (J3): a highlight's zoom told as a story ("zoom:<highlight>"): its telling lives on the highlight (Places › The wall ›
   Time › the highlight › Its telling), its beats the zoom's stops; reached only from its zoom (never the ✦ menu's A story here) */
function storyOfZoom(id){var h=typeof hlOf==="function"?hlOf(id):null;if(!h||!h.telling)return null;return Object.assign({id:"zoom:"+id,home:"zoom",zoom:id,teller:"guide",end:{kind:"none"},sources:[]},h.telling)}
/* round 80 % Stories (_4.9 §5.1, P6): the album's set story as a one-beat story ("set:<section>"): its words stay on the section (Places ›
   Zones › the section › The set's story), read by reference; its frame the section's band; no kind label of its own beyond History */
function storyOfSet(id){var z=typeof zoneById==="function"?zoneById(id):null,sec=z&&typeof wallSections==="function"?wallSections().filter(function(x){return x.id===id})[0]:null;if(!z||!sec||!z.story)return null;
  var k=D.wall.plane.pxcm||1,ps=(D.wall.pois||[]).filter(function(p){return p.pos.x>=sec.x0&&p.pos.x<sec.x1}).sort(function(a,b){return a.pos.x-b.pos.x}),pl=ps.filter(function(p){return p.card})[0]||ps[0];
  return{id:"set:"+id,home:"set",zone:id,place:pl?pl.id:"",name:z.name,kind:"history",sure:"medium",sources:[],hook:null,teller:"guide",end:{kind:"none"},
    beats:[{id:"set",line:z.story,frame:{place:pl?pl.id:"",box_cm:{x0:Math.round(sec.x0/k),y0:20,x1:Math.round(sec.x1/k),y1:Math.round(D.wall.plane.h/k)-10}}}]}}
function storyOf(id){id=String(id||"");var m=/^(card|acts|moment|zoom|set|journey):(.+)$/.exec(id);if(m)return m[1]==="journey"?(typeof storyOfJourney==="function"?storyOfJourney(m[2]):null):m[1]==="card"?storyOfCard(m[2]):m[1]==="acts"?storyOfActs(m[2]):m[1]==="zoom"?storyOfZoom(m[2]):m[1]==="set"?storyOfSet(m[2]):storyOfMoment(m[2]);
  var st=(D.wall.stories||[]).filter(function(x){return x.id===id})[0];return st?Object.assign({home:"list"},st):null}
/* every story a visitor can be told: the 6.4 stories, then each card's Story block (Automatic · from the cards) */
function storyList(){var out=(D.wall.stories||[]).map(function(x){return storyOf(x.id)});
  Object.keys(POINTS).forEach(function(pt){var c=storyOfCard(pt);if(c)out.push(c)});return out}

/* round 80 % Stories (P6): every story on the shelf: storyList's, then each section's set story with words (the album's) */
function storyShelfList(){var out=storyList();if(typeof wallSections==="function")wallSections().forEach(function(x){var st=storyOfSet(x.id);if(st&&storyWord(st.beats[0].line,{lang:"en"}).trim())out.push(st)});return out}

/* ----- When and Where ----- */
/* a beat's When (B1): its own stop (and zoom stop), else its act's stop (an act's key is a stop of the Years axis); null: the wall's time
   as it is. {stop, v, zoom: {id, stop, v}} */
function storyBeatWhen(b){var w=b&&b.when,stop=w&&w.stop||(b&&b.act?b.act.key:"");if(!stop)return null;var v=stopIndex("years",stop);if(v<0)return null;
  var out={stop:stop,v:v,zoom:null};if(w&&w.zoom){var h=hlOf(w.zoom.id),j=h?h.zoom.stops.map(function(x){return x.id}).indexOf(w.zoom.stop):-1;if(j>=0)out.zoom={id:w.zoom.id,stop:w.zoom.stop,v:j}}return out}
/* the box of a place's part (its box, else a box round its point) or shape (its knots' bounds) */
function storyPartBox(p,key){var W=p.world||{},pt=(W.parts||[]).filter(function(q){return q.key===key})[0];if(pt)return pt.box?{x0:pt.box.x0,y0:pt.box.y0,x1:pt.box.x1,y1:pt.box.y1}:{x0:pt.at.x-14,y0:pt.at.y-14,x1:pt.at.x+14,y1:pt.at.y+14};
  var sh=(W.shapes||[]).filter(function(q){return q.key===key})[0];if(!sh||!sh.knots.length)return null;var xs=sh.knots.map(function(k){return k.x}),ys=sh.knots.map(function(k){return k.y}),
    b={x0:Math.min.apply(null,xs),y0:Math.min.apply(null,ys),x1:Math.max.apply(null,xs),y1:Math.max.apply(null,ys)};if(b.y1-b.y0<16){b.y0-=12;b.y1+=6}return b}
function storyMarkerBox(p){var r=STORY_RULES.marker_r;return{x0:p.pos.x-r,y0:p.pos.y-r,x1:p.pos.x+r,y1:p.pos.y+r}}
/* a use's place and box (its anchor shape or part, else its place's marker; a wall use with no box: none) */
function storyUseWhere(id){var hit=null;(D.wall.pois||[]).forEach(function(p){(p.world.onWall||[]).forEach(function(u){if(u.id===id)hit={u:u,p:p}})});
  if(!hit){var w=(D.wall.onWall||[]).filter(function(u){return u.id===id})[0];return w?{place:"",box:w.placement&&w.placement.box?{x0:w.placement.box[0],y0:w.placement.box[1],x1:w.placement.box[2],y1:w.placement.box[3]}:null,use:w}:null}
  var pl=hit.u.placement||{},bx=pl.anchor?storyPartBox(hit.p,pl.anchor):pl.part?storyPartBox(hit.p,pl.part):null;return{place:hit.p.id,box:bx||storyMarkerBox(hit.p),use:hit.u}}
/* the largest boxed part of a place (an act plays on its place's region) */
function storyRegionBox(p){var best=null;((p.world||{}).parts||[]).forEach(function(q){if(!q.box)return;var a=(q.box.x1-q.box.x0)*(q.box.y1-q.box.y0);if(q.role==="river")return;if(!best||a>best.a)best={a:a,b:q.box}});
  return best?{x0:best.b.x0,y0:best.b.y0,x1:best.b.x1,y1:best.b.y1}:storyMarkerBox(p)}
/* a beat's Where (B2): {box (wall units), place, by: box | part | spot | use | act | moment | place}, or null when it points at nothing on
   the wall (the build's problem). A frame first (a box in cm, a part, a place's spot today), then its use, its act, its moment, its place */
function storyBeatWhere(b,story){if(!b)return null;var f=b.frame||{},pid=f.place||b.place||story&&story.place||"",p=pid?placeById(pid):null,pl=D.wall.plane;
  if(f.box_cm){var k=pl.pxcm||1;return{box:{x0:f.box_cm.x0*k,y0:f.box_cm.y0*k,x1:f.box_cm.x1*k,y1:f.box_cm.y1*k},place:pid,by:"box"}}
  if(f.part){var pb=p?storyPartBox(p,f.part):null;return pb?{box:pb,place:pid,by:"part"}:null}
  if(f.spot){var sp=placeById(f.spot),at=sp&&sp.today&&sp.today.at,g=at&&typeof geoToWall==="function"?geoToWall(+at.lat,+at.lon):null,r=STORY_RULES.spot_r;
    return g&&g.inside?{box:{x0:g.x-r,y0:g.y-r,x1:g.x+r,y1:g.y+r},place:f.spot,by:"spot"}:null}
  if(b.use){var u=storyUseWhere(b.use);return u&&u.box?{box:u.box,place:u.place||pid,by:"use"}:null}
  if(b.act){var sc=(D.wall.scenes||[]).filter(function(x){return x.id===b.act.scene})[0],sp2=sc&&placeById(sc.place);return sc&&actOf(sc,b.act.key)&&sp2?{box:storyRegionBox(sp2),place:sp2.id,by:"act"}:null}
  if(b.moment){var m=(D.wall.moments||[]).filter(function(x){return x.id===b.moment.id})[0],st=m&&(m.stills||[]).filter(function(x){return x.key===b.moment.part})[0];if(!st)return null;
    var bs=st.uses.map(storyUseWhere).filter(function(x){return x&&x.box});if(!bs.length)return null;
    return{box:{x0:Math.min.apply(null,bs.map(function(x){return x.box.x0})),y0:Math.min.apply(null,bs.map(function(x){return x.box.y0})),x1:Math.max.apply(null,bs.map(function(x){return x.box.x1})),y1:Math.max.apply(null,bs.map(function(x){return x.box.y1}))},place:bs[0].place,by:"moment"}}
  return p?{box:storyMarkerBox(p),place:pid,by:"place"}:null}
/* the places a story touches, in the order its beats meet them (derived, never typed) */
function storyPlaces(story){var out=[];(story&&story.beats||[]).forEach(function(b){var w=storyBeatWhere(b,story);if(w&&w.place&&out.indexOf(w.place)<0)out.push(w.place)});return out}

/* ----- What: a beat's line (its own words, else its row's, else its act's line), read when the plan is made: never copied ----- */
function storyBeatLine(b,ctx){if(!b)return"";if(b.line)return storyWord(b.line,ctx);
  if(b.ref&&b.card){var P=pointOf(b.card),r=(P.story||[]).filter(function(x){return"r:"+x.id===b.ref})[0];return storyWord(storyRowWord(r),ctx)}
  if(b.act){var sc=(D.wall.scenes||[]).filter(function(x){return x.id===b.act.scene})[0],a=actOf(sc,b.act.key),tx=D.words&&D.words.tx;return a&&a.line&&tx&&tx[a.line]?storyWord(tx[a.line],ctx):""}
  return""}

/* ----- the plan ----- */
function storyLenRank(k){var i=STORY_RULES.lens.indexOf(k);return i<0?0:i}
/* a beat told at this length and audience (its length tag: from Quick when it has none; its audiences, everyone when it has none) */
function storyBeatIn(b,ctx){var t=b.tags||{};if(storyLenRank(ctx.len||"classic")<storyLenRank(t.len||"quick"))return false;return!(t.aud&&t.aud.length&&t.aud.indexOf(ctx.aud||"expert")<0)}
/* a line's captions: at most the text size's characters each (text L 140), cut at a sentence, else at a word */
function storyCaptions(s,max){s=String(s||"").trim();if(!s)return[];if(s.length<=max)return[s];var out=[],parts=s.match(/[^.!?…]+[.!?…]+["”’)]*\s*|[^.!?…]+$/g)||[s],cur="";
  parts.forEach(function(p){p=p.trim();if(!p)return;if(cur&&(cur+" "+p).length>max){out.push(cur);cur=""}if(p.length>max){p.split(/\s+/).forEach(function(w){if(cur&&(cur+" "+w).length>max){out.push(cur);cur=""}cur=cur?cur+" "+w:w})}else cur=cur?cur+" "+p:p});
  if(cur)out.push(cur);return out}
/* the seconds a line takes at the guide's pace, plus the pause after it */
function storyLineS(s,pad){var n=(String(s||"").match(/\S+/g)||[]).length;return Math.round((n/STORY_RULES.wps+pad)*10)/10}
/* the story for a visitor (StoryRule.Plan): ctx {len, aud, lang, motion: {reduce, calm}, text}. Returns {id, kind, len, aud, form
   (full | calm | reduced), auto (the reel moves on by itself: never at Calm), zoom_max, kind_line (a legend's or an imagined story's),
   hook, beats [{id, i, line, after, captions, t0, t1, when, where, use, act, moment, media, disputed, find, cameo, how}], end {kind, line,
   answer, offer}, look (Look up), len_s, dropped [{id, why}]} */
function storyPlan(story,ctx){ctx=Object.assign({len:"classic",aud:"expert",lang:"en",motion:{},text:"m"},ctx||{});var R=STORY_RULES,mo=ctx.motion||{},form=mo.reduce?"reduced":mo.calm?"calm":"full",
    pad=form==="calm"?R.calm_pad_s:R.pad_s,cap=["l","xl"].indexOf(ctx.text)>=0?R.text_l_chars:R.reel_chars,t=0,dropped=[],out=[];
  var P={id:story.id,name:storyWord(story.name,ctx),kind:story.kind,sure:story.sure,len:ctx.len,aud:ctx.aud,form:form,auto:form!=="calm",zoom_max:form==="calm"?R.calm_zoom:R.zoom,cut:form==="reduced",
    kind_line:R.kind_said.indexOf(story.kind)>=0?"st_kind_"+story.kind+"_line":"",kind_text:storyWord(story.kind_line,ctx),hook:storyWord(story.hook,ctx)};
  if(P.kind_line)t+=P.kind_text?storyLineS(P.kind_text,pad):3;
  if(P.hook){P.hook_s=storyLineS(P.hook,pad);t+=P.hook_s}
  // a beat planned: its words, its seconds (d), its When, Where and What, its cameo (and its voice's recipe), the stop it walks to (link)
  var mk=function(b){var line=storyBeatLine(b,ctx),after=storyWord(b.after,ctx),cameo=!!(b.teller&&b.teller.who),find=storyFind(b),d=storyLineS(line,pad)+(after?storyLineS(after,0):0)+(cameo?R.cameo_s:0)+(find?R.find_s:0);
    return{id:b.id,line:line,after:after,captions:storyCaptions(line,cap).concat(after?storyCaptions(after,cap):[]),d:d,
      when:storyBeatWhen(b),where:storyBeatWhere(b,story),use:b.use||"",act:b.act||null,moment:b.moment||null,media:b.media||"",disputed:storyOn(b.disputed),find:find,how:storyOn(b.how),link:b.link||"",
      sounds:storyWord(b.sounds,ctx),look:b.look||"",cameo:cameo?{who:storyWord(b.teller.who,ctx),prop:b.teller.prop||"",quote:b.teller.quote||"",source:b.teller.source||"",recipe:storyCameoRecipe(b.teller)}:null}};
  var br=storyBranchIds(story);
  (story.beats||[]).forEach(function(b){if(br[b.id])return;if(!storyBeatIn(b,ctx)){dropped.push({id:b.id,why:(b.tags||{}).aud&&(b.tags.aud.indexOf(ctx.aud)<0)?"not for "+ctx.aud:"from "+((b.tags||{}).len||"quick")});return}
    var x=mk(b),d=x.d;delete x.d;x.i=out.length;
    // the one dilemma (F9): its two branches planned with it (a tap picks one, it plays at once), then the paths rejoin with its join line
    if(b.choice){var A=storyBeatById(story,b.choice.a),B=storyBeatById(story,b.choice.b);if(A&&B){var a=mk(A),c=mk(B),j=storyWord(b.choice.join,ctx);a.pick=storyWord(A.pick,ctx);c.pick=storyWord(B.pick,ctx);
      x.choice={a:a,b:c,join:j};d+=Math.max(a.d,c.d)+(j?storyLineS(j,pad):0)+R.find_s}}
    x.t0=Math.round(t*10)/10;x.t1=Math.round((t+d)*10)/10;out.push(x);t+=d});
  // the stops the plan walks (a story route's: storyStops), each beat's stop
  P.stops=storyStops(out);var k=-1;out.forEach(function(x){var s=x.link||(k<0&&x.where?x.where.place:"");if(s&&P.stops.indexOf(s)>k)k=P.stops.indexOf(s);x.stop=Math.max(0,k)});
  // the end: Quick ends without a question (an offer and a callback stay); Fun's question is its tell it back; a callback is a find of an
  // earlier beat's thing (the ship on the river) and, for Fun, the tell it back after it
  var E=story.end||{kind:"none"},ek=E.kind||"none",fun=ctx.aud==="fun";if(ctx.len==="quick"&&ek!=="offer"&&ek!=="callback")ek=fun&&E.tell?"tellback":"none";if(ek==="question"&&fun&&E.fun)ek=E.fun;
  // round 80 % Stories (F10, §5.8 rule 9): never two stories in a row ending on an ask (a question, myth or fact): the planner tells the
  // second one's answer instead of asking it (ctx.lastAsk: the visit's last story ended on an ask)
  var held=R.asks.indexOf(ek)>=0&&!!ctx.lastAsk;if(held)ek="told";
  P.end={kind:ek,held:held,line:ek==="none"?"":ek==="told"?storyWord(E.answer,ctx):ek==="tellback"&&E.tell&&E.kind!=="question"?storyWord(E.tell,ctx):storyWord(E.line,ctx),
    answer:ek==="question"||ek==="myth"?storyWord(E.answer,ctx):"",offer:ek==="offer"?(E.offer||null):null};if(P.end.line)t+=storyLineS(P.end.line,pad);
  // myth or fact (F10 a): the claim, the visitor's pick (Myth · Fact), the verdict said; then its find (F11) and Fun's tell it back with the
  // Reader's line for the grown-up
  if(ek==="myth"){P.end.verdict=E.verdict==="fact"?"fact":"myth";t+=R.find_s+storyLineS(P.end.answer,pad);if(E.find&&E.find.part){P.end.find=storyBeatWhere({id:"end",frame:E.find},story);P.end.find_line=storyWord(E.find_line,ctx);t+=R.find_s+storyLineS(P.end.find_line,pad)}}
  if(ek==="myth"||ek==="told"||ek==="tellback"){P.end.tell=fun&&ek!=="tellback"?storyWord(E.tell,ctx):"";P.end.reader=fun?storyWord(E.reader,ctx):"";if(P.end.tell)t+=storyLineS(P.end.tell,pad)}
  if(ek==="callback"){P.end.find=storyBeatWhere({id:"end",frame:E.find||{}},story);P.end.tell=ctx.aud==="fun"?storyWord(E.tell,ctx):"";t+=R.find_s+(P.end.tell?storyLineS(P.end.tell,pad):0)}
  P.look=storyWord(E.look,ctx);if(P.look)t+=storyLineS(P.look,pad);
  P.beats=out;P.dropped=dropped;P.len_s=Math.round(t*10)/10;return P}
/* the beats a choice plays (they are told only through it) */
function storyBranchIds(story){var o={};(story&&story.beats||[]).forEach(function(b){if(b.choice){o[b.choice.a]=1;o[b.choice.b]=1}});return o}
function storyBeatById(story,id){return(story&&story.beats||[]).filter(function(b){return b.id===id})[0]||null}
/* a cameo's voice (Q5): "other" is the voice set's other voice: a woman's cameo Sonia · Raquel, a man's Ryan · Duarte lowered
   (services/voice.js VOICE_RECIPES cameo_woman, cameo_man); none: the guide's own voice */
function storyCameoRecipe(t){return t&&t.who&&t.voice==="other"?(t.cast==="woman"?"cameo_woman":"cameo_man"):""}
/* the stops a planned story walks (P3: a story route's stops are its beats' links, never typed): the first beat's place, then each link's
   place in turn, each once */
function storyStops(beats){var out=[];(beats||[]).forEach(function(b,i){var s=b.link||(!out.length&&b.where?b.where.place:"");if(s&&out.indexOf(s)<0)out.push(s)});return out}

/* ----- the reach (derived, never typed: _4.9 §5.4) ----- */
/* every surface a story is reached from: the cards of its places, Experiences › 6.4 (a 6.4 story, or a card's in Automatic), the scene or
   show whose parts it uses, the finale (a story using the scene's acts: Expert's Tell me the story), the suggestions (a story kind) and
   the guide's offer at its first place (the one pace) */
function storyReach(story){if(!story)return[];var out=[],pl=storyPlaces(story);
  pl.forEach(function(id){var p=placeById(id),pt=p&&(p.point||p.card);if(pt&&POINTS[pt])out.push({kind:"card",point:pt,place:id})});
  if(story.home==="card"&&!out.some(function(r){return r.point===story.point}))out.unshift({kind:"card",point:story.point,place:story.place});
  out.push({kind:"list",node:"6.4",auto:story.home==="card"});
  var acts={},mos={};(story.beats||[]).forEach(function(b){if(b.act)(acts[b.act.scene]=acts[b.act.scene]||[]).indexOf(b.act.key)<0&&acts[b.act.scene].push(b.act.key);if(b.moment)(mos[b.moment.id]=mos[b.moment.id]||[]).push(b.moment.part)});
  Object.keys(acts).forEach(function(k){out.push({kind:"scene",scene:k,acts:acts[k]});if(acts[k].length>=2)out.push({kind:"finale",scene:k})});
  Object.keys(mos).forEach(function(m){out.push({kind:"moment",moment:m,parts:mos[m]})});
  var E=story.end||{};if(E.offer&&E.offer.moment)out.push({kind:"moment",moment:E.offer.moment,parts:[E.offer.part],offer:true});
  out.push({kind:"suggest"});if(pl[0])out.push({kind:"offer",place:pl[0]});return out}

/* ----- the problems (the build's check, _4.9 §5.8) ----- */
/* each story's problems as plain sentences: no kind (or an unknown one), no sure, no beats; a beat that points at nothing on the wall (no
   frame, part, use, act or place that is there); more than one choice, cameo or question; a cameo with no source not said "as he might
   have said"; a When that names no stop */
function storyProblems(list){var out=[],R=STORY_RULES;(list||storyList()).forEach(function(s){if(!s)return;var nm="Story "+(storyWord(s.name,{})||s.id)+" ("+s.id+")",bs=s.beats||[];
  if(R.kinds.indexOf(s.kind)<0)out.push(nm+": no kind (History, Legend, Curiosity or Imagined), so no honesty label");
  if(R.sure.indexOf(s.sure)<0)out.push(nm+": How sure is not set");
  if(!bs.length)out.push(nm+": no beats");
  var n={choice:0,cameo:0,question:0};bs.forEach(function(b){if(b.choice)n.choice++;if(b.teller&&b.teller.who)n.cameo++;if(b.question)n.question++;
    if(!storyBeatWhere(b,s))out.push(nm+": beat "+b.id+" points at nothing on the wall");
    if(b.when&&b.when.stop&&stopIndex("years",b.when.stop)<0)out.push(nm+": beat "+b.id+"'s When names no stop of the wall's time ("+b.when.stop+")");
    if(b.teller&&b.teller.who&&R.quotes.indexOf(b.teller.quote)<0)out.push(nm+": beat "+b.id+"'s cameo is not labelled (a sourced quote, or \"as he might have said\")");
    if(b.teller&&b.teller.who&&b.teller.quote==="sourced"&&!b.teller.source)out.push(nm+": beat "+b.id+"'s cameo is called sourced but names no source");
    if(b.act){var sc=(D.wall.scenes||[]).filter(function(x){return x.id===b.act.scene})[0];if(!sc||!actOf(sc,b.act.key))out.push(nm+": beat "+b.id+" uses an act that is not there ("+b.act.scene+" "+b.act.key+")")}
    if(b.link&&!placeById(b.link))out.push(nm+": beat "+b.id+"'s link names no place of the wall ("+b.link+")");
    if(b.choice&&!(storyBeatById(s,b.choice.a)&&storyBeatById(s,b.choice.b)))out.push(nm+": beat "+b.id+"'s choice names a branch that is not one of its beats")});
  if(R.asks.indexOf((s.end||{}).kind)>=0)n.question++;if((s.end||{}).kind==="myth"&&["myth","fact"].indexOf(s.end.verdict)<0)out.push(nm+": its myth or fact has no verdict (Myth or Fact)");
  Object.keys(R.max).forEach(function(k){if(n[k]>R.max[k])out.push(nm+": "+n[k]+" "+k+"s (at most "+R.max[k]+" a story)")})});
  return out}
