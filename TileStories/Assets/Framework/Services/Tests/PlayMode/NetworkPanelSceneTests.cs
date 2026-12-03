using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Tests
{
    // The dev panel's Network and Logs sections on the REAL LivingRoomScene, each button pressed for real: the five stand-ins move the
    // app's network and its notice, the tap folds and reopens the banner, each log switch turns its domain's detail lines on and off.
    // The fixture's IsolatedVisitorState hands the app a network reading a fixed Wi-Fi and an outbox in a temp folder.
    [Category("Services")]
    public class NetworkPanelSceneTests : SearchSceneFixture
    {
        private FrameTimeReadout _readout;
        private LogDomain _logs;

        [UnitySetUp]
        public IEnumerator KeepTheLogSwitches()
        {
            _logs = DevLog.Enabled;
            DevLog.Enabled = LogDomain.None;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RemoveThePanel()
        {
            DevLog.Enabled = _logs;
            if (_readout != null) Object.Destroy(_readout.gameObject);
            _readout = null;
            yield return null;
        }

        private IEnumerator OpenThePanel()
        {
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            yield return null;
            yield return null;
        }

        // Scroll the control into the panel's view, then tap its middle as a finger does
        private IEnumerator Tap(Button button)
        {
            _readout.Settings.Q<ScrollView>("dev-settings-scroll").ScrollTo(button);
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            Assert.GreaterOrEqual(button.worldBound.width, 44f - 0.5f, button.name + ": a 44 pt target");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        private static string Lit(DevSettingsPanel panel) =>
            string.Join(" ", panel.StandInButtons.Where(b => b.resolvedStyle.borderTopWidth > 1f).Select(b => b.text));

        [UnityTest]
        public IEnumerator TheFiveStandIns_AndTheTap_EachDoWhatTheySay_PressedForReal()
        {
            yield return OpenThePanel();
            var panel = _readout.Settings;
            var net = AppNetwork.Service;
            Assert.IsNotNull(net, "precondition: the app's network is composed");
            Assert.AreEqual(("The phone: Wi-Fi", "Notice: None", "Waiting to send: 0"), (panel.PhoneLine.text, panel.NoticeLine.text, panel.OutboxLine.text));
            Assert.AreEqual("Phone's own", Lit(panel), "the phone's own reading is the pressed one");
            yield return Capture("net_panel_fresh");

            yield return Tap(panel.StandInButtons[4]);
            Assert.AreEqual((NetState.Offline, NetNotice.Banner), (net.State, net.Notice), "Offline: the banner");
            Assert.AreEqual(("The phone: Wi-Fi\nNow: Offline (stand-in)", "Notice: Banner", "Offline"), (panel.PhoneLine.text, panel.NoticeLine.text, Lit(panel)));
            yield return Capture("net_panel_offline");

            yield return Tap(panel.TapButton);
            Assert.AreEqual(NetNotice.Mark, net.Notice, "the tap is the banner's OK: folded to the mark");
            Assert.AreEqual("Notice: Mark", panel.NoticeLine.text);
            yield return Tap(panel.TapButton);
            Assert.AreEqual(NetNotice.Banner, net.Notice, "the tap on the mark opens the banner again");

            yield return Tap(panel.StandInButtons[3]);
            Assert.AreEqual((NetState.Slow, "Slow"), (net.State, Lit(panel)), "Slow: still not live, what shows stays");
            yield return Tap(panel.StandInButtons[2]);
            Assert.AreEqual((NetState.Mobile, NetNotice.Back, "Notice: Back online"), (net.State, net.Notice, panel.NoticeLine.text), "mobile data: Back online");
            yield return Tap(panel.StandInButtons[1]);
            Assert.AreEqual((NetState.Wifi, "Wi-Fi"), (net.State, Lit(panel)));
            yield return Tap(panel.StandInButtons[4]);
            yield return Tap(panel.StandInButtons[0]);
            Assert.AreEqual((false, NetState.Wifi, NetNotice.Back, "Phone's own"), (net.StandIn.HasValue, net.State, net.Notice, Lit(panel)), "Phone's own: the reading again");
            yield return Capture("net_panel_back");
        }

        [UnityTest]
        public IEnumerator EachLogSwitch_TurnsItsDomainOnAndOff_PressedForReal()
        {
            yield return OpenThePanel();
            var panel = _readout.Settings;
            Assert.AreEqual("Detail on: none", panel.LogsLine.text, "every domain off by default");
            Assert.AreEqual(6, panel.LogButtons.Count, "one switch per domain");
            foreach (var pair in panel.LogButtons.ToList())
            {
                yield return Tap(pair.Value);
                Assert.AreEqual(pair.Key, DevLog.Enabled, pair.Key + ": on alone");
                Assert.AreEqual("Detail on: " + pair.Value.text, panel.LogsLine.text);
                yield return Tap(pair.Value);
                Assert.AreEqual(LogDomain.None, DevLog.Enabled, pair.Key + ": off again");
            }
            yield return Tap(panel.LogButtons[LogDomain.Card]);
            yield return Capture("net_panel_logs");
        }
    }
}
