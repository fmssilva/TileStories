// The skin's option prints: each open world look, today and its options.
// On the Panorama wall, phone portrait, 4 looks (U-WC2-7): the frame (2 floats + the snapped, one chosen, bars and their tabs hidden, its light still at each piece's own place), ghost, shadow, move arrows, the panel's chevron at the edge and squeezed, See through, the trail at one moment (Flight.T), the figure's light;
// each option tried in memory (TokenTrial), the theme untouched, with a zoom on its part (.zoom.png); the decided parts (phone aid, Toward's light Ellipse | Rim, the carried piece's target and arrow, figure and pill, the lost wall's question, inert, the piece's controls); Playful light's dock card: today, a darker ink, a stronger tint (in memory). Prints (Explicit) → rounds/U-WC2-7/raw.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;
using Object = UnityEngine.Object;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class SkinPrintsSceneTests : PanoramaWorldFixture
    {
        private static (string, (string, float)[]) O(string name, params (string, float)[] values) => (name, values);

        public static readonly (string Part, (string Name, (string Token, float Value)[] Values)[] Options)[] Sheet =
        {
            ("frame", new[] { O("today"), O("o050", (PieceFrameRule.RunToken, 0.5f)), O("o012", (PieceFrameRule.RunToken, 0.12f)) }),
            ("ghost", new[] { O("today"), O("o080", (WorldPiece.GhostToken, 0.8f)), O("o015", (WorldPiece.GhostToken, 0.15f)) }),
            ("shadow", new[] { O("today"), O("o100", (PieceTransformRule.ShadowGrowToken, 1f)), O("o000", (PieceTransformRule.ShadowGrowToken, 0f)) }),
            ("arrows", new[] { O("today"), O("o090", (WorldPiece.GizmoAlphaToken, 0.9f)), O("o025", (WorldPiece.GizmoAlphaToken, 0.25f)) }),
            ("edge", new[] { O("today"), O("o085", (EdgeGuideRule.EdgeChevronToken, 0.85f)), O("o020", (EdgeGuideRule.EdgeChevronToken, 0.2f)) }),
            ("squeeze", new[] { O("today"), O("o090", (EdgeGuideRule.SqueezeMinToken, 0.9f)), O("o045", (EdgeGuideRule.SqueezeMinToken, 0.45f)) }),
            ("see", new[] { O("today"), O("o080", (ItemSeeThroughRule.FirstToken, 0.8f)), O("o020", (ItemSeeThroughRule.FirstToken, 0.2f)) }),
            ("trail", new[] { O("today"), O("o050", ("--ts-comet-glow-alpha", 0.5f), ("--ts-comet-glow-width", 4f)), O("o080", ("--ts-comet-glow-alpha", 0.8f), ("--ts-comet-glow-width", 6f)) }),
            ("figure", new[] { O("today"), O("o085", (HelperBody.LightToken, 0.85f)), O("o035", (HelperBody.LightToken, 0.35f)) }),
        };

        public static readonly string[] Decided = { "d1_phone_aid", "d2_light_ellipse", "d2_light_rim", "d3_carried", "d5_figure_pill", "d6_lost", "d7_inert", "d14_controls" };
        public const float TrailAt = 0.45f;

        private readonly List<string> _written = new();

        private static string Raw
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-7", "raw"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        private IEnumerator Print(string name, float settle, Func<Rect?> zoom = null)
        {
            yield return Wait(settle);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                File.WriteAllBytes(Path.Combine(Raw, name + ".png"), tex.EncodeToPNG());
                var r = zoom?.Invoke();
                if (r.HasValue)
                {
                    int x0 = Mathf.Clamp(Mathf.FloorToInt(r.Value.xMin), 0, tex.width - 2), y0 = Mathf.Clamp(Mathf.FloorToInt(r.Value.yMin), 0, tex.height - 2);
                    int x1 = Mathf.Clamp(Mathf.CeilToInt(r.Value.xMax), x0 + 2, tex.width), y1 = Mathf.Clamp(Mathf.CeilToInt(r.Value.yMax), y0 + 2, tex.height);
                    var crop = new Texture2D(x1 - x0, y1 - y0, TextureFormat.RGBA32, false);
                    crop.SetPixels(tex.GetPixels(x0, y0, x1 - x0, y1 - y0));
                    crop.Apply();
                    try { File.WriteAllBytes(Path.Combine(Raw, name + ".zoom.png"), crop.EncodeToPNG()); }
                    finally { Object.Destroy(crop); }
                }
            }
            finally { Object.Destroy(tex); }
            _written.Add(name);
        }

        private static Rect? Around(IEnumerable<Vector3> world, float pad = 0.35f, float least = 120f)
        {
            var cam = Camera.main;
            var seen = world.Select(w => cam.WorldToScreenPoint(w)).Where(s => s.z > 0f).ToList();
            if (seen.Count == 0) return null;
            float xMin = seen.Min(s => s.x), xMax = seen.Max(s => s.x), yMin = seen.Min(s => s.y), yMax = seen.Max(s => s.y);
            var c = new Vector2((xMin + xMax) / 2f, (yMin + yMax) / 2f);
            float half = Mathf.Max(least, Mathf.Max(xMax - xMin, yMax - yMin) * (1f + pad)) / 2f;
            return new Rect(c.x - half, c.y - half, 2f * half, 2f * half);
        }

        private static IEnumerable<Vector3> Corners(IEnumerable<WorldPiece> pieces) =>
            pieces.Where(p => p != null).SelectMany(p => p.Body.Body.GetComponentsInChildren<Renderer>()).SelectMany(r =>
            {
                var b = r.bounds;
                return new[] { b.min, b.max, new Vector3(b.min.x, b.max.y, b.min.z), new Vector3(b.max.x, b.min.y, b.max.z) };
            });

        private WallPanelView Panel => Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).FirstOrDefault(v => v != null && v.Placed);

        private IEnumerator Part(string part, string name, string look)
        {
            yield return Reset();
            string file = part + "_" + name + "__" + look;
            switch (part)
            {
                case "frame":
                {
                    var motion = (ThemeController.Motion, ThemeController.ReduceCut);
                    ThemeController.SetMotion(MotionLevel.Reduced, false);
                    try
                    {
                        SkinDemo.Show(_session, SkinDemo.Part.Frame);
                        yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && !p.Settling), 8f);
                        var pieces = WorldStatesDemo.AtOncePieces.Where(p => p != null).ToList();
                        Assert.AreEqual(3, pieces.Count, look + ": the snapped piece and 2 floats");
                        foreach (var p in pieces) { p.FoldBar(false); p.CloseGizmo(); p.View.Commands.style.visibility = Visibility.Hidden; }
                        yield return Print(file, 1.2f, () => Around(Corners(pieces), 0.15f));
                        foreach (var p in pieces) if (p != null) p.View.Commands.style.visibility = StyleKeyword.Null;
                    }
                    finally { ThemeController.SetMotion(motion.Motion, motion.ReduceCut); }
                    break;
                }
                case "ghost":
                case "shadow":
                case "arrows":
                {
                    var piece = SkinDemo.Show(_session, part == "ghost" ? SkinDemo.Part.Ghost : part == "shadow" ? SkinDemo.Part.Shadow : SkinDemo.Part.Arrows).FirstOrDefault();
                    Assert.IsNotNull(piece, look + ": a handled piece");
                    yield return Until(() => piece == null || piece.IsSnapped || piece.Gizmo != null && piece.GizmoOpen, 6f);
                    yield return Wait(1f);
                    if (part != "arrows") { piece.CloseGizmo(); piece.FoldBar(false); }
                    else if (!piece.GizmoOpen) piece.OpenGizmo();
                    yield return Print(file, 0.8f, () => Around(Corners(new[] { piece }), part == "arrows" ? 1.6f : 0.9f, 160f));
                    break;
                }
                case "edge":
                case "squeeze":
                {
                    SkinDemo.Show(_session, part == "edge" ? SkinDemo.Part.Edge : SkinDemo.Part.Squeeze);
                    var want = part == "edge" ? EdgeStage.Edge : EdgeStage.Squeeze;
                    yield return Until(() => Panel != null && Panel.Guide != null && Panel.Guide.Stage == want, 4f);
                    Assert.AreEqual(want, Panel?.Guide?.Stage, look + ": the panel's place off the screen by " + Panel?.Guide?.OffM.ToString("F2") + " m");
                    yield return Print(file, 1f, () =>
                    {
                        var b = Panel.Box;
                        return new Rect((float)b.X - 30f, UnityEngine.Screen.height - (float)(b.Y + b.H) - 30f, UnityEngine.Screen.width - (float)b.X + 30f, (float)b.H + 60f);
                    });
                    break;
                }
                case "see":
                {
                    SkinDemo.Show(_session, SkinDemo.Part.SeeThrough);
                    Assert.IsNotNull(SeeThroughDemo.Open, look + ": a picture seen through on the place's spot");
                    yield return Print(file, 1.2f, () => Around(Layer.Sights.FirstOrDefault()?.Corners ?? new Vector3[0], 0.3f));
                    SeeThroughDemo.Close();
                    break;
                }
                case "trail":
                {
                    WorldPiece flying = null;
                    for (int tries = 0; tries < 3 && (flying == null || !flying.Flying); tries++)
                    {
                        if (tries > 0) yield return Reset();
                        flying = SkinDemo.Show(_session, SkinDemo.Part.Trail).FirstOrDefault();
                        Assert.IsNotNull(flying, look + ": a piece laid");
                        yield return Until(() => flying == null || !flying.Flying && flying.IsSnapped || flying.Flying && flying.Flight.T >= TrailAt, 3f);
                    }
                    Assert.IsTrue(flying != null && flying.Flying, look + " " + name + ": caught in flight at " + TrailAt + " (3 tries)");
                    yield return Print(file, 0f, () => Around(Corners(new[] { flying }), 2.2f, 200f));
                    break;
                }
                case "figure":
                {
                    SkinDemo.Show(_session, SkinDemo.Part.Figure);
                    yield return Until(() => Layer.Standing.Lead?.View.Figure != null && Layer.Standing.Lead.View.Figure.Drawn, 5f);
                    Assert.IsNotNull(Layer.Standing.Lead?.View.Figure, look + ": the visitor figure");
                    yield return Print(file, 0.8f, () => new Rect(0f, 80f, UnityEngine.Screen.width, UnityEngine.Screen.height * 0.4f));
                    break;
                }
            }
        }

        private IEnumerator Toward(string light, string file)
        {
            yield return Reset();
            WorldStatesDemo.Look(_session, Layer.Place(Place), Place, DemoView.Front, widthM: 0.7f);
            yield return Wait(0.3f);
            var far = WorldStatesDemo.FarOff(_session);
            Assert.IsNotNull(far, "precondition: a place off screen");
            Layer.Chosen.Show(far.PoiId, () => ChosenPlaceGuide.MarkerBox(far));
            HelperHandle live = null;
            yield return Until(() => (live = Helpers.Live.FirstOrDefault(h => !h.Disposed && h.Kind == HelperKind.Toward && h.Owner is ChosenPlaceGuide)) != null
                && live.Part<EdgeIndicatorView>() != null && live.Part<EdgeIndicatorView>().Side != EdgeSide.None);
            Assert.IsNotNull(live, file + ": Toward shown");
            live.EdgeLight = light;
            yield return Print(file, 1f);
            Layer.Chosen.Clear();
        }

        private IEnumerator Decide(string what, string look)
        {
            yield return Reset();
            string file = what + "__" + look;
            string place = Place;
            switch (what)
            {
                case "d1_phone_aid":
                {
                    var laid = WorldStatesDemo.Placing(_session, place);
                    WorldStatesDemo.Look(_session, Layer.Place(place), place, DemoView.Front, widthM: 0.7f);
                    yield return Until(() => laid == null || laid.IsSnapped, 5f);
                    Assert.IsTrue(WorldStatesDemo.TurnAway(_session, true), "the phone turned off the place");
                    yield return Print(file, 1.5f);
                    WorldStatesDemo.TurnAway(_session, false);
                    break;
                }
                case "d2_light_ellipse": yield return Toward(HelperLookRule.Ellipse, file); break;
                case "d2_light_rim": yield return Toward(HelperLookRule.Rim, file); break;
                case "d3_carried":
                    WorldStatesDemo.Show(_session, PlaceState.Placing, place);
                    yield return Print(file, 0.6f);
                    break;
                case "d5_figure_pill":
                    WorldStatesDemo.Walk(_session, WorldStatesDemo.VisitorStep.Left, place);
                    yield return Until(() => Layer.Standing.Lead?.View.Figure != null && Layer.Standing.Lead.View.Figure.Drawn, 5f);
                    yield return Print(file, 0.8f);
                    break;
                case "d6_lost":
                    WorldStatesDemo.OffWall(_session, WorldStatesDemo.OffWallStage.Start, place);
                    yield return Wait(0.6f);
                    WorldStatesDemo.OffWall(_session, WorldStatesDemo.OffWallStage.Lost, place);
                    yield return Print(file, 1.5f);
                    WorldStatesDemo.OffWall(_session, WorldStatesDemo.OffWallStage.Away, place);
                    break;
                case "d7_inert":
                {
                    var laid = WorldStatesDemo.Placing(_session, place);
                    WorldStatesDemo.Look(_session, Layer.Place(place), place, DemoView.Front, widthM: 0.7f);
                    yield return Until(() => laid == null || laid.IsSnapped, 5f);
                    yield return Wait(0.6f);
                    laid?.FoldBar(false);
                    using (Layer.Hold())
                    {
                        Assert.IsTrue(Layer.Inert, "the layer inert");
                        yield return Print(file, 0.6f);
                    }
                    break;
                }
                case "d14_controls":
                {
                    var piece = WorldStatesDemo.Handling(_session, DemoView.Front, false, place);
                    yield return Until(() => piece == null || piece.IsSnapped, 5f);
                    piece?.CloseGizmo();
                    piece?.OpenBar();
                    yield return Print(file, 0.8f);
                    break;
                }
            }
        }

        [UnityTest, Explicit("prints"), Timeout(1800000)]
        public IEnumerator Prints_TheSkinSheet_FourLooks_TodayAndTheOptions() => Prints(Sheet.Select(s => s.Part).ToArray());

        [UnityTest, Explicit("prints"), Timeout(600000)]
        public IEnumerator Prints_OnePart([Values("frame", "ghost", "shadow", "arrows", "edge", "squeeze", "see", "trail", "figure")] string part) => Prints(part);

        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_TheDecidedParts_FourLooks()
        {
            _written.Clear();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Wait(0.3f);
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    foreach (string what in Decided) yield return Decide(what, theme + "_" + mode);
                }
            }
            Assert.AreEqual(Looks.Length * Decided.Length, _written.Count, string.Join(" ", _written));
        }

        public static readonly string[] Contrast = { "today", "ink", "tint" };
        public const float InkDarker = 0.6f, TintMore = 0.55f;

        [UnityTest, Explicit("prints"), Timeout(300000)]
        public IEnumerator Prints_PlayfulLight_TheDockCardsContrast()
        {
            _written.Clear();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme("playful");
                ThemeController.SetMode("light");
                foreach (string option in Contrast)
                {
                    yield return Reset();
                    var piece = WorldStatesDemo.Handling(_session, DemoView.Front, false, Place);
                    yield return Until(() => piece == null || piece.IsSnapped, 5f);
                    piece?.FoldBar(false);
                    yield return Wait(0.4f);
                    var dock = WorldStatesDemo.DemoDock;
                    Assert.IsNotNull(dock, "the dock's card");
                    if (option == "ink")
                        foreach (var text in dock.Query<TextElement>().ToList()) text.style.color = Color.Lerp(text.resolvedStyle.color, Color.black, InkDarker);
                    if (option == "tint")
                    {
                        Color tint = default;
                        Assert.IsTrue(ThemeController.TryResolverFor(dock, out var theme) && (theme.TryColour("--ts-glass-tint", out tint) || theme.TryColour("--ts-surf-glass-tint", out tint) || theme.TryColour("--ts-field-raised", out tint)), "the look's glass tint");
                        tint.a = TintMore;
                        var veil = new VisualElement { name = "skin-tint-trial", pickingMode = PickingMode.Ignore };
                        veil.style.position = Position.Absolute;
                        veil.style.left = veil.style.right = veil.style.top = veil.style.bottom = 0f;
                        veil.style.backgroundColor = tint;
                        foreach (var corner in new System.Action<StyleLength>[] { v => veil.style.borderTopLeftRadius = v, v => veil.style.borderTopRightRadius = v, v => veil.style.borderBottomLeftRadius = v, v => veil.style.borderBottomRightRadius = v })
                            corner(dock.resolvedStyle.borderTopLeftRadius);
                        dock.Insert(0, veil);
                    }
                    var box = dock.worldBound;
                    yield return Print("contrast_" + option + "__playful_light", 0.4f, () => new Rect(box.x - 8f, UnityEngine.Screen.height - box.yMax - 8f, box.width + 16f, box.height + 16f));
                }
            }
            Assert.AreEqual(Contrast.Length, _written.Count, string.Join(" ", _written));
        }

        private IEnumerator Prints(params string[] parts)
        {
            _written.Clear();
            var sheet = Sheet.Where(s => parts.Contains(s.Part)).ToArray();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Wait(0.3f);
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    string look = theme + "_" + mode;
                    foreach (var (part, options) in sheet)
                        foreach (var (name, values) in options)
                            using (new TokenTrial(values))
                                yield return Part(part, name, look);
                }
            }
            Assert.AreEqual(Looks.Length * sheet.Sum(s => s.Options.Length), _written.Count, string.Join(" ", _written));
        }
    }
}
