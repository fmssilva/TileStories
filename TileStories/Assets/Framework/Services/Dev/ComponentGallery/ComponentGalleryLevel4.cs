// The App tab's level-4 demo: the kit's real bars and rows.
// At the decided prints' places (r3_d4_componentes): the card bar over the level-3 screen, the parts page (main bar, card bars, command rows,
// sub-row lines) and the top bars page (alone, a second line, three buttons, the search, the filters inside: U-KIT-TOPBAR).
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Services;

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
                new() { Words = "Guide", Icon = "spark", SelectedIcon = "spark", IconToken = "--ts-guide-star", ChosenToken = "--ts-accent", Guide = true },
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

        public static readonly float[] TopBarsAt = { 11f, 171f, 331f, 491f, 671f };

        public static VisualElement TopBars(VisualElement screen)
        {
            TsTopBar Bar(string name, string sub, int trail, bool search, float y, bool filters = false)
            {
                var top = new TsTopBar(() => { }, null, null) { name = name };
                top.SetTitle("The Ribeira Palace");
                if (sub != "") top.Subtitle = sub;
                top.SetEnd(false, false);
                foreach (string icon in new[] { "map", "down", "info" }.Take(trail)) top.AddTrail(TsTopBar.Slot(icon, "m"));
                top.SetDiscs("m");
                if (search)
                {
                    var field = new TsField("search", "Search or ask") { name = name + "-search", Context = "chrome" };
                    top.Search(field, () => { }, "Filters", new VisualElement[] { TsTopBar.Slot("gear", "m"), TsTopBar.Slot("scan", "m") });
                }
                if (filters)
                {
                    var row = new TsChipRow { name = name + "-row" };
                    row.Add(new TsChip("All", "filter", true));
                    foreach (string kind in new[] { "Pictures", "Video", "Sound" }) row.Add(new TsChip(kind));
                    top.Filters(row);
                }
                top.style.position = Position.Absolute;
                top.style.left = 0f;
                top.style.top = y;
                top.style.width = Width;
                return top;
            }
            screen.Add(Bar("top-lead", "", 0, false, TopBarsAt[0]));
            screen.Add(Bar("top-line", "Belém · 1755", 1, false, TopBarsAt[1]));
            screen.Add(Bar("top-three", "", 3, false, TopBarsAt[2]));
            screen.Add(Bar("top-search", "", 2, true, TopBarsAt[3]));
            screen.Add(Bar("top-filters", "", 1, false, TopBarsAt[4], true));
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
