using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The words importer, run (Tools > TileStories > Import Lab words): the Lab's ui_words.csv into one word file per domain.
    //   - a run into an empty folder writes the files; a second run changes no byte; JsonUtility reads each file back as written;
    //   - the project's own files: one per domain at its home, a key in one file only, the words Unity keeps that the Lab retired;
    //   - the owner table agrees with the CSV's own Domain column, row by row;
    //   - the list asset the app loads the files by holds exactly them (a planted missing file is reported).
    [Category("Services")]
    public class WordImportRunTests
    {
        private static readonly string[] Domains =
        {
            "Album", "AppShell", "Card", "DevTools", "Feedback", "Find", "Games", "Geo", "Guide", "Routes", "Services", "SharedPlay",
            "Stories", "Wall", "WallTime",
        };

        private string _root;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine("Temp", "WordImportRunTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        [Test]
        public void ARunIntoAnEmptyFolder_WritesEveryDomainsFile_AndASecondRunChangesNoByte()
        {
            var first = WordImportMenu.Run(WordImportMenu.CsvPath, _root, null);
            Assert.IsTrue(first.Plan.Report.Clean, "no CSV problem, no word without a domain: " + string.Join("; ", first.Plan.Report.Problems.Concat(first.Plan.Report.Unowned.Select(u => u.Owner))));
            CollectionAssert.AreEqual(Domains, first.Plan.Files.Keys.ToArray(), "one file per domain that owns words");
            Assert.AreEqual(Domains.Length, first.After.Count, "each written at <Domain>/Runtime/Words/<Domain>.words.json");
            Assert.IsTrue(first.ChangedAnyByte);
            Assert.Greater(first.Plan.Report.Words, 1700, "precondition: the Lab's words were read");

            var second = WordImportMenu.Run(WordImportMenu.CsvPath, _root, null);
            Assert.IsFalse(second.ChangedAnyByte, "the second run wrote nothing");
            CollectionAssert.IsEmpty(second.Plan.Changed);
            CollectionAssert.AreEqual(first.After, second.After, "the same hash per file");
            Assert.AreEqual(0, second.Plan.Report.Conflicts.Count);
        }

        [Test]
        public void EachFile_ReadBackByJsonUtility_AndWrittenAgain_IsTheSameBytes()
        {
            var paths = WordImportMenu.WordFilePaths(FrameworkPaths.Framework);
            Assert.AreEqual(Domains.Length + 1, paths.Count, "precondition: the project's word files (the CSV's domains + Media's own, written by its rounds)");
            foreach (string path in paths)
            {
                string text = File.ReadAllText(path, Encoding.UTF8);
                var file = WordImportMenu.ReadFile(text);
                Assert.Greater(file.words.Count, 0, path);
                Assert.AreEqual(text, WordFileJson.Write(file), path + ": the nested cells and lab lists survive JsonUtility");
            }
        }

        [Test]
        public void TheProjectsFiles_OnePerDomainAtItsHome_AKeyInOneFileOnly_AndTheWordsUnityKeeps()
        {
            var owner = new Dictionary<string, string>();
            foreach (string domain in Domains)
            {
                string path = FrameworkPaths.Framework + "/" + domain + "/" + WordImportMenu.WordsFolder + "/" + domain + WordImportMenu.WordsSuffix;
                Assert.IsTrue(File.Exists(path), path);
                var file = WordImportMenu.ReadFile(File.ReadAllText(path, Encoding.UTF8));
                Assert.AreEqual(domain, file.domain);
                foreach (var word in file.words)
                {
                    Assert.IsFalse(owner.ContainsKey(word.key), word.key + " is in " + domain + " and in " + (owner.TryGetValue(word.key, out var o) ? o : ""));
                    owner[word.key] = domain;
                }
            }
            // - the words the Lab retired that the card still reads, and WallTime's five the Lab never had
            foreach (string key in new[] { "visitor_settings", "settings_appearance", "family_about", "format_read", "kind_rich_text", "nav_more" })
                Assert.AreEqual("Card", owner.TryGetValue(key, out var d) ? d : "(none)", key);
            foreach (string key in new[] { "time_open", "time_home", "time_done", "time_chip", "time_chip_back" })
                Assert.AreEqual("WallTime", owner.TryGetValue(key, out var d) ? d : "(none)", key);
            Assert.AreEqual("Services", owner["media_unavailable"]);
            Assert.AreEqual("Guide", owner["mascot_called"]);
        }

        // The CSV's own Domain column (the Lab's module of each part), read here by its header: the owner table gives the same
        [Test]
        public void EveryRowsDomain_IsTheCsvsDomainColumn()
        {
            var rows = Csv(File.ReadAllText(WordImportMenu.CsvPath, Encoding.UTF8));
            int key = rows[0].IndexOf("Key"), comments = rows[0].IndexOf("Shared Comments"), column = rows[0].IndexOf("Domain");
            Assert.GreaterOrEqual(column, 0, "precondition: the CSV has its Domain column");
            var owners = WordOwners.Lab();
            var differ = new List<string>();
            int read = 0;
            foreach (var row in rows.Skip(1))
            {
                if (row.Count <= column || row[key] == "") continue;
                read++;
                string owner = row[comments].Split(new[] { WordCsvRule.OwnerSeparator }, 2, StringSplitOptions.None)[0];
                if (owners.DomainOf(owner) != row[column]) differ.Add(row[key] + ": " + owners.DomainOf(owner) + " / " + row[column]);
            }
            Assert.Greater(read, 2000, "precondition: every row was read");
            CollectionAssert.IsEmpty(differ, "key: the owner table's domain / the CSV's");
        }

        // The CSV's records, read here (quoted fields, doubled quotes, a line break inside quotes): the test's own reader
        private static List<List<string>> Csv(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (i == 0 && c == '\uFEFF') continue;
                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '"') quoted = true;
                else if (c == ',') { row.Add(field.ToString()); field.Clear(); }
                else if (c == '\n') { row.Add(field.ToString()); field.Clear(); rows.Add(row); row = new List<string>(); }
                else if (c != '\r') field.Append(c);
            }
            if (field.Length > 0 || row.Count > 0) { row.Add(field.ToString()); rows.Add(row); }
            return rows;
        }

        [Test]
        public void TheWordSet_ListsEveryWordFile_AndAPlantedMissingFileIsReported()
        {
            var files = WordImportMenu.WordFilePaths(FrameworkPaths.Framework);
            Assert.Greater(files.Count, 0, "precondition: word files were scanned");
            var set = WordFileSet.Load();
            Assert.IsNotNull(set, "the set loads by name: Resources/" + WordFileSet.ResourcePath);
            Assert.AreEqual(WordImportMenu.SetAssetPath, AssetDatabase.GetAssetPath(set));
            var listed = set.files.Select(f => f != null ? AssetDatabase.GetAssetPath(f) : "").ToList();
            CollectionAssert.IsEmpty(WordImportMenu.SetProblems(files, listed));
            Assert.AreEqual(files.Count, set.Read().Count, "each listed file reads as a word file");

            var planted = files.Concat(new[] { FrameworkPaths.Framework + "/Planted/Runtime/Words/Planted.words.json" }).ToList();
            CollectionAssert.AreEqual(new[] { "not in the word set: " + planted.Last() }, WordImportMenu.SetProblems(planted, listed));
            CollectionAssert.AreEqual(new[] { "the word set lists no word file: (a missing entry)" }, WordImportMenu.SetProblems(files, listed.Concat(new[] { "" }).ToList()));
        }

        [Test]
        public void TheNotice_NamesWordsAndDomains_NeverAKey()
        {
            var result = WordImportMenu.Run(WordImportMenu.CsvPath, _root, null);
            string notice = WordImportMenu.NoticeText(result);
            StringAssert.Contains(" words in 15 domains", notice);
            StringAssert.Contains("Card ", notice);
            StringAssert.DoesNotContain("fun_fact_label", notice);
            string again = WordImportMenu.NoticeText(WordImportMenu.Run(WordImportMenu.CsvPath, _root, null));
            StringAssert.Contains("nothing changed since the last import", again);
        }
    }
}
