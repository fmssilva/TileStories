# U-MD9a · Animate, the engine: the place's Animate set, its groups, Over the wall, the `animate` family · M · engine (no skin)
Brief for one worker round (**Sonnet** is enough: three pure rules over built data, one card family registration and two kit rows; no move).

Read it whole first. Then read:
- `U-MD9.md` (the packet, with «Update 12 Dec» and «Update 13 Dec»: binding where they differ; this brief is binding over both);
- `_ledger.md`; `proj_guides/domains/media/arquivo/decisions.md`: the lines below and MD-575/575 (this round's split and order).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `editor-rows` (two kit rows), `visual-check` (Editor rows only), `unity-playmode-fixture` (the rows' real-click tests), `unity-test-run`, `round-close`.

**ctx:**
- `python tools/ctx.py Media --focus Runtime/Rules Runtime/Sets Runtime/Data Editor`
- `python tools/ctx.py Wall --focus Runtime/Data Runtime/Rules/WallLife Runtime/WallLife`
- `python tools/ctx.py Card --focus Runtime/Navigation`

Never a bare `ctx.py Media`; never raise a cap.

**Runs after** U-MD6b part 1 or any other round, as long as Unity is free (one owner). Never together with U-MD5a (MD-576).

## Look reference
Engine only: no screen skin. The rules serve **md-14** (Animate page: «Wall 3 · Pictures 4 · 3D 1», Over the wall chips) and **md-29** (the wall playing, head line); the worker reads both prints to check the words and counts the rules give, nothing more. Editor rows: dark skin print per `visual-check`.

## Goal
- **`AnimateSetSource`** (Media/Runtime/Sets): the place's Animate set = the animation records (`kind:"animation"`) whose base (`m:` / `p:` / `w:`) is inside the place + the wall's Wall Life uses as items (`wall-life.json › uses`, and the place's `on_wall` uses: `PlaceData.on_wall`), read, never copied; wall first, then zone (planned: empty now), then place (MD-199, MD-328).
- **`AnimateGroupRule`** (pure, MD-265): `(item) → Wall | Picture | Model` (a Wall Life use = Wall; `w:` base = Wall; `m:` base = Picture or Model by the base record's kind; `p:` base = Wall: it plays on the place's tiles); `Groups(set) → present groups with counts`, `< 2 → none`; default Wall; `AnyTime(set) → count > 6`.
- **`OverTheWallRule`** (pure): `(map-layer uses, time stops with a scene, now) → chips [Real map · <stop dates> · Today] + selected`; Real map exists only when a use's look kind is `EffectKinds.MapLayer`; an hour chip = a `TimeStop` with `scene != ""`.
- **Card family `animate`** (MD-358): `BuiltInFamilies.Animate = "animate"`, order 32 (after Media 30, before AR 35), its label/icon keys; no block kind and no section yet (U-MD9b). The bar must not show an empty family (check `CardNavModel`).
- **1.2.12 › Animate › Filter · View** rows (data exists: `MediaKitData` animate `filter`, `view`): By group (default) · Chips · List ‖ Map; List (default) · Grid; the wall's mirror rows by inherit (as plays_first).

**Not here:** `AnimatePage`, the dock head row and the progress edge (U-MD9b, after U-MD4b + U-MD7b + U-MD3b), the `animate` block kind and 4.3 rows (U-MD9b), «New look…» (U-MD9b with 5.1), the item's flight (U-MD10), the bar of 6 order (U-MD15).

**Done =** the three rules and the source with their tests green; `animate` registered and the card bar unchanged on every fixture; two kit rows with dark-skin prints; fixtures green in the copied XML.

## Decisions (verbatim; tick each in the plan: applied / later block / [!])
- [ ] MD-575 · U-MD9 parte-se: **U-MD9a motor** (agora; a porta do motor está aberta: o registo `animation` do U-MD1a, o Wall Life e o `TimeState` existem) = `AnimateGroupRule`, `OverTheWallRule`, `AnimateSetSource` (lê `wall-life.json › uses` e `on_wall` dos lugares, nunca copia), a família `animate` do cartão na ordem 32 (MD-358; sem tipo de bloco nem secção ainda), as linhas 1.2.12 › Animate › Filter · View; **U-MD9b pele** depois do U-MD4b, U-MD7b e U-MD3b = `AnimatePage`, a linha da cabeça da doca a tocar, o tipo de bloco `animate` e as linhas 4.3 · líder Média (MD-L2) · U-MD9a/U-MD9b
- [ ] MD-576 · Com o U-MD5 também de motor aberto, a ordem dos motores é U-MD9a primeiro (as suas regras são puras e só leem dados construídos; o U-MD5 mexe no `TimelineBlockView` do cartão e no relógio, precisa do Unity mais tempo) e o U-MD5a a seguir; os dois nunca na mesma ronda (um dono do Unity) · líder Média (MD-L2) · U-MD9a/U-MD5
- [ ] MD-199 · Aba «Animate» (todas as animações do lugar, sobre a parede): primeiro as da parede (o terramoto, a parede inteira), depois da zona e do lugar; «Over the wall» (mapa real; a hora: 1755, reconstrução, hoje); Estilos; Compose (CTA) no topo; a tocar, a parede muda (rachas, poeira, a hora numa pílula no topo); recomendado = aba normal com o Guia em 1.º; o Guia a flutuar com Animate em 1.º = opção · Editor 4.2 Sections › Animate (secção nova do cartão) · código `AnimateSectionView` + `AnimationViewRule` (MD-153) · dados `places/<id>.json › animate[]`, `zones/<id>.json › animate[]`, `world.json › wall_layer.animate[]` · rec. · MD12 (comentário 13) · ⚠ DC (secção nova): precisa do OK dele · → em parte substituída por MD-255, MD-263, MD-265 (lista por grupo, sem Compose nem Styles)
- [ ] MD-255 · Página Animate = página Media (comentário 9): recomendado A «Lista»: a mesma cabeça; a mesma linha de filtros (List ‖ Timeline + Field-botão «All · 5 · the wall and its items»; ecrã pequeno/doca baixa = um botão de filtro, MD-248); a lista agrupada «The wall around it» · «Its items»; no fim Over the wall e Styles (chips); Compose CTA na cabeça; tudo igual no ecrã e na doca; B Grelha (o mosaico da Media com miniaturas animadas: bonito, mas sem «onde» nem duração) e C as secções da R11 sem filtro = analisadas · Editor 4.3 Blocks › Animate › View (List (default) · Grid) + filtros do Media kit (onde · quando · tipo) · código `AnimatePage` = `MediaGalleryPage` com o conjunto Animate · rec. · MD15 (comentário 9; muda MD-236) · → em parte substituída por MD-263, MD-265
- [ ] MD-263 · Compose sai da página Animate (comentário 1): a lista não tem linha nem botão Compose; Compose só existe numa animação aberta, nos comandos dela (parede a tocar = linha da cabeça da doca; item = aba debaixo da peça, MD-256) · Editor nada novo · código a lista do `AnimatePage` sem CTA · rec. · MD16 (comentário 1; muda MD-255 «Compose CTA na cabeça»)
- [ ] MD-265 · Filtros do Animate por grupo (comentário 3): recomendado A: na linha, um segmentado por ONDE toca «Wall 3 · Pictures 4 · 3D 1» (só grupos com animações; < 2 grupos = sem segmentado) + Field-botão «Any time» (quando; só com > 6 animações); abre em Wall; o mapa real vive DENTRO de Wall: chips «Over the wall» (Real map · 1755 · Rebuilding · Today) no fim da lista; tocar Real map = a planta de 1650 por cima da parede + pílula «The real map · 1650»; Styles saem da lista (o Style está nos comandos a tocar); List ‖ Timeline sai do Animate; B uma fila de chips (All · Wall · Pictures · 3D · Map: rola e esconde os últimos) e C List ‖ Map com os grupos dentro do Field-botão (os grupos ficam a um toque; o Map repete a lista) = analisadas · Editor 4.3 Blocks › Animate › Filter (By group (default) · Chips · List ‖ Map) · código `AnimateGroupRule` (puro: o alvo de cada animação → Wall · Picture · Model) · dados nada novo (o grupo vem do alvo da animação: parede, registo de imagem ou 3D) · rec. · MD16 (comentário 3; muda MD-255 List ‖ Timeline, grupos «The wall around it · Its items» e Styles na lista)
- [ ] MD-267 · Regra da cabeça (comentário 4): comandos da PÁGINA (parede a tocar, leitura, história, jogo) vivem na linha da cabeça da doca, no lugar da linha de filtros enquanto tocam, com o progresso na borda de cima da doca; comandos da PEÇA na aba debaixo da peça (MD-251); nunca uma barra pousada em cima da doca; aplica-se a: animação da parede (❚❚ · ■ · Style · 0:14 / 0:40 · Compose · Full), Stories (❚❚ · ■ · «Chapter 1 of 4»; a cena com See through | Compose · Full), Games (A hint · Skip · «20 points»); no ecrã a mesma linha fica na cabeça da secção · código `OrnamentAnchorRule`: âncora `DockTop` sai → `DockHead` (a linha da cabeça do `TsSheet`); `PieceBottom` fica · rec. · MD16 (comentário 4; muda MD-256 barra em cima da doca e MD-257 A hint · Skip em cima da doca)
- [ ] MD-328 · Animações e Wall Life: a predefinição de efeito de uma animação (`animation.preset`, 5.2 Effect presets) = um look do Wall Life (`wall-life.json › looks`, `EffectDefinition`); as animações da própria parede = os usos do Wall Life (3.1.5) lidos pelo Animate › Wall; sem `world.json › wall_layer.animate[]` nem `places/<id>.json › animate[]` novos; o orçamento = `EffectBudgetRule` · rec. · U-MD packets (auditoria; afina MD-79, 113, 199) · U-MD9
- [ ] MD-357 · Animação nova de um item (regra dev 12 dez): 5.1 uma animação › Effect preset tem «New look…», que cria o look na biblioteca central do Wall Life (hoje `wall-life.json › looks`, 5.2 Media looks) e o escolhe; nunca uma cópia nem um override no item; Calm/Reduzir = o `calm`/`reduced` do look (sai `animation.calm` do registo); `styles[]` = ids de looks do Wall Life; elementos/tokens novos de animação entram pelo Wall Life e pela tab App · rec. · Dev 12 dez (linha 30) · U-MD1a (dados) + U-MD7/U-MD9 (Editor)
- [ ] MD-358 · Família de blocos `animate` do cartão a seguir à `media` (Dev 12 dez, linha 30); o lugar na barra de 6 fica no U-MD15 (MD-228) · Dev 12 dez · U-MD9

### How the lines land here
- **Applied:** MD-575 (split), MD-199 (set order), MD-265 (groups, Any time > 6, Over the wall chips data), MD-328 (presets = looks, wall animations = uses: read only), MD-358 (family), MD-255/265 (kit Filter · View rows).
- **Later (U-MD9b):** MD-255 page shape, MD-263 (no Compose in the list: the page's), MD-267 (head row), MD-357 («New look…»).
- **Elsewhere:** the bar position (U-MD15, MD-228).

## What exists
| Piece | State |
|---|---|
| `MediaAnimation {base {m,p,w}, owner, preset, styles, loops}`, `MediaRecordKinds` | existe: Media/Runtime/Data/MediaKinds.cs, MediaRecords.cs (U-MD1a) |
| `PlaceMediaSource.Set(place, records, files)`, `WallMediaSource`, `MediaSet` | existe: Media/Runtime/Sets, Service |
| `MediaKitData` animate {filter, view, plays_first, scroll_to_list} | existe: Media/Runtime/Data/MediaKitData.cs (rows only for plays_first, scroll_to_list) |
| `WallLifeDocument {looks, uses, budget}`, `EffectDefinition.kind`, `EffectUse {look, media, placement}`, `PlaceData.on_wall` | existe: Wall/Runtime/Data |
| `EffectKinds.MapLayer` | existe: Services/Runtime/Rules/Effects |
| `TimeStop {id, date, name, scene, …}`, `TimeState` | existe: WallTime |
| `BuiltInFamilies` (about 10, stories 20, media 30, ar 35, guides 40, play 60, community 65, visit 70, navigation 85, meta 90) | existe: Card/Runtime/Navigation |
| Media asmdef refs Wall + WallTime | existe (no new reference needed) |
| `AnimateSetSource`, `AnimateGroupRule`, `OverTheWallRule` | nada encontrado: `class AnimateGroupRule\|OverTheWallRule\|AnimateSetSource\|AnimatePage` under `Framework/**` |

## Files
- create: `Media/Runtime/Sets/AnimateSetSource.cs`, `Media/Runtime/Rules/AnimateGroupRule.cs`, `Media/Runtime/Rules/OverTheWallRule.cs`; tests in `Media/Tests/EditMode/`.
- change: `Card/Runtime/Navigation/BuiltInFamilies.cs` (+ `Animate`, order 32) and its words/icon keys (`CardStrings.Keys.FamilyAnimate`; icon = the Animate icon of U-MD2a, check `UiIcons`); the 1.2.12 Animate foldout rows (`Media/Editor`), the index nodes `app.design-system.media-kit.animate-filter`, `.animate-view` and the wall mirrors; counts + EDITOR_INDEX.md.

## Shapes
```csharp
public enum AnimateGroup { Wall, Picture, Model }
public sealed class AnimateItem { public string Id; public MediaRecord Record; public EffectUse Use; public string Source; } // Record xor Use; Source = wall · zone · place
public static class AnimateSetSource { public static List<AnimateItem> Set(POIData place, IReadOnlyList<MediaRecord> records, WallLifeDocument life); }
public static class AnimateGroupRule {
    public static AnimateGroup GroupOf(AnimateItem item, Func<string, MediaRecord> recordOf);
    public static List<(AnimateGroup Group, int Count)> Groups(IReadOnlyList<AnimateItem> set, Func<string, MediaRecord> recordOf); // < 2 groups → empty
    public static bool AnyTime(IReadOnlyList<AnimateItem> set); // > 6
}
public static class OverTheWallRule {
    public readonly struct Chip { public readonly string Id, Words; public readonly bool Selected; }
    public static List<Chip> Chips(IReadOnlyList<EffectUse> uses, Func<string, EffectDefinition> lookOf, IReadOnlyList<TimeStop> stops, string selected);
}
```

## Data examples
- LivingRoom: the wall's uses (earthquake look) + 2 picture animations + 1 model animation → Groups = Wall 1 · Picture 2 · Model 1; AnyTime false.
- Only picture animations → Groups empty (no segmented).
- Stops 1755 (scene), Rebuilding (scene), 1900 (no scene) + a `map layer` use → chips Real map · 1755 · Rebuilding · Today.

## Steps
1. `AnimateGroupRule` + tests; `OverTheWallRule` + tests.
2. `AnimateSetSource` + test with a LivingRoom fixture (read only; `Data/` unchanged).
3. `animate` family; card nav fixtures unchanged.
4. Kit rows (dark skin prints).
5. Tests.

## Visual walk (Editor; **dark skin**; default width and 620 pt)
1. 1.2.12 › Animate shows Filter (By group) and View (List) under the two existing rows. [print]
2. The wall's mirror rows inherit; a change marks «changed». [print]

## Tests (feature tier)
- **EditMode, new:** `AnimateGroupRuleTests`, `OverTheWallRuleTests`, `AnimateSetSourceTests`, `MediaKitAnimateRowsTests`.
- **EditMode, kept:** `WallLifeDirectorTests`, `WallLifeLookRuleTests`, `ServicesEffectBudgetTests`, `WallEffectGuardTests`, `CardNavModelTests`, `MediaKitRowsTests`, `MediaKitDataTests`, `RulePurityTests`, `AssemblyLevelTests`, `EditorRowBindingTests`.
- **PlayMode, kept:** `PoiCardNavBarSceneTests`, `WallLifePlayerTests`.
- **Planted break, seen red once:** `GroupOf` maps a `p:` base to Picture → `AnimateGroupRuleTests` red.
- **Filters:**
  - EditMode: `test_names: ["TileStories.Editor.Tests.AnimateGroupRuleTests","TileStories.Editor.Tests.OverTheWallRuleTests","TileStories.Editor.Tests.AnimateSetSourceTests","TileStories.Editor.Tests.MediaKitAnimateRowsTests","TileStories.Editor.Tests.WallLifeDirectorTests","TileStories.Editor.Tests.WallLifeLookRuleTests","TileStories.Editor.Tests.ServicesEffectBudgetTests","TileStories.Editor.Tests.WallEffectGuardTests","TileStories.Editor.Tests.CardNavModelTests","TileStories.Editor.Tests.MediaKitRowsTests","TileStories.Editor.Tests.MediaKitDataTests","TileStories.Editor.Tests.RulePurityTests","TileStories.Editor.Tests.AssemblyLevelTests","TileStories.Editor.Tests.EditorRowBindingTests"]`
  - PlayMode: `test_names: ["TileStories.Tests.PoiCardNavBarSceneTests","TileStories.Tests.WallLifePlayerTests"]`
  - Check each name's namespace in its file before the run.

## Out of scope
U-MD9b (page, head row, block kind, 4.3 rows, «New look…»), U-MD10 (flight), U-MD15 (bar order), the zone's animations (planned subject, MD-29/38), Wall Life authoring.

## Stop condition
- Stop and report when the rules, source, family and rows are green in the copied XML and the card bar is unchanged.
- Registering the family changes any card nav result = stop, report (no reorder beyond adding `animate`).
- A Wall Life use's place cannot be read without a Wall change = report; do not widen.

## Report
`round-close`, plus: the ID checklist; the data examples' outputs; the MD-328 mapping as built (Animate item → record or Wall Life use); dark-skin prints; planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. A `p:` base (a place) groups as Wall (rec.: it plays on the place's tiles) vs Picture. Rec. Wall.
2. «Today» chip always last when any hour chip exists (rec.) vs only with a `today` stop. Rec. always: it returns the wall to now.
