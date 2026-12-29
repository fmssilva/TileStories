using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // CardMediaFilesRule: the files a card shows as media come from the fields
    // that declare InMediaSet, in the card's (MD-302, 363) SHOWN order (BlockStackBuilder), own file else the first language's, a framework stock key never; the registry refuses the flag
    // on a field that holds no file.
    [Category("Card")]
    public class CardMediaFilesRuleTests
    {
        internal static BlockInstanceData Block(string key, string kind, params (string Field, string File)[] assets)
        {
            var b = new BlockInstanceData { key = key, kind = kind };
            foreach (var (field, file) in assets) b.fields.Add(new BlockFieldValue { key = field, asset = file });
            return b;
        }

        internal static POIData Place(params BlockInstanceData[] blocks)
        {
            var poi = new POIData { id = "p", name = PlaceText.Words("North Tower") };
            poi.card.blocks.AddRange(blocks);
            return poi;
        }

        private static string[] Files(POIData place) =>
            CardMediaFilesRule.Files(place, new CardSettings(), BlockRegistry.Shared).Select(f => f.File).ToArray();

        private static BlockInstanceData Header(string key, params (string Field, string File)[] assets)
        {
            var b = Block(key, BuiltInBlocks.HeaderKind, assets);
            b.fields.Add(new BlockFieldValue { key = BlockStackBuilder.HeaderTitleField, text = new List<ScopeCell> { new ScopeCell("en", "North Tower") } });
            return b;
        }

        [Test]
        public void TheFlaggedFields_AreTheHeadersPictures_AndTheGuidesClip()
        {
            var flagged = new List<string>();
            foreach (var def in BlockRegistry.Shared.All)
                foreach (var field in def.Fields ?? new List<BlockFieldDefinition>())
                {
                    if (field.InMediaSet) flagged.Add(def.Key + "." + field.Key);
                    foreach (var sub in field.ItemFields ?? new List<BlockFieldDefinition>())
                        if (sub.InMediaSet) flagged.Add(def.Key + "." + field.Key + "." + sub.Key);
                }
            CollectionAssert.AreEquivalent(new[] { "header.image", "header.second_image" }, flagged,
                "the author's media blocks are retired: the place's other media are Média records (U-CARD-MEDIA-PREVIEW)");
        }

        [Test]
        public void ARetiredAudioGuide_IsNoMedia_TheHeaderStillIs()
        {
            var place = Place(Block("block_1", RetiredMediaBlocks.AudioGuideKind, (RetiredMediaBlocks.AudioGuideClipField, "audio/guide.mp3")),
                Header("block_2", (BuiltInBlocks.HeaderImageField, "images/front.jpg")));
            var files = CardMediaFilesRule.Files(place, new CardSettings(), BlockRegistry.Shared);
            CollectionAssert.AreEqual(new[] { "images/front.jpg" }, files.Select(f => f.File).ToArray(), "the place's audio is a Média record (R3)");
            CollectionAssert.AreEqual(new[] { MediaRecordKinds.Picture }, files.Select(f => f.Kind).ToArray());
        }

        [Test]
        public void APerLanguageField_IsOneMedia_ItsOwnFile_AndAStockKeyIsNeverThePlaces()
        {
            var header = Header("block_1");
            header.fields.Add(new BlockFieldValue
            {
                key = BuiltInBlocks.HeaderImageField, asset = "images/front_en.jpg",
                asset_by_language = new List<ScopeCell> { new ScopeCell("pt", "images/front_pt.jpg") },
            });
            var stock = Header("block_2", (BuiltInBlocks.HeaderImageField, MediaPathRule.DefaultKeyPrefix + "tiles"));
            CollectionAssert.AreEqual(new[] { "images/front_en.jpg" }, Files(Place(header, stock)), "the PT picture is the same media in another language");
        }

        [Test]
        public void AnUnflaggedFileField_IsNotMedia_AndTheRegistryRefusesTheFlagOnAWordField()
        {
            var header = Header("block_1", (BuiltInBlocks.HeaderImageField, "images/front.jpg"), (BuiltInBlocks.HeaderLoopClipField, "video/loop.mp4"));
            CollectionAssert.AreEqual(new[] { "images/front.jpg" }, Files(Place(header)), "the header's loop clip is its motion, not one of the place's media");
            BlockKindDefinition Kind(BlockFieldType type) => new BlockKindDefinition
            {
                Key = "picture_note", Family = "about", Format = CardOptions.FormatRead, IconKey = CardIconKeys.Info, DisplayName = "Note",
                Variants = new[] { "plain" }, DefaultVariant = "plain", DisplayModes = new[] { CardOptions.DisplayInline },
                Fields = new[] { new BlockFieldDefinition { Key = "picture", Type = type, InMediaSet = true } },
            };
            Assert.IsNull(BlockRegistry.Validate(Kind(BlockFieldType.Asset)));
            StringAssert.Contains("InMediaSet", BlockRegistry.Validate(Kind(BlockFieldType.LocalizedText)), "only a file field can be one of the place's media");
        }
    }
}
