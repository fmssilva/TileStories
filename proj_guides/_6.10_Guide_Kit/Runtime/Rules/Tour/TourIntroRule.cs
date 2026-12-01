using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Guide
{
    // The warm link lines of the tour made from a card (the Lab's src/guide/autotour.js, guidance round 16c: AT_INTRO_SETS,
    // atIntroStart, atIntroLines, atIntroWords, the intro picker inside tourFromCard, the lead-in join, atWords, atSentences, atCapText,
    // atEnd; Unity GuideTourBuilder.PickIntro). Editor row guide.the-tour.tour-from-the-card (Azu's intro lines per set, the intro cap).
    // The developer's rule: Azu is a warm storyteller, never "Now + block name" (round 16b's link words are gone).
    //   - Each kind of block that opens a step has a set of lines (facts, story, text, flip, callout, pics, dates, ba, quiz, back,
    //     other, end, fact1, teaser, morepics, after, gameback).
    //   - Deterministic, no AI: a line is picked by the place and the step: the place's seed plus the set's place, then one stride a
    //     place per further use (so places' first lines differ); never the same line twice in a tour.
    //   - The place's name ({point}) in at most two intro lines of a tour; a third takes another line, else says "this place".
    //   - A line over the intro cap (20 words, the name one word) in any language is never picked.
    //   - A line ending with ":" or "," leads into the block's own words (lower-cased mid-sentence); any other is a sentence before them;
    //     a leading line before a heading's own colon, or with nothing after it, ends with a full stop.
    //   - The end's line and the after / gameback lines are "free": the name as it comes, not counted.
    // Pure; one IntroPicker per tour and language.
    public static class TourIntroRule
    {
        public const int IntroCap = 20;

        // The sets, in the Lab's order (the salt is a set's place here)
        public static readonly IReadOnlyList<string> Sets = new[]
        {
            "facts", "story", "text", "flip", "callout", "pics", "dates", "ba", "quiz", "back", "other", "end", "fact1", "teaser", "morepics", "after", "gameback",
        };

        // A text's words (runs of non-space) (Lab atWords)
        public static int Words(string t) => Regex.Matches(t ?? "", @"\S+").Count;

        // An intro line's words, the place's name counted as one (Lab atIntroWords)
        public static int IntroWords(string t) => Words((t ?? "").Replace("{point}", "X"));

        // A text's sentences: ending at . ! ? …, never after a title's abbreviation ("D. Manuel I", "St. George") or c. (circa)
        public static List<string> Sentences(string t)
        {
            var s = (t ?? "").Trim();
            if (s == "") return new List<string>();
            return Regex.Split(s, @"(?<=[.!?…])(?<!\b(?:D|Dr|St|Sta|Sto|Mr|Mrs|c)\.)\s+(?=\S)").Where(x => x != "").ToList();
        }

        // A sentence closed with a full stop when it has no end mark (Lab atEnd)
        public static string End(string t)
        {
            t = (t ?? "").Trim();
            return t == "" || Regex.IsMatch(t, "[.!?…]$") ? t : t + ".";
        }

        // A long text in its first sentences up to the cap; a first sentence over it is kept whole (Over: the words over) or cut at the
        // cap with "…" (Lab atCapText)
        public static (string Text, bool Cut, int Over) CapText(string t, int cap, bool whole)
        {
            var ss = Sentences(t);
            var outp = new List<string>();
            int n = 0, over = 0;
            foreach (var s in ss)
            {
                int w = Words(s);
                if (outp.Count > 0 && n + w > cap) break;
                outp.Add(s);
                n += w;
            }
            string r = string.Join(" ", outp);
            if (Words(r) > cap)
            {
                if (whole) over = Words(r) - cap;
                else r = Regex.Replace(string.Join(" ", Regex.Matches(r, @"\S+").Cast<Match>().Take(cap - 1).Select(m => m.Value)), "[,;:]$", "") + "…";
            }
            return (r, r != (t ?? "").Trim(), over);
        }

        // A set's salt (its place among the sets)
        public static int Salt(string set) => Math.Max(0, Sets.ToList().IndexOf(set));

        // Where a tour's k-th line of a set starts: the place's seed and the set's salt, then one stride per place with a card
        public static int Start(int seed, string set, int k, int places) => seed + Salt(set) + k * Math.Max(1, places);

        // A place's seed: its index among the places with a card, else a number from its id (h = h * 31 + c, mod 997) (Lab atSeed)
        public static int Seed(string placeId, IReadOnlyList<string> placesWithCard)
        {
            int i = placesWithCard?.ToList().IndexOf(placeId) ?? -1;
            if (i >= 0) return i;
            int h = 0;
            foreach (char c in placeId ?? "") h = (h * 31 + c) % 997;
            return h;
        }

        // The words a block's text may start with in lower case mid-sentence (the Lab's AT_LOWER language pack); any other first word
        // (a name the card writes with a capital: Philip, Tagus, Praça) stays as written
        public static readonly IReadOnlyDictionary<string, string> LowerWords = new Dictionary<string, string>
        {
            { "en", "the a an for in on at by from with about around over under almost nearly some its it this that there here where when what later then today one two three four five six seven eight nine ten hundred" },
            { "pt", "o a os as um uma uns umas durante em no na nos nas por para com de do da cerca quase mais hoje depois antes quando onde dois duas três quatro cinco cem" },
        };

        // Joins an intro line and the block's own words (the tour's step text), in a language
        public static string Join(string link, string body, string lang = "en")
        {
            string cap1(string t) => t.Length == 0 ? t : char.ToUpperInvariant(t[0]) + t.Substring(1);
            body = body ?? "";
            if (string.IsNullOrEmpty(link)) return cap1(body);
            bool lead = Regex.IsMatch(link, "[:,]$");
            if (lead && (body == "" || Regex.IsMatch(body, @"^[^.!?…:]{1,60}:\s")))
            {
                link = Regex.Replace(link, "[:,]$", ".");
                lead = false;
            }
            return link + (body != "" ? " " + (lead ? LowerFirst(body, lang) : cap1(body)) : "");
        }

        // The body's first word in lower case mid-sentence when it is a common word of the language (Lab atLowerFirst); a name, an
        // all-capitals word or a word already in lower case stays
        public static string LowerFirst(string t, string lang = "en")
        {
            var m = Regex.Match(t ?? "", @"^(\S+)");
            if (!m.Success) return t ?? "";
            string w = Regex.Replace(m.Groups[1].Value, @"[^\p{L}]", "");
            if (w == "" || w == w.ToLowerInvariant() || (w.Length > 1 && w == w.ToUpperInvariant())) return t;
            string list = LowerWords.TryGetValue(lang ?? "", out var l) ? l : "";
            if ((" " + list + " ").IndexOf(" " + w.ToLowerInvariant() + " ", StringComparison.Ordinal) < 0) return t;
            return char.ToLowerInvariant(t[0]) + t.Substring(1);
        }
    }

    // One tour's intro picker (Lab tourFromCard's intro(set, free)): it remembers the lines used, each set's uses, and the names said
    public sealed class IntroPicker
    {
        private readonly HashSet<string> _used = new HashSet<string>();
        private readonly Dictionary<string, int> _uses = new Dictionary<string, int>();
        private readonly Func<string, IReadOnlyList<IntroLine>> _lines;
        private readonly int _seed, _places, _cap;
        private readonly string _name, _nameIt;
        private int _names;

        // lines(set): the set's lines in this language; name: the place's name; nameIt: "this place" in this language
        public IntroPicker(Func<string, IReadOnlyList<IntroLine>> lines, int seed, int places, string name, string nameIt, int cap = TourIntroRule.IntroCap)
        {
            _lines = lines;
            _seed = seed;
            _places = places;
            _name = name ?? "";
            _nameIt = nameIt ?? "";
            _cap = cap > 0 ? cap : TourIntroRule.IntroCap;
        }

        public int NamesSaid => _names;

        // The next line of a set, or null when the set has none left under the cap. free: the end's line (the name as it comes, not
        // counted toward the two)
        public IntroPick Pick(string set, bool free = false)
        {
            var ls = (_lines?.Invoke(set) ?? new List<IntroLine>()).Where(x => x != null && x.Text.Trim() != "" && x.MaxWords <= _cap).ToList();
            int n = ls.Count;
            if (n == 0) return null;
            int k = _uses.TryGetValue(set, out var u) ? u : 0;
            int start = TourIntroRule.Start(_seed, set, k, _places) % n;
            IntroLine p = null;
            bool noName = false;
            for (int i = 0; i < n && p == null; i++)
            {
                var x = ls[(start + i) % n];
                if (!_used.Contains(x.Key) && !(x.Names && _names >= 2 && !free)) p = x;
            }
            for (int i = 0; i < n && p == null; i++)
            {
                var y = ls[(start + i) % n];
                if (!_used.Contains(y.Key)) { p = y; noName = true; }
            }
            if (p == null) return null;
            _used.Add(p.Key);
            _uses[set] = k + 1;
            if (p.Names && !noName && !free) _names++;
            string t = p.Text.Contains("{point}") ? p.Text.Replace("{point}", noName ? _nameIt : _name) : p.Text;
            return new IntroPick { Key = p.Key, Index = p.Index, Set = set, Text = t.Length == 0 ? t : char.ToUpperInvariant(t[0]) + t.Substring(1), NoName = noName };
        }
    }
}
