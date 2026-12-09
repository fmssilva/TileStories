// The avatar button's rule: what its badge shows for each state, its sizes and touch target, how the voice moves the ring and face.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-64, DC-76, DC-83: the badge = what a tap does (play to start or resume, pause while talking, stop while listening or thinking);
    // S 44 . M 52 . L 64 with a target never under 44; the voice widens the ring 3 -> 6 pt and grows the face by at most 6 %; still
    // under Reduce motion and when not talking.
    [Category("Services")]
    public class AvatarBadgeRuleTests
    {
        [TestCase(AvatarState.Cta, "play", "guide_start")]
        [TestCase(AvatarState.Talk, "pause", "gcap_pause")]
        [TestCase(AvatarState.Pause, "play", "gcap_resume")]
        [TestCase(AvatarState.Listen, "stop", "guide_ask_stop")]
        [TestCase(AvatarState.Think, "stop", "guide_ask_stop")]
        public void Badge_ShowsWhatATapDoes(AvatarState state, string icon, string word)
        {
            Assert.AreEqual(icon, AvatarBadgeRule.Icon(state), state + ": the badge's icon");
            Assert.AreEqual(word, AvatarBadgeRule.Word(state), state + ": the tap's words");
        }

        [Test]
        public void Sizes_S44M52L64_TheTargetNeverUnder44()
        {
            CollectionAssert.AreEqual(new[] { 44f, 52f, 64f }, new[] { AvatarBadgeRule.Px("s"), AvatarBadgeRule.Px("m"), AvatarBadgeRule.Px("l") });
            foreach (string s in AvatarBadgeRule.Sizes)
            {
                Assert.GreaterOrEqual(AvatarBadgeRule.Target(s), 44f, s + ": a touch target of at least 44");
                Assert.GreaterOrEqual(AvatarBadgeRule.Badge(s), AvatarBadgeRule.BadgeMin, s + ": the badge stays readable");
                Assert.Less(AvatarBadgeRule.Badge(s), AvatarBadgeRule.Px(s) / 2f, s + ": the badge stays under half the face");
            }
            Assert.AreEqual(52f, AvatarBadgeRule.Px("unknown"), "an unknown size falls back to M");
        }

        [Test]
        public void Voice_RingThreeToSix_FaceAtMostSixPercent_OnlyWhileTalking()
        {
            Assert.AreEqual(3f, AvatarBadgeRule.RingWidth(0f), 1e-4f, "the ring at rest");
            Assert.AreEqual(6f, AvatarBadgeRule.RingWidth(1f), 1e-4f, "the ring at full voice");
            Assert.AreEqual(6f, AvatarBadgeRule.RingWidth(3f), 1e-4f, "never wider than at full voice");
            Assert.AreEqual(1.06f, AvatarBadgeRule.FaceScale(1f), 1e-4f, "the face grows by 6 % at most");
            Assert.AreEqual(0.7f, AvatarBadgeRule.Voice(AvatarState.Talk, 0.7f, false), 1e-4f, "talking: the voice's level");
            Assert.AreEqual(0f, AvatarBadgeRule.Voice(AvatarState.Talk, 0.7f, true), "Reduce motion: still");
            Assert.AreEqual(0f, AvatarBadgeRule.Voice(AvatarState.Pause, 0.7f, false), "paused: still");
            Assert.AreEqual(0f, AvatarBadgeRule.Voice(AvatarState.Cta, 0.7f, false), "waiting: still");
        }

        [Test]
        public void Progress_OnlyWithATour_AccentBadgeOnlyListening()
        {
            Assert.IsTrue(AvatarBadgeRule.ShowsProgress(AvatarState.Talk) && AvatarBadgeRule.ShowsProgress(AvatarState.Pause), "the tour's time while it runs");
            Assert.IsFalse(AvatarBadgeRule.ShowsProgress(AvatarState.Cta) || AvatarBadgeRule.ShowsProgress(AvatarState.Listen), "no tour, no time");
            Assert.IsTrue(AvatarBadgeRule.BadgeOnAccent(AvatarState.Listen), "listening: the badge on the accent");
            Assert.IsFalse(AvatarBadgeRule.BadgeOnAccent(AvatarState.Talk), "otherwise the plain badge");
        }
    }
}
