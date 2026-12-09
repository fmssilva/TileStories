using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // The Voice recorder by real touch, on the ask bar of a guide panel, in four looks.
    // DC-78, DC-84, DC-92, DC-93: a tap on the mic records on (the plate: time, wave; delete, pause, send), pause offers the mic,
    // send hands the take on; held, lifting sends, sliding left past the cancel line and lifting deletes, sliding up locks and leaves
    // the tap mode. With words the mic is Send. Built on a real runtime panel (the shared PanelSettings' copy drawing into a texture,
    // on a host the scene never saves); the clock is the test's, so a hold never depends on frame times.
    [Category("Services")]
    public class TsVoiceRecorderViewTests
    {
        private const int MaxFrames = 240;
        private const float PageWidthPx = 390f, LookHeightPx = 420f, Eps = 1e-3f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private sealed class Spot
        {
            public string Look;
            public TsField Bar;
            public TsVoiceRecorder Recorder;
            public readonly List<VoiceTake> Sent = new();
            public int Cancelled;
            public readonly List<string> Asked = new();
        }

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private float _now = 10f;
        private readonly List<Spot> _spots = new();

        [UnitySetUp]
        public IEnumerator OpenTheFourLooks()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings at " + FrameworkPaths.PanelSettings);
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)(LookHeightPx * Looks.Length), 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("TsVoiceRecorderViewTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            var top = document.rootVisualElement;
            _spots.Clear();
            _now = 10f;
            float y = 0f;
            foreach (var (style, mode) in Looks)
            {
                var root = new VisualElement { name = style + "-" + mode };
                root.style.position = Position.Absolute;
                root.style.top = y;
                root.style.width = PageWidthPx;
                root.style.height = LookHeightPx;
                ThemeController.ApplyLook(root, style, mode);
                top.Add(root);
                y += LookHeightPx;
                var spot = new Spot { Look = style + " " + mode };
                var panel = new TsPanel("solid") { Cta = true };
                panel.style.flexGrow = 1f;
                panel.style.justifyContent = Justify.FlexEnd;
                spot.Bar = new TsField("search", "Ask me anything") { Lines = FieldLinesRule.UpTo, Lift = "raised" };
                spot.Bar.AddAskTools(words => spot.Asked.Add(words));
                spot.Recorder = new TsVoiceRecorder { Clock = () => _now };
                spot.Recorder.Sent += take => spot.Sent.Add(take);
                spot.Recorder.Cancelled += () => spot.Cancelled++;
                spot.Bar.MicPressed += e => spot.Recorder.Begin(e);
                panel.Add(spot.Bar);
                panel.hierarchy.Add(spot.Recorder);
                root.Add(panel);
                _spots.Add(spot);
            }
            for (int f = 0; f < MaxFrames && !Ready(); f++)
            {
                // - one player-loop frame: the panel lays out and paints
                yield return null;
            }
            Assert.IsTrue(Ready(), $"the ask bars never laid out within {MaxFrames} frames -- SETUP (panel) is wrong");
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _spots.TrueForAll(s => s.Bar.AskTool != null && s.Bar.AskTool.layout.width > 0f);

        private IPanel Panel => _spots[0].Bar.panel;
        private static Vector2 Mic(Spot s) => s.Bar.AskTool.worldBound.center;
        private static bool Shown(VisualElement e) => e.resolvedStyle.display == DisplayStyle.Flex;

        // Frames until `done` (the recorder's tick runs on the panel's scheduler)
        private static IEnumerator Until(System.Func<bool> done, string what)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t0 < 2f) yield return null;
            Assert.IsTrue(done(), what);
        }

        private IEnumerator Tap(Vector2 at)
        {
            CardTestInput.TouchDown(Panel, at);
            yield return null;
            CardTestInput.TouchUp(Panel, at);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Tap_RecordsOn_PauseOffersTheMic_ResumeAndSend_HandTheTakeOn()
        {
            foreach (var s in _spots)
            {
                var r = s.Recorder;
                Assert.IsFalse(Shown(r), s.Look + ": hidden until the mic is touched");
                Assert.AreEqual("mic", s.Bar.AskTool.Icon, s.Look + ": the empty bar's tool is the mic");
                yield return Tap(Mic(s));
                Assert.AreEqual(RecorderMode.Recording, r.Mode, s.Look + ": a tap records on");
                Assert.IsTrue(Shown(r) && Shown(r.Veil) && Shown(r.Plate), s.Look + ": the veil and the plate");
                Assert.IsFalse(Shown(r.Pill), s.Look + ": no hold pill in the tap mode");
                Assert.AreEqual(AppWords.Get("vrec_listening"), r.Title.text, s.Look + ": the veil says Listening");
                Assert.AreEqual("pause", r.CenterButton.Icon, s.Look + ": recording, the centre pauses");
                _now += 3f;
                yield return Tap(r.CenterButton.worldBound.center);
                Assert.AreEqual(RecorderMode.Paused, r.Mode, s.Look + ": paused");
                Assert.AreEqual("mic", r.CenterButton.Icon, s.Look + ": paused, the centre is the mic");
                Assert.IsTrue(Shown(r.PlayButton), s.Look + ": paused, play it back");
                Assert.AreEqual("0:03", r.TimeLabel.text, s.Look + ": the time");
                _now += 50f;
                yield return Tap(r.CenterButton.worldBound.center);
                Assert.AreEqual(RecorderMode.Recording, r.Mode, s.Look + ": the mic records on");
                _now += 2f;
                yield return Tap(r.SendButton.worldBound.center);
                Assert.AreEqual(RecorderMode.Idle, r.Mode, s.Look + ": sent, the recorder closes");
                Assert.AreEqual(1, s.Sent.Count, s.Look + ": one take sent");
                Assert.AreEqual(5f, s.Sent[0].Seconds, Eps, s.Look + ": 3 + 2 seconds, the pause not counted");
                Assert.AreEqual(RecorderOutcome.Sent, r.Outcome);
                Assert.IsFalse(Shown(r), s.Look + ": hidden again");
            }
        }

        [UnityTest]
        public IEnumerator Hold_LiftingSends()
        {
            var s = _spots[0];
            var r = s.Recorder;
            CardTestInput.TouchDown(Panel, Mic(s));
            yield return null;
            Assert.AreEqual(RecorderMode.Pressed, r.Mode, "the touch starts the take at once");
            _now += VoiceRecorderRule.HoldS + 0.05f;
            yield return Until(() => r.Mode == RecorderMode.Holding, "held HoldS: a hold");
            Assert.IsTrue(Shown(r.Pill) && Shown(r.HeldButton) && Shown(r.Lock), "the pill, the held mic and the lock rail");
            Assert.AreEqual(AppWords.Get("vrec_let_go_send"), r.Hint.text, "let go to send");
            _now += 2f;
            CardTestInput.TouchUp(Panel, Mic(s));
            yield return null;
            Assert.AreEqual(1, s.Sent.Count, "lifting sends");
            Assert.AreEqual(2f + VoiceRecorderRule.HoldS + 0.05f, s.Sent[0].Seconds, Eps);
            Assert.AreEqual(RecorderMode.Idle, r.Mode);
        }

        [UnityTest]
        public IEnumerator Hold_SlideLeft_LiftingCancels()
        {
            var s = _spots[1];
            var r = s.Recorder;
            Vector2 at = Mic(s);
            CardTestInput.TouchDown(Panel, at);
            yield return null;
            _now += 1f;
            yield return Until(() => r.Mode == RecorderMode.Holding, "a hold");
            float target = r.HeldButton.worldBound.width;
            Vector2 left = at + new Vector2(-target * 3f, 0f);
            CardTestInput.TouchMove(Panel, left);
            yield return null;
            Assert.AreEqual(RecorderMode.HoldCancel, r.Mode, "slid past the cancel line");
            Assert.AreEqual(AppWords.Get("vrec_let_go_cancel"), r.PillWords.text, "let go to cancel");
            Assert.IsTrue(r.Pill.ClassListContains(TsVoiceRecorder.Block + "__pill--cancel"), "the one red line");
            CardTestInput.TouchUp(Panel, left);
            yield return null;
            Assert.AreEqual(1, s.Cancelled, "lifting deletes");
            Assert.AreEqual(0, s.Sent.Count, "nothing sent");
            Assert.AreEqual(RecorderMode.Idle, r.Mode);
        }

        [UnityTest]
        public IEnumerator Hold_SlideUp_Locks_TheTapModeRecordsOn_DeleteCancels()
        {
            var s = _spots[2];
            var r = s.Recorder;
            Vector2 at = Mic(s);
            CardTestInput.TouchDown(Panel, at);
            yield return null;
            _now += 1f;
            yield return Until(() => r.Mode == RecorderMode.Holding, "a hold");
            float target = r.HeldButton.worldBound.width;
            Vector2 up = at + new Vector2(0f, -target * 2.5f);
            CardTestInput.TouchMove(Panel, up);
            yield return null;
            Assert.AreEqual(RecorderMode.HoldLocked, r.Mode, "slid past the lock line");
            Assert.AreEqual("lock", r.HeldButton.Icon, "the held mic shows the lock");
            CardTestInput.TouchUp(Panel, up);
            yield return null;
            Assert.AreEqual(RecorderMode.Recording, r.Mode, "locked: lifting leaves the tap mode recording");
            Assert.IsTrue(Shown(r.Plate), "the plate");
            yield return Tap(r.DeleteButton.worldBound.center);
            Assert.AreEqual(1, s.Cancelled, "delete cancels");
            Assert.AreEqual(RecorderMode.Idle, r.Mode);
        }

        [UnityTest]
        public IEnumerator Words_TheMicBecomesSend_TapSends_UpToThreeLines()
        {
            var s = _spots[3];
            s.Bar.Value = "Who built the King's Tower?";
            yield return null;
            Assert.AreEqual("send", s.Bar.AskTool.Icon, "with words the mic is Send");
            Assert.AreEqual("main", s.Bar.AskTool.Kind, "Send is the main button");
            yield return Tap(Mic(s));
            Assert.AreEqual(RecorderMode.Idle, s.Recorder.Mode, "Send never opens the recorder");
            CollectionAssert.AreEqual(new[] { "Who built the King's Tower?" }, s.Asked, "the words handed on");
            Assert.AreEqual("", s.Bar.Value, "the field empties");
            Assert.AreEqual("mic", s.Bar.AskTool.Icon, "empty again: the mic");
            s.Bar.Value = "Was the King's Tower where the ministry is now? And who lived in it, before the earthquake took it? And is any of it left to see today? Could I walk there from here, and how long would it take?";
            yield return null;
            yield return null;
            Assert.AreEqual(FieldLinesRule.UpTo, s.Bar.LinesShown, "long words: up to three lines");
            s.Bar.Value = "Who?";
            yield return null;
            yield return null;
            Assert.AreEqual(FieldLinesRule.One, s.Bar.LinesShown, "short again: one line");
        }
    }
}
