// The parts of a media record: kinds, verbs, chapters, world, views, points.
// MediaRecord, media/<id>.json; framework shapes (MD-330); every date is a WallTime TimeTag list (MD-348); empty = the framework's value, never written.
// MediaWorld (MD-196, 270): verb, w: spot, float depth (-1 = framework's), pass path, stand_m (Best seen from, -1 = Auto), width_cm (Size in the world, -1 = 40 cm), frame (MediaFrames, "" = by kind), match (U-WC2-6: 3 item ↔ wall point pairs, a 4th only measures; empty = the w: box).
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    public static class MediaRecordKinds
    {
        public const string Picture = "picture", Video = "video", Audio = "audio", Model = "model", Panorama = "panorama", Animation = "animation";
        public static readonly string[] All = { Picture, Video, Audio, Model, Panorama, Animation };
    }

    public static class MediaWorldVerbs
    {
        public const string Fit = "fit", Float = "float", Pass = "pass", Over = "over";
        public static readonly string[] All = { Fit, Float, Pass, Over };
    }

    public static class MediaFrames
    {
        public const string ByKind = "", On = "on", Off = "off";
        public static readonly string[] All = { ByKind, On, Off };
    }

    public static class MediaStands
    {
        public const string Ground = "ground", Wall = "wall", Float = "float";
        public static readonly string[] All = { Ground, Wall, Float };
    }

    public static class MediaAudioPictures
    {
        public const string Effect = "effect", Image = "image", Carousel = "carousel", Video = "video";
        public static readonly string[] All = { Effect, Image, Carousel, Video };
    }

    [Serializable]
    public class MediaChapter
    {
        public float at;
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        public string part = "";
    }

    [Serializable]
    public class MediaThenNow
    {
        public string now = "";
    }

    [Serializable]
    public class MediaPreview
    {
        public string image = "";
        public float from;
        public float to;
    }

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

    [Serializable]
    public class MediaWorld
    {
        public string verb = "";
        public string w = "";
        public float depth = -1f;
        public List<WallKnot> path = new List<WallKnot>();
        public float stand_m = -1f;
        public float width_cm = -1f;
        public string frame = "";
        public List<MediaMatch> match = new List<MediaMatch>();
    }

    [Serializable]
    public class MediaMatch
    {
        public float[] item = new float[0];
        public float[] wall = new float[0];
    }

    [Serializable]
    public class MediaView
    {
        public bool has_view;
        public float yaw;
        public float pitch;
        public float zoom;
    }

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

    [Serializable]
    public class MediaModel
    {
        public MediaView entry_view = new MediaView();
        public float size_m;
        public string stands = "";
        public List<MediaPart> parts = new List<MediaPart>();
        public List<MediaPoint> points = new List<MediaPoint>();
        public MediaTour tour = new MediaTour();
    }

    [Serializable]
    public class MediaLink
    {
        public string to = "";
        public float yaw;
        public float pitch;
    }

    [Serializable]
    public class MediaPanorama
    {
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new List<ScopeCell>();
        [VisitorText, Scoped(ScopeKind.Words)]
        public List<ScopeCell> group = new List<ScopeCell>();
        public int order;
        public MediaView entry_view = new MediaView();
        public float north;
        public List<MediaLink> links = new List<MediaLink>();
        public List<MediaPoint> points = new List<MediaPoint>();
    }

    [Serializable]
    public class MediaAnimationBase
    {
        public string m = "";
        public string p = "";
        public string w = "";
    }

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
