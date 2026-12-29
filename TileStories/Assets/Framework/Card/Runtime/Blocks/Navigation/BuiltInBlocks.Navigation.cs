using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The navigation family: blocks in the card's flow that move inside it.
    // Part of BuiltInBlocks; never a navigation target itself (In Nav off); a point authors one in Card Content.
    public static partial class BuiltInBlocks
    {
        public const string NavContentsKind = "nav_contents";
        public const string NavContentsList = "list";
        public const string NavContentsRowsField = "rows";
        public const string NavContentsSectionsFirst = "sections_first";
        public const string NavContentsEveryBlock = "every_block";

        public static readonly BlockKindDefinition NavContents = new()
        {
            Key = NavContentsKind,
            IconKey = CardIconKeys.Sources,
            Family = BuiltInFamilies.Navigation,
            Format = CardOptions.FormatInteract,
            LabelKey = CardStrings.Keys.KindNavContents,
            DisplayName = "Contents",
            Help = "A list of the card's blocks, the way a book's contents lists its chapters: under each section's name a row per block -- its " +
                   "heading, how many minutes it takes (its Reading Time) and a tick " +
                   "once the visitor has had that block in view on this device. A tap moves the card to that block. It suits a long card a " +
                   "visitor reads in several visits: the ticks show what is left. It lists blocks, not sections, so a card whose blocks all " +
                   "belong to one family still gets it. Detail Card > Card Container > Test > Reset Saved Card State clears the ticks on " +
                   "this computer.",
            Variants = new[] { NavContentsList },
            DefaultVariant = NavContentsList,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            OffersReadingTime = false,
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = NavContentsRowsField, Type = BlockFieldType.Choice, Label = "Rows",
                    Options = new[] { NavContentsSectionsFirst, NavContentsEveryBlock },
                    OptionLabels = new[] { "Sections First", "Every Block" },
                    ChoiceDefault = NavContentsSectionsFirst,
                    LibraryDefault = true,
                    Help = "Sections First (the default): the list shows each section's name with how many of its blocks were read; a tap on a " +
                           "name opens its rows under it, and another tap folds them away -- a long card's contents stays short until the " +
                           "visitor asks for more. Every Block: every row shows under its section's name at once.",
                },
            },
        };
    }
}
