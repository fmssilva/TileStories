# gaps · bloco C (parede §14–17): o que falta, por prioridade

Tamanho: S = 1 dono, padrão existente; M = feature dentro de padrões; L = peça nova / vários donos. Provas em `audit.md`; ids e linhas obsoletas em `merge_list.md`.
Resumo: ecrã inteiro e See through estão feitos (✓); o resto do bloco é **uma só peça em falta, a World page da média** (nada a ligar ao botão «On the wall»).

## MUST (decidido e a faltar)
| # | Gap | Decidido em | Recomendação | Tam. |
|---|---|---|---|---|
| M1 | World page do item: «On the wall» sem clique; sem página no mundo (peça nos azulejos, cápsula por tipo `WorldCommandsRule`, doca com o mesmo painel, `WorldFlyRule`) | MD-226..230, 249, 251, 329 | Cliente do `WorldLayer` à imagem do `CardOnWallView`/`WallPanelView`; começar só por foto + vídeo (md-13), depois 3D (md-27). Dividir: (a) regras puras, (b) cliente + voo, (c) cápsula + doca | L (3 fatias) |
| M2 | Ajudas de pousar `SnapAidRule`: encaixe a 10 % da área, borda+seta, `app/world.json › snap.visit.area`, linhas 1.2.8 «Placing hints» | MD-121, 250, 270 | Regra pura no Wall (domínio dono: Wall, não Média), com o dado e a linha; a World page só a chama | M |
| M3 | Ligar a vitória ao encaixe (`CelebrateEffect` hoje só em testes) + cues Snapped / Snap hint na hora do encaixe | MD-144, 394 | Um só evento «Snapped» do `SnapAidRule` → `UiEffects.Play(el, Celebrate)`; vem com M2 | S |
| M4 | Parede perdida / fora: `WallViewRule` (Na parede · Ao lado · Fora 1 s · Fora 4 s), peças esvaem-se, aviso «You’re not pointing at the wall» + [See it on screen] + ✕, voltar em 300 ms | MD-207, 234 | Regra pura sobre `LookAwayRule`/`EdgeGuideRule` já feitos; as palavras em `Media.words.json` (a «Point at the wall…» do doc cai, ver Q2); falta `TsNotice` com botões | M |
| M5 | Guia fala o encaixe (`SnapHintVoice`, 7.4 Snap hints) | MD-123, 162 | É do domínio Guia (plano C21): pedir ao líder do Guia; Média só dá os eventos | M (Guia) |
| M6 | Editor 1.2.8: linhas «Placing hints (Auto · Off)», «Wall lost», «The guide speaks», doca (cm) por bloco | MD-250, 207, 194 | Com M1/M2/M4, linha só quando houver o dado (não antes) | S |
| M7 | Provas: 0 testes de parede da média; 0 prints Unity §14, 16, 17 (4 looks) | — | Um PlayMode por item de M1/M4 + print md-13/26/31 nos 4 looks no fecho de cada fatia | M |
| M8 | Print Unity de Full e See through (§15) em 4 looks (código feito, sem print) | MD-286 | Uma ronda S com os testes que já existem (`Full_…`, `SeeThrough_…`) | S |

## CHECK com o dev (ambíguo ou depende dele)
| # | Pergunta | Rec. | Tam. |
|---|---|---|---|
| Q1 | Selo e faíscas dourados do Premium (§16 PERGUNTA): aceitar como exceção escrita? | Sim: é recompensa rara de 1 s; escrever a exceção na regra do dourado | S |
| Q2 | Texto do aviso: MD-234 («You’re not pointing at the wall.» + «See it all on the screen, or turn back to the wall.») ou o do doc §17 «Point at the wall to see it there»? | MD-234 (mais novo, dele); a frase do §17 sai | S |
| Q3 | Quanto da World page entra já (M1): só foto+vídeo, ou os 6 tipos? | foto+vídeo (md-13), 3D a seguir; 360 e áudio nunca no mundo até haver maqueta | — |
| Q4 | O «ano» na seta de bordo (§17): o painel de bordo atual tem foto e nome | aceitar nome + ano só se o dado `depicts` existir; senão nome | S |
| Q5 | Dono do encaixe: `SnapAidRule` é do **Wall** (MD-276, revisão do WC nunca feita): Média espera por essa revisão ou o Wall faz a regra mínima agora? | regra mínima agora, num round do Wall (pacote U-MD10) | M |
| Q6 | See through no ecrã usa a câmara real ou só a transparência da imagem? | confirmar com um print; se for só alfa, dizer-o no §15 | S |
| Q7 | Chip «In place» dourado sobre selo dourado: contraste (`_todo` l.15) | medir com `token_lint`/folha e ajustar no kit | S |

## DROP (vencido; limpar no fecho)
| # | Item | Porquê |
|---|---|---|
| D1 | Jogo de pousar e níveis Fácil/Médio/Difícil | domínio Jogos (MD-227, 270) |
| D2 | `novo:TsDialog` (§16 Peças) | MD-234: uma pergunta é `TsNotice` com botões; nada novo |
| D3 | `lay_on_wall` Off·Visita·Jogo | MD-270 (`world {verb, w}`) |
| D4 | «parede perdida: doca sobe a Half» | MD-175 → MD-207/234 (a doca fica) |
| D5 | Editor «1.2.11 In the world · Wall lost · Snap aids», «1.2.12 Item page › Full screen commands» | números velhos (agora 1.2.8, 1.2.9) |
| D6 | Ajudas por nível, `SnapFrameView`, `LayOnWallFitRule` | MD-121, 104 vencidos |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido; «✓» = existe teste/regra com esse nome. Procura por nome de classe em `*.cs`: ausência = não encontrei o nome em todo o `Framework` (pode haver outra com nome diferente).
- Não li `WallPanelView`, `WorldLayer`, `ChosenPlaceGuide` por dentro; a viabilidade de M1 (reutilizar o painel) é palpite do padrão do `CardOnWallView`.
- Não corri `compile.py` (nada editado).
