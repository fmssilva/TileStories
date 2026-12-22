// One place in the world: its state and its one panel (D8).
// One place in the world: its state (PlaceGroupRule decides what its children show) and its one panel (D8, moved from WallPanelView). Open puts a content beside the place: its open panel takes it in the same container, another place's panel closes (WP-48).
// Placing and Handling hold the wall inert (WorldLayer.Hold) until the place leaves them. Made by WorldLayer.Place, never by a client.
using System;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PlaceWorldGroup
    {
        private readonly WorldLayer _layer;
        private IDisposable _hold;

        public string PoiId { get; }
        public PlaceState State { get; private set; } = PlaceState.Rest;
        public PlaceView Show => PlaceGroupRule.Of(State);
        public WallPanelView Panel => _panel != null ? _panel : null;
        private WallPanelView _panel;

        public event Action<PlaceWorldGroup> Changed;

        internal PlaceWorldGroup(WorldLayer layer, string poiId) => (_layer, PoiId) = (layer, poiId);

        public void Enter(PlaceState state)
        {
            if (state == State) return;
            State = state;
            bool inert = PlaceGroupRule.Of(state).Inert;
            if (inert && _hold == null) _hold = _layer.Hold();
            else if (!inert && _hold != null) { _hold.Dispose(); _hold = null; }
            if (PlaceGroupRule.HoldsAPanel(state)) _layer.OthersRest(this);
            Changed?.Invoke(this);
        }

        public WallPanelView Open(string cls, Func<WorldCell> cell, IWallPanelContent content)
        {
            if (content == null || WorldClasses.Of(cls) == null) return null;
            if (Panel != null) _panel.Take(cls, cell, content);
            else _panel = WallPanelView.Spawn(_layer, PoiId, cls, cell, content);
            if (Panel != null) _layer.ClosePanelsBut(_panel);
            return Panel;
        }

        public void ClosePanel()
        {
            var p = Panel;
            _panel = null;
            if (p != null)
            {
                _layer.Leave(p);
                UnityEngine.Object.Destroy(p.gameObject);
            }
            if (PlaceGroupRule.HoldsAPanel(State)) Enter(PlaceState.Rest);
        }

        internal void Leave()
        {
            _hold?.Dispose();
            _hold = null;
        }
    }
}
