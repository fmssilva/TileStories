// The wall panel: any content put on the wall beside a place.
// The wall panel: any content put on the wall beside a place, by the world container's rules. Per frame from its class (WorldClassResolver): anchor and line, spot (WorldSpotRule), size, turn, edge guide, the visitor's pinch/move/home; the laid pieces are hard obstacles (LaidRects), and when nothing fits clear of them even through the Fit ladder it raises Crowded (CrowdedChanged); its place group then docks it.
// Made only by its place's PlaceWorldGroup (Spawn; D8 lives there); Make is the clients' old door, routed through the group. Its renderers sit in the Wall panel row (Stack: WorldLayers.Seat, every frame, for every client: over the pieces, under their controls), Lift off the wall (its distance from a plane wall, whatever the marker's own; empty: Classes › Wall panel › In front of the wall, WorldLayer.PanelCm); its guide chevron on the world's screen layer, shown only while wall.pointers is on; pressed at an edge it keeps the chevron's reach free outside it and slides along it clear of the laid pieces first, then the side rows, the Azu (his spot is taken) and the wall plan (no clear spot: the least weighted overlap within the band; the pill and the Azu yield), the chevron following it; Touched while a finger holds it, and while one finger holds it the seat holds (HoldsSeat: the tap lands where it went down; the next seat after the lift, U-ONTAP-SEAT).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Wall
{
    [DefaultExecutionOrder(200)]
    public sealed class WallPanelView : MonoBehaviour
    {
        public const string LookGapToken = "--ts-space-6", SpaceGapToken = "--ts-space-2", EdgeKeepToken = "--ts-cmp-panel-edge-keep", GiveWayToken = "--ts-duration-fast";
        public static double LookGapPt => KitTheme.Double(LookGapToken);
        public static double SpaceGapPt => KitTheme.Double(SpaceGapToken);
        public static double TouchTargetPt => KitTheme.Double(EdgeKeepToken);
        public const float UnitsPerPanelPx = 0.01f;
        public const string RootClass = "ts-wall-panel";
        public const string PageClass = "ts-wall-panel__page";

        private static readonly CustomStyleProperty<Color> LineTone = new("--ts-wall-panel-line");
        private static readonly CustomStyleProperty<Color> HaloTone = new("--ts-wall-panel-halo");

        private WallSession _session;
        private WorldLayer _layer;
        private MarkerView _anchor;
        private UIDocument _doc;
        private Func<Vector2, bool> _claim;
        private readonly Dictionary<int, Vector2> _fingers = new();
        private readonly HashSet<int> _live = new();
        private readonly List<int> _gone = new();
        private bool _pinching;
        private double _span0, _mx0, _my0, _z0, _dx0, _dy0;
        private double _lastTap = -1;
        private bool _wasMoved, _twoFingers;
        private ScreenFrame _frame;
        private Vector2? _guideAt;
        private readonly SizeCalm _calm = new();
        private bool _portrait;
        private double _lastS;

        public string ClassKey { get; private set; }
        public Func<WorldCell> Cell { get; set; }
        public Func<WorldCell> LineCell { get; set; }
        public WorldClassEntry Class { get; private set; }
        public WorldClassEntry LineClass { get; private set; }
        public WallPanelState State { get; } = new();
        public string LineKind { get; set; } = "straight";
        public IWallPanelContent Content { get; private set; }
        public Vector2 DesignSize => Content != null ? Content.DesignSize : Vector2.one;
        public UIDocument Document => _doc;
        public WorldLineView Line { get; private set; }
        public string AnchorId => _anchor != null ? _anchor.PoiId : null;

        public SpotBox Box { get; private set; }
        public SpotBox Drawn
        {
            get
            {
                if (_drawnFrame == Time.frameCount) return _drawnBox;
                _drawnFrame = Time.frameCount;
                var root = _doc != null ? _doc.rootVisualElement : null;
                var r0 = root?.worldBound ?? default;
                if (root == null || root.panel == null || r0.width < 1 || r0.height < 1) return _drawnBox = Box;
                var all = r0;
                Grow(root, ref all);
                double kx = Box.W / r0.width, ky = Box.H / r0.height;
                return _drawnBox = new SpotBox(Box.X + (all.xMin - r0.xMin) * kx, Box.Y + (all.yMin - r0.yMin) * ky, all.width * kx, all.height * ky);
            }
        }

        private int _drawnFrame = -1;
        private SpotBox _drawnBox;

        private static void Grow(VisualElement e, ref Rect all)
        {
            foreach (var c in e.Children())
            {
                if (c.resolvedStyle.display == DisplayStyle.None || c.resolvedStyle.visibility == Visibility.Hidden || c.resolvedStyle.opacity <= 0f) continue;
                var b = c.worldBound;
                if (b.width > 0 && b.height > 0 && !float.IsNaN(b.x)) all = Rect.MinMaxRect(Mathf.Min(all.xMin, b.xMin), Mathf.Min(all.yMin, b.yMin), Mathf.Max(all.xMax, b.xMax), Mathf.Max(all.yMax, b.yMax));
                Grow(c, ref all);
            }
        }
        public ScreenPoint AnchorSeen { get; private set; }
        public double PanelPt { get; private set; }
        public double Scale { get; private set; } = 1;
        public double DistanceM { get; private set; }
        public double SeenS { get; private set; }
        public double Yaw { get; private set; }
        public double Turn { get; private set; }
        public double Seen => Yaw - Turn;
        public bool Hidden { get; private set; }
        public bool Docked { get; set; }
        public bool Shown => Placed && !Hidden && !Burst && isActiveAndEnabled;
        public bool Placed { get; private set; }
        public bool InReach { get; private set; }
        public bool Capped { get; private set; }
        public bool Crowded { get; private set; }
        public event Action<WallPanelView> CrowdedChanged;
        public FitTier Tier { get; private set; }
        public double FitK { get; private set; } = 1;
        public EdgeGuide Guide { get; private set; }
        public LookState? Look { get; set; }
        public double SquashX { get; private set; } = 1;
        public double SquashY { get; private set; } = 1;
        public bool Burst => Guide != null && Guide.Stage == EdgeStage.Burst;
        private HelperHandle _guideHelper;

        public EdgeIndicatorView Indicator => _guideHelper?.Part<EdgeIndicatorView>();
        public event Action SmallTapped;
        private bool PlaneWall => _session != null && _session.Config?.plane != null && _session.Config.plane.w > 0f;
        public float Lift { get => _lift ?? (_layer != null ? _layer.PanelCm : WorldDepth.PanelCm); set => _lift = value; }
        private float? _lift;
        public Vector2 IdlePt { get; set; }
        public float IdleDeg { get; set; }
        public float DesignPxPerCm { get; private set; }
        private Texture _guidePhoto;
        private string _guideName;

        public bool Touched
        {
            get
            {
                if (_fingers.Count > 0) return true;
                var m = UnityEngine.InputSystem.Mouse.current;
                return UnityEngine.InputSystem.Touchscreen.current == null && m != null && m.leftButton.isPressed && OwnsScreenPoint(m.position.ReadValue());
            }
        }

        public bool HoldsSeat => Placed && Touched && !_twoFingers;

        public event Action<bool> MovedChanged;
        public event Action<WallPanelView> Laid;
        public IReadOnlyList<SpotPoint> LineSeen { get; private set; }

        public static WallPanelView Make(WallSession session, string poiId, string cls, Func<WorldCell> cell, IWallPanelContent content) =>
            session == null ? null : WorldLayer.Of(session).Place(poiId)?.Open(cls, cell, content);

        internal static WallPanelView Spawn(WorldLayer layer, string poiId, string cls, Func<WorldCell> cell, IWallPanelContent content)
        {
            var session = layer != null ? layer.Session : null;
            if (session == null || content == null || WorldClasses.Of(cls) == null) return null;
            var settings = layer.WorldSettings();
            MarkerView anchor = null;
            foreach (var m in session.SpawnedMarkers)
                if (m != null && m.PoiId == poiId) { anchor = m; break; }
            if (settings == null || anchor == null) return null;

            var go = new GameObject("WallPanel " + poiId);
            go.SetActive(false);
            go.layer = anchor.gameObject.layer;
            go.transform.SetParent(session.MarkerSpawnRoot, false);
            var view = go.AddComponent<WallPanelView>();
            view._session = session;
            view._layer = layer;
            view._anchor = anchor;
            view.ClassKey = cls;
            view.Cell = cell;
            view.Resolve();
            view._doc = go.AddComponent<UIDocument>();
            view._doc.panelSettings = settings;
            view._doc.worldSpaceSizeMode = UIDocument.WorldSpaceSizeMode.Fixed;
            view._doc.pivot = Pivot.Center;
            go.SetActive(true);
            view.Line = WorldLineView.Make(session.MarkerSpawnRoot, go.layer, LineMaterial(session));
            view.Hold(content);
            layer.Join(view);
            return view;
        }

        internal void Take(string cls, Func<WorldCell> cell, IWallPanelContent content)
        {
            ClassKey = cls;
            Cell = cell;
            Resolve();
            Hold(content);
        }

        private static Material LineMaterial(WallSession session)
        {
            foreach (var m in session.SpawnedMarkers)
            {
                var lr = m != null ? m.GetComponentInChildren<LineRenderer>(true) : null;
                if (lr != null && lr.sharedMaterial != null) return lr.sharedMaterial;
            }
            return null;
        }

        public void Hold(IWallPanelContent content)
        {
            if (content == null) return;
            var root = _doc.rootVisualElement;
            if (Content != null && Content != content) Content.Unmount();
            Content = content;
            _contentTones = false;
            root.pickingMode = PickingMode.Ignore;
            root.AddToClassList(RootClass);
            ThemeController.Apply(root);
            root.UnregisterCallback<CustomStyleResolvedEvent>(Tones);
            root.RegisterCallback<CustomStyleResolvedEvent>(Tones);
            content.Mount(this);
            Chrome(root);
        }

        public string HeldShape { get; set; } = TsHalo.Box;
        public event Action<bool> HeldChanged;
        public float? ContentLineWidth { get; set; }
        public double LineWidthSeen { get; private set; }
        public float HeldRadius { get; set; } = 16f;
        public bool Held { get; private set; }
        public TsIconButton ResetButton => _reset;
        public const float ResetOnRimX = 0.21f, ResetOverRim = 0.2f;
        public TsHalo HeldGlow => _glow;
        private TsIconButton _reset;
        private VisualElement _glowHost;
        private TsHalo _glow;

        private void Chrome(VisualElement root)
        {
            if (_reset == null)
            {
                _glowHost = new VisualElement { name = "wall-panel-held", pickingMode = PickingMode.Ignore };
                _glowHost.AddToClassList(RootClass + "__held");
                _glowHost.style.position = Position.Absolute;
                _glow = new TsHalo { Edged = true };
                _glowHost.Add(_glow);
                _reset = new TsIconButton(TsIcons.Reset, "glass", "s", Home) { name = "wall-panel-reset", tooltip = "Back to its place" };
                _reset.AddToClassList(RootClass + "__reset");
                _reset.style.position = Position.Absolute;
            }
            root.Insert(0, _glowHost);
            root.Add(_reset);
            ShowChrome();
        }

        private void ShowChrome()
        {
            if (_reset == null || Content == null) return;
            var body = Content.Body;
            bool moved = State.Moved;
            _reset.style.display = moved ? DisplayStyle.Flex : DisplayStyle.None;
            if (moved)
            {
                float rw = _reset.layout.width, rh = _reset.layout.height;
                if (float.IsNaN(rw) || rw < 1f) rw = rh = (float)TouchTargetPt;
                var at = HeldShape != TsHalo.Box
                    ? new Vector2(body.center.x + body.width * ResetOnRimX, body.yMin - rh * ResetOverRim)
                    : new Vector2(body.xMax, body.yMin);
                _reset.style.left = at.x - rw / 2f;
                _reset.style.top = at.y - rh / 2f;
            }
            bool own = Held && HeldShape != TsHalo.Balloon;
            _glowHost.style.display = own ? DisplayStyle.Flex : DisplayStyle.None;
            if (own)
            {
                _glowHost.style.left = body.x;
                _glowHost.style.top = body.y;
                _glowHost.style.width = body.width;
                _glowHost.style.height = body.height;
                _glow.Shape = HeldShape;
                _glow.Radius = HeldRadius;
            }
        }

        public bool Frozen => _glass.HasValue;

        private (Vector3 at, Quaternion turn)? _glass;

        internal void Freeze(bool on)
        {
            var cam = Camera.main;
            if (on == Frozen || on && cam == null) return;
            _glass = on ? (cam.transform.InverseTransformPoint(transform.position), Quaternion.Inverse(cam.transform.rotation) * transform.rotation) : null;
        }

        public void SetHeld(bool held)
        {
            if (Held == held) return;
            Held = held;
            ShowChrome();
            HeldChanged?.Invoke(held);
        }

        private void Tones(CustomStyleResolvedEvent e)
        {
            if (Line == null || _contentTones) return;
            if (e.customStyle.TryGetValue(LineTone, out var c)) Line.Core = c;
            if (e.customStyle.TryGetValue(HaloTone, out var h)) Line.Halo = h;
        }

        private bool _contentTones;
        public void ContentTones(ICustomStyle style)
        {
            if (Line == null) return;
            bool c = style.TryGetValue(LineTone, out var core), h = style.TryGetValue(HaloTone, out var halo);
            if (!c && !h) return;
            _contentTones = true;
            if (c) Line.Core = core;
            if (h) Line.Halo = halo;
        }

        public void HoldGuide(Texture photo, string placeName)
        {
            (_guidePhoto, _guideName) = (photo, placeName);
            Indicator?.Hold(photo, placeName);
        }

        public void Home()
        {
            State.Home();
            Told();
        }

        private void Told()
        {
            bool moved = State.Moved;
            if (moved == _wasMoved) return;
            _wasMoved = moved;
            MovedChanged?.Invoke(moved);
        }

        private void OnEnable()
        {
            EnhancedTouch.EnhancedTouchSupport.Enable();
            _claim = OwnsScreenPoint;
            ScreenUIHit.Claim(_claim);
        }

        private void OnDisable()
        {
            ScreenUIHit.Unclaim(_claim);
            GiveBack();
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }

        private void OnDestroy()
        {
            if (_layer != null) _layer.Leave(this);
            Content?.Unmount();
            if (Line != null) Destroy(Line.gameObject);
            _guideHelper?.Dispose();
            _guideHelper = null;
        }

        private readonly List<Renderer> _drawn = new();

        private void Stack()
        {
            GetComponentsInChildren(true, _drawn);
            foreach (var r in _drawn)
                WorldLayers.Seat(r, WorldLayerId.WallPanel, Lift);
        }

        private bool OwnsScreenPoint(Vector2 px)
        {
            if (!Placed || Hidden || Burst) return false;
            var p = _frame.ToPt(px);
            return p.x >= Box.X && p.x <= Box.X + Box.W && p.y >= Box.Y && p.y <= Box.Y + Box.H;
        }

        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null || _anchor == null) return;
            if (_glass.HasValue)
            {
                transform.SetPositionAndRotation(cam.transform.TransformPoint(_glass.Value.at), cam.transform.rotation * _glass.Value.turn);
                Line?.Hide();
                Stack();
                return;
            }
            Resolve();
            _frame = ScreenFrame.Of(cam);
            var fr = new WallPanelFrame(cam, _anchor.Face, _anchor.transform.position, _frame);
            if (Placed) Gestures();
            if (!HoldsSeat) Place(fr);
            Stack();
            ShowChrome();
            Laid?.Invoke(this);
        }

        private void Resolve()
        {
            var world = _layer != null ? _layer.World : null;
            var app = _layer != null ? _layer.App : null;
            Class = WorldClassResolver.Of(ClassKey, Cell?.Invoke(), world, app);
            LineClass = WorldClassResolver.Of(WorldClasses.Line, LineCell?.Invoke(), world, app);
        }

        private double Opened(WallPanelFrame fr, double shortSide)
        {
            double s = fr.SeenWidthM;
            bool portrait = fr.Frame.H >= fr.Frame.W;
            if (State.S0 <= 0) { State.S0 = s; _calm.Reset(s); }
            else if (portrait != _portrait && _lastS > 0) { State.S0 *= s / _lastS; _calm.Reset(s); }
            (_portrait, _lastS) = (portrait, s);
            double shown = _calm.Step(s, Time.unscaledDeltaTime, !UiMotion.Plays(_doc != null ? _doc.rootVisualElement : null, MotionRule.Transition));
            SeenS = shown;
            return WorldSizeRule.AutoPt(Class, shortSide, State.S0, shown);
        }

        private void Gestures()
        {
            _live.Clear();
            foreach (var t in EnhancedTouch.Touch.activeTouches) _live.Add(t.touchId);
            _gone.Clear();
            foreach (var id in _fingers.Keys) if (!_live.Contains(id)) _gone.Add(id);
            foreach (var id in _gone) _fingers.Remove(id);
            foreach (var t in EnhancedTouch.Touch.activeTouches)
            {
                int id = t.touchId;
                var at = _frame.ToPt(t.screenPosition);
                if (t.phase == InputTouchPhase.Began)
                {
                    if (!OwnsScreenPoint(t.startScreenPosition)) continue;
                    _fingers[id] = at;
                    _pinching = false;
                    if (_fingers.Count == 1)
                    {
                        if (PinchRule.DoubleTap(_lastTap, t.startTime)) { _lastTap = -1; Home(); }
                        else _lastTap = t.startTime;
                    }
                    continue;
                }
                if (!_fingers.ContainsKey(id)) continue;
                if (t.phase == InputTouchPhase.Ended || t.phase == InputTouchPhase.Canceled) { _fingers.Remove(id); _pinching = false; }
                else _fingers[id] = at;
            }
            bool two = _fingers.Count >= 2;
            if (two != _twoFingers) { _twoFingers = two; SetHeld(two); }
            if (!two) return;
            Vector2 a = default, b = default;
            int n = 0;
            foreach (var p in _fingers.Values) { if (n == 0) a = p; else if (n == 1) b = p; n++; }
            double span = Vector2.Distance(a, b), mx = (a.x + b.x) / 2.0, my = (a.y + b.y) / 2.0;
            if (!_pinching)
            {
                (_pinching, _span0, _mx0, _my0, _z0, _dx0, _dy0) = (true, span, mx, my, State.Zoom, State.Dx, State.Dy);
                return;
            }
            State.Zoom = PinchRule.Zoom(_z0, _span0, span, WallPanelState.ZoomMin, WallPanelState.ZoomMax);
            (State.Dx, State.Dy) = PinchRule.Move(_dx0, _dy0, _mx0, _my0, mx, my);
            Told();
        }

        private void Place(WallPanelFrame fr)
        {
            var f = fr.Frame;
            var anchorW = _anchor.transform.position;
            DistanceM = fr.DistanceM;
            double shortSide = Math.Min(f.W, f.H);
            PanelPt = Class.OpenCm.HasValue ? Opened(fr, shortSide) : WorldSizeRule.Px(Class, fr.DistanceM, f.W, WorldSizeRule.FovDeg, shortSide);
            double bodyW = Math.Max(1, Content.Body.width);
            double s = Math.Max(PanelPt / bodyW, Content.MinScale);
            double maxPt = Class.Max?.Px(shortSide) ?? double.MaxValue;
            if (bodyW * s > maxPt) s = maxPt / bodyW;
            if (Class.OpenCm.HasValue && DesignSize.x * s > maxPt) s = Math.Max(maxPt / DesignSize.x, Math.Min(s, Content.MinScale));
            double w = DesignSize.x * s, h = DesignSize.y * s;
            var band = _layer.Band(f);
            Capped = h > band.Height && band.Height > 1;
            if (Capped) { s *= band.Height / h; w = DesignSize.x * s; h = band.Height; }

            var A = fr.Flat(anchorW);
            var hard = new List<SpotBox> { Around(A) };
            foreach (var r in _layer.Rows(WorldRow.Side)) hard.Add(FlatOf(fr, r, anchorW));
            foreach (var r in band.Obstacles) hard.Add(FlatOf(fr, r, anchorW));
            var free = new List<SpotBox>(hard);
            foreach (var r in _layer.LaidRects()) hard.Add(FlatOf(fr, r, anchorW));
            var azu = _layer.AzuSpot;
            if (azu is SpotBox az) hard.Add(FlatOf(fr, new ScreenRect(az.X, az.Y, az.W, az.H), anchorW));
            var soft = new List<SpotBox>();
            foreach (var m in _session.SpawnedMarkers)
                if (m != null && m != _anchor && m.gameObject.activeInHierarchy) soft.Add(Around(fr.Flat(m.transform.position)));
            Func<double, double, ScreenPoint> project = null;
            if (!fr.Square) project = (x, y) => fr.Seen(fr.WallOfFlat(new SpotPoint(x, y)));
            var look = new WorldSpotLook(SpotPlace.Auto, LookGapPt);
            double reach = ScreenScale.ReachPx(Class.LineCm, fr.PtPerCm), floorW = (Class.Min?.Px(shortSide) ?? 0) * DesignSize.x / bodyW;
            var fit = WorldSpotRule.Fit(A, w, h, look, SpaceGapPt, reach, hard, soft, band, floorW, State.Side, project);
            InReach = fit != null;
            fit ??= WorldSpotRule.Fit(A, w, h, look, SpaceGapPt, 1e4, hard, soft, band, floorW, State.Side, project);
            bool crowded = fit == null && hard.Count > free.Count;
            if (crowded != Crowded)
            {
                Crowded = crowded;
                CrowdedChanged?.Invoke(this);
            }
            if (Crowded) fit = WorldSpotRule.Fit(A, w, h, look, SpaceGapPt, 1e4, free, soft, band, floorW, State.Side, project);
            var spot = fit?.Spot;
            FitK = fit?.K ?? 1;
            Tier = fit?.Tier ?? FitTier.All;
            if (FitK < 1) { s *= FitK; w = DesignSize.x * s; h = DesignSize.y * s; }
            Scale = s;
            var seenA = fr.Seen(anchorW);
            SpotBox b;
            if (spot != null)
            {
                var c = fr.Seen(fr.WallOfFlat(new SpotPoint(spot.Box.X + spot.Box.W / 2, spot.Box.Y + spot.Box.H / 2)));
                b = new SpotBox(c.X - w / 2, c.Y - h / 2, w, h);
                State.Side = spot.Side;
            }
            else b = new SpotBox(seenA.X < f.W / 2 ? seenA.X + LookGapPt : seenA.X - LookGapPt - w, seenA.Y - h / 2, w, h);

            double x0 = band.X0 + (seenA.X < band.X0 ? TouchTargetPt : 0), x1 = band.X1 - (seenA.X > band.X1 ? TouchTargetPt : 0);
            var mv = WallPanelKeepRule.Fit(b, new ScreenBand(x0, band.Y0, x1, band.Y1, band.Foot, band.Controls, band.Obstacles));
            b = new SpotBox(b.X + mv.dx, b.Y + mv.dy, w, h);

            Guide = EdgeGuideRule.Of(seenA, f.W, f.H, fr.PtPerCm, WorldClassResolver.GuideOf(_layer != null ? _layer.World : null, _layer != null ? _layer.App : null, Cell?.Invoke()), Look);
            double k = EdgeGuideRule.Squash(Guide);
            bool across = Guide.Side == EdgeSide.Left || Guide.Side == EdgeSide.Right;
            (SquashX, SquashY) = (across ? k : 1, across ? 1 : k);
            if (Guide.Stage == EdgeStage.Edge || Guide.Stage == EdgeStage.Squeeze)
            {
                var area = _layer.FreeArea(f);
                double sw = w * SquashX, sh = h * SquashY, cx = b.X + w / 2, cy = b.Y + h / 2, room = EdgeIndicatorView.Reach(Indicator?.RunHalf ?? 0f) + EdgeIndicatorView.RoomGap;
                double Along(double at, double lo, double hi) => hi < lo ? (lo + hi) / 2 : Math.Max(lo, Math.Min(hi, at));
                switch (Guide.Side)
                {
                    case EdgeSide.Left: cx = Math.Max(band.X0, area.L + room) + sw / 2; cy = Along(Guide.Y, band.Y0 + sh / 2, band.Y1 - sh / 2); break;
                    case EdgeSide.Right: cx = Math.Min(band.X1, area.Right - room) - sw / 2; cy = Along(Guide.Y, band.Y0 + sh / 2, band.Y1 - sh / 2); break;
                    case EdgeSide.Top: cy = Math.Max(band.Y0, area.T + room) + sh / 2; cx = Along(Guide.X, band.X0 + sw / 2, band.X1 - sw / 2); break;
                    case EdgeSide.Bottom: cy = Math.Min(band.Y1, area.Bottom - room) - sh / 2; cx = Along(Guide.X, band.X0 + sw / 2, band.X1 - sw / 2); break;
                }
                foreach (var r in _layer.Rows(WorldRow.Side))
                {
                    var sq = new SpotBox(cx - sw / 2, cy - sh / 2, sw, sh);
                    if (!WorldSpotRule.Hit(sq, new SpotBox(r.L, r.T, r.W, r.H), 0)) continue;
                    if (across) cy = cy < r.T + r.H / 2 ? Math.Max(band.Y0 + sh / 2, r.T - SpaceGapPt - sh / 2) : Math.Min(band.Y1 - sh / 2, r.Bottom + SpaceGapPt + sh / 2);
                    else cx = cx < r.L + r.W / 2 ? Math.Max(band.X0 + sw / 2, r.L - SpaceGapPt - sw / 2) : Math.Min(band.X1 - sw / 2, r.Right + SpaceGapPt + sw / 2);
                    if (!WorldSpotRule.Hit(new SpotBox(cx - sw / 2, cy - sh / 2, sw, sh), new SpotBox(r.L, r.T, r.W, r.H), 0)) continue;
                    switch (Guide.Side)
                    {
                        case EdgeSide.Left: cx = Math.Max(cx, r.Right + SpaceGapPt + sw / 2); break;
                        case EdgeSide.Right: cx = Math.Min(cx, r.L - SpaceGapPt - sw / 2); break;
                        case EdgeSide.Top: cy = Math.Max(cy, r.Bottom + SpaceGapPt + sh / 2); break;
                        case EdgeSide.Bottom: cy = Math.Min(cy, r.T - SpaceGapPt - sh / 2); break;
                    }
                }
                var taken = new List<(ScreenRect R, int Weight)>();
                foreach (var r in _layer.LaidRects()) taken.Add((r, 4));
                foreach (var r in _layer.Rows(WorldRow.Side)) taken.Add((r, 2));
                if (azu is SpotBox ab) taken.Add((new ScreenRect(ab.X, ab.Y, ab.W, ab.H), 1));
                if (_layer.WallPlan.Box is Rect plan) taken.Add((new ScreenRect(plan.x, plan.y, plan.width, plan.height), 1));
                (cx, cy) = ClearAlong(taken, cx, cy, sw, sh, across, band);
                b = new SpotBox(cx - w / 2, cy - h / 2, w, h);
                double c = EdgeIndicatorView.ChevronPt / 2.0;
                _guideAt = across ? new Vector2((float)Guide.X, (float)Along(Guide.Y, cy - sh / 2 + c, cy + sh / 2 - c)) : new Vector2((float)Along(Guide.X, cx - sw / 2 + c, cx + sw / 2 - c), (float)Guide.Y);
            }
            else _guideAt = null;

            double most = Math.Min((Class.PinchMax ?? Class.Max)?.Px(shortSide) ?? double.MaxValue, band.Height > 1 ? band.Height * bodyW / DesignSize.y : double.MaxValue);
            double z = WorldSizeRule.PinchZoom(State.Zoom, bodyW * s, bodyW * Content.MinScale, most);
            State.Zoom = z;
            if (Math.Abs(z - 1) > 1e-9)
            {
                b = new SpotBox(b.X + w / 2 - w * z / 2, b.Y + h / 2 - h * z / 2, w * z, h * z);
                if (z > 1)
                {
                    var keep = WallPanelKeepRule.Fit(b, band);
                    b = new SpotBox(b.X + keep.dx, b.Y + keep.dy, b.W, b.H);
                }
            }
            b = new SpotBox(b.X + State.Dx, b.Y + State.Dy, b.W, b.H);
            Box = b;
            AnchorSeen = seenA;
            Yaw = fr.Yaw;
            Turn = WallPanelTurnRule.Turn(fr.Yaw, Class) ?? 0;
            Hidden = Docked || Class.Hide == WorldHide.Hide && ScreenBandRule.MiddleUnder(band, new ScreenRect(b.X, b.Y, b.W, b.H));
            Placed = true;

            var lifted = (PlaneWall ? WorldDepth.OnWall(anchorW, _anchor.Face.position, fr.Normal) : anchorW) + WorldDepth.Off(fr.Normal, Lift);
            var centre = fr.UnderScreen(new Vector2((float)(b.X + b.W / 2), (float)(b.Y + b.H / 2)), lifted);
            var left = fr.UnderScreen(new Vector2((float)b.X, (float)(b.Y + b.H / 2)), lifted);
            var right = fr.UnderScreen(new Vector2((float)(b.X + b.W), (float)(b.Y + b.H / 2)), lifted);
            float widthM = Mathf.Abs(Vector3.Dot(right - left, fr.Cam.transform.right));
            DesignPxPerCm = DesignSize.x / Mathf.Max(1e-4f, widthM * 100f);
            float idleM = widthM / (float)Math.Max(1e-6, b.W);
            var idle = fr.Cam.transform.right * (IdlePt.x * idleM) + fr.Cam.transform.up * (IdlePt.y * idleM);
            transform.SetPositionAndRotation(centre + idle, _anchor.Face.rotation * Quaternion.Euler(0f, (float)Turn, IdleDeg));
            float parent = transform.parent != null ? Mathf.Max(1e-6f, transform.parent.lossyScale.x) : 1f;
            transform.localScale = new Vector3((float)SquashX, (float)SquashY, 1f) * (widthM / Mathf.Max(1f, DesignSize.x * UnitsPerPanelPx) / parent);
            Content.Show(!(Hidden || Burst));
            if (SquashX < 1 || SquashY < 1)
            {
                b = new SpotBox(b.X + b.W * (1 - SquashX) / 2, b.Y + b.H * (1 - SquashY) / 2, b.W * SquashX, b.H * SquashY);
                Box = b;
            }
            ShowGuide();
            GiveWay(fr, !(Hidden || Burst));

            bool overAnchor = seenA.X > b.X && seenA.X < b.X + b.W && seenA.Y > b.Y && seenA.Y < b.Y + b.H;
            if (Hidden || Burst || overAnchor || Line == null) { Line?.Hide(); LineSeen = null; return; }
            float mPerPt = widthM / (float)Math.Max(1e-6, b.W);
            double lineCm = LineClass?.Cm ?? 0.4, lineMin = LineClass?.Min?.Px(f.W) ?? 1;
            var body = BodySeen(b, DesignSize, Content.Body);
            double ex = body.X + body.W / 2, ey = body.Y + body.H / 2;
            var pts = WorldLineRule.SeenPoints(new SpotPoint(seenA.X, seenA.Y), new SpotPoint(ex, ey), LineKind, s, body);
            LineSeen = pts;
            _linePts.Clear();
            double full = Math.Sqrt((ex - seenA.X) * (ex - seenA.X) + (ey - seenA.Y) * (ey - seenA.Y));
            for (int i = 0; i < pts.Count; i++)
            {
                float t = full > 1e-6 ? (float)Math.Min(1, Math.Sqrt((pts[i].X - seenA.X) * (pts[i].X - seenA.X) + (pts[i].Y - seenA.Y) * (pts[i].Y - seenA.Y)) / full) : 0f;
                _linePts.Add(i == 0 ? anchorW : fr.UnderScreen(new Vector2((float)pts[i].X, (float)pts[i].Y), Vector3.Lerp(anchorW, lifted, t)));
            }
            LineWidthSeen = ContentLineWidth.HasValue ? ContentLineWidth.Value * b.W / Math.Max(1e-6, DesignSize.x) : ScreenScale.LineWidthPx(lineCm, lineMin, fr.PtPerCm);
            Line.Draw(_linePts, (float)LineWidthSeen * mPerPt, mPerPt);
        }

        private readonly List<Vector3> _linePts = new();

        public static float GiveWayFadeS => KitTheme.Number(GiveWayToken);
        private readonly HashSet<MarkerView> _givenWay = new();

        private void GiveWay(WallPanelFrame fr, bool shown)
        {
            foreach (var m in _session.SpawnedMarkers)
            {
                if (m == null || m == _anchor) continue;
                bool under = shown && GivesWayTo(Box, fr.Seen(m.transform.position), TouchRadiusPt(m, fr.Cam, fr.Frame));
                if (under) _givenWay.Add(m);
                else if (!_givenWay.Remove(m)) continue;
                m.SetGivenWay(under, GiveWayFadeS);
            }
        }

        public static bool GivesWayTo(SpotBox b, ScreenPoint p, double r) => WorldSpotRule.Hit(b, new SpotBox(p.X - r, p.Y - r, 2 * r, 2 * r), 0);

        public static double TouchRadiusPt(MarkerView m, Camera cam, ScreenFrame f)
        {
            var c = m.transform.position;
            float rw = m.GetVisualRadiusWorld() * Mathf.Abs(m.transform.lossyScale.x);
            Vector2 a = f.ToPt(cam.WorldToScreenPoint(c)), e = f.ToPt(cam.WorldToScreenPoint(c + cam.transform.right * rw));
            return Math.Max(TouchTargetPt / 2, Vector2.Distance(a, e));
        }

        private void GiveBack()
        {
            foreach (var m in _givenWay)
                if (m != null) m.SetGivenWay(false, GiveWayFadeS);
            _givenWay.Clear();
        }

        public static SpotBox BodySeen(SpotBox b, Vector2 ds, Rect r)
        {
            double kx = b.W / Math.Max(1e-6, ds.x), ky = b.H / Math.Max(1e-6, ds.y);
            return new SpotBox(b.X + r.x * kx, b.Y + r.y * ky, r.width * kx, r.height * ky);
        }

        private void ShowGuide()
        {
            if (_guideHelper == null)
            {
                var root = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
                if (root == null) return;
                _guideHelper = Helpers.Show(HelperKind.Toward, HelperTarget.On(root), this);
                Indicator.Hold(_guidePhoto, _guideName);
                Indicator.SmallTapped += () => SmallTapped?.Invoke();
            }
            var target = Hidden ? default : ChosenPlaceGuide.TargetOf(Guide, Burst, _layer != null ? _layer.FreeArea(_frame) : null);
            if (_guideAt is Vector2 at) target.Point = at;
            if (!AppSettings.Service.Bool(WallRegistrations.Pointers)) target.Chevron = target.Glow = 0f;
            _guideHelper.Move(target);
        }

        private static SpotBox FlatOf(WallPanelFrame fr, ScreenRect r, Vector3 plane)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var (x, y) in new[] { (r.L, r.T), (r.Right, r.T), (r.L, r.Bottom), (r.Right, r.Bottom) })
            {
                var p = fr.Flat(fr.UnderScreen(new Vector2((float)x, (float)y), plane));
                x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
            }
            return new SpotBox(x0, y0, x1 - x0, y1 - y0);
        }

        private static (double X, double Y) ClearAlong(List<(ScreenRect R, int Weight)> taken, double cx, double cy, double sw, double sh, bool across, ScreenBand band)
        {
            double Cost(double x, double y)
            {
                double n = 0;
                foreach (var (r, weight) in taken)
                {
                    double ow = Math.Min(x + sw / 2, r.Right) - Math.Max(x - sw / 2, r.L), oh = Math.Min(y + sh / 2, r.Bottom) - Math.Max(y - sh / 2, r.T);
                    if (ow > 0 && oh > 0) n += weight * ow * oh;
                }
                return n;
            }
            double best = across ? cy : cx, at = best, cost = Cost(cx, cy);
            if (cost <= 0) return (cx, cy);
            double lo = across ? band.Y0 + sh / 2 : band.X0 + sw / 2, hi = across ? band.Y1 - sh / 2 : band.X1 - sw / 2;
            foreach (var (r, _) in taken)
                foreach (double raw in across ? new[] { r.T - SpaceGapPt - sh / 2, r.Bottom + SpaceGapPt + sh / 2 } : new[] { r.L - SpaceGapPt - sw / 2, r.Right + SpaceGapPt + sw / 2 })
                {
                    double c = hi < lo ? at : Math.Max(lo, Math.Min(hi, raw));
                    double n = across ? Cost(cx, c) : Cost(c, cy);
                    if (n < cost - 1e-6 || Math.Abs(n - cost) <= 1e-6 && Math.Abs(c - at) < Math.Abs(best - at)) { cost = n; best = c; }
                }
            return across ? (cx, best) : (best, cy);
        }

        private static SpotBox Around(SpotPoint p) => new(p.X - TouchTargetPt / 2, p.Y - TouchTargetPt / 2, TouchTargetPt, TouchTargetPt);
    }
}
