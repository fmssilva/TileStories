using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The Sub-row's looks: the well and the period keys, app picks or per row; the inner line.
    // MD-148, 166, 167, 185, 483. The app's picks reach every row that has none of its own and go back to raised with the domain (StaticState).
    [Category("Services")]
    public class SubRowLooksTests
    {
        [TearDown]
        public void TearDown() => ThemeController.SetPartOptions(null);

        [Test]
        public void TheWellAndPeriodLooks_TheAppsPickUnderTheRowsOwn()
        {
            var row = new SubRowView();
            Assert.AreEqual(("sunk", "raised"), (row.ShownWellLook, row.ShownPeriodLook), "the defaults: the row's well sunk (U-CL KIT-U4A: the well is the kit's sunk surface), its periods raised");
            Assert.IsTrue(row.ClassListContains("ts-subrow--well-raised"));
            ThemeController.SetPartOptions(KitOptions.Valid(new Dictionary<string, string> { [KitOptions.SubRowWell.Name] = "glow", [KitOptions.SubRowPeriod.Name] = "outline" }));
            var picked = new SubRowView();
            Assert.IsTrue(picked.ClassListContains("ts-subrow--well-glow"), "the app's well pick");
            Assert.IsTrue(picked.ClassListContains("ts-subrow--period-outline"), "the app's period pick");
            picked.WellLook = "sunk";
            Assert.IsTrue(picked.ClassListContains("ts-subrow--well-sunk"), "the row's own over the app's");
            Assert.IsFalse(picked.ClassListContains("ts-subrow--well-glow"), "one well look at a time");
            ThemeController.SetPartOption(KitOptions.SubRowWell.Name, "nope");
            Assert.AreEqual("raised", KitOptions.SubRowWell.App, "an unknown pick: raised");
            ThemeController.SetPartOptions(null);
            Assert.AreEqual(("raised", "raised"), (KitOptions.SubRowWell.App, KitOptions.SubRowPeriod.App), "a fresh domain");
        }

        [Test]
        public void PeriodKeysAndDots_TheChosenInAccent_TheMomentInGold()
        {
            var row = new SubRowView { Shown = true };
            Assert.IsFalse(row.ClassListContains("ts-subrow--periods"), "no keys: no periods part");
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE" }) row.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1755", "Today" }) row.AddPeriodDot(year);
            row.ChosenKey = 1;
            row.ChosenDot = 1;
            row.MomentDot = 2;
            Assert.IsTrue(row.ClassListContains("ts-subrow--periods"));
            Assert.IsTrue(row.PeriodKeys[1].ClassListContains("ts-subrow__key--on"));
            Assert.IsFalse(row.PeriodKeys[0].ClassListContains("ts-subrow__key--on"));
            Assert.IsTrue(row.PeriodDots[1].ClassListContains("ts-subrow__stop--on"), "the chosen dot");
            Assert.IsTrue(row.PeriodDots[2].ClassListContains("ts-subrow__stop--moment"), "the moment");
            Assert.IsNotNull(row.PeriodDots[2].Q<TsStatusDot>().Q<TsRing>(), "the moment's gold ring");
        }

        [Test]
        public void TheRowsClose_IsTheSecondaryChevron_PointingDown()
        {
            var row = new SubRowView { Shown = true };
            Assert.AreEqual((TsChevron.Down, TsChevron.Secondary), (row.Chevron.Direction, row.Chevron.Form), "DC-94/MD-649/AT-61: one close, the Secondary chevron, down (Q4)");
            Assert.IsTrue(row.Chevron.ClassListContains("ts-subrow__close"), "placed by the Sub-row's own close rule");
            Assert.IsNull(row.Q<TsIconButton>("subrow-close"), "no second close drawn beside it");
        }

        [Test]
        public void TheInnerLine_ItsAccentTopLine_AndASecondaryUpChevron()
        {
            var row = new SubRowView { Shown = true };
            int closed = 0;
            var body = row.AddInner("1 NOVEMBER 1755", () => closed++);
            Assert.AreEqual(0, closed);
            var inner = body.parent;
            var up = inner.Q<TsChevron>();
            Assert.IsNotNull(up, "its up is the App tab's Chevron");
            Assert.AreEqual((TsChevron.Up, TsChevron.Secondary), (up.Direction, up.Form), "MD-483: Secondary, up");
            Assert.IsNotNull(inner.Q(className: "ts-subrow__inner-rule"), "its accent top line");
        }

        [Test]
        public void TheHeadForm_TheChosenKindCarriesTheAccentAndItsCheck_OneAtATime()
        {
            var row = new SubRowView { Shown = true, Head = true };
            Assert.IsTrue(row.ClassListContains("ts-subrow--head"), "md-22: the panel head form");
            var all = row.AddKind("All", "grid");
            var cube = row.AddKind("3D", "sparkles");
            row.ChosenKind = 0;
            Assert.IsTrue(all.Selected, "MD-607 as U-CL KIT-U4A builds it: the chosen kind is the kit's Selected disc (its accent ring is the disc's LineMark.Chosen)");
            Assert.AreEqual(("chosen", "check"), (all.Status, all.Dot.Q<TsIcon>("mark").Key), "the chosen's badge: the disc's dot with its check");
            Assert.AreEqual("", cube.Status, "the others: no badge");
            row.ChosenKind = 1;
            Assert.IsFalse(all.Selected, "one chosen at a time");
            Assert.AreEqual(("", "chosen"), (all.Status, cube.Status));
            Assert.IsNotNull(row.Periods.Q<TsVolume>(), "the When block wears the raised volume");
        }
    }
}
