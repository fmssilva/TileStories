# Auditoria V2c (9ed9c29) contra `ontap.md` e `wall-panel.md`
Prints: `design_review/v2c/` (t_* = On tap, c_wall_* = tablet, c_mini_* = Mini). Base: telemóvel ao alto, EN, M. ✅ bate · ❌ partido · — não se vê nas prints (fica para a próxima ronda de prints).

## ❌ Partido
- ❌ OT-05 + OT-06 · Cacho sem ponto de mão: os pequenos não têm fios; o fio principal vai do marcador ao balão Guia, não ao nó do balão principal (o código `TAP_DECL.bunch.hand_pt` existe, o desenho não o mostra) · t_open__playful, t_media__playful, t_saved__playful
- ❌ OT-07 · Pequenos todos do mesmo tamanho (as sementes `bunch.sizes` não se veem) · t_open__playful
- ❌ OT-08 · Sem assimetria: os 4 numa fila em arco simétrica debaixo do principal; não sobem até à foto; Guia não é maior (~27 % vs 22 %) · t_open__playful
- ❌ OT-12 / OT-13 · Principal no Playful (Guia) não é acento: creme no claro, navy no escuro (no Premium a pílula de acento está certa) · t_open__playful, t_media__playful_dark
- ❌ OT-19 · Linha não está na cor da face do painel: Premium = núcleo preto + halo branco sob painel de vidro claro; Playful escuro = linha creme sob balão navy · t_open__premium, t_media__playful_dark
- ❌ OT-20 / OT-C2 · Marcador aberto com anel duplo (navy/branco) por cima; Dev V2 «o contorno não se mexe» · todas as t_*
- ❌ OT-26 · Média aberto não usa o Selecionado da tab App: Premium só anel azul (não disco cheio de tinta); Playful só aro laranja (não carregado no lábio, tom fundo) · t_media__premium, t_media__playful
- ❌ OT-45 · Traço curto sob Média mais grosso e arredondado que o traço longo no Playful (devem ser iguais); Premium ✅ · t_media__playful
- ❌ OT-47 · Botões da 2.ª linha pouco compactos (pílulas ~60 px de altura, iguais às da fila principal) · t_media__premium, t_media__playful
- ❌ WP-02 / WP-45 / WP-54 · Tablet sem linha até ao marcador e a tapar o marcador e o modelo do lugar (a âncora nunca se esconde); só c_wall_guide__premium mostra a linha · c_wall__premium, c_wall__playful, c_wall_moved__premium
- ❌ WP-52 · O solver põe o tablet em cima da caixa do lugar (modelo e marcador), que devia evitar · c_wall__premium, c_wall__playful
- ❌ WP-04 · Playful: o herói não vai até à borda (margem dentro da moldura); Premium ✅ · c_wall__playful
- ❌ WP-48 / WP-C7 · Escada «Painel aberto › Azu»: o Azu fica por cima do tablet e do cartão acostado (tapa o botão Sobre) · c_wall__premium, c_wall__playful, c_wall_moved__premium, t_docked__playful
- ❌ WP-20 / WP-C3 · Mini com o guia a falar sem foto (V1f4 ✅ pede foto+nome); o nome corta-se na mesma («The Ribeira…») · c_mini_guide__*, c_mini_stop__*, c_wall_guide__premium
- ❌ WP-28 · Estado mexido: nome em 2 linhas e «On the wall · t…» apertados ao lado de «Back to its place» · c_wall_moved__premium
- ❌ WP-19 / WP-C4 · Caixa da imagem diz «Azu is showing …» (a regra tira as frases «Azu is …») · c_mini_image__premium

## Menores (registar, não bloqueiam)
- Playful: palavras dos pequenos («Guide», «Save») passam por cima do lábio/contorno do balão (folga das peças desenhadas, ST/V7i) · t_open__playful
- Playful: a 2.ª linha (Then & now) passa por cima do fio principal · t_media__playful
- Cartão acostado: ponto solto «· ← 5 m» antes da distância · t_docked__playful

## ✅ Bate
- On tap: OT-01, OT-03, OT-09, OT-10, OT-11, OT-15, OT-16, OT-18, OT-21 (etiqueta com bolinha), OT-22 (Sobre céu, Média rosa, Guardar menta), OT-24, OT-25, OT-27 (coração cheio + «Saved»), OT-28, OT-31, OT-32 (t_docked), OT-35, OT-43, OT-44, OT-46, OT-48 (Radial como opção, tapa Sobre/Guia como dito), OT-49
- Tablet: WP-01, WP-03, WP-05, WP-06 («Back to its place» no Mini), WP-07, WP-08, WP-15, WP-16 (Premium)
- Mini: WP-17, WP-18, WP-21, WP-22, WP-24 («Stop the visit?» sem bloquear), WP-25, WP-26, WP-27, WP-29
- World container: WP-40 (tablet a ~60 %), WP-47 (uma linha, um encaixe)

## — Não se vê nas prints
OT-02, OT-04, OT-14, OT-17, OT-23, OT-29, OT-30, OT-33, OT-34, OT-36…OT-42, OT-50…OT-54, WP-09 (frase acesa), WP-10…WP-14, WP-23, WP-30…WP-38, WP-39, WP-41…WP-44, WP-46, WP-49…WP-51, WP-53, WP-55…WP-58
