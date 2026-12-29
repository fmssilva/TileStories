// The show frame on LivingRoom: corners, entry run, wall mesh.
// U-DC15, DC-173: a part of a card picture gets corners 28 % of the shorter side, never a zoom (a detail d: shows on Media's item page, DC-245).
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
        private const string Painting = "painting", Picture = "block_19";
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
            Assert.IsTrue(Card.ShowBlock(Painting, Picture, CardShowMark.Mark.AreaOf(0, natural)), "the show runs");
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

        private Rect DetailPx(Rect area) => new(area.x * FrameSize.x, area.y * FrameSize.y, area.width * FrameSize.x, area.height * FrameSize.y);

        [UnityTest]
        public IEnumerator ABigDetail_GetsTheCornersOnly_EachCorner28PercentOfTheShorterSide()
        {
            yield return Open();
            var big = new Rect(0.1f, 0.15f, 0.6f, 0.6f);
            yield return ShowDetail(big);
            yield return Seconds(0.8f);
            var corners = Card.ShowMark.Frame;
            Assert.AreSame(Sheet.Stack.SlotOfBlock(Picture).Q(className: "card-image"), corners.parent, "on the block's picture");
            var d = DetailPx(big);
            var at = corners.Target.Value;
            Assert.AreEqual(d.center.x, at.center.x, 1f, "the corners on the detail");
            Assert.AreEqual(d.center.y, at.center.y, 1f);
            Assert.AreEqual(Mathf.Clamp(0.28f * Mathf.Min(at.width, at.height), 12f, 26f), corners.Corner, 1e-3f, "28 % of the shorter side, 12-26 pt");
            Assert.IsFalse(corners.CloseShown, "no close on the card");
            Assert.IsNull(Card.ShowMark.Bar, "a picture's part: no block bar");
        }

        private static void Motion(string pick) => AppProfileHost.Service?.Set(ProfileService.Motion, pick, ProfileService.SettingsSource);

        [UnityTest]
        public IEnumerator ANewFrame_FliesIn_RunsItsLightOnce_ThenOnlyTheCornersBreathe_NothingDimmed()
        {
            yield return Open();
            Assert.IsTrue(Card.ShowBlock(Painting, Picture, CardShowMark.Mark.AreaOf(0, new Rect(0.1f, 0.15f, 0.6f, 0.6f))), "the show runs");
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
        public IEnumerator Prints_Bar_Corners_FourLooks_ThreeFormats(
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
                    Card.ShowMark.Clear();
                    _tour.Voice.Stop();
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
