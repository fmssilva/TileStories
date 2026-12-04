using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The system notices for the app: the dock on the app's notices layer, the network's notice and the visit pack's offer in it.
    // On the boot's app object (as AppNetworkHost): once the screens' host exists it puts the dock on its notices layer (between the
    // overlays and the first pages), keeps it under the wall's search (looked for now and then: the wall's document comes with its
    // scene), hides it while a first page shows, draws the network's notice when it changed, the visit pack's offer when it is due and the main AR screen's hint (the no-camera mark, the wall out of view: MainHintView). The look's pick (TsNotice.AppLook)
    // redraws the notices at once. Every read goes through the app's statics at the call (a test swaps them).
    public sealed class AppNoticesHost : MonoBehaviour
    {
        public const string SearchBarName = "search-bar";
        private const int FindEvery = 15;

        private SystemNoticeDock _dock;
        private VisualElement _search;
        private readonly NetworkNoticeView _network = new NetworkNoticeView();
        private readonly PackOfferView _offer = new PackOfferView();
        private readonly MainHintView _hint = new MainHintView();

        // The dock now (null before the screens' host exists)
        public SystemNoticeDock Dock => _dock;

        // The network's view (its notice drawn now)
        public NetworkNoticeView Network => _network;

        // The visit pack's offer (shown once, through the slot)
        public PackOfferView Offer => _offer;

        // The main AR screen's hint: the quiet mark without the camera, the wall out of view
        public MainHintView Hint => _hint;

        // The host on the app's object (null in a scene without the boot)
        public static AppNoticesHost Current => FindFirstObjectByType<AppNoticesHost>();

        private void Update()
        {
            var screens = AppLaunchHost.Host;
            if (screens == null || screens.NoticesLayer == null || AppUnprompted.Host == null) return;
            if (_dock == null || _dock.parent != screens.NoticesLayer)
            {
                _dock = new SystemNoticeDock(AppUnprompted.Host.Registry);
                screens.NoticesLayer.Add(_dock);
                _network.Reset();
                _offer.Reset();
                _hint.Reset();
            }
            // - the first pages cover it: Start and the entry layer's pages (the consent, Hello, Choose, the camera's)
            bool firstPages = screens.EntryPage != null || (AppScreens.Router != null && AppScreens.Router.View == RouterRule.Start);
            _dock.style.display = firstPages ? DisplayStyle.None : DisplayStyle.Flex;
            if ((_search == null || _search.panel == null) && Time.frameCount % FindEvery == 0) _search = FindSearch();
            if (_search != null && _search.resolvedStyle.display != DisplayStyle.None) _dock.Under(_search.worldBound, screens.NoticesLayer);
            _network.Sync(_dock, AppNetwork.Service, AppUnprompted.Host);
            _offer.Sync(_dock, AppUnprompted.Host);
            var wall = AppLaunchHost.Wall;
            _hint.Sync(_dock, AppUnprompted.Host, wall != null ? TileStories.Wall.WallArSessionHost.Of(wall) : null);
        }

        // The wall's search bar on any document of the scene (null: none yet)
        private static VisualElement FindSearch()
        {
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var bar = doc.rootVisualElement?.Q<VisualElement>(SearchBarName);
                if (bar != null) return bar;
            }
            return null;
        }
    }
}
