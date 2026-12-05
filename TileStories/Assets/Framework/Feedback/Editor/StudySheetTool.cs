// The study sheet tool: pulled session files -> one CSV
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.Editor
{
    // The study sheet, made off the device (App > 1.7 > The study sheet): every session file of a folder (tilestories-session-<id>.jsonl,
    // pulled from the tablet by Export sessions or adb) becomes one row of tilestories-study-sheet.csv in that folder (StudySheetRule:
    // the columns, the row, the CSV). A file with broken lines keeps its readable ones; a file with no event is no row. The CSV is
    // written as UTF-8 without a byte-order mark; an earlier sheet in the folder is replaced.
    public static class StudySheetTool
    {
        public const string FileName = "tilestories-study-sheet.csv";

        // What was written: the sheet's path, its rows, the files read, the lines that did not read; Line says it in words
        public readonly struct Result
        {
            public readonly string Path;
            public readonly int Rows, Files, Broken;

            public Result(string path, int rows, int files, int broken)
            {
                Path = path;
                Rows = rows;
                Files = files;
                Broken = broken;
            }

            // "12 rows from 12 session files -> <path>" ("No session file in <folder>" when none)
            public string Line => Files == 0 ? "No session file in " + System.IO.Path.GetDirectoryName(Path)
                : Rows + (Rows == 1 ? " row" : " rows") + " from " + Files + (Files == 1 ? " session file" : " session files")
                  + (Broken > 0 ? " (" + Broken + " broken lines skipped)" : "") + " -> " + Path;
        }

        // Write the sheet of every session file in the folder (none: nothing is written)
        public static Result Write(string folder, SurveyPlan plan, IReadOnlyList<Questionnaire> questionnaires)
        {
            string path = Path.Combine(folder, FileName);
            var files = Directory.Exists(folder)
                ? Directory.GetFiles(folder, SessionLineRule.FileName("*")).OrderBy(f => f, System.StringComparer.Ordinal).ToList()
                : new List<string>();
            if (files.Count == 0) return new Result(path, 0, 0, 0);
            int broken = 0;
            var rows = new List<IReadOnlyDictionary<string, string>>();
            foreach (string file in files)
            {
                var lines = SessionLineRule.Events(File.ReadAllText(file), out int bad);
                broken += bad;
                var row = StudySheetRule.Row(lines.Select(l => (IReadOnlyList<KeyValuePair<string, object>>)l).ToList());
                if (row != null) rows.Add(row);
            }
            File.WriteAllText(path, StudySheetRule.Csv(StudySheetRule.Columns(plan ?? new SurveyPlan(), questionnaires), rows), new System.Text.UTF8Encoding(false));
            return new Result(path, rows.Count, files.Count, broken);
        }
    }
}
