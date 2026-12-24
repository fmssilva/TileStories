// The card's separators by name: one TsDivider form each.
// Sections: none + the five forms (hairline, ornament, azulejo, mosaic, image were the old ones); the Divider element: the five
// forms (line, azulejo were). Old names convert on load, an old azulejo or mosaic keeping its pattern; pure (U-KIT-SEP-1).
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class DividerNameRule
    {
        public static readonly string[] SectionForms = new[] { CardOptions.SectionDividerNone }.Concat(TsDivider.Forms).ToArray();
        public static readonly string[] SectionLabels = new[] { "None" }.Concat(TsDivider.FormNames).ToArray();

        public static readonly IReadOnlyDictionary<string, string> OldSection = new Dictionary<string, string>
        {
            [CardOptions.SectionDividerHairline] = TsDivider.Track,
            [CardOptions.SectionDividerOrnament] = TsDivider.Symbol,
            [CardOptions.SectionDividerAzulejo] = TsDivider.Tiles,
            [CardOptions.SectionDividerMosaic] = TsDivider.Tiles,
            [CardOptions.SectionDividerImage] = TsDivider.Tiles,
        };

        public static readonly IReadOnlyDictionary<string, string> OldElement = new Dictionary<string, string>
        {
            ["line"] = TsDivider.Track,
            ["azulejo"] = TsDivider.Symbol,
        };

        public static readonly IReadOnlyDictionary<string, string> OldSectionPattern = new Dictionary<string, string>
        {
            [CardOptions.SectionDividerAzulejo] = TsDivider.TileRow,
            [CardOptions.SectionDividerMosaic] = TsDivider.Mosaic,
        };

        public static string SectionPattern(string stored) =>
            stored != null && OldSectionPattern.TryGetValue(stored, out string pattern) ? pattern : null;

        public static string Section(string stored) =>
            stored != null && OldSection.TryGetValue(stored, out string now) ? now
            : Array.IndexOf(SectionForms, stored) >= 0 ? stored : CardOptions.SectionDividerNone;

        public static string Element(string stored) =>
            stored != null && OldElement.TryGetValue(stored, out string now) ? now
            : Array.IndexOf(TsDivider.Forms, stored) >= 0 ? stored : TsDivider.Track;
    }
}
