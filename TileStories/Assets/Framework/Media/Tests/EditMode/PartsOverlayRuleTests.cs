using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The parts of a 3D (MD-48, 332, 469): which part a node belongs to, what is painted, what a tap gives
    [Category("Media")]
    public class PartsOverlayRuleTests
    {
        private static List<MediaPart> Lamp() => new List<MediaPart>
        {
            new MediaPart { id = "shade", nodes = { "Lamp/Shade" }, text = new List<ScopeCell> { new ScopeCell("en", "Hand-painted glass") } },
            new MediaPart { id = "base", nodes = { "Lamp/Base" }, color = "role.accent", opens = "m:m_base_3d" },
        };

        [Test]
        public void ANode_BelongsToThePartThatHoldsItOrOneOfItsAncestors()
        {
            var parts = Lamp();
            Assert.AreEqual("shade", PartsOverlayRule.PartOf(parts, new[] { "Lamp", "Shade", "Bulb" }).id, "the Bulb under the Shade");
            Assert.AreEqual("shade", PartsOverlayRule.PartOf(parts, new[] { "Lamp", "Shade" }).id, "the exact node");
            Assert.AreEqual("base", PartsOverlayRule.PartOf(parts, new[] { "Lamp", "Base" }).id);
            Assert.IsNull(PartsOverlayRule.PartOf(parts, new[] { "Lamp", "Cord" }), "a node no part holds");
            Assert.IsNull(PartsOverlayRule.PartOf(parts, new[] { "Lamp" }), "the root is not under its children");
            Assert.IsNull(PartsOverlayRule.PartOf(parts, new[] { "Lamp", "ShadeBase" }), "a name that only starts like it");
        }

        [Test]
        public void ABareName_MatchesThatNodeAnywhereInTheModel()
        {
            var parts = new List<MediaPart> { new MediaPart { id = "arch", nodes = { "Arch_L" } } };
            Assert.AreEqual("arch", PartsOverlayRule.PartOf(parts, new[] { "Bridge", "Spans", "Arch_L", "Rivet" }).id);
            Assert.IsNull(PartsOverlayRule.PartOf(parts, new[] { "Bridge", "Spans", "Arch_R" }));
        }

        [Test]
        public void TheFirstPartWins_AndEmptyInputsAreNone()
        {
            var parts = new List<MediaPart> { new MediaPart { id = "all", nodes = { "Lamp" } }, new MediaPart { id = "shade", nodes = { "Lamp/Shade" } } };
            Assert.AreEqual("all", PartsOverlayRule.PartOf(parts, new[] { "Lamp", "Shade" }).id);
            Assert.IsNull(PartsOverlayRule.PartOf(new List<MediaPart>(), new[] { "Lamp" }), "no parts");
            Assert.IsNull(PartsOverlayRule.PartOf(null, new[] { "Lamp" }));
            Assert.IsNull(PartsOverlayRule.PartOf(parts, new string[0]));
        }

        [Test]
        public void WithPartsOn_EveryPartIsPainted_ItsOwnColourOrAnAutomaticSlot_AndOffPaintsNone()
        {
            var painted = PartsOverlayRule.Painted(Lamp(), true);
            Assert.AreEqual(2, painted.Count);
            Assert.AreEqual(("shade", "", 0), (painted[0].Part.id, painted[0].Color, painted[0].Slot), "no colour: automatic, slot by order");
            Assert.AreEqual(("base", "role.accent", 1), (painted[1].Part.id, painted[1].Color, painted[1].Slot), "its own colour");
            Assert.IsEmpty(PartsOverlayRule.Painted(Lamp(), false));
            Assert.IsEmpty(PartsOverlayRule.Painted(null, true));
        }

        [Test]
        public void ATap_GivesTheTextAndWhatItOpens_EmptyMeansTextOnly()
        {
            var parts = Lamp();
            var shade = PartsOverlayRule.Tap(parts[0], WordAt.Author);
            Assert.AreEqual(("shade", "Hand-painted glass", ""), (shade.Id, shade.Text, shade.Opens));
            var bas = PartsOverlayRule.Tap(parts[1], WordAt.Author);
            Assert.AreEqual(("base", "", "m:m_base_3d"), (bas.Id, bas.Text, bas.Opens));
            Assert.AreEqual("", PartsOverlayRule.Tap(null, WordAt.Author).Id);
            Assert.AreEqual("", PartsOverlayRule.Opens(new MediaPart { opens = "not a path ::" }), "a path that does not parse opens nothing");
        }
    }
}
