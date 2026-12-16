using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's Sheet page: the dock, the sheet's Fit and Side, the Sheet page form, demo data.
    // The dock (U-MD3b; md-10 R13): the thin head with the filters (Media, Animate with list rows and their end discs, MD-393), the page's
    // controls with the 3 pt progress edge, no row, Peek 3 cm and a free height; the Sheet page (PageView) on the screen (the row flush
    // under the head) and in the world (the dock at the foot). Each stage is 8 cm tall, so Half is 4 cm. Dev only.
    public static class ComponentGallerySheet
    {
        public const float StageCm = 8f, FreeCm = 3.6f;
        private const string Dot = ComponentGalleryMediaControls.Dot;

        public static VisualElement Build(Texture2D backdrop)
        {
            var page = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            page.AddToClassList("cg-page");
            page.AddToClassList("cg-sheet-page");
            page.Add(Section("md-10: the thin head, the filters (Media) at half",
                Dock(backdrop, "sheet-media", DockHead.FilterRow, StageCm / 2f, d =>
                {
                    d.FilterRow.Add(ComponentGalleryMediaControls.Head("Grid", "Timeline", "All" + Dot + "12", Dot + "all time" + Dot + "story", "sheet-media"));
                    d.Add(Line(Shot(backdrop), Shot(backdrop)));
                })));
            page.Add(Section("md-10: the filters (Animate), list rows with their end discs (MD-393)",
                Dock(backdrop, "sheet-animate", DockHead.FilterRow, StageCm / 2f, d =>
                {
                    d.FilterRow.Add(ComponentGalleryMediaControls.Head3());
                    d.Add(Row(backdrop, "The earthquake", "the whole wall" + Dot + "1 Nov 1755" + Dot + "0:40", "row-1"));
                    d.Add(Row(backdrop, "The city rises again", "the wall around it" + Dot + "1756-1775" + Dot + "0:30", "row-2"));
                })));
            page.Add(Section("The page's controls and the 3 pt progress edge (MD-266, 267)",
                Dock(backdrop, "sheet-controls", DockHead.PageControls, FreeCm, d =>
                {
                    d.ControlRow.Add(Controls());
                    d.Progress = 0.35f;
                    d.Add(new TsText("The palace stood by the river for 250 years.", "body"));
                })));
            page.Add(Section("No row: the content 16 pt from the top",
                Dock(backdrop, "sheet-none", DockHead.None, FreeCm, d => d.Add(new TsText("The palace stood by the river for 250 years.", "body")))));
            page.Add(Section("Peek 3 cm (MD-164)",
                Dock(backdrop, "sheet-peek", DockHead.FilterRow, 0f, d => d.FilterRow.Add(ComponentGalleryMediaControls.Head3()))));
            page.Add(Section("Fit: the sheet as tall as its content (U-CL K3b)", Classic(backdrop, "sheet-fit", s => s.Fit = true)));
            page.Add(Section("Side: the whole height at the right; its client sizes the layer (U-CL K3b)", Classic(backdrop, "sheet-side", s =>
            {
                s.Side = true;
                s.style.left = new Length(40, LengthUnit.Percent);
            })));
            page.Add(Section("Sheet page on the screen: the head, the row flush under it, the content", SheetPage(backdrop, PagePlace.Screen)));
            page.Add(Section("Sheet page in the world: the head on top, the dock at the foot", SheetPage(backdrop, PagePlace.World)));
            return page;
        }

        // A stage 8 cm tall over the picture with the classic sheet (its title, two rows) in the form `set` gives it
        private static VisualElement Classic(Texture2D backdrop, string name, System.Action<TsSheet> set)
        {
            var stage = Stage(backdrop, name + "-stage");
            var sheet = new TsSheet("Ribeira Palace", "Royal" + Dot + "lost in 1755") { name = name };
            sheet.Add(new TsListRow("Stories", "", "chat") { Trailing = new TsIcon("chev") });
            sheet.Add(new TsListRow("Tours", "", "tour") { Trailing = new TsIcon("chev") });
            set(sheet);
            stage.Add(sheet);
            return stage;
        }

        // A stage 8 cm tall over the picture with a dock opened at `cm` (0: its floor, Peek 3 cm)
        private static VisualElement Dock(Texture2D backdrop, string name, DockHead head, float cm, System.Action<TsSheet> fill)
        {
            var stage = Stage(backdrop, name + "-stage");
            var dock = new TsSheet(true) { name = name, Head = head, BlockCm = _ => cm };
            fill(dock);
            stage.Add(dock);
            dock.Open("demo");
            return stage;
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
            var left = Line(new TsIconButton("pause", "glass", "s") { name = "ctl-pause" }, new TsIconButton("stop", "glass", "s") { name = "ctl-stop" });
            var row = new VisualElement { name = "ctl-row" };
            row.AddToClassList("cg-sheet-controls");
            row.Add(left);
            row.Add(new TsText("Read along" + Dot + "1 of 4", "caption") { name = "ctl-words" });
            return row;
        }

        private static TsListRow Row(Texture2D backdrop, string words, string line, string name) =>
            new TsListRow(words, line) { name = name, Picture = backdrop, Trailing = new TsIconButton("play", "glass", "m") { name = name + "-play" } };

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

        private static VisualElement Section(string title, params VisualElement[] kids)
        {
            var s = new VisualElement();
            s.AddToClassList("cg-section");
            s.Add(new TsText(title, "eyebrow"));
            foreach (var k in kids) s.Add(k);
            return s;
        }
    }
}
