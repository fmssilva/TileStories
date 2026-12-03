using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    // Tools > TileStories > Import this wall's words from a CSV: a wall's own words into its words/card.json.
    // The words that name the place (Start's eyebrow and line, Hello's line...) are the wall's, not the framework's: the Lab keeps
    // them in wall_words.csv (the columns of ui_words.csv; an audience's own text is a "<key>.<audience>" row).
    //   - Reads the CSV, merges it into the wall's own wording (card_settings.strings) with the words importer's rule
    //     (WordImportRule: a cell the author changed is kept and reported; a word the CSV no longer has is kept), and saves
    //     through the wall's store (WallDataStore): a run with nothing new writes no byte.
    //   - The audiences of an audience row: the wall's own (app/profiles.json).
    // Editor only: never at Play, never in a build.
    public static class WallWordImportMenu
    {
        public const string MenuPath = "Tools/TileStories/Import this wall's words from a CSV";
        public const string CsvPath = "../proj_guides/_4.2_TileStories_Lab/lab_src/wall_words.csv";
        // The one file of the merge's plan (the wall's own wording)
        private const string Layer = "wall";

        // What one run did
        public sealed class Result
        {
            public WordImportReport Report = new WordImportReport();
            public List<string> Written = new List<string>();
            public string Refusal;
        }

        [MenuItem(MenuPath)]
        private static void Menu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorNotice.Queue("Import this wall's words", "Leave Play Mode first: a wall's words are not imported while the app runs.");
                return;
            }
            var result = Run(CsvPath, EditorPaths.DefaultWallData);
            AssetDatabase.Refresh();
            EditorNotice.Queue("Import this wall's words", NoticeText(result));
        }

        // One run over a wall's data folder: load, merge the CSV into the wall's own wording, save
        public static Result Run(string csvPath, string dataFolder)
        {
            var result = new Result();
            var load = WallDataStore.LoadAuthoring(dataFolder, null);
            if (load.Refused.Count > 0 || load.Config == null)
            {
                result.Refusal = load.Refused.Count > 0 ? string.Join(" ", load.Refused) : "The wall's data was not read: " + dataFolder;
                return result;
            }
            var csv = WordCsvRule.Parse(File.ReadAllText(csvPath, Encoding.UTF8));
            // - a wall's CSV has no owner part: its comment is the word's "where"
            foreach (var row in csv.Rows)
            {
                if (row.Where == "") row.Where = row.Owner;
                row.Owner = "";
            }
            var settings = load.Config.card_settings;
            var existing = new Dictionary<string, WordFile> { [Layer] = new WordFile { words = settings.strings ?? new List<WordEntry>() } };
            var audiences = load.Documents.Record(AppShellRegistrations.Profiles).audiences.Select(a => a.id).ToList();
            var plan = WordImportRule.Plan(csv, audiences, new WordOwnerMap().Prefix("", Layer), existing);
            result.Report = plan.Report;
            if (!plan.Changed.Contains(Layer)) return result;
            settings.strings = plan.Files[Layer].words;
            var saved = WallDataStore.Save(dataFolder, load.Documents, load.SavedTexts, out _);
            result.Refusal = saved.Refusal;
            result.Written.AddRange(saved.Written);
            return result;
        }

        public static string NoticeText(Result result)
        {
            if (result.Refusal != null) return result.Refusal;
            var counts = result.Report.Domains.FirstOrDefault();
            var s = new StringBuilder();
            s.Append(result.Report.Words).Append(" words read");
            s.Append(result.Written.Count == 0 ? ": nothing changed since the last import." : ": " + (counts?.Added ?? 0) + " new, " + (counts?.Updated ?? 0) + " changed.");
            if (result.Report.Conflicts.Count > 0) s.Append("\n\n").Append(result.Report.Conflicts.Count).Append(" words changed both here and in the CSV: yours were kept.");
            if (result.Report.Problems.Count > 0) s.Append("\n\n").Append(result.Report.Problems.Count).Append(" rows of the CSV have a problem.");
            return s.ToString();
        }
    }
}
