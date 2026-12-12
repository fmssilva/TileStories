using System.Collections.Generic;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    // The files a place's card shows as its media (MD-302, 363), pure: Media's implicit set reads them (MediaService.FilesOf, set by the
    // AppShell). The blocks in the order the card SHOWS them (BlockStackBuilder.Build, the author's view: every block, header first,
    // then the wall's Block Order), never the raw list. Which fields count is declared on the field (BlockFieldDefinition.InMediaSet),
    // never guessed from the extension (a 360 is a JPG). Each flagged field gives its own file (a Per Language field's other files are
    // the same media in another language; a block with no own file is never shown), then its items'; a framework stock key
    // ("default:...") is not the place's media. Kind from the field's MediaKind.
    public static class CardMediaFilesRule
    {
        public static List<MediaFile> Files(POIData place, CardSettings settings, BlockRegistry registry)
        {
            var files = new List<MediaFile>();
            if (place == null || registry == null) return files;
            foreach (var entry in BlockStackBuilder.Build(place, settings, registry).Entries)
            {
                var fields = entry.Definition?.Fields;
                if (fields == null || entry.Instance?.fields == null) continue;
                foreach (var def in fields)
                {
                    if (def == null) continue;
                    var value = entry.Instance.fields.Find(f => f != null && f.key == def.Key);
                    if (value == null) continue;
                    if (def.InMediaSet) Add(files, value.asset, def.Media);
                    if (def.Type != BlockFieldType.Items || def.ItemFields == null) continue;
                    foreach (var item in value.items ?? new List<BlockItemData>())
                        foreach (var sub in def.ItemFields)
                        {
                            if (sub == null || !sub.InMediaSet) continue;
                            var v = item?.fields?.Find(f => f != null && f.key == sub.Key);
                            if (v != null) Add(files, v.asset, sub.Media);
                        }
                }
            }
            return files;
        }

        private static void Add(List<MediaFile> files, string asset, MediaKind media)
        {
            string file = Usable(asset);
            if (file != "") files.Add(new MediaFile(file, KindOf(media)));
        }

        private static string Usable(string path)
        {
            string p = (path ?? "").Trim();
            return p == "" || p.StartsWith(MediaPathRule.DefaultKeyPrefix) ? "" : p;
        }

        // A field's file kind as a record kind
        public static string KindOf(MediaKind media) => media switch
        {
            MediaKind.Video => MediaRecordKinds.Video,
            MediaKind.Audio => MediaRecordKinds.Audio,
            MediaKind.Model => MediaRecordKinds.Model,
            MediaKind.Panorama => MediaRecordKinds.Panorama,
            _ => MediaRecordKinds.Picture,
        };
    }
}
