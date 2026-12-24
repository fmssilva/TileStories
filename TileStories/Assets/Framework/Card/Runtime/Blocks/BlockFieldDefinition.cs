// A block field's schema: how its value is stored and drawn.
// BlockFieldType says the storage (_3.1 section 5.3); BlockFieldDefinition is what the view, the Editor drawer and the validator read.
// A choice may carry Renamed (old stored value -> current), read through Current() so old data converts on load (U-KIT-SEP-1).
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Card
{
    public enum BlockFieldType
    {
        LocalizedText,
        LocalizedLongText,
        Number,
        Toggle,
        Choice,
        Asset,
        Items,
        PoiRef,
        Color,
        Url,
        Time,
        BlockRef,
        Elements,
    }

    public sealed class BlockFieldDefinition
    {
        public string Key;
        public BlockFieldType Type;
        public string Label;
        public bool Required;
        public string Help;
        public IReadOnlyList<string> Options;
        public IReadOnlyList<string> OptionLabels;
        public string ChoiceDefault;
        public IReadOnlyDictionary<string, string> Renamed;
        public bool LibraryDefault;
        public string KitField;
        public IReadOnlyList<BlockFieldDefinition> ItemFields;
        public MediaKind Media;
        public bool PerLanguage;
        public bool InMediaSet;
        public float NumberMin;
        public float NumberMax = 1f;
        public float NumberDefault;
        public FieldShownWhen ShownWhen;
        public bool BlankIsFine;

        public string Current(string stored) => stored != null && Renamed != null && Renamed.TryGetValue(stored, out string now) ? now : stored;
    }
}
