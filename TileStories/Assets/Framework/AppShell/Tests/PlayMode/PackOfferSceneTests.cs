using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The visit pack's offer on the real scene, pressed for real.
    // The visit pack's offer on the REAL LivingRoomScene (the stand-in download, the network stand-in): shown once in the dock under the
    // search, through the slot; offline at that moment it waits behind the banner and shows once the network is back and the notice
    // cleared; a card open hides it and closing the card brings it back; Download (a real tap) starts the stand-in's download, Not now
    // (a real tap) ends it, each answer told to the slot once; every medium installed: never shown.
    [Category("AppShell")]
    public class PackOfferSceneTests : SearchSceneFixture
    {
        private static SystemNoticeDock Dock => AppNoticesHost.Current != null ? AppNoticesHost.Current.Dock : null;
        private static PackOfferView Offer => AppNoticesHost.Current.Offer;
        private static TsNotice Shown => Dock != null ? Dock.Of(PackOfferView.Id) as TsNotice : null;

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        [UnitySetUp]
        public IEnumerator Ready()
        {
            if (AppUnprompted.Host == null) AppUnprompted.Compose();
            AppUnprompted.Host.NewVisitor();
            yield return Frames();
            Assert.IsNotNull(Dock, "precondition: the dock");
            Assert.IsNull(Shown, "every medium installed: no offer");
        }

        [UnityTearDown]
        public IEnumerator Back()
        {
            if (Offer.Open) Offer.Answer(Dock, AppUnprompted.Host, false);
            AppPacksHost.StandIn(false);
            if (AppNetwork.Service != null) AppNetwork.Service.StandIn = null;
            SelectionEventBus.Clear();
            // - the offer is once a visit: the next fixture starts a visit of its own
            AppUnprompted.Host?.NewVisitor();
            yield return Frames();
        }

        private static IEnumerator StandIn()
        {
            AppPacksHost.StandIn(true);
            ((StandInPackSource)AppPacks.Service.Source).StepS = 1000;
            yield return Frames();
        }

        [UnityTest]
        public IEnumerator TheOffer_ShowsOnce_UnderTheSearch_Download_StartsTheDownload_TakenToldOnce()
        {
            yield return StandIn();
            var offer = Shown;
            Assert.IsNotNull(offer, "on Wi-Fi, the pack not on the phone: the offer");
            Assert.AreEqual((AppWords.Get("pack_offer_title"), string.Format(AppWords.Get("pack_offer_line"), "50.0 MB"), "toast", true, true),
                (offer.Words, offer.Sub, offer.Kind, offer.Stack, offer.Wide), "the toast, stacked and wide, its words through AppWords");
            Assert.IsTrue(AppPacks.Service.Offered, "marked offered");
            Assert.AreEqual(PackOfferView.Id, AppUnprompted.Host.Slot.Showing, "it holds the slot while drawn");
            var download = offer.Q<TsButton>("download");
            var notNow = offer.Q<TsButton>("not-now");
            Assert.AreEqual(("main", "text"), (download.Kind, notNow.Kind), "Download main, Not now text");
            Assert.GreaterOrEqual(download.worldBound.height, 44f, "a 44 pt target");
            yield return Capture("pack_offer");
            yield return CardTestInput.Tap(download.panel, download.worldBound.center);
            yield return Frames();
            Assert.IsNull(Shown, "answered: gone");
            Assert.AreEqual(PackState.Loading, AppPacks.Service.State, "Download: the stand-in downloads");
            Assert.IsTrue(AppUnprompted.Host.State.Done.Contains(PackOfferView.Id), "the slot was told");
            yield return Frames(10);
            Assert.IsNull(Shown, "once: never again");
        }

        [UnityTest]
        public IEnumerator NotNow_EndsIt_NothingDownloads()
        {
            yield return StandIn();
            var notNow = Shown.Q<TsButton>("not-now");
            yield return CardTestInput.Tap(notNow.panel, notNow.worldBound.center);
            yield return Frames();
            Assert.AreEqual(((TsNotice)null, PackState.None, false), (Shown, AppPacks.Service.State, Offer.Open), "Not now: gone, nothing downloads");
            Assert.AreEqual("", AppUnprompted.Host.Slot.Showing, "the slot freed");
        }

        [UnityTest]
        public IEnumerator Offline_ItWaitsBehindTheBanner_ShowsOnceTheNoticeClears()
        {
            var net = AppNetwork.Service;
            net.SlowWaitS = 1;
            net.StandIn = NetState.Offline;
            yield return Frames();
            yield return StandIn();
            Assert.IsNull(Shown, "offline: no offer (not on Wi-Fi, and the banner holds the dock)");
            net.StandIn = NetState.Wifi;
            yield return Frames();
            Assert.IsNull(Shown, "Back online shows: the offer still waits");
            yield return new WaitForSecondsRealtime(0.9f);
            yield return Frames();
            Assert.IsNotNull(Shown, "the notice cleared: the offer shows");
            CollectionAssert.AreEqual(new[] { PackOfferView.Id }, Dock.Ids);
        }

        [UnityTest]
        public IEnumerator ACardOpen_HidesIt_ClosingTheCard_BringsItBack()
        {
            yield return StandIn();
            Assert.IsNotNull(Shown, "precondition: the offer");
            SelectionEventBus.Select("painting");
            for (int i = 0; i < 120 && !AppNetworkHost.CardOpen(); i++) yield return null;
            yield return Frames();
            Assert.IsNull(Shown, "a card open: it steps away");
            Assert.IsTrue(Offer.Open, "not answered");
            SelectionEventBus.Clear();
            for (int i = 0; i < 120 && AppNetworkHost.CardOpen(); i++) yield return null;
            yield return Frames();
            Assert.IsNotNull(Shown, "the card closed: back with the wall");
        }
    }
}
