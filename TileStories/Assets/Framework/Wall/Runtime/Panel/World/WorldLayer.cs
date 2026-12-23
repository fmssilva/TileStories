// The wall's world layer: band, rows, places, inert count, pieces at once.
// The wall's world layer: the one screen band, the screen UI's rows, the panels, and the world container's skeleton (wall › place › piece). Each owner of a screen row registers its rectangle once (Add), a Dock row replaces the Control rows that hold it; the band is ScreenBandRule's. It holds the two levels (app/world.json, world.json),
// the world panel settings, one PlaceWorldGroup per place (Place, its laid pieces ticked here), the lost wall (OffWall), where the visitor stands (Standing), the inert count (Hold; leaving the wall drops every hold), the pieces at once (Admit, WorldBudgetRule; a gallery's pieces laid together are one entry), what a resting piece keeps clear of (PieceClear: side rows, the Guide, the other pieces with their bars) and the way back (ReturnLaid, Return).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum WorldRow { Top, Bar, Control, Side, Dock }

    [DefaultExecutionOrder(210)]
    public sealed class WorldLayer : MonoBehaviour, IWorldStage
    {
        public const double Gap = 8;

        private readonly List<(WorldRow role, Func<ScreenRect?> rect)> _rows = new();
        private readonly List<WallPanelView> _panels = new();
        private PanelSettings _worldSettings;

        public WallSession Session { get; private set; }
        public IReadOnlyList<WallPanelView> Panels => _panels;
        public WorldDocument World { get; private set; } = new();
        public AppWorldDocument App { get; private set; } = new();

        public ChosenPlaceGuide Chosen => _chosen ??= new ChosenPlaceGuide(this);
        private ChosenPlaceGuide _chosen;

        public AzuWorldView Azu => _azu ??= new AzuWorldView(this);
        private AzuWorldView _azu;

        public OffWallFlow OffWall => _offWall ??= new OffWallFlow(this);
        private OffWallFlow _offWall;

        public StandingFlow Standing => _standing ??= new StandingFlow(this);
        private StandingFlow _standing;

        private int _order;

        internal int NextOrder() => ++_order;

        private void LateUpdate()
        {
            OffWall.Tick(Time.unscaledDeltaTime);
            Standing.Tick(Time.unscaledDeltaTime);
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values)) g.Tick();
            _chosen?.Tick();
            _azu?.Tick();
        }

        private void OnDisable() => LeaveTheWall();

        private void OnDestroy()
        {
            _chosen?.Dispose();
            _azu?.Dispose();
            LeaveTheWall();
            if (ReferenceEquals(WorldStage.Current, this)) WorldStage.Use(null);
        }

        public void LeaveTheWall()
        {
            foreach (var g in _groups.Values) g.Leave();
            _holds = 0;
            _visit++;
        }

        private int _visit;

        private readonly Dictionary<string, PlaceWorldGroup> _groups = new();
        private int _holds;

        public IReadOnlyCollection<PlaceWorldGroup> Places => _groups.Values;

        public PlaceWorldGroup Place(string poiId)
        {
            if (string.IsNullOrEmpty(poiId)) return null;
            if (!_groups.TryGetValue(poiId, out var g)) _groups[poiId] = g = new PlaceWorldGroup(this, poiId);
            return g;
        }

        public PlaceState StateOf(string placeId) => Place(placeId)?.State ?? PlaceState.Rest;

        public void Enter(string placeId, PlaceState state) => Place(placeId)?.Enter(state);

        public bool Inert => _holds > 0;

        public static bool InertOf(WallSession session) => session != null && session.TryGetComponent(out WorldLayer layer) && layer.Inert;

        public IDisposable Hold()
        {
            _holds++;
            int visit = _visit;
            return new Release(() => { if (visit == _visit) _holds = Math.Max(0, _holds - 1); });
        }

        private sealed class Release : IDisposable
        {
            private Action _undo;
            public Release(Action undo) => _undo = undo;
            public void Dispose() { _undo?.Invoke(); _undo = null; }
        }

        internal void OthersRest(PlaceWorldGroup chosen)
        {
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values))
                if (g != chosen && PlaceGroupRule.HoldsAPanel(g.State)) g.Enter(PlaceState.Rest);
        }

        internal void ClosePanelsBut(WallPanelView keep)
        {
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values))
                if (g.Panel != null && g.Panel != keep) g.ClosePanel();
            foreach (var p in new List<WallPanelView>(_panels))
            {
                if (p == null || p == keep) continue;
                Leave(p);
                Destroy(p.gameObject);
            }
        }

        private sealed class Piece
        {
            public WorldVerb Verb;
            public string Entry = "";
            public readonly List<Action> Backs = new();
        }

        private readonly List<Piece> _laid = new();

        public IReadOnlyList<WorldVerb> Laid => _laid.ConvertAll(p => p.Verb);

        public Action Admit(WorldVerb verb, Action back, string entry = "")
        {
            var piece = string.IsNullOrEmpty(entry) ? null : _laid.Find(p => p.Verb == verb && p.Entry == entry);
            var gone = new List<Piece>();
            if (piece == null)
            {
                gone = WorldBudgetRule.Over(Laid, verb).ConvertAll(i => _laid[i]);
                foreach (var p in gone) _laid.Remove(p);
                piece = new Piece { Verb = verb, Entry = entry ?? "" };
                _laid.Add(piece);
            }
            piece.Backs.Add(back);
            foreach (var p in gone)
                foreach (var b in new List<Action>(p.Backs)) b?.Invoke();
            return () =>
            {
                piece.Backs.Remove(back);
                if (piece.Backs.Count == 0) _laid.Remove(piece);
            };
        }

        public bool ReturnLaid()
        {
            bool any = false;
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values)) any |= g.ReturnAll();
            return any;
        }

        public void Return(string owner)
        {
            if (string.IsNullOrEmpty(owner)) return;
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values)) g.ReturnAll(owner);
        }

        public List<ScreenRect> PieceClear(WorldPiece except = null)
        {
            var o = Rows(WorldRow.Side);
            if (_azu != null && _azu.Seen && _azu.Box.W > 0) o.Add(new ScreenRect(_azu.Box.X, _azu.Box.Y, _azu.Box.W, _azu.Box.H));
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                {
                    var r = p != null && p != except && !p.Returning ? p.RestRect ?? (p.BarRect is Rect b && !p.BarInside ? Rect.MinMaxRect(Mathf.Min(p.SeenRect.xMin, b.xMin), Mathf.Min(p.SeenRect.yMin, b.yMin), Mathf.Max(p.SeenRect.xMax, b.xMax), Mathf.Max(p.SeenRect.yMax, b.yMax)) : p.SeenRect) : default;
                    if (r.width > 0) o.Add(new ScreenRect(r.x, r.y, r.width, r.height));
                }
            return o;
        }

        public static WorldLayer Of(WallSession session)
        {
            if (session == null) return null;
            var layer = session.GetComponent<WorldLayer>();
            if (layer != null) return layer;
            layer = session.gameObject.AddComponent<WorldLayer>();
            layer.Session = session;
            if (layer.isActiveAndEnabled) layer.StartCoroutine(layer.Read());
            return layer;
        }

        private System.Collections.IEnumerator Read()
        {
            WorldDocument record = null;
            AppWorldDocument app = null;
            var read = Session.Documents.Read(WallRegistrations.World, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            read = Session.Documents.Read(WallRegistrations.AppWorld, r => app = r);
            while (read.MoveNext()) yield return read.Current;
            if (!_held) Use(record, app);
        }

        public void Use(WorldDocument world, AppWorldDocument app)
        {
            World = world ?? new WorldDocument();
            App = app ?? new AppWorldDocument();
            _held = true;
        }

        public void Use(WorldDocument world) => Use(world, App);

        private bool _held;

        public Action Add(WorldRow role, Func<ScreenRect?> rect)
        {
            if (rect == null) return () => { };
            var entry = (role, rect);
            _rows.Add(entry);
            return () => _rows.Remove(entry);
        }

        public List<ScreenRect> Rows(WorldRow role)
        {
            var o = Raw(role);
            if (role != WorldRow.Control) return o;
            var docks = Raw(WorldRow.Dock);
            if (docks.Count == 0) return o;
            o.RemoveAll(c => docks.Exists(d => Holds(c, d)));
            o.AddRange(docks);
            return o;
        }

        private List<ScreenRect> Raw(WorldRow role)
        {
            var o = new List<ScreenRect>();
            foreach (var (r, f) in _rows)
            {
                if (r != role) continue;
                var v = f();
                if (v.HasValue && v.Value.H > 0 && v.Value.W > 0) o.Add(v.Value);
            }
            return o;
        }

        private static bool Holds(ScreenRect outer, ScreenRect inner) =>
            outer.L <= inner.L + 0.5 && outer.T <= inner.T + 0.5 && outer.L + outer.W >= inner.L + inner.W - 0.5 && outer.T + outer.H >= inner.T + inner.H - 0.5;

        public List<ScreenRect> Covers()
        {
            var o = Rows(WorldRow.Control);
            foreach (var p in _panels)
                if (p != null && p.Shown) o.Add(new ScreenRect(p.Box.X, p.Box.Y, p.Box.W, p.Box.H));
            return o;
        }

        public ScreenBand Band(ScreenFrame f)
        {
            var safe = Screen.safeArea;
            var insets = safe.width > 0 && safe.height > 0
                ? new SafeInsets((float)((Screen.height - safe.yMax) * f.PtPerPx), (float)((Screen.width - safe.xMax) * f.PtPerPx), (float)(safe.yMin * f.PtPerPx), (float)(safe.xMin * f.PtPerPx))
                : default;
            var bars = Rows(WorldRow.Bar);
            return ScreenBandRule.Of(f.W, f.H, WorldClassResolver.MarginOf(World, App), Gap, Rows(WorldRow.Top), bars.Count > 0 ? bars[0] : (ScreenRect?)null, Rows(WorldRow.Control), insets);
        }

        public VisualElement ScreenRoot()
        {
            UIDocument top = null;
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (doc == null || doc.panelSettings == null || doc.panelSettings.renderMode != PanelRenderMode.ScreenSpaceOverlay) continue;
                if (doc.rootVisualElement == null || doc.rootVisualElement.panel == null) continue;
                if (top == null || doc.sortingOrder > top.sortingOrder) top = doc;
            }
            return top != null ? top.rootVisualElement : null;
        }

        internal void Join(WallPanelView panel)
        {
            if (!_panels.Contains(panel)) _panels.Add(panel);
        }

        internal void Leave(WallPanelView panel) => _panels.Remove(panel);

        public const string WorldSettingsPath = "TileStories/WorldPanelSettings";

        internal PanelSettings WorldSettings()
        {
            if (_worldSettings == null) _worldSettings = Resources.Load<PanelSettings>(WorldSettingsPath);
            return _worldSettings;
        }
    }
}
