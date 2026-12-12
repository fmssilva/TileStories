using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The tour of a 3D (MD-332, 351, 470), pure: its stops in order, each a view, a text and a target. The author's stops win; with none,
    // the model's points are the tour, in order (the media inside the model). The Guide's beat on each stop is the card's (U-MD8b).
    public static class ModelTourRule
    {
        // One stop: Kind "part" · "point" · "view", the id of what it shows, its view (the stop's own when set, else the entry view when
        // set, else null = the framework's), its words and its target ("" · the part's id · p:<point>)
        public readonly struct Stop
        {
            public readonly string Kind, Id, Text, Target;
            public readonly MediaView View;
            public Stop(string kind, string id, MediaView view, string text, string target)
            { Kind = kind; Id = id ?? ""; View = view; Text = text ?? ""; Target = target ?? ""; }
        }

        public static bool HasTour(MediaModel model) =>
            model != null && ((model.tour?.stops?.Count ?? 0) > 0 || (model.points?.Count ?? 0) > 0);

        // How many stops the tour has (the «Tour · N» count, MD-524): the author's stops, else the model's points
        public static int StopCount(MediaModel model) =>
            model == null ? 0 : (model.tour?.stops?.Count ?? 0) > 0 ? model.tour.stops.Count : model.points?.Count ?? 0;

        public static List<Stop> Stops(MediaModel model, WordAt at)
        {
            var list = new List<Stop>();
            if (model == null) return list;
            var entry = MediaViewRule.IsSet(model.entry_view) ? model.entry_view : null;
            if ((model.tour?.stops?.Count ?? 0) > 0)
            {
                foreach (var s in model.tour.stops)
                {
                    if (s == null) continue;
                    var view = MediaViewRule.IsSet(s.view) ? s.view : entry;
                    var point = Find(model.points, s.point);
                    var part = Find(model.parts, s.part);
                    if (point != null) list.Add(new Stop("point", point.id, view, at.Of(point.text), MediaPointRule.PrefixOf(MediaPointRule.Home.Model) + ":" + point.id));
                    else if (part != null) list.Add(new Stop("part", part.id, view, at.Of(part.text), part.id));
                    else list.Add(new Stop("view", "", view, "", ""));
                }
                return list;
            }
            foreach (var p in model.points ?? new List<MediaPoint>())
                if (p != null) list.Add(new Stop("point", p.id, entry, at.Of(p.text), MediaPointRule.PrefixOf(MediaPointRule.Home.Model) + ":" + p.id));
            return list;
        }

        // The stop `step` away from `i`, never past either end
        public static int Next(int count, int i, int step) => count <= 0 ? 0 : Math.Max(0, Math.Min(count - 1, i + step));

        private static MediaPoint Find(List<MediaPoint> points, string id) =>
            string.IsNullOrEmpty(id) ? null : points?.Find(p => p != null && p.id == id);

        private static MediaPart Find(List<MediaPart> parts, string id) =>
            string.IsNullOrEmpty(id) ? null : parts?.Find(p => p != null && p.id == id);
    }
}
