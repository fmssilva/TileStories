// A laid piece: dock to spot and back; the visitor handles it.
// Leaves the dock and flies by WorldFlyRule (trail, printer tilt; spot on screen) or rests where the true angle from the free area's centre leaves it (EdgeGuideRule.Bearing; a corner zone = the corner), clear of the dock, the side rows and the Guide by the chevron's room (off screen, phone chevron at that angle; the visitor figure on the floor where StandingFlow says, FigureAt), outline + arrow while carried, one overlap snap, then corners + cue + haptic + celebrate (s20); a Float piece rests in its slot of the layer's gallery (WorldLayer.Arrange, WorldArrangeRule: its size, its depth layer, a glide when its slot changes; WorldItem: WidthM from its record's width_cm, Framed from its frame and kind); its bar (TsCommandRows world) under it by CommandRowsWidthRule; Return flies it back to its dock (no dock rect: the dock row, else the nearest edge), still counted by the budget and never touched until gone.
// Made by PlaceWorldGroup.Lay, ticked by WorldLayer's one pass after its PieceGestures; every decision is a rule's (SnapAidRule, WorldFlyRule, PieceTransformRule). LiftM: 1 cm off the wall plane. A press moved past the slop lifts a snapped piece, a tap opens its bar and its controls (PieceControlsView); snap party Full then Soft; the bar folds after --ts-duration-bar-hold (not under a screen reader), one open at a time, never on another piece (OnAnother: above the piece, else inside it). U-WC2-8g: a Pose (the aids' centre and size, the visitor's twist, tilt and size with magnets), re-snap only near the automatic pose, Reset (double tap, its button) flies it home, Close (X) flies it to its dock. U-WC2-8h: a Depth on the pose seats it off the wall (Seat; off the wall it stays in the room, never rested at the screen edge: PieceTransformRule.Guided), the move arrows (PieceGizmoView, Along: one axis, z with the depth and near limits), the body cut at the wall and its shadow (PictureQuadContent, the look read from the kit's tokens: Dress), the arrows close on a tap elsewhere or after gizmo_hide_s; WorldPiece.Tick is a profiler marker. U-WC2-8QA: a drag whose ray grazes the wall waits (PieceTransformRule.OnPlane); a re-snap after the first needs the place's magnet too (Resnaps); a turn is never a carry (BeginTurn lets go), so a piece turned back into its magnets re-snaps. U-WC2-8c: Follow (PieceFollow, SnapAidRule.Keep on its spot's share of the free area): the active, untouched snapped piece glides Away to the Guide rest, comes back by the settle flight with a Soft party; Stay, a moved or carried piece never follow; a lowered phone (WorldLayer.Lowered) still lets go, never brings it back, freezes it on the glass, no chevron; a place still in the area leaves by its nearest side (EdgeGuideRule.Nearest), the size eases with the flight, the chevron's room kept between the piece and the area's edge, a find with its place off rests it again; a moved piece is never pulled to the edge; a piece off the free area hides its bar. U-WC2-MARK: the body's draw order is the layer's (StackOf: on the wall while snapped and untouched, else floating), its seen quad (SeenQuad) tucks its place's medallion. U-WC2-DEPTH: floats start WorldDepth.FrontCm off the wall; WallCm (its body's distance from the wall) is the stack's key. U-WORLD-FACES: Wall = the face it stands in front of (its place's marker's, else the face nearest where it was let go, picked again after each carry; a new free piece the face its view ray hits; a free piece let go past a corner moves onto the face under the finger: Reface): every seat, body, drag plane and gizmo axis reads it. U-WC2-6: WorldItem.Fit (its place's box or its 3 points, WorldMatchRule) gives a fitted piece its spot's size and turn. U-WC2-SELECT-1: its facts for WorldKeepRule (Facts: Pinned (PinnedBy, from WorldItem.Pinned or pinned in place), Importance, Touched, Order, active, moved). U-MD10: Closed (the visitor's ✕), for an item page's piece; HoldsBar: its bar (the page's commands) open while it stands, never folded by time or another piece; KeptAway: faded while its page is full (WorldLayer.Refade). U-MD11: Opens (a printed piece: a tap opens its page instead of its bar, until a page holds it); the Over box on its seen rect (a page's time bar, caption); Gone: faded out, no touch.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Accessibility;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class WorldItem
    {
        public string Id = "";
        public string Owner = "";
        public string Entry = "";
        public Texture Picture;
        public MediaWorld World = new();
        public MediaKind Kind = MediaKind.Image;
        public bool Pinned;
        public int Importance;

        public const float DefaultWidthM = (float)(ArrangeShares.DefaultCm / 100.0);

        public GameObject Model;
        public ModelSize Size3D;
        public float MarkerM;
        public Action Release;
        public Func<(GameObject Model, Action Release)> Load;

        public static WorldItem Of(MediaRecord record, Texture picture) => record == null ? null : new WorldItem
        {
            Id = record.id ?? "", Picture = picture, World = record.world ?? new MediaWorld(), Kind = record.kind == MediaRecordKinds.Model ? MediaKind.Model : MediaKind.Image,
            Size3D = ModelSize.Largest(record.model?.size_m ?? 0f),
        };

        public bool IsModel => Kind == MediaKind.Model && Box.HasValue && (Model != null || Load != null);

        public float ModelScale => Box is Bounds b ? Object3DRule.Scale(Size3D, b, MarkerM) : 1f;

        public float WidthM => WorldMediaRule.WidthM(World);

        public bool Framed => WorldMediaRule.Framed(World, Kind == MediaKind.Model);

        public WorldMatch? Fit;

        public double Aspect => Picture != null && Picture.width > 0 ? (double)Picture.height / Picture.width : 0.75;

        public Bounds? Box;

        public Bounds? Shape => Kind == MediaKind.Model ? Box : null;

        public Vector2 SizeM => Fit is WorldMatch m ? WorldMatchRule.SizeM(m, Aspect, Shape) : IsModel ? Object3DRule.Face(Box.Value, ModelScale) : new(WidthM, (float)(WidthM * Aspect));

        public Vector3[] CornersOf(WorldMatch m) => WorldMatchRule.Corners(m, Aspect, Shape);

        public Quaternion Turn => Fit?.Rotation ?? Quaternion.identity;
    }

    public sealed class WorldPiece : MonoBehaviour
    {
        public const float LiftM = WorldDepth.LiftCm / 100f;
        public const string TickName = "WorldPiece.Tick";
        private static readonly ProfilerMarker TickMarker = new(TickName);
        private static WorldPiece _open;
        public static Func<bool> ScreenReader = ScreenReaderOn;
        public const string HoldToken = "--ts-duration-bar-hold";

        public static void ResetStaticState()
        {
            _open = null;
            ScreenReader = ScreenReaderOn;
        }

        private static bool ScreenReaderOn() => AssistiveSupport.isScreenReaderEnabled;

        private IPieceBody _body;
        private PlacingAidsView _view;
        private WorldLayer _layer;
        private Func<Vector3[]> _spot;
        private Vector3 _centre, _from, _grab;
        private Vector3? _floatAt;
        private Vector2 _home;
        private Vector2? _press;
        private float _travel;
        private double _barTouched = double.NegativeInfinity;
        private bool _barShown;
        private Rect? _origin, _returnTo;
        private FlyKind _kind;
        private FlyFrame _frame = new(1, 1, 0, 1, true, false);
        private double _flyS = -1;
        private float _scale = 1f, _grow = 1f, _grow0 = 1f, _rest = 1f, _trailFade, _pop = 1f;
        private bool _settle, _fromDock;
        private Action _unbudget;
        private PiecePose _pose = PiecePose.Auto, _raw = PiecePose.Auto, _turn0 = PiecePose.Auto;
        private PlacingAids _aids0;
        private PieceControlsView _controls;
        private PieceGizmoView _gizmo;
        private GizmoAxis _along;
        private Vector3 _alongCentre;
        private float _alongS0, _alongDepth0;
        private Vector2 _alongAt0;
        private double _gizmoAt = double.NegativeInfinity;
        private Vector2[] _quad;
        private readonly Vector3[] _corners = new Vector3[4];
        private readonly Vector2[] _seenQuad = new Vector2[4];
        private readonly List<WallPoint> _pieceOnWall = new(4), _spotOnWall = new(4);
        private HandlingLimits _limits;
        private int _limitsFrame = -1;
        private bool _alongPlane;
        private Vector2 _alongZ;
        private float _alongZPt;
        private bool _moved, _goHome, _resetting, _controlsOn, _coastTilt;
        private int _pulls = PieceTransformRule.PullAll & ~PieceTransformRule.PullPlace;
        private double _controlsAt = double.NegativeInfinity, _coastAt;
        private Vector2 _coastV, _lastDrag;
        private double _lastDragAt;
        private readonly PieceFollow _follow = new();
        private ArrangeSlot? _slot;
        private float _arrangeM, _arrange0, _arrange1;
        private bool _glide, _gliding;
        private readonly ScreenPoint[] _spotSeen = new ScreenPoint[4];

        public PlaceWorldGroup Group { get; private set; }
        public WorldItem Item { get; private set; }
        public PlacingAids Aids { get; set; }
        public WorldVerb Verb { get; private set; }
        public PlacingStep Step { get; private set; } = PlacingStep.Fly;
        public PlacingShow Showing { get; private set; }
        public double Overlap { get; private set; }
        public bool Carried { get; private set; }
        public bool IsSnapped { get; private set; }
        public bool Away => _follow.Away;
        public double SpotShare { get; private set; }
        public float Scale => _scale;
        public PlacingHold Hold => SnapAidRule.HoldOf(Aids, _layer != null ? WorldClassResolver.HoldOf(_layer.World, _layer.App) : PlacingHold.Follow);
        public bool Settling => _settle;
        public bool Returning { get; private set; }
        public bool Flying => _flyS >= 0 && !_frame.Done;
        public FlyKind Kind => _kind;
        public FlyFrame Flight => _frame;
        public Rect? Origin => _origin;
        public TsCommandRows Commands => _view.Commands;
        public Rect? BarRect { get; private set; }
        public bool BarInside { get; private set; }
        public bool Floating { get; set; }
        public bool SpotOnScreen { get; private set; }
        public Rect SeenRect { get; private set; }
        public Rect? RestRect { get; private set; }
        internal Rect? RestPicture { get; private set; }
        public EdgeSide RestSide { get; private set; }
        public EdgeBearing Bearing { get; private set; }
        public Rect Area { get; private set; }
        public Vector3 Centre => _centre;
        public PiecePose Pose => _pose;
        public PieceControlsView Controls => _controls;
        public PieceGizmoView Gizmo => _gizmo;
        public bool GizmoOpen => _gizmo != null && _gizmo.Open;
        public GizmoAxis Along => _along;
        public bool ControlsOpen => _controlsOn;
        public PlacingAids Handling => Camera.main != null && Camera.main.orthographic ? Aids.Flat() : Aids;
        public bool Handled => _moved || !_pose.IsAuto;
        public bool Held => _layer != null && _layer.Gestures.Held == this;
        public HandlingLimits Limits
        {
            get
            {
                var l = HandlingLimits.Default;
                if (_layer != null)
                {
                    if (_limitsFrame != Time.frameCount) (_limits, _limitsFrame) = (WorldClassResolver.HandlingOf(_layer.World, _layer.App), Time.frameCount);
                    l = _limits;
                }
                return Model != null ? l.ForModel : l;
            }
        }
        public PlacingAidsView View => _view;
        public PictureQuadContent Body => _body as PictureQuadContent;
        public Object3DContent Model => _body as Object3DContent;
        public IPieceBody Shape => _body;
        public Vector3[] Spot => _spot?.Invoke();
        public int Snaps { get; private set; }
        public SnapParty Party { get; private set; } = SnapParty.None;
        public bool BarOpen { get; private set; }
        public int Order { get; private set; }
        public int Touched { get; private set; }
        public string PinnedBy { get; private set; }
        public bool Pinned => PinnedBy != null;

        internal void Renew(int at) => Touched = at;

        internal void Pin(string owner) => PinnedBy = owner ?? "";

        internal void Unpin() => PinnedBy = null;

        internal KeepFacts Facts => new(Order, Item?.Importance ?? 0, Pinned, _layer != null && _layer.Active == this, Handled || Carried, Touched);

        public event Action<WorldPiece> Snapped;
        public event Action<WorldPiece> Closed;

        internal static WorldPiece Make(PlaceWorldGroup group, WorldLayer layer, WorldItem item, PlacingAids aids, Func<Vector3[]> spot, Rect? origin, FlyKind kind = FlyKind.Switch, Transform face = null)
        {
            var go = new GameObject("World piece " + item.Id);
            go.transform.SetParent(layer.Session.MarkerSpawnRoot, false);
            var piece = go.AddComponent<WorldPiece>();
            piece.Group = group;
            piece._layer = layer;
            piece.Item = item;
            piece.Aids = aids;
            piece._aids0 = aids;
            piece.Verb = WorldMediaRule.Verb(item.World);
            piece._spot = WorldMediaRule.Aided(piece.Verb) ? spot : null;
            int seenLayer = go.transform.parent.gameObject.layer;
            foreach (var m in layer.Session.SpawnedMarkers)
                if (m != null) { seenLayer = m.gameObject.layer; break; }
            if (item.IsModel && item.Model == null) (item.Model, item.Release) = item.Load();
            piece._body = item.IsModel && item.Model != null ? new Object3DContent(go.transform, seenLayer, item, item.SizeM) : new PictureQuadContent(go.transform, seenLayer, item.Picture, item.SizeM);
            piece._view = new PlacingAidsView(WorldLayers.Root(layer, WorldLayerId.WorldScreen), go.transform.parent, seenLayer);
            piece._view.Commands.Fold(true);
            piece._view.Commands.Unfolded += piece.OpenBar;
            piece._view.Commands.Touched += piece.TouchBar;
            piece._controls = new PieceControlsView(WorldLayers.Root(layer, WorldLayerId.WorldScreen), piece.Close, piece.ResetPose, piece.ToggleGizmo);
            piece._gizmo = new PieceGizmoView(go.transform, seenLayer, piece._controls.Host);
            piece._controls.SizeStarted += piece.BeginTurn;
            piece._controls.SizeDragged += piece.SizeBy;
            piece._controls.SizeEnded += piece.EndTurn;
            piece._kind = kind;
            piece._origin = origin;
            piece._fromDock = origin.HasValue && origin.Value.width > 0;
            if (item.Pinned) piece.PinnedBy = item.Owner ?? "";
            piece._unbudget = layer.Admit(piece.Verb, () => piece.Return(), item.Entry, () => piece.Facts);
            piece.Order = layer.NextOrder();
            var cam = Camera.main;
            piece._spotFace = face;
            var start = origin ?? new Rect(0, 0, 0, 0);
            piece._home = origin.HasValue || cam == null ? start.center : new Vector2((float)ScreenFrame.Of(cam).W / 2, (float)ScreenFrame.Of(cam).H * 0.75f);
            var faces = layer.Session.Faces;
            piece._wall = face != null || cam == null ? face : faces.Hit(RayAt(cam, piece._home));
            var wall = piece.Wall;
            piece._centre = cam != null ? WorldDepth.OnWall(cam.transform.position + cam.transform.forward * LookM, wall.position, wall.forward) : wall.position;
            if (cam != null) piece._centre = piece.Under(cam, piece._home);
            piece.Floating = piece._spot == null;
            layer.Touch(piece);
            return piece;
        }

        private void OnDisable() => Let();

        public IReadOnlyList<Vector2> SeenQuad => _quad;

        public bool OnTheWall => IsSnapped && !Carried && !Away && !Held && !Returning;

        public bool Holds(Vector2 pt) => _quad != null ? WorldStackRule.Inside(_quad, pt) : SeenRect.Contains(pt);

        private void OnDestroy()
        {
            if (_open == this) _open = null;
            _layer?.Gone(this);
            _unbudget?.Invoke();
            _unbudget = null;
            _body?.Dispose();
            _view?.Dispose();
            _controls?.Dispose();
            _gizmo?.Dispose();
        }

        public void Back()
        {
            if (this == null) return;
            Group?.Leave(this);
            Destroy(gameObject);
        }

        public void Return(Rect? to = null)
        {
            if (this == null || Returning) return;
            Returning = true;
            Unfreeze();
            Let();
            _returnTo = to ?? _origin ?? AwayRect();
            _controlsOn = false;
            _coastTilt = false;
            _gizmo.SetOpen(false, Time.unscaledTimeAsDouble);
            _along = GizmoAxis.None;
            _flyS = -1;
            _settle = false;
            Stays();
            Group?.Returned(this);
        }

        private Rect? AwayRect()
        {
            var cam = Camera.main;
            if (cam == null || _layer == null) return null;
            var f = ScreenFrame.Of(cam);
            var a = WorldFlyRule.Away(new ScreenRect(SeenRect.x, SeenRect.y, SeenRect.width, SeenRect.height), _layer.Rows(WorldRow.Dock), f.W, f.H);
            return new Rect((float)a.L, (float)a.T, (float)a.W, (float)a.H);
        }

        public double FlySeconds => WorldClassResolver.FlyOf(_kind, _layer != null ? _layer.World : null, _layer != null ? _layer.App : null);

        public bool Frozen => _glass.HasValue;
        public float Alpha => _alpha;

        public void Freeze()
        {
            Let();
            _follow.Float();
            Floating = true;
            if (BarOpen) FoldBar(false);
            var cam = Camera.main;
            var body = _body.Body.transform;
            if (cam != null) _glass = (cam.transform.InverseTransformPoint(body.position), Quaternion.Inverse(cam.transform.rotation) * body.rotation);
        }

        public void Fade(bool gone) => _alphaTo = gone ? 0f : 1f;

        public bool Gone => _alphaTo <= 0f;

        public bool KeptAway { get; set; }

        private bool Unfreeze()
        {
            _alphaTo = 1f;
            if (!_glass.HasValue) return false;
            _glass = null;
            _centre = Model != null ? Model.FaceAt : _body.Body.transform.position;
            return true;
        }

        private (Vector3 at, Quaternion turn)? _glass;
        private float _alpha = 1f, _alphaTo = 1f;

        private void StepAlpha()
        {
            if (Mathf.Approximately(_alpha, _alphaTo)) return;
            bool still = !UiMotion.Plays(_view.Host, MotionRule.Transition);
            _alpha = still ? _alphaTo : Mathf.MoveTowards(_alpha, _alphaTo, Time.unscaledDeltaTime / Mathf.Max(1e-3f, OffWallFlow.SettleS));
            _body.Alpha = _alpha;
        }

        private bool Still(Camera cam, Transform wall)
        {
            if (!_glass.HasValue && _alphaTo > 0f) return false;
            if (_glass.HasValue)
            {
                var c = cam.transform;
                _body.Body.transform.SetPositionAndRotation(c.TransformPoint(_glass.Value.at), c.rotation * _glass.Value.turn);
            }
            _controls.Show(default, default, false, false, false, false, false, false);
            _view.Show(default, null, null, EdgeSide.None, 0f, SeenRect, Area, null);
            _view.ShowWalk(default);
            _view.Bar(null);
            BarRect = null;
            return true;
        }

        private void Stays() => _follow.Stay();

        private bool Follows => SnapAidRule.Follows(Hold, Handled, _layer.Active == this);

        private double ShareOf(Camera cam, Vector3[] spot, ScreenRect area)
        {
            for (int i = 0; i < 4; i++) _spotSeen[i] = Seen(cam, spot[i]);
            return SnapAidRule.Share(_spotSeen, area);
        }

        private ScreenRect FreeArea(ScreenFrame frame) => _layer.FreeArea(frame);

        private void Keep(Camera cam, Vector3[] spot, ScreenRect area, bool lowered)
        {
            SpotShare = ShareOf(cam, spot, area);
            var act = _follow.Keep(SpotShare, !IsSnapped || Carried || _settle || Returning, Follows, Time.unscaledDeltaTime, WorldClassResolver.KeepOf(_layer.World, _layer.App), lowered);
            if (act == FollowAct.Leave) Leave();
            else if (act != FollowAct.None) ComeBack(act == FollowAct.Back);
        }

        private void Leave()
        {
            _follow.Leave(_scale);
            _flyS = -1;
        }

        private void ComeBack(bool party)
        {
            _follow.Back(party, _scale);
            _flyS = -1;
            _settle = true;
            Party = party ? SnapAidRule.Party(Snaps, SnapCause.Back) : SnapParty.None;
        }

        public void Find()
        {
            if (Unfreeze()) Floating = true;
            if (Floating && IsSnapped && _spot != null)
            {
                var cam = Camera.main;
                var spot = _spot.Invoke();
                bool off = cam != null && spot != null && _layer != null && Follows
                    && ShareOf(cam, spot, FreeArea(ScreenFrame.Of(cam))) + 1e-9 < WorldClassResolver.KeepOf(_layer.World, _layer.App).Back;
                if (off) Leave();
                else
                {
                    ComeBack(false);
                    Party = SnapAidRule.Party(Snaps, SnapCause.Found);
                }
            }
            Floating = _spot == null;
        }

        internal void Tick()
        {
            using var tick = TickMarker.Auto();
            var cam = Camera.main;
            if (cam == null || _layer == null || _layer.Session == null) return;
            var wall = Wall;
            if (!_view.Attached) _view.AttachTo(WorldLayers.Root(_layer, WorldLayerId.WorldScreen));
            if (!_controls.Attached) _controls.AttachTo(WorldLayers.Root(_layer, WorldLayerId.WorldScreen));
            var frame = ScreenFrame.Of(cam);
            var area = FreeArea(frame);
            if (Returning)
            {
                _controls.Show(default, default, false, false, false, false, false, false);
                ReturnTick(cam, wall);
                Dress(cam, wall);
                return;
            }
            StepAlpha();
            if (Still(cam, wall)) return;
            Coast();
            var clear = _layer.PieceClear(this);
            var keys = AppSettings.Service;
            bool lowered = _layer.Lowered;
            var aids = Aids.Seen(keys.Bool(WallRegistrations.Hints), keys.Bool(WallRegistrations.Pointers) && !lowered);
            var spot = Floating ? null : Spot;
            bool hasSpot = spot != null;
            if (hasSpot) RestRect = WithBar((Rect)(RestPicture = Bounds(cam, spot)));
            var spotCentre = hasSpot ? (spot[0] + spot[1] + spot[2] + spot[3]) / 4f : _centre;
            var seenSpot = Seen(cam, spotCentre);
            SpotOnScreen = hasSpot && !seenSpot.Behind && seenSpot.X >= area.L && seenSpot.X <= area.Right && seenSpot.Y >= area.T && seenSpot.Y <= area.Bottom;

            Overlap = hasSpot ? SnapAidRule.Overlap(OnWall(CornersNow(wall), _pieceOnWall), OnWall(spot, _spotOnWall)) : 0;
            if (hasSpot) Keep(cam, spot, area, lowered);
            var step = IsSnapped && hasSpot ? (Away ? PlacingStep.Guide : PlacingStep.Snapped) : SnapAidRule.Step(hasSpot, SpotOnScreen, Carried, PieceTransformRule.Resnaps(_pose, Vector3.Distance(_centre, spotCentre), Snaps > 0 && !_goHome, Limits) ? Overlap : 0, aids);
            if (_goHome && hasSpot && SpotOnScreen && !Carried) step = _flyS >= 0 && _frame.Done ? PlacingStep.Snapped : PlacingStep.Fly;
            if (!aids.Fly && step == PlacingStep.Fly) step = PlacingStep.Target;
            if (step == PlacingStep.Guide && (!PieceTransformRule.Guided(Depth) || Handled && !IsSnapped)) step = PlacingStep.Target;
            if (step == PlacingStep.Snapped && !IsSnapped && Flying) step = PlacingStep.Fly;
            Step = step;

            RestSide = EdgeSide.None;
            Bearing = default;
            Area = new Rect((float)area.L, (float)area.T, (float)area.W, (float)area.H);
            float scale = Away ? _scale : 1f;
            if (step == PlacingStep.Float && _spot == null && !Carried)
            {
                if (_slot.HasValue || _floatAt.HasValue || Role != ArrangeRole.Member)
                {
                    _floatAt ??= FloatSpot(cam, wall);
                    FlyTo(_floatAt.Value, true);
                }
            }
            else if (step == PlacingStep.Fly) FlyTo(spotCentre);
            else if (!_settle && !_follow.Leaving) Landed();
            if (step == PlacingStep.Guide && !Carried && area.W > 0 && area.H > 0)
            {
                var bearing = Away ? EdgeGuideRule.Nearest(seenSpot, area) : EdgeGuideRule.Bearing(seenSpot, area);
                Bearing = bearing;
                RestSide = bearing.Side;
            }
            if (Away && _follow.RestPt.HasValue && lowered && !_follow.Leaving) _centre = Under(cam, _follow.RestPt.Value);
            else if (step == PlacingStep.Guide && !Carried && Bearing.Off)
            {
                var bearing = Bearing;
                var size = SeenSize(cam, wall) / _scale;
                float restScale = (float)SnapAidRule.RestScale(size.x, size.y, area);
                size *= restScale;
                double bar = BarRect is Rect b && !BarInside ? b.height : 0f, reach = WorldLayer.Gap + EdgeIndicatorView.AngleReach;
                var dir = EdgeIndicatorView.Direction((float)bearing.Deg);
                double l = dir.x < -0.3f ? reach : 0, r = dir.x > 0.3f ? reach : 0, t = dir.y < -0.3f ? reach : 0, d = dir.y > 0.3f ? reach + bar : 0;
                var room = new ScreenRect(area.L + l, area.T + t, Math.Max(size.x, area.W - l - r), Math.Max(size.y, area.H - t - d));
                var rest = SnapAidRule.Rest(RestSide, EdgeGuideRule.Along(bearing, room), size.x, size.y, room, clear, reach + bar);
                var at = new Vector2((float)(rest.L + rest.W / 2), (float)(rest.T + rest.H / 2)) - Skew(cam, wall);
                var target = Under(cam, at);
                if (Away) _follow.RestPt = at;
                if (_follow.Leaving)
                {
                    FlyTo(target);
                    scale = Mathf.Lerp(_follow.ScaleFrom, restScale, (float)_frame.Ease);
                    if (_frame.Done) { _follow.Leaving = false; Landed(); }
                }
                else
                {
                    _centre = target;
                    scale = restScale;
                }
            }
            if (step == PlacingStep.Snapped && !IsSnapped) Snap(spotCentre);
            if (!Flying && !Carried && (HoldsBar ? !BarOpen : step == PlacingStep.Float && !_barShown)) OpenBar();
            if (BarOpen && !HoldsBar && !Carried && SnapAidRule.BarFolds(Time.unscaledTimeAsDouble - _barTouched, KitTheme.Number(HoldToken), ScreenReader())) FoldBar();
            if (IsSnapped && _settle && hasSpot)
            {
                FlyTo(spotCentre);
                if (_follow.EaseBack) scale = Mathf.Lerp(_follow.ScaleFrom, 1f, (float)_frame.Ease);
                if (_frame.Done)
                {
                    _settle = _follow.EaseBack = false;
                    _flyS = -1;
                    scale = 1f;
                    if (_follow.Backing) Celebrate(cam);
                    _follow.Backing = false;
                }
            }
            else if (IsSnapped && !Away) _centre = spotCentre;
            if (!Mathf.Approximately(scale, _scale))
            {
                _scale = scale;
                Resize();
            }

            Stand3D(cam, wall);
            _body.Place(Seat(wall) - wall.forward * LiftM, Rotation(wall, Flying ? (float)(WorldFlyRule.TiltDeg * _frame.Tilt) : 0f), wall);
            Dress(cam, wall);
            _quad ??= new Vector2[4];
            QuadInto(cam, CornersNow(wall), _quad);
            if (Model != null) SeenOf3D(cam, _quad);
            SeenRect = BoundsOf(_quad);
            DrawTrail();
            PlaceBar(frame, area);
            _view.Cover(Flying || Carried || SeenRect.width <= 0 ? null : SeenRect);
            ShowControls(Area);
            var show = SnapAidRule.Show(step, Carried, aids);
            Showing = show;
            Vector2[] quad = hasSpot ? Quad(cam, spot) : null;
            List<Vector2> arrow = null;
            if (show.Arrow)
            {
                arrow = new List<Vector2>();
                foreach (var p in SnapAidRule.Arrow(new ScreenPoint(SeenRect.center.x, SeenRect.center.y), seenSpot)) arrow.Add(new Vector2((float)p.X, (float)p.Y));
            }
            var avoid = _layer.ScreenObstacles();
            _view.Show(show, quad, arrow, RestSide, (float)Bearing.Deg, SeenRect, Area, avoid);
            _view.ShowWalk(FigureAt(cam, wall));
        }

        private void FlyTo(Vector3 target, bool toSlot = false)
        {
            var cam = Camera.main;
            if (_flyS < 0)
            {
                _flyS = 0;
                if (!toSlot) (_arrange0, _arrange1) = (_arrangeM, 0f);
                _from = _centre;
                _grow0 = _grow;
                _gliding = _glide;
                _glide = false;
                if (_fromDock && cam != null)
                {
                    float seenW = SeenSize(cam, Wall).x / Mathf.Max(1e-4f, _grow);
                    _grow0 = seenW > 1f ? Mathf.Clamp(_origin.Value.width / seenW, 0.05f, 1f) : 1f;
                }
                _fromDock = false;
            }
            else _flyS += Time.unscaledDeltaTime;
            var kind = _gliding ? FlyKind.Switch : _kind;
            var frame = WorldFlyRule.Frame(_flyS, _gliding ? GlideSeconds : FlySeconds, !UiMotion.Plays(_view.Host, MotionRule.Transition), kind);
            _frame = _gliding ? new FlyFrame(frame.T, frame.Ease, 0, frame.Grow, frame.Done, false) : frame;
            _centre = Vector3.Lerp(_from, target, (float)_frame.Ease);
            _arrangeM = Mathf.Lerp(_arrange0, _arrange1, (float)_frame.Ease);
            Grow(Mathf.Lerp(_grow0, _rest, (float)_frame.Grow));
        }

        private double GlideSeconds => WorldClassResolver.FlyOf(FlyKind.Switch, _layer != null ? _layer.World : null, _layer != null ? _layer.App : null);

        private void Landed()
        {
            if (_flyS < 0) return;
            _flyS = -1;
            _gliding = false;
            _frame = new FlyFrame(1, 1, 0, 1, true, false);
            Grow(_rest);
        }

        private void Grow(float g)
        {
            if (Mathf.Approximately(g, _grow)) return;
            _grow = g;
            Resize();
        }

        private void Resize() => _body.Size(Item.SizeM * (_scale * _grow * _pop * _pose.Scale * _class3D));

        private float _class3D = 1f, _yaw;
        private double _spinS;

        private void Stand3D(Camera cam, Transform wall)
        {
            var model = Model;
            if (model == null) return;
            bool pinned = IsSnapped && !Carried && !Away && !Flying && !_settle && _pose.IsAuto && Item.Fit.HasValue;
            model.Pin = pinned ? (wall, Item.Fit.Value) : null;
            float cls = Class3D(cam, wall, pinned);
            if (Mathf.Abs(cls - _class3D) > 0.01f) { _class3D = cls; Resize(); }
            bool floats = Verb == WorldVerb.Float;
            if (!floats || Handled || Carried) { model.Yaw = _yaw; return; }
            var cls3 = WorldClassResolver.Of(WorldClasses.Object3D, null, _layer.World, _layer.App);
            var eye = Quaternion.Inverse(Rotation(wall)) * (cam.transform.position - Seat(wall));
            float view = Object3DRule.ViewYaw(eye, cls3?.TurnCap ?? 0);
            bool spins = Object3DRule.Spins(floats, Handled, UiMotion.Plays(_controls.Host, MotionRule.AmbientLoop) && !Flying);
            if (spins) _spinS += Time.unscaledDeltaTime;
            _yaw = view + Object3DRule.SpinDeg(_spinS, KitTheme.Number(Object3DRule.LapToken));
            model.Yaw = _yaw;
        }

        private float Class3D(Camera cam, Transform wall, bool pinned = false)
        {
            if (Model == null || pinned || Item.Box is not Bounds box || cam == null) return 1f;
            var f = ScreenFrame.Of(cam);
            double longPt = Mathf.Max(box.size.x, box.size.y) * Item.ModelScale * PtPerM(cam, wall);
            return (float)Object3DRule.ClassScale(longPt, Math.Min(f.W, f.H), WorldClassResolver.Of(WorldClasses.Object3D, null, _layer.World, _layer.App));
        }

        private void SeenOf3D(Camera cam, Vector2[] quad)
        {
            var c = Model.Corners8();
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var w in c)
            {
                var p = Seen(cam, w);
                x0 = Mathf.Min(x0, (float)p.X); x1 = Mathf.Max(x1, (float)p.X);
                y0 = Mathf.Min(y0, (float)p.Y); y1 = Mathf.Max(y1, (float)p.Y);
            }
            (quad[0], quad[1], quad[2], quad[3]) = (new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1));
        }

        private Quaternion Rotation(Transform wall, float flyTiltDeg = 0f) => wall.rotation * Item.Turn * _pose.Turn * Quaternion.AngleAxis(flyTiltDeg, Vector3.forward);

        private void ReturnTick(Camera cam, Transform wall)
        {
            var to = _returnTo;
            if (_flyS < 0)
            {
                _flyS = 0;
                _from = _centre;
                float seenW = SeenSize(cam, wall).x / Mathf.Max(1e-4f, _grow);
                _grow0 = to.HasValue && seenW > 1f ? Mathf.Clamp(to.Value.width / seenW, 0.05f, 1f) : 1f;
                _view.Show(default, null, null, EdgeSide.None, 0f, SeenRect, Area, null);
                _view.ShowWalk(default);
                _view.Bar(null);
                BarRect = null;
            }
            else _flyS += Time.unscaledDeltaTime;
            _frame = WorldFlyRule.Frame(_flyS, FlySeconds, !UiMotion.Plays(_view.Host, MotionRule.Transition), _kind);
            var target = to.HasValue ? Under(cam, to.Value.center) : _from;
            _centre = Vector3.Lerp(_from, target, (float)_frame.Ease);
            Grow(Mathf.Lerp(_rest, _grow0, (float)_frame.Ease));
            _body.Place(Seat(wall) - wall.forward * LiftM, Rotation(wall, (float)(WorldFlyRule.TiltDeg * (_kind == FlyKind.Print ? _frame.Ease : 0))), wall);
            SeenRect = Bounds(cam, CornersNow(wall));
            DrawTrail();
            if (_frame.Done) Back();
        }

        private void DrawTrail()
        {
            var trail = _view.Trail;
            if ((Flying || Returning) && _frame.Trail)
            {
                trail.Fade = 1f;
                trail.Add(SeenRect.center);
                _trailFade = 1f;
                return;
            }
            if (_trailFade <= 0f) return;
            bool plays = UiMotion.Plays(_view.Host, MotionRule.Transition);
            _trailFade = plays ? Mathf.Max(0f, _trailFade - Time.unscaledDeltaTime / Mathf.Max(0.05f, (float)FlySeconds)) : 0f;
            if (_trailFade > 0f) trail.Fade = _trailFade;
            else trail.Clear();
        }

        private void PlaceBar(ScreenFrame frame, ScreenRect area)
        {
            int n = _view.Buttons;
            if (n == 0 || Flying || Carried || SeenRect.width <= 0 || area.W <= 0 || !SeenRect.Overlaps(new Rect((float)area.L, (float)area.T, (float)area.W, (float)area.H)))
            {
                BarRect = null;
                _view.Bar(null);
                return;
            }
            double target = KitTheme.Number(TouchToken), gap = KitTheme.Number(GapToken);
            _view.Commands.FitTo((float)Math.Min(area.W, frame.W * CommandRowsWidthRule.MaxShare), (float)gap);
            float h = BarHeight();
            var (bar, inside) = CommandRowsWidthRule.Of(new ScreenRect(SeenRect.x, SeenRect.y, SeenRect.width, SeenRect.height), n, target, gap, h, frame.W, area, gap,
                _view.ButtonsWidth + (n + 1) * gap);
            if (!inside && OnAnother(bar))
            {
                var above = new ScreenRect(bar.L, SeenRect.yMin - gap - h, bar.W, h);
                (bar, inside) = above.T >= area.T && !OnAnother(above) ? (above, false) : (new ScreenRect(bar.L, SeenRect.yMax - gap - h, bar.W, h), true);
            }
            BarRect = new Rect((float)bar.L, (float)bar.T, (float)bar.W, (float)bar.H);
            BarInside = inside;
            _view.Bar(BarRect);
        }

        private bool OnAnother(ScreenRect bar)
        {
            if (_layer == null) return false;
            var r = new Rect((float)bar.L, (float)bar.T, (float)bar.W, (float)bar.H);
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && p != this && !p.Returning && p.SeenRect.width > 0 && p.SeenRect.Overlaps(r)) return true;
            return false;
        }

        private Rect WithBar(Rect piece)
        {
            int n = _view.Buttons;
            if (n == 0) return piece;
            double gap = KitTheme.Number(GapToken);
            float w = Mathf.Max(piece.width, (float)CommandRowsWidthRule.Min(n, KitTheme.Number(TouchToken), gap));
            return new Rect(piece.center.x - w / 2, piece.y, w, piece.height + (float)gap + BarHeight());
        }

        private float BarHeight()
        {
            float h = _view.Commands.resolvedStyle.height;
            return float.IsNaN(h) || h < 1f ? (float)KitTheme.Number(TouchToken) : h;
        }

        public const string TouchToken = "--ts-touch-target", GapToken = "--ts-space-2";

        private Vector3 FloatSpot(Camera cam, Transform wall)
        {
            _arrange0 = _arrangeM;
            if (_slot is not ArrangeSlot slot)
            {
                _arrange1 = Item.World.depth >= 0f || Model != null ? WorldDepth.FloatM(0, WorldDepth.FrontOf(Item.World.depth)) : _arrangeM;
                RestRect = null;
                return _centre;
            }
            _arrange1 = WorldDepth.FloatM(slot.DepthCm, WorldDepth.FrontOf(Item.World.depth));
            var r = slot.Rect;
            var target = Under(cam, new Vector2((float)(r.L + r.W / 2), (float)(r.T + r.H / 2)), Depth + _arrange1);
            float seen = Bounds(cam, CornersAt(wall, target - wall.forward * (Depth + _arrange1), Item.SizeM * (_scale * _pose.Scale * Class3D(cam, wall)))).height;
            _rest = seen > 1f ? (float)(r.H / seen) : (float)slot.Scale;
            RestRect = WithBar(new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H));
            return target;
        }

        internal ArrangeRole Role => WorldArrangeRule.RoleOf(Returning, Handled || Carried, _spot != null, IsSnapped);

        internal ArrangePiece ArrangeSize(Camera cam, ScreenPoint pt)
        {
            var wall = Wall;
            var at = Under(cam, new Vector2((float)pt.X, (float)pt.Y), Depth) - wall.forward * Depth;
            var size = Bounds(cam, CornersAt(wall, at, Item.SizeM * (_scale * _pose.Scale * Class3D(cam, wall)))).size;
            return new ArrangePiece(Item.Id + "#" + Order, size.x, size.y);
        }

        internal ScreenPoint Near(Camera cam, ScreenRect area)
        {
            if (_layer != null && Group != null)
                foreach (var m in _layer.Session.SpawnedMarkers)
                    if (m != null && m.PoiId == Group.PoiId)
                    {
                        var p = Seen(cam, m.UndisplacedWorldPosition);
                        if (!p.Behind) return new ScreenPoint(p.X, p.Y);
                        break;
                    }
            return new ScreenPoint(area.L + area.W / 2, area.T);
        }

        internal void ArrangeTo(ArrangeSlot? slot)
        {
            _slot = slot;
            if (!_floatAt.HasValue) return;
            _floatAt = null;
            _glide = true;
            _flyS = -1;
        }

        public ArrangeSlot? Slot => _slot;

        public float ArrangeDepth => _arrangeM;

        internal Rect? Laid => SeenRect.width <= 0 || Returning ? null : BarRect is Rect b && !BarInside
            ? Rect.MinMaxRect(Mathf.Min(SeenRect.xMin, b.xMin), Mathf.Min(SeenRect.yMin, b.yMin), Mathf.Max(SeenRect.xMax, b.xMax), Mathf.Max(SeenRect.yMax, b.yMax)) : SeenRect;

        private void Snap(Vector3 spotCentre)
        {
            Landed();
            IsSnapped = true;
            Floating = false;
            Let();
            _centre = spotCentre;
            (_arrangeM, _arrange0, _arrange1, _slot) = (0f, 0f, 0f, null);
            Party = SnapAidRule.Party(Snaps, _resetting ? SnapCause.Reset : SnapCause.Placed);
            _resetting = _goHome = _moved = false;
            _raw = _pose = PiecePose.Auto;
            _pulls = PieceTransformRule.PullAll;
            Snaps++;
            Stays();
            Celebrate(Camera.main);
            OpenBar();
            Group?.Arrived(this);
            Snapped?.Invoke(this);
        }

        private void Celebrate(Camera cam) => _view.Celebrate(CelebrateTarget(cam), Party, Aids.Celebrate);

        public HelperTarget CelebrateTarget(Camera cam)
        {
            var spot = Spot;
            bool seen = cam != null && spot != null;
            return new HelperTarget
            {
                Anchor = seen ? Bounds(cam, spot) : SeenRect,
                Corners = seen ? (Vector3[])spot.Clone() : null,
                ToPt = seen ? v => { var p = Seen(cam, v); return new Vector2((float)p.X, (float)p.Y); } : null,
                Settle = s => { _pop = s; Resize(); },
            };
        }

        private void Let()
        {
            if (Carried && _spotFace == null && _dragRay.HasValue) Reface(_layer.Session.Faces.Hit(_dragRay.Value), _dragRay.Value);
            _dragRay = null;
            _press = null;
            Carried = false;
        }

        private Ray? _dragRay;

        private void Reface(Transform face, Ray ray)
        {
            if (face == null || face == _wall) return;
            _wall = face;
            _centre = new Plane(face.forward, face.position).Raycast(ray, out float d) && d > 0f ? ray.GetPoint(d) : WorldDepth.OnWall(_centre, face.position, face.forward);
            if (_spot == null) _floatAt = _centre;
            _grab = Vector3.zero;
            Wake();
        }

        private Transform _wall, _spotFace;

        private const float LookM = 1.5f;

        public Transform Wall => _wall != null ? _wall : (_wall = _spotFace != null ? _spotFace : _layer.Session.Faces.Near(_centre));

        public bool HoldsBar { get; set; }

        public Action<WorldPiece> Opens { get; set; }

        public void OpenBar()
        {
            _layer?.Touch(this);
            if (_open != null && _open != this && _open.BarOpen && !_open.HoldsBar) _open.FoldBar(false);
            _open = this;
            BarOpen = _barShown = true;
            _barTouched = Time.unscaledTimeAsDouble;
            _view.Commands.Fold(false);
        }

        public void FoldBar(bool animate = true)
        {
            BarOpen = false;
            if (_open == this) _open = null;
            _view.Commands.Fold(true, animate);
        }

        private void TouchBar() => _barTouched = Time.unscaledTimeAsDouble;

        private void Pick(Camera cam, Vector2 at)
        {
            Carried = true;
            Floating = false;
            _grab = _centre - Under(cam, at, SeatDepth);
            Landed();
        }

        private void Lift()
        {
            IsSnapped = false;
            _settle = false;
            Stays();
            Aids = Aids.Carried();
            FoldBar(false);
            Group?.Lifted(this);
        }

        internal void Press(Camera cam, Vector2 at)
        {
            _press = at;
            _travel = 0f;
            _coastTilt = false;
            _layer?.Touch(this);
            Wake();
            if (!IsSnapped && Aids.Can(PieceHandle.Move)) Pick(cam, at);
        }

        internal void DragTo(Camera cam, Vector2 at)
        {
            if (!_press.HasValue) return;
            _travel = Mathf.Max(_travel, Vector2.Distance(at, _press.Value));
            Wake();
            if (!Aids.Can(PieceHandle.Move)) return;
            if (IsSnapped && SnapAidRule.Lifts(at.x - _press.Value.x, at.y - _press.Value.y))
            {
                Lift();
                Pick(cam, _press.Value);
            }
            if (!Carried) return;
            if (SnapAidRule.Lifts(_travel, 0)) { _moved = true; _goHome = false; }
            var wall = Wall;
            _dragRay = RayAt(cam, at);
            if (!PieceTransformRule.OnPlane(RayAt(cam, at), wall.forward)) return;
            float depth = SeatDepth;
            var c = (Hits(cam, at, depth, out var under) ? under + _grab : PieceTransformRule.PastPlane(RayAt(cam, at), Seat(wall), wall.forward, wall.right, (float)Limits.NearM) + wall.forward * depth);
            c = PieceTransformRule.OffNear(c - wall.forward * depth, cam.transform.position, wall.forward, wall.right, (float)Limits.NearM) + wall.forward * depth;
            var spot = Floating ? null : Spot;
            bool pulled = false;
            if (spot != null)
            {
                var home = (spot[0] + spot[1] + spot[2] + spot[3]) / 4f;
                pulled = _pose.IsAuto && PieceTransformRule.PullsPlace(Vector3.Distance(c, home), Limits);
                if (pulled) c = home;
            }
            _pulls = (_pulls & ~PieceTransformRule.PullPlace) | (pulled ? PieceTransformRule.PullPlace : 0);
            _centre = c;
            _home = at;
            if (_spot == null) { _floatAt = _centre; RestRect = null; }
        }

        internal void Regrab(Camera cam, Vector2 at)
        {
            _press ??= at;
            if (Carried) _grab = _centre - Under(cam, at, SeatDepth);
        }

        internal bool Release()
        {
            bool tap = !SnapAidRule.Lifts(_travel, 0);
            Let();
            if (tap && Opens != null && !HoldsBar) Opens(this);
            else if (tap)
            {
                OpenBar();
                _controlsOn = true;
            }
            Wake();
            return tap;
        }

        internal void BeginTurn()
        {
            Let();
            _turn0 = _raw;
            _coastTilt = false;
            _lastDrag = Vector2.zero;
            _lastDragAt = Time.unscaledTimeAsDouble;
            Wake();
        }

        internal void TurnSize(double span0, double span)
        {
            var cam = Camera.main;
            var wall = _layer != null && _layer.Session != null ? Wall : null;
            double seen = 0;
            if (cam != null && wall != null)
            {
                var flat = wall.rotation * PieceTransformRule.Untilted(_pose).Turn;
                var size = _body.SizeM / Mathf.Max(1e-4f, _pose.Scale);
                Vector3 r = flat * Vector3.right * (size.x / 2f), u = flat * Vector3.up * (size.y / 2f);
                var seat = Seat(wall);
                var at1 = Bounds(cam, new[] { seat - r + u, seat + r + u, seat + r - u, seat - r - u });
                seen = Mathf.Min(at1.width, at1.height);
            }
            Turn(_raw.With(scale: PieceTransformRule.Size(_turn0.Scale, span0, span, Limits, seen, KitTheme.Number(TouchToken))));
        }

        internal void TurnTwist(float deg) => Turn(_raw.With(twist: PieceTransformRule.Twist(_turn0.Twist, deg)));

        internal void TurnTilt(Vector2 dragM)
        {
            double now = Time.unscaledTimeAsDouble, dt = now - _lastDragAt;
            if (dragM != _lastDrag && dt > 1e-4)
            {
                _coastV = (dragM - _lastDrag) / (float)dt;
                (_lastDrag, _lastDragAt) = (dragM, now);
            }
            Turn(_raw.With(tilt: PieceTransformRule.Tilt(_turn0.Tilt, dragM, Limits)));
        }

        internal void EndTurn()
        {
            _coastTilt = _lastDrag != Vector2.zero && Time.unscaledTimeAsDouble - _lastDragAt < 0.15 && UiMotion.Plays(_view.Host, MotionRule.Transition);
            _coastAt = Time.unscaledTimeAsDouble;
            _lastDrag = Vector2.zero;
            Wake();
        }

        private void SizeBy(Vector2 from, Vector2 to)
        {
            var c = SeenRect.center;
            TurnSize(Vector2.Distance(from, c), Vector2.Distance(to, c));
        }

        private void Coast()
        {
            if (!_coastTilt) return;
            var l = Limits;
            double k = PieceTransformRule.Coast(1, Time.unscaledTimeAsDouble - _coastAt, l.InertiaS, !UiMotion.Plays(_view.Host, MotionRule.Transition));
            if (k <= 0) { _coastTilt = false; return; }
            Turn(_raw.With(tilt: PieceTransformRule.Tilt(_raw.Tilt, _coastV * (float)(k * Time.unscaledDeltaTime), l)));
        }

        private void Turn(PiecePose raw)
        {
            var l = Limits;
            _raw = raw;
            Pull((_pulls & PieceTransformRule.PullPlace) | PieceTransformRule.Pulls(raw, l));
            var shown = PieceTransformRule.Magnet(raw, l);
            if (!shown.IsAuto && IsSnapped) Lift();
            if (!shown.IsAuto) _goHome = false;
            bool resize = !Mathf.Approximately(shown.Scale, _pose.Scale);
            _pose = shown;
            if (resize) Resize();
            Wake();
        }

        public void SetPose(PiecePose raw)
        {
            _turn0 = _raw;
            Turn(Handling.Can(PieceHandle.Tilt) ? raw : raw.With(tilt: Quaternion.identity));
            ShowTheControls();
        }

        private void Pull(int pulls)
        {
            if (PieceTransformRule.Entered(_pulls, pulls)) UiCueService.Haptic(UiCueRule.SnapHint, HapticKind.Light);
            _pulls = pulls;
        }

        private void Wake() => _controlsAt = Time.unscaledTimeAsDouble;

        public void ShowTheControls()
        {
            _controlsOn = true;
            Wake();
        }

        public bool HideControls()
        {
            if (!_controlsOn) return false;
            _controlsOn = false;
            return true;
        }

        private void ShowControls(Rect area)
        {
            bool held = Held;
            if (held || GizmoOpen) Wake();
            if (_controlsOn && !held && Time.unscaledTimeAsDouble - _controlsAt >= Limits.HideS) _controlsOn = false;
            bool on = _controlsOn && !Flying;
            _controls.Show(SeenRect, area, on, Handled && !Flying && !_goHome, held, Aids.Can(PieceHandle.Close), Aids.Can(PieceHandle.Size), Aids.Can(PieceHandle.Reset), Aids.Can(PieceHandle.Move), GizmoOpen);
        }

        public void ResetPose()
        {
            if (this == null || Returning || !Handled) return;
            var before = (_raw, _pose, _centre, _moved, IsSnapped, Aids, _floatAt, _pulls, _goHome, _resetting);
            _raw = _pose = PiecePose.Auto;
            _pulls = PieceTransformRule.PullAll;
            _coastTilt = false;
            _gizmoAt = Time.unscaledTimeAsDouble;
            Resize();
            Let();
            _moved = false;
            Aids = _aids0;
            _floatAt = null;
            _flyS = -1;
            var spot = !Floating ? Spot : null;
            if (spot != null)
            {
                IsSnapped = false;
                _resetting = true;
                if (SpotOnScreen && Aids.Fly) _goHome = true;
                else Snap((spot[0] + spot[1] + spot[2] + spot[3]) / 4f);
            }
            _layer?.PieceReset(this, () =>
            {
                if (this == null || Returning) return;
                (_raw, _pose, _centre, _moved, IsSnapped, Aids, _floatAt, _pulls, _goHome, _resetting) = before;
                _flyS = -1;
                Resize();
                if (!IsSnapped && _spot != null) Group?.Lifted(this);
            });
        }

        public void Close()
        {
            if (this == null || Returning) return;
            if (Group != null) Group.Close(this);
            else Return();
            Closed?.Invoke(this);
        }

        public const string GizmoAlphaToken = "--ts-cmp-gizmo-alpha", GhostToken = "--ts-cmp-piece-ghost", DashToken = "--ts-space-2", GapToken2 = "--ts-space-1";

        private void Dress(Camera cam, Transform wall)
        {
            double now = Time.unscaledTimeAsDouble;
            if (GizmoOpen && !Held && !Returning && now - _gizmoAt >= Limits.GizmoHideS) CloseGizmo();
            float ptPerM = PieceTransformRule.Step(PtPerM(cam, wall));
            ThemeController.TryResolverFor(_controls.Host, out var theme);
            Color Ink(string token) => theme != null && theme.TryColour(token, out var c) ? c : Color.clear;
            float Px(string token, float or) => theme != null && theme.TryPixels(token, out float v) ? v : or;
            float m(float pt) => pt / Mathf.Max(1e-3f, ptPerM);
            var look = new PieceLook(KitTheme.Number(GhostToken), Ink(LineRule.Dash), m(Px(DashToken, 8f)), m(Px(GapToken2, 4f)), m(Px(LineRule.DividerWidth, 2f)), Ink(LineRule.Shadow));
            var seat = _layer.StackOf(this);
            _body.Stack(seat.Id, seat.Cm, seat.Rank);
            _body.Cut(wall, cam.transform.position, look);
            float depth = Returning || Flying ? 0f : SeatDepth;
            if (Model != null && Verb == WorldVerb.Float && !Returning && !Flying) depth = Mathf.Max(depth, WorldDepth.FrontOf(Item.World.depth) / 100f);
            _body.Shade(wall, _centre, wall.rotation * Quaternion.AngleAxis(_pose.Twist, Vector3.forward), depth, look.Shadow);
            bool motion = UiMotion.Plays(_controls.Host, MotionRule.Cue);
            _body.Frame(new PieceFrameAsk(Item != null && Item.Framed, _layer.Active == this, ptPerM, now, PieceFrameRule.Phase(Order), !UiMotion.Plays(_controls.Host, MotionRule.AmbientLoop)));
            _gizmo.Show(cam, wall, Seat(wall), _body.SizeM, Handling.Can(PieceHandle.Depth), KitTheme.Number(GizmoAlphaToken), now, motion);
        }

        private float PtPerM(Camera cam, Transform wall)
        {
            var seat = Seat(wall);
            var a = Seen(cam, seat);
            var b = Seen(cam, seat + wall.right.normalized * 0.1f);
            return (float)Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)) / 0.1f;
        }

        public void ToggleGizmo()
        {
            if (GizmoOpen) CloseGizmo();
            else OpenGizmo();
        }

        public void OpenGizmo()
        {
            if (this == null || Returning || !Aids.Can(PieceHandle.Move)) return;
            _gizmo.SetOpen(true, Time.unscaledTimeAsDouble);
            _gizmoAt = Time.unscaledTimeAsDouble;
            ShowTheControls();
        }

        public bool CloseGizmo()
        {
            if (!GizmoOpen) return false;
            _gizmo.SetOpen(false, Time.unscaledTimeAsDouble);
            _gizmo.Hold(false);
            _along = GizmoAxis.None;
            Wake();
            return true;
        }

        internal GizmoAxis GizmoHit(Vector2 pt) => GizmoOpen ? _gizmo.Hit(pt, (float)KitTheme.Number(TouchToken) / 2f) : GizmoAxis.None;

        internal void BeginAlong(Camera cam, GizmoAxis axis, Vector2 at)
        {
            _along = axis;
            _alongCentre = _centre;
            _alongDepth0 = _raw.Depth;
            _alongAt0 = at;
            _travel = 0f;
            _press = at;
            _gizmoAt = Time.unscaledTimeAsDouble;
            var wall = Wall;
            var ray = RayAt(cam, at);
            _alongPlane = PieceTransformRule.OnPlane(ray, wall.forward);
            (_alongZ, _alongZPt) = (_gizmo.ZScreen, _gizmo.ZPtPerM);
            _gizmo.Hold(true);
            if (axis != GizmoAxis.Z) _alongS0 = PieceTransformRule.Along(Seat(wall), _gizmo.AxisDir(axis), wall.forward, ray, _alongPlane);
            Wake();
        }

        internal void AlongTo(Camera cam, Vector2 at)
        {
            if (_along == GizmoAxis.None || _layer == null) return;
            var wall = Wall;
            _travel = Mathf.Max(_travel, Vector2.Distance(at, _alongAt0));
            _gizmoAt = Time.unscaledTimeAsDouble;
            Wake();
            if (!SnapAidRule.Lifts(_travel, 0)) return;
            if (_along == GizmoAxis.Z)
            {
                if (!Handling.Can(PieceHandle.Depth)) return;
                float d = _alongDepth0 + PieceTransformRule.AlongScreen(at - _alongAt0, _alongZ, _alongZPt);
                var eye = cam.transform.position - wall.position;
                var n = -wall.forward.normalized;
                var lateral = eye - n * Vector3.Dot(eye, n) - (_centre - wall.position - n * Vector3.Dot(_centre - wall.position, n));
                d = PieceTransformRule.Depth(d, _alongDepth0, Limits, Vector3.Dot(eye, n) - Vector3.Dot(_centre - wall.position, n), lateral.magnitude);
                if (IsSnapped) Lift();
                _moved = true;
                _goHome = false;
                Turn(_raw.With(depth: d));
                return;
            }
            if (!Aids.Can(PieceHandle.Move)) return;
            var axis = _gizmo.AxisDir(_along);
            var origin = _alongCentre - wall.forward * SeatDepth;
            float s = PieceTransformRule.Along(origin, axis, wall.forward, RayAt(cam, at), _alongPlane) - _alongS0;
            s = PieceTransformRule.NearOnAxis(s, origin, axis, cam.transform.position, wall.forward, (float)Limits.NearM);
            if (IsSnapped) Lift();
            Carried = true;
            Floating = false;
            Landed();
            _moved = true;
            _goHome = false;
            var c = _alongCentre + axis * s;
            var spot = Floating ? null : Spot;
            bool pulled = false;
            if (spot != null)
            {
                var home = (spot[0] + spot[1] + spot[2] + spot[3]) / 4f;
                pulled = _pose.IsAuto && PieceTransformRule.PullsPlace(Vector3.Distance(c, home), Limits);
                if (pulled) c = home;
            }
            _pulls = (_pulls & ~PieceTransformRule.PullPlace) | (pulled ? PieceTransformRule.PullPlace : 0);
            _centre = c;
            if (_spot == null) { _floatAt = _centre; RestRect = null; }
        }

        internal void EndAlong()
        {
            _along = GizmoAxis.None;
            _gizmo.Hold(false);
            Let();
            _gizmoAt = Time.unscaledTimeAsDouble;
            Wake();
        }

        public Vector3[] Corners(Transform wall) => (Vector3[])CornersNow(wall).Clone();

        private Vector3[] CornersNow(Transform wall) => CornersAt(wall, Seat(wall), _body.SizeM);

        private Vector3[] CornersAt(Transform wall, Vector3 seat, Vector2 sizeM)
        {
            var turn = Rotation(wall);
            Vector3 r = turn * Vector3.right * (sizeM.x / 2f), u = turn * Vector3.up * (sizeM.y / 2f);
            (_corners[0], _corners[1], _corners[2], _corners[3]) = (seat - r + u, seat + r + u, seat + r - u, seat - r - u);
            return _corners;
        }

        public List<WallPoint> OnWall(IReadOnlyList<Vector3> world) => OnWall(world, new List<WallPoint>(world.Count));

        private List<WallPoint> OnWall(IReadOnlyList<Vector3> world, List<WallPoint> into)
        {
            var wall = Wall;
            into.Clear();
            Vector3 right = wall.right.normalized, up = wall.up.normalized;
            for (int i = 0; i < world.Count; i++)
            {
                var d = world[i] - wall.position;
                into.Add(new WallPoint(Vector3.Dot(d, right), Vector3.Dot(d, up)));
            }
            return into;
        }

        private Vector3 Under(Camera cam, Vector2 pt, float depth = 0f) => Hits(cam, pt, depth, out var at) ? at : _centre;

        private bool Hits(Camera cam, Vector2 pt, float depth, out Vector3 at)
        {
            var wall = Wall;
            var ray = RayAt(cam, pt);
            var plane = new Plane(wall.forward, wall.position - wall.forward * depth);
            bool hit = plane.Raycast(ray, out float d);
            at = hit ? ray.GetPoint(d) + wall.forward * depth : _centre;
            return hit;
        }

        private HelperTarget FigureAt(Camera cam, Transform wall)
        {
            var flow = _layer.Standing;
            return StandingFlow.Figure(cam, wall, Area, flow.WayFor(this, wall), flow.ArrivedFor(this));
        }

        private static Ray RayAt(Camera cam, Vector2 pt) => cam.ScreenPointToRay(ScreenFrame.Of(cam).ToPx(pt));

        public float Depth => Handling.Can(PieceHandle.Depth) ? _pose.Depth : 0f;

        public float SeatDepth => Depth + _arrangeM;

        public Vector3 Seat(Transform wall) => _centre - wall.forward * SeatDepth;

        public float WallCm => (LiftM + SeatDepth) * 100f;

        private static ScreenPoint Seen(Camera cam, Vector3 world)
        {
            var s = cam.WorldToScreenPoint(world);
            var pt = ScreenFrame.Of(cam).ToPt(s);
            return new ScreenPoint(pt.x, pt.y, s.z < 0);
        }

        private Vector2 Skew(Camera cam, Transform wall)
        {
            var c = Seen(cam, Seat(wall));
            return c.Behind ? Vector2.zero : Bounds(cam, CornersNow(wall)).center - new Vector2((float)c.X, (float)c.Y);
        }

        private Vector2 SeenSize(Camera cam, Transform wall) => Bounds(cam, CornersNow(wall)).size;

        private static Vector2[] Quad(Camera cam, Vector3[] corners)
        {
            var q = new Vector2[4];
            QuadInto(cam, corners, q);
            return q;
        }

        private static void QuadInto(Camera cam, Vector3[] corners, Vector2[] q)
        {
            for (int i = 0; i < 4; i++)
            {
                var p = Seen(cam, corners[i]);
                q[i] = new Vector2((float)p.X, (float)p.Y);
            }
        }

        private Rect Bounds(Camera cam, Vector3[] corners)
        {
            QuadInto(cam, corners, _seenQuad);
            return BoundsOf(_seenQuad);
        }

        private static Rect BoundsOf(Vector2[] q)
        {
            float x0 = Mathf.Min(Mathf.Min(q[0].x, q[1].x), Mathf.Min(q[2].x, q[3].x)), x1 = Mathf.Max(Mathf.Max(q[0].x, q[1].x), Mathf.Max(q[2].x, q[3].x));
            float y0 = Mathf.Min(Mathf.Min(q[0].y, q[1].y), Mathf.Min(q[2].y, q[3].y)), y1 = Mathf.Max(Mathf.Max(q[0].y, q[1].y), Mathf.Max(q[2].y, q[3].y));
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }
    }
}
