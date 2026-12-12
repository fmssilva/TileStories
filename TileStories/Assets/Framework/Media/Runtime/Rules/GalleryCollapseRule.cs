namespace TileStories.Media
{
    // The gallery's filter bar while the visitor scrolls (MD-130, 323, 450), pure: Open (both rows), Collapsed (only row 1 stays under the
    // head), Over (the whole bar over the page with a veil). Collapse off = always Open.
    //   - a scroll down by more than 1 pt (FadeEdgeRule's slack) collapses an open bar; scrolling to the top (scrollY <= 0) opens any state;
    //   - a tap on the collapsed Field opens it Over; a tap on the veil, or a scroll, closes Over to Collapsed.
    public enum GalleryBar { Open, Collapsed, Over }

    public enum GalleryBarEvent { Scroll, FieldTap, VeilTap }

    public static class GalleryCollapseRule
    {
        public const float Slack = 1f;

        public static GalleryBar Next(GalleryBar now, bool collapseOn, float scrollY, float lastY, GalleryBarEvent e)
        {
            if (!collapseOn || scrollY <= 0f) return GalleryBar.Open;
            switch (e)
            {
                case GalleryBarEvent.FieldTap: return now == GalleryBar.Collapsed ? GalleryBar.Over : now;
                case GalleryBarEvent.VeilTap: return now == GalleryBar.Over ? GalleryBar.Collapsed : now;
                default:
                    if (now == GalleryBar.Over) return GalleryBar.Collapsed;
                    return now == GalleryBar.Open && scrollY - lastY > Slack ? GalleryBar.Collapsed : now;
            }
        }
    }
}
