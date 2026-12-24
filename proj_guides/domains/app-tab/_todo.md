# Pontas soltas · app-tab
Cada uma com dono ou recomendação.

## LATER
- **Linha de luz (U-KIT-TOPBAR, 24 Dez):** a 1.2.3 «Divider, light» move a força (o fio e o brilho em proporção). Faltam linhas do Editor para a altura do brilho (`--ts-line-light-glow-width`) e o degradê das pontas (`--ts-line-light-fade`); rec.: juntá-las ao grupo «Separators» da 1.2.3 na U-KIT-SEP-1.

## De U-KIT-SEP-1 (24 Dez)
- PoiEditor: `POIEditorToolWindow.ElementRowEditor.cs` lê o estilo da linha com `ElementOptions.OneOf` em vez de `field.Current`; um divisor antigo «azulejo» mostra «Base line» no Editor mas o cartão desenha a linha com símbolo → uma linha `style.Current(row.Value(style.Key))` na próxima ronda do PoiEditor.
- Playful: `TsPanel` glass/sheet deixa ver através sobre parede clara (palavras brancas ilegíveis no Playful escuro) → dono `TsPanel`/tipos de superfície, próxima ronda de superfícies.
- Movimento «drift» dos níveis 4-5 só provado por teste, sem print; tablet e deitado não impressos.
