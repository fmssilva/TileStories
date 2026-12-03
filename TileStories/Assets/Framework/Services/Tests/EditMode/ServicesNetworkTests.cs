using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Part 5, the network, the offline forms, the outbox and the visit's clock (the Lab's services/network.js, offline.js,
    // feedback/feedback.js's outbox, world/route-plan.js visitClock; test15i [offline] [slow], test13c [clock])
    [Category("Services")]
    public class ServicesNetworkTests
    {
        private static NetFollow Seen(NetState n, NetNotice shown = NetNotice.None) => new NetFollow(n, shown);

        [Test]
        public void Network_LiveIsWifiOrMobile_SlowWaitsItsSeconds_UnitysReachability()
        {
            Assert.AreEqual("True True False False", string.Join(" ", new[] { NetState.Wifi, NetState.Mobile, NetState.Slow, NetState.Offline }.Select(n => NetworkRule.Live(n))));
            Assert.IsTrue(NetworkRule.OnWifi(NetState.Wifi) && !NetworkRule.OnWifi(NetState.Mobile));
            Assert.AreEqual((6000, 6000, 3000, 1000), (NetworkRule.SlowMs(6), NetworkRule.SlowMs(0), NetworkRule.SlowMs(3), NetworkRule.SlowMs(0.2)), "App > 1.5: 6 s by default, never under 1 s");
            Assert.AreEqual((NetState.Offline, NetState.Mobile, NetState.Wifi, NetState.Slow, NetState.Offline),
                (NetworkRule.FromReachability(0, false), NetworkRule.FromReachability(1, false), NetworkRule.FromReachability(2, false), NetworkRule.FromReachability(2, true), NetworkRule.FromReachability(0, true)));
        }

        [Test]
        public void Notice_OfflineShowsTheBanner_ItFoldsToTheMark_BackOnlineSendsWhatWaited()
        {
            var first = NetworkRule.Follow(new NetFollow(null, NetNotice.None), NetState.Wifi, false, false, 6);
            Assert.AreEqual((NetNotice.None, NetState.Wifi), (first.Follow.Shown, first.Follow.State.Value), "the first reading says nothing");
            Assert.IsFalse(NetworkRule.Follow(Seen(NetState.Wifi), NetState.Wifi, false, false, 6).Changed, "no change, nothing");
            Assert.AreEqual(NetNotice.None, NetworkRule.Follow(Seen(NetState.Wifi), NetState.Mobile, false, false, 6).Follow.Shown, "test15i: mobile data, no notice");
            var off = NetworkRule.Follow(Seen(NetState.Wifi), NetState.Offline, false, false, 6);
            Assert.AreEqual((NetNotice.Banner, 6000), (off.Follow.Shown, off.FoldAfterMs), "test15i [offline]: the banner, folded after the slow network's seconds");
            Assert.AreEqual(NetNotice.Mark, NetworkRule.Timeout(NetNotice.Banner));
            Assert.AreEqual(NetNotice.Mark, NetworkRule.Tap(NetNotice.Banner), "OK folds it to the mark");
            Assert.AreEqual(NetNotice.Banner, NetworkRule.Tap(NetNotice.Mark), "the mark opens it again");
            Assert.AreEqual(NetNotice.Mark, NetworkRule.Follow(Seen(NetState.Wifi), NetState.Offline, false, true, 6).Follow.Shown, "A mark only");
            var card = NetworkRule.Follow(Seen(NetState.Wifi), NetState.Offline, true, false, 6);
            Assert.AreEqual((true, NetNotice.Mark), (card.CardOffline, card.Follow.Shown), "a card open shows its own offline state");
            Assert.AreEqual(NetNotice.Banner, NetworkRule.Follow(Seen(NetState.Offline, NetNotice.Banner), NetState.Slow, false, false, 6).Follow.Shown, "offline to slow: what shows stays");
            Assert.AreEqual(NetNotice.Mark, NetworkRule.Follow(Seen(NetState.Offline), NetState.Slow, false, false, 6).Follow.Shown);
            var back = NetworkRule.Follow(Seen(NetState.Offline, NetNotice.Mark), NetState.Wifi, false, false, 6);
            Assert.AreEqual((NetNotice.Back, true, 3000), (back.Follow.Shown, back.SendWaiting, back.ClearAfterMs), "test15i: Back online, what waited is sent");
            Assert.AreEqual(NetNotice.None, NetworkRule.Timeout(NetNotice.Back));
            Assert.AreEqual(("net_slow_title", "state_offline_title", "net_mark_slow", "net_back"),
                (NetworkRule.TitleKey(NetNotice.Banner, NetState.Slow), NetworkRule.TitleKey(NetNotice.Banner, NetState.Offline), NetworkRule.TitleKey(NetNotice.Mark, NetState.Slow), NetworkRule.TitleKey(NetNotice.Back, NetState.Wifi)));
        }

        [Test]
        public void OfflineForms_TheLabsEightRecords_AFeatureAsksItsFormOnANetwork()
        {
            var reg = new OfflineFormRegistry();
            foreach (var f in LabDeviceStateFixture.OfflineForms) reg.Define(new OfflineForm(f.Id, f.Name, f.Owner, f.Screens, f.Mobile, f.Slow, f.Offline));
            Assert.AreEqual(8, reg.All.Count);
            Assert.AreEqual("Waits for Wi-Fi", OfflineRule.Form(reg, "pack", NetState.Offline));
            Assert.AreEqual("", OfflineRule.Form(reg, "ask", NetState.Wifi), "on Wi-Fi it works as usual");
            Assert.AreEqual("", OfflineRule.Form(reg, "ask", NetState.Mobile), "a network the record leaves out: as usual");
            Assert.AreEqual("", OfflineRule.Form(reg, "wall", NetState.Offline), "what is on the phone works the same");
            Assert.AreEqual("", OfflineRule.Form(reg, "nothing", NetState.Offline), "an unknown feature");
            StringAssert.StartsWith("Wait on the phone", OfflineRule.Form(reg, "send", NetState.Slow));
            Assert.AreEqual("ask links send tour voice wall", string.Join(" ", reg.On("card").Select(f => f.Id).OrderBy(x => x)), "the forms the card shows (net_forms)");
            reg.Define(new OfflineForm("ask", "Ask", "guide/ask.js", new[] { "ask" }, offline: "Later"));
            Assert.AreEqual(("Later", "ask"), (OfflineRule.Form(reg, "ask", NetState.Offline), reg.All.Last().Id), "a second record replaces the first, at the end");
        }

        [Test]
        public void Outbox_LiveSendsAtOnce_OfflineWaits_BackSendsOldestFirst_OnlyTheWaitingPersist()
        {
            var q = new List<OutboxEntry>();
            OutboxRule.Enqueue(q, "event", "Unity Analytics", "{a}", "10:00", true);
            OutboxRule.Enqueue(q, "event", "Unity Analytics", "{b}", "10:01", false);
            OutboxRule.Enqueue(q, "message", "Web3Forms", "{c}", "10:02", false);
            Assert.AreEqual("sent waiting waiting", string.Join(" ", q.Select(e => e.state)), "test15i [offline]: a metric sent offline waits");
            Assert.AreEqual("2 3", string.Join(" ", OutboxRule.Persisted(q).Select(e => e.n)), "kept across a restart: the waiting ones");
            var sent = OutboxRule.Back(q, "10:05");
            Assert.AreEqual(("{b} {c}", "10:05"), (string.Join(" ", sent.Select(e => e.body)), q[2].sent_at), "back online: oldest first");
            Assert.AreEqual("sent sent sent", string.Join(" ", q.Select(e => e.state)));
            Assert.IsEmpty(OutboxRule.Back(q, "10:06"), "nothing waited: Back online says nothing was sent");
            Assert.AreEqual(4, OutboxRule.Enqueue(q, "opinion", "sheet", "{d}", "10:07", true).n);
        }

        [Test]
        public void VisitClock_TheWelcomeStartsIt_ARouteKeepsIt_OrStartsItWhenNothingHas()
        {
            const long T = 1000000000000;
            Assert.AreEqual((T, T), (VisitClockRule.Start(0, "welcome", T), VisitClockRule.Start(T - 5000, "welcome", T)), "test13c [clock]: the welcome starts it, a new visit's welcome again");
            Assert.AreEqual((T - 60000, T), (VisitClockRule.Start(T - 60000, "route", T), VisitClockRule.Start(0, "route", T)), "a route keeps it; with none started it starts it");
            long t0 = VisitClockRule.Start(0, "welcome", T);
            Assert.AreEqual(8, (int)System.Math.Round(VisitClockRule.PastPlanS(t0, 14 * 60, T + 22 * 60000) / 60), "22 minutes after the welcome, a 14-minute plan is 8 minutes past");
            Assert.AreEqual((0.0, 90.0), (VisitClockRule.ElapsedS(0, T), VisitClockRule.ElapsedS(T, T + 90000)), "not started: 0");
            Assert.AreEqual((true, false), (VisitClockRule.AwayEndsVisit(30 * 60000), VisitClockRule.AwayEndsVisit(29 * 60000)), "guidance's gap: 30 minutes away ends the visit");
        }
    }
}
