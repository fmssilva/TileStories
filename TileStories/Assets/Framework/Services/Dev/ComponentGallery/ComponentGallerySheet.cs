// The ComponentGallery's Sheet page: the dock and sheet demos.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGallerySheet
    {
        public const float StageCm = 8f, FreeCm = 3.6f;
        private const string Dot = ComponentGalleryMediaControls.Dot;

        public static VisualElement Build(Texture2D backdrop)
        {
            var page = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            page.AddToClassList("cg-page");
            page.AddToClassList("cg-sheet-page");
            page.Add(Section("md-10: the dock's head is the Top bar In panel, the filters' line held (Media), at half",
                Dock(backdrop, "sheet-media", DockHead.FilterRow, StageCm / 2f, MediaLine("sheet-media"), d => d.Add(Line(Shot(backdrop), Shot(backdrop))))));
            page.Add(Section("U-KIT-DOCKHEAD: the filters open, held under line A; the dock rose to Half",
                Dock(backdrop, "sheet-open", DockHead.FilterRow, FreeCm, MediaLine("sheet-open"), d =>
                {
                    d.Add(Line(Shot(backdrop), Shot(backdrop)));
                    d.Panel(Filters("sheet-open"));
                })));
            page.Add(Section("The low dock: the same band, the strip's line",
                Dock(backdrop, "sheet-low", DockHead.FilterRow, 0f, StripLine(), d => d.Add(Line(Shot(backdrop), Shot(backdrop), Shot(backdrop))))));
            page.Add(Section("md-10: the filters (Animate), list rows with their end discs (MD-393)",
                Dock(backdrop, "sheet-animate", DockHead.FilterRow, StageCm / 2f, ComponentGalleryMediaControls.Head3(), d =>
                {
                    d.Add(Row(backdrop, "The earthquake", "the whole wall" + Dot + "1 Nov 1755" + Dot + "0:40", "row-1"));
                    d.Add(Row(backdrop, "The city rises again", "the wall around it" + Dot + "1756-1775" + Dot + "0:30", "row-2"));
                })));
            page.Add(Section("The page's controls and the 3 pt progress edge (MD-266, 267)",
                Dock(backdrop, "sheet-controls", DockHead.PageControls, FreeCm, Controls(), d =>
                {
                    d.SetLine(DockHead.FilterRow, ComponentGalleryMediaControls.Head3());
                    d.Progress = 0.35f;
                    d.Add(new TsText("The palace stood by the river for 250 years.", "body"));
                })));
            page.Add(Section("No row: the content 16 pt from the top",
                Dock(backdrop, "sheet-none", DockHead.None, FreeCm, null, d => d.Add(new TsText("The palace stood by the river for 250 years.", "body")))));
            page.Add(Section("Peek 3 cm (MD-164)",
                Dock(backdrop, "sheet-peek", DockHead.FilterRow, 0f, ComponentGalleryMediaControls.Head3(), _ => { })));
            page.Add(Section("Fit: the sheet as tall as its content (U-CL K3b)", Classic(backdrop, "sheet-fit", s => s.Fit = true)));
            page.Add(Section("Side: the whole height at the right; its client sizes the layer (U-CL K3b)", Classic(backdrop, "sheet-side", s =>
            {
                s.Side = true;
                s.style.left = new Length(40, LengthUnit.Percent);
            })));
            page.Add(Section("Stops form (U-CL-CARD-SHEET, the card): the client's content on Peek, Half and Full; drag the head, it springs to a stop",
                Stops(backdrop, "sheet-stops", s => s.Rest(SheetStopRule.Stop.Half))));
            page.Add(Section("PeekFrom: Peek ends at the client's head foot; HalfRatio 0.4: Half at 40 % of the room",
                Stops(backdrop, "sheet-stops-peek", s => { s.HalfRatio = 0.4f; s.Rest(SheetStopRule.Stop.Peek); })));
            page.Add(Section("TopGap: Full leaves the client's gap above it",
                Stops(backdrop, "sheet-stops-full", s => { s.TopGap = () => DockHeightRule.ToPt(1f); s.Rest(SheetStopRule.Stop.Full); })));
            page.Add(Section("OneStop + Side: held sideways, Half is Full, at the right",
                Stops(backdrop, "sheet-stops-side", s =>
                {
                    s.OneStop = true;
                    s.Side = true;
                    s.style.left = new Length(40, LengthUnit.Percent);
                    s.Rest(SheetStopRule.Stop.Half);
                })));
            page.Add(Section("GrabZone: only the areas the client names drag (here the head line); Paper off: the switch its client's paper keys on (a page over the wall)",
                Stops(backdrop, "sheet-stops-clear", s => { s.Paper = false; s.Rest(SheetStopRule.Stop.Half); })));
            page.Add(Section("TsScroll.GlidePage (U-CL-CARD-MOTION): a paged scroll turns to the next page and lands; left Full, right Reduced (lands at once)",
                Paged(backdrop, "sheet-paged", false), Paged(backdrop, "sheet-paged-reduced", true)));
            page.Add(Section("Sheet page on the screen: the head, the row flush under it, the content", SheetPage(backdrop, PagePlace.Screen)));
            page.Add(Section("Sheet page in the world: the head on top, the dock at the foot", SheetPage(backdrop, PagePlace.World)));
            return page;
        }

        private static VisualElement Paged(Texture2D backdrop, string name, bool reduced)
        {
            var stage = Stage(backdrop, name + "-stage");
            if (reduced) stage.AddToClassList(UiMotion.ReducedClass);
            var scroll = new TsScroll { name = name };
            scroll.AddToClassList(TsSheet.PaperClass);
            scroll.style.position = Position.Absolute;
            scroll.style.left = 0f;
            scroll.style.right = 0f;
            scroll.style.top = 0f;
            scroll.style.bottom = 0f;
            foreach (var (words, line) in new[] { ("About", "The palace by the river"), ("Stories", "The great earthquake") })
                scroll.Add(new TsListRow(words, line, "book") { Trailing = new TsIcon(TsIcons.Forward) });
            stage.Add(scroll);
            int page = 0;
            scroll.schedule.Execute(() =>
            {
                if (scroll.panel == null) return;
                float width = scroll.layout.width;
                float to = page == 0 ? -width : 0f;
                page = 1 - page;
                TsScroll.GlidePage(scroll, page == 1 ? 0f : -width, to, x => scroll.style.translate = new Translate(x, 0f));
            }).Every(2400);
            return stage;
        }

        private static VisualElement Classic(Texture2D backdrop, string name, System.Action<TsSheet> set)
        {
            var stage = Stage(backdrop, name + "-stage");
            var sheet = new TsSheet("Ribeira Palace", "Royal" + Dot + "lost in 1755") { name = name };
            sheet.Add(new TsListRow("Stories", "", "chat") { Trailing = new TsIcon(TsIcons.Forward) });
            sheet.Add(new TsListRow("Tours", "", "tour") { Trailing = new TsIcon(TsIcons.Forward) });
            set(sheet);
            stage.Add(sheet);
            return stage;
        }

        private static VisualElement Stops(Texture2D backdrop, string name, System.Action<TsSheet> set)
        {
            var stage = Stage(backdrop, name + "-stage");
            var sheet = new TsSheet(TsSheet.Form.Stops) { name = name };
            var head = new TsListRow("Ribeira Palace", "Royal" + Dot + "lost in 1755") { name = name + "-head", Bare = true };
            sheet.Surface.Add(head);
            var scroll = new TsScroll { name = name + "-scroll" };
            scroll.AddToClassList(TsSheet.PaperClass);
            scroll.Add(new TsListRow("Stories", "", "chat") { Trailing = new TsIcon(TsIcons.Forward) });
            scroll.Add(new TsListRow("Tours", "", "tour") { Trailing = new TsIcon(TsIcons.Forward) });
            sheet.Surface.Add(scroll);
            sheet.PeekFrom = () => head.layout.yMax;
            sheet.GrabZone(head);
            stage.Add(sheet);
            set(sheet);
            return stage;
        }

        private static VisualElement Dock(Texture2D backdrop, string name, DockHead head, float cm, VisualElement line, System.Action<TsSheet> fill)
        {
            var stage = Stage(backdrop, name + "-stage");
            var dock = new TsSheet(true) { name = name, BlockCm = _ => cm };
            dock.Seat(null, line, head);
            stage.Add(dock);
            dock.Open("demo");
            fill(dock);
            return stage;
        }

        internal static VisualElement MediaLine(string name) =>
            ComponentGalleryMediaControls.Head("Grid", "Timeline", "All" + Dot + "13", "", name);

        private static VisualElement StripLine() =>
            new TsListRow { name = "sheet-low-row", Bare = true, WallDot = true, Words = "13 media" + Dot + "3 on the wall", Trailing = new TsIconButton(TsIcons.Filter, "glass", "m") { name = "sheet-low-filter" } };

        internal static TsFilterPanel Filters(string name)
        {
            var panel = new TsFilterPanel("") { name = name + "-panel", Titled = false };
            panel.SetHead();
            var kinds = new TsChipRow { name = name + "-kinds" };
            kinds.Add(new TsChip("All", "filter", true));
            foreach (string kind in new[] { "3D", "360\u00b0", "Animations", "Then & now" }) kinds.Add(new TsChip(kind));
            var eras = new TsChipRow { name = name + "-eras" };
            foreach (string era in new[] { "Manueline", "Philippine", "Baroque", "Pombaline" }) eras.Add(new TsChip(era));
            var body = new VisualElement();
            body.Add(kinds);
            body.Add(eras);
            panel.SetBody(body);
            panel.SetFoot(null, "13 shown");
            return panel;
        }

        private static VisualElement SheetPage(Texture2D backdrop, PagePlace place)
        {
            var stage = Stage(backdrop, "sheet-page-" + place.ToString().ToLowerInvariant());
            var view = new PageView(stage, "sheet-page", "sheet-page-content", true);
            view.Open(null, null, "");
            view.Bar.SetTitle("Animate");
            view.Bar.SetDiscs("m");
            view.HeadRow.Add(ComponentGalleryMediaControls.Head3());
            view.Page.Add(Row(backdrop, "The earthquake", "the whole wall" + Dot + "1 Nov 1755" + Dot + "0:40", "page-row-1"));
            view.Page.Add(Row(backdrop, "The city rises again", "the wall around it" + Dot + "1756-1775" + Dot + "0:30", "page-row-2"));
            view.SetPlace(place);
            if (place == PagePlace.World)
            {
                view.Dock.BlockCm = _ => StageCm / 2f;
                view.Dock.Open("demo");
            }
            return stage;
        }

        private static VisualElement Controls()
        {
            var left = Line(new TsIconButton(TsIcons.Pause, "glass", "s") { name = "ctl-pause" }, new TsIconButton(TsIcons.Stop, "glass", "s") { name = "ctl-stop" });
            var row = new VisualElement { name = "ctl-row" };
            row.AddToClassList("cg-sheet-controls");
            row.Add(left);
            row.Add(new TsText("Read along" + Dot + "1 of 4", "caption") { name = "ctl-words" });
            return row;
        }

        private static TsListRow Row(Texture2D backdrop, string words, string line, string name) =>
            new TsListRow(words, line) { name = name, Picture = backdrop, Trailing = new TsIconButton(TsIcons.Play, "glass", "m") { name = name + "-play" } };

        private static VisualElement Stage(Texture2D backdrop, string name)
        {
            var stage = new VisualElement { name = name };
            stage.AddToClassList("cg-sheet-stage");
            stage.style.height = DockHeightRule.ToPt(StageCm);
            var pic = new VisualElement();
            pic.AddToClassList("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            stage.Add(pic);
            return stage;
        }

        private static VisualElement Shot(Texture2D backdrop)
        {
            var shot = new VisualElement();
            shot.AddToClassList("cg-sheet-shot");
            var pic = new VisualElement();
            pic.AddToClassList("cg-pic");
            if (backdrop != null) pic.style.backgroundImage = backdrop;
            shot.Add(pic);
            return shot;
        }

        private static VisualElement Line(params VisualElement[] kids)
        {
            var e = new VisualElement();
            e.AddToClassList("cg-sheet-line");
            foreach (var k in kids) e.Add(k);
            return e;
        }

        private static VisualElement Section(string title, params VisualElement[] kids) => ComponentGalleryPages.Section(title, kids);
    }
}
