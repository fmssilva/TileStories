# U-CL-KIT-U5 · App tab · Editor by level
Size: M
Stage: build
Base: dc4ff61
Paths: TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/_app-tab.md; proj_guides/_5.2_Editor_Hierarchy.md; proj_guides/_6.1_Editor_Index/*; TileStories/Assets/Framework/**/*.cs
Model: opus, medium

Goal: the App tab's Editor nodes are 1.2.1–1.2.10 in level order (AT-270), each opening the demo screen at its level, and every kit row edits a value that changes the app and the demo screen: 1.2.1 Base (with «Cores globais»: groups, accent, CTA gold, status — AT-269), 1.2.2 Superfícies, 1.2.3 Linhas e luz, 1.2.4 Elementos, 1.2.5 Componentes (bars and rows + messages and Guide), then the rest per `kit_types.html` §5–§6.
Replaces: the free numbers 1.2.13–1.2.16 and the old 1.2.1–1.2.12 nodes (to `retiredNumbers`); the read-only group-colour row (U3 Q5); «planned» rows in 1.2.2–1.2.5; stale node numbers in code text and `_5.2_Editor_Hierarchy.md`.
Out: folder moves and deleting old types/tokens (U6); client pages (PROPAGATE).
Look: `kit_types.html` §6 «Aba do Editor» (tree, old → new table) and `domains/app-tab/_app-tab.md` header rules.

## Pack
- Decisions in force: AT-269 (one home for colours, edited in 1.2.1 › Cores globais), AT-270 (renumber by level, old numbers to `retiredNumbers`), AT-272.
- The target tree and the old → new table: `proj_guides/_4.2_TileStories_Lab/design_review/kit_types.html` lines ~1010–1056 (§6) and ~1134–1142 (§9 U5).
- Owners: `PoiEditor/EditorIndex.json`, the row files `Services/Editor/Design/*Rows.cs`, `PoiEditor/Editor/Kit/EditorRowDrawers.cs`, the demo screen `ComponentGalleryLevels`.
- Skill: `editor-rows` (must read).
- Group colours: a colour drawer per family per look, writing the theme asset; the demo screen and the nav bar follow.
- Developer's words, in force: «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas para mudarmos linhas e superfícies e mudar tudo… percebemos pelos nomes o que estamos a configurar: se é uma característica, um elemento, um componente ou uma página inteira».
- Restrictions: node titles say the level («Nível 1 · Superfícies» …); no row without an owner; a test per new row (one real click).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | editor | the App tab tree 1.2.1–1.2.10 in level order beside §6's tree | img: TestEvidence/rounds/U-CL-KIT-U5/tree.jpg | same order and names | done |
| 2 | editor | each level node opens the demo screen at its level, 4 looks | img: TestEvidence/rounds/U-CL-KIT-U5/levels.jpg | one strip per node | done |
| 3 | editor | numbers in order, old numbers in retiredNumbers, every row has an owner, 0 planned rows in 1.2.2–1.2.5 | test: EditorIndexTests | all pass | done |
| 4 | editor | Cores globais: changing a group colour changes the nav bar and the demo | test: GlobalColoursEditorNodeTests | one real click per row | done |
| 5 | editor | the level nodes still drive their values | test: SurfaceEditorNodeTests, LinesEditorNodeTests, ElementsEditorNodeTests, ComponentsEditorNodeTests | all pass | done |
| 6 | data | values unchanged by the move | test: ThemeValuesMatchTests | 0 differences | done |
| 7 | docs | `_5.2_Editor_Hierarchy.md` and code text name the new numbers | run: python proj_guides/_6.1_Editor_Index/render_index.py --check | exit 0 (it already failed on the counts block at a42e9db: fix that too) | done |
| 8 | design | each level node's demo strip, 4 looks | img: TestEvidence/rounds/U-CL-KIT-U5/levels.jpg | one strip per node | done |
| 9 | code | outside the other Paths only comment lines changed | file: TestEvidence/rounds/U-CL-KIT-U5/comment_only_check.txt | code equal to dc4ff61 | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
