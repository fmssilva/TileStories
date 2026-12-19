// U-CL KIT-U1/U2 (AT-263/272/274): the App tab's demo screen at the decided print's places, over the normal, sun or interior wall: level 1
// (surfaces only, lines off) or level 2 (the same surfaces with the lines and light LineRule picks, the chosen and CTA marks, the dividers).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.DevTools
{
    public static class ComponentGalleryLevels
    {
        public const float Width = 390f, Height = 844f;
        private const float PictureHeight = 1180f, PictureAtX = 0.30f, PictureAtY = 0.22f, ChosenPoint = 24f, PlainPoint = 16f, DividerInset = 0.07f;

        private static readonly Dictionary<Page, Vector4> Walls = new()
        {
            [Page.DemoLevel1] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel1Sun] = new Vector4(1.22f, 0.9f, 0.92f, 0f),
            [Page.DemoLevel1Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.DemoLevel2] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel2Sun] = new Vector4(1.22f, 0.9f, 0.92f, 0f),
            [Page.DemoLevel2Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
        };

        private static bool _lines;

        public static bool Lines(Page page) => page == Page.DemoLevel2 || page == Page.DemoLevel2Sun || page == Page.DemoLevel2Dark;

        public static bool Shows(Page page) => Walls.ContainsKey(page);

        public static VisualElement Build(Page page, Texture2D wall)
        {
            _lines = Lines(page);
            var screen = new VisualElement { name = _lines ? "level2" : "level1" };
            Place(screen, 0f, 0f, Width, Height);
            screen.AddToClassList(ComponentGalleryHarness.FixedClass);
            var world = new TsGlassSource { name = "wall" };
            Place(world, 0f, 0f, Width, Height);
            screen.Add(world);
            if (wall != null) world.Show(wall, Placement(wall), Walls[page]);

            screen.Add(Top());
            screen.Add(Disc(SurfaceStep.N2, 12f, 14f, 42f));
            screen.Add(Disc(SurfaceStep.N2, 286f, 14f, 42f));
            screen.Add(Disc(SurfaceStep.N2, 336f, 14f, 42f));
            screen.Add(Box(SurfaceDepth.Raised, SurfaceStep.N1, "round", 10f, 72f, 268f, 46f, "search"));
            screen.Add(Disc(SurfaceStep.N1, 288f, 73f, 44f));
            screen.Add(Disc(SurfaceStep.N1, 336f, 73f, 44f));
            screen.Add(Panel());
            screen.Add(Tone(SurfaceTone.Inverse, 10f, 580f, 370f, 62f, "notice"));
            screen.Add(Live());
            screen.Add(NavBar());
            return screen;
        }

        private static VisualElement Top()
        {
            var band = new VisualElement { name = "top-band" };
            band.style.position = Position.Absolute;
            band.style.left = 0f;
            band.style.top = 0f;
            band.style.width = Width;
            TsSurface.Top(band);
            return band;
        }

        private static VisualElement Panel()
        {
            var panel = Box(SurfaceDepth.Raised, SurfaceStep.Auto, "l", 8f, 136f, 374f, 432f, "panel");
            var filters = Box(SurfaceDepth.Raised, SurfaceStep.Auto, "l", 8f, 40f, 358f, 382f, "filters");
            panel.Add(filters);

            var segmented = Box(SurfaceDepth.Sunk, SurfaceStep.Auto, "round", 10f, 10f, 188f, 44f, "segmented");
            segmented.Add(Box(SurfaceDepth.Raised, SurfaceStep.Auto, "round", 3f, 3f, 90f, 38f, "chosen", SurfaceTone.Chosen));
            filters.Add(segmented);
            filters.Add(Box(SurfaceDepth.Raised, SurfaceStep.Auto, "round", 230f, 10f, 118f, 44f, "field", mark: LineMark.Chosen));
            float[] kinds = { 16f, 74f, 132f, 200f, 278f };
            foreach (float x in kinds) filters.Add(Light(x, 66f, 40f, x == kinds[0] ? LineMark.Chosen : LineMark.None));

            var well = Box(SurfaceDepth.Sunk, SurfaceStep.Auto, "l", 10f, 124f, 338f, 196f, "timeline");
            float[] keys = { 8f, 82f, 175f, 252f };
            float[] keyWidths = { 69f, 88f, 72f, 72f };
            for (int i = 0; i < keys.Length; i++) well.Add(Box(SurfaceDepth.Raised, SurfaceStep.Auto, "s", keys[i], 8f, keyWidths[i], 26f, "era"));
            float[] points = { 8f, 29f, 50f, 71f, 92f };
            if (_lines) well.Add(Divider(58f, 338f));
            foreach (float p in points) well.Add(Point(p, 58f, p == 50f, cta: p == 50f));
            var day = Box(SurfaceDepth.Raised, SurfaceStep.Auto, "m", 8f, 104f, 322f, 82f, "day");
            day.Add(Light(146f, -15f, 30f, LineMark.Path));
            float[] hours = { 9f, 37f, 65f, 92f };
            if (_lines) day.Add(Divider(44f, 322f));
            foreach (float p in hours) day.Add(Point(p, 44f, p == 37f, false, 322f));
            well.Add(day);
            filters.Add(well);

            filters.Add(Box(SurfaceDepth.Raised, SurfaceStep.Auto, "round", 10f, 332f, 136f, 36f, "order"));
            filters.Add(Light(312f, 332f, 36f));
            return panel;
        }

        private static VisualElement Live()
        {
            var live = Tone(SurfaceTone.Cta, 10f, 654f, 370f, 66f, "live");
            live.Add(Disc(SurfaceStep.Auto, 8f, 7f, 52f, mark: LineMark.Cta));
            live.Add(Disc(SurfaceStep.Auto, 322f, 15f, 36f));
            return live;
        }

        private static VisualElement NavBar()
        {
            var bar = Box(SurfaceDepth.Raised, SurfaceStep.N1, "round", 10f, 782f, 370f, 56f, "navbar");
            bar.Add(Disc(SurfaceStep.Auto, 7f, 9f, 38f, mark: LineMark.Cta));
            var chosen = Disc(SurfaceStep.Auto, 173f, -25f, 50f, SurfaceTone.Chosen);
            chosen.name = "nav-chosen";
            bar.Add(chosen);
            return bar;
        }

        private static VisualElement Box(SurfaceDepth depth, SurfaceStep step, string size, float x, float y, float w, float h, string name,
            SurfaceTone tone = SurfaceTone.Normal, LineMark mark = LineMark.None)
        {
            var box = new VisualElement { name = name };
            Place(box, x, y, w, h);
            TsSurface.Wear(box, depth, tone, step, size, _lines ? mark : LineMark.Off);
            return box;
        }

        private static VisualElement Divider(float y, float across)
        {
            var line = new TsDivider(TsDivider.Track) { name = "divider" };
            line.style.position = Position.Absolute;
            line.style.left = across * DividerInset;
            line.style.top = y;
            line.style.width = across * (1f - 2f * DividerInset);
            line.style.translate = new Translate(0f, Length.Percent(-50f));
            return line;
        }

        private static VisualElement Tone(SurfaceTone tone, float x, float y, float w, float h, string name)
        {
            var box = new VisualElement { name = name };
            Place(box, x, y, w, h);
            TsSurface.Wear(box, SurfaceDepth.Raised, tone, SurfaceStep.N1, "l", _lines ? LineMark.None : LineMark.Off);
            return box;
        }

        private static VisualElement Disc(SurfaceStep step, float x, float y, float size, SurfaceTone tone = SurfaceTone.Normal, LineMark mark = LineMark.None) =>
            Box(SurfaceDepth.Raised, step, "round", x, y, size, size, "disc", tone, mark);

        private static VisualElement Light(float x, float y, float size, LineMark mark = LineMark.None) =>
            Box(SurfaceDepth.Raised, SurfaceStep.Light, "round", x, y, size, size, "light", mark: mark);

        private static VisualElement Point(float percent, float y, bool chosen, bool cta = false, float across = 338f)
        {
            float size = chosen ? ChosenPoint : PlainPoint;
            var mark = LineMark.Bare | (chosen ? LineMark.Chosen : LineMark.None) | (cta ? LineMark.Cta : LineMark.None);
            return Box(SurfaceDepth.Raised, SurfaceStep.N3, "round", across * percent / 100f - size / 2f, y - size / 2f, size, size, chosen ? "point-chosen" : "point",
                chosen ? SurfaceTone.Chosen : SurfaceTone.Normal, mark);
        }

        private static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            e.style.height = h;
        }

        private static Vector4 Placement(Texture wall)
        {
            float shownW = PictureHeight * wall.width / wall.height;
            float x = (Width - shownW) * PictureAtX, y = (Height - PictureHeight) * PictureAtY;
            return new Vector4(Width / shownW, Height / PictureHeight, -x / shownW, (PictureHeight - Height + y) / PictureHeight);
        }
    }
}
