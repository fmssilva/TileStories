using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    // Typed reads of one block's fields (_3.1 section 3), its words at one language and audience (WordAt). A text field is word
    // cells: the visitor reads the cell of their language and audience (WordCellRule.For), and nothing when it is empty -- no other
    // language stands in (M2a3: a block whose required text is empty there is left out, BlockStackBuilder). A missing field reads as
    // empty.
    public sealed class BlockFieldReader
    {
        private readonly BlockInstanceData _instance;
        private readonly WordAt _at;

        public BlockFieldReader(BlockInstanceData instance, WordAt at)
        {
            _instance = instance;
            _at = at;
        }

        public string Text(string key) => _at.Of(Find(key)?.text);
        public float Number(string key) => Find(key)?.number ?? 0f;
        // A Number field, or its definition's default while none is stored, kept inside the definition's range
        public float Number(BlockFieldDefinition field)
        {
            var value = Find(field.Key);
            return value == null ? field.NumberDefault : Mathf.Clamp(value.number, field.NumberMin, field.NumberMax);
        }
        public bool Flag(string key) => Find(key)?.flag ?? false;
        public string Value(string key) => Find(key)?.value ?? "";
        // Whether this field was ever written (a Number or Toggle that was never set reads its default: not stored)
        public bool Stored(string key) => Find(key) != null;
        // A Url field's link when WebLinkRule opens it, else ""
        public string OpenableUrl(string key) => WebLinkRule.Openable(Value(key));
        // An Asset field's file in the visitor's language: its own file for that language, else the file for every language
        public string Asset(string key)
        {
            var value = Find(key);
            return value == null ? "" : AssetFor(value.asset_by_language, value.asset, _at.Lang);
        }
        // An image field's path when MediaPathRule accepts it, else "" (the view shows its "unavailable" state)
        public string ValidAsset(string key, MediaKind kind) => MediaPathRule.IsValid(Asset(key), kind) ? Asset(key).Trim() : "";
        public IReadOnlyList<BlockItemData> Items(string key) => (IReadOnlyList<BlockItemData>)Find(key)?.items ?? System.Array.Empty<BlockItemData>();

        // A text sub-field of one Items row, at this reader's language and audience
        public string ItemText(BlockItemData item, string key) => _at.Of(FindItemField(item, key)?.text);

        // The Choice value of one Items row's sub-field ("" when there is none)
        public string ItemValue(BlockItemData item, string key) => FindItemField(item, key)?.value ?? "";

        // The Asset of one Items row's sub-field when MediaPathRule accepts it, else ""
        public string ItemValidAsset(BlockItemData item, string key, MediaKind kind)
        {
            var value = FindItemField(item, key);
            string path = value == null ? "" : AssetFor(value.asset_by_language, value.asset, _at.Lang);
            return MediaPathRule.IsValid(path, kind) ? path.Trim() : "";
        }

        // language's own file (its cell "<lang>") -> the file for every language. Never another language's file: a Portuguese
        // narration is not a fallback for an English card, the shared file is
        public static string AssetFor(List<ScopeCell> byLanguage, string shared, string language) =>
            WordAt.OwnCell(byLanguage, language) ?? shared ?? "";

        // The Toggle of one Items row's sub-field
        public bool ItemFlag(BlockItemData item, string key) => FindItemField(item, key)?.flag ?? false;
        // A Number sub-field of one row, or its definition's default while none is stored, kept inside the definition's range
        // (static: the Editor's slider shows the same value)
        public static float ItemNumber(BlockItemData item, BlockFieldDefinition sub)
        {
            var value = FindItemField(item, sub.Key);
            return value == null ? sub.NumberDefault : Mathf.Clamp(value.number, sub.NumberMin, sub.NumberMax);
        }

        // The colour of one Items row's Color sub-field; false when it is empty or not a colour (TryParseColor)
        public bool ItemColor(BlockItemData item, string key, out Color color) => TryParseColor(FindItemField(item, key)?.value, out color);

        // The seconds of one Items row's Time sub-field; false when it is empty or not a time (TimeCodeRule)
        public bool ItemTime(BlockItemData item, string key, out float seconds) => TimeCodeRule.TryParse(FindItemField(item, key)?.value, out seconds);

        // Whether the field holds anything a visitor would see, in some language (the author's view: a required field that fails this
        // hides the block, with a warning; WordsAt is the visitor's)
        public static bool HasContent(BlockFieldValue value, BlockFieldType type)
        {
            if (value == null) return false;
            switch (type)
            {
                case BlockFieldType.LocalizedText:
                case BlockFieldType.LocalizedLongText:
                    return WordAt.Any(value.text);
                case BlockFieldType.Choice:
                case BlockFieldType.PoiRef:
                case BlockFieldType.BlockRef:
                    return !string.IsNullOrWhiteSpace(value.value);
                case BlockFieldType.Color:
                    return TryParseColor(value.value, out _);
                case BlockFieldType.Url:
                    return WebLinkRule.IsOpenable(value.value);
                case BlockFieldType.Time:
                    return TimeCodeRule.IsValid(value.value);
                case BlockFieldType.Asset:
                    return !string.IsNullOrWhiteSpace(value.asset);
                case BlockFieldType.Items:
                case BlockFieldType.Elements:
                    return value.items != null && value.items.Count > 0;
                default:
                    return true; // a number or a toggle always has a value
            }
        }

        // Whether one Items row is complete: every sub-field its definition marks Required holds something a visitor
        // would see (a Color: a real colour; a Time: a time TimeCodeRule reads; an Asset: a path MediaPathRule accepts). An incomplete row is not shown; a required Items field with no complete
        // row hides the block (BlockStackBuilder, NoCompleteRow). A row of a field with no required sub-field is complete.
        // `at`: the visitor's words (a required text sub-field must have words in their cell); null = the author's view (in some
        // language)
        public static bool ItemIsComplete(BlockItemData item, IReadOnlyList<BlockFieldDefinition> itemFields, WordAt? at = null)
        {
            if (item == null) return false;
            if (itemFields == null) return true;
            foreach (var sub in itemFields)
            {
                if (!sub.Required) continue;
                var value = FindItemField(item, sub.Key);
                if (!HasItemContent(value, sub)) return false;
                if (at.HasValue && IsText(sub.Type) && !at.Value.Has(value.text)) return false;
            }
            return true;
        }

        // A text field (word cells)
        public static bool IsText(BlockFieldType type) => type == BlockFieldType.LocalizedText || type == BlockFieldType.LocalizedLongText;

        // A field's words at the visitor's language and audience: a text field holds words in that cell (any other field: true)
        public static bool WordsAt(BlockFieldValue value, BlockFieldType type, WordAt at) => !IsText(type) || (value != null && at.Has(value.text));

        // Same as HasContent, for one sub-field of an Items row
        public static bool HasItemContent(BlockItemFieldValue value, BlockFieldDefinition sub)
        {
            if (value == null) return false;
            switch (sub.Type)
            {
                case BlockFieldType.LocalizedText:
                case BlockFieldType.LocalizedLongText:
                    return WordAt.Any(value.text);
                case BlockFieldType.Choice:
                case BlockFieldType.PoiRef:
                case BlockFieldType.BlockRef:
                    return !string.IsNullOrWhiteSpace(value.value);
                case BlockFieldType.Color:
                    return TryParseColor(value.value, out _);
                case BlockFieldType.Url:
                    return WebLinkRule.IsOpenable(value.value);
                case BlockFieldType.Time:
                    return TimeCodeRule.IsValid(value.value);
                case BlockFieldType.Asset:
                    return MediaPathRule.IsValid(value.asset, sub.Media);
                default:
                    return true;
            }
        }

        // A content colour as the config stores it: "#RRGGBB" or "#RGB" (hex digits, either case, surrounding spaces
        // ignored). Stricter than ColorUtility on purpose: no colour names, no alpha -- one written form the Editor can
        // show and the card can trust.
        public static bool TryParseColor(string hex, out Color color)
        {
            color = default;
            if (string.IsNullOrWhiteSpace(hex)) return false;
            string h = hex.Trim();
            if ((h.Length != 4 && h.Length != 7) || h[0] != '#') return false;
            for (int i = 1; i < h.Length; i++)
                if (!System.Uri.IsHexDigit(h[i])) return false;
            return ColorUtility.TryParseHtmlString(h, out color);
        }

        private BlockFieldValue Find(string key)
        {
            var fields = _instance?.fields;
            if (fields == null) return null;
            for (int i = 0; i < fields.Count; i++)
                if (fields[i] != null && fields[i].key == key) return fields[i];
            return null;
        }

        private static BlockItemFieldValue FindItemField(BlockItemData item, string key)
        {
            var fields = item?.fields;
            if (fields == null) return null;
            for (int i = 0; i < fields.Count; i++)
                if (fields[i] != null && fields[i].key == key) return fields[i];
            return null;
        }
    }
}
