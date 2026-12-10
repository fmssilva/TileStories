using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // VoiceLevelRule (DC-108): a clip's RMS → the voice level 0..1, rising in ~40 ms and falling in ~160 ms.
    [Category("Services")]
    public class VoiceLevelRuleTests
    {
        private static float[] Sine(float amplitude) =>
            Enumerable.Range(0, VoiceLevelRule.Window).Select(i => amplitude * (float)Math.Sin(2 * Math.PI * 8 * i / VoiceLevelRule.Window)).ToArray();

        [Test]
        public void Silence_IsZero_AndAFullScaleTone_IsOne()
        {
            Assert.AreEqual(0f, VoiceLevelRule.Target(VoiceLevelRule.Rms(new float[VoiceLevelRule.Window])), "silence");
            Assert.AreEqual(0f, VoiceLevelRule.Target(VoiceLevelRule.Rms(null)), "no samples");
            Assert.AreEqual(0f, VoiceLevelRule.Target(VoiceLevelRule.Rms(Sine(0.01f))), "under the noise floor");
            Assert.AreEqual(Math.Sqrt(0.5), VoiceLevelRule.Rms(Sine(1f)), 1e-4, "a full-scale sine's RMS");
            Assert.AreEqual(1f, VoiceLevelRule.Target(VoiceLevelRule.Rms(Sine(1f))), 1e-6f, "full scale");
        }

        [Test]
        public void ASpokenLevel_FallsInsideTheRange_AndLouderIsHigher()
        {
            float soft = VoiceLevelRule.Target(0.04f), louder = VoiceLevelRule.Target(0.08f);
            Assert.That(soft, Is.GreaterThan(0f).And.LessThan(1f), "a soft voice");
            Assert.Greater(louder, soft, "louder reads higher");
            Assert.AreEqual(Math.Min(1f, (0.04f - VoiceLevelRule.NoiseFloor) * VoiceLevelRule.Slope * VoiceLevelRule.Gain), soft, 1e-6f, "the Lab's curve × 1.4");
        }

        [Test]
        public void TheLevel_RisesInTheAttackTime_AndFallsInTheReleaseTime()
        {
            float oneOverE = 1f - (float)Math.Exp(-1);
            Assert.AreEqual(oneOverE, VoiceLevelRule.Follow(0f, 1f, VoiceLevelRule.AttackS), 1e-5f, "up: 63 % in 40 ms");
            Assert.AreEqual(1f - oneOverE, VoiceLevelRule.Follow(1f, 0f, VoiceLevelRule.ReleaseS), 1e-5f, "down: 63 % of the way in 160 ms");
            Assert.Greater(VoiceLevelRule.Follow(0f, 1f, 0.033f), 1f - VoiceLevelRule.Follow(1f, 0f, 0.033f), "one frame: rises faster than it falls");
            Assert.AreEqual(0.3f, VoiceLevelRule.Follow(0.3f, 1f, 0f), "no time passed: unchanged");
            // - stepped frame by frame for 40 ms, the same as one step (the follow never depends on the frame rate)
            float stepped = 0f;
            for (int i = 0; i < 4; i++) stepped = VoiceLevelRule.Follow(stepped, 1f, VoiceLevelRule.AttackS / 4f);
            Assert.AreEqual(oneOverE, stepped, 1e-5f, "frame-rate free");
        }
    }
}
