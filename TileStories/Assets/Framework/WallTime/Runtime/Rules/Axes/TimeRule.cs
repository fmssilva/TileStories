using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Data;

namespace TileStories.WallTime
{
    // An axis position as two stops and a blend (Lab timeAt's return {a, b, k, i, n})
    public readonly struct AxisBlend
    {
        // The stop at or before the position and the next one (ids; "" on an empty axis)
        public readonly string A;
        public readonly string B;

        // B's share, 0..1, three decimals
        public readonly double K;

        // The nearest stop's index
        public readonly int I;

        // The last stop's index (stops - 1)
        public readonly int N;

        public AxisBlend(string a, string b, double k, int i, int n)
        {
            A = a;
            B = b;
            K = k;
            I = i;
            N = n;
        }
    }

    // A position as TimeState keeps it: stop ids, so an edit that adds or removes a stop never moves the wall (Lab timePos's
    // return {id, k, y})
    public readonly struct StoredPosition
    {
        // The stop at or before the position
        public readonly string Id;

        // The share on to the next stop (on a cyclic axis past its last stop: on to the first)
        public readonly double K;

        // Its year then (a Years axis): a removed stop's place is found again by it
        public readonly double? Year;

        public StoredPosition(string id, double k, double? year)
        {
            Id = id;
            K = k;
            Year = year;
        }
    }

    // The rules every surface reads about the wall's axes (Unity PROPOSED TimeRule, _4.11 section 2.2). Lab origin:
    // src/world/time-plan.js, where each function reads the one global D.wall.time; here one TimeRule is bound to the wall's
    // definition and to the year "today" means. Pure C#: no engine types. Partial: Zoom/TimeRule.Zoom.cs and
    // Sweep/TimeRule.Sweep.cs hold the highlights and the sweep.
    public sealed partial class TimeRule
    {
        private static readonly IReadOnlyList<TimeStop> NoStops = new List<TimeStop>();

        public WallTimeDefinition Definition { get; }
        public int NowYear { get; }

        // The wall's eras (eras.json terms[]; EraRule reads them); none when the wall has none
        public IReadOnlyList<TermEntry> Eras { get; }

        // Bind the rules to the wall's time (a wall without time.json passes a new WallTimeDefinition: no axes) and its eras
        public TimeRule(WallTimeDefinition definition, int nowYear, IReadOnlyList<TermEntry> eras = null)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            NowYear = nowYear;
            Eras = EraRule.Eras(eras);
        }

        // The wall's axes in their order (Lab (D.wall.time || {}).axes || [])
        public IReadOnlyList<TimeAxisDefinition> Axes => (IReadOnlyList<TimeAxisDefinition>)Definition.axes ?? new List<TimeAxisDefinition>();

        // Read a date with this rule's year for "today" (ParseDate.Read)
        public DateSpan? Date(string text) => ParseDate.Read(text, NowYear);

        // The axis with this id, null when none (Lab axisOf)
        public TimeAxisDefinition Axis(string id) => Axes.FirstOrDefault(a => a != null && a.id == id);

        // The wall's two axes, found by their kind, never by an id the author may rename (kit README question 4 (b)): the first
        // axis of kind years, the one of kind day (TimeValidator refuses a second); null when the wall has none
        public TimeAxisDefinition YearsAxis => Axes.FirstOrDefault(a => a != null && a.kind == TimeAxisKinds.Years);
        public TimeAxisDefinition DayAxis => Axes.FirstOrDefault(a => a != null && a.kind == TimeAxisKinds.Day);

        // Their ids ("" when none): what SetTime and a move's Axis name
        public string YearsId => YearsAxis?.id ?? "";
        public string DayId => DayAxis?.id ?? "";

        // The Day stop of a sun's phase: the stop whose `sun` is the phase, else the Day axis's home (Lab dayStopOfPhase's
        // "|| morning"); "" without a Day axis
        public string DayStopOfSun(SunPhaseKind phase)
        {
            var day = DayAxis;
            if (day == null) return "";
            string name = SolarRule.PhaseName(phase);
            var stop = StopsOf(day).FirstOrDefault(s => s.sun == name);
            return stop != null ? stop.id : day.home ?? "";
        }

        // A stop by its id, null when none (Lab stopOf)
        public static TimeStop Stop(TimeAxisDefinition axis, string id) => axis == null ? null : StopsOf(axis).FirstOrDefault(s => s.id == id);

        // A stop's index on its axis, -1 when none (Lab stopIndex)
        public static int StopIndex(TimeAxisDefinition axis, string id)
        {
            if (axis == null) return -1;
            var stops = StopsOf(axis);
            for (int i = 0; i < stops.Count; i++)
                if (stops[i].id == id) return i;
            return -1;
        }

        public int StopIndex(string axisId, string stopId) => StopIndex(Axis(axisId), stopId);

        // A stop's year: its date's middle, today this year; null for a stop with no date (the day) (Lab stopYear)
        public double? StopYear(TimeStop stop)
        {
            if (stop == null) return null;
            var d = Date(stop.date);
            return d?.Y;
        }

        // The axis's position v as two stops and a blend (Lab timeAt). A cyclic axis past its last stop blends on into its first
        public static AxisBlend At(TimeAxisDefinition axis, double v)
        {
            var stops = axis == null ? NoStops : StopsOf(axis);
            int n = stops.Count - 1;
            if (n < 1)
            {
                string only = stops.Count > 0 ? stops[0].id : "";
                return new AxisBlend(only, only, 0, 0, n);
            }
            if (axis.cyclic)
            {
                double c = Wrap(axis, v);
                if (c > n)
                {
                    double kc = TimeMath.Round3(c - n);
                    return new AxisBlend(stops[n].id, stops[0].id, kc, kc < 0.5 ? n : 0, n);
                }
            }
            // the Lab clamps the raw v here, not the wrapped one (a cyclic 4.25 reads as the last stop); README open question 5
            double x = TimeMath.Clamp(TimeMath.OrZero(v), 0, n);
            int i = Math.Min(n - 1, (int)Math.Floor(x));
            return new AxisBlend(stops[i].id, stops[i + 1].id, TimeMath.Round3(x - i), (int)TimeMath.RoundHalfUp(x), n);
        }

        public AxisBlend At(string axisId, double v) => At(Axis(axisId), v);

        // A position as it is kept: a cyclic axis wraps on [0, n+1) (n+1 is its first stop again), any other is held to [0, n]
        // (Lab timeWrap)
        public static double Wrap(TimeAxisDefinition axis, double v)
        {
            int n = axis == null ? 0 : StopsOf(axis).Count - 1;
            double x = TimeMath.OrZero(v);
            if (axis == null || n < 1) return 0;
            if (!axis.cyclic) return TimeMath.Clamp(x, 0, n);
            int m = n + 1;
            x = ((x % m) + m) % m;
            return TimeMath.Round3(x) % m;
        }

        // A tap's target on a cyclic axis, forward round the clock (never back through the day): the position to glide to from
        // "from". A non-cyclic axis goes straight there. No axis given: the Day axis (Lab dayForward)
        public double DayForward(double from, double to, TimeAxisDefinition axis = null)
        {
            var a = axis ?? DayAxis;
            if (a == null || !a.cyclic) return to;
            int m = StopsOf(a).Count;
            double f = Wrap(a, from), t = Wrap(a, to);
            return TimeMath.Round3(t < f - 0.0005 ? t + m : t);
        }

        // The stop nearest v (its index) (Lab timeStop)
        public static int StopAt(TimeAxisDefinition axis, double v) => At(axis, v).I;

        // The year at v (a Years axis): between two stops' years by the blend, one decimal; null on an axis with no dates
        // (Lab timeYear)
        public double? Year(TimeAxisDefinition axis, double v)
        {
            var t = At(axis, v);
            if (axis == null) return null;
            double? ya = StopYear(Stop(axis, t.A)), yb = StopYear(Stop(axis, t.B));
            if (ya == null) return null;
            return yb == null ? ya : TimeMath.Round1(ya.Value + (yb.Value - ya.Value) * t.K);
        }

        public double? Year(string axisId, double v) => Year(Axis(axisId), v);

        // The stops a visitor sees, in the axis's order: importance up to the visit's rank (Fun 1; Expert at a Quick visit 2;
        // Expert 3, every stop) (Lab axisStops; ctx {aud, len})
        public static List<TimeStop> Visible(TimeAxisDefinition axis, string audience, string length)
        {
            if (axis == null) return new List<TimeStop>();
            int max = audience == TimeFixedRules.AudienceFun ? TimeFixedRules.ImportanceFun
                : length == TimeFixedRules.LengthQuick ? TimeFixedRules.ImportanceQuick : TimeFixedRules.ImportanceAll;
            return StopsOf(axis).Where(s => ImportanceOf(s) <= max).ToList();
        }

        // The axis's home (its index; 0 when its home is no stop) (Lab axisHome)
        public static int Home(TimeAxisDefinition axis) => axis == null ? 0 : Math.Max(0, StopIndex(axis, axis.home));

        // The year of the wall's event: the Years stop that calls a scene (the year a damaged place shows its condition at)
        // (Lab timeEventYear)
        public double? EventYear()
        {
            var years = YearsAxis;
            var stop = years == null ? null : StopsOf(years).FirstOrDefault(s => !string.IsNullOrEmpty(s.scene));
            return stop == null ? (double?)null : StopYear(stop);
        }

        // The axis position of a year (Year's inverse, between the stops either side; clamped to the axis's ends) (Lab timeVOf)
        public double VOf(TimeAxisDefinition axis, double y)
        {
            if (axis == null) return 0;
            var ys = StopsOf(axis).Select(StopYear).ToList();
            int n = ys.Count - 1;
            // an empty axis: the Lab's comparisons with undefined all fail and it returns n
            if (n < 0) return n;
            if (y <= TimeMath.NullAsZero(ys[0])) return 0;
            if (y >= TimeMath.NullAsZero(ys[n])) return n;
            for (int i = 0; i < n; i++)
            {
                double lo = TimeMath.NullAsZero(ys[i]), hi = TimeMath.NullAsZero(ys[i + 1]);
                if (y <= hi) return i + (Nullable.Equals(ys[i + 1], ys[i]) ? 0 : (y - lo) / (hi - lo));
            }
            return n;
        }

        // A position as stop ids (TimeState's stored value) (Lab timePos)
        public StoredPosition Position(TimeAxisDefinition axis, double v)
        {
            double x = Wrap(axis, v);
            var stops = StopsOf(axis);
            int n = stops.Count - 1;
            int i = (int)TimeMath.Clamp(Math.Floor(x + 0.0005), 0, n);
            double k = TimeMath.Round3(x - i);
            if (k < 0.0005) k = 0;
            if (!axis.cyclic && i == n) k = 0;
            return new StoredPosition(stops[i].id, k, axis.kind == TimeAxisKinds.Years ? Year(axis, x) : null);
        }

        // The number a stored position reads as: its stop's index now plus k. Its stop gone (an edit took it away): the position
        // of its year on the stops left (the years), else the axis's home (Lab timeVOfPos)
        public double VOfPosition(TimeAxisDefinition axis, StoredPosition? position)
        {
            if (axis == null || position == null) return 0;
            var p = position.Value;
            int i = StopIndex(axis, p.Id);
            if (i < 0) return p.Year != null ? TimeMath.Round3(VOf(axis, p.Year.Value)) : Home(axis);
            return TimeMath.Round3(i + p.K);
        }

        // The rules as the wall has them (an older wall's data without them: the defaults) (Lab timeRules)
        public WallTimeRules Rules => Definition.rules ?? new WallTimeRules();

        // A pause that sends the wall home: the time since the visitor last touched or saw the phone, against the rule
        // (Lab timePauseHome, Unity PROPOSED TimeRule.PauseHome)
        public bool PauseHome(TimeSpan gap, WallTimeRules rules = null)
        {
            int minutes = (rules ?? Rules).home_min;
            return minutes > 0 && gap.TotalMilliseconds >= minutes * 60000.0;
        }

        // The Years stop an event's date matches (the card's See it on the wall): its span meets the stop's, or the nearest within
        // TimeFixedRules.NearYears; "" when none (Lab timeStopOfDate; Unity TimelineEventYearField reads it)
        public string StopOfDate(string date)
        {
            var d = Date(date);
            var years = YearsAxis;
            if (d == null || years == null) return "";
            string best = "";
            double bestGap = 1e9;
            foreach (var s in StopsOf(years))
            {
                var p = Date(s.date);
                if (p == null || p.Value.Now != d.Value.Now) continue;
                double gap = d.Value.Now ? 0 : Math.Max(0, Math.Max(p.Value.Lo - d.Value.Hi, d.Value.Lo - p.Value.Hi));
                double dy = Math.Abs(p.Value.Y - d.Value.Y);
                if (gap <= TimeFixedRules.NearYears && dy < bestGap)
                {
                    bestGap = dy;
                    best = s.id;
                }
            }
            return best;
        }

        // The Timeline block's lit event at a year: the last event whose date's span starts at or before it; -1 before the first
        // (Lab timeLitIndex)
        public int LitIndex(IReadOnlyList<string> dates, double year)
        {
            int lit = -1;
            if (dates == null) return lit;
            for (int i = 0; i < dates.Count; i++)
            {
                var p = Date(dates[i]);
                if (p != null && p.Value.Lo <= year) lit = i;
            }
            return lit;
        }

        // The years in a text as a When's date: "1755", "1500-1580" (its first and last year); "" with none (Lab whenFromWords)
        public static string WhenFromWords(string text)
        {
            var matches = WhenYears.Matches(text ?? "");
            if (matches.Count == 0) return "";
            var ys = matches.Cast<Match>().Select(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)).ToList();
            int lo = ys.Min(), hi = ys.Max();
            string first = lo.ToString(CultureInfo.InvariantCulture);
            return lo == hi ? first : first + "-" + hi.ToString(CultureInfo.InvariantCulture);
        }

        private static readonly Regex WhenYears = new Regex("(1[0-9]{3}|20[0-2][0-9])s?", RegexOptions.ECMAScript);

        // The key a guide step's Go to a time is kept under: the k-th step on one block (k from 0) is ref#k, the first the ref
        // (Lab stepTimeKey)
        public static string StepTimeKey(string stepRef, int k) => string.IsNullOrEmpty(stepRef) ? "" : (k > 0 ? stepRef + "#" + k : stepRef);

        // A guide step's Go to a time (3.3.8 > a step > On the wall): its own, else its block's by its key (a later step with none
        // of its own takes its block's); its Years stop's id, "" with none (Lab stepTimeOf)
        public string StepTimeOf(string onWallTime, string stepRef, IReadOnlyDictionary<string, string> times, int k = 0)
        {
            string t = onWallTime;
            if (string.IsNullOrEmpty(t) && times != null)
            {
                if (!times.TryGetValue(StepTimeKey(stepRef, k), out t) || string.IsNullOrEmpty(t))
                    t = k > 0 && stepRef != null && times.TryGetValue(stepRef, out var blockTime) ? blockTime : null;
            }
            t = string.IsNullOrEmpty(t) ? "" : (t.StartsWith("stop:", StringComparison.Ordinal) ? t.Substring(5) : t);
            return t.Length > 0 && StopIndex(YearsAxis, t) >= 0 ? t : "";
        }

        // The importance a visit compares (Lab +s.imp || 1: none reads as 1)
        internal static int ImportanceOf(TimeStop stop) => stop.imp == 0 ? 1 : stop.imp;

        // An axis's stops, never null (JsonUtility always fills the list; a hand-built axis may not)
        internal static IReadOnlyList<TimeStop> StopsOf(TimeAxisDefinition axis) => (IReadOnlyList<TimeStop>)axis.stops ?? NoStops;
    }
}
