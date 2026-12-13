// The guide's panel in its three places (U-DC8) on the real LivingRoom scene, through real taps: after the card's hero, floating from the
// button over the card, over the Mini. The prints test is the round's visual walk (TestEvidence/Guide/udc8_<what>_<format>_<look>.png).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // - on the card (DC-19, DC-40, DC-44): the panel right after the hero, its head (Avatar L + "Tap and I'll show you <place>" + minutes),
    //   the place's questions; no floating Guide while that head shows; scrolled past it, the Guide floats
    // - floating (DC-20, DC-43): the floating Guide or the bar's Guide item open the panel over the card's foot, the card staying put; the
    //   bar's item with the card's panel in view only puts the visitor in the field
    // - over the Mini (DC-20, DC-45): with no tour the Mini shows the Avatar button; a tap opens the panel over the Mini for its place
    [Category("AppShell")]
    public class GuidePanelPlacesTests : SearchSceneFixture
    {
        private const string Painting = "painting", Poor = "lamp_military";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Runner?.Stop();
            if (Session?.Config?.guide != null) Session.Config.guide.ask = new AskSettings();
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

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        private IEnumerator Open(string place, SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != place) SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Sheet.Stop == stop && Card.ShownPoiId == place, "precondition: " + place + "'s card at " + stop);
        }

        private IEnumerator ScrollPastThePanel()
        {
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Panels.OnCard.worldBound.yMax - Sheet.Stack.Scroll.contentViewport.worldBound.yMin + 400f);
            yield return Frames(6);
        }

        private static bool Focused(TsField field)
        {
            var f = field.panel?.focusController?.focusedElement as VisualElement;
            return f != null && (f == field.Input || field.Input.Contains(f) || field.Contains(f));
        }

        [UnityTest]
        public IEnumerator OnTheCard_ThePanelFollowsTheHero_NoFloatingGuideWhileItsHeadShows_ScrolledPastTheGuideFloats()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            var panel = Panels.OnCard;
            Assert.AreSame(panel, Sheet.HeroPiece, "the card's hero piece is the guide's panel");
            var content = Sheet.Stack.Scroll.contentContainer;
            Assert.AreEqual(content.IndexOf(Sheet.Stack.HeaderView.HeroPart) + 1, content.IndexOf(panel), "right after the hero");
            Assert.IsTrue(Sheet.Root.ClassListContains(PoiCardSheetView.PieceOverHeroClass), "over the hero's foot by default");
            Assert.Less(panel.worldBound.yMin, Sheet.Stack.HeaderView.HeroPart.worldBound.yMax, "it rises over the hero's foot");
            Assert.AreEqual(AvatarBadgeRule.L, panel.Avatar.Size, "the Avatar L in its head");
            StringAssert.Contains(PlaceText.Name(Session.Config.pois.First(p => p.id == Painting)), panel.Line.text, "the head names the place");
            Assert.IsNull(panel.Close, "no Down on the card");
            Assert.That(panel.AskChips.Count, Is.InRange(1, 3), "the place's questions");
            Assert.AreEqual(DisplayStyle.Flex, panel.AskBar.resolvedStyle.display, "the ask field");
            Assert.IsTrue(Sheet.HeroPieceHeadInView, "its head in view: head " + panel.Head.worldBound + ", view " + Sheet.Stack.Scroll.contentViewport.worldBound
                + ", hero " + Sheet.Stack.HeaderView.HeroPart.worldBound + ", sheet " + Sheet.Root.worldBound);
            Assert.IsFalse(Sheet.Guide.IsShown, "DC-44: no floating Guide while the panel's head shows");

            yield return ScrollPastThePanel();
            Assert.IsFalse(Sheet.HeroPieceHeadInView, "scrolled past the head");
            Assert.IsTrue(Sheet.Guide.IsShown, "the Guide floats once the head has gone");

            Session.Config.guide.ask.card_panel = AskOptions.Hidden;
            yield return Frames(3);
            Assert.IsNull(Sheet.HeroPiece, "4.3 The guide's panel: Hidden takes it away");
            Assert.IsFalse(Sheet.Root.ClassListContains(PoiCardSheetView.PieceOverHeroClass));
        }

        // DC-324, DC-325 (mockups dc-01 / r01 and dc-03 / k01, the run's 390 x 844 phone): the hero follows the stop -- at Half its head
        // peeks at the half sheet's foot as before, at Full it rests at ~388 pt from the screen's top; scrolled, a change of stop keeps
        // what the visitor reads where it was (the hero's new height lands at once, the scroll moves with it)
        [UnityTest]
        public IEnumerator OnTheCard_TheHeroFollowsTheStop_TheHeadAt388AtFull_ScrolledTheReadingPlaceStays()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            var panel = Panels.OnCard;
            Assert.AreSame(panel, Sheet.HeroPiece, "precondition: the guide's panel after the hero");
            Rect view = Sheet.Stack.Scroll.contentViewport.worldBound;
            float halfHead = panel.worldBound.yMin - Sheet.Root.worldBound.yMin;
            Assert.IsTrue(Sheet.HeroPieceHeadInView, "Half: its head peeks (DC-125)");
            Assert.That(halfHead, Is.InRange(view.height * 0.6f, view.height - 40f), "Half: the head near the half sheet's foot, at " + halfHead + " of " + view.height);

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(4);
            Assert.AreEqual(0f, Sheet.Stack.Scroll.scrollOffset.y, 0.5f, "precondition: at the card's top");
            float fullHead = panel.worldBound.yMin - Sheet.Root.worldBound.yMin;
            Debug.Log("[U-DC27] head y Half " + halfHead + " (sheet top " + Sheet.Root.worldBound.yMin + "), Full " + fullHead + ", hero " + Sheet.Stack.HeaderView.HeroPart.worldBound);
            Assert.AreEqual(388f, fullHead, 4f, "Full: the head where the mockup has it (DC-324)");
            Assert.IsTrue(Sheet.HeroPieceHeadInView, "...in view");

            // - scrolled at Full, then down to Half: the panel (what is read) stays at the same place in the sheet
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 600f);
            yield return Frames(6);
            float before = panel.worldBound.yMin - Sheet.Root.worldBound.yMin;
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(4);
            Assert.Greater(Sheet.Stack.Scroll.scrollOffset.y, 0f, "precondition: still scrolled");
            Assert.AreEqual(before, panel.worldBound.yMin - Sheet.Root.worldBound.yMin, 1f, "the reading place stays: the scroll moved with the hero");
        }

        // DC-283, LY2-36: the rest panel's questions stand whole -- the first, then the shortest that fit; a hidden one would not have fitted
        [UnityTest]
        public IEnumerator OnTheCard_TheRestPanelShowsWholeQuestions_TheFirstThenTheShortestThatFit()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            yield return Frames(4);
            var panel = Panels.OnCard;
            var all = panel.AskChips;
            var shown = all.Where(c => c.resolvedStyle.visibility == Visibility.Visible).ToList();
            Assert.GreaterOrEqual(shown.Count, 1, "the first always stands");
            Assert.AreSame(all[0], shown[0], "the question for the block in view is first");
            float room = panel.Chips.worldBound.xMax;
            foreach (var c in shown.Skip(1)) Assert.LessOrEqual(c.worldBound.xMax, room + 0.5f, "a shown question is whole, never cut");
            for (int i = 2; i < shown.Count; i++)
                Assert.LessOrEqual(shown[i - 1].layout.width, shown[i].layout.width + 0.5f, "after the first, the shorter first");
            float gap = shown[0].resolvedStyle.marginRight;
            float used = shown.Sum(c => c.layout.width + gap);
            if (shown.Count < Session.Config.guide.ask.questions_shown)
                foreach (var hidden in all.Except(shown))
                    Assert.Greater(used + hidden.layout.width, panel.Chips.contentRect.width + 0.5f, "a hidden question would not have fitted whole");
        }

        [UnityTest]
        public IEnumerator Floating_TheFloatingGuideOpensThePanelOverTheCard_TheCardStaysPut_DownClosesIt()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            yield return ScrollPastThePanel();
            Assert.IsTrue(Sheet.Guide.IsShown, "precondition: the floating Guide");
            var stop = Sheet.Stop;
            var offset = Sheet.Stack.Scroll.scrollOffset;
            var sheetTop = Sheet.Root.worldBound.yMin;

            yield return Tap(Sheet.Guide.Button);
            yield return Frames(6);
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel), "a tap opened the guide's panel");
            var floating = Panels.Floating;
            Assert.IsNotNull(floating, "it floats over the card");
            Assert.AreSame(Sheet.Layer, floating.parent, "in the card's layer");
            Assert.AreEqual(stop, Sheet.Stop, "the card stays at its stop");
            Assert.AreEqual(offset.y, Sheet.Stack.Scroll.scrollOffset.y, 1f, "...and where it was read");
            Assert.AreEqual(sheetTop, Sheet.Root.worldBound.yMin, 1f);
            Assert.IsFalse(Main.PanelShown, "the main chrome's panel stays away while the card is up");
            yield return CardTestInput.EffectsDone();
            var screen = Sheet.Layer.panel.visualTree.worldBound;
            Assert.LessOrEqual(floating.worldBound.yMax, screen.yMax + 0.5f, "wholly on the screen");
            Assert.Greater(floating.worldBound.center.y, screen.height * 0.5f, "low, over the card's foot");
            Assert.IsNotNull(floating.Close, "Down in its head");

            yield return Tap(floating.Close);
            yield return CardTestInput.EffectsDone();
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel), "Down closes it");
            Assert.IsNull(Panels.Floating);
        }

        [UnityTest]
        public IEnumerator AtFull_TheBarsGuideItem_FocusesTheFieldWhileThePanelShows_ElseOpensItFloating()
        {
            yield return Open(Painting, SheetStopRule.Stop.Full);
            var bar = Sheet.Slots.Bar;
            Assert.IsNotNull(bar, "precondition: the bar at Full");
            Assert.AreEqual(CardNavBarSettings.GuideAction, bar.Actions[0].Action, "precondition: the bar's Guide item");
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(4);
            Assert.IsTrue(Sheet.HeroPieceHeadInView, "precondition: the card's panel in view");

            yield return Tap(bar.Drawing.Items[0].Button);
            Assert.IsTrue(Focused(Panels.OnCard.AskBar), "DC-43: the item only puts the visitor in the field");
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel), "no second panel");

            yield return ScrollPastThePanel();
            yield return Tap(bar.Drawing.Items[0].Button);
            yield return Frames(6);
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel), "out of view: the item opens the panel");
            Assert.IsNotNull(Panels.Floating, "floating over the card");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card stays at Full");
        }

        [UnityTest]
        public IEnumerator TheChatFloats_TheCardsPanelStaysAtRest_TheReaderKeepsThePlace_RecordingTheBarsGuideBadgeStops()
        {
            yield return Open(Painting, SheetStopRule.Stop.Full);
            yield return ScrollPastThePanel();
            yield return Tap(Sheet.Slots.Bar.Drawing.Items[0].Button);
            yield return Frames(6);
            Assert.IsNotNull(Panels.Floating, "precondition: the chat floats over the card");
            float offset = Sheet.Stack.Scroll.scrollOffset.y, cardPanel = Panels.OnCard.worldBound.height;
            var thread = _tour.Threads.For(Painting);
            thread.Asked("When was the palace built?");
            thread.Said("Around 1500.");
            yield return Frames(6);
            Assert.Greater(Panels.Floating.Thread.childCount, 0, "precondition: the chat shows the conversation");
            Assert.AreEqual(0, Panels.OnCard.Thread.childCount, "DC-20, DC-313: the card's own panel never repeats the chat");
            Assert.AreEqual(DisplayStyle.Flex, Panels.OnCard.TryAsking.resolvedStyle.display, "...it stays at rest, TRY ASKING shown");
            Assert.AreEqual(cardPanel, Panels.OnCard.worldBound.height, 0.5f, "...its size unchanged");
            Assert.AreEqual(offset, Sheet.Stack.Scroll.scrollOffset.y, 1f, "the visitor keeps the place being read");
            Assert.AreEqual(AvatarState.Cta, Sheet.Slots.Bar.Guide.State, "precondition: not recording, the bar's Guide starts");

            Panels.Floating.Recorder.Pose(RecorderMode.Recording, 2f, new List<float> { 0.4f, 0.6f });
            yield return Frames(4);
            Assert.AreEqual(AvatarState.Listen, Sheet.Slots.Bar.Guide.State, "DC-193: recording, a tap on the bar's Guide stops: its badge says so");
            Assert.AreEqual("stop", AvatarBadgeRule.Icon(Sheet.Slots.Bar.Guide.State));
            Panels.Floating.Recorder.Pose(RecorderMode.Idle, 0f, new List<float>());
            yield return Frames(4);
            Assert.AreEqual(AvatarState.Cta, Sheet.Slots.Bar.Guide.State, "the recorder closed: back to start");
        }

        [UnityTest]
        public IEnumerator TheMini_NoTour_ShowsTheAvatarButton_ATapOpensThePanelOverTheMini()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(5);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Card.PeekIsTheMini && Card.Mini.Shown, "precondition: the Mini");
            var guide = Card.Mini.Mini.Q<TsAvatarButton>(CardMiniFace.GuideButtonName);
            Assert.IsNotNull(guide, "the Mini's Guide");
            Assert.AreEqual(DisplayStyle.Flex, guide.resolvedStyle.display, "DC-20: shown with no tour");
            Assert.AreEqual(AvatarState.Cta, guide.State, "the call to action");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(guide.worldBound.width, guide.worldBound.height), "finger-sized: " + guide.worldBound);

            yield return Tap(guide);
            yield return Frames(6);
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel), "a tap opens the guide's panel");
            Assert.IsTrue(Main.PanelShown, "over the Mini: the main chrome's panel");
            Assert.IsNull(Panels.Floating, "not the card's floating one");
            Assert.AreEqual(GuidePanelPlace.Mini, Main.Panel.Place);
            StringAssert.Contains(PlaceText.Name(Session.Config.pois.First(p => p.id == Painting)), Main.Panel.Line.text, "for the Mini's place");
            Assert.LessOrEqual(Main.Panel.worldBound.yMax, Card.Mini.Mini.worldBound.yMin + 1f, "above the Mini");

            Session.Config.guide.ask.mini_cta = false;
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            Assert.AreEqual(DisplayStyle.None, guide.resolvedStyle.display, "1.x The guide's button with no tour: Hidden");
        }

        // - DC-104: the ask bar's line never cut: where the long one does not fit its words' own box, the short one, in every place
        // - DC-127: a place with no visit to show invites a question instead of "Tap and I'll show you ..."
        [UnityTest]
        public IEnumerator TheAskLine_ShortWhereTheLongDoesNotFit_APoorPlaceInvitesAQuestion([Values("premium", "playful")] string style)
        {
            Look(style, "light");
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsNotNull(Panels.Floating, "precondition: the panel floating over the card");
            foreach (var panel in new[] { Panels.OnCard, Panels.Floating })
            {
                var input = panel.AskBar.Input;
                var text = input.Q<TextElement>();
                float room = text.contentRect.width;
                float full = text.MeasureTextSize(AppWords.Get("ask_bar_ph"), 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                float shown = text.MeasureTextSize(input.textEdition.placeholder, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                Assert.Greater(room, 0f, "precondition: the field is laid out");
                Assert.AreEqual(full > room ? AppWords.Get("ask_bar_ph_short") : AppWords.Get("ask_bar_ph"), input.textEdition.placeholder,
                    panel.Place + ": the long line " + full + " px in the words' own " + room + " px");
                Assert.LessOrEqual(shown, room + 0.5f, panel.Place + ": the line shown is never cut");
            }
            yield return Close();

            yield return Open(Poor, SheetStopRule.Stop.Half);
            string name = PlaceText.Name(Session.Config.pois.First(p => p.id == Poor));
            StringAssert.Contains(AppWords.Get("ask_cta_line_poor").Replace("{place}", name), Panels.OnCard.Line.text, "DC-127: a poor place invites a question");
            StringAssert.DoesNotContain(AppWords.Get("ask_cta_line").Replace("{place}", name), Panels.OnCard.Line.text, "no 'show you' with nothing to show");
            yield return Open(Painting, SheetStopRule.Stop.Half);
            string painting = PlaceText.Name(Session.Config.pois.First(p => p.id == Painting));
            StringAssert.Contains(AppWords.Get("ask_cta_line").Replace("{place}", painting), Panels.OnCard.Line.text, "a toured place keeps its line");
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
            try { File.WriteAllBytes(TestEvidence.PathFor("Guide", "udc8_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Close()
        {
            foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            yield return CardTestInput.EffectsDone();
            yield return Frames(3);
        }

        [UnityTest]
        public IEnumerator Prints_ThreePlaces_APoorPlace_PhoneAndTablet(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return Frames(4);
                    string tag = "_" + f.name + "_" + look;
                    yield return Open(Painting, SheetStopRule.Stop.Half);
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(4);
                    yield return Print("card_half" + tag);

                    yield return ScrollPastThePanel();
                    yield return Print("card_scrolled" + tag);
                    yield return Tap(Sheet.Guide.Button);
                    yield return CardTestInput.EffectsDone();
                    yield return Print("floating" + tag);
                    yield return Close();

                    Sheet.SetStop(SheetStopRule.Stop.Peek);
                    yield return Frames(5);
                    var guide = Card.Mini.Mini.Q<TsAvatarButton>(CardMiniFace.GuideButtonName);
                    yield return Print("mini" + tag);
                    if (guide != null && guide.worldBound.height > 0f)
                    {
                        yield return Tap(guide);
                        yield return CardTestInput.EffectsDone();
                        yield return Print("mini_open" + tag);
                        yield return Close();
                    }

                    yield return Open(Poor, SheetStopRule.Stop.Half);
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return Frames(4);
                    yield return Print("poor_half" + tag);
                    SelectionEventBus.Clear();
                    yield return Frames(4);
                }
            }
        }

        // The options and the tour, phone, Premium light: after the hero, ink, no field, a tour running
        [UnityTest]
        public IEnumerator Prints_TheOptions_AndATourRunning()
        {
            Look("premium", "light");
            yield return Open(Painting, SheetStopRule.Stop.Half);
            var ask = Session.Config.guide.ask;
            ask.card_panel = AskOptions.AfterHero;
            yield return Frames(4);
            yield return Print("opt_after_hero");
            ask.card_panel = AskOptions.OverHero;
            ask.look = AskOptions.Ink;
            ask.field = false;
            yield return Frames(4);
            yield return Print("opt_ink_nofield");
            ask.look = AskOptions.Lit;
            ask.field = true;
            ask.questions_shown = 1;
            yield return Frames(4);
            yield return Print("opt_one_question");
            ask.questions_shown = 3;

            _tour.StartTour(Session.Config.pois.First(p => p.id == Painting));
            yield return Frames(10);
            yield return Print("tour_card");
            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(6);
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Print("tour_mini_open");
        }
    }
}
