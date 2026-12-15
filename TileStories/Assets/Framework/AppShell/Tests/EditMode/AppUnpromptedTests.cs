using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one manager composed for the app (AppUnprompted.Build) and the visit's slot host (AppUnpromptedHost): each composed record
    // equals the Lab's record of its id; the host refuses an offer while a system notice shows and lets it go once the notice leaves,
    // holds it behind the consent while the consent's page is drawn, shows it once a visit, logs each study outcome once with what = the
    // record's id, and starts again for a new visit and a new visitor. Times on a fake clock, in visit seconds.
    [Category("AppShell")]
    public class AppUnpromptedTests
    {
        private string _root;
        private StudySession _saved;
        private readonly List<string> _lines = new List<string>();
        private double _now;
        private string _visit;
        private bool _consentDrawn;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_unprompted_" + Guid.NewGuid().ToString("N"));
            _saved = AppMetrics.Session;
            var store = new MemoryCardStateStore();
            AppMetrics.Session = new StudySession(() => store, () => _root, AppMetricEvents.Build(), "1.0.0", 1);
            AppMetrics.Session.Answer(true);
            _lines.Clear();
            AppMetrics.Session.Written += e => _lines.Add(e.Feature + " " + e.Ev + " " + e.What);
            _now = 0;
            _visit = "v1";
            _consentDrawn = false;
        }

        [TearDown]
        public void TearDown()
        {
            AppMetrics.Session = _saved;
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private AppUnpromptedHost Host()
        {
            var host = new AppUnpromptedHost(AppUnprompted.Build(), () => _now, () => _visit);
            host.Drawing("consent", () => _consentDrawn);
            return host;
        }

        private static string LabNodeId(string labNumber) => EditorIndex.Shared.AllNodes().FirstOrDefault(n => n.Number == labNumber)?.Id ?? labNumber;

        private static string Fields(UnpromptedDecl d) =>
            string.Join("|", LabUnpromptedFixture.Classes[(int)d.Class], d.Kind == null ? "" : d.Kind.ToString().ToLowerInvariant(), d.Priority,
                LabUnpromptedFixture.Paces[(int)d.Pace], d.Once, d.HoldsWhileDrawn, d.Silent, d.Node, d.Name, d.Owner, d.Planned);

        [Test]
        public void EachComposedRecord_EqualsTheLabsRecordOfItsId()
        {
            var composed = AppUnprompted.Build().All;
            CollectionAssert.AreEquivalent(new[] { "net.notice", "net.say", "pack.offer", "power.saver", "audio.call", "bright.light", "consent", "main.hint", "time.offer", "time.grows",
                    "voice.none", "voice.failed", "opinion", "card.ask" },
                composed.Select(d => d.Id).ToList(), "Services' six, AppShell's consent, Wall's main AR screen hint, WallTime's offer and remark, the Guide voice's two and the Guide button's question, Feedback's opinion");
            var lab = LabUnpromptedFixture.Records.ToDictionary(r => r.Id);
            // - the Lab's `unity` column named the owner before it was built; Unity's real class (the Lab's parity: __mixed_TODOs.md)
            var built = new Dictionary<string, string> { ["voice.none"] = "GuideVoicePlayer", ["voice.failed"] = "GuideVoiceService" };
            // - the Guide button's question was decided on the detail card's pages (DC-48), not as a Lab record: CardAskOfferTests holds its fields
            foreach (var d in composed.Where(c => c.Id != "card.ask"))
            {
                Assert.IsTrue(lab.ContainsKey(d.Id), d.Id + ": a Lab record");
                var r = lab[d.Id];
                Assert.AreEqual(string.Join("|", r.Cls, r.Kind, r.Priority, r.Pace, r.Once, r.HoldsWhileDrawn, r.Silent, LabNodeId(r.Node), r.Name,
                        built.TryGetValue(d.Id, out string owner) ? owner : r.Unity, r.Planned),
                    Fields(d), d.Id + ": class, kind, priority, pace, once, holds, silent, node, name, owner, planned");
            }
        }

        [Test]
        public void AnOffer_WaitsForASystemNotice_AndGoesOnceItLeaves()
        {
            var host = Host();
            host.SystemNotice("net.notice", true);
            var why = host.Why("pack.offer");
            Assert.IsFalse(why.Ok);
            Assert.AreEqual("a system notice shows first (net.notice)", why.Why, "the rule's reason");
            host.SystemNotice("net.notice", true, mark: true);
            Assert.IsTrue(host.May("pack.offer"), "a mark never holds the slot");
            host.SystemNotice("net.notice", false);
            Assert.IsTrue(host.May("pack.offer"), "the notice left: the offer may show");
            CollectionAssert.AreEqual(new[] { "unprompted shown net.notice" }, _lines, "a notice docking is one shown; folding and leaving write nothing");
        }

        [Test]
        public void TheConsent_HoldsTheSlotWhileItsPageIsDrawn()
        {
            var host = Host();
            _consentDrawn = true;
            host.Show("consent");
            Assert.AreEqual("consent", host.Slot.Showing);
            Assert.AreEqual("one at a time: consent shows", host.Why("pack.offer").Why);
            host.Answer("consent", UnpromptedOutcome.Taken);
            _consentDrawn = false;
            Assert.AreEqual("", host.Slot.Showing, "answered: the slot is free");
            Assert.IsTrue(host.May("pack.offer"));
            Assert.IsFalse(host.May("consent"), "the consent: once a visit");
        }

        [Test]
        public void TheOffer_OnceAVisit_EachAnswerLoggedOnce()
        {
            var host = Host();
            host.Drawing("pack.offer", () => true);
            host.Show("pack.offer");
            host.Answer("pack.offer", UnpromptedOutcome.NotNow);
            Assert.AreEqual("once a visit", host.Why("pack.offer").Why);
            _visit = "v2";
            Assert.IsTrue(host.May("pack.offer"), "a new visit: the once-a-visit memory starts again");
            host.Show("pack.offer");
            host.Answer("pack.offer", UnpromptedOutcome.Taken);
            CollectionAssert.AreEqual(new[] { "unprompted shown pack.offer", "unprompted notnow pack.offer", "unprompted shown pack.offer", "unprompted taken pack.offer" },
                _lines, "Not now and Download each one line, what = the record's id");
        }

        [Test]
        public void NewVisitor_ForgetsTheVisit()
        {
            var host = Host();
            host.Drawing("pack.offer", () => true);
            host.Show("pack.offer");
            Assert.AreEqual("pack.offer", host.Slot.Showing);
            host.NewVisitor();
            Assert.AreEqual("", host.Slot.Showing, "nothing shown");
            Assert.IsTrue(host.May("pack.offer"), "the visit forgotten: once a visit starts again");
        }

        [Test]
        public void TheDock_IsInTheRulesOrder_SilentOnesLeftOut()
        {
            var host = Host();
            host.SystemNotice("bright.light", true);
            host.SystemNotice("power.saver", true);
            host.SystemNotice("net.notice", true, mark: true);
            host.SystemNotice("audio.call", true);
            CollectionAssert.AreEqual(new[] { "net.notice", "audio.call", "power.saver" }, host.Dock(), "priority 30, 16, 14; bright light draws nothing");
            Assert.IsFalse(host.May("pack.offer"), "the silent one still holds the slot (the slot sees it)");
        }
    }
}
