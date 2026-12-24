// Where to stand, on the real LivingRoom wall.
// AR, phone portrait (U-WC2-8c: the flat wall has no visitor position, WorldPlacingSceneTests proves none shows): a piece laid by WorldStatesDemo.Standing (the 1.2.8 ▶'s call), the visitor stood in; off the place (TurnAway) the person chevron pairs with the phone's on its side, in the free area, never covering it;
// one pill at a time through the slot, never over a sentence of the guide (another slot client waits too); wall.hints off hides chevron and pill, never Too close. Prints: standing_* (4 looks).
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
        public IEnumerator StepBack_ThePersonChevronAtThePiece_OnePill_TheGuideSpeaking_HoldsIt()
        {
            AppUnprompted.GuideSpeaking = () => true;
            yield return Stand(StandingHint.StepBack);
            var piece = Flow.Lead;
            Assert.IsNotNull(piece, "the newest piece leads");
            var walk = piece.View.Walk;
            Assert.AreEqual(EdgeSide.Bottom, walk.Side, "Step back: the person chevron at the foot");
            Assert.AreEqual(PlacingAidsView.WalkIcon, walk.Icon);
            Assert.Greater(walk.ChevronAlpha, 0f, "it shows");
            var bar = piece.View.Commands;
            if (bar.resolvedStyle.display == UnityEngine.UIElements.DisplayStyle.Flex)
                Assert.Greater(walk.ChevronAt.y, bar.layout.yMax, "below the piece's command bar, never under it");
            Assert.AreEqual(StandingHint.StepBack, Flow.Pill, "the rule wants its pill");
            Assert.IsNull(Dock.Of(WallRegistrations.StandId), "never over a sentence of the guide");
            Assert.AreEqual("", Pill.Showing);

            AppUnprompted.GuideSpeaking = () => false;
            yield return Until(() => Dock.Of(WallRegistrations.StandId) != null, 2f);
            var notice = Dock.Of(WallRegistrations.StandId) as TsNotice;
            Assert.IsNotNull(notice, "the guide quiet: the pill shows");
            Assert.AreEqual(AppWords.Get(StandingRule.MoveWord), notice.Words, "one phrase for every direction: Move this way");
            Assert.AreEqual(("toast", StandingPillView.Icon, true), (notice.Kind, notice.Icon, notice.Compact), "a compact toast with the person icon");
            Assert.AreEqual(WallRegistrations.StandId, AppUnprompted.Host.Slot.Showing, "it holds the one slot while drawn");
            CollectionAssert.AreEqual(new[] { WallRegistrations.StandId }, Dock.Ids, "one pill at a time");

            yield return new WaitForSecondsRealtime((float)StandingRule.PillHoldS + 0.3f);
            yield return Frames(3);
            Assert.IsNull(Dock.Of(WallRegistrations.StandId), "after 4 s only the chevron");
            Assert.AreEqual(EdgeSide.Bottom, walk.Side, "the chevron stays while the hint holds");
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
            Assert.IsNull(Dock.Of(WallRegistrations.StandId), "one at a time: the stand pill waits");
            Assert.AreEqual(EdgeSide.Top, Flow.Lead.View.Walk.Side, "the chevron shows anyway: Come closer at the top");
            AppNoticesHost.Current.Offer.Answer(Dock, AppUnprompted.Host, false);
            yield return Until(() => Dock.Of(WallRegistrations.StandId) != null, 2f);
            Assert.IsNotNull(Dock.Of(WallRegistrations.StandId), "the slot free: the pill");
        }

        [UnityTest]
        public IEnumerator HintsOff_HidesTheChevronAndThePill_TooCloseStillShows()
        {
            AppSettings.Service.Set(WallRegistrations.Hints, false);
            yield return Stand(StandingHint.Left);
            Assert.AreEqual(StandingHint.Ok, Flow.Shown, "wall.hints off: no hint shown");
            Assert.AreEqual(EdgeSide.None, Flow.Lead.View.Walk.Side, "no person chevron");
            yield return Frames(5);
            Assert.IsNull(Dock.Of(WallRegistrations.StandId), "no pill");

            yield return Stand(StandingHint.TooClose);
            Assert.AreEqual(StandingHint.TooClose, Flow.Shown, "Too close is safety: shown whatever the setting");
            Assert.AreEqual(EdgeSide.Bottom, Flow.Lead.View.Walk.Side);
            yield return Until(() => Dock.Of(WallRegistrations.TooCloseId) != null, 2f);
            var notice = Dock.Of(WallRegistrations.TooCloseId) as TsNotice;
            Assert.IsNotNull(notice, "its notice in the dock at once");
            Assert.AreEqual(("system", "warn"), (notice.Kind, notice.Status), "a system warning");
        }

        [UnityTest]
        public IEnumerator OffScreen_ThePersonChevronPairsWithThePhones_SameSide_NeverCovering()
        {
            yield return Stand(StandingHint.Left, off: true);
            var piece = Flow.Lead;
            var phone = piece.View.Edge;
            var walk = piece.View.Walk;
            Assert.AreNotEqual(EdgeSide.None, phone.Side, "precondition: the phone's chevron (spot off screen)");
            Assert.AreEqual(phone.Side, walk.Side, "the person chevron on the phone's side");
            Assert.IsTrue(walk.Paired, "paired with it");
            Assert.GreaterOrEqual(Vector2.Distance(walk.ChevronAt, phone.ChevronAt), walk.ChevronSize * 1.4f, "never covering the phone's plate");
            float d = walk.ChevronSize * 1.4f;
            Rect Box(Vector2 c) => new(c.x - d / 2f, c.y - d / 2f, d, d);
            bool Within(Rect r, Rect a) => r.xMin >= a.xMin - 0.5f && r.xMax <= a.xMax + 0.5f && r.yMin >= a.yMin - 0.5f && r.yMax <= a.yMax + 0.5f;
            Rect wc = Box(walk.ChevronAt), wi = Box(walk.IconAt);
            Assert.IsTrue(Within(wc, piece.Area) && Within(wi, piece.Area), "the person chevron and its disc inside the free area " + piece.Area + ": " + wc + " / " + wi);
            foreach (var o in WorldLayer.Of(Session).ScreenObstacles())
                Assert.IsFalse(wc.Overlaps(o) || wi.Overlaps(o), "the person chevron clear of " + o);
            Assert.IsFalse(wc.Overlaps(Box(phone.ChevronAt)) || wi.Overlaps(Box(phone.IconAt)), "never over the phone block");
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
                yield return Until(() => Dock.Of(WallRegistrations.StandId) != null, 2f);
                yield return Shot("standing_" + n + "_left_" + theme + "_" + mode);
                yield return Stand(StandingHint.StepBack, true);
                yield return Shot("standing_" + n + "_two_" + theme + "_" + mode);
            }
            yield return Stand(StandingHint.TooClose);
            yield return Shot("standing_too_close");
        }
    }
}
