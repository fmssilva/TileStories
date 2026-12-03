using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The launch over a memory store: first run, later launch, Start Off.
    // The launch over a memory store: a first run's Start button, a later launch's hold, Start Off, New visitor, the formats' sheet.
    [Category("AppShell")]
    public class AppLaunchTests
    {
        private MemoryCardStateStore _store;
        private ICardStateStore _before;

        [SetUp]
        public void AFreshStoreAndRouter()
        {
            _before = DeviceStateStore.Current;
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            AppScreens.Boot();
        }

        [TearDown]
        public void GiveTheStoreBack()
        {
            DeviceStateStore.Current = _before;
            AppLaunchHost.ResetStaticState();
            AppScreens.ResetStaticState();
            ScreenRouter.ResetStaticState();
        }

        [Test]
        public void AFreshStore_ShowsStartWithItsButton_StartGoGoesHome_AndTheMemoryIsWritten()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View);
            Assert.IsTrue(AppLaunchHost.StartFirst, "a first run: the Start button");
            Assert.IsFalse(_store.TryGet(GuideRegistrations.PagesVisit, out _), "precondition: the first pages not remembered yet");
            AppLaunchHost.StartGo();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsTrue(AppLaunchHost.State.ConsentShowing, "the metrics on, never answered: the consent's page over the wall");
            CollectionAssert.AreEqual(new[] { "pg_hello", "pg_choose" }, AppLaunchHost.State.Pages.Run, "the run: Hello, Choose (the look; the camera allowed)");
            Assert.IsFalse(_store.TryGet(GuideRegistrations.PagesVisit, out _), "nothing remembered before the pages end");
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesNext(false);
            AppLaunchHost.PagesNext(false);
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesVisit, out string visit) && visit == "1", "the run ended and was remembered");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.Visits, out string visits) && visits == "1");
            Assert.AreSame(AppScreens.Router, ScreenRouter.Current, "the port lower domains read is the app's router");
        }

        [Test]
        public void TheNextLaunch_HasNoButton_AndHoldHandsOver()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View);
            Assert.IsFalse(AppLaunchHost.StartFirst, "a later launch: the loading screen, no button");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.Visits, out string visits) && visits == "2");
            AppLaunchHost.Hold();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "the hold hands over by itself");
        }

        [Test]
        public void StartOff_GoesHomeAtOnce_AndNewVisitor_IsAFirstRunAgain()
        {
            var off = new AppScreensSettings();
            off.start.on = false;
            AppLaunchHost.Begin(_store, off);
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "Start Off: straight home");
            Assert.IsNotNull(AppLaunchHost.State.Pages, "and the first pages run (Hello)");
            AppLaunchHost.PagesNext(false);
            AppLaunchHost.PagesNext(false);
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesVisit, out _), "Let's go ends them: remembered");

            var cleared = VisitorReset.NewVisitor(AppSaveSlices.Build(), _store, null);
            CollectionAssert.Contains(cleared.ToList(), "guidance");
            Assert.IsFalse(_store.Keys.Any(k => k.StartsWith(GuideRegistrations.Prefix)), "New visitor clears the launch's memory");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.IsTrue(AppLaunchHost.StartFirst, "a first run again");
        }

        [Test]
        public void TheScreensFamily_IsComposed_AndAFreshRecordHoldsTheDefaults()
        {
            var family = AppDocumentFamilies.Build().All.FirstOrDefault(f => f.Id == "app.screens");
            Assert.IsNotNull(family, "app.screens is a composed family");
            Assert.AreEqual("app/screens.json", family.Path);
            var fresh = new AppScreensSettings();
            Assert.IsTrue(fresh.start.on);
            Assert.AreEqual(2f, fresh.start.hold);
            Assert.AreEqual("", fresh.start.picture, "no picture: the framework's stock tile picture");
        }

        [Test]
        public void TheSheet_HoldsTheFourFormats_AndTheRootCarriesTheFormatsClasses()
        {
            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            var table = theme.ToTable();
            Assert.AreEqual(4, table.Formats.Count);
            var rules = GeneratedSheetSpec.FormatRules(table);
            var tabletP = rules.First(r => r.Selector == ".ts-app.ts-theme-default.ts-fmt-tablet-p");
            Assert.AreEqual("640px", tabletP.Declarations.First(d => d.Name == ScreenFormats.Column).Uss);
            Assert.AreEqual("1.4", tabletP.Declarations.First(d => d.Name == ScreenFormats.Type).Uss);
            var entry = rules.First(r => r.Selector.EndsWith(".ts-style-premium.ts-voice-editorial.ts-fmt-tablet-l.ts-text-m"));
            Assert.AreEqual("89.6px", entry.Declarations.First(d => d.Name == GeneratedSheetSpec.EntryTitle).Uss, "Display XL 64 x 1.4");
            var phoneL = rules.First(r => r.Selector.EndsWith(".ts-style-premium.ts-voice-editorial.ts-fmt-phone-l.ts-text-m"));
            Assert.AreEqual("54.4px", phoneL.Declarations.First(d => d.Name == GeneratedSheetSpec.EntryTitle).Uss, "a landscape phone: x .85");
            var classes = GeneratedSheetSpec.RootClasses(table, "light", null, MotionLevel.Follow, "m", true, "normal",
                ScreenFormatRule.Classes(table.Formats.First(f => f.format == ScreenFormats.TabletLandscape)));
            CollectionAssert.IsSubsetOf(new[] { "ts-fmt-tablet-l", "ts-fmt-land", "ts-fmt-wide" }, classes);
            Assert.AreEqual("ts-reduce-cut", classes.Last());
            CollectionAssert.IsEmpty(ScreenFormatRule.Problems(theme.Formats));
        }
    }
}
