# U-ICONS-STUDY · one «feature → icon» list for the whole app (22 Dec)

Developer's ask (22 Dec): the same feature often shows with different icons; define a simple «feature → icon» list in the App tab, and force kit components, skeletons and client pages to use it instead of inventing local icons.
Read-only study, no Unity. Paths are under `TileStories/Assets/Framework/` unless they start with `proj_guides/` or `tools/`.

## 1. What exists today

| Piece | Where | What it does | Gap |
|---|---|---|---|
| Drawings | `Services/Runtime/Ui/Components/Icons/UiIcons.cs:9-128` | 119 line drawings keyed by **drawing name** (`"compass"`, `"lines"`, …) + 3 animated sets | Keys name the *drawing*, not the *feature*; any caller picks any drawing |
| Painter | `Icons/TsIcon.cs` (`Key`), `TsIconButton.Icon`, `TsButton.Icon`, `TsChip.Icon`, `TsNotice.Icon`, `TsListRow` icon, `TsBadge`, `TsStatusDot`, `TsTransfer`, `TsMediaTile.ShowTag/ShowChip` | All take a raw drawing name (string) | No feature id anywhere in the kit API |
| Card word map | `Card/Runtime/Sheet/Screen/CardIconKeys.cs:15-49` | 27 card **words** (`show_on_wall`, `picture`, `cube`, …) → drawing | The only feature-style table, but card-only; the rest of the app ignores it |
| Actions | `ActionDef(key, name, icon, word, …)` in `AppShellActions.cs:23-34`, `GuideActions.cs:30-35`, `CardActions.cs:24-34`, `CardShowActions.cs:23-25`, `FindActions.cs:12`, `OnTapRule.cs:147` | Each action carries its own drawing | Same feature registered with different drawings in different domains |
| Data defaults | `ItemRef(action, icon, word)` in `OnTapSettings.cs:19-29`, `AppShellSettings.cs:62,109,111` | Copy the action's icon into data | `ItemListRule.cs:35`: data icon wins over the action's, so a copy that drifts wins (e.g. card = `info` in data, `lines` in the action) |
| Editor | `PoiEditor/Editor/Kit/POIEditorToolWindow.ItemListField.cs:39` | `icon` is a **free text field** | Author can type any name or a typo; no list |
| Editor | `CardNavigationBar.cs:158` popup over card words; `SymbolTable.cs:334` «Line symbol» popup over all drawings (DC-317) | Picker lists | Lists drawings, not features |
| Demo | `Services/Dev/ComponentGallery/ComponentGalleryPages.cs:217-219` «Icons» section | Every drawing, no name, no meaning | No pair table; not in the 4 looks side by side |
| Guard | `TestKit/EditMode/Guards/KitUseGuardSpec.cs:35-39,89` (G-I) | Red on a second painter, lone glyph characters, icon pictures, and a **name that has no drawing** | Does not see «right drawing for this feature» |
| kit_lint | `tools/kit_lint.py` §1-§14 + `kit_lint.baseline` | Header: «Not mirrored: … G-I icon» | No icon section |
| Docs | `_app-tab.md` (§1-§16, no icon section), `kit.md`, `_kit_index.md` «## Icons» (TsIcon, TsAnimatedIcon rows only), `valores.md` (stroke tokens only) | | No pair table anywhere |
| Decisions | AR-05 settings = `gear`; AR-13 AR button = cube in camera corners (AR) vs cube over arrows (3D); CA-02 / WP-C5 on-the-wall icon clearer (→ `onWall`); DC-31 Games = star; DC-93 one Send icon «in the App tab (Icons)»; OT-97 eyebrow = the marker's category icon; AT-97/AT-177 one drawing per icon app-wide; PR-15 the Lab is the source of icons | `proj_guides/_4.2_TileStories_Lab/design_review/decisions/*.md` | DC-93 already asked for an App-tab icon list for one feature; never generalised |
| Lab drift | `lab_src/src/components/registry.js:110` `UI_ICONS` | `UiIcons.cs` says «generated from the Lab» | Already differs (e.g. `compare`, `search`); Lab-only tables (`WT_KIND_ICON`: gallery=`frame`, 360=`eye`) never ported |

Out of scope: wall **marker symbols** (`Wall/Runtime/Markers/World/IconLibrary.asset`, PNG sprites, `CategoryPalette.cs:16`) are a separate, data-owned set (categories, damage states); they stay theirs. Editor-only PNGs (`PoiEditor/Editor/Places/Icons/*.png`) too.

## 2. Inventory: literal icon names in runtime C#/UXML (non-test)

~245 lines name a drawing: Dev gallery 99, kit 48, Card 30, Media 24, Wall 23, AppShell 8, Guide 8, Services (non-kit) 3, Editor 2. So ~96 lines in domain (client) code pick a drawing by hand.

### 2a. One feature, several icons (the conflicts)

| # | Feature | Icons in use (file:line) | Recommended one |
|---|---|---|---|
| C1 | **3D model** | `ar` CardActions.cs:26, OnTapSettings.cs:25 · `model3d` MediaTileView.cs:94, CardIconKeys.cs:47 (`cube`) · `turn3d` MediaItemPage.cs:792 (thumb), MediaItemPanel.cs:229, ModelPiece.cs:88 | `model3d` (AR-13 keeps the camera corners for AR only); `turn3d` stays a *gesture hint* («drag to turn»), not the feature |
| C2 | **360 view** | `compass` MediaTileView.cs:96, CardActions.cs:27, OnTapSettings.cs:25 · `panorama` CardIconKeys.cs:47 · (Lab `eye`) | `panorama` (drawing exists, unused outside the card) |
| C3 | **Map** | `compass` FindActions.cs:12 (`main_bar_map`) · `map` TsTopBar.cs:70, PageView.cs:123, PoiCardSheetView.cs:95 | `map`; `compass` then means nothing (or «orientation» only) |
| C4 | **On the wall** (put the card/item on the wall) | `onWall` CardIconKeys.cs:45, ButtonStateRule.cs:99, MediaItemPage.cs:801, MediaItemPanel.cs:283 · `tablet` CardActions.cs:34 (`card_wall`) | `onWall` (CA-02, WP-C5); its partner **to the screen** = `toScreen` |
| C5 | **Open the card / the story / About** | `lines` CardActions.cs:33, CardShowActions.cs:23 · `info` OnTapSettings.cs:19,29 (overrides the action), BuiltInFamilies.cs:37 · `bookOpen` (`book`) family Stories · `tour` AppRouter.cs:115 (story page) | Split into 2 features: **About / the card** = `info`; **Story** = `bookOpen`. `lines` leaves both |
| C6 | **Guide / Azu** | `sparkles` GuideActions.cs:31-35, AppShellSettings.cs:109, OnTapSettings.cs:19, AvatarBadgeRule.cs:47 · `spark` TsBubble.cs:39, TsLight.cs:241, ComponentGalleryLevel4.cs:23 · `headphones` family Guides (`listen`) BuiltInFamilies.cs:46 | **Guide** = `sparkles` (Azu face where AR-10 applies); `spark` = the CTA light's star only (a kit mark, not a feature); family «Guides/Listen» = **Listen** = `headphones` |
| C7 | **Games** | `star` BuiltInFamilies.cs:48 (DC-31), AppRouter.cs:116 · `die` CardIconKeys.cs:46 (`play` word) | `star` (DC-31) for the Games feature; `die` free or dropped. Note `star` is also *rating/collect* (C-R1) |
| C8 | **Offline / network** | `cloud` NetworkNoticeView.cs:43,49, ArStatusRule.cs:120, DownloadsView.cs:37 · `offline` ComponentGalleryLevels.cs:162, ComponentGalleryLevel4.cs:128 | **Offline** = `offline` (cloud struck); **Network/cloud content** = `cloud` |
| C9 | **Downloads** | `download` TsTransfer.cs:15,27 · `cloud` DownloadsView.cs:37 | `download` |
| C10 | **Story order (sort)** | `order` GalleryFilterBar.cs:43, ComponentGalleryLevels.cs:147 · `sort` ComponentGalleryV12Page.cs:261 | `order`; `sort` drawing removed |
| C11 | **Path history** (navbar list) | `list` PathListView.cs:239 default · also Explore = `list` AppShellActions.cs:29, AppShellSettings.cs:109 | Explore = `list`; Path history = a new `history` drawing (clock + back arrow), added to the kit first |
| C12 | **Media** | `image` OnTapSettings.cs:20, OnTapRule.cs:147, family Media · `gallery` CardShowActions.cs:25 (show media), CardActions.cs:25 | **Media** = `image`; **Gallery** (the grid page/kind) = `gallery` |
| C13 | **Guide panel close / minimise** | `down` GuidePanelView.cs:101 (named `Close`), GuideOptionsSheet.cs:42 · `close` elsewhere | Keep both as 2 features: **Close** = `close`, **Minimise** = `down`; rename the field |
| C14 | **Stories family in demos** | `book` ComponentGalleryLevel4.cs:17 · `bookOpen` ComponentGalleryPages.cs:784 · Play demo `question` ComponentGalleryPages.cs:784 | Demo pages read the registry (they drift today) |

### 2b. One icon, several meanings

| # | Drawing | Meanings today (file:line) | Recommendation |
|---|---|---|---|
| R1 | `expand` | full screen (TsMediaTile.cs:110, VideoPanel.cs:102, PreviewBlockView.cs:90, CompactRowView.cs:63, MediaItemPage.cs:802 default) · zoom reset «Fit to 1x» ZoomControlView.uxml:7 · zoom corner «Zoom» :13 · zoom pill :12 · wall panel «Back to its place» WallPanelView.cs:182 | **Full screen** only; zoom reset / back to place get their own (`frame` or a new `fit`) |
| R2 | `lines` vs `list` (near-identical drawings) | `lines` = open card, show block, **text size** (AppShellActions.cs:27, AppShellSettings.cs:62), card «menu» word · `list` = Explore, path history, consent | `lines` = **Text size** only; Explore `list`; card menu → `more` or `list` |
| R3 | `compass` | Map (FindActions.cs:12) and 360 (MediaTileView.cs:96, CardActions.cs:27) and Explore demo rows | Free after C2/C3 |
| R4 | `ar` | AR status (AppShellActions.cs:34, ArStatusRule.cs:121, ArStatusPanelView.cs:48) and 3D (CardActions.cs:26) | **AR** only (AR-13) |
| R5 | `star` | Games, vote/rating (FeedbackBlockView.cs:155), collect stamp (CollectBlockView.cs:59), marker shape (MarkerView.cs:482) | Allowed shared: Games feature + «rating» mark (registry lists the pair as an accepted share) |
| R6 | `sparkles` | Guide, «soon» badge (TsBadge.cs:88), style choice (ChooseView.cs:56), suggestion chip (demo) | **Guide** only; «soon» → `clock`; style keeps `sparkle` (single) |
| R7 | `chat` | **Language** (AppShellActions.cs:25), card «chat» word (comments), Stories row (demo) | Language = new `language` drawing (globe/Aa) or `chat` stays Language and comments take `quote` — developer pick |
| R8 | `image` | Media, «use a photo of the wall» (ArStatusRule.cs:97,122), media kind fallback (GalleryFilterBar.cs:186) | Media + «picture» kind are the same idea, OK; «use a photo» → `camera` |
| R9 | `search` | search field (TsField.cs:24), **zoom** card word (CardIconKeys.cs:47), part row «go to part» (MediaItemPanel.cs:262) | Search only; zoom → `add`/a `zoom` drawing; part row → `chev` |
| R10 | `again` | replay animation (AnimationOverlay.cs:38) and find the wall again (ArStatusRule.cs:123) | Acceptable (both «do it again»); listed as share |
| R11 | `up` | back to chat (GuidePanelView.cs:104, GuideCardStrip.cs:38) and filter open (TsField.cs:191) | Kit mark (chevron), not a feature: allowed |

Marks that are fine as shared glyphs (not features): `check`, `close` (as ✕ inside a part), `chev`, `back`, `up`, `down`, `next`, `prev`, `add`, `minus`, `play`/`pause`/`stop` (transport pair), `arrow`, `navArrow`, `hand`, `lock`, `trash`, `mic`/`send` (DC-93).

## 3. Design across the 5 dimensions

### Recommended: A · one kit registry of features (`TsIcons`), feature ids everywhere, a guard

| Dimension | What |
|---|---|
| **Code** | `Services/Runtime/Ui/Components/Icons/TsIcons.cs` (kit-owned): `public const string Close = "close", Back = "back", OnTheWall = "on_the_wall", ToScreen = "to_screen", FullScreen = "full_screen", Guide = "guide", Media = "media", Gallery = "gallery", Model3D = "model_3d", View360 = "view_360", Map = "map", Explore = "explore", PathHistory = "path_history", Save = "save", Settings = "settings", Search = "search", Filter = "filter", Order = "order", Play = "play", Pause = "pause", Offline = "offline", Download = "download", Ar = "ar", Games = "games", About = "about", Story = "story", Listen = "listen", Language = "language", TextSize = "text_size", …` + one table `IReadOnlyDictionary<string, IconFeature>` with `{ Drawing, Meaning (EN, one line), Group: Feature/Mark, SharesWith? }`. `TsIcon.Key` accepts a feature id (resolves to its drawing) **or** a mark name; a drawing name that is a feature's drawing but passed raw stays drawable (no runtime break) but is red in the guard. `CardIconKeys`' word table becomes an alias to feature ids (its words stay valid in wall data). Paired states live in the entry (`Play`↔`Pause`, `OnTheWall`↔`ToScreen`) so a toggle asks `TsIcons.Toggle(on)` instead of choosing two drawings. |
| **Design** | `_app-tab.md` new **§17 Ícones**: the pair table (feature · icon print · meaning · accepted shares), **generated** by `tools/kit_catalog.py` from `TsIcons.cs` (one source; the doc never edited by hand), the 4-look print of the Icons page. The rule line in «Regras de todos os ecrãs»: «a feature shows its registry icon; a missing feature is added to `TsIcons` first» (same shape as CLAUDE.md rule 8). |
| **Editor** | App tab › Components › **Icons** demo page (replaces the anonymous `cg-icons` grid, ComponentGalleryPages.cs:217): one row per feature — its icon in the 4 looks side by side, its id, its meaning, «used by» count — then the marks; a «conflict» badge if two features share a drawing without a listed share. All Editor icon fields (`ItemListField.cs:39` free text, `CardNavigationBar.cs:158`, `SymbolTable.cs:334` Line symbol) become one popup over the registry (Line symbol may keep marks). |
| **Data** | `ItemRef.icon`, family `IconKey`, nav bar `row.icon`, `AskIcons`, Line symbol hold a **feature id**; `""` = the action's own (most defaults drop their copied icon: `ItemRef("guide", "", "tap_guide")`), so data can no longer drift from the action. A loader migration maps old drawing names in wall JSON to feature ids (unknown → `""` + Editor warning). Wall marker symbols untouched. |
| **Settings** | None for the visitor. No per-wall override of app features (a wall can pick an icon only where the Editor offers the popup). |
| **Guard** | (1) `kit_lint.py` **§15 icon by name** (no Unity, ~2 s): a string literal that is a `UiIcons` drawing name in an icon position — `new TsIcon("…")`, `new TsIconButton("…"`, `Icon = "…"`, `.Key = "…"`, `.Icon = "…"`, `Glyph("…")`, `ActionDef(…, "…", …)` 3rd arg, `ItemRef(…, "…", …)` 2nd arg, `ShowTag/ShowChip/AddKind/AddOption(…, "…")`, UXML `icon="…"` — outside `Ui/Components/Icons/` is red, unless it is a Mark. Baseline: today's lines (snapshot, `x<count>`, `| why:` each), **shrink only** like §10-§14. (2) Unity owner test `IconRegistryTests`: every feature resolves to a drawing; no two features share a drawing unless listed; every data default's icon is a feature id or `""`; every `ActionDef` icon is a feature id. G-I keeps its old duties. |

Why A: the call site says *what it means* (`TsIcons.Map`), so a wrong pick is visible in review and impossible to repeat by accident; one table answers the developer's «list in the App tab»; it reuses the patterns already in force (kit owner + kit_lint shrink-only baseline + App-tab demo page + generated doc like `kit.md`).

### Alternative B · data table asset (`icons.json` / ScriptableObject) edited in the Editor App tab

Same table, but as a theme-like asset the developer edits in the Editor (pick a drawing per feature from a popup); C# constants generated from it.
- + The developer reassigns an icon without a round; could later allow a per-look drawing (Playful vs Premium).
- − Two sources to keep in step (asset + generated constants); a load path at runtime for a table that changes a few times a year; the Editor option sheet is a new Editor surface to build and test. Worth it only if per-look or per-client drawings are wanted.
- Verdict: not now; A's table can be moved to an asset later without touching call sites (they already use `TsIcons.X`).

### Alternative C · doc table + conflict lint only (no new API)

Write §17 by hand, keep raw drawing names, add a lint that red-flags a drawing name used for two different ActionDef keys / data roles.
- + Smallest change (S, docs + Python).
- − A raw `"compass"` does not say whether it means map or 360, so the lint cannot tell right from wrong outside ActionDef/ItemRef; the doc drifts from the code; does not stop a client page inventing a pick.
- Verdict: only as the first step (the decision table), not as the fix.

## 4. Rounds

| Round | Size | What | Acceptance rows |
|---|---|---|---|
| **U-ICONS-0** (docs, no Unity) | S | The decision table: every feature with its recommended drawing (§2a/§2b above), the shares accepted, the 2-3 new drawings needed (`history`, `fit`/zoom reset, `language`?); `_app-tab.md` §17 draft + the rule line; the developer picks | (1) §17 lists every feature in §2a/§2b with one drawing each; (2) each conflict C1-C14 / R1-R11 has a pick or «developer: open»; (3) new drawings listed with owner |
| **U-ICONS-1** (Unity, kit) | M | `TsIcons` registry + table; `TsIcon`/`TsIconButton`/`TsButton`/`TsChip`/`TsNotice`/`TsListRow` accept feature ids; kit's own defaults moved to `TsIcons` (TsField search/filter/clear, TsTopBar where, TsChevron, TsMediaTile play/full, TsMini, TsShowFrame, TsTransfer, TsBadge soon, AvatarBadgeRule, ButtonStateRule.WallGlyph); new drawings drawn to the AT-97 line weight; Icons demo page in the 4 looks; Editor icon fields → one popup; `kit_catalog.py` generates §17; `kit_lint.py` §15 + baseline snapshot; `IconRegistryTests` | (1) `round_check.py` green; (2) kit_lint §15 green with baseline = domain lines only (0 lines under `Ui/Components/`); (3) Icons page prints in 4 looks looked at, every feature row shows its icon, no unlisted share; (4) `IconRegistryTests` green; (5) Editor: Item list icon is a popup, old free-text values still load; (6) §17 regenerated equals the table |
| **U-ICONS-2** (Unity, domains) | M | Domain call sites + data defaults on the registry: ActionDefs (AppShell, Guide, Card, Find, OnTap), `ItemRef` defaults → `""`, `MediaTileView/MediaItemPage/AppRouter.IconOf` → `TsIcons`, ArStatusRule, NetworkNotice, Downloads, ZoomControlView.uxml, WallPanelView, PathListView default → `PathHistory`, CardIconKeys → alias; data migration of wall JSON; conflicts C1-C14 fixed as decided | (1) §15 baseline empty for these files (shrink only); (2) prints of OnTap, main bar, Media gallery + item, AR panel, path list, card nav bar in 4 looks show the decided icons; (3) wall data with old names loads with the same icons (migration test); (4) `round_check.py` green |

Alternative scheduling for U-ICONS-2: fold each domain's lines into its planned U-CL-CARD / U-CL-FIND / U-CL-GUIDE / U-CL-WALL / U-CL-SHELL round (they already touch those files; round_check forces a touched baseline file to clear its lines). Recommended only if those rounds start within days; otherwise one M round is cheaper (one decision, one set of prints).

Order: U-ICONS-0 → developer picks → U-ICONS-1 → U-ICONS-2. U-NAV-LIST can use `TsIcons.PathHistory` if U-ICONS-1 lands first; otherwise it keeps `list` and U-ICONS-2 moves it.

## 5. Open questions for the developer

1. **Approve the picks in §2a/§2b** (3D = cube `model3d`, 360 = `panorama`, Map = `map`, on the wall = `onWall` (no `tablet`), About = `info` / Story = `bookOpen`, Guide = `sparkles`, Games = `star`, full screen only for `expand`, path history = new `history` icon). Recommendation: approve as listed; open only R7 (Language: keep `chat` or a new globe icon — rec. new globe, `chat` stays for comments).
2. **May a wall (author data) change the icon of an app feature?** Recommendation: no; a wall picks icons only where the Editor offers the registry popup (nav bar groups, Line symbol, item lists), never free text, and an empty field means the feature's own icon.
3. **Who is the source of the drawings and the table: Unity's kit or the Lab?** PR-15 says the Lab; `UiIcons.cs` already drifts from the Lab's `UI_ICONS`. Recommendation: the Unity kit (`TsIcons` + `UiIcons`) becomes the one source for icons; the Lab is not regenerated for them (the decided mockup prints stay the look reference, CLAUDE.md rule 7).
