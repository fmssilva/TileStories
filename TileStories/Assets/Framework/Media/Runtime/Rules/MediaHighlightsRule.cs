using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The card's Media preview (MD-141, 142, 156, 676), pure.
    //   - Pick: the Best of = exactly 3 tiles, 1 big + 2 stacked (MD-676, md-25; replaces MD-602's split slot and MD-319's 1 + 3):
    //       big          = the first starred highlight that moves (animation, then video), else the first animation, else the first
    //                      video, else the first starred highlight of any kind, else the first picture;
    //       top right    = the next starred highlight, else the first 3D, else the first 360, then the first then & now, else the next
    //                      picture; bottom right = the same fallbacks; never a record twice (any record last, so a set of 3+ gives 3).
    //   - Lead: the gallery's big tile (MD-681) = the first starred highlight of any kind, else the first record (the Best of's own big
    //     tile stays Pick's).
    //   - Blocks: what the card adds for the set (the place's media.blocks: "" auto · best_of · none). Auto = the Best of, plus at most
    //     one extra wow block (a kind the place has >= 2 of) when the card has <= 6 blocks; a poor place (< 4 media) = a simple strip.
    //   - Tiles: the records a look shows, in order: best_of = Pick; wow = the first 2 of its kind; strip = the whole set.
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

        public const int BestOfTiles = 3;

        public static List<MediaRecord> Pick(MediaSet set)
        {
            var items = (set?.Items ?? new List<MediaRecord>()).Where(r => r != null).ToList();
            var picked = new List<MediaRecord>();
            MediaRecord Free(System.Func<MediaRecord, bool> fits) => items.FirstOrDefault(r => !picked.Contains(r) && fits(r));
            bool Is(MediaRecord r, string kind) => MediaKindsRule.KindOf(r) == kind;
            void Take(MediaRecord r) { if (r != null) picked.Add(r); }

            Take(Free(r => r.highlight && Is(r, MediaRecordKinds.Animation)) ?? Free(r => r.highlight && Is(r, MediaRecordKinds.Video))
                ?? Free(r => Is(r, MediaRecordKinds.Animation)) ?? Free(r => Is(r, MediaRecordKinds.Video))
                ?? Free(r => r.highlight) ?? Free(r => Is(r, MediaRecordKinds.Picture)) ?? Free(r => true));
            while (picked.Count < BestOfTiles && picked.Count < items.Count)
                Take(Free(r => r.highlight) ?? Free(r => Is(r, MediaRecordKinds.Model)) ?? Free(r => Is(r, MediaRecordKinds.Panorama))
                    ?? Free(r => Is(r, MediaKindsRule.ThenNow)) ?? Free(r => Is(r, MediaRecordKinds.Picture)) ?? Free(r => true));
            return picked;
        }

        public static MediaRecord Lead(MediaSet set)
        {
            var items = (set?.Items ?? new List<MediaRecord>()).Where(r => r != null).ToList();
            return items.FirstOrDefault(r => r.highlight) ?? items.FirstOrDefault();
        }

        public static List<MediaRecord> Tiles(MediaSet set, string look, string wowKind = "")
        {
            var items = (set?.Items ?? new List<MediaRecord>()).Where(r => r != null).ToList();
            if (look == Strip) return items;
            if (look != BestOf) return items.Where(r => MediaKindsRule.KindOf(r) == wowKind).Take(2).ToList();
            return Pick(set);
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
