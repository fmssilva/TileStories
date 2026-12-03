using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    // Tools > TileStories > Import Lab words: the Lab's ui_words.csv split into each domain's word file (WordImportShell.Run over
    // WordImportRule), run at each block's start. Re-runnable: a run with nothing new writes no byte.
    //   - Reads proj_guides/_4.2_TileStories_Lab/lab_src/ui_words.csv; writes Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json
    //     (only the files the plan changed), then one AssetDatabase.Refresh, then the list asset the app loads them by (WordFileSet).
    //   - The audiences of a word with an audience's own text: a fresh ProfilesDefinition's.
    //   - The report: TileStories/TestEvidence/Words/import_report.md (the table per domain, each file's hash before and after) and a
    //     notice naming words and domains.
    // Editor only: never at Play, never in a build.
    public static class WordImportMenu
    {
        public const string MenuPath = "Tools/TileStories/Import Lab words";
        public const string CsvPath = "../proj_guides/_4.2_TileStories_Lab/lab_src/ui_words.csv";
        public const string ReportPath = "TestEvidence/Words/import_report.md";
        public const string WordsFolder = "Runtime/Words";
        public const string WordsSuffix = ".words.json";
        public const string SetAssetPath = FrameworkPaths.FrameworkResources + "/Words/Words.asset";

        // What one run did: the plan, each file's hash before and after (project-relative path -> sha256; "" = no file)
        public sealed class Result
        {
            public WordImportPlan Plan;
            public SortedDictionary<string, string> Before = new SortedDictionary<string, string>(StringComparer.Ordinal);
            public SortedDictionary<string, string> After = new SortedDictionary<string, string>(StringComparer.Ordinal);
            public bool SetChanged;

            public bool ChangedAnyByte => SetChanged || After.Any(kv => !Before.TryGetValue(kv.Key, out var was) || was != kv.Value);
        }

        [MenuItem(MenuPath)]
        private static void Menu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorNotice.Queue("Import Lab words", "Leave Play Mode first: the word files are not imported while the app runs.");
                return;
            }
            var result = Run(CsvPath, FrameworkPaths.Framework, ReportPath);
            EditorNotice.Queue("Import Lab words", NoticeText(result));
        }

        // The framework's audiences a word may hold its own text for (a fresh profiles record's)
        public static List<string> Audiences() => new ProfilesDefinition().audiences.Select(a => a.id).ToList();

        // JsonUtility as the importer's reader (the file WordFileJson.Write wrote)
        public static WordFile ReadFile(string json) => JsonUtility.FromJson<WordFile>(json);

        // One run over a framework root (a test hands its own folder and no report): the files, the refresh, the list asset
        public static Result Run(string csvPath, string frameworkRoot, string reportPath)
        {
            var result = new Result();
            foreach (string path in WordFilePaths(frameworkRoot)) result.Before[path] = Hash(path);
            result.Plan = WordImportShell.Run(csvPath, frameworkRoot, Audiences(), WordOwners.Lab(), ReadFile, write: true);
            foreach (string path in WordFilePaths(frameworkRoot)) result.After[path] = Hash(path);
            bool inProject = frameworkRoot.Replace('\\', '/').StartsWith("Assets/", StringComparison.Ordinal);
            if (inProject)
            {
                AssetDatabase.Refresh();
                result.SetChanged = RebuildSet(frameworkRoot);
            }
            if (reportPath != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
                File.WriteAllText(reportPath, ReportText(result), new UTF8Encoding(false));
            }
            return result;
        }

        // Every domain's word file under a framework root, project-relative, in ordinal order
        public static List<string> WordFilePaths(string frameworkRoot)
        {
            var paths = new List<string>();
            if (!Directory.Exists(frameworkRoot)) return paths;
            foreach (string domain in Directory.GetDirectories(frameworkRoot))
            {
                string folder = Path.Combine(domain, WordsFolder);
                if (!Directory.Exists(folder)) continue;
                paths.AddRange(Directory.GetFiles(folder, "*" + WordsSuffix).Select(p => p.Replace('\\', '/')));
            }
            paths.Sort(StringComparer.Ordinal);
            return paths;
        }

        // The list asset holds exactly the word files, in order (created on the first run). True when it was written
        public static bool RebuildSet(string frameworkRoot)
        {
            var files = WordFilePaths(frameworkRoot).Select(AssetDatabase.LoadAssetAtPath<TextAsset>).Where(t => t != null).ToList();
            var set = AssetDatabase.LoadAssetAtPath<WordFileSet>(SetAssetPath);
            if (set != null && set.files.SequenceEqual(files)) return false;
            if (set == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SetAssetPath));
                set = ScriptableObject.CreateInstance<WordFileSet>();
                set.files = files;
                AssetDatabase.CreateAsset(set, SetAssetPath);
            }
            else
            {
                set.files = files;
                EditorUtility.SetDirty(set);
            }
            AssetDatabase.SaveAssetIfDirty(set);
            return true;
        }

        // The word files the list asset should hold and does not, and the entries it holds that are no word file
        public static List<string> SetProblems(IReadOnlyList<string> wordFiles, IReadOnlyList<string> listed)
        {
            var problems = new List<string>();
            foreach (string path in wordFiles)
                if (!listed.Contains(path)) problems.Add("not in the word set: " + path);
            foreach (string path in listed)
                if (!wordFiles.Contains(path)) problems.Add("the word set lists no word file: " + (path == "" ? "(a missing entry)" : path));
            return problems;
        }

        public static string NoticeText(Result result)
        {
            var report = result.Plan.Report;
            int words = report.Domains.Sum(d => d.Words), added = report.Domains.Sum(d => d.Added), updated = report.Domains.Sum(d => d.Updated);
            var s = new StringBuilder();
            s.Append(words).Append(" words in ").Append(report.Domains.Count).Append(" domains");
            s.Append(result.ChangedAnyByte ? ": " + added + " new, " + updated + " changed, " + report.Moved.Count + " moved." : ": nothing changed since the last import.");
            s.Append("\n\n").Append(string.Join(", ", report.Domains.Select(d => d.Domain + " " + d.Words))).Append('.');
            if (report.Orphans.Count > 0) s.Append("\n\n").Append(report.Orphans.Count).Append(" words the Lab no longer has were kept.");
            if (report.Conflicts.Count > 0) s.Append("\n\n").Append(report.Conflicts.Count).Append(" words changed both here and in the Lab: yours were kept.");
            if (report.Unowned.Count > 0) s.Append("\n\n").Append(report.Unowned.Sum(u => u.Words)).Append(" words belong to no domain yet and were not written.");
            if (report.Problems.Count > 0) s.Append("\n\n").Append(report.Problems.Count).Append(" rows of the Lab's list have a problem.");
            s.Append("\n\nThe full report: ").Append(ReportPath);
            return s.ToString();
        }

        private static string ReportText(Result result)
        {
            var s = new StringBuilder("# Import Lab words\n\n");
            var langs = result.Plan.Report.Domains.SelectMany(d => d.Empty.Keys).Distinct().ToList();
            s.Append(WordImportReportText.Markdown(result.Plan.Report, langs));
            s.Append("\n| File | Before (sha256) | After (sha256) | Changed |\n|---|---|---|---|\n");
            foreach (var kv in result.After)
            {
                string was = result.Before.TryGetValue(kv.Key, out var b) ? b : "";
                s.Append("| ").Append(kv.Key).Append(" | ").Append(was == "" ? "(new)" : was.Substring(0, 16)).Append(" | ").Append(kv.Value.Substring(0, 16))
                    .Append(" | ").Append(was == kv.Value ? "no" : "yes").Append(" |\n");
            }
            s.Append("\n- The word set (").Append(SetAssetPath).Append("): ").Append(result.SetChanged ? "rewritten" : "unchanged").Append('\n');
            return s.ToString();
        }

        private static string Hash(string path)
        {
            if (!File.Exists(path)) return "";
            using (var sha = SHA256.Create())
                return string.Concat(sha.ComputeHash(File.ReadAllBytes(path)).Select(b => b.ToString("x2")));
        }
    }
}
