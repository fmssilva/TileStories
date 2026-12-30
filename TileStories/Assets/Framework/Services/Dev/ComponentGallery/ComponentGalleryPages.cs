// The ComponentGallery's pages: kit families and entry screens, kit views only.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryPages
    {
        public static VisualElement Build(ComponentGalleryHarness.Page page, Texture2D backdrop)
        {
            switch (page)
            {
                case ComponentGalleryHarness.Page.Start: return TileStories.AppShell.AppLaunchHost.MakeStart(); // the entry pages: the app's own builder and picture (demo = app, W4c)
                case ComponentGalleryHarness.Page.Hello: return Hello();
                case ComponentGalleryHarness.Page.Choose: return Choose();
                case ComponentGalleryHarness.Page.Consent: return Consent();
                case ComponentGalleryHarness.Page.Guardian: return Consent(TileStories.Services.ConsentStep.Guardian);
                case ComponentGalleryHarness.Page.Assent: return Consent(TileStories.Services.ConsentStep.Assent);
                case ComponentGalleryHarness.Page.Camera: return Camera(false);
                case ComponentGalleryHarness.Page.CameraOff: return Camera(true);
                case ComponentGalleryHarness.Page.Controls: return Controls(backdrop);
                case ComponentGalleryHarness.Page.Lists: return Lists(backdrop);
                case ComponentGalleryHarness.Page.Talk: return Talk(backdrop);
                case ComponentGalleryHarness.Page.Overlays: return Overlays(backdrop);
                case ComponentGalleryHarness.Page.Media: return Media(backdrop);
                case ComponentGalleryHarness.Page.Downloads: return Downloads(backdrop);
                case ComponentGalleryHarness.Page.Effects: return ComponentGalleryEffects.Build(backdrop);
                case ComponentGalleryHarness.Page.TapLooks: return ComponentGalleryTapLooks.Build(backdrop);
                case ComponentGalleryHarness.Page.Gestures: return ComponentGalleryGestures.Build(backdrop);
                case ComponentGalleryHarness.Page.Icons: return ComponentGalleryIcons.Build(backdrop);
                case ComponentGalleryHarness.Page.Nav: return Nav(backdrop);
                case ComponentGalleryHarness.Page.Fields: return Fields(backdrop);
                case ComponentGalleryHarness.Page.States: return States(backdrop);
                case ComponentGalleryHarness.Page.Avatar: return Avatar(backdrop);
                case ComponentGalleryHarness.Page.Recorder: return Recorder(backdrop);
                case ComponentGalleryHarness.Page.Read: return Read(backdrop);
                case ComponentGalleryHarness.Page.PageBars: return PageBars(backdrop);
                case ComponentGalleryHarness.Page.PageMarks: return PageMarks(backdrop);
                case ComponentGalleryHarness.Page.MediaControls: return ComponentGalleryMediaControls.Build(backdrop);
                case ComponentGalleryHarness.Page.Sheet: return ComponentGallerySheet.Build(backdrop);
                case ComponentGalleryHarness.Page.Timeline: return ComponentGalleryTimeline.Build(backdrop);
                case ComponentGalleryHarness.Page.Explore: return new TileStories.AppShell.ExploreView(true, null);
                case ComponentGalleryHarness.Page.TplSheet: return ComponentGalleryTemplates.Sheet(backdrop);
                case ComponentGalleryHarness.Page.TplFull: return ComponentGalleryTemplates.Full(backdrop);
                case ComponentGalleryHarness.Page.TplList: return ComponentGalleryTemplates.List(backdrop);
                case ComponentGalleryHarness.Page.TplForm: return ComponentGalleryTemplates.Form(backdrop);
                case ComponentGalleryHarness.Page.TplAr: return ComponentGalleryTemplates.Ar(backdrop);
                case ComponentGalleryHarness.Page.Marks: return ComponentGalleryMarks.Build(backdrop);
                case ComponentGalleryHarness.Page.CardMarks: return ComponentGalleryMarks.Card(backdrop);
                default: return Kit(backdrop);
            }
        }

        private static VisualElement El(string cls, params VisualElement[] kids)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) if (c != "") e.AddToClassList(c);
            foreach (var k in kids) e.Add(k);
            return e;
        }

        internal static VisualElement Section(string title, params VisualElement[] kids)
        {
            var head = new TsText(title, "eyebrow");
            head.AddToClassList("cg-section__title");
            var s = El("cg-section", new TsDivider(), head); // the kit's hairline between sections, never a border of the gallery's own
            foreach (var k in kids) s.Add(k);
            return s;
        }

        private static VisualElement Row(params VisualElement[] kids) => El("cg-line", kids);

        private static TsCommandRows LoneWell(bool fill)
        {
            var rows = new TsCommandRows { name = fill ? "cg-commands-fill" : "cg-commands-fit", Fill = fill };
            rows.Item.Add(new TsIconButton(TsIcons.SeeThrough) { name = "cg-commands-eye" });
            rows.AddSlot(new TsIconButton(TsIcons.FullScreen) { name = "cg-commands-expand" });
            return rows;
        }

        private static VisualElement Labeled(string under, VisualElement part) => El("cg-cell", part, Under(under));

        internal static TsText Under(string words)
        {
            var under = new TsText(words, "caption");
            under.AddToClassList("cg-cell__under");
            return under;
        }

        private static VisualElement Downloads(Texture2D backdrop)
        {
            var page = Page(backdrop);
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

        // Settings › Downloads on the kit's one glass (TsPanel) over the wall, never a plate that wears its own surface
        private static VisualElement Plate(PackService pack)
        {
            var plate = new TsPanel();
            plate.AddToClassList(DownloadsView.Block + "-plate");
            plate.AddToClassList("cg-wide");
            plate.Add(new DownloadsView(() => pack) { First = true });
            return plate;
        }

        private sealed class GalleryFreeSpace : IFreeSpace
        {
            public GalleryFreeSpace(long? free) => FreeBytes = free;
            public long? FreeBytes { get; }
        }

        private static VisualElement Kit(Texture2D backdrop)
        {
            var scroll = Page(backdrop);
            var main = new TsButton("Open the story");
            var pressed = new TsButton("Open the story") { ShowPressed = true };
            var disabled = new TsButton("Open the story");
            disabled.SetEnabled(false);
            var focused = new TsButton("Open the story") { ShowFocus = true };
            scroll.Add(Section("Buttons",
                new TsText("Button", "title"),
                Row(Labeled("Normal", main), Labeled("Pressed", pressed)),
                Row(Labeled("Disabled", disabled), Labeled("Focused", focused)),
                Row(Labeled("Secondary act", new TsButton("Map") { Act = TsButton.SecondaryAct, Icon = TsIcons.Map }), Labeled("Quiet act", new TsButton("See all") { Act = TsButton.QuietAct })),
                new TsButton("Put it on the wall") { Full = true },
                Row(Labeled("Icon buttons", new TsIconButton(TsIcons.Search)), Labeled("Main act", new TsIconButton(TsIcons.Play) { Act = TsIconButton.MainAct }), new TsIconButton(TsIcons.GuidedTour) { Named = true, Label = "Tour" }),
                ComponentGalleryOptions.Buttons()));

            var family = new TsChip("Family", "filter", true);
            family.Dot(true, "ts-dot--stories");
            var history = new TsChip("History");
            history.Dot(true, "ts-dot--play");
            var art = new TsChip("Art", "filter", true);
            art.Dot(true, "ts-dot--media");
            scroll.Add(Section("Chips",
                new TsText("Chip", "title"),
                Row(family, history, art),
                Row(new TsChip("Who built it?", "suggestion"), new TsChip("Tell me more", "suggestion") { Icon = TsIcons.Sparkles }),
                Row(new TsChip("Speed", "suggestion") { Value = "1x" }, Labeled("Pressed", new TsChip("Story", "filter", true) { ShowPressed = true }))));

            var on = new TsSwitch(true);
            scroll.Add(Section("Controls and lists",
                new TsListRow("Reduce motion", "Calm fades instead of moves", "sliders") { Trailing = new TsSwitch(false) },
                new TsListRow("Sound", "", "sound") { Trailing = on },
                new TsListRow("Language", "English", "chat") { Trailing = new TsIcon(TsIcons.Forward) }));

            scroll.Add(Section("Command rows: width (fit the content, or Fill the parent)",
                Labeled("Fit (default)", LoneWell(false)), Labeled("Fill", LoneWell(true))));

            scroll.Add(Section("List states",
                new TsList { name = "cg-list" }));
            var states = scroll.Q("cg-list");
            states.Add(new TsListRow("Rest", "Plain", "chat") { Trailing = new TsIcon(TsIcons.Forward) });
            states.Add(new TsListRow("Pressed", "The shade", "chat") { ShowPressed = true });
            states.Add(new TsListRow("Focus", "The ring", "chat") { ShowFocus = true });
            states.Add(new TsListRow("Chosen", "The visitor's pick", "chat") { Chosen = true });

            var solid = new TsPanel();
            solid.Add(new TsText("Before you start", "eyebrow"));
            solid.Add(new TsText("The panel: the one glass", "heading"));
            solid.Add(new TsText("It holds a block of content on the panel ground.", "body"));
            var nested = new TsPanel(); // a panel in a panel: the kit draws its raised effect by itself
            nested.Add(new TsText("Nested: the raised effect on the panel's glass", "caption"));
            solid.Add(nested);
            scroll.Add(Section("Surfaces", solid));

            var messages = new List<VisualElement>();
            var banner = new TsNotice("You are offline: the stories you saved still play.", "system", "warn") { Icon = TsIcons.Cloud, Sub = "What you send goes later.", Wide = true };
            banner.AddAction("OK", null);
            messages.Add(banner);
            messages.Add(Row(new TsNotice("Offline", "system", "warn") { Icon = TsIcons.Cloud, Compact = true, Tapped = () => { } },
                new TsNotice("Saved to your album.", "system", "ok") { Icon = TsIcons.Check },
                new TsNotice("Getting the wall ready", "system", "info")));
            var offer = new TsNotice("Take the visit with you?", "toast") { Sub = "Download it now and it works even without a network.", Stack = true, Wide = true };
            offer.AddAction("Download", null, TsButton.MainAct);
            offer.AddAction("Not now", null);
            messages.Add(offer);
            messages.Add(new TsNotice("Tap a tile to hear its story.", "toast"));
            messages.Add(Row(new TsDots(3, 1), new TsTiles(), new TsSpinner()));
            scroll.Add(Section("Messages", messages.ToArray()));
            scroll.Add(ComponentGalleryOptions.Notices());

            var list = new TsChoice("list");
            list.AddOption("Expert", "Dates, sources and the details", "expert");
            list.AddOption("Fun", "Short stories, games and a playful guide", TsIcons.Community);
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

            scroll.Add(Section("Type options (AT-146, AT-147)",
                new TsText("Open: a larger body line", "open"), new TsText("Small: the smallest words", "small"),
                new TsText("Label, bold", "label") { Weight = "bold" }, new TsText("Heading, regular", "heading") { Weight = "regular" },
                new TsText("Body, italic", "body") { Italic = true }, new TsText("Body with " + TsText.Strong("strong") + " words", "body") { enableRichText = true },
                new TsText("Ellipsis: one line, cut when the words run longer than the line can hold", "label") { Ellipsis = true },
                new TsText("Align start", "caption") { Align = "start" }, new TsText("Align center", "caption") { Align = "center" }, new TsText("Align end", "caption") { Align = "end" },
                new TsBadge("Caption: the words being said, on the ink plate, wrapping to a second line when they run long", "caption")));

            foreach (var section in Globals(backdrop)) scroll.Add(section);
            return scroll;
        }

        // a demo page over the wall, its glass source behind the scroll (fixed, as the camera behind the app): every panel, notice, field
        // and chip on it sees what it sits on, as in the app; never a page on a bare ground
        internal static TsScroll Page(Texture2D backdrop)
        {
            var scroll = new TsScroll();
            scroll.AddToClassList("cg-page");
            scroll.hierarchy.Insert(0, ComponentGalleryHelpers.Wall(backdrop));
            scroll.hierarchy.Insert(1, new TsBackdrop(TsBackdrop.Words, null) { Grounded = true }); // the app page's one glass ground over the wall
            return scroll;
        }

        private static int _onPages;

        // a part on an app page, built as the app builds a page: the wall (the glass source) under a TsScrollPage over its layer
        // (PageView: its head, the paper ground, the body); never an own frame or a head placed by hand
        private static VisualElement OnPage(Texture2D backdrop, bool tall, string title, System.Action<TsTopBar> head, params VisualElement[] body)
        {
            var shot = Picture(backdrop, tall ? "cg-shot cg-shot--tall cg-shot--top" : "cg-shot cg-shot--top");
            var page = TsScrollPage.Over(shot, "cg-on-page-" + _onPages++);
            page.Head.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Stories"));
            page.Head.SetTitle(title);
            head?.Invoke(page.Head);
            page.View.Root.style.display = DisplayStyle.Flex;
            foreach (var b in body) page.Body.Add(b);
            return shot;
        }

        internal static VisualElement Picture(Texture2D backdrop, string cls = "cg-shot")
        {
            var shot = El(cls);
            shot.Add(ComponentGalleryHelpers.Wall(backdrop));
            return shot;
        }

        private static VisualElement Controls(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var three = new TsSegmented(new[] { "Then", "Both", "Now" }, 1);
            var two = new TsSegmented(new[] { "Light", "Dark" }, 0);
            var longWords = new TsSegmented(new[] { "Portugu\u00eas (Portugal)", "Phone", "English" }, 0);
            var list = new TsSegmented(new[] { "Internacionaliza\u00e7\u00e3o", "Phone", "English" }, 0);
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

        private static VisualElement Lists(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var scroll = new TsChipRow();
            string[] words = { "Story", "Media", "Guides", "Play", "Visit", "History", "Family", "Art", "Who built it?", "Why here?" };
            for (int i = 0; i < words.Length; i++) scroll.Add(new TsChip(words[i], "filter", i == 0));
            var fits = new TsChipRow();
            fits.Add(new TsChip("Story", "filter", true));
            fits.Add(new TsChip("Media"));
            var wrap = new TsChipRow(true);
            foreach (string q in new[] { "Who built it?", "Why here?", "When did it fall?" }) wrap.Add(new TsChip(q, "suggestion"));
            page.Add(Section("Lists and messages",
                new TsText("Badge and tag", "title"),
                Row(new TsBadge("Then", "tag"), new TsBadge("3D", "tag")),
                new TsText("Progress", "title"),
                new TsProgress("bar", 0.62f),
                new TsProgress(2, 4),
                new TsText("Chip row", "title"),
                new TsText("Scrolls: the far edge fades", "caption"), scroll,
                new TsText("Fits: no fade", "caption"), fits,
                new TsText("Wraps (F7)", "caption"), wrap));
            page.Add(ComponentGalleryOptions.Badges());
            return page;
        }

        private static VisualElement Talk(Texture2D backdrop)
        {
            var page = Page(backdrop);
            // each bubble where the app shows it: the tip over the world, the conversation in the guide panel (GuidePanelView.DrawThread)
            var tip = Picture(backdrop);
            tip.Add(new TsBubble("Tap a tile to hear its story.", "down"));
            page.Add(Section("Talk",
                new TsText("Bubble", "title"),
                new TsText("Tail down (one size), over the world", "caption"), tip,
                new TsText("A conversation in the guide panel: the visitor's words (Mine), the guide's, a note with its picture", "caption"),
                GuidePanel(backdrop, AskBar(), thread: new System.Collections.Generic.List<TileStories.Guide.GuideThread.Line>
                {
                    new(TileStories.Guide.GuideThread.Kind.Visitor, "What is the tower on the left?", null),
                    new(TileStories.Guide.GuideThread.Kind.Guide, "That is the King's Tower, built around 1580.", null),
                    new(TileStories.Guide.GuideThread.Kind.Showed, "the gallery", backdrop),
                })));
            return page;
        }

        private static VisualElement PageBars(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var gradient = Picture(backdrop, "cg-shot cg-shot--top");
            gradient.Add(Titled("Ribeira Palace", "back", "close", TsTopBar.Large));
            var capsule = Picture(backdrop, "cg-shot cg-shot--top");
            var card = new TileStories.Card.CardFlowHeader(capsule, () => { }); // the card's own head at Half: the path's capsule over the picture (demo = app)
            card.SetTitle("The royal procession");
            card.Bar.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Stories"));
            card.Show(true, TileStories.Card.CardFlowRule.Place.Half);
            var opaque = OnPage(backdrop, false, "The royal procession", null);
            var bottom = Picture(backdrop, "cg-shot cg-shot--foot");
            bottom.Add(new TsPanelBar(Row(new TsIconButton(TsIcons.FullScreen) { Minor = true }), side: TsPanelBar.Bottom));
            page.Add(Section("Panel bar: Gradient on top, the card's head with its path capsule over a picture, a page's head on its page, Gradient at the foot", gradient, capsule, opaque, bottom));
            var guideHead = new TsTopBar(null, null, null) { Form = TsTopBar.InPanel };
            guideHead.Lead(Avatar("m", AvatarState.Cta));
            guideHead.SetTitle("Tap and I'll show you the Ribeira Palace");
            guideHead.Subtitle = "3 min \u00b7 Azu, your guide";
            var inPanel = new TsPanel();
            inPanel.Add(guideHead);
            var pinnedShot = Picture(backdrop, "cg-shot cg-shot--top");
            var pinned = new TsTopBar(null, null, null) { Form = TsTopBar.Pinned, PinnedIn = true };
            pinned.Hold(El("cg-md-head", new TsSegmented(new[] { "Grid", "Timeline" }, 0),
                new TsField("button") { Lead = "All \u00b7 12" }));
            pinnedShot.Add(pinned);
            page.Add(Section("Top bar in a panel (the avatar, the heading over its line) and pinned over a scroll (the gallery's line)", inPanel, pinnedShot));
            page.Add(Section("Scroll page (L5): the eyebrow over the content and a pinch's dots; scrolled, the pinned bar", ScrollPageShot(backdrop, false), ScrollPageShot(backdrop, true)));
            page.Add(Section("Scroll page Over a layer (a block's full view): the head's title, its siblings' chips pinned in the head, the story, the foot's links; Turns: a sideways swipe or a chip turns to the next", ScrollPageOverShot(backdrop, 0), ScrollPageOverShot(backdrop, 1)));
            page.Add(Section("Scroll page in the world (U-MD11): in a dock over a stand-in wall, its first row printed through the world door", ScrollPageWorldShot(backdrop)));
            page.Add(Section("Item bar: 1 of 12", ItemBarShot(backdrop, 12, 0)));
            page.Add(Section("Item bar: the filtered list, 2 of 5", ItemBarShot(backdrop, 5, 1)));
            page.Add(ComponentGalleryOptions.TopBars(backdrop));
            return page;
        }

        private static VisualElement[] Globals(Texture2D backdrop)
        {
            var onPage = OnPage(backdrop, false, "The royal procession", null,
                new TsText("The chapel's pillars were faced in blue and white tiles in 1720, each panel telling one scene of the king's procession to the river.", "body"));
            var overPicture = Picture(backdrop, "cg-shot cg-shot--top");
            overPicture.Add(new TsPanelBar(Head(), side: TsPanelBar.Top));
            var litBar = OnPage(backdrop, false, "The royal procession", h => h.WhereLit = true);
            var top = Section("Top bar (AT-65): Page, Over a picture; the other place lit (AT-70 option)", onPage, overPicture, litBar);
            var panel = new TsPanel() { name = "cg-globals-panel" };
            panel.Add(new TsText("Filters", "title"));
            panel.Add(new TsText("Show the places of one family, one time or one kind of story.", "body"));
            panel.Add(Row(new TsChip("Family", "filter", true), new TsChip("History"), new TsChip("Art", "filter", true)));
            var well = new TsPanel() { name = "cg-globals-well" }; // a panel on the panel's glass: the kit draws its effect only
            well.Add(new TsText("When", "label"));
            well.Add(new TsText("1500 to 1755", "body"));
            panel.Add(well);
            return new[]
            {
                top,
                Section("Bars (AT-66, NB-101): the card bar at rest and each group chosen; the main bar at rest and Explore chosen", GroupBars()),
                Section("Hand line (AT-64): the main act, the secondary act, normal panel; a solid panel with a raised well (E6)",
                    Row(Labeled("Main act", new TsButton("Start")), Labeled("Secondary act", new TsButton("Later") { Act = TsButton.SecondaryAct })),
                    Row(Labeled("Disc", new TsIconButton(TsIcons.Search)), Labeled("Main disc", new TsIconButton(TsIcons.Play) { Act = TsIconButton.MainAct })),
                    panel),
            };
        }

        private static readonly (string words, string icon, string group)[] BarGroups =
            { ("About", "info", "about"), ("Media", "image", "media"), ("Animate", "animate", "animate"), ("Stories", "bookOpen", "stories"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        private static VisualElement[] GroupBars()
        {
            var col = new List<VisualElement>();
            for (int chosen = -1; chosen < BarGroups.Length; chosen++)
                col.Add(Bar(ComponentGalleryLevel4.CardItems(BarGroups), chosen < 0 ? -1 : chosen + 1, 0, "cg-globals-bar-" + (chosen < 0 ? "rest" : BarGroups[chosen].group)));
            foreach (int chosen in new[] { -1, 0 })
                col.Add(Bar(ComponentGalleryLevel4.MainItems(), chosen, 1, "cg-globals-main-" + (chosen < 0 ? "rest" : "explore")));
            return col.ToArray();
        }

        private static VisualElement Bar(List<TsNavBar.ItemLook> items, int chosen, int lit, string id)
        {
            var bar = new TsNavBar { name = id };
            bar.RegisterCallback<AttachToPanelEvent>(_ => { bar.Show(items); bar.Highlight(lit); });
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        private static TsPanelBar Titled(string title, string lead, string trail, string form)
        {
            var bar = new TsTopBar(null, null, null) { Form = form };
            bar.SetTitle(title);
            bar.SetEnd(false, false);
            bar.Lead(TsTopBar.Slot(lead));
            bar.AddTrail(TsTopBar.Slot(trail == "settings" ? "sliders" : trail));
            return new TsPanelBar(bar, TsPanelBar.Top);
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
            bar.Show(thumbs, current);
            var shot = Picture(backdrop, "cg-shot cg-shot--foot cg-itembar");
            shot.Add(bar);
            return shot;
        }

        private static VisualElement ScrollPageShot(Texture2D backdrop, bool scrolled)
        {
            var page = new TsScrollPage("cg-scroll-page", "Media", 6);
            page.Scroll.Add(new TsListRow("Ribeira Palace", "12 things to see", "grid") { Trailing = new TsIcon(TsIcons.Forward) });
            page.Scroll.Add(new TsListRow("The great earthquake", "1 November 1755", "clock") { Trailing = new TsIcon(TsIcons.Forward) });
            page.Scroll.Add(new TsListRow("The new square", "Pombaline", "compass") { Trailing = new TsIcon(TsIcons.Forward) });
            if (scrolled)
            {
                page.Pinned.Hold(El("cg-md-head", new TsSegmented(new[] { "Grid", "Timeline" }, 0),
                    new TsField("button") { Lead = "All \u00b7 12" }));
                page.Pinned.style.display = DisplayStyle.Flex;
                page.Pinned.PinnedIn = true;
            }
            else
            {
                page.Dots.At = 2;
                page.Dots.style.display = DisplayStyle.Flex;
            }
            var shot = Picture(backdrop, "cg-shot cg-shot--top"); // the wall under the page, as in the app: never an own opaque frame
            shot.Add(page.Root);
            return shot;
        }

        private static readonly (string Name, string Icon, string Words)[] OverPages =
        {
            ("The royal procession", TsIcons.Story, "For about 250 years the kings of Portugal lived by the river, in a palace that opened onto the square."),
            ("The great earthquake", TsIcons.Story, "On 1 November 1755 the ground shook, the river rose, and the palace with its library was gone by evening."),
            ("The new square", TsIcons.Story, "Pombal's engineers drew a square open to the water, its arcades on a grid the city still walks."),
        };

        private static VisualElement ScrollPageOverShot(Texture2D backdrop, int at)
        {
            var layer = Picture(backdrop, "cg-shot cg-shot--tall cg-shot--top"); // the wall under the layer, as in the app
            var page = TsScrollPage.Over(layer, "cg-scroll-over-" + at);
            page.Head.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Stories"));
            page.Head.SetEnd(true, false);
            page.View.Root.style.display = DisplayStyle.Flex;
            var chips = new TsChipRow();
            var foot = new TileStories.Card.PageFootView();
            var story = new TsText("", "body");
            int current = -1;
            void Show(int index)
            {
                current = index;
                page.Head.SetTitle(OverPages[index].Name);
                for (int i = 0; i < chips.contentContainer.childCount; i++)
                {
                    var chip = (TsChip)chips.contentContainer[i];
                    chip.On = i == index;
                    chip.Words = i == index ? OverPages[i].Name : "";
                }
                chips.Reveal(chips.contentContainer[index]);
                story.Words = OverPages[index].Words;
                foot.Show("Previous", index > 0 ? OverPages[index - 1].Name : null, () => Show(index - 1),
                    "Next", index < OverPages.Length - 1 ? OverPages[index + 1].Name : null, () => Show(index + 1));
            }
            for (int i = 0; i < OverPages.Length; i++)
            {
                int index = i;
                chips.Add(new TsChip("", clicked: () => Show(index)) { Icon = OverPages[i].Icon, tooltip = OverPages[i].Name });
            }
            page.Pin(chips);
            page.Body.Add(story);
            page.Body.Add(foot.Root);
            page.Turns(direction => current + direction >= 0 && current + direction < OverPages.Length, direction => Show(current + direction));
            Show(at);
            return layer;
        }

        private static VisualElement ScrollPageWorldShot(Texture2D backdrop)
        {
            var wall = Picture(backdrop, "cg-shot cg-shot--top");
            wall.name = "cg-scroll-world";
            var dock = new TsSheet(true) { name = "cg-scroll-dock" };
            var page = new TsScrollPage("cg-scroll-page", "Media", 6);
            var rows = new[] { ("Ribeira Palace", "12 things to see", "grid"), ("The great earthquake", "1 November 1755", "clock"), ("The new square", "Pombaline", "compass") };
            var slots = new List<WorldSlot>();
            foreach (var (title, line, icon) in rows)
            {
                var row = new TsListRow(title, line, icon);
                page.Scroll.Add(row);
                slots.Add(new WorldSlot { ItemId = title, Picture = backdrop, Slot = () => ScreenFrame.RectOf(row) });
            }
            wall.Add(dock);
            page.PlaceIn(PagePlace.World, dock);
            wall.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                DemoWorldStage.UseIn(wall);
                dock.Open("demo");
                page.PlaceIn(PagePlace.World, dock);
                page.Print("cg-scroll-page", "", slots);
            });
            wall.RegisterCallback<DetachFromPanelEvent>(_ => page.StopPrint());
            return wall;
        }

        private static VisualElement PageMarks(Texture2D backdrop)
        {
            var page = Page(backdrop);
            page.Add(Section("Chevron: Primary, Secondary",
                Row(Labeled("Primary", new TsChevron(TsChevron.Down)), Labeled("Up", new TsChevron(TsChevron.Up)),
                    Labeled("Secondary", new TsChevron(TsChevron.Down, TsChevron.Secondary)))));
            var shot = Picture(backdrop, "cg-shot");
            shot.Add(Marker(new TsPointMarker(1), "cg-marker cg-marker--a"));
            shot.Add(Marker(new TsPointMarker(2), "cg-marker cg-marker--b"));
            shot.Add(Marker(new TsPointMarker(3) { Chosen = true }, "cg-marker cg-marker--c"));
            page.Add(Section("Point marker: category colours 1 and 2, chosen 3", shot));
            var framed = Picture(backdrop, "cg-shot");
            var layer = new TsPointLayer { name = "cg-pointlayer" };
            var boxes = new[] { new Rect(0.08f, 0.15f, 0.2f, 0.3f), new Rect(0.45f, 0.3f, 0.25f, 0.4f), new Rect(0.75f, 0.55f, 0.2f, 0.35f) };
            for (int i = 0; i < boxes.Length; i++)
            {
                layer.Point(i + 1, null);
                layer.Box(i, boxes[i]);
            }
            layer.Choose(1);
            framed.Add(layer);
            page.Add(Section("Point layer: 2 chosen, its gold frame, its number beside the frame", framed));
            var empty = new TsEmptyState("The palace in 3D is still on its way", "This model isn't on this wall yet. Meanwhile, the Ribeira Palace has 11 more things to see.");
            empty.Actions.Add(new TsButton("See the palace's 11") { Icon = TsIcons.Gallery });
            empty.Actions.Add(new TsButton("Back") { Act = TsButton.SecondaryAct, Icon = TsIcons.Back });
            page.Add(Section("States > Empty: Coming soon", OnPage(backdrop, true, "Ribeira Palace", null, empty)));
            var stage = new TsPanel() { name = "cg-stage" };
            stage.Add(new TsText("Stage: the plate over the wall", "heading"));
            var glass = new TsPanel();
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

        private static VisualElement Overlays(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var onPage = OnPage(backdrop, false, "Ribeira Palace", h => h.Form = TsTopBar.Large, new TsText("For about 250 years the kings of Portugal lived by the river.", "body"));
            var overPic = Picture(backdrop, "cg-shot cg-shot--top");
            overPic.Add(Titled("", "close", "settings", TsTopBar.Large));
            var sheetShot = Picture(backdrop, "cg-shot cg-shot--tall");
            var sheet = new TsSheet("Ribeira Palace", "Royal \u00b7 lost in 1755");
            sheet.Add(new TsListRow("Stories", "", "chat") { Trailing = new TsIcon(TsIcons.Forward) });
            sheet.Add(new TsListRow("Tours", "", "tour") { Trailing = new TsIcon(TsIcons.Forward) });
            sheetShot.Add(sheet);
            page.Add(Section("Overlays",
                new TsText("Top bar", "title"),
                new TsText("On a page: large title, back and close", "caption"), onPage,
                new TsText("Over a picture: its buttons only", "caption"), overPic,
                new TsText("Sheet at Half, with its grabber", "caption"), sheetShot));
            return page;
        }

        private static VisualElement Media(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var motifs = El("cg-motifs");
            foreach (string m in TsMaskedImage.Motifs)
            {
                var pic = new TsMaskedImage(backdrop, m);
                pic.AddToClassList("cg-motif__pic");
                motifs.Add(El("cg-motif", pic, new TsText(m, "caption")));
            }
            var look = new TsMaskedImage(backdrop);
            look.AddToClassList("cg-motif-look");
            page.Add(Section("Media",
                new TsText("Media frame", "title"),
                new TsText("The app's frame: dim in dark", "caption"),
                new TsMediaFrame(backdrop),
                new TsText("Plain: cover, contain, stretch; missing (its words); a round crop round a focus (Crop)", "caption"), PlainFrames(backdrop),
                new TsText("Media tile", "title"),
                new TsText("A grid's tile: big with its Full disc, a video's Play, a mark; the card's (Size s) with its kind chip", "caption"), MediaTiles(backdrop),
                new TsText("The card's Best of, as the card builds it (its MediaPreviewView over the card gallery's place): the big tile and a column of two", "caption"), BestOf(TileStories.Card.BuiltInBlocks.MediaPreviewBestOf),
                new TsText("The card's strip; its wow row, the tile with a Corner disc", "caption"), BestOf(TileStories.Card.BuiltInBlocks.MediaPreviewStrip), BestOf(TileStories.Card.BuiltInBlocks.MediaPreviewWow),
                new TsText("Flush: the tile fills its holder edge to edge, no rounding (a hero's model)", "caption"), FlushTile(backdrop),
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
                new TsText("Stacked: a place's card in a strip, the picture over its name", "caption"),
                El("cg-row", new TsPictureLink(backdrop, "", "Castle Keep") { Stacked = true }),
                ComponentGalleryOptions.Surfaces(Materials(backdrop)),
                new TsText("Content motifs (TsMaskedImage): soft, arch, scallop, cartouche", "caption"), motifs,
                new TsText("The look's own motif", "caption"), look));
            return page;
        }

        private static VisualElement PlainFrames(Texture2D backdrop)
        {
            // each frame in a thumb cell (the slot a client gives it, sized by the thumb token): the frame never sizes itself here
            var row = El("cg-row cg-row--gap");
            foreach (string fit in TsMediaFrame.Fits)
            {
                var frame = new TsMediaFrame { Plain = true, Fit = fit, name = "plain-" + fit };
                frame.PlainPicture.style.backgroundImage = backdrop;
                row.Add(El("cg-thumb-cell", frame));
            }
            var missing = new TsMediaFrame { Plain = true, Missing = true, name = "plain-missing" };
            missing.Unavailable.Words = "Picture unavailable";
            row.Add(El("cg-thumb-cell", missing));
            var crop = new TsMediaFrame { Plain = true, name = "plain-crop" };
            TsMediaFrame.Thumb(crop);
            crop.PlainPicture.style.backgroundImage = backdrop;
            crop.RegisterCallback<GeometryChangedEvent>(_ => crop.Crop(new Vector2(0.3f, 0.4f), 3f, backdrop != null && backdrop.height > 0 ? (float)backdrop.width / backdrop.height : 1f));
            row.Add(El("cg-thumb-cell", crop));
            return row;
        }

        // The card's media preview (best of, strip, wow) through the card's own MediaPreviewView, bound as the card binds it, over the card
        // gallery's Best of place (CardGalleryDefinitions.BestOfCase): the demo is what the card shows, never a mosaic built by hand
        private static VisualElement BestOf(string variant)
        {
            var (poi, set) = TileStories.Card.CardGalleryDefinitions.BestOfCase();
            // as the card picks it: the strip is a poor place's (fewer than PoorBelow media), the wow block names the kind the card adds
            if (variant == TileStories.Card.BuiltInBlocks.MediaPreviewStrip)
                set = new TileStories.Media.MediaSet(set.Subject, System.Linq.Enumerable.ToList(System.Linq.Enumerable.Take(set.Items, TileStories.Media.MediaHighlightsRule.PoorBelow - 1)), set.Stages, set.Axis);
            string key = variant == TileStories.Card.BuiltInBlocks.MediaPreviewWow
                ? TileStories.Card.BlockStackBuilder.MediaWowKey + "_" + TileStories.Media.MediaHighlightsRule.Blocks(set, 0, "").Extra : "cg-" + variant;
            var parts = new TileStories.Card.BlockBindContext { Media = new TileStories.Card.CardGalleryMedia(), PlaceMedia = set, Variant = variant };
            var context = TileStories.Card.CardContextBuilder.Build(parts, poi, null, null, "en", null);
            var view = new TileStories.Card.MediaPreviewView();
            view.Root.name = "cg-best-of-" + variant;
            view.Bind(new TileStories.Data.BlockInstanceData { key = key, kind = TileStories.Card.BuiltInBlocks.MediaPreviewKind, variant = variant }, context);
            view.Root.RegisterCallback<DetachFromPanelEvent>(_ => view.Unbind());
            return view.Root;
        }

        private static VisualElement FlushTile(Texture2D backdrop)
        {
            var holder = El("cg-flush");
            holder.name = "flush-holder";
            var tile = new TsMediaTile { Flush = true };
            tile.SetPicture(backdrop);
            holder.Add(tile);
            return holder;
        }

        private static TsMediaTile MediaTile(Texture2D backdrop, string shape, System.Action<TsMediaTile> form, string size = "m")
        {
            var tile = new TsMediaTile { Shape = shape, Size = size };
            tile.SetPicture(backdrop);
            form?.Invoke(tile);
            return tile;
        }

        // a grid's tiles in a strip (TsMediaGrid Height cell): the grid sizes them, never the page
        private static VisualElement MediaTiles(Texture2D backdrop)
        {
            var grid = new TsMediaGrid { Height = "cell", name = "cg-media-tiles" };
            var row = grid.AddRow();
            grid.Place(row, MediaTile(backdrop, "big", t => { t.ShowTag("Playing"); t.Gallery(false, true, true); }));
            grid.Place(row, MediaTile(backdrop, "square", t => { t.ShowChip("0:55", "play"); t.Gallery(true, false, false); }));
            grid.Place(row, MediaTile(backdrop, "square", t => { t.Mark = true; t.ShowChip("360", "compass"); t.Stage = true; }));
            grid.Place(row, MediaTile(backdrop, "square", t => t.ShowChip("3", "animate"), "s"));
            return grid;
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
            var row = El("cg-row cg-row--gap-l");
            row.Add(new TsStatusDot("stop"));
            row.Add(new TsStatusDot("stop") { On = true });
            row.Add(new TsStatusDot("stop") { Moment = true });
            row.Add(new TsStatusDot("event"));
            row.Add(new TsStatusDot("event") { On = true });
            return row;
        }

        private static VisualElement Nav(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var overPic = Picture(backdrop);
            overPic.Add(NavBar(1, null, "cg-nav-over-picture"));
            page.Add(Section("Nav",
                new TsText("Navigation bar", "title"),
                new TsText("As the app: the chosen disc rises, the bar sinks, the section's colour", "caption"), NavBar(1, null, "cg-nav-app"),
                new TsText("Over a picture", "caption"), overPic,
                new TsText("The card bar: Animate beside Games, each chosen", "caption"),
                El("cg-navbar-pair", NavBar(1, FamilyPair, "cg-nav-pair-media"), NavBar(2, FamilyPair, "cg-nav-pair-animate")),
                new TsText("Sub-row", "title"),
                new TsText("Media's kinds, Gallery chosen", "caption"), SubRow(true),
                new TsText("Closed", "caption"), SubRow(false)));
            page.Add(ComponentGalleryOptions.NavBars(backdrop, NavItems));
            return page;
        }

        private static readonly string[] StateNames = { "Normal", "CTA", "Selected", "CTA + Sel." };

        private static VisualElement States(Texture2D backdrop)
        {
            var page = Page(backdrop);
            VisualElement IconRow(string icon, string role, string words)
            {
                var row = Row();
                for (int k = 0; k < 4; k++)
                    row.Add(Labeled(StateNames[k], new TsIconButton(icon) { Named = true, Role = role, Label = words, Cta = k % 2 == 1, Strong = k >= 2 }));
                return row;
            }
            var buttons = Row();
            for (int k = 0; k < 4; k++)
                buttons.Add(new TsButton("Guide") { Minor = true, Icon = TsIcons.Sparkles, Role = "guide", Cta = k % 2 == 1, Strong = k >= 2 });
            page.Add(Section("The board (r13): Normal, CTA, Selected, CTA + Selected", Board()));
            page.Add(Section("States",
                new TsText("Icon button: Normal, CTA, Selected, CTA + Selected", "caption"), IconRow("image", "media", "Media"),
                new TsText("Icon button, the Guide", "caption"), IconRow("sparkles", "guide", "Guide"),
                new TsText("Button, the Guide", "caption"), buttons,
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
                new TsText("Icon button", "caption"), Line(k => new TsIconButton(TsIcons.Save) { Cta = k % 2 == 1, Strong = k >= 2 }),
                new TsText("Bar item: Normal, CTA, Selected; then CTA + Selected", "caption"), BoardBar(1, 2), BoardBar(0, 0),
                new TsText("Button", "caption"), Line(k => new TsButton("Ask") { Cta = k % 2 == 1, Strong = k >= 2 }),
                new TsText("Panel", "caption"), Line(k => k >= 2 ? new TsText("-", "caption") : PanelCell(k == 1)),
            };
        }

        private static VisualElement PanelCell(bool cta)
        {
            var panel = new TsPanel() { Cta = cta };
            panel.Add(new TsText("Panel", "body"));
            return panel;
        }

        private static VisualElement BoardBar(int lit, int chosen)
        {
            var bar = new TsNavBar { name = "cg-board-bar-" + lit + "-" + chosen };
            int count = lit == chosen ? 1 : 3;
            var items = new List<TsNavBar.ItemLook>();
            for (int i = 0; i < count; i++)
                items.Add(new TsNavBar.ItemLook { Words = "About", Icon = TsIcons.About, SelectedIcon = TsIcons.About, Group = "about", Colour = ButtonStateRule.FamilyToken("about") });
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.Show(items));
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.HighlightIndex != lit) bar.Highlight(lit); if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        private static TsAvatarButton Avatar(string size, AvatarState state, bool selected = false, float progress = 0.4f, float level = 0f)
        {
            var b = new TsAvatarButton(size) { State = state, Selected = selected, Progress = progress, Level = level };
            TileStories.Guide.MascotProfile.Dress(b.Face);
            return b;
        }

        private static VisualElement Avatar(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var states = Row(
                Labeled("Normal", Avatar("m", AvatarState.Normal)),
                Labeled("CTA", Avatar("m", AvatarState.Cta)),
                Labeled("Talking", Avatar("m", AvatarState.Talk, level: 1f)),
                Labeled("Paused", Avatar("m", AvatarState.Pause)),
                Labeled("Listening", Avatar("m", AvatarState.Listen)),
                Labeled("Thinking", Avatar("m", AvatarState.Think)),
                Labeled("Selected", Avatar("m", AvatarState.Talk, true)));
            var sizes = Row(Labeled("S 44", Avatar("s", AvatarState.Cta)), Labeled("M 52", Avatar("m", AvatarState.Cta)), Labeled("L 64", Avatar("l", AvatarState.Cta)));
            var head = new TsPanel() { Cta = true };
            head.Head.Lead(Avatar("s", AvatarState.Talk));
            head.Head.SetClose(() => { });
            head.Add(new TsText("The twin-tower church", "heading"));
            head.Add(new TsText("Two minutes of story, then a question.", "body"));
            var normal = new TsPanel();
            normal.Head.Lead(TsTopBar.Slot("back"));
            normal.Head.SetClose(() => { });
            normal.Add(new TsText("A normal panel", "heading"));
            var panels = Picture(backdrop);
            panels.style.height = StyleKeyword.Auto;
            panels.Add(El("cg-col-gap", head, normal));
            var floating = Picture(backdrop);
            floating.Add(El("cg-over", Avatar("m", AvatarState.Cta)));
            var places = Row(Labeled("Panel head L", Avatar("l", AvatarState.Talk, level: 0.5f)), Labeled("Card bar M", Avatar("m", AvatarState.Cta)),
                Labeled("Mini S", Avatar("s", AvatarState.Talk, level: 0.5f)));
            var send = Row(Labeled("Send", new TsIconButton(TsIcons.Send) { Act = TsIconButton.MainAct }), Labeled("Icon", El("cg-icons", new TsIcon(TsIcons.Send))),
                Labeled("Button CTA", new TsButton("Ask the guide") { Minor = true, Icon = TsIcons.Sparkles, Cta = true }), Labeled("Secondary act", new TsButton("Later") { Minor = true, Act = TsButton.SecondaryAct }));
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

        private static VisualElement MainBar(int chosen, int lit)
        {
            var bar = new TsNavBar { name = "cg-main-" + chosen + "-" + lit };
            bar.AddToClassList(TsSurface.OverWorldClass); // the main bar sits over the world, as in the app (no chrome step)
            var items = ComponentGalleryLevel4.MainItems();
            bar.RegisterCallback<AttachToPanelEvent>(_ => bar.Show(items));
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.HighlightIndex != lit) bar.Highlight(lit); if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        internal static VisualElement Materials(Texture2D backdrop)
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

        private static readonly (string words, string icon, string group)[] NavItems =
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Listen", "music", "guides"), ("Play", "question", "play") };

        private static readonly (string words, string icon, string group)[] FamilyPair =
            { ("Media", "image", "media"), ("Animate", "animate", "animate"), ("Games", "star", "play") };

        private static VisualElement NavBar(int chosen, (string words, string icon, string group)[] entries, string name)
        {
            var bar = new TsNavBar { name = name };
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon, group) in entries ?? NavItems)
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, Group = group, Colour = ButtonStateRule.FamilyToken(group) });
            bar.Show(items);
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            return El("cg-navbar", bar);
        }

        private static VisualElement Fields(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var chrome = Picture(backdrop, "cg-shot cg-shot--top");
            var search = new TileStories.Find.SearchOverlayView(chrome); // the app's search box over the camera (Find): its words, the mic and Filters
            search.FiltersButton.Selected = true;
            var content = Field("search", "Search the wall", "Paco", "");
            content.AddTool(TsIcons.Filter, "Filters");
            page.Add(Section("Fields",
                new TsText("Search box over the camera: the mic and Filters in the field (a filter on)", "caption"), chrome,
                new TsText("Search box on a page, filled", "caption"), content,
                new TsText("Text field: empty, focus, filled", "caption"),
                Field("text", "Your name", "", ""),
                Field("text", "Your name", "", "focus"),
                Field("text", "Your name", "Ana", ""),
                new TsText("Error, disabled, loading", "caption"),
                Field("text", "Your name", "A", "error", "Write at least two letters"),
                Field("text", "Your name", "", "disabled"),
                Field("search", "Search the wall", "Paco", "loading")));
            return page;
        }

        public static string AskLong => AppWords.Get("ask_bar_ph");
        public static string AskShort => AppWords.Get("ask_bar_ph_short");
        public const string AskTyped = "Was the King's Tower where the ministry is now? And who lived in it, before the earthquake took it? And is any of it left to see today? Could I walk there from here?";

        public static float[] TakeLevels(int count = 160)
        {
            var levels = new float[count];
            for (int i = 0; i < count; i++) levels[i] = Mathf.Abs(Mathf.Sin(i * 1.7f) * Mathf.Cos(i * 0.31f)) * 0.8f + 0.15f;
            return levels;
        }

        public static TsField AskBar(string value = "")
        {
            var bar = new TsField("search", AskLong) { PlaceholderShort = AskShort, Lines = FieldLinesRule.UpTo, Value = value, name = "ask-bar" };
            bar.AddAskTools(_ => { });
            return bar;
        }

        // the guide's panel on the card as the app shows it (GuidePanelView); a recorder state is posed on the panel's own recorder, never a second one
        public static VisualElement GuidePanel(Texture2D backdrop, TsField bar, System.Action<TsVoiceRecorder> pose = null, string width = "",
            System.Collections.Generic.IReadOnlyList<TileStories.Guide.GuideThread.Line> thread = null)
        {
            var shot = Picture(backdrop, "cg-shot cg-shot--rec cg-shot--rec-auto"); // the whole panel shown, never its head cut by the stage
            var panel = new TileStories.Guide.GuidePanelView(TileStories.Guide.GuidePanelPlace.Card);
            panel.Show(new TileStories.Guide.GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Minutes = 3,
                Context = new TileStories.Guide.AskContext { Screen = TileStories.Guide.AskContextRule.ScreenCard, SectionName = "About", BlockTitle = "Quick facts" },
                Asks = new System.Collections.Generic.List<string> { "What happened in 1755?", "Who lived here?" },
                Thread = thread ?? new System.Collections.Generic.List<TileStories.Guide.GuideThread.Line>(),
                ThreadVersion = thread != null ? 1 : 0, Mood = thread != null ? GuideMood.Speak : GuideMood.Rest,
            });
            panel.AskBar.Value = bar?.Value ?? "";
            pose?.Invoke(panel.Recorder);
            shot.Add(width == "narrow" ? El("cg-line cg-line--fill cg-rec-half", panel, El("cg-rec-spare")) : panel);
            return shot;
        }

        public static System.Action<TsVoiceRecorder> PosedRecorder(RecorderMode mode, float seconds = 7f, float played = 1f) => r =>
        {
            TileStories.Guide.MascotProfile.Dress(r.Avatar.Face);
            r.Pose(mode, seconds, TakeLevels(), played);
        };

        private static VisualElement Recorder(Texture2D backdrop)
        {
            var page = Page(backdrop);
            var search = new TsField("search", "Search the wall") { Value = "tower by the river", name = "search-send" };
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

        private const string ReadWords = "For about 250 years the kings of Portugal lived by the river, in a palace that opened straight onto the Tagus.";

        private static VisualElement Read(Texture2D backdrop)
        {
            var page = Page(backdrop);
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
            var caption = new TileStories.Guide.TourCaption(); // the tour's own caption (TourCaption), low over the view
            caption.Show(ReadWords);
            Posed(caption.Text, 8.6, ReadAlongBandRule.Mode.Comet, 6);
            var captions = Picture(backdrop, "cg-shot cg-shot--tall");
            captions.Add(caption);
            page.Add(Section("Captions on dark glass", captions));
            return page;
        }

        private static VisualElement ReadBlock(Texture2D backdrop, double head, ReadAlongBandRule.Mode mode = ReadAlongBandRule.Mode.Comet, int trail = 6)
        {
            // the app reads along in the item page's text panel: the Media owner's own MediaItemPanel, its group, heading and caption
            var item = new TileStories.Media.MediaItemPanel();
            item.ShowGroup("LISBON \u00b7 C. 1500 TO 1755");
            item.ShowHeading("Two hundred and fifty years by the river");
            item.Caption.Words = ReadWords;
            Posed(item.Caption, head, mode, trail);
            return WithPicture(backdrop, item.Root);
        }

        private static void Posed(TextElement text, double head, ReadAlongBandRule.Mode mode, int trail)
        {
            var read = TsReadAlong.On(text);
            read.Mode = mode;
            read.Trail = trail;
            text.RegisterCallback<GeometryChangedEvent>(_ => read.Pose(System.Math.Min(head, read.WordTexts.Count > 0 ? read.WordTexts.Count : head)));
        }

        private static VisualElement WithPicture(Texture2D backdrop, VisualElement part)
        {
            var shot = Picture(backdrop, "cg-shot cg-read-shot");
            shot.Add(part);
            return shot;
        }

        private static TsField Field(string kind, string placeholder, string value, string state, string error = "")
        {
            var f = new TsField(kind, placeholder) { Value = value, State = state, Error = error };
            f.AddToClassList("cg-field");
            return f;
        }

        private static SubRowView SubRow(bool shown)
        {
            var row = new SubRowView { Shown = shown };
            foreach (var (words, icon) in new[] { ("Gallery", "image"), ("Then & now", "compare"), ("3D", "model3d"), ("360°", "compass") })
                row.AddKind(words, icon);
            row.ChosenKind = 0;
            return row;
        }

        // The entry pages as the app builds them (AppLaunchHost.Make*: its picture, questions, languages, place); the demo adds only where in
        // the run it stands (demo = app, U-KIT-LAYERS W4c)
        private static VisualElement Hello()
        {
            var view = TileStories.AppShell.AppLaunchHost.MakeHello();
            view.SetProgress(0, 4);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }

        private static VisualElement Choose()
        {
            var view = TileStories.AppShell.AppLaunchHost.MakeChoose("@look"); // the page the app shows first (its look questions with the preview)
            view.SetProgress(1, 4);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }

        private static VisualElement Consent(TileStories.Services.ConsentStep step = TileStories.Services.ConsentStep.Adult)
        {
            var view = TileStories.AppShell.AppLaunchHost.MakeConsent(step);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }

        private static VisualElement Camera(bool off)
        {
            var view = TileStories.AppShell.AppLaunchHost.MakeCamera(off, false);
            view.SetProgress(3, 4);
            view.SetLanguages(new[] { "en", "pt" }, "en", null);
            return view;
        }
    }
}
