// On tap on the real LivingRoom scene, flat wall, four looks.
// Premium small panel, Playful balloons, closed and with Media open; prints TestEvidence/Wall/OnTap_*.png.
// Kit picks win: tapes (AT-250/251/269 over OT-131), kind discs (KIT-U4A over OT-106).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class OnTapSceneTests : SearchSceneFixture
    {
        protected override bool ShowsDevTestPlaces => true;
        private WallPanelView _panel;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (_panel != null) Object.Destroy(_panel.gameObject);
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", "OnTap_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator FlatWall() => FlatWallOf(Session);

        internal static IEnumerator FlatWallOf(WallSession session)
        {
            AppScreensSettings screens = null;
            var read = session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(session, screens));
            yield return null;
        }

        private MarkerView Anchor()
        {
            var cam = Camera.main;
            var m = Session.SpawnedMarkers.FirstOrDefault(x => x != null && x.PoiId == "painting") ?? Session.SpawnedMarkers.First(x => x != null && x.PoiId == "lamp");
            var at = m.transform.position;
            float depth = Vector3.Dot(at - cam.transform.position, cam.transform.forward);
            cam.transform.position += at - cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, depth));
            return m;
        }

        private OnTapView Open(string poiId)
        {
            var view = OpenOn(Session, poiId, out _panel);
            return view;
        }

        internal static OnTapView OpenOn(WallSession session, string poiId, out WallPanelView panel)
        {
            var s = new OnTapSettings();
            string IconOf(ItemRef it) => it.icon != "" ? it.icon : TileStories.AppShell.AppActions.Current?.Resolve(it.action, out _)?.Icon ?? "";
            var kinds = s.media.Select(m => new TapButton(m.action, IconOf(m), m.word, true)).ToList();
            var row = s.buttons.Select(b => new TapButton(b.action, IconOf(b), b.word, b.action != "card", b.action == OnTapRule.MediaSlotKey,
                b.action == OnTapRule.MediaSlotKey ? kinds : null)).ToList();
            var view = new OnTapView(OnTapPlaceWords.Of(session, poiId), row, kinds, ThemeController.Theme == "playful");
            panel = WorldLayer.Of(session).Place(poiId)?.Open(PanelAsk.Bare(view.Content))?.Panel;
            Assert.IsNotNull(panel, "the panel was made beside " + poiId);
            var styleRecipe = OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));
            panel.LineKind = OnTapComposeRule.PlanFor(s, styleRecipe, ThemeController.Theme, ThemeController.CurrentMode, "", new TapEnv(390, true))[OnTapComposeRule.Line];
            Assert.AreEqual("string", panel.LineKind, "OT-120: the main line a soft S in " + ThemeController.Theme);
            view.Attach(panel);
            return view;
        }

        [UnityTest]
        public IEnumerator TheView_PremiumPanelAndPlayfulBunch_ClosedAndMediaOpen_InTheFourLooks()
        {
            yield return FlatWall();
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var anchor = Anchor();
            yield return Frames(3);
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                anchor.SetSelected(true);
                var view = Open(anchor.PoiId);
                yield return Frames(6);
                Debug.Log("[OnTap] " + anchor.PoiId + " " + style + " " + mode + ": " + _panel.Guide?.Stage + " box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " buttons " + view.Buttons.Count + " | view " + view.Root.layout + " root " + _panel.Document.rootVisualElement.layout + " ws " + _panel.Document.worldSpaceSize
                    + " main " + (view.Main != null ? view.Main.Balloon.layout + " in " + view.Main.layout : "-") + " ramp " + view.RampAlpha.ToString("F2") + " met " + view.RampMet);
                yield return Print("open_" + style + "_" + mode);
                CloseCheckClosed(view, anchor, style, mode);
                float closedH = view.Content.DesignSize.y;
                if (style == "premium")
                {
                    var g = view.Button("guide");
                    Assert.IsFalse(string.IsNullOrEmpty(g.Icon), "OT-63: the Guide's icon");
                    Assert.IsNotNull(g.Q(className: TsIconButton.Block + "__disc"), "OT-63: the Guide's disc");
                    Assert.AreEqual("Guide", (g.Q(className: TsIconButton.Block + "__label") as TextElement)?.text, "kit.md Labels by opt-in (U-CL-WALL Q1, ot5): the Guide's word under its disc");
                    Rect words = In(view.Root.Q("place-float-words"), view.Root), row = In(view.Root.Q("place-float-row"), view.Root);
                    Assert.AreEqual(row.yMin, words.yMax, 4f, "OT-80: the words right over the row");
                    Assert.GreaterOrEqual(words.yMin, TsPlaceFloat.PictureTop - 1f, "OT-80: the picture's room on top");
                }
                else
                {
                    Assert.IsNotNull(view.Root.Q("place-float-portrait-balloon"), "OT-09: the picture balloon");
                    for (int i = 0; i < view.Ties.Count; i++)
                    {
                        var slot = OnTapDecl.Bunch.Slots[i];
                        Assert.AreEqual(TsPlaceFloat.Centre.x + (float)slot[0], view.Ties[i].Centre.x, 1f, "OT-79: " + view.Ties[i].name + " on its slot (x)");
                        Assert.AreEqual(TsPlaceFloat.Centre.y + (float)slot[1], view.Ties[i].Centre.y, 1f, "OT-79: " + view.Ties[i].name + " on its slot (y)");
                    }
                    Assert.Greater(view.Split.y, TsPlaceFloat.Centre.y + TsPlaceFloat.BodyH / 2f, "OT-74: the split knot under the main balloon");
                }
                view.SetSaved(true);
                yield return Frames(3);
                yield return Print("saved_" + style + "_" + mode);
                CloseCheckSaved(view, style, mode);
                var heart = view.Button("save").Q<TsIcon>();
                string savedWord = style == "premium" ? view.Button("save").Label : view.Ties[view.Buttons.ToList().IndexOf(view.Button("save"))].Tape;
                Assert.IsTrue(heart.Filled, "OT-27: the heart filled");
                Assert.AreEqual(AppWords.Get("tap_saved"), savedWord, "OT-27: the word Saved");
                view.SetSaved(false);
                Assert.IsFalse(heart.Filled, "OT-27: unsaved again");
                Assert.AreEqual("save", view.Button("save").Role, "OT-131: unsaved, the Save role again");
                Assert.IsFalse(Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Any(d => d.rootVisualElement?.Q("zoom-pill") != null),
                    "no zoom pill on the camera screen (U-AR-NOZOOM)");
                _panel.State.Zoom = 1.12;
                _panel.SetHeld(true);
                yield return Frames(4);
                if (style == "premium") Assert.AreEqual(DisplayStyle.Flex, _panel.HeldGlow.parent.resolvedStyle.display, "the glow while held");
                else
                {
                    Assert.AreEqual(DisplayStyle.None, _panel.HeldGlow.parent.resolvedStyle.display, "no panel glow round the bunch");
                    Assert.AreEqual(TsHalo.Balloon, view.Main.Face.Q<TsHalo>(TsPlaceFloat.HeldGlowName)?.Shape, "the main balloon's pear lit");
                    foreach (var t in view.Ties) Assert.AreEqual(TsHalo.Balloon, t.Face.Q<TsHalo>(TsPlaceFloat.HeldGlowName)?.Shape, t.name + "'s pear lit");
                }
                yield return Print("held_" + style + "_" + mode);
                _panel.SetHeld(false);
                yield return Frames(3);
                Assert.AreEqual(DisplayStyle.None, _panel.HeldGlow.parent.resolvedStyle.display, "no glow once let go");
                if (style == "playful") Assert.IsNull(view.Main.Face.Q<TsHalo>(TsPlaceFloat.HeldGlowName), "the balloons' glow gone once let go");
                Assert.AreEqual(DisplayStyle.Flex, _panel.ResetButton.resolvedStyle.display, "the reset while moved");
                yield return Print("moved_" + style + "_" + mode);
                var docRoot = _panel.Document.rootVisualElement;
                Rect reset = In(_panel.ResetButton.Q(className: TsIconButton.Block + "__disc"), docRoot);
                foreach (var part in new[] { view.Root.Q(className: TsPlaceFloat.Block + "__eyebrow"), view.Root.Q("place-float-title"), view.Root.Q("place-float-subtitle") })
                    if (part != null) Assert.IsFalse(reset.Overlaps(In(part, docRoot)), style + " " + mode + ": the reset " + reset + " clear of " + part.name + " " + In(part, docRoot));
                yield return FingerOn(_panel.Document, _panel.ResetButton);
                yield return Frames(3);
                Assert.IsFalse(_panel.State.Moved, "the reset sends it home");
                Assert.AreEqual(DisplayStyle.None, _panel.ResetButton.resolvedStyle.display, "no reset at home");
                double scale0 = _panel.Scale;
                view.OpenMedia(true);
                var ks = view.Kinds.style;
                Vector3 kScale = ks.scale.keyword == StyleKeyword.Undefined ? ks.scale.value.value : Vector3.one;
                float kOpacity = ks.opacity.keyword == StyleKeyword.Undefined ? ks.opacity.value : 1f;
                Assert.IsTrue(kScale.x < 0.999f || kScale.y < 0.999f || kOpacity < 0.999f, style + " " + mode + ": the kinds enter, their first pose set at once (scale " + kScale + ", opacity " + kOpacity + ")");
                yield return Frames(30);
                Debug.Log("[OnTap] media " + style + " " + mode + ": box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " tier " + _panel.Tier + " ws " + _panel.Document.worldSpaceSize + " line " + _panel.LineKind + " seen " + (_panel.LineSeen?.Count ?? 0));
                yield return Print("media_" + style + "_" + mode);
                CloseCheckMedia(view, style, mode);
                var k0 = view.Kinds.Kinds[0];
                Assert.LessOrEqual(In(k0.Q<TsIcon>(), view.Root).center.y, In(k0.Q(className: TsIconButton.Block + "__label"), view.Root).yMin, "OT-64: " + k0.name + "'s icon over its word");
                if (style == "premium") Assert.Greater(view.Content.DesignSize.y, closedH + 20f, "OT-75: the panel grew with Media open");
                else Assert.AreEqual(view.Split, view.Main.TurnToward ?? Vector2.zero, "OT-121: the main balloon's foot toward the split knot");
                var kinds = view.Kinds;
                Rect chev = In(kinds.Chevron, kinds), first = In(kinds.Kinds[0], kinds);
                if (style == "premium")
                {
                    Rect arc = In(kinds.Arc, kinds), disc = In(kinds.Chevron.Q(className: TsIconButton.Block + "__disc"), kinds);
                    var edge = kinds.Arc.Shown;
                    Assert.IsTrue(edge.Drawn, "precondition: Premium draws its line with the one line part (AT-219)");
                    Assert.AreEqual(arc.yMin + edge.Y, disc.center.y, 2f, "the chevron's centre on the line " + arc + " / " + disc);
                    Assert.GreaterOrEqual(arc.xMin + edge.X1 + edge.Y, disc.center.x, "the line runs to the row's end, under the chevron");
                    for (int k = 1; k < kinds.Kinds.Count; k++)
                        Assert.AreEqual(In(kinds.Kinds[1], kinds).xMin - In(kinds.Kinds[0], kinds).xMax, In(kinds.Kinds[k], kinds).xMin - In(kinds.Kinds[k - 1], kinds).xMax, 0.5f,
                            "one normal gap between kinds, none widened to cut a kind in half (" + k + ")");
                }
                else
                {
                    Assert.Less(chev.center.y, first.yMin, "the chevron on the top roller, over the kinds");
                    Assert.Greater(chev.center.x, kinds.layout.width / 2f, "at its right end");
                    Assert.AreEqual(0, view.Main.LinePoints.Count, "no knot -> main balloon segment");
                    var media = view.Ties[view.Buttons.ToList().IndexOf(view.Button(OnTapRule.MediaSlotKey))];
                    Assert.AreEqual(media.Centre.y - TsPlaceFloat.ScrollOverMedia, kinds.layout.y, 1f, "the scroll's top by Media");
                    Assert.GreaterOrEqual(_panel.Scale, scale0 * 0.99, "the bunch slid, kept its closed scale (" + _panel.Tier + ")");
                    float main = 0f;
                    Assert.IsTrue(ThemeController.TryResolverFor(view.Root, out var th) && th.TryPixels(TsPlaceFloat.MainLineToken, out main), "precondition: the main string's token");
                    Assert.AreEqual(main, _panel.ContentLineWidth ?? 0f, 1e-3f, "the main string at its token's width");
                    Assert.IsTrue(th.TryPixels(LineRule.OutlineWidth, out float tie), "precondition: the strings' token");
                    foreach (var t in view.Ties) Assert.AreEqual(tie, t.LineWidth, 1e-3f, "the strings at the kit's outline width");
                    Assert.GreaterOrEqual(_panel.ContentLineWidth ?? 0f, 1.8f * tie, "OT 22 Dez: the main string about twice the strings");
                }
                Object.Destroy(_panel.gameObject);
                _panel = null;
                anchor.SetSelected(false);
                yield return Frames(2);
                Assert.IsFalse(anchor.Selected, "OT-128: back to its own look once closed");
            }
        }

        private static Color Tok(VisualElement under, string token)
        {
            Color c = default;
            Assert.IsTrue(ThemeController.TryResolverFor(under, out var theme) && theme.TryColour(token, out c), "precondition: " + token + " resolves");
            return c;
        }

        private static void Near(Color expected, Color seen, string what) =>
            Assert.Less(Mathf.Abs(expected.r - seen.r) + Mathf.Abs(expected.g - seen.g) + Mathf.Abs(expected.b - seen.b), 0.03f, what + ": expected " + expected + ", seen " + seen);

        private static HandSpec Hand(VisualElement e) => e?.Children().OfType<TsRoughFrame>().FirstOrDefault()?.Spec;
        private static VisualElement Disc(VisualElement b) => b.Q(className: TsIconButton.Block + "__disc");
        private static Color Opaque(Color c) => new(c.r, c.g, c.b, 1f);
        private static bool Red(Color c)
        {
            Color.RGBToHSV(c, out float h, out float sat, out _);
            return (h < 15f / 360f || h > 335f / 360f) && sat > 0.5f;
        }

        private void CloseCheckClosed(OnTapView view, MarkerView anchor, string style, string mode)
        {
            string l = style + " " + mode + ": ";
            Assert.IsTrue(anchor.Selected && anchor.SymbolFillShown, l + "OT-128: the marker Selected, its shape filled");
            Near(anchor.LeaderLineColor, anchor.SymbolFill, l + "OT-128: in its category's colour");
            Assert.AreEqual(1f, anchor.AlphaNow, 0.01f, l + "OT-128: at full strength");
            var mark = view.Root.Q<TsMark>("place-float-mark");
            Assert.IsNotNull(mark, l + "OT-130: the name on the App tab's Highlight");
            Assert.AreEqual(OnTapPlaceWords.Of(Session, anchor.PoiId).Title, mark.Text.text, l + "OT-130: the place's name");
            var brush = Hand(mark);
            if (style == "premium") Assert.IsTrue(brush == null || mark.Q<TsRoughFrame>().resolvedStyle.display == DisplayStyle.None, l + "OT-130: Premium's Highlight draws no brush");
            else
            {
                Assert.AreEqual(HandShapeKind.Brush, brush?.Shape, l + "OT-130: Playful's brush stroke behind the name");
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(mark.Text.resolvedStyle.color, Opaque(brush.Face)), 4.5f, l + "OT-130: the name reads on its brush");
            }
            var roles = new Dictionary<string, string> { ["guide"] = "guide", [OnTapView.AboutKey] = "story", [OnTapRule.MediaSlotKey] = "media", ["save"] = "save" };
            foreach (var kv in roles)
            {
                var b = view.Button(kv.Key);
                Assert.AreEqual(kv.Value, b.Role, l + "OT-22/23: " + b.name + "'s role");
                if (style != "playful") continue;
                var face = Hand(Disc(b))?.Face ?? default;
                Near(Tok(view.Root, "--ts-el-role-" + kv.Value), face, l + "OT-22: " + b.name + "'s paper");
                var tie = view.Ties[view.Buttons.ToList().IndexOf(b)];
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(tie.TapeInk, Opaque(tie.TapeFace)), 4.5f, l + "OT-22: " + b.name + "'s tape words 4.5:1");
            }
            Assert.IsNotNull(_panel.Line, l + "precondition: the line");
            Near(Tok(view.Root, style == "premium" ? "--ts-ontap-line" : "--ts-hand-ink"), _panel.Line.Core, l + (style == "premium" ? "OT-19/58" : "OT 22 Dez: the strings' ink") + ": the line's core");
            if (style == "premium") Near(Tok(view.Root, "--ts-ontap-halo"), _panel.Line.Halo, l + "OT-19/58: the line's edge");
            else Assert.Less(_panel.Line.Halo.a, 0.01f, l + "OT 22 Dez: one simple line, no edge");
            Assert.LessOrEqual(WorldLineView.HaloPt, 2f, l + "OT-19: a fine edge");
            if (style == "playful")
            {
                var main = Hand(view.Main.Face);
                Assert.IsNotNull(main, l + "precondition: the main balloon's frame");
                Assert.IsTrue(main.Volume, l + "OT-108: the main balloon's volume");
                Assert.Greater(main.Lip, 0d, l + "OT-108: its lip");
                Near(Tok(view.Root, "--ts-mat-balloon-lip"), main.LipCol, l + "OT-108/110: the lip in --ts-mat-balloon-lip (the wall's gold)");
                Near(Tok(view.Root, "--ts-wall-mark"), main.LipCol, l + "OT-110: the wall's gold");
            }
        }

        private static void CloseCheckSaved(OnTapView view, string style, string mode)
        {
            string l = style + " " + mode + ": ";
            var save = view.Button("save");
            Assert.AreEqual(OnTapView.SavedRole, save.Role, l + "OT-131: the Saved role");
            var heart = save.Q<TsIcon>();
            Color ink = heart.resolvedStyle.color;
            Near(Tok(view.Root, "--ts-el-role-saved-ink"), ink, l + "OT-131: the heart in the Saved ink");
            var vol = Disc(save).Q<TsVolume>();
            Color face = style == "premium" ? (vol != null ? vol.FaceColour : Disc(save).resolvedStyle.backgroundColor) : Hand(Disc(save))?.Face ?? default;
            float ratio = UIAccessibility.ContrastRatio(ink, Opaque(face));
            Debug.Log("[OnTap] saved " + l + "heart " + ink + " on " + face + " = " + ratio.ToString("F2") + ":1");
            Assert.GreaterOrEqual(ratio, 4.5f, l + "OT-131: the heart 4.5:1 on its face");
            Assert.IsTrue(Red(style == "premium" ? ink : face), l + "OT-131: red (" + (style == "premium" ? "the heart" : "the paper") + ")");
            if (style == "playful")
            {
                var tie = view.Ties[view.Buttons.ToList().IndexOf(save)];
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(tie.TapeInk, Opaque(tie.TapeFace)), 4.5f, l + "OT-131: Saved on the tape 4.5:1");
            }
        }

        private void CloseCheckMedia(OnTapView view, string style, string mode)
        {
            string l = style + " " + mode + ": ";
            float k = (float)(_panel.Box.W / _panel.DesignSize.x);
            foreach (var kind in view.Kinds.Kinds.Append(view.Kinds.Chevron.Button))
                Assert.GreaterOrEqual(Mathf.Min(kind.layout.width + 2 * kind.Slop.x, kind.layout.height + 2 * kind.Slop.y) * k, 43.9f, l + "OT-57: " + kind.name + "'s 44 pt target");
            var disc = Disc(view.Kinds.Kinds[0]);
            if (style == "premium")
            {
                float dh = 0f;
                Assert.IsTrue(ThemeController.TryResolverFor(view.Root, out var theme) && theme.TryPixels("--ts-subrow-v12-disc", out dh), "precondition: the V12 panel-row disc's token");
                Assert.AreEqual(dh, disc.layout.height, 0.5f, l + "AT-255 (V12d, supersedes AT-219's r11 disc): the kind is the V12 panel-row disc");
                var row = view.Kinds.SecondRow.resolvedStyle;
                theme.TryPixels("--ts-subrow-row-radius", out float r);
                foreach (var corner in new[] { row.borderTopLeftRadius, row.borderTopRightRadius, row.borderBottomLeftRadius, row.borderBottomRightRadius })
                    Assert.AreEqual(r, corner, 0.5f, l + "OT-71/77: the raised row round at every corner, the top right too");
                var rowStep = TsSurface.StepOf(view.Kinds.SecondRow);
                Assert.AreNotEqual(SurfaceStep.Auto, rowStep, l + "OT-71: the raised row settles on a step");
                Near(Tok(view.Root, rowStep == SurfaceStep.N1 ? SurfaceRule.N1Face : rowStep == SurfaceStep.N2 ? SurfaceRule.N2Face : SurfaceRule.N3Face),
                    view.Kinds.SecondRow.hierarchy.Children().OfType<TsVolume>().First().FaceColour, l + "OT-71: the raised row on the bar, one level up");
            }
            else
            {
                Color ground = default, ink = disc.Q<TsIcon>().resolvedStyle.color;
                Assert.IsTrue(TsSurface.LookOf(disc) is { } look && ThemeController.TryResolverFor(view.Root, out var theme) && theme.TryColour(look.Face, out ground), l + "precondition: the kind wears a surface pick");
                Assert.Greater(ground.a, 0.5f, l + "precondition: the kind's drawn face");
                Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(ink, Opaque(ground)), 4.5f, l + "KIT-U4A light disc (supersedes OT-106's pink): the icon 4.5:1");
            }
        }

        private static Rect In(VisualElement e, VisualElement root)
        {
            Vector2 a = e.ChangeCoordinatesTo(root, Vector2.zero), b = e.ChangeCoordinatesTo(root, e.layout.size);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        private Vector2 SeenSize(VisualElement el)
        {
            var t = _panel.Document.transform;
            var r = el.worldBound;
            Vector2 a = Camera.main.WorldToScreenPoint(t.TransformPoint(new Vector3(r.xMin, r.yMin, 0f)));
            Vector2 b = Camera.main.WorldToScreenPoint(t.TransformPoint(new Vector3(r.xMax, r.yMax, 0f)));
            return new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
        }

        [UnityTest]
        public IEnumerator NearTheWall_ThePanelStaysOnTheScreen_ItsButtonsKeepAFingersSize()
        {
            yield return FlatWall();
            foreach (float zoom in new[] { 4f, 8f })
                foreach (var style in new[] { "premium", "playful" })
                {
                    UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(zoom);
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode("light");
                    yield return Frames(4);
                    var anchor = Anchor();
                    yield return Frames(3);
                    var view = Open(anchor.PoiId);
                    yield return Frames(8);
                    var b = _panel.Box;
                    Debug.Log("[OnTap] near " + zoom + " " + style + ": box " + b + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " stage " + _panel.Guide?.Stage);
                    Assert.IsTrue(b.X >= -1 && b.Y >= -1 && b.X + b.W <= ScreenFrame.Of(Camera.main).W + 1 && b.Y + b.H <= ScreenFrame.Of(Camera.main).H + 1,
                        "near (zoom " + zoom + ", " + style + "): the panel on the screen: " + b);
                    float pxPerPt = (float)(Screen.width / ScreenFrame.Of(Camera.main).W);
                    foreach (var btn in view.Buttons)
                    {
                        var seen = SeenSize(btn) / pxPerPt;
                        Assert.GreaterOrEqual(Mathf.Min(seen.x, seen.y), 43.5f, "near (zoom " + zoom + ", " + style + "): " + btn.name + " a finger's size: " + seen);
                    }
                    yield return Print("near_" + zoom + "_" + style);
                    Object.Destroy(_panel.gameObject);
                    _panel = null;
                    yield return Frames(2);
                }
        }
        [UnityTest]
        public IEnumerator TheSize_OpensAtSixCm_FollowsWalkingAtHalf_PinchAndReset_InThreeFormats()
        {
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return FlatWall();
            foreach (var (format, w, h) in new[] { ("phone", 390, 844), ("tablet_portrait", 1008, 1443), ("tablet_landscape", 1443, 1008) })
                using (new CardTestInput.FixedGameViewSize(w, h))
                {
                    UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
                    yield return Frames(6);
                    var anchor = Anchor();
                    yield return Frames(3);
                    var view = Open(anchor.PoiId);
                    yield return Frames(8);
                    double shortPt = System.Math.Min(ScreenFrame.Of(Camera.main).W, ScreenFrame.Of(Camera.main).H);
                    double floorPt = view.Float.PanelW() * OnTapView.MinScale;
                    double Expect(double k) => System.Math.Min(0.6 * shortPt, System.Math.Max(floorPt, System.Math.Max(0.2 * shortPt,
                        System.Math.Min(0.6 * shortPt, WorldSizeRule.OpenPt(6)) * k)));
                    foreach (var (at, zoom, k) in new[] { ("2m_open", 2f, 1.0), ("1m", 4f, System.Math.Sqrt(2)), ("4m", 1f, System.Math.Sqrt(0.5)) })
                    {
                        UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(zoom);
                        yield return new WaitForSecondsRealtime(1.5f);
                        double body = BodyPt();
                        Debug.Log("[OnTap] size " + format + " " + at + ": body " + body.ToString("F0") + " dp = " + (body / WorldSizeRule.DpPerCm).ToString("F2")
                            + " cm = " + (100 * body / shortPt).ToString("F0") + " % of the short side; expected " + (Expect(k) / WorldSizeRule.DpPerCm).ToString("F2") + " cm; S0 "
                            + _panel.State.S0.ToString("F3") + " S " + _panel.SeenS.ToString("F3"));
                        Assert.AreEqual(Expect(k) / WorldSizeRule.DpPerCm, body / WorldSizeRule.DpPerCm, 0.2, format + " at " + at + ": the body's cm");
                        yield return Print("size_" + format + "_" + at);
                    }
                    _panel.State.Zoom = 3;
                    yield return Frames(4);
                    double pinched = BodyPt() * _panel.State.Zoom;
                    Assert.LessOrEqual(pinched, 0.9 * shortPt + 1, format + ": the pinch stops at 90 % of the short side");
                    Assert.Greater(pinched, 0.6 * shortPt, format + ": the pinch goes past the automatic 60 %");
                    yield return new WaitForSecondsRealtime(0.3f);
                    yield return UnderThePinchedPanel(view, anchor, format);
                    yield return Print("size_" + format + "_pinched");
                    _panel.Home();
                    yield return Frames(6);
                    Assert.AreEqual(Expect(1) / WorldSizeRule.DpPerCm, BodyPt() / WorldSizeRule.DpPerCm, 0.2, format + ": the reset opens it again at 6 cm where it stands");
                    Assert.AreEqual(1, _panel.State.Zoom, 1e-9);
                    yield return Print("size_" + format + "_reset");
                    if (format == "tablet_portrait")
                    {
                        double before = BodyPt();
                        using (new CardTestInput.FixedGameViewSize(h, w))
                        {
                            yield return Frames(10);
                            Assert.AreEqual(before / WorldSizeRule.DpPerCm, BodyPt() / WorldSizeRule.DpPerCm, 0.2, "turned to landscape: the same cm");
                        }
                    }
                    Object.Destroy(_panel.gameObject);
                    _panel = null;
                    yield return Frames(2);
                }
        }

        private IEnumerator UnderThePinchedPanel(OnTapView view, MarkerView anchor, string format)
        {
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            int under = 0;
            foreach (var m in Session.SpawnedMarkers)
            {
                if (m == null || m == anchor || !m.gameObject.activeInHierarchy) continue;
                var px = cam.WorldToScreenPoint(m.transform.position);
                var pt = f.ToPt(px);
                bool meets = WallPanelView.GivesWayTo(_panel.Box, new ScreenPoint(pt.x, pt.y), WallPanelView.TouchRadiusPt(m, cam, f));
                Assert.AreEqual(meets, m.GivenWay, format + ": " + m.PoiId + " gives way only under the panel's box");
                if (meets) { under++; Assert.IsFalse(m.GetComponent<CanvasGroup>().blocksRaycasts, format + ": " + m.PoiId + " under the panel takes no tap"); }
                foreach (var t in m.GetComponentsInChildren<RectTransform>())
                    if (Vector3.Dot(t.forward, cam.transform.forward) < 0f || t.lossyScale.x < 0f)
                        Debug.Log("[OnTap] seen from behind " + format + ": " + m.PoiId + " / " + t.name + " fwd " + t.forward + " scale " + t.lossyScale);
            }
            Debug.Log("[OnTap] pinched " + format + ": " + under + " markers gave way under " + _panel.Box);
            foreach (var btn in view.Buttons)
            {
                var px = ScreenOf(_panel.Document, btn);
                if (px.x < 0 || px.y < 0 || px.x > Screen.width || px.y > Screen.height) continue;
                var hits = new List<UnityEngine.EventSystems.RaycastResult>();
                var es = UnityEngine.EventSystems.EventSystem.current;
                es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = px }, hits);
                Assert.Greater(hits.Count, 0, format + ": something under " + btn.name);
                Assert.IsNull(hits[0].gameObject != null ? hits[0].gameObject.GetComponentInParent<MarkerView>() : null, format + ": a finger on " + btn.name + " reaches no marker");
            }
            foreach (var doc in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var chip = doc.rootVisualElement?.Q("ts-time-entry");
                if (chip == null || chip.resolvedStyle.display == DisplayStyle.None) continue;
                var b = chip.worldBound;
                bool meets = ScreenBandRule.Covered(new ScreenRect(b.x, b.y, b.width, b.height), new[] { new ScreenRect(_panel.Box.X, _panel.Box.Y, _panel.Box.W, _panel.Box.H) });
                if (meets) Assert.IsNull(ScreenFrame.RectOf(chip), format + ": the time chip hides under the pinched panel " + b);
                Debug.Log("[OnTap] time chip " + format + ": " + b + " under the panel " + meets);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator EveryButton_TakesAFingerAt44Pt_TheDrawingUnchanged_InTheFourLooks()
        {
            yield return FlatWall();
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var anchor = Anchor();
            yield return Frames(3);
            float pxPerPt = (float)(Screen.width / ScreenFrame.Of(Camera.main).W);
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                var view = Open(anchor.PoiId);
                string pressed = null;
                view.Pressed += a => pressed ??= a;
                _panel.State.Zoom = WallPanelState.ZoomMin;
                yield return Frames(8);
                foreach (var btn in view.Buttons.ToList())
                {
                    var seen = SeenSize(btn) / pxPerPt;
                    var hit = btn.Q("hit");
                    Assert.IsNotNull(hit, btn.name + ": its hit strip");
                    Assert.AreEqual(0f, hit.resolvedStyle.backgroundColor.a, 1e-3f, btn.name + ": the strip is clear (the drawing unchanged)");
                    foreach (var off in new[] { new Vector2(21.5f, 0f), new Vector2(0f, -21.5f) })
                    {
                        var px = ScreenOf(_panel.Document, btn) + off * pxPerPt;
                        var hits = new List<UnityEngine.EventSystems.RaycastResult>();
                        var es = UnityEngine.EventSystems.EventSystem.current;
                        es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = px }, hits);
                        var reached = hits.Count > 0 ? hits[0].element : null;
                        var under = reached;
                        while (under != null && under != btn) under = under.parent;
                        Debug.Log("[OnTap] touch " + style + " " + mode + " " + btn.name + " drawn " + seen.x.ToString("F1") + " x " + seen.y.ToString("F1") + " pt, slop "
                            + btn.Slop + " px, finger " + off + " pt reached " + (reached?.name ?? "nothing"));
                        Assert.AreEqual(btn, under, style + " " + mode + ": a finger " + off + " pt from " + btn.name + "'s centre reaches it (drawn " + seen + " pt; reached " + (reached?.name ?? "nothing") + ")");
                        pressed = null;
                        yield return Finger(px);
                        yield return Frames(3);
                        Assert.AreEqual(btn.name.Substring("place-float-".Length), pressed, style + " " + mode + ": the finger " + off + " pt off " + btn.name + " ran its action");
                        if (view.MediaOpen) { view.OpenMedia(false); yield return Frames(6); }
                    }
                }
                float k = (float)(_panel.Box.W / _panel.DesignSize.x);
                Debug.Log("[OnTap] touch " + style + " " + mode + ": floor scale " + k.ToString("F3") + " pt/px (pinch " + _panel.State.Zoom.ToString("F2") + ")");
                foreach (var btn in view.Buttons)
                    Assert.GreaterOrEqual(Mathf.Min(btn.layout.width + 2 * btn.Slop.x, btn.layout.height + 2 * btn.Slop.y) * k, 43.9f, style + " " + mode + ": " + btn.name + "'s target");
                Object.Destroy(_panel.gameObject);
                _panel = null;
                yield return Frames(2);
            }
        }

        private double BodyPt() => _panel.Content.Body.width * _panel.Scale;
    }

    [Category("Wall")]
    public class OnTapVisitorWallSceneTests : SearchSceneFixture
    {
        private WallPanelView _panel;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (_panel != null) Object.Destroy(_panel.gameObject);
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlayfulMedia_OnTheVisitorsWall_TheBunchOnlySlides_KeepsItsScale()
        {
            ThemeController.SetTheme("playful");
            ThemeController.SetMode("light");
            yield return OnTapSceneTests.FlatWallOf(Session);
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            for (int i = 0; i < 4; i++) yield return null;
            var cam = Camera.main;
            var m = Session.SpawnedMarkers.FirstOrDefault(x => x != null && x.PoiId == "painting") ?? Session.SpawnedMarkers.First(x => x != null);
            float depth = Vector3.Dot(m.transform.position - cam.transform.position, cam.transform.forward);
            cam.transform.position += m.transform.position - cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, depth));
            for (int i = 0; i < 3; i++) yield return null;
            var view = OnTapSceneTests.OpenOn(Session, m.PoiId, out _panel);
            for (int i = 0; i < 8; i++) yield return null;
            double scale0 = _panel.Scale;
            Debug.Log("[OnTap] visitor " + m.PoiId + " closed: box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + scale0.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " tier " + _panel.Tier + " ws " + _panel.Document.worldSpaceSize + " class open " + _panel.Class.OpenCm + " min " + _panel.Class.Min?.Px(390) + " max " + _panel.Class.Max?.Px(390) + " dist " + _panel.DistanceM.ToString("F2"));
            yield return Print("visitor_open_playful_light");
            view.OpenMedia(true);
            for (int i = 0; i < 30; i++) yield return null;
            Debug.Log("[OnTap] visitor " + m.PoiId + " media: box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " tier " + _panel.Tier + " ws " + _panel.Document.worldSpaceSize);
            yield return Print("visitor_media_playful_light");
            Assert.GreaterOrEqual(_panel.Scale, scale0 * 0.99, "OT-118: the bunch slid, kept its closed scale (" + _panel.Tier + ", fitK " + _panel.FitK.ToString("F2") + ")");
            Assert.GreaterOrEqual(_panel.Scale, OnTapView.BunchMinScale - 0.01, "OT-118: never under the Lab's body scale");
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", "OnTap_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
