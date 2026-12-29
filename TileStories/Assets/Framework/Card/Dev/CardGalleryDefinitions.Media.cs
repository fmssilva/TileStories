using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The media family's gallery case: a place with its media set (md-25).
    // BestOfCase = Quick Facts, a fun fact and `count` records; `highlights` 4 stars one picture.
    public static partial class CardGalleryDefinitions
    {
        public const string MissingPicture = "gone.png";

        public const string BestOfPlace = "ribeira", BestOfTitle = "The Ribeira Palace";

        public static (POIData Poi, TileStories.Media.MediaSet Set) BestOfCase(int count = 12, int highlights = 3)
        {
            var poi = new POIData { id = BestOfPlace, name = PlaceText.Words(BestOfTitle), category = CategoryKey, hierarchy_level_key = LevelKey };
            var header = new BlockInstanceData { key = "block_1", kind = BuiltInBlocks.HeaderKind, variant = BuiltInBlocks.HeaderTextOnly };
            header.fields.Add(Text(BlockStackBuilder.HeaderTitleField, BestOfTitle));
            poi.card.blocks.Add(header);
            var facts = Facts(BuiltInBlocks.QuickFacts.DefaultVariant, new[] { ("Built", "1500"), ("Lost", "1755") });
            facts.key = "block_2";
            poi.card.blocks.Add(facts);
            var fun = FunFacts(BuiltInBlocks.FunFact.DefaultVariant, new[] { "The palace had its own opera house, opened in March 1755." });
            fun.key = "block_3";
            poi.card.blocks.Add(fun);
            var records = new List<MediaRecord>();
            for (int i = 0; i < 3; i++)
                records.Add(new MediaRecord { id = "m_anim_" + i, kind = MediaRecordKinds.Animation, file = "wide.png", preview = new MediaPreview { image = "wide.png" } });
            records.Add(new MediaRecord { id = "m_model", kind = MediaRecordKinds.Model, file = "model.glb", preview = new MediaPreview { image = "three.png" } });
            records.Add(new MediaRecord { id = "m_pano", kind = MediaRecordKinds.Panorama, file = "four.png" });
            string[] pictures = { "one.png", "two.png", "then.png", "now.png", "before.png", "after.png", "detail.png" };
            for (int i = 0; records.Count < count; i++)
                records.Add(new MediaRecord { id = "m_pic_" + i, kind = MediaRecordKinds.Picture, file = pictures[i % pictures.Length], highlight = highlights >= 4 && i == 0 });
            return (poi, new TileStories.Media.MediaSet(TileStories.Media.MediaSet.PlacePrefix + BestOfPlace, records));
        }
    }
}
