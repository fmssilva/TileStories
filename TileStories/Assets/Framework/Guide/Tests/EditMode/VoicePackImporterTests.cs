using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The voice packs made again from the Lab's rendered lines (VoicePackImporter, VoicebenchSets) on the real voicebench output and
    // the real LivingRoom: the reader keeps voicebench's keys and word times, the wall's tours ask for exactly their lines, and an
    // import leaves the clip, its manifest and their Addressables entries where the voiced step loads them, the same on every run.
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
        public void TheWallsTours_AskForTheirLines_ByLanguage_WithTheMascotsName()
        {
            var framework = AssetDatabase.LoadAssetAtPath<CardStringTable>(FrameworkPaths.CardStrings).Entries();
            var lines = VoicePackImporter.LinesOf(TestWall.Load(), framework);
            CollectionAssert.AreEquivalent(new[] { "en", "pt" }, lines.Keys);
            Assert.AreEqual(2, lines["en"].Count, "the step's Expert and Fun lines");
            Assert.IsTrue(lines["en"].Contains(("97798edb", LabVoiceLines.Hi().text)));
            Assert.IsTrue(lines["pt"].All(l => !l.Text.Contains("{name}")));
        }

        [Test]
        public void AnImport_LeavesTheClipAndManifest_AtTheirAddresses_TheSameEveryRun()
        {
            var first = VoicePackImporter.ImportAll();
            Assert.IsEmpty(first.Missing, "every line of the wall's tours is rendered in its voice set");
            CollectionAssert.Contains(first.Imported, "azure-ryan-duarte/en/97798edb");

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
            Assert.AreEqual(3, group.entries.Count, "exactly the two lines and the manifest");
            Assert.AreEqual(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer,
                settings.BuildAddressablesWithPlayerBuild, "a device build builds the packs");

            int groups = settings.groups.Count;
            VoicePackImporter.ImportAll();
            Assert.AreEqual(groups, settings.groups.Count, "a second run makes no group");
            Assert.AreEqual(clipGuid, AssetDatabase.AssetPathToGUID(folder + "/97798edb.mp3"), "the clip keeps its pinned GUID");
        }
    }
}
