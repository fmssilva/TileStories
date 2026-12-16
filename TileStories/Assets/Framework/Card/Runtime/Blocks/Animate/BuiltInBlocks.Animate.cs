// The Animate family's one kind: the place's animations as a list (MD-575); its page comes with AnimatePage.
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static partial class BuiltInBlocks
    {
        public const string AnimateKind = "animate";
        public const string AnimateList = "list";
        public const string AnimateFilterField = "filter";
        public const string AnimateViewField = "view";
        public static string[] AnimateFilterOptions => new[] { "by_group", "chips", "list_map" };
        public static string[] AnimateFilterLabels => new[] { "By group", "Chips", "List / Map" };
        public static string[] AnimateViewOptions => new[] { "list", "grid" };
        public static string[] AnimateViewLabels => new[] { "List", "Grid" };

        public static readonly BlockKindDefinition Animate = new()
        {
            Key = AnimateKind,
            IconKey = CardIconKeys.Animate,
            Family = BuiltInFamilies.Animate,
            Format = CardOptions.FormatWatch,
            LabelKey = CardStrings.Keys.KindAnimate,
            DisplayName = "Animate",
            Help = "The place's animations, as one list: the wall coming alive, pictures and models that move. A tap plays one. Its filter " +
                   "and view follow the media kit unless set here.",
            Variants = new[] { AnimateList },
            DefaultVariant = AnimateList,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            ShowsFor = (_, _, _, _) => false,
            NotShownForPoiNote = "the Animate section is not drawn yet: it comes with the Animate page, so no card shows this block and the bar has no Animate.",
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = AnimateFilterField, Type = BlockFieldType.Choice, Label = "Filter", KitField = "animate.filter",
                    Options = AnimateFilterOptions, OptionLabels = AnimateFilterLabels,
                    Help = "How the visitor narrows the list: by group, with chips, or a list beside a map. Empty: as the media kit " +
                           "(App > Media kit > Animate > Filter).",
                },
                new BlockFieldDefinition
                {
                    Key = AnimateViewField, Type = BlockFieldType.Choice, Label = "View", KitField = "animate.view",
                    Options = AnimateViewOptions, OptionLabels = AnimateViewLabels,
                    Help = "The animations as a list or a grid. Empty: as the media kit (App > Media kit > Animate > View).",
                },
            },
        };
    }
}
