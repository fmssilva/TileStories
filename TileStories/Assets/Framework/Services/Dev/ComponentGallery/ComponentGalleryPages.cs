using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's pages: the kit's families and the entry screens, kit views only.
    // The ComponentGallery's pages, built from the kit's views only (Phase A, fabricated words from the Lab's English): the kit's
    // families in their states, and the entry screens -- Start, Hello, Choose, the consent panel, Settings -- as the Lab's m20 prints
    // draw them. The real screens (AppShell, M2) take their words from the string tables.
    public static class ComponentGalleryPages
    {
        public static VisualElement Build(ComponentGalleryHarness.Page page, Texture2D backdrop)
        {
            switch (page)
            {
                case ComponentGalleryHarness.Page.Start: return Start(backdrop);
                case ComponentGalleryHarness.Page.Hello: return Hello();
                case ComponentGalleryHarness.Page.Choose: return Choose();
                case ComponentGalleryHarness.Page.Consent: return Consent(backdrop);
                case ComponentGalleryHarness.Page.Settings: return Settings();
                default: return Kit();
            }
        }

        private static VisualElement El(string cls, params VisualElement[] kids)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) if (c != "") e.AddToClassList(c);
            foreach (var k in kids) e.Add(k);
            return e;
        }

        private static VisualElement Section(string title, params VisualElement[] kids)
        {
            var s = El("cg-section", new TsText(title, "eyebrow"));
            foreach (var k in kids) s.Add(k);
            return s;
        }

        private static VisualElement Row(params VisualElement[] kids) => El("cg-line", kids);

        private static VisualElement Labeled(string under, VisualElement part) => El("cg-cell", part, new TsText(under, "caption"));

        // ----- the kit: every family in its states -----
        private static VisualElement Kit()
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            var main = new TsButton("Open the story");
            var pressed = new TsButton("Open the story") { ShowPressed = true };
            var disabled = new TsButton("Open the story");
            disabled.SetEnabled(false);
            var focused = new TsButton("Open the story") { ShowFocus = true };
            scroll.Add(Section("Buttons",
                new TsText("Button", "title"),
                Row(Labeled("Normal", main), Labeled("Pressed", pressed)),
                Row(Labeled("Disabled", disabled), Labeled("Focused", focused)),
                Row(Labeled("Tonal", new TsButton("Save", "tonal") { Icon = "heart" }), Labeled("Glass", new TsButton("Map", "glass") { Icon = "compass" }), Labeled("Outline", new TsButton("Map", "outline"))),
                Row(Labeled("Text", new TsButton("See all", "text")), Labeled("Soft", new TsButton("Skip", "soft"))),
                Row(Labeled("S 40", new TsButton("Small", "main", "s")), Labeled("M 48", new TsButton("Regular")), Labeled("L 56", new TsButton("Large", "main", "l"))),
                new TsButton("Put it on the wall") { Full = true },
                Row(Labeled("Icon buttons", new TsIconButton("search")), Labeled("Solid", new TsIconButton("gear", "solid")), Labeled("Main", new TsIconButton("play", "main")), new TsIconButton("tour") { Label = "Tour" })));

            var family = new TsChip("Family", "filter", true);
            family.Dot(true, "ts-dot--stories");
            var history = new TsChip("History");
            history.Dot(true, "ts-dot--play");
            var art = new TsChip("Art", "filter", true);
            art.Dot(true, "ts-dot--media");
            scroll.Add(Section("Chips",
                new TsText("Chip", "title"),
                Row(family, history, art),
                Row(new TsChip("Who built it?", "suggestion"), new TsChip("Tell me more", "suggestion") { Icon = "spark" }),
                Row(new TsChip("Speed", "suggestion") { Value = "1x" }, Labeled("Pressed", new TsChip("Story", "filter", true) { ShowPressed = true }))));

            var on = new TsSwitch(true);
            scroll.Add(Section("Controls and lists",
                new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) },
                new TsListRow("Sound", "", "sound") { Trailing = on },
                new TsListRow("Language", "English", "chat") { Trailing = new TsIcon("chev") }));

            var solid = new TsPanel("solid");
            solid.Add(new TsText("Before you start", "eyebrow"));
            solid.Add(new TsText("A solid panel", "heading"));
            solid.Add(new TsText("It holds a block of content on the panel ground.", "body"));
            var glass = new TsPanel("glass");
            glass.Add(new TsText("Glass: the dense tint", "label"));
            var ink = new TsPanel("ink");
            ink.Add(new TsText("Ink: the inverse plate", "label"));
            var nested = new TsPanel("nested") { Nested = true };
            nested.Add(new TsText("Nested, flat", "caption"));
            solid.Add(nested);
            scroll.Add(Section("Surfaces", solid, glass, ink));

            scroll.Add(Section("Messages",
                new TsNotice("You are offline: the stories you saved still play.", "system", "warn"),
                new TsNotice("Saved to your album.", "system", "ok"),
                new TsNotice("Tap a tile to hear its story.", "toast"),
                Row(new TsDots(3, 1), new TsTiles())));

            var list = new TsChoice("list");
            list.AddOption("Expert", "Dates, sources and the details", "expert");
            list.AddOption("Fun", "Short stories, games and a playful guide", "people");
            list.Select(0);
            var grid = new TsChoice("grid");
            grid.AddOption("Premium", "Calm and elegant", "spark");
            grid.AddOption("Playful", "Hand-drawn and fun", "sparkles");
            grid.Select(1);
            scroll.Add(Section("Choices", list, grid));

            scroll.Add(Section("Type",
                new TsText("TileStories", "display-xl"), new TsText("Make the visit yours", "display"), new TsText("A title", "title"),
                new TsText("A heading", "heading"), new TsText("Body: the words a block tells, in the body face.", "body"),
                new TsText("A label", "label"), new TsText("A caption under a picture", "caption"), new TsText("An eyebrow", "eyebrow")));

            var icons = El("cg-icons");
            foreach (var key in UiIcons.All.Keys) icons.Add(new TsIcon(key));
            scroll.Add(Section("Icons", icons));
            return scroll;
        }

        // ----- Start: the wall's picture under a shade, the app's name, the tiles loader, Start -----
        private static VisualElement Start(Texture2D backdrop)
        {
            var page = El("cg-screen cg-start");
            var pic = El("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            page.Add(pic);
            page.Add(El("cg-shade"));
            page.Add(El("cg-start__in",
                new TsText("Lisbon · before 1755", "eyebrow"),
                new TsText("TileStories", "display-xl"),
                new TsText("The city before the earthquake, on twenty metres of tiles.", "body"),
                new TsTiles(),
                new TsText("Painting the tiles... mind your head on the 3D.", "caption"),
                new TsButton("Start", "main", "l") { Full = true, OverMedia = true }));
            return page;
        }

        // ----- Hello: the guide greets (the mascot is the Guide's 3D view: a disc stands in here) -----
        private static VisualElement Hello()
        {
            var lang = El("cg-seg", new TsChip("EN", "filter", true), new TsChip("PT"));
            return El("cg-screen cg-flow",
                El("cg-head", new TsDots(3, 0), lang),
                El("cg-hello", El("cg-mascot", new TsIcon("sparkles")), new TsText("Olá!", "display"), new TsText("I'm your guide to Lisbon's tiles.", "body")),
                El("cg-foot", new TsButton("Let's go") { Full = true }, new TsButton("Show me how it works", "outline") { Full = true }, new TsButton("Skip", "text")));
        }

        // ----- Choose: the quick icons, the welcome, the look and who is exploring -----
        private static VisualElement Choose()
        {
            var looks = new TsChoice("grid");
            looks.AddOption("Premium", "Calm and elegant", "spark");
            looks.AddOption("Playful", "Hand-drawn and fun", "sparkles");
            looks.Select(0);
            var who = new TsChoice("list");
            who.AddOption("Expert", "Dates, sources and the details", "expert");
            who.AddOption("Fun", "Short stories, games and a playful guide", "people");
            who.Select(0);
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-screen");
            scroll.Add(El("cg-flow",
                El("cg-head", new TsDots(3, 1)),
                Row(new TsChip("Light", "suggestion") { Icon = "sun" }, new TsChip("EN", "suggestion") { Icon = "chat" }, new TsChip("M", "suggestion") { Icon = "lines" }),
                new TsText("Welcome to the Grande Panorama", "eyebrow"),
                new TsText("Make the visit yours", "display"),
                new TsText("Pick a look", "eyebrow"), looks,
                new TsText("Who's exploring?", "eyebrow"), who,
                new TsText("Exploring together? Pick the youngest. You can switch anytime.", "caption"),
                new TsText("You can change all of this later in Settings.", "caption"),
                new TsButton("Let's go") { Full = true },
                new TsButton("Skip", "text")));
            return scroll;
        }

        // ----- the consent panel over the camera's view -----
        private static VisualElement Consent(Texture2D backdrop)
        {
            var page = El("cg-screen cg-start");
            var pic = El("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            page.Add(pic);
            var panel = new TsPanel("solid");
            panel.AddToClassList("cg-consent");
            panel.Add(new TsText("Before you start", "eyebrow"));
            panel.Add(new TsText("Help us make this visit better?", "heading"));
            foreach (string line in new[] { "With your yes, we count what you open and finish, and get a crash report if the app breaks.", "No name, nothing you type or say, no photos.", "Questions you ask Azu go to an AI service to be answered.", "Everything works either way." })
                panel.Add(El("cg-bullet", new TsText("•", "body"), new TsText(line, "body")));
            panel.Add(El("cg-line cg-line--fill", new TsButton("Yes, count it", "main", "s"), new TsButton("No thanks", "outline", "s")));
            panel.Add(new TsButton("More", "text", "s"));
            page.Add(El("cg-dock", panel));
            return page;
        }

        // ----- Settings: the look, light or dark, text size, language, motion, sound -----
        private static VisualElement Settings()
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-screen");
            scroll.Add(El("cg-flow",
                new TsText("Settings", "display"),
                new TsText("Look", "eyebrow"),
                Row(new TsChip("Premium", "filter", true), new TsChip("Playful")),
                new TsText("Light or dark", "eyebrow"),
                Row(new TsChip("Phone", "filter", true), new TsChip("Light"), new TsChip("Dark")),
                new TsText("Text size", "eyebrow"),
                Row(new TsChip("S"), new TsChip("M", "filter", true), new TsChip("L"), new TsChip("XL")),
                new TsListRow("Language", "English", "chat") { Trailing = new TsIcon("chev") },
                new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) },
                new TsListRow("Sound", "", "sound") { Trailing = new TsSwitch(true) },
                new TsListRow("Who's exploring", "Expert", "people") { Trailing = new TsIcon("chev") },
                new TsListRow("See the welcome again", "", "again") { Trailing = new TsIcon("chev") }));
            return scroll;
        }
    }
}
