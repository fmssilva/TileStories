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
    // Every test assembly's SetUpFixture holds one for the whole run; a scene fixture starts each test on a fresh one. Dispose gives
    // the previous store and folder back.
    public sealed class IsolatedVisitorState : IDisposable
    {
        private readonly ICardStateStore _previous;
        private readonly string _previousRoot;

        // What the code under test stored while this one was current
        public MemoryCardStateStore Store { get; } = new();

        // The device's folder while this one is current (made only when something is written)
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "ts_visitor_" + Guid.NewGuid().ToString("N"));

        public IsolatedVisitorState()
        {
            _previous = DeviceStateStore.Current;
            _previousRoot = DeviceStateStore.Root;
            DeviceStateStore.Current = Store;
            DeviceStateStore.Root = Root;
        }

        public void Dispose()
        {
            if (ReferenceEquals(DeviceStateStore.Current, Store)) DeviceStateStore.Current = _previous;
            if (DeviceStateStore.Root == Root) DeviceStateStore.Root = _previousRoot;
            if (Directory.Exists(Root)) Directory.Delete(Root, true);
        }
    }
}
