using TileStories.Services;

namespace TileStories.Media
{
    // Pure: a Media page's address on the app's path (MD-549, NB-74: ids, never names). An item = "<subject>/m:<id>"; a gallery = the block it
    // opened from ("poi:<id>/b:<key>"), else the place's Media section ("poi:<id>/s:media"), else the wall ("w:wall"); the subject "wall"
    // reads "w:wall". A link's target ("poi:x/m:y/p:z") is its item's page: the point is the page's state. Levels not yet drawn (Compose,
    // the world) are the item's address with their kind after "~" (a page of their own; their blocks give them a show prefix)
    public static class MediaAddressRule
    {
        public const string MediaSection = "media", WallId = "wall";

        // The subject's root: "poi:<id>" as it is, "wall" → "w:wall"
        public static string Root(string subject) =>
            subject == MediaSet.Wall ? ShowTarget.Child("", ShowTarget.Wall, WallId) : subject ?? "";

        public static string Item(string subject, string item) =>
            string.IsNullOrEmpty(item) ? "" : ShowTarget.Child(Root(subject), ShowTarget.Media, item);

        // The gallery of `subject` opened from `origin` (the piece it grew from)
        public static string Gallery(string subject, string origin)
        {
            string root = Root(subject);
            var segments = ShowTarget.Parse(origin ?? "");
            if (segments != null && segments.Count >= 2 && ShowTarget.Format(segments.GetRange(0, 1)) == root && segments[1].Prefix == ShowTarget.Block)
                return ShowTarget.Format(segments.GetRange(0, 2));
            return subject == MediaSet.Wall || root == "" ? root : ShowTarget.Child(root, ShowTarget.Section, MediaSection);
        }

        // A level's address: its kind (MediaDepthRule), its subject, its item ("" the gallery), where the stack opened from
        public static string Of(string kind, string subject, string item, string origin)
        {
            if (kind == MediaDepthRule.Gallery) return Gallery(subject, origin);
            string page = Item(subject, item);
            return kind == MediaDepthRule.Item || page == "" ? page : page + "~" + kind;
        }

        // The item page a link's target names ("poi:x/m:y/p:z" → "poi:x/m:y"); "" when the target is no Media item
        public static string PageOf(string target)
        {
            var segments = ShowTarget.Parse(target ?? "");
            return segments != null && segments.Count >= 2 && segments[1].Prefix == ShowTarget.Media ? ShowTarget.Format(segments.GetRange(0, 2)) : "";
        }
    }
}
