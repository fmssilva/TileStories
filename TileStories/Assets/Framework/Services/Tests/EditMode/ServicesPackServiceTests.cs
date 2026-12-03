using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The visit pack's service over a memory store and a stand-in source.
    // The visit pack's service (PackService) over a memory store, a stand-in source stepped by hand, a planted network and free space:
    // the Wi-Fi rule waits and goes on, the network cut pauses it at its share and Wi-Fi resumes it from there, not enough space and Try
    // again, Done, Remove, New visitor keeps the slice, the offer's due, and the January build's installed source.
    [Category("Services")]
    public class ServicesPackServiceTests
    {
        private const long MB = 1024 * 1024;

        private sealed class Space : IFreeSpace
        {
            public long? Free;
            public long? FreeBytes => Free;
        }

        private MemoryCardStateStore _store;
        private StandInPackSource _source;
        private Space _space;
        private NetState _net;
        private PackService _pack;

        [SetUp]
        public void SetUp()
        {
            _store = new MemoryCardStateStore();
            _source = new StandInPackSource { Bytes = 50 * MB, StepS = 1000 };
            _space = new Space();
            _net = NetState.Wifi;
            _pack = new PackService(_source, () => _net, _space, () => _store);
        }

        // The network changes as the phone reads it: the next frame follows it
        private void Network(NetState n)
        {
            _net = n;
            _pack.Tick(0.016);
        }

        [Test]
        public void OnWifiOnly_MobileDataWaits_WifiLoads_OfflinePausesAt40_WifiGoesOnFrom40_ThenDone()
        {
            Network(NetState.Mobile);
            _pack.Ask();
            Assert.AreEqual((PackState.Waiting, false), (_pack.State, _source.Running), "On Wi-Fi only: mobile data waits for Wi-Fi");
            Network(NetState.Wifi);
            Assert.AreEqual((PackState.Loading, true), (_pack.State, _source.Running), "Wi-Fi: it loads");
            for (int i = 0; i < 4; i++) _source.Step();
            Assert.AreEqual(0.4, _pack.Got, 1e-9, "four steps: 40 %");
            Network(NetState.Offline);
            Assert.AreEqual((PackState.Paused, false), (_pack.State, _source.Running), "offline: paused, the source stopped");
            Assert.AreEqual(0.4, _pack.Got, 1e-9, "the share stays");
            Assert.AreEqual(("paused", "0.4"), (_store.TryGet(PackService.FullKey, out string f) ? f : "", _store.TryGet(PackService.GotKey, out string g) ? g : ""),
                "the slice holds it (ts.packs.full, ts.packs.got)");
            Network(NetState.Wifi);
            Assert.AreEqual(PackState.Loading, _pack.State, "Wi-Fi again: it goes on");
            _source.Step();
            Assert.AreEqual(0.5, _pack.Got, 1e-9, "from 40 %, never from 0");
            for (int i = 0; i < 5; i++) _source.Step();
            Assert.AreEqual((PackState.Done, 1.0), (_pack.State, _pack.Got), "all of it: on the phone");
        }

        [Test]
        public void OnAnyNetwork_MobileDataLoads_AndAMobileDropToSlowPauses()
        {
            _pack.AnyNetwork = true;
            Network(NetState.Mobile);
            _pack.Ask();
            Assert.AreEqual(PackState.Loading, _pack.State, "On any network: mobile data loads");
            _source.Step();
            Network(NetState.Slow);
            Assert.AreEqual(PackState.Paused, _pack.State, "a network that is not live pauses it");
        }

        [Test]
        public void NotEnoughSpace_ForWhatIsLeft_TryAgainWithRoomLoads()
        {
            _space.Free = 20 * MB;
            _pack.Ask();
            Assert.AreEqual((PackState.Storage, false), (_pack.State, _source.Running), "20 MB free for 50 MB: not enough space");
            Assert.AreEqual(50.0 * MB, _pack.NeedBytes);
            _space.Free = 30 * MB;
            _store.Set(PackService.GotKey, "0.5");
            _pack.Ask();
            Assert.AreEqual(PackState.Loading, _pack.State, "Try again: what is left (25 MB) fits in 30 MB");
            _pack.Remove();
            _space.Free = 10 * MB;
            _pack.Ask();
            Assert.AreEqual(PackState.Storage, _pack.State);
            _space.Free = null;
            _pack.Ask();
            Assert.AreEqual(PackState.Loading, _pack.State, "free space not known: plenty");
        }

        [Test]
        public void Remove_NoneAndTheShareBackTo0_NewVisitorKeepsTheSlice()
        {
            _pack.Ask();
            for (int i = 0; i < 10; i++) _source.Step();
            Assert.AreEqual(PackState.Done, _pack.State);
            _pack.MarkOffered();
            VisitorReset.NewVisitor(AppSaveSlices.Build(), _store, null);
            Assert.AreEqual((PackState.Done, 1.0, true), (_pack.State, _pack.Got, _pack.Offered), "New visitor keeps the packs slice: a download is never deleted");
            _pack.Remove();
            Assert.AreEqual((PackState.None, 0.0), (_pack.State, _pack.Got), "Remove: not on the phone, the share 0");
        }

        [Test]
        public void TheOffer_OnceOnWifiAfterTheConsent_NotOnThePhone_NeverWithNever()
        {
            Assert.IsTrue(_pack.OfferDue(false), "on Wi-Fi, after the consent, the pack not on the phone");
            Assert.IsFalse(_pack.OfferDue(true), "never over the consent");
            _net = NetState.Mobile;
            Assert.IsFalse(_pack.OfferDue(false), "on Wi-Fi only");
            _net = NetState.Wifi;
            _pack.OfferOn = false;
            Assert.IsFalse(_pack.OfferDue(false), "Offered before the visit: Never");
            _pack.OfferOn = true;
            _pack.MarkOffered();
            Assert.IsFalse(_pack.OfferDue(false), "once");
            _store.Set(PackService.OfferedKey, "false");
            _store.Set(PackService.FullKey, "done");
            Assert.IsFalse(_pack.OfferDue(false), "already on the phone");
        }

        [Test]
        public void EveryMediumInstalled_ReadsOnThePhone_NothingOffered_NothingToRemove()
        {
            var pack = new PackService(new InstalledPackSource(), () => NetState.Wifi, null, () => _store);
            Assert.AreEqual((true, PackState.Done, 1.0, 0L), (pack.Installed, pack.State, pack.Got, pack.FullBytes), "the January build: on your phone");
            Assert.IsFalse(pack.OfferDue(false), "never offered");
            pack.Remove();
            pack.Ask();
            Assert.AreEqual(PackState.Done, pack.State, "Remove and Download change nothing");
            Assert.IsFalse(_store.TryGet(PackService.FullKey, out _), "and write nothing");
        }

        [Test]
        public void TheSource_SwitchedToTheStandIn_ReadsTheSlice_SwitchedBack_OnThePhone()
        {
            var pack = new PackService(null, () => NetState.Wifi, null, () => _store);
            Assert.AreEqual(PackState.Done, pack.State, "no source: installed");
            pack.Source = _source;
            Assert.AreEqual((false, PackState.None), (pack.Installed, pack.State), "the stand-in: the slice's own state");
            pack.Ask();
            Assert.IsTrue(_source.Running);
            pack.Source = new InstalledPackSource();
            Assert.AreEqual((false, PackState.Done), (_source.Running, pack.State), "back to installed: the stand-in stopped, on the phone");
        }
    }
}
