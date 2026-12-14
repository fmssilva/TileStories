# U-FX6 · reds from T-FULL (14 Dec, run on 53e4b2c; 80.6 min)
Raw XML: scratchpad `pm.xml`, `em.xml`, reruns `pm_rerun*.xml`, `em_rerun.xml` (Architect's scratchpad; re-run alone to reproduce).
Verdict key: S = stale test vs a decision (update the test to the decision, quote the ID) · R = real break (fix the code) · ? = undetermined (print or measure first, then S or R; if neither is clear, stop and ask).

## PlayMode (36 still red alone)
| Red | Seen | Likely cause | V |
|---|---|---|---|
| CardGalleryTests.EveryHeaderEntry · 6 `*_nosubtitle_full` | compact shows a subtitle | HeroLineRule fills the category (8fae468, DC-310..315) | S |
| same · 5 `*_long_half` | ✕ ink is dark, not white mark | LY2-38 strip / bar over-hero (ded492f or ff7cb7e, DC-318) | ? print vs mockup |
| CardTrackGalleryTests · 10 entries | slice 8 not 32; all-fit shows 48 not 0 | strip/cell measure (9438b0e U-DC24 / 4e2188d U-FX2 DC-327 / f5e934f) | ? |
| PoiCardLiveUpdateTests.PeekNextCard | slice 8 not 32 | same family | ? |
| PoiCardLanguageSceneTests ×6 · PoiCardLiveUpdateTests.TheCardSettings | ✕ tooltip «Back to Home» | NB-71/93 (3492475) | S |
| PoiCardPagesSceneTests.AShortSwipe | 5 sections, not 8 | U-DC7 sections (1c8e73b) | S |
| PoiCardShowAfterReadingSceneTests.Pages_OneShortPage | no Listen section | Listen joined Média (U-DC7) | S |
| PoiCardStorySceneTests.ThePaintingsStoryPreview | hero 342 not 390 | inset vs full_bleed (9438b0e, 2507d82) | ? data vs template (see BlockTemplates) |
| SearchSettingsFieldTests.Voice_TheMicSearchesWhatItHears | mic shows when off | `SearchUIHost.VoiceElsewhere` (8fae468) | ? |
| ThemePipelineTests.TheCardsRoots_DeclareOnly… | glass white, not --ts-glass-ground | U-DC7 or U-DC24 | ? |
| WallPanelSceneTests.TheBand_HoldsThePanel… | zoom column under None + pill | — | ? |
| WallTimeEngineSceneTests.TheSweep_MovesTheClock… | 2 beats, not 1 | eras (fea7f31) | S (check TI decision) |

## EditMode (28 still red alone)
| Red | Seen | Likely cause | V |
|---|---|---|---|
| FieldVisibilityRuleTests.Header_EachLook | extra `scroll_depth` | e2043c5 U-DC22b | S |
| DetailCardEditorTabTests.EveryCardSettingsField | no edit for `dock` | c6a4bc7 U-MD3b | S (or missing row) |
| DefaultsPinnedTests.EveryDataRecordsInitializers | AppComponentPicks new fields | a6d7ec5 U-MD2b | R: pin update or migration step |
| LivePlayModeConfigTests.ThePushList | 22 appliers | media applier | S |
| UnpromptedRowsTests | index 13, code 14 | — | R: index row |
| DomainCategoryGuardTests | 6 fixtures without [Category] | Media fixtures | R |
| StaticStateGuardTests | 5 statics without reset (AnimationOverlay.Painter, FloatingVideo.Current, MainScreenHost.PageOver, MediaPageMount.Current, SearchUIHost.VoiceElsewhere) | 2f44b20, 94886b8, 8fae468 | R |
| WordImportRunTests.EachFile | 16 word files | Media words | S |
| ThemeContrastTests.Balloons_NeverColours… | --ts-accent on words: .md-soon__tile, .md-audio__wave, .card-icon__kit, .ts-pointmarker__arrow | | R: --ts-accent-text |
| MediaPointsRowTests ×4 · MediaRecordRowsTests.UntouchedRecord | assume 0/1 LivingRoom records; now 6 | 2f44b20 | S (pick the record by id) |
| BlockTemplatesTests.TheBuiltInMagazine · StoryEditorTabTests.LookMotionTap | full_bleed vs inset; template and shipped painting.json disagree | U-DC24, 2507d82 | ? one answer from the decision, then both agree |
| POIEditorVisualHierarchyTests ×2 | 7 foldouts | Marker Config (8eb4f8e?) | S |
| LivePlayModeCardTests.TheRealWindow… | «Back to Home» not «Dismiss» | NB-71 | S |
| LivePlayModeNavigationBarTests ×2 | pill None; `.Max()` empty | — | ? |
| POIEditorColorGroupRenderTests ×4 | TargetParameterCountException | reflection vs changed method | ? |
| VoicePackImporterTests.AnImport_Leaves · PanoramaDeviceBuildTests.NoDeviceBuild · PanoramaWallDataTests.TheData_Validates | Addressables / untracked Panorama content; `m_castelo_de_sao_jorge_7.json` not normalised | another lane (PW1, untracked LFS content) | OUT: do not touch `Apps/Panorama/Content|Editor`; list only |

## Flakes
76 PlayMode reds passed alone (61 in 07:00-07:10Z, real taps registering nothing; CardGalleryTests 33, CardStoryMediaGallery 11, CardVideoGallery 9…). Probably interference. After the fixes: rerun the PlayMode half with no other lane active.
