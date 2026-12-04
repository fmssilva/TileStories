using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the two modes and the Aa button on the REAL LivingRoomScene (_3.3 P4.4b), with real input and the test's own visitor
    // store (never the developer's saved state): the app opens light by default; a real tap on Aa then on Dark re-colours every screen
    // by its mode class WITHOUT rebuilding the card (the same views, the same stop, the same scroll); the pick is the visitor's
    // profile's (one for the app) and wins over the mode a visitor starts on (app/design.json's theme.mode), which a live edit moves
    // while no pick is saved; Follow the phone shows the device's own; the researcher's Adaptive Off ignores the pick.
    [Category("Card")]
    public class PoiCardThemeSceneTests : SearchSceneFixture
    {
        private PoiCardSheetView Sheet => Card.Sheet;

        [UnityTearDown]
        public IEnumerator RestoreTheMode()
        {
            ThemeController.SetMode("");
            yield return null;
        }

        private void UseMemoryState() => Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);

        private IEnumerator OpenFull(string poiId)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - Sheet.Stops.Full) > 0.5f; frame++) yield return null;
        }

        // Every UIDocument root of the scene carries this mode's class and no other
        private static void AssertEveryScreenIn(string mode)
        {
            var roots = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Select(d => d.rootVisualElement).Where(r => r != null).ToList();
            Assert.GreaterOrEqual(roots.Count, 3, "precondition: the card, search and zoom screens");
            foreach (var root in roots.Where(r => r.ClassListContains(ThemeController.AppClass)))
                foreach (string m in CardOptions.Modes)
                    Assert.AreEqual(m == mode, root.ClassListContains(ThemeController.ModeClassPrefix + m), "a screen's root in " + mode + ": " + root.name);
        }

        private const string OpenGround = "--ts-sheet-open";

        [Category("Core")]
        [UnityTest]
        public IEnumerator TheAppOpensLight_ARealTapOnDark_RecoloursWithoutARebuild_TheScrollKept_AndThePickIsRemembered()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            AssertEveryScreenIn(CardOptions.ModeLight);
            Color lightSurface = default, darkSurface = default;
            // - the Open look (the default): the blocks lie open on the stack's own ground
            Assert.IsTrue(ThemeController.TryResolverFor(Sheet.Stack.Scroll, out var light) && light.TryColour(OpenGround, out lightSurface), "precondition: under the theme");
            var slot = Sheet.Root.Q(className: BlockStackView.OpenStackClass);
            Assert.IsNotNull(slot, "precondition: the card shows the Open look");
            Assert.AreEqual(lightSurface, slot.resolvedStyle.backgroundColor, "precondition: the open ground in the light colour");

            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 900f);
            yield return CardTestInput.Settle();
            float scrolled = Sheet.Stack.Scroll.scrollOffset.y;
            Assert.Greater(scrolled, 100f, "precondition: the stack really scrolls");
            var viewsBefore = Sheet.Stack.BoundViews.ToList();

            var aa = Sheet.SettingsButton;
            yield return CardTestInput.Tap(aa.panel, aa.worldBound.center);
            yield return null;
            Assert.AreEqual(PoiCardSheetView.SettingsKey, Sheet.Overlay.OpenKey, "a real tap on Aa opened the settings");
            var dark = Sheet.Settings.Choice(CardOptions.ModeDark);
            yield return CardTestInput.Tap(dark.panel, dark.worldBound.center);
            yield return CardTestInput.Settle();

            AssertEveryScreenIn(CardOptions.ModeDark);
            Assert.IsTrue(ThemeController.TryResolverFor(Sheet.Stack.Scroll, out var darkTheme) && darkTheme.TryColour(OpenGround, out darkSurface), "under the dark theme");
            Assert.AreEqual(darkSurface, slot.resolvedStyle.backgroundColor, "the same ground re-coloured to the dark one");
            Assert.AreNotEqual(lightSurface, darkSurface);
            CollectionAssert.AreEqual(viewsBefore, Sheet.Stack.BoundViews.ToList(), "nothing was rebuilt: the very same views");
            Assert.AreEqual(scrolled, Sheet.Stack.Scroll.scrollOffset.y, 0.5f, "the scroll stayed where the reader was");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "and the stop");
            Assert.AreEqual(PoiCardSheetView.SettingsKey, Sheet.Overlay.OpenKey, "the settings stay open to show the change");
            Assert.IsTrue(dark.ClassListContains(CardVisitorSettingsView.ChosenClass), "Dark is marked now");
            Assert.AreEqual(CardOptions.ModeDark, AppProfile.Service.Profile.mode, "the pick is the visitor's profile's mode");
            Assert.AreEqual(CardOptions.ModeDark, DeviceStateStore.Current.TryGet(ProfileService.Key(ProfileService.Mode), out string kept) ? kept : "",
                "kept in the profile slice of the visitor's store");

            // - a new card keeps the visitor's mode, and the pick wins over the wall's Default Mode
            Sheet.Overlay.Close();
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            StartOn(AppThemePicks.ModeLight);
            yield return OpenFull("painting");
            AssertEveryScreenIn(CardOptions.ModeDark);

            // - New visitor: the pick goes with the profile, the app is back on the mode a visitor starts on
            TileStories.AppShell.AppStudy.NewVisitor();
            yield return CardTestInput.Settle();
            Assert.IsFalse(DeviceStateStore.Current.TryGet(ProfileService.Key(ProfileService.Mode), out _), "New visitor cleared the pick");
            AssertEveryScreenIn(CardOptions.ModeLight);
        }

        // Push the mode a visitor starts on, as the POI Editor's live push does (the design applier)
        private void StartOn(string mode)
        {
            var design = new TileStories.Services.AppDesignSettings();
            design.theme.mode = mode;
            TileStories.AppShell.AppDesignHost.Apply(design);
        }

        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator TheWallsDefaultMode_MovesTheAppLive_WhileTheVisitorPickedNone()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            foreach (string mode in new[] { CardOptions.ModeDark, CardOptions.ModeLight })
            {
                StartOn(mode);
                yield return CardTestInput.Settle(0.3f);
                AssertEveryScreenIn(mode);
            }
        }

        [UnityTest]
        public IEnumerator FollowThePhone_ShowsTheDevicesMode_AndAdaptiveOff_IgnoresTheVisitorsPick()
        {
            yield return OpenFull("lamp");
            var device = AppProfile.Device as StandInDeviceAppearance;
            Assert.IsNotNull(device, "precondition: the Editor's stand-in device");
            string deviceMode = device.Mode;
            bool adaptive = AppMetrics.Session.Adaptation;
            try
            {
                device.Mode = CardOptions.ModeDark;
                StartOn(AppThemePicks.ModeFollow);
                yield return CardTestInput.Settle(0.3f);
                AssertEveryScreenIn(CardOptions.ModeDark);
                device.Mode = CardOptions.ModeLight;
                AppProfile.Service.Refresh();
                yield return null;
                AssertEveryScreenIn(CardOptions.ModeLight);

                StartOn(AppThemePicks.ModeLight);
                AppProfile.Service.Set(ProfileService.Mode, CardOptions.ModeDark, "settings");
                yield return null;
                AssertEveryScreenIn(CardOptions.ModeDark);
                AppMetrics.Session.Adaptation = false;
                yield return null;
                AssertEveryScreenIn(CardOptions.ModeLight);
                Assert.AreEqual(CardOptions.ModeDark, AppProfile.Service.Stored().mode, "the pick is stored, only ignored");
                AppMetrics.Session.Adaptation = true;
                yield return null;
                AssertEveryScreenIn(CardOptions.ModeDark);
            }
            finally
            {
                device.Mode = deviceMode;
                AppMetrics.Session.Adaptation = adaptive;
                StartOn(AppThemePicks.ModeLight);
            }
        }
    }
}
