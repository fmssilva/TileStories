using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // AnimateSetSource tests: wall uses first, then the place's, read never copied.
    //   MD-199, 328.
    //   Built in memory (no LivingRoom wall-life.json or animation record exists); the Panorama record is the real one.
    [Category("Media")]
    public class AnimateSetSourceTests
    {
        private static MediaRecord Anim(string id, string m = "", string p = "", string w = "") =>
            new() { id = id, kind = MediaRecordKinds.Animation, animation = { @base = { m = m, p = p, w = w } } };

        [Test]
        public void Set_WallUsesFirst_ThenThePlacesUsesAndItsAnimations()
        {
            var place = new POIData { id = "lamp", media = { items = new List<string> { "m_a" } } };
            place.on_wall.Add(new EffectUse { id = "on1" });
            var life = new WallLifeDocument();
            life.uses.Add(new EffectUse { id = "quake" });
            var records = new List<MediaRecord> { Anim("a1", m: "m_a"), Anim("a2", p: "lamp"), Anim("far", p: "other"), Anim("sky", w: "sky"),
                new MediaRecord { id = "pic", kind = MediaRecordKinds.Picture } };
            var set = AnimateSetSource.Set(place, records, life);
            CollectionAssert.AreEqual(new[] { "quake", "sky", "on1", "a1", "a2" }, set.Select(i => i.Id));
            CollectionAssert.AreEqual(new[] { "wall", "wall", "place", "place", "place" }, set.Select(i => i.Source));
            Assert.IsTrue(set.All(i => (i.Record == null) != (i.Use == null)), "a record XOR a use");
        }

        [Test]
        public void Set_ReadsTheSameObjects_NeverCopies_AnIdOnceOnly()
        {
            var life = new WallLifeDocument();
            var use = new EffectUse { id = "q" };
            life.uses.Add(use); life.uses.Add(new EffectUse { id = "q" });
            var set = AnimateSetSource.Set(new POIData { id = "x" }, null, life);
            Assert.AreEqual(1, set.Count);
            Assert.AreSame(use, set[0].Use);
        }

        [Test]
        public void Set_NullsGiveAnEmptySet()
        {
            Assert.IsEmpty(AnimateSetSource.Set(null, null, null));
        }

        [Test]
        public void Set_ThePanoramaRecordOnDisk_IsThePlacesAndAWall_AndTheFileIsUntouched()
        {
            string path = Path.Combine(Application.dataPath, "Apps/Panorama/Data/media/m_castelo_de_sao_jorge_9.json");
            string before = File.ReadAllText(path);
            var rec = JsonUtility.FromJson<MediaRecord>(before);
            var set = AnimateSetSource.Set(new POIData { id = "castelo_de_sao_jorge" }, new List<MediaRecord> { rec }, null);
            Assert.AreEqual(1, set.Count);
            Assert.AreEqual(AnimateGroup.Wall, AnimateGroupRule.GroupOf(set[0], _ => null), "a p: base plays on the wall");
            Assert.AreEqual(before, File.ReadAllText(path));
        }
    }
}
