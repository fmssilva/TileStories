// The App tab's demo screens, level by level, over a wall.
// AT-263/272/274/266, at the decided print's places over the normal or interior wall: level 1 (surfaces only), level 2 (lines and light, dividers),
// level 3 (the kit's elements), level 4 (bars and rows: ComponentGalleryLevel4); U-KIT-SEP-1: the Separators page (ComponentGallerySeparators).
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
        private const float PictureHeight = 1180f, PictureAtX = 0.30f, PictureAtY = 0.22f, DividerInset = 0.07f;
        // the level-1 board's surface points (raw boxes at the decided print's places); the kit's TsStatusDot sizes itself (--ts-dot-event)
        private const float ChosenPoint = 24f, PlainPoint = 16f;

        private static readonly Dictionary<Page, Vector4> Walls = new()
        {
            [Page.DemoLevel1] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel1Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.DemoLevel2] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel2Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.DemoLevel3] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel3Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.DemoDiscStates] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel4] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoLevel4Dark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.DemoComponents] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoMessages] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoTopBars] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoTopBarsMore] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoTopBarsPage] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoTopBarsShapes] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoSeparators] = new Vector4(1f, 1f, 1f, 0f),
            [Page.DemoSeparatorsDark] = new Vector4(0.42f, 0.8f, 1f, 0f),
        };

        private static bool _lines, _elements, _components;

        public static bool Lines(Page page) => page == Page.DemoLevel2 || page == Page.DemoLevel2Dark || Separators(page) || Elements(page);

        public static bool Separators(Page page) => page == Page.DemoSeparators || page == Page.DemoSeparatorsDark;

        public static bool Elements(Page page) => page == Page.DemoLevel3 || page == Page.DemoLevel3Dark || page == Page.DemoDiscStates || Components(page);

        public static bool Components(Page page) => page == Page.DemoLevel4 || page == Page.DemoLevel4Dark || page == Page.DemoComponents
            || page == Page.DemoMessages || System.Array.IndexOf(ComponentGalleryLevel4.TopBarPages, page) >= 0;

        public static bool Shows(Page page) => Walls.ContainsKey(page);

        public static VisualElement Build(Page page, Texture2D wall)
        {
            _lines = Lines(page);
            _elements = Elements(page);
            _components = Components(page);
            var screen = new VisualElement { name = _components ? "level4" : _elements ? "level3" : _lines ? "level2" : "level1" };
            Place(screen, 0f, 0f, Width, Height);
            screen.AddToClassList(ComponentGalleryHarness.FixedClass);
            var world = new TsGlassSource { name = "wall" };
            Place(world, 0f, 0f, Width, Height);
            screen.Add(world);
            if (wall != null) world.Show(wall, Placement(wall), Walls[page]);

            if (page == Page.DemoComponents) return ComponentGalleryLevel4.Parts(screen);
            if (page == Page.DemoMessages) return ComponentGalleryLevel4.Messages(screen);
            if (System.Array.IndexOf(ComponentGalleryLevel4.TopBarPages, page) >= 0) return ComponentGalleryLevel4.TopBars(screen, page);
            if (Separators(page)) return ComponentGallerySeparators.Build(screen);
            if (!_components) screen.Add(Top());
            if (page == Page.DemoDiscStates) return DiscStates(screen);
            if (_elements) return Level3(screen);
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

        private static VisualElement Level3(VisualElement screen)
        {
            if (_components) screen.Add(ComponentGalleryLevel4.TopBar(Width));
            else
            {
                screen.Add(At(Element(new TsIconButton(TsIcons.Close), "top-close"), 12f, 14f));
                screen.Add(At(new TsText("The Ribeira Palace", "title") { name = "top-title" }, 66f, 22f));
                screen.Add(At(Element(new TsIconButton(TsIcons.Map), "top-map"), 286f, 14f));
                screen.Add(At(Element(new TsIconButton(TsIcons.Down), "top-more"), 336f, 14f));
            }

            var kit = _components ? new TsFilterPanel("Media") { name = "panel" } : null;
            var panel = kit ?? Box(SurfaceDepth.Raised, SurfaceStep.Auto, "l", 8f, 136f, 374f, 432f, "panel");
            if (kit != null) At(kit, 8f, 136f, 374f);
            else panel.Add(At(new TsText("— Media", "eyebrow") { name = "panel-title" }, 18f, 14f));
            var filters = kit?.Inner ?? Box(SurfaceDepth.Raised, SurfaceStep.Auto, "l", 8f, 40f, 358f, 382f, "filters");
            if (kit == null) panel.Add(filters);
            var segmented = new TsSegmented(new[] { "Grid", "Timeline" }, 0) { name = "segmented" };
            var all = new TsField("button") { name = "field", Lead = "All", Rest = " · 12", Open = true };
            if (kit != null) kit.SetHead(segmented, all); // the kit's filter panel lays its head out
            else
            {
                filters.Add(At(segmented, 10f, 10f, 188f));
                filters.Add(At(all, 230f, 10f, 118f));
            }
            string[] kinds = { TsIcons.Grid, TsIcons.Model3d, TsIcons.TurnModel, TsIcons.Film, TsIcons.Compare };
            string[] kindWords = { "All", "3D", "360°", "Animations", "Then & now" };
            float[] kindX = { 16f, 74f, 132f, 200f, 278f };
            for (int i = 0; i < kinds.Length; i++)
            {
                var kind = Element(new TsIconButton(kinds[i]) { Minor = true, Named = true, Label = kindWords[i], Selected = i == 0 }, i == 0 ? "kind-chosen" : "kind");
                if (kit == null) filters.Add(At(kind, kindX[i], 66f));
            }

            var well = Box(SurfaceDepth.Sunk, SurfaceStep.Auto, "l", 10f, 124f, 338f, 196f, "timeline");
            string[] eras = { "Medieval", "The palace", "Pombaline", "Modern" };
            float[] keys = { 8f, 82f, 175f, 252f };
            float[] keyWidths = { 69f, 88f, 72f, 72f };
            for (int i = 0; i < keys.Length; i++) well.Add(Key(eras[i], keys[i], 8f, keyWidths[i]));
            well.Add(Divider(58f, 338f));
            string[] years = { "1128", "1700", "1755", "1800", "Today" };
            float[] points = { 8f, 29f, 50f, 71f, 92f };
            for (int i = 0; i < points.Length; i++)
            {
                well.Add(TimePoint(points[i], 58f, points[i] == 50f, points[i] == 50f, 338f));
                well.Add(Word(years[i], 338f * points[i] / 100f, 74f, points[i] == 50f));
            }
            var day = Box(SurfaceDepth.Raised, SurfaceStep.Auto, "m", 8f, 104f, 322f, 82f, "day");
            day.Add(At(Element(new TsChevron(TsChevron.Up, TsChevron.Secondary), "chevron-path"), 146f, -15f));
            day.Add(At(new TsText("1 November 1755 · 4", "eyebrow") { name = "day-title" }, 12f, 8f));
            day.Add(Divider(44f, 322f));
            string[] hours = { "9:40", "10:00", "11:00", "2 Nov" };
            float[] hourAt = { 9f, 37f, 65f, 92f };
            for (int i = 0; i < hourAt.Length; i++)
            {
                day.Add(TimePoint(hourAt[i], 44f, hourAt[i] == 37f, false, 322f));
                day.Add(Word(hours[i], 322f * hourAt[i] / 100f, 58f, hourAt[i] == 37f));
            }
            well.Add(day);
            if (kit != null)
            {
                kit.SetBody(ComponentGalleryLevel4.Rows(kinds, kindWords, eras, years));
                kit.SetFoot(new TsButton("Story order") { Act = TsButton.SecondaryAct, Icon = TsIcons.Order, name = "order" }, "12 shown");
            }
            else
            {
                filters.Add(well);
                filters.Add(At(new TsButton("Story order") { Act = TsButton.SecondaryAct, Icon = TsIcons.Order, name = "order" }, 10f, 332f));
                filters.Add(At(new TsText("12 shown", "small") { name = "count" }, 236f, 342f));
                filters.Add(At(Element(new TsChevron(TsChevron.Up, TsChevron.Secondary), "chevron"), 312f, 332f));
            }
            screen.Add(panel);

            if (_components) screen.Add(ComponentGalleryLevel4.Notice(10f, 580f, 370f));
            else
            {
                var notice = Tone(SurfaceTone.Inverse, 10f, 580f, 370f, 62f, "notice");
                var state = new TsStatusDot("disc", "warn") { Icon = TsIcons.Offline, name = "notice-dot" };
                notice.Add(At(state, 14f, 15f));
                notice.Add(At(new TsText("You're offline", "label") { name = "notice-title" }, 60f, 12f));
                notice.Add(At(new TsText("The wall still works.", "small") { name = "notice-body" }, 60f, 34f));
                notice.Add(At(new TsButton("OK") { Act = TsButton.QuietAct, name = "notice-ok" }, 312f, 14f));
                screen.Add(notice);
            }

            if (_components)
            {
                var mini = new TsMini { name = "live" };
                mini.Guide(new TsAvatarButton() { name = "azu", BadgeShown = false }, "Showing you", "The tall tower was its Torreão.", null);
                mini.style.position = Position.Absolute;
                mini.style.left = 10f;
                mini.style.top = 654f;
                mini.style.width = 370f;
                screen.Add(mini);
                screen.Add(ComponentGalleryLevel4.CardBar(10f, 782f - ComponentGalleryLevel4.BarRoom, 370f, 3));
                return screen;
            }
            var live = Tone(SurfaceTone.Cta, 10f, 654f, 370f, 66f, "live");
            live.Add(At(new TsAvatarButton() { name = "azu", BadgeShown = false }, 8f, 7f));
            live.Add(At(new TsText("Showing you", "eyebrow") { name = "live-eyebrow" }, 72f, 14f));
            live.Add(At(new TsText("The tall tower was its Torreão.", "label") { name = "live-title" }, 72f, 32f));
            live.Add(At(Element(new TsChevron(TsChevron.Up, TsChevron.Secondary), "live-chevron"), 322f, 15f));
            screen.Add(live);

            var bar = Box(SurfaceDepth.Raised, SurfaceStep.N1, "round", 10f, 782f, 370f, 56f, "navbar");
            bar.Add(At(new TsAvatarButton() { Minor = true, name = "nav-guide", BadgeShown = false }, 7f, 9f));
            string[] items = { TsIcons.About, TsIcons.Sources, TsIcons.Media, TsIcons.Rating, TsIcons.Visit };
            string[] words = { "About", "Stories", "Media", "Games", "Visit" };
            string[] groups = { "about", "stories", "media", "play", "visit" };
            float[] itemX = { 66f, 122f, 173f, 236f, 292f };
            for (int i = 0; i < items.Length; i++)
            {
                bool chosen = i == 2;
                var item = Element(new TsIconButton(items[i]) { Act = chosen ? TsIconButton.SecondaryAct : TsIconButton.QuietAct, Lead = chosen, Minor = !chosen, Named = true, Label = words[i], Group = groups[i], Strong = chosen }, chosen ? "nav-chosen" : "nav-item");
                bar.Add(At(item, itemX[i], chosen ? -25f : -3f));
            }
            screen.Add(bar);
            return screen;
        }

        private static VisualElement DiscStates(VisualElement screen)
        {
            var sheet = Box(SurfaceDepth.Raised, SurfaceStep.N1, "l", 8f, 136f, 374f, 500f, "states");
            // the picks this page shows (App tab › Elements: disc-light, chevron-accent, chevron-cta): the chevron lines from the Options file,
            // the light disc in its host (a sub-row's kinds wear the light step; the kit sets it, never this page)
            sheet.Add(At(Element(ComponentGalleryOptions.ChevronLine(TsChevron.Down, ButtonStateRule.ChevronLine.Accent), "chevron-accent"), 30f, 20f));
            var light = new SubRowView { Shown = true, name = "light-row" };
            light.AddKind("Media", TsIcons.Media);
            light.AddKind("3D", TsIcons.Model3d);
            light.ChosenKind = 0;
            sheet.Add(At(light, 100f, 6f, 180f));
            sheet.Add(At(Element(ComponentGalleryOptions.ChevronLine(TsChevron.Up, ButtonStateRule.ChevronLine.Cta), "chevron-cta"), 300f, 20f));
            string[] names = { "normal", "coloured", "chosen", "cta", "disabled", "cta-chosen" };
            string[] glyphs = { TsIcons.Film, TsIcons.Sources, TsIcons.Play, TsIcons.Map, TsIcons.Film, TsIcons.Spark };
            for (int i = 0; i < names.Length; i++)
            {
                var disc = new TsIconButton(glyphs[i]) { Named = true, Label = names[i] };
                if (names[i] == "disabled") disc.SetEnabled(false);
                if (names[i] == "coloured") disc.Group = "stories";
                if (names[i] == "chosen" || names[i] == "cta-chosen") disc.Strong = true;
                if (names[i] == "cta" || names[i] == "cta-chosen") disc.Cta = true;
                sheet.Add(At(Element(disc, "state-" + names[i]), 10f + (i % 4) * 90f, 100f + (i / 4) * 100f));
            }
            string[] sizes = { "s", "m", "l" };
            for (int i = 0; i < sizes.Length; i++)
                sheet.Add(At(Element(ComponentGalleryOptions.SizedDisc(TsIcons.Media, sizes[i]), "size-" + sizes[i]), 10f + i * 90f, 300f));
            sheet.Add(At(Element(new TsChip("Tiles"), "chip"), 16f, 430f));
            sheet.Add(At(Element(new TsChip("Azulejo", "filter", true), "chip-on"), 96f, 430f));
            sheet.Add(At(Element(new TsBadge("NEW", "strong"), "badge"), 206f, 436f));
            sheet.Add(At(Element(new TsProgress("bar", 0.6f), "progress"), 266f, 446f, 90f));
            screen.Add(sheet);
            return screen;
        }

        private static T Element<T>(T element, string name) where T : VisualElement
        {
            element.name = name;
            return element;
        }

        private static VisualElement Key(string words, float x, float y, float w)
        {
            // the sub-row's period key as SubRowView.AddPeriodKey builds it: its frame, the key's pick, the key-label role; the kit sizes it
            var key = new TsPressable(SubRowView.Block + "__key", null) { name = "era" };
            key.Add(TsParts.Frame());
            TsPeriodKey.Wear(key);
            var label = new TsText(words, "key-label") { UnityBox = true, pickingMode = PickingMode.Ignore };
            label.AddToClassList(SubRowView.Block + "__key-words");
            key.Add(label);
            return At(key, x, y, w);
        }

        private static VisualElement TimePoint(float percent, float y, bool chosen, bool cta, float across)
        {
            // the dot sizes itself (TsStatusDot: chosen or plain); the board only places its centre
            var dot = new TsStatusDot("event") { name = chosen ? "point-chosen" : "point", On = chosen, Cta = cta };
            dot.style.position = Position.Absolute;
            dot.style.left = across * percent / 100f;
            dot.style.top = y;
            dot.style.translate = new Translate(Length.Percent(-50f), Length.Percent(-50f));
            return dot;
        }

        private static VisualElement Word(string words, float centre, float y, bool chosen)
        {
            var text = new TsText(words, chosen ? "small-label" : "small") { name = "word" }; // the chosen year in the bold small role
            text.style.position = Position.Absolute;
            text.style.left = centre;
            text.style.top = y;
            text.style.translate = new Translate(Length.Percent(-50f), 0f);
            return text;
        }

        private static T At<T>(T e, float x, float y, float w = float.NaN) where T : VisualElement
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            if (!float.IsNaN(w)) e.style.width = w;
            return e;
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
            TsSurface.Wear(box, SurfaceDepth.Raised, tone, SurfaceStep.N1, mark: _lines ? LineMark.None : LineMark.Off);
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
