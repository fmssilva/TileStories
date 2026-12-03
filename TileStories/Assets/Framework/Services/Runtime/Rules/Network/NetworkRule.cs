using System;

namespace TileStories.Services
{
    // The phone's network as every feature reads it (the Lab's LAB.phone.net: this computer's = Wi-Fi, mobile, slow, offline)
    public enum NetState
    {
        Wifi,
        Mobile,
        // a network that does not answer in time: not live
        Slow,
        Offline,
    }

    // What the network notice shows now (the Lab's ui.net.shown: "", banner, mark, back)
    public enum NetNotice
    {
        None,
        Banner,
        Mark,
        Back,
    }

    // The notice's memory across changes (the Lab's ui.net: the state last seen, null before the first reading, and what shows)
    public readonly struct NetFollow
    {
        public readonly NetState? State;
        public readonly NetNotice Shown;

        public NetFollow(NetState? state, NetNotice shown)
        {
            State = state;
            Shown = shown;
        }
    }

    // One change's outcome: the new memory, whether it changed, the card's own offline state shown instead of the notice, the outbox
    // sent (the network came back), and the timers: the banner folds to the mark after FoldAfterMs, Back online clears after ClearAfterMs
    public readonly struct NetStep
    {
        public readonly NetFollow Follow;
        public readonly bool Changed;
        public readonly bool CardOffline;
        public readonly bool SendWaiting;
        public readonly int FoldAfterMs;
        public readonly int ClearAfterMs;

        public NetStep(NetFollow follow, bool changed, bool cardOffline = false, bool sendWaiting = false, int foldAfterMs = 0, int clearAfterMs = 0)
        {
            Follow = follow;
            Changed = changed;
            CardOffline = cardOffline;
            SendWaiting = sendWaiting;
            FoldAfterMs = foldAfterMs;
            ClearAfterMs = clearAfterMs;
        }
    }

    // The network rule (the Lab's services/network.js: netLive, netWifi, netSlowMs, netFollow, the banner's OK and the mark's tap; M2,
    // the developer's answers of 2026-12-01: offline is in M2). What is on the phone works the same everywhere; what needs the network
    // takes its offline form (OfflineRule) and the visitor is told once: a banner under the search, folded to a small mark after the slow
    // network's seconds (App > 1.5 > Without a network > Tell the visitor: Banner, then a mark | A mark only); a card open at the time
    // shows its own offline state instead; back online: "Back online" in the mark's place, and what waited is sent (OutboxRule.Back).
    // Unity: NetworkService over Application.internetReachability and a request past its timeout (slow); the notice a view on the
    // system notices' dock (through the unprompted manager, README part 5 hand-off). Pure.
    public static class NetworkRule
    {
        // Wi-Fi or mobile data: a network that answers in time
        public static bool Live(NetState n) => n == NetState.Wifi || n == NetState.Mobile;

        public static bool OnWifi(NetState n) => n == NetState.Wifi;

        // How long a live request waits on a slow network before it takes its offline form (App > 1.5 > A slow network waits, 6 s;
        // the Lab reads 0 or nothing as 6, and never under 1 s)
        public static int SlowMs(double slowWaitS) => (int)(Math.Max(1, slowWaitS > 0 ? slowWaitS : 6) * 1000);

        // Unity's Application.internetReachability (0 NotReachable, 1 ReachableViaCarrierDataNetwork, 2 ReachableViaLocalAreaNetwork),
        // and slow: the last live request ran past its timeout
        public static NetState FromReachability(int reachability, bool slow)
        {
            if (reachability <= 0) return NetState.Offline;
            if (slow) return NetState.Slow;
            return reachability == 2 ? NetState.Wifi : NetState.Mobile;
        }

        // The network changed (or was read again): the Lab's netFollow. markOnly: Tell the visitor = A mark only; cardOpen: a card is
        // open on the main screen; slowWaitS: App > 1.5's seconds
        public static NetStep Follow(NetFollow st, NetState now, bool cardOpen, bool markOnly, double slowWaitS)
        {
            if (st.State.HasValue && st.State.Value == now) return new NetStep(st, false);
            if (!st.State.HasValue) return new NetStep(new NetFollow(now, st.Shown), true);
            bool live = Live(now), wasLive = Live(st.State.Value);
            int slow = SlowMs(slowWaitS);
            if (!live && wasLive)
            {
                if (cardOpen) return new NetStep(new NetFollow(now, NetNotice.Mark), true, cardOffline: true);
                var shown = markOnly ? NetNotice.Mark : NetNotice.Banner;
                return new NetStep(new NetFollow(now, shown), true, foldAfterMs: shown == NetNotice.Banner ? slow : 0);
            }
            if (!live) return new NetStep(new NetFollow(now, st.Shown == NetNotice.None ? NetNotice.Mark : st.Shown), true);
            if (!wasLive) return new NetStep(new NetFollow(now, NetNotice.Back), true, sendWaiting: true, clearAfterMs: slow / 2);
            return new NetStep(new NetFollow(now, st.Shown), true);
        }

        // A timer ran out: the banner folds to the mark, Back online clears; anything else stays
        public static NetNotice Timeout(NetNotice shown) =>
            shown == NetNotice.Banner ? NetNotice.Mark : shown == NetNotice.Back ? NetNotice.None : shown;

        // The visitor's tap: OK on the banner folds it to the mark, the mark opens the banner again
        public static NetNotice Tap(NetNotice shown) =>
            shown == NetNotice.Banner ? NetNotice.Mark : shown == NetNotice.Mark ? NetNotice.Banner : shown;

        // The notice's words (the Lab's netPaint: a slow network says so; Back online adds "what waited was sent" when there was any)
        public static string TitleKey(NetNotice shown, NetState now) =>
            shown == NetNotice.Banner ? (now == NetState.Slow ? "net_slow_title" : "state_offline_title")
            : shown == NetNotice.Mark ? (now == NetState.Slow ? "net_mark_slow" : "net_mark")
            : shown == NetNotice.Back ? "net_back" : "";
    }
}
