// Library > 5.1 All media > a record > Points & links and Linked from (the points drawer's host for a record)
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // A media record's points with a link, edited in one place (MD-403, 412, 437-442):
    //   - Points & links (N): the one drawer (RegionDrawer) on the record's picture, N = every point of the record (MediaPointRule.All).
    //     A photo: click = a point, drag = a box. A 360 with its picture in the project: click = a direction. Others (3D, video, audio, a
    //     picture that is not there): the table alone; the 3D preview's click and the player's moment come with their pages (U-MD8, U-MD7).
    //   - Linked from: read only, every point of the wall that opens this record or one of its points, each a Go to › its record
    //     (MediaPointChecks.LinkedFrom; computed, never stored).
    //   - Host: the callbacks both hosts of the drawer share (5.1 here, 3.3.6 Card › Details from the window), so the same table with the
    //     same columns draws in both; the host makes the record the first time a point is added when the picture has none yet.
    public static class MediaPointRows
    {
        public const string PointsRow = "library.all-media.points-and-links", LinkedFromRow = "library.all-media.linked-from";
        public const string VideoLine = "Add a moment from the player (comes with the video page)";
        public const string ModelLine = "Add points on the 3D preview (comes with the 3D page)";
        public const string NoPicture = "The picture is not in this project: its points are listed without it.";
        public const string NothingLinks = "Nothing links here yet";

        // The drawer's host for a record: its points in table order, what a click makes, add and remove, the languages, the Opens menu
        // (the 7.5 targets by name, read under `home`), the broken links' words and the Play paths. `make` gives the record when the
        // picture has none yet (3.3.6); the caller sets the picture, its key and the row's own Play
        public static RegionDrawer.Host HostFor(WallDocumentSet docs, MediaRecord record, Func<MediaRecord> make, MediaPointRule.Home home,
            string place, IReadOnlyList<string> languages)
        {
            var broken = record == null ? new Dictionary<string, string>() : MediaPointChecks.Broken(docs)
                .Where(b => b.Record == record).GroupBy(b => b.PointId).ToDictionary(g => g.Key, g => g.First().Words);
            var parts = record?.model?.parts;
            var host = new RegionDrawer.Host
            {
                Points = MediaPointRule.All(record).Select(x => x.Point).ToList(),
                Home = home,
                Languages = languages ?? new List<string>(),
                OpensHome = place,
                Targets = RegionPicker.Targets(docs?.Config, docs?.Items(WallRegistrations.Media), place),
                Broken = p => p != null && p.id != null && broken.TryGetValue(p.id, out var words) ? words : "",
                PartName = id => PlaceText.Editor(parts?.FirstOrDefault(x => x != null && x.id == id)?.name),
                PlayPath = POIEditorToolWindow.ShowOnGameView,
                CanPlay = Application.isPlaying && !string.IsNullOrEmpty(place),
                Indent = EditorGUI.indentLevel * 15f,
                Nest = 16f,
            };
            host.Add = rect => Add(ref record, make, home, rect);
            host.Remove = p => Remove(record, p);
            host.Play = p => POIEditorToolWindow.ShowOnGameView(PathOf(place, record, p));
            return host;
        }

        // «poi:<place>/m:<record>/d:<point>» (a photo's) or «…/p:<point>» (a 360's or 3D's): the point on the Game view
        public static string PathOf(string place, MediaRecord record, MediaPoint point)
        {
            if (string.IsNullOrEmpty(place) || record == null || string.IsNullOrEmpty(record.id) || point == null) return "";
            var home = MediaPointRule.All(record).FirstOrDefault(x => x.Point == point).Home;
            return ShowTarget.Child(ShowTarget.Child(place, ShowTarget.Media, record.id), MediaPointRule.PrefixOf(home), point.id);
        }

        // A new point in the record's own list for what the click makes: a photo's region (its box), a 360's or 3D's point (its id never
        // given before). The drawer writes a 360 point's direction
        public static MediaPoint Add(ref MediaRecord record, Func<MediaRecord> make, MediaPointRule.Home home, Rect rect)
        {
            record ??= make?.Invoke();
            if (record == null) return null;
            switch (home)
            {
                case MediaPointRule.Home.Panorama:
                    record.panorama ??= new MediaPanorama();
                    record.panorama.points ??= new List<MediaPoint>();
                    var spot = new MediaPoint { id = MediaPointRule.NewId(record) };
                    record.panorama.points.Add(spot);
                    return spot;
                case MediaPointRule.Home.Model:
                    record.model ??= new MediaModel();
                    record.model.points ??= new List<MediaPoint>();
                    var at = new MediaPoint { id = MediaPointRule.NewId(record) };
                    record.model.points.Add(at);
                    return at;
                default:
                    record.regions ??= new List<MediaRegion>();
                    var region = new MediaRegion { id = RegionRectRule.NewId(record.regions.Select(x => x?.id)), rect = RegionRectRule.Stored(rect) };
                    record.regions.Add(region);
                    return region;
            }
        }

        public static void Remove(MediaRecord record, MediaPoint point)
        {
            if (record == null || point == null) return;
            if (point is MediaRegion region) record.regions?.Remove(region);
            record.panorama?.points?.Remove(point);
            record.model?.points?.Remove(point);
        }

        [EditorRow(PointsRow)]
        private static void DrawPointsAndLinks(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r)) return;
            var docs = ctx.Documents;
            var settings = docs?.Config?.card_settings;
            if (docs?.Items(WallRegistrations.Media) == null)
            {
                EditorRowDrawers.Passive(row, "No wall open");
                return;
            }
            string kind = string.IsNullOrEmpty(r.kind) ? MediaRecordKinds.Picture : r.kind;
            bool timed = kind == MediaRecordKinds.Video || kind == MediaRecordKinds.Audio;
            var home = kind == MediaRecordKinds.Panorama ? MediaPointRule.Home.Panorama : kind == MediaRecordKinds.Model ? MediaPointRule.Home.Model
                : MediaPointRule.Home.Regions;
            bool draws = kind == MediaRecordKinds.Picture || kind == MediaRecordKinds.Panorama;
            var picture = !draws || string.IsNullOrEmpty(r.file) ? null
                : POIEditorToolWindow.MediaAssetFor(r.file, settings?.media_resources_path, kind == MediaRecordKinds.Panorama ? MediaKind.Panorama : MediaKind.Image,
                    settings?.default_media_library_resources_path) as Texture;
            int count = MediaPointRule.All(r).Count;
            POIEditorToolWindow.DrawReadOnlyField(row.Name + " (" + count + ")", picture != null ? (home == MediaPointRule.Home.Panorama
                ? "Click the picture to add a direction" : "Click the picture to add a point, drag to draw its box") : "", row.Help);
            var record = r;
            var host = HostFor(docs, record, null, home, MediaRecordRows.HomeOf(docs, r), ctx.Languages);
            if (picture != null)
            {
                host.Picture = picture;
                host.Key = RegionLookupRule.Key(r.file);
                RegionDrawer.Draw(host);
                return;
            }
            // - no picture to draw on: the table alone, and why there is no clicking
            host.Add = null;
            RegionDrawer.Rows(host);
            string line = timed ? VideoLine : kind == MediaRecordKinds.Model ? ModelLine : draws && !string.IsNullOrEmpty(r.file) ? NoPicture : "";
            if (line != "") POIEditorToolWindow.DrawReadOnlyField("", line, "", EditorGUI.indentLevel * 15f, hideLabel: true);
        }

        [EditorRow(LinkedFromRow)]
        private static void DrawLinkedFrom(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r)) return;
            var sources = MediaPointChecks.LinkedFrom(ctx.Documents, r);
            POIEditorToolWindow.DrawReadOnlyField(row.Name, sources.Count == 0 ? NothingLinks : sources.Count + (sources.Count == 1 ? " point" : " points"), row.Help);
            using (new EditorGUI.IndentLevelScope())
                foreach (var s in sources)
                {
                    string title = MediaEditorWords.Title(s.Record) + " › " + s.Title;
                    if (POIEditorToolWindow.DrawLinkField("", title + "   Go to >", "", hideLabel: true) || MediaKitRows.Pressed("Go to: " + title))
                        MediaRecordRows.Open(ctx, s.Record);
                }
        }
    }
}
