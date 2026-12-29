// The Mini (two faces, one shell) on the real LivingRoom scene.
// through real taps. Card face: Média's held sound (md-24), else the minimised place (dc-06); guide face while a tour plays; Stop the visit; above the bar.
// The tour runs over a silent ManualAudioOutput; the sound is the lamp's audio record through Média's real player.
using System.Collections;
using System.Collections.Generic;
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
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class MiniSceneTests : SearchSceneFixture
    {
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private POIData _place;
        private GuideTourHost _tour;
        private TsMini Shell => Card.Mini.Mini;
        private const string Lamp = "lamp", Sound = "m_lamp_3";
        private MediaService Media => MediaService.Of(Session);
        private CardMiniFace Face => Card.Mini.Current as CardMiniFace;
        private static VisualElement ItemPage => Object.FindFirstObjectByType<AppScreensHost>().PagesLayer.Q("md-item");

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Runner?.Stop();
            Card.Audio?.Stop();
            if (Media.IsOpen) Media.Close();
            Media.Hold(null);
            AppLaunchHost.Settings.main.miniPlayer = "bar";
            if (Session?.Config?.guide?.tour != null)
            {
                Session.Config.guide.tour.stop_undo = MiniRule.StopAsk;
                Session.Config.guide.tour.mini_ctl = MiniRule.ControlsPause;
            }
            if (Main?.StopSheet != null) Main.StopSheet.RemoveFromHierarchy();
            SelectionEventBus.Clear();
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

        private IEnumerator CardAtPeek()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _place = TourPlanRule.FirstToured(Session.Config.pois);
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            yield return Frames(30);
            SelectionEventBus.Select(_place.id);
            yield return Frames(5);
            Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(5);
            Assert.IsTrue(Card.PeekIsTheMini, "the main screen made the card's Peek stop the Mini");
        }

        private IEnumerator PlayTheLampsSound()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            ((IMediaPort)Media).Open(MediaSet.PlacePrefix + Lamp, Sound, "poi:" + Lamp);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsNotNull(ItemPage, "precondition: the audio's item page");
            yield return Tap(ItemPage.Q("key-play"));
            Assert.AreEqual(MediaAudioState.Playing, Card.Audio.State, "precondition: the page plays it");
        }

        private IEnumerator Leave()
        {
            AppScreens.Router.ClosePath();
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle(0.5f);
        }

        [UnityTest]
        public IEnumerator TheSound_TheAudioRowOpensItsPage_LeftPlayingTheMiniShowsIt_UpAndATapReturnAtTheSamePoint()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.ShowAt(Lamp, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);
            var explore = Card.Sheet.Stack.Scroll.Q(className: MediaPreviewView.Block)?.Q("explore");
            Assert.IsNotNull(explore, "precondition: the lamp's card shows Média's preview");
            yield return Tap(explore);
            yield return CardTestInput.Settle(0.6f);
            var row = MediaGalleryMount.Current?.Page?.Tiles.FirstOrDefault(t => t.Record?.id == Sound);
            Assert.IsNotNull(row, "the gallery lists the place's audio (md-04)");
            yield return Frames(6);
            var sv = row.Root.GetFirstAncestorOfType<ScrollView>(); if (sv != null) sv.scrollOffset += new Vector2(0f, row.Root.worldBound.center.y - sv.contentViewport.worldBound.center.y);
            yield return CardTestInput.Settle(0.4f);
            yield return Tap(row.Root);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "the audio row opens its item page");
            Assert.AreEqual(Sound, Media.State.Item);
            yield return Tap(ItemPage.Q("key-play"));
            Assert.AreEqual(MediaAudioState.Playing, Card.Audio.State, "the page plays it");
            Card.Audio.Seek(30f);
            yield return Frames();

            yield return Leave();
            Assert.IsTrue(Card.Mini.Shown && Face != null && Face.MediaShown, "left with sound: the Mini shows Média's sound (md-24)");
            Assert.AreEqual(MediaItemPage.Name(Media.Holding.Record), Shell.TitleLabel.text, "its title");
            Assert.AreEqual("up", Shell.EndButton.Icon, "Up goes back to the item");
            float at = Card.Audio.Position;
            Assert.Greater(at, 29f, "precondition: it plays on from the sought second");

            yield return Tap(Shell.EndButton);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsTrue(Media.IsOpen && Media.Levels.Last() == MediaDepthRule.Item, "Up opens the item again");
            Assert.AreEqual(Sound, Media.State.Item, "the same item");
            Assert.AreEqual(MediaAudioState.Playing, Card.Audio.State, "still playing");
            Assert.GreaterOrEqual(Card.Audio.Position, at - 0.5f, "at the same point, never from the start");
            Assert.IsFalse(Card.Mini.Shown, "the page shows it: no Mini");

            yield return Leave();
            at = Card.Audio.Position;
            yield return Tap(Shell.OpenButton);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsTrue(Media.IsOpen && Media.State.Item == Sound, "a tap on the Mini opens the item too");
            Assert.GreaterOrEqual(Card.Audio.Position, at - 0.5f, "at the same point");

            yield return Leave();
            yield return Tap(Shell.CloseButton);
            Assert.AreEqual(MediaAudioState.Idle, Card.Audio.State, "X stops the sound");
            Assert.IsFalse(Card.Mini.Shown, "and the Mini goes");
        }

        [UnityTest]
        public IEnumerator Minimised_TheHeldSoundWins_SilentThePlaceFace_ATapOpensTheCard()
        {
            yield return PlayTheLampsSound();
            yield return Leave();
            SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            Assert.IsTrue(Card.PeekIsTheMini, "precondition: the card's Peek stop is the Mini");
            Assert.IsTrue(Card.Mini.Shown && Face != null && Face.MediaShown, "minimised with a sound held: the sound's face (md-24)");
            Assert.AreEqual(MediaItemPage.Name(Media.Holding.Record), Shell.TitleLabel.text);

            Card.Audio.Stop();
            yield return Frames(4);
            Assert.IsTrue(Card.Mini.Shown && !Face.MediaShown, "no sound: the place's face (dc-06)");
            Assert.AreEqual(PlaceText.Name(Session.Config.pois.First(p => p.id == Lamp)), Shell.TitleLabel.text, "the place's name");
            yield return Tap(Shell.OpenButton);
            Assert.AreEqual(SheetStopRule.Stop.Half, Card.Sheet.Stop, "a tap opens the card");
            Assert.IsFalse(Card.Mini.Shown);
        }

        [UnityTest]
        public IEnumerator TheCardFace_PhotoAndName_ATapOpensTheCard_XClosesIt_TheBarStepsAside()
        {
            yield return CardAtPeek();
            Assert.IsTrue(Card.Mini.Shown && Card.Mini.Current.Kind == MiniFace.Card, "the card's face");
            Assert.AreEqual(PlaceText.Name(_place), Shell.TitleLabel.text, "the place's name");
            Assert.AreEqual(DisplayStyle.None, Main.Bar.style.display.value, "the Mini stands in the bar's place");
            Assert.AreEqual(DisplayStyle.None, Card.Sheet.Root.style.display.value, "the card's own peek strip is not drawn under it");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(Shell.CloseButton.worldBound.width, Shell.CloseButton.worldBound.height), "X is finger-sized");
            Assert.IsFalse(Shell.CaptionShown || Shell.PopShown, "no caption row, no picture box without the guide");

            yield return Tap(Shell.OpenButton);
            Assert.AreEqual(SheetStopRule.Stop.Half, Card.Sheet.Stop, "a tap on the name opens the card on the screen");
            Assert.IsFalse(Card.Mini.Shown, "the card is up: no Mini");
            Assert.AreEqual(DisplayStyle.Flex, Card.Sheet.Root.style.display.value);

            Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(3);
            Assert.IsTrue(Card.Mini.Shown, "minimised again: the Mini");
            yield return Tap(Shell.CloseButton);
            Assert.IsFalse(Card.Sheet.IsOpen, "X closes the card");
            Assert.IsFalse(Card.Mini.Shown, "and the Mini goes");
            Assert.AreEqual(DisplayStyle.Flex, Main.Bar.style.display.value, "the bar is back");
        }

        [UnityTest]
        public IEnumerator TheGuideFace_CapsulePauses_Back10Seeks_ItsCaptionIsTheSentence_TheNameOpensTheCard()
        {
            yield return CardAtPeek();
            _tour.StartTour(_place);
            yield return Frames(5);
            Assert.AreEqual(MiniFace.Guide, Card.Mini.Current.Kind, "the guide speaks: its face");
            var capsule = Shell.Q<GuideCapsule>(GuideMiniFace.CapsuleName);
            var back = Shell.Q<TsIconButton>(GuideMiniFace.BackName);
            Assert.IsNotNull(capsule, "the capsule");
            Assert.IsNotNull(back, "-10 s");
            Assert.IsNull(Shell.Q<TsIconButton>(GuideMiniFace.StopName), "no Stop button by default");
            Assert.IsTrue(Shell.CaptionShown, "row 2: the caption while the guide speaks");
            StringAssert.StartsWith(_tour.Caption.Words[0], Shell.CaptionLabel.text, "the sentence being said");
            Assert.AreEqual(DisplayStyle.None, _tour.Caption.style.display.value, "the classic strip gives way to row 2");
            Assert.AreEqual(Shell.worldBound.xMin < capsule.worldBound.xMin, true, "the capsule stands right of the name, away from X");
            Assert.Greater(Shell.CloseButton.worldBound.xMax, 0f);
            Assert.Less(Shell.CloseButton.worldBound.xMax, Shell.OpenButton.worldBound.xMin + 1f, "X stays at the left of the name");

            yield return Tap(capsule);
            Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "a tap on the capsule pauses");
            Assert.IsTrue(capsule.Paused, "the capsule shows it");
            yield return Tap(capsule);
            Assert.AreEqual(TourPhase.Speaking, _tour.Runner.Phase, "and resumes");

            yield return Tap(back);
            Assert.IsTrue(_tour.Runner.Playing, "-10 s keeps the tour going");

            yield return Tap(Shell.OpenButton);
            Assert.AreEqual(SheetStopRule.Stop.Half, Card.Sheet.Stop, "the name opens the card, the guide talks on");
            Assert.IsTrue(_tour.Runner.Playing);
        }

        [UnityTest]
        public IEnumerator StopTheVisit_XAsksFirst_ContinueResumes_StopEndsTheTourAndClosesTheCard()
        {
            yield return CardAtPeek();
            _tour.StartTour(_place);
            yield return Frames(5);

            yield return Tap(Shell.CloseButton);
            Assert.IsNotNull(Main.StopSheet, "X while the guide speaks asks \"Stop the visit?\"");
            Assert.AreEqual(AppWords.Get("guide_stop_ask"), Main.StopSheet.Title);
            Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "the guide waits for the answer");
            Assert.IsTrue(Card.Mini.Shown, "the Mini stays until it is answered");
            yield return Tap(Main.StopSheet.Q<TsButton>("main-stop-continue"));
            Assert.IsNull(Main.StopSheet, "Continue closes the question");
            Assert.AreEqual(TourPhase.Speaking, _tour.Runner.Phase, "and the visit goes on");
            Assert.IsTrue(Card.Sheet.IsOpen);

            yield return Tap(Shell.CloseButton);
            yield return Tap(Main.StopSheet.Q<TsButton>("main-stop-stop"));
            Assert.IsNull(Main.StopSheet);
            Assert.IsFalse(_tour.Runner.Playing, "Stop ends the tour");
            Assert.IsFalse(Card.Sheet.IsOpen, "and closes the card");
        }

        [UnityTest]
        public IEnumerator StopTheVisit_UndoToastStopsAtOnce_AKeepSilentGuideClosesAtOnce()
        {
            yield return CardAtPeek();
            Session.Config.guide.tour.stop_undo = MiniRule.StopToast;
            _tour.StartTour(_place);
            yield return Frames(5);
            yield return Tap(Shell.CloseButton);
            Assert.IsNull(Main.StopSheet, "Undo toast: no question");
            Assert.IsFalse(_tour.Runner.Playing, "the tour stopped");
            Assert.IsFalse(Card.Sheet.IsOpen, "and the card closed");

            Session.Config.guide.tour.stop_undo = MiniRule.StopAsk;
            SelectionEventBus.Select(_place.id);
            yield return Frames(5);
            Card.Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(5);
            Assert.AreEqual(MiniFace.Card, Card.Mini.Current.Kind);
            yield return Tap(Shell.CloseButton);
            Assert.IsNull(Main.StopSheet, "the guide is silent: X closes at once");
            Assert.IsFalse(Card.Sheet.IsOpen);
        }

        [UnityTest]
        public IEnumerator TheControlsSetting_CapsuleAndBack10_WithStop_OrTapTheLine()
        {
            yield return CardAtPeek();
            Session.Config.guide.tour.mini_ctl = MiniRule.ControlsPauseStop;
            _tour.StartTour(_place);
            yield return Frames(5);
            var stop = Shell.Q<TsIconButton>(GuideMiniFace.StopName);
            Assert.IsNotNull(stop, "the Stop button");
            yield return Tap(stop);
            Assert.IsNotNull(Main.StopSheet, "Stop asks too");
            yield return Tap(Main.StopSheet.Q<TsButton>("main-stop-continue"));

            Session.Config.guide.tour.mini_ctl = MiniRule.ControlsLine;
            yield return Frames(5);
            Assert.IsNull(Shell.Q<GuideCapsule>(GuideMiniFace.CapsuleName), "no capsule with Tap on the line");
            Assert.AreEqual(0, Shell.Controls.childCount, "no buttons");
            yield return Tap(Shell.OpenButton);
            Assert.AreEqual(TourPhase.Paused, _tour.Runner.Phase, "a tap on the name pauses");
            yield return Tap(Shell.OpenButton);
            Assert.AreEqual(TourPhase.Speaking, _tour.Runner.Phase, "and resumes");
        }

        [UnityTest]
        public IEnumerator AboveTheBar_TheBarStays_TheMiniStandsOverIt()
        {
            yield return CardAtPeek();
            AppLaunchHost.Settings.main.miniPlayer = "above";
            yield return Frames(5);
            Assert.IsTrue(Card.Mini.Shown);
            Assert.AreEqual(DisplayStyle.Flex, Main.Bar.style.display.value, "the bar stays");
            Assert.LessOrEqual(Shell.worldBound.yMax, Main.Bar.worldBound.yMin + 1f, "the Mini stands above the bar");
            AppLaunchHost.Settings.main.miniPlayer = "bar";
            yield return Frames(5);
            Assert.AreEqual(DisplayStyle.None, Main.Bar.style.display.value, "Replaces the bar: it hides again");
        }

        [UnityTest]
        public IEnumerator WhileTheGuideFaceShows_TheClassicCaptionIsOutOfSight_AtTheBar_AndAboveIt()
        {
            yield return CardAtPeek();
            foreach (string place in new[] { "bar", "above" })
            {
                AppLaunchHost.Settings.main.miniPlayer = place;
                _tour.StartTour(_place);
                for (int i = 0; i < 90; i++)
                {
                    yield return null;
                    if (i % 10 != 0) continue;
                    Assert.AreEqual(MiniFace.Guide, Card.Mini.Current.Kind, place + ": the guide's face shows");
                    Assert.IsTrue(Shell.CaptionShown, place + ": row 2 holds the sentence");
                    Assert.AreEqual(DisplayStyle.None, _tour.Caption.resolvedStyle.display, place + ": the classic strip is out of sight (frame " + i + ")");
                }
                _tour.Runner.Stop();
                yield return Frames(5);
            }
        }

        [UnityTest]
        public IEnumerator ThePictureBox_ShowsForAStepAtABlockWithAPicture_NotForOneWithout_ATapOpensTheCard()
        {
            yield return CardAtPeek();
            var picture = _place.card.blocks.First(b => BlockMediaRule.FirstImage(b) != "" && b.kind != "header");
            var text = _place.card.blocks.First(b => BlockMediaRule.FirstImage(b) == "" && b.kind == "rich_text");
            var kept = _place.tour.steps;
            _place.tour.steps = new List<GuideStep>
            {
                new GuideStep { id = "t_text", @ref = "b:" + text.key, text = new List<ScopeCell> { new ScopeCell("en", "A step about words."), new ScopeCell("pt", "Um passo sobre palavras.") } },
                new GuideStep { id = "t_pic", @ref = "b:" + picture.key, text = new List<ScopeCell> { new ScopeCell("en", "A step about a picture."), new ScopeCell("pt", "Um passo sobre uma imagem.") } },
            };
            try
            {
                _tour.StartTour(_place);
                yield return Frames(5);
                Assert.IsTrue(_tour.Runner.Steps.Any(st => st.id == "t_text"), "the planted steps are told");
                for (int guard = 0; _tour.Runner.Step.id != "t_text" && guard < 10; guard++) { _tour.Runner.Next(); yield return Frames(3); }
                Assert.AreEqual("t_text", _tour.Runner.Step.id);
                Assert.IsFalse(Shell.PopShown, "a block with no picture: no box");
                _tour.Runner.Next();
                yield return Frames(5);
                Assert.AreEqual("t_pic", _tour.Runner.Step.id);
                Assert.IsTrue(Shell.PopShown, "a block with a picture: the box, until the next step");
                Assert.AreEqual(CardFlowRule.Place.Mini, Card.FlowPlace, "the step's walk (DC-179) never takes the card up out of the Mini: the box stays usable");
                Assert.AreEqual(AppWords.Get("mpop_eyebrow"), Shell.PopButton.Q<Label>("mini-pop-eyebrow").text);
                yield return Tap(Shell.PopButton);
                Assert.AreEqual(SheetStopRule.Stop.Half, Card.Sheet.Stop, "a tap opens the card");
            }
            finally
            {
                _place.tour.steps = kept;
            }
        }
    }
}
