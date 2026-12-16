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
            public TsSegmented Seg, SegList, SegPlain;
            public TsShowFrame Scan;
            public TsSlider Slider;
            public TsProgress Bar, Ring, Segments;
            public TsChipRow Over, Fits;
            public TsBubble BubbleDown;
            public TsStamp StampS, StampL, StampSlot;
            public TsSheet Sheet;
            public TsDialog Dialog;
            public TsPanelBar Compact;
            public TsBadge Correct;
            public TsMediaFrame Media, MediaArch;
            public TsMaskedImage LookMasked;
            public TsChip Chrome;
            public TsText ContentTitle;
            public VisualElement Content;
            public TsNotice System, Toast;
            public TsPanel Solid, Glass, Ink, Raised;
            public TsButton Outline, OutlineBold, PillM;
            public TsTile Tile;
            public TsSwitch SwitchOn, SwitchOff;
            public TsChoice Choice;
            public SubRowView SubRow;
            public TsMark Mark;
            public TsPointer Pointer;
            public TsRecon Recon;
            public TsListRow Row;
            public TsList List;
            public TsHills Hills;
            public TsIcon IconTheme, IconLocal;
            public VisualElement HillBox;
            // the K7 media parts (K8, S9)
            public VisualElement TileRow, Transport;
            public TsMediaTile MediaTile;
            public TsCompare Compare;
            public TsIllustration Azulejo, Effect, CameraOff;
            public TsStatusDot Stop, Event;
            public TsProgress Time;
            public readonly Dictionary<string, VisualElement> Mats = new();
            public int Taps;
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
            l.SegPlain = new TsSegmented(new[] { "EN", "PT" }, 0);
            l.Scan = new TsShowFrame { Look = TsShowFrame.ScanLook };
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
            var compact = new TsTopBar(null, null, null) { Form = TsTopBar.Compact };
            compact.SetTitle("Ribeira Palace");
            compact.SetEnd(false, false);
            compact.Lead(TsTopBar.Slot("close"));
            compact.AddTrail(TsTopBar.Slot("sliders"));
            l.Compact = new TsPanelBar(compact, TsPanelBar.Glass, TsPanelBar.Top);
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
            l.Toast = new TsNotice("Tap a tile to hear its story.", "toast");
            l.Solid = new TsPanel("solid");
            l.Solid.Add(new TsText("A solid panel", "heading"));
            l.Raised = new TsPanel("raised");
            l.Outline = new TsButton("1x", "outline", "s");
            l.OutlineBold = new TsButton("No, thanks", "outline-bold");
            l.PillM = new TsButton("Back", "glass") { Icon = "back" };
            l.Solid.Add(l.Outline);
            l.Solid.Add(l.OutlineBold);
            l.Solid.Add(l.PillM);
            l.Raised.Add(new TsText("When", "label"));
            l.Solid.Add(l.Raised);
            l.Glass = new TsPanel("glass");
            l.Glass.Add(new TsText("Glass", "label"));
            l.Ink = new TsPanel("ink");
            l.Ink.Add(new TsText("Ink", "label"));
            l.Tile = new TsTile("The twin-tower church", "2 min away", null);
            l.SwitchOn = new TsSwitch(true);
            l.SwitchOff = new TsSwitch(false);
            l.Choice = new TsChoice("list");
            l.Choice.AddOption("Expert", "Dates and sources", "expert");
            l.Choice.AddOption("Fun", "Short stories", "people");
            l.Choice.Select(0);
            l.SubRow = new SubRowView();
            l.SubRow.AddButton("Guide", "sparkles", "guide");
            l.SubRow.AddButton("Media", "image", "media");
            l.SubRow.AddSub("Gallery");
            l.SubRow.Open = 1;
            l.Mark = new TsMark("The marked line", "title");
            l.Pointer = new TsPointer("Pra\u00e7a", "120 m", () => l.Taps++) { Kind = 0 };
            l.Recon = new TsRecon("Reconstruction", "AI", () => l.Taps++);
            l.Recon.style.position = Position.Relative;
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
            l.IconLocal.AddToClassList("ts-navbar__icon");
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
            foreach (string kind in TsMaterial.Kinds)
            {
                var piece = new VisualElement { name = "mat-" + kind };
                piece.style.height = 60f;
                TsMaterial.Wear(piece, kind);
                l.Mats[kind] = piece;
            }
            foreach (var e in new VisualElement[] { l.Pointer, l.Recon, l.List, l.HillBox, l.Mats["balloon"], l.Mats["frame"], l.SubRow, l.Seg, l.SegList, l.SegPlain, l.Scan, l.Slider, l.Bar, l.Ring, l.Segments, l.Over, l.Fits, l.BubbleDown, l.StampS, l.StampL, l.StampSlot,
                         sheetBox, dialogBox, l.Compact, l.Correct, l.Media, l.MediaArch, l.LookMasked, l.Chrome, l.Content, l.System, l.Toast, l.Solid, l.Glass, l.Ink, l.Tile, l.SwitchOn, l.SwitchOff, l.Choice, l.Mark, l.IconTheme, l.IconLocal,
                         l.TileRow, l.Compare, l.Transport, l.Azulejo, l.Effect, l.CameraOff, l.Stop, l.Event, l.Time })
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

        private static string Frame(VisualElement part)
        {
            var f = part.Children().OfType<TsRoughFrame>().FirstOrDefault();
            return f == null ? " (no frame child)" : $" (frame {f.layout.width:0}x{f.layout.height:0}, {f.resolvedStyle.display}, part {part.layout.width:0}x{part.layout.height:0})";
        }

        private static HandSpec Hand(VisualElement part) => part.Children().OfType<TsRoughFrame>().FirstOrDefault()?.Spec;

        private static VisualElement Part(VisualElement view, string cls) => view.Q(className: cls) ?? throw new AssertionException($"{view.name}: a {cls} part");

        // Each App tab part, the shape the generator draws it in Playful and its face token ("" = a clear face: the line only)
        private static IEnumerable<(string what, VisualElement owner, HandShapeKind shape, string face)> DrawnParts(Look l) => new[]
        {
            ("solid panel", (VisualElement)l.Solid, HandShapeKind.Box, "--ts-panel"),
            ("glass panel", l.Glass, HandShapeKind.Box, "--ts-glass-panel"),
            ("Ink plate", l.Ink, HandShapeKind.Box, ""),
            ("sheet", Part(l.Sheet, "ts-sheet"), HandShapeKind.Box, ""),
            ("dialog", Part(l.Dialog, "ts-dialog"), HandShapeKind.Box, "--ts-glass-panel"),
            ("top bar glass band", l.Compact, HandShapeKind.Box, ""),
            ("tile", l.Tile, HandShapeKind.Box, "--ts-surface"),
            ("stamp", l.StampL, HandShapeKind.Box, ""),
            ("stamp seal", Part(l.StampL, "ts-stamp__seal"), HandShapeKind.Circle, "--ts-accent"),
            ("switch off", Part(l.SwitchOff, "unity-toggle__input"), HandShapeKind.Pill, "--ts-line"),
            ("switch on", Part(l.SwitchOn, "unity-toggle__input"), HandShapeKind.Pill, "--ts-accent"),
            ("switch knob", Part(l.SwitchOn, "ts-switch__knob"), HandShapeKind.Circle, "--ts-surface"),
            ("slider track", Part(l.Slider, "unity-base-slider__tracker"), HandShapeKind.Pill, "--ts-surface-2"),
            ("slider thumb", Part(l.Slider, "ts-slider__knob"), HandShapeKind.Circle, "--ts-surface"),
            ("choice", l.Choice.Q(className: "ts-choice__opt"), HandShapeKind.Box, "--ts-role-story"),
            ("choice not chosen", l.Choice.Query(className: "ts-choice__opt").AtIndex(1), HandShapeKind.Box, "--ts-tonal"),
            ("media frame", Part(l.Media, "ts-media__frame"), HandShapeKind.Box, ""),
            ("badge", l.Correct, HandShapeKind.Pill, "--ts-correct-fill"),
            ("toast", l.Toast, HandShapeKind.Pill, "--ts-tonal"),
            ("sub-row tab", l.SubRow.Tab, HandShapeKind.Pill, "--ts-accent"),
            ("sub-row rule", l.SubRow.Rule, HandShapeKind.Pill, "--ts-accent"),
            ("brush mark", l.Mark, HandShapeKind.Brush, "--ts-role-guide"),
            ("pointer", l.Pointer, HandShapeKind.Pill, "--ts-role-story"),
            ("reconstruction label", l.Recon, HandShapeKind.Pill, "--ts-glass-bar"),
            ("list", l.List, HandShapeKind.Box, "--ts-panel"),
            ("hill behind", l.Hills.Back, HandShapeKind.Hill, "--ts-accent"),
            ("hill in front", l.Hills.Front, HandShapeKind.Hill, "--ts-sheet-open"),
            ("balloon material", l.Mats["balloon"], HandShapeKind.Box, "--ts-mat-balloon"),
            ("frame material", l.Mats["frame"], HandShapeKind.Box, "--ts-panel"),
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
            }
        }

        [UnityTest]
        public IEnumerator SubRow_ARealTap_OpensSwitchesAndClosesItsSecondRow_TheLinesFollowThePick()
        {
            foreach (var l in _looks)
            {
                foreach (var other in _looks) other.Root.style.display = other == l ? DisplayStyle.Flex : DisplayStyle.None;
                yield return null;
                var row = l.SubRow;
                int told = -2;
                row.OpenChanged += i => told = i;
                Assert.AreEqual(1, row.Open, $"{l}: precondition: Media open");
                Assert.AreEqual(DisplayStyle.Flex, row.SecondRow.resolvedStyle.display, $"{l}: precondition: its second row shows");
                Assert.Less(row.Cells[1].worldBound.y, row.Cells[0].worldBound.y, $"{l}: the open button rides above the rest");
                yield return CardTestInput.Tap(row.panel, row.Buttons[0].worldBound.center);
                yield return null;
                Assert.AreEqual(0, told, $"{l}: a tap on Guide while Media is open opens Guide (the others stay tappable)");
                Assert.AreSame(row.Cells[0], row.Tab.parent, $"{l}: the short line moves under the open button");
                Assert.IsTrue(row.Buttons[0].Selected && row.Buttons[0].ClassListContains("ts-btn--strong") && !row.Buttons[1].Selected, $"{l}: one open button");
                Assert.AreEqual(Visibility.Visible, row.Tab.resolvedStyle.visibility, $"{l}: Lines Both: the short line shows");
                Assert.Greater(row.Tab.layout.width, 0f, $"{l}: the short line spans its button");
                Assert.Greater(row.Rule.layout.width, row.Tab.layout.width, $"{l}: the long line runs across the row, wider than the short one");
                // - OT-45/127: the two lines one colour and one thickness (the Lab's nav.css; Playful: the same hand stroke)
                Assert.AreEqual(row.Tab.layout.height, row.Rule.layout.height, 0.01f, $"{l}: the short and the long line one thickness");
                if (Hand(row.Rule) is { } rs && Hand(row.Tab) is { } ts)
                {
                    AssertColour(ts.Face, rs.Face, $"{l}: the short and the long line one colour");
                    Assert.AreEqual(ts.Lw, rs.Lw, 1e-6, $"{l}: one stroke width");
                }
                else AssertColour(row.Tab.resolvedStyle.backgroundColor, row.Rule.resolvedStyle.backgroundColor, $"{l}: the short and the long line one colour");
                yield return CardTestInput.Tap(row.panel, row.Buttons[0].worldBound.center);
                yield return null;
                Assert.AreEqual(-1, told, $"{l}: a tap on the open button closes it");
                Assert.AreEqual(DisplayStyle.None, row.SecondRow.resolvedStyle.display, $"{l}: closed: no second row");
                Assert.IsNull(row.Tab.parent, $"{l}: closed: no short line");
                try
                {
                    ThemeController.ApplyLook(l.Root, l.Style, l.Mode, partOptions: new Dictionary<string, string> { [KitOptions.SubRowLines.Name] = "long" });
                    row.Lines = "";
                    row.Open = 1;
                    yield return null;
                    Assert.AreEqual(Visibility.Hidden, row.Tab.resolvedStyle.visibility, $"{l}: the app's pick Long only hides the short line");
                    Assert.Greater(row.Rule.layout.width, 0f, $"{l}: Long only keeps the long line");
                }
                finally
                {
                    ThemeController.ApplyLook(l.Root, l.Style, l.Mode);
                    row.Lines = "";
                }
            }
        }

        [UnityTest]
        public IEnumerator PointerReconAndListRow_ARealTapEach_Fires_AndTheInertLabelDoesNot()
        {
            foreach (var l in _looks)
            {
                foreach (var other in _looks) other.Root.style.display = other == l ? DisplayStyle.Flex : DisplayStyle.None;
                yield return null;
                yield return null;
                foreach (var (what, part) in new (string, VisualElement)[] { ("pointer", l.Pointer), ("reconstruction label", l.Recon), ("list row", l.Row) })
                {
                    int before = l.Taps;
                    yield return CardTestInput.Tap(part.panel, part.worldBound.center);
                    yield return null;
                    Assert.AreEqual(before + 1, l.Taps, $"{l}: a tap on the {what} fires it once");
                }
                l.Recon.Inert = true;
                int was = l.Taps;
                yield return CardTestInput.Tap(l.Recon.panel, l.Recon.worldBound.center);
                yield return null;
                Assert.AreEqual(was, l.Taps, $"{l}: an inert label takes no tap");
                l.Recon.Inert = false;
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

        // AT-98 (U-AT3a4): an icon draws at its own --icon-stroke where its USS sets one (the bar: --ts-navbar-stroke 1.8), whatever the
        // look's --ts-icon-stroke, so the bar's glyphs keep the AT2 line in Playful (whose look stroke is 3) too
        [Test]
        public void Icon_ALocalStroke_WinsOverTheLooks()
        {
            foreach (var l in _looks)
            {
                Assert.IsTrue(ThemeController.TryResolverFor(l.IconTheme, out var theme), $"{l}: a resolver");
                Assert.IsTrue(theme.TryPixels(TsIcon.StrokeToken, out float look), $"{l}: the look has {TsIcon.StrokeToken}");
                Assert.IsTrue(l.IconLocal.customStyle.TryGetValue(TsIcon.LocalStroke, out float local), $"{l}: precondition: the bar's USS gives its icon an --icon-stroke");
                Assert.AreEqual(1.8f, local, 0.001f, $"{l}: the bar's line is the AT2 print's 1.8 (the theme's --ts-navbar-stroke)");
                Assert.AreEqual(local, l.IconLocal.Stroke, 0.001f, $"{l}: the bar icon draws at its own stroke, not the look's {look}");
            }
            Assert.IsTrue(_looks.Any(l => ThemeController.TryResolverFor(l.IconTheme, out var t) && t.TryPixels(TsIcon.StrokeToken, out float s) && Mathf.Abs(s - 1.8f) > 0.1f),
                "precondition: at least one look's stroke differs from the bar's, so the test can tell");
        }

        [Test]
        public void Pointer_RestsTiltedInPlayfulOnly_AndTheHillsShowInPlayfulOnly()
        {
            foreach (var l in _looks)
            {
                float tilt = l.Pointer.style.rotate.value.angle.value;
                Assert.IsTrue(ThemeController.TryResolverFor(l.Pointer, out var theme), $"{l}: a resolver");
                theme.TryNumber(TsPointer.TiltToken, out float token);
                Assert.AreEqual(token * -0.7f, tilt, 0.001f, $"{l}: the first pointer rests at the look's tilt, the odd way");
                if (l.Style == "premium") Assert.AreEqual(0f, tilt, $"{l}: Premium keeps it straight");
                else Assert.AreEqual(1.4f * -0.7f, tilt, 0.001f, $"{l}: AT-116 Playful keeps its tilt under the neat line");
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

        // AT-93/AT-99: Playful's round icon-button discs stay round (the low wobble the bar's balloon has)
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

        // A plain icon (no stroke of its own) draws at its look's --ts-icon-stroke from the moment it joins the look (U-AT3a4: Playful light drew 2);
        // Playful dark at 0.8 of it (AT-122)
        [UnityTest]
        public IEnumerator Icon_APlainOne_DrawsAtItsLooksStroke_PlayfulDarkThinner()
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
                Assert.AreEqual(Px(l, TsIcon.StrokeToken) * (l.Style == "playful" && l.Mode == "dark" ? 0.8f : 1f), i.Stroke, 0.01f, $"{l}: the look's icon stroke");
            Assert.AreEqual(2.4f, icons.First(p => p.l.Style == "playful" && p.l.Mode == "dark").i.Stroke, 0.01f, "AT-122: Playful dark's glyphs at 2.4, not the ink blot's 3");
        }

        [UnityTest]
        public IEnumerator Panel_TheStageKind_IsTheSeeThroughPlate_LighterThanGlass()
        {
            var panels = new List<(Look l, TsPanel stage, TsPanel glass)>();
            foreach (var l in _looks)
            {
                var stage = new TsPanel("stage");
                var glass = new TsPanel("glass");
                l.Root.Add(stage);
                l.Root.Add(glass);
                panels.Add((l, stage, glass));
            }
            for (int f = 0; f < 4; f++) yield return null;
            foreach (var (l, stage, glass) in panels)
            {
                Assert.AreEqual("stage", stage.Kind, $"{l}: the kind is known");
                if (l.Style == "premium") AssertColour(Token(l, "--ts-glass-stage"), stage.resolvedStyle.backgroundColor, $"{l}: the stage's face");
                else
                {
                    Assert.IsTrue(stage.Q(className: TsParts.FrameClass).customStyle.TryGetValue(new CustomStyleProperty<Color>("--hand-face"), out Color hand), $"{l}: the hand frame's face");
                    AssertColour(Token(l, "--ts-glass-stage"), hand, $"{l}: the hand frame's face is the stage");
                }
                Assert.Less(Token(l, "--ts-glass-stage").a, Token(l, "--ts-glass-panel").a, $"{l}: the stage lets the wall through more than a glass panel");
            }
        }

        // AT-101 (md-22): Playful's chosen Field button draws its line in its words' ink; the accent stays on the halo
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
                AssertColour(words.resolvedStyle.color, HandShapeRule.Ink(hand), $"{l}: the line in the words' ink");
            }
        }

        [Test]
        public void ThePanelSprites_AreRetired_FromTheKit()
        {
            foreach (var l in _looks.Where(x => x.Style == "playful"))
            foreach (var owner in new VisualElement[] { l.Solid, Part(l.Sheet, "ts-sheet"), Part(l.Dialog, "ts-dialog"), l.Tile })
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
                Assert.AreEqual(Px(l, "--ts-line-width"), l.Outline.resolvedStyle.borderTopWidth, 0.01f, $"{l}: the outline is the hairline (AT-105)");
                AssertColour(Token(l, "--ts-line"), l.Outline.resolvedStyle.borderTopColor, $"{l}: ...in --ts-line (AT-105)");
                AssertColour(Token(l, "--ts-surface-2"), l.Outline.resolvedStyle.backgroundColor, $"{l}: ...on the second surface (AT-110)");
                Assert.AreEqual(Px(l, "--ts-choice-border"), l.OutlineBold.resolvedStyle.borderTopWidth, 0.01f, $"{l}: the bold outline keeps the 2 px line (AT-109)");
                AssertColour(Token(l, "--ts-ink"), l.OutlineBold.resolvedStyle.borderTopColor, $"{l}: ...in the ink (AT-109)");
            }
        }

        [Test]
        public void ThePanelsRaisedKind_IsTheWell_ItsFaceAndEdge_RaisedInPremium_DrawnInPlayful()
        {
            foreach (var l in _looks)
            {
                var volume = l.Raised.Children().OfType<TsVolume>().First();
                if (l.Style == "playful")
                {
                    AssertColour(Token(l, "--ts-sheet-open"), Hand(l.Raised).Face, $"{l}: the well's drawn face (MD-166)");
                    Assert.AreEqual(DisplayStyle.None, volume.resolvedStyle.display, $"{l}: no Premium volume in Playful");
                    continue;
                }
                AssertColour(Token(l, "--ts-sheet-open"), l.Raised.resolvedStyle.backgroundColor, $"{l}: the well's face (MD-166)");
                AssertColour(Token(l, "--ts-glass-over-edge"), l.Raised.resolvedStyle.borderTopColor, $"{l}: the well's edge (MD-166)");
                Assert.AreEqual("well", volume.Kind, $"{l}: the raised well's own shadow (MD-686, AT-108: md-22's, not the fields' raised)");
                Assert.Greater(volume.LayerCount, 0, $"{l}: the raised shadow draws");
            }
        }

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
                var expected = Token(l, l.Style == "playful" ? "--ts-accent" : "--ts-chosen-face");
                AssertColour(expected, Ground(on), $"{l}: the chosen segment's ground ({(l.Style == "playful" ? "accent fill" : "raised thumb")})");
                AssertColour(new Color(0, 0, 0, 0), Ground(l.Seg.Items[0]), $"{l}: an unchosen segment lays no ground");
                Assert.IsFalse(l.Seg.IsList, $"{l}: short words stay segments");
                Assert.IsTrue(l.SegList.IsList, $"{l}: a word wider than its segment turns the group into a list of rows");
            }
        }

        // EN-21, AT-112: the plain Segmented (the language chip) tells its chosen segment apart in every look; Playful's track and pill wear
        // the normal hand line (md-02 yl), its chosen pill the accent with its words on it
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
                    Assert.Greater(HandShapeRule.Ink(Hand(l.SegPlain)).a, 0.99f, $"{l}: AT-112 the track wears the hand line (md-02 yl)");
                    Assert.Greater(HandShapeRule.Ink(Hand(on)).a, 0.99f, $"{l}: AT-112 the chosen pill wears the hand line");
                }
                else
                    Assert.AreNotEqual(Ground(on), Ground(l.SegPlain.Items[1]), $"{l}: the chosen segment lays its own ground");
            }
        }

        // AT-50: the camera's scan frame is the Show frame's scan look: light corners on the scrim, no dark line, no tint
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

        // K7's media parts (K8, S9): each attaches with its block class and a real size in every look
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

        // TsIllustration's kinds (AT-184): the azulejo grid, the effect's disc in three widening rings, the camera-off pictogram on its disc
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

        // TsProgress time (AT-183, D-22): the rest thin, the current span the bar's height, the names under them, the knob on the line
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
                var border = l.StampS.resolvedStyle.borderTopColor;
                var frame = l.Style == "playful" ? Hand(l.StampS).Ink : new Color(border.r, border.g, border.b, 1f);
                AssertColour(Token(l, "--ts-accent"), frame, $"{l}: a collected stamp's frame is the accent (Playful: its hand line)");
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
                var compactBar = l.Compact.Q<TsTopBar>();
                Assert.AreEqual("Ribeira Palace", compactBar.TitleText, $"{l}: compact: the title in the bar");
                Assert.AreEqual(compactBar.Bar, compactBar.Title.parent.parent, $"{l}: compact: the title in the row");
                Assert.AreEqual(DisplayStyle.None, compactBar.Q("ts-topbar-large").resolvedStyle.display, $"{l}: compact: no large title");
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
