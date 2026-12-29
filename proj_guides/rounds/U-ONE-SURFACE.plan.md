# U-ONE-SURFACE part A: plan (no code changed)
29 Dec, 20:20. Census of the theme (`Theme.default.asset` → generated `Theme.default.uss`; `valores.md`) and of the kit (`Services/Runtime/Ui`).
The developer's orders apply: replace, never delete; no token, class or API removed in this round; a part is pointed at the one glass, never given a copied number.

## 0. What the census found about the mechanism (read first)
- **The one glass only exists in C#.** `SurfaceRule.TryGlass` = `--ts-surf-glass-tint` with alpha `--ts-surf-glass-a`. Kit parts get it in 3 ways: a `TsVolume` with `SurfaceRule.OneGlass` (`TsSurface.Glass(el, true)`, `TsSheet.WearPaper`), `TsSurface.GlassGround(el, true)` (a plain ground), or in Playful a hand frame `--hand-face: var(--ts-surf-glass-tint); --hand-face-alpha: var(--ts-surf-glass-a)`.
- **A theme colour token can't hold "tint at glass-a".** An asset colour cell is either a colour or a `role:` pointing at another colour, and the pointer is opaque. So pointing `--ts-surface`, `--ts-mat-*` or `--ts-sheet-open` at `--ts-surf-glass-tint` gives the **opaque** tint, not the glass. Those tokens are also read as inks and lines (`TsTones.Ink/Bar` inverse = `--ts-surface`, `NavBarLookRule.DiscInk`, `TsWash.Paper`, `TsDivider.DefaultPaper`, border colours). Repointing them would change those inks, so it would break things. **So the fix is in the parts, not the token values:** each part that paints a face switches to the one-surface kit part, and the tokens stay as they are for their other readers.
- Any change to the asset needs Unity: the USS is regenerated from the asset ("Regenerate USS"; `ThemeUssStaleTests`). None is needed for this plan.
- Duplication found: `--hand-face-alpha: var(--ts-surf-glass-a)` is repeated in every Playful glass rule (Buttons.uss, Lists.uss, …). Recommended (C): `TsRoughFrame` gives itself the glass alpha whenever `--hand-face` is the glass tint, and the USS rules write only `--hand-face: var(--ts-surf-glass-tint)`.

## 1. Map: token or part → kind → exact replacement → screens it changes
Kinds: **G** glass (+ the raised or sunk effect by role) · **A** CTA accent · **V** veil · **M** media · **D** decoration (developer decides).

| # | Part (file:line) · token today | Kind | Replacement (part side; token kept) | Screens it changes |
|---|---|---|---|---|
| 1 | `.ts-mat-balloon` background (Surfaces/Materials.uss:3) `--ts-mat-balloon` · `TsMaterial.Wear` gives glass only to `frame` (TsMaterial.cs `TsSurface.Glass(el, kind == "frame")`) | G | `TsSurface.Glass(el, true)` for every kind; USS background → `var(--ts-clear)` | card on the wall (CardOnWallView), fun-fact block (FunFactBlockView), wall panel demo, App tab gallery pages |
| 2 | Playful `.ts-mat-balloon > .ts-frame` `--hand-face: var(--ts-mat-balloon)` (Materials.uss:34) | G | `--hand-face: var(--ts-surf-glass-tint)` (+ the alpha, see §0) | same as 1, Playful looks |
| 3 | Full balloon body `.ts-full-balloon__body > .ts-frame` `--ts-mat-balloon` (Balloon/Balloon.uss:10) | G (raised) | same hand face as 2; the lip `--ts-mat-balloon-lip` is the raised effect, kept | On-tap balloon (Wall/OnTapView), V12 gallery page |
| 4 | Balloon icon button `.ts-ibtn--face-balloon` disc `--ts-mat-balloon` (Buttons/Buttons.uss:204) | G (raised) | same hand face as 2 | wherever `TsIconButton` face "balloon" is the default (On-tap) |
| 5 | Chosen row `.ts-row--chosen` bg `--ts-surface-2` (Lists/Lists.uss:33), `.ts-row--chosen-plain` bg `--ts-surface` (:68) | G (sunk) | no own face (`var(--ts-clear)`); the chosen row = the list's glass + the **sunk** effect (`TsVolume` sunk), accent bar kept | choose page (ChooseView), main screen lists (MainScreenHost), poll block (card), search results (ResultsListView), media gallery and item |
| 6 | Playful focus/chosen row frame `--hand-face: var(--ts-surface-2)` (Lists.uss:62) | G (sunk) | same as 5 in Playful: glass hand face + sunk | same as 5 |
| 7 | Playful bubble `.ts-bubble--solid > .ts-bubble__rough` `--hand-face: var(--ts-surface)` (Talk/Talk.uss:71); tail colour `--ts-surface` (:60) | G | glass hand face; the tail takes the glass tint too (it is the same face) | card dialogue block (DialogueBlockView), card ask-offer (CardAskOfferView), Guide panel (GuidePanelView), gallery marks |
| 8 | Camera-off picture `.ts-illustration--camera-off` bg `--ts-sheet-open` (Page/Page.uss:238) | G | `TsSurface.Glass(this, true)` in `TsIllustration` camera-off branch; USS bg → `var(--ts-clear)` | camera page (CameraPageView), explore (ExploreView), AR status (ArStatusRule) |
| 9 | `--ts-surf-glass-bar` (.78/.92), `--ts-surf-glass-panel`, `--ts-glass-media`, `--ts-glass-stage`, `--ts-glass-sheet`, `--ts-glass-stack` (asset rows; read by Editor `GlassRows.cs` and tests only; `TsPlaceFloat.GroundToken` reads glass-panel only to sample contrast) | G | none painted in the kit today. `TsPlaceFloat.GroundToken` → measure contrast on `SurfaceRule.TryGlass(GlassTint)`. Rows listed as redundant (§3) | On-tap balloon words contrast only |
| 10 | `--ts-glass-tint` / `--ts-glass-opacity` (`GlassRule`, old second glass: `HelperBeacon`, `TsHalo` read only whether it exists) | G | none (no face painted); listed as redundant (§3) | none |
| 11 | `--ts-surf-glass-solid` (Media/Media.uss:17 `.ts-media-stage--solid`; `SubRowView.cs:311` fade colour), `--ts-surf-photo-plate` (Messages/Messages.uss:176 tag badge on a photo) | **developer** | opaque glass that he decided for reading over photos (valores.md lines 12-13). Recommendation: the plate → the one glass (G); the solid stage → media (M). Decide with prints | media item stage, media tiles / thumbnails with tag, sub-row fade |
| 12 | Media grounds behind a picture: `.ts-media-tile` (Media.uss:91), `.ts-media--plain` (:36), plink picture (:76), `.ts-thumb--ground` (:268), `.ts-compare--framed` (:236), round avatar (:73), `.ts-itembar__thumb--current` (Page.uss:105), all `--ts-surface`/`-2` | M | they only show while the picture loads or around it. Recommendation: kept as media. **`.ts-media-letterbox--soft` (Media.uss:16)** shows next to every non-fitting photo, so it is a face: G (`var(--ts-clear)` on the stage's glass) | card images (CardImage), media tiles (MediaTileView), gallery timeline |
| 13 | `--ts-surf-panel` as a gap ring (Buttons.uss:155), `--ts-surface-2` as a ring track (Type/Type.uss:116), `--ts-glass-over-edge` rims (Materials.uss:14, Surfaces.uss:19/25) | not a face (lines) | none | — |
| 14 | `--ts-surface` as an ink (`TsTones.Ink/Bar` inverse, `NavBarLookRule.DiscInk`) | not a face (ink) | none | — |
| 15 | CTA: the chosen main button fill, `--ts-notice-main-face` (Buttons.uss:180), `--ts-surf-tone-cta-lights` | A | none | — |
| 16 | `.ts-veil--scrim` `--ts-scrim` (Surfaces.uss:220) | V | none | — |
| 17 | `TsSheet` papers, the card sheets, `.ts-screen--page` ground (Page.uss:213), `TsSurface` kinds, raised/sunk faces | G already (OneGlass) | none. The opaque card the developer sees is **not** a kit face. B's sweep must name it (client USS, or one of rows 1-8, 11, 12) | — |

## 2. For the developer (decoration or a decided exception; not changed)
- **Paper tape** `--ts-mat-paper-tape` (`.ts-mat-tape` Materials.uss:46, `.ts-full-balloon__name-tape` Balloon.uss:25): tape stuck on a frame or balloon name. Decoration. Recommendation: keep.
- **Hills** `.ts-hill > .ts-frame` `--hand-face: var(--ts-sheet-open)` (Surfaces.uss:227): landscape drawing on the start page (StartView). Decoration. Recommendation: keep.
- **Reading light** `.ts-reading-light` bg `--ts-surface` (Surfaces.uss:312): a light layer that fades over the lit part (RimLightView). Effect, not a face. Recommendation: keep it as an effect, measured apart in B.
- **Azulejo illustration tiles** `.ts-illustration__tile` `--ts-surface` (Page.uss:224): drawn tiles of the empty-state picture. Decoration. Recommendation: keep.
- **Balloon knot** `TsPlaceFloat.KnotFaceToken = --ts-mat-balloon`: the knot drawn under a balloon. Decoration. Recommendation: follow the balloon (glass tint).
- **Glass-solid and photo-plate** (row 11): his own earlier decision; it needs prints of the default against the one glass.
- **Wood, brass, paper materials** `--ts-mat-wood*`, `--ts-mat-brass*`, `--ts-mat-paper*` (asset only): no kit or client reads them. They are redundant, see §3.

## 3. Redundant names for a later cleanup (nothing deleted now)
Theme asset (+ `ThemeTableImport.cs`, `GlassRows.cs`, guard tests): `--ts-mat-wood*` (6), `--ts-mat-brass*` (3), `--ts-mat-paper`, `-ink`, `-ink-2`, `-eye`, `-frame`, `--ts-chosen-face`, `--ts-field-raised`, `--ts-glass-ground` (token; the class `ts-glass-ground` is live), `--ts-surf-glass-bar`, `--ts-surf-glass-panel`, `--ts-glass-media`, `--ts-glass-stage`, `--ts-glass-sheet`, `--ts-glass-stack`, `--ts-glass-tint`, `--ts-glass-opacity` (+ `GlassRule`), `--ts-surf-top-max` (valores says it is no longer read). After rows 1-8, `--ts-mat-balloon` and `--ts-mat-balloon-2` are read only by the knot.

## 4. Order for C (after U-KIT-ONE-LOOK is closed on this tree)
1. Rows 1-8 and 12 (letterbox): all kit-only, one worker, 2 C# lines + about 10 USS lines. Then §0's `TsRoughFrame` glass alpha.
2. B's sweep red list → the client faces (the real opaque card panels), one worker per folder.
3. ONE compile, B green, prints in 4 looks; then the developer's rows 11 and §2 with prints.
