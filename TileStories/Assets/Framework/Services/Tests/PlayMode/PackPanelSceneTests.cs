using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Tests
{
    // The dev panel's Packs section on the real scene, pressed for real.
    // The dev panel's Packs section on the REAL LivingRoomScene, Settings' Downloads row pressed for real over the stand-in download:
    // Download waits on mobile data and goes on Wi-Fi, offline pauses it at its share and Wi-Fi resumes it from there; Remove; not enough
    // space and Try again; the state line in English and Portuguese for each state. The fixture's IsolatedVisitorState gives the
    // visitor's store and folder; the stand-in steps only when the test says (its step time huge).
    [Category("Services")]
    public class PackPanelSceneTests : SearchSceneFixture
    {
        private FrameTimeReadout _readout;

        private static PackService Pack => AppPacks.Service;
        private static StandInPackSource Source => Pack.Source as StandInPackSource;

        [UnityTearDown]
        public IEnumerator RemoveThePanel()
        {
            // - the stand-in on Wi-Fi offers the pack in the dock: answered, and the visit forgotten for the next fixture
            var notices = AppNoticesHost.Current;
            if (notices != null && notices.Offer.Open) notices.Offer.Answer(notices.Dock, AppUnprompted.Host, false);
            AppUnprompted.Host?.NewVisitor();
            AppPacksHost.StandIn(false);
            if (AppPacksHost.Space != null) AppPacksHost.Space.StandIn = null;
            if (AppNetwork.Service != null) AppNetwork.Service.StandIn = null;
            if (AppProfile.Service != null) AppProfile.Service.Set(ProfileService.Lang, "", ProfileService.SettingsSource);
            if (_readout != null) Object.Destroy(_readout.gameObject);
            _readout = null;
            yield return null;
        }

        private IEnumerator OpenThePanel()
        {
            Assert.IsNotNull(Pack, "precondition: the app's visit pack is composed");
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            yield return null;
            yield return null;
        }

        private IEnumerator Tap(Button button)
        {
            _readout.Settings.Q<ScrollView>("dev-settings-scroll").ScrollTo(button);
            yield return null;
            yield return null;
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        private IEnumerator StandIn()
        {
            yield return OpenThePanel();
            yield return Tap(_readout.Settings.StandInOnButton);
            Assert.IsNotNull(Source, "the stand-in download is on");
            Source.StepS = 1000;
        }

        private DownloadsView View => _readout.Settings.Downloads;

        private IEnumerator Net(NetState n)
        {
            AppNetwork.Service.StandIn = n;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Download_WaitsOnMobileData_GoesOnWifi_PausesOfflineAt40_GoesOnFrom40_PressedForReal()
        {
            yield return StandIn();
            Assert.AreEqual((PackState.None, AppWords.Get("pack_get")), (Pack.State, View.StateText), "not on the phone yet");
            Assert.AreEqual(AppWords.Get("pack_visit") + " · 50.0 MB", View.Row.Words, "the name and the size");
            yield return Net(NetState.Mobile);
            yield return Tap(View.Button);
            Assert.AreEqual((PackState.Waiting, AppWords.Get("pack_waiting"), true), (Pack.State, View.StateText, View.Button == null), "mobile data: waiting for Wi-Fi, no button");
            yield return Capture("packs_waiting");
            yield return Net(NetState.Wifi);
            Assert.AreEqual(PackState.Loading, Pack.State, "Wi-Fi: it downloads");
            for (int i = 0; i < 4; i++) Source.Step();
            yield return null;
            Assert.AreEqual(AppWords.Get("pack_loading") + " 40 %", View.StateText);
            yield return Net(NetState.Offline);
            Assert.AreEqual(PackState.Paused, Pack.State, "offline: paused");
            Assert.AreEqual(string.Format(AppWords.Get("pack_paused"), 40), View.StateText, "Paused at 40 %");
            yield return Capture("packs_paused");
            yield return Net(NetState.Wifi);
            Source.Step();
            yield return null;
            Assert.AreEqual((PackState.Loading, 50), (Pack.State, PackRule.Percent(Pack.Got)), "it goes on from 40 %");
            for (int i = 0; i < 5; i++) Source.Step();
            yield return null;
            Assert.AreEqual((PackState.Done, AppWords.Get("pack_done"), AppWords.Get("pack_remove")), (Pack.State, View.StateText, View.Button.Words), "on the phone, Remove");
        }

        [UnityTest]
        public IEnumerator Remove_PressedForReal_NotOnThePhone_TheShare0()
        {
            yield return StandIn();
            DeviceStateStore.Current.Set(PackService.FullKey, "done");
            DeviceStateStore.Current.Set(PackService.GotKey, "1");
            View.Draw();
            Assert.AreEqual("pack_remove", (string)View.Button.userData);
            yield return Tap(View.Button);
            Assert.AreEqual((PackState.None, 0.0, "pack_get_btn"), (Pack.State, Pack.Got, (string)View.Button.userData), "Remove: Download again");
        }

        [UnityTest]
        public IEnumerator NotEnoughSpace_TryAgainWithRoom_PressedForReal()
        {
            yield return StandIn();
            yield return Tap(_readout.Settings.SpaceShortButton);
            yield return Tap(View.Button);
            Assert.AreEqual(PackState.Storage, Pack.State, "20 MB free for 50 MB: not enough space");
            Assert.AreEqual(string.Format(AppWords.Get("pack_storage"), "50.0 MB", "20.0 MB"), View.StateText);
            Assert.AreEqual(AppWords.Get("pack_retry"), View.Button.Words, "Try again");
            yield return Capture("packs_storage");
            yield return Tap(_readout.Settings.SpacePhoneButton);
            yield return Tap(View.Button);
            Assert.AreEqual(PackState.Loading, Pack.State, "Try again with room: it downloads");
        }

        [UnityTest]
        public IEnumerator TheStateLine_InEnglishAndPortuguese_ForEachState()
        {
            yield return StandIn();
            AppPacksHost.Space.StandIn = 20L * 1024 * 1024;
            var expected = new System.Collections.Generic.Dictionary<string, string[]>
            {
                ["none"] = new[] { "Not on your phone yet", "Ainda não está no telemóvel" },
                ["waiting"] = new[] { "Waiting for Wi-Fi", "À espera de Wi-Fi" },
                ["loading"] = new[] { "Downloading… 40 %", "A descarregar… 40 %" },
                ["paused"] = new[] { "Paused at 40 %: it goes on from there when the network is back", "Em pausa a 40 %: continua daí quando a rede voltar" },
                ["storage"] = new[] { "Not enough space: it needs 30.0 MB, 20.0 MB free. Free some space, then try again.", "Sem espaço: precisa de 30.0 MB, há 20.0 MB livres. Liberta algum espaço e tenta de novo." },
                ["done"] = new[] { "On your phone", "No telemóvel" },
            };
            foreach (string lang in new[] { "en", "pt" })
            {
                AppProfile.Service.Set(ProfileService.Lang, lang, ProfileService.SettingsSource);
                yield return null;
                foreach (var pair in expected)
                {
                    DeviceStateStore.Current.Set(PackService.FullKey, pair.Key);
                    DeviceStateStore.Current.Set(PackService.GotKey, pair.Key == "done" ? "1" : "0.4");
                    View.Draw();
                    Assert.AreEqual(pair.Value[lang == "en" ? 0 : 1], View.StateText, lang + " " + pair.Key);
                }
            }
        }
    }
}
