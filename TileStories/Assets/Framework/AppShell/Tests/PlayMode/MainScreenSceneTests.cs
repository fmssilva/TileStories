// The main AR screen's chrome on the real LivingRoom scene, through real taps.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class MainScreenSceneTests : SearchSceneFixture
    {
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            GuideTourHost.Of(Session).Runner?.Stop();
            AppLaunchHost.UseWallPhoto(false);
            Main.ArPop.Fold();
            EffectDirector.Of(Session).Use(new WallLifeDocument());
            foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            yield return Frames();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e);
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        private static Button BarButton(string key)
        {
            int i = Main.Bar.Items.ToList().FindIndex(it => it.Button.tooltip == AppWords.Get(Word(key)));
            Assert.GreaterOrEqual(i, 0, key + " stands in the bar");
            return Main.Bar.Items[i].Button;
        }

        private static string Word(string key) => AppActions.Current.Find(key).Word;

        [UnityTest]
        public IEnumerator TheBar_ExploreStarYou_OpensNeutral_TheStarLit_ChosenOnlyWhileItsPanelIsOpen_EachTapDoesItsAction()
        {
            yield return Frames(6);
            Assert.IsNotNull(Main, "the boot added the chrome");
            Assert.IsTrue(Main.BarShown, "the wall's home shows the bar");
            Assert.AreEqual(3, Main.Bar.Items.Count, "Explore, the star, You");
            Assert.AreEqual(-1, Main.Bar.ChosenIndex, "the bar opens neutral: nothing is chosen");
            Assert.AreEqual(1, Main.Bar.HighlightIndex, "the star is the lit middle");
            Assert.IsTrue(Main.Bar.HighlightShown, "the lit disc is drawn");
            Assert.IsFalse(Main.Bar.HighlightChosen, "lit is not chosen");
            Assert.AreEqual(AppWords.Get("main_bar_guide"), Main.Bar.Items[1].Label.text, "NB-100: the star says Guide");

            yield return Tap(BarButton(GuideActions.Panel));
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel) && Main.PanelShown, "the star opens the guide's panel");
            yield return Frames(2);
            Assert.AreEqual(1, Main.Bar.ChosenIndex, "its page is open: the star is chosen, a ring on its light");
            Assert.IsTrue(Main.Bar.HighlightChosen);
            Assert.IsTrue(Main.BarShown, "the bar stays under the panel");
            yield return Tap(BarButton(GuideActions.Panel));
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel) || Main.PanelShown, "a second tap closes it");
            yield return Frames(2);
            Assert.AreEqual(-1, Main.Bar.ChosenIndex, "closed: neutral again");
            Assert.AreEqual(1, Main.Bar.HighlightIndex, "the star stays lit");

            yield return Tap(BarButton(AppShellActions.Explore));
            Assert.AreEqual(RouterRule.Explore, Router.View, "Explore opens");
            Assert.IsFalse(Main.BarShown, "no bar over Explore");
            Router.Back();
            yield return Frames();
            Assert.AreEqual(RouterRule.Main, Router.View);
            Assert.IsTrue(Main.BarShown, "Back: the bar again");

            yield return Tap(BarButton(AppShellActions.You));
            Assert.AreEqual(RouterRule.You, Router.View, "You opens");
            Router.Back();
            yield return Frames();
            Assert.AreEqual(RouterRule.Main, Router.View);
        }

        [UnityTest]
        public IEnumerator TheTopLine_TheGearOpensSettings_TheChromeAndTopHide_TheFieldsFiltersTool()
        {
            yield return Frames(6);
            CollectionAssert.AreEqual(new[] { "main-top-settings", "main-top-arstatus" }, Main.TopButtons.Select(b => b.name), "the gear, then the AR button");
            Assert.AreSame(Host.TopTrailing, Main.TopButtons[0].parent, "beside the search field");
            Assert.IsTrue(Host.TopShown);

            yield return Tap(Host.SearchBar.FiltersButton);
            Assert.IsTrue(Host.Tray.IsOpen, "the filters tool opens the tray");
            Host.Tray.SetOpen(false);
            Host.SearchBar.SetFilterCount(2);
            Assert.IsTrue(Host.SearchBar.FiltersOn, "the tool is on while a filter is");
            Host.SearchBar.SetFilterCount(0);
            Assert.IsFalse(Host.SearchBar.FiltersOn);
            yield return Frames();

            yield return Tap(Main.TopButtons[0]);
            Assert.IsTrue(Router.IsOpen(AppShellActions.Settings), "the gear opens Settings");
            Assert.IsFalse(Main.BarShown, "Settings covers the bar");
            Assert.IsFalse(Host.TopShown, "and the top line");
            Router.Close(AppShellActions.Settings);
            yield return Frames();
            Assert.IsTrue(Main.BarShown && Host.TopShown, "closed: both again");
        }

        [UnityTest]
        // U-DC8 (Q1): the panel's old "Start the tour" row is its head now (GuidePanelView: Avatar + "Tap and I'll show you ...")
        public IEnumerator ThePanelsHead_StartsTheTour_ClosesThePanel_TheBarStepsAside()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var tour = GuideTourHost.Of(Session);
            tour.UseOutput(new ManualAudioOutput());
            tour.Voice.Secrets = () => new MemorySecretStore();
            yield return Frames(3);
            Router.Open(GuideActions.Panel);
            yield return Frames();
            Assert.IsNull(Main.Panel.Q<TsListRow>("guide-panel-row-" + GuideActions.Tour), "no tour row: the head starts it");
            yield return Tap(Main.Panel.Avatar);
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel), "the head closes the panel");
            Assert.IsTrue(tour.Runner?.Playing == true, "the tour plays");
            Assert.IsFalse(Main.BarShown, "no bar while the tour plays");
        }
        private static IEnumerator Folded()
        {
            float until = Time.realtimeSinceStartup + 12f;
            while (Main.ArPop.Open && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsFalse(Main.ArPop.Open, "the pop went back into the button (state " + Main.ArPop.StateId + ", asked " + Main.ArPop.Asked + ", bar " + Main.BarShown + ", mini " + (Object.FindFirstObjectByType<TileStories.Card.PoiCardHost>()?.Mini?.Shown) + ")");
        }

        private static VisualElement PanelRow(string key) => Main.ArPop.View.Panel?.Q<TsListRow>("ar-row-" + key);

        [UnityTest]
        public IEnumerator TheArButton_OpensTheStatusPanel_CloseAndSecondTapFold_PhotoAndBack_SettingsRow()
        {
            yield return Frames(6);
            var pop = Main.ArPop;
            var ar = Main.TopButtons.First(b => b.name == "main-top-arstatus");
            yield return Folded();

            yield return Tap(ar);
            Assert.IsTrue(pop.Open && pop.Asked, "a tap opens the pop");
            Assert.IsNotNull(pop.View.Panel, "the AR status panel");
            Assert.IsTrue(pop.Button.Strong, "the button shows it is open");
            Assert.IsNotNull(PanelRow("ar_row_cam"), "the camera row");
            Assert.IsNotNull(PanelRow("ar_row_track"), "the tracking row");
            yield return Frames(30);
            yield return Tap(pop.View.Panel.Q<TsIconButton>("ar-close"));
            yield return Folded();
            Assert.IsFalse(pop.Button.Strong, "closed: the button plain again");

            yield return Tap(ar);
            Assert.IsTrue(pop.Open);
            yield return Frames(30);
            yield return Tap(ar);
            yield return Folded();

            yield return Tap(ar);
            yield return Frames(30);
            yield return Tap(PanelRow(ArStatusRule.ActPhoto));
            Assert.IsTrue(AppLaunchHost.OwnPhoto, "Use the wall photo: the flat wall");
            yield return Folded();
            yield return Tap(ar);
            yield return Frames(30);
            Assert.IsNull(PanelRow(ArStatusRule.ActPhoto), "no photo row on the photo");
            yield return Tap(PanelRow(ArStatusRule.ActLive));
            Assert.IsFalse(AppLaunchHost.OwnPhoto, "Back to AR");
            yield return Folded();

            yield return Tap(ar);
            yield return Frames(30);
            yield return Tap(PanelRow(ArStatusRule.ActSettings));
            Assert.IsTrue(Router.IsOpen(AppShellActions.Settings), "the settings row opens Settings");
            Router.Close(AppShellActions.Settings);
            yield return Folded();
        }
    }
}
