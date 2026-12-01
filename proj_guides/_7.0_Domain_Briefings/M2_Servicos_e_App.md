# M2 · Serviços e a app à volta da parede (briefing do domínio)

Para validares no Lab antes de o builder do Unity começar (`_6.0` §4, «The developer's domain briefing»). Escrito a 2026-12-01,
com o Lab construído e visto nesse dia. Os nomes entre aspas são o que aparece no ecrã do Lab (em inglês). Os números são os nós
do Editor.

**Como abrir o Lab:** na pasta `lab_src`, `python build.py` e `python tools/serve.py`; depois abre
http://localhost:8642/lab_src/tilestories-lab.html. O telemóvel fica à esquerda, o Editor à direita. Por cima das abas do Editor
está a **barra de âmbito** (STYLE, MODE, LANGUAGE, AUDIENCE, DEPTH). Por baixo do telemóvel está a **barra de pré-visualização**,
com a etiqueta vermelha EDITOR. As cenas do **Ask Azu** estão em: aba **Guide** › **7.5 Ask the mascot** › «The engine» ›
«Test console». Escolhes a cena na lista e carregas em «Set up and ask». Por baixo aparece ✓ ou ✗.

**Atualizado a 2026-12-01 (tarde), depois das tuas respostas:** o offline entrou no M2, o consentimento ficou como primeiro passo mas
curto, o Calm ficou do autor, as palavras do On tap ganharam a sua caixa Aa, e as linhas M2 do índice sem desenho receberam o seu
desenho mínimo. A página de validação, com um print por funcionalidade: `M2_page/index.html` (os prints também em `M2_prints/`).
Na barra de pré-visualização há dois botões novos: **Network** (deste computador, dados móveis, lenta, sem rede) e **AR / No AR**.

---

## 1. O que vamos implementar no Unity neste bloco

- O **perfil do visitante**: quem explora, a profundidade, o estilo, claro ou escuro, a língua, o tamanho do texto e o movimento. Cada valor que muda com estas escolhas fica numa «célula» própria, e a barra de âmbito do Editor escreve sempre na célula certa.
- As **palavras e as línguas** (EN e PT): a língua do telemóvel, o recurso, as palavras da interface no Localization do Unity e as palavras do conteúdo nas células.
- Os **ecrãs à volta da parede**: o arranque, as primeiras páginas, «Who's exploring?», as Definições (Settings), «You» e «Help and about» com os créditos.
- O **consentimento**, as **métricas** anónimas e os **relatórios de erros**, três canais separados, como pede o §4 do plano.
- A **acessibilidade**: o tamanho do texto, o Reduce Motion e o Calm (o nível de movimento do autor).
- Os **registos de media** (crédito, licença, etiqueta, estado de revisão) e a regra de quais efeitos tocam sob Calm e Reduce Motion.
- As **regras de offline**. O Lab ainda quase não as desenhou (ver a funcionalidade 13 e a pergunta 2).
- A base já existe: o kit `_6.8_M2_Services_Kit` tem 22 regras em C# puro e 98 testes, todos a passar fora do Unity. O M2 junta-lhes os serviços que correm, as vistas e as linhas do Editor.

---

## 2. As funcionalidades, uma a uma

### 2.1 A barra de âmbito e o perfil
- **O que o visitante vê:** nada diretamente. É a ferramenta do autor. Quando escolhes Playful · Dark · PT · Fun · Deep, o telemóvel passa a mostrar exatamente o que esse visitante veria, e cada edição fica guardada só nessa combinação.
- **Como ver no Lab:** na barra de âmbito, carrega em **Playful**, depois **Dark**, depois **PT**, depois **Fun**, depois **Deep**. O telemóvel muda a cada clique. O botão **«⚠ 128 empty»** abre a lista das células vazias, e cada linha leva à sua linha do Editor.
- **Onde se configura no Editor:**
  - **0.2 The scope bar**: Style, Mode, Language, Audience, Depth, «⚠ n empty», «Filling an empty field», «A pick in the phone's Settings», «The other language under a word», Text size e Reduce motion (estes dois só pré-visualizam);
  - **1.1 Profiles** › «The visitor's defaults»: Style · Mode (referência a 1.2), Language, Audience, Depth.
- **Estado no Lab: OK.** Uma escolha nas Definições do telemóvel também move a barra, como decidido («Moves the bar»).

### 2.2 Estilo (Premium · Playful) e modo (claro · escuro)
- **O que o visitante vê:** dois looks, cada um em claro e escuro. Escolhe-se na página «Make the visit yours» do arranque e em Settings › «Look and reading» › «Style» e «Light or dark».
- **Como ver no Lab:** carrega em **You** (barra de baixo do telemóvel) › **Settings** › **Playful**. Os cantos, os contornos e os títulos mudam logo. Depois carrega em **Dark**.
- **Onde se configura no Editor:**
  - **1.2 Design system** › «Theme and mode»: «Style a visitor starts on», «Mode a visitor starts on», «Accent»;
  - **1.2** › «Depth and motion»: os valores de desenho, um por estilo e modo (Roundness, Block cards, Density, Control edges, Shadows, Glass…).
- **Estado no Lab: OK.** O estilo só muda o desenho e nunca o conteúdo, como decidido.

### 2.3 Quem explora: Expert · Fun
- **O que o visitante vê:** no primeiro cartão aparece o ecrã inteiro **«Who's exploring?»**, com Expert, Fun e Skip. Fun traz textos mais curtos, jogos e um guia mais brincalhão. Muda-se depois em Settings › «Your visit».
- **Como ver no Lab:** na barra de pré-visualização, carrega em **▸ Start the app** e avança até à parede. Depois toca num lugar para abrir o cartão: aparece «Who's exploring?». Também podes usar a cena do Ask Azu **gd5_fun** («Guidance · the Fun audience…»), que dá ✓.
- **Onde se configura no Editor:**
  - **1.1 Profiles** › «The audiences» (Expert, Fun: o nome, «Shown as» e a idade) e «The visitor's defaults» › Audience;
  - **1.3 Screens** › «Onboarding» › «Who's exploring · Where to ask» (At the app's start · On the first card · Never).
- **Estado no Lab: OK.**

### 2.4 Profundidade: Quick · Normal · Deep
- **O que o visitante vê:** quanto de cada lugar é contado (Quick: o melhor de cada sítio; Deep: tudo). Por defeito, a pergunta é feita no painel do primeiro percurso. Muda-se em Settings › «Your visit» › «How long do you have?», com os minutos por baixo.
- **Como ver no Lab:** You › Settings › **Deep**: a linha de baixo passa a «About 8 min». Para ver a pergunta logo no arranque, põe 1.3 › Onboarding › «How long · Where to ask» em **At the start** e carrega em ▸ Start the app. Ao escolheres Deep, o Azu diz a sua frase.
- **Onde se configura no Editor:**
  - **1.1 Profiles** › «Depth»: «Shown as», «Tells» (só leitura), «Places», «Prepared beyond · levels», «Prepared beyond · importance»;
  - **1.3** › «Onboarding» › «How long · Where to ask».
- **Estado no Lab: OK, mas as palavras estão misturadas.** A linha de 1.1 ainda diz «the visit lengths» e «classic». A experiência de 1.7 chama-se «The visit length». É a lacuna que a folha de decisão 1 já apontava (correção proposta A).

### 2.5 Línguas e palavras
- **O que o visitante vê:** a app abre na língua do telemóvel. Se essa língua não existir, usa a mesma língua de outra região, e depois a língua de recurso. O visitante muda a língua em Settings › «Language» (Phone · English · Português (Portugal)) ou no botão EN/PT da página «Olá!».
- **Como ver no Lab:**
  - na barra de âmbito, carrega em **PT**: o cartão e o guia passam a português;
  - na barra de pré-visualização, carrega duas vezes em **«Phone: this computer's»** até dizer **pt-PT**: com Settings › Language em «Phone», a app abre em PT;
  - a cena **gd13_pt** dá ✓.
- **Onde se configura no Editor:**
  - **8.1 Languages** › «The languages»: «Fallback language», «Visitor may change it», «Opens in», «Same language, another region», e «Ready for visitors» (só leitura);
  - **8.3 Texts check**: todas as palavras, com «Lives in» e «Go to»;
  - cada palavra edita-se na sua linha, na caixa «Aa», na língua da barra de âmbito.
- **Estado no Lab: OK.**

### 2.6 O primeiro arranque: Start e as primeiras páginas
- **O que o visitante vê:**
  - **Start** («TileStories · The city before the earthquake…», com «Start»);
  - **«Olá!»** com o Azu e o botão EN/PT;
  - **«Make the visit yours»**, com o look e três atalhos (claro/escuro, língua, tamanho do texto);
  - **«Let me see the tiles»**, com «Allow the camera»;
  - e depois a parede.
  
  Num arranque seguinte só aparece «Welcome back», sem as páginas.
- **Como ver no Lab:** barra de pré-visualização › **▸ Start the app** (uma primeira vez) e **Later launch** (uma vez seguinte). As cenas **gd8_first** e **gd8_later** dão ✓.
- **Onde se configura no Editor:**
  - **1.3 Screens** › «Start»: «Show Start», «A later launch holds», «Loading lines»;
  - **1.3** › «Onboarding»: «Ask the style», «How long · Where to ask», «Interests · Where to ask», «Quick icons», «Layout»;
  - **1.3** › «First pages»: cada página com as suas palavras.
- **Estado no Lab: OK.** O aspeto está limpo e calmo. A página do look deixa muito espaço vazio em baixo, mas isso é polimento.

### 2.7 Settings e You
- **O que o visitante vê:** «You» mostra os números da visita, «My list» e a entrada para Settings. **Settings** tem sete áreas:
  - «Your visit»: quem explora, a profundidade, os temas preferidos, «Exploring together?» e a app de mapas;
  - «Look and reading»: estilo, claro ou escuro, tamanho do texto, língua;
  - «On the wall»: o mini-mapa, os nomes, as setas, a vida nos azulejos;
  - «Sound and motion»: sons, vibração, **Sound of the place** (novo), Reduce motion com a sua linha (novo);
  - **«Downloads»** (novo): o pack da visita, o tamanho e o estado (2.16);
  - «The guide»: voz, velocidade, legendas, música, dicas;
  - «Help and about»: ver as boas-vindas de novo, **Privacy** (agora abre a folha da privacidade, 2.8) e «About» com os créditos.
- **Como ver no Lab:** com o cartão fechado, carrega em **You** › **Settings** e percorre as áreas.
- **Onde se configura no Editor:**
  - **1.3 Screens** › «Settings and You» › «Settings shows»: só leitura, cada escolha com o seu «Edit in…»;
  - «Audience in Settings», «The settings panel», «You», e as linhas novas «Downloads in Settings» e «Sound of the place in Settings».
- **Estado no Lab: OK.** «Sounds» cala tudo menos o guia; «Sound of the place» cala só os ambientes de época (pergunta 6).

### 2.8 Consentimento e métricas
- **O que o visitante vê:** logo a seguir a Start, como **primeiro passo** por cima do «Olá!» (a tua resposta de 2026-12-01), um painel
  curto: «Before you start · Help us make this visit better?», quatro linhas e três botões:
  - «With your yes, we count what you open and finish, and get a crash report if the app breaks.»
  - «No name, nothing you type or say, no photos.»
  - «Questions you ask Azu go to an AI service to be answered.»
  - «Everything works either way.»
  - «Yes, count it», «No thanks» e **«More»**, que abre a folha **«Your privacy»**: os detalhes, para onde vão os dados, «The camera
    picture never leaves your phone», e o sim como interruptor («Help improve the visit»), que o visitante muda quando quiser. A mesma
    folha abre em Settings › Help and about › Privacy. Em EN e PT (o PT no registo formal das outras palavras da app).
- **Como ver no Lab:** ▸ Start the app › **Start** › **More** › Close › **Yes, count it**; depois You › Settings › **Privacy** e desliga o
  interruptor. 1.7 › «The live log» mostra os eventos. A cena **fb_study** dá ✓.
- **Onde se configura no Editor:** **1.7 Feedback**: «Automatic metrics» (a ajuda descreve o passo), as palavras na caixa Aa
  (fb_consent_l1 a l4, fb_consent_more, fb_privacy_*), as experiências, «Study mode», «SUS», «UEQ-S», «The live log» (só no Lab).
- **Estado no Lab: feito.** As correções B e a pergunta 3 (opção a) estão aplicadas.

### 2.9 Erros, registos e opiniões: três canais separados
São três coisas diferentes e não se misturam:
- **Relatórios de erros** (técnico): quando a app falha ou dá um erro, o que aconteceu e onde, para nós corrigirmos.
  - **Por agora:** um ficheiro no tablet, mais o `adb logcat` com a etiqueta **TileStories**: `adb logcat -s TileStories` mostra só as nossas linhas.
  - O serviço final é escolhido **no M2, antes de janeiro** (pergunta 1).
  - Fica coberto pelo mesmo consentimento das métricas. Uma versão de desenvolvimento no teu próprio aparelho reporta sempre.
- **Métricas de uso** (anónimas): o que foi aberto, acabado, quanto tempo. Usam um só formato de evento e só depois do Sim.
- **Opiniões do visitante:**
  - a correção no pé do cartão;
  - as cinco estrelas no fim;
  - no modo de estudo, o SUS e o UEQ-S;
  - os questionários do piloto são copiados à mão, como já decidido.
- **A disciplina dos registos, feita no M2:**
  - uma etiqueta única para as nossas linhas;
  - nas versões para o aparelho, só os resumos de uma linha, os avisos e os erros;
  - os detalhes de cada domínio ficam atrás de um interruptor, desligado por defeito, que se liga no painel de desenvolvimento do aparelho;
  - os cerca de 120 `Debug.Log` soltos vão diminuindo, bloco a bloco.
- **Sem rede (novo):** cada envio espera no telemóvel e segue quando a rede volta; o registo mostra «waiting for the network», e
  1.7 tem a linha «Without a network».
- **Como ver no Lab:**
  - métricas: 1.7 › «The live log», depois do «Yes, count it»;
  - opiniões: as cenas **fb_study** e **fb_correct**;
  - erros: **não existem no Lab**, porque são só do Unity.
- **Onde se configura no Editor:** 1.7 Feedback, nas linhas acima. Para os erros não há linha, só o interruptor da build (decisão 3 do kit).
- **Estado no Lab:** métricas **OK**, opiniões **OK**, erros **em falta, de propósito** (só no Unity).

### 2.10 Tamanho do texto
- **O que o visitante vê:** «Text size» com Phone · S · M · L · XL. «Phone» segue o tamanho do sistema do aparelho (decisão 5 do kit: o tamanho do aparelho é arredondado ao passo mais próximo).
- **Como ver no Lab:** You › Settings › **XL**. Os títulos das áreas passam de 21 para 28,6 px. Também há o atalho «M» na página «Make the visit yours» e o **Text size** na barra de âmbito (só pré-visualiza).
- **Onde se configura no Editor:** nada a configurar: está sempre disponível, porque a acessibilidade nunca se esconde. Os tamanhos de cada passo são os tokens de 1.2 › «The theme's tokens» (linha de desenvolvimento).
- **Estado no Lab: OK.**

### 2.11 Reduce Motion e Calm
- **O que o visitante vê:**
  - **Reduce motion** em Settings › «Sound and motion» (Phone · On), com a linha nova: «Phone follows your phone's own setting. On:
    things fade instead of moving.» Por defeito segue a definição de acessibilidade do próprio telemóvel;
  - **Calm** é só do autor (a tua resposta de 2026-12-01): os loops que o visitante não pediu ficam parados.
- **Como ver no Lab:** You › Settings › Reduce motion › **On**; ou «Phone motion: this computer's» até «Reduce Motion»; a cena
  **wl_calm** dá ✓.
- **Onde se configura no Editor:** **1.2** › «Depth and motion» › «Motion level» (a ajuda diz agora que é do autor, que o visitante nunca
  o escolhe e que o Reduce motion do visitante só acrescenta quietude) e «Under Reduce Motion, a transition». **1.5** › «What plays at once».
- **Estado no Lab: feito.**

### 2.12 Imagens: crédito, licença e etiqueta
- **O que o visitante vê:** a etiqueta «Reconstruction» nas imagens reconstruídas, e a etiqueta de IA quando é o caso. Em Settings › Help and about › **About** está a página «Credits», com os autores, as vozes, os sons e a música.
- **Como ver no Lab:** You › Settings › **About**.
- **Onde se configura no Editor:** **5.1 All media** › «Each record» (fonte, licença, «Credit» em cada língua, legenda, **Alt text** (novo), estado de revisão), «Review queue».
- **Estado no Lab: OK.** Algumas linhas dos créditos são só um nome solto («Anonymous», «TileStories»). Pela tua resposta de 2026-12-01, um crédito em falta é um aviso e nunca bloqueia.

### 2.13 Offline e rede lenta (novo)
- **O que o visitante vê:**
  - o que vem no telemóvel funciona igual: a parede, os cartões e as suas imagens, os percursos com as vozes gravadas, os jogos, o
    álbum, My list, Settings;
  - quando a rede cai, uma faixa curta por cima da parede: «You're offline · Everything on your phone still works. What you send goes
    later.» com OK; o OK dobra-a numa marca «Offline» por baixo da pesquisa, e a marca volta a abri-la. Com um cartão aberto, aparece o
    estado offline do cartão (4.6, Banner ou Mascot);
  - o **Ask** responde com a leitura offline, e o Azu diz porquê: «I'm offline right now, so here's what I know from the wall: …»
    (no cartão e na parede);
  - uma **voz ao vivo** passa para a voz do telemóvel; as **mensagens e os eventos** esperam; um **Learn more** diz «This link opens
    when you're back online.»;
  - **rede lenta:** o que é ao vivo espera 6 s e depois segue o caminho offline, com «The network is slow, so here's what I know…»;
  - quando a rede volta: «Back online · What waited has been sent.»
- **Como ver no Lab:** barra de pré-visualização › **Network**: um clique dados móveis, dois lenta, três sem rede; OK; a marca; mais um
  clique: a rede volta.
- **Onde se configura no Editor:** **1.5 Policy › Without a network**: «Tell the visitor» (Banner, then a mark · A mark only), «A slow
  network waits» (3 a 15 s), a regra de cada funcionalidade (só leitura), as referências a 7.5 (as respostas offline), 4.6 (o aspeto do
  cartão) e 1.7 (o que espera), e as palavras (Aa).
- **Unity:** NetworkService (`Application.internetReachability`, um pedido lento é um `UnityWebRequest` passado do tempo), OfflineRule
  (C# puro: uma funcionalidade e a rede → a sua forma), a faixa na camada das mensagens, a fila no FeedbackOutbox.
- **Estado no Lab: feito** (pergunta 2 do briefing, opção a; correção D).

### 2.14 Telemóvel sem RA: a parede plana (novo, ideia tua de 2026-12-01)
- **O que o visitante vê:** num telemóvel sem RA, a parede é a cópia plana dos azulejos, movida e ampliada com o dedo, com os mesmos
  marcadores, cartões, percursos e histórias; uma marca diz «Flat wall · drag to look around». Não aparece «Point your phone at the tiles».
- **As partes que partilha com o offline:** o conteúdo no telemóvel (Essential e Full), os cartões, o percurso como filme (a «rest
  view»), o Ask offline. «No camera» (já existia) abre o Explore; «No AR» abre a parede plana, ou o Explore se o autor o escolher.
- **Como ver no Lab:** barra de pré-visualização › **AR** (passa a «No AR»); outro clique volta.
- **Onde se configura no Editor:** **1.3 › Main AR screen › A phone without AR** (The flat wall · Explore).
- **Unity:** `ARSession.state` Unsupported abre a vista plana do Panorama Dev Wall do M1. **Estado:** feito no Lab (pergunta 5).

### 2.15 Sons da interface, Cues e a mistura (novo)
- **O que o visitante vê:** uma vibração e, com os sons ligados, um som curto em cada momento (abrir o cartão, uma resposta certa, um
  carimbo…). Enquanto o guia fala, os sons da interface ficam a metade.
- **Onde se configura no Editor:** **1.4 Sound and haptics**: os canais; **UI sounds** (8 sons com nome, cada um com o seu volume e
  Try); **Cues** (11 momentos, em acordeão: vibração, som, «Played by», Try; a tabela antiga saiu); **The audio mix** («Under the voice»
  em 7.1, «UI sounds while the guide speaks» Quieter · As usual, «When another sound starts» em 1.5). **4.1 Card › Sound**: a Cue de cada
  evento do cartão.
- **Como ver no Lab:** 1.4 › Cues › A right answer › Try; 4.1 › Sound › «The card opens».
- **Unity:** SoundSettings (sounds, cues, mix), CueRule, um grupo «UI» no AudioMixer. **Estado:** feito.

### 2.16 Packs, transferências e a regra do Wi-Fi (novo)
- **O que o visitante vê:** uma vez, depois do consentimento e com Wi-Fi, uma faixa «Take the visit with you? · Download it now (103 MB)
  and it works even without a network.» com Download e Not now (nunca um segundo modal). Settings › **Downloads**: «The visit · 103 MB»
  e o estado (Download, Waiting for Wi-Fi, Downloading…, On your phone, Remove).
- **Onde se configura no Editor:** **1.5 › Packs and downloads**: orçamento do Essential e do pack da visita (o medidor de 5.5 avisa
  quando passa, nunca bloqueia), «The visit pack downloads» (On Wi-Fi only · On any network), «Showcase streams». **5.5 › Offered before
  the visit**: «Offer the visit pack» (On Wi-Fi, once · Never), «What it holds», as palavras.
- **Como ver no Lab:** ▸ Start the app › Start › No thanks: a oferta. Network em dados móveis › Settings › Downloads › Download:
  «Waiting for Wi-Fi»; volta a rede: «On your phone».
- **Unity:** grupos do Addressables por nível (Essential local, Full descarregado, Showcase em streaming), PackBudgetRule, WifiRule,
  DownloadsView. **Estado:** feito.

### 2.17 Pronto para visitantes: alt text e legendas (novo)
- **O que o visitante vê:** um leitor de ecrã lê o texto alternativo de cada imagem (o Media frame tem `role="img"` com o alt text).
- **Onde se configura no Editor:** **8.1 › Ready for visitors: alt text and captions** (por língua: imagens com alt text, sons e vídeos
  com legenda; «Go to» abre o primeiro que falta em 5.1); **5.1** › cada registo › «Alt text» (imagens, 360, 3D) e «Caption» (sons, vídeos).
- **Estado:** feito; 5 de 25 imagens têm alt text em EN e PT, como exemplo; faltam 20 e 3 legendas (conteúdo, não código).

### 2.18 O aspeto da barra de ações (novo)
- **O que o visitante vê:** a barra de baixo em vidro (Premium) ou sólida (Playful), com ícone e palavras, flutuante.
- **Onde se configura no Editor:** **1.3 › Main AR screen › Action bar › Its look**: Fill (Glass · Solid), Labels (Icon and words · Icon
  only), Shape (Floating · Full width), uma célula por estilo e modo; 1.2 tem uma linha de referência. Sem separador atual: a barra abre
  lugares. **Estado:** feito.

### 2.19 Jogos antes dos percursos (novo)
- **O que o visitante vê:** no Explore, o Fun vê os jogos e os momentos antes dos percursos; o Expert, os percursos primeiro.
- **Onde se configura no Editor:** **1.3 › Explore menu › Games before the tours** (For Fun · For everyone · Never). **Estado:** feito.

### 2.20 As palavras do On tap no seu elemento (novo)
- As 14 palavras do toque num lugar têm a sua caixa Aa em **1.3 › On tap**. Na lista «⚠ empty», um clique numa delas abre esse sítio no
  separador App (antes abria o Detail Card); o mesmo vale para as palavras de Settings, do arranque, do consentimento e de 1.5.
- **Como ver no Lab:** barra de âmbito em PT › «⚠ empty» › uma linha «Screens › On tap › …». **Estado:** feito.

---

## 3. O que fica para depois (fora do M2)

- **A parede** (faces, secções, estados do AR, Wall Life): M3. **O cartão** e o seu «hoje»: M4-M7. **O tempo, o guia, as histórias, os percursos e os jogos:** M4-M7.
- **0.3 Profile differences** (uma vista de tudo o que muda entre opções): depois do piloto.
- **5.6 Labels, credits and partners** (as regras das etiquetas, os parceiros, o conteúdo da página de créditos calculado): depois do piloto. Até lá a página de créditos lê os registos, como no Lab.
- **A revisão «Before publishing»** (os avisos de direitos, todos juntos): só antes de publicar na loja.
- **O proxy do Ask** (a chave fora do aparelho): fevereiro, depois do piloto. Para o piloto, a chave é colada uma vez numa versão de desenvolvimento.
- **O segundo revisor, os interruptores sociais, a revisão em massa:** depois do piloto.
- **Marcadas M2 no índice e desenhadas nesta ronda:** UI sounds, Cues, a mistura (2.15), 4.1 › Sound (2.15), os orçamentos dos packs e
  a regra do Wi-Fi, o que se oferece antes da visita, Downloads · Sound of the place (2.16, 2.7), alt text e legendas (2.17), o aspeto da
  barra de ações (2.18), a ordem dos jogos por audiência (2.19). O índice (`EditorIndex.json`, agora em
  `TileStories/Assets/Framework/PoiEditor/`) deve passar estas linhas de «later» a «decided»: não lhe toquei (está no projeto Unity).
- **Ainda sem desenho, com pergunta:** os desenhos do Playful nos ícones (pergunta 2), o lugar do Mini player (pergunta 3), as quatro
  linhas de 5.2 Media looks (pergunta 4). «Device tier, battery saver» é só do Unity (spike).

---

## 4. Perguntas para ti

**1. Que serviço recebe os relatórios de erros?** (continua aberta)
Quando a app rebenta ou dá um erro, um serviço recebe o que aconteceu, para corrigirmos antes do piloto.
- (a) **Sentry, plano grátis:** SDK oficial para Unity, apanha os erros de C# e as falhas nativas do Android; sem Firebase; dados na UE.
- (b) **Firebase Crashlytics:** grátis, mas com projeto Firebase e os dados na Google (EUA).

**Recomendado: (a) Sentry, com os dados na UE**, atrás do mesmo sim das métricas.

**2. Os ícones «rabiscados» do Playful.** O Playful usaria o kit de desenhos infantis como ícones; nenhum está desenhado.
- (a) No piloto, os dois estilos usam o mesmo conjunto de linhas; o conjunto Playful entra depois como célula de desenho «Icon set».
- (b) Desenhar já cerca de 30 ícones.

**Recomendado: (a).** Não bloqueia nada.

**3. O lugar do Mini player na parede.** Quando o cartão fecha com um áudio a tocar, onde fica o mini leitor?
- (a) No lugar do Mini do guia, por cima da barra de ações: um só lugar para «o que está a tocar», o mais recente substitui.
- (b) Uma barra fina por baixo da pesquisa.

**Recomendado: (a)**, construído com o leitor do cartão (M4).

**4. As quatro linhas de 5.2 Media looks** (as opções do leitor de vídeo, os looks da revelação na parede, o look do som do lugar, o
look de cada tipo de media por defeito). São looks de leitores e efeitos que o M3 e o M4 constroem.
- (a) Passam para esses blocos; o M2 fica com os registos, as etiquetas, os packs e o alt text.
- (b) Desenhá-las já no M2.

**Recomendado: (a).**

**5. Um telemóvel sem RA abre em quê?**
- (a) Na parede plana, movida com o dedo (o valor por defeito no Lab).
- (b) No Explore, como sem câmara.

**Recomendado: (a).** É o caminho de acessibilidade mais rico e reutiliza a vista plana do M1.

**6. «Sounds» e «Sound of the place» em Settings.** «Sounds» cala tudo menos o guia; «Sound of the place» cala só os ambientes.
- (a) Ficam os dois. (b) Só «Sounds».

**Recomendado: (a).**

*Respondidas a 2026-12-01:* o offline entra no M2 (feito, 2.13); o consentimento fica por cima do «Olá!» como primeiro passo, simples
(feito, 2.8); o Calm fica do autor e o visitante tem o Reduce motion (feito, 2.11).

---

## 5. Lista para validar no Lab (cerca de 15 minutos)

- [ ] ▸ Start the app › Start: o consentimento curto por cima do «Olá!». Lê as quatro linhas, carrega em **More**, Close, «No thanks»:
  aparece «Take the visit with you?». Not now.
- [ ] Network: dados móveis, lenta, sem rede: a faixa. OK: a marca «Offline». Toca na marca.
- [ ] Ainda sem rede: Guide › 7.5 › Answers from › o agente ao vivo; pergunta na parede: o Azu diz que está sem rede e responde.
  Mais um clique em Network: «Back online».
- [ ] App › 1.5 › Without a network e Packs and downloads: as linhas estão onde as procurarias?
- [ ] AR → No AR: a parede plana. Volta a AR.
- [ ] You › Settings: a linha do Reduce motion; Downloads › Download em dados móveis: «Waiting for Wi-Fi»; Privacy: desliga e liga.
- [ ] App › 1.2 › Motion level › (?): a ajuda do Calm.
- [ ] App › 1.4 › Cues › A right answer › Try. Detail Card › 4.1 › Sound.
- [ ] Barra de âmbito em PT › «⚠ empty» › uma linha «Screens › On tap»: abre 1.3 › On tap com as palavras.
- [ ] Languages & Terms › 8.1 › Ready for visitors › Go to.
- [ ] Fun › Explore: os jogos antes dos percursos. 1.3 › Action bar › Fill › Solid.
- [ ] As funcionalidades 2.1 a 2.6, 2.10 e 2.12 não mudaram: as cenas **gd8_first**, **gd5_fun**, **fb_study**, **wl_calm**, **gd13_pt** dão ✓.
- [ ] Responde às 6 perguntas.

---

### Correções propostas ao Lab (A, B, C, E, F, G feitas no 601bfe3; D feita nesta ronda)
- **A.** Nomes: em 1.1 («the visit lengths», «classic»), na experiência de 1.7 («The visit length») e em «Audience in Settings» («the visit length»), passar a Depth / Normal.
- **B.** O texto do consentimento (`fb_consent_line`, `fb_consent_study`) deve dizer que inclui os relatórios de erros e que as perguntas ao Ask vão para o serviço de IA.
- **C.** A linha de ajuda de 1.3 › «Settings panel» ainda descreve o tamanho do texto como «Default / Large / Larger». O telemóvel oferece Phone · S · M · L · XL.
- **D.** ~~Juntar um botão «Offline» (e rede lenta) à barra de pré-visualização~~ Feito: o botão **Network** (2.13).
- **E.** Numa das passagens, um clique em Settings › Playful caiu no botão «Front» da barra de pré-visualização: a barra pode ficar por cima do pé do telemóvel quando a coluna está deslocada. A confirmar.
- **F.** A cena **tw_quake_calm** (e o test12q, que a usa) espera as imagens before, cracks, river, ash, rebuilt. O terramoto agora mostra before, cracks, arcades, today. Basta atualizar o que a cena verifica (é do domínio do tempo, não do M2).
- **G.** Na lista «⚠ 128 empty», duas linhas mostram o id em vez do nome («n:ontap › Take me there button»). Devia dizer o caminho com nomes (Screens › On tap › …).
