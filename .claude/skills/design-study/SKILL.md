---
name: design-study
description: TileStories Stage 0 design study - a quick mockup page for deciding structure, design and features before any Lab build; recommended whole first, then options, clear labels, the fixed page template, design + motion principles, capture method. Must-read for every mockup or decision page.
---

# Design study (Stage 0 · mockup first)

It comes before every Lab build of a new feature or redesign. Small fixes skip it.

## 1. Order
1. **Existing first.** For each part, name the owner file + function, or write "none found" + the searches. List the duplications (the same rule or look in two places).
2. **The recommended whole.** Pick the best option for EVERY open question, then compose them into one clean mockup.
   - The whole screen must look good: no collisions, no leftover old pieces, nothing left for "the build will fix it".
   - Never show options on top of today's basic state.
3. **Options as variations of that whole.** Change one thing at a time. The recommended one is always shown first.
4. **End with the final integrated mockup** (all recommendations together), plus the Lab build list and the Unity path per piece.

## 2. The page (PT-PT, `design_review/<round>_<name>.html`), exactly this shape
- **One living page per domain:** if the domain has a page, edit that file (new round = new section on top, new prints new names; old prints stay). Marks: green outline = decide now · dark-grey outline + «Visto» = decided · dark-grey + «Substituído por …» = overridden, kept.
```
# <Título do estudo>   (one line: what is decided, ~N min to read)
## <Ecrã ou feature X> · Versão recomendada
- 3-6 short bullets: what to look at
- [print(s): Premium | Playful side by side]
## <X> · Opções também analisadas
### Opção A (recomendada) · <name> — print
### Opção B · <name> — print — why not (one line)
### Opção C · <name> — print — why not
## <X> · Decisões a confirmar
- <decision> → **Recomendado: <option>** (one line why)
(repeat the block for each screen/feature)
# Maqueta final integrada
# No Editor
## O que muda e detalhes importantes
- 3-5 bullets in plain words: what changes, the important details, the developer's flow with clicks counted
## Estrutura recomendada da tab
- the WHOLE tab as a tree (`.tree` monospace block): every level-1 node collapsed (▸), and only the node(s) this feature touches opened (▾) down to their rows; mark new (green) / changed (orange) / removed (struck); other tabs touched shown the same way on one line each
- names and numbers from the CURRENT `lab_src/EDITOR_INDEX.md` (re-read it; never from memory or old pages); a print of the Lab rows only if it adds something
# Na estrutura do código
## O que muda e detalhes importantes
- 3-5 bullets: what changes, the flow (who calls whom, per frame/event), data files
## Estrutura de pastas
- one tree from the root (`TileStories/Assets/Framework/`) down to the level the feature touches: sibling domains/folders on one collapsed line, the touched path opened to file level; same colour marks; then the Lab tree (`lab_src/src/<domain>/`) the same way
- folder names from the disk (`ls`), never invented

**Four dimensions on every decision page:** design (the screens) · Editor · code structure · data. **One mention per idea:** each fact appears once on the page (no repeating the decisions in the Editor or code sections, no "what it is" twice). Sections say only what is new to them.
# Nos dados
## O que muda e detalhes importantes
- where each config and content lives, by layer: **framework default** (`Framework/<Domain>/Runtime/…`, shipped, read-only to the developer) → **app** (`Apps/<App>/Data/app/<owner>.json`) → **wall** (`Data/<owner>.json`, `places/<id>.json`, …) → **visitor** (profile slice); media = record in `Data/media/<home>.json` + file in `Content/Media/<home>/`
- what the Editor writes when the developer changes a row (a cell in the app or wall file; never the framework default); empty = inherits the layer below; generated files (never edited)
- follow `_6.0_Unity_Implementation_Plan.md` §3 (lowest owner, one owner per file, ids not names); say any new file/family and its migration
## Estrutura dos dados
- one tree from `Assets/` down to the files the feature reads/writes: `Framework/…` defaults, `Apps/<App>/Data/…`, `Content/…`, marked new/changed/removed, with the key path of each value (e.g. `design.json › theme.cells[...]`)
# O que construir (Lab) · Caminho Unity
- reminder line: **after approval, update** `EDITOR_INDEX.md` + `EditorIndex.json` (index rules), `PROTOTYPE_STRUCTURE.md`, and the Unity structure in `_6.0_Unity_Implementation_Plan.md` / the block plan
```

**Labels:**
- Every print caption names its version: "Opção B · Painel de vidro". The recommended print carries a visible **RECOMENDADO** tag.
- Every decision line ends with "Recomendado: …". The reader must never wonder which one is the default.
- Specimen or variant pages say which is the default in the caption itself (e.g. "a · Botões — Gerado (por omissão)").

**Concise:** bullets, one line per decision, no prose. Each block is readable in about 1-2 minutes.

## 3. Design principles (judge every mockup against them; full rule `30` §3)
- **Fundamental: only the App tab's styles and elements.** Every piece in a mockup is a real App tab component/material/state (selected, pressed, open…), injected as is. A missing element is designed AS an App tab element (shown in the 1.2 tree on the page), never as a domain look. An improvement is offered as "novo default na tab App" or "override deste elemento" for the developer to pick.

- **Design serves use** (`30` §3). Wow never costs reading, ease or speed.
- **Look:** modern, immersive, minimal, with depth.
  - Big images behind; pieces with volume on top (edge, soft shadow fitted to the piece); one focal point.
  - The style is a skin over the same structure.
  - Premium is calm (dense glass, `30` §3.5).
  - Playful is lively: hand-drawn, irregular, brush-like lines of varying width, slightly rotated cards, more colour (role colours per button kind), solid with volume and depth. Occasional fun touches (balloon, sign post, tape). No small dots that read as status badges.
  - Studies print only phone portrait · Premium light (dev 11 Dec); styles and formats come in the domain's looks + formats round.
  - Playful stays minimal and light: drawn lines only on the few lead pieces (panel, CTA); the rest plain/Premium-like (e.g. the guide's chat); compact controls stay compact (a toggle stays a toggle).
- **Contrast on the real pixels behind:** text ≥ 4.5:1 (target 5:1), the per-letter rule on the sun wall; Bright light.
- **Motion and interaction:** every tap answers (scale, sound, haptic); pieces leave and return to where they come from; parallax and depth; short and interruptible; Reduce Motion respected.
  - Show motion as a 3-4 frame strip (start, mid, end) or a short loop, with its preset name (from the V7e Effects library).
  - Each template and component in the mockup names its effects (entry, press, page open, parallax, sound, haptic).
- **UX:** control and freedom (enter, leave, back, undo, stop, minimise); the system state always visible; one way to do each thing; thumb reach; 44 px targets; world-space buttons never carry essential controls (they shrink with distance).
- **Editor:** each option the mockup shows has a home row (lowest owner, domain-centric), edited in place. No per-field override buttons.

## 4. Capture method
- **Build:** a clean copy of HEAD:
  - `git archive HEAD proj_guides/_4.2_TileStories_Lab tools proj_guides/_6.0_Unity_Implementation_Plan.md | tar -x` into a short temp path;
  - copy in `lab_src/node_modules`, `lab_src/assets`, `proj_guides/mascote/3d`, the CardMedia folder, and `EditorIndex.json` from HEAD;
  - run `python build.py`;
  - serve it on its own port.
  - Never use the repo's lab_src (a builder may be in it). Close the server when done.
- **Mockups:** inject new pieces into the DOM by a capture script, using the real components and tokens. Never save to src.
- **Lock:** take the heavy lock per batch (`%TEMP%/ts_heavy.lock`, owner "lab | study | <round> | time | token", ≥ 3 GB free). Release only your own token. Keep batches short.
- **Prints:**
  - Base: phone portrait, Premium + Playful, light, EN, M. Add dark only for new surfaces over the camera.
  - JPEG for screens. Crop and zoom insets for small controls.

## 5. Return
The page path; one line per decision with its recommendation; the Lab build list; the Unity path; open risks. Commit nothing (the Architect commits and publishes).
