# gaps · bloco E (§20–25): o que falta, por prioridade

Tamanho: S = 1 dono, padrão existente; M = feature dentro de padrões; L = peça nova / vários donos. Provas em `audit.md`; ids e linhas obsoletas em `merge_list.md`.
Resumo: §22 (Mini a tocar), §23 (Coming soon) e §25 (entradas) estão feitos e provados com print Unity de 4 looks. Falta: a pílula «on the wall» e o ler-sozinho **no About** (§20), o ‹ do Mini do Guia (§21), e a **ajuda da 1.ª vez** inteira (§24). Não repito C-M1..M8 (World page) nem G-D*: o «trazer a peça à frente» (§20) e o «mostrar uma peça na parede» (§21) dependem de **C-M1**.

## MUST (decidido e a faltar)
| # | Gap | Decidido em | Recomendação | Tam. |
|---|---|---|---|---|
| G-E1 | **Pílula «on the wall» no texto do About** (`TsPictureLink` com glifo `onWall`) e o seu toque: sem a World page só pode abrir o item; a peça à frente na parede e o 2.º toque = **C-M1**. A peça existe e só o painel do item a usa | MD-205, 206, 285 | Fazer já a parte do ecrã (a pílula no texto, abre o item) como S; deixar o «trazer a peça» para C-M1. Trocar o `next` pelo glifo `onWall` (kit) | S (+ C-M1) |
| G-E2 | **Ler sozinho no About**: ▶ no topo do corpo, rolar ao ritmo (palavras/min do perfil; com voz ao ritmo da voz), frase acesa (`TsReadAlong` já existe), dedo = pausa e retoma 2 s depois, ■, nunca arranca sozinho | MD-193 | Pertence ao Guia/Cartão (a voz do Guia já acende o bloco): uma regra pura nova no Card que alimenta `TsReadAlong`; só o ritmo e a pausa são novos | M |
| G-E3 | **‹ no Mini do Guia** dobra no Botão Guia (barra volta; Azu fala no botão; cantos ficam): `GuideShowRule.Moment.Fold`, botão ‹ Chevron Secondary no `GuideMiniFace`, o Mini da visita igual; linha de ajuda 7.1 «‹ folds it…» | MD-531, 532, 533, 542 | Dono = Guide (MD-531 pede o OK do dev do DC): pedir ao líder do Guia; a Média só espera o print | M (Guide) |
| G-E6 | **Ajuda da 1.ª vez**: grupo «Page help» no Guidance (7.4), um item por funcionalidade (MD-242), passos (alvo, mão, balão, Azu), regra de quando (1,5 s parado, 1×/visita, 2× total, nunca sobre uma frase, nível de Tips), linha «Help for the visitor» por modelo de página (1.2.8) | MD-240, 242, 505, 536 | É do domínio Guidance, não da Média (o doc já o diz). Média dá só a lista de alvos; planear numa ronda do Guidance | L |
| G-E6a | **`TsCountdownPill`** (anel que esvazia + «Closes in N» + Keep open): peça do kit nova; já «decidida» no EditorIndex («Countdown pill», mark new U-MD2b), **sem código nem linha no kit.md** | MD-241 | Primeiro no kit (regra 8 do CLAUDE.md): peça nova + 4 looks na página demo, depois o Guidance a usa. Só se usa na ajuda → faz parte de G-E6 mas **antes** dela | S–M |
| G-E5 | Provas pequenas em falta: o ✕ da Mini **de média** (parar) sem teste; sem print Unity do §20 (About com pílula), §21 com ‹, §24 | — | Um PlayMode `Mini_CloseStopsTheMediaSound` + prints 4 looks no fecho de cada fatia | S |

## CHECK com o dev (ambíguo ou depende dele)
| # | Pergunta | Rec. | Tam. |
|---|---|---|---|
| Q-E1 | Variantes da pílula (só miniatura com ↑ / na margem, MD-205) e a linha «Picture link» no Editor: querem-se? | Não: uma só forma (miniatura + palavras); sem linha de Editor (fica «opção registada») | — |
| Q-E2 | Posição do Mini do Guia nas páginas da Média: MD-569 (por cima da barra no ecrã, no lugar dela no mundo) vs o código com `main.miniPlayer = "bar"` por omissão (no lugar da barra, MD-501) | Seguir MD-569: uma regra por página (no ecrã «above», no mundo «bar»); a definição passa a ser só a escolha do dev. Mexe no Guia → pedir OK | S |
| Q-E3 | Cor do texto da pílula «Coming soon»: token novo `--ts-soon-ink` do tom da maqueta md-17 (≈ rgb 88,61,0) ou ficar o `--ts-gold-ink` (contraste por medir) | Token novo, se `token_lint` mostrar contraste < 4,5:1 com o ouro-claro; senão fica | S |
| Q-E4 | Ordem DC-199 com a ajuda da 1.ª vez (MD-536, pedida OK do dev) | Aceitar: a ajuda ganha à oferta, nunca sobre uma frase do Guia | — |
| Q-E5 | Dividir o §24 do §20–25: tira-se do domínio Média e fica só como «alvos que a Média expõe» (MD-242) | Sim; o bloco E fecha sem §24 construído, com nota «do Guidance» | — |
| Q-E6 | O §20 (pílula + ler sozinho) precisa de uma maqueta do About a tocar? O `md-15-about` é antigo (a pílula e a forma «antiga» na nota do §25) | Sim, 1 folha maqueta | 4 looks | S |

## DROP (vencido; limpar no fecho)
| # | Item | Porquê |
|---|---|---|
| D1 | Peça `TsTransport` no §22 | B-E3: a Mini da média usa `TsIconButton`/`TsAvatarButton` |
| D2 | Prova `ReadAlongSceneTests`/`ShowPathSceneTests` no §20 | são do Guia, não do About |
| D3 | `_todo.md` l.5 (→ Q-E3), 10, 11 | B-E8..10 |
| D4 | MD-156 «1 + 3», MD-501/566, MD-406, MD-408 | vencidos (merge B) |
| D5 | Variantes de pílula (MD-205 «opções») | Q-E1 |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido. Ausência = o nome não aparece em `*.cs` (greps em `audit.md`).
- G-E2 e G-E3: não li por dentro `GuidePanelHost`/`GuideMiniFace`; podem existir peças vizinhas que baixem o tamanho.
