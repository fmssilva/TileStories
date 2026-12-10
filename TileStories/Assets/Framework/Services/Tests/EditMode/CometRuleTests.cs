using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // CometRule (DC-151, DC-217): one comet look -- a sharp head, a tail that fades, the Playful ✦ -- for the Live edge, Azu's trail and
    // the read-along tail.
    [Category("Services")]
    public class CometRuleTests
    {
        [Test]
        public void TheLight_IsOneAtTheHead_ZeroAtTheTailsEnd_AndNeverRisesAlongTheTail()
        {
            Assert.AreEqual(1f, CometRule.AlongTail(0f), "the head");
            Assert.AreEqual(0f, CometRule.AlongTail(1f), 1e-6f, "the tail's end");
            Assert.AreEqual(0f, CometRule.AlongTail(1.2f), "past the tail: dark");
            float last = 1f;
            for (int i = 1; i <= 100; i++)
            {
                float a = CometRule.AlongTail(i / 100f);
                Assert.LessOrEqual(a, last, "monotone at " + i / 100f);
                last = a;
            }
            Assert.Greater(CometRule.AlongTail(0.1f), 0.95f, "soft-out: the light holds near the head");
            Assert.Less(CometRule.AlongTail(0.9f), 0.05f, "and is nearly gone near the end");
        }

        [Test]
        public void OnARim_TheTailRunsBehindTheHead_WithAShortSoftEdgeAhead()
        {
            float tail = CometRule.TailShare;
            Assert.AreEqual(1f, CometRule.Alpha(0f, tail), "the head");
            Assert.AreEqual(0.5f, CometRule.Alpha(tail / 2f, tail), 1e-6f, "the tail's middle: half");
            Assert.AreEqual(0f, CometRule.Alpha(tail + 0.01f, tail), "past the tail");
            Assert.AreEqual(0.5f, CometRule.Alpha(-CometRule.HeadSoft / 2f, tail), 1e-5f, "half way through the soft edge ahead");
            Assert.AreEqual(0f, CometRule.Alpha(-CometRule.HeadSoft, tail), 1e-6f, "dark ahead of the soft edge");
            Assert.AreEqual(0f, CometRule.Alpha(0.1f, 0f), "no tail: only the head's point");
        }

        [Test]
        public void TheWidth_IsTheHeadsAtTheHead_AndHalfAtTheTailsEnd()
        {
            Assert.AreEqual(3f, CometRule.WidthAt(0f, 3f));
            Assert.AreEqual(1.5f, CometRule.WidthAt(1f, 3f), 1e-6f);
            Assert.AreEqual(1.5f, CometRule.WidthAt(4f, 3f), 1e-6f, "never thinner than the tail's end");
        }

        [Test]
        public void Playful_WearsTheStarAtTheHead_ButNeverUnderReduceMotion()
        {
            Assert.IsTrue(CometRule.StarAtHead(playful: true, reduceMotion: false));
            Assert.IsFalse(CometRule.StarAtHead(playful: false, reduceMotion: false), "Premium: no star");
            Assert.IsFalse(CometRule.StarAtHead(playful: true, reduceMotion: true), "Reduce Motion: no star");
        }
    }
}
