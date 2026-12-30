# Vida da parede · épocas, profundidade e dados (estudo WL-ERAS, 30 Dez) · ~10 min
Estado: estudo (lane «épocas + dados», `__AI_Architect.md` §6b), para o líder juntar ao `_wall-life.md` v7 e ao `data-homes.md`. **Não repete o v7:** receitas R1-R14, os 3 heróis (D11), os leitores, os BF-1..5, o sismo de 40 s e a escada barata ficam lá; aqui só o que as 4 perguntas dele de 30 Dez acrescentam.
**Cores:** 🔵 decidido por ele · 🔴 aberto, para ele · 🟢 recomendação (tomada até ele responder; «🟢 líder» = arrumação técnica). **Imagens:** como no v7 (`v4/`, `refs/`, `devNN`, `so/`, `kit`, `BF-n`) + `tl/` = `_6.5_Panorama_Dev_Wall/time_layer/` · `H7/` = `_4.2_TileStories_Lab/hero/H7/` · `BF-En` = beauty frames das épocas, por fazer (ronda E2, passo 0). Código relativo a `TileStories/Assets/Framework/`.

## Em 10 linhas
1. **O tempo já tem a costura:** cada uso tem `when` (`WallLifeDocument.cs:66`) e o `WallLifePlayer` só toca o que cabe no relógio (`:64`, `:120`). Falta usá-la: hoje nenhum uso tem anos, por isso a parede é igual em 1755 e em 2026.
2. **Uma época muda conteúdo, nunca código:** a mesma receita com outro registo (nau em 1700, vapor em 1910, cacilheiro hoje), outro conjunto de usos ambiente, outra luz e outro som do ano. Não há pastas nem receitas por época: os anos vivem no `when` de cada uso e de cada registo.
3. **Sete épocas × quatro níveis** (tabela §1): antes de 1755, 1755, reconstrução, c. 1800, 1910, Estado Novo e hoje; cada uma com um momento na parede, um na zona, um no lugar e um no item. A ordem é do mais barato para o mais caro.
4. **Já planeado no v7 ou no Lab, e não volta aqui:** «um dia em 1700» (C7), 1755 (ronda 10), a reconstrução e o hoje do E3 (U-WL-MOMENTS, `H7/`), então → agora (ronda 9), a cidade em 3D e as ruas de hoje (`_4.10`, U-GEO). **Novo aqui:** 1807, 1910 e o Estado Novo.
5. **Profundidade em 5 assentos** (§3): à frente (fumo por camadas, já no v7) · atrás da parede (janela para o rio e o mar) · em baixo (debaixo do rio, porta do Lab) · para lá das pontas (o oceano a oeste) · à volta (a margem sul atrás do visitante). Todos passam pelo `WorldLayers.Seat`, e cada um tem o seu `when`.
6. **A ponte e o Cristo Rei já existem nos dados:** `time_layer.json` tem 15 lugares no céu, 3 no rio (`city_ponte_25_de_abril` x 761, `city_cristo_rei` x 838, `city_tejo`) e 5 na ponta leste. Falta só quem os desenhe: U-CITY-BANDS (Tempo). Aparecem quando o relógio passa 1959 e 1966.
7. **Dados:** a casa de cada média é o dono mais baixo que a usa sozinho (app › parede › zona › lugar; o item é um registo dentro dessa casa). O mesmo caminho existe nas 3 árvores: `Data/` (git), `Content/` (LFS), `SourceMedia/` (backup). O que falta é a casa da parede, da zona e da app (DH-16 só tem lugares).
8. **Quase tudo isto já está decidido ou proposto** (DH-01..23). Abertas há 3 perguntas dele (Q-DH16, Q-DH19, Q-DH22) e o backup (P6). Os 2,2 GB de `TileStories/SourceMedia/` ainda são uma cópia única.
9. **Antes de 20 Jan só entram duas rondas S sem Unity:** os anos em cada uso (dentro da U-WL-DOCS-2) e a U-DATA-LFS com o backup. As épocas novas e a profundidade ficam para depois dos testes; o D11 não muda.
10. **Para ele:** 5 decisões (E1-E5); as do DH já estão em `data-homes.md`.

---

## 0. O que já existe (inventário; só os itens OPEN viram decisão)
| Peça | Onde | Marca |
|---|---|---|
| Relógio único, eventos, varrimento | `WT/Runtime/State/TimeState.cs`, `TimeSweepRunner.cs` | BUILT |
| `EffectUse.when` + `WhenFits` (um uso só toca se o ano cabe) | `Wall/Runtime/Data/WallLifeDocument.cs:66`, `WallLife/WallLifePlayer.cs:64,120` | BUILT, sem dados |
| «Depicts» da média (`when[]`), «quem entra» = `Overlaps` (D2) | Média 5.1, `_time.md` D2 | `when[]` BUILT · `Overlaps` 🔵 D2, por fazer (U-TIME-PERIOD) |
| 9 épocas desde 1147 (D3); fonte `time_layer.json` com 14 épocas, 36 eventos (1807, 1820, 1834, 1908, 1910, 1940, 1974…), 36 pessoas | `eras.json`, `tl/time_layer.json` | 🔵 D3 · dados fonte |
| Faixas céu/rio/ponta leste com posições na parede | `tl/time_layer.json › places[].position.band`; `tl/README.md` §4 | DATA, sem leitor (U-CITY-BANDS, Tempo, depois de 20 Jan) |
| Profundidade real, camadas, assentos | `WorldDepth`, `WorldStackRule`, `WorldLayers.Seat` (`_world-container.md` R5c, R5d); reservadas «Superfície», «3D opaco» | BUILT |
| `depth_cm[]` nos cartões de fumo, token de elevação máxima | `_wall-life.md` ronda 5 | PLANNED |
| Portal = janela para um 360 (estêncil) | R12, U-WL-PORTAL-1, `PanoramaWindowContent` (C1) | PLANNED, depois de 20 Jan |
| «Debaixo do rio» (Fun: peixes, quilha, mergulhadora; olhar para baixo da linha do rio) | Lab `world/under-river.js` | Lab only, sem dono (v7 Em falta 6) |
| Cidade de hoje em 3D do olho do pintor; ruas de hoje nos azulejos; grelha de 1756 | Lab `geo-rise.js`, `map-layers.js`, `hero/H8/README.md` (sem takes no disco) | Lab · U-GEO-1..4 (`_4.10`) |
| E3 atos 3-4 (reconstrução, hoje): placas e fotos | `H7/act3_*`, `H7/act4_today_*` | arte feita |
| Sons | Lab `sfx/quake/*`, `sfx/time/*` (sinos, aurora, grilos, fogo de 13 Jun) | feito |
| Casas dos dados DH-01..15 | `_4.2_TileStories_Lab/design_review/decisions/data-homes.md` | 🔵 14 Dez |
| DH-16..23 (pasta do lugar nas 3 árvores, fonte vs exportação, git/LFS/backup, pacotes por parede, `wall_publish`, `AddressablesPackSource`, R2) | idem | proposto · 🔴 Q-DH16/19/22 |
| Converter `tools/wall_content_build.py` | U-TL-CONVERT (2-6 Jan, `panorama_strategy.md`) | não está no disco |

**Lacunas vistas no disco hoje** (juntam-se às do DH):
- há duas raízes de fontes: `SourceMedia/Panorama/poi_media` na raiz do repositório (vazia, não ignorada) e `TileStories/SourceMedia/` (2,2 GB, ignorada);
- `Apps/AppData/` ainda não existe (DH-15, passo 2);
- o `.gitattributes` não tem LFS para `.glb`, `.ktx2`, `.webm`, `.m4a` nem `Tracking/*.bytes` (DH-18);
- os registos estão soltos em `Data/media/m_<id>_<n>.json`, sem pasta por casa;
- a arte do Lab (`hero/`, 99 MB) está no git, sem LFS, e fora do `SourceMedia/`.

## 1. Épocas × níveis
**Como ler:** C = código (receita do kit, gémeo); F = feito fora (tipo da escada, `pipelines.md` §2); custo B/M/A. Em cada época, **o momento da parede** é o herói e os outros 3 níveis vêm por baixo dele. **Vale para todas as épocas:** o ano de cada momento é uma paragem do relógio, «Como sabemos» com `evidence`, e Calm = 3 stills.

| Época (relógio) | Parede | Zona | Lugar | Item |
|---|---|---|---|---|
| **Antes de 1755** (c. 1700, casa) | «Um dia em 1700»: luz R10+R4, barcos e gente do painel a andar (C + F 2.4/2.9, B) · **v7 C7** | Ribeira das Naus: um navio desce à água (R7 + multidão, M) | Ópera do Tejo acesa na noite de estreia, 1755 (R4, B) | maqueta de antes de 1755 (`refs/a09`) e City & Spectacle (C9, pedir) |
| **1755** sismo · maremoto · incêndio | o momento de 40 s · **v7 ronda 10** | Terreiro do Paço: a onda entra (R13) | Carmo: o telhado cai (H2) e fica ruína até hoje | gravuras Le Bas como peças Float (C14) |
| **Reconstrução** 1756-1807 | a grelha (plantas de 1756, plano aprovado em 1758 = a paragem `ws_stop_1758` do Lab e do v7) desenha-se sobre as ruínas e as arcadas sobem (R8 + `ml_grid`, `H7/act3_plan_1756`, M) · **E3 ato 3** | Baixa: a gaiola pombalina vista em corte (R7 camadas, F 2.3, M; Fun: «mais forte») | Praça do Comércio: a estátua de D. José chega, 1775 (`H7/act3_arrival_statue_1775`; cavalo = Meshy, P2) | o plano de 1756 (registo PD) |
| **c. 1800** invasões · liberais (novo) | **29 Nov 1807, a corte parte:** a frota enche o rio de velas em Belém e sai; no dia seguinte, Junot (R7 + `agent` em `path`, recortes de navios do próprio painel, R3 vento; C + F 2.4, B) | Belém: a frota passa a Torre (o mesmo uso, outra zona) | 1834, extinção das ordens: os conventos mudam de estado (marcador = Marcadores; frase do Tempo; sem animação, B) | gravura do embarque de 1807 (PD) com rótulo |
| **1910** República (novo) | **4-5 Out 1910:** os cruzadores Adamastor e São Rafael no rio disparam sobre o Palácio das Necessidades (`ermida_de_nossa_senhora_das_necessidades`, x 829, substituída pelo palácio em 1745-50; o baluarte de x 827 não é o alvo); clarões R4 ≤ 3/s, baforadas R14, eco (C + F 2.4 cruzador, 2.11 som, M) | Aterro e Cais do Sodré: os vapores e o elétrico de 1901 (fumo de carvão = o flipbook de fumo com outro registo) | Paços do Concelho (x 1560): a bandeira verde-rubra sobe na varanda e a gente junta-se (R3 bandeira + multidão, B) | fotos de Joshua Benoliel (m. 1932, PD em PT; confirmar os termos do arquivo) |
| **Estado Novo** 1926-1974 (novo) | **a ponte cresce (1962-66):** as torres sobem e o tabuleiro fecha no rio; o Cristo Rei (1959) surge na margem; as duas peças são da faixa do rio (R8 por ordem na faixa; F 2.7 Blender, M) | Belém, 1940: a Exposição do Mundo Português sobe e desaparece; o Padrão fica e volta em pedra em 1960 (R8 + R2, `city_padrao_dos_descobrimentos`, M) | Carmo, 25 Abr 1974: cravos caem sobre o largo (R11 com sprites de cravo; sinos e povo CC0; nunca a gravação de «Grândola», B) | só texto e fotos com licença (guerra colonial, censura: E3) |
| **Hoje** (2026) | então → agora (v7 ronda 9, BF-5) + cidade 3D do olho do pintor (H8) + ponte e Cristo Rei na faixa (E5) | rio de hoje: cacilheiros, um paquete, vela; aviões a descer na faixa do céu (`city_aeroporto`) (R7 + `agent`, B) | Torre: foto de hoje R2 + tour 360 (C9) | as fotos do rio dele (fora 4) |

- **Ordem barata em cada época:** (1) o gémeo em código com recortes do **próprio painel** (SAM 3, $0,005 cada; quem se mexe é a gente da pintura); (2) uma gravura ou foto PD como peça Float; (3) só depois arte nova, pela escada do v7. Por época, o pacote custa ≈ $1-3 e meio dia de rascunhos.
- **O mesmo uso serve várias épocas:** o «rio vivo» é um só uso R7 + `agent` com 6 registos (nau, frota, vapor, paquete, cacilheiro, veleiro), cada um com o seu `when`. Quando o relógio anda, troca o registo e o código fica igual.
- **A verdade por época:** a fonte de cada data é `tl/time_layer.json › events[]`; cada parte leva `evidence {kind, sure}`; a reconstrução leva o rótulo «Reconstrução».
- 🟢 líder: «Debaixo do rio» fica igual em todas as épocas (peixes); só a quilha muda, a do barco da época, pelo mesmo `when`.

## 2. Ronda U-WL-DOCS-2 (+) · o tempo em cada uso · S · sem Unity · antes de 20 Jan
**Faz:** junta ao contrato da ronda 2 do v7 a regra da 7.ª dimensão para a vida da parede. Sem código novo, só dados e verificação.
- **A regra:** um uso novo sem `when` dá aviso no validador («sem anos: toca em todas as épocas»). `always` passa a ser explícito. A fixture da U-LIFE-KIT-1 e o `wall-life.json` da LivingRoom ganham anos: R9, R13 e R14 com 1755; R4 e R10 com o `when` da época; R2 «hoje» com ≥ 2026.
- **A época muda 3 coisas, por esta ordem de dono:** (a) o **registo** que um uso toca, escolhido por `Overlaps(registo.when, leitura)`. É a regra D2 da galeria (decidida; `TimeSpanRule.Overlaps` ainda não existe, nasce na U-TIME-PERIOD): um só leitor. (b) **Que usos ambiente tocam:** o `when` de cada uso. (c) **A luz e o som do ano** (E1).
- **Atravessar uma época:** o `TimeSweepRunner` já anda; ao cruzar uma paragem, os usos que saem desvanecem e os que entram chegam pelo diretor, com o orçamento de sempre (1 showcase, ≤ 3 loops). Não há corredor novo.
- **7 dimensões:**
  - Design/kit: tokens do período (E1);
  - Código: nenhum; o validador lê `when`;
  - Editor: 3.3.5 «+ Add life» mostra «Anos: 1755 · da paragem» (ronda 11 do v7);
  - Dados: `uses[].when`, `records[].when`;
  - Definições: nenhuma chave;
  - Navegação: nenhuma;
  - **Tempo: este é o assunto da ronda.**

### Luz e som do ano (E1)
- O R4 numa noite de 1700 é chama: tremura âmbar, pontos baixos. Em 1910 é gás ou elétrica. Hoje é LED branco e quente, com a ponte iluminada. O mesmo vale para o som: sinos e gaivotas em 1700, apitos de vapor em 1910, trânsito e ferry hoje. É a «cama do ano» que o Tempo tem planeada (3.1.4 «Planned»).
- 🔴 **E1** · Proposta: a luz do R4/R10 e a cama de som passam a seguir o período do relógio, em 3 faixas de token: **chama** até 1850 · **gás** 1850-1900 · **elétrica** desde 1900. São tokens `--ts-mat-life-light-{flame,gas,electric}` em 1.2.7, e o uso nunca escolhe a faixa. As datas são aproximadas: gás público em Lisboa desde 1848; a 1.ª luz elétrica regular na rua é de 1889 (Avenida da Liberdade, a gás depois da 1 h), mas em 1909 ~90 % da iluminação pública ainda era por incandescência (bicos a gás) e a elétrica só domina as ruas no séc. XX; o Tempo confirma (ver Auditoria A3). **Julgar em:** `v4/e4_luzes_premium` (chama), `refs/n03_lisbon_1919_view.jpg` (1919), `so/g_kcd2_02` e uma faixa de 3 stills a fazer na ronda E2 (`study/img/bf_eras/light_strip.jpg`, por fazer). 🟢 **Recomendado: sim.** É a forma mais barata de 1755 e 2026 parecerem anos diferentes: 3 tokens, nenhuma receita nova. Fica fora do âmbito de 20 Jan (D11): até lá, chama.

## 3. Ronda U-WL-DEPTH · o mundo para lá do plano da parede · M · sem Unity (prints no fecho B ou depois) · depois de 20 Jan
**Faz:** dá nome aos 5 assentos de profundidade da vida da parede. Todos passam pela porta única `WorldLayers.Seat` e cada um lê o relógio.

| Assento | O visitante vê | Mecanismo (dono) | Época (exemplo) |
|---|---|---|---|
| **À frente** (z > 0) | fumo em 2-3 cartões a profundidades crescentes; brasas, pó; a espuma da onda ao pé da parede | `particles` + `depth_cm[]`, teto = token de elevação máxima (v7 ronda 5) | 1755; vapores em 1910 |
| **Atrás** (z < 0, dentro de uma máscara) | a região `river` vira janela: barcos a −0,5 m, a margem sul a −3 m, o mar ao longe; com paralaxe quando ele anda | estêncil do portal R12 (`PanoramaWindowContent`, Contentor C1) com camadas `layers.json depth_cm` negativos; 🟢 líder: a região com papel `river` também pode abrir como janela (C11 fica: um só papel `window` para portas e janelas; o rio usa o mesmo estêncil) | a onda vem de longe; a frota de 1807 a sair barra fora |
| **Em baixo** | apontar abaixo da linha do rio abre a água: peixes, a quilha do barco da época | porta do Lab `under-river.js` (`UnderRiverLayer`: sprites sob máscara URP na região do rio; o olhar abaixo da linha durante 0,5 s); Fun só | quilha por época (`when`) |
| **Para lá das pontas** | à esquerda (oeste), passado Belém, a barra e o oceano; à direita, a ponta leste (Expo, Vasco da Gama) | faixas no plano da parede, fora do retângulo do painel: U-CITY-BANDS (Tempo) + `tl/` `band: edge_east`; a oeste falta uma faixa `edge_west` (oceano) | Expo e ponte Vasco da Gama só depois de 1998 |
| **À volta** (atrás do visitante) | voltar-se: a margem sul (Almada, Caparica), com o Cristo Rei se for depois de 1959 | um 360 do sítio do pintor, rodado pela pose da parede (`WorldFlyRule`, Step in = página 360 Full); nunca sobre a sala real | 1700 pintado · hoje foto |

- **A faixa do rio e a ponte:** a ponte (x 761) e o Cristo Rei (x 838) são lugares `city` com vida (`built` 1966 e 1959). A U-CITY-BANDS desenha-os quando o relógio os inclui: uma peça recortada por lugar, no plano, ligeiramente atrás (z −2 cm), com o seu crédito. Antes de 1959 não estão lá: é a regra D1 do Tempo, sem código da vida da parede.
- **A onda que sai da parede:** fica dentro do token de elevação máxima (espuma ao pé, nunca a cobrir o visitante); em Calm não há.
- **Segurança:** em AR, nenhum assento pede ao visitante que ande para trás. «À volta» é sempre um 360 no ecrã (THROUGH/SCREEN), nunca pintado sobre a sala.
- **Telemóvel:** o estêncil custa 1 portal aberto (o v7 já conta com ele); «em baixo» = 1 atlas; as faixas = 1 atlas por faixa. Cabe no Mid só com um assento extra de cada vez: o diretor conta-os como loops.
- **7 dimensões:**
  - Design/kit: tokens `--ts-mat-life-depth-{behind,below}` e o véu da água;
  - Código: `Templates/` (Behind e Below), assento `Behind` reservado em `WorldStackRule.Layers` (hoje há «Superfície» e «3D opaco»);
  - Editor: 3.1 › On the wall › «Under the river» (Lab: On · Off);
  - Dados: `regions[].role river` + `window`; `layers.json depth_cm < 0`; `bands[]` do Tempo;
  - Definições: `motion.reduce` (still); `wall.life`;
  - Navegação: «À volta» = página 360 Full, com Back para a parede;
  - Tempo: cada camada e cada peça das faixas tem `when`.
- 🔴 **E4** · Antes dos testes não entra nenhum assento novo (D11). Depois de 20 Jan a ordem proposta é: (1) **para lá das pontas e faixa do rio**, porque os dados já existem e é barato; (2) **em baixo**, porque está feito no Lab; (3) **atrás**, porque precisa do portal R12; (4) **à volta**, que é um 360 por época. **Julgar em:** `tl/preview_wall_by_year.jpg` (as faixas por ano), `refs/a01_hokusai_great_wave.jpg` (a onda vinda de trás), `refs/n01_aerial_belem.jpg` (a ponta oeste hoje), o print do `under-river.js` (por tirar, Lab, Fun). 🟢 **Recomendado: esta ordem; «à volta» só como 360 no ecrã.**

## 4. Ronda U-WL-ERA-ART · beauty frames e arte das épocas · M · sem Unity · depois de 20 Jan
**Faz:** o passo 0 do v7 (beauty frames) aplicado às épocas novas, e depois a arte barata de cada uma, por esta ordem: recortes do painel → PD → IA.
- **BF-E1..E3:** um still pintado sobre o recorte real da parede por momento novo (1807 frota · 1910 cruzadores · 1966 a ponte), ≈ 4 tomas cada, ≈ $0,60 no total, numa só folha `study/img/bf_eras/contact.jpg`.
- **Por época:** recortes de navios e gente do painel (2.4) · 1-3 registos PD (Benoliel, gravura de 1807, plano de 1756) com `evidence` · uma cama de som (2.11) · um clip Blender só para a ponte (2.7, ≤ 100 nós).
- **7 dimensões:**
  - Design/kit: —;
  - Código: scripts em `hero/scripts`;
  - Editor: —;
  - Dados: registos com `when`, `make`, `evidence`, `inputRights`;
  - Definições: —;
  - Navegação: —;
  - Tempo: cada registo nasce com o seu `when`.
- 🔴 **E2** · Que épocas novas recebem um momento depois de 20 Jan, e por que ordem. **Julgar em:** a folha BF-E (por fazer) ao lado de `refs/n03_lisbon_1919_view.jpg`, `refs/n01_aerial_belem.jpg` e `v4/e9_sismo_premium`. 🟢 **Recomendado:** **1807** primeiro (o rio é o palco da parede e reusa os navios do painel; B) → **Estado Novo, a ponte** (liga a faixa do rio ao «hoje»; M) → **1910** (M). Fazer os BF-E antes de qualquer código.

## 5. Rondas U-WL-ERA-1807 · -1910 · -EN · um momento por época · M cada · sem Unity · depois de 20 Jan
**Faz:** cada uma é um `moments[]` (o mesmo formato da ronda 10 do v7: `{show, at_s, for_s}` → diretor) com 3 atos e 20-30 s, mais os usos de zona, de lugar e de item da tabela §1. Nenhuma receita nova. Começa com os gémeos e troca para a arte quando a folha estiver escolhida.
- **7 dimensões:**
  - Design/kit: receitas existentes, sem argumentos;
  - Código: nenhum novo (`MomentRule`);
  - Editor: 6.3 Moments (à mão até à U-WL-EDITOR);
  - Dados: `moments[]`, `scenes[] {told_at, sensitive, min_age}`;
  - Definições: `motion.reduce`, `sound.*`;
  - Navegação: Explore › Moments, e uma paragem do relógio abre o momento;
  - Tempo: o momento move o relógio (`TimeState.SetTime`, mover de cena) e os marcadores seguem.
- 🔴 **E3** · Os momentos sensíveis (o regicídio de 1908, a guerra colonial e as partidas de tropas em Alcântara, a repressão do Estado Novo) ficam **só ao nível do item**: texto, foto com licença, humor solene, sem animação na parede e sem som de festa. O 25 de Abril pode ser festa: cravos. **Julgar em:** `v4/e9_sismo_premium` (o tom solene que já existe) ao lado de `v4/cmp_celebrar_premium`. 🟢 **Recomendado: sim, assim.**

## 6. Dados · onde mora cada média (resposta à pergunta 4)
**O que já está decidido** (🔵 DH-01..15, 14 Dez) e **o que está proposto** (DH-16..23, 29 Dez) responde a quase tudo: 4 camadas (framework → app → parede → visitante), `Data/` texto no git, `Content/` binários em LFS e lidos pelo id, fontes em `SourceMedia/` (git-ignoradas, com backup), pacotes por parede e tier, servidor R2. Aqui fica só o que as épocas e a vida da parede lhe acrescentam.

### A casa de cada média: o dono mais baixo que a usa sozinho
| Nível | Exemplos (vida da parede) | Registo (git) | Binário da app (LFS) | Fonte (backup) |
|---|---|---|---|---|
| **App** (2+ paredes) | sons comuns (`sfx/*`), flipbooks genéricos (fumo, pó, brasas, confetti), multidões genéricas, véu da água | `Apps/AppData/Data/media/app/` | `Apps/AppData/Content/Media/app/<role>…` | `SourceMedia/AppData/app/` |
| **Parede** (2+ zonas, ou a parede inteira) | cópia da parede, máscaras (fendas H2c, fluxo do rio, janelas), placas da parede por época, faixas (oceano, margem sul, céu), a onda de 1755, a frota de 1807 | `Apps/<Wall>/Data/media/wall/` | `…/Content/Media/wall/` | `SourceMedia/<Wall>/wall/` |
| **Zona** | placa da Baixa reconstruída, Exposição de 1940 em Belém | `…/Data/media/zones/<id>/` | `…/Content/Media/zones/<id>/` | `SourceMedia/<Wall>/zones/<id>/` |
| **Lugar** | Torre: fotos, 360, modelo, recortes, então/agora (DH-16) | `…/Data/media/places/<id>/m_<id>_<n>.json` | `…/Content/Media/places/<id>/` | `SourceMedia/<Wall>/places/<id>/{media,model_3d,tour_360,video,audio}/` (DH-17) |
| **Item** | não é uma pasta: é um registo na casa do seu dono; os derivados (alinhado, `still`, miniatura) ficam ao lado, com o mesmo nome e um sufixo, e herdam a licença (DH-17) | | | |

- **Época e momento nunca são pastas:** os anos estão no `when` do registo e do uso, e o momento está em `wall-life.json › moments[]`. Uma pasta «1755» partiria a regra «um dono por ficheiro» assim que um registo servisse duas épocas, e a galeria, a parede e a Pesquisa já filtram pelo `when` (D2).
- **Rascunhos e tomas:** `SourceMedia/<…>/<kind>/takes/` + `make.takes` no registo; nunca em `Content/`. Os rascunhos do Lab (`hero/`) passam para `SourceMedia/` quando a escolha vai para o Unity; as imagens só de estudo continuam git-ignoradas (🔵 30 Dez).
- **Editor e runtime:**
  - o Editor lê os registos (`Data/`) e mostra o `still`;
  - importar = largar o ficheiro → `SourceMedia/` → converter → `Content/` + registo (ronda 11 do v7);
  - «Pastas do lugar» abre as 3 árvores (DH-16);
  - os fundos só do Editor vão para `Apps/<Wall>/Dev/` (DH-12);
  - o runtime nunca lê um caminho: pede o id ao Addressables (DH-09; DH-19 depois da PUB).
- **Servidor:** em janeiro tudo vai instalado (`InstalledPackSource`). Depois da PUB entram os grupos `<wall>-s<n>-<tier>`: `essential` instalado; `full`, `showcase` e as vozes descarregados por parede quando o visitante a escolhe (`AddressablesPackSource`, R2, `wall_manifest.json`, DH-19..22). **A vida da parede encaixa assim:** as receitas e os gémeos vão no código; as máscaras e a cópia da parede em `essential`; os flipbooks, painéis vivos e camadas dos heróis em `full`; o filme de 1755 e os 360 de época em `showcase`.

### O que falta (achado hoje)
1. **As casas `wall/`, `zones/<id>/` e `app/` dos registos:** a DH-16 só define `places/<id>/`. 🟢 líder: alargar a DH-16 com a mesma regra, sem pergunta nova, porque é a resposta «sim» à Q-DH16 aplicada aos outros níveis.
2. **Duas raízes `SourceMedia/`:** fica `TileStories/SourceMedia/` (já ignorada) e sai a da raiz do repositório, que está vazia.
3. **O backup** dos 2,2 GB (P6, `rclone`) e o `sources.json` com os hashes: hoje é uma cópia única num só disco.
4. **As regras LFS** de DH-18 (`.glb`, `.gltf`, `.ktx2`, `.webm`, `.m4a`, `Tracking/*.bytes`), antes do primeiro `.glb` da vida da parede (o clip H2).
5. **O converter** (`wall_content_build.py`, U-TL-CONVERT) ainda não existe; os leitores do v7 (ronda 5) dependem dele e do contrato (ronda 2).
6. **`Apps/AppData/`** (DH-15, passo 2) ainda não existe: os sons e flipbooks comuns não têm casa até lá.
- **Rondas:** já planeadas, sem ronda nova. 1-4 entram na **U-DATA-LFS · S · sem Unity** (antes de 20 Jan: é a única cópia), 5 na U-TL-CONVERT e 6 na DH-15/M2a. As perguntas abertas são as dele: Q-DH16 · Q-DH19 · Q-DH22 · P6.

## 7. Antes de 20 Jan (D11 não muda)
- Entram só: U-WL-DOCS-2 (+) (anos em cada uso, S) e U-DATA-LFS (backup, LFS, uma só raiz, S). Nenhuma das duas usa Unity.
- 🔴 **E5** · Uma exceção barata dentro do herói «então → agora» (BF-5): quando o relógio chega a hoje, a ponte 25 de Abril e o Cristo Rei aparecem na faixa do rio como duas peças recortadas de fotos CC0/CC BY, com crédito. É ≤ 1 dia, sem a U-CITY-BANDS inteira (só estes 2 lugares, posição de `tl/`). **Julgar em:** `tl/preview_wall_by_year.jpg` ao lado de `refs/n02_aerial_lisbon.jpg` e de `dev07`. 🟢 **Recomendado: sim, se a folha BF-5 o mostrar bem;** senão fica para a U-CITY-BANDS.

## O que o developer faz fora (só o novo)
1. Responder a E1-E5, e às já abertas Q-DH16, Q-DH19, Q-DH22 e P6 (destino do backup: o seu disco na nuvem).
2. Depois de 20 Jan: escolher na folha BF-E (≈ $0,60, Gemini que já tem).
3. Confirmar com o Arquivo Municipal de Lisboa os termos das fotos de Benoliel (PD pela data; o termo do arquivo pode pedir crédito).

## Notas

## Auditoria (30 Dez)
Auditor independente (`__AI_Architect.md` §6b passo 3), só leitura, sem Unity. Fontes cruzadas: `_time.md`, `_media.md`, `_world-container.md`, `_wall-life.md` v7, `data-homes.md` (DH-01..23), `swarm/sources.md` (lane irmã, 0a7bc3d), `tl/time_layer.json`, Lab (`under-river.js`, `time-plan.js`, `hero/H7`), código (`WallLifeDocument.cs`, `WallLifePlayer.cs`, `TimeTag.cs`, `WorldStackRule.cs`), `.gitattributes`, disco.

**Corrigido no texto (factos):**
- A1 · 1910: o alvo dos cruzadores foi o **Palácio** das Necessidades (1745-50), não o baluarte de c. 1700; o lugar certo no `tl/` é `ermida_de_nossa_senhora_das_necessidades` (x 829, «replaced» pelo palácio).
- A2 · `TimeSpanRule.Overlaps` não existe no código: a D2 está decidida mas a regra nasce na U-TIME-PERIOD (`_time.md` l. 46). O §0 e o §2 diziam «BUILT» / «já é».
- A3 · Luz: «elétrica c. 1900» estava errado para as ruas. 1.ª luz elétrica regular em 1889 (Avenida), mas em 1909 ~90 % da iluminação pública era incandescência a gás; o gás nas ruas dura até meados do séc. XX. **Consequência para a E1:** a faixa «elétrica desde 1900» pinta 1910 com a luz errada; proposta: gás até c. 1930 (o Tempo confirma com a tese Cordeiro 2006 / Arquivo Municipal).
- A4 · Reconstrução: o Lab (`time-plan.js`, `ws_stop_1758`), o v7 (E3 «c.1700 → 1755 → 1758 → hoje») e o `tl/` (evento 1758) usam 1758; 1756 são as plantas. Alinhado.

**Factos conferidos e certos:** partida da corte 29 Nov 1807 (embarque desde 27), Junot entra a 30 · bombardeamento das Necessidades 4 Out 1910 (Adamastor, São Rafael), República na varanda dos Paços do Concelho a 5 Out · ponte 1962-66 (Ponte Salazar até 1974) · Cristo Rei 17 Mai 1959 · Exposição 1940, Padrão em pedra 1960 · Portela 1942 · elétrico 1901 · Ópera do Tejo 31 Mar 1755 · estátua de D. José 1775 · extinção das ordens 1834 · Benoliel m. 1932 · gás 1848 · 15/3/5 lugares céu/rio/ponta leste, 14 épocas, 36 eventos, 36 pessoas · `WallLifeDocument.cs:66` e `WallLifePlayer.cs:65/121` (o doc diz :64/:120, perto) · SourceMedia 2,2 GB · LFS sem `.glb/.gltf/.ktx2/.webm/.m4a` · `hero/` 99 MB. Por confirmar antes do BF: a bandeira hasteada a 5 Out 1910 era a dos republicanos; o desenho nacional (esfera) é de 19 Jun 1911.

**Contradiz ou redecide o que já existe:**
- B1 · **Ids em colisão:** E1-E5 aqui são decisões, mas no v7 E1/E2/E3/E9 são as experiências do Lab («A parede acorda», o show, «A cidade no tempo», «Uma data na parede»); o próprio doc escreve «E3 ato 3» (experiência) e «🔴 E3» (decisão). 🟢 renomear para **ER1-ER5** ao fundir.
- B2 · **Cristo Rei não está à frente:** fica na margem sul, atrás do ponto de vista do pintor (é o que ele pediu: «atrás vemos Almada… ponte e Cristo Rei»). O §3 põe-no «à volta» e a E5 põe-no na faixa do rio na parede; a `tl/` também (band `river`, `inland_m` −2553). A ponte pode estar na faixa do rio (nasce em Alcântara, x 761); o Cristo Rei vai para «à volta», ou a faixa diz que é o outro lado. Corrigir a fonte (Tempo) antes da U-CITY-BANDS.
- B3 · **Concorre com a lane irmã `sources.md`:** S2 quer o «hoje» e o «olhar para trás» da cena-base Blender (LiDAR DGT + OSM) e S3 Cristo Rei = modelo Sketchfab CC BY, ponte = Blender; aqui «à volta» = 360 foto e E5 = recortes de fotos. Duas respostas para o mesmo lugar: o líder escolhe uma (🟢 a de `sources.md`, que serve qualquer ano) e a E5 passa a «peças da cena-base ou recortes até ela existir».
- B4 · **D11 tratado como decidido:** «D11 não muda» (§7, Em 10 linhas 9) — o D11 continua 🔴 no v7 e no BOARD (8 decisões dele por responder). Escrever «se a D11 for aceite».
- B5 · **Três listas de épocas:** as 7 «épocas» daqui ≠ D3 🔵 (9 eras de 1147 em `eras.json`) ≠ 14 do `tl/`; e falta 1974-1998 (democracia). Dizer que as 7 são **momentos/paragens**, não uma lista nova, e que um uso de época usa a forma que já existe `TimeTag {axis, era}` com a chave da D3, não anos soltos.
- B6 · **«Sem código» não é verdade em 3 sítios:** o aviso «uso sem `when`» é uma regra nova no validador (`Wall/Editor/WallLifeDocumentRules.cs`); `always` explícito é uma forma nova do `TimeTag` (hoje: lista vazia = sempre); a E1 precisa de uma regra ano → token (hoje nenhum token lê o relógio). As linhas «Código: nenhum» mudam.
- B7 · **Onde vivem os registos — 4 versões:** `_media.md` §101/§106 (`places/<id>.json › media`, «não existe media/<id>.json»), v7 l. 50 (`Data/media/<home>.json`), DH-16 (`Data/media/places/<id>/m_*.json`) e o disco (`Data/media/m_lamp_*.json`). O §6 segue a DH-16 mas não cita o conflito aberto `_media.md` «Em falta» 1; ao fundir, a v7 l. 50 deve passar a DH-16. Também: na AppData a DH-03 tira o prefixo `app/` do caminho dos dados (`Apps/AppData/Data/media/…`, não `…/media/app/`), e a DH-02 mantém `Content/Media/app/`.
- B8 · U-CITY-BANDS depende da **U-TIME-LIFE (L)** (`_time.md` l. 132); a E4 chama-lhe «barato, os dados já existem». A E5 contorna-a só para 2 lugares — dizer que é uma exceção à ordem do Tempo, a decidir com o dono do Tempo.

**Em falta (o que ele esperaria):**
- C1 · O herói «então → agora» antes de 20 Jan chega a 2026 com luz de chama nas janelas (a E1 fica para depois): é exatamente o «1755 ≠ 2026» que ele pediu. Pelo menos o fim do herói usa a luz de hoje (um token, sem a regra).
- C2 · As paragens novas (1807, 1910, 1962-66, 1974) têm de entrar no `time.json` do Tempo («Importance» decide os nomes) e a `tl/` precisa de `built_start 1962` na ponte e de uma faixa `edge_west` (oceano): sem dono nem ronda aqui.
- C3 · «Uma data na parede» (E9 do Lab) é a porta natural para escolher uma época e não aparece; nem «A parede ganha vida» (o show) por época.
- C4 · «Antes de 1755» (pedido dele: «life before 1755») só tem o dia de 1700; falta um momento de vida no rio/Ribeira em AR com profundidade (naus a −0,5 m), já que o painel é dessa época.
- C5 · Profundidade «em baixo»: o v7 «Em falta» 6 diz que `under-river.js` não tem dono e o Architect nomeia (BOARD B.8); aqui a ronda U-WL-DEPTH apropria-se dele sem o dizer.
- C6 · Peso: a §6 põe os 360 de época e o filme em `showcase` remoto, mas em janeiro tudo vai instalado (DH-19) com teto ≤ 150 MB: falta a conta do que as épocas novas somam ao APK do tablet.

**Decisões que não são dele (passar a 🟢 líder):** a ordem dos assentos (E4) e o «à volta só como 360 no ecrã» (já regra de segurança do v7/Contentor); E2 é dele (conteúdo) e fica. Do lado oposto, o «🟢 líder» da quilha por época e o alargamento da DH-16 a `wall/`, `zones/`, `app/` mudam pastas de 3 domínios: o alargamento é dele, como parte da resposta à Q-DH16.
