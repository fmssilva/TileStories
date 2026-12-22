// The motion gate: LevelAt, Of and the engine follow the marks.
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class UiMotionGateTests
    {
        private static VisualElement Under(VisualElement parent, params string[] classes)
        {
            var e = new VisualElement();
            foreach (string c in classes) e.AddToClassList(c);
            parent?.Add(e);
            return e;
        }

        [Test]
        public void LevelAt_TheNearestMarkWins_TheAppRootIsFollow()
        {
            var app = Under(null, ThemeController.AppClass);
            var plain = Under(app);
            var reduced = Under(app, UiMotion.ReducedClass);
            var calmInReduced = Under(Under(reduced), UiMotion.CalmClass);
            var deep = Under(Under(reduced));
            Assert.IsFalse(UiMotion.LevelAt(plain).Reduce || UiMotion.LevelAt(plain).Calm, "under the app root, no mark: follow");
            Assert.IsTrue(UiMotion.LevelAt(deep).Reduce, "a reduced sub-tree reaches its depth");
            Assert.IsTrue(UiMotion.LevelAt(calmInReduced).Calm && !UiMotion.LevelAt(calmInReduced).Reduce, "the nearest mark wins");
        }

        [Test]
        public void Of_CalmKeepsTransitions_StopsLoops_ReducedCutsTheScrollTo()
        {
            var app = Under(null, ThemeController.AppClass);
            var calm = Under(Under(app, UiMotion.CalmClass));
            var reduced = Under(Under(app, UiMotion.ReducedClass));
            Assert.AreEqual(MotionForm.Play, UiMotion.Of(calm, MotionRule.Transition));
            Assert.AreEqual(MotionForm.Off, UiMotion.Of(calm, MotionRule.AmbientLoop));
            Assert.AreEqual(MotionForm.Play, UiMotion.Of(calm, MotionRule.ScrollTo));
            Assert.AreEqual(MotionForm.Cut, UiMotion.Of(reduced, MotionRule.ScrollTo));
            Assert.IsFalse(UiMotion.Plays(reduced, MotionRule.Travel));
            Assert.IsTrue(UiMotion.Plays(Under(app), MotionRule.AmbientLoop));
        }

        [Test]
        public void TheEngine_FollowsAReducedSubTree()
        {
            var app = Under(null, ThemeController.AppClass);
            var plain = Under(app);
            var reduced = Under(Under(app, UiMotion.ReducedClass));
            var preset = UiEffects.Resolve(plain, EffectRoles.EnterContent).Motion;
            Assert.AreEqual(MotionForm.Play, UiEffects.FormOf(plain, preset));
            Assert.AreNotEqual(MotionForm.Play, UiEffects.FormOf(reduced, preset), "a demo stage or a card marked reduced plays no entrance");
        }
    }
}
