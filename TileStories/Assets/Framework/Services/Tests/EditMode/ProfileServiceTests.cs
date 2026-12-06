using System;
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The profile service on a memory store: picks, the defaults, a relaunch, the phone's side, the researcher's switch.
    // Every case has its own store, context, knobs and switch; nothing touches the device's files or the theme.
    [Category("Services")]
    public class ProfileServiceTests
    {
        private MemoryCardStateStore _store;
        private ProfileContext _context;
        private Dictionary<string, string> _knobs;
        private bool _adaptive;
        private List<string> _logged;
        private LanguageContext _languages;

        [SetUp]
        public void SetUp()
        {
            _store = new MemoryCardStateStore();
            _context = new ProfileContext
            {
                Audiences = new[] { "expert", "fun" }, Lengths = new[] { "quick", "normal", "deep" },
                DefaultAudience = "expert", DefaultLength = "normal",
                AgeBands = new Dictionary<string, string> { ["expert"] = "12+", ["fun"] = "7-11" },
                Themes = new[] { "premium", "playful" }, Modes = new[] { "light", "dark" }, ThemeMode = "light",
                WallTheme = "premium", WallMode = "light", PhoneMode = "light",
            };
            _knobs = new Dictionary<string, string> { ["motion"] = "follow" };
            _adaptive = true;
            _logged = new List<string>();
            _languages = new LanguageContext { Languages = new[] { new LanguageOption("en"), new LanguageOption("pt") }, Fallback = "en" };
        }

        // A service over this test's store (a new one = the app relaunched)
        private ProfileService Service() =>
            new ProfileService(() => _store, () => _context, (style, mode) => _knobs, () => _adaptive, what => _logged.Add(what), () => _languages);

        private LanguagePick LanguageFor(string phone, OpensIn opensIn = OpensIn.Phone, NearRegion near = NearRegion.Use)
        {
            (_languages.Phone, _languages.OpensIn, _languages.Near) = (phone, opensIn, near);
            return Service().Language;
        }

        // A profile saved before the Theme rename (V7a 9): its pick under "style" is read as the Theme, and the next Theme pick drops it
        [Test]
        public void AProfileSavedBeforeTheRename_ItsStylePick_IsTheTheme_UntilTheNextPick()
        {
            _store.Set(ProfileService.Key("style"), "playful");
            Assert.AreEqual("playful", Service().Stored().theme, "the old key reads as the Theme");
            Assert.AreEqual("playful", Service().Resolved.Options.Theme, "and resolves");
            Service().Set(ProfileService.Theme, "premium", ProfileService.SettingsSource);
            Assert.AreEqual("premium", Service().Stored().theme);
            Assert.IsFalse(_store.TryGet(ProfileService.Key("style"), out string _), "the old key is gone");
        }

        // The language, resolved once with the profile: no pick, the phone's language when the wall has it (another region by
        // Another region), else the fallback; Opens in = Fallback ignores the phone
        [Test]
        public void NoPick_ThePhonesLanguage_WhenTheWallHasIt_ElseTheFallback()
        {
            Assert.AreEqual(("pt", LanguageWhy.Phone), (LanguageFor("pt-PT").Lang, LanguageFor("pt-PT").Why));
            Assert.AreEqual(("pt", LanguageWhy.PhoneOtherRegion), (LanguageFor("pt-BR").Lang, LanguageFor("pt-BR").Why));
            Assert.AreEqual(("en", LanguageWhy.Fallback), (LanguageFor("pt-BR", near: NearRegion.Fallback).Lang, LanguageFor("pt-BR", near: NearRegion.Fallback).Why), "Another region = fallback");
            Assert.AreEqual("en", LanguageFor("pt-PT", OpensIn.Fallback).Lang, "Opens in = fallback");
            Assert.AreEqual(("en", LanguageWhy.Fallback), (LanguageFor("").Lang, LanguageFor("").Why), "the phone says nothing (the Editor's stand-in): the fallback");
            Assert.AreEqual("pt-PT", LanguageFor("pt-PT").Locale, "its locale: the code's default");
            Assert.AreEqual("en", LanguageFor("pt-PT").Fallback);
        }

        [Test]
        public void APick_Wins_APickTheWallDropped_CountsAsNoPick()
        {
            _languages.Phone = "pt-PT";
            var service = Service();
            service.Set(ProfileService.Lang, "en", ProfileService.SettingsSource);
            Assert.AreEqual(("en", LanguageWhy.Picked), (service.Language.Lang, service.Language.Why), "a pick wins over the phone");
            Assert.AreEqual("en", service.Scope.Lang, "the scope carries it");
            service.Set(ProfileService.Lang, "fr", ProfileService.SettingsSource);
            Assert.AreEqual(("pt", LanguageWhy.Phone), (service.Language.Lang, service.Language.Why), "a language the wall does not have: no pick");
        }

        [Test]
        public void ALanguagePick_ResolvesOnce_RaisesOneChanged_AndNewVisitorGivesThePhonesLanguageAgain()
        {
            _languages.Phone = "pt-PT";
            var service = Service();
            Assert.AreEqual("pt", service.Language.Lang);
            int resolves = service.Resolves, changed = 0;
            service.Changed += () => changed++;
            service.Set(ProfileService.Lang, "en", ProfileService.SettingsSource);
            Assert.AreEqual((resolves + 1, 1), (service.Resolves, changed), "one resolve and one event for one pick");
            Assert.AreEqual("en", service.Language.Lang);
            Assert.AreEqual(resolves + 1, service.Resolves, "asking again resolves nothing");
            service.Forget();
            Assert.AreEqual(("pt", LanguageWhy.Phone), (service.Language.Lang, service.Language.Why), "New visitor: the phone's language again");
        }

        // The wall's languages changed under the service (a live push): the next ask resolves again, without an event
        [Test]
        public void TheWallsLanguagesChangedUnderTheService_AreReadOnTheNextAsk()
        {
            var service = Service();
            Assert.AreEqual("en", service.Language.Lang);
            int changed = 0;
            service.Changed += () => changed++;
            _languages = new LanguageContext { Languages = new[] { new LanguageOption("pt"), new LanguageOption("en") }, Fallback = "pt" };
            Assert.AreEqual("pt", service.Language.Lang, "the new fallback");
            Assert.AreEqual(0, changed);
        }

        [Test]
        public void ANewVisitor_HasEachDimensionsDefault_AndNothingIsStored()
        {
            var service = Service();
            var o = service.Resolved.Options;
            Assert.AreEqual(("expert", "12+", "normal", "premium", "light", "m"), (o.Audience, o.AgeBand, o.Length, o.Theme, o.Mode, o.Text));
            Assert.AreEqual("phone", service.Profile.lang, "the language follows the phone (the wall's Opens in: Phone)");
            Assert.IsFalse(service.Resolved.Motion.Reduce);
            CollectionAssert.IsEmpty(_store.Keys, "reading the profile writes nothing");
        }

        [Test]
        public void APick_ResolvesOnce_RaisesOneChanged_AndARelaunchReadsItBack()
        {
            var service = Service();
            Assert.AreEqual("expert", service.Resolved.Options.Audience);
            int resolves = service.Resolves, changed = 0;
            service.Changed += () => changed++;
            service.Set(ProfileService.Audience, "fun", "settings");
            Assert.AreEqual((resolves + 1, 1), (service.Resolves, changed), "one resolve and one event for one pick");
            Assert.AreEqual(("fun", "7-11"), (service.Resolved.Options.Audience, service.Resolved.Options.AgeBand));
            Assert.AreEqual(resolves + 1, service.Resolves, "asking again resolves nothing");
            Assert.IsTrue(_store.TryGet("ts.profile.audience", out string stored) && stored == "fun", "the pick is in the profile slice");

            service.Set(ProfileService.Theme, "playful", "settings");
            service.Set(ProfileService.Mode, "dark", "settings");
            service.Set(ProfileService.Length, "deep", "settings");
            service.Set(ProfileService.Lang, "pt", "settings");
            service.Set(ProfileService.Text, "xl", "settings");
            var relaunched = Service().Resolved.Options;
            Assert.AreEqual(("fun", "deep", "playful", "dark", "xl"), (relaunched.Audience, relaunched.Length, relaunched.Theme, relaunched.Mode, relaunched.Text));
            Assert.AreEqual("pt", Service().Profile.lang);
            Assert.AreEqual(1.36, relaunched.Step, 1e-9);
        }

        [Test]
        public void Forget_GivesTheDefaultsBack_AndEmptiesTheSlice_AnEmptyPickForgetsOneField()
        {
            var service = Service();
            service.Set(ProfileService.Audience, "fun", "settings");
            service.Set(ProfileService.Mode, "dark", "settings");
            service.Set(ProfileService.Mode, "", "settings");
            Assert.AreEqual("light", service.Resolved.Options.Mode, "an empty pick is the default again");
            Assert.IsFalse(_store.TryGet("ts.profile.mode", out _));
            _store.Set("visitor.sounds", "off");
            int changed = 0;
            service.Changed += () => changed++;
            service.Forget();
            Assert.AreEqual(1, changed);
            Assert.AreEqual("expert", service.Resolved.Options.Audience);
            CollectionAssert.AreEqual(new[] { "visitor.sounds" }, _store.Keys, "only the profile's keys went");
        }

        [Test]
        public void AFieldThatIsNoPick_Throws_AndAPickThatIsNoOption_ShowsTheDefault()
        {
            var service = Service();
            Assert.Throws<ArgumentException>(() => service.Set("colour", "red", "settings"));
            service.Set(ProfileService.Audience, "robots", "settings");
            Assert.AreEqual("expert", service.Resolved.Options.Audience, "an audience the data no longer has: the default");
        }

        [Test]
        public void ThePhonesDark_ShowsUnderTheModePhone_AndUnderAWallThatFollowsThePhone()
        {
            _context.PhoneMode = "dark";
            var service = Service();
            Assert.AreEqual("light", service.Resolved.Options.Mode, "the wall starts Light: the phone is not asked");
            service.Set(ProfileService.Mode, "phone", "settings");
            Assert.AreEqual("dark", service.Resolved.Options.Mode, "the visitor's Phone pick: the phone's dark");
            service.Set(ProfileService.Mode, "light", "settings");
            Assert.AreEqual("light", service.Resolved.Options.Mode, "the visitor's own pick wins over the phone");
            service.Forget();
            _context.WallMode = "follow";
            service.Refresh();
            Assert.AreEqual(("phone", "dark"), (service.Profile.mode, service.Resolved.Options.Mode), "Follow the phone: a new visitor's mode is the phone's");
        }

        [Test]
        public void ReduceMotion_ComesFromThePick_ThePhone_OrTheThemesKnob()
        {
            var service = Service();
            Assert.IsFalse(service.Resolved.Motion.Reduce, "precondition: nothing reduces");
            service.Set(ProfileService.Motion, "reduced", "settings");
            Assert.IsTrue(service.Resolved.Motion.Reduce, "the visitor's pick");
            service.Set(ProfileService.Motion, "", "settings");
            _context.PhoneReduce = true;
            service.Refresh();
            Assert.IsTrue(service.Resolved.Motion.Reduce, "the phone's Reduce Motion");
            _context.PhoneReduce = false;
            _knobs["motion"] = "reduced";
            service.Refresh();
            Assert.AreEqual(MotionLevel.Reduced, MotionRule.LevelOf(service.Resolved.Motion), "the theme's motion knob for the visitor's style and mode");
            _knobs["motion"] = "calm";
            service.Refresh();
            Assert.AreEqual(MotionLevel.Calm, MotionRule.LevelOf(service.Resolved.Motion));
        }

        [Test]
        public void AdaptiveOff_TwoDifferentPicks_GiveTheSameProfile_StoredButIgnored_AndNoChangeLine()
        {
            _adaptive = false;
            var service = Service();
            service.Set(ProfileService.Audience, "fun", "settings");
            var first = service.Resolved.Options;
            service.Set(ProfileService.Theme, "playful", "settings");
            service.Set(ProfileService.Mode, "dark", "settings");
            var second = service.Resolved.Options;
            Assert.AreEqual(("expert", "normal", "premium", "light"), (first.Audience, first.Length, first.Theme, first.Mode), "the defaults");
            Assert.AreEqual((first.Audience, first.Length, first.Theme, first.Mode, first.Text), (second.Audience, second.Length, second.Theme, second.Mode, second.Text));
            Assert.AreEqual("expert", service.Profile.audience, "the profile in force is the defaults'");
            CollectionAssert.IsEmpty(_logged, "no profile change while Adaptive is off");
            Assert.AreEqual("fun", service.Stored().audience, "the picks are stored");

            // - the switch is read at each resolve: On shows the stored picks
            _adaptive = true;
            service.Refresh();
            Assert.AreEqual(("fun", "playful", "dark"), (service.Resolved.Options.Audience, service.Resolved.Options.Theme, service.Resolved.Options.Mode));
        }

        [Test]
        public void AdaptiveOn_OneChangeLinePerPick_NamingTheFieldTheValueAndWhereFrom_NoneForTheStudysOwn()
        {
            var service = Service();
            service.Set(ProfileService.Mode, "dark", "settings");
            service.Set(ProfileService.Audience, "fun", "bar");
            service.Set(ProfileService.Length, "deep", ProfileService.StudySource);
            CollectionAssert.AreEqual(new[] { "mode=dark (settings)", "audience=fun (bar)" }, _logged);
            Assert.AreEqual("deep", service.Resolved.Options.Length, "the study's pick still lands");
        }

        [Test]
        public void AStoreSwappedUnderTheService_IsReadOnTheNextAsk()
        {
            var service = Service();
            service.Set(ProfileService.Audience, "fun", "settings");
            _store = new MemoryCardStateStore();
            Assert.AreEqual("expert", service.Resolved.Options.Audience, "another visitor's store: its own profile");
        }

        [Test]
        public void TheDevicesNumbers_BecomeAMode_TheNearestTextStep_AndReduceMotion()
        {
            Assert.AreEqual("dark", DeviceAppearanceRule.ModeOf(0x21), "UI_MODE_NIGHT_YES");
            Assert.AreEqual("light", DeviceAppearanceRule.ModeOf(0x11), "UI_MODE_NIGHT_NO");
            Assert.AreEqual("light", DeviceAppearanceRule.ModeOf(0), "undefined: light");
            Assert.AreEqual("m", DeviceAppearanceRule.TextStepOf(1.0));
            Assert.AreEqual("s", DeviceAppearanceRule.TextStepOf(0.85));
            Assert.AreEqual("l", DeviceAppearanceRule.TextStepOf(1.15));
            Assert.AreEqual("xl", DeviceAppearanceRule.TextStepOf(1.3));
            Assert.AreEqual("xl", DeviceAppearanceRule.TextStepOf(2.0), "past the largest step: the largest");
            Assert.IsTrue(DeviceAppearanceRule.ReducedAt(0), "animations removed");
            Assert.IsFalse(DeviceAppearanceRule.ReducedAt(1));
        }
    }
}
