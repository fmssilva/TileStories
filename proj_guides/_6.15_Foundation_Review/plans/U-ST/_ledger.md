# U-ST ledger · Settings lead (live; re-read after a compaction)
Law: `design_review/decisions/settings-explore-you.md` (SE-01..46; next free SE-47). ST1 + ST1b accepted (SE-01..36). ST1c (SE-37..46) is on the go-plans as the recommendation, but three answers are still **pending dev**:
- (a) 1× on the wall item, SE-38;
- (b) «Most used», 4 cards, SE-40;
- (c) page shape A, SE-39.

Every part that hangs on them is marked **«pending dev (a|b|c)»**. If the answer differs, the block drops or swaps that part; nothing else moves.

Study pages: `_4.2_TileStories_Lab/design_review/st1_settings.html`. It holds `#st1c`, then `#st1b`, then ST1. Prints are in `design_review/st1s/`. The lead never writes Unity code. The Architect approves, launches and reports, and applies the index changes at the go.

## Blocks and order (proposed; one Unity owner at a time)
Runs **after the Média queue**: U-MD12c → U-MD4b p1b/p2 → U-MD5b → U-MD9b p1/p2 → U-MD6c. It also runs after **U-AT2**, because the guards must be in before the new parts are built. U-FX7 is independent.

| # | Block | Kind | Status | Gate / next | Model |
|---|---|---|---|---|---|
| 1 | U-ST1 · choices + settings rows · engine (Services) | engine, EditMode | go-plan ready `U-ST1_go.md` | after U-AT2 | Sonnet |
| 2 | U-ST2 · App tab: Open Row expand + Settings button + panel | skin (parts) | go-plan ready `U-ST2_go.md` | after U-ST1; never with U-MD9b/U-MD6c (card and item buttons) | Opus |
| 3 | U-ST3 · Home ⚙ = Wall settings + the one-time line | skin (AR screen) | go-plan ready `U-ST3_go.md` | after U-ST2 | Opus |
| 4 | U-ST4 · the Settings page: areas, rows, search, mic | skin (AppShell) | go-plan ready `U-ST4_go.md` | after U-ST3 | Opus |
| 5 | U-ST5 · Setting preview + Most used + choose the guide | skin (part + page) | go-plan ready `U-ST5_go.md`; Most used **pending dev (b)** | after U-ST4 | Opus |
| 6 | U-ST6 · CC and 1× saved for every item (Média client) | cross-domain (Média) | go-plan ready `U-ST6_go.md`; the wall row **pending dev (a)** | after U-ST1 **and** U-MD6c; the Média lead co-signs | Opus |
| 7 | U-ST7 · You (Tu) | skin (AppShell) | go-plan ready `U-ST7_go.md` | after U-ST4 | Sonnet |

U-ST6 can run as soon as U-ST1 and U-MD6c are in, before U-ST2..5. It brings the first visible win: CC and 1× remembered.

## What exists (checked 14 Dec; paths under `TileStories/Assets/Framework/`)
- **Profile:** `Services/Runtime/Records/VisitorProfile.cs:19`.
  - Fields: theme, mode, lang, audience, length, text, motion, asked, interests.
  - **No** `include` (DC-344) field.
  - `Services/Runtime/Profile/ProfileService.cs:19`: `Set(field, value, source)`, `Changed`, keys `ts.profile.*`, sources Study/Settings/Bar; `AppProfile.Service`.
- **Saves:** `Saves/SliceFileStore.cs:17` and `Rules/Saves/SaveSliceRegistry.cs:62`. Slices are registered in `ServicesRegistrations.cs:15-20` and composed by `AppShell/Runtime/AppSaveSlices.cs:11`:
  - profile, prefs (`visitor.sounds`, `visitor.vibration`), consent: Clear;
  - packs, study: Keep.
- **Reset:** `Saves/VisitorReset.cs:13` `NewVisitor`, called from `AppShell/Runtime/AppStudy.cs:47`.
- **Remembered choices (MD-651):** **nada encontrado** (searched `ViewChoice|ChoiceRegistry|PrefsService|visitor.view`). The pieces live apart:
  - `ViewModeControl` (`TileStories.last_result_view`);
  - `MediaState.ColumnsPinned` (session);
  - `PagePlaceRule` place.last (page state).
  - MD-651..654 point to «U-MD (escolhas)», which is **not on the Média ledger**. U-ST1 builds the registry (its owner by MD-651 is the Services prefs slice).
- **Settings areas:** the `SectionRegistry` + `SectionRule` pair (`Services/Runtime/Ui/Screens/ScreenRegistries.cs:157`, host `"settings"`) already registers Downloads (`ServicesUiRegistrations.cs:17`).
  - `AppShellSettings.SettingsScreenSettings` (`AppShell/Runtime/Data/AppShellSettings.cs:68-81`) lists the areas visit, look, wall, sound, downloads, guide, help, plus bools.
  - Rows inside an area: **nada encontrado**.
- **Views:**
  - `SettingsView`, `YouView`, the settings button/panel, `PageSettingsSheet`: **nada encontrado**.
  - The «settings» overlay is registered (`AppShellRegistrations.cs:68`) and opens an **empty** page (`AppScreensHost.cs:277`).
  - The ⚙ = `MainScreenSettings.top` «settings» (`AppShellSettings.cs:111`) → `AppShellActions.Settings` (`:31`).
  - `DownloadsView` exists (`Services/Runtime/Ui/Packs/DownloadsView.cs:14`), not mounted.
  - `ChooseView` exists.
- **Words:** `AppShell/Runtime/Words/AppShell.words.json` holds `settings_*` (areas, rows, help, new visitor, session) and `you_*`.
- **App-tab parts (Services/Runtime/Ui/Components):**
  - `TsSegmented`, `TsSwitch`, `TsSlider`, `TsChip(+Row)`, `TsButton` (kinds incl. tonal, sizes s/m/l, icon), `TsIconButton`, `TsListRow`;
  - `TsSheet`, `TsPanel`, `TsPanelBar`, `TsDialog`, `PageTopBar`;
  - `TsNotice` (toast), `TsChoice`, `TsMediaFrame`, `TsAvatarButton`.
  - **`TsOpenRow`: nada encontrado.** AT-48 moves it from `Card/Runtime/Elements/OpenRowView.cs:14`, which has no expand kind.
- **Effects:** `EffectRoles.EnterPanel` → preset «grow» (`Services/Runtime/Rules/Effects/EffectLibraryDefaults.cs:66,153`). Reduce Motion comes from `IDeviceAppearance.ReduceMotion` + profile `motion`.
- **Colours:** `--ts-family-*` live in `Theme.default.asset:1687+`. Tint class `NavTint` lives in `Card/Runtime/Navigation/Screen/NavItems.cs:162` (Card: a second client means it moves up to the App tab, ED-15).
- **Search + mic:** `Find/Runtime/Screen/Search/SearchOverlayView.cs` (`Field.AddTool("mic")`, `MicPressed`) + `VoiceSearchController`, wired in `SearchUIHost.cs:181`.
- **Mascot:** `Guide/Runtime/Mascot/MascotProfile.cs:35`.
  - The stock holds **one** mascot («explorer»).
  - `visitorMayChange` defaults to **true**; the pick is saved under `ts.guide.mascot`.
  - 7.1.1 Character row: not built.
- **Média item:** `Media/Runtime/Rules/KindCommandsRule.cs:14` (speed, ±10, play, captions/words; «the world's rows leave 1× out, MD-230») and `Media/Runtime/Page/MediaItemPage.cs` (`:313` speed, `:320` captions, `:280/:329` read the kit `item.captions` / `item.speeds`).
  - **Not saved for the visitor.**
  - World-mode command code: **nada encontrado** in `Media/Runtime/Page` (U-MD10's).
- **Guide:**
  - The DC-343 «Your guide» sheet in the guide panel: **nada encontrado**.
  - `GuideOptionsSheet` is the tour's options, not this.
  - `IncludeChoicesRule` (DC-361): nada encontrado.

## Cross-domain touches (flagged on each go-plan)
- **Média:** U-ST6 (CC/1× read and write through the choices registry; one-time line; MD-230 wall row **pending dev (a)**, and the world row's code is U-MD10's). Co-signed by the Média lead.
- **Guide:**
  - The Guide settings rows (DC-343 rows + DC-361) are registered **by the Guide domain** in a small Guide file (U-ST4 writes it with the Guide lead's OK, or it waits for a Guide block).
  - The guide panel's ⚙ (DC-343, SE-27) swaps the panel content: Guide domain block, not U-ST.
  - Choose the guide (SE-43) needs more than one mascot in the stock. The wall switch default is Off by SE-43, but On in code (question).
- **Wall / AR screen:** Names · Arrows · Life on the tiles · mini-map · the wall's photo are Lab-only today (`P.prefs.*`). U-ST1 declares the keys `visitor.wall.*`. Each reader (labels, pointers, life, minimap, AR-21 photo) is the Wall/AR domain's; until it reads, the switch saves and the panel says nothing more.
- **Find:** the mic is reused read-only (`VoiceSearchController`); no Find code changes.
- **Card:** `OpenRowView` → client of `TsOpenRow` (U-ST2; card prints identical); `NavTint` → App tab (U-ST4).

## Decisions by block (IDs; full text in the decisions files)
- **U-ST1:** SE-10, SE-16, SE-19 (captions one key), SE-21 (ceilings as data), SE-23, SE-31 (rule), SE-36, SE-46 (data), MD-651..654 (registry; Média keys declared by U-ST6), DC-344 (`include[]`, ⚠ dev OK), SE-34 (no rows for the drops), SE-45 (`mode` auto).
- **U-ST2:** AT-45 (chevron), AT-48, SE-11 → SE-28, SE-29, SE-37, DC-342 (ceiling), AT-54 (44 pt).
- **U-ST3:** SE-12, SE-26 (one-time line), SE-27, SE-28, SE-29, SE-37, AR-21 (photo stays in Settings).
- **U-ST4:**
  - SE-15 → SE-30;
  - SE-16..19;
  - SE-24/25 (index + «Normal»);
  - SE-31;
  - SE-33/DC-361;
  - SE-39 **pending dev (c)**;
  - SE-41;
  - SE-44 (no Later group);
  - MD-653 (How you like to view, read only);
  - SU-01 (foot);
  - SE-03/04 (New visitor in place; Remembers).
- **U-ST5:** SE-40 **pending dev (b)**, SE-42, SE-43, SE-45, DC-73, DC-110.
- **U-ST6:** SE-26, SE-38 **pending dev (a)** for the wall row, MD-73, MD-230, MD-591, MD-652, MD-654.
- **U-ST7:** SE-05, SE-08, SE-20.

## Open (lead's recommendation in each go-plan)
- **Q1** Who builds the MD-651 registry? Rec.: U-ST1 (Services), with Média as a client in U-ST6.
- **Q2** DC-344 `include[]` needs the dev's OK. Rec.: build it in U-ST1 behind the decision; if refused, the row reads DC-361 sections and saves nothing.
- **Q3** Mascot «may change»: code default true vs SE-43 Off. Rec.: Off (SE-43), read from the wall's 7.1; U-ST5 only shows the picker when the stock has more than one mascot and the wall allows it.
- **Q4** SE-46 proposed a profile `mascot` field, but `ts.guide.mascot` already exists. Rec.: use the existing key (SE-46 corrected in U-ST5).
- **14 Dec (Guide lead, plans/U-GU 8957832):** the 7.1 row «Visitor may choose the guide» is built by **U-GU7b**; U-ST5 only reads it (step 4 gated on U-GU7b).
- **Q5** Order vs the Média queue: as the table above (U-ST6 right after U-MD6c).
