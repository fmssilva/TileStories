using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Parallax: a share of the scroll, inside the frame's room, still when reduced.
    // The picture moves by its preset's share (0.18, soft 0.10), never past its frame's room, at rest under every form but Play and for a row not laid out.
    [Category("Services")]
    public class ParallaxRuleTests
    {
        [Test]
        public void ThePicture_MovesByItsPresetsShare()
        {
            var lib = EffectLibraryDefaults.Shared;
            Assert.AreEqual(0.18, lib.FindMotion("parallax").Factor, 1e-12);
            Assert.AreEqual(0.10, lib.FindMotion("parallax_soft").Factor, 1e-12);
            Assert.AreEqual(18, ParallaxRule.Offset(100, 0.18, 60), 1e-9, "100 px of scroll: 18 px");
            Assert.AreEqual(-10, ParallaxRule.Offset(-100, 0.10, 60), 1e-9, "the other way: the other way");
            Assert.AreEqual(0, ParallaxRule.Offset(0, 0.18, 60), 1e-12, "no scroll: at rest");
        }

        [Test]
        public void NeverPastItsFramesRoom()
        {
            Assert.AreEqual(30, ParallaxRule.Offset(1000, 0.18, 30), 1e-9);
            Assert.AreEqual(-30, ParallaxRule.Offset(-1000, 0.18, 30), 1e-9);
            Assert.AreEqual(0, ParallaxRule.Offset(1000, 0.18, -5), 1e-9, "no room: it stays");
        }

        [Test]
        public void AtRest_UnderEveryOtherForm_AndForARowNotLaidOut()
        {
            foreach (var form in new[] { MotionForm.Fade, MotionForm.Cut, MotionForm.Still, MotionForm.Hold, MotionForm.Off })
                Assert.AreEqual(0, ParallaxRule.Offset(100, 0.18, 60, form), 1e-12, form.ToString());
            Assert.AreEqual(0, ParallaxRule.Offset(double.NaN, 0.18, 60), 1e-12, "NaN: not laid out");
        }
    }
}
