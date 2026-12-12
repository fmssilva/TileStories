using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The whole wall's media set (media-kit.json > set.items; Editor 3.1.8): the record ids in the author's order, an id with no record
    // left out, a repeat once. Not an asset loader: it hands records; the pages load their files.
    public static class WallMediaSource
    {
        public static MediaSet Set(MediaKitDocument kit, IReadOnlyList<MediaRecord> records)
        {
            var items = new List<MediaRecord>();
            foreach (string id in (kit?.set?.items ?? new List<string>()).Distinct())
            {
                var r = records?.FirstOrDefault(x => x != null && !string.IsNullOrEmpty(id) && x.id == id);
                if (r != null) items.Add(r);
            }
            return new MediaSet(MediaSet.Wall, items);
        }
    }
}
