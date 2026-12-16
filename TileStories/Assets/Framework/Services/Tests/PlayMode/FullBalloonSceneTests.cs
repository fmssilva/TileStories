using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // The App tab's Full balloon (AT-23/26/33, OT-60/61/62) in the four looks over the wall's picture, its specimen as the OT2 board's
    // compBoard draws it: a balloon alone, + its line, + its tape, a short and a long line, one pulled from far left (held at 45 deg),
    // and the main balloon (a body with words, no tape). On a real runtime panel drawing into a texture (no Game view, no focus), read
    // back from the view's layout and its parts' resolved faces; the four looks printed side by side:
    // TestEvidence/Services/FullBalloon_looks.png.
    [Category("Services")]
    public class FullBalloonSceneTests
    {
        private const int MaxFrames = 240;
        private const float W = 390f, H = 640f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        // name, role, icon, centre, tied at (null: no line), tape words
        private static readonly (string Name, string Role, string Icon, Vector2 C, Vector2? From, string Tape)[] Cases =
        {
            ("alone", "media", "image", new(62, 120), null, ""),
            ("line", "media", "image", new(195, 120), new Vector2(175, 250), ""),
            ("tape", "media", "image", new(328, 120), new Vector2(345, 250), "Media"),
            ("short", "save", "heart", new(80, 330), new Vector2(96, 410), "Save"),
            ("long", "story", "info", new(195, 330), new Vector2(165, 630), "About"),
            ("pulled", "guide", "sparkles", new(70, 470), new Vector2(-200, 560), "Guide"),
        };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public readonly List<FullBalloonView> Views = new();
            public FullBalloonView Main;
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
            _texture = new RenderTexture((int)(W * Looks.Length), (int)H, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("FullBalloonSceneTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            var backdrop = AssetDatabase.LoadAssetAtPath<Texture2D>(FrameworkPaths.ServicesRoot + "/Dev/ComponentGallery/Backdrop.jpg");
            _looks.Clear();
            for (int i = 0; i < Looks.Length; i++) _looks.Add(Build(document.rootVisualElement, Looks[i].style, Looks[i].mode, i * W, backdrop));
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

        private bool Ready() => _looks.All(l => l.Views.All(v => v.Face.layout.height > 1f) && l.Main.Face.layout.height > 1f);

        private static Look Build(VisualElement top, string style, string mode, float x, Texture2D backdrop)
        {
            var root = new VisualElement { name = style + "-" + mode };
            root.style.position = Position.Absolute;
            root.style.left = x;
            root.style.width = W;
            root.style.height = H;
            root.style.overflow = Overflow.Hidden;
            ThemeController.ApplyLook(root, style, mode);
            if (backdrop != null) root.Add(new Image { image = backdrop, scaleMode = ScaleMode.ScaleAndCrop, style = { position = Position.Absolute, left = 0, top = 0, right = 0, bottom = 0 } });
            var l = new Look { Style = style, Mode = mode, Root = root };
            foreach (var c in Cases)
            {
                var v = new FullBalloonView(new TsIconButton(c.Icon, "glass") { Role = c.Role, name = c.Name }) { Tape = c.Tape };
                root.Add(v);
                v.Tie(c.C, c.From);
                l.Views.Add(v);
            }
            // - the main balloon: a body with words, its line from below, no tape (OT-61)
            var body = FullBalloonView.Body();
            body.style.width = 180;
            body.style.height = 205;
            body.style.paddingLeft = body.style.paddingRight = 22;
            body.style.paddingTop = 40;
            body.Add(new TsText("Royal government", "eyebrow"));
            body.Add(new TsText("The Ribeira Palace", "title") { style = { whiteSpace = WhiteSpace.Normal } });
            l.Main = new FullBalloonView(body);
            root.Add(l.Main);
            l.Main.Tie(new Vector2(300, 480), new Vector2(285, 630));
            top.Add(root);
            return l;
        }

        [UnityTest]
        public IEnumerator EachPart_SitsOnTheLine_TheBalloonTurnsToIt_TheTapeInItsPaperAndInk_InEveryLook()
        {
            foreach (var l in _looks)
            {
                for (int i = 0; i < Cases.Length; i++)
                {
                    var c = Cases[i];
                    var v = l.Views[i];
                    string at = l + " " + c.Name;
                    if (c.From == null)
                    {
                        Assert.AreEqual(0, v.LinePoints.Count, at + ": no line");
                        Assert.IsFalse(v.TapeShown, at + ": no tape without a line");
                        Assert.AreEqual(0f, v.TurnDeg, at + ": upright");
                        continue;
                    }
                    Assert.AreEqual(c.From.Value, v.LinePoints[0], at + ": the line from where it is tied");
                    Assert.AreEqual(v.Knot, v.LinePoints[v.LinePoints.Count - 1], at + ": to the knot");
                    Assert.LessOrEqual(Mathf.Abs(v.TurnDeg), FullBalloonRule.CapDeg + 1e-3f, at + ": at most 45 deg");
                    // - the knot at the foot of the drawn pear: the face's bottom centre, turned
                    var face = v.Face;
                    var bottom = face.LocalToWorld(new Vector2(face.layout.width / 2f, face.layout.height));
                    var knotWorld = v.parent.LocalToWorld(v.Knot);
                    Assert.Less(Vector2.Distance(bottom, knotWorld), 1.5f, at + ": the knot on the pear's foot (" + bottom + " vs " + knotWorld + ")");
                    if (c.Tape == "") { Assert.IsFalse(v.TapeShown, at + ": no words, no tape"); continue; }
                    Assert.IsTrue(v.TapeShown, at + ": the tape");
                    Assert.Less(Vector2.Distance(v.TapeAt, FullBalloonRule.Along(v.LinePoints, FullBalloonRule.TapeAlong)), 0.01f, at + ": 16 px up the line");
                    Assert.GreaterOrEqual(v.TapeWidth, FullBalloonRule.TapeMinW, at);
                    var frame = face.Q<TsRoughFrame>("frame");
                    Assert.IsNotNull(frame?.Spec, at + ": the pear is drawn");
                    Assert.AreEqual(HandShapeKind.Balloon, frame.Spec.Shape, at + ": a pear, not a disc");
                    Assert.Less(ColourGap(v.TapeFace, frame.Spec.Face), 0.02f, at + ": the tape in the balloon's paper");
                    Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(v.TapeInk, v.TapeFace), 4.5f, at + ": its words read on it");
                }
                Assert.AreEqual(FullBalloonRule.CapDeg, l.Views[5].TurnDeg, 1e-3f, l + ": pulled from far left: held at the cap");
                Assert.IsFalse(l.Main.TapeShown, l + ": the main balloon has no tape (OT-61)");
                Assert.AreEqual(HandShapeKind.Balloon, l.Main.Face.Q<TsRoughFrame>("frame").Spec.Shape, l + ": the main balloon is the same pear");
            }
            yield return Print("FullBalloon_looks");
        }

        private static float ColourGap(Color a, Color b) => Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b)));

        private IEnumerator Print(string name)
        {
            yield return null;
            var prev = RenderTexture.active;
            RenderTexture.active = _texture;
            var tex = new Texture2D(_texture.width, _texture.height, TextureFormat.RGBA32, false);
            try
            {
                tex.ReadPixels(new Rect(0, 0, _texture.width, _texture.height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(TestEvidence.PathFor("Services", name + ".png"), tex.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = prev;
                Object.DestroyImmediate(tex);
            }
        }
    }
}
