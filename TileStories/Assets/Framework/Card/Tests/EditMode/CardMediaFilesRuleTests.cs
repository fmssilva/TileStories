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
    // CardMediaFilesRule (MD-302, 363): the files a card shows as media come from the fields that declare InMediaSet, in the card's
    // SHOWN order (BlockStackBuilder), own file else the first language's, a framework stock key never; the registry refuses the flag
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

        [Test]
        public void TheFlaggedFields_AreTheTenDecided_EachAFileField()
        {
            var flagged = new List<string>();
            foreach (var def in BlockRegistry.Shared.All)
                foreach (var field in def.Fields ?? new List<BlockFieldDefinition>())
                {
                    if (field.InMediaSet) flagged.Add(def.Key + "." + field.Key);
                    foreach (var sub in field.ItemFields ?? new List<BlockFieldDefinition>())
                        if (sub.InMediaSet) flagged.Add(def.Key + "." + field.Key + "." + sub.Key);
                }
            CollectionAssert.AreEquivalent(new[]
            {
                "header.image", "header.second_image", "gallery.pictures.image", "before_after.before", "hotspot_image.image",
                "zoom_image.image", "video.clip", "model_3d.model", "panorama_360.panorama", "audio_guide.clip",
            }, flagged);
        }

        [Test]
        public void TheShownOrder_NotTheRawOrder_AndKindsFromTheField()
        {
            var place = Place(Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/guide.mp3")),
                Block("block_2", BuiltInBlocks.ZoomImageKind, (BuiltInBlocks.ZoomImageImageField, "images/detail.jpg")));
            var shown = BlockStackBuilder.Build(place, new CardSettings(), BlockRegistry.Shared).Entries.Select(e => e.Instance.key).ToList();
            Assert.Less(shown.IndexOf("block_2"), shown.IndexOf("block_1"), "precondition: Media (30) shows before Guides (40)");
            var files = CardMediaFilesRule.Files(place, new CardSettings(), BlockRegistry.Shared);
            CollectionAssert.AreEqual(new[] { "images/detail.jpg", "audio/guide.mp3" }, files.Select(f => f.File).ToArray());
            CollectionAssert.AreEqual(new[] { MediaRecordKinds.Picture, MediaRecordKinds.Audio }, files.Select(f => f.Kind).ToArray());
        }

        [Test]
        public void APerLanguageField_IsOneMedia_ItsOwnFile_AndAStockKeyIsNeverThePlaces()
        {
            var audio = Block("block_1", BuiltInBlocks.AudioGuideKind);
            audio.fields.Add(new BlockFieldValue
            {
                key = BuiltInBlocks.AudioGuideClipField, asset = "audio/guide_en.mp3",
                asset_by_language = new List<ScopeCell> { new ScopeCell("pt", "audio/guide_pt.mp3") },
            });
            var stock = Block("block_2", BuiltInBlocks.ZoomImageKind, (BuiltInBlocks.ZoomImageImageField, MediaPathRule.DefaultKeyPrefix + "tiles"));
            CollectionAssert.AreEqual(new[] { "audio/guide_en.mp3" }, Files(Place(audio, stock)), "the PT narration is the same media in another language");
        }

        [Test]
        public void AnUnflaggedFileField_IsNotMedia_AndTheRegistryRefusesTheFlagOnAWordField()
        {
            var ba = Block("block_1", "before_after", ("before", "images/then.jpg"), ("after", "images/now.jpg"));
            CollectionAssert.AreEqual(new[] { "images/then.jpg" }, Files(Place(ba)), "the after picture is the wall today, not one of the place's media");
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
