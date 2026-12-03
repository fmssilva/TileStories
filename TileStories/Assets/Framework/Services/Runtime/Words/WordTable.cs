using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // Where a word comes from: its domain's file (the wall's own word: ""), its owner (the UI element's part id), where it shows
    public readonly struct WordSource
    {
        public readonly string Domain, Owner, Where;

        public WordSource(string domain, string owner, string where)
        {
            Domain = domain ?? "";
            Owner = owner ?? "";
            Where = where ?? "";
        }
    }

    // The interface's words, read by key: the layers in order, the wall's own wording (words/card.json) then the framework's word
    // files (one per domain; a key is unique across them, the files exist for ownership).
    //   - Get(key, lang, audience): the first layer whose entry holds words in that language's cell for that audience
    //     (WordCellRule.Cell); no layer has words there: "" (the visitor is shown nothing, never another language); no layer knows
    //     the key: the key, with one developer warning per key.
    //   - The wall's list is read as it is at each ask (a wall's edit under a running app shows on the next read); the framework's
    //     files are indexed once.
    // Plain C#: the layers and the warning are handed in. The app's one is AppWords.Table.
    public sealed class WordTable
    {
        private static readonly IReadOnlyList<WordEntry> NoWords = new WordEntry[0];

        private readonly IReadOnlyList<WordEntry> _wall;
        private readonly Dictionary<string, WordEntry> _framework;
        private readonly Dictionary<string, string> _domainOf;
        private readonly List<string> _frameworkKeys;
        private readonly Action<string> _warn;
        private readonly HashSet<string> _warned;

        public WordTable(IReadOnlyList<WordEntry> wall, IReadOnlyList<WordFile> framework, Action<string> warn = null)
        {
            _wall = wall ?? NoWords;
            _framework = new Dictionary<string, WordEntry>();
            _domainOf = new Dictionary<string, string>();
            _frameworkKeys = new List<string>();
            _warn = warn;
            _warned = new HashSet<string>();
            if (framework == null) return;
            foreach (var file in framework)
            {
                if (file?.words == null) continue;
                foreach (var word in file.words)
                {
                    if (word == null || string.IsNullOrEmpty(word.key) || _framework.ContainsKey(word.key)) continue;
                    _framework[word.key] = word;
                    _domainOf[word.key] = file.domain ?? "";
                    _frameworkKeys.Add(word.key);
                }
            }
        }

        private WordTable(IReadOnlyList<WordEntry> wall, WordTable from)
        {
            _wall = wall ?? NoWords;
            _framework = from._framework;
            _domainOf = from._domainOf;
            _frameworkKeys = from._frameworkKeys;
            _warn = from._warn;
            _warned = from._warned;
        }

        // The same framework words under another wall's wording (null: none)
        public WordTable WithWall(IReadOnlyList<WordEntry> wall) => new WordTable(wall, this);

        // The wall's own entries, as they are now
        public IReadOnlyList<WordEntry> Wall => _wall;

        public string Get(string key, string lang, string audience)
        {
            if (key == null) return "";
            var wall = WallEntry(key);
            if (wall != null)
            {
                string own = WordCellRule.For(wall.cells, lang, audience);
                if (own != "") return own;
            }
            if (_framework.TryGetValue(key, out var word)) return WordCellRule.For(word.cells, lang, audience);
            if (wall != null) return "";
            if (_warn != null && _warned.Add(key)) _warn("[Words] no word file holds the key '" + key + "': the key is shown");
            return key;
        }

        // A layer knows the key (whatever its cells hold)
        public bool Has(string key) => key != null && (_framework.ContainsKey(key) || WallEntry(key) != null);

        // Where the word comes from: the framework's entry when it has one, else the wall's own
        public WordSource Entry(string key)
        {
            if (key != null && _framework.TryGetValue(key, out var word)) return new WordSource(_domainOf[key], word.owner, word.where);
            var wall = key != null ? WallEntry(key) : null;
            return wall != null ? new WordSource("", wall.owner, wall.where) : new WordSource("", "", "");
        }

        // Every key: the framework's in their files' order, then the wall's own
        public IReadOnlyList<string> Keys
        {
            get
            {
                var keys = new List<string>(_frameworkKeys);
                for (int i = 0; i < _wall.Count; i++)
                {
                    var word = _wall[i];
                    if (word != null && !string.IsNullOrEmpty(word.key) && !_framework.ContainsKey(word.key) && !keys.Contains(word.key)) keys.Add(word.key);
                }
                return keys;
            }
        }

        // A word has an audience's own cells in some layer: it is checked and read per audience
        public bool InAudienceCells(string key)
        {
            var wall = key != null ? WallEntry(key) : null;
            return HasAudienceCell(wall) || (key != null && _framework.TryGetValue(key, out var word) && HasAudienceCell(word));
        }

        // The table as one list of what a visitor reads: per word, a cell for each language (and each audience for a word in
        // audience cells) that has words; WordCoverageRule's input
        public List<WordEntry> Composed(IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var all = new List<WordEntry>();
            foreach (string key in Keys)
            {
                var source = Entry(key);
                var entry = new WordEntry { key = key, owner = source.Owner, where = source.Where };
                bool perAudience = InAudienceCells(key);
                foreach (string lang in languages)
                {
                    if (perAudience)
                        foreach (string audience in audiences) entry.cells.Add(new ScopeCell(lang + "|" + audience, Get(key, lang, audience)));
                    else entry.cells.Add(new ScopeCell(lang, Get(key, lang, "")));
                }
                all.Add(entry);
            }
            return all;
        }

        private static bool HasAudienceCell(WordEntry word)
        {
            if (word?.cells == null) return false;
            foreach (var cell in word.cells)
                if (cell != null && cell.key != null && cell.key.IndexOf('|') >= 0) return true;
            return false;
        }

        private WordEntry WallEntry(string key)
        {
            for (int i = 0; i < _wall.Count; i++)
                if (_wall[i] != null && _wall[i].key == key) return _wall[i];
            return null;
        }
    }
}
