using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    // Which domain owns a word, from its owner (the UI element's part id): an exact part id first, else the longest prefix that matches
    // ("bd:" every card block, "exp:time" the time control), else none (the word is reported, never written). The table is data the
    // builder keeps (word_owners.json beside the importer); the Lab's part ids and their domains change with the Lab.
    public sealed class WordOwnerMap
    {
        private readonly Dictionary<string, string> exact = new Dictionary<string, string>();
        private readonly List<(string Prefix, string Domain)> prefixes = new List<(string, string)>();

        public WordOwnerMap Exact(string owner, string domain)
        {
            exact[owner ?? ""] = domain ?? "";
            return this;
        }

        public WordOwnerMap Prefix(string prefix, string domain)
        {
            prefixes.Add((prefix ?? "", domain ?? ""));
            return this;
        }

        public string DomainOf(string owner)
        {
            owner = owner ?? "";
            if (exact.TryGetValue(owner, out var d)) return d;
            string best = "";
            int len = -1;
            foreach (var p in prefixes)
                if (p.Prefix.Length > len && owner.StartsWith(p.Prefix, StringComparison.Ordinal))
                {
                    best = p.Domain;
                    len = p.Prefix.Length;
                }
            return best;
        }
    }

    // One cell the importer kept because the author changed it in Unity while the Lab changed it too
    public readonly struct WordConflict
    {
        public readonly string Domain, Key, Cell, Authors, Labs;

        public WordConflict(string domain, string key, string cell, string authors, string labs)
        {
            Domain = domain;
            Key = key;
            Cell = cell;
            Authors = authors;
            Labs = labs;
        }
    }

    // One domain's counts after a run
    public sealed class WordDomainCounts
    {
        public string Domain = "";
        public int Words, Cells, AudienceWords, Added, Updated, MovedIn, MovedOut, Orphans;
        // per language: the words with no text in it (the missing-translations list's input)
        public Dictionary<string, int> Empty = new Dictionary<string, int>();
    }

    // What a run did, for the importer's report: per domain, the moves (key, from, to), the orphans (a word a file holds that the CSV no
    // longer has: kept, never deleted), the rows no domain owns (owner, words), the conflicts, the CSV's own problems
    public sealed class WordImportReport
    {
        public List<WordDomainCounts> Domains = new List<WordDomainCounts>();
        public List<(string Key, string From, string To)> Moved = new List<(string, string, string)>();
        public List<(string Domain, string Key)> Orphans = new List<(string, string)>();
        public List<(string Owner, int Words)> Unowned = new List<(string, int)>();
        public List<WordConflict> Conflicts = new List<WordConflict>();
        public List<string> Problems = new List<string>();
        public int Rows, Words;

        public bool Clean => Problems.Count == 0 && Unowned.Count == 0;
    }

    // The write plan: every domain's file after the run (those it changed listed in Changed), and the report
    public sealed class WordImportPlan
    {
        public SortedDictionary<string, WordFile> Files = new SortedDictionary<string, WordFile>(StringComparer.Ordinal);
        public SortedSet<string> Changed = new SortedSet<string>(StringComparer.Ordinal);
        public WordImportReport Report = new WordImportReport();
    }

    // The words importer's planning rule (_6.0 §3 and §4.2 M2a, _6.8 part 3): the Lab's ui_words.csv split by owner into one word file
    // per domain, re-run at each block's start.
    //   - Stable keys: a word is its key (the Lab's own id, never renamed). A key whose owner now belongs to another domain moves there
    //     with its cells (the author's edits go with it); its owner and where follow the CSV.
    //   - Adds: a new key is appended to its domain's file in the CSV's order (existing words keep their order: small diffs).
    //   - Never overwrites a changed cell: a cell still holding what the last run wrote (its entry's lab cells) takes the Lab's new text;
    //     a cell the author changed is kept, and a Lab change to it is reported as a conflict. A cell the Lab dropped goes only when the
    //     author never touched it.
    //   - Orphans: a word a file holds that the CSV no longer has is reported, never deleted.
    //   - Cells (WordCellRule's shape): an interface word "<lang>"; a word with an audience row: "<lang>|<audience>" for every audience,
    //     the audience row's text for its audience and the row's for the others (the Lab's TAud of TXAUD, core/words.js). An empty text
    //     writes no cell (no other language stands in; the missing-translations list counts it).
    // Pure: the CSV, the owners map, the audiences and the existing files are arguments; the plan is the files to write and the report.
    public static class WordImportRule
    {
        public static WordImportPlan Plan(WordCsv csv, IReadOnlyList<string> audiences, WordOwnerMap owners, IReadOnlyDictionary<string, WordFile> existing)
        {
            var plan = new WordImportPlan();
            var rep = plan.Report;
            var auds = audiences ?? Array.Empty<string>();
            rep.Problems.AddRange(WordCsvRule.Problems(csv, auds, csv.Langs.FirstOrDefault() ?? "en"));
            rep.Rows = csv.Rows.Count;

            foreach (var kv in existing ?? new Dictionary<string, WordFile>())
                plan.Files[kv.Key] = Copy(kv.Value, kv.Key);
            var where = new Dictionary<string, string>();
            foreach (var f in plan.Files)
                foreach (var w in f.Value.words)
                    where[w.key] = f.Key;

            var incoming = Incoming(csv, auds);
            var unowned = new Dictionary<string, int>();
            var counts = new Dictionary<string, WordDomainCounts>();
            WordDomainCounts Count(string d) => counts.TryGetValue(d, out var c) ? c : counts[d] = new WordDomainCounts { Domain = d };

            foreach (var w in incoming)
            {
                string domain = owners?.DomainOf(w.Row.Owner) ?? "";
                if (domain == "")
                {
                    unowned[w.Row.Owner] = (unowned.TryGetValue(w.Row.Owner, out var n) ? n : 0) + 1;
                    continue;
                }
                rep.Words++;
                var file = FileOf(plan, domain);
                if (!where.TryGetValue(w.Row.Key, out var at))
                {
                    file.words.Add(new WordEntry { key = w.Row.Key, owner = w.Row.Owner, where = w.Row.Where, cells = Clone(w.Cells), lab = Clone(w.Cells) });
                    where[w.Row.Key] = domain;
                    Count(domain).Added++;
                    plan.Changed.Add(domain);
                    continue;
                }
                var entry = plan.Files[at].words.First(e => e.key == w.Row.Key);
                if (at != domain)
                {
                    plan.Files[at].words.Remove(entry);
                    file.words.Add(entry);
                    where[w.Row.Key] = domain;
                    rep.Moved.Add((w.Row.Key, at, domain));
                    Count(at).MovedOut++;
                    Count(domain).MovedIn++;
                    plan.Changed.Add(at);
                    plan.Changed.Add(domain);
                }
                bool changed = entry.owner != w.Row.Owner || entry.where != w.Row.Where;
                entry.owner = w.Row.Owner;
                entry.where = w.Row.Where;
                if (Merge(entry, w.Cells, domain, rep.Conflicts)) { changed = true; Count(domain).Updated++; }
                if (changed) plan.Changed.Add(domain);
            }

            var inCsv = new HashSet<string>(incoming.Select(w => w.Row.Key));
            foreach (var f in plan.Files)
                foreach (var e in f.Value.words)
                    if (!inCsv.Contains(e.key))
                    {
                        rep.Orphans.Add((f.Key, e.key));
                        Count(f.Key).Orphans++;
                    }
            rep.Unowned = unowned.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value)).ToList();

            foreach (var f in plan.Files)
            {
                var c = Count(f.Key);
                c.Words = f.Value.words.Count;
                c.Cells = f.Value.words.Sum(e => e.cells.Count);
                c.AudienceWords = f.Value.words.Count(e => e.cells.Any(x => x.key.IndexOf('|') >= 0));
                foreach (var l in csv.Langs)
                    c.Empty[l] = f.Value.words.Count(e => !e.cells.Any(x => (x.key == l || x.key.StartsWith(l + "|", StringComparison.Ordinal)) && x.value.Trim() != ""));
            }
            rep.Domains = counts.Values.Where(c => plan.Files.ContainsKey(c.Domain)).OrderBy(c => c.Domain, StringComparer.Ordinal).ToList();
            return plan;
        }

        // Three-way merge of one word's cells: what the file holds (cells), what the last run wrote (lab), what the CSV says now. True
        // when the file's cells changed
        private static bool Merge(WordEntry e, List<ScopeCell> now, string domain, List<WordConflict> conflicts)
        {
            bool changed = false;
            var cells = e.cells ?? new List<ScopeCell>();
            var lab = e.lab ?? new List<ScopeCell>();
            foreach (var inc in now)
            {
                var cur = cells.FirstOrDefault(c => c.key == inc.key);
                var was = lab.FirstOrDefault(c => c.key == inc.key);
                if (cur == null)
                {
                    if (was == null)
                    {
                        cells.Add(new ScopeCell(inc.key, inc.value));
                        changed = true;
                    }
                    else if (was.value != inc.value) conflicts.Add(new WordConflict(domain, e.key, inc.key, "(cleared)", inc.value));
                    continue;
                }
                bool untouched = was != null && cur.value == was.value;
                if (untouched)
                {
                    if (cur.value != inc.value)
                    {
                        cur.value = inc.value;
                        changed = true;
                    }
                }
                else if (cur.value != inc.value && (was == null || was.value != inc.value))
                    conflicts.Add(new WordConflict(domain, e.key, inc.key, cur.value, inc.value));
            }
            foreach (var cur in cells.ToList())
            {
                if (now.Any(c => c.key == cur.key)) continue;
                var was = lab.FirstOrDefault(c => c.key == cur.key);
                if (was != null && was.value == cur.value)
                {
                    cells.Remove(cur);
                    changed = true;
                }
            }
            e.cells = cells;
            e.lab = Clone(now);
            return changed;
        }

        private sealed class Word
        {
            public WordRow Row;
            public List<ScopeCell> Cells;
        }

        // The CSV's words with their cells, in the CSV's order (an audience row joins its word)
        private static List<Word> Incoming(WordCsv csv, IReadOnlyList<string> audiences)
        {
            var byKey = new Dictionary<string, WordRow>();
            var audRows = new Dictionary<string, Dictionary<string, WordRow>>();
            var order = new List<WordRow>();
            foreach (var r in csv.Rows)
            {
                var a = WordCsvRule.AudienceRow(r.Key, audiences);
                if (a != null)
                {
                    if (!audRows.TryGetValue(a.Value.Key, out var m)) audRows[a.Value.Key] = m = new Dictionary<string, WordRow>();
                    m[a.Value.Audience] = r;
                    continue;
                }
                if (byKey.ContainsKey(r.Key)) continue;
                byKey[r.Key] = r;
                order.Add(r);
            }
            var words = new List<Word>();
            foreach (var r in order)
            {
                var cells = new List<ScopeCell>();
                if (audRows.TryGetValue(r.Key, out var own))
                {
                    foreach (var a in audiences)
                        foreach (var l in csv.Langs)
                        {
                            string v = own.TryGetValue(a, out var ar) ? Text(ar, l) : Text(r, l);
                            if (v != "") cells.Add(new ScopeCell(l + "|" + a, v));
                        }
                }
                else
                    foreach (var l in csv.Langs)
                    {
                        string v = Text(r, l);
                        if (v != "") cells.Add(new ScopeCell(l, v));
                    }
                words.Add(new Word { Row = r, Cells = cells });
            }
            return words;
        }

        private static string Text(WordRow r, string lang) => r.Texts.TryGetValue(lang, out var v) && v != null && v.Trim() != "" ? v : "";

        private static WordFile FileOf(WordImportPlan plan, string domain)
        {
            if (!plan.Files.TryGetValue(domain, out var f)) plan.Files[domain] = f = new WordFile { domain = domain };
            return f;
        }

        private static WordFile Copy(WordFile f, string domain) => new WordFile
        {
            format = f?.format ?? "words",
            version = f?.version ?? 1,
            domain = string.IsNullOrEmpty(f?.domain) ? domain : f.domain,
            words = (f?.words ?? new List<WordEntry>()).Where(e => e != null)
                .Select(e => new WordEntry { key = e.key, owner = e.owner, where = e.where, cells = Clone(e.cells), lab = Clone(e.lab) }).ToList(),
        };

        private static List<ScopeCell> Clone(IEnumerable<ScopeCell> cells) =>
            (cells ?? Enumerable.Empty<ScopeCell>()).Where(c => c != null).Select(c => new ScopeCell(c.key, c.value)).ToList();
    }

    // A word file as canonical JSON (the importer's writer): two-space indent, one word per block, fields in the record's order, so a
    // re-run that changes nothing writes the same bytes and a change is a small diff. JsonUtility reads it back (WordFile).
    public static class WordFileJson
    {
        public static string Write(WordFile f)
        {
            var s = new StringBuilder();
            s.Append("{\n  \"format\": ").Append(Q(f.format)).Append(",\n  \"version\": ").Append(f.version)
                .Append(",\n  \"domain\": ").Append(Q(f.domain)).Append(",\n  \"words\": [");
            for (int i = 0; i < f.words.Count; i++)
            {
                var w = f.words[i];
                s.Append(i == 0 ? "\n" : ",\n").Append("    {\n      \"key\": ").Append(Q(w.key))
                    .Append(",\n      \"owner\": ").Append(Q(w.owner)).Append(",\n      \"where\": ").Append(Q(w.where))
                    .Append(",\n      \"cells\": ").Append(Cells(w.cells)).Append(",\n      \"lab\": ").Append(Cells(w.lab)).Append("\n    }");
            }
            return s.Append(f.words.Count > 0 ? "\n  ]\n}\n" : "]\n}\n").ToString();
        }

        private static string Cells(List<ScopeCell> cells) =>
            "[" + string.Join(", ", (cells ?? new List<ScopeCell>()).Select(c => "{\"key\": " + Q(c.key) + ", \"value\": " + Q(c.value) + "}")) + "]";

        private static string Q(string t)
        {
            var s = new StringBuilder("\"");
            foreach (char c in t ?? "")
            {
                if (c == '"') s.Append("\\\"");
                else if (c == '\\') s.Append("\\\\");
                else if (c == '\n') s.Append("\\n");
                else if (c == '\r') s.Append("\\r");
                else if (c == '\t') s.Append("\\t");
                else if (c < 0x20) s.Append("\\u").Append(((int)c).ToString("x4"));
                else s.Append(c);
            }
            return s.Append('"').ToString();
        }
    }
}
