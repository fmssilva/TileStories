// One place in the world: state, one panel, laid pieces.
// Enter sets the state and Apply shows each child as PlaceGroupRule's PlaceView says (the one applier: identity, region, page, laid pieces, others; the panel docks when its page says so or when it is Crowded by laid pieces). Open(PanelAsk), the one door, puts a content beside the place (WP-48);
// Lay lays a piece by the one aids sequence (WorldPiece); Print lays the pictures a dock's text scrolls past (WorldPrintRule along y, or x Across; a Held slot prints at once and stays; a slot waits while its piece still returns; printed again, an item keeps its piece and a dropped one flies back, no return for RelistHoldS after a re-list while the page lays out; a second Fit on a taken spot floats near it, U-MD11); ReturnAll and StopPrint act per owner (ReturnAll(owner) unpins what that owner pinned in place; ReturnAll() spares pinned pieces (an open item page's item stays and its place stays Inside when its panel closes, U-MD10) and a page's printed ones (Paged: that page's ‹ leaves them, U-MD11); a Pinned item already in the world is pinned in place, never laid again (U-WC2-SELECT-1); Close (a piece's ✕) sends one piece to its slot or dock. Placing and Handling hold the wall inert. Made by WorldLayer.Place, never by a client. A Snap spot is its item's 3 points, else its place's outline box (WorldMatchRule, U-WC2-6), else centred on the place's undisplaced symbol at the item's size (a tab or a displacement never drags its piece). U-CL-GUIDE-WORLD: Spot() = the place's chosen frame (FrameOf its marker); AzuRole from its state (PlaceGroupRule.AzuOf), AzuSpot/AzuPiece what the Azu looks at or stands beside.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PrintSlot
    {
        public WorldItem Item;
        public Func<Rect?> Slot;
        public bool Printed { get; internal set; }
        public WorldPiece Piece { get; internal set; }
        public bool Held;
        public bool Across;
        public bool Paged;
        public Action<WorldPiece> Opens;
        internal Func<float?> Top;
        internal PlacingAids Aids;
    }

    public sealed class PlaceWorldGroup
    {
        private readonly WorldLayer _layer;
        private readonly List<WorldPiece> _pieces = new();
        private readonly List<PrintSlot> _print = new();
        private IDisposable _hold;
        private PlaceState _before = PlaceState.Rest;

        public string PoiId { get; }
        public PlaceState State { get; private set; } = PlaceState.Rest;
        public PlaceView Show => PlaceGroupRule.Of(State);
        public WallPanelView Panel => _panel != null ? _panel : null;
        private WallPanelView _panel;
        public IReadOnlyList<WorldPiece> Pieces => _pieces;
        public string SpotShown { get; private set; }
        public AzuRole AzuRole { get; private set; } = AzuRole.Home;

        public static float Room => KitTheme.Number("--ts-cmp-place-room");
        public static float MarkerRing => KitTheme.Number("--ts-cmp-place-marker-ring");
        public static float DiscShare => KitTheme.Number("--ts-cmp-place-disc-share");

        public static Vector3[] FrameOf(MarkerView m)
        {
            if (m == null) return null;
            var face = m.Face;
            return WorldShowFrameRule.Square(m.SymbolCentreWorld, face.right, face.up, m.SymbolDiameterWorld * DiscShare * MarkerRing * Room);
        }

        public Func<Vector3[]> Spot() => () => Marker(PoiId) is MarkerView m && m.gameObject.activeInHierarchy ? FrameOf(m) : null;

        public Vector3[] AzuSpot()
        {
            foreach (var p in _pieces)
                if (p != null && !p.Returning && p.Spot is Vector3[] spot) return spot;
            return Spot()();
        }

        public Rect? AzuPiece()
        {
            WorldPiece pick = null;
            foreach (var p in _pieces)
                if (p != null && !p.Returning && !p.Gone && p.SeenRect.width > 0 && (pick == null || p == _layer.Active)) pick = p;
            return pick != null ? pick.SeenRect : null;
        }

        public event Action<PlaceWorldGroup> Changed;
        public event Action<WorldPiece> Laid;

        internal PlaceWorldGroup(WorldLayer layer, string poiId) => (_layer, PoiId) = (layer, poiId);

        public void Enter(PlaceState state)
        {
            if (state != PlaceState.Lost && _layer.OffWall.Holds(this, state, out var was))
            {
                if (state == PlaceState.Placing && was != PlaceState.Placing) _before = was;
                if (State == PlaceState.Lost)
                {
                    Apply(Show);
                    return;
                }
                state = PlaceState.Lost;
            }
            if (state == State) return;
            if (state == PlaceState.Placing) _before = State == PlaceState.Placing || State == PlaceState.Lost ? _before : State;
            State = state;
            AzuRole = PlaceGroupRule.AzuOf(PlaceGroupRule.Of(state).Azu, AzuRole);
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
                _layer.Chosen.Show(address, Spot());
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
                _page = v.Page;
                Redock(_panel);
                _panel.SetHeld(v.Identity == PlaceSeen.Inert);
                _panel.Freeze(v.Page == PlaceSeen.Frozen);
            }
            foreach (var p in _pieces)
            {
                if (p == null) continue;
                if (v.Laid != PlaceSeen.Frozen) p.Find();
                else if (p == _layer.Active) p.Freeze();
                else p.Fade(true);
            }
            bool othersGone = v.Others == PlaceSeen.Hidden || v.Others == PlaceSeen.Dimmed, ownGone = v.Identity == PlaceSeen.Hidden;
            if (!othersGone && !ownGone && !_faded) return;
            _faded = othersGone || ownGone;
            foreach (var m in session.SpawnedMarkers)
                if (m != null) m.SetGivenWay(m.PoiId == PoiId ? ownGone : othersGone, WallPanelView.GiveWayFadeS);
        }

        private bool _faded;
        private PlaceSeen _page;

        private void Redock(WallPanelView panel)
        {
            if (panel == _panel && panel != null) panel.Docked = _page == PlaceSeen.Dock || panel.Crowded;
        }

        private WallPanelView Hold(string cls, Func<WorldCell> cell, IWallPanelContent content)
        {
            if (content == null || WorldClasses.Of(cls) == null) return null;
            if (Asked != null && Asked.Ask.Content != content) Asked.Close(false);
            if (Panel != null) _panel.Take(cls, cell, content);
            else
            {
                _panel = WallPanelView.Spawn(_layer, PoiId, cls, cell, content);
                if (_panel != null) _panel.CrowdedChanged += Redock;
            }
            if (Panel != null) _layer.ClosePanelsBut(_panel);
            return Panel;
        }

        public IWorldPanel Open(PanelAsk ask)
        {
            if (ask?.Content == null) return null;
            var before = Asked;
            if (before != null && before.IsOpen && Panel != null && Panel.Content == before.Ask.Content)
            {
                Asked = null;
                before.HandOver(ask.ChoosesMarker && before.Ask.ChoosesMarker);
            }
            else if (before != null && before.IsOpen) before.Close(false);
            var panel = Hold(ask.Class, ask.Cell, ask.Content);
            if (panel == null) return null;
            if (State == PlaceState.Rest || State == PlaceState.OnTap || before != null && before.Ask.State == State) Enter(ask.State);
            Asked = new WorldPanel(_layer, this, panel, ask);
            return Asked;
        }

        public WorldPanel Asked { get; private set; }

        internal void ClosePanel(WorldPanel asked)
        {
            if (Asked == asked) Asked = null;
            if (Panel != null && Panel.Content == asked.Ask.Content) ClosePanel();
        }

        public void ClosePanel()
        {
            var p = Panel;
            _panel = null;
            if (Asked != null && Asked.Panel == p) { var a = Asked; Asked = null; a.Close(false); }
            if (p != null)
            {
                _layer.Leave(p);
                UnityEngine.Object.Destroy(p.gameObject);
            }
            if (PlaceGroupRule.HoldsAPanel(State) && !HoldsAPage) Enter(PlaceState.Rest);
        }

        internal void HoldPage(bool on)
        {
            PlaceState from = on ? PlaceState.Rest : PlaceState.Inside, to = on ? PlaceState.Inside : PlaceState.Rest;
            if (State == PlaceState.Placing) { if (_before == from || (on && _before == PlaceState.OnTap)) _before = to; }
            else if (State == from || (on && State == PlaceState.OnTap)) Enter(to);
        }

        private bool HoldsAPage
        {
            get
            {
                foreach (var p in _pieces) if (p != null && p.HoldsBar && !p.Returning) return true;
                return false;
            }
        }

        public IReadOnlyList<PrintSlot> Printing => _print;

        public void Print(IEnumerable<PrintSlot> slots, Func<float?> dockTop, PlacingAids aids)
        {
            var add = new List<PrintSlot>(slots ?? Array.Empty<PrintSlot>());
            var owners = new HashSet<string>();
            foreach (var x in add) owners.Add(x.Item?.Owner ?? "");
            var was = _print.FindAll(y => owners.Contains(y.Item?.Owner ?? ""));
            _print.RemoveAll(y => owners.Contains(y.Item?.Owner ?? ""));
            foreach (var x in add)
            {
                (x.Top, x.Aids) = (dockTop, aids);
                var old = was.Find(y => y.Piece != null && y.Item?.Id == x.Item?.Id);
                if (old == null) continue;
                was.Remove(old);
                (x.Printed, x.Piece) = (old.Printed, old.Piece);
                if (x.Piece != null) x.Piece.Opens = x.Opens;
            }
            foreach (var y in was)
                if (y.Piece != null && !y.Piece.Returning && !y.Piece.Pinned) y.Piece.Return(y.Piece.Origin);
            _print.AddRange(add);
            _relistAt = Time.unscaledTime;
        }

        public const float RelistHoldS = 0.4f;
        private float _relistAt = float.NegativeInfinity;

        public void StopPrint(string owner = null)
        {
            if (owner == null) _print.Clear();
            else _print.RemoveAll(x => x.Item?.Owner == owner);
        }

        public bool ReturnAll(string owner = null)
        {
            bool any = false;
            foreach (var p in new List<WorldPiece>(_pieces))
                if (p != null && !p.Returning && (owner == null ? !p.Pinned && !Paged(p) : p.Item.Owner == owner))
                {
                    p.Return(SlotOf(p) ?? p.Origin);
                    any = true;
                }
                else if (p != null && owner != null && p.PinnedBy == owner) p.Unpin();
            if (owner != null) StopPrint(owner);
            return any;
        }

        internal bool Printed(WorldPiece p) => _print.Exists(x => x.Piece == p);

        private bool Paged(WorldPiece p) => _print.Exists(x => x.Piece == p && x.Paged);

        internal void Close(WorldPiece p) => p.Return(SlotOf(p) ?? p.Origin);

        private Rect? SlotOf(WorldPiece p)
        {
            foreach (var x in _print)
                if (x.Piece == p) return x.Slot?.Invoke();
            return null;
        }

        private void PrintTick()
        {
            bool settling = Time.unscaledTime - _relistAt < RelistHoldS;
            foreach (var x in new List<PrintSlot>(_print))
            {
                float? top = x.Top?.Invoke();
                var r = x.Slot?.Invoke();
                if (!top.HasValue || !r.HasValue || x.Item == null) continue;
                var act = x.Held ? x.Printed ? PrintAct.Keep : PrintAct.Lay
                    : x.Across ? WorldPrintRule.Act(r.Value.xMin, r.Value.xMax, top.Value, x.Printed) : WorldPrintRule.Act(r.Value.yMin, r.Value.yMax, top.Value, x.Printed);
                if (act == PrintAct.Lay)
                {
                    if (x.Piece != null && x.Piece.Returning) continue;
                    x.Printed = true;
                    x.Piece = Lay(x.Item, x.Aids, r, FlyKind.Print);
                    if (x.Piece != null) x.Piece.Opens = x.Opens;
                    if (x.Piece != null) _layer.Refade(x.Piece);
                }
                else if (act == PrintAct.Return && !settling)
                {
                    x.Printed = false;
                    if (x.Piece != null && !x.Piece.Returning && !x.Piece.Pinned) x.Piece.Return(r);
                }
            }
        }

        public WorldPiece Lay(WorldItem item, PlacingAids aids, Rect? origin = null, FlyKind kind = FlyKind.Switch)
        {
            if (item == null || _layer.Session == null) return null;
            if (item.Pinned && _layer.PieceOf(item.Id) is WorldPiece there)
            {
                there.Pin(item.Owner);
                return there;
            }
            string spotId = WorldMediaRule.Spot(item.World);
            if (spotId != null && WorldMediaRule.Verb(item.World) == WorldVerb.Snap && _pieces.Exists(p => p && !p.Returning && p.Item.Id != item.Id
                && p.Verb == WorldVerb.Snap && WorldMediaRule.Spot(p.Item.World) == spotId)) item.World = WorldMediaRule.Floated(item.World);
            var spot = Spot(spotId, item);
            var piece = WorldPiece.Make(this, _layer, item, aids, spot, origin, kind, spotId != null ? FaceOf(spotId, item) : null);
            _pieces.Add(piece);
            if (WorldMediaRule.Aided(piece.Verb) && spotId != null) Enter(PlaceState.Placing);
            Laid?.Invoke(piece);
            if (State == PlaceState.Lost) Apply(Show);
            return piece;
        }

        public Func<Vector3[]> Spot(string placeId, WorldItem item)
        {
            item.Fit = null;
            var session = _layer.Session;
            if (string.IsNullOrEmpty(placeId) || session == null || WorldMediaRule.Verb(item.World) != WorldVerb.Snap) return Spot(placeId, item.SizeM);
            var fit = Fit(session.Config, placeId, item);
            if (fit == null) return Spot(placeId, item.SizeM);
            item.Fit = fit;
            var corners = item.CornersOf(fit.Value);
            return () =>
            {
                var face = FaceAt(corners);
                if (face == null) return null;
                var world = new Vector3[4];
                for (int i = 0; i < 4; i++) world[i] = WorldDepth.OnWall(face.TransformPoint(corners[i]), face.position, face.forward);
                return world;
            };
        }

        public static WorldMatch? Fit(WallConfigData config, string placeId, WorldItem item) =>
            WorldMatchRule.Solve(item.World?.match, item.Aspect) ?? WorldMatchRule.Box(config?.pois?.Find(p => p != null && p.id == placeId), config?.plane, item.Aspect, item.Shape);

        private Transform FaceAt(Vector3[] corners)
        {
            var faces = _layer.Session != null ? _layer.Session.Faces : null;
            return faces?.At((corners[0].x + corners[2].x) / 2 * 100.0);
        }

        internal Transform FaceOf(string placeId, WorldItem item) =>
            item.Fit is WorldMatch m ? FaceAt(item.CornersOf(m)) : Marker(placeId)?.Face;

        public Func<Vector3[]> Spot(string placeId, Vector2 sizeM)
        {
            if (string.IsNullOrEmpty(placeId) || _layer.Session == null) return null;
            return () =>
            {
                var m = Marker(placeId);
                var face = m != null ? m.Face : null;
                if (face == null) return null;
                Vector3 c = m.SymbolCentreWorld + (m.UndisplacedWorldPosition - m.transform.position), r = face.right.normalized * (sizeM.x / 2f), u = face.up.normalized * (sizeM.y / 2f);
                c = WorldDepth.OnWall(c, face.position, face.forward);
                return new[] { c - r + u, c + r + u, c + r - u, c - r - u };
            };
        }

        internal void Arrived(WorldPiece piece) => Settled();

        internal void Lifted(WorldPiece piece)
        {
            if (piece != null && piece.Spot != null) Enter(PlaceState.Placing);
        }

        internal void Returned(WorldPiece piece) => Settled();

        internal void Leave(WorldPiece piece)
        {
            _pieces.Remove(piece);
            Settled();
        }

        internal void Settled()
        {
            if (State == PlaceState.Placing && _pieces.TrueForAll(p => p == null || p.IsSnapped || p.Floating || p.Returning)) Enter(_before == PlaceState.Placing ? PlaceState.Rest : _before);
        }

        internal void Tick()
        {
            PrintTick();
            _pieces.RemoveAll(p => p == null);
            foreach (var p in new List<WorldPiece>(_pieces))
                if (p != null) p.Tick();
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
            StopPrint();
            _hold?.Dispose();
            _hold = null;
            State = PlaceState.Rest;
            _before = PlaceState.Rest;
        }
    }
}
