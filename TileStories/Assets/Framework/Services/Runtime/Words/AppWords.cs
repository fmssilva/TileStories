using System;

namespace TileStories.Services
{
    // The app's one word table and its reader, composed at boot (AppWordsHost.Compose). A domain's label is AppWords.Get(key):
    // the word in the visitor's language and for their audience (AppProfile.Service), never another language.
    // Changed is raised once when the table, the language or the audience moved: a screen that keeps labels writes them again.
    public static class AppWords
    {
        private static readonly WordTable NoTable = new WordTable(null, null);
        private static WordTable _table;
        private static string _language = "";
        private static string _audience = "";

        public static event Action Changed;

        // Never null: an app with no word set reads every key as itself
        public static WordTable Table => _table ?? NoTable;

        // The visitor's language and audience, as the profile resolves them now (no service: none)
        public static string Language => AppProfile.Service != null ? AppProfile.Service.Language.Lang : "";
        public static string Audience => AppProfile.Service != null ? AppProfile.Service.Resolved.Options.Audience : "";

        public static string Get(string key) => Table.Get(key, Language, Audience);

        // The table changed (boot, a wall's words arrived, a live push)
        public static void Use(WordTable table)
        {
            _table = table;
            _language = Language;
            _audience = Audience;
            Changed?.Invoke();
        }

        // The profile changed: tell the readers when the language or the audience is another
        public static void ProfileMoved()
        {
            string language = Language, audience = Audience;
            if (language == _language && audience == _audience) return;
            _language = language;
            _audience = audience;
            Changed?.Invoke();
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            _table = null;
            _language = "";
            _audience = "";
            Changed = null;
        }
    }
}
