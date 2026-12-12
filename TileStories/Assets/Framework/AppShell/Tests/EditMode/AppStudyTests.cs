using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Find;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The study's session on a temp folder: consent, the session's file, a relaunch, New visitor, the composed event list.
    // Every case has its own store, folder, clock and random source; nothing touches the device's files.
    [Category("AppShell")]
    public class AppStudyTests
    {
        private string _root;
        private MemoryCardStateStore _store;
        private DateTime _now;
        private int _randoms;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_study_" + Guid.NewGuid().ToString("N"));
            _store = new MemoryCardStateStore();
            _now = new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc);
            _randoms = 0;
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        // A session over this test's store and folder (a new one = the app relaunched), with a planted build number
        private StudySession Session(int build = 212) =>
            new StudySession(() => _store, () => _root, AppMetricEvents.Build(), "1.0.0", build, () => _now, () => (_randoms++ * 7 % 31) / 31.0);

        private string[] Files() => Directory.Exists(Path.Combine(_root, SessionFileSink.FolderName))
            ? Directory.GetFiles(Path.Combine(_root, SessionFileSink.FolderName)).Select(Path.GetFileName).OrderBy(n => n).ToArray()
            : new string[0];

        private List<Dictionary<string, object>> Lines(StudySession session, string id)
        {
            var events = SessionLineRule.Events(File.ReadAllText(session.Sink.PathOf(id)), out int broken);
            Assert.AreEqual(0, broken, "no broken line");
            return events.Select(e => e.ToDictionary(p => p.Key, p => p.Value)).ToList();
        }

        private static string Pair(Dictionary<string, object> line) => line["feature"] + " " + line["ev"];

        [Test]
        public void BeforeAnAnswer_AndAfterANo_NothingIsWritten()
        {
            var session = Session();
            Assert.AreEqual(ConsentAnswer.Unasked, session.Consent);
            Assert.IsFalse(session.Log("card", "open", "lamp"), "not asked: nothing");
            session.Answer(false);
            Assert.AreEqual(ConsentAnswer.No, session.Consent);
            Assert.AreEqual("", session.SessionId, "a No opens no session");
            Assert.IsFalse(session.Log("card", "open", "lamp"));
            CollectionAssert.IsEmpty(Files(), "no file");
            Assert.IsFalse(Directory.Exists(_root), "nothing on the device at all");
        }

        [Test]
        public void AYes_OpensOneFileNamedByTheReadableId_EveryLineCarriesTheSessionTheVersionTheBuildAndTheSwitch()
        {
            var session = Session();
            session.Look = () => "premium · light";
            session.Lang = "pt";
            session.Answer(true);
            string id = session.SessionId;
            Assert.IsTrue(SessionIdRule.IsValid(id), "a readable id: " + id);
            CollectionAssert.AreEqual(new[] { "tilestories-session-" + id + ".jsonl" }, Files());
            Assert.AreEqual("1.0.0 (212)", session.Stamp);
            session.Log("card", "open", "lamp");
            session.Log("card", "close", "lamp", 1234.4, 3);

            var lines = Lines(session, id);
            CollectionAssert.AreEqual(new[] { "app consent", "session start", "card open", "card close" }, lines.Select(Pair).ToList(), "the Yes events first, in order");
            Assert.AreEqual("yes · adult", lines[0]["what"]);
            Assert.AreEqual("//premium · light/pt", lines[1]["what"], "the profile in short: audience and depth empty until the profile service");
            foreach (var line in lines)
            {
                Assert.AreEqual(string.Join(" | ", 1, id, session.AnonymousId, "1.0.0", 212, "on"),
                    string.Join(" | ", line["v"], line["session"], line["id"], line["app"], line["build"], line["adapt"]), Pair(line));
                Assert.IsFalse(line.ContainsKey("cond"), "no condition this round: an empty field is not written");
                StringAssert.StartsWith("2026-12-17T10:00:00", (string)line["t"]);
            }
            Assert.AreEqual("1234 3", lines[3]["ms"] + " " + lines[3]["n"], "the dwell in whole ms, the blocks seen");
            StringAssert.StartsWith("v-", session.AnonymousId);
        }

        [Test]
        public void ARelaunchWithAYesStored_GoesOnInTheSameSessionAndFile_WithNoSecondStart()
        {
            var first = Session();
            first.Answer(true);
            string id = first.SessionId;
            first.Log("place", "tap", "lamp");

            var relaunched = Session();
            Assert.AreEqual((ConsentAnswer.Yes, id), (relaunched.Consent, relaunched.SessionId), "the stored answer and session");
            relaunched.Log("card", "open", "lamp");
            relaunched.Answer(true);
            CollectionAssert.AreEqual(new[] { "tilestories-session-" + id + ".jsonl" }, Files(), "one file");
            CollectionAssert.AreEqual(new[] { "app consent", "session start", "place tap", "card open" }, Lines(relaunched, id).Select(Pair).ToList());
        }

        [Test]
        public void NewVisitor_EndsTheSession_ClearsEverySliceButPacksAndStudy_AndTheNextYesOpensANewFile()
        {
            var session = Session();
            session.Answer(true);
            string id = session.SessionId, anonymous = session.AnonymousId;
            session.Adaptation = false;
            new CardLocalState(_store, "wall").SetAnswer("lamp", "block_1", 0, 2);
            _store.Set(RecentSearchesManager.PREFS_KEY, "{\"entries\":[\"lamp\"]}");
            _store.Set(UiCueService.SoundsKey, "off");
            _store.Set(ServicesSaveKeys.PacksPrefix + "base", "installed");
            int done = 0;
            Action onDone = () => done++;
            VisitorReset.Done += onDone;
            try
            {
                _now = _now.AddMinutes(12);
                var cleared = VisitorReset.NewVisitor(AppSaveSlices.Build(), _store, session);
                CollectionAssert.AreEqual(new[] { "profile", "prefs", "consent", "card", "find", "guide", "guidance", "routes" }, cleared);  // routes: My list (On tap Save, U-OT5) is visitor data, cleared (Lab ForgetOrder)
            }
            finally { VisitorReset.Done -= onDone; }
            Assert.AreEqual(1, done, "one event");

            var lines = Lines(session, id);
            Assert.AreEqual("session end | new visitor | 720000", Pair(lines.Last()) + " | " + lines.Last()["what"] + " | " + lines.Last()["ms"], "the old file ends with the session's length");
            Assert.AreEqual((ConsentAnswer.Unasked, ""), (session.Consent, session.SessionId), "consent is asked again; no session");
            Assert.AreNotEqual(anonymous, session.AnonymousId, "a new anonymous id");
            StringAssert.StartsWith("v-", session.AnonymousId);
            Assert.AreEqual(-1, new CardLocalState(_store, "wall").Answer("lamp", "block_1", 0), "the answer is gone");
            Assert.IsFalse(_store.TryGet(RecentSearchesManager.PREFS_KEY, out _), "the recent searches are gone");
            Assert.IsFalse(_store.TryGet(UiCueService.SoundsKey, out _), "sounds are back on");
            Assert.IsTrue(_store.TryGet(ServicesSaveKeys.PacksPrefix + "base", out string pack) && pack == "installed", "a download survives");
            Assert.IsFalse(session.Adaptation, "the researcher's switch survives");
            Assert.IsFalse(session.Log("card", "open", "lamp"), "nothing is written until the next Yes");

            session.Answer(true);
            Assert.AreNotEqual(id, session.SessionId, "a new session id");
            Assert.AreEqual(2, Files().Length, "a new file; the old one stays");
            var next = Lines(session, session.SessionId);
            Assert.AreEqual("off", next[1]["adapt"], "the switch, off, rides the next session's lines");
            Assert.AreEqual(2, Lines(session, id).Count(l => (string)l["feature"] == "session"), "the old file was not written again");
        }

        [Test]
        public void ABrokenLastLine_IsSkippedByTheReader_AndTheNextLineStillAppends()
        {
            var session = Session();
            session.Answer(true);
            string path = session.Sink.PathOf(session.SessionId);
            File.AppendAllText(path, "{\"v\":1,\"id\":\"v-abc\",\"sess");
            var events = SessionLineRule.Events(File.ReadAllText(path), out int broken);
            Assert.AreEqual((2, 1), (events.Count, broken), "the kill's half line is counted, the two whole ones read");
        }

        [Test]
        public void AnUndeclaredPair_WritesNothing_AndSaysSoOnce()
        {
            var session = Session();
            session.Answer(true);
            LogAssert.Expect(LogType.Warning, new Regex(@"\[Study\] event 'geo planted' is in no declared event list"));
            LogAssert.Expect(LogType.Warning, new Regex(@"\[Study\] event 'card flip'"));
            Assert.IsFalse(session.Log("geo", "planted", "x"));
            Assert.IsFalse(session.Log("geo", "planted", "y"), "the second time is silent");
            Assert.IsFalse(session.Log("card", "flip"), "a declared feature's undeclared ev too");
            Assert.AreEqual(2, Lines(session, session.SessionId).Count, "only the Yes events");
        }

        [Test]
        public void TheSessionStart_CarriesTheResolvedProfile_AudienceDepthStyleLanguage()
        {
            var session = Session();
            session.Profile = () => new ProfileOptions { Audience = "fun", Length = "deep", Theme = "playful", Mode = "dark" };
            session.Look = () => "playful · dark";
            session.Lang = "pt";
            session.Answer(true);
            var start = Lines(session, session.SessionId)[1];
            Assert.AreEqual("session start", Pair(start));
            Assert.AreEqual("fun/deep/playful/pt", start["what"], "the four fields, in the reference's order");
        }

        [Test]
        public void AProfileChange_IsADeclaredEvent_WrittenByAPickThroughTheSession_AndTheSwitchRaisesItsEvent()
        {
            var session = Session();
            session.Answer(true);
            var service = new ProfileService(() => _store, () => new ProfileContext { Audiences = new[] { "expert", "fun" }, DefaultAudience = "expert" },
                null, () => session.Adaptation, what => session.Log("profile", "change", what));
            int moved = 0;
            session.AdaptationChanged += () => moved++;
            service.Set(ProfileService.Audience, "fun", "settings");
            session.Adaptation = false;
            service.Set(ProfileService.Audience, "expert", "settings");
            session.Adaptation = true;
            Assert.AreEqual(2, moved, "each move of the researcher's switch raises its event");
            var changes = Lines(session, session.SessionId).Where(l => Pair(l) == "profile change").ToList();
            Assert.AreEqual(1, changes.Count, "one line for the pick made while Adaptive was on, none for the one made while off");
            Assert.AreEqual("audience=fun (settings)", changes[0]["what"]);
        }

        [Test]
        public void TheEditorsStamp_IsTheVersionAndBuildZero_OnTheAppsComposedSession()
        {
            Assert.AreEqual(0, AppVersion.Build(), "no build number in the Editor");
            // - the composed session is the app's static: the one before it comes back, so no later fixture reads this one
            var before = AppMetrics.Session;
            try
            {
                AppStudy.Compose();
                Assert.AreEqual(Application.version + " (0)", AppMetrics.Session.Stamp);
            }
            finally { AppMetrics.Session = before; }
        }

        [Test]
        public void TheComposedEvents_AreTheReferencesV1_WithoutTheBlocksNotBuiltYet()
        {
            var composed = AppMetricEvents.Build();
            CollectionAssert.AreEquivalent(new[] { "session", "profile", "app", "frame", "unprompted", "place", "time", "card", "search", "ar", "tour", "voice",
                "stars", "sus", "ueq_p", "ueq_h", "survey", "know_pre", "know_post", "link", "show" }, composed.All.Select(f => f.Feature).ToList(), "M13a: the surveys' lines and scores; U-MD16a: link, show");
            CollectionAssert.IsEmpty(EventListV1.Differences(composed, EventListV1.Reference, new string[0]), "each feature's events and owner are the reference's");
            // - the v1 freeze holds one more, its own block's: the researcher's mark
            CollectionAssert.AreEquivalent(new[] { "study" },
                EventListV1.V1.Select(f => f.Feature).Except(composed.All.Select(f => f.Feature)).ToList());
        }

        [Test]
        public void ExportSessions_SharesTheSessionFilesOnly_NewestFirst()
        {
            var t = new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc);
            var listing = new[]
            {
                ("tilestories-session-K7M-3PQ.jsonl", t),
                ("tilestories-session-ABC-234.jsonl", t.AddMinutes(30)),
                ("consent.json", t.AddHours(1)),
                ("crash_2026-12-17.txt", t.AddHours(2)),
                ("tilestories-session-not-an-id.jsonl", t.AddHours(3)),
                ("tilestories-session-K7M-3PQ.jsonl.tmp", t.AddHours(4)),
            };
            CollectionAssert.AreEqual(new[] { "tilestories-session-ABC-234.jsonl", "tilestories-session-K7M-3PQ.jsonl" }, SessionExportRule.Files(listing),
                "a planted slice file, a crash file and two look-alikes are never shared");
            CollectionAssert.IsEmpty(SessionExportRule.Files(null));
            Assert.AreEqual("K7M-3PQ", SessionExportRule.SessionIdOf("tilestories-session-K7M-3PQ.jsonl"));
        }

        [Test]
        public void CrashReports_FollowTheStoredAnswer_ADevelopmentBuildAlwaysReports()
        {
            Assert.IsTrue(AppDiagnosticsBoot.Allowed(ConsentAnswer.Unasked, developmentBuild: true));
            Assert.IsTrue(AppDiagnosticsBoot.Allowed(ConsentAnswer.No, developmentBuild: true));
            Assert.IsFalse(AppDiagnosticsBoot.Allowed(ConsentAnswer.Unasked, developmentBuild: false));
            Assert.IsFalse(AppDiagnosticsBoot.Allowed(ConsentAnswer.No, developmentBuild: false));
            Assert.IsTrue(AppDiagnosticsBoot.Allowed(ConsentAnswer.Yes, developmentBuild: false), "a release build reports after the Yes");
        }
    }
}
