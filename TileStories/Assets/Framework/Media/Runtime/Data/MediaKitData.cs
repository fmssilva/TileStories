using System;
using System.Collections.Generic;

namespace TileStories.Data
{
    // The media kit's values (Editor 1.2.12 Media kit, the App tab's; a wall changes them in 3.1.8 This wall changes). One shape for both
    // layers: the framework's values are MediaKitDefaults (code), the app's file app/media.json (AppMediaDocument) changes them for every
    // wall of the app, and the wall's media-kit.json > changes (MediaKitDocument) changes them for one wall. Every field empty inherits
    // the layer below, as the world container does (WorldDocument): a choice "", a number -1, a list empty. A yes/no is a choice
    // "" · on · off, so "not said" can be told from "off". JsonUtility stores no null, so an empty field is never written.
    [Serializable]
    public class MediaKitSettings
    {
        public MediaGallerySettings gallery = new MediaGallerySettings();
        public MediaItemSettings item = new MediaItemSettings();
        public MediaAnimateSettings animate = new MediaAnimateSettings();

        public bool IsEmpty => (gallery?.IsEmpty ?? true) && (item?.IsEmpty ?? true) && (animate?.IsEmpty ?? true);
    }

    // The gallery page (MD-128..134, 147, 248). subrow: the card's Media Sub-row (MD-129); single_opens: a single item opens at once
    // (MD-131); kinds_order: the kinds in the filter's rail (MD-128); filter_bar_look: subrow · titled (MD-127, 150, 682);
    // collapse: the bar collapses on scroll (MD-130); columns: 1-6 (MD-133, 338); world_breaks: the dock heights in pt where the grid
    // gains a column and where it becomes a strip (MD-248; two numbers)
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
        public int columns = -1;
        // The card's Best of tiles (MD-156): autoplay: a video or animation loops in its tile; hand_demo: the ring turns a 3D, pans a 360
        public string autoplay = "";
        public string hand_demo = "";

        public bool IsEmpty => subrow == "" && single_opens == "" && (kinds_order?.Count ?? 0) == 0 && filter_bar_look == "" && (periods?.IsEmpty ?? true)
            && (world_breaks?.Length ?? 0) == 0 && collapse == "" && columns < 0 && autoplay == "" && hand_demo == "";
    }

    // The periods bar (MD-120, 134, 147): look: header · tabs (brackets later); inner_open: the second line of a moment, closed · open
    [Serializable]
    public class MediaPeriodsSettings
    {
        public string look = "";
        public string inner_open = "";

        public bool IsEmpty => look == "" && inner_open == "";
    }

    // The item page: leaving: mini · floating_video (MD-274); stage_3d: see_through · solid (MD-252); invitations: the About invitation
    // blocks, on · off (MD-118). The item bar has its own home, 1.2.8 Page templates (MD-304)
    [Serializable]
    public class MediaItemSettings
    {
        public string leaving = "";
        public string stage_3d = "";
        public string invitations = "";
        // What a tap on a point shows (MD-485, 526): entry · controls · point · panel ("" inherit; MediaKitDefaults.PointLabels)
        public string point_label = "";
        // Full screen: how long the commands show before only the up arrow stays, 1-3 s (MD-72, 529; -1 inherit)
        public float full_controls_s = -1f;
        // A video's captions as the page opens: on · off (MD-10; U-MD7b Q8)
        public string captions = "";
        // The 1x button's speeds: narration · wide · off (AudioSpeedRule's presets; off = no 1x button)
        public string speeds = "";

        public bool IsEmpty => leaving == "" && stage_3d == "" && invitations == "" && point_label == "" && full_controls_s < 0f && captions == "" && speeds == "";
    }

    // The Animate page: filter: by_group · chips · list_map (MD-265); view: list · grid (MD-255); plays_first: the first animation plays
    // at once (MD-140); scroll_to_list: Animate scrolls the panel to the list (MD-153); both on · off
    [Serializable]
    public class MediaAnimateSettings
    {
        public string filter = "";
        public string view = "";
        public string plays_first = "";
        public string scroll_to_list = "";

        public bool IsEmpty => filter == "" && view == "" && plays_first == "" && scroll_to_list == "";
    }

    // The App tab's app/media.json (family "app.media", App scope; App > 1.2.12 Media kit): the values every wall of the app starts from
    [Serializable]
    public class AppMediaDocument : MediaKitSettings
    {
        public string format = "app.media";
        public int version = 1;
    }

    // A wall's media-kit.json (family "media-kit"; Places > 3.1.8 The wall's media): the whole wall's set and what this wall changes
    // (empty = the App tab's)
    [Serializable]
    public class MediaKitDocument
    {
        public string format = "media-kit";
        public int version = 1;
        public WallMediaSet set = new WallMediaSet();
        public MediaKitSettings changes = new MediaKitSettings();
    }

    // The framework's values: what a layer that says nothing means (constants only; the resolver that reads the three layers is U-MD1b)
    public static class MediaKitDefaults
    {
        public const string Off = "off", On = "on";

        // Gallery
        public const string Subrow = Off;                      // MD-129
        public const string SingleOpens = Off;                 // MD-131
        public static readonly string[] KindsOrder = { MediaRecordKinds.Model, MediaRecordKinds.Panorama, MediaRecordKinds.Animation, "then_now", "picture", MediaRecordKinds.Video, MediaRecordKinds.Audio };  // MD-128
        public const string FilterBarLook = "subrow";          // MD-127
        public static readonly string[] FilterBarLooks = { "subrow", "titled" };  // MD-150, 682
        public const string PeriodsLook = "header";            // MD-120, 134
        public static readonly string[] PeriodsLooks = { "header", "tabs" };
        public const string PeriodsInnerOpen = "closed";       // MD-147
        public static readonly string[] PeriodsInnerOpens = { "closed", "open" };
        public static readonly float[] WorldBreaks = { 400f, 280f };  // MD-248
        public const string Collapse = On;                     // MD-130
        public const int Columns = 2, ColumnsMin = 1, ColumnsMax = 6;  // MD-133, 338
        public const string Autoplay = On;                     // MD-156
        public const string HandDemo = On;                     // MD-156

        // Item page
        public const string Leaving = "mini";                  // MD-274
        public const string Stage3d = "see_through";           // MD-252
        public const string Invitations = On;                  // MD-118
        public const string PointLabel = "entry";              // MD-485
        public static readonly string[] PointLabels = { "entry", "controls", "point", "panel" };
        public const float FullControlsS = 2f, FullControlsMin = 1f, FullControlsMax = 3f;  // MD-72
        public const string Captions = On;                     // MD-10
        public const string Speeds = "narration";              // MD-73 (U-MD7b Q8)

        // Animate page
        public const string AnimateFilter = "by_group";        // MD-265
        public const string AnimateView = "list";              // MD-255
        public const string PlaysFirst = On;                   // MD-140
        public const string ScrollToList = On;                 // MD-153
    }
}
