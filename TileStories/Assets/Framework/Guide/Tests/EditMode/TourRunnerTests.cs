// The tour runner's phases and controls on a manual clock.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The tour runner's phases and controls on a manual clock.
    // TourRunner over the real GuideVoicePlayer: each line is said by its words alone (170 words a minute: 60/170 s a word) on a
    // clock the test moves, so no real-time wait decides a phase. The steps are the Lab palace tour's (LabGuideFixture).
    [Category("Guide")]
    public class TourRunnerTests
    {
        private const double Word = 60.0 / 170;

        private double _now;
        private GuideVoicePlayer _player;
        private TourRunner _runner;
        private readonly List<string> _said = new List<string>();
        private readonly List<string> _events = new List<string>();
        private int _silenced;

        [SetUp]
        public void Make()
        {
            _now = 0;
            _said.Clear();
            _events.Clear();
            _silenced = 0;
            _player = new GuideVoicePlayer(new ManualAudioOutput(), () => _now);
            _runner = new TourRunner(_player, () => _now, s => new TourLine(TourPlanRule.Says(s, "en", "expert", "Azu"), "en"), Say, () => { _silenced++; _player.Stop(); });
            _runner.Started += i => _events.Add("start " + i);
            _runner.StepStarted += i => _events.Add("step " + i);
            _runner.StepLeft += (i, skip) => { if (skip) _events.Add("skip " + i); };
            _runner.Stopped += (i, w) => _events.Add("stop " + i + "@" + w);
            _runner.Ended += () => _events.Add("end");
        }

        // The voice says a line: its words alone, at once
        private void Say(TourLine line)
        {
            _said.Add(line.Text);
            int n = VoiceLineKey.WordCount(line.Text);
            _player.Begin(line.Text, new[] { n });
            _player.Supply(0, null, ReadAlongRule.TimedTimes(n));
        }

        // The clock moves by s seconds in frames of 1/20 s, the player and the runner ticked each frame
        private void Pass(double s)
        {
            for (double t = 0; t < s - 1e-9; t += 0.05)
            {
                _now += 0.05;
                _player.Tick();
                _runner.Tick();
            }
        }

        private static List<GuideStep> Steps(params int[] at) => at.Select(i => LabGuideFixture.PalaceSteps()[i]).ToList();

        [Test]
        public void ATour_SaysEachStep_ABeatBetween_ThenEnds()
        {
            _runner.Start(Steps(1, 10));
            Assert.AreEqual((TourPhase.Speaking, 0), (_runner.Phase, _runner.Index));
            StringAssert.StartsWith("It was the royal home", _said[0]);
            int words = VoiceLineKey.WordCount(_said[0]);
            Pass(words * Word + 0.1);
            Assert.AreEqual(TourPhase.Between, _runner.Phase, "the line said: the beat");
            Assert.AreEqual(-1, _runner.Word, "no word between two lines");
            Pass(TourRunner.BetweenS + 0.05);
            Assert.AreEqual((TourPhase.Speaking, 1), (_runner.Phase, _runner.Index), "the next step after 0.7 s");
            Pass(VoiceLineKey.WordCount(_said[1]) * Word + TourRunner.BetweenS + 0.2);
            Assert.AreEqual(TourPhase.Ended, _runner.Phase);
            CollectionAssert.AreEqual(new[] { "start 0", "step 0", "step 1", "end" }, _events, "no skip: every line ran out");
        }

        [Test]
        public void PauseHoldsTheWord_ResumeSaysItAgain_BetweenTwoStepsTheBeatWaits()
        {
            _runner.Start(Steps(1, 10));
            Pass(3.2 * Word);
            int held = _runner.Word;
            Assert.AreEqual(3, held, "precondition: the fourth word");
            _runner.Pause();
            Pass(5);
            Assert.AreEqual((TourPhase.Paused, held), (_runner.Phase, _runner.Word), "Pause holds the word");
            _runner.Resume();
            Pass(0.05);
            Assert.AreEqual((TourPhase.Speaking, held), (_runner.Phase, _runner.Word), "Resume says it again from its start");

            Pass(30);
            _runner.Start(Steps(1, 10));
            Pass(VoiceLineKey.WordCount(_said.Last()) * Word + 0.1);
            Assert.AreEqual(TourPhase.Between, _runner.Phase);
            _runner.Pause();
            Pass(2);
            Assert.AreEqual((TourPhase.Paused, 0), (_runner.Phase, _runner.Index), "a paused beat never moves the tour on");
            _runner.Resume();
            Pass(TourRunner.BetweenS + 0.05);
            Assert.AreEqual(1, _runner.Index, "the beat again, then the next step");
        }

        [Test]
        public void Previous_TheSentenceAgain_ASecondTapWithin2S_TheStepBefore()
        {
            // g1 ("It was the royal home ... 1755.") then g7x ("What was lost with it: ... earthquake.")
            _runner.Start(Steps(1, 8), 1);
            Pass(6.2 * Word);
            Assert.AreEqual(6, _runner.Word);
            _runner.Previous();
            Assert.AreEqual((1, -1), (_runner.Index, _player.Head), "the sentence again from its first word (the head before it)");
            Pass(0.05);
            Assert.AreEqual(0, _runner.Word);
            _now += 1;
            _runner.Previous();
            Assert.AreEqual((0, TourPhase.Speaking), (_runner.Index, _runner.Phase), "a second tap within 2 s: the step before");
            Assert.AreEqual(1, _silenced, "the line being said is silenced first");
        }

        [Test]
        public void SeekBy_WithinTheLine_ElseIntoTheStepBeforeOrAfter()
        {
            _runner.Start(Steps(1, 8));
            Pass(4 * Word + 0.01);
            _runner.SeekBy(2 * Word);
            Pass(0.01);
            Assert.AreEqual(6, _runner.Word, "two words on, within the line");
            _runner.SeekBy(-TourRunner.SeekS);
            Assert.AreEqual(0, _runner.Index, "before the first step's start: its start (no step before)");
            Pass(0.01);
            Assert.AreEqual(0, _runner.Word);
            _runner.SeekBy(TourRunner.SeekS);
            Assert.AreEqual(1, _runner.Index, "past the line's end: into the step after");
            Pass(0.1);
            int n0 = VoiceLineKey.WordCount(_said[0]);
            int expected = (int)System.Math.Floor((TourRunner.SeekS - n0 * Word) / Word);
            Assert.AreEqual(expected, _runner.Word, 1, "at the word the overflow reaches (estimated at 170 words a minute)");
            _runner.SeekBy(-TourRunner.SeekS - 1);
            Assert.AreEqual(0, _runner.Index, "back past the line's start: into the step before");
        }

        [Test]
        public void Next_BeforeTheLineEndedIsASkip_StopKeepsTheSentence_AnEmptyLinePasses()
        {
            var steps = Steps(1, 4, 8);           // g4 reads its story row: no words of its own here, it passes at once
            _runner.Start(steps);
            _runner.Next();
            Assert.AreEqual((1, TourPhase.Between), (_runner.Index, _runner.Phase), "g4 has no words: straight to its beat");
            CollectionAssert.AreEqual(new[] { "start 0", "step 0", "skip 0", "step 1" }, _events, "Next before g1's line ended: a skip");
            Pass(TourRunner.BetweenS + 0.05);
            Assert.AreEqual(2, _runner.Index, "then on, with no skip");
            Pass(8.2 * Word);
            Assert.AreEqual(8, _runner.Word, "precondition: \"some\", the ninth word of g7x");
            _runner.Stop();
            Assert.AreEqual(TourPhase.Stopped, _runner.Phase);
            Assert.AreEqual("stop 2@0", _events.Last(), "the first word of the sentence it stopped in (one sentence here)");
            _runner.Next();
            Assert.AreEqual(TourPhase.Stopped, _runner.Phase, "a stopped tour takes no control");
        }

        [Test]
        public void Start_FromAStepAndAWord_TheWordIsSaidFrom()
        {
            _runner.Start(Steps(1, 8), 1, 5);
            Assert.AreEqual(1, _runner.Index);
            Pass(0.1);
            Assert.AreEqual(5, _runner.Word, "the line said from its sixth word (a Stop's sentence)");
            Assert.AreEqual("start 1", _events[0]);
        }
        // A step that names three spots (the Lab's g3): each cue fires once, when the voice reaches its word, in the line's order; a
        // replayed sentence fires none again; the next step's cues are its own
        [Test]
        public void ACuedStep_FiresEachCueOnce_AtItsWord_InTheLinesOrder()
        {
            GuideCue Cue(string word, string id) => new GuideCue { at = new List<ScopeCell> { new ScopeCell("en", word) }, target = "poi:painting/b:block_12/m:0/d:" + id };
            var step = new GuideStep
            {
                id = "g3", text = new List<ScopeCell> { new ScopeCell("en", "Look: the long palace, its corner tower, and a fountain for the fireworks.") },
                cues = new List<GuideCue> { Cue("fountain", "fonte"), Cue("palace", "paco"), Cue("tower", "torreao") },
            };
            var fired = new List<(string Word, int At)>();
            _runner.CueFired += (s, c) => fired.Add((c.at[0].value, _player.Head));
            _runner.Start(new List<GuideStep> { step, LabGuideFixture.PalaceSteps()[1] });
            var words = CueRule.Words(_said[0]);

            Pass(3.5 * Word);
            CollectionAssert.AreEqual(new[] { "palace" }, fired.Select(f => f.Word), "the head passed 'palace' only");
            Pass(words.Length * Word);
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, fired.Select(f => f.Word), "each at its word, in the line's order");
            CollectionAssert.AreEqual(new[] { 3, 6, 9 }, fired.Select(f => System.Array.FindIndex(words, w => CueRule.Bare(w).StartsWith(f.Word))), "their words");
            Assert.IsTrue(fired.All(f => f.At >= System.Array.FindIndex(words, w => CueRule.Bare(w).StartsWith(f.Word))), "never before the voice reaches it");

            // - the next step (no cues) fires nothing; back to the cued step: its cues again, once each
            Pass(TourRunner.BetweenS + 0.1);
            Assert.AreEqual(1, _runner.Index);
            Pass(1.0);
            Assert.AreEqual(3, fired.Count, "the next step has no cues");
            _runner.Start(new List<GuideStep> { step });
            Pass((words.Length + 1) * Word);
            Assert.AreEqual(6, fired.Count, "a new start of the step: its three again, once each");
        }
    }
}
