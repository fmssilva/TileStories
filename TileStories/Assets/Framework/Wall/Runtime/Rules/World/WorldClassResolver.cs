// World class, snap, lost wall wait, flights, fill, handling, arrange, by level.
// Its cell > the wall's world.json > the App tab's app/world.json > WorldClasses; MarkerCmOf (a marker in front of a flat wall): wall > app > WorldDepth.MarkerCm; PanelCmOf (the wall panel): wall > app > WorldDepth.PanelCm; SnapOverlapOf, HoldOf, KeepOf, AskAfterOf, FadeAfterOf, FoundForOf, PlanAfterOf, FillOf, HandlingOf, ArrangeOf: wall > app > code; FlyOf: wall > app > the theme's token.
using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;

namespace TileStories.Wall
{
    public static class WorldClassResolver
    {
        public static WorldClassEntry Of(string cls, WorldCell cell = null, WorldDocument wall = null, WorldDocument app = null)
        {
            var d = WorldClasses.Of(cls);
            if (d == null) return null;
            var rows = new[] { cell, wall?.classes?.Of(cls), app?.classes?.Of(cls) };
            float? Num(Func<WorldCell, float> f)
            {
                foreach (var r in rows) if (r != null && WorldCell.IsSet(f(r))) return f(r);
                return null;
            }
            string Key(Func<WorldCell, string> f)
            {
                foreach (var r in rows) if (r != null && WorldCell.IsSet(f(r))) return f(r);
                return null;
            }
            var mode = Key(r => r.turn_mode) is string mk && TryMode(mk, out var m) ? m : d.TurnMode;
            double? cap = mode == WorldTurnMode.Cap ? (double?)Num(r => r.turn_cap) ?? Rule(wall, app, w => w.turn_cap) ?? d.TurnCap ?? DefaultCap : null;
            double? cm = (double?)Num(r => r.size_cm) ?? d.Cm;
            var min = Num(r => r.size_min) is float mn ? new WorldLimit(mn, d.Min?.Unit ?? WorldUnit.Px) : d.Min;
            var max = Num(r => r.size_max) is float mx ? new WorldLimit(mx, d.Max?.Unit ?? WorldUnit.Px) : d.Max;
            string hk = Key(r => r.hide) ?? (WorldCell.IsSet(wall?.hide) ? wall.hide : WorldCell.IsSet(app?.hide) ? app.hide : null);
            var hide = hk != null && TryHide(hk, out var h) ? h : d.Hide;
            double? line = d.LineCm.HasValue ? (double?)Num(r => r.line_cm) ?? d.LineCm : null;
            double? open = null, follow = null;
            WorldLimit? pinch = d.PinchMax;
            if (d.OpenCm.HasValue)
            {
                open = (double?)Num(r => r.size_open_cm) ?? d.OpenCm;
                if (open <= 0) open = null;
                follow = Math.Max(0, Math.Min(1, (double?)Num(r => r.follow) ?? d.Follow));
                if (Num(r => r.pinch_max) is float pm) pinch = new WorldLimit(pm, WorldUnit.Percent);
            }
            return new WorldClassEntry(d.Key, d.Name, d.Who, mode, cap, cm, min, max, hide, line, open, follow ?? d.Follow, pinch);
        }

        private static double? Rule(WorldDocument wall, WorldDocument app, Func<WorldDocument, float> f) =>
            wall != null && WorldCell.IsSet(f(wall)) ? f(wall) : app != null && WorldCell.IsSet(f(app)) ? f(app) : (double?)null;

        private static double? Own(float? v) => v.HasValue && WorldCell.IsSet(v.Value) ? v.Value : (double?)null;

        public const double DefaultCap = 30;

        public static float MarkerCmOf(WorldDocument wall, WorldDocument app = null) =>
            (float)(Own(wall?.classes?.Of(WorldClasses.Marker)?.lift_cm) ?? Own(app?.classes?.Of(WorldClasses.Marker)?.lift_cm) ?? WorldDepth.MarkerCm);

        public static float PanelCmOf(WorldDocument wall, WorldDocument app = null) =>
            (float)(Own(wall?.classes?.Of(WorldClasses.Panel)?.lift_cm) ?? Own(app?.classes?.Of(WorldClasses.Panel)?.lift_cm) ?? WorldDepth.PanelCm);

        public const double DefaultMargin = 16;
        public static double MarginOf(WorldDocument wall, WorldDocument app = null) => Rule(wall, app, w => w.band_margin) ?? DefaultMargin;

        public const double DefaultSqueezeM = 2;
        public const double DefaultBurstM = 4;
        public static (double SqueezeM, double BurstM) GuideOf(WorldDocument wall, WorldDocument app = null, WorldCell cell = null)
        {
            double s = Own(cell?.guide_squeeze_m) ?? Rule(wall, app, w => w.guide_squeeze_m) ?? DefaultSqueezeM;
            double b = Own(cell?.guide_burst_m) ?? Rule(wall, app, w => w.guide_burst_m) ?? DefaultBurstM;
            return b > s && s > 0 ? (s, b) : (DefaultSqueezeM, DefaultBurstM);
        }

        public static double SnapOverlapOf(WorldDocument wall, WorldDocument app = null)
        {
            double? v = Rule(wall, app, w => w.placing?.snap_overlap ?? WorldCell.Empty);
            return v.HasValue && v.Value > 0 && v.Value <= 1 ? v.Value : PlacingAids.VisitOverlap;
        }

        public const string Follow = "follow", Stay = "stay";

        public static PlacingHold HoldOf(WorldDocument wall, WorldDocument app = null)
        {
            string k = WorldCell.IsSet(wall?.placing?.hold) ? wall.placing.hold : WorldCell.IsSet(app?.placing?.hold) ? app.placing.hold : "";
            return string.Equals(k?.Trim(), Stay, StringComparison.OrdinalIgnoreCase) ? PlacingHold.Stay : PlacingHold.Follow;
        }

        public static KeepShares KeepOf(WorldDocument wall, WorldDocument app = null)
        {
            double k = Rule(wall, app, w => w.placing?.keep_share ?? WorldCell.Empty) ?? SnapAidRule.KeepDefault;
            double b = Rule(wall, app, w => w.placing?.back_share ?? WorldCell.Empty) ?? SnapAidRule.BackDefault;
            return k > 0 && b > k && b <= 1 ? new KeepShares(k, b) : KeepShares.Default;
        }

        public static HandlingLimits HandlingOf(WorldDocument wall, WorldDocument app = null)
        {
            double Of(Func<WorldHandling, float> f, double code) => Rule(wall, app, w => w.handling != null ? f(w.handling) : WorldCell.Empty) ?? code;
            double Mag(Func<WorldMagnet, float> f, double code) => Of(h => h.magnet != null ? f(h.magnet) : WorldCell.Empty, code);
            return new HandlingLimits(Of(h => h.size_min, HandlingLimits.SizeMinDefault), Of(h => h.size_max, HandlingLimits.SizeMaxDefault),
                Of(h => h.turn_deg_cm, HandlingLimits.DegPerCmDefault), Of(h => h.inertia_s, HandlingLimits.InertiaDefault), Of(h => h.tilt_max, HandlingLimits.TiltMaxDefault),
                Mag(m => m.pos_cm, HandlingLimits.MagnetCmDefault), Mag(m => m.rot_deg, HandlingLimits.MagnetTwistDefault), Mag(m => m.tilt_deg, HandlingLimits.MagnetTiltDefault),
                Mag(m => m.scale, HandlingLimits.MagnetScaleDefault), Of(h => h.controls_hide_s, HandlingLimits.HideDefault),
                -Of(h => h.depth_behind_m, -HandlingLimits.DepthMinDefault), Of(h => h.depth_max_m, HandlingLimits.DepthMaxDefault),
                Of(h => h.near_m, HandlingLimits.NearDefault), Of(h => h.gizmo_hide_s, HandlingLimits.GizmoHideDefault));
        }

        public static ArrangeShares ArrangeOf(WorldDocument wall, WorldDocument app = null)
        {
            double Of(Func<WorldArrange, float> f, double code) => Rule(wall, app, w => w.arrange != null ? f(w.arrange) : WorldCell.Empty) ?? code;
            var a = new ArrangeShares(Of(x => x.overlap, ArrangeShares.OverlapDefault), Of(x => x.overlap_max, ArrangeShares.MaxDefault), Of(x => x.step_cm, ArrangeShares.LayerCmDefault),
                Of(x => x.min_cm, ArrangeShares.MinCmDefault), (int)Math.Round(Of(x => x.at_most, ArrangeShares.AtMostDefault)));
            return a.Valid ? a : ArrangeShares.Default;
        }

        public static double FlyOf(FlyKind kind, WorldDocument wall, WorldDocument app = null)
        {
            Func<WorldDocument, float> ms = kind switch
            {
                FlyKind.Item => w => w.fly?.item_ms ?? WorldCell.Empty,
                FlyKind.Print => w => w.fly?.print_ms ?? WorldCell.Empty,
                _ => w => w.fly?.switch_ms ?? WorldCell.Empty,
            };
            double? v = Rule(wall, app, ms);
            return v.HasValue && v.Value > 0 ? v.Value / 1000.0 : WorldFlyRule.Seconds(kind);
        }

        public static double AskAfterOf(WorldDocument wall, WorldDocument app = null) => OffWallOf(wall, app, w => w.ask_after_s, WallViewRule.AskAfterS);

        public static double FadeAfterOf(WorldDocument wall, WorldDocument app = null) => OffWallOf(wall, app, w => w.fade_after_s, WallViewRule.FadeAfterS);

        public static double FoundForOf(WorldDocument wall, WorldDocument app = null) => OffWallOf(wall, app, w => w.found_s, WallViewRule.FoundForS);

        public static double PlanAfterOf(WorldDocument wall, WorldDocument app = null) => OffWallOf(wall, app, w => w.plan_after_s, WallViewRule.PlanAfterS);

        private static double OffWallOf(WorldDocument wall, WorldDocument app, Func<WorldOffWall, float> cell, double code)
        {
            double? v = Rule(wall, app, w => w.off_wall != null ? cell(w.off_wall) : WorldCell.Empty);
            return v.HasValue && v.Value > 0 ? v.Value : code;
        }

        public static double FillOf(WorldDocument wall, WorldDocument app = null)
        {
            double? v = Rule(wall, app, w => w.standing?.fill ?? WorldCell.Empty);
            return v.HasValue && v.Value > 0 ? Math.Clamp(v.Value, StandingRule.FillMin, StandingRule.FillMax) : StandingRule.FillDefault;
        }

        public static List<string> Changed(string cls, WorldCell cell)
        {
            var o = new List<string>();
            var d = WorldClasses.Of(cls);
            if (d == null || cell == null) return o;
            string Unit(WorldLimit? l) => l.HasValue && l.Value.Unit == WorldUnit.Percent ? " %" : " px";
            if (WorldCell.IsSet(cell.turn_mode)) o.Add("turn: " + cell.turn_mode);
            if (WorldCell.IsSet(cell.turn_cap)) o.Add("turn up to " + N(cell.turn_cap) + " deg");
            if (WorldCell.IsSet(cell.size_cm)) o.Add(N(cell.size_cm) + " cm");
            if (WorldCell.IsSet(cell.size_min)) o.Add("at least " + N(cell.size_min) + Unit(d.Min));
            if (WorldCell.IsSet(cell.size_max)) o.Add("at most " + N(cell.size_max) + Unit(d.Max));
            if (d.OpenCm.HasValue && WorldCell.IsSet(cell.size_open_cm)) o.Add(cell.size_open_cm > 0 ? "opens at " + N(cell.size_open_cm) + " cm" : "keeps its cm on the wall");
            if (d.OpenCm.HasValue && WorldCell.IsSet(cell.follow)) o.Add("follows walking " + N(cell.follow * 100) + " %");
            if (d.OpenCm.HasValue && WorldCell.IsSet(cell.pinch_max)) o.Add("pinch at most " + N(cell.pinch_max) + " %");
            if (WorldCell.IsSet(cell.hide)) o.Add(cell.hide + "s under controls");
            if (d.LineCm.HasValue && WorldCell.IsSet(cell.line_cm)) o.Add("line " + N(cell.line_cm) + " cm");
            if ((cls == WorldClasses.Marker || cls == WorldClasses.Panel) && WorldCell.IsSet(cell.lift_cm)) o.Add(N(cell.lift_cm) + " cm in front of the wall");
            if (WorldCell.IsSet(cell.guide_squeeze_m)) o.Add("squeezed from " + N(cell.guide_squeeze_m) + " m");
            if (WorldCell.IsSet(cell.guide_burst_m)) o.Add("bursts at " + N(cell.guide_burst_m) + " m");
            return o;
        }

        private static string N(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

        public static bool TryMode(string key, out WorldTurnMode mode)
        {
            switch (key)
            {
                case "cap": mode = WorldTurnMode.Cap; return true;
                case "face": mode = WorldTurnMode.Face; return true;
                case "up": mode = WorldTurnMode.Up; return true;
                case "plane": mode = WorldTurnMode.Plane; return true;
                case "inherit": mode = WorldTurnMode.Inherit; return true;
                default: mode = WorldTurnMode.Plane; return false;
            }
        }

        public static bool TryHide(string key, out WorldHide hide)
        {
            switch (key)
            {
                case "hide": hide = WorldHide.Hide; return true;
                case "fade": hide = WorldHide.Fade; return true;
                case "stay": hide = WorldHide.Stay; return true;
                default: hide = WorldHide.Hide; return false;
            }
        }
    }
}
