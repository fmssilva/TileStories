// A client's world class now: its cell > world.json > WorldClasses (pure)
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;

namespace TileStories.Wall
{
    // A client's class as it reads now: its cell over the wall's general rules over the framework's class (the Lab's world.js worldClassOf).
    // Pure. Turn mode, size and line: the cell, else the class. Turn cap: the cell, else the wall's rule, else the class's (30). Hide: the cell,
    // else the wall's rule, else the class's. A null cell or document = all empty.
    public static class WorldClassResolver
    {
        public static WorldClassEntry Of(string cls, WorldCell cell = null, WorldDocument wall = null)
        {
            var d = WorldClasses.Of(cls);
            if (d == null) return null;
            cell ??= new WorldCell();
            wall ??= new WorldDocument();
            var mode = WorldCell.IsSet(cell.turn_mode) && TryMode(cell.turn_mode, out var m) ? m : d.TurnMode;
            double? cap = mode == WorldTurnMode.Cap
                ? WorldCell.IsSet(cell.turn_cap) ? cell.turn_cap : WorldCell.IsSet(wall.turn_cap) ? wall.turn_cap : d.TurnCap ?? DefaultCap
                : (double?)null;
            double? cm = WorldCell.IsSet(cell.size_cm) ? cell.size_cm : d.Cm;
            var min = WorldCell.IsSet(cell.size_min) ? new WorldLimit(cell.size_min, d.Min?.Unit ?? WorldUnit.Px) : d.Min;
            var max = WorldCell.IsSet(cell.size_max) ? new WorldLimit(cell.size_max, d.Max?.Unit ?? WorldUnit.Px) : d.Max;
            var hide = WorldCell.IsSet(cell.hide) && TryHide(cell.hide, out var h) ? h
                : WorldCell.IsSet(wall.hide) && TryHide(wall.hide, out var wh) ? wh : d.Hide;
            double? line = d.LineCm.HasValue ? WorldCell.IsSet(cell.line_cm) ? cell.line_cm : d.LineCm : null;
            return new WorldClassEntry(d.Key, d.Name, d.Who, mode, cap, cm, min, max, hide, line);
        }

        // The cap a capped class takes when nobody sets one (V9)
        public const double DefaultCap = 30;

        // The band's margin (pt): the wall's rule, else the theme's --ts-space-4 (the Lab's worldBand)
        public const double DefaultMargin = 16;
        public static double MarginOf(WorldDocument wall) => wall != null && WorldCell.IsSet(wall.band_margin) ? wall.band_margin : DefaultMargin;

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
            if (WorldCell.IsSet(cell.hide)) o.Add(cell.hide + "s under controls");
            if (d.LineCm.HasValue && WorldCell.IsSet(cell.line_cm)) o.Add("line " + N(cell.line_cm) + " cm");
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
