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
            sheet.Add(new TsDivider());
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

        // Notice (default: the kit's look for a notice): each of TsNotice.Looks, a banner and its compact row
        public static VisualElement Notices()
        {
            var rows = new List<VisualElement>();
            foreach (string look in TsNotice.Looks)
            {
                rows.Add(new TsText("Look: " + look, "caption"));
                var banner = new TsNotice("You are offline: the stories you saved still play.", "system", "warn") { Icon = TsIcons.Cloud, Sub = "What you send goes later.", Wide = true, Look = look, name = "opt-notice-" + look };
                banner.AddAction("OK", null);
                rows.Add(banner);
                rows.Add(Line(new TsNotice("Offline", "system", "warn") { Icon = TsIcons.Cloud, Compact = true, Tapped = () => { }, Look = look },
                    new TsNotice("Saved to your album.", "system", "ok") { Icon = TsIcons.Check, Look = look }));
            }
            return Sheet("opt-notice", "Notice", rows.ToArray());
        }

        // Top bar band (default: --ts-surf-top-max, --ts-surf-top-hold, the App tab's Surfaces rows): the values a default is chosen from
        public const float TopMaxPick = 0.6f, TopHoldPick = 0.6f;

        public static void TopBandPicks(TsTopBar max, TsTopBar hold)
        {
            if (max != null) max.MaxOpacity = TopMaxPick;
            if (hold != null) hold.HoldPoint = TopHoldPick;
        }

        // Sub-row (default: its well and period keys by the kit): the well's looks and the period keys' looks
        public static VisualElement SubRows()
        {
            VisualElement Cell(string words, VisualElement part)
            {
                var cell = new VisualElement();
                cell.AddToClassList("cg-cell");
                cell.Add(part);
                cell.Add(ComponentGalleryPages.Under(words));
                return cell;
            }
            var wells = Line();
            foreach (string look in new[] { "raised", "sunk", "glow" })
            {
                var sub = new SubRowView { Shown = true, WellLook = look, name = "well-" + look };
                sub.AddKind("All", TsIcons.Grid);
                sub.AddKind("360\u00b0", TsIcons.View360);
                foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
                sub.ChosenDot = 1;
                wells.Add(Cell(look, sub));
            }
            var keys = new List<VisualElement> { new TsText("The well's looks", "caption"), wells, new TsText("The period keys' looks", "caption") };
            foreach (string look in new[] { "raised", "glow_underline", "outline" })
            {
                var sub = new SubRowView { Shown = true, PeriodLook = look, name = "period-" + look };
                foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE" }) sub.AddPeriodKey(era);
                foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
                sub.ChosenKey = 1;
                sub.ChosenDot = 1;
                sub.MomentDot = 1;
                keys.Add(Cell(look, sub));
            }
            return Sheet("opt-subrow", "Sub-row", keys.ToArray());
        }

        // Button and disc catalogue (default: the main act, the glass disc; acts by role): every kind, tone, size and form, on the DemoSub1 board
        public static VisualElement ButtonCatalogue(VisualElement phone, System.Func<VisualElement, float, float, float, float, VisualElement> At)
        {
            var discs = new (string name, System.Func<TsIconButton> make)[]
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
            var buttons = new (string name, System.Func<TsButton> make)[]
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

        private static T Off<T>(T e) where T : VisualElement
        {
            e.SetEnabled(false);
            return e;
        }

        // Divider (default: the track; Strong a heavier track, no role decided): the strong bars down and across, in a section family's hue (data)
        public static VisualElement StrongBars(string family)
        {
            var beside = new TsBeside(new TsDivider(TsDivider.Track, true) { Strong = true, Colour = TsSurface.HueFace(family), name = "marks-bar-down" }) { name = "marks-bar-beside" };
            beside.Add(new TsText("A strong bar beside its words", "body"));
            return Sheet("opt-divider", "Divider", beside, new TsDivider(TsDivider.Track) { Strong = true, Colour = TsSurface.HueFace(family), name = "marks-bar-across" });
        }

        // Chevron and disc picks on the Disc states page (App tab › Elements: chevron-accent, chevron-cta; icon-button sizes, no decision yet)
        public static TsChevron ChevronLine(string direction, ButtonStateRule.ChevronLine line) => new TsChevron(direction) { Line = line };

        public static TsIconButton SizedDisc(string icon, string size) => new TsIconButton(icon, size: size) { Named = true, Label = size.ToUpperInvariant() };

        // Marks (U-CL K5; default: the kit's progress, dots and badge): clocks, listening, round and pill dots, the status dot
        // kinds, the badge forms; scrim is the picture the round dots sit over
        public static VisualElement Marks(VisualElement scrim)
        {
            VisualElement Cell(string under, VisualElement part)
            {
                var cell = new VisualElement();
                cell.AddToClassList("cg-cell");
                cell.Add(part);
                cell.Add(ComponentGalleryPages.Under(under));
                return cell;
            }
            var clocks = new TsProgress("bar", 0.35f) { name = "marks-clocks" };
            clocks.Clocks("1:05", "3:10");
            var over = new TsDots(4, 1, "round") { name = "marks-dots-scrim", OnScrim = true };
            over.AddToClassList("cg-marks-over");
            scrim.Add(over);
            var walls = Line(Cell("Wall", new TsStatusDot("wall") { name = "marks-wall-m" }), Cell("Wall s", new TsStatusDot("wall") { name = "marks-wall-s" }));
            var tones = Line();
            foreach (string f in TsStatusDot.Families) tones.Add(Cell(f, new TsStatusDot("family", f) { name = "marks-family-" + f }));
            var notices = Line();
            foreach (string t in TsStatusDot.NoticeTones) notices.Add(Cell(t, new TsStatusDot("notice", t) { name = "marks-notice-" + t }));
            return Sheet("opt-marks", "Marks",
                Line(Cell("Bar with clocks", clocks),
                    Cell("Listening", new TsProgress("bar", 0f) { Listening = true, name = "marks-listening" })),
                Line(Cell("Round", new TsDots(5, 2, "round") { name = "marks-dots-round" }), Cell("Pill, up to", new TsDots(6, 2, "round") { Pill = true, Upto = true, name = "marks-dots-pill" })),
                scrim, new TsText("Round dots over a picture", "caption"), walls, tones, notices,
                Line(Cell("Wall", new TsBadge("In place", "wall") { name = "marks-badge-wall" }), Cell("Strong", new TsBadge("now", "strong") { name = "marks-badge-strong" }),
                    Cell("Strong, tight", new TsBadge("now \u00b7 1700", "strong") { Tight = true, name = "marks-badge-tight" })));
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
