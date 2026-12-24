# Pontas soltas · app-tab
Cada uma com dono ou recomendação.

## LATER
- **Linha de luz (U-KIT-TOPBAR, 24 Dez):** a 1.2.3 «Divider, light» move a força (o fio e o brilho em proporção). Faltam linhas do Editor para a altura do brilho (`--ts-line-light-glow-width`) e o degradê das pontas (`--ts-line-light-fade`); rec.: juntá-las ao grupo «Separators» da 1.2.3 na U-KIT-SEP-1.

## De U-KIT-SEP-1 (24 Dez)
- PoiEditor: `POIEditorToolWindow.ElementRowEditor.cs` lê o estilo da linha com `ElementOptions.OneOf` em vez de `field.Current`; um divisor antigo «azulejo» mostra «Base line» no Editor mas o cartão desenha a linha com símbolo → uma linha `style.Current(row.Value(style.Key))` na próxima ronda do PoiEditor.
- Playful: `TsPanel` glass/sheet deixa ver através sobre parede clara (palavras brancas ilegíveis no Playful escuro) → dono `TsPanel`/tipos de superfície, próxima ronda de superfícies.
- Movimento «drift» dos níveis 4-5 só provado por teste, sem print; tablet e deitado não impressos.

- **U-KIT-TOUCH-TOKEN (S, 24 Dez):** `--ts-touch-target` é token global fora do prefixo (lido por 5 ficheiros .cs + USS); renomear para o prefixo certo do kit numa só ronda e tirar as linhas `Baseline: kept` que o citam (a 1.ª: WorldPiece, U-WC2-DEPTH).
- **Texto dos ícones por língua (da U-ICONS-2, 24 Dez):** o «Label» do autor em Editor › Icons é hoje uma só palavra para todas as línguas; passa a célula por língua, como as outras palavras (`app/icons.json › labels` → palavras em `.words`). S.
