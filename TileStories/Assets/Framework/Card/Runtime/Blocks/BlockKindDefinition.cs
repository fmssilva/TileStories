using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Card
{
    // One block kind (_3.1 section 3): its key, family, variants, fields and allowed display modes. The ONE
    // description of a kind -- the runtime view, the Editor field drawer and the validator all read it, so a
    // kind registered by an app is drawn and checked exactly like a built-in one.
    public sealed class BlockKindDefinition
    {
        public string Key;
        public string Family;
        public string Format;
        public IReadOnlyList<string> Needs;
        public string IconKey;
        public string LabelKey;
        public string OpenWordsKey;
        public string DisplayName;
        public string Help;
        public IReadOnlyList<string> Variants;
        public string DefaultVariant;
        public IReadOnlyList<BlockFieldDefinition> Fields
        {
            get => _fields ??= WithCommonFields(_ownFields);
            set { _ownFields = value; _fields = null; }
        }
        private IReadOnlyList<BlockFieldDefinition> _ownFields;
        private IReadOnlyList<BlockFieldDefinition> _fields;

        public IReadOnlyList<BlockFieldDefinition> OwnFields => _ownFields ?? System.Array.Empty<BlockFieldDefinition>();

        public string ClipLengthField;

        public bool OffersReadingTime = true;

        public bool OffersOwnFullView;

        public IReadOnlyList<string> DisplayModes;
        public string DefaultHeadingKey;
        public bool OwnLabel;
        public bool CardAdds;
        public System.Func<POIData, BlockInstanceData, string, IReadOnlyList<POIData>, bool> ShowsFor;
        public string NotShownForPoiNote;
        public IReadOnlyList<string> FooterVariants;

        public string ShowAfterViewedField;

        public const string HeadingField = "heading";

        public const string MinutesField = "minutes";

        public static readonly BlockFieldDefinition HeadingDefinition = new()
        {
            Key = HeadingField, Type = BlockFieldType.LocalizedText, Label = "Heading",
            Help = "A short title the card shows above this block (Before the earthquake, How it was made). Empty: no title -- or, " +
                   "for a kind that has one, its own default title (Detail Card > Card Texts).",
        };

        public static readonly BlockFieldDefinition MinutesDefinition = new()
        {
            Key = MinutesField, Type = BlockFieldType.Number, Label = "Reading Time", NumberMin = 0f, NumberMax = 60f, NumberDefault = 0f,
            Help = "About how many minutes this block takes to read or to do, shown beside it in a contents list (the Contents block). " +
                   "0 (the default): no time is shown for it. Audio and video blocks need none: the list shows their clip's own length.",
        };

        public IReadOnlyList<BlockFieldDefinition> CommonFieldsOf() =>
            OffersReadingTime && ClipLengthField == null ? new[] { HeadingDefinition, MinutesDefinition } : new[] { HeadingDefinition };

        public static readonly IReadOnlyList<string> CommonFieldKeys = new[] { HeadingField, MinutesField };

        private IReadOnlyList<BlockFieldDefinition> WithCommonFields(IReadOnlyList<BlockFieldDefinition> own)
        {
            var all = new List<BlockFieldDefinition>(CommonFieldsOf());
            if (own != null) all.AddRange(own);
            if (BlockSurfaces.Composes(this)) all.AddRange(BlockSurfaces.Definitions);
            return all;
        }

        public bool IsFooter(string variant) => FooterVariants != null && variant != null && ContainsString(FooterVariants, variant);

        public bool HasVariant(string variant) => Variants != null && variant != null && ContainsString(Variants, variant);

        public BlockFieldDefinition Field(string key)
        {
            if (Fields == null) return null;
            for (int i = 0; i < Fields.Count; i++)
                if (Fields[i].Key == key) return Fields[i];
            return null;
        }

        private static bool ContainsString(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == value) return true;
            return false;
        }
    }
}
