// The media family's one kind: Média's preview of the place's set (MD-244).
// Only the card adds it (BlockStackBuilder.AddMedia): best_of (MD-676), strip (a poor place, MD-142), wow (ly_best_c2); no author fields.
using TileStories.Data;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Card
{
    public static partial class BuiltInBlocks
    {
        public const string MediaPreviewKind = "media_preview";
        public const string MediaPreviewBestOf = MediaHighlightsRule.BestOf, MediaPreviewStrip = MediaHighlightsRule.Strip, MediaPreviewWow = "wow";
        public static string[] CaptionsStartOptions => new[] { "on", "off" };
        public static string[] CaptionsStartLabels => new[] { "On", "Off" };
        private const string PictureHelp = "A PNG or JPG inside the wall's Media Folder (Detail Card > Card Container).";

        public static readonly BlockKindDefinition MediaPreview = new()
        {
            Key = MediaPreviewKind,
            IconKey = CardIconKeys.Picture,
            Family = BuiltInFamilies.Media,
            Format = CardOptions.FormatLook,
            LabelKey = CardStrings.Keys.FamilyMedia,
            DisplayName = "Media preview",
            Help = "The place's media as the card shows them: the Best of after the facts, a strip on a place with few media, and at " +
                   "most one wow block. The card adds it from the place's media (Places > a place > Media > Media blocks on the card); " +
                   "a tile opens its item page, the rest of the block opens the gallery.",
            CardAdds = true,
            Variants = new[] { MediaPreviewBestOf, MediaPreviewStrip, MediaPreviewWow },
            DefaultVariant = MediaPreviewBestOf,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            OffersReadingTime = false,
            Fields = new BlockFieldDefinition[0],
        };
    }
}
