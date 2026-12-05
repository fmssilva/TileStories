using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The surveys' pure rules: scores, answers, plan, resume and the study sheet.
    // Expected scores, hashes and the sheet's Lab columns come from running the Lab's own feedback-plan.js in Node (2026-12-05).
    [Category("Feedback")]
    public class FeedbackRulesTests
    {
        private static Questionnaire Sus() => StandardInstruments.Build(null).Single(q => q.id == StandardInstruments.SusId);
        private static Questionnaire Ueqs() => StandardInstruments.Build(null).Single(q => q.id == StandardInstruments.UeqsId);

        private static Dictionary<string, string> Answers(params int[] values) =>
            values.Select((v, i) => (Key: (i + 1).ToString(), Value: v.ToString())).ToDictionary(x => x.Key, x => x.Value);

        // A knowledge check: two choices and a true/false scored, one typed line not scored
        private static Questionnaire Know()
        {
            var q = new Questionnaire { id = "know", scoring = QuestionnaireScoring.Knowledge };
            q.items.Add(new QuestionnaireItem { id = "year", type = QuestionnaireItemType.Choice, correct = "b", not_sure = true,
                options = { new ChoiceOption { id = "a" }, new ChoiceOption { id = "b" }, new ChoiceOption { id = "c" } } });
            q.items.Add(new QuestionnaireItem { id = "gate", type = QuestionnaireItemType.TrueFalse, correct = "true", not_sure = true });
            q.items.Add(new QuestionnaireItem { id = "lost", type = QuestionnaireItemType.Choice, correct = "a",
                options = { new ChoiceOption { id = "a" }, new ChoiceOption { id = "b" } } });
            q.items.Add(new QuestionnaireItem { id = "one", type = QuestionnaireItemType.Text, required = false });
            return q;
        }

        private static List<(string, string)> Scores(Questionnaire q, Dictionary<string, string> a, bool after = true) =>
            QuestionnaireScoreRule.Scores(q, a, after).Select(s => (s.Feature, s.What)).ToList();

        [Test]
        public void Sus_TheLabsScores_TheEvenItemsReversed_NoneWithAnAnswerMissing()
        {
            Assert.AreEqual(new[] { ("sus", "100") }, Scores(Sus(), Answers(5, 1, 5, 1, 5, 1, 5, 1, 5, 1)));
            Assert.AreEqual(new[] { ("sus", "50") }, Scores(Sus(), Answers(3, 3, 3, 3, 3, 3, 3, 3, 3, 3)));
            Assert.AreEqual(new[] { ("sus", "77.5") }, Scores(Sus(), Answers(4, 2, 5, 1, 4, 2, 3, 3, 4, 1)));
            Assert.IsEmpty(Scores(Sus(), Answers(4, 2, 5)), "three answers: no score (the Lab's null)");
            Assert.IsEmpty(Scores(Sus(), Answers(1, 1, 1, 1, 1, 1, 1, 1, 1, 6)), "a 6 on a 1-5 scale: no score");
            Assert.AreEqual(5, Sus().items.Count(i => i.reversed), "the even five reversed");
            Assert.IsTrue(Sus().items.Where((i, n) => n % 2 == 1).All(i => i.reversed));
        }

        [Test]
        public void UeqS_PragmaticAndHedonic_RoundedAsTheLabRounds()
        {
            Assert.AreEqual(new[] { ("ueq_p", "3"), ("ueq_h", "-3") }, Scores(Ueqs(), Answers(7, 7, 7, 7, 1, 1, 1, 1)));
            Assert.AreEqual(new[] { ("ueq_p", "0.5"), ("ueq_h", "0") }, Scores(Ueqs(), Answers(5, 6, 4, 3, 2, 7, 3, 4)));
            Assert.AreEqual(new[] { ("ueq_p", "-0.5"), ("ueq_h", "0") }, Scores(Ueqs(), Answers(3, 3, 4, 4, 4, 4, 4, 4)));
            var half = QuestionnaireScoreRule.UeqsScore(new[] { 1, 2, 2, 2, 4, 4, 4, 4 }.Select((v, i) => ((int?)v, i < 4 ? "p" : "h")).ToList());
            Assert.AreEqual((-2.25, 0.0, -1.12), half, "overall -1.125 -> -1.12: half up below zero too (Math.round)");
            Assert.IsEmpty(Scores(Ueqs(), Answers(7, 7, 7)), "three answers: no score");
        }

        [Test]
        public void Knowledge_RightOverScored_UnsureIsNotRight_BeforeAndAfterTheirOwnFeatures()
        {
            var a = new Dictionary<string, string> { ["year"] = "b", ["gate"] = "unsure", ["lost"] = "a", ["one"] = "the gate" };
            Assert.AreEqual(new[] { ("know_post", "2/3") }, Scores(Know(), a, after: true));
            Assert.AreEqual(new[] { ("know_pre", "2/3") }, Scores(Know(), a, after: false));
            Assert.AreEqual(new[] { ("know_pre", "0/3") }, Scores(Know(), new Dictionary<string, string>(), after: false), "nothing right");
        }

        [Test]
        public void Stars_TheStarsItemsAnswer()
        {
            var opinion = StandardInstruments.Build(null).Single(q => q.id == StandardInstruments.OpinionId);
            Assert.AreEqual(new[] { ("stars", "4") }, Scores(opinion, new Dictionary<string, string> { ["stars"] = "4", ["comment"] = "" }));
            Assert.IsFalse(opinion.study_only, "the opinion is asked outside study mode too");
        }

        [Test]
        public void Answers_EachTypeTakesOnlyItsValues_AnOptionalOneMayBeLeft()
        {
            var k = Know();
            var sus1 = Sus().items[0];
            Assert.IsTrue(SurveyAnswerRule.Valid(sus1, "1") && SurveyAnswerRule.Valid(sus1, "5"));
            Assert.IsFalse(SurveyAnswerRule.Valid(sus1, "0") || SurveyAnswerRule.Valid(sus1, "6") || SurveyAnswerRule.Valid(sus1, "") || SurveyAnswerRule.Valid(sus1, "3.5") || SurveyAnswerRule.Valid(sus1, "+3"));
            Assert.IsTrue(SurveyAnswerRule.Valid(k.items[0], "c") && SurveyAnswerRule.Valid(k.items[0], "unsure"));
            Assert.IsFalse(SurveyAnswerRule.Valid(k.items[0], "d"), "no such option");
            Assert.IsFalse(SurveyAnswerRule.Valid(k.items[2], "unsure"), "Not sure only where offered");
            Assert.IsTrue(SurveyAnswerRule.Valid(k.items[1], "false"));
            Assert.IsFalse(SurveyAnswerRule.Valid(k.items[1], "yes"));
            Assert.IsTrue(SurveyAnswerRule.Valid(k.items[3], "") && SurveyAnswerRule.Valid(k.items[3], "the gate"), "optional text: left or written");
            Assert.IsFalse(SurveyAnswerRule.Valid(k.items[3], "   "), "blank words are not an answer");
            Assert.IsFalse(SurveyAnswerRule.Valid(new QuestionnaireItem { type = QuestionnaireItemType.Text, max_chars = 5 }, "123456"), "longer than max_chars");
        }

        [Test]
        public void TheAnswersLine_RunItemValue_TypedWordsNeverInWhat_AndReadBack()
        {
            var k = Know();
            Assert.AreEqual("know.post.year=b", SurveyAnswerRule.What("know.post", k.items[0], "b"));
            Assert.AreEqual("know.post.one=text", SurveyAnswerRule.What("know.post", k.items[3], "the gate"), "a typed answer: its words go to the text field");
            Assert.AreEqual("know.post.one=", SurveyAnswerRule.What("know.post", k.items[3], ""), "left: an empty value");
            Assert.IsTrue(SurveyAnswerRule.TryParse("know.post.year=b", out string run, out string item, out string value));
            Assert.AreEqual(("know.post", "year", "b"), (run, item, value));
            Assert.IsFalse(SurveyAnswerRule.TryParse("sus", out _, out _, out _), "a run's own line is no answer");
            // - the longest what the rule allows still fits the event's 40 characters
            string longest = new string('r', SurveyAnswerRule.RunIdMax) + "." + new string('i', SurveyAnswerRule.ItemIdMax) + "=" + new string('o', SurveyAnswerRule.ItemIdMax);
            Assert.LessOrEqual(longest.Length, MetricsEventRule.WhatMax);
        }

        [Test]
        public void Problems_NameWhatMakesAQuestionnaireUnusable_NoneForTheFrameworksOwn()
        {
            foreach (var q in StandardInstruments.Build(null)) Assert.IsEmpty(SurveyAnswerRule.Problems(q), q.id);
            Assert.IsEmpty(SurveyAnswerRule.Problems(Know()));
            var bad = Know();
            bad.items[0].correct = "z";
            bad.items[1].id = "year";
            bad.items[2].options.RemoveAt(1);
            bad.items[3].id = "far.too.long";
            var p = SurveyAnswerRule.Problems(bad);
            Assert.AreEqual(4, p.Count, string.Join(" | ", p));
            StringAssert.Contains("right answer is no option", p[0]);
        }

        [Test]
        public void Plan_StudyRunsTheProtocolsOrder_OutsideItOnlyTheOpinion_AMissingOneSkipped()
        {
            var qs = StandardInstruments.Build(null).Concat(new[] { Know() }).ToList();
            var plan = new SurveyPlan();
            Assert.AreEqual(new[] { "know.post", "opinion", "sus", "ueqs" }, SurveyPlanRule.Runs(plan, SurveyPlanRule.After, true, qs).Select(r => r.Run),
                "knowledge -> opinion -> SUS -> UEQ-S -> exit (no exit questionnaire yet: skipped)");
            Assert.AreEqual(new[] { "know.pre" }, SurveyPlanRule.Runs(plan, SurveyPlanRule.Before, true, qs).Select(r => r.Run), "context (none yet), the knowledge check");
            Assert.AreEqual(new[] { "opinion" }, SurveyPlanRule.Runs(plan, SurveyPlanRule.After, false, qs).Select(r => r.Run), "outside study mode: the opinion only");
            Assert.IsEmpty(SurveyPlanRule.Runs(plan, SurveyPlanRule.Before, false, qs), "outside study mode: nothing before the visit");
            Assert.AreEqual(new[] { "sus", "opinion" }, SurveyPlanRule.Runs(new SurveyPlan { after = new List<string> { "sus", "opinion" } },
                SurveyPlanRule.After, true, qs).Select(r => r.Run), "the order is the plan's (data)");
        }

        // A session file's lines, as SessionLineRule writes and reads them
        private static List<List<KeyValuePair<string, object>>> Lines(params (string Feature, string Ev, string What, string Text)[] lines) =>
            SessionLineRule.Events(string.Join("\n", lines.Select(l => SessionLineRule.Line(new MetricsEvent { V = 1, Feature = l.Feature, Ev = l.Ev, What = l.What, Text = l.Text ?? "" }))), out _);

        [Test]
        public void Resume_TheFileSaysWhereEachRunStands_TheLastAnswerWins_ABrokenLastLineIsSkipped()
        {
            var lines = Lines(("session", "start", "", null), ("survey", "start", "know.post", null), ("survey", "answer", "know.post.year=a", null),
                ("survey", "answer", "know.post.gate=true", null), ("survey", "answer", "know.post.year=b", null), ("survey", "answer", "know.post.one=text", "the gate"),
                ("survey", "complete", "know.post", null), ("survey", "start", "opinion", null), ("survey", "answer", "opinion.stars=4", null));
            var states = SurveyResumeRule.Read(lines);
            Assert.IsTrue(states["know.post"].Completed);
            Assert.AreEqual("b", states["know.post"].Answers["year"], "changed: the last answer wins");
            Assert.AreEqual("the gate", states["know.post"].Answers["one"], "a typed answer's words, from the line's text");
            Assert.IsTrue(states["opinion"].Started && !states["opinion"].Completed);
            var runs = new[] { "know.post", "opinion", "sus" };
            Assert.AreEqual(1, SurveyResumeRule.NextRun(runs, states), "the opinion goes on");
            Assert.IsTrue(SurveyResumeRule.InProgress(runs, states));
            var opinion = StandardInstruments.Build(null).Single(q => q.id == "opinion");
            Assert.AreEqual(1, SurveyResumeRule.NextItem(opinion, states["opinion"].Answers), "at the next question: the comment");
            // - an app killed mid-write: the half line is skipped, everything before it kept
            string text = string.Join("\n", lines.Select(l => SessionLineRule.Line(new MetricsEvent
            {
                Feature = l.First(p => p.Key == "feature").Value.ToString(), Ev = l.First(p => p.Key == "ev").Value.ToString(),
                What = l.FirstOrDefault(p => p.Key == "what").Value as string ?? "", Text = l.FirstOrDefault(p => p.Key == "text").Value as string ?? "",
            }))) + "\n{\"feature\":\"survey\",\"ev\":\"answ";
            var killed = SurveyResumeRule.Read(SessionLineRule.Events(text, out int broken));
            Assert.AreEqual(1, broken);
            Assert.AreEqual("4", killed["opinion"].Answers["stars"]);
            Assert.IsFalse(SurveyResumeRule.InProgress(runs, SurveyResumeRule.Read(Lines(("session", "start", "", null)))), "nothing started: nothing to resume");
            Assert.IsTrue(SurveyResumeRule.Done(new[] { "know.post" }, states), "a finished moment is never asked again");
        }

        [Test]
        public void StudySheet_TheLabsColumnsAsTheLabsRow_ThenTheStudysAndEachAnswer_CsvQuotedAsFbCsv()
        {
            MetricsEvent E(string t, string feature, string ev, string what = "", bool variant = false, string text = "") => new MetricsEvent
            {
                V = 1, Id = "v-1", Session = "ABC-DEF", T = t, Feature = feature, Ev = ev, What = what, Text = text, Adapt = "on",
                Variant = variant ? new Dictionary<string, string> { ["adapt"] = "on" } : null,
            };
            var events = new[]
            {
                E("2026-12-05T10:00:00.000Z", "session", "start"), E("2026-12-05T10:02:10.000Z", "card", "open", "castle"),
                E("2026-12-05T10:05:00.000Z", "tour", "complete", "", true), E("2026-12-05T10:06:00.000Z", "app", "error", "x"),
                E("2026-12-05T10:20:00.000Z", "survey", "answer", "exit.fav=text", true, "the \"gate\", at last"),
                E("2026-12-05T10:20:10.000Z", "survey", "complete", "exit", true),
                E("2026-12-05T10:20:31.000Z", "stars", "answer", "4", true), E("2026-12-05T10:21:00.000Z", "sus", "answer", "72.5", true),
            };
            var lines = SessionLineRule.Events(string.Join("\n", events.Select(SessionLineRule.Line)), out _);
            var row = StudySheetRule.Row(lines.Cast<IReadOnlyList<KeyValuePair<string, object>>>().ToList());
            // - the Lab's fbSheetRow on the same events (Node): minutes 21, opened 1, completed 1, errors 1, variant adapt=on
            var lab = new Dictionary<string, string>
            {
                ["id"] = "v-1", ["session"] = "ABC-DEF", ["first"] = "2026-12-05T10:00:00.000Z", ["last"] = "2026-12-05T10:21:00.000Z", ["minutes"] = "21",
                ["opened"] = "1", ["completed"] = "1", ["errors"] = "1", ["variant"] = "adapt=on", ["stars"] = "4", ["sus"] = "72.5", ["ueq_p"] = "", ["ueq_h"] = "",
            };
            foreach (var c in StudySheetRule.LabColumns) Assert.AreEqual(lab[c], row[c], c);
            Assert.AreEqual("on", row["adapt"]);
            Assert.AreEqual("the \"gate\", at last", row["exit.fav"], "a typed answer in its column");
            var cols = StudySheetRule.Columns(new SurveyPlan(), StandardInstruments.Build(null));
            CollectionAssert.IsSubsetOf(new[] { "sus.1", "sus.10", "ueqs.8", "opinion.stars", "opinion.comment" }, cols);
            Assert.AreEqual(StudySheetRule.LabColumns.Concat(StudySheetRule.StudyColumns), cols.Take(17));
            // - fbCsv on the Lab's own sample (Node)
            string csv = StudySheetRule.Csv(StudySheetRule.LabColumns, new[]
            {
                new Dictionary<string, string> { ["id"] = "v-1", ["session"] = "ABC-DEF", ["variant"] = "adapt=on", ["stars"] = "4", ["sus"] = "72.5" },
                new Dictionary<string, string> { ["id"] = "v-2", ["session"] = "x,y", ["variant"] = "say \"hi\"\nok" },
            });
            Assert.AreEqual("id,session,first,last,minutes,opened,completed,errors,variant,stars,sus,ueq_p,ueq_h\nv-1,ABC-DEF,,,,,,,adapt=on,4,72.5,,\nv-2,\"x,y\",,,,,,,\"say \"\"hi\"\"\nok\",,,,", csv);
            Assert.IsNull(StudySheetRule.Row(new List<IReadOnlyList<KeyValuePair<string, object>>>()), "no event: no row");
        }
    }
}
