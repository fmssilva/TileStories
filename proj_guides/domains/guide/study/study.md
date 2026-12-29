# Guia IA (Ask Azu) para os testes com utilizadores · estudo (29 Dez)
Objetivo: o Ask a responder **antes de 20 Jan** (semana de prontidão 18-24 Jan, estudo 25-31 Jan). Hoje o Ask não responde.
Fontes: `_guide.md`, `BOARD.md`, `TestEvidence/review_29dez/app.md`, `_3.6_Guide_Agent_Study.md` (estudo do agente, 3 Nov), `_6.0` (M5c, PUB, §9), `__Services_And_Keys.md`, `decisions/detail-card.md` (DC-333..367), `navbar/_navbar.md` (regra de uma mascote), código em `TileStories/Assets/Framework/Guide/` (só leitura), Lab `lab_src/src/agent/` (só ideias). Sem Unity.

---

## 1. O que existe e funciona

| Peça | Estado | Onde |
|---|---|---|
| Painel do Guia (cabeça, conversa, «Try asking», campo com micro) | ✓ desenha-se; ✗ conversa transparente, sobe a ~15 % do topo (teto é 40 %), cabeça errada (DC-342/362/365; print `review_29dez/img/app-03.jpg`) | `Guide/Runtime/Ask/Screen/GuidePanelView.cs`; casa: `AppShell/Runtime/Main/GuidePanelHost.cs` |
| Conversa por lugar (pergunta, fala, «mostrei-te») | ✓ guarda só nesta visita, máx. 40 linhas | `Guide/Runtime/Ask/GuideThread.cs` |
| Contexto do ecrã (ecrã, paragem, lugar, secção, bloco, média, visita, público, língua, `Here`) | ✓ regra pura, testada | `Guide/Runtime/Rules/Ask/AskContextRule.cs` |
| Perguntas sugeridas (bloco › secção › lugar › genéricas, máx. 3, nunca repete) | ✓ regra pura, testada | `Guide/Runtime/Rules/Ask/SuggestedAsksRule.cs`, `FitChipsRule.cs` |
| Oferta «pergunta-me» no cartão (uma por secção) | ✓ | `Guide/Runtime/Rules/Ask/GuideAskOfferRule.cs` |
| Azu a andar, casa, ao lado do lugar, um só Azu | ✓ (U-CL-GUIDE-WORLD) | `Guide/Runtime/Mascot/*`, `MascotPresence.cs` |
| Apontar um lugar na parede (moldura dourada, seta fora do ecrã) | ✓ para o lugar escolhido e alvos da parede | `Wall/Runtime/Panel/World/ChosenPlaceGuide.cs`, `WorldLayer.cs`, kit `TsShowFrame` |
| Mostrar no cartão / na Média (pistas `d:`, Mini «Showing you») | ✓ | `Guide/Runtime/Show/GuideShowDirector.cs`, `Rules/Show/ShowPathRule.cs` |
| Voz: clip gravado › Azure ao vivo frase a frase (cache) › só palavras | ✓ no Editor; ✗ nunca provado no tablet | `Guide/Runtime/Voice/GuideVoiceService.cs`, `LiveVoice.cs`, `LiveSpeechTransport.cs` (Azure REST, chave lida do cofre do aparelho) |
| Definições do visitante: voz (`guide.voice`), velocidade (`guide.speed`) | ✓ no registo único | `Guide/Runtime/GuideRegistrations.cs` |
| Modo offline declarado («ask», «voice») | ✓ só a declaração | `GuideRegistrations.cs:69-73` |
| Configuração do Ask em dados (`ask.answers_from` ai/search, `model`, `max_out` 400, `steps` 3, `timeout_s` 12, `cap` 40, `context`, `general`, `links`, `actions`, políticas por ferramenta) | ✓ campos existem; ✗ ninguém os lê | `Guide/Runtime/Data/GuideDocument.cs:160-205` (`AskSettings`) |
| Chave Anthropic | campo no painel dev, cofre Android; a chave **não foi criada** | `DevTools/Device/DevSettingsPanel.cs:325`, `Services/Runtime/Secrets/SecretStore.cs` |
| Pesquisa no aparelho (para o modo offline) | ✓ índice dos lugares | `Find/Runtime/Index/POISearchIndex.cs` |
| Voz para texto (perguntar falando) | ✗ no aparelho: `TranscriberFactory` devolve nada fora do Editor (o micro esconde-se) | `Find/Runtime/Screen/Search/TranscriberFactory.cs`, `Services/Runtime/Speech/ITranscriber.cs` |

**Onde o Ask parte e porquê.** `GuidePanelHost.cs:293`: `view.Asked += words => ...Threads.For(place).Asked(words)`. A pergunta é guardada na conversa e mais nada: não existe cliente de rede, nem prompt, nem leitura das respostas, nem chamada ao modelo. O único `thread.Said(...)` (`GuidePanelHost.cs:268`) é a fala de uma pista da visita guiada. O M5c (agente, ferramentas, voz da resposta, micro) nunca foi construído.

**O conteúdo de onde responde (medido hoje nos JSON):** LivingRoom 26 lugares, 5 com blocos de cartão, ~17 mil tokens de texto; Panorama (parede dos testes) 36 lugares, **1 com cartão**, ~1,5 mil tokens. A camada do tempo vive em `Apps/LivingRoom/Data/time.json` e, para o Panorama, em `proj_guides/_6.5_Panorama_Dev_Wall/` (213 lugares, ainda por integrar: `domains/time/integration_plan.md`). **Sem os textos PT + EN dos lugares do Panorama, o Ask só pode dizer «não sei».**

---

## 2. O Guia mínimo para os testes

| Capacidade | Como | Dono |
|---|---|---|
| Responder sobre os lugares a partir do conteúdo da parede | uma «biblioteca» por parede (textos do cartão, legendas e créditos da média, paragens do tempo, cada pedaço com id) num bloco do prompt em cache; o contexto do ecrã (`AskContext`) vai com a pergunta; uma chamada por pergunta, no máximo 2 passos | Guia (`AskTurnRule`, novo, puro) + servidor |
| Perguntas sugeridas | já existe; depois de uma resposta, o modelo devolve até 2 seguimentos (chips) | Guia (`SuggestedAsksRule`) |
| Voz ligada ou desligada | a resposta vai para `Voice.Say(..., SpeechKind.Answer)` (já existe); desligada = só palavras; sem voz em 1,5 s aparece o aviso «no voice» (já existe) | Guia (`GuideVoiceService`) |
| Apontar um lugar na parede | ferramenta `show_place(place_id)` → o mesmo caminho da moldura (`ChosenPlaceGuide` / `WorldLayer`) e o Azu vai ao lado; `show_block(block_id)` → `GuideShowDirector`. O painel dobra no Mini «Showing you» (DC-348/363) | Parede + Guia (só chamam) |
| Offline | sem rede ou fora do tempo (primeira palavra > 2,5 s, corte a 8 s): «Não consigo chegar à internet; encontrei isto na app» + cartões de ligação da pesquisa local | Find (`POISearchIndex`) |
| Segurança: crianças | o público (`fun`/`expert`) entra no prompt; frases curtas; nunca pede dados pessoais; fora do tema volta à parede com gentileza; limite por sessão (`cap` 40) | servidor (prompt) + Guia |
| Segurança: não inventar história | responde só da biblioteca; datas, nomes e números só da biblioteca; sem resposta → «não sei» + ligações; o servidor apaga citações com id inexistente | servidor + `AskTurnRule` |
| Fontes mostradas | cada resposta acaba com uma linha «De: <lugar · bloco>» que abre o sítio; conhecimento geral (se ligado) leva a etiqueta «conhecimento geral» | kit (peça nova, ver §3) |

Fica de fora até depois dos testes: foto da câmara para o modelo, conversa por voz contínua, `make_route`, `start_tour` pelo agente, M5b, painel de contexto GU1 completo (lista «In view», folha ⚙, perguntas aos poucos, histórico).

---

## 3. Arquitetura nas 6 dimensões

### Desenho / kit (os clientes não escolhem aspeto)
- O painel do Guia passa a ser feito só de peças do kit, criadas **sem argumentos de aspeto** (só conteúdo e ações): cabeça = `TsTopBar` com avatar; balões = `TsBubble` (`Components/Talk`); chips = `TsChip`; campo = `TsField`; superfície = a do kit.
- Hoje o painel passa opções de aspeto: `new TsField("search", …) { Lift = "raised", Context = "chrome" }` e `TsIconButton(…, "glass", "s", …)` em `GuidePanelView.cs:98-128`. Isto é o padrão que a U-KIT-ONE-LOOK proíbe. Sai na limpeza.
- Peças que faltam no kit (entram primeiro no kit, com demo na tab App e valor por omissão decidido lá): **linha de fonte** (`TsSourceLine`: «De: …», toque abre; variante «conhecimento geral») e **cartão de ligação** (pode ser `TsListRow` com miniatura, se a demo o aceitar). Estado «a responder…» (três pontos no balão) = estado do `TsBubble`.
- Botão do Guia: a regra de uma mascote (`navbar/_navbar.md`) já vale: com o Azu no ecrã o botão mostra ✦; sem ele, a cara do Azu. Dono: kit/Nav, não o Guia.
- Dívida do kit no Guia: 18 linhas na baseline (`tools/kit_lint.baseline` 106-110, 223-235): cabeça → `TsTopBar`, `GuidePanel.uss` sai, `GuideStrip`/`TourCaption` como subclasses do kit.

### Donos do código
| O quê | Dono | Onde (novo = ★) |
|---|---|---|
| Transporte (POST com SSE, cancelar, tempo) | Services | ★ `Services/Runtime/Net/AskTransport.cs` (seam como `ILiveSpeechTransport`; os testes dão uma resposta gravada) |
| Turno do Ask: contexto → pedido; eventos → linhas, citações válidas, ações válidas | Guia | ★ `Guide/Runtime/Rules/Ask/AskTurnRule.cs` (puro, EditMode) |
| Cliente do Ask (estado: a pensar, a responder, falhou, offline) | Guia | ★ `Guide/Runtime/Ask/AskClient.cs` |
| Ligação painel → cliente → conversa → voz | AppShell | `AppShell/Runtime/Main/GuidePanelHost.cs` (troca a linha 293) |
| Ferramentas da app (`show_place`, `show_block`, `show_links`) | Guia | ★ `AskToolRegistry` (o nome já está no `_6.0`), executa pelos donos existentes |
| Biblioteca da parede (gerada) | Guia, Editor | ★ menu do Editor «Guide › Build the Ask library» → `ask_library.<wall>.json` (ids estáveis, hash) |
| Servidor (proxy) | fora do Unity | ★ `server/ask-proxy/` (Cloudflare Worker): `/ask` (Claude), `/voice-token` (token Azure de 10 min), token de sessão, limites, teto de gasto |

### Linhas do Editor (tab 7 Guia, 7.5 «Ask the mascot»; as linhas já existem nos dados)
- **Persona** (nova, 7.5 › «Who answers»): nome, tom por público (`fun` / `expert`), frases máx., o que nunca faz; texto só de leitura do prompt final.
- **Fontes** (7.5 › Knowledge, existe): «App context», «General knowledge» (+ etiqueta), «Photo» (desligado nos testes); botão «Build the Ask library» com o tamanho em tokens e o hash; aviso quando um lugar dos testes não tem texto numa língua.
- **Limites** (7.5 › The engine, existe): modelo, resposta mais longa, passos, tempo, perguntas por sessão; política por ferramenta (`auto` / `suggest` / `confirm` / `off`).
- **Servidor** (nova, 7.5 › «Where it answers»): o endereço do proxy (nunca uma chave). Seguir a skill `editor-rows`.

### Dados (o que alimenta o Guia)
- Por lugar: `name`, `summary`, blocos do cartão (textos por língua e público, `asks`), média (legenda, ano, crédito), paragens do tempo do lugar.
- Por parede: zonas, `time.json` (eixos, destaques como o terramoto).
- `guide.json › ask` (já existe). Nenhuma chave em dados (regra já escrita em `GuideDocument.cs:9`).
- **Dependência forte:** os textos PT + EN dos lugares do Panorama (pista P do `_6.0`) e a integração do tempo do Panorama.

### Definições do visitante (registo único)
- `guide.voice` (recorded / phone) e `guide.speed`: já existem; a resposta lê-as.
- Língua: a da app (`AppWords.Language`); o Ask responde nessa língua.
- Nova chave proposta: `guide.ask_voice` (falar as respostas: on / off), para quem quer ler em silêncio sem desligar a voz da visita. Alternativa: usar só o mudo do Mini. Ver decisão D5.

### Navegação
- O Ask vive no painel do Guia com teto de 40 % (DC-342/362); nunca página inteira; a parede fica à vista (DC-337).
- «Show me on the wall» → o painel dobra no Mini do Guia; ‹ do Mini volta à conversa (DC-363); o caminho (`PathPage`) não ganha páginas por respostas.
- Um link de fonte abre o lugar/bloco pelo caminho normal (cartão, Média) e ‹ volta à conversa como estava.

### Chaves só no servidor (muda o `_6.0` §9)
- O `_6.0` §9 e o M5c dizem «chaves no tablet até Fevereiro (PUB)». Este estudo propõe trazer **o mínimo do PUB para antes dos testes**: o tablet guarda só o endereço do proxy e um token de teste; Claude e Azure ficam como segredos do Worker. O painel dev deixa de pedir as chaves (passa a «Ask server: ligado / desligado»).
- Voz: o tablet pede ao proxy um token Azure de curta duração (`issueToken`, 10 min) e fala com o Azure com esse token; a chave Azure nunca sai do servidor.
- Limites: por token de sessão e por dia; teto de gasto na consola Anthropic; o servidor não guarda perguntas fora do estudo (o registo do estudo já está na app, com consentimento).

### Fornecedores e custo para ~20 participantes
Conta: 20 pessoas × ~10 perguntas = 200 perguntas nos testes; mais ~1500 em desenvolvimento, avaliação e ensaio = ~1700. Uma pergunta ≈ 2 passos, ~20 mil tokens de biblioteca em cache + ~3 mil sem cache + 400 de saída.

| Opção | Preço por 1M tokens (entrada / saída) | ≈ por pergunta | ≈ total (1700) | Notas |
|---|---|---|---|---|
| **Claude Haiku 5.5** (`claude-haiku-5-5`, o id já em `guide.json`) | 0,10 / 0,50 USD; leitura de cache ≈ 0,1× | ~0,001 USD | **~2 USD** | rápido; tem de passar a avaliação PT-PT |
| Claude Sonnet (`claude-sonnet-5-6` é o atual; os docs do projeto dizem `claude-sonnet-5-5`, mesmo preço) | 2 / 10 USD; cache 0,20 | ~0,02 USD | ~35 USD | qualidade superior; mais lento |
| Gemini 3.1 Flash-Lite (preço do estudo de 3 Nov, por confirmar) | 0,25 / 1,50 | ~0,0025 | ~4 USD | no espaço europeu só o nível pago é permitido; voz do Azu continua Azure |
| gpt-5-mini (idem, por confirmar) | 0,25 / 2,00 | ~0,003 | ~5 USD | mais um fornecedor e mais um contrato para a ética |
| Voz: Azure F0 | grátis até 0,5 M caracteres/mês | — | testes ≈ 0,07 M | já ativo; a cache evita repetir |
| Servidor: Cloudflare Worker (nível grátis) | — | — | 0 | o `_3.6` já o escolheu; Azure Function é a alternativa |

**Recomendação:** Claude Haiku 5.5 por omissão, Sonnet como reserva só se o Haiku falhar a avaliação PT-PT (50 perguntas, PT + EN, adultos e crianças). Um só fornecedor = um só nome no consentimento (já diz «Claude»). Preços dos modelos Claude: tabela de 10 Dez; os outros vêm do `_3.6` (3 Nov) e não foram verificados agora.

---

## 4. Rondas, por ordem, até 20 Jan

| # | Ronda | O quê | Tamanho | Unity | Quando | Depende de |
|---|---|---|---|---|---|---|
| 1 | **U-GUIDE-PROXY** | Worker `/ask` (Claude, SSE, prompt com persona + regras + biblioteca em cache), `/voice-token`, token de sessão, limites, teto de gasto; testes do servidor com respostas gravadas | S | não | 30 Dez-3 Jan | chave Anthropic criada por ele (D1, D2) |
| 2 | **U-GUIDE-EVAL** | 50 perguntas PT + EN (adulto, criança, fora do tema, armadilhas «inventa uma data») e o guião que as corre no proxy; relatório Haiku vs Sonnet | S | não | 2-5 Jan | 1; textos do Panorama (ou LivingRoom como ensaio) |
| 3 | **U-GUIDE-ASK-KIT** | peças novas no kit com demo e omissão: `TsSourceLine`, cartão de ligação, estado «a responder» do `TsBubble`; o painel do Guia só com peças do kit, sem argumentos de aspeto; superfície opaca e teto 40 %; cabeça «Answering you…»; limpa as 18 linhas da baseline | M | sim | 6-8 Jan | **U-KIT-DEMO-SHEET → U-KIT-ONE-LOOK → U-KIT-GLASS-SEEN** (a superfície do painel e a regra «sem argumentos» vêm daí) |
| 4 | **U-GUIDE-ASK-1** | `AskTransport`, `AskTurnRule`, `AskClient`; `GuidePanelHost` liga pergunta → resposta → conversa → voz; citações e fontes; offline por `POISearchIndex`; biblioteca gerada pelo menu do Editor; linhas do Editor (persona, fontes, servidor); painel dev sem chaves | M | sim | 8-11 Jan | 1, 3 |
| 5 | **U-GUIDE-ASK-SHOW** | `AskToolRegistry` com `show_place` / `show_block` / `show_links`, ids validados, dobra no Mini «Showing you», o Azu vai ao lado | S | sim | 12-13 Jan | 4 |
| 6 | **Tablet (quinta 14 Jan)** | sessão no aparelho: rede da sala, primeira palavra, voz das respostas, offline, criança | — | build | 13-14 Jan | 4, 5; regras `device-session` |
| 7 | **U-GUIDE-MIC** (opcional) | perguntar falando: backend Android do `ITranscriber` (plugin), pedido de micro e caminho «recusado» | S/M | sim | 15-16 Jan | D6 |
| 8 | **U-GUIDE-FIX** | correções da sessão 14 Jan e da avaliação | S | sim | 16-19 Jan | 6 |

**Riscos:**
- O dono único do Unity: as rondas 3-5 e 7-8 competem com marcadores, regiões e vida da parede, que o BOARD põe antes do Guia IA.
- Os textos do Panorama: sem eles, a avaliação 2 corre sobre a LivingRoom e o Ask nos testes diz «não sei».

---

## 5. Decisões para ele (cada uma com recomendação)

- **D1 · Chaves só no servidor já para os testes (traz o mínimo do PUB de Fevereiro para Janeiro).** Rec.: **sim**, Cloudflare Worker grátis; o tablet nunca guarda as chaves de Claude nem de Azure. Muda o `_6.0` §9.
- **D2 · Criar a chave Anthropic e um teto de gasto.** Rec.: criar já, com teto de 20 USD/mês (os testes custam ~2 USD com Haiku).
- **D3 · Modelo.** Rec.: **Claude Haiku 5.5**; Sonnet só se o Haiku falhar a avaliação PT-PT. Confirmar o id do Sonnet: os docs dizem `claude-sonnet-5-5`, o atual é `claude-sonnet-5-6` (mesmo preço).
- **D4 · Conhecimento geral fora da biblioteca.** Rec.: **desligado para crianças**; nos adultos ligado, mas com a etiqueta «conhecimento geral» e nunca com datas, nomes ou números que não estejam na biblioteca.
- **D5 · Falar as respostas.** Rec.: sim, por omissão, com a voz do Azure da visita; desliga-se com o mudo do Mini. Sem chave nova nas Definições até depois dos testes.
- **D6 · Perguntar falando (micro) nos testes.** Rec.: **não nos testes**; só escrever e tocar nas perguntas sugeridas. O micro traz mais um pedido de autorização, mais um texto de consentimento e outro risco no tablet.
- **D7 · Ordem do Unity.** Rec.: as rondas 3-5 do Guia (6-13 Jan) entram logo depois da limpeza do kit e antes de U-MARK-PLACE / U-WL-STAGE. Se não couber tudo, os marcadores e a vida da parede vão a seguir aos testes, e o Ask fica.
- **D8 · Conteúdo dos testes.** Rec.: fechar os textos PT + EN dos lugares do Panorama até 5 Jan, para a avaliação correr sobre a parede verdadeira.
- **D9 · O que fica fora até depois dos testes.** Rec.: a foto da câmara para o modelo, o painel de contexto GU1 completo, o M5b e os percursos pelo agente.
