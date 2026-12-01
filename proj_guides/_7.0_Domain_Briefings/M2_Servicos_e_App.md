# M2 · Serviços e a app à volta da parede (briefing do domínio)

Para validares no Lab antes de o builder do Unity começar (`_6.0` §4, «The developer's domain briefing»). Escrito a 2026-12-01,
com o Lab construído e visto nesse dia. Os nomes entre aspas são o que aparece no ecrã do Lab (em inglês). Os números são os nós
do Editor.

**Como abrir o Lab:** na pasta `lab_src`, `python build.py` e `python tools/serve.py`; depois abre
http://localhost:8642/lab_src/tilestories-lab.html. O telemóvel fica à esquerda, o Editor à direita. Por cima das abas do Editor
está a **barra de âmbito** (STYLE, MODE, LANGUAGE, AUDIENCE, DEPTH). Por baixo do telemóvel está a **barra de pré-visualização**,
com a etiqueta vermelha EDITOR. As cenas do **Ask Azu** estão em: aba **Guide** › **7.5 Ask the mascot** › «The engine» ›
«Test console». Escolhes a cena na lista e carregas em «Set up and ask». Por baixo aparece ✓ ou ✗.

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
- **O que o visitante vê:** «You» mostra os números da visita, «My list» e a entrada para Settings. **Settings** tem seis áreas:
  - «Your visit»: quem explora, a profundidade, os temas preferidos, «Exploring together?» e a app de mapas;
  - «Look and reading»: estilo, claro ou escuro, tamanho do texto, língua;
  - «On the wall»: o mini-mapa, os nomes, as setas, a vida nos azulejos;
  - «Sound and motion»: sons, vibração, Reduce motion;
  - «The guide»: voz, velocidade, legendas, música, dicas;
  - «Help and about»: ver as boas-vindas de novo, a privacidade e «About» com os créditos.
- **Como ver no Lab:** com o cartão fechado, carrega em **You** › **Settings** e percorre as áreas.
- **Onde se configura no Editor:**
  - **1.3 Screens** › «Settings and You» › «Settings shows»: só leitura, cada escolha com o seu «Edit in…» para o sítio onde é ligada;
  - «Audience in Settings» (as palavras, Aa), «The settings panel» e «You» (Stats, My list);
  - «Help and about» é a sua própria parte em 1.3.
- **Estado no Lab: OK.** As opções ficam dentro do elemento que configuram: «Settings shows» só lê e manda para a casa de cada uma. Em XL, a velocidade do guia passa a uma lista vertical de seis linhas, o que está correto mas é comprido.

### 2.8 Consentimento e métricas
- **O que o visitante vê:** logo a seguir a Start, um painel em baixo: **«Before you start · Help us make this visit better?»**, com «Yes, count it» e «No thanks». Nada é medido antes do Sim. Depois do Sim, a app conta o que é aberto e terminado, com um número ao acaso em vez do nome.
- **Como ver no Lab:**
  - ▸ Start the app › **Start**: o painel aparece por cima do «Olá!»;
  - carrega em **Yes, count it**, depois abre **1.7 Feedback** › «The live log»: os eventos aparecem ali;
  - o botão **«Show the consent»** (no mesmo sítio) mostra-o de novo;
  - a cena **fb_study** dá ✓.
- **Onde se configura no Editor:** **1.7 Feedback**: «Automatic metrics» (On, after consent · Off), «The event's fields» (só leitura), «The consent's words» (Aa), as três experiências (How places show, The visit length, The style), «Study mode», «SUS», «UEQ-S», «The live log» (só no Lab).
- **Estado no Lab: fraco, em dois pontos.**
  - O texto do consentimento ainda não fala dos relatórios de erros, nem diz que as perguntas ao Ask vão para o serviço de IA. As duas coisas estão decididas (kit M2, decisão 3; `_6.0` §9). É a correção proposta B.
  - O painel tapa os botões do «Olá!». Na prática, o visitante tem de responder antes de continuar (pergunta 3).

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
  - **Reduce motion** em Settings › «Sound and motion» (Phone · On): as transições passam a um fundido curto ou a um corte, e nada treme;
  - **Calm** é o nível do autor: os loops que o visitante não pediu ficam parados (cada efeito tem a sua versão parada).
- **Como ver no Lab:**
  - You › Settings › Reduce motion › **On**;
  - ou, na barra de pré-visualização, **«Phone motion: this computer's»** até dizer «Reduce Motion», com o visitante em «Phone»;
  - para o Calm, a cena **wl_calm** dá ✓ (quatro imagens paradas em fundido; com Reduce Motion, cortes).
- **Onde se configura no Editor:** **1.2 Design system** › «Depth and motion» › «Motion level» (Follow · Calm · Reduced, por estilo e modo) e «Under Reduce Motion, a transition». **1.5 Policy** › «What plays at once».
- **Estado no Lab: OK.** A cena **tw_quake_calm** dá ✗, mas o Calm em si está certo: não treme, não vibra e os sons ficam calados. O que falha é a lista de imagens que a cena espera, que ficou antiga depois de o terramoto passar a acabar nas arcadas e na cidade de hoje (correção proposta F).

### 2.12 Imagens: crédito, licença e etiqueta
- **O que o visitante vê:** a etiqueta «Reconstruction» nas imagens reconstruídas, e a etiqueta de IA quando é o caso. Em Settings › Help and about › **About** está a página «Credits», com os autores, as vozes, os sons e a música.
- **Como ver no Lab:** You › Settings › **About**.
- **Onde se configura no Editor:** **5.1 All media** › «Each record» (fonte, licença, «Credit» em cada língua, legenda, estado de revisão), «Review queue».
- **Estado no Lab: OK.** Algumas linhas dos créditos são só um nome solto («Anonymous», «TileStories»). Pela tua resposta de 2026-12-01, um crédito em falta é um aviso e nunca bloqueia.

### 2.13 Offline
- **O que o visitante vê (o que está decidido):**
  - o que vem no aparelho funciona sem rede;
  - o cartão mostra uma faixa «No connection» (ou o Azu com «Try again»);
  - o Ask responde com a pesquisa offline;
  - as mensagens e os eventos esperam numa fila até haver rede.
- **Como ver no Lab:** só às peças:
  - **4.6 Card Controls** › «Loading and states» › Offline (Banner · Mascot);
  - **7.5** › «Answers from» (as respostas offline);
  - a cena **fs_ask** (a lista de lugares, offline).
  
  **Não há** botão «Offline» na barra de pré-visualização, apesar de a linha 0.4 «The phone and network stand-ins» dizer que há.
- **Onde se configura no Editor:** 4.6 › «Loading and states». 1.5 › «The pack tier budgets and the Wi-Fi rule» e 5.5 › «What is offered before the visit» estão por fazer (TODO).
- **Estado no Lab: em falta** como funcionalidade da app inteira (pergunta 2, correção proposta D).

---

## 3. O que fica para depois (fora do M2)

- **A parede** (faces, secções, estados do AR, Wall Life): M3. **O cartão** e o seu «hoje»: M4-M7. **O tempo, o guia, as histórias, os percursos e os jogos:** M4-M7.
- **0.3 Profile differences** (uma vista de tudo o que muda entre opções): depois do piloto.
- **5.6 Labels, credits and partners** (as regras das etiquetas, os parceiros, o conteúdo da página de créditos calculado): depois do piloto. Até lá a página de créditos lê os registos, como no Lab.
- **A revisão «Before publishing»** (os avisos de direitos, todos juntos): só antes de publicar na loja.
- **O proxy do Ask** (a chave fora do aparelho): fevereiro, depois do piloto. Para o piloto, a chave é colada uma vez numa versão de desenvolvimento.
- **O segundo revisor, os interruptores sociais, a revisão em massa:** depois do piloto.
- **Marcadas M2 no índice, mas sem desenho no Lab** (o builder não as faz sem uma ronda curta do Lab):
  - os desenhos do Playful nos ícones;
  - o aspeto da barra de ações;
  - Downloads · Sound of the place;
  - o lugar do Mini player;
  - a ordem dos jogos por audiência;
  - os sons da interface, os Cues e a mistura de áudio;
  - os orçamentos dos packs e a regra do Wi-Fi;
  - o que se oferece antes da visita;
  - «alt text and captions» em 8.1.
  
  «Device tier, battery saver» é só do Unity: é medido no aparelho (spike).

---

## 4. Perguntas para ti

**1. Que serviço recebe os relatórios de erros?**
Quando a app rebenta ou dá um erro, um serviço recebe o que aconteceu (o aparelho, a versão, a linha do código), para podermos corrigir antes do piloto. Hoje só temos o ficheiro no tablet e o logcat. O Unity Cloud Diagnostics é grátis, mas está marcado como descontinuado. Os candidatos são dois:
- **(a) Sentry, plano grátis:**
  - tem um SDK oficial para Unity e apanha os erros de C# e as falhas nativas do Android (IL2CPP);
  - não precisa do Firebase nem dos serviços Google;
  - os dados podem ficar na UE (escolhe-se ao criar a conta);
  - o limite mensal de erros do plano grátis chega para um piloto com poucos aparelhos.
- **(b) Firebase Crashlytics:**
  - grátis e sem limite;
  - mas obriga a um projeto Firebase e aos ficheiros Google na build;
  - os dados ficam na Google (EUA);
  - e mostra melhor as falhas do que os erros que não fecham a app.

**Recomendado: (a) Sentry, plano grátis, com os dados na UE.** É o mais simples de montar no Unity, e os dados na UE facilitam a aprovação de ética e o RGPD do estudo. Fica atrás do mesmo Sim das métricas.

**2. O que faz o M2 sobre o offline?**
O Lab só desenhou peças soltas: a faixa do cartão, as respostas offline do Ask e a fila das mensagens. Não há um «modo offline» para experimentar.
- (a) O M2 faz só a regra base: tudo o que vem no aparelho funciona sem rede, o Ask e o envio de mensagens dizem que não há rede, e as mensagens e os eventos ficam numa fila até voltar a rede. Antes do builder, uma ronda curta do Lab junta um botão «Offline» à barra de pré-visualização, para veres isto à mão.
- (b) O builder faz a regra base sem a ronda do Lab.
- (c) O offline passa todo para depois do piloto.

**Recomendado: (a).** No museu, a rede pode falhar, e queres ver o comportamento antes de ele ir para o Unity.

**3. O consentimento por cima do «Olá!».**
O painel «Help us make this visit better?» aparece logo a seguir a Start e tapa os botões do «Olá!». Na prática, o visitante tem de responder antes de continuar.
- (a) Fica assim, e passamos a chamar-lhe o primeiro passo (deixa de ser «não modal»). Mede-se o arranque inteiro desde o início, o que interessa à tese.
- (b) Passa para depois das primeiras páginas, já na parede. Assim não tapa nada, mas perde-se a medição das primeiras páginas.

**Recomendado: (a).** A tese precisa do funil desde o primeiro ecrã, e a decisão fica escrita com o nome certo.

**4. O visitante pode escolher o Calm?**
Hoje o visitante só tem «Reduce motion» (Phone · On), que é o mais forte: corta as transições. O Calm (os loops parados, o resto a mexer) é só do autor, por estilo, em 1.2 › «Motion level».
- (a) Fica assim: o visitante tem Reduce motion, e o autor escolhe o Calm.
- (b) Settings passa a oferecer Phone · Calm · On.

**Recomendado: (a).** Menos uma escolha em Settings, e quem é sensível ao movimento já tem o Reduce motion.

---

## 5. Lista para validar no Lab (cerca de 15 minutos)

- [ ] Na barra de âmbito, Playful › Dark › PT › Fun › Deep: o telemóvel muda a cada clique. Volta a Premium · Light · EN · Expert · Normal.
- [ ] «⚠ 128 empty»: abre a lista, e um clique numa linha leva à linha do Editor.
- [ ] Barra de pré-visualização › ▸ Start the app › Start: aparece o consentimento por cima do «Olá!» (pergunta 3). Carrega em «Yes, count it».
- [ ] «Let's go» › a página do look › «Let's go» › a câmara › a parede. Toca num lugar: aparece «Who's exploring?». Escolhe Fun.
- [ ] 1.7 Feedback › «The live log»: os eventos da visita estão lá. «Show the consent» mostra-o de novo.
- [ ] You › Settings: percorre as seis áreas. Escolhe Playful e depois Dark, e confirma que a barra de âmbito acompanhou.
- [ ] Settings › Text size › XL: o texto cresce. Settings › Reduce motion › On. Volta ao normal.
- [ ] Settings › Deep: a linha diz «About 8 min».
- [ ] Barra de pré-visualização › «Phone: this computer's» até pt-PT, com Settings › Language em «Phone»: a app abre em PT.
- [ ] Settings › Help and about › About: a página dos créditos.
- [ ] Ask Azu (Guide › 7.5 › «The engine» › «Test console»): corre **gd8_first**, **gd5_fun**, **fb_study**, **wl_calm** e **gd13_pt**. Todas dão ✓.
- [ ] Editor: 1.1 Profiles, 1.3 › Onboarding e Settings and You, 1.7 Feedback, 8.1 Languages. As linhas estão onde as procurarias? Os nomes «visit length» e «classic» na linha de 1.1 e na experiência de 1.7 incomodam-te (correção A)?
- [ ] Responde às 4 perguntas acima.

---

### Correções propostas ao Lab (uma ronda curta, se as aprovares)
- **A.** Nomes: em 1.1 («the visit lengths», «classic»), na experiência de 1.7 («The visit length») e em «Audience in Settings» («the visit length»), passar a Depth / Normal.
- **B.** O texto do consentimento (`fb_consent_line`, `fb_consent_study`) deve dizer que inclui os relatórios de erros e que as perguntas ao Ask vão para o serviço de IA.
- **C.** A linha de ajuda de 1.3 › «Settings panel» ainda descreve o tamanho do texto como «Default / Large / Larger». O telemóvel oferece Phone · S · M · L · XL.
- **D.** Juntar um botão «Offline» (e rede lenta) à barra de pré-visualização, ou corrigir a linha 0.4 «The phone and network stand-ins», que diz que já existe (pergunta 2).
- **E.** Numa das passagens, um clique em Settings › Playful caiu no botão «Front» da barra de pré-visualização: a barra pode ficar por cima do pé do telemóvel quando a coluna está deslocada. A confirmar.
- **F.** A cena **tw_quake_calm** (e o test12q, que a usa) espera as imagens before, cracks, river, ash, rebuilt. O terramoto agora mostra before, cracks, arcades, today. Basta atualizar o que a cena verifica (é do domínio do tempo, não do M2).
- **G.** Na lista «⚠ 128 empty», duas linhas mostram o id em vez do nome («n:ontap › Take me there button»). Devia dizer o caminho com nomes (Screens › On tap › …).
