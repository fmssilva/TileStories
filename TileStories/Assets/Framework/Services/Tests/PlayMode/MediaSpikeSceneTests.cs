using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.Video;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Tests
{
    // M2a5 part 1 (temporary with the spike): the dev panel's Media spike section on the REAL LivingRoomScene, each of its four buttons
    // pressed for real against a fake device (a ManualVideoOutput whose time a test moves, a source over LivingRoom's own files that
    // counts its handles like Addressables does). The tablet's numbers come from the device build; here the read-out fills, the one log line
    // is written, the full-screen layer opens and closes, and Stop gives every handle back.
    [Category("Services")]
    public class MediaSpikeSceneTests : SearchSceneFixture
    {
        private const string Root = "LivingRoom/CardMedia";

        private FrameTimeReadout _readout;
        private FakeSpikeDevice _device;
        // The MediaSpike lines the section wrote to the log during the test
        private readonly List<string> _lines = new List<string>();

        private void Collect(string message, string stack, LogType type)
        {
            if (message.StartsWith("TileStories: MediaSpike: ")) _lines.Add(message);
        }

        [UnitySetUp]
        public IEnumerator ListenToTheLog()
        {
            _lines.Clear();
            _counted = 0;
            Application.logMessageReceived += Collect;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RemoveThePanel()
        {
            Application.logMessageReceived -= Collect;
            if (_readout != null) Object.Destroy(_readout.gameObject);
            _readout = null;
            _device = null;
            yield return null;
        }

        private IEnumerator OpenThePanel()
        {
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            _readout.Settings.MediaSpike.DeviceFactory = () => _device = new FakeSpikeDevice();
            yield return null;
            yield return null;
        }

        private MediaSpikeSection Spike => _readout.Settings.MediaSpike;

        // Scroll the control into the panel's view (a control of the full-screen layer needs none), then tap its middle as a finger does
        private IEnumerator Tap(Button button, bool inPanel = true)
        {
            if (inPanel) _readout.Settings.Q<ScrollView>("dev-settings-scroll").ScrollTo(button);
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        // The test's log holds exactly one line that matches, and it is the next one not yet counted
        private int _counted;

        private void ExpectLine(string pattern)
        {
            Assert.Less(_counted, _lines.Count, "a MediaSpike line was expected: " + pattern);
            StringAssert.IsMatch("^TileStories: MediaSpike: " + pattern, _lines[_counted++]);
        }

        // Frames pass until the condition holds (3 s of real time at most: the section ticks on the panel's scheduler, not on a frame count)
        private static IEnumerator Until(System.Func<bool> condition)
        {
            float end = Time.realtimeSinceStartup + 3f;
            while (!condition() && Time.realtimeSinceStartup < end) yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator VideoLz4_PlaysFullScreenAndFillsTheReadout_ThenStopGivesTheHandleBack()
        {
            yield return OpenThePanel();
            Assert.IsTrue(Spike.Q<Label>("media-spike-readout").text.StartsWith("Nothing played yet"));
            yield return Tap(Spike.VideoLz4Button);

            Assert.IsTrue(Spike.Running);
            Assert.AreEqual(DisplayStyle.Flex, Spike.Overlay.resolvedStyle.display, "the full-screen layer is up");
            Assert.AreEqual(Spike.Overlay.parent, _readout.Settings.parent, "over the wall and the panel: on the panel's own root");
            Assert.AreEqual(1, _device.OpenHandles, "the video's one handle");
            Assert.IsNotNull(Spike.Surface.resolvedStyle.backgroundImage.renderTexture, "the video's texture is on the surface");
            StringAssert.Contains("Video · LZ4 group", Spike.Readout.text);
            StringAssert.Contains("first frame waiting", Spike.Readout.text);
            StringAssert.Contains("handles open: 1", Spike.Readout.text);
            Assert.AreEqual(Spike.Readout.text, Spike.OverlayReadout.text, "the same words under the video");

            // - the player's first frame arrives (the manual device: when its time first moves)
            Assert.AreEqual(0, _lines.Count, "no line before the first frame");
            _device.Output.Advance(0.5f);
            yield return Until(() => Spike.Result.FirstFrameMs >= 0);
            ExpectLine(@"spike-video-lz4 video load=\d+ms first=\d+ms dropped=0 sound=yes .* phase=start ");
            Assert.GreaterOrEqual(Spike.Result.FirstFrameMs, 0);
            StringAssert.Contains("sound yes", Spike.Readout.text);
            StringAssert.Contains("OK so far", Spike.Readout.text);
            StringAssert.DoesNotContain("first frame waiting", Spike.Readout.text);

            yield return Tap(Spike.OverlayStopButton, false);
            ExpectLine(@"spike-video-lz4 video load=\d+ms first=\d+ms dropped=0 sound=yes .* phase=stop ");
            Assert.AreEqual(0, _device.OpenHandles, "Stop gave every handle back");
            Assert.IsTrue(_device.Disposed);
            Assert.IsFalse(Spike.Running);
            Assert.AreEqual(DisplayStyle.None, Spike.Overlay.resolvedStyle.display, "the layer closed");
            StringAssert.Contains("handles open: 0", Spike.Readout.text);
            StringAssert.Contains("stopped at", Spike.Readout.text);
        }

        [UnityTest]
        public IEnumerator VideoRaw_ShowsTheUncompressedGroup_AndAClipThatRanToItsEndPassesAndReleases()
        {
            yield return OpenThePanel();
            yield return Tap(Spike.VideoRawButton);
            StringAssert.Contains("Video · uncompressed group", Spike.Readout.text);
            Assert.AreEqual("spike-video-raw", Spike.Result.Group);

            _device.Output.Advance(0.2f);
            yield return Until(() => Spike.Result.FirstFrameMs >= 0);
            ExpectLine(@"spike-video-raw video load=\d+ms first=\d+ms dropped=0 sound=yes .* phase=start ");
            // - the clip plays to its end: the numbers stay up, the clip is given back, the layer waits for Stop
            _device.Dropped = 1;
            _device.Output.Advance(500f);
            yield return Until(() => Spike.Result.Ended);
            Assert.IsTrue(Spike.Result.Ended);
            Assert.AreEqual(0, _device.OpenHandles, "the clip is given back when it ends");
            Assert.AreEqual(DisplayStyle.Flex, Spike.Overlay.resolvedStyle.display, "the numbers stay up to be read");
            ExpectLine(@"spike-video-raw video load=\d+ms first=\d+ms dropped=1 sound=yes .*compression=uncompressed phase=end verdict=PASS, whole clip played");
            StringAssert.Contains("PASS, whole clip played", Spike.Readout.text, "1 dropped is under 5");
        }

        [UnityTest]
        public IEnumerator PictureAndSound_ShowsThePosterPlaysTheNarrationWithBothLoadTimes()
        {
            yield return OpenThePanel();
            yield return Tap(Spike.PictureSoundButton);
            ExpectLine(@"spike-video-lz4 picture\+sound load=\d+ms\+\d+ms first=n/a dropped=n/a sound=yes init=\d+ms compression=LZ4 phase=start ");

            Assert.AreEqual(2, _device.OpenHandles, "the poster and the narration");
            Assert.IsTrue(_device.SoundPlaying, "the narration plays");
            Assert.IsNotNull(Spike.Surface.resolvedStyle.backgroundImage.texture, "the poster is on the surface");
            StringAssert.Contains("Picture + sound · LZ4 group", Spike.Readout.text);
            StringAssert.Contains("picture load", Spike.Readout.text);
            StringAssert.Contains("sound load", Spike.Readout.text);
            StringAssert.Contains("PASS, loaded and playing", Spike.Readout.text);

            yield return Tap(Spike.OverlayStopButton, false);
            ExpectLine(@"spike-video-lz4 picture\+sound .* phase=stop ");
            Assert.AreEqual(0, _device.OpenHandles);
            Assert.IsFalse(_device.SoundPlaying, "Stop silences the narration");
        }

        [UnityTest]
        public IEnumerator Stop_WithNothingPlaying_DoesNothing_AndWritesNoLine()
        {
            yield return OpenThePanel();
            yield return Tap(Spike.StopButton);
            Assert.IsFalse(Spike.Running);
            Assert.IsNull(_device, "no device was made");
            StringAssert.StartsWith("Nothing played yet", Spike.Readout.text);
            Assert.AreEqual(0, _lines.Count);
        }

        // A device that decodes nothing: the manual video output, LivingRoom's own files behind addresses, a counted handle per address
        private sealed class FakeSpikeDevice : IMediaSpikeDevice
        {
            private readonly CountingSource _source = new CountingSource();

            public ManualVideoOutput Output { get; } = new ManualVideoOutput();
            public long Dropped { get; set; }
            public bool Disposed { get; private set; }
            public bool SoundPlaying { get; private set; }

            public IMediaSource Source => _source;
            public IVideoOutput Video => Output;
            public int OpenHandles => _source.Open;
            public double InitMs => 12;
            public long FramesDropped => Dropped;
            public long FramesReady => Output.HasFrame ? (long)(Output.Time * 25f) : 0;
            public float FrameRate => 25f;
            public bool VideoHasSound => true;

            public void PlaySound(AudioClip clip) => SoundPlaying = clip != null;
            public void StopSound() => SoundPlaying = false;

            public void Dispose()
            {
                Disposed = true;
                Output.Release();
            }
        }

        private sealed class CountingSource : IMediaSource
        {
            private readonly ResourcesMediaSource _files = new ResourcesMediaSource(Root);
            private readonly Dictionary<string, int> _held = new Dictionary<string, int>();

            public int Open => _held.Count;

            public T Load<T>(string address) where T : Object
            {
                var asset = _files.Load<T>(PathOf(address));
                if (asset != null) _held[address] = (_held.TryGetValue(address, out int n) ? n : 0) + 1;
                return asset;
            }

            public void Release(string address)
            {
                if (!_held.TryGetValue(address, out int n)) return;
                if (n <= 1) _held.Remove(address); else _held[address] = n - 1;
                _files.Release(PathOf(address));
            }

            // <group>/<id> -> the file's place under the wall's card media folder
            private static string PathOf(string address)
            {
                string id = address.Substring(address.LastIndexOf('/') + 1);
                return id == MediaSpikeRule.NarrationId ? "audio/" + id : "video/" + id;
            }
        }
    }
}
