using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One term of the wall's shared vocabulary (eras.json terms[]; Lab terms.js, D.wall.terms rows of a kind), eras only for now.
    // An era is a span of years: from inclusive, to exclusive, "" = open (ParseDate reads both). The key is the Lab's id ("er_baroque").
    [Serializable]
    public class TermEntry
    {
        public string key = "";

        // TermKinds
        public string kind = TermKinds.Era;

        // The era's name in every language (words by language only: "en", "pt")
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> name = new();

        // A short form for a tight key ("Manu."); empty = the name is used
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> @short = new();

        public string from = "";
        public string to = "";
    }

    // The kinds of term the wall's terms[] holds
    public static class TermKinds
    {
        public const string Era = "era";
    }
}
