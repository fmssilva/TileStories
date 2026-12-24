using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Top bar's slots and forms: lead, trail, subtitle, its four forms.
    // U-CL K2a: a client's lead in the close's place, at most 3 trail parts (AT-140), a subtitle in place of the path, the two title forms.
    // U-CL K2b: in a panel and Pinned; U-KIT-TOPBAR: a filter row inside, the scroll page pinning into its host's head.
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
        }

        [Test]
        public void OverAPicture_LargeShowsNoTitle_TheRowStaysOnTheTopBand_NoCapsule()
        {
            var bar = Bar();
            bar.SetTitle("The royal procession");
            bar.OverMedia = true;
            Assert.IsFalse(bar.ClassListContains("ts-topbar--capsule"), "row: no capsule (KIT-U4A, AT-273)");
            Assert.AreEqual(DisplayStyle.Flex, bar.TopBand.style.display.value, "row: the full-width top band");
            Assert.IsTrue(bar.TopBand.ClassListContains(TsSurface.TopClass), "the band is level 1's top surface");
            Assert.IsNull(bar.Q("ts-topbar-line"), "no foot line (Q1)");
            foreach (string form in new[] { TsTopBar.Large })
            {
                bar.Form = form;
                Assert.AreEqual(DisplayStyle.None, bar.Title.style.display.value, form + ": no title in the row");
                Assert.AreEqual(DisplayStyle.None, bar.Q("ts-topbar-large").style.display.value, form + ": no title under it");
                Assert.IsFalse(bar.Close.OverMedia, form + ": the level-3 discs on the band");
            }
            bar.Form = TsTopBar.InPanel;
            Assert.AreEqual(DisplayStyle.None, bar.TopBand.style.display.value, "in a panel: no band");
        }

        [Test]
        public void Search_HoldsTheField_ABareFilter_AndAtMostTwoDiscs()
        {
            var bar = Bar();
            var field = new TsField("search", "Search or ask");
            var row = bar.Search(field, () => { }, "Filters", new VisualElement[] { TsTopBar.Slot("gear"), TsTopBar.Slot("scan"), TsTopBar.Slot("mic") });
            Assert.AreEqual(bar.IndexOf(bar.Bar) + 1, bar.IndexOf(row), "under the bar's row");
            Assert.AreEqual(3, row.childCount, "the field and 2 discs");
            Assert.AreEqual("plain", bar.FilterTool.Kind, "the filter is a bare icon (no disc)");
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
        public void InAPanel_TheLeadBeforeTheHeading_CloseSetLater()
        {
            var bar = new TsTopBar(null, null, null) { Form = TsTopBar.InPanel };
            Assert.AreEqual(DisplayStyle.None, bar.Close.style.display.value, "no ✕ until its action");
            var avatar = new VisualElement { name = "avatar" };
            bar.Lead(avatar);
            Assert.Less(bar.Bar.IndexOf(avatar), bar.Bar.IndexOf(bar.Head), "the avatar before the heading");
            bar.SetClose(() => { });
            Assert.AreEqual(DisplayStyle.Flex, bar.Close.style.display.value, "✕ beside a lead in a panel");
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
        public void Filters_HoldAClientsRow_UnderTheRow_AfterALightLine_OnItsOwnBand_NullTakesItOut()
        {
            var bar = Bar();
            var row = new VisualElement { name = "line" };
            bar.Filters(row);
            Assert.IsTrue(bar.FiltersShown);
            Assert.AreEqual(bar, bar.FiltersBox.parent, "inside the top bar: one top area");
            Assert.AreEqual(bar.FiltersBox, row.parent);
            Assert.IsTrue(row.ClassListContains(TsTopBar.FiltersRowClass));
            Assert.AreEqual(TsDivider.Light, bar.FiltersLine.Form, "the level-2 light line between them");
            Assert.IsTrue(bar.FiltersLine.Fine, "the seam wears the fine light line (A, U-KIT-TOPBAR)");
            Assert.Less(bar.FiltersBox.IndexOf(bar.FiltersLine), bar.FiltersBox.IndexOf(row), "the line over the row");
            Assert.AreEqual(0, bar.FiltersBox.IndexOf(bar.FiltersBand), "the band behind both");
            Assert.AreEqual(DisplayStyle.Flex, bar.Bar.style.display.value, "the bar's own row stays");
            var other = new VisualElement();
            bar.Filters(other);
            Assert.IsNull(row.parent, "one filter row at a time");
            bar.Filters(null);
            Assert.IsFalse(bar.FiltersShown);
            Assert.IsNull(other.parent);
            Assert.AreEqual(DisplayStyle.None, bar.FiltersBox.style.display.value);
        }

        [Test]
        public void TheFiltersBand_IsPaintedLikeTheBand_WhenItsSurfaceComesAfterTheRow()
        {
            var host = new VisualElement();
            var bar = Bar();
            host.Add(bar);
            bar.Filters(new VisualElement { name = "line" });
            Assert.IsFalse(bar.FiltersBandPainted, "no band yet: the filters wear the bar's own glass top");
            Assert.IsTrue(bar.FiltersBand.ClassListContains(TsSurface.TopClass));
            bar.Surface = TsPanelBar.Page;
            Assert.IsTrue(bar.FiltersBandPainted, "the surface set after Filters(row): the filters band follows the Band, painted");
            Assert.IsFalse(bar.FiltersBand.ClassListContains(TsSurface.TopClass), "and drops the glass top");
            var late = Bar();
            late.BandIn(host, TsPanelBar.Page);
            late.Filters(new VisualElement());
            Assert.IsTrue(late.FiltersBandPainted, "a band first, then the row: painted too");
        }

        [Test]
        public void TheScrollPage_PinsIntoItsHostsHead_ElseItsOwnPinnedBar()
        {
            var page = new TsScrollPage("p", "Media", 3);
            var row = new VisualElement { name = "line" };
            page.Pin(row);
            Assert.AreEqual(page.Pinned, row.parent, "no head: its own pinned bar holds it");
            Assert.AreEqual(DisplayStyle.Flex, page.Pinned.style.display.value);
            var head = Bar();
            page.Head = head;
            Assert.AreEqual(head.FiltersBox, row.parent, "a head: the row moves into it");
            Assert.AreEqual(DisplayStyle.None, page.Pinned.style.display.value, "the own pinned bar out");
            page.Pin(null);
            Assert.IsNull(row.parent);
            Assert.IsFalse(head.FiltersShown);
            page.Pin(row);
            page.Head = null;
            Assert.IsFalse(head.FiltersShown, "the head let go");
            Assert.AreEqual(page.Pinned, row.parent);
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
