using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GalleryTileRule (MD-131, MD-282): audio = one wide row at 1-3 columns, a square at 4+ and in the Strip; the first tile is big at
    // 2 columns, the next tall with two stacked beside it (md-01); every other tile a square; the rows from the shapes.
    [Category("Media")]
    public class GalleryTileRuleTests
    {
        [Test]
        public void Audio_IsWideWhileTheTilesCarryWords_SquareFromFourColumnsAndInTheStrip()
        {
            foreach (int columns in new[] { 1, 2, 3 })
                Assert.AreEqual(TileShape.Wide, GalleryTileRule.Shape(MediaRecordKinds.Audio, 3, columns, GridLayout.Grid), columns + " columns");
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Audio, 3, 4, GridLayout.Grid));
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Audio, 3, 0, GridLayout.Strip));
        }

        [Test]
        public void TheFirstTile_IsBigAtTwoColumns_TheOthersSquare()
        {
            Assert.AreEqual(TileShape.Big, GalleryTileRule.Shape(MediaRecordKinds.Video, 0, 2, GridLayout.Grid));
            Assert.AreEqual(TileShape.Tall, GalleryTileRule.Shape(MediaRecordKinds.Video, 1, 2, GridLayout.Grid), "md-01: the next stands two tall");
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Video, 2, 2, GridLayout.Grid));
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Video, 0, 4, GridLayout.Grid));
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Picture, 0, 0, GridLayout.Strip));
        }

        [Test]
        public void Rows_BigAlone_TallWithTwoBeside_PairsByColumns_WideAlone()
        {
            var md01 = new[] { TileShape.Big, TileShape.Tall, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Wide, TileShape.Square };
            var rows = GalleryTileRule.Rows(md01, 2);
            Assert.AreEqual("0|1,2,3|4,5|6|7", string.Join("|", rows.ConvertAll(r => string.Join(",", r))));
            var cut = GalleryTileRule.Rows(new[] { TileShape.Big, TileShape.Tall, TileShape.Wide, TileShape.Square }, 2);
            Assert.AreEqual("0|1|2|3", string.Join("|", cut.ConvertAll(r => string.Join(",", r))), "a tall tile takes only the squares after it");
            var four = GalleryTileRule.Rows(new[] { TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square }, 4);
            Assert.AreEqual("0,1,2,3|4", string.Join("|", four.ConvertAll(r => string.Join(",", r))));
        }
    }
}
