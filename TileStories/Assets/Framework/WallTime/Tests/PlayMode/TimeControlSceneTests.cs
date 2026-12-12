using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Wall;
using TileStories.WallTime;
using TileStories.Services;

namespace TileStories.Tests
{
    // The wall's time on the REAL LivingRoom scene, with real taps and drags on the panel (the Lab's world/time-control.js and
    // time-card.js): the chip opens the control at the wall's home; a drag moves the years and the value line follows; a tap on the track
    // sweeps there (the wall's one runner); As painted sweeps home; the card's chip says the year while the wall is away and its x takes
    // the wall home; Done closes the control and the wall goes home.
    [Category("WallTime")]
    public class TimeControlSceneTests : SearchSceneFixture
    {
        // A fresh wall before every test: the wall's time and its control keep their state between tests, no reset seam (red on a shared wall: Done_ClosesTheControl)
        protected override string ReloadsEachTest => "the wall's time and its control keep their state between tests, no reset seam (red on a shared wall: Done_ClosesTheControl)";

        private TimeControlView _control;
        private TimeState _state;
        private WallTimeHost _host;

        [UnitySetUp]
        public IEnumerator FindTheControl()
        {
            _control = Object.FindAnyObjectByType<TimeControlView>();
            Assert.IsNotNull(_control, "precondition: the scene has the time control");
            var host = WallTimeHost.Of(Session);
            for (int i = 0; i < 120 && (!host.IsReady || _control.Root == null); i++) yield return null;
            Assert.IsTrue(host.IsReady, "the wall's time document was read");
            _state = host.State;
            _host = host;
            Assert.IsNotNull(_control.Root, "the control mounted on the scene's panel");
        }

        private double Years => _state.ValueOf(_state.Rule.YearsId);
        private TimeAxisDefinitionView Axis => new TimeAxisDefinitionView(_state);

        private IEnumerator TapOn(VisualElement e)
        {
            Assert.AreEqual(DisplayStyle.Flex, e.resolvedStyle.display, "precondition: " + e.name + " is shown");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
        }

        // A point of the ruler's track at a share of its width, in panel coordinates
        private Vector2 RulerAt(float share)
        {
            var r = _control.Ruler;
            var box = r.worldBound;
            float left = box.xMin + r.resolvedStyle.paddingLeft;
            return new Vector2(left + share * r.contentRect.width, box.center.y);
        }

        // Until the wall's sweep arrives (at most SweepCapSeconds: the longest sweep's, TimeFixedRules.SweepMaxSeconds, with room)
        private IEnumerator Settle()
        {
            Assert.IsTrue(_host.Sweeper.Running, "precondition: a sweep runs");
            float end = Time.realtimeSinceStartup + SweepCapSeconds;
            while (_host.Sweeper.Running && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsFalse(_host.Sweeper.Running, "the sweep arrived within " + SweepCapSeconds + " s");
        }

        private const float SweepCapSeconds = (float)TimeFixedRules.SweepMaxSeconds * 2f;

        [UnityTest]
        public IEnumerator Chip_OpensTheControl_AtTheWallsHome_WithEveryStopAsATick()
        {
            Assert.IsFalse(_control.IsOpen);
            yield return TapOn(_control.EntryButton);
            Assert.IsTrue(_control.IsOpen, "a real tap on Through time opens it");
            Assert.AreEqual(Axis.Home, Years, 1e-6, "it opens where the wall is: home");
            Assert.AreEqual("c. 1700 · As painted", _control.ValueLabel.text);
            Assert.AreEqual(7, _control.Ticks.Count);
            Assert.AreEqual(DisplayStyle.None, _control.EntryButton.resolvedStyle.display, "the chip steps aside while it is open");
        }

        [UnityTest]
        public IEnumerator Drag_MovesTheYears_TheValueFollows_TapSweeps_AsPaintedGoesHome()
        {
            yield return TapOn(_control.EntryButton);
            var panel = _control.Ruler.panel;
            var home = RulerAt((float)TimeControlRule.ShareOf(_control.Ticks, Years));
            yield return CardTestInput.DragFrom(panel, home, RulerAt(1f) - home + new Vector2(20f, 0f));
            Assert.AreEqual(Axis.Index("today"), Years, 1e-6, "a drag past the end lands on the last stop");
            Assert.AreEqual("Today", _control.ValueLabel.text);

            yield return CardTestInput.Tap(panel, RulerAt(4f / 6f));
            Assert.AreNotEqual(Axis.Index("quake"), Years, "a tap sweeps: the wall is not there at once");
            yield return Settle();
            Assert.AreEqual(Axis.Index("quake"), Years, 1e-6, "the sweep ends on the tapped stop");
            Assert.AreEqual("1755 · The earthquake", _control.ValueLabel.text);
            Assert.IsTrue(_state.Away());

            yield return TapOn(_control.HomeButton);
            yield return Settle();
            Assert.AreEqual(Axis.Home, Years, 1e-6, "As painted glides home");
            Assert.IsTrue(_control.HomeButton.ClassListContains("ts-time__chip--quiet"), "As painted is quiet at home");
        }

        [UnityTest]
        public IEnumerator CardChip_SaysTheYear_WhileAway_ItsXTakesTheWallHome()
        {
            _state.SetTime(_state.Rule.YearsId, Axis.Index("quake"), TimeMover.Visitor);
            SelectionEventBus.Select("painting");
            yield return CardTestInput.Settle();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            var chip = Card.Sheet.Root.Q<Button>(CardTimeChip.ChipName);
            Assert.IsNotNull(chip, "the chip sits in the card");
            Assert.AreEqual(DisplayStyle.Flex, chip.resolvedStyle.display, "shown while the wall is away");
            StringAssert.StartsWith("In 1755", chip.text);
            Assert.AreEqual(1, chip.parent.IndexOf(chip), "under the hero");

            _state.SetTime(_state.Rule.YearsId, Axis.Index("rebuild"), TimeMover.Visitor);
            yield return null;
            StringAssert.StartsWith("In 1758", chip.text, "it follows the clock");

            Card.Sheet.Stack.Scroll.ScrollTo(chip);
            yield return CardTestInput.Settle(0.3f);
            yield return CardTestInput.Tap(chip.panel, chip.worldBound.center);
            Assert.AreEqual(Axis.Home, Years, 1e-6, "the x takes the wall home");
            Assert.AreEqual(DisplayStyle.None, chip.resolvedStyle.display, "and the chip goes");
        }

        [UnityTest]
        public IEnumerator Done_ClosesTheControl_AndTheWallGoesHome()
        {
            yield return TapOn(_control.EntryButton);
            _state.SetTime(_state.Rule.YearsId, Axis.Index("y1147"), TimeMover.Visitor);
            yield return TapOn(_control.DoneButton);
            Assert.IsFalse(_control.IsOpen);
            yield return Settle();
            Assert.AreEqual(Axis.Home, Years, 1e-6);
            Assert.AreEqual(DisplayStyle.Flex, _control.EntryButton.resolvedStyle.display, "the chip is back");
        }

        // The Years axis's stop indices by id, and its home
        private readonly struct TimeAxisDefinitionView
        {
            private readonly TimeState _s;
            public TimeAxisDefinitionView(TimeState s) { _s = s; }
            public int Index(string id) => TimeRule.StopIndex(_s.Rule.YearsAxis, id);
            public int Home => TimeRule.Home(_s.Rule.YearsAxis);
        }
    }
}
