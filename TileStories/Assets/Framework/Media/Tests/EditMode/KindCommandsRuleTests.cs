// KindCommandsRule: each kind's commands in order, ids only.
// MD-475, 230, 524: the ones that need data appear only with it, with their counts («Parts · 4», «Tour · 2»); a record with nothing gives
// each kind's minimum. U-WC2-6b: See through left for the item skeleton (a picture's row is empty here).
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class KindCommandsRuleTests
    {
        private static string Ids(MediaRecord r) => string.Join(" ", KindCommandsRule.Of(r).Select(c => c.ToString()));

        [Test]
        public void EachKind_ItsCommandsInOrder_TheMinimumWithNothing()
        {
            Assert.AreEqual("", Ids(new MediaRecord { kind = MediaRecordKinds.Picture }), "See through is the item skeleton's key (U-WC2-6b)");
            Assert.AreEqual("", Ids(new MediaRecord { kind = "" }), "an empty kind is a picture");
            Assert.AreEqual("slide_fade", Ids(new MediaRecord { kind = MediaRecordKinds.Picture, then_now = { now = "now.jpg" } }));
            Assert.AreEqual("speed back_10 play forward_10", Ids(new MediaRecord { kind = MediaRecordKinds.Video }));
            Assert.AreEqual("speed back_10 play forward_10", Ids(new MediaRecord { kind = MediaRecordKinds.Audio }), "audio without a transcript");
            Assert.AreEqual("", Ids(new MediaRecord { kind = MediaRecordKinds.Model }), "a 3D with no parts and no tour: none (drag to turn is a hint)");
            Assert.AreEqual("turn_with_phone", Ids(new MediaRecord { kind = MediaRecordKinds.Panorama }));
            Assert.AreEqual("play", Ids(new MediaRecord { kind = MediaRecordKinds.Animation }));
            Assert.IsEmpty(KindCommandsRule.Of(null));
        }

        [Test]
        public void TheCommandsThatNeedData_ComeWithIt_AndCarryTheirCounts()
        {
            Assert.AreEqual("speed back_10 play forward_10 captions", Ids(new MediaRecord { kind = MediaRecordKinds.Video, transcript = "v.vtt" }));
            Assert.AreEqual("speed back_10 play forward_10 words", Ids(new MediaRecord { kind = MediaRecordKinds.Audio, transcript = "a.vtt" }));
            var model = new MediaRecord { kind = MediaRecordKinds.Model };
            for (int i = 0; i < 4; i++) model.model.parts.Add(new MediaPart { id = "part" + i });
            model.model.points.Add(new MediaPoint { id = "p1" });
            model.model.points.Add(new MediaPoint { id = "p2" });
            Assert.AreEqual("parts·4 tour·2", Ids(model), "no tour stops but 2 points: the points are the tour");
            model.model.tour.stops.Add(new MediaTourStop { point = "p1" });
            Assert.AreEqual("parts·4 tour·1", Ids(model), "the author's stops win");
            var animation = new MediaRecord { kind = MediaRecordKinds.Animation };
            animation.animation.styles.AddRange(new[] { "calm", "bold" });
            Assert.AreEqual("play style·2", Ids(animation));
        }
    }
}
