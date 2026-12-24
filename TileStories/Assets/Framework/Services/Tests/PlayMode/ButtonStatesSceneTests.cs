// The App tab's button states on real parts in four looks.
// The icon button, the Button, the Sub-row and the main bar's lit ✦; an icon label drops whole when it has no room.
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
    [Category("Services")]
    public class ButtonStatesSceneTests
    {
        private const int MaxFrames = 240;
        private const float PageWidthPx = 390f, PageHeightPx = 900f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public TsIconButton[] Media;
            public TsButton Guide, GuideCta;
            public TsNavBar Bar, BarChosen;
            public bool Playful => Style == "playful";
            public bool Dark => Mode == "dark";
            public override string ToString() => Style + " " + Mode;
        }

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private readonly List<Look> _looks = new();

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
            _host = new GameObject("ButtonStatesSceneTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _looks.Clear();
            foreach (var (style, mode) in Looks) _looks.Add(Build(document.rootVisualElement, style, mode));
            for (int f = 0; f < MaxFrames && !Ready(); f++) yield return null;
            Assert.IsTrue(Ready(), $"the four looks never laid out within {MaxFrames} frames -- SETUP (panel) is wrong");
            for (int f = 0; f < 8; f++) yield return null;
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _looks.All(l => l.Media[3].layout.width > 0f && l.Bar.HighlightShown && l.BarChosen.HighlightChosen);

        private static Look Build(VisualElement top, string style, string mode)
        {
            var root = new VisualElement { name = style + "-" + mode };
            root.style.position = Position.Absolute;
            root.style.width = PageWidthPx;
            root.style.height = PageHeightPx;
            ThemeController.ApplyLook(root, style, mode);
            var l = new Look { Style = style, Mode = mode, Root = root };
            l.Media = new TsIconButton[4];
            var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
            for (int k = 0; k < 4; k++)
            {
                l.Media[k] = new TsIconButton("image", "glass") { Role = "media", Label = "Media", Cta = k % 2 == 1, Strong = k >= 2 };
                row.Add(l.Media[k]);
            }
            root.Add(row);
            l.Guide = new TsButton("Guide", "tonal", "s") { Icon = "sparkles", Role = "guide", Strong = true };
            l.GuideCta = new TsButton("Guide", "tonal", "s") { Icon = "sparkles", Role = "guide", Cta = true };
            root.Add(l.Guide);
            root.Add(l.GuideCta);
            l.Bar = MainBar(0, 1);
            l.BarChosen = MainBar(1, 1);
            root.Add(l.Bar);
            root.Add(l.BarChosen);
            top.Add(root);
            return l;
        }

        private static TsNavBar MainBar(int chosen, int lit)
        {
            var bar = new TsNavBar();
            bar.style.height = 120;
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon) in new[] { ("Explore", "list"), ("", "sparkles"), ("You", "user") })
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, ChosenToken = "--ts-accent", DiscInkToken = "--ts-on-accent" });
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.Show(new TsNavBar.Look { Fill = bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items));
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.HighlightIndex != lit) bar.Highlight(lit); if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return bar;
        }

        private static VisualElement Disc(TsIconButton b) => b.Q(className: TsIconButton.Block + "__disc");
        private static TsHalo HaloOf(VisualElement face) => face.Query<TsHalo>(className: TsHalo.Block).Where(h => !h.Soft).First();

        [Test]
        public void Cta_WearsTheCtaLine_ATouchBigger_NormalAndSelectedUnlit()
        {
            foreach (var l in _looks)
            {
                for (int k = 0; k < 4; k++)
                {
                    bool lit = k % 2 == 1;
                    Assert.AreEqual(lit, (TsSurface.MarkOf(Disc(l.Media[k])) & LineMark.Cta) != 0, $"{l}: {ComponentStateName(k)}: lit = {lit}");
                    Assert.IsNull(HaloOf(Disc(l.Media[k])), $"{l}: {ComponentStateName(k)}: no second halo part (the line carries it)");
                    if (lit) Assert.Greater(Disc(l.Media[k]).resolvedStyle.scale.value.x, 1.05f, $"{l}: {ComponentStateName(k)}: a touch bigger");
                }
                Assert.AreEqual(1f, Disc(l.Media[0]).resolvedStyle.scale.value.x, 0.001f, $"{l}: Normal at its size");
                Assert.AreNotEqual(LineMark.None, TsSurface.MarkOf(l.GuideCta) & LineMark.Cta, $"{l}: the Button lit too");
            }
        }

        [Test]
        public void Selected_TheChosenTone_NormalStaysNormal()
        {
            foreach (var l in _looks)
            {
                Assert.AreEqual(SurfaceTone.Normal, TsSurface.ToneOf(Disc(l.Media[0])), $"{l}: Normal");
                Assert.AreEqual(SurfaceTone.Chosen, TsSurface.ToneOf(Disc(l.Media[2])), $"{l}: Selected wears the chosen tone");
                Assert.AreEqual(SurfaceTone.Chosen, TsSurface.ToneOf(Disc(l.Media[3])), $"{l}: CTA + Selected wears the Selected tone");
                Assert.AreEqual(SurfaceTone.Chosen, TsSurface.ToneOf(l.Guide), $"{l}: the Button too");
                Assert.IsTrue(l.Media[2].ClassListContains(TsIconButton.Block + "--strong") && !l.Media[0].ClassListContains(TsIconButton.Block + "--strong"), $"{l}: the state class");
            }
        }

        [Test]
        public void TheBarsLitItem_LitIsTheCta_ChosenTooIsTheStrongFaceStillLit()
        {
            foreach (var l in _looks)
            {
                var lit = l.Bar;
                Assert.IsTrue(lit.HighlightShown && !lit.HighlightChosen, $"{l}: precondition: ✦ lit, Explore chosen");
                Assert.AreNotEqual(LineMark.None, TsSurface.MarkOf(lit.HiFace) & LineMark.Cta, $"{l}: lit: the CTA line");
                Assert.AreEqual(SurfaceTone.Normal, TsSurface.ToneOf(lit.HiFace), $"{l}: lit only: the normal face");
                var chosen = l.BarChosen;
                Assert.AreNotEqual(LineMark.None, TsSurface.MarkOf(chosen.HiFace) & LineMark.Cta, $"{l}: chosen: still lit");
                Assert.IsTrue(chosen.Hi.ClassListContains(TsIconButton.Block + "--strong"), $"{l}: chosen: the strong state");
                Assert.AreEqual(SurfaceTone.Chosen, TsSurface.ToneOf(chosen.HiFace), $"{l}: chosen: the chosen tone");
            }
        }

        [UnityTest]
        public IEnumerator AnIconLabel_ThatDoesNotFit_DropsWhole_NeverOverlapsANeighbour()
        {
            var labels = new Dictionary<string, string> { [TsIcons.Animate] = "Animate the model", [TsIcons.Compose] = "Compose it", [TsIcons.OnTheWall] = "On the wall" };
            var narrow = new VisualElement { style = { flexDirection = FlexDirection.Row, width = 132f } };
            var tight = new[] { TsIcons.Animate, TsIcons.Compose, TsIcons.OnTheWall }.Select(f => new TsIconButton(f)).ToArray();
            foreach (var b in tight) narrow.Add(b);
            var wide = new VisualElement { style = { flexDirection = FlexDirection.Row, width = PageWidthPx, justifyContent = Justify.SpaceAround } };
            var roomy = new TsIconButton(TsIcons.Map);
            wide.Add(roomy);
            _looks[0].Root.Add(narrow);
            _looks[0].Root.Add(wide);
            try
            {
                ThemeController.SetIconLabels(true, labels);
                for (int f = 0; f < 12; f++) yield return null;
                Assert.IsTrue(roomy.LabelShown != "" && roomy.LabelFits, "precondition: a label with room shows");
                Assert.IsFalse(tight[0].LabelFits, "«Animate the model» has no room in a 44 pt slot: it drops whole");
                var shown = tight.Where(b => b.LabelFits).Select(b => b.Q<TsText>(className: TsIconButton.Block + "__label").worldBound).ToList();
                for (int a = 0; a < shown.Count; a++)
                    for (int b = a + 1; b < shown.Count; b++)
                        Assert.IsFalse(shown[a].Overlaps(shown[b]), "two shown labels never overlap");
                Assert.IsTrue(shown.All(r => r.xMin >= narrow.worldBound.xMin - 0.5f && r.xMax <= narrow.worldBound.xMax + 0.5f), "a shown label stays inside its row");
            }
            finally
            {
                ThemeController.SetIconLabels(false, null);
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_TheStatesPage_InTheFourLooks()
        {
            foreach (var l in _looks)
            {
                foreach (var o in _looks) o.Root.style.display = o == l ? DisplayStyle.Flex : DisplayStyle.None;
                for (int f = 0; f < 6; f++) yield return null;
                var prev = RenderTexture.active;
                RenderTexture.active = _texture;
                var tex = new Texture2D(_texture.width, _texture.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, _texture.width, _texture.height), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                try { System.IO.File.WriteAllBytes(TestEvidence.PathFor("ArScreen", "states_" + l.Style + "_" + l.Mode + ".png"), tex.EncodeToPNG()); }
                finally { Object.DestroyImmediate(tex); }
            }
            Assert.Pass("printed");
        }

        private static string ComponentStateName(int k) => new[] { "Normal", "CTA", "Selected", "CTA + Selected" }[k];
    }
}
