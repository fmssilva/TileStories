using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The launch over a memory store: first run, later launch, Start Off.
    // The launch over a memory store: Start's hand-over after its hold and ready, a later launch, Start Off, New visitor, the formats' sheet.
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
        public void AFreshStore_ShowsStart_ItHandsOverAfterHoldAndReady_AndTheMemoryIsWritten()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View);
            Assert.IsTrue(AppLaunchHost.StartFirst, "a first run: the pages follow Start");
            Assert.IsFalse(_store.TryGet(GuideRegistrations.PagesVisit, out _), "precondition: the first pages not remembered yet");
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View);
            Assert.IsTrue(AppLaunchHost.State.ConsentShowing, "the metrics on, never answered: the consent's page over the wall");
            CollectionAssert.AreEqual(new[] { "pg_choose:@look", "pg_choose:@visit", "pg_hello" }, AppLaunchHost.State.Pages.Run, "the run: the look, the visit, Azu's welcome (the camera allowed)");
            Assert.IsFalse(_store.TryGet(GuideRegistrations.PagesVisit, out _), "nothing remembered before the pages end");
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesNext(false);
            AppLaunchHost.PagesNext(false);
            Assert.AreEqual(2, AppLaunchHost.State.Pages.I, "on Azu's welcome");
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesVisit, out string visit) && visit == "1", "the run ended and was remembered");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.Visits, out string visits) && visits == "1");
            Assert.AreSame(AppScreens.Router, ScreenRouter.Current, "the port lower domains read is the app's router");
        }

        [Test]
        public void StartHandsOver_OnlyAfterBothHoldAndReady_InEitherOrder()
        {
            // - ready first, then the hold
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual((false, false), (AppLaunchHost.State.StartHeld, AppLaunchHost.State.StartReady), "precondition: neither done");
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "ready alone: Start stays");
            Assert.AreEqual((false, true), (AppLaunchHost.State.StartHeld, AppLaunchHost.State.StartReady));
            AppLaunchHost.Hold();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "both done: it hands over");
            // - the hold first, then ready
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "precondition: Start again");
            AppLaunchHost.Hold();
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "the hold alone: Start stays");
            Assert.AreEqual((true, false), (AppLaunchHost.State.StartHeld, AppLaunchHost.State.StartReady));
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "both done: it hands over");
        }

        [Test]
        public void TheNextLaunch_HasNoPages_AndHoldAndReadyHandOver()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.Hold();
            AppLaunchHost.Ready();
            AppLaunchHost.Answer(false, ConsentWho.None);
            AppLaunchHost.PagesSkip();
            Assert.AreEqual(2, AppLaunchHost.State.Pages.I, "Skip on a Choose page lands on Azu's welcome");
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View);
            Assert.IsFalse(AppLaunchHost.StartFirst, "a later launch: the loading screen, no pages");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.Visits, out string visits) && visits == "2");
            AppLaunchHost.Hold();
            Assert.AreEqual(RouterRule.Start, AppScreens.Router.View, "the hold alone does not hand over");
            AppLaunchHost.Ready();
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "hold and ready hand over by themselves");
            Assert.IsNull(AppLaunchHost.State.Pages, "no pages on a later launch");
        }

        [Test]
        public void StartOff_GoesHomeAtOnce_AndNewVisitor_IsAFirstRunAgain()
        {
            var off = new AppScreensSettings();
            off.start.on = false;
            AppLaunchHost.Begin(_store, off);
            Assert.AreEqual(RouterRule.Main, AppScreens.Router.View, "Start Off: straight home");
            Assert.IsNotNull(AppLaunchHost.State.Pages, "and the first pages run (the look first)");
            Assert.AreEqual(3, AppLaunchHost.State.Pages.Run.Count, "the look, the visit, Azu's welcome");
            Assert.AreEqual("pg_choose:@look", AppLaunchHost.State.Pages.Run[0]);
            AppLaunchHost.PagesNext(false);
            AppLaunchHost.PagesNext(false);
            AppLaunchHost.PagesEntry(AppLaunchHost.EntryOwn);
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesVisit, out _), "Azu's welcome ends them: remembered");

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
            Assert.AreEqual(1.2f, fresh.start.hold);
            Assert.AreEqual("", fresh.start.picture, "no picture: the framework's stock tile picture");
        }

        // LY-03 (the Lab's themeTextRules, L3e): on a tablet every title size x 1.25 and every other size x 1.2, over the text step, app-wide;
        // a phone's factors are 1 (no rule)
        [Test]
        public void TheSheet_ScalesEverySizeOnATablet_TitlesBy125_TheRestBy12()
        {
            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            var rules = GeneratedSheetSpec.Rules(theme.ToTable());
            var m = rules.First(r => r.Selector == ".ts-app.ts-theme-default.ts-fmt-tablet-p.ts-text-m");
            Assert.AreEqual("30px", m.Declarations.First(d => d.Name == "--ts-size-title").Uss, "title 24 x 1.25");
            Assert.AreEqual("19.2px", m.Declarations.First(d => d.Name == "--ts-size-body").Uss, "body 16 x 1.2");
            var l = rules.First(r => r.Selector == ".ts-app.ts-theme-default.ts-fmt-tablet-l.ts-text-l");
            Assert.AreEqual("36px", l.Declarations.First(d => d.Name == "--ts-size-title").Uss, "title 24 x step 1.2 x 1.25");
            Assert.IsFalse(rules.Any(r => r.Selector.Contains(".ts-fmt-phone-") && r.Selector.Contains(".ts-text-") && r.Declarations.Any(d => d.Name.StartsWith("--ts-size-"))),
                "a phone's factors are 1: no rule");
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
            var entry = rules.First(r => r.Selector.EndsWith(".ts-style-glass.ts-voice-editorial.ts-fmt-tablet-l.ts-text-m"));
            Assert.AreEqual("89.6px", entry.Declarations.First(d => d.Name == GeneratedSheetSpec.EntryTitle).Uss, "Display XL 64 x 1.4");
            var phoneL = rules.First(r => r.Selector.EndsWith(".ts-style-glass.ts-voice-editorial.ts-fmt-phone-l.ts-text-m"));
            Assert.AreEqual("54.4px", phoneL.Declarations.First(d => d.Name == GeneratedSheetSpec.EntryTitle).Uss, "a landscape phone: x .85");
            var classes = GeneratedSheetSpec.RootClasses(table, "light", null, MotionLevel.Follow, "m", true, "normal",
                ScreenFormatRule.Classes(table.Formats.First(f => f.format == ScreenFormats.TabletLandscape)));
            CollectionAssert.IsSubsetOf(new[] { "ts-fmt-tablet-l", "ts-fmt-land", "ts-fmt-wide" }, classes);
            Assert.AreEqual("ts-reduce-cut", classes.Last());
            CollectionAssert.IsEmpty(ScreenFormatRule.Problems(theme.Formats));
        }
    }
}
