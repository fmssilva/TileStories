using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The place's Animate set: wall uses first, then its own, read never copied.
    //   MD-199, 328.
    //   - Item = an animation record XOR a Wall Life use; Source = wall, zone or place (the order the page lists them in).
    //   - Wall: wall-life.json uses, then w: records. Zone: none yet. Place: on_wall uses, then records with a p: of the place or an m: of its set.
    //   - An id met twice stays once (the first).
    public sealed class AnimateItem
    {
        public string Id = "";
        public MediaRecord Record;
        public EffectUse Use;
        public string Source = "";
    }

    public static class AnimateSetSource
    {
        public const string Wall = "wall", Zone = "zone", Place = "place";

        public static List<AnimateItem> Set(POIData place, IReadOnlyList<MediaRecord> records, WallLifeDocument life)
        {
            var items = new List<AnimateItem>();
            var seen = new HashSet<string>();
            void Add(AnimateItem i) { if (!string.IsNullOrEmpty(i.Id) && seen.Add(i.Id)) items.Add(i); }

            foreach (var u in life?.uses ?? new List<EffectUse>())
                if (u != null) Add(new AnimateItem { Id = u.id, Use = u, Source = Wall });
            var all = (records ?? new List<MediaRecord>()).Where(r => r != null && r.kind == MediaRecordKinds.Animation).ToList();
            foreach (var r in all.Where(r => !string.IsNullOrEmpty(r.animation?.@base?.w)))
                Add(new AnimateItem { Id = r.id, Record = r, Source = Wall });

            var mediaIds = new HashSet<string>(place?.media?.items ?? new List<string>());
            foreach (var u in place?.on_wall ?? new List<EffectUse>())
                if (u != null) Add(new AnimateItem { Id = u.id, Use = u, Source = Place });
            foreach (var r in all)
            {
                var b = r.animation?.@base;
                if (b == null) continue;
                bool inPlace = !string.IsNullOrEmpty(b.p) && b.p == place?.id || !string.IsNullOrEmpty(b.m) && mediaIds.Contains(b.m);
                if (inPlace) Add(new AnimateItem { Id = r.id, Record = r, Source = Place });
            }
            return items;
        }
    }
}
