# gaps · bloco B (item §6–§13): o que falta, por prioridade

Tamanho: S = 1 dono, padrão existente; M = feature dentro de padrões; L = peça nova do kit / dado novo.
Provas em `audit.md`; ids e linhas obsoletas em `merge_list.md`.

## MUST (decidido e a faltar)
| # | Gap | Decidido em | Recomendação | Tam. |
|---|---|---|---|---|
| M1 | Escolhas do visitante lembradas (velocidade, legendas, Plan, rodar com o telemóvel, ecrã/parede entre visitas): hoje só `place.last` na sessão | MD-651..654, 670 | Um só dono: fatia `prefs` dos Services + registo `visitor.view.*`; a página lê «visitante ?? omissão». Sem isto M2/M3 ficam sem onde guardar | L |
| M2 | «Continue / From the start» (vídeo, áudio, animação, visita 3D e 360) + `cover_at` (0:05) + `start_at` | MD-646, 659, 661, 662, 670 | `ResumeRule` pura (5 s / 95 %), cartão de vidro sobre a média, palavras em `Media.words.json`, campos `preview.cover_at` e `start_at` + linhas 5.1 › Cover / Starts at | M |
| M3 | 360: botão **Plan** (1.º, Selecionado, lembrado) + planta do autor (`media.plans[]`, `panorama.on_plan`, chips de piso, planta grande) | MD-642, 655..657 | Em duas fatias: (a) botão Plan + estado lembrado (S, depende de M1), (b) dados + planta (L). Print com a planta aberta só depois | M + L |
| M4 | Cor por ponto (`MediaPoint.color`) e linhas 5.1 › Points & links › Colour · Shown | MD-663, 664 | campo + linha de Editor; moldura `TsShowFrame` toma a cor | S |
| M5 | `points_look` por item (Automático · Contorno · Sombra fora · Holofote · Tinta · Brilho · Levantar) | MD-647, 665 | começar por Automático + Contorno; os outros 4 só se o dev os quiser ver (ver Q4) | M |
| M6 | Prova: não há teste PlayMode nomeado para o arrastar do then&now, a marca de região por tempo na barra (vídeo/animação), o nome do capítulo 1 s, nem o botão ver-através | MD-110, 664, §7, MD-230 | 1 teste por item em `MediaItemPageSceneTests`/`MediaItemTimeSceneTests`, no padrão `unity-playmode-fixture` | S |
| M7 | Editor: `item.invitations` existe nos dados/regra sem linha; Captions/Speeds só no nível App | MD-591, `MediaKitRule` | acrescentar as linhas `invitations` (App + Wall) e Captions/Speeds na parede; ou apagar o campo | S |

## CHECK com o dev (ambíguo ou depende dele)
| # | Pergunta | Rec. | Tam. |
|---|---|---|---|
| Q1 | Subtítulo da cabeça do item: tipo·data (md-06, md-13) ou caminho (md-07..12) — e o painel repete tipo·data | caminho só a partir do 3.º nível (MD-567) e tipo·data só no painel: tirar o `Subtitle` de tipo·data da barra | S |
| Q2 | Barra de comandos a largura toda deixa uma pílula quase vazia no andar do tipo da foto (1 só botão) e no 360 (Turn with the phone + vazio) | aceitar: é o desenho; ou fundir o ◉ na barra base | S |
| Q3 | «Ver através» no então-e-agora (e na foto): a maqueta não o mostra | seguir a maqueta: tirar de then&now, manter na foto | S |
| Q4 | Modos de realce `points_look`: quais quer mesmo? | só Automático + Contorno + Brilho | S |
| Q5 | Altura do painel em repouso (`_todo` U-MD6b-3) e «In this picture» com Parts desligado (MD-618 diz que só com Parts ligado; md-09 mostra a lista) | seguir o print atual (lista visível) e corrigir MD-618 | S |
| Q6 | Luzes da animação (md-08): ficam para o U-MD9b ou entram já? Hoje a imagem fica parada | manter para o bloco Animate (C) | — |
| Q7 | Nome do §6 «7 tipos»: dizer 6 tipos + Then & now | corrigir o doc | S |
| Q8 | Cor da família Animate e pontos no tempo do vídeo/animação (MD-415/437) | bloco C; não neste | — |

## DROP (vencido; limpar no fecho)
| # | Item | Porquê |
|---|---|---|
| D1 | Nota «tempos só ao arrastar» (§6) | MD-586 já feito |
| D2 | Peças `TsTopBar`, `TsDemoHand`, `TsOpenRow`, `TsAnimatedIcon` nos §6, §9, §12, §13 | nomes diferentes no código (C5, C11, C13, C15) |
| D3 | `Dados: media/<id>.json` | C4 |
| D4 | Nota «moldura ainda é dourada» | C14 |
| D5 | `_todo` U-MD6b-2/7b/7c/8b linhas de Selected ✓, mini-plano, start_heading | feitos (C17) |
| D6 | MD-486, 231, 566, 501 | vencidos (merge_list B) |

## Não verificado (honestidade)
- Sem Unity: nenhum teste corrido; «✓» = existe teste/regra com esse nome + print visto (md-06..13, 4 looks).
- Não abri os handlers das linhas 5.1 (Cover/Preview path) além de confirmar que os campos não existem nos dados; 1.2.6 › Item page e 1.2.9 › 3D stage só pelo nome da linha.
- `ShowChapter` (1 s) e `MediaItemPage.cs` com 798 linhas: não verifiquei duração nem tamanho vs limites do `code-health`.
- `comments_check.py` e `compile.py` não corridos: nada foi editado por esta ronda (se `comments_check` estiver vermelho, vem de ficheiros por commitar de outra ronda).
