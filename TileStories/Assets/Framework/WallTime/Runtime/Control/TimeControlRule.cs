using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The time control's arithmetic (the Lab's world/time-control.js tcVOf, tcFracOf, tcStopWord): the track's ticks are the stops the
    // visitor sees, in equal steps, and the axis moves evenly between two ticks; the value reads the stop now. Pure.
    public static class TimeControlRule
    {
        // Close after this long untouched (the Lab's TC_RULES.idle_s); the wall then goes home
        public const float IdleSeconds = 25f;
        // A tap's sweep and As painted's glide, in seconds (a drag follows the finger)
        public const float GlideSeconds = 0.6f;

        // The indices on the axis of the tick stops
        public static IReadOnlyList<int> TickIndices(TimeAxisDefinition axis, IReadOnlyList<string> tickIds) =>
            tickIds.Select(id => TimeRule.StopIndex(axis, id)).Where(i => i >= 0).ToList();

        // A share of the track (0..1) -> the axis position
        public static double ValueOf(IReadOnlyList<int> ticks, double share)
        {
            int n = ticks.Count - 1;
            if (n < 1) return ticks.Count == 1 ? ticks[0] : 0;
            share = Math.Max(0, Math.Min(1, share));
            double x = share * n;
            int i = Math.Min(n - 1, (int)Math.Floor(x));
            return ticks[i] + (x - i) * (ticks[i + 1] - ticks[i]);
        }

        // The axis position -> its share of the track (before the first tick 0, past the last 1)
        public static double ShareOf(IReadOnlyList<int> ticks, double v)
        {
            int n = ticks.Count - 1;
            if (n < 1) return 0;
            if (v <= ticks[0]) return 0;
            if (v >= ticks[n]) return 1;
            for (int i = 0; i < n; i++)
                if (v <= ticks[i + 1]) return (i + (v - ticks[i]) / Math.Max(0.001, ticks[i + 1] - ticks[i])) / n;
            return 1;
        }

        // A tick's words under the track: the stop's date, its name for "today"
        public static string TickWord(TimeRule rule, TimeStop stop, string language)
        {
            if (stop == null) return "";
            var date = rule.Date(stop.date);
            return date.HasValue && date.Value.Now ? Cell(stop.name, language) : stop.date;
        }

        // The value line: "1755 . The earthquake" (the name alone for today)
        public static string ValueWord(TimeRule rule, TimeStop stop, string language)
        {
            if (stop == null) return "";
            var date = rule.Date(stop.date);
            string name = Cell(stop.name, language);
            return date.HasValue && date.Value.Now ? name : stop.date + " · " + name;
        }

        // A language cell's value, else the first non-empty one
        public static string Cell(List<Services.ScopeCell> cells, string language)
        {
            if (cells == null) return "";
            var own = cells.FirstOrDefault(c => c != null && c.key == language && !string.IsNullOrEmpty(c.value));
            return own?.value ?? cells.FirstOrDefault(c => c != null && !string.IsNullOrEmpty(c.value))?.value ?? "";
        }
    }
}
