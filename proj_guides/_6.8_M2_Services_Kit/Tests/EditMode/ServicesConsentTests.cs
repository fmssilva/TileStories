using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The pure kernels of test15f [consent] and [plan]'s event (the Lab's feedback/feedback.js fbConsentDue and fbLog's gate,
    // fbStudyEnd's id; feedback-plan.js fbAnonId and fbEvent)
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
        public void Event_KeepsItsSchemaOnly_AnUnknownKindRefused()
        {
            var visit = new MetricsVisit { Id = "v-a", Session = "s-1", Audience = "fun", Look = "playful . dark", App = "Lab 0.98" };
            var e = MetricsEventRule.Clean(visit, "open", "card", "ribeira_palace");
            Assert.AreEqual("app,aud,ev,feature,id,look,session,v,what", string.Join(",", MetricsEventRule.Pairs(e).Select(p => p.Key).OrderBy(k => k, System.StringComparer.Ordinal)));
            Assert.IsNull(MetricsEventRule.Clean(visit, "chat", "card"), "an unknown event is refused");
            Assert.AreEqual("v,id,session,ev,feature,what,aud,look,app", string.Join(",", MetricsEventRule.Pairs(e).Select(p => p.Key)), "in the schema's order");
        }

        [Test]
        public void Event_WhatCutAt40_MsWholeAndNeverNegative_TheVariantCopied()
        {
            var variant = new Dictionary<string, string> { { "x_presence", "region" } };
            var visit = new MetricsVisit { Id = "v-a", Variant = variant, Study = true };
            var e = MetricsEventRule.Clean(visit, "complete", "route", new string('x', 50), 1234.6);
            Assert.AreEqual(40, e.What.Length);
            Assert.AreEqual(1235, e.Ms);
            Assert.AreEqual(0, MetricsEventRule.Clean(visit, "time", "route", "r", -5).Ms);
            Assert.AreEqual(true, e.Study);
            variant["x_presence"] = "point";
            Assert.AreEqual("region", e.Variant["x_presence"], "a copy, not the visit's own");
            Assert.IsNull(MetricsEventRule.Clean(new MetricsVisit(), "open", "card").Variant);
            Assert.IsNull(MetricsEventRule.Clean(new MetricsVisit(), "open", "card").Ms);
        }
    }
}
