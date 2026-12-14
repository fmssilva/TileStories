# Pontas soltas · geral (Lab, Unity, antigas)
Cada uma com dono ou recomendação; vinda do Refresh §10.9 (13 dez).
- **Páginas antigas 👀** (OT7, WP2, WP3, UAR1, A+B 2.ª, V7g): rec. fechar OT7/WP2/WP3 (substituídas por OT-126..132 e WP7); UAR1, A+B e V7g → perguntar-lhe se ainda têm perguntas abertas (V7g: 4 perguntas do Explorar/Procurar/Tu → domínio Pesquisa).
- **Densidade do vidro Premium escuro no Unity** (sem desfoque vê-se o fundo; Lab 0,92) → tab App, decidir com prints.
- **Unity:** DC-119 ✓ (tolerância 1 no `TsAvatarButton`: aplicar no próximo bloco Unity, guarda verde depois) · DC-120/121 limpeza · `CardGalleryTests` ~27 min (DC-124) · próximo CORE: + UiKit/LiteralGuard/DomainCategory guards e CardFlowSceneTests (U-DC5 tocou-lhes) · voz real no Botão avatar (DC-108) · gravação real do micro (RECORD_AUDIO) com o M15 Ask · a pesquisa (Find) adota o avião/micro do TsField (DC-93) na sua ronda · TaxonomyTableClickTests.OutlineLabelCell · drawers mortos looks.focus-ring/motion-level · o guarda de literais conta transformações calculadas · M3c fora do `builtBlocks` · marcadores pequenos na parede sem RA · Tempo: ordem do 3.3.1, linha «The axes», port dos looks da hora do dia, dono do `time.grows` · Adaptive Performance provider (com o aparelho) · README do kit do guia: linhas da voz do telemóvel (`_6.10` §3 l79, §5 Q6 l128-129, §6 l152 e l164) · GUIDs dos grupos de voz (`__mixed_TODOs`) · M13c (com o PUB) · FULL: partir a PlayMode da Framework em grupos de ≤ 15 min.
- **Lab:** test15c/geo-way · ponto «off» fraco no botão branco · painel RA corta em telemóvel deitado (→ Formatos) · «Use the wall photo» só na sessão · reencontrar a parede · SystemNotice/Taxonomy antigos · Aurora a 5 cliques · vermelhos antigos: test9t, test11l [one], test11z [ontap], test10p, test10i/10j, test10x · receita da cópia do CORE: juntar `Services/Runtime/Ui/Theme/Generated/` ao `git archive` · `export_lab_theme.js` parte desde a V7a · auto-teste com 1410 «NO EFFECT» → triagem · testes talvez desatualizados pelo E1: test11n, test9y, test13d, test9l, test9k.
- **Antigos, por confirmar:** descrições com mais de 15 palavras (953) → STRICT · renomes pequenos (POISearchIndex → SearchIndex…) · regravar `rt_ambient` · Places tab só linhas visíveis · Sentry · `TsMediaFrame`/`TsMaskedImage` (→ Média) · kit M3 depois da L2c (kits só referência: largar?).
- **PW1 (13 dez):** (a) LFS: `Apps/Panorama/Content/PanoramaWall/**` (324 MB) e `Apps/Panorama/Editor/Resources/Panorama/CardMedia/**` (12 MB) não estão no git; sem eles os testes Panorama falham num clone limpo → pergunta ao dev. (b) Ícone de `squares_landscape` = âncora provisória → decisão de aspeto. (c) Cartão do Castelo no dev scene: o painel do guia tapa o título e o caminho mostra «360 stand-in…» depois de media.Close() → ver em U-MD15 / caminho. (d) v2-A/v2-B no retrato: marcadores pequenos a ~4,5 m (só vista dev).

- **Esquemas gerados (14 dez):** `_6.3_M1_Data_Kit/schemas/*.schema.json` por regenerar com os outros (o gerador `livingroom_split.py --schemas` está desatualizado face ao modelo C#); falta o de `eras` (família nova `eras.json`).
- **terms.json → família de registo (14 dez):** mover glossário + `synonym_groups` para fora de `WallConfigData` — bloco próprio; depois decidir se as eras (`eras.json`) se juntam.

## Reds found by U-TI-ERA's EditMode run (14 dez ~03:00) — fix round U-FX3 after U-MD8b-2
- DefaultsPinnedTests: pinned list lacks TileStories.Data.WallFace (PW1, 0251415).
- EditorPartRegistryTests: index owners U-MD2a / U-MD3a extra (Média lane).
- WallDataBakeTests: bake writes media/m_lamp_*.json (10 record files now) — expectation not extended.
- WallDataStoreTests ×2: a save writes places/painting.json, not byte-identical (PW1 place fields?).
- Lane rule learned: a saved file must compile while another lane holds Unity.
- U-TI-ERA (14 dez): Eras list under 8.2 has no heading of its own (part inline) — sits beside Glossary unlabelled → add an «Eras» heading in U-FX3. New unnamed era shows er_new in the warning.
- Architect, after U-MD8b-2 commit: `.gitattributes` eol=lf for `TileStories/Assets/Apps/**/Data/**/*.json` (core.autocrlf=true makes data json CRLF on checkout → byte-identity tests break). Renormalize carefully (Unity open: no checkout).
- WallTime round: a new unnamed era shows its key er_new in the warning (editor-rows §4 names-not-ids).
- Editor: the «Eras» foldout title uses the shell's default colour, Glossary/Texts check are gold (legacy Detail Card colour) — decide one rule for part titles.
- Editor.log size reads stale on this machine (U-FX3): wait with get_test_job wait_timeout, not the log size → check unity-test-run skill.
- Code-health: LiveSync completeness guard could skip `[AuthorOnly]` fields on its own (reason already on the attribute) instead of one `Excluded` line each (U-FX5 Q1).
- Test infra (own round + CORE): `CardTestInput.WatchTransitions` listens on the panel root, but UI Toolkit transition events stay on their element, so `UntilSettled` never waits for USS fades (U-FX5 Q1). Fix: register on the transitioning elements or poll resolvedStyle; U-FX5 used a local `UntilFaded`.

- [ ] EditorIndex.json: nós 0.10, 1.2.12 e 3.1.8 sem `lab.node` → o `build.py` do Lab falha (assert). Corrigir no próximo bloco Lab/Editor (visto no MD21, 14 dez).
