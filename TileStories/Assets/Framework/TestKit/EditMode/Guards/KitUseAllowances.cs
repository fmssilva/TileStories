// The kit-use guards' allowances: each file's hits and its zeroing round.
// Each file's hits today and the U-CL round that brings them to zero; shrink only (D-2): a file over its count fails, under it asks for the count to come down, at 0 leaves the list.
// Rounds: U-CL master plan section 5 (K = kit rounds, A = area rounds).
using System.Collections.Generic;

namespace TileStories.Editor.Tests
{
    public static class KitUseAllowances
    {
        public static readonly Dictionary<string, Dictionary<string, string>> KeptNumbers = new()
        {
            ["Assets/Framework/Services/Runtime/Ui/Components/Media/TsMiniPlan.cs"] = new()
            {
                ["StepsPerQuarter"] = "geometry: the cone arc's points per 90 degrees (smoothness of a drawn arc, no look value; U-CL-PROP-MEDIA)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Screens/ScreenStack.cs"] = new()
            {
                ["World"] = "order: the world's screen document under every screen document (a draw order, no look value; U-WORLD-LAYERS-1)",
                ["Ui"] = "order: the screen UI documents (a draw order, no look value; U-WORLD-LAYERS-1)",
                ["Card"] = "order: the card's document over the screen UI (a draw order, no look value; U-WORLD-LAYERS-1)",
                ["Pages"] = "order: the pages' document, takeovers and notices (a draw order, no look value; U-WORLD-LAYERS-1)",
                ["Dev"] = "order: the dev readout over everything (a draw order, no look value; U-WORLD-LAYERS-1)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Theme/ThemeColour.cs"] = new()
            {
                ["Untinted"] = "identity: the blurred wall's texture drawn untinted, and the white of the face's top gradient (valores: its alpha is --ts-surf-gradient; U-CL KIT-U1, U-KIT-CLEAN)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVolume.cs"] = new()
            {
                ["MaxQuads"] = "cost: quads per mesh part, under the 65535-vertex limit of one mesh (no look value; KIT-U4A)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Glass/GlassBlurRule.cs"] = new()
            {
                ["TexelSigma"] = "cost: the Gaussian's reach in texels left after the halvings (no look value; the blur is --ts-surf-blur; U-CL KIT-U1)",
                ["MostHalvings"] = "cost: the most halvings before the Gaussian (no look value; U-CL KIT-U1)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Glass/TsGlassSource.cs"] = new()
            {
                ["CopyPass"] = "code: the glass shader's pass indexes (copy, halve, blur, face; no look value; U-CL KIT-U1)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Nav/SubRowEdgeRule.cs"] = new()
            {
                ["StepsPerQuarter"] = "geometry: how finely the Sub-row line's turn is cut to carry its fade (no look value; U-CL C8)",
            },
            ["Assets/Framework/Services/LookKit/DotRow.cs"] = new()
            {
                ["Rows"] = "shape: the fine mosaic's raster (rows, dot radius, end fade), on the mosaic's pitch",
                ["Radius"] = "shape: the fine mosaic's raster (rows, dot radius, end fade), on the mosaic's pitch",
                ["FadeShare"] = "shape: the fine mosaic's raster (rows, dot radius, end fade), on the mosaic's pitch",
            },
            ["Assets/Framework/Services/LookKit/Flourish.cs"] = new()
            {
                ["BoxHeight"] = "shape: the flourish's own 400 x 40 design box (dividers.jpg 5a)",
                ["Mid"] = "shape: the flourish's own 400 x 40 design box (dividers.jpg 5a)",
                ["LineStart"] = "shape: the flourish's line, gap, end dot and diamonds in its design box",
                ["CentreGap"] = "shape: the flourish's line, gap, end dot and diamonds in its design box",
                ["DotAt"] = "shape: the flourish's line, gap, end dot and diamonds in its design box",
                ["DotRadius"] = "shape: the flourish's line, gap, end dot and diamonds in its design box",
                ["DiamondNear"] = "shape: the flourish's line, gap, end dot and diamonds in its design box",
                ["DiamondAlpha"] = "shape: the outer diamond's share of the line's ink (a part alpha, like TileRow's)",
                ["CurveSteps"] = "geometry: how finely a curl's cubic is cut",
                ["LeftCurls"] = "shape: the curls' cubic points in the design box",
            },
            ["Assets/Framework/Services/LookKit/PathCrumbFitRule.cs"] = new()
            {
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
                ["SwaySteps"] = "shape: a string's tessellation steps (U4B)",
                ["SwayBow"] = "shape: a string's sideways bow share (U4B)",
                ["PlaceWaves"] = "shape: the place string's half-waves (U4B)",
                ["PinWaves"] = "shape: a pin string's half-waves (U4B)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Balloon/PlaceFloatRule.cs"] = new()
            {
                ["TieSteps"] = "shape: a tie string's tessellation steps (U-CL-WALL)",
                ["KnotPull"] = "shape: the tie curve's pull at the knot, a share (U-CL-WALL, OT-48)",
                ["KnotRise"] = "shape: the tie curve's rise at the knot in design px, scaled with the float (U-CL-WALL, OT-48)",
                ["KnotRiseShare"] = "shape: the knot rise's share of the run (U-CL-WALL, OT-48)",
                ["FootPull"] = "shape: the tie curve's pull at the key, a share (U-CL-WALL, OT-48)",
                ["FootDrop"] = "shape: the tie curve's drop at the key in design px, scaled with the float (U-CL-WALL, OT-48)",
                ["FootDropShare"] = "shape: the foot drop's share of the run (U-CL-WALL, OT-48)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Balloon/TsPlaceFloat.cs"] = new()
            {
                ["RampSize"] = "sampling: the scrim ramp's steps (no look value; U-CL-WALL)",
                ["SampleCols"] = "sampling: the picture's columns read for the scrim (no look value; U-CL-WALL)",
                ["SampleRows"] = "sampling: the picture's rows read for the scrim (no look value; U-CL-WALL)",
                ["BakeK"] = "sampling: the baked face's pixels per design px (sharpness, no look value; U-CL-WALL)",
                ["UnrollFrom"] = "motion: the kinds scroll's start height share as it unrolls (U-CL-WALL, OT-60)",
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
                ["GlowRings"] = "shape: the edge light's falloff rings, centre to rim (one smooth mesh, SoftFill)",
                ["ContrastMin"] = "a11y: the run's gold on its ink under-line, least contrast",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/HelperBeacon.cs"] = new()
            {
                ["points"] = "shape: the Playful beacon's star points (H5; U-KIT-HELPERS-1)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/HelperShapes.cs"] = new()
            {
                ["Face"] = "contract: the shader's kind for a lit face (uv1.w 1) (U-KIT-HELPERS-2)",
                ["Edge"] = "contract: the shader's kind for an edge in the look's ink (uv1.w 2) (U-KIT-HELPERS-2)",
                ["Round"] = "contract: the shader's kind for a round body with an ink rim (uv1.w 3) (U-KIT-HELPERS-2)",
                ["Shadow"] = "contract: the shader's kind for a flat unlit shadow (uv1.w -1) (U-KIT-HELPERS-2)",
                ["MiterMost"] = "geometry: the outline's corner miter never longer than this many widths (sharp tips) (U-KIT-HELPERS-2)",
                ["OutlineBack"] = "geometry: the outline sits this share of the depth behind the back face (draw order, unseen) (U-KIT-HELPERS-2)",
                ["ArrowTris"] = "topology: the 7-point arrow polygon's triangles (U-KIT-HELPERS-2)",
                ["QuadTris"] = "topology: a quad's two triangles (U-KIT-HELPERS-2)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperArrow.cs"] = new()
            {
                ["Thick"] = "shape: the decided H3 shaft width, a share of the token length --ts-cmp-arrow-cm (U-KIT-HELPERS-2)",
                ["HeadW"] = "shape: the decided H3 head width, a share of the length (U-KIT-HELPERS-2)",
                ["HeadL"] = "shape: the decided H3 head length, a share of the length (U-KIT-HELPERS-2)",
                ["Depth"] = "shape: the decided H3 extrusion depth, a share of the length (U-KIT-HELPERS-2)",
                ["EchoGap"] = "shape: the gap between the echo copies, a share of the length (U-KIT-HELPERS-2)",
                ["EchoShrink"] = "shape: each echo copy this share of the one before (U-KIT-HELPERS-2)",
                ["ShadowDown"] = "geometry: the shadow falls down-right on the wall, its down part (a direction, its length is --ts-cmp-arrow-shadow-drop) (U-KIT-HELPERS-2)",
                ["ShadowAcross"] = "geometry: the shadow falls down-right on the wall, its right part (U-KIT-HELPERS-2)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperFigure.cs"] = new()
            {
                ["Ring"] = "shape: the decided H4-D floor ring radius, a share of the token height --ts-cmp-standing-size (U-KIT-HELPERS-2)",
                ["RingWidth"] = "shape: the ring's band width, a share of the height (U-KIT-HELPERS-2)",
                ["RingHeight"] = "shape: the ring's thickness, a share of the height (U-KIT-HELPERS-2)",
                ["RunFrom"] = "shape: the first chevron past the ring, a share of the height (U-KIT-HELPERS-2)",
                ["RunStep"] = "shape: the step between chevrons, a share of the height (U-KIT-HELPERS-2)",
                ["ChevronLong"] = "shape: a chevron's length, a share of the height (U-KIT-HELPERS-2)",
                ["ChevronWide"] = "shape: a chevron's width, a share of the height (U-KIT-HELPERS-2)",
                ["Notch"] = "shape: a chevron's notch, a share of the height (U-KIT-HELPERS-2)",
                ["ChevronDepth"] = "shape: a chevron's thickness, a share of the height (U-KIT-HELPERS-2)",
                ["CheckSize"] = "shape: the arrival check's size, a share of the height (U-KIT-HELPERS-2)",
                ["CheckFrom"] = "shape: the arrival check starts above the head, a share of the height (U-KIT-HELPERS-2)",
                ["HeadClear"] = "geometry: a run leading away clears this many heights of head as seen from the eye (over the view's drop) (U-KIT-HELPERS-2)",
                ["BodyClear"] = "geometry: and past the body's far side, a share of the height (U-KIT-HELPERS-2)",
                ["LeastDrop"] = "geometry: the least view drop (sine) the run start reads, so a level view keeps the run near (U-KIT-HELPERS-2)",
                ["DropStep"] = "geometry: the view drop rounded to this step, so the mesh rebuilds only when it moves (U-KIT-HELPERS-2)",
                ["FloorRead"] = "geometry: a run leading away is drawn this many heights long in the view's depth over its drop, so it reads as big as a sideways run (U-WC2-8i)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsMoveArrows.cs"] = new()
            {
                ["Gap"] = "shape: the decided H6 gap off the piece's edge, a share of the token tube --ts-cmp-gizmo-tube (U-KIT-HELPERS-2)",
                ["HeadWide"] = "shape: the head width, a share of the tube (U-KIT-HELPERS-2)",
                ["HeadLong"] = "shape: the head length, a share of the arrow length (U-KIT-HELPERS-2)",
                ["Depth"] = "shape: the extrusion depth, a share of the tube (U-KIT-HELPERS-2)",
                ["PushStep"] = "geometry: an arrow over a control moves out this share of its length per step (U-KIT-HELPERS-2)",
                ["PushMost"] = "geometry: at most this many steps out (four arrow lengths: past a control row under the piece) (U-KIT-HELPERS-2)",
                ["X"] = "index: the x axis (U-KIT-HELPERS-2)",
                ["Y"] = "index: the y axis (U-KIT-HELPERS-2)",
                ["Z"] = "index: the z axis (U-KIT-HELPERS-2)",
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
                ["CornerKeep"] = "shape: the share of the bar's corner kept beside a cradle (NB-101; KIT-U4A)",
                ["CornerRoom"] = "shape: the share of the room a kept corner may take (NB-101; KIT-U4A)",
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
                ["Settle"] = "motion: the fly-in's share spent settling, then the click's small bump (H13, U-KIT-HELPERS-4)",
                ["Still"] = "contract: the still phase, scale 1, alpha 1, no run, no breath (H13, U-KIT-HELPERS-4)",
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
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/GlintRule.cs"] = new()
            {
                ["PoolStops"] = "shape: the .sglow pool's radial fade (closest-side, colour to transparent; kit_types.html l.199; U-CL KIT-U2)",
                ["StreakStops"] = "shape: the V8 mock's streak gradient stops (glints(), AT-236)",
                ["StarStops"] = "shape: the V8 mock's corner-star gradient stops (glints(), AT-236)",
                ["DiagonalStops"] = "shape: the V8 mock's diagonal streak stops (glints(), AT-236)",
                ["Root2"] = "geometry: the square root of 2",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/LineRule.cs"] = new()
            {
                ["SmallFace"] = "shape: handsDemo's small face (w < 60 takes the small hand width, --ts-hand-small; kit_types.html l.825; U-CL KIT-U2)",
            },
            ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryLevels.cs"] = new()
            {
                ["Width"] = "layout: the demo phone's 390 x 844 pt (the mockup's frame, G-W; U-CL KIT-U2)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandShapeRule.cs"] = new()
            {
                ["Tau"] = "shape: a turn in radians",
                ["BalloonPear"] = "shape: the balloon outline's pear (the hand path's own geometry)",
                ["BalloonNeck"] = "shape: the balloon's neck width share (U4B teardrop)",
                ["BalloonDrop"] = "shape: how far the balloon's lower half drops to its point (U4B teardrop)",
                ["BalloonDropPow"] = "shape: the drop's curve (U4B teardrop)",
                ["BalloonCrown"] = "shape: how much taller the balloon's dome is than wide (U4B: the pear top narrower)",
                ["RadialRings"] = "shape: the round volume's ring count (tessellation)",
                ["RadialInner"] = "shape: the innermost ring's scale",
                ["RadialHigh"] = "shape: the volume centre's height share",
                ["RadialLeft"] = "shape: the volume centre's left share",
                ["RadialNeck"] = "shape: the neck share the rings leave out",
                ["steps"] = "shape: a curve's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandShape.cs"] = new()
            {
                ["Turn"] = "shape: the hand shape's own geometry (the turn, the main wave's share, the small-side scale 110 like brushPath, its floor, the corner share and cap, the warp band and its share of the side); the amounts are --ts-hand-shape-* (U-CL KIT-FIX)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/HandPenRule.cs"] = new()
            {
                ["Wave1"] = "shape: the Lab brushPath's own waves (wobble sin 3/8/19 at .55/.3/.15, width sin 2/11; kit_types.html l.748; the widths are --ts-hand-*; U-CL KIT-U2)",
                ["SmallSide"] = "shape: brushPath's wobble scale (AMP = wobble x max(.35, min(1, side/110))), its turn 6.28, and the --ts-hand-soft blur drawn as one 35 % feather (the blur's mesh form; U-CL KIT-U2)",
                ["BendFrom"] = "shape: how far the outline's own normal must turn to count as a rounded corner (the pen's own geometry)",
                ["SeamLift"] = "shape: how far the seam's overrun lifts off the line, in line widths",
                ["EndShare"] = "shape: how much of the open line's length its ends taper over (the pen's own geometry, AT-214)",
                ["EndThin"] = "shape: the open line's width at its very ends, a share of its pressed width (AT-214)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs"] = new()
            {
                ["RecheckMs"] = "behaviour: how often a bar whose fade auto switched off looks again for scroll content added later (time, not a look; U-KIT-TOPBAR-C)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TopBarRule.cs"] = new()
            {
                ["Steps"] = "geometry: the stops a painted band samples its curve at (smoothness of the fade, no look value; U-KIT-TOPBAR-C)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/LiveStateRule.cs"] = new()
            {
                ["ClockFps"] = "behaviour: the light's clock rate (frames, not a look)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/LiveGroundRule.cs"] = new()
            {
                ["Lights"] = "behaviour: the ground's two forms' ids (Lights 0, Cloud 1; --ts-live-ground picks one)",
                ["Round"] = "shape: a blob's round corners (every radius half its side)",
                ["LightBlobs"] = "shape + motion: the V11 ground's lights, their boxes and drift keyframes from the approved mockup (AT-247); the colours are tokens",
                ["CloudBlobs"] = "shape + motion: the V11 ground's cloud (Playful dark), its boxes and drift keyframes from the approved mockup (AT-247); the colours are tokens",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs"] = new()
            {
                ["Res"] = "behaviour: the blobs' bake resolution (pixels per point), not a look",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs"] = new()
            {
                ["TickMs"] = "behaviour: the light's tick (33 ms, the clock)",
                ["MeshBase"] = "shape: the mesh's base a material paints over (UITK makes no mesh without a background, U-DC12)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/ItemFullRule.cs"] = new()
            {
                ["DefaultControlsS"] = "behaviour: full view's commands stay 2 s when the client hands no seconds (Media hands its 1.2.9 row; U-KIT-ITEM)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/ItemSeeThroughRule.cs"] = new()
            {
                ["Again"] = "behaviour: See through's second tap goes to 100 % (MD-321; U-WC2-6b)",
                ["IdleS"] = "behaviour: the ruler folds to the key after 4 s untouched (MD-321; U-WC2-6b)",
                ["FirstDefault"] = "behaviour: the ruler's first value when the theme has no --ts-cmp-see-through (U-WC2-6b)",
                ["Off"] = "behaviour: closed, nothing through (U-WC2-6b)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs"] = new()
            {
                ["ClockMs"] = "behaviour: the item page's tick (100 ms, the full view's clock; U-KIT-ITEM)",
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
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SoftFill.cs"] = new()
            {
                ["Segments"] = "shape: a soft ellipse's tessellation steps",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs"] = new()
            {
                ["StateFade"] = "shape: the .slight line's gradient stops (transparent, 25 %, 50 %, 75 %, transparent; kit_types.html l.198; its colours are --ts-halo-state and --ts-glint-line; U-CL KIT-U2)",
                ["ArcSteps"] = "shape: the disc arc's tessellation steps (U-CL KIT-U2)",
                ["StrokeWidth"] = "shape: the V8 mock's hands() shine stroke (3 in its 32 pt box, scaled with it)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs"] = new()
            {
                ["Bands"] = "shape: the soft glow's raster steps",
                ["n"] = "shape: the ring's tessellation steps",
                ["LiveBands"] = "shape: the Live glow's raster steps (G-A: fine enough to show no ring seams)",
                ["RayFrom"] = "shape: the V11 mock's three CTA rays (its 22 pt box at the disc's top right, M4 18 L8 8 / M11 19 L17 11 / M3 11 L4 3)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/VolumeRule.cs"] = new()
            {
                ["Step"] = "shape: the volume's raster step",
                ["WarpPiece"] = "shape: the hand-shape warp's grid step (px) and the share of the top band's fade knee its content holds (U-CL KIT-FIX)",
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
            ["Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs"] = new()
            {
                ["ReachFrames"] = "behaviour: the frames a glide waits for the scroll's room to be laid out (U-CL A5)",
                ["LineSlack"] = "behaviour: the pixel a period's header may sit off the top and still be the one on top (U-CL C7)",
            },
            ["Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs"] = new()
            {
                ["DotInk"] = "shape: the ● glyph's ink share of its font size (the wall dot drawn at --ts-space-3, U-CL A5)",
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
                ["Assets/Framework/Card/Runtime/ArPlacement/Screen/PlacedModelChipView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/About/ActionsBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/FunFactBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeaderBlockView.cs"] = (5, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/HeroWordsOnPicture.cs"] = (1, "A6"),
                ["Assets/Framework/Card/Runtime/Blocks/About/ProcessStepsBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/PullQuoteBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/QuickFactsBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/RichTextBlockView.cs"] = (1, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/StatusBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/About/SwatchesBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Ar/ShowOnWallBlockView.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Community/FeedbackBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs"] = (4, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/GalleryBlockView.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/HotspotImageBlockView.cs"] = (4, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/VideoBlockView.cs"] = (1, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/VideoPanel.cs"] = (3, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Media/ZoomImageBlockView.cs"] = (2, "A10"),
                ["Assets/Framework/Card/Runtime/Blocks/Meta/SourcesBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs"] = (3, "A7"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/CollectBlockView.cs"] = (4, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs"] = (7, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Play/PollBlockView.cs"] = (4, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/ComparePointsBlockView.cs"] = (3, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/DialogueBlockView.cs"] = (4, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/PersonBlockView.cs"] = (3, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Stories/StoryChaptersBlockView.cs"] = (3, "A11"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/PracticalInfoBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/RelatedBlockView.cs"] = (2, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/TodayMapBlockView.cs"] = (4, "A9"),
                ["Assets/Framework/Card/Runtime/Blocks/Visit/WallLocatorBlockView.cs"] = (3, "A9"),
                ["Assets/Framework/Card/Runtime/Elements/CalloutElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/LineElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/ListElement.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/MediaFrame.cs"] = (2, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PageFootView.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PictureViewer.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/PullQuoteElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Elements/VideoElement.cs"] = (1, "A8"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/CardPagerView.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/FamilyPagerNavView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NavItems.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/NextUpNavView.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Navigation/Screen/ProgressMapNavView.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardImage.cs"] = (1, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CardTextView.cs"] = (4, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/CompactRowView.cs"] = (2, "A7"),
                ["Assets/Framework/Card/Runtime/Sheet/Screen/SectionOpenerView.cs"] = (2, "A7"),
                ["Assets/Framework/Find/Runtime/Screen/Filter/FilterTrayView.cs"] = (1, "A14"),
                ["Assets/Framework/Find/Runtime/Screen/Results/ResultsListView.cs"] = (1, "A14"),
                ["Assets/Framework/Guide/Runtime/Tour/Screen/GuideCardStrip.cs"] = (1, "A3"),
                ["Assets/Framework/WallTime/Runtime/Control/Screen/TimeControlView.cs"] = (2, "A13"),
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
                ["Assets/Framework/Card/Runtime/Sheet/Screen/OpenSectionView.cs"] = (3, "A7"),
                ["Assets/Framework/Find/Runtime/Screen/Minimap/MinimapView.cs"] = (7, "A14"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = (3, "A3"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/MascotJumpView.cs"] = (2, "A3"),
                ["Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs"] = (1, "A12"),
            },
            ["G-P"] = new()
            {
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs"] = (2, "A3"),
                ["Assets/Framework/Guide/Runtime/Mascot/Screen/MascotJumpView.cs"] = (2, "A3"),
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
                ["Assets/Framework/Wall/Runtime/Session/Screen/ArStatusPanelView.cs"] = (2, "A2"),
            },
            ["G-I"] = new()
            {
            },
            ["G-K"] = new()
            {
                ["Assets/Framework/Services/Runtime/Ui/Components/KitPaint.cs"] = (5, "A5 design pass: the kit's C# ink and edge writes (an ink; U-CL C8: an edge, its four sides: the Sub-row close's ring at the row's alpha), each client named in its header; the face left in U4B F"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs"] = (1, "A5 (U-KIT-SEP-1): the Tile line's mosaic strip is a white mask tinted by the line's ink token, which only C# can resolve per client"),
                ["Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs"] = (1, "A5 design pass (moved here from KitPaint in U4B F): a role button's computed face (ButtonStateRule hue x state from --ts-el-role-*) is painted by level 1, not by a component"),
            },
            ["G-T"] = new()
            {
                ["Assets/Framework/Services/LookKit/TileRow.cs"] = (4, "A6 (the part alphas and the paper: the card passes --ts-tile-*-alpha)"),
                ["Assets/Framework/Services/LookKit/Tone.cs"] = (1, "A6 (the tone's placeholder ink: the card's hero words pass theirs)"),
                ["Assets/Framework/Services/Runtime/Ui/Theme/Rules/GeneratedSheetSpec.cs"] = (4, "A1 (the entry sizes: --ts-entry-*, D-5, KIT-C2-24)"),
            },
        };
    }
}
