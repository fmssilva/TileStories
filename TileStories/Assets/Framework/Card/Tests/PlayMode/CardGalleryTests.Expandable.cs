using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Tests
{
    // Phase A of _3.2 step 12: EVERY kind the framework ships, compact and opened (CardGalleryChecks.AssertCompactAndExpanded), walked from
    // the catalogue itself -- BuiltInBlocks registered into a fresh registry -- never from a hand-made list, so the day a kind is added it is
    // walked too. Its block is the kind's first gallery entry drawn in the scroll (a pinned or footer look is drawn whole, never as a row);
    public partial class CardGalleryTests
    {
        private static string[] FrameworkKinds()
        {
            var catalogue = new BlockRegistry();
            BuiltInBlocks.Register(catalogue);
            return catalogue.All.Where(k => k.Key != BuiltInBlocks.HeaderKind && !k.CardAdds && !NotDrawnYet.ContainsKey(k.Key)).Select(k => k.Key).ToArray();
        }

        private static readonly System.Collections.Generic.Dictionary<string, string> NotDrawnYet = new()
        {
            [BuiltInBlocks.AnimateKind] = "U-MD9b part 2 draws it (AnimatePage)",
        };

        private static string[] NotDrawnYetKinds() => NotDrawnYet.Keys.ToArray();

        [Test]
        public void NotDrawnYet_StillShowsOnNoCard([ValueSource(nameof(NotDrawnYetKinds))] string kind)
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet(kind, out var definition), "precondition: " + kind + " is registered");
            var entry = EntryForKind(kind);
            Assert.IsNotNull(definition.ShowsFor, kind + ": not drawn yet means a ShowsFor that keeps it off (" + NotDrawnYet[kind] + ")");
            Assert.IsFalse(definition.ShowsFor(new POIData(), entry.Block, entry.Variant, new System.Collections.Generic.List<POIData>()),
                kind + " shows now: take it off NotDrawnYet so the compact-row walk covers it (" + NotDrawnYet[kind] + ")");
        }

        private static CardGalleryDefinitions.Entry EntryForKind(string kind)
        {
            BlockRegistry.Shared.TryGet(kind, out var definition);
            foreach (var e in CardGalleryDefinitions.All)
                if (!e.IsHeader && e.Kind == kind && !definition.IsFooter(e.Variant)) return e;
            var block = new BlockInstanceData { key = "block_2", kind = kind };
            block.fields.Add(new BlockFieldValue
            {
                key = BlockKindDefinition.HeadingField,
                text = new System.Collections.Generic.List<ScopeCell> { new ScopeCell("en", CardGalleryDefinitions.HeadingFor(kind)) },
            });
            return new CardGalleryDefinitions.Entry(kind, definition.DefaultVariant, "heading_only", block);
        }

        [UnityTest]
        public IEnumerator EveryKind_IsACompactRow_ThatARealTapOpensAndCloses([ValueSource(nameof(FrameworkKinds))] string kind)
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet(kind, out var definition), "precondition: " + kind + " is registered on the running card");
            CollectionAssert.Contains(definition.DisplayModes, CardOptions.DisplayExpandable, kind + " offers Expandable");
            yield return CardGalleryChecks.AssertCompactAndExpanded(_harness, EntryForKind(kind), "Card_Expandable_" + kind);
        }
    }
}
