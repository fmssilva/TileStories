using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

// Reading Time: the common `minutes` field, which kinds carry it.
// and what Validate refuses.
namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class ReadingTimeRuleTests
    {
        private static BlockInstanceData WithMinutes(float? minutes)
        {
            var block = new BlockInstanceData { key = "block_1", kind = BuiltInBlocks.RichTextKind, fields = new List<BlockFieldValue>() };
            if (minutes.HasValue) block.fields.Add(new BlockFieldValue { key = BlockKindDefinition.MinutesField, number = minutes.Value });
            return block;
        }

        [Test]
        public void AKindWithTheField_ShowsWhatWasTyped_InWholeMinutes_AndNothingWhileUnsetOrZero()
        {
            var kind = BuiltInBlocks.RichText;
            Assert.AreEqual(4, ReadingTimeRule.Minutes(kind, WithMinutes(4f), new WordAt("en", "expert")));
            Assert.AreEqual(3, ReadingTimeRule.Minutes(kind, WithMinutes(2.6f), new WordAt("en", "expert")), "a dragged slider's 2.6 reads as 3 whole minutes");
            Assert.AreEqual(0, ReadingTimeRule.Minutes(kind, WithMinutes(0f), new WordAt("en", "expert")), "0 = not given");
            Assert.AreEqual(0, ReadingTimeRule.Minutes(kind, WithMinutes(null), new WordAt("en", "expert")), "never set: the field's default, 0 = no time");
            Assert.AreEqual(BlockKindDefinition.MinutesDefinition.NumberMax, ReadingTimeRule.Minutes(kind, WithMinutes(500f), new WordAt("en", "expert")),
                "a hand-edited 500 is kept inside the field's range");
            Assert.AreEqual(4, ReadingTimeRule.Minutes(kind, WithMinutes(4f), new WordAt("en", "expert")), "its typed 4");
            Assert.AreEqual(0, ReadingTimeRule.Minutes(kind, WithMinutes(null), new WordAt("en", "expert")), "nothing typed: no time");
        }

        [Test]
        public void AKindWithNeither_ShowsNoTime()
        {
            Assert.AreEqual(0, ReadingTimeRule.Minutes(BuiltInBlocks.Header, WithMinutes(5f), new WordAt("en", "expert")), "the title block carries no Reading Time");
            Assert.AreEqual(0, ReadingTimeRule.Minutes(BuiltInBlocks.NavContents, WithMinutes(5f), new WordAt("en", "expert")), "a nav block neither");
            Assert.AreEqual(0, ReadingTimeRule.Minutes(null, WithMinutes(5f), new WordAt("en", "expert")));
            Assert.AreEqual(0, ReadingTimeRule.Minutes(BuiltInBlocks.RichText, null, new WordAt("en", "expert")));
        }

        [Test]
        public void EveryRegisteredKind_CarriesTheHeading_AndReadingTimeUnlessItIsNeverAContentsRow()
        {
            var none = new List<string>();
            foreach (var kind in BlockRegistry.Shared.All)
            {
                Assert.AreEqual(BlockKindDefinition.HeadingField, kind.Fields[0].Key, kind.Key + ": the heading stays the first field");
                bool carries = kind.Field(BlockKindDefinition.MinutesField) != null;
                if (!carries) none.Add(kind.Key);
                Assert.AreEqual(kind.OffersReadingTime, carries, kind.Key);
                if (carries) Assert.AreSame(BlockKindDefinition.MinutesDefinition, kind.Fields[1], kind.Key + ": Reading Time right after the heading");
            }
            CollectionAssert.AreEquivalent(new[]
            {
                BuiltInBlocks.HeaderKind, BuiltInBlocks.NavContentsKind, BuiltInBlocks.MediaPreviewKind,
            }, none,
                "the kinds that are never a row of a contents list");
        }

        [Test]
        public void ReadingTime_IsOptional_AWholeNumberSliderFromZero_NeverRequired()
        {
            var field = BlockKindDefinition.MinutesDefinition;
            Assert.AreEqual(BlockFieldType.Number, field.Type);
            Assert.IsFalse(field.Required, "an empty Reading Time never hides a block");
            Assert.AreEqual(0f, field.NumberMin);
            Assert.AreEqual(0f, field.NumberDefault, "unset = 0 = no time shown");
            Assert.AreEqual("Reading Time", field.Label);
        }

        private static BlockKindDefinition AppKind(bool readingTime, params BlockFieldDefinition[] own) => new()
        {
            Key = "app_kind", Family = BuiltInFamilies.About, Format = CardOptions.FormatRead, IconKey = CardIconKeys.Info, Variants = new[] { "a" }, DefaultVariant = "a",
            DisplayModes = new[] { CardOptions.DisplayInline }, OffersReadingTime = readingTime, Fields = own,
        };

        [Test]
        public void Validate_RefusesAKindsOwnFieldUnderACommonKey_EvenOnAKindThatCarriesNoReadingTime()
        {
            var ownMinutes = new BlockFieldDefinition { Key = BlockKindDefinition.MinutesField, Type = BlockFieldType.Number, Label = "Minutes" };
            var words = new BlockFieldDefinition { Key = "words", Type = BlockFieldType.LocalizedText, Label = "Words" };
            Assert.IsNotNull(BlockRegistry.Validate(AppKind(true, ownMinutes)), "two fields keyed 'minutes' on a kind that carries it");
            StringAssert.Contains("'minutes'", BlockRegistry.Validate(AppKind(false, words, ownMinutes)),
                "a kind with no common Reading Time, but its own 'minutes' would still read as one to every reader");
            Assert.IsNull(BlockRegistry.Validate(AppKind(false, words)));
        }
    }
}
