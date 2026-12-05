using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The questionnaire engine over a real study session on a temp folder.
    // Each answer a line as given; the app killed mid-survey (a new session and a new flow over the same store and folder = a
    // relaunch), going on at the next question, every answer in the file once; study mode's fields; the framework's questionnaires.
    [Category("Feedback")]
    public class SurveyFlowTests
    {
        private string _root;
        private MemoryCardStateStore _store;
        private int _randoms;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_surveys_" + Guid.NewGuid().ToString("N"));
            _store = new MemoryCardStateStore();
            _randoms = 0;
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private StudySession Session(bool study = true, bool auto = false) =>
            new StudySession(() => _store, () => _root, AppMetricEvents.Build(), "1.0.0", 7, null, () => (_randoms++ * 7 % 31) / 31.0)
            {
                StudyMode = () => study,
                AutoAssign = () => auto,
            };

        // A knowledge check of three scored questions and one typed line
        private static Questionnaire Know()
        {
            var q = new Questionnaire { id = "know", scoring = QuestionnaireScoring.Knowledge };
            q.items.Add(new QuestionnaireItem { id = "year", type = QuestionnaireItemType.Choice, correct = "b", not_sure = true,
                options = { new ChoiceOption { id = "a" }, new ChoiceOption { id = "b" } } });
            q.items.Add(new QuestionnaireItem { id = "gate", type = QuestionnaireItemType.TrueFalse, correct = "true", not_sure = true });
            q.items.Add(new QuestionnaireItem { id = "lost", type = QuestionnaireItemType.Choice, correct = "a",
                options = { new ChoiceOption { id = "a" }, new ChoiceOption { id = "b" } } });
            q.items.Add(new QuestionnaireItem { id = "one", type = QuestionnaireItemType.Text, required = false });
            return q;
        }

        private static List<Questionnaire> Questionnaires() => StandardInstruments.Build(WordFileSet.Load().Read()).Concat(new[] { Know() }).ToList();

        private static SurveyFlow Flow(StudySession s, bool study = true)
        {
            var qs = Questionnaires();
            return new SurveyFlow(() => qs, () => new SurveyPlan(), () => study, s.SessionFileText, (f, e, w, t) => s.Log(f, e, w, text: t));
        }

        private List<Dictionary<string, object>> Lines(StudySession s)
        {
            var events = SessionLineRule.Events(File.ReadAllText(s.Sink.PathOf(s.SessionId)), out int broken);
            Assert.AreEqual(0, broken);
            return events.Select(e => e.ToDictionary(p => p.Key, p => p.Value)).ToList();
        }

        private static string Get(Dictionary<string, object> line, string key) => line.TryGetValue(key, out var v) ? Convert.ToString(v) : "";

        private static void AnswerAll(QuestionnaireRun run, params string[] values)
        {
            foreach (string v in values) Assert.IsTrue(run.Answer(v), run.Run + " takes " + v);
        }

        [Test]
        public void EachAnswerWrittenAsGiven_KilledMidSurveyTwice_GoesOnAtTheNextQuestion_EveryAnswerInTheFileOnce()
        {
            var s = Session();
            s.Answer(true);
            var flow = Flow(s);
            var run = flow.Start(SurveyPlanRule.After);
            Assert.AreEqual("know.post", run.Run, "after the visit: the knowledge check first");
            AnswerAll(run, "b", "true", "a", "the arched gate");
            run = flow.Next();
            Assert.AreEqual("opinion", run.Run);
            AnswerAll(run, "4");
            int written = Lines(s).Count;

            // - killed before the comment: a relaunch reads the file and goes on at the comment
            s = Session();
            flow = Flow(s);
            run = flow.Resume();
            Assert.IsNotNull(run, "a survey left mid-way resumes");
            Assert.AreEqual(("opinion", 1, SurveyPlanRule.After), (run.Run, run.Index, flow.Moment), "the opinion, at its second question");
            Assert.AreEqual("4", run.Answers["stars"], "the stars given before the kill");
            Assert.AreEqual(written + 1, Lines(s).Count, "the relaunch wrote one line: survey resume");
            AnswerAll(run, "");
            run = flow.Next();
            Assert.AreEqual("sus", run.Run);
            AnswerAll(run, "4", "2", "5", "1", "4", "2", "3", "3", "4", "1");
            run = flow.Next();
            Assert.AreEqual("ueqs", run.Run);
            AnswerAll(run, "5", "6", "4");

            // - killed again, mid-UEQ-S
            s = Session();
            flow = Flow(s);
            run = flow.Resume();
            Assert.AreEqual(("ueqs", 3), (run.Run, run.Index));
            AnswerAll(run, "3", "2", "7", "3", "4");
            Assert.IsNull(flow.Next(), "the exit survey is not there yet: the moment is done");
            Assert.IsNull(flow.Start(SurveyPlanRule.After), "a finished moment is never asked again");
            Assert.IsNull(Flow(Session()).Resume(), "nothing left to resume");

            var lines = Lines(s);
            var answers = lines.Where(l => Get(l, "feature") == "survey" && Get(l, "ev") == "answer").Select(l => Get(l, "what")).ToList();
            Assert.AreEqual(4 + 2 + 10 + 8, answers.Count, "every question answered, one line each");
            Assert.AreEqual(answers.Count, answers.Distinct().Count(), "no answer written twice");
            var typed = lines.Single(l => Get(l, "what") == "know.post.one=text");
            Assert.AreEqual("the arched gate", Get(typed, "text"), "the typed words in the line's text");
            Assert.IsFalse(lines.Any(l => Get(l, "what").Contains("arched")), "never in what");
            string Score(string feature) => Get(lines.Single(l => Get(l, "feature") == feature), "what");
            Assert.AreEqual(("3/3", "4", "77.5", "0.5", "0"), (Score("know_post"), Score("stars"), Score("sus"), Score("ueq_p"), Score("ueq_h")));
            Assert.AreEqual(2, lines.Count(l => Get(l, "feature") == "survey" && Get(l, "ev") == "resume"));
            Assert.AreEqual(new[] { "know.post", "opinion", "sus", "ueqs" },
                lines.Where(l => Get(l, "feature") == "survey" && Get(l, "ev") == "complete").Select(l => Get(l, "what")));
        }

        [Test]
        public void BeforeTheVisit_TheKnowledgeChecksOwnRun_ScoredAsBefore_AQuestionNeedsItsAnswerFirst()
        {
            var s = Session();
            s.Answer(true);
            var flow = Flow(s);
            var run = flow.Start(SurveyPlanRule.Before);
            Assert.AreEqual("know.pre", run.Run);
            Assert.IsFalse(run.Answer("c"), "no such option: refused");
            Assert.AreEqual(0, run.Index);
            AnswerAll(run, "unsure", "false");
            Assert.AreSame(run, flow.Next(), "two questions left: the run stays");
            Assert.IsTrue(run.Back());
            AnswerAll(run, "true");
            Assert.AreEqual(2, run.Index, "a changed answer moves on to the first question with none");
            AnswerAll(run, "a", "");
            Assert.IsNull(flow.Next());
            var lines = Lines(s);
            Assert.AreEqual("2/3", Get(lines.Single(l => Get(l, "feature") == "know_pre"), "what"), "unsure is not right; the changed gate answer counts");
            Assert.AreEqual("know.pre.gate=true", Get(lines.Last(l => Get(l, "what").StartsWith("know.pre.gate")), "what"), "the last answer is the file's last");
        }

        [Test]
        public void OutsideStudyMode_OnlyTheOpinion_AndWithoutAYesNothingIsWritten()
        {
            var s = Session(study: false);
            var flow = Flow(s, study: false);
            Assert.IsNull(flow.Start(SurveyPlanRule.Before), "nothing before the visit outside study mode");
            var run = flow.Start(SurveyPlanRule.After);
            Assert.AreEqual("opinion", run.Run);
            AnswerAll(run, "5", "lovely");
            Assert.IsNull(flow.Next());
            Assert.AreEqual("", s.SessionId, "no Yes: no session");
            Assert.IsFalse(Directory.Exists(s.Sink.Folder), "no Yes: no file");
        }

        [Test]
        public void StudyMode_EveryLineSaysSo_AndCarriesTheAdaptationsVariant_AutomaticAssignmentFromTheId()
        {
            var s = Session(study: true, auto: true);
            s.Answer(true);
            bool picked = ExperimentRule.Pick(s.AnonymousId, ExperimentRule.Adapt, ExperimentRule.AdaptOptions) == ExperimentRule.On;
            Assert.AreEqual(picked, s.Adaptation, "automatic: the anonymous id's pick");
            foreach (var l in Lines(s))
            {
                Assert.AreEqual(true, l["study"], Get(l, "feature") + " says study mode");
                Assert.AreEqual(picked ? "on" : "off", ((IDictionary<string, string>)l["variant"])["adapt"]);
                Assert.AreEqual(picked ? "on" : "off", Get(l, "adapt"));
            }

            // - researcher (the default): the switch is the researcher's, untouched by a Yes; outside study mode no study nor variant
            _store = new MemoryCardStateStore();
            var r = Session(study: true, auto: false);
            r.Adaptation = false;
            r.Answer(true);
            Assert.IsFalse(r.Adaptation, "the researcher's switch kept");
            _store = new MemoryCardStateStore();
            var off = Session(study: false);
            off.Answer(true);
            Assert.IsTrue(Lines(off).All(l => !l.ContainsKey("study") && !l.ContainsKey("variant")), "outside study mode: neither field");
        }

        [Test]
        public void TheFrameworksQuestionnaires_FromTheRealWords_EveryLanguageCell_PortugueseFlaggedAsADraft_NeverReworded()
        {
            var files = WordFileSet.Load().Read();
            var qs = StandardInstruments.Build(files);
            Assert.AreEqual(new[] { "opinion", "sus", "ueqs" }, qs.Select(q => q.id));
            var sus = qs[1];
            var ueqs = qs[2];
            Assert.AreEqual((10, 8), (sus.items.Count, ueqs.items.Count));
            var words = sus.items.SelectMany(i => new[] { (i.id, i.text), (i.id, i.lo), (i.id, i.hi) })
                .Concat(ueqs.items.SelectMany(i => new[] { (i.id, i.lo), (i.id, i.hi) }));
            foreach (var (id, cells) in words)
                foreach (string lang in new[] { "en", "pt" })
                        Assert.IsNotEmpty(cells.FirstOrDefault(c => c.key == lang)?.value ?? "", id + " has its " + lang + " words");
            Assert.AreEqual("I think that I would like to use this app frequently.", sus.items[0].text.Single(c => c.key == "en").value, "the Lab's wording, 'app' for 'system'");
            Assert.AreEqual(("obstructive", "supportive"), (ueqs.items[0].lo.Single(c => c.key == "en").value, ueqs.items[0].hi.Single(c => c.key == "en").value));
            Assert.IsTrue(sus.standard && ueqs.standard);
            CollectionAssert.AreEqual(new[] { "pt" }, sus.draft_languages, "Portuguese is a draft until SUS-PT is put in");
            CollectionAssert.AreEqual(new[] { "pt" }, ueqs.draft_languages);

            // - a wall's or an app's rewording never holds a standard instrument's word
            var standardKeys = new HashSet<string>(StandardInstruments.WordKeys().Where(k => k.StartsWith("fb_sus_") || k.StartsWith("fb_ueq_")));
            var rewordings = Directory.GetDirectories(Path.Combine(Application.dataPath, "Apps"))
                .SelectMany(w => new[] { Path.Combine(w, "Data", "words"), Path.Combine(w, "Data", "app", "words") })
                .Where(Directory.Exists).SelectMany(d => Directory.GetFiles(d, "*.json")).ToList();
            Assert.Greater(rewordings.Count, 0, "rewording files scanned");
            foreach (string f in rewordings)
            {
                var file = JsonUtility.FromJson<WordFile>(File.ReadAllText(f));
                var held = (file?.words ?? new List<WordEntry>()).Select(w => w.key).Where(standardKeys.Contains).ToList();
                Assert.IsEmpty(held, f + " rewords a standard instrument's words");
            }
        }
    }
}
