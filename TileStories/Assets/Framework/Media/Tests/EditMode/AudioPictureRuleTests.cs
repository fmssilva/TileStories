using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // AudioPictureRule (MD-64, 102, 324, 558, 562): "" or unknown = the Effect; Image, Carousel or Video with no picture = the Effect; the
    // carousel shows its chapter's picture (clamped to the last), or splits the length evenly with no chapters; Reduce Motion holds the
    // Effect still.
    [Category("Media")]
    public class AudioPictureRuleTests
    {
        private static MediaChapter C(float at) => new MediaChapter { at = at };

        // The brief's bells: a carousel of three, chapters at 0 and 70 s
        private static MediaRecord Bells() => new MediaRecord
        {
            id = "bells", kind = MediaRecordKinds.Audio, audio_picture = MediaAudioPictures.Carousel, length = 200f,
            picture = new List<string> { "bells-1.jpg", "bells-2.jpg", "bells-3.jpg" }, chapters = new List<MediaChapter> { C(0f), C(70f) },
        };

        [Test]
        public void TheChoice_IsTheAuthors_AndAnyChoiceWithoutAPicture_IsTheEffect()
        {
            Assert.AreEqual(AudioPictureRule.Picture.Effect, AudioPictureRule.Of(new MediaRecord()), "empty = the Effect");
            Assert.AreEqual(AudioPictureRule.Picture.Effect, AudioPictureRule.Of(new MediaRecord { audio_picture = "nonsense", picture = { "a.jpg" } }));
            Assert.AreEqual(AudioPictureRule.Picture.Effect, AudioPictureRule.Of(null));
            Assert.AreEqual(AudioPictureRule.Picture.Image, AudioPictureRule.Of(new MediaRecord { audio_picture = "image", picture = { "a.jpg" } }));
            Assert.AreEqual(AudioPictureRule.Picture.Carousel, AudioPictureRule.Of(Bells()));
            Assert.AreEqual(AudioPictureRule.Picture.Video, AudioPictureRule.Of(new MediaRecord { audio_picture = "video", picture = { "silent.mp4" } }));
            foreach (string kind in new[] { "image", "carousel", "video" })
                Assert.AreEqual(AudioPictureRule.Picture.Effect, AudioPictureRule.Of(new MediaRecord { audio_picture = kind, picture = { " " } }), kind + " with no picture");
            Assert.AreEqual("", AudioPictureRule.PictureAt(new MediaRecord(), 3f), "the Effect has no picture");
        }

        [Test]
        public void TheCarousel_ShowsItsChaptersPicture_ClampedToTheLast_OrSplitsTheLengthWithNoChapters()
        {
            Assert.AreEqual("bells-2.jpg", AudioPictureRule.PictureAt(Bells(), 80f), "the brief's example");
            Assert.AreEqual("bells-1.jpg", AudioPictureRule.PictureAt(Bells(), 10f));
            var more = Bells();
            more.chapters.Add(C(120f));
            more.chapters.Add(C(150f));
            Assert.AreEqual(2, AudioPictureRule.PictureIndexAt(more, 160f), "a 4th chapter with 3 pictures: the last picture stays");
            var even = Bells();
            even.chapters.Clear();
            Assert.AreEqual(new[] { 0, 1, 2, 2 }, new[]
            {
                AudioPictureRule.PictureIndexAt(even, 10f), AudioPictureRule.PictureIndexAt(even, 70f), AudioPictureRule.PictureIndexAt(even, 150f),
                AudioPictureRule.PictureIndexAt(even, 999f),
            });
            Assert.AreEqual("a.jpg", AudioPictureRule.PictureAt(new MediaRecord { audio_picture = "image", picture = { "a.jpg", "b.jpg" } }, 99f), "an Image is the first");
        }

        [Test]
        public void TheEffect_MovesUnlessReduceMotion()
        {
            Assert.IsTrue(AudioPictureRule.EffectMoves(false));
            Assert.IsFalse(AudioPictureRule.EffectMoves(true));
        }
    }
}
