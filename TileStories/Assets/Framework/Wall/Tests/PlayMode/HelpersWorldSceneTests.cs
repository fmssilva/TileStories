// The 3D helpers on the Panorama stage: drawn, seated, on screen.
// Pointers (8 ways), the visitor figure (5 ways, arrival, S/M/L), the move arrows (head-on, 45°): each drawn at its row's order; the figure's feet in the free area, each chevron seen clear of the
// figure, rows and buttons; the move arrows clear of every shown button, the place's leader line hidden; Toward inside the free area, its glow centred on the run glued to the camera edge, the run lit from Toward's floor to full and ≥ 3:1 on the wall behind, the light the run's gold, under the screen UI; cost per family. Prints (Explicit): 4 looks → rounds/U-KIT-HELPERS-2; the wall highlight's moments → rounds/U-KIT-HELPERS-4.
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class HelpersWorldSceneTests : PanoramaWorldFixture
    {
        private static string Evidence
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-2"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        [UnityTearDown]
        public IEnumerator Clear()
        {
            HelpersWorldDemo.Pin = null;
            HelpersWorldDemo.Clear();
            yield return null;
        }

        private static IEnumerable<HelperHandle> Demo => HelpersWorldDemo.Handles.Where(h => !h.Disposed);

        private static void AssertSeated(HelperHandle h, WorldLayerId row, string what)
        {
            Assert.IsTrue(h.InWorld && h.Body.Drawn, what + ": drawn");
            var r = h.Body.Seen;
            Assert.IsTrue(r.TryGetComponent(out WorldLayerTag tag), what + ": tagged");
            Assert.AreEqual(row, tag.Layer, what + ": in its row");
            Assert.AreEqual(tag.Order(tag.OfRenderer), r.sortingOrder, what + ": at its seat's order");
        }

        private static Vector2 OnScreenPt(Vector3 world) => ScreenFrame.Of(Camera.main).ToPt(WorldLayer.OnScreenPx(Camera.main, world));

        private static Rect OnScreen(IEnumerable<Vector3> corners)
        {
            var pts = corners.Select(OnScreenPt).ToList();
            return Rect.MinMaxRect(pts.Min(p => p.x), pts.Min(p => p.y), pts.Max(p => p.x), pts.Max(p => p.y));
        }

        public static List<(string Name, Rect Box)> ShownButtons()
        {
            var o = new List<(string, Rect)>();
            string inDoc = "";
            void Walk(UnityEngine.UIElements.VisualElement e)
            {
                if (e.resolvedStyle.display == UnityEngine.UIElements.DisplayStyle.None || e.resolvedStyle.visibility == UnityEngine.UIElements.Visibility.Hidden || e.resolvedStyle.opacity <= 0.01f) return;
                if ((e is TsIconButton || e is TsButton) && e.worldBound.width > 0f) { o.Add((inDoc + "/" + (e.parent != null ? e.parent.name + "/" : "") + e.name, e.worldBound)); return; }
                for (int i = 0; i < e.childCount; i++) Walk(e[i]);
            }
            foreach (var doc in Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None))
                if (doc.isActiveAndEnabled && doc.rootVisualElement != null)
                {
                    inDoc = doc.name;
                    Walk(doc.rootVisualElement);
                }
            return o;
        }

        [UnityTest]
        public IEnumerator EachFamily_IsDrawn_InItsRow_OnScreen()
        {
            var pointers = HelpersWorldDemo.Pointers(_session);
            for (int i = 0; i < 4; i++) yield return null;
            Assert.AreEqual(HelpersWorldDemo.Ways.Length, pointers.Count, "a pointer for each of the 8 ways");
            foreach (var p in pointers)
            {
                AssertSeated(p, WorldLayerId.Helpers3D, "pointer");
                var arrow = p.Body3D<TsHelperArrow>();
                Assert.AreEqual(2, arrow.Copies, "2 echo copies behind the arrow");
                Assert.LessOrEqual(Vector3.Angle(arrow.Facing, Camera.main.transform.position - arrow.Body.transform.position), 60.5f, "its wide face toward the camera (toward and away: leaned 30°)");
            }

            var frame = ScreenFrame.Of(Camera.main);
            var area = Layer.FreeArea(frame);
            foreach (var walk in HelpersWorldDemo.Walks)
            {
                var h = HelpersWorldDemo.Figure(_session, walk.Way);
                for (int i = 0; i < 3; i++) yield return null;
                AssertSeated(h, WorldLayerId.Helpers3D, "figure " + walk.Name);
                var figure = h.Body3D<TsHelperFigure>();
                var feet = OnScreenPt(figure.Body.transform.position);
                Assert.That(feet.x, Is.InRange((float)area.L, (float)(area.L + area.W)), walk.Name + ": the feet inside the free area");
                Assert.That(feet.y, Is.InRange((float)(area.T + area.H * 0.5), (float)(area.T + area.H)), walk.Name + ": at its foot");
                Assert.AreEqual(0f, Vector3.Dot(figure.Way.normalized, Vector3.up), 1e-3f, walk.Name + ": the way on the floor");
                var body = OnScreen(figure.FigureCorners);
                var keep = Layer.ScreenObstacles().Select(r => ("row", r)).Concat(ShownButtons()).ToList();
                for (int c = 0; c < figure.Run; c++)
                {
                    var box = OnScreen(figure.RunCorners(c));
                    string what = walk.Name + " chevron " + c + " " + box;
                    UnityEngine.Debug.Log("[helpers] " + what + " figure " + body);
                    Assert.IsFalse(box.Overlaps(body), what + ": seen clear of the figure " + body);
                    foreach (var (name, r) in keep) Assert.IsFalse(box.Overlaps(r), what + ": clear of " + name + " " + r);
                    Assert.GreaterOrEqual(Mathf.Max(box.width, box.height), figure.HeightPt * 0.4f, what + ": big enough to read");
                    Assert.GreaterOrEqual(Mathf.Min(box.width, box.height), figure.HeightPt * 0.12f, what + ": not a sliver");
                }
            }

            var piece = WorldStatesDemo.Handling(_session, DemoView.Front, arrows: true);
            yield return Until(() => Helpers.Live.Any(x => x.Kind == HelperKind.Move && x.InWorld && x.Body.Drawn));
            Assert.IsNotNull(piece, "precondition: a piece in hand");
            var move = Helpers.Live.Single(x => x.Kind == HelperKind.Move);
            AssertSeated(move, WorldLayerId.PieceControls, "move arrows");
            Assert.IsTrue(move.Body3D<TsMoveArrows>().Snapped, "head-on: the z axis snapped to the diagonal");
            yield return Wait(0.6f);
            var buttons = ShownButtons();
            Assert.IsTrue(buttons.Any(b => b.Name.EndsWith("/piece-move")), "precondition: the piece's controls shown");
            float wide = KitTheme.Number(TsMoveArrows.TubeToken) * TsMoveArrows.HeadWide / 2f;
            foreach (var a in move.Body3D<TsMoveArrows>().Arrows.Where(a => a.Axis != TsMoveArrows.Z))
            {
                Vector2 p = OnScreenPt(a.From), q = OnScreenPt(a.To);
                var box = Rect.MinMaxRect(Mathf.Min(p.x, q.x) - wide, Mathf.Min(p.y, q.y) - wide, Mathf.Max(p.x, q.x) + wide, Mathf.Max(p.y, q.y) + wide);
                foreach (var (name, r) in buttons) Assert.IsFalse(box.Overlaps(r), "move arrow " + a.Axis + " " + box + ": clear of " + name + " " + r + " (the arrows avoid: " + string.Join(" ", piece.Gizmo.Controls) + ")");
            }
            var place = _session.SpawnedMarkers.SingleOrDefault(m => m != null && m.PoiId == piece.Group.PoiId);
            Assert.IsNotNull(place, "precondition: the piece's place marker");
            Assert.IsTrue(place.LeaderHidden, "the piece in hand: its place's leader line hidden");
            Assert.IsFalse(place.TryGetComponent(out MarkerLeaderLine line) && line.IsShown, "and not drawn");
            var strays = WorldLayerCensusTests.Strays(_session, out _, _backdrop.Root);
            Assert.IsEmpty(strays, string.Join("\n", strays));

            WorldStatesDemo.Reset(_session);
            HelpersWorldDemo.Frame(_session, Layer);
            yield return Wait(0.4f);
            Assert.IsFalse(place.LeaderHidden, "put back: the leader line may show again");
            var far = WorldStatesDemo.FarOff(_session);
            Assert.IsNotNull(far, "precondition: a place off screen");
            Layer.Chosen.Show(far.PoiId, () => ChosenPlaceGuide.MarkerBox(far));
            yield return Wait(1f);
            var edge = Helpers.Live.Where(x => x.Owner is ChosenPlaceGuide && x.Kind == HelperKind.Toward).Select(x => x.Part<EdgeIndicatorView>()).Single();
            Assert.AreNotEqual(EdgeSide.None, edge.Side, "Toward: shown");
            Assert.IsTrue(edge.Area.HasValue, "Toward: given the camera's free area");
            var free = edge.Area.Value;
            Assert.That(edge.ChevronAt.x, Is.InRange(free.xMin, free.xMax), "Toward: the chevron at the free area's edge, inside it");
            Assert.That(edge.ChevronAt.y, Is.InRange(free.yMin, free.yMax), "Toward: inside the free area");
            Assert.GreaterOrEqual(edge.ChevronGold.a, 0.99f, "Toward: the gold chevron");
            Layer.Chosen.Clear();
        }

        [UnityTest]
        public IEnumerator Toward_GlowCentredOnTheRun_TheRunLit_AtTheCameraEdge_UnderTheScreenUi()
        {
            WorldStatesDemo.Reset(_session);
            HelpersWorldDemo.Frame(_session, Layer);
            yield return Wait(0.4f);
            var far = WorldStatesDemo.FarOff(_session);
            Assert.IsNotNull(far, "precondition: a place off screen");
            Layer.Chosen.Show(far.PoiId, () => ChosenPlaceGuide.MarkerBox(far));
            yield return Wait(1f);
            var edge = Helpers.Live.Where(x => x.Owner is ChosenPlaceGuide && x.Kind == HelperKind.Toward).Select(x => x.Part<EdgeIndicatorView>()).Single();
            Assert.AreNotEqual(EdgeSide.None, edge.Side, "Toward: shown");
            Assert.IsTrue(edge.Area.HasValue, "Toward: given the camera's free area");
            var free = edge.Area.Value;
            var mid = Vector2.zero;
            for (int i = 0; i < edge.RunLength; i++) mid += edge.RunAt(i);
            mid /= edge.RunLength;
            Assert.Less(Vector2.Distance(edge.GlowCentre, mid), 0.5f, "the glow centred on the run's middle: " + edge.GlowCentre + " vs " + mid);
            Assert.Less(Mathf.Abs(edge.GlowColour.r - edge.ChevronGold.r) + Mathf.Abs(edge.GlowColour.g - edge.ChevronGold.g) + Mathf.Abs(edge.GlowColour.b - edge.ChevronGold.b), 0.02f,
                "the edge light is the run's gold (" + EdgeIndicatorView.GlowLightToken + "): " + edge.GlowColour + " vs " + edge.ChevronGold);
            float inset = Mathf.Max(edge.ChevronSize / 2f, edge.RunHalf) + KitTheme.Number("--ts-edge-chevron-inset");
            float fromEdge = edge.Side switch
            {
                EdgeSide.Left => edge.ChevronAt.x - free.xMin,
                EdgeSide.Right => free.xMax - edge.ChevronAt.x,
                EdgeSide.Top => edge.ChevronAt.y - free.yMin,
                _ => free.yMax - edge.ChevronAt.y,
            };
            Assert.AreEqual(inset, fromEdge, 1f, "the run glued to the camera area's " + edge.Side + " edge");
            float low = 1f, high = 0f;
            for (int f = 0; f < 120; f++)
            {
                yield return null;
                for (int i = 0; i < edge.RunLength; i++)
                {
                    float a = edge.Run[i].resolvedStyle.opacity;
                    low = Mathf.Min(low, a);
                    high = Mathf.Max(high, a);
                }
            }
            TestContext.Out.WriteLine("Toward run opacity " + low.ToString("F2", CultureInfo.InvariantCulture) + "-" + high.ToString("F2", CultureInfo.InvariantCulture)
                + ", stage chevron " + edge.ChevronAlpha.ToString("F2", CultureInfo.InvariantCulture) + ", glow " + edge.GlowAlpha.ToString("F2", CultureInfo.InvariantCulture));
            Assert.GreaterOrEqual(low, (float)Helpers.TowardLow - 0.01f, "the run never fades below Toward's floor (--ts-cmp-helper-toward-low)");
            Assert.GreaterOrEqual(high, 0.99f, "each chevron lights fully in its turn");
            yield return RunContrast(edge, low);
            var docs = Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None).Where(d => d.isActiveAndEnabled && d.panelSettings != null).ToList();
            var own = docs.First(d => d.rootVisualElement?.panel == edge.panel);
            foreach (var d in docs.Where(d => d.panelSettings != own.panelSettings))
                Assert.LessOrEqual(own.panelSettings.sortingOrder, d.panelSettings.sortingOrder, "the glow under the screen UI (" + d.name + ")");
            Layer.Chosen.Clear();
        }

        private static IEnumerator RunContrast(EdgeIndicatorView edge, float low)
        {
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                Color ink = default;
                Assert.IsTrue(ThemeController.TryResolverFor(edge, out var theme) && theme.TryColour(EdgeIndicatorView.RunInkToken, out ink), "the run's ink");
                float scale = shot.width / edge.panel.visualTree.layout.width, r = EdgeIndicatorView.RunChevron * 0.8f, worst = float.MaxValue;
                string at = "";
                Color Over(Color c, Color bg) => Color.Lerp(bg, new Color(c.r, c.g, c.b, 1f), low * c.a);
                for (int i = 0; i < edge.RunLength; i++)
                    for (int k = 0; k < 8; k++)
                    {
                        var dir = new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f));
                        if (Mathf.Abs(Vector2.Dot(dir, edge.Toward)) > 0.7f) continue;
                        var p = UnityEngine.UIElements.VisualElementExtensions.LocalToWorld(edge, edge.RunAt(i) + dir * r);
                        if (edge.Area is Rect free && !free.Contains(edge.RunAt(i) + dir * r)) continue;
                        int x = Mathf.Clamp(Mathf.FloorToInt(p.x * scale), 0, shot.width - 1), y = Mathf.Clamp(shot.height - 1 - Mathf.FloorToInt(p.y * scale), 0, shot.height - 1);
                        var bg = shot.GetPixel(x, y);
                        float ratio = Mathf.Max(UIAccessibility.ContrastRatio(Over(edge.ChevronGold, bg), bg), UIAccessibility.ContrastRatio(Over(ink, bg), bg));
                        if (ratio < worst) { worst = ratio; at = "chevron " + i + " over " + (Color32)bg; }
                    }
                TestContext.Out.WriteLine("Toward run vs the wall behind, worst " + worst.ToString("F2", CultureInfo.InvariantCulture) + ":1 at opacity " + low.ToString("F2", CultureInfo.InvariantCulture) + " (" + at + ")");
                Assert.GreaterOrEqual(worst, EdgeIndicatorView.ContrastMin, "the run reads on the wall behind it at its faintest: " + at);
            }
            finally { Object.Destroy(shot); }
        }

        private static IEnumerator Cost(string family, List<string> lines)
        {
            yield return Wait(1f);
            var clock = Stopwatch.StartNew();
            const int frames = 120;
            for (int f = 0; f < frames; f++) yield return null;
            double ms = clock.Elapsed.TotalMilliseconds / frames;
            int batches = 0;
#if UNITY_EDITOR
            batches = UnityEditor.UnityStats.batches;
#endif
            lines.Add(family + ": " + ms.ToString("F2", CultureInfo.InvariantCulture) + " ms/frame, " + batches + " batches (Editor Play Mode)");
        }

        [UnityTest]
        public IEnumerator TheFrameCost_PerFamily_IsWritten()
        {
            var lines = new List<string>();
            yield return Cost("stage, no helper", lines);
            HelpersWorldDemo.Pointers(_session);
            yield return Cost("8 pointer arrows", lines);
            HelpersWorldDemo.Figure(_session, HelpersWorldDemo.Walks[2].Way);
            yield return Cost("visitor figure", lines);
            HelpersWorldDemo.Clear();
            WorldStatesDemo.Handling(_session, DemoView.Front, arrows: true);
            yield return Until(() => Helpers.Live.Any(x => x.Kind == HelperKind.Move && x.InWorld && x.Body.Drawn));
            yield return Wait(1.5f);
            yield return Cost("piece in hand, move arrows (settled)", lines);
            File.WriteAllText(Path.Combine(Evidence, "frame_cost.txt"), string.Join("\n", lines) + "\n");
            UnityEngine.Debug.Log(string.Join("\n", lines));
        }

        private static IEnumerator Shot(string name, List<string> written)
        {
            yield return Wait(0.6f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Evidence, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            written.Add(name);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_WallHighlight_FlyRunBreathe_FourLooks()
        {
            string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-4"));
            Directory.CreateDirectory(to);
            int n = 0;
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Reset();
                foreach (var (moment, at) in new[] { ("fly", 0.16), ("run", 0.9), ("breathe", 2.5) })
                {
                    HelpersWorldDemo.Pin = at;
                    var h = HelpersWorldDemo.Highlight(_session);
                    Assert.IsNotNull(h?.Body3D<WallHighlightView>(), "the wall highlight on the stage");
                    yield return Wait(0.6f);
                    yield return new WaitForEndOfFrame();
                    var tex = ScreenCapture.CaptureScreenshotAsTexture();
                    try { File.WriteAllBytes(Path.Combine(to, "wall_" + moment + "_" + theme + "_" + mode + ".png"), tex.EncodeToPNG()); }
                    finally { Object.Destroy(tex); }
                    n++;
                }
                HelpersWorldDemo.Clear();
            }
            Assert.AreEqual(Looks.Length * 3, n);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_EveryFamily_FourLooks()
        {
            var written = new List<string>();
            HelpersWorldDemo.Pin = 0.3;
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                string look = theme + "_" + mode;
                yield return Reset();
                HelpersWorldDemo.Pointers(_session);
                yield return Shot("h3_pointers_" + look, written);
                foreach (var walk in HelpersWorldDemo.Walks)
                {
                    HelpersWorldDemo.Figure(_session, walk.Way);
                    yield return Shot("h4_" + walk.Name + "_" + look, written);
                }
                HelpersWorldDemo.Figure(_session, Vector2.zero, 0.5f);
                yield return Shot("h4_arrival_" + look, written);
                foreach (var size in new[] { HelperArrowRule.Small, HelperArrowRule.Large })
                {
                    HelpersWorldDemo.Figure(_session, HelpersWorldDemo.Walks[2].Way, null, size);
                    yield return Shot("h4_size_" + size + "_" + look, written);
                }
                HelpersWorldDemo.Clear();
                foreach (var view in new[] { DemoView.Front, DemoView.Left45 })
                {
                    WorldStatesDemo.Handling(_session, view, arrows: true);
                    yield return Wait(1.2f);
                    yield return Shot("h6_" + view.ToString().ToLowerInvariant() + "_" + look, written);
                }
            }
            Assert.AreEqual(Looks.Length * 11, written.Count, string.Join(" ", written));
        }
    }
}
