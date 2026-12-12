using TileStories.Data;

namespace TileStories.Media
{
    // The entry view of a 3D or a 360 (MD-350, 467, 493), pure. A view is the author's only when it carries has_view: yaw 0, pitch 0 is a
    // valid view, so «not set» is never read from the numbers. A record's entry view is its model's or its panorama's, by its kind.
    public static class MediaViewRule
    {
        // The author set this view
        public static bool IsSet(MediaView v) => v != null && v.has_view;

        // The record's set entry view: its 3D's or its 360's by kind; null when the kind has none or the author set none
        public static MediaView EntryOf(MediaRecord r)
        {
            MediaView v = r == null ? null : r.kind == MediaRecordKinds.Model ? r.model?.entry_view : r.kind == MediaRecordKinds.Panorama ? r.panorama?.entry_view : null;
            return IsSet(v) ? v : null;
        }

        // The zoom factor of a view (0 = 1, the kind's own)
        public static float Zoom(MediaView v) => v == null || v.zoom <= 0f ? 1f : v.zoom;
    }
}
