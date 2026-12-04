using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's registrations: its document family, the wall's time (one file, read into WallTimeDefinition), and its study events.
    // AppShell's AppDocumentFamilies.Build and AppMetricEvents.Build call Register; WallTimeHost reads the record through
    // WallSession.Documents and writes the events (TimeEvents).
    public static class WallTimeRegistrations
    {
        // The wall's time: Apps/<Wall>/Data/time.json
        public static readonly WallDocumentFamily<WallTimeDefinition> Time =
            new WallDocumentFamily<WallTimeDefinition>("time", "time.json", 2, "WallTime", WallDocumentScope.Wall);

        // Register WallTime's families
        public static void Register(WallDocumentFamilyRegistry families) => families.Add(Time);

        // time moved; time travel played (_6.0 section 4.6, M4)
        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl(TimeEvents.Feature, new[] { TimeEvents.Change, TimeEvents.Travel, TimeEvents.TravelEnd }, "M4",
                EventListV1.TimeFields, "WallTime"));
    }
}
