# Estudo · Animações, Vida da parede, Animate e Compose (29 Dez)

> **Substituído** pelo `../_wall-life.md` (v5, 30 Dez) e pelas linhas WL (`_4.2_TileStories_Lab/design_review/decisions/wall-life.md`). Só fonte: nada daqui está em vigor.

**Pedido:** um só estudo para tudo o que mexe:
- animações e simulações num item, num lugar (POI), numa zona e na parede inteira;
- o bloco Animate da Média;
- o Compose: o visitante faz a sua cena e partilha-a, por exemplo no Instagram.

**Ler:** a §6 tem as tuas decisões e a §7 as rondas. O resto é a base dessas decisões.

**Fontes:**
- documentos:
  - `_4.1.4_Wall_Life_Spec.md` e `_4.1.8`;
  - `design_review/decisions/wall-markers.md` (WM-01/02);
  - `domains/media/_media.md` §12/§18/§19 e `arquivo/decisions.md` (MD-68, 78, 139, 254-267, 328, 489, 632-633);
  - `TestEvidence/rounds/U-MD-D-AUDIT/gaps.md`;
  - `domains/world-container/_world-container.md`, `domains/time/_time.md` e o BOARD;
- o Lab: `world/wall-life.js`, `wall-hosts.js`, `wall-scene.js`, `wall-acts.js`, `wall-show.js`, `moment-plan.js`, `screen/capture*.js`, `clip.js`, `album.js`;
- o código Unity: `Framework/Wall/Runtime/WallLife/`, `Wall/Runtime/Rules/WallLife/`, `Services/Runtime/Rules/Effects/`, `Media/Runtime/Page/Pieces/AnimationOverlay.cs`, `Wall/Runtime/Rules/World/WorldStackRule.cs`, `Plugins/Android/SessionShare.java`;
- uma pesquisa online, com as fontes na §5;
- um agente crítico, na §4.

**Imagens em `img/`:**
- **Maquetas decididas:** md-08, md-14 e md-29.
- **Referências, não decididas:**
  - `m6_w_compose.jpg` e `m5_fx_quake.jpg`, maquetas da revisão da Média;
  - `lab_wall_life.jpg`, que vem do Lab e mostra só a função, nunca o aspeto (regra 7).
- **Desenho do modelo:** `motor.png`, já com as correções do crítico (o texto da §2 manda em caso de dúvida).

![motor](img/motor.png)

---

## 1. O que existe

**Em resumo: o cérebro está feito, mas nada desenha.**
- O `EffectDirector` decide o que toca e quando, mas nenhuma classe implementa `ILifeTemplate` (`EffectDirector.cs:138`).
- `AnimationOverlay.Painter` nunca é preenchido, por isso a foto fica parada.
- Não existe nenhum `wall-life.json`.
- Não há nada de Compose.

| Área | Decidido | Feito no Unity | Só no Lab |
|---|---|---|---|
| **Motor** | 5 camadas: Look · Uso · Cue · política · porta do visitante. A animação de um item é um look do Wall Life; looks novos só na biblioteca central (MD-328, Dev 12 Dez). O orçamento é a `EffectBudgetRule` | `EffectDirector`, `WallLifePlayer`, `WallLifeDirector`, `WallLifeTriggerRule`, `WallLifeLookRule`, `WallLifeFlashRule` (≤ 3 flashes/s), `EffectGuardRule`, `EffectKinds` (20 tipos e as cues), `EffectBudgetRule`, `EffectPolicy` (`budget_ms` 33). Testes: Director 12, Player 8, LookRule 8, `EffectDirectorSceneTests` | `effects.js` |
| **Desenho** | WM-02: 7 tipos com 3 níveis (Repintar, Animação plana, Peça com dobradiça, Agente num caminho, Partículas, Pontos de luz, Convidado) | **0 desenhadores.** Existem 11 partes declaradas (`WallLifeLookRule.Parts`: repaint, flat, hinged, agent, particles, guest, video, flow, layers, sound, glow) e 17 looks semente (`WallLifeLooks.Seed`). O `WorldStackRule` já reserva os degraus da superfície (TimeOfDay, Repaint, FlatAnimation, `:30`) e as «Floating pieces» para os agentes (`:143`) | `wall-life.js` desenha todas as partes; `wall-hosts.js` |
| **Quando** | Cues: found, view, focus, tap, card, step, **line**, time, button, moment; `when` é a época | `LifeTrigger`, `WallLifeDirector.Fire` (passo do tour), `When` pelo `WallTime` | Momentos e cenas (`momentPlan`, `scenePlan…`), os atos de 1755 |
| **Item (md-08)** | Animate não abre página: toca no sítio e rola até «Watch it come alive» (MD-139/153) | `AnimationViewRule`, `AnimationOverlay`, `MediaItemPage.Animate()`. **Sem pintor** (G-D6); o `Painter` é um estático que a AppShell compõe (`StaticStateGuardTests.cs:27`) | — |
| **Página Animate (md-14)** | Esqueleto da galeria + segmentado + «Over the wall» (MD-255/263/265). Faz-se na **U-MD9b parte 2** (MD-632) | Só as regras (`AnimateGroupRule`, `AnimateSetSource`, `OverTheWallRule`); **não há `AnimatePage`** | — |
| **Parede a tocar (md-29)** | Comandos na cabeça da doca e frase acesa (MD-267). «The earthquake» é um registo `w:` de 40 s com transcrição (MD-633) | Nada (G-D5) | `wall-scene.js` |
| **Editor** | 3.1.5 / 3.3.5 usos, 5.2 Looks, 5.1 animação, 6.3 Momentos, 1.3 Capture and share; orçamento editável (WM-01) | 1.2.9 › Animate (4 linhas); 5.2 só tem a verificação de publicação | `editor/world-rows.js` |
| **Dados** | `wall-life.json` {looks, uses}; `MediaAnimation`; rascunho LivingRoom (MD-633) | As classes existem. **Não há ficheiros.** `EffectPlacement` só tem âncora, caixa e caminho, sem polígono nem máscara (`WallLifeDocument.cs:101`) | dados do Lab |
| **Settings** | `wall.life`, `motion.reduce` | `motion.reduce` é lido; `wall.life` não tem leitor | `prefOf("life")` |
| **Compose / Share** | Compose é do Álbum (MD-78); está em todos os itens (MD-254) e nos comandos de uma animação aberta, mas não na lista Animate (MD-263); por agora «Coming soon» (MD-489); fica só depois do contentor v2 (`_world-container.md:261`); M11 Álbum depois dos testes (BOARD) | O botão está no item **sem ação** (`CommonSlotsRule.cs:41`); `PlacingAids.Compose()`; a ponte de partilha Android já existe (`Plugins/Android/SessionShare.java` + `SessionFileProvider`) | `capture.js` (postal, selfie, autocolantes), `clip.js`, `album.js` |
| **Pacotes** | Os documentos e o Lab contam com Timeline, Splines, PSD Importer, 2D Animation, ProBuilder e VFX Graph | **Não estão instalados.** Há URP com Shader Graph 17.3, ParticleSystem, Video e o módulo `director`, mas não o pacote Timeline | — |

**Contradições a limpar no fecho do domínio:**
1. Os documentos e o Lab contam com pacotes que não estão instalados (`WallLifeDocument.cs:10` diz «scenes = Timeline assets»).
2. Há 4 vocabulários de tipos: K1-K6, os 7 de WM-02, o `life_kinds` e as 11 partes. «K5-K8» também são nomes de rondas U-CL.
3. `_media.md` §18/§19 ainda lista `TsAnimatedIcon`, `TsTransport` e `PlaybackRule`, que a auditoria larga (D4/D5).
4. Há 3 descrições do `TsAnimatedIcon`.
5. A cena do Ask Azu pedida pela WM-01 não existe.
6. Os custos em `EffectKinds.cs:46` continuam «PROPOSED».
7. A família Animate devia ser tijolo (MD-632) e está magenta no Unity (é um defeito, não uma decisão).
8. O vídeo: «1 descodificador» no 4.1.4 contra «até 3 à vista» na galeria.

![md-29](img/md-29-wall-playing.jpg) ![md-08](img/md-08-item-animation.jpg)

---

## 2. Modelo recomendado

### 2.1 Um motor, quatro alvos
Não se inventa um sistema novo: **acaba-se o que já existe** (MD-328). A cadeia é **Look → Uso → Director → Desenhador por parte → Superfície**.

- **Look (receita)**
  - É um registo em `wall-life.json › looks`: a parte que o desenha e os seus botões (força soft/normal/strong, velocidade, cor, quantos), mais as formas `calm` e `reduced`.
  - É a mesma receita para o developer (Editor), para o item (`animation.preset`) e, mais tarde, para o visitante (Compose).
- **Uso (onde e quando)**
  - É um `EffectUse`. O alvo vem da âncora:
    - parede inteira: sem caixa;
    - zona: a sua região;
    - lugar: a caixa `w:` ou a região do lugar;
    - item: o `animation.preset` do registo da Média.
  - O momento vem da cue e do `when` (a época).
- **Máscaras**
  - Uma região passa a ser máscara pelo formato que o **estudo dos marcadores e regiões** fixar (dependência: `EffectPlacement` ainda não tem polígono).
  - Até lá usa-se a caixa com uma borda suave (o «feather» do 4.1.4 §4).
- **Director:** o que já existe, sem mudanças. Orçamento de 33 ms, `calm`, pausa com a parede perdida (a cena também pausa), flashes, 1 showcase e no máximo 3 loops.
- **Desenhadores: um `ILifeTemplate` por parte que já existe** (o registo guarda um por parte, `EffectDirector.cs:146`).

**v1, para provar a ideia:**

| Parte | Técnica (sem pacotes novos) | Exemplos | Degrau (`WorldStackRule`) |
|---|---|---|---|
| **repaint** | Shader Graph sobre a foto da parede, com máscara e modos: graduação (noite, sépia → cor), revelar/dissolver, rachas | noite, cor, rachas de 1755 | Surface › Repaint / TimeOfDay |
| **flow** | Shader Graph com *flow map* pintado à mão (2 fases) | rio, nuvens, fumo | Surface (linha nova: Flow) |

**v2, depois do 20 Jan:**

| Parte | Técnica | Exemplos | Degrau |
|---|---|---|---|
| **glow** | pontos que respiram (pontos de luz) | lanternas, janelas acesas | Surface › Highlight |
| **particles** | `ParticleSystem` com o emissor na caixa ou região; poucas partículas | aves, pó, brasas | Floating pieces |
| **agent** | sprite ao longo do `placement.path`, numa poli-linha própria (sem Splines) | naus, carruagem | Floating pieces |
| **video** | `VideoPlayer`, **1 de cada vez na parede** | «foto viva» (também feita por IA, offline) | Surface (linha nova: Clip) |

A seguir vêm: **flat** e **layers** (precisam do PSD Importer e do 2D Animation; o `wl_curtain` fica sem desenho até lá); **hinged** (ProBuilder); **guest** (é o Azu, já existe); **sound** (§3, dono do som).

### 2.2 O terramoto, sem formato novo
- Segue a **MD-633**: «The earthquake» é um registo `w:` de 40 s com transcrição, tocado pela parede a tocar (G-D5, md-29).
- Os efeitos são **usos com a cue `line`**, que já existe: cada frase da transcrição dispara os seus usos (rachas, pó, rio).
- A frase acende-se (`TsReadAlong`).
- **Não há `scenes[]` novo.** Um formato único para Guia, Histórias e momentos fica como decisão separada e posterior.

**Tremer:**
- na parede plana, treme a foto;
- **em RA não treme nada** (a câmara é a pose do telemóvel; um quad a tremer sobre a parede real parece solto). Em RA ficam as rachas, o pó, o som e a vibração.
- Com «Reduzir movimento» não treme em lado nenhum.

### 2.3 O item: o mesmo desenho, sem sessão
- O `EffectDirector.Of(WallSession)` precisa de uma sessão, mas a página do item fora da parede não tem nenhuma. Por isso:
  - o item usa um **reprodutor sem sessão**: o `WallLifePlayer` com o look resolvido;
  - o desenho é feito pelo mesmo desenhador da parte, numa **RenderTexture só para o item aberto**;
  - a AppShell compõe o `Painter` (é o que pede a guarda).
- As **miniaturas não animam**: mostram o `still` do look.
- Resultado: **o item no ecrã e na parede usam a mesma receita e o mesmo aspeto.**

### 2.4 O developer (Editor), por ordem de facilidade
**Primeiro receitas e cues, depois tempo; nunca keyframes na v1.**
1. **5.2 › Looks:** réguas para cada botão; ▶ na **página demo da tab App** (uma parede e uma foto de teste, 4 aspetos), que é onde se escolhem os valores (regra 8); «New look…» parte de uma parte.
2. **3.1.5 / 3.3.5 › On the wall:** uma tabela de usos (nome · look · alvo · cue · época · força · ▶). A linha nova já traz a região do lugar.
3. **5.1 › Animation:** o preset, os styles e os loops; ▶ na moldura do item.
4. **Flow maps feitos à mão** na v1 (um PNG RG). As setas de fluxo na Scene, à moda do Motionleap, ficam para depois: são uma ronda M sozinhas.
5. **A arte feita fora entra como média do registo:**
   - mapas de profundidade;
   - clips de «foto viva» feitos por IA (Veo/Kling: sem alfa, 5-10 s, loop feito à mão; com crédito «reconstituição» e revisão histórica);
   - PSD.

### 2.5 O visitante: Compose (uma definição)
- **Compose** é a composição do próprio visitante sobre a parede ou sobre um item; é do domínio Álbum (MD-78).
- **Entradas:**
  - o botão Compose de cada item (MD-254);
  - os comandos de uma animação a tocar (MD-263).
- **Até ao contentor v2 e aos testes, mostra «Coming soon»** (MD-489).
- **Proposta para depois do 20 Jan:**
  - **v0 «Postal»**
    - Base: a **foto da parede** (canvas) ou o item, **nunca a imagem da câmara**: assim não aparecem pessoas de passagem, o que é importante com crianças.
    - O visitante escolhe 1 look marcado `visitor` com 1 régua (Noite, Rio vivo, Sépia → cor, Rachas de 1755), põe autocolantes do Álbum e texto.
    - A moldura 9:16 do kit leva o crédito do azulejo.
    - A partilha passa pela **ponte que já existe (`SessionShare`)**: PNG 1080 × 1920 na folha de partilha do Android, sem App ID.
  - **v1:** clip de 8-10 s (plugin a avaliar) e Instagram Stories (`ADD_TO_STORY`, que precisa de um Facebook App ID guardado em configuração).
  - **v2:** «Eu em 1755», um recorte da selfie no aparelho; precisa de consentimento.
- **Medidas:** 1080 × 1920, H.264 + AAC, 30 fps; zonas seguras de 250 px em cima e 340 px em baixo.

---

## 3. As 6 dimensões

**Regra (a tua queixa de 29 Dez): nenhuma página demo faz de app.** Cada saída vive num esqueleto do kit que já existe. A única página «demo» é a da tab App, onde se escolhem valores.

| Dimensão | O quê |
|---|---|
| **Design + kit** | **Item:** `TsItemPage` (md-08). **Animate:** `MediaGalleryPage` + `TsListRow` (md-14, U-MD9b p2). **Parede a tocar:** a cabeça da doca do `TsSheet` (`ControlRow`, `Progress`) + `TsReadAlong` + a pílula da hora, **primeiro reutilizar** `CardTimeChip`/`TsChip` ou a pílula «Through time» do kit (só se não servir é que nasce uma peça nova; md-29). **Compose:** «Coming soon» = `TsEmptyState` (MD-489). **Tokens:** a família `animate` corrige para tijolo (defeito, em `ThemeTableImport`); a tinta da parede (#E3BD72 / #F2CA71) nas rachas e na luz, que nunca segue o tema; `--ts-motion-life-*` para o ritmo e a força |
| **Donos de código** | `Wall/Runtime/WallLife/Templates/RepaintTemplate`, `FlowTemplate` (v1), mais tarde `Glow/Particles/Agent/VideoTemplate`; os shaders num só sítio, ao lado dos do kit; `WallPlayingRule` (pura, G-D5); o reprodutor sem sessão do item + a composição do `Painter` na AppShell; **o som da parede**: um dono a decidir com o Guia IA (a voz do Guia ganha sempre e o som da parede baixa) |
| **Linhas do Editor** | 5.2 Looks (réguas + ▶ demo); 3.1.5 / 3.3.5 On the wall; 5.1 Animation; 1.2.11 orçamento e loops (WM-01, a substituir o «PROPOSED» depois de medir); 1.3 Capture and share (com o Álbum). Seguem a skill `editor-rows` |
| **Dados** | `Apps/<app>/Data/wall-life.json` {looks, uses} (MD-633: 2 usos + o look `map layer`, mais os usos com `line` do terramoto); o registo `w:` do terramoto com `length` 40 e transcrição; 4 animações de imagem + 1 de 3D; o look ganha `still` e, mais tarde, `visitor`; o formato da máscara vem do estudo dos marcadores |
| **Settings** | `wall.life` passa a ser lida; `motion.reduce` (calm = parado; reduzido = sem tremer nem flashes); `sound.effects`; app: `life.budget`, `life.max_loops`; mais tarde `compose.enabled` e `share.instagram_app_id` (só em configuração, nunca em código nem em logs) |
| **Navegação** | Item → Animate (estado da página, não empilha) → Compose (último nível). Cartão › Animate (md-14) → ▶ → parede a tocar (md-29) → ■ devolve os filtros. A vida ambiente não tem página. Endereços MD-549 |

**Também conta:**
- **Palavras EN/PT:** frases da transcrição, créditos, nomes dos looks.
- **Prints deterministas:** um tempo fixado e sementes fixas.
- **Fotossensibilidade:** o tremeluzir do fogo fica dentro de `WallLifeFlashRule`.
- **Tom para crianças:** o terramoto conta-se, nunca se mostra com corpos.
- **Medir no tablet:** ms e overdraw por parte, antes de dar nomes de tamanho.

---

## 4. O crítico: achados e respostas

Um agente novo atacou o rascunho, confirmando cada ponto no código e nos documentos.

| # | Achado | Grav. | Resposta |
|---|---|---|---|
| F1 | 7 rondas antes de 20 Jan não cabem: já estão marcados marcadores e regiões, Guia IA, jogos, tour a 5 Jan, conteúdos a 8 Jan, instrumentos a 15 Jan, FULL e tablet a 18-22 Jan | alta | **Aceite.** Ficam 2 rondas, mais 1 opcional (§7) |
| F2 | Compose/Álbum antes dos testes vai contra o BOARD e o contentor v2 | alta | **Aceite.** «Coming soon» até depois dos testes; o postal fica como proposta |
| F3 | A página Animate já é a U-MD9b p2 | média | **Aceite.** Volta à Média |
| F4 | Em RA, repaint e flow cobrem os azulejos: um desvio do Immersal mostra imagem dupla; o tablet só chega a 20 Jan | alta | **Aceite.** A aceitação é na parede plana; o registo em RA e o feather ficam para o tablet a partir de 20 Jan |
| F5 | Captar a câmara apanha pessoas de passagem; partilhar num estudo com menores precisa de ética | alta | **Aceite.** Sem partilha na build do estudo; o postal usa a foto da parede |
| F6 | Faltam números de desempenho; custos «PROPOSED» | média | **Aceite.** Medir no tablet antes de dar tamanhos |
| F7 | As regiões ainda não são máscaras | média | **Aceite.** Dependência do estudo dos marcadores; caixa + feather até lá |
| F8 | Os desenhadores não estavam mapeados nos degraus do `WorldStackRule` | média | **Aceite.** Coluna «Degrau» na §2.1 |
| F9 | Faltavam o som, as palavras, a fotossensibilidade, a parede perdida, prints deterministas, onde vivem os shaders | média | **Aceite.** Ficam na §3 |
| F10 | `scenes[]` contradiz a MD-633 | alta | **Aceite.** Registo `w:` + cue `line` |
| F11 | A cor tijolo já está decidida (MD-632) | média | **Aceite.** Passa a defeito S |
| F12 | Compose tinha 2 sentidos; a m6 não está decidida | média | **Aceite.** Uma definição (§2.5); a m6 é só referência |
| F13 | 4 vocabulários de tipos; desenhadores com nomes novos | média | **Aceite.** Desenhador = parte; `flat` adiado e dito |
| F14 | Vídeo: «2» contra «1 descodificador» | baixa | **Aceite.** 1 na parede |
| F15 | O botão «quantos» vai de 1 a 20 | baixa | **Aceite.** «Poucas partículas»; a régua decide-se ao medir |
| F16 | Tremer em RA não funciona | alta | **Aceite.** Treme só a parede plana |
| F17 | O ItemStage precisa de sessão, o `Painter` é estático e há 1 RT por miniatura | alta | **Aceite.** Reprodutor sem sessão, RT só no item aberto, miniaturas com `still` |
| F18 | Setas → flow map é uma ronda M; a profundidade precisa de runtime externo | média | **Aceite.** Flow maps à mão na v1 |
| F19 | A partilha já existe (`SessionShare`) | média | **Aceite.** Reutilizar |
| F20 | Tirar D7 (tempo) e D9 (contentor) e a pílula nova | média | **Aceite.** Saem das decisões (ficam como notas no fim); a pílula reutiliza o que existe |

---

## 5. Lista «wow» e o custo de cada uma

| # | Wow | O que o visitante vê | Custo | Risco | Até 20 Jan |
|---|---|---|---|---|---|
| 1 | **Noite na parede** (repaint) | A parede escurece e ganha um tom quente | S | baixo | ✅ |
| 2 | **Rio e céu vivos** (flow) | O Tejo dos azulejos corre e as nuvens passam | S-M | baixo (RA: registo) | ✅ |
| 3 | **Gravura que ganha cor** (repaint, sépia → cor) | O passado a «revelar-se» | S | baixo | ✅ |
| 4 | **O terramoto** (`w:` + usos por frase + som + vibração) | Rachas, pó e a hora em cima; na parede plana também treme | M | médio (enjoo, tom) | ⚠ opcional |
| 5 | Lanternas ao anoitecer (glow) | Pontos de luz acendem-se | S | baixo | depois |
| 6 | Aves e fumo (particles) | Gaivotas e chaminés | S-M | baixo | depois |
| 7 | Naus no Tejo (agent) | Uma nau atravessa o rio | M | baixo | depois |
| 8 | Foto viva por IA (video) | Um quadro vira filme curto | S offline | médio (rigor, sem alfa) | depois (como média) |
| 9 | Paralaxe 2.5D (profundidade offline) | A gravura ganha profundidade com o tablet | M | médio | depois |
| 10 | Postal Compose | O visitante faz e partilha o seu postal | M | baixo | depois |
| 11 | Story animada no Instagram | Story de 10 s com a parede viva | M-L | alto (App ID, plugin, ética) | depois |
| 12 | Janela que abre (hinged) | A própria parede mexe-se | L | alto | depois |
| 13 | Eu em 1755 (recorte da selfie) | O visitante dentro do painel | L | alto | depois |
| — | VFX Graph, Rive/Lottie, ML no aparelho | — | — | Mali/GLES, sem necessidade | não |

**O que faz o «wow»:**
- **a obra, a própria parede, mexe-se**: é o caso do ReBlink (AGO) e da projeção em fachadas (Luminiscence, Bordéus);
- a escala inteira muda de uma vez;
- **a viagem no tempo** é o momento forte;
- **o som** vale metade do efeito;
- **é o visitante que dispara.**

**Fontes:**
- catlikecoding.com/unity/tutorials/flow (flow maps)
- Motionleap (setas e pinos)
- docs.unity3d.com › visualeffectgraph › System-Requirements: o VFX Graph pede compute e Vulkan
- source.android.com/docs/core/media/oem: descodificadores limitados por aparelho
- github.com/rive-app/rive-unity: Vulkan no Android ainda «planned»
- spark.meta.com: o Meta Spark fechou a 14 Jan 2025
- developers.facebook.com/docs/instagram-platform/sharing-to-stories: App ID obrigatório desde 2023
- helpx.adobe.com (Firefly): vídeo com fundo transparente
- aihub.qualcomm.com (Depth Anything V2)
- developers.google.com/ml-kit/vision/selfie-segmentation (beta)

---

## 6. As tuas decisões

| # | Decisão | Rec. |
|---|---|---|
| D1 | **Um motor para tudo**: item, lugar, zona e parede usam o mesmo look e a mesma parte; o item com reprodutor sem sessão e RT só no aberto | **Sim** |
| D2 | **Sem pacotes novos até 20 Jan** (Timeline, Splines, VFX Graph, Rive, 2D Animation); entram com flat, layers e hinged | **Sim** |
| D3 | **Primeiro alvo: repaint + flow na parede plana da LivingRoom**, provados no tablet a partir de 20 Jan | **Sim** |
| D4 | **Terramoto antes dos testes?** Só se a escolha de 20 Jan o puser no estudo; a sua ronda (G-D5) prepara-se em plano | **Opcional**: decides a 20 Jan |
| D5 | **Compose:** «Coming soon» até depois dos testes; depois o postal v0 a partir da foto da parede e com `SessionShare`; Instagram e vídeo na v1 | **Sim** |
| D6 | **Clips por IA como «foto viva»**: permitidos como média offline, com crédito «reconstituição» e revisão histórica item a item | **Permitir** |
| D7 | **Vida ambiente por omissão**: ligada e calma (1-2 loops); o grande «wow» só quando se pede | **Sim** |

**Notas fora deste domínio** (para o arquiteto encaminhar):
- **Filtro de período global:** decide-se no `_time.md` (ponto 2). A vida da parede já lê o `when`, por isso não precisa de nada novo.
- **Barras pretas da parede plana nos prints:** encher com a foto (cover) e zoom 1-6× (`FlatWallView`). É do contentor/parede.

---

## 7. Rondas por ordem

| # | Ronda | Tam. | O quê | Maqueta | Até 20 Jan |
|---|---|---|---|---|---|
| 0 | **U-MD-ANIMATE-COLOR** | S | Defeito: família `animate` em tijolo (MD-632, `ThemeTableImport`, contraste ≥ 7:1) | md-14 | ✅ |
| 1 | **U-WL-DATA** | S | Rascunho LivingRoom (MD-633/G-D4): `wall-life.json` (2 usos + `map layer` + looks noite, rio, sépia), o `w:` do terramoto com transcrição, 4 animações de imagem + 1 de 3D. Sem código | — | ✅ |
| 2 | **U-WL-STAGE** | M (espera o go) | `RepaintTemplate` + `FlowTemplate` (shaders, flow map à mão), degraus do `WorldStackRule`, caixa + feather, `wall.life` lida, prints deterministas na parede plana nos 4 aspetos, ms medidos | **M1**: a parede viva (noite, rio, sépia), em repouso e em calm | ✅ |
| 3 | U-WL-QUAKE (= G-D5 + cue `line`) | M-L | Parede a tocar (md-29), a pílula da hora a reutilizar, rachas e pó, som e vibração, tremer só na parede plana | md-29 (existe) | ⚠ só se D4 = sim |
| 4 | U-WL-ITEM | M | Reprodutor sem sessão + `Painter` na AppShell (G-D6) | md-08 (existe) | ❌ |
| 5 | U-MD9b p2 (Média) | M | `AnimatePage` + Over the wall (G-D1/D2) | md-14 (existe) | ❌ |
| 6 | U-WL-EDITOR | M | 5.2 Looks com ▶ demo, 3.1.5 / 3.3.5 usos, 1.2.11 orçamento | — (skill `editor-rows`) | ❌ |
| 7 | U-WL-MORE | M | glow, particles, agent, video | **M2** (lanternas, aves, nau) | ❌ |
| 8 | Domínio Álbum + U-AL-COMPOSE-0 | M | Postal v0 + `SessionShare` | **M3**: Compose v0 (entrada · look · autocolante · 9:16 · partilha), 4 aspetos | ❌ |
| 9 | U-AL-COMPOSE-1 | L | Clip + Instagram Stories | **M4** | ❌ |
| 10 | flat/layers/hinged + 2.5D | L | Instala PSD Importer, 2D Animation e ProBuilder | **M5** | ❌ |

**Maquetas a fazer** (skill `design-study`, na linguagem das prints decididas):
- **antes de 20 Jan:** só a M1;
- **depois:** M2-M5;
- md-08, md-14 e md-29 servem como estão.
