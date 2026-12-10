// GuideThread (DC-85, DC-86): each place's conversation in order, its own per place, empty words dropped, the oldest leave past Most.
using System.Linq;
using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class GuideThreadTests
    {
        [Test]
        public void TheLines_KeepTheirOrderAndKind()
        {
            var t = new GuideThread("painting");
            t.Asked("What is the tower on the left?");
            t.Said("That is the King's Tower.");
            t.Showed("Gallery", null);
            CollectionAssert.AreEqual(new[] { GuideThread.Kind.Visitor, GuideThread.Kind.Guide, GuideThread.Kind.Showed }, t.Lines.Select(l => l.Kind));
            Assert.AreEqual("Gallery", t.Lines[2].Words);
            Assert.AreEqual(3, t.Version, "each line moves the version (the view redraws)");
        }

        [Test]
        public void EmptyWords_AddNothing()
        {
            var t = new GuideThread("painting");
            t.Asked("   ");
            t.Said(null);
            Assert.AreEqual(0, t.Lines.Count);
            Assert.AreEqual(0, t.Version);
        }

        [Test]
        public void PastMost_TheOldestLeaveFirst()
        {
            var t = new GuideThread("painting");
            for (int i = 0; i < GuideThread.Most + 5; i++) t.Asked("q" + i);
            Assert.AreEqual(GuideThread.Most, t.Lines.Count);
            Assert.AreEqual("q5", t.Lines[0].Words);
            Assert.AreEqual("q" + (GuideThread.Most + 4), t.Lines.Last().Words);
        }

        [Test]
        public void EachPlace_HasItsOwn_AndTheSessionClearsThem()
        {
            var threads = new GuideThreads();
            threads.For("painting").Asked("Who painted it?");
            Assert.AreSame(threads.For("painting"), threads.For("painting"));
            Assert.AreEqual(0, threads.For("lamp").Lines.Count, "another place starts empty");
            Assert.IsTrue(threads.Has("painting"));
            Assert.IsFalse(threads.Has("lamp"));
            threads.Clear();
            Assert.IsFalse(threads.Has("painting"));
        }
    }
}
