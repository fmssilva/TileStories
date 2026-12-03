namespace TileStories.Services
{
    // Services' registrations: its save slices and its metric events.
    // The composition root calls each Register (AppSaveSlices.Build, AppMetricEvents.Build); CompositionRootGuardTests holds that.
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
        }
    }
}
