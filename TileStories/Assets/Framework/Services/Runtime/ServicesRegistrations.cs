using System.Linq;

namespace TileStories.Services
{
    // Services' registrations: its save slices, offline forms, metric events and unprompted things.
    // The composition root calls each Register (AppSaveSlices.Build, AppMetricEvents.Build, AppUnprompted.Build); CompositionRootGuardTests holds that.
    public static class ServicesRegistrations
    {
        private const string Owner = "Services";
        private const string Block = "M2a";

        // profile, prefs, consent (cleared by New visitor); packs and study (kept)
        public static void Register(SaveSliceRegistry slices)
        {
            slices.Register(new SaveSliceDecl(SaveSlices.Profile, Owner, new[] { ServicesSaveKeys.ProfilePrefix }, block: Block));
            slices.Register(new SaveSliceDecl(SaveSlices.Prefs, Owner, new[] { ServicesSaveKeys.Sounds, ServicesSaveKeys.Vibration }, block: Block));
            slices.Register(new SaveSliceDecl(SaveSlices.Consent, Owner, new[] { ServicesSaveKeys.ConsentPrefix }, block: Block));
            slices.Register(new SaveSliceDecl(SaveSlices.Packs, Owner, new[] { ServicesSaveKeys.PacksPrefix }, ForgetKind.Keep, Block,
                why: "a download is never deleted"));
            slices.Register(new SaveSliceDecl(SaveSlices.Study, Owner, new[] { ServicesSaveKeys.StudyPrefix }, ForgetKind.Keep, Block,
                why: "the researcher's switches and the recorded session files belong to the study, not to the visitor"));
        }

        // The visit pack's download and what is sent, without a network (App > 1.5 > Without a network; the Lab's offlineFormDef records)
        public static void Register(OfflineFormRegistry forms)
        {
            forms.Define(new OfflineForm("pack", "The visit pack's download (Full)", Owner, new[] { "settings", "start" },
                mobile: "Follows the Wi-Fi rule (1.5 › Packs and downloads)", slow: "Waits for Wi-Fi", offline: "Waits for Wi-Fi"));
            forms.Define(new OfflineForm("send", "Messages, the opinion and the metrics", Owner, new[] { "card", "settings" },
                slow: "Wait on the phone, then go", offline: "Wait on the phone, then go when the network is back"));
        }

        // session, profile, app and frame: the study's own events
        public static void Register(MetricEventList events)
        {
            events.Register(new MetricEventDecl("session", new[] { "start", "end" }, Block,
                "start: what = the profile (audience/depth/style/language); end: what = why, ms = the session's length", Owner));
            events.Register(new MetricEventDecl("profile", new[] { "change" }, Block,
                "what = the field = its value (where from: settings, bar, tour); none for the study's own nor under Adaptive Off", Owner));
            events.Register(new MetricEventDecl("app", new[] { "consent", "error" }, Block,
                "consent: what = yes and who said it; error: what = its first 40 characters", Owner));
            events.Register(new MetricEventDecl("frame", new[] { "perf" }, Block,
                "ms = the frame time's p95 over the last minute; what = the thermal state", Owner));
            events.Register(new MetricEventDecl("unprompted", new[] { "shown", "taken", "notnow", "ignored" }, Block,
                "what: the thing (services/unprompted.js), for features found unprompted", Owner));
            // show (MD-410, 428): a path the guide or a tour named that is not there; declared only (the emitters come with their blocks)
            events.Register(EventListV1.Reference.Single(d => d.Feature == "show"));
        }

        // What Services shows unasked (App > 1.5 > What plays at once > Unprompted things; the Lab's unpromptedDef records): the
        // network's notice and line, the visit pack's offer, battery saver, a call, bright light (silent: nothing drawn)
        public static void Register(UnpromptedRegistry things)
        {
            things.Register(new UnpromptedDecl("net.notice", UnpromptedClass.Notice, UnpromptedPace.State, 30,
                "Network: the banner, then a mark; Back online and what was sent", "app.policy", "NetworkNoticeView"));
            things.Register(new UnpromptedDecl("net.say", UnpromptedClass.Notice, UnpromptedPace.Own, 25,
                "The guide's line when a feature goes offline or slow (once per feature)", "app.policy", "NetworkNoticeView"));
            // - "once" twice, as the Lab has it: the pace and the once-a-visit flag (kit finding F6)
            things.Register(new UnpromptedDecl("pack.offer", UnpromptedClass.Offer, UnpromptedPace.Once, 30,
                "Take the visit with you? (once, after the consent, on Wi-Fi)", "library.packs", "PackOfferView", once: true, holdsWhileDrawn: true));
            things.Register(new UnpromptedDecl("power.saver", UnpromptedClass.Notice, UnpromptedPace.Once, 14,
                "Battery saver is on: lighter effects (said once)", "app.policy", "PowerSaveRule"));
            things.Register(new UnpromptedDecl("audio.call", UnpromptedClass.Notice, UnpromptedPace.State, 16,
                "A call paused the guide: tap to go on", "app.policy", "AudioInterruptionRule"));
            things.Register(new UnpromptedDecl("bright.light", UnpromptedClass.Notice, UnpromptedPace.State, 5,
                "Bright light (a silent state: the look changes, nothing is said)", "app.design-system.looks", "BrightLightRule", silent: true));
        }
    }
}
