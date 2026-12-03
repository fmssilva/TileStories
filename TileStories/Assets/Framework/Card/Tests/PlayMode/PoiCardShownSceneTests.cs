using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // What a visitor is shown on the REAL LivingRoom card (ShownRule over a block's tags, the visitor's profile): on a test-owned copy
    // of the wall's card, The Painting's pull quote tagged for Expert and its fun fact at importance 7 (Deep only).
    //   - an Expert sees the quote, a Fun visitor does not; Normal leaves the fun fact out, Deep shows it
    //   - the open card follows the profile at once (an audience or a Depth pick rebinds it)
    [Category("Card")]
    public class PoiCardShownSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";
        private const string ExpertOnly = "block_22";
        private const string DeepOnly = "block_6";

        private IEnumerator OpenTagged()
        {
            var copy = ConfigCopy();
            var blocks = copy.pois.Single(p => p.id == Painting).card.blocks;
            blocks.Single(b => b.key == ExpertOnly).tags = new ShownTags { aud = new System.Collections.Generic.List<string> { "expert" } };
            blocks.Single(b => b.key == DeepOnly).tags = new ShownTags { imp = 7 };
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        private IEnumerator Pick(string field, string value)
        {
            AppProfile.Service.Set(field, value, ProfileService.StudySource);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        private bool Shows(string key) => Card.Sheet.Stack.ViewOfBlock(key) != null;

        [UnityTest]
        public IEnumerator AnExpertOnlyBlock_IsShownToAnExpert_AndLeftOutForFun()
        {
            yield return Pick(ProfileService.Audience, "expert");
            yield return Pick(ProfileService.Length, "deep");
            yield return OpenTagged();
            Assert.IsTrue(Shows(ExpertOnly), "an Expert sees the quote");
            Assert.IsTrue(Shows(DeepOnly), "Deep tells importance 7");

            yield return Pick(ProfileService.Audience, "fun");
            Assert.IsFalse(Shows(ExpertOnly), "a Fun visitor never sees a block tagged Expert: the open card rebinds");
            Assert.IsTrue(Shows(DeepOnly), "the untagged audience: shown to Fun");
        }

        [UnityTest]
        public IEnumerator ADeepOnlyBlock_IsLeftOutOnNormal_AndShownOnDeep()
        {
            yield return Pick(ProfileService.Audience, "expert");
            yield return Pick(ProfileService.Length, "normal");
            yield return OpenTagged();
            Assert.IsFalse(Shows(DeepOnly), "Normal tells importance 1-6");
            Assert.IsTrue(Shows(ExpertOnly));

            yield return Pick(ProfileService.Length, "deep");
            Assert.IsTrue(Shows(DeepOnly), "a Depth pick rebinds the open card: Deep tells everything");
        }
    }
}
