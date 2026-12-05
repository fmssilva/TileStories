# Plano Unity · Kit de efeitos de UI (FX)
Estado: **aprovado pelo developer a 05 dez.** O FX1 já arrancou por ser seguro: é aditivo, só toca na galeria de componentes e não muda nenhum ecrã.

## O que já existe no Unity (reaproveita-se)
- **Entradas e saídas:** 9 presets (`EnterExitPresetRule`), tocados por `UiMotion` (transições USS).
- **Reduzir movimento e nível de movimento:** `MotionRule` e `ThemeController`.
- **Sons e vibração:** por cue (`UiCueService`, `UiCueRule`, `IHaptics` + Nice Vibrations), com os interruptores do visitante. Não há vibrações diretas fora do serviço.
- **Premir:** CSS por estilo (Premium encolhe, Playful desce para o lábio), sem nome nem linha no Editor.
- **Movimentos do cartão:** Reveal, Slide in, Parallax, zoom lento e brilho da linha de abrir (`ElementMotion` e as regras do herói).
- **Limite de desempenho:** `AppDevice` (GuardSteps, tier).

## O que não existe
- Abrir a partir da origem (o zoom do botão para o painel).
- Viragem de carrossel.
- Modelos de página.
- Um motor único de animação, e uma biblioteca de tweens.

## Duplicações que se juntam (cada uma passa a ter uma só casa)
1. **Entradas:** os presets e o Reveal/Slide do cartão têm os mesmos nomes e valores diferentes → uma biblioteca.
2. **Premir:** o CSS sem nome e a cue Tap → um papel «press» (movimento + som + vibração).
3. **Parallax:** o do cartão e o do herói → uma regra. A profundidade da parede usa o mesmo fator.
4. **Reduzir movimento:** o do tema e o `reduce_motion` do cartão → um só (o do tema).
5. **Cues:** os papéis de som e vibração da V7e substituem os sons e vibrações por cue. Os interruptores gerais passam para a 1.5.
6. **Chamar a atenção:** o Nudge e o Shine da linha de abrir → presets da biblioteca.
7. **Relógios de animação:** os timers do `UiMotion` e o relógio do cartão → um `UiEffectDriver`.

## Erro encontrado a ler o código
Se fechares e reabrires um painel depressa, o elemento é apagado: o `UiMotion` não cancela a animação anterior. A correção vai já no FX1.

## Como um ecrã vai usar o kit (uma função)
- `UiEffects.OpenFromOrigin(botão, painel)`: faz o zoom do botão para o painel; ao fechar volta sozinho, porque se lembra da origem.
- `Play("press", botão)`, `Enter`, `Exit`, `Parallax`, `Turn`, `Attention`, `Feedback`.
- O efeito concreto vem do papel no estilo (Vidro calmo, Balões saltitões). «Reduzir movimento» e o limite de desempenho aplicam-se automaticamente.
- O motor é nosso (sem DOTween), com um relógio que os testes controlam, por isso os testes medem o zoom ao píxel.

## Passos
| Passo | O quê | Risco | Quando |
|---|---|---|---|
| E1 | Regras puras + biblioteca (presets de hoje + os nomes da V7e, provisórios) + testes | nenhum | FX1 (a correr) |
| E2 | Motor + `UiEffects`, testado só na galeria; tiras de imagens de cada efeito × 2 estilos | baixo | FX1 |
| — | Correção do fecha e reabre do `UiMotion` | baixo | FX1 |
| E3 | Papéis no ThemeAsset; o premir e os sons passam pelos papéis (no Premium, premir passa a «escurecer + encolher») | médio | depois da sessão de segunda |
| E4 | O `UiMotion` passa a usar o kit; todos os ecrãs usam papéis | médio | depois de segunda |
| E5 | Abrir a partir da origem nos ecrãs a sério: pré-visualização do cartão → página, Definições → menu, diálogos, Mini; o painel RA quando o M2b chegar | frame time no tablet | depois de segunda |
| E6 | Cartão: parallax, chamar a atenção, «Reduzir movimento» únicos; carrossel | aspeto do cartão (prints) | depois de segunda |
| E7 | Modelos de página: o cartão a meio e a página de história adotam-nos, com capturas iguais antes e depois | baixo | depois de segunda |
| E8 | Etiquetas da parede (mundo) com as mesmas curvas | junta-se ao world container | com o world container |
| E9 | Erros plantados por família, tiras de imagens, tempos | — | no fecho de cada passo |

## Testes
- **Regras:** cada papel tem um valor por omissão em cada estilo; as curvas; «Reduzir movimento» em cada família; os retângulos do zoom a 0, 0,25 e 1.
- **Ecrãs a sério, com cliques reais:**
  - o zoom da pré-visualização para a página ±1 px a meio, e o voltar a meio fica limpo;
  - um toque = um som + uma vibração, nunca dois;
  - sair e entrar no mesmo elemento sem o apagar;
  - «Reduzir movimento» = fundido, sem deslocação.
- **Capturas:** tiras de imagens de cada efeito para veres.
- **Tempo:** só testes da funcionalidade, ~5 min.

## Decisões (tomei a recomendada)
1. Motor próprio, sem DOTween (é nativo e testável ao píxel).
2. Modelos de página em C#, não em UXML: o projeto constrói todas as vistas em C#.
3. Os sons de recolher, errar e virar página ficam como cues dos seus domínios.
4. Abrir a partir da origem é validado primeiro no cartão e no menu; o painel RA vem com o M2b.
5. As etiquetas da parede usam as mesmas curvas, com o world container.
6. O recorte do zoom é uma caixa com a altura animada; a alternativa é só escala + fade.
7. O Unity segue a exportação do Lab (`effects.json`), e qualquer mudança visível passa por prints.
8. O som e a vibração do premir saem no clique, como hoje.

## O que o Lab fornece
A V7e construída (biblioteca, 14 papéis por estilo, classes de premir, valores dos presets novos, zonas dos 6 modelos), mais a exportação `effects.json` com um teste de paridade.

## Acrescentos do developer (05 dez)
- **Mostrar a funcionar:** no fim de cada passo, uma página demo (a galeria) e/ou uma página real da app, com prints e uma gravação curta ou tiras de imagens densas.
- **Efeitos modernos, suaves e uau:** antes de fixar curvas e durações, pesquisar a melhor prática (molas, easing enfatizado do Material 3, molas da Apple, transformação de contentor = abrir a partir da origem, listas em escada, molas que se podem interromper, durações por tamanho). O Vidro é calmo, sem ultrapassar; os Balões têm uma mola suave.
- **Uma biblioteca como base, se reduzir erros:** avaliar LitMotion e PrimeTween (C#, MIT) contra o motor próprio: estilos de UI Toolkit, relógio controlável nos testes, cancelamento, alocações, risco para a build de segunda. Adotar já só se não mexer na estabilidade; senão, depois de segunda, com a fachada `UiEffects` igual.

