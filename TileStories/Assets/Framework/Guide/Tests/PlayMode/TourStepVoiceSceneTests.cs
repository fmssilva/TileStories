using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Tests
{
    // The tour's first step said on the REAL LivingRoom scene (M1's voiced step): the line comes from the reference place's written
    // tour, its clip from the Addressables voice pack (the real 97798edb rendering), and the caption's words light as the clip's time
    // passes them -- through a silent ManualAudioOutput whose time the test sets, so no real-time wait decides a word. The development
    // panel's Play the tour's first step starts it with a real tap.
    [Category("Guide")]
    public class TourStepVoiceSceneTests : SearchSceneFixture
    {
        private const string FunLine = "Hi! I'm Azu. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?";

        private TourStepVoice _voice;
        private ManualAudioOutput _output;

        [UnitySetUp]
        public IEnumerator FindTheStep()
        {
            _voice = Object.FindAnyObjectByType<TourStepVoice>();
            Assert.IsNotNull(_voice, "precondition: the scene has the tour step");
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            Assert.IsNotNull(Session.Config, "precondition: the wall's data loaded");
            _output = new ManualAudioOutput();
            _voice.UseOutput(_output);
            // - the reference line is Fun's; LivingRoom's visitor starts as Expert (this test's own visitor state)
            AppProfile.Service.Set(ProfileService.Audience, "fun", ProfileService.StudySource);
        }

        private IEnumerator Speak()
        {
            yield return _voice.PlayFirstStep();
            Assert.AreEqual((TileStories.Guide.VoiceSourceKind.Recorded, true), (_voice.Voice.Source, _voice.Voice.Recording != null), "the pack has the line");
            Assert.IsTrue(_voice.Voice.Player.Speaking);
        }

        private int[] Said() => _voice.Caption.WordLabels.Select((w, i) => (w, i))
            .Where(x => x.w.ClassListContains(TourCaption.SaidClass)).Select(x => x.i).ToArray();

        [UnityTest]
        public IEnumerator TheFirstStep_SaysTheFunLine_FromTheVoicePacksClip()
        {
            yield return Speak();
            Assert.AreEqual(FunLine, _voice.Line);
            Assert.AreEqual("97798edb", _voice.Voice.Recording.key);
            Assert.IsNotNull(_output.Clip, "the pack's clip is what plays");
            Assert.AreEqual(10.18f, _output.Length, 0.05f, "the real rendering, about ten seconds");
            Assert.AreEqual(22, _voice.Caption.WordLabels.Count);
            Assert.AreEqual("Hi!", _voice.Caption.WordLabels[0].text);
            Assert.AreEqual(DisplayStyle.Flex, _voice.Caption.resolvedStyle.display);
            CollectionAssert.IsEmpty(Said(), "nothing is said before the clip moves");
        }

        // The step says the visitor's audience's cell: Expert's words for an Expert, never Fun's
        [UnityTest]
        public IEnumerator TheStep_SaysTheVisitorsAudiencesWords()
        {
            AppProfile.Service.Set(ProfileService.Audience, "expert", ProfileService.StudySource);
            var step = TileStories.Guide.TourLineRule.FirstToured(Session.Config.pois).tour.steps[0];
            string expert = step.text.FirstOrDefault(c => c.key.EndsWith("|expert"))?.value;
            Assume.That(!string.IsNullOrEmpty(expert), "the reference step has Expert's words");
            yield return _voice.PlayFirstStep();
            Assert.AreNotEqual(FunLine, _voice.Line, "an Expert never hears Fun's line");
            Assert.AreEqual(expert.Replace(TileStories.Guide.TourLineRule.NameSlot, "Azu").Trim(), _voice.Line, "Expert's cell is said");
        }

        [UnityTest]
        public IEnumerator TheCaption_FollowsTheVoice_EveryPassedWordInOrder_ThenHides()
        {
            yield return Speak();
            _output.Time = 1.5f;                   // inside "I'm" (1.475-1.725)
            yield return null;
            CollectionAssert.AreEqual(new[] { 0, 1 }, Said());
            Assert.IsTrue(_voice.Caption.WordLabels[1].ClassListContains(TourCaption.NowClass), "the word being said is underlined");

            _output.Time = 3.6f;                   // a slow frame: "Azu.", "Kings" and "and" pass at once
            yield return null;
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, Said(), "a slow frame never skips a word");
            Assert.IsFalse(_voice.Caption.WordLabels[1].ClassListContains(TourCaption.NowClass));
            Assert.IsTrue(_voice.Caption.WordLabels[4].ClassListContains(TourCaption.NowClass));

            _output.Advance(20f);                  // the clip runs out
            yield return null;
            Assert.IsTrue(_voice.Voice.Player.Ended);
            Assert.AreEqual(22, Said().Length, "every word is said at the end");
            Assert.IsFalse(_voice.Caption.WordLabels.Any(w => w.ClassListContains(TourCaption.NowClass)));
            float until = Time.realtimeSinceStartup + TourStepVoice.CaptionAfterEndSeconds + 0.5f;
            while (Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual(DisplayStyle.None, _voice.Caption.resolvedStyle.display, "the caption hides after the line");
        }

        [UnityTest]
        public IEnumerator TheDevelopmentPanelsButton_PlaysTheStep_AndClosesThePanel()
        {
            var document = _voice.GetComponent<UIDocument>();
            var panel = new DevSettingsPanel(new MemorySecretStore());
            document.rootVisualElement.Add(panel);
            yield return null;
            yield return null;
            // - the panel scrolls (its Study section came first in M2a1): the button is brought into the panel's view, as a finger
            //   scrolls to it, then tapped
            yield return CardTestInput.TapInView(panel.Q<ScrollView>("dev-settings-scroll"), panel.TourStepButton);
            for (int i = 0; i < 240 && (_voice.Voice == null || !_voice.Voice.Player.Speaking); i++) yield return null;
            Assert.IsTrue(_voice.Voice.Player.Speaking, "a real tap on Play the tour's first step starts the line");
            Assert.AreEqual(FunLine, _voice.Line);
            Assert.AreEqual(DisplayStyle.None, panel.resolvedStyle.display, "the panel steps aside for the caption");
            panel.RemoveFromHierarchy();
        }
    }
}
