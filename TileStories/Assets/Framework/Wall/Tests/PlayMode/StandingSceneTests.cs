// Where to stand, on the real LivingRoom wall.
// AR portrait, a piece laid by WorldStatesDemo.Standing (flat wall: none, WorldPlacingSceneTests); the 3D visitor figure points the hint's way on the floor at the free area's foot,
// beside the phone's run off the place too; one pill at a time through the slot beside the figure, never over the guide; wall.hints off hides figure and pill, never Too close (then without the figure). Prints: standing_*.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class StandingSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Round = "rounds/U-WC2-5";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private readonly List<GameObject> _hidden = new();

        private static SystemNoticeDock Dock => AppNoticesHost.Current != null ? AppNoticesHost.Current.Dock : null;
        private static StandingPillView Pill => AppNoticesHost.Current.Standing;
        private StandingFlow Flow => WorldLayer.Of(Session).Standing;
        private static TsNotice PillOf(string id) => Pill.Showing == id && Pill.Notice != null && Pill.Notice.panel != null ? Pill.Notice : null;

        [UnitySetUp]
        public IEnumerator Ready()
        {
            if (AppUnprompted.Host == null) AppUnprompted.Compose();
            AppUnprompted.Host.NewVisitor();
            yield return Frames(3);
            Assert.IsNotNull(Dock, "precondition: the dock");
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            AppUnprompted.GuideSpeaking = () => false;
            if (Session != null)
            {
                WorldLayer.Of(Session).OffWall.SessionStandIn = null;
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            AppSettings.Service.Set(WallRegistrations.Hints, "");
            var offer = AppNoticesHost.Current != null ? AppNoticesHost.Current.Offer : null;
            if (offer != null && offer.Open) offer.Answer(Dock, AppUnprompted.Host, false);
            AppPacksHost.StandIn(false);
            yield return Frames(3);
            AppUnprompted.ResetStaticState();
            AppUnprompted.Compose();
            AppUnprompted.Host?.NewVisitor();
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Until(System.Func<bool> ok, float seconds = 4f)
        {
            float t = Time.realtimeSinceStartup;
            while (!ok() && Time.realtimeSinceStartup - t < seconds) yield return null;
        }

        private IEnumerator Stand(StandingHint hint, bool two = false, bool off = false)
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            Assert.IsFalse(Camera.main.orthographic, "precondition: AR (the flat wall has no visitor position)");
            var laid = WorldStatesDemo.Standing(Session, hint, two);
            Assert.IsNotNull(laid, "laid through WorldStatesDemo.Standing");
            if (off)
            {
                yield return Until(() => laid[0].IsSnapped && !laid[0].Flying && !laid[0].Settling);
                Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "the Mock turns the phone off the place");
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Until(() => !laid[0].Flying, 2f);
            }
            yield return Until(() => Flow.Hint == hint, 5f);
            Assert.AreEqual(hint, Flow.Hint, "the visitor stood in for " + hint + " (back " + Flow.Back.ToString("0.00") + " m, best " + Flow.Best.Back.ToString("0.00") + " m)");
            yield return Frames(3);
        }

        private IEnumerator Shot(string name)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Round, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator StepBack_TheFigureAtTheFreeAreaFoot_OnePill_TheGuideSpeaking_HoldsIt()
        {
            AppUnprompted.GuideSpeaking = () => true;
            yield return Stand(StandingHint.StepBack);
            var piece = Flow.Lead;
            Assert.IsNotNull(piece, "the newest piece leads");
            var walk = piece.View.Figure;
            Assert.IsTrue(walk.Drawn, "Step back: the visitor figure shows");
            Assert.Greater(Vector3.Dot(walk.Way, -piece.Wall.forward), 0.99f, "its run points away from the wall, on the floor");
            Assert.Greater(walk.Lit.Max(), 0f, "the run is lit");
            Assert.AreEqual(StandingHint.StepBack, Flow.Pill, "the rule wants its pill");
            Assert.IsNull(PillOf(WallRegistrations.StandId), "never over a sentence of the guide");
            Assert.AreEqual("", Pill.Showing);

            AppUnprompted.GuideSpeaking = () => false;
            yield return Until(() => PillOf(WallRegistrations.StandId) != null, 2f);
            var notice = PillOf(WallRegistrations.StandId);
            Assert.IsNotNull(notice, "the guide quiet: the pill shows");
            Assert.AreEqual(AppWords.Get(StandingRule.MoveWord), notice.Words, "one phrase for every direction: Move this way");
            Assert.AreEqual(("toast", StandingPillView.Icon, true), (notice.Kind, notice.Icon, notice.Compact), "a compact toast with the person icon");
            Assert.AreEqual(WallRegistrations.StandId, AppUnprompted.Host.Slot.Showing, "it holds the one slot while drawn");
            CollectionAssert.DoesNotContain(Dock.Ids, WallRegistrations.StandId, "beside the figure, never in the system notices' row");

            yield return new WaitForSecondsRealtime((float)StandingRule.PillHoldS + 0.3f);
            yield return Frames(3);
            Assert.IsNull(PillOf(WallRegistrations.StandId), "after 4 s only the chevron");
            Assert.IsTrue(walk.Drawn, "the figure stays while the hint holds");
            Assert.AreEqual("", AppUnprompted.Host.Slot.Showing, "the slot freed");
        }

        [UnityTest]
        public IEnumerator AnotherSlotClient_WaitsWhileTheGuideSpeaks_ShowsOnceItStops()
        {
            AppUnprompted.GuideSpeaking = () => true;
            AppPacksHost.StandIn(true);
            ((StandInPackSource)AppPacks.Service.Source).StepS = 1000;
            yield return Frames(10);
            Assert.IsNull(Dock.Of(PackOfferView.Id), "the shared GuideSpeaking holds the pack offer back too");
            AppUnprompted.GuideSpeaking = () => false;
            yield return Until(() => Dock.Of(PackOfferView.Id) != null, 2f);
            Assert.IsNotNull(Dock.Of(PackOfferView.Id), "the guide quiet: the other client still shows");
        }

        [UnityTest]
        public IEnumerator TheSlotHeld_NoStandPill_ThenItShows()
        {
            AppPacksHost.StandIn(true);
            ((StandInPackSource)AppPacks.Service.Source).StepS = 1000;
            yield return Until(() => Dock.Of(PackOfferView.Id) != null, 2f);
            Assert.IsNotNull(Dock.Of(PackOfferView.Id), "precondition: another client holds the slot");
            yield return Stand(StandingHint.ComeCloser);
            Assert.AreEqual(StandingHint.ComeCloser, Flow.Pill);
            Assert.IsNull(PillOf(WallRegistrations.StandId), "one at a time: the stand pill waits");
            Assert.Greater(Vector3.Dot(Flow.Lead.View.Figure.Way, Flow.Lead.Wall.forward), 0.99f, "the figure shows anyway: Come closer, toward the wall");
            AppNoticesHost.Current.Offer.Answer(Dock, AppUnprompted.Host, false);
            yield return Until(() => PillOf(WallRegistrations.StandId) != null, 2f);
            Assert.IsNotNull(PillOf(WallRegistrations.StandId), "the slot free: the pill");
        }

        [UnityTest]
        public IEnumerator HintsOff_HidesTheFigureAndThePill_TooCloseStillShows()
        {
            AppSettings.Service.Set(WallRegistrations.Hints, false);
            yield return Stand(StandingHint.Left);
            Assert.AreEqual(StandingHint.Ok, Flow.Shown, "wall.hints off: no hint shown");
            Assert.IsFalse(Flow.Lead.View.Figure.Drawn, "no visitor figure");
            yield return Frames(5);
            Assert.IsNull(PillOf(WallRegistrations.StandId), "no pill");

            yield return Stand(StandingHint.TooClose);
            Assert.AreEqual(StandingHint.TooClose, Flow.Shown, "Too close is safety: shown whatever the setting");
            Assert.IsFalse(Flow.Lead.View.Figure.Drawn, "Too close with hints off: no figure");
            yield return Until(() => PillOf(WallRegistrations.TooCloseId) != null, 2f);
            var notice = PillOf(WallRegistrations.TooCloseId);
            Assert.IsNotNull(notice, "its notice at once, where the figure would stand");
            CollectionAssert.DoesNotContain(Dock.Ids, WallRegistrations.TooCloseId, "never in the system notices' row");
            Assert.AreEqual(("system", "warn"), (notice.Kind, notice.Status), "a system warning");
        }

        [UnityTest]
        public IEnumerator OffScreen_TheFigureStandsAtTheFreeAreaFoot_BesideThePhoneRun()
        {
            yield return Stand(StandingHint.Left, off: true);
            var piece = Flow.Lead;
            var phone = piece.View.Edge;
            var walk = piece.View.Figure;
            Assert.AreNotEqual(EdgeSide.None, phone.Side, "precondition: the phone's chevron (spot off screen)");
            Assert.IsTrue(walk.Drawn, "the figure shows beside it");
            Assert.Greater(Vector3.Dot(walk.Way, -piece.Wall.right), 0.99f, "its run points left, on the floor");
            var cam = Camera.main;
            var feet = ScreenFrame.Of(cam).ToPt(cam.WorldToScreenPoint(walk.Body.transform.position));
            Assert.IsTrue(piece.Area.Contains(feet), "its feet inside the free area " + piece.Area + ": " + feet);
            Assert.Greater(feet.y, piece.Area.center.y, "at the free area's foot");
            yield return Shot("standing_off_pair");
        }

        [UnityTest]
        public IEnumerator TheTrackingLost_NoHint()
        {
            yield return Stand(StandingHint.StepBack);
            WorldLayer.Of(Session).OffWall.SessionStandIn = () => ArSessionState.Lost;
            yield return Until(() => Flow.Hint == StandingHint.Ok, 1f);
            Assert.AreEqual(StandingHint.Ok, Flow.Hint, "the wall lost: no hint");
            WorldLayer.Of(Session).OffWall.SessionStandIn = null;
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_FourLooks_StepBack_ComeCloser_LeftWithPill_TwoPieces()
        {
            int n = 0;
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                n++;
                yield return Stand(StandingHint.StepBack);
                yield return Shot("standing_" + n + "_back_" + theme + "_" + mode);
                yield return Stand(StandingHint.ComeCloser);
                yield return Shot("standing_" + n + "_closer_" + theme + "_" + mode);
                yield return Stand(StandingHint.Left);
                yield return Until(() => PillOf(WallRegistrations.StandId) != null, 2f);
                yield return Shot("standing_" + n + "_left_" + theme + "_" + mode);
                yield return Stand(StandingHint.StepBack, true);
                yield return Shot("standing_" + n + "_two_" + theme + "_" + mode);
            }
            yield return Stand(StandingHint.TooClose);
            yield return Shot("standing_too_close");
        }
    }
}
