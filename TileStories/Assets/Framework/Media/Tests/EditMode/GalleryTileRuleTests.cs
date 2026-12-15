using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // GalleryTileRule (MD-131, MD-282, MD-678): audio = one wide row at 1-3 columns, a square at 4+ and in the Strip; the first tile is
    // big at 2 columns; the first video that starts a row with two squares after it stands tall, the two stacked beside it (md-01; one
    // tall video, then pairs, the author's order kept); every other tile a square; the rows from the shapes; a lane tile at md-11's 6:5.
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
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Video, 1, 2, GridLayout.Grid), "one tile alone is never tall (MD-678: Shapes)");
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Video, 2, 2, GridLayout.Grid));
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Video, 0, 4, GridLayout.Grid));
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(MediaRecordKinds.Picture, 0, 0, GridLayout.Strip));
        }

        private static string Of(params string[] kinds) =>
            string.Join(",", GalleryTileRule.Shapes(kinds, 2, GridLayout.Grid).ConvertAll(x => x.ToString()[0].ToString()));

        // MD-678: the first video starting a row with two squares after it stands tall (S square, B big, T tall, W wide)
        [Test]
        public void Shapes_TheFirstVideoStartingARow_WithTwoSquaresAfter_StandsTall_Once()
        {
            const string P = MediaRecordKinds.Picture, V = MediaRecordKinds.Video, A = MediaRecordKinds.Audio;
            Assert.AreEqual("B,T,S,S,S,S", Of(P, V, P, P, P, P), "md-01: the video after the big tile");
            Assert.AreEqual("B,S,S,T,S,S", Of(P, P, P, V, P, P), "a video further down starts its row: tall, the author's order kept");
            Assert.AreEqual("B,S,S,T,S,S", Of(P, P, V, V, P, P), "a video second in its pair stays square; the next, starting its row, stands");
            Assert.AreEqual("B,T,S,S,S,S,S", Of(P, V, P, P, V, P, P), "one tall video, then pairs");
            Assert.AreEqual("B,S,W,S", Of(P, V, A, P), "no two squares after it: square");
            Assert.AreEqual("B,S,S", Of(P, P, P), "no video: no tall tile");
            CollectionAssert.AreEqual(new[] { TileShape.Square, TileShape.Square, TileShape.Square },
                GalleryTileRule.Shapes(new[] { V, P, P }, 3, GridLayout.Grid), "3 columns: squares only");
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

        // md-02: in the dock the chips keep their marks (audio a square too); at 3 columns the big tile is 2 x 2 with two tiles stacked
        // beside it; the dock's tiles at 6:5; on the screen 3 columns stay squares
        [Test]
        public void InTheDock_AtThreeColumns_TheBigTileIsTwoByTwo_WithTwoBeside_MarksOnly()
        {
            const string P = MediaRecordKinds.Picture, V = MediaRecordKinds.Video, A = MediaRecordKinds.Audio;
            var shapes = GalleryTileRule.Shapes(new[] { P, V, P, P, A, P, P }, 3, GridLayout.Grid, true);
            CollectionAssert.AreEqual(new[] { TileShape.Big, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square, TileShape.Square }, shapes,
                "md-02: the big tile first, the audio a square with its mark, no tall video at 3");
            Assert.AreEqual("0,1,2|3,4,5|6", string.Join("|", GalleryTileRule.Rows(shapes, 3).ConvertAll(r => string.Join(",", r))));
            Assert.AreEqual(84f, GalleryTileRule.Height(TileShape.Square, 100f, 3, true), "the dock's tiles at md-02's 6:5");
            Assert.AreEqual(100f, GalleryTileRule.Height(TileShape.Square, 100f, 3), "the screen's at 3: square");
            Assert.IsTrue(GalleryTileRule.MarkOnly(3, true) && GalleryTileRule.MarkOnly(2, true), "the dock: marks only");
            Assert.IsFalse(GalleryTileRule.MarkOnly(3, false), "the screen at 3: words");
            CollectionAssert.AreEqual(new[] { TileShape.Square, TileShape.Square, TileShape.Square }, GalleryTileRule.Shapes(new[] { P, P, P }, 3, GridLayout.Grid),
                "the screen at 3: squares");
            Assert.AreEqual(TileShape.Square, GalleryTileRule.Shape(P, 0, 4, GridLayout.Grid, true), "4 columns: no big tile");
            Assert.AreEqual(TileShape.Big, GalleryTileRule.Shape(P, 0, 2, GridLayout.Grid, true), "pinched to 2 in the dock: the full-width big tile");
        }

        [Test]
        public void LaneHeight_IsMd11sSixToFive_LowerThanTheSquare()
        {
            Assert.AreEqual(73f, GalleryTileRule.LaneHeight(87f), 0.5f, "md-11: 87 x 73");
            Assert.Less(GalleryTileRule.LaneHeight(100f), GalleryTileRule.Height(TileShape.Square, 100f, 3));
        }
    }
}
