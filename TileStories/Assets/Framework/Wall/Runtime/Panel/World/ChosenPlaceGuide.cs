using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    // The chosen place always guided (DC-80, DC-87, DC-88; the world container's implicit client «The chosen place (Half card)»), and
    // the Show frame on a wall target (DC-214, WallShowTargets). Owned by the WorldLayer, ticked in its one pass per frame.
    //   - The card at Half (HalfTop: the sheet's top in the screen UI's points, set by the AppShell's root; null = no card, Full or the
    //     Mini: nothing guides): the selected place's marker is guided in «the screen» = the camera's area above the card, inside the band
    //     (the band ends above every open control that covers the camera: the sheet, the floating chat, the Mini, the main panel; DC-289:
    //     a corner or the edge guide is never drawn over a UI panel, a marker under one gets the edge guide toward it).
    //   - In view: the App tab's Show frame (TsShowFrame) on the marker's box, its 4 corners projected each frame, at least 44 pt
    //     (WorldShowFrameRule). Off the area (turned away, or under the card: the bottom edge): the edge indicator's glow and blinking
    //     chevron (EdgeGuideRule.Always), never the small panel.
    //   - A shown wall target (Show: its world corners each frame) takes the frame whatever the card does, until Clear; off: the edge guide
    //     first. The Wall never reads the Card: the root hands HalfTop.
    public sealed class ChosenPlaceGuide
    {
        public const string HostName = "chosen-place-guide";

        private readonly WorldLayer _layer;
        private VisualElement _host;
        private TsShowFrame _frame;
        private EdgeIndicatorView _indicator;
        private Func<Vector3[]> _shown;

        internal ChosenPlaceGuide(WorldLayer layer) => _layer = layer;

        // The card's sheet top at Half (pt from the screen's top); null while the card is not at Half
        public Func<double?> HalfTop { get; set; } = () => null;

        // This frame's answers: what it guides (a place's id, a shown target's, or null), the frame drawn (null: none), the edge guide
        public string Guiding { get; private set; }
        public WorldFrame Frame { get; private set; }
        public EdgeGuide Guide { get; private set; }
        // The guiding area this frame (pt): the band inside the camera's area
        public ScreenRect Area { get; private set; }
        public TsShowFrame FrameView => _frame;
        public EdgeIndicatorView Indicator => _indicator;
        public bool InView => Guide != null && Guide.Stage == EdgeStage.InView && Frame != null && Frame.OnBand;

        // Show the frame on a wall target (its 4 world corners, top-left first, asked each frame; null: the target is gone); `id` names it
        public void Show(string id, Func<Vector3[]> corners)
        {
            _shown = corners;
            ShownId = corners != null ? id : null;
        }

        public string ShownId { get; private set; }

        public void Clear() => Show(null, null);

        // One frame (WorldLayer's pass)
        internal void Tick()
        {
            var cam = Camera.main;
            Vector3[] corners = null;
            string guiding = null;
            double? top = HalfTop?.Invoke();
            if (_shown != null)
            {
                corners = _shown();
                guiding = corners != null ? ShownId : null;
            }
            else if (top.HasValue && cam != null)
            {
                var marker = Chosen();
                if (marker != null) { corners = MarkerBox(marker, _layer.Session.MarkerSpawnRoot); guiding = marker.PoiId; }
            }
            Guiding = guiding;
            if (corners == null || cam == null) { Hide(); return; }
            if (!Ensure()) return;

            var f = ScreenFrame.Of(cam);
            double above = EdgeGuideRule.ScreenAboveCard(f.H, top ?? double.NaN);
            var band = _layer.Band(f);
            double t = Math.Max(0, band.Y0), b = Math.Min(above, band.Y1), l = band.X0, r = band.X1;
            // - no camera left (the card at Full covers it): nothing to frame or point at
            if (b - t < 1 || r - l < 1) { Area = default; Hide(); return; }
            Area = new ScreenRect(l, t, r - l, b - t);
            // - the host ends at the area's bottom: the edge indicator's bottom edge is the band's (the sheet's or a panel's top, DC-289)
            _host.style.height = (float)b;

            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            var seen = new ScreenPoint[4];
            for (int i = 0; i < 4; i++) seen[i] = WorldShowFrameRule.Project(corners[i], vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            Frame = WorldShowFrameRule.Of(seen, Area);
            var c = Frame.Toward;
            var g = EdgeGuideRule.Always(new ScreenPoint(c.X - l, c.Y - t, c.Behind), Area.W, Area.H);
            g.X += l;
            g.Y += t;
            Guide = g;

            if (Frame.OnBand && g.Stage == EdgeStage.InView)
            {
                _frame.SetQuad(Frame.Quad);
                _indicator.Show(EdgeSide.None, Vector2.zero, 0, 0, false);
                return;
            }
            _frame.Clear();
            double now = Time.unscaledTimeAsDouble;
            bool still = ThemeController.Motion == MotionLevel.Reduced;
            float chevron = still ? 1f : (float)EdgeGuideRule.ChevronAlpha(g.Stage, now);
            float glow = still ? 1f : (float)EdgeGuideRule.GlowAlpha(g.Stage, _indicator.Glass, now);
            _indicator.Show(g.Side, new Vector2((float)g.X, (float)g.Y), chevron, glow, false, (float)EdgeGuideRule.PlateAlpha(g.Stage));
        }

        // The selected place's marker on this wall (null: none selected, or not spawned)
        private MarkerView Chosen()
        {
            string id = SelectionEventBus.CurrentPoiId;
            if (string.IsNullOrEmpty(id) || _layer.Session == null) return null;
            foreach (var m in _layer.Session.SpawnedMarkers)
                if (m != null && m.PoiId == id && m.gameObject.activeInHierarchy) return m;
            return null;
        }

        // The frame's room round the marker's ring (a share of its size each side: the corners never touch the ring)
        public const float Room = 1.15f;
        // The selection ring's share of the disc (MarkerView's layout default), and the disc's share of the symbol's rect (its shape
        // sprite's transparent margin: measured on the LivingRoom's prints, U-DC11)
        public const float MarkerRing = 1.18f, DiscShare = 0.66f;

        // A marker's box on the wall's plane: its symbol with its ring (never the effects' envelope or the badge: the corners hug what is
        // seen at rest) and the room; WorldShowFrameRule grows it to 44 pt
        public static Vector3[] MarkerBox(MarkerView m, Transform root)
        {
            return WorldShowFrameRule.Square(m.SymbolCentreWorld, root.right, root.up, m.SymbolDiameterWorld * DiscShare * MarkerRing * Room);
        }

        // The host over the screen UI (the camera's area), the frame and the indicator in it
        private bool Ensure()
        {
            if (_host != null && _host.panel != null) return true;
            var root = _layer.ScreenRoot();
            if (root == null) return false;
            _host = new VisualElement { name = HostName, pickingMode = PickingMode.Ignore };
            _host.style.position = Position.Absolute;
            _host.style.left = 0;
            _host.style.top = 0;
            _host.style.right = 0;
            _frame = new TsShowFrame();
            _indicator = new EdgeIndicatorView();
            _host.Add(_frame);
            _host.Add(_indicator);
            root.Add(_host);
            return true;
        }

        private void Hide()
        {
            Frame = null;
            Guide = null;
            _frame?.Clear();
            _indicator?.Show(EdgeSide.None, Vector2.zero, 0, 0, false);
        }

        internal void Dispose() => _host?.RemoveFromHierarchy();
    }
}
