using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // OverTheWallRule tests: the chips, in order, with Today last and one selected (MD-199, 265).
    //   Real map only with a map-layer use; one chip per stop with a scene.
    [Category("Media")]
    public class OverTheWallRuleTests
    {
        private static EffectDefinition Look(string id) => id == "map" ? new EffectDefinition { id = id, kind = EffectKinds.MapLayer } : new EffectDefinition { id = id, kind = "wall life" };
        private static readonly List<TimeStop> Stops = new()
        {
            new TimeStop { id = "quake", date = "1755", scene = "quake1755" },
            new TimeStop { id = "rebuild", date = "1760", scene = "rebuild" },
            new TimeStop { id = "y1900", date = "1900", scene = "" },
        };
        private static string Name(TimeStop s) => s.id == "rebuild" ? "Rebuilding" : "";

        [Test]
        public void Example_MapLayerAndTwoScenes_RealMap_1755_Rebuilding_Today()
        {
            var uses = new List<EffectUse> { new() { id = "u", look = "map" } };
            var chips = OverTheWallRule.Chips(uses, Look, Stops, "", Name);
            CollectionAssert.AreEqual(new[] { "Real map", "1755", "Rebuilding", "Today" }, chips.Select(c => c.Words));
            Assert.IsFalse(chips.Any(c => c.Selected));
        }

        [Test]
        public void NoMapLayerUse_NoRealMap()
        {
            var chips = OverTheWallRule.Chips(new List<EffectUse> { new() { id = "u", look = "quake" } }, Look, Stops, "");
            CollectionAssert.AreEqual(new[] { "quake", "rebuild", "today" }, chips.Select(c => c.Id));
        }

        [Test]
        public void NoScenes_NoTodayChip_AndOnlyRealMapIfAny()
        {
            Assert.IsEmpty(OverTheWallRule.Chips(null, Look, new List<TimeStop> { Stops[2] }, ""));
            var map = OverTheWallRule.Chips(new List<EffectUse> { new() { look = "map" } }, Look, new List<TimeStop> { Stops[2] }, "");
            CollectionAssert.AreEqual(new[] { OverTheWallRule.RealMap }, map.Select(c => c.Id));
        }

        [Test]
        public void Selected_IsTheNamedChip_OrNone()
        {
            var uses = new List<EffectUse> { new() { look = "map" } };
            Assert.AreEqual("quake", OverTheWallRule.Chips(uses, Look, Stops, "quake").Single(c => c.Selected).Id);
            Assert.IsFalse(OverTheWallRule.Chips(uses, Look, Stops, "nope").Any(c => c.Selected));
        }
    }
}
