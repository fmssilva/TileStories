// The kit's gesture clients printed mid-gesture: compare dragged, recorder held.
// Before / after prints of U-KIT-GESTURE-2 (the frames must match); real finger events on a real panel, premium light.
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class GestureClientPrintsTests
    {
        private const float PageWidthPx = 390f, PageHeightPx = 700f;

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _root;
        private Texture2D _picture;
        private float _now = 10f;

        [UnitySetUp]
        public IEnumerator OpenAPanel()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings");
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("GestureClientPrintsTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _root = new VisualElement();
            _root.style.width = PageWidthPx;
            _root.style.height = PageHeightPx;
            ThemeController.ApplyLook(_root, "premium", "light");
            document.rootVisualElement.Add(_root);
            _picture = new Texture2D(64, 64);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++) _picture.SetPixel(x, y, Color.Lerp(new Color(0.2f, 0.35f, 0.6f), new Color(0.9f, 0.8f, 0.55f), (x + y) / 126f));
            _picture.Apply();
            yield return null;
        }

        [TearDown]
        public void Close()
        {
            Object.DestroyImmediate(_host);
            Object.DestroyImmediate(_panel);
            Object.DestroyImmediate(_picture);
            _texture.Release();
            Object.DestroyImmediate(_texture);
        }

        private IEnumerator Finger(TouchPhase phase, Vector2 at)
        {
            var touch = new Touch { fingerId = 0, position = at, phase = phase, pressure = 1f };
            EventBase evt = phase switch
            {
                TouchPhase.Began => PointerDownEvent.GetPooled(touch, EventModifiers.None),
                TouchPhase.Moved => PointerMoveEvent.GetPooled(touch, EventModifiers.None),
                _ => PointerUpEvent.GetPooled(touch, EventModifiers.None),
            };
            using (evt) _root.panel.visualTree.SendEvent(evt);
            yield return null;
        }

        private IEnumerator Print(string name)
        {
            for (int i = 0; i < 4; i++) yield return null;
            var before = RenderTexture.active;
            RenderTexture.active = _texture;
            var tex = new Texture2D(_texture.width, _texture.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, _texture.width, _texture.height), 0, 0);
            tex.Apply();
            RenderTexture.active = before;
            try { File.WriteAllBytes(TestEvidence.PathFor("rounds/U-KIT-GESTURE-2", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.DestroyImmediate(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GestureMid([Values("before", "after")] string run)
        {
            var compare = new TsCompare { Framed = true };
            compare.style.position = Position.Absolute;
            compare.style.left = 15f;
            compare.style.top = 20f;
            compare.style.width = 360f;
            compare.style.height = 240f;
            compare.SetPictures(_picture, null);
            compare.SetTags("1750", "Today");
            compare.Use(ThenNowRule.Slide, 0.4f);
            _root.Add(compare);

            var bar = new TsField("search", "Ask me anything") { Lines = FieldLinesRule.UpTo, Lift = "raised" };
            bar.AddAskTools(_ => { });
            var recorder = new TsVoiceRecorder { Clock = () => _now };
            bar.MicPressed += e => recorder.Begin(e);
            var panel = new TsPanel("solid") { Cta = true };
            panel.style.position = Position.Absolute;
            panel.style.left = 0f;
            panel.style.top = 280f;
            panel.style.width = PageWidthPx;
            panel.style.height = 420f;
            panel.style.justifyContent = Justify.FlexEnd;
            panel.Add(bar);
            panel.hierarchy.Add(recorder);
            _root.Add(panel);
            for (int f = 0; f < 120 && (bar.AskTool == null || !(bar.AskTool.layout.width > 0f) || !(compare.layout.width > 0f)); f++) yield return null;
            Assert.Greater(compare.layout.width, 0f, "precondition: the compare frame is laid out");

            Vector2 at = compare.worldBound.center;
            yield return Finger(TouchPhase.Began, at);
            for (int i = 1; i <= 6; i++) yield return Finger(TouchPhase.Moved, at + new Vector2(-15f * i, 3f * i));
            Assert.IsTrue(compare.Dragging, "mid-drag");

            Vector2 mic = bar.AskTool.worldBound.center;
            var touch = new Touch { fingerId = 1, position = mic, phase = TouchPhase.Began, pressure = 1f };
            using (var down = PointerDownEvent.GetPooled(touch, EventModifiers.None)) _root.panel.visualTree.SendEvent(down);
            yield return null;
            _now += VoiceRecorderRule.HoldS + 0.5f;
            float t0 = Time.realtimeSinceStartup;
            while (recorder.Mode != RecorderMode.Holding && Time.realtimeSinceStartup - t0 < 2f) yield return null;
            Assert.AreEqual(RecorderMode.Holding, recorder.Mode, "the mic is held");
            touch.position = mic + new Vector2(-30f, 0f);
            touch.phase = TouchPhase.Moved;
            using (var move = PointerMoveEvent.GetPooled(touch, EventModifiers.None)) _root.panel.visualTree.SendEvent(move);
            yield return Print("clients_mid_" + run);

            yield return Finger(TouchPhase.Ended, at + new Vector2(-90f, 18f));
            touch.phase = TouchPhase.Ended;
            using (var up = PointerUpEvent.GetPooled(touch, EventModifiers.None)) _root.panel.visualTree.SendEvent(up);
            yield return null;
        }
    }
}
