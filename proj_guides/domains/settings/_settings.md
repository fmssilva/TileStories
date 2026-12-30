# Definições · plano por rondas (v2, 30 Dez)
As escolhas do visitante (o 5.º eixo de cada ronda): um só dono, um registo de chaves, uma página de Definições, uma casa no Editor para os valores por omissão.

**Este é o único doc das Definições.** Decisões (SE-xx) vivem em `_4.2_TileStories_Lab/design_review/decisions/settings-explore-you.md`; aqui só o que está em vigor, com o seu ID. A lista de chaves é o `keys.md` (gerado do registo por `tools/settings_catalog.py`); a tabela de referência no fim fica como a decisão de origem.

**Cores:** <b style="color:#1d4ed8">Decidido</b> = pelo developer (id ou data) · <b style="color:#b91c1c">Aberto</b> · <b style="color:#15803d">Rec.</b> = a recomendação.

**O fluxo do visitante:** 1) ⚙ na Home (definições da parede) ou no painel do Guia › 2) painel junto ao ⚙ com as escolhas da área + «All settings» › 3) «All settings» abre a página com essa área aberta e rolada até ela › 4) muda a escolha: vale logo e fica gravada › 5) «New visitor» (Help and about) pergunta no sítio e limpa as fatias profile e prefs.

## Ronda U-SET2 · Editor e leitores (M, aberta)
- Faz: 1.3.3 › Defaults, F12; os leitores do Guia e do Find. Prova: testes de linha + 1 clique real por tipo.
- <b style="color:#b91c1c">Aberto (revisão 29 Dez):</b> cerca de 17 chaves sem leitor (Guia, Parede, música). <b style="color:#15803d">Rec.:</b> cada uma ganha leitor na ronda do seu domínio.
- **Decidido 22 Dez (E-A):** os valores por omissão em App › 1.3 Screens › 1.3.3 Settings and You › Defaults, uma linha por chave; a chave com casa melhor (1.1, 1.2, 1.2.9, 8.1) mostra o valor e liga para lá. Assim cada valor muda-se num só sítio.
- **Entrada + Definições juntas na tab App** (22 Dez): 1.3.2 Start and first run (as perguntas da entrada) e 1.3.3 Settings and You (áreas, ordem, «may change», Defaults) ficam lado a lado em 1.3 Screens: o developer vê ali as páginas da app e os valores por omissão de cada escolha.
- **Uma linha por tipo de chave** (skill `editor-rows`): bool = interruptor · choice até 4 = segmentado, mais = menu · int = stepper com o intervalo · float = a lista de opções · list = chips. Cada linha mostra o por omissão; âmbito wall = a célula da parede («a parede ganha, repor herda», como o 1.2.9); o interruptor «Visitor may change» onde o 1.3.3 já o tem (`settings.language`, `settings.ambience`).
- **Dados:** `app/screens.json` `settings.defaults {id: value}` (o AppShell já é dono de `D.app.settings.*`); a substituição por parede no documento da parede (a U-SET2 escolhe o ficheiro com o líder da Parede). O AppShell entrega ambos ao serviço.
- **Só do autor, nunca do visitante:** que perguntas a entrada faz e quando (1.3.2); as áreas das Definições e a ordem (1.3.3); «Visitor may change» por área (Wall, Help, Language, Sound, Sound of the place); o kit da Média (1.2.9); a mascote e as suas permissões (7.1); a língua com que a parede abre (8.1); a oferta do pacote antes da visita (5.5); `container.reduce_motion` (sai, F12).
- Uma linha só de leitura «What the app remembers» (fatias de memória, não chaves).
- **Movimento** (<b style="color:#1d4ed8">decidido 22 Dez, F12</b>):
  - **Decidido 22 Dez (F12):** o interruptor «Reduce motion» do Cartão sai; passa a valer o nível de movimento da parede (`MotionRule`), uma só fonte.
  - **Decidido 22 Dez:** o visitante muda-o nas Definições: a chave `motion.reduce` passa a 3 valores, **Full · Calm · Reduced** (o do telemóvel por omissão). Calm é hoje só do autor; passa a poder ser escolhido pelo visitante.
  - Fica fora das chaves: `container.reduce_motion` do `card.json` (sai; o Cartão lê `MotionRule`, e `PoiCardHost.ReduceMotionShown` e `AppMediaHost.cs:391` seguem); Calm/Follow do 1.2.7 continua a ser do autor.
  - Já construído: o campo `reduce_motion` do cartão foi apagado e o cartão lê só o `UiMotion` (U-CL-CARD-MOTION); a linha do Editor passou à 1.5.

## Ronda U-SET3 · a página de Definições (M, aberta; depois da U-SET2)
![página A, ST1c](../../_4.2_TileStories_Lab/design_review/st1s/st1c_03_page_A.jpg)
![botão «All settings»](../../_4.2_TileStories_Lab/design_review/st1s/st1c_01_all_settings_button.jpg)
![o fluxo](../../_4.2_TileStories_Lab/design_review/st1s/st1c_09_flow.jpg)
- A ronda parte da maqueta `_4.2_TileStories_Lab/design_review/st1_settings.html` (ST1c, ST1b, ST1; prints em `design_review/st1s/`), com as peças do kit de hoje; prints nos 4 looks; inclui «New visitor».
- <b style="color:#b91c1c">Aberto (revisão 29 Dez):</b> as Definições não abrem (só aparece a parede): a página ainda não existe (`TestEvidence/rounds/U-APP-TOUR/tour_entry.jpg`). <b style="color:#15803d">Rec.:</b> depois dos inquéritos ou com eles, antes do estudo.
- **Uma só página** (SE-30, SE-39): «Most used» no topo (a entrada em pequeno, SE-49), depois as áreas que abrem no sítio, uma de cada vez. Abrir as Definições a partir de um sítio da app = essa área aberta, as outras fechadas, **e a página rolada até ela** (22 Dez: o rolar fica decidido).
- **Conteúdo** (por área; cada linha = uma chave do §6):
  - «Most used» (a entrada em pequeno, SE-49): Style · Light/Dark/Phone · How long · How I talk · Language (só com 2+ línguas).
  - Look and reading: Style, Light or dark, Text size (nunca escondida), Language.
  - Your visit: How long, How I talk, What you like, What I include (secções que o lugar tem, lidas do `CardNavModel`, DC-361), Downloads, Maps app, «How you like to view» (só leitura: as escolhas da Média, MD-653) + «Back to how the app starts».
  - Guide settings: Voice, Tips, Speed, Music, Games on the tour, Quiz along the tour, Suggestions, Mascot on/off (só se a parede deixar).
  - Wall settings: Names on the wall, Arrows to places off the screen, Life on the tiles, Wall mini-map, The wall's photo (só nas Definições, não no ⚙, AR-21).
  - Sound and motion: o §4 e o §5, mais Captions.
  - Help and about: See the welcome again, Show me tips and questions again (SE-17), How to use the card, Privacy, About, New visitor (pergunta no sítio, SE-03; `VisitorReset`), código de sessão + versão (pé; fatia study, SU-01).
  - Escolher o guia (SE-43): só quando a parede deixa (7.1 «Visitor may choose the guide», U-GU7b).
  - **Tu** (AppShell): as fichas abrem a sua área (SE-20), não são definições novas; números e My list são memória.
- ⚙ só na Home (definições da parede) e no painel do Guia (SE-27..29, 36, 37); painel junto ao ⚙ com «All settings».
- **Maqueta existe** (22 Dez, corrige o plano): `_4.2_TileStories_Lab/design_review/st1_settings.html` (ST1c, ST1b, ST1) e prints em `design_review/st1s/`. A U-SET3 parte dela (as peças passam a ser as do kit de hoje).
- **Som e vibração** (área nova, <b style="color:#1d4ed8">decidido 22 Dez</b>):
  - **Decidido 22 Dez:** o visitante regula por canal: **voz** (Guia e vídeos com voz), **música do lugar** (ambiente durante a visita; hoje `guide.music_volume`), **efeitos** (sons do kit) e **vibração** (ligada/desligada + força). O autor dá os valores por omissão (1.4 Sound and haptics); o visitante só ajusta.
  - Código: cada canal tem um só sítio que multiplica o volume (efeitos: dentro de `UiCueService.Play`, preparado na U-KIT-MOTION-1; voz e música: nos seus donos de reprodução). Chaves novas no registo: `sound.voice_volume`, `sound.music_volume` (substitui `guide.music_volume`), `sound.effects_volume`, `sound.haptic_strength`.
  - Captions é uma só (SE-19; `sound.captions`). «Sounds» = `sound.cues`; «Sound of the place» = `sound.place`, sub-linha dos sons.

## Construído · U-SET1, o registo (45a3202, 22 Dez)
- **Decidido 22 Dez:** um dono global em Services: `SettingKey` + `SettingsRegistry` (puro) + `SettingsService` + `AppSettings`; cada domínio declara as suas chaves (`<D>Registrations.Register(SettingsRegistry)`), compostas no AppShell ao lado de `AppSaveSlices`; o `keys.md` legível é gerado por `tools/settings_catalog.py` (Q2 = A). Os domínios só leem e escrevem chaves, por ids `const string`; nunca nomeiam uma chave de gravação.
- **Chave** = id (`área.nome`), dono que lê, área, tipo (bool · choice · int · float · list), opções ou limites, por omissão, âmbito (visitor · wall · app), fatia, linha do Editor, chaves antigas (lidas uma vez). Valor em vigor = escolha do visitante (só âmbito visitor) ?? por omissão da parede (só âmbito wall) ?? por omissão da app (Editor) ?? por omissão da framework. `""` = esquecer. Estudo com Adaptive desligado ignora só as chaves da fatia profile (`profile change` fica o seu evento).
- **Fatias** (as duas de Services; ambas limpas pelo New visitor): `profile` (8 chaves, `ts.profile.<campo>`, sem mudar) e `prefs` (as outras, `ts.prefs.<id>`; versão 1 → 2 com um `SliceFileStore.Step` para os renomeados). Sem fatia nova de escolhas. `ProfileService` continua a resolver aspeto, guia e movimento, mas lê e escreve pelo serviço.
- **Migração:** `visitor.sounds` e `visitor.vibration` (prefs) → `sound.cues` e `sound.vibration` (passo da v2); `ts.guide.mascot` → `guide.mascot` e `TileStories.last_result_view` → `find.view` (chaves antigas, lidas uma vez e removidas); a memória da Média (colunas, legendas, velocidade, then-now, giroscópio) passa a ler a chave ao abrir e a escrever ao mudar; `VisitorVoice` passa a vir do serviço; as 17 chaves sem leitor declaram-se com o por omissão e cada domínio escreve o seu leitor.
- **Memória não é definição** (21 Dez): página, scroll, secção, ponto, tempo = estado da página no router (NB-60..84). A posição de retoma da Média = memória numa fatia `media` própria (`ts.media.resume.<id>`, MD-662; Q4 sim); só `media.resume_ask` é chave do autor.
- **Legendas:** uma só chave `sound.captions` para vídeo, áudio e Guia (SE-19), por omissão a do 1.2.9 (Q6 sim).
- **Guarda** (`tools/settings_lint.py`, na `round_check`, sem Unity): `DeviceStateStore` só em `Services/Runtime/{Saves,Settings,Profile}` e numa lista só a encolher dos donos de memória; nenhum literal `ts.prefs.`/`ts.profile.`/`visitor.` fora de `Services/Runtime/Settings`; cada id pedido a `AppSettings.Service` está declarado; `settings_catalog.py --check` (o `keys.md` fresco). Testes EditMode `SettingsRegistryTests`: cada chave pertence a uma fatia, nenhuma duas vezes, por omissão válido pelo tipo, o New visitor limpa-a, cada linha do Editor existe em `EditorIndex.json`.

## Referência · tabela de chaves (39 na decisão; 40 no registo da U-SET1)
Âmbito: **V** visitante · **P** pode variar por parede · **A** só autor. Leitor = quem lê; «(depois)» = sem leitor em Unity hoje, cada domínio escreve o seu na sua ronda. `[SIM]` entra nas Definições; `[X]` muda-se no seu ecrã (o visitante só as vê, lidas) ou é do autor.

| id | tipo | por omissão | âmbito | linha do Editor | quem lê | |
|---|---|---|---|---|---|---|
| look.theme | choice (temas da parede) | o da parede | V P | 1.2 Styles, mostrado em 1.3.3 | ProfileService | [SIM] |
| look.mode | choice (light · dark · phone) | phone | V P | 1.2 | ProfileRule | [SIM] |
| look.text | choice (phone · s · m · l · xl) | phone | V | 1.3.3 Defaults | TextStepRule | [SIM] |
| look.lang | choice (línguas da parede · phone) | Opens in (8.1) | V P | 8.1 Opens in | LanguageRule | [SIM] |
| guide.audience | choice (1.1) | o do 1.1 | V | 1.1 Profiles | ProfileRule, células | [SIM] |
| guide.length | choice (quick · normal · deep) | o do 1.1 | V | 1.1 Profiles | ProfileRule | [SIM] |
| guide.interests | list (1.1) | vazio | V | — | Guia | [SIM] |
| guide.voice | choice (recorded · phone) | recorded | V | 1.3.3 Defaults | GuideVoiceResolver | [SIM] |
| guide.speed | float (0.75 · 1 · 1.25 · 1.5) | 1 | V | 1.3.3 Defaults | GuideVoiceResolver | [SIM] |
| guide.tips | choice (all · essentials · off) | all | V | 1.3.3 Defaults | Guia, guidance (depois) | [SIM] |
| guide.music | bool | off | V | 1.3.3 Defaults | Guia (depois) | [SIM] |
| guide.games | bool | on | V | 1.3.3 Defaults | Guia, visita (depois) | [SIM] |
| guide.quiz | bool | off | V | 1.3.3 Defaults | Guia, visita (depois) | [SIM] |
| guide.suggest | choice (visit · looks · off) | visit | V | 1.3.3 Defaults | Guia (depois) | [SIM] |
| guide.mascot_on | bool | on | V P | 7.1 | Guia | [SIM] |
| guide.mascot | choice (catálogo) | a da parede | V P | 7.1 | MascotProfile | [X] só depois (SE-43) |
| wall.labels | bool | on | V P | 1.3.3 Defaults | rótulos da Parede (depois) | [SIM] |
| wall.pointers | bool | on | V P | 1.3.3 Defaults | EdgeGuide da Parede (depois) | [SIM] |
| wall.life | bool | on | V P | 1.3.3 Defaults | vida da Parede (depois) | [SIM] |
| wall.minimap | choice (auto · always · off) | auto | V P | 1.3.3 Defaults | Parede (depois) | [SIM] |
| wall.photo | bool | off | V | 1.3.3 Defaults | RA da Parede (depois) | [SIM] |
| sound.cues | bool | on | V | 1.4 Sound and haptics | UiCueService | [SIM] |
| sound.place | bool | on | V P | 1.3.3 (`settings.ambience` = pode mudar) | mistura de áudio (depois) | [SIM] |
| sound.vibration | bool | on | V | 1.4 | UiCueService | [SIM] |
| sound.voice_volume | float 0..1 | 1 (U-SET1) | V | 1.4 | reprodução de voz (Guia, vídeos) | [SIM] |
| sound.music_volume | float 0..1 | 0.8 (22 Dez) | V | 1.4 | reprodução da música do lugar | [SIM] |
| sound.effects_volume | float 0..1 | 1 (U-SET1) | V | 1.4 | `UiCueService.Play` | [SIM] |
| sound.haptic_strength | float 0..1 | 1 (U-SET1) | V | 1.4 | UiCueService | [SIM] |
| sound.captions | bool | on | V | 1.2.9 › Item page › Captions at start | VideoPiece, AudioPiece, Guia | [SIM] |
| motion.reduce | choice (full · calm · reduced) | o do telemóvel | V | — | ProfileRule → MotionRule | [SIM] |
| media.columns | int 1..6 (0 = o do autor) | 0 | V | 1.2.9 › Gallery › Columns | MediaGalleryPage | [X] |
| media.speed | float (0.5 · 1 · 1.25 · 1.5 · 2) | 1 | V | 1.2.9 › Item page › Speeds | ItemPlayback | [X] |
| media.compare | choice (slide · fade) | slide | V | 1.2.9 | then-now do MediaItemPage | [X] |
| media.gyro | bool | off | V | 1.2.9 | PanoramaPiece | [X] |
| media.plan360 | bool | on | V | 1.2.9 | PanoramaPiece (B2) | [X] |
| media.place | choice (wall · screen) | screen | V | 1.2.9 (linha a juntar, B2) | MediaItemPage (B2) | [X] |
| media.resume_ask | choice (ask · go_on · from_start) | ask | A P | 1.2.9 › Item page › Ask to continue (linha a juntar, B2) | retoma da Média (B2) | [X] |
| visit.maps | choice (ask · google · apple · phone) | ask | V | 1.3.3 Defaults | Geo (depois) | [SIM] |
| find.view | choice (list · map) | a vista do autor | V | Find (`remember_last_view` fica o interruptor do autor) | ViewModeControl | [X] |

Os `[X]` da Média e de `find.view` mudam-se no seu ecrã e gravam para todos (SE-26); as Definições só os mostram («How you like to view»). Velocidade de vídeo e áudio, On the wall ‖ On screen, Plan in 360°, giroscópio, Columns, Slide ‖ Fade ainda não se gravam em Unity (U-ST6, B2).

## Referência · fora das chaves
- **Saiu:** «Exploring together?», «Tips stay until I tap them», «Azu's place» (SE-34); as barras de pormenor dos nomes e das setas e o grupo «Later» (domínio LOD, SE-44); a Captions própria do guia (passa a `sound.captions`).
- **Não é definição:** filtros da Média e da Pesquisa (SE-10), «Try asking» (ajuda do painel), Then and now no item, os valores por omissão do autor da Média (1.2.9).
- **Memória** (nunca nas Definições; o Editor mostra «What the app remembers»): consentimento, estudo (adaptação, condição), retoma da Média (MD-662), o que o guia já contou (DC-347), My list, pesquisas recentes (`TileStories.recent_searches`), estado local do cartão (`ts.card.*`), ajudas já vistas (`ts.guide.drag_home_shown`, guidance), «já disse uma vez» (`visitor.once.*`, SE-26), packs descarregados (ficam no New visitor).

## Apêndice · estado e plano antigos (até 29 Dez)
| Bloco | O quê | Unity | Próxima ronda |
|---|---|---|---|
| Registo | chaves, serviço, guarda, migração | ✓ U-SET1 (40 chaves; `settings_lint` na `round_check`) | U-SET2 (leitores do Guia e Find) |
| Editor | 1.3.3 › Defaults | ✗ | U-SET2 |
| Página | Definições + «New visitor» | ✗ | U-SET3 |
| Som e vibração | volumes por canal, vibração | chaves ✓ (efeitos e força da vibração lidos em `UiCueService`; voz e música sem leitor) | U-SET3 (página) |

| # | Ronda | Faz | Prova no fim | Estado |
|---|---|---|---|---|
| 0 | U-SET-DOC (S, só docs) | este doc | `round_check` | feita |
| 1 | U-SET1 · o registo (L) | §1 + as chaves de som do §4 | testes EditMode, `round_check` | feita 22 Dez (falta o commit do Architect) |
| 2 | U-SET2 · Editor e o resto (M) | §3: 1.3.3 › Defaults, F12 | testes de linha + 1 clique real por tipo | depois da 1 |
| 3 | U-SET3 · a página (M) | §2 pela maqueta `st1_settings.html` (ST1c) + «New visitor» | prints nos 4 looks | depois da 2 |
