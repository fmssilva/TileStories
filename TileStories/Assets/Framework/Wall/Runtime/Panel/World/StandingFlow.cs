// Where the visitor stands for the piece in hand, applied each frame.
// One per WorldLayer, ticked with it: the newest laid piece (or its gallery entry) gives the spots' union; the camera's pose and fields of view, the wall's safe spots and Too close
// go through StandingRule; it draws nothing: the lead piece's aids ask the helpers' owner for the visitor figure (Helpers Walk, a 3D helper: Figure, its feet about its height above the free area's foot (FigureFoot: clear of the Guide, room for a back run), its way on the floor (a diagonal when both axes are off, StandingRule.Way), ArrivedAt; wall.hints; Too close always), the pill goes to the notices' dock (StandingPillView). PoseStandIn: the stage's and tests' visitor. A TooFar arrangement asks the visitor to come closer. The flat wall has no visitor position (§19, U-WC2-8c): no hint, chevron nor pill. U-WORLD-FACES: the lead piece's face (WorldPiece.Wall) is the visitor's frame; each piece's box is measured on its own face (the developed x).
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class StandingFlow
    {
        private readonly WorldLayer _layer;
        private StandingStatus _status = new();

        internal StandingFlow(WorldLayer layer) => _layer = layer;

        public Func<Vector3?> PoseStandIn { get; set; }
        public WorldPiece Lead { get; private set; }
        public StandSpot Best { get; private set; }
        public double Along { get; private set; }
        public double Back { get; private set; }
        public double AutoM { get; private set; }
        public StandingHint Hint => _status.Hint;
        public StandingHint Shown { get; private set; }
        public StandingHint Pill { get; private set; }
        public string PillWord => StandingRule.Word(Pill);

        public static bool HintsOn
        {
            get
            {
                var keys = AppSettings.Service;
                return keys == null || keys.Bool(WallRegistrations.Hints);
            }
        }

        public double ArrivedAt { get; private set; } = double.NaN;

        public EdgeSide SideFor(WorldPiece piece) =>
            piece != null && piece == Lead && Shown != StandingHint.Ok ? StandingRule.Side(Shown) : EdgeSide.None;

        public Vector3 WayFor(WorldPiece piece, Transform wall)
        {
            if (piece == null || piece != Lead || Shown == StandingHint.Ok || wall == null) return Vector3.zero;
            var w = StandingRule.Way(Shown, Along - Best.Along, Back - Best.Back);
            return wall.right.normalized * (float)w.Along + wall.forward.normalized * (float)w.Into;
        }

        public float? ArrivedFor(WorldPiece piece) =>
            piece != null && piece == Lead && Shown == StandingHint.Ok && !double.IsNaN(ArrivedAt) ? (float)(Time.unscaledTimeAsDouble - ArrivedAt) : null;

        public void Forget()
        {
            _status = new StandingStatus();
            Lead = null;
            Shown = Pill = StandingHint.Ok;
            ArrivedAt = double.NaN;
        }

        internal void Tick(double dt)
        {
            var cam = Camera.main;
            var session = _layer.Session;
            var lead = Lead;
            Lead = session != null ? Newest() : null;
            var wall = Lead != null ? Lead.Wall : null;
            if (cam == null || cam.orthographic || wall == null || Lead == null)
            {
                Forget();
                return;
            }
            var entry = Entry(Lead);
            float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
            Vector3 right = wall.right.normalized, normal = wall.forward.normalized;
            foreach (var p in entry)
            {
                var own = p.Wall;
                Vector3 r = own.right.normalized, up = own.up.normalized;
                foreach (var c in p.Spot ?? p.Corners(own))
                {
                    var d = c - own.position;
                    float a = Vector3.Dot(d, r), u = Vector3.Dot(d, up);
                    (x0, x1, y0, y1) = (Mathf.Min(x0, a), Mathf.Max(x1, a), Mathf.Min(y0, u), Mathf.Max(y1, u));
                }
            }
            var visitor = PoseStandIn?.Invoke() ?? cam.transform.position;
            var rel = visitor - wall.position;
            Along = Vector3.Dot(rel, right);
            Back = Mathf.Abs(Vector3.Dot(rel, normal));
            double vfov = cam.fieldOfView, hfov = StandingRule.Hfov(vfov, cam.aspect);
            AutoM = StandingRule.Distance(x1 - x0, y1 - y0, hfov, vfov, WorldClassResolver.FillOf(_layer.World, _layer.App));
            var standing = session.Config?.standing ?? new WallStanding();
            Best = StandingRule.Best((x0 + x1) / 2, AutoM, Lead.Item.World?.stand_m ?? -1, Spots(standing), standing.too_close_m);
            _status = StandingRule.Step(_status, new StandingInput
            {
                Dt = dt,
                Tracking = _layer.OffWall.View == WallView.OnWall,
                Along = Along,
                Back = Back,
                Best = Best,
                TooCloseM = standing.too_close_m,
                TooFar = _layer.Arranged?.TooFar ?? false,
            });
            bool hints = HintsOn;
            var was = Shown;
            Shown = _status.Hint == StandingHint.TooClose || hints ? _status.Hint : StandingHint.Ok;
            bool onWall = _layer.OffWall.View == WallView.OnWall;
            if (Shown != StandingHint.Ok || !onWall) ArrivedAt = double.NaN;
            else if (was != StandingHint.Ok && _status.Hint == StandingHint.Ok && hints && lead == Lead) ArrivedAt = Time.unscaledTimeAsDouble;
            Pill = _status.Pill == StandingHint.TooClose || hints ? _status.Pill : StandingHint.Ok;
        }

        public const float FigureM = 1.2f, FigureShare = 0.6f, FigureFoot = 1.1f;

        public static HelperTarget Figure(Camera cam, Transform wall, Rect area, Vector3 way, float? arrived, string size = null)
        {
            if (cam == null || wall == null || way == Vector3.zero && !arrived.HasValue) return default;
            size ??= Helpers.FigureSize;
            var frame = ScreenFrame.Of(cam);
            float pt = TsHelperFigure.SizePt(size);
            var ray = cam.ScreenPointToRay(frame.ToPx(new Vector2(area.center.x, area.yMax - pt * FigureFoot)));
            var plane = new Plane(wall.forward, wall.position);
            float toWall = plane.Raycast(ray, out float hit) && hit > 0f ? hit : FigureM / FigureShare;
            var feet = ray.GetPoint(Mathf.Min(FigureM, toWall * FigureShare));
            var a = frame.ToPt(cam.WorldToScreenPoint(feet));
            var b = frame.ToPt(cam.WorldToScreenPoint(feet + cam.transform.right * 0.1f));
            return new HelperTarget
            {
                At = feet, Way = way, Eye = cam.transform.position, Up = Vector3.up, PtPerM = (a - b).magnitude / 0.1f, Arrived = arrived, Size = size,
            };
        }

        public static List<StandSpot> Spots(WallStanding standing)
        {
            var o = new List<StandSpot>();
            if (standing?.spots == null) return o;
            foreach (var s in standing.spots)
                if (s != null) o.Add(new StandSpot(s.x_m, s.back_m, Math.Min(s.reach_from_m, s.reach_to_m), Math.Max(s.reach_from_m, s.reach_to_m)));
            return o;
        }

        private WorldPiece Newest()
        {
            WorldPiece best = null;
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && !p.Returning && (best == null || p.Order > best.Order)) best = p;
            return best;
        }

        private List<WorldPiece> Entry(WorldPiece lead)
        {
            var o = new List<WorldPiece> { lead };
            string entry = lead.Item.Entry;
            if (string.IsNullOrEmpty(entry)) return o;
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && p != lead && !p.Returning && p.Item.Entry == entry) o.Add(p);
            return o;
        }
    }
}
