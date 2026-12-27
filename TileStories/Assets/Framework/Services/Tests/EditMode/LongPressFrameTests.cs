using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // A hold never fires in the frame it fell due: a slow frame's release, even in that same frame, keeps it a tap (U-HEALTH).
    [Category("Services")]
    [Category("Core")]
    public class LongPressFrameTests
    {
        [Test]
        public void AReleaseInTheSameFrame_KeepsItATap()
        {
            int dueFrame = -1;
            Assert.IsFalse(LongPress.DueOnLaterFrame(true, ref dueFrame, 10), "the first due tick only marks the frame");
            Assert.IsFalse(LongPress.DueOnLaterFrame(true, ref dueFrame, 10), "a second tick of the same frame does not fire");
            Assert.IsFalse(LongPress.DueOnLaterFrame(false, ref dueFrame, 10), "the release in that frame clears it");
            Assert.AreEqual(-1, dueFrame, "nothing kept for the next frame");
            Assert.IsFalse(LongPress.DueOnLaterFrame(false, ref dueFrame, 11), "next frame: no hold");
        }

        [Test]
        public void StillHeldOnALaterFrame_IsAHold()
        {
            int dueFrame = -1;
            Assert.IsFalse(LongPress.DueOnLaterFrame(true, ref dueFrame, 10));
            Assert.IsTrue(LongPress.DueOnLaterFrame(true, ref dueFrame, 11), "held into the next frame: the hold");
        }
    }
}
