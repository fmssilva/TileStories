using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // A Choice field's default (_3.1 10B-pre.1): the block's own value, else the wall's Block Library default for a LibraryDefault
    // field, else the field's own ChoiceDefault -- one read (BlockLibraryRule.Choice) shared by the card views and the Editor
    [Category("Card")]
    public class BlockLibraryDefaultsTests
    {
        private static CardSettings WallWith(string kind, string key, string value) => new()
        {
            kinds = new List<BlockKindSetting> { new() { kind = kind, field_defaults = new List<BlockFieldDefault> { new() { key = key, value = value } } } },
        };

        private const string FitKey = "fit", Rest = "rest", Sphere = "sphere", Safe = "safe";

        private static BlockKindDefinition KindWithFit(string key) => new()
        {
            Key = key, Family = "about", Format = CardOptions.FormatRead, IconKey = CardIconKeys.Info, DisplayName = key, Variants = new[] { "v" }, DefaultVariant = "v",
            DisplayModes = new[] { CardOptions.DisplayInline },
            Fields = new[] { new BlockFieldDefinition { Key = FitKey, Type = BlockFieldType.Choice, Options = new[] { Safe, Rest, Sphere }, ChoiceDefault = Safe, LibraryDefault = true } },
        };

        private static readonly BlockKindDefinition Kind = KindWithFit("k_fit"), Other = KindWithFit("k_other");
        private static readonly BlockFieldDefinition Fit = Kind.Field(FitKey);

        private static BlockFieldReader ReaderOf(string kind, string key, string value)
        {
            var block = new BlockInstanceData { key = "b", kind = kind };
            if (value != null) block.fields.Add(new BlockFieldValue { key = key, value = value });
            return new BlockFieldReader(block, new WordAt("en", "expert"));
        }

        [Test]
        public void AChoice_ReadsTheBlocksOwnValue_ThenTheLibrarysDefault_ThenTheFieldsOwn()
        {
            var wall = WallWith(Kind.Key, FitKey, Rest);
            Assert.AreEqual(Sphere, BlockLibraryRule.Choice(wall, Kind, Fit, ReaderOf(Kind.Key, FitKey, Sphere)), "the block's own value wins");
            Assert.AreEqual(Rest, BlockLibraryRule.Choice(wall, Kind, Fit, ReaderOf(Kind.Key, FitKey, null)), "no value: the wall's Block Library default");
            Assert.AreEqual(Safe, BlockLibraryRule.Choice(new CardSettings(), Kind, Fit, ReaderOf(Kind.Key, FitKey, null)), "no Library row: the field's own default");
            Assert.AreEqual(Safe, BlockLibraryRule.Choice(null, Kind, Fit, ReaderOf(Kind.Key, FitKey, null)), "no card settings at all (the gallery)");
        }

        [Test]
        public void AStaleValue_IsIgnored_AtEveryLayer_AndAnotherKindsDefault_NeverReachesThisOne()
        {
            var staleLibrary = WallWith(Kind.Key, FitKey, "box");
            Assert.AreEqual(Safe, BlockLibraryRule.Choice(staleLibrary, Kind, Fit, ReaderOf(Kind.Key, FitKey, null)), "a Library value that is no option falls through");
            var library = WallWith(Kind.Key, FitKey, Sphere);
            Assert.AreEqual(Sphere, BlockLibraryRule.Choice(library, Kind, Fit, ReaderOf(Kind.Key, FitKey, "box")), "a block value that is no option falls through");
            var otherFit = Other.Field(FitKey);
            Assert.AreEqual(Safe, BlockLibraryRule.Choice(library, Other, otherFit, ReaderOf(Other.Key, FitKey, null)), "one kind's Library default is its own: another kind keeps its own");
        }

        [Test]
        public void TheRegistry_RefusesADefaultThatIsNoOption_AndALibraryDefaultOnAFieldThatCannotHaveOne()
        {
            BlockKindDefinition KindWith(BlockFieldDefinition field) => new()
            {
                Key = "k", Family = "about", Format = CardOptions.FormatRead, IconKey = CardIconKeys.Info, DisplayName = "K", Variants = new[] { "v" }, DefaultVariant = "v",
                DisplayModes = new[] { CardOptions.DisplayInline }, Fields = new[] { field },
            };
            StringAssert.Contains("not one of its Choice options", BlockRegistry.Validate(KindWith(new BlockFieldDefinition
                { Key = "c", Type = BlockFieldType.Choice, Options = new[] { "a", "b" }, ChoiceDefault = "z" })));
            StringAssert.Contains("Block Library default", BlockRegistry.Validate(KindWith(new BlockFieldDefinition
                { Key = "c", Type = BlockFieldType.Choice, Options = new[] { "a" }, LibraryDefault = true })), "a Library default needs a field default to fall back to");
            StringAssert.Contains("not one of its Choice options", BlockRegistry.Validate(KindWith(new BlockFieldDefinition
                { Key = "t", Type = BlockFieldType.Toggle, ChoiceDefault = "a" })));
            Assert.IsNull(BlockRegistry.Validate(Kind), "a Choice with a Library default is valid");
            Assert.IsNull(BlockRegistry.Validate(BuiltInBlocks.Header));

            Assert.IsNull(BlockRegistry.Validate(KindWith(new BlockFieldDefinition { Key = "t", Type = BlockFieldType.Toggle, LibraryDefault = true })));
            Assert.IsNull(BlockRegistry.Validate(BuiltInBlocks.PlaceInAr), "Keep Model On Switch is a valid Library-default Toggle");
            StringAssert.Contains("top-level", BlockRegistry.Validate(KindWith(new BlockFieldDefinition
            {
                Key = "rows", Type = BlockFieldType.Items,
                ItemFields = new[] { new BlockFieldDefinition { Key = "t", Type = BlockFieldType.Toggle, LibraryDefault = true } },
            })), "a row's sub-field cannot take a wall-wide default");
            StringAssert.Contains("Block Library default", BlockRegistry.Validate(KindWith(new BlockFieldDefinition { Key = "n", Type = BlockFieldType.Number, LibraryDefault = true })));
        }

        private static readonly BlockFieldDefinition KeepOnSwitch = BuiltInBlocks.PlaceInAr.Field(BuiltInBlocks.PlaceInArKeepOnSwitchField);

        private static BlockFieldReader ToggleOf(bool? stored)
        {
            var block = new BlockInstanceData { key = "b", kind = BuiltInBlocks.PlaceInArKind };
            if (stored.HasValue) block.fields.Add(new BlockFieldValue { key = KeepOnSwitch.Key, flag = stored.Value });
            return new BlockFieldReader(block, new WordAt("en", "expert"));
        }

        [Test]
        public void KeepModelOnSwitch_ReadsTheBlocksOwnTick_ThenTheLibrarysDefault_ThenOff_ForBothValuesAtEveryLayer()
        {
            var kind = BuiltInBlocks.PlaceInAr;
            Assert.IsTrue(KeepOnSwitch.LibraryDefault, "precondition: the field has a Block Library row");
            var wallOn = WallWith(BuiltInBlocks.PlaceInArKind, KeepOnSwitch.Key, BlockLibraryRule.FlagTrue);
            var wallOff = WallWith(BuiltInBlocks.PlaceInArKind, KeepOnSwitch.Key, BlockLibraryRule.FlagFalse);
            Assert.IsTrue(BlockLibraryRule.Flag(wallOn, kind, KeepOnSwitch, ToggleOf(null)), "the Library says on");
            Assert.IsFalse(BlockLibraryRule.Flag(wallOff, kind, KeepOnSwitch, ToggleOf(null)), "the Library says off");
            Assert.IsFalse(BlockLibraryRule.Flag(new CardSettings(), kind, KeepOnSwitch, ToggleOf(null)), "no Library row: off, the default");
            Assert.IsFalse(BlockLibraryRule.Flag(null, kind, KeepOnSwitch, ToggleOf(null)), "no card settings at all (the gallery)");
            Assert.IsTrue(BlockLibraryRule.Flag(wallOff, kind, KeepOnSwitch, ToggleOf(true)), "ticked on the block, off in the Library: on");
            Assert.IsFalse(BlockLibraryRule.Flag(wallOn, kind, KeepOnSwitch, ToggleOf(false)), "unticked on the block, on in the Library: off");
            Assert.IsFalse(BlockLibraryRule.Flag(WallWith(BuiltInBlocks.PlaceInArKind, KeepOnSwitch.Key, "maybe"), kind, KeepOnSwitch, ToggleOf(null)), "an entry that is no true / false");
            Assert.IsFalse(BlockLibraryRule.Flag(WallWith(RetiredMediaBlocks.Model3DKind, KeepOnSwitch.Key, BlockLibraryRule.FlagTrue), kind, KeepOnSwitch, ToggleOf(null)), "another kind's default");
            Assert.IsFalse(BlockLibraryRule.FlagDefault(wallOn, kind, BuiltInBlocks.PlaceInAr.Field(BuiltInBlocks.PlaceInArLabelField)), "a field without a Library default has none");
        }
    }
}
