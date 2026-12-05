using TileStories.Services;

namespace TileStories.AppShell
{
    // Everything the app shows unasked, composed from every domain's records, and the visit's one slot host.
    // AppShell is the composition root (as AppOfflineForms.Build): a domain that shows something unasked registers its record
    // (`<Domain>Registrations.Register(UnpromptedRegistry)`) and adds its line here (CompositionRootGuardTests fails on a record nobody
    // composes), then asks AppUnprompted.Host.May before it shows. App > 1.5 > What plays at once > Unprompted things lists Build().
    public static class AppUnprompted
    {
        // The visit's slot host (null before the boot composes it)
        public static AppUnpromptedHost Host;

        // Every domain's records (only features built in Unity: the others join with their blocks)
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

        // Compose the host (AppBoot): visit seconds and the visit from the visit's clock; the consent holds the slot while its page is
        // drawn; the first pages keep every slot client back; New visitor forgets what showed
        public static void Compose()
        {
            Host = new AppUnpromptedHost(Build(), () => AppVisit.Clock != null ? AppVisit.Clock.ElapsedS : 0,
                () => AppVisit.Clock != null ? AppVisit.Clock.T0.ToString() : "")
            {
                Busy = () => UnpromptedRule.Busy(FirstPagesRun(), false, false, false),
            };
            Host.Drawing("consent", () => AppLaunchHost.Host != null && AppLaunchHost.Host.EntryPage is ConsentView);
            VisitorReset.Done -= OnNewVisitor;
            VisitorReset.Done += OnNewVisitor;
            TileStories.Guide.GuideVoiceService.Notice -= OnVoiceNotice;
            TileStories.Guide.GuideVoiceService.Notice += OnVoiceNotice;
        }

        // The guide's voice raised or lowered one of its system notices
        private static void OnVoiceNotice(string id, bool on) => Host?.SystemNotice(id, on);

        // A first page other than the consent shows (the consent itself holds the slot as its client)
        private static bool FirstPagesRun()
        {
            var page = AppLaunchHost.Host != null ? AppLaunchHost.Host.EntryPage : null;
            return page != null && !(page is ConsentView);
        }

        private static void OnNewVisitor() => Host?.NewVisitor();

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Host = null;
    }
}
