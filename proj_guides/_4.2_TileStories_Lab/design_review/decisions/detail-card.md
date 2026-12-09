# Cartão de detalhe — o conteúdo do cartão (DC)
Comentários lidos até 2026-12-09T15:04:26Z (DC1 PKSfXwtCE5Snz3Y1Ppqgiz; DC2 BqKkzHZhJdzX746DvSdADD; DC2-R Sge1rbJQTUqt6S1FLdVCv8; DC2-S Cj8oa4TmUoUZnn7Pfbmp8E; DC3 7361oVCyjzEMDHnJ2SRe6S).
Limites: o corpo do cartão: herói (imagem, título, parallax e esvair), blocos (texto, média, factos, tempo, «Listen», perguntas sugeridas, ligações), ordem, rolagem, fundo por estilo, estados vazios. Fora: o fluxo do cartão (estados, cabeçalho, barra de secções, Mini, tablet → wall-panel.md WP-110..136), o guia no cartão (GuideCardStrip → WP-116/123..125), a pesquisa. Cartão no ecrã e glossário → card.md.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. Página: `design_review/dc1_detail_card.html` (prints `dc1/`).

## Decisões
- [x] DC-01 · Herói: a imagem enche o que o cartão mostra (meio ecrã = a altura do meio; ecrã inteiro = o ecrã todo); ao pé: sobretítulo · título · linha da categoria · uma só ação focal «Start the guide · N min» com o Azu, igual no Premium e no Playful (WP-134) · rec. · DC1 · card/hero.js, guide/hero-start.js
- [ ] DC-02 · Sem pílula «Listen» no herói: o áudio toca no bloco Audio Guide (secção Ouvir); o Unity tira o aspeto Audio Guide › Hero Chip e a palavra `hero_listen` (o Lab já a tirou; `_3.3` §8.3 D5); acaba a faixa escura vazia por baixo do «Listen» no meio ecrã · rec. · DC1 · card/blocks.js (KOPT.header sem listen)
- [x] DC-03 · Herói ao rolar: a imagem em parallax (0,45), as palavras sobem mais depressa e esvaem nos primeiros 60 % (Scroll depth = Words lift away, papel Parallax da tab App; parado com Reduzir movimento); com uma folha empilhada por cima o título não aparece (ST-86, ST-88) · rec. (mantido) · DC1 · card/hero.js heroDepth
- [ ] DC-04 · Ordem dos blocos: por família — Sobre → Histórias → Média → Ouvir → Jogar → Visitar; o Cabeçalho sempre primeiro; «See it as» logo a seguir ao herói (filtra o cartão todo); framework por omissão `block_order` = `by_family` (hoje `end_families_last`) · rec. · DC1 · card/sections.js
- [x] DC-05 · «Stories here» (as histórias que passam pelo lugar) entra na secção Histórias, depois do bloco História; sem bloco História, a prateleira é a secção Histórias, a seguir a Sobre · rec. · DC1 · story shelf (6.4)
- [x] DC-06 · «Up next» no fim de cada secção desligado por omissão (4.2 › Next Up = Off): a barra de secções e a rolagem já levam à seguinte (uma só maneira); a linha fica como opção · rec. · DC1 · D.card.secCfg.nextUp
- [ ] DC-07 · O bloco Guia («Meet … with the guide») não entra num cartão cujo herói já tem «Start the guide» (uma só entrada para o guia; 4.3 › The guide on a card) · rec. · DC1 · D.guide.block
- [ ] DC-08 · «Listen» = o bloco Audio Guide na secção Ouvir: leitor curto (capa com ▶, título, tempo, 1×) e capítulos em chips numa faixa horizontal (Chapters = Chips por omissão; List rows fica opção) · rec. · DC1 · D.card.blockDefs.audio_guide.o.chapters
- [ ] DC-09 · Perguntas sugeridas: faixa «Ask Azu» no fim da secção Sobre, até 3 chips do lugar (3.3.7 › Suggested questions) numa faixa horizontal com o Azu à esquerda; tocar abre o painel do guia com a pergunta (WP-135, AR-12); lugar sem perguntas = sem faixa; linhas novas em 4.3 › The guide on a card: «Suggested questions on the card» (Shown · Hidden) e «How many» (1-3, 3) · rec. · DC1 · novo (guide/ + card/)
- [x] DC-10 · Fundo por estilo: o cartão aberto usa o papel «Sheet glass» da tab App (Premium; valores ST-84/ST-86) e no Playful o papel sólido opaco; no Unity o `.poi-card__stack` deixa `card_glass.png` + `--ts-glass-ground` (claro 0,62) e lê o papel folha → acaba o cinzento do Playful a meio · rec. · DC1 · Unity PoiCard.uss
- [x] DC-11 · Blocos: cada bloco = sobretítulo do tipo (CA-08) + conteúdo; pré-visualização até metade da altura do ecrã inteiro; faixas só na horizontal (nada rola na vertical dentro do cartão); o bloco inteiro abre a sua página (`_3.3` §8.4) · rec. (mantido) · DC1 · card/blocks.js
- [x] DC-12 · Tempo no cartão: a linha de vida dentro dos Factos (built · lost · today; cada ponto leva a parede a esse ano); o bloco Linha do tempo só quando o lugar o tem · rec. (mantido) · DC1 · quick_facts.o.life
- [x] DC-13 · Estados vazios: secção sem blocos não aparece; a barra de secções só com ≥ 2 secções com conteúdo e ≥ `min_blocks`; lugar pobre (texto + 1 foto) = herói + Sobre + prateleira de histórias (se houver) + pé, sem barra · rec. · DC1 · card/sections.js barAfterHero
- [x] DC-14 · Fim do cartão = o pé «Learn more» (ligações do lugar, 3.3.6 › Learn more) + «Suggest a correction» · «Add something»; sai o «You have reached the end» (vinha do Next Up) · rec. · DC1 · feedback foot

### Comentários DC1 (09 dez) — o domínio passa a «Visitar um lugar»: cartão + Média + Guia no lugar
- [ ] DC-15 · «Listen» sai do herói e deixa de ser secção de 1.º nível; o áudio vai para dentro da Média (ver DC-17); capítulos em lista como hoje · Dev 09 dez (comentários DC1) · card/hero.js, card/blocks
- [ ] DC-16 · Secções do cartão: Guia · Sobre · Histórias · Média · Jogos · Visitar (sai Ouvir; «Play» = jogos; vídeos e áudios = Média) · Dev 09 dez (comentários DC1) · card, nav
- [ ] DC-17 · Média junta imagens, vídeos, áudios, antes/depois, galeria, 3D e 360; maqueta com opções de organização interessante e interativa (ex.: fotos e vídeos dentro do modelo 3D, tipo apresentação Prezi; ideias de outras apps) · Dev 09 dez (comentários DC1) · card/media
- [ ] DC-18 · Barra de navegação do cartão: Média escolhida e subida abre uma Sub-row compacta para cima da barra com os tipos de Média; «Games» pode ser separador da barra · Dev 09 dez (comentários DC1) · nav (NB), Sub-row (tab App 1.2.4)
- [ ] DC-19 · Painel CTA do guia logo depois do herói, o cartão mais atrativo: Azu + linha «toca para o guia te levar a conhecer <lugar>» (tocável), exemplos de perguntas, «ou pergunta e conversa», barra de escrita + micro · Dev 09 dez (comentários DC1) · guide, card
- [ ] DC-20 · Botão Guia na barra do cartão (ecrã inteiro), flutuante no meio ecrã, no Mini (tablet + Mini ou só Mini) também quando o tour não corre (= CTA); tocar a meio do cartão abre o painel do guia a flutuar a partir do botão, sem levar o cartão para o painel CTA (o visitante não perde o sítio) · Dev 09 dez (comentários DC1) · guide, nav, Mini
- [ ] DC-21 · O guia sabe onde o visitante está na app (secção, imagem à vista) e manda esse contexto ao agente; sugestões de perguntas orientadas a esse sítio (ver o que o Unity Guide já faz) · Dev 09 dez (comentários DC1) · guide/ask
- [ ] DC-22 · Ao longo da leitura o CTA do guia é oferecido de forma simples, clara e wow · Dev 09 dez (comentários DC1) · card, guide
- [ ] DC-23 · Confirmar no Unity a barra de navegação a deformar conforme a tab App · Dev 09 dez (comentários DC1) · NB (Unity)

- [ ] DC-24 · Média = opção A «Mosaico + tipos»: Galeria (fotos, vídeos, áudios num mosaico 1 grande + pequenas, «+N», «See all N»; filtros All · Photos · Videos · Audio só com ≥ 2 tipos) → Antes e agora → 3D → 360; ordem por omissão, o autor muda · rec. · DC2-M · media/gallery.js, GalleryBlockView
- [ ] DC-25 · Sub-row da Média: Média escolhida e subida (NB-06) salta para a secção e sobe por trás da barra a Sub-row compacta (1.2.4) com os tipos presentes (Gallery · Then & now · 3D · 360°, como no On tap); tocar salta e marca; a marca segue o bloco à vista; fecha com ⌄ (OT-104), ao sair da secção ou noutro separador; Reduzir movimento sem animação · rec. · DC2-M · card/controls.js, SubRowView
- [ ] DC-26 · Tab App 1.2.4 Sub-row: opção «Direction: Down · Up» (Up: linha do lado da barra, placa entra por trás) · rec. · DC2-M · components/nav.js, SubRowView
- [ ] DC-27 · Com a Sub-row aberta o pino Locate sai do canto e volta ao fechar · rec. · DC2-M · card/locate.js
- [ ] DC-28 · Um só visualizador de média em ecrã inteiro (imagem · vídeo · áudio), desliza para a seguinte, faixa de miniaturas com etiquetas; vídeo com legendas, pausa, tempo, som; 4.6 «Picture viewer» + «Video player» → «Media viewer» · rec. · DC2-M · media/gallery.js, MediaViewer
- [ ] DC-29 · Áudio na Galeria como linha larga (capa, «Audio · 3:11 · 3 chapters», ▶); o ▶ toca no cartão e o Mini segura-o; a linha abre o visualizador com capítulos em lista; o bloco Audio Guide passa a registo de áudio com capítulos · rec. · DC2-M · card/blocks.js
- [ ] DC-30 · 3D com a média dentro: pontos numerados (imagem + tipo, 44 pt) nas partes do modelo; tocar voa a câmara e abre painel pequeno; «Tour the model · N stops» percorre-os com o Azu a dizer a legenda (ideia Prezi); 4.3 › 3D Model ganha «Media inside» e «Tour»; Unity: spike de UI projetada · rec. · DC2-M · media/model-points.js
- [ ] DC-31 · Barra do cartão: «Play» → «Games» (ícone estrela, jogos); Listen sai de 4.2 · rec. · DC2-M · card/sections.js
- [ ] DC-32 · Lugar pobre: Sub-row só com ≥ 2 tipos; só fotos = mosaico sem filtros; uma foto = a do herói, sem secção Média (DC-13) · rec. · DC2-M
- [ ] DC-33 · Fora por omissão: B um bloco por tipo (cartão longo), C «história em média» (fica opção da Galeria «Open as: Viewer · Story»), D tudo dentro do 3D (só lugares com modelo) · rec. · DC2-M
- [ ] DC-34 · Dados: registos `Data/media/<home>.json` (kind picture|video|audio, file, caption, credit, length, chapters[], part) + lista ordenada `places/<id>.json › media[]`; 3D `points[] {part|at, media}`; Audio Guide e vídeo da história migram para registos · rec. · DC2-M
- [ ] DC-35 · Arquiteto (prints DC2-M): na Sub-row as palavras «Gallery» e «Then & now» tocam-se → espaço mínimo entre palavras; a palavra «Guide» do botão aceso corta-se no fundo da barra; o bloco 360 aparece vazio (cinzento) na maqueta → corrigir na maqueta integrada · Arq. 09 dez · DC2

- [ ] DC-40 · «Start the guide» sai do herói: a linha de cima do painel do guia é a entrada única da visita (▶ aceso + «Tap and I'll show you <lugar>» + minutos); a cabeça do painel sobe por cima do pé do herói e vê-se a meio ecrã; substitui a ação de DC-01 e WP-134 · rec. (🔔 mexe em decisões tomadas) · DC2-G · guide/place-panel.js
- [x] DC-41 · Painel do guia no cartão (depois do herói): superfície do painel do guia + estado novo da tab App «Panel › CTA (aceso)» (aro + halo AT-43); cabeça, «Try asking» (até 3), «…or ask me anything», campo + micro; estados a escrever (acima do teclado), a ouvir, resposta no painel com 3 seguimentos, visita a correr (⏸ + tira WP-123); substitui o bloco Guia (DC-07) · rec. · DC2-G
- [x] DC-42 · A faixa «Ask Azu» no fim de Sobre (DC-09) sai: as perguntas vivem no painel do guia e nas ofertas · rec. · DC2-G
- [ ] DC-43 · Botão Guia = 1.º item da barra do cartão, aceso (NB-18), sem deformar; abre o painel do guia a crescer do botão com o cartão parado (AR-11/14); com o painel do cartão à vista só foca o campo; substitui o ✦ flutuante da NB-07 no cartão · rec. · DC2-G
- [ ] DC-44 · Meio ecrã: a cara do Azu (CTA, 52 pt) flutua em baixo à esquerda, simétrica ao pino, só quando a cabeça do painel sai de vista; toque abre o painel por cima · rec. · DC2-G
- [ ] DC-45 · Mini (só Mini e tablet + Mini) sem visita: a cara do Azu acesa no lugar da cápsula (WP-20); toque abre o painel por cima do Mini com as perguntas do lugar e «Start the tour · N min»; com visita volta a cápsula · rec. · DC2-G
- [ ] DC-46 · Contexto ao agente `{screen, stop, place, section, block{id,kind,title}, media{id,kind,caption,year}, tour{on,step}, audience, lens, language}`; o painel mostra «You're looking at / You're reading …»; perguntas: bloco à vista → secção → lugar → 2 genéricas da app · rec. · DC2-G · agent/agent.js
- [x] DC-47 · Perguntas por bloco `places/<id>.json › card.blocks[i].asks[]` (Editor 3.3.6 «Questions about it»); do lugar `tour.asks[]` (3.3.7); genéricas `guide.json › ask.generic_asks` · rec. · DC2-G
- [x] DC-48 · Ofertas leves: bolha do botão Guia (pergunta-chip + «Not now») sobre o que está à vista, no gestor de ofertas e ritmo 7.4 (1.ª após 3 min, depois 4-8 min, máx. 3 por visita, 3 «Not now» param); nunca com o guia a falar, painel aberto ou duas vezes na mesma secção; some em 8 s · rec. · DC2-G
- [x] DC-49 · Lugar pobre: a mesma cabeça com os minutos da visita feita do cartão e as 2 perguntas genéricas · rec. · DC2-G
- [x] DC-50 · Editor: 4.3 › The guide on a card: «The guide's panel» (Over the hero's foot · After the hero · Hidden), «Its look» (lit · Ink), «Questions shown» (0-3), «Or ask field»; saem «Guide block» e as linhas da DC-09; 4.6 «The Guide button» + «on a Half card»; 4.1 «Mini › The guide's button with no tour»; 7.5 › App context ganha «onde no cartão» · rec. · DC2-G
- [ ] DC-51 · Arquiteto: na página única a barra é a mesma nas duas partes (Games com o ícone estrela da DC2-M; Guia da DC2-G), e a Média segue a DC2-M (mosaico), não o carrossel das maquetas DC2-G · Arq. 09 dez · DC2

- [ ] DC-52 · Barra: no item aceso com disco elevado a palavra fica na linha das outras, dentro da barra · rec. · DC2 (página BqKkzHZhJdzX746DvSdADD)
- [x] DC-53 · Sub-row: espaço mínimo de 12 px entre tipos; o disco escolhido não se corta · rec. · DC2

## Rejeitado / substituído
- [ ] DC-54 · «Start the guide» sai do herói e passa a ser a cabeça do painel do guia (uma só entrada); muda DC-01 / WP-134 · Dev 09 dez ✅ · DC2 🔔1 · card/hero.js, guide
- [ ] DC-55 · «Panel › CTA (aceso)» = estado geral da tab App (aro + halo dourados, AT-43), não só deste painel · Dev 09 dez ✅ · DC2 🔔2 · tab App
- [ ] DC-56 · Linha de botões de cima de qualquer painel (meio ecrã, flutuante, Mini…): bem junta por cima mas com margem de bom design, como no print 3 (painel inteiro) · Dev 09 dez · comentário DC2 #1/#3 · componentes de painel
- [ ] DC-57 · Um só «Botão Guia IA» em todo o lado (CTA e controlo): cara da mascote + selo em baixo com a ação ou o estado (▶ começar, ❚❚ pausa, ondas quando fala) + aro que mostra a duração do tour enquanto fala; o mesmo componente na cabeça do painel, na barra, a flutuar no meio ecrã e no Mini, só o tamanho muda; o painel deixa de ter o botão Play à parte · Dev 09 dez · comentários DC2 #2/#15 · elemento novo da tab App «Botão avatar» + Guia
- [ ] DC-58 · «…or ask me anything and we'll chat» passa a ser o texto por omissão dentro da barra de pesquisa normal (+ micro ao lado); uma só barra · Dev 09 dez · comentário DC2 #3 · barra de pesquisa da tab App
- [ ] DC-59 · Barra do cartão: composição aprovada; o aspeto vem todo da barra de navegação definida (Deformação, escolhido, NB) · Dev 09 dez ✅ · comentário DC2 #4 · TsNavBar
- [ ] DC-60 · Sub-row: a linha de cima continua como o rebordo de cima da Sub-row, para a separar do conteúdo · Dev 09 dez · comentário DC2 #6 · Sub-row
- [ ] DC-61 · Efeitos CTA do guia sempre dourados (AT-25), nunca azuis, para não se confundirem com Selecionado; rever todos os prints do guia · Dev 09 dez · comentário DC2 #6b · tab App
- [ ] DC-62 · Nenhuma imagem da mascote fixa no código: botões, caras e painéis leem a mascote escolhida no domínio Guia IA (mudar a mascote muda em todo o lado) · Dev 09 dez · comentário DC2 #16 · guide/mascot
- [ ] DC-63 · Média sai deste domínio para um domínio próprio «Média» (MD): estudo fundo (visualizador por tipo em vidro mais transparente que o normal, Timeline, 3D ↔ 360 por divisões, mapa na parede, grafo de fluxos) · Dev 09 dez · comentários DC2 #7-#10, geral · decisions/media.md
- [ ] DC-64 · Tab App 1.2.4 «Botão avatar» (novo; Unity `TsAvatarButton` a partir do `GuideCapsule`): cara da mascote escolhida + aro (tempo do tour) + selo (ação/estado); S 44 · M 52 · L 64; estados CTA · a falar · pausa · a ouvir · a pensar + Selecionado · rec. · DC2-R
- [x] DC-65 · Toque: na cabeça do painel o botão age (começar · pausa · retomar); noutros sítios sem tour abre o painel do guia a crescer do botão (DC-43/44/45); com tour pausa/retoma · rec. · DC2-R
- [x] DC-66 · Avatar Selecionado = acento por trás da mascote (AT-25); painel aberto = Selecionado; CTA+Selecionado = os dois · rec. · DC2-R
- [x] DC-67 · Uma só cabeça do painel do guia em todo o lado: avatar + linha + minutos; flutuante = M + ⌄ no recuo da linha de cima; «You're looking at» passa à 1.ª linha do corpo; sai «Or let me show you» · rec. · DC2-R
- [ ] DC-68 · Barra de perguntar = caixa de pesquisa da tab App, palavra `ask_bar_ph` (EN · PT) em 7.5; micro dentro, ↑ ao escrever; saem a linha solta e o micro grande · rec. · DC2-R
- [ ] DC-69 · 1.2.7 Painel › «Recuo da linha de cima» = alvos 48 pt a 0 do topo e `--ts-space-2` dos lados (discos a 6 / 14) em todos os painéis; o Mini fica centrado · rec. · DC2-R
- [ ] DC-70 · Sub-row subida: linha = rebordo de cima da placa (`--ts-chosen-border`), ⌄ no fim, placa 16 pt acima do botão Guia levantado · rec. · DC2-R
- [ ] DC-71 · Barra de navegação › Realce = CTA AT-25 (face normal + luz dourada) em toda a app; Lab `nav.css .ts-hi` hoje pintado com o acento (Unity `ts-navbar__hi-face`: ver o halo) · rec. · DC2-R
- [x] DC-72 · Assinatura do balão de oferta em tinta com ✦ dourada; botão de texto ganha tipo CTA com a mesma luz · rec. · DC2-R
- [ ] DC-73 · `MascotProfile` = o leitor único no Unity (id, nome, imagem, modelo; por público; o visitante pode mudar); o `url()` sai de `Mascot.uss`; teste guarda; Lab nome via `mascotName()` · rec. · DC2-R
- [x] DC-74 · (Dev 09 dez ✅ mover painel do guia + ação para o Guia) Estrutura: `ActionDef.Opens` (chave do painel); `OverlayDef` + apresentação por formato + estado CTA; o painel do guia e a ação `"menu"` passam do AppShell para `GuideRegistrations`; item fixo no `CardNavModel` (Guia na barra) · por confirmar (limpeza entre domínios) · DC2-R
- [x] DC-75 · Botão avatar: o brilho CTA dourado fica também quando Selecionado e a falar · Dev 09 dez · comentário DC2-R · tab App
- [x] DC-76 · Selo do Botão avatar = o que o toque faz (▶ começar/retomar, ❚❚ pausar); a voz vê-se no aro/cara a mexer com o nível da voz, não no selo · rec. (Dev 09 dez pergunta «qual a melhor forma») · DC2-R · tab App
- [x] DC-77 · Sem cartão «o que está a dizer»: depois de uma pergunta a conversa fica no chat (painel do guia) por omissão; se o guia quer mostrar um bloco ou foto, passa sozinho ao Mini do guia e navega no cartão (visita improvisada); colapsar o chat = Mini, abrir = volta ao chat · Dev 09 dez (proposta, a maquetar) · DC2-R · guide
- [x] DC-78 · Micro: sem painel «Listening»; o micro cresce e pulsa, o painel do guia escurece com um véu «a ouvir» + tempo; (a) tocar = gravação com linha ▶ ouvir · forma de onda · tempo e linha 🗑 · ❚❚/retomar · enviar; (b) premir e segurar = grava, largar envia, arrastar para o lado cancela, para cima tranca (→ a); pesquisar os melhores (WhatsApp, Telegram, ChatGPT voz) · Dev 09 dez · DC2-R · guide, tab App
- [x] DC-79 · Meio ecrã: tira por completo a barra opaca do cartão; só o Botão Guia CTA a flutuar em baixo à esquerda · Dev 09 dez · DC2-R · card
- [x] DC-80 · Sai o pino GPS verde do cartão: com o cartão a meio, o marcador do lugar escolhido fica sempre num «world container» implícito; com câmara à vista avalia-se o marcador; fora do ecrã = brilho na borda + seta a piscar na direção (AT-24), sempre, não só quando o On tap ou o tablet rebentam · Dev 09 dez · DC2-R · world container (confirmar o que existe)
- [x] DC-81 · Barra de perguntar com várias linhas: Enter = nova linha, enviar só no ↑ (a app escolhe a tecla: multilinha + tecla «return»; Unity TextField multiline) · rec. (Dev 09 dez pergunta) · DC2-R · tab App
- [x] DC-82 · A Sub-row do print r11 passa a ser o desenho por omissão da Sub-row na tab App; o ⌄ mais pequeno, suave e meio transparente, pousado sobre a linha azul sem a cortar · Dev 09 dez · DC2-R · tab App, navbar
- [x] DC-83 · Botão avatar: luz CTA em todos os estados; selo = o que o toque faz (▶ / ❚❚ / ■); a voz na largura do aro + escala da cara (3→6 pt, ≤ 6 %); Reduzir movimento parado · rec. · DC2-S
- [x] DC-84 · Micro: modo tocar (véu + ● tempo/onda + 🗑 · ❚❚/● · ↑) e modo segurar (largar envia, ‹ cancela, ⌃ tranca no modo tocar); elemento novo da tab App «Voice recorder»; vermelho de gravação `#c22f35` · rec. · DC2-S
- [x] DC-85 · Uma ação «mostrar» colapsa o painel no Mini do guia; o cartão rola até ao bloco e realça o ponto; ⌃ reabre o chat; as linhas «Showed you…» ficam no chat; o Mini fica depois de ele calar · rec. · DC2-S
- [x] DC-86 · Ferramentas do agente = ações do registo; novas `show_block` / `show_media` (Card); `GuideShowRule` + `GuideThread` (Guide) · rec. · DC2-S
- [x] DC-87 · «Ecrã» para guiar = a zona da câmara por cima do cartão; marcador escondido pelo cartão a meio conta como fora (seta para baixo) · rec. · DC2-S
- [x] DC-88 · Sai o pino Locate; o lugar escolhido a meio ecrã é cliente implícito do world container (`EdgeGuideRule`); dono = world container · por confirmar (entre domínios) · DC2-S
- [x] DC-89 · ⌄ da Sub-row 26 pt, 45 % transparente, centrado na linha do rebordo; por omissão na tab App · rec. · DC2-S
- [x] DC-90 · Barra de perguntar 1 a 3 linhas, Enter = nova linha, só ↑ envia (Lab textarea + `enterkeyhint`; Unity TextField multiline + TouchScreenKeyboard multiline) · rec. · DC2-S
- [x] DC-91 · DC2-S aprovada no todo («parece tudo bem»), DC-75..90 incluídos · aprovado 2026-12-09 · DC2-S
- [x] DC-92 · Gravador de voz sem vermelhos: gravar = dourado CTA (ponto, onda, ❚❚, micro a pulsar; tempo em tinta); vermelho só no lixo e em «Let go to cancel» · pedido dele, rec. dourado · DC2-S
- [x] DC-93 · Ícone «Enviar» global = avião de papel (tipo Telegram), um só ícone na tab App (Icons) para tudo o que se envia ao agente ou à pesquisa: barra de perguntar, gravador, pesquisa · pedido dele · DC2-S
- [x] DC-94 · Sub-row da DC2-S (r11) aprovada como está; guardar o print `dc2s_guia/` p/ atualizar a Sub-row da tab App; o ⌄ passa para a direita, no canto de cima da linha, com a mesma suavidade e transparência (substitui o «centrado» do DC-89) · aprovado · DC2-S
- [x] DC-95 · Token da tab App «Gold ink» (dourado 62 % + tinta) para marcas finas sobre painel claro (onda, aro do ponto de gravação); o brilho CTA fica dourado puro · rec. · DC3
- [x] DC-96 · Linha de cima do cartão (✕ · ecrã|parede · ⌄): faixa de proteção do topo do painel até logo à base dos botões, sem margem extra; de ~50 % opaca em cima a 0 % em baixo; o agente afina para a mais leve e minimalista (a do r02 está de mais: topo todo opaco e desce muito abaixo dos botões) · pedido dele · DC3
- [x] DC-97 · Barra de navegação: o agente não a refaz; a do Lab (já formatada) é melhor do que a maqueta e é a referência · pedido dele · DC3
- [x] DC-98 · Neste domínio não se trabalha Média, Jogos nem Visitar/«Learn more»: só os botões na barra; o resto revê-se nos domínios próprios · pedido dele · DC3
- [x] DC-99 · Gravador sobre o véu escuro «Listening»: as placas claras ganham vidro, volume e brilho (Panel glass + luz, não branco chapado) · pedido dele · DC3
- [x] DC-100 · Barra de perguntar no painel do guia: fundo branco ou quase, para se destacar do bege do painel, com volume e brilho (ou ar de cavado); o agente escolhe a melhor · pedido dele · DC3
- [x] DC-101 · «Gold ink» só nos estilos claros; no escuro as marcas finas usam o dourado puro (9,6:1 Premium, 8,4:1 Playful) · rec. · DC3b
- [x] DC-102 · Barra de perguntar levantada e com brilho (DC-100 a) só na Premium; a Playful mantém o seu campo de contorno grosso · rec. · DC3b
- [x] DC-103 · Ecrã inteiro: a linha de cima fica por baixo da zona segura, com a margem de todos os painéis (DC-56) · rec. · DC3b
- [x] DC-104 · Quando a frase da barra não cabe (Playful), mostrar a curta «Ask me anything», nunca cortada a meio · rec. · DC3b
- [x] DC-105 · Doc final DC3 aprovado («podes avançar com a implementação», Dev 09 dez): todas as recomendações do doc, DC-96..104, as 20 «rec.» antigas e as limpezas entre domínios DC-74/DC-88 → plano `U-DC_visitar_um_lugar_plano.md` U-DC4..11 · aprovado · chat
- [x] DC-106 · «Gold ink»: Premium claro rgb(158,119,47), Playful claro rgb(160,120,69); escuros = `--ts-wall-mark` · aplicado U-DC5 84c3db6
- [x] DC-107 · A imagem da mascote só numa classe do catálogo USS (`Mascots.uss`, `.ts-mascot--<id>`) posta pelo `MascotProfile.Dress`; o guarda só aceita esses dois ficheiros · aplicado U-DC5
- [ ] DC-108 · Nível da voz por agora = envelope de padrão (`GuideVoiceWave.Level`); depois o RMS do clip a tocar no `GuideCapsule` (o `TsAvatarButton.Level` já recebe 0..1) · rec. · U-DC5
- [x] DC-109 · Overlays: Sheet por omissão; Settings = Page; painel do guia = Floating e aceso (Cta) · aplicado U-DC4
- [x] DC-110 · Até à linha 7.1.1 Character, todos os públicos veem a 1.ª mascote do catálogo (sem campo novo: o guide.schema não aceita extras) · aplicado U-DC5
- [x] DC-111 · `TsHalo.Sparks`: uma peça que é uma cara (o Botão avatar) desliga os traços dourados da Playful · aplicado U-DC5
- [x] DC-112 · Véu do gravador: .98 no Unity para dar os 94 % do Lab (mistura linear) · aplicado U-DC6
- [x] DC-113 · `--ts-field-raised` Premium escuro: .07 no Unity (o .22 do Lab fica cinzento na mistura linear) · aplicado U-DC6
- [x] DC-114 · Gravador trancado: «Locked: let go» até o dedo sair, depois passa ao modo de toque · aplicado U-DC6
- [x] DC-115 · Em pausa a gravação inteira fica em tinta; ao ouvir, a parte já tocada pinta-se a dourado · aplicado U-DC6
- [x] DC-116 · «Lines» (1-3 linhas da barra) é uma linha só de leitura no Editor · aplicado U-DC6
- [x] DC-117 · Barras da onda: as que couberem (uma por 0,2 do alvo de toque) · aplicado U-DC6
- [ ] DC-119 · O guarda UiKit dá ao `TsAvatarButton.cs` uma tolerância de 1 (a escala da cara vem da voz em cada frame, como o `UiEffectDriver`) · rec. · U-DC7
- [ ] DC-120 · Apagar `card_glass.png` (+ .meta): nada o usa desde o DC-10 · rec. · próxima limpeza
- [ ] DC-121 · Tolerância do `CardTokens.uss` desce de 97 para 94 · rec. · U-DC7
- [ ] DC-122 · 3 testes da etiqueta do Locate ficam ignorados (Locate desligado por omissão); saem com o Locate no U-DC11 · rec.
- [ ] DC-123 · Teste de janela real da linha «Bar Actions» no U-DC8 · rec.
- [ ] DC-124 · `CardGalleryTests` muito lentos (~27 min) → próxima revisão de testes · rec.
- [ ] DC-125 · Com o painel do guia a seguir, o herói tem a altura do Half (não o ecrã inteiro), para a cabeça espreitar como no r01/i01; painel sobe 96 px sobre o pé do herói · rec. · aplicado U-DC8
- [ ] DC-126 · Opção `half_button` «header» (botão Guia no cabeçalho) fica fora: sem ID que a peça · rec.
- [ ] DC-127 · Lugar pobre (sem visita): a cabeça diz «Tap and I'll show you …» sem visita para mostrar; hoje o toque põe no campo · rec.: frase própria até haver visita feita do cartão · U-DC9

## Conflitos / por confirmar
- [ ] DC-118 · 🔔 Ecrã inteiro com secção escolhida: o Unity mostra dois discos levantados lado a lado (Guia + secção); o Lab (b01) marca a secção com um disco dentro da barra · rec.: com o item Guia na barra, o disco dentro da barra · U-DC7
- [ ] DC-C3 · A faixa do pé do cartão sobe até ao pino Locate e deixa ~80 px vazios por cima da barra (I6 / WP) · rec.: pino ao lado da barra ou faixa só atrás da barra · DC2
- [ ] DC-C1 · Fora do domínio (registado, não corrigido aqui): os marcadores da parede veem-se através da folha no ecrã inteiro (fantasma «The Ribeira Palace» + coroa) → world container / WP-138 · rec. · DC1 · —
- [ ] DC-C2 · Fora do domínio: no Playful a face à mão de alguns botões e linhas tapa as palavras («Suggest a correction», «Up next») → estilos / L-DC4 · rec. · DC1 · components/frames.js
