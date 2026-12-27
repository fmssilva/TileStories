// The dock sheet: free rests, flicks, its head and the sheet page.
// The dock's parts on TsSheet, the Sheet page form, the list row's end disc (U-MD3b): release, flick, floor, handle, the head (its Top bar
// In panel, U-KIT-DOCKHEAD; None holds no line), a flat panel and the rise to head + panel + a row, the progress edge, the sheet page's one seat, the room to the nav bar.
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TsSheetDockTests
    {
        private const float Available = 800f;
        private float _now;

        private TsSheet Dock(float cm)
        {
            var dock = new TsSheet(true) { BlockCm = _ => cm };
            dock.Motion.Available = () => Available;
            dock.Motion.SetStops(SheetStopRule.Compute(Available, dock.Motion.Floor, 0.5f, 48f));
            dock.Motion.SetStop(SheetStopRule.Stop.Peek);
            dock.Motion.ApplyHeight(DockHeightRule.ToPt(cm));
            _now = 0f;
            dock.Motion.Drag.Clock = () => _now;
            return dock;
        }

        private void Drag(TsSheet dock, float dy, int steps, float seconds)
        {
            dock.Motion.Drag.Begin(500f);
            for (int i = 1; i <= steps; i++)
            {
                _now += seconds;
                dock.Motion.Drag.To(500f + dy * i / steps);
            }
            dock.Motion.Drag.End();
        }

        [Test]
        public void ASlowRelease_RestsWhereItIs_AndTheBlockKeepsThatHeight()
        {
            var dock = Dock(4f);
            float from = dock.Motion.TargetHeight;
            Drag(dock, -40f, 10, 0.1f);
            Assert.AreEqual(from + 40f, dock.Motion.TargetHeight, 0.01f, "free height: it rests where the finger left it (SnapFree)");
            Assert.AreEqual(SheetStopRule.Stop.Peek, dock.Motion.Stop);
            Assert.AreEqual((from + 40f) / DockHeightRule.PtPerCm, dock.HeightCm(""), 0.01f, "remembered for the visit");
        }

        [Test]
        public void AFlick_SnapsToAStop()
        {
            var dock = Dock(4f);
            Drag(dock, -40f, 2, 0.01f);
            Assert.AreEqual(SheetStopRule.Stop.Half, dock.Motion.Stop, "a flick up snaps");
            Assert.AreEqual(dock.Motion.Stops.Half, dock.Motion.TargetHeight, 0.01f);
        }

        [Test]
        public void PulledUnderItsFloor_ClosesOnlyWithAListener()
        {
            var dock = Dock(3f);
            Drag(dock, dock.Motion.Floor * 0.6f, 10, 0.1f);
            Assert.AreEqual(dock.Motion.Floor, dock.Motion.TargetHeight, 0.01f, "no listener: it springs back to Peek 3 cm");
            int closes = 0;
            dock.CloseRequested += () => closes++;
            Drag(dock, dock.Motion.Floor * 0.6f, 10, 0.1f);
            Assert.AreEqual(1, closes, "pulled away: the host is asked to close");
        }

        [Test]
        public void TheHandleTap_TogglesTheBlocksHeightAndHalf()
        {
            var dock = Dock(4f);
            dock.Motion.Drag.Begin(500f);
            _now += 0.1f;
            dock.Motion.Drag.End();
            Assert.AreEqual(dock.Motion.Stops.Half, dock.Motion.TargetHeight, 0.01f, "block height -> half");
            dock.Motion.Drag.Begin(500f);
            _now += 0.1f;
            dock.Motion.Drag.End();
            Assert.AreEqual(DockHeightRule.ToPt(4f), dock.Motion.TargetHeight, 0.01f, "half -> the block's height");
        }

        [Test]
        public void HeightEvents_FollowARest()
        {
            var dock = Dock(4f);
            float heard = -1f;
            dock.HeightChanged += h => heard = h;
            Drag(dock, -20f, 10, 0.1f);
            Assert.AreEqual(dock.Motion.TargetHeight, heard, 0.01f);
        }

        [Test]
        public void TheHead_IsTheTopBarInPanel_NoTitle_OneLineHeld_NoneHidesIt()
        {
            var dock = new TsSheet(true);
            Assert.AreEqual(TsTopBar.InPanel, dock.Top.Form, "the dock's head is the kit's Top bar, In panel");
            Assert.AreEqual("", dock.Top.TitleText, "no title: the title lives in the card's head");
            Assert.IsTrue(dock.Surface.ClassListContains(TsSheet.NoRowClass), "None by default: the content 16 pt from the top");
            Assert.AreEqual(DisplayStyle.None, dock.Top.style.display.value, "no line: no head");
            var filters = new VisualElement { name = "filters" };
            var controls = new VisualElement { name = "controls" };
            dock.Seat(null, filters);
            dock.SetLine(DockHead.PageControls, controls);
            Assert.IsFalse(dock.Surface.ClassListContains(TsSheet.NoRowClass));
            Assert.AreSame(filters, dock.HeadLine, "the filters' line held");
            Assert.AreSame(dock.Top, filters.parent, "in the Top bar, not a row of the sheet's own");
            dock.Head = DockHead.PageControls;
            Assert.AreSame(controls, dock.HeadLine, "one line at a time: the page's controls");
            Assert.IsNull(filters.parent, "the other line leaves");
            dock.Head = DockHead.None;
            Assert.IsNull(dock.HeadLine);
            Assert.IsTrue(dock.Surface.ClassListContains(TsSheet.NoRowClass));
        }

        [Test]
        public void DockHeadNone_TakesThePagesLineOutOfItsBody_TooNotOnlyTheOtherLine()
        {
            var dock = new TsSheet(true);
            var page = new VisualElement { name = "page" };
            var line = new VisualElement { name = "line" };
            dock.Seat(page, line);
            page.Add(line);
            dock.Head = DockHead.None;
            Assert.IsNull(dock.HeadLine, "None holds no line");
            Assert.IsNull(line.parent, "and the page's line is not left in its body");
            dock.Head = DockHead.FilterRow;
            Assert.AreSame(dock.Top, line.parent, "back to the filters: the line held again");
        }

        [Test]
        public void APanel_IsHeldUnderLineA_FlatOnTheDock_AndLeavesItsPicksWhenItGoes()
        {
            var dock = Dock(4f);
            dock.Seat(null, new VisualElement());
            var panel = new TsFilterPanel("") { Titled = false };
            dock.Panel(panel);
            Assert.AreSame(panel, dock.OpenPanel);
            Assert.AreSame(dock.Top.FiltersBox, panel.parent, "held in the head under line A");
            Assert.IsTrue(panel.Flat, "flat on the dock's surface: no box of its own");
            dock.Panel(null);
            Assert.IsNull(dock.OpenPanel);
            Assert.IsNull(panel.parent);
            Assert.IsFalse(panel.Flat, "off the dock it wears its picks again");
        }

        [Test]
        public void TheRise_OnlyUp_ToHeadPanelAndARow_CappedAtFull()
        {
            Assert.AreEqual(500f, TsSheet.RiseTo(200f, 500f, 760f), "up to head, panel and the page's room");
            Assert.AreEqual(760f, TsSheet.RiseTo(200f, 900f, 760f), "capped at Full");
            Assert.AreEqual(600f, TsSheet.RiseTo(600f, 500f, 760f), "already tall enough: it stays");
        }

        [Test]
        public void APanel_ADragMeanwhile_IsKept()
        {
            var low = Dock(4f);
            low.Seat(null, new VisualElement());
            low.Panel(new VisualElement());
            Drag(low, 40f, 10, 0.1f);
            float dragged = low.Motion.TargetHeight;
            low.Panel(null);
            Assert.AreEqual(dragged, low.Motion.TargetHeight, 0.5f, "the visitor's drag meanwhile wins: no return");
        }

        [Test]
        public void TheProgressEdge_ShowsTheShare_BelowZeroHidesIt()
        {
            var dock = new TsSheet(true);
            Assert.AreEqual(-1f, dock.Progress, "hidden until the page plays");
            dock.Progress = 0.25f;
            var edge = dock.Surface.Q(className: TsSheet.EdgeClass);
            Assert.AreEqual(DisplayStyle.Flex, edge.style.display.value);
            Assert.AreEqual(25f, edge.style.width.value.value, 0.01f);
            dock.Progress = -1f;
            Assert.AreEqual(DisplayStyle.None, edge.style.display.value);
        }

        [Test]
        public void TheClassicSheet_HasNoDockParts()
        {
            var sheet = new TsSheet("Ribeira Palace", "");
            Assert.IsFalse(sheet.IsDock);
            Assert.IsNull(sheet.HeadLine);
            Assert.IsNull(sheet.Motion);
            Assert.IsTrue(sheet.Surface.ClassListContains("ts-sheet--half"));
        }

        [Test]
        public void TheSheetPage_RowFlushOnTheScreen_InTheDockInTheWorld()
        {
            var layer = new VisualElement();
            var view = new PageView(layer, "p", "c", true);
            Assert.AreEqual(view.Root, view.HeadRow.parent, "on the screen the row stands in the page, under the head");
            Assert.AreEqual(view.Root.IndexOf(view.SheetHead) + 1, view.Root.IndexOf(view.HeadRow), "flush under the head");
            Assert.AreEqual(TsPanelBar.Opaque, view.SheetHead.Surface);
            Assert.AreEqual("map", view.Bar.Where.Icon, "V12d (AT-255, Q-V12-1): the head offers the wall with the plain map disc");
            view.SetPlace(PagePlace.World);
            Assert.AreSame(view.HeadRow, view.Dock.HeadLine, "in the world the row is the dock's held line");
            Assert.AreSame(view.Dock, view.Page.parent, "the page seated in the dock (TsSheet.Seat, the one path)");
            view.SetPlace(PagePlace.Screen);
            Assert.AreEqual(view.Root, view.HeadRow.parent, "back on the screen, flush under the head");
            Assert.IsNull(view.Dock.HeadLine);
            view.SetPlace(PagePlace.World);
            Assert.AreEqual(view.Root, view.Dock.parent);
            Assert.AreEqual(TsIcons.ToScreen, view.Bar.Where.Icon);
        }

        [Test]
        public void TheDisc_WithNoWorld_AsksTheHostToShowItOnTheWall()
        {
            var view = new PageView(new VisualElement(), "p", "c", true);
            int asked = 0;
            view.ShowOnWallAsked += () => asked++;
            view.TogglePlace();
            Assert.AreEqual(1, asked, "no world host (U-MD10): the card's show on wall");
            Assert.AreEqual(PagePlace.Screen, view.Place);
            view.MayGoOnWall = () => false;
            view.TogglePlace();
            Assert.AreEqual(1, asked, "a block that cannot go on the wall stays on the screen");
            view.MayGoOnWall = () => true;
            view.WorldAvailable = () => true;
            view.TogglePlace();
            Assert.AreEqual(PagePlace.World, view.Place);
        }

        [Test]
        public void HeadOff_IsAnOptionOnTheSurface_OverItsOwnHead()
        {
            var sheet = new TsSheet("Title", "Line", "half");
            var head = sheet.Surface.Q("head");
            Assert.IsNotNull(head);
            Assert.AreSame(sheet.Surface, head.parent, "the head sits on the surface");
            Assert.IsTrue(head.ClassListContains(TsSheet.Block + "__head"));
            Assert.IsFalse(sheet.HeadOff);
            sheet.HeadOff = true;
            Assert.IsTrue(sheet.Surface.ClassListContains(TsSheet.Block + "--head-off"));
            sheet.HeadOff = false;
            Assert.IsFalse(sheet.Surface.ClassListContains(TsSheet.Block + "--head-off"));
        }

        [Test]
        public void TheRoom_EndsAtTheNavBarsTop_InTheLayersUnits_NoBarIsTheFoot()
        {
            Assert.AreEqual(100f, DockHeightRule.Inset(0f, 800f, 800f, 700f), 1e-4f, "a bar's top 100 above the layer's foot: 100 less room");
            Assert.AreEqual(50f, DockHeightRule.Inset(100f, 900f, 400f, 800f), 1e-4f, "in the layer's own units (a scaled panel)");
            Assert.AreEqual(0f, DockHeightRule.Inset(0f, 800f, 800f, float.NaN), "no bar: the room is the screen's foot");
            Assert.AreEqual(0f, DockHeightRule.Inset(0f, 800f, 800f, 820f), "a bar below the layer takes nothing");
            Assert.AreEqual(0f, DockHeightRule.Inset(0f, 800f, 800f, 0f), "nor one at or above its top");
        }

        [Test]
        public void TheStopsAndTheSavedCm_AreClampedToTheRoom()
        {
            float room = 800f - DockHeightRule.Inset(0f, 800f, 800f, 700f);
            var stops = SheetStopRule.Compute(room, DockHeightRule.ToPt(DockHeightRule.FloorCm), 0.5f, 48f);
            Assert.AreEqual(room - 48f, stops.Full, 1e-4f, "Full under the room, not the screen's foot");
            Assert.AreEqual(room * 0.5f, stops.Half, 1e-4f);
            Assert.AreEqual(room * 0.5f / DockHeightRule.PtPerCm, DockHeightRule.Clamp(40f, room), 1e-4f, "a saved 40 cm rests at half the room");
            var dock = new TsSheet(true);
            Assert.AreEqual(0f, dock.Inset, "a dock not laid out has no bar in its layer");
        }

        [Test]
        public void AnEndDisc_StandsInTheRowsColumn_OtherEndsDoNot()
        {
            var row = new TsListRow("The earthquake") { Trailing = new TsIconButton("play", "glass", "m") };
            Assert.IsTrue(row.Trailing.ClassListContains(TsListRow.EndDiscClass));
            row.Trailing = new TsIcon("chev");
            Assert.IsFalse(row.Trailing.ClassListContains(TsListRow.EndDiscClass));
        }

        [Test]
        public void ARowsProgress_IsTheKitBar_Thin_ItsValueTheShare()
        {
            var row = new TsListRow("The procession") { Progress = 0.4f };
            var bar = row.Q<TsProgress>("progress");
            Assert.IsNotNull(bar, "the playing row's line is a kit TsProgress");
            Assert.IsTrue(bar.Thin && bar.ClassListContains(TsProgress.Block + "--thin"), "thin: on the segment height, no ease, no count");
            Assert.AreEqual("bar", bar.Shape);
            Assert.IsTrue(bar.ClassListContains("ts-row__progress"), "placed under the words by the row");
            Assert.AreEqual(0.4f, row.Progress, 1e-5f);
            row.Progress = 1.5f;
            Assert.AreEqual(1f, row.Progress, 1e-5f, "never past the end");
            Assert.AreSame(bar, row.Q<TsProgress>("progress"), "one bar, updated in place");
            row.Progress = -1f;
            Assert.IsNull(row.Q<TsProgress>("progress"));
            Assert.AreEqual(-1f, row.Progress);
        }
    }
}
