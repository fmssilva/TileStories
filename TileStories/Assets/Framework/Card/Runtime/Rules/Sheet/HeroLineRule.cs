// The hero's line under the title: own Subtitle, else category symbol, name, condition.
// DC-01, the Lab's heroLineHtml: a header with its own Subtitle shows it; a blank one shows the place as the wall's lists say it -- its
// category's line symbol (CategoryStyleEntry.symbol, a UiIcons key) and name, then its condition's word (the Outline Types row); nothing
// when the place has no category. Pure.
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Card
{
    public static class HeroLineRule
    {
        public const string Dot = " \u00b7 ";

        public readonly struct Line
        {
            public readonly string Symbol;
            public readonly string Words;
            public readonly bool Own;

            public Line(string symbol, string words, bool own)
            {
                Symbol = symbol ?? "";
                Words = words ?? "";
                Own = own;
            }
        }

        public static Line Of(string subtitle, POIData poi, WallConfigData taxonomy, string language)
        {
            if (!string.IsNullOrWhiteSpace(subtitle)) return new Line("", subtitle, true);
            if (poi == null || string.IsNullOrEmpty(poi.category)) return new Line("", "", false);
            var row = taxonomy?.category_styles?.Find(c => c != null && c.key == poi.category);
            string words = TaxonomyNames.Category(taxonomy, poi.category, language);
            string condition = poi.has_status ? CardStatusRule.Resolve(poi, null, taxonomy).LevelName : "";
            if (!string.IsNullOrEmpty(condition)) words += Dot + condition;
            return new Line(row?.symbol ?? "", words, false);
        }
    }
}
