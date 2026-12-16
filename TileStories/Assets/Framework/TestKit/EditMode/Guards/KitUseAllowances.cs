// The kit-use guards' allowances: each file's hits today and the U-CL round that brings them to zero.
// Shrink only (D-2): a file over its count fails, a file under it asks for the count to come down, a file at 0 leaves the list.
// Rounds: U-CL master plan section 5 (K = kit rounds, A = area rounds).
using System.Collections.Generic;

namespace TileStories.Editor.Tests
{
    public static class KitUseAllowances
    {
        // G-T v2 (U-CL K9b): the kit's numbers that are shape, behaviour or a11y, not look -- kept by name, each with its reason. A kept
        // name's declaration is never counted; a look number is a theme token (or an option field its client sets), never kept here.
        public static readonly Dictionary<string, Dictionary<string, string>> KeptNumbers = new()
        {
            ["Assets/Framework/Services/LookKit/PathCrumbFitRule.cs"] = new()
            {
                ["RootShare"] = "behaviour: the crumbs' fit (the root's share, when crumbs fold)",
                ["ShownFrom"] = "behaviour: the crumbs' fit (the root's share, when crumbs fold)",
            },
            ["Assets/Framework/Services/LookKit/Strip.cs"] = new()
            {
                ["Rows"] = "shape: the strip motif's raster (rows, period, pitch, cell)",
                ["Period"] = "shape: the strip motif's raster (rows, period, pitch, cell)",
                ["Pitch"] = "shape: the strip motif's raster (rows, period, pitch, cell)",
                ["Cell"] = "shape: the strip motif's raster (rows, period, pitch, cell)",
                ["CellRadius"] = "shape: the strip motif's raster (rows, period, pitch, cell)",
                ["Mask"] = "shape: the motif's mask is white (its alpha is the motif; the host tints it)",
            },
            ["Assets/Framework/Services/LookKit/TileRow.cs"] = new()
            {
                ["Unit"] = "shape: the v6 tile's own unit",
                ["CornerRadius"] = "shape: the v6 tile's corner",
                ["DotRadius"] = "shape: the v6 tile's dot",
                ["Centre"] = "shape: the v6 tile's centre",
                ["Kappa"] = "shape: a quarter circle's Bezier handle (4/3 (sqrt 2 - 1))",
                ["UpPetal"] = "shape: the v6 tile's petal points",
            },
            ["Assets/Framework/Services/LookKit/Tone.cs"] = new()
            {
                ["MaxVertices"] = "shape: the 16-bit index cap",
            },
            ["Assets/Framework/Services/LookKit/Wave.cs"] = new()
            {
                ["BoxWidth"] = "shape: the wave path's own box",
                ["BoxHeight"] = "shape: the wave path's own box",
                ["Start"] = "shape: the wave path's start point",
                ["Cubics"] = "shape: the wave path's cubic points",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Balloon/FullBalloonRule.cs"] = new()
            {
                ["CapDeg"] = "shape: the balloon's cap angle",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/AvatarBadgeRule.cs"] = new()
            {
                ["OutContrast"] = "a11y: the badge's least contrast",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs"] = new()
            {
                ["FrameMs"] = "behaviour: the button's clock tick",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs"] = new()
            {
                ["Bands"] = "shape: the glow's raster bands",
                ["ContrastMin"] = "a11y: the plate's least contrast",
                ["n"] = "shape: the plate's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Fields/FieldLinesRule.cs"] = new()
            {
                ["One"] = "behaviour: a field's line counts",
                ["LineSlack"] = "behaviour: the line-count slack (when a field grows a line)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Icons/IconPathRule.cs"] = new()
            {
                ["Kappa"] = "shape: a quarter circle's Bezier handle (4/3 (sqrt 2 - 1))",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Media/ThenNowRule.cs"] = new()
            {
                ["Start"] = "behaviour: the compare's start split",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/NavBarShapeRule.cs"] = new()
            {
                ["HugDegrees"] = "shape: the cradle's hug angle",
                ["LeaveShare"] = "shape: the cradle curve's leave point",
                ["ShoulderEase"] = "shape: the cradle curve's shoulder",
                ["CradleSink"] = "shape: the cradle's sink",
                ["x1"] = "shape: the slide's Bezier ease points",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/SubRowArc.cs"] = new()
            {
                ["Steps"] = "shape: the arc's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs"] = new()
            {
                ["DepthDefault"] = "behaviour: the depth's \"not set\" sentinel",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs"] = new()
            {
                ["Kinds"] = "shape: the pointer's kind count",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/DemoHandRule.cs"] = new()
            {
                ["Width"] = "shape: the hand's drawn box and its tip (the finger path's own units)",
                ["From"] = "shape: the glide's arc (its start distance and bend)",
                ["EdgeMargin"] = "behaviour: the start-angle search's margin and costs (where the hand comes from)",
                ["Angles"] = "behaviour: the start angles tried, in order",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/ShowFrameRule.cs"] = new()
            {
                ["SmallShare"] = "behaviour: when a detail is small enough to zoom",
                ["Fill"] = "behaviour: the zoom factor's fill and cap",
                ["BarMinLeft"] = "behaviour: the bar's clip floors (screen edge, too short to draw)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoArc.cs"] = new()
            {
                ["CentreX"] = "shape: the arc's centre and angles in its box",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs"] = new()
            {
                ["FingerScale"] = "shape: the hand icon scaled to the hand's box",
                ["FingerTip"] = "shape: the hand icon's fingertip point",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/DockHeadRule.cs"] = new()
            {
                ["KindsFrom"] = "behaviour: when the dock head shows its kinds and items (counts)",
                ["ItemsOver"] = "behaviour: when the dock head shows its kinds and items (counts)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/DockHeightRule.cs"] = new()
            {
                ["FloorCm"] = "behaviour: the dock's floor in cm (a finger, not a look)",
                ["PtPerCm"] = "behaviour: points per cm (a conversion)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandShapeRule.cs"] = new()
            {
                ["Tau"] = "shape: a turn in radians",
                ["BalloonPear"] = "shape: the balloon outline's pear (the hand path's own geometry)",
                ["steps"] = "shape: a curve's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/LiveStateRule.cs"] = new()
            {
                ["ClockFps"] = "behaviour: the light's clock rate (frames, not a look)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs"] = new()
            {
                ["TickMs"] = "behaviour: the light's tick (33 ms, the clock)",
                ["MeshBase"] = "shape: the mesh's base a material paints over (UITK makes no mesh without a background, U-DC12)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SheetStopRule.cs"] = new()
            {
                ["FlickHeightsPerSecond"] = "behaviour: the sheet's flick threshold",
                ["DismissBelowPeekRatio"] = "behaviour: the sheet's dismiss threshold",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs"] = new()
            {
                ["FirstLegAfterMs"] = "behaviour: the drift waits for the picture's first layout",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs"] = new()
            {
                ["Bands"] = "shape: the soft glow's raster steps",
                ["n"] = "shape: the ring's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/VolumeRule.cs"] = new()
            {
                ["Step"] = "shape: the volume's raster step",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs"] = new()
            {
                ["WavePitchTargets"] = "behaviour: the recorder's gesture targets (in target sizes)",
                ["TickMs"] = "behaviour: the recorder's clock tick",
                ["CancelTargets"] = "behaviour: the recorder's gesture targets (in target sizes)",
                ["GlowBands"] = "shape: the glow's raster bands",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs"] = new()
            {
                ["Bars"] = "shape: the wave's bar count",
                ["FrameMs"] = "behaviour: the wave's clock tick",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Talk/VoiceRecorderRule.cs"] = new()
            {
                ["HoldS"] = "behaviour: the hold that starts a take (a gesture threshold)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/ReadAlongBandRule.cs"] = new()
            {
                ["TrailMin"] = "behaviour: the trail's word counts",
                ["MaxStops"] = "behaviour: the band's stop count cap",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs"] = new()
            {
                ["TickMs"] = "behaviour: the band's clock tick",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsSkeleton.cs"] = new()
            {
                ["DefaultRows"] = "behaviour: a skeleton's default row count",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs"] = new()
            {
                ["Count"] = "shape: the tiles motif's tile count",
            },
            ["Assets/Framework/Services/Runtime/Ui/Cues/UiCueService.cs"] = new()
            {
                ["SameMomentS"] = "behaviour: two cues within this are one moment",
            },
            ["Assets/Framework/Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs"] = new()
            {
                ["Seed"] = "behaviour: the confetti's random seed",
            },
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffectDriver.cs"] = new()
            {
                ["NoTransition"] = "behaviour: no transition (0 s), the driver's own frames",
            },
            ["Assets/Framework/Services/Runtime/Ui/Effects/UiEffects.cs"] = new()
            {
                ["LayoutTries"] = "behaviour: how many frames an effect waits for layout",
            },
            ["Assets/Framework/Services/Runtime/Ui/Motion/EnterExitPresetRule.cs"] = new()
            {
                ["StaggerCap"] = "behaviour: the stagger's item cap",
            },
            ["Assets/Framework/Services/Runtime/Ui/Path/LongPress.cs"] = new()
            {
                ["Seconds"] = "behaviour: a long press's hold (a gesture threshold)",
                ["Slop"] = "behaviour: a long press's movement slop",
            },
            ["Assets/Framework/Services/Runtime/Ui/Path/PathLineView.cs"] = new()
            {
                ["MinTarget"] = "a11y: the path's least tap target",
            },
            ["Assets/Framework/Services/Runtime/Ui/Shared/ScreenBandRule.cs"] = new()
            {
                ["LowShare"] = "behaviour: the screen band's low split",
            },
            ["Assets/Framework/Services/Runtime/Ui/Shared/UIAccessibility.cs"] = new()
            {
                ["MinRatioNormalText"] = "a11y: WCAG contrast ratios",
                ["MinRatioLargeTextOrUIComponent"] = "a11y: WCAG contrast ratios",
                ["MinRatioEnhancedText"] = "a11y: WCAG contrast ratios",
                ["MinTapTarget"] = "a11y: the finger floor (AT-191)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Show/ShowTargetRegistry.cs"] = new()
            {
                ["ListMax"] = "behaviour: the registry's list cap",
            },
            ["Assets/Framework/Services/Runtime/Ui/Theme/Rules/BrightLightRule.cs"] = new()
            {
                ["DefaultThreshold"] = "behaviour: the light sensor's threshold",
                ["NominalLumens"] = "behaviour: the light sensor's nominal lux",
            },
            ["Assets/Framework/Services/Runtime/Ui/Theme/Rules/GlassRule.cs"] = new()
            {
                ["BrightFloor"] = "a11y: the glass's floor under bright light (legibility in the sun)",
            },
        };

        public static readonly Dictionary<string, Dictionary<string, (int count, string owner)>> ByGuard = new()
        {
            ["G-L"] = new()
            {
                ["Assets/Apps/LivingRoom/Scripts/SizeComparison/SizeComparisonBlockView.cs"] = (2, "A11"),
                ["Assets/Framework/AppShell/Runtime/Explore/Screen/ExploreView.cs"] = (1, "A2"),
                ["Assets/Framework/Card/Runtime/ArPlacement/Screen/PlacedModelChipView.cs"] = (4, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/About/ActionsBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/FunFactBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = (5, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs"] = (1, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/ProcessStepsBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/PullQuoteBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/QuickFactsBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/RichTextBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/StatusBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/SwatchesBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Ar/ShowOnWallBlockView.cs"] = (5, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Community/FeedbackBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs"] = (5, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/GalleryBlockView.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/HotspotImageBlockView.cs"] = (6, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs"] = (4, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/VideoBlockView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/VideoPanel.cs"] = (7, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/ZoomImageBlockView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Meta/SourcesBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = (5, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs"] = (9, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/PollBlockView.cs"] = (4, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/ComparePointsBlockView.cs"] = (3, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/DialogueBlockView.cs"] = (6, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/PersonBlockView.cs"] = (3, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs"] = (4, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/PracticalInfoBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/RelatedBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/TodayMapBlockView.cs"] = (5, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Elements/CalloutElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/LineElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/ListElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/MediaFrame.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PageFootView.cs"] = (3, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PictureViewer.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PullQuoteElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/VideoElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/CardPagerView.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/FamilyPagerNavView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NavItems.cs"] = (7, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NextUpNavView.cs"] = (5, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/ProgressMapNavView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardImage.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTextView.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CompactRowView.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"] = (1, "A6"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/SectionOpenerView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Time/Screen/CardTimeChip.cs"] = (1, "A8"),
                ["Assets/Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs"] = (3, "A14"),
                ["Assets/Framework/Find/Runtime/Screen/Results/ResultsListView.cs"] = (2, "A14"),
                ["Assets/Framework/Find/Runtime/Screen/Search/SearchOverlayView.cs"] = (1, "A14"),
                ["Assets/Framework/Guide/Runtime/Tour/Screen/GuideCardStrip.cs"] = (1, "A3"),
                ["Assets/Framework/Media/Runtime/Page/MediaItemPage.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/MediaItemPanel.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/AnimationOverlay.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/FloatingVideo.cs"] = (1, "A4"),
                ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControlView.cs"] = (4, "A13"),
            },
            ["G-C"] = new()
            {
                ["Assets/Framework/AppShell/Runtime/Main/ArPopHost.cs"] = (2, "A2"),
                ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/CameraPageView.cs"] = (1, "A1"),
                ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPreview.cs"] = (1, "A1"),
                ["Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs"] = (2, "A1"),
                ["Assets/Framework/Card/Runtime/Blocks/About/FunFactBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = (8, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs"] = (4, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/StatusBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/SwatchesBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/VideoPanel.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Elements/CalloutElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/DividerElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/ElementMotion.cs"] = (4, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/LineElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/ListElement.cs"] = (3, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/MediaFrame.cs"] = (4, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/ProseElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PullQuoteElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NavItems.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/BlockStackView.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardImage.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardShowMark.cs"] = (6, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/Light/RimLightView.cs"] = (3, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/OpenSectionView.cs"] = (9, "A7"),
                ["Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs"] = (7, "A14"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = (3, "A3"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/MascotJumpView.cs"] = (2, "A3"),
                ["Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs"] = (3, "A5"),
                ["Assets/Framework/Media/Runtime/Page/MediaItemPanel.cs"] = (2, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/AnimationOverlay.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/AudioPiece.cs"] = (3, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/FloatingVideo.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs"] = (1, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/PicturePiece.cs"] = (2, "A4"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/VideoPiece.cs"] = (1, "A4"),
                ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs"] = (2, "A12"),
                ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapView.cs"] = (2, "A12"),
                ["Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs"] = (1, "A12"),
            },
            ["G-P"] = new()
            {
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = (2, "A3"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/MascotJumpView.cs"] = (2, "A3"),
                ["Assets/Framework/Media/Runtime/Page/Pieces/MiniPlanView.cs"] = (1, "A4"),
                ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapView.cs"] = (1, "A12"),
            },
            ["G-H"] = new()
            {
                ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/ChooseView.cs"] = (2, "A1"),
                ["Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPageView.cs"] = (1, "A1"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = (2, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/QuickFactsBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs"] = (1, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/PersonBlockView.cs"] = (1, "A11"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NavItems.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NavSlots.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/BlockStackView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardFlowHeader.cs"] = (1, "A6"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"] = (2, "A6"),
                ["Assets/Framework/Find/Runtime/Screen/Search/SearchUIHost.cs"] = (2, "A14"),
                ["Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanelView.cs"] = (2, "A3"),
                ["Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs"] = (3, "A5"),
                ["Assets/Framework/Media/Runtime/Page/MediaItemPage.cs"] = (2, "A4"),
                ["Assets/Framework/Media/Runtime/Page/MediaItemPanel.cs"] = (3, "A4"),
                ["Assets/Framework/Wall/Runtime/Session/Screen/ArStatusPanelView.cs"] = (2, "A2"),
            },
            ["G-I"] = new()
            {
                ["Assets/Framework/Media/Runtime/Rules/CarouselRule.cs"] = (3, "A5 (the carousel's kind marks as text: no runtime client today)"),
            },
            // G-K (U-CL K10, KIT-20 remainders, accepted to stay in C# until the design pass picks their look)
            ["G-K"] = new()
            {
                ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/ButtonStates.cs"] = (2, "A5 design pass (the role faces and their ink: HSL per role hue x state x Button colours knob, Playful through the frame face)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs"] = (8, "A5 design pass (each item's colours from its own data token, the chosen disc, the pill wash of the chosen colour)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs"] = (1, "A5 design pass (the secondary disc: the face token times its alpha token; USS has no color-mix)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs"] = (1, "A5 design pass (the soon wash: the face token times its wash token; USS has no color-mix)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs"] = (1, "A5 design pass (the ✦'s ink at the alpha its disc needs for 3:1, DC-190; USS has no color-mix)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs"] = (1, "A5 design pass (not a look: the base colour that gives the light's material its own mesh, U-DC12)"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs"] = (2, "A5 design pass (an icon's ink by the token its owner names at run time: a class per token would be one per data colour)"),
            },
            ["G-T"] = new()
            {
                // G-T v2 (U-CL K9b): the kit's look numbers are the theme's (AT-198); what stays is a look value a LookKit client passes in its
                // A-round (the card's tile rows and tone, the gallery's fade strip; tokens --ts-tile-*-alpha, --ts-fade-strip waiting) and the
                // entry sizes (--ts-entry-*, D-5, KIT-C2-24)
                ["Assets/Framework/Services/LookKit/FadeEdgeRule.cs"] = (1, "A5 (StripWidth: the gallery passes --ts-fade-strip)"),
                ["Assets/Framework/Services/LookKit/TileRow.cs"] = (4, "A6 (the part alphas and the paper: the card passes --ts-tile-*-alpha)"),
                ["Assets/Framework/Services/LookKit/Tone.cs"] = (1, "A6 (the tone's placeholder ink: the card's hero words pass theirs)"),
                ["Assets/Framework/Services/Runtime/Ui/Theme/Rules/GeneratedSheetSpec.cs"] = (4, "A1 (the entry sizes: --ts-entry-*, D-5, KIT-C2-24)"),
            },
        };
    }
}
