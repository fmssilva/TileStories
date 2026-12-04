using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Tests
{
    // The dev panel's tablet-session sections on the real LivingRoomScene, each pressed for real.
    // The dev panel's tablet-session sections (T4) on the REAL LivingRoomScene, each opened and its first action pressed for real: the
    // tracking log starts and the drift walk logs a tap, a frame-time run closes the panel and logs its FrameRun line, the contrast
    // capture reads the screen back twice and logs the top row and the bar. The tablet's numbers come from the device; here each section
    // opens, answers its press and writes its lines (adb logcat -s TileStories reads the same lines).
    [Category("Services")]
    public class DevPanelSectionsSceneTests : SearchSceneFixture
    {
        private FrameTimeReadout _readout;
        private readonly List<string> _lines = new List<string>();

        private void Collect(string message, string stack, LogType type)
        {
            if (message.StartsWith("TileStories: Tracking:") || message.StartsWith("TileStories: FrameRun:") || message.StartsWith("TileStories: Contrast:"))
                _lines.Add(message);
        }

        [UnitySetUp]
        public IEnumerator ListenToTheLog()
        {
            _lines.Clear();
            Application.logMessageReceived += Collect;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RemoveThePanel()
        {
            Application.logMessageReceived -= Collect;
            if (_readout != null)
            {
                _readout.Settings.TrackingSpike.StopLog();
                _readout.Settings.FrameRun.Stop();
                Object.Destroy(_readout.gameObject);
            }
            _readout = null;
            yield return null;
        }

        private DevSettingsPanel Panel => _readout.Settings;

        private IEnumerator OpenThePanel()
        {
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            yield return null;
            yield return null;
        }

        // Scroll the control into the panel's view (a control over the camera needs none), then tap its middle as a finger does
        private IEnumerator Tap(Button button, bool inPanel = true)
        {
            if (inPanel) Panel.Q<ScrollView>("dev-settings-scroll").ScrollTo(button);
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        // Frames pass until the condition holds (seconds of real time at most: the sections tick on frames and the panel's scheduler)
        private static IEnumerator Until(System.Func<bool> condition, float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!condition() && Time.realtimeSinceStartup < end) yield return null;
            yield return null;
        }

        private List<string> LinesWith(string part) => _lines.FindAll(l => l.Contains(part));

        [UnityTest]
        public IEnumerator TrackingSpike_StartLogWritesTheSource_AndTheDriftWalkLogsATap_ThenDoneBringsThePanelBack()
        {
            yield return OpenThePanel();
            var t = Panel.TrackingSpike;
            Assert.AreEqual("Not logging.", t.Readout.text);
            yield return Tap(t.LogButton);
            Assert.IsTrue(t.Logging);
            StringAssert.Contains("MockLocalizationProvider", t.Source, "the scene's wall tracker is heard");
            Assert.AreEqual(1, LinesWith("Tracking: log started source=").Count);
            Assert.AreEqual(1, LinesWith(" state=").Count, "the state now, once");
            Assert.AreEqual("Stop log", t.LogButton.text);

            yield return Tap(t.DriftButton);
            Assert.AreEqual(DisplayStyle.None, Panel.resolvedStyle.display, "the walk closes the panel: the crosshair needs the camera");
            Assert.AreEqual(DisplayStyle.Flex, t.DriftLayer.resolvedStyle.display);
            Assert.AreEqual(Panel.parent, t.DriftLayer.parent, "over the wall: on the dev document's root");
            yield return Tap(t.LeftButton, false);
            var taps = LinesWith("Tracking: drift tap=Left");
            Assert.AreEqual(1, taps.Count);
            StringAssert.Contains(" surface=virtual-wall ", taps[0], "the Editor has no AR plane: the virtual wall's plane");
            StringAssert.DoesNotContain(" nearest=none ", taps[0], "a marker of the wall is the nearest");
            Assert.AreEqual(1, t.Log.Taps.Count);

            yield return Tap(t.DoneButton, false);
            Assert.AreEqual(DisplayStyle.None, t.DriftLayer.resolvedStyle.display);
            Assert.AreEqual(DisplayStyle.Flex, Panel.resolvedStyle.display, "Done brings the panel back with the walk's line");
            StringAssert.Contains("drift tap=Left", t.Readout.text);
        }

        [UnityTest]
        public IEnumerator FrameTime_WallAtRest_ClosesThePanel_ShowsThePlate_AndLogsOneFrameRunLine()
        {
            yield return OpenThePanel();
            var f = Panel.FrameRun;
            f.RunSeconds = 0.5f;
            f.SettleSeconds = 0.1f;
            yield return Tap(f.WallButton);
            Assert.IsTrue(f.Running);
            Assert.AreEqual(DisplayStyle.None, Panel.resolvedStyle.display, "a run measures the wall, not the panel");
            Assert.AreEqual(DisplayStyle.Flex, f.Plate.resolvedStyle.display, "the live numbers over the camera");
            yield return Until(() => !f.Running, 5f);
            Assert.IsFalse(f.Running);
            var runs = LinesWith("FrameRun: ");
            Assert.AreEqual(1, runs.Count);
            StringAssert.IsMatch(@"^TileStories: FrameRun: scene=wall secs=0\.\d frames=\d+ p50=\d+\.\d p95=\d+\.\d max=\d+\.\d cpu=\S+ gpu=\S+ mem=\S+MB$", runs[0]);
            Assert.Greater(f.Last.Frames, 0, "frames were sampled");
            StringAssert.StartsWith("wall  done", f.PlateText.text);
            StringAssert.Contains("scene=wall", f.Readout.text);
        }

        [UnityTest]
        public IEnumerator Contrast_Capture_MeasuresTheTopRowAndTheBarLetterByLetter_AndLogsASummary()
        {
            yield return OpenThePanel();
            var c = Panel.ContrastCapture;
            c.SaveFrames = false;
            yield return Tap(c.CaptureButton);
            yield return Until(() => !c.Capturing, 15f);
            Assert.IsFalse(c.Capturing, "both read-backs came back");
            Assert.AreEqual(1, LinesWith("Contrast: summary light=room ").Count);
            var top = c.Results.FindAll(r => r.Kind == "top" && !r.Covered);
            var bar = c.Results.FindAll(r => r.Kind == "bar" && !r.Covered);
            Assert.Greater(top.Count, 0, "the top row's words were measured");
            Assert.Greater(bar.Count, 0, "the bar's words were measured");
            foreach (var r in top) Assert.Greater(r.Letters, 0, r.Name + ": its letters were found between the two frames");
            Assert.AreEqual(c.Results.Count, LinesWith("Contrast: light=room ").Count, "one line per text");
            Assert.AreEqual(Visibility.Visible, Panel.parent.resolvedStyle.visibility, "the dev panel is back after the frames");
        }
    }
}
