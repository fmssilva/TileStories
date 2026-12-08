// A client's world class now: its cell > the wall's world.json > the App tab's app/world.json > WorldClasses (pure)
using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;

namespace TileStories.Wall
{
    // A client's class as it reads now (WP-67; the Lab's world.js worldClassOf, worldRule, worldGuide). Pure. Who wins: the client's cell >
    // the wall's override (world.json, 2.5) > the App tab (app/world.json, 1.2.11) > the code (WorldClasses). Per field:
    //   - turn mode, size, line: the first level's class row that sets it, else the class's;
    //   - turn cap (capped classes only) and hide: the class rows, then the levels' general rule (wall, then app), then the class's;
    //   - the band's margin: the wall's rule, else the app's, else the code's; Guiding to the place: the client's cell first (WP-105).
    // A null cell or document = all empty.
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
            // - a panel's size by the screen (WP-118..120): only for a class that opens by the screen; opens at 0 = keeps its cm on the wall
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

        // A general rule: the wall's, else the app's (null: neither sets it)
        private static double? Rule(WorldDocument wall, WorldDocument app, Func<WorldDocument, float> f) =>
            wall != null && WorldCell.IsSet(f(wall)) ? f(wall) : app != null && WorldCell.IsSet(f(app)) ? f(app) : (double?)null;

        private static double? Own(float? v) => v.HasValue && WorldCell.IsSet(v.Value) ? v.Value : (double?)null;

        // The cap a capped class takes when nobody sets one (V9)
        public const double DefaultCap = 30;

        // The band's margin (pt): the wall's rule, else the app's, else the theme's --ts-space-4 (the Lab's worldBand)
        public const double DefaultMargin = 16;
        public static double MarginOf(WorldDocument wall, WorldDocument app = null) => Rule(wall, app, w => w.band_margin) ?? DefaultMargin;

        // Guiding to the place (m on the wall from the anchor): squeezed against the edge from, bursts at; per field the client's cell (WP-105),
        // else the wall's, else the app's, else 2 and 4; a burst not past its squeeze takes the code's pair (the Lab's worldGuide)
        public const double DefaultSqueezeM = 2;
        public const double DefaultBurstM = 4;
        public static (double SqueezeM, double BurstM) GuideOf(WorldDocument wall, WorldDocument app = null, WorldCell cell = null)
        {
            double s = Own(cell?.guide_squeeze_m) ?? Rule(wall, app, w => w.guide_squeeze_m) ?? DefaultSqueezeM;
            double b = Own(cell?.guide_burst_m) ?? Rule(wall, app, w => w.guide_burst_m) ?? DefaultBurstM;
            return b > s && s > 0 ? (s, b) : (DefaultSqueezeM, DefaultBurstM);
        }

        // What a client's cell changes, in words (2.5's read-only "who uses it"; the Lab's worldChanged): "turn: face", "turn up to 20°" (ASCII:
        // "deg"), "45 cm", "at least 10 %", "at most 300 px", "stays under controls", "line 40 cm"; empty = nothing of its own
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
