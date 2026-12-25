// The app's system notices: the dock and what shows in it.
// On the boot's object: the dock on the screens' notices layer under the wall's search, hidden while a first page shows; the network's notice, the pack's offer and a piece's reset undo
// in it; where to stand (StandingPillView) beside the visitor figure, same layer; the look's pick redraws them; the dock holding a notice is the wall's Notice row (the plan slides under it).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public sealed class AppNoticesHost : MonoBehaviour
    {
        public const string SearchBarName = "search-bar";
        private const int FindEvery = 15;

        private SystemNoticeDock _dock;
        private VisualElement _search;
        private readonly NetworkNoticeView _network = new NetworkNoticeView();
        private readonly PackOfferView _offer = new PackOfferView();
        private readonly StandingPillView _standing = new StandingPillView();
        private readonly PieceResetToastView _reset = new PieceResetToastView();
        private WorldLayer _rowed;
        private Action _unrow;

        public SystemNoticeDock Dock => _dock;

        public NetworkNoticeView Network => _network;

        public PackOfferView Offer => _offer;

        public StandingPillView Standing => _standing;

        public PieceResetToastView PieceReset => _reset;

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
                _standing.Reset();
                _reset.Reset();
            }
            bool firstPages = screens.EntryPage != null || (AppScreens.Router != null && AppScreens.Router.View == RouterRule.Start);
            _dock.style.display = firstPages ? DisplayStyle.None : DisplayStyle.Flex;
            if ((_search == null || _search.panel == null) && Time.frameCount % FindEvery == 0) _search = FindSearch();
            if (_search != null && _search.resolvedStyle.display != DisplayStyle.None) _dock.Under(_search.worldBound, screens.NoticesLayer);
            _network.Sync(_dock, AppNetwork.Service, AppUnprompted.Host);
            _offer.Sync(_dock, AppUnprompted.Host);
            _standing.Sync(screens.NoticesLayer, _dock, AppUnprompted.Host, !firstPages);
            _reset.Sync(_dock);
            Row();
        }

        private void Row()
        {
            var layer = AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer l) ? l : null;
            if (layer == _rowed) return;
            _unrow?.Invoke();
            _rowed = layer;
            _unrow = layer != null ? layer.Add(WorldRow.Notice, () => _dock != null && _dock.childCount > 0 && _dock.resolvedStyle.display != DisplayStyle.None ? ScreenFrame.RectOf(_dock) : null) : null;
        }

        private void OnDestroy() => _unrow?.Invoke();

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
