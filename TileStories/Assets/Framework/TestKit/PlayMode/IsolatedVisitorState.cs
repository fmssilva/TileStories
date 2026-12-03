using System;
using System.IO;
using TileStories.Services;

namespace TileStories.Tests
{
    // PUBLIC test helper: while it lives, everything the app keeps for its visitor goes to a store and a folder of its own.
    //   - The visitor's state (the card's answers, votes, language, light / dark, the search's recent queries and last view, the
    //     consent, the study's switches: DeviceStateStore.Current) is a store in memory, never the device's slice files.
    //   - The device's folder (DeviceStateStore.Root: the slice files and the study's session files) is a temp folder, deleted with
    //     this helper: a run neither reads what the developer saved by playing by hand nor leaves a file in persistentDataPath.
    //   - The app's network (AppNetwork.Service) reads a fixed Wi-Fi, never this machine's network, and the outbox (AppNetwork.Outbox)
    //     keeps its file under that folder.
    // Every test assembly's SetUpFixture holds one for the whole run; a scene fixture starts each test on a fresh one. Dispose gives
    // the previous store, folder, network and outbox back.
    public sealed class IsolatedVisitorState : IDisposable
    {
        private readonly ICardStateStore _previous;
        private readonly string _previousRoot;
        private readonly NetworkService _previousNetwork;
        private readonly OutboxStore _previousOutbox;

        // What the code under test stored while this one was current
        public MemoryCardStateStore Store { get; } = new();

        // The device's folder while this one is current (made only when something is written)
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "ts_visitor_" + Guid.NewGuid().ToString("N"));

        // The phone's reachability this one hands the network (2: Wi-Fi; a test sets 0 for offline, 1 for mobile data)
        public int Reachability = 2;

        // The network and the outbox while this one is current
        public NetworkService Network { get; }
        public OutboxStore Outbox { get; }

        public IsolatedVisitorState()
        {
            _previous = DeviceStateStore.Current;
            _previousRoot = DeviceStateStore.Root;
            _previousNetwork = AppNetwork.Service;
            _previousOutbox = AppNetwork.Outbox;
            DeviceStateStore.Current = Store;
            DeviceStateStore.Root = Root;
            Network = new NetworkService(() => Reachability) { CardOpen = _previousNetwork != null ? _previousNetwork.CardOpen : () => false };
            if (_previousNetwork != null)
            {
                Network.MarkOnly = _previousNetwork.MarkOnly;
                Network.SlowWaitS = _previousNetwork.SlowWaitS;
            }
            Outbox = new OutboxStore(() => Root, () => Network.State);
            AppNetwork.Use(Network, Outbox);
            // - the first reading, as the app's boot takes it
            Network.Poll();
        }

        public void Dispose()
        {
            if (ReferenceEquals(DeviceStateStore.Current, Store)) DeviceStateStore.Current = _previous;
            if (DeviceStateStore.Root == Root) DeviceStateStore.Root = _previousRoot;
            if (ReferenceEquals(AppNetwork.Service, Network)) AppNetwork.Use(_previousNetwork, _previousOutbox);
            if (Directory.Exists(Root)) Directory.Delete(Root, true);
        }
    }
}
