# Doc de decisão: como se usa
Um `.md` por domínio, com as imagens em `screens/` ao lado. Abre no VS Code; **Ctrl+Shift+V** mostra texto e imagens seguidos.

## Tu
1. Tira o print (Win+Shift+S).
2. No `.md`, em **Notas** do ecrã certo, **Ctrl+V**. O VS Code grava a imagem e escreve a linha sozinho.
3. Escreve por cima uma palavra e a frase:
   - `GUARDAR:` esta parte está bem, não se mexe
   - `MUDAR:` o que melhorar
   - `TIRAR:` sai
4. Diz ao agente: «trata das notas do `_media.md`».

## O agente
1. Lê as notas e abre as imagens delas. Junta tudo numa maqueta nova: o que está em GUARDAR fica igual, o resto melhora.
2. Mostra a proposta em `### Proposta`, com um print (no máximo 3 se houver escolha real).
3. Dizes sim → no mesmo passo: o print novo **substitui** o antigo com o **mesmo nome**; «Fica» e «Comporta-se» são reescritos; Notas e Proposta são apagadas; uma linha com o ID e o porquê entra em `arquivo/`.
4. GUARDAR numa peça usada em vários sítios → vai para o doc da tab App, e aqui fica só o nome dela.

## Regras
- Um ecrã = uma imagem `![agora]`. Os looks vão numa só tira `![looks]`.
- Nunca «ronda 3», «substitui», «antes era», nem opções antigas. A versão anterior está no git.
- `Estado: maqueta` → `pronto` → `unity`. Só se constrói com `pronto`, que exige zero notas e zero propostas.
- `python tools/doc_check.py <doc>` confirma tudo isto.

Na pasta há um exemplo com prints reais: `_exemplo.md`.
