# TileStories Lab: the folder

The one Lab of TileStories. **Its entry is `lab_src/README.md`**: what the Lab is, its link, how to build, serve, test and publish,
and where each domain lives. This page says only what this folder holds.

| Path | What it is |
|---|---|
| `lab_src/` | the Lab: its code (`src/`), build, tests, tools and maps (`lab_src/README.md`, `lab_src/PROTOTYPE_STRUCTURE.md`) |
| `voicebench/` | the guide's narration, rendered once per voice set (`voicebench/README.md`) |
| `music/` | the guide's music (`music/tracks.js` and its tracks), loaded and published with the page |
| `design_review/` | the review pages the developer answers between rounds |
| `research/` | the studies the design rests on (R1-R6: 3D models, video, the features' organisation, AR competitors, authoring layers, wall effects; the effects' organisation, media sourcing, profile editing, the Editor index's audits) |
| `briefs/` | the P0-P1 round briefs (history; later briefs live in `../__AI_worker.md`) |
| `keys.local.js` | this computer's keys for the local Lab (ignored by git; `lab_src/keys_local.py` writes it) |

**The pictures** of the Lab's test wall (`lab_src/assets/`) are 900 px copies of `proj_guides/detail_card/content/images/`, with their
sources and licences in `content/SOURCES.md`.

## The old records at this folder's root

The pages below are records of the designs the Lab grew from. Nothing reads them (no test, build or publish step); they wait for
P7's archive (the developer decides each one).

- **The `_3.3.1` card prototype** (the card's look, feel and motion the `_3.3` re-plan was judged on, `_3.3` R9-R11): its Design-canvas
  artboards `Main.dc.html` (v4, "Ribeira Palace - card flow", live at https://claude.ai/artifact/2XsT5Ro1REGK4rRrS5vedc), `Story.dc.html`,
  `StoryEditor.dc.html` and their index `canvas.json`; `Premium_v5.dc.html` (v5, the premium target; its canvas is gone, this is its
  record) and its standalone export `TileStories Card v5 Premium – Ribeira Palace - premium card.html`; `v6/` (the Block definitions
  canvas: `Main.dc.html` + `Edge.dc.html`, live at https://claude.ai/artifact/AbjCw71ZMvdVkovGQppBB7) and its export
  `TileStories Card v6 Block Definitions.html`. The `.dc.html` files run only inside the Design canvas (its `support.js` runtime and its
  uploaded pictures). The canvas's picture ids map to the wall's files:

  | `/_blob/` id in the source | file |
  |---|---|
  | 62ec38f082ea17147941c71b371b2836 | paco_hero.jpg |
  | 580b9bc2a3dfa2b20c025043eb2531f3 | paco_gallery_1.jpg |
  | 1a15b527dc4fc1b9ab50aa5004dc1eb8 | paco_gallery_2.jpg |
  | 51b55b7a570249d27e29be2d883cfbbd | paco_gallery_3.jpg |
  | 9e3151f0d2f8f36bf0762a6d42d4ec3b | paco_gallery_4.jpg |
  | be43abe742fafb818d3027d854eac4d0 | paco_before_1755.jpg |
  | 859a087ab6c150825c75994ed346be9a | paco_after_today.jpg |
  | e1597e92cba3082ab7b7c3f019938252 | azulejo_detail.jpg (also the "camera" behind the sheet) |
  | 7dbc2ef927d7c937fe6394bf2a6e007c | paco_hotspots.jpg |

- **`Block Components Lab.html`:** the Block Components Lab at v8, the Lab's code before the merge, frozen at
  https://claude.ai/artifact/Gpjf7yvoYHjGebmmNhuw2o.
- **`Words on the Hero.html`, `Locate Button Study.html`:** two decided design studies (the hero's words; three lighter takes on
  "Show me where it is").
