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
    // component for every panel on the wall (On tap's float, the card on the wall). The content comes through its adapter
    // (IWallPanelContent, WP-69: UiDocumentContent for a UI element), keeps its own layout at its design size (390 px wide: the phone
    // card's) and is scaled as a whole; the panel owns, from its client's class (WorldClassEntry, resolved each
    // frame by WorldClassResolver: the client's cell (Cell, LineCell: live Editor edits show at once) > world.json > app/world.json >
    // WorldClasses):
    //   - the anchor (the place's marker, which never hides) and one line from its centre toward the content's body's centre (the whole
    //     panel, or Playful's main balloon), seen only between them
    //     (WorldLineView sorted under both; its shape WorldLineRule's: LineKind; cut at the body's edge, so glass never shows it), the
    //     panel at most the class's line (cm) from it;
    //   - the spot: WorldSpotRule's fit ladder in the flat frame (every obstacle; the other markers giving way; shrunk down to the class's
    //     floor), its side kept while it fits, inside the one band (WorldLayer), a touch target of its line kept in view when the place is
    //     off the screen;
    //   - the size: a panel opens at its cm on the screen (6 cm, WP-118) and follows walking at half (WP-119: S0, the wall's width seen
    //     when it opened, in State; calm by SizeCalm), else the class's cm at the visitor's distance; inside its limits (% of the short
    //     side: turning keeps the cm, WP-121), never taller than the band, one scale for the content; the pinch on top up to PinchMax;
    //   - the turn toward the camera, up to the class's cap (WallPanelTurnRule); Lift off the wall (LiftCm, or the client's: On tap's depth);
    //   - the client's idle loop (IdlePt, IdleDeg: On tap's OnTapIdleRule) moves the body only, its box and touch stay at rest;
    //   - the visitor's pinch (size), two-finger drag (move) and double tap (back to its place); MovedChanged tells the Mini, which shows
    //     Back to its place while it is moved (Home); while moved, a soft expand button on the body's top right sends it home (WP-100,
    //     every client); while held (two fingers on it) the App tab's CTA gold glow lights the body from behind (WP-102, TsHalo);
    //   - hiding under an open control over its middle (the class's Hide); the other places' markers under its shown box give way (GiveWay).
    // Unity: a UIDocument in World Space (Fixed size = the design size, pivot centre) on the markers' layer; a touch that starts on its box
    // is its own (ScreenUIHit.Claim): the camera's pinch and the flat wall's pan leave it alone. Its only button: the reset while moved.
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
        private bool _wasMoved, _twoFingers;
        private ScreenFrame _frame;
        private readonly SizeCalm _calm = new();
        private bool _portrait;
        private double _lastS;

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
        public IWallPanelContent Content { get; private set; }
        public Vector2 DesignSize => Content != null ? Content.DesignSize : Vector2.one;
        public UIDocument Document => _doc;
        public WorldLineView Line { get; private set; }
        public string AnchorId => _anchor != null ? _anchor.PoiId : null;

        // The last frame's answers (the screen UI's points): the box on the screen, the anchor seen, the panel's width before the
        // visitor's pinch, the visitor's distance (m), the turn and the wall's angle left seen, hidden under a control, the box claimed
        public SpotBox Box { get; private set; }
        public ScreenPoint AnchorSeen { get; private set; }
        public double PanelPt { get; private set; }
        // This frame's content scale (design px to pt), before the visitor's pinch and the squeeze
        public double Scale { get; private set; } = 1;
        public double DistanceM { get; private set; }
        // The wall's width seen the size reads this frame (m, after the calm; a panel opening by the screen)
        public double SeenS { get; private set; }
        public double Yaw { get; private set; }
        public double Turn { get; private set; }
        public double Seen => Yaw - Turn;
        public bool Hidden { get; private set; }
        // Shown on the wall this frame (placed, not hidden under a control nor burst into the edge's small panel)
        public bool Shown => Placed && !Hidden && !Burst && isActiveAndEnabled;
        public bool Placed { get; private set; }
        // The free side was found within the line's reach (false: anywhere, the place too far for its 60 cm)
        public bool InReach { get; private set; }
        // Its size cut to the band's height this frame (a landscape phone: the band shorter than the panel)
        public bool Capped { get; private set; }
        // The fit ladder's step and scale this frame (WP-68): every obstacle, the markers giving way, or shrunk by FitK
        public FitTier Tier { get; private set; }
        public double FitK { get; private set; } = 1;
        // Guiding to the place this frame (EdgeGuideRule, D3): the stage, the edge the line leaves by, the squeeze across that edge; the look's
        // state when a look rule runs (the tour's LookAwayRule; null: none); the edge indicator on the screen (the chevron, the glow, the
        // small panel at the burst)
        public EdgeGuide Guide { get; private set; }
        public LookState? Look { get; set; }
        public double SquashX { get; private set; } = 1;
        public double SquashY { get; private set; } = 1;
        public bool Burst => Guide != null && Guide.Stage == EdgeStage.Burst;
        public EdgeIndicatorView Indicator { get; private set; }
        // The edge's small panel tapped (WP-71): the client opens the place's card at Half
        public event Action SmallTapped;
        // The client's lift off the wall (cm), its idle loop this frame (pt right/up, degrees) and the body's design px per real cm
        public float Lift { get; set; } = LiftCm;
        public Vector2 IdlePt { get; set; }
        public float IdleDeg { get; set; }
        public float DesignPxPerCm { get; private set; }
        private Texture _guidePhoto;
        private string _guideName;

        // Moved by the visitor (true) or back to its place (false): the Mini's Back to its place follows it
        public event Action<bool> MovedChanged;
        // Placed this frame (its box, scale and line known): a content that ties onto the line reads LineSeen (Playful's split knot)
        public event Action<WallPanelView> Laid;
        // The line as seen this frame (screen pt, the marker to the body's edge; null: no line)
        public IReadOnlyList<SpotPoint> LineSeen { get; private set; }

        // A panel beside the place `poiId` holding `content` (drawn at its design size), of class `cls` (a WorldClasses key) with its
        // client's cell; null without the place's marker, the world panel settings or a known class
        public static WallPanelView Make(WallSession session, string poiId, string cls, Func<WorldCell> cell, IWallPanelContent content)
        {
            if (session == null || content == null || WorldClasses.Of(cls) == null) return null;
            var layer = WorldLayer.Of(session);
            var settings = layer.WorldSettings();
            MarkerView anchor = null;
            foreach (var m in session.SpawnedMarkers)
                if (m != null && m.PoiId == poiId) { anchor = m; break; }
            if (settings == null || anchor == null) return null;

            // - one panel per place (D8): the place's open panel takes the new content in the same container (its anchor, side and line);
            //   another place's closes (the ladder holds one open panel, WP-48)
            foreach (var other in new List<WallPanelView>(layer.Panels))
            {
                if (other == null) continue;
                if (other._anchor == anchor)
                {
                    other.ClassKey = cls;
                    other.Cell = cell;
                    other.Resolve();
                    other.Hold(content);
                    return other;
                }
                layer.Leave(other);
                Destroy(other.gameObject);
            }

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

        // Hold `content`: its own layout at its design size, scaled as a whole (the content before it leaves the panel)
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

        // The body's shape for the held glow and the reset's spot: "box" (a panel, HeldRadius corners), "disc", or "balloon" (a balloon
        // bunch: the content lights each balloon's own pear on HeldChanged, OT-112; the panel draws no glow of its own)
        public string HeldShape { get; set; } = TsHalo.Box;
        public event Action<bool> HeldChanged;
        // The line's core width in the content's design px (null: the line class's cm): a content whose own lines join it (the bunch's
        // strings, OT-111) gives it theirs, so every line of it reads the same thickness
        public float? ContentLineWidth { get; set; }
        // The line's core width as drawn this frame (layer pt)
        public double LineWidthSeen { get; private set; }
        public float HeldRadius { get; set; } = 16f;
        // Held by the visitor's two fingers now (pinching or moving it)
        public bool Held { get; private set; }
        public TsIconButton ResetButton => _reset;
        // A balloon body's reset: its centre this share of the body's width right of the middle, this share of its own height over the
        // body's top (on the rim, outside it)
        public const float ResetOnRimX = 0.21f, ResetOverRim = 0.2f;
        public TsHalo HeldGlow => _glow;
        private TsIconButton _reset;
        private VisualElement _glowHost;
        private TsHalo _glow;

        // The panel's own pieces over any content: the glow behind it, the reset over it (WP-100, WP-102)
        private void Chrome(VisualElement root)
        {
            if (_reset == null)
            {
                _glowHost = new VisualElement { name = "wall-panel-held", pickingMode = PickingMode.Ignore };
                _glowHost.AddToClassList(RootClass + "__held");
                _glowHost.style.position = Position.Absolute;
                _glow = new TsHalo();
                _glowHost.Add(_glow);
                _reset = new TsIconButton("expand", "glass", "s", Home) { name = "wall-panel-reset", tooltip = "Back to its place" };
                _reset.AddToClassList(RootClass + "__reset");
                _reset.style.position = Position.Absolute;
            }
            root.Insert(0, _glowHost);
            root.Add(_reset);
            ShowChrome();
        }

        // - the reset only while moved, on the body's top right (a panel's corner; a balloon: sitting on its top rim right of its middle,
        //   outside it, so it never covers the words under the rim: U-OT13, the eyebrow it hid in Playful); the glow only while held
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

        // Held now (the gesture's; tests and an Editor demo set it to see the glow)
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

        // The content's own line tones (Playful's balloon skin, OT-19/58): once it declares them they win over the panel's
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

        // The small panel's photo and name at the burst (the client's: the place's)
        public void HoldGuide(Texture photo, string placeName)
        {
            (_guidePhoto, _guideName) = (photo, placeName);
            Indicator?.Hold(photo, placeName);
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
            GiveBack();
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }

        private void OnDestroy()
        {
            if (_layer != null) _layer.Leave(this);
            Content?.Unmount();
            if (Line != null) Destroy(Line.gameObject);
            Indicator?.RemoveFromHierarchy();
        }

        // A screen point (pixels, origin bottom-left) on the shown box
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
            Resolve();
            _frame = ScreenFrame.Of(cam);
            var fr = new WallPanelFrame(cam, _session.MarkerSpawnRoot, _anchor.transform.position, _frame);
            if (Placed) Gestures();
            Place(fr);
            ShowChrome();
            Laid?.Invoke(this);
        }

        // This frame's classes over the client's cells and the wall's general rules
        private void Resolve()
        {
            var world = _layer != null ? _layer.World : null;
            var app = _layer != null ? _layer.App : null;
            Class = WorldClassResolver.Of(ClassKey, Cell?.Invoke(), world, app);
            LineClass = WorldClassResolver.Of(WorldClasses.Line, LineCell?.Invoke(), world, app);
        }

        // A panel opening by the screen: its width now (dp) from its opening at S0 and the wall seen now; S0 taken on the first frame and
        // after the reset; turning the phone rescales S0 so the cm stay (the seen width changes with the screen's shape, not the walk)
        private double Opened(WallPanelFrame fr, double shortSide)
        {
            double s = fr.SeenWidthM;
            bool portrait = fr.Frame.H >= fr.Frame.W;
            if (State.S0 <= 0) { State.S0 = s; _calm.Reset(s); }
            else if (portrait != _portrait && _lastS > 0) { State.S0 *= s / _lastS; _calm.Reset(s); }
            (_portrait, _lastS) = (portrait, s);
            double shown = _calm.Step(s, Time.unscaledDeltaTime, ThemeController.Motion == MotionLevel.Reduced);
            SeenS = shown;
            return WorldSizeRule.AutoPt(Class, shortSide, State.S0, shown);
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
            // - two fingers on it: held (told once per change, so a demo's SetHeld stays until the fingers change)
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

        // The panel's box, size, turn and place for this frame (the Lab's wpPlace + cwPlace)
        private void Place(WallPanelFrame fr)
        {
            var f = fr.Frame;
            var anchorW = _anchor.transform.position;
            DistanceM = fr.DistanceM;
            double shortSide = Math.Min(f.W, f.H);
            PanelPt = Class.OpenCm.HasValue ? Opened(fr, shortSide) : WorldSizeRule.Px(Class, fr.DistanceM, f.W, WorldSizeRule.FovDeg, shortSide);
            // - the class's size and most are the content's BODY (the main balloon, the panel: plan client 2); the whole box (satellites,
            //   tapes, scroll) is only what the fit places and keeps clear. The content's touch floor over that scale (WP-42), the class's
            //   most still capping the body (WP-C6)
            double bodyW = Math.Max(1, Content.Body.width);
            double s = Math.Max(PanelPt / bodyW, Content.MinScale);
            double maxPt = Class.Max?.Px(shortSide) ?? double.MaxValue;
            if (bodyW * s > maxPt) s = maxPt / bodyW;
            // - a panel opening by the screen: the automatic most also caps the whole box (a bunch's satellites too: the wall left for the
            //   camera's zoom, WP-120), never under the touch floor
            if (Class.OpenCm.HasValue && DesignSize.x * s > maxPt) s = Math.Max(maxPt / DesignSize.x, Math.Min(s, Content.MinScale));
            double w = DesignSize.x * s, h = DesignSize.y * s;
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
            // - LY-11: the open controls the band does not end at (the Mini at a landscape phone's foot) are kept clear of, like the side's
            foreach (var r in band.Obstacles) hard.Add(FlatOf(fr, r, anchorW));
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

            // - the place off the screen: a touch target of its line stays in view on that side; then the band
            double x0 = band.X0 + (seenA.X < band.X0 ? TouchTargetPt : 0), x1 = band.X1 - (seenA.X > band.X1 ? TouchTargetPt : 0);
            var mv = WallPanelKeepRule.Fit(b, new ScreenBand(x0, band.Y0, x1, band.Y1, band.Foot, band.Controls, band.Obstacles));
            b = new SpotBox(b.X + mv.dx, b.Y + mv.dy, w, h);

            // - guiding to the place (D3): off the screen the panel slides to the edge the line leaves by and is pressed against it, squeezed
            //   across it from Squeezed from to Bursts at; past that the small panel at the edge takes its place
            Guide = EdgeGuideRule.Of(seenA, f.W, f.H, fr.PtPerCm, WorldClassResolver.GuideOf(_layer != null ? _layer.World : null, _layer != null ? _layer.App : null, Cell?.Invoke()), Look);
            double k = EdgeGuideRule.Squash(Guide);
            bool across = Guide.Side == EdgeSide.Left || Guide.Side == EdgeSide.Right;
            (SquashX, SquashY) = (across ? k : 1, across ? 1 : k);
            if (Guide.Stage == EdgeStage.Edge || Guide.Stage == EdgeStage.Squeeze)
            {
                double sw = w * SquashX, sh = h * SquashY, cx = b.X + w / 2, cy = b.Y + h / 2, room = EdgeIndicatorView.ChevronRoom;
                double Along(double at, double lo, double hi) => hi < lo ? (lo + hi) / 2 : Math.Max(lo, Math.Min(hi, at));
                switch (Guide.Side)
                {
                    case EdgeSide.Left: cx = Math.Max(band.X0, room) + sw / 2; cy = Along(Guide.Y, band.Y0 + sh / 2, band.Y1 - sh / 2); break;
                    case EdgeSide.Right: cx = Math.Min(band.X1, f.W - room) - sw / 2; cy = Along(Guide.Y, band.Y0 + sh / 2, band.Y1 - sh / 2); break;
                    case EdgeSide.Top: cy = Math.Max(band.Y0, room) + sh / 2; cx = Along(Guide.X, band.X0 + sw / 2, band.X1 - sw / 2); break;
                    case EdgeSide.Bottom: cy = Math.Min(band.Y1, f.H - room) - sh / 2; cx = Along(Guide.X, band.X0 + sw / 2, band.X1 - sw / 2); break;
                }
                // - along the edge clear of the screen's pieces at the side (the zoom buttons, the guide's button: WP-64)
                foreach (var r in _layer.Rows(WorldRow.Side))
                {
                    var sq = new SpotBox(cx - sw / 2, cy - sh / 2, sw, sh);
                    if (!WorldSpotRule.Hit(sq, new SpotBox(r.L, r.T, r.W, r.H), 0)) continue;
                    if (across) cy = cy < r.T + r.H / 2 ? Math.Max(band.Y0 + sh / 2, r.T - SpaceGapPt - sh / 2) : Math.Min(band.Y1 - sh / 2, r.Bottom + SpaceGapPt + sh / 2);
                    else cx = cx < r.L + r.W / 2 ? Math.Max(band.X0 + sw / 2, r.L - SpaceGapPt - sw / 2) : Math.Min(band.X1 - sw / 2, r.Right + SpaceGapPt + sw / 2);
                    // - too long to pass it along the edge: in from the edge, just past the piece
                    if (!WorldSpotRule.Hit(new SpotBox(cx - sw / 2, cy - sh / 2, sw, sh), new SpotBox(r.L, r.T, r.W, r.H), 0)) continue;
                    switch (Guide.Side)
                    {
                        case EdgeSide.Left: cx = Math.Max(cx, r.Right + SpaceGapPt + sw / 2); break;
                        case EdgeSide.Right: cx = Math.Min(cx, r.L - SpaceGapPt - sw / 2); break;
                        case EdgeSide.Top: cy = Math.Max(cy, r.Bottom + SpaceGapPt + sh / 2); break;
                        case EdgeSide.Bottom: cy = Math.Min(cy, r.T - SpaceGapPt - sh / 2); break;
                    }
                }
                b = new SpotBox(cx - w / 2, cy - h / 2, w, h);
            }

            // - the visitor's own size (about the box's middle) and move: the body between its touch floor and the pinch's most (% of the
            //   short side, WP-120), the whole never taller than the band
            double most = Math.Min((Class.PinchMax ?? Class.Max)?.Px(shortSide) ?? double.MaxValue, band.Height > 1 ? band.Height * bodyW / DesignSize.y : double.MaxValue);
            double z = WorldSizeRule.PinchZoom(State.Zoom, bodyW * s, bodyW * Content.MinScale, most);
            State.Zoom = z;
            if (Math.Abs(z - 1) > 1e-9)
            {
                b = new SpotBox(b.X + w / 2 - w * z / 2, b.Y + h / 2 - h * z / 2, w * z, h * z);
                // - pinched bigger: kept inside the band (it grows about its middle, never off the screen's edge)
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
            Hidden = Class.Hide == WorldHide.Hide && ScreenBandRule.MiddleUnder(band, new ScreenRect(b.X, b.Y, b.W, b.H));
            Placed = true;

            // - in the world: the box's middle on the plane Lift off the wall, its width there, the turn round the wall's up
            var lifted = anchorW - fr.Normal * (Lift / 100f);
            var centre = fr.UnderScreen(new Vector2((float)(b.X + b.W / 2), (float)(b.Y + b.H / 2)), lifted);
            var left = fr.UnderScreen(new Vector2((float)b.X, (float)(b.Y + b.H / 2)), lifted);
            var right = fr.UnderScreen(new Vector2((float)(b.X + b.W), (float)(b.Y + b.H / 2)), lifted);
            // - its width across the view (an oblique camera sees the plane stretched: the panel is as wide as its box, then turns)
            float widthM = Mathf.Abs(Vector3.Dot(right - left, fr.Cam.transform.right));
            DesignPxPerCm = DesignSize.x / Mathf.Max(1e-4f, widthM * 100f);
            // - the idle loop: the body only (the box, the line's end and the touch stay at rest)
            float idleM = widthM / (float)Math.Max(1e-6, b.W);
            var idle = fr.Cam.transform.right * (IdlePt.x * idleM) + fr.Cam.transform.up * (IdlePt.y * idleM);
            transform.SetPositionAndRotation(centre + idle, _session.MarkerSpawnRoot.rotation * Quaternion.Euler(0f, (float)Turn, IdleDeg));
            float parent = transform.parent != null ? Mathf.Max(1e-6f, transform.parent.lossyScale.x) : 1f;
            transform.localScale = new Vector3((float)SquashX, (float)SquashY, 1f) * (widthM / Mathf.Max(1f, DesignSize.x * UnitsPerPanelPx) / parent);
            Content.Show(!(Hidden || Burst));
            // - the squeezed box as seen (about its middle): the line ends on it, a touch claims it
            if (SquashX < 1 || SquashY < 1)
            {
                b = new SpotBox(b.X + b.W * (1 - SquashX) / 2, b.Y + b.H * (1 - SquashY) / 2, b.W * SquashX, b.H * SquashY);
                Box = b;
            }
            ShowGuide();
            GiveWay(fr, !(Hidden || Burst));

            // - no line while the panel is hidden, or moved over its own anchor (the whole line would lie under it)
            bool overAnchor = seenA.X > b.X && seenA.X < b.X + b.W && seenA.Y > b.Y && seenA.Y < b.Y + b.H;
            if (Hidden || Burst || overAnchor || Line == null) { Line?.Hide(); LineSeen = null; return; }
            float mPerPt = widthM / (float)Math.Max(1e-6, b.W);
            double lineCm = LineClass?.Cm ?? 0.4, lineMin = LineClass?.Min?.Px(f.W) ?? 1;
            // - the marker's centre to the body's centre as seen (the whole panel, or the main balloon), each point on its plane between
            //   the wall and the panel's (the panel and the marker draw over it: WorldLineView's sorting); seen up to the body's edge
            var body = BodySeen(b, DesignSize, Content.Body);
            double ex = body.X + body.W / 2, ey = body.Y + body.H / 2;
            var pts = WorldLineRule.SeenPoints(new SpotPoint(seenA.X, seenA.Y), new SpotPoint(ex, ey), LineKind, s, body);
            LineSeen = pts;
            _linePts.Clear();
            double full = Math.Sqrt((ex - seenA.X) * (ex - seenA.X) + (ey - seenA.Y) * (ey - seenA.Y));
            for (int i = 0; i < pts.Count; i++)
            {
                // - its plane by its share of the way to the centre
                float t = full > 1e-6 ? (float)Math.Min(1, Math.Sqrt((pts[i].X - seenA.X) * (pts[i].X - seenA.X) + (pts[i].Y - seenA.Y) * (pts[i].Y - seenA.Y)) / full) : 0f;
                _linePts.Add(i == 0 ? anchorW : fr.UnderScreen(new Vector2((float)pts[i].X, (float)pts[i].Y), Vector3.Lerp(anchorW, lifted, t)));
            }
            LineWidthSeen = ContentLineWidth.HasValue ? ContentLineWidth.Value * b.W / Math.Max(1e-6, DesignSize.x) : ScreenScale.LineWidthPx(lineCm, lineMin, fr.PtPerCm);
            Line.Draw(_linePts, (float)LineWidthSeen * mPerPt, mPerPt);
        }

        private readonly List<Vector3> _linePts = new();

        // The other places' markers under the shown box give way (WP-48, the ladder: an open panel > the markers; the Lab's
        // world.placeMarker): a marker whose touch target (its symbol as seen, at least 44 pt: zoomed in, a symbol grows past it) meets
        // the box hides and takes no tap, so nothing draws over the panel and a finger on its button never lands on a neighbour's symbol
        // (the pinch up to 90 %, On tap at 6x); its anchor never hides (WP-54)
        public const float GiveWayFadeS = 0.12f;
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

        // Whether a marker seen at `p` (pt) with a touch radius `r` (pt) gives way to a panel's box `b`: its touch target meets the box
        public static bool GivesWayTo(SpotBox b, ScreenPoint p, double r) => WorldSpotRule.Hit(b, new SpotBox(p.X - r, p.Y - r, 2 * r, 2 * r), 0);

        // A marker's touch radius as seen now (pt): its drawn radius (symbol, ring, badge, effects) on the screen, at least half the touch target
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

        // A content's body `r` (design px of a content `ds` big) as seen inside its shown box `b`: scaled with the box (squeezed too)
        public static SpotBox BodySeen(SpotBox b, Vector2 ds, Rect r)
        {
            double kx = b.W / Math.Max(1e-6, ds.x), ky = b.H / Math.Max(1e-6, ds.y);
            return new SpotBox(b.X + r.x * kx, b.Y + r.y * ky, r.width * kx, r.height * ky);
        }

        // The edge indicator on the screen's root: the chevron and the glow at the edge's point, the small panel at the burst
        private void ShowGuide()
        {
            if (Indicator == null)
            {
                var root = _layer != null ? _layer.ScreenRoot() : null;
                if (root == null) return;
                Indicator = new EdgeIndicatorView();
                Indicator.Hold(_guidePhoto, _guideName);
                Indicator.SmallTapped += () => SmallTapped?.Invoke();
                root.Add(Indicator);
            }
            double now = Time.unscaledTimeAsDouble;
            bool glass = Indicator.Glass;
            Indicator.Show(Hidden ? EdgeSide.None : Guide.Side, new Vector2((float)Guide.X, (float)Guide.Y), (float)EdgeGuideRule.ChevronAlpha(Guide.Stage, now),
                (float)EdgeGuideRule.GlowAlpha(Guide.Stage, glass, now), Burst, (float)EdgeGuideRule.PlateAlpha(Guide.Stage));
        }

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
