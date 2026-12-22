# Definições · ontologia (todas as configurações da app, por domínio)
Base para pensar as Definições do visitante (SE-48). É simples de propósito: uma linha por configuração.
- `[SIM]` = entra nas Definições do visitante.
- `[X]` = não entra (é do autor, fica no seu ecrã, ou é memória/estado).
- `falta` = existe numa ponta e falta na outra.

Cada linha diz onde se escolhe hoje: **Lab** (o protótipo), **Unity** (o código) e/ou **Editor** (o autor). A ontologia final fica para perto do fim da v1 (SE-47); até lá muda-se aqui primeiro.

Atualizar: mudar o `[SIM]/[X]` ou a nota, e acrescentar a decisão (SE-…) no fim da linha. Escrito 14 dez pelo líder das Definições a partir de:
- Lab: `phone/settings.js`, `screen/choose.js`, `screen/you.js`, os `settingsSlot.*` de `world/guide-button.js`, `guidance/present.js`, `world/tour-asks.js`, `world/geo-way.js`, `world/ar-states.js`, `services/packs.js`, `services/slices.js`, `services/study.js`;
- Unity: `VisitorProfile`, `ServicesSaveKeys`, as fatias de gravação, `MascotProfile`, `MediaItemPage`, `ViewModeControl`;
- decisões SE, MD, DC, AR.

## «Most used» = a entrada em compacto (SE-49)
No topo das Definições, as mesmas perguntas e o mesmo desenho da entrada (onboarding), em pequeno. Depois vem «All settings».
1. Style: Premium · Playful
2. Light · Dark (· Phone)
3. How long (duração): Quick · Normal · Deep
4. How I talk: Expert · Fun
5. Language: EN · PT (só quando a parede tem 2+ línguas)

«Look and reading» repete o desenho da entrada (os mesmos segmentados e cartões).

---

## 1 · O visitante e o aspeto (Look and reading) · dono: Services › perfil
- [SIM] **Style** (Premium · Playful). Entrada (`askStyle`); Lab Settings › Look; Unity `VisitorProfile.theme`. Em «Most used».
- [SIM] **Light or dark** (Light · Dark · Phone). Entrada (`askMode`); ação rápida; Lab Settings › Look; Unity `.mode` (`auto` = o do telemóvel, SE-45). Em «Most used».
- [SIM] **Text size** (S · M · L · XL). Entrada (`askText`); ação rápida; Lab Settings › Look; Unity `.text`. Nunca escondida (acessibilidade).
- [SIM] **Language** (só com 2+ línguas). Entrada (`askLang`); ficha da entrada; Lab Settings › Look; Unity `.lang`; o autor pode desligar (`settings.language`). Em «Most used».
- [X] Língua com que a parede abre («Opens in»). Do autor (8.1).

## 2 · O guia (Guide settings) · dono: Guide
- [SIM] **How long / How deep** (Quick · Normal · Deep, com minutos). Entrada (`askLength`, no tour); pergunta no painel (DC-345); Lab Settings › Your visit; Unity `.length` (o Lab diz `classic`, SE-25). Em «Most used».
- [SIM] **How I talk** (Expert · Fun = o público). Entrada (`askAudience`, «Who's exploring»); cartão; Lab Settings › Your visit; Unity `.audience`. Em «Most used».
- [SIM] **What you like** (interesses). Entrada (`askInterests`, no tour); painel; Lab Settings › Your visit; Unity `.interests[]`. `falta` em Unity: quem o escreve fora da entrada.
- [SIM] **What I include** (Stories · Media · Games · Questions for you; DC-361). ⚙ do Guia (DC-343). Dono = Guia: as secções que o lugar tem mesmo, lidas do `CardNavModel` (DC-361, decidido 14 Dez). O campo `include` e o seu uso estão nos planos U-GU (U-GU1; o campo é criado em U-ST1).
- [SIM] **Voice** (Recorded · This phone's voice). Lab Settings › The guide (`P.guide.voice`). Unity `VisitorVoice` sem chave gravada: `falta`.
- [SIM] **Tips** (All · Essentials only · Off). Lab Settings › The guide (`P.gdVisitor.prefs`). Unity guidance.
- [SIM] **Speed** do guia (em «More»). Lab `P.guide.speed`. Unity `falta` (gravada).
- [SIM] **Music + volume** (em «More»). Lab `P.guide.music`. Unity `falta`.
- [SIM] **Games on the tour** (em «More»). Lab `P.gdVisitor.prefs.games`. Unity `falta`.
- [SIM] **Quiz along the tour** (em «More»). Lab `P.prefs.rallyAlong`. Unity `falta`.
- [SIM] **Suggestions** (em «More»). Lab `P.prefs.suggest`. Unity `falta`.
- [SIM] **Mascot on / off** (em «More», só se a parede deixar). Lab `P.guide.mascot`. Unity fatia guide.
- [X] **Choose the guide** (outra mascote, SE-43). Só depois: o catálogo Unity tem 1 mascote. A linha 7.1 da parede é do U-GU7b. Unity já grava a escolha em `ts.guide.mascot`.
- [X] Captions do guia (`P.guide.captions`). Passa a ser a Captions única (secção 4, SE-19).
- [X] Tips stay until I tap them. Saiu (SE-34).
- [X] Azu's place (botão · esquerda · direita). Saiu (SE-34).
- [X] «Try asking» (lista de perguntas). É uma ajuda, não uma definição; fica no painel.

## 3 · A parede (Wall settings, o ⚙ da Home) · dono: Wall / ecrã RA
- [SIM] **Names on the wall**. Lab `P.prefs.labels`. Unity: chave `visitor.wall.labels` planeada (U-ST1); `falta` quem a leia.
- [SIM] **Arrows to places off the screen**. Lab `P.prefs.pointers`. Unity: o mesmo, `falta` quem a leia.
- [SIM] **Life on the tiles**. Lab `P.prefs.life`. Unity: o mesmo, `falta` quem a leia.
- [SIM] **Wall mini-map** (Auto · Always · Off). Lab `P.prefs.minimap`. Unity: o mesmo, `falta` quem a leia.
- [SIM] **The wall's photo, not the camera** (só em Settings, não no ⚙, AR-21). Lab `P.prefs.arOff`. Unity `falta`.
- [X] Barras de pormenor dos nomes e das setas. Vêm com o domínio LOD (SE-44).
- [X] O grupo «Later» (pormenor, vida, tempo na parede). Fica por fazer (SE-44).

## 4 · Som e movimento (Sound and motion) · dono: Services (sinais) + Média (legendas)
- [SIM] **Sounds** (sons da app). Lab `P.vis.sounds`. Unity `visitor.sounds`.
- [SIM] **Sound of the place** (sub-linha de Sounds). Lab `P.vis.ambience` (packs.js). Unity `falta`.
- [SIM] **Vibration**. Lab `P.vis.vibration`. Unity `visitor.vibration`.
- [SIM] **Captions** (uma só: vídeos, áudio e o guia; SE-19). CC no item; Lab `P.guide.captions`. Unity: a escolha é só do autor (`item.captions`); `falta` a do visitante (U-ST6).
- [SIM] **Reduce motion** (Phone · Reduced). Lab Settings › Sound; Unity `.motion`. Nunca escondida.

## 5 · A Média (escolhas lembradas: mudam-se no seu ecrã, Settings só as mostra) · dono: Média
- [SIM] **Captions** = a linha da secção 4.
- [X] **Speed** (1×) de vídeo e áudio. Muda-se no item e grava para todos (SE-26). Unity `falta` gravar (U-ST6). Aparece em Your visit › How you like to view (só leitura).
- [X] **On the wall ‖ On screen**. No item; gravada (MD-670). Unity `place.last` ainda não gravado: `falta`.
- [X] **Plan in 360°**. No 360 (MD-655). Unity `falta` gravar.
- [X] **Turn with the phone** (giroscópio do 360). No 360. `falta` gravar.
- [X] **Columns** da galeria. Na galeria. Unity `ColumnsPinned` só de sessão.
- [X] **Then and now: Slide ‖ Fade**. No item (MD-230).
- [X] Filtros da Média (tipos, «When»). São filtros, não definições (SE-10).
- [X] Captions no início, Speeds, Media opens por omissão. São do autor (1.2.12).

## 6 · A tua visita (Your visit) · donos: Services (packs), Geo, Find
- [SIM] **Downloads** (o pacote da visita: tamanho e estado). Lab Settings › Downloads; Unity `DownloadsView` (`falta` montar).
- [SIM] **Maps app** (Ask · Google · Apple…). Lab `P.prefs.maps` (geo-way.js). Unity `falta`.
- [SIM] **How you like to view** (só leitura: as escolhas da secção 5) + «Back to how the app starts». Unity `falta` (MD-653).
- [X] **List ‖ Map** dos resultados. Na pesquisa; Unity `ViewModeControl` (quando o autor liga `remember_last_view`).
- [X] Exploring together?. Saiu (SE-34).
- [X] Oferta do pacote antes da visita. Do autor (5.5).

## 7 · Ajuda e sobre (Help and about) · dono: AppShell / Services
- [SIM] **See the welcome again**. Lab Help.
- [SIM] **Show me tips and questions again**. Lab The guide → Help (SE-17).
- [SIM] **How to use the card**. Lab Help (guidance «howto»), quando o grupo está ligado.
- [SIM] **Privacy**. Lab Help. Unity: o consentimento existe (fatia consent).
- [SIM] **About** (créditos). Lab Help.
- [SIM] **New visitor** (pergunta no sítio, SE-03). Lab `services/slices.js`; Unity `VisitorReset` (`falta` a vista).
- [SIM] **Session code + version** (pé). Lab `services/study.js`; Unity fatia study (SU-01).

## 8 · Tu (You) · dono: AppShell
- [X] As fichas (Expert · Normal · Premium) não são novas definições: abrem a sua área (SE-20).
- [X] Números, My list. São memória, não definições.

## 9 · Memória e estado (nunca nas Definições; o Editor mostra «What the app remembers»)
- [X] Consentimento (fatia consent).
- [X] Estudo: adaptação, condição (fatia study).
- [X] Retomar média (MD-662).
- [X] O que o guia já contou (DC-347).
- [X] My list.
- [X] Pesquisas recentes (`TileStories.recent_searches`).
- [X] Estado local do cartão (`ts.card.*`).
- [X] Ajudas já vistas (`ts.guide.drag_home_shown`, guidance).
- [X] «Já disse uma vez» (`visitor.once.*`, SE-26).
- [X] Packs descarregados (fatia packs, fica no New visitor).

## 10 · Só do autor (Editor; nunca do visitante)
- [X] Que perguntas a entrada faz e quando (1.3.2 `askAudience` … `askInterests`).
- [X] As áreas das Definições e a sua ordem (1.3.3).
- [X] «Visitor may change» por área: Wall, Help, Language, Sound, Sound of the place (1.3.3, `settings.*`).
- [X] O kit da Média (1.2.12).
- [X] A mascote e as suas permissões (7.1; «Visitor may choose the guide», U-GU7b).

## Faltas (resumo)
- Unity sem dono gravado para:
  - a voz, a velocidade e a música do guia;
  - Games, Quiz e Suggestions;
  - Sound of the place, Maps app;
  - as 5 da parede;
  - Captions e Speed do visitante;
  - On the wall ‖ On screen, Plan, giroscópio.
- A maior parte resolve-se com o registo de escolhas do U-ST1; os leitores ficam com cada domínio.
- Interesses: falta quem os escreva em Unity fora da entrada.
- Vistas Unity em falta: Settings, Tu, Downloads montado, New visitor.
