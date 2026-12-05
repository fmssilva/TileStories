using System.Linq;
using TileStories.Services;

namespace TileStories.Guide
{
    // Guide's registrations: the guidance save slice (the visits and the first pages' memory), the voice's notices and events.
    // AppSaveSlices.Build calls Register. The launch (AppShell) reads and writes the keys below through DeviceStateStore.Current;
    // New visitor clears the slice, so the next launch is a first run again. The tips' memory joins with the guide's own block.
    public static class GuideRegistrations
    {
        private const string Owner = "Guide";

        // The slice's keys, every one under the prefix the slice declares
        public const string Prefix = "ts.guidance.";
        public const string Visits = Prefix + "visits";
        public const string PagesVisit = Prefix + "pages.visit", PagesHow = Prefix + "pages.how", PagesSkipped = Prefix + "pages.skipped",
            PagesEntry = Prefix + "pages.entry", PagesEntryUsed = Prefix + "pages.entry_used", PagesCamLater = Prefix + "pages.cam_later";

        // guidance: how many launches, and how the first pages ended (seen at which visit, Show me how it works, Skip)
        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(new SaveSliceDecl("guidance", Owner, new[] { Prefix }, block: "M2b1", parts: new[] { "tips" }));

        // The voice's system notices (the Lab's unpromptedDef voice.none, voice.failed): the words alone for 1.5 s, the live voice failing
        public static void Register(UnpromptedRegistry things)
        {
            things.Register(new UnpromptedDecl(GuideVoiceService.NoVoiceNotice, UnpromptedClass.Notice, UnpromptedPace.Own, 15,
                "No voice: captions only (after 1.5 s)", "7.1", "GuideVoicePlayer"));
            things.Register(new UnpromptedDecl(GuideVoiceService.FailedNotice, UnpromptedClass.Notice, UnpromptedPace.Own, 15,
                "The live voice failed and was handed on", "7.1", "GuideVoiceService"));
        }

        // The voice's events: a line made live, a live line from the cache, a line said by its words alone
        public static void Register(MetricEventList events) =>
            events.Register(EventListV1.Reference.Single(d => d.Feature == GuideVoiceService.EventFeature));

        // Ask, the tours and a live voice without a network (App > 1.5 > Without a network; the Lab's offlineFormDef records)
        public static void Register(OfflineFormRegistry forms)
        {
            forms.Define(new OfflineForm("ask", "Ask (the live answers)", Owner, new[] { "ask", "card" },
                slow: "Waits the slow network's seconds, then the offline reading",
                offline: "The offline reading: the answers from the wall's own texts, with Azu's line"));
            forms.Define(new OfflineForm("tour", "The tours and their recorded voices, the games", Owner, new[] { "main", "card" }));
            forms.Define(new OfflineForm("voice", "A live voice (an answer spoken)", Owner, new[] { "ask", "card" },
                slow: "The words at once, the voice when it comes", offline: "The words shown, silent (a recorded clip still plays)"));
        }
    }
}
