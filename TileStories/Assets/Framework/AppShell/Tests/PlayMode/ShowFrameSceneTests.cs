// The show frame on LivingRoom: corners, zoom, entry run, wall mesh.
// U-DC15, DC-173/174/196/199: a big detail gets corners 28 % of the shorter side; a small one zooms by one factor with a soft close after 1.2 s; a pinch takes it over.
// H13: a new frame flies in, runs one light, then breathes over a .14 glow, nothing dimmed; Reduce motion holds it still; on the wall the same rule draws one line mesh.
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class ShowFrameSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Picture = "block_10";
        private const string Text = "block_21";
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            _tour?.Voice?.Stop();
            Card?.ShowMark.Clear();
            HelpersWorldDemo.Clear();
            HelpersWorldDemo.Pin = null;
            Motion(ServicesSettings.MotionPhone);
            Look("premium", "light");
            SelectionEventBus.Clear();
            yield return null;
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator Open()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        private IEnumerator ShowDetail(Rect natural)
        {
            Assert.IsTrue(Card.ShowBlock(Painting, Picture, CardShowMark.Mark.Detail(0, natural)), "the show runs");
            for (int i = 0; i < 240 && Card.ShowMark.Frame?.Target == null; i++) yield return null;
            Assert.IsNotNull(Card.ShowMark.Frame?.Target, "the corners are drawn");
            yield return CardTestInput.UntilStill(Sheet);
        }

        private static IEnumerator Seconds(float s)
        {
            float end = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        private VisualElement Frame => Card.ShowMark.On;
        private Vector2 FrameSize => new(Frame.layout.width, Frame.layout.height);

        private Rect DetailPx(Rect natural)
        {
            var texture = Frame.Q(className: "card-image__picture").resolvedStyle.backgroundImage.texture;
            var at = RegionRectRule.InFrame(natural, (float)texture.width / texture.height, FrameSize.x / FrameSize.y);
            return new Rect(at.x * FrameSize.x, at.y * FrameSize.y, at.width * FrameSize.x, at.height * FrameSize.y);
        }

        private Rect DetailNow(Rect natural)
        {
            var d = DetailPx(natural);
            var z = Card.ShowMark.ZoomState;
            return new Rect(z.Offset + d.position * z.Scale, d.size * z.Scale);
        }

        [UnityTest]
        public IEnumerator ABigDetail_GetsTheCornersOnly_EachCorner28PercentOfTheShorterSide()
        {
            yield return Open();
            var big = new Rect(0.1f, 0.15f, 0.6f, 0.6f);
            yield return ShowDetail(big);
            yield return Seconds(0.8f);
            var corners = Card.ShowMark.Frame;
            Assert.AreSame(Sheet.Stack.SlotOfBlock(Picture).Q(className: "card-image"), corners.parent, "on the block's picture");
            Assert.AreEqual(1f, Card.ShowMark.ZoomTarget, "over a third of the picture: no zoom");
            Assert.AreEqual(1f, Card.ShowMark.ZoomState.Scale, 1e-3f);
            var d = DetailPx(big);
            var at = corners.Target.Value;
            Assert.AreEqual(d.center.x, at.center.x, 1f, "the corners on the detail");
            Assert.AreEqual(d.center.y, at.center.y, 1f);
            Assert.AreEqual(Mathf.Clamp(0.28f * Mathf.Min(at.width, at.height), 12f, 26f), corners.Corner, 1e-3f, "28 % of the shorter side, 12-26 pt");
            Assert.IsFalse(corners.CloseShown, "no zoom: no close");
            Assert.IsNull(Card.ShowMark.Bar, "a picture's part: no block bar");
        }

        [UnityTest]
        public IEnumerator ASmallDetail_ZoomsByOneFactor_KeepsItsShape_TheSoftCloseTakesItBack(
            [Values("square", "tall", "wide")] string shape)
        {
            yield return Open();
            var small = shape == "square" ? new Rect(0.46f, 0.4f, 0.08f, 0.14f) : shape == "tall" ? new Rect(0.6f, 0.3f, 0.05f, 0.22f) : new Rect(0.25f, 0.55f, 0.2f, 0.07f);
            float shownAt = Time.realtimeSinceStartup;
            yield return ShowDetail(small);
            var d = DetailPx(small);
            Assert.IsTrue(ShowFrameRule.Small(d.size, FrameSize), "precondition: a small detail (" + d.size + " in " + FrameSize + ")");
            float factor = ShowFrameRule.Factor(d.size, FrameSize);
            Assert.AreEqual(factor, Card.ShowMark.ZoomTarget, 1e-3f, "DC-196: one factor min(0.8W/w, 0.8H/h, 4)");
            if (Time.realtimeSinceStartup - shownAt < ShowFrameRule.CloseAfterS - 0.2f) Assert.IsFalse(Card.ShowMark.Frame.CloseShown, "no close before 1.2 s");
            yield return Seconds(Mathf.Max(0f, ShowFrameRule.CloseAfterS + 0.3f - (Time.realtimeSinceStartup - shownAt)));
            Assert.AreEqual(factor, Card.ShowMark.ZoomState.Scale, 1e-3f, "zoomed in 0.6 s");
            var at = Card.ShowMark.Frame.Target.Value;
            Assert.AreEqual(d.width / d.height, at.width / at.height, 0.02f, "the corners keep the detail's shape");
            Assert.AreEqual(d.width * factor, at.width, 1f, "the detail grows evenly");
            var now = DetailNow(small);
            Assert.AreEqual(now.center.x, at.center.x, 1f, "the corners follow the detail");
            Assert.AreEqual(now.center.y, at.center.y, 1f);
            Assert.IsTrue(at.xMin > 0.5f || at.xMax < FrameSize.x - 0.5f, "never stretched to the picture's edges");
            Assert.IsTrue(new Rect(Vector2.zero, FrameSize).Contains(at.center), "inside the picture");
            Debug.Log("[U-DC15] " + shape + " detail " + d.size + " in " + FrameSize + ": factor " + factor.ToString("0.00"));

            var close = Card.ShowMark.Frame.CloseButton;
            Assert.IsTrue(Card.ShowMark.Frame.CloseShown, "DC-174: the soft close after 1.2 s");
            Assert.GreaterOrEqual(close.worldBound.width, 44f, "a 44 pt target");
            yield return CardTestInput.Tap(close.panel, close.worldBound.center);
            yield return Seconds(ShowFrameRule.BackS + 0.2f);
            Assert.AreEqual(1f, Card.ShowMark.ZoomState.Scale, 1e-3f, "back in 0.4 s");
            Assert.IsNotNull(Card.ShowMark.Frame?.Target, "the corners stay on the detail");
            Assert.IsFalse(Card.ShowMark.Frame.CloseShown);
            Assert.IsTrue(Sheet.IsOpen, "the card stays open");
        }

        [UnityTest]
        public IEnumerator AVisitorsPinch_EndsTheGuidesZoom_TheCornersStayOnWhatTheySee()
        {
            yield return Open();
            var small = new Rect(0.46f, 0.4f, 0.08f, 0.14f);
            yield return ShowDetail(small);
            yield return Seconds(ShowFrameRule.ZoomS + 0.2f);
            Assert.IsTrue(Card.ShowMark.Zoomed && !Card.ShowMark.HandedOver, "precondition: the guide's zoom");
            var frame = Frame.worldBound;
            yield return CardTestInput.CtrlWheel(Frame.panel, frame.center, -6f);
            yield return Seconds(0.2f);
            Assert.IsTrue(Card.ShowMark.HandedOver, "DC-199: the visitor's pinch ends the guide's zoom");
            yield return Seconds(ShowFrameRule.HoldS + 0.3f);
            Assert.IsTrue(Card.ShowMark.Zoomed, "it never goes back by itself once the visitor took it");
            var at = Card.ShowMark.Frame.Target.Value;
            var now = DetailNow(small);
            var seen = new Rect(Vector2.zero, FrameSize);
            if (seen.Contains(now.center)) Assert.AreEqual(now.center.x, at.center.x, 1.5f, "the corners stay on the detail where the visitor sees it");
            Assert.IsTrue(Sheet.IsOpen);
        }

        private static void Motion(string pick) => AppProfileHost.Service?.Set(ProfileService.Motion, pick, ProfileService.SettingsSource);

        [UnityTest]
        public IEnumerator ANewFrame_FliesIn_RunsItsLightOnce_ThenOnlyTheCornersBreathe_NothingDimmed()
        {
            yield return Open();
            Assert.IsTrue(Card.ShowBlock(Painting, Picture, CardShowMark.Mark.Detail(0, new Rect(0.1f, 0.15f, 0.6f, 0.6f))), "the show runs");
            for (int i = 0; i < 240 && Card.ShowMark.Frame?.Target == null; i++) yield return null;
            var frame = Card.ShowMark.Frame;
            Assert.IsFalse(frame.Still, "precondition: full motion");
            var first = frame.Phase;
            Assert.Greater(first.Scale, 1.0001f, "it flies in from larger");
            Assert.Less(first.Alpha, 1f, "and fades in");
            Assert.IsFalse(first.Running);
            bool ran = false;
            float breathLow = 1f;
            float end = Time.realtimeSinceStartup + ShowFrameRule.FlyS + ShowFrameRule.RunS + ShowFrameRule.BreathS + 0.3f;
            while (Time.realtimeSinceStartup < end)
            {
                var p = frame.Phase;
                if (p.Running) { ran = true; Assert.AreEqual(1f, p.Scale, 1e-4f, "the light runs once the corners clicked"); }
                if (frame.Age > ShowFrameRule.FlyS + ShowFrameRule.RunS) { Assert.IsFalse(p.Running, "the light runs once"); breathLow = Mathf.Min(breathLow, p.Breath); }
                yield return null;
            }
            Assert.IsTrue(ran, "one white light ran round the frame");
            Assert.Greater(frame.RunInk.a, 0.8f, "its light resolves in this look (white, never clear)");
            Assert.Greater(Mathf.Min(frame.RunInk.r, Mathf.Min(frame.RunInk.g, frame.RunInk.b)), 0.85f, "and is white");
            Assert.Less(breathLow, 0.8f, "then the corners breathe");
            Assert.AreEqual(ShowFrameRule.BreathLow, breathLow, 0.08f, "down to the token's low");
            Assert.AreEqual(ShowFrameRule.Glow, frame.GlowAlpha, 1e-4f, "over the faint gold glow (.14)");
            Assert.AreEqual(0.14f, ShowFrameRule.Glow, 1e-4f, "the decided glow");
            Assert.AreEqual(0f, frame.resolvedStyle.backgroundColor.a, "nothing dimmed: the frame paints no surface");
            Assert.AreEqual(1, frame.parent.Query<TsShowFrame>().ToList().Count, "one frame, no veil beside it");
            Assert.AreEqual(1f, frame.parent.resolvedStyle.opacity, "the picture keeps its light");
        }

        [UnityTest]
        public IEnumerator UnderReduceMotion_TheCornersStandStill_NoRun()
        {
            yield return Open();
            Motion(ServicesSettings.MotionReduced);
            yield return null;
            yield return null;
            yield return ShowDetail(new Rect(0.1f, 0.15f, 0.6f, 0.6f));
            var frame = Card.ShowMark.Frame;
            Assert.IsTrue(frame.Still, "Reduce motion: the motion door holds the cue");
            float end = Time.realtimeSinceStartup + ShowFrameRule.FlyS + ShowFrameRule.RunS + 0.4f;
            while (Time.realtimeSinceStartup < end)
            {
                var p = frame.Phase;
                Assert.AreEqual((1f, 1f, false, 1f), (p.Scale, p.Alpha, p.Running, p.Breath), "still corners: no fly-in, no run, no breath");
                yield return null;
            }
            Assert.AreEqual(ShowFrameRule.Glow, frame.GlowAlpha, 1e-4f, "the glow stays, still");
        }

        [UnityTest]
        public IEnumerator OnTheWall_TheSameRule_DrivesOneLineMesh_FlushOnTheSurface_StillUnderReduce()
        {
            yield return Open();
            Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return CardTestInput.UntilSettled(Sheet);
            var h = HelpersWorldDemo.Highlight(Session);
            Assert.IsNotNull(h, "precondition: a place framed on the wall");
            yield return null;
            var wall = h.Body3D<WallHighlightView>();
            Assert.IsNotNull(wall, "the wall's highlight is the show frame's line mesh");
            Assert.AreEqual(1, Helpers.Of(HelpersWorldDemo.Owner).Count(), "one owner, one helper");
            var r = (MeshRenderer)h.Body.Seen;
            Assert.AreEqual(WorldStackRule.Order(WorldLayerId.Surface, 0f, (int)WallSurfaceStep.Highlight), r.sortingOrder, "seated flush on the wall's Surface, its highlight step");
            Assert.AreEqual(1, h.Body.Body.GetComponentsInChildren<MeshRenderer>(true).Length, "one mesh");
            Assert.AreEqual(ShowFrameRule.CornerLength(wall.SizePt.x, wall.SizePt.y), wall.CornerPt, 1e-3f, "the corners by the screen's rule, in points");
            bool ran = false;
            float end = Time.realtimeSinceStartup + ShowFrameRule.FlyS + ShowFrameRule.RunS + 0.3f;
            while (Time.realtimeSinceStartup < end) { ran |= wall.Phase.Running; yield return null; }
            Assert.IsTrue(ran, "the light ran on the wall too");
            Motion(ServicesSettings.MotionReduced);
            yield return null;
            yield return null;
            Assert.AreEqual((1f, false, 1f), (wall.Phase.Scale, wall.Phase.Running, wall.Phase.Breath), "Reduce motion: still corners on the wall");
        }


        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC15", "udc15_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Bar_Corners_Zoom_FourLooks_ThreeFormats(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (844, 390, "phoneland"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return null;
                    string tag = "_" + f.name + "_" + look;
                    _tour = GuideTourHost.Of(Session);
                    _tour.UseOutput(new ManualAudioOutput());
                    _tour.Voice.Secrets = () => new MemorySecretStore();
                    yield return Open();
                    Assert.IsTrue(Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), "For about 250 years the kings of Portugal lived by the river."));
                    yield return CardTestInput.UntilStill(Sheet);
                    yield return Seconds(1.2f);
                    yield return Print("7_bar" + tag);
                    yield return ShowDetail(new Rect(0.1f, 0.15f, 0.6f, 0.6f));
                    yield return Seconds(0.8f);
                    yield return Print("8_corners" + tag);
                    yield return ShowDetail(new Rect(0.46f, 0.4f, 0.08f, 0.14f));
                    yield return Seconds(1.6f);
                    yield return Print("9_zoom" + tag);
                    Card.ShowMark.Clear();
                    _tour.Voice.Stop();
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
