using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // CommonSlotsRule (MD-476, 254, 524): four fixed places Animate · Compose · On the wall · Full; what is missing leaves its place
    // empty (On the wall and Full never move); Animate on a picture or 3D only with an animation over it (its count); On the wall only
    // with world.verb; a 360 has no Compose and Steps in.
    [Category("Media")]
    public class CommonSlotsRuleTests
    {
        private static string Slots(MediaRecord r, int over = 0) => string.Join(" ", CommonSlotsRule.Of(r, over).Select(s => s.ToString()));

        private static MediaRecord Animation(string over) => new MediaRecord { id = "a_" + over, kind = MediaRecordKinds.Animation, animation = { @base = { m = over } } };

        [Test]
        public void TheBriefsExamples_FourPlaces_EmptyOnesStay()
        {
            var painting = new MediaRecord { id = "m_painting_1", kind = MediaRecordKinds.Picture, world = { verb = MediaWorldVerbs.Fit } };
            var records = new List<MediaRecord> { painting, Animation("m_painting_1"), Animation("m:m_painting_1"), Animation("m_other") };
            int over = CommonSlotsRule.AnimationsOver(records, painting);
            Assert.AreEqual(2, over, "base.m with or without m:");
            Assert.AreEqual("animate·2 compose on_the_wall full", Slots(painting, over));
            Assert.AreEqual("_ compose _ full", Slots(new MediaRecord { id = "m_tiles_video", kind = MediaRecordKinds.Video }), "no world: On the wall's place stays empty");
            Assert.AreEqual("_ _ _ step_in", Slots(new MediaRecord { kind = MediaRecordKinds.Panorama }));
            Assert.AreEqual("_ _ on_the_wall step_in", Slots(new MediaRecord { kind = MediaRecordKinds.Panorama, world = { verb = MediaWorldVerbs.Float } }));
            Assert.AreEqual("animate compose _ full", Slots(new MediaRecord { kind = MediaRecordKinds.Animation }));
        }

        [Test]
        public void Animate_OnlyOnAPictureOr3DWithAnimationsOverIt_NeverOnThenNowVideoOrAudio()
        {
            Assert.AreEqual("_ compose _ full", Slots(new MediaRecord { kind = MediaRecordKinds.Picture }), "a picture with none");
            Assert.AreEqual("animate·1 compose _ full", Slots(new MediaRecord { kind = MediaRecordKinds.Model }, 1));
            Assert.AreEqual("_ compose _ full", Slots(new MediaRecord { kind = MediaRecordKinds.Picture, then_now = { now = "n.jpg" } }, 3));
            Assert.AreEqual("_ compose _ full", Slots(new MediaRecord { kind = MediaRecordKinds.Audio }, 2));
            Assert.AreEqual(CommonSlotsRule.Places, CommonSlotsRule.Of(null, 0).Length, "nothing: four empty places");
            Assert.IsTrue(CommonSlotsRule.Of(null, 0).All(s => s.IsEmpty));
            Assert.AreEqual(0, CommonSlotsRule.AnimationsOver(null, new MediaRecord()), "a record with no id has none");
        }
    }
}
