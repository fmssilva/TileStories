// U-CL GUIDE (AT-247), dev only: the decided V11 Guide AI panel and CTA (design_review/at1/v11/v11_mock.html, its card, chat and CTA
// frames) built from the real Guide panel and kit parts only over the V8 page's wall photo; every look value the theme's. The light's
// clock is the page's: the mockup's prints stand at t = 3 s (Seconds), the motion strip moves it.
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

        // The light's time the frames stand at (the mockup's --t); Mood: the Guide's mood on both Live panels
        public static float Seconds = 3f;
        public static GuideMood CardMood = GuideMood.Rest, ChatMood = GuideMood.Speak;

        public static bool Shows(Page page) => page == Page.DemoV11Card || page == Page.DemoV11Chat || page == Page.DemoV11Cta;

        public static VisualElement Build(Page page, Texture2D fallback)
        {
            var wall = ComponentGalleryV8Page.Wall() ?? fallback;
            return page == Page.DemoV11Chat ? Chat(wall) : page == Page.DemoV11Cta ? Cta(wall) : Card(wall);
        }

        // The card frame: the place plate, the Guide panel lit (V9 A lights or the cloud), «See it as», the card bar with the lit Guide ✦
        private static VisualElement Card(Texture2D wall)
        {
            var (phone, clock) = Phone("v11-card", CardHeight, wall, 0.36f, 0.40f);
            var plate = new TsPanel("plate") { name = "v11-plate" };
            // - V11's 84 pt at least; it grows to hold its three lines where the look's type steps run taller than the mock's (Playful)
            Place(plate, 16f, 228f, Width - 32f, float.NaN);
            plate.style.minHeight = 84f;
            plate.Add(new TsText("Lisbon" + Dot + "c. 1500 to 1755", "eyebrow"));
            plate.Add(new TsText("The Ribeira Palace", "title"));
            plate.Add(new TsText("Royal Government" + Dot + "Lost", "caption"));
            phone.Add(plate);
            var panel = new GuidePanelView(GuidePanelPlace.Card) { name = "v11-guide" };
            // - the mock's fixed 236 pt card panel (its foot inset ~28 under the ask bar)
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
            // - the chips at the mock's 596 pt: the row's own top room (--ts-space-2) above them
            Place(chips, 16f, 596f - ChipRowRoom, Width - 32f, float.NaN);
            phone.Add(chips);
            var bar = CardBar("v11-cardbar", Groups);
            Place(bar, 0f, 648f - BarHeadroom, Width - 32f, float.NaN);
            phone.Add(bar);
            clock.Set();
            return phone;
        }

        // The chat over the wall: the search row, the Guide's floating panel answering, the main bar with ✦ lit and chosen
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
            foreach (string icon in new[] { "gear", "ar" })
            {
                var top = new TsIconButton(icon, "glass", "m") { name = "v11-" + icon, Status = icon == "ar" ? "ok" : "" };
                top.style.marginLeft = 8f;
                row.Add(top);
            }
            var panel = new GuidePanelView(GuidePanelPlace.Floating) { name = "v11-chat-guide" };
            // - the client's floating panel: its foot over the bar, as tall as its words up to its room (the mockup's 430 pt: the low steps fold it)
            panel.style.position = Position.Absolute;
            panel.style.left = 12f;
            panel.style.right = 12f;
            panel.style.bottom = ChatHeight - 768f;
            panel.TopLimit = () => phone.worldBound.yMin;
            panel.RoomCap = () => 430f;
            phone.Add(panel);
            panel.Show(new GuidePanelState
            {
                PlaceName = "the Ribeira Palace", Mood = ChatMood, ThreadVersion = 1, Gear = true, Grab = true,
                AskIcons = new Dictionary<string, string> { { "Show me on the wall", "eye" } },
                Context = new AskContext { Screen = AskContextRule.ScreenCard, Section = AskContextRule.MediaSection, SectionName = "The wall", BlockTitle = "3 places in view" },
                Asks = new List<string> { "Show me on the wall", "What happened in 1755?" },
                Thread = new List<GuideThread.Line>
                {
                    new GuideThread.Line(GuideThread.Kind.Guide, "…and the whole front was painted in blue and white tiles.", null),
                    new GuideThread.Line(GuideThread.Kind.Visitor, "Where was the palace?", null),
                    new GuideThread.Line(GuideThread.Kind.Guide, "Right on the river, where the big square opens today. The tall tower on the right was its Torreão.", null),
                },
            });
            var bar = MainBar("v11-mainbar", true, true);
            Place(bar, 24f, 774f - BarHeadroom, Width - 48f, float.NaN);
            phone.Add(bar);
            clock.Set();
            return phone;
        }

        // The CTA crops: the Azu disc, a lit text button, the card bar's lit ✦, the main bar's ✦ lit and chosen
        private static VisualElement Cta(Texture2D wall)
        {
            var (phone, clock) = Phone("v11-cta", CtaHeight, wall, 0.36f, 0.86f);
            var avatar = new TsAvatarButton(AvatarBadgeRule.L) { name = "v11-avatar", State = AvatarState.Cta };
            MascotProfile.Dress(avatar.Face);
            Place(avatar, 22f, 42f, float.NaN, float.NaN);
            phone.Add(avatar);
            var button = new TsButton("Start the tour", "glass") { name = "v11-cta-button", Icon = "spark", Cta = true };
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
            { ("About", "info", "about"), ("Stories", "bookOpen", "stories"), ("Media", "image", "media"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        // The card's bar: the Guide ✦ lit first, then the sections in their family inks (the client's own items, DemoGuide)
        private static VisualElement CardBar(string name, (string words, string icon, string family)[] groups)
        {
            var items = new List<TsNavBar.ItemLook> { new() { Words = "Guide", Icon = "spark", SelectedIcon = "spark", IconToken = "--ts-guide-star", ChosenToken = "--ts-accent", DiscInkToken = NavBarLookRule.InkOn("--ts-accent") } };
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

        // The main bar over the world: Explore, ✦ (lit; chosen = the Guide open), You
        private static VisualElement MainBar(string name, bool you, bool chosen)
        {
            var items = new List<TsNavBar.ItemLook>();
            var entries = you ? new[] { ("Explore", "list"), ("", "spark"), ("You", "user") } : new[] { ("Explore", "list"), ("", "spark") };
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

        // The page's clock: 0 while the Live panels are born, then the frame's time (the comet has turned Seconds since its birth)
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

        // A floating bar's box: its raised disc's room above the body (28 pt); the bar sets its own side inset (16 pt) as margins
        private const float BarHeadroom = 28f;
        // A chip row's own room above its chips (Chips.uss: the scroll content's --ts-space-2)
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
