// The chosen place always guided, and the Show frame on wall targets.
// The card at Half (HalfTop: the sheet's top in the screen UI's points, set by the AppShell's root) guides to the chosen marker; a wall target shown
// (DC-214, WallShowTargets) gets the kit frame (Helpers Highlight) or the light run toward it (Helpers Toward). Owned by the WorldLayer, ticked once a frame. The frame is the place group's (group.Spot()); Place = the place guided (U-CL-GUIDE-WORLD).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class ChosenPlaceGuide
    {
        public const string HostName = "chosen-place-guide";

        private readonly WorldLayer _layer;
        private VisualElement _host;
        private HelperHandle _frame, _indicator;
        private Func<Vector3[]> _shown;

        internal ChosenPlaceGuide(WorldLayer layer) => _layer = layer;

        public Func<double?> HalfTop { get; set; } = () => null;

        public string Guiding { get; private set; }
        public WorldFrame Frame { get; private set; }
        public EdgeGuide Guide { get; private set; }
        public ScreenRect Area { get; private set; }
        public TsShowFrame FrameView => _frame?.Part<TsShowFrame>();
        public EdgeIndicatorView Indicator => _indicator?.Part<EdgeIndicatorView>();
        public bool InView => Guide != null && Guide.Stage == EdgeStage.InView && Frame != null && Frame.OnBand;

        public void Show(string id, Func<Vector3[]> corners, string place = null)
        {
            _shown = corners;
            ShownId = corners != null ? id : null;
            _shownPlace = corners != null ? place : null;
        }

        private string _shownPlace;

        public string Place { get; private set; }

        public string ShownId { get; private set; }

        public string Look { get; set; } = TsShowFrame.ShowLook;

        public void Clear() => Show(null, null);

        internal void Tick()
        {
            var cam = Camera.main;
            Vector3[] corners = null;
            string guiding = null, place = null;
            double? top = HalfTop?.Invoke();
            if (_shown != null)
            {
                corners = _shown();
                guiding = corners != null ? ShownId : null;
                place = guiding != null ? _shownPlace : null;
            }
            else if (top.HasValue && cam != null)
            {
                string id = SelectionEventBus.CurrentPoiId;
                if (!string.IsNullOrEmpty(id) && _layer.Session != null && _layer.Place(id).Spot()() is Vector3[] spot) { corners = spot; guiding = place = id; }
            }
            Guiding = guiding;
            Place = place;
            if (corners == null || cam == null) { Hide(); return; }
            if (!Ensure()) return;

            var f = ScreenFrame.Of(cam);
            double above = EdgeGuideRule.ScreenAboveCard(f.H, top ?? double.NaN);
            var band = _layer.Band(f);
            double t = Math.Max(0, band.Y0), b = Math.Min(above, band.Y1), l = band.X0, r = band.X1;
            if (b - t < 1 || r - l < 1) { Area = default; Hide(); return; }
            Area = new ScreenRect(l, t, r - l, b - t);
            _host.style.height = (float)b;

            var (frame, g) = WorldLayer.Aim(cam, corners, Area);
            Frame = frame;
            Guide = g;

            if (Frame.OnBand && g.Stage == EdgeStage.InView)
            {
                FrameView.Look = Look;
                FrameView.SetQuad(Frame.Quad);
                _indicator.Hide();
                return;
            }
            _frame.Hide();
            _indicator.Move(TargetOf(g, area: Area));
        }

        public static HelperTarget TargetOf(EdgeGuide g, bool small = false, ScreenRect? area = null) => new()
        {
            Area = area is ScreenRect a && a.W > 0 && a.H > 0 ? new Rect((float)a.L, (float)a.T, (float)a.W, (float)a.H) : null,
            Side = g.Side, Point = new Vector2((float)g.X, (float)g.Y), Chevron = (float)EdgeGuideRule.PlateAlpha(g.Stage), Glow = (float)EdgeGuideRule.GlowLevel(g.Stage),
            Plate = (float)EdgeGuideRule.PlateAlpha(g.Stage), Steady = EdgeGuideRule.Steady(g.Stage), Small = small,
        };

        private bool Ensure()
        {
            if (_host != null && _host.panel != null) return true;
            var root = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
            if (root == null) return false;
            _frame?.Dispose();
            _indicator?.Dispose();
            _host = new VisualElement { name = HostName, pickingMode = PickingMode.Ignore };
            _host.style.position = Position.Absolute;
            _host.style.left = 0;
            _host.style.top = 0;
            _host.style.right = 0;
            _frame = Helpers.Show(HelperKind.Highlight, HelperTarget.On(_host), this);
            _indicator = Helpers.Show(HelperKind.Toward, HelperTarget.On(_host), this);
            root.Add(_host);
            return true;
        }

        private void Hide()
        {
            Frame = null;
            Guide = null;
            _frame?.Hide();
            _indicator?.Hide();
        }

        internal void Dispose()
        {
            _frame?.Dispose();
            _indicator?.Dispose();
            _host?.RemoveFromHierarchy();
        }
    }
}
