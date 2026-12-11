using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // DC-108: the guide capsule's ring and face follow the clip's own loudness (GuideVoicePlayer.Level, handed by its host); the words alone
    // (no clip yet) breathe on the wave's pattern, as the panels do (GuidePanelHost)
    [Category("Guide")]
    public class GuideCapsuleLevelTests
    {
        [Test]
        public void TheCapsule_ReadsTheVoicesLevel_TheWaveOnlyWithNoClip()
        {
            var capsule = new GuideCapsule { Voice = () => 0.73f };
            Assert.AreEqual(0.73f, capsule.LevelNow(), 1e-4f, "the clip's loudness");
            capsule.Voice = () => 0f;
            float wave = capsule.LevelNow();
            Assert.That(wave, Is.InRange(0f, 1f), "no clip: the wave's pattern");
            capsule.Voice = null;
            Assert.That(capsule.LevelNow(), Is.InRange(0f, 1f), "no host: the wave");
        }
    }
}
