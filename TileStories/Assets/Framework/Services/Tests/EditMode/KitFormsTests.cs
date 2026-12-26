using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The kit's control forms and parts, each built and checked in code.
    // The kit's control forms, one role list, the chevron's glyph, the divider, round pills, the command rows, the media grid, the period head. (U-CL K6) A part puts a form on a control and the owner sheet paints it (KIT-12, C1-4); one role list
    // (C1-1); the chevron's glyph (KIT-36); the divider; the pill's round ends (AT-169).
    [Category("Services")]
    public class KitFormsTests
    {
        [Test]
        public void TheSubRow_DressesItsKindsAndItsChevron_ByLayoutAndHead()
        {
            var row = new SubRowView();
            var kind = row.AddKind("Photos", "photo");
            Assert.IsTrue(kind.Face == "" && kind.Light, "row: the kinds are level-3 light discs (KIT-U4A, E2)");
            Assert.IsTrue(row.Chevron.Wearing(TsChevron.RowClose), "its ⌄ is the row's close");
            Assert.IsFalse(row.Chevron.Wearing(TsChevron.OnPaper), "off the roller: the light disc");
            row.Layout = "scroll";
            Assert.IsTrue(kind.Face == "" && kind.Light, "scroll: the same light discs (one look, KIT-U4A)");
            Assert.IsTrue(row.Chevron.Wearing(TsChevron.OnPaper), "on the roller");
            row.Layout = "row";
            Assert.AreEqual(new[] { TsChevron.RowClose }, TsChevron.Wears.Where(row.Chevron.Wearing).ToArray(), "back on the row: only the row's close");
            Assert.AreEqual(TsChevron.Secondary, row.Chevron.Form, "the Secondary chevron (AT-75)");
            row.Head = true;
            Assert.IsTrue(kind.Face == "" && kind.Light, "in a panel's head: the same light discs");
            Assert.AreEqual(0, kind.GetClasses().Count(c => c.StartsWith("ts-ibtn--face-")), "no own face");
        }

        [Test]
        public void TheSubRowLine_RunsStraightBetweenTheCorners_OrTurnsDownThemByTheSweep()
        {
            var rule = SubRowEdgeRule.Of(400f, 20f, 3f, 0f, 1f);
            Assert.AreEqual(21.5f, rule.X0, 0.001f, "rule: the round end starts where the corner ends");
            Assert.AreEqual(400f - 21.5f, rule.X1, 0.001f);
            Assert.AreEqual(1.5f, rule.Y, 0.001f, "on the top edge");
            Assert.IsEmpty(rule.Right, "rule: no turn");

            var arc = SubRowEdgeRule.Of(400f, 20f, 3f, 90f, 0f);
            Assert.AreEqual(SubRowEdgeRule.StepsPerQuarter, arc.Right.Count, "90: a whole quarter down each corner");
            Assert.AreEqual(-90f, arc.Right[0].From, 0.001f, "the right turn starts at the top");
            Assert.AreEqual(0f, arc.Right.Last().To, 0.001f, "and ends at the side's tip");
            Assert.AreEqual(-180f, arc.Left.Last().From, 0.001f, "the left turn mirrors it");
            Assert.IsTrue(arc.Right.All(t => Mathf.Approximately(t.Alpha, 1f)), "fade 0: whole ink");
            Assert.AreEqual(new Vector2(20f, 20f), arc.LeftCentre, "the turn follows the corner");

            var half = SubRowEdgeRule.Of(400f, 20f, 3f, 45f, 1f);
            Assert.AreEqual(SubRowEdgeRule.StepsPerQuarter / 2, half.Right.Count, "45: half a quarter");
            Assert.AreEqual(-45f, half.Right.Last().To, 0.001f);
            for (int i = 1; i < half.Right.Count; i++) Assert.Less(half.Right[i].Alpha, half.Right[i - 1].Alpha, "the ink fades along the turn");
            Assert.Less(half.Right.Last().Alpha, 0.1f, "fade 1: nearly clear at the end");

            Assert.IsFalse(SubRowEdgeRule.Of(0.5f, 20f, 3f, 90f, 1f).Drawn, "no width: no line");
            Assert.IsFalse(SubRowEdgeRule.Of(400f, 20f, 0f, 90f, 1f).Drawn, "no line width: no line");
            var square = SubRowEdgeRule.Of(400f, 0f, 3f, 90f, 1f);
            Assert.IsTrue(square.Drawn && square.Right.Count == 0, "square corners: one straight line, no turn");
        }

        [Test]
        public void TheHeadContext_IsThePanelBarsSlot()
        {
            var b = new TsIconButton("close", "glass", "s") { Context = TsIconButton.InHead };
            Assert.IsTrue(b.ClassListContains(TsPanelBar.SlotClass));
            Assert.AreEqual(TsIconButton.InHead, b.Context);
            b.Context = "field";
            Assert.IsFalse(b.ClassListContains(TsPanelBar.SlotClass), "one context at a time");
            Assert.AreEqual("field", b.Context);
        }

        [Test]
        public void ATone_IsTheOwnersClass_AndAnUnknownOneIsNone()
        {
            var b = new TsButton("Undo", "text", "s") { Tone = "system" };
            Assert.IsTrue(b.ClassListContains("ts-btn--tone-system"));
            b.Tone = "loud";
            Assert.AreEqual("", b.Tone);
            Assert.IsFalse(b.GetClasses().Any(c => c.StartsWith("ts-btn--tone-")));
        }

        [Test]
        public void TheRoles_AreOneList()
        {
            Assert.AreSame(ButtonStateRule.Roles, TsButton.Roles, "the button's roles are the rule's");
            CollectionAssert.AreEquivalent(ButtonStateRule.Roles, ButtonStateRule.RoleHueToken.Keys, "a hue per role, no other");
        }

        [Test]
        public void TheChevronsGlyph_IsTheChevronsIcon_WithNoDisc()
        {
            var g = TsChevron.Glyph(TsChevron.Right);
            Assert.AreEqual("chev", g.Key);
            Assert.IsTrue(g.ClassListContains(TsChevron.Block + "__glyph"));
            Assert.AreEqual(new TsChevron(TsChevron.Up).Button.Icon, TsChevron.Glyph(TsChevron.Up).Key, "the same glyph as the disc's");
        }

        [Test]
        public void TheDivider_HasOneFormAndOneWay()
        {
            var d = new TsDivider(TsDivider.Tiles, true);
            Assert.IsTrue(d.ClassListContains("ts-divider--tiles") && d.ClassListContains("ts-divider--down"));
            d.Form = TsDivider.Track;
            d.Down = false;
            Assert.IsFalse(d.ClassListContains("ts-divider--tiles") || d.ClassListContains("ts-divider--down"));
            Assert.IsTrue(d.ClassListContains("ts-divider--track") && d.ClassListContains("ts-divider--across"));
            Assert.AreEqual(PickingMode.Ignore, d.pickingMode, "a line takes no tap");
        }

        [Test]
        public void TheCommandRows_HoldTwoFloors_NoDivider_InOneFormAtATime()
        {
            var rows = new TsCommandRows();
            Assert.AreEqual(new[] { rows.ItemFloor, rows.AllFloor }, rows.Children().Where(c => c is not TsVolume).ToArray(), "row 1's floor, row 2's floor, no divider (AT-276)");
            var gap = rows.AddGap();
            var slot = rows.AddSlot(new TsIconButton("full", "glass", "m"));
            Assert.AreEqual(new VisualElement[] { gap, slot }, rows.All.Children().ToArray(), "every item's commands on row 2");
            Assert.IsTrue(slot.ClassListContains("ts-commands__slot") && gap.ClassListContains("ts-commands__gap"));
            Assert.IsTrue(rows.ClassListContains("ts-commands--floors"), "under the piece by default");
            foreach (string form in new[] { TsCommandRows.Floors, TsCommandRows.One, TsCommandRows.World })
            {
                rows.Form = form;
                Assert.AreEqual(new[] { "ts-commands--" + form }, rows.GetClasses().Where(c => TsCommandRows.Forms.Any(f => c == "ts-commands--" + f)).ToArray(), form);
            }
            rows.Form = TsCommandRows.Banded;
            Assert.AreEqual(TsCommandRows.Floors, rows.Form, "banded reads as the floors (KIT-U4A Q2)");
            rows.Form = "nope";
            Assert.AreEqual(TsCommandRows.Floors, rows.Form, "an unknown form: the floors");
            Assert.IsFalse(rows.Fill, "row 1 fits its content by default");
            rows.Fill = true;
            Assert.IsTrue(rows.ClassListContains(TsCommandRows.FillClass) && rows.Form == TsCommandRows.Floors, "Fill: row 1 spans the parent's width, the form kept");
        }

        [Test]
        public void TheCommandRows_WearTheirLevel4Picks()
        {
            Assert.IsTrue(ComponentPicks.IsPick(ComponentPicks.CommandsItem) && !ComponentPicks.IsPick("--ts-cmp-commands-body"), "the item tier is a level-4 pick; the body paints nothing (U-MD-B1 a1)");
            var rows = new TsCommandRows();
            Assert.AreEqual("", TsSurface.KindOf(rows.AllFloor), "row 2's discs sit on the body, no surface of their own");
            Assert.AreEqual("", TsSurface.KindOf(rows), "the body paints nothing: the commands sit on their panel.s glass (U-MD-B1 a1)");
        }

        [Test]
        public void TheMediaGrid_RowsColumnsAndHoles_TheNextTileSpaced_AndThePeriodHeadsKeyLitAsTheCta()
        {
            var grid = new TsMediaGrid { Dense = true };
            var row = grid.AddRow();
            var a = new TsMediaTile();
            var b = new TsMediaTile();
            grid.Place(row, a);
            var column = grid.AddColumn(row);
            grid.Place(column, b);
            var c = new TsMediaTile();
            grid.Place(column, c);
            grid.AddHole(row);
            Assert.AreEqual(3, row.childCount, "a tile, the column, a hole");
            Assert.AreEqual(2, column.childCount, "the column of two");
            Assert.IsTrue(row.ClassListContains(TsMediaGrid.RowClass) && column.ClassListContains(TsMediaGrid.ColumnClass) && row[2].ClassListContains(TsMediaGrid.HoleClass));
            Assert.IsFalse(a.ClassListContains(TsMediaGrid.NextClass), "a row's first tile: no gap before it");
            Assert.IsFalse(b.ClassListContains(TsMediaGrid.NextClass), "a column's first tile");
            Assert.IsTrue(c.ClassListContains(TsMediaGrid.NextClass), "the column's second: the gap above it");
            Assert.IsTrue(grid.ClassListContains(TsMediaGrid.Block + "--dense"));
            TsMediaGrid.Release(c);
            Assert.IsFalse(c.ClassListContains(TsMediaGrid.NextClass), "a released tile comes back clean");

            var head = new TsPeriodHead("1755", "The earthquake", "\u00b7 4");
            Assert.AreEqual(new VisualElement[] { head.Key, head.Name, head.Count, head.Rule }, head.Children().ToArray(), "the date key, the name, the count, the line to the end (M2)");
            Assert.IsInstanceOf<TsDivider>(head.Rule, "the line is the kit's one divider");
            Assert.AreEqual(PickingMode.Ignore, head.Rule.pickingMode);
            Assert.AreSame(head.Key, head.Date.parent);
            Assert.IsTrue(new VisualElement[] { head.Key, head.Date, head.Name, head.Count }.All(p => p.pickingMode == PickingMode.Ignore), "the head takes the tap");
            Assert.IsFalse(head.ClassListContains(TsPeriodHead.Block + "--cta"));
            head.Cta = true;
            Assert.IsTrue(head.ClassListContains(TsPeriodHead.Block + "--cta"), "lit: the CTA (AT-217)");
            Assert.IsNotNull(head.Key.Q<TsHalo>(), "the CTA's gold light round the date key");
        }

        [Test]
        public void TheEmptyState_BringsItsOwnPicture_ByArt_NoneByDefault()
        {
            var none = new TsEmptyState("t", "l");
            Assert.AreEqual("", none.Art);
            Assert.IsNull(none.Picture);
            Assert.AreEqual(0, none.Illustration.childCount, "no picture unless asked");
            var tiles = new TsEmptyState("t", "l", "azulejo");
            Assert.AreEqual("azulejo", tiles.Art);
            Assert.AreSame(tiles.Picture, tiles.Illustration.Q<TsIllustration>(), "the picture is the kit's illustration, inside the state (C4)");
            tiles.Art = "camera-off";
            Assert.AreEqual(1, tiles.Illustration.childCount, "a new Art replaces the picture");
            Assert.AreEqual("camera-off", tiles.Picture.Kind);
        }

        [Test]
        public void TheScrollPage_IsTheScrollerEyebrowVeilPinnedBarAndDots_InThatOrder()
        {
            var page = new TsScrollPage("p", "MEDIA", 6);
            Assert.AreEqual(new VisualElement[] { page.Scroll, page.Veil, page.Pinned, page.Dots }, page.Root.Children().ToArray(), "the layers over the scroller");
            Assert.AreSame(page.Scroll, page.Overline.parent, "the eyebrow scrolls with the content");
            Assert.IsTrue(page.Root.ClassListContains(TsScrollPage.Block));
            Assert.IsTrue(new VisualElement[] { page.Veil, page.Pinned, page.Dots }.All(p => p.style.display == DisplayStyle.None), "veil, pinned bar and dots start hidden");
            Assert.AreEqual(DisplayStyle.None, new TsScrollPage("q", "", 6).Overline.style.display.value, "no eyebrow words: no eyebrow");
        }

        [Test]
        public void TheScrollPage_HasItsDemoRow_AtRestWithDots_AndScrolledWithThePinnedBar()
        {
            var demo = TileStories.DevTools.ComponentGalleryPages.Build(TileStories.DevTools.ComponentGalleryHarness.Page.PageBars, null);
            var pages = demo.Query(className: TsScrollPage.Block).ToList();
            Assert.AreEqual(3, pages.Count, "the Page bars demo shows the scroll page three times (at rest, scrolled, in the world: U-MD11)");
            var pinned = pages.Select(p => p.Q<TsTopBar>("pinned")).ToList();
            Assert.AreEqual(DisplayStyle.None, pinned[0].style.display.value, "at rest: no pinned bar");
            Assert.AreEqual(DisplayStyle.Flex, pinned[1].style.display.value, "scrolled: the pinned bar");
            Assert.AreEqual(DisplayStyle.Flex, pages[0].Q<TsDots>("dots").style.display.value, "at rest: a pinch's dots");
            Assert.IsTrue(pages.All(p => p.Q<TsScroll>("scroll").contentContainer.childCount > 1), "the eyebrow over the content");
        }

        [TestCase(24f, 40f, 20f)]
        [TestCase(24f, 48f, 24f)]
        [TestCase(8f, 40f, 8f)]
        [TestCase(24f, 0f, 24f)]
        public void APillsRadius_NeverPassesHalfItsHeight(float radius, float height, float drawn) =>
            Assert.AreEqual(drawn, TsParts.PillRadius(radius, height), 0.001f);
    }
}
