using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The card's Media preview (MD-141, 142, 156, 319), pure.
    //   - Pick: the Best of: first the wow kinds in the order animation · 3D · then & now · 360 · video (one of each, in set order), then
    //     the pictures the author starred (highlight); at most 1 big + 3.
    //   - Blocks: what the card adds for the set (the place's media.blocks: "" auto · best_of · none). Auto = the Best of, plus at most
    //     one extra wow block (a kind the place has ≥ 2 of) when the card has ≤ 6 blocks; a poor place (< 4 media) = a simple strip.
    //   - Tiles: the records a look shows, in order: best_of = Pick, the set's first other records filling it to 3 (md-25: 1 big + 2);
    //     wow = the first 2 of its kind; strip = the whole set.
    public static class MediaHighlightsRule
    {
        public const string BestOf = "best_of", None = "none", Strip = "strip";
        public const int PoorBelow = 4, CardBlocksForExtra = 6;

        public static readonly string[] WowOrder =
            { MediaRecordKinds.Animation, MediaRecordKinds.Model, MediaKindsRule.ThenNow, MediaRecordKinds.Panorama, MediaRecordKinds.Video };

        // What the card shows: Main = best_of · strip · "" (nothing); Extra = a wow kind with its own block, or ""
        public readonly struct MediaBlocks
        {
            public readonly string Main;
            public readonly string Extra;

            public MediaBlocks(string main, string extra)
            {
                Main = main;
                Extra = extra;
            }
        }

        public static List<MediaRecord> Pick(MediaSet set, int max = 4)
        {
            var items = (set?.Items ?? new List<MediaRecord>()).Where(r => r != null).ToList();
            var picked = new List<MediaRecord>();
            foreach (string kind in WowOrder)
            {
                var first = items.FirstOrDefault(r => MediaKindsRule.KindOf(r) == kind);
                if (first != null) picked.Add(first);
            }
            picked.AddRange(items.Where(r => r.highlight && MediaKindsRule.KindOf(r) == MediaRecordKinds.Picture));
            return picked.Take(max).ToList();
        }

        public static List<MediaRecord> Tiles(MediaSet set, string look, string wowKind = "")
        {
            var items = (set?.Items ?? new List<MediaRecord>()).Where(r => r != null).ToList();
            if (look == Strip) return items;
            if (look != BestOf) return items.Where(r => MediaKindsRule.KindOf(r) == wowKind).Take(2).ToList();
            var tiles = Pick(set);
            foreach (var r in items)
            {
                if (tiles.Count >= 3) break;
                if (!tiles.Contains(r)) tiles.Add(r);
            }
            return tiles;
        }

        public static MediaBlocks Blocks(MediaSet set, int cardBlockCount, string placeBlocks)
        {
            int n = set?.Items?.Count ?? 0;
            if (placeBlocks == None || n == 0) return new MediaBlocks("", "");
            if (placeBlocks == BestOf) return new MediaBlocks(BestOf, "");
            if (n < PoorBelow) return new MediaBlocks(Strip, "");
            string extra = cardBlockCount <= CardBlocksForExtra ? WowOrder.FirstOrDefault(k => MediaKindsRule.Count(set, k) >= 2) ?? "" : "";
            return new MediaBlocks(BestOf, extra);
        }
    }
}
