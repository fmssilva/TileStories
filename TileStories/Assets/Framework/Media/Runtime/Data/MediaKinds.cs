using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // The parts of a media record (MediaRecord, media/<id>.json). Every part is a framework shape: a palace, a square, a viewpoint, a
    // statue, a bridge or a factory fills it the same way (MD-330), so nothing here names a room or a floor. Every date a part holds is a
    // List<TimeTag> of WallTime (MD-348): the Media domain has no date type of its own. Every empty field is the framework's value and
    // is never written (CanonicalJsonWriter.WithoutDefaults); an id is a key and is never shown.

    // The kinds of a record (MediaRecord.kind, MD-317): a file kind, or "animation" (no file of its own). Then and now is a picture with
    // then_now; it is not a kind
    public static class MediaRecordKinds
    {
        public const string Picture = "picture", Video = "video", Audio = "audio", Model = "model", Panorama = "panorama", Animation = "animation";
        public static readonly string[] All = { Picture, Video, Audio, Model, Panorama, Animation };
    }

    // Where a media goes in the world (MediaWorld.verb, MD-196): "" = auto (with a place on the wall it fits, else it floats)
    public static class MediaWorldVerbs
    {
        public const string Fit = "fit", Float = "float", Pass = "pass", Over = "over";
        public static readonly string[] All = { Fit, Float, Pass, Over };
    }

    // How a 3D model stands (MediaModel.stands, MD-332): "" = ground
    public static class MediaStands
    {
        public const string Ground = "ground", Wall = "wall", Float = "float";
        public static readonly string[] All = { Ground, Wall, Float };
    }

    // The picture an audio shows (MediaRecord.audio_picture, MD-102): "" = the effect
    public static class MediaAudioPictures
    {
        public const string Effect = "effect", Image = "image", Carousel = "carousel", Video = "video";
        public static readonly string[] All = { Effect, Image, Carousel, Video };
    }

    // A chapter of a video, audio or animation: where it starts (s), its name, and the part of the wall it lights (a w: address or a
    // region id; MD-11)
    [Serializable]
    public class MediaChapter
    {
        public float at;
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        public string part = "";
    }

    // A picture's "now" (MD-110): another record's id (m_...), or "wall" (the wall as it is today)
    [Serializable]
    public class MediaThenNow
    {
        public string now = "";
    }

    // The moving cover of a list row (MD-346, 352): its cover image (empty = the media's own picture, a video's poster or the block's
    // fallback; read, never copied) and the span it plays: seconds for a video, audio or animation, degrees of yaw for a 3D or a 360.
    // 0 and 0 = the framework's (3 s from the start; one slow turn)
    [Serializable]
    public class MediaPreview
    {
        public string image = "";
        public float from;
        public float to;
    }

    // Where a media was taken or sits (MD-354): one of three, the first that is set. A w: address on the wall, a 3D record and one of
    // its nodes, or lat and lon (0 and 0 = none, as a GeoSite)
    [Serializable]
    public class MediaSpot
    {
        public string w = "";
        public string model = "";
        public string node = "";
        public double lat;
        public double lon;
        public double facing_deg;
    }

    // Where a media goes in the world (MD-196, 270): the verb (MediaWorldVerbs), the place it fits (a w: address), how far it floats
    // (depth 1-3; -1 = the framework's) and the path a passing media crosses the wall on
    [Serializable]
    public class MediaWorld
    {
        public string verb = "";
        public string w = "";
        public float depth = -1f;
        public List<WallKnot> path = new List<WallKnot>();
    }

    // The way in to a 3D or a 360: where it looks first (MD-350). zoom 0 = the kind's default. has_view says the author set it (MD-493):
    // yaw 0, pitch 0 is a valid view, so «not set» is never read from the numbers; without the flag the framework's view applies
    [Serializable]
    public class MediaView
    {
        public bool has_view;
        public float yaw;
        public float pitch;
        public float zoom;
    }

    // A point with a link (MD-351, 403, 424): one shape for every kind. Its id gives its address: a 3D/360 point's id is p + 6 hex
    // (p:<id>, never reused); a picture's region keeps its own id (d:<id>, MediaRegion). Where it sits, by kind: a box on a picture or a
    // video frame (rect), a moment or a span of a video or audio (time), a direction in a 360 (yaw, pitch), a part or a place `at` (x, y,
    // z) of a 3D. opens = any show path (m:<id>, b:<block>, poi:<id>...; relative = read under its record's place) or "" (only a label).
    //   - rect: x, y, w, h as fractions 0-1 of the natural picture (RegionRectRule keeps it inside); empty = none.
    //   - time: [] none · [t] a moment · [from, to] a span, in seconds.
    [Serializable]
    public class MediaPoint
    {
        public string id = "";
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();
        public string opens = "";
        public float yaw;
        public float pitch;
        public string part = "";
        public float[] at = new float[0];
        public float[] rect = new float[0];
        public float[] time = new float[0];
    }

    // A part of a 3D model (MD-332): its nodes, the colour that paints it (a role or token key, never a literal), its words, what it
    // opens (another media: the part as a model of its own) and when it stood (WallTime; MD-348)
    [Serializable]
    public class MediaPart
    {
        public string id = "";
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        public List<string> nodes = new List<string>();
        public string color = "";
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> text = new List<ScopeCell>();
        public string opens = "";
        public List<TimeTag> when = new List<TimeTag>();
    }

    // One stop of a 3D's tour: a part, a point (its id) or a view
    [Serializable]
    public class MediaTourStop
    {
        public string part = "";
        public string point = "";
        public MediaView view = new MediaView();
    }

    [Serializable]
    public class MediaTour
    {
        public List<MediaTourStop> stops = new List<MediaTourStop>();
    }

    // A 3D record's own fields (MD-332, 356). stands = the model's own pose; the record's world.verb = where it goes (both stay)
    [Serializable]
    public class MediaModel
    {
        public MediaView entry_view = new MediaView();
        // Real size in metres, to stand it in the world at scale (0 = not said)
        public float size_m;
        public string stands = "";
        public List<MediaPart> parts = new List<MediaPart>();
        public List<MediaPoint> points = new List<MediaPoint>();
        public MediaTour tour = new MediaTour();
    }

    // A way from a 360 view to another
    [Serializable]
    public class MediaLink
    {
        public string to = "";
        public float yaw;
        public float pitch;
    }

    // A 360 record: one view (MD-331). name and group are the author's words (group = a free label, empty = none); the label to the
    // visitor is "{group} . {n} of {count}" with the app's word "views". Where it was taken and when are the record's spot and when
    [Serializable]
    public class MediaPanorama
    {
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> group = new List<ScopeCell>();
        public int order;
        public MediaView entry_view = new MediaView();
        // Degrees from the wall's north to the picture's centre
        public float north;
        public List<MediaLink> links = new List<MediaLink>();
        public List<MediaPoint> points = new List<MediaPoint>();
    }

    // What an animation plays over (MD-113): a media (m:), a place (p:) or a part of the wall (w:)
    [Serializable]
    public class MediaAnimationBase
    {
        public string m = "";
        public string p = "";
        public string w = "";
    }

    // An animation record (MD-113, 328, 357): its base, its owner (a media), its look (an id of the wall's Wall Life library: its calm
    // and reduced versions are the look's, never a field here), more looks to pick from, and whether it repeats ("" = the look's,
    // on, off). The JSON key of base is "base"
    [Serializable]
    public class MediaAnimation
    {
        public MediaAnimationBase @base = new MediaAnimationBase();
        public string owner = "";
        public string preset = "";
        public List<string> styles = new List<string>();
        public string loops = "";
    }
}
