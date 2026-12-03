// Tests for WallCopyRule: tiles, a point's tile and uv, the crop
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The tiled wall copy (plan.md 2.3's texture trap; no Lab rule: the Lab draws one canvas), on the Panorama's numbers: the prints at
    // 22 px/cm (_6.5: zone 1 is 7920 x 2508 px), the strip at 22.92 px/cm over 2393.4 cm; and the On-tap picture's crop (tapPicture)
    [Category("Wall")]
    public class WallCopyRuleTests
    {
        private static WallSection Section(string id, double x0, double x1) => new WallSection(id, x0, x1, null);

        [Test]
        public void APrintZoneAt22PxACm_IsOneTile_7920By2508()
        {
            var u = PanoramaFixture.Units();
            var tiles = WallCopyRule.Tiles(Section("comercio_castelo_alfama", 1707.7, 2067.7), u, PanoramaFixture.PrintPxPerCm);
            Assert.AreEqual(1, tiles.Count);
            Assert.AreEqual((7920, 2508, 7924), (tiles[0].CorePx, tiles[0].HeightPx, tiles[0].TexturePx), "the zone image of _6.5, plus its bleed");
            Assert.AreEqual("comercio_castelo_alfama/0", tiles[0].Address);
        }

        [Test]
        public void TheWholePanelAt22Point92_IsFourTiles_EachUnderTheCap_ThePixelsAddingUp()
        {
            var u = PanoramaFixture.Units();
            var tiles = WallCopyRule.Tiles(Section("panel", 0, 2393.4), u, PanoramaFixture.StripPxPerCm);
            Assert.AreEqual(4, tiles.Count, "54 857 px over a 16 380 px core");
            Assert.IsTrue(tiles.All(t => t.TexturePx <= WallCopyRule.MaxTexturePx));
            Assert.AreEqual(WallCopyRule.Px(2393.4, 22.92), tiles.Sum(t => t.CorePx), "each edge rounded once");
            for (int i = 1; i < tiles.Count; i++) Assert.AreEqual(tiles[i - 1].X1, tiles[i].X0, 1e-9, "the tiles abut");
            Assert.AreEqual(2, WallCopyRule.Tiles(Section("edge", 0, 16384 / 22.0), u, 22).Count, "16 384 px with its bleed does not fit one tile");
            Assert.AreEqual(2393.4, tiles.Last().X1, 1e-3);
        }

        [Test]
        public void APhoneTiersCap_MoreTiles_TheDensityLoweredOnlyWhenThePanelsHeightWouldNotFit()
        {
            Assert.AreEqual(22, WallCopyRule.Density(22, 114, 4096), "2508 px fits under 4096");
            Assert.AreEqual(2048 / 114.0, WallCopyRule.Density(22, 114, 2048), 1e-9);
            var tiles = WallCopyRule.Tiles(Section("z1", 1707.7, 2067.7), PanoramaFixture.Units(), 22, 4096);
            Assert.AreEqual(2, tiles.Count);
            Assert.AreEqual(new[] { 3960, 3960 }, tiles.Select(t => t.CorePx).ToArray());
        }

        [Test]
        public void TileAtAndUv_APointOnItsTile_TheBleedCounted_VUpFromTheFoot()
        {
            var u = PanoramaFixture.Units();
            var tiles = WallCopyRule.Tiles(Section("z1", 1707.7, 2067.7), u, 22, 4096);
            Assert.AreEqual(0, WallCopyRule.TileAt(tiles, 1800).Index);
            Assert.AreEqual(1, WallCopyRule.TileAt(tiles, 1887.7).Index, "a tile holds its left edge");
            Assert.AreEqual(1, WallCopyRule.TileAt(tiles, 2067.7).Index, "the last its right end");
            Assert.IsNull(WallCopyRule.TileAt(tiles, 2100));
            var (uu, vv) = WallCopyRule.Uv(tiles[0], 1707.7, 0, u, 22);
            Assert.AreEqual(2.0 / 3964, uu, 1e-9, "the left edge sits past the bleed");
            Assert.AreEqual(1, vv, 1e-9, "the panel's top is v 1");
            Assert.AreEqual(0, WallCopyRule.Uv(tiles[0], 1800, 114, u, 22).V, 1e-9, "its foot v 0");
            Assert.AreEqual(2, WallCopyRule.Over(tiles, 1880, 1900).Count, "a box across the edge reads both tiles");
            Assert.AreEqual(1, WallCopyRule.Over(tiles, 1720, 1730).Count);
            Assert.AreEqual(1, WallCopyRule.Over(tiles, 1887.7, 1887.7).Count, "a point reads its own tile");
        }

        [Test]
        public void CropOf_ThePlacesPicture_AnEighteenPercentMargin_AtLeast40By30LabUnits_AnExactBoxAsItIs()
        {
            var pano = PanoramaFixture.Units();
            var tile = WallShapeRule.Box(WallShapeRule.KnotPoints(PanoramaFixture.PacoTile()));
            var c = WallCopyRule.CropOf(tile, pano);
            Assert.AreEqual((1796.18, 68.48, 19.04), (System.Math.Round(c.X0, 3), System.Math.Round(c.Y0, 3), System.Math.Round(c.Width, 3)), "a 14 cm tile, 2.52 cm a side");
            var tiny = WallCopyRule.CropOf(new WallBox(100, 50, 102, 52), pano);
            Assert.AreEqual(40 / 3.8 * 1.36, tiny.Width, 1e-9, "at least 40 of the Lab's units wide");
            Assert.AreEqual(30 / 3.8 * 1.36, tiny.Height, 1e-9);
            var lab = WallCopyRule.CropOf(new WallBox(100, 50, 102, 52), LabWallFixture.Units());
            Assert.AreEqual(40 * 1.36, lab.Width, 1e-3, "on the Lab's wall: 40 units");
            Assert.AreEqual((100.0, 50.0, 102.0, 52.0), ValueOf(WallCopyRule.CropOf(new WallBox(100, 50, 102, 52), pano, exact: true)));
        }

        private static (double, double, double, double) ValueOf(WallBox b) => (b.X0, b.Y0, b.X1, b.Y1);
    }
}
