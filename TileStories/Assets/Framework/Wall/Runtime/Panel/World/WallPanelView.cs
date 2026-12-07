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
    // The wall panel: any content put on the wall beside a place, sized, turned and placed by the world container's rules each frame.
    // The world container (plan WC "O contentor", WP-33..59; the Lab's wall-panel.js wpPlace / wpGestures / wpUnder; V9, V1f4): one
    // component for every panel on the wall (On tap's float, the card on the wall). The content keeps its own layout at its design size
    // (390 px wide: the phone card's) and is scaled as a whole; the panel owns, from its client's class (WorldClassEntry, resolved each
    // frame by WorldClassResolver: the client's cell (Cell, LineCell: live Editor edits show at once) > world.json > app/world.json >
    // WorldClasses):
    //   - the anchor (the place's marker, which never hides) and one line from its centre toward the panel's centre, seen only between them
    //     (WorldLineView sorted under both; its shape WorldLineRule's: LineKind; cut at the panel's edge, so glass never shows it), the
    //     panel at most the class's line (cm) from it;
    //   - the spot: WorldSpotRule's fit ladder in the flat frame (every obstacle; the other markers giving way; shrunk down to the class's
    //     floor), its side kept while it fits, inside the one band (WorldLayer), a touch target of its line kept in view when the place is
    //     off the screen;
    //   - the size: the class's cm at the visitor's distance inside its screen limits (WorldSizeRule), never taller than the band, one
    //     scale for the content;
    //   - the turn toward the camera, up to the class's cap (WallPanelTurnRule); LiftCm off the wall;
    //   - the visitor's pinch (size), two-finger drag (move) and double tap (back to its place); MovedChanged tells the Mini, which shows
    //     Back to its place while it is moved (Home);
    //   - hiding under an open control over its middle (the class's Hide).
    // Unity: a UIDocument in World Space (Fixed size = the design size, pivot centre) on the markers' layer; a touch that starts on its box
    // is its own (ScreenUIHit.Claim): the camera's pinch and the flat wall's pan leave it alone. No buttons on the panel.
    [DefaultExecutionOrder(200)]
    public sealed class WallPanelView : MonoBehaviour
    {
        // The look's distance from the anchor and the solver's gap (pt: --ts-space-6, --ts-space-2; the Lab's wpPlace)
        public const double LookGapPt = 32;
        public const double SpaceGapPt = 8;
        // The touch target (pt: --ts-touch-target): the anchor's own box, and what stays in view of the line when the place is off the screen
        public const double TouchTargetPt = 44;
        // How far the panel stands off the wall (cm; On tap's lift moves to the panel, plan WC)
        public const float LiftCm = 10f;
        // World units per panel pixel of a World Space UIDocument at scale 1 (the world panel settings' Pixels Per Unit: 100)
        public const float UnitsPerPanelPx = 0.01f;
        public const string RootClass = "ts-wall-panel";
        // A content's page inside its frame (WallPanel.uss: the card's open sheet behind its words)
        public const string PageClass = "ts-wall-panel__page";

        private static readonly CustomStyleProperty<Color> LineTone = new("--ts-wall-panel-line");
        private static readonly CustomStyleProperty<Color> HaloTone = new("--ts-wall-panel-halo");

        private WallSession _session;
        private WorldLayer _layer;
        private MarkerView _anchor;
        private UIDocument _doc;
        private Func<Vector2, bool> _claim;
        private readonly Dictionary<int, Vector2> _fingers = new();
        private bool _pinching;
        private double _span0, _mx0, _my0, _z0, _dx0, _dy0;
        private double _lastTap = -1;
        private bool _wasMoved;
        private ScreenFrame _frame;

        // The client's class key (a panel's: "panel") and its cells, asked each frame (null = all empty: the wall's rules, then the code's)
        public string ClassKey { get; private set; }
        public Func<WorldCell> Cell { get; set; }
        public Func<WorldCell> LineCell { get; set; }
        // This frame's classes: the panel's and its line's
        public WorldClassEntry Class { get; private set; }
        public WorldClassEntry LineClass { get; private set; }
        public WallPanelState State { get; } = new();
        // The line's kind (WorldLineRule: straight, string, pencil, spring...; the card's straight, On tap's its plan's)
        public string LineKind { get; set; } = "straight";
        public Vector2 DesignSize { get; private set; }
        public VisualElement Content { get; private set; }
        public UIDocument Document => _doc;
        public WorldLineView Line { get; private set; }
        public string AnchorId => _anchor != null ? _anchor.PoiId : null;

        // The last frame's answers (the screen UI's points): the box on the screen, the anchor seen, the panel's width before the
        // visitor's pinch, the visitor's distance (m), the turn and the wall's angle left seen, hidden under a control, the box claimed
        public SpotBox Box { get; private set; }
        public ScreenPoint AnchorSeen { get; private set; }
        public double PanelPt { get; private set; }
        public double DistanceM { get; private set; }
        public double Yaw { get; private set; }
        public double Turn { get; private set; }
        public double Seen => Yaw - Turn;
        public bool Hidden { get; private set; }
        public bool Placed { get; private set; }
        // The free side was found within the line's reach (false: anywhere, the place too far for its 60 cm)
        public bool InReach { get; private set; }
        // Its size cut to the band's height this frame (a landscape phone: the band shorter than the panel)
        public bool Capped { get; private set; }
        // The fit ladder's step and scale this frame (WP-68): every obstacle, the markers giving way, or shrunk by FitK
        public FitTier Tier { get; private set; }
        public double FitK { get; private set; } = 1;

        // Moved by the visitor (true) or back to its place (false): the Mini's Back to its place follows it
        public event Action<bool> MovedChanged;

        // A panel beside the place `poiId` holding `content` drawn at `designSize` (px), of class `cls` (a WorldClasses key) with its
        // client's cell; null without the place's marker, the world panel settings or a known class
        public static WallPanelView Make(WallSession session, string poiId, string cls, Func<WorldCell> cell, VisualElement content, Vector2 designSize)
        {
            if (session == null || content == null || WorldClasses.Of(cls) == null) return null;
            var layer = WorldLayer.Of(session);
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
            view.Hold(content, designSize);
            layer.Join(view);
            return view;
        }

        // The markers' leader line material (the built-in sprite shader), the line's own when there is none
        private static Material LineMaterial(WallSession session)
        {
            foreach (var m in session.SpawnedMarkers)
            {
                var lr = m != null ? m.GetComponentInChildren<LineRenderer>(true) : null;
                if (lr != null && lr.sharedMaterial != null) return lr.sharedMaterial;
            }
            return null;
        }

        // Hold `content` at `designSize` (px): the content's own layout, scaled as a whole
        public void Hold(VisualElement content, Vector2 designSize)
        {
            var root = _doc.rootVisualElement;
            if (Content != null) Content.RemoveFromHierarchy();
            Content = content;
            DesignSize = designSize;
            _doc.worldSpaceSize = designSize;
            root.pickingMode = PickingMode.Ignore;
            root.AddToClassList(RootClass);
            ThemeController.Apply(root);
            root.UnregisterCallback<CustomStyleResolvedEvent>(Tones);
            root.RegisterCallback<CustomStyleResolvedEvent>(Tones);
            content.style.width = designSize.x;
            content.style.height = designSize.y;
            root.Add(content);
        }

        private void Tones(CustomStyleResolvedEvent e)
        {
            if (Line == null) return;
            if (e.customStyle.TryGetValue(LineTone, out var c)) Line.Core = c;
            if (e.customStyle.TryGetValue(HaloTone, out var h)) Line.Halo = h;
        }

        // Back to its place: the solver's spot and size again (the double tap; the Mini's Back to its place)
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
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }

        private void OnDestroy()
        {
            if (_layer != null) _layer.Leave(this);
            if (Line != null) Destroy(Line.gameObject);
        }

        // A screen point (pixels, origin bottom-left) on the shown box
        private bool OwnsScreenPoint(Vector2 px)
        {
            if (!Placed || Hidden) return false;
            var p = _frame.ToPt(px);
            return p.x >= Box.X && p.x <= Box.X + Box.W && p.y >= Box.Y && p.y <= Box.Y + Box.H;
        }

        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null || _anchor == null) return;
            Resolve();
            _frame = ScreenFrame.Of(cam);
            var fr = new WallPanelFrame(cam, _session.MarkerSpawnRoot, _anchor.transform.position, _frame);
            if (Placed) Gestures();
            Place(fr);
        }

        // This frame's classes over the client's cells and the wall's general rules
        private void Resolve()
        {
            var world = _layer != null ? _layer.World : null;
            var app = _layer != null ? _layer.App : null;
            Class = WorldClassResolver.Of(ClassKey, Cell?.Invoke(), world, app);
            LineClass = WorldClassResolver.Of(WorldClasses.Line, LineCell?.Invoke(), world, app);
        }

        // The visitor's fingers on the box: two pinch and move it, a second tap inside the double tap's time sends it home
        private void Gestures()
        {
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
            if (_fingers.Count < 2) return;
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

        // The panel's box, size, turn and place for this frame (the Lab's wpPlace + cwPlace)
        private void Place(WallPanelFrame fr)
        {
            var f = fr.Frame;
            var anchorW = _anchor.transform.position;
            DistanceM = fr.DistanceM;
            PanelPt = WorldSizeRule.Px(Class, fr.DistanceM, f.W);
            double s = WorldSizeRule.DesignScale(PanelPt), w = DesignSize.x * s, h = DesignSize.y * s;
            var band = _layer.Band(f);
            // - never taller than the band (a landscape phone): the whole panel smaller, one scale (WP-63)
            Capped = h > band.Height && band.Height > 1;
            if (Capped) { s *= band.Height / h; w = DesignSize.x * s; h = band.Height; }

            // - the free side in the flat frame by the fit ladder, kept while it fits (the line's reach, else anywhere): its own place and the
            //   screen's pieces at the side (the zoom buttons, the guide's button: seen on the screen, kept clear of in the flat frame) are
            //   hard; the other places' markers soft (the ladder hides them under the panel)
            var A = fr.Flat(anchorW);
            var hard = new List<SpotBox> { Around(A) };
            foreach (var r in _layer.Rows(WorldRow.Side)) hard.Add(FlatOf(fr, r, anchorW));
            var soft = new List<SpotBox>();
            foreach (var m in _session.SpawnedMarkers)
                if (m != null && m != _anchor && m.gameObject.activeInHierarchy) soft.Add(Around(fr.Flat(m.transform.position)));
            Func<double, double, ScreenPoint> project = null;
            if (!fr.Square) project = (x, y) => fr.Seen(fr.WallOfFlat(new SpotPoint(x, y)));
            var look = new WorldSpotLook(SpotPlace.Auto, LookGapPt);
            double reach = ScreenScale.ReachPx(Class.LineCm, fr.PtPerCm), floorW = Class.Min?.Px(f.W) ?? 0;
            var fit = WorldSpotRule.Fit(A, w, h, look, SpaceGapPt, reach, hard, soft, band, floorW, State.Side, project);
            InReach = fit != null;
            fit ??= WorldSpotRule.Fit(A, w, h, look, SpaceGapPt, 1e4, hard, soft, band, floorW, State.Side, project);
            var spot = fit?.Spot;
            FitK = fit?.K ?? 1;
            Tier = fit?.Tier ?? FitTier.All;
            if (FitK < 1) { s *= FitK; w = DesignSize.x * s; h = DesignSize.y * s; }
            var seenA = fr.Seen(anchorW);
            SpotBox b;
            if (spot != null)
            {
                var c = fr.Seen(fr.WallOfFlat(new SpotPoint(spot.Box.X + spot.Box.W / 2, spot.Box.Y + spot.Box.H / 2)));
                b = new SpotBox(c.X - w / 2, c.Y - h / 2, w, h);
                State.Side = spot.Side;
            }
            else b = new SpotBox(seenA.X < f.W / 2 ? seenA.X + LookGapPt : seenA.X - LookGapPt - w, seenA.Y - h / 2, w, h);

            // - the place off the screen: a touch target of its line stays in view on that side; then the band
            double x0 = band.X0 + (seenA.X < band.X0 ? TouchTargetPt : 0), x1 = band.X1 - (seenA.X > band.X1 ? TouchTargetPt : 0);
            var mv = WallPanelKeepRule.Fit(b, new ScreenBand(x0, band.Y0, x1, band.Y1, band.Foot, band.Controls));
            b = new SpotBox(b.X + mv.dx, b.Y + mv.dy, w, h);

            // - the visitor's own size (about the box's middle) and move
            double z = State.Zoom;
            if (Math.Abs(z - 1) > 1e-9) b = new SpotBox(b.X + w / 2 - w * z / 2, b.Y + h / 2 - h * z / 2, w * z, h * z);
            b = new SpotBox(b.X + State.Dx, b.Y + State.Dy, b.W, b.H);
            Box = b;
            AnchorSeen = seenA;
            Yaw = fr.Yaw;
            Turn = WallPanelTurnRule.Turn(fr.Yaw, Class) ?? 0;
            Hidden = Class.Hide == WorldHide.Hide && ScreenBandRule.MiddleUnder(band, new ScreenRect(b.X, b.Y, b.W, b.H));
            Placed = true;

            // - in the world: the box's middle on the plane LiftCm off the wall, its width there, the turn round the wall's up
            var lifted = anchorW - fr.Normal * (LiftCm / 100f);
            var centre = fr.UnderScreen(new Vector2((float)(b.X + b.W / 2), (float)(b.Y + b.H / 2)), lifted);
            var left = fr.UnderScreen(new Vector2((float)b.X, (float)(b.Y + b.H / 2)), lifted);
            var right = fr.UnderScreen(new Vector2((float)(b.X + b.W), (float)(b.Y + b.H / 2)), lifted);
            // - its width across the view (an oblique camera sees the plane stretched: the panel is as wide as its box, then turns)
            float widthM = Mathf.Abs(Vector3.Dot(right - left, fr.Cam.transform.right));
            transform.SetPositionAndRotation(centre, _session.MarkerSpawnRoot.rotation * Quaternion.Euler(0f, (float)Turn, 0f));
            float parent = transform.parent != null ? Mathf.Max(1e-6f, transform.parent.lossyScale.x) : 1f;
            transform.localScale = Vector3.one * (widthM / Mathf.Max(1f, DesignSize.x * UnitsPerPanelPx) / parent);
            _doc.rootVisualElement.style.visibility = Hidden ? Visibility.Hidden : Visibility.Visible;

            // - no line while the panel is hidden, or moved over its own anchor (the whole line would lie under it)
            bool overAnchor = seenA.X > b.X && seenA.X < b.X + b.W && seenA.Y > b.Y && seenA.Y < b.Y + b.H;
            if (Hidden || overAnchor || Line == null) { Line?.Hide(); return; }
            float mPerPt = widthM / (float)Math.Max(1e-6, b.W);
            double lineCm = LineClass?.Cm ?? 0.4, lineMin = LineClass?.Min?.Px(f.W) ?? 1;
            // - the marker's centre to the panel's centre as seen, each point on its plane between the wall and the panel's (the panel and
            //   the marker draw over it: WorldLineView's sorting)
            var pts = WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(seenA.X, seenA.Y), new SpotPoint(b.X + b.W / 2, b.Y + b.H / 2), LineKind, s), b);
            _linePts.Clear();
            double full = Math.Sqrt((b.X + b.W / 2 - seenA.X) * (b.X + b.W / 2 - seenA.X) + (b.Y + b.H / 2 - seenA.Y) * (b.Y + b.H / 2 - seenA.Y));
            for (int i = 0; i < pts.Count; i++)
            {
                // - its plane by its share of the way to the centre
                float t = full > 1e-6 ? (float)Math.Min(1, Math.Sqrt((pts[i].X - seenA.X) * (pts[i].X - seenA.X) + (pts[i].Y - seenA.Y) * (pts[i].Y - seenA.Y)) / full) : 0f;
                _linePts.Add(i == 0 ? anchorW : fr.UnderScreen(new Vector2((float)pts[i].X, (float)pts[i].Y), Vector3.Lerp(anchorW, lifted, t)));
            }
            Line.Draw(_linePts, (float)ScreenScale.LineWidthPx(lineCm, lineMin, fr.PtPerCm) * mPerPt, mPerPt);
        }

        private readonly List<Vector3> _linePts = new();

        // A screen rectangle's box in the flat frame (its corners through the wall's plane; the Lab's wpFlatOfRect)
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

        // A touch target's box round a flat-frame point
        private static SpotBox Around(SpotPoint p) => new(p.X - TouchTargetPt / 2, p.Y - TouchTargetPt / 2, TouchTargetPt, TouchTargetPt);
    }
}
