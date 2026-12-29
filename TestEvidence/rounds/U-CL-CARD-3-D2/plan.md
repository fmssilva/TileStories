# U-CL-CARD-3-D2 · plan (M) · waiting for the go

Read: context.md (fresh), L1 Card/TestKit/PoiEditor, kit card + «Regras de todos os ecrãs», _detail-card.md R8 (S3 = C28 section styles → kit; S5 = card files out of the baselines; plan U-CL-CARD-3 §2 D), mockups dc-02/13/14/15, card_blocks.jpg, tour_card.jpg. Unity MCP answers; `compile.py Card` 0 errors.

## 0. Findings
- SectionStyleRule.cs + OpenSectionView.cs hold 5 kit_lint lines (`--ts-accent`, `--ts-ink`, `--ts-section-neutral`, `new Color(`): the tint maths (sRGB-to-linear mix, Stops, AmountAt, BlendLinear), the token picks and the painters (LookKit FadePainter, WavePainter, tile row) are card code. Kit precedent: `TsReadingLight` (client passes part + family; `--ts-family-<f>-*`), `SurfaceTone.Wash` + `--ts-surf-tone-wash-alpha` 0.22/0.26.
- 6 card .uss: 1,799 lines, ~715 declarations (~520 layout). Baseline: §8 50 lines, §9 38 lines. Dead blocks: `card-pill`, `card-show`, `card-action` (+ its `card-icon` selectors), `card-hero__shade`. §9 copies of kit names (always red): `card-text`→TsText, `card-icon`→TsIcon, `poi-card-mini`→TsMini, `card-pager`→TsPager. Lint false hit: `@import` read as block `.uss` (Components.uss).
- Live looks with no kit owner: block-frame metal rim/groove/elevation (PoiCard.uss), hero words on the picture (halo, on-scrim inks; Media.uss), drop cap (CardParts/Components), section overlap shadow.
- Reds (causes proven by reading; none is the card's look):
  1. LivingRoomSceneWiring: 4 scenes still list deleted `Guides.uss` (guid 7ed548ec…) in `blockStyles` + orphan `tokens:` (CardTokens guid 50288e2b…): LivingRoom, PanoramaDev, CardGallery, CardNavGallery.
  2. PoiCardSectionsSceneTests:190: asserts a Media section; Media owns none since md-25 → same predicate as its line 783.
  3. LivingRoomBlocksTests:450: `media_preview` is `CardAdds` (out of `Ordered`) → compare `All.Where(!CardAdds)`. FamilyIconAndWordsTests:133: `Greater(kinds, 30)` stale (exactly 30 now) → assert «a kind outside BuiltInBlocks» instead of a count. (Not «app kind outside the registry»: `size_comparison` is registered.)
  4. ThemePipelineTests:89: the full view is `TsScrollPage.Over` → `TsScreen.PaperForm` paints `--ts-sheet-open` since U-CARD-FULLVIEW-PAGE (e58f5b3); the test's `--ts-bg` is stale. Not Premium, not 1fcac25.
- PathFor (TestEvidence.cs:19-24): every `rounds/<id>` → repo `TestEvidence/` (committed). 28 callers, all closed rounds but this one.
- «today» clipped: TsTimeline horizontal events are fixed 160 px, 3 × 160 > 342 px card column (Timeline.uss:148-153).
- «Media» alternating: teardown `UseMedia(null)` → `MediaService.UseRecords(null)` sets an EMPTY list, `Read()` never re-reads (MediaService.cs:97-117); a red reloads the scene → next run passes.
- Also red after R8, not in the pack: ThemeParityTests.EveryLook…, GlassRoleGuardTests.TheTheme_DefinesEveryRole…, OneGlassCensusTests.EveryFaceIsTheGlass, PoiCardLiveUpdateTests.AnEditedText_… (see Q4).

## 1. Steps
| S | What | Owner (exists / none found) | Dimension lines |
|---|---|---|---|
| 1 | **TsWash** (L1 surface, `Ui/Components/Surfaces/Wash/TsWash.cs` + `Wash.uss` + pure `WashRule`): `Family` (key → `--ts-family-<f>`), `Tone` (family / accent / neutral = TsTones), `Amount`, `Start` (plain, fade, bands, wave, tiles), `Depth`, `Band(position)`, `Progress` (reveal through `UiMotion.Of`). Moves in: Tint/BlendLinear/Stops/AmountAt, the 3 token picks, the Fade/Wave/tile-row painters, `--ts-section-neutral`. | none found: `ctx --find "section tint" / "wash"`, grep Wash → only SurfaceTone.Wash (pill) | design: kit L1, tokens `--ts-cmp-wash-*` in valores.md + asset (today's values); code: Services.Ui; Editor: 1.2.2 row «Wash» ▶ Marks demo; data/settings: n/a |
| 2 | Card uses it: OpenSectionView keeps divider + eyebrow and passes family, amount, start, depth; SectionStyleRule keeps only the card's pick (nearest level wins, ByGroup starts, divider). Both leave the baseline; `CardTokenColours` calls for colour go. | exists: Card/Runtime/Sheet/Screen/OpenSectionView.cs, Rules/Navigation/SectionStyleRule.cs | navigation: n/a (no page) |
| 3 | Demo row + option sheet: Marks page «Wash» (5 starts × 3 tones, alpha 0.22/0.26 options as a Study row like f24) | exists: ComponentGalleryMarks.cs, ComponentGalleryStudy.cs | |
| 4 | Card style files out of the baselines (see Q1 for the size): delete dead blocks; §8 colours → kit (TsText tones, TsSurface card/bar, TsFade, TsVeil scrim, TsChip filter for the time chip, TsListRow for card-compact, TsPanel for the pager cue); rename/replace the 4 kit-name copies; fix kit_lint's `@import` false hit. | exists: the 6 .uss + their views | |
| 5 | Reds: 4 scenes cleaned of the Guides.uss + `tokens:` entries (re-save via MCP, Unity idle); the 3 stale test asserts; EditorIndex.json:1775 drops `CardTokens.uss`; comments SizeComparison.uss:2 (fix: CardMenuOverlay.cs:50 stays, file not ours → kept line) | exists | |
| 6 | PathFor: `rounds/<id>` goes to the repo only while `proj_guides/rounds/<id>.md` exists, else to `TileStories/TestEvidence/rounds/<id>` (git-ignored); TestEvidenceTests gets an open + a closed case | exists: TestKit/PlayMode/TestEvidence.cs | |
| 7 | «today»: TsTimeline `Fit` option (events share the rail, min-width 0) chosen by QuickFacts for ≤ 3 dots; proof: last word's box inside the rail at 390 | exists: Ui/Components/Timeline/TsTimeline.cs (kit owner) | |
| 8 | Media sweep: MediaService keeps the wall's records; `UseRecords(null)` gives them back; EditMode test + Sweep_Media ×10 | exists: Media/…/MediaService.cs (Paths: see Q2) | navigation: acceptance #2 |
| 9 | Prints: card sections at Full beside dc-02/13/14, 4 looks, before/after on the same state → `card_wash.jpg`; TsWash sheet | exists: CardBodyPrintsSceneTests.Prints_CardBlocks | |

Tests (own only): ThemePipelineTests, LivingRoomSceneWiringTests, PoiCardSectionsSceneTests, LivingRoomBlocksTests, FamilyIconAndWordsTests, TestEvidenceTests, GlobalSkinGuardTests, EditorIndexTests, PoiCardNavBarSceneTests, V8SweepPrintsTests.Sweep_Media ×10, SectionStyleRule tests (moved to WashRule tests), CardBodyPrintsSceneTests.

## 2. Questions (recommendation taken unless answered)
- **Q1 size of S4 (the big one).** Clearing §8 + §9 for all 6 files is ~2-3 rounds: PoiCard.uss (block frame rim/elevation) and Media.uss (hero words on picture) need new kit options, and ~18 layout-only blocks stay §9 domain blocks whatever we do. **A** all in this round (L, ~2 days). **B (rec.)** this round: TsWash + all follow-ups + dead blocks + §8/§9 out for Navigation.uss, Visit.uss, CardParts.uss, Components.uss, SectionStyleRule, OpenSectionView; layout-only blocks allowed by name («New UI class allowed:» line, no look in them); PoiCard.uss + Media.uss → `Baseline: kept` naming a new round **U-CL-CARD-3-D3** (kit: TsSurface frame rim + elevation, TsText on-picture tone, drop cap, section shadow). **C** follow-ups + TsWash only, all 6 files kept.
- **Q2 Paths:** add `Framework/Media/Runtime/**/MediaService.cs` + Media tests (S8), `Framework/Card/Tests/*` (S5 asserts), `Framework/Apps/Panorama/Dev/PanoramaDevScene.unity` (S5), `Services/LookKit/*` (painters stay, maybe a header line), `tools/kit_lint.py` (`@import`). Rec. yes.
- **Q3 ThemePipeline:** the full view stays on paper (`--ts-sheet-open`, kit form); test fixed, not the theme. Rec. yes.
- **Q4** the 4 other reds left by R8 (ThemeParity, GlassRoleGuard, OneGlassCensus, PoiCardLiveUpdate): are they the developer-pending «Sheet glass opaque everywhere» question? Rec.: diagnose in this round; fix if it is the R8 glass change (kit owner), else one report line each.
- **Q5** TsWash level: L1 surfaces (1.2.2), beside `SurfaceTone.Wash`. Rec. L1 (it is a tinted ground, not a line or light).
- Kept: `CardMenuOverlay.cs`, `TimelineBlockView.cs` untouched → `Baseline: kept … -- uncommitted changes from another round`.
