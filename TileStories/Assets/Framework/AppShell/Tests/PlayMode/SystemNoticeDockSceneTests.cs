// The system notices' dock and the network notice on the real scene.
// Offline docks the banner under the search, OK folds it to the mark, the mark opens it; back online shows Back online, then nothing;
// a card open shows the mark only; Start hides the dock; the dock passes taps outside its notices.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class SystemNoticeDockSceneTests : SearchSceneFixture
    {
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private static SystemNoticeDock Dock => AppNoticesHost.Current != null ? AppNoticesHost.Current.Dock : null;
        private static NetworkService Net => AppNetwork.Service;
        private static TsNotice Shown => Dock != null ? Dock.Of(NetworkNoticeView.Id) as TsNotice : null;

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        [UnitySetUp]
        public IEnumerator DockReady()
        {
            if (AppUnprompted.Host == null) AppUnprompted.Compose();
            yield return Frames();
            Assert.IsNotNull(Dock, "precondition: the dock is on the screens' notices layer");
            Assert.AreSame(Screens.NoticesLayer, Dock.parent);
        }

        [UnityTearDown]
        public IEnumerator BackOnline()
        {
            if (Net != null) Net.StandIn = null;
            SelectionEventBus.Clear();
            ThemeController.SetPartOptions(null);
            if (AppScreens.Router != null && AppScreens.Router.View != RouterRule.Main) AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            yield return Frames();
        }

        private static VisualElement SearchBar() =>
            Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Select(d => d.rootVisualElement?.Q<VisualElement>(AppNoticesHost.SearchBarName)).FirstOrDefault(b => b != null);

        [UnityTest, Category("Core")]
        public IEnumerator Offline_TheBannerDocksUnderTheSearch_OKFoldsIt_TheMarkOpensItAgain()
        {
            Net.StandIn = NetState.Offline;
            yield return Frames();
            var banner = Shown;
            Assert.IsNotNull(banner, "offline: the banner docks");
            Assert.AreEqual((false, "warn", TsIcons.Offline, true), (banner.Compact, banner.Status, banner.Icon, banner.Wide));
            Assert.AreEqual((AppWords.Get("state_offline_title"), AppWords.Get("net_off_line")), (banner.Words, banner.Sub), "the words, through AppWords");
            var search = SearchBar();
            Assert.IsNotNull(search, "precondition: the wall's search bar");
            Assert.GreaterOrEqual(banner.worldBound.yMin, search.worldBound.yMax, "under the search, never under its shadow");
            Assert.Less(banner.worldBound.yMin - search.worldBound.yMax, 24f, "docked right under it");
            Assert.AreEqual(search.worldBound.width, banner.worldBound.width, 1f, "as wide as the search");
            var ok = banner.Q<TsButton>("ok");
            Assert.GreaterOrEqual(ok.TouchHeight, 44f, "OK is a 44 pt target (36 seen, its touch area 44)");
            CollectionAssert.Contains(AppUnprompted.Host.State.Notices, NetworkNoticeView.Id, "the slot host was told");
            Assert.IsFalse(AppUnprompted.Host.May("pack.offer"), "an offer waits behind the banner");

            yield return CardTestInput.Tap(ok.panel, ok.worldBound.center);
            yield return Frames();
            var mark = Shown;
            Assert.AreEqual((NetNotice.Mark, true, AppWords.Get("net_mark")), (Net.Notice, mark.Compact, mark.Words), "OK folds it to the mark");
            Assert.GreaterOrEqual(mark.worldBound.height, 44f, "the mark is a 44 pt target");
            CollectionAssert.Contains(AppUnprompted.Host.State.Marks, NetworkNoticeView.Id);
            Assert.IsTrue(AppUnprompted.Host.May("pack.offer"), "a mark never holds the slot");

            yield return CardTestInput.Tap(mark.panel, mark.worldBound.center);
            yield return Frames();
            Assert.AreEqual((NetNotice.Banner, false), (Net.Notice, Shown.Compact), "the mark opens the banner again");
        }

        [UnityTest]
        public IEnumerator BackOnline_ShowsInTheMarksPlace_ThenNothing()
        {
            Net.SlowWaitS = 1;
            Net.StandIn = NetState.Offline;
            yield return Frames();
            Net.Tap();
            yield return Frames();
            Assert.IsTrue(Shown.Compact, "precondition: the mark");
            Net.StandIn = NetState.Wifi;
            yield return Frames();
            Assert.AreEqual((AppWords.Get("net_back"), "ok", "check", ""), (Shown.Words, Shown.Status, Shown.Icon, Shown.Sub), "Back online, nothing sent");
            CollectionAssert.AreEqual(new[] { NetworkNoticeView.Id }, Dock.Ids, "in the mark's place: one notice");
            yield return new WaitForSecondsRealtime(0.9f);
            yield return Frames();
            Assert.IsNull(Shown, "then nothing");
            CollectionAssert.IsEmpty(AppUnprompted.Host.State.Notices.Concat(AppUnprompted.Host.State.Marks).ToList(), "the slot host was told it left");
        }

        [UnityTest]
        public IEnumerator ACardOpen_ShowsTheMarkOnly()
        {
            SelectionEventBus.Select("painting");
            for (int i = 0; i < 120 && !AppNetworkHost.CardOpen(); i++) yield return null;
            Assert.IsTrue(AppNetworkHost.CardOpen(), "precondition: the card is open");
            Net.StandIn = NetState.Offline;
            yield return Frames();
            Assert.AreEqual((NetNotice.Mark, true), (Net.Notice, Shown.Compact), "the card shows its own offline state: the dock the mark only");
        }

        [UnityTest]
        public IEnumerator StartHidesTheDock_AndTheDockPassesTapsOutsideItsNotices()
        {
            Net.StandIn = NetState.Offline;
            yield return Frames();
            Net.Tap();
            yield return Frames();
            var mark = Shown;
            Assert.AreEqual((PickingMode.Ignore, PickingMode.Ignore), (Screens.NoticesLayer.pickingMode, Dock.pickingMode), "the layer and the dock pick nothing");
            var beside = new Vector2(mark.worldBound.xMax + 40f, mark.worldBound.center.y);
            var picked = mark.panel.Pick(beside);
            Assert.IsFalse(picked != null && (picked == Dock || Dock.Contains(picked) || picked == Screens.NoticesLayer), "a tap beside the mark goes past the dock");
            var own = mark.panel.Pick(mark.worldBound.center);
            Assert.IsTrue(own == mark || mark.Contains(own), "the mark takes its own tap");

            AppScreens.Router.Go(RouterRule.Start, RouterRule.Closed, true);
            yield return Frames();
            Assert.AreEqual(DisplayStyle.None, Dock.resolvedStyle.display, "Start covers the dock");
            AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
            yield return Frames();
            Assert.AreEqual(DisplayStyle.Flex, Dock.resolvedStyle.display, "back on the wall it shows");
        }

        [UnityTest]
        public IEnumerator TheThreeLooks_InEveryStyleAndMode_WearTheOneGlass_EachItsOwnShape()
        {
            Net.StandIn = NetState.Offline;
            yield return Frames();
            foreach (string style in new[] { "premium", "playful" })
                foreach (string mode in new[] { "light", "dark" })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    foreach (string look in TsNotice.Looks)
                    {
                        ThemeController.SetPartOption(KitOptions.Notice.Name, look);
                        yield return Frames();
                        var plate = Shown;
                        string at = style + " " + mode + " " + look;
                        Assert.IsTrue(plate.ClassListContains("ts-message--notice-" + look), at + ": the look's class (redrawn at once)");
                        var frame = plate.Q<TsRoughFrame>(className: TsParts.FrameClass);
                        bool hand = frame != null && frame.resolvedStyle.display == DisplayStyle.Flex && frame.Spec != null && frame.Spec.Shape != null;
                        var vol = plate.Q<TsVolume>();
                        var bg = hand && frame.Spec.Face.a > 0.05f ? frame.Spec.Face : vol != null ? vol.FaceColour : plate.resolvedStyle.backgroundColor;
                        Color glass = default, ground = default;
                        Assert.IsTrue(ThemeController.TryResolverFor(plate, out var theme) && SurfaceRule.TryGlass(theme, SurfaceRule.Inverse, out glass) && theme.TryColour("--ts-sheet-open", out ground), at + ": the look's tokens resolve");
                        Assert.Less(Vector4.Distance(glass, bg), 0.02f, at + (hand ? ": the hand frame's face" : ": the plate") + " wears the one glass in the inverse tint (--ts-surf-tone-inverse at --ts-surf-glass-a, U-KIT-ONE-LOOK): " + bg);
                        var words = plate.Query<TextElement>().ToList().FirstOrDefault(t => !string.IsNullOrEmpty(t.text) && t.resolvedStyle.display == DisplayStyle.Flex);
                        Assert.IsNotNull(words, at + ": the notice's words");
                        Assert.GreaterOrEqual(Contrast(words.resolvedStyle.color, Color.Lerp(ground, bg, bg.a)), 4.5f, at + ": the words read on the plate over the paper ground (AA)");
                        var icon = plate.Q<TsStatusDot>() as VisualElement ?? plate.Q<VisualElement>("icon");
                        Assert.AreEqual(look == "edge", plate.Q("strip").resolvedStyle.display == DisplayStyle.Flex && plate.Q("strip").Q<TsVolume>() != null, at + ": the edge strip (a level-1 face in the state hue, not the retired border) only on Edge strip");
                        var iconVol = icon.Q<TsVolume>();
                        Assert.AreEqual(look != "edge", icon.resolvedStyle.display == DisplayStyle.Flex && (iconVol != null ? iconVol.FaceColour.a : icon.resolvedStyle.backgroundColor.a) > 0.5f, at + ": the icon's disc or tile");
                        if (look == "disc") Assert.GreaterOrEqual(icon.resolvedStyle.borderTopLeftRadius * 2f, icon.resolvedStyle.width - 1f, at + ": a round disc");
                    }
                }
        }

        private static float Contrast(Color a, Color b)
        {
            float L(Color c) => 0.2126f * c.linear.r + 0.7152f * c.linear.g + 0.0722f * c.linear.b;
            float x = L(a), y = L(b);
            return (Mathf.Max(x, y) + 0.05f) / (Mathf.Min(x, y) + 0.05f);
        }
    }
}
