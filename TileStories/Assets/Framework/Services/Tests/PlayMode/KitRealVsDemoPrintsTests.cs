// U-KIT-REAL-VS-DEMO prints: the kit parts where the real app shows them.
// LivingRoom at 390x844, 1x through ScreenPrint, 4 looks; the screens U-KIT-GLASS-SEEN's real-app walk does not print.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Services")]
    public class KitRealVsDemoPrintsTests : SearchSceneFixture
    {
        private const string Folder = "rounds/U-KIT-REAL-VS-DEMO/app", Painting = "painting";

        private static readonly (string Style, string Mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (AppNetwork.Service != null) AppNetwork.Service.StandIn = null;
            Host.SetQuery("");
            if (Session != null && MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            OnTap.Close(false);
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                Router.ClosePath();
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main);
            }
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            Look("premium", "light");
            yield return CardTestInput.Settle(0.3f);
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return Frames(6);
            float until = Time.realtimeSinceStartup + 12f;
            while (Main.ArPop.Open && Time.realtimeSinceStartup < until) yield return null;
            yield return CardTestInput.Settle(0.6f);
        }

        private IEnumerator OpenCard(SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        private static IEnumerator Print(string name, string look)
        {
            yield return CardTestInput.EffectsDone();
            yield return ScreenPrint.Save(Folder, name + "_" + look + ".png", 0.5f);
        }

        private void CloseAll()
        {
            if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            Router.ClosePath();
            SelectionEventBus.Clear();
            if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main);
        }

        [UnityTest, Explicit("prints: U-KIT-REAL-VS-DEMO"), Timeout(1800000)]
        public IEnumerator Prints_TheRealApp_ScreensTheGlassWalkMisses_FourLooks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (var (style, mode) in Looks)
                {
                    yield return FlatWall();
                    string look = Look(style, mode);
                    yield return CardTestInput.Settle(0.5f);

                    Host.SetQuery("pal");
                    yield return Frames(10);
                    yield return Print("search_results", look);
                    Host.SetQuery("");
                    yield return Frames(6);

                    AppNetwork.Service.StandIn = NetState.Offline;
                    yield return Frames(6);
                    yield return Print("notice_offline", look);
                    AppNetwork.Service.StandIn = null;
                    yield return Frames(6);

                    var ar = Main.TopButtons.FirstOrDefault(b => b.name == "main-top-arstatus");
                    if (ar != null && ar.worldBound.height > 0f)
                    {
                        yield return CardTestInput.Tap(ar.panel, ar.worldBound.center);
                        yield return Frames(30);
                        yield return Print("arpanel", look);
                        var close = Main.ArPop.View.Panel.Q<TsIconButton>("ar-close");
                        if (close != null) yield return CardTestInput.Tap(close.panel, close.worldBound.center);
                        yield return FlatWall();
                    }

                    Router.Open(AppShellActions.Settings);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("settings", look);
                    Router.Close(AppShellActions.Settings);
                    yield return Frames(6);

                    Router.Go(RouterRule.Explore);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("explore", look);
                    Router.Go(RouterRule.Main);
                    yield return CardTestInput.Settle(0.4f);

                    yield return OpenCard(SheetStopRule.Stop.Peek);
                    yield return Print("card_peek", look);
                    yield return OpenCard(SheetStopRule.Stop.Full);
                    Sheet.Stack.Scroll.scrollOffset += new Vector2(0f, 300f);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("card_full_scrolled", look);

                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("guide_over_card", look);
                    Router.Close(GuideActions.Panel);
                    yield return Frames(6);

                    var set = Card.MediaSetOf(MediaSet.PlacePrefix + Painting);
                    var item = set.Items.FirstOrDefault(r => r.kind != MediaRecordKinds.Animation);
                    Assert.IsNotNull(item, "the painting has a media item");
                    Assert.IsTrue(Card.OpenMedia(set, item.id, null), "the card opens the item page");
                    yield return CardTestInput.Settle(1f);
                    yield return Print("media_item", look);
                    CloseAll();
                    yield return CardTestInput.Settle(0.5f);
                }
        }
    }
}
