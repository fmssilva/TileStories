using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The app's one network state (NetworkService) over a fake reading and a fake clock: the notice's banner, mark, Back online and
    // their timers, a card open, the visitor's tap, a slow request, the stand-in; never a wait.
    [Category("Services")]
    public class NetworkServiceTests
    {
        private int _reach;
        private NetworkService _net;
        private int _changes, _sends;

        [SetUp]
        public void SetUp()
        {
            _reach = 2;
            _changes = _sends = 0;
            _net = new NetworkService(() => _reach);
            _net.Changed += () => _changes++;
            _net.SendWaiting += () => _sends++;
            _net.Tick(0);
            _net.Poll();
        }

        private void At(long ms) => _net.Tick(ms);

        private void Read(int reach)
        {
            _reach = reach;
            _net.Poll();
        }

        [Test]
        public void TheFirstReading_ShowsNothing_AndAnUnchangedReadingSaysNothing()
        {
            Assert.AreEqual((NetState.Wifi, NetNotice.None), (_net.State, _net.Notice), "the first reading: no notice");
            int before = _changes;
            _net.Poll();
            Assert.AreEqual(before, _changes, "the same reading: no change raised");
        }

        [Test]
        public void Offline_ShowsTheBanner_ItFoldsToTheMarkAfterTheSlowWait_ThreeSecondsWithSlowWait3()
        {
            At(1000);
            Read(0);
            Assert.AreEqual((NetState.Offline, NetNotice.Banner), (_net.State, _net.Notice));
            At(6999);
            Assert.AreEqual(NetNotice.Banner, _net.Notice, "still the banner before 6 s");
            At(7000);
            Assert.AreEqual(NetNotice.Mark, _net.Notice, "folded to the mark after 6 s");

            Read(2);
            _net.SlowWaitS = 3;
            At(20000);
            Read(0);
            At(22999);
            Assert.AreEqual(NetNotice.Banner, _net.Notice);
            At(23000);
            Assert.AreEqual(NetNotice.Mark, _net.Notice, "A slow network waits 3 s: folded after 3 s");
        }

        [Test]
        public void AMarkOnly_ShowsTheMarkAtOnce_AndACardOpenShowsTheMark()
        {
            _net.MarkOnly = true;
            Read(0);
            Assert.AreEqual(NetNotice.Mark, _net.Notice, "Tell the visitor = A mark only");
            Read(2);
            _net.MarkOnly = false;
            _net.CardOpen = () => true;
            Read(0);
            Assert.AreEqual((NetNotice.Mark, true), (_net.Notice, _net.CardOffline), "a card open: the mark, the card its own state");
        }

        [Test]
        public void BackOnline_ShowsBack_ClearsAfterHalfTheWait_AndRaisesSendWaitingOnce()
        {
            Read(0);
            At(10000);
            int changes = _changes;
            Read(2);
            Assert.AreEqual((NetNotice.Back, 1), (_net.Notice, _sends), "Back online, what waited goes once");
            Assert.AreEqual(changes + 1, _changes, "one change raised");
            At(12999);
            Assert.AreEqual(NetNotice.Back, _net.Notice);
            At(13000);
            Assert.AreEqual(NetNotice.None, _net.Notice, "cleared after half of 6 s");
            Read(2);
            Assert.AreEqual(1, _sends, "no second send without a drop");
        }

        [Test]
        public void TheTap_OkFoldsTheBanner_TheMarkReopensIt()
        {
            Read(0);
            _net.Tap();
            Assert.AreEqual(NetNotice.Mark, _net.Notice, "OK folds it");
            _net.Tap();
            Assert.AreEqual(NetNotice.Banner, _net.Notice, "the mark opens it again");
        }

        [Test]
        public void ATimedOutRequest_GivesSlow_TheNextOnTimeRequestGivesTheReadingBack()
        {
            _net.Requested(9000, true);
            Assert.AreEqual((NetState.Slow, NetNotice.Banner), (_net.State, _net.Notice), "a request past its timeout: Slow, not live");
            _net.Requested(400, false);
            Assert.AreEqual((NetState.Wifi, 400L), (_net.State, _net.LastRequestMs), "a request answered in time: the reading");
            _reach = 1;
            Assert.AreEqual(NetState.Mobile, _net.Phone, "the phone's own reading: mobile data");
        }

        [Test]
        public void TheStandIn_OverridesTheReading_NeverTheRule_AndNullGivesThePhoneBack()
        {
            _net.StandIn = NetState.Offline;
            Assert.AreEqual((NetState.Offline, NetState.Wifi, NetNotice.Banner), (_net.State, _net.Phone, _net.Notice), "followed at once");
            _net.StandIn = NetState.Mobile;
            Assert.AreEqual(NetNotice.Back, _net.Notice, "mobile data is live: Back online");
            _net.StandIn = null;
            Assert.AreEqual(NetState.Wifi, _net.State, "the phone's own again");
        }
    }
}
