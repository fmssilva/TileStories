# U-WC2-7 · world-container · the skin: Unity option sheets for every world-container look value, chosen in tokens
Size: M
Stage: build
Base: 3b7626d5d
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; TestEvidence/rounds/U-WC2-7/*
Model: Opus, medium

Goal: the developer picks every look value of the world container from Unity option sheets on the demo pages (each part: mockup | today | 2-3 options × 4 looks), and each value lives in one token; no client carries a look line.
Replaces: hard-coded look numbers left in world-container parts (moved to tokens) | nothing else
Out: behaviour (placing, aids, depth, See through, Full) stays; no new kit part; Helpers already chosen in the Helpers sheet are not reopened (read their decisions); the developer chooses later, defaults = the mockup.
Look: `domains/world-container/_world-container.md` §19 R11 (the list), §20–§20i; Helpers decisions in `domains/app-tab/_app-tab.md` (Helpers row)

## Pack
- Decisions in force: §19 R11 list (chevron + phone/person button CTA style: gold CTA fill, chevron with no fill, thicker, no black base; glow ellipse; outline; ribbon arrow; pill; question and «Wall found»; inert; Full ground (incl. `--ts-cmp-full-ground-blur`); 3D ring; figure colour/glow; gizmo and ghost alphas; See through (`--ts-cmp-see-through`, ruler look); piece controls ✕ / scale / move / Reset (word only if the icon does not read → «Labels by opt-in»); flight trail; Playful light bar icons and dock text contrast); moldura das fotos no mundo = opção A (vidro + luz a correr; escolhida = dourada), 3D sem moldura. (N1b = the top bar, done in U-KIT-TOPBAR-D; not in this round.)
- Mockups: the §20 sheet cells for each part; md-23 for See through.
- Owners: world-container parts in Wall/Runtime (Panel/World, Rules/World), kit tokens in the theme, Editor 1.2.8 rows.
- Restrictions: every chosen value is a token (`--ts-cmp-*`); sheets are Unity prints on the demo pages, not the Lab; no client file edits except removing a look line the guard finds.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | one option sheet per R11 part: mockup cell | today | 2-3 options, 4 looks, recommended first | img: TestEvidence/rounds/U-WC2-7/skin.jpg | every R11 part present, readable at size | open |
| 2 | code | every world-container look value reads a token; defaults = mockup | run: python tools/token_lint.py | green, no raw look numbers left in world-container parts (list in the plan) | open |
| 3 | code | guard: a world client with a look line goes red (planted) | test: WorldOwnerGuardTests | green, planted red | open |
| 4 | editor | 1.2.8 rows show each skin token with ▶ to its demo | run: python tools/kit_lint.py | green; EditorIndex + EDITOR_INDEX.md in step | open |
| 5 | data | n/a: look values are tokens, not wall data | n/a: no data | — | open |
| 6 | settings | Reduced motion: every animated skin part (glow pulse, trail, light run on the frame) has its still form | test: SkinSceneTests | green | open |
| 7 | navigation | n/a: no page or state change | n/a: skin only | — | open |

## Go
Plan accepted (TestEvidence/rounds/U-WC2-7/plan.md): classes D / O / B as written. Q1 show Rim and Ellipse side by side, no data change (the developer picks in the Helpers final sheet). Q2 ring = the H4-D figure ring; the model's Float ring → U-MD-3D-WORLD. Q3 Reset icon only. Q4 N1b is the top bar (done in U-KIT-TOPBAR-D): skip. Q5 row 2's proof = the new WorldOwnerGuardTests raw-number case. Q6 build frame A here. Q7 not in this round. Open each mockup beside its Unity print before the reviewer.
