using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's Media controls page: U-MD2b's App tab pieces with demo data.
    // The md-10 head row (Segmented compact + the Field button) and the Field button's states; the md-22 open filters (the open Field
    // over an alone Sub-row: kinds, period keys and dots, the inner line); the Sub-row's well and period looks; the animated icons and
    // their frames, the to-screen / on-the-wall pair; the Countdown pill mid-count and its still form; the Celebration's two looks and
    // the still one at half time on a frozen driver. Dev only (the gallery is the client until U-MD4b).
    public static class ComponentGalleryMediaControls
    {
        public const string Dot = " \u00b7 ";
        public static readonly IReadOnlyList<double> CelebrateFrames = new[] { 0, 0.5, 1 };

        public static VisualElement Build(Texture2D backdrop)
        {
            var page = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            page.AddToClassList("cg-page");
            page.Add(Section("md-10: the head row, compact (on the kit's glass panel)", Plate(Head("Grid", "Timeline", "All" + Dot + "12", Dot + "all time" + Dot + "story", "md10-media")),
                Plate(Head3()), Plate(Head("List", "Timeline", "All" + Dot + "5", Dot + "the wall around it", "md10-animate"))));
            page.Add(Section("Field button: normal, pressed, chosen, open",
                Line(Cell("Normal", Field("field-normal", false, false, false)), Cell("Pressed", Field("field-pressed", true, false, false))),
                Line(Cell("Chosen", Field("field-chosen", false, true, false)), Cell("Open", Field("field-open", false, false, true))),
                Line(Cell("Regular size", new TsField("button") { name = "field-regular", Lead = "Any time" })),
                Line(Cell("Too long: the words fade under the icon", El("cg-narrow", Field("field-fading", false, false, false))))));
            page.Add(Section("md-22: the filters open", Open()));
            page.Add(Section("Sub-row: the well's looks", Line(Well("raised"), Well("sunk"), Well("glow"))));
            page.Add(Section("Sub-row: the period keys' looks", Keys("raised"), Keys("glow_underline"), Keys("outline")));
            page.Add(Section("Animated icons (MD-341, 626) and the to-screen pair (MD-625)", Icons()));
            page.Add(Section("Countdown pill (MD-241)", Line(Cell("At 3 of 8 s", Pill("pill-running", false)), Cell("Reduce Motion: the number", Pill("pill-still", true)))));
            page.Add(Section("Celebration (MD-144, 624): gold seal, confetti pop, still", Celebrations()));
            return page;
        }

        internal static VisualElement Head(string a, string b, string lead, string rest, string name)
        {
            var seg = new TsSegmented(new[] { a, b }, 0, "auto") { Size = "compact", name = name + "-seg" };
            var field = new TsField("button") { Lead = lead, Rest = rest, Size = "compact", name = name + "-field" };
            return El("cg-md-head", seg, field);
        }

        // A head row shown alone: on the kit's glass panel, as the dock's row stands on its glass (KIT-30: no plate of the gallery's own)
        private static TsPanel Plate(VisualElement row)
        {
            var plate = new TsPanel("glass");
            plate.AddToClassList("cg-md-plate");
            plate.Add(row);
            return plate;
        }

        internal static VisualElement Head3()
        {
            var seg = new TsSegmented(new[] { "Wall", "Pictures", "3D" }, new[] { 3, 4, 1 }, 0, "auto") { Size = "compact", name = "md10-wall-seg" };
            var field = new TsField("button") { Lead = "Any time", Size = "compact", name = "md10-wall-field" };
            return El("cg-md-head", seg, field);
        }

        private static TsField Field(string name, bool pressed, bool chosen, bool open)
        {
            var f = new TsField("button") { name = name, Lead = "All" + Dot + "12", Rest = Dot + "all time" + Dot + "story", Size = "compact", Chosen = chosen, Open = open };
            f.ShowPressed = pressed;
            return f;
        }

        private static VisualElement Open()
        {
            var head = El("cg-md-head", new TsSegmented(new[] { "Grid", "Timeline" }, 0, "auto") { Size = "compact" },
                new TsField("button") { name = "md22-field", Lead = "All" + Dot + "12", Size = "compact", Open = true });
            var sub = new SubRowView { Alone = true, Shown = true, Head = true, name = "md22-subrow" };
            foreach (var (words, icon) in new[] { ("All", "grid"), ("3D", "model3d"), ("360\u00b0", "compass"), ("Animations", "animate"), ("Then & now", "compare"), ("Photos", "image") })
                sub.AddKind(words, UiIcons.Of(icon) != "" ? icon : "sparkles");
            sub.ChosenKind = 0;
            sub.Kinds[3].Cta = true;
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE", "MODERN" }) sub.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1700", "1755", "1800", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 2;
            sub.MomentDot = 2;
            var inner = sub.AddInner("1 NOVEMBER 1755" + Dot + "4");
            inner.Add(Line(new TsText("9:40", "caption"), new TsText("10:00", "caption"), new TsText("11:00", "caption"), new TsText("2 Nov", "caption")));
            var panel = new TsPanel("glass") { name = "md22-panel" };
            panel.AddToClassList("cg-md-panel");
            panel.Add(head);
            panel.Add(sub);
            return panel;
        }

        private static VisualElement Well(string look)
        {
            var sub = new SubRowView { Alone = true, Shown = true, WellLook = look, name = "well-" + look };
            sub.AddKind("All", "grid");
            sub.AddKind("360\u00b0", "compass");
            foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenDot = 1;
            return Cell(look, sub);
        }

        private static VisualElement Keys(string look)
        {
            var sub = new SubRowView { Alone = true, Shown = true, PeriodLook = look, name = "period-" + look };
            foreach (string era in new[] { "MEDIEVAL", "THE PALACE", "POMBALINE" }) sub.AddPeriodKey(era);
            foreach (string year in new[] { "1128", "1755", "Today" }) sub.AddPeriodDot(year);
            sub.ChosenKey = 1;
            sub.ChosenDot = 1;
            sub.MomentDot = 1;
            return Cell(look, sub);
        }

        private static VisualElement Icons()
        {
            var moving = Line();
            foreach (var (glyph, words) in new[] { ("animate", "Animate"), ("compose", "Compose"), ("onWall", "On the wall") })
            {
                var b = new TsIconButton(glyph, "glass", "m") { Label = words, name = "animated-" + glyph };
                b.Animate(glyph);
                moving.Add(b);
            }
            var frames = El("cg-icons");
            foreach (string glyph in new[] { "animate", "onWall", "compose" })
                for (int i = 0; i < AnimatedIconRule.Animate.Frames; i++) frames.Add(new TsIcon(glyph + "_" + i));
            var pair = Line(Cell("To the screen", new TsIcon("toScreen") { name = "to-screen" }), Cell("On the wall", new TsIcon("onWall")));
            return El("", moving, frames, pair);
        }

        private static VisualElement Pill(string name, bool still)
        {
            var host = El(still ? "ts-motion-reduced" : "");
            var pill = new TsCountdownPill(8f) { name = name };
            host.Add(pill);
            int reads = 0;
            pill.Clock = () => reads++ == 0 ? 0 : 3;
            pill.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                pill.Start();
            });
            return host;
        }

        private static VisualElement Celebrations()
        {
            var all = El("");
            foreach (string look in new[] { ConfettiRule.GoldSeal, ConfettiRule.ConfettiPop })
            {
                var line = Line();
                foreach (double t in CelebrateFrames) line.Add(Cell(look + " " + t.ToString("0.0"), Stage(look, t, false)));
                all.Add(line);
            }
            all.Add(Line(Cell("still", Stage(ConfettiRule.GoldSeal, 0.5, true))));
            return all;
        }

        private static VisualElement Stage(string look, double t, bool still)
        {
            var stage = El("cg-fx-stage" + (still ? " ts-motion-reduced" : ""));
            var subject = El(ComponentGalleryEffects.SubjectClass);
            stage.Add(subject);
            bool played = false;
            subject.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (played || float.IsNaN(subject.layout.width) || subject.layout.width <= 0) return;
                played = true;
                double now = 0;
                var driver = new UiEffectDriver(() => now, false);
                var keep = UiEffects.Driver;
                UiEffects.Driver = driver;
                EffectHandle h;
                try
                {
                    h = UiEffects.Play(subject, EffectRoles.Celebrate, look, floor: still ? EffectForm.Still : (EffectForm?)null);
                }
                finally
                {
                    UiEffects.Driver = keep;
                }
                if (h == null || !h.Playing) return;
                now = Mathf.Min((float)t, 0.999f) * h.DurationS;
                driver.Tick();
            });
            return stage;
        }

        private static VisualElement El(string cls, params VisualElement[] kids)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) if (c != "") e.AddToClassList(c);
            foreach (var k in kids) e.Add(k);
            return e;
        }

        private static VisualElement Section(string title, params VisualElement[] kids) => ComponentGalleryPages.Section(title, kids);

        private static VisualElement Line(params VisualElement[] kids) => El("cg-line", kids);

        private static VisualElement Cell(string under, VisualElement part) => El("cg-cell", part, new TsText(under, "caption"));
    }
}
