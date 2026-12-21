// PointOpenRule (U-MD-B1, 21 Dec): a tap opens a point's row and selects it; several rows stay open with the selection on the last; the
// same point again closes its row and clears the selection; a row's tap toggles the same way.
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class PointOpenRuleTests
    {
        private static MediaRecord Record() => new MediaRecord
        {
            kind = MediaRecordKinds.Picture,
            regions = new List<MediaRegion> { new MediaRegion { id = "a", rect = new[] { 0f, 0f, 1f, 1f } }, new MediaRegion { id = "b", rect = new[] { 0f, 0f, 1f, 1f } } },
        };

        [Test]
        public void ATap_OpensAndSelects_SeveralStayOpen_TheSameAgainCloses()
        {
            var open = PointOpenRule.After(new List<string>(), "d:a", "d:a");
            CollectionAssert.AreEqual(new[] { "d:a" }, open);
            open = PointOpenRule.After(open, "d:b", "d:b");
            CollectionAssert.AreEqual(new[] { "d:a", "d:b" }, open, "both open, b selected");
            open = PointOpenRule.After(open, "d:b", "");
            CollectionAssert.AreEqual(new[] { "d:a" }, open, "b again: closed");
            CollectionAssert.AreEqual(new[] { "d:a" }, PointOpenRule.After(open, "", ""), "no point: unchanged");
        }

        [Test]
        public void ARowsTap_SelectsIt_AndAgainClearsIt()
        {
            Assert.AreEqual("d:b", PointOpenRule.EntryTap(Record(), "d:a", "d:b", null, null).Selected);
            Assert.AreEqual("", PointOpenRule.EntryTap(Record(), "d:b", "d:b", null, null).Selected, "the selected row again: none");
        }
    }
}
