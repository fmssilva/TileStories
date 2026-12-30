# U-KIT-LAYERS C4 (W1): Guide, Games, SharedPlay, Apps/* — findings
Scope read: `Framework/Guide/Runtime/**` (every Screen file + MascotProfile, GuideTourHost), `Apps/LivingRoom/Scripts/**`. `Framework/Games` and `Framework/SharedPlay` hold only `Words/*.words.json` (no UI code: nothing to check). Checked against acceptance 1-5 and checklist 6-47. No compile run (W1); kit_lint unchanged for these files (only the known baseline lines).

## Changes (file:line, before → kit part used)
1. Guide/Runtime/Ask/Screen/GuidePanelView.cs:200 `Pick = s.Lit ? ComponentPicks.GuideBody : null` → removed: the panel wears TsPanel's one glass (the guide's own surface pick was a custom face, #3/#24).
2. GuidePanelView.cs:234 TsChip `{ RestPick = ComponentPicks.GuideChip }` → plain `TsChip` (kit chip face).
3. GuidePanelView.cs:235 `chip.IconDisc = true` → removed (chip default icon).
4. GuidePanelView.cs:52 `_contextEyebrow { Caps = true }` → `TsText("", "eyebrow")` (the eyebrow role's caps come from `--ts-eyebrow-caps`).
5. GuidePanelView.cs:53 `_try { Caps = true, Gold = true }` → eyebrow role default (no gold ink by argument).
6. GuidePanelView.cs:57 `_showing { Caps = true }` → eyebrow role default.
7. GuidePanelView.cs:77 Avatar `Lead = place == Card` → `TsAvatarButton(clicked)` default size; added class `guide-panel__avatar` (layout hook, see 14).
8. GuidePanelView.cs:86 `TsTap.Hook(_line, …, look: TsTap.Looks.None)` → `TsTap.Hook(_line, …)` (kit tap look default).
9. GuidePanelView.cs:98/101/104 Gear, Close, Up `{ Minor = true }` → `TsIconButton` default size.
10. GuidePanelView.cs:128 AskBar `Context = "chrome"` → TsField default context.
11. Guide/Runtime/Ask/Screen/GuidePanel.uss:10 (old) `.guide-panel .ts-field__input … { font-size: var(--ts-size-chip) }` → deleted (skin override of a kit part + local type, #9/#16; the field's own type role).
12. GuidePanel.uss:51-52 (old) `.guide-panel.guide-panel--card { padding: var(--ts-space-4) }` → deleted (panel padding = TsPanel's default; class name kept).
13. GuidePanel.uss:38 (old) stale comment on flat bubbles → removed; header comment rewritten (no «solid and lit»).
14. GuidePanel.uss:35 `.guide-panel__ask-row > .ts-avbtn` → `> .guide-panel__avatar` (no domain rule on a kit class, #9).
15. Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs:24 raw `ScrollView` + hidden scroller for the questions → `TsChipRow` (kit L4 chip row: scroll, fade, chip gaps) (#11/#12). `QuestionsRow` name kept (type now TsChipRow; no other caller).
16. GuideOptionsSheet.cs:35 + Tour/Screen/GuideStrip.uss (old 2) `.guide-options .ts-sheet.ts-sheet--half { height: auto; padding-top }` → `Fit = true` (TsSheet's own content-height form); USS rule deleted.
17. GuideStrip.uss (old 7-8) `.guide-options__questions .unity-scroll-view__content-container {…}` and `.guide-options__questions .ts-chip { margin-right }` → deleted (TsChipRow's Chips.uss gives both).
18. GuideOptionsSheet.cs:38 Down `{ Minor = true }` → default.
19. Guide/Runtime/Tour/Screen/GuideCardStrip.cs:33 Up `{ Minor = true }` → default.
20. GuideCardStrip.cs:88 `TsTap.Hook(_caption, …, look: TsTap.Looks.None)` → default tap look.
21. GuideCardStrip.cs:93 `new GuideCapsule(AvatarBadgeRule.M)` → `new GuideCapsule` (default).
22. Guide/Runtime/Mascot/Screen/GuideCapsule.cs:17 `GuideCapsule() : this(AvatarBadgeRule.S)` → `: base()` (the Avatar button's default size, Mini and strip alike). `GuideCapsule(string size)` kept (now unused: redundant name).
23. Guide/Runtime/Mascot/Screen/MascotJumpView.cs:131 hand in-out-cubic formula → `DemoHandRule.InOutCubic` (the formula once, #3/#15).

Total W1: 23 changes in 7 files (7, 9, 18, 19, 22 reverted in W3, see below) (GuidePanelView.cs, GuidePanel.uss, GuideOptionsSheet.cs, GuideStrip.uss, GuideCardStrip.cs, GuideCapsule.cs, MascotJumpView.cs).

## Tests that will turn red with these changes (shared test files: not mine, W4)
- AppShell/Tests/PlayMode/GuidePanelPlacesTests.cs:99 expects `AvatarBadgeRule.L` in the card panel head → now the default M.
- Services/Tests/PlayMode/TsAvatarButtonViewTests.cs:27 table (panel head L, mini S) → both now default M (kit test of per-place sizes = a size argument; K2/K4 to decide).
- GlobalSkinGuardTests / UiKitGuardTests counting GuidePanel.uss / GuideStrip.uss rules (lines removed).
- Prints to check at W4: Mini capsule now M (fits the Mini row?), panel head buttons now m, guide options sheet height (Fit), questions row fade colour `--ts-chiprow-fade` on the sheet, eyebrow «Try asking» no longer gold.

## Not fixed (needs a missing kit part / a kit owner / a developer decision)
- GuidePanelView.cs:186 `Live = s.Lit`, :200 `Cta = s.Lit`: the CTA halo + mood light on the guide panel are decided role effects (LivePanelViewTests 122-179 assert them). Kept; a look by argument all the same → kit owner (K3/K4 TsPanel) to make «the guide panel» a kit role/default, developer decision with prints.
- GuidePanelView.cs:273 `bubble.Flat = true` (DC-285/288, LivePanelViewTests:228 TheMessages_LieFlat). Kept; → K4 TsBubble: make flat the thread bubble's default, then drop the argument.
- GuidePanelView.cs:271-272 TsBubble tail `"none"`: form key (counted as role, Architect ruling); listed only.
- GuidePanelView.cs:54/296-311 + GuidePanel.uss:15-20: own chip line that hides chips that do not fit and ellipsises the first (`.guide-panel__chip--first > .ts-chip__words`): a second version of TsChipRow + hand overflow + skin override (#12/#34/#9). Needs a TsChipRow «one line, drop whole» form (K3/K4).
- GuidePanelView.cs:64 `ThreadMin = 85f, TopGap = 8f`, :290 `-0.5f`: fixed layout numbers (#14) → tokens (K1).
- GuidePanel.uss:43 `.ts-fmt-phone-l … width: var(--ts-fmt-search)`: the search's width token reused for the collapsed panel (#42) — needs the Mini's own width token.
- GuidePanelView (whole) is still a domain class subclassing TsPanel (baseline «domain UI class»): needs a kit «guide/chat panel» L4 (head + thread + chips + ask bar). Same for GuideOptionsSheet (kit «player options sheet»), GuideCardStrip, GuideCapsule, TourCaption, AzuOnCardView, MascotFigureView (all baseline).
- GuideOptionsSheet.cs:129/171-179 keyboard lift by hand (`Surface.style.bottom = Lift`, own TouchScreenKeyboard read): no kit keyboard owner (#42) → kit part needed (TsSheet/TsField keyboard lift).
- GuideOptionsSheet.cs:52 `"1x"` start words (#35) — replaced on the first Tick by SpeedWords; a words cell would be cleaner.
- Tour/Screen/TourCaption.uss:16 `bottom: 180px` (fixed number dodging the time chip, #14/#42); `.ts-guide-root`/`.ts-guide-cap` domain classes in the kit's `ts-` prefix (#36); GuideTourHost.cs:306-316 mounts its own root + stylesheet on the document (#8/#18). Needs a kit caption place (over-view caption slot in the screen skeleton, K5).
- Mascot/Screen/AzuOnCardView.cs:350-368 own drawn drop zone (gold token with alpha 0.22/0.1/1/0.35, widths 3/1.5: look literals, raw alpha #3/#10/#21), :29/222 `CarriedScale 1.08` lift scale, :213 `8f` edge fade, :223 `style.opacity`, :344-345 `0.3f` fade time (#15). Needs kit parts: a drop target (HoldCarry's home zone) and the carried lift look.
- MascotJumpView.cs:63/116/133/134/138/141: jump scale/alpha curve literals (0.3, 0.8/0.2, 1.35, 0.675, 0.6) and `style.opacity` by hand (#15/#21); decided DC-191/192 motion, its values belong in kit motion tokens (UiMotion) — K1/K4.
- Mascot/Screen/MascotFigureView.cs:73-90 inline still placement (contain, centred, 2.5 % inset) (#10): kit TsMediaFrame `Fit=contain` is the part, but the still is a USS background picture (MascotProfile.Dress); needs a kit «figure still» or TsMediaFrame taking a class picture.
- Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs:40-64,78-94: layout written inline (by tokens via KitTheme.Number: allowed), `style.unityTextAlign` + `whiteSpace` on TsText (#16; kit TsText Align/Paragraph would be arguments); round shape for a coin missing in the kit (:116, known).

## Demo = app (#7), for K5 / C2 (not my files)
- Services/Dev/ComponentGallery/ComponentGalleryPages.cs:952-970 builds `GuidePanelView(Card)` inside a `cg-shot` picture with `cg-rec-panel` and a replaced Recorder; ComponentGalleryV11Page.cs:43-44, 85-89 places it with absolute px (`Place(16f,326f…)`, `style.left = 12f`, `bottom = ChatHeight - 768f`). The app hosts it in GuidePanelHost.cs:34/145 (C2) and MainScreenHost.cs:450. The demo must build/host it as GuidePanelHost does.
- #28: guide-panel-card under the card's TsTopBar in About (audit §3b) is a card/AppShell placement (C1/C2).

## W3 (after U-KIT-LAYERS.W2-clients.md, «Role ≠ look»)
Put back (decided roles/looks; W1 changes 7, 9, 18, 19, 22 were wrong):
- W3-1 GuidePanelView.cs:77 `Lead = place == GuidePanelPlace.Card` back (TsAvatarButton role «Azu speaking/listening in the card's guide panel», TsAvatarButton.cs:110-113). GuidePanelPlacesTests:99 green again. Class `guide-panel__avatar` kept (layout hook, change 14).
- W3-2 GuidePanelView.cs:98/101/104 Gear/Close/Up, GuideOptionsSheet.cs:38 Down, GuideCardStrip.cs:33 Up: `Minor = true` back (role «a control of a part's frame», TsIconButton.cs:79-81).
- W3-3 Mini avatar S (DC-357 / GU1c): GuideMiniFace.cs:120 `new GuideCapsule { Minor = true, … }` (role «a face in the Mini»); GuideCapsule() keeps the kit default M, which the card strip uses (as before, without the size argument). TsAvatarButtonViewTests:27 mini S green again.
- W3-4 «Try asking» (change 5 re-checked): decided in V11 plan.md:25 (V9 A Live panel: gold text ink, TRY ASKING caps) → `Caps = true, Gold = true` back on `_try` (GuidePanelView.cs:53). The context eyebrow and «Showing you» have no decision on record: their Caps stays removed (eyebrow role default `--ts-eyebrow-caps`). Should become the kit default for an eyebrow in a Live/CTA panel (K1/K3); not there by the end of this pass.
- W3-5 ask-offer look (DC-48/DC-72, U-DC10): GuidePanel.uss:46-51 the three `.ts-bubble.ask-offer` rules back (gold star, ink signature, the chip on its own row). Belongs in TsBubble as an «offer» role default (K3; not in K3.md) — then CardAskOfferView (C2) passes the role and these lines go.
- W3-6 MascotFigureView look out of C#: MascotFigureView.cs and Mascot.uss restored to the committed version (class `mascot-figure__still`; Mascot.uss imported by TileStoriesTheme.tss:39). The inline `style.*` (W1-era, unlisted) is gone. **W4:** kit_lint.baseline needs back `Assets/Framework/Guide/Runtime/Mascot/Screen/Mascot.uss: .mascot-figure (domain USS block)` (it was in the committed baseline) until a kit «figure still» part exists (K3/K4; also AzuWorldView, C3).
Re-checked:
- Change 16 `Fit = true`: kept (replaces a skin override with the sheet's own form). The options sheet still passes `"half"`, GrabberOff, Stacked, HeadOff, Fit: needs one kit «ask/options sheet» form (K5, shared with C2 MainScreenHost.cs:386 stop sheet); not in K5.md → open.
Fixed from the audit / own open list:
- W3-7 GuideOptionsSheet.cs:66-77 second ask bar (hand row `TsField("text")` + a Mic button that only sent the text) → the kit ask bar `TsField("search")` + `AddAskTools(Send)` (as GuidePanelView). `Ask`, `Mic` (now the field's ask tool), `AskName` kept; `MicName` now unused (redundant name). GuideStrip.uss `.guide-options__ask` row rule deleted, `.guide-options__field` margin dropped. CardFlowSceneTests:563-568 (`options.Ask.Input`) still compiles. Print: the field now has the search glass + send/mic tool.
- W3-8 GuidePanelView.cs:391 inline `Head.style.marginBottom = 0` → class `guide-panel--head-alone` (`HeadAloneClass`) + GuidePanel.uss:42 layout rule.
- W3-9 SizeComparisonBlockView.cs: inline flex/margins/white-space/text-align → layout classes back in SizeComparison.uss (`card-size`, `__stage`, `__slot`, `__slot--poi/--object`, `__shape`, `__names`, `__name`, `__caption`; layout + spacing tokens only). **W4:** LivingRoomBlocksTests.cs:344 wants > 5 tokens in the sheet (now 4 tokens; layout only) → adjust the test; kit_lint may list the `.card-size` block as a layout-only domain USS block (baseline line).
Still open after W3 (no kit part/token in K1-K5 findings by the end of this pass):
- Guide rows into a `TsList` (W2 a-128): waits for K3 making a TsList inside a panel drop its Playful frame (Lists.uss:42-51), else double glass.
- Own panel head past `TsPanel.Head` (a-129), Grabber placed by hand (a-130), `Fold()` hiding bubbles (a-131): need K3/K4 head-with-avatar slot, panel grab edge, thread drop-whole.
- Options sheet `HeadOff` + hand ✕ (a-134): needs the TsSheet head close; `TsProgress("bar")` kind (a-136): kit default/role (K2).
- SizeComparison: each shape a full TsPanel (a-139, wrong role) and the coin's round mark lost (a-140, `card-size__shape--round` set, no rule): needs a K4 shape part with a round form.
- markers.json look data (a-142): with C3 D13/D14.
- GuideCardStrip glass on the card sheet's paper (a-143): W4 print.
- Look numbers to tokens (K1): GuidePanelView ThreadMin/TopGap; TourCaption `bottom: 180px`; AzuOnCardView drop-zone alphas/widths, CarriedScale, edge fade, hint fade; MascotJumpView curve values. None added in K1.md yet.
- `ComponentPicks.GuideBody` / `GuideChip`, `GuideCapsule(string)`, `GuideOptionsSheet.MicName`, Mascot.uss-era names: redundant, kept (rule 4).
- Unlisted W1-era working-tree changes in C4 files (not by C4 W1, recorded here as the audit asks): AzuOnCardView carried shadow ellipse removed (local shadow, right; print); GuideCardStrip Label → TsText caption, TsTransport.Row, strip USS deleted (caption now wraps, wave takes the kit colour: print); GuidePanelView `base("solid")`, `Size="l"`, `Kind` solid/ink, icon buttons `"glass","s"`, AskBar `Lift="raised"` removed; SizeComparison.uss emptied (layout restored in W3-9).

## Files changed by C4 (W1 + W3)
Guide/Runtime/Ask/Screen/GuidePanelView.cs · Guide/Runtime/Ask/Screen/GuidePanel.uss · Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs · Guide/Runtime/Tour/Screen/GuideStrip.uss · Guide/Runtime/Tour/Screen/GuideCardStrip.cs · Guide/Runtime/Tour/Screen/GuideMiniFace.cs · Guide/Runtime/Mascot/Screen/GuideCapsule.cs · Guide/Runtime/Mascot/Screen/MascotJumpView.cs · Guide/Runtime/Mascot/Screen/MascotFigureView.cs · Guide/Runtime/Mascot/Screen/Mascot.uss · Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs · Apps/LivingRoom/Scripts/SizeComparison/SizeComparison.uss (all under TileStories/Assets/Framework or TileStories/Assets/Apps).

## W3b (after K1-K4 W3; code only, nothing compiled)
Changes:
- `Guide/Runtime/Ask/Screen/GuidePanelView.cs:64-65` · `const float ThreadMin = 85f, TopGap = 8f` → `static float ThreadMin => KitTheme.Number("--ts-cmp-guide-thread-min")`, `TopGap => KitTheme.Number("--ts-cmp-guide-top-gap")` (K1 W3 8). Readers unchanged (:357, :404, LivePanelViewTests:264). W4: the theme regen K1 needs must land first if KitTheme reads the generated USS.
- `GuidePanelView.cs:55,244,252` · rows in a plain `VisualElement` → kit `TsList` (`guide-panel-rows` kept; `guide-panel-row-<key>` kept; W2 a-128). One glass by K1 W3 1-2 (list in a panel draws no face). Refill removes only `TsListRow` children (TsList keeps its frame); shown when it has a row. `Rows` stays typed `VisualElement`.
- No `Weight`, no kind strings in C4 files (grep). `_try { Caps, Gold }` kept (V11 plan.md:25, W3-4).
Still open (why):
- Panel head / grab edge / thread drop-whole / chip line drop-whole, options sheet form + head close, keyboard lift: no kit part in K1-K4 W3 (K4 «Open to U-KIT-SKELETONS»).
- `Live`/`Cta`/`Flat` on the guide panel and bubbles: decided effects (DC-285/288), kept.
- Look numbers TourCaption `bottom: 180px`, AzuOnCardView drop zone, MascotJumpView curve: no K1 token yet. SizeComparison round shape: no kit part.
- W4: prints of the guide panel with rows (dividers now, Playful one glass), panel height on a low screen (thread min from the token).
