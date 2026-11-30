"""The Paço da Ribeira's content, ported by hand from the Lab (read 2026-11-30). Pure data, no logic.

Sources (lab_src/src/):
  core/content.js   D.poi.card (the card's blocks and their own words), KWORDS (the words of the kinds a block shows when it names none),
                    D.poi.story (the Story block's page), the block order (Audio Guide moved to second)
  card/hero.js      D.poi.hero
  world/places.js   D.wall.pois[ribeira_palace] (identity, today, built, facts, interests, learn more, on the wall, parts)
  guide/tour.js     D.tour.guideSteps (the written tour)
  guidance/catalog.js  D.tour.tourQ, tourGuess, tourWord, tourFind, ptJokes;  core/words.js ptj_painting_1;  guide/dock.js guideAsks
  core/media.js     D.media (the records the card and the place use)

T(en, pt) = the same words for every audience; A(expert=T, fun=T) = words per audience.
Part positions are NOT the Lab's: the Lab's wall is another stretch of the panel (see README). They are re-placed on zone 1 by eye.
"""


def T(en, pt):
    return {"en": en, "pt": pt}


def A(expert, fun):
    return {"expert": expert, "fun": fun}


NAME = T("The Ribeira Palace", "O Paço da Ribeira")
SUMMARY_EN = "The king's palace on the river, before 1755."
SUMMARY = T("The king's palace on the river, before 1755.", "O palácio do rei junto ao rio, antes de 1755.")
KEYWORDS = T("king, royal, river, Terreiro do Paço, library, 1755", "rei, real, rio, Terreiro do Paço, biblioteca, 1755")

TODAY = {"state": "gone", "at": {"lat": 38.7075, "lon": -9.13639}, "from": "wikidata:Q999002", "wikidata": "Q999002",
         "name": T("the Praça do Comércio", "a Praça do Comércio")}
BUILT = ["1500", "1580"]
LOST_IN = "1755"
FACTS = {"people": [{"t": "pe_manuel", "role": "ordered"}, {"t": "pe_philip", "role": "ordered"}, {"t": "pe_terzi", "role": "built"}],
         "styles": ["st_manueline", "st_mannerist"], "functions": ["fn_royal", "fn_trade"], "motifs": ["mo_ships"]}
INTERESTS = ["politics", "architecture", "sea", "quake", "art"]
LEARN_MORE = [
    {"kind": "arts", "title": T("The Ribeira Palace on Google Arts & Culture", "O Paço da Ribeira no Google Arts & Culture"),
     "url": "https://artsandculture.google.com/search?q=Pa%C3%A7o%20da%20Ribeira"},
    {"kind": "museum", "title": T("Museu de Lisboa: the city before 1755", "Museu de Lisboa: a cidade antes de 1755"), "url": "https://museudelisboa.pt"},
    {"kind": "book", "title": T("The Last Day, by Nicholas Shrady (2008)", "The Last Day, de Nicholas Shrady (2008)"),
     "url": "https://openlibrary.org/search?q=the+last+day+shrady"},
]

# ---- the hero (card/hero.js) -> the card's Header block
HERO = {"title": T("The Ribeira Palace", "O Paço da Ribeira"), "eyebrow": T("Lisbon · c. 1500 to 1755", "Lisboa · c. 1500 a 1755"),
        "pic": "paco_hero", "pic2": "paco_gallery_2", "then": "paco_before_1755", "fx": 50, "fy": 50}

# ---- the card's blocks, in the Lab's order after content.js line 42 (Audio Guide second)
STORY_META = {
    "kind": "history", "sure": "high",
    "sources": [{"by": "Dirk Stoop", "title": T("The Terreiro do Paço, 1662 (the painting the story opens on)",
                                                "O Terreiro do Paço, 1662 (a pintura com que a história abre)"), "url": ""}],
    "hook": A(T("Why would a king leave his castle on the hill to live by the docks?",
                "Porque deixaria um rei o seu castelo no monte para viver junto às docas?"),
              T("Why would a king leave his castle on the hill to live right by the boats?",
                "Porque deixaria um rei o castelo no monte para viver mesmo ao pé dos barcos?")),
    "teller": "guide", "end_kind": "none",
    "end_look": A(T("Look up: the palace is still there in the tiles, by the river.", "Olhe lá para cima: o paço continua nos azulejos, junto ao rio."),
                  T("Look up: the palace is still there in the tiles. Can you find it?", "Olha lá para cima: o palácio continua nos azulejos. Consegues encontrá-lo?")),
    "pic": "paco_gallery_3",
}
QUICK_FACTS = [(T("Royal home for", "Casa real durante"), T("About 250 years", "Cerca de 250 anos")),
               (T("Lost", "Perdido"), T("1 November 1755", "1 de novembro de 1755"))]
AUDIO_CHAPTERS = [("0:00", T("The river palace", "O palácio do rio")), ("1:20", T("The opera", "A ópera")), ("2:30", T("1755", "1755"))]
INLINE = {"text": T("The palace had its own opera house, opened in March 1755.", "O palácio tinha a sua própria ópera, inaugurada em março de 1755."),
          "back": T("It stood for only seven months.", "Durou apenas sete meses.")}
BEFORE_AFTER = {"before": "paco_before_1755", "after": "h7_act4_today", "blabel": T("Before 1755", "Antes de 1755"), "alabel": T("Today", "Hoje")}
GALLERY = {"imgs": ["paco_gallery_1", "paco_gallery_2", "paco_gallery_3", "paco_before_1755"],
           "cap": T("The square through three centuries.", "A praça ao longo de três séculos.")}
MODEL_3D = {"model": "azulejo_arch", "start_yaw": 30, "on_wall": "on"}
PANO_360 = {"pano": "tiled_room_360", "start": 0}
QUIZ = [
    {"q": T("Which king moved the court to the river?", "Que rei mudou a corte para o rio?"),
     "choices": [T("Manuel I", "D. Manuel I"), T("Philip I", "Filipe I"), T("José I", "D. José I")], "ok": 0,
     "why": T("Manuel I moved the court to the river around 1500.", "D. Manuel I mudou a corte para o rio por volta de 1500.")},
    {"q": T("What stood at the palace's corner, over the water?", "O que se erguia no canto do paço, sobre a água?"),
     "choices": [T("The Torreão", "O Torreão"), T("The opera house", "A ópera"), T("The royal chapel", "A capela real")], "ok": 0,
     "why": T("The Torreão, the corner tower, rose in the 1580s.", "O Torreão, a torre do canto, ergueu-se nos anos 1580.")},
    {"q": T("In which year was the palace lost?", "Em que ano se perdeu o paço?"),
     "choices": [T("1580", "1580"), T("1755", "1755"), T("1807", "1807")], "ok": 1,
     "why": T("The earthquake, the fire and the tsunami of 1 November 1755.", "O terramoto, o incêndio e o maremoto de 1 de novembro de 1755.")},
]
PRACTICAL = {"rows": [(T("Where", "Onde"), T("Praça do Comércio", "Praça do Comércio"), "compass"),
                      (T("Today", "Hoje"), T("An open square, always", "Praça aberta, sempre"), "eye"),
                      (T("Metro", "Metro"), T("Terreiro do Paço", "Terreiro do Paço"), "tour")],
             "open_row": 1}

# Lab block id -> the card's block key (block_1 is the hero's Header)
BLOCK_KEYS = {"hero": "block_1", "b_facts": "block_2", "b_audio": "block_3", "b_fun": "block_4", "b_story": "block_5",
              "b_ba": "block_6", "b_gal": "block_7", "b_3d": "block_8", "b_360": "block_9", "b_quiz": "block_10", "b_info": "block_11"}

# ---- the Story block's page (D.poi.story), each row: id, its layout (kind or pattern), style, beat, and its elements
STORY_ROWS = [
    {"id": "r1", "pattern": "pt1", "beat": {"part": "palace_front"}, "els": [
        {"element": "picture", "media": "paco_gallery_3", "text": T("The Terreiro do Paço in 1662, the palace along the river front.",
                                                                   "O Terreiro do Paço em 1662, o palácio ao longo da frente ribeirinha."), "credit": "Dirk Stoop"},
        {"element": "eyebrow", "text": T("Lisbon · c. 1500 to 1755", "Lisboa · c. 1500 a 1755")},
        {"element": "title", "text": T("Two hundred and fifty years by the river", "Duzentos e cinquenta anos à beira-rio")},
        {"element": "lede", "text": T("For about 250 years the kings of Portugal lived by the river, in a palace that opened straight onto the Tagus.",
                                      "Durante cerca de 250 anos, os reis de Portugal viveram à beira do rio, num palácio aberto diretamente para o Tejo.")}]},
    {"id": "r2", "kind": "paragraph", "style": "st9", "beat": {"part": "quay"}, "els": [
        {"element": "paragraph", "text": A(
            T("Around 1500 Manuel I moved the court from the castle on the hill down to the river front, beside the docks, and paid for the new palace with the wealth of the India voyages: the crown now lived where its trade arrived.",
              "Por volta de 1500, D. Manuel I mudou a corte do castelo no monte para a frente ribeirinha, junto às docas, e pagou o novo paço com a riqueza das viagens à Índia: a coroa passava a viver onde o seu comércio chegava."),
            T("King Manuel thought his castle on the hill was too small. So around 1500 he built a new palace right by the river, and filled it with the riches the ships brought back from India!",
              "O rei D. Manuel achava o castelo no monte pequeno demais. Por isso, por volta de 1500, construiu um palácio novo mesmo junto ao rio, e encheu-o com as riquezas que os navios traziam da Índia!"))}]},
    {"id": "r3", "kind": "heading", "els": [{"element": "heading", "text": T("Two centuries of additions", "Dois séculos de acrescentos")}]},
    {"id": "r4", "kind": "paragraph", "beat": {"len": "classic", "part": "roofline"}, "els": [
        {"element": "paragraph", "text": A(
            T("Later kings kept adding to it; under Philip I the river front gained a new wing and its [[corner tower]].",
              "Os reis seguintes foram-lhe acrescentando partes; com Filipe I, a frente do rio ganhou uma ala nova e o seu [[torreão]]."),
            T("Later kings kept adding to it. In the 1580s, under Philip I, who ruled Portugal and Spain together, the river front received a new wing and its corner tower, the [[Torreão]].",
              "Os reis seguintes foram acrescentando obra. Na década de 1580, com Filipe I, que reinava em Portugal e em Espanha, a frente ribeirinha ganhou uma nova ala e o seu torreão de canto, o [[Torreão]]."))}]},
    {"id": "r5", "pattern": "pt3", "beat": {"len": "classic", "part": "palace"}, "els": [
        {"element": "heading", "text": T("What was inside", "O que havia lá dentro")},
        {"element": "card", "title": T("A royal city", "Uma cidade real"),
         "text": T("A library of some 70,000 books, paintings and maps, the royal archive, a chapel, offices and workshops and, next door, the new opera house.",
                   "Uma biblioteca com cerca de 70 000 livros, pinturas e mapas, o arquivo real, uma capela, gabinetes e oficinas e, ao lado, a nova ópera.")}]},
    {"id": "r6", "pattern": "pt7", "beat": {"len": "classic", "part": "palace_front"}, "els": [
        {"element": "heading", "text": T("Then and now", "Antes e agora")},
        {"element": "before_after", "before": "paco_before_1755", "after": "h7_act4_today"},
        {"element": "caption", "text": T("Drag across: the palace before 1755, and the square that took its place.",
                                         "Arraste: o palácio antes de 1755 e a praça que ficou no seu lugar.")}]},
    {"id": "r7", "pattern": "pt2", "beat": {"part": "tile"}, "els": [
        {"element": "quote", "text": T("Where the palace had stood, an open square was laid out to the river.", "Onde estivera o palácio, abriu-se uma praça para o rio."),
         "cite": "The Pombaline plan, 1758"}]},
    {"id": "r8", "kind": "heading", "style": "st6", "els": [{"element": "heading", "text": T("One morning in November", "Uma manhã de novembro")}]},
    {"id": "r9", "kind": "paragraph", "beat": {"part": "river", "when": "stop:quake"}, "els": [
        {"element": "paragraph", "text": T("On the morning of 1 November 1755, All Saints' Day, an earthquake, a fire and a tsunami destroyed the palace, its library and the opera house in a few hours.",
                                           "Na manhã de 1 de novembro de 1755, Dia de Todos os Santos, um terramoto, um incêndio e um maremoto destruíram em poucas horas o palácio, a biblioteca e a ópera.")}]},
    {"id": "r10", "kind": "carousel", "style": "st27", "beat": {"len": "deep"}, "els": [
        {"element": "carousel", "medias": ["paco_gallery_1", "paco_gallery_2", "paco_gallery_3"], "text": T("The square through three centuries.", "A praça ao longo de três séculos.")}]},
    {"id": "r11", "kind": "video", "beat": {"len": "deep"}, "els": [
        {"element": "video", "media": "paco_hero", "text": T("From the square to the castle · 0:55", "Da praça ao castelo · 0:55")}]},
]

# ---- the written tour (guide/tour.js), refs re-pointed to block keys and story rows
TOUR_STEPS = [
    {"id": "g0", "view": "main", "ref": "hero", "act": "teaser", "text": A(
        T("The Ribeira Palace: the royal residence for about two and a half centuries, until the earthquake of 1755. Let us go through what is known of it.",
          "O Paço da Ribeira: residência real durante cerca de dois séculos e meio, até ao terramoto de 1755. Vejamos o que se sabe dele."),
        T("Hi! I'm {name}. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?",
          "Olá! Sou o {name}. Reis e rainhas viveram aqui, junto ao rio, durante muito tempo. Queres ver o palácio deles?"))},
    {"id": "g1", "view": "main", "ref": "b_facts", "act": "show", "text": T(
        "It was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.",
        "Foi casa real durante cerca de duzentos e cinquenta anos, até se perder a um de novembro de 1755.")},
    {"id": "g2", "view": "main", "ref": "b_fun", "act": "show", "kind": "request", "request": {"act": "tap", "on": "flip"},
     "asks": {"remind": T("Go on, tap the card to flip it.", "Vá, toque no cartão para o virar."),
              "closer": T("Just one tap on the card, and you'll see what's on the other side.", "Basta um toque no cartão e vê o que está do outro lado.")},
     "text": T("Here is something surprising. Tap the card to flip it.", "Aqui está algo surpreendente. Toque no cartão para o virar.")},
    {"id": "g3", "view": "story", "ref": "r1", "act": "open", "text": T("Want to see the palace as it really was? Two hundred and fifty years by the river.",
                                                                       "Quer ver o paço como era de verdade? Duzentos e cinquenta anos à beira-rio.")},
    {"id": "g4", "view": "story", "ref": "r2", "act": "read", "on_wall": "rp2", "on_wall_at": "word",
     "on_wall_word": {"en|expert": 16, "en|fun": 22, "pt|expert": 17, "pt|fun": 24}, "text": None},
    {"id": "g5", "view": "story", "ref": "r5", "act": "show", "tags": {"len": "classic"}, "text": T(
        "Inside: a library of some seventy thousand books, the royal archive, a chapel, and next door a brand new opera house.",
        "Lá dentro: uma biblioteca com cerca de setenta mil livros, o arquivo real, uma capela e, ao lado, uma ópera acabada de construir.")},
    {"id": "g6", "view": "story", "ref": "r6", "act": "show", "kind": "request", "request": {"act": "drag", "on": "compare"},
     "asks": {"remind": T("Drag the line across the picture.", "Arraste a linha sobre a imagem."),
              "closer": T("Slide it all the way across, and see what changed.", "Deslize até ao fim e veja o que mudou.")},
     "text": T("Drag across the picture: the palace before 1755, and the square that took its place.",
               "Arraste sobre a imagem: o palácio antes de 1755 e a praça que ficou no seu lugar.")},
    {"id": "g7", "view": "story", "ref": "r9", "act": "read", "on_wall": "quake1755", "on_wall_at": "end", "text": None,
     "more": T("The king and his family were at Belém that morning, outside the city, and were spared.",
               "O rei e a família estavam em Belém nessa manhã, fora da cidade, e escaparam.")},
    {"id": "g7x", "view": "story", "ref": "r9", "act": "show", "tags": {"len": "deep"}, "text": T(
        "What was lost with it: the library of some seventy thousand books and the royal archive, burnt in the fire that followed the earthquake.",
        "O que se perdeu com ele: a biblioteca de cerca de setenta mil livros e o arquivo real, queimados no incêndio que se seguiu ao terramoto.")},
    {"id": "g8", "view": "main", "ref": "b_gal", "act": "show", "tags": {"len": "classic"}, "text": T(
        "Back on the card, the gallery shows the square through three centuries.", "De volta ao cartão, a galeria mostra a praça ao longo de três séculos.")},
    {"id": "g9", "view": "main", "ref": "b_quiz", "act": "show", "kind": "quiz", "ans": "g4", "text": T(
        "Ready for a question? Which king moved the court to the river? Tap your answer.", "Pronto para uma pergunta? Que rei mudou a corte para o rio? Toque na sua resposta.")},
    {"id": "g10", "view": "main", "ref": "hero", "act": "end", "text": T(
        "That was the Ribeira Palace. Ask me anything, or explore on your own.", "Este foi o Paço da Ribeira. Pergunte-me o que quiser, ou explore sozinho.")},
]
TOUR_QUIZ = {
    "g1": {"q": T("How long was the palace the royal home?", "Durante quanto tempo foi o palácio casa real?"),
           "a": [T("About 250 years", "Cerca de 250 anos"), T("About 50 years", "Cerca de 50 anos"), T("About 500 years", "Cerca de 500 anos")], "ok": 0,
           "why": T("Kings lived here about 250 years, until 1755.", "Os reis viveram aqui cerca de 250 anos, até 1755."), "src": "human", "reviewed": ["en", "pt"]},
    "g4": {"q": T("What filled the new palace?", "O que encheu o novo palácio?"),
           "a": [T("The wealth of the India voyages", "A riqueza das viagens à Índia"), T("Gold from Brazil", "Ouro do Brasil"), T("Spanish silver", "Prata espanhola")], "ok": 0,
           "why": T("Manuel I filled it with the riches of the India voyages.", "D. Manuel I encheu-o com a riqueza das viagens à Índia."), "src": "human", "reviewed": ["en", "pt"],
           "hint": T("Think of where the king's ships were sailing home from.", "Pense de onde voltavam os navios do rei."), "hint_reviewed": ["en", "pt"]},
    "g5": {"q": T("How many books did the palace library hold?", "Quantos livros tinha a biblioteca do palácio?"),
           "a": [T("About 7,000", "Cerca de 7 000"), T("About 70,000", "Cerca de 70 000"), T("About 700,000", "Cerca de 700 000")], "ok": 1,
           "why": T("Some seventy thousand books, beside the royal archive.", "Cerca de setenta mil livros, ao lado do arquivo real."), "src": "human", "reviewed": ["en", "pt"]},
    "g6": {"q": T("What took the palace's place?", "O que ficou no lugar do palácio?"),
           "a": [T("A square", "Uma praça"), T("A cathedral", "Uma catedral"), T("A harbour", "Um porto")], "ok": 0,
           "why": T("The square, the Terreiro do Paço, took its place.", "A praça, o Terreiro do Paço, ficou no seu lugar."), "src": "ai", "reviewed": []},
    "g7": {"q": T("What destroyed the palace in 1755?", "O que destruiu o palácio em 1755?"),
           "a": [T("A war", "Uma guerra"), T("An earthquake, a fire and a tsunami", "Um terramoto, um incêndio e um maremoto"), T("A great flood", "Uma grande cheia")], "ok": 1,
           "why": T("All three struck on the morning of 1 November.", "Os três chegaram na manhã de 1 de novembro."), "src": "human", "reviewed": ["en", "pt"]},
    "g8": {"q": T("What does the gallery show?", "O que mostra a galeria?"),
           "a": [T("The king's portraits", "Retratos do rei"), T("The square through three centuries", "A praça ao longo de três séculos")], "ok": 1,
           "why": T("Three centuries of the square, in pictures.", "Três séculos da praça, em imagens."), "src": "human", "reviewed": ["en", "pt"]},
}
TOUR_GUESS = {"g4": {"q": T("When do you think the king moved the court down to the river?", "Quando acha que o rei mudou a corte para junto do rio?"),
                     "n": 1500, "from": 1400, "to": 1700, "unit": "year", "src": "human", "reviewed": ["en", "pt"]}}
TOUR_WORD = [{"lang": "en", "word": "palace", "span": ["g3", "g4"], "src": "suggested", "reviewed": True},
             {"lang": "pt", "word": "palácio", "span": ["g6", "g7"], "src": "suggested", "reviewed": True}]
# the Lab's find pointed at the Torreão POINT (a stand-in card); on the real wall the Torreão is a part of this place
TOUR_FIND = [{"after": "g3", "part": "torreao", "thing": T("the great corner tower", "o grande torreão")}]
TOUR_JOKES = [T("A palace by the river: the king went to work by boat.", "Um palácio à beira-rio: o rei ia trabalhar de barco.")]
TOUR_ASKS = [T("What happened in 1755?", "O que aconteceu em 1755?"), T("Who lived here?", "Quem viveu aqui?"),
             T("Show me the palace", "Mostra-me o palácio"), T("What was inside?", "O que havia lá dentro?")]

# ---- its named parts on the wall: the Lab's keys, names, roles and facts; positions RE-PLACED by eye on zone 1 (section-local cm,
# x right from the print's left edge, y down from the panel's top), to verify in the Editor. torreao is new: the Lab had it as a point.
PARTS = [
    {"key": "palace", "name": T("The palace", "O paço"), "at": (95, 58), "fact": 0},
    {"key": "quay", "name": T("The quay", "O cais"), "at": (100, 86), "fact": 1},
    {"key": "tile", "name": T("A tile by the palace", "Um azulejo junto ao paço"), "role": "tile", "at": (98, 78), "box": (91, 71, 105, 85)},
    {"key": "roofline", "name": T("The palace's roofline", "O telhado do paço"), "role": "roofline", "at": (118, 49), "box": (60, 44, 175, 54)},
    {"key": "river", "name": T("The river", "O rio"), "role": "river", "at": (100, 105), "box": (0, 95, 202, 114)},
    {"key": "palace_front", "name": T("The palace front", "A frente do paço"), "at": (90, 55), "box": (0, 30, 175, 78)},
    {"key": "torreao", "name": T("The Torreão", "O Torreão"), "at": (30, 30), "box": (5, 3, 60, 75)},
]
# ---- On the wall (world.onWall): the Lab's uses (placement.part -> anchor, a region key; cue step -> tour_step); rp3, rp4 and rp6 carry media fitted to the Lab's wall (another stretch of the panel)
ON_WALL = [
    {"id": "rp1", "name": "The palace rises", "look": "m3_rise", "placement": {"block": "block_8", "height_cm": 24}, "cue": "view"},
    {"id": "rp2", "name": "Ships at the quay", "look": "wl_ships", "points": True, "placement": {"anchor": "river", "block": "block_2"}, "cue": "tour_step"},
    {"id": "rp3", "name": "The river, living", "look": "wl_living", "media": "h4_quay_living", "placement": {"anchor": "river"}, "cue": "view", "remake": True},
    {"id": "rp4", "name": "The palace in depth", "look": "wl_layers", "media": "h3_palace_layers", "placement": {"anchor": "palace_front"}, "cue": "time",
     "when": "years:..1755", "remake": True},
    {"id": "rp5", "name": "The palace in light", "look": "wl_golden", "points": True, "placement": {"anchor": "palace_front"}, "cue": "moment"},
    {"id": "rp6", "name": "The palace in colour", "look": "wl_colour", "media": "h6_palace_colour", "placement": {"anchor": "palace_front"}, "cue": "moment", "remake": True},
]

# ---- the media records it needs (core/media.js), with the Lab's file (relative to proj_guides/_4.2_TileStories_Lab/)
COMMONS = "https://commons.wikimedia.org/wiki/File:"
MEDIA = [
    {"id": "paco_hero", "kind": "picture", "name": "Terreiro do Paço in 1662", "lab": "lab_src/assets/paco_hero.jpg", "size": 48698, "tier": "essential",
     "caption": T("The Terreiro do Paço in 1662", "O Terreiro do Paço em 1662"),
     "source": {"by": "Dirk Stoop", "from": "Wikimedia Commons", "url": COMMONS + "Terreiro_do_Pa%C3%A7o_em_1662.jpg"}, "licence": "Public domain", "input_rights": "pd",
     "credit": T("Dirk Stoop, c. 1662", "Dirk Stoop, c. 1662"),
     "evidence": {"kind": "record", "sure": "high", "how": T("A painting made in 1662, while the palace stood: the river front as Dirk Stoop saw it.",
                                                            "Uma pintura de 1662, quando o paço existia: a frente ribeirinha como Dirk Stoop a viu.")}},
    {"id": "paco_gallery_1", "kind": "picture", "name": "Royal procession, 23 April 1662", "lab": "lab_src/assets/paco_gallery_1.jpg", "size": 52533, "tier": "essential",
     "caption": T("A painting of the square with the palace and its corner tower by the river", "Uma pintura da praça com o paço e o seu torreão junto ao rio"),
     "source": {"by": "Unknown", "from": "Wikimedia Commons", "url": COMMONS + "Cortejo_Real_no_Terreiro_do_Pa%C3%A7o,_23_de_Abril_de_1662.png"}, "licence": "Public domain",
     "input_rights": "pd", "credit": T("Anonymous, 1662", "Anónimo, 1662"),
     "evidence": {"kind": "record", "sure": "high", "how": T("A print of the royal procession of 1662 in the square, made at the time.",
                                                            "Uma gravura do cortejo real de 1662 na praça, feita na época.")}},
    {"id": "paco_gallery_2", "kind": "picture", "name": "Ruins of the Ópera do Tejo, 1757", "lab": "lab_src/assets/paco_gallery_2.jpg", "size": 112843,
     "caption": T("An engraving of the ruins the earthquake left", "Uma gravura das ruínas que o terramoto deixou"),
     "source": {"by": "Jacques Philippe Le Bas", "from": "Wikimedia Commons",
                "url": COMMONS + "Ruinas_da_%C3%93pera_do_Tejo_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png"},
     "licence": "Public domain", "input_rights": "pd", "credit": T("Jacques Philippe Le Bas, 1757", "Jacques Philippe Le Bas, 1757"),
     "evidence": {"kind": "record", "sure": "high", "how": T("An engraving of the ruins two years after the earthquake.", "Uma gravura das ruínas dois anos depois do terramoto.")}},
    {"id": "paco_gallery_3", "kind": "picture", "name": "The palace front and garden, 1687", "lab": "lab_src/assets/paco_gallery_3.jpg", "size": 125714, "focus": [0.5, 0.47],
     "caption": T("A drawing of fireworks over a garden laid out on the square", "Um desenho de fogo de artifício sobre um jardim desenhado na praça"),
     "source": {"by": "João dos Reis", "from": "Wikimedia Commons", "url": COMMONS + "Fogo_artif%C3%ADcio_representado_no_terreno_do_Pa%C3%A7o.jpg"},
     "licence": "Public domain", "input_rights": "pd", "credit": T("João dos Reis, 1687", "João dos Reis, 1687"),
     "evidence": {"kind": "record", "sure": "high", "how": T("A print of fireworks in the palace square, made in 1687.", "Uma gravura de fogo de artifício na praça do paço, de 1687.")}},
    {"id": "paco_before_1755", "kind": "picture", "name": "The square before the 1755 earthquake", "lab": "lab_src/assets/paco_before_1755.jpg", "size": 87337, "tier": "essential",
     "caption": T("The palace as it looked before 1755", "O paço tal como era antes de 1755"),
     "source": {"by": "Unknown", "from": "Wikimedia Commons", "url": COMMONS + "Terreiro_do_Pa%C3%A7o_antes_do_Terramoto_de_1755.png"}, "licence": "Public domain",
     "input_rights": "pd", "credit": T("Anonymous", "Anónimo"),
     "evidence": {"kind": "reconstruction", "sure": "medium", "how": T(
         "An anonymous view of the square before the earthquake. Its maker and its date are not known, so it is a reconstruction: its palace front agrees with the painting of 1662 and the print of 1687.",
         "Uma vista anónima da praça antes do terramoto. Não se sabe quem a fez nem quando, por isso é uma reconstituição: a frente do paço concorda com a pintura de 1662 e a gravura de 1687.")}},
    {"id": "h7_act4_today", "kind": "picture", "role": "keyframe", "name": "Today's river front (a photo from the Tagus)", "lab": "hero/H7/act4_today_halun_9656.jpg",
     "size": 626913, "tier": "full", "review": "draft",
     "source": {"by": "Jakub Hałun", "from": "Wikimedia Commons",
                "url": COMMONS + "View_of_Pra%C3%A7a_do_Com%C3%A9rcio_from_the_Tagus_River_in_Lisbon,_20250604_2038_9656.jpg"},
     "licence": "CC BY 4.0", "input_rights": "open", "credit": T("Photo: Jakub Hałun, CC BY 4.0, via Wikimedia Commons", "Foto: Jakub Hałun, CC BY 4.0, via Wikimedia Commons"),
     "evidence": {"kind": "photo", "sure": "high", "how": T("A photo from the Tagus, 4 June 2025: the arch, the statue and the east wing.",
                                                           "Uma fotografia tirada do Tejo, a 4 de junho de 2025: o arco, a estátua e a ala nascente.")}},
    {"id": "azulejo_arch", "kind": "model", "name": "Azulejo arch (a stand-in)", "lab": "lab_src/assets/media/azulejo_arch.glb", "size": 15476, "tier": "showcase",
     "review": "approved", "moves": True, "still": "azulejo_arch_still", "lods": [{"level": "LOD0", "size": 15476}],
     "source": {"by": "Unity's sample (TileStories/CardMedia/models)", "from": "the framework", "url": ""}, "licence": "The project's own", "credit": T("TileStories", "TileStories"),
     "evidence": {"kind": "reconstruction", "sure": "low", "how": T(
         "A stand-in for the lost palace: an arch from the framework's samples, not the palace itself. The heritage model will come from a partner's reconstruction.",
         "Um substituto do paço perdido: um arco das amostras da framework, não o próprio paço. O modelo patrimonial virá da reconstituição de um parceiro.")}},
    {"id": "azulejo_arch_still", "kind": "picture", "name": "Azulejo arch · its still", "lab": "lab_src/assets/azulejo_arch_still.png", "size": 30096, "tier": "showcase",
     "caption": T("The azulejo arch, the 3D model's still", "O arco de azulejos, a imagem fixa do modelo 3D"),
     "source": {"by": "A still of the 3D model (the Lab's stage)", "from": "the framework", "url": ""}, "licence": "The project's own", "credit": T("TileStories", "TileStories"),
     "evidence": {"kind": "reconstruction", "sure": "low", "how": T("A still of the arch the 3D model turns: a stand-in from the framework's samples, not the palace itself.",
                                                                   "Uma imagem fixa do arco que o modelo 3D roda: um substituto das amostras da framework, não o próprio paço.")}},
    {"id": "tiled_room_360", "kind": "panorama", "name": "Tiled room (a sample)", "lab": "lab_src/assets/media/tiled_room_360.jpg", "size": 289114, "review": "approved", "tier": "full",
     "source": {"by": "Unity's sample (TileStories/CardMedia)", "from": "the framework", "url": ""}, "licence": "The project's own", "credit": T("TileStories", "TileStories"),
     "evidence": {"kind": "record", "sure": "high", "how": T("A sample panorama of a tiled room, not a room of the palace.", "Um panorama de amostra de uma sala azulejada, não uma sala do paço.")}},
    # wall-bound: fitted to the Lab's wall picture (zone 3's riverfront), so they must be remade on zone 1 before they can play here
    {"id": "h3_palace_layers", "kind": "layers", "role": "layer", "name": "The palace front in four depth layers (Lab draft, fitted to another stretch: remake)",
     "lab": "hero/H3/ (layer_0_sky.png, layer_1_far_city.png, layer_2_palace.png, layer_3_quay.png, grout_overlay.png)", "size": 4544993, "tier": "full", "review": "draft",
     "wall_bound": True, "credit": T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", "TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")},
    {"id": "h4_quay_living", "kind": "video", "role": "living", "name": "The quay, living (Lab AI draft, fitted to another stretch: remake)",
     "lab": "hero/H4/quay_living_draft_stacked.mp4", "size": 478271, "tier": "full", "review": "draft", "moves": True, "still": "h4_quay_still", "fallback": "look:wl_flow_river",
     "wall_bound": True, "credit": T("Animated with Gemini · photo: Vitor Oliveira, CC BY-SA 2.0", "Animado com Gemini · foto: Vitor Oliveira, CC BY-SA 2.0")},
    {"id": "h4_quay_still", "kind": "picture", "name": "The quay at rest (H4's still)", "lab": "hero/H4/quay_living_draft_first.png", "size": 967014, "tier": "full", "review": "draft",
     "wall_bound": True, "credit": T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", "TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")},
    {"id": "h6_palace_colour", "kind": "picture", "role": "repaint", "name": "The palace in colour (Lab AI draft, fitted to another stretch: remake)",
     "lab": "hero/H6/takes/colour_take2.jpg", "size": 1063362, "tier": "full", "review": "draft", "fallback": "look:wl_colour", "wall_bound": True,
     "credit": T("Repainted with Gemini · after Dirk Stoop, c. 1662 · photo: Vitor Oliveira, CC BY-SA 2.0", "Repintado com Gemini · segundo Dirk Stoop, c. 1662 · foto: Vitor Oliveira, CC BY-SA 2.0"),
     "evidence": {"kind": "reconstruction", "sure": "low", "how": T(
         "A draft: the palace as it may have looked in colour, painted by AI after the 1662 painting by Dirk Stoop. The historian checks it before any final.",
         "Um rascunho: o paço como talvez fosse a cores, pintado por IA a partir da pintura de Dirk Stoop de 1662. O historiador verifica-o antes de qualquer versão final.")}},
]
