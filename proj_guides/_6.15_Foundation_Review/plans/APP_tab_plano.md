# Plano Unity · APPU · Tab App e elementos globais → entrada até ao ecrã RA → topo do Editor
Estado: **para confirmares** (pedido de 06 dez). Nada de código antes do teu OK. Tudo no Unity só depois da sessão de segunda (7 dez); o passo A0 é fora do Unity e pode ir já.

## Em resumo
- O Unity tem o tema da M2.0 (anterior à V7a): sem catálogo de estilos, sem paletas, sem materiais, sem papéis de efeito por estilo. O Lab avançou 8 rondas (V7a → V7h1).
- A exportação do tema está partida: `export_lab_theme.js` cai em `themeOption('style', …)` (linha 64; os estilos passaram a `D.theme.styles`, chaves `glass`/`balloons`). Reproduzido hoje numa cópia. Os efeitos exportam bem (`effects.json` igual ao do Lab: 42 + 18 + 9 presets, 14 papéis, 6 modelos).
- Diferença medida Lab → Unity: +59 tokens novos, 17 que saem, 54 cores de paleta, 2 estilos, 8 materiais com opções, 3 botões que saem (`style`, `glass`, `cards`).
- A entrada já existe no Unity, na ordem da L3g (M2b2, M2b3, M2bE): falta só vestir. O ecrã RA quase não existe: há o motor dos estados RA (M3c), a dica e a parede plana; faltam a barra, a linha de cima, o botão RA, o Mini, a cápsula, o painel do guia e o Azu a flutuar.
- O topo do Editor no Unity é o de antes da E1: a configuração da cena e o rig no topo, as preferências dentro da barra de âmbito, sem Pré-visualização do telemóvel e sem a dobra Preferências.
- Ordem: A0 exportação → A motor do tema → B motor do ecrã RA → peles (depois das tuas páginas) → C topo do Editor (só Editor, em paralelo com B).

## O que já existe
| Parte | Unity (Framework/) | Lab (lab_src/src/) | Testes Unity | Estado |
|---|---|---|---|---|
| Tema como dados | `Services/Runtime/Ui/Theme/ThemeAsset.cs`, `ThemeTable.cs`, `Rules/ThemeTableRule`, `GeneratedSheetSpec`, `ThemeCellRule` | `core/theme.js` (`D.theme`, `styles`, `D.app.themes`) | `ThemeTableRuleTests`, `ThemeParityTests`, `GeneratedSheetSpecTests` | modelo M2.0: knob `style`, sem `styles` |
| Importar do Lab | `Services/Editor/Theme/ThemeTableImport.cs` (lê `LabThemeFixture.cs` gerado) | `_6.13/_compile_check/export_lab_theme.js` | `ThemeUssStaleTests` | partido desde a V7a |
| Folha gerada | `Services/Editor/Theme/ThemeUssGenerator.cs` → `Theme/Generated/Theme.default.uss` | `applyTokens` | `ThemeUssStaleTests` | ok, sem paletas nem classes de estilo |
| Raízes do tema | `ThemeController.cs` | `themeClasses`, `themeMark` | `ThemePipelineTests` | sem `ts-style-*`, `ts-touch-*`, `ts-glass-*` |
| Dimensão do visitante | `Rules/Scope/ScopeDimension.Style`, célula `style-mode` | `SCOPE_DIMS` `theme`, `P.profile.theme` | `ServicesProfileValuesTests` | nome antigo |
| Elementos (1.2.3) | `Theme/Fonts/` (Fraunces, Atkinson, Fredoka), `Components/Icons/UiIcons.cs` (gerado), `Ui/Frames/` (34 molduras W) | `components/frames.js`, `shapes.js`, ícones | `ShippedTextGlyphTests` | molduras = as W; falta o Traço à mão e a roda dentada |
| Componentes (1.2.4) | `Services/Runtime/Ui/Components/` 28 vistas `Ts*` | `components/*.js`, 33 `componentDef` | `ComponentKitViewTests` | faltam Campo/pesquisa, Ponteiro, Mini, Cápsula; Barra de navegação está no Card |
| Painéis (1.2.7) | `TsPanel`, `TsSheet`, `TsDialog`, `TsTopBar`, `TsNotice` | `D.app.components.<painel>.<escolha>` | — | sem as escolhas em cadeia |
| Materiais (1.2.10) | — | `components/surfaces.js` `MATERIALS`, `D.app.materials` | — | não existe |
| Efeitos (1.2.5, 1.2.9) | `Rules/Effects/*`, `Records/EffectLibraryRecords`, `Ui/Effects/UiEffects` (FX1, 1dae136) | `services/fx-library.js` | `EffectRoleRuleTests`, `UiEffectsGalleryTests` | E1+E2 feitos; E3-E9 aprovados, depois de segunda |
| Modelos de página (1.2.8) | — | `components/templates.js` | — | E7 |
| Galeria | `Services/Dev/ComponentGallery/` (4 looks, página Efeitos) | `components/ds-scenes.js` | `UiEffectsGalleryTests` | ok |
| Entrada | `AppShell/Runtime/Onboarding/` (`StartView`, `ConsentView`, `PrivacyView`, `ChooseView`, `EntryPreview`, `HelloView`, `CameraPageView`, `ScanFrameView`), `Rules/Onboarding/AppFlowRule` | `screen/start.js`, `feedback/feedback.js`, `screen/choose.js`, `guidance/catalog.js` + `present.js` | `AppLaunchTests`, `ConsentViewTests`, `ChooseViewTests`, `CameraFlowSceneTests`, `AppScreensSceneTests` | motor L3g feito (M2bE); pele antiga |
| Estados RA | `Wall/Runtime/Rules/Session/ArSessionRule`, `Session/WallArSessionHost`, `FlatWall/World/FlatWallView`, `AppShell/Runtime/Notices/MainHintView` | `world/ar-states.js` | `WallArSessionTests`, `WallArSessionSceneTests` | motor feito (M3c) |
| Barra principal | `AppShell/Runtime/Rules/Router/RouterRule.cs` (`ActionBarRule`), itens em `AppShellSettings` | `screen/main.js` `mainBar*` | `AppShellRouterTests` | só regra e dados |
| Linha de cima, botão RA + painel | — (pesquisa: `Find/Runtime/Screen`) | `screen/main.js` top, `world/ar-states.js`, `world/find.js` | — | não existe |
| Mini | `Card/Runtime/Audio/Screen/MiniPlayerView.cs` (só o leitor de áudio) | `card/mini-player.js` | `AudioMediaTests` | não existe nas duas faces |
| Cápsula, painel do guia, ✦, Azu a flutuar | — (`Guide/Runtime/Mascot/Screen/MascotFigureView` = figura parada) | `guide/capsule.js`, `world/guide-button.js` | — | não existe |
| Topo do Editor | `PoiEditor/Editor/POIEditorToolWindow.cs` (`tools:chrome`, `tools:editing`), `Scope/ScopeBar.cs`, `Shell/POIEditorToolWindow.Outline.cs` (`tools:nav`) | `editor/kit.js`, `prefs.js`, `plan.js`, `phone/preview-bar.js` (E1, 357d291) | `ScopeBarTests` | antes da E1 |

## Duplicações (uma casa por elemento)
| Elemento | Fica | Junta | Sai |
|---|---|---|---|
| Valores do tema | o Lab exportado (`theme.json`) lido pelo importador | `LabThemeFixture.cs` + `LabThemeExpected.cs` (C# gerado, 824 tokens em código) | os dois ficheiros C# |
| Dimensão Style/Theme | `ScopeDimension.Theme` (Premium · Playful) e o catálogo `ThemeAsset.styles` (Glass · Balloons) | o knob `style` | knobs `style`, `glass`, `cards` |
| Mini | um `TsMini` (duas faces) | `Card/…/MiniPlayerView` (leitor de áudio) | `MiniPlayerView` |
| Barra de navegação | `TsNavBar` em `Services/Runtime/Ui/Components/Navigation/` (desenho) | `Card/…/Navigation/Screen/NavBarView` (desenho + ligação às secções) | o desenho no Card (a ligação às secções fica no Card) |
| Câmara a pedir | `CameraPageView` (painel) | a linha «Ligar a câmara» do `ExploreView` e a marca sem câmara (`MainHintView`, `AppNoticesHost`) | as cópias de texto e ação: as outras chamam o mesmo pedido |
| Um de cada vez | `AppUnprompted` (`UnpromptedRule`) | o portão do guia (M5c) | nada agora; o M5c entra como cliente |
| Cápsula | `TsGuideCapsule` (um componente) | os dois sítios do Lab (Mini e ✦: `miniCapsuleHere` / `gbCapsuleHere`) | a regra de lugar duplicada: uma só regra no compositor 1.3.4 |
| Preferências do Editor | a dobra 0.10 (`EditorPreferences`) | as duas do `ScopeBar` (`ScopeBarPrefs`) | as linhas dentro da barra de âmbito |
| Arrancar a app | 1.3.2 «Start the app» | o botão do Guia 7.6 | o botão (fica uma ligação) |

## Onde vive e como (o que ainda não tem dono)
- **Mini e cápsula. Onde:**
  - **A · Recomendado.** Componentes em `Services.Ui` (`Components/Mini/`): a casca (linha 1, linha 2, X, ⌄, «pôr na parede»). As faces vêm do Card (o lugar) e do Guia (a voz, o anel) por registo. O Mini ocupa o lugar da barra pelo `FootControlSlot`, que já existe. As setas apontam para baixo; é o 1.2.4 «Mini player».
  - B · No Card. Não serve: o Card (L8) não pode ler o Guia (L9).
  - C · No AppShell. Funciona, mas o componente ficava fora da tab App e não entrava na galeria.
- **Mini e cápsula. Como:** (1) **Recomendado:** a face é uma interface pequena (`IMiniFace`: foto, nome, legenda, progresso) registada; (2) eventos tipados; (3) o Mini lê os domínios. Rejeitado: setas para cima.
- **Ecrã RA. Onde:** **A · Recomendado.** `AppShell/Runtime/Main/`, o dono comum mais baixo da barra, da linha de cima, do Mini e do painel do guia (já faz o mesmo com a entrada). B · no Card: não serve (o ecrã não é do cartão). C · em Services.Ui: não serve (precisa de nomear domínios).
- **Ecrã RA. Como:** (1) **Recomendado:** listas de itens (`ItemListRule` sobre o `ActionRegistry`) para a barra, a linha de cima e o menu ✦; os domínios registam as ações; (2) uma vista por botão: repete; (3) UXML por ecrã: o projeto faz as vistas em C#.
- **Botão RA e painel «Estado da RA»:** no Wall (`Wall/Runtime/Session/Screen/`), que é dono dos estados; entra na linha de cima como ação registada.

## Passos
Cada passo deixa os testes verdes. Motor antes de pele: uma pele só entra depois da página que a aprova.

| Passo | O quê | Apaga | Risco | Quando · espera por |
|---|---|---|---|---|
| **A0** | **Exportação:** `export_lab_theme.js` passa a ler `D.theme.styles` (chave, nome, base, próprios, paleta, material, tipo, modos, efeitos), `D.app.themes`, `D.theme.formats`, `MATERIALS` + `D.app.materials` e as escolhas dos painéis. Escreve `theme.json` (+ o resolvido de 6 looks e a folha, para a paridade) e o `effects.json`, numa só pasta do Unity. Muda-se para `lab_src/tools/`; o test16f segue-o | o C# gerado (no A1) | nenhum | **já** (fora do Unity) |
| A1 | **Motor do tema:** `ThemeAsset.styles` (catálogo), `palettes`, `materials` (opções), papéis de efeito por estilo; Temas (1.1: Premium → Glass, Playful → Balloons); `ScopeDimension.Style` → `Theme`, célula `theme-mode`, com migração do `app/design.json` e da fatia do perfil; regras: vidro por estilo × modo (`GlassRule`, do `themeGlassAt`), classes `ts-style-*`, `ts-touch-*`, `ts-glass-*`, `ts-frames-gen`; o importador lê o `theme.json`; a paridade lê o JSON | `LabThemeFixture.cs`, `LabThemeExpected.cs`, knobs `style`/`glass`/`cards`, os 17 tokens | **alto** (chão partilhado: CORE no fim) | depois de seg. |
| A2 | **Aplicar o look do Lab:** importar para o `Theme.default.asset`, regenerar a USS, os 3 itens da V7a (7-9) fechados; prints da galeria 4 looks × 4 formatos | o vidro 88 %, os tokens velhos | médio (todos os ecrãs mudam) | **espera a 2.ª passagem da Confirmação A+B** (V7h1) |
| A3 | **Elementos:** ícones regenerados (roda dentada da V7h1); Traço à mão como sprites 9-slice por estilo × modo (o SVG do `frames.js` rasterizado por uma captura do Lab; Pincel, Gerada e W ficam como opções); colinas pelo token `--ts-hills` | — | médio | com o A2 |
| A4 | **Componentes:** opção «Material» por componente (classe do material); variantes tipo × estado × contexto como classes USS; novos `TsField` (pesquisa com filtros sempre no campo), `TsNavBar` (o desenho desce do Card), `TsPointer`, `TsMini`, `TsGuideCapsule` (anel Painter2D, onda pelo nível da voz) | o desenho do `NavBarView` no Card | médio | motor depois de seg.; pele com o A2 |
| A5 | **Painéis e materiais:** escolhas em cadeia (Diálogo: botão principal e outro, material; Aviso: botão; Folha: material; Popup: material) e materiais Vidro (Volume, Nuvem, Deriva, Aurora), Balão (Contorno, Fita, Bolinha da categoria, Poste), Sólido, Tinta, Papel, Madeira, Latão, Película; Nuvem/Deriva desligadas = sem shader agora | — | baixo | depois de seg. |
| A6 | **Efeitos:** E3 (papéis no ThemeAsset a partir do `effects.json`; premir, som e vibração pelos papéis) e E4 (o `UiMotion` passa ao kit), como aprovado | o que o plano FX diz | médio | depois de seg. (plano FX) |
| A7 | **Modelos de página:** E7 (`PageTemplateView` em C#) | — | baixo | depois do A6 |
| A8 | **Linhas do Editor 1.1 e 1.2** (secção «No Editor») | as linhas manuais que o índice cobre | baixo | com cada passo A |
| B1 | **Entrada, pele:** o que mudou desde a L3g: «Make it yours» sólido, botão principal azul (Premium) / laranja com traço à mão (Playful), entrada Rise / Bounce in, as páginas da criança (L3h), «Looking for the tiles», «Use the wall photo»; prints 4 looks × telemóvel ao alto + tablet deitado | — | baixo | **espera a 2.ª passagem A+B** e o A2 |
| B2 | **Ecrã RA, motor:** `MainScreenHost` + vista: linha de cima (pesquisa, roda dentada, botão RA), barra (Explorar · ✦ · Tu, lista de itens), o Mini no lugar da barra (`FootControlSlot`), painel do guia fixo por cima da barra (menu ✦ = lista que o Guia regista), Azu a flutuar em baixo à esquerda (arrasto, encaixe na borda, entra no ✦); compositor 1.3.4; tudo sem rede e sem câmara | — | médio | depois de seg. |
| B3 | **Botão RA + painel «Estado da RA»:** o cubo, o ponto de estado, o painel sai do botão e volta a ele (E5 «A panel enters»), botão selecionado enquanto aberto; os avisos RA saem do mesmo botão | — | médio | com o E5 |
| B4 | **Mini com duas faces:** cartão (o leitor de áudio entra aqui) e guia (cápsula, −10 s, legenda na linha 2); «Parar a visita?» com Continuar / Parar; caixa da imagem; «por cima da barra» como opção | `MiniPlayerView` | médio | depois do B2 |
| B5 | **Ecrã RA, pele** | — | baixo | **espera a 2.ª passagem A+B** e o A2 |
| C1 | **Topo do Editor (E1):** uma linha de ferramentas (Undo, Redo, Save; o seletor de parede e «+ New wall» ficam na M2c); a configuração da cena e o rig saem do topo para uma linha 0.7 DEV dobrada | o rig no topo | baixo | em paralelo com o B (só Editor) |
| C2 | **Editar como:** a barra de âmbito numa dobra aberta por omissão; dobrada, o cabeçalho diz as opções e o número de vazios; lembrada | as 2 preferências da barra | baixo | com o C1 |
| C3 | **Preferências do Editor (0.10)** numa linha com a **Pré-visualização do telemóvel (0.4)** dobrada: as 6 preferências (EditorPrefs); a pré-visualização em grupos (O telemóvel · Hora · Painel de dev) só com o que já tem costura no Unity (sem rede, Reduzir movimento, sem RA / sem câmara, hora) | — | baixo | com o C1 |
| C4 | **Árvore:** «Open to level» fechado por omissão, nada abre sozinho, cada dobra lembrada; um nó com uma só parte mostra as linhas sem repetir o título; «Start the app» só no 1.3.2 | o título repetido | baixo | com o C1 |

## Testes
- **A0:** o test16f do Lab (efeitos) + uma verificação nova do tema: cada estilo, paleta, material e Tema do Lab está no `theme.json`; uma quebra plantada (um estilo a menos) fica vermelha.
- **A1 (EditMode):** paridade asset ↔ `theme.json` (6 looks resolvidos + a folha); catálogo de estilos (próprios por estilo, base); `GlassRule` (82 % claro, 92 % escuro, luz forte 96 %); classes da raiz por estilo; migração `style-mode` → `theme-mode` (ida e volta); `ThemeTokenGuardTests`, `ThemeUssStaleTests`, `RulePurityTests`. CORE uma vez no fim (chão partilhado).
- **A2-A5:** galeria 4 looks × 4 formatos, prints julgados; `ComponentKitViewTests` por componente novo; contraste por letra nos looks sobre a câmara (`ThemeContrastTests`).
- **B (PlayMode, cliques reais, cena da LivingRoom):** ecrã RA de uma ponta à outra (barra, ✦ abre e fecha o painel, Azu arrastado encaixa e entra no ✦, Mini substitui a barra e o X devolve-a, «Parar a visita?» com o guia a falar, botão RA abre o painel e fica selecionado); sem câmara e sem RA; a entrada nova continua verde (`AppLaunchTests`, `CameraFlowSceneTests`).
- **C (EditMode, janela real):** os pontos do test16e do Lab no Unity: [top] [prefs] [preview] [launch] [fresh] [nodup]; capturas em tema escuro na largura normal e a 620 pt.
- **Uma quebra plantada por família**, vista vermelha uma vez. Níveis: Feature por passo; CORE no fim do A1 e do B2.

# No Editor
## O que muda e detalhes importantes
- 1.1 ganha «Themes» com o estilo de cada Tema (Premium → Glass, Playful → Balloons); a barra de âmbito diz «Theme» onde dizia «Style».
- 1.2 no Unity passa a ter as 9 secções do Lab; as novas (Panels, Effect defaults, Page templates, Materials) entram como linhas do índice com os desenhadores genéricos, sem código de linha à mão; o chip «A ver: <estilo> · <modo>» fica no topo da 1.2.
- 1.3.4 ganha o compositor (lugar do Mini, Azu, lado do ✦, painel do guia e altura, cápsula).
- Topo: menos cliques para editar (a barra de âmbito já aberta; as preferências e a pré-visualização dobradas numa linha; o rig fora do caminho); a contagem certa sai das capturas do C.
- A renumeração da V7 (1.3 Entry · 1.4 AR screen and camera · 1.10 Settings and You · 6.5) vai com a V7g; até lá ficam os números de hoje.

## Estrutura da tab (números do `EDITOR_INDEX.md` de hoje; `+` novo · `~` muda · `−` sai)
```
Tab 0 · Editor tools
▾ 0.1 Editing                      ~ uma linha: Undo · Redo · Save (Wall + New wall: M2c)
▾ 0.2 The scope bar                ~ «Edit as» numa dobra; Style → Theme; − as 2 preferências
▾ 0.4 Phone preview                + dobrada, grupos: The phone · Time · Dev panel
▾ 0.6 Editor navigation            ~ Open to level fechado; sem títulos repetidos
▸ 0.3 Profile differences
▸ 0.5 The Scene view
▾ 0.7 Unity's developer chrome     ~ Scene configuration + Load/Clear Rig saem do topo (linha DEV dobrada)
▸ 0.8 The assistant's panel
▾ 0.10 Editor preferences          + 6 linhas (Filling · A pick in Settings · Other language · Follow my edits · Row demo · One section open)

Tab 1 · App
▾ 1.1 Profiles
    ~ Themes › Premium · Playful   (o estilo de cada Tema)
    ~ The visitor's defaults › Theme a visitor starts on
▾ 1.2 Styles                       + chip «A ver: <estilo> · <modo>»
  ▾ 1.2.1 Tokens                   ~ Styles (catálogo) · + Style essentials · Glass opacity · Bright light · … ; − Glass, Block cards
  ▾ 1.2.3 Elements                 ~ UI icons (roda dentada) · Playful frames (Traço à mão)
  ▾ 1.2.4 Components               + Material (pick) · + Text field and search box · ~ Navigation bar · Pointer · + Mini player · Kinds
  ▾ 1.2.7 Panels                   + Panels (list) · Each panel's picks
  ▾ 1.2.9 Effect defaults          + Effect per role (14)
  ▾ 1.2.8 Page templates           + Templates (6)
  ▾ 1.2.10 Materials               + Volume · Cloud · Cloud from/to · Cloud drift · Aurora · Balloon › Outline · Tape · Category dot · Sign post
  ▾ 1.2.5 Effects                  ~ Motion · Sound · Haptic (lidos do effects.json)
  ▸ 1.2.6 Lab tools (LAB)
▾ 1.3 Screens
  ▸ 1.3.1 Actions
  ▾ 1.3.2 Start and first run      ~ Start the app (a casa única) · Start · Onboarding (sem linhas novas)
  ▸ 1.3.3 Settings and You         (V7g)
  ▾ 1.3.4 Main AR screen           + Mini position · The guide capsule · Azu starts · The visitor may move Azu · AI button side · Guide panel · Guide panel height
  ▸ 1.3.6 Explore and Today's city (V7g)
  ▸ 1.3.7 Find                     ~ Search box: filtros sempre no campo
▸ 1.4 Sound and haptics
▸ 1.5 Policy
▸ 1.6 On every wall
▸ 1.7 Feedback
▸ 1.8 Together
▸ 1.9 After the visit
Outras tabs: 2.7 On tap (V2b, fora deste plano) · 2.5 In the world + 4.9 On the wall (plano WC) · 7.6 Test ~ Start the app → ligação ao 1.3.2
```

# Na estrutura do código
## O que muda e detalhes importantes
- Fluxo do tema: Lab `core/theme.js` → `lab_src/tools/export_lab_theme.js` → `Services/Editor/Theme/LabExport/theme.json` + `effects.json` → menu de importação → `Theme.default.asset` → `ThemeUssGenerator` → `Theme.default.uss`. Nada se escreve à mão.
- O `ThemeController` marca cada raiz uma vez por mudança (Tema, modo, formato, luz forte); nenhum ecrã pergunta o estilo: usa um componente, um material ou um token de papel.
- Ecrã RA: o `MainScreenHost` desenha listas de itens; Card, Guia, Wall e Find registam ações e faces; o Mini troca com a barra pelo `FootControlSlot`; os painéis abrem e fecham com `UiEffects.OpenFromOrigin`.
- Topo do Editor: cada parte é um desenhador estático com `[EditorPart]` (nenhuma `partial class` nova).

## Estrutura de pastas (de `ls`; `+` novo · `~` muda · `−` sai)
```
TileStories/Assets/Framework/
├─ Album/ · DevTools/ · Feedback/ · Games/ · Geo/ · Routes/ · SharedPlay/ · Stories/ · TestKit/ · WallTime/
├─ AppShell/Runtime/
│  ├─ Data/AppShellSettings.cs            ~ compositor 1.3.4, linha de cima
│  ├─ Main/                               + MainScreenHost.cs · Screen/MainScreenView.cs · Main.uss
│  ├─ Rules/Main/                         + MainComposerRule.cs (lugares, lado do ✦) · AzuDockRule.cs (encaixe)
│  ├─ Rules/Router/RouterRule.cs          ~ ActionBarRule → lista de itens da barra
│  ├─ Onboarding/Screen/*.cs, *.uss       ~ pele (B1)
│  └─ Notices/ · Explore/ · Router/       (sem mudança)
├─ Card/Runtime/
│  ├─ Audio/Screen/MiniPlayerView.cs      − (entra no TsMini)
│  ├─ Audio/Screen/CardMiniFace.cs        + a face do cartão
│  └─ Navigation/Screen/NavBarView.cs     ~ só a ligação às secções; o desenho desce
├─ Guide/Runtime/
│  ├─ Tour/Screen/GuideMiniFace.cs        + a face do guia (cápsula, −10 s, legenda)
│  ├─ Tour/Screen/GuidePanelMenu.cs       + o menu ✦ como lista de itens
│  └─ Mascot/Screen/AzuFloatView.cs       + Azu a flutuar
├─ Wall/Runtime/Session/Screen/           + ArButtonView.cs · ArStatusPanelView.cs
├─ Find/Runtime/Screen/                   ~ a pesquisa usa o TsField
├─ PoiEditor/
│  ├─ EditorIndex.json                    ~ nós e linhas acima
│  └─ Editor/
│     ├─ POIEditorToolWindow.cs           ~ topo: uma linha; rig para 0.7
│     ├─ Scope/ScopeBar.cs                ~ dobra «Edit as»; − ScopeBarPrefs
│     ├─ Shell/EditorPreferences.cs       + 0.10
│     ├─ Shell/PhonePreviewStrip.cs       + 0.4
│     └─ Shell/POIEditorToolWindow.Outline.cs ~ Open to level, partes em linha
└─ Services/
   ├─ Editor/Design/DesignRows.cs         ~ 1.1 Themes, 1.2 (só o que o índice não cobre)
   ├─ Editor/Theme/ThemeTableImport.cs    ~ lê o theme.json e o effects.json
   ├─ Editor/Theme/LabExport/             + theme.json · effects.json (gerados)
   ├─ Runtime/Rules/Scope/ScopeDimension.cs ~ Style → Theme
   ├─ Runtime/Ui/Theme/
   │  ├─ ThemeAsset.cs · ThemeTable.cs · ThemeController.cs   ~ estilos, paletas, materiais, papéis
   │  ├─ MaterialRecords.cs               + materiais e opções
   │  └─ Rules/ GlassRule.cs +  ·  ThemeTableRule.cs ~  ·  GeneratedSheetSpec.cs ~
   ├─ Runtime/Ui/Frames/                  ~ + molduras Traço à mão (9-slice)
   ├─ Runtime/Ui/Components/
   │  ├─ Fields/TsField.cs                + (Fields.uss)
   │  ├─ Navigation/TsNavBar.cs · TsPointer.cs  + (Navigation.uss)
   │  ├─ Mini/TsMini.cs · TsGuideCapsule.cs · IMiniFace.cs  + (Mini.uss)
   │  └─ Buttons/ · Chips/ · Controls/ · Icons/ · Lists/ · Media/ · Messages/ · Surfaces/ · Talk/ · Type/  ~ material e variantes
   └─ Tests/EditMode/
      ├─ LabThemeFixture.cs · LabThemeExpected.cs   −
      └─ ThemeParityTests.cs ~ · GlassRuleTests.cs + · StyleCatalogueTests.cs +

proj_guides/_4.2_TileStories_Lab/lab_src/
├─ tools/export_lab_theme.js              + (vem de _6.13/_compile_check/)
└─ tests/test16f.js                       ~ novo caminho + a verificação do tema
```

# Decisões a confirmar
1. Exportação em JSON (`theme.json` + `effects.json`) lida pelo importador e pela paridade; saem os fixtures C# gerados. **Recomendado: assim** (o mesmo padrão do `effects.json`).
2. Casa do exportador: `lab_src/tools/` (o brief dizia `tools/`; hoje está no kit, marcado «throwaway»). **Recomendado: `lab_src/tools/`** (é do Lab e o test16f já o corre).
3. Dimensão do visitante «Style» → «Theme» no Unity, com migração dos dados. **Recomendado: sim, no A1** (V7a item 9; fica igual ao Lab).
4. Aplicar o look (A2, B1, B5) só depois da 2.ª passagem da Confirmação A+B; o motor (A1, A4-A6, B2-B4) avança antes. **Recomendado: assim** (uma importação, uma ronda de prints).
5. Mini e cápsula como componentes em Services.Ui, com faces do Card e do Guia; o `MiniPlayerView` junta-se ao Mini. **Recomendado: assim.**
6. O ecrã RA em `AppShell/Runtime/Main/`, com listas de itens. **Recomendado: assim.**
7. O desenho da Barra de navegação desce do Card para Services.Ui; a ligação às secções fica no Card. **Recomendado: assim** (o índice já o pede).
8. Modelos de página em C# (`PageTemplateView`, decisão FX 2), e não UXML + ScriptableObject como diz a linha Unity do 1.2.8. **Recomendado: C#**; corrijo a linha do índice.
9. Traço à mão como sprites 9-slice rasterizados do Lab, por estilo × modo. **Recomendado: assim** (sem shader).
10. Topo do Editor: o seletor de parede e «+ New wall» ficam na M2c; o rig vai para uma linha 0.7 DEV dobrada. **Recomendado: assim.**
11. A renumeração 1.3 / 1.4 / 1.10 / 6.5 entra no Unity com a V7g, num só patch do índice. **Recomendado: assim.**
12. Nuvem e Deriva do vidro (desligadas por omissão) sem trabalho no Unity agora; shader só se o tablet pedir. **Recomendado: assim.**

**Depois da aprovação, atualizar** `EDITOR_INDEX.md` + `EditorIndex.json` (regras do índice), `PROTOTYPE_STRUCTURE.md` e a estrutura em `_6.0_Unity_Implementation_Plan.md` (linhas M2.0, M2b).
