// Azu's figure on the wall, a client of the world container.
// Ticked in the WorldLayer's one pass after the chosen-place guide (it reads that pass's frame and edge guide); drawn on the Screen UI row (WorldLayers.Root: Azu is screen UI, s20h).
// Home: his corner at the band's bottom left (AzuWorldSpot.Home), idle; the root shows him only while he is home or on the wall; at home with no room off an open panel or a side row he steps out (Crowded: no spot taken).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class AzuWorldView
    {
        public const string HostName = "azu-world", FigureName = "azu-world-figure", TrailName = "azu-world-comet";
        public const string TrailFadeToken = "--ts-duration-trail-fade";
        public static float TrailFadeS => KitTheme.Number(TrailFadeToken);

        private readonly WorldLayer _layer;
        private VisualElement _host, _figure, _still;
        private TsComet _comet;
        private HelperHandle _trail;
        private ScreenPoint? _at;
        private string _key = "", _dressed, _side;
        private double _phase;
        private float _last = -1f, _arrivedAt = -1f;

        internal AzuWorldView(WorldLayer layer)
        {
            _layer = layer;
            Reduced = () => !UiMotion.Plays(_host, MotionRule.Travel);
        }

        public Action<VisualElement, string> Dress { get; set; }
        public Func<bool> Walks { get; set; } = () => false;
        public Func<WorldCell> Cell { get; set; } = () => null;
        public Func<bool> Shows { get; set; } = () => false;
        public Func<bool> Reduced { get; set; }
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        public AzuWorldPlace Place { get; private set; }
        public bool Seen { get; private set; }
        public bool Walking { get; private set; }
        public bool Arrived { get; private set; } = true;
        public string Pose { get; private set; } = AzuWorldSpot.Idle;
        public bool FacesLeft { get; private set; }
        public bool Out { get; private set; }
        public SpotBox Box { get; private set; }
        public double SeenPt { get; private set; }
        public double ReachPt { get; private set; }
        public SpotBox HomeBox { get; private set; }
        public SpotBox? Spot => Seen ? Box : _host != null && Shows() && HomeBox.W > 0 && !Crowded ? HomeBox : (SpotBox?)null;
        public bool Crowded { get; private set; }
        public VisualElement Figure => _figure;
        public TsComet Trail => _comet;

        public Vector2? HomeCentre => Seen || _host != null && Shows() && HomeBox.W > 0 ? new Vector2((float)(HomeBox.X + HomeBox.W / 2), (float)(HomeBox.Y + HomeBox.H / 2)) : (Vector2?)null;
        public Vector2? At => Seen && Out ? new Vector2((float)(Box.X + Box.W / 2), (float)(Box.Y + Box.H / 2)) : (Vector2?)null;

        internal void Tick()
        {
            var cam = Camera.main;
            float now = Clock();
            float dt = _last < 0f ? 0f : Mathf.Min(0.1f, now - _last);
            _last = now;
            if (cam == null || _layer.Session == null || !Shows()) { Away(); return; }
            if (!Ensure()) return;

            var f = ScreenFrame.Of(cam);
            var band = _layer.Band(f);
            var cls = WorldClassResolver.Of(WorldClasses.Azu, Cell(), _layer.World, _layer.App);
            var root = _layer.Session.MarkerSpawnRoot;
            double ptPerCm = PtPerCm(cam, f, root);
            double d = ptPerCm > 0 ? ScreenScale.DistanceM(f.W, ptPerCm) : 1;
            SeenPt = AzuWorldSpot.SeenPt(cls, d, f.W, Math.Min(f.W, f.H));
            var (w, h) = AzuWorldSpot.BoxOf(SeenPt);
            var obstacles = Obstacles(cam, f, band);
            HomeBox = AzuWorldSpot.Home(band, w, h, obstacles);
            Crowded = Kept().Exists(k => WorldSpotRule.Hit(HomeBox, k, 0));

            var chosen = _layer.Chosen;
            AzuWorldTarget? target = null;
            string shown = chosen.ShownId;
            if (shown != null && chosen.Guiding == shown)
            {
                if (chosen.Frame != null && chosen.Frame.OnBand && chosen.Frame.Quad != null) target = new AzuWorldTarget(true, Bounds(chosen.Frame.Quad), EdgeSide.None, default);
                else if (chosen.Guide != null) target = new AzuWorldTarget(false, default, chosen.Guide.Side, new ScreenPoint(chosen.Guide.X, chosen.Guide.Y));
            }
            double reach = ReachPt = ScreenScale.ReachPx(null, ptPerCm);
            var place = AzuWorldSpot.Place(target, Walks(), band, HomeBox, obstacles, reach, _side);
            if (place.Side != null) _side = place.Side;
            Place = place;

            string key = place.Kind + "|" + (place.Out ? shown : "");
            var dest = new ScreenPoint(place.Box.X + place.Box.W / 2, place.Box.Y + place.Box.H / 2);
            if (key != _key) { _key = key; Arrived = false; }
            _at ??= new ScreenPoint(HomeBox.X + HomeBox.W / 2, HomeBox.Y + HomeBox.H / 2);
            double lift = 0;
            bool reduced = Reduced();
            if (reduced || Arrived)
            {
                if (!Arrived) _arrivedAt = now;
                _at = dest;
                Arrived = true;
                Walking = false;
                if (reduced) _comet.Clear();
            }
            else
            {
                var (at, arrived, l, ph) = AzuWorldSpot.Step(_at.Value, dest, dt, h, _phase);
                Walking = !arrived;
                FacesLeft = at.X < _at.Value.X - 0.01 || (Math.Abs(at.X - _at.Value.X) <= 0.01 && FacesLeft);
                _at = at;
                _phase = ph;
                lift = l;
                if (arrived) { Arrived = true; _arrivedAt = now; }
                else _comet.Add(new Vector2((float)at.X, (float)(at.Y + h * 0.3)));
            }
            Out = place.Out || !Arrived;
            if (Arrived) FacesLeft = place.FacesLeft;
            Pose = Walking ? AzuWorldSpot.Walk : place.Pose;
            if (Arrived && _arrivedAt >= 0f)
            {
                float after = now - _arrivedAt;
                _comet.Fade = 1f - Mathf.Clamp01(after / TrailFadeS);
                if (after >= TrailFadeS) _comet.Clear();
            }
            else _comet.Fade = 1f;

            Box = new SpotBox(_at.Value.X - w / 2, _at.Value.Y - h / 2 - lift, w, h);
            bool hidden = cls != null && cls.Hide == WorldHide.Hide && ScreenBandRule.MiddleUnder(band, new ScreenRect(Box.X, Box.Y, Box.W, Box.H))
                || !place.Out && Arrived && Crowded;
            Draw(!hidden);
        }

        private void Away()
        {
            Seen = false;
            Out = false;
            Walking = false;
            Arrived = true;
            _at = null;
            _key = "";
            _comet?.Clear();
            if (_figure != null) _figure.style.display = DisplayStyle.None;
        }

        private void Draw(bool shown)
        {
            Seen = shown;
            _figure.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            _figure.style.left = (float)Box.X;
            _figure.style.top = (float)Box.Y;
            _figure.style.width = (float)Box.W;
            _figure.style.height = (float)Box.H;
            _figure.style.scale = new Scale(new Vector3(FacesLeft ? -1f : 1f, 1f, 1f));
            if (_dressed != Pose)
            {
                _dressed = Pose;
                Dress?.Invoke(_still, Pose);
            }
        }

        private List<SpotBox> Kept()
        {
            var o = new List<SpotBox>();
            foreach (var p in _layer.Panels)
                if (p != null && p.Shown) o.Add(p.Box);
            foreach (var r in _layer.Rows(WorldRow.Side)) o.Add(new SpotBox(r.L, r.T, r.W, r.H));
            return o;
        }

        private List<SpotBox> Obstacles(Camera cam, ScreenFrame f, ScreenBand band)
        {
            var o = new List<SpotBox>();
            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            void Add(Vector3[] corners, double min)
            {
                if (corners == null) return;
                double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
                foreach (var c in corners)
                {
                    var p = WorldShowFrameRule.Project(c, vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
                    if (p.Behind) return;
                    x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
                }
                double gx = Math.Max(0, min - (x1 - x0)) / 2, gy = Math.Max(0, min - (y1 - y0)) / 2;
                o.Add(new SpotBox(x0 - gx, y0 - gy, x1 - x0 + 2 * gx, y1 - y0 + 2 * gy));
            }
            foreach (var m in _layer.Session.SpawnedMarkers)
            {
                if (m == null || !m.gameObject.activeInHierarchy || m.GivenWay) continue;
                Add(ChosenPlaceGuide.MarkerBox(m), ShowFrameRule.PointSize);
                Add(m.LabelCornersWorld(), 0);
            }
            foreach (var p in _layer.Panels)
                if (p != null && p.Shown) o.Add(p.Box);
            foreach (var r in _layer.Rows(WorldRow.Side)) o.Add(new SpotBox(r.L, r.T, r.W, r.H));
            foreach (var r in band.Obstacles) o.Add(new SpotBox(r.L, r.T, r.W, r.H));
            return o;
        }

        private static double PtPerCm(Camera cam, ScreenFrame f, Transform root)
        {
            if (root == null) return 0;
            var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
            var a = WorldShowFrameRule.Project(root.position, vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            var b = WorldShowFrameRule.Project(root.position + root.right.normalized * 0.01f, vp, cam.pixelWidth, cam.pixelHeight, f.PtPerPx);
            if (a.Behind || b.Behind) return 0;
            return Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
        }

        private static ScreenRect Bounds(Vector2[] q)
        {
            float x0 = Mathf.Min(Mathf.Min(q[0].x, q[1].x), Mathf.Min(q[2].x, q[3].x)), x1 = Mathf.Max(Mathf.Max(q[0].x, q[1].x), Mathf.Max(q[2].x, q[3].x));
            float y0 = Mathf.Min(Mathf.Min(q[0].y, q[1].y), Mathf.Min(q[2].y, q[3].y)), y1 = Mathf.Max(Mathf.Max(q[0].y, q[1].y), Mathf.Max(q[2].y, q[3].y));
            return new ScreenRect(x0, y0, x1 - x0, y1 - y0);
        }

        private bool Ensure()
        {
            if (_host != null && _host.panel != null) return true;
            var root = WorldLayers.Root(_layer, WorldLayerId.ScreenUi);
            if (root == null) return false;
            _host = new VisualElement { name = HostName, pickingMode = PickingMode.Ignore };
            _host.StretchToParentSize();
            _trail?.Dispose();
            _trail = Helpers.Show(HelperKind.Trail, HelperTarget.On(_host, TrailName), this);
            _comet = _trail.Part<TsComet>();
            _figure = new VisualElement { name = FigureName, pickingMode = PickingMode.Ignore };
            _figure.style.position = Position.Absolute;
            _figure.style.display = DisplayStyle.None;
            _still = new VisualElement { pickingMode = PickingMode.Ignore };
            _still.StretchToParentSize();
            _still.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            _still.style.backgroundRepeat = new BackgroundRepeat(Repeat.NoRepeat, Repeat.NoRepeat);
            _figure.Add(_still);
            _host.Add(_figure);
            root.Add(_host);
            _dressed = null;
            return true;
        }

        internal void Dispose()
        {
            _trail?.Dispose();
            _host?.RemoveFromHierarchy();
        }
    }
}
