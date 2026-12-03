// Tests for WallZoneRule: the zones' checks
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // src/world/zone-plan.js zoneFinds, zoneFindOf, zoneMid (test13e [sets] and [hunt]'s find grouping), and the Panorama's checks (its
    // tools/validate.py: every place inside a section, place_order complete)
    [Category("Wall")]
    public class WallZoneRuleTests
    {
        [Test]
        public void Finds_EightFromTenZones_TheCrossAndTheWalkersEachAtTwo_InTheirOrder()
        {
            var finds = WallZoneRule.Finds(LabWallFixture.Finds());
            Assert.AreEqual("cross,boatman,procession,dome,fence,walkers,carriage,belltower", string.Join(",", finds.Select(f => f.Id)));
            Assert.AreEqual("cross,walkers", string.Join(",", finds.Where(f => f.Zones.Count == 2).Select(f => f.Id)));
            Assert.AreEqual("zf_cross", finds[0].Home.id, "a find's home is its first zone");
            Assert.AreEqual("cross", WallZoneRule.FindOf(finds, "zf_cross_2").Id, "a find accepts any of its zones");
            Assert.IsNull(WallZoneRule.FindOf(finds, "zf_nothing"));
            Assert.IsEmpty(WallZoneRule.Finds(PanoramaFixture.Sections()), "sections are no finds");
        }

        [Test]
        public void Mid_AFindsBoxMiddle_ASectionsBandMiddle()
        {
            Assert.AreEqual(new WallPoint(434, 356.5), WallZoneRule.Mid(LabWallFixture.Finds()[0]));
            Assert.AreEqual(352.2, WallZoneRule.Mid(PanoramaFixture.Sections()[1]).Value.X, 1e-3);
            Assert.IsNull(WallZoneRule.Mid(new ZoneData { shape = new WallShape { type = "polygon" } }));
        }

        [Test]
        public void ZoneAt_ATapOnADetail_TheSmallestFindHoldingIt()
        {
            var zones = LabWallFixture.Finds();
            Assert.AreEqual("zf_cross", WallZoneRule.ZoneAt(zones, ZoneKinds.Find, 430, 350, 3.8).id);
            zones.Add(LabWallFixture.Find("zf_square", "square", 400, 330, 460, 380));
            Assert.AreEqual("zf_cross", WallZoneRule.ZoneAt(zones, ZoneKinds.Find, 430, 350, 3.8).id, "the smaller zone wins");
            Assert.AreEqual("zf_square", WallZoneRule.ZoneAt(zones, ZoneKinds.Find, 450, 370, 3.8).id);
            Assert.IsNull(WallZoneRule.ZoneAt(zones, ZoneKinds.Find, 5, 5, 3.8));
            Assert.IsNull(WallZoneRule.ZoneAt(zones, ZoneKinds.Section, 430, 350, 3.8), "of its kind only");
        }

        [Test]
        public void Problems_ThePanoramasDataIsClean()
        {
            var problems = WallZoneRule.Problems(PanoramaFixture.Sections(), PanoramaFixture.Places(), PanoramaFixture.Units(), PanoramaFixture.PlaceOrder());
            Assert.IsEmpty(problems, string.Join("; ", problems));
            var lab = WallZoneRule.Problems(WallSectionRule.Recut(4, LabWallFixture.Units(), LabWallFixture.Places(), LabWallFixture.Finds(), null, k => LabWallFixture.T("S" + k, "S" + k)),
                LabWallFixture.Places(), LabWallFixture.Units());
            Assert.IsEmpty(lab, string.Join("; ", lab));
        }

        [Test]
        public void Problems_APlaceInNoSection_OverlappingSections_AndTheOrderNamed()
        {
            var places = PanoramaFixture.Places();
            places.Add(new WallPlaceFacts("cais_do_sodre", 700, 80, soon: true, name: "Cais do Sodré"));
            var zones = PanoramaFixture.Sections();
            zones.Add(LabWallFixture.Section("rio", "The river", 400, 600, 114));
            var order = PanoramaFixture.PlaceOrder();
            order.Add("torre_de_belem");
            order.Add("gone_place");
            var problems = WallZoneRule.Problems(zones, places, PanoramaFixture.Units(), order);
            CollectionAssert.AreEquivalent(new[]
            {
                "The river: overlaps Belém", "Cais do Sodré: lies in no section", "Cais do Sodré: missing from the places' order",
                "the places' order names gone_place, which no place is", "Torre de Belém: twice in the places' order",
            }, problems);
        }

        [Test]
        public void Problems_EachBrokenZoneNamed()
        {
            var zones = new List<ZoneData>
            {
                new ZoneData { id = "a", kind = ZoneKinds.Section, name = LabWallFixture.T("A band", "x"), shape = new WallShape { type = "rect" } },
                LabWallFixture.Find("b", "", 10, 10, 20, 20),
                new ZoneData { id = "b", kind = "area" },
                LabWallFixture.Find("c", "bell", 3000, 10, 3010, 20),
                new ZoneData { id = "d", kind = ZoneKinds.Find, find = "bell" },
            };
            CollectionAssert.AreEquivalent(new[]
            {
                "A band (section): no band", "b (find): no find tag", "b: its id b is taken", "b: no such kind \"area\"", "c: outside the wall", "d (find): no box",
            }, WallZoneRule.Problems(zones, null, PanoramaFixture.Units()));
        }
    }
}
