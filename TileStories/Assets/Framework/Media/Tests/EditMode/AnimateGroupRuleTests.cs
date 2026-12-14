using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // AnimateGroupRule tests: which group each animation plays in, the counts, Any time (MD-265, 328).
    //   A use, a w: and a p: base = Wall; an m: base = Picture or Model by its record; fewer than two groups = none; Any time above 6.
    [Category("Media")]
    public class AnimateGroupRuleTests
    {
        private static readonly Dictionary<string, MediaRecord> Records = new()
        {
            ["m_pic"] = new MediaRecord { id = "m_pic", kind = MediaRecordKinds.Picture },
            ["m_3d"] = new MediaRecord { id = "m_3d", kind = MediaRecordKinds.Model },
        };
        private static MediaRecord Lookup(string id) => Records.TryGetValue(id, out var r) ? r : null;

        private static AnimateItem Rec(string id, string m = "", string p = "", string w = "") => new()
        {
            Id = id, Record = new MediaRecord { id = id, kind = MediaRecordKinds.Animation, animation = { @base = { m = m, p = p, w = w } } },
        };
        private static AnimateItem UseItem(string id) => new() { Id = id, Use = new EffectUse { id = id } };

        [Test]
        public void GroupOf_AUseAWallPartAndAPlace_AreTheWall()
        {
            Assert.AreEqual(AnimateGroup.Wall, AnimateGroupRule.GroupOf(UseItem("u"), Lookup));
            Assert.AreEqual(AnimateGroup.Wall, AnimateGroupRule.GroupOf(Rec("a", w: "sky"), Lookup));
            Assert.AreEqual(AnimateGroup.Wall, AnimateGroupRule.GroupOf(Rec("b", p: "lamp"), Lookup), "a place's animation plays on its tiles (MD-622)");
        }

        [Test]
        public void GroupOf_AMediaBase_IsAPictureOrAModelByItsRecord()
        {
            Assert.AreEqual(AnimateGroup.Picture, AnimateGroupRule.GroupOf(Rec("a", m: "m_pic"), Lookup));
            Assert.AreEqual(AnimateGroup.Model, AnimateGroupRule.GroupOf(Rec("b", m: "m_3d"), Lookup));
            Assert.AreEqual(AnimateGroup.Picture, AnimateGroupRule.GroupOf(Rec("c", m: "m_gone"), Lookup), "an unknown record reads as a picture");
        }

        [Test]
        public void Groups_LivingRoomExample_WallOnePictureTwoModelOne_AnyTimeFalse()
        {
            var set = new List<AnimateItem> { UseItem("quake"), Rec("a", m: "m_pic"), Rec("b", m: "m_pic"), Rec("c", m: "m_3d") };
            var g = AnimateGroupRule.Groups(set, Lookup);
            CollectionAssert.AreEqual(new[] { (AnimateGroup.Wall, 1), (AnimateGroup.Picture, 2), (AnimateGroup.Model, 1) }, g);
            Assert.IsFalse(AnimateGroupRule.AnyTime(set));
        }

        [Test]
        public void Groups_OneGroupOnly_IsEmpty_NoSegmentedControl()
        {
            var set = new List<AnimateItem> { Rec("a", m: "m_pic"), Rec("b", m: "m_pic") };
            Assert.IsEmpty(AnimateGroupRule.Groups(set, Lookup));
            Assert.IsEmpty(AnimateGroupRule.Groups(null, Lookup));
        }

        [Test]
        public void AnyTime_OnlyAboveSix()
        {
            var six = Enumerable.Range(0, 6).Select(i => UseItem("u" + i)).ToList();
            Assert.IsFalse(AnimateGroupRule.AnyTime(six));
            six.Add(UseItem("u7"));
            Assert.IsTrue(AnimateGroupRule.AnyTime(six));
        }
    }
}
