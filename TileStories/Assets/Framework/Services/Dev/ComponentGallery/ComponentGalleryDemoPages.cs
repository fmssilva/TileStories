// U-AT5 demo pages: real screens from kit parts (gallery, item, guide, settings, commands, timeline), over the camera or plain.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryDemoPages
    {
        public const string Block = "cg-demo";
        private const string Dot = ComponentGalleryMediaControls.Dot;

        public static VisualElement Gallery(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-gallery", study);
            screen.PageHead.Add(TopBar("The Ribeira Palace", false, true, study));
            var dock = new TsSheet(true) { name = "demo-dock", Head = DockHead.FilterRow, BlockCm = _ => 12f };
            var seg = new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { Size = "compact" };
            var field = new TsField("button") { name = "demo-field", Lead = "All" + Dot + "12", Size = "compact", Open = true };
            dock.FilterRow.Add(El(Block + "__row", seg, field));
            var panel = new TsPanel("glass") { name = "demo-filters" };
            panel.AddToClassList(Block + "__filters");
            panel.Add(Filters());
            dock.Add(panel);
            var picture = new TsMediaFrame(backdrop) { name = "demo-picture" };
            picture.AddToClassList(Block + "__picture");
            picture.AddToClassList(Measured + "-picture");
            if (Opt(study, "veil", "off") == "on") picture.Add(new TsVeil { name = "demo-veil" });
            dock.Add(picture);
            var hint = El(Block + "__hint");
            var ring = new TsDemoRing { name = "demo-hint" };
            hint.Add(ring);
            hint.RegisterCallback<GeometryChangedEvent>(_ => ring.Put(new Vector2(hint.layout.width * 0.62f, hint.layout.height * 0.24f), 1f));
            stage.Insert(1, hint);
            screen.Dock = dock;
            screen.DockAboveFoot = true;
            dock.Open("demo");
            screen.PageFoot.Add(NavBar(2, -1, study));
            return stage;
        }

        public static VisualElement TimelinePage(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-timeline", study);
            stage.AddToClassList(ComponentGalleryHarness.FixedClass);
            screen.PageHead.Add(TopBar("The Ribeira Palace", false, true, study));
            var seg = new TsSegmented(new[] { "Grid", "Timeline" }, 1, "auto") { Size = "compact" };
            var field = new TsField("button") { name = "demo-field", Lead = "All" + Dot + "20", Size = "compact" };
            var line = El(Block + "__row " + Block + "__line", seg, field);
            line.name = "demo-line";
            screen.PageHead.Add(line);
            var timeline = ComponentGalleryTimeline.Periods("demo-periods", backdrop, 4);
            timeline.AddToClassList(Block + "__periods");
            screen.PageBody.Add(timeline);
            timeline.Use(screen.PageBody);
            timeline.ScrollToLane(3, false);
            screen.PageFoot.Add(NavBar(2, -1, study));
            return stage;
        }

        public static VisualElement Item(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-item", study);
            screen.PageHead.Add(TopBar("The royal procession", true, false, study, "A print" + Dot + "1662"));
            var body = Content(screen);
            var top = new TsPanel("glass") { name = "demo-item-panel" };
            top.AddToClassList(Block + "__plate");
            var picture = new TsMediaFrame(backdrop) { name = "demo-item-picture" };
            picture.AddToClassList(Block + "__picture");
            var one = new TsPointMarker(1) { name = "demo-point-1" };
            var two = new TsPointMarker(2) { name = "demo-point-2" };
            one.AddToClassList(Block + "__point");
            two.AddToClassList(Block + "__point");
            two.AddToClassList(Block + "__point--two");
            picture.Add(one);
            picture.Add(two);
            top.Add(picture);
            top.Add(Commands("demo-commands", TsCommandRows.Floors, Slots4, new TsIconButton("eye", "glass", "m") { Label = "See through", name = "demo-see-through" }));
            body.Add(top);
            var text = new TsPanel("glass") { name = "demo-item-text" };
            text.AddToClassList(Block + "__panel");
            var chevron = new TsChevron(TsChevron.Down, TsChevron.Primary) { name = "demo-item-chevron" };
            chevron.AddToClassList(Block + "__corner");
            var head = El(Block + "__head");
            head.Add(new TsText("1662" + Dot + "A print", "eyebrow"));
            head.Add(Marked(new TsText("The royal procession crosses the square", "title")));
            text.Add(head);
            text.Add(Marked(new TsText("The twin-tower church closes the square on the left.", "body")));
            var nested = new TsPanel("raised") { Nested = true, name = "demo-item-row" };
            nested.Add(new TsListRow("Lights on at dusk", "0:20" + Dot + "loops") { Picture = backdrop, Trailing = new TsIconButton("animate", "glass", "m") });
            text.Add(nested);
            text.Add(chevron);
            body.Add(text);
            var thumbs = new List<TsItemBar.Thumb>();
            string[] marks = { "", "0:55", "3D", "360°", "⇆" };
            foreach (string m in marks) thumbs.Add(new TsItemBar.Thumb(backdrop, m));
            var bar = new TsItemBar { name = "demo-itembar" };
            bar.UseLook(new TsNavBar.Look { Fill = TsNavBar.FillGlass });
            bar.Show(thumbs, 0);
            screen.PageFoot.Add(bar);
            return stage;
        }

        private static readonly (string glyph, string words, bool cta)[] Slots4 =
            { ("animate", "Animate" + Dot + "3", false), ("compose", "Compose", false), ("onWall", "On the wall", true), ("expand", "Full", false) };

        public static VisualElement CommandsPage(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-commands-page", study);
            screen.PageHead.Add(TopBar("Command rows", true, false, study, "Audio" + Dot + "3D" + Dot + "360" + Dot + "Full"));
            var body = Content(screen);
            body.Add(Plate(backdrop, "glass", "demo-audio", Commands("demo-commands-audio", TsCommandRows.Floors,
                new[] { ("", "", false), ("compose", "Compose", false), ("onWall", "On the wall", true), ("expand", "Full", false) },
                new TsButton("1x", "outline", "s"), TsTransport.Key("back10", null, "m"), TsTransport.Key("play", null, "m"), TsTransport.Key("fwd10", null, "m"),
                new TsButton("Words", "glass", "s"))));
            body.Add(Plate(backdrop, "stage", "demo-model", Commands("demo-commands-model", TsCommandRows.Banded, Slots4,
                new TsButton("Parts" + Dot + "4", "outline", "s") { Icon = "grid" }, new TsButton("Tour" + Dot + "4", "outline", "s") { Icon = "play" })));
            body.Add(Plate(backdrop, "stage", "demo-pano", Commands("demo-commands-pano", TsCommandRows.Banded,
                new[] { ("", "", false), ("", "", false), ("onWall", "On the wall", true), ("expand", "Step in", false) },
                new TsIconButton("turnPhone", "glass", "m") { Label = "Turn with the phone" })));
            var full = Commands("demo-commands-full", TsCommandRows.One, Slots4, new TsIconButton("eye", "glass", "m") { Label = "See through" });
            screen.PageFoot.AddToClassList(Block + "__foot-wide");
            screen.PageFoot.Add(full);
            return stage;
        }

        private static TsPanel Plate(Texture2D backdrop, string kind, string name, TsCommandRows commands)
        {
            var plate = new TsPanel(kind) { name = name };
            plate.AddToClassList(Block + "__plate");
            var strip = new TsMediaFrame(backdrop) { name = name + "-picture" };
            strip.AddToClassList(Block + "__strip");
            plate.Add(strip);
            plate.Add(commands);
            return plate;
        }

        private static TsCommandRows Commands(string name, string form, (string glyph, string words, bool cta)[] slots, params VisualElement[] item)
        {
            var rows = new TsCommandRows { name = name, Form = form };
            foreach (var key in item) rows.Item.Add(key);
            foreach (var (glyph, words, cta) in slots)
                if (glyph == "") rows.AddGap();
                else rows.AddSlot(new TsIconButton(glyph, "glass", "m") { Label = words, Cta = cta, name = "demo-action-" + glyph });
            return rows;
        }

        public static VisualElement Guide(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-guide", study);
            screen.PageHead.Add(TopBar("The Ribeira Palace", false, true, study));
            var body = Content(screen);
            body.Add(El(Block + "__grow"));
            var hero = new TsPanel("plate") { name = "demo-guide-hero" };
            hero.AddToClassList(Block + "__hero");
            hero.Add(new TsText("Lisbon" + Dot + "c. 1500 to 1755", "eyebrow"));
            hero.Add(new TsText("The Ribeira Palace", "display"));
            hero.Add(new TsText("Royal Government" + Dot + "Lost", "caption"));
            body.Add(hero);
            var panel = new TileStories.Guide.GuidePanelView(TileStories.Guide.GuidePanelPlace.Card) { name = "demo-guide-panel" };
            panel.AddToClassList(Block + "__guide");
            panel.Show(new TileStories.Guide.GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Minutes = 3,
                Context = new TileStories.Guide.AskContext { Screen = TileStories.Guide.AskContextRule.ScreenCard, SectionName = "About", BlockTitle = "Quick facts" },
                Asks = new List<string> { "What happened in 1755?", "Who lived here?" },
            });
            if (study != null && study.Style == ComponentGalleryStudy.Balloons && study.Opt("comet", "off") == "hand")
            {
                var frame = panel.Children().OfType<TsRoughFrame>().FirstOrDefault();
                if (frame != null) frame.CometAt = 0.32f;
            }
            body.Add(panel);
            body.Add(new TsText("See it as", "eyebrow") { On = study != null && study.Plain ? "" : "picture" });
            var chips = new TsChipRow(false) { name = "demo-chips" };
            chips.Add(new TsChip("Everything", "filter", true));
            chips.Add(new TsChip("Architecture"));
            chips.Add(new TsChip("Daily life"));
            body.Add(chips);
            screen.PageFoot.Add(NavBar(-1, 0, study));
            if (ComponentGalleryC3Study.On(study)) ComponentGalleryC3Study.Dress(stage, study);
            return stage;
        }

        public static VisualElement SubRowPage(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-subrow-page", study);
            screen.PageHead.Add(TopBar("The Ribeira Palace", false, true, study));
            var body = Content(screen);
            var picture = new TsMediaFrame(backdrop) { name = "demo-subrow-picture" };
            picture.AddToClassList(Block + "__picture");
            body.Add(picture);
            var when = new SubRowView { Alone = true, Shown = true, EdgeLook = Opt(study, "subrow", "rule"), name = "demo-when-subrow" };
            foreach (string year in new[] { "1128", "1700", "1755", "Today" }) when.AddPeriodDot(year);
            when.ChosenDot = 2;
            when.MomentDot = 2;
            var inner = when.AddInner("1 NOVEMBER 1755" + Dot + "4");
            foreach (var (hour, on) in new[] { ("9:40", true), ("10:00", false), ("11:00", false) }) when.AddInnerDot(inner, hour, on);
            body.Add(when);
            body.Add(El(Block + "__grow"));
            var kinds = new SubRowView { Alone = true, Shown = true, EdgeLook = Opt(study, "subrow", "rule"), name = "demo-media-subrow" };
            foreach (var (words, icon) in new[] { ("Gallery", "image"), ("Then & now", "compare"), ("3D", "model3d"), ("360°", "compass") })
                kinds.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            kinds.ChosenKind = 0;
            screen.PageFoot.Add(El(Block + "__subrow", kinds));
            screen.PageFoot.Add(NavBar(2, -1, study));
            return stage;
        }

        public static VisualElement World(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-world", study);
            var row = El(Block + "__world-row " + TsSurface.OverWorldClass);
            row.name = "demo-world-row";
            screen.PageHead.Add(row);
            var search = new TileStories.Find.SearchOverlayView(row);
            ComponentGalleryC3Study.Mark(search.Field);
            var trail = El(Block + "__world-trail");
            foreach (string icon in new[] { "gear", "ar" })
            {
                var top = new TsIconButton(icon, "glass", "m") { name = "demo-world-" + icon };
                ComponentGalleryC3Study.Mark(top);
                trail.Add(top);
            }
            row.Add(trail);
            var zoom = El(Block + "__world-zoom " + TsSurface.OverWorldClass);
            zoom.name = "demo-world-zoom";
            foreach (string icon in new[] { "add", "expand", "minus" })
            {
                var disc = new TsIconButton(icon, "glass", "m") { name = "demo-zoom-" + icon };
                ComponentGalleryC3Study.Mark(disc);
                zoom.Add(disc);
            }
            stage.Add(zoom);
            screen.PageFoot.Add(MainBar());
            if (ComponentGalleryC3Study.On(study)) ComponentGalleryC3Study.Dress(stage, study);
            return stage;
        }

        private static VisualElement MainBar()
        {
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon) in new[] { ("Explore", "list"), ("", "sparkles"), ("You", "user") })
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, "--ts-accent"),
                    ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") });
            var bar = new TsNavBar { name = "demo-world-bar" };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(TsNavBar.WorldLook(), items);
                bar.Highlight(1);
            });
            return El("cg-navbar " + Block + "__nav " + TsSurface.OverWorldClass, bar);
        }

        public static VisualElement Settings(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-settings", study);
            screen.PageHead.Add(TopBar("Settings", true, false, study));
            var panel = new TsPanel("glass") { name = "demo-settings-panel" };
            panel.AddToClassList(Block + "__panel");
            panel.Add(new TsText("Look", "eyebrow"));
            panel.Add(new TsSegmented(new[] { "Premium", "Playful" }, 0, "auto") { name = "demo-seg-look" });
            panel.Add(new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(true) });
            panel.Add(new TsListRow("Sound", "", "sound") { Trailing = new TsSwitch(false) });
            var sub = new TsPanel("raised") { Nested = true, name = "demo-settings-sub" };
            sub.AddToClassList(Block + "__sub");
            sub.Add(new TsSlider("Text size", 0.46f) { name = "demo-slider" });
            sub.Add(new TsListRow("Language", "English", "chat") { Trailing = new TsChevron(TsChevron.Right, TsChevron.Secondary) });
            panel.Add(sub);
            panel.Add(El(Block + "__line", new TsButton("Save", "main"), new TsButton("Map", "glass") { Icon = "compass" }));
            Content(screen).Add(panel);
            screen.PageFoot.Add(SubRow(study));
            return stage;
        }

        private static SubRowView SubRow(ComponentGalleryStudy.State study)
        {
            var sub = new SubRowView { Alone = true, Shown = true, EdgeLook = Opt(study, "subrow", "rule"), name = "demo-subrow" };
            foreach (var (words, icon) in new[] { ("Gallery", "image"), ("Then & now", "compare"), ("3D", "model3d"), ("360°", "compass") })
                sub.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            sub.ChosenKind = 0;
            foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 1;
            return sub;
        }

        private static SubRowView Filters()
        {
            var sub = new SubRowView { Alone = true, Shown = true, Head = true, name = "demo-filter-subrow" };
            foreach (var (words, icon) in new[] { ("All", "grid"), ("3D", "model3d"), ("360°", "compass"), ("Animations", "animate"), ("Then & now", "compare") })
                sub.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            sub.ChosenKind = 0;
            sub.Kinds[3].Cta = true;
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE" }) sub.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1700", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 2;
            sub.MomentDot = 2;
            var inner = sub.AddInner("1 NOVEMBER 1755" + Dot + "4");
            inner.Add(El("cg-line", new TsText("9:40", "caption"), new TsText("10:00", "caption"), new TsText("11:00", "caption")));
            return sub;
        }

        private static VisualElement TopBar(string title, bool back, bool down, ComponentGalleryStudy.State study, string subtitle = "")
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }, () => { }) { name = "demo-topbar" };
            bar.SetTitle(title);
            bar.SetEnd(back, down);
            bar.SetDiscs("m");
            if (subtitle != "") bar.Subtitle = subtitle;
            bar.Surface = TsPanelBar.Gradient;
            return bar.Band;
        }

        private static readonly (string words, string icon, string family)[] Groups =
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        internal static VisualElement NavBar(int chosen, int lit, ComponentGalleryStudy.State study = null)
        {
            var items = new List<TsNavBar.ItemLook> { new() { Words = "Guide", Icon = "sparkles", SelectedIcon = "sparkles", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") } };
            foreach (var (words, icon, family) in Groups)
            {
                string token = "--ts-family-" + family;
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = token, ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
            }
            string look = Opt(study, "navbar", "today");
            var bar = new TsNavBar { name = "demo-navbar" };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bool glass = look != "today" || !bar.Playful;
                string fill = look.StartsWith(ClearStudy) ? ClearStudyFill(look) : glass ? TsNavBar.FillGlass : TsNavBar.FillSolid;
                bar.Show(new TsNavBar.Look { Fill = fill, Indicator = TsNavBar.IndicatorRaised }, items);
                bar.Highlight(lit);
                if (look.StartsWith(ClearStudy)) ClearStudyLook(bar, look, study);
            });
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen + (chosen >= 0 ? 1 : 0) && chosen >= 0) bar.Choose(chosen + 1); });
            return El("cg-navbar " + Block + "__nav", bar);
        }

        private const string ClearStudy = "clear-";

        private static string ClearStudyFill(string look) =>
            look == "clear-solid" ? TsNavBar.FillSolid : look == "clear-frost" ? TsNavBar.FillGlass : TsNavBar.FillClear;

        private static void ClearStudyLook(TsNavBar bar, string look, ComponentGalleryStudy.State study)
        {
            if (!ThemeController.TryResolverFor(bar, out var theme)) return;
            bool dark = ThemeController.IsDark(bar);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            VisualElement stage = bar;
            while (stage.parent != null && !stage.ClassListContains(Block)) stage = stage.parent;
            if (look == "clear-frost" && theme.TryColour("--ts-navbar-glass", out var face))
            {
                string[] frost = Opt(study, "frost", "0.72 0.72").Split(' ');
                face.a = float.Parse(frost[dark && frost.Length > 1 ? 1 : 0], inv);
                bar.Frame.FaceOverride = face;
            }
            if (look != "clear-scrim") return;
            bar.Halo = true;
            bar.SetOverHero(true);
            bar.Frame.style.display = DisplayStyle.None;
            if (!theme.TryColour("--ts-chrome-glass-hero", out var ink)) return;
            ink.a = 1f;
            string[] ramp = Opt(study, "ramp", "0.35 0.82 0.94").Split(' ');
            var painter = new TileStories.LookKit.FadePainter(new TileStories.LookKit.FadeOptions(new List<TileStories.LookKit.FadeStop>()));
            var scrim = new VisualElement { name = "demo-nav-scrim", pickingMode = PickingMode.Ignore };
            scrim.AddManipulator(painter);
            scrim.style.position = Position.Absolute;
            scrim.style.left = scrim.style.right = scrim.style.bottom = 0f;
            stage.Insert(Mathf.Min(1, stage.childCount), scrim);
            float Rise() => 1.6f * bar.BarHeight;
            scrim.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float top = Mathf.Clamp01(Rise() / Mathf.Max(1f, e.newRect.height));
                painter.Options = new TileStories.LookKit.FadeOptions(TsFade.Stops(string.Format(inv, "0 0, {0} {1}, {2} {3}, 1 {4}",
                    top * 0.5f, ramp[0], top, ramp[1], ramp[2]), ink, e.newRect.height));
            });
            bar.RegisterCallback<GeometryChangedEvent>(_ => scrim.style.height = Rise() + bar.BarHeight + bar.resolvedStyle.marginBottom);
        }

        public const string Measured = "cg-measured";

        private static void Measure(VisualElement stage, string variant)
        {
            IVisualElementScheduledItem pending = null;
            stage.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                pending?.Pause();
                pending = stage.schedule.Execute(() =>
                {
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    var o = stage.worldBound;
                    var parts = new List<string>();
                    void Add(VisualElement e, string what, string ink)
                    {
                        var r = e.worldBound;
                        if (e.panel == null || r.width < 1f || e.resolvedStyle.display == DisplayStyle.None) return;
                        parts.Add(string.Format(inv, "{0}|{1}|{2:0.#}|{3:0.#}|{4:0.#}|{5:0.#}|{6}", what, (e as TextElement)?.text?.Replace("|", "/").Replace(";", ",") ?? e.name,
                            r.x - o.x, r.y - o.y, r.width, r.height, ink));
                    }
                    string Ink(VisualElement e) => "#" + ColorUtility.ToHtmlStringRGB(e.resolvedStyle.color);
                    stage.Query<TextElement>(className: TsNavBar.Block + "__label").ForEach(l => Add(l, "nav", Ink(l)));
                    stage.Query<TextElement>(className: "ts-chip__words").ForEach(l => Add(l, "chip", Ink(l)));
                    stage.Query<TextElement>(className: Measured).ForEach(l => Add(l, "text", Ink(l)));
                    stage.Query<VisualElement>(className: Measured + "-picture").ForEach(p => Add(p, "picture", "none"));
                    TsLog.Info(string.Format(inv, "[U-CL A5] measure {0} {1} {2} {3} stage {4:0.#}x{5:0.#} :: {6}", variant, stage.name,
                        ThemeController.IsPlayful(stage) ? "playful" : "premium", ThemeController.IsDark(stage) ? "dark" : "light", o.width, o.height,
                        string.Join(";", parts)));
                }).StartingIn(200);
            });
        }

        private static TsText Marked(TsText words)
        {
            words.AddToClassList(Measured);
            return words;
        }

        private static string Opt(ComponentGalleryStudy.State study, string key, string fallback) => study != null ? study.Opt(key, fallback) : fallback;

        private static (VisualElement stage, TsScreen screen) Stage(Texture2D backdrop, string name, ComponentGalleryStudy.State study)
        {
            var stage = El(Block);
            stage.name = name;
            if (study?.Current != null) Measure(stage, study.Current.Family + study.Current.Key);
            if (study == null || !study.Plain)
            {
                var pic = El("cg-pic");
                if (backdrop != null) pic.style.backgroundImage = backdrop;
                stage.Add(pic);
            }
            var screen = new TsScreen(TsScreen.OverForm) { name = name + "-screen" };
            screen.AddToClassList(Block + "__screen");
            stage.Add(screen);
            return (stage, screen);
        }

        private static VisualElement Content(TsScreen screen)
        {
            var content = El(Block + "__content");
            screen.PageBody.Add(content);
            return content;
        }

        private static VisualElement El(string cls, params VisualElement[] kids)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) if (c != "") e.AddToClassList(c);
            foreach (var k in kids) e.Add(k);
            return e;
        }
    }
}
