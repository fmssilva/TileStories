using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The checks every list of word keys must pass, written ONCE for the card's keys (CardStrings.Keys) and for an app's: each key
    // is a word of the table, with English and Portuguese text that is valid visitor text and a note on where it shows; and the code
    // reads no key its Keys list lacks. Public: an app's test assembly reaches them, so an app's keys get the same guard.
    public static class WordKeyChecks
    {
        // The framework's word files alone (no wall's wording), as the app composes them
        public static WordTable Framework => AppWordsHost.Framework;

        // Every key is a word of the table: en + pt text (valid visitor text) for each audience, and a where note
        public static void AssertEveryKeyIsAWord(WordTable table, IReadOnlyCollection<string> keys, string owner)
        {
            Assert.IsNotNull(table, owner + ": the word table");
            Assert.IsNotEmpty(keys, owner + ": keys to check (not vacuous)");
            foreach (string key in keys)
            {
                Assert.IsTrue(table.Has(key), owner + ": a word file holds '" + key + "'");
                foreach (string lang in new[] { "en", "pt" })
                    foreach (string audience in new[] { "expert", "fun" })
                    {
                        string text = table.Get(key, lang, audience);
                        Assert.AreNotEqual("", text, owner + ": " + key + " has " + lang + " text for " + audience);
                        VisitorTextChecks.AssertValid(text, owner + ": " + key + " [" + lang + "]");
                    }
                Assert.IsFalse(string.IsNullOrWhiteSpace(table.Entry(key).Where), owner + ": " + key + " says where it shows (the Editor's (i))");
            }
        }

        // Every key the code under `folder` reads through `accessPrefix` (for example "CardStrings.Keys.") is a constant of `keysType` and
        // is listed in `allKeys`: a view that reads a key missing from the list would never be guarded by the check above
        public static void AssertEveryKeyReadInSourceIsListed(string folder, string accessPrefix, Type keysType, IReadOnlyCollection<string> allKeys, string owner) =>
            AssertEveryKeyReadInSourceIsListed(new[] { folder }, accessPrefix, keysType, allKeys, owner);

        // The same over several folders (the framework's runtime spans one or more folders per domain): the reads of all of them together
        public static void AssertEveryKeyReadInSourceIsListed(IEnumerable<string> folders, string accessPrefix, Type keysType, IReadOnlyCollection<string> allKeys, string owner)
        {
            var used = new HashSet<string>();
            foreach (string folder in folders)
                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
                    foreach (Match m in Regex.Matches(File.ReadAllText(file), Regex.Escape(accessPrefix) + @"(\w+)"))
                        if (m.Groups[1].Value != "All") used.Add(m.Groups[1].Value);
            Assert.IsNotEmpty(used, owner + ": the scan found the code's reads (not vacuous)");
            var constants = keysType.GetFields().Where(f => f.IsLiteral).ToDictionary(f => f.Name, f => (string)f.GetRawConstantValue());
            foreach (string name in used)
            {
                Assert.IsTrue(constants.ContainsKey(name), owner + ": " + name + " is a key constant");
                CollectionAssert.Contains(allKeys, constants[name], owner + ": " + name + " is listed in Keys.All");
            }
        }
    }
}
