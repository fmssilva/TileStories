# U-DC21 · Azu on the wall · L · with the world container (its client 4, the WC plan's W10) · engine now · skin after LY2
Shared rules + names: `_README.md`. Last block (DC-228). Needs U-DC11 (`w:` targets, the chosen-place guide, projected corners), U-DC18 (`MascotPresence.Wall`, trail), U-DC19 (poses `walk`, `look`, `point`, `hop`), U-DC20 (`AzuPlacement` free-spot logic).

## Goal
On the AR wall the guide leaves home and walks on the wall's plane to beside the target (a marker or a wall region), the target gets the camera corners; off screen Azu leans on that edge with the edge guide. Premium: Azu stays home in the corner and looks; Playful: the nearest free spot by the point (off the model, regions, labels, On tap, panel), looking at it. Azu declares his world class (15 cm, 64-96 px, the ladder's 2nd step).
**Done =** prints (wall photo / flat wall): Playful walking strip to a marker, Premium looking from home, off screen with Azu at the edge, × light/dark; `AzuWorldSpotTests`, `AzuOnWallSceneTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-178 · Parede RA: o Azu sai de casa e caminha no plano da parede até ao lado do marcador (cliente do world container, `wpSpotSolve`), farol no marcador; pormenor = os mesmos cantos; fora do ecrã = `EdgeGuideRule` + `EdgeIndicatorView` com o Azu nessa borda · rec. · DC5 · OK dele 10 dez
- [x] DC-197 · 3D e parede: Premium o Azu fica em casa no canto e olha; Playful o lugar livre mais perto do ponto (fora do modelo, regiões, etiquetas, On tap, painel), a olhar; o farol sai em todo o lado → cantos (44 pt num ponto); substitui o farol DC-177/178 · rec. · DC6 · aceite 10 dez
- [x] DC-191 · Rasto: cometa dourado curto (≤ 60 pt, some em 0,25 s); Playful + 3 linhas de movimento e pó só no salto; nada fica no ecrã; Reduzir movimento sem rasto; Calmo/poupança só cometa · rec. · DC6 · aceite 10 dez
- Depends on: 
- [x] DC-172 · Andar no cartão = aspeto → célula por Estilo: Playful anda, Premium o Mini olha + cometa parado desse lado (DC-157); Vivo/Calmo fica por Público (7.1.4); parede RA e 3D: anda nos dois; Reduzir movimento: não anda · rec. · DC5 · OK dele 10 dez (Premium vs Playful vs parede)
- [x] DC-192 · Um só Azu na app: `MascotPresence` (Guia) sabe onde está; os outros sítios mostram ✦; prioridade painel › mostrar › Mini › flutuar › casa; ✦ da barra principal: o painel cresce dele, o Azu salta de casa para a cabeça, o ✦ fica Selecionado e fecha (em vez do botão inerte cinzento) · rec. · DC6 · aceite 10 dez
- [x] DC-199 · Conflitos: ordem única visitante › painel aberto › guia a falar › guia a mostrar › oferta › resto; movimento: Reduzir movimento › Calmo/poupança › Estilo; regras novas: pinch do visitante acaba o zoom do guia; a leitura acende o texto à vista (bloco, senão legendas; bolha só no chat); o contorno para enquanto o Azu voa; os cantos ganham ao lugar do Azu; o gravador traz o Azu à cabeça do painel; só o toque longo pega no Azu · rec. · DC6 · aceite 10 dez
- [x] DC-214 · Parede: a moldura = 4 cantos projetados por frame via `WorldLayer`, ≥ 44 pt, presos à faixa do ecrã; fora do ecrã primeiro o Guiar na borda; o mesmo componente é o alvo de encaixe do Lay it on the wall (MD-85/104) · rec. · DC7 · aceite 10 dez

## See first
- Look source: LY2 validated prints when they exist; until then:
- `dc3/g5_wall_strip.jpg` (Azu leaves home → walks on the wall's plane (smaller far away) → stops beside the marker and points; a wall detail = the same corners; off screen: Azu leans on that edge with the chevron and glow — the beacon is superseded by DC-197), `dc3/g6_3d.jpg` (Premium home looking · Playful at the free spot nearest the point; corners, no beacon), `dc3/g5_lab_wall.jpg` (the Lab's walk to the wall).
- DC3 doc › DC5 §5 «O guia na parede RA», DC6 §7 «No 3D e na parede», «Matriz de conflitos» row «Azu na parede × marcadores × painel aberto × On tap × Guiar na borda» (the world ladder: open panel › Azu › markers; never over On tap; off screen → edge).
- `WC_world_container_plano.md` (W10: «Azu: 15 cm, 64-96 px, 2.º degrau»; the ladder; `WorldSpotRule`).

## Lab source to port
- `mascot/walk.js` `azWallStand` (:21-31): hop `--ts-duration-long` 1.1 s, lift sin(e·π)·60; walk pace 240 px per 1.1 s; bob |sin| × size × 0.05 (Fun 0.12); scale size/64; feet at (x − 32, y − 70); Reduce Motion / Calm travel: he appears there. `azWalk` (:6-11): 1600 ms in-out, arc −sin(e·π)·70 px, scale 1 → .58 with distance.
- `world/guide-button.js` home: `azHomeBox` (:217-226) x = side edge ± 8 px, y clamped to [2.5 × touch target, H − figure − navbar 64 − touch target]; rises in 8 px steps (max 3 targets) off markers and the wall panel (:234-235).
- `mascot/azu3d.js` look-at (:22): head Y .3, look Z 140, lean K .5.
- The free spot «beside the point» = the tour balloon's (`wpSpotSolve` → Unity `WorldSpotRule`): no second mechanism.

## Unity today
- Exists, reuse: `Wall/Runtime/Rules/World/WorldSpotRule.cs` (the 8-side free-spot solver: Azu is its client), `PriorityLadder.cs` (Panel › Azu › Marker › Label), `WorldClassResolver.cs`/`Wall/Runtime/Records/WorldRecords.cs` (`WorldClasses.Azu = "azu"`), `Wall/Runtime/Panel/World/WorldLayer.cs` (one pass per frame, ladder order), `EdgeGuideRule` + `EdgeIndicatorView`, `Services/Runtime/Ui/Shared/ScreenBandRule.cs`; `Wall/Editor/WorldRows.cs` (rows `class-azu` at App and Wall levels; `DrawAzu` is `Planned(…, "W10")` → becomes live).
- New: `Wall/Runtime/Rules/World/AzuWorldSpot.cs` (pure): target point/quad + obstacles (the model's box, regions, labels, On tap, panel, bar) + style → Premium: `Home` (look at the target) · Playful: the nearest free spot by `WorldSpotRule` within reach, else the screen edge the edge guide uses (`EdgeGuideRule.Exit`).
- New: `Wall/Runtime/World/AzuWorldView.cs` (the figure on the wall's plane: a world-space quad or a screen-space figure placed by `WorldLayer` each frame with `ScreenScale`, sized by the class (15 cm, 64-96 px); walk = pose `walk` + translate along the plane; arrive = `look`/`point`; trail = `TsComet.Path` (U-DC13/18)). The 2D still poses (U-DC19) unless U-DC12 cleared the 3D RenderTexture.
- Change: `Guide/Runtime/Mascot/MascotPresence.cs` (`Wall` place: walking/arrived), `Wall/Runtime/Show/WallShowTargets.cs` (`Reach.WorldMove` triggers Azu's walk when Playful), `Wall/Editor/WorldRows.cs` (Azu class row live).
- The figure belongs to the Wall (world content), its mascot picture comes from `MascotProfile` through a Services-level contract (the Wall never references the Guide): `AzuWorldView.Dress` is a `System.Action<VisualElement, string>` set by the AppShell root to `MascotProfile.Dress`.

## Data
- A: `guide.json › azu.world.walks`, cells by Style (`[Scoped(ScopeDimension.Theme)] List<ScopeCell>`): `{"azu": {"world": {"walks": [{"key":"premium","value":"false"},{"key":"playful","value":"true"}]}}}` — DC-197 (newer than DC-172's «walks in both styles» on the wall) keeps Premium home and looking. World class sizes: `world.json` (exists, W4: the Azu class row). V: none.

## Editor
- 7.1 The mascot › `global.orientation-lod-zoom-displacement.world.azu-and-balloon` «In the world» (exists as a reference): + row `guide.the-mascot.in-the-world.walks` «Walks to what it shows» (`field: guide:azu.world`, `cell: theme`, On/Off; defaults Premium Off · Playful On; help: "On the wall the mascot walks to beside what it shows; off: it stays home and looks.").
- 2.5 / 1.2.11 «Classes › Azu + balloon» rows: from Planned (W10) to live (sizes 15 cm, 64-96 px).
- Index change: the new id + the W10 status; EDITOR_INDEX.md regenerated.

## Steps
1. Engine: `AzuWorldSpot` + tests (uses `WorldSpotRule`, never a copy); data + row.
2. `AzuWorldView` placed by `WorldLayer`; Azu's class live in the ladder (markers give way to him, he gives way to the open panel).
3. Walk/arrive/look/point + trail; off-screen edge lean; Premium home look.
4. Visual walk (flat wall in the Editor + the wall photo) → tests.

## Visual walk
1. Playful, a path to a marker: Azu leaves home (home empty), walks on the plane getting smaller far away, stops beside the marker (never over it, the labels, On tap or the panel), points; corners on the marker; trail fades (4-frame strip)? [yes/no per frame]
2. Premium: Azu stays home in the corner and looks toward the marker? [yes/no]
3. Marker off screen: Azu leans on the exit edge with the chevron and glow? [yes/no]
4. An open panel: Azu gives way to it; markers give way to Azu? [yes/no ×2]
5. Reduce Motion: he appears beside the target, no walk, no trail? [yes/no]
6. Size within 64-96 px at 1 m / 3 m (class 15 cm)? [measured px]
7. Light/dark × Premium/Playful on a sunny and a shaded wall photo: Azu readable? [yes/no]

## Tests (feature tier)
- EditMode (new): `AzuWorldSpotTests` (free spot off the model, regions, labels, On tap, panel; Premium = home; no spot → the exit edge; reach limit), changed `WallWorldLadderScaleTests` (Azu class live).
- PlayMode (new): `AzuOnWallSceneTests` (flat wall: walk to a marker and stop beside it; off screen → edge; Reduce Motion → appears).
- Guards: `DomainCategoryGuardTests`, `AssemblyLevelTests` (Wall ↛ Guide), `NoMascotLiteralsTests`, `EditorRowBindingTests`, `ScopedCellsGuardTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.AzuWorldSpotTests","TileStories.Editor.Tests.WallWorldLadderScaleTests","TileStories.Editor.Tests.DomainCategoryGuardTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.NoMascotLiteralsTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.ScopedCellsGuardTests"]`; PlayMode `test_names: ["TileStories.Tests.AzuOnWallSceneTests"]`.

## Risks / traps
- 3D in the world and the tablet session: nothing waits for it (2D stills; the 3D model by RenderTexture only per U-DC12 and the 6 Jan mascot).
- One solver: `WorldSpotRule` — a second free-spot search is a defect.
- Wall ↛ Guide: the dress delegate from the root.
- Real AR is not testable here: the flat wall (no AR) is the PlayMode stage; the device session checks AR (DeviceBuild only on the eve of a session).

## Out of scope
- The 3D point's Azu (Media). «Lay it on the wall» (WC + MD). Markers through the sheet (DC-C1, WC).

## Report
round-close + ID checklist + visual-walk table + prints `TestEvidence/U-DC21/` + XML.

## LY2 notes (validated 10 dez, `decisions/layouts.md`; look source = LY2 prints + LY2b section once published)
- LY2-08 Azu in the world: on-screen height ≥ 56 pt (world scale only raises it).
