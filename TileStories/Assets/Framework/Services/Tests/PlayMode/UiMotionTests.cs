using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // UiMotion on a real panel: presets end shown; Reduce Motion is a 0.2 s fade.
    // UiMotion on a real panel: every enter preset ends at opacity 1 within its duration at each motion level; Reduce Motion plays a
    // 0.2 s fade that moves nothing; an exit removes its element, unless an enter follows it; Cuts shows it at once. One UIDocument on the shared PanelSettings,
    // marked with the theme, so the values are the theme's tokens (the kit's EnterExitPresetRuleTests own the plans' numbers).
    [Category("Services")]
    public class UiMotionTests
    {
        // A transition's end comes on a frame after its duration: one slow frame, the scheduler's tick and UiMotion's own grace
        private const float EndToleranceS = 0.25f;
        private const float BoxSizePx = 120f;

        private GameObject _host;
        private VisualElement _root;
        private MotionLevel _motionBefore;
        private bool _cutBefore;

        [SetUp]
        public void SetUp()
        {
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
            _host = new GameObject("UiMotionTests");
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(document.panelSettings, "precondition: the shared PanelSettings");
            _root = document.rootVisualElement;
            ThemeController.Apply(_root);
        }

        [TearDown]
        public void TearDown()
        {
            ThemeController.SetMotion(_motionBefore, _cutBefore);
            Object.Destroy(_host);
        }

        private VisualElement NewBox()
        {
            var box = new VisualElement { name = "box" };
            box.style.width = BoxSizePx;
            box.style.height = BoxSizePx;
            _root.Add(box);
            return box;
        }

        private static float ThemeNumber(VisualElement el, string token)
        {
            Assert.IsTrue(ThemeController.TryResolverFor(el, out var resolver), "precondition: the box sits under the marked root");
            Assert.IsTrue(resolver.TryNumber(token, out float value), "precondition: the theme holds " + token);
            return value;
        }

        // Every enter preset, at each level: it plays (or fades), and ends shown at full opacity no later than its delay + duration
        [UnityTest]
        public IEnumerator EveryEnterPreset_EndsAtOpacity1_WithinItsDuration(
            [Values("rise", "pop", "fade", "grow", "reveal", "drop", "slide", "side")] string key,
            [Values(MotionLevel.Follow, MotionLevel.Calm, MotionLevel.Reduced)] MotionLevel level)
        {
            ThemeController.SetMotion(level, false);
            var box = NewBox();
            yield return null;
            bool done = false;
            float start = Time.realtimeSinceStartup;
            var plan = UiMotion.Enter(box, key, done: () => done = true);
            Assert.AreEqual(level == MotionLevel.Reduced ? PresetForm.Fade : PresetForm.Play, plan.Form, key + " at " + level + ": its form");
            Assert.Greater(plan.DurationS, 0, "precondition: a duration read from the theme, never 0");
            yield return null;
            Assert.Less(box.resolvedStyle.opacity, 1f, key + ": it starts transparent, not shown at once");
            float limit = (float)(plan.DurationS + plan.DelayS) + EndToleranceS;
            while (!done && Time.realtimeSinceStartup - start < limit + 1f) yield return null;
            float took = Time.realtimeSinceStartup - start;
            Assert.IsTrue(done, key + " at " + level + ": it ended");
            Assert.LessOrEqual(took, limit, key + " at " + level + ": ended within its delay + duration (" + plan.DurationS + " s) + " + EndToleranceS + " s");
            yield return null;
            Assert.AreEqual(1f, box.resolvedStyle.opacity, 1e-3f, key + " at " + level + ": shown at full opacity");
            Assert.AreEqual(Vector3.one, box.resolvedStyle.scale.value, key + ": at its own scale");
            Assert.AreEqual(0f, box.resolvedStyle.translate.x, 1e-3f, key + ": back in place (x)");
            Assert.AreEqual(0f, box.resolvedStyle.translate.y, 1e-3f, key + ": back in place (y)");
        }

        // Reduce Motion: a 0.2 s linear fade (the theme's --ts-duration-fade), nothing travels, on any preset
        [UnityTest]
        public IEnumerator Reduced_IsAPoint2SecondFade_ThatMovesNothing()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            var box = NewBox();
            yield return null;
            float fade = ThemeNumber(box, EnterExitPresetRule.FadeDuration);
            Assert.AreEqual(0.2f, fade, 1e-4f, "the theme's fade is 0.2 s (decided: Reduced = a 0.2 s fade)");
            bool done = false;
            var plan = UiMotion.Enter(box, "drop", done: () => done = true);
            Assert.AreEqual(PresetForm.Fade, plan.Form, "Drop under Reduce Motion is a fade");
            Assert.AreEqual(fade, (float)plan.DurationS, 1e-4f, "its duration is the fade's");
            Assert.AreEqual("linear", plan.Ease, "linear");
            Assert.IsFalse(plan.Travels, "nothing travels");
            float start = Time.realtimeSinceStartup;
            yield return null;
            yield return null;
            Assert.AreEqual(0f, box.resolvedStyle.translate.y, 1e-3f, "mid-fade it has not moved (a Drop would start above)");
            while (!done && Time.realtimeSinceStartup - start < 2f) yield return null;
            Assert.IsTrue(done, "the fade ended");
            Assert.LessOrEqual(Time.realtimeSinceStartup - start, fade + EndToleranceS, "within 0.2 s + " + EndToleranceS + " s");
            Assert.AreEqual(1f, box.resolvedStyle.opacity, 1e-3f, "shown");
        }

        // Follow: Drop starts above its rest place by the theme's --ts-space-6 (the plan's numbers reach the panel)
        [UnityTest]
        public IEnumerator Drop_StartsAboveByItsDistance_ThenLands()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            var box = NewBox();
            yield return null;
            var plan = UiMotion.Enter(box, "drop");
            float space6 = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(box, out var resolver) && resolver.TryPixels("--ts-space-6", out space6),
                "precondition: the theme's --ts-space-6");
            Assert.AreEqual(-space6, (float)plan.FromTranslateY, 1e-3f, "the plan starts it --ts-space-6 above");
            yield return null;
            // - by the first frame the panel has it on its way down: above its rest place, never below or past its start
            float y = box.resolvedStyle.translate.y;
            Assert.Less(y, 0f, "on the first frame it is still above its rest place (it drops in)");
            Assert.GreaterOrEqual(y, -space6 - 1f, "...never higher than --ts-space-6 above");
        }

        // An exit fades its element out and removes it; the Lab's key "exit" is the kit's exit_fade
        [UnityTest]
        public IEnumerator Exit_FadesOut_ThenRemovesTheElement()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            var box = NewBox();
            yield return null;
            var plan = UiMotion.Exit(box, EnterExitPresetRule.LabExitKey);
            Assert.AreEqual(ThemeNumber(_root, "--ts-duration-exit"), (float)plan.DurationS, 1e-4f, "the exit's duration token");
            float start = Time.realtimeSinceStartup;
            while (box.parent != null && Time.realtimeSinceStartup - start < 2f) yield return null;
            Assert.IsNull(box.parent, "removed once faded");
            Assert.LessOrEqual(Time.realtimeSinceStartup - start, (float)plan.DurationS + EndToleranceS, "within its duration");
        }

        // A quick close-then-reopen: Exit then Enter on one element; the exit's timer and end never fire for it, so the element stays
        // on its parent and ends shown (before the play token, the exit's timer removed it)
        [UnityTest]
        public IEnumerator ExitThenEnter_TheElementStays_AndEndsShown()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            var box = NewBox();
            yield return null;
            var exit = UiMotion.Exit(box);
            yield return null;
            bool entered = false;
            var enter = UiMotion.Enter(box, "fade", done: () => entered = true);
            float wait = (float)(System.Math.Max(exit.DurationS, enter.DurationS + enter.DelayS)) + EndToleranceS + 0.2f;
            float start = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - start < wait) yield return null;
            Assert.AreSame(_root, box.parent, "the element stays on its parent after the exit's time");
            Assert.IsTrue(entered, "the enter ended");
            Assert.AreEqual(1f, box.resolvedStyle.opacity, 1e-3f, "shown");
        }

        // Under Reduce Motion = Cuts an enter is shown at once: no frame at a lower opacity
        [UnityTest]
        public IEnumerator Cuts_ShowsAtOnce()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, true);
            var box = NewBox();
            yield return null;
            bool done = false;
            var plan = UiMotion.Enter(box, "pop", done: () => done = true);
            Assert.AreEqual(PresetForm.Cut, plan.Form, "a cut");
            Assert.IsTrue(done, "ended at once");
            yield return null;
            Assert.AreEqual(1f, box.resolvedStyle.opacity, 1e-3f, "shown on the first frame");
        }
    }
}
