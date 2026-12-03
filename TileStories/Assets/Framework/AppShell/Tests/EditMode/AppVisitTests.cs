using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The visit's clock on a fake clock: the launch's hand-over to the wall starts it, New visitor starts it again, 29 minutes away
    // keep it and 30 start a new visit; before the start it reads 0.
    [Category("AppShell")]
    public class AppVisitTests
    {
        private const long T = 1000000000000;
        private long _now;
        private MemoryCardStateStore _store;
        private ICardStateStore _before;
        private VisitClock _previous;

        [SetUp]
        public void SetUp()
        {
            _now = T;
            _previous = AppVisit.Clock;
            _before = DeviceStateStore.Current;
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            AppVisitHost.Compose();
            AppVisit.Clock = new VisitClock(() => _now);
            AppScreens.Boot();
        }

        [TearDown]
        public void TearDown()
        {
            DeviceStateStore.Current = _before;
            AppLaunchHost.ResetStaticState();
            AppScreens.ResetStaticState();
            ScreenRouter.ResetStaticState();
            VisitorReset.ResetStaticState();
            AppVisit.Clock = _previous;
        }

        [Test]
        public void TheHandOverToTheWall_StartsTheClock_NotBefore()
        {
            Assert.AreEqual((0L, 0.0), (AppVisit.Clock.T0, AppVisit.Clock.ElapsedS), "not started: 0");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.Hold();
            Assert.AreEqual(0L, AppVisit.Clock.T0, "the hold alone: Start still shows");
            AppLaunchHost.Ready();
            Assert.AreEqual(0L, AppVisit.Clock.T0, "the consent's page over the wall: the wall not shown yet");
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            Assert.AreEqual(0L, AppVisit.Clock.T0, "Skip lands on Azu's welcome: the pages still run");
            _now = T + 5000;
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "precondition: handed over");
            Assert.AreEqual(T + 5000, AppVisit.Clock.T0, "the wall's first showing starts the visit");
            _now = T + 65000;
            AppVisitHost.WallShows();
            Assert.AreEqual((T + 5000, 60.0), (AppVisit.Clock.T0, AppVisit.Clock.ElapsedS), "a later showing keeps it");
        }

        [Test]
        public void NewVisitor_StartsItAgain()
        {
            AppVisit.Clock.Welcome();
            _now = T + 600000;
            var slices = new SaveSliceRegistry();
            ServicesRegistrations.Register(slices);
            VisitorReset.NewVisitor(slices, _store, null);
            Assert.AreEqual((T + 600000, 0.0), (AppVisit.Clock.T0, AppVisit.Clock.ElapsedS), "New visitor: a new visit from now");
        }

        [Test]
        public void TwentyNineMinutesAway_KeepTheVisit_ThirtyStartANewOne()
        {
            AppVisit.Clock.Welcome();
            _now = T + 40 * 60000;
            AppVisitHost.Away(29 * 60000);
            Assert.AreEqual(T, AppVisit.Clock.T0, "29 minutes away: the same visit");
            AppVisitHost.Away(30 * 60000);
            Assert.AreEqual(T + 40 * 60000, AppVisit.Clock.T0, "30 minutes away: the next visit starts on the return");
            var unstarted = new VisitClock(() => _now);
            Assert.IsFalse(unstarted.Away(60 * 60000), "away before any visit starts none");
            Assert.AreEqual(0.0, unstarted.ElapsedS);
        }
    }
}
