using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // A place's media set as data (U-MD1a; MD-302, 313): places/<id>.json > media {items, blocks} round-trips; a place without it reads an
    // empty set (the implicit one) and its file is not changed by a load and a save; {"media":null} reads as an empty set.
    [Category("Media")]
    public class PlaceMediaSetDataTests
    {
        private string _dir;

        [SetUp]
        public void Make() => Directory.CreateDirectory(_dir = Path.Combine(Path.GetFullPath("Temp"), "__PlaceMedia_" + Guid.NewGuid().ToString("N")));

        [TearDown]
        public void Clean()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [Test]
        public void APlaceWithMedia_ReadsItsSet_AndItsFileKeepsOnlyWhatIsSet()
        {
            var place = JsonUtility.FromJson<POIData>("{\"id\":\"paco\",\"media\":{\"items\":[\"m_paco_2\",\"m_paco_7\",\"m_paco_9\"],\"blocks\":\"best_of\"}}");
            CollectionAssert.AreEqual(new[] { "m_paco_2", "m_paco_7", "m_paco_9" }, place.media.items);
            Assert.AreEqual("best_of", place.media.blocks);
            Assert.AreEqual(JsonUtility.ToJson(place), JsonUtility.ToJson(JsonUtility.FromJson<POIData>(JsonUtility.ToJson(place))));

            var withSet = CanonicalJsonWriter.DropDefaults("places/paco.json", (JsonObject)JsonTree.Parse(JsonUtility.ToJson(place)));
            Assert.IsNotNull(withSet.Get("media"), "a set the author made is written");
            var without = CanonicalJsonWriter.DropDefaults("places/paco.json", (JsonObject)JsonTree.Parse(JsonUtility.ToJson(JsonUtility.FromJson<POIData>("{\"id\":\"paco\"}"))));
            Assert.IsNull(without.Get("media"), "no set (the implicit one): nothing is written, MD-302");
        }

        [Test]
        public void APlaceWithoutMedia_ReadsAnEmptySet()
        {
            var place = JsonUtility.FromJson<POIData>("{\"id\":\"x\"}");
            Assert.IsNotNull(place.media);
            Assert.IsEmpty(place.media.items);
            Assert.AreEqual("", place.media.blocks);
        }

        [Test]
        public void ANullMedia_OrNullItems_ReadAsAnEmptySet_NeverNull()
        {
            var nulled = JsonUtility.FromJson<POIData>("{\"id\":\"x\",\"media\":null}");
            Assert.IsNotNull(nulled.media, "the guard in OnAfterDeserialize");
            Assert.IsNotNull(nulled.media.items);
            var items = JsonUtility.FromJson<POIData>("{\"id\":\"x\",\"media\":{\"items\":null}}");
            Assert.IsNotNull(items.media.items);
        }

        // JsonUtility never hands back a null set, so the guard is tested where a null can come from: code that nulls the fields
        [Test]
        public void TheGuard_RestoresANullSet_AndANullItemsList()
        {
            var nulled = new POIData { id = "x", media = null };
            ((ISerializationCallbackReceiver)nulled).OnAfterDeserialize();
            Assert.IsNotNull(nulled.media);
            Assert.IsNotNull(nulled.media.items);
            var noItems = new POIData { id = "x", media = new PlaceMediaSet { items = null } };
            ((ISerializationCallbackReceiver)noItems).OnAfterDeserialize();
            Assert.IsNotNull(noItems.media.items, "a null items list is an empty one");
        }

        [Test]
        public void TheLivingRoom_OpensAndSaves_EveryFileByteIdentical_ThePlacesIncluded()
        {
            string copy = Path.Combine(_dir, "Copy");
            foreach (string path in Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, path.Substring(TestPaths.WallData.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(path, target);
            }
            var before = BytesOf(copy);
            Assert.IsTrue(before.Keys.Any(k => k.StartsWith("places/", StringComparison.Ordinal)), "precondition: the copy holds the wall's places");
            Assert.IsFalse(before.ContainsKey("app/media.json") || before.ContainsKey("media-kit.json"), "the wall ships neither Media file");

            var load = WallDataStore.LoadAuthoring(copy, null);
            CollectionAssert.IsEmpty(load.Refused);
            var saved = WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            CollectionAssert.IsEmpty(saved.Written, "nothing changed: nothing is written");
            CollectionAssert.AreEqual(before, BytesOf(copy), "every file byte-identical: no media on a place, no app/media.json, no media-kit.json");
            foreach (var poi in load.Config.pois) Assert.IsNotNull(poi.media, "each place reads an empty set");
        }

        private static SortedDictionary<string, string> BytesOf(string folder)
        {
            var bytes = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (string path in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                bytes[path.Substring(folder.Length + 1).Replace('\\', '/')] = Convert.ToBase64String(File.ReadAllBytes(path));
            return bytes;
        }
    }
}
