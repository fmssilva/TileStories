using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The pure kernels of test15f [consent] and [plan]'s event (the Lab's feedback/feedback.js fbConsentDue and fbLog's gate,
    // fbStudyEnd's id, P.fb.who; feedback-plan.js fbAnonId and fbEvent)
    public class ServicesConsentTests
    {
        [Test]
        public void Due_OnceAVisit_OnlyWithMetricsOn()
        {
            Assert.IsTrue(ConsentRule.Due(true, ConsentAnswer.Unasked));
            Assert.IsFalse(ConsentRule.Due(true, ConsentAnswer.Yes));
            Assert.IsFalse(ConsentRule.Due(true, ConsentAnswer.No));
            Assert.IsFalse(ConsentRule.Due(false, ConsentAnswer.Unasked), "a wall with no analytics account never asks");
        }

        [Test]
        public void Metrics_OnlyAfterYes_NothingBeforeNorAfterNo()
        {
            Assert.IsTrue(ConsentRule.MaySend(SendKind.Metrics, ConsentAnswer.Yes, true, true, false));
            Assert.IsFalse(ConsentRule.MaySend(SendKind.Metrics, ConsentAnswer.Unasked, true, true, false), "before the answer");
            Assert.IsFalse(ConsentRule.MaySend(SendKind.Metrics, ConsentAnswer.No, true, true, false), "No thanks");
            Assert.IsFalse(ConsentRule.MaySend(SendKind.Metrics, ConsentAnswer.Yes, false, true, false), "metrics Off");
            Assert.IsFalse(ConsentRule.MaySend(SendKind.Metrics, ConsentAnswer.No, true, true, true), "a development build asks too");
        }

        [Test]
        public void CrashReports_AfterYes_OrOnADevelopmentBuild_NeverWhenOff()
        {
            Assert.IsTrue(ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.Yes, false, true, false), "the visitor's Yes, metrics Off");
            Assert.IsFalse(ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.Unasked, true, true, false));
            Assert.IsFalse(ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.No, true, true, false));
            Assert.IsTrue(ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.Unasked, true, true, true), "the developer's own device");
            Assert.IsFalse(ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.Yes, true, false, true), "crash reporting off in the build");
        }

        [Test]
        public void WhatTheVisitorSends_NeedsNoConsent_TheOpinionCarriesTheIdOnlyAfterYes()
        {
            foreach (var a in new[] { ConsentAnswer.Unasked, ConsentAnswer.Yes, ConsentAnswer.No })
            {
                Assert.IsTrue(ConsentRule.MaySend(SendKind.ContentMessage, a, false, false, false));
                Assert.IsTrue(ConsentRule.MaySend(SendKind.Opinion, a, false, false, false));
            }
            Assert.AreEqual("v-abc", ConsentRule.OpinionId(ConsentAnswer.Yes, "v-abc"));
            Assert.AreEqual("", ConsentRule.OpinionId(ConsentAnswer.No, "v-abc"));
            Assert.AreEqual(ConsentAnswer.Yes, ConsentRule.Parse("yes"));
            Assert.AreEqual(ConsentAnswer.Unasked, ConsentRule.Parse(""));
        }

        [Test]
        public void AnonymousId_VDashTenLettersOfTheAlphabet_FromTheRandomOnly()
        {
            var seq = new Queue<double>(new[] { 0.0, 0.999, 0.5, 0.1, 0.2, 0.3, 0.4, 0.6, 0.7, 0.8 });
            string id = ConsentRule.NewAnonymousId(() => seq.Dequeue());
            Assert.AreEqual("v-a9sdgkpvy3", id);
            Assert.AreEqual(12, ConsentRule.NewAnonymousId(() => 0.42).Length);
            Assert.IsTrue(ConsentRule.NewAnonymousId(() => 0.99999).Skip(2).All(c => ConsentRule.IdAlphabet.IndexOf(c) >= 0));
        }

        [Test]
        public void Event_KeepsItsSchemaOnly_AnUndeclaredPairRefused()
        {
            var visit = new MetricsVisit { Id = "v-a", Session = "K7M-3PQ", Audience = "fun", Look = "playful · dark", App = "0.99" };
            var e = MetricsEventRule.CleanDeclared(visit, EventListV1.Registry(), "card", "open", "ribeira_palace");
            Assert.AreEqual("app,aud,ev,feature,id,look,session,v,what", string.Join(",", MetricsEventRule.Pairs(e).Select(p => p.Key).OrderBy(k => k, System.StringComparer.Ordinal)));
            Assert.IsNull(MetricsEventRule.CleanDeclared(visit, EventListV1.Registry(), "card", "chat"), "an undeclared pair is refused (L2e: the six kinds retired)");
            Assert.AreEqual("v,id,session,ev,feature,what,aud,look,app", string.Join(",", MetricsEventRule.Pairs(e).Select(p => p.Key)), "in the schema's order");
        }

        [Test]
        public void Event_WhatCutAt40_MsWholeAndNeverNegative_TheVariantCopied()
        {
            var list = EventListV1.Registry(EventListV1.Reference);
            var variant = new Dictionary<string, string> { { "x_presence", "region" } };
            var visit = new MetricsVisit { Id = "v-a", Variant = variant, Study = true };
            var e = MetricsEventRule.CleanDeclared(visit, list, "route", "complete", new string('x', 50), 1234.6);
            Assert.AreEqual(40, e.What.Length);
            Assert.AreEqual(1235, e.Ms);
            Assert.AreEqual(0, MetricsEventRule.CleanDeclared(visit, list, "route", "time", "r", -5).Ms);
            Assert.AreEqual(true, e.Study);
            variant["x_presence"] = "point";
            Assert.AreEqual("region", e.Variant["x_presence"], "a copy, not the visit's own");
            Assert.IsNull(MetricsEventRule.CleanDeclared(new MetricsVisit(), list, "card", "open").Variant);
            Assert.IsNull(MetricsEventRule.CleanDeclared(new MetricsVisit(), list, "card", "open").Ms);
        }

        [Test]
        public void Who_SaidYes_AsStoredAndWritten()
        {
            Assert.AreEqual(("adult", "guardian + assent", ""), (ConsentRule.WhoWord(ConsentWho.Adult), ConsentRule.WhoWord(ConsentWho.GuardianAssent), ConsentRule.WhoWord(ConsentWho.None)), "the Lab's P.fb.who");
            foreach (var w in new[] { ConsentWho.None, ConsentWho.Adult, ConsentWho.GuardianAssent }) Assert.AreEqual(w, ConsentRule.ParseWho(ConsentRule.WhoWord(w)));
            Assert.AreEqual(ConsentWho.None, ConsentRule.ParseWho("guardian"), "a guardian's yes alone is no yes");
        }

        [Test]
        public void ChildsPath_TheGuardiansConsentThenTheAssent_AsTheLabsTaps_ANoAtAnyStepIsANo()
        {
            foreach (var c in LabStudyFixture.ConsentSteps)
            {
                var step = ConsentFlowRule.First;
                ConsentAnswer? answer = null;
                var who = ConsentWho.None;
                var outcomes = new System.Collections.Generic.List<string>();
                int started = 0;
                foreach (var t in c.Taps.Split('+'))
                {
                    var r = ConsentFlowRule.Tap(step, (ConsentTap)System.Enum.Parse(typeof(ConsentTap), t, true));
                    step = r.Step;
                    if (r.Answer.HasValue) answer = r.Answer;
                    if (r.Answer.HasValue) who = r.Who;
                    if (r.Outcome.HasValue) outcomes.Add(r.Outcome == UnpromptedOutcome.Taken ? "taken" : "notnow");
                    if (r.Starts) started++;
                }
                string stepWord = step == ConsentStep.Closed ? "" : step.ToString().ToLowerInvariant();
                Assert.AreEqual((c.Consent, c.Who, c.Step, c.Outcomes, c.Started),
                    (answer == null ? "null" : answer == ConsentAnswer.Yes ? "yes" : "no", ConsentRule.WhoWord(who), stepWord, string.Join("+", outcomes), started), "fbConsent " + c.Taps);
            }
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.Yes, ConsentWho.None), "a yes nobody said: nothing written");
            Assert.IsTrue(SessionLineRule.MayWrite(ConsentAnswer.Yes, ConsentWho.GuardianAssent), "the child's path writes after the assent");
            Assert.IsTrue(SessionLineRule.MayWrite(ConsentAnswer.Yes, ConsentWho.Adult));
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.No, ConsentWho.Adult), "declined: no file");
        }

        [Test]
        public void Ages_WhoMaySayYesAlone_StudyOrMetrics_AsData_TheStepsWords()
        {
            var f = new TileStories.Feedback.FeedbackSettings();
            Assert.AreEqual((LabStudyFixture.AgeStudy, LabStudyFixture.AgeMetrics), (f.ages.study, f.ages.metrics), "D.app.feedback.ages: 18 and 13");
            Assert.AreEqual(18, ConsentFlowRule.AloneAge(true, f.ages.study, f.ages.metrics), "study mode: the study's");
            Assert.AreEqual(13, ConsentFlowRule.AloneAge(false, f.ages.study, f.ages.metrics), "else the metrics'");
            Assert.AreEqual(16, ConsentFlowRule.AloneAge(true, 16, 13), "the ethics approval may change it");
            Assert.AreEqual(18, ConsentFlowRule.AloneAge(false, 18, 0), "none set: 18");
            CollectionAssert.AreEqual(new[] { "fb_consent_study_l0", "fb_consent_l1", "fb_consent_l2", "fb_consent_l3", "fb_consent_l4" }, ConsentFlowRule.Lines(ConsentStep.Adult, true));
            CollectionAssert.AreEqual(new[] { "fb_guardian_line", "fb_consent_l1", "fb_consent_l2", "fb_consent_l3" }, ConsentFlowRule.Lines(ConsentStep.Guardian, false));
            CollectionAssert.AreEqual(new[] { "fb_assent_l1", "fb_assent_l2", "fb_assent_l3" }, ConsentFlowRule.Lines(ConsentStep.Assent, true), "a child's words, never the study's line");
            Assert.AreEqual(("fb_guardian_eye", "fb_guardian_title", "fb_guardian_yes", "fb_consent_no"), ConsentFlowRule.Words(ConsentStep.Guardian));
            Assert.AreEqual(("fb_assent_eye", "fb_assent_title", "fb_assent_yes", "fb_assent_no"), ConsentFlowRule.Words(ConsentStep.Assent));
            Assert.AreEqual("fb_consent_title", ConsentFlowRule.Words(ConsentStep.Adult).Title);
        }
    }
}
