using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    // The chosen place always guided, and the Show frame on wall targets.
    // the Show frame on a wall target (DC-214, WallShowTargets). Owned by the WorldLayer, ticked in its one pass per frame.
    //   - The card at Half (HalfTop: the sheet's top in the screen UI's points, set by the AppShell's root; null = no card, Full or the
    public sealed class ChosenPlaceGuide
    {
        public const string HostName = "chosen-place-guide";

        private readonly WorldLayer _layer;
        private VisualElement _host;
        private TsShowFrame _frame;
        private EdgeIndicatorView _indicator;
        private Func<Vector3[]> _shown;

        internal ChosenPlaceGuide(WorldLayer layer) => _layer = layer;

        public Func<double?> HalfTop { get; set; } = () => null;

        public string Guiding { get; private set; }
        public WorldFrame Frame { get; private set; }
        public EdgeGuide Guide { get; private set; }
        public ScreenRect Area { get; private set; }
        public TsShowFrame FrameView => _frame;
        public EdgeIndicatorView Indicator => _indicator;
        public bool InView => Guide != null && Guide.Stage == EdgeStage.InView && Frame != null && Frame.OnBand;

        public void Show(string id, Func<Vector3[]> corners)
        {
            _shown = corners;
            ShownId = corners != null ? id : null;
        }

        public string ShownId { get; private set; }

        public string Look { get; set; } = TsShowFrame.ShowLook;

        public void Clear() => Show(null, null);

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
            if (b - t < 1 || r - l < 1) { Area = default; Hide(); return; }
            Area = new ScreenRect(l, t, r - l, b - t);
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
                _frame.Look = Look;
                _frame.SetQuad(Frame.Quad);
                _indicator.Show(EdgeSide.None, Vector2.zero, 0, 0, false);
                return;
            }
            _frame.Clear();
            double now = Time.unscaledTimeAsDouble;
            bool still = UiMotion.Of(_frame, MotionRule.Cue) != MotionForm.Play;
            float chevron = still ? 1f : (float)EdgeGuideRule.ChevronAlpha(g.Stage, now);
            float glow = still ? 1f : (float)EdgeGuideRule.GlowAlpha(g.Stage, _indicator.Glass, now);
            _indicator.Show(g.Side, new Vector2((float)g.X, (float)g.Y), chevron, glow, false, (float)EdgeGuideRule.PlateAlpha(g.Stage));
        }

        private MarkerView Chosen()
        {
            string id = SelectionEventBus.CurrentPoiId;
            if (string.IsNullOrEmpty(id) || _layer.Session == null) return null;
            foreach (var m in _layer.Session.SpawnedMarkers)
                if (m != null && m.PoiId == id && m.gameObject.activeInHierarchy) return m;
            return null;
        }

        public const float Room = 1.15f;
        public const float MarkerRing = 1.18f, DiscShare = 0.66f;

        public static Vector3[] MarkerBox(MarkerView m, Transform root)
        {
            return WorldShowFrameRule.Square(m.SymbolCentreWorld, root.right, root.up, m.SymbolDiameterWorld * DiscShare * MarkerRing * Room);
        }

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
