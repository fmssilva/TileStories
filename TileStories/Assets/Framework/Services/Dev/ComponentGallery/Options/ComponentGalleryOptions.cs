// The App tab's option sheets: the non-default variants a part's default is chosen from, never the «as the app» row.
// Each sheet sits at the foot of the demo page that shows the part, under «Options (choose a default)»; the demo rows above it pass content only,
// so the look arguments live in this file alone (kit_lint §27 reads every other demo file).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryOptions
    {
        public const string Caption = "Options (choose a default)";

        private static VisualElement Sheet(string name, string part, params VisualElement[] rows)
        {
            var sheet = new VisualElement { name = name };
            sheet.AddToClassList("cg-section");
            sheet.Add(new TsText(Caption + " · " + part, "eyebrow"));
            foreach (var row in rows) sheet.Add(row);
            return sheet;
        }

        // Nav bar (default: the chosen disc rises, the bar sinks, the one glass): the pill over a picture, the full-width underline, the solid fill
        public static VisualElement NavBars(Texture2D backdrop, (string words, string icon, string group)[] sections)
        {
            var overPic = ComponentGalleryPages.Picture(backdrop);
            overPic.Add(NavBar("opt-nav-pill", new TsNavBar.Look { Fill = TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorPill }, sections, 0, "--ts-accent"));
            return Sheet("opt-navbar", "Navigation bar",
                new TsText("Pill, the accent, glass over the picture", "caption"), overPic,
                new TsText("Underline, full width, words on the chosen, plain", "caption"),
                NavBar("opt-nav-underline", new TsNavBar.Look { Shape = TsNavBar.FullWidth, Indicator = TsNavBar.IndicatorUnderline, Labels = NavBarLookRule.LabelsSelectedOnly, ChosenFilled = false }, sections, 2, null),
                new TsText("Raised on a solid fill", "caption"),
                NavBar("opt-nav-solid", new TsNavBar.Look { Fill = TsNavBar.FillSolid, Indicator = TsNavBar.IndicatorRaised }, sections, 1, null));
        }

        private static VisualElement NavBar(string name, TsNavBar.Look look, (string words, string icon, string group)[] sections, int chosen, string colour)
        {
            var bar = new TsNavBar { name = name };
            var items = new List<TsNavBar.ItemLook>();
            foreach (var (words, icon, group) in sections)
            {
                string token = colour ?? ButtonStateRule.FamilyToken(group);
                items.Add(new TsNavBar.ItemLook { Words = words, Icon = icon, SelectedIcon = icon, IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconGroup, token),
                    ChosenToken = token, DiscInkToken = NavBarLookRule.InkOn(token) });
            }
            bar.Show(look, items);
            bar.RegisterCallback<GeometryChangedEvent>(_ => { if (bar.ChosenIndex != chosen) bar.Choose(chosen); });
            var host = new VisualElement();
            host.AddToClassList("cg-navbar");
            host.Add(bar);
            return host;
        }

        // Top bar (default: the one glass gradient band, following the look over a picture): the dark over-media band
        public static VisualElement TopBars(Texture2D backdrop)
        {
            var head = new TsTopBar(() => { }, () => { }, () => { }, () => { }) { name = "opt-top-over-media" };
            head.SetTitle("The royal procession");
            var shot = ComponentGalleryPages.Picture(backdrop, "cg-shot cg-shot--top");
            shot.Add(new TsPanelBar(head, TsPanelBar.OverMedia, TsPanelBar.Top));
            return Sheet("opt-topbar", "Top bar", new TsText("Over media: the dark band (--ts-topbar-over-media)", "caption"), shot);
        }

        // Button (default: the main act, size M; acts by role): the kinds and the small size a default is chosen from
        public static VisualElement Buttons() =>
            Sheet("opt-button", "Button",
                new TsText("Kinds: tonal, glass, outline, text", "caption"),
                Line(new TsButton("Save", "tonal") { Icon = TsIcons.Save }, new TsButton("Map", "glass") { Icon = TsIcons.Map }, new TsButton("Map", "outline"), new TsButton("See all", "text")),
                new TsText("Size S 40 beside M 48", "caption"),
                Line(new TsButton("Small") { Minor = true }, new TsButton("Regular")),
                new TsText("Icon button kinds: solid, main", "caption"),
                Line(new TsIconButton(TsIcons.Settings, "solid"), new TsIconButton(TsIcons.Play, "main")));

        // Surface (default: the one glass; nested raised, well sunk, by role): every TsSurface kind and TsMaterial kind worn
        public static VisualElement Surfaces(VisualElement kinds) =>
            Sheet("opt-surface", "Surface", new TsText("Surfaces (TsSurface) and materials (TsMaterial), each kind", "caption"), kinds);

        // Timeline (default: the periods the Media page shows): the lanes form
        public static VisualElement Timelines(params VisualElement[] rows) => Sheet("opt-timeline", "Timeline", rows);

        private static VisualElement Line(params VisualElement[] parts)
        {
            var line = new VisualElement();
            line.AddToClassList("cg-line");
            foreach (var p in parts) line.Add(p);
            return line;
        }

        // Badge (default: the tag on its own ink): the glass tag
        public static VisualElement Badges() =>
            Sheet("opt-badge", "Badge", new TsText("Glass tag", "caption"), new TsBadge("3D", "tag") { name = "opt-badge-glass" });

        // Icons (default: the nav bar stroke on the bar; a toggle's on state is Strong): the checked form, the icon stroke on the bar
        public static VisualElement Icons()
        {
            TsIconButton Checked(string function, string words)
            {
                var disc = ComponentGalleryIcons.Disc(function, words, strong: true, name: "opt-checked-" + words.Replace(' ', '-'));
                disc.Form = ButtonStateRule.FormChecked;
                return disc;
            }
            string[] bar = { TsIcons.Explore, TsIcons.Map, TsIcons.History, TsIcons.You, TsIcons.Settings };
            var stroke = ComponentGalleryIcons.Strip(ComponentGalleryIcons.Icons(bar));
            stroke.name = "navbar-option";
            return Sheet("opt-icons", "Icons",
                new TsText("Disc, the checked form: toggle on, action on, wall on, muted", "caption"),
                ComponentGalleryIcons.Discs(Checked(TsIcons.Cc, "toggle on"), Checked(TsIcons.Play, "action on"), Checked(TsIcons.OnTheWall, "wall on"), Checked(TsIcons.Sound, "muted")),
                new TsText("Nav bar line: the icon stroke", "caption"), stroke);
        }

        // Helpers (default: the App tab's run length and edge light, the light's own peak): run lengths 1-2-3-5, the rim light, three peaks
        public static void Helpers(ScrollView page, Texture2D wall, Vector4 tint)
        {
            var at = new Rect(ComponentGalleryHelpers.Width - 128f, 120f, 116f, 76f);
            page.Add(new TsText(Caption + " · Helpers", "eyebrow") { name = "opt-helpers" });
            ComponentGalleryHelpers.Add(page, "Run length 1 · 2 · 3 · 5", "helpers-lengths", wall, tint, false, ComponentGalleryHelpers.Lengths);
            ComponentGalleryHelpers.Add(page, "Edge light: rim", "helpers-rim", wall, tint, false, f => ComponentGalleryHelpers.Turn(f, at, 20f, light: HelperLookRule.Rim));
            foreach (float peak in ComponentGalleryHelpers.Peaks)
                ComponentGalleryHelpers.Add(page, "Edge light peak " + peak.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), "helpers-peak-" + Mathf.RoundToInt(peak * 100f),
                    wall, tint, false, f => ComponentGalleryHelpers.Turn(f, at, 0f).Part<EdgeIndicatorView>().Peak = peak);
        }

        // Celebration (default: Rim on a snap, the star panel for a goal, the medal for a route): Seal, Burst, Confetti
        public static readonly (string Name, string Words, CelebrateKind Kind, string Form, double At)[] CelebrationForms =
        {
            ("celebrate-seal", "Snap \u00b7 Seal at 0.5 s", CelebrateKind.Snap, CelebrateRule.Seal, 0.5),
            ("celebrate-burst", "Snap \u00b7 Burst at 0.3 s", CelebrateKind.Snap, CelebrateRule.Burst, 0.3),
            ("celebrate-confetti", "Goal \u00b7 Confetti at 0.5 s", CelebrateKind.Goal, CelebrateRule.Confetti, 0.5),
        };

        public static void Celebrations(ScrollView page, Texture2D wall, Vector4 tint)
        {
            page.Add(new TsText(Caption + " · Celebration", "eyebrow") { name = "opt-celebration" });
            foreach (var form in CelebrationForms)
                ComponentGalleryHelpers.Add(page, form.Words, form.Name, wall, tint, false, f => ComponentGalleryCelebrations.Show(f, form.Kind, form.Form, form.At, 0, false),
                    ComponentGalleryCelebrations.HeightOf(form.Kind));
        }
    }
}
