// Tests for WallSectionRule: count, cut, names and finds
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // src/world/zone-plan.js (test13e [cut]) and src/world/zones.js zonesCutWall, on the Lab wall's real places; and the Panorama's three
    // print zones (gaps between sections)
    [Category("Wall")]
    public class WallSectionRuleTests
    {
        private static readonly string[] Langs = { "en", "pt" };

        private static List<ScopeCell> Fallback(int k) => LabWallFixture.T("Section " + k, "Secção " + k);

        [Test]
        public void ForLength_C5_TheRealWallIs8_ThePanorama9_NeverUnder1()
        {
            Assert.AreEqual(8, WallSectionRule.ForLength(22.5, 2.8), "the real 22.5 m wall, a phone frame 2.8 m");
            Assert.AreEqual(2, WallSectionRule.ForLength(5, 2.8));
            Assert.AreEqual(9, WallSectionRule.ForLength(PanoramaFixture.Units().PhotoLengthM, 2.8), "the Panorama's 23.9 m: 8.55, half up");
            Assert.AreEqual(1, WallSectionRule.ForLength(0.5, 2.8));
        }

        [Test]
        public void Cut_TheLabWallIn4_EqualBands_EachNamedFromItsPlacesCardsFirst_ItsSpotInItsMiddle()
        {
            var cut = WallSectionRule.Cut(4, 0, 640, LabWallFixture.Places());
            Assert.AreEqual("160,320,480,640", string.Join(",", cut.Select(b => b.X1)));
            Assert.AreEqual("0,160,320,480", string.Join(",", cut.Select(b => b.X0)));
            Assert.AreEqual("80,240,400,560", string.Join(",", cut.Select(b => b.SpotX)));
            Assert.AreEqual("hilltop_convent | castle_hill+arched_gate | ribeira_palace | twin_tower_church+domed_church",
                string.Join(" | ", cut.Select(b => string.Join("+", b.From))), "the convent's band has no card, so its soon place names it; the arcaded house never");
            Assert.AreEqual(8, WallSectionRule.Cut(8, 0, 640, LabWallFixture.Places()).Count);
            Assert.AreEqual(1, WallSectionRule.Cut(0, 0, 640, LabWallFixture.Places()).Count, "never fewer than 1");
            Assert.AreEqual("106.7,213.3,320", string.Join(",", WallSectionRule.Cut(3, 0, 320, null).Select(b => b.X1.ToString(System.Globalization.CultureInfo.InvariantCulture))), "edges rounded to 0.1");
            Assert.AreEqual("end", WallSectionRule.Cut(2, 0, 100, new[] { new WallPlaceFacts("end", 100) })[1].From.Single(), "the last band holds the wall's right end");
        }

        [Test]
        public void Sections_InWallOrder_TheWallsRightEndInTheLastBand()
        {
            var zones = WallSectionRule.Recut(4, LabWallFixture.Units(), LabWallFixture.Places(), LabWallFixture.Finds(), null, Fallback);
            var secs = WallSectionRule.Sections(zones);
            Assert.AreEqual("0,160,320,480", string.Join(",", secs.Select(s => s.X0)));
            Assert.AreEqual("sec_4", WallSectionRule.SectionOf(640, secs).Id);
            Assert.AreEqual("sec_2", WallSectionRule.SectionOf(160, secs).Id, "a band holds its left edge");
            Assert.IsNull(WallSectionRule.SectionOf(641, secs));
        }

        [Test]
        public void ThePanorama_ThreeSectionsWithGaps_APointInAGapIsInNoSection()
        {
            var secs = WallSectionRule.Sections(PanoramaFixture.Sections());
            Assert.AreEqual("belem,santos_madragoa_cotovia,comercio_castelo_alfama", string.Join(",", secs.Select(s => s.Id)), "west to east, whatever the files' order");
            Assert.AreEqual("comercio_castelo_alfama", WallSectionRule.SectionOf(1806, secs).Id, "the Paco");
            Assert.IsNull(WallSectionRule.SectionOf(600, secs), "between Belem and Santos");
            Assert.AreEqual("belem", WallSectionRule.SectionOf(492.2, secs).Id, "a band holds its right edge when a gap follows");
            Assert.AreEqual("santos_madragoa_cotovia", WallSectionRule.SectionOf(1003, secs).Id);
            Assert.AreEqual(3.6, PanoramaFixture.Units().Metres(secs[2].X0, secs[2].X1), 1e-4, "zone 1's print: 3.6 m");
        }

        [Test]
        public void Name_TheOwn_ElseFromItsPlaces_ElseSectionK()
        {
            var own = LabWallFixture.T("Up on the hill", "Lá no alto da colina");
            var from = LabWallFixture.T("Castle Hill · The Arched gate", "x");
            Assert.AreSame(own, WallSectionRule.Name(own, from, Fallback(1)));
            Assert.AreSame(from, WallSectionRule.Name(new List<ScopeCell> { new ScopeCell("en", "") }, from, Fallback(1)), "an empty own name is none");
            Assert.AreEqual("Section 3", WallSectionRule.Name(null, null, Fallback(3))[0].value);
            var names = new Dictionary<string, List<ScopeCell>> { { "castle_hill", LabWallFixture.T("Castle Hill", "A Colina do Castelo") } };
            var joined = WallSectionRule.NameFrom(new[] { "castle_hill", "arched_gate" }, id => names.TryGetValue(id, out var n) ? n : null, Langs);
            Assert.AreEqual("Castle Hill · arched_gate|A Colina do Castelo · arched_gate", string.Join("|", joined.Select(c => c.value)), "a place with no name in a language reads as its id");
            Assert.IsNull(WallSectionRule.NameFrom(new string[0], null, Langs));
        }

        [Test]
        public void Recut_ReplacesTheSections_KeepsEachStoryAndSpotByItsId_KeepsTheFinds()
        {
            var units = LabWallFixture.Units();
            var first = WallSectionRule.Recut(4, units, LabWallFixture.Places(), LabWallFixture.Finds(), ids => WallSectionRule.NameFrom(ids, id => LabWallFixture.T(id, id), Langs), Fallback,
                new Dictionary<string, List<ScopeCell>> { { "sec_1", LabWallFixture.T("Up on the hill", "Lá no alto da colina") } });
            Assert.AreEqual(14, first.Count, "4 sections, then the 10 finds");
            Assert.AreEqual("Up on the hill", first[0].name[0].value, "the Lab wall's hand-written name");
            Assert.AreEqual("castle_hill · arched_gate", first[1].name[0].value, "a band named from its places");
            Assert.AreEqual(441.5f, first[3].shape.knots[1].y, "a band runs to the panel's foot");
            first[1].story = LabWallFixture.T("The castle's story", "A história do castelo");
            first[1].spot = "spot_castle";
            var again = WallSectionRule.Recut(6, units, new List<WallPlaceFacts>(), first, null, Fallback);
            Assert.AreEqual(6 + 10, again.Count);
            Assert.AreEqual("The castle's story", again[1].story[0].value, "a story is kept by its section's id");
            Assert.AreEqual("spot_castle", again[1].spot);
            Assert.AreEqual("Section 5", again[4].name[0].value, "a band with no place falls back");
            Assert.IsTrue(again.Skip(6).All(z => z.kind == ZoneKinds.Find), "the finds after the sections");
        }

        [Test]
        public void WestToEast_IsThePanoramasPlaceOrder()
        {
            CollectionAssert.AreEqual(PanoramaFixture.PlaceOrder(), WallSectionRule.WestToEast(PanoramaFixture.Places()));
        }
    }
}
