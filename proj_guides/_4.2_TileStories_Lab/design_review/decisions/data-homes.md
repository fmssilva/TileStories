# Onde vivem os dados: app e paredes (DH)
Limites: em que camada vive cada tipo de dado (framework → app → parede → visitante), quem o resolve e como se constrói. Linhas do Editor de cada domínio ficam no domínio; aqui só a casa do dado. Página: `da1_data_homes.html`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`.

> **Tens de decidir (só isto)** (29 Dez; o resto da pergunta «onde guardo a média, git, servidor, download» já está decidido: DH-01..15, `_6.0` §3, `data.md` D4, PUB)
> - **Q-DH16 · «Tudo da Torre numa pasta»: a mesma pasta `places/torre_de_belem/` nas 3 árvores (dados, binários da app, fontes)?** Rec.: **sim**. Uma pasta física única não dá: o Unity importaria os ~1 GB de fontes da Torre. Ver DH-16.
> - **Q-DH19 · O que vai dentro da app instalada e o que se descarrega por parede?** Rec.: **dentro**: código, dados de todas as paredes, tier `essential` (≤ 60 MB). **Descarregado**: tiers `full` + `showcase` + vozes, por parede. Os testes de janeiro ficam com tudo instalado, como já está decidido. Ver DH-19.
> - **Q-DH22 · Servidor da média?** Rec.: **Cloudflare R2**, o mesmo servidor para Android e iOS. Fica no plano gratuito até 10 GB e não paga o tráfego de download. Ver DH-22.
> - O backup das fontes (SourceMedia) já é a pergunta **P6** de `domains/time/panorama_strategy.md`. DH-18 só lhe junta a regra.

## Decisões
- [x] DH-01 (dev 14 dez) · Uma regra, quatro camadas: framework (por omissão, só leitura) → app (`Apps/AppData/`, partilhada por todas as paredes) → parede (`Apps/<Wall>/`) → visitante (fatias no telemóvel); cada tipo de dado é «só app», «app + override da parede» ou «só parede» · rec. (🔔 Q1; muda `_6.0` §9 «cada pasta em Apps/ é a sua app até M14b» e `I_data_and_assets` Decisão 1) · DA1 (14 dez) · —
- [x] DH-02 (dev 14 dez) · `Apps/AppData/` tem a forma de uma parede sem o que é da parede: `Data/` (os ficheiros da tab App, hoje `Data/app/`) + `Content/` (binários partilhados: `Voice/`, `Media/app/`); sem `wall.json`, cena, `Scripts/` nem `Tests/`; uma pasta sem `wall.json` nunca é uma parede · rec. · DA1 · —
- [x] DH-03 (dev 14 dez) · Um só dono da procura: `WallDocumentScopes.Root(scope, wall)` (Wall, `Wall/Runtime/WallData/WallDocumentFamily.cs`) dá a pasta de cada família pelo seu `Scope` (App → `Apps/AppData/Data`, Wall → `Apps/<Wall>/Data`); o caminho da família perde o prefixo `app/`; store, validador, migrador, bake, push ao vivo, fonte de dados em runtime e importador de vozes leem só por ele · rec. · DA1 (HOW 1: código puro sobre o `Scope` que já existe; não tabela nem registo novo) · —
- [x] DH-04 (dev 14 dez) · Override = o par que já existe (ficheiro da app + ficheiro da parede, vazio = o valor da app: `app/world`+`world`, `app/media`+`media-kit`, `app/feedback`+`feedback`); um par novo só por decisão do domínio; nunca um override genérico por campo (ED-02, ED-09) · rec. · DA1 · —
- [x] DH-05 (dev 14 dez) · Só app: tema e design (`design.json`), perfis, política, ecrãs, On tap, som (`sound.json`), modelo da mascote, pacotes de voz, média da app · rec. · DA1 · —
- [x] DH-06 (dev 14 dez) · App + override da parede: o contentor no mundo (`world`), o kit de média (`media-kit`), o feedback, as palavras de interface (parede → app → framework, mesma língua), o conjunto de voz (a app escolhe, a parede pode mudar), o tema da parede (planeado em `_6.0` §3) · rec. · DA1 · —
- [x] DH-07 (dev 14 dez) · Só parede: identidade, línguas, plano, tracking (mapa Immersal), lugares, zonas, aspeto dos marcadores (`markers.json`; cada parede tem a sua escala, HANDOFF §5.4), símbolos (com o da framework por omissão), tempo e eras, georreferência, termos, cartão, guião do guia, fundos só do Editor · rec. · DA1 · —
- [x] DH-08 (dev 14 dez) · Vozes: um pacote por conjunto × língua para a app inteira em `Apps/AppData/Content/Voice/<set>/<lang>/`; o importador junta as falas de todas as paredes (a chave é o hash do texto: a mesma fala = o mesmo clip) e o manifesto é a união; grupo `voice-<set>-<lang>` igual; acaba o «ganha a última parede» (U-FX6 Q-B) · rec. (🔔 Q2) · DA1 · —
- [x] DH-09 (dev 14 dez) · Addressables são do projeto: cada grupo entra em cada build (os 7 com `IncludeInBuild = 1`, `spike-video-lz4/raw` incluídos); uma build = uma app = todas as suas paredes; grupos de spike/dev nunca numa build de lançamento (`DevFeatureBuildGuard`); o grupo solto `symbols-Wall` sai · rec. · DA1 (visto em `AddressableAssetsData/AssetGroups/Schemas`) · —
- [x] DH-10 (dev 14 dez) · Bake: `StreamingAssets/app/` uma vez + `StreamingAssets/<Wall>/` por parede; `BakedWallDataSource` lê as famílias App de `app/` · rec. · DA1 · —
- [x] DH-11 (dev 14 dez) · Visitante: as fatias ficam da app (uma por ficheiro, sem chave de parede); quando uma app tiver mais de uma parede (M14b), as fatias com ids só únicos na parede (cartão, guia, percursos, álbum) guardam-nos com o id da parede · rec. · DA1 · —
- [x] DH-12 (dev 14 dez) · Fundos só do Editor/dev (as faces e os tiles do Panorama) vivem em `Apps/<Wall>/Dev/` (nunca na lista de build), não em `Content/` · rec. · DA1 + HANDOFF §5.3 · —
- [x] DH-13 (dev 14 dez) · A Framework nunca nomeia uma parede: o valor por omissão `"LivingRoom"` de `WallSession.wallFolder` sai (fica vazio; cada cena diz a sua) · rec. · DA1 · —
- [x] DH-14 (dev 14 dez) · Editor: a tab 1 App edita `Apps/AppData/` seja qual for a parede aberta; as outras tabs editam a parede aberta (escolhida no topo); uma linha com override mostra vazio = «da App: <valor>»; o chip de âmbito vem do `scope` do índice · rec. · DA1 · —
- [x] DH-15 (dev 14 dez) · Migrações por ordem: (1) resolvedor `Root` sem mover dados → (2) criar `Apps/AppData/`, mover `LivingRoom/Data/app/*` (com .meta), guardas que varrem `Apps/*` saltam pastas sem `wall.json` → (3) bake `StreamingAssets/app/` → (4) vozes juntas em AppData → (5) Addressables: spikes fora do lançamento, `symbols-Wall` fora → (6) `WallSession` sem parede por omissão → (7) fundos do Panorama para `Dev/` (com OK) → depois, cada um no seu bloco: camada de palavras da app, média em `Content/Media/app/` (M2a), conjunto de voz como linha da app (M5a), fatias com chave de parede (M14b) · rec. · DA1 · —

### Média: guardar, empacotar, entregar (29 Dez)
O que já estava decidido: `Data/` = texto, `Content/` = binários em LFS, carregados pelo id da média (`_6.0` §3). As fontes ficam fora de `Assets/`, em `SourceMedia/<Wall>/`, git-ignoradas. Os grupos Addressables são gerados dos registos de média (secção × tier). Os pacotes ficam em `PackService` e passam pela regra do Wi-Fi. O alojamento remoto fica para fevereiro (PUB, `data.md` D4). Até lá, toda a média vai instalada na app.

As lacunas, vistas no disco hoje:
- os registos estão soltos em `Data/media/m_<id>_<n>.json` e os binários por tipo em `Resources/<Wall>/CardMedia/{images,video,audio}`;
- a média do Panorama está em `Editor/Resources`, que não entra na build;
- o `.gitattributes` não tem regra LFS para `.glb` nem para `.bytes`;
- as fontes não têm backup (2,1 GB no Panorama);
- `PanoramaWall` (324 MB) só está excluída em `.git/info/exclude`, e só nesta máquina;
- `m_BuildRemoteCatalog: 0`;
- só existe `InstalledPackSource`;
- não há servidor escolhido.

- [ ] DH-16 · **Pasta do lugar = o mesmo caminho nas 3 árvores.** Para a Torre:
  - `Apps/Panorama/Data/places/torre_de_belem.json`: o lugar, o texto e o cartão;
  - `Apps/Panorama/Data/media/places/torre_de_belem/m_torre_de_belem_<n>.json`: um ficheiro por registo, como a U-CARD-MEDIA-DATA construiu. Substitui o `media/<home>.json` único de `_6.0` §3;
  - `Apps/Panorama/Content/Media/places/torre_de_belem/<role>[_<nn>].<ext>`: os binários prontos para a app;
  - `SourceMedia/Panorama/places/torre_de_belem/`: as fontes.
  - O Editor ganha no nó do lugar um botão «Pastas do lugar», que abre as 3.
  - **Alternativa: uma só pasta** `Apps/<Wall>/Places/<id>/` com tudo. Rejeitada: as fontes (vídeo, fotogrametria, `.blend`, equiretangulares mestres) teriam de entrar em `Assets/` e o Unity importava-as; também partia `Data/` ≠ `Content/`, de que vivem o bake, as famílias e o validador.
  - rec. · `_6.0` §3 regra 1 · —
- [ ] DH-17 · **Fonte vs exportação, por lugar.** Em `SourceMedia/<Wall>/places/<id>/` uma pasta por tipo: `media/`, `model_3d/`, `photogrammetry/`, `tour_360/`, `video/`, `audio/`. Cada uma traz:
  - os originais e os ficheiros de trabalho (`.blend`, fotogramas, mestres 4096);
  - um `sources.json` com, por ficheiro: url, autor, licença, página, data e hash. É o formato do `credits.json` da Torre.
  - Só o conversor passa ficheiros para `Content/`: o conjunto escolhido, já exportado.
  - **A casa do crédito e da licença na app é o registo de média** (`credit`, `licence`, `review`). O `sources.json` é só a entrada do conversor. Nunca há um `LICENCES.md` à parte.
  - Uma exportação derivada (ex.: `then_1892_aligned`) herda a licença da fonte.
  - rec. · `torre_de_belem/README.md`, `panorama_strategy` §4 · —
- [ ] DH-18 · **Git, LFS e backup.**
  - **Git (texto):** `Data/**`, `tools/wall_content/sources.json` (os hashes das fontes, P6) e os README das fontes.
  - **LFS (binários prontos para a app):** `Content/**`. Juntar a regra `TileStories/**/*.glb lfs` antes do primeiro commit da Torre, e o mesmo para `*.gltf`, `*.ktx2`, `*.webm`, `*.m4a` e `TileStories/Assets/Apps/*/Content/Tracking/*.bytes`.
  - **Só backup, nunca git:** `SourceMedia/**` e os fundos só do Editor (`PanoramaWall`, até DH-12 os mudar para `Dev/`; nessa altura passam para `.gitignore`, não `.git/info/exclude`).
  - **Os números:**
    - LFS em uso hoje: ~54 MB;
    - o GitHub Free dá 10 GiB de armazenamento + 10 GiB de tráfego por mês, e um clone novo descarrega o LFS todo ([GitHub](https://docs.github.com/en/billing/concepts/product-billing/git-lfs));
    - o conjunto escolhido da Torre ≈ 25 MB; uma parede pronta para a app ≈ 150-400 MB (`data.md` §2): cabe;
    - as fontes do Panorama, 2,1 GB, não cabem;
    - o pack do repositório já tem 3,23 GiB.
  - **A regra do backup:** depois de cada fonte nova, `tools/wall_sources.py backup <Wall>` corre `rclone sync` para o destino de P6 e atualiza o `sources.json`. O conversor falha com uma mensagem clara quando falta uma fonte ou o hash mudou.
  - rec. · `panorama_strategy` P6 · —
- [ ] DH-19 · **Pacotes por parede** (corrige DH-09 para depois da PUB; até lá DH-09 fica):
  - os grupos gerados passam a ser `<wall>-s<n>-<tier>`, com os labels `wall:<id>`, `section:<n>` e `tier:<t>`;
  - `essential` vai local, dentro da instalação;
  - `full` e `showcase` vão em grupos remotos. As vozes são `voice-<set>-<lang>`, remotas, e as frases partilhadas pela app inteira (DH-08) ficam num grupo da app;
  - teto da base ≤ 150 MB (M15; o Play aceita uma base até 200 MB comprimidos, [Android FAQ](https://developer.android.com/guide/app-bundle/faq));
  - a média da app (`Media/app/`) e o `essential` de cada parede vão instalados;
  - o resto descarrega-se por parede, depois da instalação, e só quando o visitante a escolhe.
  - **Janeiro:** tudo instalado (`InstalledPackSource`, já decidido).
  - rec. · `data.md` §3.3, D4 · —
- [ ] DH-20 · **Um comando publica uma parede:** `python tools/wall_publish.py <Wall> --platform android|ios [--upload]`. Os passos:
  1. o conversor (`wall_content_build.py`) passa das fontes ao `Content/` e aos registos;
  2. a validação: nenhum binário sem registo, nenhum registo sem crédito, os orçamentos de `policy.json`;
  3. o Unity em batch gera os grupos a partir dos registos e corre o build de conteúdo Addressables para `ServerData/<platform>/`;
  4. escreve `wall_manifest.json`: `{wall, content_version, min_app_version, packs[] {label, bytes, hash}}`;
  5. com `--upload`, envia (DH-22).
  - **Formatos:**
    - imagens: ASTC (6×6 no telemóvel), no máximo 2048;
    - vídeo: H.264 MP4 720p/1080p, ~4-8 Mb/s;
    - 3D: `.glb` importado pelo glTFast como asset do grupo, `size_m` no registo;
    - 360: 8-12 nós em 2048×1024 JPG (ASTC no Unity), o tour inteiro como `showcase`.
  - Um bundle tem no máximo ~16 MB, porque o download retoma bundle a bundle (DH-21).
  - Precisa do Unity (batch), um trabalho de cada vez.
  - rec. · `integration_plan` §2 · —
- [ ] DH-21 · **Runtime:** um só dono, `AddressablesPackSource : IPackSource` (Services, ao lado de `InstalledPackSource`). O `PackService`, a regra do Wi-Fi, a fatia `packs` e o `DownloadsView` ficam como estão.
  - **Tamanho:** `GetDownloadSizeAsync(wall:<id>)`, que já desconta o que está em cache ([Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@2.8/manual/remote-content-predownload.html)).
  - **Download:** `DownloadDependenciesAsync`. A retoma é bundle a bundle: os bundles já em cache não voltam a vir.
  - **Atualizações:** catálogo remoto, com «Only update catalogs manually». O arranque, quando há Wi-Fi, compara o `content_version` do manifesto, oferece «Atualizar · <MB>» e só descarrega o que mudou.
  - **Offline:** lê da cache.
  - **Espaço:** compara com `IFreeSpace` e os orçamentos de `policy.json` (avisa, nunca bloqueia).
  - **Apagar uma parede:** `ClearDependencyCacheAsync(wall:<id>)`, mais o estado da fatia.
  - **As 6 dimensões:**
    - design: a linha da parede em Settings › Downloads (tamanho, progresso, Atualizar, Apagar), com as peças do kit que o `DownloadsView` já usa;
    - definições: as chaves que existem (`packs.wifi`, `stream`, `offer`), nenhuma nova;
    - navegação: Settings › Downloads; escolher a parede antes do AR fica para M14b;
    - Editor: nó 1.5 Policy, como hoje.
  - rec. · `PackService.cs`, `PackSources.cs` · —
- [ ] DH-22 · **Alojamento: Cloudflare R2**, um bucket público só de leitura com os ficheiros de `ServerData/<platform>/<wall>/<content_version>/`, mais um `latest.json` por parede.
  - **Custo:** 10 GB de armazenamento grátis, depois $0,015/GB-mês; o tráfego de saída é grátis ([R2 pricing](https://developers.cloudflare.com/r2/pricing/)). 3 paredes × 2 GB × 2 plataformas ≈ 12 GB ≈ $0,03 por mês, com qualquer número de visitantes.
  - **Upload:** `rclone`, a partir do PC do dev ou da CI.
  - **Chaves:** a chave de escrita fica em `.secrets/keys.env` (`R2_ACCESS_KEY_ID`, `R2_SECRET_ACCESS_KEY`) ou nos segredos da CI. A app não leva chave nenhuma (leitura pública). Recebe uma linha em `__Services_And_Keys.md` quando a conta for criada.
  - Usar um domínio próprio, não o `r2.dev`, antes da loja (inferido: o r2.dev tem limites para produção).
  - **Alternativas:**
    - Unity CCD: 50 GB/mês de tráfego grátis, depois $0,08/GB; integra com Addressables ([Unity](https://unity.com/products/gaming-services/pricing));
    - Firebase Storage: exige o plano Blaze desde fev. 2026, 5 GB grátis ([Firebase](https://firebase.google.com/pricing));
    - Play Asset Delivery: 1,5 GB por pacote, 4 GB no total, 100 pacotes, só Android, e cada mudança de conteúdo pede uma release na loja ([Play](https://support.google.com/googleplay/android-developer/answer/9859372));
    - Apple Background Assets: alojado pela Apple, 200 GB e 200 pacotes por app ([Apple](https://developer.apple.com/help/app-store-connect/reference/apple-hosted-asset-pack-size-limits)); os On-Demand Resources estão obsoletos desde o iOS 27 e deixam de ser aceites em apps novas no início de 2027 ([Apple](https://developer.apple.com/help/app-store-connect/reference/on-demand-resources-size-limits/)).
    - Rejeitadas por agora: são dois pipelines e o conteúdo fica preso à release.
  - rec. · `data.md` D4 · —
- [ ] DH-23 · **Migração por ordem, compatível com o 20 Jan** (o dia muda só o mapa e as âncoras, `panorama_strategy` §2.2):
  - (0) já, sem Unity: o backup das fontes (P6), o `sources.json` e as regras LFS de DH-18;
  - (1) U-PANO-READY: `Panorama/Editor/Resources` passa para `Content/Media/places/<id>/` e os registos para `Data/media/places/<id>/` (DH-16), na mesma ronda;
  - (2) M2a: o mesmo na LivingRoom, com os mesmos bytes antes e depois;
  - (3) os passos de DH-15 (AppData, `Dev/`);
  - (4) depois dos testes, na PUB: grupos por parede (DH-19), `wall_publish` (DH-20), R2 (DH-22), `AddressablesPackSource` (DH-21) e a primeira medição de download.
  - Nenhum passo muda posições nem ids.
  - **Rondas:**

    | Ronda | Tamanho | Unity | O que faz |
    |---|---|---|---|
    | U-DATA-LFS | S | não | regras LFS, `wall_sources.py`, `sources.json` |
    | U-PANO-READY | M | sim | já existe; junta-lhe DH-16 |
    | M2a | já planeada | sim | LivingRoom |
    | U-PUB-HOST | S | não | conta R2, bucket, upload com rclone |
    | U-PUB-PACKS | L | sim | grupos por parede, `wall_publish`, `AddressablesPackSource`, linha de Downloads |

  - rec. · `_6.0` M2a, PUB · —

## Rejeitado / substituído

## Conflitos / por confirmar
- [x] DH-C1 (dev 14 dez) · DH-01 muda a linha «cada pasta em Apps/ é a sua app até M14b» (`_6.0` §9, por recomendação de revisão) e a Decisão 1 de `_6.15/I_data_and_assets.md` §2 (definições da app escritas duas vezes); a opção A mantinha-a, a C era o alvo M14 dessa revisão (`Apps/<App>/` com várias paredes) · 🔔 ao dev · **Recomendado: B** (`Apps/AppData/`) · DA1 · —
- [x] DH-C2 (dev 14 dez) · Vozes: um pacote por app (DH-08) contra um por parede (grupos `voice-<wall>-<set>-<lang>`, como os símbolos) · 🔔 ao dev · **Recomendado: um por app** (as chaves por hash juntam sem perda; todas as builds já levam todos os grupos) · DA1 · —
