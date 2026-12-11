# Plano Unity · Visitar um lugar (cartão + Guia no lugar) · U-DC4..U-DC21
Lei: `design_review/decisions/detail-card.md` (DC-01..298; DC-230+ cada linha nomeia o seu bloco, aceites 10 dez). Desenho: `design_review/dc3_visitar_lugar.html` (secções DC4..DC7; prints `dc3/`). Telemóvel ao alto primeiro.
- **Cada bloco tem o seu pacote** em [`U-DC/`](U-DC/_README.md): o implementador lê `U-DC/_README.md` (regras comuns, mapa de nomes) + o pacote do bloco e nada mais. As decisões estão copiadas por inteiro em cada pacote.
- Numeração: U-DC0..3 já existem (U-DC1 = fluxo do cartão). Este plano: U-DC4..U-DC21. U-DC11 mantém o número (marcador) mas corre depois do U-DC20 (DC-228).
- **Fora deste plano (DC-98):** Média, Jogos e Visitar/«Learn more». Da Média só o mínimo para o Guia: o registo de imagem com `regions[]` (U-DC16) e o prefixo `p:`/`m:` do resolvedor como ponto de extensão vazio. O agente (ferramentas `list_targets`/`show`) → Ask M15: este plano entrega o contrato.
- **Barra de navegação (DC-97/118):** o `TsNavBar` como está.
- **OK dele (limpezas entre domínios):** U-DC4 (DC-74 ✓), U-DC11 (DC-88 ✓), U-DC13 (DC-160 ✓), U-DC14 (DC-176 ✓), U-DC15 (DC-200 → DC-210..216 ✓ 10 dez), U-DC18 (✦ da barra principal, DC-192 ✓ 10 dez). Nada por pedir.
- Cada bloco = uma ronda de worker: motor (dados, regras, linhas do Editor, testes) → pele → prints antes dos testes (skill `visual-check`). Testes = só os do bloco (filtro no pacote); CORE/FULL só por ordem do Arquiteto.

## Feito
| Bloco | O quê | Commit |
|---|---|---|
| ✓ U-DC4 | painel do guia e ação `"menu"` no Guia; `ActionDef.Opens`; `OverlayDef` por formato + `Cta` (DC-55, 74, 109) | 84c3db6 |
| ✓ U-DC5 | `MascotProfile`, `TsAvatarButton`, `TsPanel` CTA + Top row inset, ícone send, Gold ink (DC-57, 61, 62, 64-66, 69, 72, 73, 75, 76, 83, 93, 95, 101, 106, 107, 110, 111) | 84c3db6 |
| ✓ U-DC6 | `TsVoiceRecorder`, `TsField` 1-3 linhas, barra de perguntar levantada (DC-58, 68, 78, 81, 84, 90, 92, 99, 100, 102, 104, 112-117, 163) | 0ff9015 |
| ✓ U-DC7 | secções Guide·About·Stories·Media·Games·Visit, item Guia, Guia a flutuar, faixa do topo, herói sem Listen (DC-01..06, 10..16, 20, 31, 43, 44, 54, 56, 59, 79, 96, 97, 103, 118, 119, 142, 183) | 1c8e73b |
| ✓ U-DC8 | `GuidePanelView` em 3 sítios, `AskContextRule`, `SuggestedAsksRule`, herói a altura Half (DC-19, 21, 40, 41, 45-47, 49, 50, 67, 125, 126) | e0dc148 |
| ✓ U-DC9 | `show_block`/`show_media`, `GuideShowRule`, `GuideThread`, `CardShowMark` anel (DC-77, 85-87, 127-137) | 89854f1 |
| ✓ U-DC10 | oferta «card.ask» (DC-22, 48, 72, 138-143) | b212f14, d3c7d03 |
| ✓ U-DC12 | spike de custo no tablet (DC-154, 160, 227, 233) | 5a58b6e |
| ✓ U-DC13 | `TsLight` Live, cometa, véu vivo, chat «Levantadas» (DC-230..233, 278..290) | 92200aa, 0edb178, aabb203 |
| ✓ U-DC14 | `TsReadAlong` leitura acesa (DC-234..236, 263, 264) | a5fe80d, 392eeb5 |
| ✓ U-DC15 | `TsShowFrame`, endereços, `show` (DC-237..240, 259..262) | da7551e, 0f0c0c7 |
| ✓ U-DC16 | pormenores desenhados no Editor (DC-241..244) | 502c120 |
| ✓ U-DC17 | a mão navega (DC-245..249) | 58a80db |
| ✓ U-DC18 | um só Azu (DC-250..253) | 11db2fb |
| ✓ U-DC19 | contrato da mascote (DC-254..258) | 9f2ac3a |
| ✓ U-DC20 | o Azu no cartão (DC-265..271) | 4aa1527 |
| ✓ U-DC11 | lugar escolhido sempre guiado, moldura no mundo, Locate fora (DC-272..277) | 84a555a, 734b571 |
| ✓ U-DC22 | faixa do topo LY2-38, formatos do domínio, pausa do cometa, voz real na cápsula, ✕ 32 pt (DC-291..299, LY2-39..43) | ded492f, e2043c5 |
| ⏳ U-DC21 | o Azu na parede: espera o modelo 3D (6 jan); leva LY2-08, DC-178/191/197, luzes quentes, clips `point`/`sit_on` | — |

## O que falta · pacotes
| Bloco | Pacote | Tam. | Tipo | Depende de | Porta |
|---|---|---|---|---|---|
| U-DC12 · Spike: custo no tablet | [U-DC12](U-DC/U-DC12.md) | S | motor | – | já |
| U-DC13 · `TsLight`, painel Live, cometa, véu vivo | [U-DC13](U-DC/U-DC13.md) | L | motor + pele | U-DC12 (não trava, DC-227) | motor já · pele após LY2 |
| U-DC14 · `TsReadAlong` (leitura acesa) | [U-DC14](U-DC/U-DC14.md) | M | motor + pele | U-DC13 (cauda = `TsComet`) | motor já · pele após LY2 |
| U-DC15 · Moldura de câmara + alvos endereçáveis | [U-DC15](U-DC/U-DC15.md) | L | motor + pele | U-DC13/14 (ordem) | motor já · pele após LY2 |
| U-DC16 · Molduras do autor (regiões com nome) | [U-DC16](U-DC/U-DC16.md) | M | motor (Editor) | U-DC15 | já (depois do U-DC15) |
| U-DC17 · A mão navega | [U-DC17](U-DC/U-DC17.md) | M | motor + pele | U-DC15 | motor já · pele após LY2 |
| U-DC18 · Um só Azu | [U-DC18](U-DC/U-DC18.md) | M | motor + pele | U-DC13 (`TsComet` do rasto) | motor já · pele após LY2 |
| U-DC19 · Contrato da mascote | [U-DC19](U-DC/U-DC19.md) | M | motor | – | já |
| U-DC20 · O Azu no cartão | [U-DC20](U-DC/U-DC20.md) | L | motor + pele | U-DC15, 18, 19 (17 para o Premium olhar) | motor já · pele após LY2 |
| U-DC11 · Marcador sempre guiado + moldura no mundo | [U-DC11](U-DC/U-DC11.md) | M | motor + pele | U-DC15 (17 para `world_move`) | motor já · pele após LY2 |
| U-DC21 · O Azu na parede | [U-DC21](U-DC/U-DC21.md) | L | motor + pele | U-DC11, 18, 19, 20 | motor já · pele após LY2 |
| U-DC22 · Acertos LY2 do cartão + formatos do domínio | (LY2-03/04/05/13/14/17 + LY2c: fita Playful sem halo; uma faixa 36 %→0 a 12 pt sob os botões, (1−t)², cabeçalho sem fundo próprio; cartão inteiro corta a página 12 pt sob os botões com rampa de 22 pt — `decisions/layouts.md` LY2-30..34, prints `ly2/c26_*`, `c27_*`) | S | pele | U-DC13, 15 | após LY2b · com o bloco Formatos (LY-15) |

## Ordem, paralelo e portas
- Ordem (DC-228): U-DC12 → 13 → 14 → 15 → 16 → 17 → 18 → 19 → 20 → 11 → 21. O spike não trava nada (DC-227): U-DC13 nasce com o interruptor Calmo/poupança; os números do tablet só mudam omissões.
- U-DC15 é a base de U-DC16/17/20/11/21 e do M15 (agente). U-DC18 antes de U-DC20 (o Azu sai do botão). U-DC19 antes de U-DC20 (poses).
- **Um dono do Unity de cada vez** (um bloco a construir; um só processo pesado). Ao lado podem correr: leituras, estudos, prints do Lab, revisão de pacotes. U-DC19 (só dados + regra pura + Editor) pode trocar de lugar com U-DC16/17 se um deles esperar.
- **Porta motor:** dados, regras puras, ligações, linhas do Editor e testes podem começar já (todos os pacotes).
- **Porta pele (10 dez):** LY2 validada no geral (LY2-12); as notas LY2-13..18 vão para a LY2b (maqueta) e para os pacotes (secção «LY2 notes»); ecrãs sem notas já são fonte do look. Antes: a pele (tokens, cores, formas, prints finais) só depois de ele validar os prints de confirmação LY2 (Premium/Playful × claro/escuro × telemóvel/tablet × ao alto/deitado; plano preparado por outro agente). Cada pacote com pele diz: «Look source = os prints LY2 validados, quando existirem; até lá, as imagens DC3».
- A referência é a maqueta aprovada (prints do doc DC3, depois LY2), nunca o Lab (decisão dele, 10 dez). Tokens novos (Live, leitura, moldura) entram como tokens «Unity à frente» com o ID DC (`ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md`); nenhum trabalho no Lab.

## Fora daqui (entregas a outros domínios)
| ID | O quê | Dono |
|---|---|---|
| DC-08, 17, 18, 24-30, 32-35, 51, 53, 63 | Média por dentro, visualizador, Sub-row da Média, 3D com média | MD |
| DC-177, 197 (3D) | ponto no 3D: o modelo vira + cantos; Azu ao lado | MD (usa `TsShowFrame` + resolvedor `p:`) |
| DC-212 (resto do registo) · DC-223 · DC-224 | registo de média completo (U-DC16 só cria a fatia `id/kind/file/regions[]`); página de média = modelo 1.2.8; `MediaFrame`/`TsMediaFrame`, `ZoomPanRule` para a Média | MD |
| DC-213 (ferramentas) | `list_targets` + `show` do agente | Guia IA · Ask M15 |
| DC-214 (Lay it on the wall) | a moldura como alvo de encaixe (MD-85/104) | WC + MD |
| DC-60, 70, 82, 89, 94 | aspeto da Sub-row na tab App | Tab App (AT) |
| DC-71 | Realce da barra = CTA | Barra (NB) `_todo` |
| DC-14 (conteúdo do pé) | «Learn more» | Visitar |
| DC-31 (conteúdo) | Jogos | Jogos |
| DC-124 | `CardGalleryTests` ~27 min | revisão de testes (Arquiteto) |
| DC-139 (frase própria por pergunta) | mais tarde, se valer a pena | Guia IA |
| DC-220 | «Offer bubble» sobre `TsBubble` só com 3.º cliente | registada (tab App, quando houver) |
| DC-222 | Lab: zoom 2,6× → 4× quando o Lab voltar ao mostrar | Lab |
| DC-225 | arrumar o ficheiro de decisões | Arquiteto |
| DC-C1 | marcadores através da folha | WC / WP-138 |
| DC-C2 | face à mão tapa palavras | Estilos |

## Rastreio · cada ID → bloco ou dono (verificado por script: 0 IDs sem casa)
| IDs | Onde |
|---|---|
| 01-06, 10-16, 20, 31, 43, 44, 54, 56, 59, 79, 96, 97, 103, 118, 119, 142, 183 | ✓ U-DC7 (119: tolerância do `TsAvatarButton` no U-DC13) |
| 19, 21, 40, 41, 45-47, 49, 50, 67, 125, 126 | ✓ U-DC8 |
| 22, 48, 72, 138-143 | ✓ U-DC10 |
| 55, 74, 109 | ✓ U-DC4 |
| 57, 61, 62, 64-66, 69, 73, 75, 76, 83, 93, 95, 101, 106, 107, 110, 111 | ✓ U-DC5 |
| 58, 68, 78, 81, 84, 90, 92, 99, 100, 102, 104, 112-117, 163 | ✓ U-DC6 |
| 77, 85-87, 127-137 | ✓ U-DC9 (87 também U-DC11; 130 muda no U-DC15) |
| 07 (→ 41), 09 (→ 42), 42, 23 e 52 (→ 118), 145-147 (→ 150-161), 159 (→ 179), 162 e 180 (→ 183), 165 (→ 170..183), 170 (→ 190), 171 (→ 194/195), 184 (→ 190..199), 200 (→ 210..216), 201 (→ 217..224) | substituídas / rejeitadas (nada a construir) |
| 91, 98, 105, 226, 227, 228 | aprovações / limites / ordem (sem bloco) |
| 154, 160, 227 | [U-DC12](U-DC/U-DC12.md) |
| 108, 119 (tolerância), 120, 121, 150-155, 160, 161 (1.2.7/1.2.10), 199 (ordem do movimento), 217 (`TsComet`) | [U-DC13](U-DC/U-DC13.md) |
| 175, 176, 199 (leitura), 217 (cauda) | [U-DC14](U-DC/U-DC14.md) |
| 130, 156, 158, 161 (7.2), 173, 174, 181 (Into pictures), 182 (`show_media`), 196, 199 (pinch, cantos), 210, 211, 213 (contrato), 215, 221, 229 | [U-DC15](U-DC/U-DC15.md) |
| 181 (regiões), 182 (cues), 212 (fatia) | [U-DC16](U-DC/U-DC16.md) |
| 123, 164, 179, 199 (o visitante ganha), 216, 218 | [U-DC17](U-DC/U-DC17.md) |
| 190, 191, 192, 193 (toques), 199 (prioridade, gravador, contorno), 217 (rasto) | [U-DC18](U-DC/U-DC18.md) |
| 198 | [U-DC19](U-DC/U-DC19.md) |
| 157, 172, 181 (7.1.4), 193 (arrastar), 194, 195, 199 (toque longo), 219 | [U-DC20](U-DC/U-DC20.md) |
| 80, 87 (ecrã), 88, 122, 156 (parede), 197 (cantos na parede), 214, C3 | [U-DC11](U-DC/U-DC11.md) |
| 178, 191 (parede), 197 (Azu na parede) | [U-DC21](U-DC/U-DC21.md) |
| 08, 14, 17, 18, 24-35, 51, 53, 60, 63, 70, 71, 82, 89, 94, 124, 139, 177, 197 (3D), 212 (resto), 213 (ferramentas), 214 (encaixe), 220, 222-225, C1, C2 | fora (tabela acima) |
