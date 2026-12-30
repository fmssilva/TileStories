// Demo-only: the bars over scrolling content and over the wall.
// Each part is the demo's own default row (ComponentGalleryLevel4's bars, the kit skeletons), placed here with no look argument of its own;
// Bar picks main bar (the home: the search on top), card bar or the dock head (a place: its top bar, no search); Spot picks the wall's place
// (plain tiles, sky, busy); the content page scrolls by its TsScroll.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.DevTools
{
    public static class ComponentGallerySituations
    {
        public const string MainBar = "main", CardBar = "card", DockHead = "dock";
        public static readonly string[] Spots = { "tiles", "sky", "busy" };
        private static readonly Vector3[] SpotAt = { new(3000f, 0.84f, 0.13f), new(1900f, 0.20f, 0.14f), new(1500f, 0.42f, 0.66f) };
        private const float Width = 390f, Height = 844f, BarAt = 756f, Inset = 10f, DockCm = 4f;

        public static string Bar = MainBar;
        public static int Spot;

        public static bool Shows(Page page) => page == Page.SituationContent || page == Page.SituationWall;

        public static VisualElement Build(Page page, Texture2D wall)
        {
            var screen = new VisualElement { name = "situation" };
            Place(screen, 0f, 0f, Width, Height);
            screen.AddToClassList(ComponentGalleryHarness.FixedClass);
            var world = new TsGlassSource { name = "wall" };
            Place(world, 0f, 0f, Width, Height);
            screen.Add(world);
            if (wall != null) world.Show(wall, Placement(wall, SpotAt[Mathf.Clamp(Spot, 0, Spots.Length - 1)]), new Vector4(1f, 1f, 1f, 0f));
            if (page == Page.SituationContent) Content(screen, wall);
            else if (Bar == DockHead) Dock(screen);
            else if (Bar == MainBar) screen.Add(ComponentGalleryV12Page.HomeSearch("situation", Inset, Inset, Width - 2f * Inset));
            else screen.Add(ComponentGalleryLevel4.TopBar(Width));
            if (Bar == MainBar) screen.Add(ComponentGalleryLevel4.MainBar(Inset, BarAt, Width - 2f * Inset, false, "situation-main"));
            else if (Bar == CardBar) screen.Add(ComponentGalleryLevel4.CardBar(Inset, BarAt, Width - 2f * Inset, 1, "situation-card"));
            return screen;
        }

        private static void Content(VisualElement screen, Texture2D wall)
        {
            var page = TsScrollPage.Over(screen, "situation-page", "Stories");
            page.Head.SetTitle("The Ribeira Palace");
            page.Head.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Stories"));
            page.Head.SetEnd(true, false);
            page.View.Root.style.display = DisplayStyle.Flex;
            string[] words =
            {
                "For about 250 years the kings of Portugal lived by the river, in a palace that opened onto the square.",
                "On 1 November 1755 the ground shook, the river rose, and the palace with its library was gone by evening.",
                "Pombal's engineers drew a square open to the water, its arcades on a grid the city still walks.",
            };
            var chips = new TsChipRow { name = "situation-chips" };
            chips.Add(new TsChip("All", "filter", true));
            foreach (string kind in new[] { "Pictures", "Video", "Sound" }) chips.Add(new TsChip(kind));
            page.Body.Add(chips);
            for (int round = 0; round < 3; round++)
            {
                page.Body.Add(new TsText("The palace by the river", "title"));
                foreach (string w in words) page.Body.Add(new TsText(w, "body"));
                page.Body.Add(new TsListRow("The great earthquake", "1 November 1755") { Picture = wall, Trailing = new TsIcon(TsIcons.Forward) });
                page.Body.Add(new TsListRow("The new square", "Pombaline", "compass") { Trailing = new TsIcon(TsIcons.Forward) });
                page.Body.Add(new TsListRow("The tiles", "Blue and white, 1720", "image") { Trailing = new TsIcon(TsIcons.Forward) });
                page.Body.Add(new TsButton("Read the story"));
            }
        }

        private static void Dock(VisualElement screen)
        {
            screen.Add(ComponentGalleryLevel4.TopBar(Width));
            var dock = new TsSheet(true) { name = "situation-dock", BlockCm = _ => DockCm };
            dock.Seat(null, ComponentGallerySheet.MediaLine("situation-dock"), Services.DockHead.FilterRow);
            screen.Add(dock);
            dock.Open("demo");
            foreach (var (words, line) in new[] { ("The earthquake", "1 Nov 1755"), ("The city rises again", "1756-1775"), ("The new square", "Pombaline") })
                dock.Add(new TsListRow(words, line, "image") { Trailing = new TsIcon(TsIcons.Forward) });
        }

        private static Vector4 Placement(Texture wall, Vector3 at)
        {
            float shownW = at.x * wall.width / wall.height;
            float sx = Width / shownW, sy = Height / at.x;
            return new Vector4(sx, sy, Mathf.Clamp(at.y - sx / 2f, 0f, 1f - sx), Mathf.Clamp(1f - (at.z + sy / 2f), 0f, 1f - sy));
        }

        private static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            e.style.height = h;
        }
    }
}
