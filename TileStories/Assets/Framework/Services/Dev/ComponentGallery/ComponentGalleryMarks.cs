using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's Marks page: progress, dots, status dots and word pills, every shape, kind and form.
    // The App tab's marks (U-CL K5): TsProgress (bar, thin, segments, ring), TsDots, TsStatusDot (on an icon button), TsBadge's forms and
    // the kit parts that wear its pill geometry (recon, countdown, pointer), the time bar's touched name, the demo hand's path label.
    // Dev only.
    public static class ComponentGalleryMarks
    {
        public static VisualElement Build(Texture2D backdrop)
        {
            var page = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            page.AddToClassList("cg-page");
            page.Add(Section("Progress: bar, thin, segments, ring",
                Cell("Bar", new TsProgress("bar", 0.62f) { name = "marks-bar" }),
                Cell("Thin", new TsProgress("bar", 0.4f) { Thin = true, name = "marks-thin" }),
                Cell("Segments", new TsProgress(2, 4, "2 of 4") { name = "marks-segments" }),
                Line(Cell("Ring", new TsProgress("ring", 0.6f, "tour") { CountWords = "3 of 5", name = "marks-ring" }))));
            page.Add(Section("Dots",
                Cell("Steps", new TsDots(5, 2) { CountText = "3 of 5", name = "marks-dots" })));
            var statuses = Line();
            foreach (string s in TsStatusDot.Statuses)
            {
                var b = new TsIconButton("camera", "glass", "m") { name = "marks-status-" + s, Status = s };
                statuses.Add(Cell(s, b));
            }
            var family = new TsChip("Media", "filter", false) { name = "marks-chip-dot" };
            family.Dot(true, "ts-dot--media");
            var notice = new TsNotice("Getting the wall ready", "system", "info") { name = "marks-notice" };
            page.Add(Section("Status dots: on an icon button, a chip's family, a notice", statuses, Line(Cell("Family", family)), Cell("Notice", notice)));
            page.Add(Section("Word pills: the badge's forms",
                Line(Cell("Accent", new TsBadge("Verified")), Cell("Soft", new TsBadge("Draft", "soft")), Cell("Correct", new TsBadge("Right", "correct")), Cell("Count", new TsBadge("3", "dot"))),
                Line(Cell("Tag", new TsBadge("Then", "tag")), Cell("Glass tag", new TsBadge("3D", "tag") { Glass = true }), Cell("Soon", new TsBadge("Coming soon", "soon"))),
                Cell("Caption", new TsBadge("Caption: the words being said, wrapping on the ink plate.", "caption"))));
            page.Add(Section("Pills in the kit's parts: recon, countdown, pointer, the time bar's touched name, the demo hand's label",
                Recon(backdrop), Line(Cell("Countdown", Countdown())), Line(Cell("Pointer", new TsPointer("Next stop", "40 m") { Kind = 0, name = "marks-pointer" })),
                Cell("Time bar, a segment touched", TimeBar()), DemoLabel(backdrop), new TsText("Demo hand: the skipped middle", "caption")));
            page.Add(Options(backdrop));
            return page;
        }

        // The options U-CL K5 added: the bar's clocks, the listening line, round dots (a pill, up to the current one, over a picture),
        // the status dot's kinds (wall m / s / xs, family, notice), the badge's wall and strong forms, a tight badge
        private static VisualElement Options(Texture2D backdrop)
        {
            var clocks = new TsProgress("bar", 0.35f) { name = "marks-clocks" };
            clocks.Clocks("1:05", "3:10");
            var scrim = Picture(backdrop);
            var over = new TsDots(4, 1, "round") { name = "marks-dots-scrim", OnScrim = true };
            over.AddToClassList("cg-marks-over");
            scrim.Add(over);
            var walls = Line(Cell("Wall", new TsStatusDot("wall") { name = "marks-wall-m" }), Cell("Wall s", new TsStatusDot("wall") { Size = "s", name = "marks-wall-s" }),
                Cell("Wall xs", new TsStatusDot("wall") { Size = "xs", name = "marks-wall-xs" }));
            var tones = Line();
            foreach (string f in TsStatusDot.Families) tones.Add(Cell(f, new TsStatusDot("family", f) { name = "marks-family-" + f }));
            var notices = Line();
            foreach (string t in TsStatusDot.NoticeTones) notices.Add(Cell(t, new TsStatusDot("notice", t) { name = "marks-notice-" + t }));
            return Section("Options (U-CL K5): clocks, listening, round dots, status dot kinds, badge forms",
                Cell("Bar with clocks", clocks), Cell("Listening", new TsProgress("bar", 0f) { Listening = true, name = "marks-listening" }),
                Line(Cell("Round", new TsDots(5, 2, "round") { name = "marks-dots-round" }), Cell("Pill, up to", new TsDots(6, 2, "round") { Pill = true, Upto = true, name = "marks-dots-pill" })),
                scrim, new TsText("Round dots over a picture", "caption"), walls, tones, notices,
                Line(Cell("Wall", new TsBadge("In place", "wall") { name = "marks-badge-wall" }), Cell("Strong", new TsBadge("now", "strong") { name = "marks-badge-strong" }),
                    Cell("Strong, tight", new TsBadge("now · 1700", "strong") { Tight = true, name = "marks-badge-tight" })));
        }

        private static VisualElement Recon(Texture2D backdrop)
        {
            var shot = Picture(backdrop);
            shot.Add(new TsRecon("Reconstruction", "AI") { name = "marks-recon" });
            return shot;
        }

        private static VisualElement Countdown()
        {
            // - frozen at 3 of 8 s: the ring's arc and the words never move between prints
            var pill = new TsCountdownPill(8f) { name = "marks-countdown" };
            int reads = 0;
            pill.Clock = () => reads++ == 0 ? 0 : 3;
            pill.RegisterCallback<AttachToPanelEvent>(_ => pill.Start());
            return pill;
        }

        private static VisualElement TimeBar()
        {
            var bar = new TsProgress("time", 0f) { name = "marks-timebar" };
            bar.style.width = 320;
            bar.Show(new List<TsProgress.Span>
            {
                new TsProgress.Span(0f, 96f, false, 1f, "1 The square"),
                new TsProgress.Span(99f, 120f, true, 0.4f, "2 The tower"),
                new TsProgress.Span(222f, 98f, false, 0f, "3 The quake"),
            }, true);
            bar.ShowKnob(147f);
            bar.ShowTouched("2 The tower", 159f);
            return El("cg-marks-bar", bar);
        }

        private static VisualElement DemoLabel(Texture2D backdrop)
        {
            var shot = Picture(backdrop);
            var hand = new TsDemoHand { name = "marks-demo-hand" };
            shot.Add(hand);
            hand.Fade("Media › Gallery", 1f, false);
            return shot;
        }

        private static VisualElement Picture(Texture2D backdrop)
        {
            var shot = El("cg-shot");
            var pic = El("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            shot.Add(pic);
            return shot;
        }

        private static VisualElement El(string cls, params VisualElement[] kids)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) if (c != "") e.AddToClassList(c);
            foreach (var k in kids) e.Add(k);
            return e;
        }

        private static VisualElement Section(string title, params VisualElement[] kids)
        {
            var s = El("cg-section", new TsText(title, "eyebrow"));
            foreach (var k in kids) s.Add(k);
            return s;
        }

        private static VisualElement Line(params VisualElement[] kids) => El("cg-line", kids);

        private static VisualElement Cell(string under, VisualElement part) => El("cg-cell", part, new TsText(under, "caption"));
    }
}
