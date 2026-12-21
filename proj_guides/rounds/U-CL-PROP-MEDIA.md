# U-CL-PROP-MEDIA · Media · every page on the App tab kit
Size: L
Stage: build
Base: c5b36c3
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/media/*; proj_guides/domains/app-tab/valores.md; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/*; TileStories/Assets/Framework/AppShell/Runtime/*
Model: opus, medium

Goal: every Media page (doc `domains/media/_media.md` §1–§26) is built only from App tab kit components (levels 3–4) over global tokens (levels 1–2), with no local colour, alpha, blur, line or face; each page uses glass and transparency for an AR, immersive, deep look, both as a screen page and on the wall; each page has a final print beside its mockup in the 4 looks.
Replaces: Media's local looks (GalleryFilterBar's own panel → kit `TsFilterPanel`; local USS colours/alphas/borders; page-own faces); Card-domain bar sizes 62/40 where Media hosts the card bar.
Out: new features; other domains (World/Card/On tap, Guide, Settings, Onboarding, AR screen come after, one domain per round); deleting old kit types (U6).
Look: `domains/media/_media.md` (each § has its print and decisions) and the App tab kit (`domains/app-tab/_app-tab.md`, `unity/u4*` prints).

## Pack
- Developer (21 Dec, 14:30): glass per look approved PL .70 / PD .88 / PlL .60 / PlD .88 (per-word contrast metric). Next: composition proof (largest kit composite, one TsTopBar, kit buttons only, all on the glass) + design pass vs mockups (e.g. sunk item control bar).
- Developer (21 Dec, 13:30): glass D, blur 0; solid exceptions only: chosen/CTA state colours, Playful paper tape + Guide highlighter; full pages (gallery, Downloads) are glass too. Each look has its own glass alpha (dark too transparent): tuned per look with worst-case contrast, sheet per look. Client pages import kit elements/composites; never name a surface/colour themselves.
- Developer (21 Dec, G2 comments): ONE glass for everything (bars, panels, control bars, buttons): `--ts-glass-a`/`-blur`/`-tint` per look; depth steps change light only; exception only a global `--ts-glass-solid`; mockups no longer decide transparency; max transparency that keeps text ≥5:1, tuned on 4 client pages; kit_lint red on any other alpha. Buttons default without labels.
- Developer (21 Dec): sheets = mockup | final 4 looks, normal wall only (interior only for contrast in G5). Global tokens always; a context difference becomes a global level-4 pick in the App tab, never a Media value; domain composites only compose kit parts. Kit controls size from content (no fixed width, no clip, no overlap), proved by a generic NoClipNoOverlap check.
- Decisions in force: the Media doc's MD-*/AT-* lines per §; AT-261 (one piece per function), AT-264 (≥ 4.5:1 on normal and interior walls), AT-269, AT-272, AT-275; KIT-FIX (glass bars/buttons, deep black dark base, lighter light base, wobbly Playful brush, no sun wall).
- Timeline (§3), developer 19 Dec: «a galeria normal, mas itens organizados por data e separadores de períodos, e scroll automático para o período selecionado, opcionalmente» → same grid, period separators, «scroll to period» an option, on by default.
- Developer's words for this round: «ver as páginas do domínio e confirmar que todas usam os componentes definidos na app tab; para cada página meter a usar os tokens globais, e dar prints para confirmar bom design… bom uso de transparências e glass para dar sempre estilo AR e imersivo e profundidade, tanto na versão da página de ecrã como wall.»
- Owners: Media pages in `Framework/Media/Runtime/`; kit in `Framework/Services/Runtime/Ui/Components/`. A look defect is fixed at the kit owner, never in the page; a missing piece is added to the kit first (CLAUDE.md 8).
- Plan sheet must hold, per page: today's print (4 looks), the kit components it should use, every local look found (census), the call (kit as is · kit change · new kit piece), screen and wall versions.
- Progress: one page group at a time (gallery+filters+timeline · item pages · on-wall pages · Animate · help/entries); sheet per page ≤ 30 min; first sheet = the gallery (§1) in 4 looks.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | one sheet per Media page, mockup above Unity, 4 looks | img: TestEvidence/rounds/U-CL-PROP-MEDIA/pages_all.jpg | contact sheet of every page sheet; each reads like its print, glass and depth | blocked: G2 gate - built in G3-G5 after the Architect's go |
| 2 | design | wall versions (§14–§21, §26) over the normal and interior walls | img: TestEvidence/rounds/U-CL-PROP-MEDIA/wall.jpg | glass over the wall, text reads | blocked: G2 gate - built in G3-G5 after the Architect's go |
| 3 | design | per page: kit components used, local looks removed, the call and why | file: TestEvidence/rounds/U-CL-PROP-MEDIA/pages.md | every § 1–26 has a row | blocked: G2 gate - built in G3-G5 after the Architect's go |
| 4 | design | contrast on the Unity pixels | file: TestEvidence/rounds/U-CL-PROP-MEDIA/contrast.md | ≥ 4.5:1 on the 2 walls | blocked: G2 gate - built in G3-G5 after the Architect's go |
| 5 | code | Media holds no local look | test: KitUseGuardTests | Media folder under G-E, red with a planted literal | blocked: G5 - Media C# allowances now 0 (KitUseGuardTests 150/150); G-E over Media USS and the planted-literal red come in G5 |
| 6 | code | timeline: grid by date, period separators, optional scroll to period | test: MediaTimelineSceneTests | all pass, option on and off | open: no results newer than the code in TestEvidence/rounds/U-CL-PROP-MEDIA |
| 7 | code | Media page tests | test: MediaGallerySceneTests, MediaTimelineSceneTests | all pass | blocked: 153-test run (Media* + CommandRows + ComponentsLevel) 151/153; TheField (7) format fixed after, passes; TheBarsMedia «big tile first» red only in the full run, green alone (order leak, to chase in G3) |
| 8 | docs | final prints in the Media doc | file: proj_guides/domains/media/unity/README.md | one print per § | blocked: G2 gate - built in G3-G5 after the Architect's go |
| 9 | editor | App 1.2.9 › Gallery and the wall's changes: «Scroll to the period» rows bind | test: EditorRowBindingTests | all pass | open: no results newer than the code in TestEvidence/rounds/U-CL-PROP-MEDIA |
| 10 | data | `gallery.scroll_to_period` resolves wall → App → On | test: MediaKitRuleTests | all pass | open: no results newer than the code in TestEvidence/rounds/U-CL-PROP-MEDIA |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
