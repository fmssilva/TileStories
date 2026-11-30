using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The file Apps/<Wall>/Data/media/<home>.json (media.schema.json; _6.0 section 3 "one media-record file per home"; EditorIndex
    // library.all-media, 5.1): the media records of one home. Its files sit in Content/Media/<home>/. The Data assembly's document
    // (Services/Runtime/Data + its asmref -> TileStories.Data); it holds Services records (MediaRecord), which the level table allows.
    // No rule reads the document: the host gathers every home's records into one list for the rules (a still or an input may live in
    // another home).
    [Serializable]
    public class MediaDocument
    {
        public string format = "media";
        public int version = 1;
        // The media home, equal to the file's path under media/ without .json: "_wall", "guide", "pois/<id>", "zones/<id>",
        // "routes/<id>", "games/<id>"
        public string home = "";
        public List<MediaRecord> records = new List<MediaRecord>();
    }
}
