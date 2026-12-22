// The visitor's profile in force and resolved: one for the app.
// Its fields are setting keys (ServicesSettings), read and written through a SettingsService; Adaptive Off gives the defaults.
// A change through the settings service, here or elsewhere, resolves once and raises Changed once.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public sealed class ProfileService
    {
        public const string Theme = "theme", Mode = "mode", Lang = "lang", Audience = "audience", Length = "length", Text = "text", Motion = "motion";
        public static readonly IReadOnlyList<string> Fields = new[] { Theme, Mode, Lang, Audience, Length, Text, Motion };
        public const string StudySource = "study";
        public const string SettingsSource = "settings";
        public const string BarSource = "bar";
        private const string Asked = "asked";

        private static readonly IReadOnlyDictionary<string, string> Ids = new Dictionary<string, string>
        {
            [Theme] = ServicesSettings.LookTheme, [Mode] = ServicesSettings.LookMode, [Lang] = ServicesSettings.LookLang,
            [Audience] = ServicesSettings.GuideAudience, [Length] = ServicesSettings.GuideLength, [Text] = ServicesSettings.LookText,
            [Motion] = ServicesSettings.MotionReduce,
        };

        private readonly SettingsService _settings;
        private readonly Func<ProfileContext> _context;
        private readonly Func<string, string, IReadOnlyDictionary<string, string>> _knobsAt;
        private readonly Func<bool> _adaptive;
        private readonly Action<string> _logChange;
        private readonly Func<LanguageContext> _languages;

        private ICardStateStore _resolvedFor;
        private string _languagesFor;
        private VisitorProfile _profile;
        private ResolvedProfile _resolved;
        private LanguagePick _language;
        private bool _setting;

        public event Action Changed;

        public int Resolves { get; private set; }

        public ProfileService(Func<ICardStateStore> store, Func<ProfileContext> context,
            Func<string, string, IReadOnlyDictionary<string, string>> knobsAt, Func<bool> adaptive = null, Action<string> logChange = null,
            Func<LanguageContext> languages = null)
            : this(OwnSettings(store), context, knobsAt, adaptive, logChange, languages)
        {
        }

        public ProfileService(SettingsService settings, Func<ProfileContext> context,
            Func<string, string, IReadOnlyDictionary<string, string>> knobsAt, Func<bool> adaptive = null, Action<string> logChange = null,
            Func<LanguageContext> languages = null)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _knobsAt = knobsAt;
            _adaptive = adaptive ?? (() => true);
            _logChange = logChange;
            _languages = languages ?? (() => new LanguageContext());
            _settings.Changed += OnSetting;
        }

        public SettingsService Settings => _settings;

        public static string IdOf(string field) => Ids.TryGetValue(field ?? "", out string id) ? id : "";

        public static string Key(string field) => SettingsStore.ProfilePrefix + field;

        public VisitorProfile Profile
        {
            get { Ensure(); return _profile; }
        }

        public ResolvedProfile Resolved
        {
            get { Ensure(); return _resolved; }
        }

        public LanguagePick Language
        {
            get { Ensure(); return _language; }
        }

        public ScopeOptions Scope => Resolved.Options.ToScope(Language.Lang);

        public VisitorProfile Stored()
        {
            var p = Defaults();
            p.theme = Pick(Theme, p.theme);
            p.mode = Pick(Mode, p.mode);
            p.lang = Pick(Lang, p.lang);
            p.audience = Pick(Audience, p.audience);
            p.length = Pick(Length, p.length);
            p.text = Pick(Text, p.text);
            p.motion = Pick(Motion, p.motion);
            p.asked = _settings.Store.TryGet(Key(Asked), out string asked) && asked == "1";
            p.interests = _settings.Picked(ServicesSettings.GuideInterests, out _) ? _settings.List(ServicesSettings.GuideInterests).ToList() : new List<string>();
            return p;
        }

        public VisitorProfile Defaults()
        {
            var languages = Languages();
            return ProfileRule.Defaults(_context(), languages.OpensIn, languages.Fallback);
        }

        public void Set(string field, string value, string source)
        {
            if (!Fields.Contains(field)) throw new ArgumentException("'" + field + "' is no field of the profile a pick sets", nameof(field));
            _setting = true;
            try { _settings.Set(IdOf(field), value); }
            finally { _setting = false; }
            string what = StudyEventRule.ProfileChangeWhat(field, value, source);
            if (what != null && _adaptive()) _logChange?.Invoke(what);
            Refresh();
        }

        public void SetAsked(bool asked)
        {
            if (asked) _settings.Store.Set(Key(Asked), "1");
            else _settings.Store.Remove(Key(Asked));
            Refresh();
        }

        public void Forget()
        {
            var store = _settings.Store;
            foreach (string key in store.Keys.Where(k => k.StartsWith(SettingsStore.ProfilePrefix, StringComparison.Ordinal)).ToList())
                store.Remove(key);
            Refresh();
        }

        public void Detach() => _settings.Changed -= OnSetting;

        public void Refresh()
        {
            Resolve();
            Changed?.Invoke();
        }

        private void OnSetting(string id)
        {
            if (_setting || id == ServicesSettings.GuideInterests || !Ids.Values.Contains(id)) return;
            Refresh();
        }

        private string Pick(string field, string fallback) => _settings.Picked(IdOf(field), out string v) ? v : fallback;

        private void Ensure()
        {
            if (_resolved == null || !ReferenceEquals(_resolvedFor, _settings.Store) || _languagesFor != Languages().Key()) Resolve();
        }

        private void Resolve()
        {
            var languages = Languages();
            _resolvedFor = _settings.Store;
            _languagesFor = languages.Key();
            _profile = _adaptive() ? Stored() : Defaults();
            _resolved = ProfileRule.Resolve(_profile, _context(), _knobsAt);
            _language = LanguageRule.Resolve(_profile.lang, languages.Languages, languages.Fallback, languages.OpensIn, languages.Near, languages.Phone);
            Resolves++;
        }

        private LanguageContext Languages() => _languages() ?? new LanguageContext();

        private static SettingsService OwnSettings(Func<ICardStateStore> store)
        {
            if (store == null) throw new ArgumentNullException(nameof(store));
            var keys = new SettingsRegistry();
            ServicesSettings.Register(keys);
            return new SettingsService(keys, store);
        }
    }

    public static class AppProfile
    {
        public static ProfileService Service { get; set; }
        public static IDeviceAppearance Device { get; set; }

        public static void ResetStaticState()
        {
            Service = null;
            Device = null;
        }
    }
}
