using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.AppShell;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The voice packs made again from the Lab's rendered lines (VoicePackImporter, VoicebenchSets) on the real voicebench output and
    // the real LivingRoom: the reader keeps voicebench's keys and word times, the wall asks for every registered line (AppSpokenLines),
    // a line no set rendered is reported by its source, and an import leaves the clips, their manifest and exactly their Addressables
    // entries where the voice loads them, the same on every run.
    [Category("Guide")]
    public class VoicePackImporterTests
    {
        private static string VoiceSetsText => File.ReadAllText(Path.Combine(EditorPaths.VoicebenchOut, "voicesets.js"), Encoding.UTF8);

        [Test]
        public void TheReader_KeepsVoicebenchsKeys_TextAndWordTimes_Flattened()
        {
            var sets = VoicebenchSets.Parse(VoiceSetsText);
            var ryan = sets.Single(s => s.Id == LabVoiceLines.Set);
            Assert.AreEqual("azure", ryan.Provider);
            Assert.AreEqual("en-GB-RyanNeural", ryan.Voices["en"]);
            var hi = ryan.Files["97798edb"];
            Assert.AreEqual(("en", "97798edb.mp3"), (hi.Lang, hi.Src));
            Assert.AreEqual(LabVoiceLines.Hi().text, hi.Entry.text);
            CollectionAssert.AreEqual(LabVoiceLines.Hi().words, hi.Entry.words, "22 words: 44 times, start and end of each, in order");
            Assert.AreEqual(VoiceLineKey.Key("en", hi.Entry.text), hi.Entry.key, "every key is the text hash of its line");
            Assert.Throws<System.FormatException>(() => VoicebenchSets.Parse("var x = 1;"));
        }

        [Test]
        public void TheWallsLines_AreEverySourcesInEachLanguage_WithTheMascotsName()
        {
            var wall = TestWall.Load();
            var lines = VoicePackImporter.LinesOf(wall, WordKeyChecks.Framework);
            CollectionAssert.AreEquivalent(new[] { "en", "pt" }, lines.Keys);
            CollectionAssert.AreEqual(new[] { "guide.tours", "guide.recaps", "guide.intros", "appshell.hello" }, AppSpokenLines.Build().Sources,
                "Guide's sources, then AppShell's");
            foreach (var lang in lines)
                CollectionAssert.AreEquivalent(new[] { "guide.tours", "guide.recaps", "guide.intros", "appshell.hello" }, lang.Value.Select(l => l.Source).Distinct(),
                    lang.Key + ": every source says lines in it");
            var tour = lines["en"].Where(l => l.Source == "guide.tours").ToList();
            Assert.AreEqual(2, tour.Count, "the reference step's Expert and Fun lines");
            Assert.IsTrue(tour.Any(l => l.Key == "97798edb" && l.Text == LabVoiceLines.Hi().text));
            // - the app's spoken words in each wall language: the wall's own line over the framework's
            var words = WordKeyChecks.Framework.WithWall(wall.card_settings.strings);
            foreach (string lang in new[] { "en", "pt" })
                foreach (string key in TileStories.AppShell.HelloVoice.Keys)
                {
                    string text = words.Get(key, lang, "");
                    Assert.IsTrue(lines[lang].Any(l => l.Source == "appshell.hello" && l.Key == VoiceLineKey.Key(lang, text)), lang + " " + key + ": " + text);
                }
            Assert.IsTrue(lines["en"].Any(l => l.Source == "guide.recaps" && l.Text == words.Get("sv_changed", "en", "")), "the changed tour's line");
            var intros = lines["en"].Where(l => l.Source == "guide.intros").ToList();
            Assert.IsTrue(intros.Any(l => l.Text == "Some facts to keep in mind as we go."), "a set's line with no name");
            Assert.IsTrue(intros.Any(l => l.Text.Contains("St George's Castle")), "a named line, the lamp's name filled (its tour is from its card)");
            Assert.IsFalse(intros.Any(l => l.Where.Contains("(" + ReferenceCard.Golden + ")")), "a place with a written tour says no intro lines");
            Assert.IsTrue(lines.Values.SelectMany(l => l).All(l => !l.Text.Contains("{name}") && !l.Text.Contains("{point}")), "every slot filled");
            Assert.AreEqual(lines.Values.Sum(l => l.Count), lines.Values.SelectMany(l => l).Select(l => l.Lang + l.Key).Distinct().Count(), "each line once");
        }

        [Test]
        public void AnImport_LeavesTheClipAndManifest_AtTheirAddresses_TheSameEveryRun()
        {
            var first = VoicePackImporter.ImportAll();
            CollectionAssert.Contains(first.Imported, "azure-ryan-duarte/en/97798edb");
            Assert.IsFalse(first.Missing.Any(m => m.StartsWith("guide.tours:") || m.StartsWith("appshell.hello:")), "every tour and welcome line is rendered");
            Assert.IsTrue(first.Missing.Any(m => m.StartsWith("guide.intros:")), "a line no set rendered (a LivingRoom place's intro) is reported by its source");
            StringAssert.Contains("guide.intros ", first.ToString(), "the log line counts the missing by source");

            string folder = EditorPaths.DefaultWallFolder + "/" + VoicePackImporter.ContentVoiceFolder + "/azure-ryan-duarte/en";
            var manifest = JsonUtility.FromJson<VoiceSetManifest>(File.ReadAllText(folder + "/" + VoicePackImporter.ManifestFile));
            Assert.AreEqual(("azure-ryan-duarte", "en", "en-GB-RyanNeural"), (manifest.id, manifest.lang, manifest.voice));
            var hi = manifest.lines.Single(l => l.key == "97798edb");
            CollectionAssert.AreEqual(LabVoiceLines.Hi().words, hi.words);

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var group = settings.FindGroup(VoicePackImporter.GroupOf("azure-ryan-duarte", "en"));
            Assert.IsNotNull(group);
            string clipGuid = AssetDatabase.AssetPathToGUID(folder + "/97798edb.mp3");
            Assert.AreEqual("azure-ryan-duarte/en/97798edb", group.entries.Single(e => e.guid == clipGuid).address);
            Assert.AreEqual(VoiceLineKey.ManifestAddressOf("azure-ryan-duarte", "en"),
                group.entries.Single(e => e.guid == AssetDatabase.AssetPathToGUID(folder + "/manifest.json")).address);
            int en = first.Imported.Count(i => i.StartsWith("azure-ryan-duarte/en/"));
            Assert.GreaterOrEqual(en, 4, "the tour's two lines and Azu's welcome's two at least");
            Assert.AreEqual(en + 1, group.entries.Count, "exactly the lines imported and the manifest");
            Assert.AreEqual(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer,
                settings.BuildAddressablesWithPlayerBuild, "a device build builds the packs");

            int groups = settings.groups.Count;
            VoicePackImporter.ImportAll();
            Assert.AreEqual(groups, settings.groups.Count, "a second run makes no group");
            Assert.AreEqual(clipGuid, AssetDatabase.AssetPathToGUID(folder + "/97798edb.mp3"), "the clip keeps its pinned GUID");
        }
    }
}
