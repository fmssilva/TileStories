using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Card
{
    // Quick Facts' «Its life» row (DC-12, DC-307): the place's life line (PlaceTimeRule.LifeLine) as the dots a visitor sees, each
    // with its words ("built 1500", "lost 1755", "today") and the year a tap sends the wall to. Hidden when the block hides it, when
    // the wall has no years axis, or when the place has neither a Built year nor a Lost one (own, or proposed for a place Gone today): today alone is no line. Pure C#.
    public static class LifeLineRowRule
    {
        public readonly struct Dot
        {
            public readonly LifeLineKind Kind;
            public readonly double Year;
            public readonly string Words;

            public Dot(LifeLineKind kind, double year, string words)
            {
                Kind = kind;
                Year = year;
                Words = words;
            }
        }

        private static readonly IReadOnlyList<Dot> None = Array.Empty<Dot>();

        // The row's dots in order (empty: no row). word(key): the card's words (CardStrings.Get)
        public static IReadOnlyList<Dot> Dots(bool shown, TimeRule time, PlaceTimeFacts place, Func<string, string> word)
        {
            if (!shown || time?.YearsAxis == null) return None;
            var line = PlaceTimeRule.LifeLine(time, place).Dots;
            if (line.Count < 2) return None;
            var dots = new List<Dot>();
            foreach (var d in line)
                dots.Add(new Dot(d.Kind, d.Year, WordsOf(d, word)));
            return dots;
        }

        // The axis position a dot's tap moves the wall's years to
        public static double TargetOf(TimeRule time, Dot dot) => time.VOf(time.YearsAxis, dot.Year);

        private static string WordsOf(LifeLineDot dot, Func<string, string> word)
        {
            string year = Math.Round(dot.Year).ToString(CultureInfo.InvariantCulture);
            switch (dot.Kind)
            {
                case LifeLineKind.Built: return string.Format(word?.Invoke(CardStrings.Keys.TimeLifeBuilt) ?? "{0}", year);
                case LifeLineKind.Fall: return string.Format(word?.Invoke(CardStrings.Keys.TimeLifeFall) ?? "{0}", year);
                default: return word?.Invoke(CardStrings.Keys.TimeLifeToday) ?? "";
            }
        }
    }
}
