using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's Timeline page: TsTimeline's two looks with demo data.
    // md-11's lanes in a scroll stage (closed pills, the now lane open with three demo tiles, the now line and its tag), the lanes with no
    // lane open, and the Stories events vertical and horizontal (a Now point last). Dev only: the clients are MediaTimelineView and the
    // card's TimelineBlockView.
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
            var page = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            page.AddToClassList("cg-page");
            page.Add(Section("md-11: lanes, the now lane open under the now line", Stage("tl-lanes", 2)));
            page.Add(Section("Lanes, none open", Lanes("tl-closed", -1)));
            page.Add(Section("Events, vertical (the Stories block)", Events("tl-events", TsTimeline.Vertical)));
            page.Add(Section("Events, horizontal", Events("tl-events-h", TsTimeline.Horizontal)));
            return page;
        }

        private static VisualElement Stage(string name, int now)
        {
            var stage = new VisualElement { name = name + "-stage" };
            stage.AddToClassList("cg-tl-stage");
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-tl-scroll");
            var timeline = Lanes(name, now);
            scroll.Add(timeline);
            stage.Add(scroll);
            stage.Add(timeline.NowLine);
            timeline.NowTag.Words = "now" + Dot + Demo[now].label;
            timeline.Use(scroll);
            return stage;
        }

        private static TsTimeline Lanes(string name, int now)
        {
            var timeline = new TsTimeline(TsTimeline.Lanes) { name = name };
            foreach (var (label, words, count) in Demo)
            {
                var lane = timeline.AddLane(label, words + Dot + count);
                for (int i = 0; i < count; i++)
                {
                    var tile = new VisualElement { name = "tile" };
                    tile.AddToClassList("cg-tl-tile");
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
