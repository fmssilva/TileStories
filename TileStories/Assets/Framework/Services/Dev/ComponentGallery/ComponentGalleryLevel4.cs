// U-CL KIT-U4A: level 4 of the App tab's demo -- the kit's real bars and rows at the decided prints' places (r3_d4_componentes): the card
// bar over the level-3 screen, and the parts page (main bar, card bars with an end section chosen, command rows, sub-row lines).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryLevel4
    {
        // The bar's room above its edge (--ts-navbar-room): the chosen disc rises into it
        public const float BarRoom = 26f;

        // The screen's width and the bar's inset (--ts-navbar-inset)
        private const float Width = 390f, Inset = 10f;

        // The card bar's sections, the print's list (navbar §1; Architect: Guide · About · Stories · Media · Games · Visit)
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
            // - across the screen: the bar's own inset (--ts-navbar-inset) keeps its sides, as on a page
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

        // The top bar at the print's place: close · title · map · more on level 1's top band, the search row under it (field + bare filter, gear, scan)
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

        // The sub-row at the print's place (sub-row-looks): its line with the close chevron, kinds, a well of three years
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

        // The command rows at the print's place (comandos-looks): back · play · forward · time · captions over film · wand · map (CTA) · expand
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

        // The filters panel's body: the kit sub-row in its panel-head form (as Media's GalleryFilterBar) -- kinds, the era keys, the year
        // points (1755 chosen, its day open under it: the second line, AT-255)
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

        // The bar's row centre meets the level-3 discs' (14 + 42 / 2) with its 48 row
        public const float TopAt = 11f;

        // The parts the level-4 screen lacks, at the prints' places (D5): the main bar closed and open, the card bar with each end chosen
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
