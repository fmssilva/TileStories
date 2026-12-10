using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // A media record: Apps/<Wall>/Data/media/<id>.json, one per picture (DC-34, DC-212; schema owner = the Media domain).
    // Today only the slice the guide needs (U-DC16): the record's id, kind and file, and its named details (regions). The rest of Media's
    // record (caption, credit, chapters, points...) comes with the Media domain, which extends this record, never migrates it.
    //   - id: "m_<place>_<n>", made the first time a picture of that place gets a detail; never reused (the Editor never deletes a record).
    //   - file: the picture's stored path, as a block field holds it (BlockFieldValue.asset): the match key until Media moves blocks to
    //     record ids.
    //   - regions: the author's named details of the picture (Editor 3.3.6 › a picture › Details; 5.1 › a picture › Details later). A
    //     show target's d:<region id> (ShowTarget.Detail), a tour step's cue, the live guide, Media's numbered points and hotspots read them.
    [Serializable]
    public class MediaRecord
    {
        public string id = "";
        public string kind = "picture";
        public string file = "";
        public List<MediaRegion> regions = new List<MediaRegion>();
    }

    // One named detail of a picture: its id (a key, never shown), its name per language (what the Editor, the guide and the visitor see)
    // and its rect x, y, w, h as fractions 0-1 of the natural picture (RegionRectRule keeps it inside, at least 0.04, 3 decimals)
    [Serializable]
    public class MediaRegion
    {
        public string id = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        public float[] rect = new float[0];
    }
}
