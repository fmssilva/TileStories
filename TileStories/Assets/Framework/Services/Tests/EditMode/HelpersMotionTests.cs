// The helpers under the motion gate (UiMotion.Of, Cue): Full, Calm, Reduced.
// Full runs, Calm runs once then holds the still form, Reduced holds it at once.
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HelpersMotionTests
    {
        [SetUp, TearDown]
        public void Reset() => Helpers.ResetStaticState();

        private static (HelperHandle Handle, EdgeIndicatorView Edge) Shown(string mark, double at, HelperKind kind = HelperKind.Turn)
        {
            var app = new VisualElement();
            app.AddToClassList(ThemeController.AppClass);
            var host = new VisualElement();
            if (mark != null) host.AddToClassList(mark);
            app.Add(host);
            var handle = Helpers.Show(kind, HelperTarget.On(host, "motion"), host);
            handle.Pinned = at;
            var target = HelperTarget.On(host);
            target.Side = EdgeSide.Right;
            target.Point = new Vector2(380f, 400f);
            target.Chevron = 1f;
            target.Glow = 1f;
            handle.Move(target);
            return (handle, handle.Part<EdgeIndicatorView>());
        }

        [Test]
        public void Full_Runs_TheFirstRisingTheTipAtRest()
        {
            var (handle, edge) = Shown(null, 0.09);
            Assert.AreEqual(HelperPace.Run, handle.Pace);
            Assert.Greater(edge.RunAlpha(0), edge.RunAlpha(1), "t .09: the first chevron lights first");
            Assert.Greater(edge.StreakAlpha, 0f, "the streak runs with it");
        }

        [Test]
        public void Reduced_HoldsTheStillForm_AtOnce()
        {
            var (handle, edge) = Shown(UiMotion.ReducedClass, 0.09);
            Assert.AreEqual(HelperPace.Still, handle.Pace);
            Assert.AreEqual((0.42f, 1f), (edge.RunAlpha(0), edge.RunAlpha(1)), "rest toward the tip, the tip lit");
            Assert.AreEqual(0f, edge.StreakAlpha, "no streak");
            Assert.AreEqual(1f, edge.GlowAlpha, 1e-4f, "the light held full");
            var (_, toward) = Shown(UiMotion.ReducedClass, 0.09, HelperKind.Toward);
            Assert.AreEqual(((float)Helpers.TowardLow, 1f), (toward.RunAlpha(0), toward.RunAlpha(1)), "Toward holds its rest at its floor, --ts-cmp-helper-toward-low");
        }

        [Test]
        public void Calm_RunsOnce_ThenHoldsTheSameStillForm()
        {
            var (running, during) = Shown(UiMotion.CalmClass, 0.09);
            Assert.AreEqual(HelperPace.Once, running.Pace);
            Assert.Greater(during.RunAlpha(0), during.RunAlpha(1), "the first pulse runs");
            var (_, after) = Shown(UiMotion.CalmClass, 2.0);
            Assert.AreEqual((0.42f, 1f), (after.RunAlpha(0), after.RunAlpha(1)), "after one pulse: the still form");
            Assert.AreEqual(0f, after.StreakAlpha, "and no streak");
        }
    }
}
