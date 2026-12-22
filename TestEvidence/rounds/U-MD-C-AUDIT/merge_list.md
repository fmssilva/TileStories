# merge_list · bloco C (parede §14–17): contradições, ids vencidos e linhas a apagar no fecho do bloco

Fontes: `D` = `domains/media/arquivo/decisions.md`, `M` = `domains/media/_media.md`, `T` = `_todo.md`, `P` = `arquivo/media_plano_longo.md`, `F` = `arquivo/media_faseA.md`, `R` = `unity/README.md`. Regra: o id mais novo ganha. Não editei nada: lista para o fecho.

## A. Contradições vivas (a decidir ou corrigir no `_media.md`)
| # | Velho | Novo (ganha) | Efeito | Onde |
|---|---|---|---|---|
| C1 | M §15 Peças `TsSlider` | código: `SeeThroughRuler` (`Media/Runtime/Page/Pieces`) | nome/peça diferente; ver se a régua devia ser do kit | M §15 |
| C2 | M §17 «aviso “Point at the wall to see it there”» | MD-234: «You’re not pointing at the wall.» / «See it all on the screen, or turn back to the wall.» + [See it on screen] + ✕ | duas frases; ganha MD-234 (pergunta Q2) | M §17 Comporta-se; D MD-175, 207, 234 |
| C3 | M §17 «peças esvaem-se ao fim de 1 s» | MD-207: Fora ≥ 1 s esvaem 300 ms; ≥ 4 s o aviso; ✕ = não volta neste lugar | detalhe novo, doc incompleto | M §17; D MD-175 (sup.) |
| C4 | M §16 «encaixa quando cerca de 10 % da zona está à vista» e Peça `novo:TsDialog` | MD-121 ✓ (10 %); `TsDialog` não: pergunta = `TsNotice` (MD-234) | tirar `TsDialog` | M §16 |
| C5 | M §16 Editor «1.2.7 › Celebration · 1.2.8» | índice: `app.design-system.motion.celebration` (1.2.7 Effects and motion, só leitura); 1.2.8 não tem linhas de encaixe | só a primeira existe | M §16; EditorIndex |
| C6 | M §14/§16/§17 Editor «1.2.11 In the world», «Wall lost», «Snap aids», «Placing hints» (P, D) | índice atual 1.2.8 In the world; sem essas linhas | números velhos; as linhas só existem a seguir ao código (M6) | P l.109, 141; D MD-121, 175, 250 |
| C7 | M §15 Editor «1.2.9 › Full screen commands» | ✓ mesmo; P diz «1.2.12 › Item page › Full screen commands» | P desatualizado | P l.85 |
| C8 | M §14 «A linha do tempo corre no bordo da peça» (MD-231) | MD-230/251: em vídeo «+ linha do tempo» na cápsula; maqueta md-13 mostra-a no bordo | consistentes; só falta o código | M §14 |
| C9 | M §17 Prova `ShowPathSceneTests` | `ShowPathSceneTests` testa o caminho do Guia, não a parede perdida | prova errada; trocar pelo futuro teste de M4 | M §17 Prova |
| C10 | M §14/§15 Prova `MediaItemPageSceneTests` (print «ao lado deste») | prints ao lado são maquetas, não Unity; só `Full_`/`SeeThrough_` do IP existem | prova só de §15 | M §14, 15 |
| C11 | M §14 Peças `TsPanel`, `TsItemBar`; Código «`Card` (`CardOnWallView`), `Media/Runtime/Show/`» | `CardOnWallView` é o **cartão** na parede, não o item; `Media/Runtime/Show/` = só `MediaShowTargets` (m:/d:/p:), sem página de mundo | o §14 diz que o código existe; não existe | M §14 |
| C12 | `_todo` l.15 «chip dourado “In place” sobre selo dourado: contraste por medir (§16)» | — | pergunta viva (Q7) | T l.15 |

## B. Decisões vencidas (id velho → novo): não ler no fecho
| Velho | Novo |
|---|---|
| MD-8, 9, 45, 47, 67, 86, 87, 106 (Lay it on the wall como página/esqueleto) | MD-227, 250, 126, 121 |
| MD-76, 84 (dois botões de parede) | MD-229, 230 |
| MD-77 (comandos colados por baixo, 2 s) | MD-229, 251 |
| MD-85 (2 modos Jogo/Visita), MD-104, 122 (níveis) | MD-121, 270; níveis → Jogos |
| MD-157, 158, 159, 160, 163 (ornamento + doca, ‹ ›) | MD-226, 247, 250, 251 |
| MD-161 (sair: a imagem levanta-se) | MD-221, 243 |
| MD-172, 178 (configurações analisadas), MD-171, 179 partes | MD-226, 228 |
| MD-175 (parede perdida, doca sobe a Half) | MD-207 → MD-234 |
| MD-197, 208, 209, 232 (cápsula) | MD-251, 230 |
| MD-222, 261 registos «esta ronda muda» | só registo |
| MD-219, 220 (Stories/Games na doca) | MD-257, 267 (outros domínios) |

## C. Linhas a apagar no fecho do bloco C
- `_media.md` §14–17: «Peças `novo:TsDialog`», «Editor 1.2.11 …», a frase «Point at the wall to see it there», `Prova` com `ShowPathSceneTests`, e as notas PERGUNTA do §16 depois de decidida (Q1). `M` linha «Perguntas tuas: §16, §18» (parte §16).
- `_media.md` Estado por bloco: linha C («auditoria a correr» → «✓ N · ~ N · ✗ N»).
- `arquivo/media_plano_longo.md` linhas 17–23 (md-13), 79–86 (md-23), 103–110 (md-26), 111–118 (md-27), 135–141 (md-31); as 25 linhas MD-* acima (B); tabelas «C1…C21» ainda abertas do WC (SnapAidRule, SnapHintVoice, WorldFlyRule: passam para o pacote do Wall).
- `arquivo/decisions.md`: as linhas vencidas de B (já marcadas «superseded»); MD-276 (revisão do WC) quando a regra mínima do M2 estiver feita.
- `_todo.md`: o item «Editor: “Full screen commands” mostra “2” sem “s”» fica (é do §15, ainda por conferir); o resto da l.1 é do World container (U-MD10) e passa para o gap M1.
- `unity/README.md`: sem §14–17; acrescentar só quando houver prints Unity (M7).
