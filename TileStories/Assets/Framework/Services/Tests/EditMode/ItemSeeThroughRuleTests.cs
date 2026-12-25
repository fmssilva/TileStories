// ItemSeeThroughRule: the key, the ruler, back to the key.
// MD-233, 529; U-WC2-6b: the ruler opens at the first value, then 100 %; ✓, a piece tap or 4 s idle close it, Selected.
using NUnit.Framework;
using TileStories.Services;
using static TileStories.Services.ItemSeeThroughRule;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ItemSeeThroughRuleTests
    {
        [Test]
        public void TheRuler_AtTheFirstValue_BackToTheKeySelected_AgainIs100()
        {
            var s = Step(Off, Event.Tap, first: 0.4f);
            Assert.AreEqual((Mode.Slider, 0.4f, false), (s.Mode, s.Value, s.Selected), "first time: the token's value");
            Assert.IsTrue(s.On);
            s = Step(s, Event.Drag, 0.6f);
            Assert.AreEqual(0.6f, s.Value, 1e-5f);
            Assert.AreEqual(Mode.Slider, Step(s, Event.Idle, 3.9f).Mode, "under 4 s: still the ruler");
            var idle = Step(s, Event.Idle, 4f);
            Assert.AreEqual((Mode.Button, 0.6f, true), (idle.Mode, idle.Value, idle.Selected), "4 s without a touch: the key, Selected");
            Assert.IsTrue(idle.On, "Selected stays on");
            Assert.AreEqual((Mode.Button, true), (Step(s, Event.Check).Mode, Step(s, Event.Check).Selected), "✓");
            Assert.AreEqual((Mode.Button, true), (Step(s, Event.PieceTap).Mode, Step(s, Event.PieceTap).Selected), "a tap on the piece");
            var again = Step(idle, Event.Tap, first: 0.4f);
            Assert.AreEqual((Mode.Slider, 1f), (again.Mode, again.Value), "again = 100 %");
        }

        [Test]
        public void ADrag_IsClamped_AndTheKeyIgnoresAllButATap()
        {
            var s = Step(Off, Event.Tap);
            Assert.AreEqual(1f, Step(s, Event.Drag, 7f).Value);
            Assert.AreEqual(0f, Step(s, Event.Drag, -1f).Value);
            Assert.IsFalse(Off.On);
            var key = new State(Mode.Button, 0.3f, true);
            foreach (var e in new[] { Event.Check, Event.PieceTap, Event.Idle, Event.Drag })
                Assert.AreEqual((Mode.Button, 0.3f), (Step(key, e, 9f).Mode, Step(key, e, 9f).Value), e.ToString());
        }
    }
}
