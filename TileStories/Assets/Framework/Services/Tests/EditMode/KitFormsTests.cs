using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The kit's control forms, one role list, the chevron's glyph, the divider, round pills.
    // (U-CL K6) A part puts a form on a control and the owner sheet paints it (KIT-12, C1-4); one role list
    // (C1-1); the chevron's glyph (KIT-36); the divider; the pill's round ends (AT-169).
    [Category("Services")]
    public class KitFormsTests
    {
        [Test]
        public void TheSubRow_DressesItsKindsAndItsChevron_ByLayoutHeadAndEdge()
        {
            var row = new SubRowView();
            var kind = row.AddKind("Photos", "photo");
            Assert.IsTrue(kind.ClassListContains("ts-ibtn--face-tab"), "row: the kinds are tabs");
            Assert.IsTrue(row.Chevron.Wearing(TsChevron.RowClose), "its ⌄ is the row's close");
            Assert.IsFalse(row.Chevron.Wearing(TsChevron.Inked) || row.Chevron.Wearing(TsChevron.OnPaper), "the rule edge: plain");
            row.Layout = "scroll";
            Assert.AreEqual("seal", kind.Face, "scroll: the kinds are seals");
            Assert.IsTrue(row.Chevron.Wearing(TsChevron.OnPaper), "on the roller");
            row.Layout = "row";
            row.Alone = true;
            row.EdgeLook = "arc";
            Assert.IsTrue(row.Chevron.Wearing(TsChevron.Inked) && row.Chevron.Wearing(TsChevron.Edged), "the alone row's arc: inked and edged");
            row.Head = true;
            Assert.AreEqual("round", kind.Face, "in a panel's head: round discs");
            Assert.IsFalse(kind.ClassListContains("ts-ibtn--face-tab"), "one face at a time");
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
            CollectionAssert.IsSubsetOf(TsPointer.KindRoles, ButtonStateRule.Roles, "the pointer's kinds are roles");
            var p = new TsPointer("Here") { Kind = 2 };
            Assert.IsTrue(p.ClassListContains("ts-pointer--role-" + ButtonStateRule.Guide), "kind 2 wears the guide's tint");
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
            var d = new TsDivider(TsDivider.Rail, true);
            Assert.IsTrue(d.ClassListContains("ts-divider--rail") && d.ClassListContains("ts-divider--down"));
            d.Form = TsDivider.Track;
            d.Down = false;
            Assert.IsFalse(d.ClassListContains("ts-divider--rail") || d.ClassListContains("ts-divider--down"));
            Assert.IsTrue(d.ClassListContains("ts-divider--track") && d.ClassListContains("ts-divider--across"));
            Assert.AreEqual(PickingMode.Ignore, d.pickingMode, "a line takes no tap");
        }

        [TestCase(24f, 40f, 20f)]
        [TestCase(24f, 48f, 24f)]
        [TestCase(8f, 40f, 8f)]
        [TestCase(24f, 0f, 24f)]
        public void APillsRadius_NeverPassesHalfItsHeight(float radius, float height, float drawn) =>
            Assert.AreEqual(drawn, TsParts.PillRadius(radius, height), 0.001f);
    }
}
