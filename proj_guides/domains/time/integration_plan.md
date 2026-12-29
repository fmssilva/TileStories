# Tempo + Torre de Belém + parede real · plano de integração · v1

Estado: plano (29 Dez), sem Unity, nada construído nem commitado. Conferido no disco hoje.
Caminhos de app relativos a `TileStories/Assets/Apps/`; de código a `TileStories/Assets/Framework/`.
`_6.5` = `proj_guides/_6.5_Panorama_Dev_Wall/`. `SM` = `TileStories/SourceMedia/Panorama/`.

**Como corrigir:** escreve em `### Notas`, com `> GUARDAR:`, `> MUDAR:` ou `> TIRAR:`. Sem nota = fica como está.

**A ideia em 4 linhas**
- As fontes dele ficam onde estão (fora da app). Um só script lê as fontes e escreve os ficheiros da app.
- Até 20 Jan o script escreve para a LivingRoom. Depois de 20 Jan escreve para o Panorama: é correr outra vez.
- As posições guardam-se sempre em **cm do painel**. O que muda de sala para museu é só a pose de cada face (3 pontos).
- A Torre é o item de referência: média completa, 3D à escala real e uma parte do 360.

---

## 1. Inventário (o que está mesmo no disco)

### 1.1 Parede (`_6.5`)
| Peça | Onde | No disco | Qualidade | Falta |
|---|---|---|---|---|
| Kit v3 (README, `places.csv` 21, `places/` 21, `zones/` 3, `wall.json`) | `_6.5/` | ✓, tracked | bom, valida no schema | descreve as zonas **v3, nunca impressas** (HANDOFF §3) |
| `media_needed.csv` (61 linhas) | `_6.5/` | ✓ | lista de média do Lab para o Paço | só Paço/Castelo |
| Prints impressos v1-C 120 cm, v2-A 240 cm, v2-B 240 cm | `printed_dev_wall/` (HANDOFF, `print_*_pois.jpg`, 26 POIs) + `Apps/Panorama/Content/PanoramaWall/Faces/` (3 PNG, 22 px/cm) | ✓, untracked | posições conferidas ±0,3 cm | — |
| 150 POIs da parede | `printed_dev_wall/all_pois/panorama_all_pois.json` | ✓, untracked | rascunho: nome EN «mechanical draft», badges 1755 «TO RESEARCH» | conteúdo |
| Âncoras por print (4 cantos) | `all_pois/anchors_print_*.template.json`, `wall_anchor_fit.py` | ✓ | simulado: erro médio 0,14-0,29 cm | os pontos medidos |
| `fallback_v1/places` | `_6.5/fallback_v1/` | só uma pasta | — | vazio de uso |
| Ferramentas | `_6.5/tools/` (`import_printed_wall.py`, `build_kit.py`, `validate.py`…) | ✓ | `import_printed_wall.py` já escreve lugares no formato da app | não lê a camada de tempo |
| Imagem da parede inteira (fake AR) | `Apps/Panorama/Content/PanoramaWall/` (7 tiles 8192 px, 265 MB; overview 16384; manifest; 150 hotspots) + masters em `SM/wall_full/` | ✓, **excluída** por `.git/info/exclude` | escala conferida (azulejo 14,32 cm) | escala absoluta (2391,5 vs 2247 cm publicados) |
| Hand-off da imagem | `_6.5/full_wall_images.md` | ✓ | bom | **não está em `Apps/LivingRoom/`**: está no `_6.5` e as imagens no Panorama |
| PDFs e recortes de impressão (v1, v2, v3) | `SM/wall_photos/` (559 MB) | ✓, ignorado | v3 = zonas de 460/380/430 cm com margem | — |

### 1.2 Camada de tempo (`_6.5/time_layer/`, untracked)
| Peça | No disco | Qualidade | Falta |
|---|---|---|---|
| `time_layer.json`: 213 lugares (150 parede, 63 cidade) | ✓ | posições: parede = polígono do painel; cidade = ajuste geo→painel (x mediana 18,1 cm, p90 82,7; y mediana 10,1) | 103 lugares sem destino depois de 1755; 131 sem data de início |
| 14 eras, 36 eventos, 36 pessoas, 13 estilos | ✓ | todos `curated` = **a verificar** | eventos só com ano (sem dia/mês) |
| 20 vidas «hero» (`curated: true`) | ✓ | sem linha de fonte | uma fonte por vida |
| Níveis de prova `wd`/`curated`/`panel`/`kit` | ✓ (150/76/145/8) | README diz `wd` 78, o JSON tem 76 | — |
| Bandas `wall` 190 · `sky` 15 · `river` 3 · `edge_east` 5 | ✓ | «aproximado», não serve para pin de rua | decisão do céu em casa (README §7.3) |
| README, `state_counts.csv`, previews, `tools/` | ✓ | bom | as ferramentas apontam para a pasta da nuvem |
| Torre: `built_end 1519` | ✓ | — | ver D4 |

### 1.3 Torre de Belém (`SM/places/torre_de_belem/`, ignorado)
| Peça | No disco | Qualidade | Falta |
|---|---|---|---|
| `index.html` (protótipo) | ✓, 18 Dez 11:19 | wall, peek, cartão, linha do tempo, 1892 e hoje, detalhes | **não é igual ao artifact**: é anterior ao 3D e ao tour; só tem um 360 (`pano360.jpg`) |
| `media/`: 15 imagens + `credits.json` | ✓, 5,2 MB | créditos completos (autor, licença, página): 9 CC BY-SA 4.0, 4 domínio público, 1 CC BY 3.0, 1 CC0 | legendas PT/EN no formato da app |
| `then_1892_aligned.jpg` | ✓ | alinhado só a olho | prova do alinhamento |
| `model_3d/model_3d.glb` | ✓, 2,0 MB, 22,7k triângulos, 1 textura 2048 | Y para cima, base em y = 0, ~0,45 unidades de altura (não à escala) | escala real; ver risco KHR |
| `tour_360/`: `tour_graph.json` | ✓ | 79 nós, 389 ligações (com yaw), 8 plantas (`maps/`) | **a remoção de 2 cenas (→ 77, 359 ligações) não está neste ficheiro**; posição de cada nó na planta não está no grafo |
| `tour_360/equirect_2048/` | ✓, 78 jpg, 46 MB, 2048×1024 | 1 nó em falta na origem (`TerraçoBaluarte_006`) | — |
| `tour_360/equirect/` 4096×2048 (145 MB), `cubes/` (277 MB) | ✓ | masters | ficam fora da app |
| `photogrammetry/` (541 MB: 417 frames + 153 Commons) | ✓ | fonte do GLB | fica fora da app |
| Licença do tour | `tour_graph.json › source` | «DGPC 3DVista, **test use only**» | autorização para publicar |

### 1.4 O que a app já tem
| Peça | Onde | Estado |
|---|---|---|
| Relógio por parede, eras, presença de lugares | `WallTime/` (`TimeState`, `WallTimeHost`, `PlaceTimeRule`, `PlacePresenceRule`) | ✓; marcadores não usam |
| `time.json` (eixo anos: 7 paragens 1147 → hoje; eixo dia; zoom de 1755; `date_offers` 1 Nov) | `LivingRoom/Data/time.json` | ✓ só LivingRoom |
| `eras.json` (5: Medieval, Manuelino, Filipino, Barroco, Pombalino) | `LivingRoom/Data/eras.json` | ✓ só LivingRoom; são **estilos**, não épocas |
| Lugar: `built[]`, `lost_in`, `today.state`, `soon`, `regions`, `position` | `Wall/Runtime/Data/PlaceData.cs:105` | ✓; só 1 de 26 lugares da LivingRoom tem datas (`painting` = Paço) |
| Lugar da Torre na LivingRoom | `LivingRoom/Data/places/camera_military.json` («Torre de Belém») | sem cartão, sem média, posição em metros da sala |
| Lugar da Torre no Panorama | `Panorama/Data/places/torre_de_belem.json` | rascunho, `soon`, contorno em cm |
| Registo de média: `kind`, `file`, `credit`, `when`, `regions`; 3D `model.size_m` (tamanho real, maior lado); 360 `panorama.links[] {to, yaw, pitch}`, `group`, `order`, `north` | `Media/Runtime/Data/MediaKinds.cs`, `MediaRecords.cs` | ✓ formato pronto para o tour |
| Planta do 360 (`media.plans`, `on_plan`) | `_media.md` §bloco B2 | ✗ espera maqueta |
| Faces da parede: `x0_cm`, `w_cm`, `h_cm`, `section`, `map` | `Wall/Runtime/Data/WallPlaneData.cs:42`; `Panorama/Data/wall.json` (3 faces = os prints) | ✓; **sem pose da face no mapa** |
| Foto da parede plana | `LivingRoom/Data/app/screens.json` → `images/lisbon_1755` (via `media_resources_path`) | ✓; não é a foto dos prints |
| glTFast 6.19, Addressables 5.0, Immersal | `Packages/manifest.json` | ✓; GLB já carrega (`azulejo_arch.glb`) |
| Média binária | `LivingRoom/Resources/LivingRoom/CardMedia/`; Panorama em `Panorama/Editor/Resources/…` (só Editor) | M2a (`Content/Media/<home>/`) por fazer |

---

## 2. Onde cada peça entra na app

| Fonte | Formato da app | Dono | Lacuna |
|---|---|---|---|
| `lifecycle[]` de cada lugar | `place.built[]`, `lost_in`, `today.state` | Parede (`PlaceData`) / Tempo (`PlaceTimeRule`) | sem lista de eventos; sem `under_construction`, `ruin`, `unknown_before`, `fate_unknown` (a regra só tem Before · Standing · Struck · Gone) |
| `evidence` (wd/curated/panel/kit) | nenhum campo | — | só o autor precisa: vai para `place.note` (já existe, só Editor) |
| `eras[]` (14) | `eras.json` | Tempo (`EraRule`) | o `eras.json` de hoje são estilos; escolher (D6) |
| `styles[]` (13) | nenhum (ou `eras.json` como hoje) | — | lente de estilo é para depois |
| `events[]` (36) | `time.json › axes[years].stops` (só os escolhidos) | Tempo | eventos sem dia/mês → `date_offers` (o «hoje na história») precisa de `md` |
| `people[]` (36) | nenhum | — | ficheiro novo; para depois (D7) |
| `position` (parede, cm do painel) | `place.position` (m) + `regions` (cm) | Parede | — |
| `position.band` sky/river/edge | nenhum | Marcadores | banda fora da parede: depois de 20 Jan (D8) |
| `media/*.jpg` + `credits.json` | `Data/media/m_torre_de_belem_<n>.json` (`credit` = autor · licença · Commons) + binário | Média | legendas PT/EN a escrever |
| `then_1892_aligned` + `now` | registo foto com `then_now` | Média | — |
| `model_3d.glb` | registo `kind: model`, `model.size_m` = maior lado real em m | Média + Contentor (`Object3DRule`) | medir a razão maior lado / altura no GLB |
| `tour_graph.json` + `equirect_2048/` | 1 registo `kind: panorama` por nó; `links` ← `adj` (`to`, `yaw`); `group` ← sala/planta; `north` | Média | planta do 360 (B2); posição do nó na planta |
| Faces impressas + 3 pontos | `wall.json › plane.faces[]` | Contentor no mundo | **campo novo:** pontos da face no mapa (ver §3.3) |
| Foto dos prints | `screens.json › start.picture` (foto da parede plana) | Contentor (U-WALL-BACKDROP) | JPG reduzido para telemóvel |

### 2.1 O script conversor
- **Nome:** `tools/wall_content_build.py` (estende `_6.5/tools/import_printed_wall.py`, que já faz lugares + faces; não fazer outro).
- **Entra:** `time_layer.json`, `printed_dev_wall/…`, `SM/places/<id>/` (créditos, tour, GLB) e um mapa de ids por app.
- **Mapa de ids:** `tools/wall_content/livingroom_ids.json`, ex. `camera_military → torre_de_belem`, `lamp → castelo_de_sao_jorge`, `painting → paco_da_ribeira`, `lamp_religious → se_de_lisboa`, `camera_religious → mosteiro_dos_jeronimos`. No Panorama o mapa é vazio (ids iguais).
- **Sai:** os `places/*.json` (só as chaves de tempo e média; o resto do lugar fica), `eras.json`, `time.json` (paragens escolhidas), `media/m_<lugar>_<n>.json`, e copia os binários escolhidos para a pasta de média da app (hoje `Resources/<App>/CardMedia`, depois da M2a `Content/Media/<home>/`).
- **Uso:** `python tools/wall_content_build.py --app LivingRoom` · `--app Panorama` · `--check` (diz o que mudaria, não escreve).
- **Regras:** correr duas vezes = zero diferenças; nunca apaga texto escrito à mão no Editor (só as chaves que são suas); todo o binário copiado tem o seu registo com crédito; ids em snake_case; avisa um lugar sem data em vez de inventar.
- **Mudar LivingRoom → Panorama** = `--app Panorama` + as poses das faces no mapa novo. Nada se reescreve à mão.

---

## 3. LivingRoom agora vs Panorama depois de 20 Jan

### 3.1 Entra já na LivingRoom
- **A Torre como item de referência** (no lugar `camera_military`, registos `m_torre_de_belem_*`):
  - 15 imagens com créditos; então-e-agora 1892/hoje;
  - o 3D com `size_m` real (torre ~30 m; o maior lado sai do GLB);
  - o 360: **8-12 nós** (um por sala das 8 plantas), com as ligações entre eles; o resto fica na fonte;
  - o cartão a partir do protótipo: história em 30 s, «Its life» (vida), detalhes (regiões na foto), capela (360), 3D, vista do ar.
- **O tempo nos lugares da LivingRoom:** os ~14 lugares que têm par real (Castelo, Sé, Jerónimos, Torre, Paço, Conceição Velha, Casa dos Bicos, Ribeira das Naus, Mercado da Ribeira, Alfama, Ponte 25 de Abril…) recebem `built`/`lost_in`/`today` do conversor. Os `dev_*` ficam sem datas (são testes).
- **A foto real como fundo plano:** `face_print_v2_a` (Belém, onde está a Torre) reduzida a JPG ~4096 px, dentro da U-WALL-BACKDROP.
  - Atenção: os lugares da LivingRoom estão em metros da sala, não sobre o print. Antes de construir, ver como o `FlatWallView` põe os marcadores sobre a foto; se não alinham, a foto plana segue a face (cm do painel), não a sala.
- **As faces impressas com 3 pontos no mapa da sala** (146267): os prints estão pendurados na sala; com a pose de cada face, os POIs do print aparecem no sítio certo em AR já em casa.

### 3.2 Espera pelo mapa Immersal (depois de 20 Jan)
- O mapa da parede final e a pose de cada face nesse mapa.
- `--app Panorama` com os 150 lugares da parede; ajuste das posições no tablet.
- Os 63 lugares da cidade (bandas céu/rio/pontas).
- A migração M2a da média do Panorama (hoje em `Editor/Resources`: não entra numa build).
- As imagens da parede inteira (265 MB) continuam só Editor; nunca na build.

### 3.3 Como mudam as coordenadas
- **Guarda-se sempre:** posição em cm do painel (x para a direita, y para baixo, 0-114). Nunca metros do mapa num lugar.
- **Por face:** 3 pares de pontos (cm na face ↔ ponto no mapa Immersal). É o método dos 3 pontos já decidido no contentor (`_world-container.md` §13), aplicado à face inteira; um 4.º ponto opcional só mostra o erro.
- **Melhores pontos:** os cantos do print (erro simulado 0,14-0,29 cm), com 2 POIs como verificação (`all_pois/README.md`).
- **Na sala:** pose dos prints no mapa 146267. **No museu:** pose do painel (ou de cada troço do U) no mapa novo. Os lugares não mudam.
- **Lugares da cidade:** ajuste geo→painel (erro x ~18 cm, p90 ~83 cm) = «mais ou menos aqui», só nas bandas.

---

## 4. Rondas por ordem
Ordem do BOARD (Modo novo): 1 Kit + 2 Navegação → 3 Cartão → 4 Média → 5 Contentor + On tap → 6 Marcadores + Tempo. As rondas sem Unity podem correr já, ao lado.

| # | Ronda | Tam. | Unity | Design/kit | Código | Editor | Dados | Definições | Navegação | Depende de |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | **U-TL-SOURCE** | S | não | n/a | ferramentas do `_6.5/time_layer/tools` com caminhos locais | n/a | 1519→1520 (D4); `wd` 76/78; remover 2 cenas no `tour_graph.json` | n/a | n/a | D4, D11 |
| 2 | **U-TL-CONVERT** | M | não (só EditMode no fim) | n/a | `tools/wall_content_build.py` + mapa de ids | n/a | lugares, `eras.json`, `time.json`, registos da Torre | n/a | n/a | 1; D3, D6 |
| 3 | **U-GLB-SPIKE** | S | sim, curto | n/a | importar o GLB; ver o material com e sem `KHR_materials_specular` | n/a | `size_m` medido | n/a | n/a | Unity livre |
| 4 | **U-TORRE-ITEM** | M | sim | só kit (página do item, galeria, cartão já existem) | nenhum novo; dados + binários | linhas da Média existentes | 15 fotos, então-e-agora, 3D, 8-12 nós 360 | n/a | caminho da página do item existente | 2, 3; **na validação do Cartão (3) e da Média (4)**: a Torre é o conteúdo dos prints finais |
| 5 | **U-WALL-BACKDROP** (já proposta) | M | sim | maqueta: desfocado ou sala | `FlatWallView` | 1.2.8 Full background | foto do print v2-A | `wall.photo` | n/a | Contentor (5) |
| 6 | **U-FACE-POSE** | M | sim | n/a | pose da face a partir de 3 pontos (`WallFaceRule`) | linha da face: 3 pontos | `plane.faces[].anchors` (campo novo) | n/a | n/a | 5; é a mesma regra dos 3 pontos do item |
| 7 | **U-TIME-DATA** | S | EditMode | n/a | nenhum | Identity › Built/Lost/Today mostra os valores | datas nos ~14 lugares da LivingRoom | n/a | n/a | 2 |
| 8 | U-TIME-PERIOD (`_time.md` #1) | M | sim | nada muda à vista | regra de período em `WallTime` | n/a | n/a | escolha do período (registo de definições) | n/a | decisão `_time.md` ponto 2 |
| 9 | U-TIME-WALL (#2) | M | sim | estado «fantasma» do marcador | `MarkerView` lê `PlacePresenceRule` | n/a | n/a | n/a | n/a | **U-KIT-WORLD-MARK + U-MARK-1** (marcadores antes do tempo na parede) |
| 10 | U-TIME-FIND (#3) · U-TIME-KIT (#4) | S/M · M | sim | barra de períodos no kit | `Find/` | n/a | n/a | n/a | n/a | 8; Pesquisa no kit |
| 11 | **U-TIME-TODAY** | S | sim | oferta existente | `date_offers` | n/a | `md` em ~10 eventos (1 Nov 1755, 5 Out 1910, 25 Abr 1974…) | n/a | n/a | 8 |
| — | 20 Jan: tablet + mapa | — | — | — | — | — | — | — | — | — |
| 12 | **U-PANO-SWITCH** | M | sim | n/a | nenhum | n/a | `--app Panorama`, 150 lugares, poses no mapa novo, M2a da média | n/a | n/a | 2, 6, mapa Immersal |
| 13 | **U-TIME-LIFE** | L | sim | estados novos (em obra, ruína, desconhecido) | `PlaceTimeRule` com lista de eventos | tabela de eventos (1 linha por evento) | `lifecycle[]` no lugar (forma nova) | n/a | n/a | depois do estudo (D7) |
| 14 | U-CITY-BANDS | M | sim | marcadores fora do painel | `MarkerPlaceRule` | n/a | 63 lugares da cidade | n/a | n/a | 13; D8 |

### 4.1 Riscos no Unity
- **glTFast + `KHR_materials_specular`:** o pacote existe e um GLB já carrega; não está visto se a 6.19 lê esta extensão. Sem ela o material pode sair liso ou com brilho errado. Rec.: spike S (#3); se falhar, tirar a extensão no conversor (material metálico-rugoso normal).
- **GLB à escala:** 0,45 unidades no ficheiro; o tamanho vem do `size_m` (maior lado real). Não reescalar o ficheiro.
- **77 × 2048 do 360:** 46 MB em JPG; no Unity, ~1,2 MB cada (ASTC com mipmaps) → ~95 MB só a Torre, contra a base ≤ 150 MB (`_6.0` M15). Rec.: 8-12 nós na app (~15 MB); o tour inteiro só mais tarde, num pacote. Um panorama de cada vez em memória.
- **Imagens grandes:** tiles 7 × 8K (265 MB) e faces PNG de 24 MB: só Editor. Para o telemóvel, JPG reduzido.
- **Importação pesada:** um processo pesado de cada vez, Unity parado, ≥ 4 GB livres (disco tem 6,5 GB).
- **Média do Panorama em `Editor/Resources`:** não entra em build; tem de passar à M2a antes do tablet.

---

## 5. Decisões para ele (cada uma com recomendação)

| # | Pergunta | Rec. |
|---|---|---|
| D1 | Largura do print «v3»: 3 m ou 2-2,5 m? | No disco: o que foi impresso é **v1-C 120 cm, v2-A 240 cm, v2-B 240 cm** (HANDOFF, `Panorama/Data/wall.json`). As v3 (núcleo 360/280/320 cm) têm PDF mas não foram impressas. Rec.: confirmar com uma fita num print; as faces v3 do kit vão para arquivo. |
| D2 | A imagem da parede inteira tem a ver com o mapa Immersal? | Não. É o fundo do fake AR no Editor, em cm do painel. O Immersal só dá a pose de cada face (3 pontos). O mapa do museu faz-se com uma captura real da parede. |
| D3 | A média da Torre fica em SourceMedia ou muda já? | Masters ficam em SourceMedia. O conversor copia só o conjunto escolhido para a pasta de média da app (hoje `Resources/LivingRoom/CardMedia`, depois da M2a `Content/Media/<home>/`). Mudar de pasta = correr outra vez. |
| D4 | Torre: 1519 ou 1520? | 1520, com `approx` e a nota «1519 noutras fontes»; confirmar na ficha da DGPC antes de ser conteúdo. |
| D5 | Licenças (adiadas por ele) | Continuam adiadas, mas o `credit` de cada registo já vai cheio a partir do `credits.json` (custa zero). Bloqueio a lembrar: o tour 360 da DGPC é «test use only» → nunca numa build pública sem autorização. |
| D6 | `eras.json`: 5 estilos de hoje ou as 14 épocas da camada de tempo? | Épocas no filtro (só de 1147, ~8), estilos ficam para uma lente depois. O Filipino de hoje = União Ibérica. |
| D7 | Pessoas e eventos entram na app antes dos testes? | Não. Ficam na fonte; só os eventos que já são paragens do `time.json`. Forma nova (U-TIME-LIFE) depois do estudo. |
| D8 | Lugares da cidade e bandas céu/rio em casa? | Depois de 20 Jan, e só à frente da parede em tamanho menor se o céu não couber (README §7.3). |
| D9 | Quantos nós do 360 na app? | 8-12, um por sala das plantas. |
| D10 | Torre na LivingRoom: renomear `camera_military` para `torre_de_belem`? | Não (parte testes). Mapa de ids no conversor; os registos de média já com o nome real. |
| D11 | Commit das fontes da camada de tempo (hoje untracked)? | Sim: `time_layer.json`, CSV, README e `tools/` (sem o preview de 2,8 MB). Ele decide quando. |
| D12 | Os 103 lugares sem destino depois de 1755 | Estado «desconhecido» visível (fantasma). Pesquisar primeiro só os 26 lugares dos 3 prints, antes do tablet. |
| D13 | «Fotos da parede mais real» | A foto plana passa a ser o print v2-A (Belém) reduzido, na U-WALL-BACKDROP. |

### Notas
