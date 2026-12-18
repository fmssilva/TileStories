// U-CL V12 (AT-255), dev only: the decided V12d frames (design_review/at1/v12/v12_mock.html?final=1, its final sheets) built from kit
// parts only over the V8 page's wall photo (the mock's .phone ground: 36 % 40 % at 1180 pt; the tall phones 30 % 22 %), each part at
// the mock's place; every look value the theme's. One frame per V12d phone; the alerts frame shows the look's own alert (the mock's).
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryHarness;

namespace TileStories.DevTools
{
    public static class ComponentGalleryV12Page
    {
        public const float Width = 390f, WallHeight = 1180f;
        private const string Dot = " · ";

        public static readonly Dictionary<Page, float> Heights = new()
        {
            { Page.DemoV12Item, 844f }, { Page.DemoV12Alerts, 720f }, { Page.DemoV12Controls, 720f }, { Page.DemoV12Cards, 730f },
            { Page.DemoV12Downloads, 390f }, { Page.DemoV12CardBar, 130f }, { Page.DemoV12HomeBar, 720f }, { Page.DemoV12SubRow, 200f },
            { Page.DemoV12Media1, 844f }, { Page.DemoV12Media2, 844f }, { Page.DemoV12OnTap, 720f }, { Page.DemoV12Parts, 620f },
        };

        public static bool Shows(Page page) => Heights.ContainsKey(page);

        public static VisualElement Build(Page page, Texture2D fallback, int look)
        {
            var wall = ComponentGalleryV8Page.Wall() ?? fallback;
            return page switch
            {
                Page.DemoV12Item => Item(wall),
                Page.DemoV12Alerts => Alerts(wall, look),
                Page.DemoV12Controls => Controls(wall),
                Page.DemoV12Cards => Cards(look),
                Page.DemoV12Downloads => Downloads(),
                Page.DemoV12CardBar => CardBarFrame(wall),
                Page.DemoV12HomeBar => HomeBarFrame(wall),
                Page.DemoV12SubRow => SubRowFrame(wall),
                Page.DemoV12Media1 => Media(wall, false),
                Page.DemoV12Media2 => Media(wall, true),
                Page.DemoV12OnTap => OnTap(wall),
                _ => Parts(wall),
            };
        }

        // ---------------------------------------------------------------- 1 · the item page (C1)
        private static VisualElement Item(Texture2D wall)
        {
            var phone = Phone("v12-item", 844f, wall, 0.30f, 0.22f);
            phone.Add(At(Head("The royal procession", "Video" + Dot + "0:55", true), 10f, 10f, 370f, float.NaN));
            var panel = new TsPanel("glass") { name = "v12-item-panel" };
            Place(panel, 10f, 80f, 370f, 420f);
            // - the picture at the panel's head, its played line on its foot (TsMediaFrame Bleed, Progress: AT-255)
            var picture = new TsMediaFrame(Picture("paco_before_1755") ?? wall) { name = "v12-item-picture", Bleed = true, Progress = 0.22f };
            Place(picture, 0f, 0f, 370f, 220f);
            picture.Frame.style.height = 220f;
            panel.Add(picture);
            var commands = new TsCommandRows { name = "v12-commands", Form = TsCommandRows.Floors };
            commands.Item.Add(TsTransport.Key("back10", null, "m", "v12-back10"));
            commands.Item.Add(TsTransport.Key("play", null, "m", "v12-play"));
            commands.Item.Add(TsTransport.Key("fwd10", null, "m", "v12-fwd10"));
            commands.Item.Add(new TsText("0:12 / 0:55", "chip") { name = "v12-time", Weight = "bold" });
            commands.Item.Add(new TsIconButton("cc", "glass", "m") { name = "v12-captions" });
            foreach (var (glyph, cta) in new[] { ("film", false), ("wand", false), ("map", true), ("expand", false) })
                commands.AddSlot(new TsIconButton(glyph, "glass", "m") { Cta = cta, name = "v12-slot-" + glyph });
            Place(commands, 0f, 240f, 370f, float.NaN);
            panel.Add(commands);
            phone.Add(panel);
            var text = new TsTextPanel("1662" + Dot + "A print", "The royal procession crosses the square",
                "The painter stood where the square opens today: the procession crosses it on its way to the chapel.") { name = "v12-item-text" };
            Place(text, 10f, 512f, 370f, 200f);
            phone.Add(text);
            var thumbs = new List<TsItemBar.Thumb>();
            // - the mock's twelve items (the bar shows the ones that fit and counts them all)
            for (int n = 0; n < 12; n++)
            {
                string p = new[] { "paco_before_1755", "paco_gallery_1", "paco_gallery_2", "lebas_1757_patriarchal_square" }[n % 4];
                thumbs.Add(new TsItemBar.Thumb(Picture(p) ?? wall, ""));
            }
            var bar = new TsItemBar { name = "v12-itembar" };
            bar.Show(thumbs, 0);
            // - the demo's data as the mock's: Azu's face on the Guide disc
            var azu = Picture("mascot/thumbs/azu");
            if (azu != null) bar.Guide.Face.style.backgroundImage = azu;
            Place(bar, 10f, 756f, 370f, float.NaN);
            phone.Add(bar);
            return phone;
        }

        // ---------------------------------------------------------------- 2 · the alerts (C2): each look its own (the mock's four)
        private static readonly (string title, string line, string status, string icon, string[] actions)[] AlertsByLook =
        {
            ("You're offline", "The wall still works. New pictures wait for a network.", "warn", "offline", new[] { "OK", "close" }),
            ("Take the visit with you?", "50 MB" + Dot + "every picture and sound, without a network.", "info", "download", new[] { "Not now", "Download" }),
            ("Lost the wall", "Step back and point at the tiles again", "warn", "ar", new[] { "Use the wall photo", "Try again" }),
            ("Back online", "and what waited was sent", "ok", "check", new[] { "close" }),
        };

        private static VisualElement Alerts(Texture2D wall, int look)
        {
            // - the mock's «Lost the wall» look shows the AR disc's lost status (G-A D34)
            var phone = World("v12-alerts", 720f, wall, look == 2 ? "gone" : "ok");
            var (title, line, status, icon, actions) = AlertsByLook[Mathf.Clamp(look, 0, 3)];
            // - the mock's four: the actions beside the words when one link, under them when a button (link left, buttons right); every
            //   one with the close mark (AT-255)
            var notice = new TsNotice(title, "system", status) { name = "v12-alert", Sub = line, Icon = icon, Closed = () => { } };
            foreach (string a in actions)
                if (a != "close") notice.AddAction(a, () => { }, a == "Download" ? "main" : a == "Try again" ? "positive" : a == "Use the wall photo" ? "outline" : "text");
            notice.Below = System.Array.Exists(actions, a => a == "Download" || a == "Try again");
            Place(notice, 14f, 74f, 362f, float.NaN);
            phone.Add(notice);
            return phone;
        }

        // ---------------------------------------------------------------- 3 · the controls (C3)
        private static VisualElement Controls(Texture2D wall)
        {
            var phone = Phone("v12-controls", 720f, wall, 0.36f, 0.40f);
            phone.Add(At(Head("Settings", "", false), 10f, 10f, 370f, float.NaN));
            var panel = new TsPanel("glass") { name = "v12-settings" };
            Place(panel, 10f, 80f, 370f, 430f);
            panel.Add(new TsText("Look", "eyebrow"));
            panel.Add(new TsSegmented(new[] { "Premium", "Playful" }, 0, "auto") { name = "v12-seg-look" });
            panel.Add(new TsListRow("Reduce motion", "Calm fades instead of moves", "motion") { Trailing = new TsSwitch(true) { name = "v12-switch-on" }, name = "v12-row-motion" });
            panel.Add(new TsListRow("Sound", "", "sound") { Trailing = new TsSwitch(false) { name = "v12-switch-off" }, name = "v12-row-sound" });
            var sub = new TsPanel("raised") { Nested = true, name = "v12-settings-sub" };
            sub.Add(new TsSlider("Text size", 0.46f) { name = "v12-slider" });
            sub.Add(new TsListRow("Language", "English", "chat") { Trailing = new TsChevron(TsChevron.Right, TsChevron.Secondary), name = "v12-row-language" });
            panel.Add(sub);
            var line = new VisualElement { name = "v12-settings-actions" };
            line.style.flexDirection = FlexDirection.Row;
            line.Add(new TsButton("Save", "main", "s") { name = "v12-save" });
            line.Add(new TsButton("Map", "glass", "s") { Icon = "pin", name = "v12-map" });
            panel.Add(line);
            phone.Add(panel);
            var ar = new TsPanel("glass") { name = "v12-ar" };
            Place(ar, 10f, 528f, 370f, 84f);
            // - the AR status: the kit's status row (the AR disc with its found badge, the eyebrow, the title, the close disc; G-A D42)
            var arRow = new TsStatusRow("ar", "ok", "AR status", "The wall is found", () => { }) { name = "v12-ar-row" };
            arRow.style.flexGrow = 1f;
            ar.Add(arRow);
            phone.Add(ar);
            var time = new TsButton("Through time", "glass", "s") { Icon = "clock", name = "v12-through-time" };
            Place(time, 14f, 636f, float.NaN, float.NaN);
            phone.Add(time);
            return phone;
        }

        // ---------------------------------------------------------------- 4 · choice cards + Downloads (C4)
        private static VisualElement Cards(int look)
        {
            var phone = Paper("v12-cards", 730f);
            // - the mock's steps pill: four round dots and the count on a glass pill (TsDots Round, Pill, CountText; AT-255)
            var progress = new TsDots(4, 0, "round") { name = "v12-cards-steps", Pill = true, CountText = "1 of 4" };
            Place(progress, 16f, 22f, float.NaN, float.NaN);
            phone.Add(progress);
            var lang = new TsSegmented(new[] { "EN", "PT" }, 0, "auto") { name = "v12-seg-language" };
            Place(lang, 278f, 16f, 96f, float.NaN);
            phone.Add(lang);
            phone.Add(At(new TsText("Welcome to the Grande Panorama", "eyebrow"), 20f, 74f, float.NaN, float.NaN));
            phone.Add(At(new TsText("Make it yours", "display") { name = "v12-cards-title" }, 20f, 94f, float.NaN, float.NaN));
            phone.Add(At(new TsText("Pick a look", "eyebrow"), 20f, 150f, float.NaN, float.NaN));
            var looks = new TsChoice("grid") { name = "v12-choice-look" };
            looks.AddOption("Premium", "Calm and elegant", "star");
            looks.AddOption("Playful", "Hand-drawn and fun", "wand");
            looks.Select(0);
            Place(looks, 16f, 172f, 358f, float.NaN);
            phone.Add(looks);
            phone.Add(At(new TsText("Light or dark", "eyebrow"), 20f, 318f, float.NaN, float.NaN));
            phone.Add(At(new TsSegmented(new[] { "Light", "Dark" }, look % 2, "auto") { name = "v12-seg-mode" }, 16f, 340f, 358f, float.NaN));
            phone.Add(At(new TsText("Text size", "eyebrow"), 20f, 398f, float.NaN, float.NaN));
            phone.Add(At(new TsSegmented(new[] { "S", "M", "L", "XL" }, 1, "auto") { name = "v12-seg-size" }, 16f, 420f, 358f, float.NaN));
            phone.Add(At(new TsText("Shall I guide you?", "eyebrow"), 20f, 480f, float.NaN, float.NaN));
            var guide = new TsChoice("list") { name = "v12-choice-guide" };
            guide.AddOption("Guide me", "A tour of the wall, about 1 min", "spark");
            guide.AddOption("On my own", "The wall is yours. Tap ✦ for help anytime.", "pin");
            guide.Select(0);
            Place(guide, 16f, 502f, 358f, float.NaN);
            phone.Add(guide);
            var go = new TsButton("Let's go", "main") { name = "v12-go" };
            Place(go, 16f, 672f, 358f, 44f);
            phone.Add(go);
            return phone;
        }

        private static VisualElement Downloads()
        {
            var phone = Paper("v12-downloads", 390f);
            phone.Add(At(new TsText("Settings › Your visit", "eyebrow"), 20f, 22f, float.NaN, float.NaN));
            for (int i = 0; i < 2; i++)
            {
                var plate = new TsPanel("glass") { name = "v12-downloads-" + i };
                Place(plate, 14f, 48f + 172f * i, 362f, 158f);
                // - the mock's head: the download glyph and the head's title step (the Top bar's, AT-255)
                var head = new VisualElement { name = "v12-downloads-head-" + i };
                head.style.flexDirection = FlexDirection.Row;
                head.style.alignItems = Align.Center;
                var glyph = new TsIcon("download") { name = "v12-downloads-glyph-" + i };
                glyph.style.marginRight = 8f;
                head.Add(glyph);
                var title = new TsText("Downloads", "heading") { name = "v12-downloads-title-" + i, Weight = "role" };
                title.AddToClassList("ts-el--display");
                head.Add(title);
                plate.Add(head);
                var row = new TsListRow("The visit" + Dot + "50 MB", i == 0 ? "Not on your phone yet" : "Downloading… 40 %") { name = "v12-downloads-row-" + i };
                if (i == 0) row.Trailing = new TsButton("Download", "glass", "s") { name = "v12-download" };
                plate.Add(row);
                if (i == 1) plate.Add(new TsProgress("bar", 0.4f) { name = "v12-downloads-progress" });
                plate.Add(new TsText("Every picture, 3D and sound, so the visit works without a network.", "small"));
                phone.Add(plate);
            }
            return phone;
        }

        // ---------------------------------------------------------------- 5 · the bars (C5)
        private static VisualElement CardBarFrame(Texture2D wall)
        {
            var phone = Phone("v12-cardbar-frame", 130f, wall, 0.36f, 0.40f);
            var bar = CardBar("v12-cardbar", 1);
            // - the floating bar across the frame, its own side inset (--ts-navbar-inset) the mock's 10 pt
            Place(bar, 0f, 20f - BarHeadroom + 28f, float.NaN, float.NaN);
            bar.style.right = 0f;
            phone.Add(bar);
            return phone;
        }

        private static VisualElement HomeBarFrame(Texture2D wall) => World("v12-homebar-frame", 720f, wall);

        // ---------------------------------------------------------------- 6 · the sub row D (C6)
        private static VisualElement SubRowFrame(Texture2D wall)
        {
            var phone = Phone("v12-subrow-frame", 200f, wall, 0.36f, 0.40f);
            var sub = new SubRowView { Shown = true, name = "v12-subrow" };
            foreach (var (words, icon) in new[] { ("Gallery", "image"), ("Then & now", "compare"), ("3D", "model3d"), ("360°", "compass") })
                sub.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            sub.ChosenKind = 0;
            foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 1;
            Place(sub, 10f, 12f, 370f, float.NaN);
            phone.Add(sub);
            return phone;
        }

        // ---------------------------------------------------------------- 7 · the Media filter panel, two levels (C7)
        private static VisualElement Media(Texture2D wall, bool open)
        {
            var phone = Phone(open ? "v12-media2" : "v12-media1", 844f, wall, 0.30f, 0.22f);
            phone.Add(At(Head("The Ribeira Palace", "", true, true), 10f, 10f, 370f, float.NaN));
            var page = new TsPanel("glass") { name = "v12-media-page" };
            Place(page, 6f, 80f, 378f, 794f);
            page.Add(new TsText("— Media", "eyebrow"));
            var filter = new TsPanel("stack-1") { name = "v12-media-filter" };
            var head = new VisualElement { name = "v12-media-filter-head" };
            head.style.flexDirection = FlexDirection.Row;
            head.style.justifyContent = Justify.SpaceBetween;
            // - the mock's view switch: two 88.5 pt keys in their 3 pt well (186 pt)
            var view = new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { name = "v12-seg-view" };
            view.style.width = 186f;
            head.Add(view);
            head.Add(new TsButton("All" + Dot + "12", "glass", "s") { name = "v12-media-all" });
            filter.Add(head);
            var sub = new SubRowView { Shown = true, Head = true, name = "v12-media-subrow" };
            foreach (var (words, icon) in new[] { ("All", "grid"), ("3D", "model3d"), ("360°", "compass"), ("Animations", "animate"), ("Then & now", "compare") })
                sub.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            sub.ChosenKind = 0;
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE", "MODERN" }) sub.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1700", "1755", "1800", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 2;
            if (open)
            {
                sub.MomentDot = 2;
                var inner = sub.AddInner("1 NOVEMBER 1755" + Dot + "4");
                foreach (string t in new[] { "9:40", "10:00", "11:00", "2 Nov" }) sub.AddInnerDot(inner, t, t == "10:00");
            }
            filter.Add(sub);
            var foot = new VisualElement { name = "v12-media-foot" };
            foot.style.flexDirection = FlexDirection.Row;
            foot.style.alignItems = Align.Center;
            foot.Add(new TsButton("Story order", "glass", "s") { Icon = "sort", name = "v12-media-order" });
            var shown = new TsText("12 shown", "body") { name = "v12-media-shown" };
            shown.style.marginLeft = StyleKeyword.Auto;
            foot.Add(shown);
            foot.Add(new TsChevron(TsChevron.Up, TsChevron.Secondary) { name = "v12-media-up" });
            filter.Add(foot);
            page.Add(filter);
            var picture = new TsMediaFrame(Picture("paco_before_1755") ?? wall) { name = "v12-media-picture" };
            picture.style.height = 200f;
            page.Add(picture);
            phone.Add(page);
            var bar = CardBar("v12-media-cardbar", 3);
            Place(bar, 0f, 772f - BarHeadroom, float.NaN, float.NaN);
            bar.style.right = 0f;
            phone.Add(bar);
            return phone;
        }

        // ---------------------------------------------------------------- 8 · On tap, Playful (C8)
        private static VisualElement OnTap(Texture2D wall)
        {
            // the world frame, the tapped place's balloon and its four kinds' balloons on tapes, tied at its knot (the mock's ontap_0)
            var phone = World("v12-ontap", 720f, wall);
            var main = new FullBalloonView(new TsIconButton("crown", "glass", "l") { Role = "story", name = "v12-balloon" }) { Tape = "Ribeira Palace", name = "v12-balloon-view" };
            phone.Add(main);
            main.Tie(new Vector2(158f, 290f), new Vector2(158f, 545f));
            var knot = new Vector2(160f, 435f);
            float y = 238f;
            foreach (var (words, icon, role) in new[] { ("Guide", "spark", "guide"), ("About", "info", "story"), ("Media", "image", "media"), ("Save", "heart", "save") })
            {
                var small = new FullBalloonView(new TsIconButton(icon, "glass", "m") { Role = role, name = "v12-kind-" + words.ToLowerInvariant() }) { Tape = words, TapeBeside = true, name = "v12-kind-view-" + words.ToLowerInvariant() };
                phone.Add(small);
                small.Tie(new Vector2(292f, y), knot);
                y += 54f;
            }
            return phone;
        }

        // ---------------------------------------------------------------- 9 · the 7 parts (C9)
        private static VisualElement Parts(Texture2D wall)
        {
            var phone = Phone("v12-parts", 620f, wall, 0.36f, 0.40f);
            var balloon = new FullBalloonView(new TsIconButton("crown", "glass", "l") { Role = "story", name = "v12-part-balloon" }) { Tape = "About", name = "v12-part-balloon-view" };
            phone.Add(balloon);
            balloon.Tie(new Vector2(80f, 70f), new Vector2(90f, 220f));
            return phone;
        }

        // ---------------------------------------------------------------- shared frame parts
        // The world frame: the search row (search bar, gear, AR with its status), Azu, Through time + 2x, the Home bar
        private static VisualElement World(string name, float height, Texture2D wall, string arStatus = "ok")
        {
            var phone = Phone(name, height, wall, 0.36f, 0.40f);
            var row = new VisualElement { name = name + "-search-row" };
            row.AddToClassList(TsSurface.OverWorldClass);
            Place(row, 14f, 14f, 362f, 48f);
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            phone.Add(row);
            var search = new TileStories.Find.SearchOverlayView(row);
            search.Field.style.flexGrow = 1f;
            foreach (string icon in new[] { "gear", "ar" })
            {
                var top = new TsIconButton(icon, "glass", "m") { name = name + "-" + icon, Status = icon == "ar" ? arStatus : "" };
                top.style.marginLeft = 8f;
                row.Add(top);
            }
            var tools = new VisualElement { name = name + "-tools" };
            tools.AddToClassList(TsSurface.OverWorldClass);
            Place(tools, 14f, 592f, 362f, 40f);
            tools.style.flexDirection = FlexDirection.Row;
            tools.style.justifyContent = Justify.SpaceBetween;
            tools.Add(new TsButton("Through time", "glass", "s") { Icon = "clock", name = name + "-through-time" });
            tools.Add(new TsButton("2×", "glass", "s") { Icon = "expand", name = name + "-zoom" });
            phone.Add(tools);
            var bar = MainBar(name + "-mainbar");
            // - the mock's Home bar 40..350 (its host 30..360 less the bar's own 10 pt inset)
            Place(bar, 30f, 648f - BarHeadroom, 330f, float.NaN);
            phone.Add(bar);
            return phone;
        }

        // The item and page head: ✕, the title (and its line), the map disc and the back chevron, on one pill bar
        private static VisualElement Head(string title, string sub, bool map, bool down = false)
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }, map ? () => { } : null, down ? () => { } : null) { name = "v12-head" };
            bar.SetTitle(title);
            // - the mock's item head ends on the back chevron, the Media page head on the collapse chevron (G-A D23)
            bar.SetEnd(!down, down);
            bar.SetDiscs("m");
            if (sub != "") bar.Subtitle = sub;
            // - the head stands on its glass band, as the mock's pill bar (TsTopBar.Surface wraps the bar in its TsPanelBar)
            var box = new VisualElement { name = "v12-head-host" };
            box.Add(bar);
            bar.Surface = TsPanelBar.Floating;
            return box;
        }

        private static readonly (string words, string icon, string family)[] Groups =
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        // The card's bar: Guide (Azu) first, then the sections in their family inks; `chosen` raised in its group colour
        private static VisualElement CardBar(string name, int chosen)
        {
            // - the Guide item the guide's face (the demo's data: Azu's picture, Q-V12-5) on the kit's face disc (G-A D56)
            var items = new List<TsNavBar.ItemLook> { new() { Words = "Guide", Icon = "spark", SelectedIcon = "spark", IconToken = "--ts-guide-star", ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent"), Face = Picture("mascot/thumbs/azu") } };
            foreach (var (words, icon, family) in Groups)
            {
                string token = "--ts-family-" + family;
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = token, ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
            }
            var bar = new TsNavBar { name = name };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(new TsNavBar.Look { Fill = TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items);
                bar.Choose(chosen);
            });
            return bar;
        }

        // The Home bar over the world: Explore, ✦ Guide (lit), You
        private static VisualElement MainBar(string name)
        {
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon) in new[] { ("Explore", "list"), ("Guide", "spark"), ("You", "user") })
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, "--ts-accent"),
                    ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") });
            var bar = new TsNavBar { name = name };
            var host = new VisualElement { name = name + "-host" };
            host.AddToClassList(TsSurface.OverWorldClass);
            host.Add(bar);
            bar.style.flexGrow = 1f;
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(TsNavBar.WorldLook(), items);
                bar.Highlight(1);
            });
            return host;
        }

        // A floating bar's box: its raised disc's room above the body (28 pt)
        private const float BarHeadroom = 28f;

        private static readonly Dictionary<string, Texture2D> Pictures = new();

        // A picture the mock shows (the Lab's assets), loaded once; null when the Lab is not beside the project
        public static Texture2D Picture(string name)
        {
            if (Pictures.TryGetValue(name, out var t) && t != null) return t;
            string file = Path.Combine(Application.dataPath, "..", "..", "proj_guides", "_4.2_TileStories_Lab", "lab_src", "assets", name + ".jpg");
            if (!File.Exists(file)) file = Path.ChangeExtension(file, ".png");
            if (!File.Exists(file)) return null;
            t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "v12-" + name };
            t.LoadImage(File.ReadAllBytes(file));
            Pictures[name] = t;
            return t;
        }

        private static VisualElement Phone(string name, float height, Texture2D wall, float px, float py)
        {
            var phone = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            Place(phone, 0f, 0f, Width, height);
            phone.style.overflow = Overflow.Hidden;
            float width = wall != null ? WallHeight * wall.width / wall.height : Width;
            var photo = new VisualElement { name = name + "-wall", pickingMode = PickingMode.Ignore };
            Place(photo, (Width - width) * px, (height - WallHeight) * py, width, WallHeight);
            if (wall != null) photo.style.backgroundImage = wall;
            phone.Add(photo);
            return phone;
        }

        // The mock's paper phone: the page ground (--ts-bg), no wall
        private static VisualElement Paper(string name, float height)
        {
            var phone = new TsScreen("page") { name = name, pickingMode = PickingMode.Ignore };
            Place(phone, 0f, 0f, Width, height);
            phone.style.overflow = Overflow.Hidden;
            return phone;
        }

        private static VisualElement At(VisualElement e, float x, float y, float w, float h)
        {
            Place(e, x, y, w, h);
            return e;
        }

        private static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            if (!float.IsNaN(w)) e.style.width = w;
            if (!float.IsNaN(h)) e.style.height = h;
        }
    }
}
