// One place in the world: state, one panel, laid pieces.
// Enter sets the state and Apply shows each child as PlaceGroupRule's PlaceView says (the one applier: identity, region, page, laid pieces, others). Open puts a content beside the place (WP-48);
// Lay lays a piece on the wall by the one aids sequence (WorldPiece, U-WC2-2). Placing and Handling hold the wall inert. Made by WorldLayer.Place, never by a client.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PlaceWorldGroup
    {
        private readonly WorldLayer _layer;
        private readonly List<WorldPiece> _pieces = new();
        private IDisposable _hold;
        private PlaceState _before = PlaceState.Rest;

        public string PoiId { get; }
        public PlaceState State { get; private set; } = PlaceState.Rest;
        public PlaceView Show => PlaceGroupRule.Of(State);
        public WallPanelView Panel => _panel != null ? _panel : null;
        private WallPanelView _panel;
        public IReadOnlyList<WorldPiece> Pieces => _pieces;
        public string SpotShown { get; private set; }

        public event Action<PlaceWorldGroup> Changed;

        internal PlaceWorldGroup(WorldLayer layer, string poiId) => (_layer, PoiId) = (layer, poiId);

        public void Enter(PlaceState state)
        {
            if (state == State) return;
            if (state == PlaceState.Placing) _before = State == PlaceState.Placing ? _before : State;
            State = state;
            bool inert = PlaceGroupRule.Of(state).Inert;
            if (inert && _hold == null) _hold = _layer.Hold();
            else if (!inert && _hold != null) { _hold.Dispose(); _hold = null; }
            if (PlaceGroupRule.HoldsAPanel(state)) _layer.OthersRest(this);
            Apply(PlaceGroupRule.Of(state));
            Changed?.Invoke(this);
        }

        public void Apply(PlaceView v)
        {
            var session = _layer.Session;
            if (session == null) return;
            var marker = Marker(PoiId);
            bool outline = v.Region == PlaceSeen.Outline && marker != null && !_pieces.Exists(p => p != null && !p.Floating);
            string address = WorldMediaRule.Address(PoiId);
            if (outline)
            {
                _layer.Chosen.Show(address, () => ChosenPlaceGuide.MarkerBox(marker, session.MarkerSpawnRoot));
                _layer.Chosen.Look = TsShowFrame.TargetLook;
                SpotShown = address;
            }
            else if (SpotShown != null)
            {
                if (_layer.Chosen.ShownId == SpotShown) _layer.Chosen.Clear();
                _layer.Chosen.Look = TsShowFrame.ShowLook;
                SpotShown = null;
            }
            if (_panel != null)
            {
                _panel.Docked = v.Page == PlaceSeen.Dock;
                _panel.SetHeld(v.Identity == PlaceSeen.Inert);
            }
            foreach (var p in _pieces)
            {
                if (p == null) continue;
                if (v.Laid == PlaceSeen.Float) p.Float();
                else p.Find();
            }
            bool othersGone = v.Others == PlaceSeen.Hidden || v.Others == PlaceSeen.Dimmed, ownGone = v.Identity == PlaceSeen.Hidden;
            if (!othersGone && !ownGone && !_faded) return;
            _faded = othersGone || ownGone;
            foreach (var m in session.SpawnedMarkers)
                if (m != null) m.SetGivenWay(m.PoiId == PoiId ? ownGone : othersGone, WallPanelView.GiveWayFadeS);
        }

        private bool _faded;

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

        public WorldPiece Lay(WorldItem item, PlacingAids aids, Rect? origin = null)
        {
            if (item == null || _layer.Session == null) return null;
            string spotId = WorldMediaRule.Spot(item.World);
            var size = item.SizeM;
            var piece = WorldPiece.Make(this, _layer, item, aids, Spot(spotId, size), origin);
            _pieces.Add(piece);
            if (WorldMediaRule.Aided(piece.Verb) && spotId != null) Enter(PlaceState.Placing);
            return piece;
        }

        public Func<Vector3[]> Spot(string placeId, Vector2 sizeM)
        {
            if (string.IsNullOrEmpty(placeId) || _layer.Session == null) return null;
            return () =>
            {
                var m = Marker(placeId);
                var root = _layer.Session.MarkerSpawnRoot;
                if (m == null || root == null) return null;
                Vector3 c = m.SymbolCentreWorld, r = root.right.normalized * (sizeM.x / 2f), u = root.up.normalized * (sizeM.y / 2f);
                c -= root.forward * Vector3.Dot(c - root.position, root.forward);
                return new[] { c - r + u, c + r + u, c + r - u, c - r - u };
            };
        }

        internal void Arrived(WorldPiece piece)
        {
            if (State == PlaceState.Placing && _pieces.TrueForAll(p => p == null || p.IsSnapped || p.Floating)) Enter(_before == PlaceState.Placing ? PlaceState.Rest : _before);
        }

        internal void Leave(WorldPiece piece)
        {
            _pieces.Remove(piece);
            if (State == PlaceState.Placing && _pieces.TrueForAll(p => p == null || p.IsSnapped || p.Floating)) Enter(_before == PlaceState.Placing ? PlaceState.Rest : _before);
        }

        internal void Tick()
        {
            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                if (_pieces[i] == null) { _pieces.RemoveAt(i); continue; }
                _pieces[i].Tick();
            }
        }

        private MarkerView Marker(string id)
        {
            var session = _layer.Session;
            if (session == null || string.IsNullOrEmpty(id)) return null;
            foreach (var m in session.SpawnedMarkers)
                if (m != null && m.PoiId == id) return m;
            return null;
        }

        internal void Leave()
        {
            foreach (var p in new List<WorldPiece>(_pieces))
                if (p != null) UnityEngine.Object.Destroy(p.gameObject);
            _pieces.Clear();
            _hold?.Dispose();
            _hold = null;
            State = PlaceState.Rest;
            _before = PlaceState.Rest;
        }
    }
}
