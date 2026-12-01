using System.Globalization;
using System.Text.RegularExpressions;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A date's span as the one parser reads it (Lab parseDate's return {lo, hi, y, approx, now})
    public readonly struct DateSpan
    {
        // Its first and last year, and its middle (a decade's middle is x.5)
        public readonly double Lo;
        public readonly double Hi;
        public readonly double Y;

        // Approximate ("c.", a decade, a span)
        public readonly bool Approx;

        // It is now ("today"): this year
        public readonly bool Now;

        public DateSpan(double lo, double hi, double y, bool approx, bool now)
        {
            Lo = lo;
            Hi = hi;
            Y = y;
            Approx = approx;
            Now = now;
        }
    }

    // The one date parser: every reader of a date calls it (the stops, the sort, the Timeline block, the proposals, the build's
    // checks). Lab origin: src/world/time-plan.js parseDate. "1755" -> 1755; "1580s" -> 1580-1589; "c. 1500" -> 1475-1525;
    // "1495-1505" a span; "today" (now, hoje, agora) -> this year; null with no year in it.
    public static class ParseDate
    {
        // RegexOptions.ECMAScript keeps \s, \d and \b to JavaScript's meaning, so the patterns read exactly as the Lab's
        private static readonly Regex NowWords = new Regex("^(today|now|hoje|agora)$", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);
        private static readonly Regex YearSpan = new Regex("([0-9]{3,4})\\s*[-\u2013]\\s*([0-9]{3,4})", RegexOptions.ECMAScript);
        private static readonly Regex YearOrDecade = new Regex("([0-9]{3,4})(s?)", RegexOptions.ECMAScript);
        private static readonly Regex AboutWords = new Regex("^\\s*(c\\.|ca\\.|circa|about|por volta)", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);

        // Read a date text as its span; nowYear is the year "today" means (the visit's clock, injected so tests own it)
        public static DateSpan? Read(string text, int nowYear)
        {
            string s = (text ?? "").Trim();
            if (NowWords.IsMatch(s)) return new DateSpan(nowYear, nowYear, nowYear, false, true);

            var span = YearSpan.Match(s);
            if (span.Success)
            {
                double lo = Number(span.Groups[1].Value), hi = Number(span.Groups[2].Value);
                return new DateSpan(lo, hi, (lo + hi) / 2, true, false);
            }

            var m = YearOrDecade.Match(s);
            if (!m.Success) return null;
            double y = Number(m.Groups[1].Value);
            if (m.Groups[2].Value.Length > 0) return new DateSpan(y, y + 9, y + 4.5, true, false);
            if (AboutWords.IsMatch(s))
                return new DateSpan(y - TimeFixedRules.ApproxYears, y + TimeFixedRules.ApproxYears, y, true, false);
            return new DateSpan(y, y, y, false, false);
        }

        // Three or four ASCII digits as a number ("0755" -> 755, as the Lab's +m[1])
        private static double Number(string digits) => int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
    }
}
