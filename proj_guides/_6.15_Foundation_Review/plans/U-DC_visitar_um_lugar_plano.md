# Plano Unity · U-DC4..U-DC11 · Visitar um lugar (cartão + Guia no lugar)
Lei: `design_review/decisions/detail-card.md` DC-01..100 (+ DC-101..104); **aprovado por ele a 09 dez (DC-105)**, incluindo DC-74 e DC-88. Desenho: `design_review/dc3_visitar_lugar.html` (doc vivo, prints `dc3/`). Telemóvel ao alto primeiro.
- Numeração: U-DC0..3 já existem (U-DC1 = fluxo do cartão, `U-DC1_card_flow.md`); este plano usa U-DC4..U-DC11.
- **Fora deste plano (DC-98):** Média (secção por dentro, visualizadores, Sub-row da Média → domínio MD), Jogos e Visitar/«Learn more» (domínios próprios). Daqui só os botões na barra.
- **Barra de navegação (DC-97):** não se refaz; usa-se o `TsNavBar` como está. Só entra o item Guia (U-DC7).
- **OK dele antes de começar:** U-DC4 (DC-74) e U-DC11 (DC-88): limpezas entre domínios.

## U-DC4 · O painel do guia passa para o Guia · ⚠ OK dele antes de começar (DC-74)
- Entra: o painel do guia (overlay `"menu"`) e a ação `"menu"` saem de `AppShellRegistrations`/`AppShellActions` para `GuideRegistrations`; `ActionDef.Opens` (chave do painel, só leitura no Editor 1.3.1); `OverlayDef` ganha apresentação por formato (flutuante · folha · página) e `Cta`.
- IDs: DC-74, DC-55 (estado CTA declarado pelo domínio).
- Existe e reusa: `Services/Runtime/Ui/Actions/ActionRegistry.cs`, `ActionRecords.cs`, `Services/Runtime/Ui/Screens/ScreenRegistries.cs` (`OverlayRegistry`), `GuideActions` («tour», «guide»).
- Testes: EditMode `ActionRegistryTests` (existe; + Opens), `OverlayRegistryTests` (novo: presentation, Cta), um teste de dono: `"menu"` registado só pelo Guia.
- Fora: nada visual.

## U-DC5 · Tab App · as peças do guia
- Entra: `MascotProfile` (leitor único: id, nome, imagem, modelo; por público; o visitante pode mudar) + guarda; `TsAvatarButton` (a partir do `GuideCapsule`: cara, aro, selo, S 44 · M 52 · L 64, luz CTA sempre, selo = o que o toque faz, voz no aro e na cara `--lv`); `TsPanel` estado CTA + Top row inset; Button kind CTA; `UiIcons["send"]` = avião; token Gold ink só nos estilos claros (no escuro o dourado puro, DC-101).
- IDs: DC-57, 61, 62, 64, 65, 66, 69, 72, 73, 75, 76, 83, 93, 95, 101.
- Existe e reusa: `Guide/Runtime/Mascot/Screen/GuideCapsule.cs` (passa a usar o botão), `Mascot.uss` (sai o `url()`), `Surfaces/TsHalo.cs` (luz CTA), `Surfaces/TsPanel.cs`, `Icons/UiIcons.cs`, `Buttons/TsIconButton.cs`.
- Testes (novos salvo indicado): EditMode `AvatarBadgeRuleTests` (estado → selo, tamanho → alvo ≥ 44), `MascotProfileTests`, guarda `NoMascotLiteralsTests` (nenhum USS/C# fora do `MascotProfile` nomeia a imagem); PlayMode `TsAvatarButtonViewTests` (4 sítios, Reduzir movimento parado).
- Fora: o botão ✦ do ecrã RA (domínio da barra principal).

## U-DC6 · Tab App · perguntar e gravar
- Entra: `TsVoiceRecorder` (Talk/): tocar (grava · ❚❚ · 🗑 · enviar), pausa (▶ ouvir · onda · micro · enviar), premir e segurar (largar envia, ‹ cancela, ⌃ tranca); gravar = dourado CTA, tempo em tinta, vermelho só no 🗑 e em «Let go to cancel»; placas em vidro com luz e sombra sobre o véu (DC-99: claro ≥ 215 de cinzento para a onda ficar ≥ 3:1; escuro = vidro escuro com luz suave; Playful = placa opaca + sombra); `TsField` multiline 1-3 linhas + `TouchScreenKeyboard` multiline, Enter = linha nova; a barra de perguntar em destaque no painel bege (DC-100 a: quase branca, levantada; no escuro painel + ~22 % de branco; a Playful mantém o seu contorno, DC-102); a frase da barra passa à curta «Ask me anything» quando não cabe (DC-104).
- IDs: DC-58, 68, 78, 81, 84, 90, 92, 99, 100, 102, 104.
- Existe e reusa: `Fields/TsField.cs`, `Talk/TsBubble.cs`, `Guide/Runtime/Mascot/Screen/GuideVoiceWave.cs` (a onda), `Services/Runtime/Speech/`.
- Testes: EditMode `VoiceRecorderRuleTests` (estados e gestos: tocar, pausa, segurar, cancelar, trancar); `FieldLinesRuleTests` (1-3 linhas); PlayMode `TsVoiceRecorderViewTests` por gesto real (premir, arrastar).
- Fora: o reconhecimento de voz em si (Ask, M15).

## U-DC7 · O cartão · corpo, barra e meio ecrã
- Entra: secções Guide · About · Stories · Media · Games · Visit (sem Listen, Play → Games); Next Up off; ordem por família; o item Guia na barra (item de ação `"menu"` no `CardNavModel`, desenhado com o `TsAvatarButton`); cabeçalho sem «Start the guide»; meio ecrã sem pé opaco, o Botão Guia M a flutuar; faixa de proteção da linha de cima (DC-96: do topo ao pé dos botões, 36 % → 0); a linha de cima por baixo da zona segura (DC-103); estados vazios; herói (parallax, esvair).
- IDs: DC-01..06, 10..16, 20, 43, 44, 54, 56, 79, 96, 97, 103.
- Existe e reusa: `Card/Runtime/Navigation/BuiltInFamilies.cs`, `CardNavModel.cs`, `Services/Runtime/Ui/Components/Nav/TsNavBar.cs` (como está), `Card/Runtime/Blocks/About/HeaderBlockView.cs`, `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs`, `SheetStopRule`, U-DC1 (o fluxo).
- Testes: EditMode `BuiltInFamiliesTests` (novo: ordem, sem Listen), `CardNavModelTests` (existe; + item de ação), `NavBarRuleTests` (existe; sai o Locate), `TopStripRuleTests` (altura = pé dos botões); PlayMode `PoiCardHalfSceneTests` (sem pé, botão a flutuar), `NavBarGuideItemTests`.
- Fora: o conteúdo de Média, Jogos e Visitar; a Sub-row da Média (MD).

## U-DC8 · O guia no cartão
- Entra: `GuidePanelView` em três sítios (depois do herói, a flutuar do botão, por cima do Mini) com uma só cabeça (Botão avatar + linha + minutos) e a barra de perguntar; `AskContextRule` (ecrã → contexto) e `SuggestedAsksRule` (contexto → até 3 perguntas), puras; dados `asks`; Mini sem visita = Botão avatar; linhas do Editor 4.1 / 4.3 / 4.6 / 7.1 / 7.5.
- IDs: DC-19..21, 40, 41, 45..47, 49, 50, 65, 67.
- Existe e reusa: `Guide/Runtime/Tour/Screen/GuideCardStrip.cs`, `GuideCapsule`, `GuideDocument` / `GuideScript` (+ `AskSettings`), `Card/Runtime/Data/CardConfigData.cs` (`BlockInstanceData.asks`), `TsMini` / `GuideMiniFace`.
- Testes: EditMode `AskContextRuleTests`, `SuggestedAsksRuleTests` (bloco → secção → lugar → genéricas; lugar pobre); PlayMode `GuidePanelPlacesTests` (cartão, flutuante, Mini; o cartão não mexe).
- Fora: o agente (Ask, M15): até lá perguntar abre o painel.

## U-DC9 · O guia mostra
- Entra: `CardShowActions` (`show_block`, `show_media`, registadas pelo Cartão); `GuideShowRule` (uma ação show recolhe o painel no Mini do guia e o fim da fala deixa-o lá); `GuideThread` (a conversa por lugar, na sessão); o destaque do bloco.
- IDs: DC-77, 85, 86, 87.
- Existe e reusa: o registo de ações (U-DC4), `guide/highlight` (Destaque), `TourRunner` + `TourRunnerTests` (existem; o tour também mostra blocos).
- Testes: EditMode `GuideShowRuleTests`, `GuideThreadTests`; PlayMode `GuideShowSceneTests` (painel → Mini → bloco aceso → ⌃ volta à conversa).
- Fora: as ferramentas do agente (ligam-se a estas ações no M15).

## U-DC10 · Ofertas leves
- Entra: um registo «card.ask» no `UnpromptedRegistry` (via `GuideRegistrations`, linha em `AppShell/Runtime/AppUnprompted.cs`); bolha do Botão Guia (pergunta-chip + «Not now»), assinatura a tinta com ✦ dourada.
- IDs: DC-22, 48, 72.
- Existe e reusa: o gestor de ofertas e o ritmo 7.4, `TsBubble`.
- Testes: EditMode `CardAskOfferTests` (novo: card.ask: nunca a falar, painel aberto, 2× na mesma secção); PlayMode só o aspeto.
- Fora: nada.

## U-DC11 · Marcador sempre guiado · ⚠ OK dele antes de começar (DC-88) · dono: contentor do mundo
- Entra: o lugar escolhido a meio ecrã = cliente implícito de `EdgeGuideRule` (à vista: Selecionado; fora ou tapado pelo cartão: brilho + seta); saem `LocatePin`, `LocateFabView`, `LocateFabRule`, a parte Locate de `CardConfigData` / `NavBarRule` e o separador `CardLocate` do Editor (+ os testes deles).
- IDs: DC-80, 87, 88.
- Existe e reusa: `Wall/Runtime/Rules/World/EdgeGuideRule.cs`, `Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs`, plano `WC_world_container_plano.md` (lista de clientes).
- Testes: EditMode `EdgeGuideRuleTests` (novo: + «ecrã» = a câmara por cima do cartão); PlayMode `ChosenPlaceGuideSceneTests`; apagar os testes do Locate.
- Fora: ecrã inteiro e Mini (nada guia).

## Ordem
U-DC4 → U-DC5 → U-DC6 → U-DC7 → U-DC8 → U-DC9 → U-DC10; U-DC11 em paralelo com o domínio do contentor do mundo. Cada bloco = motor (dados, regras, linhas do Editor, testes) e depois pele, com prints antes dos testes.
