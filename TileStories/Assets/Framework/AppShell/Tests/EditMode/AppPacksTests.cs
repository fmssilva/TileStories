using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The visit pack in the app: source, policy, Settings' Downloads area.
    // The visit pack in the app: composed installed (On your phone, nothing offered), the dev panel's stand-in switch, app/policy.json's
    // Wi-Fi rule and offer applied (and pushed live), Settings' Downloads area listed while Downloads in Settings is Yes. Statics put back.
    [Category("AppShell")]
    public class AppPacksTests
    {
        private PackService _saved;
        private PolicySettings _policy;
        private bool _downloads;

        [SetUp]
        public void SetUp()
        {
            _saved = AppPacks.Service;
            _policy = AppPolicyHost.Policy;
            _downloads = AppLaunchHost.Settings.settings.downloads;
        }

        [TearDown]
        public void TearDown()
        {
            AppPacks.Service = _saved;
            AppPolicyHost.Use(_policy);
            AppLaunchHost.Settings.settings.downloads = _downloads;
        }

        [Test]
        public void Composed_EveryMediumInstalled_TheStandInSwitchesTheSource()
        {
            AppPacksHost.Compose();
            var pack = AppPacks.Service;
            Assert.AreEqual((true, PackState.Done, false), (pack.Installed, pack.State, AppPacksHost.StandInOn), "a fresh app: on your phone");
            Assert.IsFalse(pack.OfferDue(false), "nothing offered");
            AppPacksHost.StandIn(true);
            Assert.AreEqual((true, false, StandInPackSource.DefaultBytes), (AppPacksHost.StandInOn, pack.Installed, pack.FullBytes), "the Editor is a development build: the stand-in");
            AppPacksHost.StandIn(false);
            Assert.AreEqual((false, true), (AppPacksHost.StandInOn, pack.Installed), "off: installed again");
        }

        [Test]
        public void ThePolicysWifiRuleAndOffer_ReachThePack_AtOnce()
        {
            AppPacksHost.Compose();
            var pack = AppPacks.Service;
            Assert.AreEqual((false, true), (pack.AnyNetwork, pack.OfferOn), "the defaults: On Wi-Fi only, offered once");
            AppPolicyHost.Use(new PolicySettings { packs = new PacksPolicy { wifi = "any", offer = "never" } });
            Assert.AreEqual((true, false), (pack.AnyNetwork, pack.OfferOn), "On any network; Never");
            AppPolicyHost.Use(null);
            Assert.AreEqual((false, true), (pack.AnyNetwork, pack.OfferOn), "no file: the defaults");
        }

        [Test]
        public void DownloadsInSettings_Yes_ListsTheArea_No_LeavesItOut()
        {
            var set = AppScreens.Build();
            var def = set.Sections.Find(SectionRegistry.Settings, "downloads");
            Assert.IsNotNull(def, "Services registers Settings › Downloads");
            Assert.AreEqual(("Downloads", "app.screens.settings-and-you", "Services"), (def.Name, def.Node, def.Owner));
            var areas = new SettingsScreenSettings().areas;
            AppLaunchHost.Settings.settings.downloads = true;
            CollectionAssert.Contains(SectionRule.Shown(areas, set.Sections, SectionRegistry.Settings), "downloads", "Yes: listed");
            AppLaunchHost.Settings.settings.downloads = false;
            CollectionAssert.DoesNotContain(SectionRule.Shown(areas, set.Sections, SectionRegistry.Settings), "downloads", "No: left out");
        }
    }
}
