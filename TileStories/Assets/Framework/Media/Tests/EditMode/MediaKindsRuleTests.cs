using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaKindsRule (MD-109, 110, 128, 317): then & now = a picture with a «now»; counts only the kinds present, in the kit's order;
    // the suggested ranges warn in plain words, never ids; an empty set warns nothing.
    [Category("Media")]
    public class MediaKindsRuleTests
    {
        private static MediaRecord R(string id, string kind, string now = "") =>
            new MediaRecord { id = id, kind = kind, then_now = { now = now } };

        [Test]
        public void ThenAndNow_IsAPictureWithANow_NotAKindOfItsOwn()
        {
            Assert.AreEqual(MediaKindsRule.ThenNow, MediaKindsRule.KindOf(R("m_a", MediaRecordKinds.Picture, "wall")));
            Assert.AreEqual(MediaRecordKinds.Picture, MediaKindsRule.KindOf(R("m_b", MediaRecordKinds.Picture)));
            Assert.AreEqual(MediaRecordKinds.Video, MediaKindsRule.KindOf(R("m_c", MediaRecordKinds.Video, "wall")), "only a picture becomes then & now");
            Assert.AreEqual(MediaRecordKinds.Picture, MediaKindsRule.KindOf(R("m_d", "")), "no kind = a picture");
            Assert.AreEqual("", MediaKindsRule.KindOf(null));
        }

        [Test]
        public void Counts_OnlyThePresentKinds_InTheKitsOrder_UnnamedKindsAfter()
        {
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                R("m_1", MediaRecordKinds.Picture), R("m_2", MediaRecordKinds.Video), R("m_3", MediaRecordKinds.Picture),
                R("m_4", MediaRecordKinds.Model), R("m_5", MediaRecordKinds.Picture, "wall"),
            });
            var counts = MediaKindsRule.Counts(set, MediaKitDefaults.KindsOrder);
            CollectionAssert.AreEqual(new[] { "model", "then_now", "picture", "video" }, counts.Select(c => c.Kind).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 1, 2, 1 }, counts.Select(c => c.Count).ToArray());
            var partial = MediaKindsRule.Counts(set, new[] { "video" });
            CollectionAssert.AreEqual(new[] { "video", "picture", "model", "then_now" }, partial.Select(c => c.Kind).ToArray(), "unnamed kinds follow in set order");
            Assert.IsEmpty(MediaKindsRule.Counts(MediaSet.Empty, MediaKitDefaults.KindsOrder));
        }

        [Test]
        public void Limits_WarnInPlainWords_AndAnEmptySetWarnsNothing()
        {
            Assert.IsEmpty(MediaKindsRule.Limits(MediaSet.Empty));
            var items = new List<MediaRecord> { R("m_1", MediaRecordKinds.Picture), R("m_2", MediaRecordKinds.Model), R("m_3", MediaRecordKinds.Model) };
            var warnings = MediaKindsRule.Limits(new MediaSet("poi:p", items));
            CollectionAssert.AreEqual(new[]
            {
                "Photos: 1 (a place reads best with at least 5).",
                "3D models: 2 (a place reads best with at most 1).",
            }, warnings);
            Assert.IsFalse(warnings.Any(w => w.Contains("m_")), "never an id");
            for (int i = 0; i < 4; i++) items.Add(R("m_p" + i, MediaRecordKinds.Picture));
            items.RemoveAt(2);
            Assert.IsEmpty(MediaKindsRule.Limits(new MediaSet("poi:p", items)), "5 photos and one 3D: within every range");
        }
    }
}
