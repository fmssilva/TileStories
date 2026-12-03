using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Export sessions without a cable: the Editor keeps the logging export, the rule still picks only session files, and the
    // Android plugin's static contract (one read-only provider, its pattern = the rule's) holds. Java compiles only in a Gradle
    // build, so the device session checks the share itself.
    [Category("Services")]
    public class SessionExportTests
    {
        private static string PluginFile(string name) => Path.Combine(Application.dataPath, "Plugins", "Android", name);

        [Test]
        public void Selector_InTheEditor_IsTheLoggingExport()
        {
            Assert.IsInstanceOf<LogSessionExport>(SessionExports.Open());
        }

        [Test]
        public void Rule_PicksSessionFilesOnly_NewestFirst()
        {
            var day = new DateTime(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc);
            var listing = new[]
            {
                (SessionLineRule.FileName("K7M-3PQ"), day), ("crash_20261203_090000.log", day.AddHours(5)),
                (SessionLineRule.FileName("ABC-234"), day.AddHours(1)), ("slice_x.json", day.AddHours(6)), ("notes.txt", day)
            };
            CollectionAssert.AreEqual(new[] { SessionLineRule.FileName("ABC-234"), SessionLineRule.FileName("K7M-3PQ") }, SessionExportRule.Files(listing));
        }

        [Test]
        public void Manifest_HoldsOneReadOnlyProvider_OfTheAppsOwnAuthority()
        {
            string manifest = File.ReadAllText(PluginFile("AndroidManifest.xml"));
            var providers = Regex.Matches(manifest, @"<provider\b[^>]*>");
            Assert.AreEqual(1, providers.Count, "one provider in the manifest");
            string tag = providers[0].Value;
            StringAssert.Contains("android:exported=\"false\"", tag);
            StringAssert.Contains("android:grantUriPermissions=\"true\"", tag);
            StringAssert.Contains("android:authorities=\"${applicationId}.sessions\"", tag);
            StringAssert.Contains("android:name=\"pt.tilestories.sessions.SessionFileProvider\"", tag);
        }

        [Test]
        public void Provider_ServesReadOnly_AndItsPatternIsTheRules()
        {
            string java = File.ReadAllText(PluginFile("SessionFileProvider.java"));
            StringAssert.DoesNotContain("androidx", java);
            StringAssert.DoesNotContain("androidx", File.ReadAllText(PluginFile("SessionShare.java")));
            StringAssert.Contains("\"r\".equals(mode)", java);
            StringAssert.Contains("MODE_READ_ONLY", java);
            StringAssert.Contains("return \"text/plain\"", java);

            // The Java pattern as written in the source, unescaped, is the one the rule accepts and refuses by
            var m = Regex.Match(java, @"Pattern\.compile\(""(?<p>[^""]+)""\)");
            Assert.IsTrue(m.Success, "the provider compiles one name pattern");
            var pattern = new Regex("^" + m.Groups["p"].Value.Replace("\\\\", "\\") + "$");
            Assert.IsTrue(pattern.IsMatch(SessionLineRule.FileName("K7M-3PQ")));
            Assert.IsTrue(pattern.IsMatch(SessionLineRule.FileName("ABC-234")));
            foreach (string bad in new[] { "crash_20261203_090000.log", "../tilestories-session-K7M-3PQ.jsonl", "tilestories-session-K7M-3PQ.json",
                "tilestories-session-k7m-3pq.jsonl", "tilestories-session-K7M-3P0.jsonl", "tilestories-session-K7M3PQ.jsonl", "" })
                Assert.IsFalse(pattern.IsMatch(bad), bad);
            Assert.IsFalse(SessionIdRule.IsValid("K7M-3P0"), "0 is outside the alphabet the pattern copies");
            StringAssert.Contains("[" + SessionIdRule.Alphabet + "]{3}", m.Groups["p"].Value, "the pattern holds the id alphabet");
        }
    }
}
