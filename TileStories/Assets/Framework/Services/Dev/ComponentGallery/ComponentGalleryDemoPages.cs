// U-AT5 demo pages: four real screens from kit parts, over the camera or plain.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The four demo pages as real page trees (U-CL K10, D-27, AT-131/136): one TsScreen each, layered the same way -- the head (the top
    // bar, then a sub-row or filters when the page has one), the body (the content panels), the foot (the nav bar, the item bar or the
    // sub-row) and, for the gallery, the screen's dock over its body, standing on the foot (DockAboveFoot). The A-rounds copy this tree; their look is the A-rounds' (design pass).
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
            dock.Add(picture);
            var hint = El(Block + "__hint");
            var ring = new TsDemoRing { name = "demo-hint" };
            hint.Add(ring);
            hint.RegisterCallback<GeometryChangedEvent>(_ => ring.Put(new Vector2(hint.layout.width * 0.62f, hint.layout.height * 0.24f), 1f));
            stage.Insert(1, hint);
            // - the dock over the body, standing on the nav bar (TsScreen.DockAboveFoot, AT-202)
            screen.Dock = dock;
            screen.DockAboveFoot = true;
            dock.Open("demo");
            screen.PageFoot.Add(NavBar(2, -1, study));
            return stage;
        }

        public static VisualElement Item(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-item", study);
            screen.PageHead.Add(TopBar("The royal procession", true, false, study));
            var body = Content(screen);
            var top = new TsPanel("glass") { name = "demo-item-panel" };
            top.AddToClassList(Block + "__panel");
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
            var actions = El(Block + "__actions");
            foreach (var (glyph, words, cta) in new[] { ("animate", "Animate" + Dot + "3", false), ("compose", "Compose", false), ("onWall", "On the wall", true), ("expand", "Full", false) })
                actions.Add(new TsIconButton(glyph, "glass", "m") { Label = words, Cta = cta, name = "demo-action-" + glyph });
            top.Add(actions);
            body.Add(top);
            var text = new TsPanel("glass") { name = "demo-item-text" };
            text.AddToClassList(Block + "__panel");
            var chevron = new TsChevron(TsChevron.Down, TsChevron.Primary) { name = "demo-item-chevron" };
            chevron.AddToClassList(Block + "__corner");
            text.Add(new TsText("1662" + Dot + "A print", "eyebrow"));
            text.Add(new TsText("The royal procession crosses the square", "title"));
            text.Add(new TsText("The twin-tower church closes the square on the left.", "body"));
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

        public static VisualElement Guide(Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            var (stage, screen) = Stage(backdrop, "demo-guide", study);
            screen.PageHead.Add(TopBar("The Ribeira Palace", false, true, study));
            var body = Content(screen);
            // - the content sits on the foot, over the camera's picture (the page's own order: hero, the guide's panel, its chips)
            body.Add(El(Block + "__grow"));
            var hero = new TsPanel("stage") { name = "demo-guide-hero" };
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
            body.Add(new TsText("See it as", "eyebrow"));
            var chips = new TsChipRow(false) { name = "demo-chips" };
            chips.Add(new TsChip("Everything", "filter", true));
            chips.Add(new TsChip("Architecture"));
            chips.Add(new TsChip("Daily life"));
            body.Add(chips);
            screen.PageFoot.Add(NavBar(-1, 0, study));
            return stage;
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

        private static VisualElement TopBar(string title, bool back, bool down, ComponentGalleryStudy.State study)
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }, () => { }) { name = "demo-topbar" };
            bar.SetTitle(title);
            bar.SetEnd(back, down);
            bar.SetDiscs("m");
            string look = Opt(study, "topbar", "capsule");
            if (look == "capsule")
            {
                bar.OverMedia = study == null || !study.Plain;
                return bar;
            }
            var band = new TsPanelBar(bar, look == "page" ? TsPanelBar.Page : TsPanelBar.Gradient, TsPanelBar.Top) { name = "demo-topband" };
            band.AddToClassList(Block + "__band");
            return band;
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
                bar.Show(new TsNavBar.Look { Fill = glass ? TsNavBar.FillGlass : TsNavBar.FillSolid, Indicator = TsNavBar.IndicatorRaised }, items);
                bar.Highlight(lit);
            });
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen + (chosen >= 0 ? 1 : 0) && chosen >= 0) bar.Choose(chosen + 1); });
            return El("cg-navbar " + Block + "__nav", bar);
        }

        private static string Opt(ComponentGalleryStudy.State study, string key, string fallback) => study != null ? study.Opt(key, fallback) : fallback;

        // The demo's stage (the camera's stand-in under the page, unless plain) and its page: a TsScreen over what the stage paints
        private static (VisualElement stage, TsScreen screen) Stage(Texture2D backdrop, string name, ComponentGalleryStudy.State study)
        {
            var stage = El(Block);
            stage.name = name;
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

        // The page's content column in its body (the layer the content panels stack in)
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
