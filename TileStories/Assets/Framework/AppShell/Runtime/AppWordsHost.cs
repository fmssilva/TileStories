using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Composes the app's word table (AppWords): the framework's word files, loaded by name (WordFileSet: one list asset in the
    // framework's Resources, each domain's <Domain>.words.json at its home), under the running wall's own wording (words/card.json,
    // card_settings.strings: read as it is at each ask, so a wall's edit or a live push shows on the next read).
    //   - Compose() at boot and at the Editor's load, after the profile service (AppWords reads its language and audience).
    //   - UseWall(session) where the wall's config arrives (AppDesignHost, at each scene load); UseWallWords(entries) for a record
    //     handed in (a live push that replaced the wall's settings, an Editor's or a test's).
    public static class AppWordsHost
    {
        private static WordTable _framework;

        // The framework's words alone (no wall's wording): what the Editor and a test read a wall's own layer over
        public static WordTable Framework
        {
            get
            {
                if (_framework != null) return _framework;
                var set = WordFileSet.Load();
                if (set == null) Debug.LogWarning("[Words] the word set was not found at Resources/" + WordFileSet.ResourcePath + ": every label shows its key");
                return _framework = new WordTable(null, set != null ? set.Read() : null,
                    Application.isEditor || Debug.isDebugBuild ? (System.Action<string>)Debug.LogWarning : null);
            }
        }

        // Compose the table: the framework's words, no wall yet (the profile service tells AppWords when the language or the
        // audience moves: AppProfileHost.Compose)
        public static void Compose() => AppWords.Use(Framework);

        // The running wall's own wording, read from its config at each ask
        public static void UseWall(WallSession session) =>
            UseWallWords(session != null ? session.Config?.card_settings?.strings : null);

        // A wall's own wording, one list (null: none)
        public static void UseWallWords(IReadOnlyList<WordEntry> entries) => AppWords.Use(Framework.WithWall(entries));

        // The word files changed on disk (the importer ran): read them again
        public static void Reload()
        {
            var wall = AppWords.Table.Wall;
            _framework = null;
            AppWords.Use(Framework.WithWall(wall));
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => _framework = null;
    }
}
