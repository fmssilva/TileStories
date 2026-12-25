// The App tab's level-4 demo: the kit's real bars and rows.
// At the decided prints' places (r3_d4_componentes): the card bar over the level-3 screen, the parts page and the 4 top bars pages:
// each bar in a full-width host a phone top tall (title, path, buttons; filters, card, dock; a scrolled PageView; large, 2-line, max and hold overrides, onboarding).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.DevTools
{
    public static class ComponentGalleryLevel4
    {
        public const float BarRoom = 26f;

        private const float Width = 390f, Inset = 10f;

        public static readonly (string words, string icon, string group)[] Sections =
            { ("About", "info", "about"), ("Stories", "book", "stories"), ("Media", "image", "media"), ("Games", "star", "play"), ("Visit", "pin", "visit") };

        public static TsNavBar CardBar(float x, float y, float w, int chosen, string name = "navbar")
        {
            var items = new List<TsNavBar.ItemLook>
            {
                new() { Words = "Guide", Icon = "spark", SelectedIcon = "spark", IconToken = TsNavBar.GuideStar, ChosenToken = "--ts-accent", Guide = true },
            };
            foreach (var (words, icon, group) in Sections)
            {
                string token = ButtonStateRule.FamilyToken(group);
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = token, ChosenToken = token, Group = group });
            }
            return Bar(name, x, y, w, items, chosen, -1);
        }

        public static TsNavBar MainBar(float x, float y, float w, bool guideOpen, string name = "mainbar")
        {
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon) in new[] { ("Explore", "list"), ("Guide", "spark"), ("You", "user") })
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, "--ts-accent"),
                    ChosenToken = "--ts-accent" });
            return Bar(name, x, y, w, items, guideOpen ? 1 : -1, 1);
        }

        private static TsNavBar Bar(string name, float x, float y, float w, List<TsNavBar.ItemLook> items, int chosen, int lit)
        {
            var bar = new TsNavBar { name = name };
            bar.style.position = Position.Absolute;
            bar.style.left = x - Inset;
            bar.style.right = Width - x - w - Inset;
            bar.style.top = y;
            bar.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                bar.Show(TsNavBar.WorldLook(), items);
                if (lit >= 0) bar.Highlight(lit);
                bar.Choose(chosen);
            });
            return bar;
        }

        public static TsTopBar TopBar(float width)
        {
            var top = new TsTopBar(() => { }, null, null) { name = "topbar" };
            top.SetTitle("The Ribeira Palace");
            top.SetEnd(false, false);
            top.AddTrail(TsTopBar.Slot("map", "m"));
            top.AddTrail(TsTopBar.Slot("down", "m"));
            top.SetDiscs("m");
            var field = new TsField("search", "Search or ask") { name = "search", Context = "chrome" };
            top.Search(field, () => { }, "Filters", new VisualElement[] { TsTopBar.Slot("gear", "m"), TsTopBar.Slot("scan", "m") });
            top.style.position = Position.Absolute;
            top.style.left = 0f;
            top.style.top = TopAt;
            top.style.width = width;
            return top;
        }

        public static SubRowView SubRow(float x, float y, float w)
        {
            var row = new SubRowView { Shown = true, name = "subrow" };
            string[] kinds = { "image", "compare", "model3d", "turn3d" }, words = { "Gallery", "Then & now", "3D", "360°" };
            for (int i = 0; i < kinds.Length; i++) row.AddKind(words[i], kinds[i]);
            row.ChosenKind = 0;
            foreach (string year in new[] { "1128", "1755", "Today" }) row.AddPeriodDot(year);
            row.ChosenDot = 1;
            row.style.position = Position.Absolute;
            row.style.left = x;
            row.style.top = y;
            row.style.width = w;
            return row;
        }

        public const float SubRowAt = 515f;

        public static TsCommandRows Commands(float x, float y, float w)
        {
            var commands = new TsCommandRows { name = "commands", Form = TsCommandRows.Floors };
            commands.ShowProgress(0.22f);
            commands.Item.Add(TsTransport.Key("back10", null, "m", "commands-back10"));
            commands.Item.Add(TsTransport.Key("play", null, "m", "commands-play"));
            commands.Item.Add(TsTransport.Key("fwd10", null, "m", "commands-fwd10"));
            commands.Item.Add(new TsText("0:12 / 0:55", "label") { name = "commands-time", Weight = "bold" });
            commands.Item.Add(new TsIconButton("cc", "glass", "m") { name = "commands-captions" });
            foreach (var (glyph, cta) in new[] { ("film", false), ("wand", false), ("map", true), ("expand", false) })
                commands.AddSlot(new TsIconButton(glyph, "glass", "m") { Cta = cta, name = "commands-slot-" + glyph });
            commands.style.position = Position.Absolute;
            commands.style.left = x;
            commands.style.top = y;
            commands.style.width = w;
            return commands;
        }

        public const float CommandsAt = 706f;

        public static SubRowView Rows(string[] icons, string[] words, string[] eras, string[] years)
        {
            var rows = new SubRowView { Shown = true, Head = true, name = "rows" };
            for (int i = 0; i < icons.Length; i++) rows.AddKind(words[i], icons[i]);
            rows.ChosenKind = 0;
            foreach (string era in eras) rows.AddPeriodKey(era.ToUpperInvariant());
            foreach (string year in years) rows.AddPeriodDot(year);
            rows.ChosenDot = rows.MomentDot = 2;
            var day = rows.AddInner("1 November 1755 · 4");
            string[] hours = { "9:40", "10:00", "11:00", "2 Nov" };
            for (int i = 0; i < hours.Length; i++) rows.AddInnerDot(day, hours[i], i == 1);
            return rows;
        }

        public const float TopAt = 11f;

        public static TsNotice Notice(float x, float y, float w, string name = "notice", string status = "warn", string icon = "offline",
            string title = "You're offline", string sub = "The wall still works.", params string[] acts)
        {
            var notice = new TsNotice(title, "system", status) { name = name, Sub = sub, Icon = icon };
            foreach (string a in acts.Length == 0 ? new[] { "OK" } : acts) if (a != "") notice.AddAction(a, () => { });
            if (acts.Length == 1 && acts[0] == "") notice.Closed = () => { };
            notice.Below = acts.Length > 1;
            notice.style.position = Position.Absolute;
            notice.style.left = x;
            notice.style.top = y;
            notice.style.width = w;
            return notice;
        }

        public static VisualElement Messages(VisualElement screen)
        {
            screen.Add(Notice(10f, 40f, 370f, "notice-ok"));
            screen.Add(Notice(10f, 104f, 370f, "notice-close", "ok", "check", "Back online", "And what waited was sent.", ""));
            screen.Add(Notice(10f, 168f, 370f, "notice-two", "warn", "scan", "Lost the wall", "Step back and point at the tiles again.", "Use the wall photo", "Try again"));
            screen.Add(Notice(10f, 284f, 370f, "notice-info", "info", "download", "Take the visit with you?", "50 MB · every picture and sound.", "Not now", "Download"));
            var toast = new TsNotice("Saved to your visit", "toast") { name = "toast" };
            toast.style.position = Position.Absolute;
            toast.style.left = 60f;
            toast.style.top = 400f;
            screen.Add(toast);
            var paper = new TsScreen("page") { name = "transfer-paper", pickingMode = PickingMode.Ignore };
            paper.style.position = Position.Absolute;
            paper.style.left = 0f;
            paper.style.right = 0f;
            paper.style.top = 446f;
            paper.style.bottom = 0f;
            screen.Add(paper);
            for (int i = 0; i < 2; i++)
            {
                var transfer = new TsTransfer("Downloads") { name = "transfer-" + i, Note = "Every picture, 3D and sound, so the visit works without a network." };
                if (i == 0) transfer.Show(TsTransfer.None, "The visit · 50 MB", "Not on your phone yet", 0f, "Download");
                else transfer.Show(TsTransfer.Loading, "The visit · 50 MB", "Downloading… 40 %", 0.4f);
                transfer.style.position = Position.Absolute;
                transfer.style.left = 10f;
                transfer.style.top = 456f + 184f * i;
                transfer.style.width = 370f;
                screen.Add(transfer);
            }
            return screen;
        }

        public static readonly Page[] TopBarPages = { Page.DemoTopBars, Page.DemoTopBarsMore, Page.DemoTopBarsPage, Page.DemoTopBarsShapes };
        public static readonly (string name, Page page, float top, float height)[] TopBarHosts =
        {
            ("top-title", Page.DemoTopBars, 0f, 280f), ("top-path", Page.DemoTopBars, 282f, 280f), ("top-buttons", Page.DemoTopBars, 564f, 280f),
            ("top-filters", Page.DemoTopBarsMore, 0f, 280f), ("top-card", Page.DemoTopBarsMore, 282f, 280f), ("top-dock", Page.DemoTopBarsMore, 564f, 280f),
            ("top-large", Page.DemoTopBarsShapes, 0f, 150f), ("top-large-2", Page.DemoTopBarsShapes, 152f, 190f),
            ("top-max", Page.DemoTopBarsShapes, 344f, 112f), ("top-hold", Page.DemoTopBarsShapes, 458f, 112f),
        };
        public const float OnboardingAt = 574f, OnboardingHeight = 84f, ScrolledBy = 120f, DemoMax = 0.6f, DemoHold = 0.6f;

        public static VisualElement TopBars(VisualElement screen, Page page)
        {
            TsTopBar Bar(string name, string title)
            {
                var top = new TsTopBar(() => { }, () => { }, () => { }) { name = name };
                top.SetTitle(title);
                top.SetEnd(false, false);
                return top;
            }
            VisualElement Host(string name, float x, float y, float w, float h)
            {
                var host = new VisualElement { name = name + "-host" };
                host.AddToClassList(TsTopBar.HostClass);
                host.style.position = Position.Absolute;
                host.style.left = x;
                host.style.top = y;
                host.style.width = w;
                host.style.height = h;
                screen.Add(host);
                return host;
            }
            VisualElement Chips(string name)
            {
                var row = new TsChipRow { name = name + "-row" };
                row.Add(new TsChip("All", "filter", true));
                foreach (string kind in new[] { "Pictures", "Video", "Sound" }) row.Add(new TsChip(kind));
                return row;
            }
            var hosts = TopBarHosts.Where(h => h.page == page).ToDictionary(h => h.name, h => Host(h.name, 0f, h.top, Width, h.height));
            if (page == Page.DemoTopBars)
            {
                hosts["top-title"].Add(Bar("top-title", "The Ribeira Palace"));
                var path = Bar("top-path", "The royal procession");
                path.SetEnd(true, false);
                path.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Media"));
                hosts["top-path"].Add(path);
                var buttons = Bar("top-buttons", "The Ribeira Palace");
                buttons.AddTrail(TsTopBar.Slot(TsIcons.Share));
                buttons.AddTrail(TsTopBar.Slot(TsIcons.Info));
                hosts["top-buttons"].Add(buttons);
            }
            else if (page == Page.DemoTopBarsMore)
            {
                var filters = Bar("top-filters", "The royal procession");
                filters.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Media"));
                filters.AddTrail(TsTopBar.Slot(TsIcons.Share));
                filters.AddTrail(TsTopBar.Slot(TsIcons.Info));
                filters.Filters(Chips("top-filters"));
                hosts["top-filters"].Add(filters);
                var card = new TsTopBar(() => { }, () => { }, () => { }, () => { }, () => { }) { name = "top-card" };
                card.SetTitle("Ribeira Palace");
                card.SetEnd(false, true);
                card.OverMedia = true;
                card.SetLook(true, false);
                hosts["top-card"].Add(card);
                var dock = new TsTopBar(() => { }, () => { }, () => { }, () => { }, () => { }) { name = "top-dock" };
                dock.SetTitle("Ribeira Palace");
                dock.Where.Icon = TsIcons.ToScreen;
                dock.SetEnd(false, true);
                dock.Filters(Chips("top-dock"));
                hosts["top-dock"].Add(dock);
            }
            else if (page == Page.DemoTopBarsPage)
            {
                var view = new PageView(screen, "top-page-view", "top-page-body");
                view.Bar.name = "top-page";
                view.Bar.SetTitle("The royal procession");
                view.Bar.SetEnd(true, false);
                view.Bar.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Media"));
                view.Root.ScreenForm = TsScreen.PageForm;
                var scroll = new TsScroll { name = "top-page-scroll" };
                scroll.style.flexGrow = 1f;
                for (int round = 0; round < 2; round++)
                foreach (var (words, line, icon) in new[] { ("Ribeira Palace", "12 things to see", "grid"), ("The great earthquake", "1 November 1755", "clock"), ("The new square", "Pombaline", "compass"),
                    ("The river gate", "Where the king landed", "pin"), ("The cathedral", "Sé de Lisboa", "book"), ("The tiles", "Blue and white, 1720", "image"), ("The crowd", "Who walked behind", "star") })
                    scroll.Add(new TsListRow(words, line, icon) { Trailing = new TsIcon(TsIcons.Forward) });
                view.Page.Add(scroll);
                view.Root.style.display = DisplayStyle.Flex;
                void Scrolled(GeometryChangedEvent _)
                {
                    if (scroll.contentContainer.layout.height <= scroll.layout.height + ScrolledBy) return;
                    scroll.scrollOffset = new UnityEngine.Vector2(0f, ScrolledBy);
                    scroll.contentContainer.UnregisterCallback<GeometryChangedEvent>(Scrolled);
                }
                scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(Scrolled);
            }
            else
            {
                var large = Bar("top-large", "The Ribeira Palace");
                large.Form = TsTopBar.Large;
                hosts["top-large"].Add(large);
                var two = Bar("top-large-2", "The royal procession from the palace to the river");
                two.Form = TsTopBar.Large;
                hosts["top-large-2"].Add(two);
                var max = Bar("top-max", "The royal procession");
                max.Path.Use(() => new DemoPathRouter("Ribeira Palace", "Media"));
                max.MaxOpacity = DemoMax;
                hosts["top-max"].Add(max);
                var hold = Bar("top-hold", "The Ribeira Palace");
                hold.HoldPoint = DemoHold;
                hosts["top-hold"].Add(hold);
                var onboarding = new TsScreen(TsScreen.PaperForm) { name = "top-onboarding-host" };
                onboarding.style.left = 0f;
                onboarding.style.top = OnboardingAt;
                onboarding.style.width = Width;
                onboarding.style.height = OnboardingHeight;
                onboarding.style.right = StyleKeyword.Auto;
                onboarding.style.bottom = StyleKeyword.Auto;
                var entry = Bar("top-onboarding", "Before you start");
                entry.SetEnd(true, false);
                onboarding.Add(entry);
                screen.Add(onboarding);
            }
            return screen;
        }

        public static VisualElement Parts(VisualElement screen)
        {
            screen.Add(MainBar(10f, 40f, 370f, false, "main-closed"));
            screen.Add(MainBar(10f, 150f, 370f, true, "main-open"));
            screen.Add(CardBar(10f, 250f, 370f, 1, "card-about"));
            screen.Add(CardBar(10f, 335f, 370f, 5, "card-visit"));
            screen.Add(CardBar(10f, 420f, 370f, -1, "card-neutral"));
            screen.Add(SubRow(10f, SubRowAt, 370f));
            screen.Add(Commands(10f, CommandsAt, 370f));
            return screen;
        }
    }
}
