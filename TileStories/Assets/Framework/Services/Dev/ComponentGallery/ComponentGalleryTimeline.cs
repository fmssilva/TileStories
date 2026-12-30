// The ComponentGallery's Timeline page: TsTimeline's looks with demo data.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryTimeline
    {
        private const string Dot = ComponentGalleryMediaControls.Dot;
        private static readonly (string label, string name, int count)[] Demo =
        {
            ("c. 1500", "The court moves to the river", 1), ("1580s", "The Torre\u00e3o rises", 2), ("c. 1700", "As painted", 3),
            ("1755", "The earthquake", 3), ("1758", "The rebuilding", 1), ("Today", "Today", 2),
        };

        public static VisualElement Build(Texture2D backdrop)
        {
            var page = new TsScroll();
            page.AddToClassList("cg-page");
            page.Add(Section("AT-209: periods, one grid of squares by periods, 1755 lit (the CTA)", PeriodsStage("tl-periods", backdrop)));
            page.Add(ComponentGalleryOptions.Timelines(Section("md-11: lanes, the now lane open under the now line", Stage("tl-lanes", backdrop, 2)),
                Section("Lanes, none open", Lanes("tl-closed", backdrop, -1)))); // the lanes form has no app user (the Media page shows periods): an option
            page.Add(Section("Events, vertical (the Stories block)", Events("tl-events", TsTimeline.Vertical)));
            page.Add(Section("Events, horizontal", Events("tl-events-h", TsTimeline.Horizontal)));
            return page;
        }

        private static VisualElement Stage(string name, Texture2D backdrop, int now)
        {
            var stage = ComponentGalleryPages.Picture(backdrop, "cg-tl-stage"); // on the wall, as the Media page's timeline sits over it
            stage.name = name + "-stage";
            var page = new TsScrollPage(name + "-page", "", 0); // the app's Media page skeleton: its scroll, on its one glass (W4c)
            var scroll = page.Scroll;
            var timeline = Lanes(name, backdrop, now);
            scroll.Add(timeline);
            stage.Add(page.Root);
            stage.Add(timeline.NowLine);
            timeline.NowTag.Words = "now" + Dot + Demo[now].label;
            timeline.Use(scroll);
            return stage;
        }

        private static VisualElement PeriodsStage(string name, Texture2D backdrop)
        {
            var stage = ComponentGalleryPages.Picture(backdrop, "cg-tl-stage"); // on the wall, as the Media page's timeline sits over it
            stage.name = name + "-stage";
            var page = new TsScrollPage(name + "-page", "", 0); // the app's Media page skeleton: its scroll, on its one glass (W4c)
            var scroll = page.Scroll;
            var timeline = Periods(name, backdrop, 4);
            scroll.Add(timeline);
            stage.Add(page.Root);
            timeline.Use(scroll);
            timeline.ScrollToLane(3, false);
            return stage;
        }

        public static TsTimeline Periods(string name, Texture2D backdrop, int columns)
        {
            var timeline = new TsTimeline(TsTimeline.Periods) { name = name };
            int n = 0;
            foreach (var (label, words, count) in Demo)
            {
                var period = timeline.AddPeriod(label, words, "\u00b7 " + (count + 1));
                var row = period.Grid.AddRow();
                for (int i = 0; i <= count; i++, n++)
                {
                    if (i > 0 && i % columns == 0) row = period.Grid.AddRow();
                    var tile = new TsMediaTile { name = "tile" };
                    if (backdrop != null) tile.SetPicture(backdrop, new Vector2((n * 0.37f) % 1f, (n * 0.61f) % 1f));
                    tile.RegisterCallback<GeometryChangedEvent>(_ => { if (Mathf.Abs(tile.layout.height - tile.layout.width) > 0.5f) tile.style.height = tile.layout.width; });
                    period.Grid.Place(row, tile);
                }
                for (int i = (count + 1) % columns; i > 0 && i < columns; i++) period.Grid.AddHole(row);
            }
            timeline.SetNow(3);
            return timeline;
        }

        private static TsTimeline Lanes(string name, Texture2D backdrop, int now)
        {
            var timeline = new TsTimeline(TsTimeline.Lanes) { name = name };
            foreach (var (label, words, count) in Demo)
            {
                var lane = timeline.AddLane(label, words + Dot + count);
                for (int i = 0; i < count; i++)
                {
                    var tile = new TsMediaTile { name = "tile" }; // the kit's media tile, never a drawn stand-in
                    tile.AddToClassList("cg-tl-tile");
                    if (backdrop != null) tile.SetPicture(backdrop, new Vector2((i * 0.37f) % 1f, (i * 0.61f) % 1f));
                    lane.Content.Add(tile);
                }
                lane.Content.AddToClassList("cg-tl-tiles");
            }
            timeline.SetNow(now);
            return timeline;
        }

        private static TsTimeline Events(string name, string direction)
        {
            var timeline = new TsTimeline(TsTimeline.Events, direction) { name = name };
            timeline.AddEvent("1147", "The siege", false);
            timeline.AddEvent("c. 1500", "The court leaves", false);
            timeline.AddEvent("1755", "The earthquake", false);
            timeline.AddEvent("Now", "", true);
            return timeline;
        }

        private static VisualElement Section(string title, params VisualElement[] kids) => ComponentGalleryPages.Section(title, kids);
    }
}
