using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GalleryCollapseRule (MD-130, 323, 450): open · collapsed · over; scrolling down by more than 1 pt collapses; the top opens; a tap on
    // the collapsed Field opens it over the page; the veil or a scroll closes it; collapse off = always open.
    [Category("Media")]
    public class GalleryCollapseRuleTests
    {
        private static GalleryBar Next(GalleryBar now, float y, float last, GalleryBarEvent e, bool on = true) => GalleryCollapseRule.Next(now, on, y, last, e);

        [Test]
        public void ScrollingDownByMoreThanOnePoint_Collapses_ASmallerStepDoesNot()
        {
            Assert.AreEqual(GalleryBar.Collapsed, Next(GalleryBar.Open, 40, 10, GalleryBarEvent.Scroll));
            Assert.AreEqual(GalleryBar.Open, Next(GalleryBar.Open, 11, 10, GalleryBarEvent.Scroll), "1 pt is FadeEdgeRule's slack");
            Assert.AreEqual(GalleryBar.Collapsed, Next(GalleryBar.Collapsed, 5, 40, GalleryBarEvent.Scroll), "scrolling back up a little stays collapsed");
        }

        [Test]
        public void TheTop_OpensAnyState()
        {
            Assert.AreEqual(GalleryBar.Open, Next(GalleryBar.Collapsed, 0, 40, GalleryBarEvent.Scroll));
            Assert.AreEqual(GalleryBar.Open, Next(GalleryBar.Over, 0, 40, GalleryBarEvent.Scroll));
        }

        [Test]
        public void FieldTap_OpensOver_VeilOrScroll_Closes()
        {
            Assert.AreEqual(GalleryBar.Over, Next(GalleryBar.Collapsed, 40, 40, GalleryBarEvent.FieldTap));
            Assert.AreEqual(GalleryBar.Collapsed, Next(GalleryBar.Over, 40, 40, GalleryBarEvent.VeilTap));
            Assert.AreEqual(GalleryBar.Collapsed, Next(GalleryBar.Over, 60, 40, GalleryBarEvent.Scroll));
            Assert.AreEqual(GalleryBar.Open, Next(GalleryBar.Open, 40, 40, GalleryBarEvent.VeilTap), "a veil that is not there changes nothing");
            Assert.AreEqual(GalleryBar.Over, Next(GalleryBar.Over, 40, 40, GalleryBarEvent.FieldTap), "already over");
        }

        [Test]
        public void CollapseOff_IsAlwaysOpen()
        {
            foreach (var e in new[] { GalleryBarEvent.Scroll, GalleryBarEvent.FieldTap, GalleryBarEvent.VeilTap })
                Assert.AreEqual(GalleryBar.Open, Next(GalleryBar.Collapsed, 80, 10, e, on: false));
        }
    }
}
