using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Tests
{
    // The guide's one voice on real packs, cache, hand-on, notices and events.
    // The guide's one voice on real code (GuideVoiceService): the wall's voice pack (Addressables), the live voice's cache on disk and
    // its sentence-by-sentence order, the hand-on to the words alone, the notices and the events. The network edge is a replay transport
    // serving a real rendered clip of the pack (no request leaves the machine); the clock and the sound device are the test's.
    [Category("Guide")]
    public class GuideVoiceServiceTests
    {
        // A line the pack never rendered: two sentences
        private const string NewLine = "Kings lived here for centuries. Then the earthquake came.";
        // The reference place's first step, rendered in the pack (key 97798edb)
        private const string RenderedLine = "Hi! I'm Azu. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?";

        // Serves a rendered clip for every sentence, or fails at sentence `FailAt` (-1: never)
        private sealed class ReplayTransport : ILiveSpeechTransport
        {
            public readonly List<string> Asked = new List<string>();
            public int FailAt = -1;
            public byte[] Clip;

            public IEnumerator Synthesize(string ssml, LiveSpeechResult result)
            {
                Asked.Add(ssml);
                yield return null;
                if (Asked.Count - 1 == FailAt) { result.Error = "Azure: HTTP 503"; yield break; }
                result.Audio = Clip;
                result.Ms = 40;
            }
        }

        private GameObject _host;
        private ManualAudioOutput _output;
        private ReplayTransport _transport;
        private GuideVoiceService _voice;
        private MemorySecretStore _store;
        private string _root;
        private double _now;
        private StudySession _saved;
        private readonly List<string> _events = new List<string>();
        private readonly List<string> _notices = new List<string>();

        [SetUp]
        public void SetUp()
        {
            string clip = Path.Combine(Path.GetDirectoryName(Application.dataPath), TestPaths.WallVoice, "azure-ryan-duarte/en/97798edb.mp3");
            Assume.That(File.Exists(clip), "the wall's voice pack is imported (TileStories > Voice > Import voice packs)");
            _root = Path.Combine(Path.GetTempPath(), "ts_voice_" + Guid.NewGuid().ToString("N"));
            _host = new GameObject("voice-test");
            _output = new ManualAudioOutput();
            _transport = new ReplayTransport { Clip = File.ReadAllBytes(clip) };
            _store = new MemorySecretStore();
            _store.Put(SecretNames.AzureSpeechKey, "test-key-never-sent-anywhere");
            _store.Put(SecretNames.AzureSpeechRegion, "westeurope");
            _now = 10;
            var runner = _host.AddComponent<GuideVoiceTicker>();
            _voice = new GuideVoiceService(runner, _output, () => new GuideVoiceSettings())
            {
                Secrets = () => _store, DeviceFolder = _root, Transport = _transport, LiveAllowed = true, Now = () => _now,
            };
            _saved = AppMetrics.Session;
            var state = new MemoryCardStateStore();
            AppMetrics.Session = new StudySession(() => state, () => _root, EventListV1.Registry(EventListV1.Reference), "1.0.0", 1);
            AppMetrics.Session.Answer(true);
            _events.Clear();
            // - the voice's own events (an unprompted host composed by an earlier fixture logs its notices' lines too)
            AppMetrics.Session.Written += e => { if (e.Feature == GuideVoiceService.EventFeature) _events.Add(e.Feature + " " + e.Ev + " " + e.What); };
            _notices.Clear();
            GuideVoiceService.Notice += OnNotice;
        }

        private void OnNotice(string id, bool on) => _notices.Add(id + (on ? " on" : " off"));

        [TearDown]
        public void TearDown()
        {
            GuideVoiceService.Notice -= OnNotice;
            _voice?.Dispose();
            AppMetrics.Session = _saved;
            UnityEngine.Object.Destroy(_host);
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private IEnumerator UntilStarted()
        {
            for (int i = 0; i < 600 && _voice.Speaking && !_voice.Player.Speaking; i++) yield return null;
            Assert.IsTrue(_voice.Player.Speaking, "precondition: the line started");
        }

        private IEnumerator UntilLoaded(int parts)
        {
            for (int i = 0; i < 600 && !Enumerable.Range(0, parts).All(_voice.Player.IsReady); i++) yield return null;
        }

        [UnityTest]
        public IEnumerator ALineThePackLacks_IsSaidLive_SentenceBySentence_ThenFromTheCache()
        {
            _voice.Say(NewLine, "en");
            yield return UntilStarted();
            Assert.AreEqual((VoiceSourceKind.Live, 2), (_voice.Source, _voice.Player.PartCount), "two sentences, two parts");
            StringAssert.Contains("the pack azure-ryan-duarte/en has no recording of this line", string.Join(" | ", _voice.Whys));
            StringAssert.Contains("<voice name=\"en-GB-RyanNeural\">Kings lived here for centuries.</voice>", _transport.Asked[0], "the set's own voice, the first sentence");
            Assert.AreEqual((1, true), (_output.PlayCount, _output.Clip != null), "the first sentence plays as soon as it arrives");
            yield return UntilLoaded(2);
            Assert.AreEqual(2, _transport.Asked.Count, "then the second, fetched meanwhile");
            Assert.AreEqual(2, Directory.GetFiles(Path.Combine(_root, LiveVoiceRule.CacheFolder), "*.mp3", SearchOption.AllDirectories).Length, "each sentence kept");
            var times = _voice.Player.PartTimes;
            Assert.AreEqual(10, times.Count, "five words' times");
            Assert.AreEqual(_output.Length, times[9], 1e-3f, "over the whole clip (by characters)");
            CollectionAssert.AreEqual(new[] { "voice live 2" }, _events, "one event for the line: made live");

            _output.Advance(_output.Length + 1f);
            yield return null;
            Assert.AreEqual(5, _voice.Player.Head, "the second sentence's first word follows");
            _output.Advance(_output.Length + 1f);
            yield return null;
            Assert.IsTrue(_voice.Player.Ended);

            _events.Clear();
            _voice.Say(NewLine, "en");
            yield return UntilStarted();
            yield return UntilLoaded(2);
            Assert.AreEqual((VoiceSourceKind.Live, 2), (_voice.Source, _transport.Asked.Count), "said again: from the cache, nothing asked");
            CollectionAssert.AreEqual(new[] { "voice cached 2" }, _events);
        }

        [UnityTest]
        public IEnumerator ARenderedLine_PlaysFromThePack_NothingAsked()
        {
            _voice.Say(RenderedLine, "en");
            yield return UntilStarted();
            Assert.AreEqual((VoiceSourceKind.Recorded, "97798edb", 0), (_voice.Source, _voice.Recording.key, _transport.Asked.Count));
            Assert.AreEqual(10.18f, _output.Length, 0.05f, "the real rendering");
            CollectionAssert.IsEmpty(_events, "a rendered line logs nothing");
        }

        [UnityTest]
        public IEnumerator TheLiveVoiceFailing_HandsTheLineToTheWordsAlone_VoiceFailed_ThenNoVoiceAfter1point5s()
        {
            _transport.FailAt = 0;
            _voice.Say(NewLine, "en");
            yield return UntilStarted();
            Assert.AreEqual((VoiceSourceKind.Captions, 0), (_voice.Source, _output.PlayCount), "nothing plays: the words alone");
            StringAssert.Contains("Azure failed (Azure: HTTP 503)", string.Join(" | ", _voice.Whys));
            CollectionAssert.AreEqual(new[] { "voice.failed on" }, _notices);
            CollectionAssert.AreEqual(new[] { "voice none Azure failed (Azure: HTTP 503)" }, _events, "why, never the words");
            _now += 1.4;
            yield return null;
            Assert.AreEqual(1, _notices.Count, "1.4 s: no \"no voice\" yet");
            _now += 0.2;
            yield return null;
            CollectionAssert.AreEqual(new[] { "voice.failed on", "voice.none on" }, _notices);
            Assert.Greater(_voice.Player.Head, 0, "the words move by the clock");

            _transport.FailAt = -1;
            _voice.Say("A new line, said live.", "en");
            yield return UntilStarted();
            CollectionAssert.AreEqual(new[] { "voice.failed on", "voice.none on", "voice.none off", "voice.failed off" }, _notices,
                "a new line lowers \"no voice\", a voice speaking again \"voice failed\"");
        }

        [UnityTest]
        public IEnumerator TheSecondSentenceFailing_LeavesTheRestToTheWordsAlone()
        {
            _transport.FailAt = 1;
            _voice.Say(NewLine, "en");
            yield return UntilStarted();
            yield return UntilLoaded(2);
            Assert.AreEqual(VoiceSourceKind.Live, _voice.Source);
            CollectionAssert.AreEqual(new[] { "voice.failed on" }, _notices);
            _output.Advance(_output.Length + 1f);
            yield return null;
            Assert.AreEqual((5, true), (_voice.Player.Head, _voice.Player.WordsAlone), "the second sentence by its words alone");
        }

        [UnityTest]
        public IEnumerator NoKey_NoLiveVoice_TheWordsAlone_AndWhy()
        {
            _store.Remove(SecretNames.AzureSpeechKey);
            _voice.Say(NewLine, "en");
            yield return UntilStarted();
            Assert.AreEqual((VoiceSourceKind.Captions, 0), (_voice.Source, _transport.Asked.Count));
            CollectionAssert.Contains(_voice.Whys, "no Azure key on this device");
        }
    }
}
