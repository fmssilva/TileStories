using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // InviteBlocksRule (MD-118, 529): comes alive with N > 0, on its tiles with world.verb, make it yours only when Compose exists; the
    // kit's invitations off = none; one hidden by the author is left out.
    [Category("Media")]
    public class InviteBlocksRuleTests
    {
        private static string Ids(MediaRecord r, int over, bool compose, string invitations = "on", params string[] hidden) =>
            string.Join(" ", InviteBlocksRule.Of(r, over, compose, invitations, hidden).Select(i => i.ToString()));

        [Test]
        public void TheThreeInvitations_FromTheirData_OffIsNone_HiddenIsLeftOut()
        {
            var painting = new MediaRecord { id = "m_painting_1", world = { verb = MediaWorldVerbs.Fit } };
            Assert.AreEqual("comes_alive·2 on_its_tiles", Ids(painting, 2, false), "no Compose yet: «Make it yours» waits for it");
            Assert.AreEqual("comes_alive·2 on_its_tiles make_it_yours", Ids(painting, 2, true));
            Assert.AreEqual("", Ids(new MediaRecord(), 0, false), "nothing over it, no world, no Compose: none");
            Assert.AreEqual("", Ids(painting, 2, true, MediaKitDefaults.Off), "invitations off: none");
            Assert.AreEqual("comes_alive·2 make_it_yours", Ids(painting, 2, true, "", InviteBlocksRule.OnItsTiles), "inherit = on; one hidden");
            Assert.IsEmpty(InviteBlocksRule.Of(null, 1, true, "on"));
        }
    }
}
