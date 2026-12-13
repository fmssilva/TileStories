# U-MD0 · Tablet spike: a piece on the wall + its button tab in world space · S · spike (never blocks)
Shared rules + names: `_README.md` §1-§5. Gate: a tablet session (memory «device builds only when needed»: one DeviceBuild the evening before). Runs whenever a tablet is at hand; no other block waits for it, but U-MD11 reads its numbers (relocalising, PoseSmoother) and U-MD10 its legibility and fps limits.

## Goal
Measure, on the printed wall, what the World page needs before U-MD10/11 fix numbers:
- a picture **fitted** on its `w:` spot in a `WallPanelView`, with the **button tab** under it (a test `TsOrnament`, or a stand-in strip of 4 App buttons if U-MD3 is not built yet);
- legibility of the tab and the dock's text at 1, 2, 3 and 4 m, in shade and sun;
- alignment error of a fitted piece against the tiles (cm), jitter held still, the size of Immersal corrections with and without the SDK's `PoseSmoother` on the XRSpace;
- 60 fps with the cap of MD-196: 1 fitted + 1 over + 3 floating + 1 passing.

**Done =** a numbers table (one row per question above) in the report, the dev log lines copied, and prints/photos of the tab at each distance; a recommendation per number for U-MD10/11 (snap 10 %, tab size, relocalising Fit → Float).

## Decisions (verbatim, ticked)
- [x] MD-180 · Caminho Unity: doca = `SheetStopRule` + `CardBoxRule` (existem) + stop peek3cm; marcas = `TsShowFrame` + `WallShowTargets` (`w:`) + `WorldLayer` (existem) + número no mundo; imagem pousada = world container (`WallPanelView`, `IWallPanelContent`) + conteúdo imagem alinhada (médio: homografia); Azu = `AzuPlacement`/`MascotPresence` + modelo U-DC21; guia de borda = `EdgeGuideRule`/`EdgeIndicatorView`/`ChosenPlaceGuide` (existem); novos puros `OnWallRule`, `WallLostRule` (EditMode); spike no tablet: legibilidade a 1-4 m, alinhamento, sol · rec. · MD11
- [x] MD-210 · Immersal: a âncora do world container = o `XRSpace` do mapa (cena: XRSpaceRoot → XR Map + PlacementCorrectionAnchor = `MarkerSpawnRoot` → POIAnchor → Lugar no mundo → peças); árvore, Fit/Float/Pass/Over, voo e encaixe a 10 % funcionam (posições em unidades da parede; uma correção move tudo junto); o Immersal relocaliza de 2 em 2 s (rajada 10 sucessos / 15 s): pôr o `PoseSmoother` do SDK no XRSpace (Linear 0,5 s, salto > 5 m / 20°); em Relocalising as peças encaixadas mostram-se como Flutuar até ao próximo sucesso (depois encaixam em 300 ms); falhas do Immersal nunca perdem a parede (`ArSessionRule`) · por provar no tablet: erro em cm, tremor, correções, azulejos repetidos, sol, 1.ª localização, mapas por face, 60 fps · rec. · MD13 (comentário 4) · → spike de rastreio

### ID checklist
- **Applied here:** MD-180 (only its «spike no tablet» part: legibility 1-4 m, alignment, sun); MD-210 (the «por provar no tablet» list: cm error, jitter, corrections, repeated tiles, sun, first localisation, maps per face, 60 fps).
- **Not here:** the dock, marks, Azu and edge guide of MD-180 are U-MD3/U-MD10/DC; `WallViewRule` and Fit → Float are U-MD11 (MD-207/210); `OnWallRule`/`WallLostRule` were superseded (MD-207 → MD-234).

## Depends on (built)
- DevTools tablet tools (T4 session, all pure + a section in the dev panel):
  - `DevTools/Device/TrackingSpikeRule.cs` + `TrackingSpikeSection` + `TrackingSpikeLog` (jitter, corrections, drift walk; `TrackingSpikeTests`).
  - `DevTools/Device/ContrastCaptureRule.cs` + `ContrastCaptureSection` (worst pixel behind a text, 5th percentile).
  - `DevTools/Device/FrameRunRule.cs` + `FrameRunSection` + `FrameTimeReadout` (frame-time runs).
  - `DevTools/Device/DevSettingsPanel.cs`, `DeviceDevBoot.cs`, `WallSessionSection.cs`.
- WC: `Wall/Runtime/Panel/World/WallPanelView.cs`, `IWallPanelContent`, `UiDocumentContent`, `WorldLayer` (one pass per frame), `Wall/Runtime/Rules/World/WorldShowFrameRule.cs` (projected corners), `EdgeGuideRule`.
- Tracking: `Wall/Runtime/Tracking/ImmersalWallTracker.cs`, `Wall/Runtime/Rules/Session/ArSessionRule.cs`, `Wall/Runtime/Data/WallPlaneData.cs` (faces, maps). `PoseSmoother` is the Immersal SDK's (2.3.0), not in any scene or prefab (MD-210).

## See first
Look source: not a skin block (measures only). Rounds:
- **Doc final:** h «Blocos Unity» row U-MD0; g «Peça no mundo vs world container» (the cap).
- **R8** («R8 · 5 · ESTUDO FUNDO · o cartão inteiro na parede», «Unity · o que existe e o custo no tablet»): `m11_w_hero`, `m11_w_media`, `m11_w_lost`.
- **R9** («As imagens saem da doca», the cap 1 + 1 + 3 + 1): `m12_d_multi`, `m12_tree`.
- **R10** («R10 · 4 · Com o Immersal (VPS)»: the chain XRSpaceRoot → XR Map + PlacementCorrectionAnchor = `MarkerSpawnRoot` → POIAnchor; the limits table; the tablet list).
- **R12** («R12 · 3 · A peça no mundo»): `m15_fit_1`, `m15_fit_2`, `m15_it_wide_w`, `m15_cap_photo`, `m15_cap_video` (the tab to reproduce).

## Lab source to port
- None (the Lab has no camera tracking). The tab's measures come from MD-251 (40 pt buttons, 44 hit, corners 18) and the dock text from MD-264.

## Unity today
- **Exists, reuse:** the four DevTools sections above (no new section unless a question has no home; then one `WorldPieceSpikeSection` beside them, DevTools only, deleted when the spike ends, like `MediaSpikeRule`'s header says for its own spike).
- **New (temporary, DevTools only):** a spike content for `WallPanelView`: one picture + a 4-button strip under it, placed at a LivingRoom `w:` spot; nada encontrado: `class .*SpikeContent|WorldPieceSpike` under `Framework/**`.
- **Not touched:** no runtime code changes outside DevTools. The PoseSmoother is tried on the tablet build's scene copy only; whether it enters the LivingRoom scene is a recommendation for U-MD11.

## Data
- None saved. The log lines (`TrackingSpikeLog`, `FrameRunRule`) and the contrast captures are the output.

## Editor
- None (DevTools panel only).

## Steps
1. The evening before a session: one DeviceBuild with the spike content on (dev panel toggle), size and time in the report (skill `device-session`).
2. At the wall, the protocol (skill `device-session` human-in-the-loop): (a) fitted piece at 1/2/3/4 m, prints + contrast captures of the tab and the dock text, shade then sun; (b) jitter held still 30 s; (c) the drift walk; (d) corrections with and without the PoseSmoother (Linear 0.5 s, jump > 5 m / 20°); (e) repeated-tile check: aim at a look-alike patch; (f) time to first localisation; (g) frame runs with 1, then 1 + 1 + 3 + 1 pieces.
3. Table + recommendations.

## Visual walk
1. Tab buttons at 1-4 m: are the glyphs readable and the 44 pt hit kept (the tab is screen-sized, MD-251)? [photo per distance]
2. Fitted piece: error against the tiles in cm (tape on the printed wall). [measured]
3. Contrast of the tab glass (`--ts-glass-tab`) and the dock text on sunlit and shaded wall: ≥ 4.5:1 (memory «contrast for outdoor walls»). [ContrastCaptureRule numbers]

## Tests (feature tier)
- **EditMode kept green:** `TrackingSpikeTests` (and any new spike rule's own test if a rule is added). No PlayMode.
- **Filters:** EditMode `test_names: ["TileStories.Editor.Tests.TrackingSpikeTests"]`.

## Risks / traps
- World-space touch on the tablet is unproven (WC W2 risk): try a tap on the strip; if taps miss, report it for U-MD10 (the tab is a screen element following the projected quad, MD-208/251, so it should not depend on world-space touch).
- Never gate a block on this session (memory «nothing waits for a tablet session»).

## Out of scope
- Building the World page, the snap or the off-wall question (U-MD10/11).

## Report
round-close + the numbers table + recommendations for U-MD10 (snap area, tab size) and U-MD11 (PoseSmoother in the scene, Fit → Float while relocalising) + photos `TestEvidence/U-MD0/`.

## LY-MD notes
- The tab's look on the tablet is compared with the LY-MD tablet prints once validated.

## Update 12 Dec · Média lead (MD-330..359; dev 12 Dec lines; binding over this packet where they differ)
- No new line here. MD-332 `size_m`/`stands` may be measured in the spike if a 3D is placed (optional).

## Update 13 Dec · MD-F (binding over «Look source» above)
- Look reference = the canonical screens in `proj_guides/domains/media/screens/` (one print per screen, `screens.json`): md-26, md-27 (what the spike measures against). Looks + formats stay linked per screen in `proj_guides/domains/media/_media.md` §1; the old `md2_media/screens/` moved there.
- Plan home: `proj_guides/domains/media/_media.md` (replaces `plans/U-MD_media_plano.md`, now a pointer).
