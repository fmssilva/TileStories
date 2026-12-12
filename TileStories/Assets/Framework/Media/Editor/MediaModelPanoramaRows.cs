// Library > 5.1 All media > a 3D or a 360 record: the fields of that kind, editable (MD-331, 332, 350, 356, 474)
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // The two groups of 5.1 a 3D or a 360 record shows (the index nodes library.all-media.model / .panorama), each row one field of the
    // record, drawn on the record the accordion hands in (EditorPartContext.Item):
    //   - 360: Name, Group, Order, Entry view, North. Its points are in «Points & links».
    //   - 3D: Entry view, Real size, Stands, Parts (a list, each with its words, nodes picked by name from the model, what it opens, when it
    //     stood and its colour: automatic until the palette, U-MD8b) and Tour (a list of stops).
    // An entry view is the author's only when it is set: «The app's default» writes nothing; «This view» sets yaw, pitch and zoom (yaw 0 is
    // a view). Words name things, never ids. Every edit writes the field it changes, in place; the shell makes the one Undo step.
    public static class MediaModelPanoramaRows
    {
        private const string P = "library.all-media.";
        public const string ViewName = P + "view-name", ViewGroup = P + "view-group", ViewOrder = P + "view-order", PanoEntry = P + "pano-entry-view",
            ViewNorth = P + "view-north", ModelEntry = P + "model-entry-view", ModelSize = P + "model-size", ModelStands = P + "model-stands",
            ModelParts = P + "model-parts", ModelTour = P + "model-tour";

        public static readonly ScopeField PanoramaName = new ScopeField("MediaPanorama.name", ScopeKind.Words);
        public static readonly ScopeField PanoramaGroup = new ScopeField("MediaPanorama.group", ScopeKind.Words);
        public static readonly ScopeField PartName = new ScopeField("MediaPart.name", ScopeKind.Words);
        public static readonly ScopeField PartText = new ScopeField("MediaPart.text", ScopeKind.Words);

        public static readonly string[] ViewKeys = { "", "view" };
        public static readonly string[] ViewWords = { "The app's default", "This view" };
        public static readonly string[] StandsKeys = { "", MediaStands.Wall, MediaStands.Float };
        public static readonly string[] StandsWords = { "Ground (default)", "Wall", "Float" };

        // The part ids and point ids a new part must not take
        private const string PartPrefix = "pt";
        private const string NodeRemoveKey = "(remove)";
        private const string NoStopKey = "";

        private static MediaRecord R(EditorPartContext ctx) => ctx.Item as MediaRecord;

        // ---- 360 ----

        [EditorRow(ViewName)]
        private static void DrawViewName(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (R(ctx) is MediaRecord r) { r.panorama ??= new MediaPanorama(); r.panorama.name = EditorRowDrawers.WordCell(ctx, row.Name, r.panorama.name, PanoramaName, row.Help); }
        }

        [EditorRow(ViewGroup)]
        private static void DrawViewGroup(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (R(ctx) is MediaRecord r) { r.panorama ??= new MediaPanorama(); r.panorama.group = EditorRowDrawers.WordCell(ctx, row.Name, r.panorama.group, PanoramaGroup, row.Help); }
        }

        [EditorRow(ViewOrder)]
        private static void DrawViewOrder(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.panorama ??= new MediaPanorama();
            int now = POIEditorToolWindow.DrawIntField(row.Name, r.panorama.order, row.Help);
            if (now != r.panorama.order) r.panorama.order = Mathf.Max(0, now);
        }

        [EditorRow(PanoEntry)]
        private static void DrawPanoEntry(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.panorama ??= new MediaPanorama();
            r.panorama.entry_view = EntryView(row.Name, r.panorama.entry_view, row.Help);
        }

        [EditorRow(ViewNorth)]
        private static void DrawViewNorth(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.panorama ??= new MediaPanorama();
            float now = Number(row.Name + " (deg)", r.panorama.north, row.Help);
            if (!Mathf.Approximately(now, r.panorama.north)) r.panorama.north = Mathf.Repeat(now, 360f);
        }

        // ---- 3D ----

        [EditorRow(ModelEntry)]
        private static void DrawModelEntry(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.model ??= new MediaModel();
            r.model.entry_view = EntryView(row.Name, r.model.entry_view, row.Help);
        }

        [EditorRow(ModelSize)]
        private static void DrawModelSize(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.model ??= new MediaModel();
            float now = Number(row.Name + " (m)", r.model.size_m, row.Help);
            if (!Mathf.Approximately(now, r.model.size_m)) r.model.size_m = Mathf.Max(0f, now);
        }

        [EditorRow(ModelStands)]
        private static void DrawModelStands(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.model ??= new MediaModel();
            string now = r.model.stands == MediaStands.Ground ? "" : r.model.stands ?? "";
            string picked = POIEditorToolWindow.DrawPopupField(row.Name, now, StandsKeys, StandsWords, row.Help);
            if (picked != now) r.model.stands = picked;
        }

        [EditorRow(ModelParts)]
        private static void DrawParts(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.model ??= new MediaModel();
            r.model.parts ??= new List<MediaPart>();
            var parts = r.model.parts;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, parts.Count == 0 ? "None" : parts.Count + (parts.Count == 1 ? " part" : " parts"), row.Help);
            var nodes = new Lazy<List<string>>(() => ModelNodes.OfFile(r.file, ctx.Documents?.Config?.card_settings?.media_resources_path));
            var targets = new Lazy<List<RegionPicker.Target>>(() => RegionPicker.Targets(ctx.Documents?.Config, ctx.Documents?.Items(WallRegistrations.Media),
                MediaRecordRows.HomeOf(ctx.Documents, r)));
            var time = new TimeRule(ctx.Record(WallTimeRegistrations.Time), DateTime.UtcNow.Year);
            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < parts.Count; i++)
                {
                    var part = parts[i];
                    if (part == null) continue;
                    string title = Title(i, PlaceText.Editor(part.name), "(no name)");
                    if (!ctx.Foldout("parts/" + part.id, title)) continue;
                    using (new EditorGUI.IndentLevelScope())
                    {
                        part.name = EditorRowDrawers.WordCell(ctx, "Name", part.name, PartName, "What this part is called (the north tower, the toll house).");
                        part.text = EditorRowDrawers.WordCell(ctx, "Text", part.text, PartText, "What a tap on this part tells the visitor.");
                        DrawNodes(part, nodes);
                        DrawOpens(r, part, targets, ctx);
                        var when = TimeTagPicker.Draw(time, ctx.Scope.Lang, ctx.Scope.Audience, "When", part.when,
                            "When this part stood, if it did not always (a stop of the wall's time, a year or a moment).");
                        if (!ReferenceEquals(when, part.when)) part.when = when;
                        POIEditorToolWindow.DrawReadOnlyField("Colour", string.IsNullOrEmpty(part.color) ? "Automatic" : part.color,
                            "The colour that paints this part when Parts is on. Automatic: the app picks one by its place in the list.");
                        if (MediaRecordRows.ActionRow("Remove: " + title, "Remove this part", "Takes this part out of the model.", true))
                        {
                            parts.RemoveAt(i);
                            return;
                        }
                    }
                }
            }
            if (MediaRecordRows.ActionRow("Add part", "Add a part", "Adds a part to the model: pick the nodes it covers, then its words.", true))
            {
                var taken = parts.Select(p => p?.id).Concat(MediaPointRule.All(r).Select(x => x.Point.id));
                parts.Add(new MediaPart { id = MediaPointRule.FreeId(taken, PartPrefix) });
            }
        }

        // The nodes a part covers: each by name (pick another or take it out), then one to add. A model that is not in the project: a text
        // field with the names written by hand (a path root/node, a name alone, commas between)
        private static void DrawNodes(MediaPart part, Lazy<List<string>> nodes)
        {
            part.nodes ??= new List<string>();
            var all = nodes.Value;
            if (all == null)
            {
                string now = string.Join(", ", part.nodes);
                string typed = POIEditorToolWindow.DrawTextField("Nodes", now, "The model is not in this project, so its nodes are written by hand: a name or a path (Lamp/Shade), commas between.");
                if (typed != now)
                    part.nodes = typed.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(n => n.Trim()).Where(n => n != "").ToList();
                return;
            }
            for (int n = 0; n < part.nodes.Count; n++)
            {
                string node = part.nodes[n];
                var keys = new List<string> { NodeRemoveKey }; var words = new List<string> { "(take it out)" };
                if (!all.Contains(node)) { keys.Add(node); words.Add(node + " (missing)"); }
                keys.AddRange(all); words.AddRange(all);
                string picked = POIEditorToolWindow.DrawPopupField("Node " + (n + 1), node, keys.ToArray(), words.ToArray(),
                    "A node of the model this part covers: its children belong to it too.");
                if (picked == node) continue;
                if (picked == NodeRemoveKey) { part.nodes.RemoveAt(n); return; }
                part.nodes[n] = picked;
            }
            var free = all.Where(a => !part.nodes.Contains(a)).ToList();
            var addKeys = new List<string> { "" }; addKeys.AddRange(free);
            var addWords = new List<string> { "(pick a node)" }; addWords.AddRange(free);
            string add = POIEditorToolWindow.DrawPopupField("Add node", "", addKeys.ToArray(), addWords.ToArray(), "Adds a node of the model to this part.");
            if (!string.IsNullOrEmpty(add)) part.nodes.Add(add);
        }

        // «Opens»: the menu of the 7.5 targets by name (the points' own, RegionPicker)
        private static void DrawOpens(MediaRecord r, MediaPart part, Lazy<List<RegionPicker.Target>> targets, EditorPartContext ctx)
        {
            string home = MediaRecordRows.HomeOf(ctx.Documents, r);
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
            EditorGUILayout.PrefixLabel("Opens");
            string shown = RegionPicker.Label(targets.Value, part.opens, home);
            string picked = RegionPicker.Draw(shown, part.opens, home, targets.Value, "Part opens", Mathf.Max(40f, rowWidth - EditorGUIUtility.labelWidth - 36f), out Rect at);
            Probe("Part opens", at);
            HelpInfoButton.Draw("Opens", "What a tap on this part opens: another media (the part as a model of its own), a block of a place... Nothing: only its text.");
            POIEditorToolWindow.EditorRowEnd();
            if (picked != null && picked != part.opens) part.opens = picked;
        }

        [EditorRow(ModelTour)]
        private static void DrawTour(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.model ??= new MediaModel();
            r.model.tour ??= new MediaTour();
            r.model.tour.stops ??= new List<MediaTourStop>();
            var stops = r.model.tour.stops;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, stops.Count == 0 ? (ModelTourRule.HasTour(r.model) ? "None: the model's points, in order" : "None") : stops.Count + (stops.Count == 1 ? " stop" : " stops"), row.Help);
            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < stops.Count; i++)
                {
                    var stop = stops[i];
                    if (stop == null) continue;
                    string title = Title(i, StopName(r.model, stop), "(a view only)");
                    if (!ctx.Foldout("tour/" + i, title)) continue;
                    using (new EditorGUI.IndentLevelScope())
                    {
                        DrawStopTarget(r.model, stop);
                        stop.view = EntryView("View", stop.view, "Where the model looks at this stop. The app's default: the entry view.");
                        if (MediaRecordRows.ActionRow("Remove stop: " + title, "Remove this stop", "Takes this stop out of the tour.", true))
                        {
                            stops.RemoveAt(i);
                            return;
                        }
                    }
                }
            }
            if (MediaRecordRows.ActionRow("Add stop", "Add a stop", "Adds a stop to the tour: a part or a point of the model, and the view it looks from.", true))
                stops.Add(new MediaTourStop());
        }

        // What a stop shows, by name: a part, a point, or a view only
        private static void DrawStopTarget(MediaModel model, MediaTourStop stop)
        {
            var keys = new List<string> { NoStopKey }; var words = new List<string> { "(a view only)" };
            foreach (var p in model.parts ?? new List<MediaPart>())
                if (p != null) { keys.Add("part:" + p.id); words.Add("Part: " + Name(PlaceText.Editor(p.name), "(no name)")); }
            foreach (var p in model.points ?? new List<MediaPoint>())
                if (p != null) { keys.Add("point:" + p.id); words.Add("Point: " + Name(PlaceText.Editor(p.name), "(no name)")); }
            string now = !string.IsNullOrEmpty(stop.point) ? "point:" + stop.point : !string.IsNullOrEmpty(stop.part) ? "part:" + stop.part : NoStopKey;
            if (now != NoStopKey && !keys.Contains(now)) { keys.Add(now); words.Add("Something that is gone (missing)"); }
            string picked = POIEditorToolWindow.DrawPopupField("Shows", now, keys.ToArray(), words.ToArray(), "What this stop shows: a part or a point of the model, or only a view.");
            if (picked == now) return;
            stop.part = picked.StartsWith("part:") ? picked.Substring(5) : "";
            stop.point = picked.StartsWith("point:") ? picked.Substring(6) : "";
        }

        private static string StopName(MediaModel model, MediaTourStop stop)
        {
            if (!string.IsNullOrEmpty(stop.point))
            {
                var p = model.points?.Find(x => x != null && x.id == stop.point);
                return p == null ? "A point (missing)" : Name(PlaceText.Editor(p.name), "A point");
            }
            if (!string.IsNullOrEmpty(stop.part))
            {
                var p = model.parts?.Find(x => x != null && x.id == stop.part);
                return p == null ? "A part (missing)" : Name(PlaceText.Editor(p.name), "A part");
            }
            return "";
        }

        // ---- shared cells ----

        private static string Title(int i, string name, string none) => (i + 1) + ". " + Name(name, none);
        private static string Name(string name, string none) => string.IsNullOrWhiteSpace(name) ? none : name;

        // An entry view: «The app's default» (nothing written) or «This view» with yaw, pitch and zoom on one line. Returns the view to store
        public static MediaView EntryView(string label, MediaView view, string help)
        {
            view ??= new MediaView();
            // - the numbers' row is decided before the pick: a control that appears in the pass of the pick that makes it breaks IMGUI's
            //   layout (the edit would be lost to the exception); it shows from the next pass
            bool showNumbers = MediaViewRule.IsSet(view);
            string now = showNumbers ? "view" : "";
            string picked = POIEditorToolWindow.DrawPopupField(label, now, ViewKeys, ViewWords, help);
            if (picked != now)
            {
                if (picked == "view") view.has_view = true;
                else { view.has_view = false; view.yaw = 0f; view.pitch = 0f; view.zoom = 0f; }
            }
            if (!showNumbers) return view;
            // - three plain rows like every other number row: they stay aligned and readable at any width
            float yaw = Number(label + " yaw", view.yaw, "Degrees turned right of the picture's centre (0 straight ahead).");
            float pitch = Number(label + " pitch", view.pitch, "Degrees up (negative: down).");
            float zoom = Number(label + " zoom", view.zoom, "1 is normal, 2 twice as close (0: normal).");
            if (!Mathf.Approximately(yaw, view.yaw)) view.yaw = Mathf.Repeat(yaw, 360f);
            if (!Mathf.Approximately(pitch, view.pitch)) view.pitch = Mathf.Clamp(pitch, -90f, 90f);
            if (!Mathf.Approximately(zoom, view.zoom)) view.zoom = Mathf.Max(0f, zoom);
            return view;
        }

        // A number in the row recipe, its value column reported to the tests
        private static float Number(string label, float value, string help)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
            float now = EditorGUILayout.FloatField(label, value, GUILayout.Width(Mathf.Max(40f, rowWidth - 36f)), GUILayout.ExpandWidth(false));
            if (POIEditorToolWindow.FieldRowRectProbe != null && Event.current.type == EventType.Repaint)
            {
                Rect at = GUILayoutUtility.GetLastRect();
                POIEditorToolWindow.FieldRowRectProbe(label, new Rect(at.x + EditorGUIUtility.labelWidth, at.y, at.width - EditorGUIUtility.labelWidth, at.height));
            }
            HelpInfoButton.Draw(label, help);
            POIEditorToolWindow.EditorRowEnd();
            return now;
        }

        private static void Probe(string key, Rect rect)
        {
            if (POIEditorToolWindow.FieldRowRectProbe != null && Event.current.type == EventType.Repaint) POIEditorToolWindow.FieldRowRectProbe(key, rect);
        }
    }
}
