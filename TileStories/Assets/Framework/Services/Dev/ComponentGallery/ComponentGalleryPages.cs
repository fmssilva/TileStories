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
                case ComponentGalleryHarness.Page.Controls: return Controls();
                case ComponentGalleryHarness.Page.Lists: return Lists(backdrop);
                case ComponentGalleryHarness.Page.Talk: return Talk(backdrop);
                case ComponentGalleryHarness.Page.Overlays: return Overlays(backdrop);
                case ComponentGalleryHarness.Page.Media: return Media(backdrop);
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

        // A kit page that scrolls (the print grows to its whole height)
        private static ScrollView Page()
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            return scroll;
        }

        // A picture area of the page (the backdrop under a part that floats over the camera)
        private static VisualElement Picture(Texture2D backdrop, string cls = "cg-shot")
        {
            var shot = El(cls);
            var pic = El("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            shot.Add(pic);
            return shot;
        }

        // The look's own pick for a selected segment (Premium a raised thumb, Playful the accent fill: the Lab's def per style)
        private static string SegmentPick(VisualElement under) => under.ClassListContains("ts-style-playful") ? "fill" : "thumb";

        // ----- Controls: the segmented control and the slider -----
        private static VisualElement Controls()
        {
            var page = Page();
            var three = new TsSegmented(new[] { "Then", "Both", "Now" }, 1);
            var two = new TsSegmented(new[] { "Light", "Dark" }, 0);
            var longWords = new TsSegmented(new[] { "Portugu\u00eas (Portugal)", "Phone", "English" }, 0);
            var list = new TsSegmented(new[] { "Internacionaliza\u00e7\u00e3o", "Phone", "English" }, 0);
            foreach (var seg in new[] { three, two, longWords, list })
                seg.RegisterCallback<AttachToPanelEvent>(e => ((TsSegmented)e.target).Selected = SegmentPick(Root((VisualElement)e.target)));
            var marks = new TsSlider("Your guess", 0.46f, v => "1684");
            marks.Marks("1500", "1800", 0.64f, "1755");
            page.Add(Section("Controls",
                new TsText("Segmented", "title"),
                new TsText("One of a few \u00b7 tap", "caption"), three,
                new TsText("Two", "caption"), two,
                new TsText("Long words: a word wraps at its space", "caption"), longWords,
                new TsText("A word that does not fit: a list of rows", "caption"), list,
                new TsText("Slider", "title"),
                new TsSlider("Then \u21c4 Now", 0.46f),
                new TsText("With marks (F8)", "caption"), marks,
                new TsSlider("Its value hidden", 0.3f) { ValueHidden = true }));
            return page;
        }

        // The look's root a part sits under (the column ThemeController marked)
        private static VisualElement Root(VisualElement e)
        {
            for (var p = e; p != null; p = p.parent) if (p.ClassListContains(ThemeController.AppClass)) return p;
            return e;
        }

        // ----- Lists and messages: tiles, stamps, badges, progress, the chip row -----
        private static VisualElement Lists(Texture2D backdrop)
        {
            var page = Page();
            var stamps = Row(new TsStamp(true, "church", backdrop, "l"), new TsStamp(false, "church", null, "l"), new TsStamp(true, "tower", backdrop, "s"), new TsStamp(true, "star", null, "s"));
            var scroll = new TsChipRow();
            string[] words = { "Story", "Media", "Guides", "Play", "Visit", "History", "Family", "Art", "Who built it?", "Why here?" };
            for (int i = 0; i < words.Length; i++) scroll.Add(new TsChip(words[i], "filter", i == 0));
            var fits = new TsChipRow();
            fits.Add(new TsChip("Story", "filter", true));
            fits.Add(new TsChip("Media"));
            var wrap = new TsChipRow(true);
            foreach (string q in new[] { "Who built it?", "Why here?", "When did it fall?" }) wrap.Add(new TsChip(q, "suggestion"));
            page.Add(Section("Lists and messages",
                new TsText("Tile", "title"),
                new TsTile("Pra\u00e7a do Com\u00e9rcio", "2 min away", backdrop),
                new TsTile("The twin-tower church", "Lost in 1755", backdrop) { ShowPressed = true },
                new TsText("Stamp", "title"),
                new TsText("Collected and not yet; a stamp with no picture shows its glyph", "caption"), stamps,
                new TsText("Badge and tag", "title"),
                Row(new TsBadge("Verified"), new TsBadge("3", "dot"), new TsBadge("Draft", "soft"), new TsBadge("Right", "correct"), new TsBadge("Then", "tag"), new TsBadge("3D", "tag") { Glass = true }),
                new TsText("Progress", "title"),
                new TsProgress("bar", 0.62f),
                new TsProgress(2, 4, "2 of 4"),
                Row(new TsProgress("ring", 0.6f, "tour") { CountWords = "3 of 5" }),
                new TsText("Chip row", "title"),
                new TsText("Scrolls: the far edge fades", "caption"), scroll,
                new TsText("Fits: no fade", "caption"), fits,
                new TsText("Wraps (F7)", "caption"), wrap));
            return page;
        }

        // ----- Talk: the bubble's tails, glass over the camera, the psst bubble, floating -----
        private static VisualElement Talk(Texture2D backdrop)
        {
            var page = Page();
            var shot = Picture(backdrop);
            var glass = new TsBubble("Look up: the tower was there.", "down", "glass");
            glass.Add(new TsChip("Show me", "suggestion"));
            glass.Add(new TsButton("Fewer like this?", "soft", "s"));
            glass.AddToClassList("cg-over");
            shot.Add(glass);
            var floating = new TsBubble("The palace stood here for 250 years.", "none") { Floating = true };
            floating.Add(new TsButton("Show me", "main", "s"));
            page.Add(Section("Talk",
                new TsText("Bubble", "title"),
                new TsText("Tails: down, up, left (one size)", "caption"),
                new TsBubble("Tap a tile to hear its story.", "down"),
                new TsBubble("The palace stood here for 250 years.", "up"),
                new TsBubble("Look up: the tower was there.", "left"),
                new TsText("Glass, over the camera; with actions", "caption"), shot,
                new TsText("The psst bubble beside a normal one", "caption"),
                new TsBubble("The palace stood here for 250 years.", "right"),
                new TsBubble("The king kept his own key to the library.", "right", "solid", "Psst...") { Secret = true },
                new TsText("Floating, on its own over the page", "caption"), floating));
            return page;
        }

        // ----- Overlays: the top bar's three surfaces, the dialog, the sheet -----
        private static VisualElement Overlays(Texture2D backdrop)
        {
            var page = Page();
            var onPage = El("cg-frame", new TsTopBar("Ribeira Palace"), new TsText("For about 250 years the kings of Portugal lived by the river.", "body"));
            var band = El("cg-frame", new TsTopBar("Ribeira Palace", "close", "settings", true, "glass"));
            var overPic = Picture(backdrop, "cg-shot cg-shot--top");
            overPic.Add(new TsTopBar("", "close", "settings", false, "over-media"));
            var dialogShot = El("cg-shot cg-shot--tall", new TsText("Behind the dialog", "body"));
            var dialog = new TsDialog("Stop the tour?", "You can pick it up later from where you left it.");
            dialog.Action("Stop", "text");
            dialog.Action("Keep going");
            dialogShot.Add(dialog);
            var sheetShot = Picture(backdrop, "cg-shot cg-shot--tall");
            var sheet = new TsSheet("Ribeira Palace", "Royal \u00b7 lost in 1755");
            sheet.Add(new TsListRow("Stories", "", "chat") { Trailing = new TsIcon("chev") });
            sheet.Add(new TsListRow("Tours", "", "tour") { Trailing = new TsIcon("chev") });
            sheetShot.Add(sheet);
            page.Add(Section("Overlays",
                new TsText("Top bar", "title"),
                new TsText("On a page: large title, back and close", "caption"), onPage,
                new TsText("A band naming the open point: compact, glass", "caption"), band,
                new TsText("Over a picture: its buttons only", "caption"), overPic,
                new TsText("Dialog", "title"), dialogShot,
                new TsText("Sheet at Half, with its grabber", "caption"), sheetShot));
            return page;
        }

        // ----- Media: the media frame and the content motifs -----
        private static VisualElement Media(Texture2D backdrop)
        {
            var page = Page();
            var arch = new TsMediaFrame(backdrop, "The royal chapel", "arch");
            arch.AddToClassList("cg-narrow");
            var motifs = El("cg-motifs");
            foreach (string m in TsMaskedImage.Motifs)
                motifs.Add(El("cg-motif", new TsMaskedImage(backdrop, m), new TsText(m, "caption")));
            var look = new TsMaskedImage(backdrop);
            look.AddToClassList("cg-motif-look");
            page.Add(Section("Media",
                new TsText("Media frame", "title"),
                new TsText("The app's frame: dim in dark, a caption, a tag", "caption"),
                new TsMediaFrame(backdrop, "The Ribeira Palace from the river, about 1662. Dirk Stoop") { Tag = "Then" },
                new TsText("Arch: a use's own shape", "caption"), arch,
                new TsText("On a medium: its tag and its one control", "caption"),
                new TsMediaFrame(backdrop) { Tag = "Video \u00b7 0:55", Control = "play" },
                new TsMediaFrame(backdrop) { Tag = "360\u00b0", Control = "expand" },
                new TsText("Content motifs (TsMaskedImage): soft, arch, scallop, cartouche", "caption"), motifs,
                new TsText("The look's own motif, with the hero scrim", "caption"), look));
            return page;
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
