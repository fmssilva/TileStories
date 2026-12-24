# U-ICONS-PLAYFUL-B · app-tab · icon colour (duotone) and the Playful CTA brush
Size: M
Stage: plan
Base: 2ec4dae
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Resources/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/app-tab/*; TestEvidence/rounds/U-ICONS-PLAYFUL-B/*
Model: Opus, medium

Goal: icons get colour where the look wants it, from one owner in the kit, before the icons are spread to the client pages (U-ICONS-2): Playful icons duotone (family tint + ink), chosen/CTA tints, the Playful CTA with the gold brush outline; an Editor › Icons checkbox «Use icon colour» per style, default Premium off, Playful on (data `app/icons.json › color{premium,playful}`). Premium stays mono by default.
Out: the Premium stroke weight (waiting his pick, U-ICONS-PRINTS), the 4 «proposed» drawings, moving client pages to the registry (U-ICONS-2), the Card (U-CL-CARD-2).
Look: `_app-tab.md` rows U-ICONS-PLAYFUL-B, U-ICONS-1, U-ICONS-PRINTS; decided 23 Dez (his «parece bem» to the Playful section of `design_review/icons_pick.html`): all Playful icons duotone with the family colour and the new violet `app` family; arrows and ✕ stroke only; the Playful CTA gets the gold brush; the review-page prints `img/icons_playful_light.jpg`, `img/icons_playful_dark.jpg`.

## Pack
- Owners: `TsIcons` (registry, U-ICONS-1) gains the treatment; tokens `--ts-icon-treat`, `--ts-family-<f>-tint` (+ `app` violet), chosen/CTA tints, offset 0.9 (study `TestEvidence/rounds/U-ICONS-PLAN/plan.md`); the button (`TsPressable`/CTA) draws the brush outline from a token; the «Icons» demo page shows normal / chosen / CTA / disabled per look with the checkbox on and off.
- Rules: one owner, tokens only (`--ts-cmp-` for part-level), no per-page colour; contrast ≥ 3:1 for the icon on its disc in every look; animated icons keep their frames tinted; a test proves Premium with the box off is unchanged pixel-for-pixel on the Icons page.
- Editor: skill editor-rows (1.2.4 › Icons: the checkbox per style).
- Plan first (M): what exists, the 6 dimensions, the risks, questions with recommendations; then wait for my go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Icons page + 3 client pages (Media, nav bar, Guide) in the 4 looks, box on and off; CTA brush in Playful | img: TestEvidence/rounds/U-ICONS-PLAYFUL-B/icons_colour.jpg | as the decided mockup; Premium default mono | open |
| 2 | code | one owner of icon colour; no page sets an icon colour | test: IconRegistryTests | green | open |
| 3 | editor | «Use icon colour» per style, real click test | test: IconColourEditorTests | green | open |
| 4 | data | `app/icons.json › color{premium,playful}`, empty = defaults | test: IconColourEditorTests | round-trip | open |
| 5 | settings | n/a: author choice only, no visitor key | n/a: author only | n/a: author only | done |
| 6 | navigation | n/a: no page change | n/a: no page change | n/a: no page change | done |
