using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Media
{
    // The media kit's values a wall runs with (MD-361, MD-313), pure: this wall's change (media-kit.json > changes), else the App tab's
    // (app/media.json), else the framework's (MediaKitDefaults). Inherit = "" (a choice), -1 (a number), an empty list. Columns 1-6,
    // full screen seconds 1-3; world_breaks keeps two values. The look fields (LookFields) skip the wall's change: App tab, else framework. Where names a field's layer, for the Editor's greyed «inherits · …» text.
    public static class MediaKitRule
    {
        public const string ThisWall = "this wall", AppTab = "the App tab", Framework = "the framework";

        public static readonly string[] Fields =
        {
            "gallery.subrow", "gallery.single_opens", "gallery.kinds_order", "gallery.filter_bar_look", "gallery.periods.look",
            "gallery.periods.inner_open", "gallery.world_breaks", "gallery.collapse", "gallery.scroll_to_period", "gallery.columns",
            "gallery.autoplay", "gallery.hand_demo",
            "item.leaving", "item.stage_3d", "item.invitations", "item.point_label", "item.full_controls_s", "item.captions", "item.speeds",
            "animate.filter", "animate.view", "animate.plays_first", "animate.scroll_to_list",
        };

        public static MediaKitSettings Resolve(AppMediaDocument app, MediaKitDocument kit)
        {
            var wall = kit?.changes;
            var r = new MediaKitSettings();
            var g = r.gallery;
            g.subrow = Pick(wall?.gallery?.subrow, app?.gallery?.subrow, MediaKitDefaults.Subrow);
            g.single_opens = Pick(wall?.gallery?.single_opens, app?.gallery?.single_opens, MediaKitDefaults.SingleOpens);
            g.kinds_order = PickList(wall?.gallery?.kinds_order, app?.gallery?.kinds_order, MediaKitDefaults.KindsOrder);
            g.filter_bar_look = Pick(null, app?.gallery?.filter_bar_look, MediaKitDefaults.FilterBarLook);
            g.periods.look = Pick(null, app?.gallery?.periods?.look, MediaKitDefaults.PeriodsLook);
            g.periods.inner_open = Pick(wall?.gallery?.periods?.inner_open, app?.gallery?.periods?.inner_open, MediaKitDefaults.PeriodsInnerOpen);
            g.world_breaks = PickBreaks(null, app?.gallery?.world_breaks);
            g.collapse = Pick(wall?.gallery?.collapse, app?.gallery?.collapse, MediaKitDefaults.Collapse);
            g.scroll_to_period = Pick(wall?.gallery?.scroll_to_period, app?.gallery?.scroll_to_period, MediaKitDefaults.ScrollToPeriod);
            g.columns = Clamp(PickNumber(null, app?.gallery?.columns, MediaKitDefaults.Columns));
            g.autoplay = Pick(wall?.gallery?.autoplay, app?.gallery?.autoplay, MediaKitDefaults.Autoplay);
            g.hand_demo = Pick(wall?.gallery?.hand_demo, app?.gallery?.hand_demo, MediaKitDefaults.HandDemo);
            r.item.leaving = Pick(wall?.item?.leaving, app?.item?.leaving, MediaKitDefaults.Leaving);
            r.item.stage_3d = Pick(null, app?.item?.stage_3d, MediaKitDefaults.Stage3d);
            r.item.invitations = Pick(wall?.item?.invitations, app?.item?.invitations, MediaKitDefaults.Invitations);
            r.item.point_label = Pick(wall?.item?.point_label, app?.item?.point_label, MediaKitDefaults.PointLabel);
            r.item.full_controls_s = Seconds(PickSeconds(null, app?.item?.full_controls_s, MediaKitDefaults.FullControlsS));
            r.item.captions = Pick(wall?.item?.captions, app?.item?.captions, MediaKitDefaults.Captions);
            r.item.speeds = Pick(wall?.item?.speeds, app?.item?.speeds, MediaKitDefaults.Speeds);
            r.animate.filter = Pick(wall?.animate?.filter, app?.animate?.filter, MediaKitDefaults.AnimateFilter);
            r.animate.view = Pick(wall?.animate?.view, app?.animate?.view, MediaKitDefaults.AnimateView);
            r.animate.plays_first = Pick(wall?.animate?.plays_first, app?.animate?.plays_first, MediaKitDefaults.PlaysFirst);
            r.animate.scroll_to_list = Pick(wall?.animate?.scroll_to_list, app?.animate?.scroll_to_list, MediaKitDefaults.ScrollToList);
            return r;
        }

        public static bool Captions(string blockValue, MediaKitSettings kit) =>
            (Has(blockValue) ? blockValue : Pick(kit?.item?.captions, null, MediaKitDefaults.Captions)) == MediaKitDefaults.On;

        public static string Speeds(string blockValue, MediaKitSettings kit) =>
            Has(blockValue) ? blockValue : Pick(kit?.item?.speeds, null, MediaKitDefaults.Speeds);

        public static string ItemValue(MediaKitSettings s, string field) => field switch
        {
            "item.captions" => s?.item?.captions ?? "",
            "item.speeds" => s?.item?.speeds ?? "",
            "animate.filter" => s?.animate?.filter ?? "",
            "animate.view" => s?.animate?.view ?? "",
            _ => "",
        };

        public static string Where(AppMediaDocument app, MediaKitDocument kit, string field) =>
            !AppOnly(field) && IsSet(kit?.changes, field) ? ThisWall : IsSet(app, field) ? AppTab : Framework;

        // The look fields (THE look rule): only the App tab row sets them (MD-134, 150, 614); a wall's change is not read.
        public static readonly string[] LookFields =
            { "gallery.filter_bar_look", "gallery.periods.look", "gallery.world_breaks", "gallery.columns", "item.stage_3d", "item.full_controls_s" };

        public static bool AppOnly(string field) => System.Array.IndexOf(LookFields, field) >= 0;

        public static bool IsSet(MediaKitSettings s, string field)
        {
            if (s == null) return false;
            var g = s.gallery;
            return field switch
            {
                "gallery.subrow" => Has(g?.subrow),
                "gallery.single_opens" => Has(g?.single_opens),
                "gallery.kinds_order" => (g?.kinds_order?.Count ?? 0) > 0,
                "gallery.filter_bar_look" => Has(g?.filter_bar_look),
                "gallery.periods.look" => Has(g?.periods?.look),
                "gallery.periods.inner_open" => Has(g?.periods?.inner_open),
                "gallery.world_breaks" => (g?.world_breaks?.Length ?? 0) == 2,
                "gallery.collapse" => Has(g?.collapse),
                "gallery.scroll_to_period" => Has(g?.scroll_to_period),
                "gallery.columns" => (g?.columns ?? -1) >= 0,
                "gallery.autoplay" => Has(g?.autoplay),
                "gallery.hand_demo" => Has(g?.hand_demo),
                "item.leaving" => Has(s.item?.leaving),
                "item.stage_3d" => Has(s.item?.stage_3d),
                "item.invitations" => Has(s.item?.invitations),
                "item.point_label" => Has(s.item?.point_label),
                "item.full_controls_s" => (s.item?.full_controls_s ?? -1f) >= 0f,
                "item.captions" => Has(s.item?.captions),
                "item.speeds" => Has(s.item?.speeds),
                "animate.filter" => Has(s.animate?.filter),
                "animate.view" => Has(s.animate?.view),
                "animate.plays_first" => Has(s.animate?.plays_first),
                "animate.scroll_to_list" => Has(s.animate?.scroll_to_list),
                _ => false,
            };
        }

        private static bool Has(string v) => !string.IsNullOrEmpty(v);

        private static string Pick(string wall, string app, string framework) => Has(wall) ? wall : Has(app) ? app : framework;

        private static int PickNumber(int? wall, int? app, int framework) =>
            (wall ?? -1) >= 0 ? wall.Value : (app ?? -1) >= 0 ? app.Value : framework;

        private static float PickSeconds(float? wall, float? app, float framework) =>
            (wall ?? -1f) >= 0f ? wall.Value : (app ?? -1f) >= 0f ? app.Value : framework;

        private static float Seconds(float s) =>
            s < MediaKitDefaults.FullControlsMin ? MediaKitDefaults.FullControlsMin : s > MediaKitDefaults.FullControlsMax ? MediaKitDefaults.FullControlsMax : s;

        private static List<string> PickList(List<string> wall, List<string> app, IReadOnlyList<string> framework) =>
            ((wall?.Count ?? 0) > 0 ? wall : (app?.Count ?? 0) > 0 ? app : framework).ToList();

        private static float[] PickBreaks(float[] wall, float[] app) =>
            ((wall?.Length ?? 0) == 2 ? wall : (app?.Length ?? 0) == 2 ? app : MediaKitDefaults.WorldBreaks).ToArray();

        private static int Clamp(int columns) =>
            columns < MediaKitDefaults.ColumnsMin ? MediaKitDefaults.ColumnsMin : columns > MediaKitDefaults.ColumnsMax ? MediaKitDefaults.ColumnsMax : columns;
    }
}
