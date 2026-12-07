using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The picture a card block or a story row shows first (the Mini's photo and the guide step's picture box; the Lab's stepMediaOf). Pure.
    // A block's image: its first image field (the header's "image", a Picture's, a gallery's first item) a media path accepts; blocks with
    // no picture (text, facts) have none, so a step pointing at one shows no box. "hero" and the first block with a picture stand for the
    // place's own photo.
    public static class BlockMediaRule
    {
        // The first valid image path among a block's fields and item fields ("" for none)
        public static string FirstImage(BlockInstanceData block)
        {
            if (block?.fields == null) return "";
            foreach (var f in block.fields)
            {
                if (f == null) continue;
                if (Image(f.asset) != "") return Image(f.asset);
                foreach (var cell in f.asset_by_language ?? new List<ScopeCell>()) if (cell != null && Image(cell.value) != "") return Image(cell.value);
                foreach (var item in f.items ?? new List<BlockItemData>())
                    foreach (var sub in item?.fields ?? new List<BlockItemFieldValue>())
                        if (sub != null && Image(sub.asset) != "") return Image(sub.asset);
            }
            return "";
        }

        // The place's photo: its header's image, else the first picture of any block ("" for none)
        public static string PlacePhoto(POIData place)
        {
            var blocks = place?.card?.blocks;
            if (blocks == null) return "";
            foreach (var b in blocks) if (b?.kind == "header" && FirstImage(b) != "") return FirstImage(b);
            foreach (var b in blocks) if (FirstImage(b) != "") return FirstImage(b);
            return "";
        }

        // The picture of the block a guide step's ref names ("b:<key>"; "hero" and rows: the place's photo for hero, none for a row)
        public static string ForStepRef(POIData place, string stepRef)
        {
            if (string.IsNullOrEmpty(stepRef) || place?.card?.blocks == null) return "";
            if (stepRef == "hero") return "";
            if (!stepRef.StartsWith("b:")) return "";
            string key = stepRef.Substring(2);
            return FirstImage(place.card.blocks.Find(b => b != null && b.key == key));
        }

        // A framework stock key ("default:...", a model or a panorama) is not a picture the Mini can show
        private static string Image(string path) =>
            !string.IsNullOrWhiteSpace(path) && !path.Trim().StartsWith("default:") && MediaPathRule.IsValid(path, MediaKind.Image) ? path.Trim() : "";
    }
}
