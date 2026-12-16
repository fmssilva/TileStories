using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's pages: the kit's families and the entry screens, kit views only.
    // The ComponentGallery's pages, built from the kit's views only (Phase A, fabricated words from the Lab's English): the kit's
    // families in their states, and the entry screens -- Start, Hello, Choose, the consent -- as the Lab's m20 prints
    // draw them. Start, Hello and the consent are the real views (AppShell), their words from the word table.
    public static class ComponentGalleryPages
    {
        public static VisualElement Build(ComponentGalleryHarness.Page page, Texture2D backdrop, ComponentGalleryStudy.State study = null)
        {
            switch (page)
            {
                case ComponentGalleryHarness.Page.Start: return Start(backdrop);
                case ComponentGalleryHarness.Page.Hello: return Hello(backdrop);
                case ComponentGalleryHarness.Page.Choose: return Choose(backdrop);
                case ComponentGalleryHarness.Page.Consent: return Consent(backdrop);
                case ComponentGalleryHarness.Page.Guardian: return Consent(backdrop, TileStories.Services.ConsentStep.Guardian);
                case ComponentGalleryHarness.Page.Assent: return Consent(backdrop, TileStories.Services.ConsentStep.Assent);
                case ComponentGalleryHarness.Page.Camera: return Camera(backdrop, false);
                case ComponentGalleryHarness.Page.CameraOff: return Camera(backdrop, true);
                case ComponentGalleryHarness.Page.Controls: return Controls();
                case ComponentGalleryHarness.Page.Lists: return Lists(backdrop);
                case ComponentGalleryHarness.Page.Talk: return Talk(backdrop);
                case ComponentGalleryHarness.Page.Overlays: return Overlays(backdrop);
                case ComponentGalleryHarness.Page.Media: return Media(backdrop);
                case ComponentGalleryHarness.Page.Downloads: return Downloads(backdrop);
                case ComponentGalleryHarness.Page.Effects: return ComponentGalleryEffects.Build(backdrop);
                case ComponentGalleryHarness.Page.EffectsDense: return ComponentGalleryEffects.BuildDense(backdrop);
                case ComponentGalleryHarness.Page.Nav: return Nav(backdrop);
                case ComponentGalleryHarness.Page.Fields: return Fields(backdrop);
                case ComponentGalleryHarness.Page.States: return States(backdrop);
                case ComponentGalleryHarness.Page.Avatar: return Avatar(backdrop);
                case ComponentGalleryHarness.Page.Recorder: return Recorder(backdrop);
                case ComponentGalleryHarness.Page.Read: return Read(backdrop);
                case ComponentGalleryHarness.Page.HelloRead: return HelloRead(backdrop);
                case ComponentGalleryHarness.Page.PageBars: return PageBars(backdrop);
                case ComponentGalleryHarness.Page.PageMarks: return PageMarks(backdrop);
                case ComponentGalleryHarness.Page.MediaControls: return ComponentGalleryMediaControls.Build(backdrop);
                case ComponentGalleryHarness.Page.Sheet: return ComponentGallerySheet.Build(backdrop);
                case ComponentGalleryHarness.Page.Globals: return Globals(backdrop);
                case ComponentGalleryHarness.Page.Timeline: return ComponentGalleryTimeline.Build(backdrop);
                case ComponentGalleryHarness.Page.DemoGallery: return ComponentGalleryDemoPages.Gallery(backdrop, study);
                case ComponentGalleryHarness.Page.DemoItem: return ComponentGalleryDemoPages.Item(backdrop, study);
                case ComponentGalleryHarness.Page.DemoGuide: return ComponentGalleryDemoPages.Guide(backdrop, study);
                case ComponentGalleryHarness.Page.DemoSettings: return ComponentGalleryDemoPages.Settings(backdrop, study);
                case ComponentGalleryHarness.Page.Explore: return new TileStories.AppShell.ExploreView(true, null);
                case ComponentGalleryHarness.Page.TplSheet: return ComponentGalleryTemplates.Sheet(backdrop);
                case ComponentGalleryHarness.Page.TplFull: return ComponentGalleryTemplates.Full(backdrop, study);
                case ComponentGalleryHarness.Page.TplList: return ComponentGalleryTemplates.List(backdrop);
                case ComponentGalleryHarness.Page.TplForm: return ComponentGalleryTemplates.Form(backdrop);
                case ComponentGalleryHarness.Page.TplAr: return ComponentGalleryTemplates.Ar(backdrop);
                case ComponentGalleryHarness.Page.Marks: return ComponentGalleryMarks.Build(backdrop);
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

        // A gallery section: its eyebrow title, then its parts (every gallery page's one helper)
        internal static VisualElement Section(string title, params VisualElement[] kids)
        {
            var s = El("cg-section", new TsText(title, "eyebrow"));
            foreach (var k in kids) s.Add(k);
            return s;
        }

        private static VisualElement Row(params VisualElement[] kids) => El("cg-line", kids);

        private static VisualElement Labeled(string under, VisualElement part) => El("cg-cell", part, new TsText(under, "caption"));

        // ----- Downloads: Settings' Downloads area in each state of the visit pack, and the pack's offer in the dock -----
        // Each state on its own memory store and a 50 MB stand-in (a print never touches the visitor's store); the last row every medium
        // installed (the January build: On your phone, no button)
        private static VisualElement Downloads(Texture2D backdrop)
        {
            var page = Page();
            var states = new (string Under, string Full, double Got, long? Free)[]
            {
                ("Not on the phone: Download", "none", 0, null), ("Waiting for Wi-Fi", "waiting", 0, null), ("Downloading", "loading", 0.4, null),
                ("Paused at 40 %", "paused", 0.4, null), ("Not enough space: Try again", "storage", 0, 20L * 1024 * 1024), ("Downloaded: Remove", "done", 1, null),
            };
            var section = Section("Settings › Downloads");
            foreach (var (under, full, got, free) in states) section.Add(Labeled(under, Plate(DownloadsPack(full, got, free, false))));
            section.Add(Labeled("Every medium installed (the January build)", Plate(DownloadsPack("none", 0, null, true))));
            page.Add(section);
            var shot = Picture(backdrop, "cg-shot cg-shot--top");
            var offer = TileStories.AppShell.PackOfferView.Make(StandInPackSource.DefaultBytes, null, null);
            offer.AddToClassList("cg-offer");
            shot.Add(offer);
            page.Add(Section("The offer before the visit (the dock, under the search)", shot));
            return page;
        }

        private static PackService DownloadsPack(string full, double got, long? free, bool installed)
        {
            var store = new MemoryCardStateStore();
            store.Set(PackService.FullKey, full);
            store.Set(PackService.GotKey, got.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return new PackService(installed ? new InstalledPackSource() : (IPackSource)new StandInPackSource(), () => NetState.Wifi, new GalleryFreeSpace(free), () => store);
        }

        private static VisualElement Plate(PackService pack)
        {
            var plate = El(DownloadsView.Block + "-plate cg-wide");
            TsSurface.Wear(plate, "card");
            plate.Add(new DownloadsView(() => pack) { First = true });
            return plate;
        }

        private sealed class GalleryFreeSpace : IFreeSpace
        {
            public GalleryFreeSpace(long? free) => FreeBytes = free;
            public long? FreeBytes { get; }
        }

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
                Row(new TsChip("Who built it?", "suggestion"), new TsChip("Tell me more", "suggestion") { Icon = "sparkles" }),
                Row(new TsChip("Speed", "suggestion") { Value = "1x" }, Labeled("Pressed", new TsChip("Story", "filter", true) { ShowPressed = true }))));

            var on = new TsSwitch(true);
            scroll.Add(Section("Controls and lists",
                new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) },
                new TsListRow("Sound", "", "sound") { Trailing = on },
                new TsListRow("Language", "English", "chat") { Trailing = new TsIcon("chev") }));

            scroll.Add(Section("List states",
                new TsList { DividerStyle = "full", name = "cg-list" },
                new TsList { DividerStyle = "none" }));
            var states = scroll.Q("cg-list");
            states.Add(new TsListRow("Rest", "Plain", "chat") { Trailing = new TsIcon("chev") });
            states.Add(new TsListRow("Pressed", "The shade", "chat") { ShowPressed = true });
            states.Add(new TsListRow("Focus", "The ring", "chat") { ShowFocus = true });
            states.Add(new TsListRow("Chosen", "The visitor's pick", "chat") { Chosen = true });
            var bare = scroll.Query<TsList>().Last();
            bare.Add(new TsListRow("No dividers", "", "sound") { Trailing = new TsSwitch(true) });
            bare.Add(new TsListRow("Between rows", "", "sound") { Trailing = new TsSwitch(false) });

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

            var messages = new List<VisualElement>();
            // - every form of an app-state notice in each of its three looks (a banner with its action, a mark, the ok state)
            foreach (string look in TsNotice.Looks)
            {
                var banner = new TsNotice("You are offline: the stories you saved still play.", "system", "warn") { Icon = "cloud", Sub = "What you send goes later.", Wide = true, Look = look };
                banner.AddAction("OK", null);
                messages.Add(Labeled(look, banner));
                messages.Add(Row(new TsNotice("Offline", "system", "warn") { Icon = "cloud", Compact = true, Tapped = () => { }, Look = look },
                    new TsNotice("Saved to your album.", "system", "ok") { Icon = "check", Look = look },
                    new TsNotice("Getting the wall ready", "system", "info") { Look = look }));
            }
            var offer = new TsNotice("Take the visit with you?", "toast") { Sub = "Download it now and it works even without a network.", Stack = true, Wide = true };
            offer.AddAction("Download", null, "main");
            offer.AddAction("Not now", null);
            messages.Add(offer);
            messages.Add(new TsNotice("Tap a tile to hear its story.", "toast"));
            messages.Add(Row(new TsDots(3, 1), new TsTiles(), new TsSpinner()));
            messages.Add(new TsSkeleton());
            scroll.Add(Section("Messages", messages.ToArray()));

            var list = new TsChoice("list");
            list.AddOption("Expert", "Dates, sources and the details", "expert");
            list.AddOption("Fun", "Short stories, games and a playful guide", "people");
            list.Select(0);
            var grid = new TsChoice("grid");
            grid.AddOption("Premium", "Calm and elegant", "sparkles");
            grid.AddOption("Playful", "Hand-drawn and fun", "sparkles");
            grid.Select(1);
            scroll.Add(Section("Choices", list, grid));

            scroll.Add(Section("Type",
                new TsText("Marked line (mark: the Highlight)", "caption"), new TsMark("Religious \u00b7 lost in 1755", "eyebrow"),
                new TsText("TileStories", "display-xl"), new TsText("Make the visit yours", "display"), new TsText("A title", "title"),
                new TsText("A heading", "heading"), new TsText("Body: the words a block tells, in the body face.", "body"),
                new TsText("A label", "label"), new TsText("A caption under a picture", "caption"), new TsText("An eyebrow", "eyebrow")));

            var icons = El("cg-icons");
            foreach (var key in UiIcons.All.Keys) icons.Add(new TsIcon(key));
            scroll.Add(Section("Icons", icons));

            scroll.Add(Section("Type options (AT-146, AT-147)",
                new TsText("Open: a larger body line", "open"), new TsText("Small: the smallest words", "small"),
                new TsText("Label, bold", "label") { Weight = "bold" }, new TsText("Heading, regular", "heading") { Weight = "regular" },
                new TsText("Body, italic", "body") { Italic = true }, new TsText("Body with " + TsText.Strong("strong") + " words", "body") { enableRichText = true },
                new TsText("Ellipsis: one line, cut when the words run longer than the line can hold", "label") { Ellipsis = true },
                new TsText("Align start", "caption") { Align = "start" }, new TsText("Align center", "caption") { Align = "center" }, new TsText("Align end", "caption") { Align = "end" },
                new TsBadge("Caption: the words being said, on the ink plate, wrapping to a second line when they run long", "caption")));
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
        private static string SegmentPick(VisualElement under) => under.ClassListContains("ts-style-balloons") ? "fill" : "thumb";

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
                new TsText("Floating, on its own over the page", "caption"), floating,
                new TsText("A conversation: the visitor's words (Mine), the guide's, a note with its picture", "caption"),
                new TsBubble("What is the tower on the left?", "none") { Mine = true, Unsigned = true },
                new TsBubble("That is the King's Tower, built around 1580.", "none"),
                new TsBubble("Showed you: the gallery", "none") { Note = true, Unsigned = true, Picture = backdrop }));
            return page;
        }

        // ----- Page bars: the Panel bar's surfaces and sides, the item page's head on it, the Item bar (all, filtered) -----
        private static VisualElement PageBars(Texture2D backdrop)
        {
            var page = Page();
            var gradient = Picture(backdrop, "cg-shot cg-shot--top");
            gradient.Add(Titled("Ribeira Palace", "back", "close", TsTopBar.Large, TsPanelBar.Gradient));
            var onPicture = Picture(backdrop, "cg-shot cg-shot--top");
            onPicture.Add(new TsPanelBar(Head(), TsPanelBar.Gradient, TsPanelBar.Top));
            var capsule = Picture(backdrop, "cg-shot cg-shot--top");
            capsule.Add(new TsPanelBar(Head(), TsPanelBar.OverMedia, TsPanelBar.Top));
            var opaque = El("cg-frame", new TsPanelBar(Head(), TsPanelBar.Opaque, TsPanelBar.Top));
            var band = El("cg-frame", Titled("Ribeira Palace", "close", "settings", TsTopBar.Compact, TsPanelBar.Glass));
            var bottom = Picture(backdrop, "cg-shot cg-shot--foot");
            bottom.Add(new TsPanelBar(Row(new TsIconButton("expand", "glass", "s")), TsPanelBar.Gradient, TsPanelBar.Bottom));
            page.Add(Section("Panel bar: Gradient on top, the item page's head on Gradient, as the capsule over a picture and on Opaque, Glass, Gradient at the foot", gradient, onPicture, capsule, opaque, band, bottom));
            var guideHead = new TsTopBar(null, null, null) { Form = TsTopBar.InPanel };
            guideHead.Lead(Avatar("m", AvatarState.Cta));
            guideHead.SetTitle("Tap and I'll show you the Ribeira Palace");
            guideHead.Subtitle = "3 min \u00b7 Azu, your guide";
            guideHead.SetMinimise(() => { });
            var inPanel = new TsPanel("solid");
            inPanel.Add(guideHead);
            var pinnedShot = Picture(backdrop, "cg-shot cg-shot--top");
            var pinned = new TsTopBar(null, null, null) { Form = TsTopBar.Pinned, PinnedIn = true };
            pinned.Hold(El("cg-md-head", new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { Size = "compact" },
                new TsField("button") { Lead = "All \u00b7 12", Size = "compact" }));
            pinnedShot.Add(pinned);
            page.Add(Section("Top bar in a panel (the avatar, the heading over its line, minimise) and pinned over a scroll (the gallery's line)", inPanel, pinnedShot));
            page.Add(Section("Item bar: 1 of 12", ItemBarShot(backdrop, 12, 0)));
            page.Add(Section("Item bar: the filtered list, 2 of 5", ItemBarShot(backdrop, 5, 1)));
            return page;
        }

        private static VisualElement Globals(Texture2D backdrop)
        {
            var page = Page();
            var onPage = El("cg-frame", new TsPanelBar(Head(), TsPanelBar.Page, TsPanelBar.Top),
                new TsText("The chapel's pillars were faced in blue and white tiles in 1720, each panel telling one scene of the king's procession to the river.", "body"));
            var overPicture = Picture(backdrop, "cg-shot cg-shot--top");
            overPicture.Add(new TsPanelBar(Head(), TsPanelBar.OverMedia, TsPanelBar.Top));
            var lit = Head();
            lit.WhereLit = true;
            var litBar = El("cg-frame", new TsPanelBar(lit, TsPanelBar.Page, TsPanelBar.Top));
            page.Add(Section("Top bar (AT-65): Page, Over a picture; the other place lit (AT-70 option)", onPage, overPicture, litBar));
            var panel = new TsPanel("solid") { name = "cg-globals-panel" };
            panel.Add(new TsText("Filters", "title"));
            panel.Add(new TsText("Show the places of one family, one time or one kind of story.", "body"));
            panel.Add(Row(new TsChip("Family", "filter", true), new TsChip("History"), new TsChip("Art", "filter", true)));
            var well = new TsPanel("raised") { name = "cg-globals-well" };
            well.Add(new TsText("When", "label"));
            well.Add(new TsText("1500 to 1755", "body"));
            panel.Add(well);
            page.Add(Section("Bars (AT-66, NB-101): the card bar at rest and each group chosen; the main bar at rest and Explore chosen", GroupBars()));
            page.Add(Section("Hand line (AT-64): bold CTA, normal button, normal panel; a solid panel with a raised well (E6)",
                Row(Labeled("CTA bold", new TsButton("Start")), Labeled("Normal", new TsButton("Later", "outline"))),
                Row(Labeled("Glass", new TsButton("Map", "glass")), Labeled("Disc", new TsIconButton("search")), Labeled("Main disc", new TsIconButton("play", "main"))),
                panel));
            return page;
        }

        private static readonly (string words, string icon, string family)[] BarGroups =
            { ("About", "info", "about"), ("Media", "image", "media"), ("Animate", "animate", "animate"), ("Stories", "bookOpen", "stories"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        private static VisualElement[] GroupBars()
        {
            var col = new List<VisualElement>();
            for (int chosen = -1; chosen < BarGroups.Length; chosen++)
            {
                var items = new List<TsNavBar.ItemLook> { new() { Words = "Guide", Icon = "sparkles", SelectedIcon = "sparkles", IconToken = "--ts-ink-2", ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") } };
                foreach (var (words, icon, family) in BarGroups)
                {
                    string token = "--ts-family-" + family;
                    items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = token, ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
                }
                col.Add(Bar(items, chosen < 0 ? -1 : chosen + 1, 0, "cg-globals-bar-" + (chosen < 0 ? "rest" : BarGroups[chosen].family)));
            }
            foreach (int chosen in new[] { -1, 0 })
            {
                var items = new List<TsNavBar.ItemLook>();
                foreach (var (words, icon) in new[] { ("Explore", "list"), ("Guide", "sparkles"), ("You", "user") })
                    items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, "--ts-accent"), ChosenToken = NavBarLookRule.MainChosen, DiscInkToken = NavBarLookRule.InkOn(NavBarLookRule.MainChosen) });
                col.Add(Bar(items, chosen, 1, "cg-globals-main-" + (chosen < 0 ? "rest" : "explore")));
            }
            return col.ToArray();
        }

        private static VisualElement Bar(List<TsNavBar.ItemLook> items, int chosen, int lit, string id)
        {
            var bar = new TsNavBar { name = id };
            bar.RegisterCallback<AttachToPanelEvent>(_ => { bar.Show(new TsNavBar.Look { Fill = bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items); bar.Highlight(lit); });
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        // A Top bar with its title in the row (Compact) or under it (Large), one button at each end, on a Panel bar surface
        private static TsPanelBar Titled(string title, string lead, string trail, string form, string surface)
        {
            var bar = new TsTopBar(null, null, null) { Form = form };
            bar.SetTitle(title);
            bar.SetEnd(false, false);
            bar.Lead(TsTopBar.Slot(lead));
            bar.AddTrail(TsTopBar.Slot(trail == "settings" ? "sliders" : trail));
            return new TsPanelBar(bar, surface, TsPanelBar.Top);
        }

        private static TsTopBar Head()
        {
            var head = new TsTopBar(() => { }, () => { }, () => { }, () => { });
            head.SetTitle("The royal procession");
            return head;
        }

        private static VisualElement ItemBarShot(Texture2D backdrop, int count, int current)
        {
            string[] marks = { "", "0:55", "3D", "360\u00b0", "\u21c6", "" };
            var thumbs = new List<TsItemBar.Thumb>();
            for (int i = 0; i < count; i++) thumbs.Add(new TsItemBar.Thumb(backdrop, marks[i % marks.Length]));
            var bar = new TsItemBar();
            bar.UseLook(new TsNavBar.Look { Fill = TsNavBar.FillGlass });
            bar.Show(thumbs, current);
            var shot = Picture(backdrop, "cg-shot cg-shot--foot cg-itembar");
            shot.Add(bar);
            return shot;
        }

        // ----- Page marks: the Chevron family, the Point marker on a picture, States > Empty (Coming soon) -----
        private static VisualElement PageMarks(Texture2D backdrop)
        {
            var page = Page();
            page.Add(Section("Chevron: Primary, Secondary, Alert",
                Row(Labeled("Primary", new TsChevron(TsChevron.Down)), Labeled("Up", new TsChevron(TsChevron.Up)),
                    Labeled("Secondary", new TsChevron(TsChevron.Down, TsChevron.Secondary)), Labeled("Alert", new TsChevron(TsChevron.Right, TsChevron.Alert)))));
            var shot = Picture(backdrop, "cg-shot");
            shot.Add(Marker(new TsPointMarker(1), "cg-marker cg-marker--a"));
            shot.Add(Marker(new TsPointMarker(2, true), "cg-marker cg-marker--b"));
            shot.Add(Marker(new TsPointMarker(3, true) { Chosen = true }, "cg-marker cg-marker--c"));
            page.Add(Section("Point marker: plain, with a link, chosen", shot));
            var empty = new TsEmptyState("The palace in 3D is still on its way", "This model isn't on this wall yet. Meanwhile, the Ribeira Palace has 11 more things to see.");
            empty.Actions.Add(new TsButton("See the palace's 11") { Icon = "grid" });
            empty.Actions.Add(new TsButton("Back", "glass") { Icon = "back" });
            page.Add(Section("States > Empty: Coming soon", El("cg-frame", empty)));
            var stage = new TsPanel("stage") { name = "cg-stage" };
            stage.Add(new TsText("Stage: the plate over the wall", "heading"));
            var glass = new TsPanel("glass");
            glass.Add(new TsText("Glass: a panel", "heading"));
            var plates = Picture(backdrop);
            plates.style.height = StyleKeyword.Auto;
            plates.Add(El("cg-col-gap", stage, glass));
            page.Add(Section("Panel over the wall: stage and glass (AT-123)", plates));
            return page;
        }

        private static VisualElement Marker(VisualElement marker, string cls)
        {
            foreach (string c in cls.Split(' ')) marker.AddToClassList(c);
            return marker;
        }

        // ----- Overlays: the top bar's three surfaces, the dialog, the sheet -----
        private static VisualElement Overlays(Texture2D backdrop)
        {
            var page = Page();
            var onPage = El("cg-frame", Titled("Ribeira Palace", "back", "close", TsTopBar.Large, TsPanelBar.Gradient), new TsText("For about 250 years the kings of Portugal lived by the river.", "body"));
            var band = El("cg-frame", Titled("Ribeira Palace", "close", "settings", TsTopBar.Compact, TsPanelBar.Glass));
            var overPic = Picture(backdrop, "cg-shot cg-shot--top");
            overPic.Add(Titled("", "close", "settings", TsTopBar.Large, TsPanelBar.OverMedia));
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
                new TsText("Media tile", "title"),
                new TsText("A grid's tile: big with its Full disc, a video's Play, a mark; the card's (Size s) with its kind chip", "caption"), MediaTiles(backdrop),
                new TsText("The audio's wide row", "caption"), El("cg-row", MediaTile(backdrop, "wide", t => t.Gallery(false, false, false, "Audio · 2:10", "The bells of the chapel"))),
                new TsText("Compare", "title"),
                new TsText("Then over now, cut at the handle; a press or a drag moves it", "caption"), Compare(backdrop),
                new TsText("Transport", "title"),
                new TsText("Its keys: back 10, previous, pause, next, forward 10, stop (the dock's size)", "caption"), Transport(),
                new TsText("Stops and points", "title"),
                new TsText("A stop at rest, chosen, a moment's; a timeline point and the Now point", "caption"), Stops(),
                new TsText("Picture link", "title"),
                new TsText("A link to a media item inside words: its picture, its kind, its name", "caption"),
                new TsPictureLink(backdrop, "3D", "The palace in 3D"),
                new TsPictureLink(backdrop, "", "on the wall"),
                new TsText("Reconstruction label: full, with the AI mark, icon, compact; the kind label and an inert one", "caption"), Reconstructions(backdrop),
                new TsText("Surfaces (TsSurface): glass, solid, ink, raised, stage, card; materials worn (TsMaterial): balloon, frame", "caption"), Materials(backdrop),
                new TsText("Content motifs (TsMaskedImage): soft, arch, scallop, cartouche", "caption"), motifs,
                new TsText("The look's own motif, with the hero scrim", "caption"), look));
            return page;
        }

        private static VisualElement MediaTile(Texture2D backdrop, string shape, System.Action<TsMediaTile> form, string size = "m")
        {
            var tile = new TsMediaTile { Shape = shape, Size = size };
            tile.SetPicture(backdrop);
            form?.Invoke(tile);
            if (shape != "wide") tile.style.height = 120;
            return tile;
        }

        private static VisualElement MediaTiles(Texture2D backdrop)
        {
            var row = El("cg-row");
            row.Add(MediaTile(backdrop, "big", t => { t.ShowTag("Playing"); t.Gallery(false, true, true); }));
            row.Add(MediaTile(backdrop, "square", t => { t.ShowChip("0:55", "play"); t.Gallery(true, false, false); }));
            row.Add(MediaTile(backdrop, "square", t => { t.Mark = true; t.ShowChip("360", "compass"); t.Stage = true; }));
            row.Add(MediaTile(backdrop, "square", t => t.ShowChip("3", "animate"), "s"));
            foreach (var t in row.Children()) t.style.marginRight = 8;
            return row;
        }

        private static VisualElement Compare(Texture2D backdrop)
        {
            var compare = new TsCompare { Framed = true };
            compare.SetPictures(backdrop, null);
            compare.SetTags("1750", "Today");
            compare.Use(ThenNowRule.Slide, 0.4f);
            return compare;
        }

        private static VisualElement Transport()
        {
            var row = TsTransport.Row("cg-transport");
            foreach (string key in new[] { "back10", "prev", "pause", "next", "fwd10", "stop" }) row.Add(TsTransport.Key(key, null));
            return row;
        }

        private static VisualElement Stops()
        {
            var row = El("cg-row");
            row.Add(new TsStatusDot("stop"));
            row.Add(new TsStatusDot("stop") { On = true });
            row.Add(new TsStatusDot("stop") { Moment = true });
            row.Add(new TsStatusDot("event"));
            row.Add(new TsStatusDot("event") { On = true });
            foreach (var d in row.Children()) d.style.marginRight = 16;
            return row;
        }

        private static VisualElement Nav(Texture2D backdrop)
        {
            var page = Page();
            var overPic = Picture(backdrop);
            overPic.Add(NavBar(new TsNavBar.Look { Fill = TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorPill }, 0, "--ts-accent"));
            page.Add(Section("Nav",
                new TsText("Navigation bar", "title"),
                new TsText("Raised, filled, the section's colour", "caption"), NavBar(new TsNavBar.Look(), 1, null),
                new TsText("Pill, the accent, glass over the picture", "caption"), overPic,
                new TsText("Underline, full width, words on the chosen, plain", "caption"),
                NavBar(new TsNavBar.Look { Shape = TsNavBar.FullWidth, Indicator = TsNavBar.IndicatorUnderline, Labels = NavBarLookRule.LabelsSelectedOnly, ChosenFilled = false }, 2, null),
                new TsText("The card bar: Animate beside Games, each chosen", "caption"),
                El("cg-navbar-pair", NavBar(new TsNavBar.Look(), 1, null, FamilyPair), NavBar(new TsNavBar.Look(), 2, null, FamilyPair)),
                new TsText("Pointer", "title"),
                new TsText("Chip by kind (Playful tints it), the target, pressed", "caption"), Pointers(backdrop),
                new TsText("Sub-row", "title"),
                new TsText("Media open: its second row", "caption"), SubRow(2, ""),
                new TsText("Closed", "caption"), SubRow(-1, ""),
                new TsText("Lines: long only", "caption"), SubRow(2, "long")));
            return page;
        }

        // ----- States: the App tab's button states (AT-25, AT-32, AT-43; the OT5 board design_review/ot5/st__*.jpg) -----
        // Normal · CTA · Selected · CTA + Selected for the icon button (a role and the Guide), the Button, then On tap's row in place and
        // the bar: Explore chosen with the ✦ lit, then the ✦ chosen (its strong face, still lit)
        private static readonly string[] StateNames = { "Normal", "CTA", "Selected", "CTA + Sel." };

        private static VisualElement States(Texture2D backdrop)
        {
            var page = Page();
            VisualElement IconRow(string icon, string role, string words)
            {
                var row = Row();
                for (int k = 0; k < 4; k++)
                    row.Add(Labeled(StateNames[k], new TsIconButton(icon, "glass") { Role = role, Label = words, Cta = k % 2 == 1, Strong = k >= 2 }));
                return row;
            }
            var buttons = Row();
            for (int k = 0; k < 4; k++)
                buttons.Add(new TsButton("Guide", "tonal", "s") { Icon = "sparkles", Role = "guide", Cta = k % 2 == 1, Selected = k >= 2 });
            var onTap = Picture(backdrop);
            onTap.style.height = StyleKeyword.Auto;
            var panel = new TsPanel("glass");
            panel.Add(Row(new TsIconButton("sparkles", "glass") { Role = "guide", Label = "Guide", Cta = true },
                new TsIconButton("info", "glass") { Role = "story", Label = "About" },
                new TsIconButton("image", "glass") { Role = "media", Label = "Media", Strong = true },
                new TsIconButton("heart", "glass") { Role = "save", Label = "Save" }));
            onTap.Add(panel);
            page.Add(Section("The board (r13): Normal, CTA, Selected, CTA + Selected", Board()));
            page.Add(Section("States",
                new TsText("Icon button: Normal, CTA, Selected, CTA + Selected", "caption"), IconRow("image", "media", "Media"),
                new TsText("Icon button, the Guide", "caption"), IconRow("sparkles", "guide", "Guide"),
                new TsText("Button, the Guide", "caption"), buttons,
                new TsText("In place: On tap's row (Guide lit, Media open)", "caption"), onTap,
                new TsText("Bar: Explore chosen, the ✦ lit", "caption"), MainBar(0, 1),
                new TsText("Bar: the ✦ chosen (lit and strong)", "caption"), MainBar(1, 1)));
            return page;
        }

        private static VisualElement[] Board()
        {
            VisualElement Line(System.Func<int, VisualElement> part)
            {
                var row = Row();
                row.AddToClassList("cg-line--board");
                for (int k = 0; k < 4; k++) row.Add(Labeled(StateNames[k], part(k)));
                return row;
            }
            return new[]
            {
                new TsText("Avatar button", "caption"), Line(k => Avatar("m", k % 2 == 1 ? AvatarState.Cta : AvatarState.Normal, k >= 2)),
                new TsText("Icon button", "caption"), Line(k => new TsIconButton("heart", "glass") { Form = ButtonStateRule.FormChecked, Cta = k % 2 == 1, Strong = k >= 2 }),
                new TsText("Bar item: Normal, CTA, Selected; then CTA + Selected", "caption"), BoardBar(1, 2), BoardBar(0, 0),
                new TsText("Button", "caption"), Line(k => new TsButton("Ask", "tonal", "m") { Cta = k % 2 == 1, Selected = k >= 2 }),
                new TsText("Panel", "caption"), Line(k => k >= 2 ? new TsText("-", "caption") : PanelCell(k == 1)),
            };
        }

        private static VisualElement PanelCell(bool cta)
        {
            var panel = new TsPanel("solid") { Cta = cta };
            panel.Add(new TsText("Panel", "body"));
            return panel;
        }

        private static VisualElement BoardBar(int lit, int chosen)
        {
            var bar = new TsNavBar();
            const string about = "--ts-family-about";
            int count = lit == chosen ? 1 : 3;
            var items = new List<TsNavBar.ItemLook>();
            for (int i = 0; i < count; i++)
                items.Add(new TsNavBar.ItemLook { Words = "About", Icon = "info", SelectedIcon = "info", IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconGroup, about),
                    ChosenToken = about, DiscInkToken = NavBarLookRule.InkOn(about) });
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.Show(new TsNavBar.Look { Fill = bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items));
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.HighlightIndex != lit) bar.Highlight(lit); if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        // ----- Avatar: the guide's one button (DC-57, DC-64, DC-83), the lit panel and its top row (DC-55, DC-69), the CTA Button kind
        // (DC-72), the send plane (DC-93) and the bar's lit item (DC-71) -----
        private static TsAvatarButton Avatar(string size, AvatarState state, bool selected = false, float progress = 0.4f, float level = 0f)
        {
            var b = new TsAvatarButton(size) { State = state, Selected = selected, Progress = progress, Level = level };
            TileStories.Guide.MascotProfile.Dress(b.Face);
            return b;
        }

        private static VisualElement Avatar(Texture2D backdrop)
        {
            var page = Page();
            var states = Row(
                Labeled("Normal", Avatar("m", AvatarState.Normal)),
                Labeled("CTA", Avatar("m", AvatarState.Cta)),
                Labeled("Talking", Avatar("m", AvatarState.Talk, level: 1f)),
                Labeled("Paused", Avatar("m", AvatarState.Pause)),
                Labeled("Listening", Avatar("m", AvatarState.Listen)),
                Labeled("Thinking", Avatar("m", AvatarState.Think)),
                Labeled("Selected", Avatar("m", AvatarState.Talk, true)));
            var sizes = Row(Labeled("S 44", Avatar("s", AvatarState.Cta)), Labeled("M 52", Avatar("m", AvatarState.Cta)), Labeled("L 64", Avatar("l", AvatarState.Cta)));
            var head = new TsPanel("glass") { Cta = true };
            head.Head.Lead(Avatar("s", AvatarState.Talk));
            head.Head.SetClose(() => { });
            head.Head.SetDiscs("m");
            head.Add(new TsText("The twin-tower church", "heading"));
            head.Add(new TsText("Two minutes of story, then a question.", "body"));
            var normal = new TsPanel("glass");
            normal.Head.Lead(TsTopBar.Slot("back", "m"));
            normal.Head.SetClose(() => { });
            normal.Head.SetDiscs("m");
            normal.Add(new TsText("A normal panel", "heading"));
            var panels = Picture(backdrop);
            panels.style.height = StyleKeyword.Auto;
            panels.Add(El("cg-col-gap", head, normal));
            var floating = Picture(backdrop);
            floating.Add(El("cg-over", Avatar("m", AvatarState.Cta)));
            var places = Row(Labeled("Panel head L", Avatar("l", AvatarState.Talk, level: 0.5f)), Labeled("Card bar M", Avatar("m", AvatarState.Cta)),
                Labeled("Mini S", Avatar("s", AvatarState.Talk, level: 0.5f)));
            var send = Row(Labeled("Send", new TsIconButton("send", "main")), Labeled("Icon", El("cg-icons", new TsIcon("send"))),
                Labeled("Button CTA", new TsButton("Ask the guide", "cta", "s") { Icon = "sparkles" }), Labeled("Tonal", new TsButton("Later", "tonal", "s")));
            page.Add(Section("Avatar button",
                new TsText("States (M): the badge is what a tap does; the gold light always", "caption"), states,
                new TsText("Sizes", "caption"), sizes,
                new TsText("Places: the panel head (L), the card bar (M), the Mini (S)", "caption"), places,
                new TsText("Floating at half screen (M)", "caption"), floating,
                new TsText("Panel: CTA (the guide's, the button in its top row) and Normal: the top row inset", "caption"), panels,
                new TsText("Send plane and the CTA Button", "caption"), send,
                new TsText("Bar: the lit item wears the CTA light", "caption"), MainBar(0, 1)));
            return page;
        }

        // The main bar (Explore · ✦ · You) with `chosen` chosen and `lit` lit
        private static VisualElement MainBar(int chosen, int lit)
        {
            var bar = new TsNavBar();
            const string accent = "--ts-accent";
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon) in new[] { ("Explore", "list"), ("", "sparkles"), ("You", "user") })
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, accent),
                    ChosenToken = accent, DiscInkToken = NavBarLookRule.InkOn(accent) });
            // - the main screen's look: Playful's bar solid (known once the bar sits under its look's root)
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.Show(new TsNavBar.Look { Fill = bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items));
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.HighlightIndex != lit) bar.Highlight(lit); if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        private static VisualElement Pointers(Texture2D backdrop)
        {
            var shot = Picture(backdrop);
            shot.style.height = StyleKeyword.Auto;
            var col = El("cg-col-gap");
            string[] names = { "Praça do Comércio", "Saved: Alfama", "Azu's tour", "A photo", "Quiz" };
            for (int k = 0; k < names.Length; k++) col.Add(Row(new TsPointer(names[k], k + "00 m") { Kind = k, Angle = 40 * k }));
            col.Add(Row(new TsPointer("Next stop", "40 m") { Kind = 0, Target = true }, new TsPointer("Pressed", "") { Kind = 2, ShowPressed = true }));
            col.Add(Row(new TsPointer("To the right", "2 min") { Kind = 1, Right = true }, new TsPointer { Look = "dot", Kind = 3 }, new TsPointer { Look = "arrow", Kind = 4, Angle = 90 }));
            shot.Add(col);
            return shot;
        }

        private static VisualElement Reconstructions(Texture2D backdrop)
        {
            var col = El("cg-col-gap");
            foreach (var (words, ai, form) in new[] { ("Reconstruction", "", "full"), ("Reconstruction", "AI", "full"), ("Reconstruction", "", "icon"), ("Reconstruction", "", "compact") })
            {
                var shot = Picture(backdrop);
                shot.Add(new TsRecon(words, ai) { Form = form });
                col.Add(shot);
            }
            col.Add(Row(new TsRecon("Imagined") { Imagined = true }, new TsRecon("Reconstruction") { Inert = true, style = { position = Position.Relative, left = StyleKeyword.Auto, bottom = StyleKeyword.Auto } }));
            return col;
        }

        private static VisualElement Materials(Texture2D backdrop)
        {
            var shot = Picture(backdrop);
            shot.style.height = StyleKeyword.Auto;
            var col = El("cg-col-gap");
            foreach (string kind in TsSurface.Kinds)
            {
                var piece = El("cg-material");
                TsSurface.Wear(piece, kind);
                piece.Add(new TsText("surface " + kind, "label"));
                col.Add(piece);
            }
            foreach (string kind in TsMaterial.Kinds)
            {
                var piece = El("cg-material");
                TsMaterial.Wear(piece, kind);
                piece.Add(new TsText(kind, "label"));
                col.Add(piece);
            }
            shot.Add(col);
            return shot;
        }

        private static readonly (string words, string icon, string family)[] NavItems =
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Listen", "music", "guides"), ("Play", "question", "play") };

        private static readonly (string words, string icon, string family)[] FamilyPair =
            { ("Media", "image", "media"), ("Animate", "animate", "animate"), ("Games", "star", "play") };

        private static VisualElement NavBar(TsNavBar.Look look, int chosen, string colour, (string words, string icon, string family)[] entries = null)
        {
            var bar = new TsNavBar();
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon, family) in entries ?? NavItems)
            {
                string token = colour ?? "--ts-family-" + family;
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconGroup, token),
                    ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
            }
            bar.Show(look, items);
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        private static VisualElement Fields(Texture2D backdrop)
        {
            var page = Page();
            var chrome = Picture(backdrop, "cg-shot cg-shot--top");
            var search = Field("search", "Search or ask", "", "", "chrome");
            search.AddTool("mic", "Speak");
            search.AddTool("sliders", "Filters").Selected = true;
            chrome.Add(search);
            var content = Field("search", "Search the wall", "Paco", "", "content");
            content.AddTool("sliders", "Filters");
            page.Add(Section("Fields",
                new TsText("Search box over the camera: the mic and Filters in the field (a filter on)", "caption"), chrome,
                new TsText("Search box on a page, filled", "caption"), content,
                new TsText("Text field: empty, focus, filled", "caption"),
                Field("text", "Your name", "", "", "content", "Name on the postcard"),
                Field("text", "Your name", "", "focus", "content", "Name on the postcard"),
                Field("text", "Your name", "Ana", "", "content", "Name on the postcard"),
                new TsText("Error, disabled, loading", "caption"),
                Field("text", "Your name", "A", "error", "content", "Name on the postcard", "Write at least two letters"),
                Field("text", "Your name", "", "disabled", "content", "Name on the postcard"),
                Field("search", "Search the wall", "Paco", "loading", "content")));
            return page;
        }

        // ----- Recorder: the Voice recorder's states over the guide's lit panel (DC-78, DC-84, DC-92, DC-99), the ask bar raised on it with
        // its lines and short words (DC-90, DC-100 a, DC-102, DC-104) and Send in its three places (DC-93) -----
        public static string AskLong => AppWords.Get("ask_bar_ph");
        public static string AskShort => AppWords.Get("ask_bar_ph_short");
        public const string AskTyped = "Was the King's Tower where the ministry is now? And who lived in it, before the earthquake took it? And is any of it left to see today? Could I walk there from here?";

        // A take's levels for the prints: a voice-like spread of loud and quiet
        public static float[] TakeLevels(int count = 160)
        {
            var levels = new float[count];
            for (int i = 0; i < count; i++) levels[i] = Mathf.Abs(Mathf.Sin(i * 1.7f) * Mathf.Cos(i * 0.31f)) * 0.8f + 0.15f;
            return levels;
        }

        public static TsField AskBar(string value = "")
        {
            var bar = new TsField("search", AskLong) { PlaceholderShort = AskShort, Lines = FieldLinesRule.UpTo, Lift = "raised", Value = value, name = "ask-bar" };
            bar.AddAskTools(_ => { });
            return bar;
        }

        // The guide's real panel (GuidePanelView, U-DC8) over the picture: its head, the context line, two suggested questions, the ask bar
        // with the given words; a posed recorder over it when given
        public static VisualElement GuidePanel(Texture2D backdrop, TsField bar, TsVoiceRecorder recorder = null, string width = "")
        {
            var shot = Picture(backdrop, width == "narrow" ? "cg-shot cg-shot--rec cg-shot--rec-auto" : "cg-shot cg-shot--rec");
            var panel = new TileStories.Guide.GuidePanelView(TileStories.Guide.GuidePanelPlace.Card);
            panel.AddToClassList("cg-rec-panel");
            panel.Show(new TileStories.Guide.GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Minutes = 3,
                Context = new TileStories.Guide.AskContext { Screen = TileStories.Guide.AskContextRule.ScreenCard, SectionName = "About", BlockTitle = "Quick facts" },
                Asks = new System.Collections.Generic.List<string> { "What happened in 1755?", "Who lived here?" },
            });
            panel.AskBar.Value = bar?.Value ?? "";
            if (recorder != null)
            {
                panel.Recorder.style.display = DisplayStyle.None;
                panel.hierarchy.Add(recorder);
            }
            shot.Add(width == "narrow" ? El("cg-line cg-line--fill cg-rec-half", panel, El("")) : panel);
            return shot;
        }

        public static TsVoiceRecorder PosedRecorder(RecorderMode mode, float seconds = 7f, float played = 1f)
        {
            var r = new TsVoiceRecorder { name = "recorder-" + mode.ToString().ToLowerInvariant() };
            TileStories.Guide.MascotProfile.Dress(r.Avatar.Face);
            r.Pose(mode, seconds, TakeLevels(), played);
            return r;
        }

        private static VisualElement Recorder(Texture2D backdrop)
        {
            var page = Page();
            var search = new TsField("search", "Search the wall") { Value = "tower by the river", Context = "chrome", Material = "glass", name = "search-send" };
            search.AddAskTools(_ => { });
            page.Add(Section("Voice recorder",
                new TsText("Tap: records (dot, time, wave; delete, pause, send)", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.Recording)),
                new TsText("Paused: play it back, record more, send", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.Paused, 7f, 0.35f)),
                new TsText("Playing back (40 %)", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.Previewing, 7f, 0.4f)),
                new TsText("Hold: let go to send, slide to cancel, up to lock", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.Holding, 4f)),
                new TsText("Slid left: let go to cancel", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.HoldCancel, 4f)),
                new TsText("Slid up: locked", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.HoldLocked, 5f))));
            page.Add(Section("Ask bar on the guide panel",
                new TsText("Empty: the long words, the mic", "caption"), GuidePanel(backdrop, AskBar()),
                new TsText("Three lines typed: Send (Enter = a new line)", "caption"), GuidePanel(backdrop, AskBar(AskTyped)),
                new TsText("Narrow: the short words", "caption"), GuidePanel(backdrop, AskBar(), null, "narrow")));
            page.Add(Section("Send in its three places",
                new TsText("Ask bar", "caption"), AskBar("Who built the King's Tower?"),
                new TsText("Voice recorder", "caption"), GuidePanel(backdrop, AskBar(), PosedRecorder(RecorderMode.Recording)),
                new TsText("Search", "caption"), search));
            return page;
        }

        // ----- Read: the App tab's read-along (TsReadAlong; DC-175, LY2 screen 7) on a block's text, posed head by head -----
        private const string ReadWords = "For about 250 years the kings of Portugal lived by the river, in a palace that opened straight onto the Tagus.";

        private static VisualElement Read(Texture2D backdrop)
        {
            var page = Page();
            page.Add(Section("Read-along on a block",
                new TsText("Comet: head mid-line 2, the tail across the break", "caption"), ReadBlock(backdrop, 12.5),
                new TsText("Strip 1: the head on \"of\"", "caption"), ReadBlock(backdrop, 6.6),
                new TsText("Strip 2: gliding Portugal -> lived", "caption"), ReadBlock(backdrop, 8.25),
                new TsText("Strip 3: \"by\", the end of line 1", "caption"), ReadBlock(backdrop, 9.6),
                new TsText("Strip 4: the light passes to line 2", "caption"), ReadBlock(backdrop, 12.2),
                new TsText("The line said: the tail stays", "caption"), ReadBlock(backdrop, 99)));
            page.Add(Section("Highlight styles",
                new TsText("Sentence", "caption"), ReadBlock(backdrop, 8.6, ReadAlongBandRule.Mode.Sentence),
                new TsText("Fill", "caption"), ReadBlock(backdrop, 8.6, ReadAlongBandRule.Mode.Fill),
                new TsText("Word (Reduce Motion: word by word)", "caption"), ReadBlock(backdrop, 8.6, ReadAlongBandRule.Mode.Word),
                new TsText("Trail 2", "caption"), ReadBlock(backdrop, 8.6, ReadAlongBandRule.Mode.Comet, 2),
                new TsText("Trail 14", "caption"), ReadBlock(backdrop, 12.6, ReadAlongBandRule.Mode.Comet, 14)));
            var caption = El("cg-read-cap", new TsText(ReadWords, "caption"));
            var capText = (TextElement)caption[0];
            capText.AddToClassList("cg-read-cap__text");
            Posed(capText, 8.6, ReadAlongBandRule.Mode.Comet, 6);
            page.Add(Section("Captions on dark glass", WithPicture(backdrop, caption)));
            return page;
        }

        // Hello while Azu says his line: the read-along on it (no rich-text mark), the head on its fourth word
        private static VisualElement HelloRead(Texture2D backdrop)
        {
            var view = (TileStories.AppShell.HelloView)Hello(backdrop);
            Posed(view.Line, 3.5, ReadAlongBandRule.Mode.Comet, 6);
            return view;
        }

        private static VisualElement ReadBlock(Texture2D backdrop, double head, ReadAlongBandRule.Mode mode = ReadAlongBandRule.Mode.Comet, int trail = 6)
        {
            var body = new TsText(ReadWords, "body");
            var block = El("cg-read-block", new TsText("LISBON \u00b7 C. 1500 TO 1755", "eyebrow"), new TsText("Two hundred and fifty years by the river", "title"), body);
            Posed(body, head, mode, trail);
            return WithPicture(backdrop, block);
        }

        private static void Posed(TextElement text, double head, ReadAlongBandRule.Mode mode, int trail)
        {
            var read = TsReadAlong.On(text);
            read.Mode = mode;
            read.Trail = trail;
            // - posed once the glyphs are laid out (the head past the end: the line said)
            text.RegisterCallback<GeometryChangedEvent>(_ => read.Pose(System.Math.Min(head, read.WordTexts.Count > 0 ? read.WordTexts.Count : head)));
        }

        private static VisualElement WithPicture(Texture2D backdrop, VisualElement part)
        {
            var shot = Picture(backdrop, "cg-shot cg-read-shot");
            shot.Add(part);
            return shot;
        }

        private static TsField Field(string kind, string placeholder, string value, string state, string context, string label = "", string error = "")
        {
            var f = new TsField(kind, placeholder) { Value = value, State = state, Context = context, LabelWords = label, Error = error };
            f.AddToClassList("cg-field");
            return f;
        }

        private static SubRowView SubRow(int open, string lines)
        {
            var row = new SubRowView { Lines = lines };
            row.AddButton("Guide", "sparkles", "guide");
            row.AddButton("About", "info", "story");
            row.AddButton("Media", "image", "media");
            row.AddButton("Save", "heart", "save");
            foreach (string sub in new[] { "Then & now", "Gallery", "3D", "360" }) row.AddSub(sub);
            row.Open = open;
            return row;
        }

        // ----- Start: the real view (AppShell's StartView) with its words from the word table, a first run -----
        private static VisualElement Start(Texture2D backdrop) =>
            new TileStories.AppShell.StartView(new TileStories.Data.StartScreenSettings(), backdrop);

        // ----- Hello: the real view (AppShell's HelloView, the guide's still) with its words from the word table, the EN and PT chip -----
        private static VisualElement Hello(Texture2D backdrop)
        {
            var view = new TileStories.AppShell.HelloView(backdrop, null, null);
            view.SetProgress(0, 3);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }

        // ----- Choose: the real view (AppShell's ChooseView): the quick icons, the welcome, the look and who is exploring -----
        private static VisualElement Choose(Texture2D backdrop)
        {
            var options = new TileStories.AppShell.ChooseOptions
            {
                Styles = new[] { "premium", "playful" }, Audiences = new[] { "expert", "fun" }, Lengths = new[] { "quick", "normal", "deep" },
            };
            var view = new TileStories.AppShell.ChooseView(backdrop, new[] { "style", "aud", "length" }, options,
                TileStories.AppShell.AppLaunchHost.QuickIcons, null, null, null, null);
            view.SetProgress(1, 3);
            return view;
        }

        // ----- the consent: the real page (AppShell's ConsentView: the adult's step, the guardian's, the child's) with the EN and PT chip -----
        private static VisualElement Consent(Texture2D backdrop, TileStories.Services.ConsentStep step = TileStories.Services.ConsentStep.Adult)
        {
            var view = new TileStories.AppShell.ConsentView(backdrop, TileStories.AppShell.AppConsent.AloneAge, false, null, null);
            view.ShowStep(step);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }

        // ----- the camera's panel: the real view (AppShell's CameraPageView), asking or refused -----
        private static VisualElement Camera(Texture2D backdrop, bool off)
        {
            var view = new TileStories.AppShell.CameraPageView(backdrop, "St George's Castle", null, null, null, null);
            view.Show(off, false);
            view.SetProgress(3, 4);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }
    }
}
