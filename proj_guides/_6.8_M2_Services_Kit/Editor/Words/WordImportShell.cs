using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TileStories.Services;

namespace TileStories.Editor
{
    // The words importer's file shell (THIN, for the M2a builder to finish): reads the Lab's ui_words.csv and every existing word file,
    // asks WordImportRule for the plan, writes only the files it changed and the report. The M2a builder adds:
    //   - the menu item (Tools > TileStories > Import Lab words), run at each block's start; never at Play, never in a build;
    //   - readFile = JsonUtility.FromJson<WordFile> (outside Unity the kit's check passes its own), then AssetDatabase.Refresh once;
    //   - the report as a notice that names things (words, domains), and its file beside the CSV.
    // Paths: Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json (_6.0 §3).
    public static class WordImportShell
    {
        public static string FileOf(string frameworkRoot, string domain) =>
            Path.Combine(frameworkRoot, domain, "Runtime", "Words", domain + ".words.json");

        public static WordImportPlan Run(string csvPath, string frameworkRoot, IReadOnlyList<string> audiences, WordOwnerMap owners,
            Func<string, WordFile> readFile, bool write, string reportPath = null)
        {
            var csv = WordCsvRule.Parse(File.ReadAllText(csvPath, Encoding.UTF8));
            var existing = new Dictionary<string, WordFile>();
            if (Directory.Exists(frameworkRoot) && readFile != null)
                foreach (var dir in Directory.GetDirectories(frameworkRoot))
                {
                    string domain = Path.GetFileName(dir), path = FileOf(frameworkRoot, domain);
                    if (File.Exists(path)) existing[domain] = readFile(File.ReadAllText(path, Encoding.UTF8));
                }
            var plan = WordImportRule.Plan(csv, audiences, owners, existing);
            if (write)
                foreach (var d in plan.Changed)
                {
                    string path = FileOf(frameworkRoot, d);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, WordFileJson.Write(plan.Files[d]), new UTF8Encoding(false));
                }
            if (reportPath != null) File.WriteAllText(reportPath, WordImportReportText.Markdown(plan.Report, csv.Langs), new UTF8Encoding(false));
            return plan;
        }
    }

    // The report in plain words: counts per domain, the moves, the orphans, the rows no domain owns, the conflicts, the CSV's problems
    public static class WordImportReportText
    {
        public static string Markdown(WordImportReport r, IReadOnlyList<string> langs, int listMax = 40)
        {
            var s = new StringBuilder();
            s.Append("| Domain | Words | Cells | Audience words | Added | Updated | Moved in | Moved out | Orphans |");
            foreach (var l in langs) s.Append(" No ").Append(l).Append(" |");
            s.Append("\n|---|---|---|---|---|---|---|---|---|").Append(string.Concat(langs.Select(_ => "---|"))).Append('\n');
            foreach (var d in r.Domains)
            {
                s.Append("| ").Append(d.Domain).Append(" | ").Append(d.Words).Append(" | ").Append(d.Cells).Append(" | ").Append(d.AudienceWords)
                    .Append(" | ").Append(d.Added).Append(" | ").Append(d.Updated).Append(" | ").Append(d.MovedIn).Append(" | ").Append(d.MovedOut)
                    .Append(" | ").Append(d.Orphans).Append(" |");
                foreach (var l in langs) s.Append(' ').Append(d.Empty.TryGetValue(l, out var n) ? n : 0).Append(" |");
                s.Append('\n');
            }
            s.Append("| **All** | **").Append(r.Domains.Sum(d => d.Words)).Append("** | ").Append(r.Domains.Sum(d => d.Cells)).Append(" | ")
                .Append(r.Domains.Sum(d => d.AudienceWords)).Append(" | ").Append(r.Domains.Sum(d => d.Added)).Append(" | ").Append(r.Domains.Sum(d => d.Updated))
                .Append(" | ").Append(r.Domains.Sum(d => d.MovedIn)).Append(" | ").Append(r.Domains.Sum(d => d.MovedOut)).Append(" | ")
                .Append(r.Domains.Sum(d => d.Orphans)).Append(" |");
            foreach (var l in langs) s.Append(' ').Append(r.Domains.Sum(d => d.Empty.TryGetValue(l, out var n) ? n : 0)).Append(" |");
            s.Append("\n\n");
            s.Append("- CSV rows: ").Append(r.Rows).Append("; words written: ").Append(r.Words).Append('\n');
            Line(s, "Rows no domain owns (owner: words)", r.Unowned.Select(u => u.Owner + ": " + u.Words), listMax);
            Line(s, "Moved (key: from -> to)", r.Moved.Select(m => m.Key + ": " + m.From + " -> " + m.To), listMax);
            Line(s, "Orphans (domain: key), kept", r.Orphans.Select(o => o.Domain + ": " + o.Key), listMax);
            Line(s, "Conflicts (kept the author's)", r.Conflicts.Select(c => c.Domain + " " + c.Key + " " + c.Cell), listMax);
            Line(s, "CSV problems", r.Problems, listMax);
            return s.ToString();
        }

        private static void Line(StringBuilder s, string title, IEnumerable<string> items, int max)
        {
            var l = items.ToList();
            s.Append("- ").Append(title).Append(": ").Append(l.Count == 0 ? "none" : l.Count + " (" + string.Join("; ", l.Take(max)) + (l.Count > max ? "; ..." : "") + ")").Append('\n');
        }
    }
}
