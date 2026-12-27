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
    // The kit's later views and the three label families, in four looks.
    // Read back from resolvedStyle on a real panel: segmented, slider, sheet, bubble, progress, media frame, chip row, masked image.
    // Families (app chrome, wall content, system notices) differ in two of ground, face, shape; no notice is glass, serif or drawn.
    [Category("Services")]
    public class ComponentKitViewTests
    {
        private const int MaxFrames = 240;
        private const float LayoutTolerancePx = 1.5f;
        private const float GlassAlphaBelow = 0.95f;
        private const float InkInDarkAbove = 0.5f, InkInLightBelow = 0.12f;
        private const float PageWidthPx = 390f, PageHeightPx = 1400f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Look
        {
            public string Style, Mode;
            public VisualElement Root;
            public TsSegmented Seg, SegList, SegPlain, SegCompact;
            public TsShowFrame Scan;
            public TsSlider Slider;
            public TsProgress Bar, Segments;
            public TsChipRow Over, Fits;
            public TsBubble BubbleDown;
            public TsSheet Sheet;
            public TsMediaFrame Media;
            public TsMaskedImage LookMasked;
            public TsButton Chrome;
            public TsText ContentTitle;
            public VisualElement Content;
            public TsNotice System, Toast;
            public TsPanel Solid, Glass, Ink, Well;
            public TsButton Outline, OutlineBold, PillM;
            public TsSwitch SwitchOn, SwitchOff;
            public TsChoice Choice;
            public SubRowView SubRow;
            public TsMark Mark;
            public TsListRow Row;
            public TsList List;
            public TsHills Hills;
            public TsIcon IconTheme, IconLocal, IconBar;
            public VisualElement HillBox;
            public VisualElement TileRow, Transport;
            public TsMediaTile MediaTile;
            public TsCompare Compare;
            public TsIllustration Azulejo, Effect, CameraOff;
            public TsStatusDot Stop, Event;
            public TsProgress Time;
            public TsDots DotsPill;
            public VisualElement Picture;
            public readonly Dictionary<string, VisualElement> Mats = new();
            public int Taps;
            public override string ToString() => Style + " " + Mode;
        }

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _top;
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
            _host = new GameObject("ComponentKitViewTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _top = document.rootVisualElement;
            _looks.Clear();
            foreach (var (style, mode) in Looks) _looks.Add(Build(style, mode));
            for (int f = 0; f < MaxFrames && !Ready(); f++)
            {
                yield return null;
            }
            Assert.IsTrue(Ready(), $"the four looks never laid out within {MaxFrames} editor frames -- SETUP (panel) is wrong");
            for (int f = 0; f < 6; f++) yield return null;
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _looks.All(l => l.Slider.Track.layout.width > 0f && l.Over.Scroll.contentContainer.layout.width > 0f);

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
            l.SegPlain = new TsSegmented(new[] { "EN", "PT" }, 0);
            l.SegCompact = new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { Size = "compact" };
            l.Scan = new TsShowFrame { Look = TsShowFrame.ScanLook };
            l.Slider = new TsSlider("Then", 0.25f);
            l.Bar = new TsProgress("bar", 0.4f);
            l.Segments = new TsProgress(2, 4);
            l.Over = new TsChipRow();
            foreach (string w in new[] { "Story", "Media", "Guides", "Play", "Visit", "History", "Family", "Art" }) l.Over.Add(new TsChip(w));
            l.Fits = new TsChipRow();
            l.Fits.Add(new TsChip("Story"));
            l.BubbleDown = new TsBubble("Tap a tile to hear its story.", "down");
            var sheetBox = new VisualElement();
            sheetBox.style.height = 400;
            l.Sheet = new TsSheet("Ribeira Palace", "Royal");
            sheetBox.Add(l.Sheet);
            l.Media = new TsMediaFrame(null);
            l.LookMasked = new TsMaskedImage();
            l.LookMasked.style.height = 120;
            l.Chrome = new TsButton("Search the wall", "glass") { Icon = "search" };
            var plate = new TsMaskedImage();
            plate.style.height = 120;
            l.ContentTitle = new TsText("The twin-tower church", "title");
            l.Content = new VisualElement { name = "content" };
            l.Content.Add(plate);
            l.Content.Add(l.ContentTitle);
            l.System = new TsNotice("You are offline.", "system", "warn");
            l.Toast = new TsNotice("Tap a tile to hear its story.", "toast");
            l.Solid = new TsPanel("solid");
            l.Solid.Add(new TsText("A solid panel", "heading"));
            l.Well = new TsPanel("well");
            l.Outline = new TsButton("1x", "outline", "s");
            l.OutlineBold = new TsButton("No, thanks", "outline-bold");
            l.PillM = new TsButton("Back", "glass") { Icon = "back" };
            l.Solid.Add(l.Outline);
            l.Solid.Add(l.OutlineBold);
            l.Solid.Add(l.PillM);
            l.Well.Add(new TsText("When", "label"));
            l.Solid.Add(l.Well);
            l.Glass = new TsPanel("glass");
            l.Glass.Add(new TsText("Glass", "label"));
            l.Ink = new TsPanel("ink");
            l.Ink.Add(new TsText("Ink", "label"));
            l.SwitchOn = new TsSwitch(true);
            l.SwitchOff = new TsSwitch(false);
            l.Choice = new TsChoice("list");
            l.Choice.AddOption("Expert", "Dates and sources", "expert");
            l.Choice.AddOption("Fun", "Short stories", "people");
            l.Choice.Select(0);
            l.SubRow = new SubRowView { Shown = true };
            l.SubRow.AddKind("Gallery", "image");
            l.Mark = new TsMark("The marked line", "title");
            l.List = new TsList();
            l.Row = new TsListRow("Language", "English", "chat");
            l.Row.Tapped += () => l.Taps++;
            l.List.Add(l.Row);
            l.HillBox = new VisualElement();
            l.HillBox.style.height = 200;
            l.Hills = new TsHills();
            foreach (var hill in new[] { l.Hills.Back, l.Hills.Front })
            {
                hill.style.left = 0f;
                hill.style.right = 0f;
                hill.style.bottom = 0f;
            }
            l.Hills.Back.style.top = 20f;
            l.Hills.Front.style.top = 60f;
            l.HillBox.Add(l.Hills);
            l.IconTheme = new TsIcon("list");
            l.IconLocal = new TsIcon("list");
            l.IconLocal.AddToClassList("ts-navbar__disc-icon");
            l.IconBar = new TsIcon("list");
            l.IconBar.AddToClassList("ts-navbar__icon");
            l.TileRow = new VisualElement { name = "tile-row" };
            l.TileRow.style.flexDirection = FlexDirection.Row;
            l.TileRow.style.height = 120f;
            l.MediaTile = new TsMediaTile();
            l.TileRow.Add(l.MediaTile);
            l.Compare = new TsCompare { Framed = true };
            l.Transport = TsTransport.Row("transport");
            foreach (string key in new[] { "back10", "play", "fwd10" }) l.Transport.Add(TsTransport.Key(key, () => l.Taps++));
            l.Azulejo = new TsIllustration();
            l.Effect = new TsIllustration("effect");
            l.CameraOff = new TsIllustration("camera-off");
            l.Stop = new TsStatusDot("stop");
            l.Event = new TsStatusDot("event");
            l.Time = new TsProgress("time", 0f);
            l.Time.style.width = 320f;
            l.Time.Show(new List<TsProgress.Span>
            {
                new TsProgress.Span(0f, 96f, false, 1f, "1 The square"),
                new TsProgress.Span(99f, 120f, true, 0.4f, "2 The tower"),
                new TsProgress.Span(222f, 98f, false, 0f, "3 The quake"),
            }, true);
            l.Time.ShowKnob(147f);
            l.Picture = new VisualElement { name = "picture" };
            l.Picture.style.height = 60f;
            l.Picture.style.alignItems = Align.FlexStart;
            l.DotsPill = new TsDots(6, 3, "round") { Pill = true, Upto = true, name = "dots-pill" };
            l.Picture.Add(l.DotsPill);
            foreach (string kind in TsMaterial.Kinds)
            {
                var piece = new VisualElement { name = "mat-" + kind };
                piece.style.height = 60f;
                TsMaterial.Wear(piece, kind);
                l.Mats[kind] = piece;
            }
            foreach (var e in new VisualElement[] { l.List, l.HillBox, l.Mats["balloon"], l.Mats["frame"], l.SubRow, l.Seg, l.SegList, l.SegPlain, l.SegCompact, l.Scan, l.Slider, l.Bar, l.Segments, l.Over, l.Fits, l.BubbleDown,
                         sheetBox, l.Media, l.LookMasked, l.Chrome, l.Content, l.System, l.Toast, l.Solid, l.Glass, l.Ink, l.SwitchOn, l.SwitchOff, l.Choice, l.Mark, l.IconTheme, l.IconLocal, l.IconBar,
                         l.TileRow, l.Compare, l.Transport, l.Azulejo, l.Effect, l.CameraOff, l.Stop, l.Event, l.Time, l.Picture })
            {
                e.style.flexShrink = 0f;
                root.Add(e);
            }
            _top.Add(root);
            return l;
        }


        private (string ground, string face, string shape) Signs(Look l, VisualElement part, VisualElement words, bool picture)
        {
            var hand = Hand(part);
            var bg = Ground(part);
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
                : hand != null ? (hand.Shape == HandShapeKind.Pill || (hand.Shape == HandShapeKind.Box && hand.R >= hand.H / 2f - LayoutTolerancePx) ? "pill" : "rect")
                : radius >= half - LayoutTolerancePx ? "pill" : "rect";
            _measured += $" [{part.name}: radius {radius:0.#}, height {part.layout.height:0.#}, ground {bg}]";
            return (ground, face, shape);
        }

        private string _measured = "";

        private static string Frame(VisualElement part)
        {
            var f = part.Children().OfType<TsRoughFrame>().FirstOrDefault();
            return f == null ? " (no frame child)" : $" (frame {f.layout.width:0}x{f.layout.height:0}, {f.resolvedStyle.display}, part {part.layout.width:0}x{part.layout.height:0})";
        }

        private static HandSpec Hand(VisualElement part) => part.Children().OfType<TsRoughFrame>().FirstOrDefault()?.Spec;

        private static VisualElement Part(VisualElement view, string cls) => view.Q(className: cls) ?? throw new AssertionException($"{view.name}: a {cls} part");

        private static IEnumerable<(string what, VisualElement owner, HandShapeKind shape, string face)> DrawnParts(Look l) => new[]
        {
            ("solid panel", (VisualElement)l.Solid, HandShapeKind.Box, "--ts-surf-raised-n1-face"),
            ("glass panel", l.Glass, HandShapeKind.Box, ""),
            ("Ink plate", l.Ink, HandShapeKind.Box, ""),
            ("sheet", Part(l.Sheet, "ts-sheet"), HandShapeKind.Box, ""),
            ("choice", l.Choice.Q(className: "ts-choice__opt"), HandShapeKind.Box, ""),
            ("choice not chosen", l.Choice.Query(className: "ts-choice__opt").AtIndex(1), HandShapeKind.Box, ""),
            ("media frame", Part(l.Media, "ts-media__frame"), HandShapeKind.Box, ""),
            ("toast", l.Toast, HandShapeKind.Box, ""),
            ("brush mark", l.Mark, HandShapeKind.Brush, "--ts-el-role-guide"),
            ("list", l.List, HandShapeKind.Box, "--ts-surf-raised-n1-face"),
            ("hill behind", l.Hills.Back, HandShapeKind.Hill, "--ts-accent"),
            ("hill in front", l.Hills.Front, HandShapeKind.Hill, "--ts-sheet-open"),
            ("balloon material", l.Mats["balloon"], HandShapeKind.Box, "--ts-mat-balloon"),
            ("frame material", l.Mats["frame"], HandShapeKind.Box, "--ts-surf-raised-n1-face"),
        };

        [Test]
        public void EveryAppTabPart_WearsTheGenerator_InPlayfulOnly()
        {
            foreach (var l in _looks)
            {
                foreach (var (what, owner, shape, face) in DrawnParts(l))
                {
                    var spec = Hand(owner);
                    if (l.Style == "premium") { Assert.IsNull(spec, $"{l}: the {what} draws no hand frame in Premium"); continue; }
                    Assert.IsNotNull(spec, $"{l}: the {what} wears the hand generator" + Frame(owner));
                    Assert.AreEqual(shape, spec.Shape, $"{l}: the {what}'s shape");
                    Assert.Greater(spec.W, 0d, $"{l}: the {what}'s frame has its part's width");
                    AssertColour(face == "" ? new Color(0, 0, 0, 0) : Token(l, face), spec.Face, $"{l}: the {what}'s face ({(face == "" ? "clear" : face)})");
                }
                if (l.Style != "premium") AssertColour(Token(l, "--ts-surf-raised-n1-face"), l.Glass.resolvedStyle.backgroundColor, $"{l}: the glass panel's face is its own background (U-KIT-DOCKHEAD)");
            }
        }

        [UnityTest]
        public IEnumerator ListRow_ARealTap_FiresOnce()
        {
            foreach (var l in _looks)
            {
                foreach (var other in _looks) other.Root.style.display = other == l ? DisplayStyle.Flex : DisplayStyle.None;
                yield return null;
                yield return null;
                int before = l.Taps;
                yield return CardTestInput.Tap(l.Row.panel, l.Row.worldBound.center);
                yield return null;
                Assert.AreEqual(before + 1, l.Taps, $"{l}: a tap on the list row fires it once");
            }
        }

        [Test]
        public void TheSwitchKnob_SitsAtTheEnds_OffAtTheStartOnAtTheEnd_InBothStyles()
        {
            foreach (var l in _looks)
            {
                var off = Part(l.SwitchOff, "unity-toggle__input"); var offKnob = Part(l.SwitchOff, "ts-switch__knob");
                var on = Part(l.SwitchOn, "unity-toggle__input"); var onKnob = Part(l.SwitchOn, "ts-switch__knob");
                Assert.Less(offKnob.worldBound.center.x, off.worldBound.center.x, $"{l}: the knob of an off switch is in its start half");
                Assert.Greater(onKnob.worldBound.center.x, on.worldBound.center.x, $"{l}: the knob of an on switch is in its end half");
                Assert.AreEqual(off.worldBound.center.y, offKnob.worldBound.center.y, LayoutTolerancePx, $"{l}: the knob is centred across the track");
            }
        }

        [Test]
        public void Icon_ALocalStroke_WinsOverTheLooks_TheBarIconKeepsTheLooks()
        {
            foreach (var l in _looks)
            {
                Assert.IsTrue(ThemeController.TryResolverFor(l.IconTheme, out var theme), $"{l}: a resolver");
                Assert.IsTrue(theme.TryPixels(TsIcon.StrokeToken, out float look), $"{l}: the look has {TsIcon.StrokeToken}");
                Assert.IsTrue(l.IconLocal.customStyle.TryGetValue(TsIcon.LocalStroke, out float local), $"{l}: precondition: the bar's USS gives its disc icon an --icon-stroke");
                Assert.AreEqual(2f, local, 0.001f, $"{l}: the disc's line (the theme's --ts-navbar-disc-stroke)");
                Assert.AreEqual(local, l.IconLocal.Stroke, 0.001f, $"{l}: the disc icon draws at its own stroke, not the look's {look}");
                Assert.IsFalse(l.IconBar.customStyle.TryGetValue(TsIcon.LocalStroke, out float _), $"{l}: P10: no own line for a bar icon");
                Assert.AreEqual(l.IconTheme.Stroke, l.IconBar.Stroke, 0.001f, $"{l}: P10: a bar icon draws at the look's icon stroke");
            }
            Assert.IsTrue(_looks.Any(l => ThemeController.TryResolverFor(l.IconTheme, out var t) && t.TryPixels(TsIcon.StrokeToken, out float s) && Mathf.Abs(s - 2f) > 0.1f),
                "precondition: at least one look's stroke differs from the bar's, so the test can tell");
        }

        [Test]
        public void TheHills_ShowInPlayfulOnly()
        {
            foreach (var l in _looks)
            {
                Assert.AreEqual(l.Style == "playful" ? DisplayStyle.Flex : DisplayStyle.None, l.Hills.resolvedStyle.display, $"{l}: --ts-hills shows the hills in Playful only");
            }
        }

        [Test]
        public void ListRowStates_ChosenAndPressedMarkTheRow_AndAMaterialIsWornAndTakenOff()
        {
            foreach (var l in _looks)
            {
                l.Row.Chosen = true;
                l.Row.ShowPressed = true;
                Assert.IsTrue(l.Row.ClassListContains("ts-row--chosen") && l.Row.ClassListContains(TsParts.PressedClass), $"{l}: the row carries its states");
                l.Row.Chosen = false;
                l.Row.ShowPressed = false;
                var piece = l.Mats["frame"];
                Assert.AreEqual("frame", TsMaterial.Worn(piece), $"{l}: the piece wears the frame");
                TsMaterial.Wear(piece, "balloon");
                Assert.AreEqual("balloon", TsMaterial.Worn(piece), $"{l}: one material at a time");
                Assert.AreEqual(1, piece.Query<TsRoughFrame>().ToList().Count, $"{l}: one frame child however often it changes");
                TsMaterial.Wear(piece, null);
                Assert.AreEqual("", TsMaterial.Worn(piece), $"{l}: null takes it off");
                TsMaterial.Wear(piece, "frame");
            }
        }

        [UnityTest]
        public IEnumerator IconButtonStatus_TheDotShowsEachStateInItsColour_HalfAndMarkWhereDue_NoneWithoutAStatus()
        {
            var buttons = new List<(Look l, TsIconButton b)>();
            foreach (var l in _looks)
            {
                var b = new TsIconButton("ar") { Status = "ok" };
                l.Root.Add(b);
                buttons.Add((l, b));
            }
            for (int f = 0; f < 6; f++) yield return null;
            foreach (var (l, b) in buttons)
            {
                Assert.Greater(b.Dot.resolvedStyle.width, 0f, $"{l}: the dot shows");
                Assert.IsTrue(b.Dot.Beating, $"{l}: ok beats");
                var colours = new HashSet<(Color, Color)>();
                foreach (string st in new[] { "ok", "look", "limited", "error", "off" })
                {
                    b.Status = st;
                    yield return null;
                    colours.Add((b.Dot.resolvedStyle.backgroundColor, b.Dot.resolvedStyle.borderTopColor));
                    Assert.AreEqual(st == "look" || st == "limited", b.Dot.Q("half").resolvedStyle.display == DisplayStyle.Flex, $"{l} {st}: the half");
                }
                Assert.GreaterOrEqual(colours.Count, 4, $"{l}: ok, look, error and off differ in ground or ring");
                b.Status = "error";
                Assert.AreEqual("close", b.Dot.Q<TsIcon>("mark").Key, $"{l}: error marks a cross");
                Assert.IsFalse(b.Dot.Beating, $"{l}: error holds still");
                b.Status = "";
                yield return null;
                Assert.AreEqual(DisplayStyle.None, b.Dot.resolvedStyle.display, $"{l}: no status, no dot");
            }
        }

        [UnityTest]
        public IEnumerator IconButton_ATapLeavesNoFocusRing_TheKeyboardShowsIt()
        {
            var buttons = new List<(Look l, TsIconButton b)>();
            foreach (var l in _looks)
            {
                var b = new TsIconButton("ar", "glass");
                l.Root.Add(b);
                buttons.Add((l, b));
            }
            for (int f = 0; f < 4; f++) yield return null;
            foreach (var (l, b) in buttons)
            {
                var ring = b.Q(className: TsParts.RingClass);
                Assert.IsNotNull(ring, $"{l}: precondition: the button has its ring");
                using (var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = b.worldBound.center, button = 0 })) b.SendEvent(down);
                b.Focus();
                yield return null;
                Assert.AreEqual(b, b.focusController?.focusedElement, $"{l}: precondition: the tap focused it");
                Assert.IsFalse(b.ClassListContains(TsParts.KeyFocusClass), $"{l}: AT-117 a tap leaves no ring");
                if (l.Style == "premium") Assert.AreEqual(DisplayStyle.None, ring.resolvedStyle.display, $"{l}: AT-117 a tap leaves no ring");
                b.Blur();
                using (var key = KeyDownEvent.GetPooled('\t', KeyCode.Tab, EventModifiers.None)) b.SendEvent(key);
                b.Focus();
                yield return null;
                Assert.IsTrue(b.ClassListContains(TsParts.KeyFocusClass), $"{l}: AT-117 keyboard focus shows the ring");
                if (l.Style == "premium") Assert.AreEqual(DisplayStyle.Flex, ring.resolvedStyle.display, $"{l}: AT-117 keyboard focus shows the ring");
                b.Blur();
                yield return null;
                Assert.IsFalse(b.ClassListContains(TsParts.KeyFocusClass), $"{l}: the ring goes with the focus");
            }
        }

        [UnityTest]
        public IEnumerator IconButton_PlayfulDisc_HasTheRoundWobble()
        {
            var buttons = new List<(Look l, TsIconButton b)>();
            foreach (var l in _looks.Where(x => x.Style == "playful"))
            {
                var b = new TsIconButton("ar", "glass");
                l.Root.Add(b);
                buttons.Add((l, b));
            }
            for (int f = 0; f < 6; f++) yield return null;
            foreach (var (l, b) in buttons)
            {
                var disc = b.Q(className: TsIconButton.Block + "__disc");
                var hand = Hand(disc);
                Assert.IsNotNull(hand, $"{l}: precondition: the disc is drawn by hand");
                float round = 0f;
                Assert.IsTrue(ThemeController.TryResolverFor(l.Root, out var r) && r.TryNumber("--ts-wobble-round", out round), $"{l}: --ts-wobble-round resolves");
                Assert.LessOrEqual(hand.Amp, round + 0.01, $"{l}: the disc's wobble is the round one");
            }
        }

        [UnityTest]
        public IEnumerator Icon_APlainOne_DrawsAtItsLooksStroke()
        {
            var icons = new List<(Look l, TsIcon i)>();
            foreach (var l in _looks)
            {
                var i = new TsIcon("close");
                l.Root.Add(i);
                icons.Add((l, i));
            }
            for (int f = 0; f < 4; f++) yield return null;
            foreach (var (l, i) in icons)
                Assert.AreEqual(Px(l, TsIcon.StrokeToken), i.Stroke, 0.01f, $"{l}: the look's icon stroke (U-ICONS-1/2: Premium 1.5, Playful 2, valores.md)");
            Assert.AreEqual(2f, icons.First(p => p.l.Style == "playful" && p.l.Mode == "dark").i.Stroke, 0.01f, "U-ICONS-1: Playful 2 in both modes");
        }

        [UnityTest]
        public IEnumerator Panel_TheStage_LetsTheWallThrough()
        {
            var panels = new List<(Look l, TsPanel stage)>();
            foreach (var l in _looks)
            {
                var stage = new TsPanel("stage");
                l.Root.Add(stage);
                panels.Add((l, stage));
            }
            for (int f = 0; f < 4; f++) yield return null;
            foreach (var (l, stage) in panels)
            {
                Assert.AreEqual("stage", stage.Kind, $"{l}: the kind is known");
                if (l.Style == "premium")
                    AssertColour(Token(l, "--ts-surf-raised-n1-face"), Ground(stage), $"{l}: the stage's face");
                else
                {
                    Assert.IsTrue(stage.Q(className: TsParts.FrameClass).customStyle.TryGetValue(new CustomStyleProperty<Color>("--hand-face"), out Color hand), $"{l}: the hand frame's face");
                    AssertColour(Token(l, "--ts-surf-raised-n1-face"), hand, $"{l}: the hand frame's face is the one glass");
                }
            }
        }

        [UnityTest]
        public IEnumerator Panel_ANestedPanel_WearsItsOwnRelief_AndPlayfulsGlassItsLitRing()
        {
            var panels = new List<(Look l, TsPanel outer, TsPanel inner)>();
            foreach (var l in _looks)
            {
                var outer = new TsPanel("glass");
                var inner = new TsPanel("nested");
                inner.Add(new Label("Lights on at dusk"));
                outer.Add(inner);
                l.Root.Add(outer);
                panels.Add((l, outer, inner));
            }
            for (int f = 0; f < 6; f++) yield return null;
            foreach (var (l, outer, inner) in panels)
            {
                var volume = inner.Children().OfType<TsVolume>().First();
                Assert.AreEqual(DisplayStyle.Flex, volume.resolvedStyle.display, $"{l}: the nested panel shows its relief (AT-203/224)");
                Assert.AreEqual("nested", volume.Kind, $"{l}: ...its own kind, not the well's");
                Assert.Greater(volume.LayerCount, 0, $"{l}: ...drawn from --ts-surf-nested-volume/-drop");
                if (l.Style == "playful")
                    Assert.Greater(outer.Children().OfType<TsVolume>().First().LayerCount, 0, $"{l}: the glass panel's lit ring (--ts-surf-glass-drop, AT-224 B)");
            }
        }

        [UnityTest]
        public IEnumerator FieldButton_PlayfulChosen_LineAndWordsInOneInk()
        {
            var fields = new List<(Look l, TsField f)>();
            foreach (var l in _looks.Where(x => x.Style == "playful"))
            {
                var f = new TsField("button") { Lead = "All", Chosen = true, Open = true };
                l.Root.Add(f);
                fields.Add((l, f));
            }
            for (int i = 0; i < 6; i++) yield return null;
            foreach (var (l, f) in fields)
            {
                var hand = Hand(f.Box);
                Assert.IsNotNull(hand, $"{l}: precondition: the field is drawn by hand");
                var words = f.Box.Q<Label>(className: "ts-field__words");
                AssertColour(Token(l, LineRule.HandInk), HandShapeRule.Ink(hand), $"{l}: the hand line in the look's hand ink (U-CL KIT-U4A: the chosen's Selected form inks its words in the accent, the line stays the hand's)");
            }
        }

        [UnityTest]
        public IEnumerator IconButton_TheChosenDisc_ItsIconAtTheMarksFloorOnItsFace_InEveryLook()
        {
            const float MarksFloor = 3f;
            var buttons = new List<(Look l, TsIconButton b)>();
            foreach (var l in _looks)
            foreach (string form in new[] { ButtonStateRule.FormChecked, ButtonStateRule.FormStrong })
            {
                var b = new TsIconButton("full", "glass") { Form = form, Strong = true };
                l.Root.Add(b);
                buttons.Add((l, b));
            }
            for (int f = 0; f < 6; f++) yield return null;
            foreach (var (l, b) in buttons)
            {
                var face = Ground(b.DiscFace);
                var ink = b.Glyph.resolvedStyle.color;
                foreach (var picture in new[] { Color.white, Color.black })
                {
                    var under = Over(face, picture);
                    float ratio = UIAccessibility.ContrastRatio(Over(ink, under), under);
                    Assert.GreaterOrEqual(ratio, MarksFloor, $"{l} {b.Form}: the chosen disc's icon on its face over a {(picture == Color.white ? "light" : "dark")} picture: {ratio:0.0}:1 (AT-264 marks 3:1, md-15 Full)");
                }
            }
        }

        [UnityTest]
        public IEnumerator PointLayer_APointBeyondTheShownPart_WaitsWholeAtTheEdge_ItsTargetInside()
        {
            var layers = new List<(Look l, TsPointLayer layer, TsPointMarker right, TsPointMarker left)>();
            foreach (var l in _looks)
            {
                var host = new VisualElement();
                host.style.position = Position.Absolute;
                host.style.width = 300f;
                host.style.height = 200f;
                var layer = new TsPointLayer();
                host.Add(layer);
                l.Root.Add(host);
                var right = layer.Point(1, null);
                var left = layer.Point(2, null);
                layer.OnPicture(new Rect(-150f, 0f, 600f, 200f));
                layer.Box(0, new Rect(0.96f, 0.4f, 0.04f, 0.1f));
                layer.Box(1, new Rect(0f, 0.4f, 0.04f, 0.1f));
                layers.Add((l, layer, right, left));
            }
            for (int f = 0; f < 8; f++) yield return null;
            foreach (var (l, layer, right, left) in layers)
            {
                var view = layer.contentRect;
                foreach (var m in new[] { right, left })
                {
                    Assert.Greater(m.Reach, m.Half, $"{l}: precondition: the touch target is wider than the disc");
                    var at = new Vector2(m.resolvedStyle.left, m.resolvedStyle.top);
                    var target = new Rect(at.x - m.Reach, at.y - m.Reach, 2f * m.Reach, 2f * m.Reach);
                    Assert.IsTrue(target.xMin >= view.xMin - 0.5f && target.xMax <= view.xMax + 0.5f, $"{l}: point {m.Number}'s whole target {target} inside the shown part {view}");
                    float room = Mathf.Min(at.x - m.Half - view.xMin, view.xMax - at.x - m.Half);
                    Assert.GreaterOrEqual(room, m.Reach - m.Half - 0.5f, $"{l}: point {m.Number}'s disc a margin off the edge, never cut ({room:0.0} px)");
                }
            }
        }

        [Test]
        public void ThePanelSprites_AreRetired_FromTheKit()
        {
            foreach (var l in _looks.Where(x => x.Style == "playful"))
            foreach (var owner in new VisualElement[] { l.Solid, Part(l.Sheet, "ts-sheet") })
            {
                var frame = owner.Children().OfType<TsRoughFrame>().First();
                Assert.IsNull(frame.resolvedStyle.backgroundImage.texture, $"{l}: {owner.name}'s frame paints no 9-slice picture");
                Assert.IsNull(frame.resolvedStyle.backgroundImage.sprite, $"{l}: {owner.name}'s frame paints no 9-slice sprite");
            }
        }

        [Test]
        public void TheOutlines_HairlineByDefault_BoldAsTheNamedOption_AndThePillsSides()
        {
            foreach (var l in _looks)
            {
                Assert.AreEqual(Px(l, "--ts-button-pad"), l.PillM.resolvedStyle.paddingLeft, 0.01f, $"{l}: an M pill's sides are --ts-button-pad (AT-106, md-17)");
                Assert.AreEqual(Px(l, "--ts-button-pad"), l.PillM.resolvedStyle.paddingRight, 0.01f, $"{l}: ...both sides");
                if (l.Style == "playful") continue;
                Assert.IsNotNull(l.Outline.Q<TsVolume>()?.Outline, $"{l}: the outline draws its line");
                Assert.IsNotNull(l.OutlineBold.Q<TsVolume>()?.Outline, $"{l}: the bold outline draws its line");
            }
        }

        [Test]
        public void ThePanelsWellKind_ItsFaceNoEdge_SunkInEveryLook()
        {
            foreach (var l in _looks)
            {
                var volume = l.Well.Children().OfType<TsVolume>().First();
                if (l.Style == "playful")
                {
                    AssertColour(Token(l, "--ts-surf-sunk-face"), Hand(l.Well).Face, $"{l}: the well's drawn face (AT-261)");
                    Assert.AreEqual("well", volume.Kind, $"{l}: the sunk relief in Playful too (AT-249/255: row 1's deep well in every look)");
                    continue;
                }
                AssertColour(Token(l, "--ts-surf-sunk-face"), l.Well.resolvedStyle.backgroundColor, $"{l}: the well's face (AT-261: the kit's one well face)");
                Assert.AreEqual(0f, l.Well.resolvedStyle.borderTopWidth, 0.01f, $"{l}: no line, its rim is the relief (AT-261)");
                Assert.AreEqual("well", volume.Kind, $"{l}: the well's own shadow (MD-686, AT-108: md-22's, not the fields' raised)");
                Assert.Greater(volume.LayerCount, 0, $"{l}: the raised shadow draws");
            }
        }

        [Test]
        public void DotsPill_OverAPicture_TheBrushKeepsToTheEdge_EveryDotAtTheMarksFloorOnLightAndDark()
        {
            const float MarksFloor = 3f;
            foreach (var l in _looks)
            {
                var pill = l.DotsPill;
                Assert.AreEqual(SurfaceDepth.Raised, TsSurface.DepthOf(pill), $"{l}: the pill is the level-1 glass");
                var face = Ground(pill);
                Assert.Greater(face.a, 0.5f, $"{l}: the pill draws its face, the picture never bare under the dots (U-KIT-FIX-D)");
                var dots = pill.Query(className: TsDots.Block + "__dot").ToList();
                Assert.AreEqual(6, dots.Count, $"{l}: six dots");
                var hand = Hand(pill);
                if (l.Style == "playful") Assert.IsNotNull(hand, $"{l}: AT-275 the fine brush on the pill");
                if (hand != null)
                    foreach (var poly in HandShapeRule.Build(hand).Polys)
                        foreach (var p in poly.Points)
                            foreach (var dot in dots)
                                Assert.IsFalse(dot.layout.Contains(p), $"{l}: the brush crosses dot {dots.IndexOf(dot)} at {p} (dot {dot.layout})");
                foreach (var picture in new[] { Color.white, Color.black })
                {
                    var under = Over(face, picture);
                    foreach (var dot in dots)
                    {
                        bool lit = dot.ClassListContains(TsDots.Block + "__dot--now");
                        var ink = lit ? dot.resolvedStyle.backgroundColor : dot.resolvedStyle.borderTopColor;
                        if (!lit) Assert.Greater(dot.resolvedStyle.borderTopWidth, 0f, $"{l}: an unlit dot draws its ring");
                        float ratio = UIAccessibility.ContrastRatio(Over(ink, under), under);
                        Assert.GreaterOrEqual(ratio, MarksFloor, $"{l}: dot {dots.IndexOf(dot)} ({(lit ? "lit" : "ring")}) on the pill over a {(picture == Color.white ? "light" : "dark")} picture: {ratio:0.0}:1 (AT-264 marks 3:1)");
                    }
                }
            }
        }

        private static Color Over(Color top, Color under) => new Color(
            Mathf.Lerp(under.r, top.r, top.a), Mathf.Lerp(under.g, top.g, top.a), Mathf.Lerp(under.b, top.b, top.a), 1f);

        private static Color Ground(VisualElement part) => VolumeFace(part) ?? (Hand(part) is { } hand && hand.Face.a > 0f ? hand.Face : part.resolvedStyle.backgroundColor);

        private static Color? VolumeFace(VisualElement part)
        {
            var v = part.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            return v != null && v.FaceColour.a > 0f ? v.FaceColour : null;
        }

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
                Assert.GreaterOrEqual(Differ(chrome, system), 1, seen);
                Assert.GreaterOrEqual(Differ(content, system), 2, seen);
                Assert.AreNotEqual("serif", system.face, "a system notice is never serif: " + seen);
                Assert.IsFalse(new[] { "arch", "scallop", "cartouche", "drawn" }.Contains(chrome.shape), "app chrome never takes the motif: " + seen);
            }
            var premium = Signs(_looks[0], _looks[0].Content, _looks[0].ContentTitle, true);
            Assert.AreEqual(("picture", "serif", "arch"), premium, "Premium's wall content: the picture in its Arch motif under the serif display");
        }


        [Test]
        public void Segmented_TheChosenSegment_ShowsTheLooksPick_AndAWordTooWide_MakesAList()
        {
            foreach (var l in _looks)
            {
                var on = l.Seg.Items[1];
                Assert.IsTrue(on.ClassListContains("ts-seg__item--on"), $"{l}: the chosen segment is marked");
                var expected = Token(l, l.Style == "playful" ? "--ts-accent" : "--ts-surf-raised-n2-face");
                AssertColour(expected, Ground(on), $"{l}: the chosen segment's ground ({(l.Style == "playful" ? "accent fill" : "raised thumb")})");
                AssertColour(new Color(0, 0, 0, 0), Ground(l.Seg.Items[0]), $"{l}: an unchosen segment lays no ground");
                Assert.IsFalse(l.Seg.IsList, $"{l}: short words stay segments");
                Assert.IsTrue(l.SegList.IsList, $"{l}: a word wider than its segment turns the group into a list of rows");
            }
        }

        [Test]
        public void Segmented_ThePlainOne_ShowsItsChosenSegment_AndPlayfulWearsTheHandLine()
        {
            foreach (var l in _looks)
            {
                var on = l.SegPlain.Items[0];
                var words = on.Q<Label>(className: "ts-seg__words");
                if (l.Style == "playful")
                {
                    AssertColour(Token(l, "--ts-accent"), Ground(on), $"{l}: the chosen pill is the accent");
                    AssertColour(Token(l, "--ts-on-accent"), words.resolvedStyle.color, $"{l}: its words on the accent");
                    Assert.AreEqual(Token(l, LineRule.HandInkFine).a, HandShapeRule.Ink(Hand(l.SegPlain)).a, 0.01f, $"{l}: AT-112 the track wears the hand line (md-02 yl), the fine one (U-CL KIT-U4A: a sunk well draws LineRule.HandInkFine)");
                    Assert.IsNotNull(Hand(on), $"{l}: AT-275 (the fine brush on every element, newer than V12d AT-255): the chosen pill wears its own brush line");
                    Assert.IsNull(Hand(l.SegCompact), $"{l}: Q4 (_media.md, 21 Dec): the compact segmented's track draws no brush in Playful");
                    Assert.IsNull(Hand(l.SegCompact.Items[0]), $"{l}: Q4: nor its chosen pill");
                }
                else
                    Assert.AreNotEqual(Ground(on), Ground(l.SegPlain.Items[1]), $"{l}: the chosen segment lays its own ground");
            }
        }

        [Test]
        public void ShowFrame_TheScanLook_DrawsTheScrimsLightWithNoDarkLine()
        {
            foreach (var l in _looks)
            {
                l.Scan.Tint = Color.red;
                AssertColour(Token(l, TsShowFrame.ScanToken), l.Scan.Ink, $"{l}: the scan's corners in the light on the scrim");
                Assert.IsFalse(l.Scan.HasUnder, $"{l}: no dark line under them");
                l.Scan.Tint = null;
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
                AssertColour(Token(l, "--ts-accent"), Ground(fill), $"{l}: the fill is the accent (U-CL KIT-U3: the fill wears its pick, a surface face)");
                var knob = l.Slider.Track.Q("knob");
                Assert.AreEqual(Px(l, "--ts-slider-thumb"), knob.layout.width, LayoutTolerancePx, $"{l}: the knob is --ts-slider-thumb wide");
                Assert.AreEqual("25%", l.Slider.Q<Label>("value").text, $"{l}: the value in words");
            }
        }

        [Test]
        public void Progress_BarAndSegments_ShowHowFar()
        {
            foreach (var l in _looks)
            {
                var track = l.Bar.Q("track");
                var fill = l.Bar.Q("fill");
                Assert.Greater(track.layout.width, 0f, "precondition: the bar is laid out");
                Assert.AreEqual(0.4f * track.layout.width, fill.layout.width, LayoutTolerancePx, $"{l}: the bar's fill is its share of the track");
                var segs = l.Segments.Query(className: "ts-progress__seg").ToList();
                Assert.AreEqual(4, segs.Count, $"{l}: one segment per step");
                Assert.IsTrue(segs[0].ClassListContains("ts-progress__seg--read") && segs[1].ClassListContains("ts-progress__seg--on") && !segs[2].ClassListContains("ts-progress__seg--read"),
                    $"{l}: the read step, the current one, the rest");
            }
        }

        [Test]
        public void TheMediaParts_AttachWithTheirBlock_AndARealSize_InEveryLook()
        {
            foreach (var l in _looks)
            {
                foreach (var (part, block) in new (VisualElement, string)[]
                {
                    (l.MediaTile, TsMediaTile.Block), (l.Compare, TsCompare.Block), (l.Transport, TsTransport.Block), (l.Azulejo, TsIllustration.Block),
                    (l.Effect, TsIllustration.Block), (l.CameraOff, TsIllustration.Block), (l.Stop, TsStatusDot.Block), (l.Event, TsStatusDot.Block), (l.Time, TsProgress.Block),
                })
                {
                    Assert.IsTrue(part.ClassListContains(block), $"{l}: {part.name} wears {block}");
                    Assert.Greater(part.layout.width, 0f, $"{l}: {part.name} ({block}) has a width");
                    Assert.Greater(part.layout.height, 0f, $"{l}: {part.name} ({block}) has a height");
                }
                Assert.IsTrue(l.Transport.Children().Any(k => k.ClassListContains(TsTransport.Block + "__key--main")), $"{l}: the transport's play is its main key");
                Assert.IsTrue(l.Stop.ClassListContains(TsStatusDot.Block + "--stop") && l.Event.ClassListContains(TsStatusDot.Block + "--event"), $"{l}: the stop and event dots");
            }
        }

        [Test]
        public void Illustration_TheThreeKinds_DrawTheirOwnParts()
        {
            foreach (var l in _looks)
            {
                Assert.IsNotNull(l.Azulejo.Grid, $"{l}: the azulejo grid");
                Assert.AreEqual(3, l.Effect.Rings.Count, $"{l}: three rings");
                Assert.Less(l.Effect.Disc.layout.width, l.Effect.Rings[0].layout.width, $"{l}: the disc inside the first ring");
                Assert.Less(l.Effect.Rings[0].layout.width, l.Effect.Rings[1].layout.width, $"{l}: the rings widen outward");
                Assert.Less(l.Effect.Rings[1].layout.width, l.Effect.Rings[2].layout.width, $"{l}: ...to the third");
                Assert.IsTrue(l.Effect.Disc.ClassListContains(TsIllustration.Block + "__disc--material"), $"{l}: no cover: the theme's material");
                var icon = l.CameraOff.Q<TsIcon>();
                Assert.AreEqual("cameraOff", icon?.Key, $"{l}: the camera-off pictogram");
                Assert.AreEqual(Px(l, "--ts-touch-target"), icon.layout.width, LayoutTolerancePx, $"{l}: the pictogram is a touch target wide");
            }
        }

        [Test]
        public void ProgressTime_TheRestThin_TheCurrentSpanTheBarsHeight_TheNamesUnder()
        {
            foreach (var l in _looks)
            {
                Assert.AreEqual(3, l.Time.Segments.Count, $"{l}: one span each");
                Assert.AreEqual(Px(l, "--ts-segment-height"), l.Time.Segments[0].layout.height, LayoutTolerancePx, $"{l}: the rest is --ts-segment-height");
                Assert.AreEqual(Px(l, "--ts-progress-height"), l.Time.Segments[1].layout.height, LayoutTolerancePx, $"{l}: the current span is --ts-progress-height");
                Assert.AreEqual(0.4f * l.Time.Segments[1].layout.width, l.Time.Segments[1][0].layout.width, LayoutTolerancePx, $"{l}: the current span filled as far as it played");
                Assert.IsTrue(l.Time.NamesShown, $"{l}: the names under the spans");
                Assert.GreaterOrEqual(l.Time.Captions[0].worldBound.yMin, l.Time.Band.worldBound.yMax - LayoutTolerancePx, $"{l}: ...under the band");
                Assert.AreEqual(DisplayStyle.Flex, l.Time.Knob.resolvedStyle.display, $"{l}: the knob shows the time now");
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
                    AssertColour(Token(l, "--ts-surf-raised-n1-face"), Ground(l.BubbleDown), $"{l}: the bubble wears the one glass (ONE GLASS, 21 Dec: every face is the one glass)");
                    Assert.AreEqual(Px(l, "--ts-bubble-tail"), l.BubbleDown.resolvedStyle.marginBottom, LayoutTolerancePx, $"{l}: room under it for its tail");
                }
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
        public void MediaFrameAndMaskedImage_TakeTheShapeTheDimAndTheLooksMotif()
        {
            foreach (var l in _looks)
            {
                Assert.IsNotNull(l.Media.Image.Material, $"{l}: the picture paints with its own TsMaskedImage material");
                Assert.AreNotSame(l.Media.Image.Material, l.LookMasked.Material, $"{l}: one material copy per picture");
                Assert.AreEqual(0f, l.Media.Image.Material.GetFloat("_Motif"), $"{l}: Rounded: the soft motif");
                float dim = l.Media.Image.Material.GetVector("_Dim").w;
                Assert.AreEqual(Token(l, "--ts-picture-dim").a, dim, 0.01f, $"{l}: the picture dim is --ts-picture-dim");
                Assert.AreEqual(Px(l, "--ts-radius-m"), l.Media.Image.Material.GetVector("_Size").z, 0.01f, $"{l}: the frame's corners on the medium radius");
                string own = l.Style == "premium" ? "arch" : "soft";
                Assert.AreEqual(own, l.LookMasked.MotifShown, $"{l}: a masked picture takes the look's Shape motif ({own})");
            }
            Assert.Greater(_looks[1].Media.Image.Material.GetVector("_Dim").w, 0f, "dark mode dims a picture");
        }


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

        private static void AssertColour(Color expected, Color seen, string what)
        {
            Color32 a = expected, b = seen;
            Assert.IsTrue(Mathf.Abs(a.r - b.r) <= 1 && Mathf.Abs(a.g - b.g) <= 1 && Mathf.Abs(a.b - b.b) <= 1 && Mathf.Abs(a.a - b.a) <= 1, $"{what}: expected {a}, saw {b}");
        }
    }
}
