// The wall's world layer: band, rows, places, inert count, pieces at once.
// The wall's world layer: the one screen band, the screen UI's rows, the panels, and the world container's skeleton (wall › place › piece). Each owner of a screen row registers its rectangle once (Add), a Dock row replaces the Control rows that hold it; the band is ScreenBandRule's. It holds the two levels (app/world.json, world.json), U-CL-GUIDE-WORLD: one projection pass a frame (See: SeenMarks, SeenPtPerCm; SeenAt/SeenQuad/SeenBox) for the Azu, the chosen frame, the show targets and Tuck; AzuHolder = the place a show guides, else the place whose state holds the Azu.
// the world panel settings, the pieces' one touch reader (Gestures, first in the pass), one PlaceWorldGroup per place (Place, its laid pieces ticked here), the lost wall (OffWall), the wall plan (WallPlan: top right of the free area while pointing away; a Notice row is the system notices' dock it slides under), where the visitor stands (Standing), the inert count (Hold; leaving the wall drops every hold), the pieces at once (Admit, WorldBudgetRule; a gallery's pieces laid together are one entry), what a resting piece keeps clear of (PieceClear: side rows, the Guide, the other pieces with their bars: the band's obstacles), the way back (ReturnLaid: open move arrows first, then open piece controls, then an open On tap (U-CL-WALL-WORLD; never a panel whose page answers ‹: BackOwned, U-CL-CARD-WORLD), then Return), the last reset and its undo (LastReset, Undo), the world's own screen document under every screen document (WorldRoot: at ScreenStack.World, the lowest doc's panel settings, ties by name), the screen obstacles (ScreenObstacles), a world box on screen (OnScreenPx, the glass), the active piece (Active: the last laid or touched), the phone lowered (Lowered: LookAwayRule on the camera's pitch; never on the flat wall), the free area (FreeArea) and several pieces at once (Arrange: WorldArrangeRule's gallery wall over the untouched Float pieces round the snapped anchor (a piece the visitor moved stays where it is and may be covered like the others: Fixed; Was = the last arrangement: its kept slots stay, only a relief re-measures; a piece whose slot did not change is not glided), solved once per key, again when the set, the free area, the screen's obstacles (the open wall panels too) or which pieces stand in the way change (a TooFar one also by each TooFarStepM of the visitor's distance), a new set at once, a new screen once it has held for SteadyFrames (pieces move with the camera, so only their identity counts); a solve that sends pieces back is kept only once it has said so for BackHoldS (a camera still settling never sends one back); each real-size box measured at the area's centre, then once more at its slot, the second kept unless it sends more back; no room sends the oldest back; LaidRects for the panel to avoid). U-WC2-MARK: each piece's place in the world's draw order (StackOf, WorldStackRule: by its distance from the wall (WallCm), a snapped one as the skin, the held one last) and the tab (Tuck: a place's medallion (its symbol's undisplaced centre) under its own piece moves to the piece's nearest edge, never the edge its bar sits on (no bar shown: any edge), half showing, its label hidden; freed, the marker goes back to what it was before (displacement, label); Untuck on leaving the wall); while a piece is held or its move arrows open, its place's leader line hides (LeaderHidden). U-WC2-SELECT-1: who goes back is WorldKeepRule's (the arrangement's Rank and FixedRank from each piece's facts, the budget's Over by entry; a touch renews a piece's age: Touch), the pinned snapped piece is the anchor, PieceOf finds an item already in the world. U-WC2-6b: the kit's door for a full page and See through: Ground (the camera live, the photo on the flat wall: Flat), Sees (SeeThroughRule.Offers on Records), SeeThrough (one SeeThroughView an item, ticked here; SightAt: the sight a tap lands on, its quad or its item's piece; Aim: a quad's frame and edge guide in an area). U-MD10: Takes and Lay put an item page's item in the world (WorldMediaRule.Takes; PageItemLaid: pinned to the page's address, the Visit aids, its rows, the place Inside); a See through fades the same item's laid piece while it stands (Refade: also while its page keeps it away). U-MD-3D-WORLD: Models loads a 3D record's model for its piece (ItemOf: its bounds measured once a file, the model loaded by the piece it makes and given back when it goes; Draws: a model needs Models and a model at its file). U-MD11: another place's medallion under a laid piece is seated under it while covered (MarkerView.SinkUnder; a room's place too), never tucked; a float keeps the depth order. Print hands a page's printer to its place (PagePrint); while an item page stands on a printed piece the other printed pieces fade (StandAlone, Alone) until it leaves.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum WorldRow { Top, Bar, Control, Side, Dock, Notice }

    [DefaultExecutionOrder(210)]
    public sealed class WorldLayer : MonoBehaviour, IWorldStage
    {
        public static double Gap => KitTheme.Number(WorldPiece.GapToken); // --ts-space-2, written once in its token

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
        public SpotBox? AzuSpot => _azu?.Spot;

        public (PlaceWorldGroup Group, AzuRole Role) AzuHolder()
        {
            PlaceWorldGroup best = null;
            foreach (var g in _groups.Values)
                if (g.AzuRole != AzuRole.Home && (best == null || PlaceGroupRule.AzuRank(g.AzuRole) > PlaceGroupRule.AzuRank(best.AzuRole))) best = g;
            if (best != null && best.AzuRole == AzuRole.Hidden) return (best, AzuRole.Hidden);
            string shown = _chosen != null && _chosen.ShownId != null && _chosen.Guiding == _chosen.ShownId ? _chosen.Place : null;
            if (shown != null && Place(shown) is PlaceWorldGroup s) return (s, AzuRole.Shown);
            return best != null ? (best, best.AzuRole) : (null, AzuRole.Home);
        }

        private readonly List<SpotBox> _seenMarks = new();
        public IReadOnlyList<SpotBox> SeenMarks => _seenMarks;
        public double SeenPtPerCm { get; private set; }

        private void See()
        {
            _seenMarks.Clear();
            SeenPtPerCm = 0;
            var cam = Camera.main;
            if (cam == null || Session == null) return;
            var root = Session.MarkerSpawnRoot;
            if (root != null)
            {
                var a = SeenAt(cam, root.position);
                var b = SeenAt(cam, root.position + cam.transform.right * 0.01f);
                if (!a.Behind && !b.Behind) SeenPtPerCm = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
            }
            foreach (var m in Session.SpawnedMarkers)
            {
                if (m == null || !m.gameObject.activeInHierarchy || m.GivenWay) continue;
                if (SeenBox(cam, PlaceWorldGroup.FrameOf(m), ShowFrameRule.PointSize) is SpotBox mark) _seenMarks.Add(mark);
                if (SeenBox(cam, m.LabelCornersWorld()) is SpotBox label) _seenMarks.Add(label);
            }
        }

        public static ScreenPoint SeenAt(Camera cam, Vector3 at)
        {
            var f = ScreenFrame.Of(cam);
            return WorldShowFrameRule.Project(at, cam.projectionMatrix * cam.worldToCameraMatrix, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
        }

        public static Vector2[] SeenQuad(Camera cam, Vector3[] corners)
        {
            if (cam == null || corners == null || corners.Length != 4) return null;
            var q = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var p = SeenAt(cam, corners[i]);
                if (p.Behind) return null;
                q[i] = new Vector2((float)p.X, (float)p.Y);
            }
            return q;
        }

        public static SpotBox? SeenBox(Camera cam, Vector3[] corners, double min = 0)
        {
            if (cam == null || corners == null || corners.Length == 0) return null;
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var c in corners)
            {
                var p = SeenAt(cam, c);
                if (p.Behind) return null;
                x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
            }
            double gx = Math.Max(0, min - (x1 - x0)) / 2, gy = Math.Max(0, min - (y1 - y0)) / 2;
            return new SpotBox(x0 - gx, y0 - gy, x1 - x0 + 2 * gx, y1 - y0 + 2 * gy);
        }

        public OffWallFlow OffWall => _offWall ??= new OffWallFlow(this);
        private OffWallFlow _offWall;

        public WallPlanFlow WallPlan => _wallPlan ??= new WallPlanFlow(this);
        private WallPlanFlow _wallPlan;

        public StandingFlow Standing => _standing ??= new StandingFlow(this);
        private StandingFlow _standing;

        private int _order;

        internal int NextOrder() => ++_order;

        public PieceGestures Gestures => _gestures ??= new PieceGestures(this);
        private PieceGestures _gestures;

        private void OnEnable() => Gestures.Enable();

        public WorldPiece Active { get; private set; }

        internal void Touch(WorldPiece piece)
        {
            Active = piece;
            piece.Renew(NextOrder());
        }

        internal void Gone(WorldPiece piece)
        {
            if (Active == piece) Active = null;
        }

        private readonly List<StackPiece> _stack = new();

        public (WorldLayerId Id, float Cm, int Rank) StackOf(WorldPiece piece)
        {
            _stack.Clear();
            int me = -1;
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                {
                    if (p == null) continue;
                    if (p == piece) me = _stack.Count;
                    _stack.Add(Stacked(p));
                }
            var at = me < 0 ? Stacked(piece) : _stack[me];
            return (WorldStackRule.LayerOf(at), at.Cm, me < 0 ? 0 : WorldStackRule.Rank(_stack, me));
        }

        private static StackPiece Stacked(WorldPiece p) => new(p.Order, p.OnTheWall && p.SeatDepth <= 0f, p.Held || p.Carried, p.WallCm);

        private HashSet<string> _tucked = new(), _tuckNow = new();
        private HashSet<MarkerView> _sunk = new(), _sunkNow = new();
        private readonly Dictionary<string, MarkerView.Kept> _before = new();
        private readonly Vector2[] _tuckQuad = new Vector2[4];

        public IReadOnlyCollection<string> Tucked => _tucked;

        private void Tuck()
        {
            var cam = Camera.main;
            if (cam == null || Session == null) return;
            var frame = ScreenFrame.Of(cam);
            var area = FreeArea(frame);
            Vector2 lo = frame.ToPx(new Vector2((float)area.L, (float)area.Bottom)), hi = frame.ToPx(new Vector2((float)area.Right, (float)area.T));
            var screen = Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
            _tuckNow.Clear();
            foreach (var m in Session.SpawnedMarkers)
            {
                if (m == null) continue;
                PlaceWorldGroup g = null;
                bool grouped = m.isActiveAndEnabled && !string.IsNullOrEmpty(m.PoiId) && _groups.TryGetValue(m.PoiId, out g);
                m.LeaderHidden = grouped && InHand(g);
                if (!m.isActiveAndEnabled || string.IsNullOrEmpty(m.PoiId) || _groups.Count == 0) continue;
                var symbol = m.SymbolCentreWorld + (m.UndisplacedWorldPosition - m.transform.position);
                var at = SeenAt(cam, symbol);
                if (at.Behind) continue;
                var p = frame.ToPx(new Vector2((float)at.X, (float)at.Y));
                var rim = SeenAt(cam, symbol + cam.transform.right * (m.SymbolDiameterWorld / 2f));
                float r = Vector2.Distance(p, frame.ToPx(new Vector2((float)rim.X, (float)rim.Y)));
                bool was = _tucked.Contains(m.PoiId);
                var own = g != null ? CoveredBy(g, p, r, was, frame) : null;
                if (own != null)
                {
                    if (!was) _before[m.PoiId] = m.Keep();
                    m.ApplyMarkerOffset(cam, WorldStackRule.Tuck(BoxOf(_tuckQuad), p, r, screen, WorldStackRule.BarEdge(own.SeenRect, own.BarRect)));
                    m.SetLabelVisible(false);
                    _tuckNow.Add(m.PoiId);
                    continue;
                }
                if (LaidOver(g, p, frame))
                {
                    m.SinkUnder(WorldDepth.SkinCm);
                    _sunkNow.Add(m);
                }
            }
            foreach (var id in _tucked)
                if (!_tuckNow.Contains(id)) Free(id);
            (_tucked, _tuckNow) = (_tuckNow, _tucked);
            foreach (var m in _sunk)
                if (m != null && !_sunkNow.Contains(m)) m.StackOn(m.Face);
            (_sunk, _sunkNow) = (_sunkNow, _sunk);
            _sunkNow.Clear();
        }

        private bool LaidOver(PlaceWorldGroup skip, Vector2 p, ScreenFrame frame)
        {
            foreach (var g in _groups.Values)
                if (g != skip && CoveredBy(g, p, 0f, false, frame, laid: true) != null) return true;
            return false;
        }

        private WorldPiece CoveredBy(PlaceWorldGroup g, Vector2 p, float r, bool was, ScreenFrame frame, bool laid = false)
        {
            foreach (var piece in g.Pieces)
            {
                var q = piece != null && !piece.Returning && !piece.Gone && (!laid || Stacked(piece).Laid) ? piece.SeenQuad : null;
                if (q == null || q.Count != 4) continue;
                for (int i = 0; i < 4; i++) _tuckQuad[i] = frame.ToPx(q[i]);
                if (WorldStackRule.Covered(_tuckQuad, p, r, was)) return piece;
            }
            return null;
        }

        private void Untuck()
        {
            foreach (var id in _tucked) Free(id);
            _tucked.Clear();
            foreach (var m in _sunk)
                if (m != null) m.StackOn(m.Face);
            _sunk.Clear();
            if (Session != null)
                foreach (var m in Session.SpawnedMarkers)
                    if (m != null) m.LeaderHidden = false;
        }

        private static bool InHand(PlaceWorldGroup g)
        {
            foreach (var piece in g.Pieces)
                if (piece != null && (piece.Held || piece.GizmoOpen)) return true;
            return false;
        }

        private void Free(string id)
        {
            if (Session == null) return;
            if (!_before.Remove(id, out var kept)) return;
            foreach (var m in Session.SpawnedMarkers)
                if (m != null && m.PoiId == id) m.Restore(kept);
        }

        private static Rect BoxOf(Vector2[] q)
        {
            float x0 = Mathf.Min(Mathf.Min(q[0].x, q[1].x), Mathf.Min(q[2].x, q[3].x)), x1 = Mathf.Max(Mathf.Max(q[0].x, q[1].x), Mathf.Max(q[2].x, q[3].x));
            float y0 = Mathf.Min(Mathf.Min(q[0].y, q[1].y), Mathf.Min(q[2].y, q[3].y)), y1 = Mathf.Max(Mathf.Max(q[0].y, q[1].y), Mathf.Max(q[2].y, q[3].y));
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }

        private LookAwayStatus _look = new();

        public bool Lowered => _look.State == LookState.Lowered;

        private void Look(double dt)
        {
            var cam = Camera.main;
            if (cam == null || cam.orthographic) { _look = new LookAwayStatus(); return; }
            double pitch = Mathf.Asin(Mathf.Clamp(-cam.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            _look = LookAwayRule.Step(_look, new LookAwayInput { Dt = dt, TiltDeg = pitch });
        }

        private void LateUpdate()
        {
            Look(Time.unscaledDeltaTime);
            See();
            Gestures.Tick();
            Gestures.Wheel();
            OffWall.Tick(Time.unscaledDeltaTime);
            WallPlan.Tick(Time.unscaledDeltaTime);
            Standing.Tick(Time.unscaledDeltaTime);
            Arrange();
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values)) g.Tick();
            foreach (var v in new List<SeeThroughView>(_sights)) v.Tick(Time.unscaledDeltaTime);
            _chosen?.Tick();
            _azu?.Tick();
            Tuck();
        }

        private void OnDisable()
        {
            _gestures?.Disable();
            LeaveTheWall();
        }

        private void OnDestroy()
        {
            _chosen?.Dispose();
            _azu?.Dispose();
            _wallPlan?.Dispose();
            LeaveTheWall();
            if (ReferenceEquals(WorldStage.Current, this)) WorldStage.Use(null);
        }

        public void LeaveTheWall()
        {
            Untuck();
            foreach (var v in new List<SeeThroughView>(_sights)) v.Dispose();
            foreach (var g in _groups.Values) g.Leave();
            _holds = 0;
            _visit++;
        }

        private int _visit;

        private readonly Dictionary<string, PlaceWorldGroup> _groups = new();
        private int _holds;

        public IReadOnlyCollection<PlaceWorldGroup> Places => _groups.Values;

        public WorldPiece PieceOf(string itemId)
        {
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                    if (p != null && !p.Returning && p.Item.Id == itemId) return p;
            return null;
        }

        public PlaceWorldGroup Place(string poiId)
        {
            if (string.IsNullOrEmpty(poiId)) return null;
            if (!_groups.TryGetValue(poiId, out var g)) _groups[poiId] = g = new PlaceWorldGroup(this, poiId);
            return g;
        }

        public PlaceState StateOf(string placeId) => Place(placeId)?.State ?? PlaceState.Rest;

        public void Enter(string placeId, PlaceState state) => Place(placeId)?.Enter(state);

        public bool Inert => _holds > 0;

        public Func<string, MediaRecord> Records { get; set; }

        public FlatWallView Flat
        {
            get
            {
                if (Session == null || Session.MarkerSpawnRoot == null) return null;
                foreach (var v in Session.MarkerSpawnRoot.GetComponentsInChildren<FlatWallView>())
                    if (!v.HandedOn) return v;
                return null;
            }
        }

        public WorldGround Ground => Flat != null ? WorldGround.Photo : WorldGround.Camera;

        private readonly List<SeeThroughView> _sights = new();

        public IReadOnlyList<SeeThroughView> Sights => _sights;

        public bool Sees(string itemId) => Session != null && SeeThroughRule.Offers(Records?.Invoke(itemId));

        public bool Takes(string itemId) => Session != null && !string.IsNullOrEmpty(itemId) && Draws(Records?.Invoke(itemId));

        public Func<IMediaSource> Models { get; set; }

        internal bool Draws(MediaRecord record) => WorldMediaRule.Takes(record) && (record.kind != MediaRecordKinds.Model || BoxOf(record.file) != null);

        internal WorldItem ItemOf(MediaRecord record, Texture picture)
        {
            if (!Draws(record)) return null;
            var item = WorldItem.Of(record, picture);
            if (record.kind != MediaRecordKinds.Model) return item;
            var models = Models();
            string file = record.file ?? "";
            item.Box = BoxOf(file);
            item.Load = () => (models.Load<GameObject>(file), () => models.Release(file));
            return item;
        }

        private Bounds? BoxOf(string file)
        {
            var models = Models?.Invoke();
            if (models == null) return null;
            file ??= "";
            if (_boxes.TryGetValue(file, out var box)) return box;
            var asset = models.Load<GameObject>(file);
            box = Object3DContent.BoundsOf(asset);
            if (asset != null) models.Release(file);
            if (box != null) _boxes[file] = box;
            return box;
        }

        private readonly Dictionary<string, Bounds?> _boxes = new();

        public IWorldLaid Lay(WorldAsk ask)
        {
            if (ask == null || !Takes(ask.ItemId)) return null;
            var item = ItemOf(Records(ask.ItemId), ask.Picture);
            if (item == null) return null;
            item.Pinned = true;
            item.Owner = item.Entry = ask.Owner ?? "";
            var group = Place(WorldMediaRule.Spot(item.World) ?? ask.PlaceId);
            var piece = group?.Lay(item, PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(World, App)), ask.Origin);
            return piece != null ? new PageItemLaid(this, group, piece, ask) : null;
        }

        public IWorldPrint Print(WorldPrintAsk ask)
        {
            if (ask == null || Session == null) return null;
            var group = Place(ask.PlaceId);
            return group != null ? new PagePrint(this, group, ask) : null;
        }

        public IWorldSight SeeThrough(string itemId, Texture picture, float amount)
        {
            var record = Records?.Invoke(itemId);
            if (Session == null || !SeeThroughRule.Offers(record)) return null;
            foreach (var old in new List<SeeThroughView>(_sights))
                if (old.Item.Id == itemId) old.Dispose();
            var item = WorldItem.Of(record, picture);
            string placeId = WorldMediaRule.Spot(item.World);
            var group = Place(placeId);
            var spot = group.Spot(placeId, item);
            var view = new SeeThroughView(this, item, spot, group.FaceOf(placeId, item), amount);
            _sights.Add(view);
            PieceOf(itemId)?.Fade(true);
            return view;
        }

        internal SeeThroughView SightAt(Camera cam, Vector2 pt)
        {
            for (int i = _sights.Count - 1; i >= 0; i--)
            {
                var s = _sights[i];
                var piece = PieceOf(s.Item.Id);
                if (s.Holds(cam, pt) || piece != null && !piece.Returning && piece.Holds(pt)) return s;
            }
            return null;
        }

        internal void Forget(SeeThroughView view)
        {
            _sights.Remove(view);
            var piece = PieceOf(view.Item.Id);
            if (piece) Refade(piece);
        }

        internal void Refade(WorldPiece piece) => piece.Fade(piece.KeptAway || _sights.Exists(s => s.Item.Id == piece.Item.Id) || Ghosted(piece));

        private WorldPiece _alone;

        public WorldPiece Alone => _alone;

        internal void StandAlone(WorldPiece piece, bool on)
        {
            if (on) _alone = piece;
            else if (_alone == piece) _alone = null;
            else return;
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                    if (p) Refade(p);
        }

        private bool Ghosted(WorldPiece p) => _alone && p != _alone && p.Group != null && p.Group.Printed(p);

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
            public readonly List<Func<KeepFacts>> Facts = new();

            public KeepFacts Keep(int at) => Facts.Count == 0 ? new KeepFacts(at) : WorldKeepRule.Merge(Facts.ConvertAll(f => f()));
        }

        private readonly List<Piece> _laid = new();

        public IReadOnlyList<WorldVerb> Laid => _laid.ConvertAll(p => p.Verb);

        public Action Admit(WorldVerb verb, Action back, string entry = "", Func<KeepFacts> facts = null)
        {
            var piece = string.IsNullOrEmpty(entry) ? null : _laid.Find(p => p.Verb == verb && p.Entry == entry);
            var gone = new List<Piece>();
            if (piece == null)
            {
                var keep = new List<KeepFacts>();
                for (int i = 0; i < _laid.Count; i++) keep.Add(_laid[i].Keep(i));
                gone = WorldBudgetRule.Over(Laid, verb, keep, facts != null && facts().Pinned).ConvertAll(i => _laid[i]);
                foreach (var p in gone) _laid.Remove(p);
                piece = new Piece { Verb = verb, Entry = entry ?? "" };
                _laid.Add(piece);
            }
            piece.Backs.Add(back);
            if (facts != null) piece.Facts.Add(facts);
            foreach (var p in gone)
                foreach (var b in new List<Action>(p.Backs)) b?.Invoke();
            return () =>
            {
                piece.Backs.Remove(back);
                if (facts != null) piece.Facts.Remove(facts);
                if (piece.Backs.Count == 0) _laid.Remove(piece);
            };
        }

        public bool ReturnLaid()
        {
            bool arrows = false;
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                    if (p != null && p.CloseGizmo()) arrows = true;
            if (arrows) return true;
            bool open = false;
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                    if (p != null && p.HideControls()) open = true;
            if (open) return true;
            foreach (var g in _groups.Values)
                if (g.Asked != null && g.Asked.IsOpen && !g.Asked.Ask.BackOwned) { g.Asked.Close(); return true; }
            bool any = false;
            foreach (var g in new List<PlaceWorldGroup>(_groups.Values)) any |= g.ReturnAll();
            return any;
        }

        public const double UndoSeconds = 4;

        public (WorldPiece Piece, Action Undo, double At)? LastReset { get; private set; }

        internal void PieceReset(WorldPiece piece, Action undo) => LastReset = (piece, undo, Time.unscaledTimeAsDouble);

        public bool Undo()
        {
            if (LastReset is not { } r || Time.unscaledTimeAsDouble - r.At > UndoSeconds) return false;
            LastReset = null;
            r.Undo?.Invoke();
            return true;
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

        public List<ScreenRect> LaidRects()
        {
            var o = new List<ScreenRect>();
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                    if (p != null && p.Laid is Rect r && r.width > 0) o.Add(new ScreenRect(r.x, r.y, r.width, r.height));
            return o;
        }

        public ScreenRect FreeArea(ScreenFrame frame)
        {
            var band = Band(frame);
            return new ScreenRect(band.X0, Math.Max(0, band.Y0), band.X1 - band.X0, band.Y1 - Math.Max(0, band.Y0));
        }

        public Arrangement Arranged { get; private set; }
        private string _arrangeKey = "", _seenKey = "", _pendingKey = "";
        private Arrangement _pending;
        public const float TooFarStepM = 0.25f;
        private int _steady;
        private float _backSince = -1f;
        public const int SteadyFrames = 2;
        public const float BackHoldS = 0.5f;
        public const double KeyStepPt = 8;

        internal void Arrange()
        {
            var cam = Camera.main;
            if (cam == null || Session == null || Session.MarkerSpawnRoot == null) return;
            var members = new List<WorldPiece>();
            var others = new List<WorldPiece>();
            WorldPiece anchor = null;
            foreach (var g in _groups.Values)
                foreach (var p in g.Pieces)
                {
                    if (p == null) continue;
                    var role = p.Role;
                    if (role == ArrangeRole.Member) members.Add(p);
                    else if (role == ArrangeRole.Anchor && p.RestPicture.HasValue && (anchor == null || p.Pinned && !anchor.Pinned || p.Pinned == anchor.Pinned && p.Order > anchor.Order)) anchor = p;
                    if (role == ArrangeRole.Obstacle || role == ArrangeRole.Anchor) others.Add(p);
                }
            members.Sort((a, b) => a.Order.CompareTo(b.Order));
            var f = ScreenFrame.Of(cam);
            var area = FreeArea(f);
            var obstacles = Rows(WorldRow.Side);
            if (_azu != null && _azu.Seen && _azu.Box.W > 0) obstacles.Add(new ScreenRect(_azu.Box.X, _azu.Box.Y, _azu.Box.W, _azu.Box.H));
            foreach (var v in _panels)
                if (v != null && v.Shown && !v.Docked && !v.Crowded && v.Box.W > 0) obstacles.Add(new ScreenRect(v.Box.X, v.Box.Y, v.Box.W, v.Box.H));
            var key = new System.Text.StringBuilder(f.W > f.H ? "w" : "t").Append(anchor != null ? anchor.Order : 0);
            var lead = anchor ?? (members.Count > 0 ? members[0] : null);
            var wall = lead != null ? lead.Wall : null;
            if (Arranged != null && Arranged.TooFar && wall != null) key.Append('~').Append(Math.Round(Mathf.Abs(Vector3.Dot(cam.transform.position - wall.position, wall.forward)) / TooFarStepM));
            foreach (var p in members) key.Append(',').Append(p.Order).Append(p.Pinned ? "p" : "");
            string set = key.ToString();
            Keyed(key.Append('|'), area);
            foreach (var o in obstacles) Keyed(key.Append(';'), o);
            var moved = new List<ScreenRect>();
            var movers = new List<WorldPiece>();
            foreach (var p in others)
                if (p != anchor && p.Laid is Rect r && r.width > 0)
                {
                    bool mover = p.Handled && !p.Carried && !p.Flying;
                    (mover ? moved : obstacles).Add(new ScreenRect(r.x, r.y, r.width, r.height));
                    if (mover) movers.Add(p);
                    key.Append('#').Append(p.Order);
                }
            string k = key.ToString();
            if (k != _seenKey) (_seenKey, _steady) = (k, 0);
            bool setChanged = !_arrangeKey.StartsWith(set + "|", StringComparison.Ordinal);
            if (++_steady < SteadyFrames && !setChanged || k == _arrangeKey) return;
            if (members.Count == 0)
            {
                (_arrangeKey, Arranged) = (k, null);
                return;
            }
            var mid = new ScreenPoint(area.L + area.W / 2, area.T + area.H / 2);
            var rank = WorldKeepRule.Values(members.ConvertAll(p => p.Facts), anchor != null);
            var input = new ArrangeInput
            {
                Area = area,
                Pieces = members.ConvertAll(p => p.ArrangeSize(cam, mid)),
                Obstacles = obstacles,
                Fixed = moved,
                Rank = rank,
                FixedRank = Never(WorldKeepRule.Values(movers.ConvertAll(p => p.Facts), true), movers),
                Near = members[WorldKeepRule.Hero(members.ConvertAll(p => p.Facts))].Near(cam, area),
                Shares = WorldClassResolver.ArrangeOf(World, App),
                PtPerCm = WorldSizeRule.DpPerCm,
                Gap = KitTheme.Number(WorldPiece.GapToken),
                Was = Arranged,
            };
            if (anchor != null && anchor.RestPicture is Rect pic) input.Anchor = new ScreenRect(pic.x, pic.y, pic.width, pic.height);
            Arrangement arr;
            if (k == _pendingKey && _pending != null) arr = _pending;
            else
            {
                arr = WorldArrangeRule.Of(input);
                if (!arr.Solved) return;
                if (arr.Relief != ArrangeRelief.None || input.Was == null)
                {
                    for (int i = 0; i < members.Count; i++)
                        if (arr.Slots[i] is ArrangeSlot s) input.Pieces[i] = members[i].ArrangeSize(cam, new ScreenPoint(s.Rect.L + s.Rect.W / 2, s.Rect.T + s.Rect.H / 2));
                    var again = WorldArrangeRule.Of(input);
                    if (again.Solved && again.Back.Count <= arr.Back.Count) arr = again;
                }
                (_pendingKey, _pending) = (k, arr);
            }
            if (arr.Back.Count == 0) _backSince = -1f;
            else if (_backSince < 0f) _backSince = Time.unscaledTime;
            if (_backSince >= 0f && Time.unscaledTime - _backSince < BackHoldS) return;
            _backSince = -1f;
            var before = Arranged;
            (_arrangeKey, Arranged) = (k, arr);
            for (int i = 0; i < members.Count; i++)
                if (!(arr.Slots[i] is ArrangeSlot now && before?.Of(input.Pieces[i].Id) is ArrangeSlot was && now.Rect.Equals(was.Rect))) members[i].ArrangeTo(arr.Slots[i]);
            foreach (int i in arr.Back) members[i].Return();
            foreach (int i in arr.FixedBack) movers[i].Return();
        }

        private static List<double> Never(List<double> rank, List<WorldPiece> pieces)
        {
            for (int i = 0; i < rank.Count; i++) if (pieces[i].Pinned) rank[i] = double.PositiveInfinity;
            return rank;
        }

        private static void Keyed(System.Text.StringBuilder key, ScreenRect r) =>
            key.Append(Math.Round(r.L / KeyStepPt)).Append(',').Append(Math.Round(r.T / KeyStepPt)).Append(',').Append(Math.Round(r.W / KeyStepPt)).Append(',').Append(Math.Round(r.H / KeyStepPt));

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
            if (Session != null) Session.UseMarkerCm(WorldClassResolver.MarkerCmOf(World, App));
        }

        public void Use(WorldDocument world) => Use(world, App);

        public float PanelCm => WorldClassResolver.PanelCmOf(World, App);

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

        public const string WorldDocumentName = "WorldAidsDocument";
        private UIDocument _worldDoc;

        public VisualElement WorldRoot()
        {
            UIDocument low = null;
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (doc == null || doc == _worldDoc || doc.panelSettings == null || doc.panelSettings.renderMode != PanelRenderMode.ScreenSpaceOverlay || doc.panelSettings.targetTexture != null) continue;
                if (doc.rootVisualElement == null || doc.rootVisualElement.panel == null) continue;
                if (low == null || doc.sortingOrder < low.sortingOrder || doc.sortingOrder == low.sortingOrder && string.CompareOrdinal(doc.name, low.name) < 0) low = doc;
            }
            if (low == null) return _worldDoc != null ? _worldDoc.rootVisualElement : null;
            if (_worldDoc == null)
            {
                var go = new GameObject(WorldDocumentName);
                go.transform.SetParent(transform, false);
                go.SetActive(false);
                _worldDoc = go.AddComponent<UIDocument>();
                _worldDoc.panelSettings = low.panelSettings;
                ScreenStack.Seat(_worldDoc, ScreenStackId.World);
                go.SetActive(true);
                var root = _worldDoc.rootVisualElement;
                root.pickingMode = PickingMode.Ignore;
                root.StretchToParentSize();
            }
            ThemeController.Apply(_worldDoc.rootVisualElement);
            return _worldDoc.rootVisualElement;
        }

        public List<Rect> ScreenObstacles() => Obstacles(true);

        internal List<Rect> Obstacles(bool plan)
        {
            var o = new List<Rect>();
            if (plan && _wallPlan?.Box is Rect seat) o.Add(seat);
            foreach (var role in new[] { WorldRow.Top, WorldRow.Bar, WorldRow.Dock, WorldRow.Side })
                foreach (var r in Rows(role)) o.Add(new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H));
            if (_azu != null && _azu.Seen && _azu.Box.W > 0) o.Add(new Rect((float)_azu.Box.X, (float)_azu.Box.Y, (float)_azu.Box.W, (float)_azu.Box.H));
            return o;
        }

        public static Rect OnScreenPx(Camera cam, Bounds box)
        {
            if (cam == null) return default;
            Vector3 lo = cam.WorldToScreenPoint(box.min), hi = cam.WorldToScreenPoint(box.max);
            return Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
        }

        public static (WorldFrame Frame, EdgeGuide Guide) Aim(Camera cam, Vector3[] corners, ScreenRect area)
        {
            var f = ScreenFrame.Of(cam);
            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            var seen = new ScreenPoint[4];
            for (int i = 0; i < 4; i++) seen[i] = WorldShowFrameRule.Project(corners[i], vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            var frame = WorldShowFrameRule.Of(seen, area);
            var c = frame.Toward;
            var g = EdgeGuideRule.Always(new ScreenPoint(c.X - area.L, c.Y - area.T, c.Behind), area.W, area.H);
            g.X += area.L;
            g.Y += area.T;
            return (frame, g);
        }

        public static Vector2 OnScreenPx(Camera cam, Vector3 at) => cam != null ? (Vector2)cam.WorldToScreenPoint(at) : default;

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
