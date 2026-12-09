// The Guide button's question (U-DC10; DC-22, DC-48, DC-72) on the real LivingRoom scene: the bubble over the floating Guide button, its
// chip into the panel's field, Not now, the fold, and the gates. The prints test is the round's visual walk
// (TestEvidence/Guide/udc10_<what>_<format>_<look>.png).
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class CardAskOfferSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private CardAskOfferView Offer => Panels.Offer;
        private AppUnpromptedHost _savedHost;
        private AppUnpromptedHost _host;
        private double _visitS = 400;
        private float _clock;

        [UnitySetUp]
        public IEnumerator FakeClocks()
        {
            _savedHost = AppUnprompted.Host;
            _visitS = 400;
            _host = new AppUnpromptedHost(AppUnprompted.Build(), () => _visitS, () => "udc10");
            AppUnprompted.Host = _host;
            _clock = 0f;
            Offer.Clock = () => _clock;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            AppUnprompted.Host = _savedHost;
            Offer.Clock = () => Time.unscaledTime;
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Open(string place, SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var tour = GuideTourHost.Of(Session);
            tour.UseOutput(new ManualAudioOutput());
            if (!Sheet.IsOpen || Card.ShownPoiId != place) SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Sheet.Stop == stop && Card.ShownPoiId == place, "precondition: " + place + "'s card at " + stop);
        }

        // The card opens in the visit's first minutes (no offer while it settles), then the visit is past them with the pace new
        private IEnumerator OpenQuiet(string place, SheetStopRule.Stop stop)
        {
            _visitS = 30;
            yield return Open(place, stop);
            _host.NewVisitor();
            _visitS = 400;
        }

        // The guide's panel on the card scrolls out of view: the Guide button floats (CardFlowRule.GuideFloats)
        private IEnumerator PastTheHead()
        {
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 900f);
            yield return Frames(6);
        }

        private IEnumerator UntilOffered()
        {
            for (int i = 0; i < 60 && Offer.Bubble == null; i++) yield return null;
            Assert.IsNotNull(Offer.Bubble, "the offer shows (the visit is past its first minutes); held back: " + Offer.Why);
            yield return Frames(3);
        }

        [UnityTest]
        public IEnumerator TheOffer_StandsOverTheGuideButton_SignedByAzu_WithALeadInTheChipAndNotNow()
        {
            yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
            yield return PastTheHead();
            yield return UntilOffered();
            var bubble = Offer.Bubble;
            var button = Sheet.Guide.Button;
            Assert.IsTrue(Sheet.Guide.IsShown, "precondition: the Guide button floats at Half");
            Assert.LessOrEqual(bubble.worldBound.yMax, button.worldBound.yMin + 1f, "over the button, its tail down to it");
            Assert.GreaterOrEqual(bubble.worldBound.xMin, Sheet.Layer.worldBound.xMin - 1f, "inside the card's layer");
            Assert.LessOrEqual(bubble.worldBound.xMax, Sheet.Layer.worldBound.xMax + 1f);
            Assert.AreEqual(AppWords.Get(CardStrings.Keys.MascotCalled), bubble.Who, "signed");
            Assert.IsNotEmpty(bubble.Words, "the warm lead-in");
            var chip = bubble.Q<TsChip>(CardAskOfferView.ChipName);
            Assert.IsNotNull(chip);
            Assert.AreEqual(Offer.Question, chip.Words, "the question is the chip");
            Assert.IsNotNull(bubble.Q<TsButton>(CardAskOfferView.NotNowName), "Not now");
            Assert.IsTrue(_host.State.Done.Any(d => d.StartsWith(GuideAskOfferRule.Id + ":")), "the section is remembered by the slot");
        }

        [UnityTest]
        public IEnumerator TheChip_OpensThePanel_WithTheQuestionInTheField_AndTheSlotIsTold()
        {
            yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
            yield return PastTheHead();
            yield return UntilOffered();
            string question = Offer.Question;
            yield return Tap(Offer.Bubble.Q<TsChip>(CardAskOfferView.ChipName));
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsNull(Offer.Bubble, "the offer is gone");
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel), "the panel opened");
            Assert.IsNotNull(Panels.Floating);
            Assert.AreEqual(question, Panels.Floating.AskBar.Value, "the question waits in the field");
            Assert.IsFalse(Offer.Pending);
            Assert.IsTrue(_host.State.Done.Contains(GuideAskOfferRule.Id) || _host.State.Offer.Asks >= 1, "taken: counted by the pace");
        }

        [UnityTest]
        public IEnumerator NotNow_FoldsIt_AndNeverAgainInTheSameSection()
        {
            yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
            yield return PastTheHead();
            yield return UntilOffered();
            yield return Tap(Offer.Bubble.Q<TsButton>(CardAskOfferView.NotNowName));
            Assert.IsNull(Offer.Bubble);
            _visitS += 1200;
            yield return Frames(30);
            Assert.IsNull(Offer.Bubble, "once a section, whatever the pace says");
        }

        [UnityTest]
        public IEnumerator AnUnansweredOffer_FoldsByItself_AfterEightSeconds()
        {
            yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
            yield return PastTheHead();
            yield return UntilOffered();
            _clock += GuideAskOfferRule.FoldSeconds - 1f;
            yield return Frames(3);
            Assert.IsNotNull(Offer.Bubble, "still there at seven");
            _clock += 2f;
            yield return Frames(3);
            Assert.IsNull(Offer.Bubble, "folded at eight");
        }

        [UnityTest]
        public IEnumerator NoOffer_InTheFirstMinutes_NorWithThePanelOpen()
        {
            _visitS = 30;
            yield return Open(Painting, SheetStopRule.Stop.Half);
            yield return Frames(20);
            Assert.IsNull(Offer.Bubble, "the visit's first three minutes");
            _visitS = 400;
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(20);
            Assert.IsNull(Offer.Bubble, "the panel is open");
        }

        [UnityTest]
        public IEnumerator TheOffer_GivesWayWhenThePanelOpens()
        {
            yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
            yield return PastTheHead();
            yield return UntilOffered();
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsNull(Offer.Bubble, "the panel opened by the visitor takes the place");
        }

        // ---- the visual walk (prints only; behaviour is the tests above) ----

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

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Guide", "udc10_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator Prints_TheOffer_OverTheButtonAndOverTheBar_PhoneAndTablet(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return Frames(4);
                    string tag = "_" + f.name + "_" + look;
                    yield return OpenQuiet(Painting, SheetStopRule.Stop.Half);
                    yield return PastTheHead();
                    yield return UntilOffered();
                    yield return Print("offer_button" + tag);
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    yield return OpenQuiet(Painting, SheetStopRule.Stop.Full);
                    for (int i = 0; i < 60 && Offer.Bubble == null; i++) yield return null;
                    yield return Frames(4);
                    yield return Print("offer_bar" + tag);
                    SelectionEventBus.Clear();
                    yield return Frames(4);
                }
            }
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }
    }
}
