# U-DC19 · The mascot's contract (poses) · M · engine only (Editor rows + still poses; no LY2 gate)
Shared rules + names: `_README.md`. Before U-DC20 (the card needs `sit_on`, `point`, `look`, `hop`). The final mascot arrives 6 Jan: nothing here waits for it.

## Goal
A fixed list of named poses is the app's interface to any mascot: only `idle` is required; each pose names its source (a clip for a 3D model, a picture for 2D); a missing pose uses its named fallback and shows a warning (row + 9.7), never blocks; switching mascot needs no code (3D: one base controller + an `AnimatorOverrideController` per mascot; Humanoid optional fills the missing ones).
**Done =** Editor captures of 7.1.1 › Poses (a full mascot, one with only `idle`) and 9.7 with the warnings; the stock mascot's still poses on the card (Premium/Playful light) for `idle`, `point`, `look`; `MascotContractTests`, `MascotPosesDataTests`, `PosesRowTests`, `MascotProfileTests` green in the copied XML.

## Decisions (verbatim)
- [x] DC-198 · Contrato da mascote: lista fixa de poses com nome (7.1.1 › Poses, zero cliques quando os nomes batem) + Humanoid opcional enche as que faltam + a interface é da app; só `idle` obrigatória; falta = recurso + aviso (linha + 9.7), nunca bloqueia; ▶ por linha; o mesmo para 2D; Unity: controlador base + `AnimatorOverrideController`; dados `app/guide.json › mascot.catalog[].poses` · rec. · DC6 · aceite 10 dez
- Depends on (built): 
- [x] DC-62 · Nenhuma imagem da mascote fixa no código: botões, caras e painéis leem a mascote escolhida no domínio Guia IA (mudar a mascote muda em todo o lado) · Dev 09 dez · comentário DC2 #16 · guide/mascot · aceite 10 dez
- [x] DC-73 · `MascotProfile` = o leitor único no Unity (id, nome, imagem, modelo; por público; o visitante pode mudar); o `url()` sai de `Mascot.uss`; teste guarda; Lab nome via `mascotName()` · rec. · DC2-R · aceite 10 dez
- [x] DC-107 · A imagem da mascote só numa classe do catálogo USS (`Mascots.uss`, `.ts-mascot--<id>`) posta pelo `MascotProfile.Dress`; o guarda só aceita esses dois ficheiros · aplicado U-DC5
- [x] DC-110 · Até à linha 7.1.1 Character, todos os públicos veem a 1.ª mascote do catálogo (sem campo novo: o guide.schema não aceita extras) · aplicado U-DC5

## See first
- DC3 doc › DC6 §8 «O contrato da mascote (Editor 7.1.1)» (options a/b/c, the pose table with required / who uses it / fallback), DC6 «No Editor» (7.1.1 Poses tree, 9.7 + missing poses), DC6 «Nos dados» (`mascot.catalog[] {id, model, poses{<pose>: clip}}`: empty = the model's clip of the same name).
- Editor look: existing POI Editor rows (dark skin); no phone skin.

## Lab source to port
- `mascot/azu3d.js` `AZ3D_CLIPS` (:17): idle, talk, listen, think, point, walk, wave, celebrate, shrug, whisper, sit, knock (12, the names today's 5 Lab models share); `AZ3D_MORPHS` Blink, Open, Wide, Round; `AZ3D_ONCE` point, celebrate, shrug, knock (play once, hold the last frame); bones head `["head","mixamorig:Head"]`, body `["body","mixamorig:Spine"]` (:19); the import check (:39-42) reports missing clips, morphs, the front-arm mesh (`/armfront|front_?arm/i`) and size; `still_t` per clip under Reduce Motion/Calm (celebrate .7, shrug .5, whisper .25, knock .42; default 0).
- `mascot/gestures.js` (`D.guide.gestures` :29-149): the gestures' Unity keys (7.1.5) — they reference poses by these names.
- The contract (DC6 §8 table, the law): `idle` required (no mascot without it; the still picture stands in) · `talk` + mouths Open/Wide/Round (fallback: the face grows with the voice, DC-83) · `look` (head + body bones; fallback: mirror toward the thing) · `point` (fallback: look) · `walk` (fallback: slide with the comet) · `hop` (fallback: the arc of the still, today's azJump) · `sit_edge` (fallback: stand at the screen edge) · `sit_on` new (fallback: stand at the screen edge, DC-195) · `listen`, `think` (fallback: idle + the panel's Live light) · `wave`, `celebrate`, `shrug`, `whisper`, `knock` (fallback: the director skips the gesture). The Lab's `sit` = `sit_edge`.

## Unity today
- Exists, change: `Guide/Runtime/Mascot/MascotProfile.cs` (the one reader; `Mascot {Id, EditorName, FaceClass, Model}` stock) gains `PoseSource Pose(string pose)` (the picture class or clip name for the current mascot, else the fallback's) — still pictures as USS classes in `Mascots.uss` (`.ts-mascot--<id>--<pose>`, DC-107's rule: the picture only in the catalogue USS; `MascotProfile.Dress(element, pose)`); `Guide/Runtime/Mascot/Screen/MascotFigureView.cs` (`Pose` property → `Dress(Still, pose)`; the 3D path left for when a model exists); `PoiEditor/Editor/Publish/PublishChecks.cs` (9.7 lines: one warn line per missing recommended pose, naming the fallback); `Guide/Runtime/Data/GuideDocument.cs` new group `mascot` (+ `G("mascot")` in `WallDataFileMap`).
- New: `Guide/Runtime/Mascot/MascotContract.cs` (pure): `MascotPose` records `{Name, Required, Usage, Fallback, Once, StillT}` for the list above; `Resolve(IReadOnlyCollection<string> has, string pose)` → the pose itself or its fallback chain end; `Missing(has)` → (pose, fallback) list; `Accepts(has)` = has `idle` (or a still picture).
- New: `Guide/Runtime/Mascot/MascotAnimator.cs` (3D, used only when a model is set): builds an `AnimatorOverrideController` from the base controller `Guide/Runtime/Mascot/Mascot.controller` (one state per contract pose, placeholder clips) and the mascot's clips by pose name; Humanoid models: missing poses taken from the app's pose library (`Content/Mascot/Poses/*.anim`, empty today → fallbacks). Verify `AnimatorOverrideController` indexer + `ApplyOverrides` and `Avatar.isHuman` with `unity_reflect` first.
- New Editor: `Guide/Editor/MascotPoseRows.cs` (`[EditorRowOptions]`/`[EditorRow]` for 7.1.1 › Poses: one row per contract pose, its source picked from the model's clips (or a picture field for 2D), auto-filled when names match (zero clicks), ▶ plays the pose on the Game view's figure, a warning cell naming the fallback when missing).

## Data
- A: `guide.json › mascot.catalog[]`: `{"mascot": {"catalog": [{"id": "azu", "poses": [{"pose": "idle", "clip": "", "picture": "azu_idle"}, {"pose": "sit_on", "clip": "", "picture": ""}]}]}}` — an empty `clip` = the model's clip with the pose's name; an empty `picture` = none (2D: the fallback). `id` = the stock mascot's id (`Mascot.Id`). Reader: `MascotProfile`. Layer A. F: the pose list. V: none.

## Editor
- 7.1.1 Who and look › new list «Poses» (id `guide.the-mascot.who-and-look.poses`, `field: guide:mascot.catalog[].poses`, source `MascotPoseRows`): one row per contract pose in the contract's order; columns: pose name · its clip/picture · ▶ · status («ok» · «missing: stands at the screen edge»). Help: "The poses the app asks of any mascot. Only Idle is required; a missing pose uses the fallback named on its row and is listed before a build. Names that match the model's clips fill themselves."
- 9.7 Before a build › «Its lines»: + one warn line per missing recommended pose of the mascot in use ("The mascot has no Point pose: it will look instead"); severity warn (licences-style, never blocks).
- One ▶ on the 7.1.1 foldout shows the figure; per-row ▶ allowed (a pose needs a trigger to be seen).
- Index change: the new id + the 9.7 note; EDITOR_INDEX.md regenerated.

## Steps
1. Engine: `MascotContract` + tests; `mascot` data group + tests.
2. `MascotProfile.Pose` + `Dress(element, pose)`; still pictures for the stock mascot's `idle`, `point`, `look` (the Lab's renders as drafts, `Content/Mascot/<id>/`), `Mascots.uss` classes.
3. `MascotAnimator` (only compiled path; exercised by an EditMode test with a generated clip set).
4. Editor rows + 9.7 lines; real-window test.
5. Visual walk → tests.

## Visual walk
1. 7.1.1 › Poses (dark, default + 620 pt): 15 rows in order, idle marked required, names never ids, the status column readable, nothing clipped? [yes/no]
2. A mascot with only `idle`: every other row shows its fallback in words; 9.7 lists them as warnings; the build is not blocked? [yes/no ×2]
3. ▶ on `point`: the Game view's figure shows the point still? [yes/no]
4. Card, Premium/Playful light: the figure's `idle`/`point`/`look` stills sit in their box, no clipping? [yes/no]

## Tests (feature tier)
- EditMode (new): `MascotContractTests` (only idle required; each fallback chain ends on a pose the mascot has or the still; `Once` poses; `Missing` lists), `MascotPosesDataTests` (JSON round-trip; empty clip = same-name rule), `MascotAnimatorTests` (an override controller from 3 generated clips maps by name), Editor real-window `PosesRowTests` (rows listed; ▶ plays; the warning text names the fallback; `EditorDecision`-free). Changed: `MascotProfileTests` (Pose + Dress).
- PlayMode: none (stills only; the figure on the card is U-DC20's).
- Guards: `NoMascotLiteralsTests` (pictures only in `Mascots.uss` + `MascotProfile`), `EditorRowBindingTests`, `MessagesNameRowsNotKeysTests`, `DomainCategoryGuardTests`.
- Filters: EditMode `test_names: ["TileStories.Editor.Tests.MascotContractTests","TileStories.Editor.Tests.MascotPosesDataTests","TileStories.Editor.Tests.MascotAnimatorTests","TileStories.Editor.Tests.PosesRowTests","TileStories.Editor.Tests.MascotProfileTests","TileStories.Editor.Tests.NoMascotLiteralsTests","TileStories.Editor.Tests.EditorRowBindingTests","TileStories.Editor.Tests.MessagesNameRowsNotKeysTests","TileStories.Editor.Tests.DomainCategoryGuardTests"]`.

## Risks / traps
- Today's models have one-bone legs (no knees): `sit_on` needs a Humanoid or its own picture; until the mascot of 6 Jan, the fallback stands (DC-195).
- No 3D model in Unity yet: keep `MascotAnimator` behind a model check; never ship a placeholder clip as a pose.
- The guide.schema rejected extra fields before (DC-110): the new group goes through `GuideDocument` + `WallDataFileMap`, and the schema/baker if one validates guide.json (check `PoiEditor/Editor/Documents/Bake/`).

## Out of scope
- Where poses are used on the card (U-DC20) and the wall (U-DC21); the gestures' director (7.1.5, its own block); the final mascot (6 Jan).

## Report
round-close + ID checklist + Editor captures `TestEvidence/U-DC19/` + XML.
