using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using TileStories.Editor;
using TileStories.Services;

// The words importer's first real run, outside Unity (a throwaway; never copied into Unity): the committed Lab's ui_words.csv split by
// WordOwners.Lab() into one word file per domain under <out>/Framework (as Assets/Framework/<Domain>/Runtime/Words/ would be), the
// report written to <report>, and every word's cells compared with the Lab's own D.words.tx (export_lab_services.js's full JSON),
// language by language and audience by audience through WordCellRule.For.
// Usage: dotnet SplitRunner.dll <ui_words.csv> <lab words json> <out folder> <report.md>
public static class SplitRunner
{
    public static int Main(string[] a)
    {
        string csvPath = a[0], labJson = a[1], outDir = a[2], reportPath = a[3];
        var auds = new[] { "expert", "fun" };
        var plan = WordImportShell.Run(csvPath, Path.Combine(outDir, "Framework"), auds, WordOwners.Lab(), null, true, null);
        var lab = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(labJson, Encoding.UTF8));
        int compared = 0, mismatched = 0, missing = 0;
        var examples = new List<string>();
        var entries = plan.Files.Values.SelectMany(f => f.words).ToDictionary(w => w.key);
        foreach (var kv in lab)
        {
            if (!entries.TryGetValue(kv.Key, out var e)) { missing++; continue; }
            foreach (var lang in new[] { "en", "pt" })
                foreach (var aud in auds)
                {
                    string want = kv.Value.TryGetValue(lang + "|" + aud, out var x) ? x : kv.Value.TryGetValue(lang, out var y) ? y : "";
                    if (want.Trim() == "") want = "";
                    string got = WordCellRule.For(e.cells, lang, aud, kv.Key);
                    compared++;
                    if (got != want)
                    {
                        mismatched++;
                        if (examples.Count < 10) examples.Add(kv.Key + " " + lang + "|" + aud);
                    }
                }
        }
        var csv = WordCsvRule.Parse(File.ReadAllText(csvPath, Encoding.UTF8));
        var s = new StringBuilder();
        s.Append("# The words importer's first split (K2 part 3)\n\n");
        s.Append("The committed Lab's `ui_words.csv` (HEAD 80130bf, 2026-12-02: ").Append(csv.Rows.Count).Append(" rows) split by `WordOwners.Lab()` with ")
            .Append("`WordImportRule.Plan` into one word file per domain (`Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json`), no existing files. ")
            .Append("Run by `_compile_check/split_words.sh`; the files went to a scratch folder, nothing into `Assets/`.\n\n");
        s.Append("**Compared with the Lab:** ").Append(compared).Append(" reads (every key x en, pt x expert, fun, through `WordCellRule.For`) against the Lab's own `D.words.tx`: ")
            .Append(mismatched).Append(" differ").Append(examples.Count > 0 ? " (" + string.Join("; ", examples) + ")" : "").Append(", ").Append(missing).Append(" Lab keys not written.\n\n");
        s.Append(WordImportReportText.Markdown(plan.Report, csv.Langs, 200));
        File.WriteAllText(reportPath, s.ToString(), new UTF8Encoding(false));
        Console.WriteLine("domains " + plan.Files.Count + ", words " + plan.Report.Words + ", unowned " + plan.Report.Unowned.Sum(u => u.Words) + ", compared " + compared + ", mismatched " + mismatched + ", missing " + missing);
        return mismatched == 0 && missing == 0 ? 0 : 1;
    }
}
