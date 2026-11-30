using System.Collections.Generic;

namespace TileStories.Services
{
    // One pack tier's size on the meter (the Lab's mediaPacks: {size, n})
    public readonly struct MediaPack
    {
        public readonly string Tier;
        public readonly long Size;
        public readonly int Count;

        public MediaPack(string tier, long size, int count)
        {
            Tier = tier;
            Size = size;
            Count = count;
        }
    }

    // The wall's media library as one list (every home's records together; the Lab's core/media.js mediaId, mediaRec, mediaPacks):
    // the one reader of a reference, and the pack meter. Pure: the library is an argument.
    public static class MediaLibraryRule
    {
        public const string Prefix = "media:";

        // A reference's record id: "media:<id>" -> id; a bare id (a field of one kind, media.schema.json's still: x-ref media) -> itself;
        // another typed reference ("look:wl_flow_river", "scene:quake1755.fall") or nothing -> null
        public static string IdOf(string reference)
        {
            if (string.IsNullOrEmpty(reference)) return null;
            if (reference.StartsWith(Prefix, System.StringComparison.Ordinal)) return reference.Substring(Prefix.Length);
            return reference.IndexOf(':') < 0 ? reference : null;
        }

        // The record a reference names, or null (the Library's audit names a reference with no record)
        public static MediaRecord Find(IEnumerable<MediaRecord> library, string reference)
        {
            string id = IdOf(reference);
            if (id == null || library == null) return null;
            foreach (var r in library)
                if (r != null && r.id == id) return r;
            return null;
        }

        // The pack meter: each pack tier's bytes and records, Essential, Full, Showcase (a record in no pack counts nowhere)
        public static IReadOnlyList<MediaPack> Packs(IEnumerable<MediaRecord> records)
        {
            var tiers = new[] { MediaVocabulary.TierEssential, MediaVocabulary.TierFull, MediaVocabulary.TierShowcase };
            var size = new long[tiers.Length];
            var count = new int[tiers.Length];
            foreach (var r in records ?? new MediaRecord[0])
            {
                int i = r == null ? -1 : System.Array.IndexOf(tiers, r.tier);
                if (i < 0) continue;
                size[i] += r.size;
                count[i]++;
            }
            var result = new List<MediaPack>();
            for (int i = 0; i < tiers.Length; i++) result.Add(new MediaPack(tiers[i], size[i], count[i]));
            return result;
        }
    }
}
