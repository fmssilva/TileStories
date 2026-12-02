using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Part 5, the study's instruments (_6.0 §4.2 M2a, §4.6, §9 Privacy): the readable session id, the declared event list v1, the local
    // sink's line (one JSON line per event, nothing written without consent), what a remote sender may carry
    public class ServicesStudyTests
    {
        private static MetricsVisit Visit(bool study = false) => new MetricsVisit
        {
            Id = "v-a9sdgkpvy3", Session = "K7M-3PQ", Audience = "fun", Look = "playful . dark", Length = "normal", Lang = "pt",
            Study = study, App = SessionIdRule.AppStamp("0.99", 212),
        };

        [Test]
        public void SessionId_SixReadableCharacters_AAA_AAA_TypedFormsNormalized()
        {
            var seq = new Queue<double>(new[] { 0.0, 0.999, 0.5, 0.1, 0.2, 0.3 });
            Assert.AreEqual("A9S-DGK", SessionIdRule.New(() => seq.Dequeue()));
            Assert.IsTrue(SessionIdRule.IsValid(SessionIdRule.New(() => 0.42)));
            Assert.IsFalse("IL0O1".Any(c => SessionIdRule.Alphabet.IndexOf(c) >= 0), "no look-alikes");
            Assert.AreEqual("K7M-3PQ", SessionIdRule.Normalize(" k7m 3pq "));
            Assert.AreEqual("K7M-3PQ", SessionIdRule.Normalize("K7M3PQ"));
            Assert.AreEqual("", SessionIdRule.Normalize("K7M-3P0"), "a zero is not in the alphabet");
            Assert.AreEqual("", SessionIdRule.Normalize("K7M-3PQX"));
            Assert.IsFalse(SessionIdRule.IsValid("s-lz3k9"), "the Lab's time-based session is not readable");
            Assert.AreEqual("0.99 (212)", SessionIdRule.AppStamp("0.99", 212), "the version and build, in Help and about and every event");
        }

        [Test]
        public void EventList_M2asRow_OnlyADeclaredPairIsWritten_ABlockAddsItsOwn()
        {
            var list = EventListV1.Registry();
            Assert.AreEqual("session:start+end app:consent+error place:tap card:open+close search:use frame:perf study:mark",
                string.Join(" ", list.All.Select(f => f.Feature + ":" + string.Join("+", f.Evs))), "_6.0 §4.6's M2a row (the mark: M2b)");
            var close = MetricsEventRule.CleanDeclared(Visit(), list, "card", "close", "ribeira_palace", 41234.4, 6, "2026-12-17T10:00:00Z");
            Assert.AreEqual((41234, 6, "K7M-3PQ", "0.99 (212)"), (close.Ms.Value, close.N.Value, close.Session, close.App), "the dwell, the blocks reached; every event the session id and the build");
            StringAssert.Contains(",\"ms\":41234,\"n\":6,", SessionLineRule.Line(close), "the count in the schema, after ms");
            Assert.IsNull(MetricsEventRule.CleanDeclared(Visit(), list, "card", "chat"), "an undeclared pair is refused");
            Assert.IsNull(MetricsEventRule.CleanDeclared(Visit(), list, "tour", "start"), "M5a's events wait for M5a");
            list.Register(new MetricEventDecl("tour", new[] { "start", "step", "skip", "stop", "complete" }, "M5a", "what = the step"));
            Assert.IsNotNull(MetricsEventRule.CleanDeclared(Visit(), list, "tour", "start"));
            Assert.Throws<System.ArgumentException>(() => list.Register(new MetricEventDecl("card", new[] { "open" }, "M8", "")));
            Assert.AreEqual(0, MetricsEventRule.CleanDeclared(Visit(), list, "card", "close", n: -2).N, "a count is never negative");
            Assert.AreEqual(("adapt=on", "adapt=off"), (EventListV1.StartWhat(true), EventListV1.StartWhat(false)));
        }

        [Test]
        public void Privacy_TheProfileStaysInTheLocalStudyFile_ARemoteSenderGetsItOnlyInStudyMode()
        {
            var list = EventListV1.Registry();
            var e = MetricsEventRule.CleanDeclared(Visit(), list, "card", "open", "ribeira_palace");
            var remote = MetricsEventRule.ForRemote(e);
            Assert.AreEqual("", remote.Aud + remote.Look + remote.Len + remote.Lang, "outside study mode: no audience, depth, style or language");
            Assert.AreEqual(("fun", "pt"), (e.Aud, e.Lang), "the local event keeps them (a copy was cleaned)");
            Assert.AreEqual("v,id,session,ev,feature,what,app", string.Join(",", MetricsEventRule.Pairs(remote).Select(p => p.Key)));
            var study = MetricsEventRule.ForRemote(MetricsEventRule.CleanDeclared(Visit(true), list, "card", "open", "x"));
            Assert.AreEqual(("fun", "playful . dark", "normal", "pt"), (study.Aud, study.Look, study.Len, study.Lang), "study mode, under the study's consent");
            CollectionAssert.AreEqual(new[] { "aud", "look", "len", "lang" }, MetricsEventRule.ProfileFields);
        }

        [Test]
        public void Sink_OneJsonLineAnEvent_ReadBack_NothingWithoutConsent_ABrokenLastLineSkipped()
        {
            Assert.IsTrue(SessionLineRule.MayWrite(ConsentAnswer.Yes));
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.No), "consent declined: no file written");
            Assert.IsFalse(SessionLineRule.MayWrite(ConsentAnswer.Unasked), "nor before the answer");
            Assert.AreEqual("tilestories-session-K7M-3PQ.jsonl", SessionLineRule.FileName("K7M-3PQ"));
            var list = EventListV1.Registry();
            var v = Visit(true);
            v.Variant = new Dictionary<string, string> { { "x_presence", "region" } };
            var start = MetricsEventRule.CleanDeclared(v, list, "session", "start", EventListV1.StartWhat(true), t: "2026-12-17T10:00:00Z");
            var err = MetricsEventRule.CleanDeclared(v, list, "app", "error", "a \"quoted\"\nline\\ error", t: "2026-12-17T10:01:00Z");
            string a = SessionLineRule.Line(start), b = SessionLineRule.Line(err);
            Assert.AreEqual("{\"v\":1,\"id\":\"v-a9sdgkpvy3\",\"session\":\"K7M-3PQ\",\"t\":\"2026-12-17T10:00:00Z\",\"ev\":\"start\",\"feature\":\"session\",\"what\":\"adapt=on\"," +
                "\"aud\":\"fun\",\"look\":\"playful . dark\",\"len\":\"normal\",\"lang\":\"pt\",\"variant\":{\"x_presence\":\"region\"},\"study\":true,\"app\":\"0.99 (212)\"}", a,
                "the schema's fields in order, the profile kept locally");
            Assert.IsFalse(b.Contains("\n"), "one line");
            var events = SessionLineRule.Events(a + "\n" + b + "\n" + "{\"v\":1,\"ev\":\"op", out int broken);
            Assert.AreEqual((2, 1), (events.Count, broken), "the app killed mid-write loses one line");
            Assert.AreEqual("a \"quoted\"\nline\\ error", events[1].First(p => p.Key == "what").Value);
            Assert.AreEqual(1L, events[0].First(p => p.Key == "v").Value);
            Assert.AreEqual("region", ((Dictionary<string, string>)events[0].First(p => p.Key == "variant").Value)["x_presence"]);
            Assert.AreEqual(true, events[0].First(p => p.Key == "study").Value);
            Assert.IsNull(SessionLineRule.Read("[1,2]"));
            Assert.IsNull(SessionLineRule.Read("{\"a\":1} x"));
        }
    }
}
