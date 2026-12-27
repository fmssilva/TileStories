// Services' setting keys: look, profile guide picks, sound, motion, maps app.
// ServicesRegistrations.Register(SettingsRegistry) declares them; a reader holds these ids, never a store key.
namespace TileStories.Services
{
    public static class ServicesSettings
    {
        private const string Owner = "Services";

        public const string LookTheme = "look.theme", LookMode = "look.mode", LookText = "look.text", LookLang = "look.lang";
        public const string GuideAudience = "guide.audience", GuideLength = "guide.length", GuideInterests = "guide.interests";
        public const string SoundCues = "sound.cues", SoundVibration = "sound.vibration", SoundPlace = "sound.place", SoundCaptions = "sound.captions";
        public const string VoiceVolume = "sound.voice_volume", MusicVolume = "sound.music_volume", EffectsVolume = "sound.effects_volume",
            HapticStrength = "sound.haptic_strength";
        public const string MotionReduce = "motion.reduce";
        public const string VisitMaps = "visit.maps";

        public const string MotionPhone = "phone", MotionFull = "full", MotionCalm = "calm", MotionReduced = "reduced";

        private const string OldSounds = "visitor.sounds", OldVibration = "visitor.vibration", OldTheme = SettingsStore.ProfilePrefix + "style";

        public static void Register(SettingsRegistry keys)
        {
            const SettingScope both = SettingScope.Visitor | SettingScope.Wall;
            keys.Declare(new SettingKey(LookTheme, Owner, SettingArea.Look, SettingKind.Choice, "", optionsFrom: "the wall's themes", scope: both, field: "theme", oldKeys: OldTheme, editorRow: "app.design-system", reader: "ProfileService"));
            keys.Declare(new SettingKey(LookMode, Owner, SettingArea.Look, SettingKind.Choice, "phone", optionsFrom: "the theme's modes, phone", scope: both, field: "mode", editorRow: "app.design-system", reader: "ProfileRule"));
            keys.Declare(new SettingKey(LookText, Owner, SettingArea.Look, SettingKind.Choice, "phone", options: "phone|s|m|l|xl", field: "text", editorRow: "app.screens.settings-and-you", reader: "TextStepRule"));
            keys.Declare(new SettingKey(LookLang, Owner, SettingArea.Look, SettingKind.Choice, "", optionsFrom: "the wall's languages, phone", scope: both, field: "lang", editorRow: "words.languages", reader: "LanguageRule"));
            keys.Declare(new SettingKey(GuideAudience, Owner, SettingArea.Guide, SettingKind.Choice, "", optionsFrom: "App 1.1 audiences", field: "audience", editorRow: "app.profiles", reader: "ProfileRule"));
            keys.Declare(new SettingKey(GuideLength, Owner, SettingArea.Guide, SettingKind.Choice, "", optionsFrom: "App 1.1 depths", field: "length", editorRow: "app.profiles", reader: "ProfileRule"));
            keys.Declare(new SettingKey(GuideInterests, Owner, SettingArea.Guide, SettingKind.List, "", optionsFrom: "App 1.1 interests", field: "interests", reader: "Guide"));
            keys.Declare(new SettingKey(SoundCues, Owner, SettingArea.Sound, SettingKind.Bool, "on", oldKeys: OldSounds, editorRow: "app.sound-and-haptics", reader: "UiCueService"));
            keys.Declare(new SettingKey(SoundVibration, Owner, SettingArea.Sound, SettingKind.Bool, "on", oldKeys: OldVibration, editorRow: "app.sound-and-haptics", reader: "UiCueService"));
            keys.Declare(new SettingKey(SoundPlace, Owner, SettingArea.Sound, SettingKind.Bool, "on", scope: both, editorRow: "app.screens.settings-and-you", reader: "audio mix (later)"));
            keys.Declare(new SettingKey(VoiceVolume, Owner, SettingArea.Sound, SettingKind.Float, "1", range: "0..1", editorRow: "app.sound-and-haptics", reader: "GuideVoicePlayer"));
            keys.Declare(new SettingKey(MusicVolume, Owner, SettingArea.Sound, SettingKind.Float, "0.8", range: "0..1", editorRow: "app.sound-and-haptics", reader: "the place's music (later)"));
            keys.Declare(new SettingKey(EffectsVolume, Owner, SettingArea.Sound, SettingKind.Float, "1", range: "0..1", editorRow: "app.sound-and-haptics", reader: "UiCueService"));
            keys.Declare(new SettingKey(HapticStrength, Owner, SettingArea.Sound, SettingKind.Float, "1", range: "0..1", editorRow: "app.sound-and-haptics", reader: "UiCueService"));
            keys.Declare(new SettingKey(SoundCaptions, Owner, SettingArea.Sound, SettingKind.Bool, "on", editorRow: "app.design-system.media-kit", reader: "VideoPiece, Guide"));
            keys.Declare(new SettingKey(MotionReduce, Owner, SettingArea.Sound, SettingKind.Choice, MotionPhone, options: "phone|full|calm|reduced", field: "motion", reader: "ProfileRule, MotionRule"));
            keys.Declare(new SettingKey(VisitMaps, Owner, SettingArea.Visit, SettingKind.Choice, "ask", options: "ask|google|apple|phone", editorRow: "app.screens.settings-and-you", reader: "Geo (later)"));
        }
    }
}
