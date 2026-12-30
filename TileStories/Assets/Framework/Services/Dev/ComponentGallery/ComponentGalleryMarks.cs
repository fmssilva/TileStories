// The ComponentGallery's Marks pages: progress, dots, status dots and word pills;
// the card's marks (U-CL-CARD-3): rings, fact rows, the reading light (held still), the wash's starts and tones, block, talk, stories and place parts.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryMarks
    {
        // data, not look: the sample section's family as an author gives it; the bar is painted in that family's token, as the card does
        public const string SampleFamily = "about";

        public static VisualElement Build(Texture2D backdrop)
        {
            var page = ComponentGalleryPages.Page(backdrop);
            page.Add(Section("Progress: bar, segments",
                Cell("Bar", new TsProgress("bar", 0.62f) { name = "marks-bar" }),
                Cell("Segments", new TsProgress(2, 4) { name = "marks-segments" })));
            page.Add(Section("Dots",
                Cell("Steps", new TsDots(5, 2) { CountText = "3 of 5", name = "marks-dots" })));
            var statuses = Line();
            foreach (string s in TsStatusDot.Statuses)
            {
                var b = new TsIconButton("camera") { name = "marks-status-" + s, Status = s };
                statuses.Add(Cell(s, b));
            }
            var family = new TsChip("Media", "filter", false) { name = "marks-chip-dot" };
            family.Dot(true, "ts-dot--media");
            var notice = new TsNotice("Getting the wall ready", "system", "info") { name = "marks-notice" };
            page.Add(Section("Status dots: on an icon button, a chip's family, a notice", statuses, Line(Cell("Family", family)), Cell("Notice", notice)));
            page.Add(Section("Word pills: the badge's forms",
                Line(Cell("Tag", new TsBadge("Then", "tag")), Cell("Soon", new TsBadge("Coming soon", "soon"))),
                Cell("Caption", new TsBadge("Caption: the words being said, wrapping on the ink plate.", "caption"))));
            page.Add(Section("Pills in the kit's parts: the time bar's touched name, the demo hand's label",
                Cell("Time bar, a segment touched", TimeBar()), DemoLabel(backdrop), new TsText("Demo hand: the skipped middle", "caption")));
            page.Add(ComponentGalleryOptions.Marks(Picture(backdrop)));
            page.Add(ComponentGalleryOptions.Badges());
            return page;
        }

        public static VisualElement Card(Texture2D backdrop)
        {
            var page = ComponentGalleryPages.Page(backdrop);
            page.Add(Rings());
            page.Add(Section("Fact rows: the value at the end; a long value drops under its words (DC-306)", Facts()));
            page.Add(Section("Reading light: the block being read lights its rim, in its family's colour (C12)", Reading()));
            page.Add(Section("Wash (U-CL-CARD-3-D2): a part's ground in its family's colour; the starts plain, bands, fade, wave, tiles; the tones family, accent, neutral", Washes()));
            page.Add(Blocks());
            page.Add(Talk());
            page.Add(Places());
            page.Add(TypeSizes());
            page.Add(ReadingLists());
            page.Add(ComponentGalleryOptions.StrongBars(SampleFamily));
            return page;
        }

        private static VisualElement Blocks()
        {
            var grid = new TsGrid(2) { name = "marks-grid" };
            var lined = new TsGrid(2, true) { name = "marks-grid-lined" };
            foreach (var (words, value) in new[] { ("Built", "1500s"), ("Lost", "1755"), ("Tiles", "12 000"), ("Rooms", "40") })
            {
                grid.Put(Pair(words, value, "stat"));
                lined.Put(Pair(words, value, "heading"));
            }
            var steps = new VisualElement { name = "marks-steps" };
            for (int i = 1; i <= 3; i++)
            {
                var step = new TsBeside(new TsBadge(i.ToString(), "count")) { Rail = i < 3, name = "marks-step-" + i };
                step.Add(new TsText("Step " + i, "heading"));
                step.Add(new TsText("What was done, in a line or two.", "body"));
                steps.Add(step);
            }
            var ring = new TsBeside(new TsRingMark(RingMarkRule.DashLong) { Tone = "1" }, true) { name = "marks-beside-ring" };
            ring.Add(new TsText("Condition", "caption") { Quiet = true });
            ring.Add(new TsText("Partial Damage", "heading"));
            var tilted = new TsPanel() { Tilted = true, name = "marks-panel-tilted" };
            tilted.Add(new TsText("A postcard: the panel a little askew.", "body"));
            ColorUtility.TryParseHtmlString("#1F3F8F", out var cobalt);
            var sample = new TsBeside(new TsStatusDot("sample") { Sample = cobalt, name = "marks-sample" }, true);
            sample.Add(new TsText("Cobalt blue", "label"));
            var events = Line(Cell("Event", new TsStatusDot("event")), Cell("Marked", new TsStatusDot("event") { Marked = true, name = "marks-event-marked" }),
                Cell("Now", new TsStatusDot("event") { On = true }));
            return Section("Block parts (U-CL-CARD-3): grid, lined grid, steps on a rail, beside a ring, tilted panel, sample, marked event",
                Cell("Grid, 2 columns", grid), Cell("Lined grid", lined), Cell("Count badges on a rail", steps), Cell("Beside, centred", ring),
                Cell("Tilted panel", tilted), Cell("Sample", sample), events);
        }

        private static VisualElement Places()
        {
            var hug = new VisualElement { name = "marks-button-hug" };
            hug.Add(new TsButton("Show me where it is") { Act = TsButton.SecondaryAct, Icon = TsIcons.OnTheWall, Hug = true });
            hug.Add(new TsText("Point the camera at the wall first, then place it.", "caption") { Quiet = true, Below = true });
            var axis = new TsAxis { name = "marks-axis" };
            axis.Place(new TsStatusDot("point") { name = "marks-axis-point" }, 0.1f);
            axis.Place(new TsStatusDot("point"), 0.8f);
            axis.Place(new TsStatusDot("status") { Status = "off" }, 0.6f);
            axis.Place(new TsStatusDot("point") { On = true, name = "marks-axis-here" }, 0.4f);
            var row = new TsListRow("The siege") { name = "marks-row-mark", Trailing = new TsText("3 min", "caption") { Quiet = true } };
            var read = new TsStatusDot("stop") { On = true };
            read.Add(new TsIcon(TsIcons.Check));
            row.Mark = read;
            return Section("Place parts (U-CL-CARD-3 B3a): a hugging button with a note below, an axis of points, a row with a leading mark",
                Cell("Button, hug + text below", hug), Cell("Axis", axis), Cell("Row with mark (a stop holding a tick)", row));
        }

        private static VisualElement Talk()
        {
            var person = new TsBeside(new TsAvatarButton() { Minor = true, Initials = "A", focusable = false, name = "marks-initials" });
            person.Add(new TsText("Afonso Henriques", "heading"));
            person.Add(new TsText("First king of Portugal", "caption") { Quiet = true });
            var sides = new TsGrid(2) { Centred = true, name = "marks-grid-centred" };
            sides.Put(new VisualElement()).Add(new TsText("St George's Castle", "label"));
            sides.Put(new VisualElement()).Add(new TsText("Castle Keep", "label"));
            var thread = new VisualElement { name = "marks-thread" };
            thread.AddToClassList(TsBubble.ThreadClass);
            thread.Add(new TsBubble("Welcome to the castle.", "none", "The stonemason") { Plain = true });
            thread.Add(new TsBubble("No, tell me", "none", "You") { Mine = true });
            var verdict = new TsChoice("list") { name = "marks-choice-verdict" };
            verdict.AddOption("1095");
            verdict.AddOption("1147");
            verdict.AddOption("1255");
            verdict.Verdict(1, 0);
            var pager = new TsPager { name = "marks-pager" };
            pager.Previous.Words = "Previous";
            pager.Next.Words = "Next";
            pager.Put(new TsText("Chapter one: the siege.", "body"));
            pager.Put(new TsText("Chapter two: a royal palace, a longer page that sets the pager's height for both.", "body"));
            pager.Show(0);
            var foot = new VisualElement { name = "marks-page-links" };
            foot.AddToClassList("cg-row--gap");
            foot.AddToClassList("cg-wide"); // two growing cards: the row takes the column's width, as the card's page foot does
            foot.style.flexDirection = FlexDirection.Row;
            var before = new TsPageLink(false) { name = "marks-page-link-previous" };
            before.Show("Previous", "The keep");
            var after = new TsPageLink(true) { name = "marks-page-link-next" };
            after.Show("Next", "The royal palace, a longer name that wraps");
            foot.Add(before);
            foot.Add(after);
            var column = new TsGrid(1) { Spaced = true, name = "marks-grid-spaced" };
            var stamp = column.Put(new TsRingMark(RingMarkRule.Solid));
            stamp.Add(new TsIcon(TsIcons.Rating));
            column.Put(new TsButton("Add to my story"));
            column.Put(new TsProgress("bar", 0.5f));
            return Section("Talk and stories parts (U-CL-CARD-3 B2): initials, centred grid, a plain thread, a choice's verdict, a pager, page links, a spaced column with a held ring icon",
                Cell("Initials", person), Cell("Grid, centred", sides), Cell("Thread: plain and mine", thread), Cell("Verdict: right and wrong", verdict),
                Cell("Pager", pager), Cell("Page links: previous, next (End)", foot), Cell("Grid, spaced (one column)", column));
        }

        private static VisualElement ReadingLists()
        {
            var section = Section("Reading lists (U-CL-CARD-3 E2b): TsList Marker bullet and number (the strong bars: Options below)");
            section.name = "marks-reading-lists";
            string[] words = { "The library of the palace", "A royal opera house, opened eight months before the end, and its stage", "The archive" };
            foreach (string marker in new[] { "bullet", "number" })
            {
                var list = new TsList { Marker = marker, name = "marks-list-" + marker };
                for (int i = 0; i < words.Length; i++)
                {
                    var point = new TsListPoint();
                    point.Show(i + 1, words[i]);
                    list.Add(point);
                }
                section.Add(list);
            }
            return section;
        }

        private static VisualElement TypeSizes()
        {
            var section = Section("Type sizes (U-CL-CARD-3 E2a): each story role at s, m, l (a story row's Size)");
            section.name = "marks-type-sizes";
            foreach (string role in new[] { "title", "heading", "eyebrow", "lede", "body", "quote" })
            {
                var line = Line();
                foreach (string size in new[] { "s", "m", "l" })
                    line.Add(new TsText(role + " " + size, role) { Size = size, name = "marks-type-" + role + "-" + size }); // the line (cg-line) spaces its words by token
                section.Add(line);
            }
            return section;
        }

        private static VisualElement Pair(string words, string value, string role)
        {
            var cell = new VisualElement();
            cell.Add(new TsText(words, "caption") { Quiet = true });
            cell.Add(new TsText(value, role));
            return cell;
        }

        private static VisualElement Rings()
        {
            var lines = Line();
            for (int i = 0; i < RingMarkRule.Lines.Length; i++)
                lines.Add(Cell(RingMarkRule.Lines[i], new TsRingMark(RingMarkRule.Lines[i]) { Tone = TsRingMark.Tones[i], name = "marks-ring-" + RingMarkRule.Lines[i] }));
            var small = Line();
            foreach (string line in RingMarkRule.Lines) small.Add(Cell("s", new TsRingMark(line) { Tone = "2", name = "marks-ring-s-" + line }));
            var plain = Line(Cell("No tone: ink", new TsRingMark(RingMarkRule.DashMedium) { name = "marks-ring-ink" }));
            return Section("Ring marks (C31): solid, dashed, dotted; m and s; the status tones", lines, small, plain);
        }

        private static VisualElement Facts()
        {
            var list = new TsList { name = "marks-facts" };
            list.Add(new TsListRow("Royal home for") { Value = "About 250 years", name = "marks-fact-short" });
            list.Add(new TsListRow("Lost") { Value = "1 November 1755", name = "marks-fact-date" });
            list.Add(new TsListRow("Built for") { Value = "King Manuel I and the court that followed him to the river", name = "marks-fact-long" });
            var bare = new TsList { name = "marks-facts-bare" };
            bare.Add(new TsListRow("Style") { Bare = true, Value = "Medieval fortress", name = "marks-fact-bare" });
            bare.Add(new TsListRow("Access") { Bare = true, Value = "On foot, tram 28 nearby" });
            var both = new VisualElement();
            both.Add(list);
            both.Add(new TsText("Bare: no hairline between rows", "caption") { Quiet = true });
            both.Add(bare);
            return both;
        }

        private static VisualElement Reading()
        {
            var column = new VisualElement { name = "marks-reading" };
            var light = TsLight.Of(column);
            light.Clock = () => 0f;
            var reading = new TsReadingLight(light);
            string[] families = { "about", "stories", "media" };
            foreach (string family in families)
            {
                var panel = new TsPanel() { name = "marks-reading-" + family };
                panel.Add(new TsText(family, "eyebrow"));
                panel.Add(new TsText("A block the visitor is reading.", "body"));
                column.Add(Cell(family == "stories" ? "being read" : "", panel));
            }
            column.RegisterCallback<GeometryChangedEvent>(_ => reading.Light(column.Q<TsPanel>("marks-reading-stories"), 0, "stories"));
            return column;
        }

        private static VisualElement Washes()
        {
            var column = new VisualElement { name = "marks-wash" };
            var starts = Line();
            foreach (string start in LookKit.WashRule.Starts) starts.Add(Cell(start, Wash(start, "about", TsWash.FamilyTone)));
            var tones = Line();
            foreach (string tone in TsWash.Tones) tones.Add(Cell(tone, Wash(LookKit.WashRule.Tiles, "stories", tone)));
            var families = Line();
            foreach (string family in new[] { "about", "stories", "media", "play", "visit" }) families.Add(Cell(family, Wash(LookKit.WashRule.Wave, family, TsWash.FamilyTone)));
            column.Add(starts);
            column.Add(tones);
            column.Add(families);
            return column;
        }

        private static VisualElement Wash(string start, string family, string tone)
        {
            var paper = El("cg-wash");
            paper.name = "marks-wash-" + start + "-" + family + "-" + tone;
            paper.AddToClassList(TsSheet.PaperClass);
            // the card's own open-section builder, mounted as SectionSheets mounts it; its amount and depth are the card's section data defaults
            var open = new TileStories.Card.OpenSectionView(paper);
            open.Eyebrow.AddToClassList("cg-wash__eyebrow");
            open.Rule.AddToClassList("cg-wash__mark");
            paper.Add(open.Ground);
            paper.Add(open.Edge);
            paper.Add(open.Eyebrow);
            var words = new TsText("A section the visitor reads.", "body");
            words.AddToClassList("cg-wash__body");
            paper.Add(words);
            var data = new TileStories.Data.CardSectionSettings { start = start, colour = ColourOf(tone), motion = TileStories.Data.CardOptions.SectionMotionStill };
            open.Show(TileStories.Card.SectionStyleRule.Of(data, 0, 0, null), 1, family, family, null, true);
            open.InkLabels(new VisualElement[0]); // its eyebrow in the family's words colour, as SectionSheets inks it
            return paper;
        }

        private static string ColourOf(string tone) =>
            tone == TsTones.Accent ? TileStories.Data.CardOptions.SectionColourAccent
            : tone == TsTones.Neutral ? TileStories.Data.CardOptions.SectionColourNeutral : TileStories.Data.CardOptions.SectionColourGroup;

        private static VisualElement TimeBar()
        {
            var bar = new TsProgress("time", 0f) { name = "marks-timebar" };
            bar.Show(new List<TsProgress.Span>
            {
                new TsProgress.Span(0f, 96f, false, 1f, "1 The square"),
                new TsProgress.Span(99f, 120f, true, 0.4f, "2 The tower"),
                new TsProgress.Span(222f, 98f, false, 0f, "3 The quake"),
            }, true);
            bar.ShowKnob(147f);
            bar.ShowTouched("2 The tower", 159f);
            var played = new TsProgress("time", 0f) { name = "marks-timebar-played" };
            played.ShowPlayed(0.4f);
            return El("cg-marks-bar", bar, new TsText("Played: one line, a knob, press or drag to seek", "caption"), played);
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
            shot.Add(ComponentGalleryHelpers.Wall(backdrop));
            return shot;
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

        private static VisualElement Cell(string under, VisualElement part) => El("cg-cell", part, ComponentGalleryPages.Under(under));
    }
}
