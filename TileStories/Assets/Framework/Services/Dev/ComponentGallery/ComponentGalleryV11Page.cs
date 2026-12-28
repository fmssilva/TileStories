// U-CL GUIDE (AT-247), dev only: the decided V11 Guide AI panel and CTA (design_review/at1/v11/v11_mock.html, its card, chat and CTA // frames) built from the real Guide panel and kit parts only over the V8 mock's wall photo; every look value the theme's.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryHarness;

namespace TileStories.DevTools
{
    public static class ComponentGalleryV11Page
    {
        public const float Width = 390f, WallHeight = 1180f;
        public const float CardHeight = 720f, ChatHeight = 844f, CtaHeight = 270f;
        private const string Dot = " · ";

        public static float Seconds = 3f;
        public static GuideMood CardMood = GuideMood.Rest, ChatMood = GuideMood.Speak;

        public const double ReadPose = 13.5;

        public const float ChatRoom = 520f;

        public static bool Shows(Page page) => page == Page.DemoV11Card || page == Page.DemoV11Chat || page == Page.DemoV11Cta;

        public static VisualElement Build(Page page, Texture2D fallback)
        {
            var wall = ComponentGalleryV12Page.Wall() ?? fallback;
            return page == Page.DemoV11Chat ? Chat(wall) : page == Page.DemoV11Cta ? Cta(wall) : Card(wall);
        }

        private static VisualElement Card(Texture2D wall)
        {
            var (phone, clock) = Phone("v11-card", CardHeight, wall, 0.36f, 0.40f);
            var plate = new TsPanel("glass") { name = "v11-plate" };
            Place(plate, 16f, 228f, Width - 32f, float.NaN);
            plate.style.minHeight = 84f;
            plate.Add(new TsText("Lisbon" + Dot + "c. 1500 to 1755", "eyebrow"));
            plate.Add(new TsText("The Ribeira Palace", "title"));
            plate.Add(new TsText("Royal Government" + Dot + "Lost", "caption"));
            phone.Add(plate);
            var panel = new GuidePanelView(GuidePanelPlace.Card) { name = "v11-guide" };
            Place(panel, 16f, 326f, Width - 32f, 236f);
            phone.Add(panel);
            panel.Show(new GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Minutes = 3, Mood = CardMood,
                Context = new AskContext { Screen = AskContextRule.ScreenCard, SectionName = "About", BlockTitle = "Quick facts" },
                Asks = new List<string> { "What happened in 1755?", "Who lived here?" },
            });
            var see = new TsText("See it as", "eyebrow") { name = "v11-see-as", On = "picture" };
            Place(see, 18f, 576f, float.NaN, float.NaN);
            phone.Add(see);
            var chips = new TsChipRow(false) { name = "v11-chips" };
            chips.Add(new TsChip("Everything", "filter", true));
            chips.Add(new TsChip("Architecture"));
            chips.Add(new TsChip("Daily life"));
            Place(chips, 16f, 596f - ChipRowRoom, Width - 32f, float.NaN);
            phone.Add(chips);
            var bar = CardBar("v11-cardbar", Groups);
            Place(bar, 0f, 648f - BarHeadroom, Width - 32f, float.NaN);
            phone.Add(bar);
            clock.Set();
            return phone;
        }

        private static VisualElement Chat(Texture2D wall)
        {
            var (phone, clock) = Phone("v11-chat", ChatHeight, wall, 0.30f, 0.22f);
            var row = new VisualElement { name = "v11-search-row" };
            row.AddToClassList(TsSurface.OverWorldClass);
            Place(row, 16f, 54f, Width - 32f, 48f);
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            phone.Add(row);
            var search = new TileStories.Find.SearchOverlayView(row);
            search.Field.style.flexGrow = 1f;
            foreach (var (icon, key) in new[] { (TsIcons.Settings, "gear"), (TsIcons.Ar, "ar") })
            {
                var top = new TsIconButton(icon, "glass", "m") { name = "v11-" + key, Status = icon == TsIcons.Ar ? "ok" : "" };
                top.style.marginLeft = 8f;
                row.Add(top);
            }
            var panel = new GuidePanelView(GuidePanelPlace.Floating) { name = "v11-chat-guide" };
            panel.style.position = Position.Absolute;
            panel.style.left = 12f;
            panel.style.right = 12f;
            panel.style.bottom = ChatHeight - 768f;
            panel.TopLimit = () => phone.worldBound.yMin;
            panel.RoomCap = () => ChatRoom;
            phone.Add(panel);
            panel.Show(new GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Mood = ChatMood, ThreadVersion = 1, Gear = true, Grab = true,
                AskIcons = new Dictionary<string, string> { { "Show me on the wall", TsIcons.SeeThrough } },
                Context = new AskContext { Screen = AskContextRule.ScreenCard, Section = AskContextRule.MediaSection, SectionName = "The wall", BlockTitle = "3 places in view" },
                Asks = new List<string> { "Show me on the wall", "What happened in 1755?" },
                Thread = new List<GuideThread.Line>
                {
                    new GuideThread.Line(GuideThread.Kind.Visitor, "Where was the palace?", null),
                    new GuideThread.Line(GuideThread.Kind.Guide, "Right on the river, where the big square opens today. The tall tower on the right was its Torreão.", null),
                },
            });
            panel.schedule.Execute(() =>
            {
                var read = TsReadAlong.On(panel.LastGuideBubble);
                if (read == null) return;
                read.Mode = ReadAlongBandRule.Mode.Sentence;
                read.Pose(ReadPose);
            }).ExecuteLater(60);
            var bar = MainBar("v11-mainbar", true, true);
            Place(bar, 24f, 774f - BarHeadroom, Width - 48f, float.NaN);
            phone.Add(bar);
            clock.Set();
            return phone;
        }

        private static VisualElement Cta(Texture2D wall)
        {
            var (phone, clock) = Phone("v11-cta", CtaHeight, wall, 0.36f, 0.86f);
            var avatar = new TsAvatarButton(AvatarBadgeRule.L) { name = "v11-avatar", State = AvatarState.Cta };
            MascotProfile.Dress(avatar.Face);
            Place(avatar, 22f, 42f, float.NaN, float.NaN);
            phone.Add(avatar);
            var button = new TsButton("Start the tour", "glass") { name = "v11-cta-button", Icon = TsIcons.Spark, Cta = true };
            Place(button, 120f, 48f, float.NaN, float.NaN);
            phone.Add(button);
            var cardBar = CardBar("v11-cta-cardbar", new[] { Groups[0] });
            Place(cardBar, 0f, 194f - BarHeadroom, 160f, float.NaN);
            phone.Add(cardBar);
            var mainBar = MainBar("v11-cta-mainbar", false, true);
            Place(mainBar, 184f, 194f - BarHeadroom, 206f, float.NaN);
            phone.Add(mainBar);
            clock.Set();
            return phone;
        }

        private static readonly (string words, string icon, string family)[] Groups =
            { ("About", TsIcons.About, "about"), ("Stories", "bookOpen", "stories"), ("Media", TsIcons.Media, "media"), ("Games", TsIcons.Rating, "play"), ("Visit", TsIcons.Visit, "visit") };

        private static VisualElement CardBar(string name, (string words, string icon, string family)[] groups)
        {
            var items = new List<TsNavBar.ItemLook> { new() { Words = "Guide", Icon = TsIcons.Spark, SelectedIcon = TsIcons.Spark, IconToken = "--ts-guide-star", ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") } };
            foreach (var (words, icon, family) in groups)
            {
                string token = "--ts-family-" + family;
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = token, ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
            }
            var bar = new TsNavBar { name = name };
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(new TsNavBar.Look { Fill = TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised }, items);
                bar.Highlight(0);
            });
            return bar;
        }

        private static VisualElement MainBar(string name, bool you, bool chosen)
        {
            var items = new List<TsNavBar.ItemLook>();
            var entries = you ? new[] { ("Explore", "list"), ("", TsIcons.Spark), ("You", TsIcons.You) } : new[] { ("Explore", "list"), ("", TsIcons.Spark) };
            foreach (var (words, icon) in entries)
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
            if (chosen) bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != 1) bar.Choose(1); });
            return host;
        }

        private sealed class Clock
        {
            public float Now;
            public void Set() => Now = Seconds;
        }

        private static (VisualElement phone, Clock clock) Phone(string name, float height, Texture2D wall, float px, float py)
        {
            var phone = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            Place(phone, 0f, 0f, Width, height);
            phone.style.overflow = Overflow.Hidden;
            float width = wall != null ? WallHeight * wall.width / wall.height : Width;
            var photo = new VisualElement { name = name + "-wall", pickingMode = PickingMode.Ignore };
            Place(photo, (Width - width) * px, (height - WallHeight) * py, width, WallHeight);
            if (wall != null) photo.style.backgroundImage = wall;
            phone.Add(photo);
            var clock = new Clock();
            TsLight.Of(phone).Clock = () => clock.Now;
            return (phone, clock);
        }

        private const float BarHeadroom = 28f;
        private const float ChipRowRoom = 8f;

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
