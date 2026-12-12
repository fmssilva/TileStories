using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The dock's data (U-MD3a; MD-191, 194, 399): card.json > dock.height_cm lists only what the wall changes, a block's dock_cm and on_wall
    // are written only when set, and a wall with none of them opens and saves every file byte-identical
    [Category("Card")]
    public class CardDockDataTests
    {
        private string _dir;

        [SetUp]
        public void Make() => Directory.CreateDirectory(_dir = Path.Combine(Path.GetFullPath("Temp"), "__CardDock_" + Guid.NewGuid().ToString("N")));

        [TearDown]
        public void Clean()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private string CopyOfTheLivingRoom()
        {
            string copy = Path.Combine(_dir, "Copy");
            foreach (string path in Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, path.Substring(TestPaths.WallData.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(path, target);
            }
            return copy;
        }

        [Test]
        public void TheFreshData_HasNoChangeAndNoBlockValue()
        {
            var settings = new CardSettings();
            Assert.IsNotNull(settings.dock);
            Assert.IsEmpty(settings.dock.height_cm, "empty = the framework's");
            var block = new BlockInstanceData();
            Assert.AreEqual(-1f, block.dock_cm, "-1 = the family's");
            Assert.AreEqual("", block.on_wall, "empty = the family's");
        }

        [Test]
        public void TheLivingRoom_OpensAndSaves_EveryFileByteIdentical_WithTheDockFieldsInTheCode()
        {
            string copy = CopyOfTheLivingRoom();
            var before = BytesOf(copy);
            Assert.IsTrue(before.ContainsKey("card.json"), "precondition: the wall ships card.json");
            Assert.IsFalse(Encoding(before["card.json"]).Contains("dock"), "the wall's card.json says nothing of the dock");

            var load = WallDataStore.LoadAuthoring(copy, null);
            CollectionAssert.IsEmpty(load.Refused);
            var saved = WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            CollectionAssert.IsEmpty(saved.Written, "nothing changed: nothing is written");
            CollectionAssert.AreEqual(before, BytesOf(copy), "every file byte-identical");
        }

        [Test]
        public void AChangeAndABlocksOwnValues_AreWrittenAlone_AndReadBack()
        {
            string copy = CopyOfTheLivingRoom();
            var load = WallDataStore.LoadAuthoring(copy, null);
            var config = load.Config;
            config.card_settings.dock.height_cm.Add(new CardDockHeight { family = "about", cm = 5f });
            var place = config.pois.First(p => p.card != null && p.card.blocks.Count > 0);
            place.card.blocks[0].dock_cm = 4.2f;
            place.card.blocks[0].on_wall = "off";
            var saved = WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            CollectionAssert.Contains(saved.Written, "card.json");

            string card = File.ReadAllText(Path.Combine(copy, "card.json"));
            StringAssert.Contains("\"dock\"", card);
            StringAssert.Contains("\"about\"", card);
            string placeFile = File.ReadAllText(Path.Combine(copy, "places", place.id + ".json"));
            StringAssert.Contains("\"dock_cm\": 4.2", placeFile);
            StringAssert.Contains("\"on_wall\": \"off\"", placeFile);
            Assert.AreEqual(1, System.Text.RegularExpressions.Regex.Matches(placeFile, "\"dock_cm\"").Count, "only the block that set it");

            var again = WallDataStore.LoadAuthoring(copy, null).Config;
            Assert.AreEqual(1, again.card_settings.dock.height_cm.Count);
            Assert.AreEqual("about", again.card_settings.dock.height_cm[0].family);
            Assert.AreEqual(5f, again.card_settings.dock.height_cm[0].cm);
            var block = again.pois.First(p => p.id == place.id).card.blocks[0];
            Assert.AreEqual(4.2f, block.dock_cm, 1e-5f);
            Assert.AreEqual("off", block.on_wall);
            Assert.AreEqual(-1f, again.pois.First(p => p.id == place.id).card.blocks.Skip(1).FirstOrDefault()?.dock_cm ?? -1f, "the other blocks stay at -1");
        }

        private static string Encoding(string base64) => System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(base64));

        private static SortedDictionary<string, string> BytesOf(string folder)
        {
            var bytes = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (string path in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                bytes[path.Substring(folder.Length + 1).Replace('\\', '/')] = Convert.ToBase64String(File.ReadAllBytes(path));
            return bytes;
        }
    }
}
