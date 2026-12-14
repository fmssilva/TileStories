using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    // The Celebration on the gallery's real panel at 0 / 0.5 / 1 of its time, both styles, and under Reduce Motion.
    // Premium: the seal's stroke drawn by ConfettiRule, the gold glow, 10 sparks, "In place", 1.0 s; Playful: confetti (34 at most),
    // "Yes!", 1.2 s; Reduce Motion: no pieces, no stroke, "In place"; Off: nothing seen, done once. The layer leaves at the end.
    [Category("Services")]
    public class CelebrateEffectTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private VisualElement _layer;
        private UiEffectDriver _driver;
        private double _now;
        private MotionLevel _motionBefore;
        private bool _cutBefore;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
            ThemeController.SetMotion(MotionLevel.Follow, false);
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
            _layer = new VisualElement { name = "celebrate-test-layer" };
            _layer.style.position = Position.Absolute;
            _layer.style.left = 0;
            _layer.style.top = 0;
            _layer.style.width = 390;
            _layer.style.height = 844;
            _harness.GetComponent<UIDocument>().rootVisualElement.Add(_layer);
            _now = 0;
            _driver = new UiEffectDriver(() => _now, false);
            UiEffects.Driver = _driver;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            UiEffects.ResetStaticState();
            ThemeController.SetMotion(_motionBefore, _cutBefore);
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCelebrateEffectTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private VisualElement Subject(string style)
        {
            _layer.Clear();
            var table = ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
            var stage = new VisualElement();
            stage.style.position = Position.Absolute;
            stage.style.width = 390;
            stage.style.height = 844;
            ThemeController.ApplyLook(stage, table.Themes.First(t => table.StyleOf(t) == style), "light");
            _layer.Add(stage);
            var el = new VisualElement { name = "subject" };
            el.style.position = Position.Absolute;
            el.style.left = 100;
            el.style.top = 300;
            el.style.width = 160;
            el.style.height = 100;
            stage.Add(el);
            return el;
        }

        private void At(double seconds)
        {
            _now = seconds;
            _driver.Tick();
        }

        [UnityTest]
        public IEnumerator PremiumGoldSeal_StrokeGlowSparks_InPlace_OneSecond()
        {
            var el = Subject(EffectLibraryDefaults.Glass);
            yield return null;
            int done = 0;
            var h = UiEffects.Play(el, EffectRoles.Celebrate, done: () => done++);
            Assert.AreEqual(ConfettiRule.Duration(ConfettiRule.GoldSeal), (float)h.DurationS, 1e-4f, "MD-144: 1.0 s");
            var layer = CelebrateEffect.LayerOf(el);
            Assert.AreEqual(ConfettiRule.GoldSeal, layer.Look);
            Assert.AreEqual(0f, layer.Stroke, 1e-4f, "t 0: no stroke yet");
            Assert.IsNotNull(layer.Glow, "the gold glow");
            Assert.AreEqual(AppWords.Get("celebrate_in_place"), layer.Words.text);
            At(0.5);
            yield return null;
            Assert.AreEqual(ConfettiRule.SealStroke(0.5f), layer.Stroke, 1e-4f, "t 0.5: the stroke on its curve");
            Assert.Greater(layer.PiecesShown, 0, "sparks in the air");
            Assert.LessOrEqual(layer.PiecesShown, ConfettiRule.SparkCount, "10 sparks at most");
            At(h.DurationS);
            yield return null;
            Assert.AreEqual(1, done, "done once");
            Assert.IsNull(CelebrateEffect.LayerOf(el), "the layer gone");
        }

        [UnityTest]
        public IEnumerator PlayfulConfetti_ThePiecesInRoleColours_Yes_OnePointTwoSeconds()
        {
            var el = Subject(EffectLibraryDefaults.Balloons);
            yield return null;
            int done = 0;
            var h = UiEffects.Play(el, EffectRoles.Celebrate, done: () => done++);
            Assert.AreEqual(1.2f, (float)h.DurationS, 1e-4f);
            var layer = CelebrateEffect.LayerOf(el);
            Assert.AreEqual(AppWords.Get("celebrate_yes"), layer.Words.text, "the Yes! stamp");
            At(0.1);
            yield return null;
            Assert.Greater(layer.PiecesShown, ConfettiRule.SparkCount, "a burst of confetti");
            Assert.LessOrEqual(layer.PiecesShown, ConfettiRule.ConfettiCount, "34 at most");
            Assert.AreEqual(0f, layer.Stroke, "no seal");
            At(0.6);
            yield return null;
            Assert.IsNotNull(CelebrateEffect.LayerOf(el), "still playing at 0.5 of its time");
            At(h.DurationS);
            yield return null;
            Assert.AreEqual(1, done);
            Assert.IsNull(CelebrateEffect.LayerOf(el));
        }

        [UnityTest]
        public IEnumerator ReduceMotion_AStillShine_InPlace_NoPieces([Values(EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons)] string style)
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            var el = Subject(style);
            yield return null;
            UiEffects.Play(el, EffectRoles.Celebrate);
            var layer = CelebrateEffect.LayerOf(el);
            Assert.IsTrue(layer.Still, style + ": the still form");
            Assert.AreEqual(AppWords.Get("celebrate_in_place"), layer.Words.text);
            At(0.5);
            yield return null;
            Assert.AreEqual(0, layer.PiecesShown, "no pieces");
            Assert.AreEqual(0f, layer.Stroke, "no stroke drawing");
        }

        [UnityTest]
        public IEnumerator Off_NothingSeen_DoneOnce()
        {
            var el = Subject(EffectLibraryDefaults.Glass);
            yield return null;
            int done = 0;
            UiEffects.Play(el, EffectRoles.Celebrate, EffectLibraryDefaults.CelebrateOff, done: () => done++);
            Assert.IsNull(CelebrateEffect.LayerOf(el), "Off: no layer");
            yield return null;
            Assert.AreEqual(1, done, "done once");
        }
    }
}
