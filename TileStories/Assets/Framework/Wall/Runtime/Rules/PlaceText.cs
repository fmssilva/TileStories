// A place's visitor words: its name and summary, the one accessor every reader goes through
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Every read of a place's name or summary (the marker's label, the card's header, the search, the minimap, the chips) comes
    // through here. A visitor reads the cell at their language and audience (AppWords: the profile's; no profile = the author's view,
    // the first cell with words); no other language stands in, so a place with no name in that language shows "". The Editor reads
    // its own language's cell ("en"), else the first with words. Never null.
    public static class PlaceText
    {
        // The Editor's language: its labels, lists and messages name places in it
        public const string EditorLanguage = "en";

        // The visitor's language and audience now (the author's view when no profile runs)
        public static WordAt Visitor => new WordAt(AppWords.Language, AppWords.Audience);

        // The place's name for the visitor ("" for none)
        public static string Name(POIData poi) => Name(poi, Visitor);

        // The place's name at a language and audience ("" for none)
        public static string Name(POIData poi, WordAt at) => poi == null ? "" : at.Of(poi.name);

        // The place's summary for the visitor ("" for none)
        public static string Summary(POIData poi) => Summary(poi, Visitor);

        // The place's summary at a language and audience ("" for none)
        public static string Summary(POIData poi, WordAt at) => poi == null ? "" : at.Of(poi.summary);

        // The place's name as the Editor names it ("" for none)
        public static string EditorName(POIData poi) => Editor(poi?.name);

        // The Editor's language cell alone ("" for none): what an edit box in the Editor's language shows and a blank check reads
        public static string EditorCell(IReadOnlyList<ScopeCell> word) => WordAt.OwnCell(word, EditorLanguage) ?? "";

        // A word as the Editor reads it: its "en" cell, else its first cell with words ("" for none)
        public static string Editor(IReadOnlyList<ScopeCell> word) => WordAt.OwnCell(word, EditorLanguage) ?? WordAt.Author.Of(word);

        // One text in every wall language's cell (null languages: the framework's), a new place's or a demo's name
        public static List<ScopeCell> Words(string text, WallLanguages languages = null) =>
            WordCellRule.InEvery(WallLanguageRule.Codes(languages ?? new WallLanguages()), text);

        // Write the Editor's language cell of a word (the list made when absent; a blank text removes the cell); returns the list
        public static List<ScopeCell> SetEditor(List<ScopeCell> word, string text)
        {
            word ??= new List<ScopeCell>();
            if (string.IsNullOrEmpty(text)) word.RemoveAll(c => c != null && c.key == EditorLanguage);
            else WordCellRule.Set(word, EditorLanguage, "", text, false, new string[0]);
            return word;
        }
    }
}
