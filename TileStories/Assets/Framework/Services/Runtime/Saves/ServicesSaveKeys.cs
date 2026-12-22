// The keys of Services' own save slices: consent, study, profile, packs.
// A setting is read and written through AppSettings.Service; Sounds is sound.cues' store key, which tests plant to see New visitor clear it.
namespace TileStories.Services
{
    public static class ServicesSaveKeys
    {
        public const string Sounds = SettingsStore.PrefsPrefix + ServicesSettings.SoundCues;

        public const string ConsentPrefix = "ts.consent.";
        public const string ConsentAnswer = ConsentPrefix + "answer";
        public const string ConsentWho = ConsentPrefix + "who";
        public const string AnonymousId = ConsentPrefix + "id";
        public const string Session = ConsentPrefix + "session";
        public const string SessionStarted = ConsentPrefix + "session_started";

        public const string StudyPrefix = "ts.study.";
        public const string Adaptation = StudyPrefix + "adaptation";
        public const string Condition = StudyPrefix + "condition";

        public const string ProfilePrefix = SettingsStore.ProfilePrefix;
        public const string PacksPrefix = "ts.packs.";
    }
}
