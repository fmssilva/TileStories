using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Packs and the Wi-Fi rule (the Lab's services/packs.js; test15i [packs]): the kit's three Packs_* tests (its media source and move
    // tests join with M2a5's media records)
    [Category("Services")]
    public class ServicesPackTests
    {
        [Test]
        public void Packs_TheWifiRule_OnMobileDataItWaits_WifiAgainLoadsIt_Remove()
        {
            var policy = new PacksPolicy();
            bool any = policy.wifi == "any";
            Assert.AreEqual((60f, 250f, "wifi", "wifi", "wifi"), (policy.essential, policy.full, policy.wifi, policy.stream, policy.offer), "the Lab's D.app.packs");
            Assert.IsFalse(PackRule.MayLoad(any, NetState.Mobile), "On Wi-Fi only: not on mobile data");
            Assert.IsTrue(PackRule.MayLoad(true, NetState.Mobile), "On any network");
            Assert.IsFalse(PackRule.MayLoad(true, NetState.Slow), "never on a network that is not live");
            var s = PackRule.Ask(PackState.None, PackRule.MayLoad(any, NetState.Mobile));
            Assert.AreEqual(PackState.Waiting, s, "test15i [packs]: on mobile data Download waits for Wi-Fi");
            s = PackRule.NetChanged(s, PackRule.MayLoad(any, NetState.Wifi));
            Assert.AreEqual(PackState.Loading, s, "Wi-Fi again: it loads");
            Assert.AreEqual(PackState.Paused, PackRule.NetChanged(s, false), "the network lost while loading: it pauses at its share (L2e)");
            Assert.AreEqual(PackState.Done, PackRule.Finished(s, true));
            Assert.AreEqual(PackState.Paused, PackRule.Finished(s, false));
            Assert.AreEqual(PackState.Done, PackRule.Ask(PackState.Done, false), "on the phone stays");
            Assert.AreEqual(PackState.None, PackRule.Remove(PackState.Done));
            Assert.AreEqual(PackState.None, PackRule.NetChanged(PackState.None, true), "nothing asked: nothing starts");
            Assert.AreEqual("pack_get pack_waiting pack_loading pack_done pack_paused pack_storage",
                string.Join(" ", new[] { PackState.None, PackState.Waiting, PackState.Loading, PackState.Done, PackState.Paused, PackState.Storage }.Select(PackRule.StateWord)));
            foreach (var st in new[] { PackState.None, PackState.Waiting, PackState.Loading, PackState.Done, PackState.Paused, PackState.Storage })
                Assert.AreEqual(st, PackRule.Parse(PackRule.Name(st)));
            Assert.IsFalse(PackRule.ShowcasePlays(false, NetState.Mobile), "Showcase on mobile data: its still");
        }

        [Test]
        public void Packs_PausedAtItsShare_NotEnoughSpace_AsTheLabsPackLoadAndItsJoiner()
        {
            foreach (var c in LabPacksFixture.Load)
            {
                var s = PackRule.Parse(c.Full);
                long? free = c.FreeMb < 0 ? (long?)null : (long)(c.FreeMb * 1024 * 1024);
                string at = c.Full + " got " + c.Got + " free " + c.FreeMb + " may " + c.MayLoad;
                Assert.AreEqual(c.Load, PackRule.Name(PackRule.Ask(s, c.MayLoad, c.Got, free, LabPacksFixture.FullBytes)), "packLoad: " + at);
                Assert.AreEqual(c.NetChanged == "asked" ? c.Load : c.NetChanged, PackRule.Name(PackRule.NetChanged(s, c.MayLoad, c.Got, free, LabPacksFixture.FullBytes)), "net.changed: " + at);
            }
            Assert.AreEqual(PackState.Paused, PackRule.Progress(PackState.Loading, 0.4, false), "the network cut it: paused at 40 %");
            Assert.AreEqual(PackState.Done, PackRule.Progress(PackState.Loading, 1, true));
            Assert.AreEqual(PackState.Loading, PackRule.Progress(PackState.Loading, 0.6, true));
            Assert.AreEqual(PackState.Storage, PackRule.Progress(PackState.Storage, 1, true), "only a running download moves");
            Assert.AreEqual((40, 180.0 * 1024 * 1024), (PackRule.Percent(0.4), PackRule.NeedBytes(300L * 1024 * 1024, 0.4)), "pack_paused's percent; pack_storage's need");
            Assert.AreEqual("pack_get_btn pack_remove pack_retry  ", string.Join(" ", new[] { PackState.None, PackState.Done, PackState.Storage, PackState.Paused, PackState.Loading }.Select(PackRule.ButtonWord)),
                "Settings' button: Download, Remove, Try again, none while it pauses or loads");
            Assert.AreEqual(0, new PacksSlice().got);
        }

        [Test]
        public void Packs_TheOfferOnceOnWifiAfterTheConsent_ABudgetUnderThePackWarns()
        {
            Assert.IsTrue(PackRule.OfferDue(true, false, PackState.None, NetState.Wifi, false));
            Assert.IsFalse(PackRule.OfferDue(true, true, PackState.None, NetState.Wifi, false), "once (Not now: never again)");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.None, NetState.Wifi, true), "never over the consent");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.None, NetState.Mobile, false), "on Wi-Fi only");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.Done, NetState.Wifi, false), "already on the phone");
            Assert.IsFalse(PackRule.OfferDue(false, false, PackState.None, NetState.Wifi, false), "Never");
            const long MB = 1024 * 1024;
            var over = PackRule.Over(40 * MB, 120 * MB, 60, 50);
            Assert.AreEqual("full", over.Single().Tier, "test15i [packs]: a budget under the pack's size warns on 5.5");
            Assert.AreEqual((120 * MB, 50 * MB), (over[0].Size, over[0].Budget));
            Assert.IsEmpty(PackRule.Over(40 * MB, 120 * MB, 0, 250), "a budget of 0 is none");
        }
    }
}
