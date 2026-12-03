using NUnit.Framework;
using TileStories.DevTools;

namespace TileStories.Tests
{
    // M2a5 part 1 (temporary with the spike): the numbers a trial prints and the verdict against the pass line: first frame under 2 s,
    // sound, under 5 dropped frames over the whole 55 s clip. Each line of the pass is one case, so a wrong word on the tablet is a red here.
    [Category("Services")]
    public class MediaSpikeRuleTests
    {
        private static MediaSpikeResult Video(double first = 480, long dropped = 0, bool? sound = true, double played = 12.3, bool ended = false,
            bool stopped = false) => new MediaSpikeResult
        {
            Group = MediaSpikeRule.Lz4Group, Kind = "video", InitMs = 40, LoadMs = 130, FirstFrameMs = first, Dropped = dropped, Sound = sound,
            Width = 1920, Height = 1080, Length = 55, Fps = 25, Played = played, Frames = (long)(played * 25), Ended = ended, Stopped = stopped,
        };

        [Test]
        public void Verdict_VideoThatWaits_OrPassesSoFar_IsNotAPassYet()
        {
            Assert.AreEqual("waiting for the first frame", MediaSpikeRule.Verdict(Video(first: -1)));
            Assert.AreEqual("OK so far (12.3 of 55.0 s)", MediaSpikeRule.Verdict(Video()));
            Assert.AreEqual("stopped at 12.3 s: no fail so far, the 55 s were not played", MediaSpikeRule.Verdict(Video(stopped: true)));
        }

        [Test]
        public void Verdict_PassesOnlyOnceTheWholeClipPlayed()
        {
            Assert.AreEqual("PASS, whole clip played", MediaSpikeRule.Verdict(Video(played: 55, ended: true)));
            Assert.AreEqual("PASS, whole clip played", MediaSpikeRule.Verdict(Video(played: 54.2)), "within a second of the end counts");
            Assert.IsFalse(MediaSpikeRule.Complete(Video(played: 40)));
        }

        [Test]
        public void Verdict_EachBrokenPartOfThePassLineFailsOnItsOwn()
        {
            StringAssert.StartsWith("FAIL, first frame at 2000 ms", MediaSpikeRule.Verdict(Video(first: 2000, played: 55, ended: true)), "2 s is not under 2 s");
            Assert.AreEqual("PASS, whole clip played", MediaSpikeRule.Verdict(Video(first: 1999, played: 55, ended: true)));
            Assert.AreEqual("FAIL, no sound", MediaSpikeRule.Verdict(Video(sound: false, played: 55, ended: true)));
            Assert.AreEqual("FAIL, 5 dropped frames (limit 4)", MediaSpikeRule.Verdict(Video(dropped: 5, played: 55, ended: true)), "5 is not under 5");
            Assert.AreEqual("PASS, whole clip played", MediaSpikeRule.Verdict(Video(dropped: 4, played: 55, ended: true)));
        }

        [Test]
        public void Verdict_ALoadThatFailedOrAFailureStated_FailsFirst()
        {
            var noLoad = Video(); noLoad.LoadMs = -1;
            Assert.AreEqual("FAIL, the video did not load", MediaSpikeRule.Verdict(noLoad));
            var stated = Video(); stated.Failure = "no frame 10 s after the press";
            Assert.AreEqual("FAIL, no frame 10 s after the press", MediaSpikeRule.Verdict(stated));
        }

        [Test]
        public void Verdict_PictureAndSound_NeedBothLoadsAndASoundThatPlays()
        {
            var ok = new MediaSpikeResult { Group = MediaSpikeRule.Lz4Group, Kind = "picture+sound", LoadMs = 20, SoundLoadMs = 35, Sound = true };
            Assert.AreEqual("PASS, loaded and playing", MediaSpikeRule.Verdict(ok));
            ok.Sound = false;
            Assert.AreEqual("FAIL, no sound", MediaSpikeRule.Verdict(ok));
            ok.SoundLoadMs = -1;
            Assert.AreEqual("FAIL, the sound did not load", MediaSpikeRule.Verdict(ok));
            ok.LoadMs = -1;
            Assert.AreEqual("FAIL, the picture did not load", MediaSpikeRule.Verdict(ok));
        }

        [Test]
        public void Text_NamesTheGroupTheLoadTheFirstFrameTheDropsTheSoundAndTheSize()
        {
            string text = MediaSpikeRule.Text(Video());
            StringAssert.Contains("Video · LZ4 group", text);
            StringAssert.Contains("load 130 ms   first frame 480 ms   dropped 0", text);
            StringAssert.Contains("sound yes   1920x1080   55.0 s   25.0 fps", text);
            StringAssert.Contains("played 12.3 s   frames 307 of ~308", text);
            StringAssert.Contains("start (Addressables) 40 ms", text);
            var raw = Video(first: -1); raw.Group = MediaSpikeRule.RawGroup;
            StringAssert.Contains("Video · uncompressed group", MediaSpikeRule.Text(raw));
            StringAssert.Contains("first frame waiting", MediaSpikeRule.Text(raw));
        }

        [Test]
        public void LogLine_IsOneLineAdbLogcatReads()
        {
            string line = MediaSpikeRule.LogLine(Video(played: 55, ended: true), "end");
            StringAssert.StartsWith("MediaSpike: spike-video-lz4 video load=130ms first=480ms dropped=0 sound=yes ", line);
            StringAssert.Contains("frames=1375/1375 played=55.0s size=1920x1080 init=40ms compression=LZ4 phase=end verdict=PASS, whole clip played", line);
            Assert.IsFalse(line.Contains("\n"));

            var raw = Video(first: -1, sound: null); raw.Group = MediaSpikeRule.RawGroup;
            StringAssert.Contains("first=none dropped=0 sound=unknown", MediaSpikeRule.LogLine(raw, "start"));
            StringAssert.Contains("compression=uncompressed", MediaSpikeRule.LogLine(raw, "start"));

            var picture = new MediaSpikeResult { Group = MediaSpikeRule.Lz4Group, Kind = "picture+sound", LoadMs = 20, SoundLoadMs = 35, Sound = true };
            StringAssert.StartsWith("MediaSpike: spike-video-lz4 picture+sound load=20ms+35ms first=n/a dropped=n/a sound=yes", MediaSpikeRule.LogLine(picture, "start"));
        }

        [Test]
        public void TheSpikeGroups_HoldTheVideoInBothAndThePosterAndTheNarrationInLz4Only()
        {
            var lz4 = System.Array.FindAll(MediaSpikeRule.Entries, e => e.Group == MediaSpikeRule.Lz4Group);
            var raw = System.Array.FindAll(MediaSpikeRule.Entries, e => e.Group == MediaSpikeRule.RawGroup);
            CollectionAssert.AreEquivalent(new[] { MediaSpikeRule.VideoId, MediaSpikeRule.PosterId, MediaSpikeRule.NarrationId }, System.Array.ConvertAll(lz4, e => e.Id));
            CollectionAssert.AreEqual(new[] { MediaSpikeRule.VideoId }, System.Array.ConvertAll(raw, e => e.Id));
            Assert.AreEqual("spike-video-raw/lisbon_square_castle_55s", MediaSpikeRule.AddressOf(MediaSpikeRule.RawGroup, MediaSpikeRule.VideoId));
            Assert.AreEqual("uncompressed", MediaSpikeRule.CompressionOf(MediaSpikeRule.RawGroup));
            Assert.AreEqual("LZ4", MediaSpikeRule.CompressionOf(MediaSpikeRule.Lz4Group));
        }
    }
}
