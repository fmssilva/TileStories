using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Format facet: every kind says HOW a visitor takes it in.
    // one of a FIXED list of six, (_3.2 step 2, section 2.4) because formats are universal while families are a wall's vocabulary. What this fixture pins: every kind the framework
    // AND the app register declares a valid one, the kinds the guide names carry the format it names, and the static Validate
    [Category("Card")]
    public class KindFormatTests
    {
        private sealed class PlainView : IBlockView
        {
            public VisualElement Root { get; } = new();
            public void Bind(BlockInstanceData instance, BlockBindContext context) { }
            public void Unbind() { }
        }

        private static BlockKindDefinition Kind(string format) => new()
        {
            Key = "probe", Family = BuiltInFamilies.About, Format = format, IconKey = CardIconKeys.Info, DisplayName = "Probe", Variants = new[] { "plain" },
            DefaultVariant = "plain", DisplayModes = new[] { CardOptions.DisplayInline },
        };

        [Test]
        public void EveryRegisteredKind_TheFrameworksAndTheApps_DeclaresOneOfTheSixFormats()
        {
            var shared = BlockRegistry.Shared;
            Assert.IsTrue(shared.TryGet("size_comparison", out _), "precondition: the LivingRoom app's kind is registered in Edit Mode, so the app is covered too");
            Assert.GreaterOrEqual(shared.All.Count, 28, "precondition: the 27 framework kinds and the app's");
            foreach (var kind in shared.All)
                CollectionAssert.Contains(CardOptions.Formats, kind.Format, kind.Key + " declares a format of the fixed list");
        }

        [TestCase(BuiltInBlocks.PlaceInArKind, CardOptions.FormatModel)]
        [TestCase(BuiltInBlocks.RichTextKind, CardOptions.FormatRead)]
        [TestCase(BuiltInBlocks.MediaPreviewKind, CardOptions.FormatLook)]
        [TestCase(BuiltInBlocks.KnowledgeCheckKind, CardOptions.FormatInteract)]
        public void TheKindsTheGuideNames_CarryTheFormatItNames(string kind, string format)
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet(kind, out var definition), kind + " is registered");
            Assert.AreEqual(format, definition.Format);
        }

        [Test]
        public void EveryFormatOfTheList_ButListen_IsUsedByAtLeastOneFrameworkKind()
        {
            var registry = new BlockRegistry();
            BuiltInBlocks.Register(registry);
            Assert.IsFalse(registry.All.Any(k => k.Format == CardOptions.FormatListen), "no framework kind listens: the place's audio is Média's (R3), the format stays for an app kind");
            foreach (string format in CardOptions.Formats.Where(f => f != CardOptions.FormatListen))
                Assert.IsTrue(registry.All.Any(k => k.Format == format), "some framework kind is '" + format + "'");
        }

        [Test]
        public void Validate_RefusesAMissingFormat()
        {
            foreach (string missing in new[] { null, "", "  " })
                StringAssert.Contains("no format", BlockRegistry.Validate(Kind(missing)), "'" + missing + "' is no format");
        }

        [Test]
        public void Validate_RefusesAnUnknownFormat_NamingItAndTheList_AndRegisterRefusesTheKind()
        {
            string problem = BlockRegistry.Validate(Kind("video"));
            StringAssert.Contains("'video'", problem, "names the typo (video is a kind, watch is the format)");
            StringAssert.Contains(string.Join(", ", CardOptions.Formats), problem, "and says what it may be");

            var registry = new BlockRegistry();
            registry.RegisterFamily(new FamilyDefinition { Key = BuiltInFamilies.About, Order = 10, LabelKey = CardStrings.Keys.FamilyAbout });
            Assert.Throws<System.ArgumentException>(() => registry.Register(Kind("Read"), () => new PlainView()), "formats are matched exactly");
            CollectionAssert.IsEmpty(registry.All, "the refused kind left nothing behind");

            Assert.IsNull(BlockRegistry.Validate(Kind(CardOptions.FormatRead)), "the same kind with a real format is a valid shape");
        }
    }
}
