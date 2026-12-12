using TileStories.Card;
using TileStories.Feedback;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.AppShell
{
    // The declared event list, composed from every domain's registrations (as AppSaveSlices.Build).
    // AppShell is the composition root: the one place that names each domain's Register. A domain with events adds its line here
    // (CompositionRootGuardTests fails on a feature nobody composes); the metrics port writes only a pair of this list.
    public static class AppMetricEvents
    {
        // Every domain's events, Services' first
        public static MetricEventList Build()
        {
            var events = new MetricEventList();
            ServicesRegistrations.Register(events);
            WallRegistrations.Register(events);
            WallTimeRegistrations.Register(events);
            CardRegistrations.Register(events);
            FindRegistrations.Register(events);
            TileStories.Guide.GuideRegistrations.Register(events);
            FeedbackRegistrations.Register(events);
            TileStories.Media.MediaRegistrations.Register(events);
            return events;
        }
    }
}
