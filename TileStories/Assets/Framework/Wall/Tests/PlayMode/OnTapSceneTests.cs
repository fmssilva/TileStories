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
    // On tap on the REAL LivingRoom scene, on the flat wall (the no-AR stage): its view (OnTapView) as the wall panel's content, Premium's
    // small panel and Playful's balloon bunch, closed and with Media open, in the four looks (phone portrait).
    // Prints: TestEvidence/Wall/OnTap_<state>_<style>_<mode>.png (the design review copies them next to ot5/).
    [Category("Wall")]
    public class OnTapSceneTests : SearchSceneFixture
    {
        // calibrated on the wall with its dev test places (without them the painting takes a larger class: OT-118 shrinks the bunch, open)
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

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(Session, screens));
            yield return null;
        }

        // The Ribeira Palace (the OT5 boards' place: every header word and a picture), else St George's Castle, brought to the screen's
        // lower middle (the float opens above it, as the boards)
        private MarkerView Anchor()
        {
            var cam = Camera.main;
            var m = Session.SpawnedMarkers.FirstOrDefault(x => x != null && x.PoiId == "painting") ?? Session.SpawnedMarkers.First(x => x != null && x.PoiId == "lamp");
            var at = m.transform.position;
            float depth = Vector3.Dot(at - cam.transform.position, cam.transform.forward);
            cam.transform.position += at - cam.ViewportToWorldPoint(new Vector3(0.5f, 0.3f, depth));
            return m;
        }

        // On tap for `poiId` in the look now: the app's default row (OT-11) and Media's kinds (the host resolves them over the actions, 4b)
        private OnTapView Open(string poiId)
        {
            var s = new OnTapSettings();
            var kinds = s.media.Select(m => new TapButton(m.action, m.icon, m.word, true)).ToList();
            var row = s.buttons.Select(b => new TapButton(b.action, b.icon, b.word, b.action != "card", b.action == OnTapRule.MediaSlotKey,
                b.action == OnTapRule.MediaSlotKey ? kinds : null)).ToList();
            var view = new OnTapView(OnTapPlaceWords.Of(Session, poiId), row, kinds, ThemeController.Theme == "playful");
            _panel = WallPanelView.Make(Session, poiId, WorldClasses.Panel, null, view.Content);
            Assert.IsNotNull(_panel, "the panel was made beside " + poiId);
            // - the line's shape from the style's plan, as OnTapHost sets it (OT-120: a soft S in both styles)
            var styleRecipe = OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));
            _panel.LineKind = OnTapComposeRule.PlanFor(s, styleRecipe, ThemeController.Theme, ThemeController.CurrentMode, "", new TapEnv(390, true))[OnTapComposeRule.Line];
            Assert.AreEqual("string", _panel.LineKind, "OT-120: the main line a soft S in " + ThemeController.Theme);
            view.Attach(_panel);
            return view;
        }

        [UnityTest]
        public IEnumerator TheView_PremiumPanelAndPlayfulBunch_ClosedAndMediaOpen_InTheFourLooks()
        {
            yield return FlatWall();
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
            var anchor = Anchor();
            yield return Frames(3);
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                var view = Open(anchor.PoiId);
                yield return Frames(6);
                Debug.Log("[OnTap] " + anchor.PoiId + " " + style + " " + mode + ": " + _panel.Guide?.Stage + " box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " buttons " + view.Buttons.Count + " | view " + view.layout + " root " + _panel.Document.rootVisualElement.layout + " ws " + _panel.Document.worldSpaceSize
                    + " main " + (view.Main != null ? view.Main.Balloon.layout + " in " + view.Main.layout : "-") + " ramp " + view.RampAlpha.ToString("F2") + " met " + view.RampMet);
                yield return Print("open_" + style + "_" + mode);
                // - the zoom at 2x on the wall's default Zoom controls (None + pill): the pill alone, no column (WP-101)
                var zoomView = Object.FindFirstObjectByType<ZoomControlView>();
                var pillAt = ScreenFrame.RectOf(zoomView.Pill);
                var panelBox = zoomView.Root.panel.visualTree.layout;
                Assert.IsNotNull(pillAt, "the 2x pill shows while zoomed");
                Assert.IsTrue(panelBox.Contains(zoomView.Pill.worldBound.center) && zoomView.Pill.worldBound.center.x > panelBox.width / 2 && zoomView.Pill.worldBound.center.y > panelBox.height / 2,
                    "on the screen, bottom right: " + zoomView.Pill.worldBound);
                Assert.IsNull(ScreenFrame.RectOf(zoomView.Root.Q("zoom-button-strip")), "no column under None + pill");
                // - held (two fingers, WP-102): the CTA gold glow behind the body; moved: the reset on its top right (WP-100); home: both gone
                _panel.State.Zoom = 1.12;
                _panel.SetHeld(true);
                yield return Frames(4);
                if (style == "premium") Assert.AreEqual(DisplayStyle.Flex, _panel.HeldGlow.parent.resolvedStyle.display, "the glow while held");
                else
                {
                    // - OT-112: behind each balloon's own pear, none on the panel
                    Assert.AreEqual(DisplayStyle.None, _panel.HeldGlow.parent.resolvedStyle.display, "no panel glow round the bunch");
                    Assert.AreEqual(TsHalo.Balloon, view.Main.Face.Q<TsHalo>(OnTapView.HeldGlowName)?.Shape, "the main balloon's pear lit");
                    foreach (var t in view.Ties) Assert.AreEqual(TsHalo.Balloon, t.Face.Q<TsHalo>(OnTapView.HeldGlowName)?.Shape, t.name + "'s pear lit");
                }
                yield return Print("held_" + style + "_" + mode);
                _panel.SetHeld(false);
                yield return Frames(3);
                Assert.AreEqual(DisplayStyle.None, _panel.HeldGlow.parent.resolvedStyle.display, "no glow once let go");
                if (style == "playful") Assert.IsNull(view.Main.Face.Q<TsHalo>(OnTapView.HeldGlowName), "the balloons' glow gone once let go");
                Assert.AreEqual(DisplayStyle.Flex, _panel.ResetButton.resolvedStyle.display, "the reset while moved");
                yield return Print("moved_" + style + "_" + mode);
                yield return FingerOn(_panel.Document, _panel.ResetButton);
                yield return Frames(3);
                Assert.IsFalse(_panel.State.Moved, "the reset sends it home");
                Assert.AreEqual(DisplayStyle.None, _panel.ResetButton.resolvedStyle.display, "no reset at home");
                double scale0 = _panel.Scale;
                view.OpenMedia(true);
                yield return Frames(30);
                Debug.Log("[OnTap] media " + style + " " + mode + ": box " + _panel.Box + " panelPt " + _panel.PanelPt.ToString("F0") + " scale " + _panel.Scale.ToString("F2") + " fitK " + _panel.FitK.ToString("F2") + " tier " + _panel.Tier + " ws " + _panel.Document.worldSpaceSize + " line " + _panel.LineKind + " seen " + (_panel.LineSeen?.Count ?? 0));
                yield return Print("media_" + style + "_" + mode);
                var kinds = view.Kinds;
                Rect chev = In(kinds.Chevron, kinds), first = In(kinds.Kinds[0], kinds);
                if (style == "premium")
                {
                    // - OT-113: the chevron right on the line, the line running under it to the row's end; OT-105: the kinds at the normal gap
                    Rect line = In(kinds.Rule, kinds), disc = In(kinds.Chevron.Q(className: TsIconButton.Block + "__disc"), kinds);
                    Assert.AreEqual(line.center.y, disc.center.y, 2f, "the chevron's centre on the line " + line + " / " + disc);
                    Assert.GreaterOrEqual(line.xMax, disc.center.x, "the line runs to the row's end, under the chevron");
                    for (int k = 1; k < kinds.Kinds.Count; k++)
                        Assert.AreEqual(In(kinds.Kinds[1], kinds).xMin - In(kinds.Kinds[0], kinds).xMax, In(kinds.Kinds[k], kinds).xMin - In(kinds.Kinds[k - 1], kinds).xMax, 0.5f,
                            "one normal gap between kinds, none widened to cut a kind in half (" + k + ")");
                }
                else
                {
                    // - OT-104: on the top roller's right end, over the kinds; OT-107: no line of the main balloon's own (only the main line)
                    Assert.Less(chev.center.y, first.yMin, "the chevron on the top roller, over the kinds");
                    Assert.Greater(chev.center.x, kinds.layout.width / 2f, "at its right end");
                    Assert.AreEqual(0, view.Main.LinePoints.Count, "no knot -> main balloon segment");
                    // - OT-114: the scroll's top by Media's top; OT-118: opening it never shrank the bunch; OT-111: one line width
                    var media = view.Ties[view.Buttons.ToList().IndexOf(view.Button(OnTapRule.MediaSlotKey))];
                    Assert.AreEqual(media.Centre.y - OnTapView.ScrollOverMedia, kinds.layout.y, 1f, "the scroll's top by Media");
                    // - OT-118: the bunch slides (flush to the band before any shrink) and keeps its closed scale
                    Assert.GreaterOrEqual(_panel.Scale, scale0 * 0.99, "the bunch slid, kept its closed scale (" + _panel.Tier + ")");
                    Assert.AreEqual(OnTapView.LinePx, _panel.ContentLineWidth ?? 0f, 1e-3f, "the main line at the strings' width");
                    foreach (var t in view.Ties) Assert.AreEqual(OnTapView.LinePx, t.LineWidth, 1e-3f);
                }
                Object.Destroy(_panel.gameObject);
                _panel = null;
                yield return Frames(2);
            }
        }

        // An element's box in another's own space (design px; a world-space document's worldBound is in its world units)
        private static Rect In(VisualElement e, VisualElement root)
        {
            Vector2 a = e.ChangeCoordinatesTo(root, Vector2.zero), b = e.ChangeCoordinatesTo(root, e.layout.size);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        // A button's size on the screen (px): its box's corners in the document's own space through its transform
        private Vector2 SeenSize(VisualElement el)
        {
            var t = _panel.Document.transform;
            var r = el.worldBound;
            Vector2 a = Camera.main.WorldToScreenPoint(t.TransformPoint(new Vector3(r.xMin, r.yMin, 0f)));
            Vector2 b = Camera.main.WorldToScreenPoint(t.TransformPoint(new Vector3(r.xMax, r.yMax, 0f)));
            return new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
        }

        // Near the wall (the zoom far in, as a visitor a step from the tiles): the panel stays on the screen and readable, its buttons
        // keep their 44 pt finger size, in both looks. Prints: OnTap_near_<zoom>_<style>.png
        [UnityTest]
        public IEnumerator NearTheWall_ThePanelStaysOnTheScreen_ItsButtonsKeepAFingersSize()
        {
            yield return FlatWall();
            foreach (float zoom in new[] { 4f, 8f })
                foreach (var style in new[] { "premium", "playful" })
                {
                    ARZoomState.SetZoom(zoom, 1f, 12f);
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
        // The panel's size by the screen (WP-118..121, WC-S1 model C), Premium light on the flat wall: it opens at 6 cm on the screen (dp),
        // within 20-60 % of the short side; walking (the zoom: x2 = half the distance) it follows at half; the pinch reaches 90 % of the
        // short side; the reset opens it again at 6 cm where the visitor stands; turning the tablet keeps the cm. Formats in dp: the phone
        // 390 x 844, the tablet 1008 x 1443 (16.0 x 22.9 cm, the study's 11"). On tap's touch floor (0.92 of its 280 px body, WP-42) stays.
        // Prints: OnTap_size_<format>_<at>.png
        [UnityTest]
        public IEnumerator TheSize_OpensAtSixCm_FollowsWalkingAtHalf_PinchAndReset_InThreeFormats()
        {
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return FlatWall();
            foreach (var (format, w, h) in new[] { ("phone", 390, 844), ("tablet_portrait", 1008, 1443), ("tablet_landscape", 1443, 1008) })
                using (new CardTestInput.FixedGameViewSize(w, h))
                {
                    ARZoomState.SetZoom(2f, 1f, 12f);
                    yield return Frames(6);
                    var anchor = Anchor();
                    yield return Frames(3);
                    Open(anchor.PoiId);
                    yield return Frames(8);
                    double shortPt = System.Math.Min(ScreenFrame.Of(Camera.main).W, ScreenFrame.Of(Camera.main).H);
                    double floorPt = OnTapView.PanelW * OnTapView.MinScale;
                    double Expect(double k) => System.Math.Min(0.6 * shortPt, System.Math.Max(floorPt, System.Math.Max(0.2 * shortPt,
                        System.Math.Min(0.6 * shortPt, WorldSizeRule.OpenPt(6)) * k)));
                    foreach (var (at, zoom, k) in new[] { ("2m_open", 2f, 1.0), ("1m", 4f, System.Math.Sqrt(2)), ("4m", 1f, System.Math.Sqrt(0.5)) })
                    {
                        ARZoomState.SetZoom(zoom, 1f, 12f);
                        yield return new WaitForSecondsRealtime(1.5f);
                        double body = BodyPt();
                        Debug.Log("[OnTap] size " + format + " " + at + ": body " + body.ToString("F0") + " dp = " + (body / WorldSizeRule.DpPerCm).ToString("F2")
                            + " cm = " + (100 * body / shortPt).ToString("F0") + " % of the short side; expected " + (Expect(k) / WorldSizeRule.DpPerCm).ToString("F2") + " cm; S0 "
                            + _panel.State.S0.ToString("F3") + " S " + _panel.SeenS.ToString("F3"));
                        Assert.AreEqual(Expect(k) / WorldSizeRule.DpPerCm, body / WorldSizeRule.DpPerCm, 0.2, format + " at " + at + ": the body's cm");
                        yield return Print("size_" + format + "_" + at);
                    }
                    // - the pinch past 60 % (the visitor's), at most 90 % of the short side; then the reset: 6 cm again at 4 m
                    _panel.State.Zoom = 3;
                    yield return Frames(4);
                    double pinched = BodyPt() * _panel.State.Zoom;
                    Assert.LessOrEqual(pinched, 0.9 * shortPt + 1, format + ": the pinch stops at 90 % of the short side");
                    Assert.Greater(pinched, 0.6 * shortPt, format + ": the pinch goes past the automatic 60 %");
                    yield return Print("size_" + format + "_pinched");
                    _panel.Home();
                    yield return Frames(6);
                    Assert.AreEqual(Expect(1) / WorldSizeRule.DpPerCm, BodyPt() / WorldSizeRule.DpPerCm, 0.2, format + ": the reset opens it again at 6 cm where it stands");
                    Assert.AreEqual(1, _panel.State.Zoom, 1e-9);
                    yield return Print("size_" + format + "_reset");
                    if (format == "tablet_portrait")
                    {
                        // - turning the tablet keeps the cm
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

        // The body's width on the screen now (dp), before the visitor's pinch
        private double BodyPt() => _panel.Content.Body.width * _panel.Scale;
    }
}
