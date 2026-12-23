// Everything unasked from every domain's records, and the visit's slot host.
// A domain registers its records (<Domain>Registrations.Register) and its line in Build (CompositionRootGuardTests); it asks Host.May before it shows.
// Busy: the first pages and a sentence of the guide (GuideSpeaking, the one test ArPopHost reads too) keep every slot client back.
using System;
using TileStories.Services;

namespace TileStories.AppShell
{
    public static class AppUnprompted
    {
        public static AppUnpromptedHost Host;

        public static UnpromptedRegistry Build()
        {
            var things = new UnpromptedRegistry();
            ServicesRegistrations.Register(things);
            AppShellRegistrations.Register(things);
            TileStories.Wall.WallRegistrations.Register(things);
            TileStories.WallTime.WallTimeRegistrations.Register(things);
            TileStories.Guide.GuideRegistrations.Register(things);
            TileStories.Feedback.FeedbackRegistrations.Register(things);
            return things;
        }

        public static void Compose()
        {
            Host = new AppUnpromptedHost(Build(), () => AppVisit.Clock != null ? AppVisit.Clock.ElapsedS : 0,
                () => AppVisit.Clock != null ? AppVisit.Clock.T0.ToString() : "")
            {
                Busy = () => UnpromptedRule.Busy(FirstPagesRun(), GuideSpeaking(), false, false),
            };
            Host.Drawing("consent", () => AppLaunchHost.Host != null && AppLaunchHost.Host.EntryPage is ConsentView);
            VisitorReset.Done -= OnNewVisitor;
            VisitorReset.Done += OnNewVisitor;
            TileStories.Guide.GuideVoiceService.Notice -= OnVoiceNotice;
            TileStories.Guide.GuideVoiceService.Notice += OnVoiceNotice;
        }

        private static void OnVoiceNotice(string id, bool on) => Host?.SystemNotice(id, on);

        private static bool FirstPagesRun()
        {
            var page = AppLaunchHost.Host != null ? AppLaunchHost.Host.EntryPage : null;
            return page != null && !(page is ConsentView);
        }

        private static void OnNewVisitor() => Host?.NewVisitor();

        public static Func<bool> GuideSpeaking = Speaking;

        private static bool Speaking()
        {
            var wall = AppLaunchHost.Wall;
            if (wall == null || !wall.TryGetComponent(out TileStories.Guide.GuideTourHost tour)) return false;
            return tour.Voice?.Player != null && tour.Voice.Player.Speaking || tour.Runner != null && tour.Runner.Playing;
        }

        public static void ResetStaticState()
        {
            Host = null;
            GuideSpeaking = Speaking;
        }
    }
}
