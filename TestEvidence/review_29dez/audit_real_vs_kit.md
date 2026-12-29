# Auditoria: app real vs kit (29 Dez)

Sem Unity. Fontes: prints do tour (`TestEvidence/rounds/U-APP-TOUR/raw/`), as árvores de UI e o censo de superfícies (`.tree`/`.tsv`) gravados ao lado de cada print, o script que montou o tour, o código e os docs de domínio.

## Resposta curta: não há duas apps
- **Os prints do tour são da app real.** Vêm da cena LivingRoom, com os hosts reais. Foram tirados hoje entre as 09:17 e as 09:29, por 18 testes de prints (`playmode_prints.xml`).
- **As árvores de UI mostram as peças do kit em todo o lado.** Pesquisa = `TsField`, barra = `TsNavBar`, cabeça do cartão = `TsTopBar`, On tap = `TsPlaceFloat`. O censo marca cada face como `kit-v8`. Não existe uma página demo a fazer de app.
- **A diferença tem outras 5 causas:**
  1. **Dois métodos de captura.** O mesmo ecrã sai com aspeto diferente conforme o teste que o tira.
  2. **Decisões antigas que a própria demo repete.** A demo mostra a mesma coisa que a app, por isso a comparação demo↔app não apanha nada.
  3. **Regressões feitas em rondas de domínio.** A aceitação dessas rondas não incluía o ecrã afetado.
  4. **Regras que nunca existiram.** Por exemplo, o peso do texto.
  5. **O tour juntou prints de 18 testes diferentes.** Cada teste tem a sua resolução, o seu zoom e o seu método de captura. Ver `tour.py` no scratchpad do Arquiteto: `add('home',1,'home-markers',…,sw(...))` vem do V8Sweep e `home-rest` vem do St1.

## 1. Pesquisa e barra: vidro num estado, opacas no outro — `img/audit-01.jpg`
- **Decidido:** um só vidro, ONE GLASS 21 Dez (`domains/app-tab/_app-tab.md` §1, AT-265). O tom fica a `--ts-surf-glass-a`: 0,7 / 0,88 / 0,6 / 0,88. O desfoque `--ts-surf-glass-blur` está a **0 px nos 4 looks** (`Theme.default.asset`), por isso a «cópia desfocada da parede» nunca é usada.
- **Dono:** `TsVolume` (`Services/Runtime/Ui/Components/Surfaces/TsVolume.cs`).
- **O que a app real usa:** as mesmas classes nos dois prints. O censo de `world_home_premium_light.tsv` e o de `St1/main_premium_light.tsv` são iguais (box `ts-field--material-glass … ts-surf--n1`, `nav-bar-body ts-surf--n1`).
- **Porque diferem:**
  - O «markers» vem de `V8SweepPrintsTests.cs:83`, com `CaptureScreenshotAsTexture()` a 1x, que é o caminho real da Game view.
  - O «rest» vem de `St1PrintsSceneTests.cs:81`, com `CaptureScreenshotAsTexture(2)` (supersize).
  - Medido no Playful escuro, por cima da pesquisa: 1x dá ~(96,84,83), ou seja um alfa visto de ~0,55; 2x dá ~(18,22,32), ou seja ~0,9, que é o valor do token. O 1x bate com uma mistura em luz linear sem correção (o projeto está em Linear, `ProjectSettings.asset` `m_ActiveColorSpace: 1`).
  - **Defeito de kit:** `TsVolume.cs:332-336`. As faces de vidro com fonte de vidro e sem cópia desfocada pintam `_face` cru. As faces não-vidro passam por `VolumeRule.Seen(_face, ground)` (`TsVolume.cs:338-341`), a correção para a mistura linear que «faz o pixel igual ao do Lab» (`VolumeRule.cs:2`).
  - Resultado: no ecrã real todo o vidro de nível 1 fica cerca de metade tão opaco como o token diz. A R8 já tropeçou nisto: «Premium opaco, porque a mistura em luz linear deixava a parede ver-se mesmo a 0,97» (`domains/detail-card/_detail-card.md:331`). Corrigiu-se no papel do cartão em vez de no dono.
- **Classe:** valor do kit mal pintado (falta a correção linear no caminho do vidro) + captura por supersize que esconde o defeito.
- **Qual é o certo:** o token diz 0,7/0,88, o que corresponde ao print 2x. **O telemóvel mostra o 1x.**
- **Correção:**
  - `TsVolume.Draw`: passar a face de vidro sem textura por `VolumeRule.Seen(_face, under)`, como as outras.
  - Todos os testes de prints a 1x: tirar o `(2)` do St1 ou documentá-lo.
  - Por provar: um print 1x e um 2x do mesmo ecrã depois da correção têm de dar o mesmo pixel ±3.

## 2. Barra principal (Explore · Guide · You) — `img/audit-02.jpg`
- **Decidido:** `domains/navbar/_navbar.md` §2. O ✦ é maior e dourado, sobe 16 pt e **não deforma a barra** (NB-18/55/56). A barra está neutra ao abrir. A «deformação» (a escolhida sobe num disco e a barra afunda por baixo, NB-101) é da **barra do cartão** (§1).
- **O que a app real faz:** `TsNavBar` com o ✦ em `Hi` e nada escolhido na casa. Isso é o que o kit desenha (`TsNavBar.cs:435`: só há saliência se `raised && chosen`). A forma está certa face à decisão. Se ele quer a deformação na barra principal, é **decisão nova** para escrever no §2.
- **Corpo opaco vs vidro:** é a mesma causa do ponto 1. No ecrã real a barra lê-se como vidro fraco, a maqueta mostra-a quase opaca. A barra do cartão passou a pílula do dc-15 na R8 (rec. do Arquiteto, «a confirmar»).
- **Abertos e nunca fechados:**
  - `navbar/_todo.md`: a barra do cartão só lê a Deformação ao reabrir, aro duplo Premium.
  - `_navbar.md` §2: «confirma de manhã», nunca confirmado.
- **Correção:**
  - Dono `TsVolume` (ponto 1).
  - O developer decide se a barra principal também deforma. Hoje está escrito que não.

## 3. Barra de topo do cartão escura nos looks claros e «cortada» — `img/audit-03.jpg`
- **Decidido:** U-KIT-TOPBAR-C/D (`_app-tab.md` linhas 20-21). Um degradê de largura inteira, 93 % no claro e 94 % no escuro, com o ponto automático no meio do elemento mais baixo. Tudo dentro da barra. **Não diz nada sobre o caso «sobre a imagem».**
- **Dono:** `TsTopBar.OverMedia` → `TsVolume.Top` (`TsVolume.cs:265`). O topo sobre a imagem pinta `--ts-topbar-over-media`, que é **escuro nos 4 looks**: rgba(14,12,10,.94) no Premium e rgba(27,20,70,.93) no Playful (`Theme.default.uss`). O token vem da U-AT3a de 15 Dez (29d7474).
- **O que a app real usa:** `PoiCardSheetView.cs:315`, `Flow.Bar.OverMedia = onPicture`. Usa o `TsTopBar` do kit com a opção «sobre a imagem». Não há override local.
- **Porque a ronda passou:** a demo do kit faz o mesmo. Em `U-KIT-TOPBAR-D/unity/demotopbarsmore_playful_light_phone.png`, a 2.ª linha está escura no Playful claro. A U-CL-CARD-2 usou essa linha como «decided mockup» (`U-CL-CARD-2/card.jpg`, 1.ª linha). A demo e a app estão iguais. **O erro está na decisão herdada**, que ninguém pôs à frente dele como pergunta.
- **«Cortada»:**
  - **(a) Os botões ficam meio fora do degradê.** Pela regra TOPBAR-D, sem título o ponto é o meio dos botões (`TsTopBar.cs:324`, `HoldAt`). Medido no Full Playful claro: a cor fica plana até ~28 pt e vai a 0 a ~60 pt, e os botões descem até ~44 pt.
  - **(b) No About, a cápsula do painel do Guia aparece debaixo da metade transparente da barra.** O painel `guide-panel-card` está dentro do scroll, a y=-166..56, e a barra tem 69 pt (`after_2_about_premium_light.tsv`). Parece uma barra recortada, mas é conteúdo a rolar por baixo. É o mesmo ponto aberto «texto a rolar visível sob o caminho» (`review_29dez/kit.md` §3.3, kit-02).
- **Classe:** valor do tema por look errado (escuro nos claros), herdado e copiado pela demo + a regra do ponto automático aplicada a uma cabeça sem título.
- **Correção:**
  - Dono: tema + `TsTopBar`. `--ts-topbar-over-media` passa a seguir o modo: no claro, o creme da página com o título em tinta escura. Ou então sai o caso OverMedia e fica um só degradê.
  - Ponto automático: com só botões, ir até à base dos botões e não ao meio.
  - Ele decide numa folha de opções: 4 looks, sobre a imagem e sobre texto a rolar.

## 4. Botões do On tap — `img/audit-04.jpg`
- **Decidido:** OT-11 (`design_review/ontap_close_check.md:18`). Guide · About · Media · Save; a Média só aparece se o lugar a tiver. Dados por omissão em `Wall/Runtime/Data/OnTapSettings.cs:13-22`.
- **O que a app real faz hoje:** Guide · About · Save. **A Média sumiu.** Na U-ONTAP-SEAT (28 Dez) estava lá, nos 4 looks.
- **Causa:** a R2 U-CARD-MEDIA-PREVIEW (6456dba, 29 Dez 00:30) trocou a oferta. Antes era «o cartão tem o bloco»; agora é `RecordOf` → `PoiCardHost.MediaSetOf("place:<id>")` (`Card/Runtime/Sheet/CardActions.cs:35,58-63`). A outra via, `c.Has(fact)`, está morta: `OnTapPlace.Facts` nunca é preenchido em runtime (só o valor vazio em `OnTapRecords.cs:61`). Para o «painting» o conjunto volta vazio na hora do toque, por isso nenhuma das 4 ações oferece e o lugar da Média esconde-se.
- **Porque passou:** a aceitação da R2 era o cartão e a Média. Nenhum print do On tap. O teste `WallOnTapRuleTests.TheRow_GuideAboutMediaSave…` usa um contexto falso com os factos preenchidos, por isso não vê a ligação real.
- **Classe:** regressão de uma ronda de domínio. O ecrã real que usa o elemento não estava na aceitação.
- **Correção:**
  - Dono: Média/Cartão. A oferta lê `MediaService.Of(session).SetOf` sem depender do cartão carregado. Ou então o host do On tap preenche `Facts` a partir do conjunto do lugar.
  - Teste de cena que toca no «painting» e espera 4 botões.

## 5. Peso do texto (Quick facts do Playful a negrito a mais) — `img/audit-05.jpg`
- **Regra que existe:** nenhuma para o texto. Para os ícones há o negrito só no escolhido (U-ICONS-1, 23 Dez). O valor dos factos é o papel `heading` (`QuickFactsBlockView.cs:115`), e `heading` é sempre `-unity-font-style: bold` (`Services/Runtime/Ui/Components/Type/Type.uss:8`). Na letra redonda do Playful, isso fica pesado em todos os tamanhos.
- **Verificação:** nenhuma. Nem `kit_lint` nem `token_lint` ligam peso a tamanho.
- **Correção:** já pedida no BOARD como U-KIT-TYPE-WEIGHT, dono `Type.uss` + tema.
  - O peso passa a token por papel e por look (`--ts-type-<papel>-weight`).
  - Limite pelo tamanho: abaixo de ~20 pt, no máximo medium no Playful.
  - Uma guarda que falha quando um papel ≤ 20 pt resolve para bold no Playful.

## 6. Outros desvios vistos no tour — `img/audit-06.jpg`
- **Pesquisa no Playful escuro:** resultados claros sobre painel claro, ilegíveis. Dono: a Pesquisa/Find ainda tem barras e filtros próprios (`kit_use_audit.md` F1-F5); não é kit.
- **Lista do caminho no Playful escuro:** o texto da página lê-se através dela. É a causa do ponto 1: o vidro fica a metade do token. Ele escolheu vidro e não opaco (U-VEIL-GLASS); com a correção linear, o vidro passa a ter o alfa que ele viu escolhido.
- **Painel do Guia sobre o cartão:** o título lê-se através do painel. Mesma causa (ponto 1); a cabeça do painel do Guia ainda é feita à mão (G1-G8).
- **Definições:** a página não existe (U-SET3). **Explore** é só um título. Estas duas são páginas reais por fazer, não demos.
- **Fundo da parede com barras pretas e sem zoom:** cada teste usa o seu zoom (V8Sweep `ZoomTo(2f)`, St1 nenhum). Vai para U-WALL-BACKDROP.

## Sistémico: porque é que as rondas fecharam verdes
1. **A prova do kit é a página demo, e a demo reproduz as decisões herdadas.** TOPBAR-D provou-se só em `DemoTopBars*`. A linha «sobre a imagem» já estava escura e foi usada como «decided mockup». A paridade demo↔app passa mesmo quando as duas estão erradas face ao que ele quer.
2. **O `round_check` só exige que um `img:` exista e seja mais novo que o código** (`tools/round_check.py:10,291`). Não sabe que ecrã o print mostra nem se é a app real.
3. **As rondas de domínio não listam os ecrãs reais que tocam.** A R2 mudou a oferta da Média e partiu o On tap. Nenhuma regra obrigava a refazer os prints dos ecrãs que usam essas ações.
4. **Há 18 testes de prints com métodos diferentes** (1x, 2x, `FixedGameViewSize`, zoom). O mesmo ecrã sai com dois aspetos. Escolhe-se o print que «parece bem», e o defeito linear do vidro ficou escondido pelo supersize desde a U-GLOBALS-S.
5. **Correções feitas no sítio errado.** O vidro lido como transparente corrigiu-se no papel do cartão (vidro Sheet opaco, R8) e não no dono (`TsVolume`). Isto viola a regra 8 do CLAUDE.md, e a causa ficou para todas as outras faces.
6. **Perguntas ao developer que ficaram «rec. aceite pelo Arquiteto»:** ✦ do §2, cor sobre a imagem, pílula vs raised. A app seguiu decisões que ele nunca viu em print real.

## 3 guardas que mais rendem
1. **A aceitação de qualquer ronda de kit inclui os ecrãs reais que usam a peça.** O `round_check` gera a lista: para cada peça mudada, as páginas reais da app que a usam, a partir dos `.tree` do V8Sweep e do St1, que já dizem que peça está em que ecrã. A ronda só fica verde se houver um print **real** de cada um, nos 4 looks, mais novo que o código.
   - Ficheiros: `tools/round_check.py` (novo `real:`), `.claude/skills/round-close`, `proj_guides/__AI_worker.md` §2.
   - Vale também para rondas de domínio: quem muda uma ação ou um dado refaz os prints dos ecrãs que o leem.
2. **Um só caminho de captura e um teste de paridade de pixel.** Um único `TestEvidence.Shot()` a 1x com `FixedGameViewSize` (390×844), zoom e parede fixos. Tira-se o `(2)` de `St1PrintsSceneTests.cs:81` e copia-se o resto. Mais um teste `RealVsDemoParityTests`: a mesma peça (pesquisa, barra, cabeça do cartão, On tap) na demo da tab App e no ecrã real, com o pixel do corpo comparado com tolerância de ±4. Junto, um `GlassAlphaSeenTests` que mede o alfa **visto** sobre a parede contra o token.
3. **Lint: clientes não escolhem aspeto, e cada opção de aspeto do kit fica visível ao developer.** `kit_lint` §26: fora de `Services/Runtime/Ui` proíbem-se atribuições a propriedades de aspeto das peças do kit (`.OverMedia =`, `.MaxOpacity =`, `.HoldPoint =`, `.Fill =`, `Indicator =`, `TsSurface.Wear(...)`), salvo por uma regra nomeada no kit. Mais: todo o token com o mesmo valor escuro nos looks claros (como `--ts-topbar-over-media`) exige linha em `valores.md` com «decidido por ele, data». Sem essa linha, o `token_lint` fica vermelho.

## Correções por dono (uma linha cada)
- `TsVolume` (kit): vidro sem textura → `VolumeRule.Seen`. Depois rever se o vidro Sheet opaco do cartão ainda é preciso.
- Tema + `TsTopBar`: sobre a imagem segue o modo (claro no claro); ponto automático = base dos botões quando não há título. Folha para ele.
- `CardActions`/Média: oferta da Média lida do `MediaService`, sem depender do cartão; teste de cena do On tap com 4 botões.
- `Type.uss` + tema: peso por token e limite por tamanho + guarda (U-KIT-TYPE-WEIGHT).
- Testes de prints: um `Shot` a 1x para todos; o tour volta a ser tirado de um só teste.
- `_navbar.md` §2: perguntar-lhe se a barra principal deforma (hoje está decidido que não).
