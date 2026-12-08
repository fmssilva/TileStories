# ST1 · Lista de capturas (Unity, telemóvel ao alto, EN, texto M)
Destino: `proj_guides/_4.2_TileStories_Lab/design_review/st1/<ecrã>_<estilo>_<modo>.jpg` (estilo premium|playful, modo light|dark). JPEG, ecrã inteiro do telemóvel.
«existe» = copiar o print já feito (converter para .jpg se for .png); «novo» = capturar. Um só dono do Unity; um job de cada vez.

## 1 · Início (arranque)
- Como: AppScreensSceneTests.TheRealLaunch_ShowsStartWithNoButton… (sem Print: juntar um Print como o do CardFlowSceneTests, ou screenshot MCP em Play com um telemóvel novo)
- [ ] `start_premium_light.jpg` ← novo
- [ ] `start_premium_dark.jpg` ← novo
- [ ] `start_playful_light.jpg` ← novo
- [ ] `start_playful_dark.jpg` ← novo

## 2 · Consentimento + Saber mais
- Como: CameraFlowSceneTests.ANewPhone → parar depois do Start (o consentimento cobre a parede); Saber mais = tocar a ligação
- [ ] `consent_premium_light.jpg` ← novo
- [ ] `consent_premium_dark.jpg` ← novo
- [ ] `consent_playful_light.jpg` ← novo
- [ ] `consent_playful_dark.jpg` ← novo

## 3 · O teu estilo · A tua visita
- Como: CameraFlowSceneTests: depois do «Não» → página do estilo; «Let's go» → página da visita (2 prints: choose_look_*, choose_visit_*)
- [ ] `choose_premium_light.jpg` ← novo
- [ ] `choose_premium_dark.jpg` ← novo
- [ ] `choose_playful_light.jpg` ← novo
- [ ] `choose_playful_dark.jpg` ← novo

## 4 · Boas-vindas do Azu
- Como: CameraFlowSceneTests: «Let's go» da visita → boas-vindas (antes de «Guide me»)
- [ ] `hello_premium_light.jpg` ← novo
- [ ] `hello_premium_dark.jpg` ← novo
- [ ] `hello_playful_light.jpg` ← novo
- [ ] `hello_playful_dark.jpg` ← novo

## 5 · Câmara: pedir · recusada
- Como: CameraFlowSceneTests.Allow_AsksThePhone… (painel) + o caminho recusado (2 prints: camera_ask_*, camera_denied_*)
- [ ] `camera_premium_light.jpg` ← novo
- [ ] `camera_premium_dark.jpg` ← novo
- [ ] `camera_playful_light.jpg` ← novo
- [ ] `camera_playful_dark.jpg` ← novo

## 6 · Encontrar a parede (estados RA)
- Como: CameraFlowSceneTests depois de Allow (à procura) + MainScreenSceneTests.TheArButton… «Use the wall photo» (foto)
- [ ] `scan_premium_light.jpg` ← novo
- [ ] `scan_premium_dark.jpg` ← novo
- [ ] `scan_playful_light.jpg` ← novo
- [ ] `scan_playful_dark.jpg` ← novo

## 7 · Ecrã RA em repouso
- Como: existe: copiar u_ot11/ar_<style>_<mode>.jpg (ou nb2/final_*, uar1/rest_*)
- [ ] `main_premium_light.jpg` ← existe: `design_review/u_ot11/ar_premium_light.jpg`
- [ ] `main_premium_dark.jpg` ← existe: `design_review/u_ot11/ar_premium_dark.jpg`
- [ ] `main_playful_light.jpg` ← existe: `design_review/u_ot11/ar_playful_light.jpg`
- [ ] `main_playful_dark.jpg` ← existe: `design_review/u_ot11/ar_playful_dark.jpg`

## 8 · Barra: CTA normal / selecionado · Guia · outros
- Como: existe: copiar uar1/states_<style>_<mode>.jpg; ✦ escolhido = MainScreenSceneTests.TheBar_… com o painel do guia aberto
- [ ] `navstates_premium_light.jpg` ← existe: `design_review/uar1/states_premium_light.jpg`
- [ ] `navstates_premium_dark.jpg` ← existe: `design_review/uar1/states_premium_dark.jpg`
- [ ] `navstates_playful_light.jpg` ← existe: `design_review/uar1/states_playful_light.jpg`
- [ ] `navstates_playful_dark.jpg` ← existe: `design_review/uar1/states_playful_dark.jpg`

## 9 · Barra de pesquisa
- Como: SearchSceneFixture.Capture("…") (Search_*.png): fechada (= main) + aberta com «pal» escrito (search_open_*)
- [ ] `search_premium_light.jpg` ← novo
- [ ] `search_premium_dark.jpg` ← novo
- [ ] `search_playful_light.jpg` ← novo
- [ ] `search_playful_dark.jpg` ← novo

## 10 · Marcadores e nomes
- Como: recorte de u_ot11/ar_* (zoom 2× na zona dos marcadores) + MarkerGalleryTests (galeria)
- [ ] `markers_premium_light.jpg` ← existe: `design_review/u_ot11/ar_premium_light.jpg`
- [ ] `markers_premium_dark.jpg` ← existe: `design_review/u_ot11/ar_premium_dark.jpg`
- [ ] `markers_playful_light.jpg` ← existe: `design_review/u_ot11/ar_playful_light.jpg`
- [ ] `markers_playful_dark.jpg` ← existe: `design_review/u_ot11/ar_playful_dark.jpg`

## 11 · Painel «Estado da RA» + avisos
- Como: MainScreenSceneTests.TheArButton_OpensTheStatusPanel… (painel aberto)
- [ ] `arpanel_premium_light.jpg` ← novo
- [ ] `arpanel_premium_dark.jpg` ← novo
- [ ] `arpanel_playful_light.jpg` ← novo
- [ ] `arpanel_playful_dark.jpg` ← novo

## 12 · Painel do guia (✦) + Azu
- Como: MainScreenSceneTests.ThePanelsRow_StartsTheTour… (painel aberto antes do toque)
- [ ] `guidepanel_premium_light.jpg` ← novo
- [ ] `guidepanel_premium_dark.jpg` ← novo
- [ ] `guidepanel_playful_light.jpg` ← novo
- [ ] `guidepanel_playful_dark.jpg` ← novo

## 13 · On tap aberto (Premium painel · Playful cacho)
- Como: existe: copiar u_dc1/ontap_<style>_<mode>.jpg (CardFlowSceneTests) ou u_ot9/open_*
- [ ] `ontap_open_premium_light.jpg` ← existe: `design_review/u_dc1/ontap_premium_light.jpg`
- [ ] `ontap_open_premium_dark.jpg` ← existe: `design_review/u_dc1/ontap_premium_dark.jpg`
- [ ] `ontap_open_playful_light.jpg` ← existe: `design_review/u_dc1/ontap_playful_light.jpg`
- [ ] `ontap_open_playful_dark.jpg` ← existe: `design_review/u_dc1/ontap_playful_dark.jpg`

## 14 · On tap + Média (Sub-row · pergaminho)
- Como: existe: copiar u_ot9/media_* (Premium) e u_ot10/media_playful_*; ou OnTapSceneTests (OnTap_*)
- [ ] `ontap_media_premium_light.jpg` ← existe: `design_review/u_ot9/media_premium_light.jpg`
- [ ] `ontap_media_premium_dark.jpg` ← existe: `design_review/u_ot9/media_premium_dark.jpg`
- [ ] `ontap_media_playful_light.jpg` ← existe: `design_review/u_ot9/media_playful_light.jpg`
- [ ] `ontap_media_playful_dark.jpg` ← existe: `design_review/u_ot9/media_playful_dark.jpg`

## 15 · Painel mexido: agarrado + ⤢ repor
- Como: existe: copiar u_ot9/held_* (agarrado) e u_ot8/moved_* (⤢); WallPanelSceneTests (WallPanel_*)
- [ ] `held_premium_light.jpg` ← existe: `design_review/u_ot9/held_premium_light.jpg`
- [ ] `held_premium_dark.jpg` ← existe: `design_review/u_ot9/held_premium_dark.jpg`
- [ ] `held_playful_light.jpg` ← existe: `design_review/u_ot9/held_playful_light.jpg`
- [ ] `held_playful_dark.jpg` ← existe: `design_review/u_ot9/held_playful_dark.jpg`

## 16 · Guiar na borda + painel pequeno
- Como: WallPanelSceneTests (WallPanel_wc_*): câmara a 2,5 m e 4,5 m para o lado (2 prints: edge_squeeze_*, edge_small_*)
- [ ] `edge_premium_light.jpg` ← novo
- [ ] `edge_premium_dark.jpg` ← novo
- [ ] `edge_playful_light.jpg` ← novo
- [ ] `edge_playful_dark.jpg` ← novo

## 17 · Cartão a meio (Half)
- Como: existe: copiar u_dc1/half_<style>_<mode>.jpg (CardFlowSceneTests.TheFiveStates…)
- [ ] `half_premium_light.jpg` ← existe: `design_review/u_dc1/half_premium_light.jpg`
- [ ] `half_premium_dark.jpg` ← existe: `design_review/u_dc1/half_premium_dark.jpg`
- [ ] `half_playful_light.jpg` ← existe: `design_review/u_dc1/half_playful_light.jpg`
- [ ] `half_playful_dark.jpg` ← existe: `design_review/u_dc1/half_playful_dark.jpg`

## 18 · Cartão inteiro (Full)
- Como: existe: copiar u_dc1/full_<style>_<mode>.jpg
- [ ] `full_premium_light.jpg` ← existe: `design_review/u_dc1/full_premium_light.jpg`
- [ ] `full_premium_dark.jpg` ← existe: `design_review/u_dc1/full_premium_dark.jpg`
- [ ] `full_playful_light.jpg` ← existe: `design_review/u_dc1/full_playful_light.jpg`
- [ ] `full_playful_dark.jpg` ← existe: `design_review/u_dc1/full_playful_dark.jpg`

## 19 · Tablet na parede + Mini
- Como: existe: copiar u_dc1/tablet_<style>_<mode>.jpg
- [ ] `tablet_premium_light.jpg` ← existe: `design_review/u_dc1/tablet_premium_light.jpg`
- [ ] `tablet_premium_dark.jpg` ← existe: `design_review/u_dc1/tablet_premium_dark.jpg`
- [ ] `tablet_playful_light.jpg` ← existe: `design_review/u_dc1/tablet_playful_light.jpg`
- [ ] `tablet_playful_dark.jpg` ← existe: `design_review/u_dc1/tablet_playful_dark.jpg`

## 20 · Só Mini
- Como: existe: copiar u_dc1/mini_<style>_<mode>.jpg
- [ ] `mini_premium_light.jpg` ← existe: `design_review/u_dc1/mini_premium_light.jpg`
- [ ] `mini_premium_dark.jpg` ← existe: `design_review/u_dc1/mini_premium_dark.jpg`
- [ ] `mini_playful_light.jpg` ← existe: `design_review/u_dc1/mini_playful_light.jpg`
- [ ] `mini_playful_dark.jpg` ← existe: `design_review/u_dc1/mini_playful_dark.jpg`

## 21 · Guia no Mini (cápsula · −10 s · legenda)
- Como: CardFlowSceneTests.OnTapGuide_OpensTheTablet… nos 4 looks (hoje só u_dc1/tablet_guide_premium_light) + MiniSceneTests.StopTheVisit… (pergunta)
- [ ] `guide_mini_premium_light.jpg` ← novo
- [ ] `guide_mini_premium_dark.jpg` ← novo
- [ ] `guide_mini_playful_light.jpg` ← novo
- [ ] `guide_mini_playful_dark.jpg` ← novo

## 22 · Média pop (só Mini, com o guia)
- Como: existe: copiar u_dc1/mini_media_<style>_<mode>.jpg
- [ ] `mediapop_premium_light.jpg` ← existe: `design_review/u_dc1/mini_media_premium_light.jpg`
- [ ] `mediapop_premium_dark.jpg` ← existe: `design_review/u_dc1/mini_media_premium_dark.jpg`
- [ ] `mediapop_playful_light.jpg` ← existe: `design_review/u_dc1/mini_media_playful_light.jpg`
- [ ] `mediapop_playful_dark.jpg` ← existe: `design_review/u_dc1/mini_media_playful_dark.jpg`

## 23 · Zoom: pílula · canto · coluna + «Through time»
- Como: recorte de u_ot11/ar_* (pílula 2×); canto e coluna = mudar Zoom controls no Editor e repetir o print (zoom_corner_*, zoom_column_*)
- [ ] `zoom_premium_light.jpg` ← existe: `design_review/u_ot11/ar_premium_light.jpg`
- [ ] `zoom_premium_dark.jpg` ← existe: `design_review/u_ot11/ar_premium_dark.jpg`
- [ ] `zoom_playful_light.jpg` ← existe: `design_review/u_ot11/ar_playful_light.jpg`
- [ ] `zoom_playful_dark.jpg` ← existe: `design_review/u_ot11/ar_playful_dark.jpg`

## 24 · Definições + looks
- Como: MainScreenSceneTests.TheTopLine_TheGearOpensSettings… (Definições abertas)
- [ ] `settings_premium_light.jpg` ← novo
- [ ] `settings_premium_dark.jpg` ← novo
- [ ] `settings_playful_light.jpg` ← novo
- [ ] `settings_playful_dark.jpg` ← novo

Total: 24 ecrãs × 4 looks = 96 ficheiros (48 a copiar de prints existentes, 48 novos).
Testes sem Print hoje (AppScreens, CameraFlow, MainScreen, Mini): juntar um `Print(name)` igual ao de `CardFlowSceneTests` (TestEvidence/<Domínio>/…) ou screenshot pelo MCP em Play; nunca correr suites inteiras só para prints.
