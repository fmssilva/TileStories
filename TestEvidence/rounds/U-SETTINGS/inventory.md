# U-SETTINGS · inventory: every visitor choice today (acceptance 1)

Base 9d91bff, read only. Paths under `TileStories/Assets/Framework/`. Found by: every caller of `DeviceStateStore.Current/App` (15 runtime
files), every `SaveSliceDecl` registration (`AppSaveSlices.Build`: Services, Card, Find, Guide, AppShell), `PlayerPrefs` (0 runtime calls;
only comments), the visitor fields of `VisitorProfile`, Media's session state (`MediaState`, the item pieces), Guide's `VisitorVoice`,
Card's `container.reduce_motion`, and `settings_ontology.md` §1-9 for the choices with no Unity key.

## 0. The ground that exists (reuse, do not rebuild)
| owner | file | what it already gives |
|---|---|---|
| one device store | `Services/Runtime/Saves/DeviceStateStore.cs` | `Current` (the app's `SliceFileStore`, a test's own); every reader asks here |
| save slices | `Services/Runtime/Rules/Saves/SaveSliceRegistry.cs` | one slice per file, every key declared by exactly one slice (boot error otherwise), `Undeclared(keys)`, `Forget()` plan, per-slice version + migration steps (`SliceFileStore.Step`) |
| New visitor | `Services/Runtime/Saves/VisitorReset.cs` | clears every `Clear` slice (keeps packs, study), new anonymous id, `Done` event. **No view yet** (ontology §7) |
| the profile | `Services/Runtime/Profile/ProfileService.cs` + `Records/VisitorProfile.cs` + `Rules/Profile/ProfileRule.cs` | 7 typed fields + asked + interests under `ts.profile.<field>`, defaults from App 1.1 / the wall's theme, resolved once per change, `Changed`, Adaptive Off, `profile change` study event, old-key fallback (`style` → `theme`) = the migration idiom |
| slice composition | `AppShell/Runtime/AppSaveSlices.cs` | the one place naming each domain's `Register(SaveSliceRegistry)` |
| key test | `AppShell/Tests/EditMode/AppSaveSlicesTests.cs` `EveryKeyTheAppSaves_IsDeclaredByItsOwnersSlice_AndAPlantedOneByNone` | a hand list of keys (not a scan of writers) |

## 1. Choices with a Unity store today
| # | choice (ontology §) | store key | slice (owner) | writer | readers | gap |
|---|---|---|---|---|---|---|
| 1 | Style / Theme (§1) | `ts.profile.theme` (old `ts.profile.style` read) | profile (Services) | `ProfileService.Set` ← `AppLaunchHost` (Choose), Editor `PoiEditor/Editor/Scope/ScopeBar.cs` | `ProfileService.Resolved` → `AppProfileHost` → theme | none; the model the registry generalises |
| 2 | Light or dark (§1) | `ts.profile.mode` | profile | `AppShellActions` (mode action), `AppLaunchHost`, ScopeBar | `ProfileRule.Resolve` | — |
| 3 | Text size (§1) | `ts.profile.text` | profile | `AppShellActions` (text_size), `AppLaunchHost` | `TextStepRule` via Resolved | — |
| 4 | Language (§1) | `ts.profile.lang` | profile | `AppShellActions` (language), `AppLaunchHost` | `LanguageRule.Resolve` → `ProfileService.Language` | — |
| 5 | How I talk / audience (§2) | `ts.profile.audience` | profile | `AppLaunchHost` (Who's exploring), ScopeBar | Resolved options, cells | owner is Guide in the ontology, stored in Services' profile: keep (it is a scope option) |
| 6 | How long / Depth (§2) | `ts.profile.length` | profile | `AppLaunchHost`, ScopeBar | Resolved options | same |
| 7 | Reduce motion (§4) | `ts.profile.motion` (`phone`\|`reduced`) | profile | none outside tests (no Settings page) | `AppProfileHost.cs:154` → `ThemeController.SetMotion`; then **4 read paths**: `MotionRule.Of`/`TsParts.MotionOf`; `ThemeController.Motion` direct in 20 runtime files; caller-set `ReduceMotion` props (TsNavBar, TsTimeline, TsVoiceWave, TsLight, TsAvatarButton, TsOpenRow); Card's wall switch (row 14) | U-KIT-SCAN F3, F12, F16 |
| 8 | What you like / interests (§2) | `ts.profile.interests` (csv) | profile | `AppLaunchHost` | Resolved | ontology: no writer outside the entry |
| 9 | Who's exploring answered | `ts.profile.asked` | profile | `ProfileService.SetAsked` | launch | memory, not a choice (stays in profile) |
| 10 | Sounds (§4) | `visitor.sounds` (`off` = off) | prefs (Services) | `UiCueService.SoundsOn` setter (no caller: no Settings page) | `UiCueService.Play` | second store beside the profile (F16) |
| 11 | Vibration (§4) | `visitor.vibration` | prefs | `UiCueService.VibrationOn` setter (no caller) | `UiCueService.Play` | same |
| 12 | Choose the guide / mascot (§2, later) | `ts.guide.mascot` | guide (Guide) | none at runtime (read only) | `Guide/Runtime/Mascot/MascotProfile.cs:73` | a choice inside a memory slice |
| 13 | List ‖ Map of results (§6) | `TileStories.last_result_view` | find (Find) | `Find/Runtime/Screen/Search/ViewModeControl.cs:69` (when the author's `remember_last_view`) | the same file :52 | a remembered choice in Find's own key style |
| 14 | Card Reduce Motion (author, not visitor) | `card.json` `container.reduce_motion` | Card data | Editor `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:155` | `Card/Runtime/Blocks/CardContextBuilder.cs:38` → `PoiCardHost.cs:269,382` → NavBar, ElementMotion, `AppShell/Runtime/AppMediaHost.cs:391` (Media gallery) | a 2nd motion source; F12 (developer's decision: retire it) |

## 2. Choices held only in the session (lost at close)
| # | choice (ontology §5, _media.md) | where today | should be |
|---|---|---|---|
| 15 | Gallery columns (pinch) | `Media/Runtime/Service/MediaState.cs:14-15` `Columns`, `ColumnsPinned`; written `Media/Runtime/Page/MediaGalleryPage.cs:317` | remembered (round goal); default = 1.2.9 › Columns `D.app.media.gallery.columns` |
| 16 | Captions on/off (one for video, audio, guide; SE-19) | `Media/Runtime/Page/Pieces/VideoPiece.cs:20` `CaptionsOn`, start from the author's `item.captions` | remembered, one key for all three |
| 17 | Speed 1x of video and audio (SE-26 «for all») | `Media/Runtime/Page/ItemPlayback.cs:61,99` (on the player) | remembered |
| 18 | Then and now: Slide ‖ Fade (MD-230) | `Media/Runtime/Page/MediaItemPage.cs:546` | remembered |
| 19 | Turn with the phone (360 gyro) | `Media/Runtime/Page/Pieces/PanoramaPiece.cs:33` `GyroOn` | remembered |
| 20 | Plan in 360° (MD-655) | not built (B2) | remembered |
| 21 | On the wall ‖ On screen (MD-670) | not saved (`place.last`) | remembered |
| 22 | Guide voice, speed (§2) | `Guide/Runtime/Records/VoiceRecords.cs:47` `VisitorVoice` (filled by no saved key) | remembered |

## 3. Choices with no Unity key (ontology «falta»; declared in v1, reader = the domain's later round)
Sound of the place (§4, Editor 1.3.3 row `D.app.settings.ambience` exists, no visitor key) · guide Tips, Music + volume, Games on the tour,
Quiz along, Suggestions, Mascot on/off (§2) · the wall's 5: Names, Arrows, Life, Mini-map, Wall photo (§3; 1.3.3 rows name the Lab keys
`P.prefs.*`, no Unity key, no reader) · Maps app (§6).

## 4. Saved state that is NOT a choice (stays where it is; ontology §9; the guard allows it)
| state | key | slice (owner) | file |
|---|---|---|---|
| card answers, seen, viewed | `ts.card.<wall>.…` | card (Card) | `Card/Runtime/State/CardLocalState.cs` |
| recent searches | `TileStories.recent_searches` | find (Find) | `Find/Runtime/Query/RecentSearchesManager.cs` |
| tour place per place | `ts.guide.tour_place.<id>` | guide (Guide) | `Guide/Runtime/Tour/GuideTourHost.cs:232` |
| drag-home hint seen | `ts.guide.drag_home_shown` | guide | `Guide/Runtime/Mascot/Screen/AzuOnCardView.cs:41` |
| visits, first pages | `ts.guidance.*` | guidance (Guide) | `AppShell/Runtime/Onboarding/AppLaunchHost.cs:358,393` |
| My list | `P.favourites` | routes (declared by AppShell until Routes lands) | `AppShell/Runtime/AppShellActions.cs:16,48` |
| consent, anonymous id, session | `ts.consent.*` | consent (Services) | `AppShell/Runtime/AppStudy.cs` |
| study adaptation, condition | `ts.study.*` (kept) | study | same |
| packs | `ts.packs.*` (kept) | packs | `Services/Runtime/Packs/PackService.cs` |
| media resume position (MD-662) | `ts.media.resume.<id>` planned | none yet: a new `media` slice (Media) | B2 |
| page memory (scroll, sections, point, time) | — | never saved: the router's page state (NB-60..84) | `MediaState`, `RouterRule` |

## 5. Facts found on the way (for the plan's questions)
- `_media.md` §7 says «1.2.12 › Item page › Ask to continue»: node 1.2.12 does not exist (`ctx.py --level L2 ed:1.2.12` → no such node); the Media kit is 1.2.9.
- `ThemeController.Motion` is read directly in 20 runtime files today (U-KIT-SCAN counted 18 at c01026e).
- `tools/ctx_levels.py:35` already looks for `Framework/**/SettingsRegistry*.cs`: when that file exists, ctx switches the L0/L1 settings lines from the ontology to the registry (the reader of keys still has to be written).
- `AppSaveSlicesTests` lists keys by hand; nothing scans the writers, so a new `DeviceStateStore.Current.Set("x.y", …)` in a domain is caught only if its key falls outside every slice prefix.
