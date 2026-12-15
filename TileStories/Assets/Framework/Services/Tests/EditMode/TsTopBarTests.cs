using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Top bar's slots and forms: lead, trail, subtitle, Compact and Large.
    // U-CL K2a: a client's lead in the close's place, at most 3 trail parts (AT-140), a subtitle in place of the path, the two title forms.
    [Category("Services")]
    public class TsTopBarTests
    {
        private static TsTopBar Bar() => new(() => { }, () => { }, () => { }, () => { });

        [Test]
        public void Lead_TakesTheClosesPlace_NullGivesTheCloseBack()
        {
            var bar = Bar();
            var pill = new VisualElement { name = "pill" };
            bar.Lead(pill);
            Assert.AreEqual(bar.Bar.IndexOf(bar.Close) + 1, bar.Bar.IndexOf(pill), "the part stands where the close stood");
            Assert.AreEqual(DisplayStyle.None, bar.Close.style.display.value, "the close leaves for it");
            Assert.Less(bar.Bar.IndexOf(pill), bar.Bar.IndexOf(bar.Head), "lead before the title");
            bar.Lead(null);
            Assert.IsNull(pill.parent, "the part leaves");
            Assert.AreEqual(DisplayStyle.Flex, bar.Close.style.display.value, "the close is back");
        }

        [Test]
        public void Lead_OnABarWithNoClose_LeavesTheCloseOut()
        {
            var bar = new TsTopBar(null, null, null);
            bar.Lead(new VisualElement());
            bar.Lead(null);
            Assert.AreEqual(DisplayStyle.None, bar.Close.style.display.value);
        }

        [Test]
        public void Trail_HoldsAtMostThree_BeforeTheDiscAndTheChevron()
        {
            var bar = Bar();
            for (int i = 0; i < 3; i++)
                Assert.IsTrue(bar.AddTrail(TsTopBar.Slot("sliders")), "trail part " + (i + 1));
            var fourth = TsTopBar.Slot("sliders");
            Assert.IsFalse(bar.AddTrail(fourth), "AT-140: 0-3 on the right; a fourth is refused");
            Assert.IsNull(fourth.parent);
            foreach (var part in bar.TrailParts)
            {
                Assert.Greater(bar.Bar.IndexOf(part), bar.Bar.IndexOf(bar.Head), "after the title");
                Assert.Less(bar.Bar.IndexOf(part), bar.Bar.IndexOf(bar.Where), "before the other place's disc");
            }
        }

        [Test]
        public void Subtitle_TakesThePathsLine_EmptyBringsThePathBack()
        {
            var bar = Bar();
            bar.Subtitle = "Photo · 1662";
            Assert.IsNull(bar.Path.parent, "the path leaves");
            var line = bar.Head.Q<TsText>("ts-topbar-subtitle");
            Assert.IsNotNull(line, "the subtitle in the head");
            Assert.AreEqual("caption", line.Role);
            Assert.Greater(bar.Head.IndexOf(line), bar.Head.IndexOf(bar.Title), "under the title");
            bar.Subtitle = "";
            Assert.AreEqual(bar.Head, bar.Path.parent, "the path is back");
            Assert.IsNull(line.parent);
        }

        [Test]
        public void Forms_PlaceTheTitle_InTheRowCentredOrUnderIt()
        {
            var bar = Bar();
            bar.SetTitle("Ribeira Palace");
            var large = bar.Q<TsText>("ts-topbar-large");
            Assert.AreEqual(TsTopBar.Row, bar.Form);
            Assert.AreEqual(DisplayStyle.Flex, bar.Title.style.display.value, "row: the title in the row");
            Assert.AreEqual(DisplayStyle.None, large.style.display.value);

            bar.Form = TsTopBar.Large;
            Assert.IsTrue(bar.ClassListContains("ts-topbar--large"));
            Assert.AreEqual(DisplayStyle.None, bar.Title.style.display.value, "large: none in the row");
            Assert.AreEqual(DisplayStyle.Flex, large.style.display.value, "large: under it");
            Assert.AreEqual("Ribeira Palace", large.Words);
            Assert.Greater(bar.IndexOf(large), bar.IndexOf(bar.Bar), "under the row");
            Assert.AreEqual("display", large.Role);

            bar.Form = TsTopBar.Compact;
            Assert.AreEqual(DisplayStyle.Flex, bar.Title.style.display.value, "compact: in the row");
            Assert.IsFalse(bar.Title.ClassListContains("ts-el--display"), "compact: the body face");
            Assert.AreEqual(DisplayStyle.None, large.style.display.value);
        }

        [Test]
        public void OverAPicture_CompactAndLargeShowNoTitle_TheRowFormFloatsAsTheCapsule()
        {
            var bar = Bar();
            bar.SetTitle("The royal procession");
            bar.OverMedia = true;
            Assert.IsTrue(bar.ClassListContains(TsTopBar.CapsuleClass), "row: the capsule (AT-111)");
            foreach (string form in new[] { TsTopBar.Compact, TsTopBar.Large })
            {
                bar.Form = form;
                Assert.IsFalse(bar.ClassListContains(TsTopBar.CapsuleClass), form + ": no capsule");
                Assert.AreEqual(DisplayStyle.None, bar.Title.style.display.value, form + ": no title in the row");
                Assert.AreEqual(DisplayStyle.None, bar.Q("ts-topbar-large").style.display.value, form + ": no title under it");
                Assert.IsTrue(bar.Close.OverMedia, form + ": the dark discs");
            }
        }

        [Test]
        public void ThePanelBar_TakesItsInsetRound_ATitledTopBar_Only()
        {
            var row = new TsPanelBar(Bar(), TsPanelBar.Gradient, TsPanelBar.Top);
            Assert.IsFalse(row.ClassListContains("ts-panelbar--titled"));
            var large = new TsPanelBar(new TsTopBar(null, null, null) { Form = TsTopBar.Large }, TsPanelBar.Gradient, TsPanelBar.Top);
            Assert.IsTrue(large.ClassListContains("ts-panelbar--titled"));
        }
    }
}
