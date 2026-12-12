using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // MediaPreviewRule (MD-346, 352, 452): a list tile plays seconds (video, audio, animation) or degrees of yaw (3D, 360); 0 and 0 = the
    // framework's; a picture has none.
    [Category("Media")]
    public class MediaPreviewRuleTests
    {
        private static MediaRecord Of(string kind, float from = 0, float to = 0) =>
            new MediaRecord { kind = kind, preview = new MediaPreview { from = from, to = to } };

        [Test]
        public void TimedKinds_PlaySeconds_ZeroZeroIsTheFirstThree()
        {
            foreach (string kind in new[] { MediaRecordKinds.Video, MediaRecordKinds.Audio, MediaRecordKinds.Animation })
            {
                Assert.AreEqual((0f, 3f, MediaPreviewRule.Seconds), MediaPreviewRule.Range(Of(kind)), kind);
                Assert.AreEqual((12f, 18f, MediaPreviewRule.Seconds), MediaPreviewRule.Range(Of(kind, 12, 18)), kind + " own range");
            }
        }

        [Test]
        public void TurnedKinds_PlayDegrees_ZeroZeroIsOneSlowTurn()
        {
            foreach (string kind in new[] { MediaRecordKinds.Model, MediaRecordKinds.Panorama })
            {
                Assert.AreEqual((0f, 360f, MediaPreviewRule.Degrees), MediaPreviewRule.Range(Of(kind)), kind);
                Assert.AreEqual((90f, 180f, MediaPreviewRule.Degrees), MediaPreviewRule.Range(Of(kind, 90, 180)), kind + " own sweep");
            }
        }

        [Test]
        public void APicture_AndAThenNow_AndNothing_HaveNone()
        {
            Assert.AreEqual((0f, 0f, MediaPreviewRule.None), MediaPreviewRule.Range(Of(MediaRecordKinds.Picture, 5, 9)));
            var thenNow = Of(MediaRecordKinds.Picture);
            thenNow.then_now.now = "wall";
            Assert.AreEqual(MediaPreviewRule.None, MediaPreviewRule.Range(thenNow).Unit);
            Assert.AreEqual(MediaPreviewRule.None, MediaPreviewRule.Range(null).Unit);
        }
    }
}
