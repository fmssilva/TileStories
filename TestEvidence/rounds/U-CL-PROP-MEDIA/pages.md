# Media pages: kit used, local looks removed, the call (U-CL-PROP-MEDIA, 21 Dec)

Every Media page is built from App tab kit parts over the one glass (PL .70 · PD .88 · PlL .60 · PlD .88, blur 0). The Media sheets (`MediaPage.uss`, `MediaGallery.uss`) and C# hold layout only: G-E (Media) in `KitUseGuardTests.TheMediaPages_HoldNoColourAlphaOrEdgeOfTheirOwn` is green, and a planted colour, ink, alpha or edge turns it red. kit_lint §8 shows 0 Media lines. Prints: `TileStories/TestEvidence/U-CL-PROP-MEDIA/final/`. Contact sheet: `pages_all.jpg`.

The call: **kit** (the kit as it is) · **kit change** (fixed at the App tab owner) · **new kit piece** · **not built**.

| § | page | print | kit parts the page uses | local looks removed (this round) | call and why |
|---|---|---|---|---|---|
| 1 | Gallery in the card | s01_gallery | TsTopBar, TsPanel, TsSegmented, TsField, TsMediaGrid, TsMediaTile, TsItemBar | the gallery's own filter panel → TsFilterPanel; tile label colours | **kit change**: chosen segment raised n2 on the opaque glass (Premium; chosen = full colour); a sunk inside a surface shows the glass under it (no second glass) |
| 2 | Filters panel | s02_filters | TsFilterPanel, SubRowView, TsSegmented, TsChip | GalleryFilterBar's own panel, chip faces | **kit**: TsFilterPanel is the level-4 composite |
| 3 | Timeline | s03_timeline | TsPeriodHead, TsMediaGrid, TsSegmented | period line colours | **kit**: same grid, period separators, scroll to period on by default |
| 4 | Gallery, wall in view | s04_dock | TsSheet, TsGrabber, TsMediaGrid | dock face | **kit** |
| 5 | Gallery, low panel | s05_dock_low | TsMediaGrid, TsSheet | — | **kit** |
| 6 | Item page: base | s06_item | TsTopBar, TsMediaFrame, TsCommandRows (Fill), TsPanel, TsItemBar, TsText | `.md-model--solid`, the letterbox faces, the caption ink, the info icon colour, «strong» words | **kit change**: TsCommandRows.Fill (row 1's sunk well spans the panel, also for one control); panel eyebrow › title › body (HeadlineRule: the caption's first sentence, else the name) |
| 7 | Video | s07_video | TsTransport, TsCommandRows, TsMediaFrame letterbox, TsBadge | md-video letterbox bg, the caption ink | **kit change**: TsMediaFrame letterbox classes; heading = the chapter's name under «Chapter n of N» |
| 8 | Audio | s08_audio | TsTransport, TsReadAlong lines (TsText Quiet), TsVoiceWave accent | md-audio letterbox bg, `.md-audio--effect`, wave colour, line ink-2/lit colours | **kit change**: TsText.Quiet/Lead, TsVoiceWave.AccentClass, soft letterbox |
| 9 | 3D | s09_3d | TsPointMarker, TsDemoHand, TsMediaFrame stage | `.md-model--solid` bg | **kit change**: `ts-media-stage--solid` (the listed opaque-glass use) |
| 10 | 360° | s10_360 | TsPointMarker, TsIconButton | — | **kit** (group eyebrow › name heading kept) |
| 11 | Then and now | s11_then_now | TsCompare, TsSegmented, TsCommandRows | — | **kit**: heading = caption headline |
| 12 | Animation | s12_animation | TsAnimatedIcon, TsListRow | — | **kit** |
| 13 | Photo, points and links | s13_points | TsPointMarker, TsShowFrame, TsOpenRow, TsPictureLink | — | **kit change**: TsScroll fade (a tall child was blanked by its top edge) |
| 14 | Item on the wall | — (wall view s15/s16) | TsCommandRows, TsPanel, TsItemBar | — | **not built** as its own page («On the wall» button; a round after the kit pass) |
| 15 | Full screen and see-through | s15_full | TsCommandRows, TsSlider | full-page plate bg (now clear by layout) | **kit** |
| 16 | Lay on the wall | s16_lay | CelebrateEffect, TsDialog | — | **kit change**: celebrate chip centred at its stage's foot |
| 17 | Next piece / wall lost | s17_lost | EdgeIndicatorView, TsNotice | — | **kit** |
| 18 | Animate page | — | TsListRow, TsSegmented, TsAnimatedIcon | — | **not built** (backlog) |
| 19 | Animation playing on the wall | — | TsTransport, TsReadAlong, TsListRow | — | **not built** as a page (the wall player comes with §14) |
| 20 | Text with a link to the wall | s20_link | TsPictureLink, TsReadAlong | — | **kit** |
| 21 | Guide showing a piece | s21_guide | TsMini, TsShowFrame | — | **kit** (the Guide mini has no «<»: Guide round) |
| 22 | Leave with media playing | s22_mini | TsMini, TsTransport | float frame bg | **kit change**: the floating video wears the letterbox |
| 23 | Not there yet | s23_soon | TsEmptyState, TsIllustration, TsBadge, TsItemBar | — | **kit**: the set's list stays, item bar «N of 12» under Coming soon (MediaService keeps the list on a missing level) |
| 24 | First-time help | — (gestures, not a page print) | TsDemoHand, TsCountdownPill | — | **kit** (no print this round) |
| 25 | Entries to Media | s25_entries | TsMediaGrid, TsDemoHand | — | **kit**; the card around it is Card's (`poi-card__stack` old `--ts-glass-sheet`: Card round) |
| 26 | Whole wall | — | TsSlider, TsSegmented, TsPointMarker | — | **not built** as a page (wall round) |

Composition (largest kit composite, one TsTopBar, taps in kit controls, buttons on the glass): `composition.md`, 0 new findings. The known findings are listed per domain with an owner and a proposal for the next rounds.
