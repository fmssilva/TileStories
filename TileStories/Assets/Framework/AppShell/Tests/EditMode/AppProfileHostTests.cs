using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The app's composed profile: its context from the records, the theme and the device, and its result on the theme.
    // The run's own visitor store (IsolatedVisitorState) holds the picks; the theme and the device are put back after each case.
    [Category("AppShell")]
    public class AppProfileHostTests
    {
        private string _style, _mode, _text;
        private MotionLevel _motion;
        private bool _cut;
        private IDeviceAppearance _device;

        [SetUp]
        public void SetUp()
        {
            (_style, _mode, _text, _motion, _cut) = (ThemeController.Style, ThemeController.Mode, ThemeController.Text, ThemeController.Motion, ThemeController.ReduceCut);
            _device = AppProfile.Device;
            AppProfile.Device = new StandInDeviceAppearance();
            AppProfileHost.Compose();
            AppProfile.Service.Forget();
        }

        [TearDown]
        public void TearDown()
        {
            AppProfile.Service.Forget();
            AppProfile.Device = _device;
            AppProfileHost.UseProfiles(null);
            AppProfileHost.ResetStaticState();
            AppDesignHost.Apply(null);
            ThemeController.SetStyle(_style);
            ThemeController.SetMode(_mode);
            ThemeController.SetText(_text);
            ThemeController.SetMotion(_motion, _cut);
        }

        [Test]
        public void TheContext_HoldsTheFrameworksAudiencesAndDepths_TheThemesStylesAndModes_AndTheDevice()
        {
            var c = AppProfileHost.Context();
            CollectionAssert.AreEqual(new[] { "expert", "fun" }, c.Audiences);
            CollectionAssert.AreEqual(new[] { "quick", "normal", "deep" }, c.Lengths);
            Assert.AreEqual(("expert", "normal"), (c.DefaultAudience, c.DefaultLength));
            Assert.AreEqual(("12+", "7-11"), (c.AgeBands["expert"], c.AgeBands["fun"]));
            CollectionAssert.AreEqual(new[] { "premium", "playful" }, c.Styles);
            CollectionAssert.AreEqual(new[] { "light", "dark" }, c.Modes);
            Assert.AreEqual("premium", c.WallStyle, "no start style in the design: the theme's first");
            Assert.AreEqual(("light", false), (c.PhoneMode, c.PhoneReduce));

            ((StandInDeviceAppearance)AppProfile.Device).Mode = "dark";
            ((StandInDeviceAppearance)AppProfile.Device).ReduceMotion = true;
            Assert.AreEqual(("dark", true), (AppProfileHost.Context().PhoneMode, AppProfileHost.Context().PhoneReduce), "the device is read at each resolve");
        }

        [Test]
        public void AWallsProfilesRecord_ReplacesTheAudiences_AndItsDefaultShows()
        {
            var record = new ProfilesDefinition { default_audience = "family" };
            record.audiences = new List<AudienceDefinition> { new AudienceDefinition { id = "expert", age_band = "12+" }, new AudienceDefinition { id = "family", age_band = "all" } };
            AppProfileHost.UseProfiles(record);
            Assert.AreEqual(("family", "all"), (AppProfile.Service.Resolved.Options.Audience, AppProfile.Service.Resolved.Options.AgeBand));
            AppProfileHost.UseProfiles(null);
            Assert.AreEqual("expert", AppProfile.Service.Resolved.Options.Audience, "no record: the framework's defaults");
        }

        [Test]
        public void TheVisitorsStyleTextAndMotion_ReachTheTheme_AndADesignApplyKeepsThem()
        {
            var design = new AppDesignSettings();
            AppDesignHost.Apply(design);
            Assert.AreEqual(("premium", "m", MotionLevel.Follow), (ThemeController.Style, ThemeController.Text, ThemeController.Motion), "a new visitor: the design's start");

            AppProfile.Service.Set(ProfileService.Style, "playful", "settings");
            AppProfile.Service.Set(ProfileService.Text, "l", "settings");
            AppProfile.Service.Set(ProfileService.Motion, "reduced", "settings");
            Assert.AreEqual(("playful", "l", MotionLevel.Reduced), (ThemeController.Style, ThemeController.Text, ThemeController.Motion));

            // - a live push of the design (start style Premium) never overwrites the visitor's style
            design.motion_reduced = AppDesignHost.Cut;
            AppDesignHost.Apply(design);
            Assert.AreEqual(("playful", "l", MotionLevel.Reduced, true), (ThemeController.Style, ThemeController.Text, ThemeController.Motion, ThemeController.ReduceCut));

            // - the phone's own text size and Reduce Motion under the Phone picks
            AppProfile.Service.Forget();
            ((StandInDeviceAppearance)AppProfile.Device).TextStep = "xl";
            ((StandInDeviceAppearance)AppProfile.Device).ReduceMotion = true;
            AppProfile.Service.Refresh();
            Assert.AreEqual(("premium", "xl", MotionLevel.Reduced), (ThemeController.Style, ThemeController.Text, ThemeController.Motion));
        }

        // The mode a visitor starts on is the design's (app/design.json theme.mode): Light by default, Dark, or Follow the phone;
        // the visitor's own pick wins, and New visitor gives the start mode back
        [Test]
        public void TheModeAVisitorStartsOn_IsTheDesigns_FollowIsThePhones_AndTheVisitorsPickWins()
        {
            var design = new AppDesignSettings();
            Assert.AreEqual(AppThemePicks.ModeLight, design.theme.mode, "a fresh design starts light");
            AppDesignHost.Apply(design);
            Assert.AreEqual("light", ThemeController.Mode);

            design.theme.mode = "dark";
            AppDesignHost.Apply(design);
            Assert.AreEqual(("dark", "dark"), (AppProfileHost.Context().WallMode, ThemeController.Mode), "the design's start mode shows");

            design.theme.mode = AppThemePicks.ModeFollow;
            AppDesignHost.Apply(design);
            Assert.AreEqual("light", ThemeController.Mode, "Follow the phone: the device is light");
            ((StandInDeviceAppearance)AppProfile.Device).Mode = "dark";
            AppProfile.Service.Refresh();
            Assert.AreEqual("dark", ThemeController.Mode, "and dark when the device is");

            AppProfile.Service.Set(ProfileService.Mode, "light", ProfileService.SettingsSource);
            Assert.AreEqual("light", ThemeController.Mode, "the visitor's pick wins over the start mode");
            AppStudy.NewVisitor();
            Assert.AreEqual("dark", ThemeController.Mode, "New visitor: the start mode again");
        }

        // The wall's languages handed in and the phone's language: one resolve, the service's Language
        [Test]
        public void TheWallsLanguages_AndThePhonesLanguage_GiveTheServicesLanguage()
        {
            AppProfileHost.UseLanguages(TileStories.Wall.WallLanguageRule.Of("pt", "en"));
            Assert.AreEqual("pt", AppProfileHost.Service.Language.Lang, "the stand-in phone says nothing: the wall's fallback, its first");
            ((StandInDeviceAppearance)AppProfile.Device).Language = "en-GB";
            AppProfileHost.Service.Refresh();
            Assert.AreEqual(("en", LanguageWhy.Phone), (AppProfileHost.Service.Language.Lang, AppProfileHost.Service.Language.Why));
            var langs = new WallLanguages { opens_in = "fallback" };
            AppProfileHost.UseLanguages(langs);
            Assert.AreEqual("en", AppProfileHost.Service.Language.Lang, "Opens in = fallback: the framework's first, English");
        }

        [Test]
        public void NewVisitor_PutsTheDefaultsBackOnTheTheme()
        {
            AppDesignHost.Apply(new AppDesignSettings());
            AppProfile.Service.Set(ProfileService.Style, "playful", "settings");
            Assert.AreEqual("playful", ThemeController.Style, "precondition: the visitor's style shows");
            AppStudy.NewVisitor();
            Assert.AreEqual("premium", ThemeController.Style, "the next visitor starts on the design's style");
            Assert.IsFalse(DeviceStateStore.Current.Keys.Any(k => k.StartsWith(ServicesSaveKeys.ProfilePrefix)), "the profile slice is empty");
        }
    }
}
