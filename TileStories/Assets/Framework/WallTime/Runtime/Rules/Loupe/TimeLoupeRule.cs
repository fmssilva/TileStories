using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A box on the wall, wall units (Lab {x0, y0, x1, y1})
    public readonly struct ChangeBox
    {
        public readonly double X0;
        public readonly double Y0;
        public readonly double X1;
        public readonly double Y1;

        public ChangeBox(double x0, double y0, double x1, double y1)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;
        }

        public double MidX => (X0 + X1) / 2;
        public double MidY => (Y0 + Y1) / 2;
    }

    // What changed between two stops, or what stayed (Lab whatChanged's entries {id, kind, box, name})
    public enum ChangeKind
    {
        Patch,
        Gone,
        Built,
        Stayed
    }

    public sealed class TimeChange
    {
        // "patch:<key>" or "place:<id>"
        public string Id { get; }
        public ChangeKind Kind { get; }
        public ChangeBox Box { get; }
        public string Name { get; }

        public TimeChange(string id, ChangeKind kind, ChangeBox box, string name)
        {
            Id = id;
            Kind = kind;
            Box = box;
            Name = name;
        }
    }

    // The glass: its middle and radius (screen px for LoupeCircle's result; wall units for Over and Arrow) (Lab {x, y, r})
    public readonly struct LoupeCircle
    {
        public readonly double X;
        public readonly double Y;
        public readonly double R;

        public LoupeCircle(double x, double y, double r)
        {
            X = x;
            Y = y;
            R = r;
        }
    }

    // The edge arrow to the nearest change left (Lab loupeArrow's return {id, mid {x, y}, d})
    public readonly struct LoupeArrow
    {
        public readonly string Id;
        public readonly double MidX;
        public readonly double MidY;

        // Wall units from the glass's rim
        public readonly double D;

        public LoupeArrow(string id, double midX, double midY, double d)
        {
            Id = id;
            MidX = midX;
            MidY = midY;
            D = d;
        }
    }

    // A section of the wall, left to right (Lab secs [{id, x0, x1, name}])
    public readonly struct WallSectionSpan
    {
        public readonly string Id;
        public readonly double X0;
        public readonly double X1;
        public readonly string Name;

        public WallSectionSpan(string id, double x0, double x1, string name)
        {
            Id = id;
            X0 = x0;
            X1 = x1;
            Name = name;
        }
    }

    // Expert's change list for the section under the glass (Lab changesOfSection's return {sec, name, changes})
    public sealed class SectionChanges
    {
        public string SectionId { get; }
        public string Name { get; }
        public IReadOnlyList<TimeChange> Changes { get; }

        public SectionChanges(string sectionId, string name, IReadOnlyList<TimeChange> changes)
        {
            SectionId = sectionId;
            Name = name;
            Changes = changes;
        }
    }

    // A hold: the change in the glass and its seconds; Found is its id once held long enough, else "" (Lab loupeHold's return
    // {id, s, found})
    public readonly struct LoupeHold
    {
        public readonly string Id;
        public readonly double Seconds;
        public readonly string Found;

        public LoupeHold(string id, double seconds, string found)
        {
            Id = id;
            Seconds = seconds;
            Found = found;
        }
    }

    // The time loupe (W5; Unity PROPOSED TimeLoupeRule): the stops its rim offers, the stop it opens on, the next on the rim, its
    // circle on the screen, the find inside the glass and its hold, the edge arrow and Expert's list per section. Lab origin:
    // src/world/time-play-plan.js TLOUPE_RULES, loupeStops, loupeStopPick, loupeNext, loupeCircle, loupeOver, loupeArrow,
    // changesOfSection, loupeHold.
    public static class TimeLoupeRule
    {
        // The glass's diameter as a share of the screen's width (Fun's bigger), never under MinPx; its rim kept EdgePx inside the
        // screen; a find is in the glass when its box comes within Inner of the radius of the glass's middle, found once held
        // HoldSeconds; the magnifier's power; the finds a round (Lab TLOUPE_RULES)
        public const double Diameter = 0.32;
        public const double DiameterFun = 0.4;
        public const double MinPx = 120;
        public const double EdgePx = 10;
        public const double Inner = 0.45;
        public const double HoldSeconds = 1;
        public const double Magnify = 1.6;
        public const int Finds = 3;
        public static readonly IReadOnlyList<string> Looks = new[] { "clear", "magnify" };

        // The stops the rim offers, in the axis's order: the Years axis's home (as painted) and the stops with patches on a region,
        // never the stop the wall shows now. patchedStops: the stops whose scene acts paint a region (the Lab's loupePatched reads
        // the scene's acts: Stories, so its caller passes them) (Lab loupeStops)
        public static List<string> Stops(TimeRule time, IReadOnlyCollection<string> patchedStops, string current)
        {
            var years = time.Axis(TimeRule.YearsAxisId);
            if (years == null) return new List<string>();
            var patched = patchedStops ?? new List<string>();
            return TimeRule.StopsOf(years).Where(s => (s.id == years.home || patched.Contains(s.id)) && s.id != current).Select(s => s.id).ToList();
        }

        // The stop the glass opens on: the author's when the rim offers it, else the latest the rim offers (Lab loupeStopPick)
        public static string StopPick(IReadOnlyList<string> stops, string wanted) =>
            stops.Contains(wanted) ? wanted : stops.Count > 0 ? stops[stops.Count - 1] : "";

        // The next stop on the rim, round (direction 1 or -1; 0 reads as 1) (Lab loupeNext)
        public static string Next(IReadOnlyList<string> stops, string current, int direction)
        {
            int n = stops.Count;
            if (n == 0) return "";
            int i = IndexOf(stops, current);
            int step = direction == 0 ? 1 : direction;
            return stops[((i < 0 ? 0 : i + step) % n + n) % n];
        }

        // The glass on the screen: its middle (kept inside the screen) and radius, px. width, height: the screen (Lab loupeCircle)
        public static LoupeCircle Circle(double x, double y, double width, double height, string audience)
        {
            double r = Math.Max(MinPx, width * (audience == TimeFixedRules.AudienceFun ? DiameterFun : Diameter)) / 2;
            double m = r + EdgePx;
            return new LoupeCircle(TimeMath.Round1(TimeMath.Clamp(x, m, width - m)), TimeMath.Round1(TimeMath.Clamp(y, m, height - m)), TimeMath.Round1(r));
        }

        // The change inside the glass (wall units): the nearest whose box comes within Inner of the radius of its middle, else null
        // (Lab loupeOver)
        public static TimeChange Over(IReadOnlyList<TimeChange> finds, LoupeCircle glass)
        {
            TimeChange best = null;
            double bestD = 1e9;
            foreach (var f in finds ?? new List<TimeChange>())
            {
                double d = DistanceToBox(f.Box, glass);
                if (d <= glass.R * Inner && d < bestD)
                {
                    bestD = d;
                    best = f;
                }
            }
            return best;
        }

        // The edge arrow: the nearest change left when none lies inside the glass; null when one is inside (look there) or none is
        // left (Lab loupeArrow)
        public static LoupeArrow? Arrow(IReadOnlyList<TimeChange> finds, LoupeCircle glass)
        {
            TimeChange best = null;
            double bestD = 1e9;
            bool inside = false;
            foreach (var f in finds ?? new List<TimeChange>())
            {
                double d = DistanceToBox(f.Box, glass);
                if (d <= glass.R) inside = true;
                if (d < bestD)
                {
                    bestD = d;
                    best = f;
                }
            }
            if (best == null || inside) return null;
            return new LoupeArrow(best.Id, TimeMath.Round1(best.Box.MidX), TimeMath.Round1(best.Box.MidY), TimeMath.Round1(bestD - glass.R));
        }

        // Expert's change list: the changes of the section under x (the glass's middle; the last section holds the wall's right
        // end), in the wall's order; null off the wall's sections (Lab changesOfSection)
        public static SectionChanges ChangesOfSection(IReadOnlyList<TimeChange> finds, IReadOnlyList<WallSectionSpan> sections, double x)
        {
            int n = sections?.Count ?? 0;
            bool InSection(WallSectionSpan z, int i, double v) => v >= z.X0 && (v < z.X1 || i == n - 1);
            int k = -1;
            for (int i = 0; i < n && k < 0; i++)
                if (InSection(sections[i], i, x)) k = i;
            if (k < 0) return null;
            var s = sections[k];
            var changes = (finds ?? new List<TimeChange>()).Where(f => InSection(s, k, f.Box.MidX)).OrderBy(f => f.Box.X0 + f.Box.X1).ToList();
            return new SectionChanges(s.Id, s.Name, changes);
        }

        // A hold: the same change in the glass for HoldSeconds is found. held: the change held so far (null: none); over: the change
        // in the glass now (null: none); dt: the seconds since the last frame (Lab loupeHold)
        public static LoupeHold Hold(LoupeHold? held, TimeChange over, double dt)
        {
            string id = over != null ? over.Id : "";
            double s = id.Length > 0 ? (held != null && held.Value.Id == id ? held.Value.Seconds : 0) + dt : 0;
            return new LoupeHold(id, TimeMath.Round3(s), id.Length > 0 && s >= HoldSeconds ? id : "");
        }

        // The distance from the glass's middle to a box (0 inside it)
        private static double DistanceToBox(ChangeBox b, LoupeCircle c)
        {
            double dx = Math.Max(Math.Max(b.X0 - c.X, 0), c.X - b.X1);
            double dy = Math.Max(Math.Max(b.Y0 - c.Y, 0), c.Y - b.Y1);
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private static int IndexOf(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == value) return i;
            return -1;
        }
    }
}
