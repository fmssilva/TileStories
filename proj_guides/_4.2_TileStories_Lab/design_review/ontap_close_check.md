# On tap · close check (U-OT13, Unity)
Counts (lines): ✅ 94 · ❌ 0 · N/A 42 (U-OT13: OT-126..132 decided, the 18 test/build gaps closed, OT-21/33/34/69 out by OT-129/132; was 71/22/36)
Paths relative to TileStories/Assets/Framework/. Short names: OTS = Wall/Tests/PlayMode/OnTapSceneTests.cs `TheView_PremiumPanelAndPlayfulBunch_ClosedAndMediaOpen_InTheFourLooks`; OTF = Wall/Tests/PlayMode/OnTapFlowTests.cs; OTV = `OnTapVisitorWallSceneTests.PlayfulMedia_OnTheVisitorsWall_TheBunchOnlySlides_KeepsItsScale`; FBS = Services/Tests/PlayMode/FullBalloonSceneTests.cs `EachPart_SitsOnTheLine_TheBalloonTurnsToIt_TheTapeInItsPaperAndInk_InEveryLook`.
Note: the decisions file uses OT-80 twice (main list "Premium words at the foot" and Rejeitado "Leque em arco"); both lines below.
Note: OnTapBunchRule, OnTapPictureRule, OnTapArcRule and OnTapRowRule are never called by the runtime (their Lab-parity tests do not prove OnTapView); OnTapView lays the bunch and the picture itself from OnTapDecl.

## Painel, botões e cacho
- OT-01 · Premium Fan-out panel, Playful balloon bunch · ✅ built+tested: Wall/Runtime/OnTap/World/OnTapHost.cs:188 (Body picks the view) / OTS (four looks) + WallOnTapComposeRuleTests.EachStylesRecipe_IsDataOnTheThemesStyleOption_AsTheLabDecided
- OT-02 · Recipe per style = style data, no local recipe · ✅ built+tested: Wall/Runtime/Rules/OnTap/OnTapComposeRule.cs:166 / WallOnTapComposeRuleTests.EachStylesRecipe_IsDataOnTheThemesStyleOption_AsTheLabDecided
- OT-03 · Body never changed by other picks; impossible greyed with reason · ✅ built+tested: OnTapComposeRule.cs:290 (OptionWhy) / WallOnTapComposeRuleTests.NoPick_EverChangesTheBody_EveryOptionOfEveryPartOverEveryBody + OnTapRowsTests.ABodyPick_PutsBackTheOverridesItRulesOut_InTheSameUndoStep_AndNamesThem
- OT-04 · Turning the phone keeps body; panel slides into screen · ✅ built+tested: Wall/Runtime/Rules/World/WallPanelKeepRule.cs (WallPanelView.cs:497) / WallOnTapPieceRulesTests.TheKeptSpot_FollowsTheAnchor_TakesANearSolvedSpot_AndEasesOut + OTS size test (tablet turn keeps cm); docking cases belong to OT-95/67
- OT-05 · One main line marker to main balloon node · N/A: superseded by OT-59 (line to the centre, behind the body)
- OT-06 · Bunch tied at one hand point · N/A: superseded by OT-60 / OT-96
- OT-07 · Small balloons, stable sizes, touch >= 44 pt · ✅ built+tested: every On tap button's target >= 44 pt at the touch floor (Premium 48 px x 0.92 = 44.2 pt; Playful 56 px x 0.78 = 43.8 pt + the hit strip = 44.1), hit strip + ContainsPoint Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:55-72, floor from the panel's scale Wall/Runtime/OnTap/World/OnTapView.cs:393-397 (buttons, kinds, chevron) / OTS.EveryButton_TakesAFingerAt44Pt_TheDrawingUnchanged_InTheFourLooks (real finger 21.5 pt right and under each button's centre, 4 looks, pinched to the floor; strip clear); sizes = TAP_DECL slots' d (OnTapPieceRecords.cs:56)
- OT-08 · Asymmetric bunch, Guide bottom-left · N/A: superseded by OT-70, then OT-79 slots
- OT-09 · Picture piece: picture balloon behind the shoulder · ✅ built+tested: OnTapView.cs:317-329 / OTS (ontap-picture-balloon present, Playful); the panel's floating plaque N/A (no Unity variant)
- OT-10 · Picture always covers the frame, never stretched · ✅ built+tested: OnTapView.CoverScale (BakeRamp + Round) / OCC.ThePicture_CoversItsFrame_Centred_NeverStretched
- OT-11 · Row max 5, one line, Guide · About · Media · Save · ✅ built+tested: Wall/Runtime/Rules/OnTap/OnTapRule.cs:21,102 / WallOnTapRuleTests.TheRow_GuideAboutMediaSave_FromTheOneRegistry_WhatThePlaceOffers + ASixthButton_TheFirstFiveShown_TheSixthReturnedAndWarned_NeverSilent + OTF.TheMarker_OpensOnTapNotTheCard... (row "guide,card,media,save")
- OT-12 · Principal = first button (Guide), accent CTA · ✅ built+tested: OnTapView.cs:238 (`Cta = action=="guide"`) / AppShell/Tests/PlayMode/CardFlowSceneTests.cs:269 `TheGuideOnTheCard_StripAndOptions_ByRealTaps_InTheFourLooks` (Guide.Cta); note the "bigger Playful balloon" is not built (CTA style per OT-C3 instead)
- OT-13 · Principal on camera = accent in both modes · ✅ built+tested: Services/Runtime/Ui/Components/Buttons/ButtonStates.cs / Services/Tests/PlayMode/ButtonStatesSceneTests.cs `Cta_TheGoldHaloWithTheLooksGlows_ATouchBigger_NormalAndSelectedUnlit` + `TheBarsLitItem_LitIsTheCta_ChosenTooIsTheStrongFaceStillLit`
- OT-14 · Tap on picture/panel = About · ✅ built+tested: OnTapView.cs:101-111 / OTF.TheLineDrawsIn_TheEyebrowShowsTheCategory_ATapOnThePanel_IsAbout (both styles)
- OT-97 · Eyebrow icon = marker's category icon · ✅ built+tested: OnTapView.cs:281-287 / OTF.TheLineDrawsIn_TheEyebrowShowsTheCategory_ATapOnThePanel_IsAbout (icon sprite = marker's); Playful centring/wrap in OnTap.uss:34-35 not asserted
- OT-98 · Tap on empty space closes On tap · ✅ built+tested: Card/Runtime/Sheet/Screen/PoiCardHost.cs:234 / OTF.ATapOnEmptySpace_ClosesOnTap
- OT-15 · Media opens 2nd row in the same panel, stays selected · ✅ built+tested: OnTapView.cs:179-203 / OTF.Media_OpensItsKindsInPlace_TheChevronCloses_AKindOpensTheCardAtItsBlock (Media.Open, same On tap)
- OT-16 · Sub-buttons open = Sub-row (Row · Radial) · Ring turn (only with Arc) · ✅ decided (OT-126): Sub-row only; Arc + Ring turn out of the pilot's Editor (OnTapRows.PilotLater/LaterRecipe), OnTapArcRule kept unused for later / OCC.ThePilotsEditor_OffersNoArcNoRingTurn_TheRuleKeepsThem
- OT-17 · Choosing a medium opens it; panel image unchanged · ✅ built+tested: OnTapHost.cs:276-289 (no picture swap) / OTF.Media_OpensItsKindsInPlace_...AKindOpensTheCardAtItsBlock (Gallery opens the card, On tap closes)
- OT-18 · "Go see it" never with On tap open · N/A: Unity On tap has no distance/Go see it reader; the link lives in the card's Visit block (Geo words), nothing to hide
- OT-19 · Guide line in panel-face colour + thin edge · ✅ built+tested: OnTap.uss:3-5, WallPanelView line tones / OTS CloseCheckClosed (Line core + halo = their tokens, halo <= 2 pt, 4 looks)
- OT-20 · Marker visible and Selected while On tap open · ✅ built+tested (OT-128): OnTapHost Open/Close -> MarkerView.SetSelected, MarkerVisualResolver.Selected (category colour, alpha 1) / OCC.TheSelectedMarker_ItsCategorysColour_ItsOwnRingAndBadge + OTS CloseCheckClosed + OTF.TheMarker_OpensOnTapNotTheCard_... (selected while open, not after)
- OT-21 · Label, 3D model and region all open the same On tap · N/A: moved to the Models domain (OT-129); was: gap: only the marker tap opens it (Wall/Runtime/Markers/World/MarkerSelectable.cs:31, tested: OTF.TheMarker_OpensOnTapNotTheCard... , WallArSessionSceneTests:175); no model/region tap path
- OT-22 · Per-button paper roles (Guide sun, About sky, Media pink, Save mint), ink >= 4.5 · ✅ built+tested: OnTapView.RoleOf, Buttons.uss / OTS CloseCheckClosed (roles + Playful faces = role tokens + tape contrast) + OCC.EveryRolesInk_ReadsOnItsFace_SavedRedInEveryLook
- OT-23 · Card actions in On tap keep role colours · ✅ built+tested: same as OT-22
- OT-24 · Only App-tab pieces; balloons = icon button in Balloon material · ✅ built+tested: OnTapView.cs:234-242,311 (TsIconButton + FullBalloonView, SubRowView) / FBS (pear, not disc) + OTS held-glow pear asserts; the only local drawing is the 8 px split knot (OnTapView.cs:577)
- OT-25 · On tap asks Icon button in Balloon, component wears the material · ✅ built+tested: OnTapView.cs:310 (HaloShape) / FBS (`Spec.Shape == Balloon` in four looks)
- OT-26 · Open = Selected, one component state · ✅ built+tested: OnTapView.cs:195-196 (`m.Open`) / OTF.Media_OpensItsKindsInPlace_... (`Button("media").Open`) + ButtonStatesSceneTests.Selected_TheStrongFace_PremiumTheAccent_PlayfulItsRolesStrongTone
- OT-27 · Saved = filled heart + "Saved" · ✅ built+tested: OnTapView.cs:205-216 / OTS (heart filled + tap_saved word, 4 looks) + OTF.Save_SavesAndUnsaves; the red colour → OT-C1
- OT-28 · No Azu peeking in On tap · N/A: nothing of Azu is drawn by On tap; the single floating Azu is the Guide domain
- OT-29 · Name highlight = Brush highlight of the App tab · ✅ built+tested (OT-130): the title is a TsMark (ontap-mark; Playful brush in the guide role, Premium none) OnTapView.AddWords / OTS CloseCheckClosed (brush + contrast >= 4.5, none in Premium)
- OT-30 · Playful dark "computer" cause in the global style · N/A: style domain (ST/V7k), not On tap
- OT-31 · On tap = wall panel content, UI document in the world container · ✅ built+tested: OnTapView.cs:81 (UiDocumentContent) + OnTapHost.cs:189 / TestKit/EditMode/RenderTargetGuardTests.cs:47 allow-list (`TheScan_ReadsTheRealFolders`, `EveryViolation_IsAllowListedWithAReason...`) + OTF.TheMarker_OpensOnTapNotTheCard...
- OT-32 · On tap without place from search uses same buttons · N/A: superseded by OT-67 / OT-95 (no docked variant)
- OT-33 · Landscape: wide piece, bunch beside balloon, Media replaces the phrase · N/A: after the tablet session (OT-132); was: gap: OnTapView has no landscape layout (OnTapBunchRule/Compose know `land` but the view and `Plan()` (OnTapHost.cs:232) never use it)
- OT-34 · Large text L/XL: kinds rise and leave, take small balloons' places · N/A: after the tablet session (OT-132); was: gap: not built in the view (same: `bigText` only in the unused OnTapBunchRule)
- OT-35 · Ramp: least veil for 4.5:1 on real pixels (target 4.8) · ✅ built+tested: OnTapView.cs:422-499 (OnTapScrimRule) / WallOnTapScrimRuleTests.TheTone_TheAlphaAndTheWorstGround_AsTheLab_ThreePicturesTwoModes + TheRampsStops_AsTheLab...; the view's RampMet is logged by OTS, not asserted
- OT-36 · Elevation flat · lifted · layered · ✅ kept as is (U-FX1): one plane + the layered pieces' capped parallax (Wall/Runtime/OnTap/World/OnTapHost.cs:143-146, PartMaxPx 12; OnTapDepthRule) / WallOnTapPieceRulesTests (OnTapDepthRule.Of); real layers (separate depths) wait for the tablet session
- OT-37 · All Lines with all bodies (Straight, String, Spring, Pencil...) · ✅ built+tested: Wall/Runtime/Rules/World/WorldLineRule.cs:25-40 (plan Line -> OnTapHost.cs:194) / WallWorldLineRuleTests.EveryKind_TheLabsPoints + ASpring_CoilsAlongIt_...; "À volta" greyed for rod/post = Editor OptionWhy, covered by WallOnTapComposeRuleTests.TheGreyedOptions_AsTheLab_TheWidthIgnored
- OT-38 · Idle <= 4 pt / 3 deg, pause on touch · ✅ built+tested: OnTapHost.cs:135-147 + Wall/Runtime/Rules/OnTap/OnTapIdleRule.cs / Wall/Tests/EditMode/WallEffectGuardTests.cs `TheIdle_BobAtMost4pt_SwayAtMost3DegAndItsCorner4pt_CalmHalf_ReducedStill` (the pause-on-touch Held rule is not asserted)
- OT-39 · Entrance: line draws, panel enters, buttons one by one; close back to the marker · ✅ built+tested: enter OnTapHost.cs:268-269 (EnterPanel + EnterList roles), leave OnTapHost.cs:321 (the same panel role played backward to its anchor, UiEffects.Leave; no local seconds: ExitS removed), Reduce/button action at once (OnTapExitRule.AtOnce) / OTF.TheMarker_OpensOnTapNotTheCard_EnteringFromItsAnchor_AndATapAgainCloses (entered; leave seen 0.38 s Premium, 0.52 s Playful) + OTF.TheLineDrawsIn_...
- OT-99 · Line draws in --ts-duration-draw; Reduce = whole · ✅ built+tested: OnTapHost.cs:214-220 (`Line.DrawIn(draw)`) / OTF.TheLineDrawsIn_TheEyebrowShowsTheCategory_ATapOnThePanel_IsAbout (Drawn 0 then 1) + WallWorldLineRuleTests.DrawnIn_TheFirstShareOfTheLength_FromTheAnchor_ItsLastPointCut; the Reduce branch is not asserted
- OT-100 · Editor 2.7: excluded options show reason and are refused; warnings under Compose · ✅ built+tested: Wall/Editor/OnTapRows.cs:137,188-203 / OnTapRowsTests.ThePartRows_WriteTheScopesCell_OneUndoStep_ARuledOutPickIsRefused_BackToTheRecipeEmpties (refusal asserted; menu reason text and the warning boxes are not)
- OT-101 · Plan Body picks the view (Balloon = bunch, else panel) · ✅ built+tested: OnTapHost.cs:188,232 / OTF.ARowEdit_ReachesTheOpenOnTap_AndTheFloatWaitsForItsLine (`View.Balloon` after Body = balloon)
- OT-102 · Entrance waits for the line, hidden until then; Fly does not wait · ✅ built+tested: OnTapHost.cs:221-225,256-262 + OnTapComposeRule.cs:372 / OTF.ARowEdit_ReachesTheOpenOnTap_AndTheFloatWaitsForItsLine (opacity 0 then 1) + WallOnTapComposeRuleTests.TheMarkerTheEntranceAndTheArcLook_ByThePlan (Fly)
- OT-40 · Editor 2.7: label in its item, Media sub-buttons in Media, Saved in Save, no Aa bar · ✅ built+tested: OnTapRows.cs:219,269 (WordRow) / OnTapRowsTests.TheWordsInTheirItems_WriteTheWallsCell_AndTheFrameworksWordTypedBackInheritsAgain
- OT-41 · Bundle of V2 recs (Go see it, Balloon greyed, Fan-out only Card...) · N/A: Lab-only compose-option bundle; its parts are OT-18 (N/A), OT-33/34 (gaps), OT-03/100 (✅)
- OT-42 · Docked search card at the bottom · N/A: superseded by OT-67 / OT-95
- OT-43 · Other domains' pages do not show On tap · N/A: world-container rule; OnTapHost lives only on a wall session (OnTapHost.cs:61), nothing page-level to build
- OT-55 · Last stretch of main line drops straight to the hand · N/A: superseded by OT-59 / OT-60
- OT-56 · Bunch slots per button (TAP_DECL.bunch.slots) · ✅ built+tested: OnTapPieceRecords.cs:56, OnTapView.cs:51 / OTS (each tie on Centre + its slot, OT-79)
- OT-58 · Bunch strings use the line skin (face + fine edge) · ✅ built+tested: OnTap.uss:25-28, Balloon.uss, WallPanelView.ContentTones / OTS CloseCheckClosed (line core + halo tokens)
- OT-59 · Line marker centre to body centre, behind, soft S, 0.5-2 cm, Full-balloon instance · ✅ built+tested: WorldLineRule.cs:27-60 / WallWorldLineRuleTests.CentreToCentre_StraightKinds_TwoPoints_NoRing + TheSeenPart_EndsWhereItGoesUnderTheBody_OnItsEdge + StringAndPencil_ASoftS_...
- OT-60 · Small strings tie to the main line; each balloon turns to its line · ✅ built+tested: OnTapView.cs:541-548 (TurnToward) / FBS (turn to the line, knot at the foot, <= cap); the 2 cm tie point itself: see OT-74
- OT-61 · Main balloon normal (volume + shine), no tape · ✅ built+tested: OnTapView.cs:330-338 / FBS (`l.Main.TapeShown` false, same pear)
- OT-62 · Small ones carry a tape with the button's name on the line · ✅ built+tested: OnTapView.cs:311,341-344 / FBS (tape shown, 16 px up the line, paper and ink 4.5:1)
- OT-63 · Premium Guide carries its icon · ✅ built+tested: OnTapView.cs MakeButton / OTS (Guide icon set)
- OT-64 · Sub-row compact: icon over word, one row · ✅ built+tested: SubRowView.cs AddKind, Nav.uss / OTS (first kind's icon over its word, 4 looks)
- OT-65 · Balloon Sub-row as radial arc from Media · N/A: superseded by OT-76 (vertical scroll) and OT-103; Unity LayoutValues are row/scroll only (SubRowView.cs:27)
- OT-66 · Chevron closes the Sub-row · ✅ built+tested: SubRowView.cs:86-88,127-133 / OTF.Media_OpensItsKindsInPlace_...: chevron tap closes (position now OT-104)
- OT-67 · Always the default panel, over everything incl. 3D models · ✅ built+tested: OnTapHost.cs:33,126-131 (SortingOrder 50) / OTF.TheMarker_OpensOnTapNotTheCard... (all renderers' order) 
- OT-68 · "Azu with an open panel" out of On tap · N/A: not this domain
- OT-69 · Premium Guide compact like the others; wide pill only on a full-width tablet row · N/A: after the tablet session (OT-132); was: gap: compact built+tested (OTS: Guide icon over word) (OnTapView.cs:263 all buttons "m", label under icon); the tablet wide pill is not built; no test of either
- OT-70 · Open balloon: all button balloons on the right, picture left · ✅ built+tested via OT-79 slots / OTS
- OT-73 · OT2 review corrections (Sub-row never covers Sobre/ribbon; squeezed print) · N/A: Lab page corrections; the Unity form is OT-103 (scroll beside the column)
- OT-74 · Split knot ~2 cm below the main node · ✅ built+tested: OnTapView.cs (TieGap = KnotPt 44, OnLaid) / OTS (split under the main balloon); exact TieGap along the line not asserted
- OT-75 · Premium opens small, grows only with the Sub-row · ✅ built+tested: OnTapView.cs LayPanel / OTS (design height grows > 20 px with Media open)
- OT-78 · OT3 review corrections (words under lit CTA never faded; CTA on the bar ✦) · N/A: Lab page/print corrections; the lit-CTA state in Unity is asserted by ButtonStatesSceneTests.TheBarsLitItem_LitIsTheCta_ChosenTooIsTheStrongFaceStillLit
- OT-79 · Open balloon slots {134,-112} {150,-40} {150,34} {136,106} · ✅ built+tested: OnTapPieceRecords.cs:56, OnTapView.cs LayBunch / OTS (each tie's centre = Centre + slot, ±1 px, Playful light+dark)
- OT-80 · Premium small panel: words at the foot above the row, picture fills the top · ✅ built+tested: OnTapView.cs:252-257 / OTS (words' foot = row's top ±4 px; words under PictureTop)

## Sub-row
- OT-44 · One-line button opens a 2nd row, button Selected, others active · ✅ built+tested: Services/Runtime/Ui/Components/Nav/SubRowView.cs:136-215 / ButtonStatesSceneTests.SubRow_TheOpenButtonIsSelected + ComponentKitViewTests.SubRow_ARealTap_OpensSwitchesAndClosesItsSecondRow_TheLinesFollowThePick
- OT-45 · Option B: short stroke under open button + long stroke on top, same thickness and colour · ✅ built+tested (OT-127): Nav.uss rule = tab (chosen-border, accent-ring; Playful hand face accent, lw 0.6) / ComponentKitViewTests.SubRow_ARealTap_OpensSwitchesAndClosesItsSecondRow_TheLinesFollowThePick (equal height + colour/hand face)
- OT-46 · Open button + strokes raised above, neighbours tappable · ✅ built+tested: ComponentKitViewTests.SubRow_ARealTap_... (open button rides above; a tap on Guide while Media open opens Guide)
- OT-47 · 2nd row one line, slides with mist at the right edge, never two lines · ✅ built+tested: SubRowView.cs:160-190 (Measure) / OTF.Media_OpensItsKindsInPlace_... (Over, !AtEnd, Mist flex, opacity 1)
- OT-48 · Layout Row (default) · Radial · ✅ built+tested: SubRowView.cs:27,98 (values row/scroll; Radial replaced by Scroll per OT-72/76/103) / OTS (Playful `Layout="scroll"`) + OTF (Premium row); "opens to the free side" not asserted
- OT-49 · Accepts the client's buttons, only 2nd row (Alone), long line in accent · ✅ built+tested: SubRowView.cs:74,120-124 + Nav.uss:35-46 / OTF.Media_OpensItsKindsInPlace_... (Kinds is Alone in OnTapView.cs:74)
- OT-50 · Lines option Short + long · Long only · ✅ built+tested: SubRowView.cs:22-23,118 / ComponentKitViewTests.SubRow_ARealTap_... (UseLines("long") hides the short line)
- OT-51 · Sub-row enters with the style's panel entrance from the button · ✅ built+tested: Premium OnTapView.cs:203 (EnterPanel role from its top under Media), Playful the scroll's unroll on --ts-duration-pop (OT-114) / OTS (kinds seen entering 2 frames after open, 4 looks); closing hides at once (no leave played: minor)
- OT-52 · Candidates (Explore chips, card Media section, Text size) · N/A: other domains decide
- OT-53 · Index name "Sub-row" (PT "Linha que abre") · N/A: Editor index wording (EDITOR_INDEX 1.2.4); the Unity type is SubRowView
- OT-54 · SubRowView native, accepts client children · ✅ built+tested: SubRowView.cs:155-161 (AddKind, Alone) / OTF.Media_OpensItsKindsInPlace_... (OnTapView's own kinds)
- OT-57 · Compact size 32 pt seen, 44 pt touch · ✅ built+tested: Nav.uss tokens, SubRowView.AddKind, TsIconButton.HitFloor / OTS CloseCheckMedia (kinds' targets >= 44 pt; Premium disc = --ts-subrow-kind-disc-h)
- OT-71 · Premium raised row with volume, rounded corners, tighter strokes, soft chevron · ✅ built+tested: Nav.uss:60-68 / OTS CloseCheckMedia (radii = --ts-subrow-row-radius, bg = glass bar)
- OT-72 · Balloon Sub-row studied in many variations · N/A: Lab study; decided as the scroll (OT-76)
- OT-76 · Balloon Sub-row = vertical parchment scroll, inside the screen, chevron on top-right roller · ✅ built+tested: Services/Runtime/Ui/Components/Nav/ScrollPaper.cs + Nav.uss:70-82 / OTS Playful branch (chevron on the top roller's right end, scroll top by Media); no print-free test of "never covers Save"
- OT-77 · Premium raised row rounds the top-right corner too · ✅ built+tested: Nav.uss:60-62 / OTS CloseCheckMedia (all four radii)
- OT-120 · Main lines in both styles = soft S, also on straight runs · ✅ built+tested: WorldLineRule.cs:25-45 / OTS (`panel.LineKind == "string"` in both styles, line 90) + WallWorldLineRuleTests.OT120_TheWholeSoftS_OnTheSeenRun_BothWaysAcross_EndingOnTheBodysEdge
- OT-121 · Playful + Media: main balloon turns to sit on the line · ✅ built+tested: OnTapView.cs LayBunch (TurnToward = split, CapDeg 30) / OTS (TurnToward = Split with Media open)
- OT-122 · S wave 36 pt / 15 %, drawn on the seen run; Playful main balloon turns up to 30 deg with Media · ✅ built+tested: OnTapPieceRecords.cs (WavePt/WaveShare), WorldLineRule.cs:44 (SeenPoints) / WallWorldLineRuleTests.StringAndPencil_ASoftS_ItsWave36Pt_AtMost15PercentOfTheLength + OT120_TheWholeSoftS_...; the 30 deg turn is the OT-121 gap
- OT-123 · Guide is the CTA, no extra gap before the next button · ✅ built+tested: OnTapView.cs:241 (Cta) / CardFlowSceneTests Guide.Cta + ButtonStatesSceneTests; even gaps seen in u_ot12/open_premium_* (113/114/112 px), row justify space-around (OnTap.uss)

## Rejeitado / substituído
- OT-80 · Fan arc of kinds from the Media balloon · N/A: superseded by OT-15 / OT-44 (no such code)
- OT-81 · Kinds blooming round the Media balloon · N/A: superseded by OT-15 (OnTapBunchRule keeps a dead "bloom" path, unused by the view)
- OT-82 · Translucent funnel/envelope for the 2nd row · N/A: superseded by OT-45
- OT-83 · Inline swap, Arc fan, Float up · N/A: local looks dropped (SubRowView.LayoutValues = row, scroll only)
- OT-84 · L3b paper colours (Save coral, Media mint, Play grape) · N/A: superseded by OT-22 (Buttons.uss roles)
- OT-85 · "Story" button in On tap · N/A: superseded by OT-11 (About; the only "story" left is the role key in OnTapView.cs:232 for the About button)
- OT-86 · Chosen kind touches the panel image, full-screen ⤢ · N/A: superseded by OT-17
- OT-87 · Open button = bolder word + ring · N/A: superseded by OT-26
- OT-88 · Local TAP_STYLE_RECIPE, matte balloons · N/A: superseded by OT-02 / OT-24
- OT-89 · Brush stain behind the name as On tap's own piece · N/A: superseded by OT-29 (which itself is a gap)
- OT-90 · Facing part and hinge_deg · N/A: superseded by WP-43 (WallPanelTurnRule; OnTapHost.cs:198 passes a fixed TapFacing)
- OT-94 · Route "round the model" · N/A: superseded by OT-59 (WorldLineRule has no route; WallWorldLineRuleTests.CentreToCentre_StraightKinds_TwoPoints_NoRing)
- OT-95 · Docked search card / On tap without a docked place · N/A: superseded by OT-67
- OT-96 · Bunch tied at a hand · N/A: superseded by OT-60
- OT-91 · Tab + envelope round the 2nd row · N/A: developer chose B (OT-45)
- OT-92 · Shadow only; translucent funnel · N/A: superseded by OT-45
- OT-93 · Two rows of kinds when they do not fit · N/A: superseded by OT-47

## Conflitos
- OT-C1 · Saved heart red vs role ink · ✅ built+tested (OT-131): new App tab role «saved» (`--ts-role-saved` triple; Premium glass face + red heart, Playful red paper + cream ink; TsButton.Roles row) via OnTapView.SetSaved / OTS CloseCheckSaved (>= 4.5 vs face, 4 looks) + OCC.EveryRolesInk_ReadsOnItsFace_SavedRedInEveryLook + ThemeContrastTests
- OT-C2 · Open marker: no On tap ring/outline · ✅ built+tested: the selected marker keeps its own ring and badge, no On tap ring / OCC.TheSelectedMarker_ItsCategorysColour_ItsOwnRingAndBadge
- OT-C3 · Guide uses the CTA style (AT-22) · ✅ built+tested: OnTapView.cs:238 / CardFlowSceneTests.cs:269 (Guide.Cta) + ButtonStatesSceneTests.Cta_TheGoldHaloWithTheLooksGlows_...
- OT-C4 · V2c waits for his OK · N/A: page-level confirmation, nothing in code
- OT-C5 · Where the Sub-row closes (chevron) · ✅ built+tested: resolved by OT-66/OT-104: chevron on the Sub-row's own line, SubRowView.cs:86-88 / OTS (Premium chevron centre on the line, Playful on the top roller)

## OT7 / U-OT8
- OT-103 · Playful + Media: parchment beside the button column, bunch slides ~50 pt left, no A/B/C · ✅ built+tested: OnTapView.cs:559-573,45 (ScrollLeft, Content.Resize) / OTS Playful (scroll top by Media) + OTV (bunch only slides, keeps scale); the ~50 pt slide itself is not asserted
- OT-104 · Chevron on the Sub-row's own line, top-right (Playful top roller, Premium end of the line) · ✅ built+tested: Nav.uss:62-64,81-82 / OTS (Premium: chevron centre on the line, line runs under it; Playful: chevron above the first kind, right of centre)
- OT-105 · Premium Media: plain row, normal gap, soft mist, never widen to cut a button · ✅ built+tested: SubRowView.cs:41-44,189-190 (MistPeak 0.5) / OTS Premium (equal gaps between kinds) + OTF Media test (mist at far edge)
- OT-106 · Playful dark Sub-row: white icons on darker pink disc · ✅ built+tested: Nav.uss:78 / OTS CloseCheckMedia (disc = role-media, icon = role-media-ink, >= 4.5, dark icon lighter)
- OT-107 · Main balloon: only the main line reaches it, no knot-to-balloon stub · ✅ built+tested: OnTapView.cs:550-555 (`LineOn=false`, Tie(C,null)) / OTS (`view.Main.LinePoints.Count == 0`)
- OT-108 · Main balloon option A: warm volume + shine + gold lip · ✅ built+tested: Balloon.uss:16-19 / OTS CloseCheckClosed (main balloon volume, lip > 0, lip colour = --ts-mat-balloon-lip)
- OT-109 · Bunch strings = the Lab's natural S behind the main balloon · ✅ built+tested: OnTapView.TieS / OCC.ATie_LeavesTheKnotRising_ReachesItsBalloonFromBelow_CutAtItsFoot
- OT-110 · Main balloon's gold lip as a token (`--ts-mat-balloon-lip`) · ✅ built+tested: `--ts-mat-balloon-lip` = `--ts-wall-mark` (Theme.default.uss, Balloon.uss:19) / OTS CloseCheckClosed (LipCol = the token = wall-mark) + FBS
- OT-111 · All bunch lines one width · ✅ built+tested: OnTapView.cs:35,153,311 / OTS (`ContentLineWidth == LinePx`, each tie `LineWidth == LinePx`)
- OT-112 · Held glow follows the real balloon shapes · ✅ built+tested: OnTapView.cs:162-175 (TsHalo.Balloon/Disc) / OTS (main + each tie pear lit, none on the panel, gone on release)
- OT-113 · Premium: chevron up on the line, line to the end, cut button fades · ✅ built+tested: SubRowView.cs:170-186 + Nav.uss:62-64 / OTS Premium (chevron centre on the line, line to the row's end); the cut-kind fade (CutFloor) is not asserted
- OT-114 · Playful: scroll top at Media, unrolls downward · ✅ built+tested: OnTapView.cs:183-194,562-567 / OTS (`kinds.layout.y == media.Centre.y - ScrollOverMedia`); the unroll animation is not asserted
- OT-115 · Main line a bit more wavy · ✅ built+tested: OnTapComposeRule.cs:383 / WallWorldLineRuleTests.StringAndPencil_ASoftS_ItsWave36Pt_AtMost15PercentOfTheLength (final values are OT-122's)
- OT-116 · Secondary balloons: plain 2-layer balloon, no "button" under · ✅ built+tested: OnTapView.cs:309-311 / FBS (pear, not disc) + OTS (ties' pear lit); "no button under" is not asserted separately
- OT-117 · Kinds closer; "continues" mist only at the container edge · ✅ built+tested: SubRowView.cs:159-170,189 (NavTokens.uss:25 gap 2 px) / OTF Media test (mist only when Over, hidden at end); the closeness value is not asserted
- OT-118 · Playful + Media: bunch only slides, keeps ~0.78 scale · ✅ built+tested: OnTapView.cs:33,81 (BunchMinScale) / OTV.PlayfulMedia_OnTheVisitorsWall_TheBunchOnlySlides_KeepsItsScale + OTS Playful branch
- OT-119 · Fit slides flush to the band before shrinking; bunch with Media at 0.78 · ✅ built+tested: Wall/Runtime/Rules/World/WorldSpotRule.cs:20,34 (FlushSlack) / OTV + OTS (`Scale >= scale0 * 0.99`); no unit test of the flush step in WallWorldSpotRuleTests

## U-OT13 (decisões 08 dez)
- OT-126 · Arc + Ring turn out of the pilot's Editor · ✅ built+tested: Wall/Editor/OnTapRows.cs (PilotLater, OfferedRecipes); OnTapArcRule.cs unused, kept / OCC.ThePilotsEditor_OffersNoArcNoRingTurn_TheRuleKeepsThem
- OT-127 · Sub-row strokes same colour and thickness · ✅ see OT-45
- OT-128 · Marker Selected while open · ✅ see OT-20
- OT-129 · On tap from a 3D model or region → Models domain · N/A: moved out of On tap (OT-21 leaves with it)
- OT-130 · Brush behind the place name · ✅ see OT-29
- OT-131 · Saved heart red via the «Saved» role · ✅ see OT-C1
- OT-132 · Landscape (OT-33), L/XL (OT-34), wide Guide on tablet (OT-69) · N/A: after the tablet session
- Defect (U-OT13): Playful moved panel, the ⤢ reset covered the eyebrow · ✅ fixed: on the balloon's top rim, outside it (WallPanelView.ResetOnRimX/ResetOverRim) / OTS (reset disc clear of eyebrow, title, subtitle, 4 looks); prints design_review/u_ot13/ (before_moved_playful_dark vs moved_*)
