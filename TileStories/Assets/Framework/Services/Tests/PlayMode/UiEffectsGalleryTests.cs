using System.Collections;
using System.Collections.Generic;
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
    // UiEffects on the ComponentGallery scene's real panel, on an injected clock.
    // Every motion role in both styles ends at rest (an exit at opacity 0, held); OpenFromOrigin's shown rectangle at t = 0, 0.25, 0.5,
    // 1 is OriginZoomRule's within 1 px (the origin's at 0, the screen's at 1); an exit interrupted by an enter hands over where it
    // stood, its done never fires and the enter's fires once; Reduce Motion is a crossfade with zero travel; Exit then Enter at once
    // keeps the element. The pure numbers are the EditMode fixtures'.
    [Category("Services")]
    public class UiEffectsGalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private const float Px = 1f;
        private const float StageW = 390f;
        private const float StageH = 844f;

        private ComponentGalleryHarness _harness;
        private VisualElement _layer;
        private UiEffectDriver _driver;
        private double _now;
        private MotionLevel _motionBefore;
        private bool _cutBefore;

        private static readonly string[] Styles = { EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons };
        private static IEnumerable<string> MotionRoles => EffectRoles.Motion;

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
            var root = _harness.GetComponent<UIDocument>().rootVisualElement;
            _layer = new VisualElement { name = "fx-test-layer" };
            _layer.style.position = Position.Absolute;
            _layer.style.left = 0;
            _layer.style.top = 0;
            _layer.style.width = StageW;
            _layer.style.height = StageH;
            root.Add(_layer);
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
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterUiEffectsGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        // A stage in one look, filling the layer
        private VisualElement Stage(string style)
        {
            _layer.Clear();
            var stage = new VisualElement { name = "stage" };
            stage.style.position = Position.Absolute;
            stage.style.left = 0;
            stage.style.top = 0;
            stage.style.width = StageW;
            stage.style.height = StageH;
            // - the look of the Theme that wears `style` (Premium -> Glass, Playful -> Balloons)
            var table = ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
            ThemeController.ApplyLook(stage, table.Themes.First(t => table.StyleOf(t) == style), "light");
            _layer.Add(stage);
            return stage;
        }

        private static VisualElement Box(VisualElement parent, string name, float left, float top, float w, float h)
        {
            var e = new VisualElement { name = name };
            e.style.position = Position.Absolute;
            e.style.left = left;
            e.style.top = top;
            e.style.width = w;
            e.style.height = h;
            parent.Add(e);
            return e;
        }

        // Move the clock to time t of a play that started at 0 and tick
        private void At(double delayS, double durationS, double t)
        {
            _now = delayS + t * durationS;
            _driver.Tick();
        }

        private static void AssertAtRest(VisualElement el, string what)
        {
            var r = el.resolvedStyle;
            Assert.AreEqual(1f, r.opacity, 1e-3f, what + ": opacity 1");
            Assert.AreEqual(Vector3.one, r.scale.value, what + ": its own scale");
            Assert.AreEqual(0f, r.translate.x, 1e-3f, what + ": in place (x)");
            Assert.AreEqual(0f, r.translate.y, 1e-3f, what + ": in place (y)");
            Assert.AreEqual(0f, r.rotate.angle.value, 1e-3f, what + ": level");
        }

        private static void Near(Rect want, Rect got, string what)
        {
            Assert.AreEqual(want.x, got.x, Px, what + ": left");
            Assert.AreEqual(want.y, got.y, Px, what + ": top");
            Assert.AreEqual(want.width, got.width, Px, what + ": width");
            Assert.AreEqual(want.height, got.height, Px, what + ": height");
        }

        private static Rect R(EffectRect r) => new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H);
        private static EffectRect E(Rect r) => new EffectRect(r.x, r.y, r.width, r.height);

        // Every motion role, in both styles, plays and ends at rest (an exit held at opacity 0; a page back in its place; a turn's new
        // slide in place; parallax back at rest once unbound); done fires once
        [UnityTest]
        public IEnumerator EachRole_BothStyles_EndsAtRest([ValueSource(nameof(MotionRoles))] string role, [ValueSource(nameof(Styles))] string style)
        {
            var stage = Stage(style);
            var family = EffectRoles.FamilyOf(role);
            int done = 0;
            switch (family)
            {
                case MotionFamily.Page:
                {
                    var origin = Box(stage, "origin", 24, 520, 171, 128);
                    var page = Box(stage, "page", 0, 0, StageW, StageH);
                    yield return null;
                    var h = UiEffects.OpenFromOrigin(page, origin, done: () => done++);
                    double d = h.DurationS;
                    Assert.Greater(d, 0, "precondition: the page's duration from the theme");
                    Assert.IsTrue(page.parent.ClassListContains("ts-fx-clip"), "playing inside its clip box");
                    At(0, d, 1);
                    yield return null;
                    Assert.AreEqual(1, done, "done once");
                    Assert.AreSame(stage, page.parent, "the page back in its place");
                    Assert.IsNull(stage.Q(className: "ts-fx-clip"), "no clip box left");
                    AssertAtRest(page, role + " " + style);
                    Near(new Rect(0, 0, StageW, StageH), page.worldBound, "the page fills its screen");
                    yield break;
                }
                case MotionFamily.Carousel:
                {
                    var leaving = Box(stage, "leaving", 0, 0, StageW, 300);
                    var coming = Box(stage, "coming", 0, 0, StageW, 300);
                    yield return null;
                    var h = UiEffects.Turn(leaving, coming, 1, done: () => done++);
                    double d = h.DurationS;
                    At(0, d, 0.5);
                    yield return null;
                    Assert.IsFalse(_driver.PoseOf(coming).AtRest(), "mid-turn the new slide is on its way");
                    At(0, d, 1);
                    yield return null;
                    Assert.AreEqual(1, done, "done once");
                    AssertAtRest(coming, role + " " + style + ": the new slide");
                    yield break;
                }
                case MotionFamily.Parallax:
                {
                    var scroll = new ScrollView(ScrollViewMode.Vertical);
                    scroll.style.position = Position.Absolute;
                    scroll.style.width = StageW;
                    scroll.style.height = 400;
                    stage.Add(scroll);
                    var frame = Box(scroll.contentContainer, "frame", 0, 0, StageW, 200);
                    frame.style.position = Position.Relative;
                    var filler = new VisualElement();
                    filler.style.height = 2000;
                    scroll.Add(filler);
                    var picture = Box(frame, "picture", 0, -60, StageW, 320);
                    yield return null;
                    yield return null;
                    var preset = UiEffects.Resolve(picture, role).Motion;
                    var unbind = UiEffects.Parallax(picture, scroll, 60);
                    scroll.scrollOffset = new Vector2(0, 100);
                    yield return null;
                    Assert.AreEqual((float)(100 * preset.Factor), picture.resolvedStyle.translate.y, 1e-3f, preset.Name + ": its share of 100 px of scroll");
                    unbind();
                    yield return null;
                    AssertAtRest(picture, role + " " + style + ": unbound");
                    yield break;
                }
                case MotionFamily.Celebrate:
                {
                    var el = Box(stage, "subject", 100, 300, 160, 100);
                    yield return null;
                    var h = UiEffects.Play(el, role, done: () => done++);
                    double d = h.DurationS;
                    Assert.Greater(d, 0, "precondition: " + role + "'s seconds (ConfettiRule)");
                    At(0, d, 0.3);
                    yield return null;
                    Assert.IsNotNull(CelebrateEffect.LayerOf(el), role + " " + style + ": its layer over the element at 30 %");
                    At(0, d, 1);
                    yield return null;
                    Assert.AreEqual(1, done, "done once");
                    Assert.IsNull(CelebrateEffect.LayerOf(el), "its layer gone at the end");
                    AssertAtRest(el, role + " " + style);
                    yield break;
                }
                default:
                {
                    var el = Box(stage, "subject", 100, 300, 160, 100);
                    yield return null;
                    var h = family == MotionFamily.Exit ? UiEffects.Exit(el, done: () => done++) : UiEffects.Play(el, role, done: () => done++);
                    double d = h.DurationS, delay = h.DelayS;
                    Assert.Greater(d, 0, "precondition: " + role + "'s duration from the theme");
                    At(delay, d, 0.3);
                    yield return null;
                    Assert.IsFalse(_driver.PoseOf(el).AtRest(1e-3), role + " " + style + ": on its way at 30 %");
                    At(delay, d, 1);
                    yield return null;
                    Assert.AreEqual(1, done, "done once");
                    Assert.AreEqual(0, _driver.Playing, "nothing left playing");
                    if (family == MotionFamily.Exit)
                    {
                        Assert.AreEqual(0f, el.resolvedStyle.opacity, 1e-3f, "an exit ends gone, held until its done removes it");
                        Assert.IsNotNull(el.parent, "...its own done kept it");
                    }
                    else AssertAtRest(el, role + " " + style);
                    yield break;
                }
            }
        }

        // OpenFromOrigin: the clip box as seen is OriginZoomRule's rectangle at 0 / 0.25 / 0.5, the origin's at 0, the screen's at 1
        [UnityTest]
        public IEnumerator OpenFromOrigin_RectsAtFourTimes_Within1Px([ValueSource(nameof(Styles))] string style)
        {
            var stage = Stage(style);
            var origin = Box(stage, "origin", 24, 520, 171, 128);
            var page = Box(stage, "page", 0, 0, StageW, StageH);
            yield return null;
            var originRect = origin.worldBound;
            var full = page.worldBound;
            var preset = UiEffects.Resolve(page, EffectRoles.Page).Motion;
            var plan = OriginZoomRule.Open(E(originRect), E(full), origin.resolvedStyle.borderTopLeftRadius, MotionForm.Play, preset.Factor);
            var h = UiEffects.OpenFromOrigin(page, origin);
            double d = h.DurationS;
            var box = page.parent;
            Assert.IsTrue(box.ClassListContains("ts-fx-clip"), "precondition: the clip box");
            foreach (double t in new[] { 0, 0.25, 0.5 })
            {
                At(0, d, t);
                yield return null;
                Near(R(OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, t))), box.worldBound, style + " t = " + t);
                if (t == 0) Near(originRect, box.worldBound, style + " t = 0: on the origin");
            }
            At(0, d, 1);
            yield return null;
            Near(full, page.worldBound, style + " t = 1: the screen");
        }

        // An exit interrupted half way by an enter: the enter starts where the exit stood, the exit's done never fires, the enter's once
        [UnityTest]
        public IEnumerator Interrupt_MidWay_HandsOverCleanly_DoneOnce([ValueSource(nameof(Styles))] string style)
        {
            var el = Box(Stage(style), "subject", 100, 300, 160, 100);
            yield return null;
            int exitDone = 0, enterDone = 0;
            var exit = UiEffects.Exit(el, done: () => exitDone++);
            double de = exit.DurationS;
            At(0, de, 0.5);
            var stood = _driver.PoseOf(el);
            Assert.Less(stood.Opacity, 1, "precondition: half faded");
            _now = 0;
            var enter = UiEffects.Enter(el, done: () => enterDone++);
            double di = enter.DurationS, delay = enter.DelayS;
            Assert.AreEqual(stood.Opacity, _driver.PoseOf(el).Opacity, 1e-6, "the enter starts at the exit's opacity (no jump)");
            Assert.AreEqual(stood.ScaleX, _driver.PoseOf(el).ScaleX, 1e-6, "...and scale");
            At(delay, di, 1);
            yield return null;
            Assert.AreEqual(0, exitDone, "the interrupted exit's done never fired");
            Assert.AreEqual(1, enterDone, "the enter's fired once");
            Assert.IsNotNull(el.parent, "the element stays");
            AssertAtRest(el, style);
        }

        // Reduce Motion: a crossfade on the fade's duration that moves nothing
        [UnityTest]
        public IEnumerator ReduceMotion_ACrossfade_ZeroTravel([ValueSource(nameof(Styles))] string style)
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            var el = Box(Stage(style), "subject", 100, 300, 160, 100);
            yield return null;
            var h = UiEffects.Enter(el, EffectRoles.EnterPanel);
            float fade = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(el, out var resolver) && resolver.TryNumber(EnterExitPresetRule.FadeDuration, out fade), "precondition: the fade token");
            Assert.AreEqual(fade, (float)h.DurationS, 1e-4f, "the fade's duration");
            At(0, h.DurationS, 0.5);
            yield return null;
            var r = el.resolvedStyle;
            Assert.AreEqual(0.5f, r.opacity, 0.01f, "half way: half shown");
            Assert.AreEqual(Vector3.one, r.scale.value, "no growth");
            Assert.AreEqual(0f, r.translate.x, 1e-3f, "no travel (x)");
            Assert.AreEqual(0f, r.translate.y, 1e-3f, "no travel (y)");
        }

        // Exit (its default removal) then Enter at once: the element stays and ends shown
        [UnityTest]
        public IEnumerator ExitThenEnter_TheElementStays()
        {
            var stage = Stage(EffectLibraryDefaults.Balloons);
            var el = Box(stage, "subject", 100, 300, 160, 100);
            yield return null;
            UiEffects.Exit(el);
            var enter = UiEffects.Enter(el);
            At(enter.DelayS, enter.DurationS * 2, 1);
            yield return null;
            Assert.AreSame(stage, el.parent, "still on its stage");
            AssertAtRest(el, "after exit then enter");
        }
    }
}
