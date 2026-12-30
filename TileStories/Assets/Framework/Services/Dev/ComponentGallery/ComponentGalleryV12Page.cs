// U-CL V12 (AT-255), dev only: the decided V12d frames from kit parts.
// The decided V12d frames (design_review/at1/v12/v12_mock.html?final=1, its final sheets) built from kit parts only over the V8 mock's wall photo
// (the mock's .phone ground: 36 % 40 % at 1180 pt; the tall phones 30 % 22 %), each part at the mock's place, built as a client builds it:
// content only, every look value the kit's default (On tap: the theme's style recipe, as OnTapHost reads it).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryHarness;

namespace TileStories.DevTools
{
    public static class ComponentGalleryV12Page
    {
        public const float Width = 390f, WallHeight = 1180f, FrameHeight = 790f;
        private const string Dot = " · ";

        public static readonly Dictionary<Page, float> Heights = new()
        {
            { Page.DemoV12Item, 844f }, { Page.DemoV12Alerts, 720f }, { Page.DemoV12Controls, FrameHeight }, { Page.DemoV12Cards, 1120f },
            { Page.DemoV12CardBar, 130f }, { Page.DemoV12HomeBar, 720f }, { Page.DemoV12SubRow, 200f },
            { Page.DemoV12Media1, 844f }, { Page.DemoV12Media2, 844f }, { Page.DemoV12OnTap, FrameHeight }, { Page.DemoV12Parts, 620f }, { Page.DemoSub1, 844f }, { Page.DemoSub1b, 844f }, { Page.DemoSurface, 300f },
        };

        public static bool Shows(Page page) => Heights.ContainsKey(page);

        private static Texture2D _wall;

        public static Texture2D Wall()
        {
            if (_wall != null) return _wall;
            string file = Path.Combine(Application.dataPath, "..", "..", "proj_guides", "design_examples", "glass_panels", "v8_mock", "wall.jpg");
            if (!File.Exists(file)) return null;
            _wall = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = "v8-wall" };
            _wall.LoadImage(File.ReadAllBytes(file));
            return _wall;
        }

        public static VisualElement Build(Page page, Texture2D fallback, int look)
        {
            var wall = Wall() ?? fallback;
            return page switch
            {
                Page.DemoV12Item => Item(wall),
                Page.DemoV12Alerts => Alerts(wall, look),
                Page.DemoV12Controls => Controls(wall),
                Page.DemoV12Cards => Cards(look),
                Page.DemoV12CardBar => CardBarFrame(wall),
                Page.DemoV12HomeBar => HomeBarFrame(wall),
                Page.DemoV12SubRow => SubRowFrame(wall),
                Page.DemoV12Media1 => Media(wall, false),
                Page.DemoV12Media2 => Media(wall, true),
                Page.DemoV12OnTap => OnTap(wall, look),
                Page.DemoSub1 => SubDomain1(),
                Page.DemoSub1b => SubDomain1b(),
                Page.DemoSurface => Surface(wall),
                _ => Parts(wall),
            };
        }

        private static VisualElement Item(Texture2D wall)
        {
            var phone = Phone("v12-item", 844f, wall, 0.30f, 0.22f);
            phone.Add(At(Head("The royal procession", "Video" + Dot + "0:55", true), 10f, 10f, 370f, float.NaN));
            var panel = new TsPanel() { name = "v12-item-panel" };
            Place(panel, 10f, 80f, 370f, 420f);
            var picture = new TsMediaFrame(Picture("paco_before_1755") ?? wall) { name = "v12-item-picture", Bleed = true, Progress = 0.22f };
            Place(picture, 0f, 0f, 370f, 220f);
            picture.Frame.style.height = 220f;
            panel.Add(picture);
            var commands = new TsCommandRows { name = "v12-commands" };
            commands.Item.Add(TsTransport.Key(TsIcons.Back10, null, name: "v12-back10"));
            commands.Item.Add(TsTransport.Key(TsIcons.Play, null, name: "v12-play"));
            commands.Item.Add(TsTransport.Key(TsIcons.Fwd10, null, name: "v12-fwd10"));
            commands.Item.Add(new TsText("0:12 / 0:55", "chip") { name = "v12-time", Weight = "bold" });
            commands.Item.Add(new TsIconButton(TsIcons.Cc) { name = "v12-captions" });
            foreach (var (icon, cta, key) in new[] { (TsIcons.Film, false, "film"), (TsIcons.Magic, false, "wand"), (TsIcons.Map, true, "map"), (TsIcons.FullScreen, false, "expand") })
                commands.AddSlot(new TsIconButton(icon) { Cta = cta, name = "v12-slot-" + key });
            Place(commands, 0f, 240f, 370f, float.NaN);
            panel.Add(commands);
            phone.Add(panel);
            var text = new TsTextPanel("1662" + Dot + "A print", "The royal procession crosses the square",
                "The painter stood where the square opens today: the procession crosses it on its way to the chapel.") { name = "v12-item-text" };
            Place(text, 10f, 512f, 370f, 200f);
            phone.Add(text);
            var thumbs = new List<TsItemBar.Thumb>();
            for (int n = 0; n < 12; n++)
            {
                string p = new[] { "paco_before_1755", "paco_gallery_1", "paco_gallery_2", "lebas_1757_patriarchal_square" }[n % 4];
                thumbs.Add(new TsItemBar.Thumb(Picture(p) ?? wall, ""));
            }
            var bar = new TsItemBar { name = "v12-itembar" };
            bar.Show(thumbs, 0);
            Place(bar, 10f, 756f, 370f, float.NaN);
            phone.Add(bar);
            return phone;
        }

        private static readonly (string title, string line, string status, string icon, string[] actions)[] AlertsByLook =
        {
            ("You're offline", "The wall still works. New pictures wait for a network.", "warn", TsIcons.Offline, new[] { "OK", "close" }),
            ("Take the visit with you?", "50 MB" + Dot + "every picture and sound, without a network.", "info", TsIcons.Download, new[] { "Not now", "Download" }),
            ("Lost the wall", "Step back and point at the tiles again", "warn", TsIcons.Ar, new[] { "Use the wall photo", "Try again" }),
            ("Back online", "and what waited was sent", "ok", TsIcons.Check, new[] { "close" }),
        };

        private static VisualElement Alerts(Texture2D wall, int look)
        {
            var phone = World("v12-alerts", 720f, wall, look == 2 ? "gone" : "ok");
            var (title, line, status, icon, actions) = AlertsByLook[Mathf.Clamp(look, 0, 3)];
            var notice = new TsNotice(title, "system", status) { name = "v12-alert", Sub = line, Icon = icon, Closed = () => { } };
            foreach (string a in actions)
                if (a != "close") notice.AddAction(a, () => { }, a == "Download" ? "main" : a == "Try again" ? "positive" : a == "Use the wall photo" ? "outline" : "text");
            notice.Below = System.Array.Exists(actions, a => a == "Download" || a == "Try again");
            Place(notice, 14f, 74f, 362f, float.NaN);
            phone.Add(notice);
            if (look == 2)
            {
                var asked = new TsNotice("Point your phone at the wall to see everything again.", "system", "info") { name = "v12-alert-eyebrow", Eyebrow = "Wall lost", Icon = TsIcons.ArSearching };
                asked.AddAction("Continue as you are", () => { });
                asked.AddAction("Continue on screen", () => { });
                asked.Column = true;
                Place(asked, 14f, 300f, 362f, float.NaN);
                phone.Add(asked);
            }
            return phone;
        }

        private static VisualElement Controls(Texture2D wall)
        {
            var phone = Phone("v12-controls", FrameHeight, wall, 0.36f, 0.40f);
            phone.Add(At(Head("Settings", "", false), 10f, 10f, 370f, float.NaN));
            var panel = new TsPanel() { name = "v12-settings" };
            Place(panel, 10f, 80f, 370f, 430f);
            panel.Add(new TsText("Look", "eyebrow"));
            panel.Add(new TsSegmented(new[] { "Premium", "Playful" }, 0) { name = "v12-seg-look" });
            panel.Add(new TsListRow("Reduce motion", "Calm fades instead of moves", TsIcons.Motion) { Trailing = new TsSwitch(true) { name = "v12-switch-on" }, name = "v12-row-motion" });
            panel.Add(new TsListRow("Sound", "", TsIcons.Sound) { Trailing = new TsSwitch(false) { name = "v12-switch-off" }, name = "v12-row-sound" });
            var sub = new TsPanel("nested") { name = "v12-settings-sub" };
            sub.Add(new TsSlider("Text size", 0.46f) { name = "v12-slider" });
            sub.Add(new TsListRow("Language", "English", TsIcons.Chat) { Trailing = TsChevron.Glyph(TsChevron.Right), name = "v12-row-language" });
            panel.Add(sub);
            var line = new VisualElement { name = "v12-settings-actions" };
            line.style.flexDirection = FlexDirection.Row;
            line.Add(new TsButton("Save") { name = "v12-save" });
            line.Add(new TsButton("Map") { Act = TsButton.SecondaryAct, Icon = TsIcons.Visit, name = "v12-map" });
            panel.Add(line);
            phone.Add(panel);
            var ar = new TsPanel() { name = "v12-ar" };
            Place(ar, 10f, 528f, 370f, 84f);
            var arRow = new TsStatusRow(TsIcons.Ar, "ok", "AR status", "The wall is found", () => { }) { name = "v12-ar-row" };
            arRow.style.flexGrow = 1f;
            ar.Add(arRow);
            phone.Add(ar);
            var time = new TsButton("Through time") { Act = TsButton.SecondaryAct, Icon = TsIcons.Time, name = "v12-through-time" };
            Place(time, 14f, 636f, float.NaN, float.NaN);
            phone.Add(time);
            return phone;
        }

        private static VisualElement Cards(int look)
        {
            var phone = Paper("v12-cards", 1120f);
            var progress = new TsDots(4, 0, "round") { name = "v12-cards-steps", Pill = true, CountText = "1 of 4" };
            Place(progress, 16f, 22f, float.NaN, float.NaN);
            phone.Add(progress);
            var lang = new TsSegmented(new[] { "EN", "PT" }, 0) { name = "v12-seg-language" };
            Place(lang, 278f, 16f, 96f, float.NaN);
            phone.Add(lang);
            phone.Add(At(new TsText("Welcome to the Grande Panorama", "eyebrow"), 20f, 74f, float.NaN, float.NaN));
            phone.Add(At(new TsText("Make it yours", "display") { name = "v12-cards-title" }, 20f, 94f, float.NaN, float.NaN));
            phone.Add(At(new TsText("Pick a look", "eyebrow"), 20f, 150f, float.NaN, float.NaN));
            var looks = new TsChoice("grid") { name = "v12-choice-look" };
            looks.AddOption("Premium", "Calm and elegant", TsIcons.Rating);
            looks.AddOption("Playful", "Hand-drawn and fun", TsIcons.Magic);
            looks.Select(0);
            Place(looks, 16f, 172f, 358f, float.NaN);
            phone.Add(looks);
            phone.Add(At(new TsText("Light or dark", "eyebrow"), 20f, 318f, float.NaN, float.NaN));
            phone.Add(At(new TsSegmented(new[] { "Light", "Dark" }, look % 2) { name = "v12-seg-mode" }, 16f, 340f, 358f, float.NaN));
            phone.Add(At(new TsText("Text size", "eyebrow"), 20f, 398f, float.NaN, float.NaN));
            phone.Add(At(new TsSegmented(new[] { "S", "M", "L", "XL" }, 1) { name = "v12-seg-size" }, 16f, 420f, 358f, float.NaN));
            phone.Add(At(new TsText("Shall I guide you?", "eyebrow"), 20f, 480f, float.NaN, float.NaN));
            var guide = new TsChoice("list") { name = "v12-choice-guide" };
            guide.AddOption("Guide me", "A tour of the wall, about 1 min", TsIcons.Spark, true);
            guide.AddOption("On my own", "The wall is yours. Tap ✦ for help anytime.", TsIcons.Visit);
            guide.Select(0);
            Place(guide, 16f, 502f, 358f, float.NaN);
            phone.Add(guide);
            var go = new TsButton("Let's go", "main") { name = "v12-go" };
            Place(go, 16f, 672f, 358f, 44f);
            phone.Add(go);
            Downloads(phone, 730f);
            return phone;
        }

        private static void Downloads(VisualElement phone, float top)
        {
            phone.Add(At(new TsText("Settings › Your visit", "eyebrow"), 20f, top + 22f, float.NaN, float.NaN));
            for (int i = 0; i < 2; i++)
            {
                var plate = new TsTransfer("Downloads") { name = "v12-downloads-" + i, Note = "Every picture, 3D and sound, so the visit works without a network." };
                if (i == 0) plate.Show(TsTransfer.None, "The visit" + Dot + "50 MB", "Not on your phone yet", 0f, "Download");
                else plate.Show(TsTransfer.Loading, "The visit" + Dot + "50 MB", "Downloading… 40 %", 0.4f);
                plate.Action.name = "v12-download";
                Place(plate, 14f, top + 48f + 172f * i, 362f, 158f);
                phone.Add(plate);
            }
        }

        private static VisualElement CardBarFrame(Texture2D wall)
        {
            var phone = Phone("v12-cardbar-frame", 130f, wall, 0.36f, 0.40f);
            var bar = CardBar("v12-cardbar", 1);
            Place(bar, 0f, 20f - BarHeadroom + 28f, float.NaN, float.NaN);
            bar.style.right = 0f;
            phone.Add(bar);
            return phone;
        }

        private static VisualElement HomeBarFrame(Texture2D wall) => World("v12-homebar-frame", 720f, wall);

        private static VisualElement SubRowFrame(Texture2D wall)
        {
            var phone = Phone("v12-subrow-frame", 200f, wall, 0.36f, 0.40f);
            var sub = new SubRowView { Shown = true, name = "v12-subrow" };
            foreach (var (words, icon) in new[] { ("Gallery", TsIcons.Media), ("Then & now", TsIcons.Compare), ("3D", TsIcons.Model3d), ("360°", TsIcons.View360) })
                sub.AddKind(words, icon);
            sub.ChosenKind = 0;
            foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 1;
            Place(sub, 10f, 12f, 370f, float.NaN);
            phone.Add(sub);
            return phone;
        }

        private static VisualElement Media(Texture2D wall, bool open)
        {
            var phone = Phone(open ? "v12-media2" : "v12-media1", 844f, wall, 0.30f, 0.22f);
            phone.Add(At(Head("The Ribeira Palace", "", true, true), 10f, 10f, 370f, float.NaN));
            var page = new TsPanel() { name = "v12-media-page" };
            Place(page, 6f, 80f, 378f, 794f);
            page.Add(new TsText("— Media", "eyebrow"));
            var filter = new TsPanel("nested") { name = "v12-media-filter" };
            var head = new VisualElement { name = "v12-media-filter-head" };
            head.style.flexDirection = FlexDirection.Row;
            head.style.justifyContent = Justify.SpaceBetween;
            var view = new TsSegmented(new[] { "Grid", "Timeline" }, 0) { name = "v12-seg-view" };
            view.style.width = 186f;
            head.Add(view);
            head.Add(new TsField("button") { Lead = "All", Rest = Dot + "12", Open = true, name = "v12-media-all" });
            filter.Add(head);
            var sub = new SubRowView { Shown = true, Head = true, name = "v12-media-subrow" };
            foreach (var (words, icon) in new[] { ("All", TsIcons.Grid), ("3D", TsIcons.Model3d), ("360°", TsIcons.View360), ("Animations", TsIcons.Animate), ("Then & now", TsIcons.Compare) })
                sub.AddKind(words, icon);
            sub.ChosenKind = 0;
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE", "MODERN" }) sub.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1700", "1755", "1800", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 2;
            sub.MomentDot = 2;
            if (open)
            {
                var inner = sub.AddInner("1 NOVEMBER 1755" + Dot + "4");
                foreach (string t in new[] { "9:40", "10:00", "11:00", "2 Nov" }) sub.AddInnerDot(inner, t, t == "10:00");
            }
            filter.Add(sub);
            var foot = new VisualElement { name = "v12-media-foot" };
            foot.style.flexDirection = FlexDirection.Row;
            foot.style.alignItems = Align.Center;
            foot.Add(new TsButton("Story order") { Act = TsButton.SecondaryAct, Icon = TsIcons.Order, name = "v12-media-order" });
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

        public const string StandInPicture = "LivingRoom/CardMedia/images/ribeira_palace_hero";

        private static VisualElement OnTap(Texture2D wall, int look)
        {
            var phone = World("v12-ontap", FrameHeight, wall);
            // built through the app's owner, as OnTapHost.Open builds it: the place's words, its row and kinds (the settings' word keys), OnTapView
            // the same stand-in place as the app's walk (the painting's header: eyebrow, title, no subtitle, its hero picture), so demo and app compare the look
            var words = new TileStories.Wall.OnTapPlaceWords { Eyebrow = "Lisbon · c. 1500 to 1755", Title = "Ribeira Palace", Picture = Resources.Load<Texture2D>(StandInPicture) ?? wall };
            // its row as OnTapHost.Open makes it: the app's rule over the app's action registry and the default settings (demo = app, W4c)
            var row = TileStories.Wall.OnTapRule.Buttons(new TileStories.Wall.OnTapPlace { Id = "painting", Card = true }, new TileStories.Data.OnTapSettings(), TileStories.AppShell.AppActions.Current).Buttons;
            var kinds = row.FirstOrDefault(b => b.Slot && b.Media != null)?.Media ?? new List<TileStories.Wall.TapButton>();
            var view = new TileStories.Wall.OnTapView(words, row, kinds, Balloon(look));
            var place = view.Float;
            place.name = "v12-place-float";
            phone.Add(At(place, 20f, 150f, place.DesignSize.x, place.DesignSize.y));
            place.RegisterCallback<GeometryChangedEvent>(_ => place.SplitAlong(null));
            return phone;
        }

        // The On tap body the app shows in this look: the theme's style recipe resolved as OnTapHost.Plan does (Premium a card with its photo, Playful the balloon)
        private static bool Balloon(int look)
        {
            var (style, mode) = Looks[Mathf.Clamp(look, 0, Looks.Length - 1)];
            var recipe = TileStories.Wall.OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));
            var plan = TileStories.Wall.OnTapComposeRule.PlanFor(new TileStories.Data.OnTapSettings(), recipe, style, mode, "", new TileStories.Wall.TapEnv(Width, true));
            return plan[TileStories.Wall.OnTapComposeRule.Body] == "balloon";
        }

        private const int CategoryNumber = 3; // the place's category (data); its colour is the theme's --ts-surf-category-N

        private static VisualElement Parts(Texture2D wall)
        {
            var phone = Phone("v12-parts", 620f, wall, 0.36f, 0.40f);
            var balloon = new FullBalloonView(new TsIconButton(TsIcons.Royal) { Lead = true, Role = "story", name = "v12-part-balloon" })
                { Tape = "About", Mid = true, name = "v12-part-balloon-view", Category = KitTheme.Colour(SurfaceRule.Category(CategoryNumber)) };
            phone.Add(balloon);
            balloon.Tie(new Vector2(80f, 110f), new Vector2(112f, 274f));
            var edge = new EdgeIndicatorView { name = "v12-part-edge" };
            Place(edge, 0f, 0f, 390f, 620f);
            phone.Add(edge);
            edge.Hold(null, "The Domed church");
            edge.RegisterCallback<GeometryChangedEvent>(_ => edge.Show(EdgeSide.Right, new Vector2(390f, 132f), 1f, 0f, true, 1f));
            var piece = new Rect(0f, 420f, 150f, 100f);
            var phonePair = new EdgeIndicatorView { name = "v12-part-edge-phone", Icon = TsIcons.Phone, Anchor = piece };
            Place(phonePair, 0f, 0f, 390f, 620f);
            phone.Add(phonePair);
            phonePair.RegisterCallback<GeometryChangedEvent>(_ => phonePair.Show(EdgeSide.Left, piece.center, 1f, 0f, false, 1f));
            foreach (var (n, at, deg, side) in new[] { ("corner", new Rect(236f, 150f, 140f, 92f), 318f, EdgeSide.Top), ("down", new Rect(200f, 520f, 140f, 92f), 112f, EdgeSide.Bottom) })
            {
                var angled = new EdgeIndicatorView { name = "v12-part-edge-angle-" + n, Icon = TsIcons.Phone, Angle = true, Anchor = at };
                Place(angled, 0f, 0f, 390f, 620f);
                phone.Add(angled);
                angled.RegisterCallback<GeometryChangedEvent>(_ => angled.ShowAngle(side, deg, at.center, 1f, 1f, 1f));
            }
            for (int i = 0; i < 3; i++)
            {
                var disc = new VisualElement { name = "v12-part-animate-" + i, pickingMode = PickingMode.Ignore };
                disc.style.alignItems = Align.Center;
                disc.style.justifyContent = Justify.Center;
                disc.Add(new TsAnimatedIcon(TsIcons.Animate));
                ComponentPicks.Wear(disc, ComponentPicks.AnimateDisc, "round");
                phone.Add(At(disc, 196f + 66f * i, 196f, 50f, 50f));
            }
            var open = new TsOpenRow { name = "v12-part-open-row" };
            open.Words.text = "Read the whole story";
            var plate = TsOpenRow.OnPlate("The royal library held about 70,000 volumes, kept in the same building as the paintings…", open);
            plate.name = "v12-part-open-plate";
            phone.Add(At(plate, 14f, 280f, 362f, float.NaN));
            var thumb = new VisualElement { name = "v12-part-demo-picture", pickingMode = PickingMode.Ignore };
            TsMediaFrame.Thumb(thumb, "m");
            thumb.style.backgroundImage = wall;
            phone.Add(At(thumb, 24f, 440f, 160f, 160f));
            var arc = new TsDemoArc { name = "v12-part-demo-arc" };
            thumb.Add(arc);
            arc.Show(1f);
            var hand = new VisualElement { name = "v12-part-demo-hand", pickingMode = PickingMode.Ignore };
            ButtonStates.Hook(hand, () => ButtonStates.Wear(hand, hand, ButtonStateRule.PickPrefix + "disc-light", size: "round"));
            var end = TsDemoArc.EndIn(new Vector2(160f, 160f));
            thumb.Add(At(hand, end.x - 20f, end.y - 20f, 40f, 40f));
            var frame = new TsShowFrame { name = "v12-part-show-frame" };
            Place(frame, 0f, 0f, 390f, 620f);
            phone.Add(frame);
            frame.SetRect(new Rect(224f, 440f, 150f, 160f));
            return phone;
        }

        private static VisualElement World(string name, float height, Texture2D wall, string arStatus = "ok")
        {
            var phone = Phone(name, height, wall, 0.36f, 0.40f);
            phone.Add(HomeSearch(name, 14f, 14f, 362f, arStatus));
            var tools = new VisualElement { name = name + "-tools" };
            tools.AddToClassList(TsSurface.OverWorldClass);
            Place(tools, 14f, height - 128f, 362f, 40f);
            tools.style.flexDirection = FlexDirection.Row;
            tools.style.justifyContent = Justify.SpaceBetween;
            tools.Add(new TsButton("Through time") { Act = TsButton.SecondaryAct, Icon = TsIcons.Time, name = name + "-through-time" });
            phone.Add(tools);
            var bar = MainBar(name + "-mainbar");
            Place(bar, 30f, height - 72f - BarHeadroom, 330f, float.NaN);
            phone.Add(bar);
            return phone;
        }

        // The home's search row as the app shows it (the wall only, never under a top bar): the app field, the gear and the AR button with its status
        public static VisualElement HomeSearch(string name, float x, float y, float w, string arStatus = "ok")
        {
            var row = new VisualElement { name = name + "-search-row" };
            row.AddToClassList(TsSurface.OverWorldClass);
            Place(row, x, y, w, 48f);
            var search = new TileStories.Find.SearchOverlayView(row);
            TsTopBar.WearSearch(row, search.Field);
            foreach (var (icon, key) in new[] { (TsIcons.Settings, "gear"), (TsIcons.Ar, "ar") })
            {
                var top = new TsIconButton(icon) { name = name + "-" + key, Status = icon == TsIcons.Ar ? arStatus : "" };
                TsTopBar.WearSearch(null, null, top);
                row.Add(top);
            }
            return row;
        }

        private static VisualElement Head(string title, string sub, bool map, bool down = false)
        {
            var bar = new TsTopBar(() => { }, () => { }, () => { }, map ? () => { } : null, down ? () => { } : null) { name = "v12-head" };
            bar.SetTitle(title);
            bar.SetEnd(!down, down);
            if (sub != "") bar.Subtitle = sub;
            var box = new VisualElement { name = "v12-head-host" };
            box.Add(bar);
            return box;
        }

        private static readonly (string words, string icon, string group)[] Groups =
            { ("About", TsIcons.About, "about"), ("Stories", "bookOpen", "stories"), ("Media", TsIcons.Media, "media"), ("Games", TsIcons.Rating, "play"), ("Visit", TsIcons.Visit, "visit") };

        private static VisualElement CardBar(string name, int chosen)
        {
            var bar = new TsNavBar { name = name };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(ComponentGalleryLevel4.CardItems(Groups));
                bar.Choose(chosen);
            });
            return bar;
        }

        private static VisualElement MainBar(string name)
        {
            var bar = new TsNavBar { name = name };
            var host = new VisualElement { name = name + "-host" };
            host.AddToClassList(TsSurface.OverWorldClass);
            host.Add(bar);
            bar.style.flexGrow = 1f;
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(ComponentGalleryLevel4.MainItems());
                bar.Highlight(1);
            });
            return host;
        }

        private const float BarHeadroom = 28f;

        private static readonly Dictionary<string, Texture2D> Pictures = new();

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

        private static VisualElement SubDomain1()
        {
            var phone = Phone("sub1", 844f, null, 0.36f, 0.40f);
            var discs = new (string name, Func<TsIconButton> make)[]
            {
                ("glass", () => new TsIconButton(TsIcons.Film)), ("solid", () => new TsIconButton(TsIcons.Film)), ("main", () => new TsIconButton(TsIcons.Play, "main")),
                ("plain", () => new TsIconButton(TsIcons.Film, "plain")), ("cta", () => new TsIconButton(TsIcons.Film) { Cta = true }), ("selected", () => new TsIconButton(TsIcons.Film) { Selected = true }),
                ("cta-selected", () => new TsIconButton(TsIcons.Film) { Cta = true, Selected = true }), ("strong", () => new TsIconButton(TsIcons.Film) { Strong = true }),
                ("fixed", () => new TsIconButton(TsIcons.Film) { Fixed = true }), ("pressed", () => new TsIconButton(TsIcons.Film) { ShowPressed = true }),
                ("focus", () => new TsIconButton(TsIcons.Film) { ShowFocus = true }), ("disabled", () => Off(new TsIconButton(TsIcons.Film))),
                ("role-story", () => new TsIconButton(TsIcons.Film) { Role = "story" }), ("tone-danger", () => new TsIconButton(TsIcons.Film) { Tone = "danger" }),
                ("size-s", () => new TsIconButton(TsIcons.Film) { Minor = true }), ("size-l", () => new TsIconButton(TsIcons.Film) { Lead = true }),
                ("label", () => new TsIconButton(TsIcons.GuidedTour) { Named = true, Label = "Tour" }), ("status", () => new TsIconButton(TsIcons.Ar) { Status = "ok" }),
            };
            for (int i = 0; i < discs.Length; i++)
            {
                var d = discs[i].make();
                d.name = "sub1-disc-" + discs[i].name;
                phone.Add(At(d, 12f + (i % 7) * 54f, 10f + (i / 7) * 70f, float.NaN, float.NaN));
            }
            var buttons = new (string name, Func<TsButton> make)[]
            {
                ("main", () => new TsButton("main")), ("tonal", () => new TsButton("tonal", "tonal")), ("glass", () => new TsButton("glass", "glass")),
                ("outline", () => new TsButton("outline", "outline")), ("outline-bold", () => new TsButton("outline-bold", "outline-bold")), ("text", () => new TsButton("text", "text")),
                ("positive", () => new TsButton("positive", "positive")), ("cta-kind", () => new TsButton("cta", "cta")), ("cta-flag", () => new TsButton("Cta flag") { Cta = true }),
                ("strong", () => new TsButton("Strong", "glass") { Strong = true }),
                ("role-story", () => new TsButton("role story", "glass") { Role = "story" }), ("tone-danger", () => new TsButton("danger", "glass") { Tone = "danger" }),
                ("tone-system", () => new TsButton("system", "glass") { Tone = "system" }), ("pressed", () => new TsButton("pressed") { ShowPressed = true }),
                ("focus", () => new TsButton("focus") { ShowFocus = true }), ("disabled", () => Off(new TsButton("disabled"))), ("size-s", () => new TsButton("size s", "main") { Minor = true }),
                ("icon", () => new TsButton("icon", "glass") { Icon = TsIcons.Save }),
            };
            for (int i = 0; i < buttons.Length; i++)
            {
                var b = buttons[i].make();
                b.name = "sub1-btn-" + buttons[i].name;
                phone.Add(At(b, 8f + (i % 3) * 126f, 222f + (i / 3) * 52f, 118f, float.NaN));
            }
            var full = new TsButton("full") { Full = true, name = "sub1-btn-full" };
            phone.Add(At(full, 134f, 534f, 244f, float.NaN));
            return phone;
        }

        private static VisualElement SubDomain1b()
        {
            var phone = Phone("sub1b", 844f, null, 0.36f, 0.40f);
            string[] kinds = TsPanel.Kinds;
            for (int i = 0; i < kinds.Length; i++)
            {
                var panel = new TsPanel(kinds[i]) { name = "sub1-surface-" + kinds[i] };
                panel.Add(new TsText(kinds[i], "label"));
                phone.Add(At(panel, 8f + (i % 3) * 126f, 10f + (i / 3) * 60f, 118f, 50f));
            }
            var host = new TsPanel() { name = "sub1-lines-host" };
            phone.Add(At(host, 134f, 190f, 244f, 50f));
            host.Add(new TsDivider(TsDivider.Track) { name = "sub1-line-divider-track" });
            string[] halos = { TsHalo.Disc, TsHalo.Pill, TsHalo.Box, TsHalo.Balloon };
            for (int i = 0; i < halos.Length; i++)
                phone.Add(At(new TsHalo { Shape = halos[i], name = "sub1-halo-" + halos[i] }, 20f + i * 92f, 270f, halos[i] == TsHalo.Pill ? 72f : 52f, 52f));
            phone.Add(At(new TsHalo { Sparks = true, name = "sub1-halo-sparks" }, 20f, 350f, 52f, 52f));
            phone.Add(At(new TsHalo { Thin = true, name = "sub1-halo-thin" }, 112f, 350f, 52f, 52f));
            phone.Add(At(new TsHalo { Soft = true, name = "sub1-halo-soft" }, 204f, 350f, 52f, 52f));
            var avatars = new (string name, Func<TsAvatarButton> make)[]
            {
                ("s", () => new TsAvatarButton() { Minor = true }), ("m", () => new TsAvatarButton()), ("l", () => new TsAvatarButton() { Lead = true }),
                ("no-badge", () => new TsAvatarButton() { BadgeShown = false }), ("selected", () => new TsAvatarButton() { Selected = true }),
                ("out", () => new TsAvatarButton() { Out = true }),
            };
            for (int i = 0; i < avatars.Length; i++)
            {
                var v = avatars[i].make();
                v.name = "sub1-avatar-" + avatars[i].name;
                phone.Add(At(v, 12f + i * 63f, 430f, float.NaN, float.NaN));
            }
            int n = 0;
            foreach (string st in TsStatusDot.Statuses)
                phone.Add(At(new TsStatusDot("status") { Status = st, name = "sub1-dot-status-" + st }, 20f + (n++ % 7) * 52f, 540f, float.NaN, float.NaN));
            n = 0;
            foreach (string k in TsStatusDot.Kinds)
                if (k != "status") phone.Add(At(new TsStatusDot(k) { On = true, name = "sub1-dot-kind-" + k }, 20f + (n++) * 52f, 580f, float.NaN, float.NaN));
            phone.Add(At(new TsStatusDot("status") { Status = "ok", name = "sub1-dot-size-s" }, 20f, 620f, float.NaN, float.NaN));
            phone.Add(At(new TsStatusDot("stop") { Moment = true, On = true, name = "sub1-dot-moment" }, 72f, 620f, float.NaN, float.NaN));
            var row = new TsButtonStack { name = "sub1-stack-row" };
            row.Add(new TsButton("Later", "outline"));
            row.Add(new TsButton("Yes"));
            phone.Add(At(row, 14f, 670f, 362f, float.NaN));
            var stacked = new TsButtonStack { name = "sub1-stack-stacked" };
            stacked.Add(new TsButton("Not now, maybe another day", "outline"));
            stacked.Add(new TsButton("Yes, put the story on the wall"));
            phone.Add(At(stacked, 74f, 730f, 242f, float.NaN));
            return phone;
        }

        // the one glass on the wall (29 Dec check): buttons, a chip and the celebration's Next, each straight on the wall photo, no panel behind
        private static VisualElement Surface(Texture2D wall)
        {
            var phone = Phone("v12-surface", 300f, wall, 0.36f, 0.40f);
            var row = new TsButtonStack { name = "surface-buttons" };
            row.Add(new TsButton("Later", "outline") { name = "surface-later" });
            row.Add(new TsButton("Yes") { name = "surface-yes" });
            phone.Add(At(row, 14f, 30f, 362f, float.NaN));
            phone.Add(At(new TsChip("Tiles") { name = "surface-chip" }, 30f, 120f, float.NaN, float.NaN));
            phone.Add(At(new TsButton("Next", "cta") { name = "surface-next" }, 74f, 200f, 242f, float.NaN));
            return phone;
        }

        private static T Off<T>(T e) where T : VisualElement
        {
            e.SetEnabled(false);
            return e;
        }

        // the wall is always the glass source: every part sees the wall it sits on (a plain picture gave TsVolume a wrong ground, 29 Dec)
        private static VisualElement Phone(string name, float height, Texture2D wall, float px, float py)
        {
            var phone = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            Place(phone, 0f, 0f, Width, height);
            phone.style.overflow = Overflow.Hidden;
            float width = wall != null ? WallHeight * wall.width / wall.height : Width;
            var photo = new VisualElement { name = name + "-wall", pickingMode = PickingMode.Ignore };
            Place(photo, (Width - width) * px, (height - WallHeight) * py, width, WallHeight);
            if (wall != null)
            {
                var world = new TsGlassSource { name = name + "-wall", pickingMode = PickingMode.Ignore };
                Place(world, 0f, 0f, Width, height);
                float x = (Width - width) * px, y = (height - WallHeight) * py;
                world.Show(wall, new Vector4(Width / width, height / WallHeight, -x / width, (WallHeight - height + y) / WallHeight), new Vector4(1f, 1f, 1f, 0f));
                phone.Add(world);
                return phone;
            }
            if (wall != null) photo.style.backgroundImage = wall;
            phone.Add(photo);
            return phone;
        }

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
