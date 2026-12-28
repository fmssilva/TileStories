// Helpers, the helpers' one owner: Show, Celebrate, the census, Move, Hide, Dispose.
// Show builds each kind's part on its host (a highlight by form: corners, bar, ring; a picture's zoom handing the pinch back) or under its world parent, seated by the client's seat (no seat = refused); the census lists a handle (a celebration too) while shown, Move follows the global choices unless the handle overrides them; no file in the world container's
// folder builds, draws or pulses a helper, no client runtime folder plays a celebration or draws a highlight by itself (Azu's trail included; a planted one turns the guards red); the wall frame on its own stroke tokens and breath low; the edge light and the goal's rays soft (SoftFill: smooth falloff, clear at the tip, the hole empty, one winding).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HelpersOwnerTests
    {
        private EditorWindow _window;

        [SetUp]
        public void SetUp() => Helpers.ResetStaticState();

        [TearDown]
        public void TearDown()
        {
            if (_window != null) _window.Close();
            _window = null;
            Helpers.ResetStaticState();
        }

        private static HelperTarget At(VisualElement host, EdgeSide side)
        {
            var t = HelperTarget.On(host);
            t.Side = side;
            t.Point = new Vector2(200f, 300f);
            t.Chevron = 1f;
            t.Glow = 1f;
            return t;
        }

        [Test]
        public void Show_BuildsEachKindsPart_OnItsHost_NamedAndNeverTakingATap()
        {
            var host = new VisualElement();
            var want = new Dictionary<HelperKind, System.Type>
            {
                [HelperKind.Turn] = typeof(EdgeIndicatorView), [HelperKind.Toward] = typeof(EdgeIndicatorView),
                [HelperKind.Target] = typeof(TsShowFrame), [HelperKind.Highlight] = typeof(TsShowFrame), [HelperKind.CarryArrow] = typeof(TsComet),
                [HelperKind.Trail] = typeof(TsComet), [HelperKind.Beacon] = typeof(HelperBeacon),
            };
            foreach (var (kind, type) in want)
            {
                var h = Helpers.Show(kind, HelperTarget.On(host, "h-" + kind), this);
                Assert.AreEqual(type, h.View.GetType(), kind + ": its part");
                Assert.AreSame(host, h.View.parent, kind + ": on its host");
                Assert.AreEqual(("h-" + kind, PickingMode.Ignore, kind), (h.View.name, h.View.pickingMode, h.Kind), kind + ": named, under every tap");
            }
            Assert.IsTrue(Helpers.Show(HelperKind.Turn, HelperTarget.On(host), this).Part<EdgeIndicatorView>().Angle, "Turn: the true angle");
        }

        [Test]
        public void AHighlight_ByForm_CornersBarOrRing_FollowsItsElement_TheZoomHandsThePinchBack()
        {
            var host = new VisualElement();
            var block = new VisualElement();
            var picture = new VisualElement();
            host.Add(block);
            host.Add(picture);
            HelperTarget Form(string form, VisualElement zoom = null)
            {
                var t = HelperTarget.On(host, "h-" + form);
                (t.Form, t.Follow, t.Zoom) = (form, block, zoom);
                return t;
            }
            var corners = Helpers.Show(HelperKind.Highlight, Form(Helpers.Corners, picture), this);
            var bar = Helpers.Show(HelperKind.Highlight, Form(Helpers.Bar), this);
            var ring = Helpers.Show(HelperKind.Highlight, Form(Helpers.Ring), this);
            Assert.AreEqual((typeof(TsShowFrame), typeof(HelperBar), typeof(TsHalo)), (corners.View.GetType(), bar.View.GetType(), ring.View.GetType()), "one part per form");
            Assert.AreSame(block, ((HelperBar)bar.View).On, "the bar follows its element");
            Assert.AreEqual(TsHalo.Box, ((TsHalo)ring.View).Shape, "the ring is the CTA light's box");
            Assert.IsNull(bar.Zoom, "no zoom without a picture");
            Assert.IsNotNull(corners.Zoom, "a picture to zoom: the kit's zoom");
            var got = new List<float>();
            corners.Zoom.Pinched += (f, _) => got.Add(f);
            corners.Zoom.Spread(1.5f);
            corners.Zoom.Spread(3f);
            Assert.AreEqual(new[] { 1.5f, 2f }, got.ToArray(), "the pinch handed back step by step");
            corners.Dispose();
            Assert.IsNull(corners.View.parent, "gone on dispose");
        }

        [Test]
        public void TheBar_FadesIn_HoldsThenBreathesLow_StillUnderReducedMotion()
        {
            Assert.AreEqual(0f, HelperBar.Opacity(0f, false), 1e-4f, "fades in");
            Assert.AreEqual(1f, HelperBar.Opacity(ShowFrameRule.BarFadeS, false), 1e-4f, "whole once in");
            Assert.AreEqual(ShowFrameRule.BarBreathLow, HelperBar.Opacity(ShowFrameRule.BarBreathAfterS + ShowFrameRule.BarBreathS / 2f, false), 1e-3f, "breathes down to its low");
            Assert.AreEqual(1f, HelperBar.Opacity(0f, true), "Reduce motion: whole at once, no breath");
        }

        [Test]
        public void Show_InTheWorld_BuildsTheBody_UnderItsParent_SeatedByTheClient_LiveAtOnce_GoneOnDispose()
        {
            var world = new GameObject("helpers world");
            try
            {
                var want = new Dictionary<HelperKind, System.Type>
                {
                    [HelperKind.Pointer] = typeof(TsHelperArrow), [HelperKind.Walk] = typeof(TsHelperFigure), [HelperKind.Move] = typeof(TsMoveArrows),
                };
                foreach (var (kind, type) in want)
                {
                    var seated = new List<(Renderer, bool)>();
                    var h = Helpers.Show(kind, new HelperTarget { World = world.transform, Name = "w-" + kind, Seat = (r, under) => seated.Add((r, under)) }, this);
                    Assert.IsTrue(Helpers.InTheWorld(kind) && h.InWorld && h.View == null, kind + ": a world helper");
                    Assert.AreEqual(type, h.Body.GetType(), kind + ": its part");
                    Assert.AreSame(world.transform, h.Body.Body.transform.parent, kind + ": under its world parent");
                    Assert.AreEqual("w-" + kind, h.Body.Body.name);
                    CollectionAssert.Contains(seated, (h.Body.Seen, false), kind + ": its body seated by the client");
                    Assert.AreEqual(kind == HelperKind.Pointer ? 2 : 1, seated.Count, kind + ": every renderer seated (the pointer's shadow too, under)");
                    Assert.AreSame(h, Helpers.Owning(h.Body.Seen), kind + ": the census knows its renderer");
                    CollectionAssert.Contains(Helpers.Live, h, kind + ": live at once");
                    Assert.IsFalse(h.Body.Drawn, kind + ": hidden until moved");
                    var go = h.Body.Body;
                    h.Dispose();
                    Assert.IsTrue(go == null, kind + ": disposed, its body gone");
                    CollectionAssert.DoesNotContain(Helpers.Live, h);
                }
                Assert.Throws<System.ArgumentException>(() => Helpers.Show(HelperKind.Pointer, new HelperTarget { World = world.transform }, this), "no seat: refused");
                Assert.Throws<System.ArgumentException>(() => Helpers.Show(HelperKind.Walk, new HelperTarget { Seat = (r, u) => { } }, this), "no parent: refused");
            }
            finally { Object.DestroyImmediate(world); }
        }

        [Test]
        public void TheCensus_ListsAHandleOnAPanel_PerOwner_UntilDetachedOrDisposed()
        {
            _window = ScriptableObject.CreateInstance<EditorWindow>();
            _window.titleContent = new GUIContent("HelpersOwnerTests");
            UnityBehind.ShowUtility(_window);
            var host = new VisualElement();
            object a = new object(), b = new object();
            var first = Helpers.Show(HelperKind.Toward, HelperTarget.On(host), a);
            var second = Helpers.Show(HelperKind.Trail, HelperTarget.On(host), b);
            Assert.AreEqual(0, Helpers.Live.Count, "off a panel: not yet live");
            _window.rootVisualElement.Add(host);
            CollectionAssert.AreEquivalent(new[] { first, second }, Helpers.Live, "on a panel: both live");
            CollectionAssert.AreEqual(new[] { first }, Helpers.Of(a).ToList(), "one owner's helpers");
            host.Remove(second.View);
            CollectionAssert.AreEqual(new[] { first }, Helpers.Live, "detached: gone from the census");
            first.Dispose();
            first.Dispose();
            Assert.AreEqual(0, Helpers.Live.Count, "disposed: gone");
            Assert.IsNull(first.View.parent, "and off its host");
            Assert.IsTrue(first.Disposed);
        }

        [Test]
        public void Move_FollowsTheGlobalRunLength_AHandleMayOverride_HideHidesIt()
        {
            var host = new VisualElement();
            Helpers.Use(9, "nonsense");
            Assert.AreEqual((5, "ellipse"), (Helpers.RunLength, Helpers.EdgeLight), "Use clamps the run, an unknown light is the ellipse");
            Helpers.Use(3, "rim");
            var h = Helpers.Show(HelperKind.Toward, HelperTarget.On(host), this);
            var edge = h.Part<EdgeIndicatorView>();
            h.Move(At(host, EdgeSide.Right));
            Assert.AreEqual((3, "rim", EdgeSide.Right), (edge.RunLength, edge.EdgeLight, edge.Side), "the wall's choices reach the part");
            h.RunLength = 1;
            h.EdgeLight = "ellipse";
            h.Move(At(host, EdgeSide.Left));
            Assert.AreEqual((1, "ellipse", EdgeSide.Left), (edge.RunLength, edge.EdgeLight, edge.Side), "the handle's own choice wins");
            h.Hide();
            Assert.AreEqual((EdgeSide.None, 0f, 0f), (edge.Side, edge.ChevronAlpha, edge.GlowAlpha), "Hide: no side, nothing lit");
            var off = At(host, EdgeSide.Top);
            off.Chevron = off.Glow = 0f;
            off.Plate = 0f;
            h.Move(off);
            Assert.AreEqual(EdgeSide.None, edge.Side, "nothing present: hidden");
            Assert.AreEqual(KitTheme.Number("--ts-cmp-edge-glow-peak"), edge.PeakNow, 1e-4f, "the edge light's peak: --ts-cmp-edge-glow-peak (H1: a lit gold strip)");
            edge.Peak = 0.5f;
            Assert.AreEqual(0.5f, edge.PeakNow, "a demo option overrides it");
        }

        private const string ClientsDir = "Wall/Runtime/Panel/World";

        private static readonly Dictionary<string, string> NotClients = new()
        {
            ["PictureQuadContent.cs"] = "the piece's own picture and shadow meshes: content, not a helper",
            ["Object3DContent.cs"] = "the 3D piece's own body (IPieceBody: the model, its bounds, its ring): content, not a helper",
        };

        private static IEnumerable<string> Clients =>
            Directory.GetFiles(Path.Combine(FrameworkPaths.Framework, ClientsDir), "*.cs").Where(f => !NotClients.ContainsKey(Path.GetFileName(f)))
                .Select(f => ClientsDir + "/" + Path.GetFileName(f)).Append("Wall/Dev/HelpersWorldDemo.cs");

        private static readonly Regex Built = new(@"new\s+(EdgeIndicatorView|TsComet|TsShowFrame|WallHighlightView|TsHelperArrow|TsHelperFigure|TsMoveArrows|TsStars|CelebrateEffect|Mesh)\b|\.SetTriangles\(|\bMeshFilter\b");
        private static readonly Regex Pulse = new(@"EdgeGuideRule\.(Blink|ChevronAlpha|GlowAlpha)|UiMotion\.Of\([^;]*MotionRule\.Cue|HelperLookRule\.");
        private static readonly Regex Party = new(@"UiEffects\.Play\([^;]*Celebrate|CelebrateEffect\.(Play|Door)\(|ConfettiRule\.");

        private static string Offence(string text)
        {
            foreach (var (rule, what) in new[] { (Built, "builds a helper part itself"), (Pulse, "runs a pulse of its own"), (Party, "plays a celebration by itself") })
                if (rule.IsMatch(text)) return what + " (" + rule.Match(text).Value + ")";
            return null;
        }

        [Test]
        public void TheWallsClients_BuildAndDrawNoHelper_RunNoPulse_PlayNoCelebration_TheyAskHelpers()
        {
            int asking = 0, read = 0, celebrating = 0;
            foreach (string rel in Clients)
            {
                string text = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, rel));
                Assert.IsNull(Offence(text), rel);
                if (text.Contains("Helpers.Show(")) asking++;
                if (text.Contains("Helpers.Celebrate(")) celebrating++;
                read++;
            }
            Assert.GreaterOrEqual(read, 16, "every file in " + ClientsDir + " read, the kept one aside");
            foreach (string kept in NotClients.Keys) Assert.IsTrue(File.Exists(Path.Combine(FrameworkPaths.Framework, ClientsDir, kept)), kept + ": a kept file still there");
            Assert.GreaterOrEqual(asking, 6, "PlacingAidsView, ChosenPlaceGuide, WallPanelView, PieceGizmoView, AzuWorldView and the 3D stage ask Helpers.Show");
            Assert.GreaterOrEqual(celebrating, 1, "the snap asks Helpers.Celebrate");
            StringAssert.Contains("Helpers.Show(HelperKind.Trail", File.ReadAllText(Path.Combine(FrameworkPaths.Framework, ClientsDir, "AzuWorldView.cs")), "Azu's trail through the owner");
        }

        private static readonly Regex Celebrating = new(@"new\s+(TsStars|CelebrateEffect)\b|UiEffects\.Play\([^;]*Celebrate|CelebrateEffect\.(Play|Door)\(|ConfettiRule\.");

        private static IEnumerable<string> EveryClient =>
            Directory.GetDirectories(FrameworkPaths.Framework).Where(d => Path.GetFileName(d) != "Services" && Directory.Exists(Path.Combine(d, "Runtime")))
                .SelectMany(d => Directory.GetFiles(Path.Combine(d, "Runtime"), "*.cs", SearchOption.AllDirectories));

        [Test]
        public void NoClientFolder_CelebratesByItself_TheyAskHelpersCelebrate()
        {
            var files = EveryClient.ToList();
            foreach (string folder in new[] { "Wall", "Card", "Media", "AppShell", "Games" })
                Assert.IsTrue(!Directory.Exists(Path.Combine(FrameworkPaths.Framework, folder, "Runtime"))
                    || Directory.GetFiles(Path.Combine(FrameworkPaths.Framework, folder, "Runtime"), "*.cs", SearchOption.AllDirectories).Length == 0 || files.Any(f => f.Replace('\\', '/').Contains("/" + folder + "/Runtime/")),
                    folder + ": its runtime folder is read");
            Assert.GreaterOrEqual(files.Count, 500, "every client runtime file read");
            foreach (string f in files)
            {
                string text = File.ReadAllText(f);
                Assert.IsFalse(Celebrating.IsMatch(text), f + ": celebrates by itself (" + Celebrating.Match(text).Value + "); ask Helpers.Celebrate");
            }
            Assert.IsTrue(Celebrating.IsMatch("var s = new TsStars();") && Celebrating.IsMatch("ConfettiRule.Burst(look, 7);"), "planted: the scan sees a celebration by hand");
        }

        private static readonly Regex Highlighting = new(@"new\s+WallHighlightView\b|ShowFrameRule\.(CornerLength|At|Along|RunSpan|Perimeter|RunAlpha)\(|ShowFrameRule\.(Glow|GlowWidth|BreathLow|FlyFrom|WallStroke|WallUnder|WallGlowWidth)\b");

        [Test]
        public void NoClientFolder_DrawsAHighlightByItself_TheFrameIsTheKitsOne()
        {
            var files = EveryClient.ToList();
            Assert.GreaterOrEqual(files.Count, 500, "every client runtime file read");
            foreach (string f in files)
            {
                string text = File.ReadAllText(f);
                Assert.IsFalse(Highlighting.IsMatch(text), f + ": draws a highlight by itself (" + Highlighting.Match(text).Value + "); ask Helpers.Show(Highlight) or wear TsShowFrame");
            }
            string clean = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, ClientsDir, "ChosenPlaceGuide.cs"));
            Assert.IsFalse(Highlighting.IsMatch(clean) || Offence(clean) != null, "precondition: the real file is clean");
            foreach (string planted in new[] { "var w = new WallHighlightView(t);", "float len = ShowFrameRule.CornerLength(w, h);", "var ph = ShowFrameRule.At(age, false);",
                "c.a = ShowFrameRule.Glow;", "_frame = new TsShowFrame();" })
                Assert.IsTrue(Highlighting.IsMatch(clean + "\n" + planted) || Offence(clean + "\n" + planted) != null, "planted: " + planted);
        }

        [Test]
        public void AHighlight_WithAWorldParent_IsTheWallsLineMesh_SeatedByTheClient()
        {
            var world = new GameObject("highlight world");
            try
            {
                var seated = new List<Renderer>();
                var h = Helpers.Show(HelperKind.Highlight, new HelperTarget { World = world.transform, Name = "wh", Seat = (r, u) => seated.Add(r) }, this);
                Assert.IsTrue(h.InWorld && h.View == null && h.Body is WallHighlightView, "a Highlight with World: the wall's frame");
                CollectionAssert.AreEqual(new[] { h.Body.Seen }, seated, "its one renderer seated by the client");
                h.Move(new HelperTarget { Corners = new[] { new Vector3(0f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 0f) }, Out = Vector3.back, PtPerM = 200f });
                var wall = h.Body3D<WallHighlightView>();
                Assert.IsTrue(wall.Drawn, "drawn once moved");
                Assert.AreEqual(ShowFrameRule.CornerLength(200f, 200f), wall.CornerPt, 1e-3f, "the corners by the screen's rule, in points");
                Assert.AreEqual(1, world.GetComponentsInChildren<MeshRenderer>().Length, "one line mesh");
                Assert.IsTrue(Helpers.Show(HelperKind.Highlight, HelperTarget.On(new VisualElement()), this).View is TsShowFrame, "without World: the screen's frame");
                h.Dispose();
            }
            finally { Object.DestroyImmediate(world); }
        }

        [Test]
        public void TheGuard_TurnsRed_OnAPlantedTrailOrCelebration()
        {
            string clean = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, ClientsDir, "AzuWorldView.cs"));
            Assert.IsNull(Offence(clean), "precondition: the real file is clean");
            foreach (string planted in new[] { "_comet = new TsComet();", "var l = new CelebrateEffect.Layer();", "CelebrateEffect.Play(CelebrateKind.Snap, \"rim\", t, false);",
                "UiEffects.Play(_host, EffectRoles.Celebrate, done);", "var bits = ConfettiRule.Burst(look, 7);" })
                Assert.IsNotNull(Offence(clean + "\n" + planted), "planted: " + planted);
        }

        [Test]
        public void Celebrate_IsTheOwnersOwnDoor_InTheCensus_OffPlaysNothing()
        {
            _window = ScriptableObject.CreateInstance<EditorWindow>();
            _window.titleContent = new GUIContent("HelpersOwnerTests");
            UnityBehind.ShowUtility(_window);
            var host = new VisualElement();
            _window.rootVisualElement.Add(host);
            Assert.Throws<System.ArgumentException>(() => Helpers.Show(HelperKind.Celebrate, HelperTarget.On(host), this), "Show refuses a celebration: Celebrate is its door");
            Assert.Throws<System.ArgumentException>(() => Helpers.Celebrate(CelebrateKind.Snap, new HelperTarget(), this), "no host: refused");
            var h = Helpers.Celebrate(CelebrateKind.Goal, HelperTarget.On(host, "goal"), this);
            Assert.AreEqual((HelperKind.Celebrate, CelebrateKind.Goal, CelebrateRule.Stars), (h.Kind, h.Celebration.Kind, h.Celebration.Form));
            Assert.AreSame(host, h.View.parent);
            CollectionAssert.Contains(Helpers.Live, h, "in the census");
            h.Dispose();
            Assert.IsNull(h.View.parent, "disposed: gone");
            Helpers.Use(HelperLookRule.RunDefault, HelperLookRule.Ellipse, snap: CelebrateRule.Off);
            var off = HelperTarget.On(host);
            Assert.IsNull(Helpers.Celebrate(CelebrateKind.Snap, off, this), "Off: no layer");
            Assert.AreEqual(0, host.childCount);
        }

        [Test]
        public void TheWallFrame_DrawsOnItsOwnStrokeTokens_StrongerThanTheScreens()
        {
            Assert.Greater(ShowFrameRule.WallStroke, ShowFrameRule.Stroke, "the wall's gold corners read stronger than the screen's (" + ShowFrameRule.WallStrokeToken + ")");
            Assert.Greater(ShowFrameRule.WallUnder, ShowFrameRule.Under, "and the dark line under them (" + ShowFrameRule.WallUnderToken + ")");
            Assert.Greater(ShowFrameRule.WallGlowWidth, ShowFrameRule.GlowWidth, "and the glow (" + ShowFrameRule.WallGlowWidthToken + ")");
            string text = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, "Services/Runtime/Ui/Components/Helpers/WallHighlightView.cs"));
            foreach (string own in new[] { "ShowFrameRule.WallStroke", "ShowFrameRule.WallUnder", "ShowFrameRule.WallGlowWidth" }) StringAssert.Contains(own, text, "the wall frame reads " + own);
            Assert.IsFalse(Regex.IsMatch(text, @"ShowFrameRule\.(Stroke|Under|GlowWidth)\b"), "the wall frame never draws on the screen's stroke tokens");
            Assert.AreEqual(1f, ShowFrameRule.WallBreath(1f), 1e-5f, "the wall corners full at the top of their breath");
            Assert.AreEqual(ShowFrameRule.WallBreathLow, ShowFrameRule.WallBreath(ShowFrameRule.BreathLow), 1e-5f, "and at the wall's own low at the bottom");
            Assert.GreaterOrEqual(ShowFrameRule.WallBreathLow, 0.8f, "the breath never washes the wall corners out (H13: solid gold)");
            StringAssert.Contains("ShowFrameRule.WallBreath(", text, "the wall frame breathes on its own low");
        }

        [Test]
        public void TheEdgeLight_FallsOffSmoothly_FromThePeakToClear_NoBands()
        {
            foreach (float peak in new[] { 0.25f, 0.35f, 0.5f })
            {
                Assert.AreEqual(peak, EdgeIndicatorView.GlowAlphaAt(peak, 0f), 1e-5f, "the peak at the centre, on the run");
                Assert.AreEqual(0f, EdgeIndicatorView.GlowAlphaAt(peak, 1f), 1e-5f, "clear at the rim");
                float was = peak;
                for (float d = 0.01f; d <= 1f; d += 0.01f)
                {
                    float a = EdgeIndicatorView.GlowAlphaAt(peak, d);
                    Assert.LessOrEqual(a, was + 1e-6f, "never brighter outward (d " + d + ")");
                    Assert.Less(was - a, peak * 0.05f, "no step a band would show (d " + d + ")");
                    was = a;
                }
            }
        }

        [Test]
        public void SoftFill_FadesToClear_LeavesTheHoleEmpty_OneWinding()
        {
            var gold = new Color(1f, 0.8f, 0.3f, 1f);
            var hole = new Rect(-10f, -10f, 20f, 20f);
            var (verts, idx) = SoftFill.EllipseMesh(Vector2.zero, 60f, 120f, 0f, gold, new[] { 0f, 0.25f, 0.5f, 0.75f, 1f }, d => 1f - d, 0f, hole);
            Assert.Greater(idx.Count, 0, "the ellipse drawn");
            foreach (var v in verts)
                Assert.IsFalse(v.position.x > hole.xMin + 1e-3f && v.position.x < hole.xMax - 1e-3f && v.position.y > hole.yMin + 1e-3f && v.position.y < hole.yMax - 1e-3f,
                    "no vertex inside the piece's hole: " + v.position);
            AssertOneWinding(verts, idx, "ellipse");
            var (wv, wi) = SoftFill.WedgeMesh(Vector2.zero, -10f, 10f, 40f, 120f, gold);
            AssertOneWinding(wv, wi, "ray");
            foreach (var v in wv)
            {
                float r = new Vector2(v.position.x, v.position.y).magnitude;
                Assert.AreEqual(r > 100f ? 0f : 1f, v.tint.a / 255f, 0.02f, "a ray: full at the panel's rim, clear at the tip (r " + r + ")");
            }
            Assert.IsEmpty(SoftFill.WedgeMesh(Vector2.zero, -10f, 10f, 120f, 40f, gold).Verts, "a ray that starts past its tip: nothing");
            var box = new Rect(0f, 0f, 200f, 100f);
            Assert.AreEqual(100f, CelebrateEffect.Layer.RayNear(box, 0f), 1e-3f, "a ray starts at the panel's rim (side)");
            Assert.AreEqual(50f, CelebrateEffect.Layer.RayNear(box, 90f), 1e-3f, "a ray starts at the panel's rim (top)");
        }

        private static void AssertOneWinding(List<UnityEngine.UIElements.Vertex> verts, List<ushort> idx, string what)
        {
            for (int t = 0; t < idx.Count; t += 3)
            {
                Vector3 a = verts[idx[t]].position, b = verts[idx[t + 1]].position, c = verts[idx[t + 2]].position;
                Assert.GreaterOrEqual((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x), 0f, what + ": every triangle wound the same way");
            }
        }
    }
}
