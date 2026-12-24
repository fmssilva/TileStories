// Helpers, the helpers' one owner: Show, the census, Move, Hide, Dispose.
// Show builds each kind's part on its host, the census lists a handle while it is on a panel, Move follows the global run length unless the handle
// overrides it, Hide hides, Dispose takes it away; the Wall's clients build no helper and run no pulse.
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
                [HelperKind.Turn] = typeof(EdgeIndicatorView), [HelperKind.Walk] = typeof(EdgeIndicatorView), [HelperKind.Toward] = typeof(EdgeIndicatorView),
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
            Assert.IsTrue(Helpers.Show(HelperKind.Walk, HelperTarget.On(host), this).Part<EdgeIndicatorView>().Pair, "Walk: the person's pair");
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
            Assert.AreEqual(0.35f, edge.PeakNow, 1e-4f, "the edge light's peak: --ts-cmp-edge-glow-peak, a soft lit edge");
            edge.Peak = 0.5f;
            Assert.AreEqual(0.5f, edge.PeakNow, "a demo option overrides it");
        }

        private static readonly string[] Clients =
        {
            "Wall/Runtime/Panel/World/PlacingAidsView.cs", "Wall/Runtime/Panel/World/WorldPiece.cs", "Wall/Runtime/Panel/World/ChosenPlaceGuide.cs",
            "Wall/Runtime/Panel/World/WallPanelView.cs", "Wall/Runtime/Panel/World/StandingFlow.cs",
        };

        [Test]
        public void TheWallsClients_BuildNoHelper_AndRunNoPulse_TheyAskHelpers()
        {
            var built = new Regex(@"new\s+(EdgeIndicatorView|TsComet|TsShowFrame)\b");
            var pulse = new Regex(@"EdgeGuideRule\.(Blink|ChevronAlpha|GlowAlpha)|UiMotion\.Of\([^;]*MotionRule\.Cue|HelperLookRule\.");
            int asking = 0;
            foreach (string rel in Clients)
            {
                string text = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, rel));
                Assert.IsFalse(built.IsMatch(text), rel + ": builds a helper part itself (" + built.Match(text).Value + ")");
                Assert.IsFalse(pulse.IsMatch(text), rel + ": runs a pulse of its own (" + pulse.Match(text).Value + ")");
                if (text.Contains("Helpers.Show(")) asking++;
            }
            Assert.GreaterOrEqual(asking, 3, "PlacingAidsView, ChosenPlaceGuide and WallPanelView ask Helpers.Show");
        }
    }
}
