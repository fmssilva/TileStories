using TileStories.Data;
namespace TileStories.WallTime
{
    // The fixed rules of the wall's time (Lab src/world/time-plan.js TIME_RULES): hard-coded, never authored (00-process: fixed
    // rules hard-coded, the rest configured in the Editor). The rules a wall may change are WallTimeRules (data).
    public static class TimeFixedRules
    {
        // A "c." date's years either side (ParseDate: "c. 1500" -> 1475-1525)
        public const int ApproxYears = 25;

        // A proposal (or an event's date) within these years of a stop is that stop
        public const int NearYears = 5;

        // A date within these years of now is the Today stop's (a photo of 2025 is today)
        public const int RecentYears = 30;

        // A picture that depicts a year before this is never labelled Today
        public const int TodayFrom = 1800;

        // A glide's shortest and longest seconds (TimeRule.Sweep with no event between: 0.4 s a stop, held in this band)
        public const double GlideMinSeconds = 0.6;
        public const double GlideMaxSeconds = 2;
        public const double GlideSecondsPerStop = 0.4;

        // The highest importance a visit sees (TimeRule.Visible): Fun 1, Expert at a Quick visit 2, Expert 3 (every stop)
        public const int ImportanceFun = 1;
        public const int ImportanceQuick = 2;
        public const int ImportanceAll = 3;

        // The sweep (call 184 a): a beat per Built or Lost year (s), Calm's pace (x) and Calm's beat per era (s), the lead in and
        // out (s), the longest sweep (s)
        public const double SweepBeatSeconds = 0.34;
        public const double SweepCalmPace = 1.6;
        public const double SweepEraSeconds = 0.8;
        public const double SweepLeadSeconds = 0.18;
        public const double SweepOutSeconds = 0.3;
        public const double SweepMaxSeconds = 3.4;

        // The profile's words the rules compare against (Services' audience and visit length)
        public const string AudienceFun = "fun";
        public const string AudienceExpert = "expert";
        public const string LengthQuick = "quick";
    }

    // Who moved the wall's time (Lab TIME_RULES.by): every move names its mover; TimeState refuses a move without one. Starts at 1
    // so default(TimeMover) is no mover at all
    public enum TimeMover
    {
        Home = 1,
        Visitor,
        Journey,
        Step,
        Card,
        Ask,
        Offer,
        Moment,
        Editor,
        Map,
        Story,
        Session
    }
}
