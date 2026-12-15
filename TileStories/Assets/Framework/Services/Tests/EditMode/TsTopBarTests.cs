using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Top bar's slots and forms: lead, trail, subtitle, its five forms and Low.
    // U-CL K2a: a client's lead in the close's place, at most 3 trail parts (AT-140), a subtitle in place of the path, the two title forms.
    // U-CL K2b: in a panel (the sheet's and the panel's head: heading over its line, ✕ or ⌄ at the end), Low and Pinned.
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

        [Test]
        public void InAPanel_TheHeadingOverItsLine_TheCloseAtTheEnd_RowGivesThemBack()
        {
            var bar = Bar();
            bar.SetTitle("Ribeira Palace");
            bar.Form = TsTopBar.InPanel;
            var heading = bar.Head.Q<TsText>("ts-topbar-heading");
            Assert.IsNotNull(heading, "the heading in the head");
            Assert.AreEqual("heading", heading.Role);
            Assert.AreEqual(0, bar.Head.IndexOf(heading), "first in the head");
            Assert.AreEqual("Ribeira Palace", bar.TitleText);
            Assert.AreEqual(DisplayStyle.None, bar.Title.style.display.value, "the row's title gives way");
            var line = bar.Head.Q<TsText>("ts-topbar-subtitle");
            Assert.IsNotNull(line, "its line, even empty (the sheet's line)");
            Assert.IsNull(bar.Path.parent, "no path in a panel");
            Assert.AreEqual(bar.Bar.childCount - 1, bar.Bar.IndexOf(bar.Close), "✕ at the end");
            Assert.AreEqual(DisplayStyle.Flex, bar.Close.style.display.value);
            Assert.IsFalse(bar.Close.ClassListContains(TsPanelBar.SlotClass), "the panel's plain glass disc");
            Assert.AreEqual(DisplayStyle.None, bar.Back.style.display.value, "no ‹ in a panel: its end is ✕ or ⌄");
            Assert.AreEqual(DisplayStyle.None, bar.Down.style.display.value);

            bar.Form = TsTopBar.Row;
            Assert.IsNull(heading.parent, "row: the heading leaves");
            Assert.AreEqual(0, bar.Bar.IndexOf(bar.Close), "row: ✕ leads again");
            Assert.IsTrue(bar.Close.ClassListContains(TsPanelBar.SlotClass), "row: the bar's slot");
            Assert.AreEqual(bar.Head, bar.Path.parent, "row: the path is back");
        }

        [Test]
        public void InAPanel_TheLeadBeforeTheHeading_MinimiseAndCloseSetLater()
        {
            var bar = new TsTopBar(null, null, null) { Form = TsTopBar.InPanel };
            Assert.AreEqual(DisplayStyle.None, bar.Close.style.display.value, "no ✕ until its action");
            Assert.AreEqual(DisplayStyle.None, bar.Minimise.style.display.value, "no ⌄ until its action");
            var avatar = new VisualElement { name = "avatar" };
            bar.Lead(avatar);
            Assert.Less(bar.Bar.IndexOf(avatar), bar.Bar.IndexOf(bar.Head), "the avatar before the heading");
            bar.SetClose(() => { });
            bar.SetMinimise(() => { });
            Assert.AreEqual(DisplayStyle.Flex, bar.Close.style.display.value, "✕ beside a lead in a panel");
            Assert.AreEqual(DisplayStyle.Flex, bar.Minimise.style.display.value);
            Assert.Greater(bar.Bar.IndexOf(bar.Minimise), bar.Bar.IndexOf(bar.Head), "⌄ at the end");
            bar.SetMinimise(null);
            Assert.AreEqual(DisplayStyle.None, bar.Minimise.style.display.value);
        }

        [Test]
        public void Low_HandsTheLeadAndTheEndToAnotherRowsSides_NullBringsThemBack()
        {
            var bar = new TsTopBar(() => { }, null, null) { Form = TsTopBar.InPanel };
            var avatar = new VisualElement { name = "avatar" };
            bar.Lead(avatar);
            var ask = new VisualElement { name = "ask" };
            var row = new VisualElement();
            row.Add(ask);
            bar.Low(row);
            Assert.IsTrue(bar.ClassListContains(TsTopBar.LowClass), "the bar gives way");
            Assert.AreEqual(row, avatar.parent);
            Assert.AreEqual(0, row.IndexOf(avatar), "the lead at the row's start");
            Assert.AreEqual(row.childCount - 1, row.IndexOf(bar.Close), "✕ at the row's end");
            Assert.Less(row.IndexOf(ask), row.IndexOf(bar.Close));
            bar.Low(null);
            Assert.IsFalse(bar.ClassListContains(TsTopBar.LowClass));
            Assert.AreEqual(1, row.childCount, "the row holds its own again");
            Assert.Less(bar.Bar.IndexOf(avatar), bar.Bar.IndexOf(bar.Head), "the lead back before the heading");
            Assert.AreEqual(bar.Bar.childCount - 1, bar.Bar.IndexOf(bar.Close), "✕ back at the end");
        }

        [Test]
        public void Pinned_OutUntilIn_HoldsAClientsRowInPlaceOfItsOwn()
        {
            var bar = new TsTopBar(null, null, null) { Form = TsTopBar.Pinned };
            Assert.IsTrue(bar.ClassListContains("ts-topbar--pinned"));
            Assert.IsFalse(bar.PinnedIn, "out above the scroll");
            bar.PinnedIn = true;
            Assert.IsTrue(bar.ClassListContains(TsTopBar.PinnedInClass));
            var line = new VisualElement { name = "line" };
            bar.Hold(line);
            Assert.AreEqual(bar, line.parent);
            Assert.AreEqual(bar.IndexOf(bar.Bar) + 1, bar.IndexOf(line));
            Assert.AreEqual(DisplayStyle.None, bar.Bar.style.display.value, "the bar's own row gives way");
            bar.Hold(null);
            Assert.IsNull(line.parent);
            Assert.AreEqual(DisplayStyle.Flex, bar.Bar.style.display.value);
        }

        [Test]
        public void TheSheetsHead_IsTheTopBarInAPanel_HeadOffHidesIt()
        {
            var sheet = new TsSheet("Ribeira Palace", "Royal · lost in 1755");
            var head = sheet.Surface.Q("head") as TsTopBar;
            Assert.IsNotNull(head, "the sheet's head is a TsTopBar");
            Assert.AreSame(sheet.Top, head);
            Assert.AreEqual(TsTopBar.InPanel, head.Form);
            Assert.AreEqual("Ribeira Palace", sheet.Title);
            Assert.AreEqual("Royal · lost in 1755", sheet.Line);
            Assert.AreEqual(DisplayStyle.Flex, head.Close.style.display.value, "✕ to Peek");
            Assert.IsEmpty(head.Query<Label>().Where(l => l is not TsText && l.style.display != DisplayStyle.None).ToList(), "its words in TsText roles only (KIT-6)");
            sheet.HeadOff = true;
            Assert.IsTrue(sheet.Surface.ClassListContains("ts-sheet--head-off"), "HeadOff stays the surface's option");
        }

        [Test]
        public void ThePanelsHead_IsTheTopBarInAPanel_MadeOnce()
        {
            var panel = new TsPanel("glass");
            Assert.IsFalse(panel.HasHead);
            var head = panel.Head;
            Assert.AreSame(head, panel.Head);
            Assert.AreEqual(TsTopBar.InPanel, head.Form);
            Assert.IsTrue(panel.ClassListContains("ts-panel--head"), "the content starts under it");
            Assert.AreEqual(panel, head.parent);
        }
    }
}
