namespace TileStories.Services
{
    // The keys of Services' own save slices (ServicesRegistrations declares them): prefs, consent, study, profile, packs.
    // A key is read and written through DeviceStateStore.Current; its slice says what New visitor does to it.
    public static class ServicesSaveKeys
    {
        // prefs: the visitor's two cue switches ("off" = off; anything else on)
        public const string Sounds = "visitor.sounds";
        public const string Vibration = "visitor.vibration";

        // consent (cleared by New visitor): the answer, who said yes, the anonymous id, the open session and when it started
        public const string ConsentPrefix = "ts.consent.";
        public const string ConsentAnswer = ConsentPrefix + "answer";
        public const string ConsentWho = ConsentPrefix + "who";
        public const string AnonymousId = ConsentPrefix + "id";
        public const string Session = ConsentPrefix + "session";
        public const string SessionStarted = ConsentPrefix + "session_started";

        // study (kept by New visitor): the researcher's adaptation switch ("off" = off) and the condition
        public const string StudyPrefix = "ts.study.";
        public const string Adaptation = StudyPrefix + "adaptation";
        public const string Condition = StudyPrefix + "condition";

        // profile: ts.profile.<field>, one key per field of VisitorProfile (ProfileService.Key); packs (the downloads', kept by New
        // visitor): its keys come with its service
        public const string ProfilePrefix = "ts.profile.";
        public const string PacksPrefix = "ts.packs.";
    }
}
