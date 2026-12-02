using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
    // One row of the Lab's ui_words.csv: its key, its owner (the part id before " · " in Shared Comments) and where it shows (after),
    // its text per language code
    public sealed class WordRow
    {
        public string Key = "";
        public string Owner = "";
        public string Where = "";
        public Dictionary<string, string> Texts = new Dictionary<string, string>();
    }

    // The CSV read: its languages (from the headers "English(en)", "Portuguese(pt)", in column order) and its rows in order
    public sealed class WordCsv
    {
        public List<string> Langs = new List<string>();
        public List<WordRow> Rows = new List<WordRow>();
    }

    // The Lab's ui_words.csv (tools/words_csv.js: Key, Id, Shared Comments = "<owner> · <where>", English(en), Portuguese(pt); a word with
    // an audience's own text adds a row "<key>.<audience>", its text that audience's, the row above every other audience's). Reads the
    // CSV (RFC 4180: quotes, doubled quotes, commas and line breaks inside a quoted field, CRLF) and ports words_csv.js --check's problems.
    public static class WordCsvRule
    {
        public const string OwnerSeparator = " · ";
        private static readonly Regex Snake = new Regex("^[a-z0-9_]+$");
        private static readonly Regex LangHeader = new Regex(@"\(([a-z]{2,3}(-[A-Za-z0-9]+)?)\)\s*$");

        public static WordCsv Parse(string text)
        {
            var table = Records(text ?? "");
            var csv = new WordCsv();
            if (table.Count == 0) return csv;
            var head = table[0];
            int key = head.IndexOf("Key"), comments = head.IndexOf("Shared Comments");
            if (key < 0 || comments < 0) throw new FormatException("ui_words.csv: no Key or Shared Comments column");
            var langCols = new List<(string Lang, int Col)>();
            for (int i = 0; i < head.Count; i++)
            {
                var m = LangHeader.Match(head[i]);
                if (m.Success) langCols.Add((m.Groups[1].Value, i));
            }
            csv.Langs = langCols.Select(l => l.Lang).ToList();
            foreach (var r in table.Skip(1))
            {
                if (r.Count == 1 && r[0] == "") continue;
                string c = Cell(r, comments);
                int sep = c.IndexOf(OwnerSeparator, StringComparison.Ordinal);
                var row = new WordRow
                {
                    Key = Cell(r, key),
                    Owner = sep < 0 ? c : c.Substring(0, sep),
                    Where = sep < 0 ? "" : c.Substring(sep + OwnerSeparator.Length),
                };
                foreach (var l in langCols) row.Texts[l.Lang] = Cell(r, l.Col);
                csv.Rows.Add(row);
            }
            return csv;
        }

        // An audience row's base key and audience ("tour_deal.expert" -> tour_deal, expert), or null
        public static (string Key, string Audience)? AudienceRow(string key, IEnumerable<string> audiences)
        {
            int dot = (key ?? "").LastIndexOf('.');
            if (dot <= 0) return null;
            string a = key.Substring(dot + 1);
            return audiences != null && audiences.Contains(a) ? (key.Substring(0, dot), a) : ((string, string)?)null;
        }

        // words_csv.js --check: a duplicate key, a key that is not lower snake case, an empty English text, an audience row with no row
        public static List<string> Problems(WordCsv csv, IEnumerable<string> audiences, string firstLang = "en")
        {
            var bad = new List<string>();
            var seen = new HashSet<string>();
            var auds = (audiences ?? Array.Empty<string>()).ToList();
            foreach (var r in csv.Rows)
            {
                if (!seen.Add(r.Key)) bad.Add("duplicate key " + r.Key);
                var a = AudienceRow(r.Key, auds);
                string baseKey = a?.Key ?? r.Key;
                if (!Snake.IsMatch(baseKey)) bad.Add("key not lower snake case: " + r.Key);
                if (a != null && !csv.Rows.Any(x => x.Key == baseKey)) bad.Add("audience words for a key with no row: " + r.Key);
                if (a == null && (!r.Texts.TryGetValue(firstLang, out var en) || en.Trim() == "")) bad.Add("no English text: " + r.Key);
            }
            return bad;
        }

        private static string Cell(List<string> r, int i) => i < r.Count ? r[i] : "";

        // RFC 4180 records
        private static List<List<string>> Records(string t)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var f = new StringBuilder();
            bool quoted = false, any = false;
            for (int i = 0; i < t.Length; i++)
            {
                char c = t[i];
                if (quoted)
                {
                    if (c == '"')
                    {
                        if (i + 1 < t.Length && t[i + 1] == '"') { f.Append('"'); i++; }
                        else quoted = false;
                    }
                    else f.Append(c);
                    continue;
                }
                if (c == '"') { quoted = true; any = true; }
                else if (c == ',') { row.Add(f.ToString()); f.Clear(); any = true; }
                else if (c == '\r') { }
                else if (c == '\n')
                {
                    row.Add(f.ToString());
                    f.Clear();
                    rows.Add(row);
                    row = new List<string>();
                    any = false;
                }
                else { f.Append(c); any = true; }
            }
            if (any || f.Length > 0) { row.Add(f.ToString()); rows.Add(row); }
            return rows;
        }
    }
}
