using NUnit.Framework;
using TileStories.Media;
using static TileStories.Media.SeeThroughRule;

namespace TileStories.Editor.Tests
{
    // SeeThroughRule (MD-233, 529): a tap opens the slider at 50 %; ✓, a tap on the piece or 4 s idle = the button again, Selected;
    // a tap again once on = 100 %; a drag is clamped 0-1.
    [Category("Media")]
    public class SeeThroughRuleTests
    {
        [Test]
        public void TheSlider_At50_BackToTheButtonSelected_AgainIs100()
        {
            var s = new State(Mode.Button, 0f, false);
            s = Step(s, Event.Tap);
            Assert.AreEqual((Mode.Slider, 0.5f, false), (s.Mode, s.Value, s.Selected), "first time: 50 %");
            s = Step(s, Event.Drag, 0.6f);
            Assert.AreEqual(0.6f, s.Value, 1e-5f);
            Assert.AreEqual(Mode.Slider, Step(s, Event.Idle, 3.9f).Mode, "under 4 s: still the slider");
            var idle = Step(s, Event.Idle, 4f);
            Assert.AreEqual((Mode.Button, 0.6f, true), (idle.Mode, idle.Value, idle.Selected), "4 s without a touch: the button, Selected");
            Assert.AreEqual((Mode.Button, true), (Step(s, Event.Check).Mode, Step(s, Event.Check).Selected), "✓");
            Assert.AreEqual((Mode.Button, true), (Step(s, Event.PieceTap).Mode, Step(s, Event.PieceTap).Selected), "a tap on the piece");
            var again = Step(idle, Event.Tap);
            Assert.AreEqual((Mode.Slider, 1f), (again.Mode, again.Value), "again = 100 %");
        }

        [Test]
        public void ADrag_IsClamped_AndTheButtonIgnoresAllButATap()
        {
            var s = Step(new State(Mode.Button, 0f, false), Event.Tap);
            Assert.AreEqual(1f, Step(s, Event.Drag, 7f).Value);
            Assert.AreEqual(0f, Step(s, Event.Drag, -1f).Value);
            var button = new State(Mode.Button, 0.3f, true);
            foreach (var e in new[] { Event.Check, Event.PieceTap, Event.Idle, Event.Drag })
                Assert.AreEqual((Mode.Button, 0.3f), (Step(button, e, 9f).Mode, Step(button, e, 9f).Value), e.ToString());
        }
    }
}
