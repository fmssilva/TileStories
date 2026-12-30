# U-KIT-GLASS-SEEN · app-tab (kit) · glass shows on screen at its token, one print path at 1x
Size: M
Stage: build
Base: 3bc8340b3
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/LookKit/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Card/Tests/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Media/Tests/*; TileStories/Assets/Apps/LivingRoom/Tests/*; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/test_kit_lint.py; tools/token_lint.baseline
Model: Opus, high

Goal: every glass face draws on screen at the opacity its token says. Today `TsVolume` (l. 332-336) skips the linear-light correction `VolumeRule.Seen` that every other face gets, and the glass blur token is 0 px in all 4 looks, so at 1x all glass reads at about half its token (search bar Playful dark: ~0.55 seen for 0.88). Fix it at the owner. Then:
- Re-open the R8 patch «Premium Sheet glass opaque»: with the fix, show the paper and bar at the earlier see-through value (0.97, and the mockup dc-13 look, where the wall's picture shows softly through the paper) beside opaque, for the developer to pick. Do not change the token's value before he answers; build the option sheet.
- One print path at 1x for print tests that capture the real app, so 1x and 2x never disagree again.
- A test that measures the glass opacity actually seen on a real-app print and compares it with the token.
Out: the nav bar deformation (open question to the developer); top bar over-picture colour (U-KIT-TOPBAR-E); On tap Media (U-ONTAP-MEDIA); text weight (U-KIT-TYPE-WEIGHT).
Look: `TestEvidence/review_29dez/audit_real_vs_kit.md` §1 and `img/audit-01.jpg`; `proj_guides/domains/app-tab/_app-tab.md` «Auditoria 29 Dez»; `proj_guides/domains/detail-card/_detail-card.md` R8 section (two glass levels, Premium opaque) and the R8b notes; `TestEvidence/rounds/U-CL-CARD-3-D2/card_wash_paper_1to1.jpg`.

## Pack
- Decisions in force: two glass levels (one glass for floating parts, Sheet glass for paper; kit_lint §7). Premium Sheet glass opaque since R8, now **under review**: it was a patch for this fault.
- Mockups (open all): `proj_guides/domains/detail-card/screens/dc-02-full-card-top.jpg`, `dc-13-about-body.jpg`, `dc-15-card-navbar.jpg`; home look: the decided home mockups named in `proj_guides/domains/navbar/_navbar.md`.
- Prints of today's state: `TestEvidence/review_29dez/img/audit-01.jpg` (same screen, 1x vs 2x), `TestEvidence/rounds/U-APP-TOUR/tour_home.jpg`, `tour_card.jpg`.
- **Real app first:** the acceptance prints are of the LivingRoom app, not only the App tab demo: home with markers, home rest, On tap, card Full and Half (About, Stories), the dock open; 4 looks; before/after on the same state; next to the demo row.
- Restrictions: fix at the kit owner (`TsVolume`/`VolumeRule`), never in a client; confirm each fix with its own tests only; a file touched is cleaned whole; commit list includes deletions.

Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs -- only its print call moved to ScreenPrint; its token_lint name (--ts-media-strip-tile) is Media's to clear (U-CL Media round)
Baseline: kept TileStories/Assets/Framework/Wall/Tests/PlayMode/OnTapSceneTests.cs -- only its print calls moved to ScreenPrint; its old token names (--ts-hand-ink, --ts-ontap-halo, --ts-ontap-line) are On tap's to clear (U-ONTAP-MEDIA)

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | real-app glass at its token, 4 looks, before/after, beside the demo; sheet of the paper options (opaque vs 0.97 vs dc-13) | img: TestEvidence/rounds/U-KIT-GLASS-SEEN/glass_seen.jpg; img: TestEvidence/rounds/U-KIT-GLASS-SEEN/paper_options.jpg | glass reads as the token; options side by side | blocked: paused 29 Dez by the developer (prints-only round of the kit demo pages); resume = final run |
| 2a | code | blend rule: seen value equals the token, by math | test: VolumeRuleTests | pass | blocked: paused 29 Dez by the developer (prints-only round of the kit demo pages); resume = final run |
| 2b | code | real-app seen alpha within 0.05 of the token, 4 looks, 1x = 2x ±3 | test: GlassSeenSceneTests | pass | blocked: paused 29 Dez by the developer (prints-only round of the kit demo pages); resume = final run |
| 2c | code | one print path: no `ScreenCapture.` outside `ScreenPrint` beyond the baseline | run: python tools/kit_lint.py | pass | blocked: paused 29 Dez by the developer (prints-only round of the kit demo pages); resume = final run |
| 3 | navigation | n/a: no path change | n/a: look round | — | done |
| 4 | editor | App tab glass rows show the seen value beside the token | test: EditorIndexTests | pass | blocked: paused 29 Dez by the developer (prints-only round of the kit demo pages); resume = final run |
| 5 | data | n/a: no data change | n/a: look round | — | done |
| 6 | settings | n/a: no visitor choice changes | n/a: look round | — | done |
