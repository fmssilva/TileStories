using UnityEngine;

namespace TileStories.Services
{
    // Where this device keeps what its visitor did and picked between launches, and the folder it keeps it in.
    // ONE store for the whole app: the slice file store the composition root builds (AppShell: at boot, at the Editor's load) from
    // every domain's save slices. Every reader asks HERE, so a test run hands everything a store of its own (each test assembly's
    // SetUpFixture, IsolatedVisitorState) and never reads or clears the developer's saved state.
    public static class DeviceStateStore
    {
        // The app's store (null until the composition root composed it)
        public static ICardStateStore App => _app;
        private static ICardStateStore _app;

        // The store every reader uses now (App unless a test run replaced it; null puts App back)
        public static ICardStateStore Current
        {
            get => _current ?? Uncomposed();
            set => _current = value ?? _app;
        }
        private static ICardStateStore _current;

        // The device's folder: the slice files and the session files live under it (persistentDataPath; a test run's temp folder)
        public static string Root
        {
            get => _root ?? Application.persistentDataPath;
            set => _root = value;
        }
        private static string _root;

        // Hand the app its store (the composition root); a reader that held the previous app store follows the new one
        public static void Compose(ICardStateStore app)
        {
            if (_current == null || ReferenceEquals(_current, _app)) _current = app;
            _app = app;
        }

        // A read before the composition: said once, and nothing is kept beyond this run
        private static ICardStateStore Uncomposed()
        {
            if (Application.isEditor || Debug.isDebugBuild)
                Debug.LogError("[Saves] the visitor's store was read before the app composed it (AppBoot): nothing is saved");
            return _current = new MemoryCardStateStore();
        }
    }
}
