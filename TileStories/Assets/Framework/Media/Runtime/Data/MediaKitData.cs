using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // The media kit's values (Editor 1.2.9 Media kit, the App tab's; a wall changes them in 3.1.8 This wall changes). One shape for both
    // layers: the framework's values are MediaKitDefaults (code), the app's file app/media.json (AppMediaDocument) changes them for every
    // wall of the app, and the wall's media-kit.json > changes (MediaKitDocument) changes them for one wall. Every field empty inherits
    [Serializable]
    public class MediaKitSettings
    {
        public MediaGallerySettings gallery = new MediaGallerySettings();
        public MediaItemSettings item = new MediaItemSettings();
        public MediaAnimateSettings animate = new MediaAnimateSettings();

        public bool IsEmpty => (gallery?.IsEmpty ?? true) && (item?.IsEmpty ?? true) && (animate?.IsEmpty ?? true);
    }

    [Serializable]
    public class MediaGallerySettings
    {
        public string subrow = "";
        public string single_opens = "";
        public List<string> kinds_order = new List<string>();
        public string filter_bar_look = "";
        public MediaPeriodsSettings periods = new MediaPeriodsSettings();
        public float[] world_breaks = new float[0];
        public string collapse = "";
        public string scroll_to_period = "";
        public int columns = -1;
        public string autoplay = "";
        public string hand_demo = "";

        public bool IsEmpty => subrow == "" && single_opens == "" && (kinds_order?.Count ?? 0) == 0 && filter_bar_look == "" && (periods?.IsEmpty ?? true)
            && (world_breaks?.Length ?? 0) == 0 && collapse == "" && scroll_to_period == "" && columns < 0 && autoplay == "" && hand_demo == "";
    }

    [Serializable]
    public class MediaPeriodsSettings
    {
        public string look = "";
        public string inner_open = "";

        public bool IsEmpty => look == "" && inner_open == "";
    }

    [Serializable]
    public class MediaItemSettings
    {
        public string leaving = "";
        public string stage_3d = "";
        public string invitations = "";
        public string point_label = "";
        public float full_controls_s = -1f;
        public string captions = "";
        public string speeds = "";

        public bool IsEmpty => leaving == "" && stage_3d == "" && invitations == "" && point_label == "" && full_controls_s < 0f && captions == "" && speeds == "";
    }

    [Serializable]
    public class MediaAnimateSettings
    {
        public string filter = "";
        public string view = "";
        public string plays_first = "";
        public string scroll_to_list = "";

        public bool IsEmpty => filter == "" && view == "" && plays_first == "" && scroll_to_list == "";
    }

    [Serializable]
    public class AppMediaDocument : MediaKitSettings
    {
        public string format = "app.media";
        public int version = 1;
    }

    [Serializable]
    public class MediaKitDocument
    {
        public string format = "media-kit";
        public int version = 1;
        public WallMediaSet set = new WallMediaSet();
        public MediaKitSettings changes = new MediaKitSettings();
    }

    public static class MediaKitDefaults
    {
        public const string Off = "off", On = "on";

        public const string Subrow = Off;
        public const string SingleOpens = Off;
        public static readonly string[] KindsOrder = { MediaRecordKinds.Model, MediaRecordKinds.Panorama, MediaRecordKinds.Animation, "then_now", "picture", MediaRecordKinds.Video, MediaRecordKinds.Audio };
        public const string FilterBarLook = "subrow";
        public static readonly string[] FilterBarLooks = { "subrow", "titled" };
        public const string PeriodsLook = "header";
        public static readonly string[] PeriodsLooks = { "header", "tabs" };
        public const string PeriodsInnerOpen = "closed";
        public static readonly string[] PeriodsInnerOpens = { "closed", "open" };
        public static readonly float[] WorldBreaks = { 400f, 280f };
        public const string Collapse = On;
        public const string ScrollToPeriod = On;
        public const int Columns = 2, ColumnsMin = 1, ColumnsMax = 6;
        public const string Autoplay = On;
        public const string HandDemo = On;

        public const string Leaving = "mini";
        public const string Stage3d = "see_through";
        public const string Invitations = On;
        public const string PointLabel = "entry";
        public static readonly string[] PointLabels = { "entry", "controls", "point", "panel" };
        public const float FullControlsS = 2f, FullControlsMin = 1f, FullControlsMax = 3f;
        public const string Captions = On;
        public const string Speeds = "narration";

        public const string AnimateFilter = "by_group";
        public const string AnimateView = "list";
        public const string PlaysFirst = On;
        public const string ScrollToList = On;
    }
}
