using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The visitor's profile on this device (the `profile` slice) and its resolved form: one for the app.
    //   - The picks live in the visitor's store under ts.profile.<field>, one key per field; a field with no key is a new visitor's
    //     default (ProfileRule.Defaults). One profile for the whole app, never per wall.
    //   - Resolved once per change (Set, Forget, Refresh) and kept; Changed is raised once per change. A reader asks Profile (the
    //     plain picks in force) or Resolved (the options, the theme's knobs, the motion); none reads the store.
    //   - The researcher's Adaptive Off gives every visitor the defaults: picks are stored but ignored, and no `profile change`
    //     is written; the switch is read at each resolve.
    //   - The visitor's language is resolved with the rest (Language: LanguageRule.Resolve over the pick, the wall's languages and
    //     the phone's, LanguageContext): one path for every domain. A wall whose languages changed under the service (a live push)
    //     is resolved again on the next ask, without an event, as a swapped store is.
    // Plain C#: the store, the author's and the phone's side (ProfileContext), the theme's knobs and the switch are handed in and
    // read as they are at each resolve. The app's one is AppProfile.Service.
    public sealed class ProfileService
    {
        public const string Theme = "theme", Mode = "mode", Lang = "lang", Audience = "audience", Length = "length", Text = "text", Motion = "motion";
        // The fields a pick may set, in the profile's order
        public static readonly IReadOnlyList<string> Fields = new[] { Theme, Mode, Lang, Audience, Length, Text, Motion };
        // The source of a pick the study makes: never written as a visitor's change
        public const string StudySource = "study";
        // The sources of a visitor's pick in the app's settings (the card's Aa) and of the POI Editor's scope bar
        public const string SettingsSource = "settings";
        public const string BarSource = "bar";
        private const string Asked = "asked", Interests = "interests";
        // The Theme pick's key before the rename (call V7a 9): read, never written
        private const string OldTheme = "style";

        private readonly Func<ICardStateStore> _store;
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

        // Raised once after each change, with the new result already resolved
        public event Action Changed;

        // How many times the profile was resolved (a test's proof of "once per change")
        public int Resolves { get; private set; }

        public ProfileService(Func<ICardStateStore> store, Func<ProfileContext> context,
            Func<string, string, IReadOnlyDictionary<string, string>> knobsAt, Func<bool> adaptive = null, Action<string> logChange = null,
            Func<LanguageContext> languages = null)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _knobsAt = knobsAt;
            _adaptive = adaptive ?? (() => true);
            _logChange = logChange;
            _languages = languages ?? (() => new LanguageContext());
        }

        public static string Key(string field) => ServicesSaveKeys.ProfilePrefix + field;

        // The profile in force, plain values: the stored picks over the defaults; under Adaptive Off the defaults alone
        public VisitorProfile Profile
        {
            get { Ensure(); return _profile; }
        }

        // The profile resolved: the options, the theme's knobs for the visitor's style and mode, the motion
        public ResolvedProfile Resolved
        {
            get { Ensure(); return _resolved; }
        }

        // The visitor's language: their pick when the wall has it, else the phone's when the wall has it (Opens in, Another region),
        // else the wall's fallback; its locale, the fallback and why
        public LanguagePick Language
        {
            get { Ensure(); return _language; }
        }

        // The visitor's options with their language: what a cell, a word and ShownRule read
        public ScopeOptions Scope => Resolved.Options.ToScope(Language.Lang);

        // What the visitor picked, whatever the researcher's switch says: the stored fields over a new visitor's defaults
        public VisitorProfile Stored()
        {
            var store = _store();
            var p = Defaults();
            // - a profile saved before the Theme rename holds the pick under "style": read once, written back under "theme" by the next pick
            p.theme = Read(store, Theme, Read(store, OldTheme, p.theme));
            p.mode = Read(store, Mode, p.mode);
            p.lang = Read(store, Lang, p.lang);
            p.audience = Read(store, Audience, p.audience);
            p.length = Read(store, Length, p.length);
            p.text = Read(store, Text, p.text);
            p.motion = Read(store, Motion, p.motion);
            p.asked = Read(store, Asked, "") == "1";
            string interests = Read(store, Interests, "");
            p.interests = interests == "" ? new List<string>() : interests.Split(',').ToList();
            return p;
        }

        // A new visitor's profile: each dimension's default option (the language: the phone's, or the fallback, by the wall's Opens in)
        public VisitorProfile Defaults()
        {
            var languages = Languages();
            return ProfileRule.Defaults(_context(), languages.OpensIn, languages.Fallback);
        }

        // One pick ("" forgets the field: its default again). source says where from (settings, bar, tour, study): written to the
        // study as `profile change`, never for the study's own nor while Adaptive is off
        public void Set(string field, string value, string source)
        {
            if (!Fields.Contains(field)) throw new ArgumentException("'" + field + "' is no field of the profile a pick sets", nameof(field));
            var store = _store();
            if (string.IsNullOrEmpty(value)) store.Remove(Key(field));
            else store.Set(Key(field), value);
            // - the Theme's old key goes with the first Theme pick (it is only ever read as the fallback)
            if (field == Theme) store.Remove(Key(OldTheme));
            string what = StudyEventRule.ProfileChangeWhat(field, value, source);
            if (what != null && _adaptive()) _logChange?.Invoke(what);
            Refresh();
        }

        // The visitor answered Who's exploring, or skipped it
        public void SetAsked(bool asked)
        {
            if (asked) _store().Set(Key(Asked), "1");
            else _store().Remove(Key(Asked));
            Refresh();
        }

        // Back to a new visitor's profile: every stored field goes
        public void Forget()
        {
            var store = _store();
            foreach (string key in store.Keys.Where(k => k.StartsWith(ServicesSaveKeys.ProfilePrefix, StringComparison.Ordinal)).ToList())
                store.Remove(key);
            Refresh();
        }

        // Resolve again and tell the readers: the data, the phone, the researcher's switch or the store changed under the service
        public void Refresh()
        {
            Resolve();
            Changed?.Invoke();
        }

        // - a store swapped under the service (a test's own) is read on the next ask, without an event
        private void Ensure()
        {
            if (_resolved == null || !ReferenceEquals(_resolvedFor, _store()) || _languagesFor != Languages().Key()) Resolve();
        }

        private void Resolve()
        {
            var languages = Languages();
            _resolvedFor = _store();
            _languagesFor = languages.Key();
            _profile = _adaptive() ? Stored() : Defaults();
            _resolved = ProfileRule.Resolve(_profile, _context(), _knobsAt);
            _language = LanguageRule.Resolve(_profile.lang, languages.Languages, languages.Fallback, languages.OpensIn, languages.Near, languages.Phone);
            Resolves++;
        }

        private LanguageContext Languages() => _languages() ?? new LanguageContext();

        private static string Read(ICardStateStore store, string field, string fallback) =>
            store.TryGet(Key(field), out string value) && value != "" ? value : fallback;
    }

    // The app's one profile service and the device's appearance port, composed at boot (AppProfileHost.Compose).
    // A domain that needs the visitor's options asks AppProfile.Service, never the store.
    public static class AppProfile
    {
        public static ProfileService Service { get; set; }
        public static IDeviceAppearance Device { get; set; }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            Service = null;
            Device = null;
        }
    }
}
