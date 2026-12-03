using System;

namespace TileStories.Services
{
    // The app's one network state and its notice (the Lab's services/network.js netNow, netFollow, the banner's OK, the mark's tap).
    //   - The reading: the phone's reachability (Application.internetReachability as an int, handed in), Slow while the last live
    //     request ran past its timeout (Requested, reported by its owner: no probe, the app never calls a server to test the network).
    //   - The stand-in (the dev panel, the tests) overrides the reading, never the rule: NetworkRule.Follow runs on whatever State is.
    //   - The notice's memory (NetFollow) and its two timers, on the host's clock (Tick: unscaled milliseconds): the banner folds to
    //     the mark after the slow network's seconds, Back online clears after half of them.
    // Plain C#: AppShell's AppNetworkHost polls and ticks it; the author's two inputs (MarkOnly, SlowWaitS) come from app/policy.json.
    public sealed class NetworkService
    {
        private readonly Func<int> _reachability;
        private NetState? _standIn;
        private bool _slow;
        private NetFollow _follow = new NetFollow(null, NetNotice.None);
        private long _now, _foldAt, _clearAt;

        // A card open on the main screen (its own offline state then; the card's host hands it, false until then)
        public Func<bool> CardOpen = () => false;

        // App > 1.5 > Without a network: Tell the visitor = A mark only; A slow network waits (seconds)
        public bool MarkOnly;
        public double SlowWaitS = 6;

        // One per change of the state or of the notice
        public event Action Changed;

        // The network came back: what waited may go (the outbox)
        public event Action SendWaiting;

        // reachability: 0 not reachable, 1 mobile data, 2 Wi-Fi or cable (UnityEngine.NetworkReachability's values)
        public NetworkService(Func<int> reachability) => _reachability = reachability;

        public int Reachability => _reachability != null ? _reachability() : 0;

        // The phone's own reading (the stand-in aside)
        public NetState Phone => NetworkRule.FromReachability(Reachability, _slow);

        // The network every feature reads: the stand-in when one is set, else the phone's
        public NetState State => _standIn ?? Phone;

        // What the notice shows now
        public NetNotice Notice => _follow.Shown;

        // The last change happened with a card open: the card shows its own offline state (drawn with the card's states, M12)
        public bool CardOffline { get; private set; }

        // The last live request's time, in milliseconds (0 before any)
        public long LastRequestMs { get; private set; }

        // The stand-in (null = the phone's own); a change is followed at once
        public NetState? StandIn
        {
            get => _standIn;
            set
            {
                _standIn = value;
                Poll();
            }
        }

        // A live request ended (its owner reports it): past its timeout marks Slow until a request answers in time
        public void Requested(long ms, bool timedOut)
        {
            LastRequestMs = ms;
            _slow = timedOut;
            Poll();
        }

        // Read the network again and follow a change (the host: once a second and when the app comes back to the front)
        public void Poll()
        {
            var step = NetworkRule.Follow(_follow, State, CardOpen != null && CardOpen(), MarkOnly, SlowWaitS);
            if (!step.Changed) return;
            _follow = step.Follow;
            CardOffline = step.CardOffline;
            _foldAt = step.FoldAfterMs > 0 ? _now + step.FoldAfterMs : 0;
            _clearAt = step.ClearAfterMs > 0 ? _now + step.ClearAfterMs : 0;
            Changed?.Invoke();
            if (step.SendWaiting) SendWaiting?.Invoke();
        }

        // The host's clock (unscaled milliseconds): a timer that ran out folds the banner or clears Back online
        public void Tick(long nowMs)
        {
            _now = nowMs;
            if (_foldAt > 0 && nowMs >= _foldAt) Expire(ref _foldAt);
            if (_clearAt > 0 && nowMs >= _clearAt) Expire(ref _clearAt);
        }

        // The visitor's tap: OK on the banner folds it, the mark opens the banner again
        public void Tap() => Show(NetworkRule.Tap(Notice));

        private void Expire(ref long at)
        {
            at = 0;
            Show(NetworkRule.Timeout(Notice));
        }

        private void Show(NetNotice shown)
        {
            if (shown == Notice) return;
            _follow = new NetFollow(_follow.State, shown);
            Changed?.Invoke();
        }
    }

    // The app's network and outbox, composed at boot (AppShell's AppNetworkHost); read at each call, never cached (a test swaps them)
    public static class AppNetwork
    {
        public static NetworkService Service;
        public static OutboxStore Outbox;

        // Hand the app a network and an outbox: a return of the network sends what waited (the outbox current at that moment)
        public static void Use(NetworkService service, OutboxStore outbox)
        {
            Service = service;
            Outbox = outbox;
            if (service == null) return;
            service.SendWaiting -= SendTheOutbox;
            service.SendWaiting += SendTheOutbox;
        }

        // How many waiting entries the last return of the network sent (Back online's "and what was sent" line)
        public static int LastSent;

        private static void SendTheOutbox()
        {
            var sent = Outbox?.Back();
            LastSent = sent != null ? sent.Count : 0;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            Service = null;
            Outbox = null;
            LastSent = 0;
        }
    }
}
