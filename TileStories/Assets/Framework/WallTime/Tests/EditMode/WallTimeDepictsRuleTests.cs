using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The year a picture shows (DepictsRule). Ports tests/test14f.js [depicts] (its first check; the label check is
    // WallTimeValidatorTests').
    [Category("WallTime")]
    public class WallTimeDepictsRuleTests
    {
        private static Depicts Of(string id) => DepictsRule.Of(LabWallTimeFixture.MediaRecord(id), LabWallTimeFixture.NowYear).Value;

        // Lab test14f [depicts] proposed from its name (the ruins, 1757), its caption (the painting, 1662); a record's own (the
        // photo from the Tagus, 2025)
        [Test]
        public void ProposedFromNameOrCaption_ElseTheRecordsOwn()
        {
            var ruins = Of("paco_gallery_2");
            Assert.AreEqual(("1757", true, DepictsRule.FromName), (ruins.Date, ruins.Proposed, ruins.From));
            var painting = Of("paco_hero");
            Assert.AreEqual(("1662", true, DepictsRule.FromCaption), (painting.Date, painting.Proposed, painting.From));
            var photo = Of("h7_act4_today");
            Assert.AreEqual(("2025", false, DepictsRule.FromOwn), (photo.Date, photo.Proposed, photo.From));
        }
    }
}
