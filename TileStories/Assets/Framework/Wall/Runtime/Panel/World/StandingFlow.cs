// Where the visitor stands for the piece in hand, applied each frame.
// One per WorldLayer, ticked with it: the newest laid piece (or its gallery entry) gives the spots' union; the camera's pose and fields of view, the wall's safe spots and Too close
// go through StandingRule; it draws nothing: the lead piece's aids ask the helpers' owner for the person's run (Helpers Walk; wall.hints; Too close always), the pill goes to the notices' dock (StandingPillView). PoseStandIn: the stage's and tests' visitor. A TooFar arrangement asks the visitor to come closer. The flat wall has no visitor position (§19, U-WC2-8c): no hint, chevron nor pill. U-WORLD-FACES: the lead piece's face (WorldPiece.Wall) is the visitor's frame; each piece's box is measured on its own face (the developed x).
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

        public EdgeSide SideFor(WorldPiece piece) =>
            piece != null && piece == Lead && Shown != StandingHint.Ok ? StandingRule.Side(Shown) : EdgeSide.None;

        public void Forget()
        {
            _status = new StandingStatus();
            Lead = null;
            Shown = Pill = StandingHint.Ok;
        }

        internal void Tick(double dt)
        {
            var cam = Camera.main;
            var session = _layer.Session;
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
            Shown = _status.Hint == StandingHint.TooClose || hints ? _status.Hint : StandingHint.Ok;
            Pill = _status.Pill == StandingHint.TooClose || hints ? _status.Pill : StandingHint.Ok;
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
