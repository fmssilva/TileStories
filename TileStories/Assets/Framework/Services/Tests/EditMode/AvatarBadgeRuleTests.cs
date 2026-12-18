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
        public void Sizes_S44M54L58_TheTargetNeverUnder44()
        {
            CollectionAssert.AreEqual(new[] { 44f, 54f, 58f }, new[] { AvatarBadgeRule.Px("s"), AvatarBadgeRule.Px("m"), AvatarBadgeRule.Px("l") });
            foreach (string s in AvatarBadgeRule.Sizes)
            {
                Assert.GreaterOrEqual(AvatarBadgeRule.Target(s), 44f, s + ": a touch target of at least 44");
                Assert.GreaterOrEqual(AvatarBadgeRule.Badge(s), AvatarBadgeRule.BadgeMin, s + ": the badge stays readable");
                Assert.Less(AvatarBadgeRule.Badge(s), AvatarBadgeRule.Px(s) / 2f, s + ": the badge stays under half the face");
            }
            Assert.AreEqual(54f, AvatarBadgeRule.Px("unknown"), "an unknown size falls back to M");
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

        // DC-190, DC-193: the empty slot «Out» -- no face, the app's ✦ in ink at 45 % a little under half the disc; the badge still says what
        // a tap does and the ring still runs the tour's time (it is the same button)
        [TestCase(AvatarState.Talk, "pause", "gcap_pause", true)]
        [TestCase(AvatarState.Pause, "play", "gcap_resume", true)]
        [TestCase(AvatarState.Cta, "play", "guide_start", false)]
        public void Out_TheStarInInkNoFace_TheBadgeWordsAndRingKept(AvatarState state, string icon, string word, bool ring)
        {
            Assert.IsFalse(AvatarBadgeRule.ShowsFace(true), "out: no face");
            Assert.IsTrue(AvatarBadgeRule.ShowsFace(false), "holding Azu: the face");
            Assert.AreEqual("sparkles", AvatarBadgeRule.OutIcon, "the app's ✦, never a mascot picture");
            Assert.AreEqual(0.45f, AvatarBadgeRule.OutInk, 1e-6f, "in ink at 45 %");
            foreach (string s in AvatarBadgeRule.Sizes)
                Assert.That(AvatarBadgeRule.OutStar(s) / AvatarBadgeRule.Px(s), Is.InRange(0.4f, 0.5f), s + ": a little under half the disc");
            Assert.AreEqual(icon, AvatarBadgeRule.Icon(state), state + ": the badge keeps what a tap does");
            Assert.AreEqual(word, AvatarBadgeRule.Word(state), state + ": the tap's words kept");
            Assert.AreEqual(ring, AvatarBadgeRule.ShowsProgress(state), state + ": the tour's time still runs");
        }

        [Test]
        public void OutInk_45PercentWhereItReads_RaisedOnlyToKeep3To1()
        {
            var ink = new UnityEngine.Color(0.08f, 0.07f, 0.05f);
            var dark = new UnityEngine.Color(0.23f, 0.21f, 0.19f);
            var light = new UnityEngine.Color(0.91f, 0.89f, 0.85f);
            var paleInk = new UnityEngine.Color(0.96f, 0.94f, 0.91f);
            Assert.AreEqual(0.45f, AvatarBadgeRule.OutInkAlpha(paleInk, dark), 1e-4f, "a dark disc: 45 % already reads");
            float a = AvatarBadgeRule.OutInkAlpha(ink, light);
            Assert.That(a, Is.InRange(0.45f, 1f), "never under 45 %");
            Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(UnityEngine.Color.Lerp(light, ink, a), light), 3f, "a light disc: at least 3:1");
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
