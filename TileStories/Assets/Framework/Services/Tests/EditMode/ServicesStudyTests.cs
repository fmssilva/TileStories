using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The study's instruments (_6.0 §4.2 M2a, §4.6, §9 Privacy; the Lab's services/study-plan.js, study.js, feedback-plan.js fbEvent, round
    // L2e): the readable session id, the declared event list (the frozen reference, each owner registers its own), the one line an event
    // (compared with the Lab's own lines: LabStudyFixture), the events' contents, what a remote sender may carry, the local sink
    [Category("Services")]
    public class ServicesStudyTests
    {
        private static MetricsVisit Visit(bool study = false) => new MetricsVisit
        {
            Id = "v-a9sdgkpvy3", Session = "K7M-3PQ", Audience = "fun", Look = "playful · dark", Length = "classic", Lang = "pt", Adapt = "on",
            Study = study, App = LabStudyFixture.Version, Build = LabStudyFixture.Build,
        };

        [Test]
        public void SessionId_TheLabsOwnIds_SixReadableCharacters_TypedFormsNormalized_TheVersionStamp()
        {
            for (int i = 0; i < LabStudyFixture.IdRandoms.Length; i++)
            {
                var seq = LabStudyFixture.IdRandoms[i];
                int k = 0;
                Assert.AreEqual(LabStudyFixture.SessionIds[i], SessionIdRule.New(() => seq[k++ % seq.Length]), "studySessionId on the same randoms");
            }
            Assert.AreEqual((LabStudyFixture.Alphabet, LabStudyFixture.IdLength), (SessionIdRule.Alphabet, SessionIdRule.Length));
            Assert.IsTrue(SessionIdRule.IsValid(SessionIdRule.New(() => 0.42)));
            Assert.IsFalse("IL0O1".Any(c => SessionIdRule.Alphabet.IndexOf(c) >= 0), "no look-alikes");
            Assert.AreEqual("K7M-3PQ", SessionIdRule.Normalize(" k7m 3pq "));
            Assert.AreEqual("K7M-3PQ", SessionIdRule.Normalize("K7M3PQ"));
            Assert.AreEqual("", SessionIdRule.Normalize("K7M-3P0"), "a zero is not in the alphabet");
            Assert.AreEqual("", SessionIdRule.Normalize("K7M-3PQX"));
            Assert.IsFalse(SessionIdRule.IsValid("s-lz3k9"), "the old time-based session is not readable");
            Assert.AreEqual(LabStudyFixture.Stamp, SessionIdRule.AppStamp(LabStudyFixture.Version, LabStudyFixture.Build), "Help and about's version (studyVersion)");
        }

        [Test]
        public void EventList_TheReferenceIsTheLabsOwnPlusPlaceTap_V1IsM2aAndTheMark()
        {
            var lab = LabStudyFixture.Events.Select(f => f.Feature + ":" + string.Join("+", f.Evs) + ":" + f.Block + ":" + f.Fields).ToArray();
            // - Unity ahead of the Lab: time travel (travel, travel_end) declared in Unity first (M4, 2026-12-04); the Lab's line is the old
            //   one until its parity round (__mixed_TODOs.md)
            // - the voice's events (M5a) are Unity's own too: the Lab logs none; the tour end's answers (M5a2) are Unity's first; the
            //   surveys' lines and the knowledge scores (M13a) are Unity's first too; so are link and show (U-MD16a, MD-428)
            var unityFirst = new[] { "place", "voice", "survey", "know_pre", "know_post", "link", "show" };
            var kit = EventListV1.Reference.Where(d => !unityFirst.Contains(d.Feature))
                .Select(d => d.Feature == "time" ? "time:change:M4:what: the axis = the year, by whom"
                    : d.Feature == "tour" ? "tour:start+step+skip+stop+complete:M5a:what: the step; skip = a step left before its line ended"
                    : d.Feature + ":" + string.Join("+", d.Evs) + ":" + d.Block + ":" + d.Fields).ToArray();
            Assert.AreEqual(lab, kit, "STUDY_EVENTS: features, events, blocks and fields in the Lab's order");
            var time = EventListV1.Reference.Single(d => d.Feature == "time");
            Assert.AreEqual(("change+travel+travel_end", "M4", "WallTime"), (string.Join("+", time.Evs), time.Block, time.Owner), "time travel, Unity's own");
            var voice = EventListV1.Reference.Single(d => d.Feature == "voice");
            Assert.AreEqual(("live+cached+none", "M5a", "Guide"), (string.Join("+", voice.Evs), voice.Block, voice.Owner), "the voice's events, Unity's own");
            var tour = EventListV1.Reference.Single(d => d.Feature == "tour");
            Assert.AreEqual(("start+step+skip+stop+complete+answer", "Guide"), (string.Join("+", tour.Evs), tour.Owner), "the tour end's answers, Unity's first");
            var place = EventListV1.Reference.Single(d => d.Feature == "place");
            Assert.AreEqual(("tap", "M2a", "Wall"), (string.Join("+", place.Evs), place.Block, place.Owner), "place tap kept (D3), before card");
            Assert.IsTrue(EventListV1.Reference.All(d => d.Owner != ""), "each feature names the owner that registers it");
            Assert.AreEqual("session app profile place card search frame study unprompted", string.Join(" ", EventListV1.V1.Select(d => d.Feature)), "the v1 freeze");
            var list = EventListV1.Registry();
            Assert.IsNull(MetricsEventRule.CleanDeclared(Visit(), list, "card", "chat"), "an undeclared pair is refused");
            Assert.IsNull(MetricsEventRule.CleanDeclared(Visit(), list, "tour", "start"), "M5a's events wait for M5a");
            list.Register(EventListV1.Reference.Single(d => d.Feature == "tour"));
            Assert.IsNotNull(MetricsEventRule.CleanDeclared(Visit(), list, "tour", "start"));
            Assert.Throws<ArgumentException>(() => list.Register(new MetricEventDecl("card", new[] { "open" }, "M8", "")));
            Assert.AreEqual(0, MetricsEventRule.CleanDeclared(Visit(), list, "card", "close", n: -2).N, "a count is never negative");
        }

        [Test]
        public void EventList_OwnersRegisterTheirOwn_TheParityCheckNamesEachGap()
        {
            var composed = new MetricEventList();
            foreach (var d in EventListV1.Reference.Where(x => x.Block == EventListV1.M2a)) composed.Register(new MetricEventDecl(d.Feature, d.Evs, d.Block, d.Fields, d.Owner));
            Assert.AreEqual(0, EventListV1.Differences(composed, EventListV1.Reference, new[] { "M2a" }).Count, "M2a's owners composed: the reference's");
            CollectionAssert.AreEqual(new[] { "study: not registered (Services, M2b)" }, EventListV1.Differences(composed, null, new[] { "M2a", "M2b" }));
            var gaps = new MetricEventList();
            gaps.Register(new MetricEventDecl("card", new[] { "open" }, "M2a", "", "Card"));
            gaps.Register(new MetricEventDecl("search", new[] { "use" }, "M2a", "", "Services"));
            gaps.Register(new MetricEventDecl("chat", new[] { "send" }, "M2a", "", "Guide"));
            var d0 = EventListV1.Differences(gaps, null, new[] { "M2a" });
            CollectionAssert.Contains(d0, "card: events open, the reference open close");
            CollectionAssert.Contains(d0, "search: owner Services, the reference Find");
            CollectionAssert.Contains(d0, "chat: not in the reference");
            CollectionAssert.Contains(d0, "place: not registered (Wall, M2a)");
            CollectionAssert.DoesNotContain(d0, "tour: not registered (Guide, M5a)", "a block not built yet is not a gap");
        }

        [Test]
        public void Lines_AreTheLabsOwn_FieldByField_TheUndeclaredDropped()
        {
            // - plus Unity's `text` after what (a typed survey answer, M13a; local only): the Lab's parity is a TODO
            CollectionAssert.AreEqual(LabStudyFixture.Fields, MetricsEventRule.Fields.Where(f => f != "text"), "FB_EVENT_FIELDS, in order");
            Assert.AreEqual("text", MetricsEventRule.Fields[System.Array.IndexOf(MetricsEventRule.Fields, "what") + 1]);
            var list = EventListV1.Registry();
            foreach (var c in LabStudyFixture.Lines)
            {
                var v = new MetricsVisit
                {
                    Id = c.Id, Session = c.Session, Audience = c.Aud, Look = c.Look, Length = c.Len, Lang = c.Lang, Adapt = c.Adapt, Cond = c.Cond, Study = c.Study,
                    App = LabStudyFixture.Version, Build = LabStudyFixture.Build,
                    Variant = c.Variant == "" ? null : c.Variant.Split(',').ToDictionary(p => p.Split('=')[0], p => p.Split('=')[1]),
                };
                var e = MetricsEventRule.CleanDeclared(v, list, c.Feature, c.Ev, c.What, double.IsNaN(c.Ms) ? (double?)null : c.Ms, c.N < 0 ? (int?)null : c.N, c.T);
                if (c.Feature == "place")
                {
                    Assert.AreEqual("null", c.Line, "the Lab has no place tap");
                    StringAssert.Contains("\"ev\":\"tap\",\"feature\":\"place\"", SessionLineRule.Line(e), "the kit keeps it (D3)");
                    continue;
                }
                Assert.AreEqual(c.Line, e == null ? "null" : SessionLineRule.Line(e), c.Feature + " " + c.Ev);
            }
        }

        [Test]
        public void Events_WhatEachCarries_AsTheLabsStudyJs()
        {
            foreach (var c in LabStudyFixture.ProfileChanges)
                Assert.AreEqual(c.What, StudyEventRule.ProfileChangeWhat(c.Field, c.Value, c.Source) ?? "null", "profileChanged " + c.Field + " from " + c.Source);
            foreach (var c in LabStudyFixture.FrameP95)
                Assert.AreEqual(c.P95, StudyEventRule.FrameP95(c.Frames), "studyFrameFlush");
            Assert.IsNull(StudyEventRule.FrameP95(new double[0]), "no frame: no event");
            Assert.AreEqual(("yes · adult", "yes · guardian + assent", "yes · adult"),
                (StudyEventRule.ConsentWhat(ConsentWho.Adult), StudyEventRule.ConsentWhat(ConsentWho.GuardianAssent), StudyEventRule.ConsentWhat(ConsentWho.None)), "fbStart's consent line");
            Assert.AreEqual("fun/classic/playful/pt", StudyEventRule.StartWhat("fun", "classic", "playful", "pt"), "studyStartLog");
            Assert.AreEqual(("on", "off"), (StudyEventRule.Adapt(true), StudyEventRule.Adapt(false)));
            CollectionAssert.AreEqual(new[] { ("app", "consent"), ("session", "start") }, StudyEventRule.AtYes, "test15q: the consent, then the session's start");
            Assert.AreEqual("shown taken notnow ignored", string.Join(" ", new[] { UnpromptedOutcome.Shown, UnpromptedOutcome.Taken, UnpromptedOutcome.NotNow, UnpromptedOutcome.Ignored }.Select(StudyEventRule.UnpromptedEv)));
            Assert.IsNull(StudyEventRule.UnpromptedEv(UnpromptedOutcome.Ended));
            Assert.IsNull(StudyEventRule.UnpromptedEv(UnpromptedOutcome.Played));
            Assert.IsTrue(StudyEventRule.MayEnd("K7M-3PQ", ConsentAnswer.Yes));
            Assert.IsFalse(StudyEventRule.MayEnd("", ConsentAnswer.Yes), "no session open");
            Assert.IsFalse(StudyEventRule.MayEnd("K7M-3PQ", ConsentAnswer.No));
            var t0 = new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc);
            Assert.AreEqual((1800000.0, 0.0), (StudyEventRule.EndMs(t0, t0.AddMinutes(30)), StudyEventRule.EndMs(null, t0)), "from the file's first event");
            Assert.AreEqual(2, StudyEventRule.BlocksReached(new[] { 0.0, 300, 900, 1500 }, 600 + 300), "tops the deepest scroll passed (900 not passed)");
            Assert.IsTrue(StudyEventRule.SearchTextDue("la", ""));
            Assert.IsFalse(StudyEventRule.SearchTextDue("l", ""), "one character");
            Assert.IsFalse(StudyEventRule.SearchTextDue("lamp", "lamp"), "never twice the same");
        }

        [Test]
        public void Privacy_TheStudysFieldsStayInTheLocalFile_ARemoteSenderGetsThemOnlyInStudyMode()
        {
            CollectionAssert.AreEqual(LabStudyFixture.RemoteDropped, MetricsEventRule.ProfileFields, "fbLog's remote copy drops these");
            var list = EventListV1.Registry();
            var v = Visit();
            v.Cond = "A";
            var e = MetricsEventRule.CleanDeclared(v, list, "card", "open", "ribeira_palace");
            var remote = MetricsEventRule.ForRemote(e);
            Assert.AreEqual("", remote.Aud + remote.Look + remote.Len + remote.Lang + remote.Adapt + remote.Cond, "outside study mode: none of the six");
            Assert.AreEqual(("fun", "pt", "on", "A"), (e.Aud, e.Lang, e.Adapt, e.Cond), "the local event keeps them (a copy was cleaned)");
            Assert.AreEqual("v,id,session,ev,feature,what,app,build", string.Join(",", MetricsEventRule.Pairs(remote).Select(p => p.Key)));
            var study = MetricsEventRule.ForRemote(MetricsEventRule.CleanDeclared(Visit(true), list, "card", "open", "x"));
            Assert.AreEqual(("fun", "playful · dark", "classic", "pt", "on"), (study.Aud, study.Look, study.Len, study.Lang, study.Adapt), "study mode, under the study's consent");
        }

        [Test]
        public void Privacy_ATypedSurveyAnswer_StaysInTheLocalFile_NeverSent_InAnyMode()
        {
            var list = EventListV1.Registry(EventListV1.Reference);
            foreach (bool studyMode in new[] { false, true })
            {
                var e = MetricsEventRule.CleanDeclared(Visit(studyMode), list, "survey", "answer", "exit.fav=text", text: "the arched gate");
                Assert.AreEqual("the arched gate", e.Text, "the local event keeps the words");
                StringAssert.Contains("\"text\":\"the arched gate\"", SessionLineRule.Line(e), "the session's file holds them");
                var remote = MetricsEventRule.ForRemote(e);
                Assert.AreEqual("", remote.Text, "study mode " + studyMode + ": a remote copy never carries them");
                Assert.IsFalse(MetricsEventRule.Pairs(remote).Any(p => p.Key == "text"));
                Assert.AreEqual("the arched gate", e.Text, "a copy was cleaned");
            }
            CollectionAssert.AreEqual(new[] { "text" }, MetricsEventRule.LocalOnlyFields);
            var longText = MetricsEventRule.CleanDeclared(Visit(true), list, "survey", "answer", "exit.fav=text", text: new string('x', MetricsEventRule.TextMax + 5));
            Assert.AreEqual(MetricsEventRule.TextMax, longText.Text.Length, "capped");
        }

        [Test]
        public void Experiment_TheLabsHashAndPick_TheSameIdAlwaysTheSameOption()
        {
            // - the Lab's fbHash / fbPick, run in Node on the Lab's own feedback-plan.js (2026-12-05)
            Assert.AreEqual(new uint[] { 2166136261, 1073185832, 2676081032, 3900332208 },
                new[] { "", "v-abc|adapt", "v-k7m3pq2xyz|adapt", "\u00e7\u00e3o" }.Select(ExperimentRule.Hash).ToArray());
            Assert.AreEqual("off on off on off on off on",
                string.Join(" ", new[] { "v-a", "v-b", "v-c", "v-d", "v-e", "v-f", "v-g", "v-h" }.Select(id => ExperimentRule.Pick(id, ExperimentRule.Adapt, ExperimentRule.AdaptOptions))));
            Assert.IsNull(ExperimentRule.Pick("v-a", "x", new string[0]));
            Assert.AreEqual("on", ExperimentRule.Variant(true)["adapt"]);
        }

        [Test]
        public void Sink_OneJsonLineAnEvent_ReadBack_NothingWithoutConsent_ABrokenLastLineSkipped()
        {
            Assert.IsTrue(SessionLineRule.MayWrite(ConsentAnswer.Yes));
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.No), "consent declined: no file written");
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.Unasked), "nor before the answer");
            Assert.AreEqual("tilestories-session-K7M-3PQ.jsonl", SessionLineRule.FileName("K7M-3PQ"), "studyExport's file name");
            var list = EventListV1.Registry();
            var v = Visit(true);
            v.Variant = new Dictionary<string, string> { { "x_presence", "region" } };
            var start = MetricsEventRule.CleanDeclared(v, list, "session", "start", StudyEventRule.StartWhat("fun", "classic", "playful", "pt"), t: "2026-12-17T10:00:00Z");
            var err = MetricsEventRule.CleanDeclared(v, list, "app", "error", "a \"quoted\"\nline\\ error", t: "2026-12-17T10:01:00Z");
            string a = SessionLineRule.Line(start), b = SessionLineRule.Line(err);
            Assert.IsFalse(b.Contains("\n"), "one line");
            var events = SessionLineRule.Events(a + "\n" + b + "\n" + "{\"v\":1,\"ev\":\"op", out int broken);
            Assert.AreEqual((2, 1), (events.Count, broken), "the app killed mid-write loses one line");
            Assert.AreEqual("a \"quoted\"\nline\\ error", events[1].First(p => p.Key == "what").Value);
            Assert.AreEqual(1L, events[0].First(p => p.Key == "v").Value);
            Assert.AreEqual(212L, events[0].First(p => p.Key == "build").Value, "the build, a number");
            Assert.AreEqual("on", events[0].First(p => p.Key == "adapt").Value, "the adaptation switch on every line");
            Assert.AreEqual("region", ((Dictionary<string, string>)events[0].First(p => p.Key == "variant").Value)["x_presence"]);
            Assert.AreEqual(true, events[0].First(p => p.Key == "study").Value);
            Assert.IsNull(SessionLineRule.Read("[1,2]"));
            Assert.IsNull(SessionLineRule.Read("{\"a\":1} x"));
        }
    }
}
