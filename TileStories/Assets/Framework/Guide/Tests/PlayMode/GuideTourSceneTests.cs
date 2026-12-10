// The tour on the real LivingRoom scene, from start to its events.
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    // The tour on the real LivingRoom scene, from start to its events.
    // The tour on the REAL LivingRoom scene (GuideTourHost on the session, TourRunner, GuideVoiceService): the first step's line comes
    // from the reference place's written tour, its clip from the Addressables voice pack (the real 97798edb rendering), and the
    // caption's words light as the clip's time passes them -- through a silent ManualAudioOutput whose time the test sets. Lines the
    // pack lacks are said by their words alone (an empty secret store: no live voice, no paid call). The dev panel's Start the tour
    // starts it with a real tap; the controls, Wall Life's spotlight, the saved place and the events read back from the session file.
    [Category("Guide")]
    public class GuideTourSceneTests : SearchSceneFixture
    {
        private const string FunLine = "Hi! I'm Azu. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?";

        private GuideTourHost _host;
        private ManualAudioOutput _output;

        [UnitySetUp]
        public IEnumerator FindTheHost()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            Assert.IsNotNull(Session.Config, "precondition: the wall's data loaded");
            _host = GuideTourHost.Of(Session);
            Assert.IsNotNull(_host.Caption, "precondition: the scene's host mounted its caption (its document)");
            _output = new ManualAudioOutput();
            _host.UseOutput(_output);
            _host.Voice.Secrets = () => new MemorySecretStore();
            // - the reference line is Fun's; LivingRoom's visitor starts as Expert (this test's own visitor state)
            AppProfile.Service.Set(ProfileService.Audience, "fun", ProfileService.StudySource);
        }

        [UnityTearDown]
        public IEnumerator StopTheTour()
        {
            _host.Runner?.Stop();
            EffectDirector.Of(Session).Use(new WallLifeDocument());
            yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private IEnumerator Speak(POIData place = null)
        {
            _host.StartTour(place);
            yield return Until(() => _host.Voice.Player.Speaking);
            Assert.IsTrue(_host.Voice.Player.Speaking, "the line started");
        }

        // The line's words said so far, as the reading lights them (the voice's head + 1; every word once the line ended)
        private int[] Said() => Enumerable.Range(0, _host.Reading.Said).ToArray();

        private POIData Painting => TourPlanRule.FirstToured(Session.Config.pois);

        // The painting with three written steps (the reference step, a step the pack lacks, the end) and an end question; the wall's
        // own data is never changed
        private POIData ThreeSteps()
        {
            var p = Painting;
            var tour = new GuideScript { source = p.tour.source };
            tour.steps.Add(p.tour.steps[0]);
            tour.steps.Add(new GuideStep { id = "g1", act = "show", text = new List<ScopeCell> { new ScopeCell("en|fun", "It was the royal home for two hundred and fifty years. Then the earth shook.") } });
            tour.steps.Add(new GuideStep { id = "g9", act = "end", text = new List<ScopeCell> { new ScopeCell("en|fun", "That was the palace.") } });
            tour.questions.Add(new TourQuestion { id = "q1", options = new List<TourQuestionOption> { new TourQuestionOption { id = "o1" }, new TourQuestionOption { id = "o2" } } });
            return new POIData { id = p.id, card = p.card, tour = tour };
        }

        [UnityTest]
        public IEnumerator TheTour_StartsAtItsFirstStep_TheFunLine_FromTheVoicePacksClip()
        {
            yield return Speak();
            Assert.AreEqual((TourPhase.Speaking, 0), (_host.Runner.Phase, _host.Runner.Index));
            Assert.AreEqual((VoiceSourceKind.Recorded, "97798edb"), (_host.Voice.Source, _host.Voice.Recording?.key), "the pack has the line");
            Assert.AreEqual(FunLine, _host.Line);
            Assert.AreEqual(10.18f, _output.Length, 0.05f, "the real rendering, about ten seconds");
            Assert.AreEqual(22, _host.Caption.Words.Count);
            // - the caption is always in the Mini (WP-09, WP-21): the classic strip stays out of sight, the Mini's row says the sentence
            var mini = Card.Mini.Mini;
            yield return Until(() => mini.CaptionShown, 1f);
            Assert.AreEqual(DisplayStyle.None, _host.Caption.resolvedStyle.display, "the classic strip stays out of sight");
            Assert.IsTrue(mini.CaptionShown, "the Mini's caption row shows");
            Assert.AreEqual("Hi!", mini.CaptionLabel.text, "...the sentence being said: the line's first");
            CollectionAssert.IsEmpty(Said(), "nothing is said before the clip moves");
        }

        // The step says the visitor's audience's cell: Expert's words for an Expert, never Fun's
        [UnityTest]
        public IEnumerator TheStep_SaysTheVisitorsAudiencesWords()
        {
            AppProfile.Service.Set(ProfileService.Audience, "expert", ProfileService.StudySource);
            string expert = Painting.tour.steps[0].text.FirstOrDefault(c => c.key == "en|expert")?.value;
            Assume.That(!string.IsNullOrEmpty(expert), "the reference step has Expert's words");
            _host.StartTour();
            yield return Until(() => _host.Line != "");
            Assert.AreEqual(expert.Replace(TourPlanRule.NameSlot, "Azu").Trim(), _host.Line, "Expert's cell is said, never Fun's");
        }

        [UnityTest]
        public IEnumerator TheCaption_FollowsTheVoice_EveryPassedWordInOrder_ThenTheTourEnds_AndHides()
        {
            yield return Speak();
            _output.Time = 1.5f;                   // inside "I'm" (1.475-1.725)
            yield return null;
            CollectionAssert.AreEqual(new[] { 0, 1 }, Said());
            // - the Mini turns to the new sentence, then the reading (after every Update) moves onto it
            yield return Until(() => _host.Reading.On != null && _host.Reading.On.Word + _host.Reading.Offset == 1, 1f);
            Assert.IsNotNull(_host.Reading.On, "the line lights where it shows (the Mini's sentence)");
            Assert.AreEqual(1, _host.Reading.On.Word + _host.Reading.Offset, "the read-along's head on the word being said");
            _output.Time = 3.6f;                   // a slow frame: "Azu.", "Kings" and "and" pass at once
            yield return null;
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, Said(), "a slow frame never skips a word");

            _output.Advance(20f);                  // the clip runs out
            yield return null;
            Assert.AreEqual(22, Said().Length, "every word is said at the end");
            Assert.AreEqual(TourPhase.Between, _host.Runner.Phase, "the beat after the line");
            yield return Until(() => _host.Runner.Phase == TourPhase.Ended, 2f);
            Assert.AreEqual(TourPhase.Ended, _host.Runner.Phase, "the one-step tour ends after its beat");
            yield return Until(() => _host.Caption.resolvedStyle.display == DisplayStyle.None, GuideTourHost.CaptionAfterEndSeconds + 1f);
            Assert.AreEqual(DisplayStyle.None, _host.Caption.resolvedStyle.display, "the caption hides after the tour's last line");
        }

        // Pause holds the word, Resume says it again; Previous says the sentence again; Stop keeps the sentence, Continue goes back to it
        [UnityTest]
        public IEnumerator TheControls_PauseResumePreviousStop_ContinueGoesBackToTheSentence()
        {
            yield return Speak();
            _output.Time = 3.6f;                   // "and" (word 4) in the sentence "Kings and queens lived right here, ..." (word 3)
            yield return null;
            Assert.AreEqual(4, _host.Runner.Word);
            _host.Runner.Pause();
            Assert.AreEqual((TourPhase.Paused, false), (_host.Runner.Phase, _output.IsPlaying), "Pause holds the clip");
            _host.Runner.Resume();
            Assert.AreEqual((TourPhase.Speaking, true), (_host.Runner.Phase, _output.IsPlaying));
            Assert.AreEqual(3.55f, _output.Time, 0.01f, "Resume says the held word again from its start");

            _host.Runner.Previous();
            Assert.AreEqual(3.188f, _output.Time, 0.01f, "Previous mid-sentence: the sentence again from \"Kings\"");
            Assert.AreEqual((TourPhase.Speaking, 0), (_host.Runner.Phase, _host.Runner.Index));

            _output.Time = 3.6f;
            yield return null;
            _host.Runner.Stop();
            Assert.AreEqual(TourPhase.Stopped, _host.Runner.Phase);
            Assert.IsFalse(_host.Voice.Player.Speaking, "Stop silences the voice");
            var offer = _host.OfferFor(Painting);
            Assert.AreEqual((TourOfferKind.ThisVisit, "g0", 3, 1, 1), (offer.Kind, offer.Step, offer.Word, offer.N, offer.Of), "this visit: the step and its sentence");

            _host.Continue(Painting);
            yield return Until(() => _host.Voice.Player.Speaking && _host.Voice.Player.Head == 2);
            Assert.AreEqual(3.188f, _output.Time, 0.01f, "Continue goes back to the sentence the Stop left");
            Assert.AreEqual(TourOfferKind.None, _host.OfferFor(Painting).Kind, "continued: this visit's Stop is used");
        }

        // Wall Life's spotlight during the tour: a loop outside the told place pauses; Stop gives it back
        [UnityTest]
        public IEnumerator TheToldPlace_WallLifesSpotlight_PausesALoopOutsideIt_DuringTheTour()
        {
            var director = EffectDirector.Of(Session);
            director.Use(new WallLifeDocument
            {
                uses = new List<EffectUse> { new EffectUse { id = "u_birds", name = "birds", look = "wl_birds", placement = new EffectPlacement { box = new List<float> { 0, 0, 60, 10 } } } },
            });
            Assume.That(director.Policy.tour == "dim", "the framework's default: the rest of the wall dimmed during a tour");
            yield return null;
            yield return null;
            LifeUseState Birds() => director.Player.States.Single(s => s.Id == "u_birds");
            Assert.AreNotEqual("outside the told place", Birds().Paused, "precondition: before the tour the loop is not paused for it");

            yield return Speak();
            Assert.AreEqual(Painting.id, director.Told, "the tour's place is the told place");
            yield return null;
            Assert.AreEqual("outside the told place", Birds().Paused, "the wall's own loop pauses during the tour");

            _host.Runner.Stop();
            Assert.AreEqual("", director.Told, "Stop clears the told place");
            yield return null;
            Assert.AreNotEqual("outside the told place", Birds().Paused, "after the tour the loop is back");
        }

        // Each step reached is kept; an earlier visit's place is offered with "Where we were" first; the end clears it
        [UnityTest]
        public IEnumerator TheSavedPlace_KeptEachStep_AnEarlierVisitsOfferSaysWhereWeWere()
        {
            var place = ThreeSteps();
            _host.Visit = () => "visit-1";
            yield return Speak(place);
            _host.Runner.Next();
            yield return Until(() => _host.Runner.Index == 1);
            string key = GuideRegistrations.TourPlaceKey(place.id);
            Assert.IsTrue(DeviceStateStore.Current.TryGet(key, out string json), "the step reached is kept in the visitor's store");
            var kept = JsonUtility.FromJson<TourPlace>(json);
            Assert.AreEqual(("g1", "written", "visit-1"), (kept.step, kept.source, kept.visit));
            Assert.AreEqual("guide", AppSaveSlices.Build().OwnerOf(key)?.Id, "the guide slice declares it");
            _host.Runner.Stop();
            Assert.AreEqual(TourOfferKind.ThisVisit, _host.OfferFor(place).Kind);

            _host.Visit = () => "visit-2";
            var offer = _host.OfferFor(place);
            Assert.AreEqual((TourOfferKind.EarlierVisit, "g1", 2, 3), (offer.Kind, offer.Step, offer.N, offer.Of), "the next visit: step 2 of 3");
            _host.Continue(place);
            yield return Until(() => _host.Line != "" && _host.Runner.Step?.act == "recap");
            Assert.AreEqual("Where we were: Kings and queens lived right here, by the river, for a very long time.", _host.Line,
                "the recap first: the step before's first sentence of five words or more");
            _host.Runner.Next();
            yield return Until(() => _host.Runner.Step?.id == "g1");
            Assert.AreEqual("g1", _host.Runner.Step.id, "then the step itself");
            _host.Runner.Next();
            _host.Runner.Next();
            Assert.AreEqual(TourPhase.Ended, _host.Runner.Phase);
            Assert.IsFalse(DeviceStateStore.Current.TryGet(key, out _), "the end clears the saved place");
        }

        // A full tour: start, steps, a skip, the end, an answer, read back from the study's session file in order
        [UnityTest]
        public IEnumerator AFullTour_ItsEventsAndAnAnswer_ReadBackFromTheSessionFile()
        {
            AppStudy.Compose();
            AppMetrics.Session.Answer(true);
            string id = AppMetrics.Session.SessionId;
            var place = ThreeSteps();
            yield return Speak(place);
            _output.Advance(20f);                  // the reference clip runs out
            yield return Until(() => _host.Runner.Index == 1 && _host.Voice.Player.Speaking, 3f);
            Assert.AreEqual((1, VoiceSourceKind.Captions), (_host.Runner.Index, _host.Voice.Source), "a line the pack lacks: its words alone");
            _host.Runner.Next();                   // left before its line ended: a skip
            yield return Until(() => _host.Runner.Phase == TourPhase.Ended, 8f);
            Assert.AreEqual(TourPhase.Ended, _host.Runner.Phase, "the end step's words run out, the tour ends");
            Assert.IsTrue(_host.Answer("q1", "o2"));
            Assert.IsFalse(_host.Answer("q1", "zz"), "an option the question lacks is not logged");

            var lines = SessionLineRule.Events(File.ReadAllText(AppMetrics.Session.Sink.PathOf(id)), out int broken)
                .Select(e => e.ToDictionary(p => p.Key, p => p.Value))
                .Where(e => (string)e["feature"] == GuideTourHost.EventFeature).Select(e => e["ev"] + " " + e["what"]).ToList();
            Assert.AreEqual(0, broken);
            CollectionAssert.AreEqual(new[]
            {
                "start painting/g0", "step painting/g0", "step painting/g1", "skip painting/g1", "step painting/g9", "complete painting/g9", "answer q1=o2",
            }, lines);
        }

        [UnityTest]
        public IEnumerator TheDevelopmentPanelsStartTheTour_StartsIt_AndClosesThePanel()
        {
            // - the panel where the device has it: the frame-time read-out's own document, over every screen of the app
            var readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            try
            {
                readout.Secrets = new MemorySecretStore();
                readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
                readout.ToggleSettings();
                var panel = readout.Settings;
                yield return null;
                yield return null;
                // - the panel scrolls: the button is brought into the panel's view, as a finger scrolls to it, then tapped
                yield return CardTestInput.TapInView(panel.Q<ScrollView>("dev-settings-scroll"), panel.TourButton);
                yield return Until(() => _host.Voice.Player.Speaking);
                Assert.IsTrue(_host.Voice.Player.Speaking, "a real tap on Start the tour starts it");
                Assert.AreEqual((0, FunLine), (_host.Runner.Index, _host.Line), "from its first step");
                Assert.AreEqual(DisplayStyle.None, panel.resolvedStyle.display, "the panel steps aside for the caption");
            }
            finally { Object.Destroy(readout.gameObject); }
        }
    }
}
