using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The study's instruments on the REAL LivingRoomScene: the researcher's panel pressed for real, the v1 events read back from
    // the session's file, New visitor under a running wall. Each test has its own visitor store and device folder (the fixture's
    // IsolatedVisitorState), so the session files land in a temp folder.
    [Category("Services")]
    public class StudySceneTests : SearchSceneFixture
    {
        private sealed class FakeExport : ISessionExport
        {
            public string Folder;
            public List<string> Files;

            public bool Share(string folder, IReadOnlyList<string> fileNames)
            {
                Folder = folder;
                Files = fileNames.ToList();
                return true;
            }
        }

        private FrameTimeReadout _readout;

        private StudySession Study => AppMetrics.Session;

        [UnitySetUp]
        public IEnumerator ComposeTheSession()
        {
            // - a fresh session over this test's store and folder (an earlier fixture may have reset the statics)
            AppStudy.Compose();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator RemoveThePanel()
        {
            if (_readout != null) Object.Destroy(_readout.gameObject);
            _readout = null;
            yield return null;
        }

        private List<Dictionary<string, object>> Lines(string sessionId)
        {
            var events = SessionLineRule.Events(File.ReadAllText(Study.Sink.PathOf(sessionId)), out int broken);
            Assert.AreEqual(0, broken);
            return events.Select(e => e.ToDictionary(p => p.Key, p => p.Value)).ToList();
        }

        private static string Pair(Dictionary<string, object> line) => line["feature"] + " " + line["ev"];

        // Mount the device's read-out on the scene's panel and open its settings, as a tap on it does
        private IEnumerator OpenThePanel(ISessionExport export)
        {
            _readout = new GameObject("DevDeviceTools").AddComponent<FrameTimeReadout>();
            _readout.Secrets = new MemorySecretStore();
            _readout.Export = export;
            _readout.Mount(Object.FindAnyObjectByType<UIDocument>().panelSettings);
            _readout.ToggleSettings();
            yield return null;
            yield return null;
        }

        private IEnumerator Tap(Button button)
        {
            Assert.AreEqual(DisplayStyle.Flex, button.resolvedStyle.display, button.name + " is shown");
            Assert.GreaterOrEqual(button.worldBound.height, 44f - 0.5f, button.name + ": a 44 pt target");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ThePanelsStudyButtons_EachDoesWhatItSays_PressedForReal()
        {
            var export = new FakeExport();
            yield return OpenThePanel(export);
            var panel = _readout.Settings;
            StringAssert.StartsWith("no session", panel.SessionLine.text);
            StringAssert.EndsWith(Application.version + " (0)", panel.SessionLine.text);
            Assert.AreEqual(("Consent: Not asked", "Adaptive: On", "Export sessions (0 files)"), (panel.ConsentLine.text, panel.AdaptiveLine.text, panel.ExportButton.text));
            Assert.LessOrEqual(panel.worldBound.yMax, panel.panel.visualTree.worldBound.yMax, "the panel never passes the screen");
            yield return Capture("study_panel_fresh");

            // - No: the answer, no session, no file
            yield return Tap(panel.ConsentNoButton);
            Assert.AreEqual((ConsentAnswer.No, ""), (Study.Consent, Study.SessionId));
            Assert.AreEqual("Consent: No", panel.ConsentLine.text);
            Assert.IsFalse(Directory.Exists(Study.Sink.Folder), "a No writes no file");

            // - Yes: a readable id and its file
            yield return Tap(panel.ConsentYesButton);
            string id = Study.SessionId;
            Assert.IsTrue(SessionIdRule.IsValid(id), "a readable id: " + id);
            FileAssert.Exists(Study.Sink.PathOf(id));
            StringAssert.StartsWith(id, panel.SessionLine.text);
            Assert.AreEqual(("Consent: Yes", "Export sessions (1 file)"), (panel.ConsentLine.text, panel.ExportButton.text));
            yield return Capture("study_panel_yes");

            // - Adaptive Off, then On: stored
            yield return Tap(panel.AdaptiveOffButton);
            Assert.IsFalse(Study.Adaptation);
            Assert.IsTrue(DeviceStateStore.Current.TryGet(ServicesSaveKeys.Adaptation, out string off) && off == "off", "stored in the study's slice");
            Assert.AreEqual("Adaptive: Off", panel.AdaptiveLine.text);
            yield return Tap(panel.AdaptiveOnButton);
            Assert.IsTrue(Study.Adaptation);

            // - Export: the port gets the sessions folder and exactly the session files
            yield return Tap(panel.ExportButton);
            Assert.AreEqual(Study.Sink.Folder, export.Folder);
            CollectionAssert.AreEqual(new[] { SessionLineRule.FileName(id) }, export.Files);

            // - New visitor asks first; Cancel changes nothing
            yield return Tap(panel.NewVisitorButton);
            Assert.Greater(panel.StartAgainButton.worldBound.height, 0f, "the confirm shows");
            Assert.AreEqual(DisplayStyle.None, panel.NewVisitorButton.parent.resolvedStyle.display, "in place of the row");
            yield return Capture("study_panel_confirm");
            yield return Tap(panel.CancelButton);
            Assert.AreEqual((ConsentAnswer.Yes, id), (Study.Consent, Study.SessionId), "Cancel: nothing changed");
            Assert.AreEqual(DisplayStyle.Flex, panel.NewVisitorButton.parent.resolvedStyle.display, "the row is back");

            // - Start again: the visitor is forgotten, the file closed
            yield return Tap(panel.NewVisitorButton);
            yield return Tap(panel.StartAgainButton);
            Assert.AreEqual((ConsentAnswer.Unasked, ""), (Study.Consent, Study.SessionId));
            Assert.AreEqual("session end", Pair(Lines(id).Last()));
            StringAssert.StartsWith("no session", panel.SessionLine.text);
            Assert.AreEqual(("Consent: Not asked", "Export sessions (1 file)"), (panel.ConsentLine.text, panel.ExportButton.text), "the recorded file stays");
            yield return Capture("study_panel_after_new_visitor");

            using (new CardTestInput.FixedGameViewSize(1280, 800))
            {
                yield return null;
                yield return null;
                yield return Capture("study_panel_tablet_landscape");
                Assert.LessOrEqual(panel.worldBound.yMax, panel.panel.visualTree.worldBound.yMax + 0.5f, "the panel fits a tablet in landscape");
            }
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return null;
                yield return null;
                yield return Capture("study_panel_phone_landscape");
                Assert.LessOrEqual(panel.worldBound.yMax, panel.panel.visualTree.worldBound.yMax + 0.5f, "on a phone in landscape the panel scrolls, never passes the screen");
            }
            yield return null;
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator TheV1Events_OfAPlaceTappedACardOpenedAndClosedAFrameMinuteAndAnError_AreReadBackInOrder()
        {
            Study.Answer(true);
            string id = Study.SessionId;

            // - a real tap on a marker in the middle of the screen: the place is tapped (its On tap opens), About opens its card
            var target = Session.SpawnedMarkers.Where(m => m != null && m.IsVisible && HasCard(m)).Select(m => (m, p: ScreenPointOf(m)))
                .FirstOrDefault(x => x.p.HasValue && x.p.Value.y > Screen.height * 0.3f && x.p.Value.y < Screen.height * 0.7f);
            Assert.IsNotNull(target.m, "precondition: a place with a card is on screen");
            string place = target.m.PoiId;
            TapScreen(target.p.Value);
            yield return AboutThroughOnTap(target.m);
            for (int i = 0; i < 120 && Card.ShownPoiId != place; i++) yield return null;
            Assert.AreEqual(place, Card.ShownPoiId, "the card of the tapped place opened");
            yield return Wait(0.2f);
            SelectionEventBus.Clear();
            yield return null;

            // - the minute, shortened: one frame perf line
            var sampler = Object.FindAnyObjectByType<StudySampler>();
            Assert.IsNotNull(sampler, "the boot put the sampler on the app's object");
            float minute = sampler.MinuteS;
            sampler.MinuteS = 0.05f;
            for (int i = 0; i < 240 && !Lines(id).Any(l => Pair(l) == "frame perf"); i++) yield return null;
            sampler.MinuteS = minute;

            // - one planted error, handed to the sampler as Unity's log hands it one (the wall fixture allows no logged error);
            //   past the session's cap nothing more is written
            Assert.IsTrue(sampler.Error("planted study error, with a tail longer than the forty characters an event keeps"));
            yield return null;

            var lines = Lines(id);
            var pairs = lines.Select(Pair).ToList();
            CollectionAssert.AreEqual(new[] { "app consent", "session start", "place tap", "card open", "card close" }, pairs.Take(5).ToList(), "in order");
            Assert.AreEqual((1, 1, 1, 1), (pairs.Count(p => p == "place tap"), pairs.Count(p => p == "card open"), pairs.Count(p => p == "card close"), pairs.Count(p => p == "app error")));
            Assert.GreaterOrEqual(pairs.Count(p => p == "frame perf"), 1);
            Assert.AreEqual(place + " " + place + " " + place, string.Join(" ", lines.Skip(2).Take(3).Select(l => l["what"])), "each names the place");
            var close = lines[4];
            Assert.GreaterOrEqual((long)close["ms"], 100L, "the dwell");
            Assert.IsTrue(close.ContainsKey("n"), "the blocks the visitor had in view");
            Assert.Greater((long)lines.First(l => Pair(l) == "frame perf")["ms"], 0L, "the minute's p95");
            string error = (string)lines.First(l => Pair(l) == "app error")["what"];
            Assert.AreEqual(MetricsEventRule.WhatMax, error.Length, "the error's first 40 characters");
            foreach (var line in lines) Assert.AreEqual(id + " on", line["session"] + " " + line["adapt"], Pair(line));
            for (int i = 1; i < StudySampler.MaxErrors; i++) Assert.IsTrue(sampler.Error("another"), "up to the cap");
            Assert.IsFalse(sampler.Error("one too many"), "at most " + StudySampler.MaxErrors + " a session");
            StringAssert.StartsWith("expert/normal/premium/en", (string)lines[1]["what"], "a new visitor's resolved profile rides the session start: audience, depth, style, then the language (the profile's, before any card opens)");
        }

        [UnityTest]
        public IEnumerator NewVisitor_UnderTheRunningWall_ClosesTheCard_ForgetsTheVisitor_KeepsTheStudysOwn()
        {
            Study.Answer(true);
            string id = Study.SessionId, anonymous = Study.AnonymousId;
            Study.Adaptation = false;
            string wall = FindHost.Of(Session).SearchConfig.wall_id;
            SelectionEventBus.Select("lamp");
            for (int i = 0; i < 120 && Card.ShownPoiId != "lamp"; i++) yield return null;
            new CardLocalState(DeviceStateStore.Current, wall).SetAnswer("lamp", "block_43", 0, 1);
            new RecentSearchesManager(5).Add("lamp");
            UiCueService.SoundsOn = false;
            DeviceStateStore.Current.Set(ServicesSaveKeys.PacksPrefix + "base", "installed");
            Assert.IsTrue(DeviceStateStore.Current.TryGet(RecentSearchesManager.PREFS_KEY, out _), "precondition: a search is remembered");

            var cleared = AppStudy.NewVisitor();
            yield return null;
            yield return null;

            CollectionAssert.AreEqual(new[] { "profile", "prefs", "consent", "card", "find", "guide", "guidance", "routes" }, cleared);
            Assert.IsNull(Card.ShownPoiId, "the open card closed");
            Assert.IsNull(SelectionEventBus.CurrentPoiId);
            Assert.AreEqual(-1, new CardLocalState(DeviceStateStore.Current, wall).Answer("lamp", "block_43", 0), "the answer is gone");
            Assert.AreEqual(0, new RecentSearchesManager(5).Entries.Count, "Recent is empty");
            Assert.IsTrue(UiCueService.SoundsOn, "sounds are on again");
            Assert.AreEqual((ConsentAnswer.Unasked, ""), (Study.Consent, Study.SessionId), "consent is asked again");
            Assert.AreNotEqual(anonymous, Study.AnonymousId, "a new anonymous id");
            Assert.AreEqual("session end", Pair(Lines(id).Last()), "the old file ends with the session's end");
            Assert.IsTrue(Lines(id).Last().ContainsKey("ms"));
            Assert.IsFalse(Study.Adaptation, "the adaptation switch survives");
            Assert.IsTrue(DeviceStateStore.Current.TryGet(ServicesSaveKeys.PacksPrefix + "base", out _), "a download survives");
        }
    }
}
