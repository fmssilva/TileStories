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
    // The App tab's button states on real parts in the four looks: the icon button, the Button, the Sub-row and the main bar's lit ✦.
    // AT-25 / AT-32 / AT-43 (the OT5 board, design_review/ot5/st__*.jpg; the gallery's States page): built under the four look roots
    // (ThemeController.ApplyLook) on a real runtime panel drawing into a texture, read back from resolvedStyle, the hand frame's spec
    // and TsHalo's last paint:
    //   - CTA: the gold halo inside the face, painted with GlowRule's values for the look (dark: far less light), the face a touch bigger;
    //   - Selected: the strong face -- Premium (hues off) the accent, Playful (hues on) its role's strong tone, never the Normal tone;
    //   - CTA + Selected: both; Normal and Selected carry no halo;
    //   - the bar's lit ✦: lit = the CTA (the normal face, the halo), chosen too = the strong accent face, still lit;
    //   - the Sub-row's open button is the Selected state.
    [Category("Services")]
    public class ButtonStatesSceneTests
    {
        private const int MaxFrames = 240;
        private const float PageWidthPx = 390f, PageHeightPx = 900f;
        private const float ColourTolerance = 0.02f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public TsIconButton[] Media;
            public TsButton Guide, GuideCta;
            public SubRowView SubRow;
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
            // - the bars choose and light once laid out; the halos paint on the next frames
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
            l.Guide = new TsButton("Guide", "tonal", "s") { Icon = "sparkles", Role = "guide", Selected = true };
            l.GuideCta = new TsButton("Guide", "tonal", "s") { Icon = "sparkles", Role = "guide", Cta = true };
            root.Add(l.Guide);
            root.Add(l.GuideCta);
            l.SubRow = new SubRowView();
            l.SubRow.AddButton("Guide", "sparkles", "guide");
            l.SubRow.AddButton("Media", "image", "media");
            l.SubRow.Open = 1;
            root.Add(l.SubRow);
            l.Bar = MainBar(0, 1);
            l.BarChosen = MainBar(1, 1);
            root.Add(l.Bar);
            root.Add(l.BarChosen);
            top.Add(root);
            return l;
        }

        // The main bar (Explore · ✦ · You), `chosen` chosen and `lit` lit, as the main screen draws it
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

        private static Color Token(VisualElement under, string token)
        {
            Assert.IsTrue(ThemeController.TryResolverFor(under, out var theme) && theme.TryColour(token, out var c), $"precondition: {token} resolves");
            theme.TryColour(token, out var colour);
            return colour;
        }

        private static float Distance(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);

        private static void Near(Color expected, Color actual, string what) =>
            Assert.Less(Distance(expected, actual), ColourTolerance * 3f, $"{what}: expected {expected}, got {actual}");

        private static Color FaceOf(Look l, VisualElement face)
        {
            if (!l.Playful) return face.resolvedStyle.backgroundColor;
            var frame = face.Q<TsRoughFrame>("frame");
            Assert.IsNotNull(frame?.Spec, $"{l}: precondition: Playful draws the face with the hand frame");
            return frame.Spec.Face;
        }

        [Test]
        public void Cta_TheGoldHaloWithTheLooksGlows_ATouchBigger_NormalAndSelectedUnlit()
        {
            foreach (var l in _looks)
            {
                var expected = GlowRule.Of(Resources.Load<ThemeAsset>("TileStories/Themes/Theme.default").ResolverFor(l.Dark ? "dark" : "light", new[] { l.Playful ? "style-balloons" : "style-glass" }));
                for (int k = 0; k < 4; k++)
                {
                    var halo = HaloOf(Disc(l.Media[k]));
                    bool lit = k % 2 == 1;
                    Assert.AreEqual(lit, halo != null, $"{l}: {ComponentStateName(k)}: lit = {lit}");
                    if (!lit) continue;
                    Assert.AreEqual(1, Disc(l.Media[k]).Query<TsHalo>().ToList().Count, $"{l}: {ComponentStateName(k)}: one halo, however often the state is set");
                    Assert.Greater(halo.Paints, 0, $"{l}: {ComponentStateName(k)}: the halo painted");
                    Assert.AreEqual((expected.HaloA, expected.RingW, expected.Rim, expected.Drop1A), (halo.Look.HaloA, halo.Look.RingW, halo.Look.Rim, halo.Look.Drop1A),
                        $"{l}: {ComponentStateName(k)}: the look's glows (AT-43)");
                    Near(Token(l.Root, "--ts-wall-mark"), halo.Gold, $"{l}: the wall's gold");
                    Assert.Greater(Disc(l.Media[k]).resolvedStyle.scale.value.x, 1.05f, $"{l}: {ComponentStateName(k)}: a touch bigger");
                }
                Assert.AreEqual(1f, Disc(l.Media[0]).resolvedStyle.scale.value.x, 0.001f, $"{l}: Normal at its size");
                Assert.IsNotNull(HaloOf(l.GuideCta), $"{l}: the Button lit too");
                Assert.AreEqual(TsHalo.Pill, HaloOf(l.GuideCta).Shape, $"{l}: the Button's halo follows its pill");
            }
        }

        [Test]
        public void Selected_TheStrongFace_PremiumTheAccent_PlayfulItsRolesStrongTone()
        {
            foreach (var l in _looks)
            {
                var normal = FaceOf(l, Disc(l.Media[0]));
                var selected = FaceOf(l, Disc(l.Media[2]));
                Near(selected, FaceOf(l, Disc(l.Media[3])), $"{l}: CTA + Selected wears the Selected face");
                if (l.Playful)
                {
                    float hue = ButtonStateRule.HueOf("media", Token(l.Root, "--ts-role-media-lip")).Value;
                    Near(ButtonStateRule.StrongOf(hue), selected, $"{l}: Media's strong tone (AT-32)");
                    Near(Token(l.Root, "--ts-role-media"), normal, $"{l}: Normal: Media's own role tone");
                    Near(ButtonStateRule.StrongOf(ButtonStateRule.HueOf("guide", Token(l.Root, "--ts-role-guide-lip")).Value), FaceOf(l, l.Guide), $"{l}: the Button's strong Guide tone");
                }
                else
                {
                    Near(Token(l.Root, "--ts-accent"), selected, $"{l}: Premium (hues off): the accent (AT-25)");
                    Near(Token(l.Root, "--ts-accent"), FaceOf(l, l.Guide), $"{l}: the Button too");
                }
                Assert.Greater(Distance(normal, selected), 0.2f, $"{l}: Selected never the Normal face");
                Assert.IsTrue(l.Media[2].ClassListContains(TsIconButton.Block + "--strong") && !l.Media[0].ClassListContains(TsIconButton.Block + "--strong"), $"{l}: the state class");
            }
        }

        [Test]
        public void SubRow_TheOpenButtonIsSelected()
        {
            foreach (var l in _looks)
            {
                Assert.IsTrue(l.SubRow.Buttons[1].Selected && !l.SubRow.Buttons[0].Selected, $"{l}: Media open = Selected, Guide not");
                Assert.AreEqual(ButtonStateRule.State.Selected, l.SubRow.Buttons[1].State, $"{l}: the App tab's Selected state");
            }
        }

        [Test]
        public void TheBarsLitItem_LitIsTheCta_ChosenTooIsTheStrongFaceStillLit()
        {
            foreach (var l in _looks)
            {
                var lit = l.Bar;
                Assert.IsTrue(lit.HighlightShown && !lit.HighlightChosen, $"{l}: precondition: ✦ lit, Explore chosen");
                Assert.IsNotNull(HaloOf(lit.HiFace), $"{l}: lit: the gold halo");
                Assert.IsFalse(lit.Hi.ClassListContains(TsNavBar.Block + "__hi--strong"), $"{l}: lit only: the normal face");
                var chosen = l.BarChosen;
                Assert.IsNotNull(HaloOf(chosen.HiFace), $"{l}: chosen: still lit");
                Assert.IsTrue(chosen.Hi.ClassListContains(TsNavBar.Block + "__hi--strong"), $"{l}: chosen: the strong face");
                var accent = Token(l.Root, "--ts-accent");
                Near(accent, FaceOf(l, chosen.HiFace), $"{l}: chosen: the accent face");
                Assert.Greater(Distance(FaceOf(l, lit.HiFace), accent), 0.2f, $"{l}: lit only: never the filled accent (OT-78)");
            }
        }

        // AT-96 (U-AT3a4, over UAR1 #10a's thick ink ring): Playful's CTA + Selected is ONE bold drawn line with the gold glow outside it
        // (the icon button, the bar's chosen ✦) -- no offset second ring in any state; Premium draws no frame
        [Test]
        public void PlayfulCtaSelected_OneBoldLine_TheGlowOutside_NoSecondRing()
        {
            foreach (var l in _looks.Where(x => x.Playful))
            {
                for (int k = 0; k < 4; k++)
                    Assert.Less(Disc(l.Media[k]).Q<TsRoughFrame>("frame").Spec.Ring.a, 0.01f, $"{l}: {ComponentStateName(k)}: no second ring");
                double normal = Disc(l.Media[0]).Q<TsRoughFrame>("frame").Spec.Lw, both = Disc(l.Media[3]).Q<TsRoughFrame>("frame").Spec.Lw;
                Assert.Greater(both, normal, $"{l}: CTA + Selected: the bold line ({both:0.00} over Normal's {normal:0.00})");
                Assert.IsNotNull(HaloOf(Disc(l.Media[3])), $"{l}: CTA + Selected: the gold glow");
                Assert.Less(l.BarChosen.HiFace.Q<TsRoughFrame>("frame").Spec.Ring.a, 0.01f, $"{l}: the bar's chosen ✦: no second ring");
                Assert.IsNotNull(HaloOf(l.BarChosen.HiFace), $"{l}: the bar's chosen ✦: the gold glow");
                Assert.Less(l.Bar.HiFace.Q<TsRoughFrame>("frame").Spec.Ring.a, 0.01f, $"{l}: the bar's lit ✦ alone: no ring");
            }
        }

        // The States page of each look, whole (its 390 x 900 panel), for the design review: TestEvidence/ArScreen/states_<style>_<mode>.png
        [UnityTest]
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
