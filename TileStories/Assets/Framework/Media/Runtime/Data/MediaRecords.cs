using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // A media record: Apps/<Wall>/Data/media/<id>.json, one per media item (picture, video, audio, 3D, 360, animation). Schema owner = the
    // Media domain; the record sits in TileStories.Data (asmref) and extends in place, never migrates. Every field is additive and an
    // empty one is never written. Layer P (the wall's own). The parts are in MediaKinds.cs. A place without a record for a file has an
    // implicit one in memory (MD-302): id "", kind from the file; the Editor writes a record only when the author gives it something.
    //   - id: "m_<place>_<n>", made the first time a media gets something to say; never reused (the Editor never deletes a record).
    //   - kind: MediaRecordKinds (picture, video, audio, model, panorama, animation); then and now = a picture with then_now.
    //   - file: the stored path as a block field holds it (BlockFieldValue.asset): the match key until Media moves blocks to record ids.
    //   - name: the author's name for it in the Editor (never the visitor's); alt: words for a screen reader; caption, credit: its words.
    //   - when: what it depicts, WallTime's TimeTag list (MD-348; empty = DepictsRule proposes from the caption, name and credit).
    //   - highlight: the author's star (Best of); focus: x, y 0-1, the point every crop keeps (empty = centre); length: seconds (0 = unknown).
    //   - chapters, transcript (a .vtt path; by language), audio_picture + picture[]: a video's, audio's or animation's own.
    //   - then_now, preview, spot, world, about: MediaThenNow, MediaPreview, MediaSpot, MediaWorld, and the About blocks of its page.
    //   - regions: the author's named details (Editor 3.3.6 / 5.1 > Details). A show target's d:<region id>, a tour step's cue, the live
    //     guide and the numbered points read them.
    //   - model, panorama, animation: the fields of that kind only (MediaModel, MediaPanorama, MediaAnimation).
    [Serializable]
    public class MediaRecord
    {
        public string id = "";
        public string kind = MediaRecordKinds.Picture;
        public string file = "";
        public string name = "";
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> alt = new List<ScopeCell>();
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> caption = new List<ScopeCell>();
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> credit = new List<ScopeCell>();
        public List<TimeTag> when = new List<TimeTag>();
        public bool highlight;
        public float[] focus = new float[0];
        public float length;
        public List<MediaChapter> chapters = new List<MediaChapter>();
        public string transcript = "";
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> transcript_by_language = new List<ScopeCell>();
        public string audio_picture = "";
        public List<string> picture = new List<string>();
        public MediaThenNow then_now = new MediaThenNow();
        public MediaPreview preview = new MediaPreview();
        public MediaSpot spot = new MediaSpot();
        public MediaWorld world = new MediaWorld();
        public List<BlockInstanceData> about = new List<BlockInstanceData>();
        public List<MediaRegion> regions = new List<MediaRegion>();
        public MediaModel model = new MediaModel();
        public MediaPanorama panorama = new MediaPanorama();
        public MediaAnimation animation = new MediaAnimation();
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
