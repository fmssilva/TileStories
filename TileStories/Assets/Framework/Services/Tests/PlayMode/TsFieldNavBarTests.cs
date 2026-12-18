using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // TsField and TsNavBar in the four looks on a real panel: a real tap on every interactive part, Playful's hand frames, Premium's paint.
    [Category("Services")]
    public class TsFieldNavBarTests
    {
        private const int MaxFrames = 240;
        private const float PageWidthPx = 390f, PageHeightPx = 900f;
        private const float CentreTolerancePx = 1.5f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public TsField Search, Text;
            public TsIconButton Mic, Filters;
            public TsNavBar Bar;
            public override string ToString() => Style + " " + Mode;
        }

        private PanelSettings _panel;
        private RenderTexture _texture;
        private GameObject _host;
        private VisualElement _top;
        private readonly List<Look> _looks = new();
        private int _filtersTapped, _barTapped;

        [UnitySetUp]
        public IEnumerator OpenTheFourLooks()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings at " + FrameworkPaths.PanelSettings);
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("TsFieldNavBarTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _top = document.rootVisualElement;
            _looks.Clear();
            _filtersTapped = _barTapped = -1;
            foreach (var (style, mode) in Looks) _looks.Add(Build(style, mode));
            for (int f = 0; f < MaxFrames && !Ready(); f++) yield return null;
            Assert.IsTrue(Ready(), $"the four looks never laid out within {MaxFrames} frames -- SETUP (panel) is wrong");
            for (int f = 0; f < 6; f++) yield return null;
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _looks.All(l => l.Bar.BarHeight > 0f && l.Bar.Items.Count == 3 && l.Bar.Items[2].Button.layout.width > 0f && l.Search.Box.layout.width > 0f);

        private Look Build(string style, string mode)
        {
            var root = new VisualElement { name = style + "-" + mode };
            root.style.position = Position.Absolute;
            root.style.width = PageWidthPx;
            root.style.height = PageHeightPx;
            ThemeController.ApplyLook(root, style, mode);
            var l = new Look { Style = style, Mode = mode, Root = root };
            l.Search = new TsField("search", "Search or ask") { Context = "chrome", Value = "Paco" };
            l.Mic = l.Search.AddTool("mic", "Speak");
            l.Filters = l.Search.AddTool("sliders", "Filters", () => _filtersTapped++);
            l.Text = new TsField("text", "Your name") { LabelWords = "Name on the postcard" };
            l.Bar = new TsNavBar();
            l.Bar.Show(new TsNavBar.Look(), new[]
            {
                new TsNavBar.ItemLook { Words = "About", Icon = "info", SelectedIcon = "info", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = "--ts-on-accent" },
                new TsNavBar.ItemLook { Words = "Stories", Icon = "bookOpen", SelectedIcon = "bookOpen", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = "--ts-on-accent" },
                new TsNavBar.ItemLook { Words = "Media", Icon = "camera", SelectedIcon = "camera", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = "--ts-on-accent" },
            });
            l.Bar.ReduceMotion = true;
            l.Bar.Tapped += i => _barTapped = i;
            var barBox = new VisualElement();
            barBox.style.marginTop = 60;
            barBox.Add(l.Bar);
            root.Add(l.Search);
            root.Add(l.Text);
            root.Add(barBox);
            _top.Add(root);
            return l;
        }

        private IEnumerator Only(Look l)
        {
            foreach (var other in _looks) other.Root.style.display = other == l ? DisplayStyle.Flex : DisplayStyle.None;
            for (int f = 0; f < 4; f++) yield return null;
        }

        private static HandSpec Hand(VisualElement part) => part.Q<TsRoughFrame>()?.Spec;

        [UnityTest]
        public IEnumerator Field_RealTaps_ClearEmptiesIt_AToolAnswers_FocusRings_ToolsSitInTheField()
        {
            foreach (var l in _looks)
            {
                yield return Only(l);
                bool playful = l.Style == "playful";
                var clear = l.Search.ClearButton;
                Assert.AreEqual(DisplayStyle.Flex, clear.resolvedStyle.display, $"{l}: precondition: a filled field shows its clear X");
                Assert.IsTrue(l.Search.Box.worldBound.Contains(l.Filters.worldBound.center) && l.Search.Box.worldBound.Contains(l.Mic.worldBound.center),
                    $"{l}: the mic and Filters sit inside the field");
                Assert.IsTrue(l.Filters.ClassListContains("ts-ibtn--in-field"), $"{l}: a field tool wears the field context");
                // - AT-257: at rest the tool is defined all round, a hand circle in the main line on a clear face (V11 «v disc»)
                double restLw = 0;
                if (playful)
                {
                    var rest = Hand(l.Filters);
                    Assert.AreEqual(HandShapeKind.Circle, rest?.Shape, $"{l}: Playful: a field tool at rest is a hand-drawn circle");
                    Assert.AreEqual(0f, rest.Face.a, 0.01f, $"{l}: Playful: the circle's face clear, the tool's glyph on the field");
                    restLw = rest.Lw;
                }
                else Assert.Greater(l.Filters.Q(className: "ts-ibtn__disc").resolvedStyle.backgroundColor.a, 0f, $"{l}: Premium: the tool keeps its glass disc");

                string told = null;
                l.Search.Changed += v => told = v;
                yield return CardTestInput.Tap(l.Root.panel, clear.worldBound.center);
                yield return null;
                Assert.AreEqual("", l.Search.Value, $"{l}: a tap on the clear X empties the field");
                Assert.AreEqual("", told, $"{l}: ...and tells its listener");
                Assert.AreEqual(DisplayStyle.None, clear.resolvedStyle.display, $"{l}: an empty field shows no clear X");

                int before = _filtersTapped;
                yield return CardTestInput.Tap(l.Root.panel, l.Filters.worldBound.center);
                yield return null;
                Assert.AreEqual(before + 1, _filtersTapped, $"{l}: a tap on Filters runs its action");
                l.Filters.Selected = true;
                for (int f = 0; f < 3; f++) yield return null;
                if (playful) Assert.AreEqual(HandShapeKind.Circle, Hand(l.Filters)?.Shape, $"{l}: Playful: a filter on rings the tool by hand");
                if (playful) Assert.Greater(Hand(l.Filters).Lw, restLw, $"{l}: Playful: on = the bold line, heavier than at rest");
                l.Filters.Selected = false;

                var input = l.Text.Input.Q(className: TextField.inputUssClassName) ?? l.Text.Input;
                yield return CardTestInput.Tap(l.Root.panel, input.worldBound.center);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.IsTrue(l.Text.Box.ClassListContains("ts-field--focused"), $"{l}: a tap in the text field focuses it");
                if (playful) Assert.IsTrue(Hand(l.Text.Box).Ring.a > 0f, $"{l}: Playful: focus is the hand ring");
                else
                {
                    var ring = Resolve(l.Root, "--ts-accent-ring");
                    // - the ring's transition runs on the clock (--ts-duration, ~210 ms), not on frames: an unthrottled frame can be under 1 ms
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    while (l.Text.Box.resolvedStyle.borderTopColor != ring && clock.ElapsedMilliseconds < 2000) yield return null;
                    // - Color's == (the wait's own test, Unity's float tolerance), not Equals: the transition can land a rounding step off the token
                    Assert.IsTrue(l.Text.Box.resolvedStyle.borderTopColor == ring, $"{l}: Premium: focus is the accent ring, once its transition ends ({l.Text.Box.resolvedStyle.borderTopColor} vs {ring})");
                }
                l.Text.Input.Blur();

                l.Text.Error = "Write at least two letters";
                l.Text.State = "disabled";
                l.Text.Value = "A";
                yield return null;
                Assert.AreEqual(DisplayStyle.Flex, l.Text.Message.resolvedStyle.display, $"{l}: an error shows its message under the field");
                Assert.AreEqual(DisplayStyle.None, l.Text.ClearButton.resolvedStyle.display, $"{l}: a disabled field offers no clear X");
                l.Text.Error = "";
                l.Text.State = "";
                l.Search.Value = "Paco";
            }
        }

        [UnityTest]
        public IEnumerator NavBar_RealTaps_AnItemAndTheDisc_TheDiscRidesTheChosen_PlayfulDrawsByHand()
        {
            foreach (var l in _looks)
            {
                yield return Only(l);
                bool playful = l.Style == "playful";
                var bar = l.Bar;
                yield return CardTestInput.Tap(l.Root.panel, bar.Items[2].Button.worldBound.center);
                yield return null;
                Assert.AreEqual(2, _barTapped, $"{l}: a tap on Media tells the host its index");
                bar.Choose(2);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.AreEqual(DisplayStyle.Flex, bar.Disc.resolvedStyle.display, $"{l}: Raised: the chosen item rides a disc");
                Assert.AreEqual(bar.Items[2].Button.worldBound.center.x, bar.Disc.worldBound.center.x, CentreTolerancePx, $"{l}: the disc sits over the chosen item");
                Assert.Less(bar.Disc.worldBound.yMin, bar.Row.worldBound.yMin, $"{l}: the disc rises above the bar's edge");
                Assert.IsTrue(bar.Items[2].Button.ClassListContains(TsNavBar.ChosenClass), $"{l}: the chosen item is marked (its words bolder)");
                _barTapped = -1;
                yield return CardTestInput.Tap(l.Root.panel, bar.Disc.worldBound.center);
                yield return null;
                Assert.AreEqual(2, _barTapped, $"{l}: a tap on the disc is a tap on the chosen item");
                if (playful)
                {
                    Assert.AreEqual(0f, bar.PaintedFill.a, $"{l}: Playful paints no Premium surface");
                    Assert.AreEqual(HandShapeKind.Box, bar.Frame.Spec?.Shape, $"{l}: Playful: the bar is a hand-drawn box");
                    Assert.AreEqual(HandShapeKind.Circle, Hand(bar.Disc)?.Shape, $"{l}: Playful: the disc is a hand-drawn circle");
                }
                else
                {
                    Assert.Greater(bar.PaintedFill.a, 0f, $"{l}: Premium paints its surface");
                    Assert.AreEqual(DisplayStyle.None, bar.Frame.resolvedStyle.display, $"{l}: Premium shows no hand frame");
                    Assert.AreNotEqual(0f, bar.BumpHeight, $"{l}: Premium Raised: the edge deforms at the chosen disc");
                }
            }
        }

        [UnityTest]
        public IEnumerator NavBar_LitIsNotChosen_ARealTapOnTheLitDisc_TheRingShowsOnlyWhenItIsChosen()
        {
            foreach (var l in _looks)
            {
                yield return Only(l);
                var bar = l.Bar;
                bar.Highlight(-1);
                bar.Choose(-1);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.AreEqual(-1, bar.ChosenIndex, $"{l}: neutral: nothing is chosen");
                Assert.AreEqual(DisplayStyle.None, bar.Hi.resolvedStyle.display, $"{l}: no lit button: no lit disc");
                bar.Highlight(1);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.AreEqual(-1, bar.ChosenIndex, $"{l}: lighting a button chooses nothing");
                Assert.IsTrue(bar.HighlightShown && !bar.HighlightChosen, $"{l}: lit, not chosen");
                Assert.AreEqual(DisplayStyle.None, bar.Disc.resolvedStyle.display, $"{l}: no chosen disc");
                Assert.AreEqual(bar.Items[1].Button.worldBound.center.x, bar.Hi.worldBound.center.x, CentreTolerancePx, $"{l}: the lit disc sits over its button");
                Assert.Less(bar.Hi.worldBound.center.y, bar.Items[1].Icon.worldBound.center.y, $"{l}: Lit and raised: the disc stands higher than the icon row");
                if (l.Style == "playful") Assert.AreEqual(HandShapeKind.Circle, Hand(bar.HiFace)?.Shape, $"{l}: Playful: the lit disc is a hand-drawn circle");
                else Assert.Greater(bar.HiFace.resolvedStyle.backgroundColor.a, 0f, $"{l}: Premium: the lit disc is filled");
                _barTapped = -1;
                yield return CardTestInput.Tap(l.Root.panel, bar.Hi.worldBound.center);
                yield return null;
                Assert.AreEqual(1, _barTapped, $"{l}: a tap on the lit disc is a tap on its button");
                bar.Choose(1);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.IsTrue(bar.HighlightChosen, $"{l}: chosen on the lit button: the ring over the light");
                Assert.AreEqual(DisplayStyle.None, bar.Pill.resolvedStyle.display, $"{l}: no pill under the light");
                bar.Choose(0);
                for (int f = 0; f < 3; f++) yield return null;
                Assert.IsFalse(bar.HighlightChosen, $"{l}: another button chosen: the light has no ring");
                bar.Highlight(-1);
                bar.Choose(-1);
            }
        }

        [UnityTest]
        public IEnumerator NavBar_OnlyTheChosenDeforms_SinkOrRise_TheLitStaysBiggerAndFlat_LitChosenOneWithTheRing()
        {
            foreach (var l in _looks)
            {
                yield return Only(l);
                var bar = l.Bar;
                foreach (float depth in new[] { -1f, 1f })
                {
                    bar.Show(new TsNavBar.Look { Depth = depth }, Items(bar));
                    bar.Highlight(1);
                    for (int f = 0; f < 3; f++) yield return null;
                    string at = $"{l} depth {depth}";
                    bool sink = depth < 0f;
                    Assert.AreEqual(sink, bar.Sinks, $"{at}: the bar takes the depth's direction");
                    Assert.AreEqual(0, Deformations(bar), $"{at}: the lit button alone never deforms the bar");
                    Assert.Greater(bar.HiSize, bar.DiscSize, $"{at}: the lit disc is bigger than a chosen one");
                    Assert.AreEqual(bar.Items[1].Button.worldBound.center.x, bar.Hi.worldBound.center.x, CentreTolerancePx, $"{at}: the lit disc over its button");
                    Assert.AreEqual(bar.Row.worldBound.yMin + bar.Hi.worldBound.height * (0.5f - TsNavBar.HiOver), bar.Hi.worldBound.center.y, CentreTolerancePx, $"{at}: a third of the lit disc over the bar's edge (NB-55)");
                    yield return CardTestInput.Tap(l.Root.panel, bar.Items[2].Button.worldBound.center);
                    bar.Choose(2);
                    for (int f = 0; f < 3; f++) yield return null;
                    Assert.AreEqual(1, Deformations(bar), $"{at}: chosen elsewhere: one deformation, the chosen one");
                    // - over a bell the centre stays on the edge; in a cradle it sinks NB-101's share of its radius (U-AT3a3)
                    float sinkPx = NavBarShapeRule.Sink(depth, bar.RaisedDiscRadius);
                    Assert.AreEqual(bar.Row.worldBound.yMin + sinkPx, bar.Disc.worldBound.center.y, CentreTolerancePx, $"{at}: the chosen disc sits centred on the edge, {sinkPx:0.0} lower in a cradle");
                    float x = bar.Disc.worldBound.center.x - bar.worldBound.xMin;
                    float edge = EdgeY(bar, x);
                    if (sink) Assert.Greater(edge, bar.Room + 1f, $"{at}: a cradle under the chosen disc");
                    else Assert.Less(edge, bar.Room - 1f, $"{at}: a bell under the chosen disc");
                    Assert.AreEqual(bar.Room, EdgeY(bar, bar.Hi.worldBound.center.x - bar.worldBound.xMin), 0.5f, $"{at}: the edge stays flat under the lit disc");
                    if (l.Style == "playful")
                    {
                        var spec = bar.Frame.Spec;
                        Assert.IsNotNull(spec?.Edge, $"{at}: Playful: the hand frame bends its edge");
                        Assert.AreEqual(edge - bar.Room, (float)spec.EdgeAt(x), 1f, $"{at}: Playful: the hand frame follows the painted shape");
                    }
                    bar.Choose(1);
                    for (int f = 0; f < 3; f++) yield return null;
                    Assert.AreEqual(1, Deformations(bar), $"{at}: the lit one chosen: one deformation");
                    Assert.IsTrue(bar.HighlightChosen && bar.HighlightShown, $"{at}: with the ring over the light");
                    Assert.AreEqual(DisplayStyle.None, bar.Disc.resolvedStyle.display, $"{at}: no second disc");
                }
                bar.Show(new TsNavBar.Look(), Items(bar));
            }
        }

        private static TsNavBar.ItemLook[] Items(TsNavBar bar) =>
            bar.Items.Select(i => new TsNavBar.ItemLook { Words = i.Label.text, Icon = "info", SelectedIcon = "info", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = "--ts-on-accent" }).ToArray();

        private static int Deformations(TsNavBar bar) => bar.PaintedPath.Count(c => c.Op == NavBarShapeRule.Op.Cubic) / 4;

        private static float EdgeY(TsNavBar bar, float x)
        {
            var profile = NavBarShapeRule.EdgeProfile(bar.PaintedPath, bar.Room, bar.BarWidth, 1f);
            return bar.Room + profile[Mathf.Clamp(Mathf.RoundToInt(x), 0, profile.Length - 1)];
        }

        private static Color Resolve(VisualElement under, string token) =>
            ThemeController.TryResolverFor(under, out var theme) && theme.TryColour(token, out Color c) ? c : default;
    }
}
