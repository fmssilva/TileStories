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
    // The kit's later views and the three label families, resolved in four looks.
    // The kit's later views (segmented, slider, tile, stamp, sheet, top bar, dialog, bubble, badge, progress, media frame, chip row,
    // masked image) built under the four look roots (ThemeController.ApplyLook: Premium / Playful x light / dark) on a real runtime panel
    // (the shared PanelSettings' copy drawing into a texture, on a host the scene never saves), read back from resolvedStyle: what each view promises in
    // every look. The families: app chrome (the search pill: a chip over the camera), wall content (a picture in the look's motif under a
    // display title) and system notices (TsNotice) each read as ground, face and shape; every two differ in at least two (the Lab's
    // test15k [families]); no notice is glass, serif or drawn; no chrome takes a motif.
    [Category("Services")]
    public class ComponentKitViewTests
    {
        private const int MaxFrames = 240;
        // Layout rounding on a panel (px)
        private const float LayoutTolerancePx = 1.5f;
        // Glass is a ground that lets the camera through
        private const float GlassAlphaBelow = 0.95f;
        // The Lab's ink / paper split on the ground's luminance (dsSigns)
        private const float InkInDarkAbove = 0.5f, InkInLightBelow = 0.12f;
        private const float PageWidthPx = 390f, PageHeightPx = 1400f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public TsSegmented Seg, SegList;
            public TsSlider Slider;
            public TsProgress Bar, Ring, Segments;
            public TsChipRow Over, Fits;
            public TsBubble BubbleDown;
            public TsStamp StampS, StampL, StampSlot;
            public TsSheet Sheet;
            public TsDialog Dialog;
            public TsTopBar Compact;
            public TsBadge Correct;
            public TsMediaFrame Media, MediaArch;
            public TsMaskedImage LookMasked;
            public TsChip Chrome;
            public TsText ContentTitle;
            public VisualElement Content;
            public TsNotice System;
            public override string ToString() => Style + " " + Mode;
        }

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _top;
        private readonly List<Look> _looks = new();

        // One runtime panel (the shared PanelSettings' copy drawing into a texture: the app's own text and theme sheet, no Game view,
        // no focus), on a host the scene never saves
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
            _host = new GameObject("ComponentKitViewTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _top = document.rootVisualElement;
            _looks.Clear();
            foreach (var (style, mode) in Looks) _looks.Add(Build(style, mode));
            for (int f = 0; f < MaxFrames && !Ready(); f++)
            {
                // - one player-loop frame: the panel lays out
                yield return null;
            }
            Assert.IsTrue(Ready(), $"the four looks never laid out within {MaxFrames} editor frames -- SETUP (panel) is wrong");
            // - a second pass for what the first layout decides (the segmented list, the chip row's fade, the squares)
            for (int f = 0; f < 6; f++) yield return null;
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _looks.All(l => l.Slider.Track.layout.width > 0f && l.StampS.layout.height > 0f && l.Over.Scroll.contentContainer.layout.width > 0f);

        private Look Build(string style, string mode)
        {
            var root = new VisualElement { name = style + "-" + mode };
            root.style.position = Position.Absolute;
            root.style.width = PageWidthPx;
            root.style.height = PageHeightPx;
            ThemeController.ApplyLook(root, style, mode);
            var l = new Look { Style = style, Mode = mode, Root = root };
            l.Seg = new TsSegmented(new[] { "Then", "Both", "Now" }, 1, style == "playful" ? "fill" : "thumb");
            l.SegList = new TsSegmented(new[] { "InternacionalizaçãoInternacional", "Phone", "English" }, 0);
            l.Slider = new TsSlider("Then", 0.25f);
            l.Bar = new TsProgress("bar", 0.4f);
            l.Ring = new TsProgress("ring", 0.5f);
            l.Segments = new TsProgress(2, 4, "2 of 4");
            l.Over = new TsChipRow();
            foreach (string w in new[] { "Story", "Media", "Guides", "Play", "Visit", "History", "Family", "Art" }) l.Over.Add(new TsChip(w));
            l.Fits = new TsChipRow();
            l.Fits.Add(new TsChip("Story"));
            l.BubbleDown = new TsBubble("Tap a tile to hear its story.", "down");
            l.StampS = new TsStamp(true, "church", null, "s");
            l.StampL = new TsStamp(true, "church", null, "l");
            l.StampSlot = new TsStamp(false, "church", null, "s");
            var sheetBox = new VisualElement();
            sheetBox.style.height = 400;
            l.Sheet = new TsSheet("Ribeira Palace", "Royal");
            sheetBox.Add(l.Sheet);
            var dialogBox = new VisualElement();
            dialogBox.style.height = 300;
            l.Dialog = new TsDialog("Stop the tour?", "You can pick it up later.");
            l.Dialog.Action("Stop", "text");
            l.Dialog.Action("Keep going");
            l.Dialog.Stacked = true;
            dialogBox.Add(l.Dialog);
            l.Compact = new TsTopBar("Ribeira Palace", "close", "settings", true, "glass");
            l.Correct = new TsBadge("Right", "correct");
            l.Media = new TsMediaFrame(null, "A caption");
            l.MediaArch = new TsMediaFrame(null, "", "arch");
            l.LookMasked = new TsMaskedImage();
            l.LookMasked.style.height = 120;
            // the three families
            l.Chrome = new TsChip("Search the wall", "suggestion") { Icon = "search", OverMedia = true };
            var plate = new TsMaskedImage();
            plate.style.height = 120;
            l.ContentTitle = new TsText("The twin-tower church", "title");
            l.Content = new VisualElement { name = "content" };
            l.Content.Add(plate);
            l.Content.Add(l.ContentTitle);
            l.System = new TsNotice("You are offline.", "system", "warn");
            foreach (var e in new VisualElement[] { l.Seg, l.SegList, l.Slider, l.Bar, l.Ring, l.Segments, l.Over, l.Fits, l.BubbleDown, l.StampS, l.StampL, l.StampSlot,
                         sheetBox, dialogBox, l.Compact, l.Correct, l.Media, l.MediaArch, l.LookMasked, l.Chrome, l.Content, l.System })
            {
                // - the page is taller than the panel: nothing shrinks to fit it (a part's own height is what is measured)
                e.style.flexShrink = 0f;
                root.Add(e);
            }
            _top.Add(root);
            return l;
        }

        // ----- the families (step 3) -----

        private (string ground, string face, string shape) Signs(Look l, VisualElement part, VisualElement words, bool picture)
        {
            var hand = Hand(part);
            var bg = hand != null ? hand.Face : part.resolvedStyle.backgroundColor;
            string ground;
            if (picture) ground = "picture";
            else if (bg.a < GlassAlphaBelow) ground = "glass";
            else
            {
                float lum = 0.2126f * bg.linear.r + 0.7152f * bg.linear.g + 0.0722f * bg.linear.b;
                ground = (l.Mode == "dark" ? lum > InkInDarkAbove : lum < InkInLightBelow) ? "ink" : "paper";
            }
            var font = words.resolvedStyle.unityFontDefinition.fontAsset;
            Assert.IsNotNull(font, $"{l}: the words of {part.name} draw with a font asset");
            string face = font.name.Contains("Fraunces") ? "serif" : font.name.Contains("Fredoka") ? "rounded" : "sans";
            var masked = part as TsMaskedImage ?? part.Q<TsMaskedImage>();
            float radius = part.resolvedStyle.borderTopLeftRadius, half = part.layout.height / 2f;
            string shape = masked != null && masked.MotifShown != "soft" ? masked.MotifShown
                : hand != null ? (hand.Shape == HandShapeKind.Pill ? "pill" : "rect")
                : radius >= half - LayoutTolerancePx ? "pill" : "rect";
            _measured += $" [{part.name}: radius {radius:0.#}, height {part.layout.height:0.#}, ground {bg}]";
            return (ground, face, shape);
        }

        private string _measured = "";

        private static HandSpec Hand(VisualElement part) => part.Children().OfType<TsRoughFrame>().FirstOrDefault()?.Spec;

        private static Color Ground(VisualElement part) => Hand(part)?.Face ?? part.resolvedStyle.backgroundColor;

        private static int Differ((string g, string f, string s) a, (string g, string f, string s) b) =>
            (a.g != b.g ? 1 : 0) + (a.f != b.f ? 1 : 0) + (a.s != b.s ? 1 : 0);

        [Test]
        public void TheThreeLabelFamilies_DifferInTwoOfGroundFaceShape_InEveryLook()
        {
            foreach (var l in _looks)
            {
                var chrome = Signs(l, l.Chrome, l.Chrome.Q<Label>("words"), false);
                var content = Signs(l, l.Content, l.ContentTitle, true);
                var system = Signs(l, l.System, l.System.Q<Label>("words"), false);
                string seen = $"{l}: chrome {chrome}, content {content}, system {system};{_measured}";
                _measured = "";
                Assert.GreaterOrEqual(Differ(chrome, content), 2, seen);
                Assert.GreaterOrEqual(Differ(chrome, system), 2, seen);
                Assert.GreaterOrEqual(Differ(content, system), 2, seen);
                Assert.AreNotEqual("glass", system.ground, "a system notice is never glass: " + seen);
                Assert.AreNotEqual("serif", system.face, "a system notice is never serif: " + seen);
                Assert.IsFalse(new[] { "arch", "scallop", "cartouche", "drawn" }.Contains(chrome.shape), "app chrome never takes the motif: " + seen);
            }
            var premium = Signs(_looks[0], _looks[0].Content, _looks[0].ContentTitle, true);
            Assert.AreEqual(("picture", "serif", "arch"), premium, "Premium's wall content: the picture in its Arch motif under the serif display");
        }

        // ----- the views -----

        [Test]
        public void Segmented_TheChosenSegment_ShowsTheLooksPick_AndAWordTooWide_MakesAList()
        {
            foreach (var l in _looks)
            {
                var on = l.Seg.Items[1];
                Assert.IsTrue(on.ClassListContains("ts-seg__item--on"), $"{l}: the chosen segment is marked");
                var expected = Token(l, l.Style == "playful" ? "--ts-accent" : "--ts-surface");
                AssertColour(expected, Ground(on), $"{l}: the chosen segment's ground ({(l.Style == "playful" ? "accent fill" : "raised thumb")})");
                AssertColour(new Color(0, 0, 0, 0), Ground(l.Seg.Items[0]), $"{l}: an unchosen segment lays no ground");
                Assert.IsFalse(l.Seg.IsList, $"{l}: short words stay segments");
                Assert.IsTrue(l.SegList.IsList, $"{l}: a word wider than its segment turns the group into a list of rows");
            }
        }

        [Test]
        public void Slider_FillAndKnob_FollowItsValue()
        {
            foreach (var l in _looks)
            {
                var fill = l.Slider.Track.Q(className: "unity-base-slider__fill");
                var tracker = l.Slider.Track.Q(className: "unity-base-slider__tracker");
                Assert.IsNotNull(fill, "precondition: Unity's slider fill is on");
                Assert.Greater(tracker.layout.width, 0f, "precondition: the track is laid out");
                AssertColour(Token(l, "--ts-accent"), fill.resolvedStyle.backgroundColor, $"{l}: the fill is the accent");
                var knob = l.Slider.Track.Q("knob");
                Assert.AreEqual(Px(l, "--ts-slider-thumb"), knob.layout.width, LayoutTolerancePx, $"{l}: the knob is --ts-slider-thumb wide");
                Assert.AreEqual("25%", l.Slider.Q<Label>("value").text, $"{l}: the value in words");
            }
        }

        [Test]
        public void Progress_BarRingAndSegments_ShowHowFar()
        {
            foreach (var l in _looks)
            {
                var track = l.Bar.Q("track");
                var fill = l.Bar.Q("fill");
                Assert.Greater(track.layout.width, 0f, "precondition: the bar is laid out");
                Assert.AreEqual(0.4f * track.layout.width, fill.layout.width, LayoutTolerancePx, $"{l}: the bar's fill is its share of the track");
                var ring = l.Ring.Q("ring");
                Assert.AreEqual(Px(l, "--ts-segment-height"), ring.resolvedStyle.borderTopWidth, 0.01f, $"{l}: the ring's track is --ts-segment-height");
                AssertColour(Token(l, "--ts-accent"), ring.resolvedStyle.color, $"{l}: the ring's arc draws in the accent");
                var segs = l.Segments.Query(className: "ts-progress__seg").ToList();
                Assert.AreEqual(4, segs.Count, $"{l}: one segment per step");
                Assert.IsTrue(segs[0].ClassListContains("ts-progress__seg--read") && segs[1].ClassListContains("ts-progress__seg--on") && !segs[2].ClassListContains("ts-progress__seg--read"),
                    $"{l}: the read step, the current one, the rest");
            }
        }

        [Test]
        public void ChipRow_FadesOnlyWhileItOverflows()
        {
            foreach (var l in _looks)
            {
                Assert.IsTrue(l.Over.Over, $"{l}: eight chips overflow the row");
                Assert.AreEqual(DisplayStyle.Flex, l.Over.Q("fade").resolvedStyle.display, $"{l}: an overflowing row shows its far-edge fade");
                Assert.AreEqual(Px(l, "--ts-space-6"), l.Over.Q("fade").layout.width, LayoutTolerancePx, $"{l}: the fade is --ts-space-6 wide");
                Assert.IsFalse(l.Fits.Over, $"{l}: one chip fits");
                Assert.AreEqual(DisplayStyle.None, l.Fits.Q("fade").resolvedStyle.display, $"{l}: a row that fits shows no fade");
            }
        }

        [Test]
        public void Bubble_PlayfulDrawsTheRoughFrame_PremiumItsOwnGroundAndTail()
        {
            foreach (var l in _looks)
            {
                bool playful = l.Style == "playful";
                Assert.AreEqual(playful ? DisplayStyle.Flex : DisplayStyle.None, l.BubbleDown.Rough.resolvedStyle.display, $"{l}: the rough frame only in Playful");
                Assert.AreEqual(playful ? DisplayStyle.None : DisplayStyle.Flex, l.BubbleDown.Q("tail").resolvedStyle.display, $"{l}: Premium's drawn tail");
                if (playful)
                {
                    Assert.AreEqual(Px(l, "--ts-bubble-tail"), l.BubbleDown.Rough.Tail, 0.01f, $"{l}: the rough tail's depth is --ts-bubble-tail");
                    Assert.AreEqual("bottom", l.BubbleDown.Rough.TailSide, $"{l}: a tail down sits on the bottom side");
                    Assert.AreEqual(Px(l, "--ts-bubble-tail"), l.BubbleDown.resolvedStyle.paddingBottom, LayoutTolerancePx, $"{l}: the bubble's room for its tail");
                    Assert.AreEqual(l.BubbleDown.layout.height, l.BubbleDown.Rough.layout.height, LayoutTolerancePx, $"{l}: the drawn frame covers the bubble, its tail's room too");
                    var words = l.BubbleDown.Rough.WorldToLocal(l.BubbleDown.Q("words").worldBound);
                    Assert.Greater(l.BubbleDown.Rough.BodyRect().yMax, words.yMax - LayoutTolerancePx, $"{l}: the words stay inside the drawn body");
                }
                else
                {
                    AssertColour(Token(l, "--ts-surface"), l.BubbleDown.resolvedStyle.backgroundColor, $"{l}: a solid bubble on the surface");
                    Assert.AreEqual(Px(l, "--ts-bubble-tail"), l.BubbleDown.resolvedStyle.marginBottom, LayoutTolerancePx, $"{l}: room under it for its tail");
                }
            }
        }

        [Test]
        public void Stamp_IsSquare_SizedInThumbs_TheSealOnlyWhenCollected()
        {
            foreach (var l in _looks)
            {
                float thumb = Px(l, "--ts-thumb-size");
                Assert.AreEqual(thumb, l.StampS.layout.width, LayoutTolerancePx, $"{l}: s is one thumb wide");
                Assert.AreEqual(2f * thumb, l.StampL.layout.width, LayoutTolerancePx, $"{l}: l is two thumbs wide");
                Assert.AreEqual(l.StampL.layout.width, l.StampL.layout.height, LayoutTolerancePx, $"{l}: a stamp is square");
                Assert.AreEqual(DisplayStyle.Flex, l.StampS.Q("seal").resolvedStyle.display, $"{l}: a collected stamp shows its seal");
                Assert.AreEqual(DisplayStyle.None, l.StampSlot.Q("seal").resolvedStyle.display, $"{l}: a slot shows none");
                AssertColour(Token(l, "--ts-accent"), new Color(l.StampS.resolvedStyle.borderTopColor.r, l.StampS.resolvedStyle.borderTopColor.g, l.StampS.resolvedStyle.borderTopColor.b, 1f),
                    $"{l}: a collected stamp's frame is the accent");
            }
        }

        [Test]
        public void Sheet_HalfIsHalfItsHost_FullATargetShortOfTheTop_PeekHidesItsBody()
        {
            foreach (var l in _looks)
            {
                float host = l.Sheet.layout.height;
                Assert.Greater(host, 0f, "precondition: the sheet's layer fills its host");
                Assert.AreEqual(host / 2f, l.Sheet.Surface.layout.height, LayoutTolerancePx, $"{l}: Half is half its host");
                Assert.AreEqual(DisplayStyle.None, l.Sheet.Q("dim").resolvedStyle.display, $"{l}: no scrim below Full");
            }
        }

        [UnityTest]
        public IEnumerator Sheet_TheGrabbersStops_FullAndPeek()
        {
            var l = _looks[0];
            l.Sheet.SetStop("full");
            for (int f = 0; f < 4; f++) yield return null;
            Assert.AreEqual(Px(l, "--ts-touch-target"), l.Sheet.Surface.layout.y, LayoutTolerancePx, "Full: a touch target short of the top");
            Assert.AreEqual(DisplayStyle.Flex, l.Sheet.Q("dim").resolvedStyle.display, "Full: the scrim behind it");
            l.Sheet.SetStop("peek");
            for (int f = 0; f < 4; f++) yield return null;
            Assert.AreEqual(DisplayStyle.None, l.Sheet.Q("body").resolvedStyle.display, "Peek: its title row only");
        }

        [Test]
        public void DialogTopBarAndBadge_KeepTheirPromises()
        {
            foreach (var l in _looks)
            {
                var buttons = l.Dialog.Panel.Query<TsButton>().ToList();
                Assert.AreEqual(2, buttons.Count, $"{l}: the dialog's two buttons");
                Assert.IsTrue(buttons.All(b => b.Full), $"{l}: Stacked: full width");
                Assert.LessOrEqual(l.Dialog.Panel.layout.width, Px(l, "--ts-drawer-max-width") + LayoutTolerancePx, $"{l}: the dialog keeps the drawer's max width");
                Assert.AreEqual("Ribeira Palace", l.Compact.Q<Label>("mid").text, $"{l}: compact: the title in the bar");
                Assert.AreEqual(DisplayStyle.None, l.Compact.Q("large").resolvedStyle.display, $"{l}: compact: no large title");
                AssertColour(Token(l, "--ts-chrome-band"), l.Compact.resolvedStyle.backgroundColor, $"{l}: the glass band");
                Assert.AreEqual(DisplayStyle.Flex, l.Correct.Q("check").resolvedStyle.display, $"{l}: a correct badge carries its check (never colour alone)");
            }
        }

        [Test]
        public void MediaFrameAndMaskedImage_TakeTheShapeTheDimAndTheLooksMotif()
        {
            foreach (var l in _looks)
            {
                Assert.IsNotNull(l.Media.Image.Material, $"{l}: the picture paints with its own TsMaskedImage material");
                Assert.AreNotSame(l.Media.Image.Material, l.MediaArch.Image.Material, $"{l}: one material copy per picture");
                Assert.AreEqual(0f, l.Media.Image.Material.GetFloat("_Motif"), $"{l}: Rounded: the soft motif");
                Assert.AreEqual(1f, l.MediaArch.Image.Material.GetFloat("_Motif"), $"{l}: Arch: the arch motif");
                float dim = l.Media.Image.Material.GetVector("_Dim").w;
                Assert.AreEqual(Token(l, "--ts-picture-dim").a, dim, 0.01f, $"{l}: the picture dim is --ts-picture-dim");
                Assert.AreEqual(Px(l, "--ts-radius-m"), l.Media.Image.Material.GetVector("_Size").z, 0.01f, $"{l}: the frame's corners on the medium radius");
                string own = l.Style == "premium" ? "arch" : "soft";
                Assert.AreEqual(own, l.LookMasked.MotifShown, $"{l}: a masked picture takes the look's Shape motif ({own})");
            }
            Assert.Greater(_looks[1].Media.Image.Material.GetVector("_Dim").w, 0f, "dark mode dims a picture");
        }

        // ----- reading the look -----

        private static Color Token(Look l, string token)
        {
            Color c = default;
            Assert.IsTrue(ThemeController.TryResolverFor(l.Root, out var r) && r.TryColour(token, out c), $"{l}: {token} resolves");
            return c;
        }

        private static float Px(Look l, string token)
        {
            float px = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(l.Root, out var r) && r.TryPixels(token, out px), $"{l}: {token} resolves");
            return px;
        }

        // Colours as the panel resolved them (8-bit) against the theme's value
        private static void AssertColour(Color expected, Color seen, string what)
        {
            Color32 a = expected, b = seen;
            Assert.IsTrue(Mathf.Abs(a.r - b.r) <= 1 && Mathf.Abs(a.g - b.g) <= 1 && Mathf.Abs(a.b - b.b) <= 1 && Mathf.Abs(a.a - b.a) <= 1, $"{what}: expected {a}, saw {b}");
        }
    }
}
